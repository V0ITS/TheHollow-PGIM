---
phase: 14d-broken-sanctum
plan: "03"
type: execute
wave: 3
depends_on: [14d-02]
files_modified:
  - Assets/_Project/Scripts/Enemies/LastWarden.cs
  - Assets/_Project/Scripts/World/SanctumProductionRegion.cs
  - Assets/_Project/Editor/FourRegionLifecycleChecks.cs
autonomous: true
requirements: [14D-S01, 14D-S12, 14D-S14, 14D-S19, 14D-S21, 14D-S25]
must_haves:
  truths:
    - "Warden engages only with world permission and correct translated bounds."
    - "Inactive Sanctum binds the one shared player before Awake caches spawn."
    - "Boss rewards use stable sanctum/boss.last-warden identity across instances."
  artifacts:
    - path: Assets/_Project/Scripts/World/SanctumProductionRegion.cs
      exports: [Bind, ActivateAndRegister]
      provides: "Typed region adapter with boss registry and resident identities"
    - path: Assets/_Project/Scripts/Enemies/LastWarden.cs
      exports: [BindWorld, RestoreWorldDefeat]
      provides: "Nullable world permission and target/absolute-arena binding on existing FSM"
  key_links:
    - from: Assets/_Project/Scripts/World/SanctumProductionRegion.cs
      to: Assets/_Project/Scripts/Enemies/LastWarden.cs
      via: "BindWorld before root activation; RegisterBoss only, never RegisterActor for Warden"
    - from: Assets/_Project/Scripts/World/SanctumProductionRegion.cs
      to: Assets/_Project/Scripts/RPG/EnemyExperienceReward.cs
      via: "BindWorld(sharedRpg, sanctum, boss.last-warden)"
---
<objective>Make the existing boss safe in an additive current-region lifecycle, per D-03–D-05. Do not create another FSM or change legacy Stage05 behavior.</objective>
<execution_context>@C:/Users/acer/.config/opencode/gsd-core/workflows/execute-plan.md</execution_context>
<context>
@.planning/phases/14d-broken-sanctum/14d-SOURCE-AUDIT.md
@.planning/phases/14d-broken-sanctum/14d-02-SUMMARY.md
@.planning/phases/14d-broken-sanctum/14D-RESEARCH.md
</context>
<tasks>
<task type="auto" tdd="true">
<name>Task1: World-bind existing Warden and cancel unauthorized activity</name>
<files>Assets/_Project/Scripts/Enemies/LastWarden.cs, Assets/_Project/Editor/FourRegionLifecycleChecks.cs</files>
<read_first>Assets/_Project/Scripts/Enemies/LastWarden.cs; Assets/_Project/Scripts/Enemies/EnemyBrain.cs; Assets/_Project/Editor/Stage04Checks.cs; Assets/_Project/Scripts/World/WorldRegion.cs</read_first>
<behavior>Current inactive/paused/restoring/noncurrent region cannot engage/hit; departing windup clears pending hit/telegraph/path; dead restore never revives/awards; legacy unbound boss behaves identically.</behavior>
<action>Extend lifecycle tests first to fail on missing boss binding/permission. Add BindWorld(WorldRegion region, Health sharedTarget, Vector2 absoluteArenaMin, Vector2 absoluteArenaMax), valid only inactive/unbound; reject invalid extents. The adapter computes absolute bounds from authored local bounds plus region offset once; boss consumes absolute values, not another offset. Preserve serialized strike/HP/DEF/phase/pattern/speed values. Awake captures relocated spawn. Check worldRegion.CanPlay before engagement and actual hit resolution; noncurrent/deactivation quiesces active encounter once, clearing hit, telegraph/path and resetting an undefeated fight without defeat events or rewards. Do not continually heal/reset every frame or revive dead boss. Keep unbound legacy branch. Preserve worldStateRestored guard so Start cannot undo restored death. Safe unsubscribe/teardown guards; any stop/reset-path ordering fix must be narrowly world-scoped and justified by a reproduced runtime issue, not global Stage05 rebalance.</action>
<acceptance_criteria>Translated bounds/current-region fixtures pass; leaving windup causes no ghost attack; unchanged standalone branch compiles.</acceptance_criteria>
<verify><automated>&amp; Docs/Evidence/Phase14D/run.ps1 -Method FourRegionLifecycleChecks.Run -Label boss-binding-01 -NoCapture</automated></verify>
<done>Lifecycle log distinguishes RED/repaired runs and proves boss permission without altering authored balance.</done>
</task>
<task type="auto" tdd="true">
<name>Task2: Wire Sanctum adapter, stable boss reward and residents</name>
<files>Assets/_Project/Scripts/World/SanctumProductionRegion.cs, Assets/_Project/Editor/FourRegionLifecycleChecks.cs</files>
<read_first>Assets/_Project/Scripts/World/ArchiveProductionRegion.cs; Assets/_Project/Scripts/Enemies/DungeonPopulation.cs; Assets/_Project/Scripts/RPG/EnemyExperienceReward.cs; Assets/_Project/Scripts/RPG/PlayerRpg.cs; Assets/_Project/Scripts/AI/EncounterNavigation.cs</read_first>
<behavior>Bind on active hierarchy fails; exactly one boss registration/reward identity; actor registry excludes boss; repeated registration fails; before/after activation sentinels intact.</behavior>
<action>Implement Region property, ambient/directionalColor/intensity, Bind(WorldSession), ActivateAndRegister(WorldSession) matching Archive adapter. Bind region key sanctum and Stage04 first, checkpoints by exact names SanctumEntranceCheckpoint/WardenApproachCheckpoint, boss only with boss.last-warden, then stable reward identity sanctum/boss.last-warden. Supply shared Health and translated arena extents before activation. Ordinary authored EnemyBrain actors have unique stable IDs and world bounds; bind DungeonPopulation, two CorruptedKnight residents and any Memory pickups with shared owners. Keep relative patrol offsets unchanged; generator04 owns serialized resident position/boundary translation, adapter must not add it again. Sequence root active→session.Register→Region.Activate, never Enter/checkpoint commit during preload. Extend lifecycle fixtures for restored-dead Start, one reward ledger, balanced enable/disable and boss-first destruction; full actual reload is06.</action>
<acceptance_criteria>Typed bind works inactive; no duplicated boss restoration/reward subscriptions; all sentinel checks still pass.</acceptance_criteria>
<verify><automated>&amp; Docs/Evidence/Phase14D/run.ps1 -Method FourRegionLifecycleChecks.Run -Label sanctum-adapter-01 -NoCapture; python Docs/Evidence/Phase14D/verify.py preserve</automated></verify>
<done>Adapter ready for scene generation, using one session/player/HUD and existing RPG ledger.</done>
</task>
</tasks>
<threat_model>
| Boundary | Description |
|---|---|
| region activation→boss attack | Loaded content is not permission to deal damage |
| new scene instance→EXP ledger | Instance identity must not grant duplicate reward |
| Threat ID | Category | Component | Disposition | Mitigation Plan |
|---|---|---|---|---|
| T-14D-06 | Elevation of privilege | LastWarden | mitigate | Current/active/restoring guards at engagement/hit and quiescence tests |
| T-14D-07 | Tampering | boss registration | mitigate | Stable ID, boss-only registry, restore suppresses death replay |
</threat_model>
<verification>Actual lifecycle process exit/marker, no protected-file mismatch; later06 exercises full production scenes.</verification>
<success_criteria>Existing Warden FSM and reward authority safely bound to Sanctum.</success_criteria>
<output>Create `.planning/phases/14d-broken-sanctum/14d-03-SUMMARY.md`; no commit.</output>
