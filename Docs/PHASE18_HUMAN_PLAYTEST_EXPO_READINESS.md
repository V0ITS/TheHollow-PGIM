# Phase18 — Human Playtest & Expo Readiness

Review **9 November 2026 — Stage A technical preparation; Stage B NOT TESTED**. Final gate evidence: `Docs/Evidence/Phase18/acceptance-closing-check.json`. Stage A is preparation for human evaluation, not acceptance of gameplay quality or Expo suitability. No human findings were supplied. No runtime, balance, story, asset or build changes were justified or made. Stop after Stage A pending real results and explicit approval; no Phase19, permanent save/load or release packaging.

## 1. Baseline and evidence provenance

Before edits, inspected STATE, development progress, cleanup policy, Phase17 report/closing JSON, Phase16 manual checklist and issue register. Verified all **139 Phase17 closing hashes**, all **315 accepted build payload hashes**, ten Phase17 gates and eight accepted suite results. Immutable `Evidence/Phase18/baseline.json` records inventories, source, manifest and inherited results. Phase17 build02 remains the executable used here: `Builds/Development/TheHollowBelow_Development.exe`, Unity6000.6.4f1, Windows x86_64 Development/Mono, URP, entry FiveRegions plus five additive dependencies. Accepted build Unity/wrapper **0/0**, 0 errors, 10 deprecation warnings; payload207,793,761bytes.

Source fingerprint before/after: `eed5fc3e71fb0886649e24ad451ed56b11364fc8d854857fe59c3e044b44ee56`. Historical evidence stays pinned; shared status/GDD/issue documents are deliberately superseded and listed by the closing verifier. Build reused unchanged, not mislabeled as a fresh rebuild. No source fingerprint exception is needed in Phase18.

## 2. Existing five-region flow audit

Evidence: production `Stage01Progress`–`Stage05Progress`, `StageInteraction`, `WorldSession`, HUD/input source, accepted Phase17 Windows journey03 and fresh presentation suite. Physical forward/back traversal is technically verified, including both bosses, rewards, puzzles, endings and rollback, but the automated journey used virtual-pad, survival, damage and snapshot fixtures. It is not proof of unaided human completion.

| Existing region | Start/objective/prerequisite and available demonstration | Human question / short-slot limitation |
|---|---|---|
|Forsaken Gate|Normal executable starts Ethan here; THE PATH AHEAD objective. Enter hall, inspect locked gate **before collecting key**, follow matching-mark clue, return/unlock/reach exit. Sword encounter, dodge/parry, optional Guardian Echo and Journal; Echo unlocks Counter.|Can newcomer find prompt/key and distinguish attacks? Starting position exists; clarity/readability NOT TESTED. Best initial candidate for a short visit.|
|Drowned Halls|Reach through Forsaken progression; inspect sluice/lever plates and Echo clue, solve three-lever sequence, collect Iron Sword reward, enter Drainage Passage. Wrong order resets puzzle, not inventory.|Clue comprehension, wet-area navigation and reward/equip clarity NOT TESTED. Extension only if real session permits.|
|Forgotten Archive|Reach after Drowned; collect three fragments, compare Journal chronology, reconstruct symbols, exit toward Sanctum. Existing optional hints after failed attempts.|Three-fragment prerequisite must remain; memory relevance and unaided sequence inference NOT TESTED. Longer session.|
|Broken Sanctum|Reach after Archive; enter Warden arena, fight both phases, defeat, collect Guardian Blade, proceed. Inventory equips reward; optional contextual reflection follows legitimate state.|Memorability/telegraph/readability and difficulty NOT TESTED. Judgment is not parryable. Do not promise boss within short slot.|
|Heart of the Hollow|Reach after Sanctum; defeat Unremembered; inspect Seal/Release, preview then separate confirm or cancel. Pulse cannot be parried. Memory context is optional, not extra ending gate.|Player understanding of consequences and both boss phases NOT TESTED. Two endings need separate valid runs or actual checkpoint rollback/refight; no postboss autosave promise.|

### Recommended presenter route

1. Start a fresh **normal launch, no QA arguments**. Tell player only: “Explore, read THE PATH AHEAD and use the interaction prompt.” Record launch/world-ready/play start separately.
2. Candidate core: move through early Forsaken, observe a real first encounter, try basic/heavy/dodge and parry when appropriate; inspect gate, find key from clue, unlock. If player naturally reaches Guardian Echo, collect it and read Journal. Counter requires unlock and energy from successful parries; do not inject energy.
3. Candidate optional stop: walk through the opened exit toward Drowned and show its first objective. End the visit at the player's actual reached point, even if still in Forsaken. Log assistance, retries and observed time.
4. Reserve lever/archive puzzles, Warden/Guardian reward, Heart and endings for longer B/C sessions. An operator may continue a legitimately played live session and disclose its starting state; this is not evidence that a newcomer can reach it within a short slot.
5. Between visitors, fresh relaunch resets the session. Restart Stage is checkpoint rollback, **not necessarily a fresh Forsaken start**. Preserve crash log before relaunch. No disk save or fixture shortcut.

GDD's **5–10 minute Expo excerpt** and **30–60 minute campaign** remain design targets, not measured durations. No verified demo duration or promise that this whole candidate route fits a slot. Select final scope only from C12 timings on the intended Expo machine, including launch/reset and assistance. No separate demo scene or progression bypass introduced.

## 3. Player experience matrix

“Technical PASS” below means automated behavior/provenance, never fun, satisfying, intuitive or balanced. Human acceptance for **every row: NOT TESTED**; record in A/B/C form.

| Category | Technical verification / current scope | Required human observation |
|---|---|---|
|Movement / camera|WASD and stick bindings; camera-relative movement, fixed isometric tracking; geometry/clearance and five-region traversal checks pass. Interaction2.3m plus LOS/target availability, normal combat state, alive/unpaused.|A02/A05: occlusion, collision, apparent reach and tracking during combat; no visual-quality inference from traversal.|
|Sword|Existing basic/heavy/Wide Slash and equipment data preserved; combat/animation tests inherited.|A04/B06: facing, hit readability, cadence, deliberate control.|
|Greatsword|Existing style/timings and tests preserved, no demonstrated normal-build acquisition path.|B07/C07: **access coverage gap**; only assess if legitimately accessible, else BLOCKED. QA-injected loadout is separate technical evidence.|
|Battle Axe|Existing style/timings and tests preserved, same acquisition limitation.|B07/C07: readability and animation only on legitimately accessible loadout; no invented weapon progression.|
|Guardian Blade|Warden reward/equip/rollback verified in Windows journey; source keeps reward gating.|B09: discovery/equip, distinct feedback and usability after actual victory.|
|Basic / Wide Slash / dodge / parry|Combat suites plus32attack-parry timing rows inherited; buffer0.1s, active0.2s, recovery0.25s, cooldown1s unchanged.|B06: hit feedback, cancel timing, dodge escape, parry success/failure and un-parryable cues.|
|Echo Counter|Optional Guardian Echo unlock,25energy/parry,50cost,4s cooldown; availability/authority checked fresh.|B06: unlock/energy/cooldown comprehension; no automatic unlock.|
|Lost Skeleton|Enemy FSM, attack/parry/damage and audio behavior inherited unchanged.|A04/B08/C03: first threat, windup and damage understanding.|
|Mire Crawler|Enemy behavior and combat/audio suites inherited unchanged.|B08/C03: silhouette, approach and readable attacks.|
|Arcane Wisp|Projectile/combat/parry and magic cue implementation preserved.|B08/C03: projectile origin, direction and defensive response.|
|The Last Warden|Two-phase FSM, death/reward/rollback, Windows encounter verified; no balance change.|B09/C03/C07: telegraph, phase change, Judgment avoidance, presentation.|
|The Unremembered|Two-phase encounter/refight, Pulse and endings verified with fixtures.|B10/C03: recognize Pulse, sustain real fight, understand defeat transition.|
|Memory Echo / Journal|Fresh checks: availability/range/LOS, dedup, input/modal, rollback and restore.|A/B03/C08: find entry, navigate/scroll, understand clue and unlock.|
|Six reflections / environment|Original memories and six reflections preserved; contextual Forgotten Promise and aftermath checks pass.|C06/C08: legibility, meaning, cohesion and environmental storytelling.|
|Seal|Preview/confirmation/cancel/rollback/narrative assertions pass; Ethan remains to hold seal.|C09: actual player's explanation and listening/visual review.|
|Release|Same valid-state checks; Ethan escapes, entity released; no third ending.|C10: understanding consequences, without leading the answer.|

## 4. Player package and manual protocol

- Standalone `PHASE18_EXPO_QUICK_START.md` and **one-page A4 `PHASE18_EXPO_QUICK_START.pdf`**: launch, dependencies, initial720p/windowed configuration, input, objectives, Journal, recovery and bug reporting. Export: `python Docs/build_expo_quick_start.py`; page/text/bounds checked in closure.
- `PHASE18_HUMAN_PLAYTEST_RESULTS.md`: blank session/device/build/time record; A01–A07 first impression, B01–B11 normal progression, C01–C12 presentation/endings; actual timing and assistance fields, bug reproduction form, human sign-off. All initial results **NOT TESTED**, no identities/opinions/scores invented.
- A: first fresh launch, observe before offering help. B: legitimate prerequisites, checkpoint/death, puzzles, region transitions, weapons/bosses. C: actual listening, visual/animation/Journal/reflections and both endings. Stop and record a blocker rather than inject state to finish.
- Same build hash across sessions; log actual GPU/API, resolution, power/focus state, controller USB/BT, volume and hardware. Don't use automated journey time as human duration. Explicit approval and real findings are prerequisites to Stage B polish.

### Controller audit

Authoritative asset: `Assets/_Project/Settings/HollowInputActions.inputactions`; action-to-consumer review recorded in `Evidence/Phase18/controller-source-audit.json`. **Q = Gameplay/UsePotion**, consumed by PlayerRpg as Healing Potion; **Tab = UI/Inventory**, Journal reached through Inventory. All quick-start keyboard and DS4 labels match asset and HUD behavior. R2/R1 basic/special, Cross dodge or contextual submit, L1 parry, L2 Counter, Square interact, Triangle potion, Touchpad inventory, Options pause, Circle cancel; left stick movement, right stick aim (not camera), D-pad UI. Keyboard arrow UI, Enter submit, Esc contextual cancel/pause; mouse does not aim combat. Generic select fallback preserved. Physical DS4 USB/BT **NOT TESTED**; virtual input is not physical compatibility. Use keyboard/mouse fallback if unavailable; do not install drivers/emulators speculatively.

## 5. Performance review — actual Windows evidence

Two sequential existing-build runs requested `-force-d3d11 -force-device-index 0`; runtime/log confirms **NVIDIA RTX4050 Laptop GPU / Direct3D11** for both,1280×720 Ultra,vSync1. Existing observer: initial world readiness/preloads,10s warmup, then30s stationary Forsaken wall-frame observation. Same GPU/API does **not** control cache temperature, focus, scheduling, clock or power. Run01 focus disruption makes the pair unsuitable for a clean improvement claim. No cache clearing. No fresh moving route/boss run was required for unchanged runtime; those segments remain explicitly historical.

| Evidence | Actual GPU / API | World-ready / first region preload | Observation after warmup | Finding |
|---|---|---|---|---|
|18startup01|RTX4050 / D3D11|6.183s /2479.21ms|30.013s,3025frames,100.79FPS,P9914.37ms,max**8345.24ms**|1frame>100ms,1unfocused sample; focus-correlated gap remains OPEN.|
|18startup02|RTX4050 / D3D11|4.081s /404.33ms|30.002s,4143frames,138.09FPS,P9913.99ms,max27.58ms|0frames>33.33ms; all sampled frames focused. Limited idle observation, not Expo acceptance.|
|17idle01|RTX4050 / D3D12|8.192s /4501.82ms|30s,139.43FPS,P9911.34ms,max14.975ms|Different API from18; no direct controlled speed comparison.|
|17journey03|Intel UHD / D3D11|See historical summary/preload records|401.884s,55323frames,137.66FPS,P9914.10ms,max97.87ms; includes120.016sidle|Windows route/boss/lifecycle fixtures; different GPU from18.|
|17journey02 failed|Intel UHD / D3D11|Separate earlier interrupted run|104.306s focus-correlated gap,45s wall-deadline failure|Not established navigation blocker; cause unknown; same-build03passed.|

New gap detail:18startup01 frame673 reports focused=False/voices0; frame674 reports focused=True with8345.2353ms wall interval, MainThread8344.9298ms, GC0 unchanged53→53,6532allocated bytes in recorded frame. Focus flag samples do not identify where time was spent inside the interval. GC0absence alone does not prove OS/driver cause or exclude other stalls. Full outlier retained; no silent filtering. Summary focused=False is a summary sample, not the focus state of every frame. `performance-review.json` records neighboring rows, input/log hashes and scope. New issue18-001 remains OPEN; no demonstrated causal equivalence to historical16-006 or17-002.

Startup != first-load preparation != ordinary gameplay. Preloads occur before observation; first-region delay varies and is not a30s-frame hitch. Historical journey segment timings below are **automated, not human**:

| Phase17 journey03 segment | Seconds | P99 / max ms |
|---|---:|---:|
|Forsaken route|31.101|15.36 /29.12|
|Drowned puzzle / Archive puzzle|22.553 /28.475|14.55 /18.29;14.48 /97.87|
|Forsaken→Drowned / Drowned→Archive|9.338 /8.374|17.82 /25.75;14.80 /28.32|
|Archive→Sanctum / Sanctum→Heart|11.290 /5.923|11.85 /77.66;11.73 /13.52|
|Warden combat|24.955|13.80 /40.92|
|Unremembered combat / refight|21.650 /21.629|14.57 /27.81;14.32 /15.22|
|Extended idle|120.016|11.32 /14.66|

External Windows memory sampler:18run01/02 **99/92 valid samples,0API errors**; peak working set453,369,856 /435,912,704bytes; peak private commit805,068,800 /754,802,688bytes. These are entire-process samples, not a long-session leak verdict. Embedded Mono memory zeros remain unavailable. GPU/DSP counters that are unavailable/zero do not prove zero cost.

**Historical1816.26ms hitch stays OPEN_UNATTRIBUTED.** Neither focused run02 nor prior clean journey resolves it. Expo hardware needs actual focused play, transitions, bosses and focus/reconnect recovery with timestamps/logs. If recurrent, capture profiler/OS trace around a reproducible stall before selecting a fix; no speculative performance patch.

## 6. Audio / visual acceptance and gaps

| Coverage | Technical state | Human listening / visual acceptance |
|---|---|---|
|Footsteps|Distance-based hard-floor retained; wet-specific footsteps PENDING16-002.|C01 NOT TESTED: onset/stop, wet mismatch, consistency.|
|Combat impacts / parry / dodge|Confirmed-hit cues and defensive success/failure architecture preserved;18audio scenarios inherited.|C02 NOT TESTED: sync, clipping, volume and differentiation.|
|Enemy attacks / boss telegraphs|Existing attack/magic/phase/defeat cues and unparryable-Pulse distinction preserved.|C03 NOT TESTED: audible under simultaneous sounds, threat recognition.|
|Ambient loops / exploration music|Existing streaming, fade/pause/resume and bounded voices preserved.|C04 NOT TESTED: loop seams, balance, headphones/speakers.|
|Boss music / ending cues|Dedicated boss and ending music PENDING16-003; existing warning/stinger/confirmation cues remain.|C05 NOT TESTED: ending timing and presentation; stinger is not a dedicated score.|
|Low-poly identity / lighting / UI|Existing assets, GUIDs, shaders and HUD intact; fresh startup0missing scripts/unsupported shaders.|C06 NOT TESTED: all five regions, silhouette, contrast, text720p/1080p and display scaling.|
|Animation / camera / narrative|Existing architecture and technical tests retained; no visual polish inferred from nonblack screenshots.|C07–C10 NOT TESTED: collision/occlusion, style consistency, six reflections and both outcomes.|

No assets downloaded/imported/relicensed. Exact existing external inventories/licenses preserved, including reviewed Kenney ZIP retained without import. Stage A checklist completeness does not waive pending listening/visual approval.

## 7. Expo operator readiness checklist

| Item | Stage A evidence/preparation | Human action before Expo sign-off |
|---|---|---|
|Windows executable/dependencies|315hashes match accepted build; two clean process exits, readiness true.|Launch normal EXE on actual Expo PC; retain whole Development payload.|
|Startup reliability|2fresh runs0/0; world owners1each,6scenes,0runtime errors. Focus-gap OPEN.|Repeat normal startup/reset and note stalls; resolve/accept blockers explicitly.|
|Controls / fallback|Bindings verified and printable; keyboard/mouse available in runs.|Execute A/B; if controller absent/fails, verify fallback and disclose scope.|
|Resolution / UI scaling|720pwindowed recommendation; no complete settings menu promised.|Check actual monitor720p/1080p and Windows scaling, readable HUD/panels.|
|Volume / audio|Windows/headphone adjustment instructions; source coverage documented.|Listen C01–C05, set comfortable level, report missing/overpowering cues.|
|Gamepad connectivity|DS4mapping correct; no physical operation.|USB/BT if available, every mapping, disconnect/reconnect and fallback.|
|FPS stability|SameGPU/API idle pair, honest outlier; historical journey separated.|Focused real route/boss observation on Expo machine; log focus/power.|
|Crash recovery|Log path and relaunch steps prepared; checkpoint rollback automated history.|Rehearse normal exit/relaunch, preserve Player.log first; explain lost session. No crash invented.|
|Demo progression|Forsaken core candidate + optional continuation, prerequisites preserved.|Measure C12 real reach/time/retries; select slot-specific route.|
|Presenter instructions|Observe before hint, record assistance, pause if needed; fresh relaunch between visitors.|Rehearse setup/reset and boundaries; don't describe prepared late state as fresh completion.|
|Known limitations|No permanent save/settings suite, four-style access gap, audio gaps, hitch/focus open, dev build.|Record actual blockers and explicit human risk/sign-off decisions.|

## 8. Changes, regression and preservation

Changes are documentation, printable exporter and Phase18 evidence scripts/results only. **No gameplay defect fix, speculative polish, balance or runtime change**; no rebuild needed. Performance observations do not establish a reproducible root cause for a safe code patch. For a later eligible defect: preserve repro → verify root cause → smallest fix → meaningful regression → retest → rebuild if runtime changes; balance needs approval.

Fresh `FiveRegionChecks.RunPresentation`: **Unity/wrapper0/0**, marker `HOLLOW_15F_FOCUSED_OK`,22assertion lines including initialization/geometry, Journal/input/modal, original memories/six reflections, rollback, both ending conditions/narrative, authority and cache context. Source unchanged before/after. Two rendered Windows startups **player/wrapper0/0**, exact executable/log hashes. No competing editor/player launches.

Eight Phase17 suites **inherited, not rerun** because all source/assets/settings and logs remain identical: five-region19scenarios, lifecycle8, journey15scenarios/16891trace rows, attack-parry32timing rows, polish7, combat-audio18, combat9markers, enemy-parry11markers; all accepted Unity/wrapper0/0. Phase17 Windows journey03 additionally16checks forward/back, puzzles, both bosses/refight, Guardian reward, both endings and lifecycle/reload. Automated fixtures remain explicit.

Closing verifier enforces: **1227source/assets/settings files identical**,640uniqueGUIDs; no baseline deletions;315build payloads unchanged;244baseline external audio entries and5787other external entries unchanged, exact previously reviewed ZIP only. Original GDD template and historical evidence preserved. Shared docs/GDD/flowchart/PDF are maintained in place. No clone, backup archive, external output folder, global cache clearing, asset download, scene or build addition. Full manifests/hashes in closing JSON.

## 9. Stage A gates / Stage B boundary

| Gate | Evidence / preparation criterion | Status |
|---|---|---|
|1Baseline verified|Immutable139closing/315payload audit, source matches accepted17|PASS|
|2Expo flow audited|Five prerequisites and bounded candidate route, no invented timing|PASS|
|3Quick-start completed|Standalone Markdown + validated one-page printable PDF|PASS|
|4Human protocol prepared|Blank A/B/C matrices and sign-off; all NOT TESTED|PASS|
|5Controller docs verified|Action/consumer audit, Q/Tab and DS4mapping preserved|PASS|
|6Performance reviewed|SameGPU/API runs, raw focus outlier, historical separate; hitch OPEN|PASS|
|7Audio/visual gaps documented|Coverage/pending assets + actual human checklist|PASS|
|8Issue register updated|16-006/17-002 remain OPEN;18-001 observation documented|PASS|
|9Relevant regression passed|Fresh22presentation checks0/0 +8inherited suites with provenance|PASS|
|10Preservation passed|Machine closing inventory/source/build/external/GUID/PDF checks|PASS|

Gate statuses are finalized by successful `python Docs/Evidence/Phase18/verify.py closing`; a failed check blocks the Stage A marker. Stage A PASS does not mean no open performance issues or accepted presentation. **Stage B = NOT TESTED; Expo = NOT ACCEPTED.** Blockers: actual usability/progression/combat/boss evidence; visual/listening/narrative/endings; physicalDS4if available; real Expo route timing/reset; unexplained hitch/focus stalls; pending wet/boss/ending audio; Greatsword/Axe normal-access coverage. No human-risk acceptance inferred.

## 10. Exact human handoff

1. Open/print quick-start PDF; open results form. Record real tester/observer/date/build hash and target hardware/display/audio/input configuration.
2. Launch accepted EXE normally with dependencies, without QA flags. Run A first; record start/ready/end time, confusion and exact words, assistance and failures.
3. Run B through legitimate prerequisites/checkpoints, deaths, puzzles, weapons and bosses. Record inaccessible loadouts as BLOCKED with evidence, not invented progression.
4. Run C after legitimately reaching content; listen/review all listed items and each ending in valid state. Test physicalDS4USB/BT if available, otherwise retain NOT TESTED and document keyboard fallback.
5. Rehearse candidate demo on actual display/PC; measure reached content and setup/reset time. Preserve Player.log before any crash relaunch, with reproduction timestamps and focus state.
6. Return completed real findings and explicitly approve Stage B triage/polish. Until then Stage A ends here; no automatic Stage B/Phase19 or release packaging.
