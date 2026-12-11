using TheHollowBelow.Combat;
using UnityEngine;
using UnityEngine.Rendering;

namespace TheHollowBelow.Player
{
    // Presentation-only combat effects: hit sparks, parry flash, stance break, deathblow, ash on death,
    // dodge dust, weapon trail, hit-stop and camera trauma. Listens to existing events; never changes outcomes.
    [DefaultExecutionOrder(200)]
    public sealed class CombatVFX : MonoBehaviour
    {
        private PlayerCombat combat;
        private ParrySystem parry;
        private Material additive, smoke;
        private ParticleSystem sparks, flash, ash, embers, dust, ring;
        private Light flashLight;
        private float lightUntil, lightPeak;
        private TrailRenderer trail;
        private Transform trailWeapon;
        private WeaponVisualPolish weapons;
        private float hitStopUntil, hitStopScale = 1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install() { UnityEngine.SceneManagement.SceneManager.sceneLoaded += (s, m) => Attach(); Attach(); }
        private static void Attach()
        {
            foreach (var player in FindObjectsByType<PlayerCombat>(FindObjectsSortMode.None))
            {
                if (!player.TryGetComponent<CombatVFX>(out _)) player.gameObject.AddComponent<CombatVFX>();
                if (!player.TryGetComponent<LockOnSystem>(out _)) player.gameObject.AddComponent<LockOnSystem>();
                if (!player.TryGetComponent<EmberSkill>(out _) && player.TryGetComponent<TheHollowBelow.Memory.EchoEnergy>(out _)) player.gameObject.AddComponent<EmberSkill>();
                if (!player.TryGetComponent<LostEchoes>(out _) && player.TryGetComponent<TheHollowBelow.RPG.PlayerRpg>(out _)) player.gameObject.AddComponent<LostEchoes>();
            }
        }

        private void Awake()
        {
            combat = GetComponent<PlayerCombat>(); parry = GetComponent<ParrySystem>(); weapons = GetComponentInChildren<WeaponVisualPolish>(true);
            additive = Resources.Load<Material>("HollowVFX/VfxAdditive"); smoke = Resources.Load<Material>("HollowVFX/VfxSmoke");
            var root = new GameObject("Combat VFX").transform;
            // Crisp streak and star textures (Kenney CC0) instead of the round soft glow for sparks and flashes.
            var streak = HollowVfx.Additive("trace_06"); var star = HollowVfx.Additive("star_06");
            sparks = System("Hit sparks", root, streak != null ? streak : additive, 60, true);
            flash = System("Parry flash", root, star != null ? star : additive, 12, false);
            ash = System("Crimson ash", root, smoke, 120, false);
            embers = System("Death embers", root, additive, 160, false);
            dust = System("Dodge dust", root, smoke, 40, false);
            ring = System("Stance ring", root, streak != null ? streak : additive, 48, true);
            flashLight = new GameObject("Impact light").AddComponent<Light>(); flashLight.transform.SetParent(root, false);
            flashLight.type = LightType.Point; flashLight.range = 7; flashLight.intensity = 0; flashLight.shadows = LightShadows.None;
            if (additive != null)
            {
                trail = new GameObject("Weapon trail").AddComponent<TrailRenderer>();
                var smear = SmearMaterial();
                trail.sharedMaterial = smear != null ? smear : additive; trail.time = .09f; trail.minVertexDistance = .02f; trail.emitting = false;
                trail.alignment = LineAlignment.TransformZ; trail.textureMode = LineTextureMode.Stretch; trail.numCapVertices = 0;
                trail.widthCurve = new AnimationCurve(new Keyframe(0, 1), new Keyframe(1, .35f)); trail.shadowCastingMode = ShadowCastingMode.Off; trail.receiveShadows = false;
                TintTrail(false);
            }
        }

        // Soft band across the ribbon width (bright through the middle, fading at the edges); the length fade comes
        // from the trail gradient. Streak textures (trace_06) are vertical and only light a sliver of a trail.
        private Material SmearMaterial()
        {
            if (additive == null) return null;
            var tex = new Texture2D(8, 32, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "Blade smear" };
            for (int y = 0; y < 32; y++) { float v = y / 31f, a = Mathf.Pow(Mathf.Sin(v * Mathf.PI), 1.6f); for (int x = 0; x < 8; x++) tex.SetPixel(x, y, new Color(1, 1, 1, a)); }
            tex.Apply(false, true);
            var m = new Material(additive) { name = "Vfx blade smear" }; if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex); if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
            return m;
        }
        // Pale steel smear; Echo strikes keep their blue identity.
        private void TintTrail(bool echo)
        {
            if (trail == null) return;
            Color head = echo ? new Color(.45f, .8f, 1f) : new Color(.92f, .9f, .86f), tail = echo ? new Color(.2f, .55f, .9f) : new Color(.85f, .72f, .58f);
            var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(head, 0), new GradientColorKey(tail, 1) }, new[] { new GradientAlphaKey(echo ? .4f : .3f, 0), new GradientAlphaKey(0, 1) });
            trail.colorGradient = g;
        }
        private static ParticleSystem System(string name, Transform parent, Material material, int max, bool stretched)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.playOnAwake = false; main.loop = false; main.maxParticles = max; main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission; emission.enabled = false;
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Sphere; shape.radius = .08f;
            var color = ps.colorOverLifetime; color.enabled = true;
            var fade = new Gradient(); fade.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) });
            color.color = fade;
            var renderer = go.GetComponent<ParticleSystemRenderer>(); renderer.sharedMaterial = material; renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.renderMode = stretched ? ParticleSystemRenderMode.Stretch : ParticleSystemRenderMode.Billboard;
            if (stretched) { renderer.velocityScale = .06f; renderer.lengthScale = 1.2f; }
            return ps;
        }

        private static CombatVFX instance;
        public static void Flare(Vector3 at, Vector3 forward) { if (instance != null) instance.EmberFlare(at, forward); }
        private void EmberFlare(Vector3 at, Vector3 forward)
        {
            EmberWave(at, forward);
            Burst(sparks, at + forward * .6f, 26, new Color(1, .8f, .45f), new Color(1, .35f, .1f), 4, 9, .04f, .1f, .2f, .5f, .3f, .5f);
            Burst(embers, at + forward * 1.4f, 40, new Color(1, .6f, .25f), new Color(.9f, .3f, .08f), .8f, 3.5f, .05f, .12f, .4f, 1f, -.1f, .9f);
            Flash(at + forward, new Color(1, .55f, .2f), 6, .3f); ThirdPersonCamera.Shake(.1f, .3f);
            var clip = TheHollowBelow.UI.HollowAudioKit.Pick("rest"); if (clip != null) AudioSource.PlayClipAtPoint(clip, at, .55f * TheHollowBelow.UI.PresentationSettings.Sfx);
        }

        // Shape of the flare: a fan of shrine fire that sweeps out across the skill's real arc and range (EmberSkill.Arc/Range),
        // led by two burning crescents, with a hand flash at the release point.
        public static void EmberWave(Vector3 at, Vector3 forward)
        {
            forward = Vector3.ProjectOnPlane(forward, Vector3.up).normalized; if (forward.sqrMagnitude < .01f) return;
            var fx = HollowVfx.OneShot("Ember flare wave", at, Quaternion.LookRotation(forward), 1.4f);
            HollowVfx.Sprite(fx, "Hand flash", "muzzle_03", new Color(1f, .7f, .35f), new Vector2(.9f, .9f), VfxSprite.Facing.Billboard).Life(.16f, 1.5f);
            Vector3 side = Vector3.Cross(Vector3.up, forward);
            foreach (var (height, delay, tint) in new[] { (-.55f, 0f, new Color(1f, .62f, .25f)), (-.05f, .05f, new Color(1f, .8f, .45f, .8f)) })
            {
                // slash_03 is a crescent on the texture's +X side: lay it flat with +X pointing along the cast.
                var crescent = HollowVfx.Sprite(fx, "Crescent", "slash_03", tint, new Vector2(2.2f, 2.2f), VfxSprite.Facing.Fixed).Life(.32f + delay, 3.1f);
                crescent.transform.SetPositionAndRotation(at + Vector3.up * height + forward * .25f, Quaternion.LookRotation(Vector3.down, Vector3.Cross(Vector3.down, forward)));
            }
            var fire = HollowVfx.Emitter(fx, "Fire fan", "fire_01", 90, false);
            var main = fire.main; main.gravityModifier = -.15f;
            var col = fire.colorOverLifetime; var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(new Color(1f, .9f, .6f), 0), new GradientColorKey(new Color(1f, .45f, .12f), .45f), new GradientColorKey(new Color(.35f, .08f, .03f), 1) },
                      new[] { new GradientAlphaKey(.95f, 0), new GradientAlphaKey(.7f, .5f), new GradientAlphaKey(0, 1) });
            col.color = g;
            var size = fire.sizeOverLifetime; size.enabled = true; size.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, .5f), new Keyframe(.4f, 1.1f), new Keyframe(1, 1.4f)));
            var p = new ParticleSystem.EmitParams();
            for (int i = 0; i < 64; i++)
            {
                float a = Mathf.Lerp(-EmberSkill.Arc * .5f, EmberSkill.Arc * .5f, (i + Random.value) / 64f);
                var dir = Quaternion.AngleAxis(a, Vector3.up) * forward;
                float reach = EmberSkill.Range * Random.Range(.75f, 1.05f), life = Random.Range(.28f, .42f);
                p.position = at + dir * .35f + Vector3.up * Random.Range(-.6f, .1f) + side * Random.Range(-.05f, .05f);
                p.velocity = dir * (reach / life) * .85f + Vector3.up * Random.Range(.1f, .6f);
                p.startLifetime = life; p.startSize = Random.Range(.55f, 1.05f); p.rotation = Random.value * 360;
                p.startColor = Color.white; fire.Emit(p, 1);
            }
            var light = HollowVfx.Glow(fx, new Color(1f, .55f, .2f), 6f, 5f); light.transform.position = at + forward * 1.4f;
            fx.gameObject.AddComponent<TheHollowBelow.Enemies.LightFade>().Bind(light, .45f);
        }

        private void OnEnable()
        {
            instance = this;
            combat.OnHitConfirmed += Hit; combat.OnDodgeStarted += Dodge;
            if (parry != null) { parry.OnSucceeded += Parried; parry.OnGuarded += Guarded; }
            PostureSystem.OnAnyBroken += Broken; PostureSystem.OnAnyDeathblow += Deathblow; Health.OnAnyDied += Died;
        }
        private void OnDisable()
        {
            combat.OnHitConfirmed -= Hit; combat.OnDodgeStarted -= Dodge;
            if (parry != null) { parry.OnSucceeded -= Parried; parry.OnGuarded -= Guarded; }
            PostureSystem.OnAnyBroken -= Broken; PostureSystem.OnAnyDeathblow -= Deathblow; Health.OnAnyDied -= Died;
            EndHitStop();
        }

        private void Burst(ParticleSystem ps, Vector3 at, int count, Color a, Color b, float speedMin, float speedMax, float sizeMin, float sizeMax, float lifeMin, float lifeMax, float gravity, float radius = .08f)
        {
            if (ps == null) return;
            ps.transform.position = at;
            var main = ps.main; main.startColor = new ParticleSystem.MinMaxGradient(a, b);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speedMin, speedMax); main.startSize = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifeMin, lifeMax); main.gravityModifier = gravity;
            var shape = ps.shape; shape.radius = radius;
            ps.Emit(count);
        }
        private void Flash(Vector3 at, Color color, float intensity, float seconds)
        { flashLight.transform.position = at; flashLight.color = color; lightPeak = intensity; lightUntil = Time.unscaledTime + seconds; flashLight.intensity = intensity; }

        private void Hit(Vector3 point)
        {
            bool heavy = combat.HeavyAttack;
            Burst(sparks, point, heavy ? 12 : 7, new Color(1, .5f, .18f, .45f), new Color(.8f, .22f, .06f, .35f), 2f, heavy ? 5.5f : 4, .02f, .04f, .1f, .22f, 1.2f, .14f);
            Burst(ash, point, heavy ? 8 : 4, new Color(.35f, .03f, .02f, .8f), new Color(.15f, .02f, .02f, .6f), .3f, 1.2f, .12f, .3f, .3f, .6f, .2f);
            Flash(point, new Color(1, .5f, .22f), heavy ? 1.3f : .7f, .07f);
            HitStop(heavy ? .07f : .035f, .08f);
            ThirdPersonCamera.Shake(heavy ? .09f : .045f, .18f);
        }
        private Vector3 BladePoint => transform.position + transform.forward * .75f + Vector3.up * 1.25f;
        private void Parried()
        {
            var p = BladePoint;
            Burst(sparks, p, 26, new Color(1, .86f, .6f), new Color(1, .6f, .25f), 4, 8, .02f, .05f, .12f, .35f, 1.6f);
            Burst(flash, p, 1, new Color(1, .82f, .55f, .8f), new Color(1, .7f, .4f, .7f), 0, .1f, .6f, .85f, .06f, .09f, 0, .01f);
            Flash(p, new Color(1, .85f, .6f), 5.5f, .12f);
            HitStop(.09f, .05f); ThirdPersonCamera.Shake(.08f, .2f);
        }
        private void Guarded()
        {
            Burst(sparks, BladePoint, 10, new Color(.9f, .85f, .7f), new Color(1, .6f, .3f), 2, 5, .02f, .05f, .1f, .25f, 1.4f);
            ThirdPersonCamera.Shake(.04f, .15f);
        }
        private void Broken(PostureSystem posture)
        {
            var p = posture.transform.position + Vector3.up * 1.3f;
            Burst(ring, p, 40, new Color(1, .8f, .4f), new Color(1, .5f, .15f), 3, 4.5f, .04f, .08f, .25f, .45f, 0, .4f);
            Flash(p, new Color(1, .7f, .3f), 4, .25f); HitStop(.12f, .05f); ThirdPersonCamera.Shake(.12f, .3f);
        }
        private void Deathblow(PostureSystem posture, Vector3 point)
        {
            var p = posture.transform.position + Vector3.up * 1.1f;
            Burst(ash, p, 60, new Color(.55f, .04f, .03f, .95f), new Color(.2f, .01f, .01f, .8f), .8f, 3.5f, .15f, .45f, .5f, 1.2f, -.05f, .35f);
            Burst(sparks, point, 40, new Color(1, .9f, .7f), new Color(1, .3f, .1f), 3, 10, .03f, .08f, .15f, .5f, 1.4f);
            // Cinematic beat: brief slow motion and a field-of-view squeeze sell the finishing blow.
            Flash(p, new Color(1, .25f, .12f), 7, .35f); HitStop(.5f, .22f); ThirdPersonCamera.Shake(.2f, .45f); ThirdPersonCamera.Punch(9f);
        }
        private void Died(Health dead)
        {
            if (dead == null || dead.gameObject == gameObject) return;
            var p = dead.transform.position;
            Burst(embers, p + Vector3.up * .9f, 70, new Color(1, .65f, .3f), new Color(.9f, .35f, .12f), .2f, 1.1f, .03f, .08f, 1.2f, 2.6f, -.12f, .55f);
            Burst(ash, p + Vector3.up * .6f, 24, new Color(.18f, .16f, .15f, .8f), new Color(.08f, .07f, .07f, .6f), .2f, .8f, .3f, .7f, 1, 2.2f, -.03f, .45f);
        }
        private void Dodge()
        {
            Burst(dust, transform.position + Vector3.up * .1f, 10, new Color(.55f, .5f, .45f, .45f), new Color(.35f, .32f, .3f, .3f), .3f, 1.2f, .25f, .55f, .35f, .7f, -.02f, .3f);
        }

        private void HitStop(float seconds, float scale)
        {
            if (Time.timeScale <= 0 || (Time.timeScale < 1 && hitStopUntil <= 0)) return; // never fight pause/menus/slow-mo owners
            if (hitStopUntil > Time.unscaledTime + seconds) return; // a longer beat (deathblow slow-mo) already owns time
            hitStopUntil = Time.unscaledTime + seconds; hitStopScale = scale; Time.timeScale = scale;
        }
        private void EndHitStop()
        {
            if (hitStopUntil > 0 && Mathf.Approximately(Time.timeScale, hitStopScale)) Time.timeScale = 1;
            hitStopUntil = 0;
        }

        private void Update()
        {
            if (hitStopUntil > 0 && Time.unscaledTime >= hitStopUntil) EndHitStop();
            if (flashLight.intensity > 0) flashLight.intensity = Time.unscaledTime >= lightUntil ? Mathf.MoveTowards(flashLight.intensity, 0, Time.unscaledDeltaTime * lightPeak * 8) : flashLight.intensity;
            UpdateTrail();
        }

        private void UpdateTrail()
        {
            if (trail == null) return;
            var weapon = weapons != null ? weapons.ActiveWeapon : null;
            if (weapon != trailWeapon)
            {
                trailWeapon = weapon; trail.Clear();
                if (weapon == null) { trail.transform.SetParent(null, false); trail.emitting = false; return; }
                trail.transform.SetParent(weapon, false); PlaceSmear(weapon);
            }
            bool swinging = weapon != null && weapon.gameObject.activeInHierarchy && combat.State == CombatState.Attacking && Time.timeScale > 0;
            if (swinging && !trail.emitting) TintTrail(combat.EchoAttack);
            trail.emitting = swinging;
        }
        // Centre the ribbon on the blade, as wide as the blade, facing the blade's flat (thinnest axis) so the smear
        // lies in the plane the edge sweeps through.
        private void PlaceSmear(Transform weapon)
        {
            Vector3 tip = TipOf(weapon); var filter = weapon.GetComponentInChildren<MeshFilter>(true);
            Vector3 flat = Vector3.forward;
            if (filter != null && filter.sharedMesh != null)
            {
                var e = filter.sharedMesh.bounds.extents; int thin = e.x < e.y ? (e.x < e.z ? 0 : 2) : (e.y < e.z ? 1 : 2);
                Vector3 n = Vector3.zero; n[thin] = 1; flat = weapon.InverseTransformDirection(filter.transform.TransformDirection(n)).normalized;
            }
            Vector3 along = tip.sqrMagnitude > .0001f ? tip.normalized : Vector3.up;
            if (Mathf.Abs(Vector3.Dot(flat, along)) > .95f) flat = Vector3.Cross(along, Vector3.right).normalized;
            trail.transform.localPosition = tip * .58f; trail.transform.localRotation = Quaternion.LookRotation(flat, along);
            trail.widthMultiplier = Mathf.Clamp(tip.magnitude * .7f, .25f, 1.1f);
        }
        // Blade tip: far end of the weapon mesh's longest local axis (relative to its grip origin).
        private static Vector3 TipOf(Transform weapon)
        {
            var filter = weapon.GetComponentInChildren<MeshFilter>(true);
            if (filter == null || filter.sharedMesh == null) return Vector3.up * .8f;
            var b = filter.sharedMesh.bounds; var toLocal = weapon.InverseTransformPoint(filter.transform.TransformPoint(b.center));
            var e = b.extents; int axis = e.x > e.y ? (e.x > e.z ? 0 : 2) : (e.y > e.z ? 1 : 2);
            Vector3 dir = Vector3.zero; dir[axis] = 1;
            Vector3 a = filter.transform.TransformPoint(b.center + Vector3.Scale(dir, e)), c = filter.transform.TransformPoint(b.center - Vector3.Scale(dir, e));
            Vector3 la = weapon.InverseTransformPoint(a), lc = weapon.InverseTransformPoint(c);
            return Vector3.Lerp(toLocal, la.sqrMagnitude > lc.sqrMagnitude ? la : lc, .92f);
        }
    }
}
