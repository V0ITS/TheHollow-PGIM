---
phase: 14d-broken-sanctum
plan: "01"
subsystem: testing
tags: [evidence, preservation, powershell, python, routing]
requires:
  - phase: 14d-research
    provides: Immutable 4973-file baseline and actual read-only scene audit
provides:
  - Process-safe14D runner and fail-closed scoped evidence contracts
  - Six strictly evidence-selection C# edits with inverse baseline-hash proofs
  - Canonical38 scenarios and ten gates retained PENDING
affects: [14d-02, 14d-03, 14d-04, 14d-05, 14d-06, 14d-07, 14d-08]
tech-stack:
  added: []
  patterns: [exclusive evidence creation, task-local contracts, in-memory routing reconstruction]
key-files:
  created:
    - Docs/Evidence/Phase14D/run.ps1
    - Docs/Evidence/Phase14D/verify.py
    - Docs/Evidence/Phase14D/acceptance.json
    - Docs/Evidence/Phase14D/allowlist.json
  modified:
    - Assets/_Project/Editor/ParryAnimationChecks.cs
    - Assets/_Project/Editor/AttackParryChecks.cs
    - Assets/_Project/Editor/DarkUIChecks.cs
    - Assets/_Project/Editor/FirstConnectionChecks.cs
    - Assets/_Project/Editor/ThreeRegionChecks.cs
    - Assets/_Project/Editor/ComboCombatChecks.cs
key-decisions:
  - Preserve initial baseline/audit bytes; reject every unreviewed delta, including generated csproj.
  - Check selector snippets with installed C# compiler without launching Unity; do not call that gameplay acceptance.
  - Keep38 scenarios/ten gates PENDING; subsequent aggregation/freeze/final modes reject until implemented by07/08.
requirements-completed: []
requirements-prepared: [14D-S01, 14D-S33, 14D-S34, 14D-S35, 14D-S36, 14D-S37, 14D-S38]
duration: approximately 20min
completed: 2026-10-30
status: complete
---

# Phase14D Plan01: Immutable evidence infrastructure and scoped regression routing

**A fixed-root runner, provenance/preservation verifier, pending38-scenario contract and six bounded evidence selectors prepare fresh14D runs without changing gameplay assertions.**

## Scope and result

3/3 tasks complete. **Phase14D remains incomplete (1/8 plans); no new Unity process or gameplay regression was run.** Existing three-region implementation is not upgraded to a four-region claim. Physical DS4, motion/art/control feel and Windows build/profiling remain pending.

- Baseline SHA256 remains `c00238d2f1329189e38d093e657106bef9fa896aa2568b72df16695ed5c4bd93`, exactly4,973 records.
- All initial audit files and historical evidence byte-identical. Initial audit's actual exit0/marker, five `missingScripts=0;dirty=False` records verified, not reclassified as gameplay acceptance.
- Before edits, only baseline delta was audit-generated `Assembly-CSharp-Editor.csproj` (71-byte added compile entry for SanctumWorldAudit). Its exact current hash is pinned; planning/research/audit additions explicitly reconciled.
- Final pre-closeout check:4,966 baseline files unchanged, six routing-only C# modifications plus that pre-existing generated csproj delta, zero deletions,572 unique asset GUIDs. STATE updates below add one intentional documentation delta. Exact file census/hashes/storage are in unique `*-check.json` reports; each census precedes creation of its own report, so no recursive self-hash claim.
- Runner uses validated labels/methods, fixed installed Editor path, named OS mutex, exclusive launch/result creation, per-launch Editor check, real process ExitCode/start/end/command/fingerprints, complete-log hash/check. Unknown/inaccessible Unity processes block; identified Hub `unity.exe serve` does not. No kill/lock cleanup/cache cleanup.
- Six source diffs are seven evidence-selection lines only. Reverse exact reviewed substitutions in memory reproduces each baseline SHA256, preserving every assertion/frame wait/NoCapture predicate/old fallback byte. No original source copies were created.

## Actual checks

Commands below use `python Docs/Evidence/Phase14D/verify.py` unless stated. Reports are in `Docs/Evidence/Phase14D/`.

| Task/check | Actual exit/result | Evidence |
|---|---|---|
| T1 RED: initial negative label assertion | 1, `Unsafe label accepted: '../old'` before guard implementation | Actual tool transcript; no fabricated runtime failure |
| T1 `contract --scope infrastructure --report plan01-task1-contract-01` | 0, PASS; ~0.91s | `plan01-task1-contract-01-check.json` |
| T1 `preflight --report plan01-task1-preflight-01` | 0, PASS; ~24.89s | `plan01-task1-preflight-01-check.json` |
| T2 `contract --scope routing-focused --report plan01-task2-contract-01` | 0, PASS; ~1.56s;14 pure-selector cases | `plan01-task2-contract-01-check.json` |
| T2 `preserve --report plan01-task2-preserve-01` | 0, PASS; ~23.46s | `plan01-task2-preserve-01-check.json` |
| T3 `contract --scope routing-world --report plan01-task3-world-01` | 0, PASS; ~1.27s;14 pure-selector cases | `plan01-task3-world-01-check.json` |
| T3 `contract --scope all --report plan01-task3-all-01` | 0, PASS; ~1.38s;26 pure-selector cases | `plan01-task3-all-01-check.json` |
| T3 `preserve --report plan01-task3-preserve-01` | 0, PASS; ~23.87s | `plan01-task3-preserve-01-check.json` |
| Final `contract --scope all --report plan01-final-contract-01` | 0, PASS; ~1.43s | `plan01-final-contract-01-check.json` |
| Final preflight attempt01 piped directly to Select-Object | Report internal PASS, **host exit255, not accepted as final command success** | `plan01-final-preflight-01-check.json` retained |
| Final preflight attempt02, capture complete stdout before truncating display | **Actual Python/host exit0**, PASS; ~24.17s | `plan01-final-preflight-02-check.json` |

Negative cases reject traversal/reserved/colliding labels, actual/unknown Editor, nonzero or missing exit, stale/changed fingerprints, missing marker/log, failure after success marker, unreviewed warning, deletion/edit/addition/GUID collision, missing scenario/premature PASS, absent/wrong routing branch, legacy-flag regression and edits outside selectors. PowerShell guard AST functions are actually executed with in-memory inputs/mock existence; full launch body is not executed. C# selector expressions are compiled in memory through installed PowerShell Add-Type, testing14D+15B,14D only,15B only,no flags and scoped NoCapture. This is **not a Unity compile pass**.

## Routing trace

- Parry/focused/UI/world getters select14D first and append unique `-hollowRun`; combo predicate includes14D before existing flags.
- Integrated `-Parry` sets `ParryAnimationChecks.Active`; inherited `LivingDungeonChecks.Route` and `AtmosphereAudit.Evidence` use the routed helper. Enemy binding-probes TSV remains routed; animation/enemy/environment NoCapture guards remain byte-identical.
- `ConnectedWorldChecks.RunIntegrated` does not call its historical `Audit` writer. Weapon styles/polish image writers require separate graphics SessionState flags not enabled in the fresh-process integrated chain. Their historical helpers were not broadened or rewritten.
- `WorldFoundationChecks` has no capture/file-output call; its only old evidence operation is idempotent directory creation. Existing two fixture scenes/metas verified against baseline so generation does not create originals. Its fresh marker/log will be captured by14D wrapper.
- Combat/EnemyParry process logs use the same14D wrapper. Eight actual suites remain pending07.

## Files and task boundaries

T1 created the four evidence infrastructure files. T2 modified ParryAnimationChecks, AttackParryChecks, DarkUIChecks and verify.py. T3 modified FirstConnectionChecks, ThreeRegionChecks, ComboCombatChecks and verify.py. Additional outputs are compact uniquely named check reports and this summary/STATE progress. No new Assets file/meta, scene, NavMesh, imported asset, package or setting was created/edited. No PNG/video/archive or old verifier execution.

## Deviations and issues

1. **No Git (explicit environment/assignment):** no commits/worktrees/clones. Task verification reports replace commit references; no repository was initialized. TDD RED/GREEN executed but commit gates are inapplicable.
2. **State SDK incompatible with existing prose STATE:** `state.advance-plan` returns `Cannot parse Current Plan or Total Plans in Phase from STATE.md`; `state.update-progress` returns `Progress field not found`. Record targeted progress by patch, preserve history. ROADMAP/REQUIREMENTS/config absent; do not invent them or mark local scenario IDs complete. Config lookup returned exit1 for absent config; not an implementation blocker.
3. A combined shell command used unsupported Bash-style brace expansion in PowerShell and failed parsing (exit1) before verification ran. Corrected to native syntax, then ran preservation successfully with fresh actual output. A later diagnostic read of the shell transcript hit UnicodeDecodeError; it did not modify project files and was not a test failure.
4. One stdout-truncating preflight pipeline returned host255 despite its internal PASS report; retained and reran using captured stdout with explicit actual exit0. No report overwritten.

## Known pending implementation (intentional, not gameplay stubs)

- `verify.py` freeze/regression/docs/final modes deliberately fail with a PENDING message until07/08. They cannot emit success prematurely. Plan07 must replace the pending acceptance policy with assertion-level evidence aggregation.
- Later exact runtime edits require reviewed SHA256 registration in `allowlist.json.reviewedRuntimeHashes`; current empty map denies runtime modifications. Later Unity-generated csproj changes likewise require exact review/hash update. New Assets outputs are exact-listed, with required companion metas/GUID census; no Assets wildcard.
- Future RunContracts/generator method success markers are not invented here; register their actually implemented contracts in the verifier in their owning plan before use. Lifecycle/world/boss/timeline/full runtime marker contracts are declared but not claimed executed.
- No TODO/FIXME/UI mock was introduced. No new network/auth surface. CLI/filesystem/process and evidence-to-acceptance threats are the plan's existing T-14D-01–03 boundary.

## GDD review / handoff

Reviewed impact: **no implemented game-design or flow change**. Editable GDD, diagram, generator, root PDF and original template remain unchanged and baseline-protected here. Per explicit parent ownership, final synchronized review/date/export (`python Docs/build_gdd.py`) and PDF pages/text/images inspection belong to plan08. This intermediate summary is not the final user GDD deliverable. Do not claim four/five connected regions or final14D acceptance from this infrastructure.

## Next plan readiness

Ready for parent to dispatch02 only. No gameplay work from02–08 executed here. No package installation/auth gate, no process kill, no external folder/backup or deletion. Preserve immutable check reports and use fresh labels for every retry.

## Self-Check: PASSED

Actual Python self-check exit0: all four infrastructure files and summary exist;38+10 statuses PENDING; baseline hash unchanged; final all-scope contract and preflight02 report exits0 with current verifier hash; TODO/FIXME/placeholder scan empty. Commit existence not applicable in no-Git workspace. Pre-closeout scoped storage1,914,585,452 bytes versus baseline1,913,518,855; added-file census1,066,128 bytes includes earlier audit/planning, not just this plan, and excludes its own later report/summary/STATE update. Library excluded from hashing/counting.

Post-STATE closeout: `preserve --report plan01-closeout-preserve-01` actual Python/host exit0 at2026-10-30T16:56:10Z (~24.04s).4,965 unchanged baseline files; only STATE, six routing selectors and pre-existing audit csproj differ; zero deletions;572 GUIDs. This appended closeout note is the sole later summary-only edit and does not change accepted source.
