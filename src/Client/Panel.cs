using System;
using System.IO;
using System.Collections.Concurrent;
using System.Text;
using KSP.UI.Screens;
using UnityEngine;
using LmpClient;
using LmpClient.Events;
using LmpClient.Systems.Lock;
using LmpClient.Systems.ModApi;
using LmpCommon.Enums;

[assembly:System.Reflection.AssemblyVersion("1.0.0.0")]
[assembly:System.Reflection.AssemblyInformationalVersion("1.0.0-rc.1")]

namespace VesselSecurity
{
    [DefaultExecutionOrder(-10000)]
    [KSPAddon(KSPAddon.Startup.Flight,false)]
    public sealed partial class Panel : MonoBehaviour
    {
        const string Channel=VesselPin.Channel, InputId="VesselSecurity.panel";
        readonly ConcurrentQueue<string> responses=new ConcurrentQueue<string>();
        ApplicationLauncherButton toolbar;
        internal bool Visible=>visible;
        internal bool Ready=>vessel!=null && FlightGlobals.ready && id!="";
        Vessel vessel;
        string id="", pending="", state="", feedback="", digits="", issued="", confirm="";
        string setup="", first="";
        string chosenNumber="",shipNumber="";
        bool Entering => state=="locked" || setup!="";
        bool Busy => pending!="" && !polling;
        int RevealSeconds => Mathf.Max(0,Mathf.CeilToInt(expire-Time.realtimeSinceStartup));
        bool keyboard, localError;
        string guardName="",cachedKey;
        bool visible, hidden, autoShown, revealing, inputLocked, polling, raise;
        float sent, refresh, expire;
        string KeyFile
        {
            get
            {
                string root=Path.Combine(KSPUtil.ApplicationRootPath,"GameData");
                string key=Path.Combine(root,"VesselSecurity","PluginData","Keys",id+".key");
                return File.Exists(key)?key:Path.Combine(root,"RetooledSecurity","PluginData","Keys",id+".key");
            }
        }
        string LegacyKey()
        {
            if(!File.Exists(KeyFile))return "";
            var saved=File.ReadAllText(KeyFile).Trim();
            if(saved.Length!=64 || !Array.TrueForAll(saved.ToCharArray(),Uri.IsHexDigit))
                throw new InvalidDataException("Invalid legacy owner key");
            return saved;
        }
        void Start()
        {
            SecurityMenu.Flight=this;
            PartEvent.onPartCoupled.Add(Coupled);
            VesselReloadEvent.onLmpVesselReloaded.Add(Reloaded);
            if(!SecurityMenu.Installed)GameEvents.onGUIApplicationLauncherReady.Add(AddToolbar);
            GameEvents.onHideUI.Add(Hide);
            GameEvents.onShowUI.Add(Unhide);
            ModApiEvent.onModMessageReceived.Add(Receive);
            if(!SecurityMenu.Installed && ApplicationLauncher.Ready) AddToolbar();
        }
        void AddToolbar()
        {
            if(toolbar!=null || ApplicationLauncher.Instance==null)return;
            icon=GameDatabase.Instance.GetTexture("LunaMultiplayer/Button/LMPButton",false)??Texture2D.whiteTexture;
            toolbar=ApplicationLauncher.Instance.AddModApplication(Open,Close,null,null,null,null,
                ApplicationLauncher.AppScenes.FLIGHT,icon);
        }
        void Hide(){hidden=true;revealing=false;digits=first=issued=confirm=feedback="";Focus(false);}
        void Unhide(){hidden=false;refresh=0;}
        void Focus(bool active)
        {
            if(active==inputLocked)return;
            inputLocked=active;
            if(active) InputLockManager.SetControlLock(ControlTypes.KEYBOARDINPUT|ControlTypes.CUSTOM_ACTION_GROUPS|ControlTypes.PAUSE,InputId);
            else InputLockManager.RemoveControlLock(InputId);
        }
        void OnDestroy()
        {
            PartEvent.onPartCoupled.Remove(Coupled);
            VesselReloadEvent.onLmpVesselReloaded.Remove(Reloaded);
            if(SecurityMenu.Flight==this)SecurityMenu.Flight=null;
            GameEvents.onGUIApplicationLauncherReady.Remove(AddToolbar);
            GameEvents.onHideUI.Remove(Hide);
            GameEvents.onShowUI.Remove(Unhide);
            ModApiEvent.onModMessageReceived.Remove(Receive);
            Focus(false);
            if(toolbar!=null && ApplicationLauncher.Instance!=null) ApplicationLauncher.Instance.RemoveModApplication(toolbar);
        }
        public void Open()
        {
            visible=true;raise=true;keyboard=true;
            if(toolbar!=null)toolbar.SetTrue(false);
            if(pending=="") Request("status");
        }
        public void Close()
        {
            visible=false; revealing=false;chosenNumber=shipNumber="";
            digits=issued=confirm=feedback=setup=first=pending=state="";
            if(toolbar!=null)toolbar.SetFalse(false);
            Focus(false);
        }
        void Receive(string name,byte[] bytes)
        {
            if(name==Channel && bytes!=null && bytes.Length<=320)
                responses.Enqueue(Encoding.ASCII.GetString(bytes));
        }
        void Request(string action)
        {
            if(pending!="" || id=="")return;
            if(MainSystem.NetworkState!=ClientState.Running){state="offline";return;}
            try
            {
                localError=false;
                string owner="#";
                if(action=="legacy-status")
                {
                    action="status";
                    owner=cachedKey=LegacyKey();
                    if(owner=="")return;
                }
                polling=action=="status";
                pending=Guid.NewGuid().ToString("N");
                sent=Time.realtimeSinceStartup;
                // Keep typed digits out of status requests.
                var code=action=="drive" || ((action=="arm" || action=="rotate") && setup!="")?digits:"";
                if((code!="" || action=="drive") && !VesselPin.Valid(code)){pending="";return;}
                string payload=action=="status"?"lang="+Words.Codes[ClientLanguage.Current]:code;
                if(action=="arm" && chosenNumber!="")payload+="#"+chosenNumber;
                var body=string.Join("|",id,pending,action,payload,owner);
                LmpClient.Base.System<ModApiSystem>.Singleton.SendModMessage(Channel,Encoding.ASCII.GetBytes(body),false);
                if(action!="status"){digits=feedback=issued=confirm=setup=first="";revealing=false;}
            }
            catch(Exception e)
            {
                localError=e is IOException || e is UnauthorizedAccessException || e is InvalidDataException;
                pending=setup=first=digits=issued=confirm="";state="offline";
                feedback=localError?"Check the local owner key.":"Could not reach Vessel Security.";
                refresh=Time.realtimeSinceStartup+10;
                Debug.LogWarning("[Vessel Security] "+e.GetType().Name);
            }
        }
        void Reloaded(Vessel target)
        {
            if(target!=null && !target.isEVA && target==FlightGlobals.ActiveVessel)
                StartCoroutine(RefreshRoster(target));
        }

        System.Collections.IEnumerator RefreshRoster(Vessel target)
        {
            yield return new WaitForSecondsRealtime(1);
            if(target==null || !target.loaded || target!=FlightGlobals.ActiveVessel ||
               MainSystem.NetworkState!=ClientState.Running || !LmpClient.VesselUtilities.VesselCommon.IsSpectating)yield break;
            int seated=0;
            foreach(var part in target.parts)
            {
                if(part==null || part.protoModuleCrew==null || part.protoModuleCrew.Contains(null))yield break;
                seated+=part.protoModuleCrew.Count;
            }
            if(seated!=target.GetCrewCount())target.RebuildCrewList();
        }

        Guid coupledTarget;
        float coupledAt;

        void Coupled(Part from,Part to,Guid removed)
        {
            if(tracked==Guid.Empty || removed!=tracked || to==null || to.vessel==null ||
               MainSystem.NetworkState!=ClientState.Running)return;
            coupledTarget=to.vessel.id;
            coupledAt=Time.realtimeSinceStartup;
        }

        void RestoreFocus()
        {
            if(coupledTarget==Guid.Empty)return;
            float elapsed=Time.realtimeSinceStartup-coupledAt;
            if(MainSystem.NetworkState!=ClientState.Running || !HighLogic.LoadedSceneIsFlight ||
               elapsed>4 || FlightGlobals.ActiveVessel!=null && FlightGlobals.ActiveVessel.id!=tracked)
            {
                coupledTarget=Guid.Empty;
                return;
            }
            if(elapsed<0.5f || FlightGlobals.ActiveVessel!=null || !FlightGlobals.ready)return;
            var target=FlightGlobals.FindVessel(coupledTarget);
            if(target==null || !target.loaded || target.rootPart==null ||
               LockSystem.LockQuery.GetControlLockOwner(coupledTarget)!="RVS-"+coupledTarget.ToString("N"))return;
            coupledTarget=Guid.Empty;
            FlightGlobals.ForceSetActiveVessel(target);
        }

        void Update()
        {
            RestoreFocus();
            var current=FlightGlobals.ActiveVessel;
            if(current!=vessel || (current!=null && current.id!=tracked))
            {
                Close();vessel=current;
                tracked=current==null?Guid.Empty:current.id;
                id=tracked==Guid.Empty?"":tracked.ToString("N");
                guardName="RVS-"+id;
                cachedKey=null;autoShown=false;localError=false;
                Reloaded(current);
            }
            if(vessel==null || !FlightGlobals.ready){Focus(false);return;}
            if(vessel.state==Vessel.State.DEAD || vessel.parts==null || vessel.parts.Count==0)
            {
                if(visible)Close();
                return;
            }
            float now=Time.realtimeSinceStartup;
            if(MainSystem.NetworkState!=ClientState.Running)
            {
                state="offline";pending=digits=issued=confirm=feedback=setup=first="";
                autoShown=false;localError=false;refresh=0;Focus(false);return;
            }
            if(SecurityMenu.Managing){Focus(false);return;}
            if(SecurityMenu.OpenNext && id!=""){SecurityMenu.OpenNext=false;Open();}
            var guard=LockSystem.LockQuery.GetControlLockOwner(vessel.id)==guardName;
            if(guard && !autoShown){autoShown=true;Open();}
            if(!guard)autoShown=false;
            while(responses.TryDequeue(out var raw))
            {
                var fields=raw.Split('|');
                if((fields.Length!=5 && fields.Length!=6) || fields[0]!=id || pending=="" || fields[1]!=pending)continue;
                pending="";refresh=now+(fields[2]=="sync"?1.5f:4);
                if(state!=fields[2]){confirm=digits=issued=feedback=setup=first="";revealing=false;keyboard=true;}
                state=fields[2];
                shipNumber=fields.Length==6 && VesselPin.ValidNumber(fields[5])?fields[5]:"";
                if(state!="public")chosenNumber="";
                if(fields[3]=="Legacy proof available")
                {
                    if(cachedKey==null)Request("legacy-status");
                    continue;
                }
                if(fields[3]=="PIN changed in chat."){issued="";revealing=false;}
                if(fields[3]!="")feedback=fields[3];
                if(VesselPin.Valid(fields[4]) && visible && !hidden){issued=fields[4];expire=now+60;revealing=false;}
            }
            if(pending!="" && now-sent>6){state="offline";pending=digits=first=setup=confirm=issued="";feedback="No response from Vessel Security.";refresh=now+8;}
            if(issued!="" && now>=expire){issued=feedback="";revealing=false;}
            if(visible && !hidden && state!="offline" && pending=="" && now>refresh)Request("status");
            if(visible && (Input.GetMouseButtonDown(0)||Input.GetMouseButtonDown(1)))
            {
                var pos=Input.mousePosition;
                keyboard=window.Contains(new Vector2(pos.x,Screen.height-pos.y));
                if(!keyboard)revealing=false;
            }
            Focus(visible && !hidden && keyboard && Entering);
        }
        Guid tracked;

        void Act(string action)
        {
            if(action=="close"){Close();return;}
            if(action=="cancel"){confirm=setup=first=digits=feedback="";return;}
            if(action=="show"){revealing=!revealing;return;}
            if(pending!="" && !polling)return;
            if(action=="arm" && state!="public" || action=="rotate" && state!="owner")return;
            if(action=="control"){
                if(state!="sync" || vessel==null || vessel.id!=tracked || LockSystem.LockQuery.ControlLockExists(tracked))return;
                LmpClient.Base.System<LockSystem>.Singleton.AcquireControlLock(tracked,false,true);
                feedback="Request sent.";refresh=Time.realtimeSinceStartup+.5f;
                return;
            }
            if(action=="drive" && !Entering)return;
            if(action=="number" && state=="public"){
                setup="number";digits=chosenNumber;feedback=first="";keyboard=true;return;
            }
            if(action=="choose"){
                if(state!="owner" && state!="public")return;
                setup=state=="owner"?"rotate":"arm";keyboard=true;
                first=digits=feedback=issued=confirm="";
                return;
            }
            if(action=="rotate" || action=="remove")
            {
                if(confirm!=action){confirm=action;revealing=false;feedback="";return;}
            }
            if(Entering)
            {
                if(action=="del"){if(digits.Length>0)digits=digits.Substring(0,digits.Length-1);return;}
                if(action=="clear"){digits="";return;}
                if(action.Length==1 && action[0]>='0' && action[0]<='9'){if(digits.Length<(setup=="number"?3:VesselPin.Length))digits+=action;feedback="";return;}
                if(action=="drive")
                {
                    if(setup=="number")
                    {
                        if(digits!="" && !VesselPin.ValidNumber(digits))return;
                        chosenNumber=digits;setup=digits=feedback="";return;
                    }
                    if(!VesselPin.Valid(digits))return;
                    if(setup!="")
                    {
                        if(first==""){first=digits;digits="";return;}
                        if(first!=digits){first=digits="";feedback="PINs differ. Try again.";return;}
                        action=setup;
                    }
                }
            }
            if(polling)pending="";
            Request(action);
        }
    }
}
