using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static Retooled.Security.ClientLanguage;

namespace Retooled.Security
{
    public sealed partial class SecurityMenu
    {
        bool hosting,settingPassword,shared,importReady;
        int staffPage;
        string repeat="";

        void OpenHost()
        {
            CloseManagement();
            if(Flight!=null)Flight.Close();
            hosting=admin=showing=true;
            authenticated=false;
            page=fleetPage=0;
            scene=HighLogic.LoadedScene;
            Staff();
        }

        void Staff()
        {
            target=title=password=repeat=owner=pilot=parent="";
            page=fleetPage=0;
            Request("staff",staffPage.ToString());
        }

        void SaveHostPassword()
        {
            if(password.Length<16 || password.Length>128 || password.Trim()!=password ||
                Array.Exists(password.ToCharArray(),ch=>ch<' ' || ch>'~'))
            {notice="16–128 ASCII";return;}
            if(password!=repeat){notice="Invalid confirmation.";repeat="";return;}
            var secret=password;
            password=repeat="";
            settingPassword=true;
            proof=Task.Run(()=>
            {
                var seed=new byte[16];
                using(var random=RandomNumberGenerator.Create())random.GetBytes(seed);
                using(var derive=new Rfc2898DeriveBytes(secret,seed,210000,HashAlgorithmName.SHA256))
                {
                    var record=new byte[48];
                    seed.CopyTo(record,0);
                    derive.GetBytes(32).CopyTo(record,16);
                    return Convert.ToBase64String(record);
                }
            });
        }

        bool DrawHost()
        {
            if(mode=="pair" || mode=="password")
            {
                bool pair=mode=="pair";
                Label(16,34,410,pair?T("Server console")+"  /  "+T("Pairing code"):T("Admin password")+"   (16–128 ASCII)");
                password=GUI.PasswordField(new Rect(16,67,414,30),password,'*',128);
                if(pair)Label(16,101,410,T("Server console")+"   /rvs pair");
                else
                {
                    Label(16,101,410,T("Confirm"));
                    repeat=GUI.PasswordField(new Rect(16,132,414,30),repeat,'*',128);
                    Label(16,166,410,T("End all admin sessions"),32);
                }
                int y=pair?175:258;
                Label(16,y-41,410,T(notice),38);
                if(Button(16,y,198,T("Cancel"))){if(pair)CloseManagement();else Staff();}
                else if(Button(230,y,200,T("Confirm")))
                {
                    if(pair){Request("pair",password.Trim());password="";}
                    else SaveHostPassword();
                }
                return true;
            }
            if(mode!="staff")return false;
            if(confirm!="")
            {
                Label(16,44,414,T(HostLabel(confirm))+"   "+who,56);
                Label(16,110,414,confirm=="disable" || confirm=="reload"?T("End all admin sessions"):
                    confirm=="reference"?T("Admin + help grants admin access and the command reference only."):confirm=="dismiss"?T("Revoke"):T("Admins can see the owner, pilot and PIN. Showing a PIN does not grant control."),80);
                if(Button(16,220,200,T("Cancel")))confirm="";
                else if(Button(225,220,205,T("Confirm"),true))Request(confirm,choice);
                return true;
            }
            if(Button(16,34,198,T("Vessels"))){Request("list","0");return true;}
            if(Button(226,34,204,T("Help"))){Request("tips","");return true;}
            Label(16,70,410,shared?T("Admin password")+"   "+T("Enabled"):T("Admin disabled"));
            if(Button(16,101,importReady?170:286,T("Admin password"))){mode="password";notice="";return true;}
            if(importReady && Button(192,101,112,T("Import"))){Ask("reload","","admin.txt");return true;}
            if(Button(310,101,120,T("Disable"),true)){Ask("disable");return true;}
            Label(16,137,410,T("Admin")+"   •   "+T("Permissions"));
            int line=168;
            if(rows.Length==0)Label(16,line,410,T("No pilots"));
            foreach(var row in rows)
            {
                var cells=row.Split(',');
                if(cells.Length!=2)continue;
                string name;
                try{name=Encoding.UTF8.GetString(Convert.FromBase64String(cells[0]));}
                catch(FormatException){continue;}
                bool active=cells[1]!="0";
                Label(16,line,168,name);
                string op=active?"dismiss":"appoint";
                if(Button(185,line,108,T(HostLabel(op)),active)){Ask(op,cells[0],name);return true;}
                if(cells[1]=="2")Label(300,line,130,T("Server console"));
                else if(Button(298,line,132,T("Admin + help"))){Ask("reference",cells[0],name);return true;}
                line+=34;
            }
            if(Button(16,345,146,T("Refresh"))){Staff();return true;}
            if(staffPage>0 && Button(190,345,60,"‹")){staffPage--;Staff();return true;}
            Label(279,345,46,(staffPage+1).ToString());
            if(more && Button(363,345,66,"›")){staffPage++;Staff();return true;}
            Label(16,385,412,T(notice));
            return true;
        }

        static string HostLabel(string op)=>op=="appoint"?"Grant admin":op=="reference"?"Admin + help":
            op=="dismiss"?"Revoke":op=="reload"?"Import":"Disable";
    }
}
