using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.Player;
using TheHollowBelow.Enemies;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static class PresentationPolishChecks
    {
        public static string Evidence {get{var a=Environment.GetCommandLineArgs();int i=Array.IndexOf(a,"-hollowRun");return "Docs/Evidence/Phase15D/"+(i>=0?a[i+1]:"interactive");}}
        public static void Audit()
        {
            Directory.CreateDirectory(Evidence);
            var clips=new List<string>{"path\tclip\tseconds\thuman\tevents\tbytes"};
            var models=new List<string>{"path\trig\tavatarValid\tavatarHuman\tsourceTakes\timportedTakes\tbones"};
            foreach(var path in AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/")&&p.EndsWith(".fbx",StringComparison.OrdinalIgnoreCase)))
            {
                var importer=AssetImporter.GetAtPath(path) as ModelImporter;
                var assets=AssetDatabase.LoadAllAssetsAtPath(path);var avatar=assets.OfType<Avatar>().FirstOrDefault();
                models.Add(path+"\t"+importer.animationType+"\t"+(avatar!=null&&avatar.isValid)+"\t"+(avatar!=null&&avatar.isHuman)+"\t"+string.Join("|",importer.defaultClipAnimations.Select(c=>c.name))+"\t"+string.Join("|",importer.clipAnimations.Select(c=>c.name))+"\t"+string.Join("|",importer.humanDescription.human.Select(h=>h.humanName+":"+h.boneName)));
                foreach(var c in assets.OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__preview__")))clips.Add(path+"\t"+c.name+"\t"+c.length+"\t"+c.humanMotion+"\t"+AnimationUtility.GetAnimationEvents(c).Length+"\t"+UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(c));
            }
            File.WriteAllLines(Evidence+"/clips.tsv",clips);File.WriteAllLines(Evidence+"/rigs.tsv",models);
            var audio=new List<string>{"path\tseconds\tchannels\tfrequency\tloadType\tbytes"};
            foreach(var g in AssetDatabase.FindAssets("t:AudioClip")){var p=AssetDatabase.GUIDToAssetPath(g);var c=AssetDatabase.LoadAssetAtPath<AudioClip>(p);audio.Add(p+"\t"+c.length+"\t"+c.channels+"\t"+c.frequency+"\t"+c.loadType+"\t"+UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(c));}
            File.WriteAllLines(Evidence+"/audio.tsv",audio);
            var materials=new List<string>{"path\tshader\tinstancing"};
            foreach(var g in AssetDatabase.FindAssets("t:Material")){var p=AssetDatabase.GUIDToAssetPath(g);var m=AssetDatabase.LoadAssetAtPath<Material>(p);materials.Add(p+"\t"+m.shader.name+"\t"+m.enableInstancing);}
            File.WriteAllLines(Evidence+"/materials.tsv",materials);
            var references=new List<string>{"asset\tcomponent\tdetail"};
            foreach(var p in AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/_Project/")&&(p.EndsWith(".prefab")||p.EndsWith(".unity"))))
            {
                GameObject[] roots;
                if(p.EndsWith(".unity"))roots=EditorSceneManager.OpenScene(p).GetRootGameObjects();
                else roots=new[]{AssetDatabase.LoadAssetAtPath<GameObject>(p)};
                foreach(var root in roots)
                {
                    foreach(var a in root.GetComponentsInChildren<Animator>(true))references.Add(p+"\tAnimator\t"+a.name+" avatar="+(a.avatar==null?"null":a.avatar.name+":"+a.avatar.isValid+":"+a.avatar.isHuman)+" controller="+(a.runtimeAnimatorController==null?"manual/none":a.runtimeAnimatorController.name)+" rootMotion="+a.applyRootMotion+" events="+a.fireEvents);
                    foreach(var a in root.GetComponentsInChildren<HumanoidAnimation>(true))references.Add(p+"\tHumanoidAnimation\tbase="+string.Join("|",a.clips.Select(c=>c==null?"MISSING":c.name))+" directional="+string.Join("|",a.directionalClips.Select(c=>c==null?"MISSING":c.name))+" parry="+(a.parryClip==null?"MISSING":a.parryClip.name));
                    foreach(var a in root.GetComponentsInChildren<EnemyVisualAdapter>(true))references.Add(p+"\tEnemyVisualAdapter\t"+a.name+" "+a.presentation+" idle="+a.idle+" locomotion="+a.locomotion+" hit="+a.hit+" death="+a.death+" attack="+a.attackClip+" attackBone="+a.attackBone);
                    foreach(var l in root.GetComponentsInChildren<Light>(true))references.Add(p+"\tLight\t"+l.name+" "+l.type+" intensity="+l.intensity+" shadows="+l.shadows+" color="+l.color);
                    foreach(var a in root.GetComponentsInChildren<AudioSource>(true))references.Add(p+"\tAudioSource\t"+a.name+" clip="+a.clip+" mixer="+a.outputAudioMixerGroup);
                    foreach(var a in root.GetComponentsInChildren<ParticleSystem>(true))references.Add(p+"\tParticleSystem\t"+a.name+" max="+a.main.maxParticles);
                }
            }
            File.WriteAllLines(Evidence+"/references.tsv",references);
            File.WriteAllLines(Evidence+"/configuration.txt",new[]{"pipeline="+UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline,"qualityPipeline="+QualitySettings.renderPipeline,"controllers="+AssetDatabase.FindAssets("t:RuntimeAnimatorController").Length,"mixers="+AssetDatabase.FindAssets("t:AudioMixerController").Length,"audioClips="+(audio.Count-1),"materials="+(materials.Count-1),"clips="+(clips.Count-1)});
            EditorSceneManager.OpenScene(FiveRegionSetup.Bootstrap);
            Debug.Log("HOLLOW_15D_ASSET_AUDIT_OK");
        }
    }
}
