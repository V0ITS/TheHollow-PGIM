---
status: awaiting_human_verify
trigger: "During manual gameplay, Ethan appears to finish the attack animation or attack action before responding to parry input."
created: 2026-10-30
updated: 2026-10-30T19:02:00+07:00
---

## Symptoms
- Expected: controlled recovery-to-parry cancel, unchanged .20s parry window and cooldown/recovery, noninterruptible startup/active/death/stun preserved.
- Actual: manual attack then parry feels delayed until attack completion.
- Errors: none reported.
- Timeline: reported after Phase15A, prior behavior acceptance unknown.
- Reproduction: attack then press parry immediately, all existing weapon styles.

## Current Focus
- hypothesis: Existing runtime passes current focused/regression tests. Missing buffered/rejected timing evidence supplied; capture overwrite risk removed with scoped opt-out and unique routing. Human control feel unverified.
- next_action: Await real Stage01/ThreeRegions F/L1 four-weapon motion/control-feel confirmation; latest supplemental verifier passes after documentation. No archive, commit,14D/14E or GDD/PDF work.
continuation_reasoning_checkpoint:
  hypothesis: Missing benchmark categories are a test-evidence gap, while unconditionally called capture helpers would overwrite historical images or generate redundant large captures.
  confirming_evidence: Existing Probe only covers idle/movement/recovery; buffer tests assert behavior without timing. Integrated suites call PNG encoding helpers unconditionally; ParryAnimationChecks uses fixed RegressionCaptures destination.
  falsification_test: New actual InputAction probes must observe queued-before-state and changed bone within bounded state-to-pose latency; rejection must never start during a 2.35-second observation. Supplemental hash audit must find no old evidence changes or new images/archives.
  fix_rationale: Add observation-only probes and an explicit Phase15B-scoped image/video opt-out, retaining waits and all gameplay/pose assertions. Route small integrated TSV to unique run label. No runtime changes.
  blind_spots: Buffer entry wall timestamp is first post-LateUpdate observation, not instrumented runtime write; report this explicitly. Current image capture acceptance not rerun. Physical input/display/manual motion remain pending.
reasoning_checkpoint:
  hypothesis: Normal-only CanAct rejects every attack recovery press; edge-only ParrySystem drops it rather than delaying an accepted action.
  confirming_evidence:
    - baseline-02 actual Unity exit0; all 16 recovery presses discarded, idle/movement 16 accepted.
    - Manual graph selects Sword_Block on Parrying; accepted baseline first actual bone change occurs after 33.333ms simulated input age, not at attack clip exit.
  falsification_test: Equivalent recovery input after transition change must start Parrying before actionEnds, while startup/active never cancel; otherwise diagnosis insufficient.
  fix_rationale: Authoritative strike boundary permits only post-impact recovery, CancelStrike invalidates generation and combo; cooldown clocks untouched. 100ms buffer spans execution-order boundary but cannot survive resets or restricted states.
  blind_spots: Physical devices, human visual fluidity and target build frame pacing are not observable in batch Editor. Dedicated fallback/reentrant tests now pass, but do not replace manual acceptance.

## Eliminated
- hypothesis: Animator exit time forces accepted parry to wait for attack clip completion.
  evidence: Baseline recovery edges are rejected before OnStarted; manual graph selects Sword_Block directly from Parrying state. Final recovery inputs reach state and changed hand pose before full attack recovery ends without graph/clip changes.
  timestamp: 2026-10-30

## Evidence
- Post-documentation supplemental verifier 2026-10-30T19:00:48 exit0:17explicitallowed modified/4923protected unchanged,148C#freeze/571uniqueGUID/5787external unchanged. New prefix evidence2,249,896bytes at that snapshot plus8,758-byte verifier; no cleanup/deletion. Final metadata wording may shift bytes slightly; exact finalPrefixEvidenceBytes/verifierBytes in supplemental result authoritative. Actual Editor process count0 after runs. All old acceptance/evidence, runtime and protected new user documents preserved.
- Continuation completed 2026-10-30 18:57 WIB: focused + Combat/EnemyParry/14A/14B/14C/15AUI/integrated13A.1legacy all actual exit0,NoCapture true.32/32 immediate (16/16recovery),4buffered/4rejected,4style suites,11buffer scenarios and lifecycle pass. Buffered sim input→state66.666–66.669ms,state→actualbone16.666ms,total83.332–83.336ms,observed buffer wait49.999–50.003ms;rejected NA/no replay observed2.35s. Wall clocks separate. No old-code extended samples exist;baseline-02 remains historical.
- First supplemental verifier actual exit0 emitted automated marker:0deleted/0newimages/videos/ZIP,148sourcefreeze/571GUID/5787external match,all old evidence and user's GDD/PDF/cleanup report unchanged. Before final doc edits14allowlisted modified/4926protected; final docs expected17/4923. Evidence snapshot2,227,167bytes before final result itself; exact final counts/bytes refreshed in supplemental result. No cleanup needed/performed. Existing two CS0618 line84 warnings only; seven regressions no C# warnings. Runtime/productionassets unchanged.
- Capture inspection found five additional inherited suites with unconditional PNG generation (Humanoid/EnemyVisual/EnemyVariety/LivingDungeon/Atmosphere); explicit supplemental allowlist expanded only for scoped capture-helper early returns. DarkUI keeps all 26 capture wait frames and resolution assertions; only image creation/existence check skipped. ThreeRegion keeps recording flag for traversal TSV. Runtime, animation graph, assets, configuration untouched.
- Continuation 2026-10-30: reread current runtime, manual animation graph, resolver, focused tests and historical audit/runner. No new runtime defect identified. Fresh supplemental baseline protects current GDD markdown/root PDF/cleanup report and ALL old evidence. Old verifier intentionally not run. No project skills/knowledge base present. Initial supplemental hash attempt timed out before write; larger-timeout rerun completed without archive/backup creation. Capture-only output must be suppressed without removing gameplay assertions. No new old-code baseline will be fabricated.
- Final saved acceptance.json records actual Unity exit0 for baseline-02, focused-final-02, combat, enemy-parry, foundation14A, connection14B, three-region14C, dark-ui15A and integrated-legacy13A.1. Verifier exit0 emitted automated marker. preservation.json records12 intended modified/4603 protected unchanged/0deleted/571unique GUID/5787external hashes unchanged/rollback13 entries verified;148C# source-freeze passed.
- Storage snapshot before final documentation: baseline2,917,579,281/current3,079,985,377/delta162,406,096 bytes;Phase15B evidence162,613,372 bytes including82,993-byte selective rollback. Final verifier will refresh snapshot. Existing EnemyVisualChecks.cs line84 CS0618 warnings recorded explicitly; no exceptions/C#errors/failure markers in required passing logs.
- focused-final-02 exit0 including actual150ms frame-gap expiration and late entrant. Prior focused-final exit1 was float-vs-double boundary fixture at exact .20; now compares authoritative deadline and separately asserts .20±.0001. Runtime unchanged. Wrapper stale LASTEXITCODE stopped first regression chain after successful focus; explicit wrapper exit0 fixes orchestration only.
- Interim protected hash scan found only intended runtime/test routing files, generated Editor csproj and session doc changed; 5787external hashes and13rollback entry CRC/SHA reverified. Full final verification pending regression completion.
- focused-02 actual exit0 after suppression fix:32timing probes,4style suites,11buffer scenarios,window/Echo/fallback/lifecycle passed. Final test strengthens late entrant cleanup and uses real150ms simulated frame gap rather than editing expiry. Sequential regression batch launched; no concurrent Editor/source edits during runs.

- focused-01 exit1 after all32 timing probes,4style suites and buffer consume/early/expired/pause/stun/death/reset/disable/input-disable passed. Suppression called after Update can expire frame guard before next parry Update; added immediate pending-edge discard to existing SuppressActionsThisFrame, matching immediate combo invalidation.
- baseline-01 exit1 was test fixture misuse of delta events on keyboard bitfield; replaced with StateEvent, no runtime change. baseline-02 exit0: 32 probes,16 recovery drops/16 accepted idle/movement. Wall time measured separately from fixed60Hz simulation; first changed bone measured post-LateUpdate, not merely pose enum.
- Baseline 4615 files, 2,917,579,281 bytes; local selective rollback ZIP 82,993 bytes CRC/byte verified; 5787 external hashes match. No project skills or knowledge base present. Initial hash run timed out; completed rerun verified existing ZIP without replacing it.
- Full combat/parry/input/resolver/13A1 graph/presentation/visual dispatcher and Combo/WeaponStyles/EnemyParry suites read. Competing causes: full Normal-only action guard, dropped edge input, Animator exit time. Graph is manual/state driven with 75ms entry blend and no exit-time transition, suggesting gameplay guard rather than animation completion.
- PlayerCombat.cs:75-80 rejects parry unless CanAct;149-150 requires State.Normal. Scheduled strike has windup/active/recovery and generation invalidation. Sword opener instantaneous damage + .25s recovery; other styles timed phases.
- ParrySystem.cs:33-44 runs order-110 before Combat-100, calls TryParry only on WasPressed; no input buffer. Active .20/cooldown1/recovery.25.
- Process snapshot: Unity Hub and Hub resources/unity.exe serve, licensing, OpenCode CLI/service; no actual Unity Editor project process. Do not kill Hub serve; runner process guard must identify actual Editor exe/project rather than just process name Unity.
- Final integrated log checked directly:13A.1/animation/combo/styles/visual polish/Stage01–05/RPG/Memory/Core/PuzzlePolish/enemy/environment/atmosphere/connected-world success markers present. Timing summary confirms final16recovery accepted (baseline16discarded), state16.666–16.668ms/actual bone33.333–33.335ms simulated; recovery wall state0.794–2.321ms/pose6.546–11.971ms, not physical latency.
- Post-documentation verifier rerun completed successfully and emitted HOLLOW_PHASE15B_ATTACK_PARRY_CANCEL_OK; all nine required result records remain exit0,protected4603/external5787/source-freeze148/rollback13 checks pass. No runtime/source edits after regression freeze. This checkpoint remains pending human confirmation, not resolved.

## Resolution
root_cause: Full Normal-only action guard rejected recovery inputs; edge-only parry reader discarded them. Manual graph is not gated by clip exit.
fix: Recovery-only authoritative phase query and generation cleanup;100ms bounded edge buffer; immediate suppression discard. No animation or asset/balance changes.
verification: focused-02/focused-final-02 and all seven required regression runs actual exit0;32final equivalent input probes accepted versus16recovery baseline dropped. Post-documentation verifier exit0 with HOLLOW_PHASE15B_ATTACK_PARRY_CANCEL_OK;4603protected baseline/5787external hash-identical,0deleted/0existing GUID or serialized changes,571unique GUID,148C# source-freeze/13rollback entries valid. Automated gates only; manual motion/control feel/physical DS4/Windows target profiling pending.
latest_verification: revalidation-20261030 focused and seven regressions actual exit0;32immediate/4buffered/4rejected real InputAction+OnStarted+actual bone observations. Supplemental current baseline protects newer user work and old evidence;17allowed edits/4923protected/0deleted,148C#freeze/571GUID/5787external unchanged. New capture generation explicitly skipped,not claimed passed. Await human verification,not resolved.
files_changed: [PlayerCombat.cs, ParrySystem.cs, AttackParryChecks.cs, AttackParryChecks.cs.meta, ComboCombatChecks.cs, WeaponStylesChecks.cs, ParryAnimationChecks.cs, FirstConnectionChecks.cs, ThreeRegionChecks.cs, DarkUIChecks.cs, Assembly-CSharp-Editor.csproj, DEVELOPMENT_PROGRESS.md, .planning/STATE.md, .planning/debug/attack-parry-responsiveness.md, Docs/PHASE15B_ATTACK_PARRY_CANCEL.md, Docs/Evidence/Phase15B/]

## Constraints
- Execute full Phase15B user request only. No14D, clones/external phase dirs/library duplication, no unnecessary scene/meta edits. Preserve Phase15A work. Use Docs/Evidence/Phase15B, compact evidence, actual exit codes. No Git repo.
- Required final report Docs/PHASE15B_ATTACK_PARRY_CANCEL.md, progress/state updates, Indonesian final; acceptance marker only all gates verified. Physical/manual acceptance separate.
