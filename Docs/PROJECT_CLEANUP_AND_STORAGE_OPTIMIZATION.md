# Project Cleanup and Storage Optimization

**Selesai 27 Oktober2026: targeted cache cleanup, audit aset dan regresi otomatis lulus. Berhenti setelah cleanup.**

## Otorisasi dan kondisi awal

Proyek `D:/the hollow`, Unity6000.6.4f1/URP17.6.0. Progress/state/Expo roadmap, laporan12C dan14 serta kebijakan cleanup dibaca. Phase14 **BLOCKED GateA**, tidak sedang dikerjakan; semua sistem legacy/migrasi dipertahankan. Git status menghasilkan exit128 karena bukan repository. Snapshot proses menemukan Unity Hub/licensing, satu CLI OpenCode+service dan layanan9router, tanpa Unity Editor/agen coding kedua yang terlihat. Pemeriksaan diulang sebelum setiap batch penghapusan. Ini snapshot proses, bukan pemantauan absolut semua writer.

Pengguna kemudian secara eksplisit meminta **tidak membuat pencadangan luar proyek karena ruang terbatas**. Tidak dibuat backup/salinan proyek baru. Penghapusan dibatasi cache yang bisa diregenerasi; pemulihan adalah rebuild cache dari source yang tetap utuh. Backup lama, source download eksternal dan workspace audit Phase14 tidak disentuh. `D:/HollowCleanup20261027` hanya berisi skrip dan inventaris kecil yang dibuat sebelum/saat audit, bukan backup konten proyek; tidak dilakukan penghapusan di luar proyek.

## Baseline dan pengukuran

Inventaris awal mencakup **20.532 file**, full path, byte size, mtime, SHA-256 dan klasifikasi (`inventory-before.json`). Ukuran merupakan jumlah panjang file/logical bytes, bukan allocation-unit NTFS atau free-space seluruh drive.

| Metrik | Hasil |
|---|---:|
| Proyek sebelum cleanup | **1.785.841.785 byte (1,786 GB desimal)** |
| Proyek akhir | **sekitar1,752 GB**; exact bytes di `storage-final.json` |
| Penghematan bersih | **sekitar33,4 MB**; sudah memperhitungkan evidence baru dan cache yang diregenerasi |
| File baseline yang dihapus dan tetap tidak ada | **2.423 file / 173.282.484 byte** |
| Operasi delete kedua batch | 3.538; sebagian path dihapus kembali setelah Unity meregenerasinya |
| Gross byte dieviksikan kedua batch | 294.487.435 byte; **bukan** penghematan bersih karena ada regenerasi |
| Test artifact lama dihapus | 0 |
| Duplikat source/evidence dihapus | 0 |
| Pengurangan source game | 0; bertambah audit/tooling kecil |
| Pengurangan ukuran Windows build | Tidak diukur; tidak membangun executable baru |
| Pengurangan runtime RAM | Tidak diukur; tidak ada klaim RAM/FPS |

Library awal1.174.864.633byte; akhir sekitar1.001.756.558byte. Docs awal454.621.933byte; bertambah sekitar139,7MB karena integrated suite menghasilkan capture dan inventaris baru yang dipertahankan. Selisih ini menjelaskan mengapa penghematan net jauh lebih kecil dari cache awal yang dihapus.

## Yang benar-benar dihapus

Daftar per-file lengkap dengan hash, ukuran, klasifikasi, alasan dan recovery dicatat **sebelum unlink** dalam `deletion-manifest.json` dan `final-eviction-manifest.json`. Tidak ada recursive directory delete; hanya path file terinventaris, hash diverifikasi dan containment proyek dicek.

1. `Library/Bee/artifacts/`: output compiler yang dapat dibuat ulang.
2. `Library/BurstCache/JIT/`: native JIT generated code/cache.
3. `Library/ShaderCache/`: cache kompilasi shader.
4. Batch akhir menambahkan graph/input/cache build Bee: `.dag*`, `*-inputdata.json`, `tundra.digestcache`, `TundraBuildState.state`/`.map`. Ini state build generated, bukan source atau test report.

Bee diagnostic trace/log, `Logs/`, semua nama README/license/attribution/notice/copying, PackageCache, DataStore, database impor, ScriptAssemblies, Search, Editor state, UserSettings dan build profiles dipertahankan. `Temp/`, `Obj/`, `Build/`, `Builds/`, `TestResults/` tidak ada pada baseline. Tidak menghapus keseluruhan Library.

Batch awal: **2.413file/133.687.725byte**; kemudian Unity dibuka dan seluruh validasi dijalankan. Batch akhir setelah Unity ditutup: **1.125file/160.799.710byte**, termasuk cache yang diregenerasi. Setelah eviksi akhir tidak ada peluncuran Unity tambahan agar cache tidak langsung tumbuh lagi. Validasi runtime membuktikan source dan kemampuan regenerasi sesudah batch awal; kondisi cache kosong akhir tidak diklaim sudah dijalankan ulang.

## Audit aset dan dependensi

`ProjectCleanupChecks.Audit` menggunakan AssetDatabase.GetAllAssetPaths/GetDependencies/LoadAllAssetsAtPath, membuka seluruh10scene dan memeriksa67prefab; **433asset, 0 issue**. Pemeriksaan mencakup missing scripts/materials/prefab sources/shaders dan build scene existence. Dependency graph seluruh aset berada di `asset-dependencies.tsv`. Scene tidak disimpan ulang oleh audit.

Semua lima campaign scene aktif dalam EditorBuildSettings; SetupDiagnostics tetap ada dan disabled. Meta GUID pada project/package metadata dipindai dan referensi GUID pada serialized scene/prefab/material/asset/controller/animation diperiksa: **0 unresolved** (`guid-audit.json`). Unity built-in GUID dipisahkan dari GUID disk. Ini bukan bukti setiap string runtime resolve; karena itu tidak ada aset yang dihapus atas reachability saja.

Source scan mencatat AssetDatabase/string paths, SceneManager, Shader.Find/GetType/reflection dan API dynamic-load pada `dynamic-reference-audit.tsv`. Manifest package tidak memakai Addressables; scene/travel/editor tooling memakai explicit paths. Resources/StreamingAssets/dynamic mechanisms tidak dijadikan alasan otomatis untuk menghapus aset. Semua asset source tetap disimpan, termasuk URP settings/volume, models/textures/materials/animations/controllers/NavMesh/ScriptableObjects/input dan fallback.

## Tes, prototipe dan duplikat

| Kategori | Keputusan |
|---|---|
| A — development tests | Pertahankan SetupDiagnostics, PlayerMovementTest, DungeonPrototype, CombatTest, EnemyCombatTest, generator/checker dan test prefab. Source menunjukkan referensi nyata oleh lima suite dan regenerasi. |
| B — documentation evidence | Pertahankan seluruh Docs/.planning/README, laporan/log/capture/manifes lama, lisensi/attribution/provenance; termasuk failure Phase14. |
| C — obsolete/generated reproducible | Hanya cache compiler/JIT/shader di atas yang dihapus. |
| D — uncertain | Log historis, package source, editor state, unreferenced-by-build assets dan semua legacy/migrasi yang belum selesai dipertahankan. |

SHA-256 menemukan **543 grup duplicate nonempty** pada inventaris seluruh proyek, termasuk generated/package/evidence. `duplicates.json` mencatat path dan ukuran. Tidak ada deduplikasi asset/meta: konten identik dapat memiliki GUID dan pemakaian berbeda; screenshot identik juga bisa merupakan evidence milestone yang berbeda.

## Validasi aktual

Semua dijalankan di proyek utama setelah cleanup awal, menggunakan Unity grafis batchmode dan exit process aktual:

| Run | Exit | Hasil |
|---|---:|---|
| AssetDatabase audit/import/compile | 0 | `HOLLOW_CLEANUP_ASSET_AUDIT_OK`,0issues |
| ParryAnimationChecks.RunIntegrated | 0 | Parry13A.1,12C.2–12C.6,animation/humanoid/combo/weapon,RPG/Memory,puzzles,Stage01–05/CoreAcceptance lulus |
| SetupPlayModeCheck | 0 | Input/pipeline/scene dan PlayMode |
| PlayerMovementChecks | 0 | Movement |
| DungeonPrototypeChecks | 0 | Dungeon/collision/navigation regression |
| CombatChecks | 0 | Combat/dodge |
| EnemyParryChecks | 0 | EnemyAI/parry |

Integrated menjalankan4campaign/16legacy handoffs,Seal2×/Release2×,275EXP; checkpoint/restart,enemy visuals/population,environment/atmosphere,player animation dan equipment/memory ikut diperiksa. Semua assertion existing dipertahankan. Hasil12C.6 adalah sistem legacy Single-scene/fade, **bukan Phase14 seamless**. Blocker14 tetap unresolved; tidak menerbitkan marker sukses14.

Tidak membangun/menjalankan Windows executable baru, tidak menguji DS4 fisik, tidak melakukan profiling RAM/FPS atau manual artistik. Capture fixture bukan natural playthrough.

## Perubahan non-cache

- Tambah `Assets/_Project/Editor/ProjectCleanupChecks.cs`+meta: read-only asset audit untuk cleanup berikutnya.
- `ParryAnimationChecks.cs`: opsi `-hollowCleanup` mengarahkan output ke evidence cleanup baru.
- `ComboCombatChecks.cs`: routing capture yang sama agar screenshot historis12B5A tidak ditimpa. Tidak mengubah assertion/gameplay.
- Unity meregenerasi `Assembly-CSharp-Editor.csproj` untuk memasukkan checker baru.
- Tambah laporan/evidence cleanup; prepend status progress/state tanpa memangkas isi sebelumnya.

Integrity akhir membandingkan baseline semua file source/dokumentasi; seluruh runtime,original scenes/prefabs/animation/AI/NavMesh/configuration/packages dan evidence historis tetap byte-identik. Hanya pengecualian editor/progress/state/csproj yang didokumentasikan berubah. Hasil exact ada di `integrity-final.json`.

## Direktori besar tersisa dan review manual

- `Library/PackageCache` sekitar465,65MB: required installed packages; tidak dihapus karena risiko download ulang dan tooling.
- `Library/DataStore` sekitar322,18MB: imported asset store; tidak dipangkas internal tanpa prosedur Unity yang tervalidasi.
- `Library/ArtifactDB` dan `SourceAssetDB` masing-masing67,11MB: database impor, dipertahankan.
- `Library/Search` sekitar60,87MB: dipertahankan; ada riwayat exception indexing pada audit14, tidak dijadikan target tanpa diagnosis.
- `Docs/Evidence` sekitar594MB setelah validasi: dokumentasi wajib, bukan kandidat penghapusan.
- `Assets` sekitar155,72MB: source tetap utuh, tidak ada asset terbukti tak diperlukan untuk seluruh development/regression/future migration.
- `Logs` sekitar0,11MB: nilai diagnostik belum dinyatakan obsolete, tidak worth penghapusan spekulatif.
- Backup/external downloads/workspace terisolasi di luar proyek: di luar lingkup izin penghapusan; tetap ada.

Review manual ini **bukan daftar aman dihapus**. Tidak ada pembersihan lanjutan atau fase development yang dimulai otomatis.

## Recovery

Tidak ada backup baru sesuai koreksi pengguna. Cache yang dihapus dibuat ulang saat Unity dibuka, compile/Burst warmup/shader render atau build. Reimport/compile pertama dapat lebih lambat dan storage dapat tumbuh kembali. Source, Packages/lock, ProjectSettings, original .meta dan seluruh tes tetap tersedia. Jangan restore backup lama seluruh proyek karena berisiko menimpa pekerjaan baru. Jika terjadi masalah cache, gunakan per-file manifest dan regenerasi Unity; untuk source tidak ada penghapusan yang perlu dipulihkan.
