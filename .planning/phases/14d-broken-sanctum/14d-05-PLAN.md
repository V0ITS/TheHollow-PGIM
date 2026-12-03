---
phase: 14d-broken-sanctum
plan: "05"
type: execute
wave: 5
depends_on: [14d-04]
files_modified:
  - Assets/_Project/World14D/FourRegions.unity
  - Assets/_Project/World14D/ArchiveThroughRegion.unity
  - Assets/_Project/World14D/SanctumRegion.unity
  - Assets/_Project/World14D/ArchiveThroughNav.asset
  - Assets/_Project/World14D/SanctumNav.asset
  - Assets/_Project/World14D/SanctumPassageNav.asset
  - Assets/_Project/Editor/FourRegionChecks.cs
  - Assets/_Project/Editor/FourRegionChecks.World.cs
  - Assets/_Project/Editor/FourRegionSetup.cs
autonomous: true
requirements: [14D-S01, 14D-S02, 14D-S03, 14D-S04, 14D-S05, 14D-S06, 14D-S07, 14D-S08, 14D-S09, 14D-S10, 14D-S11, 14D-S13]
must_haves:
  truths:
    - "Player walks all four regions and back using actual input, with one persistent owner set."
    - "Measured Archive/Sanctum seam supports continuous movement and bidirectional navigation."
    - "Existing scenes are unchanged; no fifth region is loaded."
  artifacts:
    - path: Assets/_Project/World14D/FourRegions.unity
      provides: "Reachable Editor prototype bootstrap"
    - path: Assets/_Project/World14D/ArchiveThroughRegion.unity
      provides: "Original Archive content with measured exit portal opened in derivative"
    - path: Assets/_Project/World14D/SanctumRegion.unity
      provides: "Inactive typed fourth region with existing boss/reward"
    - path: Assets/_Project/Editor/FourRegionChecks.World.cs
      provides: "S01–13 spatial/ownership/input-route assertions and per-frame trace"
  key_links:
    - from: Assets/_Project/World14D/FourRegions.unity
      to: Assets/_Project/Scripts/World/FourRegionWorld.cs
      via: "One coordinator, shared serialized owners and additive scene paths"
    - from: Assets/_Project/Editor/FourRegionChecks.World.cs
      to: Assets/_Project/Scripts/Player/PlayerController.cs
      via: "Queued InputSystem movement, never test-side player displacement"
---
<objective>Deliver and prove real four-region spatial connection per D-01/D-02/D-05/D-08. Geometry arithmetic and isolated placement fixtures are not traversal evidence.</objective>
<execution_context>@C:/Users/acer/.config/opencode/gsd-core/workflows/execute-plan.md</execution_context>
<context>
@.planning/phases/14d-broken-sanctum/14d-SOURCE-AUDIT.md
@.planning/phases/14d-broken-sanctum/14d-04-SUMMARY.md
@.planning/phases/14d-broken-sanctum/14D-RESEARCH.md
</context>
<tasks>
<task type="auto" tdd="true">
<name>Task1: Build uninterrupted movement-input route and spatial checks</name>
<files>Assets/_Project/Editor/FourRegionChecks.cs, Assets/_Project/Editor/FourRegionChecks.World.cs</files>
<read_first>Assets/_Project/Editor/ThreeRegionChecks.cs; Assets/_Project/Editor/DarkUITraversalObserver.cs; Assets/_Project/Editor/FourRegionSetup.cs; Assets/_Project/Scripts/World/FourRegionWorld.cs</read_first>
<behavior>S01–13 produce assertions, not mere markers: unique identities across five scenes, exact roots, no overlap/gaps, complete nav/links, closed seals, progression and actual full forward/reverse route.</behavior>
<action>Implement RunWorld and shared Run harness sequencing. Start trace before movement and end only after Sanctum approach→Archive→Drowned→Forsaken completes; sample EVERY simulated frame including interaction/wait frames with position/input/current-region/ground/camera/owner IDs/HUD/checkpoint. Navigate may calculate NavMesh corners but move exclusively through queued keyboard/gamepad input consumed by PlayerController. Prohibit player transform assignment/warp/direct CharacterController.Move/respawn/reset/Single load during T; guard fixture Place helpers to throw while trace is open. Explicitly distinguish ordinary checkpoint respawn in later S tests from forbidden travel teleport. Record any test-only invulnerability used for route as such; it cannot prove combat survival.

Follow existing physical first-three routes and puzzle requirements, inspect/key/gate, II-I-III/Iron, all three Archive fragments and wrong/right Shield-Eye-Flame sequence. Use real interaction controls at relevant targets; do not grant completion/teleport through seals. Walk Archive exit across candidate third corridor to Sanctum approach, reverse full route and repeated seam crossings for hysteresis. Check single player/input/camera/listener/HUD/session identities, status/interaction target switch, camera viewport and per-frame displacement bounded by measured controller speed/delta rather than arbitrary loosened tolerances. Probe floor every .5m across seam, capsule clearance/side containment, complete NavMesh both directions, grounded agents/checkpoints and translated arena/resident homes/bounds with unchanged relative offsets. Permit intended seam floor overlap only, reject room obstruction; no y-threshold copied from14C. Assert endcap/noStage5 and no arrival/freeze/owner reset. Emit HOLLOW_14D_WORLD_OK only after these pass. Initial missing-scene test is recorded as RED, not spatial pass.</action>
<acceptance_criteria>Traversal-only code cannot call fixture positioning; real assertions cover S01–11/13, not just counts.</acceptance_criteria>
<verify><automated>&amp; Docs/Evidence/Phase14D/run.ps1 -Method FourRegionChecks.RunWorld -Label world-red-01 -NoCapture</automated></verify>
<done>Executable route/spatial suite exists; expected missing-derived-scene RED preserved before generation.</done>
</task>
<task type="auto">
<name>Task2: Generate region derivatives and local NavMesh assets</name>
<files>Assets/_Project/World14D/ArchiveThroughRegion.unity, Assets/_Project/World14D/SanctumRegion.unity, Assets/_Project/World14D/ArchiveThroughNav.asset, Assets/_Project/World14D/SanctumNav.asset</files>
<read_first>Docs/Evidence/Phase14D/initial-scene-audit.tsv; Assets/_Project/Editor/FourRegionSetup.cs; Docs/Evidence/Phase14D/allowlist.json</read_first>
<action>Run region-generation stage of FourRegionSetup.Generate via runner (expose GenerateRegions entry if split execution needed); preflight all six outputs, create only derivative region/nav paths listed. Verify inactive root refs/typed adapter/checkpoint names/resident IDs/translated values and authored boss/item config against original audit. Keep original18 scenes, materials/prefabs/data and existing nav assets byte-identical. Let Unity produce new metas and register exact census. Candidate fourth remains proposed until task3; correct current14D outputs in place only under generator's scoped repair path, no duplicates/backups/deletions.</action>
<acceptance_criteria>Derived region scenes/nav import without missing refs; original hashes and first3 transforms unchanged.</acceptance_criteria>
<verify><automated>&amp; Docs/Evidence/Phase14D/run.ps1 -Method FourRegionSetup.GenerateRegions -Label regions-generate-01 -Quit -NoCapture; python Docs/Evidence/Phase14D/verify.py preserve</automated></verify>
<done>Two new regions/nav assets exist with unique metas; no claim yet that corridor works.</done>
</task>
<task type="auto">
<name>Task3: Generate bootstrap/connector, validate live and prove safe rerun</name>
<files>Assets/_Project/World14D/FourRegions.unity, Assets/_Project/World14D/SanctumPassageNav.asset, Assets/_Project/Editor/FourRegionSetup.cs, Assets/_Project/Editor/FourRegionChecks.World.cs</files>
<read_first>Assets/_Project/Editor/FourRegionSetup.cs; Assets/_Project/Editor/FourRegionChecks.World.cs</read_first>
<action>Expose GenerateBootstrap and finish new bootstrap/corridor with measured links/seal/owner refs. Run Validate then real RunWorld. If live candidate fails, diagnose floor/collision/nav/root registration/thresholds; adjust only current14D connector/fourth geometry and corresponding consistent generation contract, preserving first3 roots and all original content. If fourth-root adjustment requires its region/nav outputs, treat that as task2 repair and rerun task2 validation before continuing. Never weaken movement/ground/camera assertions to turn a failure green. Record final measured root/portals/slope/links/hysteresis, rejected candidate runs and rationale. Validate completed generator rerun does not write scene/nav bytes or create duplicate outputs. Run full forward/reverse trace again after any geometry change. Persist compact scene/runtime metrics, no screenshot/video output and no60FPS/build claim per D-07/D-08.</action>
<acceptance_criteria>RunWorld actual exit0/HOLLOW_14D_WORLD_OK, all route/spatial assertions pass, generator rerun byte-identical; final geometry documented as tested rather than assumed.</acceptance_criteria>
<verify><automated>&amp; Docs/Evidence/Phase14D/run.ps1 -Method FourRegionSetup.GenerateBootstrap -Label bootstrap-generate-01 -Quit -NoCapture; &amp; Docs/Evidence/Phase14D/run.ps1 -Method FourRegionSetup.Validate -Label geometry-validate-01 -Quit -NoCapture; &amp; Docs/Evidence/Phase14D/run.ps1 -Method FourRegionChecks.RunWorld -Label world-green-01 -NoCapture; python Docs/Evidence/Phase14D/verify.py preserve</automated></verify>
<done>Live four-region travel delivered; S12 full reload and boss/combat/timeline tests remain06.</done>
</task>
</tasks>
<threat_model>
| Boundary | Description |
|---|---|
| test driver→traversal evidence | Fixture placement can masquerade as gameplay |
| generated geometry→collision/nav | Bad transforms create inaccessible content |
| Threat ID | Category | Component | Disposition | Mitigation Plan |
|---|---|---|---|---|
| T-14D-10 | Repudiation | traversal trace | mitigate | Every-frame trace, real controls, fixture guard and source review |
| T-14D-11 | Tampering | generated geometry | mitigate | Live support/clearance/nav/walk checks, first3/original hashes immutable |
</threat_model>
<verification>New scene Validate and full RunWorld actual processes; report failed attempts and final geometry honestly.</verification>
<success_criteria>Actual continuous input route succeeds both ways without ownership replacement or scene teleport.</success_criteria>
<output>Create `.planning/phases/14d-broken-sanctum/14d-05-SUMMARY.md`; no commit.</output>
