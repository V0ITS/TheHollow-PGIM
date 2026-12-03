# Phase14F — End-to-end QA & world stabilization

**Review 7 November 2026: 10/10 gate otomatis PASS; awaiting_human_verify.** Fresh journey15/15scenario, Unity/wrapper0; aggregate0. Manual14D/14E/14F tetap `NOT TESTED`. Scene: `Assets/_Project/World14E/FiveRegions.unity`, Unity6000.6.4f1. Scope berhenti setelah14F.

## Audit awal dan bukti

- `python Docs/Evidence/Phase14E/verify.py frozen --label acceptance-01`: exit0, fingerprint `40b77f761ce74e5401e59b632b8cc48c7ea2dc318c84125c1590e6df6d2623f6` cocok sebelum perubahan.
- `python Docs/Evidence/Phase14F/verify.py baseline`: exit0. Closing acceptance/hash dokumen cocok,51berkas evidence asli cocok;11hasil Unity14E exit0 dan log/marker/source before-after valid. Preflight tidak menemukan Editor yang menghalangi. Manifest immutable: `Docs/Evidence/Phase14F/baseline.json`.
- Existing14E: rute input fisik memakai injeksi defeat Warden; combat dan lifecycle memakai fixture independen.14F menambahkan perjalanan stateful untuk menutup celah itu.
- Existing runtime checkpoint sesuai laporan: checkpoint berbeda commit seluruh timeline; checkpoint sama tidak autosave; death/restart restore snapshot; ending confirm bukan commit. Snapshot runtime bukan save disk.
- Dokumen narasi masih berstatus proposal dengan referensi historis14D. The Forgotten Promise/Weight of Choice/morality/framework baru tetap deferred. GDD mempunyai satu klaim final boss legacy yang kedaluwarsa terhadap14E; review dokumentasi diperlukan, bukan bukti regresi runtime.

## Metode dan batas automation

`FiveRegionChecks.RunJourney` memakai scene produksi dan coordinator existing. Gerakan memakai virtual Gamepad melalui InputSystem dan CharacterController; interaksi Square, attack R2, aim stick, inventory/journal keyboard dan modal melalui input produksi. Tidak ada teleport antardaerah atau damage lethal langsung pada boss dalam driver journey. Snapshot restore/restart boleh memindahkan pemain ke checkpoint sesuai gameplay.

**Fixture eksplisit:** invulnerability panjang pada pemain untuk mengisolasi progression/traversal dari skill survival; pemilihan stance dari NavMesh; pembacaan state FSM untuk driver; commit checkpoint berbeda melalui API untuk fixture pre-ending victory. Ini bukan playthrough setara pemain manusia, pengujian kesulitan, atau bukti feel kontrol. Pertahanan/damage aktual, parry/dodge/Echo dan empat senjata berasal dari regresi terverifikasi dengan dependency hash. Tidak ada bonus damage/balance/loot mock untuk journey.

Trace `journey.tsv` mencatat frame,epoch restore,segment,region,player/camera position,grounded,6authority counts,checkpoint danHP. Continuity diperiksa di setiap frame dalam epoch; restart diberi batas epoch eksplisit. Assertion gagal menghentikan proses. Geometry/NavMesh/checkpoint-support existing initialization juga dijalankan.

## Peta regression dan acceptance

| Gate | Bukti wajib | Status |
|---|---|---|
| 1 Initialization | Fresh journey initialization/authority/preload | PASS |
| 2 E2E progression | Stage1–3 input, Warden,Guardian,Heart,Unremembered,endings | PASS |
| 3 Traversal/backtracking | Fresh continuous forward/reverse trace +14E geometry | PASS |
| 4 Combat | Fresh boss attacks + unchanged14D/14E/15B/core regression | PASS |
| 5 Both bosses | Fresh two-phase defeats + pattern/defense fixtures14D/14E | PASS |
| 6 Checkpoints | Fresh ending rollback +14D timeline/14E lifecycle | PASS |
| 7 Seal/Release | Independent input preview/cancel/confirm/restart/repeat | PASS |
| 8 UI/input | Per-frame ownership,journal/modal,input +15A regression | PASS |
| 9 Regressions | Verify exact dependency hashes and historical evidence | PASS |
| 10 Preservation | No deletion,allowlisted changes,GUID/external/template | PASS |

Reusable evidence coverage:14D checks Warden strikes,parry/dodge/Echo,arena,reward full-inventory retry,duplicate EXP,rollback before/after reward commit,equipment/EXP/memory/energy snapshot,death/unload/observers.14E checks Unremembered280/DEF2/three patterns/Pulse,death/respawn,all four weapon cancel,committed ending restart/death/reload.15B checks100ms buffer,.20active/.25recovery/1s cooldown,action locks,death interruption and stale-hit/dedup protections. Combat/EnemyParry/integrated legacy cover basic/heavy/Wide Slash,LOS,collision,damage,combo,memory and existing stages. Inheritance is permitted only while original dependencies remain byte-identical, apart from explicitly reconstructed additive Editor dispatch/routing; affected suites must be rerun after runtime changes.

## Commands, failures, and results

Every fresh Unity command is stored exactly in `<label>-launch.json`/`<label>-result.json`; full log hash and actual process exit accompany it. No gameplay defect was established; only the waypoint test-driver defect below required correction.

`journey-01`: Unity1/wrapper1,source before/after identik. Delapan scenario lewat hingga HeartWitness/journal. Failure `walk timeout (12,-9.97,421.47) -> (12,-9.98,422)` karena driver traversal mencoba mencapai pusat arena ketika boss aktif menghalangi. Root cause: waypoint harness belum beralih ke combat pada ambang arena. Fix hanya waypoint Heart local32→24 untuk first fight/refight; runtime/collider/balance utuh. Rerun affected sequential journey `journey-02`: Unity0/wrapper0,15/15scenario PASS termasuk kedua Heart fights dan reverse traversal. Tidak ada retry tanpa diagnosis.

| Actual command | Exit | Evidence |
|---|---:|---|
| `python Docs/Evidence/Phase14F/verify.py baseline` | 0 | baseline.json; historical51hash/11Unity results |
| `powershell.exe -NoProfile -File Docs/Evidence/Phase14F/run.ps1 -Label journey-01` | 1 (Unity1) | journey-01.log/result; retained failure |
| `powershell.exe -NoProfile -File Docs/Evidence/Phase14F/run.ps1 -Label journey-02` | 0 (Unity0) | journey-02.log/result/assertions/trace/metrics |
| `python Docs/Evidence/Phase14F/verify.py dependencies` | 0 | 1,158original source files identical; one Editor dispatch reconstructed |
| `python Docs/Evidence/Phase14F/verify.py aggregate journey-02` | 0 | journey-02-acceptance.json;15scenarios/10gates |

Actual Unity executable `D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe`, arguments `-batchmode -projectPath "D:/the hollow" -executeMethod TheHollowBelow.Editor.FiveRegionChecks.RunJourney -logFile "D:/the hollow/Docs/Evidence/Phase14F/journey-02.log" -hollow14F -hollowRun journey-02`. Accepted source before/after: `4961406f778ededbd28bc3585f71d7e21b0e9d61681dc4b30196d0b688e9f090`.

### Fresh outcomes

- Stage1: input inspect/key/unlock,physical completion; Stage2: input leverII/I/III,Iron Sword,physical completion; Stage3: input Memory Echo pickups/symbolShield/Eye/Flame,physical completion.
- Warden: real movement/aim/R2 damage,two phases,one transition,HUD,EXP25,dead NavMesh teardown; Guardian obtained by Square,one item/no repeat. Heart arrival retains timeline.
- Unremembered:280HP/DEF2,two phases and real-input victory,EXP25,ending unlock. Seal preview/cancel/confirm,modal input block,no duplicate execution,correct core; Cross Restart restores approach snapshot,inventory/equipment/EXP/memories/energy and living boss.
- Real-input second Unremembered victory,then explicit distinct-checkpoint pre-ending snapshot fixture. Release independently preview/cancel/confirm/focus/repeat; Restart rolls back ending but preserves committed victory. Committed **completed** ending death/restart/reload is inherited14E lifecycle, not fresh journey.
- HeartWitness `memory.heart.witness`/“Names Beneath the Stone” collected using input; journal reached/navigated through keyboard,content accessible,dedup enforced,modal blocks attack/parry.
-16,894trace rows: Forsaken→Drowned→Archive→Sanctum→Heart→Sanctum→Archive→Drowned→Forsaken. Max contiguous player step0.187868m,camera0.078501m; no missing frame inside continuity epochs. Checkpoint restores explicitly start new epochs. Six authority counts each1 throughout; loadCount5; retained progression,both boss victories and single Guardian after reverse.
- Floor/clearance/NavMesh seams/spawn checks pass; traces cover camera continuity/framing,not artistic occlusion acceptance. Existing regression handles combat damage and adversarial lifecycle cases; human checklist remains unpassed.

## Performance interpretation

14E reference: Heart load140.701ms; allocated after load481,765,264bytes/final486,547,046; reserved1,273,241,600;37lights/1shadow;9activeEnemyBrain/2bosses;wall-frame median2.3011ms/P954.0099ms under fixed1/60simulation. Journey adds per-frame census/trace and different work, so its wall timing is **not an equivalent workload**. Neither number is rendered FPS or Windows executable performance.

Fresh14F load per region760.829/113.174/94.061/77.832/79.524ms; allocated after fifth480,596,655bytes,final486,121,535bytes (~486.12MB);reserved1,004,740,608bytes (~1.00GB).16,939wall samples median2.5963ms/P954.2674ms.37lights/1shadow,2bosses,1HUD/1session;4,934renderers/4,648enabled and10activeEnemyBrain at final census.

Investigation of differences: final workload14F is in Forsaken after stateful reverse route;14E Metrics follows lifecycle fixtures ending in Heart after an unload/reload/reset. Thus +1enemy/+12renderers is a different resident/defeat state census, not evidence of duplicated ownership; every journey frame asserts one player/camera/listener/input/HUD/session. Original assets,coordinator,population/runtime are byte-identical; no extra runtime content added. Higher wall median ~12.8% andP95~6.4% includes repeated object censuses/string trace allocations and different combat/route work. Load/allocated memory show no meaningful regression; lower load/reservation are Editor observations,not an optimization claim. No runtime optimization warranted. Equivalent Windows/visible-frame benchmark remains future work.

## Preservation and documentation

Baseline5,358files; no deletion.1,159original source entries:1,158byte-identical plus one Editor harness with four additive dispatch/routing hooks whose original bytes are reconstructed and hash-checked. Two new Editor files (.cs/.meta). Runtime,production/World14A–14E scenes,assets,existing GUIDs,licenses,input mappings,settings/packages untouched.606unique GUIDs (one new Editor meta);5,787external entries identical. Final closing report records post-documentation hashes/census; generated Editor csproj is allowed.

GDD review changes status and corrects stale final-boss UI wording against already-implemented14E. **No implemented gameplay/design changed in14F.** Per repository documentation maintenance, source/PDF is synchronized and exported to the same filenames; diagram behavior unchanged,original template preserved,GDD not final. QA report/state/progress link to this evidence; no clone,backup archive,asset duplication,external folder or global cache cleanup.

## Manual playtest — practical checklist

Open `World14E/FiveRegions.unity`, press Play. Use normal health and controls, no QA driver. Record tester/date/device, expected vs actual, region/position or nearby landmark and reproduction steps for failures. Set status to `PASS`, `FAIL`, or `NOT TESTED`; keep unexecuted checks unchanged. Windows executable performance is separate future validation.

| Item | Procedure / expectation | Status |
|---|---|---|
| Full route | Forsaken key/gate → Drowned II/I/III+sword → Archive fragments/Shield/Eye/Flame → Warden+Guardian → Heart+boss; walk back through all regions; no teleport/stuck seams | NOT TESTED |
| Keyboard/mouse | WASD,aim,attack/heavy,dodge,F parry,R Echo,E interaction,Tab inventory,Esc/Enter; correct hints | NOT TESTED |
| DS4 USB | Physical DS4 connected by USB; move/aim,R2/R1,Cross,L1,L2,Square,Touchpad,Options; focus/reconnect | NOT TESTED |
| DS4 Bluetooth | Repeat with physical Bluetooth DS4; check latency,hints,focus/reconnect | NOT TESTED |
| Camera movement | Walk corners,seams,ramps,arena edges and backtrack; Ethan readable, no abrupt camera motion | NOT TESTED |
| Camera occlusion | Inspect walls/props overhead; no persistent hidden player or camera penetration | NOT TESTED |
| Combat responsiveness | All four weapons,basic/heavy/Wide Slash,dodge,hit feedback,LOS/collision; natural control | NOT TESTED |
| Attack-to-parry feel | Sword cancel and heavy-weapon protected startup/active then recovery; failed inputs understandable | NOT TESTED |
| Boss telegraphs | Both phases of both bosses; identify parryable vs non-parryable strikes, safe dodge and arena bounds | NOT TESTED |
| Animation | Attack,cancel,parry,dodge,hit,death/respawn,boss transitions; no visible stuck pose | NOT TESTED |
| Sound effects | Weapon impacts,parry,dodge,pickups,death and modal cues; timing and volume | NOT TESTED |
| Music transitions | All region crossings,boss engagement/defeat,ending and restart; no stuck/overlapping layers | NOT TESTED |
| Lighting | All five regions incl. ramps,doors,arena and ending; navigable without losing atmosphere | NOT TESTED |
| Low-poly consistency | Models,materials,props,VFX across regions; true3D/isometric dark fantasy coherence | NOT TESTED |
| UI readability | HP,EXP,energy,equipment,journal,objectives,boss bar,feedback at target display sizes | NOT TESTED |
| Modal UX | Inventory,journal,pause,death,ending focus; no gameplay leak; keyboard and gamepad | NOT TESTED |
| Checkpoint/restart | Die before/after a different checkpoint; same checkpoint does not autosave; coherent loadout/EXP/memory | NOT TESTED |
| Guardian Blade | Defeat Warden,pick up/equip; one reward; restart before commit rolls back, after commit retains | NOT TESTED |
| Seal presentation | Unlock,preview,cancel,confirm; Ethan stays,seal contains entity/names endure; deliberate restart rolls back | NOT TESTED |
| Release presentation | From restored pre-ending state,preview,cancel,confirm; Ethan escapes/entity released; correct restart | NOT TESTED |
| Overall experience | Full uninterrupted human session; comprehension,pacing,challenge,comfort and ending clarity | NOT TESTED |

## Remaining release-critical work

- Permanent disk save/load is **release-critical subsequent work**, including versioning/corruption/restart-process persistence; not implemented in14F. Runtime snapshots end with the process.
- Human acceptance14D/14E/14F,physical DS4 USB/Bluetooth,visual/audio/gameplay feel remain pending.
- Actual Windows build performance and packaging remain pending; no release readiness claim.
- Optional narrative additions deferred. GDD remains a maintained working document, not final.
- Stop after14F; require explicit approval before15C,polish,save/load implementation or release packaging.
