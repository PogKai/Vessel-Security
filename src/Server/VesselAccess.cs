using System;
using System.Collections.Generic;
using System.Text;
using LmpCommon.Message.Data.Lock;
using LmpCommon.Message.Data.Vessel;
using LmpCommon.Message.Server;
using Server.Client;
using Server.Context;
using Server.Server;
using Server.System;

public sealed partial class VesselSecurityPlugin
{
    readonly Dictionary<Guid,(ClientStructure Pilot,DateTime Until)> spawn=new();

    void RefreshRejectedMerge(ClientStructure c,Viewer view,bool granting=false)
    {
        var id=view.ReloadTarget;
        var now=DateTime.UtcNow;
        if(id==Guid.Empty || !granting && now<view.ReloadAt)return;
        if(!c.Authenticated || now>view.ReloadAt.AddSeconds(6) || !Denied(c,id))
        {
            view.ReloadTarget=Guid.Empty;
            return;
        }
        if(!granting && Watching(c,out _)!=id)return;
        view.ReloadTarget=Guid.Empty;
        string saved=VesselStoreSystem.GetVesselInConfigNodeFormat(id);
        if(string.IsNullOrEmpty(saved) || Encoding.UTF8.GetByteCount(saved)>10240000)return;
        var proto=ServerContext.ServerMessageFactory.CreateNewMessageData<VesselProtoMsgData>();
        proto.VesselId=id;
        proto.GameTime=0;
        proto.ForceReload=true;
        proto.Reason="Vessel Security docking rejected";
        proto.Data=Encoding.UTF8.GetBytes(saved);
        proto.NumBytes=proto.Data.Length;
        MessageQueuer.SendToClient<VesselSrvMsg>(c,proto);
    }

    void Spectate(ClientStructure client,Guid id,bool reload=false)
    {
        if(!parked.ContainsKey(id) || !Denied(client,id))return;
        Reserve(id);
        var view=View(client);
        var now=DateTime.UtcNow;
        if(view.LastContact==id && now<view.ContactAgain)return;
        if(reload)
        {
            view.ReloadTarget=id;
            view.ReloadAt=now.AddMilliseconds(800);
        }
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
        Save(to,source with {Source=source.Source??from,Pilots=null,Number=0});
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
        if(Denied(c,survivor)){Spectate(c,survivor,true);return true;}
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
            if(proto.Reason=="Crew boarded")ObserveBoarding(c,proto);
            if(Denied(c,id) && proto.Reason is "Crew boarded" or "Parts coupled")Spectate(c,id,proto.Reason=="Parts coupled");
        }
        if(Denied(c,id))return true;
        if(v is VesselRemoveMsgData departure && HoldDeparture(c,departure))return true;
        if(parked.ContainsKey(id) && v is VesselRemoveMsgData remove)
        {
            if(remove.Reason?.StartsWith("Coupled/Docked",StringComparison.Ordinal)==true ||
               OwnerProof(c,id)==null)return true;
            if(remove.Reason is "Recovered" or "Terminated" or "Destroyed" or "Recovered/Terminated")
                removals[id]=DateTime.UtcNow.AddSeconds(15);
        }
        return false;
    }
}
