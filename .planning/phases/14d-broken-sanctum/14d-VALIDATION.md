---
phase: 14d
slug: broken-sanctum
status: awaiting_human_verify
nyquist_compliant: false
wave_0_complete: true
created: 2026-10-30
---

# Phase14D — Validation Strategy

**Execution review 2026-11-07:** prerequisite harness implemented; full14D/lifecycle and eight regressions on acceptance-02 all actual exit0. Corrected aggregation exit0 verifies38scenarios,9,155trace rows and required timings/assertions. See07-SUMMARY and acceptance.json; final docs/preservation gate is tracked by08. Original freeze and35evidence hashes retained despite documented verifier-only correction. Manual checks below remain pending; Nyquist compliance has not been separately certified. The following command tables/checklists preserve the original planning contract and expected first-attempt labels, not current pending execution claims.

Planning contract only. No new harness, runtime scenario or regression has run in this revision. Existing initial read-only audit is not gameplay acceptance. Canonical requirements are `14D-S01`–`14D-S38` from `14d-SOURCE-AUDIT.md`; research R01–R38 are crosswalk references, not competing IDs. All new execution results remain PENDING. No Git, subagents, installs, cleanup, process kills or concurrent Unity launches.

## Test infrastructure and latency

| Property | Contract |
|---|---|
| Framework | Installed Unity6000.6.4f1 custom Editor/PlayLoop harness, PowerShell process wrapper, Python verifier; not NUnit CLI tests |
| Configuration | No planning/test config; no package installation. Exact evidence allowlist/acceptance schema created in01-T1 |
| Lightweight feedback after01-T1 | `python Docs/Evidence/Phase14D/verify.py contract --scope infrastructure` |
| Focused runtime after02-T1 | `& Docs/Evidence/Phase14D/run.ps1 -Method FourRegionLifecycleChecks.Run -Label lifecycle-check-01 -NoCapture` |
| Production lifecycle after06-T2 | `& Docs/Evidence/Phase14D/run.ps1 -Method FourRegionChecks.RunLifecycle -Label production-lifecycle-check-01 -NoCapture` |
| Full runtime after06-T3 | `& Docs/Evidence/Phase14D/run.ps1 -Method FourRegionChecks.Run -Label full-check-01 -NoCapture` |
| Final acceptance | Frozen full14D plus all eight regressions in07, preservation and PDF/docs in08 |
| Timing evidence | Initial cold Unity process took111s. No sub-minute cold-Unity promise is credible |
| Scheduling allowance, not measured result | Python scoped contracts target <60s; full hashing may take longer. Allow roughly3–10min per focused cold Unity invocation and10–30min for a full route/integrated invocation, then record actual wall times. Nine final processes require a substantial sequential session; timings are estimates, not pass thresholds |

Use actual start/end/duration and bounded in-harness watchdogs derived from scenario work. Host tool timeout must allow cold import/compile and the suite's bounded simulation; a reporting timeout never counts as PASS and does not authorize killing Unity. If a process hangs, retain failure/pending evidence and stop further launches. Prelaunch checks distinguish actual Editor from Hub `unity.exe serve`. PlayMode methods exit themselves: omit `-Quit`. EditMode contracts/generation use `-Quit`. Runner records actual exit and checks full log after shutdown. Invoke commands from project root; every retry gets a fresh label, not overwritten output.

## Prerequisite harness / Wave0 checklist

These are dependencies implemented inside waves1–6 below, NOT an added wave or permission to run nonexistent methods. At revision time only baseline/initial-audit evidence exists in Phase14D evidence folder.

- [ ] **01-T1 before any Unity run:** create `Docs/Evidence/Phase14D/run.ps1`, `verify.py`, `acceptance.json`, `allowlist.json`; Python in-memory negative self-tests, process/label/overwrite protections and task-local contract scopes. No missing C# method may be counted as an expected behavioral failure here.
- [ ] **01-T2/T3 before existing regression helpers are invoked:** six routing-only changes verified separately then together; historical paths remain immutable.
- [ ] **02-T1 before lifecycle RED:** create/compile `Assets/_Project/Editor/FourRegionLifecycleChecks.cs`; reflection detects absent binding behavior while compilation remains clean. Infrastructure01 is prerequisite.
- [ ] **04-T1 before contracts:** create/compile `Assets/_Project/Editor/FourRegionChecks.cs` with `RunContracts` and bounded dispatcher. Unimplemented modes reject execution without success markers.03 provides typed production adapters.
- [ ] **04-T2 before generation:** implement guarded `FourRegionSetup` entries. **05-T1 before route RED:** implement `FourRegionChecks.World.cs` and RunWorld. **05-T2/T3 before route GREEN:** create/import derivative scenes/nav and bootstrap.
- [ ] **06-T1/T2 before production fixtures:** implement Boss/Timeline partials and RunBoss/RunTimeline/RunLifecycle. **06-T3 before full run:** wire route-before-fixtures dispatch.
- [ ] **07-T1 before frozen acceptance:** finish aggregation/freeze modes and `regress.ps1`; **08-T2 before docs/final checks:** finish PDF/document verifier mode. Earlier tasks cannot call these modes as though they already exist.

No framework install is needed. A pending entry point is a prerequisite, not test evidence. `wave_0_complete` remains false until the relevant scaffold checklist is actually implemented/verified; `nyquist_compliant` is not asserted by this planning revision.

## RED/GREEN and evidence rules

1. **Expected RED:** preserve a real nonzero process result plus the intended assertion failure, clean compilation and no unrelated error.02-T1 must fail on missing lifecycle behavior;05-T1 must reach the route harness and fail on absent derived scenes. The runner still reports nonzero honestly; executor records expected RED separately, never changes it to exit0/PASS.
2. **TDD within a task:**03-T1/T2 and04-T1/T2 use their listed method twice: first with a fresh `-red-01` label after adding behavioral assertions, then a distinct `-green-01` label after implementing the owned behavior. Reflection/fixtures keep missing API assertions compilable.06 adds assertions against already implemented production behavior; record actual outcome, do not manufacture a failure if it already passes. If it fails, fix through the owning implementation plan and rerun.
3. **Required GREEN:** every task not designated RED requires actual successful commands, no unexpected errors, required assertions/markers and preservation. An absent executable, compile error, timeout, missing result, unknown source fingerprint or unrelated exception is BLOCKED/FAILED, not expected RED or GREEN. Run chained commands sequentially and check EACH exit before continuing; a later successful Python command must not hide an earlier failed Unity exit.
4. **No premature global PASS:** focused lifecycle, static contracts and generator validation provide partial evidence only. Full canonical S01–32 acceptance requires production assertions in the full run; S33–38 require fresh regressions. D1/R01–03 and D10/R37–38 remain independent mandatory obligations.
5. Each scenario record includes canonical ID, gate, actual assertion/subcase, fixture type, run label, method, actual exit, complete log/TSV path and hash, source fingerprint and status. Route evidence is every-frame T trace before any fixture placement; S/B state/combat evidence never substitutes for traversal. Map all research crosswalk assertions, not just scenario titles or marker strings.
6. Freeze source/assets before07 acceptance. Final full14D and eight regressions must share that fingerprint. Changed source requires a new freeze and all nine reruns. Keep failed runs immutable; record selected labels consistently in07/08. Final documentation may change only explicitly allowed doc outputs, not accepted gameplay source.

## Per-task verification map

All rows are **PENDING**. `NEW` means harness/entry point is not yet implemented; the prerequisite column says when it becomes runnable. `V` in commands below is only explanatory shorthand for `python Docs/Evidence/Phase14D/verify.py`, and `U` for `& Docs/Evidence/Phase14D/run.ps1`; expand before execution. Other commands are literal. Labels are first-attempt examples; apply the unique-label rule above. Threat IDs use the common `T-14D-` prefix.

| Task | Wave | Scenario/gate evidence | Prerequisite / test type | Automated command | Expected result / threat control |
|---|---:|---|---|---|---|
| 01-T1 | 1 | D1 R01–03; D10 R37;38-ID schema | NEW own runner/verifier/schema; Python self-tests | `V contract --scope infrastructure`; `V preflight` | GREEN infrastructure only;01–03 safe paths, actual process provenance, missing evidence rejected |
| 01-T2 | 1 | S36–38 routing preparation, not runtime pass | 01-T1; three focused/UI routing sites | `V contract --scope routing-focused`; `V preserve` | GREEN owned sites/unchanged test logic;01–02 historical evidence protected |
| 01-T3 | 1 | S33–35/38 routing preparation | 01-T1/T2; three world/combo sites | `V contract --scope routing-world`; `V contract --scope all`; `V preserve` | GREEN all six bounded diffs;01–02 no old destination writes |
| 02-T1 | 2 | S01/12/20/22/26/32 partial lifecycle | 01 complete, NEW lifecycle harness; isolated S | `U -Method FourRegionLifecycleChecks.Run -Label lifecycle-red-01 -NoCapture` | Expected RED missing binding, clean compile;04–05 mutation/restore assertions |
| 02-T2 | 2 | Same lifecycle subset, not full-world pass | 02-T1 plus lifecycle implementation | `U -Method FourRegionLifecycleChecks.Run -Label lifecycle-green-01 -NoCapture`; `V preserve` | GREEN exit0 + HOLLOW_14D_LIFECYCLE_OK;04–05 sentinels/transaction guards |
| 03-T1 | 3 | S01/12/14/21 boss permission subset | 02 GREEN; extend lifecycle S/B | `U -Method FourRegionLifecycleChecks.Run -Label boss-binding-green-01 -NoCapture` (precede with `boss-binding-red-01`) | RED then GREEN;06 noncurrent windup/hit quiescence, no balance changes |
| 03-T2 | 3 | S01/12/19/25 stable registry subset | 03-T1; extend lifecycle S | `U -Method FourRegionLifecycleChecks.Run -Label sanctum-adapter-green-01 -NoCapture` (precede with `sanctum-adapter-red-01`); `V preserve` | RED then GREEN;07 inactive binding, single boss/reward registry |
| 04-T1 | 4 | S01/04/05/06/10/13 contract subset | 03 complete, NEW RunContracts; EditMode | `U -Method FourRegionChecks.RunContracts -Label coordinator-contract-green-01 -Quit -NoCapture` (precede with `coordinator-contract-red-01`) | RED then GREEN;09 permission/seal/link lifecycle, not spatial pass |
| 04-T2 | 4 | S09/10 plus D1 generation guards | 04-T1, NEW generator; EditMode | `U -Method FourRegionChecks.RunContracts -Label generator-contract-green-01 -Quit -NoCapture` (precede with `generator-contract-red-01`); `V preserve` | RED then GREEN;08 output collision/original-file guards |
| 05-T1 | 5 | S01–11/13 route assertions defined | 04 complete, NEW RunWorld; T harness | `U -Method FourRegionChecks.RunWorld -Label world-red-01 -NoCapture` | Expected RED missing derived scenes after clean compile;10 fixture separation |
| 05-T2 | 5 | S09/10/13 generated refs/geometry subset | 04 generator +05-T1; EditMode generation | `U -Method FourRegionSetup.GenerateRegions -Label regions-generate-01 -Quit -NoCapture`; `V preserve` | GREEN derivation only;08/11 unique assets/original hashes, not connector acceptance |
| 05-T3 | 5 | S01–11/13 actual production route; D1/D3/D4 | 05-T2; EditMode then T/spatial | `U -Method FourRegionSetup.GenerateBootstrap -Label bootstrap-generate-01 -Quit -NoCapture`; `U -Method FourRegionSetup.Validate -Label geometry-validate-01 -Quit -NoCapture`; `U -Method FourRegionChecks.RunWorld -Label world-green-01 -NoCapture`; `V preserve` | GREEN exit0 + HOLLOW_14D_WORLD_OK;10–11 live nav/collision/full forward+reverse trace, byte-identical completed rerun |
| 06-T1 | 6 | S14–18/21–25/27–31, D5–D7/D9 | 05 GREEN, NEW RunBoss; isolated B/S | `U -Method FourRegionChecks.RunBoss -Label boss-final-01 -NoCapture` | GREEN + HOLLOW_14D_BOSS_OK;12–13 actual inputs/damage/reward/UI; failed assertions go to owning plan |
| 06-T2 | 6 | S12/13/19–20/26/32, lifecycle S21/31 | 06-T1, NEW timeline/lifecycle modes; isolated S | `U -Method FourRegionChecks.RunTimeline -Label timeline-final-01 -NoCapture`; `U -Method FourRegionChecks.RunLifecycle -Label lifecycle-world-final-01 -NoCapture` | GREEN + timeline/lifecycle markers;12 atomic pre/post different-checkpoint commit, two real reloads, no autosave |
| 06-T3 | 6 | All S01–32 production assertions | 06-T1/T2, NEW unified Run; T then B/S | `U -Method FourRegionChecks.Run -Label four-region-full-01 -NoCapture`; `V preserve` | GREEN + HOLLOW_14D_RUNTIME_GATES_OK;13 uninterrupted route precedes fixtures; global gate pending |
| 07-T1 | 7 | S33–38 contract; D1/D10 provenance | 06 GREEN, NEW freeze/aggregation/regress; Python | `V contract`; `V freeze --label acceptance-01` | GREEN negative-case tests and immutable freeze;14–15 stale/missing results rejected |
| 07-T2 | 7 | S01–38 plus D1/D10, S27/31 regression | 07-T1 freeze; nine actual sequential processes | `U -Method FourRegionChecks.Run -Label acceptance-01-four-region -NoCapture`; `& Docs/Evidence/Phase14D/regress.ps1 -Label acceptance-01`; `V regression --label acceptance-01`; `V preserve` | GREEN all nine actual exits/markers/fingerprints;14–15 no historical substitution; docs subgate pending |
| 08-T1 | 8 | D10 R38 truthful report/manual checklist | 07 evidence; documentation review | `V regression --label acceptance-01`; `V preserve` | GREEN automated provenance, manual still PENDING;16 evidence-linked claims |
| 08-T2 | 8 | D1 template preservation; D10 R37–38 PDF/handoff | 08-T1, NEW docs/final verifier; existing build script | `python Docs/build_gdd.py`; `V docs`; `V final --label acceptance-01` | GREEN pages/text/images + final preservation;16–17 fixed outputs/template hash; awaiting_human_verify |

Generation/RunContracts output must expose named assertion results and real exits, not invented already-passed markers.07 verifier enumerates the actual emitted contracts. Canonical scenario evidence is gathered through the crosswalk even where an earlier plan's frontmatter lists broader preparation requirements.

## Regression evidence contract (07-T2)

Each method below runs through `run.ps1` with its own unique `acceptance-01-<suite>` label and `-NoCapture`; integrated also uses `-Parry`. None uses `-Quit`. Require real exit0, full log hash, matching freeze and the marker PLUS its relevant assertion evidence.

| Canonical ID | Method | Required marker/subchecks |
|---|---|---|
| S33 | WorldFoundationChecks.Run | HOLLOW_ONE_WORLD_14A_POSITIVE_GATES_OK |
| S34 | FirstConnectionChecks.Run | HOLLOW_14B_RUNTIME_GATES_OK |
| S35 | ThreeRegionChecks.Run | HOLLOW_14C_RUNTIME_GATES_OK |
| S36 | DarkUIChecks.Run | HOLLOW_UI15A_RUNTIME_OK |
| S37; S27/31 | AttackParryChecks.Run | HOLLOW_15B_FOCUSED_OK, all four15B_STYLE_PASS weapons and all11 buffer cases; lifecycle marker and buffered4/rejected4 timing assertions retained |
| S38 | CombatChecks.Run | HOLLOW_COMBAT_CHECKS_OK |
| S38 | EnemyParryChecks.Run | HOLLOW_ENEMY_PARRY_CHECKS_OK |
| S38 | ParryAnimationChecks.RunIntegrated | HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK; HOLLOW_PARRY_PRESENTATION_ASSERTIONS_OK captures=skipped; inherited Stage01–05/RPG/Memory/CoreAcceptance/ConnectedWorld12C6/combo/style assertions exactly as existing15B verifier |

NoCapture skips only existing image/video work, not pose/gameplay logic. Existing legacy Stage05 regression does not authorize fifth-region integration. Only the specifically reviewed existing CS0618 EnemyVisualChecks:84 warning is allowed; new warnings/errors must be assessed, not blanket-filtered.

## Sampling and repair policy

- After each task: execute its row, inspect each exit/log, then record RED/GREEN/FAILED/PENDING with actual duration. No commit step in this non-Git project.
- After each wave: complete all its applicable rows and preservation before dependent work. Do not run the full production suite before06 creates it; early feedback is the focused prerequisite-appropriate harness.
- After any geometry repair: rerun task05-T2 when affected, Validate and full forward/reverse RunWorld. Candidate arithmetic alone never passes D3/D4.
- After adapter/permission/restore repairs: focused lifecycle, then affected boss/timeline/route suites. Before final acceptance, all nine07 frozen processes and08 docs/preservation are mandatory.
- Lightweight source/contract checks are the sub-minute feedback target; Unity feedback is minutes and full regression feedback longer. There is no fabricated <60s maximum. Record observed timings to tune future watchdogs without relaxing assertions.

## Manual-only verification (not automated acceptance)

| Behavior | Scope | Why manual / instructions |
|---|---|---|
| Corridor readability, camera occlusion, art/motion/audio and control feel | D3/D4/D9; R38 | Open World14D/FourRegions in Editor only after implementation; play full forward/reverse route and encounter; inspect windups/phase/defeat HUD and transitions. Virtual trace cannot certify subjective quality |
| Physical DS4 USB/Bluetooth | D6/D9; R38 | Test interaction and four-weapon recovery parry on physical device. Virtual InputSystem controls prove logic, not hardware |
| Victory/checkpoint UX | D7/D8; R38 | Defeat, collect/equip Guardian+4; compare death before commit against death after entering a DIFFERENT existing checkpoint. Same active checkpoint is not autosave. Automated state tests do not replace usability review |
| Windows performance/build | D10; R38 | PENDING, not executable delivery or60FPS acceptance. Editor-only prototype does not establish build configuration or hardware performance; no build work authorized by this validation file |

## Validation sign-off

- [x] All19 task rows mapped to commands, prerequisites, expected result and evidence boundaries.
- [x] No three consecutive tasks without an automated verification contract; no watch-mode commands.
- [x] Canonical S01–38 plus D1/D10 research obligations covered; frozen regressions explicitly required.
- [ ] Prerequisite harness checklist actually implemented and run.
- [ ] Expected RED failures retained and subsequent GREEN proofs present.
- [ ] Actual cold/focused/full timing recorded; no false short-latency promise.
- [ ] Frozen source full suite and all eight regressions GREEN.
- [ ] PDF pages/text/images and final preservation verified; manual status remains honest.
- [ ] Set `nyquist_compliant: true` only after actual validation review supports it.

**Approval:** Pending execution evidence. Planning revision adds no implemented game design; parent owns GDD synchronization/export under08 and must not report completion from this contract alone.
