using System.Collections.Generic;
using TheHollowBelow.Combat;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using UnityEngine;
using UnityEngine.Rendering;

namespace TheHollowBelow.Player
{
    // Death leaves the experience gathered toward the next level where Ethan fell, as a pale ember stain.
    // Touch it to reclaim; fall again first and it is lost for good.
    public sealed class LostEchoes : MonoBehaviour
    {
        public static LostEchoes Instance { get; private set; }
        private Health health;
        private PlayerRpg rpg;
        private bool deathSeen;
        private Vector3 pendingAt;
        private LostEchoStain stain;
        public int StainAmount => stain != null ? stain.Amount : 0;
        public Vector3 StainPosition => stain != null ? stain.transform.position : Vector3.zero;
        public int Reclaimed { get; private set; }
        public int Lost { get; private set; }

        private void Awake() { health = GetComponent<Health>(); rpg = GetComponent<PlayerRpg>(); Instance = this; }
        private void OnDestroy() { if (Instance == this) Instance = null; ClearStain(); }

        private void Update()
        {
            if (health.IsDead)
            {
                if (!deathSeen)
                {
                    deathSeen = true; pendingAt = transform.position;
                    if (stain != null) { Lost += stain.Amount; ClearStain(); } // the earlier stain fades forever
                }
                return;
            }
            bool restoring = TheHollowBelow.World.WorldSession.Instance != null && TheHollowBelow.World.WorldSession.Instance.Restoring;
            if (deathSeen && !restoring && Time.timeScale > 0)
            {
                deathSeen = false;
                // Respawn rewinds to the checkpoint snapshot (later gains are already undone by the timeline);
                // the experience that snapshot carried toward the next level stays where Ethan fell.
                int amount = rpg != null ? rpg.ForfeitExperience() : 0;
                if (amount > 0) Spawn(pendingAt, amount);
            }
        }

        public void Spawn(Vector3 at, int amount)
        {
            ClearStain();
            if (amount <= 0) return;
            if (Physics.Raycast(at + Vector3.up * 1.5f, Vector3.down, out var hit, 6f, ~0, QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<Health>() == null) at = hit.point;
            var go = new GameObject("Lost Echoes"); go.transform.position = at;
            stain = go.AddComponent<LostEchoStain>(); stain.Amount = amount; stain.Owner = this;
            StageInteraction.Roaming.Add(stain);
        }
        public void ClearStain()
        {
            if (stain == null) return;
            StageInteraction.Roaming.Remove(stain); Destroy(stain.gameObject); stain = null;
        }
        internal void Reclaim(LostEchoStain s)
        {
            if (s != stain || rpg == null) return;
            int amount = s.Amount; s.Amount = 0; rpg.Reclaim(amount); Reclaimed += amount; ClearStain(); // spent at once, not at frame end
            TheHollowBelow.Save.SaveSystem.Notify("ECHO DIREBUT KEMBALI", "+" + amount + " EXP kembali kepadamu.", true, 3.5f);
            var clip = TheHollowBelow.UI.HollowAudioKit.Pick("pickup"); if (clip != null) AudioSource.PlayClipAtPoint(clip, transform.position, .6f * TheHollowBelow.UI.PresentationSettings.Sfx);
        }
        public void ResetJourney() { ClearStain(); deathSeen = false; }
    }

    public sealed class LostEchoStain : StageInteractable
    {
        public int Amount;
        internal LostEchoes Owner;
        private Light glow;
        public override string Prompt => "Rebut kembali echo yang hilang (" + Amount + " EXP)";
        public override bool IsAvailable => Owner != null && Amount > 0;
        public override float GetInteractionRadius(float defaultRadius) => 2.2f;
        public override void Interact() { if (IsAvailable) Owner.Reclaim(this); }
        private void Start()
        {
            glow = new GameObject("glow").AddComponent<Light>(); glow.transform.SetParent(transform, false); glow.transform.localPosition = Vector3.up * .5f;
            glow.type = LightType.Point; glow.color = new Color(.9f, .35f, .2f); glow.range = 3.5f; glow.shadows = LightShadows.None;
            var material = Resources.Load<Material>("HollowVFX/VfxAdditive"); if (material == null) return;
            var ps = gameObject.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.loop = true; main.startLifetime = new ParticleSystem.MinMaxCurve(1, 2.2f); main.startSpeed = new ParticleSystem.MinMaxCurve(.1f, .5f);
            main.startSize = new ParticleSystem.MinMaxCurve(.05f, .13f); main.startColor = new ParticleSystem.MinMaxGradient(new Color(1, .45f, .25f), new Color(.85f, .2f, .15f));
            main.gravityModifier = -.08f; main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = 60;
            var emission = ps.emission; emission.rateOverTime = 16; var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Circle; shape.radius = .35f; shape.rotation = new Vector3(90, 0, 0);
            var color = ps.colorOverLifetime; color.enabled = true; var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .25f), new GradientAlphaKey(0, 1) }); color.color = g;
            var r = GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = material; r.shadowCastingMode = ShadowCastingMode.Off; ps.Play();
        }
        private void Update() { if (glow != null) glow.intensity = 1.4f + .5f * Mathf.Sin(Time.time * 3f); }
    }
}
