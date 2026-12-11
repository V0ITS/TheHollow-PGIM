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
            "Orang asing yang masih ingat namanya sendiri... langka sekali. Dulu aku Keeper of Names, sebelum Hollow menelan namaku.",
            "Para penjaga di bawah sana sudah lupa mengapa mereka berjaga. Ingatan mereka terlepas dan melayang sebagai echo. Dengarkan dengungnya; begitulah yang tersesat memanggil.",
            "Bawa tiga di antaranya kembali ke cahaya. Bawalah mereka, dan aku akan memberimu sesuatu sebagai balasannya.",
        };
        private static readonly string[] Musings =
        {
            "Ember Shrine mengingat setiap pengembara yang berlutut. Beristirahatlah, dan apinya akan membawamu dari satu shrine ke shrine lain.",
            "Pertahanan yang runtuh adalah pintu yang terbuka. Tangkis serangan mereka sampai kuda-kuda mereka goyah.",
            "Saat kamu tumbang, Hollow menyimpan apa yang sedang kamu bangun. Kembalilah ke tempatmu tumbang sebelum ia melupakanmu sepenuhnya.",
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

        public override string Prompt => KeeperQuest.Stage == 0 ? "Dengarkan rusa tua itu" : "Bicara dengan Keeper of Names";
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
                        line = "Tiga suara... aku mendengarnya melalui dirimu. Ambillah minyak lenteraku: mulai sekarang setiap shrine akan mengisi satu ramuan lagi untukmu.";
                        TheHollowBelow.Save.SaveSystem.Notify("MISI SELESAI — TIGA SUARA", "Ramuan penyembuh yang dipulihkan di shrine: 3 → 4", true, 5);
                    }
                    else line = "Baru " + (memory != null ? memory.Count : 0) + " dari tiga. Dengungnya lebih lirih daripada kelihatannya; ikuti ke tempat gelap yang paling sunyi.";
                    break;
                case 2:
                    if (memory != null && memory.Count >= 6)
                    {
                        KeeperQuest.Stage = 3; ResolveLedger.Read("keeper/aldren");
                        line = "Semua suara telah kembali. Jika kelak kamu berdiri di hadapan Heart, ia akan mengenalmu. Namaku... kurasa Aldren. Terima kasih, Ethan.";
                        TheHollowBelow.Save.SaveSystem.Notify("MISI SELESAI — NAMA SANG PENJAGA", "Aldren kembali ingat. Segel itu akan mengingatmu.", true, 5);
                    }
                    else
                    {
                        float lean = ResolveLedger.Vigil(memory) - ResolveLedger.Hunger();
                        line = KeeperQuest.Line % 2 == 1
                            ? (lean < ResolveLedger.SealMargin * .5f ? "Kamu berbau abu dan ketergesaan. Hollow membiarkan yang serakah pergi... dan menyimpan apa yang mereka tinggalkan." : "Kamu membawa mereka dengan lembut. Segel itu mengingat mereka yang mau mengingat.")
                            : Musings[(KeeperQuest.Line / 2) % Musings.Length];
                        KeeperQuest.Line++;
                    }
                    break;
                default: line = "Aldren kini beristirahat lebih tenang. Lanjutkan, Ethan. Apa pun yang menunggu di bawah, kamu tidak menempuhnya sendirian."; break;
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
