using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Stage;
using UnityEngine;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static partial class FiveRegionChecks
    {
        public static void RunVisual19()=>Begin("visual19");
        static void Capture19(string name)
        {
            Directory.CreateDirectory(Evidence);var camera=world.gameplayCamera;var old=camera.targetTexture;var active=RenderTexture.active;
            foreach(var r in Object.FindObjectsByType<MeshRenderer>().Where(r=>r.name=="Ground phase sigil"||r.name=="Ground strike warning"||r.name=="InlaidSigil19"))
            {
                if(!r.enabled)continue;
                var m=r.sharedMaterial;var b=r.bounds;var mesh=r.GetComponent<MeshFilter>().sharedMesh;
                File.AppendAllText(Evidence+"/visual-diagnostics.txt",name+" "+r.name+" pos="+r.transform.position.ToString("F3")+" scale="+r.transform.lossyScale+" bounds="+b+" off="+r.forceRenderingOff+" mat="+m.name+" shader="+m.shader.name+" texture="+(m.mainTexture!=null?m.mainTexture.name:"none")+" vertices="+mesh.vertexCount+" camera="+camera.WorldToViewportPoint(b.center)+"\n");
            }
            var rt=RenderTexture.GetTemporary(1280,720,24);var image=new Texture2D(1280,720,TextureFormat.RGB24,false);
            try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,1280,720),0,0);image.Apply();File.WriteAllBytes(Evidence+"/"+name+".png",image.EncodeToPNG());}
            finally{camera.targetTexture=old;RenderTexture.active=active;RenderTexture.ReleaseTemporary(rt);Object.Destroy(image);}
        }
        static IEnumerator Visual19Tests()
        {
            var hp=world.player.GetComponent<Health>();hp.GrantInvulnerability(2000);
            var regions=new[]{world.First.Region,world.Second.Region,world.Third.Region,world.Fourth.Region,world.Fifth.Region};
            foreach(var region in regions)
            {
                region.Enter();var gate=region.GetComponentInChildren<StageGate>(true);Require(gate!=null,"19 gate exists "+region.Id);
                var left=Field<Transform>(gate,"leftLeaf");var right=Field<Transform>(gate,"rightLeaf");Require(left!=null&&right!=null,"19 authored hinges "+region.Id);
                var barrier=Field<Collider>(gate,"barrier");var obstacle=Field<UnityEngine.AI.NavMeshObstacle>(gate,"obstacle");var saved=gate.CaptureWorldState();
                gate.ResetGate();Place(gate.transform.position+new Vector3(0,.05f,-4));yield return Wait(5);
                Require(!gate.IsOpen&&barrier.enabled&&obstacle.enabled,"19 closed barrier "+region.Id);
                var lp=left.position;var rp=right.position;var original=Field<Transform>(gate,"visual");Require(original.GetComponentsInChildren<Renderer>(true).All(r=>!r.enabled),"19 no floating legacy bars");
                Capture19(region.Id+"-gate-closed");gate.Open();yield return Wait(30);
                Require(!gate.IsOpen&&barrier.enabled&&left.localEulerAngles.y>1,"19 opening respects blocker timing");
                world.hud.SetPaused(true);var rotation=left.rotation;yield return Wait(5);Require(Quaternion.Angle(rotation,left.rotation)<.001f,"19 paused gate motion");world.hud.SetPaused(false);
                yield return Wait(75);Require(gate.IsOpen&&!barrier.enabled&&!obstacle.enabled,"19 gate clears after animation");
                Require(Vector3.Distance(lp,left.position)<.001f&&Vector3.Distance(rp,right.position)<.001f,"19 hinges remain grounded");
                Require(left.GetComponentsInChildren<Renderer>().All(r=>r.enabled&&!r.forceRenderingOff),"19 leaves remain visible");Capture19(region.Id+"-gate-open");
                gate.RestoreWorldState(false);Require(barrier.enabled&&Quaternion.Angle(left.localRotation,Quaternion.identity)<.001f,"19 checkpoint closes gate");gate.RestoreWorldState(true);Require(gate.IsOpen&&!barrier.enabled,"19 checkpoint opens gate");gate.RestoreWorldState(saved);
                Pass("19-"+region.Id+"-gate-grounding-open-pause-restore");
                foreach(float z in new[]{12f,30f,42f})
                {
                    Place(region.transform.position+new Vector3(0,.05f,z));yield return Wait(5);
                    Capture19(region.Id+"-environment-"+z);
                }
            }
            foreach(var region in new[]{world.Fourth.Region,world.Fifth.Region})
            {
                region.Enter();var boss=region.GetComponentInChildren<LastWarden>();boss.ResetEncounter();Place(boss.transform.position+Vector3.back*2);hp.GrantInvulnerability(2000);
                var fx=boss.GetComponent<BossSkillPresentation>();Require(fx!=null,"19 boss visual owner");
                var legacy=Field<GameObject>(boss,"lastStandRune");Require(legacy.GetComponentsInChildren<Renderer>(true).All(r=>!r.enabled),"19 legacy phase block suppressed");
                var observed=new bool[3];int frames=0;
                while(observed.Any(v=>!v)&&frames++<1800)
                {
                    if(boss.State==EnemyState.Windup&&!observed[boss.StrikeIndex])
                    {
                        yield return Wait(3);var warning=boss.transform.Find("Ground strike warning").GetComponent<MeshRenderer>();Require(warning.enabled,"19 live ground warning");
                        Require(Mathf.Abs(warning.bounds.center.y-boss.transform.position.y-.12f)<.01f,"19 warning lies above floor surface");
                        Require(warning.GetComponent<MeshFilter>().sharedMesh.vertexCount==130,"19 bounded curved mesh");
                        Capture19(region.Id+"-skill-"+boss.StrikeIndex);observed[boss.StrikeIndex]=true;
                    }
                    yield return null;
                }
                Require(observed.All(v=>v),"19 all three authored strikes presented");
                boss.Health.TakeDamage(boss.Health.MaxHP/2);yield return Wait(20);Require(boss.Phase==2&&boss.transform.Find("Ground phase sigil").GetComponent<Renderer>().enabled,"19 phase rune");Capture19(region.Id+"-phase-rune");
                boss.ResetEncounter();yield return Wait(1);Require(!boss.transform.Find("Ground strike warning").GetComponent<Renderer>().enabled&&!boss.transform.Find("Ground phase sigil").GetComponent<Renderer>().enabled,"19 reset clears effects");
                Require(boss.GetComponentsInChildren<Collider>().Length==1,"19 no VFX colliders");Pass("19-"+region.Id+"-three-skills-phase-reset");
            }
            Require(Object.FindObjectsByType<Light>().Count(l=>l.shadows!=UnityEngine.LightShadows.None)==1,"19 single shadow light budget");
            foreach(var r in Object.FindObjectsByType<Renderer>())foreach(var m in r.sharedMaterials)Require(m!=null&&m.shader.isSupported,"19 supported materials");
            Ownership();Pass("19-shaders-light-budget-owner-preservation");
        }
    }
}
