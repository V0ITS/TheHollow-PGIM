using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.World;

namespace TheHollowBelow.Stage
{
    public sealed partial class Stage03Progress
    {
        private WorldRegion worldRegion;
        public void BindProductionWorld(WorldRegion region, PlayerCombat sharedPlayer)
        {
            if(gameObject.activeInHierarchy)throw new System.InvalidOperationException("Bind inactive Archive before activation.");
            worldRegion=region;player=sharedPlayer;
        }
        public void EnterWorld(bool firstEntry)
        {
            if(firstEntry)Notify("Arsip kehidupan yang terlupakan. Pulihkan tiga memorinya; simbol-simbolnya akan memulihkan segel.",9);
        }
        public void CaptureWorld(RegionState state)
        {
            state.Set("archive.explored",explored?1:0);state.Set("archive.symbols",PuzzleProgress);
            state.Set("archive.puzzle",PuzzleSolved?1:0);state.Set("archive.failures",FailedAttempts);
            state.Set("archive.completions",CompletionCount);state.Set("archive.gate",gate.CaptureWorldState()?1:0);
        }
        public void RestoreWorld(RegionState state)
        {
            explored=state.Get("archive.explored")!=0;PuzzleProgress=state.Get("archive.symbols");
            PuzzleSolved=state.Get("archive.puzzle")!=0;FailedAttempts=state.Get("archive.failures");
            CompletionCount=state.Get("archive.completions");lastSymbolFrame=-1;
            gate.RestoreWorldState(state.Get("archive.gate")!=0);
            // Local puzzle views only; player observers are published by the session after its transaction.
            PublishWorldRestore();
        }
        private void PublishWorldRestore()=>OnPuzzleChanged?.Invoke();
    }
}
