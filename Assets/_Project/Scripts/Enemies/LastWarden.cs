using System;
using TheHollowBelow.Combat;
using UnityEngine;
using UnityEngine.AI;

namespace TheHollowBelow.Enemies
{
    // Authored three-strike encounter shared by the two core bosses; existing serialized Warden data stays intact.
    [RequireComponent(typeof(Health), typeof(NavMeshAgent), typeof(StaggerSystem))]
    public sealed class LastWarden : MonoBehaviour
    {
        [Serializable]
        public sealed class Strike
        {
            public string name;
            public int power;
            public float range, arc, windup, recovery, lastStandRecovery;
            public bool parryable;
            public Strike(string name, int power, float range, float arc, float windup, float recovery, float lastStandRecovery, bool parryable)
            { this.name = name; this.power = power; this.range = range; this.arc = arc; this.windup = windup; this.recovery = recovery; this.lastStandRecovery = lastStandRecovery; this.parryable = parryable; }
        }
        [SerializeField] private Health target;
        [SerializeField] private string bossName = "The Last Warden";
        [SerializeField] private string firstPhaseName = "Guardian's Trial", secondPhaseName = "The Last Stand";
        [SerializeField] private string defeatCue = "Sumpah itu telah berakhir.";
        [SerializeField] private Strike[] strikes = {
            new Strike("Guardian Slash",16,2.4f,90,.8f,1.2f,1f,true),
            new Strike("Sweeping Strike",19,2.8f,160,1.05f,1.5f,1.25f,true),
            new Strike("Heavy Judgment",25,3f,65,1.25f,1.8f,1.8f,false) };
        [SerializeField, Range(.1f,.9f)] private float phaseThreshold = .5f;
        [SerializeField, Min(.5f)] private float transitionPause = 1.5f;
        [SerializeField, Min(.1f)] private float speed = 2.4f;
        [SerializeField] private Vector2 arenaMin = new Vector2(-9,23), arenaMax = new Vector2(9,42);
        [SerializeField] private Transform weapon;
        [SerializeField] private GameObject lastStandRune;
        [SerializeField] private LineRenderer telegraph;
        private Health health;
        private StaggerSystem stagger;
        private PostureSystem posture;
        public PostureSystem Posture => posture;
        private NavMeshAgent agent;
        private Collider[] colliders;
        private Vector3 spawn, lockedDirection;
        private Quaternion rotation, weaponRotation;
        private IncomingHit hit;
        private float until, nextPath;
        private int patternIndex;
        private bool transitioning;
        private TheHollowBelow.World.WorldRegion worldRegion;
        public Vector2 ArenaMin => arenaMin;
        public Vector2 ArenaMax => arenaMax;
        public void BindWorld(TheHollowBelow.World.WorldRegion region, Health sharedTarget, Vector2 absoluteArenaMin, Vector2 absoluteArenaMax)
        {
            if(gameObject.activeInHierarchy || worldRegion != null || region == null || sharedTarget == null)
                throw new InvalidOperationException("Bind inactive Warden once before activation.");
            if(!float.IsFinite(absoluteArenaMin.x) || !float.IsFinite(absoluteArenaMin.y) ||
               !float.IsFinite(absoluteArenaMax.x) || !float.IsFinite(absoluteArenaMax.y) ||
               absoluteArenaMin.x >= absoluteArenaMax.x || absoluteArenaMin.y >= absoluteArenaMax.y)
                throw new ArgumentException("Finite ordered absolute arena bounds required.");
            worldRegion=region;target=sharedTarget;arenaMin=absoluteArenaMin;arenaMax=absoluteArenaMax;
        }
        private void QuiesceWorld()
        {
            if(!health.IsDead && Engaged)ResetEncounter();
            else {Stop();hit=null;if(telegraph!=null)telegraph.enabled=false;}
        }
        public const float HealthScale = 1.25f, PowerScale = 1.15f;
        // Last Stand additions: a leaping Heavy Judgment that closes distance, and a quick follow-up slash after a
        // Guardian Slash. Both reuse the authored strikes (and their clips/telegraphs), so readability is unchanged.
        private bool leaping, followUp; private float nextLeapAt;
        public bool Leaping => leaping;
        private readonly Vector3[] outline = new Vector3[27];
        private static readonly int[] Trial = { 0,1,2 }, LastStand = { 0,1,0,2 };
        public Health Health => health;
        public EnemyState State { get; private set; }
        public bool Engaged { get; private set; }
        public int Phase { get; private set; } = 1;
        public int TransitionCount { get; private set; }
        public int StrikeIndex { get; private set; }
        public Strike CurrentStrike => strikes[StrikeIndex];
        public float StateRemaining => Mathf.Max(0,until-Time.time);
        public float PhaseThreshold => phaseThreshold;
        public bool IsTransitioning => transitioning;
        public string BossName => bossName;
        public string PhaseName => Phase == 1 ? firstPhaseName : secondPhaseName;
        public string Cue => health.IsDead ? defeatCue : transitioning ? secondPhaseName.ToUpperInvariant() : State == EnemyState.Windup || State == EnemyState.Attack
            ? CurrentStrike.name + (CurrentStrike.parryable ? " — TANGKIS / HINDARI" : " — HINDARI! TAK BISA DITANGKIS") : State == EnemyState.Staggered ? "GOYAH" : State == EnemyState.Recovery ? "MEMULIHKAN DIRI" : PhaseName;
        public event Action OnPhaseChanged;
        private void Awake()
        {
            health = GetComponent<Health>(); stagger = GetComponent<StaggerSystem>(); agent = GetComponent<NavMeshAgent>();
            // Difficulty pass (2026-12): bosses are sturdier and hit harder than the authored scene data.
            health.SetMaxHP(Mathf.RoundToInt(health.MaxHP * HealthScale)); health.ResetHealth();
            foreach (var s in strikes) s.power = Mathf.RoundToInt(s.power * PowerScale);
            if (!TryGetComponent(out posture)) posture = gameObject.AddComponent<PostureSystem>(); posture.Configure(Mathf.Clamp(health.MaxHP * .5f, 120, 420), true);
            colliders = GetComponentsInChildren<Collider>(); spawn = transform.position; rotation = transform.rotation;
            if (weapon != null) weaponRotation = weapon.localRotation;
        }
        private void OnEnable() { health.OnDied += Die; stagger.OnStaggered += Interrupt; }
        private bool worldStateRestored;
        private void Start() { if(!worldStateRestored)ResetEncounter(); }
        public void RestoreWorldDefeat(bool defeated)
        {
            worldStateRestored = true;
            if(!defeated){ResetEncounter();return;}
            health.RestoreWorldDefeat(true); Die();
        }
        private void OnDisable() { health.OnDied -= Die; stagger.OnStaggered -= Interrupt; if(worldRegion!=null)QuiesceWorld(); Stop(); hit = null; if (telegraph != null) telegraph.enabled = false; }
        private void Stop() { if (agent.enabled && agent.isOnNavMesh) { agent.isStopped = true; agent.ResetPath(); } }
        private void SetState(EnemyState state,float duration = 0) { State = state; until = Time.time+duration; stateStarted = Time.time; }
        private float stateStarted;
        // The strike is a weighted swing; its blade connects partway through (shared with BossSkillPresentation's impact).
        public const float StrikeDuration = .32f, StrikeContact = .11f, StrikeContactEnd = .23f;
        public bool StrikeConnected => State == EnemyState.Attack && Time.time - stateStarted >= StrikeContact;
        private bool Inside(Vector3 p) => p.x >= arenaMin.x && p.x <= arenaMax.x && p.z >= arenaMin.y && p.z <= arenaMax.y;
        public void ResetEncounter()
        {
            Stop(); agent.enabled = false; transform.SetPositionAndRotation(spawn,rotation);
            foreach (var c in colliders) c.enabled = true;
            hit = null; stagger.ResetStagger(); health.ResetHealth(); health.GrantInvulnerability(float.MaxValue);
            Engaged = transitioning = false; Phase = 1; TransitionCount = patternIndex = StrikeIndex = 0; leaping = followUp = false; nextLeapAt = 0;
            // No blow (a heavy Deathblow at high level) may skip the second phase: phase one stops at the threshold.
            health.DamageFloor = Mathf.Max(1, Mathf.FloorToInt(health.MaxHP * phaseThreshold));
            agent.enabled = true; agent.speed = speed; agent.angularSpeed = 240; agent.acceleration = 10;
            if (agent.isOnNavMesh) agent.Warp(spawn); nextPath = 0; SetState(EnemyState.Idle); Stop(); RefreshVisuals();
        }
        private void Interrupt()
        {
            if (!Engaged || health.IsDead || transitioning) return;
            Stop(); hit = null; leaping = followUp = false; SetState(EnemyState.Staggered);
        }
        private void Die()
        {
            Stop(); hit = null; Engaged = transitioning = false; agent.enabled = false;
            foreach (var c in colliders) c.enabled = false;
            SetState(EnemyState.Dead); RefreshVisuals();
        }
        private void Update()
        {
            if(worldRegion != null && !worldRegion.CanPlay){QuiesceWorld();return;}
            if (Time.timeScale <= 0 || health.IsDead) return;
            if (target == null || target.IsDead || !Inside(target.transform.position))
            { if (Engaged) ResetEncounter(); return; }
            if (!Engaged)
            {
                if (!IncomingHitResolver.HasLineOfSight(transform.position+Vector3.up, target.transform.position+Vector3.up,health,target)) return;
                Engaged = true; health.ClearInvulnerability(); SetState(EnemyState.Alert,1); return;
            }
            if (Phase == 1 && health.CurrentHP <= health.MaxHP*phaseThreshold)
            {
                Phase = 2; health.DamageFloor = 0; TransitionCount++; patternIndex = 0; transitioning = true; hit = null; Stop(); stagger.ResetStagger(); posture.ResetPosture();
                SetState(EnemyState.Alert,transitionPause); OnPhaseChanged?.Invoke(); return;
            }
            if (transitioning) { if (Time.time < until) return; transitioning = false; SetState(EnemyState.Recovery,.5f); }
            if (stagger.IsStaggered) { if (State != EnemyState.Staggered) Interrupt(); return; }
            if (State == EnemyState.Staggered) { SetState(EnemyState.Recovery,.6f); return; }
            switch (State)
            {
                case EnemyState.Alert:
                case EnemyState.Recovery:
                    if (Time.time >= until) SetState(EnemyState.Chase);
                    break;
                case EnemyState.Chase:
                    var pattern = Phase == 1 ? Trial : LastStand; StrikeIndex = pattern[patternIndex % pattern.Length];
                    Vector3 delta = Vector3.ProjectOnPlane(target.transform.position-transform.position,Vector3.up);
                    if (Phase == 2 && Time.time >= nextLeapAt && delta.magnitude > 5.5f && delta.magnitude < 11f &&
                        IncomingHitResolver.HasLineOfSight(transform.position+Vector3.up,target.transform.position+Vector3.up,health,target))
                    {
                        Stop(); lockedDirection = delta.normalized; StrikeIndex = 2; leaping = true; nextLeapAt = Time.time + 9f;
                        SetState(EnemyState.Windup, CurrentStrike.windup * .85f); break;
                    }
                    if (delta.magnitude <= CurrentStrike.range-.15f && IncomingHitResolver.HasLineOfSight(transform.position+Vector3.up,target.transform.position+Vector3.up,health,target))
                    {
                        Stop(); lockedDirection = delta.sqrMagnitude > .001f ? delta.normalized : transform.forward;
                        patternIndex++;
                        SetState(EnemyState.Windup,CurrentStrike.windup);
                    }
                    else if (agent.enabled && agent.isOnNavMesh && Time.time >= nextPath)
                    { nextPath = Time.time+.2f; agent.stoppingDistance = CurrentStrike.range-.3f; agent.isStopped = false; agent.SetDestination(target.transform.position); }
                    break;
                case EnemyState.Windup:
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lockedDirection), 1 - Mathf.Exp(-6f * Time.deltaTime));
                    if (Time.time >= until) { hit = new IncomingHit(health,CurrentStrike.power,CurrentStrike.parryable); SetState(EnemyState.Attack,leaping ? StrikeDuration + .2f : StrikeDuration); }
                    break;
                case EnemyState.Attack:
                    if (leaping && agent.enabled && agent.isOnNavMesh)
                    {
                        // The leap covers the gap during the first part of the strike, stopping short of Ethan.
                        float gap = Vector3.ProjectOnPlane(target.transform.position-transform.position,Vector3.up).magnitude;
                        float step = Mathf.Min(14f * Time.deltaTime, Mathf.Max(0, gap - 1.6f));
                        Vector3 end = transform.position + lockedDirection * step;
                        if (Inside(end) && !agent.Raycast(end, out _)) agent.Move(lockedDirection * step);
                    }
                    { float swing = Time.time - stateStarted, contact = leaping ? StrikeContact + .2f : StrikeContact, contactEnd = leaping ? StrikeContactEnd + .2f : StrikeContactEnd;
                      if (swing >= contact && swing <= contactEnd) MeleeHit(); }
                    if (State == EnemyState.Attack && Time.time >= until)
                    {
                        hit = null; bool wasLeap = leaping; leaping = false;
                        if (Phase == 2 && !wasLeap && !followUp && StrikeIndex == 0 && UnityEngine.Random.value < .55f)
                        {
                            followUp = true; lockedDirection = Vector3.ProjectOnPlane(target.transform.position-transform.position,Vector3.up).normalized;
                            if (lockedDirection.sqrMagnitude < .001f) lockedDirection = transform.forward;
                            SetState(EnemyState.Windup, .45f); break;
                        }
                        followUp = false;
                        SetState(EnemyState.Recovery,Phase == 1 ? CurrentStrike.recovery : CurrentStrike.lastStandRecovery * .85f);
                    }
                    break;
            }
        }
        private void MeleeHit()
        {
            if(worldRegion != null && (!worldRegion.CanPlay || Time.timeScale<=0))return;
            if (hit == null || hit.Consumed || target.IsDead || !Engaged) return;
            Vector3 delta = Vector3.ProjectOnPlane(target.transform.position-transform.position,Vector3.up);
            if (delta.magnitude <= CurrentStrike.range && Vector3.Angle(lockedDirection,delta) <= CurrentStrike.arc*.5f)
                IncomingHitResolver.Resolve(hit,target,transform.position+Vector3.up*.9f);
        }
        private void LateUpdate() => RefreshVisuals();
        private void RefreshVisuals()
        {
            if (lastStandRune != null) lastStandRune.SetActive(Phase == 2 && !health.IsDead);
            if (weapon != null) weapon.localRotation = weaponRotation * Quaternion.Euler(State == EnemyState.Windup ? -65 : State == EnemyState.Attack ? 65 : health.IsDead ? 85 : 0,0,0);
            if (telegraph == null) return;
            telegraph.enabled = Engaged && (State == EnemyState.Windup || State == EnemyState.Attack);
            if (!telegraph.enabled) return;
            Color color = CurrentStrike.parryable ? Color.cyan : new Color(1,.3f,.08f);
            float anticipation=State==EnemyState.Attack?1:Mathf.Clamp01(1-StateRemaining/Mathf.Max(.001f,CurrentStrike.windup));
            color=Color.Lerp(color*.65f,color,anticipation);color.a=1;
            telegraph.startWidth=telegraph.endWidth=Mathf.Lerp(.06f,.12f,anticipation);
            telegraph.startColor = telegraph.endColor = color;
            Vector3 origin = transform.position+Vector3.up*.06f; outline[0] = origin;
            for (int i = 0; i < 25; i++) outline[i+1] = origin+Quaternion.Euler(0,-CurrentStrike.arc*.5f+CurrentStrike.arc*i/24,0)*lockedDirection*CurrentStrike.range;
            outline[26] = origin; telegraph.positionCount = outline.Length; telegraph.SetPositions(outline);
        }
    }
}
