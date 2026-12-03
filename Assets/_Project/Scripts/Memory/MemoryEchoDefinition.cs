using UnityEngine;

namespace TheHollowBelow.Memory
{
    public enum EchoCategory { Lore, Ability, Puzzle, Story }

    // Content definitions follow the RPG ScriptableObject pattern; collected state is session data.
    [CreateAssetMenu(menuName = "The Hollow Below/Memory Echo")]
    public sealed class MemoryEchoDefinition : ScriptableObject
    {
        [SerializeField] private string stableId;
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string description;
        [SerializeField, TextArea(3, 12)] private string lore;
        [SerializeField, TextArea(2, 4)] private string reflection;
        [SerializeField] private string source;
        [SerializeField] private EchoCategory category;
        [SerializeField] private string abilityUnlockId;
        [SerializeField] private string narrativeFlag;
        [SerializeField] private ArchiveReconstructionDefinition reconstruction;
        public string Id => stableId;
        public string DisplayName => displayName;
        public string Description => description;
        public string Reflection => reflection;
        public string Lore => lore + (reconstruction != null ? "\n\n" + reconstruction.ClueFor(this) : "");
        public string Source => source;
        public EchoCategory Category => category;
        public string AbilityUnlockId => abilityUnlockId;
        public string NarrativeFlag => narrativeFlag;
    }
}
