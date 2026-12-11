using TheHollowBelow.Combat;
using TheHollowBelow.Memory;
using TheHollowBelow.RPG;
using TheHollowBelow.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace TheHollowBelow.Stage
{
    // Quest state for the Keeper of Names (saved with the journey).
    //  0 unmet · 1 asked for three memories · 2 rewarded (lantern oil: +1 potion at every rest) · 3 every memory returned, name restored.
    public static class KeeperQuest
    {
        public static int Stage;
        public static int Line;
        public static int PotionBonus => Stage >= 2 ? 1 : 0;
        public static void Reset() { Stage = 0; Line = 0; }
    }

    // A weathered stag statue near the Awakening shrine, inhabited by the voice of the Hollow's last Keeper of Names.
    public sealed class KeeperOfNames : StageInteractable
    {
        public const string PrefabPath = "HollowNPC/KeeperStatue";
        private WorldRegion region;
        private Light glow;
        private AudioSource voice;
        private float pulse;

        private static readonly string[] Intro =
        {
            "A stranger who still knows his own name... how rare. I was the Keeper of Names, before the Hollow ate mine.",
            "The guardians below have forgotten why they guard. Their memories drift loose as echoes. Listen for the hum; it is how the lost call out.",
            "Bring three of them back into the light. Carry them, and I will give you something to carry in return.",
        };
        private static readonly string[] Musings =
        {
            "The Ember Shrines remember every traveller who kneels. Rest, and the flame will carry you between them.",
            "A guard that breaks is a door that opens. Turn their blows aside until their footing fails.",
            "When you fall, the Hollow keeps what you were becoming. Return to where you fell before it forgets you entirely.",
        };

        public static KeeperOfNames Place(WorldRegion region, Checkpoint near, Vector3 avoid)
        {
            var origin = near.SpawnPoint.position;
            var spot = TheHollowBelow.Save.SaveShrine.FindSpot(near.transform, origin, avoid, new[] { 3.2f, 4f, 2.6f });
            var root = new GameObject("KeeperOfNames"); root.transform.SetParent(near.transform.parent, true);
            var face = origin - spot; face.y = 0;
            root.transform.SetPositionAndRotation(spot, face.sqrMagnitude > .01f ? Quaternion.LookRotation(face.normalized) : near.transform.rotation);
            var art = Resources.Load<GameObject>(PrefabPath);
            if (art != null) { var v = Instantiate(art, root.transform, false); v.name = "Art"; }
            var keeper = root.AddComponent<KeeperOfNames>(); keeper.region = region; return keeper;
        }

        public override string Prompt => KeeperQuest.Stage == 0 ? "Listen to the weathered stag" : "Speak with the Keeper of Names";
        public override float GetInteractionRadius(float defaultRadius) => 3f;
        public override bool IsAvailable => region != null && region.GameplayActive && WorldSession.Instance != null && !WorldSession.Instance.Restoring &&
            !WorldSession.Instance.Player.GetComponent<Health>().IsDead;

        public override void Interact()
        {
            if (!IsAvailable) return;
            var player = WorldSession.Instance.Player; var memory = player.GetComponent<PlayerMemory>();
            string line;
            switch (KeeperQuest.Stage)
            {
                case 0:
                    line = Intro[Mathf.Clamp(KeeperQuest.Line, 0, Intro.Length - 1)];
                    if (++KeeperQuest.Line >= Intro.Length) { KeeperQuest.Stage = 1; KeeperQuest.Line = 0; }
                    break;
                case 1:
                    if (memory != null && memory.Count >= 3)
                    {
                        KeeperQuest.Stage = 2; KeeperQuest.Line = 0; player.GetComponent<PlayerRpg>()?.RefillPotions();
                        line = "Three voices... I hear them through you. Take my lantern oil: from now on every shrine rekindles one more draught for you.";
                        TheHollowBelow.Save.SaveSystem.Notify("QUEST COMPLETE — THREE VOICES", "Healing potions restored at shrines: 3 → 4", true, 5);
                    }
                    else line = "Only " + (memory != null ? memory.Count : 0) + " of three. The hum is softer than it seems; follow it where the dark is quietest.";
                    break;
                case 2:
                    if (memory != null && memory.Count >= 6)
                    {
                        KeeperQuest.Stage = 3; ResolveLedger.Read("keeper/aldren");
                        line = "Every voice returned. Should you stand before the Heart, it will know you. My name... I think it was Aldren. Thank you, Ethan.";
                        TheHollowBelow.Save.SaveSystem.Notify("QUEST COMPLETE — THE KEEPER'S NAME", "Aldren remembers. The seal will remember you.", true, 5);
                    }
                    else
                    {
                        float lean = ResolveLedger.Vigil(memory) - ResolveLedger.Hunger();
                        line = KeeperQuest.Line % 2 == 1
                            ? (lean < ResolveLedger.SealMargin * .5f ? "You smell of ash and haste. The Hollow lets the hungry leave... and keeps what they leave behind." : "You carry them gently. The seal remembers those who remember.")
                            : Musings[(KeeperQuest.Line / 2) % Musings.Length];
                        KeeperQuest.Line++;
                    }
                    break;
                default: line = "Aldren rests easier now. Go on, Ethan. Whatever waits below, you did not walk it alone."; break;
            }
            region.Status.Notify("Keeper of Names: “" + line + "”", 9);
            pulse = 1;
        }

        private void Start()
        {
            var anchor = new GameObject("Keeper presence").transform; anchor.SetParent(transform, false); anchor.localPosition = Vector3.up * 1.8f;
            glow = anchor.gameObject.AddComponent<Light>(); glow.type = LightType.Point; glow.color = new Color(.95f, .8f, .5f); glow.range = 5; glow.shadows = LightShadows.None;
            var material = Resources.Load<Material>("HollowVFX/VfxAdditive");
            if (material != null)
            {
                var ps = anchor.gameObject.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var main = ps.main; main.loop = true; main.startLifetime = new ParticleSystem.MinMaxCurve(2, 4); main.startSpeed = new ParticleSystem.MinMaxCurve(.05f, .2f);
                main.startSize = new ParticleSystem.MinMaxCurve(.03f, .08f); main.startColor = new ParticleSystem.MinMaxGradient(new Color(1, .9f, .6f), new Color(.9f, .75f, .45f, .6f));
                main.gravityModifier = -.02f; main.simulationSpace = ParticleSystemSimulationSpace.World;
                var emission = ps.emission; emission.rateOverTime = 7; var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Sphere; shape.radius = .9f;
                var color = ps.colorOverLifetime; color.enabled = true; var g = new Gradient();
                g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .3f), new GradientAlphaKey(0, 1) }); color.color = g;
                var r = ps.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = material; r.shadowCastingMode = ShadowCastingMode.Off; ps.Play();
            }
        }
        private void Update()
        {
            if (glow == null) return;
            pulse = Mathf.MoveTowards(pulse, 0, Time.deltaTime * .6f);
            glow.intensity = .9f + .25f * Mathf.Sin(Time.time * 1.3f) + pulse * 2.5f;
        }
    }
}
