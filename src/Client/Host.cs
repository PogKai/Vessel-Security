using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static VesselSecurity.ClientLanguage;

namespace VesselSecurity
{
    public sealed partial class SecurityMenu
    {
        bool hosting,changingHost,settingPassword,shared;
        string welcome;
        int StaffTop=>welcome=="on" || welcome=="off"?247:210;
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
            Request("enter","");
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
            if(mode=="password")
            {
                Label(16,34,410,T(changingHost?"Host password":"Admin password")+"   (16–128 ASCII)");
                password=GUI.PasswordField(new Rect(16,67,414,30),password,'*',128);
                Label(16,101,410,T("Confirm"));
                repeat=GUI.PasswordField(new Rect(16,132,414,30),repeat,'*',128);
                Label(16,166,410,T(changingHost?"Saving ends all host sessions.":"Saving signs everyone out, including you."),43);
                Label(16,217,410,T(notice),38);
                if(Button(16,258,198,T("Cancel")))Staff();
                else if(Button(230,258,200,T("Confirm")))SaveHostPassword();
                return true;
            }
            if(mode!="staff")return false;
            if(confirm!="")
            {
                Label(16,44,414,T(HostLabel(confirm))+"   "+who,56);
                Label(16,110,414,T(confirm=="dismiss"?"They can sign in again if they know the password.":"End all admin sessions"),80);
                if(confirm=="disable")Label(16,168,414,T("Server console")+"   /vs password");
                if(Button(16,220,200,T("Cancel")))confirm="";
                else if(Button(225,220,205,T("Confirm"),true))Request(confirm,choice);
                return true;
            }
            if(Button(16,34,198,T("Vessels"))){Request("list","0");return true;}
            if(Button(226,34,204,T("Help"))){Request("tips","");return true;}
            Label(16,70,410,T("Shared login")+"   •   "+T(shared?"Enabled":"Off"));
            if(Button(16,101,276,T("Admin password"))){changingHost=false;mode="password";notice="";return true;}
            if(shared && Button(310,101,120,T("Disable"),true)){Ask("disable");return true;}
            if(Button(16,138,276,T("Host password"))){changingHost=true;mode="password";notice="";return true;}
            if(Button(310,138,120,T("Log out"))){Request("logout","");return true;}
            if(StaffTop>210 && Button(16,175,414,T("Welcome message")+"   •   "+T(welcome=="on"?"Enabled":"Off")))
            {
                Request("welcome",welcome=="on"?"off":"on");
                return true;
            }
            Label(16,StaffTop-31,410,T("Other admins"));
            int line=StaffTop;
            if(rows.Length==0)Label(16,line,410,"—");
            foreach(var row in rows)
            {
                var cells=row.Split(',');
                if(cells.Length!=2)continue;
                string name;
                try{name=Encoding.UTF8.GetString(Convert.FromBase64String(cells[0]));}
                catch(FormatException){continue;}
                Label(16,line,268,name);
                if(Button(294,line,136,T("Revoke"),true)){Ask("dismiss",cells[0],name);return true;}
                line+=34;
            }
            if(Button(16,Footer,146,T("Refresh"))){Staff();return true;}
            if(staffPage>0 && Button(190,Footer,60,"‹")){staffPage--;Staff();return true;}
            Label(279,Footer,46,(staffPage+1).ToString());
            if(more && Button(363,Footer,66,"›")){staffPage++;Staff();return true;}
            Label(16,Footer+38,412,T(notice),40);
            return true;
        }

        static string HostLabel(string op)=>op=="dismiss"?"Revoke":"Disable";
    }
}
