# Phase18 — Hasil Playtest Manusia

Review 10 November 2026 — directive Phase19: **Stage B: SKIPPED BY USER — NOT TESTED.** Pemilik proyek secara eksplisit melewati playtest manusia dan mengotorisasi pengembangan teknis Phase19. Tidak ada bukti tester, waktu penyelesaian, pendapat, skor, atau sign-off manusia yang diberikan. Seluruh kategori manusia di bawah tetap NOT TESTED; gameplay, DS4fisik, visual, listening dan Expo tidak dinyatakan PASS. Formulir/handoff dipertahankan untuk penggunaan mendatang; bukan penghalang otomatis untuk Phase19. Tidak ada laporan hasil Stage B atau penerimaan manusia. Catatan handoff sebelumnya di bawah adalah riwayat.

Status per item: **PASS / PARTIAL / FAIL / NOT TESTED / BLOCKED**. PASS di formulir ini adalah penerimaan manusia dan wajib nama/ID tester nyata, tanggal dan bukti pelaksanaan. PARTIAL berarti hanya sebagian cakupan telah benar-benar diuji; BLOCKED memerlukan alasan. Durasi dicatat dari jam nyata, termasuk bantuan, kematian dan jeda; jangan menyalin waktu journey otomatis.

## Gate manusia dan baseline handoff — bukan hasil playtest

10 November: sebelum perubahan dokumentasi,10/10gate Stage A PASS,52hash penutupan cocok,315payload build dan1227source/assets/settings identik. Build17build02 tetap; fingerprint `eed5fc3e71fb0886649e24ad451ed56b11364fc8d854857fe59c3e044b44ee56`. EXE SHA256 `437691663c5fb21231524f4886e60a10b1841f13e42fbbc93ee39fbd827930cd`. Bukti Stage A asli dipertahankan; formulir/status/GDD berikutnya sengaja diperbarui, bukan drift runtime. Tidak ada laporan Stage B hasil pengujian yang dibuat.

Sebelum menerima hasil, minta tester mengonfirmasi enam hal dengan catatan nyata: launch EXE normal, kontrol Ethan dengan input fisik, combat tanpa QA invulnerability, percobaan progres normal, evaluasi visual/audio, serta observasi yang benar-benar dialami. **Keenamnya belum terverifikasi.** Automated journey, virtual pad dan screenshot skrip tidak memenuhi gate ini.

Mulai keyboard/mouse di `D:\the hollow\Builds\Development\TheHollowBelow_Development.exe` tanpa QA flags; ikuti `PHASE18_EXPO_QUICK_START.pdf`. Kirim hasil parsial yang nyata bila baru sesi A; jangan mengisi area yang belum dikunjungi. Jangan memakai grant Editor untuk mengatasi akses senjata pada sesi normal.

### Cakupan region dan encounter manusia

| Region / encounter | Status | Tester / waktu / progres terakhir / bukti |
|---|---|---|
|Forsaken Gate — gate/key/exit|NOT TESTED|—|
|Drowned Halls — tiga tuas/reward/exit|NOT TESTED|—|
|Forgotten Archive — tiga fragmen/simbol/exit|NOT TESTED|—|
|Broken Sanctum — Warden/Guardian Blade|NOT TESTED|—|
|Heart — Unremembered|NOT TESTED|—|
|Seal — preview/confirm pada keadaan sah|NOT TESTED|—|
|Release — run sah atau rollback/refight nyata|NOT TESTED|—|

### Audit akses senjata (inspeksi sumber, bukan pengujian manusia)

- Mekanik/style Greatsword dan Battle Axe implemented. `Assets/_Project/Editor/WeaponStylesSetup.cs:18-27,52-68` mendefinisikan item `weapon.demo-greatsword` / `weapon.demo-battle-axe` dan menu **Grant Demo Weapons (Play Mode)**. Menu tersebut Editor-only, bukan UI executable normal.
- `Assets/_Project/Editor/DarkUIChecks.cs:103-106` secara eksplisit menyuntikkan item hanya untuk fixture; suite senjata/combat juga menggunakan grant QA. HUD menampilkan **owned equipment only**, bukan menyediakan acquisition.
- Pencarian GUID kedua item di seluruh `.unity`, `.prefab`, `.asset` di Assets tidak menemukan referensi konsumen. Jalur penambahan inventory runtime yang ditinjau: `PlayerRpg.ResetSession` memberi startingWeapon/potion, `Stage02Progress.TryCollectSword` memberi Iron Sword, `Stage04Progress.TryCollectSword` memberi Guardian Blade. Tidak ditemukan jalur perolehan normal Greatsword/Axe pada baseline ini.
- Sword: Rusty Sword awal pada FiveRegions; Iron Sword reward puzzle Drowned. Guardian Blade reward setelah Warden, harus dikoleksi/equip. Jalur existing dipertahankan.
- **Keputusan desain diperlukan:** tetap demo/QA-only dengan pembatasan cakupan yang disetujui, atau tentukan jalur player-facing melalui persetujuan terpisah. Tidak ada pickup/progres baru ditambahkan. Human test B07 tetap NOT TESTED; akses normal kedua item menjadi blocker cakupan yang sudah diketahui, bukan bug yang dilaporkan tester.

### Catatan Expo dan performa yang harus diisi tester

| Pengukuran aktual | Nilai / bukti |
|---|---|
|Setup: mulai–selesai / durasi|—|
|Launch–dunia siap / durasi loading|—|
|Demo: mulai–selesai / durasi aktif / konten tercapai|—|
|Jumlah interaksi gagal / langkah dan lokasi|—|
|Bantuan presenter: isi / kapan / durasi|—|
|Reset/relaunch: mulai–siap / durasi|—|
|Stall startup / perpindahan region / combat / boss (pisahkan)|—|
|Alt-tab/fokus hilang / audio glitch / input latency|—|
|Memori proses awal–akhir + waktu/metode ukur jika tersedia|—|

Hitch1816.26ms dan focus-correlated stalls tetap OPEN. Jangan menilai pengamatan subjektif sebagai pengukuran frame time; sertakan metode/log jika ada. Simpan Player.log sebelum relaunch dari `%USERPROFILE%\AppData\LocalLow\The Hollow Below\THE HOLLOW BELOW\`. Tidak ada waktu/sampel Windows baru pada handoff ini.

## Catatan sesi (isi saat pelaksanaan)

| Field | Nilai |
|---|---|
| Sesi A / B / C, tester, observer, tanggal | — |
| Pengalaman game sejenis; izin pencatatan observasi | — |
| Build label / EXE SHA256 | — |
| CPU / GPU aktual / API / driver / Windows / power mode | — |
| Resolusi / quality / display scaling / monitor | — |
| Keyboard/mouse atau DS4 model + USB/BT + perangkat terdeteksi | — |
| Headphone/speaker / volume / lingkungan | — |
| Waktu launch / dunia tampil / mulai bermain / selesai | — |
| Durasi total / aktif / pause / kehilangan fokus | — |
| Mulai dari region/checkpoint / berakhir di region/checkpoint | — |
| Kematian / retry / bantuan presenter (jenis dan waktu) | — |
| Bukti log / screenshot / catatan observasi | — |

## SESSION A — First Impression

Mulai fresh launch. Berikan quick-start; jangan menunjukkan solusi atau memegang kontrol. Tanyakan apa yang dipahami, bukan mengarahkan jawaban. Catat observasi sebelum memberi bantuan; jika buntu, tawarkan hint dan rekam waktu/isinya. Tidak wajib menjangkau region berikutnya.

| ID | Observasi dan pertanyaan netral | Hasil | Temuan / bukti / waktu |
|---|---|---|---|
|A01|Launch sampai dunia tampil; pemain tahu karakter/lokasi awal?|NOT TESTED|—|
|A02|WASD/stick, kamera mengikuti, occlusion, tabrakan; bagian mana membingungkan?|NOT TESTED|—|
|A03|Baca HUD/objektif dan prompt; apa tujuan berikutnya menurut pemain?|NOT TESTED|—|
|A04|Enemy pertama: mengenali windup, basic/heavy/dodge; bisa menjelaskan kena damage?|NOT TESTED|—|
|A05|Parry sukses/gagal, interaksi gate/kunci, jarak prompt; bantuan yang diperlukan?|NOT TESTED|—|
|A06|Ukuran/kontras teks pada1280×720 dan monitor demo; input/UI mudah dibedakan?|NOT TESTED|—|
|A07|Pernyataan pemain tentang kesan awal (kutip verbatim, jangan parafrasa menjadi pujian)|NOT TESTED|—|

## SESSION B — Gameplay and Progression

Gunakan gameplay normal tanpa QA arguments, invulnerability, teleport, direct damage, injected equipment, atau snapshot fixture. Mulai fresh atau lanjut sesi hidup yang dicatat. Lewati semua prerequisite secara sah. Jangan menghapus bantuan dari catatan durasi. Hentikan bila crash/progresi terblokir; laporkan, bukan memaksa PASS.

| ID | Yang harus diamati | Hasil | Temuan / bukti / waktu |
|---|---|---|---|
|B01|Forsaken: periksa gate sebelum kunci, unlock dan jalan ke Drowned|NOT TESTED|—|
|B02|Drowned: baca clue, coba/reset puzzle, reward dan exit|NOT TESTED|—|
|B03|Archive: tiga Memory Echo, Journal/clue, puzzle simbol dan exit|NOT TESTED|—|
|B04|Checkpoint berbeda, kematian normal, respawn dan Restart rollback; kontrol pulih|NOT TESTED|—|
|B05|Semua seam maju/balik; collider/floor/camera/HUD/audio konsisten|NOT TESTED|—|
|B06|Sword basic/heavy/Wide Slash/dodge/parry; Echo Counter setelah unlock/energi|NOT TESTED|—|
|B07|Greatsword dan Battle Axe: hanya bila akses sah ditemukan; jika tidak, catat BLOCKED akses loadout, bukan lulus otomatis|NOT TESTED|—|
|B08|Skeleton, Crawler, Wisp: bedakan ancaman, projectile dan damage|NOT TESTED|—|
|B09|Warden: kedua fase, telegraph/defeat, ambil dan equip Guardian Blade|NOT TESTED|—|
|B10|Heart/Unremembered: kedua fase, Pulse dikenali sebagai tak bisa diparry, defeat|NOT TESTED|—|
|B11|Catat waktu per region/boss, retry, bantuan, freeze dan progres akhir|NOT TESTED|—|

## SESSION C — Presentation and Endings

Gunakan progres sah ke lokasi yang dinilai. Jika belum tercapai, catat NOT TESTED/BLOCKED dan alasannya. Seal dan Release dinilai melalui run sah terpisah atau rollback checkpoint/refight yang benar-benar dilakukan. Jangan menyatakan tersedia autosave sesudah boss.

| ID | Yang harus dinilai manusia | Hasil | Temuan / bukti / waktu |
|---|---|---|---|
|C01|Footsteps saat jalan/berhenti, floor vs area basah; fallback hard-floor dicatat|NOT TESTED|—|
|C02|Light/heavy impact, parry sukses/gagal, dodge: timing, volume, clipping|NOT TESTED|—|
|C03|Tiga enemy, boss warning/Pulse, phase/defeat: terdengar di tengah cue lain?|NOT TESTED|—|
|C04|Ambience/exploration loop, sambungan loop, balance, pause/resume; headset dan speaker|NOT TESTED|—|
|C05|Seal/Release stinger; dedicated boss/ending music memang belum tersedia|NOT TESTED|—|
|C06|Silhouette Ethan/enemy, low-poly/lighting lima region, camera cutaway, UI720p/1080p|NOT TESTED|—|
|C07|Animasi empat style yang dapat diakses, attack/parry/dodge/death/respawn dan boss phase|NOT TESTED|—|
|C08|Memory/Journal: enam refleksi, clue asli, scrolling, Forgotten Promise kontekstual, environment|NOT TESTED|—|
|C09|Seal: preview/cancel/confirm, jelaskan konsekuensi menurut pemain tanpa diberi jawaban|NOT TESTED|—|
|C10|Release: run/rollback sah, preview/confirm, pemahaman konsekuensi|NOT TESTED|—|
|C11|DS4USB dan BT jika tersedia: semua aksi, disconnect/reconnect, fallback keyboard|NOT TESTED|—|
|C12|Rute demo kandidat: interaksi yang benar-benar tercapai, waktu total termasuk setup/reset; layak untuk slot Expo yang ditentukan?|NOT TESTED|—|

## Laporan temuan (isi hanya untuk kejadian nyata)

- ID / severity / tester / tanggal: —
- Build/hash / region/checkpoint / input/GPU: —
- Langkah reproduksi bernomor: —
- Expected / actual / attempts / waktu / evidence: —
- Ucapan tester verbatim dan observasi observer (pisahkan): —
- Dugaan penyebab (belum terbukti) / root cause terverifikasi: —
- Status: NOT TESTED; keputusan triage/perbaikan/regresi/retest: —

Severity: CRITICAL crash/progres/ending rusak; HIGH kendali rusak/stall berat/telegraph menghalangi bermain; MEDIUM readability/audio nonblocking; LOW kosmetik. Perubahan balance butuh persetujuan. Hanya defect reproducible critical/high atau presentasi low-risk terbukti boleh dikoreksi dengan bukti, root cause, regression dan rebuild bila runtime berubah.

## Sign-off Stage B — sepuluh kategori wajib

| Domain | Status | Tester / tanggal / bukti |
|---|---|---|
|1. Startup dan basic controls|NOT TESTED|—|
|2. Combat dan defense|NOT TESTED|—|
|3. First-region progression|NOT TESTED|—|
|4. Five-region progression|NOT TESTED|—|
|5. Enemy dan boss gameplay|NOT TESTED|—|
|6. Weapon accessibility|NOT TESTED|—; akses normal Greatsword/Axe belum tersedia dari audit, keputusan desain diperlukan|
|7. UI dan narrative / kedua ending|NOT TESTED|—|
|8. Audio dan visual quality|NOT TESTED|—|
|9. Runtime stability|NOT TESTED|—|
|10. Expo demo suitability|NOT TESTED|—|

DS4fisik USB: **NOT TESTED**; Bluetooth: **NOT TESTED**; ketersediaan perangkat: belum dilaporkan. Keyboard/mouse diuji manusia lebih dahulu. Audio wet-specific footsteps/dedicated boss music/dedicated ending music tetap PENDING. Belum ada bug manusia terkonfirmasi, fix, regression baru atau human retest.

Keputusan Expo: **BELUM DITERIMA**. Ketersediaan controller dan fallback harus dicatat; tanpa DS4 jangan mengklaim kompatibilitas fisik. Temuan/blocker serta risiko yang diterima harus disetujui manusia; tidak ada auto-promosi Stage A menjadi Stage B.
