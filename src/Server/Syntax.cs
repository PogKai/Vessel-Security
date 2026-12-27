using System;
using System.Linq;
using Server.Client;

public sealed partial class VesselSecurityPlugin
{
    const string UnknownCommand="Unknown command. Please try again.";
    static (string usage,string purpose,int min,int max) Spec(string cmd)=>cmd switch
    {
        "!vessels"=>("!vessels [PAGE]","Permissions",0,2),
        "!number"=>("!number SHIP NEW","Vessel number",2,2),
        "!pilots"=>("!pilots ID [PAGE]","Trusted pilots",1,2),
        "!allow"=>("!allow ID PLAYER","Allow",1,64),
        "!revoke"=>("!revoke ID PLAYER","Revoke",1,64),
        "!status"=>("!status","Status",0,0),
        "!lock"=>("!lock [PIN [NUMBER]]","Set PIN",0,2),
        "!unlock"=>("!unlock PIN","Unlock",0,1),
        "!drive"=>("!drive ID PIN","Unlock",2,2),
        "!resume"=>("!resume [KEY]","Resume control",0,1),
        "!showpin"=>("!showpin","View current PIN",0,0),
        "!changepin"=>("!changepin PIN","Change PIN",1,1),
        "!resetpin"=>("!resetpin [PIN]","Generate random PIN",0,1),
        "!makepublic"=>("!makepublic confirm","Make public",0,1),
        "!language"=>("!language [CODE]","Language",0,1),
        _=>("!pinhelp [COMMAND]","Help",0,1)
    };
    void Usage(ClientStructure c,string cmd,string reason=null)
    {
        var spec=Spec(cmd);
        string detail=cmd switch
        {
            "!language"=>string.Join(" ",Words.Codes)+" auto",
            "!drive" or "!unlock"=>"Enter the four-digit PIN",
            "!lock" or "!changepin" or "!resetpin"=>"Choose a four-digit PIN",
            "!makepublic"=>"Remove protection? Anyone can take control after you leave.",
            "!pinhelp"=>"!help unlock",
            _=>spec.purpose
        };
        if(cmd=="!number"){Reply(c,reason??spec.purpose,"• !vessels → !number 42 57 •","Usage",spec.usage,"• 1–999");return;}
        if(cmd=="!vessels")
        {
            Reply(c,reason??spec.purpose,"•","Usage",spec.usage,"• !pilots 1 • !vessels ID [PAGE]","Trusted pilots");
            return;
        }
        if(cmd=="!unlock" && reason==null)
        {
            Reply(c,"Usage","!unlock PIN","Guest access","• !unlock","Owner","/","Trusted pilot","•","Never send digits alone.");
            return;
        }
        if(cmd is "!pilots" or "!allow" or "!revoke")
        {
            Reply(c,reason??spec.purpose,"• !vessels → !pilots 1",cmd=="!pilots"?"[PAGE]":"→ "+cmd+" 1 2","•","Usage",spec.usage);
            return;
        }
        if(reason==null && cmd=="!resetpin")
        {
            Reply(c,"Usage","!resetpin","Generate random PIN","• !resetpin PIN","Choose a four-digit PIN","• !resetpin ID confirm");
            return;
        }
        if(reason==null && cmd=="!makepublic")
        {
            Reply(c,spec.purpose,"•","Usage",spec.usage,"• !vessels •",cmd,"ID confirm");
            return;
        }
        if(cmd=="!unlock")detail=Local(c,detail)+" • "+Local(c,"Never send digits alone.");
        if(cmd=="!drive")detail="ID = 8–32 (0–9, A–F) • "+Local(c,detail)+" • !status • !unlock PIN";
        if(cmd=="!lock" || cmd=="!resetpin")
        {
            var random=Local(c,"Generate random PIN");
            var chosen=Local(c,"Choose a four-digit PIN");
            Reply(c,reason??"PIN","•","Usage",spec.usage,"•",random,"/ PIN →",chosen,cmd=="!lock"?"• !lock 0472 42 • NUMBER 1–999":"");
            return;
        }
        if(reason==detail || (reason==null && detail==spec.purpose))
            Reply(c,reason??spec.purpose,"•","Usage",spec.usage);
        else Reply(c,reason??spec.purpose,"•","Usage",spec.usage,"•",detail);
    }
    static bool HelpToken(string value)=>value=="?" || value.Equals("help",StringComparison.OrdinalIgnoreCase)
        || value.Equals("--help",StringComparison.OrdinalIgnoreCase);
    bool ValidateChat(ClientStructure c,string[] args)
    {
        var cmd=args[0];
        var spec=Spec(cmd);
        if(args.Length==2 && HelpToken(args[1])){Usage(c,cmd);return false;}
        if(args.Length==2 && cmd=="!pinhelp")
        {
            var name=CommandName("!"+args[1].TrimStart('!').ToLowerInvariant());
            if(name==null)Reply(c,UnknownCommand);
            else Usage(c,name);
            return false;
        }
        string error=null;
        if(args.Length-1<spec.min)error="Missing argument.";
        else if(args.Length-1>spec.max)error="Too many arguments.";
        else if(cmd=="!drive" && (args[1].Length<8 || args[1].Length>32 || !args[1].All(Uri.IsHexDigit)))
            error="Vessel ID missing, ambiguous or different.";
        else if(cmd=="!lock" && args.Length>=2 && !VesselPin.Valid(args[1]))error=BadFormat;
        else if(cmd=="!lock" && args.Length==3 && !VesselPin.ValidNumber(args[2]))error="Choose a number from 1 to 999.";
        else if(args.Length>1 && (cmd is "!unlock" or "!drive" or "!resetpin" or "!changepin") &&
            !VesselPin.Valid(args[^1]))error=BadFormat;
        else if(cmd=="!resume" && args.Length==2 && (args[1].Length!=24 || !args[1].All(Uri.IsHexDigit)))
            error="Owner key must contain 24 hexadecimal characters.";
        else if(cmd=="!language" && args.Length==2 && !args[1].Equals("auto",StringComparison.OrdinalIgnoreCase)
            && !Words.Codes.Contains(args[1],StringComparer.OrdinalIgnoreCase))error="Unknown language.";
        else if(cmd=="!makepublic" && args.Length==2 && !args[1].Equals("confirm",StringComparison.OrdinalIgnoreCase))
            error="Invalid confirmation.";
        if(error==null)return true;
        if(error=="Missing argument." && cmd=="!changepin")error="E02 - "+Local(c,error);
        Usage(c,cmd,error);
        return false;
    }
}
