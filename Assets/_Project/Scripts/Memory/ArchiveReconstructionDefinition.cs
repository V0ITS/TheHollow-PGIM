using System;
using UnityEngine;

namespace TheHollowBelow.Memory
{
    public enum ArchiveSymbol { Shield, Eye, Flame }

    [CreateAssetMenu(menuName = "The Hollow Below/Archive Reconstruction")]
    public sealed class ArchiveReconstructionDefinition : ScriptableObject
    {
        [SerializeField] private MemoryEchoDefinition shieldFragment;
        [SerializeField] private MemoryEchoDefinition eyeFragment;
        [SerializeField] private MemoryEchoDefinition flameFragment;
        [SerializeField] private ArchiveSymbol[] sequence = { ArchiveSymbol.Shield, ArchiveSymbol.Eye, ArchiveSymbol.Flame };
        public int Length => sequence.Length;
        public ArchiveSymbol Step(int index) => sequence[index];
        public MemoryEchoDefinition Fragment(ArchiveSymbol symbol) => symbol == ArchiveSymbol.Shield ? shieldFragment : symbol == ArchiveSymbol.Eye ? eyeFragment : flameFragment;
        public string SequenceText => string.Join(" → ", sequence);
        public string ClueFor(MemoryEchoDefinition fragment)
        {
            foreach (ArchiveSymbol symbol in Enum.GetValues(typeof(ArchiveSymbol)))
                if (Fragment(symbol) == fragment)
                    return "Symbol: " + symbol + ". " + (symbol == ArchiveSymbol.Shield
                        ? "The barrier had already been raised when the chroniclers began recording the names."
                        : symbol == ArchiveSymbol.Eye
                        ? "The record was made after the barrier, but before the last keeper took his lonely watch."
                        : "The keeper took his watch only after the record was entrusted to stone.") +
                        " Compare the three accounts in the Journal; restore events, not the order in which you found them.";
            return "";
        }
        public int CollectedCount(PlayerMemory memory)
        {
            int count = 0;
            foreach (ArchiveSymbol symbol in Enum.GetValues(typeof(ArchiveSymbol)))
                if (Fragment(symbol) != null && memory.IsCollected(Fragment(symbol).Id)) count++;
            return count;
        }
        public void Validate()
        {
            if (sequence == null || sequence.Length != 3 || shieldFragment == null || eyeFragment == null || flameFragment == null ||
                string.IsNullOrWhiteSpace(shieldFragment.Id) || string.IsNullOrWhiteSpace(eyeFragment.Id) || string.IsNullOrWhiteSpace(flameFragment.Id) ||
                shieldFragment.Id == eyeFragment.Id || shieldFragment.Id == flameFragment.Id || eyeFragment.Id == flameFragment.Id)
                throw new InvalidOperationException("Archive requires three distinct fragment IDs and three symbols.");
            foreach (ArchiveSymbol symbol in Enum.GetValues(typeof(ArchiveSymbol)))
                if (Array.IndexOf(sequence, symbol) < 0) throw new InvalidOperationException("Archive sequence must contain Shield, Eye, Flame once each.");
            if (sequence[0] != ArchiveSymbol.Shield || sequence[1] != ArchiveSymbol.Eye || sequence[2] != ArchiveSymbol.Flame)
                throw new InvalidOperationException("Archive chronology clues require the canonical Shield, Eye, Flame order.");
        }
    }
}
