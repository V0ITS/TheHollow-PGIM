# Phase 14B — First Physical World Connection

**Forsaken Gate ↔ Ancient Drainage Descent ↔ Drowned Halls: implementasi dan Gate B1–B8 otomatis selesai. Penerimaan manual masih pending. STOP setelah 14B.**

Unity 6000.6.4f1 / URP 17.6.0; proyek `D:/the hollow`, target Windows PC. Hasil ini adalah prototype production-region di Editor, bukan Windows build atau integrasi lima region.

## Baseline dan preservasi

Audit Phase14/14A, progress/state/Expo, ownership/lifecycle, StageTravel, Stage01/02, population, checkpoints, navigation, camera dan cutaway dilakukan sebelum implementasi. 144 hash source/scene cocok terhadap manifest terverifikasi14A. Proses awal dan pemeriksaan lanjutan hanya menemukan CLI OpenCode+service, tanpa Unity/agen penulis kedua. Tidak ada Git repository.

`Docs/Evidence/Phase14B/baseline.json` mencatat 2.771 file. `rollback-source.zip` berukuran 697.358 byte, diuji CRC dan hash setiap entry. Rollback berada di dalam proyek. Scene asli tidak pernah disimpan oleh generator; lima scene/GUID serta seluruh existing prefab/material/NavMesh/animation assets dipertahankan. `preservation.json` dan `verify.py` membuktikan file terlindungi serta 5.347 file external identik, tanpa penghapusan. Perubahan existing regression hanya routing capture14B, assertion lama tetap. Snapshot bootstrap sebelum cladding juga disimpan sebagai `.unity.txt`.

Rollback: tutup Unity; bandingkan manifest perubahan, pulihkan hanya file existing yang diubah dari ZIP, dan karantina file baru14B sesuai daftar `added` setelah meninjau pekerjaan lebih baru. Jangan mengekstrak seluruh ZIP secara membabi buta di atas perubahan lanjutan. Original scenes dan legacy build configuration tidak perlu dipulihkan karena byte-identik.

## Arsitektur aktual dan cara membuka

Buka `Assets/_Project/World14B/FirstConnection.unity`, lalu Play.

- Bootstrap: satu Ethan, Camera/AudioListener, PlayerInput, HUD, WorldSession, directional light dan koridor.
- `ForsakenRegion.unity`: turunan scene produksi Stage01; geometry/layout, gate/key, tiga LostSkeleton, enam resident definitions, checkpoints, props, particles dan local lights dipertahankan.
- `DrownedRegion.unity`: turunan Stage02; rooms/flooding, tiga MireCrawler, enam GiantSpider resident definitions, puzzle/reward/Memory/checkpoints dipertahankan.
- Roots region dimuat inactive, diikat dengan API typed `ProductionRegion.Bind`, baru diaktifkan. Referensi lokal serialized tetap; shared player/Memory/EXP recipients diikat eksplisit. Tidak ada runtime SerializedObject rebinding.
- Original player/camera/HUD/global directional copies dibuang hanya pada scene turunan. Stage01RpgSession legacy tidak ikut turunan.
- `WorldSession` tetap pemilik checkpoint snapshot dan atomic player+regional restore. StageTravel campaign asli tetap berfungsi.

## Koordinat, koridor dan NavMesh

| Bagian | Transform dunia |
|---|---|
| Forsaken root | `(0,0,0)` |
| Drowned root | `(0,-4,84)` |
| Portal Forsaken | z62, lantai y0 |
| Portal Drowned | local z−2 → world z82, lantai y−4 |
| Descent | sekitar 20m panjang, turun4m, lebar lantai4,6m |

Root translation memindahkan geometry, collider, trigger, checkpoint dan authored actors bersama. Absolute resident homes dan arena limit dikonversi; patrolOffset tetap vektor relatif. Enemy Awake mencatat spawn setelah relokasi. Detail `coordinate-audit.tsv`.

Hanya dua endcap portal turunan dibuka. Ramp mempunyai collider kontinu dan overlap lantai di ujung. Fasad memakai StoneWall/StoneWallLow/Pillar produksi; foreground rendah membantu keterbacaan Ethan, wet drain menandai peralihan. Collider struktur tetap penuh. Finishing lantai masih sederhana dan butuh penilaian artistik manual.

NavMesh produksi turunan dibake ulang setelah endcap dibuka, kemudian `EncounterNavigation` mendaftarkan data dengan root position/rotation. Original registrations tetap memakai jalur lama. Koridor mempunyai bake sendiri dan dua link dua-arah lebar3m: `(0,0,60)↔(0,-.4,64)` dan `(0,-3.6,80)↔(0,-4,84)`. Path z59→z86 lengkap; raycast support tiap0,5m z60–86 dan agents/checkpoint ground lulus. Disable/unload melepas registration.

Musuh tidak dimaksudkan mengikuti pemain sepanjang koridor: authored/resident batas Forsaken z56, Drowned z160; region noncurrent menolak target, patrol dan serangan serta membersihkan owner projectiles. Lunge dibatasi dan path destination di-clamp. Perbaikan urutan `ResetPath` lalu `isStopped=true` diperlukan agar stop agent benar-benar bertahan. Nilai damage dan parry window tidak diubah.

## Progression, streaming dan presentation

Key tetap memerlukan inspect gate; gate unlock dan exit Stage1 harus selesai sebelum passage seal membuka. Completion world-mode tidak menjalankan legacy travel/freeze. Entry Drowned z>83, return Forsaken z<80; hysteresis mencegah pergantian di setiap frame. Player identity sama sepanjang rute.

Kedua region dipreload dan **tetap loaded selama traversal biasa**, tanpa Single replacement, fade atau teleport. Reload hanya API pengujian terkontrol `ReloadSecond`: menolak current region, concurrent request, checkpoint pin, unresolved combat/projectiles. Pinned checkpoint tidak demand-load atau fallback ke spawn lain.

Initial bootstrap mengaktifkan player setelah region pertama siap; region kedua dimuat sebelum traversal. Production reload fixture dengan pause aktif memverifikasi HP, EXP, potions, energy, invulnerability, player position dan pending StageTravel tidak berubah; equipment/Memory/reward tetap konsisten. Suite14A mengulang pemeriksaan kontrak input/pause/arrival dan duplicate registration yang lebih rinci.

Satu directional light dan ambient diblend smooth z62–84. Local lights/particles dipertahankan. Camera follow tetap; per-frame displacement/framing diuji sepanjang jalan dan kembali, cutaway candidates koridor memakai AtmosphereOcclusion existing. Screenshot diperiksa; tidak mengklaim audit occlusion artistik menyeluruh dari screenshot. Tidak ada global Volume tambahan.

## Checkpoint, reward dan combat

Rute nyata: Forsaken spawn→hall→inspect gate→storage/key→gate→exit→descent→Drowned→kembali Forsaken. Rute berikutnya memasuki Drowned lagi. Trigger entrance checkpoint awalnya menolak commit karena tersentuh sebelum region menjadi current; world-only OnTriggerStay sekarang mencoba commit lagi, dengan dedup stable handle di WorldSession.

Death/respawn Drowned, checkpoint pin, rollback sebelum hadiah, II→I→III, IronSword satu buah/equip, real Memory pickup, post-reward commit/respawn, safe unload/reload Drowned, reentry dan death sesudah reload lulus. Snapshot memulihkan key/gate Stage1, puzzle/reward Stage2 dan player bersama. Single regional subscription tetap; unloaded objects dihancurkan. B6 memanggil API lever/reward langsung untuk mengisolasi state, bukan mengklaim seluruh puzzle dimainkan melalui tombol interact.

B7 menggunakan aktor produksi LostSkeleton, MireCrawler, SkeletonKnight dan GiantSpider: real windup/timed parry, dodge, basic, Wide Slash, tiga langkah combo, death, EXP (pada actor dengan reward component), population defeat dan checkpoint restore. SkeletonArcher produksi benar-benar menembakkan projectile dan merusak HP; guard koridor/noncurrent menghentikan path/patrol/projectile.

Fixture combat sengaja mengisolasi musuh lain, menempatkan Ethan di encounter dan mereset HP/aktor antar subtest. Ledger EXP stable mencegah reset fixture menggandakan hadiah. Ini bukti fungsi combat additive, **bukan** penerimaan balancing/natural survival. Traversal mendapat invulnerability1000s khusus tes; combat menghapusnya. Semua placement terjadi setelah bukti traversal kontinu, tidak dipakai menyeberangi koridor pada bukti B3/B5.

## Hasil tes dan exit aktual

| Run | Hasil | Exit |
|---|---|---:|
| `connection-final-17` | B1 ownership; B2 spatial/nav; B3 physical walk; B4 progression; B5 backtracking; B6 state/respawn; B7 production combat | 0 |
| `foundation-regression` | Phase14A positive lifecycle/state suite | 0 |
| `legacy-integrated-02` | Stage01–05, RPG/Memory, puzzle, combat/combo, animation/parry13A.1, environment/population/atmosphere, legacy campaign | 0 |
| `legacy-SetupPlayModeCheck` | setup/PlayMode | 0 |
| `legacy-PlayerMovementChecks` | movement/input | 0 |
| `legacy-DungeonPrototypeChecks` | dungeon/navigation | 0 |
| `legacy-CombatChecks` | combat | 0 |
| `legacy-EnemyParryChecks` | AI/parry/dodge/projectile | 0 |
| `verify.py` | B8 manifests, original scenes/assets/GUID/external, rollback, required exits/markers | 0 |

Riwayat tidak disembunyikan: connection01 hanya B1–B5 exit0;02 checkpoint trigger exit1;03 expectation pin setelah auto-activation exit1;04 nested enumerator fixture reload exit1;05 B1–B6 exit0;06 EXP assertion tidak memperhitungkan defeat lebih awal exit1;07–15 boundary investigations exit1 (drift local avoidance, resident limit1000, fixture isolation dan urutan stop agent);16 B1–B7 exit0;17 final cladding/camera/video exit0. Legacy-integrated pertama exit1 karena folder capture routing baru belum tersedia; runner diperbaiki, kedua exit0. Semua log/result tetap tersedia. Licensing startup/Curl teardown messages dicatat, bukan exception gameplay pada run final.

## Bukti Play Mode

Direktori `Docs/Evidence/Phase14B/connection-final-17/`:

- `continuous-automated-traversal.mp4`: **47,27 detik**, H.264640×360,709frame/15fps; sampling setiap frame simulasi keempat pada timestep60Hz. Kamera dirender dari PlayMode aktual selama seluruh route storage/gate/descent/return, tanpa montage atau transform relocation. Ini waktu simulasi; bukan rekaman performa realtime/manual.
- `traversal-latest.tsv`: frame,world position,region,grounded,unscaled delta; tiap langkah diperiksa displacement<0,35m.
- `Captures/01-*`, `05-descent-*`, `06-backtrack-*`: posisi/entry/return aktual.
- `08-respawn-drowned`, `09-respawn-after-reload`: successful checkpoint restore.
- `10-parry-*`, `11-defeat-*`, `12-production-projectile`: combat fixtures produksi.
- Ownership tunggal dibuktikan assertion B1 dan identity sepanjang rute; screenshot kamera bukan hierarchy/global-count proof tersendiri.

PNG kamera tidak menyertakan IMGUI HUD. Label combat/respawn berbeda dari uninterrupted traversal. Rekaman kontinu mencakup traversal/backtracking; combat dan respawn memakai PNG.

## Performa dan batas validasi

Final Editor run:3loaded scenes,5active EnemyBrain pada pengukuran akhir sesudah fixture defeats (run awal6),10active ParticleSystems; allocated memory459.527.136byte (~438,2MiB); first-region load737,37ms, second109,81ms; max observed unscaled delta saat walking488,29ms. Detail `runtime-metrics.json`. Sampling menangkap overhead Editor, camera.ReadPixels/PNG/video pipe dan loading, memakai fixed simulation timestep. Nilai ini **tidak membuktikan60FPS**, bukan GPU/Windows player benchmark, dan bukan peak memory.

Keterbatasan: kedua region resident; belum streaming otomatis/demand checkpoint recovery; IDs authored berdasarkan urutan posisi dan resident berdasarkan index (harus dimigrasi jika layout diubah); belum persistent disk save. Prototype scenes belum masuk build settings, jadi executable Windows belum dinyatakan siap. Entrance/corridor telah berjalan, namun seluruh ruang Stage2 belum dilalui manual dalam world-mode. Stage03–05 tetap legacy dan tidak diintegrasikan.

## Manual acceptance checklist dan Phase14C

- [ ] Buka bootstrap, lakukan key/gate/traversal/backtracking sendiri tanpa invulnerability fixture.
- [ ] Nilai camera clipping, foreground wall collision/cutaway, visibility musuh, lighting transition dan rasa arsitektur drainage.
- [ ] Mainkan puzzle II→I→III dan Memory/IronSword melalui input normal, equip, bolak-balik dan restart.
- [ ] Checkpoint kedua, death/respawn, combat alami dekat batas; keyboard dan DS4 fisik.
- [ ] Profile Windows build pada hardware target, termasuk frame-time percentile/load/memory; konfigurasi scene build khusus prototype dahulu.

Fondasi teknis dua-region sudah layak menjadi baseline perencanaan Phase14C setelah persetujuan pengguna. Ekspansi berikutnya tetap membutuhkan audit binding/koordinat/NavMesh konten tujuan dan penyelesaian manual acceptance yang relevan; hasil14B bukan jaminan semua region otomatis aman. **Phase14C tidak dimulai.**
