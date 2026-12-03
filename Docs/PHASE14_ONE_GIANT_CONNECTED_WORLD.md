# Phase 14 — One Giant Connected Dungeon World

**Status: BLOCKED pada Gate A; dunia terhubung belum diimplementasikan. Berhenti pada blocker arsitektur, 27 Oktober 2026.**

Tidak ada koneksi fisik baru, streaming produksi, atau kampanye seamless yang dinyatakan lulus. Marker keberhasilan integrated Phase14 **tidak diterbitkan**. Phase12C.6 tetap merupakan kontinuitas visual dengan perpindahan scene Single, bukan bukti dunia spasial terhubung.

## 1. Baseline, ruang kerja, dan rollback

- Proyek utama `D:/the hollow`, Unity6000.6.4f1, URP17.6.0. Otorisasi Phase14 menggantikan stop historis13A.1; tidak mengubah hasil baseline yang sudah diterima.
- Sebelum perubahan proyek, **2.252 hash final13A.1 cocok, 0 mismatch**. Integrated13A.1 dan lima standalone tercatat exit0; marker parry sebelumnya diverifikasi. Ini pemeriksaan bukti historis, bukan rerun Phase14.
- Snapshot **2.260 file / 603.970.510 byte**, disalin dan diverifikasi SHA-256 ke `D:/HollowOneWorld14/Backup`; 0 perubahan selama snapshot. Mencakup Assets, Packages, ProjectSettings, Docs, .planning, dan file root. Library/Logs/UserSettings bukan sumber rollback.
- Salinan kerja `D:/HollowOneWorld14/UnityAudit` berisi Assets/Packages/ProjectSettings. Unity hanya dijalankan pada salinan ini. Script/probe baru hanya di salinan tersebut.
- Manifest **5.347 file eksternal** mencakup sumber animation, monster, environment; hanya dibaca/hash. Snapshot proses tersedia di evidence, bukan jaminan pemantauan writer terus-menerus.
- Tidak ada Git repository/commit. Lima scene asli, GUID/meta, runtime, prefab Ethan13A.1, konfigurasi combat, dan aset sumber proyek utama dilindungi oleh manifest final Phase14.
- Rollback: tutup Unity, bandingkan manifest, pulihkan hanya file yang memang diubah dari `Backup` dengan struktur relatif yang sama; hapus hanya tambahan Phase14 yang tercatat manifest jika diperlukan. Jangan menimpa pekerjaan baru pengguna. Untuk sesi ini tidak ada perubahan runtime produksi yang perlu dipulihkan.

## 2. Audit aktual dan kepemilikan

Dibaca progress/state/Expo roadmap, laporan12C.1–12C.6, dokumentasi progres/checkpoint/restart Phase8–11 serta source scene, player, snapshot, inventory, memory, AI, boss, navigation, camera, cutaway, UI, gate, dan generator. `.planning/ROADMAP.md` tidak tersedia; roadmap aktual adalah `Docs/EXPO_PRESENTATION_ROADMAP.md`.

Kelima scene benar-benar dibuka di Unity pada salinan. `live-scenes.tsv` mencatat hierarchy/komponen/koordinat/bounds/serialized fields; `serialized-references.tsv` mencatat referensi objek; `scene-summary.tsv` menghitung ownership aktual. Tidak ada missing script terdeteksi pada audit tersebut.

| Region | Player / kamera / listener / HUD | EventSystem / Volume | Directional / point lights | Particle systems | Musuh authored + resident |
|---|---|---|---|---|---|
| Forsaken Gate | 1 / 1 / 1 / 1 | 0 / 0 | 1 / 8 | 4 | 3 + 6 |
| Drowned Halls | 1 / 1 / 1 / 1 | 0 / 0 | 1 / 8 | 6 | 3 + 6 |
| Forgotten Archive | 1 / 1 / 1 / 1 | 0 / 0 | 1 / 12 | 5 | 3 + 6 |
| Broken Sanctum | 1 / 1 / 1 / 1 | 0 / 0 | 1 / 4 | 3 | 1 + 2 |
| Heart of the Hollow | 1 / 1 / 1 / 1 | 0 / 0 | 1 / 4 | 5 | 1 + 3 |

Jumlah34placements tetap berasal dari11authored+23resident; tidak semua resident langsung hidup. Count ini bukan profiling beban gabungan. Original scene memiliki ambient berbeda; lima directional tidak boleh sekadar ditumpuk saat additive.

### Asumsi single-scene yang ditemukan

| Sistem / lokasi relatif `Assets/_Project/Scripts/` | Ketergantungan / konsekuensi additive |
|---|---|
| `Stage/StageTravel.cs` | Single-load; `sceneLoaded`; snapshot dikonsumsi berdasarkan active scene lalu dihapus. Bukan regional persistence. |
| `Stage/StageTransitionPresentation.cs` | Fade/DontDestroyOnLoad dan callback sceneLoaded; tidak memenuhi perjalanan fisik. |
| `Stage/Stage02Progress.cs`–`Stage05Progress.cs` | Start mengonsumsi arrival, mengambil snapshot, mengubah timeScale/checkpoint/input/invulnerability walau baru preload. |
| Semua `Stage0NProgress` | Referensi player lokal, subscription respawn; completion1–4 pause global. Restart2–5 mengembalikan arrival inventory/EXP/memory, hanya mereset status stage sendiri. |
| `UI/Stage01HUD.cs` | Cache stage/player di Awake, UI boss/ending tipe konkret, completion memanggil legacy Continue; OnDisable bisa mengubah timeScale global. |
| `Stage/StageInteraction.cs` | Daftar serialized targets satu region, bukan registry yang mengikuti load/unload. |
| `RPG/Stage01RpgSession.cs` | Restart Stage1 mereset seluruh RPG player. |
| `RPG/PlayerRpg.cs`, `EnemyExperienceReward.cs` | Ledger reward berbasis referensi Health; RestoreSession menghapus ledger. Identitas objek berubah saat reload. |
| `Memory/PlayerMemory.cs`, `EchoEnergy.cs` | Terikat satu stage, subscription restart dan notifikasi; reset memori/energy tidak memiliki transaksi dunia. |
| `Memory/MemoryEchoPickup.cs`, `Stage/SealInterpretation.cs` | Referensi recipient/stage dan subscription lokal harus diikat sebelum aktivasi serta dilepas benar. |
| `Player/PlayerRespawn.cs`, `Combat/Checkpoint.cs` | Referensi checkpoint scene langsung; fallback pose awal di Awake; semua listener menerima respawn yang sama. |
| `Enemies/DungeonPopulation.cs` | Global find player dan semua progress manager; subscribe ke semua restart tetapi hanya menyimpan unsubscribe terakhir. Ledger defeated hanya berada pada objek region. |
| `Enemies/EnemyBrain.cs` | Global fallback player; cache spawn di Awake; Instantiate projectile tanpa parent region. Reset mengembalikan world-space spawn. |
| `Enemies/LastWarden.cs` | Target lokal, spawn Awake, arenaMin/Max world XZ; root translation saja tidak memperbaikinya. |
| `Enemies/MagicProjectile.cs` | Static Active list, ClearOwner pada disable/death; ownership scene instantiate dan unload perlu eksplisit. Jangan unload saat proyektil masih relevan. |
| `AI/EncounterNavigation.cs` | `AddNavMeshData(data)` tanpa transform; OnDisable menghapus data. Root translation tidak memindahkan bake. |
| `Stage/AtmosphereOcclusion.cs` | Camera.main/global player dan global Health scan berkala; lima instance melipatgandakan scan. Restore renderer pada disable/destroy. |
| `Player/PlayerController.cs`, `PlayerRespawn.cs` | Camera.main untuk gerak/snap; persistent camera harus tunggal. |
| `Player/IsometricCameraFollow.cs` | Serialized target; OnEnable snap. Jangan disable/enable kamera pada tiap boundary. |
| `Stage/LivingDungeonAtmosphere.cs` | Flicker/pulse lokal, aman hanya bila ownership lighting jelas; bukan ambient blending controller. |
| `Stage/StageGate.cs` | Posisi visual lokal mendukung grouped transform; barrier/carving tetap harus sinkron dengan bake baru. |

`PlayerStats` berada pada Ethan dan menggunakan Health yang sama; mempertahankan satu instance lebih aman daripada restore saat crossing. Humanoid graph/parry13A.1 tidak membutuhkan pergantian instance atau rewrite. Pencarian runtime atas global searches/scene APIs/lifecycle serta world coordinates disimpan di `source-dependencies.tsv`. Tidak ditemukan subscriber `sceneUnloaded` runtime; pembersihan aktual bergantung OnDisable/OnDestroy.

## 3. Probe Gate A dan blocker kritis

Probe negatif menggunakan Stage1 aktual dan **turunan Stage2 inactive** di salinan. Ethan/kamera/HUD Stage1 dipindahkan ke scene ownership sementara. Referensi player Stage2 diikat sebelum aktivasi; duplikat Ethan/kamera/HUD dibuang pada salinan. Collision/render/AI regional dimatikan untuk mengisolasi lifecycle; koordinat source masih bertumpuk. Ini **bukan** playable region, pengujian berjalan kaki, NavMesh, ataupun implementasi streaming.

Hasil nyata `gate-a-probe-v4-result.json`: **exit0 untuk reproduksi blocker**, dengan marker `HOLLOW_ONE_WORLD_14_BLOCKERS_REPRODUCED`. Pengamatan:

1. Satu Ethan/kamera/HUD, identitas Ethan sama, displacement0, tiga loaded scenes (ownership + Stage1 + turunan Stage2). Persistent ownership dasar memungkinkan.
2. Sebelum player memasuki Stage2, `Start()` Stage2 mengganti checkpoint Stage1 dan mengubah pause `timeScale=0` menjadi1.
3. Puzzle Stage2 dipanggil dengan urutanII→I→III dan Iron Sword benar-benar diberikan melalui method gameplay. Restart Stage1 menghapus Iron Sword dari inventory, tetapi Stage2 `SwordCollected=true` dan `PuzzleSolved=true`. Hadiah tidak dapat diambil kembali lewat logika normal. Tidak ada traversal atau combat yang diklaim oleh method-call fixture ini.
4. Ledger resident Stage2 yang ditandai defeated untuk mengisolasi event reset ikut dibersihkan oleh restart Stage1. Ini uji subscription, bukan kill combat.
5. Setelah trigger checkpoint lain dinonaktifkan agar tidak mengambil alih fixture, unload Stage2 menghilangkan referensi active checkpoint yang dimilikinya.

**Gate A tidak lulus.** Blocker kritisnya adalah tidak adanya lifecycle regional dan transaksi restart/state yang konsisten untuk persistent player + backtracking + unload. Mengubah load mode saja menyebabkan state corruption. Temuan ini tidak membuktikan Unity/additive mustahil; penyelesaian membutuhkan adaptasi eksplisit dan pembuktian baru sebelum GateB. Sesuai instruksi stop pada blocker kritis, implementasi koridor dihentikan.

### Riwayat hasil, termasuk kegagalan

| Run | Exit aktual | Hasil |
|---|---:|---|
| gate-a-probe | 1 | Script probe memakai GetInstanceID yang dilarang Unity6000.6; diperbaiki ke GetEntityId. |
| gate-a-probe-v2 | -1073741819 | Native crash saat aktivasi root setelah rebinding SerializedObject pada inactive runtime; penyebab native belum dipastikan. Rebinding probe diganti field reflection. |
| gate-a-probe-v3 | 1 | Blocker preload/reward sudah tereproduksi; assertion checkpoint gagal karena trigger Stage1 dapat mengambil kembali checkpoint selama fixture unload. |
| gate-a-probe-v4 | 0 | Seluruh assertion reproduksi blocker terpenuhi setelah isolasi trigger. **Bukan integrated success.** |

Logv4 juga memuat `ArgumentOutOfRangeException` pada `UnityEditor.Search.SearchDatabase` ketika indexing startup. Karena itu run ini tidak diklaim bebas error Editor. Exception tersebut bukan trace gameplay; assertion state spesifik tetap direkam. Semua log historis dipertahankan.

## 4. Rancangan spasial awal — belum diterapkan

Rencana berikut dicatat sebelum perpindahan geometry. Ini kandidat translation-only, bukan layout final yang telah diuji collision/art/camera. Pintu ujung scene asli harus dibuka hanya pada derived scenes; original tetap rollback.

| Region | Offset root (X,Y,Z) | Entry world | Exit/ujung utama world | Gate / checkpoint / encounter utama world |
|---|---|---|---|---|
| Forsaken Gate | (0,0,0) | (0,0,0) | (0,0,58) | Gate(0,0,46); key(28,0,42); CP(0,0,0)/(4,0,28) |
| Drowned Halls | (0,-4,84) | (0,-4,84) | (12,-4,164) | Gate(12,-4,150); lever X8/12/16,Z144; CP(12,-4,134) |
| Forgotten Archive | (12,-6,190) | (12,-6,190) | (12,-6,286) | Gate(12,-6,272); symbol X8/12/16,Z266; CP(12,-6,260) |
| Broken Sanctum | (12,-8,312) | (12,-8,312) | (12,-8,368) | Arena localZ23–42→worldZ335–354; boss(12,-8,346); CP(12,-8,332) |
| Heart of the Hollow | (12,-14,398) | (12,-14,398) | Final choice worldZ448 | Arena worldZ421–440; boss(12,-14,432); CP(12,-14,418); choicesX9/15 |

```text
Forsaken Gate — key/storage branch — gate
  Z58 ── A: fortress/drainage descent, 26m / -4m ── Z84
Drowned Halls — reservoir / II→I→III — gate
  Z164 ─ B: wet masonry/archive, 26m / -2m ── Z190
Forgotten Archive — fragments / symbols — gate
  Z286 ─ C: monumental ceremonial passage, 26m / -2m ── Z312
Broken Sanctum — Warden / Guardian Blade — exit prerequisite
  Z368 ─ D: corrupted core descent, 30m / -6m ── Z398
Heart of the Hollow — final encounter — deliberate Seal / Release
```

- Koridor direncanakan clear width4m, ramp kontinu dengan landing, side wall/structural framing, lantai overlap pada seam dan guard collision; slope kandidat sekitar4.4–11.3°. Harus diuji CharacterController/NavMesh, bukan diasumsikan aman.
- Kandidat preload sebelum throat exit, activation siap sebelum seam masuk; hysteresis entry/exit dan pin checkpoint/projectile/encounter. Batas unloading belum dapat disahkan tanpa persistence.
- Cabang opsional: alcove pompa rusakA, ruang baca pengarsipB, memorial WardenC, observasi sealD. Cabang buntu/loop hanya dalam satu sisi gate; tidak memberikan reward gameplay baru atau bypass. Belum dibangun.
- Serial world-space yang harus ditransformasikan: resident.position, arenaBoundary, patrol home/maximumZ, boss arenaMin/Max, enemy/boss spawn sebelum Awake, NavMesh data registration. PatrolOffset adalah delta, bukan posisi absolut. Menambahkan offset pada semua Vector3 tanpa klasifikasi tidak aman.

## 5. Arsitektur kandidat dan pekerjaan penghilang blocker

**Belum diadopsi sebagai runtime produksi.** Persistent bootstrap seharusnya memiliki Ethan, input, kamera, HUD, inventory/memory, checkpoint handle dan registry state. Derived regions memiliki geometry, lokal lighting/effects, puzzle/interaction/enemy/boss, dan navigation. Tidak ada globals duplikat.

- Pisahkan `Loaded/Bound/Entered/Active/Quiescent/Unloaded`. Preload tidak boleh mengubah player, pause, checkpoint, snapshot arrival, maupun completion UI. Bind semua referensi sebelum Awake/OnEnable yang bergantung pada player.
- Completion1–4 perlu menjadi flag progres tanpa modal pause; dunia tetap berjalan. Stage5 choice/confirmation/ending harus tetap mempertahankan release-before-confirm.
- Restart harus atomik. Kebijakan legacy arrival snapshot tidak dapat diterapkan secara lokal setelah backtracking tanpa menangani progress/reward region lain. **Belum dipilih kebijakan baru secara diam-diam**: reset dunia ke snapshot konsisten versus restart encounter lokal dengan state global dipertahankan memiliki semantik berbeda. Ini perlu keputusan yang eksplisit lalu acceptance test sebelum migrasi.
- Scoped event subscriptions per region; stable ID untuk musuh/reward/checkpoint; capture/restore gate/puzzle/boss/death ledger. Hindari memperkenalkan disk-save baru bila runtime session state memadai.
- Checkpoint harus mem-pin scene atau menyimpan region+pose dan memuat ulang sebelum respawn. Death teleport ke checkpoint diperbolehkan; crossing antarregion tetap wajib berjalan fisik.
- Instantiate projectile dengan ownership eksplisit; unload hanya setelah encounter/proyektil aman. Gunakan preload coalescing untuk mencegah aktivasi/spawn ganda.
- Navigation: source bake memakai radius0.5, height1.8, climb0.15, voxel0.05 dan gate carving. Reuse data dengan offset registration memerlukan seam/link tervalidasi; alternatif bake derived geometry. Original data tetap utuh. Region-local AI harus punya batas encounter nyata dan test aggro/lunge/projectile; belum terbukti.
- Lighting: satu directional owner + ambient blending; point lights/emitters regional mengikuti visibility. Tidak ada Volume existing; jangan menambah postprocess untuk menutupi masalah streaming.
- Kamera tetap offset(-10,12,-10),Euler(40,45,0), tanpa snap saat crossing; cutaway kandidat regional memakai satu actor registry agar tidak mengulang global scan.

## 6. Status gate, kampanye, dan backtracking

| Gate | Status |
|---|---|
| A | Audit/baseline/isolated ownership probe dilakukan; safety **BLOCKED** oleh hasil di atas. |
| B — koneksiA | Tidak dimulai. |
| C — koneksiB | Tidak dimulai. |
| D — koneksiC | Tidak dimulai. |
| E — koneksiD | Tidak dimulai. |
| F — integrated | Tidak dimulai; marker integrated tidak diterbitkan. |

Tidak ada full campaign baru, reverse/repeated crossing, boundary death, later-region restart yang lulus, combat/parry/dodge/equipment/memory integration baru, atau kedua ending dalam satu world. Test lama13A.1/12C.6 tidak dipakai menggantikan bukti ini. Tidak ada assertion regresi yang dilemahkan atau diubah.

## 7. Performance dan bukti visual

Probe mencatat3loaded scenes/2region dengan sebagian sistem Stage2 dimatikan; ini tidak representatif untuk game terhubung. Logv4 mencatat total operasi load turunan Stage2 sekitar307.987ms di Editor; **bukan pengukuran frame stall**, loading allocation atau latency target build. RAM/GC allocations/draw calls/active particles/enemy peak belum diprofilkan dalam world produksi. Count lighting/particles pada tabel adalah inventaris serialized, bukan active budget.

Tidak ada klaim60FPS, no-stall, kelayakan memuat lima region permanen, ataupun hasil RTX4050 1080p. Tidak ada capture traversal/corridor karena koridor belum dibangun. Gambar baseline lama tidak dilabel ulang sebagai bukti seamless. `live-scenes.tsv` dan peta rancangan mendokumentasikan audit, bukan bukti visual acceptance.

## 8. File dan evidence

Proyek utama hanya menerima laporan ini, update `DEVELOPMENT_PROGRESS.md`, `.planning/STATE.md`, `Docs/EXPO_PRESENTATION_ROADMAP.md`, serta `Docs/Evidence/Phase14/`. Runtime/editor produksi, Build Settings, original scenes, NavMesh, prefab, external downloads tidak diubah.

Evidence publik: baseline/prior results, manifest project/external, scene/component/reference inventory, source dependency inventory, empat run log+exit JSON, feasibility observations, salinan source probe dan runner, integrity manifest. Raw workspace/backup tetap di `D:/HollowOneWorld14/`.

## 9. Manual acceptance yang masih diperlukan setelah blocker diselesaikan

- [ ] Keputusan restart yang konsisten; no-lost-item/no-duplicate-EXP/no-respawn-defeated-boss pada backtracking/reload.
- [ ] GateA positif: background preload tidak mengubah input/pause/checkpoint/state; satu player/camera/listener/UI.
- [ ] GateB→E berurutan: berjalan nyata tiap koridor, berbalik dan crossing berulang, destination siap tanpa pop-in/stall.
- [ ] Geometry/floor/seam/ramp/clearance/cutaway/camera, terutama foreground wall/pilar dan arena.
- [ ] Gate kunci, II→I→III, symbols, Warden+reward, final encounter tidak bisa dibypass.
- [ ] Death dekat boundary dan checkpoint regional yang sempat unload, restart region lanjut, ledger musuh/reward.
- [ ] Seluruh34placements/13types, aggro/patrol/lunge/projectiles/NavMesh seams, combat/parry/dodge/equipment/memory.
- [ ] Full campaign tanpa StageTravel Single; Seal dan Release tetap eksklusif/deliberate.
- [ ] Capture overview/five regions/four corridors/crossing/backtracking/combat/arena dan runtime trace.
- [ ] Profiling Windows1920×1080 RTX4050/16GB: frame-time/loading stalls, RAM/allocations, scenes, draw calls, lights, particles, enemies; DS4 fisik dan penerimaan artistik.

**Berhenti pada Phase14 GateA. Tidak memulai fase berikutnya.**
