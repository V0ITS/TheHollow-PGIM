# Phase12B.5A — Combined Animation Audit & Directional Locomotion

**Status: implementasi directional locomotion dan validasi otomatis selesai. Final integrated serta lima regresi terpisah exit0. Human visual acceptance pending.**

## Audit dan preservasi
Baseline545 file disimpan di `D:/HollowAudit12B5A/Evidence/baseline.json`; seluruhnya cocok setelah restart. Manifes20 file12B5 cocok. Perubahan12B5 hanya empat existing files (prefab, dua presentation scripts, checker), bukan gameplay combat/controller/style. Tidak ada repository Git. Evidence12B5 dipertahankan.

Audit terisolasi `D:/HollowAudit12B5A/UnityAudit` selesai **exit0**, `HOLLOW_COMBINED_SOURCE_AUDIT_OK`:180 clips (94 Kevin +86 Quaternius), semua humanMotion dan Avatar valid. Target tetap MaleRanger Avatar existing, body/head/hair/anchors existing. Source package lengkap tidak diimpor ke game.

## Inventaris aktual dan lisensi
Kevin FREE2.0.2:94 animation FBX,2 model FBX,6 weapon FBX;48 controllers,48 overrides,9 masks,16 prefabs,3 materials,1 shader,1 SpineProxy script,1 scene,1 PNG,1 PDF,1 ZIP,1 URL. ZIP berisi dua Blender2.79 files,49 actions masing-masing termasuk bind-pose. Tidak ada walk/dodge/parry/interaction tersembunyi. PDF menyebut contoh paid ParryPolearm/CombatEnter2H tetapi file tersebut tidak tersedia di FREE.

Untuk setiap HumanM dan HumanF:
- `Idle01`, `CombatIdle01`, `CombatDamage01`, `Death01`.
- `Attack1H01_L`, `Attack1H01_R`, `CombatIdle1H01`.
- `Attack2H01`, `CombatIdle2H01`, `AttackPolearm01`, `CombatIdlePolearm01`, `AttackShield01`.
- `Run01_{Forward,ForwardRight,Right,BackwardRight,Backward,BackwardLeft,Left,ForwardLeft}`, in-place dan `[RM]`.
- `StrafeRun01_{ForwardRight,Right,BackwardRight,BackwardLeft,Left,ForwardLeft}`, in-place dan `[RM]`.
- `ObjectGripShoulder01_L/R`, `ObjectGripShoulder02_L/R`, `WeaponHold2H01`, `WeaponHoldPolearm01`.
- Shared `Human@HandsClosed01`, `Human@ObjectGripHands01`.

Nama tepat, duration/loop/velocity/import settings ada di `unity-clip-inventory.json` dan `package-inventory.json`. Seluruh locomotion Kevin0.6s30fps loop; Idle2.7s; CombatIdle1.333s; 1H L/R1.1s; 2H1.6s; polearm1.367s; shield.9s; damage1s; death.733s; masked poses.333s. Metadata frame range tidak selalu sama dengan clip length efektif; angka ini hasil Unity, bukan perkiraan filename.

FBX loose7700 dan package7300 berbeda bytes pada96 animation/model files. Dipilih package FBX+human mapping metadata secara konsisten. Original external tidak diubah.

Lisensi Kevin **Standard Unity Asset Store EULA**, bukan CC0. PDF lokal: royalty-free/commercial allowed/resale prohibited/attribution not required. Halaman resmi product165785 mengonfirmasi2.0.2 dan Extension Asset. Penggunaan embedded dalam game, bukan redistribusi standalone; ketentuan seat berlaku. Bukti HTML/PDF extraction tersimpan di D:/HollowAudit12B5A/Evidence; ringkasan lokal disertakan pada folder import. Quaternius UAL1/2 tetap CC0 sesuai License.txt existing.

## Mapping dan alasan
| Aksi | Clip | Keputusan |
|---|---|---|
| Idle | UAL1 `Idle_Loop` | Pertahankan idle tervalidasi; Kevin Idle tidak memberikan keuntungan jelas pada preview |
| Walk maju | UAL1 `Walk_Loop` | Kevin tidak menyediakan walk; gait Quaternius sesuai kecepatan analog rendah |
| Run maju | `HumanM@Run01_Forward` | Siklus0.6s, body lean dan knee lift; konsisten fase dengan keluarga directional |
| Maju-kanan/kanan/mundur-kanan | `HumanM@StrafeRun01_ForwardRight/Right/BackwardRight` | Facing lebih stabil dari Run biasa yang mengorientasikan torso ke arah perjalanan |
| Mundur | `HumanM@Run01_Backward` | Motion mundur nyata, bukan forward dimainkan terbalik |
| Mundur-kiri/kiri/maju-kiri | `HumanM@StrafeRun01_BackwardLeft/Left/ForwardLeft` | Gerak lateral nyata saat right-stick aim tetap independen |
| Sword tiga combo | UAL2 `Sword_Regular_A/B/C` | Sudah distinct dan tersinkron gameplay; Kevin dua1H tidak menambah finisher dan orientasi blade preview kurang cocok |
| Dodge | Procedural existing | Tidak ada Kevin dodge; UAL Roll1.467s terlalu panjang untuk.25s; tidak dipaksakan |
| Greatsword/Axe combo | Procedural existing | Hanya satu Kevin2H; controller demo mengulang GUID yang sama. Tidak memenuhi tiga distinct attacks/grip target |
| Parry/Counter/hit/death/interaction | Procedural existing | Damage1s tidak sesuai visual hit.18s; tidak memperluas scope sebelum locomotion lolos. Death clip ada tetapi belum diintegrasi |

Quaternius `Sword_Heavy_Combo`, `Sword_Dash`, Roll dan stance tetap kandidat yang sebelumnya tidak memenuhi timing/grip12B5. Kevin2H menunjukkan anticipation/follow-through dua tangan, tetapi preview memakai weapon anchor existing dan belum membuktikan secondary grip Greatsword. Tidak mengklaim perbaikan grip dari keberadaan clip saja.

## Arsitektur
Manual Animator/PlayableGraph existing diperluas dari6 ke14 inputs saat delapan directional references valid. Mixer angular dua tetangga45° dan normalized shared gait phase; forward analog walk crossfade ke run; speed/direction presentation smoothing80ms. Tidak menulis facing/gameplay root. Kecepatan diukur dari displacement setelah CharacterController, sehingga collision mempengaruhi cadence. Animator root motion off; rootXZ/Y/rotation dibake. Source events kosong.

Directional slow movement memakai gait directional yang diperlambat, **bukan walk clip baru**; foot sliding/crossfade phase masih harus diperiksa realtime. Tidak ada sprint mechanic. Cadence.75–1.667cycles/s dengan fade menuju berhenti. UAL jog lama tetap tersedia untuk fallback ketika directional references tidak lengkap.

Single owner: QuaterniusPresentation hanya memanggil HumanoidPolish bila HumanoidAnimation tidak mengambil ownership. Skeleton snapshots tetap untuk transisi action; combat clocks dan exact Sword source mapping12B5 dipertahankan. Tidak memasang Kevin SpineProxy/controller demo/IK/bone writer baru.

## Import dan perubahan
Delapan FBX in-place terpilih di `Assets/_Project/Art/Animations/KevinIglesias`, dengan importer human mapping asli, self-contained source Avatar, mask external dilepas, root dibake. Tidak mengimpor mannequin/model/material/demo/RM ke game.

Runtime: HumanoidAnimation.cs; prefab additive directionalClips. Editor: DirectionalAnimationSetup.cs, HumanoidAnimationChecks.cs, Stage01Checks.cs milestone marker, ComboCombatChecks.cs capture path D:. Gameplay combat/controller/input/styles tetap baseline.

## Validasi
- Source/retarget audit: exit0;180 valid clips; baked contact sheets dan retarget samples di audit Evidence.
- Locomotion run1: exit1, IndexOutOfRange di boundary sudut360° (Mathf.Repeat dapat menghasilkan endpoint akibat floating-point). Indeks sector sekarang modulo8.
- Locomotion run2: **exit0**, `HOLLOW_STAGE01_CHECKS_OK`, `HOLLOW_HUMANOID_ANIMATION_CHECKS_OK`; keyboard/virtual DS4 analog, delapan arah independent facing, root-motion off, missing-directional fallback, disable/enable dan pause lulus.
- Final integrated graphics: **exit0**, `HOLLOW_ANIMATION_INTEGRATION_12B5A_OK`, `HOLLOW_HUMANOID_ANIMATION_CHECKS_OK`, combo/weapon styles/polish/Quaternius/animation/core/puzzle/RPG/memory/Stage01–05 markers seluruhnya OK. Empat campaign/16 handoffs aktual lulus. Sword instant impact, buffered distinct A/B/C, bounded transition, stationary root, heavy fallback dan recovery idle lulus.
- Lima regresi terpisah: run pertama Setup berhenti startup exit1 sebelum tes karena Editor utama dibuka kembali. Setelah pengguna menutup Editor, run2 selesai seluruhnya **exit0**: SetupPlayModeCheck, PlayerMovementChecks, DungeonPrototypeChecks, CombatChecks, EnemyParryChecks; marker masing-masing terverifikasi. `Docs/Evidence/Phase12B5A/regression-results.json` dan lima log run2 menyimpan hasil. Perbandingan source-freeze selama regresi: **0 mismatch**.
- Marker target `HOLLOW_ANIMATION_INTEGRATION_12B5A_OK` hanya dicetak bila integrated runner berhasil.

## Manual acceptance — seluruhnya pending
Unity Play Mode: idle breathing, analog walk, full-stick/keyboard run; start/stop/turn; right-stick aim sambil bergerak delapan arah; kaki/sliding dan transisi kecepatan; dodge.25s; Sword queued A/B/C fluidity; Greatsword weight dan secondary hand; Axe distinct motions; wrist/shoulder/weapon clipping; boss combat; physical DS4; pause/death/respawn/travel; Windows FPS/profiling pada perangkat pengguna. Capture statis dan automated tests bukan human acceptance.

Runtime captures locomotion menunjukkan retarget terhubung ke tangan/weapon, knee bend dan lateral stance nyata. Namun blade Sword masih dekat lantai pada sebagian gait, dan gerakan lengan run mengayunkan weapon. Tidak mengklaim grip/clipping sudah diperbaiki. Foot bone Y pada source preview bukan ukuran clearance telapak; belum ada foot-lock IK atau pengukuran sliding realtime.

Stop gate historis setelah Phase12B.5A telah digantikan oleh otorisasi pengguna untuk **Phase12C.1 audit/planning saja**. Phase12C.2 belum diotorisasi; lihat `PHASE12C1_MONSTER_ASSET_AUDIT.md`. Human acceptance12B.5A tetap pending.

## Panduan Play Mode
1. Buka scene Stage01 existing, Play, gunakan WASD; bandingkan diam → gerak → berhenti dan belokan90°/180°.
2. Dengan DS4, gerakkan left-stick kecil untuk walk, penuh untuk run; tahan right-stick mengarah satu target sambil mengitari delapan arah. Facing harus mengikuti aim, bukan otomatis mengikuti langkah.
3. Amati telapak terhadap tile lantai terutama pada analog rendah, pergantian forward-walk ke strafe, dan perubahan arah mendadak. Catat skating, hopping atau kaki menyilang berlebihan.
4. Coba dodge dekat dinding dan di ruang terbuka: motion masih procedural; jarak3m/durasi.25s tetap. Jangan menilai ini sebagai dodge skeletal baru.
5. Jalankan tiga combo tiap weapon, buffer input pada recovery, lalu berhenti/mulai bergerak. Sword skeletal; Greatsword/Axe procedural. Periksa weapon tip, wrist, shoulder dan tangan kedua secara khusus.
6. Uji parry/Echo Counter, hit/death/respawn, pause/resume, weapon switch serta scene travel. Lanjutkan satu encounter boss untuk evaluasi feel manusia.
7. Jalankan perangkat DS4 fisik dan Windows performance capture/profiler. Virtual DS4 tests tidak menggantikan koneksi hardware atau profiling mesin target.

Preservasi pasca integrated:540/545 baseline files identik;5 existing files berubah sesuai lingkup,0 dihapus;128 external originals identik. Prefab diff hanya directional references tambahan (swordEnabled kembali1). Semua scene, input, weapon/style assets, karakter/Avatar source dan gameplay scripts tetap hash baseline. Daftar added/changed lengkap: `Docs/Evidence/Phase12B5A/preservation-manifest.json`.
