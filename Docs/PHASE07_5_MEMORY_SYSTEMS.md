# Phase 7.5 — Memory Echo, Energy, Counter

## Kondisi awal dan gate

Inspeksi source, saved Stage01_ForsakenGate, item assets, input, generator, checker dan dokumentasi menunjukkan Phase 6 key hotfix serta Phase 7 sudah terpasang. Gate dijalankan ulang **sebelum coding**: `RpgChecks.Run`, exit 0, `HOLLOW_RPG_CHECKS_OK` + `HOLLOW_STAGE01_CHECKS_OK`, log `hollow-memory-phase07-gate.log`. Tidak ada missing Phase 7 work yang ditemukan. Hotfix key tetap radius 2.5, 360°, E/Square, solid-wall LOS dan inspect-first.

## Arsitektur / data flow

1. `MemoryEchoDefinition` mengikuti pola ScriptableObject `ItemDefinition`: stable ID, title, description, lore, source, enum Lore/Ability/Puzzle/Story, optional ability ID dan narrative flag. ItemDefinition existing khusus weapon/consumable sehingga tidak dipaksa menampung journal record. Tidak ada inventory atau database item kedua.
2. `PlayerMemory` menyimpan ordered collected definitions dan HashSet stable IDs/unlocks/flags **pada instance player**, bukan pada asset. `IsCollected(id)` adalah collected state. Duplicate definition instance dengan ID sama tetap ditolak. Gunakan ID unik lintas konten; konflik ID tidak menggabungkan unlock.
3. `MemoryEchoPickup : StageInteractable` menggunakan `StageInteraction` existing untuk range, target selection, wall LOS, E/Square, pause/death/action rejection. Radius default 2.5, tanpa facing. Bahkan panggilan langsung Interact memvalidasi Current target dahulu.
4. Collection → journal/unlock/flag → event OnChanged → visual collectible disembunyikan → feedback melalui `Stage01Progress.Notify`. Tidak mengubah objective, key, inventory, EXP atau stats.
5. `ParrySystem.OnSucceeded` → `EchoEnergy`. `IncomingHitResolver` menolak consumed token sebelum intercept, sementara parry menutup pending window setelah sukses. Satu incoming attack menghasilkan maksimum satu reward. Failed parry/dodge/damage biasa tidak memanggil reward.
6. `EchoEnergy.TryCounter` memeriksa unlock/resource/cooldown; `PlayerCombat.TryEchoAttack` memeriksa shared CanAct. Resource/cooldown committed setelah validasi dan sebelum damage callbacks. `ExecuteAttack` adalah jalur bersama Basic/Wide/Counter: overlap, vertical/arc filter, wall raycast, HashSet Health dan `DamageCalculator` existing.

Tidak ada package baru atau pengganti health/stats/input/combat. Basic/Wide memakai range, arc, multiplier, cooldown existing. Counter menggunakan feedback attack existing (special tint), belum VFX/audio khusus.

## Prototype values dan aturan

| Field | Default |
| --- | --- |
| Maximum energy | 100 |
| Successful timed parry | +25, clamp maximum |
| Counter cost | 50 |
| Counter cooldown | 4 detik scaled |
| Counter range / arc | 2.3 unit / 70° |
| Damage multiplier | 2× current PlayerStats.Attack, minus defense via DamageCalculator |
| Attack action lock | 0.25 detik existing |

Level 1 Rusty melawan DEF2: Counter 18 damage. Counter membutuhkan `ability.echo-counter`. Energy dapat terkumpul sebelum unlock, tetapi tidak dapat dipakai sampai guardian Echo dikoleksi. Counter tidak mensyaratkan immediate riposte window; tunggu recovery parry lalu gunakan energy tersimpan. Miss/target di balik dinding tetap menghabiskan resource karena aksi valid sudah diluncurkan; aktivasi ditolak tidak menghabiskan resource. Cooldown independent dari Wide Slash, shared action state mencegah simultan. Nilai adalah prototype, perlu playtest pacing.

## Input dan journal

- **R / L2 (`<Gamepad>/leftTrigger`)**: Echo Counter. Audit asset menemukan keduanya unused. Seluruh binding existing dan action GUID existing dipertahankan.
- **Tab / Touchpad**: inventory pause existing.
- Delapan slot inventory tetap. Baris kesembilan adalah **Memory Journal**, bukan inventory slot. Pilih lewat arrows/D-pad lalu **Enter/Cross**, atau klik.
- Journal menampilkan title list, category, source, description, lore, dan optional unlocked ability ID. **Up/Down** memilih memory; **Left/Right** men-scroll lore panjang (atau scrollbar mouse). Enter/Cross kembali ke inventory; Escape/Circle/Tab/touchpad menutup panel.
- HUD menampilkan current/max energy, biaya, cooldown atau petunjuk unlock. Prototipe IMGUI, belum final polish.

## Scene dan safe setup

Playable scene: `Assets/_Project/Scenes/Stage01_ForsakenGate.unity`.

- Satu `OptionalGuardianMemory` pada **(4, 0, 5)** di Awakening Chamber, visual sphere biru pada y+1 memakai material existing MagicalBlue, tanpa collider blocker/NavMesh change.
- Asset: `Assets/_Project/ScriptableObjects/Memories/GuardianLastStand.asset`.
- ID `echo.guardian-last-stand`, title **The Guardian's Last Stand**, category Ability, source unnamed ancient guardian, unlock `ability.echo-counter`, flag `memory.guardian-oath`.
- Isi: guardian mengingat penyegelan The Unremembered demi dunia luar dan teknik menangkis; tidak mengubah asal-usul Ethan.
- `MemoryStageSetup.Generate` / **Tools > The Hollow Below > Configure Stage 1 Memory** menambah komponen/referensi yang belum ada. Target Echo di-append ke array interaction; key/gate targets dipertahankan. Existing assets/components tidak di-reconfigure pada rerun.
- Stage01Generator memanggil konfigurasi memory hanya ketika membuat stage baru; guard scene existing tetap ada. Tidak melakukan destructive regeneration atau mengubah build list/prefab GUID.
- Safe test environment berupa floor, target multi-collider, dan wall sementara di **(100,0,100)** selama Play Mode. Objek dihancurkan setelah assertions, tidak disimpan sebagai scene. Full Stage 1 diuji sebelum arena memory.

## Kebijakan sesi

| Peristiwa | Journal / unlock / flags | Energy / cooldown |
| --- | --- | --- |
| Collection | Satu record per stable ID; optional values saja diterapkan | Tidak memberi energy gratis |
| Death | Dipertahankan, collectible tetap hidden | Reset 0 / ready |
| Respawn | Dipertahankan | Tetap 0 setelah death |
| Pause/inventory | Tetap; collect ditolak | Tidak award/cast; scaled cooldown berhenti |
| Restart Stage | Dihapus; collectible muncul lagi | Reset 0 / ready |
| Stop/Play atau scene reload/unload player | Sesi baru, tidak ada transfer otomatis | Reset |

State hanya pada player scene. Tidak ada static persistent collection, DontDestroyOnLoad, PlayerPrefs atau disk save. Transisi Stage 2 belum dibuat; future transfer memerlukan explicit handoff bersama RPG dan tests. Sacrifice release kelak **tidak** memanggil ResetSession atau mencabut ability.

## Pengujian otomatis

### Status validasi final

**Implementation-complete; automated validation passed; manual acceptance pending.** Final `MemoryChecks.Run` exit **0** menghasilkan `HOLLOW_MEMORY_CHECKS_OK`, `HOLLOW_RPG_CHECKS_OK`, `HOLLOW_STAGE01_CHECKS_OK` pada `hollow-memory-final.log`. Seluruh regresi Phase1–5 exit **0**: `HOLLOW_PLAYMODE_OK`, `HOLLOW_PHASE2_CHECKS_OK`, `HOLLOW_DUNGEON_CHECKS_OK`, `HOLLOW_COMBAT_CHECKS_OK`, `HOLLOW_ENEMY_PARRY_CHECKS_OK`. Tidak ditemukan warning/error C# pada run final. Tidak ada blocker otomatis yang diketahui.

Gate Phase 6/7 lulus sebelum perubahan. Run awal dan final MemoryChecks lulus actual Unity Play Mode. Hasil final/regresi dicatat di atas.

`MemoryChecks.Run` melakukan byte-comparison safe setup rerun atas scenes, prefabs dan ScriptableObjects lalu menjalankan RpgChecks → full Stage01Checks → RPG assertions → memory assertions. Marker memory hanya dicetak oleh harness setelah seluruh coroutine sukses tanpa logged error/exception.

Coverage memory:
- Fresh locked baseline; delapan arah × E/virtual DS4 Square = 16 pickup facing away; prompt; range default dan override; solid wall; direct pickup call LOS; duplicate record/same-ID clone; feedback/flag/unlock; lore-only tanpa unlock.
- Journal dibuka dari inventory melalui keyboard, content string yang benar-benar dipakai renderer, Cross back/open dan Circle close. Headless tidak membuktikan layout visual.
- Failed/late parry, dodge invulnerability dan unparryable hit tidak memberi energy. Lima sukses menguji +25 dan cap100. Replay token pada parry window baru tetap Duplicate.
- Full energy tanpa unlock, parry state, dodge state, pause menolak counter tanpa spend. R memberi damage18 ke multi-collider Health tepat sekali. Hold/action/cooldown tidak double spend. L2 dengan dinding tidak damage tetapi consume50. Empty resource ditolak setelah cooldown expired.
- Death menghapus energy, mempertahankan journal/unlock; respawn sesuai policy; restart membersihkan flags/unlock/journal/energy serta memulihkan pickup.
- Full existing Stage1 completion/key/gate dan RPG tests tetap dijalankan; completion tidak mengoleksi guardian Echo sehingga membuktikan optional progression.

Perintah tepat (PowerShell; checker exit sendiri sehingga tanpa `-quit`):

```powershell
$process = Start-Process -FilePath 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -ArgumentList '-batchmode -nographics -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.MemoryChecks.Run -logFile "C:\Users\acer\AppData\Local\Temp\opencode\hollow-memory-final.log"' -PassThru -Wait
$process.ExitCode
```

Regresi menggunakan flags/project/executable sama, mengganti executeMethod dan logFile:

| Method (prefix `TheHollowBelow.Editor.`) | Log |
| --- | --- |
| RpgChecks.Run (gate) | hollow-memory-phase07-gate.log |
| SetupPlayModeCheck.Run | hollow-memory-phase01.log |
| PlayerMovementChecks.Run | hollow-memory-phase02.log |
| DungeonPrototypeChecks.Run | hollow-memory-phase03.log |
| CombatChecks.Run | hollow-memory-phase04.log |
| EnemyParryChecks.Run | hollow-memory-phase05.log |

Setup pertama menggunakan `-executeMethod TheHollowBelow.Editor.MemoryStageSetup.Generate` dengan tambahan `-quit`, log `hollow-memory-setup.log`. Semua log di `C:\Users\acer\AppData\Local\Temp\opencode\`.

## Manual checklist dan keterbatasan

1. Play saved Stage1, ambil Echo biru di chamber dengan E/Square dari depan/belakang. Prompt dan feedback harus terbaca; tidak ada objective/key yang berubah.
2. Buka journal dari inventory; periksa title/lore/category/unlock pada resolusi target. Uji Up/Down, scroll Left/Right, mouse, Cross/back, Circle close.
3. Parry dua serangan Skeleton → energy50; tunggu recovery lalu R/L2 → energy0. Periksa feedback visual, arah serang, cooldown dan kenyamanan timing.
4. Coba gagal parry, dodge, pause, mati; verifikasi energy dan journal sesuai tabel. Respawn lalu Restart Stage membedakan persistence dengan jelas.
5. Selesaikan stage tanpa Echo lalu run baru dengan Echo; bandingkan pacing tiga encounter dan HP/damage level-up.
6. DS4 fisik USB/Bluetooth: L2 threshold, reconnect, Square, touchpad, D-pad, Cross/Circle; perangkat virtual bukan bukti hardware.
7. Profiling laptop/FPS, visual acceptance dan build Windows dilakukan terpisah.

Belum ada disk save, transisi antar scene, reconstruction, Shift, Sacrifice, skill tree atau Stage2. Journal punya scrolling sederhana, tidak ada lokalisasi/search/sort. Readability IMGUI dan balance Counter masih memerlukan manual playtest. Test arena tidak membuktikan NavMesh/accessibility visual collectible; lokasinya dalam chamber existing dan tidak menambah blocker.

## File manifest

Baru: `Scripts/Memory/{MemoryEchoDefinition,PlayerMemory,MemoryEchoPickup,EchoEnergy}.cs`; `Editor/{MemoryStageSetup,MemoryChecks}.cs`; asset `ScriptableObjects/Memories/GuardianLastStand.asset` (serta meta Unity); dua dokumen memory.

Diubah: `PlayerCombat.cs` (shared attack extraction), `Stage01HUD.cs`, `HollowInputActions.inputactions` (action/binding additive), `Stage01Generator.cs`, `Stage01Checks.cs`, saved `Stage01_ForsakenGate.unity`; progress/state/README/roadmap. Existing key, parry/resolver, RPG definitions dan enemy prefabs tidak membutuhkan rewrite.

Desain Shift/Sacrifice dan integrasi Stage2–5: [MEMORY_GAME_DESIGN.md](MEMORY_GAME_DESIGN.md). **Berhenti setelah Phase 7.5; Phase 8 memerlukan persetujuan.**
