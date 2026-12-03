# Phase12C.4 — Living Dungeon Interior, lima stage

**Status: integrasi lima stage dan validasi otomatis selesai. Penerimaan visual/Play Mode manusia serta profiling Windows1920×1080 masih PENDING. Berhenti sebelum12C.5.**

## Baseline dan audit

Unity6000.6.4f1,URP17.6.0,proyek `D:/the hollow`. Dibaca laporan12C.1–12C.3,progress/state/roadmap,generator lima stage,prefab modular,collision,NavMesh,population,checkpoint,puzzle,boss dan kamera. Snapshot Assets/Packages/ProjectSettings sesuai final12C.3 (0mismatch). Evidence final gate/integrated/standalone12C.3 exit0 diverifikasi; kegagalan historis tidak disamarkan.

Backup byte-verified sebelum perubahan: **1.090 file**, `D:/HollowEnvironment12C4/Backup`. Original environment+monster: **5.219 file** di-hash;0unstable. Proses diperiksa sebelum implementasi: Unity Hub/licensing/service dan OpenCode, tanpa Unity Editor aktif atau CLI coding kedua yang terlihat. Pengamatan proses adalah snapshot, bukan jaminan terhadap semua writer eksternal. Tidak ada Git repository/commit.

`Evidence/Phase12C4/live-scene-audit.tsv` merekam objek Unity aktual kelima scene,komponen,referensi serialized,renderer/material,bounds,collision,light dan resident home/patrol; bukan hanya membaca generator. `project-baseline.json`,`external-baseline.json`,`process-preflight.json` menyimpan preflight. Baseline tidak dibuat ulang sesudah perubahan.

## Inventaris sumber aktual dan pemilihan

Inventaris rekursif **3.885 file environment**, exact path di `environment-files.txt`,jumlah ekstensi di `pack-summary.json`,teks lisensi lokal di `source-documents.json`.

| Sumber | Model FBX aktual | Keputusan |
|---|---:|---|
| Fantasy Props MegaKit Standard | 94 |18model,8texture;CC0 lokal Standard FREE |
| KayKit Dungeon1.1 FREE |422,dua export |1model+1palette;CC0 lokal |
| Kenney Graveyard5.0 |91 |6model+1palette;CC0 lokal |
| Kenney Modular Cave1.0 |40 |Tidak dipilih;modul cave tidak diperlukan untuk layout preserved;CC0 lokal |
| Kenney Particle Pack |193PNG+unitypackage |Tidak diimpor;partikel kecil bawaan cukup;CC0 lokal |
| Modular Dungeon Jan2018 |41 |Tidak dipilih;dokumen lisensi lokal tidak ditemukan |
| Stylized Nature Standard |136,dua export |4model;CC0 lokal |
| Ultimate Modular Ruins Aug2021 |92 |8model;CC0 lokal |
| Updated Modular Dungeon May2019 |48 |Tidak dipilih untuk menghindari duplikasi;CC0 lokal |
| rock_ground_4k.blend |1blend,2JPG,1PNG,1EXR |Tidak dipilih;provenance/lisensi lokal belum terverifikasi |
| dungeon_ambient_1.ogg |1OGG |Tidak dipilih;provenance/lisensi lokal belum terverifikasi |

**47 file sumber diimpor =37FBX+10PNG**, semuanya identik SHA-256 dengan original. Tidak ada impor package utuh,demo,script pihak ketiga,animasi baru atau monster baru. Exact source→destination di `selection.tsv` dan `integrity-manifest.json`. Tujuan `Assets/_Project/Art/LivingDungeon/`;37prefab wrapper di `Assets/_Project/Prefabs/Dungeon/LivingDungeon/`.

Model terpilih:
- Fantasy: `Table_Large,Chair_1,Bench,WeaponStand,Barrel,Crate_Wooden,Shelf_Simple,Bookcase_2,BookStand,Book_Stack_1,Scroll_1,CandleStick,Candle_1,Chain_Coil,Banner_1,Anvil,Workbench,Vase_Rubble_Medium`.
- Ruins: `Column_Round,Column_Round_Short,Wall_Broken,Arch_Gothic,Statue_Stag,Bricks,Skull,Pot1_Broken`.
- Graveyard: `altar-stone,bench-damaged,debris-wood,rocks,pillar-obelisk,detail-chalice`.
- Nature: `Fern_1,Grass_Wispy_Short,Rock_Medium_1,DeadTree_1`.
- KayKit: `floor_tile_big_grate`.

Unity probe mencatat bounds,vertex/submesh dan nama material semua37model dalam `model-probes.tsv`;MTL sumber diperiksa di `selected-material-mappings.txt`. Fantasy memakai trim Furniture/Metal/Props/Cloth BaseColor+Normal;halaman memakai parchment dan banner memakai burgundy pudar. Kenney/KayKit memakai palette sumber. Ruins memakai limestone bersama;Nature memakai moss/bark/stone. Normal map ditandai NormalMap,texture maksimum1024,mipmap+compression aktif. Semua mesh material URP/Lit. Perbedaan shader vertex-color sumber tidak direplikasi penuh;hasil warna buku/props disederhanakan.

Tidak ditemukan model crystal bernama demikian pada inventaris FBX. **Dekorasi resonansi memakai pillar-obelisk Kenney dengan material emissive**, bukan klaim telah mengimpor crystal cluster khusus. Stone wear256×256 dibuat secara prosedural oleh setup;tidak menggunakan material PolyHaven yang belum diverifikasi.

## Hasil per stage

**197 instance prop baru,25kelompok ruang,23emitter partikel**, di luar geometry/enemy existing. Instance bukan jumlah mesh/submesh/draw call. Exact posisi,scale,bounds,prefab di `final-placements.tsv`;angka install di `stageN-installation.json`.

| Stage | Prop | Kelompok | Emitter | Komposisi |
|---|---:|---:|---:|---|
| 1 Forsaken Gate |47|6|4|Awakening pos jaga;koridor pertahanan rusak;hall mess garrison;storage quartermaster dengan shelf/barrel/crate/workbench/anvil;gate barricade;passage vigil |
| 2 Drowned Halls |28|5|6|Flood-line entrance;service grate corridor;reservoir dengan broken masonry/kolom/akar/barel;maintenance lever chamber;drainage seepage |
| 3 Forgotten Archive |54|6|5|Catalogue desk;records shelves;reading desks dengan buku/scroll/candle;memorial stacks;sealed ritual study;jejak scribe di exit |
| 4 Broken Sanctum |36|4|3|Altar/chalice/votive chapel;broken oath approach;kolom,stag statue,banner dan gothic arch di perimeter arena;spent vigil passage |
| 5 Heart of Hollow |32|4|5|Petrified roots;fractured ritual approach;outer resonance obelisk/ruins;dua kelompok witness dekoratif mengapit ruang pilihan |

Layer1: scene-only surface material override pada floor/wall/pillar preserved,ditambah ruined masonry/arch/perimeter columns. Layer2:desk,rack,storage,shelf,altar. Layer3:barrel,bench,banner,statue,rocks. Layer4:books,scroll,candle,chain,bones,rubble. Layer5:motes/drips,flicker,pulse. Layer6:seluruh aktivitas resident12C.3 preserved. Posisi authored deterministic,tanpa random scatter/runtime generation.

Surface overrides:floor renderer **320/375/460/235/275**,wall/pillar renderer **440/415/440/280/280** untuk Stage1–5. Ini jumlah renderer kecil pada modul existing,**bukan tambahan floor tile baru**. Layout dan siluet prototype dasar masih tampak;overhaul ini adalah additive furnishing,surface dressing dan atmosfer,belum penggantian semua modul arsitektur dengan kit sculpted.

## Penempatan,clearance dan gameplay

- Kamera existing dari southwest `(-10,12,-10)`,Euler(40,45,0). Pilar sisi foreground dibatasi1,1m,sisi lain3,2m;prop umum maksimum3m. Furniture di sisi ruang;koridor sempit hanya detail tepi.
- Semua197prop **tanpa collider dan NavMeshObstacle**. Prefab collision existing,NavMeshData dan agent tetap identik;tidak perlu rebake. Non-blocking prop masih bisa ditembus bila pemain sengaja berjalan ke furniture tepi;collision fisik baru sengaja tidak ditambahkan.
- Perimeter arena Stage4–5 diuji renderer bounds di luarX±9,8m untukZ23–42. Banyak dekorasi arena berada di luar tembok collision existing sehingga sebagian tertutup tembok;ini melindungi arena tetapi membatasi dampak visual dari beberapa sudut.
- Resident home/patrol,aktivasi,EXP,enemy stats/player/combat/AI tidak diubah.13tipe/34penempatan tetap9/9/9/3/4.
- S1key(28,42),gate(0,46),checkpoint(0,0)/(4,28) preserved.
- S2leversX8/12/16,Z60;**II→I→III**,gate(12,66),checkpoint(12,50) preserved.
- S3symbol pedestalsX−4/0/4,Z76,memories,gatewayZ82,checkpointZ70 preserved.
- S4–5boss(0,34),approach checkpointZ20,gateZ42,reward danSeal/Release preserved.
- Automated stage suites menguji actual CharacterController/input movement,closed/open gate collision,NavMesh path,puzzle range/LOS,checkpoint/restart,boss phases dan transition. Resident suite menguji actual patrol/aggro/damage/parry/death/reset. Clearance capsule dan regression paths tidak membuktikan setiap animated limb bebas clipping dengan setiap prop.

## Pencahayaan dan kehidupan ringan

Directional existing diaturintensity0,88,cool fill(0,82;0,88;1);flat ambient per stage:fortress hangat kusam,reservoir teal,archive/core dingin. Tidak menambah point light;shadow/global URP settings preserved. Existing point lights6/6/10/2/2 mendapat flicker ringan96–100%base intensity,termasuk rune fill Stage3.

Satu `LivingDungeonAtmosphere` per scene,tick0,08detik,tanpa alokasi rutin/material clone.11renderer obelisk total memakai slow emission pulse via MaterialPropertyBlock.23emitter:Stage2drips,stage lain dust/magic motes;max16partikel/emitter,lifetime1,3atau4detik,rate3atau2/detik. Tidak ada particle collision,heavy simulation atau ambient audio baru. Candle berupa model kecil tanpa lampu per candle;kehangatan berasal dari torch existing. Motes tidak memakai sprite Kenney;partikel unlit kecil sederhana.

## Validasi nyata

Semua evidence `Docs/Evidence/Phase12C4/`;runner raw `D:/HollowEnvironment12C4/run.ps1`. Unity dijalankan Start-Process -Wait,dengan exit process direkam. Integrated timeout600detik.

| Pemeriksaan final | Result | Exit |
|---|---|---:|
| GateA |gate1-final-result.json|0|
| GateB |gate2-result.json|0|
| GateC |gate3-result.json|0|
| GateD |gate4-result.json|0|
| GateE |gate5-runtime4-result.json|0|
| Integrated |integrated-result.json|0|
| Setup |regression-SetupPlayModeCheck-result.json|0|
| Movement |regression-PlayerMovementChecks-result.json|0|
| Dungeon |regression-DungeonPrototypeChecks-result.json|0|
| Combat |regression-CombatChecks-result.json|0|
| EnemyAI/Parry |regression-EnemyParryChecks-result.json|0|

**Marker integrated nyata: `HOLLOW_LIVING_DUNGEON_12C4_CHECKS_OK`.**12C.2/12C.3 markers dan animation12B5A,player animation,combos,weapon styles/visuals,RPG,Memory,PuzzlePolish,Stage01–05,CoreAcceptance tetap lulus. Environmental checks memeriksaURP materials,height,arena bounds,absence collision/obstacles,new light budget,max particles,live flicker/live particles,room coverage serta captures.

**4campaign penuh,16scene handoffs,Seal2×/Release2×,275EXP**,keyboard/virtual DS4;20population-stage passes/92additional appearances. Campaign memakai fixture direct damage/invulnerability untuk progression,berbeda dari pengujian isolated actual melee/ranged damage/parry resident. Legacy precision fixtures menonaktifkan additional population untuk assertion exact damage;continuous campaigns dan resident tests mengaktifkannya. Tidak menyamakan fixture dengan natural player playthrough.

GateA final lulus sebelum installB,demikian seterusnya sampaiE. GateE awal gagal arena footprint batu kiri;dua percobaan repair belum memindahkan objek karena nama root prefab berbeda. Repair akhirnya memakai prefab asset path dan merekam transform override;gate5-runtime4 lulus. Tiga result gagal(exit1) tetap disimpan. Audit Python awal salah membaca propertyPath material yang diberi quote oleh Unity;parser dikoreksi berdasarkan diff aktual,tidak mengendurkan pemeriksaan gameplay. Shell loop standalone pertama berhenti akibat stale LASTEXITCODE setelah Setup exit0;empat suite sisanya dijalankan dengan child PowerShell dan seluruhnya exit0.

## Evidence gambar dan batas visual

25capture `stageN-roomM.png`,1280×720,memakai konfigurasiCamera.main,isometric orientation,ditargetkan ke kelompok ruang,tanpa fill light tambahan. Bukan capture Windows1080p. Contoh:

- [Fortress hall](Evidence/Phase12C4/stage1-room2.png)
- [Reservoir](Evidence/Phase12C4/stage2-room2.png)
- [Archive reading room](Evidence/Phase12C4/stage3-room2.png)
- [Sanctum perimeter](Evidence/Phase12C4/stage4-room2.png)
- [Hollow core](Evidence/Phase12C4/stage5-room2.png)

Capture menunjukkan detail furniture dan surface wear,namun ruang tengah masih luas,grid/prototype arches tetap jelas,warna label/checkpoint/gate masih kuat. Furnitur beberapa area kecil relatif terhadap ukuran ruang. Dekorasi luar arena sebagian tertutup tembok. Obelisk stylized bukan organic crystal field. Label dunia masih bisa mendominasi komposisi. Ini batas kualitas yang nyata;**automated PASS tidak berarti target "richly detailed" telah diterima secara artistik**.

## Preservasi dan file

Audit sebelum publikasi docs:9existing files modified,233added termasukmeta/folder,0deleted,0existing GUID changes.5.219external originals identik;881protected files identik;0gameplay YAML violations. Manifest akhir mencakup docs/evidence dan menyimpan exact changed/added paths.

Existing modified:4editor checkers (`Stage01Checks,EnemyVisualChecks,EnemyVarietyChecks,HumanoidAnimationChecks`) untuk hook/routing evidence;5campaign scenes untuk root dressing,material presentation overrides,ambient/directional lighting. Existing runtime scripts,prefabs,materials,NavMesh,Packages/ProjectSettings dan evidence historis tetap byte-identical.

New code: `Editor/LivingDungeonAudit.cs`,`LivingDungeonSetup.cs`,`LivingDungeonChecks.cs`;runtime `Scripts/Stage/LivingDungeonAtmosphere.cs`. New art47source copies,37wrapper prefabs,URP materials,generated stone texture,metas. Exact197placement ada di TSV. Dokumentasi ini,progress,state,roadmap dan evidence ditambahkan/diperbarui.

`integrity.py` membandingkan setiap existing scene object:perubahan hanya scene-root addition,ambient sky,directional color/intensity dan material-array overrides;original gameplay records tetap. Import bytes diverifikasi melawan external originals. Backup rollback tersedia;restore hanya path baseline yang berubah dan hapus hanya added paths setelah memeriksa work pengguna yang lebih baru.

## Performa dan manual acceptance

Mesh/material reuse,static batching flags,1024texture limit,no new lights,no new colliders dan max96particle capacity per scene adalah budget desain,**bukan hasil profil FPS**. Static batching dapat menambah memori;multi-material furniture/chain4904vertices/dead tree8350vertices dan banyak modul existing tetap berisiko draw-call/CPU. PropertyBlock pulse dapat mempengaruhi batching11renderer. Belum ada profiling player Windows1920×1080 padaRTX4050/16GB;tidak ada klaim60FPS,frame-time,p95/p99 atau target expo tercapai.

Semua berikut **PENDING**:
- [ ] Main lima stage dari kamera gameplay;nilai density,purpose/history dan cohesion dark-fantasy tiap ruang.
- [ ] Periksa ukuran furniture,book/page colors,banner,placement tepi dan readability candle/motes/drips/pulse.
- [ ] Periksa lighting di layar target;pastikan boss/telegraph,Spider/Horror dan interaction labels terbaca tanpa fill diagnostik.
- [ ] Berjalan,dodge,combat/backtrack pada setiap prop;cek visual penetration,grounding,wall clipping dan camera occlusion.
- [ ] Amati patrol/aggro/sleep/wake12C.3 dan capsule-vs-mesh clearance di furnished areas.
- [ ] Lalui key/gateS1,leverII→I→III,S3symbols,checkpoint,transition,reward dan kedua ending secara natural.
- [ ] Nilai perimeter boss yang tertutup tembok dan ruang arena tengah;pastikan target kepadatan artistik tercapai sebelum menyatakan visual accepted.
- [ ] DS4fisik dan keyboard playthrough.
- [ ] Profile Windows1080p RTX4050/16GB:CPU/GPU timings,p95/p99,batches/draw calls,GC,particles,spawn/death,scene load,memori full campaign. Simpan hardware/settings sebelum klaim performa.

Pekerjaan tersisa:manual visual/playability acceptance,profiling target hardware,dan perbaikan hanya bila hasil penerimaan menemukan masalah. Audio sumber lepas belum dipakai;lisensi/provenance belum selesai diverifikasi. **Tidak memulai12C.5.**
