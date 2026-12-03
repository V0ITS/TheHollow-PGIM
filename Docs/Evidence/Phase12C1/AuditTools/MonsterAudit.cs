using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public class MonsterAuditImporter : AssetPostprocessor
{
    void OnPreprocessModel()
    {
        if (!assetPath.StartsWith("Assets/Sources/")) return;
        var m = (ModelImporter)assetImporter;
        m.animationType = ModelImporterAnimationType.Generic;
        m.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        m.isReadable = true;
        m.importAnimation = true;
        m.preserveHierarchy = true;
        m.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
    }
}

public static class MonsterAudit
{
    static string Out = "D:/HollowMonsterAudit12C1/Evidence";
    [Serializable] public class Report { public List<Model> models = new List<Model>(); public List<Tex> textures = new List<Tex>(); public List<Probe> probes = new List<Probe>(); }
    [Serializable] public class Model { public string path, rig, rootMotionNode; public bool avatarValid, humanoid; public int vertices, triangles, renderers, materialSlots, bones; public string size; public string[] hierarchy, bonePaths, shaders; public List<Clip> clips = new List<Clip>(); }
    [Serializable] public class Clip { public string name; public float seconds, fps; public bool loop, humanMotion; public int curves, events; public string[] eventNames, animatedPaths; }
    [Serializable] public class Tex { public string path; public int width,height; }
    [Serializable] public class Probe { public string model, clipSource, clip; public int missingPaths, animatedPaths; public string[] missing; public float meshPoseDelta, rootDisplacement, motionDisplacement; public string capture; }
    static string Rel(Transform t,Transform root) { return AnimationUtility.CalculateTransformPath(t,root); }
    public static void Run()
    {
        try
        {
            Directory.CreateDirectory(Out + "/Captures");
            GraphicsSettings.defaultRenderPipeline = null; QualitySettings.renderPipeline = null;
            var report = new Report();
            var paths = AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/Sources/") && p.EndsWith(".fbx",StringComparison.OrdinalIgnoreCase)).OrderBy(p=>p).ToArray();
            foreach(var path in paths) {var importer=(ModelImporter)AssetImporter.GetAtPath(path);if(!importer.preserveHierarchy || importer.avatarSetup!=ModelImporterAvatarSetup.CreateFromThisModel) {importer.preserveHierarchy=true;importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;importer.SaveAndReimport();}}
            foreach (var path in paths)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (!prefab) throw new Exception("Missing FBX " + path);
                var imp = (ModelImporter)AssetImporter.GetAtPath(path);
                var rs = prefab.GetComponentsInChildren<Renderer>(true);
                var skins = prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                var meshes = skins.Select(s=>s.sharedMesh).Concat(prefab.GetComponentsInChildren<MeshFilter>(true).Select(f=>f.sharedMesh)).Where(m=>m).Distinct().ToArray();
                var avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
                var model = new Model { path=path,rig=imp.animationType.ToString(),rootMotionNode=imp.motionNodeName,avatarValid=avatar && avatar.isValid,humanoid=avatar && avatar.isHuman,
                    vertices=meshes.Sum(m=>m.vertexCount),triangles=meshes.Sum(m=>m.triangles.Length/3), renderers=rs.Length,materialSlots=rs.Sum(r=>r.sharedMaterials.Length),
                    bonePaths=skins.SelectMany(s=>s.bones).Where(b=>b).Select(b=>Rel(b,prefab.transform)).Distinct().OrderBy(x=>x).ToArray(),
                    hierarchy=prefab.GetComponentsInChildren<Transform>(true).Select(t=>Rel(t,prefab.transform)).ToArray(),
                    shaders=rs.SelectMany(r=>r.sharedMaterials).Where(m=>m).Select(m=>m.shader ? m.shader.name : "MISSING").Distinct().ToArray() };
                model.bones=model.bonePaths.Length;
                var instance=UnityEngine.Object.Instantiate(prefab);
                model.size=BoundsOf(instance).size.ToString("F3"); UnityEngine.Object.DestroyImmediate(instance);
                foreach(var clip in Clips(path))
                {
                    var bs=AnimationUtility.GetCurveBindings(clip);
                    model.clips.Add(new Clip {name=clip.name,seconds=clip.length,fps=clip.frameRate,loop=clip.isLooping,humanMotion=clip.humanMotion,curves=bs.Length,
                        events=clip.events.Length,eventNames=clip.events.Select(e=>e.functionName).ToArray(),animatedPaths=bs.Select(b=>b.path).Distinct().ToArray()});
                }
                report.models.Add(model);
            }
            foreach(var path in AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/Sources/") && p.EndsWith(".png")))
            { var t=AssetDatabase.LoadAssetAtPath<Texture2D>(path); if(t) report.textures.Add(new Tex{path=path,width=t.width,height=t.height}); }
            File.WriteAllText(Out+"/unity-inventory.json",JsonUtility.ToJson(report,true));
            var targets=report.models.Where(m=>m.triangles>0 && (m.path.Contains("/characters/fbx/") || m.path.EndsWith("KnightCharacter.fbx") ||
                m.path.Contains("/Flying/FBX/") && new[]{"Ghost","Ghost_Skull","Goleling","Goleling_Evolved","Demon"}.Contains(Path.GetFileNameWithoutExtension(m.path)) ||
                m.path.Contains("/Big/FBX/") && new[]{"Demon","BlueDemon","Orc_Skull"}.Contains(Path.GetFileNameWithoutExtension(m.path)) ||
                m.path.Contains("/Models/") && new[]{"Leech","Spider","Centipede","Broodmother","Ooze","Hydra","Dragon","ZombieWolf"}.Contains(Path.GetFileNameWithoutExtension(m.path)))).ToArray();
            foreach(var model in targets)
            {
                var sources=new List<string>{model.path};
                string name=Path.GetFileNameWithoutExtension(model.path);
                if(model.path.Contains("/characters/fbx/")) sources.AddRange(paths.Where(p=>p.Contains("/Animations/fbx/")));
                if(model.path.Contains("/Models/")) sources.AddRange(paths.Where(p=>p.StartsWith(Path.GetDirectoryName(model.path).Replace('\\','/')+"/Anims/"+name+"@")));
                bool captured=false;
                foreach(var src in sources.Distinct()) foreach(var clip in Clips(src))
                {
                    var go=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(model.path));
                    var anim=go.GetComponent<Animator>(); if(anim) {anim.applyRootMotion=false;anim.enabled=false;}
                    var bindings=AnimationUtility.GetCurveBindings(clip).Select(b=>b.path).Distinct().ToArray();
                    var missing=bindings.Where(b=>b.Length>0 && !go.transform.Find(b)).ToArray();
                    var motion=go.GetComponentsInChildren<Transform>().FirstOrDefault(t=>t.name=="Motion");
                    clip.SampleAnimation(go,0); var first=Vertices(go);var root=go.transform.position;var mp=motion?motion.localPosition:Vector3.zero;
                    clip.SampleAnimation(go,clip.length*.51f);var second=Vertices(go);
                    float delta=0;for(int i=0;i<Math.Min(first.Length,second.Length);i++)delta=Mathf.Max(delta,Vector3.Distance(first[i],second[i]));
                    clip.SampleAnimation(go,Mathf.Max(0,clip.length-1/clip.frameRate));
                    var p=new Probe{model=model.path,clipSource=src,clip=clip.name,missingPaths=missing.Length,animatedPaths=bindings.Length,missing=missing,meshPoseDelta=delta,
                        rootDisplacement=Vector3.Distance(root,go.transform.position),motionDisplacement=motion?Vector3.Distance(mp,motion.localPosition):0};
                    bool useful=clip.name.IndexOf("idle",StringComparison.OrdinalIgnoreCase)>=0 || clip.name.IndexOf("attack",StringComparison.OrdinalIgnoreCase)>=0 || clip.name.IndexOf("lunge",StringComparison.OrdinalIgnoreCase)>=0 || clip.name.IndexOf("bite",StringComparison.OrdinalIgnoreCase)>=0;
                    if(useful || !captured)
                    {
                        p.capture="Captures/"+Safe(model.path.Contains("/Big/")?"Big_"+name:model.path.Contains("/Flying/")?"Flying_"+name:name)+"_"+Safe(clip.name)+".png";
                        Capture(go,clip,Out+"/"+p.capture);captured=true;
                    }
                    report.probes.Add(p);UnityEngine.Object.DestroyImmediate(go);
                }
                File.WriteAllText(Out+"/unity-inventory.json",JsonUtility.ToJson(report,true));
            }
            Debug.Log("HOLLOW_MONSTER_AUDIT_OK models="+report.models.Count+" probes="+report.probes.Count);
            EditorApplication.Exit(0);
        }
        catch(Exception e) {Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static AnimationClip[] Clips(string p) {return AssetDatabase.LoadAllAssetsAtPath(p).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__preview__")).ToArray();}
    static string Safe(string s) {return string.Concat(s.Select(c=>char.IsLetterOrDigit(c)||c=='_'||c=='-'?c:'_'));}
    static Vector3[] Vertices(GameObject go)
    {
        var all=new List<Vector3>();
        foreach(var skin in go.GetComponentsInChildren<SkinnedMeshRenderer>()) {var m=Bake(skin);all.AddRange(m.vertices.Select(v=>skin.transform.TransformPoint(v)));UnityEngine.Object.DestroyImmediate(m);}
        return all.ToArray();
    }
    static Mesh Bake(SkinnedMeshRenderer skin)
    {
        var m=UnityEngine.Object.Instantiate(skin.sharedMesh);var vertices=m.vertices;var weights=m.boneWeights;var binds=m.bindposes;
        var matrices=skin.bones.Select((b,i)=>skin.transform.worldToLocalMatrix*b.localToWorldMatrix*binds[i]).ToArray();
        if(weights.Length==vertices.Length)for(int i=0;i<vertices.Length;i++) {var v=vertices[i];var b=weights[i];vertices[i]=matrices[b.boneIndex0].MultiplyPoint3x4(v)*b.weight0+matrices[b.boneIndex1].MultiplyPoint3x4(v)*b.weight1+matrices[b.boneIndex2].MultiplyPoint3x4(v)*b.weight2+matrices[b.boneIndex3].MultiplyPoint3x4(v)*b.weight3;}
        m.vertices=vertices;m.RecalculateBounds();m.RecalculateNormals();return m;
    }
    static Bounds BoundsOf(GameObject go)
    {
        var rs=go.GetComponentsInChildren<Renderer>();if(rs.Length==0)return new Bounds(Vector3.zero,Vector3.one);
        var b=rs[0].bounds;foreach(var r in rs.Skip(1))b.Encapsulate(r.bounds);return b;
    }
    static void Capture(GameObject go,AnimationClip clip,string path)
    {
        var preview=new PreviewRenderUtility();preview.camera.backgroundColor=new Color(.055f,.065f,.085f);preview.camera.clearFlags=CameraClearFlags.Color;
        preview.camera.fieldOfView=32;preview.camera.nearClipPlane=.01f;preview.camera.farClipPlane=1000;
        preview.lights[0].intensity=1.2f;preview.lights[0].transform.rotation=Quaternion.Euler(40,40,0);preview.lights[1].intensity=.7f;preview.ambientColor=Color.gray;
        var sheet=new Texture2D(1536,512,TextureFormat.RGB24,false);
        var materials=new List<Material>();
        for(int i=0;i<3;i++)
        {
            clip.SampleAnimation(go,clip.length*new[]{.02f,.35f,.65f}[i]);
            var rs=go.GetComponentsInChildren<Renderer>();var vs=Vertices(go);var bounds=vs.Length>0?new Bounds(vs[0],Vector3.zero):BoundsOf(go);foreach(var v in vs)bounds.Encapsulate(v);
            preview.camera.transform.position=bounds.center+new Vector3(1.2f,.65f,1.5f).normalized*Mathf.Max(.2f,bounds.size.magnitude)*2;
            preview.camera.transform.LookAt(bounds.center);preview.BeginPreview(new Rect(0,0,512,512),GUIStyle.none);
            preview.camera.backgroundColor=new Color(.12f,.14f,.18f);preview.camera.clearFlags=CameraClearFlags.Color;
            foreach(var r in rs)
            {
                Mesh mesh=null;bool baked=false;
                if(r is SkinnedMeshRenderer skin) {mesh=Bake(skin);baked=true;}
                else {var f=r.GetComponent<MeshFilter>();if(f)mesh=f.sharedMesh;}
                if(!mesh)continue;
                for(int sub=0;sub<mesh.subMeshCount;sub++)
                {
                    var mat=new Material(Shader.Find("Audit/Preview"));var src=r.sharedMaterials.ElementAtOrDefault(sub);
                    if(src) {if(src.HasProperty("_Color"))mat.color=src.color;if(src.HasProperty("_MainTex"))mat.mainTexture=src.mainTexture;}
                    if(mat.color.maxColorComponent<.2f)mat.color=new Color(.35f,.35f,.4f);
                    materials.Add(mat);preview.DrawMesh(mesh,r.localToWorldMatrix,mat,sub);
                }
                // Baked meshes remain alive through render, and are released with the preview scene.
                if(baked) tempMeshes.Add(mesh);
            }
            preview.Render(true);var rt=preview.EndPreview() as RenderTexture;var old=RenderTexture.active;RenderTexture.active=rt;
            sheet.ReadPixels(new Rect(0,0,512,512),i*512,0);RenderTexture.active=old;
            foreach(var m in tempMeshes)UnityEngine.Object.DestroyImmediate(m);tempMeshes.Clear();
        }
        sheet.Apply();File.WriteAllBytes(path,sheet.EncodeToPNG());UnityEngine.Object.DestroyImmediate(sheet);
        foreach(var mat in materials)UnityEngine.Object.DestroyImmediate(mat);preview.Cleanup();
    }
    static List<Mesh> tempMeshes=new List<Mesh>();
}
