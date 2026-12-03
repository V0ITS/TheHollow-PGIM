# Phase 11 — The Heart of the Hollow

**Status: implementation-complete; Stage05Checks final dan seluruh regresi Phase1–5 lulus actual Unity batchmode, masing-masing exit0. Manual acceptance pending. STOP sebelum Phase12.**

## Inspeksi dan scope

Baseline Phase10 sudah lulus otomatis; manual acceptance masih pending. Source stage, snapshot, boss, HUD, RPG, Memory, input, generator/checker dan dokumen canon/Expo diperiksa. Tidak ada Editor proyek aktif saat melanjutkan. Reuse `LastWarden` sebagai FSM encounter tiga strike dengan nama boss/fase configurable; scene Warden, combat formula, player/senjata/enemy balance tetap. Tidak ada dependency/persistence manager baru.

## Desain dan balance awal

Stage5: empat area grid4, The Descent z0–8, Forgotten Path z12–20, Hollow Core z24–40, Final Choice z44–56. Checkpoint z0/z20; boss z34; gate penuh lebar jalur z42; pilihan x±3/z50; struktur segel z55. Reuse modular stone/arch/rubble/torch dan material cyan/gold; violet sederhana, silhouette pecahan tanpa armor Warden. Tidak ada environmental hazard/puzzle baru.

| Attack | Power | Radius | Arc | Windup | Recovery fase1/2 | Parry |
| --- | ---: | ---: | ---: | ---: | ---: | --- |
| Memory Strike | 18 | 2,4 | 90° | 0,85s | 1,3/1,1s | Ya |
| Hollow Sweep | 21 | 3 | 190° | 1,15s | 1,6/1,35s | Ya |
| Forgotten Pulse | 25 | 3,6 | 360° | 1,5s | 1,9/1,7s | Tidak |

HP280/DEF2; threshold configurable50%, transisi1,5s. Fase1: Strike→Sweep→Pulse; fase2: Strike→Sweep→Strike→Pulse. Telegraph arah dikunci; Pulse radial menggunakan resolver LOS/token existing. Dodge i-frame atau keluar radius merupakan respons Pulse. Intensitas fase2 ditandai rune oranye, nama fase, dan recovery lebih pendek; windup tetap.

Rasional: baseline ATK10; Guardian+4 tersedia Stage4 tetapi tidak wajib di-equip. Level4 Guardian ATK17 memberi basic15, Wide29, Counter32 pada DEF2 (mengikuti pembulatan formula aktual); 19 basic untuk HP280. Level1 Rusty memberi basic8, 35 hit. Player DEF5 menerima13/16/20. HP280 sekitar17% di atas Warden240; damage bertambah terbatas dan Pulse tidak melebihi Judgment25. Tidak mengasumsikan level/equipment pada runtime, tidak ada modifikasi statistik existing. **Fairness dan durasi belum divalidasi manual.**

## Narasi, ending, lifecycle

Opsional Memory Echo `Names Beneath the Stone` memakai journal/flag existing; bukan syarat ending. Revelation wajib pada defeat dan konfirmasi menghubungkan seal, Warden, entity penghapus identitas, Ethan sebagai outsider. Memories terdahulu menambah konteks bila terbawa.

E/Square inspect salah satu pilihan, dunia pause; Submit harus dilepas sebelum Enter/Cross mengonfirmasi. Escape/Circle membatalkan; tombol GUI tersedia. The Seal memulihkan containment, Ethan tinggal menjaga segel. The Release membuka jalan keluar untuk Ethan tetapi melepaskan entity ke dunia. Enum lokal membuat `ending.the-seal`/`ending.the-release` saling eksklusif, completion sekali per run. Struktur segel utuh vs pecah menunjukkan hasil sederhana. Bukan cinematic/disk save.

Stage4→5 memakai snapshot sekali pakai RPG/inventory/equipment/HP/memory; energy0, checkpoint entry dan boss baru. Gagal/retreat reset boss penuh/fase1/token/stagger/spawn; victory tetap setelah respawn. Restart Stage5 rollback snapshot kedatangan termasuk EXP dan memories lokal agar tidak menumpuk reward. Completion pause combat dan menyediakan Restart Stage5; tidak ada main menu existing/NG+.

Final boss memakai reward EXP existing25 sekali per Health; tidak ada weapon/drop baru. Respawn biasa mempertahankan reward, potion yang telah dipakai dan memory lokal; Restart mengembalikan seluruh snapshot kedatangan, sehingga mengalahkan ulang boss tidak mengakumulasi25 EXP setiap restart. Membuka scene langsung memakai loadout default; ini tidak memuat progres disk. Generator safe rerun mempertahankan scene/aset existing persis, bukan migration yang menimpa manual edit.

## Evidence validasi

Generator aktual exit0, `HOLLOW_STAGE05_GENERATED`. Run pertama dan final Stage05Checks exit0, marker Stage01/02/03/04/05/RPG/Memory sukses. Coverage tambahan final: Sweep damage16 sekali, recovery ketiga strike fase2 sesuai konfigurasi, retreat fase2 full reset, Escape cancel. Semua regresi terpisah Phase1–5 selesai exit0. Tidak ditemukan exception atau warning/error C# pada pencarian seluruh log termasuk shutdown. Startup licensing access-token unavailable/failed validation tetap tercatat; generator juga mencatat `Curl error 42: Callback aborted` setelah marker. Pesan tersebut tidak menggagalkan proses/assertion; tidak dinyatakan seluruh log bebas pesan error.

| Proses aktual | Exit | Marker |
| --- | ---: | --- |
| Stage05Generator.Generate | 0 | `HOLLOW_STAGE05_GENERATED` |
| Stage05Checks.Run — first dan final | 0 | `HOLLOW_STAGE05_CHECKS_OK`, `HOLLOW_STAGE04_CHECKS_OK`, `HOLLOW_STAGE03_CHECKS_OK`, `HOLLOW_STAGE02_CHECKS_OK`, `HOLLOW_STAGE01_CHECKS_OK`, `HOLLOW_RPG_CHECKS_OK`, `HOLLOW_MEMORY_CHECKS_OK` |
| SetupPlayModeCheck.Run | 0 | `HOLLOW_VALIDATION_OK`, `HOLLOW_PLAYMODE_OK` |
| PlayerMovementChecks.Run | 0 | `HOLLOW_PHASE2_CHECKS_OK` |
| DungeonPrototypeChecks.Run | 0 | `HOLLOW_DUNGEON_CHECKS_OK` |
| CombatChecks.Run | 0 | `HOLLOW_COMBAT_CHECKS_OK` |
| EnemyParryChecks.Run | 0 | `HOLLOW_ENEMY_PARRY_CHECKS_OK` |

Log disimpan di `C:\Users\acer\AppData\Local\Temp\opencode\`; tidak ada cleanup: `hollow-phase11-generate.log`, `hollow-phase11-first.log`, `hollow-phase11-final.log`, `hollow-phase11-phase01.log`–`phase05.log`.

Command aktual (generator memakai tambahan `-quit`; checker keluar sendiri):
```powershell
$p = Start-Process -FilePath 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -ArgumentList '-batchmode -nographics -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.Stage05Checks.Run -logFile "C:\Users\acer\AppData\Local\Temp\opencode\hollow-phase11-final.log"' -PassThru -Wait
$p.ExitCode
```
Generator method: `TheHollowBelow.Editor.Stage05Generator.Generate`, log generate. Regresi memakai flags sama tanpa `-quit`, method `SetupPlayModeCheck.Run`, `PlayerMovementChecks.Run`, `DungeonPrototypeChecks.Run`, `CombatChecks.Run`, `EnemyParryChecks.Run` dalam namespace `TheHollowBelow.Editor`, log phase01–phase05 berurutan. Tidak menjalankan Editor proyek paralel.

Coverage aktual run pertama: byte preservation seluruh Assets/_Project + Build Settings pada rerun, scene load/single actors/references/materials/area/connected NavMesh/physical virtual-stick route/checkpoint/gate; actual Stage4→5 Square travel dan snapshot HP/RPG/Guardian/potion/journal/flags/nonzero energy reset; optional echo pickup; Strike timing/pause/damage dedup; Sweep/Strike timed virtual L1/F parry; R Counter formula; Pulse radial belakang/unparryable/dodge/outside radius; LOS tembok dua arah; basic/Wide formula dan collider dedup; threshold/transisi/death windup/full retry; basic-only driver; victory/EXP dedup/respawn persistence; E/Square preview, held Cross guard, Circle cancel, Enter/Cross confirm/held no restart, kedua ending/flags/mutual exclusion/core visuals; kedua ending tanpa memory; repeated restart snapshot rollback; direct reload dan boss-first teardown/unload. Stage1–4 actual travel diuji per suite; ini bukan satu human full-run uninterrupted.

Keyboard dan DS4 adalah **device virtual InputSystem**, bukan DS4 fisik. Driver basic-only memakai combat/dodge aktual tetapi diposisikan otomatis ke punish range; bukan bukti fairness, durasi, atau kemenangan manusia. Tombol OnGUI tersedia melalui source, tetapi **klik mouse pada panel, layout/overlap visual dan readability belum diuji secara interaktif**; `-nographics` tidak merupakan visual acceptance.

Scene GUID `9cb884f5085951f48aa2db0593d3be08`; NavMesh GUID `4f58642914ab78e4787fac5603966dd0`. Build Settings Stage1–5 enabled, scene GUID Stage1–4 tetap.

## File implementasi

Baru: `Scripts/Stage/Stage05Progress.cs`, `Stage05Choice.cs`; `Editor/Stage05Generator.cs`, `Stage05Checks.cs`; `Scenes/Stage05_HeartOfTheHollow.unity`; `Navigation/Stage05NavMesh.asset`; `ScriptableObjects/Memories/HeartWitness.asset`; `Materials/Dungeon/HeartViolet.mat` (seluruhnya di `Assets/_Project`, dengan .meta Unity).

Dimodifikasi: `LastWarden.cs` (presentation strings configurable), `StageTravel.cs` (destination Stage5), `Stage01HUD.cs` (generic boss/ending modal), `Stage01Checks.cs` (integrasi coroutine/marker), `Stage04Checks.cs` (destination expectation dan helper reuse), `ProjectSettings/EditorBuildSettings.asset`; dokumen progress/state/README/development/Expo/narrative. Tidak ada Git repo/commit.

## Manual acceptance — belum dilakukan

- [ ] Stage4→5: E/Square, HP/level/EXP/potion/inventory/Guardian equip/journal/flags; satu Ethan.
- [ ] Navigasi empat area, checkpoint aman, kamera/batas arena/gate/pilihan terbaca.
- [ ] Silhouette final boss berbeda Warden; warna/ground telegraph terlihat di laptop.
- [ ] Memory Strike, Sweep, Pulse: windup, jangkauan, recovery, tidak unavoidable.
- [ ] Threshold50%, jeda fase, intensitas dan pressure fase2.
- [ ] Dodge, parry, Counter; victory tanpa Counter pada equipment/level realistis.
- [ ] Death/retry/retreat, respawn setelah victory, tidak ada ghost attack.
- [ ] The Seal: inspect/cancel/confirm; consequence dan visual akhir jelas.
- [ ] The Release: inspect/cancel/confirm; consequence berbeda, tidak berubah sesudah selesai.
- [ ] Held input/mouse/UI, restart rollback, full Stage1→5 human playthrough.
- [ ] Keyboard/mouse dan DS4 fisik USB/Bluetooth/reconnect.
- [ ] Laptop performance; Windows executable tetap Phase13.

## Prioritas

- **Critical:** tidak ada blocker diketahui dari validasi otomatis final. Temuan manual crash/progression/data-loss wajib diperbaiki sebelum penerimaan rilis.
- **Important:** manual fairness, readability, dua ending, full playthrough dan DS4 fisik.
- **Optional:** Phase12 terpisah—The Awakening, advanced animations, boss intro, ending animation, audio/VFX, permanent save/load, Expo Demo Mode. Memerlukan persetujuan baru.

Kandidat cleanup Phase13: log diagnosis/rerun lama hanya setelah diperiksa obsolete, tidak aktif ditulis, memiliki ringkasan dan evidence terbaru retained. Tidak ada aset/.meta/scripts/scenes/settings/test infrastructure dihapus.

Fondasi core Stage1–5 dan dua ending siap menjadi baseline Phase12 secara teknis; manual acceptance tetap terbuka. Phase12 belum dimulai dan memerlukan persetujuan eksplisit baru.
