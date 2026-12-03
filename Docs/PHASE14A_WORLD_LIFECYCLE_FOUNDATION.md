# Phase 14A — World Lifecycle & Persistent State Foundation

**Gate A1–A6 lulus untuk prototype lifecycle dua region. STOP setelah14A. Gate B belum dimulai.**

Tanggal laporan28Oktober2026. Unity6000.6.4f1/URP17.6.0, proyek `D:/the hollow`. Hasil ini membuktikan fondasi session-state dalam fixture additive terisolasi; bukan full connected world, traversal koridor, atau lima production regions yang sudah dimigrasi.

## Audit, baseline dan rollback

Laporan/evidence Phase14, empat exit probe dan failure log, progress/state/Expo roadmap serta source StageTravel, Stage01–05, respawn/checkpoint, RPG/Memory/Energy, population/patrol, HUD/interactions, enemy/boss/reward/projectile dan navigation diperiksa. Test harness Stage01 dan integrated Parry/ConnectedWorld dipakai tanpa melemahkan assertion lama. Marker negatif `HOLLOW_ONE_WORLD_14_BLOCKERS_REPRODUCED` tetap hanya bukti masalah lama.

Sebelum edit runtime,335file runtime/scene/prefab/NavMesh cocok terhadap final Phase14. Snapshot proses menemukan satu CLI OpenCode+service, tanpa Unity Editor/agen coding kedua. Snapshot diulang setelah interupsi. Tidak ada Git repository/commit. Pemeriksaan proses bukan pemantauan semua writer secara kontinu.

Baseline2522file tercatat pada `Docs/Evidence/Phase14A/baseline.json`. Rollback lokal **204file/678.795byte** di `rollback-source.zip`, diverifikasi byte setelah kompresi. Arsip mencakup semua source yang boleh berubah, dokumen teks, konfigurasi dan csproj; binary assets serta scene original adalah immutable dan diperiksa hash. Ini menghemat ruang dibanding menyalin proyek atau evidence lama. Backup Phase14 historis tetap tersedia; external downloads tidak diubah.

Recovery: tutup Unity; baca `preservation.json`; restore hanya modified file yang diperlukan dari ZIP, jangan overwrite pekerjaan baru. Tambahan14A tercatat terpisah dan dapat dinonaktifkan/dipindahkan secara selektif. Tidak ada penghapusan otomatis atau restore seluruh backup lama. Regresi/documentation lama tetap ada.

## Root cause dan perubahan

| Blocker | Penyelesaian14A |
|---|---|
| A — Start dianggap arrival | Typed ConfigureWorld pada Stage01/02 sebelum activation; Stage02.Start hanya validasi sequence kemudian return dalam world-mode. Tidak Consume StageTravel atau mengubah player. |
| B — restart player-only | WorldSession menyimpan snapshot pemain dan semua state loaded/unloaded saat checkpoint commit; Restart memulihkan satu timeline. RestartStage pada world-bound Stage01/02 meneruskan ke session. |
| C — global restart subscriptions | Legacy population memilih tepat satu IStageStatus dalam scene sendiri; world population subscribe hanya WorldRegion.Restored, dengan unsubscribe OnDisable. |
| D — checkpoint component lifetime | Handle region ID+checkpoint ID; registry resolver; checkpoint region dipin. Respawn menolak bila region/checkpoint/ground belum siap. |
| E — state hilang/identity sementara | RegionState tersimpan di session di luar scene; stable IDs untuk puzzle/gate/reward/resident/actor/boss/checkpoint. RPG world reward ledger menyimpan region/actor ID dalam snapshot. |
| F — koordinat/NavMesh | Diisolasi. Prototype scene sederhana pada koordinat asal tanpa registered regional NavMesh; tidak mengubah data/bake/production layout. Pekerjaan spasial masih Gate B. |

## Ownership dan batas kompatibilitas

`WorldSession` adalah satu owner global dengan duplicate guard. Dalam fixture, Ethan existing, kamera existing dan Stage01HUD dipindahkan ke scene ownership; scene legacy sumber kemudian di-unload setelah binding region pertama. Identitas player tetap sama. Satu PlayerInput, AudioListener, gameplay camera, HUD dan session diverifikasi runtime.

`Assets/_Project/World14APrototype/Region1.unity` dan `Region2.unity` adalah fixture inactive tersendiri, bukan scene production yang dipindahkan. Runtime binding memakai API typed pada Stage01/02, population, HUD, interaction, reward, memory dan energy. Tidak memakai SerializedObject rebinding atau reflection reference traversal. Reflection test hanya memasang/membaca sentinel private `StageTravel.pending` untuk membuktikan Consume tidak terpanggil.

Prototype memakai gameplay Stage01/02 yang sama, IronSword asset asli, Ethan dan UI existing. Geometry dua region sengaja bertumpuk; pengujian entry memanggil boundary API, bukan berjalan melalui koridor. Enemy authored fixture memakai Health+EnemyExperienceReward; resident ledger ditandai langsung untuk isolasi lifecycle. Boss persistence probe memakai LastWarden disabled untuk mengisolasi NavMesh/encounter, dengan actual Health damage, stable EXP reward dan restore FSM Dead. Ini bukan acceptance combat boss additive atau AI berjalan di dua region.

Adapter WorldRegion secara eksplisit menerima hanya Stage01/Stage02. Stage03–05 tetap legacy, termasuk arrival/ending semantics; tidak boleh dimuat sebagai world regions tanpa adapter tambahan. Core combat/animation/timing/damage tidak diubah. LastWarden/EnemyBrain mendapat API restore tambahan; jalur legacy normal tetap sama. StageTravel Single-load dan snapshot arrival legacy tetap tersedia.

## Kontrak lifecycle

| State/operasi | Kontrak |
|---|---|
| LOADED | Scene tersedia; root dikonfigurasi typed sebelum Awake/OnEnable. State reload diterapkan setelah activation komponen. Gameplay tidak boleh progress. Tidak berarti arrival. |
| ACTIVE | Region diizinkan menjadi kandidat gameplay. CanPlay masih memerlukan current region dan transaksi tidak berjalan. |
| ENTERED | Explicit crossing callback `Enter()` pada region yang aktif/terdaftar; update HUD/interactions, Visited=true. Tidak mengganti checkpoint, reset inventory/HP/energy, atau konsumsi arrival. |
| REENTERED | Visited sudah true; bind current context saja. Tidak mengulang first-entry reward atau arrival snapshot. |
| Deactivate | Menonaktifkan izin regional gameplay; diperlukan sebelum unload. Bukan unload dan tidak menghapus state. |
| UNLOADED | Capture state, terbitkan unload async, hapus registry loaded dan tahan ID selama unload berlangsung. Scene yang sudah unloading tidak bisa activated/registered lagi. |

Entry bukan teleporter: API tidak memindahkan Ethan. Fixture menggunakan pemanggilan API untuk mewakili crossing; trigger boundary fisik dibangun/diuji saat Gate B. FirstEntries/Reentries merupakan counter diagnostic runtime; Visited adalah state sesi yang dipersist.

Unload ditolak untuk current region, active-checkpoint region, gameplay-active region, transaksi berjalan, enemy engaged/nonidle atau proyektil milik scene. Commit/restart ditolak ketika ada unload pending. Coalescing load otomatis dan player-facing bootstrap launcher belum termasuk prototype; harness memakai Editor additive scene loader. Build Settings produksi tidak diubah.

## Snapshot checkpoint dan restart

Checkpoint diregister dengan pasangan stabil `(forsaken|drowned, entry|return)`. Commit hanya dari current playable region, pemain hidup dan ground collider pada scene tujuan. Trigger pada checkpoint yang sama tidak diam-diam memperbarui timeline; pindah checkpoint melakukan commit baru.

Snapshot mencakup:
- Inventory slot/quantity/equipment, level/EXP, ledger stable world EXP, Memory Echo beserta derived abilities/flags, HP melalui PlayerStageSnapshot.
- EchoEnergy dan cooldown tersisa sebagai state world tambahan.
- Semua regional state yang loaded maupun sebelumnya unloaded: Visited, objective/puzzle/attempts/completion, gate, key/reward, resident defeated, authored enemy defeated, boss defeated dan registry checkpoint.

Restart world mengembalikan **semua progress ke checkpoint terakhir**, termasuk perubahan region lain setelah commit. Jadi reset region lain hanya terjadi jika timeline checkpoint mengharuskannya; bukan efek subscription silang. Region yang baru ditemukan setelah commit kembali ke state awal.

Restore berlangsung sinkron tanpa yield, gameplay pause sementara dan CharacterController disabled. Regional flags/gate/ledger dipulihkan, kemudian player snapshot/energy, pose checkpoint, interaction/HUD dan kamera. Event Health/Memory ditunda sampai pemain dan region sudah konsisten; regional Restored dipublikasikan sesudah transaksi. CanPlay false selama restore mencegah reward/progress reentrant. Bukan database transaction atau disk-save; kegagalan komponen yang dihapus paksa di luar kontrak loader tidak diperlakukan sebagai recovery savegame.

IronSword diuji dua arah:
1. Commit sebelum puzzle/reward → solve+collect → restart melalui Stage01 → sword=0, collected=false, puzzle=false, gate kembali konsisten; dapat diperoleh lagi.
2. Commit setelah reward → restart melalui Stage01 → sword=1, collected=true, puzzle=true; tidak dapat diduplikasi.

Stable EXP ledger tersimpan dalam PlayerRpg.SessionSnapshot; reload menghasilkan Health instance baru tetapi ID `drowned/authored.guard` dan `drowned/boss.probe` tetap sama. Restore boss/actor tidak memancarkan ulang OnDied/reward.

## Checkpoint dan ground safety

PlayerRespawn world-mode tidak menyimpan checkpoint scene sebagai otoritas; ActiveCheckpoint resolve dari session handle. Region checkpoint tidak boleh di-unload oleh WorldSession.Unload. Sebelum respawn: region loaded, checkpoint resolve, raycast ground milik scene tujuan, lalu restore pemain dan snap kamera. Missing ground membuat operasi return false tanpa initial-spawn fallback. Death/Respawn juga melewati transaksi checkpoint yang sama; legacy death semantics tetap jalur lama.

Pinning adalah solusi14A yang dipilih; **belum ada demand-load checkpoint region yang sudah di-unload**. Direct SceneManager.Unload di luar coordinator melanggar kontrak. Registry stabil tidak berarti Unity object kebal terhadap penghancuran paksa.

## Hasil tes aktual

Semua log dan exit JSON ada pada `Docs/Evidence/Phase14A/`.

| Run | Exit aktual | Hasil |
|---|---:|---|
| positive-01 | 0 | A1–A5 awal |
| positive-02 | 0 | Tambah deferred observer, death/respawn dan restart saat region lain unloaded |
| positive-03 | 0 | Setelah API actor/boss persistence |
| positive-final | 1 | Fixture boss masih invulnerable setelah reset; assertion defeated gagal |
| positive-final-02 | 0 | Fixture menghapus invulnerability sebelum simulasi damage; semua A1–A5 termasuk boss/EXP pass |
| legacy-integrated | 0 | Parry13A.1 + seluruh integrated baseline inherited |
| legacy-SetupPlayModeCheck | 0 | Input/pipeline/PlayMode |
| legacy-PlayerMovementChecks | 0 | Movement |
| legacy-DungeonPrototypeChecks | 0 | Dungeon/navigation baseline |
| legacy-CombatChecks | 0 | Combat/dodge |
| legacy-EnemyParryChecks | 0 | Enemy/parry |

Integrated memakai source runtime final yang sama dengan positive-final-02; setelah integrated hanya fixture test diperluas. Integrated menjalankan empat campaign legacy,16handoff,Seal2×/Release2×,RPG/Memory/puzzle/boss/population/weapon/combo/animation/atmosphere. Assertion existing tidak dilemahkan. Capture baru diarahkan dengan `-hollow14A` agar evidence lama tidak tertimpa.

Gate positif membuktikan pause/timeScale,HP/potion/IronSword,Energy,input suppression,invulnerability,pose,checkpoint dan pending arrival snapshot tetap pada preload; single ownership; duplicate region rejection; subscription disable/re-enable/reload; IronSword kedua timeline; deferred observer consistency; checkpoint pinning; missing-ground rejection; actual unload/reload dua kali; no duplicate item/EXP; resident/actor/boss defeat; death saat region lain unloaded; re-entry tanpa first-entry ulang.

Run awal compile memuat warning CS0618 existing `EnemyVisualChecks` terkait obsolete FindObjectsSortMode. Tidak ada compiler error/runtime exception pada final positive dan enam legacy logs. Failure fixture dipertahankan, tidak ditimpa. `verify.py` memeriksa exit/marker/error logs dan preservation sebelum menerbitkan `HOLLOW_ONE_WORLD_14A_FOUNDATION_OK` dalam acceptance artifact; marker bukan dikeluarkan lebih awal oleh positive fixture.

## Preservasi

`preservation.json` berisi modified/added/deleted, comparison protected files, lima production scene, existing GUID/gameplay YAML changes,5347external hashes dan hasil wajib. Semua original scene/meta/prefab/NavMesh/ScriptableObject/Packages/ProjectSettings byte-identik. Tidak ada file baseline dihapus. Binary assets serta damage/parry configuration tidak berubah. Dua csproj diregenerasi Unity. Source final diikat ke `verified-source-hashes.json`.

Modifikasi source terbatas pada lifecycle binding Stage01/02, population owner/events, checkpoint routing, session EXP IDs, world-state restore actor/boss/Health/Memory/Energy, UI/interactions serta evidence routing. Tambahan: WorldSession/WorldRegion/RegionState, dua partial stage binding, positive checker, dua fixture scenes, laporan/evidence/rollback.

## Gate B readiness dan batas tersisa

**Gate A foundation lulus pada scope dua region terisolasi. Gate B dapat dimulai sebagai pekerjaan berikutnya dengan otorisasi baru**, memakai fondasi ini dan gate spasial tersendiri. Tidak ada koridor/relokasi produksi dalam14A.

Gate B wajib mengikat full scene-derived gameplay ke API typed, menambahkan actual crossing triggers/loader ownership, memindahkan coordinate-dependent spawn/patrol/arena, memastikan NavMesh transform/seam/ground, serta gating environment/AI/interaction/lighting per active region. WorldRegion lifecycle saat ini mengatur progress/population; belum merupakan aktivasi seluruh render/collider/AI production scenes. Idle/defeated state restore bukan snapshot mid-attack. Boss Stage04 gate+GuardianBlade dan Stage05 choice/ending masih butuh adapter penuh ketika region tersebut dimigrasi.

Tidak ada pembuktian walking connection, natural additive combat, five-region streaming, no-stall/60FPS, build Windows baru, DS4 fisik atau artistik. Kelima scene legacy tetap playable melalui campaign existing yang lolos regresi. **STOP Phase14A; tidak memulai14B/GateB otomatis.**
