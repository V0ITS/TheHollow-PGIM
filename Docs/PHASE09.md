# Phase 9 — The Forgotten Archive

> Pembaruan Phase10: master prompt baru mengotorisasi Broken Sanctum. Stage3 completion kini menawarkan Continue E/Square ke Stage4; Enter/Cross tetap Restart. Batas no-Stage4/STOP-before-Phase10 di bawah adalah catatan historis. Lihat [PHASE10.md](PHASE10.md) untuk status implementasi dan validasi terbaru.

**Status: implementation-complete; final automated Unity validation lulus. Manual acceptance pending. STOP sebelum Phase10.**

## Kondisi awal dan keputusan

Inspeksi nyata menemukan Stage1–2, RPG, memory/journal, Counter dan snapshot StageTravel sudah terpasang. Build Settings mengaktifkan Stage1 dan Stage2; belum ada Stage3. ArcaneWisp prefab memakai EnemyBrain, HP25/DEF0/ATK8, windup0.9, WispProjectile existing. Tidak ada perubahan balance, binding, package atau sistem combat.

Dokumen lama Phase7.5 menyebut transfer belum tersedia; implementasi Phase8 sudah menggantikannya dengan snapshot Stage1→2. Phase8 menyebut completion Stage2 berhenti tanpa Continue; Phase9 memperluasnya menjadi Stage2→3. Roadmap lama mencantumkan Skeleton di Archive; prompt Phase9 terbaru memilih tiga Wisp saja.

## Mainkan dan layout

Scene: `Assets/_Project/Scenes/Stage03_ForgottenArchive.unity`.

- Completion Stage2 **E/Square** melanjutkan; **Enter/Cross** tetap Restart Stage2.
- Play Stage3 langsung memakai level1/Rusty/3 potion/journal kosong.
- Menu **Tools > The Hollow Below > Generate Stage 3** membuat scene hanya bila belum ada. Bila sudah ada, isi serialized dibaca untuk inspeksi dan seluruh file dipertahankan.

Lima area connected, grid4 unit, 92 sel lantai. Koordinat berikut X/Z:

| Area | Isi |
| --- | --- |
| Archive Entrance, z0–8 | Ethan/checkpoint (0,0), rak, rune cyan, entry aman |
| Hall of Records, z12–28 | Wisp (4,20), Shield fragment (-4,26), rak sebagai cover |
| Shattered Reading Room, z32–48 | Wisp (-4,39), Eye fragment (8,46), pilar/desks/rubble dengan jalur tengah terbuka |
| Chamber of Forgotten Names, z52–68 | Wisp (4,60), Flame fragment (-4,66), checkpoint (0,70) di peralihan ke seal |
| Sealed Archive, z72–96 | Shield/Eye/Flame pedestals x-4/0/4,z76; gate (0,82), exit (0,94) |

Existing floor/wall/low-wall/archway/pillar/gate/rubble/torch digunakan. Satu prefab baru `Prefabs/Dungeon/ArchiveBookshelf.prefab` memakai cube low-poly dan satu collider; dua material baru ArchiveViolet/ArchiveCyan tanpa mengubah material shared lama. Glyph shield, eye, flame dibuat dari bentuk sederhana dengan label kata sehingga warna bukan satu-satunya penanda. Lima point light tanpa shadow dan directional fill; tanpa volumetric/shader/package baru. Fairness, readability, camera occlusion, dan performa masih memerlukan playtest/profiling.

NavMesh built-in mengikuti konfigurasi existing: radius0.5, height1.8, climb0.15, voxel0.05. Collider gate dikecualikan bake, carving obstacle memblokir selama tertutup/animasi. Layout manual membutuhkan rebake secara disengaja, bukan rerun generator yang menimpa scene.

## Fragment dan reconstruction

| Judul | Stable ID | Simbol / isi |
| --- | --- | --- |
| The First Seal | `echo.archive.first-seal` | Shield; guardians membangun dungeon untuk containment |
| The Forgotten Names | `echo.archive.forgotten-names` | Eye; The Unremembered menghapus identitas |
| The Last Guardian | `echo.archive.last-guardian` | Flame; The Last Warden menjaga final seal; Ethan tetap outsider |

Category Story, flag `memory.archive.<suffix>`, tanpa ability baru. Pickup memakai MemoryEchoPickup/PlayerMemory/StageInteraction existing: radius2.5 configurable, 360°, nearest eligible target, solid-wall LOS, pause/death/action guards, stable-ID dedup dan journal yang sama.

`ArchiveReconstructionDefinition` menghubungkan tiga fragment ke enum Shield/Eye/Flame dan satu sequence configurable. Default **Shield → Eye → Flame**. Validasi meminta tiga stable ID berbeda dan permutation ketiga simbol. `MemoryEchoDefinition.Lore` menambahkan clue dari konfigurasi ini, sehingga journal dan puzzle memakai sumber urutan yang sama. Lore naratif tidak menyebut indeks urutan yang hardcoded. Ubah sequence pada `ScriptableObjects/Memories/ArchiveReconstruction.asset`, bukan teks lore.

Tiga pedestal memakai StageInteractable, E/Square, radius2.5, 360°, LOS. Semua fragment wajib sebelum langkah pertama. Benar menyalakan halo; salah mereset progress dan semua halo; dapat langsung mencoba lagi. Solved membuka gate existing dan menolak aktivasi berulang. Tidak ada item/EXP reward tambahan dari puzzle atau completion.

Reveal HUD selama20 detik setelah solve, ditampilkan kembali saat completion:

> This dungeon contains The Unremembered; it was built to prevent its escape.
> The Last Warden remains to protect the final seal.

Objective dan counter menampilkan exploration → recover fragments → journal sequence → restore seal → exit → Broken Sanctum. Stage3 completion berhenti di panel; tidak memuat Stage4. Canon Ethan outsider, The Seal dan The Release tetap.

## Combat dan RPG

Tiga prefab ArcaneWisp tidak diubah: HP25, DEF0, ATK8, windup0.9. Projectile damage ke DEF5 adalah3; non-parryable, LOS/swept wall collision, dodge i-frame, lifetime dan owner cleanup memakai kode existing. EXP memakai EnemyExperienceReward default25 per Wisp dan ledger RPG existing. Entry berada jauh di luar detection radius. Encounter terpisah sekitar20 unit; menarik beberapa musuh sekaligus tetap mungkin.

Basic/Wide/Dodge/Parry/Counter/inventory/potion/equip memakai sistem existing. IronSword +2 terbawa dari Stage2; tidak ada weapon baru. Karena projectile Wisp tidak dapat diparry dan energy reset saat masuk, encounter Archive tidak menyediakan sumber energy parry; Counter tetap unlocked bila guardian memory terbawa, tetapi biasanya tidak dapat dipakai di stage ini. Tidak menambahkan energy gratis atau mengubah parryability untuk mengatasinya.

## Travel, checkpoint, death, restart

`StageTravel.TryContinue(IStageStatus)` memilih tujuan Stage1→2 atau Stage2→3. Snapshot one-shot dikonsumsi hanya di scene tujuan, lalu dibersihkan. Satu scene-owned Ethan; tidak ada persistent player/save manager/disk save. IStageStatus dan shared Stage01HUD tetap digunakan. HUD menampilkan Continue sesuai tujuan, tanpa tombol Stage4.

| Peristiwa | Kebijakan |
| --- | --- |
| Stage2→3 | Level/EXP, semua slot/quantity/equipment, currentHP, memory/unlock/narrative flags dibawa; energy0 |
| Arrival | Checkpoint entrance, fragment/puzzle lokal baru, dua detik invulnerability |
| Death | Respawn full maxHP di checkpoint terakhir; energy0; fragment/journal/flags, puzzle parsial atau solved, RPG dan defeated enemies dipertahankan; living enemies reset home |
| Restart Stage3 | Snapshot arrival dipulihkan termasuk exact HP dan potion; fragment/puzzle/gate/checkpoint/enemy/EXP ledger lokal direset; legitimate hasil Stage1/2 tetap |
| Direct load/reload | Default player tanpa handoff; bukan disk Continue |

Restart membatalkan EXP lokal sebelum memulihkan enemy sehingga reward tidak dapat ditumpuk. Fragment collected state berada pada player, bukan asset. Reveal-derived state adalah PuzzleSolved lokal; collection flags adalah tiga narrativeFlag existing, bukan persistence manager baru.

## File utama

Baru: `Scripts/Memory/ArchiveReconstructionDefinition.cs`, `Scripts/Stage/Stage03Progress.cs`, `Stage03Symbol.cs`, `Stage03Zone.cs`, `Editor/Stage03Generator.cs`, `Stage03Checks.cs`, sceneStage3/NavMesh, tiga fragment assets/konfigurasi, ArchiveBookshelf dan dua material beserta `.meta`.

Diubah: StageTravel, Stage01HUD (routing Continue), MemoryEchoDefinition (optional configuration-derived lore), Stage01Checks (optional Stage3 coroutine), EditorBuildSettings, dokumen progress/state/roadmap/desain/README. Scene/prefab Stage1/2 dan combat/enemy stats tetap sumber existing.

## Automated validation

`Stage03Checks.Run` memeriksa byte-preserving generator rerun termasuk Build Settings, configuration-derived clue memakai detached copies, kemudian menjalankan Stage02Checks → MemoryChecks → RpgChecks → Stage01Checks harness. Setelah Stage1/key/RPG/memory/Stage2 selesai, coroutine Stage3 menjalankan actual Stage2→3 loading dan assertions Stage3. Marker `HOLLOW_STAGE03_CHECKS_OK` hanya dicetak pada final success tanpa logged error.

Coverage: five-area NavMesh dan physical virtual-stick traversal, actual Wisp AI projectile damage, wall LOS/projectile, non-parryable/dedup/dodge/owner cleanup; tiga unique fragments, delapan arah prompt/range/LOS/pause/death/E/Square/dedup/journal; fragments-required/wrong reset/correct sequence/halo/gate/narrative/completion; exact transfer HP/EXP/level/Iron/potions/flags/unlock/nonzero-energy reset; checkpoint/death/puzzle persistence/restart rollback/no farming/direct reload. Expanded checks juga menguji basic/Wide damage dengan Iron terbawa, Counter melalui shared pipeline memakai sumber parryable **khusus test**, configurable pickup range, actual collection dari tiga sisi berbeda dan rejection saat baru satu/dua fragment. Regresi Phase1–5 dijalankan terpisah dengan suite existing, termasuk Wisp reposition, projectile lifetime/high-speed wall sweep dan combat lebih luas.

Perintah generator (checker memakai command serupa tanpa `-quit`):

```powershell
$p = Start-Process -FilePath 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -ArgumentList '-batchmode -nographics -quit -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.Stage03Generator.Generate -logFile "C:\Users\acer\AppData\Local\Temp\opencode\hollow-phase09-generate.log"' -PassThru -Wait
$p.ExitCode
```

Generator selesai **exit0**, `HOLLOW_STAGE03_GENERATED`. First suite `hollow-phase09-first.log` dan expanded final suite `hollow-phase09-final.log` sama-sama selesai **exit0**. Semua regresi Phase1–5 selesai **exit0**. Tidak ada warning/error C# pada run final atau assertion/runtime exception. Log startup Unity memuat pesan licensing access-token unavailable, tetapi Editor berhasil menjalankan seluruh suite dan keluar normal; pesan ini bukan hasil assertion gameplay.

| Suite final | Exit code | Marker aktual |
| --- | --- | --- |
| Stage03Checks (termasuk Stage1/2/RPG/Memory) | 0 | `HOLLOW_STAGE03_CHECKS_OK`, `HOLLOW_STAGE02_CHECKS_OK`, `HOLLOW_STAGE01_CHECKS_OK`, `HOLLOW_RPG_CHECKS_OK`, `HOLLOW_MEMORY_CHECKS_OK` |
| SetupPlayModeCheck | 0 | `HOLLOW_VALIDATION_OK`, `HOLLOW_PLAYMODE_OK` |
| PlayerMovementChecks | 0 | `HOLLOW_PHASE2_CHECKS_OK` |
| DungeonPrototypeChecks | 0 | `HOLLOW_DUNGEON_CHECKS_OK` |
| CombatChecks | 0 | `HOLLOW_COMBAT_CHECKS_OK` |
| EnemyParryChecks | 0 | `HOLLOW_ENEMY_PARRY_CHECKS_OK` |

Tidak ada blocker kritis yang diketahui dari run otomatis. Hasil ini memverifikasi perilaku headless dan data HUD, bukan visual acceptance atau controller fisik.

Command checker final:

```powershell
$p = Start-Process -FilePath 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -ArgumentList '-batchmode -nographics -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.Stage03Checks.Run -logFile "C:\Users\acer\AppData\Local\Temp\opencode\hollow-phase09-final.log"' -PassThru -Wait
$p.ExitCode
```

Regresi memakai executable/flags yang sama, mengganti executeMethod dan log berikut (prefix method `TheHollowBelow.Editor.`):

| Method | Log |
| --- | --- |
| SetupPlayModeCheck.Run | hollow-phase09-phase01.log |
| PlayerMovementChecks.Run | hollow-phase09-phase02.log |
| DungeonPrototypeChecks.Run | hollow-phase09-phase03.log |
| CombatChecks.Run | hollow-phase09-phase04.log |
| EnemyParryChecks.Run | hollow-phase09-phase05.log |

Seluruh log di `C:\Users\acer\AppData\Local\Temp\opencode\`. Checker keluar sendiri, jangan menambahkan `-quit`.

## Manual checklist

1. Mainkan Stage2 sampai selesai dengan Iron equipped, potion terpakai, HP tidak penuh, memories Stage1/2. Tekan Square/E; cocokkan state dan satu Ethan di entrance; energy0.
2. Amati archive berbeda dari Drowned Halls: rak/buku, cold cyan/violet, rune, siluet Ethan/projectile, glyph dan label. Periksa material magenta, camera occlusion serta readability di beberapa resolusi.
3. Uji Wisp satu per area: windup terbaca, cover menghalangi projectile, dodge memberi jalan menghindar; parry tidak membatalkan projectile. Nilai fairness ketika sengaja menarik lebih dari satu Wisp.
4. Ambil ketiga fragment dari berbagai sisi memakai E/Square; prompt/feedback jelas dan hanya satu journal record per fragment. Coba dari balik prop solid dan saat inventory terbuka.
5. Buka Tab/touchpad → Memory Journal; baca tiga lore dan sequence pendek. Ethan tidak berubah menjadi guardian.
6. Sentuh simbol sebelum semua fragment: lihat petunjuk koleksi. Setelah lengkap, coba Eye dahulu, lalu Shield→Flame: keduanya reset. Ulangi Shield→Eye→Flame, lihat halo dan gate lift.
7. Baca reveal pendek, berjalan lewat gate sampai completion; hanya Restart tersedia, belum Stage4.
8. Mati sebelum/sesudah solve: checkpoint, fragment, puzzle dan musuh mati dipertahankan. Restart via pause/completion: arrival loadout kembali, semua hasil lokal Archive dibatalkan.
9. Uji basic/Wide, potion, equip Iron/Rusty, inventory/journal dan pause. Uji kontrol keyboard dan DS4 fisik USB/Bluetooth, reconnect, Square continue, Cross restart, touchpad, L1/L2.
10. Profiling laptop dan Windows executable build adalah verifikasi terpisah.

**Belum diverifikasi manual:** visual acceptance, physical DS4, encounter pacing, FPS/laptop profiling, Windows build. Headless tidak membuktikan hal-hal tersebut.

Keterbatasan konten: props/glyph low-poly sederhana dan UI IMGUI existing belum final polish; tidak ada audio baru atau mesh swapping Iron. Snapshot hanya in-memory dengan schema slot yang sama; tidak ada resume setelah aplikasi ditutup. Bila mengganti fragment references, pertahankan stable ID unik dan backlink `reconstruction` pada ketiga MemoryEchoDefinition agar clue memakai konfigurasi yang benar. Generator mempertahankan asset existing/customized, sehingga tidak memperbaiki konfigurasi manual yang invalid secara diam-diam. Automated tests menguji layout/sequence authored default; konfigurasi puzzle non-default diuji terpisah pada salinan data.

## Persiapan Phase10

Setelah persetujuan, gunakan entry snapshot Stage3 untuk Stage4; tambahkan routing dan tes actual travel. Last Warden perlu telegraph parryable/non-parryable jelas dan dapat dikalahkan tanpa Counter. Energy tidak otomatis tersedia dari Stage3. Rancang dua fase dan reward satu kali dengan lifecycle/ledger existing, lalu uji arrival/restart/defeat persistence. GuardianBlade asset sudah ada tetapi bukan reward Phase9. Tidak ada implementasi Stage4/boss dalam Phase9.

### Readiness setelah pedoman Core Game → Polish → Expansion

Inspeksi ulang mengonfirmasi scene/NavMesh/source/generator/checker Stage3, Build Settings Stage1–3 dan routing StageTravel yang sesuai. Marker pada log final/regresi existing cocok dengan tabel hasil di atas. Pembaruan strategi hanya mengubah dokumentasi; tidak ada run Unity baru. **Phase9 selesai secara implementasi/automated validation; fondasi teknis siap untuk Phase10 setelah persetujuan eksplisit, manual acceptance masih pending.**

- **Critical:** tidak ada blocker kritis yang diketahui dari hasil otomatis terakhir. Bila playtest menemukan progression rusak, crash atau kehilangan state, perbaiki sebelum lanjut.
- **Important:** playtest readability archive/glyph/projectile, fairness Wisp, camera occlusion, transfer dan restart; uji DS4 fisik. Pada Phase10 pertahankan boss fair tanpa Counter, karena energy masuk0 dan guardian unlock opsional. Permanent save/load dijadwalkan Phase12; profiling penuh dan Windows build Phase13.
- **Optional:** kemampuan memory tambahan, Shift/Sacrifice dan sistem ekspansi lain ditunda di [FUTURE_EXPANSION_BACKLOG.md](FUTURE_EXPANSION_BACKLOG.md). Tidak menjadi prasyarat Stage4 atau kedua ending.

Pedoman permanen dan roadmap Phase9–13: [DEVELOPMENT.md](DEVELOPMENT.md). **Tetap berhenti sebelum Phase10.**

### Suplemen identitas Expo dan cinematic

Inspeksi ulang source/checker, Build Settings dan status Phase9 tidak menemukan tugas implementasi Phase9 terbuka yang tercatat; manual acceptance tetap pending. Identitas **SIMPLE TO PLAY. MEMORABLE TO EXPERIENCE.** dan tiga signature existing dicatat di [EXPO_PRESENTATION_ROADMAP.md](EXPO_PRESENTATION_ROADMAP.md). The Awakening, polish animasi, intro boss/ending serta demo Expo masih rencana Phase12. Tidak ada perubahan source gameplay atau scene untuk suplemen ini.

Pengguna meminta run ulang Phase9 dan regresi: `Stage03Checks.Run` serta lima suite Phase1–5 dijalankan memakai command/flags di bagian automated validation, dengan nama log baru `hollow-phase09-expo-stage03.log` dan `hollow-phase09-expo-phase01.log`–`phase05.log`. **Seluruh enam proses selesai exit0.** Tidak ada warning/error C# atau exception pada hasil pencarian run ini. Log final sebelumnya dipertahankan.

| Run ulang suplemen Expo | Exit | Marker aktual |
| --- | --- | --- |
| Stage03Checks.Run | 0 | `HOLLOW_STAGE03_CHECKS_OK`, `HOLLOW_STAGE02_CHECKS_OK`, `HOLLOW_STAGE01_CHECKS_OK`, `HOLLOW_RPG_CHECKS_OK`, `HOLLOW_MEMORY_CHECKS_OK` |
| SetupPlayModeCheck.Run | 0 | `HOLLOW_VALIDATION_OK`, `HOLLOW_PLAYMODE_OK` |
| PlayerMovementChecks.Run | 0 | `HOLLOW_PHASE2_CHECKS_OK` |
| DungeonPrototypeChecks.Run | 0 | `HOLLOW_DUNGEON_CHECKS_OK` |
| CombatChecks.Run | 0 | `HOLLOW_COMBAT_CHECKS_OK` |
| EnemyParryChecks.Run | 0 | `HOLLOW_ENEMY_PARRY_CHECKS_OK` |

Hasil ini menegaskan ulang validasi Phase9 dan regresi existing, termasuk actual travel, RPG/memory, lifecycle, input virtual dan safe generator rerun. Belum ada visual acceptance, DS4 fisik, profiling laptop atau Windows build. Checklist manual di atas tetap berlaku. Tidak ada blocker Critical yang diketahui dari run ini; manual usability/encounter checks tetap Important. Cinematic/animasi/demo masih pekerjaan Phase12 yang direncanakan. **Phase10 belum dimulai; tunggu persetujuan.**
