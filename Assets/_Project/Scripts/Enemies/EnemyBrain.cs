using System;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using UnityEngine;
using UnityEngine.AI;

namespace TheHollowBelow.Enemies
{
    public enum EnemyKind { LostSkeleton, MireCrawler, ArcaneWisp }
    public enum EnemyState { Idle, Alert, Chase, Windup, Attack, Recovery, Staggered, Dead }

    [RequireComponent(typeof(Health), typeof(NavMeshAgent), typeof(StaggerSystem))]
    public sealed class EnemyBrain : MonoBehaviour
    {
        [SerializeField] private EnemyKind kind;
        [SerializeField] private Health target;
        [SerializeField, Min(0)] private int attackPower = 12;
        [SerializeField, Min(0.1f)] private float detectionRadius = 8;
        [SerializeField, Min(0.1f)] private float loseDistance = 12;
        [SerializeField, Min(0.1f)] private float loseDelay = 1.5f;
        [SerializeField, Min(0.1f)] private float attackRange = 1.8f;
        [SerializeField, Min(0.1f)] private float windup = 0.65f;
        [SerializeField, Min(0.1f)] private float recovery = 1;
        [SerializeField, Min(0.1f)] private float speed = 2.5f;
        [SerializeField, Min(0)] private float deathCleanupDelay = 3;
        [SerializeField] private MagicProjectile projectilePrefab;
        private Health health;
        private NavMeshAgent agent;
        private StaggerSystem stagger;
        private Collider[] colliders;
        private Vector3 spawn, lockedDirection;
        private Quaternion spawnRotation;
        private float until, lastSeen, nextSense, nextPath;
        private bool visible;
        private bool returningHome;
        private IncomingHit attack;
        private TheHollowBelow.World.WorldRegion worldRegion;
        private float worldMinZ, worldMaxZ;
        public void BindWorld(TheHollowBelow.World.WorldRegion region, Health player, float minZ, float maxZ)
        { worldRegion = region; target = player; worldMinZ = minZ; worldMaxZ = maxZ; }
        public EnemyState State { get; private set; }
        public EnemyKind Kind => kind;
        public ProjectileLook ProjectileLook => projectilePrefab != null ? projectilePrefab.Look : ProjectileLook.ArcaneBolt;
        public bool WorldMovementAllowed => worldRegion == null || (worldRegion.CanPlay && target != null && target.transform.position.z >= worldMinZ && target.transform.position.z <= worldMaxZ);
        public Health Health => health;
        public Health Target { get => target; set => target = value; }
        // Readable pacing floor: melee tells last long enough to read, and no foe swings again the instant it recovers.
        // Readable but not sluggish: authored values are clamped into a band so no foe spends most of a fight
        // standing in anticipation or recovery (melee tells .55-.8 s, ranged draws .6-1 s, recovery .5-.8 s).
        // Difficulty pass (2026-12): foes are ~20% sturdier and hit ~20% harder, tell their swings a touch faster
        // and hesitate less between exchanges. Telegraphs stay readable (melee never under .5 s).
        public const float HealthScale = 1.2f, PowerScale = 1.2f;
        private int Power => Mathf.RoundToInt(attackPower * PowerScale);
        private float Windup => kind == EnemyKind.ArcaneWisp ? Mathf.Clamp(windup, .55f, .9f) : Mathf.Clamp(windup * .9f, .5f, .72f);
        private float Recovery => Mathf.Clamp(recovery * .9f, .45f, kind == EnemyKind.ArcaneWisp ? .9f : .72f);
        // Ranged foes notice the player from beyond their own shot range, so an archer never idles just out of reach.
        private float Detection => Ranged ? Mathf.Max(detectionRadius, attackRange + 4) : detectionRadius;
        private float LoseRange => Mathf.Max(loseDistance, Detection + 3);

        // ---- Awareness ------------------------------------------------------------------------------
        // Design after the notice/backstab components of Snaiel's Godot 4 third-person combat prototype (MIT):
        // a foe sees a cone ahead of it. Near its centre and close it engages at once; towards the edge suspicion
        // builds, faster the closer the player is, and a suspicious foe turns to look. It hears only at arm's reach.
        // A foe that never noticed the player can be ambushed from behind (see PostureSystem.ApplyAmbush).
        // Bosses keep their arena engagement and always notice.
        public const float InnerAngle = 50, OuterAngle = 75, HearRadius = 1.2f, AllyCallRadius = 7, AmbushRange = 1.9f, AmbushRearAngle = 115;
        public float Suspicion { get; private set; }
        /// <summary>Last time this foe went from unaware to engaged (presentation reads it for the alert flash).</summary>
        public float NoticedAt { get; private set; } = float.NegativeInfinity;
        private bool allyCalled;
        private PostureSystem posture;
        private bool IsBoss => posture != null && posture.IsBoss;
        public bool Unaware => State == EnemyState.Idle && !returningHome && !IsBoss && !health.IsDead;
        // Behind an unaware foe, close, and facing it.
        public bool CanBeAmbushedBy(Transform attacker)
        {
            if (!Unaware || attacker == null) return false;
            Vector3 to = Vector3.ProjectOnPlane(attacker.position - transform.position, Vector3.up);
            if (to.magnitude > AmbushRange || Vector3.Angle(transform.forward, to) < AmbushRearAngle) return false;
            return Vector3.Angle(Vector3.ProjectOnPlane(attacker.forward, Vector3.up), -to) < 80;
        }
        // One 0.1 s sense tick while unaware: true when this foe engages.
        private bool Notice(float distance, bool lineOfSight)
        {
            if (IsBoss) return lineOfSight && distance <= Detection;
            if (allyCalled) { allyCalled = false; return true; }
            Vector3 to = Vector3.ProjectOnPlane(target.transform.position - transform.position, Vector3.up);
            float angle = to.sqrMagnitude > .0001f ? Vector3.Angle(transform.forward, to) : 0;
            if (lineOfSight && distance <= HearRadius) return true;
            if (lineOfSight && angle <= InnerAngle && distance <= Detection * .6f) return true;
            if (lineOfSight && angle <= OuterAngle && distance <= Detection)
                Suspicion = Mathf.Min(1, Suspicion + Mathf.Lerp(2.4f, .45f, distance / Detection) * .1f);
            else Suspicion = Mathf.Max(0, Suspicion - .04f);
            return Suspicion >= 1;
        }
        // Engaging calls the idle foes nearby that can see this one.
        private void CallAllies()
        {
            foreach (var other in all)
                if (other != this && other.State == EnemyState.Idle && !other.health.IsDead && other.target == target
                    && (other.transform.position - transform.position).sqrMagnitude < AllyCallRadius * AllyCallRadius
                    && IncomingHitResolver.HasLineOfSight(transform.position + Vector3.up * 1.2f, other.transform.position + Vector3.up * 1.2f, health, other.health))
                    other.allyCalled = true;
        }
        // The active strike is a real swing (not a 0.12 s snap); the hit lands at the swing's contact point.
        public const float StrikeDuration = .3f, StrikeContact = .1f, StrikeContactEnd = .17f;
        private const float LungeDuration = .4f, LungeSpeed = 5.5f;
        public float WindupDuration => Windup;
        public float StateRemaining => Mathf.Max(0, until - Time.time);
        public float StateDuration { get; private set; }
        private float stateStarted;
        public event Action<EnemyState> OnStateChanged;

        private void Awake()
        {
            health = GetComponent<Health>(); agent = GetComponent<NavMeshAgent>(); stagger = GetComponent<StaggerSystem>();
            health.SetMaxHP(Mathf.RoundToInt(health.MaxHP * HealthScale)); health.ResetHealth();
            colliders = GetComponentsInChildren<Collider>(); spawn = transform.position; spawnRotation = transform.rotation;
        }
        private void OnEnable() { if (posture == null) posture = GetComponent<PostureSystem>(); health.OnDied += Die; stagger.OnStaggered += Interrupt; health.OnDamaged += Flinch; all.Add(this); }
        private void Start()
        {
            if (target == null)
            {
                var player = FindAnyObjectByType<PlayerCombat>(); if (player != null) target = player.GetComponent<Health>();
            }
            // Facing is eased by hand (see Face) so turns are weighted instead of snapping at a fixed angular speed.
            agent.speed = speed; agent.angularSpeed = 240; agent.acceleration = 9; agent.updateRotation = false;
            agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
            agent.avoidancePriority = UnityEngine.Random.Range(35, 66); circleDir = UnityEngine.Random.value < .5f ? -1 : 1;
            if (!TryGetComponent<PostureSystem>(out var posture)) posture = gameObject.AddComponent<PostureSystem>();
            posture.Configure(Mathf.Clamp(health.MaxHP * .9f, 35, 160), false);
            // Ranged foes telegraph their shot (presentation only).
            if (Ranged && projectilePrefab != null && !TryGetComponent<RangedCastPresentation>(out _)) gameObject.AddComponent<RangedCastPresentation>();
        }
        private void OnDisable()
        {
            health.OnDied -= Die; stagger.OnStaggered -= Interrupt; health.OnDamaged -= Flinch; all.Remove(this); Stop(); attack = null; attackers.Remove(this); Circling = false;
            MagicProjectile.ClearOwner(health);
        }
        private void SetState(EnemyState state, float seconds = 0)
        {
            State = state; until = Time.time + seconds; stateStarted = Time.time; StateDuration = seconds; OnStateChanged?.Invoke(state);
            if (state != EnemyState.Windup && state != EnemyState.Attack && state != EnemyState.Recovery) attackers.Remove(this);
            if (state != EnemyState.Chase) EndCircling();
            if (state == EnemyState.Chase && seconds == 0)
            {
                // Hesitate a beat after every exchange; sometimes give ground first, like a wary duelist.
                nextAttackReady = Time.time + UnityEngine.Random.Range(.25f, .7f);
                if (UnityEngine.Random.value < .3f) backstepUntil = Time.time + UnityEngine.Random.Range(.35f, .6f);
                if (UnityEngine.Random.value < .5f) circleDir = -circleDir;
            }
        }

        // ---- Group combat (attack tokens + circling) -------------------------------------------------
        // Only a few melee foes may commit to an attack at once; the rest strafe around the player at a
        // readable distance and wait their turn (battle-circle / attack-token pattern).
        public const int MaxMeleeAttackers = 2;
        private static readonly System.Collections.Generic.List<EnemyBrain> attackers = new System.Collections.Generic.List<EnemyBrain>();
        private float nextAttackReady, backstepUntil, nextCircleFlip;
        private int circleDir = 1;
        public bool Circling { get; private set; }
        public static int ActiveAttackers { get { attackers.RemoveAll(a => a == null || !a.isActiveAndEnabled || a.health.IsDead); return attackers.Count; } }
        private bool Ranged => kind == EnemyKind.ArcaneWisp;
        private bool TryTakeToken()
        {
            if (Ranged || attackers.Contains(this)) return true;
            if (ActiveAttackers >= MaxMeleeAttackers) return false;
            attackers.Add(this); return true;
        }
        private void EndCircling()
        {
            if (!Circling) return; Circling = false;
            if (agent != null && agent.enabled) desiredSpeed = speed;
        }
        // Eased facing for every state: travel direction while moving, the player while circling or alerted,
        // the locked strike direction during a windup; committed strikes and recovery hold their facing.
        private void Face()
        {
            if (State == EnemyState.Dead || State == EnemyState.Staggered || State == EnemyState.Attack || State == EnemyState.Recovery) return;
            Vector3 look = Vector3.zero; float rate = 5f;
            if (State == EnemyState.Windup) { look = lockedDirection; rate = Perilous ? 5.5f : 7f; }
            else if ((Circling || State == EnemyState.Alert) && target != null) { look = target.transform.position - transform.position; rate = 6f; }
            else if (State == EnemyState.Idle && !returningHome && Suspicion > .35f && target != null) { look = target.transform.position - transform.position; rate = 2.5f; }
            else if (agent.enabled)
            {
                Vector3 v = Vector3.ProjectOnPlane(agent.desiredVelocity, Vector3.up);
                if (v.sqrMagnitude > .04f) look = v;
                else if (State == EnemyState.Chase && target != null) look = target.transform.position - transform.position;
                else if (State == EnemyState.Idle && !returningHome && (transform.position - spawn).sqrMagnitude < .25f) { look = spawnRotation * Vector3.forward; rate = 3f; }
            }
            look = Vector3.ProjectOnPlane(look, Vector3.up);
            if (look.sqrMagnitude < .0001f) return;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look.normalized), 1 - Mathf.Exp(-rate * Time.deltaTime));
        }
        // Speed tiers (run / walk / stalk / strafe) blend instead of switching in one frame.
        private float desiredSpeed;
        private void EaseSpeed() { if (agent.enabled) agent.speed = Mathf.MoveTowards(agent.speed, desiredSpeed > 0 ? desiredSpeed : speed, speed * 1.6f * Time.deltaTime); }
        private void Circle(float distance, bool backstep)
        {
            if (!agent.enabled || !agent.isOnNavMesh) return;
            Circling = true;
            Vector3 toTarget = Vector3.ProjectOnPlane(target.transform.position - transform.position, Vector3.up);
            if (Time.time >= nextCircleFlip) { nextCircleFlip = Time.time + UnityEngine.Random.Range(1.8f, 3.6f); if (UnityEngine.Random.value < .4f) circleDir = -circleDir; }
            Vector3 away = toTarget.sqrMagnitude > .01f ? -toTarget.normalized : -transform.forward;
            float radius = backstep ? distance + 1.6f : attackRange + 1.5f;
            Vector3 dest = target.transform.position + Quaternion.Euler(0, backstep ? 0 : circleDir * 40, 0) * away * radius;
            if (NavMesh.SamplePosition(dest, out var hit, 1.2f, agent.areaMask)) dest = hit.position; else circleDir = -circleDir;
            desiredSpeed = speed * (backstep ? .8f : .5f); agent.stoppingDistance = .15f; agent.isStopped = false;
            if (Time.time >= nextPath) { nextPath = Time.time + .25f; agent.SetDestination(dest); }
        }
        private void Stop() { if (agent.enabled && agent.isOnNavMesh) { agent.ResetPath(); agent.isStopped = true; } }
        // Planted stop: no residual agent velocity, so a foe does not slide into its windup.
        private void Plant() { Stop(); if (agent.enabled && agent.isOnNavMesh) agent.velocity = Vector3.zero; }

        // ---- Hit reaction ---------------------------------------------------------------------------
        // A foe caught while moving or recovering flinches: a short planted beat and a small shove away from the
        // player. Windups and strikes keep their poise (hyper armor), so trading is still possible.
        // After a flinch the foe shrugs off further flinches for FlinchImmunity seconds, so a fast combo cannot
        // chain flinches into a stunlock: it must break Posture or land a parry for a real opening.
        public const float FlinchDuration = .22f, FlinchImmunity = 1.1f;
        private float flinchUntil, flinchReadyAt;
        public bool Flinching => Time.time < flinchUntil;
        private void Flinch(int amount)
        {
            if (amount <= 0 || health.IsDead || State == EnemyState.Windup || State == EnemyState.Attack || State == EnemyState.Dead || State == EnemyState.Staggered) return;
            if (State == EnemyState.Idle || State == EnemyState.Alert) { if (State == EnemyState.Idle && !returningHome) { NoticedAt = Time.time; CallAllies(); } Suspicion = 1; lastSeen = Time.time; visible = true; SetState(EnemyState.Chase); }
            if (Time.time < flinchReadyAt) return;
            flinchUntil = Time.time + FlinchDuration; flinchReadyAt = flinchUntil + FlinchImmunity; Plant();
            if (target != null && agent.enabled && agent.isOnNavMesh)
            {
                Vector3 away = Vector3.ProjectOnPlane(transform.position - target.transform.position, Vector3.up);
                if (away.sqrMagnitude > .01f) { away = away.normalized * .3f; if (!agent.Raycast(transform.position + away, out _)) agent.Move(away); }
            }
        }

        // ---- Spacing --------------------------------------------------------------------------------
        // Living foes push apart when closer than SeparationRadius so a pack spreads instead of stacking.
        public const float SeparationRadius = 1.4f;
        private static readonly System.Collections.Generic.List<EnemyBrain> all = new System.Collections.Generic.List<EnemyBrain>();
        private void Separate()
        {
            if (!agent.enabled || !agent.isOnNavMesh || State == EnemyState.Attack || State == EnemyState.Dead) return;
            Vector3 push = Vector3.zero;
            foreach (var other in all)
            {
                if (other == this || other == null || other.health.IsDead) continue;
                Vector3 d = Vector3.ProjectOnPlane(transform.position - other.transform.position, Vector3.up);
                float m = d.magnitude; if (m >= SeparationRadius) continue;
                push += (m > .01f ? d / m : Quaternion.Euler(0, (all.IndexOf(this) * 137) % 360, 0) * Vector3.forward) * (SeparationRadius - m);
            }
            if (push.sqrMagnitude < .0001f) return;
            Vector3 step = Vector3.ClampMagnitude(push * 2.5f * Time.deltaTime, .05f);
            if (!agent.Raycast(transform.position + step, out _)) agent.Move(step);
        }
        private void Interrupt()
        {
            if (health.IsDead) return;
            Stop(); attack = null; Perilous = false; comboLeft = 0; lunging = false; SetState(EnemyState.Staggered);
        }
        private void Die()
        {
            Stop(); attack = null; attackers.Remove(this); EndCircling(); agent.enabled = false;
            foreach (var collider in colliders) collider.enabled = false;
            MagicProjectile.ClearOwner(health);
            SetState(EnemyState.Dead, deathCleanupDelay);
        }
        // Perilous attacks (see Chase→Windup): telegraphed by a red warning glyph on the HUD.
        public bool Perilous { get; private set; }
        private int comboLeft; private bool lunging, volley; private float nextLungeAt;
        public bool Lunging => lunging;
        public static event System.Action<Health> OnPerilous;
        private int swings, nextPerilous = 4;
        public void ResetEnemy()
        {
            Perilous = false; swings = 0; flinchUntil = flinchReadyAt = 0; comboLeft = 0; lunging = false; nextLungeAt = 0;
            MagicProjectile.ClearOwner(health);
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            agent.enabled = false; transform.SetPositionAndRotation(spawn, spawnRotation);
            foreach (var collider in colliders) collider.enabled = true;
            health.ResetHealth(); stagger.ResetStagger(); attack = null; visible = false; returningHome = false;
            agent.enabled = true; agent.speed = desiredSpeed = speed; agent.Warp(spawn);
            nextSense = nextPath = 0; lastSeen = float.NegativeInfinity; Suspicion = 0; allyCalled = false; NoticedAt = float.NegativeInfinity; SetState(EnemyState.Idle); Stop();
        }
        public void RestoreWorldDefeat(bool defeated)
        {
            if(!defeated){ResetEnemy();return;}
            health.RestoreWorldDefeat(true); Die(); gameObject.SetActive(false);
        }
        private void Update()
        {
            if (Time.timeScale <= 0) return;
            if(!health.IsDead && !WorldMovementAllowed)
            { Stop(); if(agent.enabled&&agent.isOnNavMesh)agent.velocity=Vector3.zero; attack = null; MagicProjectile.ClearOwner(health); if(State != EnemyState.Idle)SetState(EnemyState.Idle); return; }
            if (State == EnemyState.Dead)
            {
                if (Time.time >= until) gameObject.SetActive(false);
                return;
            }
            if (health.IsDead) { Die(); return; }
            if (stagger.IsStaggered) { if (State != EnemyState.Staggered) Interrupt(); return; }
            if (State == EnemyState.Staggered) { SetState(EnemyState.Recovery, 0.2f); return; }
            if (target == null || target.IsDead) { Stop(); attack = null; SetIdle(); return; }
            float distance = Vector3.Distance(transform.position, target.transform.position);
            if (Time.time >= nextSense)
            {
                nextSense = Time.time + 0.1f;
                visible = distance <= (State == EnemyState.Idle ? Detection : LoseRange) &&
                    IncomingHitResolver.HasLineOfSight(transform.position + Vector3.up * 0.9f, target.transform.position + Vector3.up * 0.9f, health, target);
                // Unaware foes only engage through the awareness cone; once engaged, plain sight keeps the chase.
                if (State == EnemyState.Idle && !returningHome) visible = Notice(distance, visible);
                if (visible) lastSeen = Time.time;
            }
            switch (State)
            {
                case EnemyState.Idle:
                    if (visible) { if (!returningHome) { NoticedAt = Time.time; CallAllies(); } returningHome = false; Suspicion = 1; Stop(); SetState(EnemyState.Alert, 0.2f); }
                    else if (returningHome)
                    {
                        if (Vector3.ProjectOnPlane(transform.position - spawn, Vector3.up).sqrMagnitude < .09f)
                        { Stop(); returningHome = false; } // Face() turns it back to its post smoothly
                        else MoveTo(spawn, .1f);
                    }
                    break;
                case EnemyState.Alert:
                    if (Time.time >= until) SetState(EnemyState.Chase);
                    break;
                case EnemyState.Chase:
                    if (Flinching) break;
                    if (Time.time - lastSeen > loseDelay) { Stop(); attack = null; returningHome = true; SetIdle(); break; }
                    if (kind == EnemyKind.ArcaneWisp && distance < 3.5f) { Reposition(); break; }
                    bool closeEnough = visible && distance <= attackRange;
                    if (visible && !Ranged && Time.time < backstepUntil && distance < attackRange + 1.2f) { Circle(distance, true); break; }
                    if (closeEnough && (Time.time < nextAttackReady || !TryTakeToken())) { Circle(distance, false); break; }
                    if (visible && !Ranged && distance <= attackRange + 2.8f && !attackers.Contains(this) && ActiveAttackers >= MaxMeleeAttackers) { Circle(distance, false); break; }
                    EndCircling();
                    // Close the gap at a run, settle to a stalking walk near the player.
                    desiredSpeed = distance > 6.5f ? speed * 1.35f : distance > attackRange + 1.5f ? speed : speed * .8f;
                    // Gap closer: a skeleton-type foe at mid range sometimes commits to a lunging slash instead of walking in.
                    if (!closeEnough && kind == EnemyKind.LostSkeleton && visible && distance > attackRange + .8f && distance < attackRange + 3.6f
                        && Time.time >= nextAttackReady && Time.time >= nextLungeAt && UnityEngine.Random.value < .012f && TryTakeToken())
                    {
                        Plant(); lockedDirection = Vector3.ProjectOnPlane(target.transform.position - transform.position, Vector3.up).normalized;
                        lunging = true; nextLungeAt = Time.time + UnityEngine.Random.Range(5f, 9f); Perilous = false; comboLeft = 0;
                        SetState(EnemyState.Windup, Windup + .1f); break;
                    }
                    if (closeEnough)
                    {
                        Plant(); lockedDirection = Vector3.ProjectOnPlane(target.transform.position - transform.position, Vector3.up).normalized;
                        lunging = false;
                        // Melee foes sometimes chain a second (rarely a third) quicker swing; ranged foes may loose a volley.
                        comboLeft = kind == EnemyKind.LostSkeleton ? (UnityEngine.Random.value < .4f ? (UnityEngine.Random.value < .25f ? 2 : 1) : 0) : 0;
                        volley = Ranged && UnityEngine.Random.value < .3f;
                        // Every few melee swings becomes a Perilous attack: longer telegraph, harder hit, cannot be parried or guarded.
                        Perilous = kind != EnemyKind.ArcaneWisp && ++swings >= nextPerilous;
                        if (Perilous) { swings = 0; nextPerilous = UnityEngine.Random.Range(3, 6); OnPerilous?.Invoke(health); }
                        // Facing eases in during the windup (hit tests use lockedDirection, not transform.forward).
                        SetState(EnemyState.Windup, Perilous ? Windup * 1.6f + .15f : Windup);
                    }
                    else MoveTo(target.transform.position, Mathf.Max(0.8f, attackRange - 0.2f));
                    break;
                case EnemyState.Windup:
                    if (agent.enabled && agent.isOnNavMesh) agent.velocity = Vector3.zero;
                    // Facing eases toward lockedDirection in Face(); hit tests use lockedDirection, not transform.forward.
                    if (Time.time >= until)
                    {
                        attack = Perilous ? new IncomingHit(health, Mathf.RoundToInt(Power * 1.45f), false) : new IncomingHit(health, Power, kind != EnemyKind.ArcaneWisp);
                        SetState(EnemyState.Attack, kind == EnemyKind.MireCrawler || lunging ? LungeDuration : StrikeDuration);
                        if (kind == EnemyKind.ArcaneWisp && projectilePrefab != null)
                        {
                            var projectile = Instantiate(projectilePrefab, transform.position + Vector3.up * 0.9f + lockedDirection * 0.6f, Quaternion.identity);
                            projectile.Launch(attack, lockedDirection);
                            // Volley: two extra bolts fanned 14° either side, each its own (weaker) hit.
                            if (volley)
                                foreach (float yaw in new[] { -14f, 14f })
                                {
                                    var dir = Quaternion.Euler(0, yaw, 0) * lockedDirection;
                                    var extra = Instantiate(projectilePrefab, transform.position + Vector3.up * 0.9f + dir * 0.6f, Quaternion.identity);
                                    extra.Launch(new IncomingHit(health, Mathf.RoundToInt(Power * .7f), false), dir);
                                }
                            volley = false;
                        }
                    }
                    break;
                case EnemyState.Attack:
                    // Skeleton blade connects partway through the swing, over a short contact window.
                    if (kind == EnemyKind.LostSkeleton)
                    {
                        float swing = Time.time - stateStarted;
                        if (swing >= StrikeContact && swing <= StrikeContactEnd) MeleeHit();
                    }
                    if (kind == EnemyKind.MireCrawler || lunging)
                    {
                        if (agent.enabled && agent.isOnNavMesh)
                        {
                            // Lunge eases in and out instead of launching at full speed on the first frame.
                            float lunge = Mathf.Sin(Mathf.PI * Mathf.Clamp01((Time.time - stateStarted) / LungeDuration)) * 1.55f;
                            float travel = Mathf.Min(LungeSpeed * lunge * Time.deltaTime, Mathf.Max(0, distance - 0.85f));
                            // NavMesh raycast prevents Agent.Move crossing holes/walls during lunge.
                            Vector3 end = transform.position + lockedDirection * travel;
                            if ((worldRegion == null || (end.z >= worldMinZ && end.z <= worldMaxZ)) && !agent.Raycast(end, out _)) agent.Move(lockedDirection * travel);
                        }
                        MeleeHit();
                    }
                    if (State == EnemyState.Attack && Time.time >= until)
                    {
                        attack = null; lunging = false;
                        // Chained swing: re-aim and tell a shorter follow-up (still readable at .38 s).
                        if (comboLeft > 0 && !Perilous && target != null && distance <= attackRange + .9f)
                        {
                            comboLeft--; lockedDirection = Vector3.ProjectOnPlane(target.transform.position - transform.position, Vector3.up).normalized;
                            SetState(EnemyState.Windup, .38f); break;
                        }
                        comboLeft = 0; SetState(EnemyState.Recovery, Perilous ? Recovery * 1.3f : Recovery); Perilous = false;
                    }
                    break;
                case EnemyState.Recovery:
                    if (Time.time >= until && !Flinching) SetState(EnemyState.Chase);
                    break;
            }
            Separate(); EaseSpeed(); Face();
        }
        private void SetIdle() { if (State != EnemyState.Idle) SetState(EnemyState.Idle); }
        private void MoveTo(Vector3 destination, float stoppingDistance)
        {
            if(worldRegion != null)destination.z=Mathf.Clamp(destination.z,worldMinZ,worldMaxZ);
            if (!agent.enabled || !agent.isOnNavMesh || Time.time < nextPath) return;
            nextPath = Time.time + 0.2f; agent.stoppingDistance = stoppingDistance; agent.isStopped = false;
            agent.SetDestination(destination);
        }
        private void Reposition()
        {
            Vector3 away = Vector3.ProjectOnPlane(transform.position - target.transform.position, Vector3.up).normalized;
            if (NavMesh.SamplePosition(transform.position + away * 2.5f, out var point, 1.5f, agent.areaMask) &&
                Vector3.Distance(point.position, transform.position) > 0.5f) MoveTo(point.position, 0.1f);
            else { Plant(); if (visible) { lockedDirection = -away; SetState(EnemyState.Windup, Windup); } }
        }
        private void MeleeHit()
        {
            if (attack == null || attack.Consumed || target.IsDead) return;
            Vector3 delta = Vector3.ProjectOnPlane(target.transform.position - transform.position, Vector3.up);
            float range = kind == EnemyKind.MireCrawler || lunging ? Mathf.Max(1.3f, attackRange) : attackRange;
            if (delta.magnitude > range + 0.15f || Vector3.Angle(lockedDirection, delta) > 65) return;
            IncomingHitResolver.Resolve(attack, target, transform.position + Vector3.up * 0.9f);
        }
    }
}
