# Phase15D — Visual, animation & audio polish

**Review 7 November 2026 — polish aman terimplementasi;9/10gate PASS, audio PARTIAL/BLOCKED.**13suite aktual diterima Unity/wrapper0; acceptance penuh tidak diberikan dan marker tidak diterbitkan. Scene utama `Assets/_Project/World14E/FiveRegions.unity`; Unity6000.6.4f1/URP. Manual quality acceptance tetap NOT TESTED. GDD belum final.

## Baseline dan checkpoint
- Baseline14F diverifikasi sebelum perubahan: closing23hash, dependency reconstruction dan inherited14E valid. Baseline immutable15D selesai exit0,5.787entri eksternal cocok; `Docs/Evidence/Phase15D/baseline.json`.
- Tidak ada Git; manifest scoped menjadi pembanding preservasi. Tidak membuat clone/backup atau mengubah evidence historis.
- Audit Editor aktual `audit-01`: Unity/wrapper0,112.31s; source before/after identik.115clip,0Animation Events,195material termasuk68package defaults (127Assets:119URP/Lit+8URP/Particles/Unlit),3AudioClips,0controller,0mixer; URP HollowURP aktif. TSV rigs mencakup bone mapping/takes, references mencakup seluruh scene/prefab,lights/particles/audio sources. Tidak menyimpan scene.
- Resume: `regression-01-review.json` mencatat9gate PASS dan audio PARTIAL; pengadaan audio berlisensi dan manual quality review diperlukan sebelum full acceptance. Stop15D,tidak otomatis maju ke15E.

## Inventaris dan kompatibilitas (source inspection + audit Unity)
| Kebutuhan | Coverage existing / keputusan |
|---|---|
| Idle/walk/run | MaleRanger Humanoid, manual PlayableGraph; Quaternius idle/walk/jog +8Kevin directional run. Tidak ada sideways/backwards walk khusus. |
| Basic Sword/Guardian Blade | Sword A/B/C mengikuti clock combo; Guardian memakai style Sword. |
| Greatsword/Battle Axe | Procedural bind-relative; belum ada full compatible skeletal chain terintegrasi. |
| Wide Slash/Echo | Procedural; jangan mengganti dengan clip Sword yang tidak sesuai. |
| Dodge | Procedural; kandidat Roll1.467s tidak cocok dengan dodge.25s. |
| Parry | Sword_Block hybrid dan correction dua tangan;100ms buffer/.20s active/.25s recovery/1s cooldown harus tetap. |
| Hit/death Ethan | Procedural; source take Hit_Chest/Death01 bukan bukti clip imported atau retarget tervalidasi. |
| Boss attacks | Warden valid Generic: Idle_swordRight/Walking/Death, hit dan attack null; UpperArm.R fallback. Unremembered valid Generic: Idle/Walk/HitReact/Death/Punch; Pulse fallback. |
| Boss phase transition | Gameplay dua fase existing; dedicated animation belum dibuktikan. |

Quaternius local CC0. Kevin Standard Unity Asset Store EULA, bukan CC0; local license/seat restrictions tetap. EMBERHOLD FREE license mengizinkan penggunaan game/modifikasi, bukan redistribusi standalone. Tidak mengunduh paket baru.

## Audio audit awal dan missing assets
Project hanya mempunyai3OGG UI: panel open/close/confirm. Sumber lokal EMBERHOLD mempunyai24UI cues, bukan rekaman combat/ambient/music. HUD existing mempunyai satu lazy AudioSource, volume.18, mengikuti listener volume; suara menu sengaja dapat berbunyi saat pause. Belum ada mixer atau pengaturan volume khusus yang ditemukan.

Footsteps, sword/heavy impact, parry/dodge, enemy/boss attacks, phase stingers, dungeon ambience, boss music dan ending music **belum tersedia/terintegrasi**. Tidak mengklaim coverage ini selesai. Pengadaan aset sesuai lisensi memerlukan persetujuan; pekerjaan aman yang independen boleh berlanjut.

## Hasil presentasi yang diimplementasikan
- **Ethan:** mempertahankan idle/walk/8directional run dan Sword/Guardian combo yang telah ada; explicit event suppression dan recoil hit lebih halus. Tidak mengklaim full heavy/dodge/death skeletal coverage. Attachment existing tidak dipindah.
- **Combat:** satu penulis warna aktif saat EncounterFeedback tersedia, dodge muted-blue.12s; hit/parry success/failure dan defeat existing tetap. Swing ribbon/sparks existing dipakai ulang. Tidak ada duplicate particle emitter atau camera shake baru.
- **Boss:** telegraph existing bertambah terang/lebar.06→.12 mengikuti remaining windup, termasuk Pulse orange non-parryable; fase kedua visual lift maksimum.06m selama pause existing. Death clip/hit fallback dan ending transition existing terjaga. Verifier merekonstruksi seluruh source LastWarden original setelah menghapus tiga baris presentation, membuktikan body AI/damage/timing/balance tidak diedit.
- **Environment:** geometry,scale,material,37lights/1shadow dan warna region tetap byte-identik. Forsaken warm/cool abandoned,Drowned cold,Archive magical,Sanctum warm ceremonial,Heart violet focal existing dipertahankan. Tidak menambahkan aset/postprocessing/shadow. Perbaikan cutaway memberi efek langsung pada visibility geometri existing.
- **Memory/UI:** cue konfirmasi UI dan journal notice3s setelah pickup sukses. Konten journal dan input/focus tidak diubah; tidak menambahkan fragment cerita atau mekanik journal.

## Coverage yang ditunda
- Dedicated heavy/Wide Slash/Echo/dodge/hit/death Ethan; dedicated Warden attack/hit,phase transition dan Unremembered Pulse clips. Source takes yang belum imported bukan coverage tervalidasi.
- Gameplay SFX, ambience, boss/ending music. UI confirm pickup bukan pengganti audio diegetic; perlu aset yang sesuai dan lisensi terverifikasi sebelum integrasi berikutnya.
- Penilaian artistik/perangkat fisik/Windows performance tetap manual. Tidak ada klaim kualitas gerak,clipping senjata,atau sound mix lulus dari batch tests.

## Preservasi
Scoped manifest:5.379baseline files,5.356unchanged,23allowlisted modifications,0deleted;608unique GUID termasuk2file Editor baru. Seluruh24scene,67prefab,79FBX,3OGG,87standalone material,606existing meta dan1InputActions byte-identik.195material audit mencakup subassets dan68package defaults sehingga berbeda dari87file.mat. Packages/ProjectSettings/geometry/lisensi/aset imported tidak diubah.5.787entri eksternal cocok pada final external verification. Original GDD template utuh.

Enam harness regression hanya berubah routing15D; original assertions direkonstruksi byte-for-byte. Body gameplay LastWarden direkonstruksi identik setelah tiga baris visual dihapus. PlayerCombat/ParrySystem/Health/WorldSession/checkpoint/ending source tidak berubah. Tidak ada duplicate asset atau scene clone.

## Memory/performance instrumentation
Audit semua115clip:44.050.873bytes;15clip player3.635.664bytes. Ini asset inspection census, bukan resident gameplay memory. Focused runtime setelah Memory pickup:56loaded AnimationClips/22.682.553bytes,3AudioClips/122.508bytes,120materials,23ParticleSystems,1AudioSource. Sebelum audio lazy-load:0AudioClip/0AudioSource. Tidak ada clip/material/particle/light baru; tambahan runtime audio berasal dari3UI clips existing yang kini dimuat saat pickup juga. Selisih beberapa ratus bytes animation antara run bukan imported asset tambahan.

Perbandingan memakai fresh regression journey dengan driver14F yang sama; Heart load reference79.524ms,allocated486.12MB,reserved1.00GB,37lights/1shadow. Fixed simulation wall-frame interval bukan FPS Windows; quality/performance release belum diterima.

### Fresh journey `regression-01-journey`
| Metrik |14F accepted |15D fresh |
|---|---:|---:|
| Heart load ms |79.52356|80.50394|
| Allocated final bytes |486.121.535|491.660.722|
| Reserved final bytes |1.004.740.608|1.273.241.600|
| Wall median/P95 ms |2.5963/4.2674|1.8591/3.6331|
| Wall samples |16.939|16.939|
| Renderers/enabled |4.934/4.648|4.934/4.648|
| Lights/shadow |37/1|37/1|

Heart load+0.98ms(+1.23%),allocated+5.54MB(+1.14%). Reserved+268.50MB(+26.72%) adalah peningkatan nyata pada pengukuran Editor dan **belum dijelaskan sebagai regresi cosmetic atau allocator reservation**. Tidak mengklaim optimisasi atau budget Windows lulus; perlu profiler Windows/Editor comparable untuk atribusi reservation. Tidak ada imported asset/mixer/particle/light tambahan. Frame wall lebih rendah bukan bukti FPS meningkat.

Repeat `performance-02` Unity/wrapper0,52.62s: Heart71.0578ms,allocated491.536.676bytes,reserved1.273.241.600bytes,median/P951.7976/3.4211ms,16.939samples,census identik. Reserved increase konsisten pada dua proses; penyebab belum teratribusi. Full phase acceptance juga menunggu tindak lanjut profiling ini,selain missing audio dan manual quality.

### Regresi dan diagnosis F
Batch `regression-01` selesai dengan wrapper1 karena suite terakhir integrated-legacy gagal pada `ATMOSPHERE_FAILED: Actual occluder hidden`;12suite sebelumnya Unity/wrapper0. Fixture AtmosphereChecks memindahkan kamera tanpa mengarahkannya ke target. Dengan offscreen filtering, fixture itu tidak menjamin target terlihat. Koreksi satu baris `camera.transform.LookAt(target)`; seluruh assertion tetap. Retry `integrated-fix-01` Unity/wrapper0,88.97s. Aggregate verifier exit0 menghasilkan status parsial,bukan full acceptance.

Verifier15D merekonstruksi fingerprint source sebelum koreksi fixture satu baris untuk menerima12hasil fresh sebelumnya; runtime/aset/config sama persis dengan retry. Tidak perlu menjalankan ulang12suite yang tidak berubah. Original integrated failure dan seluruh log tetap disimpan. Koreksi verifier Python encoding UTF-8 juga dicatat: default Windows decoding sempat mengubah representasi em-dash saat rekonstruksi hash,source LastWarden sendiri terbukti identik di luar3baris visual.

## Milestones
### Accepted actual Unity suites
| Suite |Unity exit|Wrapper exit|
|---|---:|---:|
|15D focused,7assertion groups|0|0|
|14A foundation|0|0|
|14B connection|0|0|
|14C three-region|0|0|
|14D four-region|0|0|
|14E five-region,19scenarios|0|0|
|14E lifecycle|0|0|
|14F journey,15scenarios|0|0|
|15A dark UI|0|0|
|15B attack/parry|0|0|
|Combat|0|0|
|EnemyParry|0|0|
|Integrated legacy retry|0|0|

Journey16.894rows,route Forsaken→Drowned→Archive→Sanctum→Heart→Sanctum→Archive→Drowned→Forsaken,single6authority set. Fixture survival invulnerability,NavMesh stance selection dan pre-ending snapshot eksplisit sama dengan14F; bukan playthrough manusia. Parry32timing rows termasuk16accepted recovery,8extended rows (4buffered/4rejected),observed buffer sekitar50ms≤100ms,pose16.666ms; gameplay.20/.25/1 tetap.

Log memiliki pesan licensing token unavailable danD3D info queue unavailable dari lingkungan Editor; tidak menyebabkan exit gagal pada accepted runs. Tidak ada compile/runtime exception/assert failure pada accepted logs. Audit/failed-run logs tetap tersedia untuk reproduksi.

### Checkpoints
| Milestone | Status |
|---|---|
| A Audit | PASS audit aktual exit0; gap kompatibilitas tercatat |
| B Character/combat | PASS focused `character-01`, Unity/wrapper0,29.38s |
| C Boss presentation | PASS `boss-01`, Unity/wrapper0,26.37s; telegraph intensity/width mengikuti windup, phase visual lift.06m |
| D Environment/lighting/camera | PASS `environment-03` Unity/wrapper0,25.36s; camera reacquire/offscreen filtering;37lights/1shadow |
| E Audio/Memory/UI | PASS integrity `memory-audio-01`,Unity/wrapper0,26.41s; gameplay/ambient/music gap eksplisit |
| F Regression/preservation |13accepted fresh suite results Unity/wrapper0 termasuk integrated retry; aggregate0,9PASS/1PARTIAL; preservation PASS |

### Checkpoint B
Graph Ethan kini menonaktifkan Animation Events secara eksplisit; clip existing seluruhnya0events. Recoil hit procedural meluruh selama.18s existing, tanpa state lock baru. CombatFeedback menyerahkan penulisan warna ke EncounterFeedback existing saat aktif; dodge cue.12s ditangani owner tersebut sehingga tidak tertimpa. Tidak menambah clip/rig/controller/material/partikel. Timings gameplay tidak diedit. Focused scene lima region memeriksa Avatar,15clip player,attachment,4weapon attack→parry,dodge dan kembali locomotion.

### Checkpoint D — defect dan retry
`environment-01` Unity/wrapper1: reflection probe menemukan `view` null pada occlusion additive. Controller sebelumnya hanya mencari Camera.main di Awake lalu selamanya Restore/return bila kamera belum aktif. Perbaikan melakukan reacquire pada tick10Hz existing, bukan membuat kamera. `environment-02` memverifikasi seluruh controller memakai kamera shared, blocker di depan/di belakang target,restore dan37lights/1shadow. Run gagal dipertahankan sebagai diagnosis.

`environment-02` Unity/wrapper1 pada assertion semua kandidat nonnull: generator koneksi menghapus endcap untuk portal, meninggalkan beberapa slot null; runtime sudah skip null. Probe diperbaiki untuk mencatat slot itu dan memeriksa seluruh renderer hidup bukan actor. `environment-03` PASS; detail `occlusion.txt`. Tidak menghapus/mengubah scene demi memenuhi test.

### Checkpoint E
HUD existing berlangganan `StageInteraction.OnInteracted` secara idempotent saat BindWorld/enable dan unsubscribe disable. Hanya MemoryEchoPickup berhasil yang memicu existing `ui_confirm` (cue UI, bukan suara diegetic baru) serta toast3s simulation-time. Restore/publish memory bukan trigger,duplikat pickup tidak berbunyi. AudioSource tetap satu milik HUD,volume.18 dan listener-volume respected; menu pause cue existing tetap. Tidak menambah manager atau aset audio. Manual mendengar tetap wajib.

## Manual acceptance checklist — seluruhnya NOT TESTED
- Ethan idle, delapan arah, foot sliding, hit/death dan respawn;4weapon attachments, combo, Wide Slash/Echo, dodge serta attack→parry.
- Warden dan Unremembered: anticipation,3pattern/Pulse, phase transition, defeat dan Seal/Release tetap terbaca.
- Lima region maju/balik: silhouette low-poly, jalur tidak tertutup, player/enemy/Memory visibility, kamera/cutaway tanpa pop mengganggu.
- HUD HP/EXP/Echo/boss, inventory/equipment/journal/objective/pause/ending; keyboard/mouse dan DS4 fisik.
- Dengarkan audio pada perangkat aktual, pause/unpause, master volume/mute dan pengulangan; pisahkan audio UI tersedia dari gap soundtrack/combat.
- Windows target frame pacing, load/memory; fixed-simulation Editor timing bukan FPS Windows.

### Prosedur manual yang dapat dilanjutkan
1. Buka `Assets/_Project/World14E/FiveRegions.unity`, Play. Uji idle/8arah dan4weapon pada jarak kamera gameplay; periksa tangan,weapon clipping,foot sliding,instant opener serta recovery→parry. Catat device,region,weapon dan tindakan saat masalah terjadi.
2. Berjalan Forsaken→Drowned→Archive→Sanctum→Heart lalu kembali. Periksa cutaway dinding pada player/enemy,portal,null-slot yang sengaja tersisa,dan transisi cahaya. Pastikan aktor offscreen tidak menyebabkan dinding terlihat hilang.
3. Lawan kedua boss tanpa fixture invulnerability: telegraph mendekati impact,orange Pulse,phase lift,hit,defeat,dan pilihan Seal/Release. Pastikan motion baru tidak memberi kesan timing hit berbeda.
4. Ambil Memory Echo baru: dengar satu cue konfirmasi UI,lihat journal notice,buka journal. Coba duplicate/pause/restart/restore; tidak ada cue pickup palsu. Dengarkan pada master volume normal dan mute. Combat/ambient/music belum ada dan harus dicatat sebagai gap,bukan “lulus audio”.
5. Review HP/EXP/Echo/boss/objective/inventory/equipment/journal/pause/ending pada resolusi target dan DS4 fisik. Catat PASS/FAIL per butir; seluruhnya masih NOT TESTED di laporan ini.

## Acceptance policy
Gate audio integration penuh tetap **PARTIAL/BLOCKED** karena kebutuhan combat/ambient/music belum terintegrasi. Integrity suara UI/Memory yang tersedia telah lulus focused test, tetapi tidak menggantikan kebutuhan tersebut. Verifier agregasi menggunakan status `PARTIAL_BLOCKED_AUDIO_ASSETS` dan `markerEmitted:false`. Acceptance manusia terpisah; tidak menerbitkan marker15D penuh pada pekerjaan parsial.

## Batas akhir
Tidak ada permanent disk save/load, Phase15E atau release packaging. Semantik checkpoint berbeda=commit, checkpoint sama bukan autosave, ending confirm bukan commit tetap. Stop setelah15D; tunggu persetujuan berikutnya.
