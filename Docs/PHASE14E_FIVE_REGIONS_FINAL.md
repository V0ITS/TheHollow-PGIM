# Phase14E — Heart of the Hollow / five connected regions

**Review 7 November 2026 — 10/10 gate otomatis PASS; `awaiting_human_verify`.** `Docs/Evidence/Phase14E/acceptance-01-acceptance.json`:19/19skenario bernama,11proses Unity/wrapper exit0,verifier agregasi exit0. Pengguna mengizinkan “Lanjut dengan manual pending”; manual14D/14E tetap belum lulus. Tidak ada blocker otomatis terbuka. STOP14E; tidak ada14F/final Windows release.

## Hasil acceptance akhir

| Suite frozen acceptance-01 | Unity exit | Wrapper exit |
|---|---:|---:|
| Five-region full | 0 | 0 |
| Heart lifecycle | 0 | 0 |
| Phase14D four-region | 0 | 0 |
| Phase14A foundation | 0 | 0 |
| Phase14B connection | 0 | 0 |
| Phase14C three-region | 0 | 0 |
| Phase15A dark UI | 0 | 0 |
| Phase15B attack/parry | 0 | 0 |
| Combat | 0 | 0 |
| Enemy parry | 0 | 0 |
| Integrated legacy Stage01–05/pose/RPG/memory/combo | 0 | 0 |

Gate1lima-region,2traversal,3ownership,4Unremembered,5dua-ending,6checkpoint/persistence,7combat,8UI,9regresi,10preservasi: **semuanya PASS otomatis**. Trace11.266baris melintasi Forsaken→Drowned→Archive→Sanctum→Heart→Sanctum→Archive→Drowned→Forsaken. Regresi14D9.155baris. Focused combat32timing rows/16recovery accepted,8extended(4buffered+4rejected),buffer100ms;active.20s/recovery.25s/cooldown1s tetap.

Orchestrator regresi awal exit1 **setelah seluruh11wrapper exit0**, karena agregator menerapkan bound.35m per-frame ke sampel lintas waypoint waits. Maksimum frame berturutan.22549m;70pasangan lintas jeda9–124frame maksimum.47106m. Verifier kini mempertahankan.35m untuk adjacent-frame, sparse samples dibatasi min(.6,.35*gap), sesuai bound trace14D. Asumsi20scenario dikoreksi menjadi exact19identity(15+4senjata).10predicate tests PASS. Amendment mempin51file asli dengan manifest digest `98ae11857c91943234a2a6acaa1ce31f32b453e908a2f5bc802da7138acc43df`; tidak ada log/test outcome/runtime yang ditimpa. Verifier akhir exit0.

## Audit dan otorisasi

- Baseline14D diverifikasi ulang sebelum perubahan runtime: 38/38 skenario,10/10 gate,10 proses Unity exit0, sumber frozen dan35hash evidence cocok. Baseline14E immutable: `Docs/Evidence/Phase14E/baseline.json`.
- Stage05 legacy memiliki The Unremembered, dua pilihan deliberate-confirm, core visual dan Memory Echo `Names Beneath the Stone`. Integrasi memakai sistem tersebut.
- Manual pending bukan manual PASS. Otorisasi eksplisit pengguna menggantikan STOP14D historis untuk pengerjaan14E saja.

## Layout terukur dan target koneksi

Audit scene nyata `geometry-01` Unity/wrapper exit0: endcap Sanctum `(12,-8,368)`, collider `(4,3.6,.5)`; entrance lokal Heart `(0,0,-2)`. Root Sanctum tetap `(12,-8,310)`.

Scene turunan tersedia: `Assets/_Project/World14E/SanctumThroughRegion.unity`, `HeartRegion.unity`, `FiveRegions.unity`. Koridor20m turun2m menghubungkan endcap Sanctum ke entrance Heart; root Heart dihitung `(12,-10,390)`. Scene produksi/World14D dipertahankan. Acceptance frozen melewati clearance/NavMesh,traversal forward/reverse,camera continuity dan seluruh fixture berikutnya. Satu Ethan,camera,AudioListener,input,HUD,WorldSession;bootstrap+5resident scenes,loadCount5 selama rute,tanpa adjacent teleport/loading screen.

## Lifecycle dan final boss

`Stage05WorldBinding`, `HeartProductionRegion`, typed dispatch `WorldRegion` dan `FiveRegionWorld` memakai satu owner set. Stage05 world-bound melewati konsumsi StageTravel, snapshot arrival dan subscription respawn lokal. Resident, boss reward identity `boss.unremembered`, memory pickup dan checkpoint memakai shared session.

The Unremembered reuse LastWarden FSM, HP280/DEF2,threshold50%,pause transisi1.5s; Memory Strike18, Hollow Sweep21, Forgotten Pulse25 non-parryable. Belum ada perubahan balance/FSM. Harness menguji encounter dan kedua fase secara terpisah dari fixture state/traversal.

## Ending dan persistence

Seal mempertahankan ingatan dunia dengan Ethan tetap menjaga segel. Release membebaskan Ethan tetapi melepaskan entitas penghapus nama/identitas. Canon tidak berubah, tidak ada morality score.

Shared checkpoint policy tetap: checkpoint **berbeda** menangkap seluruh timeline; checkpoint sama bukan autosave. Preview bukan ending tersimpan. Ending confirmed dicakup snapshot region dan disimpan saat unload/reload; restart/death mengembalikan committed checkpoint, termasuk rollback ending yang belum committed. Tidak ada disk save. Modal memakai Stage01HUD; preview/cancel/confirm/repeat/pause/restart dan completed-state restore lulus. Penting: konfirmasi ending sendiri tidak autosave, modal menghentikan gerakan. Dalam alur pemain normal, Restart mengembalikan checkpoint pre-ending; persistence ending committed diuji lewat fixture yang memakai checkpoint berbeda existing. Tidak ada klaim tombol save/continue setelah ending atau disk persistence.

## Echoes of Wisdom

`The Weight of Choice` ditunda agar fokus acceptance utama. Existing `Names Beneath the Stone` tetap dipakai; framework journal/memory dan dokumen canon tidak diubah.

## Evidence berjalan

| Proses | Unity exit | Wrapper exit | Hasil |
|---|---:|---:|---|
| geometry-01 | 0 | 0 | Kompilasi adapter awal dan audit scene berhasil; bukan acceptance gameplay |
| generate-01 | 1 | 1 | Compile error missing namespace DungeonPopulation; import diperbaiki; tidak ada scene generated |
| generate-02 | 0 | 0 | Tiga scene turunan dan tiga NavMesh dibuat; validasi referensi/ownership/read-only berhasil |
| lifecycle-01 | 1 | 1 | Initialization/geometri/Seal/Release/rollback/reload lewat; assertion akhir salah meminta commit checkpoint yang sudah aktif. Diperbaiki menggunakan existing checkpoint identity |
| five-region-01 | 1 | 1 | Route berhenti saat target waypoint berada pada collider Warden; waypoint fixture dipindah ke threshold arena, bukan mengubah collision gameplay |
| five-region-02 | 1 | 1 | Traversal5region maju/balik, Unremembered pola/parry/dodge/Echo/empat senjata/kemenangan2fase lewat; fixture persistence mewarisi reward ledger combat, diperbaiki dengan reset RPG khusus fixture |

`acceptance-01` membekukan source fingerprint `40b77f761ce74e5401e59b632b8cc48c7ea2dc318c84125c1590e6df6d2623f6`. Full14E,lifecycle dan9regresi selesai sequential; seluruh sourceFingerprint before/after identik.

Audit statis agregator saat run berlangsung menemukan jumlah assertion bernama sebenarnya19,ambang awal20. Amendment yang dijelaskan di atas menyelesaikan kesalahan ini; runtime/assertion tidak diubah selama freeze.

## Pemetaan assertion dan batas bukti

- `FiveRegionChecks.World.cs`: initialization/preload/one-owner; floor setiap0.25m pada3lajur, capsule clearance, bidirectional NavMesh, link teardown; rute nyata Gamepad maju/balik tanpa fixture placement. Warden dibunuh via state fixture di threshold arena untuk membuka rute; combat Warden nyata diuji suite14D tersendiri.
- `FiveRegionChecks.Boss.cs`: authored final-boss balance, protected approach, HUD/pause, incoming strike, pola1/2/0, parry F/L1, Pulse non-parryable, Echo damage/cost/cooldown, dodge iframe; empat senjata cancel/timer/no late damage; phase2/death reset; kemenangan basic-only kedua fase. Driver combat boleh reposition di luar trace traversal; ini bukan bukti playability oleh manusia.
- `FiveRegionChecks.Lifecycle.cs`: kedua preview/confirm dan cancel, modal/input/pause, repeated protection, uncommitted rollback dan committed restart/death, actual paused unload/reload/sentinels, stable EXP identity, final checkpoint respawn.
- `AttackParryChecks` frozen regression memverifikasi100ms buffer serta timing/animation; seluruh assertion body6suite yang dirouting cocok baseline byte-for-byte setelah hunk routing dibalik in-memory. Regresi memakai sumber14E aktual.
- Editor metrics: wall-frame intervals dipisahkan dari fixed simulation delta1/60; memory/load/light/renderer/enemy/HUD/session census. Bukan klaim FPS Windows build atau profiling GPU/UI terpisah.

Preservasi interim:5.223file identik,16perubahan allowlisted,0deletions,605GUID unik; perubahan csproj berasal dari Unity import file baru. Routing6regresi direkonstruksi in-memory dan cocok byte-hash baseline, assertion body lama tetap. External5.787entries diperiksa ulang hash-identik. GDD/PDF interim6halaman,1gambar,0blok di luar halaman; template asli identik. Semua angka interim harus diperiksa ulang sebelum acceptance akhir.

Generator,lifecycle,traversal,combat,ending,9regresi,Editor metrics dan10gate otomatis selesai. Kegagalan awal di tabel tetap disimpan sebagai riwayat, bukan hasil acceptance final.

## Manual yang tetap diperlukan

Rute lima region maju/balik, collision/camera occlusion, feel kontrol, arena kedua fase, kedua ending/readability/responsiveness, checkpoint/death/restart, lighting/audio, perangkat DS4fisik. Editor measurements bukan Windows build profiling. GDD final menunggu game selesai. STOP setelah14E; tidak ada14F atau final Windows release.

## File utama

- Runtime baru: `Scripts/Stage/Stage05WorldBinding.cs`, `Scripts/World/HeartProductionRegion.cs`, `FiveRegionWorld.cs`, `HeartNavigationLinks.cs` (semua di `Assets/_Project`).
- Runtime modifikasi: `Stage05Progress.cs`, `WorldRegion.cs`, `Stage01HUD.cs`; combat/AI balance, WorldSession dan IncomingHitResolver tidak diubah.
- Editor baru: `FiveRegionSetup.cs`, `FiveRegionChecks.cs`, `.World.cs`, `.Boss.cs`, `.Lifecycle.cs`;6routing suite existing untuk output evidence14E.
- Turunan:3scene/3NavMesh dalam `Assets/_Project/World14E`, GUID baru terpisah; production originals dipertahankan.
- Evidence: baseline,allowlist,runner,regress,verifier,freeze,actual logs/results/traces. Dokumentasi: laporan ini,STATE,DEVELOPMENT_PROGRESS,14e-EXECUTION,GDD source/PDF.

## Perbandingan performa yang tersedia

Arsip14D tidak menyimpan census performance penuh empat-region dalam `FourRegionChecks`; field load/memory coordinator ada tetapi tidak diekspor. Karena itu tidak ada persentase peningkatan/penurunan performa4→5region yang dapat dipertanggungjawabkan.

Regresi tiga-region pada acceptance14D merekam allocated469.113.497bytes,reserved1.004.740.608bytes,29lights,11active enemies; load882.80/140.00/114.59ms. Itu workload berbeda dan hanya konteks, bukan baseline setara lima-region. DarkUI14D merekam mean enabled17.86ms/disabled12.01ms dan managed allocation0 selama180frame; regresi15A pada sumber14E menyediakan pembanding workload UI yang setara. Tidak ada klaim GPU frame budget atau Windows release FPS.

Measured14E full: load per region1331.735/186.650/146.115/148.652/140.701ms; allocated after fifth481.765.264bytes,akhir486.547.046bytes,reserved1.273.241.600bytes.15.995wall-frame samples median2.3011ms,p954.0099ms pada batch fixed simulation1/60, **bukan rendered/game FPS**. Census akhir4.922renderers(4.644enabled),37lights(1shadow),9EnemyBrain aktif,2boss components,1HUD,1WorldSession;enemy count bukan peak. DarkUI14E enabled11.511ms/disabled11.028ms,managed thread bytes0/180frame. Variasi Editor/harness tidak membuktikan optimasi atau FPS release.

Preservasi setelah sinkronisasi: baseline5.239file,5.221identik,18allowlisted modifications,0deleted,605GUID unik;5.787external entries identik. Semua production scenes,World14A–D,existing metas/imported assets/license bytes dipertahankan;2csproj diperbarui otomatis Unity untuk source baru. GDD generator/flowchart/PDF merupakan perubahan dokumentasi yang diizinkan amendment. Hasil closing-check memuat hash dokumen dan PDF akhir.
