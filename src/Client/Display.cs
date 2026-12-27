using KSP.Localization;
using static VesselSecurity.ClientLanguage;
using UnityEngine;

namespace VesselSecurity
{
    public sealed partial class Panel
    {
        const int W=300, WindowId=0x52A5C1, Pad=12, Span=W-2*Pad;
        Rect window;
        Texture2D icon;
        GUIStyle nameStyle, detail, center, number, mask;
        GUISkin styled;
        int Height=>Entering?377:confirm!=""?204:state=="owner"?270:
            state=="public"?271:state=="legacy"?196:193;
        static readonly string[] Keys={"1","2","3","4","5","6","7","8","9","Clear","0","Delete"};

        void Styles()
        {
            if(styled==GUI.skin && nameStyle!=null)return;
            styled=GUI.skin;
            nameStyle=new GUIStyle(styled.label){fontStyle=FontStyle.Bold,fontSize=16,wordWrap=false,richText=false,clipping=TextClipping.Clip,alignment=TextAnchor.MiddleLeft};
            detail=new GUIStyle(styled.label){fontSize=13,alignment=TextAnchor.MiddleLeft,wordWrap=true,richText=false};
            center=new GUIStyle(detail){alignment=TextAnchor.MiddleCenter};
            number=new GUIStyle(styled.button){fontSize=18};
            mask=new GUIStyle(styled.box){alignment=TextAnchor.MiddleCenter,fontSize=18,fontStyle=FontStyle.Bold};
        }
        static GUIStyle Fit(GUIStyle style,string text,float width,float height,bool wrap=false)
        {
            var content=new GUIContent(text);
            if(!wrap && !style.wordWrap && style.CalcSize(content).x<=width)return style;
            var fit=new GUIStyle(style){wordWrap=wrap,clipping=TextClipping.Clip};
            if(fit.fontSize<=0)fit.fontSize=14;
            while(fit.fontSize>10 && (wrap?fit.CalcHeight(content,width)>height:fit.CalcSize(content).x>width))
                fit.fontSize--;
            return fit;
        }
        static void LocalLabel(Rect rect,string key,GUIStyle style,bool wrap=false)
        {
            string text=T(key);
            GUI.Label(rect,text,Fit(style,text,rect.width,rect.height,wrap));
        }
        void Key(int x,int y,int w,int h,string text,string action,bool enabled=true,bool danger=false)
        {
            var was=GUI.enabled;
            GUI.enabled=was && enabled && (!Busy || action=="close");
            string caption=T(text);
            var style=danger?LmpLook.Danger:action.Length==1?number:GUI.skin.button;
            var tint=GUI.backgroundColor;
            if(danger)GUI.backgroundColor=new Color(1f,0.48f,0.48f,1f);
            bool click=GUI.Button(new Rect(x,y,w,h),caption,Fit(style,caption,w,h));
            GUI.backgroundColor=tint;
            GUI.enabled=was;
            if(click){keyboard=true;Act(action);}
        }
        void Line(int y,string text,string action,bool danger=false)=>Key(Pad,y,Span,30,text,action,true,danger);
        void Note(string text,bool error=false,int y=91,int height=44)
        {
            LocalLabel(new Rect(Pad+3,y,Span-6,height),text,error?LmpLook.Error:detail,true);
        }
        void HandleKeyboard(Event e)
        {
            if(e.type!=EventType.KeyDown || !keyboard || e.control || e.alt || e.command)return;
            string action=null;
            if(e.keyCode==KeyCode.Escape)action=confirm!="" || setup!=""?"cancel":"close";
            else if(Entering)
            {
                if(e.keyCode==KeyCode.Return || e.keyCode==KeyCode.KeypadEnter)action="drive";
                else if(e.keyCode==KeyCode.Backspace)action="del";
                else if(e.keyCode==KeyCode.Delete)action="clear";
                else if(e.character>='0' && e.character<='9')action=e.character.ToString();
            }
            if(action!=null){Act(action);e.Use();}
        }
        void OnGUI()
        {
            if(!visible || hidden || !Ready)return;
            if(keyboard && Entering && Event.current.type==EventType.KeyDown)
                GUIUtility.keyboardControl=0;
            HandleKeyboard(Event.current);
            if(!visible)return;
            if(window.width==0)window=new Rect(Mathf.Round(Screen.width*.9f-2*W-8),Mathf.Round(Screen.height*.5f-200),W,Height);
            window.height=Height;
            window.x=Mathf.Clamp(window.x,0,Mathf.Max(0,Screen.width-W));
            window.y=Mathf.Clamp(window.y,0,Mathf.Max(0,Screen.height-window.height));
            var skin=GUI.skin;
            var color=GUI.color;
            try
            {
                GUI.skin=LmpLook.Current;
                GUI.color=Color.white;
                Styles();
                window=GUI.Window(WindowId,window,DrawWindow,"LMP - "+T("Vessel Security"));
                if(raise){GUI.BringWindowToFront(WindowId);raise=false;}
            }
            finally{GUI.skin=skin;GUI.color=color;}
        }
        void DrawWindow(int _)
        {
            var tint=GUI.color;
            GUI.color=new Color(0.15f,0.15f,0.18f,0.98f);
            GUI.DrawTexture(new Rect(3,28,W-6,Height-31),Texture2D.whiteTexture);
            GUI.color=tint;
            if(LmpLook.Close(W)){Close();return;}
            GUI.Box(new Rect(Pad,32,Span,55),GUIContent.none);
            string name=vessel.vesselName??T("Unnamed vessel");
            if(name.StartsWith("#autoLOC_"))name=Localizer.Format(name);
            if(shipNumber!="")name="#"+shipNumber+"  "+name;
            name=name.Replace('\n',' ').Replace('\r',' ');
            var content=new GUIContent(name);
            if(nameStyle.CalcSize(content).x>Span-20)
            {
                int n=Mathf.Min(60,name.Length);
                do{content.text=name.Substring(0,--n)+"...";}while(n>0 && nameStyle.CalcSize(content).x>Span-20);
            }
            GUI.Label(new Rect(20,34,260,25),content,nameStyle);
            var title=state=="trusted"?"Trusted pilot":state=="public" || state=="uncommanded"?"Public":state=="owner"?"Protected":state=="mine"?"Protected":
                state=="locked" || state=="reset"?"Locked":state=="guest"?"Guest access":state=="legacy"?"Shared PIN":
                state=="watch"?"In use":state=="offline"?"Offline":state=="sync"?"Waiting":"Checking...";
            LocalLabel(new Rect(20,59,132,24),title,state=="owner" || state=="mine" || state=="guest"?LmpLook.Good:detail);
            GUI.Label(new Rect(156,59,124,24),"ID  "+id.Substring(0,8).ToUpperInvariant(),center);
            if(confirm!="")Confirmation();
            else if(Entering)Keypad();
            else if(state=="owner" || state=="legacy")Owner();
            else if(state=="public")
            {
                bool conflict=feedback=="Number in use. Choose another or use Auto." || feedback=="Choose a number from 1 to 999.";
                Note(conflict || feedback=="Wait for sync and try again." || feedback=="LMP identity unavailable."?feedback:feedback=="Protection removed."?"Protection removed. Anyone can fly this vessel.":"Set a PIN to lock this vessel when you leave it.");
                LocalLabel(new Rect(Pad+3,136,154,30),"Vessel number",detail);
                Key(171,136,117,30,chosenNumber==""?"Auto":"#"+chosenNumber,"number");
                Line(170,"Set PIN","choose");
                Line(203,"Generate random PIN","arm");
                LocalLabel(new Rect(Pad,235,Span,24),"Close to keep this vessel public.",center);
            }
            else Status();
            GUI.DragWindow(new Rect(0,0,W-28,30));
        }
        static string FeedbackLabel(string text)=>text switch
        {
            "No response from Vessel Security." or "Could not reach Vessel Security."=>"Offline",
            "Check the local owner key."=>"Unable to read the local owner key.",
            "No lock on this vessel."=>"Public",
            "Ask the owner to reset the PIN or the host to clear protection."=>"Older lock. Ask the owner to reset the PIN or the host to clear it.",
            "PIN changed in chat."=>"New PIN",
            _=>text
        };
        void Keypad()
        {
            bool choosing=setup=="number";
            string prompt=choosing?T("Vessel number")+"  1–999":setup==""?"Enter the four-digit PIN":first==""?"Choose a four-digit PIN":"Enter the same PIN again";
            if(!keyboard)prompt="Click the keypad to type.";
            LocalLabel(new Rect(Pad,91,Span,24),feedback!=""?FeedbackLabel(feedback):prompt,feedback!=""?LmpLook.Error:center);
            if(choosing)GUI.Box(new Rect(53,119,194,32),digits==""?T("Auto"):digits,mask);
            else for(int i=0;i<VesselPin.Length;i++)
                GUI.Box(new Rect(53+i*50,119,44,32),i<digits.Length?"*":"",mask);
            for(int i=0;i<Keys.Length;i++)
            {
                string action=i==9?"clear":i==11?"del":Keys[i];
                Key(Pad+94*(i%3),158+42*(i/3),88,38,Keys[i],action,(i!=9 && i!=11)||digits.Length>0);
            }
            Key(Pad,332,111,32,setup==""?"Spectate":"Cancel",setup==""?"close":"cancel");
            Key(129,332,159,32,Busy?"Checking...":choosing?(digits==""?"Auto":"Confirm"):setup==""?"Unlock":first==""?"Next":"Save PIN","drive",choosing?digits=="" || VesselPin.ValidNumber(digits):VesselPin.Valid(digits));
        }
        void Owner()
        {
            if(state=="legacy")
            {
                Note("Shared PIN");
                Line(150,"Remove protection","remove",true);
                return;
            }
            int y=155;
            if(issued!="")
            {
                GUI.Box(new Rect(Pad,96,126,30),revealing?issued:"****",mask);
                Key(143,96,145,30,revealing?"Hide PIN":"Show PIN","show");
                Note(string.Format(T("PIN display expires in {0}s."),RevealSeconds),false,127,24);
            }
            else
            {
                string text=feedback=="LMP identity unavailable." || feedback.StartsWith("E03") || feedback.StartsWith("Reset PIN")?feedback:
                    feedback.StartsWith("Old lock")?"Set a new four-digit PIN.":"Protected. Locks on exit.";
                Note(text,feedback.StartsWith("E03"),89,27);
                Line(121,"View current PIN","reveal");
            }
            Line(y,"Change PIN","choose");
            Line(y+34,"Reset PIN","rotate");
            Line(y+68,"Remove protection","remove",true);
        }
        void Confirmation()
        {
            bool reset=confirm=="rotate";
            Note(reset?"Generate a replacement PIN? The current PIN will stop working.":"Remove protection? Anyone can take control after you leave.",false,91,55);
            Key(Pad,155,111,32,"Cancel","cancel");
            Key(129,155,159,32,reset?"Reset PIN":"Make public",confirm,true,!reset);
        }
        void Status()
        {
            switch(state)
            {
                case "uncommanded":Note("Debris or no command part.");Line(148,"Close","close");break;
                case "trusted":Note("Resume without the PIN. Only the owner can change it.");Line(148,"Resume control","owner");break;
                case "mine":Note("You own this vessel. Resume without a PIN.");Line(148,"Resume control","owner");break;
                case "watch":Note("Another pilot has control. Wait for them to leave.");Line(148,"Spectate","close");break;
                case "sync":Note("No active pilot. Wait for LMP to sync before requesting control.");Line(148,"Request control","control");break;
                case "guest":Note("Access granted until you leave this vessel.");Line(148,"Continue","close");break;
                case "reset":Note("Older lock. Ask the owner to reset the PIN or the host to clear it.");Line(148,"Spectate","close");break;
                case "offline":Note(localError?"Unable to read the local owner key.":"Check your connection and the server's Vessel Security plugin.");Line(148,"Retry","status");break;
                default:Note("Checking...");Line(148,"Close","close");break;
            }
        }
    }
}
