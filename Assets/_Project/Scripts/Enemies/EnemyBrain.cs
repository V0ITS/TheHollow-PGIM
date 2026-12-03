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
        public bool WorldMovementAllowed => worldRegion == null || (worldRegion.CanPlay && target != null && target.transform.position.z >= worldMinZ && target.transform.position.z <= worldMaxZ);
        public Health Health => health;
        public Health Target { get => target; set => target = value; }
        public float WindupDuration => windup;
        public float StateRemaining => Mathf.Max(0, until - Time.time);
        public event Action<EnemyState> OnStateChanged;

        private void Awake()
        {
            health = GetComponent<Health>(); agent = GetComponent<NavMeshAgent>(); stagger = GetComponent<StaggerSystem>();
            colliders = GetComponentsInChildren<Collider>(); spawn = transform.position; spawnRotation = transform.rotation;
        }
        private void OnEnable() { health.OnDied += Die; stagger.OnStaggered += Interrupt; }
        private void Start()
        {
            if (target == null)
            {
                var player = FindAnyObjectByType<PlayerCombat>(); if (player != null) target = player.GetComponent<Health>();
            }
            agent.speed = speed; agent.angularSpeed = 720; agent.acceleration = 24;
        }
        private void OnDisable()
        {
            health.OnDied -= Die; stagger.OnStaggered -= Interrupt; Stop(); attack = null;
            MagicProjectile.ClearOwner(health);
        }
        private void SetState(EnemyState state, float seconds = 0)
        {
            State = state; until = Time.time + seconds; OnStateChanged?.Invoke(state);
        }
        private void Stop() { if (agent.enabled && agent.isOnNavMesh) { agent.ResetPath(); agent.isStopped = true; } }
        private void Interrupt()
        {
            if (health.IsDead) return;
            Stop(); attack = null; SetState(EnemyState.Staggered);
        }
        private void Die()
        {
            Stop(); attack = null; agent.enabled = false;
            foreach (var collider in colliders) collider.enabled = false;
            MagicProjectile.ClearOwner(health);
            SetState(EnemyState.Dead, deathCleanupDelay);
        }
        public void ResetEnemy()
        {
            MagicProjectile.ClearOwner(health);
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            agent.enabled = false; transform.SetPositionAndRotation(spawn, spawnRotation);
            foreach (var collider in colliders) collider.enabled = true;
            health.ResetHealth(); stagger.ResetStagger(); attack = null; visible = false; returningHome = false;
            agent.enabled = true; agent.speed = speed; agent.Warp(spawn);
            nextSense = nextPath = 0; lastSeen = float.NegativeInfinity; SetState(EnemyState.Idle); Stop();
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
                visible = distance <= (State == EnemyState.Idle ? detectionRadius : loseDistance) &&
                    IncomingHitResolver.HasLineOfSight(transform.position + Vector3.up * 0.9f, target.transform.position + Vector3.up * 0.9f, health, target);
                if (visible) lastSeen = Time.time;
            }
            switch (State)
            {
                case EnemyState.Idle:
                    if (visible) { returningHome = false; Stop(); SetState(EnemyState.Alert, 0.2f); }
                    else if (returningHome)
                    {
                        if (Vector3.ProjectOnPlane(transform.position - spawn, Vector3.up).sqrMagnitude < .09f)
                        { Stop(); returningHome = false; transform.rotation = spawnRotation; }
                        else MoveTo(spawn, .1f);
                    }
                    break;
                case EnemyState.Alert:
                    if (Time.time >= until) SetState(EnemyState.Chase);
                    break;
                case EnemyState.Chase:
                    if (Time.time - lastSeen > loseDelay) { Stop(); attack = null; returningHome = true; SetIdle(); break; }
                    if (kind == EnemyKind.ArcaneWisp && distance < 3.5f) { Reposition(); break; }
                    if (visible && distance <= attackRange)
                    {
                        Stop(); lockedDirection = Vector3.ProjectOnPlane(target.transform.position - transform.position, Vector3.up).normalized;
                        if (lockedDirection.sqrMagnitude > 0) transform.rotation = Quaternion.LookRotation(lockedDirection);
                        SetState(EnemyState.Windup, windup);
                    }
                    else MoveTo(target.transform.position, Mathf.Max(0.8f, attackRange - 0.2f));
                    break;
                case EnemyState.Windup:
                    if (Time.time >= until)
                    {
                        attack = new IncomingHit(health, attackPower, kind != EnemyKind.ArcaneWisp);
                        SetState(EnemyState.Attack, kind == EnemyKind.MireCrawler ? 0.25f : 0.12f);
                        if (kind == EnemyKind.ArcaneWisp && projectilePrefab != null)
                        {
                            var projectile = Instantiate(projectilePrefab, transform.position + Vector3.up * 0.9f + lockedDirection * 0.6f, Quaternion.identity);
                            projectile.Launch(attack, lockedDirection);
                        }
                        else if (kind == EnemyKind.LostSkeleton) MeleeHit();
                    }
                    break;
                case EnemyState.Attack:
                    if (kind == EnemyKind.MireCrawler)
                    {
                        if (agent.enabled && agent.isOnNavMesh)
                        {
                            float travel = Mathf.Min(8 * Time.deltaTime, Mathf.Max(0, distance - 0.85f));
                            // NavMesh raycast prevents Agent.Move crossing holes/walls during lunge.
                            Vector3 end = transform.position + lockedDirection * travel;
                            if ((worldRegion == null || (end.z >= worldMinZ && end.z <= worldMaxZ)) && !agent.Raycast(end, out _)) agent.Move(lockedDirection * travel);
                        }
                        MeleeHit();
                    }
                    if (State == EnemyState.Attack && Time.time >= until) { attack = null; SetState(EnemyState.Recovery, recovery); }
                    break;
                case EnemyState.Recovery:
                    if (Time.time >= until) SetState(EnemyState.Chase);
                    break;
            }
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
            else { Stop(); if (visible) { lockedDirection = -away; SetState(EnemyState.Windup, windup); } }
        }
        private void MeleeHit()
        {
            if (attack == null || attack.Consumed || target.IsDead) return;
            Vector3 delta = Vector3.ProjectOnPlane(target.transform.position - transform.position, Vector3.up);
            float range = kind == EnemyKind.MireCrawler ? 1.3f : attackRange;
            if (delta.magnitude > range + 0.15f || Vector3.Angle(lockedDirection, delta) > 65) return;
            IncomingHitResolver.Resolve(attack, target, transform.position + Vector3.up * 0.9f);
        }
    }
}
