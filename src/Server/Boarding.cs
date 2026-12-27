using System;
using System.Text;
using System.Collections.Generic;
using LmpCommon.Message.Client;
using LmpCommon.Message.Data.Vessel;
using Server.Client;
using Server.Context;
using Server.System;

public sealed partial class VesselSecurityPlugin
{
    sealed record Departure(Guid Id,string Name,DateTime Until,bool Kill,bool Boarding,double Time);
    sealed record Boarding(Guid Id,Entry Record,byte[] Data,double Time,DateTime Until,Departure Eva);

    readonly List<(ClientStructure Pilot,Guid Target,Departure Eva,DateTime Deadline)> boardingCommits=new();

    static string EvaName(Guid id)
    {
        if(!VesselStoreSystem.CurrentVessels.TryGetValue(id,out var vessel) ||
           vessel.Fields?.GetSingle("type")?.Value!="EVA")return null;
        return vessel.Fields.GetSingle("name")?.Value;
    }

    void TrackRelease(ClientStructure c,Guid id)
    {
        if(parked.Count==0 || parked.ContainsKey(id) ||
           !LockSystem.LockQuery.ControlLockBelongsToPlayer(id,c.PlayerName) || string.IsNullOrEmpty(EvaName(id)))return;
        var view=View(c);
        view.LastEva=id;
        view.ReleasedUntil=DateTime.UtcNow.AddSeconds(3);
    }

    // LMP can send Destroyed, Kerbal boarded vessel and Crew boarded in either order.
    bool HoldDeparture(ClientStructure c,VesselRemoveMsgData remove)
    {
        var id=remove.VesselId;
        if(parked.Count==0 || parked.ContainsKey(id) ||
           remove.Reason is not ("Destroyed" or "Kerbal boarded vessel"))return false;
        var view=View(c);
        var now=DateTime.UtcNow;
        if(view.Board?.Eva?.Id==id || (view.SavedEva==id && view.SaveUntil>now))return true;
        if(view.Departing?.Id==id && view.Departing.Boarding)return true;
        if((view.LastEva!=id || view.ReleasedUntil<=now) &&
           !LockSystem.LockQuery.ControlLockBelongsToPlayer(id,c.PlayerName))return false;
        string name=EvaName(id);
        if(string.IsNullOrWhiteSpace(name))return false;
        bool boarding=remove.Reason=="Kerbal boarded vessel";
        var eva=new Departure(id,name,now.AddSeconds(boarding?12:2),remove.AddToKillList,boarding,remove.GameTime);
        if(view.ReceivedUntil>now)
        {
            if(!view.ProtectedBoard)return false;
            AttachDeparture(view,eva);
        }
        else if(view.Departing==null || view.Departing.Id==id)
            view.Departing=eva;
        else return false;
        return true;
    }

    static void AttachDeparture(Viewer view,Departure eva)
    {
        view.SavedEva=eva.Id;
        view.SaveUntil=DateTime.UtcNow.AddSeconds(30);
        if(view.Board==null)return;
        var data=Encoding.UTF8.GetString(view.Board.Data);
        foreach(var line in data.Split('\n'))
            if(line.Trim()=="crew = "+eva.Name)
            {
                view.Board=view.Board with {Eva=eva};
                return;
            }
        view.Board=null;
    }

    bool CanRemoveEva(ClientStructure c,Departure eva)
    {
        var holder=LockSystem.LockQuery.GetControlLockOwner(eva.Id);
        return !parked.ContainsKey(eva.Id) && EvaName(eva.Id)==eva.Name &&
            (string.IsNullOrEmpty(holder) || holder==c.PlayerName);
    }

    void FinishDeparture(ClientStructure c,Departure eva,bool boarded)
    {
        if(!CanRemoveEva(c,eva))return;
        var message=ServerContext.ClientMessageFactory.CreateNew<VesselCliMsg,VesselRemoveMsgData>();
        var remove=(VesselRemoveMsgData)message.Data;
        remove.VesselId=eva.Id;
        remove.GameTime=eva.Time;
        remove.KillOnReceive=false;
        remove.AddToKillList=!boarded && eva.Kill;
        remove.Reason=boarded?"Kerbal boarded vessel":"Destroyed";
        new Server.Message.VesselMsgReader().HandleMessage(c,message);
    }

    void ObserveBoarding(ClientStructure c,VesselProtoMsgData proto)
    {
        var view=View(c);
        var id=proto.VesselId;
        if(view.Board?.Id==id && view.Board.Until>DateTime.UtcNow &&
           parked.TryGetValue(id,out var record) && ReferenceEquals(view.Board.Record,record))return;
        var eva=view.Departing;
        view.Departing=null;
        view.Board=null;
        view.ReceivedUntil=DateTime.UtcNow.AddSeconds(2);
        view.ProtectedBoard=Denied(c,id);
        if(!view.ProtectedBoard)
        {
            if(eva!=null)FinishDeparture(c,eva,true);
            return;
        }
        if(!drivers.ContainsKey(id) && proto.Data!=null && proto.NumBytes is >0 and <=2097152 &&
           proto.NumBytes<=proto.Data.Length && VesselStoreSystem.VesselExists(id))
        {
            var line=Encoding.UTF8.GetString(proto.Data,0,Math.Min(128,proto.NumBytes)).Split('\n')[0].Trim();
            if(line.StartsWith("pid = ",StringComparison.Ordinal) && Guid.TryParse(line[6..],out var pid) && pid==id)
                view.Board=new Boarding(id,parked[id],proto.Data.AsSpan(0,proto.NumBytes).ToArray(),proto.GameTime,DateTime.UtcNow.AddSeconds(30),null);
        }
        if(eva!=null)AttachDeparture(view,eva);
    }

    void ConfirmBoarding(ClientStructure c,Guid id,Entry record)
    {
        var pending=View(c).Board;
        foreach(var viewer in viewers.Values)
            if(viewer.Board?.Id==id)viewer.Board=null;
        if(pending==null || pending.Id!=id || pending.Until<=DateTime.UtcNow ||
           !ReferenceEquals(record,pending.Record) || Denied(c,id) ||
           !VesselStoreSystem.VesselExists(id) || (pending.Eva!=null && !CanRemoveEva(c,pending.Eva)))return;
        var message=ServerContext.ClientMessageFactory.CreateNew<VesselCliMsg,VesselProtoMsgData>();
        var proto=(VesselProtoMsgData)message.Data;
        proto.VesselId=id;
        proto.GameTime=pending.Time;
        proto.ForceReload=true;
        proto.Reason="Crew boarded";
        proto.Data=pending.Data;
        proto.NumBytes=pending.Data.Length;
        new Server.Message.VesselMsgReader().HandleMessage(c,message);
        if(pending.Eva!=null)boardingCommits.Add((c,id,pending.Eva,DateTime.UtcNow.AddSeconds(4)));
    }

    void ExcludePendingEva(ClientStructure c,VesselSyncMsgData sync)
    {
        if(!viewers.TryGetValue(c,out var view))return;
        var eva=view.Board?.Eva ?? view.Departing ?? boardingCommits.Find(x=>ReferenceEquals(c,x.Pilot)).Eva;
        if(eva==null || sync.VesselIds==null || sync.VesselsCount<0 || sync.VesselsCount>sync.VesselIds.Length ||
           Array.IndexOf(sync.VesselIds,eva.Id,0,sync.VesselsCount)>=0)return;
        if(sync.VesselsCount==sync.VesselIds.Length)Array.Resize(ref sync.VesselIds,sync.VesselsCount+1);
        sync.VesselIds[sync.VesselsCount++]=eva.Id;
    }

    void UpdateBoarding(ClientStructure c,Viewer view)
    {
        var now=DateTime.UtcNow;
        if(view.Board?.Until<=now)view.Board=null;
        if(view.Departing?.Until<=now)
        {
            var eva=view.Departing;
            view.Departing=null;
            if(!eva.Boarding)FinishDeparture(c,eva,false);
        }
    }

    void CompleteBoardings()
    {
        for(int i=boardingCommits.Count-1;i>=0;i--)
        {
            var pending=boardingCommits[i];
            if(DateTime.UtcNow>=pending.Deadline){boardingCommits.RemoveAt(i);continue;}
            if(!VesselStoreSystem.CurrentVessels.TryGetValue(pending.Target,out var ship) ||
               ship.Parts?.GetAllValues().Exists(part=>
                   part.Fields.GetSeveral("crew")?.Exists(slot=>slot.Value==pending.Eva.Name)==true)!=true)continue;
            boardingCommits.RemoveAt(i);
            FinishDeparture(pending.Pilot,pending.Eva,true);
        }
    }
}
