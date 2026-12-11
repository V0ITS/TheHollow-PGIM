using TheHollowBelow.Combat;
using UnityEngine;

namespace TheHollowBelow.Player
{
    // Presentation-only replacement. Original meshes remain available when disabled.
    [DefaultExecutionOrder(150), DisallowMultipleComponent]
    public sealed class WeaponVisualPolish : MonoBehaviour
    {
        public Transform[] anchors;
        public Material effectMaterial;
        private Transform[,] weapons;
        private Renderer[][] originals;
        private Renderer[] legacyWeapons;
        private Renderer parryGuard;
        private bool parryGuardEnabled;
        private PlayerCombat combat;
        private Health health;
        private QuaterniusPresentation rig;
        private EthanVisualAnimator pose;
        private HumanoidAnimation humanoid;
        private ParrySystem defense;
        private LineRenderer arc;
        private readonly LineRenderer[] sparks = new LineRenderer[8];
        private readonly float[] sparkUntil = new float[8];
        private readonly Vector3[] sparkOrigins = new Vector3[8];
        // The blade smear (CombatVFX) and particle sparks are the only swing/hit visuals; these legacy lines stay off.
        private const bool DrawLines = false;
        private float arcUntil;
        private int nextSpark;
        public int ImpactFrame { get; private set; } = -1;
        public int ConfirmedBursts { get; private set; }
        public WeaponStyle PresentedStyle { get; private set; }
        public bool EffectsActive
        {
            get { if(arc!=null && arc.enabled)return true;foreach(var s in sparks)if(s!=null && s.enabled)return true;return false; }
        }
        public Transform ActiveWeapon => weapons == null ? null : weapons[rig!=null && rig.IsReady ? 1 : 0,(int)PresentedStyle];
        private void Awake()
        {
            combat=GetComponent<PlayerCombat>();health=GetComponent<Health>();rig=GetComponent<QuaterniusPresentation>();pose=GetComponent<EthanVisualAnimator>();
            humanoid=GetComponent<HumanoidAnimation>();
            defense=GetComponent<ParrySystem>();
            weapons=new Transform[2,3];originals=new Renderer[2][];
            var legacy=new System.Collections.Generic.List<Renderer>();
            foreach(Transform child in transform)
                if(child.name.StartsWith("RustySword") || child.name=="PracticeSword")legacy.AddRange(child.GetComponentsInChildren<Renderer>(true));
            legacyWeapons=legacy.ToArray();
            var guard=transform.Find("ParryGuard");parryGuard=guard!=null?guard.GetComponent<Renderer>():null;
            if(parryGuard!=null)parryGuardEnabled=parryGuard.enabled;
            for(int a=0;a<2;a++)
            {
                var list=new System.Collections.Generic.List<Renderer>();
                foreach(string n in new[]{"Blade","Guard","Grip","AxeHead"})
                {var t=anchors[a].Find(n);if(t!=null)list.AddRange(t.GetComponentsInChildren<Renderer>(true));}
                originals[a]=list.ToArray();
                for(int s=0;s<3;s++)weapons[a,s]=anchors[a].Find("Polished"+((WeaponStyle)s));
            }
            arc=Line("PolishedSwing",25,.035f);
            for(int i=0;i<sparks.Length;i++)sparks[i]=Line("HitSpark"+i,6,.022f);
        }
        private LineRenderer Line(string name,int count,float width)
        {
            var obj=new GameObject(name);obj.transform.SetParent(transform,false);
            var line=obj.AddComponent<LineRenderer>();line.sharedMaterial=effectMaterial;line.useWorldSpace=true;
            line.positionCount=count;line.startWidth=width;line.endWidth=width*.15f;line.numCapVertices=2;
            line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;line.receiveShadows=false;line.enabled=false;return line;
        }
        private void OnEnable()
        {if(combat!=null){combat.OnAttackStarted+=Swing;combat.OnHitConfirmed+=Hit;combat.OnCombatReset+=Clear;}if(health!=null)health.OnDied+=Clear;if(defense!=null){defense.OnSucceeded+=Deflect;defense.OnGuarded+=Guard;}}
        private void OnDisable()
        {
            if(combat!=null){combat.OnAttackStarted-=Swing;combat.OnHitConfirmed-=Hit;combat.OnCombatReset-=Clear;}if(health!=null)health.OnDied-=Clear;
            if(defense!=null){defense.OnSucceeded-=Deflect;defense.OnGuarded-=Guard;}
            Clear();if(weapons==null)return;
            if(parryGuard!=null)parryGuard.enabled=parryGuardEnabled;
            for(int a=0;a<2;a++){for(int s=0;s<3;s++)if(weapons[a,s]!=null)weapons[a,s].gameObject.SetActive(false);foreach(var r in originals[a])if(r!=null)r.enabled=a==1 || rig==null || !rig.IsReady;}
        }
        private void Swing(bool heavy,float range,float angle)
        {
            if(!Available)return;
            ImpactFrame=Time.frameCount;arcUntil=Time.time+.16f;arc.enabled=DrawLines;
            Color color=combat.EchoAttack?new Color(.25f,.7f,.95f):combat.Style==WeaponStyle.Greatsword?new Color(.95f,.78f,.46f):new Color(.7f,.82f,.88f);
            arc.startColor=color;arc.endColor=new Color(color.r,color.g,color.b,0);
            bool reverse=combat.IsComboStrike && (combat.ComboStepIndex==1);
            bool finisher=combat.IsComboStrike && combat.ComboStep.finisher;
            arc.startWidth=finisher?.045f:.035f;
            // Smaller, lifted ribbon reads as a swing, not an additional damage boundary.
            for(int i=0;i<25;i++)
            {
                float t=reverse?1-i/24f:i/24f;
                float lift=combat.IsComboStrike?.85f+Mathf.Sin(t*Mathf.PI)*.18f:.65f;
                arc.SetPosition(i,transform.position+Vector3.up*lift+Quaternion.AngleAxis(-angle*.5f+angle*t,Vector3.up)*transform.forward*(range*.72f));
            }
        }
        private void Hit(Vector3 point)
        {
            if(!Available)return;
            int i=nextSpark;nextSpark=(nextSpark+1)%sparks.Length;ConfirmedBursts++;sparkOrigins[i]=point;sparkUntil[i]=Time.time+.14f;sparks[i].enabled=DrawLines;
            sparks[i].startColor=combat.EchoAttack?Color.cyan:new Color(1,.8f,.42f);sparks[i].endColor=new Color(1,.55f,.2f,0);
            UpdateSpark(i);
        }
        private void Deflect()=>DefenseSpark(true);
        private void Guard()=>DefenseSpark(false);
        private void DefenseSpark(bool perfect)
        {
            if(!Available)return;
            int i=nextSpark;nextSpark=(nextSpark+1)%sparks.Length;
            sparkOrigins[i]=rig!=null&&rig.sword!=null?rig.sword.position:transform.position+Vector3.up;
            sparkUntil[i]=Time.time+(perfect?.14f:.07f);sparks[i].enabled=DrawLines;
            sparks[i].startColor=perfect?new Color(1,.94f,.65f):new Color(.65f,.65f,.6f,.5f);
            sparks[i].endColor=new Color(1,.7f,.25f,0);UpdateSpark(i);
        }
        private void UpdateSpark(int i)
        {
            float radius=.03f+(1-Mathf.Clamp01((sparkUntil[i]-Time.time)/.14f))*.19f;
            for(int j=0;j<6;j++)sparks[i].SetPosition(j,sparkOrigins[i]+(j%2==0?Vector3.zero:Quaternion.AngleAxis(j*73,transform.forward)*(Vector3.up*radius)));
        }
        private bool Available => combat!=null && combat.isActiveAndEnabled && health!=null && !health.IsDead && pose!=null && pose.enabled && !pose.UsingFallback;
        public void Clear()
        {if(arc!=null)arc.enabled=false;foreach(var s in sparks)if(s!=null)s.enabled=false;arcUntil=0;}
        private void LateUpdate()
        {
            if(combat==null)return;
            PresentedStyle=combat.Style;
            // Legacy parry cue is meaningful only during the parry pose, never an idle accessory.
            if(parryGuard!=null)parryGuard.enabled=parryGuardEnabled && (pose==null || !pose.enabled || pose.UsingFallback || combat.State==CombatState.Parrying && !(humanoid!=null && humanoid.OwnsSkeleton && humanoid.Motion=="Sword_Block"));
            if(Available)foreach(var r in legacyWeapons)if(r!=null)r.enabled=false;
            for(int a=0;a<2;a++)
            {
                bool ready=anchors[a]!=null && weapons[a,(int)PresentedStyle]!=null;
                for(int s=0;s<3;s++)if(weapons[a,s]!=null)weapons[a,s].gameObject.SetActive(ready && s==(int)PresentedStyle);
                if(ready)foreach(var r in originals[a])if(r!=null)r.enabled=false;
            }
            if(!Available || combat.State!=CombatState.Attacking && combat.State!=CombatState.Parrying){Clear();return;}
            if(Time.timeScale<=0)return;
            if(Time.time>=arcUntil)arc.enabled=false;
            for(int i=0;i<sparks.Length;i++)if(sparks[i].enabled){if(Time.time>=sparkUntil[i])sparks[i].enabled=false;else UpdateSpark(i);}
        }
    }
}
