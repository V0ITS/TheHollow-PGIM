# Phase16 — Windows Development Build & Manual QA

Review8 November2026 — **TECHNICAL PASS / AWAITING HUMAN QA**,10/10technical gates supported; closing verifier records final export/hash validation. Human gameplay/visual/audio/physical-controller acceptance NOT TESTED. Development testing only; stop after16. No permanent save/load, new gameplay, final release packaging or Phase17.

## Pre-build audit

Read STATE/progress/cleanup policy,15F/15E/15D.2 reports and GDD before modifications. Current source matched historical `845ffe91bf3d9edde9a3fb96fc56c27d1f83587f86f65807e69114a5bde85fa8`;114closing hashes and13actual15F runs verified.15F remains9/10with audio pending;15E closure was valid. Immutable `Docs/Evidence/Phase16/baseline.json` pins original source/assets/settings/packages, documents, previous runs and external audio inventory.

- Unity project6000.6.4f1 (12bfff696524); installed Windows standalone support. URP17.6.0, Input System1.20.0.
- No existing build scripts or asset Build Profiles found. Existing EditorBuildSettings lists five enabled legacy stages plus disabled diagnostics, not current connected world. Do not use this list for Phase16.
- Verified `Assets/_Project/World14E/FiveRegions.unity` has one valid FiveRegionWorld bootstrap; runtime code loads five additive dependencies. Build script checks scene references/missing scripts and actual target/backend/graphics through Unity APIs.
- Player identity existing company `The Hollow Below`, product `THE HOLLOW BELOW`;1280×720default, fullscreen window, runInBackground false, Player.log enabled, new Input System active. Existing keyboard/mouse/Gamepad/DualShock-specific touchpad bindings preserved.
- Graphics default HollowURP, render scale1,2×MSAA, HDR, SRP batcher, main-light shadows2048/distance40, four additional lights/object, no additional-light shadows. No graphics downgrade/API override.
- No preexisting Builds directory. `.gitignore` already excludes Builds. Single controlled `Builds/Development/`, ownership sentinel and rebuild-in-place protection; no clones/backups/global-cache deletion.

## Exact build procedure

`python Docs/Evidence/Phase16/run.py build <unique-evidence-label>` launches installed Unity with `-batchmode -buildTarget Win64 -executeMethod TheHollowBelow.Editor.WindowsDevelopmentBuild.Build`. Actual command/log/source before+after captured. Output remains one directory; evidence labels preserve diagnostics, not duplicate build payloads.

BuildPlayer options **Development | StrictMode**, Windows Standalone64. Script debugging OFF (no debugger diagnosis needed); Autoconnect Profiler OFF (local recorder/TSV evidence avoids requiring a listening Editor). Existing scripting backend/API/quality retained and recorded in `<label>-audit.json`. Require BuildReport Succeeded, zero errors, Unity/wrapper0/0, unchanged source and validated AMD64 PE/runtime dependencies, not merely EXE presence.

Build scenes, in exact order:
1. `Assets/_Project/World14E/FiveRegions.unity` — entry.
2. `Assets/_Project/World14B/ForsakenRegion.unity`.
3. `Assets/_Project/World14C/DrownedThroughRegion.unity`.
4. `Assets/_Project/World14D/ArchiveThroughRegion.unity`.
5. `Assets/_Project/World14E/SanctumThroughRegion.unity`.
6. `Assets/_Project/World14E/HeartRegion.unity`.

Legacy scenes remain in source and original Build Settings; explicit per-build list selects connected-world experience. Dependencies resolved through AssetDatabase/BuildPipeline; Resources carries UI/audio, existing18clips checked. Runtime probe verifies loaded scenes, shaders/scripts, authorities and input action availability.

Executable: **`D:/the hollow/Builds/Development/TheHollowBelow_Development.exe`**. Keep entire directory with `_Data`, UnityPlayer.dll, Mono runtime and other emitted dependencies. No installer/release claim.

## Build attempts / root causes

| Attempt | Unity / wrapper | Actual result |
|---|---|---|
|build-01|1 /1|Preflight QA-tool defect: expected18clips but searched Audio folder excluding3UI clips. Fixed audit search root only; original failure/log preserved.|
|build-02|0 /1|Unity BuildReport Succeeded; wrapper correctly rejected source drift from3URP build-generated serialization files.|
|build-03|0 /1|BuildReport Succeeded/0errors/0warnings; restoration guard rejected Unity's regenerated default-volume subasset IDs. Failure retained.|
|build-04|0 /0|Succeeded,0errors/0warnings; source before/after7395a4ee7ae1d12b50c3f0bafec925050adc59061c18c0d85e4a2b65aad0b875. Wrapper55.19s.|

Build-02 serialized generated URP prefilter fields, populated previously empty DefaultVolumeProfile components, and filled the global runtime settings list. Original bytes of all3files were reconstructed and checked against immutable pre-build SHA256, then restored after Unity exited. Wrapper requires known generated hashes for URP/global settings; for variable volume local IDs it checks the original root reconstruction and19generated components. Recovery text is targeted diagnostic evidence. Build-time generated settings are normal Unity output; gameplay/render quality settings were not deliberately changed. Use the wrapper for repeat builds to restore the input source fingerprint after normal generation.

Actual Unity API audit: active StandaloneWindows64, **Mono2x**, Ultra quality, automatic **Direct3D12,Direct3D11**, default1280×720fullscreen window, Development=true, script debugging/autoconnect=false. Settings/assets remain baseline after restoration.

`build-output-manifest.json`:315files/207,769,081bytes, AMD64 PE validated, required Data/globalgamemanagers/boot.config/Managed Assembly-CSharp, UnityPlayer.dll and MonoBleedingEdge runtime present. Unity also emits a small debugging-symbol folder named `BackUpThisFolder_ButDontShipItWithYourGame`; this is the single current build's generated debugging payload, not a project clone or manually duplicated backup. Retained with diagnostic build. Raw BuildReport option string includes internal Unity flags (including `Il2CPP`); actual backend audited Mono2x and emitted Managed+Mono runtime, so do not infer backend from that internal flag string alone.

## Runtime instrumentation and smoke methodology

`DevelopmentBuildProbe.cs` is compiled only under `DEVELOPMENT_BUILD && !UNITY_EDITOR`; normal launch creates no probe. Opt in with `-hollowQAOutput <evidence-directory>`. It adds one observer object, no gameplay authority, state injection, input remap, balance change, scene fixture, persistent save or graphics-setting override. Recorder handles disposed on disable. Automatic quit only for opt-in QA launch.

Launch actual rendered EXE at1280×720windowed, no headless/-batchmode/-nographics player flag. Wait for world Ready (timeout60s),10s warmup,30s stationary Forsaken capture. Preallocated frame/counter buffers; TSV/JSON writes after timing. Record real wall-frame intervals, averageFPS=frames/elapsed, median/P95/P99/max, GC.CollectionCount, GC.GetTotalMemory, process working set/private bytes, audio source playing flags, available Unity counters with units. Startup screenshot captured after profiling for technical nonblack output inspection; no screenshot archive. Log includes actual GPU/API initialization. Normal run's focus/background behavior retained and sampled.

Idle sampling only: not full-game performance, boss/transition stress or long-term leak proof. GPU/DSP unavailable or zero counters are not fabricated measurements. Audio concurrency is source playback state, not physical DSP voice trace. Input initialization is not physical keyboard/controller play. Optional captured screenshot proves rendered content only, not subjective visual acceptance.

## Regression strategy

All preexisting Assets/Packages/ProjectSettings and test bodies are hash-protected. Only additive editor build automation and opt-in development-player observer introduced.13prior15F suites are inherited **only for byte-identical relevant gameplay**, with historical/current fingerprints separately recorded; not falsely reported as freshly rerun. Fresh focused15F and lifecycle14E smoke suites will check current Editor compilation/runtime independently; actual player build compiles and exercises development-only probe. No justification to rerun all13unchanged suites automatically.

## Manual readiness / issues

`Docs/PHASE16_MANUAL_PLAYTEST_CHECKLIST.md` covers startup, controls/Wide Slash/Counter, four weapon styles, five-region forward/backward journey, three enemies/two bosses, six reflections/Journal, both valid endings, checkpoint/lifecycle/quit, separate DS4 USB/Bluetooth, every audio cue, UI/visual scale and target-device performance. All human tests NOT TESTED. Greatsword/Battle Axe are supported demo/test styles, not promised normal campaign loot; mark access limitation instead of injecting them as human progression evidence.

Audio: existing integrated cues technically tested15F; wet footsteps/dedicated boss/ending music MISSING, no downloads/substitutions. Subjective audio/visual acceptance NOT TESTED. No physical DS4 operated; USB/Bluetooth NOT TESTED, virtual tests do not prove hardware compatibility.

`Docs/PHASE16_QA_ISSUES.md` distinguishes actual defects, corrected build tooling and known coverage gaps. No invented critical gameplay issues.

## Runtime results and log review

`smoke-01`: actual rendered Windows player **exit0/wrapper0**, six loaded scenes, world Ready/Forsaken, exactly one player/camera/listener/input/HUD/session,0captured errors,0missing scripts and0unsupported shaders. Screenshot reviewed by agent: visible room, Ethan, lighting/shadows and HUD; no black/pink output. Input System/Windows.Gaming.Input initialized; detected Keyboard+Mouse only. Authority counts and missing-asset checks cover loaded startup objects, not every later encounter. Human input responsiveness/artistic/audio acceptance remains NOT TESTED.

Player.log confirms Mono and D3D12 RTX4050. No fatal exception/crash. Nonfatal diagnostics retained: failed D3D12 info-queue query0x80004002; broken IDXGISwapChain frame-statistics timestamps with CPU-side fallback. Probe wall-frame times use realtime clock. Shutdown emits `MemoryLeaks` allocation report57,092bytes; this does not establish a growing gameplay leak. Normal input/physics shutdown and process0 observed. No physical sound-output acceptance inferred from log/source playback flags.

## Actual Windows performance

Hardware: Windows11Home Single Language, i7-13620H(10cores/16threads),16,869,351,424bytes installed RAM, RTX4050Laptop GPU driver31.0.15.4618. Actual API D3D12;1280×720windowed, Ultra, vSync1,targetFrameRate−1. Laptop power/thermal/background workload not controlled. Development/probe overhead included; no Editor timing converted to FPS.

| smoke-01 measurement | Result |
|---|---|
|Sample|10s warmup +30.0019s stationary Forsaken;3,975frames; focused throughout|
|Average / median|132.49FPS /6.9522ms|
|P95 /P99 /maximum|7.5272 /14.5379 /1,816.2627ms|
|Managed bytes start→end|9,392,128→9,830,400 (GC.GetTotalMemory,false)|
|GC generation deltas|33/33/33; overlapping generation counters, not99distinct collections|
|Unity used/reserved median|468,708,384 /863,711,976bytes|
|GC allocated/frame median /max|6,400 /6,427,224bytes|
|Audio used median /sources|2,215,078bytes;3HUD sources, peak2playing|
|Main Thread /GPU marker medians|6.938 /0.7936ms; available recorder values, not exclusive CPU work or complete GPU analysis|
|Animation evaluation /AudioManager medians|0.0147 /0.0424ms; narrow markers, not total animation/DSP cost|
|Rendering limitations|82,202median triangles; draw/batch counters all-zero, Render Thread/DSP unavailable; unknown costs|

One frame exceeded33.33ms (also100ms), at frame3527/time26.4647s. Its Main Thread marker was1,815.1249ms, GPU marker0.7793ms and frame allocation6,400bytes. Adjacent intervals returned to17.77/11.60ms. Main Thread includes waits; evidence cannot establish GC, GPU, audio or OS root cause. Severe isolated hitch is retained as HIGH investigation issue; high average FPS does not erase it. Repeat same-build idle run and external Windows memory sampling are recorded separately below.

Mono Process.WorkingSet64/PrivateMemorySize64 returned0: **unavailable/invalid readings**, not zero process memory. Unity allocator memory is not total process memory. Initial additive-load times414.35/788.26/45.38/48.25/39.95ms reflect startup preload, not physical seam traversal latency. Boss combat/traversal stutters, input latency, persistent audio glitches and long-session memory growth **NOT TESTED**. Preferred60FPS/minimum30FPS and no recurring stutter are **not accepted across gameplay** from this stationary sample.

## Automated regression results

### Same-build repeat and external process memory

`smoke-02`: player/wrapper0/0, same build/source/settings, six scenes and single authorities,0captured errors/missing scripts/unsupported shaders, rendered screenshot reviewed.30.0056s/4,181frames: **139.34FPS**, median6.9681ms,P958.1537ms,P9914.1628ms,max34.7134ms;2intervals>33.33ms,0>100ms. Focus remained true. Managed9,351,168→9,551,872bytes; generation deltas35/35/35;3audio sources/peak2playing. D3D diagnostics recur; shutdown allocation report59,140bytes. The1.816s hitch did not recur in this repeat but is not resolved. End screenshots have different player pose/location within Forsaken; observer injects no inputs and does not record input/position traces, so these are unattended startup observations, not an exact spatial/input-controlled A/B benchmark.

External Python Windows `GetProcessMemoryInfo(PROCESS_MEMORY_COUNTERS_EX)` sampled approximately every500ms,97valid samples/0APIerrors across49.07s from launch, including startup and post-measurement evidence writing. Whole-run sampled peak working set**671,895,552bytes**, private commit**1,112,735,744bytes**. Approximate15–40s window:49samples, working set640,516,096→663,674,880bytes (median658,804,736); private commit1,060,745,216→1,100,644,352bytes (median1,095,061,504). This window is not precisely synchronized with probe frames. Private commit and resident working set describe different memory measures. Short-run increases do not prove a leak or long-session stability. Embedded Mono process zeros remain invalid; external sampler is the verified workaround. Evidence: `smoke-02-process-memory.json`, `smoke-02-memory-review.json`, both performance JSONs and frame TSVs.

## Fresh and inherited test evidence

Fresh current-source tests: `acceptance-01-focused`22assertion lines and `acceptance-01-lifecycle`8assertion lines, both Unity/wrapper0/0. Markers HOLLOW_15F_FOCUSED_OK and HOLLOW_14E_LIFECYCLE_OK present; no failures. Both before/after fingerprints match build04. No failed regression/retest hidden.

Inherited15F evidence:13suites (14Eworld/lifecycle,14Fjourney,15AUI,15Battack/parry,15Dpresentation,15D.1audio,15D.2combat audio,15Enarrative,15Fpolish,Combat,EnemyParry,Integrated). Historical fingerprint845ffe91bf3d9edde9a3fb96fc56c27d1f83587f86f65807e69114a5bde85fa8; all preexisting source/assets/settings hashes identical. These are historical passes for unchanged gameplay, not13fresh Windows runs. Fresh tests and build04 use7395a4ee7ae1d12b50c3f0bafec925050adc59061c18c0d85e4a2b65aad0b875.

## Preservation and closure

Baseline5,976files;0deleted;1,221preexisting Assets/Packages/ProjectSettings files byte-identical;639unique GUIDs.244external audio entries and5,787other external manifest entries unchanged; original GDD template preserved. Additions limited to build automation/probe with metas and Phase16docs/evidence; allowed changes are documentation, generated IDE project files and evidence verifier. Regions/scenes/prefabs/weapons/balance/boss FSM/rewards/Echo/Journal/canon/endings/checkpoints/audio ownership/licenses/input preserved. No Git repository/commit.

GDD maintenance records build entry and technical status only; gameplay design unchanged, PDF remains nonfinal. Technical gate closure is recorded in `Docs/Evidence/Phase16/acceptance-closing-check.json` after final export/preservation verification. Human acceptance remains separate.

| Technical gate | Result / scope |
|---|---|
|1Pre-build audit|PASS — actual baseline/settings/entry/dependencies|
|2Windows development build|PASS — build04Succeeded, Unity/wrapper0/0|
|3Output structure|PASS — AMD64/runtime dependencies and315file hashes|
|4Runtime smoke|PASS — two actual rendered player exits0/0|
|5Startup/runtime log review|PASS — no fatal exception; nonfatal diagnostics triaged|
|6Automated regression|PASS —2fresh suites,13source-validated inherited suites|
|7Manual QA preparation|PASS — checklist ready; execution NOT TESTED|
|8Performance instrumentation/report|PASS — real player frames/counters + external memory; scope and unresolved hitch documented. This gate is not performance-target acceptance.|
|9Issues/documentation|PASS — reports, register, state/progress and nonfinal GDD/PDF|
|10Preservation|PASS — original source/assets/settings identical,0deletion|

Human gameplay/complete journey/both endings/visual/audio/physical DS4USB+Bluetooth: **NOT TESTED**. Boss/traversal/long-session performance: **NOT TESTED**. Phase15Faudio coverage remains incomplete; technical16closure does not retroactively close it. Stop after16pending explicit approval.
