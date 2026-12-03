using System;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

namespace TheHollowBelow.Editor
{
    public static class EnemyVarietySetup
    {
        public const string Root="Assets/_Project/Art/EnemyVariety";
        public const string Prefabs="Assets/_Project/Prefabs/Enemies/Variety";
        public const string Evidence="D:/HollowMonster12C3/Evidence";
        const string K="KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/";
        const string C="Creatures_FBX/Creatures/";
        const string U="Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/";
        public static readonly string[] Scenes={Stage01Generator.ScenePath,Stage02Generator.ScenePath,Stage03Generator.ScenePath,Stage04Generator.ScenePath,Stage05Generator.ScenePath};
        public static int Gate=>int.Parse(Environment.GetCommandLineArgs().SkipWhile(x=>x!="-hollowGate").Skip(1).First());
        static string Import(string source)
        {
            string dest=Root+"/"+Path.GetFileName(source);
            if(!File.Exists(dest))File.Copy("D:/THEHOLLOWmonster/"+source,dest);
            AssetDatabase.ImportAsset(dest,ImportAssetOptions.ForceSynchronousImport);
            File.AppendAllText(Evidence+"/imports.tsv",source+"\t"+dest+"\n");
            if(dest.EndsWith(".fbx"))
            {
                var m=(ModelImporter)AssetImporter.GetAtPath(dest);m.animationType=ModelImporterAnimationType.Generic;m.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
                m.preserveHierarchy=true;m.optimizeGameObjects=false;m.importCameras=m.importLights=false;m.addCollider=false;m.materialImportMode=ModelImporterMaterialImportMode.None;
                m.animationCompression=ModelImporterAnimationCompression.Off;var clips=m.defaultClipAnimations;
                foreach(var c in clips){c.events=Array.Empty<AnimationEvent>();c.lockRootPositionXZ=c.lockRootHeightY=c.lockRootRotation=true;c.keepOriginalPositionXZ=c.keepOriginalPositionY=c.keepOriginalOrientation=true;}
                m.clipAnimations=clips;m.SaveAndReimport();
            }
            if(dest.EndsWith(".png")){var t=(TextureImporter)AssetImporter.GetAtPath(dest);t.maxTextureSize=1024;t.SaveAndReimport();}
            return dest;
        }
        static AnimationClip Clip(string path,string name)=>AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Single(c=>c.name==name);
        static void Set(UnityEngine.Object o,string field,object value)
        {
            var s=new SerializedObject(o);var p=s.FindProperty(field);
            if(value is int i)p.intValue=i;else if(value is float f)p.floatValue=f;else p.objectReferenceValue=(UnityEngine.Object)value;
            s.ApplyModifiedPropertiesWithoutUndo();
        }
        static GameObject Model(string path,Transform parent)
        {var g=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));PrefabUtility.UnpackPrefabInstance(g,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);g.transform.SetParent(parent,false);return g;}
        static Transform Bone(GameObject g,string name)=>g.GetComponentsInChildren<Transform>().Single(t=>t.name==name);
        static void Paint(GameObject g,Material m){foreach(var r in g.GetComponentsInChildren<Renderer>())r.sharedMaterials=r.sharedMaterials.Select(_=>m).ToArray();}
        static GameObject Base(string name,string template,int kind,int hp,int defense,int power,float speed,float windup,float recovery,float range)
        {
            var g=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Enemies/"+template+".prefab"));g.name=name;
            var b=g.GetComponent<EnemyBrain>();Set(b,"kind",kind);Set(b,"attackPower",power);Set(b,"speed",speed);Set(b,"windup",windup);Set(b,"recovery",recovery);Set(b,"attackRange",range);
            Set(b,"detectionRadius",6f);Set(b,"loseDistance",8f);Set(b,"loseDelay",1f);
            Set(g.GetComponent<Health>(),"maxHP",hp);Set(g.GetComponent<Health>(),"defense",defense);
            return g;
        }
        static void Replace(GameObject g,string path,EnemyVisualAdapter.Presentation presentation,float height,bool floating,Material material,AnimationClip idle,AnimationClip walk,AnimationClip hit,AnimationClip death,AnimationClip attack)
        {
            var v=g.GetComponent<EnemyVisualAdapter>();UnityEngine.Object.DestroyImmediate(v.pivot.gameObject);
            var pivot=new GameObject("MonsterPresentation").transform;pivot.SetParent(g.transform,false);var m=Model(path,pivot);Paint(m,material);
            idle.SampleAnimation(m,0);var rs=m.GetComponentsInChildren<Renderer>();var bounds=rs[0].bounds;foreach(var r in rs.Skip(1))bounds.Encapsulate(r.bounds);
            float scale=height/bounds.size.y;m.transform.localScale*=scale;m.transform.localPosition=new Vector3(-bounds.center.x*scale,-bounds.min.y*scale+(floating?.65f:0),-bounds.center.z*scale);
            v.pivot=pivot;v.animator=m.GetComponent<Animator>();v.presentation=presentation;v.idle=idle;v.locomotion=walk;v.hit=hit;v.death=death;v.attackClip=attack;v.attackBone=null;
            Set(g.GetComponent<EncounterFeedback>(),"visual",pivot);
        }
        static void Save(GameObject g)
        {PrefabUtility.SaveAsPrefabAsset(g,Prefabs+"/"+g.name+".prefab");UnityEngine.Object.DestroyImmediate(g);}
        static Material Mat(string name)=>AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Monsters/"+name+"/"+name+"_Weathered.mat");
        static void Skeletons()
        {
            var g=Base("SkeletonArcher","LostSkeleton",2,28,1,7,2f,1.2f,1.7f,6f);var old=g.GetComponent<EnemyVisualAdapter>();
            var idle=old.idle;var walk=old.locomotion;var hit=old.hit;var death=old.death;
            Replace(g,Import(K+"characters/fbx/Skeleton_Rogue.fbx"),EnemyVisualAdapter.Presentation.Skeleton,1.6f,false,Mat("LostSkeleton"),idle,walk,hit,death,null);
            var v=g.GetComponent<EnemyVisualAdapter>();var model=v.animator.gameObject;
            var cross=Model(Import(K+"assets/fbx(unity)/Skeleton_Crossbow.fbx"),Bone(model,"handslot.r"));Paint(cross,Mat("LostSkeleton"));foreach(var a in cross.GetComponentsInChildren<Animator>())UnityEngine.Object.DestroyImmediate(a);
            v.attackBone=Bone(model,"upperarm.r");Save(g);
            g=Base("SkeletonKnight","LostSkeleton",0,65,4,14,1.6f,1.1f,1.6f,1.9f);v=g.GetComponent<EnemyVisualAdapter>();
            var shield=Model(Import(K+"assets/fbx(unity)/Skeleton_Shield_Large_A.fbx"),Bone(v.animator.gameObject,"handslot.l"));Paint(shield,Mat("LostSkeleton"));foreach(var a in shield.GetComponentsInChildren<Animator>())UnityEngine.Object.DestroyImmediate(a);Save(g);
        }
        static void Spider()
        {
            string model=Import(C+"Insectoids/Models/Spider.fbx");string[] names={"Idle","Walk","Bite","Hit","Death"};
            var clips=names.Select(n=>AssetDatabase.LoadAllAssetsAtPath(Import(C+"Insectoids/Models/Anims/Spider@"+n+".fbx")).OfType<AnimationClip>().Single(c=>!c.name.StartsWith("__"))).ToArray();
            var mat=new Material(Mat("MireCrawler"));mat.name="Spider";mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Import(C+"Insectoids/Textures/T_Spider.png")));AssetDatabase.CreateAsset(mat,Root+"/Spider.mat");
            var g=Base("GiantSpider","LostSkeleton",0,38,1,10,2.2f,.9f,1.5f,1.65f);
            Replace(g,model,EnemyVisualAdapter.Presentation.Skeleton,.65f,false,mat,clips[0],clips[1],clips[3],clips[4],clips[2]);Save(g);
        }
        static void Flying(string name,string modelName,int kind,int hp,int def,int power,float speed,float windup,float recovery,float range,float height,bool melee)
        {
            string path=Import(U+"Flying/FBX/"+modelName+".fbx");var g=Base(name,"ArcaneWisp",kind,hp,def,power,speed,windup,recovery,range);
            Replace(g,path,EnemyVisualAdapter.Presentation.Ghost,height,true,Mat("ArcaneWisp"),Clip(path,"CharacterArmature|Flying_Idle"),Clip(path,"CharacterArmature|Fast_Flying"),Clip(path,"CharacterArmature|HitReact"),Clip(path,"CharacterArmature|Death"),melee?Clip(path,"CharacterArmature|Headbutt"):null);Save(g);
        }
        static void Knight()
        {
            EditorSceneManager.OpenScene(Stage04Generator.ScenePath);var boss=UnityEngine.Object.FindAnyObjectByType<LastWarden>();var source=boss.GetComponent<EnemyVisualAdapter>();
            var g=Base("CorruptedKnight","LostSkeleton",0,60,3,13,1.8f,1f,1.6f,2f);var v=g.GetComponent<EnemyVisualAdapter>();UnityEngine.Object.DestroyImmediate(v.pivot.gameObject);
            v.pivot=UnityEngine.Object.Instantiate(source.pivot,g.transform,false);v.pivot.localScale=Vector3.one*.8f;v.animator=v.pivot.GetComponentInChildren<Animator>();
            v.presentation=EnemyVisualAdapter.Presentation.Knight;v.idle=source.idle;v.locomotion=source.locomotion;v.hit=null;v.death=source.death;v.attackClip=null;v.attackBone=Bone(v.animator.gameObject,"UpperArm.R");Set(g.GetComponent<EncounterFeedback>(),"visual",v.pivot);Save(g);
        }
        static void Horror()
        {
            string path=Import(U+"Big/FBX/BlueDemon.fbx");var g=Base("AbyssalHorror","LostSkeleton",0,80,3,16,1.5f,1.3f,1.8f,2.1f);
            Replace(g,path,EnemyVisualAdapter.Presentation.Demon,1.8f,false,Mat("Unremembered"),Clip(path,"CharacterArmature|Idle"),Clip(path,"CharacterArmature|Walk"),Clip(path,"CharacterArmature|HitReact"),Clip(path,"CharacterArmature|Death"),Clip(path,"CharacterArmature|Punch"));Save(g);
        }
        public static void Install()
        {
            Directory.CreateDirectory(Root);Directory.CreateDirectory(Prefabs);Directory.CreateDirectory(Evidence);AssetDatabase.Refresh();int gate=Gate;
            if(gate==1)Skeletons();if(gate==2)Spider();if(gate==3){Flying("CursedSpirit","Ghost",2,32,1,9,3.2f,.65f,1.8f,5.5f,.9f,false);Flying("ArcaneGuardian","Goleling",0,65,4,14,1.4f,1.15f,1.6f,2f,1f,true);}
            if(gate==4)Knight();if(gate==5){Flying("HollowShade","Ghost",0,30,0,11,3.6f,.55f,1.6f,1.6f,.75f,true);Horror();}
            EditorSceneManager.OpenScene(Scenes[gate-1]);var pop=UnityEngine.Object.FindAnyObjectByType<DungeonPopulation>();
            if(pop==null)pop=new GameObject("DungeonPopulation12C3").AddComponent<DungeonPopulation>();pop.arenaBoundary=gate>=4?18:1000;
            string[] roles;Vector3[] points;int[] groups;
            if(gate==1){roles=new[]{"SkeletonKnight","SkeletonArcher","SkeletonKnight","SkeletonArcher","SkeletonKnight","SkeletonArcher"};points=new[]{P(0,17),P(3,23),P(-6,39),P(3,41),P(24,35),P(30,39)};groups=new[]{0,0,1,1,2,2};}
            else if(gate==2){roles=Enumerable.Repeat("GiantSpider",6).ToArray();points=new[]{P(0,16),P(3,24),P(-6,38),P(3,32),P(12,38),P(15,46)};groups=new[]{0,0,1,1,2,2};}
            else if(gate==3){roles=new[]{"CursedSpirit","ArcaneGuardian","CursedSpirit","ArcaneGuardian","CursedSpirit","ArcaneGuardian"};points=new[]{P(2,15),P(5,26),P(-5,35),P(8,43),P(-2,55),P(5,65)};groups=new[]{0,0,1,1,2,2};}
            else if(gate==4){roles=new[]{"CorruptedKnight","CorruptedKnight"};points=new[]{P(-2,12),P(2,15)};groups=new[]{0,0};pop.activeBudget=2;pop.activationDistance=7;}
            else {roles=new[]{"HollowShade","AbyssalHorror","HollowShade"};points=new[]{P(-2,10),P(2,13),P(-1,16)};groups=new[]{0,0,0};pop.activeBudget=2;pop.activationDistance=7;}
            pop.residents=points.Select((p,i)=>new DungeonPopulation.Resident{role=roles[i],prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+"/"+roles[i]+".prefab").GetComponent<EnemyBrain>(),position=p,group=groups[i],patrolOffset=i%2==0?Vector3.forward:Vector3.zero}).ToArray();
            EditorSceneManager.SaveScene(pop.gameObject.scene);AssetDatabase.SaveAssets();EnemyVarietyChecks.ValidateScene(gate);Debug.Log("HOLLOW_VARIETY_INSTALLED stage="+gate);EditorApplication.Exit(0);
        }
        static Vector3 P(float x,float z)=>new Vector3(x,.05f,z);
    }
}
