using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using LmpCommon.Message.Data;
using LmpCommon.Locks;
using LmpCommon.Message.Data.Chat;
using LmpCommon.Message.Data.Lock;
using LmpCommon.Message.Data.Vessel;
using LmpCommon.Message.Interface;
using LmpCommon.Message.Server;
using LmpCommon.Message.Types;
using Server.Client;
using Server.Command;
using Server.Context;
using Server.Plugin;
using Server.Server;
using Server.System;

[assembly:System.Reflection.AssemblyVersion("1.0.0.0")]
[assembly:System.Reflection.AssemblyInformationalVersion("1.0.0-rc.1")]

public sealed partial class VesselSecurityPlugin : LmpPlugin
{
    public record Entry(byte[] Salt, byte[] Hash, byte[] Owner, int Digits, byte[] SealedPin=null,bool Identity=false,Guid? Source=null,byte[] Screen=null,Dictionary<string,byte[]> Pilots=null,byte[] Details=null,int Number=0,bool Removing=false)
    {
        public bool NeedsReset() => Digits!=VesselPin.Length;
    }
    readonly HashSet<ClientStructure> warned = new(ReferenceEqualityComparer.Instance);
    readonly Dictionary<ClientStructure,Viewer> viewers = new(ReferenceEqualityComparer.Instance);
    readonly object gate = new();
    Dictionary<Guid, Entry> parked = new();
    readonly Dictionary<Guid,ClientStructure> drivers = new();
    string path;
    bool ready;
    DateTime next;
    static string Guard(Guid id) => "RVS-" + id.ToString("N");
    static byte[] Digest(string pin, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(pin,salt,600000,HashAlgorithmName.SHA256,32);
    static string GeneratePin() => RandomNumberGenerator.GetInt32(10000).ToString("D4",System.Globalization.CultureInfo.InvariantCulture);

    public override void OnServerStart()
    {
        lock(gate)
        {
            ready=false;
            drivers.Clear();
            warned.Clear();
            viewers.Clear();
            boardingCommits.Clear();
            next=default;
            path=Path.Combine(ServerContext.UniverseDirectory,"RVS","locks.json");
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                LoadControlModules();
                LoadLocks();
                LoadIdentityKey();
            }
            catch(Exception e)
            {
                Console.WriteLine("Vessel Security ERROR: storage unavailable. Control blocked. Restore the universe backup. "+e.GetType().Name);
                return;
            }
            LoadAdmin();
            LoadHost();
            welcomeEnabled=!File.Exists(WelcomeOffPath);
            ready=true;
            foreach(var name in new[]{"vs","rvs"})
            {
                var command=new CommandDefinition(name,Admin,"Vessel Security. Type /vs for the menu.");
                var registered=CommandHandler.Commands.AddOrUpdate(name,command,(_,old)=>old.Func.Target is VesselSecurityPlugin ? command : old);
                if(registered!=command)Console.WriteLine($"Vessel Security could not register /{name}. That command is already in use.");
            }
            Console.WriteLine($"Vessel Security ready, {parked.Count} locks. Type /vs for the menu.");
        }
    }

    bool Admin(string input)
    {
        var args=(input??"").Split(' ',StringSplitOptions.RemoveEmptyEntries);
        if(args.Length==0)args=new[]{"menu"};
        args[0]=args[0].ToLowerInvariant();
        if(args[0]=="password" && args.Length>1)
        {
            Console.WriteLine("Run /vs password alone. Wait for the hidden prompt.");
            return false;
        }
        if(args.Length>=2 && args[0] is ("admin" or "host"))args[1]=args[1].ToLowerInvariant();
        if(args.Length>=2 && args[0] is ("admin" or "host") && args[1]=="password")
        {
            if(args.Length==2)return PromptAdminPassword(args[0]=="host");
            Console.WriteLine("Use /vs password alone. LMP logs command arguments. Wait for the hidden prompt.");
            return false;
        }
        if(args.Length==1 && args[0] is ("menu" or "password" or "admins" or "vessels" or "recover" or "makepublic" or "clear") ||
           args.Length==2 && (args[0]=="recover" && !HelpToken(args[1]) ||
           args[0]=="admin" && args[1]=="revoke"))
            return GuidedCommand(args);
        lock(gate)
        {
            if(!ready) return false;
            if(HelpToken(args[0]) || args.Length==2 && HelpToken(args[1]))
            {
                HostHelp();
                return true;
            }
            if(args[0]=="welcome")
            {
                if(args.Length>2 || args.Length==2 && !SetWelcome(args[1].ToLowerInvariant()))
                {
                    Console.WriteLine("Use /vs welcome on or /vs welcome off. Check server storage if saving fails.");
                    return false;
                }
                Console.WriteLine("Vessel Security welcome message is "+(welcomeEnabled?"on":"off")+".");
                return true;
            }
            if(args[0]=="admin")
            {
                if(args.Length==2 && args[1]=="disable")return DisableAdmin();
                if(args.Length>1)return SessionAdmin(args);
                HostHelp();
                return true;
            }
            if(args.Length==1 && args[0]=="list")
            {
                Console.WriteLine("Vessel Security | Protected vessels: "+parked.Count);
                foreach(var pair in parked)
                {
                    string pilot=Pilot(pair.Key);
                    string state=Parked(pair.Key)?"parked":pilot==""?"waiting for sync":"pilot "+pilot;
                    Console.WriteLine($"{ShipLabel(pair.Key)}{pair.Key}  {TerminalName(pair.Key)}  {state}  {(pair.Value.NeedsReset()?"reset required":"")}");
                }
                return true;
            }
            if(args.Length>=3 && args[0]=="recover" && Guid.TryParse(args[1],out var recoverId))
                return Recover(recoverId,string.Join(" ",args.Skip(2)));
            if(args.Length!=2 || args[0] is not ("clear" or "makepublic") || !Guid.TryParse(args[1],out var id) || !parked.ContainsKey(id))
            {
                Console.WriteLine("Use /vs to choose an action or /vs help for instructions.");
                return false;
            }
            return ClearProtection(id);
        }
    }

    void Save(Guid id, Entry entry,bool renumber=false)
    {
        var copy=new Dictionary<Guid,Entry>(parked);
        if(entry==null)copy.Remove(id);
        else
        {
            if(!renumber && parked.TryGetValue(id,out var old))entry=entry with {Number=old.Number};
            else if(entry.Number==0 && HasControls(id)==true)entry=entry with {Number=NextNumber()};
            copy[id]=entry;
        }
        Persist(copy);
        InvalidateAccess(id,entry);
    }

    void InvalidateAccess(Guid id,Entry entry)
    {
        hot.Remove(id);
        if(entry==null){removals.Remove(id);observed.Remove(id);spawn.Remove(id);}
        foreach(var view in viewers.Values)
        {
            if(entry==null || entry.Identity)view.Keys.Remove(id);
            view.Changed.Remove(id);
            if(view.Target==id)view.Notified=false;
            view.ListedShips.Remove(id);
            if(view.SelectedId==id){view.Selected=null;view.Choices=null;}
            if(view.ChatPilots.Values.Any(p=>p.Vessel==id))view.ChatPilots.Clear();
        }
    }

    string Local(ClientStructure c,string key)=>Words.Get(View(c).Language,key);
    void Reply(ClientStructure c,params string[] parts)
    {
        var data=ServerContext.ServerMessageFactory.CreateNewMessageData<ChatMsgData>();
        data.From="Server";
        data.Text="[Vessel Security] "+string.Join(" ",parts.Select(key=>Local(c,key)));
        data.Relay=false;
        MessageQueuer.SendToClient<ChatSrvMsg>(c,data);
    }

    // Each parked craft needs a unique LMP lock holder.
    void Reserve(Guid id)
    {
        var owner=LockSystem.LockQuery.GetControlLockOwner(id);
        if(drivers.TryGetValue(id,out var c) && owner==c.PlayerName) return;
        drivers.Remove(id);
        if(Retiring(id) && observed.Contains(id))return;
        if(owner==Guard(id)) return;
        LockSystemSender.SendLockAcquireMessage(null,new LockDefinition(LockType.Control,Guard(id),id),true);
        Console.WriteLine("Vessel Security reserved "+id);
    }

    public override void OnUpdate()
    {
        lock(gate)
        {
            if(!ready || DateTime.UtcNow<next) return;
            next=DateTime.UtcNow.AddMilliseconds(250);
            try{Sweep(DateTime.UtcNow);}
            catch(Exception e) when(e is IOException or UnauthorizedAccessException){Console.WriteLine("Vessel Security cleanup delayed. Check storage.");}
            foreach(var id in parked.Keys) Reserve(id);
            CompleteBoardings();
            foreach(var (client,view) in viewers)
            {
                if(view.AdminUntil!=default && view.AdminUntil<=DateTime.UtcNow)SignOut(client,view);
                else if(view.HostUntil!=default && view.HostUntil<=DateTime.UtcNow)
                {
                    view.HostUntil=default;
                    view.Staff=null;
                    SendManagement(client,"session|host");
                }
                if(view.WelcomeAt<=DateTime.UtcNow)
                {
                    view.WelcomeAt=DateTime.MaxValue;
                    if(welcomeEnabled && client.Authenticated)
                        Reply(client,"Vessel PINs are enabled. Type !help in chat or open LMP → Vessel Security if installed.");
                }
                NotifyViewer(client,view);
            }
        }
    }

    public override void OnClientDisconnect(ClientStructure c)
    {
        lock(gate)
        {
            warned.Remove(c);
            viewers.Remove(c);
            foreach(var id in drivers.Where(x=>ReferenceEquals(c,x.Value)).Select(x=>x.Key).ToArray())
                drivers.Remove(id);
        }
    }

    sealed class Viewer
    {
        public readonly Dictionary<Guid,Proof> Keys=new();
        public readonly HashSet<Guid> Changed=new();
        public DateTime? WelcomeAt;
        public int AutoLanguage;
        public int? SelectedLanguage;
        public int Language=>SelectedLanguage??AutoLanguage;
        public bool HostChallenge;
        public DateTime HostUntil,AdminUntil,ChallengeUntil;
        public byte[] Challenge;
        public readonly HashSet<Guid> ListedShips=new();
        public readonly List<string> PilotNumbers=new();
        public readonly Dictionary<int,ChatPilot> ChatPilots=new();
        public Entry Selected;
        public Guid SelectedId;
        public Dictionary<string,ClientStructure> Choices;
        public Dictionary<string,ClientStructure> Staff;
        public Boarding Board;
        public Departure Departing;
        public Guid LastEva,SavedEva;
        public bool ProtectedBoard;
        public DateTime SaveUntil,ReleasedUntil,ReceivedUntil;
        public Guid Target,LastContact,ReloadTarget;
        public DateTime ReloadAt;
        public DateTime ContactAgain;
        public DateTime PromptAt;
        public bool Notified, Panel;
    }

    Viewer View(ClientStructure c)
    {
        if(!viewers.TryGetValue(c,out var view))viewers.Add(c,view=new Viewer());
        return view;
    }

    public override void OnClientAuthenticated(ClientStructure c)
    {
        lock(gate)
        {
            View(c);
            try{RememberOwner(c);}
            catch(Exception e) when(e is IOException or UnauthorizedAccessException or CryptographicException)
            {Console.WriteLine("Vessel Security: owner details update deferred.");}
        }
    }

    // LMP identifies the spectated holder in the status text.
    Guid Watching(ClientStructure c,out bool occupied)
    {
        occupied=false;
        var status=c.PlayerStatus;
        const string prefix="Spectating ";
        string text=status?.StatusText;
        if(!c.Authenticated || text==null || !text.StartsWith(prefix,StringComparison.Ordinal) ||
           !string.IsNullOrEmpty(status.VesselText) || !LockSystem.LockQuery.SpectatorLockExists(c.PlayerName) ||
           LockSystem.LockQuery.GetAllControlLocks(c.PlayerName).Any())return Guid.Empty;
        string holder=text[prefix.Length..];
        if(holder.Length==0)return Guid.Empty;
        if(holder.StartsWith("RVS-",StringComparison.Ordinal) &&
           Guid.TryParseExact(holder[4..],"N",out var id) && parked.ContainsKey(id) &&
           !Retiring(id) && Guard(id)==holder && LockSystem.LockQuery.GetControlLockOwner(id)==holder &&
           !drivers.ContainsKey(id))return id;
        var locks=LockSystem.LockQuery.GetAllControlLocks(holder).Take(2).ToArray();
        if(locks.Length!=1 || !parked.ContainsKey(locks[0].VesselId))return Guid.Empty;
        occupied=true;
        return locks[0].VesselId;
    }


    void NotifyViewer(ClientStructure c,Viewer view)
    {
        UpdateBoarding(c,view);
        RefreshRejectedMerge(c,view);
        if(view.Panel || !c.Authenticated)return;
        var target=Watching(c,out var occupied);
        if(occupied)target=Guid.Empty;
        if(view.Target!=target)
        {
            view.Target=target;
            view.Notified=false;
            view.PromptAt=DateTime.UtcNow.AddSeconds(1);
        }
        if(target==Guid.Empty || view.Notified || DateTime.UtcNow<view.PromptAt)return;
        if(view.LastContact!=target || DateTime.UtcNow>=view.ContactAgain)LockedHint(c,target);
        view.Notified=true;
    }

    string TakeControl(ClientStructure c,Guid id,string pin,bool ownerAccess)
    {
        if(Retiring(id))return "No vessel confirmed.";
        if(!parked.TryGetValue(id,out var entry))return "No lock on this vessel.";
        if(!ownerAccess && entry.NeedsReset())return "Ask the owner to reset the PIN or the host to clear protection.";
        Reserve(id);
        if(LockSystem.LockQuery.GetAllControlLocks(c.PlayerName).Any() || drivers.ContainsKey(id))
            return "Vessel or player busy.";
        if(!ownerAccess && !CheckPin(id,entry,pin))
        {
            return "E01 - Incorrect PIN.";
        }
        if(View(c).ReloadTarget==id)RefreshRejectedMerge(c,View(c),true);
        LockSystemSender.SendLockAcquireMessage(c,new LockDefinition(LockType.Control,c.PlayerName,id),true);
        drivers[id]=c;
        ConfirmBoarding(c,id,entry);
        Console.WriteLine("Vessel Security granted "+id);
        return "Access granted until exit.";
    }

    bool IsOwner(Guid id,byte[] key) => key!=null && parked.TryGetValue(id,out var e) &&
        e.Owner!=null && CryptographicOperations.FixedTimeEquals(e.Owner,key);


    void Panel(ClientStructure c, ModMsgData packet)
    {
        if(packet.Relay || packet.NumBytes<1 || packet.NumBytes>180 || packet.Data==null ||
           packet.NumBytes>packet.Data.Length) return;
        var f=Encoding.ASCII.GetString(packet.Data,0,packet.NumBytes).Split('|');
        if(f.Length!=5 || !Guid.TryParseExact(f[0],"N",out var id) || id==Guid.Empty ||
           !Guid.TryParseExact(f[1],"N",out _)) return;
        var view=View(c);
        view.Panel=true;
        if(f[2]=="status" && f[3].StartsWith("lang=",StringComparison.Ordinal)
           && Words.TryLanguage(f[3].Substring(5),out var language))view.AutoLanguage=language;
        bool numbered=f[4]=="#";
        var proof=OwnerProof(c,id,numbered?"":f[4],f[2]=="arm");
        var payload=f[2]=="arm"?f[3].Split('#',2):new[]{f[3]};
        var (result,pin)=Retiring(id)?("No vessel confirmed.",""):Operate(c,id,f[2],payload[0],proof,payload.Length==2?payload[1]:null);
        if(pin!="")View(c).Changed.Remove(id);
        else if(f[2]=="status" && View(c).Changed.Remove(id))result="PIN changed in chat.";
        var holder=LockSystem.LockQuery.GetControlLockOwner(id);
        bool active=!string.IsNullOrEmpty(holder) && holder!=Guard(id);
        if(parked.TryGetValue(id,out var record) && record.Identity)
            proof=OwnerProof(c,id);
        bool mine=IsOwner(id,proof?.Hash);
        string state;
        if(Retiring(id))state="watch";
        else if(numbered && !parked.ContainsKey(id) && HasControls(id)==false)state="uncommanded";
        else if(!parked.ContainsKey(id))
            state=!active?"sync":holder==c.PlayerName?"public":"watch";
        else if(!Denied(c,id))
            state=mine?"owner":"guest";
        else state=active?"watch":mine?"mine":Trusted(c,id)?"trusted":parked[id].NeedsReset()?"reset":"locked";
        if(state=="owner" && parked[id].NeedsReset())result="Old lock. Set a four-digit PIN.";
        if(f[2]=="status" && !active && !mine && record is {Identity:false, Owner:not null})
            result="Legacy proof available";
        var data=ServerContext.ServerMessageFactory.CreateNewMessageData<ModMsgData>();
        data.ModName=packet.ModName;
        data.Relay=false;
        data.Reliable=true;
        string body=string.Join("|",f[0],f[1],state,result,pin);
        if(numbered)body+="|"+(record?.Number>0?record.Number.ToString():"");
        data.Data=Encoding.ASCII.GetBytes(body);
        data.NumBytes=data.Data.Length;
        MessageQueuer.SendToClient<ModSrvMsg>(c,data);
    }

    bool Denied(ClientStructure c,Guid id) => parked.ContainsKey(id) &&
        (!drivers.TryGetValue(id,out var driver) || !ReferenceEquals(c,driver) ||
         !LockSystem.LockQuery.ControlLockBelongsToPlayer(id,c.PlayerName));

    public override void OnMessageReceived(ClientStructure c,IClientMessageBase msg)
    {
        if(msg==null || msg.Handled) return;
        lock(gate)
        {
            if(msg.Data is ModMsgData management && management.ModName==VesselPin.Management)
            {
                msg.Handled=true;
                if(ready && c.Authenticated)Manage(c,management);
                return;
            }
            if(msg.Data is ModMsgData packet && packet.ModName is VesselPin.Channel or "Retooled.RVS.2" or "Retooled.RVS.1")
            {
                msg.Handled=true;
                if(ready && c.Authenticated)
                {
                    if(packet.ModName!=VesselPin.Channel)
                    {
                        if(!packet.Relay && warned.Add(c))Reply(c,"Update the Vessel Security panel.","LMP >","Vessel Security");
                        return;
                    }
                    try{Panel(c,packet);}
                    catch(Exception e) when(e is IOException or CryptographicException){Console.WriteLine("Vessel Security storage failure: "+e.GetType().Name);}
                    catch(UnauthorizedAccessException){Console.WriteLine("Vessel Security cannot write the universe folder.");}
                }
                return;
            }
            if(msg.Data is ChatMsgData chat && chat.Text!=null)
            {
                var text=chat.Text.Trim();
                var args=text.Split((char[])null,StringSplitOptions.RemoveEmptyEntries);
                if(args.Length==0)return;
                if(args[0].Equals("/vs",StringComparison.OrdinalIgnoreCase) || args[0].Equals("/rvs",StringComparison.OrdinalIgnoreCase))
                {
                    msg.Handled=true;
                    chat.Relay=false;
                    chat.Text=string.Empty;
                    if(ready && c.Authenticated)Reply(c,UnknownCommand);
                    return;
                }
                bool isCommand=args[0][0]=='!';
                string suggestion=isCommand?null:ChatPrivacy.SlashSuggestion(args[0]);
                if(!isCommand && suggestion==null && !ChatPrivacy.Withhold(chat.Text))return;
                msg.Handled=true;
                chat.Relay=false;
                chat.Text=string.Empty;
                if(!ready || !c.Authenticated)return;
                if(suggestion!=null){Usage(c,suggestion,"E04 - Possible secret withheld.");return;}
                if(!isCommand){Reply(c,"E04 - Possible secret withheld.","!help");return;}
                string command=CommandName(args[0].ToLowerInvariant());
                if(command==null){Reply(c,UnknownCommand);return;}
                if(command is "!allow" or "!revoke")
                    args=text.Split((char[])null,3,StringSplitOptions.RemoveEmptyEntries);
                args[0]=command;
                try{Chat(c,args);}
                catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or CryptographicException)
                {Reply(c,"Storage error.","!status","Contact the host.");}
                return;
            }
            if(msg.Data is LmpCommon.Message.Data.PlayerStatus.PlayerStatusSetMsgData && ready && c.Authenticated)
                View(c).WelcomeAt??=welcomeEnabled?DateTime.UtcNow.AddSeconds(2):DateTime.MaxValue;
            if(msg.Data is LockReleaseMsgData release && release.Lock?.Type==LockType.Control &&
               (!ready || !c.Authenticated || release.Lock.PlayerName!=c.PlayerName || Denied(c,release.Lock.VesselId)))
            {
                msg.Handled=true;
                return;
            }
            if(ready && c.Authenticated && msg.Data is LockReleaseMsgData {Lock.Type:LockType.Control} released)
                TrackRelease(c,released.Lock.VesselId);
            if(msg.Data is LockAcquireMsgData request && request.Lock?.Type==LockType.Control)
            {
                var id=request.Lock.VesselId;
                if(!ready || !c.Authenticated || request.Lock.PlayerName!=c.PlayerName || Denied(c,id))
                {
                    msg.Handled=true;
                    if(ready && c.Authenticated) {if(parked.ContainsKey(id))Reserve(id);LockSystemSender.SendAllLocks(c);}
                }
            }
            if(ready && c.Authenticated && msg.Data is VesselSyncMsgData sync)
            {
                ExcludePendingEva(c,sync);
                return;
            }
            if(msg.Data is VesselBaseMsgData v && v.VesselMessageType!=VesselMessageType.Sync)
            {
                msg.Handled=true;
                if(!ready || !c.Authenticated)return;
                try{msg.Handled=BlockVessel(c,v);}
                catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
                {Reply(c,"Storage error.","Contact the host.");}
            }
        }
    }
}
