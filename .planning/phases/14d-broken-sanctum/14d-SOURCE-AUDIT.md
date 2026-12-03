# Phase14D execution contract and source coverage

Planning date: 2026-10-30. **PLANNED, not runtime acceptance.** Read alongside every plan. Current authorization supersedes historical STOP-before-14D, not STOP-after-14D. No Git, commits, subagents, installs, cleanup, backups or external phase directory. Parent dispatches execution sequentially; one Unity Editor process at a time.

## Source/discovery status

ROADMAP.md, REQUIREMENTS.md, PROJECT.md, planning config, graph, project skills and prior SUMMARYs do not exist. SDK init resolves literal `14d-broken-sanctum`; history digest is empty. Do not create/renumber a roadmap. `14D-SNN` below are **local acceptance IDs**, not claimed roadmap IDs. Goal comes from assignment/CONTEXT: four connected regions through Broken Sanctum, existing Warden/Guardian reward, earlier behavior preserved. Research plus direct reads of Stage04Progress/Checks, LastWarden, Stage03WorldBinding, WorldRegion/Session, ArchiveProductionRegion, ThreeRegionWorld/Setup/Checks and 15B runner/verifier establish Level-0 internal-pattern discovery; no external dependencies.

## Decision aliases

CONTEXT decisions are unnumbered; aliases refer to bullets in original order without rewriting source.

| Alias | Locked decision | Plans |
|---|---|---|
| D-01 | Four regions only; stop14D, no fifth/final boss/endings | 04–08 |
| D-02 | Initial actual audit; first three roots unchanged; geometry-derived fourth | 01,04,05 |
| D-03 | Existing Warden/Guardian+4; parry .20/.25/1 and .1 buffer unchanged | 02,03,06,07 |
| D-04 | Single persistent ownership; legacy14A/B/C15A/B preserved | 02–07 |
| D-05 | New FourRegions, Archive-through and Sanctum typed adapters; originals immutable | 02–05 |
| D-06 | Fresh compact pre-edit hashes, no Library, historical15B immutable | 01,07,08 |
| D-07 | No clone/backup/archive/delete/kill/lock cleanup; process check every launch | all |
| D-08 | Actual movement-input route; separate fixtures; ten gates/38 scenarios | 01,05–08 |
| D-09 | Eight fresh regressions; scoped no-capture without assertion weakening | 01,07 |
| D-10 | Research audit-only; parent final GDD/report responsibility | 08; research-only restriction fulfilled historically, implementation now authorized |

Manual art, motion/control feel, physical DS4 and Windows profiling/build remain pending. No automatic streaming, disk saves, external packages/assets, rebalance, generic framework or broad UI/animation refactor. New derived scenes/nav are authorized outputs, not new imported content.

## Ten gate contract

| Gate | Required evidence | Plans |
|---|---|---|
| D1 audit/preservation | Existing4,973-file baseline/actual audit retained; final no deletions/unapproved edits/GUID collisions; all18 old scenes/settings/assets preserved | 01,05,07,08 |
| D2 ownership/preload | S01–04,12; inactive binding, sentinels, first-entry/reentry, no duplicate owners | 02–05 |
| D3 spatial/navigation | S05–06,09–10,13; exact-once translation, collision/clearance/support/nav/links/endcap | 04,05 |
| D4 actual traversal | S07–08,11; uninterrupted per-frame input-driven forward/reverse trace | 05 |
| D5 boss encounter | S14–17,21; existing patterns/phase/cancel/reset/death | 03,06 |
| D6 shared combat/parry | S27–31; actual controls, four weapons, Echo, LOS/dedup/timing | 06,07 |
| D7 defeat/reward | S17,22–25; exact EXP/revelation/loot/equip/completion | 02,03,06 |
| D8 timeline/reload | S12,19–20,26,32; pre/post-commit rollback, guards, two reloads, atomic observers | 02,03,06 |
| D9 earlier content/UI | S04,13,18,31; progression/AI/HUD and lifecycle input suppression | 05,06,07 |
| D10 regression/handoff | S33–38 plus frozen logs, census/storage, GDD PDF/images, manual pending | 07,08 |

## Canonical38 scenarios

Latest assignment fixes category numbering; research numbering was provisional. `Rnn` refers to research row nn, NOT a second acceptance ID. Preserve every assertion referenced there, not just titles below. Each result needs ID, gate, fixture type, actual assertion, run label, source fingerprint and evidence path; default PENDING. T=continuous traversal, S=isolated state, B=isolated combat, R=regression.

| ID | Required outcome | Gate/type | Research crosswalk | Test plan |
|---|---|---|---|---|
| 14D-S01 | Four initialize, five loaded scenes, no missing scripts, preload not arrival | D2 S | R04–06 | 02,03,05 |
| 14D-S02 | One identical player throughout route/reloads | D2 T/S | R04 | 05,06 |
| 14D-S03 | One identical camera/listener; continuous tracking | D2 T | R04,08,13 | 05 |
| 14D-S04 | One input/HUD/session; correct current status/targets/slots/journal | D2/D9 T/S | R04,33–34 | 05,06 |
| 14D-S05 | Walk Archive→Sanctum through correctly gated connector | D3 T | R10–11 | 05 |
| 14D-S06 | Walk Sanctum→Archive without state loss | D3 T | R12–13 | 05 |
| 14D-S07 | Full Forsaken→Drowned→Archive→Sanctum approach by movement input | D4 T | R11,31 | 05 |
| 14D-S08 | Uninterrupted reverse to Forsaken; identity/progress retained | D4 T | R12,31 | 05 |
| 14D-S09 | First roots fixed; bounds/home/patrol translated once; no obstructive overlap | D3 S/T | R02,07 | 05 |
| 14D-S10 | No gaps/falling/blocked seams; clearance/bidirectional complete NavMesh | D3 S/T | R08–09 | 05 |
| 14D-S11 | No player placement/direct controller movement/warp/fade/Single-load in traversal; stable hysteresis | D4 T | R11–13 | 05 |
| 14D-S12 | Paused preload/reentry/disable/two reloads preserve all sentinels; safe unload/subscriptions | D2/D8 S | R05–06,28–30 | 03,06 |
| 14D-S13 | Earlier puzzles/rewards/checkpoints and resident IDs/patrol/EXP intact; seals/endcap/noRegion5 | D3/D9 T/S | R09–10,31–32 | 05,06 |
| 14D-S14 | Idle/invulnerable outside arena, activation only current permitted region; retreat reset | D5 B | R14 | 03,06 |
| 14D-S15 | Trial pattern/damage/windup/recovery/range match baseline | D5 B | R15 | 06 |
| 14D-S16 | Threshold50% once,1.5s transition cancels hit, exact LastStand pattern/recoveries | D5 B | R16 | 06 |
| 14D-S17 | Defeat once; no postdeath hit/telegraph/collider/nav; gate/revelation/EXP25 once | D5/D7 B/S | R22 | 06 |
| 14D-S18 | Shared boss HUD name/phase/HP/visibility on entry/pause/inventory/death/defeat/reentry | D9 S | R33 | 06 |
| 14D-S19 | Committed defeated state survives backtracking/death/two reloads without replay | D8 S | R26,29–30 | 06 |
| 14D-S20 | Uncommitted victory rolls back inventory/EXP/gate, including earlier-region restart | D8 S | R25,27 | 06 |
| 14D-S21 | Pause/death in windup/phase2, disable/noncurrent/unload quiesce safely | D5/D8 B/S | R17,30 | 03,06 |
| 14D-S22 | Guardian inaccessible before victory; actual E/Square pickup after defeat | D7 S | R23 | 06 |
| 14D-S23 | Full inventory leaves collectible; free slot permits one item, correct slot/UI | D7 S | R23,33 | 06 |
| 14D-S24 | Equip exact+4/no stacking; actual damage; completion needs defeat+loot+gate | D7 B/S | R24 | 06 |
| 14D-S25 | Spam/reentry/new boss instance cannot duplicate item/EXP/revelation | D7 S | R22–23,29 | 06 |
| 14D-S26 | Loot/equip/EXP follow checkpoint timeline; rollback permits earning again | D8 S | R25–26,29 | 06 |
| 14D-S27 | F/L1 Slash/Sweep parry/Judgment rejection; four-weapon recovery/.1 buffer/exact timers | D6 B/R | R18,21 | 06,07 |
| 14D-S28 | Echo damage/cost50/cooldown4,+25 parry energy; forbidden cancel states rejected | D6 B | R18,20–21 | 06 |
| 14D-S29 | Basic/heavy/combo/Counter/incoming damage, dodge i-frames, LOS unchanged | D6 B | R15,19–20 | 06 |
| 14D-S30 | Extra colliders/repeated frames cause no duplicate hit | D6 B | R15,19 | 06 |
| 14D-S31 | Death/stun/pause/disable/reset suppress queued attacks/parry; no replay | D6/D9 B/S | R17,21,34 | 06,07 |
| 14D-S32 | Four-region checkpoint rollback atomic; ground/pin/engagement/projectile guards | D8 S | R25–28,30 | 06 |
| 14D-S33 | Fresh14A exit0 and positive marker | D10 R | R35 | 07 |
| 14D-S34 | Fresh14B exit0 and runtime marker | D10 R | R35 | 07 |
| 14D-S35 | Fresh14C exit0 and runtime marker | D10 R | R35 | 07 |
| 14D-S36 | Fresh15A exit0 and UI marker | D10 R | R36 | 07 |
| 14D-S37 | Fresh15B exit0, four style markers/all11 buffer-safety cases | D10 R | R36 | 07 |
| 14D-S38 | Fresh Combat/EnemyParry/integrated13A.1legacy exits0 and gameplay/pose markers | D10 R | R36 | 07 |

R01–03 are mandatory D1 audit obligations; R37–38 are mandatory D10 evidence/docs obligations, additional to38 IDs. This covers all research rows without pretending its provisional wording was the original user checklist.

## Multi-source audit

| Source | Item | Plan | Status |
|---|---|---|---|
| GOAL | Explicit four-region assignment; ROADMAP absent | 01–08 | COVERED |
| REQ | S01–13 world,14–21 boss,22–26 reward,27–32 combat,33–38 regression; REQUIREMENTS absent | matrix | COVERED |
| RESEARCH | Initial audit/hash/process/no-capture controls | 01,07 | COVERED |
| RESEARCH | Typed inactive Stage04 dispatch/no arrival/events/gate/reward/flags | 02,03,06 | COVERED |
| RESEARCH | Boss permission/target/absolute bounds/stableEXP/no dual registration | 03,06 | COVERED |
| RESEARCH | Derived geometry/local bake/links/containment/load/unload/crossings/ambient | 04,05 | COVERED |
| RESEARCH | Shared HUD/noStage5/previous puzzles/AI | 02,04–07 | COVERED |
| RESEARCH | Full trace vs fixtures/all38 research rows/ten gates | matrix | COVERED |
| RESEARCH | Two timelines/different checkpoint/ground/unload/observers/reloads | 02,03,06 | COVERED |
| RESEARCH | Eight regressions/frozen source/exact warnings/census/storage | 01,07 | COVERED |
| RESEARCH | GDD diagram/PDF/manual pending/no build or60FPS claim | 08 | COVERED |
| CONTEXT | D-01 through D-10 | decision table | COVERED |

## Execution/verification ownership

Eight sequential waves: evidence/routing → Stage04 lifecycle → boss/adapter → coordinator/generator → derive/traverse → boss/reward/timeline tests → frozen regressions → preservation/docs/GDD. Shared Unity state and source-freeze evidence prohibit concurrent runs. Each plan has2–3 tasks. Commands are future verification contracts, not current passes. Cold Unity launch observed111s; allow sufficient time, not fictitious sub-minute claims.

`14d-VALIDATION.md` is the shared execution validation contract for all eight plans: task/wave commands, prerequisite harness availability, expected RED versus required GREEN, canonical scenario evidence and manual-pending boundaries. Its Wave0 checklist describes prerequisite work inside the existing waves, not an extra execution wave. Planning revision resolved research's four questions without claiming implementation or connector acceptance; parent retains GDD review/export ownership under plan08. This revision changes no implemented game design.

Each new Assets file requires Unity-generated adjacent `.meta` with unique GUID; directories likewise. Companion metas are implicit generated outputs, never permission to alter old metas. Allowlist exact outputs before each write; evidence labels unique/immutable. Baseline, initial audit and all historical evidence remain read-only. New current14D scenes/nav may be repaired in place with logged changes/stable GUIDs; old scenes never save destinations. Generator rerun validates and leaves bytes unchanged; partial recovery touches only identified current14D paths.

Each executor writes matching `14d-NN-SUMMARY.md` with real commands/exits/failures/pending items. Parent must not report final completion before08 exports/inspects existing GDD PDF. Planning changes no implemented design; include this review in final GDD synchronization.

Commands show first-attempt labels. On retries choose a fresh label and carry the selected successful freeze/run label consistently into07/08 verification; never overwrite a failed run or silently fall back to acceptance-01. XML `&amp;` in command examples denotes PowerShell's `&` call operator, not literal text to paste. Generated log/result/TSV/manifest outputs are defined by runner label under Docs/Evidence/Phase14D and are evidence outputs, additional to each plan's authored `files_modified` list.
