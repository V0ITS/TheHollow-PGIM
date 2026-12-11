using System.Collections.Generic;

namespace TheHollowBelow.Save
{
    // Ember Shrines Ethan has rested at ("attuned"); any attuned shrine is a fast-travel destination.
    public static class ShrineNetwork
    {
        private static readonly HashSet<string> attuned = new HashSet<string>();
        public static string Key(string region, string checkpoint) => region + "/" + checkpoint;
        public static void Attune(string region, string checkpoint) { if (!string.IsNullOrEmpty(region) && !string.IsNullOrEmpty(checkpoint)) attuned.Add(Key(region, checkpoint)); }
        public static bool IsAttuned(string region, string checkpoint) => attuned.Contains(Key(region, checkpoint));
        public static IEnumerable<string> Ids => attuned;
        public static int Count => attuned.Count;
        public static void Reset() => attuned.Clear();
        public static void Restore(IEnumerable<string> ids) { attuned.Clear(); if (ids != null) foreach (var id in ids) if (!string.IsNullOrEmpty(id)) attuned.Add(id); }
    }
}
