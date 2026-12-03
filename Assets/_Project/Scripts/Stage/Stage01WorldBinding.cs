using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using TheHollowBelow.World;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed partial class Stage01Progress
    {
        private WorldRegion worldRegion;
        public void BindProductionWorld(WorldRegion region, PlayerCombat sharedPlayer)
        { ConfigureWorld(region, sharedPlayer, startingCheckpoint, gate, key, enemies); }
        // Called on inactive derived-region objects, before Awake/OnEnable.
        public void ConfigureWorld(WorldRegion region, PlayerCombat sharedPlayer, Checkpoint checkpoint,
            StageGate regionalGate, GameObject regionalKey, EnemyBrain[] regionalEnemies)
        {
            if(gameObject.activeInHierarchy)throw new System.InvalidOperationException("Bind inactive region before activation.");
            worldRegion = region; player = sharedPlayer; startingCheckpoint = checkpoint;
            gate = regionalGate; key = regionalKey; enemies = regionalEnemies;
        }
        public void CaptureWorld(RegionState state)
        {
            state.Set("forsaken.objective", (int)Objective); state.Set("forsaken.key", HasKey ? 1 : 0);
            state.Set("forsaken.gate", GateUnlocked ? 1 : 0); state.Set("forsaken.gate-open", gate.CaptureWorldState() ? 1 : 0);
            state.Set("forsaken.pickups", PickupCount); state.Set("forsaken.completions", CompletionCount);
        }
        public void RestoreWorld(RegionState state)
        {
            Objective = (StageObjective)state.Get("forsaken.objective"); HasKey = state.Get("forsaken.key") != 0;
            GateUnlocked = state.Get("forsaken.gate") != 0; PickupCount = state.Get("forsaken.pickups");
            CompletionCount = state.Get("forsaken.completions"); key.SetActive(!HasKey);
            gate.RestoreWorldState(state.Get("forsaken.gate-open") != 0);
        }
    }
}
