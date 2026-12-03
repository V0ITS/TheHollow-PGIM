# Stage 1 — Combat Animation Foundation, Defensive Input & Performance Baseline

**Review: 18 November 2026. Status: PARTIAL — not recommended for full acceptance. Stage 2 not started.**

## 1. Executive Summary

Implemented a deterministic Guard/Deflect input foundation, authoritative Counter-slash marker, unique attack IDs for impact audio, distance-driven Sword cadence, revised B/C source sampling, cached defensive finger transforms, bounded defensive feedback, and a valid URP fixture. Existing manual PlayableGraph, instant Sword A damage, CharacterController movement, hit authority, progression and endings remain in place.

Final focused fixture passed **68 checks in Editor and Windows**. All 13 existing suite categories have passing results across the initial batch and targeted reruns; these are not 13 runs on the final identical fingerprint. Visual quality is PARTIAL, and encounter tail latency worsened in both after runs. Human visual/audio acceptance and physical DS4 remain NOT TESTED. Do not promote this source as fully accepted on automated results alone.

## 2. Verified Starting Baseline

- Before production edits: 1,298 source/configuration files matched final B2 fingerprint below.
- Authoritative starting SHA256: `2c053deac2cc5b626eda15b0b01898543377e6638fa2fa30ca7963c4bdaf773b`.
- Development, Phase19QA, Phase20QA and Phase20B2QA build manifests matched before edits and again at closing.
- Initial 1080p launches timed out at85/100s. User approved bounded harness diagnosis. Foreground-controlled Phase19 idle was diagnostic only. Controlled B2-source baseline then completed before gameplay/animation edits.
- Manual graph, MaleRanger Humanoid Avatar, `hand_r`, original animation assets and GUIDs retained. No Animator Controller replacement or external animation import.
- Rollback: `Docs/Evidence/stage1-preimages.zip`, scoped file preimages only. No Git initialized. Restore listed files selectively after checking for later edits; remove the two newly added harness files only when rolling back this work. Accepted outputs never overwritten.
- Historical B2 6PASS/4PARTIAL and Phase19 8PASS/2BLOCKED are not fresh results. Journey02 attribution remains unresolved.

## 3. Files Modified

Paths below are relative to `Assets/_Project/`:

| File | Change |
|---|---|
| `Scripts/Combat/ParrySystem.cs` | Held Guard, success recovery contract, release latch, lifecycle/API gating, counter opportunity |
| `Scripts/Combat/IncomingHitResolver.cs` | Guarded result and half calculated damage through existing authority |
| `Scripts/Player/PlayerInputHandler.cs` | Held/released action queries |
| `Scripts/Player/PlayerCombat.cs` | Unique IDs for special/Echo, counter marker, defensive cancellation |
| `Scripts/Player/HumanoidAnimation.cs` | Distance cadence, windup-length blend, B/C anticipation sampling |
| `Scripts/Player/ParryPresentation.cs` | Sustained held weight and cached finger arrays |
| `Scripts/Player/WeaponVisualPolish.cs` | Bounded Guard/Deflect sparks in existing eight-slot pool |
| `Scripts/UI/Stage01HUD.CombatAudio.cs` | Lower-intensity Guard cue |
| `Scripts/UI/MainMenuPresentation.cs` | Controls wording |
| `Scripts/Player/AnimationB2Probe.cs` | 24 movement cases,68 checks, actual defensive captures, front detail view, late-frame trace, audio reproduction |
| `Scripts/World/DevelopmentBuildProbe.cs` | Opt-in foundation workload integration |
| `Scripts/World/DevelopmentBuildProbe.Foundation.cs` + `.meta` | New repeatable Windows workload |
| `Editor/AnimationB2.cs` | Controlled reusable QA build |
| `Editor/EnemyParryChecks.cs` | Tests successful recovery readiness AND failed-attempt cooldown |
| `Editor/AnimationChecks.cs` | Separates pause cancellation from ordinary recovery |
| `Editor/ParryAnimationChecks.cs` | Separates interrupted defense from expected failure event |

Documentation/evidence: this report, `Docs/GAME_DESIGN_DOCUMENT.md`, existing GDD PDF/flowchart outputs, `Docs/Evidence/stage1-*`, and `Docs/Evidence/Phase20/stage1-*`. Known Unity build-generated DefaultVolumeProfile/URP settings were restored against verified original/generated content; they are not intentional changes.

Closing source fingerprint: `2491e06536c97bd4386ab624370e7b6378fed19c404000407db5cfe7d2dbfd21`. Preservation evidence: `Docs/Evidence/stage1-preservation.json`.

## 4. Sword Animation Improvements

Sword A remains synchronous at source time.23s with immediate damage. B/C gameplay windup, active/recovery, cooldowns and hitboxes are unchanged. Presentation now blends across the existing windup and samples the final anticipation portion (B starts.12s; C starts.45s). No extra damage events or sweep.

The experimental C tail1.15s worsened recovery and was reverted to1.65s. Initial pre-LateUpdate traces mixed synchronous impact and prior-frame poses; their ~85degree peaks must not be treated as final rendered-frame motion. Added final-LateUpdate quaternion tracing. Same-instrumentation comparison check03→check04 reduced the largest adjacent upper-arm delta in the rusty Sword chain **60.19→40.57degrees**. This comparison isolates the latest sampling change, not the full original B2→final improvement. No claim of snap-free animation: rapid B/C rotation remains visible-risk requiring human motion review.

Evidence: `stage1-foundation-check03/final-poses.tsv`, `stage1-foundation-check04/final-poses.tsv`, final Windows Sword captures; all under `Docs/Evidence/Phase20/`. Attack→parry regression passes; ordinary attack lock still prevents illegal dodge cancellation. Final grip/body-clipping acceptance remains PARTIAL.

## 5. Locomotion Improvements

Sword cadence follows actual planar speed/2.7, preserving full-speed1.6667Hz. Heavy styles retain their established cadence. No animation root displacement, new locomotion clip or foot IK added. Eight directions at input.3/.6/1 were sampled and captured (24 cases). Low-speed cardinal foot-speed proxies decreased, but they do not measure planted-foot drift, and there is no matching original24-case baseline. Backward/diagonal sliding remains a limitation. Status **PARTIAL**, not solved.

Evidence: `Docs/Evidence/stage1-locomotion-review.json`, focused `poses.tsv` and direction captures.

## 6. Guard and Deflect Implementation

| Contract | Implemented behavior |
|---|---|
| F / LB press | Attempts.20s Deflect window |
| Hold | Frontal120degree Guard, maintained after window/recovery |
| Release | Stops Guard; a current recovery lock must finish |
| Successful interception | .25s recovery; then release/repress may open next Deflect |
| Failed attempt | 1s cooldown from attempt start; no unrestricted re-trigger |
| Guard | Parryable frontal hits only; ceil(50% calculated damage),minimum1; no Echo/stagger reward |
| Buffer | Existing.10s near attack recovery retained |
| Interruptions | Pause/modal/reset/disable/death invalidate defense; held reactivation requires release |

Shared `CombatState.Parrying` represents defensive authority; IsActive/IsGuarding/IsRecovering distinguish phases. Direct TryParry honors input-component/action availability and release latch. Equipment change is rejected while guarding by existing RPG action lock; legal equipment after reset cannot preserve stale Guard. LOS and per-hit-token consumption remain in IncomingHitResolver. Existing successful parry reward/stagger semantics remain.

PASS evidence: focused checks42–55; EnemyParryChecks real Skeleton, rear/unparryable, LOS, keyboard F, virtual LB, death/respawn; AttackParryChecks buffering/priority. Destroy and all modal combinations are not separately exhaustive.

## 7. Counter-slash Integration

Authoritative successful interception opens a marker opportunity ending.65s after recovery. Next legal opening basic combo consumes it. Specials, Echo, dodge, reset, interruption and new defense discard it. Attack cooldowns, target deduplication and LOS remain authoritative. No automatic attack, bonus damage, bespoke clip or separate attack system. Existing synchronous Sword opener avoids an extra animation windup; immediate response still depends on legal recovery/cooldown. Presentation foundation **PASS technically / PARTIAL visually**.

## 8. Dodge and Hit Reaction Results

Focused and CombatChecks preserve3m/.25s,iframe.20s,cooldown1.2s, CharacterController displacement and wall blocking. No root-motion displacement added. Existing.18s hit reaction remains without new input lock. Windows captures: `dodge[-detail].png`, `hit-reaction[-detail].png`, `return-locomotion[-detail].png`. Death/respawn and scene graph cleanup pass. Transition beauty remains manual acceptance.

## 9. Combat VFX and Audio Changes

Guard and Deflect reuse the eight existing spark slots, durations.07/.14s, subdued contact versus gold-white reaction. No lights, shaders or unbounded objects added. Counter uses the existing attack trail; dodge feedback retained. ParryPresentation now caches finger arrays rather than calling GetComponentsInChildren during each Apply.

Audio reproduction was completed after the initial premature ID edit by temporarily restoring ExecuteAttack's original non-incrementing behavior, then restoring the fix. This was a controlled old-identity reproduction, not an untouched full baseline build. `stage1-audio-before/impact-audio.tsv`: basic→Wide→repeat Wide→Echo produced four damage events but only1cue, all ID1. `stage1-audio-after/impact-audio.tsv`: IDs1/2/3/4, four damage events and4cues. Duplicate colliders did not duplicate damage/cues. Fix stays in authoritative attack sequence generation; no audio timers. Human sound quality **NOT TESTED**.

## 10. Fixture Validation

Runtime-only floor reuses supported loaded URP/Lit material. Latest Windows captures show no magenta. Build/runtime report zero unsupported shaders and missing scripts. Gameplay camera captures retained; added front three-quarter close-ups for grip review. Capture set includes idle,24movement cases,SwordA/B/C,Guard entry/hold/exit,successful Deflect,Counter-slash,dodge,hit and return-to-locomotion. New phases have no equivalent old baseline capture; comparison coverage is PARTIAL.

Windows first fixture attempt timed out without runInBackground; retained failed log. Opt-in fixture now sets runInBackground, and retry completed68checks. Detail camera affects fixture only. Final captures: `Docs/Evidence/Phase20/stage1-windows-foundation02/`. A static image is not continuous-motion acceptance. An earlier OS screenshot containing unrelated desktop content is invalid evidence and excluded.

## 11. Automated Regression Results

| Suite/category | Result and evidence prefix |
|---|---|
| Presentation, narrative, five-region, lifecycle, journey, dark UI, polish, audio, combat audio | PASS, `stage1-regression-*` (initial implementation fingerprint) |
| Attack→parry | PASS, `stage1-recheck-attack-parry` |
| Combat | PASS, `stage1-recheck-combat` |
| Enemy/parry | Initial FAIL old successful cooldown expectation; PASS `stage1-recheck-enemy-parry` |
| Integrated animation/RPG/stages/parry presentation | Initial FAIL pause semantics; intermediate FAIL interrupted failure-event expectation; PASS `stage1-recheck-integrated02` |
| Focused Editor | PASS68checks `stage1-foundation-check04` |
| Focused Windows | PASS68checks `stage1-windows-foundation02` |
| Audio old-ID reproduction/fixed-ID comparison | PASS both expected predicates, `stage1-audio-before/after` |

Failures retained, not relabeled PASS. Initial focused failure was invalid synthetic button delta; another new test incorrectly expected equipment during defense and was corrected to assert rejection. New timing tests preserve successful action lock and assert failed-attempt cooldown separately. Latest fixture-only camera/background change is compiled and covered by Windows68checks, not another full13-suite batch.

**PARTIAL:** continuous visual quality, planted-foot drift, counter-specific appearance, representative multiple-enemy workload, performance attribution. **BLOCKED:** full Stage1 acceptance pending encounter-tail resolution and manual review. **NOT TESTED:** physical DS4, human visual/audio signoff, hardware latency, thermal/TGP, exhaustive controller disconnect handling. No remaining known failing automated predicate in the latest applicable reruns.

## 12. Windows Performance Comparison

Same real-time opt-in workload, six30s segments and setup intervals. 1920×1080,Ultra,D3D11,VSync1,cap-1,i7-13620H,RTX4050Laptop,16GB,Acer power scheme. Virtual gamepad; enemy proximity segments use declared HP/invulnerability fixture. Last segment does not establish multiple simultaneous attackers. No reduced graphics or resolution. Baseline on16November; after on18November; OS focus/thermal scheduling not controlled identically. Observer overhead retained.

| Aggregate | Before | After | After repeat |
|---|---:|---:|---:|
| Average FPS |137.49|138.08|137.04|
| Median ms |7.029|6.970|6.970|
| p95 ms |9.655|8.361|9.299|
| p99 ms |13.404|15.124|15.408|
| Maximum ms (setup) |58.872|81.315|81.641|

| Segment | Before p95 / max ms | After p95 / max ms | Repeat p95 / max ms |
|---|---:|---:|---:|
| Idle |8.566 /19.644|7.538 /14.112|7.494 /8.718|
| Combo |10.547 /20.186|7.847 /27.749|7.728 /22.110|
| Parry |8.628 /18.120|7.517 /22.232|7.529 /19.142|
| Dodge/attack |9.197 /19.812|8.484 /27.494|10.306 /23.160|
| Skeleton proximity |10.605 /21.435|13.955 /41.880|14.648 /27.821|
| Enemy proximity |9.975 /18.542|14.242 /35.028|14.395 /27.859|

Median managed allocations remain ~6.49–6.63KB/frame including existing observer; no systematic median increase. Setup ~26.8MB spike retained. Main-thread medians ~6.94–6.97ms. GPU medians (counter nanoseconds converted) baseline idle/Skeleton/enemy.570/.885/.894ms; first after.675/1.171/1.248ms. Clip evaluation medians decreased (~20–23µs baseline to17–20µs first after), which does not explain or excuse encounter tail regressions. Used-memory medians ~332–337MB; no material growth. Draw/batch zero and process working-set/private zero are unavailable, not zero cost. GPU data is profiler-counter evidence, not external GPU capture.

**Conclusion: comparison available, performance acceptance PARTIAL/BLOCKED.** Encounter p95 worsens reproducibly; p99 in repeat exceeds16.67ms in both encounter segments. Stable60FPS across the game is not established, and90FPS is not accepted. Cause remains unisolated; the available counters do not justify attributing it to animation or claiming an optimization. No blanket revert of functional defense was performed on an unproven attribution. Further controlled same-focus A/B attribution is a Stage1 follow-up gate before acceptance.

Evidence: `stage1-before-*`, `stage1-after-*`, `stage1-after-repeat-*`, launch records and build logs in `Docs/Evidence/`. Final build succeeded0errors/13warnings,210258989bytes. Final fixture-only rebuild preserves the performance driver and production gameplay from measured after build.

## 13. Known Remaining Issues

1. Encounter p95/p99 regression unresolved; setup spikes ~81ms.
2. B/C rapid rotation remains; no human snap/clipping signoff.
3. Directional foot skating is evaluated but not eliminated; no true planted-foot metric.
4. Counter-slash is an authoritative marker using existing attack presentation, not bespoke choreography.
5. Heavy-weapon fixtures are covered by integrated presentation tests; the main world focused fixture loads Sword-family items only.
6. Keyboard baseline/parry and virtual gamepad checks pass; physical DS4 and long-session hardware play remain untested.
7. Baseline/after focus and day differ; several active attacking enemies and thermal/TGP are unverified.
8. Historical Journey02 remains unresolved and cannot be cleared by these tests.

## 14. Stage 1 Acceptance Checklist

| Criterion | Status |
|---|---|
| Existing combat functionality | PASS automated applicable suites |
| Sword continuity visibly improved | PARTIAL measured improvement; human review required |
| Multidirectional locomotion evaluated/improved | PARTIAL24cases; skating not solved |
| Deterministic Guard input/state | PASS focused automated |
| Readable responsive Deflect | PARTIAL technical captures; human review required |
| Authoritative Counter-slash foundation | PASS hook / PARTIAL appearance |
| Dodge and hit compatible | PASS technical / manual pending |
| Correct impact audio events | PASS runtime cue counts / listening pending |
| Valid fixture | PASS shader/material and captures |
| Relevant automated regressions | PASS latest applicable reruns; earlier failures retained |
| Performance comparison | PASS availability / BLOCKED acceptance |
| Human visual/audio/DS4 | NOT TESTED — requested |

**Overall: PARTIAL. Full acceptance withheld.** Review actual Windows gameplay/captures for B/C, skating, grip, defensive readability, dodge/hit transitions; listen to impact/Guard/Deflect cues and test physical DS4. This request is not a claim those checks were performed.

## 15. Stage 2 Dependencies and Recommendations

Resolve Stage1 performance and visual gates first. A later explicitly approved phase may design chained-deflect balance and dedicated counter choreography using these hooks. Posture, Echo Finisher, enemy defensive AI, perilous attacks, boss redesign and cavern/five-region visual rollout remain unimplemented. No progression or ending redesign. **STOP at this report; await user review and explicit approval.**
