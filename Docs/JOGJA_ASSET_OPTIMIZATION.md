# Jogja Cultural Asset Optimization — Stage 2

**Review16November2026: PARTIAL / toolchain-dependent work BLOCKED.** Tidak ada marker kesiapan optimasi. Phase19 tetap **8 PASS / 2 BLOCKED**. Stage2 berhenti setelah persiapan material lossless; tidak ada Phase20 atau integrasi gameplay.

## Baseline dan toolchain

Baseline sebelum operasi lulus: sembilan original126715888byte cocok SHA256 inventory; semua hash di `Evidence/jogja_asset_audit_check.json` cocok pada awal Stage2.1282file source dan seluruh payload Builds/Development serta Builds/Phase19QA cocok baseline191. Original acceptance-closing-check.json tetap SHA25681545e43632c75476c5335ef07fe510ce3bae66d6c8cde82c18ba9b4cc63ffb6. Semua dokumen wajib telah dibaca. Evidence lisensi embedded/manifest tersedia. Audit check lama dipertahankan sebagai evidence historis; hash dokumen yang diperbarui Stage2 tidak diharapkan sama dengan hash review lama setelah pekerjaan.

Deteksi dilakukan sebelum restart server15November; dilanjutkan16November tanpa instalasi atau mengulang pekerjaan yang telah selesai:

- PATH: Python dan Node tersedia; Blender, gltf-transform, gltfpack, assimp, meshlabserver tidak ditemukan (Get-Command exit1 karena command yang hilang).
- Direktori relevan Blender Foundation pada C:/D:, `D:\Folder Installs Blender`, dan C:\Program Files\MeshLab tidak menghasilkan executable. Registry uninstall HKLM native/WOW6432Node dan HKCU tidak menemukan Blender/MeshLab. Portable lokasi lain UNKNOWN; versi Blender UNKNOWN.
- Python existing: NumPy, Pillow dan SciPy tersedia. bpy, pymeshlab, open3d, trimesh, fast_simplification, meshoptimizer, pygltflib tidak tersedia. Tidak membuat environment baru.
- npm global inventory exit0: tidak ada CLI glTF/mesh optimizer. Package manifest/lock dan pencarian source tidak menemukan importer glTF/mesh simplifier; pencarian package-cache `*gltf*` tidak menemukan paket.
- Unity executable terdeteksi `D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe`, product version **6000.6.4f1_12bfff696524**. URP17.6.0 existing. Editor **tidak diluncurkan**, karena tidak ada rute GLB import/conversion existing yang terbukti. Tidak menyusun importer ad hoc sebagai pengganti validasi.

**Kemampuan yang kurang:** simplifier mesh yang mempertahankan UV/normals/siluet dengan inspeksi render; converter format yang didukung Unity atau importer glTF kompatibel Unity6000.6/URP. Ketiadaan ini memblokir target low-poly dan validasi Unity, bukan alasan mengklaim optimasi yang belum terjadi.

## Operasi aktual dan inventaris hasil

Perintah: `python Docs/prepare_jogja_stage2.py`, **exit0**. Script memproses urutan A1,A2,B1,B2,B3,C1,C2. Aset excluded hanya diperiksa hash; tidak diparsing ulang untuk optimasi, diekspor atau diimpor.

Safe operation: cocokkan **semua properti material kecuali name**, termasuk extras bila ada. Hanya material identik yang disatukan; indeks material primitive dipetakan ulang. Nama/index lama dipertahankan sebagai aliases di metadata perubahan. Tidak meratakan warna atau menyamakan roughness yang berbeda. Tidak ada simplifikasi, resize image, weld mesh export, penghapusan vertex, split module, atau koreksi skala otomatis.

| Aset | Triangle awal→hasil | Reduksi | Material awal→hasil | Hasil |
|---|---:|---:|---:|---|
| Golong Gilig |64604→64604|0%|3→2|Derivative material-only; target8000–15000 BLOCKED |
| Candi Apit |75460→75460*|0%|1→1|Metadata/scan diagnostics; target12000–25000 BLOCKED |
| Gunungan Wayang |3780→3780*|0%|2→2|Metadata preparation; geometry dipertahankan, visual PENDING |
| Pemukul Bonang |2872→2872*|0%|2→2|Metadata preparation; geometry dipertahankan, scale PENDING |
| Batik Bag |4120→4120*|0%|1→1|Metadata preparation; geometry dipertahankan, scale PENDING |
| Joglo option2 |58464→58464|0%|26→23|Derivative material-only; target15000–30000 BLOCKED |
| Keris |6735→6735*|0%|4→4|Metadata preparation; material berbeda dipertahankan |

`*` Tidak ada export baru untuk lima aset tersebut; nilai hasil menunjukkan source tetap, bukan optimized artifact. Prioritas target mengikuti instruksi Stage2 yang menggantikan target usulan Stage1. Primitive Golong tetap12 dan Joglo46; pengurangan material records tidak membuktikan draw-call turun.

Output terkontrol **`D:\TheHollowJogja\Optimized`**, hanya:

| File | Byte | SHA256 |
|---|---:|---|
| `golong_gilig_material_prepared.glb` |4887736|`99bfa021d3bf1fc29031e70f79827ed25dda8f76fdce42a28eed0ecea1ee1336` |
| `rumah_joglo_indonesia__option_2_material_prepared.glb` |5205620|`ce887b80067cb06e474da1aaf06293c5bee12fb422edcf7c9ecfd4e8c306830e` |
| `ATTRIBUTION.md` |1671|Hash di final check |

Total derivative GLB **10093356byte**; output termasuk credit **10095027byte (9,627 MiB)**. Original tetap126715888byte; total root sekarang **136810915byte**,12file. Output sedikit lebih besar karena metadata provenance/perubahan; tidak mengklaim penghematan storage. Tidak membuat salinan seluruh koleksi atau texture extraction. Lima aset tanpa perubahan tidak diduplikasi.

## Pemeriksaan integritas dan metadata

Evidence `Evidence/jogja_stage2_preparation.json` memuat source/output SHA256, kreator/lisensi/sumber, texture metadata, material mapping dan diagnostic per primitive. Derivative diuji decode ulang dengan parser audit existing: triangle/indices/buffer bounds/image decode lulus. **BIN payload byte-identical**, primitive attributes/indices identik; seluruh node transform, scene, accessor, UV, normal dan image identik. Semua properti rendering material sebelum/sesudah setara pada setiap primitive. Ini bukti lossless data, bukan screenshot atau acceptance artistik.

Diagnostic adjacency memakai exact-position welding hanya dalam memori untuk penghitungan, tidak pada output. Berlaku per primitive; near-coincident points/cross-primitive contacts tidak disatukan. Connected component dan boundary bukan otomatis cacat.

- **Golong:** mesh9 memiliki32766tri dan mesh10 memiliki30722tri; mayoritas beban berada di dua mesh tersebut. Enam primitive geometry-identik ditemukan (mesh2–7), tetapi belum dijadikan instances. Perlu inspeksi peran/profil sebelum mengurangi tessellation.
- **Apit:** primitive0 memiliki5komponen (terbesar70368tri),3446boundary edges; primitive1 memiliki34komponen (terbesar3814tri),896boundary edges. Tidak ada edge >2faces pada pengujian exact-position ini. Kandidat scan islands/open surfaces perlu inspeksi: tidak dihapus karena bisa relief/struktur sah. Fidelity puncak tetap terbatas oleh cakupan scan pembuat.
- **Gunungan:** dua primitive masing-masing satu komponen tanpa boundary pada tes ini; semua normal nonzero. UV finite; tekstur JPEG256×512 tidak memiliki alpha. Material OPAQUE/doubleSided dipertahankan. Arah gambar/normals belum dibuktikan visual.
- **Bonang:** dua pasang primitive geometry-identik; transform berbeda tetap dipertahankan. Bukan alasan menghapus salah satu pemukul. Texture JPEG1K, normal nonzero.
- **Bag:**9komponen/86boundary edges terhitung; tali/badan dapat memang terpisah. Texture PNG1K tidak diubah; motif Yogya tidak diklaim.
- **Joglo:** tiga pasang geometry-identik (11/19,41/44,42/45). Four identical material records9/11/14/16 dikonsolidasi menjadi satu. Edge>2faces terhitung8masing-masing pada mesh29 dan38; inspeksi sebelum modularisasi/merge. Roof/support hierarchy tetap.
- **Keris:** material berbeda tidak digabung; mesh3 memiliki12edges>2faces pada diagnostic exact-position. Diperlukan visual review/bake plan sebelum material atlas. Tidak ada perubahan sistem senjata.

Default-scene transformed extents (X,Y,Z), **unit koordinat source, bukan ukuran dunia yang telah disahkan**:

| Aset | Extent |
|---|---|
| Golong |2,000 /8,199 /2,000 |
| Apit |7,703 /12,498 /11,734 |
| Gunungan |0,587 /1,354 /0,026 |
| Bonang |134,760 /30,814 /264,740 |
| Bag |25,015 /21,588 /9,338 |
| Joglo |1,654 /1,282 /1,416 |
| Keris |1,246 /1,965 /0,157 |

Perbedaan ekstrem menghalangi klaim scale benar. glTF menggunakan meter secara konvensi, tetapi exporter/source dapat salah skala; jangan menormalisasi berdasarkan tebakan. Rujukan ukuran fisik/orientasi harus disetujui dan diuji di scene terpisah.

## Material/texture dan spesifikasi berikutnya

Semua texture image byte-identical, tidak ada resize/compression. Estimasi RGBA8 base Golong0, Apit8, Gunungan0,5, Bonang4, Bag4, Joglo12, Keris2MiB; total kandidat **30,5MiB**, mip penuh sekitar40,67MiB sebelum compression/overhead. VRAM Unity UNKNOWN. OPAQUE/doubleSided tidak diubah.

URP: baseColor sRGB; AO/metallic/roughness linear; smoothness=1−roughness membutuhkan packing benar, bukan salin kanal tanpa konversi. Apit/Keris memakai KHR_materials_specular; faithful mapping perlu importer/converter yang mendukung atau material review. Jangan paksa single-sided pada bidang tipis. Tidak ada shader/material Unity yang sudah dibuat.

Rencana ketika tool tersedia: Golong simplifikasi selektif dua mesh terpadat menuju8–15k; Apit inspeksi islands/scan dan retopologi/bake menuju12–25k; B props geometry tetap lalu kalibrasi/visual check; Joglo modul atap/support dalam hierarchy ringkas menuju15–30k, reuse geometry tanpa split file berlebihan; Keris material atlas hanya dengan validasi detail. Bandingkan original/derivative pada kamera dan framing sama1280×720. Tidak memaksakan target bila merusak silhouette.

## Gate Stage2

| # | Gate | Status | Alasan |
|---|---|---|---|
|1|Baseline preservation|PASS|Original/source/build baseline cocok; final recheck dipin |
|2|Toolchain detection|PASS|Lokasi/tool existing diperiksa; kemampuan missing eksplisit |
|3|Priority A optimization|BLOCKED|Tidak ada triangle reduction/silhouette render; simplifier tidak tersedia |
|4|Priority B preparation|PARTIAL|Metadata/UV/bounds/normal tersedia; scale dan texture orientation belum visual validated |
|5|Conditional asset optimization|PARTIAL|Joglo26→23material; mesh/module reduction dan Keris consolidation belum dilakukan |
|6|Material/texture compatibility|PARTIAL|Lossless dedup/data valid; URP rendering belum diuji |
|7|Isolated Unity import|BLOCKED|Tidak ada importer/converter existing yang terverifikasi |
|8|Visual/technical validation|PARTIAL|Structural diagnostics PASS; screenshot/Unity inspection/benchmark belum tersedia |
|9|License/cultural provenance|PASS|Credit embedded+sidecar; excluded tetap original; klasifikasi tidak diubah |
|10|Documentation/storage preservation|PASS|Dua laporan, manifest/GDD, minimal derivative; original/build dilindungi |

**4 PASS / 4 PARTIAL / 2 BLOCKED.** Tidak mengeluarkan `HOLLOW_JOGJA_ASSET_OPTIMIZATION_READY`. Tunggu path tool existing atau persetujuan terpisah untuk menyediakan toolchain. Kedua derivative belum disetujui sebagai low-poly runtime assets. Integrasi region tetap menunggu tahap/approval selanjutnya.
