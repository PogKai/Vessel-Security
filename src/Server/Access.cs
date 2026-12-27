using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Server.Client;
using Server.System;

public sealed partial class VesselSecurityPlugin
{
    static string CommandName(string name)=>name switch
    {
        "!vessels" or "!pilots" or "!allow" or "!revoke" or "!number"=>name,
        "!language" or "!lang"=>"!language",
        "!security" or "!status"=>"!status",
        "!rvs" or "!help" or "!pinhelp"=>"!pinhelp",
        "!park" or "!lock"=>"!lock",
        "!pin" or "!unlock"=>"!unlock",
        "!owner" or "!resume"=>"!resume",
        "!unpark" or "!makepublic"=>"!makepublic",
        "!drive" or "!showpin" or "!resetpin" or "!changepin"=>name,
        _=>null
    };
    const string DenyOwner="Owner access required.";
    const string IdentityMissing="LMP identity unavailable.";
    const string BadFormat="E02 - Use exactly four digits.";
    static string Short(Guid id)=>id.ToString("N")[..8].ToUpperInvariant();
    void LockedHint(ClientStructure c,Guid id)
    {
        if(OwnerProof(c,id)!=null){Reply(c,"Vessel",ShipLabel(id)+Short(id),"Locked","• !unlock","Resume control");return;}
        if(Trusted(c,id)){Reply(c,"Vessel",ShipLabel(id)+Short(id),"Trusted pilot","• !unlock","Resume control");return;}
        if(parked[id].NeedsReset())Reply(c,"Vessel",ShipLabel(id)+Short(id),"Older lock. Ask the owner to reset the PIN or the host to clear it.","!resume KEY");
        else Reply(c,"Vessel",ShipLabel(id)+Short(id),"Locked","• !unlock PIN •","Enter the four-digit PIN","•","Never send digits alone.","• !language");
    }
    void SetLanguage(ClientStructure c,string[] args)
    {
        var view=View(c);
        if(args.Length==2 && args[1].Equals("auto",StringComparison.OrdinalIgnoreCase))view.SelectedLanguage=null;
        else if(args.Length==2 && Words.TryLanguage(args[1],out int lang))view.SelectedLanguage=lang;
        else
        {
            Reply(c,"Language","• !language CODE •",string.Join(" ",Words.Codes),"auto");
            return;
        }
        Reply(c,"Language",Words.Codes[view.Language],"• !help");
    }
    void ChatResult(ClientStructure c,string message)
    {
        switch(message)
        {
            case IdentityMissing:Reply(c,message,"Contact the host.");break;
            case "Access granted until exit.":Reply(c,"Access granted until you leave this vessel.");break;
            case "Ask the owner to reset the PIN or the host to clear protection.":Reply(c,"Older lock. Ask the owner to reset the PIN or the host to clear it.");break;
            case "Protection removed.":Reply(c,"Protection removed. Anyone can fly this vessel.");break;
            case "No lock on this vessel.":Reply(c,"Public");break;
            case "Resume control first.":Reply(c,"Take control first.","!unlock");break;
            default:Reply(c,message);break;
        }
    }

    sealed record Proof(byte[] Hash,byte[] Wrap,string Name=null);
    static Proof Derive(string token)
    {
        var bytes=Encoding.ASCII.GetBytes(token);
        return new Proof(SHA256.HashData(bytes),HMACSHA256.HashData(bytes,Encoding.ASCII.GetBytes("RVS PIN storage v1")));
    }
    Proof OwnerProof(ClientStructure c,Guid id,string token="",bool create=false)
    {
        if(!parked.TryGetValue(id,out var record))return create?IdentityProof(c,id):null;
        if(record.Identity)
        {
            var owner=IdentityProof(c,record.Source??id);
            return IsOwner(id,owner?.Hash)?owner:null;
        }
        var keys=View(c).Keys;
        if(token.Length is 64 or 24 && token.All(Uri.IsHexDigit))
        {
            var proof=Derive(token.Length==24?token.ToUpperInvariant():token);
            if(IsOwner(id,proof.Hash))return keys[id]=proof;
        }
        return keys.TryGetValue(id,out var saved) && IsOwner(id,saved.Hash)?saved:null;
    }

    Entry CreateEntry(Guid id,Proof proof,string pin)
    {
        var salt=RandomNumberGenerator.GetBytes(16);
        var blob=new byte[32];
        RandomNumberGenerator.Fill(blob.AsSpan(0,12));
        using var aes=new AesGcm(proof.Wrap);
        aes.Encrypt(blob.AsSpan(0,12),Encoding.ASCII.GetBytes(pin),blob.AsSpan(12,4),blob.AsSpan(16),id.ToByteArray());
        return new Entry(salt,Digest(pin,salt),proof.Hash,VesselPin.Length,blob,true,null,Screen(salt,pin),Details:SealDetails(id,proof.Name,pin));
    }
    static string ReadPin(Guid id,Entry entry,Proof proof)
    {
        if(entry.SealedPin==null || entry.NeedsReset())return "";
        var bytes=new byte[4];
        var blob=entry.SealedPin;
        using var aes=new AesGcm(proof.Wrap);
        try{aes.Decrypt(blob.AsSpan(0,12),blob.AsSpan(12,4),blob.AsSpan(16),bytes,(entry.Source??id).ToByteArray());}
        catch(CryptographicException){return "";}
        return Encoding.ASCII.GetString(bytes);
    }
    static bool Matches(Entry entry,string pin)=>CryptographicOperations.FixedTimeEquals(entry.Hash,Digest(pin,entry.Salt));
    static string Replacement(Entry old)
    {
        string pin;
        do{pin=GeneratePin();}while(Matches(old,pin));
        return pin;
    }

    (string message,string digits) Operate(ClientStructure c,Guid id,string action,string code,Proof proof,string number=null)
    {
        if(!ready || !c.Authenticated || id==Guid.Empty)return ("Unavailable.","");
        bool control=LockSystem.LockQuery.ControlLockBelongsToPlayer(id,c.PlayerName);
        bool mine=IsOwner(id,proof?.Hash);
        bool valid=VesselPin.Valid(code);
        if((action=="drive" || (action is "rotate" or "arm" && code!="")) && !valid)return (BadFormat,"");
        switch(action)
        {
            case "status":return ("","");
            case "drive":return (TakeControl(c,id,code,false),"");
            case "owner" when !mine && Trusted(c,id):return (TakeControl(c,id,"",true),"");
            case "owner" when mine:
                var result=TakeControl(c,id,"",true);
                if(result=="Access granted until exit.")UpgradeOwner(c,id,proof);
                return (result,"");
            case "arm" when control && proof==null:return (IdentityMissing,"");
            case "arm" when control && proof!=null:
                if(parked.ContainsKey(id))return ("Already protected.","");
                var controls=HasControls(id);
                if(controls==null)return ("Wait for sync and try again.","");
                if(!controls.Value)return ("Debris or no command part.","");
                if(number!=null && !VesselPin.ValidNumber(number))return ("Choose a number from 1 to 999.","");
                int selected=number==null?0:int.Parse(number);
                if(selected!=0 && parked.Values.Any(e=>e.Number==selected))return ("Number in use. Choose another or use Auto.","");
                var pin=code==""?GeneratePin():code;
                Save(id,CreateEntry(id,proof,pin) with {Number=selected});
                Remember(id,pin);
                drivers[id]=c;
                Console.WriteLine("Vessel Security armed "+id);
                return ("Save this PIN. Locks on exit.",pin);
        }
        if(!mine)return (DenyOwner,"");
        if(!control || Denied(c,id))return ("Resume control first.","");
        var old=parked[id];
        switch(action)
        {
            case "reveal":
                var current=ReadPin(id,old,proof);
                return current==""?("Reset PIN to enable display.",""):("Current PIN.",current);
            case "rotate":
                if(code!="" && Matches(old,code))return ("E03 - Choose a different PIN.","");
                var replacement=code==""?Replacement(old):code;
                var identity=IdentityProof(c,id);
                if(identity==null)return (IdentityMissing,"");
                Save(id,CreateEntry(id,identity,replacement) with {Pilots=old.Pilots});
                Remember(id,replacement);
                return ("New PIN. Previous PIN disabled.",replacement);
            case "remove":
                Save(id,null);
                drivers.Remove(id);
                return ("Protection removed.","");
            default:return ("Command unavailable.","");
        }
    }

    void Chat(ClientStructure c,string[] args)
    {
        if(args.Length is 2 or 3 && args[0] is ("!makepublic" or "!resetpin"))
        {
            bool hasId=args[1].Length is >=8 and <=32 && args[1].All(Uri.IsHexDigit);
            bool confirmed=args.Length==3 && args[2].Equals("confirm",StringComparison.OrdinalIgnoreCase);
            if(hasId || confirmed)
            {
                if(!hasId)Reply(c,"Vessel ID missing, ambiguous or different.","Usage",args[0],"ID confirm");
                else if(!confirmed)Reply(c,args.Length==2?"Missing argument.":"Invalid confirmation.","Usage",args[0],"ID confirm");
                else PermissionChat(c,args);
                return;
            }
        }
        if(args.Length==1 && args[0] is ("!allow" or "!revoke" or "!pilots"))
        {
            PermissionChat(c,new[]{"!vessels"});
            return;
        }
        if(!ValidateChat(c,args))return;
        string cmd=args[0];
        if(cmd=="!language"){SetLanguage(c,args);return;}
        if(cmd is "!vessels" or "!pilots" or "!allow" or "!revoke" or "!number"){PermissionChat(c,args);return;}
        if(cmd=="!pinhelp")
        {
            Reply(c,"!status","Status","• !lock [PIN [NUMBER]]","Set PIN","• !unlock PIN","Guest access",
                "• !unlock","Resume control","• !vessels","Permissions","• !help COMMAND");
            return;
        }
        var held=LockSystem.LockQuery.GetAllControlLocks(c.PlayerName).Take(2).ToArray();
        if(held.Length>1){Reply(c,"Multiple vessels in control. Rejoin.","!status");return;}
        bool control=held.Length==1,occupied=false;
        var id=control?held[0].VesselId:Watching(c,out occupied);
        if(id==Guid.Empty){Reply(c,"No vessel confirmed.","Wait for sync and try again.","!status");return;}
        if(occupied){Reply(c,"Vessel",ShipLabel(id)+Short(id),"Another pilot has control. Wait for them to leave.");return;}
        var proof=OwnerProof(c,id);
        bool locked=parked.ContainsKey(id);
        if(cmd=="!unlock" && args.Length==1 && !control)
        {
            if(proof==null && !Trusted(c,id)){Usage(c,cmd,"E02 - "+Local(c,"Missing argument."));return;}
            cmd="!resume";
        }
        if(cmd=="!status")
        {
            if(!control && proof==null)LockedHint(c,id);
            else if(!control)Reply(c,"Vessel",ShipLabel(id)+Short(id),"Locked","• !unlock","Resume control");
            else if(!locked && HasControls(id)==false)Reply(c,"Vessel",Short(id),"Public","•","Debris or no command part.");
            else if(!locked)Reply(c,"Vessel",Short(id),"Public","• !lock","Generate random PIN","• !lock PIN","Set PIN");
            else if(proof!=null)Reply(c,"Vessel",ShipLabel(id)+Short(id),"Protected","•","Owner controls","• !showpin • !resetpin [PIN] • !makepublic confirm");
            else if(parked[id].Owner==null)Reply(c,"Vessel",ShipLabel(id)+Short(id),"Shared PIN","•","Contact the host.");
            else Reply(c,"Vessel",ShipLabel(id)+Short(id),"Guest access","•","Access granted until you leave this vessel.");
            return;
        }
        if(cmd=="!resume")
        {
            if(args.Length==2 && (!locked || parked[id].Identity || !IsOwner(id,Derive(args[1].ToUpperInvariant()).Hash)))
            {Usage(c,cmd,"Invalid owner key.");return;}
            if(args.Length==2)proof=OwnerProof(c,id,args[1]);
            if(proof==null && Trusted(c,id))
            {
                ChatResult(c,control?"Access granted until exit.":TakeControl(c,id,"",true));
                return;
            }
            if(proof==null){Reply(c,DenyOwner,"Contact the host.");return;}
            if(control && !Denied(c,id)){UpgradeOwner(c,id,proof);Reply(c,"Owner verified.","!status");return;}
            ChatResult(c,Operate(c,id,"owner","",proof).message);
            return;
        }
        if(cmd is "!unlock" or "!drive")
        {
            if(control){Reply(c,"Already controlling a vessel.","!status");return;}
            if(cmd=="!drive")
            {
                if(!id.ToString("N").StartsWith(args[1],StringComparison.OrdinalIgnoreCase) ||
                   parked.Keys.Count(k=>k.ToString("N").StartsWith(args[1],StringComparison.OrdinalIgnoreCase))!=1)
                {Usage(c,cmd,"Vessel ID missing, ambiguous or different.");return;}
            }
            string resultText=Operate(c,id,"drive",args[^1],null).message;
            if(resultText.StartsWith("E01",StringComparison.Ordinal))Usage(c,cmd,resultText);
            else ChatResult(c,resultText);
            return;
        }
        if(!control){Reply(c,"Take control first.","!unlock");return;}
        if(cmd=="!lock")
        {
            if(locked){Reply(c,"Already protected.","!status");return;}
            var arm=Operate(c,id,"arm",args.Length>=2?args[1]:"",IdentityProof(c,id),args.Length==3?args[2]:null);
            if(arm.digits=="")ChatResult(c,arm.message);
            else Reply(c,"Protected",ShipLabel(id)+Short(id),"PIN",arm.digits+".", "Save privately. Share only the PIN.");
            return;
        }
        if(!locked){Reply(c,"Public","!lock");return;}
        if(proof==null){Reply(c,DenyOwner,"Contact the host.");return;}
        if(cmd=="!makepublic" && args.Length==1){Usage(c,cmd);return;}
        if(cmd=="!changepin")cmd="!resetpin";
        string action=cmd switch {"!makepublic"=>"remove","!resetpin"=>"rotate","!showpin"=>"reveal",_=>null};
        if(action==null){Reply(c,"!help");return;}
        var result=Operate(c,id,action,action=="rotate" && args.Length==2?args[1]:"",proof);
        if(action=="rotate" && result.digits!="")View(c).Changed.Add(id);
        if(result.digits=="")ChatResult(c,result.message);
        else Reply(c,action=="rotate"?"New PIN":"Current PIN",result.digits,"•",Short(id));
    }

    bool Recover(Guid id,string name)
    {
        var candidates=viewers.Keys.Where(c=>c.Authenticated && c.PlayerName==name).Take(2).ToArray();
        if(!parked.TryGetValue(id,out var old) || candidates.Length!=1 ||
           drivers.ContainsKey(id) || LockSystem.LockQuery.GetControlLockOwner(id)!=Guard(id))
        {
            Console.WriteLine("Vessel Security recovery requires a parked lock and one connected player with that exact name.");
            return false;
        }
        var recipient=candidates[0];
        var proof=IdentityProof(recipient,id);
        if(proof==null){Console.WriteLine("Vessel Security recovery requires a valid LMP identity and server key.");return false;}
        string pin=Replacement(old);
        Save(id,CreateEntry(id,proof,pin));
        Remember(id,pin);
        Reply(recipient,"Recovered",Short(id),"PIN",pin+".","Save privately. Share only the PIN.","!unlock");
        Console.WriteLine($"Vessel Security {DateTime.UtcNow:O} ADMIN recovered {id} for {name}");
        return true;
    }
}
