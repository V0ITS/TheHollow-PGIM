# Phase 8 — The Drowned Halls

> Pembaruan Phase9: Stage2 completion kini menyediakan E/Square Continue ke Forgotten Archive; Enter/Cross tetap Restart. Batas no-Stage3/STOP-before-Phase9 di bawah adalah catatan historis Phase8. Implementasi dan hasil terbaru: [PHASE09.md](PHASE09.md).

**Status: implementation-complete, final automated validation passed; manual acceptance pending. STOP sebelum Phase9.**

## Kondisi awal

Phase1–7.5 sudah memiliki source, scene dan aset nyata: Stage1 lengkap, key 360°/LOS, RPG delapan slot, EXP/equipment/potion, journal, parry energy dan Counter. Belum ada scene Stage2 atau scene-transition runtime. HUD/memory masih mereferensikan Stage01Progress langsung. IronSword asset sudah ada dengan bonus **+2 ATK**; MireCrawler prefab memakai EnemyBrain existing. Inspeksi dilakukan sebelum perubahan, tanpa dependency baru.

Prompt Phase8 terbaru menggantikan rencana lama Memory Shift: Stage2 memakai **satu Puzzle Echo clue**, bukan active Shift. Shift/Sacrifice tetap design-only. Canon lima stage, Ethan outsider, guardians dan The Unremembered dipertahankan.

## Mainkan

- Buka `Assets/_Project/Scenes/Stage01_ForsakenGate.unity`. Setelah completion pilih **Continue to Drowned Halls — E / Square** atau klik. **Enter/Cross tetap Restart Stage1**, mempertahankan fungsi sebelumnya.
- Atau buka `Assets/_Project/Scenes/Stage02_DrownedHalls.unity` langsung: mulai level1, Rusty Sword, tiga potion, journal kosong. Tidak ada transfer bila scene dibuka langsung.
- Menu **Tools > The Hollow Below > Generate Stage 2** mempertahankan scene existing tanpa overwrite.
- Stage2 completion berhenti di panel; tidak mencoba memuat Stage3. Enter/Cross merestart Stage2.

## Layout authored

Koordinat berikut X/Z, grid modul 4 unit, total **75 sel**. Semua area terhubung secara fisik.

```text
                       Drainage Passage → Exit (12,78)
                                   |
                           Drainage Gate (12,66)
                                   |
                 Three-Lever Chamber: I (8,60), II (12,60), III (16,60)
                 Echo (8,54)                Iron Sword (16,64)
                                   |
                      Reservoir Checkpoint (12,50)
                                   |
              Broken Reservoir: obstacles, dry navigation strip
              Crawler (-5,32)                 Crawler (14,43)
                                   |
                       Submerged Corridor: Crawler (2,20)
                                   |
                    Flooded Entrance / checkpoint (0,0)
```

Entrance 12×12, corridor 8×16, reservoir 28×24, chamber 12×16, drainage 4×16. Existing StoneFloor, StoneWall/Low, Doorway, StoneArchway, StonePillar, IronGate, rubble/crate/torch digunakan. Material URP ShallowWater berupa visual solid-color tipis tanpa collider; tidak ada swimming, buoyancy atau underwater gameplay. Strip lantai kering dan archway memberi orientasi. Label I/II/III serta perubahan sudut handle memberi feedback tuas.

Three Crawlers menggunakan prefab/stat existing **HP30/ATK9/DEF1**, speed3.8, windup0.5; damage normal ke DEF5 adalah4. Posisi reservoir terpisah untuk mengurangi aggro simultan. Tidak ada rebalance enemy. Fairness saat pemain sengaja menarik beberapa musuh tetap perlu playtest. Reward default **25 EXP per Crawler** melalui EnemyExperienceReward existing, sekali per instance/run.

NavMesh built-in: radius0.5, height1.8, climb0.15, voxel0.05. Gate dinamis dikecualikan dari bake, memakai collider dan carving obstacle sampai animasi selesai. Air/visual tuas tidak menjadi blocker. Perubahan layout manual perlu rebake disengaja; generator normal tidak meregenerasi scene existing.

## Puzzle dan reward

- `Stage02Progress.sequence` configurable, default **[2,1,3]**. Validasi konfigurasi mengharuskan permutation tiga ID 1/2/3.
- Lever menggunakan StageInteractable/StageInteraction, E/Square, radius default2.5 configurable, 360°, LOS, pause/dead/action guards. Interaction terdekat menang bila radius dua tuas overlap.
- Benar: tambah progress, handle miring, feedback. Salah: seluruh urutan/visual reset, feedback jelas, dapat dicoba lagi. Mengaktifkan ulang tuas yang bukan langkah berikutnya juga dianggap salah.
- Selesai: gate mulai lift, objective Enter the Drainage Passage; tidak memberi EXP tambahan atau reward berulang. Exit baru valid setelah gate benar-benar terbuka.
- Satu Puzzle Echo **The Drowned Bells**, ID `echo.drowned-bells`, source ancient sluice keeper, narrative flag `memory.drowned-bells`, tanpa ability unlock. Lore menjelaskan bell kedua → pertama → ketiga dan mencantumkan **II, I, III** secara eksplisit.
- Echo opsional: pemain boleh mencoba urutan tanpa mengambil clue. Tidak ada pengecekan memory untuk membuka gate.
- Iron Sword adalah pickup setelah puzzle berhasil. Asset existing `weapon.iron-sword`, **+2 ATK**, stack1; tidak auto-equip, Rusty tetap di inventory. Slot penuh menolak pickup tanpa mengonsumsi eligibility, sehingga dapat dicoba setelah ruang tersedia. Pickup sekali per run, dipertahankan pada death.
- Objective: Explore → Find a way through reservoir → Discover sequence → Activate levers → Enter Drainage Passage → Complete. Trigger area memajukan objective, bukan memaksa urutan pengambilan Echo.

## Arsitektur dan transfer sesi

- `IStageStatus`: kontrak kecil title/objective/feedback/restart/player. Stage01Progress dan Stage02Progress mengimplementasikannya. Stage01HUD digunakan di kedua scene, termasuk inventory/journal/potion/cooldown/energy/pause/respawn; tidak membuat HUD atau inventory kedua.
- Field serialized HUD/PlayerMemory/EchoEnergy tetap bernama `stage`, kini MonoBehaviour yang dibaca sebagai IStageStatus, sehingga referensi Stage1 existing tetap kompatibel. Stage01RpgSession tetap adapter Stage1.
- `PlayerRpg.CaptureSession/RestoreSession` menyalin isi/quantity setiap slot, equipped index, level dan residual EXP. Stats dihitung kembali dari baseline baru, bukan membawa total ATK lalu menambahkan bonus lagi. Restore reset ledger enemy lokal.
- `PlayerMemory.CaptureSession/RestoreSession` membawa definitions collected, membangun ulang dedup/unlocks/flags tanpa award baru atau feedback collection palsu.
- `PlayerStageSnapshot` menyatukan RPG, memory, HP. Snapshot hanya runtime, array detached; tidak ada JSON/disk save.
- `StageTravel` menerima continue hanya setelah Stage1 complete, mencegah duplicate request dan memuat scene Single secara async. Snapshot pending dikonsumsi satu kali oleh Stage02Progress.Start. Satu Ethan scene baru menggantikan Ethan lama; tidak ada DontDestroyOnLoad player.
- `Health.RestoreCurrentHP` adalah hydration sesi, clamp1..maxHP tanpa mensimulasikan damage/death. Combat/action/cooldown/energy direset saat arrival.

| Kejadian | Kebijakan |
| --- | --- |
| Stage1 → Stage2 | Level/EXP/slot/quantity/equipment/memory/unlock/flag/current HP dipertahankan; energy0; checkpoint entry; puzzle/reward lokal fresh |
| Arrival | Dua detik invulnerability; input frame disuppress; tidak memberi potion atau heal gratis |
| Death/respawn Stage2 | Full maxHP melalui respawn existing, energy0; RPG, potion tersisa, journal, puzzle parsial/solved, sword tetap; living enemies reset home, dead tetap dead |
| Restart Stage2 | Snapshot arrival dikembalikan: level/EXP/potions/equipment/HP/memory hasil Stage1 tetap; semua hasil lokal Stage2 dibatalkan; enemy/ledger/puzzle/gate/reward/checkpoint lokal reset |
| Restart Stage1 | Aturan existing: level1/Rusty/3 potions/empty memories/key reset |
| Direct launch/reload Stage2 | Tanpa pending snapshot: default starting player, journal kosong; bukan Continue save |
| Stop/Play | Snapshot static dibersihkan pada SubsystemRegistration; tidak ada persistence disk |

Restart Stage2 mengembalikan potion **dan** EXP/reward ke entry, sehingga bukan farming kumulatif. Melakukan scene reload manual berbeda dari tombol Restart Stage. Transfer hanya Stage1→Stage2 yang diimplementasikan, bukan generic campaign/save system. Build Settings menambahkan Stage2 enabled, Stage1 tetap pertama.

## Generator dan file

`Stage02Generator` membuka Stage1 sebagai sumber konfigurasi player/camera, menyalinnya ke scene baru, lalu menutup source tanpa menyimpan perubahan. SceneStage1, prefab dan item assets existing tidak diregenerasi. Asset clue/water dibuat hanya jika belum ada; navigation memakai unique output path. Setelah sceneStage2 ada, rerun return tanpa perubahan.

Baru:
- `Scripts/Stage/{IStageStatus,StageTravel,Stage02Progress,Stage02Lever,Stage02Sword,Stage02Zone}.cs`
- `Editor/{Stage02Generator,Stage02Checks}.cs`
- `Scenes/Stage02_DrownedHalls.unity`, `Navigation/Stage02NavMesh.asset`
- `ScriptableObjects/Memories/DrownedBells.asset`, `Materials/Dungeon/ShallowWater.mat`, meta terkait.

Diubah: Stage01Progress (interface), Stage01HUD (status/continue/restart), PlayerRpg (snapshot), Health (hydrate HP), PlayerMemory (snapshot/interface), EchoEnergy (interface), Stage01Checks (optional Stage2 coroutine/marker), EditorBuildSettings serta dokumen. Input asset, enemy classes/stats, attack hit detection dan weapon definitions tidak diubah Phase8.

## Automated validation

`Stage02Checks.Run` byte-compares semua file `Assets/_Project` pada safe generator rerun lalu menjalankan full MemoryChecks → RPG/Stage1/key → memory → actual scene travel dan Stage2. Marker `HOLLOW_STAGE02_CHECKS_OK` hanya terbit setelah seluruh assertion/coroutine selesai tanpa logged error.

Coverage Stage2:
- Actual async scene loading, satu Ethan, carried HP/potion/EXP/level/guardian memory. Non-default equipped Guardian Blade slot2 diinjeksikan **khusus test**, bukan loot Stage1, untuk membuktikan transfer equipment dan bonus tidak ganda.
- Five areas/no missing scripts, tiga Crawlers valid NavMesh/entry aman, complete route hingga chamber, gate NavMesh dan CharacterController blocked sebelum solve.
- Actual authored Crawler lunge damage, timed parry/stagger/energy; duplicate incoming token; Counter terhadap Crawler. Combat/parry/wall/dodge lebih luas juga diuji suite regresi existing.
- Physical route memakai virtual stick melewati corridor/reservoir/checkpoint/chamber dan drainage; physics floor/health assertions.
- Square clue collection dan journal Puzzle Echo/sequence text; duplicate rejected.
- Eight-direction Square lever interaction, wrong order resets, range/wall/pause/death restriction; II→I→III berhasil, gate animation dan NavMesh terbuka.
- Iron pickup E sekali, full-inventory retry, Rusty retained, equip repeated tidak stack, actual basic damage memakai modifier.
- Death checkpoint/puzzle/memory/EXP persistence, dead enemies tetap dead, energy0; completion sekali; Cross restart memulihkan exact entry snapshot.
- Direct Stage2 reload membuktikan pending transfer tidak bocor ke sesi baru.

Run awal menemukan satu assertion test salah: posisi 2.4 unit di kanan Lever I lebih dekat ke Lever II. Shared closest-target behavior benar; delapan arah dipindah ke radius1.4 untuk mengisolasi Lever I, range boundary diuji terpisah. Final expanded Stage02Checks **exit0**, marker **HOLLOW_STAGE02_CHECKS_OK**, **HOLLOW_STAGE01_CHECKS_OK**, **HOLLOW_RPG_CHECKS_OK**, **HOLLOW_MEMORY_CHECKS_OK**. Semua regresi Phase1–5 **exit0** dengan marker HOLLOW_PLAYMODE_OK / HOLLOW_PHASE2_CHECKS_OK / HOLLOW_DUNGEON_CHECKS_OK / HOLLOW_COMBAT_CHECKS_OK / HOLLOW_ENEMY_PARRY_CHECKS_OK. Tidak ditemukan warning/error C# dalam run final. Tidak ada blocker kritis otomatis yang diketahui.

Perintah final:

```powershell
$process = Start-Process -FilePath 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -ArgumentList '-batchmode -nographics -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.Stage02Checks.Run -logFile "C:\Users\acer\AppData\Local\Temp\opencode\hollow-phase08-final.log"' -PassThru -Wait
$process.ExitCode
```

Generator awal memakai flags yang sama dengan tambahan `-quit`, executeMethod `TheHollowBelow.Editor.Stage02Generator.Generate`, log `hollow-phase08-generate.log`, exit0. Checker exit sendiri, tanpa -quit.

Regresi menggunakan command sama, mengganti executeMethod (prefix TheHollowBelow.Editor.) dan log:

| Method | Log |
| --- | --- |
| SetupPlayModeCheck.Run | hollow-phase08-phase01.log |
| PlayerMovementChecks.Run | hollow-phase08-phase02.log |
| DungeonPrototypeChecks.Run | hollow-phase08-phase03.log |
| CombatChecks.Run | hollow-phase08-phase04.log |
| EnemyParryChecks.Run | hollow-phase08-phase05.log |

Semua log pada `C:\Users\acer\AppData\Local\Temp\opencode\`. Hasil headless tidak membuktikan visual/physical controller/performance/build.

## Manual checklist / risiko

1. Play Stage1, gunakan potion dan koleksi guardian; setelah exit tekan E/Square. Cocokkan HP, potion, level/EXP, equipped weapon dan journal; energy harus0.
2. Pastikan entrance aman, water/torch/labels tidak magenta atau menutup navigasi; jalan ke corridor dan amati windup/lunge Crawler. Uji parry, dodge dan Counter jika unlocked.
3. Jelajahi reservoir kedua sisi; periksa collision pilar, kamera/occlusion, fairness aggro dua Crawler. Aktifkan checkpoint dekat chamber.
4. Ambil Echo, baca clue di journal. Coba I dulu → reset; lalu II,I,III → gate terbuka. Uji E/Square dari berbagai arah dan perhatikan nama prompt agar memilih lever terdekat.
5. Ambil Iron Sword, equip melalui inventory, pastikan Rusty tetap ada. Full-slot case dapat diuji dengan Inspector/test harness; tidak ada loot/discard framework baru.
6. Mati sebelum/sesudah puzzle/reward; pastikan checkpoint dan persistence. Restart via pause GUI atau completion Cross: hasil lokal Stage2 hilang, entry Stage1 loadout kembali.
7. Lewati drainage sampai completion; tidak ada Stage3 loading. Periksa direct Stage2 Play dengan default loadout.
8. Physical DS4 USB/Bluetooth termasuk continue Square, touchpad/journal, L2, reconnect. Profiling laptop, readability berbagai resolusi, dan Windows build terpisah.

Belum diverifikasi: interactive visuals, physical DS4, FPS/profiling, Windows executable. Water sederhana opaque, bukan simulasi; Iron memakai visual weapon existing, belum mesh swapping. Puzzle sequence configurable tetapi authored clue harus diperbarui bila urutan diubah. Entry snapshot hanya kompatibel konfigurasi player/slot yang sama; migrasi schema dan save/load Phase12 belum ada. Return ke Stage1 dan Stage2→3 belum tersedia. **STOP sebelum Phase9.**
