# Phase17 — Real Gameplay QA & Stability

Closing review9 November2026 — **TECHNICAL PASS / AWAITING HUMAN QA**,10/10technical gates supported; final machine verification recorded in `Docs/Evidence/Phase17/acceptance-closing-check.json`. Runtime tests executed8November; closure continued after server restart. Human acceptance NOT TESTED. Stop after Phase17 for approval. No gameplay design change, save disk or release packaging.

## Baseline audit

Read STATE/progress/cleanup policy and Phase16report/checklist/issues plus15Freport. Before changes verified **81closing hashes**, **315build payload hashes**, source fingerprint `7395a4ee7ae1d12b50c3f0bafec925050adc59061c18c0d85e4a2b65aad0b875`. Immutable `Docs/Evidence/Phase17/baseline.json` records current source/files and previous build manifest. Unity6000.6.4f1, URP17.6.0, InputSystem1.20.0; WindowsAMD64Development|StrictMode/Mono/automaticD3D12,D3D11/Ultra. Explicit FiveRegions entry+5additive scenes retained. Existing output reused: `Builds/Development/TheHollowBelow_Development.exe`.

Prior10/10technical16gates are historical; human and DS4not tested. Existing issue16-006(one1,816.26ms hitch) remains OPEN until reproduction/root cause evidence exists. No causal attribution to GC/shaders/loading based on an isolated frame.

## Reused tools and test scope

- Existing15Fregression runner and suites reused with Phase17evidence routing. Existing16build/smoke wrappers reused; optional arguments/timeout added for longer opt-in runs. Historical evidence files remain intact.
- Existing development-only `DevelopmentBuildProbe` extended with optional `-hollowJourney`, per-frame position/region/segment/GC0/audio concurrency/focus/combat-state trace, world-ready time and a120s post-journey observation. Default30sstartup mode retained; normal EXE launch creates no observer.
- Runtime journey adapter follows existing14Froute and production input/interactions/pathfinding. **Virtual Gamepad and survival invulnerability**; second ending uses explicit distinct-checkpoint snapshot fixture, death uses direct lethal damage fixture. No claim of normal human difficulty/progression or physical controller acceptance. Simulation uses real player delta, not Editor fixed1/60.
- Frame capture excludes initial load/warmup; initial regional load times and worldReadySeconds separate startup from postwarmup frame timing. New-process launches are not guaranteed cold OS/shader cache. No cache deletion/reboot to manufacture cold-start evidence. Idle/transition/combat/refight/backtracking/lifecycle/postjourney segments reported independently.
- No production gameplay code changed unless a reproduced defect demands a minimal correction. Instrumentation changes require rebuild; old binary fingerprints retained in baseline.

## Original-build Windows revalidation

`baseline-start-01`: actual rendered player/wrapper0/0; source matches16. Six scenes/single authorities,0captured errors/missing scripts/unsupported shaders; Keyboard/Mouse.30.0068s/4,227frames:140.87FPS,median6.9535ms,P957.7113ms,P9913.9404ms,max61.5598ms. No reproduction of1,816ms hitch in this sample. Preload716.82/780.34/68.45/39.33/41.90ms; not seam latency. New-process startup, cache state unknown. Memory/Player.log stored beside result. Does not prove journey.

## Controller audit

Input asset hash and all bindings recorded in `controller-audit.json`; preserved mapping source. PnP name-filter discovery returned only **XBOX Synthetic Gamepad Bus**; baseline Unity player enumerated Keyboard/Mouse, no physical DS4. This is not hardware operation evidence. USB/Bluetooth **NOT TESTED**. Virtual pad used by automated journey is explicitly synthetic. No emulation installation/mapping changes.

Parry source audited:100ms input buffer,0.20sactive,0.25srecovery,1scooldown; recovery-only attack cancel retained. All timing/damage/style/FSM/assets remain protected by hashes and focused tests.

## Technical visual/audio review scope

Source audit pins unchanged PlayerCombat/ParrySystem, HUD/audio and AtmosphereOcclusion hashes. Existing15Dpolish suite checks humanoid graph/clip event ownership, attachments and four weapons, pose transition into parry, dodge feedback, both boss phase presentation,37lights/one shadow, shared-camera occlusion ownership/restore, Memory pickup cue and pause/restore behavior. Combat-audio suite exercises attacks/parry/dodge/footsteps, enemy/boss/Pulse/ending cues, bounded source ownership and cleanup. World/lifecycle suites check HUD, both endings and pause; journey exercises actual runtime path and rendering. UI scaling/Journal subjective readability remain manual, with inherited15A/15E/15Fcoverage applicable only to unchanged sources.

Forgotten Pulse retains unparryable rule, separate visual pose/telegraph and dangerous`magical_3`warning instead of parryable whoosh. Audio remains shared HUD2Dwith explicit distance attenuation, maximum10sources, no new manager. Source flags/playback do not establish speaker output, mix quality or subjective telegraph clarity. Wet footsteps/boss score/ending score and human listening remain pending.

## Repeatable benchmark protocol

1. Confirm accepted build payload hashes, laptopGPU/driver/display/power state; no concurrent Unity regression process during player benchmarks.
2. New-process baseline uses verified16binary before instrumentation changes. Instrumented build then runs `python Docs/Evidence/Phase17/run.py smoke journey-02 journey`; later repeat startup on that exact build using idle mode. No strict cold-cache claim; OS/driver caches remain intact.
3.1280×720windowed/Ultra/vSync1; worldReadySeconds plus5preload durations record initialization,10swarmup precedes frame recording. Runtime trace splits physical seams, puzzles/routes, both bosses/refight, endings, backtracking, lifecycle/reload and120spostjourney observation. Aggregate journey FPS includes menu pauses and fixture work; segment figures are more informative.
4. Python Windows process memory sampler runs approximately500ms over entire process; Unity wall-frame/counter trace runs per frame. GC0changes correlate with outlier intervals, but cannot alone establish a GC causal duration. Main Thread includes waits; GPU marker can lag. No causal shader/loading attribution without timeline evidence.
5. Counters missing/zero remain unknown; audio concurrency is sampled source.isPlaying, not DSP voices. Observer periodically refreshes lazily created audio source list. Diagnostic buffers capacity180,000increase managed footprint versus16; do not interpret that difference as production memory regression. Long-term leak acceptance remains beyond a single multi-minute fixture run.

True cold-cache startup and human freeform extended gameplay are **NOT TESTED**. If1.816shitch cannot be reproduced/attributed,16-006stays OPEN. Passing investigation means collecting and reporting evidence, not declaring the hitch fixed or universal60FPS.

## Results and closure

Build01 instrumentation compiled and built successfully, Unity/wrapper0/0;315files/207,793,749bytes, fingerprint9385a4b024066fece319c6aa72df2bc047393c0fd3a1f0c45374fb7eabdbdcef. Replaced the controlled build only after retaining16manifest and baseline. First Windows journey failed player3/wrapper1 at initial gate target: runtime stopping tolerance leaves>2.3m interaction radius. Minimal QA-driver correction uses existing NavMesh Approach(target) for gate/key; gameplay range unchanged. Failed log/trace/screenshot preserved; build02retest required. Not reported as a game defect or completed journey.

Build02 Unity/wrapper0/0,315files/207,793,761bytes; source `eed5fc3e71fb0886649e24ad451ed56b11364fc8d854857fe59c3e044b44ee56`. Journey02 verified gate/key fix and Drowned puzzle/reward/physical traversal, then failed player3/wrapper1 on Archive waypoint deadline. Trace analysis found **104,306.44ms wall interval immediately following loss of focus**, GC0 unchanged across that interval; only about4.64s of Archive samples preceded it. This exceeds the45s absolute waypoint deadline and does not prove blocked navigation. OS/window suspension cause remains unproven. Repeat journey03 uses the same frozen build, without a gameplay correction.

Build02 reports0errors/**10warnings**:8obsolete NavMeshLink API warnings in preserved source and2development-symbol deprecation warnings in opt-in probe files. No runtime crash inferred. BuildReport options enum string contains aliases; actual configuration/provenance remains explicit WindowsAMD64/Mono/Development|StrictMode, verified by build config and Mono player log.

Journey02 actually selected **Intel UHD/D3D11**, not baseline RTX4050/D3D12. Preserve raw189.56s/64.21FPS/max104.3s statistics as a failed, focus-interrupted run; do not use it as clean gameplay acceptance or silently remove the outlier. `journey-02-timeout-investigation.json` and `journey-02-performance.json` record the finding. Historical1,816.26ms issue remains separately OPEN, not attributed to this focus event.

### Accepted Windows journey — build02 / journey03

Player/wrapper **0/0**,16named checks;0errors/missing scripts/unsupported shaders. Six resident scenes with one player/camera/listener/input/HUD/session before/after lifecycle. Exact sampled route **Forsaken→Drowned→Archive→Sanctum→Heart→Sanctum→Archive→Drowned→Forsaken**. Gate/key and II–I–III levers/reward, three Archive memories and Shield–Eye–Flame, both two-phase bosses, Guardian reward dedup, Seal preview/cancel/confirm/restart, Unremembered refight, Release preview/cancel/confirm/restart, round trip, lethal-damage/respawn/pause/restart and actual Heart unload/reload all passed. No seam reload during physical traversal. Same-build success establishes the prior Archive deadline failure did not require a navigation correction.

**Limitations:** virtual Gamepad;2000s survival invulnerability; direct lethal damage for death; direct distinct-checkpoint commit for second-ending snapshot and final respawn fixture; programmatic pause/restart/Heart reload. Boss damage in this player journey comes from virtual basic attacks, not direct boss HP mutation. No normal human difficulty or full four-weapon Windows coverage claimed. Synthetic pad removed at completion, so summary lists Keyboard/Mouse while final HUD still shows last gamepad prompts. Normal launch does not install probe or fixtures.

Actual Intel UHD/D3D11,1280×720Ultra,vSync1,focused throughout;401.884s/55,323frames including120.016s postjourney idle.137.66FPS,median7.01ms,P958.91ms,P9914.10ms,max97.87ms,0frames>100ms. World ready4.438s; five additive preload durations689.87/782.04/61.99/39.25/49.41ms. These are preload times, not physical seam stalls.

| Segment | Seconds | Average FPS | P95 ms | P99 ms | Max ms |
|---|---:|---:|---:|---:|---:|
|Forsaken route|31.10|135.37|11.87|15.36|29.12|
|Forsaken→Drowned|9.34|129.68|13.53|17.82|25.75|
|Drowned puzzle/route|22.55|133.73|12.63|14.55|18.29|
|Drowned→Archive|8.37|135.78|11.31|14.80|28.32|
|Archive puzzle/route|28.48|134.40|10.80|14.48|97.87|
|Archive→Sanctum/approach|11.29|140.74|8.01|11.85|77.66|
|Warden encounter/reward approach|24.95|141.58|7.87|13.80|40.92|
|Sanctum→Heart|5.92|137.43|9.68|11.73|13.52|
|Heart approach|6.23|130.40|10.00|31.39|59.53|
|Unremembered|21.65|132.52|12.96|14.57|27.81|
|Unremembered refight|21.63|137.27|10.06|14.32|15.22|
|Backtracking|75.64|140.98|8.02|13.70|57.82|
|Postjourney idle|120.02|138.83|8.76|11.32|14.66|

Segments follow driver labels, so encounter labels include their settling/reward-route work, and ending labels include rollback/next approach. Exact ending/lifecycle metrics plus per-segment counters are in `journey-03-performance.json`. Max97.87ms at Archive frame11556 has GC0delta0;77.66ms transition and59.53ms Heart outliers also have GC0delta0. This excludes an observed collection-count increment in those intervals, not every GC-related mechanism. No profiler timeline establishes shader/loading/driver cause. Historical1,816.26ms remains **OPEN/unattributed**, not reproduced in this accepted run.

External Windows sampler822samples/0API errors: peak sampled working set542.89MiB/private commit773.06MiB. Managed heap29,585,408→32,112,640bytes includes QA buffers and runtime cache growth;GC0/1/2 each+176 (Mono counters, not176independent collections per generation). Audio10HUDsources, peak4playing sampled. No long-term leak conclusion from6.7minutes. Screenshot review confirms nonblack rendered world/Ethan/HUD; human visual/audio acceptance remains NOT TESTED.

Counters: managed allocation median7,298bytes/frame,P9910,732,max26,792,083(initial diagnostic-buffer allocation included); Total Used Memory peak297,771,359bytes, Total Reserved peak698,554,160bytes, audio memory peak3,870,831bytes. Postjourney idle used293,508,923→293,186,346bytes/reserved695,470,968→695,440,868bytes, no monotonic growth established in that window. Triangles median94,981/max228,418; draw-call/batch counters allzero are **unavailable/invalid**, not zero rendering. GPU recorder median3.318ms/P997.908ms/max93.964ms; Main Thread median6.954ms/P9913.889ms/max100.884ms includes waits and asynchronous recorder alignment. Do not infer cause or equate these independent maxima with one frame.

### Repeated startup — build02 / idle01

Player/wrapper0/0, same source/build payload,6scenes/single owners,0errors/missing scripts/unsupported shaders,focused throughout. **RTX4050/D3D12** selected automatically on this launch, unlike journey03IntelUHD/D3D11; no OS GPU setting or project graphics setting changed by QA.30.000s/4,183frames,139.43FPS,median7.03ms,P958.78ms,P9911.34ms,max14.975ms,0frames>33ms. World ready8.192s; initial preload4,501.82/583.28/134.31/120.05/80.65ms. The4.50s preload is observable startup latency, not a measured postwarmup hitch; cause unproven. Cache/power/thermal conditions uncontrolled. Neither launch proves strict cold-cache/warm-cache difference.

External sampler153samples/0errors, peak working set684,339,200bytes/private1,107,333,120bytes over whole process lifetime; GC0/1/2+12,3HUDsources/peak2playing. Same build proves repeatable launch correctness, **not a controlled same-GPU performance comparison**. RTX4050full journey remains unmeasured in this phase; accepted Windows full-route evidence is the IntelUHD run. Historical1,816.26ms hitch remains OPEN; no rendering feature removed and no causal fix claimed.

### Regression and closure

Eight fresh suites completed sequentially on frozen build02source, **all Unity/wrapper0/0**; log hashes/markers and before/after fingerprint verified by `acceptance-01-regression-review.json`. Five-region19scenario lines; lifecycle8; journey15and16,891trace rows; attack-parry32timing rows plus style/lifecycle checks; polish7; combat-audio18; combat9pass markers; enemy-parry11pass markers. These are scenario/measurement counts, not inflated individual assertion totals. Shared handoff: `Docs/PHASE16_MANUAL_PLAYTEST_CHECKLIST.md`.

| Existing suite reused | Coverage and fixture boundary |
|---|---|
|FiveRegionChecks.Run|Five-region ownership/physical seams, Heart boss attacks/phases/unparryable Pulse and state/reward invariants; fixture placement/damage for targeted states.|
|RunLifecycle|Both endings, modal input, checkpoint rollback/reload/restart; direct boss-victory/snapshot fixtures.|
|RunJourney|Editor virtual-input forward/back route, two-phase boss fights/refight, both endings and Journal; invulnerability and second-ending snapshot fixture. Editor timing is not Windows FPS.|
|AttackParryChecks.Run|Sword, Greatsword, Battle Axe, Guardian Blade basic/heavy startup/active/recovery, valid/rejected cancel,100msbuffer invalidation, Echo Counter exclusion, cooldowns/death/reset; synthetic keyboard/DS4 and injected loadouts/targets.|
|RunPolish|Four weapon attachments/pose/parry synchronization, dodge, boss presentation, lighting/occlusion/camera ownership and Memory/pause presentation.|
|RunCombatAudio|Three enemies, both bosses/all three warnings/Pulse, confirmed damage/parry/failed parry/dodge/footsteps, endings, mute/pause/unload/ownership/concurrency; targeted damage/placement fixtures.|
|CombatChecks.Run|Damage rounding/multicollider dedup/range/LOS, basic/Wide Slash, locks/cooldowns, dodge, syntheticDS4, death interruption and repeated respawn recovery.|
|EnemyParryChecks.Run|Skeleton/Crawler/Wisp activation/navigation/attack/parry/nonparry/projectile cleanup, death/respawn and lifecycle with synthetic devices.|

Combat styles, damage/action locks/cooldowns,100msbuffer,.20sactive/.25srecovery/1scooldown, bosses/rewards/puzzles/Memory/Journal/narrative/audio remain source-identical. Runtime probe/driver only changes QA behavior under explicit arguments. No reproduced production gameplay defect justified changing balance or architecture.

## Preservation and acceptance gates

Final review:6,057baseline project files,6,047unchanged,10expected modified,0deleted;1,224original source/assets/settings files identical except the existing opt-in probe. New journey partial/meta introduces one unique GUID;640unique GUIDs total. Four weapons, production combat/FSM/puzzles/checkpoints/Memory/Journal/narrative/audio, input mappings, licenses and original GDD template remain preserved.315build payload files match build02manifest; source `eed5fc3e71fb0886649e24ad451ed56b11364fc8d854857fe59c3e044b44ee56` matches all accepted tests.5,787other external asset entries and244baseline external audio entries unchanged.

External inventory exception transparently reviewed: `D:\THEHOLLOWaudio\kenney_impact-sounds.zip` appeared in current inventory (800,850bytes,SHA256`029d734af1582474edf3a694d1b0cebc97c1c152f2f39fa34d4c2bafc5de77f8`). Readable134members,133file contents match baseline audio-folder hashes. Origin/appearance time not established; filesystem timestamp alone is not provenance. Phase17did not download/create/import it; left untouched as potential user work. Verifier pins only this exact reviewed extra and still rejects baseline modifications/deletions or other unreviewed additions. Do not claim entire external inventory is identical. Evidence:`external-inventory-review.json`.

| Technical gate | Result | Evidence |
|---|---|---|
|1 Baseline audit|PASS|81historical closing hashes/315original build payload hashes, immutable baseline|
|2 Windows startup/lifecycle|PASS|baseline/journey03/idle01player0/wrapper0, owners/respawn/restart/reload|
|3 Five-region automated journey|PASS|16Windows checks, physical forward/back sequence; explicit fixtures|
|4 Combat regression|PASS|fresh attack-parry/combat/polish, four weapon contracts|
|5 Enemy/boss regression|PASS|fresh five-region/enemy-parry/combat-audio; Windows boss/refight|
|6 Performance investigation|PASS|actual segmented Windows frames/counters/memory; historical hitch OPEN|
|7 Controller technical audit|PASS|unchanged bindings/synthetic checks; physicalUSB/BT NOT TESTED|
|8 Audio/visual technical audit|PASS|fresh polish/audio, unchanged sources, rendered image; human pending|
|9 Regression/preservation|PASS|8fresh suites0/0, source/build/GUID/license checks; reviewed external ZIP exception|
|10 Manual QA handoff|PASS|maintained checklist, executable/settings/controls/progression/report format|

GDD reviewed9November, nonfinal; no design/flow change. Existing PDF/flowchart regenerated in place and checked for pages/text/image/bounds. Final verifier captures actual counts/hashes. Technical acceptance does not resolve open performance/audio issues or substitute for human acceptance.

## Human playtest instructions

Launch `D:\the hollow\Builds\Development\TheHollowBelow_Development.exe` normally, retaining Data/DLL/Mono siblings. Start1280×720windowed Ultra; log actual GPU/API and repeat1920×1080UI review. Keyboard:WASD,LMBbasic,RMBheavy,Spacedodge,Fparry,RCounter,Einteract,Qpotion,Tabinventory,Escpause,arrows/Enter UI. DS4intended:leftstickmove/rightstickaim,R2basic,R1heavy,Crossdodge,L1parry,L2Counter,Squareinteract,Trianglepotion,Optionpause,touchpadinventory,Dpad/Cross/CircleUI. Camera is fixed isometric, right stick aims rather than free-camera orbit.

Follow key→II–I–III→three memories/Shield–Eye–Flame→Warden/Guardian→Unremembered→independently valid Seal/Release. Test deaths/checkpoints/backtracking, Journal, both boss telegraphs and Pulse, actual audio output and pause/restart/quit. Record named tester/date/build hash, steps, expected/actual, attempts, region/checkpoint/device/GPU, timestamp/log and screenshot on defects. Shared checklist carries all human rows **NOT TESTED**; missing dedicated audio rows **BLOCKED**. Automated and Windows runtime PASS never imply HUMAN PASS.

Open items:16-006historicalhitch;17-002focus-interruptedrun cause;16-008graphicsdiagnostics;16-009shutdownallocationdiagnostic (not a proven leak); wet-specific footsteps/dedicated boss and ending music; physicalDS4USB/Bluetooth; subjective gameplay/visual/audio; strict cold-cache and freeform long sessions; RTX4050full journey. No permanent save/load or final release package. Stop after Phase17 for explicit approval.
