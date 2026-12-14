using System;
using System.Collections.Generic;

namespace TheHollowBelow.Save
{
    // Plain JSON payload of one committed checkpoint timeline. Keys are authored stable IDs only.
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;
        public int version = CurrentVersion;
        public int slot;
        public string savedAtUtc;
        public float playtime;
        public string checkpointRegion, checkpointId, locationTitle, checkpointLabel;
        public int level = 1, experience, equipped = -1, hp = 1, energy;
        public List<SavedItem> items = new List<SavedItem>();
        public List<string> worldRewards = new List<string>();
        public List<string> memories = new List<string>();
        public List<SavedRegion> regions = new List<SavedRegion>();
        // Resolve ledger (hidden deeds that decide the ending). Absent in older saves → zeros.
        public int shrineRests, parries, deathblows, deaths;
        public List<string> readings = new List<string>();
        // Journey-level state (kept across deaths): attuned shrines, the Keeper's quest, an unclaimed lost-echo stain.
        public List<string> attunedShrines = new List<string>();
        public int keeperStage, keeperLine;
        public int stainAmount; public float stainX, stainY, stainZ;
        // Written by an autosave (checkpoint reached or region finished) rather than a shrine rest.
        public bool autosave;

        public DateTime SavedAtLocal =>
            DateTime.TryParse(savedAtUtc, null, System.Globalization.DateTimeStyles.RoundtripKind, out var utc) ? utc.ToLocalTime() : DateTime.MinValue;
        public static string FormatPlaytime(float seconds)
        {
            var t = TimeSpan.FromSeconds(Math.Max(0, seconds));
            return ((int)t.TotalHours).ToString("00") + ":" + t.Minutes.ToString("00") + ":" + t.Seconds.ToString("00");
        }
    }

    [Serializable]
    public sealed class SavedItem
    {
        public string id;
        public int quantity;
    }

    [Serializable]
    public sealed class SavedRegion
    {
        public string id;
        public bool visited;
        public List<string> keys = new List<string>();
        public List<int> values = new List<int>();
    }
}
