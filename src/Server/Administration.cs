using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Server.Client;

public sealed partial class VesselSecurityPlugin
{
    static void HostHelp()
    {
        Console.WriteLine("Vessel Security | Host terminal");
        Console.WriteLine("  /vs           Open the numbered menu.");
        Console.WriteLine("  /vs password  Set the private host or shared admin password.");
        Console.WriteLine("  /vs admins    List or sign out admins, or disable shared login.");
        Console.WriteLine("  /vs vessels   List protected vessels, transfer ownership or make public.");
        Console.WriteLine("  /vs welcome  Show the private welcome setting. Add on or off to change it.");
        Console.WriteLine("  /vs help      Show this reference.");
        Console.WriteLine("Press Esc to cancel. Use an interactive terminal and wait for hidden password prompts.");
        Console.WriteLine("Set both passwords. Share only the admin password. Admins can view protected PINs.");
    }

    bool SessionAdmin(string[] args)
    {
        if(args.Length==2 && args[1]=="list")
        {
            var names=viewers.Where(x=>x.Key.Authenticated && x.Value.AdminUntil>DateTime.UtcNow).Select(x=>x.Key.PlayerName);
            Console.WriteLine("Vessel Security active admins: "+string.Join(", ",names.DefaultIfEmpty("none")));
            return true;
        }
        if(args.Length<3 || args[1]!="revoke"){HostHelp();return false;}
        string name=string.Join(" ",args.Skip(2));
        var matches=viewers.Where(x=>x.Key.Authenticated && x.Key.PlayerName==name && x.Value.AdminUntil>DateTime.UtcNow).Take(2).ToArray();
        if(matches.Length!=1){Console.WriteLine("Vessel Security needs one signed-in admin with that exact name. Use /vs admins.");return false;}
        var view=matches[0].Value;
        SignOut(matches[0].Key,view);
        Console.WriteLine($"Vessel Security {DateTime.UtcNow:O} ADMIN {args[1]} {name}");
        return true;
    }

    byte[] adminKey,adminSalt;

    byte[] DirectoryKey()=>HMACSHA256.HashData(identityKey,Encoding.ASCII.GetBytes("RVS vessel details v1"));

    byte[] SealDetails(Guid id,string owner,string pin)
    {
        var bytes=Encoding.UTF8.GetBytes(pin+"|"+owner);
        var data=new byte[28+bytes.Length];
        RandomNumberGenerator.Fill(data.AsSpan(0,12));
        using var aes=new AesGcm(DirectoryKey());
        aes.Encrypt(data.AsSpan(0,12),bytes,data.AsSpan(28),data.AsSpan(12,16),id.ToByteArray());
        return data;
    }

    (string Owner,string Pin) Details(Guid id,Entry entry)
    {
        if(identityKey==null || entry.Details is not {Length:>=29 and <=550} data)return ("","");
        var bytes=new byte[data.Length-28];
        using var aes=new AesGcm(DirectoryKey());
        try{aes.Decrypt(data.AsSpan(0,12),data.AsSpan(28),data.AsSpan(12,16),bytes,(entry.Source??id).ToByteArray());}
        catch(CryptographicException){return ("","");}
        var text=Encoding.UTF8.GetString(bytes);
        int i=text.IndexOf('|');
        return i<0?("",""):(text[(i+1)..],text[..i]);
    }

    void RememberOwner(ClientStructure c)
    {
        if(!ready || identityKey==null || !c.Authenticated)return;
        Dictionary<Guid,Entry> copy=null;
        foreach(var (id,entry) in parked)
        {
            if(!entry.Identity || entry.Details!=null)continue;
            var proof=IdentityProof(c,entry.Source??id);
            if(!IsOwner(id,proof?.Hash))continue;
            copy??=new(parked);
            copy[id]=entry with {Details=SealDetails(entry.Source??id,c.PlayerName,ReadPin(id,entry,proof))};
        }
        if(copy!=null)Persist(copy);
    }
    string AdminPath=>Path.Combine(Path.GetDirectoryName(path),"admin.key");

    static void EndSession(Viewer view)
    {
        view.HostUntil=view.AdminUntil=default;
        view.Staff=null;
        view.Challenge=null;
        view.Selected=null;
    }

    static void SignOut(ClientStructure client,Viewer view)
    {
        bool notify=view.AdminUntil!=default && client.Authenticated;
        EndSession(view);
        if(notify)SendManagement(client,"session|admin");
    }

    void EndAdminSessions()
    {
        adminKey=adminSalt=null;
        foreach(var (client,view) in viewers)SignOut(client,view);
    }

    static bool ValidPassword(string secret)=>secret.Length is >=16 and <=128 &&
        secret==secret.Trim() && secret.All(ch=>ch>=' ' && ch<='~');

    static byte[] PasswordRecord(string secret)
    {
        var salt=RandomNumberGenerator.GetBytes(16);
        var key=Rfc2898DeriveBytes.Pbkdf2(secret,salt,210000,HashAlgorithmName.SHA256,32);
        return salt.Concat(key).ToArray();
    }

    static string ReadPrompt(string label,bool hidden=false)
    {
        Console.WriteLine(label+(hidden?" (hidden, Enter to submit, Esc to cancel)":" (number then Enter, Esc to cancel)"));
        var value=new StringBuilder(128);
        int excess=0;
        while(true)
        {
            var key=Console.ReadKey(true);
            if(key.Key==ConsoleKey.Escape){Console.WriteLine();return null;}
            if(key.Key==ConsoleKey.Enter){Console.WriteLine();return excess==0?value.ToString():"";}
            if(key.Key==ConsoleKey.Backspace)
            {
                if(excess>0)excess--;
                else if(value.Length>0){value.Length--;if(!hidden)Console.Write("\b \b");}
            }
            else if(key.KeyChar!='\0')
            {
                if(value.Length==128)excess++;
                else
                {
                    value.Append(key.KeyChar);
                    if(!hidden)Console.Write(char.IsDigit(key.KeyChar)?key.KeyChar:'?');
                }
            }
        }
    }

    bool PromptAdminPassword(bool host=false)
    {
        string role=host?"host":"admin";
        lock(gate){if(!ready)return false;}
        try
        {
            if(Console.IsInputRedirected || Console.IsOutputRedirected)
            {
                Console.WriteLine("Vessel Security needs an interactive server terminal. Do not enter a password here. See /vs help.");
                return false;
            }
            Console.WriteLine("Vessel Security: use 16-128 printable ASCII characters without leading or trailing spaces.");
            Console.WriteLine(host?"Saving ends host sessions. Admins stay signed in.":"Saving signs out all admins and hosts.");
            Console.WriteLine("Wait for each hidden prompt.");
            var secret=ReadPrompt($"New {role} password",true);
            if(secret!=null && !ValidPassword(secret))
            {
                Console.WriteLine("Invalid password. No changes.");
                return false;
            }
            var confirmation=secret==null?null:ReadPrompt($"Confirm {role} password",true);
            if(confirmation==null || confirmation!=secret)
            {
                Console.WriteLine(confirmation==null?"Cancelled. No changes.":"Passwords do not match. No changes.");
                return false;
            }
            var record=PasswordRecord(secret);
            lock(gate)
            {
                if(!ready)return false;
                if(host)SaveHost(record);
                else if(!SavePassword(record))return false;
            }
            Console.WriteLine($"Vessel Security {role} password saved. Previous sessions ended. Sign in through LMP > Vessel Security > Admin.");
            return true;
        }
        catch(Exception e) when(e is IOException or InvalidOperationException or UnauthorizedAccessException or CryptographicException)
        {
            Console.WriteLine("Vessel Security could not complete password setup. Check the interactive terminal and Universe/RVS permissions.");
            return false;
        }
    }

    bool SavePassword(byte[] record)
    {
        WriteAtomic(AdminPath,record);
        EndAdminSessions();
        adminSalt=record[..16];
        adminKey=record[16..];
        return true;
    }

    void LoadAdmin()
    {
        EndAdminSessions();
        try
        {
            if(File.Exists(Path.ChangeExtension(AdminPath,"txt")))
                Console.WriteLine("Vessel Security ignores legacy admin.txt. Remove it after checking your saved login.");
            if(!File.Exists(AdminPath))return;
            var record=File.ReadAllBytes(AdminPath);
            if(record.Length!=48)throw new InvalidDataException();
            adminSalt=record[..16];
            adminKey=record[16..];
            Console.WriteLine("Vessel Security shared administration enabled.");
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            Console.WriteLine("Vessel Security shared login disabled. Check admin.key and file permissions.");
        }
    }

    bool DisableAdmin()
    {
        EndAdminSessions();
        try
        {
            File.Delete(AdminPath);
            Console.WriteLine("Vessel Security shared administration disabled. Use /vs password to restore access.");
            return true;
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine("Vessel Security: shared access stopped for this run. Remove admin.key before restart.");
            return false;
        }
    }

    string CheckSession(ClientStructure c,Viewer view,string action,string arg,bool host)
    {
        var now=DateTime.UtcNow;
        if(host && (adminKey==null || view.AdminUntil<=now))
        {
            EndSession(view);
            return "error|Login failed";
        }
        var key=host?hostKey:adminKey;
        if(key==null)return host?"error|Host setup":"error|Admin disabled";
        if(action=="login")
        {
            var nonce=view.Challenge;
            view.Challenge=null;
            if(nonce==null || view.HostChallenge!=host || now>=view.ChallengeUntil || arg.Length!=44 ||
                !CryptographicOperations.FixedTimeEquals(Convert.FromBase64String(arg),HMACSHA256.HashData(key,nonce)))
                return "error|Login failed";
            Console.WriteLine($"Vessel Security {now:O} {(host?"HOST":"ADMIN")} login {c.PlayerName}");
        }
        else if(action=="enter" || (host?view.HostUntil:view.AdminUntil)<=now)
        {
            if(host){view.HostUntil=default;view.Staff=null;}
            view.HostChallenge=host;
            view.Challenge=RandomNumberGenerator.GetBytes(32);
            view.ChallengeUntil=now.AddMinutes(2);
            return "challenge|"+Convert.ToBase64String(host?hostSalt:adminSalt)+"|"+Convert.ToBase64String(view.Challenge);
        }
        if(host)view.HostUntil=now.AddMinutes(15);
        view.AdminUntil=now.AddMinutes(15);
        return action=="login"?"ok":null;
    }
}
