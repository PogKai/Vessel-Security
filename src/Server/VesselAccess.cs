using System;
using System.Collections.Generic;
using LmpCommon.Locks;
using LmpCommon.Message.Client;
using LmpCommon.Message.Data.Lock;
using LmpCommon.Message.Data.Vessel;
using LmpCommon.Message.Server;
using Server.Client;
using Server.Context;
using Server.Server;
using Server.System;

public sealed partial class RoverSecurity
{
    readonly Dictionary<Guid,(ClientStructure Pilot,DateTime Until)> spawn=new();

    sealed record Boarding(Guid Id,Entry Record,byte[] Data,DateTime Until);

    void ConfirmBoarding(ClientStructure c,Guid id,Entry record)
    {
        var pending=View(c).Board;
        foreach(var viewer in viewers.Values)
            if(viewer.Board?.Id==id)viewer.Board=null;
        if(pending==null || pending.Id!=id || pending.Until<=DateTime.UtcNow ||
           !ReferenceEquals(record,pending.Record) || Denied(c,id) ||
           !VesselStoreSystem.VesselExists(id))return;
        var message=ServerContext.ClientMessageFactory.CreateNew<VesselCliMsg,VesselProtoMsgData>();
        var proto=(VesselProtoMsgData)message.Data;
        proto.VesselId=id;
        proto.ForceReload=true;
        proto.Reason="Crew boarded";
        proto.Data=pending.Data;
        proto.NumBytes=pending.Data.Length;
        new Server.Message.VesselMsgReader().HandleMessage(c,message);
    }

    void Spectate(ClientStructure client,Guid id)
    {
        if(!parked.ContainsKey(id) || !Denied(client,id))return;
        Reserve(id);
        var view=View(client);
        var now=DateTime.UtcNow;
        if(view.LastContact==id && now<view.ContactAgain)return;
        view.LastContact=id;
        view.ContactAgain=now.AddSeconds(5);
        var holder=LockSystem.LockQuery.GetLock(LmpCommon.Locks.LockType.Control,"",id,"");
        if(holder==null)return;
        var correction=ServerContext.ServerMessageFactory.CreateNewMessageData<LockAcquireMsgData>();
        correction.Lock=holder;
        correction.Force=true;
        MessageQueuer.SendToClient<LockSrvMsg>(client,correction);
        if(holder.PlayerName!=Guard(id))
            Reply(client,"Vessel",Short(id),"Another pilot has control. Wait for them to leave.");
        else
        {
            LockedHint(client,id);
            view.Target=id;
            view.Notified=true;
        }
    }

    void Inherit(Guid from,Guid to)
    {
        var source=parked[from];
        Save(to,source with {Source=source.Source??from});
        Reserve(to);
    }

    bool Split(ClientStructure c,Guid parent,Guid child)
    {
        if(child==Guid.Empty || child==parent || Denied(c,parent))return true;
        if(!parked.ContainsKey(parent))return Denied(c,child);
        if(parked.ContainsKey(child))return true;
        var owner=LockSystem.LockQuery.GetControlLockOwner(child);
        if(!string.IsNullOrEmpty(owner) && owner!=c.PlayerName)return true;
        if(VesselStoreSystem.VesselExists(child) && !Fresh(c,child))return true;
        Inherit(parent,child);
        removals[child]=DateTime.UtcNow.AddMinutes(2);
        if(!VesselStoreSystem.VesselExists(child))spawn[child]=(c,DateTime.UtcNow.AddSeconds(10));
        return false;
    }

    bool Fresh(ClientStructure c,Guid id)=>spawn.TryGetValue(id,out var pending) &&
        ReferenceEquals(pending.Pilot,c) && pending.Until>DateTime.UtcNow;

    bool Couple(ClientStructure c,Guid survivor,Guid removed)
    {
        if(survivor==Guid.Empty || removed==Guid.Empty || survivor==removed)return true;
        if(Denied(c,survivor)){Spectate(c,survivor);return true;}
        var other=LockSystem.LockQuery.GetControlLockOwner(removed);
        if(!parked.ContainsKey(removed))
            return parked.ContainsKey(survivor) && !string.IsNullOrEmpty(other) && other!=c.PlayerName;

        var current=LockSystem.LockQuery.GetControlLockOwner(survivor);
        if(parked.ContainsKey(survivor) || (!string.IsNullOrEmpty(current) && current!=c.PlayerName))
        {
            Spectate(c,removed);
            return true;
        }
        bool driving=!Denied(c,removed);
        if(!driving)
        {
            if(current==c.PlayerName && other==Guard(removed))
            {
                Inherit(removed,survivor);
                Spectate(c,survivor);
            }
            else Spectate(c,removed);
            return true;
        }
        if(!parked[removed].Identity || !VesselStoreSystem.VesselExists(survivor))return true;
        Inherit(removed,survivor);
        removals[removed]=DateTime.UtcNow.AddSeconds(15);
        Spectate(c,survivor);
        return false;
    }

    bool BlockVessel(ClientStructure c,VesselBaseMsgData v)
    {
        var id=v.VesselId;
        if(v is VesselCoupleMsgData pair)return Couple(c,id,pair.CoupledVesselId);
        if(v is VesselDecoupleMsgData split)return Split(c,id,split.NewVesselId);
        if(v is VesselUndockMsgData undock)return Split(c,id,undock.NewVesselId);
        if(v is VesselProtoMsgData proto)
        {
            bool created=proto.Reason is "Part undocked (new vessel)" or "Part decoupled (new vessel)";
            if(created && !VesselStoreSystem.VesselExists(id) && proto.NumBytes>0 &&
                proto.Data!=null && proto.NumBytes<=proto.Data.Length)
            {
                if(parked.ContainsKey(id))
                {
                    if(!Fresh(c,id))return true;
                    spawn.Remove(id);
                    return false;
                }
                spawn[id]=(c,DateTime.UtcNow.AddSeconds(10));
            }
            if(Denied(c,id) && proto.Reason is "Crew boarded" or "Parts coupled")
            {
                if(proto.Reason=="Crew boarded" && !drivers.ContainsKey(id) &&
                   proto.Data!=null && proto.NumBytes is >0 and <=2097152 && proto.NumBytes<=proto.Data.Length &&
                   VesselStoreSystem.VesselExists(id))
                {
                    var line=System.Text.Encoding.UTF8.GetString(proto.Data,0,Math.Min(128,proto.NumBytes)).Split('\n')[0].Trim();
                    if(line.StartsWith("pid = ",StringComparison.Ordinal) && Guid.TryParse(line[6..],out var pid) && pid==id)
                        View(c).Board=new Boarding(id,parked[id],proto.Data.AsSpan(0,proto.NumBytes).ToArray(),DateTime.UtcNow.AddSeconds(30));
                }
                Spectate(c,id);
            }
        }
        if(Denied(c,id))return true;
        if(parked.ContainsKey(id) && v is VesselRemoveMsgData remove)
        {
            if(OwnerProof(c,id)==null)return true;
            if(remove.Reason is "Recovered" or "Terminated" or "Destroyed" or "Recovered/Terminated")
                removals[id]=DateTime.UtcNow.AddSeconds(15);
        }
        return false;
    }
}
