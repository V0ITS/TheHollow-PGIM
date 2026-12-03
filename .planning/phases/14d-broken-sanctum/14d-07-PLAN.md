---
phase: 14d-broken-sanctum
plan: "07"
type: execute
wave: 7
depends_on: [14d-06]
files_modified:
  - Docs/Evidence/Phase14D/verify.py
  - Docs/Evidence/Phase14D/regress.ps1
  - Docs/Evidence/Phase14D/acceptance.json
autonomous: true
requirements: [14D-S27, 14D-S31, 14D-S33, 14D-S34, 14D-S35, 14D-S36, 14D-S37, 14D-S38]
must_haves:
  truths:
    - "All eight earlier suites run on the same final source as full14D, not historical evidence."
    - "Actual exits and inherited gameplay/pose assertions are required despite NoCapture."
    - "No baseline file was deleted or changed outside exact authorized paths."
  artifacts:
    - path: Docs/Evidence/Phase14D/regress.ps1
      provides: "Sequential eight-process regression dispatch with unique immutable labels"
    - path: Docs/Evidence/Phase14D/verify.py
      provides: "Frozen-source, full log/marker/scenario and preservation enforcement"
    - path: Docs/Evidence/Phase14D/acceptance.json
      provides: "Actual38 scenario results with provenance and ten gate subchecks"
  key_links:
    - from: Docs/Evidence/Phase14D/regress.ps1
      to: Docs/Evidence/Phase14D/run.ps1
      via: "Every launch rechecks process state, source fingerprint and real exit"
    - from: Docs/Evidence/Phase14D/verify.py
      to: Docs/Evidence/Phase14D/baseline.json
      via: "4973-file immutable pre-edit manifest plus exact allowlist and new census"
---
<objective>Run actual preservation regressions and freeze proof per D-03/D-04/D-06–D-09. No source changes during acceptance runs; no historical-pass substitution.</objective>
<execution_context>@C:/Users/acer/.config/opencode/gsd-core/workflows/execute-plan.md</execution_context>
<context>
@.planning/phases/14d-broken-sanctum/14d-SOURCE-AUDIT.md
@.planning/phases/14d-broken-sanctum/14d-06-SUMMARY.md
@Docs/Evidence/Phase15B/revalidate.py
</context>
<tasks>
<task type="auto" tdd="true">
<name>Task1: Finish fail-closed aggregation and source freeze</name>
<files>Docs/Evidence/Phase14D/verify.py, Docs/Evidence/Phase14D/regress.ps1, Docs/Evidence/Phase14D/acceptance.json</files>
<read_first>Docs/Evidence/Phase15B/revalidate.py; Docs/Evidence/Phase14D/run.ps1; Docs/Evidence/Phase14D/acceptance.json; .planning/phases/14d-broken-sanctum/14D-RESEARCH.md regression table</read_first>
<behavior>Missing one scenario/marker, nonzero exit, altered source, rejected warning or false fixture route causes failure. Negative contract cases never overwrite real evidence.</behavior>
<action>Implement freeze/regression/final modes, self-test missing-marker/nonzero/fingerprint/scenario/GUID/allowlist failures in memory. Freeze all current C# plus runtime scenes/nav/data/settings/input assets; capture exact current inventory/hash and source revision fingerprint before runs. Distinguish generated csproj changes from protected source. Define invocation list below, pass14D routing/NoCapture to all and Parry to integrated. Verify full logs after shutdown, unexpected Exception/error CS/FAILED/assertions and unreviewed warnings fail; only existing reviewed CS0618 EnemyVisualChecks:84 is allowed. Record licensing/graphics messages separately with rationale, not blanket exclusions. Accept success only with actual result exit0 and marker present in that run's log/fingerprint. No raw marker-string search alone suffices for scenario completion.

Verifier must compare original4973 baseline:0deletions, exact modified allowlist with before/after SHA256, all18 original scene+meta hashes, packages/settings/old nav/assets/UI15A/animation13A.1/input/parry15B protected, historical evidence/GDD template preserved. New file census includes companion metas and only expected source/derived/nav/evidence/planning/doc outputs, duplicate GUID and unresolved references fail. Include existing external asset baselines read-only if available, no external writes. Snapshot total project/evidence bytes without hashing Library; no image/video/ZIP capture additions (existing GDD_FLOWCHART regeneration is authorized08). Final doc outputs remain pending, not a false all-gates marker.</action>
<acceptance_criteria>Contract negative cases reject; freeze immutable and traceable; eight suites/required markers fully enumerated.</acceptance_criteria>
<verify><automated>python Docs/Evidence/Phase14D/verify.py contract; python Docs/Evidence/Phase14D/verify.py freeze --label acceptance-01</automated></verify>
<done>Freeze exists before final runs; regression runner never writes15B or other historical paths.</done>
</task>
<task type="auto">
<name>Task2: Execute frozen full14D and eight regressions, aggregate real results</name>
<files>Docs/Evidence/Phase14D/acceptance.json</files>
<read_first>Docs/Evidence/Phase14D/regress.ps1; Docs/Evidence/Phase14D/verify.py</read_first>
<action>Run full FourRegionChecks.Run again on freeze, then sequentially invoke all eight via regress.ps1 -Label acceptance-01 using unique per-suite labels. Every process checks actual Editors immediately before launch; no concurrent edits, kill or lock removal. Required suite→marker contracts: WorldFoundationChecks.Run→HOLLOW_ONE_WORLD_14A_POSITIVE_GATES_OK; FirstConnectionChecks.Run→HOLLOW_14B_RUNTIME_GATES_OK; ThreeRegionChecks.Run→HOLLOW_14C_RUNTIME_GATES_OK; DarkUIChecks.Run→HOLLOW_UI15A_RUNTIME_OK; AttackParryChecks.Run→HOLLOW_15B_FOCUSED_OK; CombatChecks.Run→HOLLOW_COMBAT_CHECKS_OK; EnemyParryChecks.Run→HOLLOW_ENEMY_PARRY_CHECKS_OK; ParryAnimationChecks.RunIntegrated (-Parry)→HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK. Integrated additionally requires HOLLOW_PARRY_PRESENTATION_ASSERTIONS_OK captures=skipped, Stage01–05, RPG, Memory, CoreAcceptance, ConnectedWorld12C6, combo and weapon-style markers exactly as existing15B verifier. Focused additionally requires15B_STYLE_PASS for RustySword/Greatsword/BattleAxe/GuardianBlade, all11 buffer cases consume/early-expired/stall-expired/pause/stun/death/reset/disable/input-disable/suppression/weapon-switch, lifecycle marker and buffered4/rejected4 with timing arithmetic intact.

Record all actual exits/full-log hashes/source hashes and38 scenario evidence links; failure retains logs and marks failed/pending. Fix only diagnosed implementation through owning plan, create new freeze+unique labels and rerun all final-source runs after any source change; never weaken old assertions. Execute preservation census after runs. Do not report manual acceptance/Windows build/60FPS. D10 document/PDF subgate remains pending08, even if38 automated scenarios pass.</action>
<acceptance_criteria>Full14D plus eight real regression exits0, all required markers/subassertions, source freeze exact, zero unauthorized changes/deletions/GUID issues.</acceptance_criteria>
<verify><automated>&amp; Docs/Evidence/Phase14D/run.ps1 -Method FourRegionChecks.Run -Label acceptance-01-four-region -NoCapture; &amp; Docs/Evidence/Phase14D/regress.ps1 -Label acceptance-01; python Docs/Evidence/Phase14D/verify.py regression --label acceptance-01; python Docs/Evidence/Phase14D/verify.py preserve</automated></verify>
<done>38 automated results have actual evidence; no overall final marker before08.</done>
</task>
</tasks>
<threat_model>
| Boundary | Description |
|---|---|
| historical/current logs→release claims | Stale markers could falsely certify modified source |
| filesystem→preservation proof | Broad allowlist could hide accidental loss |
| Threat ID | Category | Component | Disposition | Mitigation Plan |
|---|---|---|---|---|
| T-14D-14 | Repudiation | aggregation | mitigate | Actual process exits, log hashes, frozen fingerprints, required assertion markers |
| T-14D-15 | Tampering | verifier | mitigate | Exact allowlist, old scene/meta/GDD template hashes, zero deletions/GUID collisions |
</threat_model>
<verification>One final full14D plus eight current-source actual processes; strict preservation and scenario aggregation.</verification>
<success_criteria>All automated regression requirements evidenced without sacrificing earlier accepted functionality.</success_criteria>
<output>Create `.planning/phases/14d-broken-sanctum/14d-07-SUMMARY.md`; no commit.</output>
