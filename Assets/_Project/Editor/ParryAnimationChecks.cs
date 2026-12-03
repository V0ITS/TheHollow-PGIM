using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Animations;
using UnityEngine.Playables;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static class ParryAnimationChecks
    {
        public static bool NoCapture=>Environment.GetCommandLineArgs().Contains("-hollow15B")&&Environment.GetCommandLineArgs().Contains("-hollow15BNoCapture");
        static string Phase15BEvidence {get{var args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,"-hollowRun");return (args.Contains("-hollow15F")?"Docs/Evidence/Phase15F/":args.Contains("-hollow15E")?"Docs/Evidence/Phase15E/":args.Contains("-hollow15D2")?"Docs/Evidence/Phase15D2/":args.Contains("-hollow15D1")?"Docs/Evidence/Phase15D1/":args.Contains("-hollow15D")?"Docs/Evidence/Phase15D/":args.Contains("-hollow14E")?"Docs/Evidence/Phase14E/":args.Contains("-hollow14D")?"Docs/Evidence/Phase14D/":"Docs/Evidence/Phase15B/")+(at>=0?args[at+1]:"RegressionCaptures");}}
        public static string Evidence=>Environment.GetCommandLineArgs().Contains("-hollow14D")?Phase15BEvidence:Environment.GetCommandLineArgs().Contains("-hollow15B")?Phase15BEvidence:Environment.GetCommandLineArgs().Contains("-hollow15A")?"Docs/Evidence/Phase15A/RegressionCaptures":Environment.GetCommandLineArgs().Contains("-hollow14C")?"Docs/Evidence/Phase14C/RegressionCaptures":Environment.GetCommandLineArgs().Contains("-hollow14B")?"Docs/Evidence/Phase14B/RegressionCaptures":Environment.GetCommandLineArgs().Contains("-hollow14A")?"Docs/Evidence/Phase14A/Captures":Environment.GetCommandLineArgs().Contains("-hollowCleanup")?"Docs/Evidence/ProjectCleanup/Captures":"D:/HollowParry13A1/Evidence";
        public const string Flag="Hollow.Parry13A1", Only=Flag+".Only", Before=Flag+".Before";
        public const string Asset="Assets/_Project/Art/Animations/QuaterniusUAL/Parry13A1.fbx";
        public static bool Active=>Environment.GetCommandLineArgs().Contains("-hollowParry13A1");
        public static void Require(bool ok,string message){if(!ok)throw new Exception("PARRY_ANIMATION_FAILED: "+message);}
        public static void RunBaseline(){SessionState.SetBool(Only,true);SessionState.SetBool(Before,true);Stage01Checks.Run();}
        public static void RunGate(){SessionState.SetBool(Only,true);SessionState.SetBool(Before,false);Stage01Checks.Run();}
        public static void RunIntegrated(){SessionState.SetBool(Flag,true);SessionState.SetBool(Before,false);ConnectedWorldChecks.RunIntegrated();}
        public static void Install()
        {
            var p=PrefabUtility.LoadPrefabContents(EthanVisualSetup.PrefabPath);
            try{p.GetComponent<HumanoidAnimation>().parryClip=AssetDatabase.LoadAllAssetsAtPath(Asset).OfType<AnimationClip>().Single(c=>c.name=="Sword_Block");PrefabUtility.SaveAsPrefabAsset(p,EthanVisualSetup.PrefabPath);}
            finally{PrefabUtility.UnloadPrefabContents(p);}
            EditorApplication.Exit(0);
        }
        public static void AuditClip()
        {
            try
            {
                Directory.CreateDirectory(Evidence);
                Require(!File.Exists(Asset),"candidate import must be new");
                Require(AssetDatabase.CopyAsset(HumanoidAnimationSetup.Root+"/UAL2_Standard.fbx",Asset),"copy existing licensed source");
                var importer=(ModelImporter)AssetImporter.GetAtPath(Asset);
                File.WriteAllLines(Evidence+"/source-clips.txt",importer.defaultClipAnimations.Select(c=>c.name+"\t"+c.firstFrame+"\t"+c.lastFrame));
                var block=importer.defaultClipAnimations.Single(c=>c.name.Split('|').Last()=="Sword_Block");
                block.name="Sword_Block";block.loopTime=block.loopPose=false;block.lockRootRotation=block.lockRootHeightY=block.lockRootPositionXZ=true;
                block.keepOriginalOrientation=block.keepOriginalPositionY=block.keepOriginalPositionXZ=true;block.events=Array.Empty<AnimationEvent>();
                importer.clipAnimations=new[]{block};importer.SaveAndReimport();
                var clip=AssetDatabase.LoadAllAssetsAtPath(Asset).OfType<AnimationClip>().Single(c=>c.name=="Sword_Block");
                UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
                var p=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(EthanVisualSetup.PrefabPath));
                foreach(var r in p.GetComponentsInChildren<Renderer>(true))r.enabled=false;
                var rig=p.GetComponent<QuaterniusPresentation>();rig.model.localRotation=Quaternion.identity;
                var animator=rig.model.GetComponent<Animator>();animator.enabled=true;animator.applyRootMotion=false;
                Require(clip.humanMotion&&animator.avatar.isValid&&animator.avatar.isHuman,"retarget compatibility");
                var skins=rig.model.GetComponentsInChildren<SkinnedMeshRenderer>();var meshes=skins.Select(s=>new Mesh()).ToArray();
                for(int i=0;i<skins.Length;i++){var copy=new GameObject("Baked",typeof(MeshFilter),typeof(MeshRenderer));copy.transform.SetParent(skins[i].transform,false);copy.GetComponent<MeshFilter>().sharedMesh=meshes[i];copy.GetComponent<Renderer>().sharedMaterials=skins[i].sharedMaterials;}
                rig.sword.Find("PolishedSword").gameObject.SetActive(true);rig.sword.Find("PolishedSword").GetComponent<Renderer>().enabled=true;
                var light=new GameObject("Light",typeof(Light)).GetComponent<Light>();light.type=LightType.Directional;light.intensity=2;light.transform.rotation=Quaternion.Euler(35,-30,0);RenderSettings.ambientLight=Color.gray;
                var camera=new GameObject("Diagnostic",typeof(Camera)).GetComponent<Camera>();camera.transform.position=new Vector3(3,2.3f,4);camera.transform.LookAt(Vector3.up*.9f);camera.orthographic=true;camera.orthographicSize=1.4f;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.15f,.17f,.2f);
                var graph=PlayableGraph.Create("DefensiveSourceAudit");graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);var playable=AnimationClipPlayable.Create(graph,clip);playable.SetApplyFootIK(false);playable.SetSpeed(0);AnimationPlayableOutput.Create(graph,"Ethan",animator).SetSourcePlayable(playable);graph.Play();
                File.WriteAllText(Evidence+"/clip-retarget.tsv","time\trightHand\tleftHand\tweaponForward\thips\trightFoot\tleftFoot\n");
                for(int i=0;i<=10;i++)
                {
                    float t=clip.length*i/10;playable.SetTime(t);graph.Evaluate(0);for(int s=0;s<skins.Length;s++)skins[s].BakeMesh(meshes[s]);
                    Capture(camera,"source-block-"+i,640,720);
                    File.AppendAllText(Evidence+"/clip-retarget.tsv",t+"\t"+animator.GetBoneTransform(HumanBodyBones.RightHand).position+"\t"+animator.GetBoneTransform(HumanBodyBones.LeftHand).position+"\t"+rig.sword.forward+"\t"+animator.GetBoneTransform(HumanBodyBones.Hips).position+"\t"+animator.GetBoneTransform(HumanBodyBones.RightFoot).position+"\t"+animator.GetBoneTransform(HumanBodyBones.LeftFoot).position+"\n");
                }
                graph.Destroy();File.WriteAllText(Evidence+"/clip-metadata.txt",$"Sword_Block duration={clip.length} fps={clip.frameRate} human={clip.humanMotion} rootMotion={animator.applyRootMotion} velocity={clip.averageSpeed} events={clip.events.Length} targetAvatar={animator.avatar.name}");
                Debug.Log("HOLLOW_PARRY_SOURCE_AUDIT_OK");EditorApplication.Exit(0);
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
        }
        public static void Capture(Camera camera,string label,int width=1920,int height=1080)
        {
            if(NoCapture)return;
            var old=camera.targetTexture;var active=RenderTexture.active;float aspect=camera.aspect;var rt=new RenderTexture(width,height,24);var image=new Texture2D(width,height,TextureFormat.RGB24,false);
            try{camera.targetTexture=rt;camera.aspect=(float)width/height;camera.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes(Evidence+"/"+label+".png",image.EncodeToPNG());}
            finally{camera.targetTexture=old;camera.aspect=aspect;RenderTexture.active=active;Object.DestroyImmediate(rt);Object.DestroyImmediate(image);}
        }
        static void Shot(PlayerCombat p,string name)
        {
            if(NoCapture)return;
            string label=(SessionState.GetBool(Before,false)?"before-":"after-")+p.Style+"-"+name;
            Capture(Camera.main,label);
            var go=new GameObject("ParrySideDiagnostic",typeof(Camera));var c=go.GetComponent<Camera>();c.CopyFrom(Camera.main);c.transform.position=p.transform.position+p.transform.rotation*new Vector3(3,1.8f,3);c.transform.LookAt(p.transform.position+Vector3.up*1.05f);c.orthographic=true;c.orthographicSize=1.4f;
            Capture(c,label+"-side",800,900);Object.Destroy(go);
        }
        public static IEnumerator Gameplay()
        {
            var load=UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(Stage01Generator.ScenePath);while(!load.isDone)yield return null;for(int i=0;i<15;i++)yield return null;
            var p=Object.FindAnyObjectByType<PlayerCombat>();var parry=p.GetComponent<ParrySystem>();var rpg=p.GetComponent<PlayerRpg>();var rig=p.GetComponent<QuaterniusPresentation>();var anim=p.GetComponent<HumanoidAnimation>();
            var feedback=p.GetComponent<EncounterFeedback>();if(feedback!=null){var so=new SerializedObject(feedback);File.WriteAllText(Evidence+"/feedback-target.txt",so.FindProperty("visual").objectReferenceValue?.name??"null");}
            foreach(var enemy in Object.FindObjectsByType<TheHollowBelow.Enemies.EnemyBrain>())enemy.Health.TakeDamage(999);
            WeaponStylesSetup.Grant();var pad=InputSystem.AddDevice<Gamepad>();p.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad);
            string prefix=SessionState.GetBool(Before,false)?"before":"after";File.WriteAllText(Evidence+"/"+prefix+"-pose.tsv","style\tcase\tframe\tstate\tactive\tmotion\tmodelYaw\thand\tleftHand\tweaponForward\n");
            foreach(WeaponStyle style in Enum.GetValues(typeof(WeaponStyle)))
            {
                Stage04Checks.Position(p,new Vector3(0,.05f,5));int slot=Enumerable.Range(0,rpg.Inventory.Capacity).First(i=>rpg.Inventory[i].Item?.WeaponStyle?.presentation==style);Require(rpg.TryEquip(slot),"equip "+style);
                for(int i=0;i<20;i++)yield return null;
                foreach(string scenario in new[]{"idle-failure","walk-failure","aim-success"})
                {
                    p.ResetCombat();InputSystem.QueueDeltaStateEvent(pad.leftStick,scenario=="walk-failure"?new Vector2(.5f,.3f):Vector2.zero);InputSystem.QueueDeltaStateEvent(pad.rightStick,scenario=="aim-success"?Vector2.right:Vector2.zero);InputSystem.Update();
                    for(int i=0;i<12;i++)yield return null;Camera.main.GetComponent<IsometricCameraFollow>().SnapToTarget();Shot(p,scenario+"-entry");
                    int success=0,failure=0;Action onSuccess=()=>success++,onFailure=()=>failure++;parry.OnSucceeded+=onSuccess;parry.OnFailed+=onFailure;
                    Require(parry.TryParry(),"start "+style+scenario);Vector3 root=p.transform.position;Quaternion facing=p.transform.rotation;
                    var animator=rig.model.GetComponent<Animator>();var foot=animator.GetBoneTransform(HumanBodyBones.LeftFoot);Vector3 support=foot.position;
                    for(int f=0;f<40;f++)
                    {
                        yield return null;
                        if(scenario=="aim-success"&&f==6)
                        {
                            var target=new GameObject("ParryProbe",typeof(Health));target.transform.position=p.transform.position+p.transform.forward*1.5f;
                            Require(parry.TryIntercept(new IncomingHit(target.GetComponent<Health>(),1,true)),"success contact");Object.Destroy(target);
                        }
                        if(f==2||f==7||f==16||f==32)Shot(p,scenario+"-"+new[]{"anticipation","contact","recovery","return"}[f==2?0:f==7?1:f==16?2:3]);
                        var bones=p.GetComponent<HumanoidPolish>();File.AppendAllText(Evidence+"/"+prefix+"-pose.tsv",$"{style}\t{scenario}\t{f}\t{p.State}\t{parry.IsActive}\t{anim.Motion}\t{rig.model.localEulerAngles.y}\t{bones.rightHand.position}\t{bones.leftHand.position}\t{rig.sword.forward}\n");
                        if(p.State==CombatState.Parrying){Require(Vector3.Distance(root,p.transform.position)<.02f,"movement lock");Require(Quaternion.Angle(facing,p.transform.rotation)<.1f,"facing lock");}
                        if(!SessionState.GetBool(Before,false)&&p.State==CombatState.Parrying&&f>0)
                        {
                            Require(anim.OwnsSkeleton&&anim.Motion=="Sword_Block","single graph ownership");Require(Quaternion.Angle(rig.model.localRotation,Quaternion.identity)<.1f,"no model axis flip");
                            Require(Vector3.Distance(support,foot.position)<.025f,"stable support foot");
                            if(f==8)
                            {
                                rig.Apply();Vector3 hand=bones.rightHand.position;Quaternion wrist=bones.rightHand.rotation;rig.Apply();rig.Apply();
                                Require(Vector3.Distance(hand,bones.rightHand.position)<.0001f&&Quaternion.Angle(wrist,bones.rightHand.rotation)<.1f,"idempotent pose correction");
                            }
                        }
                    }
                    Require(success==(scenario=="aim-success"?1:0)&&failure==(scenario=="aim-success"?0:1),"unchanged event outcomes");Require(p.State==CombatState.Normal,"recovery releases");
                    // Pause interruption has its own check; interrupting at f8 would
                    // intentionally suppress the failure event this scenario measures.
                    Require(parry.TryParry() || parry.CooldownRemaining>0,"defense readiness remains bounded");
                    Time.timeScale=0;for(int j=0;j<4;j++)yield return null;
                    Require(!parry.IsActive&&!parry.IsGuarding,"pause cancels defensive authority");Time.timeScale=1;
                    parry.OnSucceeded-=onSuccess;parry.OnFailed-=onFailure;
                }
            }
            InputSystem.RemoveDevice(pad);Debug.Log((NoCapture?"HOLLOW_PARRY_PRESENTATION_ASSERTIONS_OK captures=skipped":"HOLLOW_PARRY_PRESENTATION_CAPTURE_OK")+" baseline="+SessionState.GetBool(Before,false));
        }
    }
}
