# Phase 6 — Stage 1: The Forsaken Gate

## Status

**Pembaruan Phase 7:** pengguna mengotorisasi kelanjutan setelah hotfix. Hotfix gate dijalankan ulang sebelum coding Phase 7 dan lulus (`hollow-phase07-hotfix-gate.log`). Suite Stage 1/key 16 kombinasi juga lulus sesudah integrasi RPG bersama HOLLOW_RPG_CHECKS_OK. Lihat [PHASE07.md](PHASE07.md) untuk inventory/EXP/equipment serta kebijakan restart tambahan. Dua assertion HP respawn memakai Health.MaxHP karena level-up sekarang dapat meningkatkan maksimum HP; baseline awal 100 tetap diuji.

**Implementation-complete; automated Unity validation passed. Manual acceptance pending.** Berhenti sebelum Phase 7. Unity 6000.6.4f1, URP 17.6.0, Input System 1.20.0; tidak ada dependency/asset eksternal baru.

- Scene: **`Assets/_Project/Scenes/Stage01_ForsakenGate.unity`**.
- Menu: **Tools > The Hollow Below > Generate Stage 1**.
- Scene sudah tersimpan; buka langsung untuk bermain. Generator mempertahankan scene existing tanpa menulis ulang.

## Migrasi Phase 1 yang disetujui

Path Stage01 sebelumnya ditempati greybox Phase 1. Setelah persetujuan eksplisit pengguna dan Editor ditutup, `Stage01SceneMigration.Run` memindahkannya melalui AssetDatabase ke **`Assets/_Project/Scenes/Phase01_SetupDiagnostics.unity`**. Perbandingan byte sebelum/sesudah dan GUID diverifikasi. GUID lama tetap `e109e5425dca7464ca0be0461fbc7df1`.

ProjectSetup, path preservation checks Phase 2/3 dan dokumentasi diarahkan ke scene diagnostik tersebut. Validator setup dan smoke Play Mode Phase 1 lulus setelah migrasi, serta sekali lagi setelah Stage 1 selesai. Build Settings kini mengaktifkan Stage 1 baru pada urutan pertama; diagnostics tetap tercatat tetapi disabled. Pengaturan build bukan bukti Windows executable telah dibangun.

## Layout dan alur

```text
                 Sealed Passage → Exit (0,58)
                          |
                   Iron Gate (0,46)
                          |
              Forsaken Hall ── Forgotten Storage
              checkpoint        Skeleton → Key (28,42)
                          |
                   First Corridor
                     Skeleton
                          |
                Awakening Chamber
                   Ethan (0,0)
```

Koordinat adalah world X/Z. Grid modul 4 unit, 64 sel lantai: chamber 12×12, koridor pertama 8×16, hall 20×20, storage 16×16 dengan penghubung 8×4, passage akhir 4×16. Semua area tersambung secara fisik, tanpa room teleport.

Tiga Lost Skeleton memakai prefab/AI/stat Phase 5 tanpa rebalance:
- Intro `(2,20)`, jauh dari spawn dan cukup ruang menyerang/dodge.
- Hall `(-4,36)`, terpisah dari checkpoint `(4,28)`.
- Storage `(28,36)`, menjaga akses key `(28,42)`.

HP/ATK/DEF Skeleton 40/12/2; damage ke Ethan defense 5 = 7. Tidak perlu membunuh seluruh musuh untuk menyelesaikan stage: pertarungan atau melewati musuh sama-sama tidak merusak progression. Musuh bisa mengejar bila dipancing; fairness encounter gabungan masih perlu playtest.

Menggunakan StoneFloor, StoneWall/Low, Doorway, StoneArchway, IronGate, StonePillar, WallTorch, WoodenCrate, WoodenBarrel, StoneRubble, AncientRuins dan material dungeon existing. Dinding selatan/barat rendah secara visual namun collider tetap tinggi. Enam torch tanpa shadow dan satu directional fill. Kamera follow/angle Phase 2 tetap `(40,45,0)`. Rusty Sword adalah visual/identitas senjata awal, memakai blade existing ditambah grip/guard sederhana; tidak mengubah damage atau hit query.

## Arsitektur minimum

| Komponen | Fungsi |
| --- | --- |
| Stage01Progress | Enum objective, key/unlock flags, feedback, completion, restart, kebijakan respawn |
| StageInteraction | Membaca PlayerInputHandler existing; memilih target terdekat dalam radius masing-masing (key 2.5, gate/default 2.3), raycast LOS dan guard dead/pause/action |
| StageInteractable | Abstract contract minimal untuk prompt, availability, interaction |
| StageKey / StageGateInteraction | Pickup key dan inspect/unlock gate |
| StageGate | Lift visual 3.2 unit selama 1.5 s, collider dan NavMeshObstacle |
| StageZone | Trigger arrival hall atau completion exit |
| Stage01HUD | IMGUI HP/cooldown/objective/prompt/feedback/pause/respawn/completion |
| PlayerRespawn | Existing checkpoint teleport/reset; ditambah events sebelum/sesudah serta ResetToCheckpoint untuk restart |

Generator menyalin konfigurasi player/kamera dari EnemyCombatTest tanpa menyimpan perubahan pada sumber; Ethan dikaitkan kembali ke prefab original dengan scene overrides. Komponen combat, feedback dan parry existing digunakan. Tidak membawa CombatHUD/EnemyEncounterHUD diagnostik ke Stage 1. UI menggunakan IMGUI existing dan shortcut controller, bukan sistem navigasi menu final.

### Objective dan interaksi

1. **Explore the Dungeon** sejak spawn; narasi singkat sembilan detik, tidak mengunci kontrol.
2. **Find a Way Through the Gate** setelah trigger masuk hall.
3. **Locate the Gate Key** setelah inspect gate dengan E/Square.
4. **Unlock the Forsaken Gate** setelah mengambil key.
5. **Reach the Exit** setelah unlock.
6. Completion setelah gate selesai terbuka dan menyentuh exit.

Counter completed objectives diturunkan dari enum berurutan. Key yang ditemukan sebelum inspect gate memberi petunjuk untuk memeriksa gate terlebih dahulu; pickup belum diizinkan. Satu instance key dinonaktifkan setelah diambil. Tidak ada inventory atau quest framework.

Interaksi memakai Gameplay/Interact existing: E dan gamepad buttonWest/Square. Target harus aktif, tersedia, dalam range dan LOS. Collider solid memblokir LOS; interaksi tidak terjadi saat dead/paused atau combat action terkunci. Frame guard mencegah pemanggilan berulang dalam frame sama; WasPressedThisFrame mencegah hold-spam, flag progression menjaga pickup/unlock idempotent.

### Hotfix pickup key 360°

**Selesai; Stage 1 dan regresi Phase 1–5 lulus ulang.** Inspeksi source dan scene menemukan bahwa implementasi sebelumnya **tidak mempunyai pemeriksaan sudut/facing**. Batas aktual sebelumnya adalah radius bersama 2.3 unit, LOS, combat-state dan objective. Jadi tidak ada angle restriction yang dihapus; penyebab spesifik keluhan manual belum direproduksi sebagai masalah arah. Ketidaksesuaian yang terkonfirmasi adalah radius key belum 2.5 dan belum dapat diatur terpisah dari gate.

- `StageKey` kini memiliki field Inspector **Interaction Radius**, default **2.5 Unity units**. Jarak tetap dihitung secara 3D antara origin interaksi; arah hadap tidak dipakai.
- `StageInteractable.GetInteractionRadius` mengembalikan radius default untuk gate, override khusus key menggunakan radius key. Pemilihan target memilih yang terdekat di antara target yang lolos radius masing-masing dan LOS.
- Prompt key: **`[E] Pick Up Forsaken Gate Key  |  [Square]`**, ditampilkan oleh HUD existing melalui InputPrompt ketika target valid. Gate mempertahankan prompt dan radius 2.3 sebelumnya.
- Satu press E/Square mengambil key setelah gate diperiksa. Sebelum inspect, prompt tetap terlihat dalam range tetapi input memberi petunjuk inspect gate; key belum dikoleksi.
- Tidak ada komponen baru, perubahan scene/prefab, input binding, generator, damage, AI, gate atau aturan progression. Field baru memakai default 2.5 pada scene existing; tidak perlu regenerate scene.

**Actual Unity Play Mode headless:** Stage01Checks diperluas dengan 16 kombinasi (8 posisi kompas × keyboard E/DS4 Square virtual). Pada setiap posisi, prompt diperiksa dengan empat facing; pickup dilakukan saat Ethan membelakangi key. Setup posisi dilakukan langsung untuk mengisolasi arah, sementara suite Stage 1 existing tetap menjalankan rute berjalan dengan stick virtual.

Assertions per kombinasi: valid pada jarak horizontal 2.45, ditolak pada 2.55; radius diubah sementara ke 2.0 melalui SerializedObject lalu dikembalikan 2.5; dinding solid pada arah tersebut menyembunyikan prompt dan menolak input; pause/death menolak input; gate harus diperiksa melalui input; satu press mengubah objective menjadi UnlockGate; hold dan press ulang tidak menggandakan pickup; key tetap hilang/owned setelah respawn; restart memulihkan key/objective. Pemeriksaan gate di jarak 2.4 memastikan radius key tidak memperluas gate.

Hasil final: **HOLLOW_STAGE01_CHECKS_OK**, **HOLLOW_PLAYMODE_OK**, **HOLLOW_PHASE2_CHECKS_OK**, **HOLLOW_DUNGEON_CHECKS_OK**, **HOLLOW_COMBAT_CHECKS_OK**, **HOLLOW_ENEMY_PARRY_CHECKS_OK**; semua exit 0, tanpa warning/error C#. Suite Stage 1 juga tetap memverifikasi gate unlock/open, completion dan Cross Restart Stage.

Log hotfix di `C:\Users\acer\AppData\Local\Temp\opencode\`: `hollow-phase06-key-hotfix.log` (16 baris STAGE01_KEY_PASS), `hollow-key-hotfix-phase01.log` sampai `hollow-key-hotfix-phase05.log`.

File diubah: `Scripts/Stage/{StageInteractable,StageKey,StageInteraction}.cs`, `Scripts/UI/Stage01HUD.cs`, `Editor/Stage01Checks.cs`, dokumen ini, DEVELOPMENT_PROGRESS.md dan .planning/STATE.md. Rendering prompt belum dinilai visual; verifikasi headless menguji target dan string yang digunakan HUD. DS4 fisik, performa dan Windows build tetap pending. Phase 7 tidak dimulai.

### Gate dan navigation

Bake menggunakan built-in NavMeshBuilder, radius .5, height 1.8, climb .15, voxel .05. Data runtime dimuat oleh EncounterNavigation existing. Gate dinamis dikecualikan dari bake; collider statis gate selebar passage dan carving NavMeshObstacle menutup jalur saat terkunci. Visual IronGate diangkat, tanpa menghilangkan seluruh GameObject. Barrier tetap aktif sepanjang animasi, lalu collider/obstacle dinonaktifkan sehingga jalur tersedia. Perubahan carving diproses Unity pada update navigasi berikutnya.

### Death, respawn dan restart

- PlayerRespawn tetap menggerakkan instance Ethan yang sama ke checkpoint, reset Health/combat/parry/motion dan snap kamera.
- Stage subscriber **sebelum respawn** mereset Skeleton hidup ke spawn dan menghapus attack state; Skeleton mati tetap mati.
- **Sesudah respawn**: dua detik Health invulnerability dan suppress combat input pada frame tersebut. Perlindungan memakai scaled time dan berakhir normal.
- Key yang dikoleksi, gate unlock/open dan objective tetap tersimpan selama sesi/death. Gate yang sedang membuka melanjutkan animasinya.
- Completion membekukan gameplay lewat timeScale 0, menampilkan **THE FORSAKEN GATE CLEARED**, tanpa mencoba load Stage 2.
- **Restart Stage — Enter/Cross atau tombol GUI** mengembalikan checkpoint awal, key, gate, carving, objective, HP/combat, semua enemy termasuk yang mati, serta timeScale 1. Reset dilakukan in-place sehingga tidak bergantung pada scene Stage 2 atau build scene reload.
- Tidak ada penyimpanan disk; Stop/Play memulai sesi baru.

## Generator dan preservation

`Stage01Generator.Generate` langsung return jika scene output ada. Tidak regenerate Phase 3–5 atau overwrite prefab/material. Saat pembuatan pertama, nav asset baru menggunakan GenerateUniqueAssetPath jika path data sudah ditempati. Scene dan prefab/material existing dibandingkan byte pada rerun checks. Perubahan layout setelah generation perlu edit scene dan rebake yang disengaja; normal Generate tidak menghapus pekerjaan manual.

`Stage01SceneMigration.Run` adalah migrasi sekali yang sudah selesai dan menolak destination existing. `Stage01Generator.LinkGeneratedPlayerPrefab` adalah helper batch development untuk mengaitkan salinan awal player ke prefab; sudah dijalankan dan tidak dipanggil normal rerun. Pengguna tidak perlu menjalankan kedua helper tersebut.

## Hasil pengujian nyata

Semua run final **exit code 0**, tanpa error/warning C#. Pengujian gameplay adalah **actual Unity Play Mode headless dengan input sintetis**, bukan visual manual.

| Suite | Marker |
| --- | --- |
| Migration | HOLLOW_SCENE_MIGRATION_OK |
| Phase 1 setup | HOLLOW_VALIDATION_OK dan HOLLOW_PLAYMODE_OK |
| Stage 1 | HOLLOW_STAGE01_CHECKS_OK |
| Phase 2 | HOLLOW_PHASE2_CHECKS_OK |
| Phase 3 | HOLLOW_DUNGEON_CHECKS_OK |
| Phase 4 | HOLLOW_COMBAT_CHECKS_OK |
| Phase 5 | HOLLOW_ENEMY_PARRY_CHECKS_OK |

Stage01Checks memverifikasi:
- Lima area, satu Ethan, tiga Skeleton, RustySword, prefab link Ethan, no missing script, safe generator byte-preservation.
- Spawn aman, gate tertutup menahan CharacterController dan memutus complete NavMesh path ke passage.
- Key terhubung pada NavMesh. Actual NavMeshAgent bergerak mengitari pilar hall dengan capsule-collider clearance check.
- Skeleton authored intro mendeteksi/menyerang, hit 7, F parry menghasilkan stagger tanpa damage, basic memberi 8 dan dodge/recovery bekerja.
- Respawn dengan musuh hidup kembali idle/spawn, musuh mati tetap mati; HP aman, invulnerability berakhir, parry kembali tersedia.
- Ethan berjalan melalui chamber → corridor → hall/checkpoint → gate → storage → kembali menggunakan stick virtual; trigger checkpoint benar-benar tersentuh. Tes traversal dipisahkan dari combat dengan membersihkan musuh agar rute deterministik.
- Square inspect/unlock, E pickup; held key tidak menggandakan pickup; wall/pause/death menolak interaksi; key sebelum inspect dan early completion ditolak.
- Key, gate dan objective bertahan melewati death/respawn; gate animasi tidak langsung dianggap terbuka dan akhirnya memberi complete NavMesh path.
- Ethan melewati gate dan menyentuh exit; completion sekali, gameplay berhenti; Cross restart memulihkan semua state/enemy/checkpoint dan gate menutup NavMesh lagi.

Uji pilar awal gagal karena target sepenuhnya tertutup LOS sehingga AI tidak seharusnya mengejar. Harness diperjelas: AI detection/attack diuji pada intro; traversal pilar menggunakan NavMeshAgent langsung sementara brain disabled. Ini menguji gerak agent aktual dan collider, bukan mengklaim AI mendeteksi melalui pilar. Source gameplay AI tidak diubah.

Regresi Phase 2–5 tetap menjalankan assertion lama termasuk DS4 virtual, movement/camera, dungeon walk-through, damage/dodge/checkpoint, Skeleton/Crawler/Wisp, parry/projectile/cleanup. Phase 1 smoke test juga dijalankan setelah migrasi dan setelah implementasi.

Log di **`C:\Users\acer\AppData\Local\Temp\opencode\`**:
`hollow-phase06-migration.log`, `hollow-phase06-generate.log`, `hollow-phase06-prefab.log`, `hollow-phase06.log`, `hollow-phase06-setup.log`, `hollow-phase06-movement.log`, `hollow-phase06-dungeon.log`, `hollow-phase06-combat.log`, `hollow-phase06-enemy.log`.

Untuk rerun, tutup Editor proyek dahulu; checker keluar sendiri, jangan gunakan -quit:

```powershell
$process = Start-Process -FilePath 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -ArgumentList '-batchmode -nographics -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.Stage01Checks.Run -logFile "C:\Users\acer\AppData\Local\Temp\opencode\hollow-phase06.log"' -PassThru -Wait
$process.ExitCode
```

## Cara bermain dan manual acceptance

1. Buka **Stage01_ForsakenGate.unity**, Play, klik Game view. Pastikan HUD **THE FORSAKEN GATE**, HP 100 dan pedang terlihat. Ini stage baru, bukan DungeonPrototype/CombatTest.
2. WASD/left stick bergerak; right stick facing. Kamera-relative movement tetap sama. LMB/R2 basic, RMB/R1 Wide Slash, Space/Cross dodge, F/L1 parry.
3. Tinggalkan chamber menuju utara melalui corridor dan Skeleton pertama. Nilai ruang dodge, windup, warna parry, sword visibility dan keterbacaan health/objective.
4. Masuk hall; rune checkpoint di sisi kanan pintu masuk `(4,28)`. Dekati gate utara dan tekan E/Square sampai objective mencari key muncul.
5. Ambil cabang timur menuju storage. Hadapi Skeleton, dekati key biru di utara storage dan E/Square. Pastikan feedback, visual hilang dan objective berubah.
6. Kembali gate, E/Square; amati gerbang naik, tunggu selesai, lalu berjalan ke ujung passage. Pastikan panel completion tampil dan combat/movement berhenti.
7. Enter/Cross atau tombol Restart Stage: kembali chamber, key/gate/enemies/objective reset, kontrol tidak tersangkut.
8. Ulangi death sebelum/sesudah key/unlock. Enter/Cross respawn; key/gate/objective tetap, enemy hidup kembali spawn dan mati tetap mati. Periksa HP tidak langsung terkuras di checkpoint.
9. Escape/Options pause; Escape/Options/Circle resume. Coba E/Square saat pause, mati, bersembunyi di balik dinding atau menahan tombol. Pastikan tidak ada pickup ganda atau diagnostic damage/reset.
10. Nilai occlusion gate/arch/pilar, lighting, key marker, label objective dan narasi pada resolusi laptop. Periksa Console setelah Stop/Play beberapa kali.
11. DS4 fisik **USB dan Bluetooth** diuji terpisah: sticks/facing, E-equivalent Square, L1 parry, Options/Circle, Cross respawn/restart, reconnect/device switching.
12. Profiling laptop (FPS/frame time/batches) dan Windows build harus dilakukan terpisah; catat kondisi pengujian sebenarnya.

**Belum dilakukan:** interactive manual visual/gameplay acceptance, DS4 fisik, GPU/target-laptop profiling, Windows build. Headless tests tidak membuktikan kualitas visual, pacing atau performa. Tidak ada blocker kritis diketahui pada suite final.

## File manifest

- Baru `Scripts/Stage/`: Stage01Progress, StageGate, StageInteractable, StageKey, StageGateInteraction, StageInteraction, StageZone (`.cs`).
- Baru `Scripts/UI/Stage01HUD.cs`.
- Baru `Editor/Stage01SceneMigration.cs`, `Stage01Generator.cs`, `Stage01Checks.cs`.
- Baru scene Stage01_ForsakenGate, `Navigation/Stage01NavMesh.asset`, folder/meta terkait.
- Migrasi scene Phase 1 + meta ke Phase01_SetupDiagnostics (isi/GUID dipertahankan).
- Diubah PlayerRespawn.cs (additive hooks/reset API), ProjectSetup.cs dan path preservation checks PlayerMovementChecks/DungeonPrototypeChecks; EditorBuildSettings.
- Dokumentasi: PHASE06, DEVELOPMENT_PROGRESS, .planning/STATE, README, PHASE01 dan VERIFICATION.

## Rekomendasi teknis

1. Selesaikan playtest keyboard/DS4 dan keterbacaan key/gate/telegraph sebelum menambah encounter; tuning penempatan lebih murah daripada mengganti AI.
2. Pertahankan explicit session-state/reset policy untuk stage berikutnya; ekstraksi framework hanya saat kebutuhan Stage 2 nyata muncul.
3. Bila occlusion mengganggu, koreksi portal/pilar/cutaway lokal dahulu. Bila performa bermasalah, ukur renderer/draw call sebelum menggabungkan mesh atau menambah sistem fade.

Tidak ada Phase 7, Stage 2, inventory/equipment penuh, EXP/loot/boss atau disk saving. Tunggu persetujuan pengguna sebelum Phase 7.
