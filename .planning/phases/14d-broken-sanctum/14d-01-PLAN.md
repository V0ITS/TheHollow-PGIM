---
phase: 14d-broken-sanctum
plan: "01"
type: execute
wave: 1
depends_on: []
files_modified:
  - Docs/Evidence/Phase14D/run.ps1
  - Docs/Evidence/Phase14D/verify.py
  - Docs/Evidence/Phase14D/acceptance.json
  - Docs/Evidence/Phase14D/allowlist.json
  - Assets/_Project/Editor/ParryAnimationChecks.cs
  - Assets/_Project/Editor/AttackParryChecks.cs
  - Assets/_Project/Editor/DarkUIChecks.cs
  - Assets/_Project/Editor/FirstConnectionChecks.cs
  - Assets/_Project/Editor/ThreeRegionChecks.cs
  - Assets/_Project/Editor/ComboCombatChecks.cs
autonomous: true
requirements: [14D-S01, 14D-S33, 14D-S34, 14D-S35, 14D-S36, 14D-S37, 14D-S38]
must_haves:
  truths:
    - "Baseline and historical evidence cannot be overwritten by14D tests."
    - "All38 scenarios and ten gates remain pending until their actual assertions run."
  artifacts:
    - path: Docs/Evidence/Phase14D/run.ps1
      provides: "Process-safe runner with actual exits and fixed14D evidence routing"
    - path: Docs/Evidence/Phase14D/verify.py
      provides: "preflight, contract, preserve, freeze, regression and final verification modes"
    - path: Docs/Evidence/Phase14D/acceptance.json
      provides: "38 canonical IDs, ten gates and research crosswalk"
  key_links:
    - from: Docs/Evidence/Phase14D/run.ps1
      to: Assets/_Project/Editor/ParryAnimationChecks.cs
      via: "-hollow14D, -hollowRun and scoped NoCapture routing"
---

<objective>Establish auditable execution before runtime edits per D-02, D-06–D-09. Reuse the existing4,973-file baseline; do not replace it. This is evidence infrastructure, not gameplay acceptance.</objective>
<execution_context>
@C:/Users/acer/.config/opencode/gsd-core/workflows/execute-plan.md
</execution_context>
<context>
@.planning/phases/14d-broken-sanctum/14d-SOURCE-AUDIT.md
@.planning/phases/14d-broken-sanctum/14D-RESEARCH.md
@.planning/phases/14d-broken-sanctum/14d-VALIDATION.md
@AGENTS.md
</context>
<tasks>
<task type="auto" tdd="true">
<name>Task1: Lock audit provenance and executable evidence contract</name>
<files>Docs/Evidence/Phase14D/run.ps1, Docs/Evidence/Phase14D/verify.py, Docs/Evidence/Phase14D/acceptance.json, Docs/Evidence/Phase14D/allowlist.json</files>
<read_first>Docs/Evidence/Phase14D/initial-preservation.json; Docs/Evidence/Phase14D/initial-scene-audit-result.json; Docs/Evidence/Phase14D/initial-scene-audit.tsv; Docs/Evidence/Phase14D/baseline.json (inspect schema/count/hash, not dump entire file); Docs/Evidence/Phase15B/run.ps1; Docs/Evidence/Phase15B/revalidate.py; Docs/PROJECT_CLEANUP_POLICY.md; Docs/EXTERNAL_FOLDER_CLEANUP.md</read_first>
<behavior>Reject colliding/path-traversal labels, real running Editor, nonzero exit, missing markers, stale fingerprints, unapproved edit/deletion/GUID collision. Hub's unity.exe serve is not Editor. Missing scenarios cannot become PASS.</behavior>
<action>Per D-06/D-07 retain baseline and audit bytes, verify recorded count4973 and actual audit exit0/marker; enumerate current deltas including audit/planning additions and generated csproj. Stop on unexplained changes rather than blessing them. Materialize SOURCE-AUDIT's38 IDs/ten gates and research crosswalk as PENDING. Exact allowlist distinguishes protected old scenes/metas/assets/settings/input/combat/animation/UI, narrow runtime edits in02/03, six test-routing edits, new14D outputs, generated csproj changes, planning docs and final GDD outputs. Never wildcard-allow all Assets or historical evidence. New companion metas are accounted for by exact file census.

Create runner parameters Method, Label, Quit, Parry, NoCapture with fixed evidence root, safe label validation, prelaunch process check every invocation and immutable unique log/result paths. Launch installed6000.6.4f1 directly, capture Start-Process.ExitCode/start/end/command/source fingerprint, inspect complete log after shutdown. PlayMode omits quit, EditMode uses it. Use -hollow14D and -hollow15B plus -hollow15BNoCapture for existing no-capture guards;14D routing must take precedence. No process killing or locks cleanup. Harness watchdogs exit themselves; a hung external process blocks next launch and is reported.

Implement verifier contract/self-tests with in-memory negative cases, preflight/preserve checks and acceptance schema; later07 fills evidence aggregation. Add contract --scope infrastructure, routing-focused, routing-world and all; default all. Infrastructure checks only this task's four outputs and audit provenance, not future routing implementation. Routing-focused checks task2's three C# sites plus infrastructure; routing-world checks task3's three sites plus infrastructure; all requires both routing groups. Each scope must fail on a missing/incorrect owned branch, old flag regression or altered assertion/control-flow outside evidence selection. Use in-memory negative cases and baseline source hashes/exact reviewed hunks, not copies of old files. All output belongs inside14D; no copies of baseline files. Record storage and new-file census, exclude Library hashing. Report known CS0618 EnemyVisualChecks:84 only, not blanket warnings. No Unity launch needed for this task.</action>
<acceptance_criteria>38 unique local scenario IDs, ten gates; audit unchanged; unsafe paths/overwrites fail; no test marked passed without evidence.</acceptance_criteria>
<verify><automated>python Docs/Evidence/Phase14D/verify.py contract --scope infrastructure; python Docs/Evidence/Phase14D/verify.py preflight</automated></verify>
<done>Evidence contract/self-tests pass; unrelated baseline changes fail closed.</done>
</task>
<task type="auto">
<name>Task2: Route focused/UI/integrated evidence without weakening checks</name>
<files>Assets/_Project/Editor/ParryAnimationChecks.cs, Assets/_Project/Editor/AttackParryChecks.cs, Assets/_Project/Editor/DarkUIChecks.cs, Docs/Evidence/Phase14D/verify.py</files>
<read_first>Those files' Evidence/NoCapture/capture helpers; Docs/Evidence/Phase15B/revalidate.py</read_first>
<action>Per D-09 add highest-priority14D root+unique label branch to existing evidence getters. Preserve old flag behavior when14D absent. Keep pose sampling, frame waits, gameplay assertions, style/buffer markers and all logical checks unchanged; suppress only image/video encoding/existence requirements already scoped by NoCapture. Do not run old evidence verifiers. Complete routing-focused contract assertions for these three files only:14D wins over15B,15B alone retains its historical destination, and no flags retain legacy behavior. Restrict each C# diff to the existing evidence-path getter/predicate; no helper extraction, reformatting, test-body or assertion changes. Review exact changed hunks against the protected baseline hash and reject unrelated changes. Run this task-local scope before task3; its absent branches cannot make task2 fail or be treated as passed.</action>
<acceptance_criteria>14D flags route every invoked integrated/focused/UI capture helper to14D;15B alone still routes15B.</acceptance_criteria>
<verify><automated>python Docs/Evidence/Phase14D/verify.py contract --scope routing-focused; python Docs/Evidence/Phase14D/verify.py preserve</automated></verify>
<done>Only evidence-path selection changes; full runtime regression remains pending07.</done>
</task>
<task type="auto">
<name>Task3: Route earlier world and combo helpers</name>
<files>Assets/_Project/Editor/FirstConnectionChecks.cs, Assets/_Project/Editor/ThreeRegionChecks.cs, Assets/_Project/Editor/ComboCombatChecks.cs, Docs/Evidence/Phase14D/verify.py</files>
<read_first>Those files' Evidence/capture routing; Assets/_Project/Editor/WorldFoundationChecks.cs</read_first>
<action>Add14D precedence to world evidence getters and combo routing predicate per D-09. Trace WorldFoundation and every inherited capture call to the existing routed helper; no historical destination may receive14D results. Existing no-capture propagation to animation/enemy/environment helpers stays intact. Complete routing-world checks for these three sites with14D/15B/no-flag cases; constrain each C# diff to its evidence getter/predicate and reject unrelated changed hunks just as task2. Run task-local routing-world then the all-scopes contract and preservation; do not change runtime assertions to compensate for routing. Six C# files across this plan are routing-only edits, not six test-suite rewrites; if required work exceeds these bounded regions, stop and return a split proposal before expanding scope.</action>
<acceptance_criteria>All eight required suite paths have a14D destination; prior evidence remains byte-identical.</acceptance_criteria>
<verify><automated>python Docs/Evidence/Phase14D/verify.py contract --scope routing-world; python Docs/Evidence/Phase14D/verify.py contract --scope all; python Docs/Evidence/Phase14D/verify.py preserve</automated></verify>
<done>Runner and all routing edits ready for real Unity tests.</done>
</task>
</tasks>
<threat_model>
| Boundary | Description |
|---|---|
| CLI→filesystem/process | Untrusted labels and concurrent Editor state |
| evidence→acceptance | Stale/missing results must not authorize PASS |

| Threat ID | Category | Component | Disposition | Mitigation Plan |
|---|---|---|---|---|
| T-14D-01 | Tampering | runner paths | mitigate | Fixed root, safe labels, refuse overwrite, immutable historical hashes |
| T-14D-02 | Repudiation | verifier | mitigate | Real exit/full log/fingerprint, default pending and negative contract cases |
| T-14D-03 | Denial of service | Editor launches | mitigate | Prelaunch actual-Editor check, bounded harness, no concurrent runs or kill |
</threat_model>
<verification>Task-local Python scopes gate each four-file task before proceeding; all-scopes and preservation gate the plan. Ten authored paths are retained because six contain strictly routing-only diffs; no task edits more than four paths. Runtime markers are deliberately not claimed here. Follow14d-VALIDATION.md for prerequisites, RED/GREEN interpretation and later actual Unity runs.</verification>
<success_criteria>Initial audit reconciled before runtime changes;38+10 coverage machine-readable; no historical writes.</success_criteria>
<output>Create `.planning/phases/14d-broken-sanctum/14d-01-SUMMARY.md`; no commit.</output>
