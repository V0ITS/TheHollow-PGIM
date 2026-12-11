using System.Collections.Generic;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    // Hidden record of how Ethan walks the Hollow. The ending is earned through play, not picked from a menu.
    //  Vigil  (→ The Seal):    memories carried, inscriptions read, shrines tended, blows deflected with patience.
    //  Hunger (→ The Release): foes executed by deathblow, and every fall that wears his will toward escape.
    public static class ResolveLedger
    {
        public static int ShrineRests, Parries, Deathblows, Deaths;
        private static readonly HashSet<string> readings = new HashSet<string>();
        public static int Readings => readings.Count;
        public static IEnumerable<string> ReadingIds => readings;
        public const float SealMargin = 8;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Hook()
        {
            Reset();
            PostureSystem.OnAnyDeathblow -= CountDeathblow; PostureSystem.OnAnyDeathblow += CountDeathblow;
            Health.OnAnyDied -= CountDeath; Health.OnAnyDied += CountDeath;
        }
        private static void CountDeathblow(PostureSystem p, Vector3 point) => Deathblows++;
        private static void CountDeath(Health h) { if (h != null && h.GetComponent<PlayerCombat>() != null) Deaths++; }

        public static void Reset() { ShrineRests = Parries = Deathblows = Deaths = 0; readings.Clear(); }
        public static void Read(string id) { if (!string.IsNullOrEmpty(id)) readings.Add(id); }
        public static void Restore(int rests, int parries, int deathblows, int deaths, IEnumerable<string> read)
        { Reset(); ShrineRests = rests; Parries = parries; Deathblows = deathblows; Deaths = deaths; if (read != null) foreach (var r in read) Read(r); }

        public static float Vigil(PlayerMemory memory)
            => (memory != null ? memory.Count * 3f : 0) + Mathf.Min(Readings, 8) + Mathf.Min(ShrineRests, 8) * .5f + Mathf.Min(Parries / 6f, 5);
        public static float Hunger() => Mathf.Min(Deathblows, 14) * .5f + Mathf.Min(Deaths, 12) * .5f;
        public static HollowEnding Determine(PlayerMemory memory) => Vigil(memory) - Hunger() >= SealMargin ? HollowEnding.Seal : HollowEnding.Release;

        // Diegetic explanation shown with the ending: which deeds tipped the balance.
        public static string Reckoning(PlayerMemory memory)
        {
            int echoes = memory != null ? memory.Count : 0;
            var lines = new List<string>
            {
                echoes == 0 ? "You carried no one's memory out of the dark." : "You carried " + echoes + (echoes == 1 ? " memory" : " memories") + " of the forgotten.",
                Readings > 0 ? "You read " + Readings + (Readings == 1 ? " inscription" : " inscriptions") + " others had left to be found." : "You passed the old inscriptions by.",
                "You knelt at the Ember Shrines " + ShrineRests + (ShrineRests == 1 ? " time" : " times") + " and turned aside " + Parries + (Parries == 1 ? " blow." : " blows."),
                Deathblows > 0 ? "You ended " + Deathblows + " broken foes without pause." : "You never struck a broken foe in cold haste.",
                Deaths > 0 ? "The Hollow brought you low " + Deaths + (Deaths == 1 ? " time." : " times.") : "The Hollow never brought you low.",
            };
            return string.Join(" ", lines.ToArray());
        }
    }
}
