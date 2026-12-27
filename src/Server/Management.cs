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

public sealed partial class VesselSecurityPlugin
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
        return ids.Where(id=>!Retiring(id)).OrderByDescending(id=>Pilot(id)!="").ThenBy(NameOf,StringComparer.OrdinalIgnoreCase).ThenBy(x=>x);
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
        SendManagement(c,f[0]+"|"+result);
    }

    static void SendManagement(ClientStructure c,string message)
    {
        var reply=ServerContext.ServerMessageFactory.CreateNewMessageData<ModMsgData>();
        reply.ModName=VesselPin.Management;
        reply.Relay=false;
        reply.Reliable=true;
        reply.Data=Encoding.ASCII.GetBytes(message);
        reply.NumBytes=reply.Data.Length;
        MessageQueuer.SendToClient<ModSrvMsg>(c,reply);
    }

    Dictionary<string,ClientStructure> EligiblePilots(Guid id)=>
        viewers.Keys.Where(x=>x.Authenticated && IdentityProof(x,id)!=null && OwnerProof(x,id)==null)
            .GroupBy(x=>x.PlayerName).Where(g=>g.Count()==1).ToDictionary(g=>g.Key,g=>g.First());

    record ChatPilot(Guid Vessel,Entry Record,string Name,ClientStructure Client);

    static bool Selection(string value,out int number)=>
        int.TryParse(value,out number) && number>0 && value==number.ToString();

    string ShipKey(Guid id)=>parked[id].Number>0?parked[id].Number.ToString():UniqueId(id);
    string ShipLabel(Guid id)=>parked.TryGetValue(id,out var ship) && ship.Number>0?"#"+ship.Number+" ":"";

    static int Number<T>(List<T> list,T item)
    {
        int index=list.IndexOf(item);
        if(index>=0)return index+1;
        list.Add(item);
        return list.Count;
    }

    string Renumber(Guid id,string number)
    {
        if(!VesselPin.ValidNumber(number))return "Choose a number from 1 to 999.";
        if(HasControls(id)!=true)return "Debris or no command part.";
        int n=int.Parse(number);
        if(parked[id].Number==n)return null;
        if(parked.Values.Any(e=>e.Number==n))return "Number in use.";
        Save(id,parked[id] with {Number=n},true);
        return null;
    }

    string FleetOwner(Guid id)=>parked.TryGetValue(id,out var entry)?Details(id,entry).Owner:"";

    bool MatchesFleet(Guid id,string query,bool admin)
    {
        if(query=="")return true;
        bool Has(string text)=>text.Contains(query,StringComparison.OrdinalIgnoreCase);
        if(query.StartsWith("#"))return parked.TryGetValue(id,out var ship) && ship.Number>0 && ship.Number.ToString()==query[1..];
        return Has(NameOf(id)) || Has(id.ToString("N")) || Has(id.ToString()) ||
               admin && (Has(Pilot(id)) || Has(FleetOwner(id)));
    }

    void PermissionChat(ClientStructure c,string[] args)
    {
        string cmd=args[0];
        var view=View(c);
        int page=1;
        bool listShips=cmd=="!vessels" && (args.Length==1 || args.Length==2 && args[1].Length<8);
        bool listPilots=cmd=="!pilots" || cmd=="!vessels" && !listShips;
        if(((listShips && args.Length==2) || (listPilots && args.Length==3)) &&
           (!int.TryParse(args[^1],out page) || page<1 || page>100000)){Usage(c,cmd);return;}
        if(listShips)
        {
            var ships=Fleet(c,false).Skip((page-1)*PageSize).Take(PageSize+1).ToArray();
            view.ListedShips.Clear();
            view.ListedShips.UnionWith(ships.Take(PageSize));
            var names=ships.Take(PageSize)
                .Select(x=>
                {
                    var name=NameOf(x);
                    if(name=="" || name.StartsWith("#autoLOC_",StringComparison.Ordinal))name=Local(c,"Vessel");
                    return ShipLabel(x)+name+" "+UniqueId(x);
                }).ToArray();
            Reply(c,"Permissions",names.Length==0?"No protected vessels on this page.":string.Join(" • ",names),
                (names.Length==0?"":"• !pilots "+ShipKey(ships[0]))+
                (ships.Length>PageSize?" • !vessels "+(page+1):""));
            return;
        }
        Guid id;
        bool numbered=args[1].Length<8 && cmd is ("!pilots" or "!allow" or "!revoke" or "!number");
        if(numbered)
        {
            int number=VesselPin.ValidNumber(args[1])?int.Parse(args[1]):0;
            if(number==0 || (id=parked.FirstOrDefault(pair=>pair.Value.Number==number).Key)==Guid.Empty)
            {Reply(c,"Refresh and try again.","!vessels");return;}
        }
        else if(!ResolveVessel(args[1],out id)){Usage(c,cmd,"Vessel ID missing, ambiguous or different.");return;}
        if(Retiring(id)){Reply(c,"Refresh and try again.","!vessels");return;}
        if(OwnerProof(c,id)==null){Reply(c,DenyOwner);return;}
        if(cmd=="!number")
        {
            if(numbered && !view.ListedShips.Contains(id)){Reply(c,"Refresh and try again.","!vessels");return;}
            var problem=Renumber(id,args[2]);
            if(problem!=null)Reply(c,problem,"!vessels");
            else Reply(c,"Saved",ShipLabel(id)+UniqueId(id));
            return;
        }
        if(listPilots || args.Length==2 && cmd is ("!allow" or "!revoke"))
        {
            var trusted=parked[id].Pilots;
            var allowed=(trusted?.Keys.AsEnumerable()??Enumerable.Empty<string>())
                .OrderBy(x=>x).Skip((page-1)*PageSize).Take(PageSize+1).ToArray();
            var eligible=EligiblePilots(id);
            var available=eligible.Keys.Where(n=>trusted?.ContainsKey(n)!=true)
                .OrderBy(x=>x).Skip((page-1)*PageSize).Take(PageSize+1).ToArray();
            var key=UniqueId(id);
            string shipNumber=ShipKey(id);
            var next=allowed.Length>PageSize || available.Length>PageSize?" • !pilots "+shipNumber+" "+(page+1):"";
            view.ChatPilots.Clear();
            string Choices(string[] names,bool grant)
            {
                if(names.Length==0)return "—";
                if(!VesselPin.ValidNumber(shipNumber))return string.Join(", ",names.Take(PageSize))+(grant?" • !allow ":" • !revoke ")+key+" PLAYER";
                var items=new List<string>();
                foreach(string player in names.Take(PageSize))
                {
                    int n=Number(view.PilotNumbers,player);
                    view.ChatPilots[n]=new ChatPilot(id,parked[id],player,grant?eligible[player]:null);
                    items.Add(n+". "+player);
                }
                return string.Join(", ",items)+(grant?" • !allow ":" • !revoke ")+shipNumber+" "+Number(view.PilotNumbers,names[0]);
            }
            Reply(c,"Vessel",ShipLabel(id)+key,"•","Trusted pilots",Choices(allowed,false),"•","Allow",Choices(available,true)+next,
                Parked(id)?"• !resetpin "+key+" confirm • !makepublic "+key+" confirm":"");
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
        var name=args[2];
        ClientStructure pilot=null;
        if(numbered)
        {
            if(!Selection(name,out int n) || !view.ChatPilots.TryGetValue(n,out var choice) ||
               choice.Vessel!=id || !ReferenceEquals(parked[id],choice.Record) ||
               (cmd=="!allow")!=(choice.Client!=null) ||
               choice.Client!=null && (!EligiblePilots(id).TryGetValue(choice.Name,out var current) ||
                                       !ReferenceEquals(current,choice.Client)))
            {Reply(c,"Refresh and try again.","!pilots "+args[1]);return;}
            name=choice.Name;
            pilot=choice.Client;
        }
        else if(cmd=="!allow" && !EligiblePilots(id).TryGetValue(name,out pilot))
        {Usage(c,cmd,"LMP identity unavailable.");return;}
        var error=SetPilot(id,name,pilot);
        if(error!=null)Usage(c,cmd,error);
        else Reply(c,"Saved",Short(id),"•",pilot==null?"Revoke":"Allow",name+" • !pilots "+ShipKey(id));
    }

    const int PageSize=5;
    string Management(ClientStructure c,string action,string scope,string target,string arg)
    {
        var view=View(c);
        bool host=scope=="host";
        bool admin=host || scope=="admin";
        if(!admin && scope!="own")return "error|Retry";
        if(action=="logout")
        {
            EndSession(view);
            return "ok";
        }
        if(host && action=="leave")
        {
            view.HostUntil=default;
            view.Staff=null;
            if(view.HostChallenge)view.Challenge=null;
            return "ok";
        }
        if(admin)
        {
            var response=CheckSession(c,view,action,arg,host);
            if(response!=null)return response;
        }
        if(host && action is ("staff" or "welcome" or "dismiss" or "password" or "hostpassword" or "disable"))
            return HostManagement(c,view,action,arg);
        if(action=="tips" && admin)return host?"tips|host":"tips";
        if(action=="console" && host)
            return "console|/vs|/vs password|/vs admins|/vs vessels|/vs help|/vs welcome";
        if(action is "list" or "detail")
        {
            if(!int.TryParse(arg,out int page) || page<0 || page>100000)return "error|Retry";
            if(action=="list")
            {
                view.Selected=null;
                bool search=target.StartsWith("#",StringComparison.Ordinal) && target.Length>1;
                if(search && (target.Length<3 || target[2]!=':' || !"*012".Contains(target[1])))return "error|Retry";
                string query=search?Decode(target[3..]).Trim():"";
                if(query.Length>64)return "error|Retry";
                var ids=Fleet(c,admin).Where(x=>!search || ((target[1]=='*' || State(x)[0]==target[1]) &&
                    MatchesFleet(x,query,admin))).Skip(page*PageSize).Take(PageSize+1).ToArray();
                var rows=ids.Take(PageSize).Select(x=>x.ToString("N")+","+Encode(NameOf(x))+","+State(x)+
                    (search || target=="#"?","+(parked.ContainsKey(x)?ShipKey(x):""):"")+
                    (search && admin?","+Encode(FleetOwner(x))+","+Encode(Pilot(x)):""));
                return "list|"+(ids.Length>PageSize?"1":"0")+"|"+string.Join("|",rows);
            }
        }
        if(!Guid.TryParseExact(target,"N",out var id) || Retiring(id))return "error|No vessel confirmed.";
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
        if(action=="number" && !admin)
        {
            var problem=Renumber(id,arg);
            return problem==null?"ok":"numbererror|"+problem;
        }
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
        if(admin)Console.WriteLine($"Vessel Security {DateTime.UtcNow:O} ADMIN {c.PlayerName} {action} {id}");
        return "ok";
    }
}
