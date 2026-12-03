---
status: investigating
trigger: "PHASE 19.1 — TARGETED RUNTIME INVESTIGATION & BLOCKED GATE RECOVERY"
created: 2026-11-15
updated: 2026-11-15
---

## Symptoms
- Expected: defensible classification of Journey02 timeout and valid controlled foreground/minimize/restore measurement; no assumed hitch requirement.
- Actual: Journey02 externally terminated after1350s after Archive/Sanctum arrival; no final trace. Earlier focus01/02 lacked initial foreground ownership and matching frame gap.
- Errors: Phase19 final8PASS/2BLOCKED; performance assertion No measured focus-correlated hold gap.
- Timeline: Phase19 latest source dd7c7d1fc269b0119425da154fc565d9fc4607fec2f78b3c7ab8dc3e184ca0bc; journey01/03 pass, retry is not resolution.
- Reproduction: existing QA Windows runner/executable, see Docs/Evidence/Phase19.

## Current Focus
hypothesis: Historical focus validation is defective because it permits nonforeground intervention and demands a hitch; Journey02 remains underdetermined, not explained by ordinary scaled-time waits alone.
test: New external-only typed Win32 observer on immutable QA player; single bounded focus attempt followed by targeted Archive/Sanctum observation, no inherited full suites rerun.
expecting: INVALID without verified foreground/sample coverage; valid no-hitch allowed. Historical timeout cannot be resolved by successful repeat.
next_action: Parent reads Docs/Evidence/Phase19/191-technical-report.md and191-technical-handoff.json, preserves runtimeStability/performanceInvestigation BLOCKED, synchronizes global docs/GDD/PDF, and stops after19.1. No further technical execution authorized by this handoff.
reasoning_checkpoint:
  hypothesis: focus_experiment.py records foreground=false but still minimizes; post_verify.py requires a hold-sized gap, incorrectly rejecting valid no-hitch observations.
  confirming_evidence: [qa-focus-01 initial foreground false, focus_experiment.py lines36-37 no guard, post_verify.py lines54-56 demand matching gap]
  falsification_test: A guarded test must reject nonforeground baseline without minimizing, and synthetic valid no-hitch input must be accepted.
  fix_rationale: Add separate191 harness/verifier correcting validity criteria, not gameplay or historical evidence.
  blind_spots: Existing probe has no focus callbacks/live frame heartbeat; native focus may differ from Unity isFocused. Post-hoc trace timing must validate active sampling; no fabricated callback inference.
fault_tree: timeout may be scaled-time coroutine wait, scene/async/main-thread blocking, external process suspension, or missing final-only telemetry; focus may be wrong native HWND typing, foreground restrictions, or lack of active sampling synchronization.

## Evidence
- timestamp: 2026-11-15 (technical handoff)
  checked: python191_preservation.py final exit0; python191-technical-close.py exit0.
  found:1282source files identical; Development315payloads207793761bytes and QA316payloads209910288bytes identical.32referenced evidence hashes verified;20files191 pinned in technical handoff; no editor/player left running. Old closing and old evidence unchanged. Indonesian technical report written; global GDD remains parent responsibility, no design change.
  implication: Technical scope complete with evidence limits explicit; investigation remains open (not resolved or awaiting fixed-bug confirmation). No Phase20 or extra retry.
- timestamp: 2026-11-15 (analysis and strict harness review)
  checked: 191-analyze.py exit0; final harness13selftests exit0; historical timestamps/Windows event logs.
  found: Historical last log write121.6845s after launch;1228.834s without further write before external terminate1350.5185s. WER events at00:07:11 reference old Sep/Oct/Nov11 dumps, not current player crash; power-source change00:29:52 is after timeout00:29:25. Frame22125 main-thread100.0911ms/GPU1.232896ms, gc0Delta0; cannot attribute1816.26ms or101.1626ms. Journey03 engine true43308frames vs OSforeground0/413visible samples.
  implication: Historical causes remain OPEN. Final harness now also aborts when foreground succeeds but live active-sample handshake absent; immutable probe cannot provide it. This additional fail-closed guard has13unit checks, not a new player run; runtime attempts retain original launched-script hash.

## Eliminated
- hypothesis: Nonforeground OS window alone necessarily freezes this executable.
  evidence: Scoped191 Sanctum-to-Warden progression with zero OSforeground owned samples; historical Journey03 also completed with zero foreground samples.
- hypothesis: The historical failure is an ordinary scaled-time wait or scene-load wait at the Archive/Sanctum seam.
  evidence: QA waits use realtime;45/200/1200/1300s watchdogs are realtime and would execute if main-thread frames continue. Five regions already loaded before startup check; seam only changes region ownership. This does not eliminate native blocking/suspension.
- timestamp: 2026-11-15 (targeted Sanctum observation)
  checked: python Docs/Evidence/Phase19/191-runtime-diagnostic.py journey --label191-sanctum-01.
  found: wrapper0 SCOPED_PROGRESS_OBSERVED, planned stop after Warden; player1 intentional terminate, not normal smoke completion.540snapshots; Sanctum marker124.955s, Warden149.344s; CPU grew0 to312.3125s. At Sanctum thread snapshot108threads, no reported Suspended; OS player foreground never observed. No inherited full journey/regression rerun.
  implication: Shows progression under OS nonforeground in this attempt; refutes blanket nonforeground-implies-freeze. Does not reconstruct historical Journey02 cause. Unity callbacks/live timeScale and frame telemetry unavailable for planned early stop.
- timestamp: 2026-11-15 (focus observations)
  checked: Durable191-focus-01 external snapshots and foreground request.
  found: PlayerPID28108 HWND7277784, visible/not iconic/not hung/responsive; actual foregroundHWND1312894 PID8424 at request. SetForegroundWindow returnedfalse.96samples, none playerforeground; no minimize/restore executed.
  implication: Controls absent, valid INVALID. Do not coerce focus through other-process window/input manipulation or claim callback evidence. Existing-probe active sampling is only estimated from counter mtime; without live heartbeat strict synchronization remains unavailable, and no valid controlled experiment is claimed.
- timestamp: 2026-11-15 (targeted focus attempt)
  checked: python Docs/Evidence/Phase19/191-runtime-diagnostic.py selftest; focus --label191-focus-01.
  found: Selftest11/11 exit0. Actual focus wrapper exit2 INVALID, ABORT_INVALID_FOREGROUND after29.23s/96snapshots; owned process terminated intentionally(exit1), no minimize performed. Foreground request never satisfied verified HWND/PID controls within4s.
  implication: No controlled focus effect or callback claim possible; INVALID is retained, not performance failure or gameplay fix. External-only approach avoids build/source changes.
- timestamp: 2026-11-15 (technical initial review)
  checked: Knowledge base/project skills/process inventory.
  found: No knowledge-base.md or project skill index discovered; no Unity/Hollow/python process running at inventory time.
- timestamp: 2026-11-15 (technical code review)
  checked: DevelopmentBuildProbe.cs, .Journey.cs, FiveRegionWorld.cs, Phase16/run.py and Journey02 log.
  found: Four journey checks end at confirmed Sanctum arrival. Next step is synchronous NavMesh path then per-corner realtime45s walks, followed by realtime200s boss fight. No seam scene async load; all five regions preloaded before Ready. All QA delays realtime. Probe loop1200s and Update1300s require main-thread execution; external runner terminates at1350s with exit1. Final-only traces and memory discarded by timeout exception.
  implication: Ordinary pause/timeScale0 with continuing frames should still time out/log and finalize, so is insufficient alone. Native blocking, engine suspension, process suspension or other lack of main-thread progress remain possible; no historical samples/stacks distinguish them.
- timestamp: 2026-11-15 (focus code review)
  checked: qa_windows.py/focus_experiment.py native declarations and qa-focus-01 events.
  found: HWND callback, foreground return and HWND control args already pointer-sized; memory HANDLE explicitly cast. Missing some DWORD/BOOL restypes is hygiene, not proof of truncation. Initial foreground=false did not abort; fixed24s intervention assumed startup timing. Prior verifier requires hitch and rejects no-hitch.
  implication: Confirmed harness criteria defect; no demonstrated native pointer bug. Need typed native snapshots and separate OS vs Unity focus evidence.
- Baseline acceptance JSON SHA25681545e43632c75476c5335ef07fe510ce3bae66d6c8cde82c18ba9b4cc63ffb6; all654 referenced hashes verified.8PASS/2BLOCKED confirmed.
- timestamp: 2026-11-15 (session-manager dispatch)
  checked: Resolved debugger configuration with node C:/Users/acer/.config/opencode/gsd-core/bin/gsd-tools.cjs query resolve-model gsd-debugger (exit 0; model sonnet, profile balanced, effort xhigh).
  observed: Investigator dispatch rejected before execution: Subagent depth limit reached (1). Increase experimental.subagent_depth to allow nested subagents.
  implication: No technical investigation, runtime experiment, script modification, or validation executed by this manager. This is an orchestration blocker, not evidence about Journey02 or focus behavior. Spawn gsd-debugger directly from parent with original technical scope and constraints.

## Resolution
root_cause: Confirmed focus harness validity defects (no initialforeground guard, presumed sample window, hitch-required acceptance) and timeout telemetry loss (final-only Unity writes; runner raises before saving memory). Historical Journey02 freeze cause NOT confirmed.
fix: New191 external typed-native harness durably flushes samples, verifies HWND/PID/visibility/iconic/hung/responsiveness, aborts absent foreground/live sample handshake, separates valid no-hitch from validity; old pinned files untouched. No gameplay/probe/source/build change.
verification: Initial11 then final13selftests pass; actual focusINVALID wrapper2; scopedSanctum observation wrapper0/player1 intentional stop, not full smokePASS. PreservationPASS;32evidence references verified,20technical files pinned. No human fix confirmation or historical root-cause closure claimed.
files_changed: [Docs/Evidence/Phase19/191-runtime-diagnostic.py, Docs/Evidence/Phase19/191-analyze.py, new191evidence, .planning/debug/phase19-runtime-focus.md]
