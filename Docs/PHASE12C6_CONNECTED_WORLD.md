# Phase12C.6 — Connected World & Dungeon Identity Overhaul

**Implementasi lima stage dan validasi otomatis selesai. Penerimaan artistik, DS4 fisik, dan profiling Windows1080p masih PENDING. STOP setelah12C.6.**

## Audit dan baseline

Proyek `D:/the hollow`, Unity6000.6.4f1/URP17.6.0. Progress/state/roadmap, laporan12C.1–12C.5, snapshot/StageTravel, lima scene YAML aktual, prefab, generator, respawn/checkpoint, restart, UI/puzzle, population/patrol, lighting dan cutaway diperiksa. Final hash12C.5 Assets/Packages/ProjectSettings cocok: **0 mismatch**. Sebelas hasil gate/integrated/standalone12C.5 exit0 beserta marker atmosfer diverifikasi.

Baseline byte-verified sebelum perubahan proyek: **1.694 file**, `D:/HollowConnected12C6/Backup`; dibuat2026-10-26T21:24:17.307621. Manifest5.219 file sumber environment/monster. Baseline menolak overwrite. Snapshot proses menunjukkan Unity Hub/licensing, satu OpenCode CLI dan service, tanpa Unity Editor proyek atau CLI coding kedua yang terlihat; ini pengamatan proses, bukan pemantauan semua kemungkinan writer. Tidak ada Git repository/commit.

`ConnectedWorldChecks.Audit` membuka kelima scene di Unity, mengklasifikasikan33 TextMesh, memeriksa ketiadaan design markers campaign, lalu mengekspor hierarchy/components/materials/bounds/light/particle/resident/patrol melalui AtmosphereAudit. Preflight exit0,197 prop existing terkonfirmasi. Semua evidence12C.6 dirutekan ke folder baru; evidence historis tetap identik.

## Kontinuitas empat batas

| Batas | Implementasi kedua sisi |
|---|---|
| Forsaken Gate → Drowned Halls | Lengkung Gothic batu kehijauan, pier aus, grate drainase, dinding rusak dan fern; cahaya benteng hangat bertemu identitas banjir dingin existing. |
| Drowned Halls → Forgotten Archive | Portal berkerabat, drainase dan wet masonry masih terlihat; tumpukan buku pertama menghubungkan infrastruktur dengan ruang arsip lebih kering. |
| Forgotten Archive → Broken Sanctum | Lengkung batu bernuansa sanctum, pedestal altar dan buku; transisi dari penyimpanan pengetahuan ke ruang ritual. |
| Broken Sanctum → Heart | Masonry gelap kebiruan, altar rusak, batu terekspos dan obelisk emissive; motif upacara berlanjut ke core. |

Portal batas ditempatkan sebagai bingkai/recess sisi koridor, bukan pintu interaktif baru. Lima scene tetap terpisah. Perubahan tidak menciptakan tangga fisik atau elevasi baru; kesan descent berasal dari motif, warna, cerita lingkungan dan presentasi transisi. Material pasangan berasal dari keluarga bersama, dengan warna per-region. Lighting12C.5 dan seluruh light counts tetap.

## Arsitektur, landmark dan ruang kosong

**110 instance prefab dekoratif terverifikasi** ditambahkan:17/25/28/22/18 untuk Stage1–5. Semua memakai wrapper LivingDungeon existing, tanpa import eksternal baru. Lima material masonry regional dan satu material inlay verdigris baru; texture grain12C.5 digunakan ulang. Root baru `ConnectedWorld12C6` terpisah dari197prop/25group/23emitter existing.

- Kusen kotak `Doorway`/`StoneArchway` memperoleh shell Gothic aus di posisi yang sama. Renderer kusen lama disembunyikan; transform dan collision tetap. Gate bergerak tetap existing.
- Stage1: bingkai guard architecture, weapon stand dan banner perimeter Forsaken Gate.
- Stage2: bingkai reservoir, grate memanjang dan chain coil menguatkan fasilitas drainase.
- Stage3: susunan buku dengan framing batu memperjelas landmark arsip.
- Stage4: kolom dan altar sakral pada perimeter arena.
- Stage5: kolom rusak dan obelisk mempertegas ritual core.

Klasifikasi komposisi: **A** pusat encounter/arena adalah combat clearance; **B** foreground dan channel kamera tetap terbuka; **C** pusat arena/lorong akhir menyimpan dramatic negative space; **D** strip sisi koridor, kusen generik dan perimeter timur/belakang menerima detail. Tidak ada pengisian pusat pertarungan. Dekorasi arena baru berada di luarX±9,8 padaZ23–42, diperiksa otomatis. Floor grid/topologi utama dipertahankan; repetisi dikurangi lewat framing dan landmark, belum hilang seluruhnya.

## Label, marker dan UI

`label-audit.tsv` mencatat33 label (4/8/9/5/7). Semua ternyata petunjuk, identitas puzzle, interaksi, aksesibilitas atau pilihan ending; **tidak ada debug-only label di lima campaign scene**. Teks/ukuran/posisi tetap, tint putih diganti parchment yang lebih selaras. Label leverI/II/III, fungsi kontrol, Shield/Eye/Flame, Memory dan THE SEAL/THE RELEASE tetap terbaca.

HUD objective/progress/HP/boss/interaction/inventory/journal tetap. Diagnostic HUD dan `DesignMarkers_NoGameplay` hanya berada pada scene pengujian; campaign sudah tidak menggunakannya. `marker-audit.tsv` mencatat rune/marker visual; checkpoint dan clue inlays memakai verdigris lebih redup. Rune batas arena, feedback puzzle dinamis, telegraph, key dan ending tetap memiliki kontras gameplay. Tidak menghapus informasi penting untuk mengejar screenshot bersih.

## Presentasi perpindahan scene

`StageTravel.TryContinue` tetap memvalidasi completion/death/loadability, menangkap satu snapshot dan memanggil satu `SceneManager.LoadSceneAsync(..., Single)`. `StageTransitionPresentation` menambahkan overlay sementara:

1. Fade-out0,22detik memakai unscaled time, sehingga bekerja saat completion membekukan timeScale.
2. Operasi load existing berjalan; activation dilepas setelah fade-out.
3. Pesan tujuan dan titik animasi menandai loading aktif.
4. Setelah scene tiba/Start mengonsumsi snapshot, fade-in0,3detik dan overlay dihancurkan.

Tidak ada save manager/streaming baru atau perubahan PlayerStageSnapshot. Guard duplicate continue dan restart loading tetap. OnDestroy melepas subscription dan melepaskan activation jika diperlukan. Start stage berikut tetap mengatur entry snapshot/spawn/safety dan timeScale. Tes campaign memeriksa satu overlay, exact RPG/HP/inventory/journal/flags, satu Ethan/HUD, dan disposal fade dalam timeout waktu nyata.

## Kamera dan preservasi gameplay

IsometricCameraFollow serta algoritme AtmosphereOcclusion12C.5 tidak diubah. Kandidat dekorasi solid ditambahkan ke daftar existing. Portal samping batas dikecualikan dari AABB cutaway: AABB lengkung mencakup lubang kosong sehingga awalnya membuat lengkung menghilang. Koreksi visual GateA memindahkan lengkung yang semula melintang ke sisi koridor untuk membuka channel Ethan; GateA diulang sebelumGateB.

Original197props/25groups/23emitters,13tipe/34enemy placements, patrol, NavMesh, colliders, light/particle configuration, key/gateS1, leverII→I→III, puzzle simbolS3, Warden/reward, boss final/Forgotten Pulse, Seal/Release, checkpoints/restart, movement/combat/animation/RPG/Memory tetap. Semua candidate existing dipertahankan dan restoration visibility/material diuji oleh suite atmosfer.

## Validasi aktual

| Run final | Exit | Bukti |
|---|---:|---|
| Preflight / baseline capture | 0 / 0 | `preflight-result.json`, `baseline-captures-result.json` |
| GateA, pasangan1→2 | 0 | `gate1-refined-result.json` |
| GateB, pasangan2→3 | 0 | `gate2-result.json` |
| GateC, pasangan3→4 | 0 | `gate3-result.json` |
| GateD, pasangan4→5 | 0 | `gate4-result.json` |
| GateE, cleanup seluruh stage | 0 | `gate5-result.json` |
| Integrated final | 0 | `integrated-final-result.json` |
| Setup | 0 | `regression-SetupPlayModeCheck-result.json` |
| Movement | 0 | `regression-PlayerMovementChecks-result.json` |
| Dungeon | 0 | `regression-DungeonPrototypeChecks-result.json` |
| Combat | 0 | `regression-CombatChecks-result.json` |
| Enemy AI/Parry | 0 | `regression-EnemyParryChecks-result.json` |

GateA–D masing-masing menjalankan seluruh inherited integrated suite, ditambah capture/validasi khusus kedua stage pasangan. GateE memeriksa semuanya. Integrated final mencatat **4 campaign,16 handoff,16 fade selesai,Seal2×/Release2×,275EXP**. Input keyboard/virtualDS4, checkpoint/restart, puzzle, boss phases, humanoid/enemy visuals/variety, living environment dan atmosfer lulus.

Marker nyata final: `HOLLOW_CONNECTED_WORLD_12C6_CHECKS_OK`, `HOLLOW_ATMOSPHERE_12C5_CHECKS_OK`, `HOLLOW_LIVING_DUNGEON_12C4_CHECKS_OK`, `HOLLOW_ENEMY_VARIETY_12C3_CHECKS_OK`, `HOLLOW_ENEMY_VISUAL_12C2_CHECKS_OK`, `HOLLOW_CORE_ACCEPTANCE_CHECKS_OK`, seluruhStage01–05/RPG/Memory/puzzle/animation/combo/weapon suite. Marker12C.6 hanya dicetak oleh successful integrated finish.

**Kegagalan historis transparan:** `integrated-result.json` exit1 karena assertion disposal fade memakai120frame; batch dapat menjalankan120frame lebih cepat dari0,3detik real-time. Batas pengujian diperbaiki menjadi3detik real-time, konsisten dengan unscaled fade, lalu integrated final exit0. Integrity script awal juga exit1 karena normalisasi warna TextMesh mengasumsikan inline color; diff membuktikan hanya nested `rgba` berubah. Parser diperbaiki secara spesifik; tidak melonggarkan pemeriksaan gameplay.

## Evidence visual

Folder [`Evidence/Phase12C6`](Evidence/Phase12C6) memuat **48 PNG kamera gameplay1920×1080**:

-15before +15after: entry/exit/landmark kelima stage (`*-boundary-stageN-*`).
-18after: corridor/room/combat tiap stage, kedua boss arena dan projectileStage3 (`after-stageN-*`).
-[`boundary-comparison.jpg`](Evidence/Phase12C6/boundary-comparison.jpg): empat pasangan exit→entry berdampingan, diturunkan dari PNG tersebut.

Menggunakan Camera.main dengan IsometricCameraFollow, authored lighting dan cutaway normal, tanpa diagnostic fill. Capture menempatkan Ethan dengan fixture/invulnerability dan menjaga authoredAI; bukan natural playthrough. Exit capture menunjukkan posisi/composition, bukan bukti gate sudah diselesaikan; bukti completion datang dari campaign tests. Camera.Render tidak mencakup IMGUIHUD/overlay fade. Kualitas fade secara perseptual masih harus diperiksa PlayMode manusia. Enemy closeups/room-centered inherited screenshots dalam folder adalah diagnostik, bukan bukti artistik utama.

## Audit preservasi dan berkas

`integrity-manifest.json` mencatat daftar seluruh modified/added/deleted, GUID, delta scene dan hash. **1.476 file terlindungi identik;5.219 file eksternal identik;0deleted;0existing GUID changes;0gameplay YAML violations.** StageTravel adalah satu pengecualian runtime existing yang disengaja untuk hook presentasi; semua runtime gameplay lain tetap byte-identik. Original prefab/material/NavMesh/Packages/ProjectSettings/evidence historis tetap.

Berkas existing yang berubah: lima scene, StageTravel, lima editor files (`AtmosphereAudit`, `AtmosphereChecks`, `LivingDungeonChecks`, `Stage01Checks`, `CoreAcceptanceChecks`), lalu progress/state/roadmap. Tambahan: ConnectedWorldSetup/Checks, StageTransitionPresentation, material regional/inlay dan meta, laporan/evidence.110PrefabInstance tambahan berisi mesh dekoratif verified tanpa Collider/NavMeshObstacle/behaviour gameplay. Record renderer stripped adalah referensi prefab, bukan seluruhnya mesh baru.

Reproduksi: `D:/HollowConnected12C6/run.ps1 -Method ConnectedWorldChecks.RunIntegrated -Label <nama-baru>`; standalone memakai `<Suite>.Run`. `baseline.py` menolak baseline yang sudah ada; `integrity.py` membandingkan backup terlindungi. Installer menolak group yang sudah ada; jangan menjalankan ulang installer pada scene selesai.

## Keterbatasan dan performa

- Floor grid dan bentuk ruang modular tetap jelas. Sebagian dekorasi arena berada di balik dinding; landmark tidak selalu dominan dari setiap posisi kamera. Side portal memberi motif/recess, bukan jalur fisik baru.
- Label esensial dan rune cyan/purple tertentu tetap terlihat; ini keputusan keterbacaan, bukan klaim cleanup visual total. Cutaway diskret dapat masih terlihat berpindah; shell doorway menggunakan kandidat existing-style sehingga harus diuji sepanjang gerakan kamera.
- Material/mesh reused;110instance tambahan,6material baru,0light/particle tambahan. Tidak ada profiling draw-call/CPU/GPU/GC build Windows; **tidak mengklaim60FPS** atau targetRTX4050 terpenuhi hanya dari batch.
- Fade mempertahankan async load existing; stutter aktivasi scene pada hardware target belum diukur. Audio provenance12C.5 tetapBLOCKED; tidak ada import audio.

## Checklist penerimaan manual — PENDING

- [ ] Mainkan seluruh campaign secara alami; bandingkan empat pasangan batas dan rasa turun ke satu dunia.
- [ ] Uji E/Square berulang saat completion; fade-out/message/fade-in lancar, tanpa load ganda atau black screen macet.
- [ ] Nilai framing doorway, kontinuitas material, decay dan identitas lima region; cek side portal tidak membingungkan sebagai pintu interaktif.
- [ ] Periksa landmark dari lintasan normal, komposisi ruang dan pengurangan grid yang dirasakan.
- [ ] Pastikan semua petunjuk/label dapat dibaca pada1080p; tidak ada diagnostic UI dalam campaign normal.
- [ ] Bergerak di bawah/sekitar setiap arch, sepanjang koridor dan foreground; Ethan/enemy/projectile terlihat, cutaway pulih, tidak ada popping mengganggu.
- [ ] Lawan encounter dan kedua boss; jaga telegraph, dodge/parry clearance, arena boundary dan akses reward.
- [ ] Selesaikan key/gate,II→I→III,archive symbols,optional oath,Seal sertaRelease.
- [ ] Mati/respawn di setiap checkpoint; restart stage setelah handoff tetap mempertahankan entry loadout dan menghapus progres lokal sesuai kontrak.
- [ ] Uji DS4 fisik: movement,Square,Cross,Options,Touchpad,combat dan transisi.
- [ ] Profiling Windows1920×1080 padaRTX4050/16GB: CPU/GPU frame time,1%low,draw calls,GC/memori dan hitch empat load; catat hasil nyata.

**Berhenti padaPhase12C.6. Tidak memulai fase berikutnya.**
