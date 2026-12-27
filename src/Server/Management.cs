using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using Server.Client;
using Server.Context;
using Server.Server;
using Server.System;
using LmpCommon.Message.Data;
using LmpCommon.Message.Server;

public sealed partial class RoverSecurity
{
    static string Encode(string value)=>Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
    static string Decode(string value)=>Encoding.UTF8.GetString(Convert.FromBase64String(value));
    static string NameOf(Guid id)
    {
        if(!VesselStoreSystem.CurrentVessels.TryGetValue(id,out var vessel))return "";
        var name=vessel.Fields?.GetSingle("name")?.Value??"";
        return new string(name.Where(ch=>!char.IsControl(ch) && ch!='<' && ch!='>').Take(80).ToArray());
    }

    bool Trusted(ClientStructure c,Guid id)=>parked.TryGetValue(id,out var entry) &&
        entry.Pilots?.TryGetValue(c.PlayerName,out var key)==true &&
        IdentityProof(c,id) is { } proof && CryptographicOperations.FixedTimeEquals(key,proof.Hash);

    bool Parked(Guid id)=>!drivers.ContainsKey(id) && LockSystem.LockQuery.GetControlLockOwner(id)==Guard(id);
    static string Pilot(Guid id)
    {
        string holder=LockSystem.LockQuery.GetControlLockOwner(id);
        return holder==Guard(id)?"":holder??"";
    }
    string State(Guid id)=>!parked.ContainsKey(id)?"2":Parked(id)?"0":"1";
    IEnumerable<Guid> Fleet(ClientStructure c,bool admin)
    {
        var ids=admin?parked.Keys.Concat(viewers.Keys.Where(x=>x.Authenticated)
            .SelectMany(x=>LockSystem.LockQuery.GetAllControlLocks(x.PlayerName)).Select(x=>x.VesselId)).Distinct()
            :parked.Keys.Where(id=>OwnerProof(c,id)!=null);
        return ids.OrderByDescending(id=>Pilot(id)!="").ThenBy(NameOf,StringComparer.OrdinalIgnoreCase).ThenBy(x=>x);
    }

    string SetPilot(Guid id,string name,ClientStructure pilot)
    {
        var entry=parked[id];
        var pilots=entry.Pilots==null?new Dictionary<string,byte[]>():new Dictionary<string,byte[]>(entry.Pilots);
        if(pilot==null)
        {
            if(!pilots.Remove(name))return "Retry";
        }
        else
        {
            if(!pilot.Authenticated || !viewers.ContainsKey(pilot) || name!=pilot.PlayerName ||
               IdentityProof(pilot,id) is not { } identity || OwnerProof(pilot,id)!=null ||
               pilots.ContainsKey(name))return "LMP identity unavailable.";
            pilots.Add(name,identity.Hash);
        }
        Save(id,entry with {Pilots=pilots.Count==0?null:pilots});
        foreach(var pair in viewers)
            if(pair.Key.PlayerName==name && pair.Value.Target==id)pair.Value.Notified=false;
        return null;
    }

    void Manage(ClientStructure c,ModMsgData packet)
    {
        if(packet.Relay || packet.Data==null || packet.NumBytes is <1 or >1024 || packet.NumBytes>packet.Data.Length)return;
        var f=Encoding.ASCII.GetString(packet.Data,0,packet.NumBytes).Split('|');
        if(f.Length!=5 || !Guid.TryParseExact(f[0],"N",out _))return;
        string result;
        try{result=Management(c,f[1],f[2],f[3],f[4]);}
        catch(FormatException){result="error|Retry";}
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or CryptographicException)
        {result="error|Storage error.";}
        var reply=ServerContext.ServerMessageFactory.CreateNewMessageData<ModMsgData>();
        reply.ModName=VesselPin.Management;
        reply.Relay=false;
        reply.Reliable=true;
        reply.Data=Encoding.ASCII.GetBytes(f[0]+"|"+result);
        reply.NumBytes=reply.Data.Length;
        MessageQueuer.SendToClient<ModSrvMsg>(c,reply);
    }

    Dictionary<string,ClientStructure> EligiblePilots(Guid id)=>
        viewers.Keys.Where(x=>x.Authenticated && IdentityProof(x,id)!=null && OwnerProof(x,id)==null)
            .GroupBy(x=>x.PlayerName).Where(g=>g.Count()==1).ToDictionary(g=>g.Key,g=>g.First());

    void PermissionChat(ClientStructure c,string[] args)
    {
        string cmd=args[0];
        int page=1;
        if(((cmd=="!vessels" && args.Length==2) || (cmd=="!pilots" && args.Length==3)) &&
           (!int.TryParse(args[^1],out page) || page<1 || page>100000)){Usage(c,cmd);return;}
        if(cmd=="!vessels")
        {
            var ships=Fleet(c,false).Skip((page-1)*PageSize).Take(PageSize+1).ToArray();
            var names=ships.Take(PageSize)
                .Select(x=>
                {
                    var name=NameOf(x);
                    return (name=="" || name.StartsWith("#autoLOC_",StringComparison.Ordinal)?Local(c,"Vessel"):name)+" "+UniqueId(x);
                }).ToArray();
            Reply(c,"Permissions",names.Length==0?"No vessel confirmed.":string.Join(" • ",names),
                "• !pilots ID • !allow ID • !revoke ID • !resetpin ID confirm • !makepublic ID confirm"+
                (ships.Length>PageSize?" • !vessels "+(page+1):""));
            return;
        }
        if(!ResolveVessel(args[1],out var id)){Usage(c,cmd,"Vessel ID missing, ambiguous or different.");return;}
        if(OwnerProof(c,id)==null){Reply(c,DenyOwner);return;}
        if(cmd=="!pilots" || args.Length==2 && cmd is ("!allow" or "!revoke"))
        {
            var trusted=parked[id].Pilots;
            var allowed=(trusted?.Keys.AsEnumerable()??Enumerable.Empty<string>())
                .OrderBy(x=>x).Skip((page-1)*PageSize).Take(PageSize+1).ToArray();
            var available=EligiblePilots(id).Keys.Where(n=>trusted?.ContainsKey(n)!=true)
                .OrderBy(x=>x).Skip((page-1)*PageSize).Take(PageSize+1).ToArray();
            var key=UniqueId(id);
            var next=allowed.Length>PageSize || available.Length>PageSize?" • !pilots "+key+" "+(page+1):"";
            string Choices(string[] names)=>string.Join(", ",names.Take(PageSize).DefaultIfEmpty("—"));
            Reply(c,"Trusted pilots",Choices(allowed)+" • !revoke "+key+" PLAYER •",
                "Allow",Choices(available)+" • !allow "+key+" PLAYER"+next);
            return;
        }
        if(cmd is "!resetpin" or "!makepublic")
        {
            if(!Parked(id)){Reply(c,"Vessel or player busy.");return;}
            var record=parked[id];
            if(cmd=="!makepublic")
            {
                Save(id,null);
                ReleaseGuard(id);
                Reply(c,"Protection removed. Anyone can fly this vessel.");
                return;
            }
            var proof=IdentityProof(c,id);
            if(!record.Identity || proof==null){Reply(c,"Contact the host.");return;}
            var pin=Replacement(record);
            Save(id,CreateEntry(id,proof,pin) with {Pilots=record.Pilots});
            Reply(c,"New PIN",pin,"•",Short(id));
            return;
        }
        var name=string.Join(" ",args.Skip(2));
        var pilot=viewers.Keys.Where(x=>x.Authenticated && x.PlayerName==name).Take(2).ToArray();
        if(cmd=="!allow" && pilot.Length!=1){Usage(c,cmd,"LMP identity unavailable.");return;}
        var error=SetPilot(id,name,cmd=="!allow"?pilot[0]:null);
        if(error!=null)Usage(c,cmd,error);
        else Reply(c,"Permissions",Short(id),"Saved");
    }

    const int PageSize=5;
    string Management(ClientStructure c,string action,string scope,string target,string arg)
    {
        var view=View(c);
        bool host=scope=="host";
        if(host)
        {
            if(action=="pair")return PairHost(c,arg);
            if(!IsHost(c))return "pair";
            if(action is "staff" or "appoint" or "reference" or "dismiss" or "password" or "disable" or "reload")
                return HostManagement(c,view,action,arg);
        }
        bool admin=host || scope=="admin";
        if(!admin && scope!="own")return "error|Retry";
        if(action=="logout")
        {
            view.ConsoleHelp=false;
            view.AdminUntil=default;
            view.Challenge=null;
            view.Selected=null;
            return "ok";
        }
        if(admin && !host)
        {
            if(action=="login")return Authenticate(c,view,arg);
            if(view.AdminUntil<=DateTime.UtcNow)
            {
                view.ConsoleHelp=false;
                if(adminKey==null)return "error|Admin disabled";
                view.Challenge=RandomNumberGenerator.GetBytes(32);
                view.ChallengeUntil=DateTime.UtcNow.AddMinutes(2);
                return "challenge|"+Convert.ToBase64String(adminSalt)+"|"+Convert.ToBase64String(view.Challenge);
            }
            view.AdminUntil=DateTime.UtcNow.AddMinutes(15);
        }
        if(action=="tips" && admin)return host || view.ConsoleHelp?"tips|host":"tips";
        if(action=="console" && admin && (host || view.ConsoleHelp))
            return "console|/rvs help     /rvs menu     /rvs pair|"+string.Join("|",HostActions.Where(x=>x.Syntax!="admin reload").Select(x=>"/rvs "+x.Syntax));
        if(action is "list" or "detail")
        {
            if(!int.TryParse(arg,out int page) || page<0 || page>100000)return "error|Retry";
            if(action=="list")
            {
                view.Selected=null;
                var ids=Fleet(c,admin).Skip(page*PageSize).Take(PageSize+1).ToArray();
                var rows=ids.Take(PageSize).Select(id=>id.ToString("N")+","+Encode(NameOf(id))+","+State(id));
                return "list|"+(ids.Length>PageSize?"1":"0")+"|"+string.Join("|",rows);
            }
        }
        if(!Guid.TryParseExact(target,"N",out var id))return "error|No vessel confirmed.";
        if(!parked.TryGetValue(id,out var entry))
        {
            if(admin && action=="detail" && Pilot(id)!="")
                return "detail|0|2||"+Encode(Pilot(id))+"||";
            return "error|No vessel confirmed.";
        }
        var owner=OwnerProof(c,id);
        if(!admin && owner==null)return "error|Owner access required.";
        if(action=="detail")
        {
            view.Selected=entry;
            view.SelectedId=id;
            var online=EligiblePilots(id);
            var names=(entry.Pilots?.Keys.AsEnumerable()??Enumerable.Empty<string>())
                .OrderBy(n=>n).Concat(online.Keys.Where(n=>entry.Pilots?.ContainsKey(n)!=true).OrderBy(n=>n))
                .Skip(int.Parse(arg)*PageSize).Take(PageSize+1).ToArray();
            view.Choices=names.Take(PageSize).ToDictionary(n=>n,n=>online.GetValueOrDefault(n));
            var rows=view.Choices.Select(pair=>Encode(pair.Key)+","+(entry.Pilots?.ContainsKey(pair.Key)==true?"1":"0")+","+(pair.Value==null?"0":"1"));
            string parent=admin?Details(id,entry).Owner:c.PlayerName;
            return string.Join("|","detail",names.Length>PageSize?"1":"0",State(id),Encode(parent),
                Encode(Pilot(id)),entry.Source?.ToString("N")??"",string.Join("|",rows));
        }
        if(view.SelectedId!=id || !ReferenceEquals(view.Selected,entry))return "error|Retry";
        if(action=="show" && admin)
        {
            var pin=Details(id,entry).Pin;
            return VesselPin.Valid(pin)?"pin|"+pin:"error|PIN unavailable";
        }
        view.Selected=null;
        if(host && action=="clear")return ClearProtection(id)?"ok":"error|Retry";
        if(action is "allow" or "revoke" or "recover")
        {
            string name=Decode(arg);
            if(view.Choices==null || !view.Choices.TryGetValue(name,out var who))return "error|Retry";
            if(action=="recover")
            {
                if(!admin || who==null || !viewers.ContainsKey(who) || !who.Authenticated || who.PlayerName!=name ||
                   !Recover(id,name))return "error|Vessel or player busy.";
            }
            else
            {
                if(action=="allow" && who==null)return "error|Retry";
                var error=SetPilot(id,name,action=="allow"?who:null);
                if(error!=null)return "error|"+error;
            }
        }
        else
        {
            if(!Parked(id))return "error|Vessel or player busy.";
            if(action=="clear")
            {
                Save(id,null);
                ReleaseGuard(id);
            }
            else if(!admin && action=="reset" && entry.Identity)
            {
                var proof=IdentityProof(c,id);
                if(proof==null)return "error|LMP identity unavailable.";
                var pin=Replacement(entry);
                Save(id,CreateEntry(id,proof,pin) with {Pilots=entry.Pilots});
                return "pin|"+pin;
            }
            else return "error|Owner access required.";
        }
        if(admin)Console.WriteLine($"RVS {DateTime.UtcNow:O} ADMIN {c.PlayerName} {action} {id}");
        return "ok";
    }
}
