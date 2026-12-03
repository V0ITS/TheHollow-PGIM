# Jogja Asset Import Validation — Stage 2

**Review16November2026: UNITY IMPORT BLOCKED; visual validation NOT RUN.** Laporan pasangan: [JOGJA_ASSET_OPTIMIZATION.md](JOGJA_ASSET_OPTIMIZATION.md).

## Hasil aktual

Unity6000.6.4f1 executable terdeteksi, URP17.6.0 tercatat di manifest. Tidak ditemukan importer glTF pada manifest/lock/source/package-cache yang diperiksa; tidak ada Blender/Assimp/converter atau mesh simplifier installed yang terdeteksi. Pencarian `*Validation*.unity` pada Assets tidak menemukan scene cocok dan `Assets/_Project/ArtValidation` belum ada. Tidak membuat scene kosong tanpa model yang bisa diuji. Tidak ada importer ad hoc/paket baru/konversi speculative.

**Tidak ada Unity Editor dijalankan, aset diimpor, scene dibuat, capture atau benchmark rendering.** Ini fallback toolchain-limited sesuai instruksi Stage2. Nol screenshot bukan bukti visual PASS; tidak membuat gambar sintetis sebagai pengganti render Unity. Tidak ada optimized mesh untuk dibandingkan, hanya dua material-prepared GLB.

| Validasi | Status | Evidence/batas |
|---|---|---|
| Mesh import | BLOCKED | Header/accessor/indices GLB diperiksa Python, bukan import Unity |
| Material assignment | PARTIAL | Semua primitive derivative tetap merujuk properti material identik; Unity assignment belum diuji |
| Texture rendering | BLOCKED | Image decode dan byte identity lulus; rendering belum dijalankan |
| URP shader compatibility | BLOCKED | PBR conversion/specular extension belum diuji |
| Correct scale | PARTIAL | World-transformed source bounds dihitung; ukuran fisik belum dikalibrasi |
| Correct orientation | PARTIAL | Semua transform identik; arah pose/texture visual belum divalidasi |
| Mesh bounds | PARTIAL | Bounds metadata computed; Unity bounds belum tersedia |
| Missing references | PARTIAL | Embedded GLB buffers/images dan primitive mapping valid; Unity refs belum dibuat |
| Console errors/warnings | NOT RUN | Bukan klaim0error/0warning; tidak ada Unity log/import attempt |
| GUID integrity | PASS preservation | Tidak ada Assets/meta/settings berubah; tidak ada GUID baru |

## Rencana validation setelah toolchain tersedia

Gunakan satu scene terpisah `Assets/_Project/ArtValidation/JogjaAssetValidation.unity` jika masih belum ada yang cocok. Import hanya tujuh kandidat yang diizinkan; Siwa dan Keris2077 tetap excluded. Scene tidak masuk production Build Settings; jangan buka/save FiveRegions atau scene additive sebagai lokasi kerja.

Capture1280×720 dengan pencahayaan/inspection camera konsisten: Golong, Apit, Gunungan; Joglo/Keris ketika benar-benar siap. Original dan derivative harus memakai scale/framing/view yang sama; satu perbandingan yang informatif lebih baik daripada banyak capture redundant. Periksa silhouette depan/samping yang diperlukan, tier candi, roof/tiang Joglo, detail gunungan/keris, normals, UV distortion, missing geometry dan texture orientation. Penerimaan artistik manusia tetap terpisah dari automated rendering.

Catat GPU/API/resolution/settings, mesh triangle/material/texture counts, import warnings/errors, bounds dan missing refs. Benchmark hanya jika kontrol setup memadai; belum ada FPS improvement atau klaim performa game dari Stage2. Data Python tidak mengukur draw-call/CPU/GPU Unity.

## Preservasi

Ethan, lima region, empat senjata, combat balance, dodge/parry, Echo Counter, AI/FSM boss, puzzle, checkpoint, Memory Echo, journal, enam refleksi, dua ending, input dan audio tidak diubah. Tidak ada save/load baru, NavMesh/collider/arena/build settings changes, build overwrite, Library clearing atau file deletion. Source/build equality terhadap baseline melindungi sistem tersebut; tidak mengklaim regression suites dijalankan ulang.

Phase19 **8PASS/2BLOCKED** tetap; isu Journey02 dan focus terpisah. Stage2 berhenti dengan gate import BLOCKED, menunggu toolchain dan approval berikutnya.
