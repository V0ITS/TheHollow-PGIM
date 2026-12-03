# Stage 1.5 — Performance Root-Cause & Animation Acceptance Recovery

**Review: 18 November 2026. Investigation/report complete: PARTIAL; full acceptance BLOCKED. Stage 2 not started.**

## 1. Root-cause findings and hitch evidence

Historical Stage1 comparison was confounded: baseline encounter100%foreground, after0%foreground. Subsequent experiments also changed GPU automatically. Neither confound alone proves the original regression's cause. No animation performance optimization was justified or applied.

Original `stage15-b-bg2` samples29801/29802:132.044/110.698ms, at cumulative measurement230.423/230.534s. Nearby focus unchanged, GC count unchanged, two audio voices throughout. First spike: main131.581ms, render1.680ms, GPU1.213ms, clip.079ms, physics.315ms, AI update.335ms, audio.380ms, particles.072ms, WaitForTargetFPS1.724ms, Behaviour.569ms, LateBehaviour3.000ms. These inclusive sampled markers cannot be summed; recorder/wall alignment may lag a frame. Neighboring frame's LateBehaviour16.621ms still does not explain the132/110ms pair. GPU zero in an adjacent sample means unavailable, not idle.

**Cause remains BLOCKED.** `stage15-b-bg2-hitches.json` retains neighborhoods. No >25ms encounter frame recurred in the primary valid locked A/B or valid post-fix run. This absence does not clear the original hitch. Logs also contain Unity swapchain timing/VSync fallback messages; driver/OS scheduling remains a hypothesis, not an established cause.

Required additional instrumentation: timestamp-aligned Unity profiler timeline plus Windows ETW/WPR CPU scheduling/context-switch/DPC and DXGI Present trace; per-call Physics query, EnemyBrain/NavMesh request, graph evaluation, asset-load and VFX/audio-event markers; CPU/package temperature/throttle telemetry. Original run has no thermal/power timeline and cannot be retrospectively correlated. New1Hz NVIDIA telemetry covers GPU only; exact CPU power-state causality remains unavailable.

## 2. Valid/excluded runs and locked RTX4050 comparison

Pending foreground batch completed normally: b-fg2, a-fg1, a-fg2 exit0; baseline a03 and restored b02 builds exit0. All three rendered Intel UHD; a-fg1 additionally mixed focus. Source fixture stayed frozen until dependency release.

DXGI inventory: Intel vendor8086/deviceA7A8, NVIDIA vendor10DE/device28A1. DXGI enumeration index1 is NVIDIA, but Unity's actual index1 rendered Intel; verified Unity index0 rendered NVIDIA. Eligibility uses each process's D3D renderer/device/vendor log matched to DXGI plus runtime GPU string, **not index alone**. No native in-process DXGI LUID hook was added.

| Evidence prefix (`stage15-`) | Decision |
|---|---|
| a-bg1 | valid individual background run; no equivalent repeated pair |
| a-bg2,b-bg1,b-bg2 | excluded: focus policy/mixed-focus segments |
| b-fg1,b-fg2,a-fg1,a-fg2 | excluded: Intel UHD; a-fg1 also mixed focus |
| locked-b1 | excluded: interrupted, no live process/completion record; exit unknown; partial log/telemetry retained |
| locked-b2 | excluded: index1 rendered Intel UHD |
| locked-b3 | valid RTX foreground corroboration; before requested OS audio mute, excluded from primary muted pair |
| locked-b4,b5 | **primary Stage1 pair**, RTX foreground, OS audio muted |
| locked-a1,a2 | **primary pre-Stage1 pair**, RTX foreground, OS audio muted |
| fixed-1 | excluded: Skeleton focus fraction.99729 |
| fixed-2 | valid post-audio-fix check |
| fixed-3 | excluded: mixed-focus idle, despite foreground encounters |

All primary measured segments100%foreground;1920x1080,Ultra,D3D11,VSync1,cap-1,development build,six scenes,Forsaken,identical six-segment workload,10s initial and per-segment warm-up,30s measured segments. Same Acer power GUID57db7657-5b02-402a-9992-ae4511b29269 before/after. Baseline temporarily overlays preserved pre-Stage1 scripts; shared diagnostic workload restored in finally. Same observer overhead. No graphics-quality reduction. VSync configuration is identical, but observed~7ms frames show it is not a demonstrated60Hz presentation limiter.

Frame times in ms:

| Version/run | Scenario | Median | p95 | p99 | Max |
|---|---|---:|---:|---:|---:|
| pre a1 | Skeleton |7.063|10.756|13.314|20.362|
| pre a2 | Skeleton |7.123|11.407|13.487|20.473|
| Stage1 b4 | Skeleton |7.074|11.178|13.475|22.248|
| Stage1 b5 | Skeleton |7.031|10.343|13.471|19.513|
| pre a1 | Enemy |7.036|10.222|13.081|18.402|
| pre a2 | Enemy |7.061|11.012|13.572|21.438|
| Stage1 b4 | Enemy |7.092|11.268|13.376|17.832|
| Stage1 b5 | Enemy |7.052|10.522|13.520|18.290|
| fixed2 | Skeleton |6.997|8.738|12.775|19.094|
| fixed2 | Enemy |7.013|9.693|12.927|14.580|

Primary mean p95 pre/Stage1: Skeleton11.082/10.761ms; Enemy10.617/10.895ms. Run-to-run p95 spread.651/.835ms Skeleton and.790/.746ms Enemy. Historical~14.4–14.6ms regression is **not reproduced under these controlled conditions**; two runs do not prove it was solely variance or explain the hitch. Post-fix2 is a single valid check, not evidence that audio routing improves FPS.

Across primary encounters p95 CPU main10.652–11.649ms, render1.737–1.806ms,GPU1.000–1.049ms,clip.034–.042ms; GC.Collect p95=0, but collections do occur outside that percentile. Full medians/p95/max counters, allocations and frame GC counts retained per run. Physics, AI loop, script, audio and particles are available; EnemyBrain/physics-query isolation is not.

GPU temperatures: a1 47–53C(median51),a2 51–56C(53),b4 47–54C(52),b5 51–54C(52). Comparable overlapping GPU temperatures, not fully controlled CPU thermals.1Hz power/clock/P-state telemetry retained in `*-gpu.csv`. Sequential ordering, two repeats, observer overhead and unmeasured CPU thermals limit inference. No whole-game1080p60FPS claim.

## 3. Exact changes and preservation

Production change only: `Assets/_Project/Scripts/UI/Stage01HUD.CombatAudio.cs`: player damage moves channel0→6, bounded combat pool6→7 (11 total HUD sources), preserving defense cue. Existing cleanup loops cover new voice.

Diagnostics/tests:
- `Assets/_Project/Scripts/World/DevelopmentBuildProbe.cs`: subsystem/wait counters.
- `Assets/_Project/Scripts/World/DevelopmentBuildProbe.Foundation.cs`: identical10s warm-up/time-based attack pulses.
- `Assets/_Project/Scripts/Player/AnimationB2Probe.cs`: both-foot final-frame coordinates, explicit measurement/reset boundaries, counter/attack-movement captures, authoritative Guard-audio reproduction/fixed assertions.
- `Assets/_Project/Editor/FiveRegionChecks.Polish.cs`: bounded HUD expectation11.
- `Assets/_Project/Editor/FiveRegionChecks.CombatAudio.cs`: explicit11total/7combat pool expectation.

Tools: `Docs/Evidence/stage15.py`, `stage15_animation.py`, `stage15_hitches.py`, `stage15_compare.py`. Reports: this document, `Docs/GAME_DESIGN_DOCUMENT.md`, generated `Game-Design-Document-The-Hollow-Below.pdf`; existing flowchart regenerated. Evidence files retained under existing Docs/Evidence; source snapshot `stage15-preimages.zip` extended only for edited test preimages. Python pycaw/comtypes installed for user-requested per-process Windows audio-session mute; no Unity package change.

`stage15-preservation.json`: six source files modified, zero source additions/deletions; every other Assets/Packages/ProjectSettings file unchanged against1300-file Stage1 start map. All six rollback preimages verified. Development,Phase19QA,Phase20QA,Phase20B2QA builds match their accepted manifests. Original template intact. No gameplay timings, clips, rig, Avatar, GUIDs, root authority, progression or endings changed. Final source fingerprint `fda00527419b56866f1cc8227b874f568712751e687766ed892ab45cf46c8337`.

## 4. Animation quality before/after

No production animation adjustment accepted. Sword combo max right-upper-arm step40.572before/40.567after degrees: effectively unchanged, not a claimed improvement. B/C fast rotation persists. Counter→idle max25.307degrees; attack→movement25.318degrees within explicit windows. Instant A preserved. Static gameplay/detail captures show supported materials, attached grip, trail and small gold Deflect spark; these cannot establish continuous clipping-free motion. B/C capture labels are snapshots of combo sampling, not a guarantee of exact hit-frame imagery.

First foot trace (`stage15-pose-before`) included resets under previous case labels; exclude its movement/transition drift comparisons. Fixture corrected case boundaries; valid current trace in `stage15-pose-after/final-poses.tsv` and `animation-analysis.json`. Near-floor proxy = foot-bone height within25mm of case minimum, contiguous>=4frames; not actual contact detection/IK. Full-input maximum left-foot drift windows in meters: forward.632,back.045,right.226,left.147,forward-right.197,back-right.025,back-left.207,forward-left.523. Significant skating remains; zero windows is no measurement, not a pass. Attack→movement window includes transition and is not pure planted locomotion.

Grip/body intersection and defensive readability remain PARTIAL: inspected static gameplay and close-up images, no continuous visual or human acceptance. Existing guard and deflect poses remain similar at gameplay distance. No unapproved assets imported or speculative foot-lock applied. Before/after image sets retained in `stage15-pose-before/after` and Stage1 reference set.

## 5. Guard/Deflect and regression results

Windows fixture before/after:69 checks each. Fresh lifecycle,attack-parry,polish,audio suites PASS (`Phase20/stage15-final-*`). Fresh combat-audio,combat,enemy-parry,integrated PASS (`Phase20/stage15-recheck-*`). Initial combat-audio FAIL on old<=10source bound retained; updated assertion explicitly checks11total/7combat, rerun PASS. No gameplay predicate weakened.

Coverage: F/virtual LB tap/hold/release/repress, success recovery and failed cooldown, modal/pause latch, authoritative counter only, duplicate hit/reward protection, actual enemy parry, Echo, dodge displacement/immunity/wall behavior, death/respawn/checkpoint/scene cleanup and audio lifecycle. Eight relevant categories have fresh passing applicable runs, not a new full13-suite batch. Final Editor-only bound assertion changed after Windows build; runtime sources match tested Windows build. Physical DS4 NOT TESTED.

## 6. Audio and fixture acceptance

`stage15-audio-before/guard-audio.json`: authoritative Guard event selects sword-clash-03, reduced damage immediately replaces it with impactPunch_heavy_000, one damage event. After routing fix: clash remains on0 atgain.07,pitch.85, damage independently plays on6; duplicate token remains rejected. Perfect Deflect remains gain.16,pitch1. Runtime tests12checks PASS after versus11expected reproduction checks before.

`stage15-audio-after/impact-audio.tsv`: basic/Wide/repeated Wide/Echo identities1/2/3/4, four damage events and four cues despite duplicate colliders. URP fixture supported; trail/spark captures retained. Audio overlap now possible by design within bounded pool; perceived volume balance/distinction require listening, not source-value inference. User requested mute: Windows game-session mute used; internal Unity audio remains active. **Human visual/audio acceptance NOT TESTED.**

## 7. Remaining blockers

-132/110ms hitch cause unresolved; additional timeline/scheduler instrumentation required.
-Historical p95 regression not reproduced in locked pair, but pure variance causality unproven; CPU thermals uncontrolled.
-One valid post-fix performance run; other two correctly excluded for mixed focus.
-Foot skating,B/C rapid rotation,continuous grip/clipping,defensive/counter readability remain PARTIAL.
-Human visual/audio and physical DS4 NOT TESTED; requested independently.

## 8. Stage1.5 acceptance recommendation

**PARTIAL — retain verified narrow Guard audio fix and diagnostic evidence; withhold full acceptance.** Automated recovery is passing, controlled RTX results no longer show the historical magnitude of p95 regression, but unexplained hitch and visual/manual gates prevent acceptance. No speculative performance fix or blanket rollback claimed.

## 9. Stage2 risks / stop

Unresolved frame-tail attribution,skating and small defensive visual distinction could undermine later timing/readability evaluations. Additional mechanics would make isolation harder. **STOP: Stage2,Posture,Echo Finisher,enemy AI expansion and cavern redesign not started. Await explicit approval.**
