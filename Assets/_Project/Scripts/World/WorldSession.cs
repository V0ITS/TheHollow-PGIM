using System;
using System.Collections.Generic;
using TheHollowBelow.Combat;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Save;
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
        public bool Commit(Checkpoint checkpoint) => Commit(checkpoint, false);
        // force: an explicit rest at an Ember Shrine refreshes the timeline at the already-active checkpoint.
        public bool Commit(Checkpoint checkpoint, bool force)
        {
            if(Restoring || publishingRestore || unloading.Count != 0 || Current == null || !Current.CanPlay || Player.GetComponent<Health>().IsDead || !GroundReady(checkpoint))return false;
            string id = Current.CheckpointId(checkpoint); if(id == null)return false;
            // A trigger crossing at the already-active checkpoint does not silently recommit the timeline.
            if(!force && CheckpointRegion == Current.Id && CheckpointId == id)return false;
            foreach(var pair in loaded)stored[pair.Key] = pair.Value.Capture();
            var snapshot = new Dictionary<string, RegionState>();
            foreach(var pair in stored)snapshot.Add(pair.Key, pair.Value.Clone());
            var playerState = new PlayerStageSnapshot(Player);
            var echo = Player.GetComponent<EchoEnergy>(); energy = echo.Current; cooldown = echo.CooldownRemaining;
            committed = snapshot; playerSnapshot = playerState; CheckpointRegion = Current.Id; CheckpointId = id;
            // A shrine rest (force) writes its own save; any other new checkpoint is an autosave.
            if(!force)TryAutosave();
            return true;
        }
        // Finishing a region (puzzle solved, boss fallen) refreshes the timeline at the active checkpoint and autosaves,
        // so a crash or quit right after a hard-won victory never loses it.
        private bool observedComplete; private WorldRegion observedRegion;
        // Armed by the world once a journey started from the menu (new or loaded) is fully in place, so the boot-time
        // commit and a save being restored never overwrite the slot.
        public bool AutosaveArmed { get; set; }
        private void TryAutosave() { if(AutosaveArmed && !SaveSystem.Restoring && !Restoring)SaveSystem.Autosave(CaptureSave()); }
        private void ObserveCompletion()
        {
            if(Current == null || Restoring || publishingRestore || SaveSystem.Restoring)return;
            bool complete = Current.Status.IsComplete;
            if(Current != observedRegion){ observedRegion = Current; observedComplete = complete; return; }
            if(complete && !observedComplete && CheckpointRegion == Current.Id)
            {
                var cp = ResolveCheckpoint();
                if(cp != null && Commit(cp, true))TryAutosave();
            }
            observedComplete = complete;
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
                Physics.SyncTransforms(); Camera.main?.GetComponent<ThirdPersonCamera>()?.SnapToTarget();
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
            // Every arrival at a checkpoint (death, retry, load, fast travel) gets two seconds of grace: foes are reset
            // to their posts, and one posted near the flame must not strike before the player can act.
            Player.GetComponent<Health>().GrantInvulnerability(2);
            Player.SuppressActionsThisFrame(); return true;
        }
        // ---- Persistent save bridge -------------------------------------------------------------
        public float Playtime { get; private set; }
        private void Update() { if(!Restoring && Current != null && Time.timeScale > 0) Playtime += Time.unscaledDeltaTime; ObserveCompletion(); }
        public WorldRegion OwnerOf(Checkpoint checkpoint)
        { foreach(var region in loaded.Values)if(region.CheckpointId(checkpoint) != null)return region; return null; }
        // Rest: full health, then a forced commit at this checkpoint. Entering the owning region first
        // covers boundary shrines the player can reach a step before the region becomes current.
        public bool RestAt(Checkpoint checkpoint)
        {
            if(Restoring || publishingRestore || checkpoint == null)return false;
            var owner = OwnerOf(checkpoint); var health = Player.GetComponent<Health>();
            if(owner == null || !owner.GameplayActive || health.IsDead)return false;
            if(Current != owner)owner.Enter();
            health.RestoreCurrentHP(health.MaxHP);
            // Like a refilled flask: resting restores healing potions up to the starting allotment.
            if(Player.TryGetComponent<TheHollowBelow.RPG.PlayerRpg>(out var rpg))rpg.RefillPotions();
            // The flame rekindles the Hollow too: fallen foes rise again (bosses stay down; their reward ids stay claimed).
            var rewards = Player.GetComponent<TheHollowBelow.RPG.PlayerRpg>(); foreach(var region in loaded.Values)region.ReviveFoes(rewards);
            return Commit(checkpoint, true);
        }
        // Fast travel: rebuild the committed save with another attuned shrine as its checkpoint and restore into it.
        public bool TravelTo(string regionId, string checkpointId, out string error)
        {
            error = null;
            if(Restoring || publishingRestore || !ShrineNetwork.IsAttuned(regionId, checkpointId)){ error = "Api shrine itu belum mengenalmu."; return false; }
            var data = CaptureSave(); if(data == null){ error = "Belum ada perjalanan tersimpan untuk memulai perpindahan."; return false; }
            data.checkpointRegion = regionId; data.checkpointId = checkpointId;
            return ApplySave(data, out error);
        }
        public IEnumerable<(string region, string checkpoint, string title)> AttunedShrines()
        {
            foreach(var id in ShrineNetwork.Ids)
            {
                int cut = id.IndexOf('/'); if(cut <= 0)continue;
                string r = id.Substring(0, cut), c = id.Substring(cut + 1);
                if(loaded.TryGetValue(r, out var region) && region.Resolve(c) != null)yield return (r, c, region.Status.Title + " — " + SaveSystem.Pretty(c));
            }
        }
        public SaveData CaptureSave()
        {
            if(committed == null || playerSnapshot == null || CheckpointRegion == null)return null;
            var data = new SaveData { checkpointRegion = CheckpointRegion, checkpointId = CheckpointId, playtime = Playtime, energy = energy,
                locationTitle = loaded.TryGetValue(CheckpointRegion, out var region) ? region.Status.Title : CheckpointRegion,
                checkpointLabel = SaveSystem.Pretty(CheckpointId) };
            foreach(var pair in committed)
            {
                var saved = new SavedRegion { id = pair.Key, visited = pair.Value.Visited };
                foreach(var value in pair.Value.Values){ saved.keys.Add(value.Key); saved.values.Add(value.Value); }
                data.regions.Add(saved);
            }
            SaveSystem.WritePlayer(data, playerSnapshot);
            data.shrineRests = TheHollowBelow.Stage.ResolveLedger.ShrineRests; data.parries = TheHollowBelow.Stage.ResolveLedger.Parries;
            data.deathblows = TheHollowBelow.Stage.ResolveLedger.Deathblows; data.deaths = TheHollowBelow.Stage.ResolveLedger.Deaths;
            data.readings = new List<string>(TheHollowBelow.Stage.ResolveLedger.ReadingIds);
            data.attunedShrines = new List<string>(ShrineNetwork.Ids);
            data.keeperStage = TheHollowBelow.Stage.KeeperQuest.Stage; data.keeperLine = TheHollowBelow.Stage.KeeperQuest.Line;
            var lost = TheHollowBelow.Player.LostEchoes.Instance;
            if(lost != null && lost.StainAmount > 0){ data.stainAmount = lost.StainAmount; var p = lost.StainPosition; data.stainX = p.x; data.stainY = p.y; data.stainZ = p.z; }
            return data;
        }
        // Replaces the committed timeline with a saved one, then uses the normal checkpoint restore path.
        public bool ApplySave(SaveData data, out string error)
        {
            error = null;
            if(data == null || data.checkpointRegion == null || !loaded.TryGetValue(data.checkpointRegion, out var region) || region.Resolve(data.checkpointId) == null)
            { error = "Shrine yang tersimpan sudah tidak ada di dunia ini."; return false; }
            var player = SaveSystem.ReadPlayer(data, Player, out error); if(player == null)return false;
            var states = new Dictionary<string, RegionState>();
            foreach(var saved in data.regions)
            {
                if(string.IsNullOrEmpty(saved.id) || states.ContainsKey(saved.id) || saved.keys.Count != saved.values.Count)continue;
                var state = new RegionState { Visited = saved.visited };
                for(int i = 0; i < saved.keys.Count; i++)state.Set(saved.keys[i], saved.values[i]);
                states.Add(saved.id, state);
            }
            var oldCommitted = committed; var oldPlayer = playerSnapshot; int oldEnergy = energy; float oldCooldown = cooldown;
            string oldRegion = CheckpointRegion, oldId = CheckpointId;
            committed = states; playerSnapshot = player; energy = Mathf.Max(0, data.energy); cooldown = 0;
            CheckpointRegion = data.checkpointRegion; CheckpointId = data.checkpointId;
            if(Restart())
            {
                Playtime = Mathf.Max(0, data.playtime); TheHollowBelow.Stage.ResolveLedger.Restore(data.shrineRests, data.parries, data.deathblows, data.deaths, data.readings);
                ShrineNetwork.Restore(data.attunedShrines); ShrineNetwork.Attune(data.checkpointRegion, data.checkpointId);
                TheHollowBelow.Stage.KeeperQuest.Stage = data.keeperStage; TheHollowBelow.Stage.KeeperQuest.Line = data.keeperLine;
                var lost = TheHollowBelow.Player.LostEchoes.Instance;
                if(lost != null){ lost.ResetJourney(); if(data.stainAmount > 0)lost.Spawn(new Vector3(data.stainX, data.stainY, data.stainZ), data.stainAmount); }
                return true;
            }
            committed = oldCommitted; playerSnapshot = oldPlayer; energy = oldEnergy; cooldown = oldCooldown; CheckpointRegion = oldRegion; CheckpointId = oldId;
            error = "Dunia belum siap memulihkan data simpan ini."; return false;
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
