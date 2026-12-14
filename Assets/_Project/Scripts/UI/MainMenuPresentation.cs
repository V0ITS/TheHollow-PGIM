using System;
using System.Collections.Generic;
using System.Linq;
using TheHollowBelow.Save;
using TheHollowBelow.Stage;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheHollowBelow.UI
{
    // Title screen: centred title over the 3D ruin backdrop, Continue / Load / New Game with three save slots,
    // settings (with 15 s display revert), controls, credits and quit.
    public sealed class MainMenuPresentation : MonoBehaviour
    {
        public const string ScenePath=SaveSystem.MenuScene;
        public const string GamePath=SaveSystem.GameScene;
        public InputActionAsset inputTemplate;
        public TextAsset credits;
        public Light echoLight;
        public enum Page { Home, Controls, Settings, Credits, Quit, LoadGame, NewGame }
        public enum HomeItem { Continue, LoadGame, NewGame, Settings, Controls, Credits, Quit }
        private static string QualityLabel(string q)=>q=="Low"?"Rendah":q=="Medium"?"Sedang":q=="High"?"Tinggi":q=="Very Low"?"Sangat Rendah":q=="Very High"?"Sangat Tinggi":q=="Ultra"?"Ultra":q;
        private static string MenuLabel(string id)=>id=="Settings"?"PENGATURAN":id=="Controls"?"KONTROL":id=="Credits"?"KREDIT":id=="Quit"?"KELUAR":id=="Home"?"BERANDA":id.ToUpperInvariant();
        public Page CurrentPage {get;private set;}
        public int Selection {get;private set;}
        public bool Loading {get;private set;}
        public bool DisplayPending {get;private set;}
        public bool OverwritePending {get;private set;}
        public bool DeletePending {get;private set;}
        int deleteSlot;
        public string Error {get;private set;}="";
        public string[] CreditPages {get;private set;}
        public int CreditPage {get;private set;}
        public HomeItem[] HomeItems {get;private set;}
        public int RecentSlot {get;private set;}=-1;
        InputActionAsset actions; InputActionMap ui; InputAction navigate,submit,cancel,point,click;
        Vector2 lastPointer; float repeatAt; bool held; float openedAt;
        readonly SaveData[] slots=new SaveData[SaveSystem.SlotCount];
        GUIStyle titleStyle,subtitleStyle,itemStyle,body,small,heading,footer,panelStyle; Texture2D panel,glow;
        Vector2Int[] resolutions;int resolution,quality;bool fullscreen;
        int oldWidth,oldHeight,oldQuality;FullScreenMode oldMode;float displayDeadline;
        AudioSource ambience,music,uiAudio;AudioClip moveClip,confirmClip,backClip;
        static readonly Color Parchment=new Color(.92f,.88f,.79f),Gold=new Color(.83f,.64f,.33f),Ember=new Color(1f,.55f,.2f);
        // Controls as a real table: proportional fonts cannot be aligned with spaces.
        public static readonly string[][] ControlRows={
            new[]{"WASD","Bergerak","Stik kiri","Bergerak"},
            new[]{"Mouse","Kamera","Stik kanan","Kamera"},
            new[]{"LMB","Serangan dasar","R2","Serangan dasar"},
            new[]{"RMB","Serangan khusus senjata","R1","Serangan khusus senjata"},
            new[]{"Spasi","Menghindar","Cross","Menghindar"},
            new[]{"F","Tangkis / tahan untuk bertahan","L1","Tangkis / tahan untuk bertahan"},
            new[]{"R","Echo Counter","L2","Echo Counter"},
            new[]{"G","Ember Flare (25 Echo)","D-pad atas","Ember Flare"},
            new[]{"MMB","Kunci target / gerakkan mouse","R3","Kunci target / gerakkan stik"},
            new[]{"E","Interaksi / istirahat di Ember Shrine","Square","Interaksi / istirahat"},
            new[]{"Q","Ramuan penyembuh","Triangle","Ramuan penyembuh"},
            new[]{"Tab","Inventaris","Touchpad","Inventaris"},
            new[]{"Esc","Menu jeda","Options","Menu jeda"}};
        public const string ControlNotes="Jurnal: buka Inventaris, pilih slot Jurnal, lalu Enter / Cross.\nMenyimpan: beristirahat di Ember Shrine di dekat tiap api checkpoint; shrine yang sudah tersambung bisa dipakai untuk perjalanan cepat.\nBerlian merah di atas musuh: serangan berbahaya — tidak bisa ditangkis atau ditahan, hindari.\nMenu: panah / D-pad / stik kiri; Enter / Cross untuk memilih; Esc / Circle untuk kembali.";
        // Draws header, rows and notes inside r; draw(rect,text,isKey) lets each screen keep its own text style.
        public static void DrawControls(Rect r,float line,System.Action<Rect,string,bool> draw)
        {
            float half=r.width*.5f,keyW=Mathf.Min(110,half*.28f);
            draw(new Rect(r.x,r.y,half,line),"KEYBOARD / MOUSE",true);draw(new Rect(r.x+half,r.y,half,line),"DUALSHOCK 4",true);
            float y=r.y+line*1.5f;
            foreach(var row in ControlRows)
            {
                draw(new Rect(r.x,y,keyW,line),row[0],true);draw(new Rect(r.x+keyW,y,half-keyW-12,line),row[1],false);
                draw(new Rect(r.x+half,y,keyW,line),row[2],true);draw(new Rect(r.x+half+keyW,y,half-keyW,line),row[3],false);
                y+=line;
            }
            draw(new Rect(r.x,y+line*.5f,r.width,Mathf.Max(line*4,r.yMax-y-line*.5f)),ControlNotes,false);
        }

        float W=>Screen.width/Scale; float H=>Screen.height/Scale; static float Scale=>Mathf.Max(.01f,Mathf.Min(Screen.width/1280f,Screen.height/720f));
        public bool HasSave=>slots.Any(s=>s!=null);
        public SaveData Slot(int i)=>slots[i];

        void Awake()
        {
            StageTravel.ResetForNewGame();Cursor.lockState=CursorLockMode.None;Cursor.visible=true;openedAt=Time.unscaledTime;
            actions=Instantiate(inputTemplate);ui=actions.FindActionMap("UI",true);
            navigate=ui.FindAction("Navigate",true);submit=ui.FindAction("Submit",true);cancel=ui.FindAction("Cancel",true);
            point=ui.FindAction("Point",true);click=ui.FindAction("Click",true);ui.Enable();
            CreditPages=credits.text.Replace("\r\n","\n").Split(new[]{"\n---PAGE---\n"},StringSplitOptions.None);
            resolutions=Screen.resolutions.Select(r=>new Vector2Int(r.width,r.height)).Where(r=>r.x>=800&&r.y>=600).Concat(new[]{new Vector2Int(Screen.width,Screen.height)}).Distinct().ToArray();
            if(resolutions.Length==0)resolutions=new[]{new Vector2Int(Mathf.Max(800,Screen.width),Mathf.Max(600,Screen.height))};
            resolution=Array.FindIndex(resolutions,r=>r.x==Screen.width&&r.y==Screen.height);if(resolution<0)resolution=0;
            quality=QualitySettings.GetQualityLevel();fullscreen=Screen.fullScreen;
            ambience=Source(Resources.Load<AudioClip>("HollowAudio/dungeon_ambient_1"),true);
            music=Source(Resources.Load<AudioClip>("HollowAudio/dungeonmystic"),true);
            uiAudio=Source(null,false);moveClip=Resources.Load<AudioClip>("HollowUI/ui_select_move");confirmClip=Resources.Load<AudioClip>("HollowUI/ui_confirm");backClip=Resources.Load<AudioClip>("HollowUI/ui_cancel");
            RefreshSlots();
        }
        AudioSource Source(AudioClip clip,bool loop)
        {var s=gameObject.AddComponent<AudioSource>();s.playOnAwake=false;s.loop=loop;s.spatialBlend=0;s.clip=clip;if(clip!=null&&loop)s.Play();return s;}
        void Play(AudioClip clip){if(clip!=null){uiAudio.volume=.2f*PresentationSettings.Sfx;uiAudio.PlayOneShot(clip);}}
        public void RefreshSlots()
        {
            for(int i=0;i<slots.Length;i++)slots[i]=SaveSystem.Read(i);
            RecentSlot=-1;for(int i=0;i<slots.Length;i++)if(slots[i]!=null&&(RecentSlot<0||slots[i].SavedAtLocal>slots[RecentSlot].SavedAtLocal))RecentSlot=i;
            var items=new List<HomeItem>();if(HasSave)items.Add(HomeItem.Continue);
            // Without a save the first focus lands on NEW GAME, never on the disabled LOAD GAME.
            items.AddRange(HasSave?new[]{HomeItem.LoadGame,HomeItem.NewGame}:new[]{HomeItem.NewGame,HomeItem.LoadGame});
            items.AddRange(new[]{HomeItem.Settings,HomeItem.Controls,HomeItem.Credits,HomeItem.Quit});
            HomeItems=items.ToArray();
        }
        void OnDestroy(){if(DisplayPending)RevertDisplay();if(actions!=null){ui.Disable();Destroy(actions);}if(glow!=null)Destroy(glow);}
        int Rows=>DisplayPending||OverwritePending||DeletePending?2:CurrentPage==Page.Home?HomeItems.Length:CurrentPage==Page.Settings?8:CurrentPage==Page.Credits?3:CurrentPage==Page.Quit?2:CurrentPage==Page.LoadGame||CurrentPage==Page.NewGame?SaveSystem.SlotCount+1:1;
        public void Open(Page page)
        {
            if(Loading)return;if(DisplayPending)RevertDisplay();OverwritePending=DeletePending=false;
            var from=CurrentPage;CurrentPage=page;held=true;Error="";RefreshSlots();
            Selection=0;
            if(page==Page.Home&&from!=Page.Home){int i=Array.IndexOf(HomeItems,from==Page.LoadGame?HomeItem.LoadGame:from==Page.NewGame?HomeItem.NewGame:from==Page.Settings?HomeItem.Settings:from==Page.Controls?HomeItem.Controls:from==Page.Credits?HomeItem.Credits:HomeItem.Quit);Selection=Mathf.Max(0,i);}
            if(page==Page.LoadGame)Selection=RecentSlot>=0?RecentSlot:0;
        }
        public void MoveSelection(int delta){Selection=(Selection+delta+Rows)%Rows;Play(moveClip);}
        public void Adjust(int direction)
        {
            if(CurrentPage!=Page.Settings||DisplayPending)return;
            if(Selection<3){float m=PresentationSettings.Master,u=PresentationSettings.Music,s=PresentationSettings.Sfx;if(Selection==0)m+=direction*.1f;else if(Selection==1)u+=direction*.1f;else s+=direction*.1f;PresentationSettings.SetAudio(m,u,s);}
            else if(Selection==3)resolution=(resolution+direction+resolutions.Length)%resolutions.Length;
            else if(Selection==4)fullscreen=!fullscreen;
            else if(Selection==5)quality=(quality+direction+QualitySettings.names.Length)%QualitySettings.names.Length;
            Play(moveClip);
        }
        public void ApplyDisplay()
        {
            oldWidth=Screen.width;oldHeight=Screen.height;oldMode=Screen.fullScreenMode;oldQuality=QualitySettings.GetQualityLevel();
            var r=resolutions[resolution];Screen.SetResolution(r.x,r.y,fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
            QualitySettings.SetQualityLevel(quality,true);DisplayPending=true;displayDeadline=Time.realtimeSinceStartup+15;Selection=0;
        }
        public void ConfirmDisplay(){if(!DisplayPending)return;DisplayPending=false;Selection=6;var r=resolutions[resolution];DisplayBootstrap.Remember(r.x,r.y,fullscreen);}
        public void RevertDisplay(){if(!DisplayPending)return;Screen.SetResolution(oldWidth,oldHeight,oldMode);QualitySettings.SetQualityLevel(oldQuality,true);DisplayPending=false;quality=oldQuality;fullscreen=oldMode!=FullScreenMode.Windowed;resolution=Array.FindIndex(resolutions,r=>r.x==oldWidth&&r.y==oldHeight);if(resolution<0)resolution=0;Selection=6;}
        // Kept for existing callers: begins a new journey in the first free (or first) slot.
        public bool StartGame(){int free=Array.FindIndex(slots,s=>s==null);return StartNewGame(free>=0?free:0);}
        public bool StartNewGame(int slot)
        {
            if(Loading)return false;
            if(!SaveSystem.BeginNewGame(slot,out string error)){Error=error;return false;}
            Loading=true;ui.Disable();return true;
        }
        public bool LoadSlot(int slot)
        {
            if(Loading)return false;
            if(slots[slot]==null){Error="Slot "+(slot+1)+" kosong.";return false;}
            if(!SaveSystem.BeginLoad(slot,out string error)){Error=error;return false;}
            Loading=true;ui.Disable();return true;
        }
        public void Activate()
        {
            if(Loading)return;
            Play(confirmClip);
            if(DisplayPending){if(Selection==0)ConfirmDisplay();else RevertDisplay();return;}
            if(OverwritePending){OverwritePending=false;if(Selection==0)StartNewGame(overwriteSlot);else Selection=overwriteSlot;return;}
            if(DeletePending){DeletePending=false;if(Selection==0)DeleteSlot(deleteSlot);else Selection=deleteSlot;return;}
            if(CurrentPage==Page.Home)
            {
                switch(HomeItems[Selection])
                {
                    case HomeItem.Continue:LoadSlot(RecentSlot);break;
                    case HomeItem.LoadGame:if(HasSave)Open(Page.LoadGame);else Error="Belum ada data simpan. Mulai Permainan Baru dan beristirahatlah di Ember Shrine.";break;
                    case HomeItem.NewGame:Open(Page.NewGame);{int free=Array.FindIndex(slots,s=>s==null);Selection=free>=0?free:0;}break;
                    case HomeItem.Settings:Open(Page.Settings);break;
                    case HomeItem.Controls:Open(Page.Controls);break;
                    case HomeItem.Credits:Open(Page.Credits);break;
                    default:Open(Page.Quit);break;
                }
            }
            else if(CurrentPage==Page.LoadGame){if(Selection==SaveSystem.SlotCount)Open(Page.Home);else LoadSlot(Selection);}
            else if(CurrentPage==Page.NewGame)
            {
                if(Selection==SaveSystem.SlotCount)Open(Page.Home);
                else if(slots[Selection]!=null){OverwritePending=true;overwriteSlot=Selection;Selection=1;}
                else StartNewGame(Selection);
            }
            else if(CurrentPage==Page.Settings){if(Selection<6)Adjust(1);else if(Selection==6)ApplyDisplay();else Open(Page.Home);}
            else if(CurrentPage==Page.Credits){if(Selection==2)Open(Page.Home);else CreditPage=(CreditPage+(Selection==0?-1:1)+CreditPages.Length)%CreditPages.Length;}
            else if(CurrentPage==Page.Quit){if(Selection==0)Quit();else Open(Page.Home);}
            else Open(Page.Home);
        }
        int overwriteSlot;
        // Deleting asks first; the slot list (and the home menu, which hides Continue without saves) refreshes after.
        public void RequestDelete(int slot)
        {
            if(Loading||DisplayPending||OverwritePending||DeletePending)return;
            if((CurrentPage!=Page.LoadGame&&CurrentPage!=Page.NewGame)||slot<0||slot>=SaveSystem.SlotCount||slots[slot]==null)return;
            DeletePending=true;deleteSlot=slot;Selection=1;Play(moveClip);
        }
        public bool DeleteSlot(int slot)
        {
            if(!SaveSystem.Delete(slot)){Error="Slot "+(slot+1)+" tidak dapat dihapus.";return false;}
            RefreshSlots();Error="";Notice="Slot "+(slot+1)+" dihapus.";noticeAt=Time.unscaledTime;
            if(CurrentPage==Page.LoadGame&&!HasSave)Open(Page.Home);else Selection=slot;
            return true;
        }
        string Notice="";float noticeAt=-99;
        Rect DeleteRect(int i){var r=RowRect(i);return new Rect(r.xMax-150,r.y+r.height/2-19,130,38);}
        public void Back()
        {
            Play(backClip);
            if(DisplayPending){RevertDisplay();return;}
            if(OverwritePending){OverwritePending=false;Selection=overwriteSlot;return;}
            if(DeletePending){DeletePending=false;Selection=deleteSlot;return;}
            Open(CurrentPage==Page.Home?Page.Quit:Page.Home);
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
            if(ambience!=null)ambience.volume=.1f*PresentationSettings.Sfx;
            if(music!=null)music.volume=(Loading?Mathf.MoveTowards(music.volume,0,Time.unscaledDeltaTime*.4f):.34f*PresentationSettings.Music);
            if(DisplayPending&&Time.realtimeSinceStartup>=displayDeadline)RevertDisplay();
            if(Loading)return;
            var pointer=point.ReadValue<Vector2>();
            pointer=new Vector2(pointer.x/Scale,(Screen.height-pointer.y)/Scale);
            bool moved=(pointer-lastPointer).sqrMagnitude>1;lastPointer=pointer;
            bool slotPage=(CurrentPage==Page.LoadGame||CurrentPage==Page.NewGame)&&!OverwritePending&&!DeletePending;
            if(slotPage&&click.WasPressedThisFrame())for(int i=0;i<SaveSystem.SlotCount;i++)if(slots[i]!=null&&DeleteRect(i).Contains(pointer)){RequestDelete(i);return;}
            if(slotPage&&Selection<SaveSystem.SlotCount&&((Keyboard.current!=null&&(Keyboard.current.deleteKey.wasPressedThisFrame||Keyboard.current.xKey.wasPressedThisFrame))||(Gamepad.current!=null&&Gamepad.current.buttonNorth.wasPressedThisFrame)))
            {RequestDelete(Selection);return;}
            for(int i=0;i<Rows;i++)if(RowRect(i).Contains(pointer))
            {
                if(moved&&Selection!=i){Selection=i;Play(moveClip);}
                if(click.WasPressedThisFrame()){Selection=i;if(CurrentPage!=Page.Settings||DisplayPending||i>=6)Activate();return;}
            }
            if(CurrentPage==Page.Settings&&!DisplayPending&&click.WasPressedThisFrame())
            {if(MinusRect.Contains(pointer))Adjust(-1);else if(PlusRect.Contains(pointer))Adjust(1);return;}
            var n=navigate.ReadValue<Vector2>();bool active=n.sqrMagnitude>.4f;
            if(active&&(!held||Time.unscaledTime>repeatAt))
            {
                bool vertical=Mathf.Abs(n.y)>=Mathf.Abs(n.x);
                if(vertical&&!(DisplayPending||OverwritePending||DeletePending||CurrentPage==Page.Quit))MoveSelection(n.y<0?1:-1);
                else if(!vertical&&(DisplayPending||OverwritePending||DeletePending||CurrentPage==Page.Quit||CurrentPage==Page.Credits))MoveSelection(n.x>0?1:-1);
                else if(!vertical)Adjust(n.x>0?1:-1);
                repeatAt=Time.unscaledTime+(held?.15f:.4f);
            }
            held=active;
            if(cancel.WasPressedThisFrame()){Back();return;}
            if(submit.WasPressedThisFrame())Activate();
        }

        // ---- Layout -----------------------------------------------------------------------------
        Rect PanelRect=>new Rect((W-1060)/2,70,1060,590);
        Rect MinusRect=>new Rect(PanelRect.xMax-250,PanelRect.y+380,100,46);
        Rect PlusRect=>new Rect(PanelRect.xMax-130,PanelRect.y+380,100,46);
        Rect RowRect(int i)
        {
            var p=PanelRect;
            if(DisplayPending||OverwritePending||DeletePending)return new Rect(W/2-330+i*340,OverwritePending||DeletePending?430:400,320,50);
            if(CurrentPage==Page.Home)return new Rect(W/2-170,H*.555f+i*37,340,33);
            if(CurrentPage==Page.LoadGame||CurrentPage==Page.NewGame)return i<SaveSystem.SlotCount?new Rect(p.x+60,p.y+100+i*128,p.width-120,112):new Rect(p.x+60,p.yMax-62,240,44);
            if(CurrentPage==Page.Settings)return new Rect(p.x+50,p.y+92+i*56,p.width-380,44);
            if(CurrentPage==Page.Credits)return new Rect(p.x+50+i*330,p.yMax-66,310,46);
            if(CurrentPage==Page.Quit)return new Rect(W/2-330+i*340,400,320,50);
            return new Rect(p.x+50,p.yMax-66,280,46);
        }

        // ---- Drawing ----------------------------------------------------------------------------
        void Styles()
        {
            if(body!=null)return;
            body=new GUIStyle(GUI.skin.label){font=HollowUIKit.Text,fontSize=22,wordWrap=true,richText=false};body.normal.textColor=Parchment;
            small=new GUIStyle(body){fontSize=17};small.normal.textColor=new Color(.75f,.73f,.68f);
            heading=new GUIStyle(body){font=HollowUIKit.DisplayBold,fontSize=28};heading.normal.textColor=Gold;
            titleStyle=new GUIStyle(body){font=HollowUIKit.Display,fontSize=80,alignment=TextAnchor.MiddleCenter,wordWrap=false};titleStyle.normal.textColor=new Color(.86f,.86f,.84f);
            subtitleStyle=new GUIStyle(titleStyle){font=HollowUIKit.Italic,fontSize=30};subtitleStyle.normal.textColor=Gold;
            itemStyle=new GUIStyle(body){font=HollowUIKit.Display,fontSize=21,alignment=TextAnchor.MiddleCenter,wordWrap=false};
            footer=new GUIStyle(small){fontSize=15,alignment=TextAnchor.MiddleCenter};
            panel=Resources.Load<Texture2D>("HollowUI/panel_ornate");panelStyle=new GUIStyle{normal={background=panel},border=new RectOffset(26,26,26,26)};
            const int size=64;glow=new Texture2D(size,size,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.DontSave};
            for(int y=0;y<size;y++)for(int x=0;x<size;x++){float d=Vector2.Distance(new Vector2(x+.5f,y+.5f),Vector2.one*size/2)/(size/2f);float a=Mathf.Clamp01(1-d);glow.SetPixel(x,y,new Color(1,1,1,a*a*(3-2*a)));}
            glow.Apply();
        }
        static void Fill(Rect r,Color c){var o=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=o;}
        void Dot(Vector2 c,float size,Color tint){var o=GUI.color;GUI.color=tint;GUI.DrawTexture(new Rect(c.x-size/2,c.y-size/2,size,size),glow);GUI.color=o;}
        static void Shadowed(Rect r,string text,GUIStyle style,Color color,float offset=2)
        {var old=style.normal.textColor;style.normal.textColor=new Color(0,0,0,.85f*color.a);GUI.Label(new Rect(r.x+offset,r.y+offset,r.width,r.height),text,style);style.normal.textColor=color;GUI.Label(r,text,style);style.normal.textColor=old;}
        // Sekiro-style ember brush stroke behind the focused item.
        void Brush(Rect r,float alpha)
        {
            int strips=40;for(int i=0;i<strips;i++){float t=(i+.5f)/strips*2-1;float a=alpha*.6f*(1-t*t)*(1-Mathf.Abs(t)*.35f);float wobble=Mathf.Sin(i*1.7f)*1.5f;
                Fill(new Rect(r.x-30+(r.width+60)*i/strips,r.y+3+wobble,(r.width+60)/strips+1,r.height-6-wobble),new Color(.78f,.33f,.08f,a));}
            Fill(new Rect(r.x+10,r.yMax-3,r.width-20,1.5f),new Color(1,.7f,.35f,alpha*.6f));
        }

        void OnGUI()
        {
            Styles();var matrix=GUI.matrix;GUI.matrix=Matrix4x4.Scale(Vector3.one*Scale);float w=W,h=H;
            // Vignette over the 3D ruin backdrop.
            for(int i=0;i<16;i++){float a=.5f*(1-i/16f);Fill(new Rect(0,i*14,w,14),new Color(0,0,0,a));Fill(new Rect(0,h-(i+1)*14,w,14),new Color(0,0,0,a));Fill(new Rect(i*16,0,16,h),new Color(0,0,0,a*.7f));Fill(new Rect(w-(i+1)*16,0,16,h),new Color(0,0,0,a*.7f));}
            Fill(new Rect(0,0,w,h),new Color(0,0,0,CurrentPage==Page.Home?.25f:.55f));
            if(CurrentPage==Page.Home&&!DisplayPending)DrawHome(w,h);else DrawPage(w,h);
            // Save-data indicator (top right) and version (bottom right).
            float since=Time.unscaledTime-openedAt;var right=new GUIStyle(small){alignment=TextAnchor.MiddleRight,fontSize=14};
            if(since<1.6f){Shadowed(new Rect(w-330,18,280,24),"Memeriksa data simpan",right,new Color(.9f,.88f,.82f));Dot(new Vector2(w-34,30),12+Mathf.Sin(Time.unscaledTime*8)*4,new Color(.45f,.85f,1f,.9f));}
            else{int count=slots.Count(s=>s!=null);Shadowed(new Rect(w-330,18,300,24),count>0?count+" slot simpan ditemukan":"Belum ada data simpan",right,new Color(.75f,.73f,.68f,Mathf.Clamp01(3.5f-since)));}
            Shadowed(new Rect(w-260,h-34,230,22),"Ver. "+Application.version,right,new Color(.6f,.6f,.58f));
            Shadowed(new Rect(0,h-34,w,22),Loading?"Membuka jalan…":Error!=""?Error:"The Hollow Below  ·  Proyek game orisinal  ·  Kredit aset ada di KREDIT",footer,Error!=""?new Color(1,.6f,.45f):new Color(.62f,.6f,.56f));
            GUI.matrix=matrix;
        }

        void DrawHome(float w,float h)
        {
            // Echo rings watermark behind the title.
            var c=new Vector2(w/2,h*.3f);
            for(int ring=0;ring<4;ring++){float r=120+ring*62+Mathf.Sin(Time.unscaledTime*.4f+ring)*4;int dots=36+ring*14;
                for(int i=0;i<dots;i++){float a=(i/(float)dots)*Mathf.PI*2+Time.unscaledTime*.05f*(ring%2==0?1:-1);Dot(c+new Vector2(Mathf.Cos(a),Mathf.Sin(a)*.62f)*r,5,new Color(.55f,.75f,.9f,.11f-ring*.018f));}}
            Dot(c,520,new Color(.25f,.45f,.65f,.08f));
            Shadowed(new Rect(0,h*.3f-70,w,110),"THE HOLLOW BELOW",titleStyle,new Color(.88f,.87f,.84f),4);
            Fill(new Rect(w/2-300,h*.3f+44,600,1.5f),new Color(Gold.r,Gold.g,Gold.b,.55f));
            Shadowed(new Rect(0,h*.3f+50,w,50),"SETIAP INGATAN PUNYA MAKNA",subtitleStyle,Gold,3);if(CurrentPage==Page.Home)Shadowed(new Rect(0,h*.3f+98,w,24),"Pulihkan ingatan yang hilang dan temukan enam nilai karakter: keberanian, kesabaran, empati, tanggung jawab, menghargai sesama, dan memahami konsekuensi.",footer,new Color(.86f,.8f,.66f));
            for(int i=0;i<HomeItems.Length;i++)
            {
                var r=RowRect(i);bool selected=i==Selection&&!Loading;bool disabled=HomeItems[i]==HomeItem.LoadGame&&!HasSave;
                if(selected)Brush(r,1);
                string label=HomeItems[i]==HomeItem.Continue?"LANJUTKAN":HomeItems[i]==HomeItem.LoadGame?"MUAT PERMAINAN":HomeItems[i]==HomeItem.NewGame?"PERMAINAN BARU":MenuLabel(HomeItems[i].ToString());
                if(HomeItems[i]==HomeItem.Quit)label="KELUAR";
                Shadowed(r,label,itemStyle,disabled?new Color(.5f,.48f,.45f):selected?new Color(1,.95f,.85f):new Color(.8f,.78f,.72f));
            }
            if(HasSave&&Selection<HomeItems.Length&&HomeItems[Selection]==HomeItem.Continue&&!Loading)
            {
                var recent=RecentSlot>=0?slots[RecentSlot]:null;
                if(recent!=null)Shadowed(new Rect(0,RowRect(HomeItems.Length-1).yMax+8,w,22),"Slot "+(recent.slot+1)+"  ·  "+recent.locationTitle+" — "+recent.checkpointLabel+"  ·  Level "+recent.level+"  ·  "+SaveData.FormatPlaytime(recent.playtime),footer,new Color(.85f,.7f,.5f));
            }
        }

        void Row(int i,string label,TextAnchor anchor=TextAnchor.MiddleLeft)
        {
            var r=RowRect(i);bool selected=Selection==i;
            Fill(r,selected?new Color(.5f,.2f,.06f,.62f):new Color(.05f,.045f,.04f,.75f));
            Fill(new Rect(r.x,r.y,3,r.height),selected?Ember:new Color(.7f,.58f,.45f,.45f));
            if(selected){Fill(new Rect(r.x,r.y,r.width,1.5f),Ember);Fill(new Rect(r.x,r.yMax-1.5f,r.width,1.5f),Ember);}
            var style=new GUIStyle(body){alignment=anchor,padding=new RectOffset(20,16,0,0),wordWrap=false};
            Shadowed(r,label,style,selected?Color.white:Parchment);
        }

        void DrawPage(float w,float h)
        {
            var p=PanelRect;GUI.Box(p,GUIContent.none,panelStyle);
            string title=DisplayPending?"TAMPILAN":CurrentPage==Page.LoadGame?"MUAT PERMAINAN":CurrentPage==Page.NewGame?"PERMAINAN BARU":CurrentPage==Page.Quit?"KELUAR":MenuLabel(CurrentPage.ToString());
            Shadowed(new Rect(p.x+50,p.y+28,p.width-100,44),title,heading,Gold);
            Fill(new Rect(p.x+50,p.y+74,p.width-100,1.5f),new Color(Ember.r,Ember.g,Ember.b,.6f));
            if(DisplayPending)
            {
                Shadowed(new Rect(p.x+50,p.y+150,p.width-100,90),"Pertahankan pengaturan tampilan ini?\nKembali ke semula dalam "+Mathf.CeilToInt(displayDeadline-Time.realtimeSinceStartup)+" detik.",new GUIStyle(body){alignment=TextAnchor.UpperCenter},Parchment);
                Row(0,"PERTAHANKAN",TextAnchor.MiddleCenter);Row(1,"KEMBALIKAN",TextAnchor.MiddleCenter);return;
            }
            if(CurrentPage==Page.LoadGame||CurrentPage==Page.NewGame)
            {
                for(int i=0;i<SaveSystem.SlotCount;i++)DrawSlot(i,RowRect(i));
                Row(SaveSystem.SlotCount,"KEMBALI");
                string hint=(CurrentPage==Page.NewGame?"Pilih slot untuk perjalanan baru. Slot terisi meminta konfirmasi sebelum ditimpa.":"Pilih perjalanan yang ingin dilanjutkan.")+"\nHapus slot: Delete / X  ·  Triangle  ·  atau klik HAPUS";
                Shadowed(new Rect(p.x+330,p.yMax-62,p.width-380,48),Time.unscaledTime-noticeAt<3?Notice:hint,small,Time.unscaledTime-noticeAt<3?new Color(1,.75f,.45f):small.normal.textColor);
                if(DeletePending)
                {
                    Fill(new Rect(0,0,w,h),new Color(0,0,0,.6f));var box=new Rect(w/2-360,250,720,250);GUI.Box(box,GUIContent.none,panelStyle);
                    var d=slots[deleteSlot];
                    Shadowed(new Rect(box.x+40,box.y+34,box.width-80,120),"Hapus slot "+(deleteSlot+1)+"?\n"+(d!=null?d.locationTitle+" — "+d.checkpointLabel+"  ·  Level "+d.level+"  ·  "+SaveData.FormatPlaytime(d.playtime):"")+"\nData ini tidak dapat dikembalikan.",new GUIStyle(body){alignment=TextAnchor.UpperCenter},Parchment);
                    Row(0,"HAPUS",TextAnchor.MiddleCenter);Row(1,"BATAL",TextAnchor.MiddleCenter);
                }
                if(OverwritePending)
                {
                    Fill(new Rect(0,0,w,h),new Color(0,0,0,.6f));var box=new Rect(w/2-360,250,720,250);GUI.Box(box,GUIContent.none,panelStyle);
                    var s=slots[overwriteSlot];
                    Shadowed(new Rect(box.x+40,box.y+34,box.width-80,120),"Timpa slot "+(overwriteSlot+1)+"?\n"+(s!=null?s.locationTitle+" — "+s.checkpointLabel+"  ·  Level "+s.level+"  ·  "+SaveData.FormatPlaytime(s.playtime):"")+"\nPerjalanan ini akan hilang selamanya.",new GUIStyle(body){alignment=TextAnchor.UpperCenter},Parchment);
                    Row(0,"TIMPA",TextAnchor.MiddleCenter);Row(1,"BATAL",TextAnchor.MiddleCenter);
                }
                return;
            }
            if(CurrentPage==Page.Controls){var cs=new GUIStyle(small){fontSize=16,wordWrap=false};var ck=new GUIStyle(cs){fontStyle=FontStyle.Bold};var cn=new GUIStyle(cs){wordWrap=true};DrawControls(new Rect(p.x+50,p.y+92,p.width-100,440),21,(rc,tx,key)=>Shadowed(rc,tx,tx==ControlNotes?cn:key?ck:cs,key?Gold:Parchment));Row(0,"KEMBALI");return;}
            if(CurrentPage==Page.Settings)
            {
                var r=resolutions[resolution];string[] labels={"Volume utama: "+Mathf.RoundToInt(PresentationSettings.Master*100)+"%","Volume musik: "+Mathf.RoundToInt(PresentationSettings.Music*100)+"%","Volume efek / suasana: "+Mathf.RoundToInt(PresentationSettings.Sfx*100)+"%","Resolusi: "+r.x+" x "+r.y,"Mode layar: "+(fullscreen?"Layar penuh":"Jendela"),"Kualitas: "+QualityLabel(QualitySettings.names[quality]),"TERAPKAN TAMPILAN (konfirmasi 15 dtk)","KEMBALI"};
                for(int i=0;i<8;i++)Row(i,labels[i]);
                Shadowed(new Rect(p.xMax-300,p.y+100,250,260),"Kiri / Kanan mengubah baris yang dipilih.\n\nMouse: pilih baris, lalu gunakan − / +.\n\nPengaturan audio disimpan otomatis. Perubahan tampilan perlu dikonfirmasi.",small,small.normal.textColor);
                var button=new GUIStyle(body){alignment=TextAnchor.MiddleCenter,fontSize=26};
                foreach(var (rect,label) in new[]{(MinusRect,"−"),(PlusRect,"+")}){Fill(rect,new Color(.05f,.045f,.04f,.8f));Fill(new Rect(rect.x,rect.yMax-2,rect.width,2),Ember);Shadowed(rect,label,button,Parchment);}
                return;
            }
            if(CurrentPage==Page.Credits){Shadowed(new Rect(p.x+50,p.y+92,p.width-100,420),CreditPages[CreditPage],small,Parchment);Row(0,"SEBELUMNYA",TextAnchor.MiddleCenter);Row(1,"BERIKUTNYA "+(CreditPage+1)+" / "+CreditPages.Length,TextAnchor.MiddleCenter);Row(2,"KEMBALI",TextAnchor.MiddleCenter);return;}
            Shadowed(new Rect(p.x+50,p.y+180,p.width-100,80),"Tinggalkan Hollow?\nProgres sejak terakhir menyimpan di Ember Shrine tidak akan disimpan.",new GUIStyle(body){alignment=TextAnchor.UpperCenter},Parchment);
            Row(0,"KELUAR",TextAnchor.MiddleCenter);Row(1,"KEMBALI",TextAnchor.MiddleCenter);
        }

        void DrawSlot(int i,Rect r)
        {
            bool selected=Selection==i&&!OverwritePending&&!DeletePending;var s=slots[i];
            Fill(r,selected?new Color(.45f,.18f,.05f,.6f):new Color(.05f,.045f,.04f,.78f));
            Fill(new Rect(r.x,r.y,4,r.height),selected?Ember:new Color(.7f,.58f,.45f,.45f));
            if(selected){Fill(new Rect(r.x,r.y,r.width,1.5f),Ember);Fill(new Rect(r.x,r.yMax-1.5f,r.width,1.5f),Ember);}
            Dot(new Vector2(r.x+52,r.center.y),selected?64:46,s!=null?new Color(1,.55f,.2f,selected?.8f:.45f):new Color(.5f,.5f,.5f,.25f));
            Shadowed(new Rect(r.x+40,r.y,26,r.height),(i+1).ToString(),new GUIStyle(heading){alignment=TextAnchor.MiddleCenter,fontSize=26},Parchment);
            var title=new GUIStyle(body){font=HollowUIKit.TextBold,fontSize=24,wordWrap=false};
            if(s==null){Shadowed(new Rect(r.x+110,r.y+38,r.width-140,34),"— Slot kosong —",title,new Color(.6f,.58f,.54f));return;}
            Shadowed(new Rect(r.x+110,r.y+14,r.width-140,30),s.locationTitle+"  —  "+s.checkpointLabel,title,selected?Color.white:Parchment);
            Shadowed(new Rect(r.x+110,r.y+48,r.width-140,24),"Ethan  ·  Level "+s.level+"  ·  "+s.memories.Count+" memori  ·  Waktu main "+SaveData.FormatPlaytime(s.playtime),small,new Color(.85f,.8f,.7f));
            Shadowed(new Rect(r.x+110,r.y+74,r.width-300,24),(s.autosave?"Simpan otomatis ":"Disimpan ")+s.SavedAtLocal.ToString("dddd, dd MMMM yyyy  HH:mm",TheHollowBelow.UI.Lokal.Id),small,small.normal.textColor);
            if(!OverwritePending&&!DeletePending)
            {
                var d=DeleteRect(i);bool hover=d.Contains(lastPointer);
                Fill(d,hover?new Color(.55f,.12f,.08f,.85f):new Color(.12f,.05f,.04f,.75f));Fill(new Rect(d.x,d.yMax-2,d.width,2),new Color(.85f,.3f,.2f,hover?1:.6f));
                Shadowed(d,"HAPUS",new GUIStyle(small){alignment=TextAnchor.MiddleCenter,fontSize=16},hover?Color.white:new Color(.9f,.7f,.62f));
            }
        }
    }
}
