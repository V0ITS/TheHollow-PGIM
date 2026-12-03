# Phase20 — Cinematic Storytelling, Character Animation & Main Menu

**Review 16 November 2026 — Stage A TECHNICALLY COMPLETE; B1 audit COMPLETE; B2 hasil akhir6PASS/4PARTIAL, NOT TECHNICALLY READY; human acceptance NOT TESTED.**
Phase19 tetap **8 PASS / 2 BLOCKED**. B2 telah disetujui eksplisit; B3–B6 dan cinematic menunggu persetujuan. Tidak ada marker penyelesaian Phase20. Human gameplay/visual dan DS4 fisik **NOT TESTED**.

## Stage B2 — Ethan refinement, implementasi dan pengukuran

Baseline `Evidence/Phase20/b2-baseline.json` dikunci sebelum perubahan production. Tiga build accepted diverifikasi sebelum pengerjaan. Perubahan production terbatas `HumanoidAnimation.cs` dan `ParryPresentation.cs`; tidak ada perubahan prefab, Avatar, importer, original FBX, combat resolver, cooldown, movement, input atau acquisition. Probe `AnimationB2Probe` hanya aktif melalui `-hollowB2` dalam Editor/development; fixture sementara berada pada bidang datar terisolasi, memakai Ethan/world existing serta kamera gameplay isometrik tanpa zoom. Inventory grant hanya dalam fixture QA. Bukan playthrough manusia atau benchmark performa.

### Perubahan dan keputusan blending

- **Cadence Sword/Guardian:** menggunakan displacement aktual untuk maju gait; smoothing speed/arah80ms tetap untuk bobot blend. Sesudah root berhenti, gait tidak terus berjalan karena tail smoothing. Kecepatan gameplay4,5m/s, acceleration24, facing dan directional Kevin clips tetap. Ini mengurangi satu sumber sliding, bukan foot-lock IK atau jaminan bebas sliding semua permukaan.
- **Clearance Sword:** mesh aktual `PolishedSword` di-cache sekali; sesudah sampling/blend, wrist dan senjata attached diputar bersama, dibatasi45°, bila mesh melewati support plane lokal. Anchor `hand_r`, grip offset, root/model position, dan ukuran senjata tetap. Koreksi ini berlaku hanya ketika graph memiliki skeleton dan style Sword, termasuk parry; procedural dodge/heavy tidak disentuh. Plane bukan collision solver untuk tangga, dinding, atau tubuh.
- **Combo:** anticipation B/C blend60→100ms, selesai sebelum windup120/200ms. Opener A tetap blend0 dan source impact.23s secara sinkron. Recovery combo→locomotion120→160ms; entry umum120ms dan parry75ms tetap. Source impact B.25/C.65 dan crop C.32–1.65 tetap; gameplay instant damage/cooldown/action lock tidak diubah.
- **Parry Sword:** koreksi finger curl mengikuti outcome Weight250ms sehingga jari tidak tiba-tiba membuka di akhir recovery. Entry, lower-body freeze, success recoil140ms/chest3°, active.20/recovery.25/cooldown1 dan resolver tetap. Greatsword/Axe mempertahankan formula cadence, grip dan koreksi parry existing.
- Satu manual PlayableGraph/Animator existing dipakai. Root motion/events tetap mati; Roll1,467s tidak diintegrasikan; tidak ada sprint.

### Bukti bertahap dan batas pengukuran

`b2-before-01` menjalankan baseline fresh42assertion. Perbedaan fingerprint awal/akhir adalah dua `.meta` baru hasil import probe/editor; production baseline tetap. `b2-cadence-01`, `b2-clearance-01`, `b2-blend-01` PASS0/0 setelah masing-masing perubahan; masing-masing juga diikuti suite integrated existing. Cadence integrated exit Unity0, tetapi wrapper1 karena nama marker yang dimasukkan salah (`HOLLOW_PARRY_ANIMATION_OK`); log memuat marker benar `HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK`, HUMANOID_PASS dan semua assertion. Evidence gagal tetap dipertahankan, tidak ditulis ulang. Clearance/blend integrated final masing-masing0/0 dengan marker benar; tidak ada assertion dilemahkan.

Data `poses.tsv` merekam root/foot speed, gaitHz, upper-arm delta, minimum vertex mesh terhadap lantai fixture, palm gap dan source time. Coroutine berjalan sebelum LateUpdate kecuali impact sinkron; jangan menafsirkan satu baris sebagai seluruh pose final frame. First/reset samples dikecualikan dari perbandingan; snapshot1280×720 memakai kamera gameplay. Technical image review menunjukkan Ethan/weapon/shadow terlihat, namun karakter kecil pada skala kamera asli sehingga deformasi bahu/jari belum dapat diterima secara artistik. Human visual acceptance **NOT TESTED**.

| Pengukuran fixture | Sebelum | Sesudah refinement |
|---|---:|---:|
| Gait pada stop setelah root diam, contoh frame5 | 0,8542cycle/s | 0 |
| Minimum mesh Sword forward walk | −5,06cm | sekitar+5cm |
| Minimum mesh Sword backward walk | −7,88cm | sekitar+5cm |
| Minimum mesh Sword right walk | −10,77cm | sekitar+5cm |
| Minimum mesh Sword combo | −32,48cm | sekitar+5cm |
| Estimasi palm-to-anchor | sekitar1,49cm | sekitar1,49cm |

**Keterbatasan terbuka:** gerak kaki saat blend bobot/pose masih ada; cadence correction bukan bukti eliminasi seluruh foot sliding. Upper-arm delta besar di sample sekitar impact B/C masih tercatat (contoh85,82° pada B), meskipun assertion existing first-transition<65° lolos; kualitas full-chain belum dinyatakan selesai. Sampel awal parry dari pose sebelumnya dapat tetap negatif; clearance terrain/body dan shoulder deformation belum lengkap. Guard/success terbaca pada capture teknis, bukan approval manusia. Gap Wide Slash/Roll/hit/death/pickup dan heavy clips dari B1 tetap.

Proxy sliding tambahan (mean horizontal right-foot speed pada kuartil tinggi kaki terendah, frame15–89, bukan contact detector): forward0,6148→0,5798m/s; backward1,1783→1,2875; right1,1023→1,0837; left1,4233→1,4427. Hasil campuran, bukan peningkatan sliding menyeluruh; low-foot samples juga bergeser karena phase cadence berubah. Oleh karena itu gate locomotion harus tetap PARTIAL sampai contact-aware/visual validation lebih lengkap.

Blend anticipation juga bukan perbaikan universal: sampled max upper-arm delta B24,91→23,24°, sedangkan C9,52→36,94° pada interval pra-impact. Nilai C masih di bawah assertion first-transition65° existing, namun ini tradeoff visual yang belum diterima dan alasan tambahan gate Sword PARTIAL. Tidak menyatakan semua transisi lebih halus hanya karena durasi blend diperpanjang.

### Validasi final B2 dan keputusan gate

- **13/13 suite final PASS0/0**, label `b2-final-01-*`: presentation, narrative, five-region, lifecycle, journey, dark-ui, attack-parry, polish, audio, combat-audio, combat, enemy-parry, integrated. Seluruh sourceBefore/sourceAfter sama: `2c053deac2cc5b626eda15b0b01898543377e6638fa2fa30ca7963c4bdaf773b`. Existing assertions dipertahankan; mencakup equipment/heavy styles, enemy/boss, Memory/Journal, perjalanan dan kedua ending melalui fixture existing.
- **Probe final Editor42assertion PASS0/0**, `b2-final-probe-01`: Sword/Guardian shared style, serialized parry/dodge, combo, death interruption, checkpoint respawn/restart, pause, disable/re-enable, scene disposal dan fresh graph owner. Heavy demo items tidak ter-load dalam probe Windows ini; validasinya ada pada suite existing, tidak diklaim tercakup probe42checks.
- **Build Windows x86_64 terisolasi:** `Builds/Phase20B2QA/TheHollowBelow_Phase20B2QA.exe`, Succeeded0error/23warning,210237425byte menurut report. Warning mencakup API NavMesh deprecated dan DEVELOPMENT_BUILD directive. Generated serialization tiga aset URP dipulihkan menggunakan hash/reconstruction guard existing; fingerprint kembali sama dengan regresi. Manifest `b2-build-manifest.json` mencatat pemulihan.
- **Windows animation42assertion PASS0/0** dan **menu29assertion PASS0/0**, `b2-windows-animation-01`/`b2-windows-menu-01`. Nilai clearance/stop baseline sejalan Editor. Menu/settings/Start/restart berhasil; capture normal Forsaken menunjukkan world/Ethan/HUD tanpa magenta.
- **Visual Windows PARTIAL:** capture fixture animasi memperlihatkan lantai magenta. Fixture dibuat memakai primitive default material tanpa material URP eksplisit; geometri Ethan/weapon terlihat, tetapi gambar ini tidak dihitung clean visual acceptance. Player.log tidak melaporkan shader error; ketiadaan error log tidak mengalahkan temuan gambar. Tidak dilakukan rebuild ulang pada penutupan ini; defect fixture tercatat terbuka.
- Source production berubah hanya dua file presentation; tambahan hanya probe/editor dan meta. Development315file,Phase19QA316file,Phase20QA319file,133file evidence historis,128original animasi eksternal, acceptance Phase19 dan template PDF dipreservasi melalui hash. Bukti penutupan `Evidence/Phase20/b2-review.json`.

| # | Gate B2 | Hasil | Dasar / keterbatasan |
|---|---|---|---|
| 1 | Baseline preservation | PASS | Manifest baseline dan historical evidence utuh |
| 2 | Locomotion stability | PARTIAL | Stop cadence membaik; sliding proxy multi-arah campuran |
| 3 | Sword animation synchronization | PARTIAL | Instant damage/chain PASS; clearance datar membaik; B/C continuity dan tradeoff C terbuka |
| 4 | Parry visual integration | PARTIAL | Timing/freeze/idempotence/outcome PASS; finger fade terimplementasi; entry clearance/readability belum lengkap |
| 5 | Dodge timing preservation | PASS | Serialized3m/.25s/.20s dan runtime/regresi PASS; procedural tetap |
| 6 | Interruption and respawn safety | PASS | Death/reset/respawn/restart/scene/pause/ownership PASS |
| 7 | Existing regression suites | PASS | Fresh13/13suite0/0 pada fingerprint final |
| 8 | Windows runtime validation | PARTIAL | Build/runtime42+29checks PASS; lantai fixture capture magenta |
| 9 | Documentation | PASS | Report/progress/state/GDD/PDF aktual; gap/manual dibedakan |
| 10 | Source and build preservation | PASS | Dua file production allowlisted; accepted builds/originals utuh |

**Total6PASS/4PARTIAL; tidak ada marker B2 TECHNICAL_READY.** Human gameplay/visual, physical DS4 dan subjective audio **NOT TESTED**. StageA/B1 historis tetap accepted dan Phase19 tetap8PASS/2BLOCKED; temuan Phase19 tidak ditutup oleh B2. Desain gameplay/alur tetap sehingga flowchart tidak memerlukan perubahan alur. Berhenti setelah laporan B2; B3–B6/cinematic memerlukan approval eksplisit.

## Batas dan baseline

Baseline immutable `Evidence/Phase20/baseline.json`: 1282 file source/settings/aset, accepted Development dan Phase19QA, hash acceptance Phase19 dan template PDF. Pemeriksaan awal cocok seluruhnya. Tidak ada Git repository. Source eksternal Jogja dan hasil material-only tidak diimpor; Candi Siwa dan Keris2077 tetap original-only. Tidak ada download/clone/cleanup cache.

## Stage A — arsitektur menu

- Entry `Assets/_Project/UI/MainMenu.unity`; lima tombol START GAME, CONTROLS, SETTINGS, CREDITS, QUIT GAME.
- `MainMenuPresentation` memakai IMGUI dan subset Emberhold existing, satu input-action clone scene-owned dari `HollowInputActions`; mouse, panah, D-pad/stick, Enter/Cross, Esc/Circle. Fokus diberi warna biru dan indikator `>`; mouse diproses sekali per Update, bukan saat repaint.
- Backdrop memakai prefab arch/column/bricks dungeon existing, material stone, fog dan light biru dengan intensitas bergerak pelan. Bukan rekonstruksi autentik arsitektur Yogyakarta; tidak memakai GLB Jogja baru.
- START memuat `FiveRegions.unity` Single melalui transisi existing. `StageTravel.ResetForNewGame` membersihkan handoff legacy dan pause; `FiveRegionWorld`/`WorldSession` tetap menginisialisasi aktor/region serta commit AwakeningCheckpoint. Tidak ada fixture gameplay, invulnerability, reward/progression bypass atau save/load permanen.
- Menu menambah satu AudioSource ambience scene-owned dan satu AudioListener kamera. Single load menghancurkan keduanya; tidak ada tambahan voice pada HUD gameplay.
- `PresentationSettings` session-only: master mengontrol AudioListener, music mengalikan gain musik existing, SFX mengalikan impact/ambience/combat/UI. Default 100%; tanpa PlayerPrefs atau data gameplay disk.
- Resolusi dari mode display tersedia dan resolusi aktif; fullscreen borderless/windowed; quality level existing menggunakan pipeline URP existing. Perubahan display/quality butuh Keep atau Revert; timeout15detik mengembalikan resolusi/mode/quality sebelumnya.
- Credits memuat metadata pengembang terverifikasi “The Hollow Below”, Quaternius, Kevin Iglesias/EULA, Daniel Gruginski, KayKit, Kenney, VinniBr/Emberhold, JaggedStone, FazeDevWater, Vehicle/Jan Schupke dan lisensi sumber. Nama individu pengembang tidak dikarang.

### Controls diverifikasi pada source

WASD/left stick move; LMB/R2 basic; RMB/R1 weapon special; Space/Cross dodge; F/L1 parry; R/L2 Echo Counter; E/Square interact; Q/Triangle potion; Tab/Touchpad inventory; Esc/Options pause. Journal diakses dari slot Journal pada inventory, bukan binding Tab langsung ke journal.

## Stage B1 — Asset, rig, playback dan timing audit

**Audit saja; tidak ada integrasi animasi baru.** Evidence tunggal tambahan: `Evidence/Phase20/stage-b1-audit.json`; reproduksi `python Docs/Evidence/Phase20/b1_audit.py close`. Script ini tidak menjalankan Unity dan tidak menulis ulang evidence Stage A. Seluruh source/assets/settings1294file identik dengan Stage A, fingerprint `08b24f394b225a8cea0e5572bd0fc31b62a6b2a644c68994e38db712dd401145`.

### Metode dan batas bukti

- **P = playback existing terverifikasi:** `Evidence/Phase20/regression-01-integrated.log`, result exit Unity/wrapper0/0. B1 memverifikasi hash log13suite dan merekonstruksi fingerprint batch secara tepat: hanya probe menu opt-in/guard build yang berbeda setelah batch. Semua animation, gameplay, prefab, scene, importer dan test terkait identik. Ini reuse bukti aktual Stage A, **bukan fresh run B1**.
- **S = sampling rig existing terverifikasi:** `regression-01-integrated/binding-probes.tsv` baris103–123; `EnemyVisualChecks.ValidateAssets` memvalidasi Avatar Generic, setiap curve path, >0 bone bergerak pada sample0→47%, events0 dan bounds attachment<8m. Sampling ini bukan bukti transisi real-time setiap clip.
- **I = inventaris Unity existing:** `Evidence/Phase15D/audit-01/{clips,rigs}.tsv`,115imported clips/events0; audit exit0/hash log cocok.125file karakter/animasi/monster beserta meta identik terhadap baseline audit tersebut. `Evidence/Phase12B5A/unity-clip-inventory.json` mencatat180source clips (94Kevin+86UAL) pada proyek audit historis, **bukan180clip runtime game**.
- P mencakup idle/walk/run8arah, Sword A/B/C/buffer/instant damage/root/pause/fallback (`HumanoidAnimationChecks`); procedural Wide/dodge/hit/death/respawn/interaction (`AnimationChecks`); tiga style parry sukses/gagal/move/aim/support-foot (`ParryAnimationChecks`); lima actor graph/windup/attack/death/reset dan boss phase2 (`EnemyVisualChecks`). Dedicated pickup/checkpoint choreography, kualitas temporal, empat senjata×semua clip, serta tiap variasi serangan boss tidak semuanya memiliki assertion clip per state.
- Tidak menjalankan installer lama seperti `HumanoidAnimationChecks.Locomotion` karena installer tersebut mengubah prefab. Scene uji existing: `Scenes/EnemyCombatTest.unity`, `CombatTest.unity`, Stage01–05; runtime dunia/menu tetap `World14E/FiveRegions.unity`. Tidak ada scene/controller baru.

**Arti status:** READY = compatible dan usable pada cakupan bukti teknis yang disebut; PARTIAL = fallback/coverage atau bukti runtime belum lengkap; MISSING = dedicated clip yang sesuai belum ditemukan dalam aset yang diaudit; BLOCKED = pemasangan kandidat belum aman karena timing/retarget/grip belum terselesaikan. READY bukan human approval. Kolom “dependency” menyebut gap integrasi, bukan otomatis file rusak.

### Inventaris aset dan sumber

`D:/THEHOLLOWanimation` benar-benar ada:128file,107FBX loose,5GLB,1blend,1unitypackage,1ZIP,1PDF,7PNG,5TXT. Paket Kevin berisi102FBX (94animasi,2model,6weapon); pemeriksaan dilakukan langsung dari archive tanpa ekstraksi/import. Delapan FBX Kevin runtime cocok SHA256 dengan payload **unitypackage**, bukan loose FBX versi berbeda. UAL1/UAL2 runtime cocok byte dengan FBX in-place external; `Parry13A1.fbx` cocok UAL2 yang sama dengan importer khusus Sword_Block. Seluruh128original dihash awal/akhir.

Alias sumber tabel (semua relatif proyek kecuali K-src):
- **U1:** `Assets/_Project/Art/Animations/QuaterniusUAL/UAL1_Standard.fbx`: hanya Idle_Loop,Walk_Loop,Jog_Fwd_Loop diimpor.
- **U2:** `Assets/_Project/Art/Animations/QuaterniusUAL/UAL2_Standard.fbx`: hanya Sword_Regular_A/B/C diimpor.
- **PB:** `Assets/_Project/Art/Animations/QuaterniusUAL/Parry13A1.fbx`: Sword_Block saja.
- **K:** `Assets/_Project/Art/Animations/KevinIglesias/<nama clip>.fbx`:8clip directional in-place.
- **K-src:** payload `D:/THEHOLLOWanimation/KevinIglesias/Human Melee Animations FREE.unitypackage`, `Assets/Kevin Iglesias/Human Animations/Animations/Male/...`.
- **SG/SM:** `Assets/_Project/Art/Monsters/LostSkeleton/Rig_Medium_General.fbx` / `Rig_Medium_MovementBasic.fbx`.
- **L:** `Assets/_Project/Art/Monsters/MireCrawler/Leech@<clip>.fbx`.
- **G/N/D:** `Assets/_Project/Art/Monsters/ArcaneWisp/Ghost_Skull.fbx`, `LastWarden/KnightCharacter.fbx`, `Unremembered/Demon.fbx`.

Lisensi existing: UAL Quaternius CC0; Kevin Standard Unity Asset Store EULA, embedded usage, bukan redistribusi source standalone. Tidak menambah aset/download.

### Rig, hierarchy, scale, root dan attachment

- Ethan prefab `Prefabs/Player/Ethan.prefab` dipakai FiveRegions; tidak ditemukan override clips/directionalClips/parryClip/swordEnabled di FiveRegions. Enam clip utama+8directional+parry terikat, swordEnabled1. Animator controller null; tidak ada `.controller` di `_Project`. Animator di-enable oleh pemilik graph saat diperlukan, bukan dependency hilang.
- Target **MaleRanger Humanoid Avatar** GUID `e720a7ba84b87ca44846773c42a542fb`, valid/human dalam I/P; BaseMale body/head dan hair memakai bone remap existing. Hierarchy Armature→root; MaleRanger memetakan Hips→root dan toes→ball_leaf, sedangkan UAL/BaseMale memakai pelvis/ball dan Kevin B-hips/B-foot. Retarget Humanoid existing sudah terbukti untuk clip terpasang; raw clip lain tetap perlu sample pada target Ethan. Tidak mengganti skeleton atau Avatar.
- Import globalScale1/useFileScale1; model Ethan localScale(1,1,1), posisi0, procedural rest yaw180°. Graph menetapkan visual model yaw0; pergantian ownership harus mempertahankan konvensi ini. Primary anchor `QuaterniusWeaponAnchor` anak `hand_r`, localScale1, posisi sekitar(.00955,.05416,0). P memeriksa parent hand, mesh/bones/material, root motion off. Jari/secondary grip dan blade dekat lantai saat gait belum diterima manusia.
- U1 idle/walk/jog dan seluruh K loop; U2 attacks/PB nonloop. Import root rotation/Y/XZ baked, events kosong; manual graph menggunakan SetTime. Generic graph melakukan Repeat untuk idle/movement meskipun importer loopTime tidak diaktifkan, clamp death/hit/attack; ini harus dibedakan dari flag loop importer. Animator root motion/fireEvents off, model root dipulihkan setelah evaluate. Tidak ada animation event yang memberikan damage.
- Semua lima enemy/boss **Generic**, Avatar valid (I/S), tidak boleh dipasangi clip Humanoid Ethan. Scale model aktual uniform: Skeleton .59111357, Leech .7297301, Ghost .3245758, Knight .39427552, Demon .80477303. Ghost offsetY .6483706 sebelum bob visual. Curve binding dan sample bergerak S lulus; tidak ada missing script/visual collider pada actor yang diperiksa oleh suite.
- Skeleton blade anak `handslot.r`, additive strike pada `upperarm.r`; Knight sword pada `Palm.R`, additive `UpperArm.R`. Knight source membawa konversi centimetre; koreksi prop existing Sword .007 dan helmet/shoulders .01 wajib dipertahankan. Jangan menormalkan skala semua FBX menjadi1 secara membabi buta.
- Log audit I mengandung licensing access-token diagnostic dan warning API obsolete CS0618, tetapi audit sukses; tidak ditemukan warning rig/clip import pada log yang diperiksa. Ini **bukan fresh reimport/zero-warning certificate**. Final Stage A build tetap0error/11warning historis.
- Blender tidak ditemukan pada PATH, registry uninstall HKLM/HKCU (termasuk32-bit), proses, folder Blender yang umum, rekursi Program Files C:/D:, LocalAppData/Programs dan D:/SteamLibrary/steamapps/common. Portable di lokasi lain belum dapat dikesampingkan; **path/version tidak terverifikasi**. Blender tidak diperlukan untuk audit ini dan tidak dijalankan.

### Matriks player

H = Humanoid valid→MaleRanger via retarget existing; semua kandidat source-only belum terpasang. Durasi source kandidat berasal audit Unity historis, bukan perkiraan nama file.

| Aksi | Clip / source / durasi | Rig, integrasi dan playback aktual | Retarget/dependency/gap | Status |
|---|---|---|---|---|
| Idle | Idle_Loop / U1 /2.5s | H; graph idle, P | Tidak perlu retarget baru; human grip review | READY |
| Walk | Walk_Loop / U1 /1.333s | H; forward analog P; lateral/backward memakai slowed run | Tidak ada dedicated lateral/back walk | PARTIAL |
| Run | HumanM@Run01_Forward, HumanM@Run01_Backward; HumanM@StrafeRun01_ForwardRight,Right,BackwardRight,BackwardLeft,Left,ForwardLeft / K /masing-masing.6s; Jog_Fwd_Loop U1/.933s fallback | H;8arah/independent aim P | Run gait supported; bukan sprint mechanic; sliding belum human-tested | READY |
| Basic Attack | Sword_Regular_A/B/C / U2 /.433,.533,2s | H; Sword chain P, instant A; heavy styles procedural | Satu set Sword; style berat belum punya clip chain sesuai | PARTIAL |
| Wide Slash | Tidak ada clip bound; Sword_Heavy_Combo U2/4.333s atau Sword_Dash/1.567s hanya kandidat | Procedural synchronous impact P; kandidat H belum runtime | Source tidak sesuai instant hit +.25s recovery; jangan delay hit | PARTIAL; kandidat BLOCKED |
| Dodge | Tidak ada clip bound; Roll U1/1.467s kandidat | Procedural/collision/iframe P | Roll terlalu panjang untuk.25s, ~5.87× bila dipaksa penuh; tidak ada Kevin dodge | PARTIAL; kandidat BLOCKED |
| Parry | Sword_Block / PB /1.233s | H hybrid upper-body+.12→.49s sample, frozen lower body, grip correction;3style P | Retarget raw squat/low blade tidak cocok; pertahankan ParryPresentation | READY (hybrid existing) |
| Hit Reaction | Tidak ada clip bound; Hit_Chest/.333s, Hit_Head/.433s U1; HumanM@CombatDamage01 K-src/1s | Procedural.18s P; kandidat H source-only | Perlu expose subclip, selective sample/priority/pose test; tanpa hit lock baru | PARTIAL |
| Death | Tidak ada clip bound; Death01 U1/2.4s; HumanM@Death01 K-src/.733s | Procedural death→respawn P; kandidat H source-only | Perlu terminal pose/clamp/root+respawn reset; belum retarget runtime kandidat | PARTIAL |
| Pickup | Tidak ada clip bound; PickUp_Table U1/.833s; Interact U1/2s | Generic interaction gesture.22s; P memakai StageClue, bukan dedicated pickup clip | Perlu rig/weapon grip+height review; reward tetap synchronous | PARTIAL |

### Empat senjata: tiga style, bukan empat animasi unik

| Senjata | Binding/style dan clip aktual | Rig/playback | Retarget/dependency/gap | Status |
|---|---|---|---|---|
| Sword (Rusty Sword) | Sword.asset; U2 A/B/C; Wide Slash procedural; PB parry | H; direct P combo/parry | Secondary grip tidak diperlukan untuk1H; human blade clearance pending | READY basic/parry; PARTIAL keseluruhan |
| Greatsword | Greatsword.asset; Heavy Slash/Cross Slash/Overhead Slam dan Charged Cleave procedural; PB | H locomotion/parry P; procedural combo suite P | K-src Combat/2H/HumanM@Attack2H01.fbx1.6s hanya satu motion, bukan3distinct; belum grip dua tangan/timing valid | PARTIAL; clip chain sesuai MISSING |
| Battle Axe | BattleAxe.asset; Diagonal/Reverse Chop/Sweeping Finisher dan Spinning Strike procedural; PB | H locomotion/parry P; procedural combo suite P | Tidak ada chain axe sesuai yang diverifikasi; U2 TreeChopping_Loop bukan otomatis combat360° | PARTIAL; clip chain sesuai MISSING |
| Guardian Blade | Item weaponStyle GUID menunjuk **Sword.asset**; bonusATK+4; U2 A/B/C+PB shared | Jalur H sama Sword; equip/combat empat weapon P di five-region, tidak ada dedicated Guardian skeletal capture | Deskripsi “heavy blade” tidak menjadikannya Greatsword style; tidak perlu retarget baru, weapon-specific visual acceptance belum lengkap | PARTIAL (shared Sword) |

Tidak mengubah damage/range/cooldown/acquisition. Greatsword/Axe tersedia pada grant Editor/QA existing; audit ini tidak menambahkan jalur pickup normal. IronSword juga ada sebagai item existing tetapi bukan style keempat.

### Matriks enemy dan boss

Semua baris di bawah Generic pada rig sendiri, **tanpa retarget baru** untuk clip bound. S menegaskan curve binding dan motion nyata. P menegaskan graph/encounter; untuk idle/movement/hit tidak semua state memiliki assertion ActiveClip tersendiri sehingga tidak dinaikkan menjadi verifikasi temporal menyeluruh.

| Actor / aksi | Clip exact / sumber / detik | Integrasi dan playback | Dependency/gap | Status |
|---|---|---|---|---|
| Lost Skeleton idle | Idle_A / SG /1.067 | graph bound; S; P graph/reset | runtime idle-specific assertion terbatas | PARTIAL |
| Lost Skeleton move | Walking_A / SM /1.067 | graph dari velocity; S, P encounter | locomotion-specific temporal review | PARTIAL |
| Lost Skeleton attack | Tidak ada; idle+upperarm.r additive | procedural P windup/attack | dedicated melee clip tidak ada dalam SG/SM diaudit | PARTIAL; clip MISSING |
| Lost Skeleton hit | Hit_A / SG /.667 | graph hit/stagger S; P damage | selected hit tidak diassert terpisah | PARTIAL |
| Lost Skeleton death | Death_A / SG /.8 | S+P ActiveClip/death/reset | tidak ada dependency missing | READY |
| Mire Crawler idle | Idle / L /3 | graph S; P graph/reset | idle temporal review | PARTIAL |
| Mire Crawler move | Crawl / L /2 | graph S; P encounter | movement clip assertion terbatas | PARTIAL |
| Mire Crawler attack | Lunge / L /2.2 | clock-remap S; P windup/attack | contact sample40% belum proof tepat contact mesh | PARTIAL |
| Mire Crawler hit | Hit / L /.5 | S; P damage | hit timing/selection review | PARTIAL |
| Mire Crawler death | Death / L /2 | S+P ActiveClip/death/reset | tidak ada dependency missing | READY |
| Arcane Wisp idle | CharacterArmature\|Flying_Idle / G /1.167 | graph+bob S; P graph/reset | idle temporal review | PARTIAL |
| Arcane Wisp move | CharacterArmature\|Fast_Flying / G /.833 | graph S; P encounter | movement-specific review | PARTIAL |
| Arcane Wisp attack | Tidak ada; idle+tilt procedural | P windup/attack; projectile oleh EnemyBrain | Punch/Headbutt G tersedia tetapi bukan verified ranged cast | PARTIAL; cast MISSING |
| Arcane Wisp hit | CharacterArmature\|HitReact / G /.467 | S; P damage | hit selection belum assertion tersendiri | PARTIAL |
| Arcane Wisp death | CharacterArmature\|Death / G /.667 | S+P ActiveClip/death/reset | tidak ada dependency missing | READY |
| Last Warden idle | HumanArmature\|Idle_swordRight / N /3.333 | graph S; P graph/reset | tetap Generic meski prefix HumanArmature | PARTIAL |
| Last Warden move | HumanArmature\|Walking / N /1.25 | graph S; P encounter | stride/prop review | PARTIAL |
| Last Warden attack | Tidak ada; upperarm strike/sweep procedural | P attack, phase2;3strikes gameplay existing | Run_swordAttack/.833s, swordAttackJump/1.167s N candidates; stationary/root/telegraph belum sesuai | PARTIAL; candidate BLOCKED |
| Last Warden hit | Tidak ada; idle+tilt saat selected hit | procedural fallback; P phase damage | dedicated hit tidak ada dalam N | PARTIAL; clip MISSING |
| Last Warden death | HumanArmature\|Death / N /1.417 | S+P ActiveClip/death/reset | prop clipping human pending | READY teknis |
| Unremembered idle | CharacterArmature\|Idle / D /1 | graph S; P graph/reset | idle review | PARTIAL |
| Unremembered move | CharacterArmature\|Walk / D /1 | graph S; P encounter | move review | PARTIAL |
| Unremembered attack | CharacterArmature\|Punch / D /.867 | S; graph memakai Punch untuk strike0/1; Pulse strike2 procedural | P attack bukan semua-strike clip check; tidak ada dedicated sweep/Pulse | PARTIAL |
| Unremembered hit | CharacterArmature\|HitReact / D /.6 | S; P phase damage | selected hit tidak diassert terpisah; damage saat striking tidak selalu memotong attack | PARTIAL |
| Unremembered death | CharacterArmature\|Death / D /.767 | S+P ActiveClip/death/reset | tidak ada dependency missing | READY |

Phase transition kedua boss memakai rune/telegraph existing dan lift visual maksimum.06m selama pause1.5s; tidak ada transition cinematic/clip khusus. P memeriksa Phase2+IsTransitioning, bukan kualitas koreografi. Defeat tidak menunggu event clip untuk reward/progression.

### Interaksi

Item pickup/gate/Memory Echo menggunakan `StageInteraction.TryInteract`: target/range/LOS/pause/death/Normal gate, `Current.Interact()` terjadi sebelum `OnInteracted`, gesture Ethan.22s tidak mengunci gerak atau menunda reward. MemoryEchoPickup memvalidasi ulang target kemudian TryCollect; journal/progression tetap existing. StageGate memiliki animasi daun100° atau lift3.2m selama1.5s, barrier/NavMeshObstacle nonaktif setelah selesai; jangan mengubahnya menjadi event clip player. **Checkpoint memakai trigger Enter/Stay→SetCheckpoint/Commit**, bukan OnInteracted: tidak ada dedicated gesture checkpoint yang terhubung. Item/gate/Echo PARTIAL (gesture shared); dedicated checkpoint gesture MISSING, fungsi checkpoint sudah implemented. Kandidat pickup table tidak otomatis cocok pickup lantai atau berdiri di gate.

### Timing dan risiko integrasi

| Authority yang dipreservasi | Nilai/risiko konkret |
|---|---|
| ParrySystem + FiveRegions serialized | active.20s,recovery.25s,cooldown1s,arc120°,stagger1s; input buffer.10s. Sampling visual.45s bukan parry window. Jangan menambah AnimationEvent/trigger resolver |
| PlayerCombat/Controller dodge | distance3m,duration.25s,cooldown1.2s,invulnerability.20s; CharacterController/collision satu-satunya displacement. Root-motion Roll akan menggandakan gerak |
| Sword + Guardian combo | windup/active/recovery/cooldown: A0/0/.25/.5; B.12/.06/.32/.55; C.20/.08/.47/.8. A override serialized PlayerCombat tetap authority; source impact.23/.25/.65 dan C crop.32–1.65. Menambah anticipation A menggeser damage |
| Sword Wide Slash | instant sweep,range3,arc160°,multiplier1.8,recovery.25,cooldown4. Clip heavy panjang tidak cocok penuh |
| Greatsword combo/heavy | A/B .4/.1/.55/1.15; finisher .55/.12/.78/1.5; heavy .75/.12/.8/4. Clip1.6s tunggal tidak menyediakan3silhouette; secondary hand perlu validasi |
| Axe combo/heavy | A/B .18/.1/.42/.8; finisher .28/.12/.6/1.05; heavy .35/.18/.6/4,arc360°. Jangan ubah sweep menjadi hit mesh/weapon collider |
| EnemyBrain | Skeleton/Wisp attack.12s; Crawler.25s dengan Agent.Move maksimal8m/s+NavMesh raycast; graph attack source0–.4windup,.4–.65active,.65–1recovery. Tidak boleh menambahkan lunge kedua |
| LastWarden FSM (kedua boss) | thresholdHP.5,pause1.5s,active.12s. Warden windup.8/1.05/1.25; Unremembered.85/1.15/1.5. Phase2 recovery berbeda. Gunakan CurrentStrike/StateRemaining, jangan clip.length sebagai timer |
| Ownership/action priority | death→attack→dodge→parry→hit→interaction→locomotion; graph→procedural rest/yaw change bisa snap. Hindari dua bone writer/AnimatorController paralel; preserve pause/reset/equip/travel/fallback |

Batas historis yang masih relevan:12B5 preview pernah memakai skinning buffer stale (diagnostic harus BakeMesh/frame-correct);12B5A memperbaiki sector360° tetapi foot sliding belum disahkan;13A1 raw Sword_Block membutuhkan lower-body freeze dan koreksi grip. Jangan mengulang integrasi yang sudah bekerja atau menganggap raw retarget hasil akhir.

### Rencana bertahap setelah persetujuan

1. **B2 yang direkomendasikan: scope sempit, locomotion+Sword existing terlebih dahulu.** Gunakan graph/Avatar/anchor existing, review transisi dan blade clearance dengan camera gameplay, parameter visual hanya bila temuan terukur. Pertahankan eight-direction gait, instant A, B/C timing dan hybrid parry. Ukur pose/root/contact pada semua4weapon termasuk Guardian secara eksplisit. Tidak ada alasan mengganti rig/controller.
2. **Subgate kandidat B2:** expose hanya subclip terpilih dari aset existing melalui perubahan importer terkontrol setelah approval, tanpa overwrite binary; preview Hit_Chest/Death01 terlebih dahulu bila diperlukan. Wajib buktikan target retarget, root bounds, grip, interrupt/death/respawn dan timing sebelum binding runtime. Wide Slash/Roll tetap **BLOCKED untuk pemasangan langsung**; jangan speed-up penuh demi checklist. Jika kualitas tidak memadai, pertahankan fallback.
3. **B3:** audit pose/timing dua tangan K Attack2H/U2 candidate per strike; tidak mengklaim tiga combo baru dari satu take. Greatsword/Axe dapat tetap procedural; Guardian tetap shared Sword. Ini otorisasi terpisah.
4. **B4:** Generic actor masing-masing; prioritaskan telegraph/attack-clock readability existing, hit feedback dan Pulse/sweep distinction. Candidate Knight running/jump tidak dipakai sebelum stationary/attachment test. Pertahankan NavMesh dan FSM/threshold/reward.
5. **B5:** shared interaction cosmetic only; pickup/gate/Echo/checkpoint masing-masing diuji dengan cancellation/travel. Checkpoint tidak perlu dipaksa menjadi interaksi tombol. Tidak menambah delay progression.
6. **B6:** existing13suite termasuk integrated, attack-parry, combat, enemy-parry, five-region, narrative/journey/both endings; tambah hanya assertion gap nyata (Guardian clip path, seluruh boss strike sample, interrupted new clip). Windows QA output baru terisolasi yang disepakati, **bukan overwrite Phase20QA/Development/Phase19QA**. Menu startup, death/respawn, scene travel, Memory Echo/Journal dan dua ending tetap gates. Human gameplay/visual/DS4/audio tetap tahap manual.

### Gate B1 dan preservasi

| Gate | Hasil | Bukti |
|---|---|---|
| 1 Existing systems inspected | PASS | graph/fallback/parry/attachments/input/test scenes ditelusuri |
| 2 Clips inventoried | PASS |115Unity imported,180historical source inventory,128external files+package hash matches |
| 3 Player rig assessed | PASS | valid Humanoid, exact prefab refs, mapping/scale/root/anchor + P |
| 4 Four weapons assessed | PASS | tiga style; Guardian shared Sword; heavy chain gaps eksplisit |
| 5 Enemy/boss assessed | PASS |5Generic rigs, S+P dan matrix keterbatasan |
| 6 Timing risks identified | PASS | parry.20,dodge.25,instant strike, source warp, ownership/locks |
| 7 Integration plan prepared | PASS | B2 terbatas dan subgate kandidat; B3–B6 bersyarat |
| 8 Preservation confirmed | PASS |1294source identik,3accepted builds,128external originals,Stage A evidence/Phase19 acceptance/template identik |

Build manifests: Development315file/207793761byte; Phase19QA316file/209910288byte; Phase20QA319file/210218577byte. Tidak ada Unity/build/import/gameplay/main-menu change pada B1. GDD/PDF diperbarui untuk status audit, desain/alur gameplay tetap. Phase19 **8PASS/2BLOCKED**; human gameplay/visual, physicalDS4, subjective audio **NOT TESTED**; Journey02/focus/hitch historis tidak terselesaikan oleh audit.

**HOLLOW_PHASE20_STAGE_B1_AUDIT_READY** — delapan gate audit lulus, bukan animasi sudah diimplementasikan atau semua kandidat compatible. **STOP sebelum B2–B6; ketidakcocokan kandidat tetap terbuka dan persetujuan eksplisit wajib sebelum integrasi.**

## Cinematic dan narrative

Stage C **NOT STARTED**. Sequence20–35detik dan SKIP masih target, bukan fitur. Tiga kalimat narasi usulan belum menjadi canon; konsistensi Ethan sebagai manusia modern (bukan guardian amnesia) wajib ditinjau sebelum implementasi.

Stage D **NOT STARTED**. Memory Echo, journal, enam refleksi, Forgotten Promise, Names Beneath the Stone, Weight of Choice, Seal dan Release tetap existing. Tidak ada lore/ending trigger/outcome/quest baru. Stage E menyeluruh belum dimulai; regresi yang dijalankan pada Stage A hanya untuk menjamin perubahan runtime menu.

## QA dan build

- `menu-create-01`: marker HOLLOW_20_MENU_CREATED dan scene tersimpan; shell timeout120s saat shutdown. Exit Unity/wrapper tidak tersedia; bukan PASS proses.
- `MainMenuQAProbe` opt-in hanya pada Editor/development dan flag `-hollowMenuQA`: mengirim input virtual melalui Input System, memeriksa menu/settings/display/fresh world/restart. Tidak memodifikasi combat/progression state.
- `menu-check-01`:28pemeriksaan Editor PASS, exit Unity/wrapper0/0. Perubahan fingerprint awal→akhir hanya penambahan meta hasil import; baseline delta diverifikasi. Keyboard/controller virtual/mouse, settings gain, Keep/Cancel/timeout, credits, quit cancel, Start, ownership tunggal, checkpoint, HP tanpa immunity dan restart sah lulus.
- `regression-01-focused`: PASS0/0. `regression-01-narrative`: FAIL1/1 karena runner belum membuat direktori journal-content.txt, bukan assertion gameplay. Runner diperbaiki membuat direktori sebelum launch; retry berlabel02, evidence gagal dipertahankan.
- **13/13 suite PASS0/0:** presentation, narrative (retry02), five-region, lifecycle, journey, dark-ui, attack-parry, polish, audio, combat-audio, combat, enemy-parry, integrated parry animation. Hash log/fingerprint konsisten. Journey memverifikasi Seal/Release beserta restart/rollback; five-region mencakup Rusty Sword, Greatsword, Battle Axe, Guardian Blade dan kedua boss. Suite existing memakai fixture pengujian terkontrol; bukan human playthrough atau resolusi Journey02 Phase19.
- Output terisolasi yang ditetapkan: `Builds/Phase20QA/TheHollowBelow_Phase20QA.exe`. Development dan Phase19QA dilindungi.

### Windows final dan investigasi harness

- Build awal01 berhasil0/0 tetapi Windows01 FAIL1/1 pada menu startup: probe menunggu20frame saat splash/initial activation belum selesai. Launch tanpa probe menunjukkan main menu terlihat. Probe diperbaiki menunggu menu tersedia dengan deadline30detik; assertion startup tetap wajib.
- Editor `menu-check-02` PASS28checks,0/0. Build02 berhasil; Windows02 lulus startup dan16checks sampai display auto-revert, lalu gagal klik Credits. Pointer OS yang aktif bersamaan dengan mouse virtual setelah display mode change mengganggu input sintetis. Probe opt-in kini menonaktifkan perangkat input non-test pada proses QA saja; input normal game tidak berubah.
- **Final build03 Succeeded,0error/11warning**, Unity/wrapper0/0, build report210218577byte. Satu folder Phase20QA dipakai ulang; sebelum mengganti output, manifest seluruh payload build sebelumnya diverifikasi. Log percobaan gagal dipertahankan. Serialization generated DefaultVolume/settings dipulihkan dengan guard hash/reconstruction existing.
- **windows-menu-03 PASS29checks**, player/wrapper0/0: keyboard/mouse/gamepad virtual, Controls, gain audio, display Keep/Cancel/timeout dan actual resolution/mode rollback, Credits pagination, quit cancel, Start sah, ownership tunggal, AwakeningCheckpoint, HP penuh tanpa immunity/progression bypass, restart, preferences tetap terbawa. Tidak ada exception/error/warning di Player.log final.
- **windows-quit-01 PASS**, player/wrapper0/0: Escape membuka konfirmasi, Enter memicu Quit melalui input action dan Application.Quit; exit diamati runner eksternal.
- Lima capture final1280×720 (home, controls, settings, credits, start-game) ditinjau teknis: teks/tombol terlihat, selected biru, controls/credits terbaca, gameplay menunjukkan Ethan level1/HP100/Rusty Sword/3potion/0progress. Backdrop sangat sederhana; arch sebagian tertutup panel, dan kolom kanan controls belum rata sempurna. Ini catatan polish visual nonkritis, bukan artistic/human approval.
- Setelah13suite, perubahan source hanya probe opt-in dan guard rebuild Editor. `review.py` merekonstruksi hash tepat kedua file versi pra-perbaikan lalu mencocokkan fingerprint seluruh source dengan13suite: production/menu/gameplay tidak berubah. Final Windows memvalidasi probe terbaru. Regresi sukses tidak diulang tanpa perubahan relevan.

### Preservasi dan acceptance

`Evidence/Phase20/stage-a-review.json` dan `preservation.json`:1277/1282original identik; hanya StageTravel reset, tiga HUD audio partial, dan EditorBuildSettings berubah sesuai lingkup. Enam file baru beserta meta,674GUID unik. Semua lima region/prefab/aset, combat clocks, empat senjata, enemy/boss FSM, Memory Echo/Journal dan ending source identik. Tidak ada permanent save/load.

Accepted Development315file/207793761byte dan Phase19QA316file/209910288byte identik; acceptance Phase19 dan9original GLB Jogja identik. Template PDF asli dipreservasi. GDD editable/PDF/flowchart disinkronkan; enam halaman/satu gambar tanpa text overflow.

| Gate Stage A | Hasil |
|---|---|
| Regresi required | PASS13suite + Editor28checks |
| Isolated Windows build | PASS build03 |
| Runtime menu/settings/start/quit | PASS29checks + separate quit |
| Source/accepted build preservation | PASS hash verification |
| Critical Stage A regressions | Tidak ada yang masih terbuka pada cakupan teruji |
| Human visual/gameplay, physical DS4, subjective audio | NOT TESTED |

**HOLLOW_PHASE20_STAGE_A_TECHNICAL_READY** — hanya Stage A; bukan penyelesaian Phase20 atau Expo readiness.

## Known issues / gates

Journey02 timeout1350s dan hitch1816,26ms/101,1626ms tetap OPEN_UNATTRIBUTED. Eksperimen focus19.1 INVALID; tidak ditutup oleh pengujian menu. Wet footsteps, dedicated boss music dan ending music belum diselesaikan. Optimasi/import Jogja tetap toolchain-blocked. Expo readiness tidak dinyatakan.

**Stop gate aktual:** B2 telah dikerjakan dengan hasil6PASS/4PARTIAL. Tunggu persetujuan eksplisit untuk pekerjaan lanjutan; B3–B6/cinematic tidak dimulai.
