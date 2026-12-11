using System;
using UnityEngine;

namespace TheHollowBelow.Memory
{
    public enum ArchiveSymbol { Shield, Eye, Flame }

    public static class ArchiveSymbolText
    {
        // Player-facing names of the three archive symbols (Indonesian).
        public static string Label(this ArchiveSymbol symbol) => symbol == ArchiveSymbol.Shield ? "Perisai" : symbol == ArchiveSymbol.Eye ? "Mata" : "Api";
    }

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
                    return "Simbol: " + symbol.Label() + ". " + (symbol == ArchiveSymbol.Shield
                        ? "Penghalang sudah berdiri ketika para penulis kronik mulai mencatat nama-nama itu."
                        : symbol == ArchiveSymbol.Eye
                        ? "Catatan itu dibuat setelah penghalang berdiri, tetapi sebelum penjaga terakhir memulai jaga sepinya."
                        : "Sang penjaga baru mulai berjaga setelah catatan itu dipahatkan pada batu.") +
                        " Bandingkan ketiga kesaksian di Jurnal; susun urutan peristiwanya, bukan urutan kamu menemukannya.";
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
