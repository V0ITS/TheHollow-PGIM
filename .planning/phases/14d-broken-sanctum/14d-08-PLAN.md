---
phase: 14d-broken-sanctum
plan: "08"
type: execute
wave: 8
depends_on: [14d-07]
files_modified:
  - Docs/PHASE14D_FOUR_REGIONS_WARDEN.md
  - DEVELOPMENT_PROGRESS.md
  - .planning/STATE.md
  - Docs/GAME_DESIGN_DOCUMENT.md
  - Docs/build_gdd.py
  - Docs/GDD_FLOWCHART.png
  - Game-Design-Document-The-Hollow-Below.pdf
  - Docs/Evidence/Phase14D/verify.py
  - Docs/Evidence/Phase14D/acceptance.json
autonomous: true
requirements: [14D-S01, 14D-S07, 14D-S08, 14D-S19, 14D-S20, 14D-S26, 14D-S32, 14D-S38]
must_haves:
  truths:
    - "User receives the updated existing GDD PDF with image flowchart and truthful tested scope."
    - "Implemented four-region results are distinguished from legacy five-scene campaign and pending manual checks."
    - "Original template and protected project files remain unchanged after final export."
  artifacts:
    - path: Game-Design-Document-The-Hollow-Below.pdf
      provides: "Mandatory final user deliverable, inspected pages/text/images"
    - path: Docs/GDD_FLOWCHART.png
      provides: "Box/decision/labeled-arrow image embedded in final PDF"
    - path: Docs/PHASE14D_FOUR_REGIONS_WARDEN.md
      provides: "Ten gates/38 scenarios with actual evidence and manual pending"
  key_links:
    - from: Docs/GAME_DESIGN_DOCUMENT.md
      to: Game-Design-Document-The-Hollow-Below.pdf
      via: "python Docs/build_gdd.py plus actual PDF validation"
    - from: Docs/Evidence/Phase14D/acceptance.json
      to: Docs/PHASE14D_FOUR_REGIONS_WARDEN.md
      via: "Only actual results become completion claims"
---
<objective>Close preservation/docs/GDD handoff per D-01/D-06/D-07/D-10 and AGENTS. Parent owns this mandatory final step; no gameplay beyond14D and no documentation-only Unity launch.</objective>
<execution_context>@C:/Users/acer/.config/opencode/gsd-core/workflows/execute-plan.md</execution_context>
<context>
@AGENTS.md
@.planning/phases/14d-broken-sanctum/14d-SOURCE-AUDIT.md
@.planning/phases/14d-broken-sanctum/14d-07-SUMMARY.md
</context>
<tasks>
<task type="auto">
<name>Task1: Synchronize final results and pending manual handoff</name>
<files>Docs/PHASE14D_FOUR_REGIONS_WARDEN.md, DEVELOPMENT_PROGRESS.md, .planning/STATE.md, Docs/GAME_DESIGN_DOCUMENT.md</files>
<read_first>AGENTS.md; listed docs; Docs/Evidence/Phase14D/acceptance.json; .planning/phases/14d-broken-sanctum/14d-07-SUMMARY.md</read_first>
<action>Review actual results, not planned claims. Preserve initial audit provenance but add current implementation status, exact artifacts/symbols/final measured fourth transform/connector, ten gate table and38 IDs linking run labels/assertions/exits/log hashes. Record fixes/failures, exact file/GUID/storage census, remaining issues and no performance/build acceptance. Update current progress/state by scoped edits, preserving historical entries as historical; current14D authorization supersedes old stops but does not authorize14E/F. Document world death/restart checkpoint timeline: before post-victory commit boss/loot/EXP roll back together; after commit at a DIFFERENT checkpoint they persist together; same active checkpoint is not autosave. Describe one shared owner set and explicit four-region route vs separate legacy five-scene campaign, no fifth physical link/final-boss integration/new ending. GDD review date/status reflects actual evidence; planning itself introduced no implemented design. If tests fail, report failure/pending and do not describe connection as verified.

Add concrete manual checklist: open World14D/FourRegions in Editor, normal forward/reverse control feel/camera/occlusion/corridor readability, Warden windups/phase/defeat bar, inventory Guardian+4, pre/post-commit retry behavior, physical DS4 USB/Bluetooth and four-weapon recovery parry, visual motion/art/audio and Windows profiling. These remain PENDING, not substitutes for automated assertions; no blocking human task prevents honest documentation export.</action>
<acceptance_criteria>Report/progress/state/GDD agree with evidence; implemented/target/backlog/manual-pending clearly separated; STOP14D explicit.</acceptance_criteria>
<verify><automated>python Docs/Evidence/Phase14D/verify.py regression --label acceptance-01; python Docs/Evidence/Phase14D/verify.py preserve</automated><human-check>Manual art/control feel/physical DS4/Windows performance checklist remains pending for user, not claimed passed.</human-check></verify>
<done>Source docs synchronized truthfully without overwriting historical reports or inventing features.</done>
</task>
<task type="auto">
<name>Task2: Export existing GDD PDF, inspect and close final preservation</name>
<files>Docs/build_gdd.py, Docs/GDD_FLOWCHART.png, Game-Design-Document-The-Hollow-Below.pdf, Docs/Evidence/Phase14D/verify.py, Docs/Evidence/Phase14D/acceptance.json</files>
<read_first>Docs/build_gdd.py; Docs/GAME_DESIGN_DOCUMENT.md; Docs/Evidence/Phase14D/baseline.json schema/template hash</read_first>
<action>Update generator's diagram only to reflect verified current flow, retaining boxes/decision diamonds/labeled arrows and clear distinction between four-region prototype and legacy campaign. Preserve both original endings as legacy behavior, no new endgame design. Reuse existing PNG/PDF names, no version copies/screenshots/archives. Run python Docs/build_gdd.py using installed ReportLab/PyMuPDF, no installation. Extend verifier docs mode to inspect PDF opens, page count positive, extracted text includes updated status/four-region route/checkpoint/manual-pending distinctions, embedded images present and GDD_FLOWCHART image exists/decodes. Inspect generated PDF/flowchart using read tool; record page count, text/image findings and hashes in compact14D evidence. Original Game-Design-Document-Template.pdf must match baseline exactly.

Run final verifier after doc export: current source fingerprint unchanged from accepted runs, all38 scenario proofs plus ten gate subchecks present, only approved documentation outputs modified, baseline0deletions and historical evidence preserved. Self-generated manifest/result files need an explicit nonrecursive output-hash policy, not a false claim that a file hashes its own final bytes. Record final storage snapshot timing and census. Set D10 automated handoff complete only after PDF checks; overall status awaiting_human_verify remains when manual items pending. Emit HOLLOW_PHASE14D_FOUR_REGIONS_WARDEN_OK only for passed automated criteria; never imply human acceptance. If runtime blockers persist, export truthful failure/pending GDD and omit final success marker. No Unity run for doc-only changes.</action>
<acceptance_criteria>Existing root PDF rebuilt and inspected for pages/text/images; template unchanged; final automated gate status supported by actual evidence, manual pending explicit.</acceptance_criteria>
<verify><automated>python Docs/build_gdd.py; python Docs/Evidence/Phase14D/verify.py docs; python Docs/Evidence/Phase14D/verify.py final --label acceptance-01</automated></verify>
<done>Mandatory PDF/PNG/source/report delivered at original names; final preservation documented, no14E/F started.</done>
</task>
</tasks>
<threat_model>
| Boundary | Description |
|---|---|
| evidence→user documentation | Unsupported acceptance claims mislead handoff |
| export→existing PDF/template | Wrong destination could destroy original template |
| Threat ID | Category | Component | Disposition | Mitigation Plan |
|---|---|---|---|---|
| T-14D-16 | Repudiation | final report/GDD | mitigate | Evidence-linked status, manual pending, separate prototype/legacy scope |
| T-14D-17 | Tampering | PDF generator | mitigate | Fixed existing output paths, template baseline hash, PDF text/image validation |
</threat_model>
<verification>GDD export, actual PDF/flowchart inspection and final38+10/evidence/preservation check; no gameplay rerun for docs.</verification>
<success_criteria>User deliverable PDF exists and is truthful; all automated results traceable, manual acceptance pending, STOP14D.</success_criteria>
<output>Create `.planning/phases/14d-broken-sanctum/14d-08-SUMMARY.md`; parent reports final paths/results/pending items; no commit.</output>
