using System;
using System.IO;
using System.Linq;
using Server.Client;

public sealed partial class VesselSecurityPlugin
{
    record HostAction(string Group,string Command,string Description);

    static readonly HostAction[] HostActions=
    {
        new("password","host password","Set or change the private host password."),
        new("password","admin password","Set or change the shared admin password."),
        new("admins","admin list","List signed-in admins."),
        new("admins","admin revoke","Sign out one admin. They can sign back in with the password."),
        new("admins","admin disable","Disable admin login and sign everyone out, including hosts."),
        new("vessels","list","List protected vessels and current pilots."),
        new("vessels","recover","Transfer a parked lock, replace its PIN and remove trusted pilots."),
        new("vessels","makepublic","Remove protection. The current pilot keeps control.")
    };

    static readonly string[] Sections={"password","admins","vessels","help","welcome"};
    static readonly string[] SectionLabels={"Passwords","Admin sessions","Vessels","Help","Welcome message"};

    bool ResolveVessel(string text,out Guid id)
    {
        if(Guid.TryParse(text,out id))return parked.ContainsKey(id);
        if(text.Length<8 || text.Length>32 || !text.All(Uri.IsHexDigit))return false;
        var found=parked.Keys.Where(x=>x.ToString("N").StartsWith(text,StringComparison.OrdinalIgnoreCase)).Take(2).ToArray();
        if(found.Length!=1)return false;
        id=found[0];
        return true;
    }

    string UniqueId(Guid id)=>ResolveVessel(Short(id),out var result) && result==id?Short(id):id.ToString("N");

    bool ClearProtection(Guid id)
    {
        Save(id,null);
        drivers.Remove(id);
        ReleaseGuard(id);
        Console.WriteLine($"Vessel Security {DateTime.UtcNow:O} ADMIN cleared protection for {id}");
        return true;
    }

    static string TerminalName(Guid id)
    {
        var name=NameOf(id);
        return name=="" || name.StartsWith("#autoLOC_",StringComparison.Ordinal)?"Vessel":name;
    }

    static int Choose(string label,string[] options,Func<string,string> read)
    {
        if(options.Length==0){Console.WriteLine("Vessel Security: no eligible choices for "+label+".");return -1;}
        Console.WriteLine("Vessel Security | "+label);
        for(int i=0;i<options.Length;i++)Console.WriteLine($"  {i+1}. {options[i]}");
        while(true)
        {
            var input=read("Choose 1-"+options.Length);
            if(string.IsNullOrEmpty(input) || input=="0"){Console.WriteLine("Cancelled. No changes.");return -1;}
            if(int.TryParse(input,out var n) && n>0 && n<=options.Length)return n-1;
            Console.WriteLine("Invalid selection. Try again or press Esc.");
        }
    }

    bool GuidedCommand(string[] args)
    {
        if(Console.IsInputRedirected || Console.IsOutputRedirected){HostHelp();return false;}
        try{return Guide(args,label=>ReadPrompt(label));}
        catch(Exception e) when(e is IOException or InvalidOperationException or UnauthorizedAccessException)
        {
            Console.WriteLine("Vessel Security could not complete the action. Check the terminal and server storage.");
            return false;
        }
    }

    bool Guide(string[] args,Func<string,string> read)
    {
        string action=args[0]=="admin"?"admin "+args[1]:args[0]=="clear"?"makepublic":args[0];
        if(action=="menu")
        {
            int choice=Choose("Main menu",SectionLabels,read);
            if(choice<0)return false;
            action=Sections[choice];
        }
        if(action=="help"){HostHelp();return true;}
        if(action=="welcome")
        {
            Admin("welcome");
            int choice=Choose("Welcome message",new[]{"Enable","Disable"},read);
            return choice>=0 && Admin(choice==0?"welcome on":"welcome off");
        }
        var choices=HostActions.Where(x=>x.Group==action).ToArray();
        if(choices.Length>0)
        {
            int choice=Choose(SectionLabels[Array.IndexOf(Sections,action)],choices.Select(x=>x.Description).ToArray(),read);
            if(choice<0)return false;
            action=choices[choice].Command;
        }
        if(action is "list" or "admin list" or "admin password" or "host password")return Admin(action);

        Guid id=default;
        Entry record=null;
        ClientStructure player=null;
        string name=null;
        string summary=HostActions.First(x=>x.Command==action).Description;
        if(action is "recover" or "makepublic")
        {
            (Guid Id,Entry Record,string Label)[] ships;
            lock(gate)
            {
                if(!ready)return false;
                Guid filter=default;
                if(args.Length==2 && !ResolveVessel(args[1],out filter))
                {Console.WriteLine("Missing or ambiguous vessel. Use /vs vessels.");return false;}
                ships=parked.Where(x=>(filter==default || filter==x.Key) && (action!="recover" || Parked(x.Key)))
                    .OrderBy(x=>TerminalName(x.Key)).ThenBy(x=>x.Key)
                    .Select(x=>(x.Key,x.Value,$"{ShipLabel(x.Key)}{TerminalName(x.Key)} {x.Key}  {(Parked(x.Key)?"parked":"in use")}")).ToArray();
            }
            int index=args.Length==2 && ships.Length==1?0:Choose(action=="recover"?"parked vessels":"protected vessels",ships.Select(x=>x.Label).ToArray(),read);
            if(index<0)return false;
            id=ships[index].Id;
            record=ships[index].Record;
            summary+=" | "+ships[index].Label;
        }
        if(action is "recover" or "admin revoke")
        {
            (ClientStructure Client,string Name)[] people;
            lock(gate)
            {
                people=viewers.Where(x=>x.Key.Authenticated && (action!="admin revoke" || x.Value.AdminUntil>DateTime.UtcNow))
                    .Select(x=>(x.Key,x.Key.PlayerName)).OrderBy(x=>x.PlayerName).ToArray();
            }
            int index=Choose(action=="admin revoke"?"active admins":"connected players",people.Select(x=>x.Name).ToArray(),read);
            if(index<0)return false;
            (player,name)=people[index];
            summary+=" | Player "+name;
        }
        int answer=Choose(summary,new[]{"Confirm","Cancel"},read);
        if(answer==1)Console.WriteLine("Cancelled. No changes.");
        if(answer!=0)return false;
        lock(gate)
        {
            if(!ready || record!=null && (!parked.TryGetValue(id,out var current) || !ReferenceEquals(record,current)) ||
               player!=null && (!viewers.ContainsKey(player) || !player.Authenticated || player.PlayerName!=name))
            {Console.WriteLine("Selection changed. Start again.");return false;}
            if(action=="recover")return Recover(id,name);
            if(action=="makepublic")return ClearProtection(id);
            if(player!=null)return SessionAdmin(new[]{"admin","revoke",name});
            return action=="admin disable" && DisableAdmin();
        }
    }
}
