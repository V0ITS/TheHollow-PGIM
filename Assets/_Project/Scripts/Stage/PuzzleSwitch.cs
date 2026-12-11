using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.World;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    // Environmental switch for the remodelled dungeon (Remodel26): counterweights, a shortcut bar and a hidden
    // ledger. A switch stays pulled once used; every gate it lists opens when the switch AND all its partners are
    // pulled, so a two-chain portcullis needs both chains while a one-way shortcut needs just its own bar. State is
    // written into the region's RegionState ("switch.<key>") so shrine saves, loads and retries keep it.
    public sealed class PuzzleSwitch : StageInteractable
    {
        [SerializeField] private string stateKey;
        [SerializeField] private string action = "Pull the chain";
        [SerializeField, TextArea] private string pulledMessage;
        [SerializeField, TextArea] private string completeMessage;
        [SerializeField] private PuzzleSwitch[] partners = new PuzzleSwitch[0];
        [SerializeField] private StageGate[] opens = new StageGate[0];
        [SerializeField] private Transform handle;
        [SerializeField] private Vector3 handleOff = new Vector3(35, 0, 0), handleOn = new Vector3(-45, 0, 0);
        [SerializeField] private Vector3 handleSlide;
        // Optional one-way rule: the player must stand on the side this (world) direction points to.
        [SerializeField] private Vector3 onlyFrom;
        [SerializeField] private string wrongSideMessage = "The bar is on the other side.";
        [SerializeField, Min(.5f)] private float interactionRadius = 2.3f;
        [SerializeField] private Light cue;
        // Hints that only make sense while the mechanism is unsolved ("barred", "two chains") hide once it is.
        [SerializeField] private GameObject[] hideWhenDone = new GameObject[0];
        private float pose, cueBase = -1;
        private Vector3 handleRest;
        private bool restCaptured;
        public bool On { get; private set; }
        public string Key => stateKey;
        public override string Prompt => action;
        public override string InputPrompt => "[E] " + action + " | [Square]";
        public override bool IsAvailable => !On;
        public override float GetInteractionRadius(float defaultRadius) => interactionRadius;
        private void Awake() { CaptureRest(); pose = On ? 1 : 0; Apply(); }
        private void CaptureRest() { if (restCaptured || handle == null) return; handleRest = handle.localPosition; restCaptured = true; }
        private bool AllPulled => On && partners.All(p => p != null && p.On);
        private IStageStatus Status => GetComponentInParent<WorldRegion>(true)?.Status;
        public override void Interact()
        {
            var status = Status; var player = status?.Player;
            if (On || player == null || player.State != CombatState.Normal || Time.timeScale <= 0) return;
            if (onlyFrom.sqrMagnitude > .01f && Vector3.Dot(player.transform.position - transform.position, onlyFrom) < 0)
            { status.Notify(wrongSideMessage, 4); return; }
            On = true;
            if (AllPulled)
            {
                foreach (var gate in opens) if (gate != null) gate.Open();
                if (!string.IsNullOrEmpty(completeMessage)) status.Notify(completeMessage, 7);
            }
            else
            {
                int pulled = 1 + partners.Count(p => p != null && p.On), total = 1 + partners.Length;
                status.Notify(pulledMessage + (total > 1 ? $" ({pulled}/{total})" : ""), 7);
            }
        }
        private void Update()
        {
            pose = Mathf.MoveTowards(pose, On ? 1 : 0, Time.deltaTime * 2.2f); Apply();
            bool done = AllPulled; foreach (var h in hideWhenDone) if (h != null && h.activeSelf == done) h.SetActive(!done);
            if (cue != null)
            {
                if (cueBase < 0) cueBase = cue.intensity;
                cue.intensity = On ? Mathf.MoveTowards(cue.intensity, cueBase * .25f, Time.deltaTime * cueBase)
                    : cueBase * (.85f + .15f * Mathf.Sin(Time.time * 2.4f));
            }
        }
        private void Apply()
        {
            if (handle == null) return; CaptureRest();
            float t = Mathf.SmoothStep(0, 1, pose);
            handle.localRotation = Quaternion.Euler(Vector3.Lerp(handleOff, handleOn, t));
            handle.localPosition = handleRest + handleSlide * t;
        }
        public void CaptureWorld(RegionState state) { if (!string.IsNullOrEmpty(stateKey)) state.Set("switch." + stateKey, On ? 1 : 0); }
        public void RestoreWorld(RegionState state)
        {
            if (string.IsNullOrEmpty(stateKey)) return;
            On = state.Get("switch." + stateKey) != 0; pose = On ? 1 : 0; Apply();
        }
        // Called after every switch in the region is restored so shared gates see their partners' final state.
        public void RestoreGates() { foreach (var gate in opens) if (gate != null) gate.RestoreWorldState(AllPulled); }
    }
}
