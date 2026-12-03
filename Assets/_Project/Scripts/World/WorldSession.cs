using System;
using System.Collections.Generic;
using TheHollowBelow.Combat;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using TheHollowBelow.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.World
{
    [DisallowMultipleComponent]
    public sealed class WorldSession : MonoBehaviour
    {
        public static WorldSession Instance { get; private set; }
        public PlayerCombat Player { get; private set; }
        public WorldRegion Current { get; private set; }
        public bool Restoring { get; private set; }
        private bool publishingRestore;
        public string CheckpointRegion { get; private set; }
        public string CheckpointId { get; private set; }
        private Stage01HUD hud;
        private readonly Dictionary<string, WorldRegion> loaded = new Dictionary<string, WorldRegion>();
        private readonly Dictionary<string, RegionState> stored = new Dictionary<string, RegionState>();
        private readonly HashSet<string> unloading = new HashSet<string>();
        private Dictionary<string, RegionState> committed;
        private PlayerStageSnapshot playerSnapshot;
        private int energy;
        private float cooldown;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Clear() => Instance = null;
        private void Awake()
        {
            if(Instance != null)throw new InvalidOperationException("Only one world session is allowed.");
            Instance = this;
        }
        private void OnDestroy() { if(Instance == this)Instance = null; }
        public void Bind(PlayerCombat player, Stage01HUD sharedHud)
        {
            if(Player != null || player == null || sharedHud == null)throw new InvalidOperationException("Invalid ownership.");
            Player = player; hud = sharedHud; player.GetComponent<PlayerRespawn>().BindWorld(this);
            player.GetComponent<PlayerMemory>().BindWorld(); player.GetComponent<EchoEnergy>().BindWorld();
        }
        public void Register(WorldRegion region)
        {
            if(Restoring || publishingRestore || region.Session != this || loaded.ContainsKey(region.Id) || unloading.Contains(region.Id))throw new InvalidOperationException("Duplicate or unavailable region ID.");
            loaded.Add(region.Id, region);
            if(stored.TryGetValue(region.Id, out var state))region.Restore(state.Clone());
            else stored.Add(region.Id, region.Capture());
        }
        internal void Enter(WorldRegion region)
        {
            if(Restoring || publishingRestore || !loaded.TryGetValue(region.Id, out var bound) || bound != region)
                throw new InvalidOperationException("Region is not ready for entry.");
            Current = region; hud.BindWorld(region.Status);
            Player.GetComponent<StageInteraction>().BindTargets(region.GetComponentsInChildren<StageInteractable>(true));
        }
        public Checkpoint ResolveCheckpoint() => CheckpointRegion != null && loaded.TryGetValue(CheckpointRegion, out var region)
            ? region.Resolve(CheckpointId) : null;
        private static bool GroundReady(Checkpoint cp)
        {
            if(cp == null || !cp.gameObject.scene.isLoaded)return false;
            foreach(var hit in Physics.RaycastAll(cp.SpawnPoint.position + Vector3.up * .5f, Vector3.down, 2, ~0, QueryTriggerInteraction.Ignore))
                if(hit.collider.gameObject.scene == cp.gameObject.scene && hit.collider.GetComponentInParent<Health>() == null)return true;
            return false;
        }
        public bool Commit(Checkpoint checkpoint)
        {
            if(Restoring || publishingRestore || unloading.Count != 0 || Current == null || !Current.CanPlay || Player.GetComponent<Health>().IsDead || !GroundReady(checkpoint))return false;
            string id = Current.CheckpointId(checkpoint); if(id == null)return false;
            // A trigger crossing at the already-active checkpoint does not silently recommit the timeline.
            if(CheckpointRegion == Current.Id && CheckpointId == id)return false;
            foreach(var pair in loaded)stored[pair.Key] = pair.Value.Capture();
            var snapshot = new Dictionary<string, RegionState>();
            foreach(var pair in stored)snapshot.Add(pair.Key, pair.Value.Clone());
            var playerState = new PlayerStageSnapshot(Player);
            var echo = Player.GetComponent<EchoEnergy>(); energy = echo.Current; cooldown = echo.CooldownRemaining;
            committed = snapshot; playerSnapshot = playerState; CheckpointRegion = Current.Id; CheckpointId = id;
            return true;
        }
        public bool Restart()
        {
            var cp = ResolveCheckpoint();
            if(Restoring || publishingRestore || unloading.Count != 0 || committed == null || !GroundReady(cp))return false;
            var body = Player.GetComponent<CharacterController>(); bool wasEnabled = body.enabled;
            var health = Player.GetComponent<Health>(); var memory = Player.GetComponent<PlayerMemory>();
            float scale = Time.timeScale; Restoring = true; Time.timeScale = 0; body.enabled = false;
            health.DeferWorldNotifications(true); memory.DeferWorldNotifications(true);
            try
            {
                stored.Clear(); foreach(var pair in committed)stored.Add(pair.Key, pair.Value.Clone());
                foreach(var pair in loaded)
                {
                    // Regions first discovered after the commit return to their initial state.
                    var state = stored.TryGetValue(pair.Key, out var saved) ? saved.Clone() : new RegionState();
                    pair.Value.Restore(state); stored[pair.Key] = state;
                }
                playerSnapshot.Restore(Player);
                Player.GetComponent<EchoEnergy>().RestoreWorldState(energy, cooldown);
                Player.transform.SetPositionAndRotation(cp.SpawnPoint.position, cp.SpawnPoint.rotation);
                Current = loaded[CheckpointRegion]; Current.Activate(); hud.BindWorld(Current.Status);
                Player.GetComponent<StageInteraction>().BindTargets(Current.GetComponentsInChildren<StageInteractable>(true));
                Physics.SyncTransforms(); Camera.main?.GetComponent<IsometricCameraFollow>()?.SnapToTarget();
                // Publish a coherent world while mutation is still guarded. Observers must not
                // recursively restart, commit, enter or unload during this notification batch.
                health.DeferWorldNotifications(false); memory.DeferWorldNotifications(false);
                body.enabled = wasEnabled; Time.timeScale = scale;
                publishingRestore = true; Restoring = false;
                health.PublishWorldHealth(); memory.PublishWorldMemory();
                foreach(var region in loaded.Values)region.PublishRestore();
            }
            finally
            {
                health.DeferWorldNotifications(false); memory.DeferWorldNotifications(false);
                body.enabled = wasEnabled; Restoring = false; publishingRestore = false; Time.timeScale = scale;
            }
            Player.SuppressActionsThisFrame(); return true;
        }
        public bool CanUnload(WorldRegion region) => !Restoring && !publishingRestore && region != null && loaded.ContainsKey(region.Id)
            && Current != region && CheckpointRegion != region.Id && !region.GameplayActive && region.SafeToUnload;
        public AsyncOperation Unload(WorldRegion region)
        {
            if(!CanUnload(region))return null;
            stored[region.Id] = region.Capture();
            var operation = SceneManager.UnloadSceneAsync(region.gameObject.scene);
            if(operation == null)return null;
            string id = region.Id; loaded.Remove(id); unloading.Add(id); region.MarkUnloaded();
            operation.completed += _ => unloading.Remove(id);
            return operation;
        }
    }
}
