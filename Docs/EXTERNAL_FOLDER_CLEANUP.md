# External Folder Cleanup — audit dan kontrol penyimpanan

## Otorisasi dan lingkup

Instruksi awal read-only digantikan instruksi **AUTOMATIC EXTERNAL FOLDER CLEANUP**: hapus hanya file yang terbukti disposable, pertahankan seluruh source, rollback, dokumentasi, lisensi, provenance, evidence penting dan file ambigu. Target hanya sepuluh folder di bawah. Tidak ada folder pribadi lain yang menjadi target. Direktori sumber `THEHOLLOWanimation`, `THEHOLLOWmonster`, `THEHOLLOWenvironment` diperiksa read-only sebagai sumber pemulihan, tidak dihapus.

**Status: selesai.** Cleanup selektif membebaskan **2.226.386.330 byte (2,073 GiB)**. Tabel inventaris berikut mencatat keadaan sebelum penghapusan; hasil terukur ada pada bagian akhir. Satuan MiB = 1.048.576 byte; ukuran merupakan logical file bytes, bukan allocated clusters NTFS atau pengukuran perubahan free space volume.

## Inventaris awal

Total **6.969.122.221 byte = 6,491 GiB**, **67.794 file**. Tidak ditemukan junction/symlink pada target atau kegagalan pembacaan pada inventaris awal.

| Path absolut | MiB awal | File awal | Fungsi/struktur Unity | Kelas utama | Tindakan dan risiko hapus menyeluruh |
|---|---:|---:|---|---|---|
| `D:\HollowAtmosphere12C5` | 294,77 | 1.650 | Snapshot `Backup` dengan Assets/Packages/ProjectSettings; atmosphere evidence | B/C | Pertahankan; source/scene historis unik. Risiko tinggi |
| `D:\HollowAudit12B5A` | 1.025,83 | 18.721 | Proyek `UnityAudit` animasi, package metadata, PythonLibs, source audit dan preview | B/C/D/F | Hanya cache terpilih; lisensi/source audit unik dilindungi. Risiko tinggi |
| `D:\HollowCleanup20261027` | 10,27 | 8 | Inventaris cleanup lama dan skrip; bukan proyek/backup Unity | C/F | Pertahankan inventaris dan skrip termasuk `measure.py` unik. Risiko kehilangan audit trail |
| `D:\HollowConnected12C6` | 381,23 | 1.885 | Snapshot `Backup` Unity dan evidence boundary | B/C | Pertahankan; versi scene dan checker historis unik. Risiko tinggi |
| `D:\HollowEnvironment12C4` | 187,55 | 1.248 | Snapshot `Backup` Unity, audit environment dan capture | B/C | Pertahankan rollback/asal-usul. Risiko tinggi |
| `D:\HollowMonster12C2` | 110,01 | 871 | Snapshot `Backup` Unity, visual enemy dan evidence | B/C | Pertahankan source checker historis. Risiko tinggi |
| `D:\HollowMonster12C3` | 134,34 | 1.037 | Snapshot `Backup` Unity, resident/variety evidence | B/C | Pertahankan scene/source historis. Risiko tinggi |
| `D:\HollowMonsterAudit12C1` | 2.308,72 | 19.315 | Proyek `UnityAudit` import monster; PackageInspection dan TAR ekspansi | B/C/D/F | Cache terpilih dan TAR yang terverifikasi reproducible; source/meta/evidence tetap. Risiko tinggi bila seluruh root dihapus |
| `D:\HollowOneWorld14` | 1.641,44 | 20.808 | Snapshot `Backup` Unity dan proyek `UnityAudit` probe world negatif | B/C/D/F | Cache terpilih saja; rollback dan probe historis dilindungi. Risiko sangat tinggi bila root dihapus |
| `D:\HollowParry13A1` | 552,12 | 2.251 | Snapshot `Backup` Unity, retarget/parry evidence sebelum/sesudah | B/C | Pertahankan source dan rollback animasi. Risiko tinggi |

Struktur proyek lengkap di sini berarti Assets+Packages+ProjectSettings tersedia; audit ini tidak membuka semua snapshot di Unity atau menjamin setiap snapshot historis langsung buildable.

Klasifikasi: **A** dependensi aktif; **B** source unik/rollback; **C** dokumentasi/lisensi/provenance/evidence; **D** temporary yang dapat diregenerasi; **E** output testing obsolete terverifikasi; **F** belum cukup bukti. Hanya D yang dipilih pada operasi ini. Kesamaan hash tidak otomatis memindahkan B/C menjadi E.

## Keunikan source dan rollback

Perbandingan SHA-256 dilakukan terhadap file loose proyek aktif, sepuluh folder target dan tiga direktori sumber aset resmi proyek. Kata *unik* berarti tidak ditemukan salinan byte-identik pada lingkup tersebut, bukan klaim tidak ada salinan di seluruh disk/arsip.

| Backup | File tanpa salinan cocok pada lingkup scan | Byte | Contoh |
|---|---:|---:|---|
| Atmosphere12C5 | 10 | 5.881.397 | Lima scene sebelum atmosphere, LivingDungeonChecks, Stage01Checks, progress/state |
| Connected12C6 | 12 | 6.133.807 | Lima scene sebelum boundary polish, AtmosphereAudit/Checks, checker |
| Environment12C4 | 12 | 3.139.713 | Lima scene sebelum environment, checker visual/population |
| Monster12C2 | 5 | 109.521 | HumanoidAnimationChecks, Stage01Checks, progress/state/roadmap |
| Monster12C3 | 9 | 1.162.329 | Stage04/05, EnemyVisualAdapter dan checker |
| OneWorld14 | 5 | 255.968 | ParryAnimationChecks, progress/state, dua csproj generated |
| Parry13A1 | 5 | 104.636 | AtmosphereAudit, LivingDungeonChecks, Stage01Checks, progress/state |

Seluruh `Backup` dipertahankan, termasuk file yang identik dengan proyek aktif: snapshot adalah satu kesatuan recovery historis. Tidak dibuat backup proyek baru. ZIP rollback lokal Phase14A **678.795 byte/204 entry** dan Phase14B **697.358 byte/209 entry** lolos CRC; kedua ZIP dipertahankan.

## File yang tetap memerlukan review

Daftar lengkap path, byte, hash, klasifikasi dan alasan retain tersedia pada `Docs/Evidence/ProjectCleanup/external-cleanup-manifest.json`, bagian `retained`. Contoh penting:

- `D:\HollowOneWorld14\UnityAudit\Assets\_Project\Scenes\OneWorld14_InactiveProbe.unity` dan `.meta`: 2file/1.414.750byte; fixture negatif historis; tidak dibuang hanya karena sudah ada acceptance14A/14B.
- `D:\HollowAudit12B5A\UnityAudit\Assets\Kevin Iglesias\…`: 244file/49.675.483byte; source/import metadata audit; kesetaraan dengan isi paket beserta konfigurasi import belum dibuktikan seluruhnya.
- `D:\HollowAudit12B5A\PackageMetadata\…`: 210file/3.970.165byte; termasuk PDF dan metadata provenance; terlindungi.
- `D:\HollowAudit12B5A\Evidence\…`: 71file/12.392.182byte tidak memiliki salinan byte-identik pada lingkup scan; termasuk halaman lisensi dan previews. Tetap disimpan.
- `D:\HollowMonsterAudit12C1\PackageInspection\…`: 539file/2.181.991byte; belum dilakukan pemetaan pemulihan per-entry ke source package, sehingga tidak dihapus.
- `D:\HollowCleanup20261027\measure.py`: 2.686byte, skrip audit unik pada lingkup pembandingan.
- `UnityAudit\Library\PackageCache` pada masing-masing tiga proyek audit: 465.654.600byte per proyek. Mengandung source package dan lisensi; tidak diperlakukan sebagai target penghapusan massal.
- `UnityAudit\Logs`, Bee diagnostic traces, metadata, UserSettings dan file Library lainnya di luar allowlist tetap disimpan; tidak ditebak obsolete.

Semua folder yang memiliki evidence tetap menyimpannya. Evidence pada tujuh folder fase dan MonsterAudit12C1 mempunyai salinan byte-identik di Docs, tetapi tetap kategori C pada operasi ini.

## Dependensi pengembangan

Tidak ditemukan referensi root target pada scene/prefab/asset/material/meta aktif atau Packages/ProjectSettings. Gameplay WorldSession, foundation14A, connected-world14B, checkpoint/state, geometry dan NavMesh berada di `D:\the hollow`, bukan cache audit eksternal.

Namun referensi tooling masih ada: EnemyVisualSetup→Monster12C2, EnemyVarietySetup→Monster12C3, LivingDungeonAudit→Environment12C4, AtmosphereAudit→Atmosphere12C5, ConnectedWorldChecks→Connected12C6, default ParryAnimationChecks→Parry13A1. Itu tujuan output evidence, bukan dependensi runtime. Runner historis Phase14 menggunakan `HollowOneWorld14/UnityAudit`; mengulangnya akan meregenerasi cache. Folder/source/evidence tersebut tetap tersedia. Tidak ada perubahan C# atau rerun generator lama dalam cleanup ini.

## Batas penghapusan yang diizinkan

Hanya pada `UnityAudit/Library` milik HollowAudit12B5A, HollowMonsterAudit12C1, HollowOneWorld14:

- `DataStore/`: imported-artifact cache Unity.
- `Bee/artifacts/`, `Bee/CachedNodeOutput/`: hasil compiler terbangun.
- `BurstCache/JIT/`: hasil kompilasi Burst.
- `ShaderCache/`, `ShaderCache.db`: shader generated.
- `ScriptAssemblies/`: assembly/PDB hasil kompilasi dari source yang dipertahankan.
- `ArtifactDB`, `SourceAssetDB` beserta file lock: indeks import/cache yang dapat dibangun ulang.

Filter mengecualikan log, dokumentasi dan nama lisensi/provenance. Assets, Packages, ProjectSettings, PackageCache, source audit, backup, gambar evidence dan regression source tidak masuk daftar delete.

`D:\HollowMonsterAudit12C1\Creatures_Unity.audit.tar` adalah ekspansi sementara yang dibuat `prepare.py`; SHA-256 keseluruhan TAR cocok dengan stream gzip-expanded `D:\THEHOLLOWmonster\Creatures_Unity.unitypackage`: `8e028b9bb5e18e2eaeca1e95e7a977d72e47b74914ec32a971d2cd7f3ca3582d`, 437.035.008byte. Original package tetap tersedia dan tidak dimodifikasi; isi archive dapat direkonstruksi persis.

Tidak ada root target yang seluruh isinya disposable; seluruh sepuluh root dipertahankan.

## Kebijakan pengembangan selanjutnya

Instruksi penyimpanan terbaru menggantikan batas fase historis pada kebijakan cleanup lama:

1. Gunakan proyek aktif dan infrastructure test existing; jangan otomatis membuat `D:\Hollow<nama fase>` atau clone Unity baru.
2. Gunakan satu workspace disposable yang sudah tersedia: `C:\Users\acer\AppData\Local\Temp\opencode`; pisahkan file sementara melalui nama/manifest job, bukan clone proyek.
3. Simpan laporan, lisensi, provenance dan evidence yang diperlukan di struktur `Docs` existing. Hindari capture/log duplikat; simpan kegagalan yang belum terselesaikan dan evidence acceptance penting.
4. Jangan menjalankan tool historis dengan default output eksternal tanpa routing terkontrol. Gunakan runner14B/opsi evidence existing bila cocok. Migrasi routing lain harus dilakukan saat tool diperlukan, dengan validasi yang relevan.
5. Pakai mekanisme recovery yang sudah terverifikasi. Hindari full backup baru; bila destructive operation tidak memiliki recovery memadai, berhenti untuk persetujuan. Backup unik tidak dihapus otomatis.
6. Bersihkan output sementara terverifikasi setelah validasi sukses, dengan manifest, cek proses/pemakaian, dan pengecekan integritas. Ambigu berarti retain.
7. Phase14C tidak dimulai oleh cleanup ini.

## Hasil akhir

### Penyimpanan terukur

| Folder di `D:\` | Sebelum (byte) | Sesudah (byte) | Dibebaskan (byte) | File dihapus |
|---|---:|---:|---:|---:|
| HollowAtmosphere12C5 | 309.084.753 | 309.084.753 | 0 | 0 |
| HollowAudit12B5A | 1.075.662.659 | 657.490.713 | 418.171.946 | 1.835 |
| HollowCleanup20261027 | 10.766.338 | 10.766.338 | 0 | 0 |
| HollowConnected12C6 | 399.749.621 | 399.749.621 | 0 | 0 |
| HollowEnvironment12C4 | 196.657.974 | 196.657.974 | 0 | 0 |
| HollowMonster12C2 | 115.351.017 | 115.351.017 | 0 | 0 |
| HollowMonster12C3 | 140.869.087 | 140.869.087 | 0 | 0 |
| HollowMonsterAudit12C1 | 2.420.871.743 | 1.056.711.328 | 1.364.160.415 | 1.852 |
| HollowOneWorld14 | 1.721.173.996 | 1.277.120.027 | 444.053.969 | 1.835 |
| HollowParry13A1 | 578.935.033 | 578.935.033 | 0 | 0 |
| **Total** | **6.969.122.221** | **4.742.735.891** | **2.226.386.330** | **5.522** |

- Ukuran turun dari **6,491 GiB** menjadi **4,417 GiB**, berkurang **2,073 GiB**.
- File turun dari **67.794** menjadi **62.272**.
- **2.332 direktori kosong** di bawah cache allowlist dihapus; **0 root target** dihapus.
- Penghematan berasal dari cache generated terpilih pada tiga proyek audit serta TAR ekspansi sementara 437.035.008byte. PackageCache, backup dan evidence tidak termasuk penghematan.
- Semua sepuluh folder dipertahankan karena masih berisi rollback/source/evidence atau file yang belum terbukti disposable. Tidak dibuat clone, backup penuh, atau folder evidence eksternal baru.

### Verifikasi selesai

1. Guard proses sebelum penghapusan dan setelah cleanup menemukan satu CLI OpenCode beserta service-nya; tidak ada Unity Editor atau agent penulis lain yang terdeteksi. Setiap kandidat lolos pemeriksaan exclusive-open Windows dan hash sebelum dihapus.
2. **8.978 file terlindungi** pada source/aset/configuration/dokumentasi proyek aktif dan tiga direktori sumber aset diperiksa SHA-256; **0 mismatch/file hilang**.
3. **62.272 file eksternal yang dipertahankan** diperiksa SHA-256; **0 mismatch/file hilang**. Semua penghapusan cocok dengan manifest target; jumlah byte terhapus tepat sama dengan selisih inventaris awal/akhir.
4. Pemeriksaan ulang sesudah cleanup: **253 entry manifest final source/aset Phase14B cocok**; ZIP rollback14A (204entry) dan14B (209entry) kembali lolos CRC. Lima scene produksi asli, foundation14A, WorldSession, prototype14B, checkpoint/state, regression source dan NavMesh tetap tersedia serta tidak berubah oleh cleanup.
5. Tidak ditemukan referensi root target pada scene/prefab/asset/material/meta atau Packages/ProjectSettings aktif. Referensi tujuan evidence pada enam keluarga tool Editor historis tetap tercatat pada bagian dependensi.
6. Unity regression/build tidak dijalankan ulang: penghapusan terbatas pada cache audit eksternal dan TAR sementara, tanpa perubahan source/aset/configuration aktif. Hasil ini adalah verifikasi integritas, bukan klaim run gameplay/build baru.
7. Laporan ini dan `PROJECT_CLEANUP_POLICY.md` difinalisasi setelah pemeriksaan hash selesai; perubahan dokumentasi tersebut disengaja dan berada di luar snapshot sebelum cleanup.

### Rekaman audit

Semua rekaman berada di `Docs/Evidence/ProjectCleanup/` yang sudah ada:

- `external_cleanup.py`: scope allowlist, process/file-use guards, pemeriksaan recovery dan integritas.
- `external-cleanup-manifest.json`: daftar kandidat dan file retain/protected lengkap dengan path, byte, hash, alasan dan recovery.
- `external-cleanup-deleted.json`: 5.522 file yang benar-benar dihapus.
- `external-cleanup-result.json`: inventaris sebelum/sesudah, 2.332 direktori yang dihapus, hasil hash dan catatan proses.

Percobaan foreground pertama mencapai timeout saat inventaris, sebelum manifest/penghapusan. Setelah dipastikan proses berhenti dan belum ada manifest, eksekusi background diselesaikan; hasilnya direkonsiliasi dengan manifest dan daftar penghapusan.

**Pekerjaan berhenti setelah cleanup. Phase14C tidak dimulai.**
