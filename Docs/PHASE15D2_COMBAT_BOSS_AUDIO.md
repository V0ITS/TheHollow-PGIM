# Phase15D.2 — Combat, enemy & boss audio

Review **7 November 2026 — PARTIAL ASSET COVERAGE / AWAITING HUMAN REVIEW**. **9/10required gates PASS; wet-specific footsteps PARTIAL. Eleven accepted actual Unity suites exit0, wrappers0; aggregate verifier0.** Unity6000.6.4f1, Windows Editor/URP; primary scene `Assets/_Project/World14E/FiveRegions.unity`. Human listening/mix acceptance **NOT TESTED**. GDD remains nonfinal. Full completion marker withheld.

## Baseline, acquisition and audit

- Verified Phase15D.1 closing hashes, source fingerprint `29bf6f6e8c7d5c708b32b11a9df8465fd61d264b123c5ad010571e97145e07ca` and nine prior actual Unity results **before editing**. Immutable `Docs/Evidence/Phase15D2/baseline.json`; no Git repository.
- Fresh `initial-audio-inventory.json`: **137 external files /134OGG**, filenames, Vorbis format, durations, sample rates, channels, SHA256, source pack, license reference and imported usage; **7 imported OGG** including three existing UI sounds. Local music filename is `dungeonfire.ogg`; the earlier report's `dungeonfinal.ogg` spelling was inaccurate. Historical evidence retained unchanged.
- User explicitly approved both candidate packs before download. Official source HTML retained in `*-candidate-source.html`; both list **CC0 1.0**, attribution optional. Source pages fetched using urllib after webfetch returned403. License evidence is from the actual official pages, not search snippets.
- Magic Spell SFX: JaggedStone, https://opengameart.org/content/magic-spell-sfx, seven OGG. Fantasy Sound Effects (Tinysized SFX): Vehicle / Jan Schupke, https://opengameart.org/content/fantasy-sound-effects-tinysized-sfx,13,235,099-byte ZIP,96WAV plus preview OGG. ZIP extracted in memory without saving a redundant archive. Downloads, exact URLs and hashes: `approved-downloads.json`;104audio entries (7+96+1),35,169,318unpacked audio bytes: `approved-pack-inventory.json`.
- Original selected filenames and bytes retained. **11 additional clips,556,821bytes (0.531MiB)**. Together with the four15D.1 gameplay files:15files/3,552,481bytes (3.388MiB), excluding existing UI audio. `selected-assets.json` links all new imported files to original sources/hashes/metadata. No unrelated pack imported.
- License copies: existing `KENNEY-LICENSE.txt` retained; original Tinysized readme copied as `TINYSIZED-LICENSE.txt`; Magic official-source/license reference copied as `MAGIC-SPELL-LICENSE.txt`. Credits retained voluntarily. Original source tree after approved additions pinned in `external-after-acquisition.json`.
- Inspection used metadata, source descriptions, filename categories and signal metrics. **No human listening performed**. Signal peaks/RMS do not establish artistic suitability; original files are not normalized/edited. Unity performs mono import for short cues.
- Total approved download13,602,823bytes. All11selected originals are44,100Hz stereo; Unity runtime imports mono. Durations: concrete.106/.108s, bell1.480s, clash.798s, whoosh.337s, magical1/2/3/4/5/7 respectively1.609/1.380/1.821/2.415/1.438/1.540s. NineOGG Vorbis and twoWAV PCM; detailed per-file formats/bytes/hashes in manifest.

## Additive source/use manifest

All destinations: `Assets/_Project/Audio/Resources/HollowAudio/`. All CC0. Kenney source https://kenney.nl/assets/impact-sounds and original bundled license remain verified.

| Files | Source | Actual role |
|---|---|---|
| `footstep_concrete_000.ogg`, `footstep_concrete_001.ogg` | Kenney Impact Sounds | Alternating default hard-floor footsteps |
| `impactBell_heavy_000.ogg` | Kenney | Encounter activation bell; not boss music |
| `sword-clash-03.wav` | Vehicle/Tinysized | Successful authoritative parry, metal clash |
| `tube-plastic-whoosh-01.wav` | Vehicle/Tinysized | Dodge, empty failed-parry movement, physical enemy execution, parryable boss anticipation; original plastic-whoosh identity retained |
| `magical_1.ogg` | JaggedStone Magic Spell | Wisp cast texture |
| `magical_2.ogg` | JaggedStone | Wisp nonlethal damage texture |
| `magical_3.ogg` | JaggedStone | Non-parryable danger warning: Heavy Judgment and Forgotten Pulse |
| `magical_4.ogg` | JaggedStone | Boss phase texture and Release confirmation transition |
| `magical_5.ogg` | JaggedStone | Seal confirmation transition |
| `magical_7.ogg` | JaggedStone | Wisp/boss defeat texture |

Existing light/heavy generic impact, dungeon ambience, exploration music and UI cues remain. Generic physical damage feedback is not described as magical or weapon-specific Foley. The additional spell cues are short textures, not bespoke boss/ending scores.

## Coverage and semantics

| Category | Implementation | Validation / limitation |
|---|---|---|
| Parry success | `ParrySystem.OnSucceeded` → clash, gain.16 | Authoritative intercepted hit; ordinary/repeated token does not trigger success |
| Failed parry | Existing `OnFailed` on unconsumed active-window expiry → quiet empty whoosh, gain.035/pitch.85 | Not a success/contact cue; rejected input remains silent |
| Dodge | `OnDodgeStarted` → whoosh, gain.065 | Once per accepted dodge; rejected/cooldown/pause cases silent |
| Footsteps | Grounded displacement accumulated1.5m; minimum interval.18s; two variants, gain.08 | Default hard-floor implementation; suppress idle/no input, dodge, non-Normal combat, stagger, death, pause, action suppression, reset, teleport>.5m/frame |
| Wet footsteps | **NOT IMPLEMENTED** as surface-specific Foley | No surface classification. Approved minimal hard-floor default also applies in Drowned Halls; mud recordings1.18–4.23s are not falsely labeled water steps |
| Skeleton/Crawler | Physical execution whoosh; existing player confirmed-hit impact handles received melee damage; generic defeat impact | Existing AI, parry, HP, navigation and attacks unchanged; no dedicated creature vocals |
| Arcane Wisp | Cast, damage and defeat spell textures | Cast stops on execution exit, owner disable/destroy, no live owned projectile, rebind/reset. No projectile AudioSource/loop |
| Warden | Bell activation; each windup; distinct Heavy Judgment warning; phase texture; confirmed incoming damage; defeat | Both phases and visual telegraphs remain; generic physical hit is player `Health.OnDamaged` |
| Unremembered | Bell activation; Memory Strike/Hollow Sweep whoosh; Forgotten Pulse spell warning; phase, confirmed impact, defeat | Pulse audio distinct from parryable cues; remains a visual+audio telegraph |
| Seal/Release | Different short tonal confirmation textures, gain.22 | Only successful explicit confirmation; preview/cancel/repeat/restore silent. Solemn/mysterious emotional fit still manual |

Boss/ending bespoke music and wet-specific Foley remain **pending assets/art direction**, not falsely tested as implemented. The permitted minimal default footstep path and short ending cues are the implemented gate scope.

## Architecture, ownership and mixing

`Stage01HUD.CombatAudio.cs` extends the existing HUD owner. Six lazy bounded voices: defense, footsteps, boss danger/stinger, two nearby enemy slots, ending. Existing impact/ambience/exploration and UI sources preserved: **maximum10sources, one listener, one HUD authority**. No actor-local sources, global manager or persistent audio singleton. One clip per slot via Stop/Play; no unbounded PlayOneShot overlap. Defense cues share a slot; a new cue replaces the previous tail. Enemy voices are round-robin and may replace a previous nearby cue.

Per-source Unity priority: boss32, defense48, impact64, enemy96, feet160, ambience192, music224. Restrained gains are starting settings, not proof of perceptual mix quality. Actor distance attenuated at trigger, culled beyond22m; **2D shared-HUD playback, no stereo positioning or continuous distance tracking**. Boss priority does not numerically guarantee acoustic intelligibility; listen manually.

Scene-local enemy census/delegates allocated on bind; per-frame observation avoids Find/LINQ. Rebinding unsubscribes old actors, stops voices, synchronizes observed state. HUD disable unsubscribes/stops. Destroyed Unity object references and disabled owners stop their voices. Pause stops combat transients; existing ambience/music pause/fade behavior retained. Listener pause/volume respected. Ending voice can play with game timeScale0 after explicit confirmation, but still obeys listener pause/mute.

Two authority-adjacent additions only: `MagicProjectile.HasLiveOwner` is a read-only query of the existing active list; `Stage05Progress.OnEndingConfirmed` is a presentation notification after the existing confirmed-choice update. Neither changes projectile lifetime, ending conditions, checkpoint writes or disk persistence. Original authority bodies are reconstructed and hashed by verifier. Parry/player/enemy/boss FSM files otherwise unchanged.

## Actual tests

Evidence root `Docs/Evidence/Phase15D2/`. Each run has launch command, before/after source fingerprint, actual Unity exit, wrapper exit, duration and log SHA256.

| Run | Unity / wrapper | Result |
|---|---|---|
| `import-01` |0 /0|11assets configured mono PCM, preloaded, DecompressOnLoad; import changes fingerprint as expected |
| `focused-01` |1 /1|Diagnostic failure: Pulse counter searched `Pulse`, actual authored name `Forgotten Pulse`; warning playback worked. Corrected counter |
| `focused-02` |0 /0|Initial16-category pass; superseded by stronger cleanup/concurrency verification |
| `focused-03` |0 /0|16categories +2initialization checks; superseded after legacy binding fix |
| `regression-01`: world/lifecycle/journey |0 /0 each|Passed but superseded after runtime fix |
| `regression-01-dark-ui` |1 /1|Actual legacy startup bug: HUD Awake preceded boss Awake, so boss.Health was null. Fixed binding via GetComponent<Health>; original failure retained |
| `focused-04` |0 /0|Accepted16categories +2initialization checks; source886d266c… |
| `regression-02-five-region` |0 /0|14E,19scenarios;87.81s |
| `regression-02-lifecycle` |0 /0|Additional reload/ending/checkpoint dependency coverage;26.91s |
| `regression-02-journey` |0 /0|14F,15scenarios/16,893trace rows;99.22s |
| `regression-02-dark-ui` |0 /0|15A including legacy scene binding;43.05s |
| `regression-02-attack-parry` |0 /0|15B;32timing cases+8extended buffer/rejection cases;31.67s |
| `regression-02-polish` |0 /0|15D focused;24.42s |
| `regression-02-audio` |0 /0|15D.1,13scenarios;25.67s |
| `regression-02-combat` |0 /0|Combat;21.04s |
| `regression-02-enemy-parry` |0 /0|EnemyParry;25.14s |
| `regression-02-integrated` |0 /0|Integrated legacy, including Stage04/Stage05 and core acceptance;146.23s |

All11accepted suites use exact fingerprint `886d266c69e4b4449ccac6d224d920aaa43af9a2131871a7acbf83108cd84b45`; before/after identical. `verify.py aggregate regression-02` exit0; `regression-02-review.json` verifies log hashes/markers, original scenario lists and16,893finite consecutive journey samples with one authority set and forward/reverse region order. Prior passes after runtime changes were not reused. Initial failures and superseded results remain visible.

Focused coverage includes actual success/failed parry, rejected actions, dodge dedup, grounded cadence, death/pause/respawn, three enemy executions/defeats and Wisp damage, projectile cleanup, all three attacks of both bosses, confirmed incoming impact, phase/defeat, distinct Pulse, both confirmed endings, snapshot no replay, actual Heart unload/reload, pause/mute, singleton ownership and unchanged defensive timing. Added checks cover destroyed-owner cleanup, priority order, bounded source/concurrency and idle observer allocations. Regression suites cover existing hit feedback, full traversal, combat outcomes/rewards/rollback and legacy integration.

## Performance

Accepted focused-04 measurement: **10HUD sources,1listener,18loaded clips,1,758,159bytes clip runtime memory**.2,067sampled frames: peak2combat-pool voices and5total sources playing; theoretical source cap10. These are observed playback flags, not an audio-driver DSP voice trace. Idle observer warmed then called1,000times through a cached delegate: **0managed bytes** on the current thread. This does not claim zero allocations for first Resources.Load, region bind or all audio operations.

New source-file bytes556,821; compared with prior reported643,005 clip-runtime bytes, focused-04 loaded-clip memory is1,115,154bytes higher (different loaded sets; not total DSP/streaming memory). Earlier focused-03 reported2,159,837bytes with18clips: these snapshot sizes vary with runtime load state and are not a controlled total-audio-memory benchmark. Full DSP/stream buffers and Windows player performance remain unmeasured. Editor wall timings are not Windows FPS. Prior reserved-memory growth remains an open profiling item; no causal attribution to audio.

Fresh journey: allocated494,164,785bytes (prior492,751,004; +1,413,781/~0.29%); reserved1,275,404,288bytes (same as prior),37lights/1shadow. Median wall4.0377ms/P958.7109ms versus prior3.2906/7.334ms (~23%/~19% higher). These Editor batches are not a controlled A/B; inspected trace/owner counts remain bounded, idle audio observer allocates0, and allocated increase is small. No proven timing cause or claim that audio is regression-free on Windows; CPU/DSP profiling remains open.15D.1 fresh regression metric shows18loaded clips/1,805,598runtime bytes and10sources; its `selectedFiles=4` field intentionally describes the preserved15D.1 subset, not all15D.2 imports.

## Preservation and gates

Final preservation verifier passes:5,614baseline files,5,598unchanged,16allowlisted modifications,0deleted;24scenes,67prefabs,79FBX,619existing metas,7existing OGG,87materials and input actions unchanged.635unique GUIDs after additions.137original audio-source files unchanged;244total approved source-tree files;5,787other external entries unchanged. Original template PDF retained. Original gameplay bodies and regression assertions reconstructed, except the explicit bounded-source budget update. Historical15D/15D.1 evidence unchanged.

| Required gate | Current automated status | Evidence / scope |
|---|---|---|
|1Asset/license audit|PASS|Original137files, approved acquisition, CC0 pages, selected hashes/license copies |
|2Parry/dodge|PASS|Actual intercepted outcome, expiry event, rejected silence, accepted dodge once |
|3Footsteps|PARTIAL against full stone+wet target|Hard-floor minimal default/cadence/suppression PASS; wet-specific asset/classification NOT IMPLEMENTED |
|4Enemy audio|PASS|Three enemy kinds, Wisp damage, execution/defeat and owner/projectile cleanup |
|5Warden|PASS|Activation, three attacks/warning, phase, confirmed impact, defeat |
|6Unremembered|PASS|Same lifecycle plus distinct Forgotten Pulse; authored visual warnings retained |
|7Ending|PASS for short confirmation cues|Both explicit choices and no restore replay; dedicated ending music NOT IMPLEMENTED |
|8Ownership/mixing|PASS technical|Bounded HUD pool, priority/mute/pause/lifecycle; perceptual mix remains manual |
|9Regression|PASS|All11accepted actual suites Unity/wrapper0/0 after legacy-Awake fix |
|10Preservation|PASS|Manifest/hash/reconstruction checks;0baseline deletions |

**Full requested asset coverage remains PARTIAL** because wet/flooded-specific footsteps are unavailable. The user-permitted minimal hard-floor fallback is implemented safely; it is not reported as wet-footstep PASS. `coverage-status.json` records missing subcategories separately from the16implemented-path focused checks. Full Phase15D.2 success marker is withheld. Human listening acceptance is separately NOT TESTED, even for technically passing cues.

## Manual listening checklist — NOT TESTED

- Successful parry precise but restrained; empty failed-parry movement distinguishable; dodge not masking parry.
- Hard-floor cadence across walk/turn/stairs and Drowned default; judge whether wet Foley is required before artistic acceptance.
- Skeleton/Crawler physical motion vs Wisp spell timbre; projectile cleanup tails and nearby enemy voice replacement.
- Warden/Unremembered activation, each attack, phase and defeat; Pulse clearly different from parryable attacks while visual cues stay readable.
- Seal restrained/solemn and Release mysterious/open-ended: assess selected short spell textures; dedicated music pending.
- Speaker/headphone mix, loudness/headroom, clipping, pause/mute/resume, ambience/music seams, transitions, death/respawn and restored endings.
- Windows build audio/DSP/performance and physical devices remain future manual validation.

Stop scope:15D.2 review only. No15E, permanent save/load or Windows release packaging started.

## Deliverables and documentation closure

`DEVELOPMENT_PROGRESS.md`, `.planning/STATE.md`, `Assets/_Project/Audio/PROVENANCE.md`, and `Docs/GAME_DESIGN_DOCUMENT.md` synchronized. `python Docs/build_gdd.py` exports the maintained **Game-Design-Document-The-Hollow-Below.pdf** and graphical `Docs/GDD_FLOWCHART.png`;6pages/1diagram, text/bounds verified. Gameplay flow unchanged, so diagram topology retained. Direct PDF viewing was unsupported by the tool; extracted text/image checks and a temporary rendered page6 visual inspection were used. No permanent screenshot archive. Final hashes/PDF counts in `regression-02-closing-check.json`.
