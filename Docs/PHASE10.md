# Phase 10 — The Broken Sanctum / The Last Warden

**Status: implementation-complete; Stage04Checks final dan seluruh regresi Phase1–5 lulus actual Unity batchmode. Manual acceptance pending. STOP sebelum Phase11.**

## Inspeksi awal

Source, scene Stage1–3, Build Settings, input, generator/checkers dan dokumen Phase5/7/8/9/Memory/Expo diperiksa. Phase9 selesai otomatis, manual acceptance pending. StageTravel sudah membawa snapshot RPG/memory/currentHP sekali pakai; HUD menggunakan IStageStatus. GuardianBlade existing memiliki ID `weapon.guardian-blade`, +4 ATK. Iron +2/Rusty +0 dan seluruh combat formula dipertahankan. Tidak ada dependency baru.

## Stage dan arsitektur

Scene `Assets/_Project/Scenes/Stage04_BrokenSanctum.unity`, menu **Tools > The Hollow Below > Generate Stage 4**.

Empat area, 47 sel grid4: Sanctum Entrance z0–8, Guardian Approach z12–20, arena 20×20 z24–40, Sealed Passage z44–56. Entry checkpoint (0,0), approach checkpoint (0,20), Warden (0,34), gate (0,42), reward (0,46), exit (0,54). Boundary rune menandai arena; jalur tengah pendek dan terbuka. Statues/armor dibuat dari primitive low-poly, reuse floor/wall/arch/rubble/torch dan material existing; dua material tambahan gold/telegraph. Tidak ada hazard/summon/puzzle tambahan.

`LastWarden` adalah komponen encounter khusus memakai pola FSM/NavMesh EnemyBrain, enum EnemyState, Health, StaggerSystem dan IncomingHitResolver existing. Tidak dipasang bersamaan dengan EnemyBrain agar tidak ada dua AI pengendali agent. Strike data serialized hanya untuk tiga pola Warden. PlayerCombat/ParrySystem/EchoEnergy dan rumus damage tidak diubah.

HUD boss menjadi bagian Stage01HUD existing: nama, angka HP, bar, fase dan cue tindakan di kanan atas; panel player di kiri. Telegraph berupa outline sektor di lantai dan pose pedang sederhana, cyan parryable/oranye unparryable; teks menjelaskan respons agar tidak bergantung warna saja. Visual acceptance tetap perlu playtest.

## Balance awal dan pola

Warden **HP240/DEF2/speed2.4**, EXP25 melalui EnemyExperienceReward existing. Threshold fase2 **<=50%**, configurable. Nilai adalah baseline awal, bukan klaim fight duration/fairness final.

| Attack | ATK → damage DEF5 | Range / total arc | Windup | Recovery fase1 / fase2 | Respons |
| --- | --- | --- | --- | --- | --- |
| Guardian Slash | 16 → 11 | 2.4 / 90° | 0.8s | 1.2 / 1.0s | Parry atau dodge |
| Sweeping Strike | 19 → 14 | 2.8 / 160° | 1.05s | 1.5 / 1.25s | Parryable explicit; dodge dapat digunakan |
| Heavy Judgment | 25 → 20 | 3.0 / 65° | 1.25s | 1.8 / 1.8s | Unparryable, cue DODGE! UNPARRYABLE |

Fase1 Slash→Sweep→Judgment. Fase2 Slash→Sweep→Slash→Judgment, tanpa menghapus windup/recovery setiap strike. Arah terkunci saat windup; boss tidak mengejar arah dodge selama hit. Active window0.12s dengan satu IncomingHit consumed token sehingga collider tambahan tidak menggandakan damage. LOS solid-wall diperiksa pada kontak, termasuk dinding yang baru menghalangi setelah telegraph. Parry memakai window0.2s existing dan stagger1s, lalu recovery0.6s. Basic/Wide/Counter tidak menambah stagger baru.

Transition sekali per attempt: cancel token/path, reset stagger, pause1.5s, rune dada dan HUD THE LAST STAND; setelah itu recovery0.5s. Tidak ada damage/cinematic/summon gratis; boss tetap dapat menerima damage selama pause. Mati membatalkan token, menonaktifkan agent/collider; corpse tetap satu instance untuk lifecycle/restart.

Rasional: jika kesembilan musuh Stage1–3 dikalahkan, total225 EXP mencapai level4/0 EXP, HP115, ATK13 Rusty atau15 Iron. Boss DEF2 menghasilkan basic11/13; direct launch level1 Rusty basic8. Wide/Counter memakai multiplier1.8/2 existing. Potion tersisa bergantung perjalanan; tidak diberi potion/energy gratis. Counter opsional, membutuhkan guardian unlock dan dua parry untuk50 energy; boss menyediakan sumber parryable. Fairness untuk novice, low HP arrival, nol potion, Rusty dan keyboard/controller memerlukan playtest.

## Reward dan completion

Guardian Blade menggunakan **asset existing +4**, tidak auto-equip; bonus2 lebih tinggi dari Iron tanpa moveset baru. Hanya tersedia setelah boss mati, pickup E/Square melalui StageInteraction (360°, radius2.5, LOS/action/pause/death guards). Full inventory menolak tanpa mengonsumsi eligibility. Reward sekali per run. Exit memerlukan boss defeated, gate benar-benar terbuka **dan reward telah diambil**, sehingga pemain tidak melewatkan reward tanpa sengaja. Objective mengarahkan claim blade dahulu. Snapshot RPG existing membawa slot/weapon menuju Stage5 nanti.

Reveal: “The Warden was not guarding the dungeon from you. He was guarding the world from what lies below. The final seal still holds.” Tidak mengungkap/menambahkan ending. Completion tidak memberi reward/EXP tambahan, hanya freeze/panel existing. Stage5 belum tersedia; completion hanya Restart.

## Travel dan retry

| Kejadian | Kebijakan |
| --- | --- |
| Stage3 completion E/Square | Async Single Stage4; satu scene-owned Ethan; level/EXP/slots/potions/equipped/currentHP/memories/unlocks/flags dibawa; energy0 |
| Arrival | Entry snapshot, checkpoint entrance, boss fase1 HP penuh/inaktif; invulnerability Ethan2s |
| Masuk arena | Target berada x[-9,9], z[23,42] dan LOS; alert1s lalu chase/strike |
| Keluar arena atau Ethan mati sebelum menang | Boss reset HP penuh/fase1/pattern/transition/stagger/token/spawn. Inaktif invulnerable agar tidak bisa dicicil dari luar arena |
| Respawn gagal | Checkpoint terakhir, HP penuh existing, energy0; boss full retry. Potion terpakai tetap terpakai, RPG/journal retained |
| Respawn setelah menang | Boss tetap mati, gate/reward/EXP retained; tidak dapat farming ulang |
| Restart Stage4 | Reset boss/gate/reward/checkpoint, restore exact arrival HP/potions/RPG/memories; hasil lokal dibatalkan bersama ledger |
| Direct launch/reload | Level1 Rusty/3 potion/journal kosong; tidak ada stale handoff atau disk save |

Retreat reset disengaja untuk retry sederhana dan menghindari boss meninggalkan arena. Batasnya diberi rune dan pesan entry; readability batas saat dodge perlu manual acceptance. Tidak ada arena-lock manager baru.

## Generator aman

Generator menyalin Ethan/kamera dari Stage1 ke scene baru tanpa menyimpan source. Scene target existing hanya dibaca, tidak ditimpa; semua manual modifications/GUID dipertahankan. Rerun diuji byte-preservation seluruh Assets/_Project dan Build Settings. NavMesh built-in radius0.5/height1.8/climb0.15/voxel0.05, gate excluded lalu carving. Perubahan layout manual perlu rebake disengaja. Build Settings menambahkan Stage4, Stage1 tetap pertama.

## Validasi otomatis

Stage04Checks menambahkan coroutine pada harness Stage01, memanggil seluruh Stage03→Stage02→Memory→RPG→Stage01 checks sebelum assertions Stage4. Marker `HOLLOW_STAGE04_CHECKS_OK` hanya keluar setelah seluruh assertions dan logged-error gate lulus. Pemeriksaan seluruh log setelah proses keluar juga wajib untuk menangkap error teardown setelah marker.

Generator aktual selesai **exit0**, marker `HOLLOW_STAGE04_GENERATED`, log `hollow-phase10-generate.log`. Scene tersimpan dengan GUID `de87db6d35348c7488aa2d6102a5de3d`; NavMesh `f82d5f313a0ff154a84b1875d9a1c670`. Build Settings mengaktifkan Stage1–4.

Run pertama `hollow-phase10-first.log` selesai exit0 dan mencetak Stage01/02/03/04/RPG/Memory OK, **tetapi tidak diterima sebagai final clean pass**: setelah marker, shutdown menimbulkan MissingReferenceException pada Stage04Progress.OnDisable karena boss lebih dahulu dihancurkan. Perbaikan: cache Health boss saat Awake dan guard unsubscribe referensi yang sudah dihancurkan. Checker ditambah boss-first destruction dan scene unload selagi log harness masih aktif. **Run final `hollow-phase10-final.log` selesai exit0**, seluruh marker Stage01/02/03/04/RPG/Memory sukses; tidak ditemukan exception atau warning/error C# hingga shutdown. Log first tetap disimpan sebagai riwayat diagnosis.

Coverage final: safe generator byte-preservation; actual Stage3→4 via keyboard E, RPG/equipment/HP/potion/EXP/memories/flags/unlock/nonzero-energy reset; satu player/boss/HUD, connected NavMesh/physical approach/checkpoint/gate; timing/pause/Slash damage/dedup, Sweep dan Slash parry L1/F dengan stagger/energy, R Counter, Judgment non-parryable, dodge, wall block dua arah, basic/Wide actual formula dan collider dedup, threshold transition sekali, death during windup/full retry, basic-only damage driver, defeat/cleanup/gate/reveal, full inventory retry/Square reward/equip/bonus/snapshot, death-after-win, completion/Cross restart/entry rollback dan direct reload. Pemeriksaan tambahan boss-first destruction/unload juga lulus sebelum marker final.

Log startup tetap memuat licensing access-token unavailable/failed validation; Unity berhasil memproses scene dan menjalankan suite. Pesan startup ini bukan assertion gameplay. Seluruh regresi terpisah selesai exit0; tidak ada warning/error C# atau exception pada hasil pencarian log final/regresi. Tidak ada klaim visual/DS4 fisik/performa/build.

| Suite aktual | Exit | Marker |
| --- | --- | --- |
| Stage04Generator.Generate | 0 | `HOLLOW_STAGE04_GENERATED` |
| Stage04Checks.Run (termasuk Stage1–3/RPG/Memory) | 0 | `HOLLOW_STAGE04_CHECKS_OK`, `HOLLOW_STAGE03_CHECKS_OK`, `HOLLOW_STAGE02_CHECKS_OK`, `HOLLOW_STAGE01_CHECKS_OK`, `HOLLOW_RPG_CHECKS_OK`, `HOLLOW_MEMORY_CHECKS_OK` |
| SetupPlayModeCheck.Run | 0 | `HOLLOW_VALIDATION_OK`, `HOLLOW_PLAYMODE_OK` |
| PlayerMovementChecks.Run | 0 | `HOLLOW_PHASE2_CHECKS_OK` |
| DungeonPrototypeChecks.Run | 0 | `HOLLOW_DUNGEON_CHECKS_OK` |
| CombatChecks.Run | 0 | `HOLLOW_COMBAT_CHECKS_OK` |
| EnemyParryChecks.Run | 0 | `HOLLOW_ENEMY_PARRY_CHECKS_OK` |

Semua evidence disimpan di `C:\Users\acer\AppData\Local\Temp\opencode\`. Tidak ada cleanup/deletion; log first/final/generator/regresi dipertahankan sesuai PROJECT_CLEANUP_POLICY.md.

Perintah generator:
```powershell
$p = Start-Process -FilePath 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -ArgumentList '-batchmode -nographics -quit -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.Stage04Generator.Generate -logFile "C:\Users\acer\AppData\Local\Temp\opencode\hollow-phase10-generate.log"' -PassThru -Wait
$p.ExitCode
```

Checker memakai flags sama **tanpa `-quit`**, method `TheHollowBelow.Editor.Stage04Checks.Run`, log `hollow-phase10-final.log`. Regresi terpisah: SetupPlayModeCheck.Run, PlayerMovementChecks.Run, DungeonPrototypeChecks.Run, CombatChecks.Run, EnemyParryChecks.Run; log `hollow-phase10-phase01.log`–`phase05.log`.

Command checker final yang dijalankan:
```powershell
$p = Start-Process -FilePath 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -ArgumentList '-batchmode -nographics -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.Stage04Checks.Run -logFile "C:\Users\acer\AppData\Local\Temp\opencode\hollow-phase10-final.log"' -PassThru -Wait
$p.ExitCode
```
Lima regresi memakai executable/flags sama dengan method dan log di atas, berjalan berurutan setelah proses sebelumnya selesai; tidak ada Unity Editor proyek paralel.

Driver basic-only memakai actual cooldown/damage/AI, tetapi memposisikan player dalam punish range secara programatis; ini bukti integrasi damage tanpa Counter, **bukan** bukti novice dapat menang atau durasi encounter. Traversal fisik diuji terpisah melalui virtual stick. Semua DS4 otomatis adalah virtual, bukan perangkat fisik.

## Checklist manual (belum dilakukan)

1. Selesaikan Archive, E/Square Continue; cocokkan HP, level/EXP, potion, Iron/Rusty, semua memories/flags. Satu Ethan, energy0, safe entrance.
2. Periksa empat area, patung/ruins/rune, floor/collision dan arah tujuan. Approach checkpoint harus aktif sebelum arena.
3. Masuk arena; amati siluet Warden, sektor telegraph, HUD tidak overlap pada resolusi laptop; periksa kamera dari semua sisi.
4. Phase1: pelajari Slash/Sweep/Judgment; pastikan windup dan recovery terbaca. Uji dodge lateral, menjauh dan di dekat batas arena.
5. F/L1 pada Slash/Sweep memberi stagger/25 energy; Judgment tetap damage jika mencoba parry, tetapi dodge tepat dapat menghindari.
6. Dengan guardian memory, dua parry lalu R/L2 Counter; cooldown4s/cost50. Bandingkan run tanpa Counter dengan Rusty dan Iron, nol potion dan level yang berbeda.
7. HP50% memicu satu pause/rune/message; phase2 tetap memiliki windup dan recovery; tidak ada chain mendadak.
8. Mati saat windup, active hit, stagger, transition: Cross/Enter respawn di checkpoint, boss full HP/fase1/inaktif; ulang beberapa kali. Retreat juga reset encounter.
9. Kalahkan boss; lihat reveal lengkap, corpse non-attacking, gate membuka. Ulangi interact/attack untuk memeriksa dedup reward.
10. Ambil Guardian Blade E/Square, inventory equip +4; Iron/Rusty tetap ada. Full inventory retry bila memakai setup test; tidak auto-equip.
11. Lewati passage, completion sekali; belum ada travel Stage5. Enter/Cross restart mengembalikan arrival snapshot dan menghapus hasil lokal.
12. Mati setelah menang sebelum exit: boss tetap dead, sword/EXP retained. Restart dari pause sebelum/selama/setelah fight: boss dan gate valid, satu player/boss/HUD.
13. Keyboard dan DS4 fisik USB/Bluetooth: stick/facing, R2/R1/Cross/L1/L2/Square/Triangle/touchpad/Options, reconnect dan transisi UI tanpa input bocor.
14. Profiling laptop: frame time saat fight/telegraph/phase transition, alloc/memory setelah retry berulang, readability/material/shadows. Windows executable adalah Phase13.

## File dan persiapan Phase11

Baru: `Scripts/Enemies/LastWarden.cs`, `Scripts/Stage/Stage04Progress.cs`, `Stage04Sword.cs`, `Stage04Zone.cs`, `Editor/Stage04Generator.cs`, `Stage04Checks.cs`, scene/NavMesh/material generated dan meta.

Diubah: StageTravel (Stage3→4), Stage01HUD (boss panel/wrapped feedback), Stage01Checks (optional Stage4 harness), Stage03Checks (completion sekarang memiliki tujuan Stage4), Build Settings dan dokumen continuity. Scene Stage1–3, input, weapon definitions dan enemy/player combat baseline dipertahankan.

Phase11 nanti memakai IStageStatus/PlayerStageSnapshot dan menambahkan tujuan Stage4→5 setelah otorisasi. Tidak ada route palsu atau scene Stage5 sekarang. Dua ending tetap core Phase11, cinematic polish Phase12.

Rekomendasi: **Critical**—tidak ada blocker diketahui dari Stage04Checks final dan seluruh regresi; temuan manual crash/progression/data-loss harus diselesaikan sebelum lanjut. **Important**—manual fairness/readability/DS4; benchmark laptop pada tahap profiling. **Optional**—animasi/audio/cinematic/VFX lanjut tetap Phase12, ekspansi di backlog. Fondasi teknis Phase11 tersedia melalui IStageStatus/PlayerStageSnapshot, tetapi bukan otorisasi implementasi. **STOP sebelum Phase11.**
