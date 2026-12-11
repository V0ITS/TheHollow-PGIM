using TheHollowBelow.Memory;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    public sealed class SealReadingInteractable : StageInteractable
    {
        [SerializeField] private SealInterpretation reading;
        [SerializeField] private bool inspect;
        [SerializeField] private ArchiveSymbol symbol;
        public bool IsInspection => inspect;
        public ArchiveSymbol Symbol => symbol;
        public override string Prompt => inspect ? "Inspect optional inscription" : "Interpret " + symbol;
        public override bool IsAvailable => reading.CanRead && (inspect || !reading.Solved);
        public override void Interact() { if (inspect) { reading.Inspect(); ResolveLedger.Read(gameObject.scene.name + "/" + name); } else reading.Select(symbol); }
    }
}
