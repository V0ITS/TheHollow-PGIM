# Phase14D: Broken Sanctum / Four Regions — Research

**Researched:** 2026-10-30. **Domain:** existing Unity additive-world lifecycle, spatial connection, boss/reward rollback. **Confidence:** MEDIUM overall; local observations directly audited, proposed connector pending PlayMode. [VERIFIED: Docs/Evidence/Phase14D/initial-scene-audit-result.json] [ASSUMED: A1 connector acceptance]

<user_constraints>
## User Constraints (from CONTEXT.md)

### Locked Decisions

- Implement four connected regions ONLY: Forsaken Gate ↔ Drowned Halls ↔ Forgotten Archive ↔ Broken Sanctum. STOP after14D; no14E/F, final-boss integration or new ending work.
- Perform an actual initial audit BEFORE implementation. Preserve the first three placements `(0,0,0)`, `(0,-4,84)`, `(12,-6,190)`; derive the fourth placement from actual geometry, not a guessed stage length.
- Reuse existing two-phase Last Warden balance and GuardianBlade +4. Preserve parry `.20/.25/1` seconds and the existing `.1` second recovery-edge buffer; no input, combat, animation or reward rebalance.
- Use one persistent player/input/camera/listener/HUD/session owner set. Preserve existing legacy scene behavior and accepted14A/B/C and15A/B functionality.
- Prefer a new `Assets/_Project/World14D/FourRegions.unity`; derive an Archive-through region and a Sanctum region with explicit typed adapters. Do not save or overwrite original scenes.
- Capture fresh compact preservation hashes BEFORE edits across Assets, Packages, ProjectSettings, Docs, .planning and root user files, including both GDD PDFs and editable GDD. Do not hash Library caches. Do not overwrite historical15B evidence.
- No clone, backup/archive, external phase folder, deletion, process kill or lock cleanup. Compact evidence may live in `Docs/Evidence/Phase14D`. Check actual Editor processes before every Unity run, distinguishing Hub's `unity.exe serve`.
- Prove full forward/reverse traversal using actual movement input, not transform assignment. Label isolated combat/state fixtures separately. Keep ten gates and38 scenarios explicitly traceable.
- Run actual regressions14A/B/C,15A/B,Combat,EnemyParry and13A.1 integrated legacy; record real process exits and required markers. Reuse scoped no-capture flags without weakening gameplay/pose assertions.
- This research task may add a lightweight read-only Editor scene-audit script after the snapshot. No runtime/scene implementation in this task. Initial report must remain pending implementation; parent owns final GDD synchronization/export and completion reporting.

### the agent's Discretion

- Derive the proposed Sanctum transform, corridor dimensions and boundary hysteresis from audited portal geometry; final collision/NavMesh/walking validation must confirm them.
- Choose narrow adapter/test structure and staged implementation plan using existing code analogs; avoid generic-framework refactoring.
- Normalize the supplied ten-gate/38-scenario requirement into a traceability checklist. The assignment did not supply the original named38-item list; report this limitation rather than claim exact transcription.

### Deferred Ideas

- Region5/Heart of the Hollow, The Unremembered integration,14E/F, new endings, full five-region world and final-boss changes.
- Automatic distance streaming, disk saves, new packages/assets, new boss balance, broad UI/animation refactors, cleanup and Windows performance/build acceptance claims.
- Manual artistic/control-feel/physical DS4 acceptance remains pending; automated virtual input is not a substitute.

Provenance for the verbatim constraints above: [VERIFIED: 14D-CONTEXT.md; parent assignment].
</user_constraints>

## Summary

The actual baseline is ThreeRegions with separate inactive production-derived roots, typed bind before activation, one WorldSession, regional stable IDs and checkpoint-wide snapshot rollback. Stage04 remains legacy: its Start consumes arrival, unpauses and changes checkpoint; completion freezes time; its boss has no current-region gate or typed world target/arena binding. Integrating the original Stage04 directly would violate the accepted preload contract. Extend the narrow Stage03 adapter pattern, not the entire architecture. [VERIFIED: Scripts/World/ThreeRegionWorld.cs:26–38; Scripts/Stage/Stage03WorldBinding.cs; Scripts/Stage/Stage04Progress.cs:34–72; Scripts/Enemies/LastWarden.cs]

The read-only actual Unity scene audit exited0 at22:08:55+07:00 after the fresh4,973-file SHA256 baseline. Five scenes reported no missing scripts and `dirty=False`; original geometry and current boss serialized data were inspected in Editor, not inferred solely from generators. Only generated Editor csproj changed among baseline files after that run. No gameplay/scenes implemented and no14D gameplay gates passed. [VERIFIED: Docs/Evidence/Phase14D/baseline.json; initial-scene-audit.tsv; initial-scene-audit-result.json; initial-preservation.json]

**Primary recommendation:** add Stage04 world binding, a world-gated LastWarden and explicit SanctumProductionRegion; derive ArchiveThrough/Sanctum/FourRegions without overwriting accepted scenes; retain checkpoint timeline semantics and prove both pre-/post-reward rollback. [VERIFIED: existing Stage03/WorldRegion/WorldSession analogs; parent scope]

## Architectural Responsibility Map

Proposed responsibilities follow the existing single-owner boundaries. These are plan directives, not claims of implemented14D. [VERIFIED: ThreeRegionWorld.cs; WorldSession.cs; Stage01HUD.DarkFantasy.cs]

| Capability | Primary tier | Secondary tier | Rationale/source |
|---|---|---|---|
| Additive load, crossing, ambient/seals | Persistent Unity bootstrap | Region adapter | ThreeRegionWorld owns coordinator, not HUD |
| Player/input/camera/listener/HUD | Persistent Unity objects | Existing controllers/presentation | Reuse original owner identity throughout route |
| Checkpoint/player+region timeline | WorldSession memory | RegionState/PlayerStageSnapshot | Single atomic restart, pin and stable handles |
| Sanctum flags/gate/reward | Stage04Progress world binding | WorldRegion | Stage status remains shared UI contract |
| Boss combat/phase | Existing LastWarden FSM | Health/Stagger/IncomingHitResolver | No second FSM; adapter supplies target/bounds/current-region permission |
| EXP dedup | PlayerRpg stable ledger | EnemyExperienceReward | Identity `sanctum/boss.last-warden`, independent of Health instance |
| Navigation | Local baked assets + EncounterNavigation | Two connector links | One translation, registration removed on disable |
| Validation/evidence | Editor check harness + Python/PowerShell | Read-only manifests | Process exits/markers/hashes, no screenshots needed for logic |

## Project Constraints (from AGENTS.md)

- After each new work item review/synchronize GDD with actual results and review date/status; if no design change say so, no invented features. [VERIFIED: AGENTS.md:3]
- User deliverable is root `Game-Design-Document-The-Hollow-Below.pdf`; editable existing source is `Docs/GAME_DESIGN_DOCUMENT.md`. [VERIFIED: AGENTS.md:4]
- Flowchart must be an image with boxes/decisions/labeled arrows, embedded in PDF and available at `Docs/GDD_FLOWCHART.png`; no ASCII flowchart. [VERIFIED: AGENTS.md:5]
- Run `python Docs/build_gdd.py` after source synchronization; update generator diagram when flow changes; inspect PDF page count/text/images. Do not launch Unity for documentation-only changes. Parent owns this final handoff step. [VERIFIED: AGENTS.md:6; assignment]
- Separate implemented/target/backlog/pending manual validation; never claim all five physically connected without verification. [VERIFIED: AGENTS.md:7]
- Reuse same output names, no version copies/screenshot archive/backups/routine external directories; original `Game-Design-Document-Template.pdf` immutable. [VERIFIED: AGENTS.md:8]
- Documentation policy does not authorize subsequent gameplay phases. No `.claude/skills`/`.agents/skills`, graph or planning config existed at discovery; validation/security defaults therefore enabled. No Git repo: do not attempt commit. [VERIFIED: AGENTS.md:9; initial shell discovery; init.phase-op output]

## Standard Stack

Keep installed versions; **no installations/upgrades** in this phase, so no npm/PyPI legitimacy gate is applicable. Unity UPM packages below are identified by the actual manifest, not invented package recommendations. Publish dates were not looked up because no package selection/update is proposed. [VERIFIED: Packages/manifest.json; ProjectSettings/ProjectVersion.txt; parent no-dependencies scope]

| Core/supporting technology | Existing version | Use/source |
|---|---|---|
| Unity Editor/C# |6000.6.4f1,revision12bfff696524|Actual successful audit and ProjectVersion.txt|
| `com.unity.render-pipelines.universal` |17.6.0|Keep existing production lighting/camera/materials; manifest|
| `com.unity.inputsystem` |1.20.0|Existing PlayerInput and queued virtual controls; manifest,ThreeRegionChecks|
| `com.unity.modules.ai` |1.0.0 built-in|NavMeshBuilder/NavMeshAgent; EncounterNavigation|
| IMGUI |engine module1.0.0|Stage01HUD + DarkFantasy partial; do not introduce Canvas/UI Toolkit|
| Python / PowerShell |Python3.11.9 / installed Windows PowerShell|SHA256, compact JSON/TSV, real process runner; shell probe|
| Test architecture |existing custom Editor/PlayLoop harness|No new test-framework package; EditorApplication.Exit/SessionState runners|

Every stack row is [VERIFIED: Packages/manifest.json; ProjectSettings/ProjectVersion.txt; actual environment probe; named source]. Alternative generic region frameworks, fresh boss controllers, whole-project clones and broad package migrations are rejected by locked reuse/preservation scope, not researched as options. [VERIFIED: 14D-CONTEXT.md]

## Architecture Patterns

### Data flow and system boundary

Follow existing processing: bootstrap loads inactive region; typed Bind connects shared owners; activation initializes component caches; WorldSession.Register applies stored state; Activate permits region entry; crossing condition checks progression and hysteresis; Enter switches status/interaction targets; gameplay updates Health/flags/stable ledger; checkpoint Commit captures player+all regions; death/restart restores that single timeline before publishing observers. Reject unsafe unload and leave region resident; permitted unload captures state and awaits completion before reload. [VERIFIED: WorldSession.cs:45–125; WorldRegion.cs:40–107; ThreeRegionWorld.cs]

No ASCII/Mermaid flowchart is added to bypass the image rule. Parent's final GDD must update its existing generated image if four-region flow becomes implemented; current GDD flow remains historical during this audit-only task. [VERIFIED: AGENTS.md; parent assignment]

### Exact implementation analogs and proposed mapping

All new paths in this table are **recommendations**, not existing outputs. Evidence/analogs are actual inspected source. [VERIFIED: glob/read inspection of Assets/_Project]

| Proposed work | Closest actual analog | Required delta |
|---|---|---|
| `Scripts/Stage/Stage04WorldBinding.cs` + partial Stage04Progress |Stage03WorldBinding:9–34;Stage03Progress:43–54,76–90|Bind inactive; Start no arrival; CanProgress checks region; capture defeat/sword/completion/gate; restart delegates session|
| Stage04 events |Stage04Progress:36–43;Stage03Progress:45–46|Always boss death/phase events, only legacy respawn events; safe cached bossHealth/null teardown; balanced subscriptions|
| `Scripts/World/SanctumProductionRegion.cs` |ArchiveProductionRegion:17–37|Stage04 typed bind; checkpoint IDs; stable boss registration + reward binding; population IDs/Memory bind|
| WorldRegion dispatch |WorldRegion:42,76,82–84,94–104|Accept Stage04; EnterWorld/CaptureWorld/RestoreWorld; don't restore boss twice|
| LastWarden world binding |EnemyBrain.BindWorld/WorldMovementAllowed;LastWarden:64–118|Set shared Health target and translated arena before activation; current-region guard; reset/quiesce on departure without rewards|
| `Scripts/World/FourRegionWorld.cs` |ThreeRegionWorld:26–79|Reuse first two scene paths; use ArchiveThrough/newSanctum;4region arrays; third seal/crossing/environment blend; controlled reload|
| `Editor/FourRegionSetup.cs` |ThreeRegionSetup:24–58,67–136|Save new paths before modifications; reject overwrite;4th region transform/bounds; correct local bakes; preserve original components/local refs|
| `World14D/FourRegions.unity` |World14C/ThreeRegions.unity|New derived bootstrap; replace only its coordinator; retain first2corridors; add Sanctum connector|
| `World14D/ArchiveThroughRegion.unity` |World14C/ArchiveRegion.unity|Open exactly endcap(12,-6,288),local rebake,unchanged root/content/puzzles|
| `World14D/SanctumRegion.unity` |Scenes/Stage04_BrokenSanctum.unity|Remove shared owners only in derivative;inactive root,entry portal,retain arena/reward/endcap|
| `Editor/FourRegionChecks.cs` |ThreeRegionChecks:36–79,109–197|Separate continuous input trace from state/combat fixtures;5loadedscenes,4region identity/HUD/nav/lifecycle checks|
| Boss combat fixtures |Stage04Checks:101–200|Translate test positions; preserve real windup/parry/dodge/damage/pattern assertions; checkpoint semantics rather than legacy death assertion|
| Regression routing |Phase15B/run.ps1;ParryAnimationChecks.NoCapture;all15B-routed helpers|Add narrowly scoped14D root/label selection,retain existing flags/assertions;never overwrite15B evidence|

### Geometry: observed facts versus proposed design

Actual inactive Archive root `(12,-6,190)`,bounds min `(1.75,-6.5,187.75)` /max `(26.25,-2.4,288.25)`,center endcap `(12,-6,288)`,exit trigger `(12,-5,284)`. Trigger is **not** the geometry boundary. Current Archive gate is `(12,-6,272)`; checkpoints z190/260. [VERIFIED: initial-scene-audit.tsv:42–57]

Actual Stage04 local collision bounds min `(-10.25,-.5,-2.25)` /max `(10.25,3.6,58.25)`. Entrance center wall `(0,0,-2)` with sidewalls at x±4; arena x[-9,9],z[23,42]; boss `(0,.05,34)`,gate `(0,0,42)`,reward `(0,0,46)`,exit `(0,1,54)`,finalendcap `(0,0,58)`. Checkpoints z0/20; two CorruptedKnight residents(-2,.05,12)/(2,.05,15),absolute population boundary18 and blank stable IDs. [VERIFIED: initial-scene-audit.tsv:58–95; Stage04 scene YAML26302–26461]

**Recommended candidate:** preserve x12 alignment/yaw0. Choose a20m connector with2m descent (design choice, not observed value): Archive portal `(12,-6,288)` to destination portal `(12,-8,308)`. Subtract Sanctum's actual local entry `(0,0,-2)` → root **`(12,-8,310)`**. Candidate slope atan(2/20)≈5.71°. Candidate checkpoints `(12,-7.95,310)`/`(12,-7.95,330)`,arena x[3,21],z[333,352],boss `(12,-7.95,344)`,gate z352,reward356,exit364;finalendcap368 remains closed. Width4.6m matches earlier connector pattern. Confirm by baking, rays/capsule clearance and walking; no readiness claim from arithmetic. [ASSUMED: A1 design choice/playability; VERIFIED: observed portal geometry and ThreeRegionSetup corridor pattern]

Suggested seam links bridge actual floor edges with overlap, e.g. z286↔290 and306↔310 at slope-correct y; select hysteresis beyond portal (candidate forward309/reverse306). Do not reuse absolute14C thresholds. BakedNavMesh local coordinates plus EncounterNavigation transform gives one offset; world-baking plus translated registration would double it. [ASSUMED: A1 candidate link/hysteresis; VERIFIED: ThreeRegionSetup:31–35,123–136; EncounterNavigation:13–19] [CITED: https://docs.unity3d.com/6000.0/Documentation/ScriptReference/AI.NavMesh.AddNavMeshData.html]

### Boss/lifecycle contract to preserve

Observed data: HP240/DEF2,threshold.5,transitionPause1.5,speed2.4; Trial sequence0,1,2,LastStand0,1,0,2. Slash16/range2.4/arc90/windup.8/recovery1.2→1;Sweep19/2.8/160/1.05/1.5→1.25;Judgment25/3/65/1.25/1.8→1.8 and unparryable. Guardian existing item+4;boss reward component default25EXP. Do not alter these to make fixtures pass. [VERIFIED: initial-scene-audit.tsv:88–91;LastWarden.cs:26–48;EnemyExperienceReward.cs:10;Stage04Progress.cs:58]

World boss Bind must happen before Awake caches spawn and before health event subscriptions; relocate absolute arena x/z once. Do not register Warden as an ordinary actor **and** boss: actor generic health restore followed by boss restore creates competing authority. Register stable `boss.last-warden` in boss map and same reward identity on EnemyExperienceReward; population uses unique resident IDs. Restore dead FSM suppresses OnDied replay. [VERIFIED: LastWarden:64–78;WorldRegion:98–104;EnemyExperienceReward:13–21;DungeonPopulation:34–41; architectural recommendation]

Legacy Stage04 death retains won reward, but world PlayerRespawn immediately calls WorldSession.Restart: **world death returns to last committed checkpoint timeline**. Do not preserve won boss state independently from rolled-back inventory/EXP. Test before victory/after victory+loot commits separately, including a commit in another region. Same-checkpoint triggers deliberately do not recommit; after winning, visiting the already-active WardenApproach alone cannot save new reward. Commit at a different existing checkpoint (entry or another region), then optionally approach. Explicitly explain this player-visible inherited policy; no hidden auto-save. [VERIFIED: PlayerRespawn:20–30;WorldSession:68–80,82–114;Stage04Checks:193–200]

Preload/reload must not reset boss through a later Start after stored defeat restoration (`worldStateRestored` exists); no pause/HP/energy/input/checkpoint/StageTravel sentinel mutation. Noncurrent boss must stop outstanding hit, telegraph, path and encounter without publishing defeat. Preserve unchanged standalone behavior with nullable world binding guards. Current `LastWarden.Stop` uses isStopped then ResetPath, unlike the corrected enemy sequence; add a narrowly scoped world branch only if runtime proves needed, not an untested global change shared by Stage5. [VERIFIED: LastWarden:71–80,83–118;WorldRegion.SafeToUnload;Phase14B report stop-order incident]

## Don't Hand-Roll

| Problem | Do not build | Reuse | Source |
|---|---|---|---|
| Checkpoint save/reset |Boss-only snapshot or independent rollback ledger|WorldSession + RegionState + PlayerStageSnapshot|WorldSession:68–114|
| Damage/parry/counter/phase |Second combat FSM, timing exceptions|LastWarden + IncomingHitResolver + Health/Stagger + PlayerCombat/ParrySystem|LastWarden:138–153;ParrySystem|
| Rewards |Inventory clone or per-instance-only dedup|PlayerRpg.TryRewardWorld + existing Guardian ItemDefinition|EnemyExperienceReward;Stage04Progress|
| Navigation/persistence |New navigation package/scene persistence framework|EncounterNavigation/WorldRegion registry/pins|Existing14A–C|
| UI |New boss Canvas/EventSystem/global HUD|Stage01HUD.PresentedBoss/BossVisible/BindWorld|DarkFantasy:32–33;Stage01HUD:41–53|
| Regression evidence |New screenshot/video pipeline|Existing NoCapture + TSV/log/exit hashes|15B runner;ThreeRegionChecks:83–108|

All rows [VERIFIED: cited project source]. Key planning rule: compose existing authorities and typed adapters; never copy shared owners into a loaded region. [VERIFIED: ProductionRegion;ArchiveProductionRegion;14D-CONTEXT.md]

## Runtime State Inventory

This is additive migration/adapter work, not a rename; no existing stable region keys should change. [VERIFIED: assignment;WorldRegion]

| Category | Items found / scope | Required action |
|---|---|---|
| Stored data |WorldSession dictionaries,checkpoint handle,PlayerRpg world ledger are in-memory; StageTravel pending static. No disk-save migration evidenced in inspected lifecycle.|Keep forsaken/drowned/archive IDs; add sanctum namespace; test pending sentinel; no persistent record migration. [VERIFIED: WorldSession;StageTravel;PlayerRpg]|
| Live service config |No service boundary in phase paths; scenes loaded by path and legacy BuildSettings are relevant runtime config.|Leave original build settings unchanged; new prototype Editor-only until separately configured. No external service queried or claimed inventoried. [VERIFIED: ThreeRegionWorld.Load;EditorBuildSettings.asset]|
| OS-registered state |Actual process query found Hub/licensing/Hub CLI; no Editor before audit. OS tasks/services not exhaustively inventoried; no rename requiring them.|Check before every run;no kill/lock deletion/re-registration. [VERIFIED: initial shell/process result]|
| Secrets/env vars |No credential-dependent API in inspected phase code; launch relies on fixed local Editor/project paths.|No env/secret renames; do not print credential stores. Scope is not full secret discovery. [VERIFIED: Phase15B/run.ps1;world/scene code]|
| Build artifacts |Editor generated `Assembly-CSharp-Editor.csproj` changed when audit source imported;149C# now including audit.|Track generated diff separately;ignore Library hashes;no cache deletion/package reinstall. [VERIFIED: initial-preservation.json;script count probe]|

## Common Pitfalls

1. **Preload = arrival:** Stage04.Start consumes pending travel/unpauses/sets checkpoint. Guard world-mode before these operations; test paused preload with sentinels. [VERIFIED: Stage04Progress:44–49;ThreeRegionChecks:214–225]
2. **Coordinate-only relocation:** boss arena vector2 and population homes/boundary remain absolute. Translate once,leave patrolOffset relative; Awake must cache relocated spawn. Detect boss never engaging/agents outside nav. [VERIFIED: LastWarden:33,67,82;DungeonPopulation:18,26,114–118]
3. **Restore resets a restored boss:** WorldRegion restores flags then boss. Restored event should publish/refresh,not ResetEncounter after dead restore. Assert dead collider/nav/FSM and gate/item/EXP consistency. [VERIFIED: WorldRegion:91–106;LastWarden:73–101]
4. **Double subscribe or teardown exception:** keep boss death events in both modes but legacy respawn only when not world-bound; null-guard destroyed boss/Health. Test disable/enable and boss-first destruction. [VERIFIED: Stage04Progress:36–43;Stage04Checks:205–209]
5. **Mistaking legacy victory for checkpoint victory:** normal world death rolls back before reward commit. Ensure exact two timelines,uncollected visual and ability to regain rolled-back reward. [VERIFIED: WorldSession.Restart;PlayerRespawn.Respawn]
6. **Fourth completion opens Stage5:** HUD already avoids legacy Continue in worldMode,but StageTravel.TryContinue itself has no world guard. Ensure no world caller invokes it; direct world-call rejection may require a narrowly scoped defensive check if exposed. Keep Stage5 endcap closed and assert no Stage05 scene/boss loaded. [VERIFIED: Stage01HUD:65–70;StageTravel:39–50]
7. **Fake traversal proof:** legacy Stage04Checks uses Position and direct CharacterController.Move in places. Do not transplant that into full-route proof. Keep queued input trace uninterrupted; placement only after trace closes,in separate fixtures. [VERIFIED: Stage04Checks:36–50,97–102,170–172;ThreeRegionChecks:109–197]
8. **NoCapture silently bypasses logic:** preserve frame waits,actual bone/graph assertions,input/state tests; only skip encoding/capture existence. Retain new TSV route and real process exits. [VERIFIED: Phase15B report/revalidate.py;ThreeRegionChecks;ParryAnimationChecks]
9. **Historical runner overwrites or contaminates evidence:**15B run.ps1 hardcodes15B root; several suite routing expressions understand only14C/15A/15B. Add14D route carefully to every invoked capture helper; never run old verify.py with old baseline on new user docs. [VERIFIED: Phase15B/run.ps1;ThreeRegionChecks:30;Phase15B/revalidate.py]
10. **Read-only audit mistaken for completion:** EditMode source/geometry pass is not combat/NavMesh/traversal pass; historical regression exits are not fresh14D exits. [VERIFIED: initial-scene-audit-result.json;14D task scope]

## Code Examples

Existing verified analog for one translated NavMesh registration (not a new framework): [VERIFIED: Scripts/AI/EncounterNavigation.cs:14–19] [CITED: https://docs.unity3d.com/6000.0/Documentation/ScriptReference/AI.NavMesh.AddNavMeshData.html]

```csharp
private void OnEnable()
{
    if (data != null && !instance.valid) instance = transformed
        ? NavMesh.AddNavMeshData(data, transform.position, transform.rotation)
        : NavMesh.AddNavMeshData(data);
}
private void OnDisable() { if (instance.valid) instance.Remove(); }
```

Existing inactive-region sequence; adapt stage binding, do not call stage.Start manually: [VERIFIED: ArchiveProductionRegion:17–37]

```csharp
// Bind requires inactive hierarchy; typed player/region binding precedes Awake.
Region.Bind(session, "archive", stage, population);
stage.BindProductionWorld(Region, session.Player);
// Register checkpoints, actors, rewards and memory targets before activation.
gameObject.SetActive(true);
session.Register(Region); // applies stored state, after component caches exist
Region.Activate();        // does not Enter or change checkpoint
```

Actual-input movement analog (use scene path to calculate waypoints,not to warp player): [VERIFIED: ThreeRegionChecks:109–134]

```csharp
var delta = Vector3.ProjectOnPlane(destination-player.transform.position, Vector3.up).normalized;
var forward = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized;
var right = Vector3.Cross(Vector3.up, forward);
InputSystem.QueueStateEvent(pad, new GamepadState {
    leftStick = new Vector2(Vector3.Dot(delta,right), Vector3.Dot(delta,forward))
});
yield return null; // PlayerController performs movement
```

## Validation Architecture

No `.planning/config.json` exists: Nyquist defaults enabled. Existing custom runners compile via Unity and enter PlayMode with SessionState/PlayerLoop; they are not NUnit command-line suites. Quick incremental test below is a proposed entry point to implement,not an existing method. [VERIFIED: filesystem discovery;ThreeRegionChecks:36–79]

| Property | Plan |
|---|---|
| Framework/config |Existing Unity6000.6.4f1 Editor check harness,no separate test config|
| Quick command after Wave0 |`& Docs/Evidence/Phase14D/run.ps1 -Method FourRegionChecks.RunLifecycle -Label unique-lifecycle -NoCapture` (NEW)|
| Full14D command |`& Docs/Evidence/Phase14D/run.ps1 -Method FourRegionChecks.Run -Label unique-four-region -NoCapture` (NEW)|
| Preservation |`python Docs/Evidence/Phase14D/verify.py` (NEW;fresh baseline,explicit allowlist)|
| Existing audit command |Unity `-batchmode -quit -projectPath "D:/the hollow" -executeMethod TheHollowBelow.Editor.SanctumWorldAudit.Run -logFile unique.log`; current audit refuses overwrite of TSV|
| Time limit reality |Unity fresh launch here took111seconds;do not promise <30seconds cold-process tests. Use focused subsets for fast PlayMode iterations;full route/regressions take longer.|

Table factual values [VERIFIED: initial-scene-audit-result.json;ThreeRegionChecks;Phase15B/run.ps1]; NEW command names are planner instructions.

### Ten gates /38 normalized acceptance scenarios

The parent specified count10/38 but supplied no original item texts/IDs. The following is an explicit proposed normalization,not a claim to reproduce an unseen checklist. All38 pending except audit evidence contributing to01. Treat missing original matrix as a scope reconciliation question,not permission to drop requirements. [VERIFIED: assignment] [ASSUMED: A2 original matrix equivalence]

Test categories: **A** read-only audit/manifests, **T** uninterrupted input traversal, **S** isolated state fixture, **B** isolated combat fixture, **R** actual regression process, **M** manual. Mapping is prescriptive from inspected analogs above. [VERIFIED: ThreeRegionChecks/Stage04Checks/WorldFoundationChecks patterns]

| Gate | # | Required scenario / expected assertion | Type / implementation analog |
|---|---:|---|---|
|D1 Audit/preservation|01|Fresh before-edit4,973-file baseline;actual process/audit exit,alloriginal scene/meta/GDD/template protected|A;baseline + SanctumWorldAudit|
|D1|02|Five audited scene geometry/content/boss serialized values;first3roots unchanged;final derived diffs explicit,zero missing scripts|A;initial TSV + new generated audit|
|D1|03|Zero baseline deletions/unapproved modifications/duplicate GUIDs;historical evidence immutable;no backup/clone|A;new verifier|
|D2 Owners/preload|04|Exactly1player,input,camera,listener,HUD,session across5loadedscenes;identity persists|S/T;ThreeRegionChecks.Ownership|
|D2|05|Inactive Sanctum typed binding;paused preload preserves HP/RPG/allslots/equip/memory/energy/cooldown/input/checkpoint/pose/invulnerability/pendingtravel|S;14C Lifecycle sentinels|
|D2|06|First entry once,reentry not first;no StageTravel/freeze/owner replacement or cross-region subscription|S/T;WorldRegion/14A|
|D3 Spatial/navigation|07|Root/arena/spawn/checkpoints/resident homes/boundary translated once;relative patrol unchanged|A/S;scene audit + agent/runtime probes|
|D3|08|Connector floor support at.5m steps,side containment/clearance/seam no fall,camera continuous|T/S;14C support rays + Walk|
|D3|09|Bidirectional complete NavMesh,registered links,allagents/checkpoints grounded;registration removed/recreated on reload|S;EncounterNavigation +14C nav|
|D3|10|Archive exit seal closed until true fragment/puzzle/gate/completion;Sanctum last endcap stays shut,no fifth region|S/T;14C seal + Stage04 exit|
|D4 Real traversal|11|Forward Forsaken→Drowned→Archive→Sanctum approach:queued movement input,trace every frame,no transform assignment|T;14C Walk/Navigate|
|D4|12|Reverse Sanctum→Archive→Drowned→Forsaken full continuous-input route,same identity,allprogress retained|T;close route trace before fixtures|
|D4|13|Repeated crossing hysteresis,full camera/HUD/status continuity,checkpoints trigger when current,no teleport/fade/Single|T/S;14C + DarkUITraversalObserver pattern|
|D5 Boss encounter|14|Safe outside arena:invulnerable idle,no chip/preload aggro;enter starts Trial;retreat fully resets health/phase/hits|B;LastWarden.ResetEncounter + Stage04Checks|
|D5|15|Slash/Sweep/Judgment actual pattern,windup/recovery/range/damage unchanged,no early/duplicate hit with extra collider|B;Stage04Checks101–112|
|D5|16|50% phase threshold once,1.5s pause cancels pending attack,LastStand pattern/recovery remains existing|B;Stage04Checks154–158|
|D5|17|Pause,player death during windup/phase2,disable/noncurrent/unload guard:quiescent boss/no ghost attack or escape|B/S;LastWarden + WorldRegion.SafeToUnload|
|D6 Shared combat/parry|18|Actual keyboardF/virtualDS4L1 parry Slash/Sweep,stagger+25energy;Judgment rejects parry and still damages|B;Stage04Checks113–136|
|D6|19|Actual dodge i-frames;incoming/outgoing LOS wall blocked;multicollider damage dedup|B;Stage04Checks140–153|
|D6|20|Basic/heavy/combo/Counter hit/cost/cooldown against translated boss;basic-only defeat fixture distinct from travel|B;Stage04Checks/ComboChecks|
|D6|21|15B recovery cancel and.1buffer remain;startup/active/Echo/dodge/stun/death rejected,.20/.25/1 exact|B/R;AttackParryChecks.Run|
|D7 Defeat/reward|22|Defeat once:deadFSM,noagent/colliders/telegraph/postdeathhit,gate opens,revelation once,bossEXP25once|B/S;Stage04Checks177–181;stable reward|
|D7|23|Guardian unavailable before defeat;full inventory leaves collectible,retry E/Square adds exactly1;spam/reentry no duplicate|S;Stage04Checks184–187|
|D7|24|Guardian equip exact+4,no stacked bonus,actual damage/inventory slot/UI agree;completion requires defeat+loot+gate|S/B;Stage04Checks188–197|
|D8 Timeline/reload|25|Checkpoint before encounter→defeat+loot→death/restart restores aliveboss/closedgate/uncollectedreward/exact inventory/EXP timeline|S;WorldSession transaction|
|D8|26|Commit after reward at differentcheckpoint→death/restart retains defeatedboss/opengate/reward/equip/EXP once|S;14A two-timeline pattern|
|D8|27|Restart invoked from earlier region restores all4regions/player snapshot;newly discovered state rolls back;no ghost flag|S;WorldFoundationChecks|
|D8|28|Current/pinned/engaged/projectile region unload rejected;missingcheckpoint ground fails safely;no fallback teleport|S;14A unload/ground tests|
|D8|29|Two real Sanctum unload/reloads preserve defeated/collected state+stableEXP with new instances;alive/untaken timeline also reloads;no arrival mutation|S;14C Lifecycle +14A boss probe|
|D8|30|Balanced disable/enable/reload subscriptions,boss-first teardown safe;deferred observers see consistent player/region/reward;no reentrant gain during restore|S;Stage04Checks205–209;14A observers|
|D9 Earlier content/UI|31|Forsaken key/inspect/gate,DrownedII-I-III/Iron,Archive3fragments/wrong+rightsequence unchanged through4region route|T/S;14C progression|
|D9|32|Residents/authored enemies retain IDs/defeat/EXP/patrol;CorruptedKnights don't invade arena;noncurrent projectile/AI quiescence|B/S;14C Combat/SharedCombat|
|D9|33|15A HUD numbers/slots/equipment/journal/context current;Warden bar phase/name/HP visibility,pause/inventory/death/defeat/reentry rules|S;DarkUIChecks;PresentedBoss|
|D9|34|Keyboard/virtualDS4 interaction,pause/resume/restart/input suppression,no queued attack/parry replay after lifecycle|S/B;15A/15B/14A analogs|
|D10 Regression/handoff|35|Fresh14A/B/C real exit0+markers,no weakened assertions,existing no-capture routing to14D labels|R;WorldFoundation/FirstConnection/ThreeRegion|
|D10|36|Fresh15A/B,Combat,EnemyParry,13A.1 integratedlegacy real exit0+inherited stage/animation markers;source frozen for allruns|R;required eight-run table below|
|D10|37|Compact logs/TSV/perrunexit+hashes,storage/newfile census,no captures/archive;measured metrics no60FPS/build claims|A/S;new verifier + runtime metrics|
|D10|38|Final report/progress/GDD truthful;PDF pages/text/images checked,template unchanged;manual art/physicalDS4/profile pending;STOP14D|A/M;parent final handoff|

### Required actual regression commands/markers

Implement14D runner first (copy behavior,not historical evidence): deny existing log/result/folder; discriminate Editor from Hub; use actual Start-Process.ExitCode;check full logs after shutdown. PlayMode methods exit themselves,so omit `-quit`; EditMode audit/generator needs `-quit`. Pass `-hollow15BNoCapture` plus routing flags only after routing is made14D-aware. No capture flag alone changes destination. [VERIFIED: Docs/Evidence/Phase15B/run.ps1;ThreeRegionChecks:30,75–79;ParryAnimationChecks.NoCapture]

Each row uses `& Docs/Evidence/Phase14D/run.ps1 -Method <method> -Label <new-unique-label> -NoCapture`,integrated adds `-Parry` following existing runner contract. Proposed runner not yet created. [VERIFIED: existing15B runner interface; plan directive]

| Requirement | Existing method | Must appear with actual exit0 |
|---|---|---|
|14A|WorldFoundationChecks.Run|HOLLOW_ONE_WORLD_14A_POSITIVE_GATES_OK|
|14B|FirstConnectionChecks.Run|HOLLOW_14B_RUNTIME_GATES_OK|
|14C|ThreeRegionChecks.Run|HOLLOW_14C_RUNTIME_GATES_OK|
|15A|DarkUIChecks.Run|HOLLOW_UI15A_RUNTIME_OK|
|15B|AttackParryChecks.Run|HOLLOW_15B_FOCUSED_OK +4weapons +11buffer safety scenarios|
|Combat|CombatChecks.Run|HOLLOW_COMBAT_CHECKS_OK|
|EnemyParry|EnemyParryChecks.Run|HOLLOW_ENEMY_PARRY_CHECKS_OK|
|13A.1/legacy|ParryAnimationChecks.RunIntegrated|HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK + actual pose assertion marker + inherited Stage01–05/RPG/Memory/Core/ConnectedWorld/combo/style markers|

All existing method/marker rows [VERIFIED: Phase15B/revalidate.py:38–52;Phase15B report]. Running unchanged legacy Stage5 regression is preservation,not authorizing Stage5 world integration. [VERIFIED: assignment regression/scope]

### Sampling and Wave0 gaps

- After each coherent adapter change: focused compile/lifecycle subset;after geometry:spatial+fullT route;after boss/reward:allS/B fixtures;before final gate:source freeze + all eight regressions + final preservation. No commit step because no Git. [VERIFIED: project noGit constraint;recommended plan]
- Missing:FourRegionChecks,focused lifecycle subset,new runner14D routing,new verifier/scenario result matrix,final source freeze,physical route trace,14D derived scenes/nav/adapters. Existing149C# includes only new read-only audit;none of these new implementation files was created here. [VERIFIED: actual file inventory;task modifications]
- Required warnings policy: two existing CS0618 expressions EnemyVisualChecks:84 appeared in audit compile (duplicate log emission);allow only reviewed existing warning,not every warning. Audit scan found no C# error/Exception marker. [VERIFIED: initial-scene-audit.log]

## Security Domain

Security enforcement is not explicitly disabled. This is local offline game integration,no new web/auth/session-token/crypto boundary. Do not invent ASVS compliance or add authentication libraries. ASVS category labels below use the template's v4-style names for applicability,not certification against an unstated standard version. [VERIFIED: absent config;inspected world/StageTravel/runner scope]

| Category | Applies in this phase? | Control |
|---|---|---|
|V2 Authentication|No new auth surface in inspected phase|Preserve Unity license handling;never log credentials|
|V3 Session Management|Not web sessions;game WorldSession lifecycle applies|Singleton owner,stableIDs,current/pin/unload transaction guards|
|V4 Access Control|No network roles;game action authorization applies|CanPlay/Restoring/CanProgress,alive/timeScale/loot prerequisites|
|V5 Input Validation|Yes,internal boundary IDs and test paths|Reject duplicate/blank IDs,unsafe scene binding,overwrite,unsupported paths|
|V6 Cryptography|No new crypto|Standard hashlib SHA256 for preservation,not authentication/encryption|

Applicability [VERIFIED: WorldSession;WorldRegion;Stage04Progress;Phase15B/run.ps1/revalidate.py]. Threats: state tampering/reentrant reward replay→stable ledger/transaction guard;accidental source loss→fresh immutable hashes/no overwrite/delete;test-output path contamination→fixed14D evidence root/unique labels;resource exhaustion/stuck runners→bounded coroutine/watchdog/failclosed process checks. [VERIFIED: existing implementations and failure reports; plan controls]

## Environment Availability

| Dependency | Available | Version/result | Fallback |
|---|---|---|---|
|Unity Editor|Yes|6000.6.4f1,actual audit exit0|Stop if user Editor opens;do not kill|
|Python|Yes|3.11.9|None needed|
|Node/GSD CLI|Yes|v22.20.0;init/research-plan/store succeeded|Use direct source evidence;phase not indexed in roadmap|
|Context7 CLI/MCP|Not exposed/found in discovery|No CLI result;no callable tool|Official webfetch/search;no install|
|Git|No repo,per assignment/environment|Commit unavailable/not requested|File manifests,no backup creation|
|Video/capture tools|Not required|Use existing NoCapture|Keep TSV/actual assertions;manual visuals pending|

Rows [VERIFIED: actual shell/Unity run;available tool catalog;parent scope]. No missing blocking dependency identified for planning;full runtime validation remains work,not environment availability proof. [VERIFIED: initial audit outcome]

## State of the Art

| Existing/historical approach | Required current approach | Change/impact/source |
|---|---|---|
|Stage04 Single travel arrival snapshot|Additive inactive typed region + persistent WorldSession|14A–C architecture already exists;14D must adapt Stage04 [VERIFIED: named sources]|
|Per-instance reward identity|Stable region/actor world identity|14A snapshot ledger survives new Health instances [VERIFIED: EnemyExperienceReward;WorldSession]|
|Transform placement fixture as route evidence|Actual queued movement input trace,separate fixture sections|14B/C already separate traversal [VERIFIED: ThreeRegionChecks]|
|Default PNG/video output in regression|Scoped NoCapture retaining gameplay and pose assertions|15B continuation implementation [VERIFIED: report/source]|

No library deprecation migration is needed for this scope. Existing CS0618 warnings are retained and documented,not justification to refactor unrelated tests. [VERIFIED: audit log;locked scope]

## Assumptions Log

|#|Claim requiring confirmation/validation|Section|Risk if wrong|
|---|---|---|---|
|A1|20m/2m connector,(12,-8,310),candidate links/hysteresis will be acceptable;these are geometry-derived design proposals,not final tested layout|Geometry|Collision/visibility/nav failure;adjust only fourth/connector after actual probes;do not lock as proven|
|A2|Normalized10gate/38scenario list covers user's original intended list|Validation|An unseen requirement could be missed;parent reconcile original prompt/checklist before acceptance|

## Open Questions

1. **RESOLVED — Original38scenario wording:** canonical execution IDs are14D-S01–14D-S38 in `14d-SOURCE-AUDIT.md`, with its explicit R01–R38 research crosswalk and additional D1/D10 obligations. Use that matrix rather than research row numbering as acceptance IDs. The original wording was unavailable to this research subtask; resolution is the documented canonical mapping, not a claim that count equality establishes semantic equivalence. Plan01 materializes it and07 verifies assertion-level coverage. [VERIFIED: 14d-SOURCE-AUDIT.md;14d-01-PLAN.md;14d-07-PLAN.md]
2. **RESOLVED — Checkpoint victory UX:** retain existing different-checkpoint commit semantics, no autosave or independent boss retention. After victory/loot, enter a DIFFERENT existing checkpoint to commit; revisiting the active checkpoint does not commit. Plan06 tests pre-/post-commit timelines and08 documents the behavior/manual instructions. [VERIFIED: WorldSession.Commit/Restart;14d-06-PLAN.md;14d-08-PLAN.md]
3. **RESOLVED (planning choice only; NOT PASSED) — Final connector acceptance:** choose the geometry-derived candidate root(12,-8,310),20m/-2m connector and provisional links/hysteresis within CONTEXT discretion. Plan04 parameterizes it; plan05 must perform live collision/NavMesh/forward-and-reverse walking validation and may repair only the fourth region/third connector while preserving the first3 roots. A1 remains unvalidated until that evidence exists; visual/manual acceptance remains pending. [ASSUMED: A1;VERIFIED: 14d-04-PLAN.md;14d-05-PLAN.md]
4. **RESOLVED — Windows player:** delivery is an Editor-only four-region prototype. No BuildSettings expansion, executable-readiness or60FPS claim is authorized. Windows build/performance and physical-control/manual acceptance remain PENDING in plan08; they are not passed by Editor automation. [VERIFIED: ThreeRegionWorld.Load;ProjectSettings/EditorBuildSettings.asset;14d-08-PLAN.md]

## Recommended Plan/Waves

1. **Wave0 — baseline/audit evidence and harness contract:** baseline already captured;preserve it. Reconcile38matrix,implement14D runner/verifier/routing and focused tests first. Freeze explicit protected/allowed file sets. [VERIFIED: audit outputs;parent constraints]
2. **Wave1 — lifecycle/boss adapters:** Stage04 partial branch,WorldRegion dispatch,Sanctum typed binding,world-only boss target/arena/current permission. Verify preload/restore/reward/teardown using isolated fixtures before spatial migration. [VERIFIED: identified blockers/analogs]
3. **Wave2 — derivative scenes/nav/connection:** create new generator/4region coordinator,deriveArchiveThrough/Sanctum/ThreeRegions bootstrap,local bakes/links,seals,endcap. Preserve first3 placements and all originals. [VERIFIED: existing generator analogs;ASSUMED: A1 pending connector acceptance]
4. **Wave3 — real traversal then isolated boss/state:** exact forward+reverse T trace first;only then allow fixture placement. Validate38mapped outcomes;never weaken old tests to rescue new adapter. [VERIFIED: parent scope;existing fixture separation]
5. **Wave4 — regression/finalization:**source freeze,eight actual processes,hash/GUID/newfile/storage verification,truthful report/GDD export/inspection/manualpending. Final marker only after complete gates;STOP14D. [VERIFIED: parent scope;AGENTS.md]

## Sources and Confidence Method

Primary local evidence: `Docs/Evidence/Phase14D/{baseline.json,initial-scene-audit.tsv,initial-scene-audit.log,initial-scene-audit-result.json,initial-preservation.json}`; all exact source analogs above;mandatory14A/B/C15A/B reports are historical context,not current gameplay proof. [VERIFIED: files read/generated during audit]

Official references fetched this session: Unity6000.0 AddNavMeshData and UnloadSceneAsync pages (both showed updated2months ago). Position/rotation registration is additional to bake transform;unload destroys scene objects and does not automatically unload assets. These corroborate existing local code,not an upgrade recommendation for6000.6.4f1. [CITED: https://docs.unity3d.com/6000.0/Documentation/ScriptReference/AI.NavMesh.AddNavMeshData.html] [CITED: https://docs.unity3d.com/6000.0/Documentation/ScriptReference/SceneManagement.SceneManager.UnloadSceneAsync.html]

Research seam selected `jina` for both specificURLs;tool unavailable,used official webfetch and fallback websearch. `classify-confidence --provider webfetch --verified` returned LOW (provider unrecognized by seam),`websearch --verified` returned MEDIUM,`jina --verified` returned MEDIUM. Raw fetched digests stored LOW honestly with providerwebfetch;official citations remain citations,not claims of Context7 use or npm verification. Local `[VERIFIED: path]` denotes direct authoritative project observation,not a package legitimacy verdict. Overall confidence is MEDIUM;no unverified package recommended. [VERIFIED: actual seam responses/tool results]

## Metadata

|Area|Confidence|Basis|
|---|---|---|
|Standard stack|MEDIUM conservative|Actual manifest/runtime;no package installs;seam does not classify local inspection|
|Architecture|MEDIUM|Current source + audit verified;new adapter not executed|
|Pitfalls|MEDIUM|Concrete source branches + historical failures;new tests pending|
|Connector/playability|LOW until validation|A1 candidate only|

**Research date:**2026-10-30. **Recheck trigger:**any source/scene change since baseline;do not rely on time-only validity. No Git commit,subagents,backup,cleanup,scene/runtime edit or gameplay implementation was performed by this research task. [VERIFIED: assignment;initial-preservation.json]
