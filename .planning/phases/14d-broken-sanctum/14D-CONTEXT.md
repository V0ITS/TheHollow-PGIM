# Phase14D — Broken Sanctum: Context

Recorded 2026-10-30 from the parent research assignment. This is a planning contract, not implementation acceptance.

## Decisions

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

## the agent's Discretion

- Derive the proposed Sanctum transform, corridor dimensions and boundary hysteresis from audited portal geometry; final collision/NavMesh/walking validation must confirm them.
- Choose narrow adapter/test structure and staged implementation plan using existing code analogs; avoid generic-framework refactoring.
- Normalize the supplied ten-gate/38-scenario requirement into a traceability checklist. The assignment did not supply the original named38-item list; report this limitation rather than claim exact transcription.

## Deferred Ideas

- Region5/Heart of the Hollow, The Unremembered integration,14E/F, new endings, full five-region world and final-boss changes.
- Automatic distance streaming, disk saves, new packages/assets, new boss balance, broad UI/animation refactors, cleanup and Windows performance/build acceptance claims.
- Manual artistic/control-feel/physical DS4 acceptance remains pending; automated virtual input is not a substitute.
