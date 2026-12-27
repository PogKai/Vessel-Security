using System;
using static Retooled.Security.ClientLanguage;
using HarmonyLib;
using LmpClient;
using LmpClient.Base;
using LmpClient.Events;
using LmpClient.Windows.Status;
using LmpCommon.Enums;
using UnityEngine;

namespace Retooled.Security
{
    internal sealed class LmpLook : StyleLibrary
    {
        internal static GUISkin Current => Skin!=null?Skin:HighLogic.Skin;
        internal static GUIStyle Good => BoldGreenLabelStyle??Current.label;
        internal static GUIStyle Error => BoldRedLabelStyle??Current.label;
        internal static GUIStyle Danger => RedFontButtonStyle??Current.button;
        internal static GUIContent Security => new GUIContent("  "+T("Vessel Security"),LockIcon?.image,
            T("Set, change or enter a vessel PIN"));
        internal static bool Close(int width)
        {
            var rect=new Rect(width-25,4,20,20);
            if(CloseIcon==null)return GUI.Button(rect,"X");
            var old=GUI.backgroundColor;
            GUI.backgroundColor=Color.red;
            try{return GUI.Button(rect,CloseIcon,CloseButtonStyle);}
            finally{GUI.backgroundColor=old;}
        }
    }

    [KSPAddon(KSPAddon.Startup.MainMenu,true)]
    public sealed partial class SecurityMenu : MonoBehaviour
    {
        internal static Panel Flight;
        internal static bool Installed, OpenNext;
        static bool expanded;
        static GUIContent button;
        static int buttonLanguage=-1;

        void Awake()
        {
            DontDestroyOnLoad(this);
            Instance=this;
            ModApiEvent.onModMessageReceived.Add(ReceiveManagement);
            GameEvents.onHideUI.Add(CloseManagement);
            if(Installed)return;
            try
            {
                var hook=AccessTools.Method(typeof(StatusWindow),"DrawTopButtons");
                if(hook==null)throw new MissingMethodException("LMP status menu");
                new Harmony("Retooled.VesselSecurity.Menu").Patch(hook,
                    postfix:new HarmonyMethod(typeof(SecurityMenu),nameof(DrawEntry)));
                Installed=true;
                Debug.Log("[RVS] Vessel Security added to LMP.");
            }
            catch(Exception e)
            {
                Debug.LogWarning("[RVS] LMP menu unavailable. Using flight toolbar. "+e.Message);
            }
        }
        void Update()
        {
            UpdateManagement();
            if(MainSystem.NetworkState!=ClientState.Running)expanded=OpenNext=false;
            if(HighLogic.LoadedSceneIsFlight)expanded=false;
        }
        static bool InFlight=>Flight!=null && Flight.Ready;
        internal static void Toggle()
        {
            if(Instance!=null && Instance.showing){Instance.CloseManagement();return;}
            if(!InFlight){expanded=!expanded;return;}
            if(Flight.Visible)Flight.Close();
            else Flight.Open();
        }
        static void DrawEntry()
        {
            if(MainSystem.NetworkState!=ClientState.Running)return;
            if(button==null || buttonLanguage!=Current){buttonLanguage=Current;button=LmpLook.Security;}
            bool inFlight=InFlight;
            bool open=Instance.showing || (inFlight?Flight.Visible:expanded);
            if(GUILayout.Toggle(open,button,GUI.skin.button,GUILayout.Height(29))!=open)Toggle();
            if(open)
            {
                GUILayout.BeginHorizontal();
                if(GUILayout.Button(T("Permissions"),GUILayout.Height(26)))Instance.OpenManagement(false);
                if(GUILayout.Button(T("Admin"),GUILayout.Height(26)))Instance.OpenManagement(true);
                if(GUILayout.Button(new GUIContent("?",T("Help")),GUILayout.Width(27),GUILayout.Height(26)))Instance.PlayerHelp();
                GUILayout.EndHorizontal();
                if(GUILayout.Button(T("Host"),GUILayout.Height(26)))Instance.OpenHost();
            }
            if(!inFlight && expanded)
            {
                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.Label(T("Set a four-digit PIN in flight while you control the vessel. It locks when you leave."));
                OpenNext=GUILayout.Toggle(OpenNext,T("Open on next flight"));
                GUILayout.EndVertical();
            }
        }
    }
}
