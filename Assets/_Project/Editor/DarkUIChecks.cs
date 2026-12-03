using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TheHollowBelow.UI;
using TheHollowBelow.Player;
using TheHollowBelow.Combat;
using TheHollowBelow.RPG;
using TheHollowBelow.Memory;
using TheHollowBelow.Stage;
using TheHollowBelow.World;
using TheHollowBelow.Enemies;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.LowLevel;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static class DarkUIChecks
    {
        const string Flag="Hollow.DarkUIChecks";
        static readonly Stack<IEnumerator> routines=new Stack<IEnumerator>();
        static string Evidence {get{var a=Environment.GetCommandLineArgs();int i=Array.IndexOf(a,"-hollowRun");return (a.Contains("-hollow15F")?"Docs/Evidence/Phase15F/":a.Contains("-hollow15E")?"Docs/Evidence/Phase15E/":a.Contains("-hollow15D2")?"Docs/Evidence/Phase15D2/":a.Contains("-hollow15D1")?"Docs/Evidence/Phase15D1/":a.Contains("-hollow15D")?"Docs/Evidence/Phase15D/":a.Contains("-hollow14E")?"Docs/Evidence/Phase14E/":a.Contains("-hollow14D")?"Docs/Evidence/Phase14D/":a.Contains("-hollow15B")?"Docs/Evidence/Phase15B/":"Docs/Evidence/Phase15A/")+(i>=0?a[i+1]:"interactive");}}
        static Keyboard keyboard;static Mouse mouse;static DualShockGamepad pad;static Stage01HUD hud;static PlayerCombat player;
        static int frame;static double deadline;static bool failed;
        public static void Run(){Directory.CreateDirectory(Evidence);EditorSceneManager.OpenScene(ThreeRegionSetup.Bootstrap);SessionState.SetBool(Flag,true);Attach();EditorApplication.EnterPlaymode();}
        [InitializeOnLoadMethod]static void Attach()
        {
            if(!SessionState.GetBool(Flag,false))return;deadline=EditorApplication.timeSinceStartup+600;
            EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;EditorApplication.update-=Watch;EditorApplication.update+=Watch;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;
        }
        static void Log(string m,string s,LogType t){if(t==LogType.Exception||t==LogType.Error||t==LogType.Assert)failed=true;}
        static void Watch(){if(failed||EditorApplication.timeSinceStartup>deadline)Finish(false);}
        static void State(PlayModeStateChange change)
        {
            if(change!=PlayModeStateChange.EnteredPlayMode)return;frame=-1;Time.captureDeltaTime=1f/60;
            InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard=InputSystem.AddDevice<Keyboard>();mouse=InputSystem.AddDevice<Mouse>();pad=InputSystem.AddDevice<DualShockGamepad>();
            routines.Clear();routines.Push(Tests());var loop=PlayerLoop.GetCurrentPlayerLoop();
            for(int i=0;i<loop.subSystemList.Length;i++)if(loop.subSystemList[i].type==typeof(UnityEngine.PlayerLoop.Update)){var list=loop.subSystemList[i].subSystemList.ToList();list.Add(new PlayerLoopSystem{type=typeof(DarkUIChecks),updateDelegate=Advance});loop.subSystemList[i].subSystemList=list.ToArray();}PlayerLoop.SetPlayerLoop(loop);
        }
        static void Advance()
        {
            if(!SessionState.GetBool(Flag,false)||frame==Time.frameCount)return;frame=Time.frameCount;
            try{InputSystem.Update();while(routines.Count>0){var current=routines.Peek();if(!current.MoveNext()){routines.Pop();continue;}if(current.Current is IEnumerator child){routines.Push(child);continue;}break;}if(routines.Count==0)Finish(!failed);}
            catch(Exception ex){Debug.LogException(ex);Finish(false);}
        }
        static void Finish(bool ok){if(!SessionState.GetBool(Flag,false))return;SessionState.SetBool(Flag,false);Debug.Log(ok?"HOLLOW_UI15A_RUNTIME_OK":"HOLLOW_UI15A_RUNTIME_FAILED");EditorApplication.Exit(ok?0:1);}
        static void Require(bool ok,string why){if(!ok)throw new Exception("UI15A_FAILED: "+why);}
        static IEnumerator Wait(int n){for(int i=0;i<n;i++)yield return null;}
        static IEnumerator Press(ButtonControl button)
        {using(StateEvent.From(button.device,out var evt)){button.WriteValueIntoEvent(1f,evt);InputSystem.QueueEvent(evt);}yield return Wait(2);using(StateEvent.From(button.device,out var evt)){button.WriteValueIntoEvent(0f,evt);InputSystem.QueueEvent(evt);}yield return Wait(2);}
        static void Bind(){hud=Object.FindAnyObjectByType<Stage01HUD>();player=Object.FindAnyObjectByType<PlayerCombat>();player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse);}
        static void Values()
        {
            var hp=player.GetComponent<Health>();var rpg=player.GetComponent<PlayerRpg>();var energy=player.GetComponent<EchoEnergy>();
            Require(hud.HealthText==hp.CurrentHP+" / "+hp.MaxHP&&hud.EnergyText==energy.Current+" / "+energy.Maximum,"HP/Energy actual values");
            Require(hud.ExperienceText==(rpg.AtMaxLevel?"MAX LEVEL":rpg.Experience+" / "+rpg.NextThreshold+" EXP")&&hud.WeaponText==rpg.EquippedWeapon.DisplayName&&hud.PotionText==rpg.PotionQuantity.ToString(),"RPG/weapon/potion actual values");
            for(int i=0;i<rpg.Inventory.Capacity;i++)Require(hud.InventorySlotText(i)==(rpg.Inventory[i].Item==null?"Empty":rpg.Inventory[i].Item.DisplayName+" x"+rpg.Inventory[i].Quantity),"slot quantity "+i);
            Require(Object.FindObjectsByType<Stage01HUD>().Length==1&&Object.FindObjectsByType<AudioListener>().Length==1&&Object.FindObjectsByType<Camera>().Length==1,"one HUD/listener/camera");
            Require(!Object.FindObjectsByType<MonoBehaviour>().Any(c=>c.GetType().FullName=="UnityEngine.EventSystems.EventSystem"),"IMGUI requires no EventSystem; no duplicate input owner");
        }
        static void Resolution(int width,int height)
        {
            // Actual Editor GameView size, including IMGUI, rather than Camera.Render which omits overlays.
            var asm=typeof(UnityEditor.Editor).Assembly;var sizesType=asm.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
            var sizes=singleton.GetProperty("instance").GetValue(null);var group=sizesType.GetMethod("GetGroup").Invoke(sizes,new object[]{GameViewSizeGroupType.Standalone});
            var sizeType=asm.GetType("UnityEditor.GameViewSize");var kind=asm.GetType("UnityEditor.GameViewSizeType");var size=Activator.CreateInstance(sizeType,new object[]{Enum.ToObject(kind,1),width,height,"UI15A "+width});
            group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);
            var type=asm.GetType("UnityEditor.GameView");var view=EditorWindow.GetWindow(type);type.GetProperty("selectedSizeIndex",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic).SetValue(view,count-1);view.Repaint();
        }
        static IEnumerator Capture(string label)
        {
            // Preserve elapsed fixture frames; only image IO/existence assertion is opt-out.
            if(ParryAnimationChecks.NoCapture){yield return Wait(26);yield break;}
            yield return Wait(6);string path=Evidence+"/"+label+"-"+Screen.width+"x"+Screen.height+".png";
            ScreenCapture.CaptureScreenshot(path);yield return Wait(20);Require(File.Exists(path),"actual screen capture "+path);
        }
        static IEnumerator MouseClick(float x,float y)
        {
            InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(x,Screen.height-y)});yield return Wait(3);yield return Press(mouse.leftButton);
        }
        static IEnumerator Tests()
        {
            var world=Object.FindAnyObjectByType<ThreeRegionWorld>();while(!world.Ready)yield return null;Bind();yield return Wait(10);Values();
            var hp=player.GetComponent<Health>();var rpg=player.GetComponent<PlayerRpg>();var energy=player.GetComponent<EchoEnergy>();var memory=player.GetComponent<PlayerMemory>();
            foreach(var size in new[]{new Vector2Int(1920,1080),new Vector2Int(1600,900),new Vector2Int(1280,720)})
            {
                Resolution(size.x,size.y);yield return Wait(10);Require(Screen.width==size.x&&Screen.height==size.y,"target resolution");
                hp.ResetHealth();yield return Capture("01-gameplay");hp.ClearInvulnerability();hp.TakeDamage(80);energy.RestoreWorldState(75,0);Values();yield return Capture("02-low-health");
                yield return Press(keyboard.tabKey);Require(hud.InventoryOpen&&Time.timeScale==0,"open inventory");yield return Capture("03-inventory-equipment-tooltip");
                for(int i=0;i<9&&hud.SelectedSlot!=rpg.Inventory.Capacity;i++)yield return Press(keyboard.downArrowKey);yield return Press(keyboard.enterKey);Require(hud.JournalOpen,"journal focus");yield return Capture("04-journal");yield return Press(keyboard.escapeKey);
                yield return Press(keyboard.escapeKey);Require(hud.IsPaused,"pause");yield return Capture("05-pause");yield return Press(keyboard.escapeKey);hp.ResetHealth();
            }
            // Runtime inventory/equipment fixtures only grant items to this test, not initialization or saved scenes.
            var great=AssetDatabase.LoadAssetAtPath<ItemDefinition>("Assets/_Project/ScriptableObjects/Items/Greatsword.asset");
            var axe=AssetDatabase.LoadAssetAtPath<ItemDefinition>("Assets/_Project/ScriptableObjects/Items/BattleAxe.asset");
            foreach(var item in new[]{great,axe})Require(item!=null&&rpg.Inventory.TryAdd(item,1),"test weapon definitions");
            Resolution(1280,720);yield return Wait(10);yield return Press(keyboard.tabKey);
            yield return MouseClick(170+2*116+50,85+110+45);Require(hud.SelectedSlot==2,"mouse slot hit testing");
            yield return MouseClick(140+515+100,85+446+18);Require(rpg.EquippedWeapon==great,"mouse equip hit testing");yield return Press(keyboard.escapeKey);
            var echo=Object.FindObjectsByType<MemoryEchoPickup>().First().Definition;Require(memory.TryCollect(echo),"actual memory unlock for journal fixture");
            hp.ClearInvulnerability();hp.TakeDamage(40);int potions=rpg.PotionQuantity;yield return Press(keyboard.qKey);Require(rpg.PotionQuantity==potions-1,"potion once");Values();
            var victim=new GameObject("UIExperienceFixture").AddComponent<Health>();victim.TakeDamage(10000);Require(rpg.TryReward(victim,140)&&rpg.Level==3,"multiple level-ups real ledger");Values();Object.Destroy(victim.gameObject);
            player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad);yield return Press(pad.selectButton);Require(hud.InventoryOpen,"virtual DS4 inventory");
            // Current selection resets only on restart; navigate deliberately to owned weapon slot.
            while(hud.SelectedSlot!=2)yield return Press(pad.dpad.down);yield return Press(pad.buttonSouth);Require(rpg.EquippedWeapon==great,"DS4 equip Greatsword");
            yield return Press(pad.dpad.down);yield return Press(pad.buttonSouth);Require(rpg.EquippedWeapon==axe,"DS4 equip Battle Axe");Values();
            int seq=player.AttackSequence;var pos=player.transform.position;yield return Press(pad.rightTrigger);yield return Press(pad.buttonSouth);Require(player.AttackSequence==seq&&player.transform.position==pos,"blocking UI no attacks or movement");
            Resolution(1920,1080);yield return Capture("06-controller-equipment");
            while(hud.SelectedSlot!=rpg.Inventory.Capacity)yield return Press(pad.dpad.down);yield return Press(pad.buttonSouth);Require(hud.JournalOpen&&hud.JournalText.Contains(echo.Lore),"journal preserves lore");yield return Capture("07-controller-journal");yield return Press(pad.buttonEast);Require(!hud.InventoryOpen&&Time.timeScale==1,"DS4 cancel restores gameplay");
            yield return Press(pad.startButton);yield return Press(pad.dpad.down);Require(hud.PauseSelection==1,"DS4 pause focus restart");yield return Press(pad.dpad.up);yield return Press(pad.buttonSouth);Require(!hud.IsPaused&&Time.timeScale==1,"DS4 confirm resume");
            Require(world.Session.ResolveCheckpoint()!=null,"existing committed UI checkpoint");hp.ClearInvulnerability();hp.TakeDamage(10000);hud.Respawn();yield return Wait(5);Values();Require(!hp.IsDead,"respawn UI");
            // Dedicated performance sample: UI owner enabled versus disabled, same paused static world.
            hud.SetPaused(true);long allocated=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();long managed=GC.GetAllocatedBytesForCurrentThread();float start=Time.realtimeSinceStartup;yield return Wait(180);float enabled=(Time.realtimeSinceStartup-start)/180;long bytes=GC.GetAllocatedBytesForCurrentThread()-managed;
            hud.enabled=false;Time.timeScale=0;start=Time.realtimeSinceStartup;yield return Wait(180);float disabled=(Time.realtimeSinceStartup-start)/180;hud.enabled=true;hud.SetPaused(false);
            File.WriteAllText(Evidence+"/metrics.json",JsonUtility.ToJson(new Metrics{allocatedBytes=allocated,enabledMeanMs=enabled*1000,disabledMeanMs=disabled*1000,managedThreadBytesDuring180Frames=bytes},true));
            foreach(string path in new[]{StageTravel.Stage04Path,StageTravel.Stage05Path})
            {
                yield return LoadLegacy(path);Bind();yield return Wait(10);Values();Require(!hud.BossVisible,"idle boss hidden");
                var boss=hud.PresentedBoss;var cc=player.GetComponent<CharacterController>();cc.enabled=false;player.transform.position=boss.transform.position+Vector3.back*4;cc.enabled=true;Physics.SyncTransforms();player.GetComponent<Health>().GrantInvulnerability(100);
                yield return Wait(120);Require(boss.Engaged&&hud.BossVisible,"active production boss displayed");
                foreach(var size in new[]{new Vector2Int(1920,1080),new Vector2Int(1600,900),new Vector2Int(1280,720)}){Resolution(size.x,size.y);yield return Capture("08-boss-"+boss.BossName.Replace(" ","-"));}
                boss.Health.ClearInvulnerability();boss.Health.TakeDamage(10000);yield return Wait(3);Require(!hud.BossVisible,"defeated boss hidden");hud.Restart();yield return Wait(3);Values();Require(!hud.BossVisible,"restart boss hidden");
            }
            Debug.Log("HOLLOW_UI15A_BINDINGS_NAV_BOSSES_OK: actual HP/Energy/RPG/inventory/potion/equipment/memory/checkpoint, virtual DS4 and both production bosses");
        }
        static IEnumerator LoadLegacy(string path){var op=EditorSceneManager.LoadSceneAsyncInPlayMode(path,new LoadSceneParameters(LoadSceneMode.Single));while(!op.isDone)yield return null;yield return Wait(8);}
        [Serializable]class Metrics{public long allocatedBytes,managedThreadBytesDuring180Frames;public float enabledMeanMs,disabledMeanMs;}
    }
}
