# Phase16 — Windows development build manual playtest

Review:9 November2026, maintained for Phase17technical closure. **Prepared; all human results NOT TESTED.** Record PASS only after a named tester actually performs the check. Automated smoke/profiling is separate. Current technical report: `Docs/PHASE17_GAMEPLAY_QA_STABILITY.md`.

## Session record

- Tester/date: __________; current build label/executable SHA256 from Phase17accepted output manifest: __________
- CPU/GPU/RAM/driver/Windows: __________; resolution/fullscreen/quality: __________
- Keyboard/mouse/controller connection: __________; headphones/speakers/volume: __________
- Start `Builds/Development/TheHollowBelow_Development.exe` with its entire sibling `_Data`, DLL and Mono runtime directories intact. Launch normally, without QA arguments, for uninterrupted human play. This is a development build, not a release installer.
- No persistent saves: quitting loses the session. Both endings require independently valid gameplay states; do not count developer state injection as human progression.
- Results: **PASS / FAIL / NOT TESTED / BLOCKED**; enter evidence and issue ID on failure. Repro should include region/checkpoint, input device, steps, expected/actual and repeatability.
- Evidence labels: **AUTOMATED PASS** = scripted invariant/fixture; **WINDOWS RUNTIME PASS** = actual player observation for named scope; **HUMAN PASS** = named tester/date/result; **NOT TESTED** = no execution; **BLOCKED** = missing prerequisite. Never infer HUMAN PASS from either automated label.
- Recommended first test:1280×720windowed, existing Ultra quality, same power mode/driver; launch EXE normally (no `-hollowQAOutput` or `-hollowJourney`). Optional shortcut arguments `-screen-fullscreen 0 -screen-width 1280 -screen-height 720`. Repeat UI review at1920×1080 afterward.
- Bug report format: build label/hash; tester/date; hardware/display/input; region/checkpoint; numbered steps; expected/actual; repeats/attempts; severity; timestamp and Player.log path. Default log is `%USERPROFILE%/AppData/LocalLow/The Hollow Below/THE HOLLOW BELOW/Player.log`; preserve relevant log before relaunch. Note any>100ms freeze, audio breakup or unexpected controller switch.
- Current runtime evidence: Phase17build02/journey03/idle01player0/wrapper0. Full route/bosses/endings/lifecycle passed with virtual pad, survival and snapshot/damage fixtures; this does not fill any human row below. Inspect `Player.log` Renderer/API on every launch: journey selected IntelUHD/D3D11, idle selected RTX4050/D3D12. Record actual GPU, power mode and focus interruptions before comparing timings.

## Gameplay matrix

| ID | Procedure / expected result | Human result |
|---|---|---|
|S01 Startup|Launch EXE; gameplay appears in Forsaken Gate, no black/pink scene or error overlay. Verify resolution, readable HUD, input and actual sound output.|NOT TESTED|
|C01 Movement/camera|WASD movement, turn/stop, camera-relative direction, walls/corners/occlusion; Ethan remains visible and grounded.|NOT TESTED|
|C02 Attacks|LMB basic/combo; RMB heavy/Wide Slash for current weapon; readable startup/hit/recovery, one confirmed hit feedback.|NOT TESTED|
|C03 Defense|Space dodge; F parry against parryable enemy, success and failure. Verify no action through pause and no misleading invulnerability cues.|NOT TESTED|
|C04 Counter|Recover optional Guardian Echo; earn energy through real parries, press R with sufficient energy; confirm spend/feedback/cooldown.|NOT TESTED|
|C05 Interaction|E pickup/interact near valid target, out-of-range rejection; Q potion while injured; correct prompts.|NOT TESTED|
|C06 Menus|Escape pause/resume; Tab inventory, arrow navigation, Enter equip/Journal, Escape cancel; mouse slot selection. Menus suppress gameplay input.|NOT TESTED|
|W01 Sword|Check basic/heavy feedback, animation, sound, readability using normal starter/progression sword.|NOT TESTED|
|W02 Greatsword|Check supported style/loadout only if accessible through an existing legitimate route; document access limitation. Not claimed as campaign loot.|NOT TESTED|
|W03 Battle Axe|Same access rule; compare swing silhouette/timing presentation and impact with Sword. No new cheat/loadout added for QA.|NOT TESTED|
|W04 Guardian Blade|Defeat Warden and obtain/equip actual reward; inspect attachment, attacks and feedback.|NOT TESTED|
|R01 Forsaken Gate|Recover key, open route, optional Guardian Memory, activate distinct checkpoint; inspect navigation/lighting.|NOT TESTED|
|R02 Drowned Halls|Read clue, solve II–I–III lever order, obtain progression reward; check water-route navigation and hard-floor fallback sound.|NOT TESTED|
|R03 Forgotten Archive|Collect three fragments, read clues, reconstruct Shield–Eye–Flame; recover after incorrect order.|NOT TESTED|
|R04 Broken Sanctum|Approach Warden, arena entry/exit boundaries, rewards and exit route; inspect light/camera continuity.|NOT TESTED|
|R05 Heart of the Hollow|Reach Heart through actual route, optional Witness Memory, encounter and ending interaction.|NOT TESTED|
|R06 Round trip|Cross all four seams forward/back without teleport; note camera jumps, stalls, collider gaps, stale objective/input/audio.|NOT TESTED|
|E01 Lost Skeleton|Windup/execution, damage/parry/stagger and defeat; warning and silhouette readable.|NOT TESTED|
|E02 Mire Crawler|Same checks; movement/low silhouette remains distinguishable from floor.|NOT TESTED|
|E03 Arcane Wisp|Cast/projectile, damage/parry interactions and defeat; no lingering projectile audio after cleanup.|NOT TESTED|
|B01 Last Warden|Activation, every attack, phase transition, health bar, warnings, damage/defeat, Guardian reward and no duplicate reward.|NOT TESTED|
|B02 Unremembered|Activation/all patterns/both phases/health UI/defeat; Forgotten Pulse visually and audibly distinct and must be dodged.|NOT TESTED|
|N01 Memory/Journal|Collect six existing entries; no duplicates, scroll all lore/reflections without clipping, optional reading remains optional.|NOT TESTED|
|N02 Six reflections|Guardian courage; Drowned patience; three Archive reflections; Heart Weight of Choice. Existing clues remain understandable.|NOT TESTED|
|N03 Forgotten Promise|Read Last Guardian in Sanctum after Warden; leave region/rollback and check contextual behavior; not a new collectible.|NOT TESTED|
|N04 Heart witness|Names Beneath the Stone title/lore unchanged; Weight of Choice reflection visible. Witness remains optional to boss/ending.|NOT TESTED|
|F01 Seal|Reach valid postboss state naturally; preview/cancel/reopen/confirm Seal. Read complete outcome, one stinger; record checkpoint before choice.|NOT TESTED|
|F02 Release|Use independent valid run or legitimate checkpoint rollback/refight; preview/confirm Release, complete text and distinct stinger. No developer state injection.|NOT TESTED|
|L01 Death/respawn|Die in ordinary play before/after collection; respawn restores intended checkpoint timeline and control, clean audio.|NOT TESTED|
|L02 Checkpoint rollback|Commit a distinct checkpoint; change memory/equipment/boss progress; Restart restores snapshot. Reusing same checkpoint is not autosave.|NOT TESTED|
|L03 Pause/restart/reload|Pause during combat, Journal and ending; Resume/Restart. Repeat lifecycle without duplicate HUD/input/listener. Actual scene reload where existing workflow provides it; otherwise mark access limitation.|NOT TESTED|
|L04 Quit/relaunch|Close window/Alt+F4; clean exit, relaunch starts fresh session. No Continue/save-disk promise.|NOT TESTED|

## Physical DualShock4 — separate acceptance

Hardware is not available to the agent for physical operation. All rows **NOT TESTED**; virtual devices are not evidence. Record controller model, driver, Steam Input/DS4Windows status if installed, and whether native or translated device is detected. Do not silently change mappings.

| Connection/action | Expected mapping/behavior | Result |
|---|---|---|
|USB|Detected by Windows and Unity; correct prompts, no duplicate devices/input.|NOT TESTED|
|Bluetooth if available|Pair, detect, disconnect/reconnect; no stuck movement. If unavailable record BLOCKED with reason.|NOT TESTED|
|Movement/camera|Left stick movement, right stick aim, fixed isometric follow/occlusion.|NOT TESTED|
|Attack/heavy|R2 basic, R1 heavy/Wide Slash.|NOT TESTED|
|Dodge/parry|Cross dodge in gameplay, L1 parry.|NOT TESTED|
|Pickup/potion/Counter|Square interact, Triangle potion, L2 Counter.|NOT TESTED|
|Pause/menu|Options pause; touchpad inventory; D-pad/left stick navigation; Cross submit, Circle cancel.|NOT TESTED|
|Switch device|Keyboard↔DS4 prompts/input work, held controls released after reconnect.|NOT TESTED|

## Human audio listening

For every integrated cue judge timing, loudness, clipping, audibility amid overlapping cues, headphones vs speakers, pause/resume and loop seams. **Technical integration does not imply subjective acceptance.** Existing playback is HUD-owned2D; do not expect stereo actor positioning.

| Cue | Technical coverage | Subjective result |
|---|---|---|
|Light / heavy impact|Integrated;15F automated PASS|NOT TESTED|
|Successful parry / dodge|Integrated;15F automated PASS|NOT TESTED|
|Hard-floor steps|Integrated;15F automated PASS|NOT TESTED|
|Skeleton/Crawler/Wisp attacks|Integrated;15F automated PASS|NOT TESTED|
|Boss telegraphs / Forgotten Pulse|Integrated distinct mappings;15F automated PASS|NOT TESTED|
|Ambience / exploration music|Integrated loops/fade;15F automated PASS|NOT TESTED|
|Seal / Release stingers|Integrated confirmation-only;15F automated PASS|NOT TESTED|
|Wet-specific steps|MISSING; hard-floor fallback|BLOCKED missing suitable asset|
|Dedicated boss / ending music|MISSING; stingers are not scores|BLOCKED missing suitable assets|

## Human visual acceptance

At1280×720 and1920×1080 plus Expo monitor, inspect character visibility, camera cutaways, three enemy/both boss warnings, UI scaling/contrast, Journal scrolling, Memory visibility, low-poly consistency, each region's lighting, transition continuity and both ending panels. Each item **NOT TESTED** until a person reviews it. Automated screenshot inspection only confirms rendered output, not artistic acceptance.

## Performance playtest

Keep build/resolution/quality/device/power mode fixed. After warmup, record a60–120s repeatable traversal segment and each boss fight, then repeat twice. Capture frame times/FPS, P95/P99, managed/process memory/GC, audio concurrency, CPU/render/GPU counters where available, transition stutters and input/audio glitches. Do not compare Editor wall intervals to player FPS. Optional profiler attachment should be recorded because it adds overhead.60FPS preferred/30FPS prototype minimum are provisional hardware-specific targets, not universal acceptance. A30s stationary startup benchmark does not validate boss/traversal or long-session memory stability.

## Sign-off

Gameplay: NOT TESTED; visual: NOT TESTED; audio: NOT TESTED; physical DS4 USB: NOT TESTED; Bluetooth: NOT TESTED; complete journey/both endings: NOT TESTED; target-device performance across gameplay: NOT TESTED. Tester/signature/date: __________.
