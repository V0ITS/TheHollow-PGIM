using System;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using UnityEngine;
using UnityEngine.AI;

namespace TheHollowBelow.Enemies
{
    // Additional encounters have their own lifecycle; original stage enemy/reward lists remain authoritative.
    public sealed class DungeonPopulation : MonoBehaviour
    {
        [Serializable] public sealed class Resident
        {
            public string stableId;
            public string role;
            public EnemyBrain prefab;
            public Vector3 position, patrolOffset;
            public int group;
            [NonSerialized] public EnemyBrain actor;
            [NonSerialized] public bool defeated;
        }
        public Resident[] residents = Array.Empty<Resident>();
        public float activationDistance = 10, sleepDistance = 16;
        public int activeBudget = 3;
        public float arenaBoundary = 1000;
        private PlayerCombat player;
        private PlayerRespawn respawn;
        private Health playerHealth;
        private float nextScan, graceUntil;
        private Action unsubscribe;
        private TheHollowBelow.World.WorldRegion worldRegion;
        public int RestoreNotifications { get; private set; }
        public void BindWorld(TheHollowBelow.World.WorldRegion region, PlayerCombat sharedPlayer)
        {
            if(gameObject.activeInHierarchy)throw new InvalidOperationException("Bind inactive population.");
            worldRegion = region; player = sharedPlayer;
            var ids = new System.Collections.Generic.HashSet<string>();
            foreach(var resident in residents)
                if(string.IsNullOrWhiteSpace(resident.stableId) || !ids.Add(resident.stableId))
                    throw new InvalidOperationException("Resident IDs must be unique and stable.");
        }
        private void OnEnable() { if(worldRegion != null)worldRegion.Restored += WorldRestored; }
        private void OnDisable() { if(worldRegion != null)worldRegion.Restored -= WorldRestored; }
        private void WorldRestored() { RestoreNotifications++; graceUntil = Time.time + 2; }
        public void CaptureWorld(TheHollowBelow.World.RegionState state)
        { foreach(var r in residents)state.Set("resident." + r.stableId, r.defeated || (r.actor != null && r.actor.Health.IsDead) ? 1 : 0); }
        public void RestoreWorld(TheHollowBelow.World.RegionState state)
        {
            foreach(var r in residents)
            {
                if(r.actor != null)Destroy(r.actor.gameObject);
                r.actor = null; r.defeated = state.Get("resident." + r.stableId) != 0;
            }
            SpawnedCount = 0; graceUntil = Time.time + 2;
        }
        // Shrine rest: fallen residents rise (respawned when the player comes near) and reward experience again.
        public void ReviveResidents(string regionId, TheHollowBelow.RPG.PlayerRpg rpg)
        {
            foreach(var r in residents)
            {
                bool dead = r.defeated || (r.actor != null && r.actor.Health.IsDead);
                if(!dead)continue;
                if(r.actor != null){Destroy(r.actor.gameObject);SpawnedCount = Mathf.Max(0, SpawnedCount - 1);}
                r.actor = null; r.defeated = false; rpg?.ReleaseWorldReward(regionId + "/" + r.stableId);
            }
            graceUntil = Time.time + 2;
        }
        public int SpawnedCount { get; private set; }
        public int AliveActiveCount { get { int n=0;foreach(var r in residents)if(r.actor!=null && r.actor.gameObject.activeSelf && !r.actor.Health.IsDead)n++;return n; } }
        public bool Ready => player != null;
        private void Start()
        {
            if(worldRegion != null){playerHealth=player.GetComponent<Health>();return;}
            player = FindAnyObjectByType<PlayerCombat>(); playerHealth=player.GetComponent<Health>();respawn=player.GetComponent<PlayerRespawn>();
            respawn.OnRespawned += Respawn;
            IStageStatus owner = null;
            foreach(var root in gameObject.scene.GetRootGameObjects())
                foreach(var component in root.GetComponentsInChildren<MonoBehaviour>(true))
                    if(component is IStageStatus status)
                    { if(owner != null)throw new InvalidOperationException("Ambiguous population owner."); owner=status; }
            if(owner != null){owner.OnRestarting += Restart; unsubscribe=()=>owner.OnRestarting-=Restart;}
            graceUntil=Time.time+2;
        }
        private void OnDestroy(){if(respawn!=null)respawn.OnRespawned-=Respawn;unsubscribe?.Invoke();}
        private void Restart()
        {
            foreach(var r in residents){if(r.actor!=null)Destroy(r.actor.gameObject);r.actor=null;r.defeated=false;}
            SpawnedCount=0;graceUntil=Time.time+2;
        }
        private void Respawn()
        {
            foreach(var r in residents)
            {
                if(r.actor==null)continue;
                r.defeated |= r.actor.Health.IsDead;
                if(!r.defeated){r.actor.ResetEnemy();r.actor.gameObject.SetActive(false);}
            }
            graceUntil=Time.time+2;
        }
        private void Update()
        {
            if(worldRegion != null && !worldRegion.CanPlay)return;
            if(player==null || Time.timeScale<=0 || Time.time<nextScan)return;
            nextScan=Time.time+.2f;
            foreach(var r in residents)
            {
                if(r.actor==null)continue;
                r.defeated |= r.actor.Health.IsDead;
                if(r.defeated)continue;
                bool refuge=player.transform.position.z>=arenaBoundary || playerHealth.IsDead;
                bool distant=Vector3.Distance(player.transform.position,r.actor.transform.position)>sleepDistance;
                if(r.actor.gameObject.activeSelf && (refuge || (distant && r.actor.State==EnemyState.Idle))) r.actor.gameObject.SetActive(false);
            }
            if(playerHealth.IsDead || Time.time<graceUntil || player.transform.position.z>=arenaBoundary)return;
            // Stable authored order; at most one nearby group is awake, with a hard additional-AI budget.
            int group=-1;
            foreach(var r in residents)if(r.actor!=null && r.actor.gameObject.activeSelf && !r.defeated){group=r.group;break;}
            foreach(var r in residents)
            {
                if(AliveActiveCount>=activeBudget)break;
                if(r.defeated || (group>=0 && r.group!=group) || Vector3.Distance(player.transform.position,r.position)>activationDistance)continue;
                if(r.actor!=null && r.actor.gameObject.activeSelf)continue;
                if(r.actor==null)
                {
                    r.actor=Instantiate(r.prefab,r.position,Quaternion.identity,transform);r.actor.name=r.role+" [Resident]";
                    r.actor.Target=playerHealth;
                    if(worldRegion != null)r.actor.BindWorld(worldRegion,playerHealth,worldRegion.transform.position.z-2,arenaBoundary);
                    if(worldRegion != null)r.actor.GetComponent<TheHollowBelow.RPG.EnemyExperienceReward>()?.BindWorld(player.GetComponent<TheHollowBelow.RPG.PlayerRpg>(),worldRegion.Id,r.stableId);
                    var patrol=r.actor.gameObject.AddComponent<ResidentPatrol>();patrol.home=r.position;patrol.offset=r.patrolOffset;patrol.maximumZ=arenaBoundary-1;
                    SpawnedCount++;
                }
                else r.actor.gameObject.SetActive(true);
                group=r.group;
            }
        }
    }

    // Patrol only owns an idle agent. Combat, sensing, return-home and attacks remain EnemyBrain's.
    public sealed class ResidentPatrol : MonoBehaviour
    {
        public Vector3 home,offset;
        public float maximumZ=999;
        private EnemyBrain brain;private NavMeshAgent agent;private float next;private bool outward;
        private void Awake(){brain=GetComponent<EnemyBrain>();agent=GetComponent<NavMeshAgent>();}
        private void LateUpdate()
        {
            if(Time.timeScale<=0 || !agent.enabled || !agent.isOnNavMesh || brain.Health.IsDead || !brain.WorldMovementAllowed)return;
            if(transform.position.z>maximumZ){agent.Warp(home);return;}
            if(brain.State!=EnemyState.Idle || offset.sqrMagnitude<.01f || Time.time<next)return;
            // Respect EnemyBrain's own return path after disengagement.
            if(agent.hasPath && agent.remainingDistance>.2f)return;
            // Authored offsets are ~1 m; walk a readable 3.5 m beat along the same direction, shortening it where a
            // wall or gap is in the way, and pause a varied moment at each end instead of a metronome 2 s.
            // Far from its post (knocked or dragged away) and idle: walk straight home before patrolling again.
            if(Vector3.ProjectOnPlane(transform.position-home,Vector3.up).magnitude>5 && NavMesh.SamplePosition(home,out var homeHit,.6f,agent.areaMask))
            {next=Time.time+1;outward=false;agent.isStopped=false;agent.stoppingDistance=.1f;agent.SetDestination(homeHit.position);return;}
            next=Time.time+UnityEngine.Random.Range(2.2f,4f);outward=!outward;
            Vector3 leg=offset.magnitude<3.5f?offset.normalized*3.5f:offset;
            if(!outward){leg=Vector3.zero;}
            for(float scale=1;scale>.2f;scale-=.25f)
            {
                Vector3 target=home+leg*scale;
                if(NavMesh.SamplePosition(target,out var hit,.4f,agent.areaMask) && hit.position.z<=maximumZ && !agent.Raycast(hit.position,out _))
                {agent.isStopped=false;agent.stoppingDistance=.1f;agent.SetDestination(hit.position);break;}
                if(!outward)break;
            }
        }
    }
}
