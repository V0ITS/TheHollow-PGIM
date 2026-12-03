# Plan07 — final-source regression and evidence aggregation

Completed 2026-11-07. Selected freeze: **acceptance-02**. Full14D, lifecycle and all eight earlier suites completed with actual Unity/wrapper exit0. Existing processes were inspected and allowed to finish; continuation did not rerun any completed Unity test.

| Suffix | Actual duration seconds | Exit |
|---|---:|---:|
| four-region | 76.104 | 0 |
| lifecycle | 35.575 | 0 |
| foundation | 103.750 | 0 |
| connection | 43.808 | 0 |
| three-region | 53.460 | 0 |
| dark-ui | 43.865 | 0 |
| focused | 24.524 | 0 |
| combat | 20.515 | 0 |
| enemy-parry | 21.491 | 0 |
| integrated-legacy | 88.148 | 0 |

`acceptance-02-regression-check.json` preserves original aggregate exit1: `==` in root-placement assertions was misclassified as assignment. Verifier now uses `=(?!=)`, also rejects compound assignments and whitespace-separated direct motion calls. Fifteen predicate cases plus amendment runtime edit/addition/deletion negatives pass in `acceptance-02-verifier-contract-check.json` (exit0); existing selector/runner/assertion protections retained.

Verifier-only amendment keeps the original freeze/results/logs/three TSVs immutable: 35 evidence hashes pinned by aggregate digest. Runtime, scenes/assets/metas, settings/packages and both runners must exactly match frozen inventory, including file set. Only verify.py and the allowlist's exact new narrative-document line differ. Before/after tool hashes and original evidence hashes are recorded in acceptance.json `verifierAmendment`; gameplay evidence retains its ORIGINAL sourceFingerprint. No re-freeze or forged rerun.

`acceptance-02-regression-corrected-check.json`: exit0. All38 scenarios PASS with actual process proofs. Nine gates pass; D10 document subgate remains plan08 at this point. Trace:9,155 rows, full seven-region forward/reverse sequence, no fixture placement. Focused:32 immediate rows/16 accepted recovery,4 buffered+4 rejected extended,11 buffer cases and four weapon styles. Integrated requires pose assertions and legacy Stage01–05/Core/Memory/RPG/connected-world/combo/style markers.

Preservation:4,973 baseline files,4,954 unchanged;19 exact approved modifications;0deletions;589unique asset GUIDs.5,787 external asset entries hash-identical. Full paths/hashes/byte census in corrected report. This snapshot precedes plan08 document export; report does not hash its own final bytes. Manual art/control feel/physical DS4/Windows acceptance remains pending. No14E/F.
