# Phase15D.1 — Minimal audio integration

Review: **2026-11-07 — AUTOMATED PASS / AWAITING HUMAN REVIEW**. Scope: tiga paket yang sudah diunduh pengguna di `D:/THEHOLLOWaudio`; integrasi audio presentasi pada HUD existing. **9suite Unity actual exit0; aggregate exit0.** Human listening/mix/seam acceptance **NOT TESTED**. Titik stop: review15D.1.

## Audit dan lisensi

137 file sumber dipreservasi;134 OGG Vorbis diperiksa memakai ffprobe (130 Kenney +4 OpenGameArt), total9.084.357byte audio. Tidak ada download audio tambahan. Dua halaman sumber OpenGameArt diambil sebagai bukti lisensi/file-list, bukan paket tambahan.

| Paket | Sumber/lisensi terverifikasi | Kecocokan dan pilihan |
|---|---|---|
| Kenney Impact Sounds1.0 | Kenney; lisensi bundled bertanggal2019-12-19, CC0; https://kenney.nl/assets/impact-sounds |130OGG; impact generik ringan dan punch berat dipilih sebagai feedback confirmed hit. Footsteps tersedia tetapi di luar subset minimal. Bukan Foley logam/weapon-specific. |
| Loopable Dungeon Ambience | JaggedStone; https://opengameart.org/content/loopable-dungeon-ambience; CC0 | Deskripsi wind/water drips cocok sebagai satu dungeon bed. Attachment remote `dungeon_ambient_1_0.ogg`; lokal `dungeon_ambient_1.ogg`. |
| Dungeon Themes / Grape Quest | FazeDevWater; https://opengameart.org/content/dungeon-themes; CC0, credit tidak diwajibkan |3track lokal; `dungeonmystic.ogg` dipilih sebagai eksplorasi tenang. Attachment remote `dungeonmystic_1.ogg`. `dungeon.ogg` dan `dungeonfinal.ogg` tidak diimpor. |

CC0: https://creativecommons.org/publicdomain/zero/1.0/. Lisensi Kenney asli disalin ke `Assets/_Project/Audio/KENNEY-LICENSE.txt`; semua atribusi/URL pada `Assets/_Project/Audio/PROVENANCE.md`. HTML sumber disimpan pada `Docs/Evidence/Phase15D1/*-source.html`. Zone.Identifier/download URLs dan panjang file mendukung identifikasi sumber; tidak mengklaim SHA remote yang tidak diukur.

## Subset aktual

| File | Byte asli | Durasi / format asli | Pemetaan |
|---|---:|---|---|
| `impactGeneric_light_000.ogg` |5.827|0,139s; stereo44,1kHz Vorbis|Sword termasuk Guardian; confirmed damage saja|
| `impactPunch_heavy_000.ogg` |11.617|0,649s; stereo44,1kHz Vorbis|Greatsword / Battle Axe; generic heavy hit|
| `dungeon_ambient_1.ogg` |1.626.352|94,310s; stereo48kHz Vorbis|Satu ambience loop|
| `dungeonmystic.ogg` |1.351.864|66,856s; stereo44,1kHz Vorbis|Eksplorasi dengan envelope awal/akhir|

Total **4file /2.995.660byte (~2,86MiB)**. Lokasi: `Assets/_Project/Audio/Resources/HollowAudio/`. Original OGG byte-for-byte; SHA256, metadata semua kandidat dan pilihan pada `audio-inventory.json`/`selected-assets.json`. Tidak ada salinan PCM/backup pack/arsip screenshot baru. Analisis sinyal menggunakan decoding ffmpeg dalam memori; peak decoded dapat >1 (light1,2215/heavy1,2646/ambience0,8653/music1,6397). Angka ini bukan hasil listening atau jaminan mix bebas clipping. Gain rendah dan pemeriksaan manual tetap diperlukan.

## Implemented

- `Stage01HUD.Audio.cs` partial memakai lifecycle owner `Stage01HUD` existing. Tiga AudioSource2D gameplay: impact gain0,22; ambience0,16; music target0,055. Ditambah satu source UI existing saat digunakan: total4; satu AudioListener.
- Import impact: mono, PCM, DecompressOnLoad, preload data. Long bed/music: stereo, Streaming, Vorbis quality0,7, sample rate asli, tanpa preload penuh. Import normalization mono Unity tetap default; file sumber tidak diedit.
- Subscribe `PlayerCombat.OnHitConfirmed` setelah authoritative damage. Satu cue per AttackSequence, walau sweep mengenai beberapa actor. Miss tidak bersuara. Impact baru menggantikan voice sebelumnya; combat reset menghentikan impact. Tidak ada gameplay timer/damage authority baru.
- Ambience loop; music nonloop dengan envelope1detik awal/akhir dan restart setelah selesai. Seamless musical loop **tidak diklaim**. Fades boss memakai target gain0; tidak mengganti eksplorasi sebagai boss music. Ambience tetap saat encounter.
- Pause/inventory/death/restore/ending menahan track; resume melanjutkan. Completion region nonfinal pada world tetap audible untuk traversal. Listener pause/volume dihormati oleh ketiga source gameplay. Cue UI existing mempertahankan policy pause UI-nya.
- Rebind region menghapus lalu memasang subscription tunggal. Disable menghentikan source/unsubscribe; enable menggunakan source yang sama. Respawn/Restart tidak menambah manager atau source. Semua scene/prefab tetap.
- Desain gameplay, combat timing, boss FSM, graph animasi, checkpoint dan dua ending tetap. Snapshot sesi bukan persistent disk save.

## Pengujian aktual

### Focused: `focused-03`

Unity6000.6.4f1 actual PlayMode, exit0; source fingerprint before/after identik `29bf6f6e8c7d5c708b32b11a9df8465fd61d264b123c5ad010571e97145e07ca`. Marker **`HOLLOW_15D1_AUDIO_OK`** hanya scope subset ini.

13scenario PASS:2initialization/geometry,6audio,5existing polish. Cakupan:

1. Actual loaded clips/import policies, tiga source gameplay dan subscription tunggal.
2. Empat senjata, damage nyata terhadap dua Health fixture, dua event damage menghasilkan satu cue; clip mapping dan isPlaying benar; miss senyap.
3. Pause/resume menahan cursor; AudioListener.pause menahan streaming; volume0 tidak diabaikan. Ini bukan capture waveform output speaker.
4. Seek ke akhir clip untuk menguji loop ambience dan restart music nyata; tidak menunggu seluruh94detik untuk tiap siklus.
5. Nonfinal completion tetap audible; rebind lima region, disable/enable, death/respawn, Restart tidak menduplikasi owner/subscription.
6. Engagement boss menghentikan exploration setelah fade, ambience tetap; boss defeat mengembalikan music; preview/cancel/confirm/rollback ending diuji.
7. Avatar/clip/event integrity,4weapon→parry/dodge,dua boss phase visual-only,camera/light budget dan actual Memory UI playback/regression kembali PASS. Assertion lama1source diperbarui eksplisit menjadi3gameplay+1UI; gain/pause/actual playback UI tetap diuji.

`focused-03/audio-metrics.txt`:7loaded AudioClip (4baru+3UI),643.005byte `Profiler.GetRuntimeMemorySizeLong` total clip,4HUD sources/1listener. Angka clip ini bukan total streaming buffer/DSP/process RAM.

### Regresi

Batch `regression-01` **8/8 actual Unity exit0**, ditambah focused-03=**9suite accepted** pada fingerprint source yang sama. Passing focused tidak diulang tanpa perubahan source. Semua regression assertions dipertahankan; evidence routing baru hanya untuk empat entry points terkait.

| Suite | Exit | Hasil |
|---|---:|---|
| Focused audio+polish (`focused-03`) |0|13scenario PASS, termasuk actual Memory cue|
| Full five-region |0|19scenario PASS|
| Lifecycle |0|checkpoint, ending rollback/commit, death, actual Heart reload PASS|
|14Fjourney |0|15scenario;16.896trace rows, lima region maju/balik,1owner set|
|15A DarkUI |0|HUD/inventory/journal/input regressions PASS|
|15Battack/parry |0|32timing probes,16accepted recovery;4buffered+4rejected extended|
| Combat |0|baseline gameplay PASS|
| EnemyParry |0|baseline enemy/parry PASS|
| Integrated legacy13A.1 |0|campaign/animation/legacy integrated marker PASS|

`regression-01-review.json` aggregate exit0 memvalidasi exit,marker,hash log,source freeze,scenario set,continuous trace,authority count,parry timings dan preservation. Journey memakai survival invulnerability/fixture sesuai harness14F existing, bukan human-equivalent difficulty acceptance. Parry aktif0,20s/recovery0,25s/cooldown1s dan buffer100ms tetap.

Journey Editor: allocated492.751.004byte (~492,75MB), reserved1.275.404.288byte (~1,275GB), wall median3,2906ms/P95 7,334ms,37lights/1shadow. Dibanding15D allocated491,54–491,66MB/reserved~1,273GB, ini bukan bukti Windows60FPS atau atribusi komprehensif. Kenaikan reserved historis terhadap14F~1,005GB masih belum teratribusi; tidak dinyatakan diperbaiki. Focused clip-memory643.005byte hanya metrik asset runtime, bukan seluruh biaya audio.

### Riwayat diagnosis

- `import-01` exit1: namespace `TheHollowBelow.Combat` kurang pada partial audio (`WeaponStyle`); diperbaiki. `import-02` actual exit0.
- `focused-01` exit1: impact belum preload; importer diperbaiki agar short PCM siap sebelum hit pertama. `import-03` actual exit0.
- `focused-02`: log mencatat kegagalan fixture confirm ending pada frame preview yang sama; guard produksi memang mensyaratkan frame berikutnya. Wrapper terkena timeout120s, sehingga exit proses tidak direkonstruksi/diklaim. Tidak ada proses tersisa saat retry. Fixture menunggu2frame; `focused-03` exit0. Guard gameplay tidak diubah.
- Log kegagalan dipertahankan; hanya hasil final dengan actual exit,marker,hash log dan fingerprint stabil boleh menjadi acceptance.

## Coverage dan batas

| Kategori | Status15D.1 |
|---|---|
| Confirmed player impact ringan/berat |Implemented, otomatis PASS; generic timbre|
| Dungeon ambience |Implemented satu bed; loop lifecycle PASS; listening seam pending|
| Exploration music |Implemented satu track/fades; boss suppression PASS; artistic review pending|
| UI / Memory |Existing3UI cues preserved dan regression PASS|
| Footsteps |Tersedia di Kenney, belum dipilih/diintegrasi|
| Parry / dodge / weapon swing khusus |Belum diintegrasi; tidak memaksakan generic impact|
| Enemy / boss attacks, boss music, ending cues |Belum tersedia sebagai coverage khusus terintegrasi|
| Mixer/settings pengguna |Tidak ada menu audio/settings baru; listener volume/mute respected|

Phase15D blocker “tidak ada asset combat/ambience/music” sudah teratasi untuk subset minimal. Ini bukan acceptance seluruh cakupan audio/artistik15D; marker penuh15D tetap tidak diterbitkan.

## Manual review — NOT TESTED

Buka `Assets/_Project/World14E/FiveRegions.unity` di Editor, Play dengan speaker/headphone:
- Dengarkan impact4senjata terhadap musuh, miss, combo dan multi-target; nilai karakter sound, repetisi, peak dan keseimbangan terhadap UI.
- Dengarkan ambience melintasi batas94,31s dan music66,86s; nilai seam, fade/restart, fatigue dan kesesuaian dungeon.
- Pause/inventory/journal,death/respawn/Restart,berpindah region,engage/retreat kedua boss,preview/cancel/confirm kedua ending.
- Nilai music fade, ambience saat boss, UI Memory tetap terbaca; tes mute global dari Editor bila diperlukan (belum ada menu settings pemain).
- Profiling Windows perangkat akhir,buffer/DSP/latency,DS4fisik dan penerimaan artistik tetap pending. Editor wall times bukan FPS build.

## Preservation dan penutupan

Verifier `Docs/Evidence/Phase15D1/verify.py`: **PASS** hash subset,137file audio sumber,5.787entri eksternal existing,24scene/67prefab/79FBX/608existingmeta/87material/3existingOGG/1inputactions;0deletion,619GUID unik. Baseline5.516file; modified allowlist beserta exact final count dicatat dalam `regression-01-closing-check.json`. PlayerCombat,boss,animation,checkpoint authority dan project settings byte-identik baseline. Regression-body reconstruction PASS; satu pembaruan assertion Polish source-budget dijelaskan di atas.

GDD disinkronkan pada `Docs/GAME_DESIGN_DOCUMENT.md`, diekspor ulang ke **`Game-Design-Document-The-Hollow-Below.pdf`**;6halaman/1diagram,teks dan boundary diperiksa. Diagram gambar tersedia pada `Docs/GDD_FLOWCHART.png`; alur gameplay tidak berubah. Template PDF asli dipreservasi. **STOP setelah15D.1 untuk review pengguna;15E/permanent save-load tidak dimulai.**
