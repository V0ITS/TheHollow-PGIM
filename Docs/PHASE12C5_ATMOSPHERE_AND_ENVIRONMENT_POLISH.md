# Phase12C.5 — Cinematic Atmosphere & Living Environment Polish

**Implementasi kelima stage dan validasi otomatis selesai. Audio BLOCKED. Penerimaan artistik, DS4 fisik, dan profiling target hardware PENDING. STOP sebelum12C.6.**

## Baseline dan audit aktual

Proyek `D:/the hollow`, Unity6000.6.4f1 / URP17.6.0. Otorisasi12C.5 menggantikan stop gate historis12C.4. Progress/state/roadmap dan laporan12C.1–12C.4 dibaca. Final hash Assets/Packages/ProjectSettings cocok dengan12C.4:0mismatch;11hasil final gate/integrated/standalone12C.4 exit0 diverifikasi beserta marker integrated.

Backup terlindungi **1.482file**, dibuat2026-10-26T18:57:10 di `D:/HollowAtmosphere12C5/Backup`;5.219external files di-hash;0unstable. Baseline tidak ditimpa. Snapshot proses menemukan Unity Hub/licensing, satu CLI OpenCode dan service;tidak ada Unity Editor atau writer kedua yang terlihat. Bukan pemantauan semua writer secara kontinu. Tidak ada Git repository.

`AtmosphereAudit.Run` membuka lima scene aktual, mengekspor seluruh hierarchy/components/materials/bounds/light/particles/resident/patrol dan serialized gameplay references. Exit0, `HOLLOW_ATMOSPHERE_PREFLIGHT_OK props=197`. Bukti `live-scene-preflight.tsv` dan `preflight-summary.tsv` mencakup seluruh197prop,25room groups,23emitter;populasi13tipe/34placement tetap. Audit menemukan meja sekitar0,51m tinggi,bookstand2,83m,beberapa bookcase menghadap belakang,serta point light oranye seragam padaStage2/5.

## Hasil per stage

| Stage | Lighting dan efek | Komposisi |
|---|---|---|
| 1 Forsaken Gate |Torch amber lebih lembut,cool ambient,highlight lokal mess/storage,dust dan satu emitter ember jarang |Meja dinaikkan ke sekitar0,76m;book/scroll/candle ikut naik;weapon rack lebih tinggi;chair/barrel/rubble sedikit diputar |
| 2 Drowned Halls |Blue-green point lights,highlight reservoir/lever chamber,drips berujung lembut dan fade |Grate dibuat lebih tipis/menyatu lantai;barrel/rubble diputar;rock/root/vegetation existing dipertahankan |
| 3 Forgotten Archive |Warm reading highlights,cool rune lights,dust dan blue ritual motes |Rak sisi positifX diputar180° agar sisi terbuka terlihat;rak foreground diturunkan30%;bookstand diturunkan46%;meja dinaikkan dengan detail tabletop;chair bervariasi |
| 4 Broken Sanctum |Ceremonial warm focal di altar dan arena,cool ambient,shadow lebih ringan,dust/ember jarang |Patung entrance diputar25° untuk menonjolkan siluet;perimeter/pilar/arch dan clearance arena dipertahankan |
| 5 Heart of the Hollow |Blue/violet point lights,focal descent/core,boss arena fill,magical motes;11pulse renderer existing keseluruhan tetap |Obelisk diputar±12°;struktur ritual,arena dan ruang pilihan dipertahankan |

Tidak menambah jumlah prop atau emitter. Exact perubahan per instance ada di `stageN-polish.tsv`;kolom before/after pada tabel tersebut dicatat setelah penyesuaian grup meja sehingga perubahan ketinggian tabletop harus dibandingkan juga dengan preflight/baseline. Original prefab links dan scene object IDs tetap.

## Lighting,material,URP

- Directional existing: intensity0,95(Stage1–3),1,05(Stage4–5),shadow strength0,72;warna cool neutral,Stage5 sedikit lebih biru. Arah lampu tidak diubah.
- Point existing: range9m,intensity3,1;ColdRuneLight1,6. Warna amber(1;0,68;0,38),Stage2(0,46;0,76;0,8),Stage5(0,53;0,56;1). Flicker12C.4 tetap.
- **Dua focal point light shadowless per scene**,10total. Intensity2,3/range7;arenaStage4–5 intensity3/range15,di(0,5,33). Total point light8/8/12/4/4. Tambahan ini untuk area furnishing/arena yang kurang mendapat cahaya,tidak ada shadow caster lokal baru.
- Flat ambient RGB Stage1(0,29;0,32;0,38),S2(0,26;0,34;0,36),S3(0,3;0,31;0,39),S4(0,31;0,33;0,39),S5(0,29;0,31;0,41).
-10material floor/wall clone scene-only mempertahankan warna stage;texture stone grain256² baru mengurangi garis gelap yang tercetak pada texture12C.4. Garis geometri antar modul tetap ada. Original material/texture tidak ditimpa.
- URP Forward,4additional lights/object,HDR,MSAA2,renderScale1,main shadows2048/distance40,SRP Batcher tetap. Renderer features kosong,postProcessData null,VolumeProfile kosong,scene Volume0. **Tidak mengaktifkan bloom/AO/exposure/color grading/fog/distortion** yang belum didukung setup aktual. Assets URP/Packages/ProjectSettings identik.

## Efek dan budget

23ParticleSystem existing tetap max16masing-masing:4/6/5/3/5. Material particle per stage memakai procedural soft-alpha64²,fade-in/out sepanjang lifetime. Dust/magic rate1,5/s,lifetime4s;ember0,8/s,lifetime2,4s;drips3/s,lifetime1,3s. Velocity naik ringan untuk motes/ember. Semua memakai scaled time;pause/resume diuji. Tidak ada fog sheet,water ripple,particle collision atau distortion baru. Obelisk pulse dan flicker tetap memakai controller12C.4.

## Kamera dan occlusion

`AtmosphereOcclusion` baru adalah **cutaway renderer diskret**, bukan material transparency fade. Kamera/controls/offset/Euler/FOV existing tidak diubah. Candidate hanya MeshRenderer arsitektur StoneWall/StonePillar atau dekorasi12C.4 dengan tinggi>0,65m;jumlah177/158/176/118/119. Gate,actor,floor,label dan effects tidak menjadi candidate.

Setiap0,1s,controller memeriksa ray kamera→torso actor hidup di sekitarEthan,expanded bounds0,35m. Renderer penghalang memakai `forceRenderingOff`;collider,NavMesh,GameObject dan material tidak diubah. Original forceRenderingOff disimpan diAwake dan dipulihkan saat tidak menghalangi,disable atau destroy. Array actor diperbarui0,5s;ini menimbulkan alokasi periodik dan perlu profiling. Tidak berjalan saat pause.

Gate setiap stage melakukan probe dengan kamera test sementara untuk memastikan renderer benar-benar tersembunyi lalu dipulihkan saat disable,material array identik;camera follow kemudian dipulihkan sebelum evidence. Capture utama selalu posisi kamera gameplay. Solusi ini melindungi torso actor;tidak menjamin seluruh projectile,weapon arc atau puzzle pada setiap sudut. Cutaway dapat terlihat pop dan membuat potongan arsitektur terlihat;perlu review manusia. Material asli tidak pernah dimutasi.

## Audio: BLOCKED

Pencarian rekursif menemukan satu audio: `D:/THEHOLLOWenvironment/dungeon_ambient_1.ogg`,1.626.352bytes. Metadata menyebut `Xiph.Org libVorbis I 20070622`, `Software=Adobe Soundbooth CS5 (XMPDocOpsTemporal:2008.08.26)`, `DATE=2013-08-29T13:37:43-04:00`. Tidak ada author,sourceURL,license atau attribution. Dokumen sumber lokal12C.4 tidak mengaitkan audio ini dengan lisensi pack. Pencarian web exact filename tidak menghasilkan verifikasi karena tool mengembalikan search cancelled. Nama file/software/date bukan bukti lisensi.

**Tidak diimpor/distribusikan.** Tidak ada ambience/music/audio system yang ditimpa. Pencarian script proyek tidak menemukan penggunaan AudioSource;pause existing memakaiStage01HUD.SetPaused/timeScale. Kualitas audio/crossfade belum dapat diterima atau diuji. `audio-audit.json` menyimpan metadata temuan;original audio hanya ada di lokasi sumber.

## Validasi aktual

Runner `D:/HollowAtmosphere12C5/run.ps1` memakaiStart-Process -Wait,menyimpan process exit dan markers dalamUTF8 JSON. Gate dilaksanakan sequential:installA→testA lulus→installB→testB→C→D→E.

| Pemeriksaan | Evidence result | Exit |
|---|---|---:|
| Preflight |preflight-result.json|0|
| Actual camera baseline |baseline-captures-final-result.json|0|
| GateA |gate1-final-result.json|0|
| GateB |gate2-result.json|0|
| GateC |gate3-result.json|0|
| GateD |gate4-result.json|0|
| GateE |gate5-result.json|0|
| Integrated |integrated-result.json|0|
| Setup |regression-SetupPlayModeCheck-result.json|0|
| Movement |regression-PlayerMovementChecks-result.json|0|
| Dungeon |regression-DungeonPrototypeChecks-result.json|0|
| Combat |regression-CombatChecks-result.json|0|
| EnemyAI/Parry |regression-EnemyParryChecks-result.json|0|

Marker nyata **`HOLLOW_ATMOSPHERE_12C5_CHECKS_OK`** hanya dikeluarkan setelah integrated chain dan checks atmosfer selesai. Juga lulus12C.2,12C.3,12C.4,animation12B5A/humanoid,combo,weapon styles/visuals,RPG,Memory,PuzzlePolish,Stage01–05,CoreAcceptance. **4campaign/16handoffs,Seal2×/Release2×,275EXP**,keyboard dan virtualDS4. Stage4 attacks/phases/reward dan Stage5 radialForgottenPulse,parry/dodge/phases/retry/two endings lulus.

Checks baru:counts/references/supported shaders/light budget,live particles/flicker,HUD pause/resume,intensitas/particle clock berhenti dan berjalan kembali,cutaway hide/restore/material identity,actual enemy/boss windup,enemy/projectile/boss viewport coverage,capture. Existing tests memeriksa range/LOS/puzzle/checkpoint/physical movement/closed gates/transitions. Viewport assertion bukan pengukuran kontras piksel;manual visibility masih diperlukan.

Campaign menggunakan direct damage/invulnerability fixture untuk progression;resident tests terpisah menguji actual patrol/damage/parry/death/reset. Capture memakai invulnerability dan teleportEthan ke lokasi authored untuk reproduksibilitas,AI tetap berjalan. Bukan natural full playthrough.

Kegagalan tersimpan:baseline capture pertama compiler error(enumBossState keliru,harusEnemyState),diperbaiki sebelum scene polish;GateA pertama gagalLiveParticles karena rate lebih rendah belum menghasilkan partikel pada waktu sampel lama. Checker kini menunggu maksimal120frame tambahan dan tetap mewajibkan live particle;ulang exit0. Tidak ada gate berikutnya dipasang sebelumA lulus. Audit preservation awal menandai737stripped MeshRenderer reference records sebagai komponen baru;setelah inspeksi YAML,parser memverifikasi link ke MeshRenderer prefab existing dan instance existing. Bukan737renderer baru.

## Evidence visual

`Docs/Evidence/Phase12C5/`: **18before +18after actual-camera images**,1920×1080,terdiri corridor/important room/active combat per stage,dua boss arenas,danStage3projectile. Before adalah scene12C.4 yang dicapture pada milestone ini,sehingga perbandingan posisi lebih tepat dibanding25room-centered clone camera lama. `captures.tsv` menyimpan camera transform/FOV.

| Stage | Corridor | Room | Combat |
|---|---|---|---|
|1|[lihat](Evidence/Phase12C5/after-stage1-corridor.png)|[lihat](Evidence/Phase12C5/after-stage1-room.png)|[lihat](Evidence/Phase12C5/after-stage1-combat.png)|
|2|[lihat](Evidence/Phase12C5/after-stage2-corridor.png)|[lihat](Evidence/Phase12C5/after-stage2-room.png)|[lihat](Evidence/Phase12C5/after-stage2-combat.png)|
|3|[lihat](Evidence/Phase12C5/after-stage3-corridor.png)|[lihat](Evidence/Phase12C5/after-stage3-room.png)|[lihat](Evidence/Phase12C5/after-stage3-combat.png)|
|4|[lihat](Evidence/Phase12C5/after-stage4-corridor.png)|[lihat](Evidence/Phase12C5/after-stage4-room.png)|[boss](Evidence/Phase12C5/after-stage4-boss-arena.png)|
|5|[lihat](Evidence/Phase12C5/after-stage5-corridor.png)|[lihat](Evidence/Phase12C5/after-stage5-room.png)|[boss](Evidence/Phase12C5/after-stage5-boss-arena.png)|

Capture merender **Camera.main** yang mengikutiEthan,tidak membuat clone/recenter kamera atau diagnostic fill. Target rendertexture1920×1080,aspect16:9 dipulihkan setelah capture. World labels masuk gambar;IMGUI HUD overlay tidak termasuk Camera.Render. Bukan screenshot standalone player atau bukti FPS. File inherited `stageN-roomM.png` masih room-centered camera;enemy closeup inherited memakai diagnostic fill dan **bukan bukti lighting12C.5**. Gunakan hanya `before-*`/`after-*` untuk penilaian atmosfer.

## Preservasi dan file

Audit sebelum docs:7existing berubah(5scene,2editor checks),43added termasukmeta. **0deleted,0existing GUID changes,0gameplay YAML violations;1.272protected files dan5.219external files identik;0external added**. Final manifest mencakup laporan/progress/state/roadmap/evidence.

Modified code: `Editor/LivingDungeonChecks.cs` (routing12C.5 dan bounded live-particle wait),`Editor/Stage01Checks.cs`(new hook/marker). New:`Editor/AtmosphereAudit.cs`,`AtmosphereChecks.cs`,`AtmosphereSetup.cs`,`Scripts/Stage/AtmosphereOcclusion.cs`. Art baru:`Art/Atmosphere12C5` berisi10surface materials,5particle materials,2procedural textures. Existing runtime gameplay scripts,camera script,prefabs,NavMesh,original art/materials/URP,packages dan evidence12C.1–12C.4 tetap byte-identical.

Scene changes hanyalighting/ambient,material overrides,transform decorative props,ParticleSystem presentation,danroot dengan2lights+occlusion controller. Parser membandingkan semua existing YAML records;gameplay/colliders/AI/puzzle/ending objects tetap. ParticleSystem existing diperbolehkan sebagai presentation-only component;ini bukan pembuktian semua field particle secara semantik. NavMesh tidak direbake. Arena clearance±9,8m diuji inherited checker. Exact paths/hashes di `integrity-manifest.json`/`final-file-hashes.json`. Rollback backup tersedia;cek work pengguna terbaru sebelum restore.

## Batas visual dan performa

Hasil lebih terang,grain lebih lembut,reading furniture lebih proporsional,dan warna stage lebih terpisah. Namun scene masih jelas memakai modul prototype,ruang kosong besar,label/marker cyan/ungu mendominasi,danboss sangat gelap pada sebagian sisi. Perimeter arena sebagian di balik tembok. Tidak menyatakan target richly detailed/cinematic telah diterima secara artistik. Stage2/5 flame mesh torch tetap oranye meski illumination dingin;ini perlu review art direction. Water surface tetap sederhana,tanpa ripple. Candle belum punya flame/light individual. Pulse existing dipertahankan,tanpa distortion tambahan.

Budget:dua shadowless lights tambahan/scene,max16particles/emitter,shared materials,tick occlusion10Hz,actor refresh2Hz. Risiko:URP4lights/object dapat membatasi kontribusi focal saat overlap;cutaway loop118–177candidates,array actor allocation2Hz,static batching interactions,soft-alpha overdraw dan extra local lighting perlu profiling. **Tidak ada hasil profilingRTX4050/16GB atau klaim60FPS.**

## Manual acceptance — seluruhnya PENDING

- [ ] Nilai atmosphere/art direction lima stage dan comparisonbefore/after;tentukan apakah density/ruang kosong masih perlu revisi.
- [ ] Periksa warm/cool contrast,torch mesh dingin vs flame oranye,siluetEthan/enemy/boss di layar target.
- [ ] Periksa skala meja/chair/bookstand/rak,grounding,tabletop alignment,clippingmonster/props dan komposisi altar/obelisk.
- [ ] Berjalan/dodge/backtrack dekat pilar/tembok/rak;cek cutaway popping,restore setelah disengage,pause,resume,disable,restart dan scene transition.
- [ ] Uji projectile,weapon arc,telegraphLastWarden/ForgottenPulse pada semua sisi arena secara natural.
- [ ] Uji key/locked gateS1,II→I→III,S3symbols,checkpoint,MemoryEcho,reward,Seal/Release;pastikan labels/interactions terlihat pada sudut nyata.
- [ ] Audio:tetapBLOCKED sampai author/source/license exact diverifikasi;quality/loop/crossfade/pause belum diterima.
- [ ] Main denganDualShock4fisik dan keyboard.
- [ ] Build/profileWindows1920×1080 RTX4050/16GB:CPU/GPU,p95/p99,draw calls,GC,overdraw,memori,loads dan seluruhcampaign;rekamsettings/hardware sebelum klaimFPS.

**STOP setelah12C.5. Tidak memulai12C.6.**
