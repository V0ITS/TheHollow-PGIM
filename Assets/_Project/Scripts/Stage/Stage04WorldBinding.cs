using TheHollowBelow.Player;
using TheHollowBelow.World;

namespace TheHollowBelow.Stage
{
    public sealed partial class Stage04Progress
    {
        private WorldRegion worldRegion;
        public void BindProductionWorld(WorldRegion region, PlayerCombat sharedPlayer)
        {
            if(gameObject.activeInHierarchy || worldRegion != null || region == null || sharedPlayer == null)
                throw new System.InvalidOperationException("Bind inactive Sanctum once before activation.");
            worldRegion=region;player=sharedPlayer;
        }
        public void EnterWorld(bool firstEntry)
        {
            if(firstEntry)Notify("The Last Warden masih memegang sumpahnya. Lewati ambang rune saat kamu siap; mundur akan mengulang ujiannya.",10);
        }
        public void CaptureWorld(RegionState state)
        {
            state.Set("sanctum.defeated",BossDefeated?1:0);state.Set("sanctum.sword",SwordCollected?1:0);
            state.Set("sanctum.completions",CompletionCount);state.Set("sanctum.gate",gate.CaptureWorldState()?1:0);
        }
        public void RestoreWorld(RegionState state)
        {
            BossDefeated=state.Get("sanctum.defeated")!=0;SwordCollected=state.Get("sanctum.sword")!=0;
            CompletionCount=state.Get("sanctum.completions");gate.RestoreWorldState(state.Get("sanctum.gate")!=0);
            // WorldRegion restores the boss exactly once; never replay defeat/reward callbacks here.
            Feedback=null;feedbackUntil=0;
        }
    }
}
