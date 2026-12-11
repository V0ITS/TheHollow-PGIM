using UnityEngine;

namespace TheHollowBelow.Stage
{
    // Re-readable environmental text through the existing interaction/feedback channel.
    public sealed class StageClue : StageInteractable
    {
        [SerializeField] private MonoBehaviour stage;
        [SerializeField] private string title;
        [SerializeField, TextArea] private string text;
        [SerializeField] private bool contextualHint;
        public override string Prompt => "Inspect " + title;
        public override bool IsAvailable => !((IStageStatus)stage).IsComplete;
        public string Text => contextualHint && stage is Stage02Progress drowned ? drowned.ContextHint :
            contextualHint && stage is Stage03Progress archive ? archive.ContextHint : text;
        public override void Interact()
        {
            var status = (IStageStatus)stage;
            if (Time.timeScale <= 0 || status.Player.GetComponent<Combat.Health>().IsDead) return;
            status.Notify(Text, 20); ResolveLedger.Read(gameObject.scene.name + "/" + name);
        }
    }
}
