using System;
using System.Linq;
using TheHollowBelow.Stage;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.UI
{
    public sealed class MainMenuPresentation : MonoBehaviour
    {
        public const string ScenePath="Assets/_Project/UI/MainMenu.unity";
        public const string GamePath="Assets/_Project/World14E/FiveRegions.unity";
        public InputActionAsset inputTemplate;
        public TextAsset credits;
        public Light echoLight;
        public enum Page { Home, Controls, Settings, Credits, Quit }
        public Page CurrentPage {get;private set;}
        public int Selection {get;private set;}
        public bool Loading {get;private set;}
        public bool DisplayPending {get;private set;}
        public string Error {get;private set;}="";
        public string[] CreditPages {get;private set;}
        public int CreditPage {get;private set;}
        InputActionAsset actions; InputActionMap ui; InputAction navigate,submit,cancel,point,click;
        Vector2 lastPointer; float repeatAt; bool held;
        static readonly string[] HomeLabels={"START GAME","CONTROLS","SETTINGS","CREDITS","QUIT GAME"};
        GUIStyle title,body,small,button; Texture2D panel;
        Vector2Int[] resolutions;int resolution,quality;bool fullscreen;
        int oldWidth,oldHeight,oldQuality;FullScreenMode oldMode;float displayDeadline;
        AudioSource ambience;
        public const string ControlsText="KEYBOARD / MOUSE                         DUALSHOCK 4\n\nWASD — Move                                  Left stick — Move\nLMB — Basic attack                           R2 — Basic attack\nRMB — Weapon special attack                  R1 — Weapon special attack\nSpace — Dodge                                Cross — Dodge\nF — Deflect / hold Guard                     L1 — Deflect / hold Guard\nR — Echo Counter                             L2 — Echo Counter\nE — Interact                                 Square — Interact\nQ — Healing potion                           Triangle — Healing potion\nTab — Inventory                              Touchpad — Inventory\nEsc — Pause                                  Options — Pause\n\nJournal: open Inventory, select the Journal slot, then Enter / Cross.\nMenu: arrows / D-pad / left stick; Enter / Cross confirms; Esc / Circle returns.\nMouse buttons select directly. Settings: Left/Right adjusts the focused row.";
        void Awake()
        {
            StageTravel.ResetForNewGame();Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
            actions=Instantiate(inputTemplate);ui=actions.FindActionMap("UI",true);
            navigate=ui.FindAction("Navigate",true);submit=ui.FindAction("Submit",true);cancel=ui.FindAction("Cancel",true);
            point=ui.FindAction("Point",true);click=ui.FindAction("Click",true);ui.Enable();
            CreditPages=credits.text.Replace("\r\n","\n").Split(new[]{"\n---PAGE---\n"},StringSplitOptions.None);
            resolutions=Screen.resolutions.Select(r=>new Vector2Int(r.width,r.height)).Where(r=>r.x>=800&&r.y>=600).Concat(new[]{new Vector2Int(Screen.width,Screen.height)}).Distinct().ToArray();
            if(resolutions.Length==0)resolutions=new[]{new Vector2Int(Mathf.Max(800,Screen.width),Mathf.Max(600,Screen.height))};
            resolution=Array.FindIndex(resolutions,r=>r.x==Screen.width&&r.y==Screen.height);if(resolution<0)resolution=0;
            quality=QualitySettings.GetQualityLevel();fullscreen=Screen.fullScreen;
            ambience=gameObject.AddComponent<AudioSource>();ambience.playOnAwake=false;ambience.loop=true;
            ambience.clip=Resources.Load<AudioClip>("HollowAudio/dungeon_ambient_1");ambience.volume=.12f*PresentationSettings.Sfx;
            if(ambience.clip!=null)ambience.Play();
        }
        void OnDestroy(){if(DisplayPending)RevertDisplay();if(actions!=null){ui.Disable();Destroy(actions);}}
        int Rows=>DisplayPending?2:CurrentPage==Page.Home?5:CurrentPage==Page.Settings?8:CurrentPage==Page.Credits?3:CurrentPage==Page.Quit?2:1;
        public void Open(Page page){if(Loading)return;if(DisplayPending)RevertDisplay();CurrentPage=page;Selection=0;held=false;Error="";}
        public void MoveSelection(int delta){Selection=(Selection+delta+Rows)%Rows;}
        public void Adjust(int direction)
        {
            if(CurrentPage!=Page.Settings||DisplayPending)return;
            if(Selection<3){float m=PresentationSettings.Master,u=PresentationSettings.Music,s=PresentationSettings.Sfx;if(Selection==0)m+=direction*.1f;else if(Selection==1)u+=direction*.1f;else s+=direction*.1f;PresentationSettings.SetAudio(m,u,s);}
            else if(Selection==3)resolution=(resolution+direction+resolutions.Length)%resolutions.Length;
            else if(Selection==4)fullscreen=!fullscreen;
            else if(Selection==5)quality=(quality+direction+QualitySettings.names.Length)%QualitySettings.names.Length;
        }
        public void ApplyDisplay()
        {
            oldWidth=Screen.width;oldHeight=Screen.height;oldMode=Screen.fullScreenMode;oldQuality=QualitySettings.GetQualityLevel();
            var r=resolutions[resolution];Screen.SetResolution(r.x,r.y,fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
            QualitySettings.SetQualityLevel(quality,true);DisplayPending=true;displayDeadline=Time.realtimeSinceStartup+15;Selection=0;
        }
        public void ConfirmDisplay(){if(!DisplayPending)return;DisplayPending=false;Selection=6;}
        public void RevertDisplay(){if(!DisplayPending)return;Screen.SetResolution(oldWidth,oldHeight,oldMode);QualitySettings.SetQualityLevel(oldQuality,true);DisplayPending=false;quality=oldQuality;fullscreen=oldMode!=FullScreenMode.Windowed;resolution=Array.FindIndex(resolutions,r=>r.x==oldWidth&&r.y==oldHeight);if(resolution<0)resolution=0;Selection=6;}
        public bool StartGame()
        {
            if(Loading)return false;
            try
            {
                StageTravel.ResetForNewGame();
#if UNITY_EDITOR
                var op=UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(GamePath,new LoadSceneParameters(LoadSceneMode.Single));
#else
                if(!Application.CanStreamedLevelBeLoaded(GamePath))throw new InvalidOperationException("Game scene is missing from this build.");
                var op=SceneManager.LoadSceneAsync(GamePath,LoadSceneMode.Single);
#endif
                if(op==null)throw new InvalidOperationException("Unable to begin the journey.");
                Loading=true;ui.Disable();StageTransitionPresentation.Begin(op,"Forsaken Gate");return true;
            }
            catch(Exception e){Error=e.Message;Loading=false;ui.Enable();return false;}
        }
        public void Activate()
        {
            if(Loading)return;
            if(DisplayPending){if(Selection==0)ConfirmDisplay();else RevertDisplay();return;}
            if(CurrentPage==Page.Home){if(Selection==0)StartGame();else Open((Page)Selection);}
            else if(CurrentPage==Page.Settings){if(Selection<6)Adjust(1);else if(Selection==6)ApplyDisplay();else Open(Page.Home);}
            else if(CurrentPage==Page.Credits){if(Selection==2)Open(Page.Home);else CreditPage=(CreditPage+(Selection==0?-1:1)+CreditPages.Length)%CreditPages.Length;}
            else if(CurrentPage==Page.Quit){if(Selection==0)Quit();else Open(Page.Home);}
            else Open(Page.Home);
        }
        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit(0);
#endif
        }
        void Update()
        {
            if(echoLight!=null)echoLight.intensity=1.4f+Mathf.Sin(Time.unscaledTime*.55f)*.12f;
            if(ambience!=null)ambience.volume=.12f*PresentationSettings.Sfx;
            if(DisplayPending&&Time.realtimeSinceStartup>=displayDeadline)RevertDisplay();
            if(Loading)return;
            var pointer=point.ReadValue<Vector2>();float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            pointer=new Vector2(pointer.x/scale,(Screen.height-pointer.y)/scale);
            bool moved=(pointer-lastPointer).sqrMagnitude>1;lastPointer=pointer;
            for(int i=0;i<Rows;i++)if(RowRect(i).Contains(pointer))
            {
                if(moved)Selection=i;
                if(click.WasPressedThisFrame()){Selection=i;if(CurrentPage!=Page.Settings||DisplayPending||i>=6)Activate();return;}
            }
            if(CurrentPage==Page.Settings&&!DisplayPending&&click.WasPressedThisFrame())
            {if(new Rect(920,460,100,48).Contains(pointer))Adjust(-1);else if(new Rect(1040,460,100,48).Contains(pointer))Adjust(1);return;}
            var n=navigate.ReadValue<Vector2>();bool active=n.sqrMagnitude>.4f;
            if(active&&(!held||Time.unscaledTime>repeatAt)){if(Mathf.Abs(n.y)>=Mathf.Abs(n.x))MoveSelection(n.y<0?1:-1);else Adjust(n.x>0?1:-1);repeatAt=Time.unscaledTime+(held?.16f:.4f);}held=active;
            if(cancel.WasPressedThisFrame()){if(DisplayPending)RevertDisplay();else Open(CurrentPage==Page.Home?Page.Quit:Page.Home);return;}
            if(submit.WasPressedThisFrame())Activate();
        }
        void Styles()
        {
            if(body!=null)return;
            body=new GUIStyle(GUI.skin.label){fontSize=19,wordWrap=true,richText=false};body.normal.textColor=new Color(.91f,.88f,.8f);
            small=new GUIStyle(body){fontSize=16};title=new GUIStyle(body){fontSize=36,fontStyle=FontStyle.Bold};
            button=new GUIStyle(body){alignment=TextAnchor.MiddleCenter,fontSize=21,border=new RectOffset(18,18,18,18)};
            button.normal.background=Resources.Load<Texture2D>("HollowUI/btn_standard_normal");button.hover.background=Resources.Load<Texture2D>("HollowUI/btn_standard_hover");button.active.background=Resources.Load<Texture2D>("HollowUI/btn_standard_pressed");
            panel=Resources.Load<Texture2D>("HollowUI/panel_plain");
        }
        void Row(int i,Rect rect,string label)
        {
            var old=GUI.color;GUI.color=Selection==i?new Color(.55f,.87f,1):Color.white;
            GUI.Box(rect,(Selection==i?">  ":"")+label,button);GUI.color=old;
        }
        Rect RowRect(int i)
        {
            if(DisplayPending)return new Rect(i==0?90:560,290,440,55);
            if(CurrentPage==Page.Home)return new Rect(85,245+i*65,490,49);
            if(CurrentPage==Page.Settings)return new Rect(90,137+i*60,780,46);
            if(CurrentPage==Page.Credits)return new Rect(90+i*350,600,330,48);
            if(CurrentPage==Page.Quit)return new Rect(i==0?90:560,300,440,55);
            return new Rect(90,600,460,48);
        }
        void OnGUI()
        {
            Styles();float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);var matrix=GUI.matrix;GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);
            GUI.DrawTexture(new Rect(40,28,CurrentPage==Page.Home?590:1200,652),panel,ScaleMode.StretchToFill);
            if(CurrentPage==Page.Home)
            {
                GUI.Label(new Rect(78,66,540,60),"THE HOLLOW BELOW",title);
                GUI.Label(new Rect(80,137,510,65),"Every memory has meaning.\nEvery choice has consequences.",body);
                for(int i=0;i<5;i++)Row(i,RowRect(i),HomeLabels[i]);
            }
            else
            {
                GUI.Label(new Rect(80,58,1100,60),CurrentPage.ToString().ToUpperInvariant(),title);
                if(DisplayPending){GUI.Label(new Rect(90,170,1050,70),"Keep these display settings? Reverting in "+Mathf.CeilToInt(displayDeadline-Time.realtimeSinceStartup)+" seconds.",body);Row(0,new Rect(90,290,440,55),"KEEP");Row(1,new Rect(560,290,440,55),"REVERT");}
                else if(CurrentPage==Page.Controls){GUI.Label(new Rect(90,138,1080,450),ControlsText,body);Row(0,new Rect(90,600,460,48),"BACK");}
                else if(CurrentPage==Page.Settings)
                {
                    var r=resolutions[resolution];string[] labels={"Master volume: "+Mathf.RoundToInt(PresentationSettings.Master*100)+"%","Music volume: "+Mathf.RoundToInt(PresentationSettings.Music*100)+"%","SFX / ambience volume: "+Mathf.RoundToInt(PresentationSettings.Sfx*100)+"%","Resolution: "+r.x+" x "+r.y,"Display: "+(fullscreen?"Fullscreen":"Windowed"),"Quality: "+QualitySettings.names[quality],"APPLY DISPLAY (15s confirmation)","BACK"};
                    for(int i=0;i<8;i++)Row(i,new Rect(90,137+i*60,780,46),labels[i]);
                    GUI.Label(new Rect(900,155,290,270),"Left / Right adjusts.\n\nMouse: select a row, then use the buttons below.\n\nPreferences last for this session only. No gameplay save data.",small);
                    GUI.Box(new Rect(920,460,100,48),"−",button);GUI.Box(new Rect(1040,460,100,48),"+",button);
                }
                else if(CurrentPage==Page.Credits){GUI.Label(new Rect(90,135,1080,440),CreditPages[CreditPage],small);Row(0,new Rect(90,600,330,48),"PREVIOUS");Row(1,new Rect(440,600,330,48),"NEXT "+(CreditPage+1)+" / "+CreditPages.Length);Row(2,new Rect(790,600,330,48),"BACK");}
                else {GUI.Label(new Rect(90,180,1000,70),"Leave the Hollow?",body);Row(0,new Rect(90,300,440,55),"QUIT GAME");Row(1,new Rect(560,300,440,55),"BACK");}
            }
            GUI.Label(new Rect(80,660,1100,38),Loading?"Opening the path to Forsaken Gate…":Error!=""?Error:"Arrows / D-pad: navigate    Enter / Cross: confirm    Esc / Circle: back",small);
            GUI.matrix=matrix;
        }
    }
}
