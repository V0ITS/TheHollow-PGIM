# Phase14C — Three Physically Connected Production Regions

**Gate C1–C8 otomatis lulus. Forsaken Gate ↔ Drowned Halls ↔ Forgotten Archive terhubung fisik. Manual acceptance masih pending. STOP setelah14C.**

Unity6000.6.4f1 / URP17.6.0, proyek `D:/the hollow`. Buka **`Assets/_Project/World14C/ThreeRegions.unity`**, lalu Play. Ini prototype Editor; bukan klaim Windows build-ready, 60FPS, atau integrasi lima region.

## 1. Audit baseline, recovery dan preservasi

Delapan dokumen wajib, source lifecycle/session/Stage03, scene14B dan scene produksi Stage03 diperiksa. Audit scene live `baseline-scene-audit` exit0 mencatat bounds, checkpoints, portal, enemy authored/resident dan puzzle. Tidak ditemukan missing scripts. Acceptance14A/14B diverifikasi; **253 hash source/aset final14B cocok** sebelum edit. Pemeriksaan proses menemukan satu CLI OpenCode+service, tanpa Unity atau coding agent lain. Runner menolak bila Unity sudah berjalan.

Baseline fase mencatat **3.636 file source/configuration/documentation** dan total ukuran proyek termasuk cache **2.465.139.788byte**. Tidak dibuat folder eksternal fase, clone Unity, backup penuh atau koleksi imported assets baru. Pengujian memakai proyek aktif.

Recovery memakai mekanisme ZIP source lokal existing: versi awal `Stage03Progress.cs` dan `WorldRegion.cs` cocok byte-identik dengan `Docs/Evidence/Phase14B/rollback-source.zip`. Delta recovery **49.728byte/6file** di `Docs/Evidence/Phase14C/rollback-routing-source.zip` hanya menyimpan versi awal tiga source routing test dan tiga dokumen status yang tidak dicakup arsip lama. CRC/hash diverifikasi; tidak ada salinan penuh proyek.

Rollback selektif: tutup Unity, baca `preservation.json`, pulihkan hanya file modified yang diperlukan dari arsip terkait dan tinjau tambahan14C sebelum karantina/hapus. Jangan menimpa pekerjaan pengguna yang lebih baru. Original scenes,14A fixtures, seluruh scene/NavMesh14B, prefab, material, animation, GUID/meta, Packages dan ProjectSettings tetap byte-identik. **5.347 file external source identik**, tanpa penghapusan unrelated. Core combat/balance/parry timing tidak diubah.

## 2. Struktur dan ownership

| Scene | Peran |
|---|---|
| `World14C/ThreeRegions.unity` | Persistent Ethan/input/camera/listener/HUD/session, satu directional, kedua koridor |
| `World14B/ForsakenRegion.unity` | Region1 accepted dipakai langsung tanpa salinan |
| `World14C/DrownedThroughRegion.unity` | Turunan14B Drowned; hanya exit endcap menuju Archive dibuka dan NavMesh lokal dibake ulang |
| `World14C/ArchiveRegion.unity` | Turunan actual production Stage03; seluruh ruang/puzzle/checkpoint/props/lighting/particles/encounters dipertahankan |

Satu Ethan, gameplay camera, PlayerInput, AudioListener, HUD dan WorldSession diuji. Tiga region additive+bootstrap menghasilkan **4loaded scenes**. Roots region inactive saat load; referensi shared diikat melalui API typed sebelum activation. Referensi lokal serialized tetap; tidak memakai broad serialized-reference rebinding. `ProductionRegion` dan `FirstConnectionWorld`14B tidak diubah; adapter `ArchiveProductionRegion` dan coordinator `ThreeRegionWorld` memakai `WorldRegion`/`WorldSession` existing.

## 3. Lifecycle Archive

`Stage03Progress` menjadi partial dengan adapter `Stage03WorldBinding`. Legacy Start/arrival/StageTravel tetap berlaku bila tidak world-bound. Dalam world-mode:

- Start memvalidasi puzzle lalu return, tanpa Consume pending StageTravel, checkpoint swap, snapshot arrival, unpause, input suppression atau invulnerability.
- First-entry notification hanya pada `WorldRegion.Enter`; reentry tidak mengulang initialization. Gameplay memerlukan `CanPlay` current region.
- Completion membuka progres tanpa freeze atau legacy Single travel. Archive exit tetap dead-end produksi menuju Region4 yang belum diintegrasikan.
- Capture/restore menyimpan explored, symbol progress, solved, failed attempts, completion dan gate. Memory fragments berada pada snapshot player existing.
- World restart/respawn melalui transaksi WorldSession; puzzle visuals disegarkan lewat event lokal dan regional restore. Langganan Archive+population tepat dua; tidak ada subscription respawn legacy dalam world-mode.

Reload dengan pause aktif menguji HP, level/EXP, seluruh inventory slot/quantity, equipment, Memory IDs, Echo Energy/cooldown, input/controller enable state, checkpoint handle, invulnerability, posisi dan pending arrival sentinel tetap sama. Batas input rinci juga diuji ulang oleh positive14A; ini bukan klaim semua internal field InputSystem diprofilkan.

## 4. Koordinat, corridor dan navigation

| Bagian | Posisi |
|---|---|
| Forsaken | `(0,0,0)` — tetap |
| Drowned | `(0,-4,84)` — tetap |
| Archive root | **`(12,-6,190)`** |
| Drowned exit portal | `(12,-4,166)` |
| Archive entry portal | `(12,-6,188)` |
| Archive checkpoints | `(12,-5.95,190)` dan `(12,-5.95,260)` |
| Archive gate / exit trigger | gate `(12,-6,272)`; exit trigger sekitar `(12,-5,284)` |

Audit collider bounds Drowned: center `(4,-2.45,124)`, size `(32,4.1,84.5)`; Archive lokal center `(2,1.55,48)`, size `(28,4.1,100.5)`. Transform dipilih dari actual endcaps/bounds, bukan asumsi nama scene. Translation root memindahkan geometry, collider, trigger, authored spawn, checkpoint dan puzzle bersama; absolute resident homes ditambah offset, patrolOffset tetap delta. Awake enemy mencatat relocated home.

**The Forgotten Passage** menghubungkan portal166→188, panjang nominal22m/turun2m, floor width4,6m, overlap floor pada seam. Reuse masonry/wall low foreground, dua arch, wet drain dan bookshelf destination; collision sidewall kontinu, tanpa tambahan lights/particles atau imported collections. Kamera/cutaway reuse AtmosphereOcclusion; ambient/sun diblend antara kedua region. Screenshot/video menunjukkan bentuk aktual; finishing ramp sederhana masih memerlukan penilaian artistik.

Tiga NavMesh baru: DrownedThrough, Archive dan corridor. Bake regional dilakukan sebelum offset lalu didaftarkan dengan transform oleh EncounterNavigation existing. Koridor memiliki dua link dua-arah lebar3m: `(12,-4,164)↔(12,-4.18,168)` dan `(12,-5.82,186)↔(12,-6,190)`. Path kedua arah lengkap, support raycast tiap0,5m, authored agents dan checkpoint ground lulus. Navigation dilepas saat disable/unload; registration reload kembali valid.

Authored/resident Archive dibatasi z188–280; bukan musuh yang mengejar antarregion. Patrol home/limit tertransformasi dan actual excursion diuji; noncurrent region menghentikan path/attack/projectile. Tidak ada perubahan enemy count atau EXP rule.

## 5. Progression, puzzle, persistence dan checkpoint

- Forsaken key/gate/completion tetap diperlukan untuk koridor pertama.
- Drowned **II→I→III** membuka gate, IronSword tetap satu; completion exit162 membuka seal fisik165. Seal collision sebelum completion diuji. Backtracking tetap terbuka setelah completion; tidak ada StageTravel Single saat crossing.
- Archive tetap memerlukan tiga actual Memory pickups dan urutan **Shield→Eye→Flame**. Salah urutan mereset0/3 dan menambah failure, tanpa kehilangan fragments; gate hanya terbuka pada solusi. Restart dari checkpoint unsolved mengembalikan puzzle/gate unsolved secara atomik; fixture ini dilabel terpisah dari traversal.
- Walk mengaktifkan checkpoint Forsaken→Drowned→Archive. Death Archive meresolve stable ID/ground, memulihkan player+regional state dan kamera. Return ke dua region awal lalu reentry Archive tidak menghilangkan puzzle/reward atau mengulang first entry.
- Dua actual unload/reload Archive membuktikan state puzzle/fragments/defeat/EXP tetap; actor defeated inactive tetap diperiksa. Stable reward ledger mencegah EXP berulang saat fixture reset dan reload.
- Current region dan active-checkpoint region tidak boleh unload. Pinning existing dipakai; tidak ada demand-load checkpoint yang sudah dihancurkan secara paksa.

## 6. Combat dan batas fixture

World tiga-region menguji actual LostSkeleton, MireCrawler, ArcaneWisp, CursedSpirit dan ArcaneGuardian. Basic/Wide hit/death, projectile Wisp/Spirit, Guardian timed parry/dodge, combo tiga langkah, switching Rusty↔Iron, stable EXP/defeat serta boundary quiescence lulus. Regression14B mengulang Skeleton/Crawler/Knight/Spider parry/dodge/basic/Wide/combo dan ranged projectile. Integrated legacy mengulang weapon styles, parry13A.1, animation/puzzles serta lima-stage campaign.

Traversal memakai input Gamepad virtual, invulnerability khusus test, dan gameplay methods untuk key/lever/symbol agar keberhasilan rute tidak bergantung skill combat. Memory pickup tetap melewati actual range/LOS selection. **Bukan manual interaction acceptance.** Setelah video traversal dihentikan, state/combat fixtures boleh menempatkan player, mengisolasi AI, reset health dan memanggil damage untuk dedup; tidak dilabel sebagai perjalanan kontinu atau natural survival/balance.

## 7. Streaming dan performa terukur

Ketiga region dipreload lalu **tetap resident saat traversal biasa**. Tidak ada boundary loading screen atau reposition. `ReloadArchive` adalah operasi terkontrol yang memakai coordinator existing, menolak current/pinned/engaged/projectile dependencies. Bukan automatic distance-based streaming atau optimasi lima region.

| Metrik Editor |14B final17|14C final08|
|---|---:|---:|
| Loaded scenes |3|4|
| Active EnemyBrain, sampel akhir fixture |5|11|
| Active ParticleSystems |10|15|
| Allocated memory |459.527.136byte|475.760.227byte (~453,72MiB)|
| Reserved memory |tidak tercatat|1.273.241.600byte|
| First load |737,37ms|704,89ms|
| Drowned load |109,81ms|103,23ms|
| Archive load |—|86,95ms|
| Max observed unscaled delta saat walking |488,29ms|448,13ms|

14C allocated sesudah load1/2/3:421.283.980 /445.779.797 /460.178.169byte; penambahan saat load Archive sekitar**13,73MiB**. Ini delta allocator Editor, bukan isolated asset memory. Sampel akhir allocated naik16.233.091byte terhadap14B, tetapi fixture populations berbeda.29lights aktif (satu directional+local production lights), tanpa global Volume baru. NavMesh file baru total64.940byte on disk; native NavMesh RAM terpisah belum diukur.

Data menggunakan fixed simulation60Hz serta camera rendering/PNG/video pipe. Max unscaled delta mencakup overhead Editor/capture, bukan profiling target hardware. Tidak ada klaim60FPS, peak RAM, no-stall, Windows1920×1080 RTX4050 atau direct GPU benchmark.

## 8. Hasil aktual dan riwayat

| Run | Exit | Hasil |
|---|---:|---|
| baseline-scene-audit |0|C1 live scene audit|
| three-region-final-08 |0|C2–C7 lengkap, traversal/puzzle/state/combat/patrol/boundary|
| foundation-regression |0|14A positive|
| connection-regression |0|14B B1–B7 unchanged assertions|
| legacy-integrated |0|13A.1+inherited animation/combat/puzzle/presentation/campaign|
| legacy-SetupPlayModeCheck |0|setup/PlayMode|
| legacy-PlayerMovementChecks |0|movement/input|
| legacy-DungeonPrototypeChecks |0|dungeon/nav|
| legacy-CombatChecks |0|combat|
| legacy-EnemyParryChecks |0|enemy/parry|
| verify.py |0|C8 protected hashes, external sources, GUID uniqueness, recovery, exits/markers|

Riwayat tersimpan: derive-production exit1 karena missing namespace pada source baru;derive02 exit1 karena bookshelf path berbeda;bootstrap03 exit0 setelah path tepat, original tidak tersimpan. Runtime01 exit0 untuk coverage awal;02/03 exit1 pada fixture actor ordering/inactive lookup;04 exit0.05/06/diagnostic07 exit1 karena endpoint patrol setelah bolak-balik kembali home;08 mengukur max excursion selama interval dan exit0. Tidak ada assertion existing yang dilemahkan. Runtime produksi tidak diubah untuk mengatasi fixture failures.

Final required logs tidak memiliki C# error atau gameplay exception. Pesan licensing/startup/teardown Unity tetap berada di log; bukan klaim semua lingkungan Editor bebas diagnostic.

Marker **`HOLLOW_ONE_WORLD_14C_THREE_REGIONS_OK`** diterbitkan verifier hanya sesudah required results/preservation lulus, tersimpan di `acceptance.json`.

## 9. Bukti otomatis dan penyimpanan

Evidence: `Docs/Evidence/Phase14C/`. Final run `three-region-final-08/` berisi:

- `continuous-automated-traversal.mp4`: **145,07detik**,2176frame/15fps,640×360,5.290.596byte, encoder exit0. Kamera PlayMode aktual, sampling tiap4frame simulated60Hz; bukan realtime FPS/manual acceptance.
- `continuous-traversal.tsv`: **7.947 sampel walking**, region order persis `forsaken,drowned,archive,drowned,forsaken`; displacement tiap langkah<0,35m dan framing camera diuji. Tidak ada fixture placement pada rute ini.
- PNG start/Drowned checkpoint/Archive arrival/completion/Forsaken return serta respawn/combat berlabel fixture; PNG camera tidak menyertakan IMGUI HUD.
- `runtime-metrics.json`, video metadata, required exit JSON/log, live scene audit, baseline/preservation/cleanup/storage manifests dan verifier.

Tambahan Assets: **7source C# (58.900byte),3scene (3.159.204byte),3NavMesh assets (64.940byte)** dan14metadata (1.617byte). Daftar file/hash ada di `preservation.json`. Tidak ada mesh/texture/material/animation collections baru. Existing runtime modified hanya Stage03Progress+WorldRegion; tiga existing test files berubah routing evidence saja. Csproj diregenerasi Unity.

Snapshot rekonsiliasi setelah dokumen/status dan rollback diperbarui: proyek**2.656.202.847byte**, kenaikan**191.063.059byte (~182,21MiB)** terhadap baseline; evidence14C**187.339.786byte (~178,66MiB)** termasuk integrated regression captures/logs dan riwayat kegagalan. Pengukuran terbaru tercatat di `storage-final.json`; penulisan laporan/manifest sesudah snapshot dapat mengubah beberapa byte. Ini logical file bytes termasuk cache proyek aktif, bukan ukuran build/RAM atau free space volume.

**31.742.635byte** dibersihkan: enam video traversal percobaan yang telah digantikan final08. Final video, semua failure logs, screenshots/state diagnostics dan trace dipertahankan. Manifest per-file/hash/alasan di `temporary-cleanup.json`; exclusive-open dan process check sebelum delete. Tidak ada baseline source/evidence lama dihapus. Tidak ada output disposable tambahan yang dibuang dengan asumsi nama/umur.

## 10. Manual acceptance dan kesiapan14D

- [ ] Mainkan rute lengkap dengan input biasa tanpa fixture invulnerability/API puzzle; cek collision/clearance dan backtracking.
- [ ] Nilai visual passage, seam/arch/cutaway, foreground wall, player/enemy readability, lighting dan semua ruang Archive.
- [ ] Mainkan II→I→III, tiga fragments, Shield→Eye→Flame, salah urutan dan restart dari checkpoint sebelum/sesudah puzzle.
- [ ] Combat alami kelima tipe, parry13A.1, dodge, combo, weapon switching, projectiles dekat batas; keyboard dan DS4 fisik.
- [ ] Death boundary/Archive, reentry berulang dan checkpoint recovery melalui UI normal.
- [ ] Windows build configuration untuk prototype, profiling RTX4050/16GB1920×1080, frame-time percentiles/stalls/peak RAM/native nav/GPU. Build settings legacy belum diubah.

**14D layak secara arsitektur untuk direncanakan**, tetapi Region4 membutuhkan adapter LastWarden/boss arena, GuardianBlade reward, transform/nav dan gate tersendiri serta acceptance baru. Tidak ada klaim Region4/5 connected atau otomatis aman. **STOP setelah14C;14D tidak dimulai.**
