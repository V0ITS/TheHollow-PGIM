---
phase: 14d-broken-sanctum
plan: "02"
type: execute
wave: 2
depends_on: [14d-01]
files_modified:
  - Assets/_Project/Scripts/Stage/Stage04Progress.cs
  - Assets/_Project/Scripts/Stage/Stage04WorldBinding.cs
  - Assets/_Project/Scripts/World/WorldRegion.cs
  - Assets/_Project/Editor/FourRegionLifecycleChecks.cs
autonomous: true
requirements: [14D-S01, 14D-S12, 14D-S20, 14D-S22, 14D-S26, 14D-S32]
must_haves:
  truths:
    - "Preloading Sanctum does not consume arrival, unpause, reset player or move checkpoint."
    - "World Stage04 progress/reward flags participate in the existing checkpoint transaction."
    - "Standalone Stage04 behavior remains unchanged."
  artifacts:
    - path: Assets/_Project/Scripts/Stage/Stage04WorldBinding.cs
      exports: [BindProductionWorld, EnterWorld, CaptureWorld, RestoreWorld]
      provides: "Typed Stage04 world branch"
    - path: Assets/_Project/Editor/FourRegionLifecycleChecks.cs
      exports: [Run]
      provides: "Isolated lifecycle contract tests"
  key_links:
    - from: Assets/_Project/Scripts/World/WorldRegion.cs
      to: Assets/_Project/Scripts/Stage/Stage04WorldBinding.cs
      via: "Bind type validation plus Enter/Capture/Restore dispatch"
---
<objective>Adapt Stage04 to the accepted single WorldSession, per D-03–D-05; no new save manager, HUD or reward authority.</objective>
<execution_context>@C:/Users/acer/.config/opencode/gsd-core/workflows/execute-plan.md</execution_context>
<context>
@.planning/phases/14d-broken-sanctum/14d-SOURCE-AUDIT.md
@.planning/phases/14d-broken-sanctum/14d-01-SUMMARY.md
@.planning/phases/14d-broken-sanctum/14D-RESEARCH.md
</context>
<tasks>
<task type="auto" tdd="true">
<name>Task1: Specify Stage04 lifecycle before implementing world branch</name>
<files>Assets/_Project/Editor/FourRegionLifecycleChecks.cs</files>
<read_first>Assets/_Project/Editor/WorldFoundationChecks.cs; Assets/_Project/Editor/ThreeRegionChecks.cs; Assets/_Project/Scripts/Stage/Stage04Progress.cs; Assets/_Project/Scripts/Stage/Stage03WorldBinding.cs; Assets/_Project/Scripts/World/WorldSession.cs</read_first>
<behavior>Inactive binding required; pause/player/StageTravel sentinels unchanged on preload; CanProgress false noncurrent/restoring/dead/paused; stage flags roundtrip without boss reset; world completion never freezes; restart delegates existing transaction; legacy branch retained.</behavior>
<action>Create existing custom Editor/PlayLoop-style Run harness, bounded watchdog, log error trap and real exit. Build isolated temporary in-memory scene fixtures from legacy Stage04 opened read-only; never save it. Test absent APIs via reflective assertions where necessary so initial RED is behavioral rather than a compile failure. Full player sentinel inventory is research R05: HP/RPG/all slots/equip/memory/energy/cooldown/input/checkpoint/pose/invulnerability/pending travel. Declare fixtures S, not traversal. Initial Run must fail on missing binding and preserve failure evidence. Final full four-region tests will be06; do not mark S01 or S32 globally passed from these fixtures.</action>
<acceptance_criteria>Test fails for real missing lifecycle behavior, writes scoped14D evidence and exits nonzero.</acceptance_criteria>
<verify><automated>&amp; Docs/Evidence/Phase14D/run.ps1 -Method FourRegionLifecycleChecks.Run -Label lifecycle-red-01 -NoCapture</automated></verify>
<done>Expected RED captured; compilation itself is clean.</done>
</task>
<task type="auto" tdd="true">
<name>Task2: Implement narrow lifecycle/state dispatch and prove GREEN</name>
<files>Assets/_Project/Scripts/Stage/Stage04Progress.cs, Assets/_Project/Scripts/Stage/Stage04WorldBinding.cs, Assets/_Project/Scripts/World/WorldRegion.cs, Assets/_Project/Editor/FourRegionLifecycleChecks.cs</files>
<read_first>Assets/_Project/Scripts/Stage/Stage03Progress.cs; Assets/_Project/Scripts/Stage/Stage04Sword.cs; Assets/_Project/Scripts/Stage/Stage04Zone.cs; Assets/_Project/Scripts/World/WorldRegion.cs; Assets/_Project/Scripts/Player/PlayerRespawn.cs</read_first>
<behavior>Capture/restore defeat,sword,completion,gate consistently; restore cannot award EXP or reset restored boss; legacy death subscriptions only in standalone; boss subscriptions balanced in both.</behavior>
<action>Make Stage04Progress partial; add worldRegion, BindProductionWorld(WorldRegion,PlayerCombat) requiring inactive hierarchy, EnterWorld(bool), CaptureWorld(RegionState), RestoreWorld(RegionState) using sanctum-prefixed flag keys. Bind shared player before Awake. Keep cached bossHealth null-safe subscriptions; always subscribe boss death/phase, but legacy respawn handlers only without world binding. World Start returns before StageTravel.Consume/entry snapshot/timeScale/checkpoint/invulnerability mutations. World CanProgress uses region.CanPlay plus alive/unpaused/incomplete; do not require legacy entry. World CompleteStage records once without time freeze; RestartStage delegates region.Session.Restart. Restore stage flags/gate only; WorldRegion remains sole boss restore dispatcher, no boss reset from Restored observers. Add Stage04 to Bind validation, Enter/Capture/Restore alongside1–3; preserve order stage→population→actors→boss and deferred PublishRestore. Keep existing reward rules/Guardian+4 and standalone branch byte-equivalent behavior per D-03/D-04. No WorldSession/PlayerRespawn redesign. Run GREEN and preservation.</action>
<acceptance_criteria>Lifecycle assertions pass; inactive preload leaves sentinels intact; no parallel managers or UI owner introduced.</acceptance_criteria>
<verify><automated>&amp; Docs/Evidence/Phase14D/run.ps1 -Method FourRegionLifecycleChecks.Run -Label lifecycle-green-01 -NoCapture; python Docs/Evidence/Phase14D/verify.py preserve</automated></verify>
<done>HOLLOW_14D_LIFECYCLE_OK with actual exit0; later boss integration and legacy regressions remain explicit work.</done>
</task>
</tasks>
<threat_model>
| Boundary | Description |
|---|---|
| inactive scene→shared player | Stage callbacks can mutate global state |
| restore→observers/reward | Reentrant callbacks could duplicate rewards |
| Threat ID | Category | Component | Disposition | Mitigation Plan |
|---|---|---|---|---|
| T-14D-04 | Tampering | Stage04 callbacks | mitigate | Inactive bind, world permission, no arrival work, full sentinels |
| T-14D-05 | Elevation of privilege | loot/restore | mitigate | CanPlay/Restoring guards, flag-only restore, existing single transaction |
</threat_model>
<verification>Actual lifecycle RED/GREEN plus protected-hash check; legacy stage checks run07.</verification>
<success_criteria>Typed lifecycle/state adapter implemented without changing checkpoint policy.</success_criteria>
<output>Create `.planning/phases/14d-broken-sanctum/14d-02-SUMMARY.md`; no commit.</output>
