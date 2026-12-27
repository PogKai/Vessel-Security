using System;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using KSP.Localization;
using LmpClient;
using LmpClient.Events;
using LmpClient.Systems.ModApi;
using LmpCommon.Enums;
using UnityEngine;
using static VesselSecurity.ClientLanguage;

namespace VesselSecurity
{
    public sealed partial class SecurityMenu
    {
        const int Width=446,Id=0x52A5C2;
        const string InputId="VesselSecurity.manage";
        static SecurityMenu Instance;
        internal static bool Managing=>Instance!=null && Instance.showing;
        string owner="",pilot="",parent="";
        bool isPublic,consoleHelp,showNew;
        readonly ConcurrentQueue<string> inbox=new ConcurrentQueue<string>();
        Rect bounds;
        bool showing,admin,more,occupied,input,authenticated;
        string mode="",pending="",action="",target="",title="",notice="",password="",pin="";
        string confirm="",choice="",who="";
        string[] rows=Array.Empty<string>();
        byte[] salt,challenge;
        Task<string> proof;
        int page,fleetPage,filter;
        string search="",newNumber="";
        static readonly string[] Filters={"All","Locked","In use","Public"};
        float sent,expiry;
        GameScenes scene;

        void OnDestroy()
        {
            ModApiEvent.onModMessageReceived.Remove(ReceiveManagement);
            GameEvents.onHideUI.Remove(CloseManagement);
            CloseManagement();
            if(Instance==this)Instance=null;
        }

        void CloseManagement()
        {
            if(hosting && showing && MainSystem.NetworkState==ClientState.Running && action!="logout")
            {
                pending="";
                Request("leave","");
            }
            hosting=changingHost=settingPassword=consoleHelp=false;
            repeat="";
            staffPage=filter=0;
            search=newNumber="";
            showing=false;
            expanded=false;
            owner=pilot=parent="";
            mode=pending=notice=password=pin=confirm=choice=who=target=title="";
            salt=challenge=null;
            proof=null;
            rows=Array.Empty<string>();
            if(input)InputLockManager.RemoveControlLock(InputId);
            input=false;
        }

        void PlayerHelp()
        {
            CloseManagement();
            if(Flight!=null)Flight.Close();
            admin=authenticated=false;
            showing=true;
            scene=HighLogic.LoadedScene;
            mode="help";
        }

        void OpenManagement(bool elevated)
        {
            CloseManagement();
            if(Flight!=null)Flight.Close();
            admin=elevated;
            authenticated=false;
            showing=true;
            scene=HighLogic.LoadedScene;
            page=fleetPage=0;
            Request("list","0");
        }

        void ReceiveManagement(string name,byte[] bytes)
        {
            if(name==VesselPin.Management && bytes!=null && bytes.Length<=8192)
                inbox.Enqueue(Encoding.ASCII.GetString(bytes));
        }

        void Request(string operation,string arg)
        {
            if(pending!="" || !showing)return;
            pending=Guid.NewGuid().ToString("N");
            action=operation;
            sent=Time.realtimeSinceStartup;
            confirm=pin=notice="";
            var payload=string.Join("|",pending,operation,hosting?"host":admin?"admin":"own",operation=="list"?"#"+"*012"[filter]+":"+Convert.ToBase64String(Encoding.UTF8.GetBytes(search.Trim())):target,arg);
            try{LmpClient.Base.System<ModApiSystem>.Singleton.SendModMessage(VesselPin.Management,Encoding.ASCII.GetBytes(payload),false);}
            catch(Exception){Error("Offline");}
        }

        void Error(string message)
        {
            pending=repeat=password=confirm=pin="";
            mode="error";
            notice=message;
        }

        void Login()
        {
            if(password=="" || proof!=null || challenge==null)return;
            var key=password;
            var seed=salt;
            var nonce=challenge;
            password="";
            proof=Task.Run(()=>
            {
                using(var derive=new Rfc2898DeriveBytes(key,seed,210000,HashAlgorithmName.SHA256))
                using(var mac=new HMACSHA256(derive.GetBytes(32)))
                    return Convert.ToBase64String(mac.ComputeHash(nonce));
            });
        }

        void Refresh()
        {
            if(target==""){page=fleetPage;Request("list",page.ToString());}
            else Request("detail",page.ToString());
        }

        void SelectShip(string id,string label)
        {
            target=id;
            newNumber="";
            title=label;
            page=0;
            Refresh();
        }

        void UpdateManagement()
        {
            if(showing && (MainSystem.NetworkState!=ClientState.Running || scene!=HighLogic.LoadedScene))
                CloseManagement();
            if(proof!=null && proof.IsCompleted)
            {
                var result=proof;
                proof=null;
                if(result.IsFaulted)Error("Login failed");
                else Request(settingPassword?(changingHost?"hostpassword":"password"):"login",result.Result);
                settingPassword=false;
            }
            while(inbox.TryDequeue(out var text))
            {
                if(text=="session|admin" || text=="session|host")
                {
                    bool saving=hosting && pending!="" && (action=="password" || action=="hostpassword" || action=="disable");
                    if(showing && admin && !saving && (hosting || text=="session|admin"))
                    {
                        OpenManagement(true);
                        notice="Session ended";
                    }
                    continue;
                }
                var f=text.Split('|');
                if(!showing || pending=="" || f.Length<2 || f[0]!=pending)continue;
                pending="";
                try{Apply(f);}
                catch(FormatException){Error("Retry");}
            }
            if(pending!="" && Time.realtimeSinceStartup-sent>8)Error("Check your connection and the server's Vessel Security plugin.");
            if(pin!="" && Time.realtimeSinceStartup>=expiry){pin="";if(mode=="pin")Refresh();}
            bool typing=showing && (mode=="challenge" || mode=="password" || mode=="list" || mode=="detail" && !admin);
            if(typing!=input)
            {
                input=typing;
                if(typing)InputLockManager.SetControlLock(ControlTypes.KEYBOARDINPUT|ControlTypes.CUSTOM_ACTION_GROUPS,InputId);
                else InputLockManager.RemoveControlLock(InputId);
            }
        }

        void Apply(string[] f)
        {
            mode=f[1];
            switch(mode)
            {
                case "staff" when hosting && f.Length>=5 && f.Length<=10:
                    authenticated=true;
                    more=f[2]=="1";
                    shared=f[3]=="1";
                    welcome=f[4];
                    rows=new string[f.Length-5];
                    Array.Copy(f,5,rows,0,rows.Length);
                    rows=Array.FindAll(rows,x=>x!="");
                    return;
                case "tips" when admin && authenticated:
                    consoleHelp=f.Length==3 && f[2]=="host";
                    return;
                case "console" when admin && authenticated && consoleHelp && f.Length<=12:
                    rows=new string[f.Length-2];
                    Array.Copy(f,2,rows,0,rows.Length);
                    return;
                case "challenge" when f.Length==4:
                    authenticated=false;
                    salt=Convert.FromBase64String(f[2]);
                    challenge=Convert.FromBase64String(f[3]);
                    target=password=title="";
                    page=fleetPage=0;
                    return;
                case "list" when f.Length>=3:
                case "detail" when f.Length>=7:
                    authenticated=admin;
                    more=f[2]=="1";
                    occupied=mode=="detail" && f[3]=="1";
                    isPublic=mode=="detail" && f[3]=="2";
                    if(mode=="detail")
                    {
                        owner=Encoding.UTF8.GetString(Convert.FromBase64String(f[4]));
                        pilot=Encoding.UTF8.GetString(Convert.FromBase64String(f[5]));
                        parent=f[6];
                    }
                    int start=mode=="list"?3:7;
                    rows=new string[f.Length-start];
                    Array.Copy(f,start,rows,0,rows.Length);
                    rows=Array.FindAll(rows,x=>x!="");
                    if(rows.Length>5)throw new FormatException();
                    return;
                case "numbererror" when !admin && f.Length==3:
                    mode="detail";notice=f[2];return;
                case "ok":
                    if(action=="number"){target=title=search=newNumber="";filter=page=fleetPage=0;Refresh();notice="Saved";return;}
                    if(action=="logout"){CloseManagement();return;}
                    if(hosting && (action=="password" || action=="disable"))
                    {OpenManagement(true);notice="Saved";return;}
                    if(action=="hostpassword"){OpenHost();notice="Saved";return;}
                    if(hosting && action!="clear" && action!="allow" && action!="revoke" && action!="recover")
                    {
                        bool signedHost=action=="login";
                        Staff();
                        if(!signedHost)notice="Saved";
                        return;
                    }
                    bool signedIn=action=="login";
                    if(action=="clear" || signedIn){page=fleetPage=0;target=title=owner=pilot=parent="";}
                    Refresh();
                    if(!signedIn)notice="Saved";
                    return;
                case "pin" when f.Length==3 && VesselPin.Valid(f[2]):
                    if(action=="show")mode="detail";
                    showNew=false;pin=f[2];expiry=Time.realtimeSinceStartup+30;return;
                default:Error(f.Length==3?f[2]:"Retry");return;
            }
        }

        int RowHeight=>mode=="list" && admin?58:34;
        int Footer=>(mode=="staff"?StaffTop:mode=="detail"?181:108)+Math.Max(2,rows.Length)*RowHeight+10;

        void OnGUI()
        {
            if(!showing)return;
            int height=mode switch
            {
                "staff"=>confirm!=""?272:Footer+85,
                "password"=>312,
                "help" or "tips" or "console"=>385,
                "detail"=>confirm!=""?236:isPublic?214:Footer+((occupied && !hosting)?83:121),
                "list"=>Footer+83,
                "pin"=>244,
                "challenge"=>notice!=""?196:174,
                _=>204
            };
            if(bounds.width==0)bounds=new Rect((Screen.width-Width)/2,Screen.height/2-180,Width,height);
            bounds.height=height;
            bounds.x=Mathf.Clamp(bounds.x,0,Mathf.Max(0,Screen.width-Width));
            bounds.y=Mathf.Clamp(bounds.y,0,Mathf.Max(0,Screen.height-height));
            var skin=GUI.skin;
            try
            {
                GUI.skin=LmpLook.Current;
                bounds=GUI.Window(Id,bounds,DrawManagement,"LMP - "+T(mode=="help"?"Help":hosting?"Host":admin?"Admin":"Permissions"));
            }
            finally{GUI.skin=skin;}
        }

        static void Label(int x,int y,int width,string text,int h=28)
        {
            var style=new GUIStyle(GUI.skin.label){richText=false,wordWrap=h>30,clipping=TextClipping.Clip,alignment=TextAnchor.MiddleLeft};
            var content=new GUIContent(text);
            if(style.fontSize<=0)style.fontSize=14;
            while(style.fontSize>11 && (style.wordWrap?style.CalcHeight(content,width)>h:style.CalcSize(content).x>width))style.fontSize--;
            if(!style.wordWrap && style.CalcSize(content).x>width)
            {
                int end=text.Length;
                while(end>0 && style.CalcSize(content).x>width)content.text=text.Substring(0,--end)+"…";
                content.tooltip=text;
            }
            GUI.Label(new Rect(x,y,width,h),content,style);
        }
        static bool Button(int x,int y,int w,string label,bool danger=false)
        {
            var style=new GUIStyle(danger?LmpLook.Danger:GUI.skin.button){richText=false,wordWrap=false};
            var content=new GUIContent(label);
            if(style.fontSize==0)style.fontSize=13;
            while(style.fontSize>10 && style.CalcSize(content).x>w-4)style.fontSize--;
            var tint=GUI.backgroundColor;
            if(danger)GUI.backgroundColor=new Color(1f,0.48f,0.48f,1f);
            try{return GUI.Button(new Rect(x,y,w,29),content,style);}
            finally{GUI.backgroundColor=tint;}
        }
        void CopyName(string name)
        {
            GUIUtility.systemCopyBuffer=name;
            notice=GUIUtility.systemCopyBuffer==name?"Name copied":"Retry";
        }

        void Ask(string operation,string arg="",string name="")
        {
            pin="";
            confirm=operation;choice=arg;who=name;
        }
        string Prompt()=>confirm=="reset"?"Generate a replacement PIN? The current PIN will stop working.":
            confirm=="clear" && hosting && occupied?"Make public":
            confirm=="clear"?"Remove protection? Anyone can take control after you leave.":
            confirm=="recover"?"Transfer ownership":"Revoke";

        void DrawHelp()
        {
            if(mode=="console")
            {
                Label(16,29,410,T("Server console"));
                for(int i=0;i<rows.Length;i++)
                {
                    if((rows.Length==5 || rows.Length==6) && rows[0]=="/vs")
                    {
                        int y=60+i*44;
                        Label(16,y,154,rows[i]);
                        Label(176,y,254,T(i==0?"Vessel Security":i==1?"Change password":i==2?"Admin":i==3?"Vessels":i==5?"Welcome message":"Help"),42);
                    }
                    else Label(16,57+26*i,410,rows[i]);
                }
                if(Button(16,335,193,T("Back")))Request("tips","");
                if(Button(225,335,205,T("Log out"))){Request("logout","");}
                return;
            }
            if(mode=="tips")
            {
                Label(16,33,205,T(hosting?"Host":"Admin")+"  /  "+T("Help"));
                if(consoleHelp && Button(220,33,210,T("Server console"))){Request("console","");return;}
                Label(16,70,410,T("Admins can see the owner, pilot and PIN. Showing a PIN does not grant control."),76);
                Label(16,147,410,T("Transfer only parked vessels to an online player. This replaces the PIN and clears trusted pilots."),75);
                Label(16,231,410,T(hosting?"Share only the admin password. Keep the host password private.":"Log out when finished. Admin access expires after 15 minutes of inactivity."),72);
                if(Button(16,335,193,T("Back"))){if(hosting)Staff();else Refresh();}
                if(Button(225,335,205,T("Log out"))){Request("logout","");}
                return;
            }
            Label(16,32,412,T("Set a four-digit PIN in flight while you control the vessel. It locks when you leave."),55);
            Label(16,91,412,"!lock 0123 42     "+T("Set PIN")+"  /  "+T("Vessel number"));
            Label(16,120,412,"!unlock 0123     "+T("Unlock"));
            Label(16,149,412,"!unlock     "+T("Resume control"));
            Label(16,178,412,"!status     "+T("Status"));
            Label(16,209,412,"!vessels     "+T("Permissions"));
            Label(16,238,412,"!help     "+T("Help")+"     •     !help unlock");
            Label(16,266,412,"!language     "+T("Language"));
            Label(16,294,412,T("Wait for a private !help reply before using a PIN. Never send digits alone."),48);
            if(Button(16,348,193,T("Close")))CloseManagement();
            if(Button(225,348,205,T("Permissions")))OpenManagement(false);
        }

        void DrawManagement(int unused)
        {
            var tint=GUI.color;
            GUI.color=new Color(0.15f,0.15f,0.18f,0.96f);
            GUI.DrawTexture(new Rect(3,27,Width-6,bounds.height-30),Texture2D.whiteTexture);
            GUI.color=tint;
            if(LmpLook.Close(Width)){CloseManagement();return;}
            GUI.DragWindow(new Rect(0,0,Width-30,25));
            if(pending!="" || proof!=null){Label(16,48,410,T("Checking..."));return;}
            if(mode=="help" || mode=="tips" || mode=="console")
            {
                DrawHelp();
                return;
            }
            if(hosting && DrawHost())return;
            if(mode=="challenge")
            {
                Label(16,36,280,T(hosting?"Host password":"Admin password"));
                password=GUI.PasswordField(new Rect(16,70,412,30),password,'*',128);
                if(notice!="")Label(16,102,410,T(notice),28);
                int loginY=notice!=""?140:118;
                if(Button(16,loginY,200,T("Cancel"))){if(hosting)OpenManagement(true);else CloseManagement();return;}
                if(Button(225,loginY,203,T("Log in")) || (Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Return))Login();
                return;
            }
            if(mode=="pin")
            {
                Label(16,36,410,T("New PIN")+"   •   "+title);
                Label(16,76,155,showNew?pin:"****");
                if(Button(180,76,250,T(showNew?"Hide PIN":"Show PIN")))showNew=!showNew;
                Label(16,108,410,T("Save privately. Share only the PIN."),42);
                Label(16,149,410,T("New PIN")+"   •   "+Mathf.CeilToInt(expiry-Time.realtimeSinceStartup)+" s");
                if(Button(16,190,200,T("Close")))CloseManagement();
                else if(Button(225,190,203,T("Continue")))Refresh();
                return;
            }
            if(mode=="error")
            {
                string reason=notice=="Admin disabled"?"Shared login is off. Ask the host for access.":
                    notice=="Retry"?"Refresh and try again.":notice;
                if(reason=="Host setup")
                {
                    Label(16,38,410,T("Set password")+"   •   "+T("Server console"));
                    Label(16,75,410,"/vs password");
                }
                else Label(16,40,410,T(reason),72);
                if(Button(16,134,200,T("Close")))CloseManagement();
                else if(Button(225,134,203,T("Retry"))){if(hosting && notice!="Login failed")OpenHost();else OpenManagement(admin);}
                return;
            }
            bool detail=mode=="detail";
            Label(16,32,detail?277:195,detail?title:T(admin?"Vessels":"My vessels"));
            if(!detail && Button(214,32,88,T("Help")))
            {
                if(admin)Request("tips","");else PlayerHelp();
                return;
            }
            if(hosting && Button(308,32,122,T("Host"))){Staff();return;}
            if(admin && !hosting && authenticated && Button(308,32,122,T("Log out"))){Request("logout","");return;}
            if(confirm!="")
            {
                Label(16,74,410,T(Prompt())+(who==""?"":"  "+who),58);
                if(confirm=="clear" && hosting && occupied)Label(16,138,410,T("In use")+"   •   "+T("Pilot")+"   "+pilot);
                if(confirm=="recover")Label(16,133,410,T("Reset PIN")+" • "+T("Revoke")+" "+T("Trusted pilots"),38);
                if(confirm=="revoke")Label(16,128,410,T("The current pilot keeps control until they leave."),45);
                if(Button(16,182,200,T("Cancel")))confirm="";
                if(Button(225,182,203,T("Confirm"),true))Request(confirm,choice);
                return;
            }
            if(detail)
            {
                Label(16,62,410,"ID   "+target.ToUpperInvariant());
                Label(16,88,255,T("Owner")+"   "+(isPublic?"—":owner==""?T("Unavailable"):owner));
                Label(16,114,255,T("Pilot")+"   "+(pilot==""?"—":pilot));
                if(isPublic)
                {
                    Label(277,90,154,T("Public"));
                    if(Button(16,157,126,T("Back"))){target=title="";Refresh();}
                    return;
                }
                if(!admin)
                {
                    Label(277,86,154,T("Vessel number"));
                    newNumber=GUI.TextField(new Rect(277,115,55,28),newNumber,3);
                    if(Button(338,115,93,T("Change")))
                    {
                        if(VesselPin.ValidNumber(newNumber))Request("number",newNumber);
                        else notice="Choose a number from 1 to 999.";
                        return;
                    }
                }
                if(admin)
                {
                    if(Button(277,89,154,T(pin==""?"Show PIN":"Hide PIN")))
                    {
                        if(pin=="")Request("show","");else pin="";
                        return;
                    }
                    Label(283,118,140,pin==""?"••••":pin);
                }
                Label(16,147,410,T("Pilot access")+"  •  "+T(occupied?"In use":"Locked")+
                    (parent.Length==32?"  •  "+T("Parent")+" "+parent.Substring(0,8).ToUpperInvariant():""));
            }
            else
            {
                search=GUI.TextField(new Rect(14,69,188,29),search,64);
                bool submit=Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Return;
                if(Button(207,69,83,T("Search")) || submit)
                {
                    if(submit)Event.current.Use();
                    page=fleetPage=0;Refresh();return;
                }
                if(Button(295,69,98,T(Filters[filter])))
                {filter=(filter+1)%(admin?4:3);page=fleetPage=0;Refresh();return;}
                if(Button(398,69,33,"×")){search="";filter=page=fleetPage=0;Refresh();return;}
            }
            int y=detail?181:108;
            if(rows.Length==0)Label(16,y,412,T(detail?"No pilots":admin || search!="" || filter!=0 || page>0?"No vessels on this page.":"Set a four-digit PIN in flight while you control the vessel. It locks when you leave."),68);
            foreach(string row in rows)
            {
                string[] f=row.Split(',');
                if(f.Length!=3 && (detail || f.Length!=4 && f.Length!=6))continue;
                string name;
                try{name=Encoding.UTF8.GetString(Convert.FromBase64String(detail?f[0]:f[1]));}
                catch(FormatException){continue;}
                if(!detail)
                {
                    if(f[0].Length!=32)continue;
                    if(name.StartsWith("#autoLOC_"))name=Localizer.Format(name);
                    if(name=="")name=T("Unnamed vessel");
                    var label=(f.Length>=4 && VesselPin.ValidNumber(f[3])?"#"+f[3]+"  ":"")+name+"  ·  "+f[0].Substring(0,8).ToUpperInvariant();
                    if(Button(14,y,304,label)){SelectShip(f[0],label);return;}
                    Label(326,y,112,T(f[2]=="2"?"Public":f[2]=="1"?"In use":"Locked"));
                    if(admin && f.Length==6)
                    {
                        try
                        {
                            string parentName=Encoding.UTF8.GetString(Convert.FromBase64String(f[4]));
                            string driver=Encoding.UTF8.GetString(Convert.FromBase64String(f[5]));
                            Label(18,y+29,209,T("Owner")+"  "+(parentName==""?"—":parentName),23);
                            Label(228,y+29,202,T("Pilot")+"  "+(driver==""?"—":driver),23);
                        }
                        catch(FormatException){}
                    }
                }
                else
                {
                    bool trusted=f[1]=="1";
                    Label(16,y,admin?161:193,(trusted?"✓  ":"")+name);
                    if(!admin && Button(214,y,107,T("Copy name"))){CopyName(name);return;}
                    if(Button(admin?180:327,y,admin?103:104,T(trusted?"Revoke":"Allow")))
                    {
                        if(trusted)Ask("revoke",f[0],name);else Request("allow",f[0]);
                        return;
                    }
                    if(admin && !occupied && f[2]=="1" && Button(288,y,144,T("Transfer ownership")))
                    {Ask("recover",f[0],name);return;}
                }
                y+=RowHeight;
            }
            y=Footer;
            if(!detail && admin && authenticated && !hosting && Button(14,y,114,T("Host"))){OpenHost();return;}
            if(detail && Button(14,y,114,T("Back"))){target=title="";Refresh();return;}
            if(Button(134,y,113,T("Refresh"))){Refresh();return;}
            if(page>0 && Button(260,y,46,"‹")){page--;if(!detail)fleetPage=page;Refresh();return;}
            Label(317,y,50,(page+1).ToString());
            if(more && Button(381,y,50,"›")){page++;if(!detail)fleetPage=page;Refresh();return;}
            if(detail && (!occupied || hosting))
            {
                if(!admin && Button(14,y+38,201,T("Reset PIN")))Ask("reset");
                if(Button(222,y+38,209,T("Make public"),true))Ask("clear");
            }
            string hint=notice!=""?T(notice):detail?"✓  "+T("Trusted pilot")+"    •    "+T("Resume control"):
                T("Search")+"   •   #42   /   ID   /   "+T("Vessel")+(admin?"   /   "+T("Owner")+"   /   "+T("Pilot"):"");
            Label(16,(int)bounds.height-48,414,hint,39);
        }
    }
}
