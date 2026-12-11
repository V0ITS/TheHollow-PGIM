using UnityEngine;
using UnityEngine.Rendering;

namespace TheHollowBelow.Enemies
{
    // Bounded presentation only; the existing boss remains the sole hit/timing authority.
    [DefaultExecutionOrder(150)]
    [DisallowMultipleComponent]
    public sealed class BossSkillPresentation : MonoBehaviour
    {
        public Material warningMaterial, runeMaterial, sparkMaterial;
        public Color accent = new Color(.85f,.63f,.28f);
        private LastWarden boss;
        private Mesh warningMesh, impactMesh;
        private MeshRenderer warning, impact, rune;
        private ParticleSystem sparks;
        private EnemyState previous;
        private float impactUntil;
        private bool impactFired;
        private Vector3 impactOrigin;
        private Quaternion impactRotation;
        private readonly Vector3[] vertices = new Vector3[130];
        private readonly Vector2[] uv = new Vector2[130];
        private readonly int[] triangles = new int[384];
        private MaterialPropertyBlock block;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private void Awake()
        {
            boss=GetComponent<LastWarden>();block=new MaterialPropertyBlock();
            for(int i=0;i<64;i++){int k=i*6,j=i*2;triangles[k]=j;triangles[k+1]=j+1;triangles[k+2]=j+2;triangles[k+3]=j+1;triangles[k+4]=j+3;triangles[k+5]=j+2;}
            warning=Ring("Ground strike warning",out warningMesh);impact=Ring("Strike crescent and shockwave",out impactMesh);
            var obj=new GameObject("Ground phase sigil",typeof(MeshFilter),typeof(MeshRenderer));obj.transform.SetParent(transform,false);
            var mesh=new Mesh{name="Phase sigil plane"};mesh.vertices=new[]{new Vector3(-1,0,-1),new Vector3(-1,0,1),new Vector3(1,0,1),new Vector3(1,0,-1)};
            mesh.uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right};mesh.colors=new[]{Color.white,Color.white,Color.white,Color.white};mesh.triangles=new[]{0,1,2,0,2,3};mesh.RecalculateBounds();obj.GetComponent<MeshFilter>().sharedMesh=mesh;
            rune=obj.GetComponent<MeshRenderer>();rune.sharedMaterial=runeMaterial;SetupRenderer(rune);
            obj=new GameObject("Strike embers",typeof(ParticleSystem));obj.transform.SetParent(transform,false);sparks=obj.GetComponent<ParticleSystem>();sparks.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=sparks.main;main.playOnAwake=false;main.loop=false;main.maxParticles=36;main.startLifetime=new ParticleSystem.MinMaxCurve(.18f,.45f);main.startSpeed=new ParticleSystem.MinMaxCurve(.8f,2.1f);main.startSize=new ParticleSystem.MinMaxCurve(.035f,.1f);main.startColor=accent;main.gravityModifier=.4f;main.simulationSpace=ParticleSystemSimulationSpace.World;
            var emission=sparks.emission;emission.enabled=false;var shape=sparks.shape;shape.shapeType=ParticleSystemShapeType.Hemisphere;shape.radius=.3f;
            var color=sparks.colorOverLifetime;color.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(0,1)});color.color=gradient;
            var renderer=sparks.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=sparkMaterial;renderer.renderMode=ParticleSystemRenderMode.Billboard;renderer.shadowCastingMode=ShadowCastingMode.Off;
            Hide();
        }
        private void SetupRenderer(MeshRenderer r){r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;r.enabled=false;}
        private MeshRenderer Ring(string label,out Mesh mesh)
        {
            var obj=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));obj.transform.SetParent(transform,false);
            mesh=new Mesh{name=label};mesh.MarkDynamic();mesh.vertices=vertices;mesh.uv=uv;var colors=new Color[vertices.Length];for(int i=0;i<colors.Length;i++)colors[i]=Color.white;mesh.colors=colors;mesh.triangles=triangles;obj.GetComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=obj.GetComponent<MeshRenderer>();renderer.sharedMaterial=warningMaterial;SetupRenderer(renderer);return renderer;
        }
        private void Shape(Mesh mesh,float radius,float width,float arc)
        {
            for(int i=0;i<=64;i++)
            {
                float a=(-arc*.5f+arc*i/64)*Mathf.Deg2Rad;var d=new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));
                vertices[i*2]=d*Mathf.Max(0,radius-width);vertices[i*2+1]=d*radius;uv[i*2]=new Vector2(i/64f,0);uv[i*2+1]=new Vector2(i/64f,1);
            }
            mesh.vertices=vertices;mesh.uv=uv;mesh.RecalculateBounds();
        }
        private void Tint(Renderer r,Color color,float alpha){color.a=alpha;block.Clear();block.SetColor(BaseColor,color);r.SetPropertyBlock(block);}
        private void LateUpdate()
        {
            if(boss==null||!boss.Engaged||boss.Health.IsDead){Hide();previous=boss!=null?boss.State:EnemyState.Idle;return;}
            if(Time.timeScale<=0)return;
            var strike=boss.CurrentStrike;bool windup=boss.State==EnemyState.Windup,attack=boss.State==EnemyState.Attack;
            Color danger=strike.parryable?new Color(.35f,.8f,.88f):new Color(1,.29f,.12f);
            warning.enabled=windup||attack;
            if(warning.enabled)
            {
                float charge=attack?1:Mathf.Clamp01(1-boss.StateRemaining/strike.windup);
                warning.transform.localPosition=Vector3.up*.12f;warning.transform.localRotation=Quaternion.identity;
                Shape(warningMesh,strike.range,.12f+.16f*charge,strike.arc);Tint(warning,danger,.55f+.35f*charge);
            }
            // Impact flares when the blade actually connects, not at the start of the swing.
            if(!attack)impactFired=false;
            if(attack&&!impactFired&&boss.StrikeConnected)
            {
                impactFired=true;
                impactUntil=Time.time+.32f;impactOrigin=transform.position+Vector3.up*.14f;impactRotation=transform.rotation;
                sparks.transform.position=transform.position+transform.forward*(strike.arc>=359?0:strike.range*.65f)+Vector3.up*.15f;
                var main=sparks.main;main.startColor=strike.parryable?accent:danger;sparks.Emit(strike.arc>=359?28:16);
            }
            impact.enabled=Time.time<impactUntil&&(attack||boss.State==EnemyState.Recovery);
            if(impact.enabled)
            {
                float t=1-(impactUntil-Time.time)/.32f;impact.transform.SetPositionAndRotation(impactOrigin,impactRotation);
                Shape(impactMesh,strike.range*Mathf.Lerp(.55f,1,t),Mathf.Lerp(.32f,.025f,t),strike.arc);Tint(impact,strike.parryable?accent:danger,(1-t)*.85f);
            }
            rune.enabled=boss.Phase==2||boss.IsTransitioning;
            if(rune.enabled){rune.transform.localPosition=Vector3.up*.1f;rune.transform.localScale=Vector3.one*(boss.IsTransitioning?1.1f:.75f);rune.transform.localRotation=Quaternion.Euler(0,Time.time*8,0);Tint(rune,accent,.5f+.1f*Mathf.Sin(Time.time*2));}
            previous=boss.State;
        }
        private void Hide(){if(warning!=null)warning.enabled=false;if(impact!=null)impact.enabled=false;if(rune!=null)rune.enabled=false;impactUntil=0;if(sparks!=null)sparks.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);}
        private void OnDisable(){Hide();previous=EnemyState.Idle;}
        private void OnDestroy(){if(warningMesh!=null)Destroy(warningMesh);if(impactMesh!=null)Destroy(impactMesh);if(rune!=null)Destroy(rune.GetComponent<MeshFilter>().sharedMesh);}
    }
}
