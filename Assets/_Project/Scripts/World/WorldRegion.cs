using System;
using System.Collections.Generic;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Stage;
using UnityEngine;

namespace TheHollowBelow.World
{
    // Explicit typed adapters retain standalone stage behavior when unbound.
    public sealed class WorldRegion : MonoBehaviour
    {
        public string Id { get; private set; }
        public WorldSession Session { get; private set; }
        public RegionLifecycle Lifecycle { get; private set; } = RegionLifecycle.Loaded;
        public bool GameplayActive { get; private set; }
        public bool Visited { get; private set; }
        public bool CanPlay => GameplayActive && Session != null && Session.Current == this && !Session.Restoring;
        public IStageStatus Status { get; private set; }
        public int FirstEntries { get; private set; }
        public int Reentries { get; private set; }
        public int SubscriberCount => restored?.GetInvocationList().Length ?? 0;
        private event Action restored;
        public event Action Restored { add { restored += value; } remove { restored -= value; } }
        private DungeonPopulation population;
        private readonly Dictionary<string, Checkpoint> checkpoints = new Dictionary<string, Checkpoint>();
        private readonly Dictionary<string, Health> actors = new Dictionary<string, Health>();
        private readonly Dictionary<string, LastWarden> bosses = new Dictionary<string, LastWarden>();
        public bool SafeToUnload
        {
            get
            {
                if(MagicProjectile.HasOwnerInScene(gameObject.scene))return false;
                foreach(var enemy in GetComponentsInChildren<EnemyBrain>(true))
                    if(enemy.gameObject.activeInHierarchy && !enemy.Health.IsDead && enemy.State != EnemyState.Idle)return false;
                foreach(var boss in GetComponentsInChildren<LastWarden>(true))if(boss.Engaged)return false;
                return true;
            }
        }
        public void Bind(WorldSession owner, string id, IStageStatus status, DungeonPopulation residents)
        {
            if(Session != null || string.IsNullOrWhiteSpace(id) || !(status is Stage01Progress || status is Stage02Progress || status is Stage03Progress || status is Stage04Progress || status is Stage05Progress))
                throw new InvalidOperationException("Invalid or duplicate foundation region binding.");
            Session = owner; Id = id; Status = status; population = residents;
        }
        public void RegisterCheckpoint(string id, Checkpoint checkpoint)
        {
            if(string.IsNullOrWhiteSpace(id) || checkpoint == null || checkpoint.gameObject.scene != gameObject.scene)
                throw new InvalidOperationException("Checkpoint must have a stable ID and belong to this region.");
            checkpoints.Add(id, checkpoint);
        }
        public void RegisterActor(string id, Health actor)
        {
            if(string.IsNullOrWhiteSpace(id) || actor == null || actor.gameObject.scene != gameObject.scene)
                throw new InvalidOperationException("Actor must have a stable ID and belong to this region.");
            actors.Add(id, actor);
        }
        public void RegisterBoss(string id, LastWarden boss)
        {
            if(string.IsNullOrWhiteSpace(id) || boss == null || boss.gameObject.scene != gameObject.scene)
                throw new InvalidOperationException("Boss must have a stable ID and belong to this region.");
            bosses.Add(id, boss);
        }
        public Checkpoint Resolve(string id) => checkpoints.TryGetValue(id, out var cp) ? cp : null;
        public string CheckpointId(Checkpoint cp)
        { foreach(var pair in checkpoints)if(pair.Value == cp)return pair.Key; return null; }
        public void Activate()
        {
            if(Lifecycle == RegionLifecycle.Unloaded)throw new InvalidOperationException("Region is unloading."); GameplayActive = true; Lifecycle = RegionLifecycle.Active;
            // Each registered checkpoint gets one Ember Shrine (persistent save point) once colliders are live.
            if(!shrinesPlaced)
            {
                shrinesPlaced = true; TheHollowBelow.Save.SaveShrine first = null; Checkpoint firstCp = null;
                foreach(var pair in checkpoints){ var s = TheHollowBelow.Save.SaveShrine.Place(this, pair.Key, pair.Value); if(first == null){ first = s; firstCp = pair.Value; } }
                // The Keeper of Names waits beside the Awakening shrine.
                if(Status is Stage01Progress && firstCp != null && first != null)TheHollowBelow.Stage.KeeperOfNames.Place(this, firstCp, first.transform.position);
                // Ember Shrines now mark every checkpoint; the old floor sigils only cluttered the view.
                foreach(var r in GetComponentsInChildren<Renderer>(true)) if(r.name=="CheckpointRune") r.enabled=false;
                TheHollowBelow.World.DungeonEnclosure.Build(this);
            }
        }
        private bool shrinesPlaced;
        public void Enter()
        {
            if(!GameplayActive)throw new InvalidOperationException("Activate before entering.");
            if(Session.Current == this)return;
            bool again = Visited; Session.Enter(this); Visited = true;
            Lifecycle = again ? RegionLifecycle.Reentered : RegionLifecycle.Entered;
            if(again)Reentries++;else FirstEntries++;
            if(Status is Stage03Progress archive)archive.EnterWorld(!again);
            if(Status is Stage04Progress sanctum)sanctum.EnterWorld(!again);
            if(Status is Stage05Progress heart)heart.EnterWorld(!again);
            // The first-ever step into a region announces its name once; restoring a save never does.
            if(!again && !TheHollowBelow.Save.SaveSystem.Restoring){ FirstEntered = this; FirstEnteredAt = Time.unscaledTime; }
        }
        public static WorldRegion FirstEntered { get; private set; }
        public static float FirstEnteredAt { get; private set; } = -99;
        public void Deactivate() { GameplayActive = false; Lifecycle = RegionLifecycle.Loaded; }
        public RegionState Capture()
        {
            var state = new RegionState { Visited = Visited };
            if(Status is Stage01Progress first)first.CaptureWorld(state);
            if(Status is Stage02Progress second)second.CaptureWorld(state);
            if(Status is Stage03Progress archive)archive.CaptureWorld(state);
            if(Status is Stage04Progress sanctum)sanctum.CaptureWorld(state);
            if(Status is Stage05Progress heart)heart.CaptureWorld(state);
            population?.CaptureWorld(state);
            foreach(var sw in GetComponentsInChildren<TheHollowBelow.Stage.PuzzleSwitch>(true))sw.CaptureWorld(state);
            foreach(var pair in actors)state.Set("actor." + pair.Key, pair.Value.IsDead ? 1 : 0);
            foreach(var pair in bosses)state.Set("boss." + pair.Key, pair.Value.Health.IsDead ? 1 : 0);
            foreach(var pair in checkpoints)state.Set("checkpoint." + pair.Key, 1);
            return state;
        }
        public void Restore(RegionState state)
        {
            Visited = state.Visited;
            if(Status is Stage01Progress first)first.RestoreWorld(state);
            if(Status is Stage02Progress second)second.RestoreWorld(state);
            if(Status is Stage03Progress archive)archive.RestoreWorld(state);
            if(Status is Stage04Progress sanctum)sanctum.RestoreWorld(state);
            if(Status is Stage05Progress heart)heart.RestoreWorld(state);
            population?.RestoreWorld(state);
            var switches = GetComponentsInChildren<TheHollowBelow.Stage.PuzzleSwitch>(true);
            foreach(var sw in switches)sw.RestoreWorld(state);
            foreach(var sw in switches)sw.RestoreGates();
            foreach(var pair in actors)
            {
                bool defeated = state.Get("actor." + pair.Key) != 0;
                var brain = pair.Value.GetComponent<EnemyBrain>();
                if(brain != null)brain.RestoreWorldDefeat(defeated);else pair.Value.RestoreWorldDefeat(defeated);
            }
            foreach(var pair in bosses)pair.Value.RestoreWorldDefeat(state.Get("boss." + pair.Key) != 0);
        }
        internal void PublishRestore() => restored?.Invoke();
        // Shrine rest: authored foes and dungeon residents rise again and can reward experience again; bosses stay down.
        public void ReviveFoes(TheHollowBelow.RPG.PlayerRpg rpg = null)
        {
            foreach(var pair in actors)
                if(pair.Value != null && pair.Value.IsDead && pair.Value.TryGetComponent<EnemyBrain>(out var brain))
                { brain.RestoreWorldDefeat(false); rpg?.ReleaseWorldReward(Id + "/" + pair.Key); }
            foreach(var population in GetComponentsInChildren<DungeonPopulation>(true))population.ReviveResidents(Id, rpg);
        }
        internal void MarkUnloaded() { GameplayActive = false; Lifecycle = RegionLifecycle.Unloaded; }
    }
}
