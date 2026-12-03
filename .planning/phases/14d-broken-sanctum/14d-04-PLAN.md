---
phase: 14d-broken-sanctum
plan: "04"
type: execute
wave: 4
depends_on: [14d-03]
files_modified:
  - Assets/_Project/Scripts/World/FourRegionWorld.cs
  - Assets/_Project/Scripts/World/SanctumNavigationLinks.cs
  - Assets/_Project/Editor/FourRegionSetup.cs
  - Assets/_Project/Editor/FourRegionChecks.cs
autonomous: true
requirements: [14D-S01, 14D-S04, 14D-S05, 14D-S06, 14D-S09, 14D-S10, 14D-S13]
must_haves:
  truths:
    - "New coordinator loads four regions with one existing owner set and no fifth-region continuation."
    - "Generator cannot overwrite any original scene or NavMesh asset."
    - "Fourth placement is geometry-derived and still provisional until live walking/nav tests."
  artifacts:
    - path: Assets/_Project/Scripts/World/FourRegionWorld.cs
      exports: [Ready, Session, First, Second, Third, Fourth, ReloadArchive, ReloadSanctum]
      provides: "Four-region additive lifecycle/crossing/environment coordinator"
    - path: Assets/_Project/Editor/FourRegionSetup.cs
      exports: [Generate, GenerateRegions, GenerateBootstrap, Validate]
      provides: "Safe derivative scene/nav generation and no-write rerun validation"
    - path: Assets/_Project/Scripts/World/SanctumNavigationLinks.cs
      provides: "Two bidirectional seam links with balanced registration/removal"
  key_links:
    - from: Assets/_Project/Scripts/World/FourRegionWorld.cs
      to: Assets/_Project/Scripts/World/SanctumProductionRegion.cs
      via: "Inactive Load→Bind→ActivateAndRegister, crossing calls Enter"
    - from: Assets/_Project/Editor/FourRegionSetup.cs
      to: Assets/_Project/Scripts/AI/EncounterNavigation.cs
      via: "Local-space bake plus exactly one transform registration"
---
<objective>Build coordinator and safe generator per D-01/D-02/D-04/D-05. New scene generation/live acceptance is05; do not overwrite old assets while implementing tooling.</objective>
<execution_context>@C:/Users/acer/.config/opencode/gsd-core/workflows/execute-plan.md</execution_context>
<context>
@.planning/phases/14d-broken-sanctum/14d-SOURCE-AUDIT.md
@.planning/phases/14d-broken-sanctum/14d-03-SUMMARY.md
@Docs/Evidence/Phase14D/initial-scene-audit.tsv
</context>
<tasks>
<task type="auto" tdd="true">
<name>Task1: Coordinator and link lifecycle with explicit contracts</name>
<files>Assets/_Project/Scripts/World/FourRegionWorld.cs, Assets/_Project/Scripts/World/SanctumNavigationLinks.cs, Assets/_Project/Editor/FourRegionChecks.cs</files>
<read_first>Assets/_Project/Scripts/World/ThreeRegionWorld.cs; Assets/_Project/Scripts/World/ArchiveNavigationLinks.cs; Assets/_Project/Scripts/UI/Stage01HUD.cs; Assets/_Project/Scripts/UI/Stage01HUD.DarkFantasy.cs; Assets/_Project/Scripts/Stage/StageTravel.cs</read_first>
<behavior>Only one coordinator/session; preload does not Enter; third seal opens on actual Archive completion; controlled unload obeys session guards; disabled links removed, reenabled registered once.</behavior>
<action>Create FourRegionChecks partial custom harness with RunContracts EditMode validation, future Run/RunWorld/RunLifecycle/RunBoss/RunTimeline dispatch and bounded error-trapping PlayLoop contract; do not emit success for unimplemented modes. Test coordinator/link contract before implementation. FourRegionWorld reuses FirstConnectionWorld.FirstPath and ThreeRegionWorld.SecondPath, uses new World14D ArchiveThroughRegion/SanctumRegion paths, keeps4 resident roots and metrics arrays4, one shared bootstrap player/camera/HUD/sun and one WorldSession. Expose First/Second ProductionRegion, Third ArchiveProductionRegion, Fourth SanctumProductionRegion. Preserve first two crossings, add serialized geometry-derived third thresholds with hysteresis and sanctumLock. Use current-region transitions and progression gates, no player positioning or Single travel. Blend third ambient/sun continuously. Expose guarded ReloadArchive/ReloadSanctum that await unload completion and restore readiness correctly on rejection. Link class follows ArchiveNavigationLinks with two bidirectional seam links and matching remove lifecycle. HUD already BindWorld/PresentedBoss-aware; preserve its source and prevent any world continuation caller into StageTravel, rather than adding another HUD. Final endcap remains physical boundary.</action>
<acceptance_criteria>Contract tests reject invalid/missing references; coordinator owns no duplicate player/input/HUD; only additive region load paths.</acceptance_criteria>
<verify><automated>&amp; Docs/Evidence/Phase14D/run.ps1 -Method FourRegionChecks.RunContracts -Label coordinator-contract-01 -Quit -NoCapture</automated></verify>
<done>Contracts compile/pass; gameplay modes explicitly pending until05/06 implement their assertions.</done>
</task>
<task type="auto" tdd="true">
<name>Task2: Implement derivation from measured portals, with overwrite guards</name>
<files>Assets/_Project/Editor/FourRegionSetup.cs, Assets/_Project/Editor/FourRegionChecks.cs</files>
<read_first>Assets/_Project/Editor/ThreeRegionSetup.cs; Assets/_Project/Editor/SanctumWorldAudit.cs; Docs/Evidence/Phase14D/initial-scene-audit.tsv; Assets/_Project/Scripts/Enemies/DungeonPopulation.cs</read_first>
<behavior>Preflight all output paths before writing; originals never saved; original18scene hashes stable; completed rerun only validates/does not alter bytes; partial recovery never resets authored modifications.</behavior>
<action>Implement Generate/GenerateRegions/GenerateBootstrap/Validate using new World14D paths only. Generate orchestrates the two generation stages; both stages independently preflight all outputs and support read-only validation of completed outputs. Derive ArchiveThrough by saving a new copy of World14C/ArchiveRegion before changes; remove exactly measured endcap(12,-6,288), retain puzzle/content and root(12,-6,190). Derive Sanctum from original Stage04 by SaveScene(new path) first, remove shared player/camera/HUD/directional-owner objects only in derivative, retain all local refs/content/reward/arena/endcap, inactive root with WorldRegion+SanctumProductionRegion, open only center entrance local(0,0,-2). Set unique resident IDs, translate resident absolute homes and arenaBoundary once, not patrolOffset. Preserve boss serialized arena fields for adapter translation once.

Derive bootstrap from ThreeRegions, save new destination before replacing only coordinator; retain two earlier corridors/links and ownership refs, add new third passage/seal. Candidate root(12,-8,310), portals(12,-6,288)→(12,-8,308),20m/-2m width4.6 follows measured portal arithmetic, not assumed stage length. Parameterize candidate placement/links/thresholds as one consistent geometry contract; final acceptance05 may change only fourth/third connector. New nav assets ArchiveThroughNav, SanctumNav, SanctumPassageNav bake local coordinates before translated registration; same agent settings .5/1.8/.15/.05 and gate exclusion. Final Sanctum localz58 stays shut. Provide read-only Validate for references/bounds/guids/no missing scripts/single ownership/first3 roots and rerun byte equality. Reject existing output collisions unless validated current14D partial output is explicitly resumed; no duplicate/version assets, deletes or editing originals.</action>
<acceptance_criteria>Generation code has exact outputs/guarded resume and reproducible portal math; original scenes/assets/settings remain unchanged.</acceptance_criteria>
<verify><automated>&amp; Docs/Evidence/Phase14D/run.ps1 -Method FourRegionChecks.RunContracts -Label generator-contract-01 -Quit -NoCapture; python Docs/Evidence/Phase14D/verify.py preserve</automated></verify>
<done>Generator ready; actual generation/geometry/walk proof belongs05.</done>
</task>
</tasks>
<threat_model>
| Boundary | Description |
|---|---|
| generator→authored assets | Scene derivation may overwrite originals |
| boundary position→region permission | Incorrect seal/hysteresis may activate wrong region |
| Threat ID | Category | Component | Disposition | Mitigation Plan |
|---|---|---|---|---|
| T-14D-08 | Tampering | FourRegionSetup | mitigate | New destinations first, all-path preflight, read-only rerun, baseline hashes |
| T-14D-09 | Elevation of privilege | FourRegionWorld | mitigate | Ready/current/progression guards, hysteresis, closed final endcap |
</threat_model>
<verification>Contract process actual exit0 plus preservation; do not count arithmetic as spatial acceptance.</verification>
<success_criteria>Safe new-world tooling ready without changing first3 regions or legacy scenes.</success_criteria>
<output>Create `.planning/phases/14d-broken-sanctum/14d-04-SUMMARY.md`; no commit.</output>
