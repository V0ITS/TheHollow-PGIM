# Dokumentasi GDD berkelanjutan

- Setelah setiap pengerjaan baru, tinjau dan sinkronkan GDD dengan hasil aktual sebelum laporan akhir. Perbarui bagian yang terdampak serta tanggal/status review; bila pekerjaan tidak mengubah desain, nyatakan itu tanpa menambahkan fitur fiktif.
- Deliverable pengguna adalah `Game-Design-Document-The-Hollow-Below.pdf`, bukan hanya Markdown. Sumber editable existing: `Docs/GAME_DESIGN_DOCUMENT.md`.
- Flowchart wajib berupa gambar diagram kotak/decision/panah berlabel, bukan diagram ASCII. Gambar dipasang di PDF dan tersedia pada `Docs/GDD_FLOWCHART.png`.
- Jalankan `python Docs/build_gdd.py` setelah sinkronisasi sumber. Jika alur game berubah, sesuaikan diagram dalam generator juga. Periksa jumlah halaman, teks, dan gambar hasil ekspor; jangan meluncurkan Unity hanya untuk perubahan dokumentasi.
- Bedakan implemented, target, backlog, dan validasi manual yang belum selesai. Jangan menyatakan seluruh lima region tersambung fisik sebelum implementasinya terverifikasi.
- Gunakan ulang file output yang sama; jangan membuat salinan versi, screenshot archive, backup, atau folder eksternal rutin. Pertahankan `Game-Design-Document-Template.pdf` asli.
- Aturan pemeliharaan dokumentasi ini bukan izin memulai fase gameplay berikutnya.
