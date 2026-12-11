using System;
using TheHollowBelow.Player;

namespace TheHollowBelow.Stage
{
    // Small presentation/lifecycle contract shared by the existing HUD and memory components.
    public interface IStageStatus
    {
        PlayerCombat Player { get; }
        string Title { get; }
        string ObjectiveText { get; }
        string ProgressText { get; }
        bool IsComplete { get; }
        string Feedback { get; }
        bool FeedbackVisible { get; }
        event Action OnRestarting;
        void Notify(string message, float seconds = 4);
        void RestartStage();
    }
}
