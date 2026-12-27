using System;
using System.IO;
using System.Linq;
using Server.Client;

public sealed partial class VesselSecurityPlugin
{
    bool welcomeEnabled;
    string WelcomeOffPath=>Path.Combine(Path.GetDirectoryName(path),"welcome.off");

    bool SetWelcome(string value)
    {
        if(value is not ("on" or "off"))return false;
        try
        {
            if(value=="on")File.Delete(WelcomeOffPath);
            else File.WriteAllText(WelcomeOffPath,"");
            welcomeEnabled=value=="on";
            return true;
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException){return false;}
    }

    string HostPath=>Path.Combine(Path.GetDirectoryName(path),"host-password.key");
    byte[] hostKey,hostSalt;

    void LoadHost()
    {
        hostKey=hostSalt=null;
        try
        {
            if(File.Exists(HostPath))
            {
                var record=File.ReadAllBytes(HostPath);
                if(record.Length==48){hostSalt=record[..16];hostKey=record[16..];return;}
            }
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException)
        {Console.WriteLine("Vessel Security could not read host-password.key.");}
        Console.WriteLine("Vessel Security: set the private host password with /vs password in this terminal.");
    }

    bool SaveHost(byte[] record)
    {
        WriteAtomic(HostPath,record);
        hostSalt=record[..16];
        hostKey=record[16..];
        foreach(var (client,view) in viewers)
        {
            bool notify=view.HostUntil!=default && client.Authenticated;
            view.HostUntil=default;
            view.Staff=null;
            if(view.HostChallenge)view.Challenge=null;
            if(notify)SendManagement(client,"session|host");
        }
        return true;
    }

    string HostManagement(ClientStructure c,Viewer view,string action,string arg)
    {
        if(action=="staff")
        {
            if(!int.TryParse(arg,out int page) || page<0 || page>100000)return "error|Retry";
            var users=viewers.Keys.Where(x=>x!=c && x.Authenticated && viewers[x].AdminUntil>DateTime.UtcNow)
                .GroupBy(x=>x.PlayerName).Where(g=>g.Count()==1).Select(g=>g.First())
                .OrderBy(x=>x.PlayerName).Skip(page*PageSize).Take(PageSize+1).ToArray();
            view.Staff=users.Take(PageSize).ToDictionary(x=>x.PlayerName);
            var rows=view.Staff.Values.Select(x=>Encode(x.PlayerName)+",1");
            return string.Join("|","staff",users.Length>PageSize?"1":"0",adminKey==null?"0":"1",welcomeEnabled?"on":"off",string.Join("|",rows));
        }
        if(view.Staff==null)return "error|Retry";
        var staff=view.Staff;
        view.Staff=null;
        if(action=="welcome")
        {
            if(arg is not ("on" or "off"))return "error|Retry";
            if(!SetWelcome(arg))return "error|Storage error.";
        }
        else if(action is "password" or "hostpassword")
        {
            var record=Convert.FromBase64String(arg);
            if(record.Length!=48)return "error|Retry";
            if(action=="hostpassword")SaveHost(record);
            else if(!SavePassword(record))return "error|Storage error.";
        }
        else if(action=="disable")
        {
            if(!DisableAdmin())return "error|Storage error.";
        }
        else
        {
            var name=Decode(arg);
            if(!staff.TryGetValue(name,out var player) || !viewers.ContainsKey(player) ||
                !player.Authenticated || player.PlayerName!=name || action!="dismiss")return "error|Retry";
            if(!SessionAdmin(new[]{"admin","revoke",name}))return "error|Retry";
        }
        Console.WriteLine($"Vessel Security {DateTime.UtcNow:O} HOST {c.PlayerName} {action}");
        return "ok";
    }
}
