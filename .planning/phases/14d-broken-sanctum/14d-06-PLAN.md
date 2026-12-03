---
phase: 14d-broken-sanctum
plan: "06"
type: execute
wave: 6
depends_on: [14d-05]
files_modified:
  - Assets/_Project/Editor/FourRegionChecks.cs
  - Assets/_Project/Editor/FourRegionChecks.Boss.cs
  - Assets/_Project/Editor/FourRegionChecks.Timeline.cs
autonomous: true
requirements: [14D-S12, 14D-S13, 14D-S14, 14D-S15, 14D-S16, 14D-S17, 14D-S18, 14D-S19, 14D-S20, 14D-S21, 14D-S22, 14D-S23, 14D-S24, 14D-S25, 14D-S26, 14D-S27, 14D-S28, 14D-S29, 14D-S30, 14D-S31, 14D-S32]
must_haves:
  truths:
    - "Existing two-phase Warden can be fought/defeated with unchanged combat and Guardian+4 reward."
    - "Precommit defeat/loot rolls back together; postcommit defeat/loot persists together."
    - "Actual reloads preserve stable identity without duplicate rewards or subscriptions."
  artifacts:
    - path: Assets/_Project/Editor/FourRegionChecks.Boss.cs
      provides: "S14–18/21–25/27–31 real boss/reward/UI/combat assertions"
    - path: Assets/_Project/Editor/FourRegionChecks.Timeline.cs
      provides: "S12/19–20/26/32 atomic checkpoint/reload/unload/observer tests"
  key_links:
    - from: Assets/_Project/Editor/FourRegionChecks.Timeline.cs
      to: Assets/_Project/Scripts/World/WorldSession.cs
      via: "Commit different checkpoint, Restart, Unload and real coordinator reloads"
    - from: Assets/_Project/Editor/FourRegionChecks.Boss.cs
      to: Assets/_Project/Scripts/UI/Stage01HUD.DarkFantasy.cs
      via: "Existing PresentedBoss/BossVisible and RPG/status presentation contract"
---
<objective>Prove boss, reward, combat and coherent world timeline end-to-end per D-03/D-04/D-08. Fixtures are isolated from closed traversal trace; preserve exact production mechanics.</objective>
<execution_context>@C:/Users/acer/.config/opencode/gsd-core/workflows/execute-plan.md</execution_context>
<context>
@.planning/phases/14d-broken-sanctum/14d-SOURCE-AUDIT.md
@.planning/phases/14d-broken-sanctum/14d-05-SUMMARY.md
@.planning/phases/14d-broken-sanctum/14D-RESEARCH.md
</context>
<tasks>
<task type="auto" tdd="true">
<name>Task1: Real boss/combat/loot/UI assertions in translated production Sanctum</name>
<files>Assets/_Project/Editor/FourRegionChecks.Boss.cs, Assets/_Project/Editor/FourRegionChecks.cs</files>
<read_first>Assets/_Project/Editor/Stage04Checks.cs; Assets/_Project/Editor/AttackParryChecks.cs; Assets/_Project/Editor/DarkUIChecks.cs; Assets/_Project/Scripts/Enemies/LastWarden.cs; Assets/_Project/Scripts/Stage/Stage04Sword.cs</read_first>
<behavior>All S14–18/21–25/27–31 cases in SOURCE-AUDIT including exact patterns/timings/damage, UI visibility and interaction eligibility.</behavior>
<action>Implement RunBoss using world bootstrap and separate labelled B/S fixtures, never reuse fixture placement as traversal proof. Translate all legacy test coordinates by actual accepted fourth transform; assert absolute bounds. Verify HP240/DEF2, speed2.4, Trial0/1/2 and LastStand0/1/0/2, threshold.5, pause1.5 and each strike's existing power/range/arc/windup/recovery from audit. Exercise activation/retreat/no chip, real Slash/Sweep keyboardF/virtualDS4L1 (+25/stagger), Judgment rejecting parry, dodge, LOS walls both ways, extra player/boss colliders, basic/heavy/combo/Echo damage/cost50/cooldown4 and basic-only defeat (no injected boss damage in that defeat fixture). Threshold injection allowed only separately labelled threshold fixture. Real input covers actual action paths; test placement allowed only after trace closes. Include four weapons RustySword/GuardianBlade/Greatsword/BattleAxe recovery cancel and100ms buffer safety against actual encounter with .20/.25/1 unchanged; preserve attack/startup/active/Echo/dodge/stun/death rejection and no replay after pause/reset/disable.

Defeat asserts dead FSM/agent/colliders/telegraph/postdeath hits, gate/revelation/EXP25 once. E and Square separately acquire item only after defeat; full inventory remains collectible, retry correct slot, repeated pickup/equip no duplicate/no stacking, actual Guardian+4 damage and completion requires defeat+loot+gate. Assert one HUD instance and name/HP/phase/visibility on pause/inventory/death/defeat/reentry, all RPG slot/journal/status values. World completion keeps time1, no Continue/noStage5. Fail on any unexpected error. A failure reveals implementation work, not permission to weaken assertions or rebalance; fix through owning02/03/04 task and rerun impacted suites before07 freeze.</action>
<acceptance_criteria>RunBoss real exit0/HOLLOW_14D_BOSS_OK; full required assertions, no token-injection substitute for actual parry or direct damage substitute for basic-only victory.</acceptance_criteria>
<verify><automated>&amp; Docs/Evidence/Phase14D/run.ps1 -Method FourRegionChecks.RunBoss -Label boss-final-01 -NoCapture</automated></verify>
<done>Combat/reward/UI evidence individually identified; not yet final38-pass claim.</done>
</task>
<task type="auto" tdd="true">
<name>Task2: Atomic two-timeline rollback and actual unload/reload safety</name>
<files>Assets/_Project/Editor/FourRegionChecks.Timeline.cs, Assets/_Project/Editor/FourRegionChecks.cs</files>
<read_first>Assets/_Project/Scripts/World/WorldSession.cs; Assets/_Project/Scripts/World/WorldRegion.cs; Assets/_Project/Scripts/Stage/StageTravel.cs (contains PlayerStageSnapshot); Assets/_Project/Editor/WorldFoundationChecks.cs; Assets/_Project/Editor/ThreeRegionChecks.cs</read_first>
<behavior>Before victory commit rollback restores boss/loot/gate/inventory/equip/EXP together; after different-checkpoint commit all persist; callbacks never observe mixed timeline or farm reward.</behavior>
<action>Implement RunTimeline/RunLifecycle. Commit existing approach checkpoint before fight; defeat+loot then death/Restart must restore alive full-health phase1 boss, closed gate, uncollected available-after-next-victory item, exact prior inventory/equip/EXP/memory/energy/cooldown and all4 regional flags. Prove rolled-back rewards can be earned once again. Then win/loot/equip, deliberately enter DIFFERENT existing checkpoint (entry or earlier region) and commit; revisiting same active approach must NOT silently commit. Death/Restart now retains defeated/gate/item/equip/EXP once, including restart invoked from earlier region and newly discovered state rollback. Never add hidden autosave or boss-only retention.

Capture full paused sentinels before two real Sanctum unload/reloads (new instances, await unload complete), both alive/untaken and defeated/collected timelines; check Start does not revive, ledger dedup, registered nav/links recreated without duplicates, population IDs/defeat/EXP/patrol retained, CorruptedKnights remain outside arena. Test current/pinned/engaged/projectile unload rejection, deactivation quiescence, missing/ungrounded checkpoint Restart rejection without fallback position change. Check enabled/disabled subscriptions, boss-first teardown, deferred Health/Memory/region observers see one coherent state and cannot reenter reward/restore. Include input suppression across lifecycle; clear test sentinels safely. Record actual loads/instance IDs; setting flags without scene unload is not reload proof.</action>
<acceptance_criteria>Both checkpoint timelines pass, exact snapshots agree across four regions and two actual Sanctum reloads; no orphan nav/event/reward.</acceptance_criteria>
<verify><automated>&amp; Docs/Evidence/Phase14D/run.ps1 -Method FourRegionChecks.RunTimeline -Label timeline-final-01 -NoCapture; &amp; Docs/Evidence/Phase14D/run.ps1 -Method FourRegionChecks.RunLifecycle -Label lifecycle-world-final-01 -NoCapture</automated></verify>
<done>HOLLOW_14D_TIMELINE_OK and lifecycle marker with actual exits0; ground/unload rejection and coherent observer checks evidenced.</done>
</task>
<task type="auto">
<name>Task3: Run unified route-before-fixtures suite</name>
<files>Assets/_Project/Editor/FourRegionChecks.cs</files>
<read_first>Assets/_Project/Editor/FourRegionChecks.World.cs; Assets/_Project/Editor/FourRegionChecks.Boss.cs; Assets/_Project/Editor/FourRegionChecks.Timeline.cs</read_first>
<action>Wire Run to full uninterrupted World route first, close trace explicitly, then all isolated boss/timeline/lifecycle checks. Restore fixture inputs/settings and avoid leaked invulnerability or disabled actors contaminating subsequent assertions. Validate canonical IDs01–32 all have executed assertions, and gate subitems R01–38 crosswalk not silently skipped. Emit HOLLOW_14D_RUNTIME_GATES_OK only after all in-process cases succeed; global ten-gate/final marker awaits regressions/preservation/GDD07–08. Record cold process time, simulated delta and actual memory/load metrics separately; do not call them hardware latency or60FPS.</action>
<acceptance_criteria>Unified real run passes trace before fixture sections, all01–32 evidence present and no unexpected errors.</acceptance_criteria>
<verify><automated>&amp; Docs/Evidence/Phase14D/run.ps1 -Method FourRegionChecks.Run -Label four-region-full-01 -NoCapture; python Docs/Evidence/Phase14D/verify.py preserve</automated></verify>
<done>Full14D gameplay suite passes on current source, awaiting frozen-source rerun/regressions07.</done>
</task>
</tasks>
<threat_model>
| Boundary | Description |
|---|---|
| checkpoint transaction→reward observers | Mixed timeline can duplicate loot or EXP |
| fixture→acceptance | Seeded state must not replace real combat/travel proof |
| Threat ID | Category | Component | Disposition | Mitigation Plan |
|---|---|---|---|---|
| T-14D-12 | Tampering | restore/rewards | mitigate | Pre/post-commit and reentrant observer assertions, stable ledger/new-instance tests |
| T-14D-13 | Repudiation | fixtures | mitigate | Explicit T/S/B sections, actual control/attack assertions, IDs and real load counters |
</threat_model>
<verification>RunBoss, RunTimeline, RunLifecycle and unified Run, all actual processes and full logs.</verification>
<success_criteria>Gameplay01–32 proven without breaking input/balance/legacy ownership or checkpoint semantics.</success_criteria>
<output>Create `.planning/phases/14d-broken-sanctum/14d-06-SUMMARY.md`; no commit.</output>
