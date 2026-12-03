# Phase12B.5 — Natural Humanoid Animation Overhaul

## Kelanjutan Phase12B.5A
Audit gabungan dan integrasi directional locomotion diotorisasi pengguna setelah milestone di bawah. Laporan aktif: `Docs/PHASE12B5A_COMBINED_ANIMATION_INTEGRATION.md`. Audit180 clips/74 previews exit0; delapan Kevin in-place dipilih untuk locomotion, dengan walk/idle/Sword Quaternius dipertahankan. Locomotion run2 exit0; final integrated/regressions masih berjalan. Status12B5 di bawah adalah catatan milestone sebelumnya, bukan pembatalan otorisasi12B5A. Human visual acceptance tetap pending.

**Status aktif: milestone integrasi parsial selesai diimplementasikan dan divalidasi otomatis. Idle/locomotion maju dan Sword A/B/C terintegrasi; final integrated graphics + lima regresi terpisah seluruhnya exit0. Human visual acceptance pending. Bukan penyelesaian penuh Phase12B.5. STOP; Phase12C/D tidak dimulai.**

## Otorisasi milestone parsial (menggantikan status gate audit di bawah)

Pengguna menyetujui idle, locomotion maju dan Sword A/B/C setelah pemeriksaan visual/timing. Greatsword, Battle Axe, dodge dan motion lain yang belum layak tetap procedural. Roll tidak dipercepat ke dodge. Seluruh gameplay authority/timing/input dan aset karakter existing dipertahankan. Bagian audit di bawah menyimpan temuan sebelum integrasi; hasil milestone aktual akan dicatat terpisah setelah validasi.

Salinan FBX in-place UAL1/UAL2 dan kedua License.txt sekarang ditempatkan di `Assets/_Project/Art/Animations/QuaterniusUAL`. Importer hanya mengekspor enam subclip terpilih: Idle_Loop, Walk_Loop, Jog_Fwd_Loop, Sword_Regular_A/B/C; sumber take FBX tetap utuh. Tidak mengimpor RM/GLB/mannequin lain. Preview memakai Ethan prefab existing di scene temporary tanpa menyimpan perubahan scene/prefab.

### Diagnosis preview dan implementasi bertahap

`hollow-humanoid-preview.log` exit0 menghasilkan contact sheets dengan pedang tampak terlepas dan legs stale. Penyebab pada capture: beberapa `Camera.Render()` dalam frame editor yang sama memakai skinning buffer lama, sementara transform weapon sudah mengikuti waktu clip terbaru. `HumanoidAnimationSetup.Preview` kini memakai `SkinnedMeshRenderer.BakeMesh` per pose hanya pada scene preview temporary. Run `hollow-humanoid-preview-baked.log` exit0; enam PNG baru memperlihatkan tangan/pedang terhubung, siklus langkah walk/jog serta A rising slash, B reverse sweep, C lunge/follow-through berbeda. Ini memperbaiki validitas capture, bukan mengganti mesh gameplay. Contact sheets tidak membuktikan fluidity real-time; grip belum dikalibrasi ulang, jari/clipping harus ditinjau manual.

Runtime kandidat `HumanoidAnimation` memakai Animator existing + manual PlayableGraph/mixer enam input. `QuaterniusPresentation.Apply` menyerahkan ownership skeletal sebelum menulis model/bones; HumanoidPolish hanya dipanggil pada fallback. Snapshot local transforms dipakai untuk blend entry/recovery .12s dan antar-strike .06s, tanpa menulis gameplay root. Release mengembalikan rest skeleton/model/anchor sebelum procedural berjalan. Idle/walk/jog memakai displacement aktual, forward dot>=.75; strafe/backpedal tetap fallback. Walk/jog berbagi gait phase, bobot jog naik speed1.8→4.5m/s, cadence .75→1.5cycle/s; tuning awal, foot sliding belum disahkan.

Sword kandidat: A source impact .23s→end .433s, instant opener tidak punya entry fade; B source0→impact.25→end.533s, C source.32→impact.65→end1.65s. Segmen source dipetakan terpisah ke windup dan active+recovery authoritative; tidak mengubah timing. C mengurangi anticipation awal dan tail idle, dengan kompromi gerak lebih cepat. Pose akhir ditahan pada idle stationary selama continuation window; queued strikes langsung berpindah tanpa idle. Tidak memakai animation events. Tahap validasi locomotion berlangsung sebelum Sword diaktifkan pada prefab.

Run pertama `hollow-humanoid-locomotion.log` exit1 pada compile: namespace WeaponStyle belum di-import. Import `TheHollowBelow.Combat` ditambahkan. Run kedua `hollow-humanoid-locomotion-2.log` exit1 pada skeletal idle: root tulang berada di bawah Armature, bukan direct child model. Lookup recursive dibatasi subtree skeleton dan diperbaiki. Run ketiga `hollow-humanoid-locomotion-3.log` **exit0**, HOLLOW_STAGE01_CHECKS_OK dan HOLLOW_HUMANOID_ANIMATION_CHECKS_OK: Avatar/references/exact six mappings/events0, idle, keyboard forward jog, virtual DS4 analog walk, pause dan disable/re-enable ownership lulus. Marker ini pada tahap locomotion, belum merupakan hasil final Sword/full regression.

## Hasil milestone parsial

### Mapping aktif dan timing tetap

| Action aktif | Clip import exact | Gameplay startup / active / recovery / cooldown | Multiplier |
| --- | --- | --- | --- |
| Idle | `Idle_Loop` | kosmetik | — |
| Forward walk / analog rendah | `Walk_Loop` | displacement gameplay existing | — |
| Forward gait cepat | `Jog_Fwd_Loop` | speed existing maksimum4.5m/s, tanpa sprint baru | — |
| Sword Forward Slash | `Sword_Regular_A` | 0 /0 /.25 /.50s (serialized opener baseline tetap authority) |1.0× |
| Sword Reverse Slash | `Sword_Regular_B` | .12 /.06 /.32 /.55s |1.0× |
| Sword Finisher | `Sword_Regular_C` | .20 /.08 /.47 /.80s |1.4× |

Source take names `Armature|...`; importer merename subclip ke nama tabel. Root rotation/Y/XZ bake/lock, original orientation/position retained, compression off, loops hanya tiga locomotion clips, events0. Avatar source CreateFromThisModel/Humanoid, target Animator menggunakan Avatar MaleRanger existing (GUID tetap). Tidak memasang controller asset karena manual PlayableGraph adalah arsitektur Animator ekuivalen yang memungkinkan synchronous impact dan sampling berdasarkan clock gameplay.

**Fallback aktif:** Greatsword seluruh chain/heavy (2.2/2.2/2.8×), Axe seluruh chain/heavy (1.45/1.45/1.8×), Sword heavy/WideSlash, Echo Counter, dodge, parry, hit, death, interaction serta locomotion di luar forward coverage. Tidak mengimpor Roll, TreeChopping atau Sword_Heavy_Combo untuk runtime; left-hand IK Greatsword belum ditambahkan. Missing clips/disabled component/disabled skinned adapter melepaskan ownership dengan rest restore.

### Evidence integrasi runtime (milestone parsial)

`hollow-humanoid-integrated-1.log` **exit0**: HOLLOW_HUMANOID_ANIMATION_CHECKS_OK, HOLLOW_COMBO_COMBAT_CHECKS_OK, HOLLOW_WEAPON_VISUAL_POLISH_CHECKS_OK, HOLLOW_WEAPON_STYLES_CHECKS_OK, HOLLOW_QUATERNIUS_CHECKS_OK, HOLLOW_ANIMATION_CHECKS_OK, HOLLOW_PUZZLE_POLISH_CHECKS_OK, HOLLOW_CORE_ACCEPTANCE_CHECKS_OK, HOLLOW_STAGE01–05_CHECKS_OK, HOLLOW_RPG_CHECKS_OK dan HOLLOW_MEMORY_CHECKS_OK. Empat campaign otomatis/16 handoffs, Seal/Release dengan keyboard/virtual DS4. Synchronous upperarm change>20°, impact frame/damage once, all-style combos/buffer/damage/time/LOS/wall/dedup, heavy/parry/Counter/dodge, pause/death/respawn/equip/travel/fallback existing tetap lulus tanpa mengurangi assertions lama.

Tambahan checker akhir: idempotent prefab install, independent aim/backward fallback, missing clip fallback, bounded first blend frame, Sword heavy procedural dan enam capture close-up runtime. **`hollow-humanoid-final.log` exit0**, seluruh marker terintegrasi di atas lulus lagi termasuk HOLLOW_HUMANOID_ANIMATION_CHECKS_OK. Tidak ditemukan exception/error CS/warning CS; pesan licensing startup/D3D12 diagnostic tetap tercatat. Empat campaign/16 handoffs tetap lulus.

| Regresi terpisah | Exit | Marker aktual |
| --- | ---: | --- |
| `hollow-humanoid-phase01.log` / SetupPlayModeCheck.Run |0| HOLLOW_VALIDATION_OK, HOLLOW_PLAYMODE_OK |
| `hollow-humanoid-phase02.log` / PlayerMovementChecks.Run |0| HOLLOW_VALIDATION_OK, HOLLOW_PHASE2_CHECKS_OK |
| `hollow-humanoid-phase03.log` / DungeonPrototypeChecks.Run |0| HOLLOW_DUNGEON_CHECKS_OK |
| `hollow-humanoid-phase04.log` / CombatChecks.Run |0| HOLLOW_COMBAT_CHECKS_OK |
| `hollow-humanoid-phase05.log` / EnemyParryChecks.Run |0| HOLLOW_ENEMY_PARRY_CHECKS_OK |

Kelima proses berurutan, source dibekukan selama run. Tidak ditemukan exception/error CS/warning CS pada kelima log. Logs, `phase12b5-regression-results.json` dan final-changes manifest disalin ke evidence permanen. Pemeriksaan ulang seluruh20 file changed/added pasca-regresi cocok hash final (0 mismatch).

Evidence permanen: `Docs/Evidence/Phase12B5/` berisi final integrated log, enam contact sheets corrected preview dan enam close-up runtime idle/walk/jog/Sword1–3. Integrated combo juga menghasilkan15 PNG pada temporary evidence (tiga styles × lima phase capture). Capture runtime diperiksa: A rising strike, B sweep rendah dan C lunge berbeda, attachment tangan/pedang mengikuti pose; ujung Sword idle sangat dekat lantai, wrist/finger contact belum rapat sempurna dan clipping tidak dinyatakan selesai.

Entry ulang (tanpa Editor proyek lain):
```powershell
& 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -batchmode -projectPath 'D:\the hollow' -executeMethod TheHollowBelow.Editor.HumanoidAnimationChecks.Run -logFile '<fresh-log>'
```
Runner keluar sendiri, jangan tambah `-quit`. `HumanoidAnimationChecks.Locomotion` adalah tahap diagnostik yang mematikan Sword skeletal pada prefab; gunakan `Run` untuk konfigurasi milestone lengkap. Runtime gameplay tidak bergantung pada script Editor. `swordEnabled=true` pada prefab milestone.

File existing yang berubah sejauh audit hash: Ethan.prefab (component+clip references additive, GUID tetap), EthanVisualAnimator.cs (release/reset ownership), QuaterniusPresentation.cs (ownership gate), Stage01Checks.cs (hook checker/marker). Baru: HumanoidAnimation.cs, HumanoidAnimationSetup.cs, HumanoidAnimationChecks.cs, dua FBX/lisensi beserta meta/directory meta. Tidak ada existing file dihapus; hash external22 file tetap. PlayerCombat, PlayerController, combo/style data, scenes, existing .meta dan visual assets tidak berubah.

### Catatan historical gate

Audit preservation tambahan:320 file protected (existing metas, scenes, combat, PlayerCombat/PlayerController, character assets dan input) dibandingkan SHA256 baseline, mismatch0. Prefab integration tidak mengganti Animator/Avatar/skeleton/weapon hierarchy; menambah component presentation dan reference enam clips melalui PrefabUtility, tanpa rebuild scene.

Manifes final `phase12b5-final-changes.json`: **4 existing changed /16 added /0 removed** di Assets/Packages/ProjectSettings. Added mencakup3 scripts+3 metas,2 FBX+2 metas,2 licenses+2 metas dan2 directory metas. Dokumentasi/evidence di luar hitungan ini. Seluruh22 external originals cocok SHA256 baseline. Proyek bukan repository Git; tidak ada commit/push/merge.

### Batas visual milestone

- Sword A adalah rising/forward slash, B reverse sweep, C lunge-finisher. Ketiganya clip berbeda; C bukan overhead slam Greatsword. Label gameplay dan multipliers tidak diubah.
- Instant A secara sengaja melewati anticipation .0–.23s; kualitas entry tidak mungkin setara serangan yang memiliki startup tanpa mengubah baseline. B/C memiliki .06s pose blend dalam windup existing .12/.20s.
- A/B pose akhir dapat ditahan selama cooldown/continuation window; ini menghindari idle gap, tetapi lama hold dan momentum memerlukan human acceptance.
- Idle/forward locomotion berlaku saat tidak ada aksi, termasuk saat membawa Greatsword/Axe; aksi combat kedua style tetap seluruhnya procedural. Tidak ada grip dua tangan baru, IK, strafe/backpedal/start/stop/turn khusus.
- Fallback memakai orientasi/calibration procedural existing; peralihan dari skeletal ke dodge/parry/heavy/hit/death dapat terlihat lebih tajam. Hanya entry ke skeletal dan antar-Sword yang diblend; tidak mengklaim seamless semua action.
- Primary anchor/local orientation/mesh senjata dipertahankan. Hand contact kini benar pada capture sampled, tetapi closed fingers, Sword dekat kaki/torso pada locomotion, shoulder deformation, ground penetration dan foot sliding belum bebas masalah. Tidak menambahkan constraint untuk menutupi ketidakcocokan source.
- Run graphics menggunakan Unity Editor; bukan Windows build performance profiling. Boss coverage otomatis dari suite existing bukan bukti fairness/visual boss fight manusia.

## Arsip audit sebelum persetujuan parsial

Bagian berikut merekam keadaan gate audit awal. Pernyataan “belum diimpor”/“menunggu persetujuan” di bagian arsip bukan status aktif; status dan hasil milestone aktual ada di bagian atas dokumen.

## Audit baseline dan proses

Dokumen Phase12B–12B.4, development progress/state/roadmap, prefab Ethan, importer MaleRanger, PlayerController/Combat, EthanVisualAnimator, QuaterniusPresentation, HumanoidPolish dan WeaponVisualPolish diperiksa sebelum perubahan proyek. Tidak ada Unity aktif pada preflight; proses OpenCode dan9Router sesuai layanan sesi. Folder bukan Git repository (`git status --short` gagal); tidak ada commit. Tidak ditemukan AGENTS.md.

15 entry manifes perubahan Phase12B.4 cocok SHA256 pada pemeriksaan eksplisit ulang. Pemeriksaan pertama menggunakan array wrapper PowerShell menghasilkan hitungan mismatch1 yang tidak terkonfirmasi; enumerasi ulang file-per-file menghasilkan0. Dua pembacaan baseline tidak menemukan perubahan content bersamaan. Baseline lengkap Assets/Packages/ProjectSettings disimpan sebagai `phase12b5-baseline-hashes.json`; 22 file external beserta ukuran/SHA256 sebagai `phase12b5-external-manifest.json`. Semua evidence berada di `C:\Users\acer\AppData\Local\Temp\opencode\`.

Kompatibilitas diuji pada **proyek audit terisolasi** `phase12b5-animation-audit` di folder evidence, memakai salinan dua FBX in-place dan MaleRanger. Ini bukan impor ke `D:\the hollow`. Tidak mengubah sumber external, tidak mendownload aset, tidak mengganti karakter.

## Inventaris sumber dan lisensi

Root: `D:\THEHOLLOWanimation`. Terdapat nested folder dengan nama pack berulang:

| Pack | FBX in-place | Ukuran byte | FBX root-motion | Clip Unity |
| --- | --- | ---: | --- | ---: |
| Universal Animation Library[Standard] | `Unity/UAL1_Standard.fbx` | 23754684 | `UAL1_Standard_RM.fbx` (23767852 byte) | 43 |
| Universal Animation Library 2[Standard] | `Unity/UAL2_Standard.fbx` | 24778332 | `UAL2_Standard_RM.fbx` (24805740 byte) | 43 |

Kedua pack menyediakan `License.txt` dan `README.txt`: **CC0 1.0 Universal**, attribution sumber “Models by @Quaternius”, URL `https://creativecommons.org/publicdomain/zero/1.0/`. README menjelaskan `_RM` berisi root motion, tanpa `_RM` root motion disabled. Lisensi dibaca dari file lokal, bukan diasumsikan dari nama website.

Masing-masing pack juga menyediakan GLB in-place/RM pada `Unreal-Godot`, serta Unity/Godot/Unreal setup PNG. Pack2 menyertakan Female Mannequin `.blend`, `.fbx`, `.glb` dan README yang eksplisit menyatakan mannequin tersebut **tidak menyertakan animasi**. Tidak ada set combat tambahan tersembunyi di folder itu. Total22 file; manifes eksternal mencatat seluruh path dan hash.

### Semua clip aktual

Nama berikut adalah suffix setelah **`Armature|`** pada FBX Unity; GLB memakai suffix tanpa prefix. Masing-masing pack juga memuat A_TPose, jadi86 clip bukan86 motion gameplay unik. Seluruh86 FBX clips `humanMotion=True`, 30fps, events0 pada audit Unity.

**UAL1:** A_TPose, Crouch_Fwd_Loop, Crouch_Idle_Loop, Dance_Loop, Death01, Driving_Loop, Fixing_Kneeling, Hit_Chest, Hit_Head, Idle_Loop, Idle_Talking_Loop, Idle_Torch_Loop, Interact, Jog_Fwd_Loop, Jump_Land, Jump_Loop, Jump_Start, PickUp_Table, Pistol_Aim_Down, Pistol_Aim_Neutral, Pistol_Aim_Up, Pistol_Idle_Loop, Pistol_Reload, Pistol_Shoot, Punch_Cross, Punch_Jab, Push_Loop, Roll, Sitting_Enter, Sitting_Exit, Sitting_Idle_Loop, Sitting_Talking_Loop, Spell_Simple_Enter, Spell_Simple_Exit, Spell_Simple_Idle_Loop, Spell_Simple_Shoot, Sprint_Loop, Swim_Fwd_Loop, Swim_Idle_Loop, Sword_Attack, Sword_Idle, Walk_Formal_Loop, Walk_Loop.

**UAL2:** A_TPose, Chest_Open, ClimbUp_1m, Consume, Farm_Harvest, Farm_PlantSeed, Farm_Watering, Hit_Knockback, Idle_FoldArms_Loop, Idle_Lantern_Loop, Idle_No_Loop, Idle_Rail_Call, Idle_Rail_Loop, Idle_Shield_Break, Idle_Shield_Loop, Idle_TalkingPhone_Loop, LayToIdle, Melee_Hook, Melee_Hook_Rec, NinjaJump_Idle_Loop, NinjaJump_Land, NinjaJump_Start, OverhandThrow, Shield_Dash, Shield_OneShot, Slide_Exit, Slide_Loop, Slide_Start, Sword_Block, Sword_Dash, Sword_Heavy_Combo, Sword_Regular_A, Sword_Regular_A_Rec, Sword_Regular_B, Sword_Regular_B_Rec, Sword_Regular_C, Sword_Regular_Combo, TreeChopping_Loop, Walk_Carry_Loop, Yes, Zombie_Idle_Loop, Zombie_Scratch, Zombie_Walk_Fwd_Loop.

## Avatar dan ownership existing

Ethan tetap Ranger + derived head/eyes/hair. `VisualRoot/QuaterniusEthan` memiliki Animator disabled, Avatar MaleRanger GUID `e720a7ba84b87ca44846773c42a542fb`, controller null, applyRootMotion false. `hand_r/QuaterniusWeaponAnchor` dan prefab hierarchy dipertahankan. Model dikalibrasi180° oleh adapter procedural; konvensi orientasi clip retarget harus ditinjau sebelum mengaktifkan Animator di prefab.

Source skeleton memuat root/pelvis/spine_01–03/neck_01/Head, clavicle/upperarm/lowerarm/hand, jari, thigh/calf/foot/ball; GLB skin65 joints dan67 nodes. Pada salinan FBX audit: Humanoid/Create From This Model, Bake Axis Conversion untuk library sesuai Unity_Setup.png; MaleRanger memakai konfigurasi axis existing. Unity membuktikan Avatar valid/human: source humanScale1.027233, Ranger1.046558. Validitas Avatar bukan bukti bebas clipping pada karakter gabungan Ethan.

Saat ini EthanVisualAnimator menulis proxy Body; QuaterniusPresentation menulis skeleton lalu HumanoidPolish menulis elbows/knees/chest/wrist/fingers. Integrasi mendatang harus memiliki gate ownership eksplisit: saat skeletal aktif, adapter hanya mengurus visibility dan **tidak menulis tulang/model pose yang sama**. Fallback tetap tersedia dengan restore yang teruji. Belum ada gate atau Animator baru yang dipasang pada fase audit ini.

## Usulan mapping sebelum integrasi

**Tabel ini kandidat, bukan mapping yang telah dipasang atau disetujui visual.** Nama exact mencakup prefix `Armature|`.

| Action | Pack / clip kandidat | Durasi sumber | Keputusan/gap |
| --- | --- | ---: | --- |
| Idle | UAL1 `Armature|Idle_Loop` | 2.5s | Layak untuk gate locomotion |
| Walk | UAL1 `Armature|Walk_Loop` | 1.333s | Uji pace/foot sliding terhadap displacement aktual |
| Gait cepat | UAL1 `Armature|Jog_Fwd_Loop` | .933s | Kandidat pada speed existing4.5m/s; bukan sprint mechanic baru |
| Combat stance | UAL1 `Armature|Sword_Idle` | 1.667s | Uji grip/weapon alignment |
| Sword Forward Slash | UAL2 `Armature|Sword_Regular_A` / `Armature|Sword_Regular_A_Rec` | .433/.967s | Dua varian terkait; audit impact frame dan cut-in instant diperlukan |
| Sword Reverse Slash | UAL2 `Armature|Sword_Regular_B` / `Armature|Sword_Regular_B_Rec` | .533/1.033s | Motion terpisah dari A; arah tebasan belum disahkan dari nama saja |
| Sword Finisher | UAL2 `Armature|Sword_Regular_C` | 2s | Perlu evaluasi segment anticipation/impact/recovery terhadap .75s action |
| Greatsword3 langkah | UAL2 `Armature|Sword_Heavy_Combo` | 4.333s | Satu take komposit; belum ada tiga segment/contact frame tervalidasi atau bukti grip dua tangan sesuai |
| Axe3 langkah | Tidak ada mapping lengkap yang terbukti | — | `Armature|TreeChopping_Loop` (.967s) adalah kandidat chop kerja berulang; bukan bukti diagonal/reverse/sweep combat chain |
| Parry | UAL2 `Armature|Sword_Block` | 1.233s | Perlu pose guard/window .2s dan recovery .25s tanpa mengubah mechanics |
| Hit | UAL1 `Armature|Hit_Chest` | .333s | Kandidat kosmetik dengan prioritas combat existing |
| Death | UAL1 `Armature|Death01` | 2.4s | Kandidat; wajib validasi ground clipping/reset |
| Dodge | UAL1 `Armature|Roll` | 1.467s | Tidak langsung sesuai dodge .25s; full playback memerlukan5.87× speed |
| Heavy/Counter | Belum ditetapkan | — | Sword Wide/Counter instant; Axe heavy360° tidak punya clip khusus teridentifikasi |
| Strafe/backpedal/start/stop/turn | Tidak ditemukan clip khusus | — | Forward walk tidak cukup untuk independent aim-facing; butuh fallback sempit atau aset tambahan |

Usulan arsitektur jika scope parsial disetujui: Animator pada model existing, blend tree idle/walk/jog berbasis actual local velocity, root motion off, tidak menulis gameplay transform. Time remapping/crossfade dipandu clock PlayerCombat, bukan events. Pada queued chain langsung transisi antar strike tanpa idle. Nilai transition, segment dan impact marker **belum dipilih** karena motion belum mendapat visual acceptance; tidak ada angka tuning yang diklaim selesai.

## Gate kecukupan aset dan timing

1. Belum ada rangkaian Axe tiga serangan berbeda yang dapat dipetakan jujur. Mengganti label Sword A/B/C menjadi Axe atau memainkan TreeChopping tiga kali tidak memenuhi brief.
2. Sword hit pertama gameplay instant. Clip ber-anticipation tidak bisa menampilkan seluruh anticipation sebelum damage tanpa mengubah baseline; alternatif aman adalah masuk pada impact lalu follow-through, dengan kompromi visual yang harus diterima.
3. Roll1.467s vs dodge.25s serta Sword C2s vs action.75s perlu cropping/time remapping yang ditinjau visual; validitas Humanoid tidak menjamin motion natural setelah kompresi.
4. Greatsword heavy take berpotensi, tetapi segment slash/cross/overhead dan two-hand contact belum dibuktikan. IK hanya mengoreksi contact, tidak menciptakan momentum/weight transfer yang tidak ada pada clip.
5. Movement existing dapat menghadap arah aim berbeda dari arah jalan. Pack forward-only tidak menyediakan strafe/backpedal natural untuk seluruh input existing.

Sesuai instruksi berhenti/propose fallback bila aset tidak cukup, **integrasi game ditahan**. Rekomendasi scope terbatas: locomotion maju/idle + Sword dan action kompatibel setelah preview, dengan procedural fallback eksplisit untuk arah/action yang belum cocok, Greatsword/Axe tetap baseline sampai clip/mapping layak tersedia. Alternatif: pengguna menyediakan aset tambahan berlisensi yang mencakup axe diagonal/reverse/sweep, two-handed slash/cross/overhead, strafe/backpedal dan dodge singkat. Tidak ada download otomatis.

## Grip, IK, VFX dan gameplay

Primary anchor/Phase12B.3 meshes/materials/ribbons/sparks utuh. Greatsword left-hand grip **belum diperbaiki**, IK belum dipasang. Shoulder/clipping dan closed fingers tetap limitations baseline. Seluruh action game masih menggunakan procedural Phase12B.4; tidak ada genuine skeletal action yang diaktifkan dalam game pada audit ini.

PlayerCombat, semua WeaponComboStep/multiplier/startup/active/recovery/buffer/cooldown, LOS/dedup/defense/bonus, pause/death/reset/travel, movement/aim/input, stages/puzzles/boss/RPG/UI dan packages tidak diubah.

## Evidence otomatis

| Run | Exit | Marker / arti |
| --- | ---: | --- |
| `hollow-humanoid-source-audit.log` | 0 | HOLLOW_ANIMATION_SOURCE_AUDIT_OK; dua Avatar source + Ranger valid,86 Humanoid clips30fps/events0 pada proyek audit |
| `hollow-humanoid-retarget-audit.log` | 0 | HOLLOW_ANIMATION_RETARGET_AUDIT_OK;14 kandidat disampling pada MaleRanger melalui AnimationClipPlayable,9 titik waktu per clip, root position/rotation tidak bergeser dan posisi tangan tidak NaN |

14 kandidat retarget: UAL1 Jog_Fwd_Loop, Walk_Loop, Sword_Attack, Hit_Chest, Roll, Death01, Idle_Loop, Sword_Idle; UAL2 TreeChopping_Loop, Sword_Regular_A, Sword_Block, Sword_Heavy_Combo, Sword_Regular_B, Sword_Regular_C. Semua memakai prefix exact `Armature|`. Rotasi tangan kanan berubah pada sampling, termasuk idle kecil; ini membuktikan clip dievaluasi ke skeleton tujuan, bukan pose statis. Sampling menggunakan MaleRanger source, belum prefab Ethan gabungan beserta weapon/grip. Tidak menghasilkan capture visual atau menyatakan arah slash/IK/clipping diterima. Tidak ditemukan exception/error CS/warning CS pada kedua log audit; licensing startup tetap tercatat.

`phase12b5-glb-inventory.json` menyimpan daftar clip/durasi/channel dari GLB. Log FBX menyimpan seluruh exact clip names dan take frame ranges. Startup licensing access-token error tercatat, audit tetap exit0. **HOLLOW_HUMANOID_ANIMATION_CHECKS_OK belum dibuat/dikeluarkan**: integrasi tidak terjadi, sehingga marker tersebut akan menyesatkan. Suite gameplay Phase12B.1–4 dan lima regresi tidak dijalankan ulang untuk perubahan dokumentasi saja; evidence lulus Phase12B.4 tetap baseline, bukan diklaim sebagai hasil Phase12B.5.

## File proyek berubah

Hanya dokumentasi: file ini (baru), `DEVELOPMENT_PROGRESS.md`, `.planning/STATE.md`, `Docs/EXPO_PRESENTATION_ROADMAP.md`. Script SourceAudit dan salinan FBX hanya berada pada proyek audit temporary di luar game. Exact imported clips pada proyek game: **tidak ada**. Existing meta/GUID/external originals dipertahankan.

## Checklist Play Mode setelah integrasi — semuanya belum diverifikasi

- [ ] Idle breathing/weight shift, combat stance dan stop/start natural.
- [ ] Walk/jog seluruh arah keyboard/DS4, independent aiming, turn dan foot sliding.
- [ ] Root position/rotation/scale tetap gameplay-authoritative dan no-root-motion.
- [ ] Sword A→B→C benar-benar berbeda; impact sama dengan damage, queued transition tanpa idle, recovery tidak pop.
- [ ] Greatsword anticipation/weight transfer, left/right grip, wrist/elbow/shoulder dan whiff recovery.
- [ ] Axe diagonal/reverse/sweep berbeda dari Sword dan heavy360°.
- [ ] Dodge/parry/hit/Counter/death, pause/equip/respawn/travel/restart dan procedural fallback.
- [ ] Clipping body/head/hair/weapon pada close-up dan kamera dungeon semua stage.
- [ ] Enemy/boss kedua fase dengan seluruh style; VFX tepat sekali pada authoritative windows.
- [ ] Physical DS4 USB/Bluetooth.
- [ ] Windows build RTX4050/16GB/1080p CPU/GPU/GC profiling dan human real-time visual acceptance.

Automated Avatar sampling dan PNG statis tidak membuktikan kualitas animasi real-time. Tidak ada klaim AAA/mocap/professional animation equivalence atau FPS.
