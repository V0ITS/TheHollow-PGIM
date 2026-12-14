using TheHollowBelow.Combat;
using TheHollowBelow.Stage;
using TheHollowBelow.World;
using UnityEngine;

namespace TheHollowBelow.Save
{
    // Ember Shrine: one per checkpoint. Resting restores health, commits the checkpoint and writes the active save slot.
    public sealed class SaveShrine : StageInteractable
    {
        public const string PrefabPath = "HollowSave/SaveShrine";
        public WorldRegion Region { get; private set; }
        public Checkpoint Checkpoint { get; private set; }
        public string CheckpointId { get; private set; }
        public int RestCount { get; private set; }
        private Light flame;
        private float flare, seed;
        private const float BaseIntensity = 1.7f;

        public override string Prompt => "Beristirahat di Ember Shrine (simpan permainan)";
        public override string InputPrompt => "E / Square — " + Prompt;
        public override float GetInteractionRadius(float defaultRadius) => 2.9f;
        public override bool IsAvailable
        {
            get
            {
                var session = WorldSession.Instance;
                return session != null && Region != null && Region.GameplayActive && !session.Restoring && !SaveSystem.Restoring
                    && !session.Player.GetComponent<Health>().IsDead;
            }
        }

        public override void Interact()
        {
            var session = WorldSession.Instance;
            if (!IsAvailable) return;
            string where = Region.Status.Title + " — " + SaveSystem.Pretty(CheckpointId);
            if (!session.RestAt(Checkpoint))
            { SaveSystem.Notify("API BERKEDIP", "Musuh bergerak di dekat sini atau jalannya belum stabil. Coba lagi sebentar lagi.", false); return; }
            RestCount++; flare = 1; TheHollowBelow.Stage.ResolveLedger.ShrineRests++; ShrineNetwork.Attune(Region.Id, CheckpointId);
            var restClip = TheHollowBelow.UI.HollowAudioKit.Pick("rest"); if (restClip != null) AudioSource.PlayClipAtPoint(restClip, transform.position + Vector3.up, .6f * TheHollowBelow.UI.PresentationSettings.Sfx);
            // The save result is shown inside the shrine panel itself (no separate toast stacked over it).
            bool saved = SaveSystem.Write(SaveSystem.ActiveSlot, session.CaptureSave(), out string error);
            var hud = Object.FindAnyObjectByType<TheHollowBelow.UI.Stage01HUD>();
            if (hud != null) hud.OpenShrineMenu(this, saved, error);
            else if (saved) SaveSystem.Notify("PROGRES TERSIMPAN", "Slot " + (SaveSystem.ActiveSlot + 1) + "  ·  " + where, true);
            else SaveSystem.Notify("CHECKPOINT DIPASANG — GAGAL MENYIMPAN", error, false, 5);
        }

        private void Update()
        {
            if (flame == null) return;
            flare = Mathf.MoveTowards(flare, 0, Time.unscaledDeltaTime * .6f);
            float flicker = Mathf.PerlinNoise(seed, Time.time * 2.3f) * .45f;
            flame.intensity = BaseIntensity + flicker + flare * 4.5f;
            flame.range = 6.5f + flare * 4;
        }

        public static SaveShrine Place(WorldRegion region, string id, Checkpoint checkpoint)
        {
            if (region == null || checkpoint == null) return null;
            Physics.SyncTransforms();
            var origin = checkpoint.SpawnPoint.position;
            var spot = FindSpot(checkpoint.transform, origin);
            var face = origin - spot; face.y = 0;
            var root = new GameObject("EmberShrine_" + id);
            root.transform.SetParent(checkpoint.transform.parent, true);
            root.transform.SetPositionAndRotation(spot, face.sqrMagnitude > .01f ? Quaternion.LookRotation(face.normalized) : checkpoint.transform.rotation);
            var art = Resources.Load<GameObject>(PrefabPath);
            if (art != null)
            {
                var visual = Instantiate(art, root.transform, false); visual.name = "Art";
                visual.transform.localPosition = Vector3.zero; visual.transform.localRotation = Quaternion.identity;
            }
            var lightObject = new GameObject("Ember flame"); lightObject.transform.SetParent(root.transform, false);
            lightObject.transform.localPosition = new Vector3(0, 1.35f, 0);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Point; light.color = new Color(1f, .55f, .22f); light.range = 6.5f; light.intensity = BaseIntensity; light.shadows = LightShadows.None;
            var fire = lightObject.AddComponent<AudioSource>(); fire.clip = TheHollowBelow.UI.HollowAudioKit.Loop("amb_fire");
            fire.loop = true; fire.playOnAwake = false; fire.spatialBlend = 1; fire.rolloffMode = AudioRolloffMode.Linear; fire.minDistance = 1; fire.maxDistance = 11; fire.dopplerLevel = 0;
            fire.volume = .4f * TheHollowBelow.UI.PresentationSettings.Sfx; if (fire.clip != null) { fire.Play(); fire.time = Random.value * fire.clip.length * .9f; }
            var shrine = root.AddComponent<SaveShrine>();
            shrine.Region = region; shrine.Checkpoint = checkpoint; shrine.CheckpointId = id; shrine.flame = light; shrine.seed = Random.value * 10;
            return shrine;
        }

        // Prefer a free, level, visible spot beside the checkpoint so respawning never overlaps the altar.
        internal static Vector3 FindSpot(Transform anchor, Vector3 origin, Vector3? avoid = null, float[] distances = null)
        {
            Vector3 right = anchor.right, forward = anchor.forward;
            var directions = new[] { right, -right, -forward, forward, (right - forward).normalized, (-right - forward).normalized, (right + forward).normalized, (-right + forward).normalized };
            foreach (float distance in distances ?? new[] { 2.3f, 3f, 1.8f })
                foreach (var direction in directions)
                {
                    var probe = origin + direction * distance;
                    if (avoid.HasValue && Vector3.Distance(probe, avoid.Value) < 2.8f) continue;
                    if (!Physics.Raycast(probe + Vector3.up * 1.6f, Vector3.down, out var hit, 3.2f, ~0, QueryTriggerInteraction.Ignore)) continue;
                    if (hit.collider.GetComponentInParent<Health>() != null || Mathf.Abs(hit.point.y - origin.y) > .6f) continue;
                    if (Physics.CheckBox(hit.point + Vector3.up * 1.05f, new Vector3(.6f, .85f, .6f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore)) continue;
                    if (Physics.Linecast(origin + Vector3.up * .9f, hit.point + Vector3.up * .9f, ~0, QueryTriggerInteraction.Ignore)) continue;
                    return hit.point;
                }
            return origin + right * 2.3f;
        }
    }
}
