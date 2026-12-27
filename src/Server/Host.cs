using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Server.Client;

public sealed partial class RoverSecurity
{
    string HostPath=>Path.Combine(Path.GetDirectoryName(path),"host.key");
    static readonly Guid HostScope=new("9948693a-ae77-4e18-956e-978f7553bb48");
    byte[] hostIdentity;
    string pairCode;

    void LoadHost()
    {
        hostIdentity=null;
        pairCode=null;
        try
        {
            if(File.Exists(HostPath))hostIdentity=File.ReadAllBytes(HostPath);
            else IssuePairCode();
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException)
        {Console.WriteLine("RVS could not load host.key. Check file permissions.");}
    }

    void IssuePairCode()
    {
        if(identityKey==null){Console.WriteLine("RVS host pairing needs identity.key.");return;}
        pairCode=Convert.ToHexString(RandomNumberGenerator.GetBytes(8));
        Console.WriteLine("RVS private single-use host code: "+pairCode+"  |  LMP > Vessel Security > Host");
    }

    bool IsHost(ClientStructure c)=>hostIdentity!=null && IdentityProof(c,HostScope) is { } proof &&
        CryptographicOperations.FixedTimeEquals(hostIdentity,proof.Hash);

    string PairHost(ClientStructure c,string code)
    {
        if(pairCode==null || !string.Equals(pairCode,code,StringComparison.OrdinalIgnoreCase))
            return "error|Login failed";
        var identity=IdentityProof(c,HostScope);
        if(identity==null)return "error|LMP identity unavailable.";
        WriteAtomic(HostPath,identity.Hash);
        hostIdentity=identity.Hash;
        pairCode=null;
        Console.WriteLine($"RVS host paired with {c.PlayerName}.");
        return "ok";
    }

    string HostManagement(ClientStructure c,Viewer view,string action,string arg)
    {
        if(action=="staff")
        {
            if(!int.TryParse(arg,out int page) || page<0 || page>100000)return "error|Retry";
            var users=viewers.Keys.Where(x=>x.Authenticated && !IsHost(x)).GroupBy(x=>x.PlayerName)
                .Where(g=>g.Count()==1).Select(g=>g.First()).OrderByDescending(x=>viewers[x].AdminUntil>DateTime.UtcNow)
                .ThenBy(x=>x.PlayerName).Skip(page*PageSize).Take(PageSize+1).ToArray();
            view.Staff=users.Take(PageSize).ToDictionary(x=>x.PlayerName);
            var rows=view.Staff.Values.Select(x=>Encode(x.PlayerName)+","+
                (viewers[x].AdminUntil<=DateTime.UtcNow?"0":viewers[x].ConsoleHelp?"2":"1"));
            return string.Join("|","staff",users.Length>PageSize?"1":"0",adminKey==null?"0":"1",File.Exists(Path.ChangeExtension(AdminPath,"txt"))?"1":"0",string.Join("|",rows));
        }
        if(view.Staff==null)return "error|Retry";
        var staff=view.Staff;
        view.Staff=null;
        if(action=="password")
        {
            var record=Convert.FromBase64String(arg);
            if(record.Length!=48)return "error|Retry";
            if(!SavePassword(record))return "error|Storage error.";
        }
        else if(action is "disable" or "reload")
        {
            if(!ConfigureAdmin(action))return "error|Storage error.";
        }
        else
        {
            var name=Decode(arg);
            if(!staff.TryGetValue(name,out var player) || !viewers.ContainsKey(player) ||
                !player.Authenticated || player.PlayerName!=name || IsHost(player))return "error|Retry";
            var op=action=="appoint"?"grant":action=="reference"?"host":"revoke";
            if(!SessionAdmin(new[]{"admin",op,name}))return "error|Retry";
        }
        Console.WriteLine($"RVS {DateTime.UtcNow:O} HOST {c.PlayerName} {action}");
        return "ok";
    }
}
