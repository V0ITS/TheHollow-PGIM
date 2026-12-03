# Kebijakan cleanup dan file hygiene

**PROJECT CLEANLINESS MUST NEVER COMPROMISE PROJECT STABILITY.**

## Kebijakan berlaku — setelah cleanup eksternal Phase14B

Instruksi **AUTOMATIC EXTERNAL FOLDER CLEANUP** menggantikan batas waktu/otorisasi Phase10–13 historis di bawah. Phase14B selesai; cleanup eksternal selesai dan **Phase14C tidak dimulai**. Hasil dan manifest: [EXTERNAL_FOLDER_CLEANUP.md](EXTERNAL_FOLDER_CLEANUP.md).

1. Jangan membuat folder eksternal baru per fase, clone Unity untuk pengujian rutin, koleksi aset duplikat, atau backup penuh redundan. Gunakan proyek dan infrastructure pengujian existing.
2. Gunakan satu workspace sementara terkontrol yang sudah tersedia: `C:\Users\acer\AppData\Local\Temp\opencode`. Hapus hanya output disposable yang terverifikasi setelah validasi sukses; jangan menghapus seluruh workspace.
3. Simpan dan perbarui dokumentasi/evidence penting pada struktur `Docs` existing. Hindari screenshot/log yang tidak diperlukan. Dokumentasi pengembangan, arsitektur, roadmap, lisensi, provenance dan evidence penting wajib dipertahankan.
4. Verifikasi kebutuhan, referensi, recovery, proses penulis dan akses file sebelum penghapusan. File yang terbukti disposable dalam lingkup otorisasi boleh dibersihkan tanpa konfirmasi tambahan; nama, umur atau hash duplikat saja tidak cukup. File ambigu tetap disimpan dan dilaporkan dengan path, ukuran serta alasan.
5. Verifikasi recovery yang sudah ada sebelum operasi destruktif. Bila tidak memadai, berhenti dan minta persetujuan. Jangan menghapus backup unik tanpa verifikasi dan persetujuan eksplisit. Jangan mengorbankan rollback demi ruang disk.
6. Lindungi kelima scene produksi, source/aset gameplay, regression source, GUID/meta, WorldSession, foundation14A, prototype14B, checkpoint/persistent state dan NavMesh. Jangan menghapus isi direktori sumber aset eksternal.
7. Enam keluarga tool Editor historis masih memiliki default tujuan evidence eksternal (lihat laporan). Sebelum digunakan lagi, arahkan output secara terkontrol ke infrastructure existing; jangan menjalankan runner clone/baseline historis secara otomatis. Perubahan routing source memerlukan validasi yang relevan saat dilakukan.
8. Catat manifest penghapusan dan ukuran sebelum/sesudah. Periksa integritas file terlindungi setelah cleanup. Jalankan regresi relevan bila source/aset/configuration aktif terdampak; untuk cache eksternal saja, pemeriksaan integritas cukup tanpa rebuild Unity yang tidak diperlukan.

Cleanup ini menghapus 5.522 file disposable dan 2.332 direktori cache kosong, membebaskan 2.226.386.330byte; seluruh sepuluh root eksternal dipertahankan. Tidak ada backup/source/evidence terlindungi yang dihapus.

## Catatan historis — waktu dan otorisasi Phase10–13

Bagian berikut dipertahankan sebagai riwayat directive terdahulu, bukan status pekerjaan atau batas otorisasi saat ini. Jika bertentangan, kebijakan berlaku di atas yang digunakan.

Cleanup final dilakukan pada **Phase13**, setelah core game selesai dan validasi relevan lulus. Fase sebelumnya hanya mengidentifikasi serta mendokumentasikan kandidat, tanpa cleanup agresif yang mengganggu pengembangan. Directive ini tidak mengotorisasi penghapusan sekarang. Pekerjaan aktif tetap Phase10; berhenti sebelum Phase11.

## Bukti validasi dan log temporary

Contoh kandidat untuk ditinjau pada Phase13, bukan daftar yang sudah disetujui untuk dihapus:

`C:\Users\acer\AppData\Local\Temp\opencode\hollow-phase09-expo-stage03.log` serta `hollow-phase09-expo-phase01.log`–`hollow-phase09-expo-phase05.log`.

Ringkasan run tersebut tersimpan di PHASE09.md: enam proses exit0, marker Stage01/02/03/RPG/Memory dan regresi Phase1–5 lulus. Saat ini log tetap dipertahankan sebagai evidence; umur/nama file saja tidak membuktikan obsolete. Log Phase10 dan failure yang belum selesai juga wajib dipertahankan.

Sebelum menghapus log temporary di luar proyek:
1. Inspeksi file individual dan pastikan run selesai, isinya benar-benar obsolete serta sudah digantikan bukti yang relevan.
2. Pastikan tidak ada Unity/OpenCode atau proses lain yang sedang menulis; command line, status proses dan akses file harus diperiksa saat cleanup, bukan mengandalkan inspeksi lama.
3. Simpan ringkasan command, exit code, marker, hasil, error/warning dan batas verifikasi di dokumentasi proyek.
4. Pertahankan bukti terbaru sampai final acceptance dan seluruh log untuk failure/debugging yang belum terselesaikan.
5. Catat kandidat dan alasan sebelum penghapusan. Hanya log luar proyek yang terkonfirmasi obsolete boleh dihapus pada fase cleanup final yang disetujui.

Jangan hapus seluruh direktori Temp/OpenCode dan jangan menggunakan recursive deletion tanpa batas.

## Kandidat lain dan perlindungan

Periksa output test temporary usang, screenshot generated yang tidak digunakan, backup duplikat, prototype ditinggalkan, export temporary dan report generated redundan. Verifikasi referensi/dependensi, penggunaan build, dokumentasi, debugging dan regresi; kata `test`, `old`, atau `backup` tidak cukup sebagai alasan penghapusan.

**Jangan hapus otomatis:** scenes, prefabs, ScriptableObjects, referenced assets, C# scripts, Input Actions, `.meta`, required packages/settings, dokumentasi current, save data, source assets build dan active test infrastructure. Jangan hapus Library, Packages, ProjectSettings atau direktori penting lainnya sebagai cleanup rutin. Jangan mengurangi fungsionalitas untuk menghemat ukuran.

Untuk semua file dalam proyek Unity atau kandidat ambigu, minta **persetujuan eksplisit pengguna** sebelum penghapusan. Inspeksi file aktual, buktikan tidak diperlukan, periksa dependensi/referensi dan kebutuhan debugging/regresi, lalu susun laporan kandidat terlebih dahulu. Aset Unity dan pasangan GUID/meta diperlakukan sebagai satu kesatuan terlindungi.

## Laporan kandidat dan hasil Phase13

Gunakan daftar per-file: path, jenis, ukuran jika tersedia, alasan, hasil pemeriksaan referensi/proses penulis, bukti pengganti, kebutuhan debugging, keputusan retain/delete/pending approval dan otorisasi. Kandidat yang belum diperiksa tetap berstatus **belum terverifikasi**, bukan unused.

Laporan final berbahasa Indonesia harus mencantumkan:
- File yang dinilai tidak diperlukan dan dasar penilaiannya.
- File yang benar-benar dihapus dengan aman.
- File yang dipertahankan beserta alasannya.
- Total ruang yang dipulihkan jika terukur.
- Validasi setelah cleanup, command/exit/marker serta Windows build yang diuji.
- File yang masih menunggu persetujuan manual.

Setelah cleanup jalankan ulang regresi Unity yang relevan dan verifikasi Windows build tetap berfungsi. Bedakan compile/build berhasil dengan executable yang benar-benar dijalankan. Jika belum dilakukan, laporkan sebagai pending, bukan passed.

## Status saat directive dicatat

Tidak ada penghapusan. Contoh log di atas hanya kandidat review Phase13; final obsolete/writer/reference checks belum dilakukan. Tidak ada file proyek yang dinyatakan aman dihapus. Pengembangan Phase10 berlanjut.
