#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using TheHollowBelow.Combat;
using TheHollowBelow.RPG;
using TheHollowBelow.UI;
using TheHollowBelow.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Player
{
    // Process-opt-in fixture only. No component in production scenes/prefabs; no saved asset edits.
    [DefaultExecutionOrder(1000)]
    public sealed class AnimationB2Probe : MonoBehaviour
    {
        string output;bool failed;float deadline;Gamepad pad;PlayerCombat p;HumanoidAnimation a;
        QuaterniusPresentation rig;Animator animator;FiveRegionWorld world;StreamWriter trace;
        readonly List<string> passes=new List<string>();
        Vector3 lastFoot,lastRoot;Quaternion lastArm;float lastGait;
        string finalCase;StreamWriter finalTrace;
        void LateUpdate()
        {
            if(finalTrace==null||p==null||animator==null)return;
            var arm=animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            var left=animator.GetBoneTransform(HumanBodyBones.LeftFoot).position;var right=animator.GetBoneTransform(HumanBodyBones.RightFoot).position;
            finalTrace.WriteLine(string.Join("\t",new[]{finalCase??"setup",Time.frameCount.ToString(),a.Motion,F(a.SampleTime),F(p.StrikeElapsed),F(arm.localRotation.x),F(arm.localRotation.y),F(arm.localRotation.z),F(arm.localRotation.w),F(Time.deltaTime),F(left.x),F(left.y-200),F(left.z),F(right.x),F(right.y-200),F(right.z)}));
        }
        static readonly Vector3 Origin=new Vector3(0,200.05f,0);
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-hollowB2");if(i<0||i+1>=args.Length)return;
            var probe=new GameObject("Opt-in B2 animation fixture").AddComponent<AnimationB2Probe>();probe.output=args[i+1];DontDestroyOnLoad(probe.gameObject);
        }
        void Check(bool ok,string message){if(!ok)throw new Exception("B2: "+message);passes.Add(message);File.WriteAllLines(Path.Combine(output,"assertions.txt"),passes);}
        void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)failed=true;}
        void Update(){if(deadline>0&&Time.realtimeSinceStartup>deadline)Finish(false);}
        IEnumerator Start()
        {
            Directory.CreateDirectory(output);deadline=Time.realtimeSinceStartup+300;Application.logMessageReceived+=Log;
            Application.runInBackground=true;
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            pad=InputSystem.AddDevice<Gamepad>();foreach(var d in InputSystem.devices.ToArray())if(d!=pad&&(d is Gamepad||d is Keyboard||d is Mouse))InputSystem.DisableDevice(d);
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
        IEnumerator Frames(int n){for(int i=0;i<n;i++)yield return null;}
        void Input(Vector2 move,Vector2 aim){InputSystem.QueueDeltaStateEvent(pad.leftStick,move);InputSystem.QueueDeltaStateEvent(pad.rightStick,aim);InputSystem.Update();}
        void Position()
        {
            finalCase="setup";
            Input(Vector2.zero,Vector2.zero);p.ResetCombat();var cc=p.GetComponent<CharacterController>();cc.enabled=false;p.transform.SetPositionAndRotation(Origin,Quaternion.identity);cc.enabled=true;
            p.GetComponent<PlayerController>().ResetMotion();a.ResetMotion();Physics.SyncTransforms();
        }
        float Field(object owner,string name)=>(float)owner.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(owner);
        void Sample(string label,int frame)
        {
            var foot=animator.GetBoneTransform(HumanBodyBones.RightFoot);var hand=animator.GetBoneTransform(HumanBodyBones.RightHand);var arm=animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            float gait=Field(a,"gait");float dt=Time.deltaTime;var blade=p.GetComponent<WeaponVisualPolish>().ActiveWeapon;
            float floor=float.PositiveInfinity;
            if(blade!=null){var mesh=blade.GetComponent<MeshFilter>();if(mesh!=null)foreach(var v in mesh.sharedMesh.vertices)floor=Mathf.Min(floor,blade.TransformPoint(v).y-200);}
            var index=animator.GetBoneTransform(HumanBodyBones.RightIndexProximal);var pinky=animator.GetBoneTransform(HumanBodyBones.RightLittleProximal);
            Vector3 palm=Vector3.Lerp(hand.position,(index.position+pinky.position)*.5f,.65f);
            float rootSpeed=Vector3.ProjectOnPlane(p.transform.position-lastRoot,Vector3.up).magnitude/dt;
            float footSpeed=Vector3.ProjectOnPlane(foot.position-lastFoot,Vector3.up).magnitude/dt;
            trace.WriteLine(string.Join("\t",new[]{label,frame.ToString(),p.Style.ToString(),p.State.ToString(),a.Motion,F(dt),F(rootSpeed),F(footSpeed),F(foot.position.y-200),F(Quaternion.Angle(lastArm,arm.localRotation)),F((gait-lastGait)/dt),F(floor),F(Vector3.Distance(palm,rig.sword.position)),F(a.SampleTime),F(p.StrikeElapsed)}));
            lastRoot=p.transform.position;lastFoot=foot.position;lastArm=arm.localRotation;lastGait=gait;
        }
        static string F(float x)=>x.ToString("R",CultureInfo.InvariantCulture);
        IEnumerator Measure(string label,int frames,bool shot=false)
        {
            finalCase=label;
            for(int i=0;i<frames;i++){yield return null;Sample(label,i);if(shot&&i==frames/2)Capture(label);}
            yield return new WaitForEndOfFrame();finalCase="setup";
        }
        void Capture(string name,bool close=false)
        {
            var c=Camera.main;c.GetComponent<IsometricCameraFollow>()?.SnapToTarget();var old=c.targetTexture;var active=RenderTexture.active;float aspect=c.aspect;
            float size=c.orthographicSize;Vector3 position=c.transform.position;Quaternion rotation=c.transform.rotation;
            if(close){c.orthographicSize=1.8f;Vector3 target=p.transform.position+Vector3.up*.95f;c.transform.position=target+p.transform.forward*5+p.transform.right*4+Vector3.up*2;c.transform.LookAt(target);}
            var rt=new RenderTexture(1280,720,24);var image=new Texture2D(1280,720,TextureFormat.RGB24,false);
            try{c.targetTexture=rt;c.aspect=1280f/720;c.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,1280,720),0,0);image.Apply();File.WriteAllBytes(Path.Combine(output,name+".png"),image.EncodeToPNG());}
            finally{c.targetTexture=old;c.aspect=aspect;c.orthographicSize=size;c.transform.SetPositionAndRotation(position,rotation);RenderTexture.active=active;Destroy(rt);Destroy(image);}
        }
        void CapturePair(string name){Capture(name);Capture(name+"-detail",true);}
        IEnumerator AudioChecks(bool legacy)
        {
            var hud=Object.FindAnyObjectByType<Stage01HUD>();
            var count=typeof(Stage01HUD).GetField("impactCueCount",BindingFlags.NonPublic|BindingFlags.Instance);
            var target=new GameObject("Authoritative impact audio fixture",typeof(Health),typeof(BoxCollider),typeof(SphereCollider));
            target.transform.position=p.transform.position+p.transform.forward*1.4f+Vector3.up*.8f;Physics.SyncTransforms();
            var hp=target.GetComponent<Health>();int hits=0;hp.OnDamaged+=_=>hits++;
            int first=(int)count.GetValue(hud);var rows=new List<string>{"event\tidentity\tcues\tdamageEvents"};
            Check(p.TryAttack(false),"audio basic accepted");rows.Add("basic\t"+p.AttackSequence+"\t"+((int)count.GetValue(hud)-first)+"\t"+hits);
            yield return Frames(40);hp.ResetHealth();
            Check(p.TryAttack(true),"audio Wide Slash accepted");rows.Add("wide\t"+p.AttackSequence+"\t"+((int)count.GetValue(hud)-first)+"\t"+hits);
            yield return Frames(250);hp.ResetHealth();
            Check(p.TryAttack(true),"audio repeated Wide Slash accepted");rows.Add("wide-repeat\t"+p.AttackSequence+"\t"+((int)count.GetValue(hud)-first)+"\t"+hits);
            yield return Frames(25);hp.ResetHealth();
            Check(p.TryEchoAttack(2.3f,70,2,()=>{}),"audio Echo accepted");rows.Add("echo\t"+p.AttackSequence+"\t"+((int)count.GetValue(hud)-first)+"\t"+hits);
            File.WriteAllLines(Path.Combine(output,"impact-audio.tsv"),rows);
            Check(hits==4,"four authoritative hits despite duplicate colliders");
            Check((int)count.GetValue(hud)-first==(legacy?1:4),legacy?"legacy identity suppression reproduced":"one impact cue for each basic special repeat and Echo event");
            Destroy(target);
        }
        IEnumerator DefenseChecks(ParrySystem parry,Health hp,PlayerRpg rpg,ItemDefinition sword)
        {
            Position();hp.ResetHealth();yield return Frames(3);
            var owner=new GameObject("Defense edge source",typeof(Health));owner.transform.position=p.transform.position+p.transform.forward;
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.LeftShoulder));yield return Frames(3);
            Check(IncomingHitResolver.Resolve(new IncomingHit(owner.GetComponent<Health>(),10,true),hp,owner.transform.position)==HitResult.Parried,"edge deflect successful");
            Check(!parry.TryParry()&&!p.TryAttack(false),"successful recovery action lock");
            InputSystem.QueueStateEvent(pad,new GamepadState());yield return Frames(18);
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.LeftShoulder));yield return Frames(3);
            Check(parry.IsActive,"release repress opens second deflect after success");
            yield return Frames(30);Check(parry.IsGuarding&&!parry.IsActive,"failed attempt settles into held guard");
            InputSystem.QueueStateEvent(pad,new GamepadState());yield return Frames(2);
            Check(!parry.TryParry()&&parry.CooldownRemaining>0,"failed attempt anti spam cooldown");
            yield return Frames(35);
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.LeftShoulder));yield return Frames(30);
            hp.ClearInvulnerability();int before=hp.CurrentHP;
            var guarded=IncomingHitResolver.Resolve(new IncomingHit(owner.GetComponent<Health>(),10,true),hp,owner.transform.position);
            Check(guarded==HitResult.Guarded&&before-hp.CurrentHP==Mathf.Max(1,Mathf.CeilToInt(DamageCalculator.Calculate(10,hp.Defense)*.5f)),"guard exact half calculated damage");
            hp.ClearInvulnerability();owner.transform.position=p.transform.position-p.transform.forward;
            Check(IncomingHitResolver.Resolve(new IncomingHit(owner.GetComponent<Health>(),10,true),hp,owner.transform.position)==HitResult.Damaged,"rear guard rejected");
            hp.ClearInvulnerability();owner.transform.position=p.transform.position+p.transform.forward;
            Check(IncomingHitResolver.Resolve(new IncomingHit(owner.GetComponent<Health>(),10,false),hp,owner.transform.position)==HitResult.Damaged,"unparryable bypasses guard");
            p.SuppressActionsThisFrame();Check(!parry.IsActive&&!parry.IsGuarding&&!parry.TryParry(),"modal suppression cancels and rejects API bypass");
            yield return Frames(65);Check(!parry.TryParry(),"held input cannot bypass release latch through API");
            InputSystem.QueueStateEvent(pad,new GamepadState());yield return Frames(2);
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.LeftShoulder));yield return Frames(3);
            parry.enabled=false;parry.enabled=true;yield return Frames(65);
            Check(!parry.IsGuarding&&!parry.TryParry(),"disable reenable requires release");
            InputSystem.QueueStateEvent(pad,new GamepadState());yield return Frames(2);
            p.ResetCombat();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.LeftShoulder));yield return Frames(3);
            int slot=Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item==sword);
            Check(!rpg.TryEquip(slot),"equipment change rejected during defense");
            p.ResetCombat();yield return Frames(3);Check(rpg.TryEquip(slot),"equipment allowed after combat reset");
            Check(!parry.IsGuarding&&!parry.IsActive,"combat reset prevents stale defense across equipment");
            InputSystem.QueueStateEvent(pad,new GamepadState());yield return Frames(2);
            p.ResetCombat();hp.ResetHealth();Destroy(owner);
        }
        IEnumerator GuardAudioChecks()
        {
            Position();var hp=p.GetComponent<Health>();hp.ResetHealth();
            var hud=Object.FindAnyObjectByType<Stage01HUD>();
            var voices=(AudioSource[])typeof(Stage01HUD).GetField("combatVoices",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(hud);
            var source=new GameObject("Guard audio authoritative source",typeof(Health));source.transform.position=p.transform.position+p.transform.forward;
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.LeftShoulder));yield return Frames(32);
            string atGuard=null;p.GetComponent<ParrySystem>().OnGuarded+=Observe;
            void Observe(){atGuard=voices[0].clip?.name;}
            int damageEvents=0;Action<int> damaged=_=>damageEvents++;hp.OnDamaged+=damaged;hp.ClearInvulnerability();
            var hit=new IncomingHit(source.GetComponent<Health>(),10,true);
            Check(IncomingHitResolver.Resolve(hit,hp,source.transform.position)==HitResult.Guarded,"audio authoritative guarded hit");
            string after=voices[0].clip?.name;
            File.WriteAllText(Path.Combine(output,"guard-audio.json"),"{\"atGuard\":\""+atGuard+"\",\"afterDamage\":\""+after+"\",\"damageEvents\":"+damageEvents+",\"voices\":"+voices.Length+",\"guardGain\":"+F(voices[0].volume)+",\"guardPitch\":"+F(voices[0].pitch)+"}");
            bool legacy=Environment.GetCommandLineArgs().Contains("-hollowGuardConflict");
            Check(atGuard=="sword-clash-03"&&after==(legacy?"impactPunch_heavy_000":"sword-clash-03"),legacy?"Guard cue overwrite reproduced":"Guard cue survives reduced damage");
            Check(damageEvents==1&&IncomingHitResolver.Resolve(hit,hp,source.transform.position)==HitResult.Duplicate,"Guard audio hit damage deduplicated");
            if(!legacy)Check(voices[6].clip?.name=="impactPunch_heavy_000"&&voices[6].isPlaying,"reduced damage has independent bounded voice");
            hp.OnDamaged-=damaged;p.GetComponent<ParrySystem>().OnGuarded-=Observe;
            InputSystem.QueueStateEvent(pad,new GamepadState());yield return Frames(2);p.ResetCombat();hp.ResetHealth();Destroy(source);
        }
        IEnumerator Tests()
        {
            while(Object.FindAnyObjectByType<MainMenuPresentation>()==null)yield return null;
            Check(Object.FindAnyObjectByType<MainMenuPresentation>().StartGame(),"menu Start accepted");
            while((world=Object.FindAnyObjectByType<FiveRegionWorld>())==null||!world.Ready)yield return null;
            yield return Frames(20);p=world.player;a=p.GetComponent<HumanoidAnimation>();rig=p.GetComponent<QuaterniusPresentation>();animator=rig.model.GetComponent<Animator>();
            p.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad);
            // Deterministic presentation samples, not a performance benchmark. Same real gameplay camera.
            Time.captureFramerate=60;
            var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="B2 isolated runtime fixture";floor.transform.position=new Vector3(0,199.5f,0);floor.transform.localScale=new Vector3(60,1,60);
            var surface=world.First.GetComponentsInChildren<Renderer>().SelectMany(r=>r.sharedMaterials).FirstOrDefault(m=>m!=null&&m.shader!=null&&m.shader.isSupported&&m.shader.name=="Universal Render Pipeline/Lit");
            Check(surface!=null,"URP fixture surface available");floor.GetComponent<Renderer>().sharedMaterial=surface;
            Position();yield return Frames(30);
            if(Environment.GetCommandLineArgs().Contains("-hollowAudioOnly"))
            {yield return GuardAudioChecks();yield return AudioChecks(Environment.GetCommandLineArgs().Contains("-hollowLegacyIdentity"));yield break;}
            Check(a.Ready&&a.DirectionalReady&&animator.avatar.isHuman&&!animator.applyRootMotion,"existing humanoid/directional graph root motion disabled");
            Check(Object.FindObjectsByType<PlayerCombat>().Length==1,"single player authority");
            var parry=p.GetComponent<ParrySystem>();var hp=p.GetComponent<Health>();
            Check(Field(parry,"activeWindow")==.2f&&Field(parry,"recovery")==.25f&&Field(parry,"cooldown")==1,"serialized parry .20/.25/1.00");
            Check(Field(p,"dodgeDistance")==3&&Field(p,"dodgeDuration")==.25f&&Field(p,"invulnerabilityDuration")==.2f,"serialized dodge 3m/.25/.20");
            trace=new StreamWriter(Path.Combine(output,"poses.tsv"));trace.WriteLine("case\tframe\tstyle\tstate\tmotion\tdt\trootSpeed\tfootSpeed\tfootHeight\tarmDelta\tgaitHz\tbladeFloor\tpalmGap\tsampleTime\tstrikeElapsed");
            finalTrace=new StreamWriter(Path.Combine(output,"final-poses.tsv"));finalTrace.WriteLine("case\tframe\tmotion\tsampleTime\tstrikeElapsed\tx\ty\tz\tw\tdt\tleftX\tleftY\tleftZ\trightX\trightY\trightZ");
            yield return Measure("idle",30,true);
            foreach(var row in new[]{("forward",Vector2.up), ("back",Vector2.down),("right",Vector2.right),("left",Vector2.left),("forward-right",new Vector2(1,1).normalized),("back-right",new Vector2(1,-1).normalized),("back-left",new Vector2(-1,-1).normalized),("forward-left",new Vector2(-1,1).normalized)})
            {
                foreach(float magnitude in new[]{.3f,.6f,1f})
                {Position();yield return Frames(10);Input(row.Item2*magnitude,Vector2.up);yield return Measure(row.Item1+"-input-"+F(magnitude),60,true);}
                Position();yield return Frames(20);Input(row.Item2*.4f,Vector2.up);yield return Measure(row.Item1+"-walk",90,row.Item1=="forward");
                Input(-row.Item2*.4f,Vector2.up);yield return Measure(row.Item1+"-reverse",30);
                Input(Vector2.zero,Vector2.up);yield return Measure(row.Item1+"-stop",30);
            }
            Position();yield return Frames(20);Input(Vector2.up,Vector2.up);yield return Measure("full-speed",90,true);Input(Vector2.zero,Vector2.zero);yield return Frames(40);
            var rpg=p.GetComponent<PlayerRpg>();var sword=rpg.EquippedWeapon;
            var items=Resources.FindObjectsOfTypeAll<ItemDefinition>().Where(x=>x.WeaponStyle!=null).ToArray();
            File.WriteAllLines(Path.Combine(output,"loaded-weapons.txt"),items.Select(x=>x.name+" "+x.Id+" "+x.WeaponStyle.presentation));
            foreach(var item in new[]{sword}.Concat(items.Where(x=>x!=sword).GroupBy(x=>x.Id).Select(g=>g.First())))
            {
                Position();yield return Frames(20);
                if(rpg.Inventory.Count(item.Id)==0)Check(rpg.Inventory.TryAdd(item,1),"fixture inventory grant "+item.Id);
                int slot=Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item==item);Check(rpg.TryEquip(slot),"equip "+item.Id);yield return Frames(20);
                Check(p.TryAttack(false),"attack "+item.Id);
                finalCase=item.Id+"-attack";
                if(p.Style==WeaponStyle.Sword)
                {
                    Check(a.Motion=="Sword_Regular_A"&&p.StrikeElapsed==0&&Mathf.Abs(a.SampleTime-.23f)<.001f,"synchronous Sword impact "+item.Id);
                    for(int step=0;step<3;step++)
                    {
                        if(step<2){while(p.StrikeElapsed<p.ComboStep.bufferOpen+.02f){yield return null;Sample(item.Id+"-attack",Time.frameCount);}Check(p.TryAttack(false),"queue combo "+item.Id+" "+step);}
                        if(item==sword)CapturePair("sword-step-"+step);
                        int seq=p.AttackSequence;
                        while(step<2?p.AttackSequence==seq:p.State==CombatState.Attacking){yield return null;Sample(item.Id+"-attack",Time.frameCount);}
                    }
                }
                else{yield return Measure(item.Id+"-attack",90);Check(!a.Motion.StartsWith("Sword_Regular"),"heavy style keeps procedural attack "+item.Id);}
                yield return Measure(item.Id+"-recover",30);
                p.ResetCombat();Check(parry.TryParry(),"parry start "+item.Id);yield return Measure(item.Id+"-guard",32,item==sword);
                Check(p.State==CombatState.Normal,"parry recovery complete "+item.Id);
            }
            Position();yield return Frames(20);Check(rpg.TryEquip(Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item==sword)),"restore Sword");yield return Frames(20);
            Check(parry.TryParry(),"success guard start");yield return Frames(6);
            var attacker=new GameObject("B2 parry source",typeof(Health));attacker.transform.position=p.transform.position+p.transform.forward;
            Check(parry.TryIntercept(new IncomingHit(attacker.GetComponent<Health>(),10,true)),"success resolver");yield return Measure("parry-success",25,true);Destroy(attacker);
            Position();yield return Frames(10);
            var source=new GameObject("Foundation defensive source",typeof(Health));source.transform.position=p.transform.position+p.transform.forward;
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.LeftShoulder));yield return Frames(4);
            Check(parry.IsActive&&parry.IsGuarding,"pressed defense opens deflect and held guard");
            CapturePair("guard-entry");
            Check(IncomingHitResolver.Resolve(new IncomingHit(source.GetComponent<Health>(),10,true),hp,source.transform.position)==HitResult.Parried,"authoritative deflect");
            yield return Frames(2);CapturePair("perfect-deflect");
            yield return Frames(18);Check(parry.IsGuarding,"hold survives successful recovery");
            CapturePair("guard-hold");
            hp.ClearInvulnerability();int beforeHP=hp.CurrentHP;
            var guarded=new IncomingHit(source.GetComponent<Health>(),10,true);
            Check(IncomingHitResolver.Resolve(guarded,hp,source.transform.position)==HitResult.Guarded&&hp.CurrentHP<beforeHP,"guard applies reduced damage through resolver");
            Check(IncomingHitResolver.Resolve(guarded,hp,source.transform.position)==HitResult.Duplicate,"guard hit token consumed once");
            InputSystem.QueueStateEvent(pad,new GamepadState());yield return Frames(2);
            Check(!parry.IsGuarding&&p.State==CombatState.Normal,"release exits guard");
            CapturePair("guard-exit");
            Check(p.TryAttack(false)&&p.CounterSlash,"successful outcome marks next legal basic counter slash");CapturePair("counter-slash");
            yield return Measure("counter-to-idle",45);
            Position();yield return Frames(20);Check(p.TryAttack(false),"attack to movement accepted");Input(Vector2.up,Vector2.up);yield return Measure("attack-to-movement",60);CapturePair("attack-to-movement");Input(Vector2.zero,Vector2.zero);
            p.ResetCombat();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.LeftShoulder));yield return Frames(3);Time.timeScale=0;yield return Frames(3);
            Check(!parry.IsGuarding&&!parry.IsActive,"pause cancels defense");Time.timeScale=1;yield return Frames(3);
            Check(!parry.IsGuarding,"held input cannot reactivate after pause");InputSystem.QueueStateEvent(pad,new GamepadState());yield return Frames(2);Destroy(source);
            yield return DefenseChecks(parry,hp,rpg,sword);
            // Unique authoritative identity covers specials and Echo, not only combo steps.
            p.ResetCombat();int attackId=p.AttackSequence;Check(p.TryAttack(true)&&p.AttackSequence==attackId+1,"Wide Slash advances attack identity");
            p.ResetCombat();attackId=p.AttackSequence;Check(p.TryEchoAttack(2.3f,70,2,()=>{})&&p.AttackSequence==attackId+1,"Echo attack advances identity");
            Position();yield return Frames(20);Vector3 origin=p.transform.position;float started=Time.time;
            Check(p.TryDodge(),"dodge accepted");int dodgeFrames=0;while(p.State==CombatState.Dodging){yield return null;Sample("dodge",Time.frameCount);if(++dodgeFrames==4)CapturePair("dodge");}
            Check(Mathf.Abs(Vector3.ProjectOnPlane(p.transform.position-origin,Vector3.up).magnitude-3)<.08f&&Time.time-started<=.30f&&!hp.IsInvulnerable,"dodge displacement duration immunity preserved");
            yield return Frames(20);hp.ClearInvulnerability();hp.TakeDamage(1);yield return Frames(3);CapturePair("hit-reaction");
            yield return Frames(15);Input(Vector2.up,Vector2.up);yield return Frames(8);CapturePair("return-locomotion");Input(Vector2.zero,Vector2.zero);
            p.ResetCombat();Check(p.TryAttack(false),"interruption attack");hp.TakeDamage(9999);yield return Frames(3);
            Check(p.State==CombatState.Dead&&!a.OwnsSkeleton,"death interrupts skeleton");
            Check(world.Session.Restart(),"checkpoint respawn/restart");yield return Frames(30);Check(!hp.IsDead&&p.State==CombatState.Normal&&a.OwnsSkeleton,"respawn graph ownership restored");
            var hand=animator.GetBoneTransform(HumanBodyBones.RightHand);var frozen=hand.rotation;Time.timeScale=0;yield return Frames(5);Check(Quaternion.Angle(frozen,hand.rotation)<.01f,"pause freezes pose");Time.timeScale=1;
            a.enabled=false;yield return Frames(2);a.enabled=true;yield return Frames(20);Check(a.OwnsSkeleton,"disable/re-enable restores graph");
            trace.Flush();trace.Dispose();trace=null;
            finalTrace.Dispose();finalTrace=null;
            var load=SceneManager.LoadSceneAsync(MainMenuPresentation.ScenePath);while(!load.isDone)yield return null;yield return Frames(5);
            Check(Object.FindAnyObjectByType<PlayerCombat>()==null,"scene transition disposes Ethan");Check(Object.FindAnyObjectByType<MainMenuPresentation>().StartGame(),"restart from menu");
            while((world=Object.FindAnyObjectByType<FiveRegionWorld>())==null||!world.Ready)yield return null;yield return Frames(20);
            Check(world.player.GetComponent<HumanoidAnimation>().OwnsSkeleton&&Object.FindObjectsByType<PlayerCombat>().Length==1,"new scene single graph owner");
        }
        void Finish(bool ok){deadline=0;trace?.Dispose();trace=null;finalTrace?.Dispose();finalTrace=null;Time.captureFramerate=0;File.WriteAllText(Path.Combine(output,"result.txt"),ok?"PASS":"FAIL");Debug.Log(ok?"HOLLOW_B2_PROBE_OK":"HOLLOW_B2_PROBE_FAILED");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(ok?0:1);
#else
            Application.Quit(ok?0:1);
#endif
        }
        void OnDestroy(){Application.logMessageReceived-=Log;trace?.Dispose();}
    }
}
#endif
