# Jogja Asset Integration Plan

**15 November 2026 — PROPOSAL ONLY / menunggu approval.** Audit: [JOGJA_ASSET_AUDIT.md](JOGJA_ASSET_AUDIT.md). Lisensi: [JOGJA_ASSET_ATTRIBUTION.md](JOGJA_ASSET_ATTRIBUTION.md). Tidak ada export optimized, import, penempatan scene atau desain gameplay baru. Phase19 **8PASS/2BLOCKED**, Phase20 tidak dimulai.

## A. Strategi artistik

Identitas Jogja diprioritaskan lewat siluet Golong Gilig dan arsitektur Prambanan yang dapat dipertanggungjawabkan sebagai inspirasi. Joglo, gunungan, bonang dan keris mendukung lapisan budaya Jawa/Nusantara tanpa klaim semuanya khas Yogya. Gunakan batu/kayu/motif yang terbaca dari kamera isometrik dan palet dark fantasy; hindari photo-scan noisy, emission cyberpunk, serta ornamen rapat yang bersaing dengan puzzle dan musuh.

Bangunan sejarah tidak diperlakukan sebagai representasi akurat ritual atau sumber kejahatan. Penggabungan/pemecahan elemen untuk dungeon diberi label **interpretasi fiksi terinspirasi warisan**, bukan rekonstruksi cagar budaya. Review motif/siluet mendahului stylization. Koleksi ini belum memenuhi identitas Tamansari, Keraton spesifik dan Kotagede.

## B. Rencana optimasi per aset

Angka berikut **target awal usulan untuk derivative**, bukan hasil yang sudah dicapai atau budget yang sudah lolos profiling. Pilih LOD berdasarkan ukuran layar kamera ortografik dan jarak/visibilitas nyata; perubahan distance tidak selalu mengubah ukuran layar ortografik. Jangan otomatis menerapkan satu persentase decimation ke semua mesh.

| Aset | Target awal dan pekerjaan | Siluet/risiko yang dijaga |
|---|---|---|
| Golong Gilig | Dari64604tri ke sekitar3–8ktri LOD0; LOD1 1–3k, LOD2 300–1000;3material atau kurang; satukan12bagian menurut culling; kurangi segmen radial dan hidden geometry setelah inspeksi. | Proporsi batang/puncak bulat/base; jangan menjadi Tugu masa kini tanpa rujukan. Vertex weld hanya saat UV/normal aman. |
| Candi Apit | Dari75460tri ke10–20k hero LOD0; LOD1 4–8k, LOD2 1–3k;1–2material. Retopologi profil utama dan bake relief ke normal/AO; rapikan cacat scan; gunakan1K dahulu, resize hanya berdasar screen size. | Tangga, tingkatan atap dan puncak; foto referensi diperlukan untuk bagian atas scan yang kurang lengkap. Pecahan modular2–5k hanya bila bentuk terbaca. |
| Joglo | Dari58464tri/46primitive/26material ke8–20k dan2–4material per struktur; LOD1 3–8k, LOD2 1–3k. Gabungkan palet, reuse beam/kolom, buang interior tersembunyi hanya sesudah kamera diperiksa. | Atap bertingkat, overhang, struktur tiang utama; pecah modul atap/kolom/platform agar culling tidak memburuk akibat merge seluruh scene. |
| Keris | Dari6735tri/4material ke1–3k/1–2material untuk pajangan, LOD1 300–1000; atlas512 cukup diuji lebih dulu. | Bentuk bilah/warangka/pamor; jangan melabel ulang Yogya tanpa bukti. Tidak dijadikan senjata kelima/pickup. |
| Gunungan | Pertahankan3780tri untuk hero kecil,2material; opsi LOD500–1500 bila dibutuhkan. Texture256×512 existing mungkin cukup. | Outline dan detail simbolik; ketebalan/dua sisi diperiksa sebelum culling berubah. Tidak dijadikan simbol puzzle baru. |
| Bonang mallet |2872tri dapat dipertahankan untuk satu display; bila banyak,500–1500tri dan1–2primitive/material, texture256–512. | Pegangan/kepala dan kontras; tidak menambah sistem instrumen/audio. |
| Batik bag |4120tri/1material dapat dipertahankan satu instance; opsi LOD500–1500 untuk prop jauh, texture512 bila motif tetap terbaca. | Motif tidak rusak oleh resize; bentuk modern dan regionalitas perlu review. |
| Candi Siwa | **REFERENCE ONLY/HOLD**. Tidak dijadwalkan untuk direct runtime. Bila kelak rights/fidelity jelas dan disetujui, pertimbangkan rebuild silhouette+relief bake dengan budget hero sekitar10–25k, bukan decimate1,72M membabi buta. | Tidak mengabadikan halusinasi AI sebagai detail sejarah. Target tidak memberikan clearance. |
| Keris2077 | **REJECT untuk scope ini**. Tidak ada pekerjaan optimasi/integrasi dijadwalkan. | Fiksi Sabah/cyberpunk tidak memenuhi tujuan identitas Jogja. |

Pipeline jika kelak disetujui: original read-only → derivative terpilih dalam struktur proyek yang disepakati, tanpa copy seluruh koleksi → cek scale/pivot/normals/UV → simplifikasi selektif/bake → konsolidasi material → LOD → rute import terverifikasi → material URP → profil same-device. Tidak ada Blender ditemukan; pengguna dapat memberi path executable portable, lalu versi harus dibuktikan sebelum dipakai. Instalasi tool/paket bukan bagian audit.

Static preparation: periksa transform, unit dan orientation glTF-ke-Unity; apply secara terkontrol hanya pada derivative. Normals/tangents sesuai hasil bake; secondary lightmap UV jika diperlukan. Gunakan shared material/mesh dan instancing jika shader mendukung. Nonaktifkan Read/Write runtime bila tidak diperlukan; tentukan shadow casting per ukuran/screen cost. LOD crossfade/dither juga perlu biaya diukur. Jadikan noninteractive decoration; jangan membuat collider detail/MeshCollider dari scan.

## C. Usulan lima region

Jumlah merupakan batas percobaan awal, bukan penempatan aktual. Lokasi detail/koordinat belum dipilih. Tidak mengubah pintu/volume collision/puzzle existing.

| Region | Aset dan intended placement | Relevansi budaya | Kelayakan/optimasi | Risiko gameplay dan mitigasi proposal |
|---|---|---|---|---|
| **Forsaken Gate** | Satu Golong Gilig stylized sebagai landmark di belakang/samping gerbang; fragmen profil Candi Apit pada bingkai dekoratif luar | Golong spesifik Jogja; Apit Prambanan, gabungan diberi label fiksi | Keduanya OPTIMIZE; Golong3–8k, Apit modul2–5k, material batu bersama bila sah | Puncak dapat menutup karakter; tangga dapat terlihat seolah traversable. Jauhkan dari gate trigger, jalur kunci, checkpoint, nav corridor dan raycast interaksi. Landmark tidak mengganti mekanisme gate. |
| **Drowned Halls** | Opsional modul tiang/atap Joglo di perimeter di luar jalur air; fragmen Apit sangat terbatas sebagai batu latar | Jawa/Prambanan pendukung; **bukan bukti Tamansari** | OPTIMIZE; modul ringan/material konsisten, tanpa water shader/reflection baru | Atap menutup puzzle/air dan bayangan menutupi petunjuk. Hindari bidang transparan berlapis dan collider; pertahankan visibility tuas. **Arsitektur air Tamansari belum tersedia**, riset/model spesifik merupakan backlog terpisah. |
| **Forgotten Archive** | Satu display gunungan; pemukul bonang/keris sebagai pajangan rak; batik bag opsional | Jawa/Nusantara, gaya Yogya belum terbukti | Gunungan/bonang/bag READY terbatas; Keris OPTIMIZE1–3k/1–2material | Artefak dapat disangka pickup atau petunjuk. Tidak menambah interactable/journal entry/Memory Echo; pertahankan warna/outline objek interaksi existing dan ruang kamera. |
| **Broken Sanctum** | Satu Candi Apit optimized sebagai massa latar monumental; modul atap/tiang Joglo di perimeter reruntuhan | Prambanan dan Jawa sebagai reinterpretasi fiksi | Apit10–20k; Joglo8–20k/2–4material; tidak memakai Candi Siwa raw | Risiko tertinggi: occlusion kamera, ruang boss, projectile/AI path. Tempatkan di luar arena dan traversal; tanpa collider/NavMeshObstacle; uji silhouettes boss dan puzzle visibility. |
| **Heart of the Hollow** | Satu aksen siluet Golong Gilig atau fragmen Apit pada latar, ditambah gunungan kecil hanya bila tidak mengganggu focal point | Identitas Jogja terbatas, bukan campuran seluruh budaya secara padat | Pilih satu hero LOD rendah; reuse shared material; instance gunungan opsional | Jangan menutup boss telegraph, zona ending, prompt pilihan dan kamera akhir. Hindari emission baru/ornamen bergerak; dua ending tetap identik secara logika. |

**Tidak diintegrasikan:** Siwa raw (beban ekstrim+HOLD atribusi/provenance), Keris2077 (REJECT art direction). Semua aset lain tetap memerlukan approval; model Apit/Golong/Joglo/Keris raw belum layak untuk scatter berulang.

## D. Kontrak preservasi dan validasi setelah approval

Pertahankan kelima region, combat, enemy AI, boss FSM, puzzle, checkpoint, NavMesh, camera, Memory Echo, journal, kedua ending, keempat senjata, audio dan input mapping. Tidak mengubah GUID, original asset atau lisensi existing. Tidak menambah permanent save/load.

1. Pin source/scene/build/settings/GUID sebelum perubahan yang kelak disetujui. Baseline Phase19 tetap blocked sampai investigasi terpisah menyediakan bukti cukup.
2. Dekorasi tidak punya gameplay scripts, trigger, interactable, Collider atau NavMeshObstacle. Hindari raycast layer interaksi. Tidak rebake NavMesh sebagai efek samping dekorasi.
3. Ruang bebas mengikuti bounds jalur/arena/volume kamera existing; tidak mengarang jarak aman numerik tanpa pengukuran. Hindari menutupi puzzle, checkpoint, musuh dan prompt pada kamera iso sebenarnya.
4. Verifikasi scene diff hanya root dekorasi yang diotorisasi; lima region, combat/AI, arena boss, keempat senjata dan puzzle tetap tersedia. Validasi Memory Echo/journal/checkpoint serta dua ending dan input/audio pada affected flows.
5. Ukur sebelum/sesudah pada GPU, API, resolusi dan build settings yang sama: frame P95/P99/max, CPU/GPU, batches/setpass, visible triangles, texture/mesh memory, preload. Catat cold/warm runs secara terpisah; jangan menisbatkan hitch historis kepada aset yang belum pernah diimpor.
6. Gate manual visual: silhouette, normals, UV, texture readability, light/shadow, collision-free traversal, camera occlusion, enemy navigation dan boss telegraph. Semua **PENDING**, belum dilakukan oleh audit ini.

## E. Persetujuan yang dibutuhkan

- Daftar kandidat/region dan arah reinterpretasi historis-versus-fiksi, termasuk apakah bag modern cocok.
- Optimasi derivative terpilih beserta budget tentatif; pilih prioritas Golong Gilig, Gunungan, Apit, kemudian Joglo/props.
- Lokasi/tool yang akan dipakai serta rute GLB importer atau konversi; paket baru memerlukan persetujuan eksplisit.
- Resolusi identitas/provenance Siwa jika ingin dipertimbangkan lagi; tetap HOLD selama belum jelas.
- Persetujuan **integrasi scene terpisah sesudah review derivative/profiling**, bukan implikasi marker audit.

Storage: gunakan original existing, tidak clone/backups/library cleanup. Jika ekstraksi kelak perlu, hanya satu workspace sementara terkontrol `C:\Users\acer\AppData\Local\Temp\opencode`; hapus hanya disposable yang dikenali sesudah validasi. Audit sekarang menyimpan tiga laporan, satu parser dan satu JSON metadata kecil; tidak ada koleksi asset kedua.
