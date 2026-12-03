# Phase15E — Echoes of Wisdom

Review 8 November 2026 — **AUTOMATED PASS / AWAITING HUMAN REVIEW;10/10gates PASS.** Twelve acceptance-01 suites Unity/wrapper0/0; aggregate verifier0. Human narrative acceptance NOT TESTED. Closing evidence: `Docs/Evidence/Phase15E/acceptance-01-closing-check.json` (final export/hash verification).

## A. Canon audit / baseline

Verified Phase15D.2 closing hashes and eleven actual Unity results before runtime edits. Source fingerprint `886d266c69e4b4449ccac6d224d920aaa43af9a2131871a7acbf83108cd84b45`; immutable `Docs/Evidence/Phase15E/baseline.json`. Initial synchronous hashing exceeded the tool's 120s timeout before writing a baseline; background rerun completed exit0. Prior15D.2 remains PARTIAL (wet-specific Foley absent); its evidence is preserved.

English text is stored in six MemoryEchoDefinition ScriptableObjects, ArchiveReconstructionDefinition clues, Stage01–05 progress constants/properties and the existing HUD. No localization framework. PlayerMemory owns collected IDs/abilities/flags and ordered Journal entries; pickup uses StageInteraction authoritative current target, 2.5m radius, raycast LOS, active-region target binding. Existing OnInteracted confirmation cue and three-second title notice remain the sole pickup presentation. Restore publishes OnChanged without pickup audio. Journal pauses via existing Inventory and remains optional reading.

### Coverage matrix and exact dependencies

| Region | Existing canon / ID | Theme and integration | Dependencies / progression risk |
|---|---|---|---|
| Forsaken | The Guardian's Last Stand; `echo.guardian-last-stand`; unnamed guardian, not asserted to be Warden | Courage through a shaking hand after a missed parry; optional reflection on existing entry | Preserve `ability.echo-counter`, `memory.guardian-oath`, key/gate/checkpoints. Add presentation-only field; no new pickup. |
| Drowned | The Drowned Bells; `echo.drowned-bells`; sluice keeper describes inflow → empty basin → hoist | Patience: trace the water before trying again | Preserve `memory.drowned-bells`, lever order II/I/III and penalty-free reset; original clue unchanged. |
| Archive | The First Seal `echo.archive.first-seal`; The Forgotten Names `echo.archive.forgotten-names`; The Last Guardian `echo.archive.last-guardian` | Three short reflections: protective walls, a life behind a name, understanding a costly oath without inheriting it | All three original flags/reconstruction references and Shield/Eye/Flame clues retained. No change to three-fragment requirement or symbol order. |
| Sanctum | Warden revelation, two-phase encounter, Guardian Blade; no Sanctum Echo definition/pickup | The Forgotten Promise: contextual Ethan reflection appended to collected Last Guardian entry only while HUD is bound to defeated Sanctum | Read-only `Stage04Progress.BossDefeated` plus existing entry ID. No reward/ledger/event or checkpoint mutation. Context disappears on rollback or leaving Sanctum; returns on revisit after committed victory. |
| Heart | Names Beneath the Stone; ID and flag `memory.heart.witness`; stranger chooses freely | The Weight of Choice is a subheading within existing optional reflection | Keep title/lore/pickup/optional revelation clause. Neither reflection nor HeartWitness gates boss/ending. |

Canon conflict isolated: the proposed Warden confession about protection becoming a prison could contradict ArchiveShield. It is **not** attributed as new historical dialogue. Adaptation is explicitly Ethan's interpretation after the encounter: understanding fear does not surrender a successor's freedom. Original Warden revelation remains byte-for-byte intact. Original six lore strings, names, descriptions, source, categories, IDs, abilities, flags and reconstruction clues remain intact.

Actual resident paths from FiveRegionWorld: `World14B/ForsakenRegion.unity` (`OptionalGuardianMemory`), `World14C/DrownedThroughRegion.unity` (`DrownedBellsEcho`, `Sluice diagram`, conduits), `World14D/ArchiveThroughRegion.unity` (Shield/Eye/FlameMemory, glyphs, books), `World14E/SanctumThroughRegion.unity` (broken-oath approach, columns/statues), `World14E/HeartRegion.unity` (`HeartWitnessEcho`, broken-name runes). All paths are beneath `Assets/_Project/`. Their existing layout and transforms are preserved by hash; runtime focused tests collect each existing pickup through its regional interaction owner.

## B–E. Integration design and implemented scope

- Add one serialized optional `reflection` string to the existing definition. Existing JournalText appends it after intact lore/clues under “Ethan's reflection”; no second Journal, automatic panel, or new collectible.
- Sanctum contextual note is presentation derived from current stage and existing defeated state. It is intentionally not a permanent unlocked entry. Legacy Stage04 can show it if the carried ArchiveFlame entry exists; world-mode Archive progression already requires that entry.
- Seal and Release retain their complete original outcome/preview text as prefixes. Short additions acknowledge Seal's personal cost and Release's uncertainty/loss; no moral label or third outcome. Confirmation/cancel/held-input/unlock/snapshot/audio logic unchanged.
- Existing dark UI ending panel grows from400 to460 logical pixels; revelation/consequence areas140/120, buttons move down60. Same styling, width and input actions. This accommodates the original optional revelation clauses plus additions; manual visual reading remains required.
- Environmental storytelling uses existing guardian marker, sluice infrastructure, Archive books/glyphs, Sanctum `Approach_BrokenOath`/broken columns/statues, Heart `BrokenNameRune`/WitnessShard. **Zero scene edits or new props/lights/particles.** References motivate the reflections; no claim of new environmental construction.
- New reflection field lives on existing assets. Legacy generation preserves existing assets and will not overwrite the field; clean-room regeneration from missing assets is not this phase's workflow.

### Implemented optional text (English, matching existing game text)

| Existing entry | Appended Ethan reflection |
|---|---|
| The Guardian's Last Stand | My hand still shakes after a missed parry. His memory offers no promise that it will stop; only a way to face the next blow. |
| The Drowned Bells | The latches release, and the water returns. Before I pull again, I can trace where it enters. The mechanism gives me time to look. |
| The First Seal | From outside, these walls might look like cruelty. The first account remembers what they were built to keep from reaching home. |
| The Forgotten Names | A name in a record once belonged to someone who could answer it. I cannot recover their whole life, but I can read more than their final fear. |
| The Last Guardian | His watch cost more than these few lines can hold. Understanding why he stayed does not make his oath mine. |
| Names Beneath the Stone | The Weight of Choice — Fear shaped the hands that carved these names, and the decisions that followed. Whatever I choose at the seal will reach people I will never meet. |

**The Forgotten Promise — Ethan, after the Warden** (contextual addition to Last Guardian): “He kept the darkness below. I can understand the fear behind his vigil without surrendering my choice to it. Protecting the world need not mean choosing for everyone who follows.”

Ending additions after complete original text: Seal preview “Protection will cost him the life he could have lived above.”; Seal completion “He can still mourn the life beyond these stones.”; Release preview “Freedom cannot promise what comes after it.”; Release completion “The open sky offers no answer to that loss.” No original outcome clause is removed or softened into a different outcome.

## F. Verification

Acceptance-01 completed:15focused categories,19world scenarios,15journey scenarios/16,892trace rows. All ten gates PASS: canon audit; Forsaken; Drowned; Archive; Sanctum; Heart; Journal/Memory integrity; ending consistency; required regressions; preservation. Manual review remains separate.

| Suite | Unity / wrapper |
|---|---|
|15E focused|0 / 0|
|14E five-region|0 / 0|
|14E lifecycle|0 / 0|
|14F journey|0 / 0|
|15A Dark UI|0 / 0|
|15B Attack/Parry|0 / 0|
|15D polish|0 / 0|
|15D.1 audio|0 / 0|
|15D.2 combat/boss audio|0 / 0|
|Combat|0 / 0|
|EnemyParry|0 / 0|
|Integrated legacy|0 / 0|

Every accepted before/after fingerprint matches `707d4092230720f9d3d58fdef3ffd2bbaa14bc2ea04b6501d3090865cef4793a`; log hashes/markers verified. `acceptance-01-review.json` persisted after read-only status checks; no Unity reruns needed for documentation closure. Full success marker is authorized only after closing verifier succeeds.

Exploratory `focused-01`: Unity1/wrapper1,243.62s; categories01–09 and Journal input passed, then fixture expected a fresh commit at the checkpoint already activated by its own placement. Existing same-checkpoint no-autosave behavior correctly returned false. Fixture now accepts the already-current checkpoint or a successful distinct commit; production checkpoint code untouched. Historical failed run retained; resolved by focused-02 below.

`focused-02`: Unity0/wrapper0,122.03s;15named15E categories plus two setup checks and actual keyboard Journal journey. Immutable source `707d4092230720f9d3d58fdef3ffd2bbaa14bc2ea04b6501d3090865cef4793a`. Full acceptance batch runs this focused suite again plus eleven mandatory integration/regression suites on the same frozen source. Category14 focused checks region reentry/ownership; **physical traversal evidence comes from fresh full14E and journey14F**, not fixture teleports.

### Fifteen focused categories and dependency coverage

| Category | Focused evidence | Additional mandatory regression |
|---|---|---|
|1 IDs | Six distinct original IDs; no new definitions | Static asset reconstruction |
|2 Existing memory | Original effects/title; all reconstruction clues | Integrated legacy Memory/Archive |
|3 Availability | Six available initial pickups; no Sanctum collectible |14E/14F world |
|4 Optional pickup | No proximity auto-collect; range/LOS/pause denial | Memory/interaction legacy; Heart boss without witness |
|5 Journal creation | Each authoritative region pickup displays intact lore and reflection |15A UI / keyboard Journal journey |
|6 Dedup | Repeat collection rejected, single ordered entry | Memory legacy |
|7 Checkpoint rollback | Uncommitted Guardian removed, ability restored to locked, pickup reavailable |14E lifecycle /14F |
|8 Snapshot restore | Duplicate input array collapses; distinct commit survives restart |14E actual Heart unload/reload |
|9 Audio dedup | Seven successful pickups including recollection; no restore/repeat cues |15D/15D.1/15D.2 |
|10 Regional context | Sanctum note after defeat, absent before/after rollback/outside Sanctum; restored after commit | Current target owner checks |
|11 Boss progression | No sword/completion granted by reflection; final boss defeated without witness |14F real-input two-phase boss fights; integrated legacy |
|12 Ending conditions | Locked preboss; preview/cancel/confirm, explicit checkpoint and rollback |14E lifecycle;15D.2 ending audio |
|13 Ending consistency | Original consequences plus cost/uncertainty, exactly two outcomes | Source reconstruction proves conditions unchanged |
|14 Five regions | Reentry ownership and no extra loads | Fresh14E forward/reverse route and14F continuous trace |
|15 Authority | One player/camera/listener/input/HUD/session |14F census on every sampled frame |

All requested suites are affected by shared definition/HUD/ending presentation or are mandatory world/combat integration coverage. Regression assertions are preserved; routing is changed only to write fresh Phase15E evidence. No previous-source test is counted as current acceptance.

## Performance — focused measurement

- Six existing definitions / six pickups; zero new definitions, pickups, GameObjects, audio triggers, lights or particles. Existing10AudioSources,23particles,37lights/one shadow measured. Scene/assets untouched.
- Reflection payload801UTF-8 bytes/799characters (893bytes including serialized YAML field lines). One optional string field per existing definition; contextual Sanctum string is a constant read by JournalText. No Update observer/event/FindObjects query added to runtime.
- `GC.GetAllocatedBytesForCurrentThread()` returned0for both old reconstructed Journal expression and new JournalText over1,000calls in this Editor. **This is non-diagnostic, not proof of zero UI allocations**: both paths concatenate strings. Journal rendering retains existing on-demand string construction; extra prose increases transient output size. No idle narrative polling was introduced. Precise Unity-profiler per-call GC attribution remains unverified.
- Measured actual Journal output in `journal-payload-measurement.json`: additional final-string UTF-16 payload256–380bytes per standard entry;712bytes for contextual Sanctum entry including its ordinary reflection. Total visible text499–606characters ordinarily,776in Sanctum. These are payload lengths, excluding managed headers/intermediate concatenations; existing scroll view handles longer entries. No claim of zero rendering allocation.
- Focused Editor load times3968.82/557.38/380.29/485.00/636.58ms; allocated491,211,611bytes/reserved1,006,903,296bytes at end.529wall-clock samples,median9.73ms/P9528.73ms. These are warm/cache/machine-sensitive Editor observations, **not Windows FPS or measured causal load cost**. Fresh journey metrics will provide the comparable full-session observation.

## Manual narrative review checklist — NOT TESTED

- Read all six entries in context, using keyboard/mouse and physical controller; confirm scroll, font and contrast at target resolutions.
- Decide whether the guardian's shaking-hand reflection conveys perseverance naturally and the sluice reflection leaves the original causal clue clear.
- Read the three Archive accounts together; confirm empathy does not imply endorsement or rewrite the entity's danger.
- Defeat Warden, open collected The Last Guardian in Sanctum, then revisit/rollback; evaluate Ethan's attribution and the protection-versus-control theme. Do not interpret this as a newly discovered verbatim Warden confession.
- Read Names Beneath the Stone and its Weight of Choice reflection; confirm it remains optional before final boss.
- Inspect both preview and completion panels with all optional revelation clauses; verify no clipped text at target resolutions and no prescriptive “good/bad” framing.
- Review existing props as context; no new environmental art claimed. Human emotional/narrative quality and listening acceptance remain separate from automated correctness.

## Deferred scope

First-person Warden confession and separate Sanctum pickup are not implemented. No new props, audio, morality system, permanent save/load, Phase15F or Windows release package. Wet-specific Foley and dedicated boss/ending music remain prior polish backlog. Physical device QA and Windows profiling remain NOT TESTED.

## Final preservation and comparable journey observation

Final aggregate preservation exit0:5,769baseline files/5,748unchanged/no deletions;24scenes,67prefabs,79FBX,18audio clips,635original metas,87materials and input asset unchanged.636unique GUIDs;244external audio-source files and5,787other external entries unchanged. Six definition assets reconstruct exactly after removing reflection lines (893serialized UTF-8 bytes). Template intact. Runtime/gameplay and regression reconstruction PASS. Closing verifier repeats preservation after document export.

Acceptance journey: allocated495,617,208/reserved1,006,903,296bytes;16,941Editor wall intervals,median10.3544ms/P9516.8099ms. Region load2571.033/311.3804/280.6931/222.4083/327.7245ms.4,934renderers/4,648enabled,37lights/one shadow,10enemy brains/two bosses/one authority set. Compared with15D.2, allocated rises1,452,423bytes while reserved decreases268,500,992bytes; wall times also differ. These are observations across different Editor processes, **not causal narrative/audio cost or Windows FPS**; controlled profiling deferred to authorized15F.
