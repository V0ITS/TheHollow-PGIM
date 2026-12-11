using TheHollowBelow.Player;
using TheHollowBelow.World;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed partial class Stage05Progress
    {
        private WorldRegion worldRegion;
        public void BindProductionWorld(WorldRegion region,PlayerCombat sharedPlayer)
        {
            if(gameObject.activeInHierarchy||worldRegion!=null||region==null||sharedPlayer==null)
                throw new System.InvalidOperationException("Bind inactive Heart once before activation.");
            worldRegion=region;player=sharedPlayer;
        }
        public void EnterWorld(bool firstEntry)
        {if(firstEntry)Notify("Segel terakhir ada di depan. Lewati rune arena saat kamu siap; mundur akan mengulang pertarungan.",10);}
        public void CaptureWorld(RegionState state)
        {
            state.Set("heart.defeated",BossDefeated?1:0);state.Set("heart.ending",(int)Ending);
            state.Set("heart.completions",CompletionCount);state.Set("heart.gate",gate.CaptureWorldState()?1:0);
        }
        public void RestoreWorld(RegionState state)
        {
            BossDefeated=state.Get("heart.defeated")!=0;Ending=(HollowEnding)state.Get("heart.ending");
            PendingEnding=HollowEnding.None;confirmationArmed=false;CompletionCount=state.Get("heart.completions");
            completedFrame=Time.frameCount;gate.RestoreWorldState(state.Get("heart.gate")!=0);
            Feedback=null;feedbackUntil=0;UpdateCore();
        }
    }
}
