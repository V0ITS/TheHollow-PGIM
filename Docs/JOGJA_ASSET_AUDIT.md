# Jogja Cultural Asset Audit

**Review: 15 November 2026 — AUDIT COMPLETE; optimasi/import/integrasi belum diotorisasi.**

Baseline ditinjau: `PROJECT_CLEANUP_POLICY.md`, `PHASE19_FINAL_TECHNICAL_POLISH.md`, `PHASE16_QA_ISSUES.md`, `../.planning/STATE.md`, dan `../DEVELOPMENT_PROGRESS.md`. Phase19 tetap **8 PASS / 2 BLOCKED**. Journey02 timeout1350s, focus inkonklusif, hitch1816,26ms dan101,1626ms tidak diselesaikan oleh audit aset. Investigasi Phase19.1 terpisah tidak menjadi bukti kesiapan aset. Tidak ada Phase20.

## 1. Cakupan dan metode

Root rekursif: **`D:\TheHollowJogja`**. Ditemukan **9 file / 9 aset**, semuanya langsung di root, **126.715.888 byte = 120,845688 MiB = 126,715888 MB**. Format: sembilan **GLB/glTF2.0**, nol ZIP, glTF JSON, FBX, OBJ, tekstur/material terpisah, atau dokumen lisensi terpisah. Lisensi/atribusi ada di `asset.extras` masing-masing GLB. Tidak ada ekstraksi arsip.

Evidence terukur: [`Evidence/jogja_asset_inventory.json`](Evidence/jogja_asset_inventory.json), dihasilkan read-only oleh `python Docs/audit_jogja_assets.py` (exit0). Memuat SHA256 setiap original, metadata kreator/sumber, primitive, bounds lokal, material dan image. Pemeriksaan: header/chunk lengths, batas buffer/accessor, nilai finite, indeks triangle, decode semua gambar dan siklus node. Semua9 lulus pemeriksaan tersebut; **bukan sertifikasi validator Khronos atau uji importer Unity**. Tidak ditemukan triangle luas-nol dengan tes float tepat; near-degenerate, non-manifold, overlap, UV stretch, ketepatan skala dunia dan kualitas siluet visual masih **UNKNOWN**, perlu inspeksi DCC sesudah persetujuan.

Vertex adalah jumlah elemen accessor POSITION unik; sama dengan jumlah vertex per primitive pada koleksi ini. UV seam/hard-normal splits tetap dihitung. **Welded/topological vertex UNKNOWN**; angka bulat situs Sketchfab tidak dipakai sebagai pengukuran lokal. Triangle dihitung dari index buffer triangle-list; seluruh instance mesh pada default scene menghasilkan jumlah yang sama dengan tabel. Mesh = objek mesh glTF; primitive = unit material/submesh potensial, bukan angka draw-call Unity terukur.

**Duplikat:** nol file identik menurut SHA256; nol image embedded identik-byte lintas/di dalam file. Duplikasi geometris dengan encoding berbeda atau kemiripan visual **UNKNOWN**; tidak ada penghapusan.

Blender tidak ditemukan pada PATH, direktori default yang diperiksa (`C:\Program Files\Blender Foundation`, `D:\Program Files\Blender Foundation`, `D:\Folder Installs Blender`) atau daftar uninstall registry HKLM native/WOW6432Node dan HKCU. Executable/version **UNKNOWN / NOT FOUND IN SEARCHED LOCATIONS**; portable di lokasi lain tidak disangkal. Tidak ada instalasi. Python+NumPy+Pillow existing cukup untuk pembacaan metadata.

## 2. Inventaris lengkap

Semua nama berikut berformat `.glb`, direktori sumber **`D:\TheHollowJogja`**, embedded satu BIN buffer dan seluruh image terkait; **nol dependency URI eksternal**, nol animation, nol skin, nol morph target, nol required extension. Tidak ada LOD eksplisit dalam extensions yang dilaporkan. Tidak ada audio di koleksi ini.

| File original | Byte | Mesh / primitive | Vertex | Triangle | Material | Texture / image | Resolusi image; format | RGBA8 base MiB |
|---|---:|---:|---:|---:|---:|---:|---|---:|
| `batik_drawstring_bag.glb` | 462748 | 1 / 1 | 2336 | 4120 | 1 | 1 / 1 | 1024×1024 PNG | 4 |
| `candi_apit.glb` | 4604336 | 2 / 2 | 69876 | 75460 | 1 | 2 / 2 | 1024×1024 JPEG + PNG | 8 |
| `candi_siwa_prambanan.glb` | 108360796 | 16 / 16 | 1042940 | 1721636 | 1 | 4 / 4 | 4×1024×1024 PNG | 16 |
| `golong_gilig.glb` | 4887316 | 12 / 12 | 128142 | 64604 | 3 | 0 / 0 | Tidak ada; faktor material | 0 |
| `gunungan_wayang.glb` | 358332 | 2 / 2 | 6086 | 3780 | 2 | 1 / 1 | 256×512 JPEG | 0,5 |
| `keris.glb` | 507788 | 4 / 4 | 6770 | 6735 | 4 | 2 / 2 | 1024×256 PNG +512×512 PNG | 2 |
| `keris_2077.glb` | 1965996 | 1 / 1 | 5033 | 6450 | 1 | 4 / 4 | 4×1024×1024 PNG | 16 |
| `pemukul_bonang_gamelan.glb` | 364136 | 4 / 4 | 2670 | 2872 | 2 | 1 / 1 | 1024×1024 JPEG | 4 |
| `rumah_joglo_indonesia__option_2.glb` | 5204440 | 46 / 46 | 36879 | 58464 | 26 | 3 / 3 | 3×1024×1024 PNG | 12 |

Total geometry tersimpan **1.944.121 triangle**. RGBA8 base seluruh image **62,5 MiB**, sekitar **83,33 MiB** jika mip-chain penuh; ini skenario 4byte/pixel, bukan RAM/VRAM Unity aktual. BC1/BC7/BC5, mip streaming, channel packing, Read/Write, mesh/index buffers dan renderer overhead akan mengubah biaya. Exact runtime VRAM, frame-time dan FPS **UNKNOWN** sampai profiling pada GPU/API yang sama. Sharing texture/material menghindari duplikasi memori antarinstance, tetapi tidak menghilangkan biaya geometry/rendering.

## 3. Kompatibilitas URP dan risiko bersama

- `Packages/manifest.json`: Unity URP17.6.0, InputSystem1.20.0; tidak ada paket importer glTF eksplisit. GLB tidak dianggap otomatis dapat di-drop-in sebagai prefab. Rute importer yang kompatibel atau konversi Blender-ke-FBX beserta texture/material perlu persetujuan dan validasi Unity6000.6.4f1; belum dipasang/dijalankan.
- Semua material **OPAQUE dan doubleSided=true**. Backface culling perlu review per permukaan; jangan memaksa single-sided pada gunungan/lembar tipis. Double-sided dapat menaikkan fill/shadow cost, tidak otomatis menggandakan draw-call.
- Apit, Siwa, Keris memakai `KHR_materials_specular`; Keris2077 memakai `KHR_materials_emissive_strength`. Semuanya opsional menurut GLB, namun mengabaikannya dapat mengubah tampilan. Siwa/Keris2077 punya beberapa UV set; Joglo sebagian primitive juga punya beberapa UV set. URP Lit mapping, tangent/normal, sRGB base color, linear mask/normal, roughness-ke-smoothness dan packing AO/metallic perlu diperiksa; jangan hanya mengganti nama shader.
- Primitive count memberi indikasi submission sebelum batching: Joglo46, Siwa16, Golong12, Keris/Bonang4, Gunungan/Apit2, Bag/Keris2077 satu. Actual draw calls dapat berubah karena shadow/depth passes, batching, culling, instancing. **SRP Batcher tidak otomatis menyatukan draw calls**. Tidak ada klaim FPS dari ukuran download.
- Siwa sangat berat juga pada vertex attributes: >1juta vertex dengan normal/tangent/hingga5UV sets; Golong128142 vertex meski tanpa tekstur. Evaluasi index format32-bit/split mesh saat konversi; jangan menganggap satu material berarti murah.

## 4. Lisensi dan asal budaya per aset

Semua9 metadata individual menyatakan **CC-BY-4.0**. Sembilan halaman sumber diperiksa dan menampilkan CC Attribution dengan tautan4.0. Izin komersial/adaptasi/distribusi tersedia dengan syarat; rincian dan credit per aset ada di [`JOGJA_ASSET_ATTRIBUTION.md`](JOGJA_ASSET_ATTRIBUTION.md). Bukti deklarasi lisensi bukan pembuktian bahwa setiap input pembuat dimiliki sendiri. Candi Siwa ditahan karena identitas/provenance perlu rekonsiliasi.

Kategori: **A** subjek Yogyakarta spesifik; **B** Jawa umum; **C** Indonesia/Nusantara lebih luas; **D** fantasi/arsitektur generik; **E** asal tidak pasti. Kategori mengklasifikasikan subjek, bukan sertifikat keakuratan model. Tidak ada aset yang harus dipaksakan masuk E bila kategori luas cukup, tetapi rincian gaya yang belum diketahui tetap disebut UNKNOWN.

| Aset | Kategori / keyakinan | Bukti dan batas autentisitas | Status lisensi audit |
|---|---|---|---|
| Batik bag | C / sedang | Batik Indonesia; motif/gaya Yogyakarta UNKNOWN. Bentuk drawstring modern perlu disesuaikan konteks artistik. | Deklarasi+halaman konsisten |
| Candi Apit | A / tinggi untuk subjek | Pembuat menyebut Prambanan; photogrammetry ponsel dari bawah, bagian atas kurang terjangkau. Prambanan merupakan warisan kawasan perbatasan DIY/Jawa Tengah, bukan eksklusif administratif DIY. | Konsisten |
| Candi Siwa | A untuk subjek; fidelity rendah/UNKNOWN | Klaim Siwa Prambanan, halaman berlabel Generated with AI/Meshy. Bukan rekonstruksi arkeologis terverifikasi. | **HOLD:** lokal PATUNG/solofreedead; halaman PixForge/pixforge.id |
| Golong Gilig | A / tinggi untuk subjek | Deskripsi tugu Yogyakarta sebelum perubahan kolonial; akurasi bentuk/dimensi periode belum diverifikasi. Bukan klaim bentuk Tugu masa kini. | Konsisten |
| Gunungan wayang | B / tinggi | Deskripsi wayang Jawa dan simbol gunung; pakem khusus Yogyakarta UNKNOWN. | Konsisten |
| Keris | C / tinggi untuk kategori luas | Deskripsi Nusantara; nama material menyebut Sulawesi/Sumatra. Tidak membuktikan dapur, pamor, warangka atau asal Yogya. | Konsisten; provenance input tekstur independen UNKNOWN |
| Keris2077 | D / tinggi | Fiksi cyberpunk: alloy/circuitry dan kisah Sabah, Malaysia. Bukan benda sejarah Jogja. | Konsisten; penolakan berdasarkan arah seni |
| Pemukul bonang | B / sedang | Identifikasi artefak gamelan Jawa umum; gaya lokal UNKNOWN. Hanya pemukul, bukan perangkat gamelan ataupun audio. | Konsisten |
| Joglo option2 | B / tinggi | Arsitektur vernacular Jawa; klaim pembuat “game asset” bukan hasil benchmark. Tidak ada provenance Keraton tertentu. | Konsisten |

Konteks rujukan independen: [UNESCO Prambanan](https://whc.unesco.org/en/list/642/) dan [Sumbu Kosmologis Yogyakarta](https://whc.unesco.org/en/list/1671/) diperiksa15November2026. Rujukan tersebut mendukung konteks tempat, **tidak memvalidasi sembilan model ini**. Tidak menyalin foto/teks rujukan menjadi aset game. Koleksi tidak menyediakan aset terverifikasi **Tamansari, Keraton spesifik, atau ornamen Kotagede**. Kebutuhan tersebut tetap backlog riset/desain, bukan implemented.

## 5. Keputusan performa dan kesulitan

**READY** = biaya metadata layak untuk placement terbatas dengan persiapan minimal; bukan approval impor, hasil visual review, atau jaminan FPS. **OPTIMIZE** = kandidat setelah pengurangan biaya. **REFERENCE ONLY** = referensi visual, tidak digunakan langsung runtime. **REJECT** = tidak cocok scope saat ini; original tetap disimpan.

| Aset | Keputusan | Kesulitan | Dasar teknis dan batas pengulangan |
|---|---|---|---|
| Batik bag | READY | Rendah | 4120tri/1primitive/1material; layak satu prop dekat, jangan scatter massal tanpa LOD dan review bentuk modern. Texture512 mungkin cukup dari kamera iso. |
| Candi Apit | OPTIMIZE | Tinggi | 75460tri/69876vertex; retopologi selektif dan bake relief, pertahankan profil puncak/tangga. Satu hero hasil optimasi, bukan modul koridor berulang utuh. |
| Candi Siwa | REFERENCE ONLY | Sangat tinggi | 1721636tri/16primitive/1juta vertex; perlu rebuild/bake, bukan decimate otomatis. HOLD provenance menghalangi integrasi meski berhasil dipangkas. |
| Golong Gilig | OPTIMIZE | Sedang | 64604tri/12primitive/3material tanpa texture; kurangi tessellation silinder/bola dan vertex splits yang tidak perlu. Prioritas identitas Jogja, satu landmark. |
| Gunungan wayang | READY | Rendah | 3780tri/2primitive/0,5MiB; kandidat dekorasi terbatas. Pertahankan siluet dan detail yang terbaca; hindari overdraw/lapisan tumpang tindih. |
| Keris | OPTIMIZE | Sedang | 6735tri/4material terlalu terfragmentasi untuk prop kecil berulang; gabungkan material dan gunakan LOD. Dekorasi saja, tidak mengganti empat senjata. |
| Keris2077 | REJECT | Sedang bila arah seni berubah | 6450tri bukan masalah utama;4texture1K/16MiB base dan emission kuat tidak sesuai identitas historis/low-poly dark fantasy saat ini. |
| Pemukul bonang | READY | Rendah | 2872tri tetapi4primitive/2material; layak satu set pajangan kecil; consolidate bila berulang, texture256–512 diuji sesuai screen size. |
| Joglo option2 | OPTIMIZE | Tinggi | 58464tri/46primitive/26material; gabungkan palet material dan pecah menjadi modul culling yang masuk akal. Satu struktur terbatas sesudah optimasi. |

Hasil: **3 READY / 4 OPTIMIZE / 1 REFERENCE ONLY / 1 REJECT**. Kandidat paling menjanjikan menurut provenance+biaya: Golong Gilig untuk identitas Jogja setelah optimasi, Gunungan untuk prop ringan, Candi Apit untuk arsitektur Prambanan setelah retopologi. “Menjanjikan” tidak mengklaim kualitas visual final yang belum ditinjau di DCC/Unity.

## 6. Hal belum terjawab dan approval

1. Konfirmasi identitas kreator Candi Siwa dan chain provenance; jangan mengganti kredit PATUNG secara diam-diam. AI tidak otomatis membatalkan lisensi, tetapi fidelity/rights input belum terselesaikan.
2. Pengguna memilih kandidat, batas perubahan siluet/warna dan penggunaan reinterpretasi fiksi. Pakem Yogya dari motif batik/keris/gunungan perlu rujukan tambahan jika hendak diklaim spesifik.
3. Tentukan GPU/API/perangkat minimum dan budget tambahan scene; saat ini tidak ada angka budget yang sudah diterima sebagai baseline.
4. Persetujuan terpisah untuk optimasi derivative, rute tool/importer, lalu integrasi scene. READY tidak melewati approval tersebut.
5. Inspeksi visual/skala/UV/normals, shadow/lightmap UV dan uji URP/render/import masih manual PENDING. Tidak ada Unity diluncurkan untuk audit.

## 7. Sepuluh audit gate

| Gate | Hasil | Bukti |
|---|---|---|
| 1 Semua file terinventaris | PASS | Rekursif9file, nama/byte/SHA256 di JSON |
| 2 Metadata model supported diekstrak | PASS |9GLB dense decoded, triangle/image/dependency diperiksa; UNKNOWN eksplisit |
| 3 Lisensi ditinjau | PASS |9metadata+9halaman, CC4.0 dan HOLD Siwa di manifest; bukan clearance semua aset |
| 4 Asal budaya diklasifikasi | PASS | A/B/C/D dengan ketidakpastian fidelity dan referensi |
| 5 Risiko performa diidentifikasi | PASS | Geometry/material/texture/primitive/repetition/URP, tanpa klaim FPS |
| 6 Rencana optimasi disiapkan | PASS | Dokumen integration plan, target tentatif per aset |
| 7 Placement lima region diusulkan | PASS | Semua region tercakup, gap Tamansari eksplisit |
| 8 Constraint preservasi gameplay | PASS | Integration plan memuat sistem, ruang aman dan verifikasi mendatang |
| 9 Kebijakan storage | PASS | Original tidak diubah; tanpa ekstraksi/copy/import/backup; metadata saja |
| 10 Dokumentasi selesai | PASS | Tiga deliverable, evidence metadata dan GDD/PDF tersinkron |

Marker audit berarti penilaian lengkap termasuk ketidakpastian dan penolakan. **Tidak berarti semua aset legal/teknis diterima, tidak menutup gate Phase19, tidak mengizinkan optimasi/import.**
