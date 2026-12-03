<!-- generated-by: gsd-doc-writer -->
# GAME DESIGN DOCUMENT

## Game Name

**THE HOLLOW BELOW**

*SIMPLE TO PLAY. MEMORABLE TO EXPERIENCE.*

**Review dokumen: 18 November2026 | Stage1.5 laporan selesai: PARTIAL, acceptance penuh BLOCKED. GDD belum final.**

Stage1.5 selesai dilaporkan: A/B RTX4050 terverifikasi identitas D3D vendor/device terhadap DXGI, foreground100%,1920x1080 Ultra dan warm-up sama. Index Unity0 terbukti RTX; index1 ternyata Intel, sehingga index saja tidak dipercaya. Mean p95 pre/Stage1 Skeleton11.082/10.761ms dan Enemy10.617/10.895ms dari dua run masing-masing; regresi historis tidak muncul pada kondisi terkunci, tetapi hitch132/110ms belum teratribusi dan suhu CPU belum terukur. Perbaikan terimplementasi: cue damage pemain memakai voice terpisah agar clash Guard tidak tertimpa; pool combat7/totalHUD11, tanpa perubahan damage/timing. Empat impact tetap empat cue; Windows69checks dan delapan kategori regresi relevan lulus latest applicable. Pengukuran drift kaki menunjukkan skating tersisa; animasi produksi tidak diubah. Human visual/audio serta physicalDS4 NOT TESTED; audio pengujian dibisukan sesuai permintaan. Full acceptance BLOCKED; tidak ada klaim1080p60 seluruh game. Detail: Docs/STAGE15_ACCEPTANCE_RECOVERY.md. Stage2 combat belum dimulai.

Stage1: baseline1298file/4build terverifikasi; rollback terbatas tersedia. Implemented F/LB tap Deflect0,20s, hold Guard frontal50%damage, recovery0,25s, cooldown gagal1s; sukses siap setelah recovery dan release/repress. Counter-slash marker basic legal; identitas audio diperbaiki (4hit:1cue sebelum→4cue sesudah). Editor/Windows68checks lulus;13kategori regresi lulus pada hasil awal/rerun relevan, bukan satu fingerprint identik. Fixture URP valid; B/C sampling membaik terukur tetapi skating/continuity/grip masih PARTIAL.1080pUltra/D3D11 rata-rata137,49→138,08/137,04FPS; p95 encounter memburuk berulang, penerimaan performa BLOCKED meski perbandingan tersedia. Human visual/audio/DS4 NOT TESTED.4build accepted tetap utuh. Laporan15bagian: Docs/STAGE1_COMBAT_FOUNDATION.md. Progression/ending tidak berubah; STOP sebelum Stage2 combat.

Historis Phase0 (sebelum approval Stage1):1298file source cocok fingerprint final B2;4build existing dan128original animasi cocok manifest. Audit integritas, bukan runtime ulang; B2 tetap6PASS/4PARTIAL, Phase19 tetap8PASS/2BLOCKED. Status Guard/Deflect kini mengikuti review Stage1 di atas. Posture/Echo Finisher/perilous tetap target belum implemented. Baseline historis720p bukan bukti1080p60/90FPS.

Phase20 A TECHNICALLY COMPLETE; B1 audit8/8PASS. B2 hasil6PASS/4PARTIAL: cadence Sword, wrist clearance, blend combo/fade jari parry terimplementasi.13regresi dan Editor42checks lulus. BuildB2 Windows0error/23warning; runtime42+menu29checks lulus, tetapi lantai capture fixture magenta. Sliding multi-arah/continuity B-C/parry visual belum lengkap; belum technical ready. Guardian Blade berbagi Sword; heavy styles/dodge tetap.3build accepted/originals utuh. Human/DS4/audio NOT TESTED. Desain/alur tidak berubah. STOP sebelum B3–B6/cinematic. Rincian: Docs/PHASE20_CINEMATIC_ANIMATION_MAIN_MENU.md. Catatan “Phase20tidak dimulai” berikut historis.

Phase19.1: investigasi terbatas selesai,8PASS/2BLOCKED tetap. Journey02 belum teratribusi; foreground gagal sehingga eksperimen INVALID. Scoped retry bukan resolusi. Harness13/13predicate lulus; source/build identik. Desain gameplay tidak berubah;Phase20tidak dimulai.

Stage B **SKIPPED BY USER — NOT TESTED**; Expo belum terverifikasi.13regresi,buildQA,capture08dan6runWindows lulus0/0;33gambar ditinjau teknis. Stabilitas tertahan timeout journey02(1350detik);investigasi performa tertahan eksperimen focus inkonklusif. Retry03lulus dua ending dengan fixture, tetapi spike101,1626ms belum teratribusi.668GUID dan315payload build17dipreservasi. Desain gameplay tetap;Phase20tidak dimulai. Laporan: `Docs/PHASE19_FINAL_TECHNICAL_POLISH.md`.

Review lanjutan15November: batch03existing dipertahankan. Sebutan dekorasi “Nusantara” belum terverifikasi pada aset/source; implementasi aktual memakai aset dungeon lokal dan partikel Kenney. Tidak ada perubahan desain gameplay pada review ini.

Audit Jogja15November selesai:9GLB/120,85MiB;3READY,4OPTIMIZE,1REFERENCE ONLY,1REJECT. Belum diimpor/dioptimasi. Golong Gilig/Apit dan prop Jawa adalah usulan; Siwa HOLD atribusi/provenance, Keris2077ditolak untuk scope. Tamansari/Keraton spesifik/Kotagede masih backlog referensi. Rencana lima region di Docs/JOGJA_ASSET_INTEGRATION_PLAN.md menunggu approval; bukan implementasi/desain gameplay baru.

Stage2 16November: persiapan lossless material Golong3→2/Joglo26→23 selesai; triangle tidak berkurang. Tool simplifikasi/import GLB belum tersedia; Unity/visual validation BLOCKED.4PASS/4PARTIAL/2BLOCKED; belum integrasi region. Desain gameplay/alur tidak berubah; detail Docs/JOGJA_ASSET_OPTIMIZATION.md.

Petualangan menembus dungeon yang menyimpan ingatan para penjaganya: bertahan hidup, memahami segel kuno, lalu menentukan harga sebuah kebebasan.

## Genre

**Action RPG / dungeon crawler**, dengan tema dark fantasy, eksplorasi, pertarungan waktu nyata, dan teka-teki berbasis ingatan. Ketegangan dibangun melalui ancaman yang terbaca dan penemuan cerita, bukan identitas protagonis yang hilang.

## Game Elements

Eksplorasi ruang dan koridor; serangan dasar, combo, serangan berat, dodge dan parry; pertumbuhan level; equipment dan potion; Memory Echo dan journal; puzzle lingkungan; checkpoint; dua boss; serta dua pilihan akhir. Tiga identitas utama permainan ialah **Memory Echo, Echo Counter, dan Memory-Based Puzzles**.

## Player

**Satu pemain, offline.** Pemain mengendalikan Ethan Cole dalam perjalanan yang ditujukan bagi penikmat aksi dan misteri dungeon. Target kampanye **30–60 menit** dan cuplikan Expo **5–10 menit** belum merupakan durasi hasil playtest. Kandidat demo18: awal Forsaken, combat/gate/key, Memory/Journal opsional; cakupan dan durasi final menunggu manusia. Bukan mode terpisah.

## TECHNICAL SPECS

### Technical Form

Baseline implemented **3D low-poly**, **Unity6000.6.4f1**, **URP17.6.0**, **Input System1.20.0**. Target visual belum implemented: **Stylized Semi-Realistic Dark Fantasy — Performance Optimized**, Natural Cavern × Ancient Ruins. Target laptop i7generasi13/RTX4050/16GB:1080p60FPS stabil;90FPS eksploratif, TGP/termal belum diketahui. Build Windows existing untuk QA, bukan penerimaan rilis final.

### View

Kamera **isometrik ortografik**, mengikuti Ethan dengan orientasi tetap. Pergerakan relatif terhadap kamera menjaga arah kendali konsisten; penataan dinding dan pencahayaan membantu keterbacaan karakter serta jalur.

### Platform

Target **Windows PC/laptop**. Kesiapan executable rilis, spesifikasi minimum, dan performa target belum diterima melalui pengujian pengguna pada perangkat akhir.

### Language

Bahasa pemrograman **C#**. Teks UI dan narasi yang tersedia menggunakan bahasa Inggris; dokumen desain ini berbahasa Indonesia. Tidak ada klaim sistem lokalisasi atau sulih suara lengkap.

<!-- PAGEBREAK -->

## Device

Keyboard dan mouse, atau gamepad **DualShock 4** melalui Unity Input System. Monitor menampilkan dunia, HUD, serta petunjuk interaksi; speaker/headphone digunakan untuk audio yang tersedia. Binding DS4 dan pengujian perangkat virtual tersedia, tetapi penerimaan DS4 fisik masih tertunda. Persyaratan minimum CPU, GPU, dan RAM belum ditetapkan melalui profiling rilis.

## GAME PLAY

Pemain memasuki reruntuhan bawah tanah, membaca ancaman, bertarung, dan mengumpulkan jejak ingatan untuk memahami tujuan para penjaga. Kemajuan bergantung pada tindakan konkret: menemukan kunci, menyusun tuas, merekonstruksi ingatan, dan menghadapi boss. Jeda eksplorasi serta pembacaan journal memberi ruang di antara encounter. Pertarungan menawarkan pilihan menyerang, menghindar, atau mengambil risiko parry; keberhasilan defensif dapat menyediakan energi untuk Echo Counter. Semakin dalam perjalanan, semakin jelas bahwa keluar dari Hollow tidak selalu berarti menyelamatkan dunia.

### Game Play Outline

1. **Opening application.** Entry Phase20 `Assets/_Project/UI/MainMenu.unity`: START memuat FiveRegions melalui initializer existing ke AwakeningCheckpoint. Editor28checks dan Windows29checks lulus; jalankan `Builds/Phase20QA/TheHollowBelow_Phase20QA.exe` dengan dependensinya. Accepted Development lama tetap entry langsung. Tidak ada Continue dari save disk.
2. **Options.** Main menu menyediakan Controls, Settings, Credits dan Quit. Master/music/SFX session-only; resolusi/fullscreen/quality dengan Keep/Revert15detik. Pause existing menyediakan Resume dan Restart Stage; inventory/journal tetap in-game. Tidak ada save/load permanen.
3. **Story synopsis.** Ethan Cole, manusia modern berusia 23 tahun, terjebak di Hollow. Ia bukan guardian amnesia. Karena tidak terikat sumpah kuno, ia dapat memengaruhi mekanisme segel. The Heart of the Hollow menahan The Unremembered, entitas yang menghapus ingatan dan identitas; melemahnya segel membuat para penjaga kehilangan kendali.
4. **Modes.** Satu pengalaman single-player. Kampanye lima scene legacy dan dunia lima region tersambung adalah bentuk implementasi berbeda, bukan dua mode yang dipilih pada title screen.
5. **Elements.** Jelajahi, bertarung, pulihkan HP, kumpulkan equipment dan ingatan, baca petunjuk, lalu buka jalur berikutnya.
6. **Levels.** Forsaken Gate, Drowned Halls, Forgotten Archive, Broken Sanctum dan Heart of the Hollow terhubung fisik di scene14E. Traversal maju/balik otomatis terverifikasi; manual playtest tetap pending.
7. **Controls.** Kendali keyboard/mouse dan DS4 tercantum pada halaman 6. Aksi berubah sesuai konteks gameplay atau panel UI.
8. **Winning.** Selesaikan objective dan encounter kampanye, kemudian konfirmasi salah satu dari dua ending. Mengumpulkan seluruh Echo opsional bukan syarat membuka kedua pilihan.
9. **Losing.** HP nol menampilkan kekalahan dan pilihan respawn. Checkpoint memungkinkan mencoba kembali; reset mengikuti konteks kampanye atau dunia tersambung.
10. **End.** The Seal memperbaiki segel dan Ethan tinggal. The Release membukakan jalan keluar bagi Ethan, tetapi melepaskan entitas. Akhir disampaikan melalui presentasi sederhana, bukan cinematic lengkap.
11. **Why fun — target desain, belum diterima manusia.** Ritme aksi dan penemuan ditujukan saling menguatkan: parry memberi peluang balasan, teka-teki memberi pemahaman, sedangkan keputusan terakhir mengubah makna perjalanan.

<!-- PAGEBREAK -->

## Key Features

- **Ingatan sebagai petunjuk dan cerita.** Enam Echo existing menambahkan lore/clue asli serta refleksi singkat Ethan ke Journal: keberanian, kesabaran, empati dan konsekuensi. Echo tertentu membuka kemampuan, bukan setiap koleksi otomatis memberi skill.
- **Pertarungan defensif yang bermakna.** Dodge dan parry memberi alternatif terhadap serangan langsung. Parry sukses mengisi Echo Energy untuk Counter setelah kemampuan terbuka.
- **Puzzle yang dapat dicoba ulang.** Urutan tuas dan simbol memiliki petunjuk terkait lingkungan/journal. Kesalahan mengulang urutan, bukan menghapus seluruh perjalanan.
- **Pertumbuhan sederhana.** EXP, level, tiga senjata progresi utama, potion, dan inventory kecil menjaga keputusan mudah dipahami.
- **Dua konsekuensi akhir.** Kebebasan pribadi dan perlindungan dunia menjadi pilihan eksplisit, tanpa ending ketiga tersembunyi.
- **Presentasi terpadu.** Dunia low-poly dark fantasy dilengkapi HUD bertema gelap, journal, equipment, prompt kontekstual, dan bar boss.

## DESIGN DOCUMENT

### Design Guidelines

**Mudah dimainkan, berkesan untuk dialami.** Arah tujuan, interaksi, dan telegraph serangan harus terbaca. Tantangan berasal dari timing dan keputusan, bukan informasi penting yang disembunyikan. Cerita disampaikan ringkas melalui lingkungan, catatan, ingatan, dan event sederhana.

Pisahkan tiga jenis kemajuan: **EXP** meningkatkan statistik, **equipment** mengubah atribut serangan, dan **Memory Echo** memberi pengetahuan atau unlock terpilih. Echo Energy adalah sumber daya sementara, bukan mata uang level atau syarat semua puzzle. Counter membantu, tetapi bukan kewajiban untuk mengalahkan boss.

Pertahankan skala permainan yang terkendali. Crafting, toko, skill tree, inventory drag-and-drop, Memory Shift aktif, dan Memory Sacrifice bukan fitur playable saat ini. Prioritas keterbacaan dan konsistensi tidak berarti kualitas artistik, keseimbangan, atau respons perangkat fisik sudah diterima secara manual.

### Game Design Definitions

1. **M1 — Eksplorasi dan interaksi.** Bergerak relatif kamera, mendekati objek, lalu menggunakan prompt interaksi. Kunci, pintu, checkpoint, dan koridor mengarahkan progres tanpa mengubah permainan menjadi open world penuh.
2. **M2 — Serangan.** Basic attack dan combo memberi tekanan jarak dekat; serangan berat mengikuti gaya senjata. Cooldown dan fase aksi membatasi spam, sementara hit yang sah tidak digandakan pada target yang sama dalam satu serangan.
3. **M3 — Pertahanan.** Dodge menghindari ancaman; parry memerlukan timing dan arah yang tepat pada serangan yang memang dapat ditangkis. Pembatalan menuju parry hanya diperbolehkan pada recovery serangan dasar/berat.
4. **M4 — Echo Counter.** Guardian Echo opsional membuka kemampuan. Parry sukses menghasilkan energi; Counter menukarnya menjadi serangan balasan khusus dengan cooldown sendiri.
5. **M5 — RPG dan pemulihan.** EXP dari sumber reward yang tersedia menaikkan level. Inventory mengelola senjata dan potion; mengganti equipment berbeda dari mengonsumsi potion.
6. **M6 — Memory dan puzzle.** Echo tersimpan di journal. Drowned memakai urutan II–I–III; Archive memerlukan tiga fragmen dan Shield–Eye–Flame. Salah urutan dapat diperbaiki tanpa kehilangan fragmen.
7. **M7 — Checkpoint dan pengulangan.** Kematian membuka respawn; Restart mengembalikan keadaan sesuai sistem sesi terkait. Snapshot hanya berada dalam memori, bukan save disk.
8. **M8 — Penyelesaian dan pilihan.** Objective membuka progres menuju boss dan keputusan final. Pemain meninjau konsekuensi sebelum konfirmasi The Seal atau The Release; pilihan bukan hasil meter moral tersembunyi.

<!-- PAGEBREAK -->

## Game Flowchart

![Flowchart gameplay The Hollow Below: eksplorasi, pertarungan, checkpoint, dunia lima region atau kampanye legacy, Unremembered dan dua ending.](GDD_FLOWCHART.png)

**Pembacaan alur.** Kotak konteks cerita bukan layar synopsis atau cinematic pembuka yang sudah dibuat. Tidak ada main menu sebelum gameplay. Menu pada diagram adalah inventory, journal, dan pause yang memang tersedia. Resume kembali ke sesi aktif; Continue kampanye memindahkan progres antarscene, bukan memuat save disk.

### Stages dan status implementasi

| Stage | Tantangan dan hasil utama | Status |
|---|---|---|
| 1. The Forsaken Gate | Kunci gerbang, pengenalan combat, Guardian Echo opsional | Legacy + region tersambung |
| 2. The Drowned Halls | Tuas II–I–III, clue Echo, Iron Sword | Legacy + region tersambung |
| 3. The Forgotten Archive | Tiga fragmen, Shield–Eye–Flame, pengungkapan segel | Legacy + region tersambung |
| 4. The Broken Sanctum | The Last Warden dua fase, Guardian Blade | Legacy + region tersambung |
| 5. The Heart of the Hollow | The Unremembered, The Seal / The Release | World14E otomatis PASS; manual pending; legacy dipertahankan |

**Batas dunia.** Forsaken–Drowned–Archive–Sanctum–Heart dapat dilalui maju/balik dengan satu Ethan, kamera, AudioListener, input, HUD, serta WorldSession. Sanctum `(12,-8,310)` tersambung ke Heart `(12,-10,390)` melalui koridor20m/turun2m dari endcap `(12,-8,368)` ke entrance Heart `(12,-10,388)`. Floor/clearance/NavMesh dan11.266sampel traversal14E lulus;14F menambahkan16.894sampel journey stateful. Lima region resident, tanpa loading screen/teleport antartetangga; reload terkendali, bukan streaming otomatis. Scene14D/produksi dipertahankan. Manual belum dilakukan.

**Populasi.** Baseline produksi lima stage memiliki **13 tipe musuh dan 34 penempatan**, termasuk kedua boss; angka tersebut bukan jumlah khusus prototipe empat region atau jumlah musuh aktif serentak. Roster mencakup skeleton, crawler, wisp, knight, spider, spirit, guardian, shade, dan horror. Varian resident tambahan tidak otomatis memberi EXP atau loot khusus.

<!-- PAGEBREAK -->

## Player Definition

### Player Definitions

**Ethan Cole, 23 tahun**, adalah outsider dunia modern, bukan guardian amnesia. Ia bukan petarung berkekuatan khusus sejak awal. Pemain belajar bertahan melalui senjata, pembacaan ancaman, dan ingatan. Kemampuan Echo tidak mengubah asal-usul Ethan.

### Player Properties

Nilai berikut menggambarkan awal sesi default; transfer kampanye atau pemulihan snapshot dapat membawa keadaan berbeda.

| Property | Default | Perubahan | Feedback |
|---|---|---|---|
| HP / max HP | 100 / 100 | Damage mengurangi HP; potion memulihkan hingga batas | Angka, bar merah, peringatan HP rendah |
| Attack | 10 | +1 per level; ditambah bonus equipment | Statistik equipment dan dampak serangan |
| Defense | 5 | Tetap pada progresi level sekarang | Mitigasi damage yang diterima |
| Level / EXP | 1 / 0 | Ambang berturut-turut 50, 75, 100, 150; maksimum level 5 | Level, bar EXP, notifikasi kenaikan |
| Pertumbuhan max HP | 100 | +5 per level; **tanpa autoheal** | Angka maksimum diperbarui |
| Inventory | 8 slot | Senjata satu per slot; potion dapat ditumpuk | Grid 4 × 2, jumlah, selection |
| Healing Potion | 3 buah | Maksimum 9 per tumpukan; pemulihan hingga 30 HP | Jumlah berkurang, HP bertambah |
| Echo Energy | 0 / 100 | +25 per parry sukses; −50 per Counter | Bar biru, nilai dan kesiapan Counter |

### Player Rewards — power-ups and pick-ups

**Equipment:** Rusty Sword adalah senjata awal dengan bonus ATK **+0**; Iron Sword memberi **+2**; Guardian Blade memberi **+4** setelah progres terkait. Greatsword/Battle Axe implemented sebagai item/style demo; audit10November menemukan grant Editor/QA, tanpa jalur perolehan normal. Penambahan akses pemain memerlukan keputusan desain/persetujuan; tidak ada pickup baru.

**Koleksi:** kunci membuka gerbang; Echo menambah journal, petunjuk, atau unlock terpilih. Guardian Echo membuka Counter secara opsional. Fragmen Archive justru diperlukan untuk puzzle utama. Tidak ada sistem power-up acak atau buff sementara baru yang diasumsikan.

**Pemulihan:** potion dipakai saat hidup, HP belum penuh, permainan tidak pause, dan Ethan dalam keadaan aksi normal. Pemulihan tidak melampaui max HP; HP penuh tidak menghabiskan potion. Naik level dari 100 menjadi 105 max HP tidak otomatis menambah current HP.

**Timing pertahanan — Stage1 dalam validasi:** Deflect memiliki jendela aktif **0,20 detik**, recovery **0,25 detik**, cooldown percobaan gagal **1 detik**; sukses siap kembali setelah recovery dan release/repress. Hold F/L1 mempertahankan Guard frontal120° pada hit parryable, mengurangi damage terhitung50% (pembulatan ke atas, minimum1), tanpa reward Echo/stagger. Marker Counter-slash tersedia0,65detik setelah recovery sukses untuk basic legal berikutnya, tanpa damage tambahan. Ini berbeda dari **Echo Counter** existing yang membutuhkan unlock, **50 energi**, serta cooldown **4 detik**. Recovery basic/heavy dapat dibatalkan menuju parry; buffer satu input maksimum **100 ms** hanya membantu dekat batas recovery. Tidak membatalkan startup, active, Echo Counter, dodge, stun, atau death; cooldown serangan tidak dikembalikan.

**Pengulangan sesi:** pada legacy, respawn mempertahankan RPG/journal dan mengembalikan HP; energi direset saat mati. Restart stage berikutnya memulihkan snapshot kedatangan. Pada dunia tersambung, respawn/Restart memulihkan snapshot checkpoint bersama. Sebelum commit, boss defeat, Guardian Blade, equipment, EXP dan ending confirmed ikut rollback. Checkpoint **berbeda** menyimpan timeline; checkpoint sama bukan autosave. Snapshot mencakup lima region/energi/ending, hanya dalam memori sesi. Preview tidak disimpan. Konfirmasi ending tidak otomatis commit; modal menahan gameplay, Restart normal kembali ke checkpoint terakhir. Completed ending yang masuk snapshot checkpoint bertahan saat restore/reload.

<!-- PAGEBREAK -->

## User Interface (UI)

HUD dark fantasy menampilkan HP current/max, Echo Energy, level/EXP, objective, progres, senjata, potion, serta prompt interaksi. Bar HP merah mengikuti nilai aktual; jejak damage berwarna bronze boleh tertinggal sesaat sebagai feedback. Angka dan fill aktual tetap menjadi acuan kondisi pemain.

Inventory **4 × 2** menampilkan jumlah, item terpilih, tanda equipped, dan tooltip nama/deskripsi/bonus. Journal hanya menampilkan ingatan yang diperoleh, dengan refleksi opsional setelah lore/clue asli. **The Forgotten Promise** muncul pada The Last Guardian ketika Journal dibaca di Sanctum setelah Warden kalah; konteks mengikuti rollback/restore, bukan reward baru. **The Weight of Choice** adalah refleksi HeartWitness; judul Names Beneath the Stone tetap. Tidak ada pickup tambahan. Pause menyediakan Resume / Restart Stage. Panel ending menegaskan biaya pribadi Seal dan konsekuensi Release tanpa label moral; kedua outcome dan syarat tetap. Bar boss memuat nama, HP, fase dan cue.

### Keyboard / mouse dan DualShock 4

| Aksi | Keyboard / mouse | DS4 |
|---|---|---|
| Bergerak | W, A, S, D | Stik kiri |
| Arah hadap | Mengikuti arah gerak | Stik kanan; gerak bila tanpa aim |
| Basic attack / combo | Klik kiri | R2 |
| Heavy / Wide Slash sesuai senjata | Klik kanan | R1 |
| Dodge | Space | Cross (×) |
| Deflect / hold Guard | F | L1 |
| Interaksi / Continue antarscene | E | Square (□) |
| Healing Potion | Q | Triangle (△) |
| Echo Counter | R | L2 |
| Buka/tutup inventory | Tab | Touchpad |
| Navigasi slot / daftar | Tombol panah | D-pad / stik kiri |
| Equip / journal / konfirmasi / respawn | Enter, sesuai konteks | Cross (×), sesuai konteks |
| Batal / tutup panel | Escape | Circle (○) |
| Pause / Resume | Escape | Options |

Mouse mendukung pemilihan slot/equipment; arah serangan keyboard tidak diarahkan oleh kursor. Journal dapat digulir dan prompt mengikuti skema input. Cross berfungsi sebagai dodge ketika bermain, bukan saat konfirmasi UI. Tutup inventory sebelum memakai potion.

### Implementation Boundaries

UI aktif memakai **IMGUI Stage01HUD** dengan aset EMBERHOLD; tiga SFX UI tetap. Impact ringan/berat confirmed-hit, ambience loop dan musik eksplorasi streaming15D.1 dipertahankan.15D.2 menambah parry sukses/empty failure, dodge, langkah hard-floor berbasis jarak, enemy execution/defeat, Wisp magic, boss activation/windup/phase/defeat dan dua cue konfirmasi ending. Pulse berbeda dari cue parryable; visual tetap. Satu HUD:3source gameplay+6voice terbatas+1UI,1listener. Cue ending hanya sesudah konfirmasi; restore tidak replay. Wet Foley dan musik boss/ending khusus pending. Musik eksplorasi tetap fade/pause; kualitas/seam perlu listening. Tidak ada menu/settings lengkap, save disk, cinematic **The Awakening**, atau ending ketiga; Memory Shift/Sacrifice backlog.

Phase18 Stage A:10/10preparation gates;build17dipreservasi. Journey17IntelUHD/D3D11 terverifikasi dengan fixture; bukan penerimaan manusia. Hitch1816,26ms dan gangguan fokus historis tetap OPEN. **Review15November: Stage B SKIPPED BY USER — NOT TESTED; Phase19 aktif.** Check07lulus sebelum koreksi posisi dekorasi;capture terbaru wajib. Batch03memvalidasi koreksi arena dan hitungan objek lama/tambahan. Sebagian occlusion kamera dan bentuk interaktif lama masih menjadi batas review. Regresi/Windows belum selesai. Audio wet/boss/ending PENDING;gameplay,ending,DS4fisik dan Expo belum diterima pengguna. GDD belum final.

### Acuan sumber

Status: `DEVELOPMENT_PROGRESS.md`; lore/scope: `Docs/DEVELOPMENT.md`, `Docs/MEMORY_GAME_DESIGN.md`. Laporan: `Docs/PHASE14D_FOUR_REGIONS_WARDEN.md`, `Docs/PHASE15A_DARK_FANTASY_UI_OVERHAUL.md`, `Docs/PHASE15B_ATTACK_PARRY_CANCEL.md`.

Angka dan perilaku diverifikasi pada `Assets/_Project/Scripts/`: `Player/PlayerStats.cs`, `Player/PlayerCombat.cs`, `Combat/Health.cs`, `Combat/ParrySystem.cs`, `RPG/PlayerRpg.cs`, `Memory/EchoEnergy.cs`, `World/WorldSession.cs`, dan `UI/Stage01HUD*.cs`; item pada `ScriptableObjects/Items/`; binding pada `Settings/HollowInputActions.inputactions` di bawah `Assets/_Project/`.
