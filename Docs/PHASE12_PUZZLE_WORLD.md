# Phase12 — Puzzle Depth & World Consistency

**Status: implementasi selesai; integrated acceptance dan lima regresi terpisah lulus, enam proses exit0. Manual acceptance pending. STOP, tunggu persetujuan eksplisit untuk pekerjaan berikutnya.** Tambahan puzzle serta directive world consistency diotorisasi pengguna setelah Phase12A. Bukan otorisasi animasi/cinematic/save atau fase selanjutnya. Laporan Bahasa Indonesia; evidence Phase12A tetap historis.

## Temuan, sebab dan keputusan

| Stage | Sebelumnya / masalah | Perubahan terkecil dan jalur penalaran |
| --- | --- | --- |
| 1 Forsaken Gate | Inspect langsung menyebut storage timur; pencarian hanya mengikuti instruksi. Key wajib didahului inspect gate. Skeleton sudah menjaga koridor, hall dan storage. | Lock berlogo split-ring; inscription menyebut keeper menyimpan twin dengan supplies. Penanda di sambungan storage dan dekat key serta catatan inventory menghubungkan fungsi ruang dengan lokasi key. Urutan gate→key→gate tetap; pemula belajar mencocokkan tanda. Tidak ada collectible baru wajib. |
| 2 Drowned Halls | Journal mencetak `II, I, III`; fungsi levers abstrak. Salah input reset tetapi tidak menjelaskan sebab. Tiga Crawler menjaga koridor/basin/approach. | I=Drain, II=Inlet, III=Hoist; pressure warning: basin tidak bisa dikosongkan selama inlet mengisi, hoist tidak aman saat basin penuh. Inlaid conduits menghubungkan controls dengan gate. Echo menjelaskan pengalaman keeper, bukan angka jawaban. Deduksi tetap II→I→III. Salah input melepaskan seluruh safety latch, progress0, tanpa damage/item loss. |
| 3 Forgotten Archive | `ClueFor` pada setiap fragment mencetak seluruh `SequenceText`; discovery order dan susunan pedestal kebetulan sama dengan solusi. | Tiga kesaksian terpisah: barrier sebelum record; record di antara barrier/watch; watch setelah record. Journal menjadi tempat perbandingan kronologi. Index/archivist note menjelaskan discovery order bukan chronology. Shield→Eye→Flame tetap; tiga fragment lokal tetap mandatory seperti sebelumnya. |
| 4 Broken Sanctum | Tidak ada puzzle; statues/arena memberi sedikit konteks peran penjaga. | **Reading opsional singkat** sebelum arena: emblem yang mewakili dunia yang dilindungi oath adalah Shield, bukan Eye(record) atau Flame(watch). Role key lokal dan inscription dapat dibaca ulang. Jawaban benar menyalakan inlaid relief dan menjelaskan oath; tidak membuka gate baru atau memberi EXP/item. Checkpoint/boss/Guardian unchanged. |
| 5 Heart of the Hollow | Dua final choices sudah deliberate, tetapi tidak ada deduksi tambahan. | **Reading opsional restoration**, bukan pengulangan chronology Archive: watch harus aktif sebelum barrier, names hanya dapat direkam setelah terlindungi. Deduksi Flame→Shield→Eye. Role key tersedia lokal tanpa memories lama; success menyalakan inscription dan menerangkan mekanisme. Kedua ending tetap terbuka, solved bukan syarat boss atau ending. |

## Kesulitan, fairness dan feedback

Tangga yang ditargetkan: cocokkan tanda → dua constraint mekanik → gabungkan tiga kesaksian → interpretasi makna oath singkat → transfer simbol ke hubungan sebab-akibat baru. Stage4 sengaja menjadi jeda observasi sebelum boss, bukan klaim setiap stage pasti lebih sulit. Tingkat tantangan subjektif memerlukan retest manusia.

- Tidak mencetak daftar solusi di player-facing clue/journal. Nama simbol/fungsi tetap jelas; tidak bergantung warna saja.
- Stage2/3: setelah dua wrong attempts, **inspect** diagram/index menawarkan contextual hint. Hint tidak otomatis menampilkan jawaban saat salah; bukan biaya resource. Counter failures dan partial progress dipertahankan pada checkpoint death, reset pada Restart Stage.
- Stage4/5: wrong selection reset seluruh reading, tidak melukai/mengurangi item; dua kegagalan membuka hint saat inscription diinspect. Solved/partial reading lokal bertahan respawn, hilang pada restart/scene reload; tidak disimpan dalam StageTravel.
- Environmental clues memakai `StageClue : StageInteractable`, nearest/range/LOS existing dan `IStageStatus.Notify`. Dapat diinspect berkali-kali; text bertahan20s. Feedback panel diperbesar76px untuk clue lebih panjang; layout tetap perlu acceptance manual.
- Memory journal existing menyimpan clue Stage2 dan tiga fragmen Stage3. Tidak membuat journal/progression framework baru.
- Optional readings memakai `SealInterpretation` khusus dua kasus authored; bukan generalized puzzle engine. Subscribe `OnRestarting`, tanpa perubahan gate/boss/ending conditions/reward ledger.

## Audit combat dan enemy

- Player damage sinkron pada awal aksi valid: overlap sphere, vertical tolerance, forward arc, obstacle raycast dan dedup Health; bukan damage sepanjang semua frame recovery. Attack/wide/Counter timing/balance dipertahankan.
- Enemy/boss mengunci arah saat windup; IncomingHit token dikonsumsi sekali; LOS mencegah damage melalui solid environment. Crawler memakai NavMesh raycast saat lunge; projectile mempunyai collision/owner cleanup.
- Dodge memakai CharacterController.Move, clamp step ke sisa durasi, iframe terpisah; tidak teleport menembus collider.
- Wisp/Pulse/Judgment unparryable; boss memakai warna cue dan teks `DODGE! UNPARRYABLE`, windup/phase transition feedback existing. Keterbacaan cue tetap harus diuji visual.
- **Temuan AI nyata:** lost target sebelumnya `Stop(); SetIdle()` di lokasi pengejaran, tidak kembali ke guard post. Perbaikan minimal memakai flag return dalam Idle, MoveTo spawn melalui NavMesh, bisa reacquire target, tanpa heal/reward reset/teleport atau state machine baru. ResetEnemy/death lifecycle existing dipertahankan.
- Tidak ada patrol existing yang aman untuk sekadar diaktifkan. Tidak menambah patrol framework. Populasi masih3 Skeleton +3 Crawler +3 Wisp dan2 boss. Menambah populasi akan mengubah EXP, spacing serta difficulty; rekomendasi encounter berikutnya perlu retest terpisah, bukan diam-diam menambah musuh pada audit consistency.

## Environment dan migrasi aman

`PuzzlePolishSetup.Run` adalah migration additive eksplisit untuk lima scene. Generator lama tetap preserve existing scenes; jangan force-regenerate. Root `Phase12PuzzleClues` menjadi marker idempotent; rerun tidak menulis ulang scene yang sudah memiliki root, kecuali migrasi posisi note v1 yang diketahui. Mengganti lore DrownedBells hanya bila masih cocok teks lama yang diketahui; customized lore tidak dioverwrite. Setelah sengaja membuat scene baru lewat generator lama, jalankan migration ini lagi untuk memasang clue; tidak ada auto-migration saat runtime.

Penanda/conduit berupa inlay tipis di lantai, tanpa collider; bukan dinding/dekorasi solid yang bisa ditembus. Tidak menambah lampu, collider penghalang, NavMesh bake, enemy keluarga baru atau asset pack dari screenshot. Scripture/role labels mendukung fungsi ruang; kualitas visual bukan dinilai dari batch nographics. Scene/prefab/meta GUID dipertahankan. Semua evidence disimpan; cleanup tetap Phase13.

## Validasi otomatis aktual

`PuzzlePolishChecks.Run` menjalankan migrasi dan byte-preservation rerun, kemudian CoreAcceptanceChecks (Stage01–05/RPG/Memory + dua campaign), kemudian wrong attempts/hints/partial state/death/restart/local optional readings/no-old-memory/input/visual solved. Existing campaigns menguji skip optional reading sampai kedua ending. `EnemyParryChecks` diperluas untuk guard kembali tanpa healing setelah kehilangan target.

Run pertama: `hollow-phase12-puzzle-first.log`, exit1 sesudah migrasi tersimpan: batch Editor memulai tanpa loaded active scene sehingga RestoreSceneManagerSetup(empty) tidak valid. Fix menjaga restore hanya jika setup loaded+active, jika tidak membuat empty scene. Tidak ada gameplay suite yang dinyatakan lulus pada run ini.

Run kedua `hollow-phase12-puzzle-second.log`: migration rerun byte preservation lulus, exit1 pada assertion lama yang mengharuskan journal mencetak solusi ketika sequence diubah. Test disesuaikan dengan requirement baru: konfigurasi yang bertentangan dengan chronology authored ditolak oleh Validate; canonical sequence tetap.

Run ketiga `hollow-phase12-puzzle-third.log`: exit1 pada directional key regression west. Catatan storage di(24,42) bersaing sebagai nearest interactable ketika pemain mendekati key dari barat. Catatan dipindahkan ke(24,36), termasuk label/inlay, lewat known-v1 migration yang hanya menyentuh posisi lama yang cocok. Radius key dan tes16-arah/input tidak dilonggarkan. Run keempat dan seluruh regresi berurutan **lulus**.

Actual Unity batchmode evidence di `C:\Users\acer\AppData\Local\Temp\opencode\`. Unity6000.6.4f1, `-batchmode -nographics -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.<Method> -logFile <path>`, tanpa `-quit` karena checker keluar sendiri.

| Method | Log | Exit | Marker |
| --- | --- | ---: | --- |
| PuzzlePolishChecks.Run | hollow-phase12-puzzle-fourth.log | 0 | HOLLOW_PUZZLE_POLISH_SETUP_OK, HOLLOW_PUZZLE_POLISH_CHECKS_OK, HOLLOW_STAGE01_CHECKS_OK–HOLLOW_STAGE05_CHECKS_OK, HOLLOW_RPG_CHECKS_OK, HOLLOW_MEMORY_CHECKS_OK, HOLLOW_CORE_ACCEPTANCE_CHECKS_OK |
| SetupPlayModeCheck.Run | hollow-phase12-world-phase01.log | 0 | HOLLOW_VALIDATION_OK, HOLLOW_PLAYMODE_OK |
| PlayerMovementChecks.Run | hollow-phase12-world-phase02.log | 0 | HOLLOW_VALIDATION_OK, HOLLOW_PHASE2_CHECKS_OK |
| DungeonPrototypeChecks.Run | hollow-phase12-world-phase03.log | 0 | HOLLOW_DUNGEON_CHECKS_OK |
| CombatChecks.Run | hollow-phase12-world-phase04.log | 0 | HOLLOW_COMBAT_CHECKS_OK |
| EnemyParryChecks.Run | hollow-phase12-world-phase05.log | 0 | HOLLOW_ENEMY_PARRY_CHECKS_OK |

Final integrated log memuat dua CORE_CAMPAIGN_PASS: keyboard→Seal dan virtual DS4→Release,275 EXP, empat handoff exact. Metode campaign tetap reposition/damage fixtures, bukan full human combat playthrough. Existing suites juga menguji physical virtual-stick traversal, boss retry/parry/dodge/Counter, collision/LOS, no-memory endings, restart rollback/no farming. Puzzle checks memastikan wrong attempt reset, hint setelah dua kegagalan, input same-frame dedup, paused/dead rejection, optional readings tanpa old memory, solved visual, respawn retention dan restart clear. Existing campaign melewati readings optional dan tetap mencapai ending.

Enam log akhir dipindai sampai shutdown: tidak ditemukan exception atau error/warning C#; startup licensing validation/access-token messages tetap ada tetapi entitlement berhasil. **Curl error42 Callback aborted** tercatat saat teardown integrated/combat/enemy runs sesudah markers, exit tetap0. Tidak mengklaim log bebas seluruh pesan error. Semua tiga failed runs dan final evidence dipertahankan, tidak cleanup.

### Manifest perubahan
- Runtime: `StageClue.cs`, `SealInterpretation.cs`, `SealReadingInteractable.cs` baru; Stage01/02/03Progress, Stage02Lever, ArchiveReconstructionDefinition, Stage01HUD dan EnemyBrain diperbarui.
- Editor: PuzzlePolishSetup/PuzzlePolishChecks baru; hook Stage01Checks, assertions Stage02/03Checks dan EnemyParryChecks, Stage02Generator lore default.
- Saved content: lima scene existing mendapat root clue additive; DrownedBells.asset lore diperbarui; `.meta` baru untuk scripts, GUID scene/prefab existing dipertahankan. Tidak ada NavMesh re-bake/package/balance/controls perubahan.
- Docs: laporan ini, progress/state, README, development dan Expo roadmap.

## Manual Play Mode acceptance (belum dilakukan oleh agent)

Gunakan pemain baru dan pemain yang pernah mencoba versi lama; jangan membocorkan solusi. Catat waktu, jumlah salah, clue yang dibaca, alasan keputusan, penggunaan hint, dan apakah tester harus memberi bantuan.

1. Stage1: pemain menemukan storage lewat motif/fungsi ruang; apakah arah/label mudah terlihat, dan aturan inspect gate dahulu masuk akal?
2. Stage2: minta pemain menjelaskan mengapa inlet harus ditutup sebelum drain dan hoist. Pastikan plate/conduit terbaca, reset semua handles terlihat, dan echo masih berguna dibanding trial6 permutasi.
3. Stage3: kumpulkan fragment dalam urutan berbeda; pemain menggabungkan sebelum/sesudah melalui journal. Apakah title `First Seal` terlalu membocorkan? Catat sebelum mengubah nama canon. Layout pedestal masih memberi clue spasial; nilai apakah perlu shuffle pada iterasi berikutnya.
4. Stage4: apakah jawabannya berasal dari teks oath/relief (bukan asumsi arah hadap model), apakah jelas opsional, apakah pemain teralihkan ketika ingin retry boss? Jangan paksakan durasi puzzle panjang di sini.
5. Stage5: tanpa old optional memories, pahami role key dan restoration order baru; salah tidak dianggap memilih ending. Selesaikan reading lalu coba Seal/Release pada run berbeda; coba juga melewatinya.
6. Uji prompt/label/panel di960×600,1280×720,1366×768,1920×1080; kamera, LOS, keterbacaan teks di atas geometry, keyboard dan DS4 fisik.
7. Tarik musuh dari post, putus LOS, amati jalur pulang dan reacquisition; HP tidak terisi, tidak melalui wall, tidak menghalangi spawn/checkpoint. Nilai sparse encounters terpisah dari AI coherence.
8. Review ruang kosong/landmark/torch/rubble dan boss arena sambil berjalan, bukan screenshot saja. Combat fairness, density, rasa dunia hidup dan performance belum terverifikasi oleh automated tests.

## Rekomendasi berikutnya

Important: retest reasoning/hints/readability; density encounter berbasis peran guard dan jarak aman checkpoint dengan audit ulang EXP; visual role icon/panel yang lebih menyatu dengan environment setelah feedback. Optional: dekorasi room-purpose yang collision-safe dan occlusion-tested. Animasi/cinematic/audio/save dan fase berikutnya tetap menunggu otorisasi.

### Kontrak sebab → aturan → feedback → konsekuensi

- Inspect lock → keeper menyimpan key yang cocok dengan supplies → split-ring inscription/penanda → pencarian area storage, lalu key membuka gate existing.
- Pull lever → tekanan air mengharuskan inlet/drain/hoist pada urutan aman → handle aktif, teks inlet/drain; salah me-reset semua → gate naik setelah tiga latch valid.
- Restore symbol → kejadian sejarah harus konsisten → halo dan progress; kontradiksi memadamkan semua halo → archive seal terbuka, fragment tetap di journal.
- Interpret oath/restoration → setiap simbol memiliki peran lokal yang tertulis → mark bertahan atau reset; solved relief menyala → pemahaman cerita, tanpa hadiah/farming atau gate baru.
- Enemy loses target → guard tidak terus mengetahui posisi player tanpa LOS → berhenti mengejar lalu menempuh NavMesh ke spawn → kembali menjaga post dengan HP tersisa, dapat mendeteksi player lagi.
- Boss defeated → kemenangan lokal dipertahankan saat respawn, sementara Restart mengulang arrival attempt → gate/reward/ending feedback existing → no ghost attack/no duplicate reward melalui suite existing.
