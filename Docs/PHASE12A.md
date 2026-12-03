# Phase12A — Core Acceptance, Stabilization & Polish Readiness

**Status: Phase12A implementation/audit selesai; final automated acceptance dan seluruh regresi lulus actual Unity (enam proses exit0). Manual acceptance pending. STOP sebelum Phase12B; tunggu persetujuan eksplisit.**

## Baseline dan metode

Phase11 memiliki Stage1–5, dua boss, dua ending, shared combat/RPG/Memory/HUD dan runtime snapshots. Docs Phase09/10/11, progress/state, Expo/development/cleanup, source, prefab Ethan, scene overrides, Build Settings, Input Actions, manifest/lock dan checkers diperiksa. Hanya Unity Hub aktif sebelum batch pertama. Checker memanggil generator existing dalam mode safe-rerun dan membandingkan bytes aset; tidak mengganti scene/prefab existing. Tidak ada perubahan balance/binding, dependency, animasi, cinematic, audio polish, disk save atau demo scene.

Validasi baru `CoreAcceptanceChecks.Run` membungkus `Stage05Checks.Run` (seluruh Stage01–05/RPG/Memory), lalu menjalankan **dua campaign berkelanjutan** dari Stage1 ke ending: keyboard→Seal dan virtual DS4→Release. Satu load Stage1 per campaign, sesudah itu empat travel runtime aktual; tidak memakai fixture scene baru di setiap transfer. Semua inventory slot/quantity/equipped index, HP/level/EXP, ordered journal/flags dibandingkan pada setiap arrival. Mandatory pickups/levers/symbols memakai input dan StageInteraction; completion memakai trigger exit. EXP berasal dari Health death/reward ledger existing.

**Batas metode:** musuh dikalahkan dengan damage fixture, posisi player dipindahkan ke target/trigger. Campaign test memverifikasi integrasi progres/state, bukan skill/fairness ataupun physical traversal lengkap. Physical virtual-stick traversal dan boss combat/parry/dodge/Counter diuji suite existing. Tidak ada klaim human playthrough. Stage2 restart di tengah campaign harus mempertahankan hasil Stage1; death sesudah puzzle Stage3 mempertahankan solved/journal/RPG; final restart rollback hasil Stage5. Expected seluruh musuh dikalahkan: 9×25 + 2×25 =275 EXP, level4/EXP50, Guardian+4, dua potion setelah satu dikonsumsi, lima memories sebelum optional Stage5.

## Temuan stabilitas dan readability

**Investigasi input simultan:** assertion Cancel+Interact gagal aktual di `hollow-phase12a-input-repro.log` dan `hollow-phase12a-final.log` (keduanya exit1). Helper lama menjalankan dua InputSystem.Update terpisah: source InputSystem1.20 `InputAction.WasPressedThisFrame` membandingkan `pressedInUpdate` dengan current update step; update kedua menghilangkan edge Cancel dari pembacaan tersebut. Kedua log awal bukan reproduction bersih bug runtime.

Fixture diperbaiki memakai satu StateEvent untuk kedua tombol dan assertion kedua edge diterima. **Reproduction terkontrol tanpa guard** pada `hollow-phase12a-input-atomic-repro.log` tetap exit1: sesudah frame input, pending=Seal/timeScale0/pausedFalse/suppressedTrue. Run final memakai fixture identik dan guard dipulihkan: **exit0**, pending=None/timeScale1/pausedFalse/suppressedTrue pada keyboard dan virtual DS4; input baru sesudah cancel tetap dapat preview dan confirm kedua ending.

**Perbaikan minimal:** expose read-only `PlayerCombat.ActionsSuppressedThisFrame` dan hormati flag pada `StageInteraction.CanInteract`, agar world input tidak berjalan sesudah HUD membatalkan modal. `Stage01HUD.Update` (-200) menjalankan CancelChoice/suppression/unpause sebelum StageInteraction; tanpa guard Interact dapat membuka preview lagi. Hasil akhir pascaperbaikan terbukti di `hollow-phase12a-final-atomic.log`. Dua koreksi ini adalah fix runtime usability dan fix fixture input; tidak mengubah binding, combat timing atau balance.

Inspeksi lainnya:

- Interaksi shared nearest eligible/range/LOS, tanpa batas facing; key/echo/symbol/choice radius2,5, gate default2,3. Existing directional tests memeriksa boundary, pause/death dan dedup.
- Stage1 objective berurutan; inspect gate dahulu sebelum key. Stage2 feedback wrong order dan Stage3 journal-derived sequence tersedia. Uji pemahaman pengunjung masih manual.
- HUD boss memakai Health aktual dan nama/fase/cue shared; tidak ada smoothing HP atau timing tersembunyi. Telegraph boss dikunci pada windup, timing fase2 tetap configurable.
- Camera follow fixed isometric `(-10,12,-10)`, Euler `(40,45,0)`, SmoothDamp0,15. **Belum ada occlusion fade/collision camera**. Low walls dekat kamera mengurangi halangan, tetapi rak/pilar/arch perlu visual sweep manual; tidak menyatakan kamera bebas obstruction dari tes NavMesh.
- Modal final world-pause dengan release guard; Cancel/Interact simultan kini memiliki regression khusus untuk keyboard dan virtual DS4 di kedua campaign.
- Fixed IMGUI rectangles belum membuktikan teks objective/prompt/revelation muat di seluruh resolusi. Kasus manual: 960×600, 1280×720, 1366×768, 1920×1080; lihat caption boss dan teks ending dengan seluruh memory terkumpul. Tidak ada klaim visual berdasarkan `-nographics`.

## Audit animation readiness — belum diimplementasikan

| Pertanyaan | Bukti aktual / keputusan rekomendasi |
| --- | --- |
| Animator Ethan? | Tidak ditemukan pada prefab, scenes, maupun source; campaign checker memeriksa instantiated Ethan termasuk overrides. |
| Controller/clips? | Tidak ada `.controller`, `.overrideController`, `.anim` pada Assets. |
| Rig/Avatar? | Tidak ada FBX/Blend/OBJ/DAE/glTF/GLB, SkinnedMeshRenderer atau serialized Avatar. Ethan terdiri MeshFilter/MeshRenderer cube Torso/Head/Arm/Leg; dua limb memiliki nama sama. Assets/ThirdParty kosong. Tidak siap menerima humanoid clips langsung. |
| Root motion? | Tetap disabled kelak. Root Ethan dimiliki CharacterController/PlayerController; dodge3m/0,25s dan collision authoritative. Jangan animasikan root/collider atau ubah movement distance. |
| Attack timing? | `ExecuteAttack` menerapkan damage sinkron lalu `OnAttackStarted(bool special,range,arc)`; action lock0,25s, basic cooldown0,5. Clip dengan windup panjang akan terlambat terhadap damage. Pilih impact-at-start/visual recovery; perubahan hit timing memerlukan desain/persetujuan, bukan animation event yang menggandakan damage. |
| Event lain? | OnDodgeStarted, OnCombatReset, ParrySystem.OnStarted/OnSucceeded/OnFailed, Health.OnDamaged/OnDied tersedia. MovementDirection merupakan input intent, bukan measured velocity—hindari walk animation saat menekan dinding. |
| Wide vs Counter? | Keduanya memakai special=true pada OnAttackStarted. Jangan menganggap bool dapat membedakan keduanya; gunakan visual special shared dahulu atau rancang event kosmetik eksplisit pada fase yang disetujui. |
| Existing feedback? | CombatFeedback flash material/swing line; boss memutar weapon dan rune langsung di RefreshVisuals. Hindari dua penulis pada transform/material yang sama. |

Rekomendasi Phase12B: sepakati jalur aset dahulu. Paling kecil memakai transform animation pada visual child dengan pivot/nama unik, tanpa rig humanoid; bila butuh skeletal animation, pengguna menyediakan/menyetujui aset berlisensi dengan rig compatible dan Avatar valid. Pertahankan Ethan root, script GUID, collider, camera target dan scene overrides. Jangan mengunduh/mengganti aset tanpa otorisasi. Acceptance: idle/move/attack/Wide/dodge/parry/hit/death/interact sinkron; pause/death/restart/disable reset pose; combat regressions tetap lulus.

## Audit cinematic readiness — rekomendasi saja

`Packages/manifest.json` dan lock memiliki modules.animation/director/timelinefoundation, tetapi **tidak ada paket authoring `com.unity.timeline`**, TimelineAsset/PlayableDirector authored atau Cinemachine di Assets. Modul foundation tidak membuktikan Timeline Editor terpasang. Tidak ada package baru ditambahkan.

Usulan opening minimal scene-local, memakai **Ethan yang sudah ada dan kamera yang sama**, setelah initialization Stage1/RPG/memory/checkpoint selesai. Matikan sementara follow kamera (bukan GameObject/player), simpan pose/follow state, gerakkan kamera dengan unscaled time bila gameplay dipause. Jangan mematikan PlayerCombat sembarangan: OnDisable mengubah motion/invulnerability; jangan mematikan PlayerInputHandler jika UI Skip harus tetap aktif.

Perlu ownership pause/input yang jelas sebelum implementasi: sekarang HUD mengontrol Time.timeScale dan aktif mengecek Pause/Inventory; sekadar timeScale0 bukan cinematic lock karena Esc dapat menghidupkan gameplay. Satu gate scene-local yang dihormati HUD/gameplay dan lifecycle lebih aman daripada manager kedua. Route finish/skip ke satu cleanup idempotent: restore time/input/follow, SnapToTarget, reset gerak yang perlu, suppress action frame penyerahan, tunggu pelepasan tombol Skip agar tidak menjadi Dodge/Submit/Interact. Jangan reset RPG/checkpoint atau memanggil Start manual. Abort pada scene unload/death/restart harus restore ownership yang sama. Jangan mengaktifkan kamera/audio listener kedua.

Opening direkomendasikan hanya new campaign, bukan tiap respawn/restart/load; final decision tetap authoritative sebelum ending presentation. Test plan: skip frame awal/tengah/akhir/berulang, held button, Pause/Inventory, death/restart/unload, completion, satu Ethan/kamera/audio listener, tidak ada bonus EXP/HP/energy, checkpoint dan snapshot tak berubah. Timeline opsional setelah scope dan dependency disetujui, bukan syarat.

## Audit save readiness — untuk Phase12E, belum ada disk save

`PlayerStageSnapshot` hanya objek memori: RPG snapshot memegang referensi ItemDefinition, memory array memegang ScriptableObject, HP integer. `StageTravel` static pending satu kali, dikonsumsi scene tujuan. Tidak dapat langsung diserialisasi menjadi save portable. RPG.RestoreSession membersihkan reward ledger HashSet<Health>; jika load hanya memulihkan player tanpa defeated enemies/reward flags maka EXP bisa difarm.

| Pemilik sekarang | Data Phase12E yang perlu dipersist |
| --- | --- |
| StageTravel/scene | Stable stage ID allowlist stage01–05; bukan arbitrary scene path |
| PlayerRpg/PlayerStats/Health | Level, EXP dalam level, slot itemId/quantity berurutan, equippedSlot, currentHP; derive ATK/maxHP/DEF dari definitions/level agar bonus tidak menumpuk |
| PlayerMemory | Ordered echo stable IDs; ability dan memory narrative flags direkonstruksi dari definitions; ending flags terpisah dari memory |
| Stage01Progress | Objective, key/gate, completion, dead/rewarded enemy IDs |
| Stage02Progress | Objective index, accepted lever prefix, solved, swordCollected, completed, enemy IDs |
| Stage03Progress | Explored, ordered fragment IDs (player memory), accepted symbol prefix, solved/completed, enemy IDs |
| Stage04Progress | BossDefeated, SwordCollected, complete; Guardian inventory konsisten dengan reward flag |
| Stage05Progress | BossDefeated, HollowEnding enum None/Seal/Release; completion count derived0/1, bukan dua bool bebas |
| PlayerRespawn/Checkpoint | Stable checkpoint ID; validasi milik stage dan safe spawn, bukan transient world coordinate di arena |
| Entry snapshot tiap stage | **Arrival player state juga disimpan**, agar Restart sesudah disk load tetap rollback arrival, bukan menganggap load terkini sebagai arrival baru |

Minimal DTO JSON version1 (contoh skema, bukan file save yang dibuat):
```json
{
  "schemaVersion": 1,
  "contentVersion": "core-1",
  "stageId": "stage05",
  "checkpointId": "stage05.entry",
  "player": { "level": 4, "exp": 25, "hp": 105,
    "slots": [{ "itemId": "weapon.guardian-blade", "quantity": 1 }],
    "equippedSlot": 0, "echoIds": ["echo.archive.first-seal"] },
  "stageEntryPlayer": { "level": 4, "exp": 25, "hp": 105,
    "slots": [{ "itemId": "weapon.guardian-blade", "quantity": 1 }],
    "equippedSlot": 0, "echoIds": ["echo.archive.first-seal"] },
  "local": { "bossDefeated": false, "ending": "None",
    "deadEnemyIds": [], "rewardedEnemyIds": [] }
}
```
Contoh slots disingkat; implementasi harus menyimpan seluruh8 slot termasuk kosong. Tambah state spesifik stage di `local`; existing names belum stable persistence IDs, perlu explicit authored IDs untuk checkpoint/enemy atau registry deterministic yang tervalidasi, bukan instanceID/GetHashCode. Registry item/echo memakai stable ID existing dan menolak duplikasi. Jangan persist cooldown timers, pending choice, hit tokens, stagger, projectiles, boss partial HP, Time.timeScale, IsLoading, Unity object refs. Rekomendasi save safe checkpoint/transition/confirmed ending, boss nondefeated kembali full attempt, energy0; kebijakan HP restore exact/clamp dan save saat dead harus ditetapkan eksplisit, bukan free heal diam-diam.

Load order yang diperlukan: parse/validate version+IDs+range+consistency dahulu → load scene → consume satu hydration payload setelah Awake initialization → restore player+arrival snapshot+local state+enemy ledger+checkpoint secara terkoordinasi → derive gate/visual/objective → clear transient combat/energy → input release guard. Start stage sekarang otomatis menangkap arrival dan menginisialisasi state; Phase12E perlu seam restore kecil agar tidak menimpa loaded state. Jangan replay TakeDamage/OnDied untuk restore boss karena dapat memberi EXP ulang; sediakan restore tanpa reward callbacks. Completion ending pulih paused dengan modal stabil, bukan pending preview.

Storage yang direkomendasikan: Application.persistentDataPath, satu slot versi, write temp→atomic replace+backup; validasi file utuh sebelum mengganti state, future schema ditolak tanpa overwrite, corrupt primary dapat menawarkan backup. Uji roundtrip tiap stage/checkpoint, partial puzzle, boss defeated sebelum/selepas reward, dua ending, restart sesudah load, unknown ID, truncated JSON, upgrade version, interrupted write, repeated load/no farm. Tidak ada implementasi save pada Phase12A.

## Manual acceptance terfokus — seluruhnya pending

| Kasus | Langkah / hasil yang diharapkan |
| --- | --- |
| Campaign | Main manusia dari Stage1 sampai kedua ending pada run terpisah; catat stage/waktu/input/HP/equipment, tidak ada softlock. |
| Onboarding | Pemain baru memahami objective pertama, inspect gate→key, dan lokasi journal tanpa instruksi tester. |
| Interaksi | Dekati key/echo/lever dari sisi berbeda, di dekat collider/target berdekatan; prompt cocok tindakan dan hilang di luar radius. |
| Puzzle | Wrong order lalu retry; clue journal dipahami, solved/gate/exit jelas setelah respawn. |
| Kamera/collision | Sweep dinding dekat kamera, rak/pilar Archive, gate lift, batas arena saat dodge; Ethan/telegraph terlihat, tidak tembus/tersangkut. |
| Boss | Ketiga windup dan parryability terbaca, HP bar/fase benar; novice tanpa Counter/Rusty/low potion; retreat tidak mengejutkan. |
| Ending/UI | Kedua pilihan, inspect/cancel/held confirm, klik mouse, semua memory terisi; teks muat di resolusi target, restart disengaja. |
| Performance | Profiling laptop Expo sesudah presentation siap; frame time/alloc/retry soak. Belum dilakukan. |
| Windows executable | Build Windows lalu jalankan executable di mesin target; startup/input/travel/ending/quit. Batch Editor bukan validasi executable; belum dilakukan. |

### Checklist DS4 fisik terpisah (belum diuji)
Prefab PlayerInput mengizinkan auto-switch control scheme; device-lost/regained persistent callbacks kosong dan tidak ditemukan handler reconnect/focus khusus. Ini temuan audit, bukan bukti reconnect gagal atau berhasil. Tes otomatis memakai virtual DualShockGamepad.

- [ ] USB: Windows mengenali satu device, stick deadzone/facing, semua glyph/prompt sesuai.
- [ ] Bluetooth: pairing/input sama; tidak ada duplicate input via remapper/Steam Input (catat konfigurasi).
- [ ] Reconnect: cabut/sambung saat jalan, boss windup, inventory, pause, pending ending dan travel; tidak stuck stick/button/aksi otomatis.
- [ ] Combat: R2 basic, R1 Wide, Cross dodge, L1 parry, L2 Counter, Triangle potion; camera-relative left/right stick.
- [ ] UI: touchpad inventory, D-pad/stick navigasi, Cross equip/journal, Circle back, Options pause/resume.
- [ ] Final choice: Square inspect, release Cross dahulu, Cross confirm, Circle cancel, held/reconnect tidak memilih atau restart otomatis.

## Expo / urutan rekomendasi Phase12B

1. **Important:** tentukan visual asset strategy/pivot atau rig compatible sebelum controller animasi; pertahankan timing combat.
2. **Important:** first-minute objective, pickup Echo recognizable, prompt journal dan parry→25→Counter50 jelas; jangan mengubah balance untuk demo.
3. **Important:** manual camera/readability/hardware acceptance; rencanakan perbaikan yang dibuktikan, bukan mengganti kamera spekulatif.
4. **Optional:** opening30–45s skippable setelah input/time ownership dirancang; kemudian boss/ending presentation.
5. **Optional:** rute demonstrasi reuse Stage1→2 untuk guardian memory, parry/Counter dan puzzle; Stage3 Wisp tidak menyediakan parry energy, jadi bukan showcase Counter standalone. Target5–10 menit harus diukur pada pengunjung, belum divalidasi. Tidak ada demo scene.

## Cakupan acceptance otomatis

| Area | Bukti yang diperiksa checker |
| --- | --- |
| Stage1–3 | Objective/key/gate, lever sequence dan wrong-order feedback, mandatory fragments/reconstruction, journal/input, checkpoint/death/restart, reward dedup, routes/collision pada suite existing. |
| Stage4 | Encounter Warden, attack/parry/dodge/Counter/LOS, retry/retreat, phase transition, Guardian wajib sebelum exit, reward sekali, rollback arrival. |
| Stage5 | Transfer Guardian/HP/RPG/memory, energy nonzero→0, approach checkpoint, gate collision, Strike/Sweep/Pulse termasuk rear360°/unparryable/range, phase2/retry/retreat, basic-only defeat, no ghost hit. |
| Ending | Preview/release guard/cancel/confirm, kedua ending mutually exclusive, optional memory bukan syarat, repeated restart tidak farming, direct load tanpa stale snapshot. |
| Campaign baru | Keyboard→Seal dan virtual DS4→Release; empat handoff exact, Stage2 rollback mempertahankan hasil Stage1, Stage3 death mempertahankan solved, Stage5 restart menghapus hasil lokal, cumulative275 EXP. |
| Input existing | Keyboard/mouse switching, virtual analog stick/deadzone, lifecycle/disconnect/reconnect sintetis, DS4 touchpad/bindings, combat R2/R1/Cross/L1/L2, UI inventory/journal. Hardware USB/Bluetooth tetap manual. |
| Input simultan baru | Cancel+Interact dikirim satu device state/update, kedua edges diassert, modal harus tutup, lalu fresh input dapat preview/confirm lagi. |

Semua cakupan di atas lulus pada run akhir sesuai tabel evidence. Tidak ditemukan softlock atau duplikasi reward pada jalur yang diuji; ini bukan pembuktian semua kemungkinan input/traversal manusia.

## Klasifikasi dan kesiapan berikutnya

| Prioritas | Status / tindak lanjut |
| --- | --- |
| **Critical** | Tidak ada bug critical terbuka yang terkonfirmasi pada cakupan otomatis akhir. Progres Stage1→5→kedua ending dan lifecycle lulus. Human acceptance dan Windows executable masih diperlukan sebelum klaim release/Expo-ready. |
| **Important — selesai** | Cancel+Interact membuka kembali preview ending; runtime suppression guard dan fixture atomik telah diperbaiki serta diverifikasi. |
| **Important — pending** | Human full run, first-minute comprehension, telegraph/fairness boss, camera obstruction, UI multi-resolusi, DS4 USB/Bluetooth/reconnect dan profiling mesin Expo. |
| **Important — prasyarat Phase12B** | Pilih transform-based visual atau rig compatible; belum ada Animator/rig/clips. Animation tidak boleh menggeser damage timing atau menggerakkan root. |
| **Important — desain fase berikutnya** | Cinematic membutuhkan input/pause ownership; save membutuhkan stable IDs, state lokal dan arrival snapshot agar load/restart tidak memberi reward ulang. |
| **Optional** | Opening/intro boss/ending polish, highlight Echo/journal dan rute demo terukur sesuai roadmap; tidak diimplementasikan pada Phase12A. |

**Siap sebagai baseline teknis Phase12B setelah persetujuan pengguna.** Keputusan aset dan manual acceptance tetap terbuka; bukan klaim game sudah diterima secara visual atau siap Expo. Tidak ada pekerjaan Phase12B dimulai.

## Evidence dan cleanup

Evidence di `C:\Users\acer\AppData\Local\Temp\opencode\`:
- `hollow-phase12a-first.log`: CoreAcceptanceChecks awal exit0, dua campaign dan Stage1–5/RPG/Memory OK; belum mencakup cancel+interact simultan.
- `hollow-phase12a-input-repro.log`: exit1 pada regression input simultan, sebelum fix. Semua marker aggregate FAILED pada run ini adalah efek failure final, bukan bukti tiap stage gagal sendiri.
- `hollow-phase12a-final.log`: exit1; guard pertama belum mengatasi assertion dengan helper input lama. Regresi terpisah tidak dimulai pada antrean ini.
- `hollow-phase12a-input-atomic-repro.log`: exit1; kedua edge terkonfirmasi, tanpa guard runtime, pending tetap Seal/timeScale0.
- `hollow-phase12a-final-atomic.log`: final dengan fixture atomik dan guard runtime, exit0; kedua campaign lulus.
- `hollow-phase12a-phase01.log`–`phase05.log`: lima regresi terpisah selesai, masing-masing exit0.

| Method (`TheHollowBelow.Editor.`) | Log | Exit | Marker aktual |
| --- | --- | ---: | --- |
| CoreAcceptanceChecks.Run | hollow-phase12a-final-atomic.log | 0 | HOLLOW_STAGE01_CHECKS_OK, HOLLOW_STAGE02_CHECKS_OK, HOLLOW_STAGE03_CHECKS_OK, HOLLOW_STAGE04_CHECKS_OK, HOLLOW_STAGE05_CHECKS_OK, HOLLOW_RPG_CHECKS_OK, HOLLOW_MEMORY_CHECKS_OK, HOLLOW_CORE_ACCEPTANCE_CHECKS_OK; dua CORE_CAMPAIGN_PASS |
| SetupPlayModeCheck.Run | hollow-phase12a-phase01.log | 0 | HOLLOW_VALIDATION_OK, HOLLOW_PLAYMODE_OK |
| PlayerMovementChecks.Run | hollow-phase12a-phase02.log | 0 | HOLLOW_VALIDATION_OK, HOLLOW_PHASE2_CHECKS_OK |
| DungeonPrototypeChecks.Run | hollow-phase12a-phase03.log | 0 | HOLLOW_DUNGEON_CHECKS_OK |
| CombatChecks.Run | hollow-phase12a-phase04.log | 0 | HOLLOW_COMBAT_CHECKS_OK |
| EnemyParryChecks.Run | hollow-phase12a-phase05.log | 0 | HOLLOW_ENEMY_PARRY_CHECKS_OK |

Seluruh enam log akhir diperiksa sampai shutdown: tidak ditemukan exception, error/warning C#, atau failed checker. Startup memuat LicensingClient validation/access-token error yang sama; proses tetap memperoleh lisensi dan menyelesaikan checker exit0. Pesan shutdown/telemetri alokasi Unity dipertahankan, bukan hasil profiling performa. Log reproduction gagal juga tetap disimpan.

Command aktual final (checker keluar sendiri; tanpa `-quit`):
```powershell
$p = Start-Process -FilePath 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -ArgumentList '-batchmode -nographics -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.CoreAcceptanceChecks.Run -logFile "C:\Users\acer\AppData\Local\Temp\opencode\hollow-phase12a-final-atomic.log"' -PassThru -Wait
$p.ExitCode
```
Run first/input-repro/final/input-atomic-repro memakai method/flags yang sama dan log masing-masing. Regresi memakai executable/flags sama, prefix `TheHollowBelow.Editor.`, methods sesuai tabel; log phase01–05. Proses berurutan, tanpa Editor proyek paralel.

File perubahan: baru `Assets/_Project/Editor/CoreAcceptanceChecks.cs` (+meta Unity), `Docs/PHASE12A.md`; modified `Stage01Checks.cs` (hook coroutine/marker), `PlayerCombat.cs` (read-only suppression property), `StageInteraction.cs` (guard), dokumen progress/state/Expo/development/README. Tidak ada perubahan desain scene/prefab/input/data balance/package; checker memverifikasi preservation pada safe-rerun generator. Tidak ada Git repo/commit.

Semua log lama/baru dipertahankan. Kandidat Phase13: log rerun lama setelah terbukti obsolete/completed/tidak aktif ditulis dan evidence terbaru tersimpan; bake prototype lama memerlukan pemeriksaan referensi dan persetujuan eksplisit. Tidak ada file/aset dihapus.
