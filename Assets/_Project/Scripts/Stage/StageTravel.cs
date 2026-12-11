using TheHollowBelow.Combat;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.Stage
{
    public sealed class PlayerStageSnapshot
    {
        private readonly PlayerRpg.SessionSnapshot rpg;
        private readonly MemoryEchoDefinition[] memories;
        private readonly int hp;
        public PlayerStageSnapshot(PlayerCombat player)
        {
            rpg = player.GetComponent<PlayerRpg>().CaptureSession(); memories = player.GetComponent<PlayerMemory>().CaptureSession();
            hp = player.GetComponent<Health>().CurrentHP;
        }
        // Rebuilt from a persistent save; definitions are resolved by stable ID beforehand.
        internal PlayerStageSnapshot(PlayerRpg.SessionSnapshot rpg, MemoryEchoDefinition[] memories, int hp)
        { this.rpg = rpg; this.memories = memories; this.hp = hp; }
        internal PlayerRpg.SessionSnapshot Rpg => rpg;
        internal MemoryEchoDefinition[] Memories => memories;
        internal int Hp => hp;
        public void Restore(PlayerCombat player)
        {
            player.GetComponent<PlayerRpg>().RestoreSession(rpg); player.GetComponent<PlayerMemory>().RestoreSession(memories);
            player.GetComponent<Health>().RestoreCurrentHP(hp); player.ResetCombat(); player.GetComponent<EchoEnergy>().ResetEnergy();
        }
    }

    // One-shot handoff, not a persistent player or save manager. Scene-owned entry snapshot handles restart.
    public static class StageTravel
    {
        public const string Stage02Path = "Assets/_Project/Scenes/Stage02_DrownedHalls.unity";
        public const string Stage03Path = "Assets/_Project/Scenes/Stage03_ForgottenArchive.unity";
        public const string Stage04Path = "Assets/_Project/Scenes/Stage04_BrokenSanctum.unity";
        public const string Stage05Path = "Assets/_Project/Scenes/Stage05_HeartOfTheHollow.unity";
        private static string destination;
        private static PlayerStageSnapshot pending;
        public static bool IsLoading { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Clear() { pending = null; destination = null; IsLoading = false; }
        // Fresh menu entry discards only the legacy one-shot handoff; scene owners initialize the world.
        public static void ResetForNewGame()
        { SceneManager.sceneLoaded-=Arrived;Clear();Time.timeScale=1;AudioListener.pause=false; }
        public static string NextTitle(IStageStatus stage) => stage is Stage01Progress ? "Drowned Halls" : stage is Stage02Progress ? "Forgotten Archive" : stage is Stage03Progress ? "Broken Sanctum" : stage is Stage04Progress ? "Heart of the Hollow" : null;
        public static bool TryContinue(IStageStatus stage)
        {
            string path = stage is Stage01Progress ? Stage02Path : stage is Stage02Progress ? Stage03Path : stage is Stage03Progress ? Stage04Path : stage is Stage04Progress ? Stage05Path : null;
            if (stage == null || !stage.IsComplete || IsLoading || stage.Player.GetComponent<Health>().IsDead ||
                path == null || !Application.CanStreamedLevelBeLoaded(path)) return false;
            pending = new PlayerStageSnapshot(stage.Player); destination = path; IsLoading = true;
            try
            {
                SceneManager.sceneLoaded += Arrived;
                var load=SceneManager.LoadSceneAsync(path, LoadSceneMode.Single);
                StageTransitionPresentation.Begin(load,NextTitle(stage));
                return true;
            }
            catch
            {
                SceneManager.sceneLoaded -= Arrived; Clear(); throw;
            }
        }
        private static void Arrived(Scene scene, LoadSceneMode mode)
        {
            SceneManager.sceneLoaded -= Arrived;
            if (scene.path != destination) Clear();
        }
        public static PlayerStageSnapshot Consume()
        {
            var result = SceneManager.GetActiveScene().path == destination ? pending : null; Clear(); return result;
        }
    }
}
