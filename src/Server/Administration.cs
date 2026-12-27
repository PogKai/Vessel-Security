using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Server.Client;

public sealed partial class RoverSecurity
{
    static void HostHelp()
    {
        Console.WriteLine("RVS  |  Host console");
        Console.WriteLine("  /rvs help                         Show this guide.");
        Console.WriteLine("  /rvs list                         Find vessel names and full GUIDs.");
        Console.WriteLine("  /rvs recover GUID Player Name     Assign a parked ship to an online player. Resets PIN and trust.");
        Console.WriteLine("  /rvs makepublic GUID              Remove the lock. The seated pilot keeps control.");
        Console.WriteLine("  /rvs admin grant Player Name      Appoint one connected player for this session, no password needed.");
        Console.WriteLine("  /rvs admin host Player Name       Grant admin plus the read-only console reference in Help.");
        Console.WriteLine("  /rvs admin revoke Player Name     End their current session. Rotate a known shared password too.");
        Console.WriteLine("  /rvs admin list                   Show current vessel admins.");
        Console.WriteLine("  /rvs admin password               Set or change the shared password at a hidden prompt.");
        Console.WriteLine("  /rvs admin reload                 Optional file import for non-interactive servers.");
        Console.WriteLine("  /rvs admin disable                End shared management and remove the stored admin key.");
        Console.WriteLine("Use the full GUID from /rvs list and the exact LMP player name, including spaces.");
        Console.WriteLine("Run /rvs admin password alone. LMP logs command lines. Wait for each hidden prompt.");
        Console.WriteLine("Use 16-128 printable ASCII characters. Saving ends existing admin sessions.");
        Console.WriteLine("For redirected input only, put the password in Universe/RVS/admin.txt and use /rvs admin reload.");
        Console.WriteLine("Share it privately. Sign in through LMP > Vessel Security > Admin.");
        Console.WriteLine("Admins can view all protected PINs, change access and transfer parked vessels.");
        Console.WriteLine("Keep the universe and identity.key together when backing up or moving servers.");
    }

    bool SessionAdmin(string[] args)
    {
        if(args.Length==2 && args[1]=="list")
        {
            var names=viewers.Where(x=>x.Key.Authenticated && x.Value.AdminUntil>DateTime.UtcNow).Select(x=>x.Key.PlayerName);
            Console.WriteLine("RVS active admins: "+string.Join(", ",names));
            return true;
        }
        if(args.Length<3 || args[1] is not ("grant" or "host" or "revoke")){HostHelp();return false;}
        string name=string.Join(" ",args.Skip(2));
        var matches=viewers.Where(x=>x.Key.Authenticated && x.Key.PlayerName==name).Take(2).ToArray();
        if(matches.Length!=1){Console.WriteLine("RVS needs one connected player with that exact name.");return false;}
        var view=matches[0].Value;
        view.Challenge=null;
        view.Selected=null;
        view.ConsoleHelp=args[1]=="host";
        view.AdminUntil=args[1]!="revoke"?DateTime.UtcNow.AddMinutes(15):default;
        Console.WriteLine($"RVS {DateTime.UtcNow:O} ADMIN {args[1]} {name}");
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

    void EndAdminSessions()
    {
        adminKey=adminSalt=null;
        foreach(var view in viewers.Values)
        {
            view.ConsoleHelp=false;
            view.AdminUntil=default;
            view.Challenge=null;
        }
    }

    static bool ValidPassword(string secret)=>secret.Length is >=16 and <=128 &&
        secret==secret.Trim() && secret.All(ch=>ch>=' ' && ch<='~');

    static byte[] PasswordRecord(string secret)
    {
        var salt=RandomNumberGenerator.GetBytes(16);
        var key=Rfc2898DeriveBytes.Pbkdf2(secret,salt,210000,HashAlgorithmName.SHA256,32);
        return salt.Concat(key).ToArray();
    }

    static string ReadHidden(string label)
    {
        Console.WriteLine(label+" (hidden, Enter to submit, Esc to cancel)");
        var value=new StringBuilder(128);
        int excess=0;
        while(true)
        {
            var key=Console.ReadKey(true);
            if(key.Key==ConsoleKey.Escape)return null;
            if(key.Key==ConsoleKey.Enter)return excess==0?value.ToString():"";
            if(key.Key==ConsoleKey.Backspace)
            {
                if(excess>0)excess--;
                else if(value.Length>0)value.Length--;
            }
            else if(key.KeyChar!='\0')
            {
                if(value.Length==128)excess++;
                else value.Append(key.KeyChar);
            }
        }
    }

    bool PromptAdminPassword()
    {
        lock(gate){if(!ready)return false;}
        try
        {
            if(Console.IsInputRedirected || Console.IsOutputRedirected)
            {
                Console.WriteLine("RVS needs an interactive server terminal. Do not enter a password here. See /rvs help.");
                return false;
            }
            Console.WriteLine("RVS: use 16-128 printable ASCII characters without leading or trailing spaces.");
            Console.WriteLine("Saving signs out all vessel admins. Wait for each prompt.");
            var secret=ReadHidden("New admin password");
            if(secret!=null && !ValidPassword(secret))
            {
                Console.WriteLine("Invalid password. No changes. Retry with /rvs admin password.");
                return false;
            }
            var confirmation=secret==null?null:ReadHidden("Confirm admin password");
            if(confirmation==null || confirmation!=secret)
            {
                Console.WriteLine(confirmation==null?"Cancelled. No changes.":"Passwords do not match. No changes. Retry with /rvs admin password.");
                return false;
            }
            var record=PasswordRecord(secret);
            lock(gate)
            {
                if(!ready)return false;
                if(File.Exists(Path.ChangeExtension(AdminPath,"txt")))
                {
                    Console.WriteLine("Pending admin.txt found. Move it aside before changing the password. No changes.");
                    return false;
                }
                WriteAtomic(AdminPath,record);
                EndAdminSessions();
                adminSalt=record[..16];
                adminKey=record[16..];
            }
            Console.WriteLine("RVS admin password saved. Previous sessions ended. Sign in through LMP > Vessel Security > Admin.");
            return true;
        }
        catch(Exception e) when(e is IOException or InvalidOperationException or UnauthorizedAccessException or CryptographicException)
        {
            Console.WriteLine("RVS could not complete password setup. Check the interactive terminal and Universe/RVS permissions.");
            return false;
        }
    }

    bool LoadAdmin(bool startup)
    {
        string file=Path.ChangeExtension(AdminPath,"txt");
        if(!startup && !File.Exists(file))
        {
            Console.WriteLine("RVS: no import file. Use /rvs admin password to set or change the password.");
            return false;
        }
        if(startup)EndAdminSessions();
        try
        {
            if(File.Exists(file))
            {
                if(new FileInfo(file).Length>512)throw new InvalidDataException();
                string secret=File.ReadAllText(file).TrimEnd('\r','\n');
                if(!ValidPassword(secret))throw new InvalidDataException();
                WriteAtomic(AdminPath,PasswordRecord(secret));
                File.Delete(file);
            }
            else if(!File.Exists(AdminPath))return false;
            var bytes=File.ReadAllBytes(AdminPath);
            if(bytes.Length!=48)throw new InvalidDataException();
            EndAdminSessions();
            adminSalt=bytes[..16];
            adminKey=bytes[16..];
            Console.WriteLine("RVS shared administration enabled.");
            return true;
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or InvalidDataException or CryptographicException)
        {
            Console.WriteLine(startup?"RVS shared administration disabled. Check admin.txt, admin.key and file permissions.":
                "RVS import failed. Current sessions unchanged. Check admin.txt and file permissions before restarting.");
            return false;
        }
    }

    bool ConfigureAdmin(string action)
    {
        if(action=="reload")return LoadAdmin(false);
        if(action!="disable")return false;
        EndAdminSessions();
        try
        {
            File.Delete(AdminPath);
            Console.WriteLine("RVS shared administration disabled. Remove any pending admin.txt before restart.");
            return true;
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine("RVS: shared access stopped for this run. Remove admin.key before restart.");
            return false;
        }
    }

    string Authenticate(ClientStructure c,Viewer view,string proof)
    {
        var nonce=view.Challenge;
        view.Challenge=null;
        if(adminKey==null)return "error|Admin disabled";
        var now=DateTime.UtcNow;
        if(nonce==null || now>=view.ChallengeUntil || proof.Length!=44)return "error|Login failed";
        var digest=HMACSHA256.HashData(adminKey,nonce);
        if(!CryptographicOperations.FixedTimeEquals(Convert.FromBase64String(proof),digest))
            return "error|Login failed";
        view.ConsoleHelp=false;
        view.AdminUntil=now.AddMinutes(15);
        Console.WriteLine($"RVS {now:O} ADMIN login {c.PlayerName}");
        return "ok";
    }
}
