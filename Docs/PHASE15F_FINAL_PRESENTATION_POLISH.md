# Phase15F — Final Presentation & Audio Polish

Review **8 November 2026 — PARTIAL ASSET COVERAGE / AWAITING HUMAN REVIEW;9/10automated gates PASS, audio coverage PENDING.** Thirteen acceptance-01 suites Unity/wrapper0/0; aggregate verifier0. Unity6000.6.4f1 / Windows Editor / URP. Human acceptance **NOT TESTED**. GDD nonfinal. Closing evidence: `Docs/Evidence/Phase15F/acceptance-01-closing-check.json`.

## 1. Prerequisite and scope

Phase15E was closed before15F source changes:10/10automated gates,12actual Unity/wrapper0/0, aggregate and closing verifier0. Source `707d4092230720f9d3d58fdef3ffd2bbaa14bc2ea04b6501d3090865cef4793a`; PDF6pages/1image validated. Legitimate15E success marker issued after closing. `Docs/Evidence/Phase15F/baseline.json` pins closing evidence, source, file inventory and external assets; baseline verifier0. Prior closing files remain immutable even when shared progress/GDD documents are superseded by this phase.

User authorized closing15E then proceeding15F. Work stops after15F for explicit review. Permanent save/load and final Windows packaging are outside this work.

## 2. Initial audit and implemented improvement

| Area | Evidence / decision |
|---|---|
|Sword, Greatsword, Battle Axe, Guardian Blade|Existing15D tests exercise each equipped weapon, attack→parry recovery, graph/attachment ownership;15B/Combat cover action presentation and authority. No demonstrated defect justifying animation replacement.|
|Parry, dodge, Echo Counter|Existing combat/EnemyParry and audio tests cover timing, defense feedback, hit confirmation and Counter. Preserve mechanics and feedback mappings.|
|Lost Skeleton, Mire Crawler, Arcane Wisp|Existing enemy visual adapter and15D.2 warning/hurt/death tests; no asset/FSM changes. Human anticipation/readability review still needed.|
|Last Warden / Unremembered|Existing phase visual-only transition and activation/attack/impact/death checks. Forgotten Pulse retains separate warning and unparryable rule.|
|Five regions|Shared camera/cutaway ownership,37lights/one shadow and traversal suites available; use fresh regressions. No expensive environmental redesign.|
|Narrative UI|`JournalText` assembled unchanged strings repeatedly; existing UI reads twice per GUI pass. Cache this presentation string using selected definition reference and derived Sanctum aftermath boolean.|

Source inspection details: `EnemyVisualAdapter` owns a manually evaluated five-clip graph per actor, with `AlwaysAnimate`, root motion/events disabled and a separate Pulse pose path. `EncounterFeedback` uses a reused MaterialPropertyBlock for windup/attack/hurt/defense/death colors. `LastWarden` draws cyan parryable versus orange unparryable telegraphs with anticipation width/intensity and explicit HUD DODGE/UNPARRYABLE text. HUD boss warnings distinguish `magical_3` danger from whoosh for parryable windups. Ordinary enemy attack sounds trigger at execution, while visual anticipation comes from windup/pose/color; no claim that all enemies have a separate preattack sound. These mechanisms support technical readability checks; actual visual/audio intelligibility still requires people.

**Runtime change:** only `Assets/_Project/Scripts/UI/Stage01HUD.cs` gains a Journal text cache. Current memory lookup still runs on every getter; selection/removal/restore and boss/region context therefore invalidate the cached result. Authored ScriptableObject text is immutable during play. No event subscriptions, persistent state, collectible, gameplay rule, audio source, particle or light added. Cache retains one current string and definition reference. This does not eliminate all IMGUI/style allocations.

**Focused checks:** reference reuse; identical content; entry switch; empty/removal/restoration; controlled identical-text benchmark; counter discovery and repeated windows; full existing narrative gameplay sequence, including boss defeat rollback, committed restore, regional rebind, optional memories and both endings. Existing regression test bodies remain unchanged; only routing/dispatch points to15F evidence.

## 3. Audio audit and coverage

`Docs/Evidence/Phase15F/audio-candidate-audit.json` inventories39local candidate files with SHA256, codec, duration, rate/channels and original license evidence. Source inventory244files unchanged; zero downloads/imports. Read existing15D.1/15D.2 reports and HUD audio implementations. Kenney/Tinysized/magic-spell bundled licenses and archived Dungeon Themes source evidence retained; no invented rights or artist approvals.

| Category | Status |
|---|---|
|Hard-floor footsteps, impacts, parry/dodge, enemy/boss warnings, phase/defeat, ending stingers|Implemented existing mappings; fresh automated integration PASS.|
|Wet/flooded-specific footsteps|**PENDING asset suitability.** Mud steps and water pour/drop/vial recordings are not verified flooded footfall cues. Hard-floor fallback remains.|
|Dedicated boss score|**PENDING.** Existing generic dungeon themes have no established boss-role artistic approval.|
|Dedicated ending score|**PENDING.** Existing Seal/Release stingers are not dedicated ending music.|
|Human listening/mix/seams|**NOT TESTED.** Automated playback is not listening acceptance.|
|DSP cost|Profiler availability and actual samples recorded; absent/unsampled counters remain unknown.|

HUD retains impact+ambience+exploration, six bounded combat voices, one UI source: maximum10sources/one listener. No new manager or music state machine. Audio completeness gate cannot pass while requested categories above are pending.

## 4. Performance methodology

- **Journal comparison:** same process, same selected definition, identical15E/current text,100warmup reads then10,000reads; six rounds with alternating order; Stopwatch timing and allocation API calibration using a retained64KiB byte array. No inference of zero allocation if calibration returns zero.
- **Counter experiment:** enumerate available Unity profiler names/category/units. Try main/render thread, GC, memory, DSP/audio, draw/batch/triangles, animation markers. After60frame warmup, record120samples, repeat at the same location/state/input. Preallocate sample buffers; persist TSV only after each window. Editor and harness overhead remains in process counters.
- **World/transition observation:** mandatory journey uses fixed simulation1/60 and same fixture/route as15E. Record load time/memory, wall intervals, renderer/light/actor census and authority trace. Different Editor processes are not controlled old-vs-new A/B.
- **Audio memory:** runtime clip size excludes DSP, streaming buffers and other engine overhead. Record actual playing concurrency separately from configured capacity.
- Historical15D.2 allocated494,164,785/reserved1,275,404,288bytes; median4.0377ms/P958.7109ms.15E allocated495,617,208/reserved1,006,903,296bytes; median10.3544ms/P9516.8099ms. These differences alone do not establish audio/narrative cost. Editor timing is not Windows player FPS. CPU/GPU, animation and DSP attribution requires valid samples or subsequent targeted profiler capture.

First focused run (`focused-01`, Unity/wrapper0/0) confirms instrumentation limitations:64KiB calibration reports0, so per-thread GC results are nondiagnostic. Main Thread/GC/memory counters supply samples; Render Thread/DSP CPU/Total Audio CPU/Animator.Update unavailable. Draw calls, batches, triangles and Animation.Update return all-zero samples in batch Editor, **not evidence of zero rendering/animation cost**. Manual playable graphs also mean a generic Animator marker is insufficient for animation attribution.12Animators observed, no legacy Animation component. Further rendering/GPU/DSP measurements need an active Game view/target-device profiler capture; not fabricated from counters.

The initial idle stage has only3lazily created HUD sources and4loaded clips/474,976clip-runtime bytes; maximum architecture capacity remains10. Initial idle peak2playing; Audio Used Memory counter2,447,716bytes includes broader engine audio allocation and is not interchangeable with summed clip memory. Final accepted combat-audio suite below exercises all mappings and reports full loaded/concurrent values.

## 5. Automated results and preservation

Initial focused-01 passed Unity/wrapper0/0 in93.50s; all four15F categories and reused fifteen15E categories passed. Final13suite batch completed; every before/after fingerprint matches `845ffe91bf3d9edde9a3fb96fc56c27d1f83587f86f65807e69114a5bde85fa8`. Log hashes, expected markers and suite identities verified. Aggregate exit0; no critical regression found in accepted evidence.

| Suite | Unity / wrapper |
|---|---|
|15F focused|0 / 0|
|15E narrative|0 / 0|
|14E five-region|0 / 0|
|14E lifecycle|0 / 0|
|14F journey|0 / 0|
|15A Dark UI|0 / 0|
|15B attack/parry|0 / 0|
|15D polish|0 / 0|
|15D.1 audio|0 / 0|
|15D.2 combat-audio|0 / 0|
|Combat|0 / 0|
|EnemyParry|0 / 0|
|Integrated legacy|0 / 0|

Four15F categories, fifteen15E categories,19world scenarios,15journey scenarios and16,894journey trace rows accepted. Region sequence Forsaken→Drowned→Archive→Sanctum→Heart→Sanctum→Archive→Drowned→Forsaken verified with continuity and one owner set. Narrative gameplay verified all six optional reflections, contextual Forgotten Promise, original Names Beneath the Stone/Weight of Choice and Seal/Release; text/visual human quality remains untested.

Preservation verifier reconstructs baseline HUD by removing only cache changes; reconstructs editor files by removing15F routing/dispatch. All other baseline source, asset, scene, prefab, GUID, license and historical evidence hashes protected. No clone, backup, global cache deletion or source pack downloads. Original GDD template preserved.

Preservation baseline5,864files; aggregate5,854unchanged before final PDF export,0deleted;637unique GUIDs including new editor-only test.24scenes,67prefabs,79FBX,18audio clips,636original metas,87materials,46serialized assets and input asset unchanged.244external audio files and5,787other external entries unchanged. Final closing recomputes counts after export; preserved gameplay includes timings/damage/cooldowns/action rules, both FSMs/rewards, traversal, canon/endings and checkpoint logic.

### Accepted performance findings

Environment: Windows11, Intel i7-13620H,16.87GB reported RAM, RTX4050Laptop + Intel UHD installed; no assumption that both GPUs rendered the batch. Hardware/driver record: `profiling-environment.json`.

| Measurement | Accepted observation |
|---|---|
|Identical Journal text,10,000reads, median of6rounds|Uncached15E324.76625ms; cached4.99375ms. Getter microbenchmark only, not frame/FPS improvement.|
|Idle window0 / window1 wall median|3.5618 /3.6121ms; P956.8615 /7.2322ms.120samples each after60warmup.|
|Main Thread counter median|3.56405 /3.64475ms. Editor/harness scope.|
|GC Allocated In Frame median / maximum|910bytes in both windows; maxima11,814 /11,718bytes. Not isolated UI/audio allocations.|
|Total Used / Reserved Memory counter|Used medians769,267,366 /769,575,069.5bytes; reserved1,632,115,372bytes both windows. Focus harness, benchmark history and Editor process differ from journey; do not compare directly to runtime allocator snapshot.|
|Audio Used Memory counter|2,447,716bytes in both idle windows; not DSP timing.|
|Full combat audio|18clips/1,758,159runtime clip bytes;10HUD sources/one listener;2,065sampled frames, peak5total/2combat playing. Existing11clip metadata in this suite describes15D.2 imports, not new15F imports.|
|Journey allocator snapshot|493,995,597allocated /1,275,404,288reserved bytes.|
|Journey wall intervals|16,939intervals; median4.6594ms/P959.6187ms; not Windows FPS.|
|Regional initial loads|1947.741 /381.5975 /266.5243 /204.7567 /200.0504ms; after-load allocated427,286,896→486,477,153bytes. All five scenes resident; this is preload, not seam streaming latency.|
|Rendering/light census|4,934renderers/4,648enabled;37lights/one shadow. No increased asset/light budget.|
|Animation/actors|12Animators,10enemy brains/two bosses; manual graph paths preserved. Actual animation cost unresolved by zero generic marker.|

Compared with15D.2 journey, allocated is169,188bytes lower and reserved equal, while wall timing differs. This does not establish causal improvement/regression. Compared with15E, allocated/reserved and timing differ in separate processes; no causal audio/narrative attribution. The actionable result is reduced repeated text construction and measured getter time. Runtime memory leak diagnosis, GPU rendering cost, manual graph cost and DSP timing remain open targeted-profile work. The performance gate passes **investigation and honest limitations**, not a60FPS/Expo performance guarantee.

## 6. Practical manual playtest checklist

Open `Assets/_Project/World14E/FiveRegions.unity` in Unity6000.6.4f1. Record tester/date, machine CPU/GPU/RAM, resolution/UI scale, output device/volume and input hardware. Start each independent ending run from a known checkpoint. Automated survival/placement fixtures are not human difficulty or navigation acceptance.

Status vocabulary: **Automated PASS** = evidence-backed invariant; **Manual PASS** = named human/date/result; **NOT TESTED** = no human run; **BLOCKED** = prerequisite/equipment/asset unavailable. Every manual row below currently **NOT TESTED**; if DS4 hardware is unavailable, record that row BLOCKED with reason rather than PASS.

| Check | Practical procedure / expected observation | Manual |
|---|---|---|
|Keyboard/mouse|Move all directions; basic/heavy/combo, target/interact, potion, inventory, Journal, pause/resume. Verify prompts and no input leaks from menus.|NOT TESTED|
|Physical DualShock4|Connect actual device; verify stick orientation, deadzone, face/shoulder bindings, D-pad menu navigation, glyphs, disconnect/reconnect and return to keyboard. Virtual pad tests do not count.|NOT TESTED|
|Forsaken Gate|Read first route/key/interactions without fixture placement; recover optional Memory; notice health and threat feedback.|NOT TESTED|
|Drowned Halls|Navigate lever/water route; inspect wet-area visibility and listen for footstep mismatch. Wet cue suitability BLOCKED by missing approved asset.|NOT TESTED|
|Forgotten Archive|Read/revisit memory clues; solve reconstruction; inspect labels against geometry and light.|NOT TESTED|
|Broken Sanctum|Find entrance/approach, read Warden tells/phase, collect existing reward; read contextual Forgotten Promise after defeat.|NOT TESTED|
|Heart of the Hollow|Read route/encounter; distinguish Forgotten Pulse from parryable attacks without relying solely on sound.|NOT TESTED|
|Round-trip traversal|Walk all four seams in both directions; inspect camera occlusion/pop, navigation/collider edges, audio transitions and interaction continuity.|NOT TESTED|
|Four weapons|Equip each and compare silhouette, basic/heavy/combo readability, confirmed-hit feedback and recovery→defense transition.|NOT TESTED|
|Parry/dodge/Counter|Observe success/failure/expiry, dodge travel/readability, energy gain and Counter feedback; ensure cues do not imply invulnerability beyond actual window.|NOT TESTED|
|Three enemies|Observe windup, attack, hit/stagger and death for Skeleton/Crawler/Wisp; confirm overlapping cues remain intelligible.|NOT TESTED|
|Both bosses|Observe anticipation, all patterns, phase transition, damage, defeat/reward. Compare Pulse with parryable warnings at ordinary volume.|NOT TESTED|
|Memory/Journal|Collect all six optional entries; navigate/scroll long text; lore/reflection separate, no duplicates. Names Beneath the Stone title intact; Weight of Choice reflection visible.|NOT TESTED|
|Context rollback|Read Forgotten Promise after Warden; restart pre-defeat checkpoint and confirm it disappears; commit victory and restore; leave Sanctum and confirm contextual note absent.|NOT TESTED|
|Seal|Preview, cancel, preview/confirm; read complete outcome/cost without clipping. Check ending stinger once and restart-release input guard.|NOT TESTED|
|Release|Repeat independently; read uncertainty/consequences; confirm distinct outcome and no duplicate ending cue.|NOT TESTED|
|Audio mix|Headphones and speakers, ordinary/low volume: music/ambience/combat balance, loops, clipping, spatial direction, distant/enemy overlap, pause/mute. Dedicated boss/ending scores pending.|NOT TESTED|
|Visual/UI scale|1280×720 and1920×1080 plus target Expo screen; inspect all corners/prompts, inventory/Journal/ending overflow, contrast, character silhouette and camera cutaways.|NOT TESTED|
|Pause/restart|Pause midcombat, Journal/menu, resume; restart from each region checkpoint; no stuck input, duplicate HUD/camera/listener or stale text/audio.|NOT TESTED|
|Death/respawn|Die before and after collecting/committing Memory and boss progress; verify intended rollback, pickup/reward availability, clean audio and restored control.|NOT TESTED|
|Performance capture|Use target machine and repeatable route; capture CPU/GPU, rendering/lights, animation, GC, Audio/DSP and transitions. Windows player profiling requires separately authorized build work.|NOT TESTED|

For each failure record region/checkpoint, action sequence, expected/actual, severity and reproducibility. Keep observations in this maintained report; no routine screenshot archives. No Manual PASS is inferred from automated coverage.

## 7. Gates and stop point

| Automated gate | Result |
|---|---|
|1. Phase15E prerequisite|PASS|
|2. Combat presentation technical checks|PASS|
|3. Enemy/boss presentation technical checks|PASS|
|4. Five-region presentation/ownership/traversal checks|PASS|
|5. Narrative presentation technical checks|PASS|
|6. Audio integration and requested coverage|PENDING — wet footfalls, dedicated boss/ending score|
|7. Runtime lifecycle/cleanup|PASS|
|8. Performance investigation|PASS — profiler limitations documented|
|9. Required regressions|PASS —13/13Unity/wrapper0/0|
|10. Preservation|PASS|

**Final status: PARTIAL ASSET COVERAGE / AWAITING HUMAN REVIEW.** Full15F success marker is withheld. Available audio paths pass automation, but three requested categories remain pending asset suitability. Human visual, narrative, listening, physical DS4 and target-device performance acceptance remain NOT TESTED. Checklist prepared for manual testing; Expo readiness not yet human-accepted. Stop after15F and await explicit review/approval.
