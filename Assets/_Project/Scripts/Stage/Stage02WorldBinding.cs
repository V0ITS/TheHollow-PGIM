using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.World;

namespace TheHollowBelow.Stage
{
    public sealed partial class Stage02Progress
    {
        private WorldRegion worldRegion;
        public void BindProductionWorld(WorldRegion region, PlayerCombat sharedPlayer)
        { ConfigureWorld(region, sharedPlayer, startingCheckpoint, gate, ironSword, enemies); }
        public void ConfigureWorld(WorldRegion region, PlayerCombat sharedPlayer, Checkpoint checkpoint,
            StageGate regionalGate, ItemDefinition reward, EnemyBrain[] regionalEnemies)
        {
            if(gameObject.activeInHierarchy)throw new System.InvalidOperationException("Bind inactive region before activation.");
            worldRegion = region; player = sharedPlayer; startingCheckpoint = checkpoint;
            gate = regionalGate; ironSword = reward; enemies = regionalEnemies;
        }
        public void CaptureWorld(RegionState state)
        {
            state.Set("drowned.objective", objective); state.Set("drowned.levers", PuzzleProgress);
            state.Set("drowned.puzzle", PuzzleSolved ? 1 : 0); state.Set("reward.iron-sword", SwordCollected ? 1 : 0);
            state.Set("drowned.gate", gate.CaptureWorldState() ? 1 : 0);
            state.Set("drowned.failures", FailedAttempts); state.Set("drowned.completions", CompletionCount);
        }
        public void RestoreWorld(RegionState state)
        {
            objective = state.Get("drowned.objective"); PuzzleProgress = state.Get("drowned.levers");
            PuzzleSolved = state.Get("drowned.puzzle") != 0; SwordCollected = state.Get("reward.iron-sword") != 0;
            FailedAttempts = state.Get("drowned.failures"); CompletionCount = state.Get("drowned.completions");
            lastLeverFrame = -1; gate.RestoreWorldState(state.Get("drowned.gate") != 0);
        }
    }
}
