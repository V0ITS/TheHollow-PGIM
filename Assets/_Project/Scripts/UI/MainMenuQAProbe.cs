#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace TheHollowBelow.UI
{
    // Explicit opt-in QA driver. Exercises real input actions; never grants progression or immunity.
    public sealed class MainMenuQAProbe : MonoBehaviour
    {
        string output;bool quitOnly,failed;float deadline;Keyboard keyboard;Mouse mouse;Gamepad pad;
        readonly List<string> passes=new List<string>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-hollowMenuQA");
            if(i<0||i+1>=args.Length)return;
            var probe=new GameObject("Opt-in menu QA").AddComponent<MainMenuQAProbe>();
            probe.output=args[i+1];probe.quitOnly=args.Contains("-hollowMenuQuit");DontDestroyOnLoad(probe.gameObject);
        }
        void Check(bool ok,string text){if(!ok)throw new Exception("MENU20: "+text);passes.Add(text);File.WriteAllLines(Path.Combine(output,"assertions.txt"),passes);}
        void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)failed=true;}
        void Update(){if(Time.realtimeSinceStartup>deadline&&deadline>0)Finish(false);}
        IEnumerator Start()
        {
            Directory.CreateDirectory(output);deadline=Time.realtimeSinceStartup+240;Application.logMessageReceived+=Log;
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            keyboard=InputSystem.AddDevice<Keyboard>();mouse=InputSystem.AddDevice<Mouse>();pad=InputSystem.AddDevice<Gamepad>();
            // Isolate synthetic menu inputs from OS pointer warps caused by display mode changes.
            // This affects only the opt-in QA process, never normal player input.
            foreach(var device in InputSystem.devices.ToArray())
                if((device is Mouse||device is Keyboard||device is Gamepad)&&device!=keyboard&&device!=mouse&&device!=pad)InputSystem.DisableDevice(device);
            var stack=new Stack<IEnumerator>();stack.Push(Tests());
            while(stack.Count>0)
            {
                object next=null;
                try{var top=stack.Peek();if(!top.MoveNext()){stack.Pop();continue;}next=top.Current;if(next is IEnumerator nested){stack.Push(nested);continue;}}
                catch(Exception e){Debug.LogException(e);Finish(false);yield break;}
                yield return next;
            }
            Finish(!failed);
        }
        IEnumerator Frames(int count=4){for(int i=0;i<count;i++)yield return null;}
        IEnumerator Key(Key key){InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));yield return Frames();InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return Frames();}
        IEnumerator Button(GamepadButton button){InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(button));yield return Frames();InputSystem.QueueStateEvent(pad,new GamepadState());yield return Frames();}
        IEnumerator Click(float x,float y)
        {
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);var p=new Vector2(x*scale,Screen.height-y*scale);
            InputSystem.QueueStateEvent(mouse,new MouseState{position=p});yield return Frames();
            InputSystem.QueueStateEvent(mouse,new MouseState{position=p,buttons=1});yield return Frames();
            InputSystem.QueueStateEvent(mouse,new MouseState{position=p});yield return Frames();
        }
        IEnumerator Capture(string name)
        {
#if !UNITY_EDITOR
            ScreenCapture.CaptureScreenshot(Path.Combine(output,name+".png"));yield return Frames(10);
#else
            yield return null;
#endif
        }
        IEnumerator Tests()
        {
            // Player splash/initial scene activation can outlast twenty uncapped frames.
            MainMenuPresentation menu=null;float startupDeadline=Time.realtimeSinceStartup+30;
            while(Time.realtimeSinceStartup<startupDeadline){menu=Object.FindAnyObjectByType<MainMenuPresentation>();if(menu!=null)break;yield return null;}
            Debug.Log("MENU20 startup scene="+SceneManager.GetActiveScene().path+" menu="+(menu!=null?menu.CurrentPage.ToString():"missing"));
            yield return Frames(4);
            Check(menu!=null&&menu.CurrentPage==MainMenuPresentation.Page.Home,"menu startup");
            Check(Object.FindObjectsByType<AudioListener>().Length==1&&Object.FindObjectsByType<AudioSource>().Length==1,"menu one listener and one ambience voice");
            Check(Object.FindAnyObjectByType<WorldSession>()==null,"no gameplay initialization before Start");
            yield return Capture("home");
            if(quitOnly)
            {
                yield return Key(UnityEngine.InputSystem.Key.Escape);Check(menu.CurrentPage==MainMenuPresentation.Page.Quit,"quit confirmation through Escape");
                File.WriteAllText(Path.Combine(output,"quit-request.txt"),"Enter submits actual menu Quit; external runner must verify process exit.");
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(UnityEngine.InputSystem.Key.Enter));yield return Frames(60);
                throw new Exception("Quit did not terminate player");
            }
            yield return Key(UnityEngine.InputSystem.Key.DownArrow);yield return Key(UnityEngine.InputSystem.Key.Enter);
            Check(menu.CurrentPage==MainMenuPresentation.Page.Controls,"keyboard navigation and Controls submit");yield return Capture("controls");
            yield return Button(GamepadButton.East);Check(menu.CurrentPage==MainMenuPresentation.Page.Home,"controller Cancel");
            yield return Button(GamepadButton.DpadDown);yield return Button(GamepadButton.DpadDown);yield return Button(GamepadButton.South);
            Check(menu.CurrentPage==MainMenuPresentation.Page.Settings,"controller navigation and Settings submit");
            yield return Key(UnityEngine.InputSystem.Key.LeftArrow);Check(Mathf.Approximately(PresentationSettings.Master,.9f)&&Mathf.Approximately(AudioListener.volume,.9f),"master gain follows settings");
            yield return Button(GamepadButton.DpadDown);yield return Button(GamepadButton.DpadLeft);Check(Mathf.Approximately(PresentationSettings.Music,.9f),"music independently adjustable");
            yield return Click(300,280);Check(menu.Selection==2,"mouse selects SFX row without changing value");yield return Click(960,485);
            Check(Mathf.Approximately(PresentationSettings.Sfx,.9f),"mouse decrement consumed once");
            Check(Mathf.Abs(menu.GetComponent<AudioSource>().volume-.108f)<.001f,"menu ambience follows SFX gain");yield return Capture("settings");
            int width=Screen.width,height=Screen.height,q=QualitySettings.GetQualityLevel();var mode=Screen.fullScreenMode;
            menu.MoveSelection(1);menu.Adjust(1);menu.MoveSelection(1);menu.Adjust(1);menu.MoveSelection(1);menu.Adjust(1);
            menu.ApplyDisplay();yield return Frames(30);Check(menu.DisplayPending,"display confirmation opens");
            yield return Key(UnityEngine.InputSystem.Key.Escape);yield return Frames(30);
            Check(!menu.DisplayPending&&QualitySettings.GetQualityLevel()==q,"display cancel reverts quality");
#if !UNITY_EDITOR
            Check(Screen.width==width&&Screen.height==height&&Screen.fullScreenMode==mode,"display resolution and mode reverted");
#endif
            menu.ApplyDisplay();yield return Frames(20);menu.ConfirmDisplay();Check(!menu.DisplayPending,"display keep");
            menu.ApplyDisplay();float until=Time.realtimeSinceStartup+16;while(Time.realtimeSinceStartup<until)yield return null;
            Check(!menu.DisplayPending,"display automatic 15-second revert");
            yield return Key(UnityEngine.InputSystem.Key.Escape);yield return Click(300,465);
            Debug.Log("MENU20 credits page="+menu.CurrentPage+" pages="+menu.CreditPages.Length+" screen="+Screen.width+"x"+Screen.height+" pointer="+mouse.position.ReadValue());
            Check(menu.CurrentPage==MainMenuPresentation.Page.Credits&&menu.CreditPages.Length==4,"mouse opens complete paginated credits");
            yield return Click(550,622);Check(menu.CreditPage==1,"mouse next credit page once");yield return Capture("credits");
            yield return Button(GamepadButton.East);yield return Key(UnityEngine.InputSystem.Key.Escape);
            Check(menu.CurrentPage==MainMenuPresentation.Page.Quit,"quit page");yield return Button(GamepadButton.East);
            Check(menu.CurrentPage==MainMenuPresentation.Page.Home,"quit cancel returns home");
            // Send actual Start input; the world itself creates all state and commits its starting checkpoint.
            yield return Key(UnityEngine.InputSystem.Key.Enter);
            float end=Time.realtimeSinceStartup+90;FiveRegionWorld world=null;
            while(Time.realtimeSinceStartup<end){world=Object.FindAnyObjectByType<FiveRegionWorld>();if(world!=null&&world.Ready)break;yield return null;}
            Check(world!=null&&world.Ready,"Start loads authoritative five-region world");yield return Frames(30);
            Check(Object.FindAnyObjectByType<MainMenuPresentation>()==null,"menu destroyed by Single scene load");
            Check(Object.FindObjectsByType<WorldSession>().Length==1&&Object.FindObjectsByType<PlayerCombat>().Length==1&&Object.FindObjectsByType<AudioListener>().Length==1,"unique session player and listener after Start");
            Check(world.Session.Current==world.First.Region&&world.Session.CheckpointId=="AwakeningCheckpoint","legitimate Forsaken checkpoint");
            var hp=world.player.GetComponent<Health>();Check(hp.CurrentHP==hp.MaxHP&&!hp.IsInvulnerable&&!world.First.Region.Status.IsComplete&&world.firstLock.enabled,"fresh health no immunity no progression bypass");
            Check(Time.timeScale==1&&!AudioListener.pause,"fresh session time and audio unpaused");
            Check(world.Session.Restart(),"existing checkpoint Restart succeeds");yield return Frames();
            Check(world.Session.CheckpointId=="AwakeningCheckpoint"&&hp.CurrentHP==hp.MaxHP&&!hp.IsInvulnerable,"restart preserves legitimate initial state");yield return Capture("start-game");
            Check(Mathf.Approximately(PresentationSettings.Master,.9f)&&Mathf.Approximately(PresentationSettings.Music,.9f)&&Mathf.Approximately(PresentationSettings.Sfx,.9f),"preferences survive menu-to-world transition");
        }
        void Finish(bool ok)
        {
            deadline=0;File.WriteAllText(Path.Combine(output,"result.txt"),ok?"PASS":"FAIL");Debug.Log(ok?"HOLLOW_20_MENU_QA_OK":"HOLLOW_20_MENU_QA_FAILED");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(ok?0:1);
#else
            Application.Quit(ok?0:1);
#endif
        }
        void OnDestroy(){Application.logMessageReceived-=Log;}
    }
}
#endif
