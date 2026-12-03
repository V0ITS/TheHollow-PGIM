using System.Collections.Generic;

namespace TheHollowBelow.World
{
    // In-memory, per-session values. Keys are authored IDs, never Unity instance IDs.
    public sealed class RegionState
    {
        public bool Visited;
        public readonly Dictionary<string, int> Values = new Dictionary<string, int>();
        public int Get(string id) => Values.TryGetValue(id, out int value) ? value : 0;
        public void Set(string id, int value) => Values[id] = value;
        public RegionState Clone()
        {
            var copy = new RegionState { Visited = Visited };
            foreach(var pair in Values)copy.Values.Add(pair.Key, pair.Value);
            return copy;
        }
    }
    public enum RegionLifecycle { Loaded, Active, Entered, Reentered, Unloaded }
}
