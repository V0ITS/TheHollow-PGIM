# Rencana pengembangan

## Prinsip kerja

### File hygiene / cleanup Phase13

Kebijakan tetap: [PROJECT_CLEANUP_POLICY.md](PROJECT_CLEANUP_POLICY.md). Cleanup final hanya Phase13 setelah core game selesai dan validasi relevan lulus; fase sebelumnya hanya mencatat kandidat. Tidak ada penghapusan sekarang. Lindungi scenes/prefabs/ScriptableObjects/scripts/input/meta/packages/settings/docs/save/build assets dan test infrastructure. File proyek atau ambigu memerlukan persetujuan eksplisit. Log temporary luar proyek hanya boleh dihapus setelah terbukti obsolete, tidak sedang ditulis, ringkasan disimpan dan evidence terbaru/failure unresolved dipertahankan. Setelah cleanup, regresi relevan dan Windows build wajib diverifikasi; laporkan file retained/deleted/pending approval serta ukuran terpulihkan. Jangan hapus direktori penting atau memakai unrestricted recursive deletion.

### Pedoman tetap Phase9–13: CORE GAME → POLISH → EXPANSION

- Selesaikan alur playable Stage1→Stage5, final encounter dan kedua ending terlebih dahulu. Prioritas: stage lengkap, combat/RPG stabil, progression jelas, encounter manageable, cerita konsisten, checkpoint/travel andal, performa, lalu polish dan Windows build.
- Inspeksi source, scene, assets, Build Settings, generator, tests dan dokumentasi aktual sebelum setiap fase. Gunakan implementasi terverifikasi sebagai acuan teknis; laporkan perbedaan dokumentasi.
- Reuse movement/kamera Ethan, keyboard/mouse/DS4, Basic/Wide/Dodge/Parry, EnemyBrain/damage/Health/PlayerStats, inventory/equipment/EXP/potion, Memory Echo/journal/Energy/Counter, checkpoint/respawn, objectives, StageTravel/snapshot, prefab/material, generator dan tests. Pertahankan kompatibilitas; jangan membuat manager atau sistem tandingan.
- Perluas interface/komponen kecil yang diperlukan; gunakan data configurable bila bermanfaat. Hindari framework spekulatif, abstraction berlebihan, singleton baru, dan perubahan input/balance/canon diam-diam. Pertahankan GUID serta modifikasi scene/prefab manual dan safe generator rerun.
- Perubahan arsitektur besar, dependency baru, operasi destruktif, atau balance berkonsekuensi memerlukan penjelasan alternatif dan persetujuan. Implementasi normal non-destruktif boleh berjalan mandiri dalam fase yang telah diotorisasi.
- Semua ekspansi di [FUTURE_EXPANSION_BACKLOG.md](FUTURE_EXPANSION_BACKLOG.md) ditunda; tidak boleh diimplementasikan pada Phase9–13 tanpa persetujuan eksplisit. Backlog/prioritas bukan izin eksekusi. Proposal historis Shift/Sacrifice tidak menjadi requirement core.
- Evaluasi setiap stage: arah/rute/interaksi terbaca; telegraph dan dodge fair; pacing encounter; objective/reward jelas tanpa softlock; narasi ringkas konsisten; transfer state/checkpoint/restart stabil. Perbaiki masalah usability besar sebelum fitur opsional.
- Setiap fase implementasi: jalankan automated suite baru dan regresi relevan, actual stage travel, konsistensi RPG/memory, dedup reward/EXP, death/respawn/restart, keyboard/virtual DS4, dan safe rerun. Catat exit code/marker nyata serta checklist manual. Headless bukan bukti visual atau DS4 fisik.
- Laporan akhir berbahasa Indonesia, pisahkan implemented/automated/manual/belum terverifikasi. Klasifikasikan rekomendasi **Critical** (bug/progression/crash/data loss, wajib sebelum lanjut), **Important** (usability/performa/arsitektur, tangani di fase sesuai), **Optional** (defer sampai disetujui).
- Setelah setiap fase perbarui DEVELOPMENT_PROGRESS.md, .planning/STATE.md dan Docs/PHASEXX.md: hasil nyata, keterbatasan, manual checks, prioritas berikutnya dan ide tertunda. Berhenti pada batas fase dan tunggu persetujuan; strategi ini tidak otomatis mengotorisasi Phase10.

- Master Development Prompt terbaru menjadi acuan. Kerjakan secara incremental dan berhenti setelah setiap fase untuk menunggu konfirmasi.
- Compile, uji lewat Editor bila tersedia, dan dokumentasikan Inspector; bedakan smoke test otomatis dari playtest manual.
- Pertahankan sistem yang berfungsi; data, gameplay, dan UI terpisah.
- Gunakan prefab untuk objek berulang dan ScriptableObject untuk konfigurasi/data item.
- Tambahkan dependency hanya bila esensial dan disetujui pengguna.
- Checklist baru dianggap selesai setelah ada bukti pengujian. Otomatiskan scene, prefab, material, collider, UI, dan referensi melalui Editor tools saat diperlukan.
- Jangan menimpa scene atau asset buatan pengguna tanpa konfirmasi. Jangan mengunduh asset pihak ketiga tanpa izin.

## Visi lima stage

Ethan Cole berasal dari dunia modern, bukan petarung dan tidak memiliki kekuatan khusus. Ia dapat mengaktifkan mekanisme Hollow karena tidak terikat sihir kuno. The Heart of the Hollow menjaga segel The Unremembered, entitas penghapus ingatan dan identitas. Melemahnya inti membuat penjaga kehilangan kendali; sebagian penjaga sebenarnya melindungi segel.

| Stage | Konten target |
| --- | --- |
| 1 — The Forsaken Gate | Rusty Sword, Lost Skeleton, potion, Forsaken Gate Key; satu Echo guardian opsional + journal + unlock Counter, tidak diperlukan untuk exit |
| 2 — The Drowned Halls | Lima area connected, tiga Mire Crawler, tiga tuas II→I→III, Iron Sword +2; satu Puzzle Echo berisi clue; Drainage Passage. Prompt Phase8 menggantikan rencana active Shift |
| 3 — The Forgotten Archive | Lima area archive, tiga Arcane Wisp existing, tiga story fragments wajib, Shield→Eye→Flame configurable dengan clue journal sinkron, Sealed Archive/reveal; prompt Phase9 menggantikan rencana Skeleton |
| 4 — The Broken Sanctum | The Last Warden dua fase (threshold default <=50% HP), Sealed Passage, Guardian Blade existing +4; Counter keuntungan opsional, bukan syarat menang. Tidak ada item Warden's Seal terpisah pada scope Phase10 |
| 5 — The Heart of the Hollow | The Unremembered, lore/journal memberi konteks pada pilihan The Seal / The Release; tanpa sistem Memory Sacrifice atau ending tambahan |

Dua ending: **The Seal** (memperbaiki inti dan melindungi dunia luar) dan **The Release** (menghancurkan inti, melarikan diri, tetapi melepaskan entitas). Cerita melalui lingkungan, catatan singkat, dialog pendek, dan event sederhana.

## Target proyek

Identitas Expo universitas: **SIMPLE TO PLAY. MEMORABLE TO EXPERIENCE.** Tiga signature existing adalah **Memory Echo**, **Echo Counter**, dan **Memory-Based Puzzles**. Utamakan game lengkap/stabil dengan scope mahasiswa yang manageable. Roadmap presentasi: [EXPO_PRESENTATION_ROADMAP.md](EXPO_PRESENTATION_ROADMAP.md). Opening **The Awakening** (target30–45 detik, skippable), polish sembilan aksi karakter, intro boss/ending singkat serta persiapan demo5–10 menit dicadangkan untuk Phase12; belum diimplementasikan dan tidak mengotorisasi fase berikutnya.

Game single-player offline Windows dengan lima stage, tiga tipe musuh normal, The Last Warden, final encounter The Unremembered, dua ending, dan target durasi 30–60 menit. Durasi perlu dibuktikan lewat playtest setelah konten tersedia.

Master prompt menggantikan rencana lama dua-stage dengan ending The Escape. Dua stage pertama tetap dapat menjadi milestone internal; bukan versi final yang dinyatakan selesai. Crafting, toko, skill tree, drag-and-drop inventory, dan cutscene kompleks berada di luar scope.

Statistik implementasi Phase 7: level 1, HP maksimum 100, attack 10, defense 5, EXP 0, biaya level berikutnya 50 (lanjutan 75/100/150). Per level +1 ATK/+5 maxHP tanpa heal otomatis. Skeleton memberi25 EXP sekali per instance/sesi. HP dibatasi ke maksimum; kematian kembali ke checkpoint dengan RPG/journal dipertahankan. Echo Energy terpisah dari EXP/equipment: max100, successful parry+25, Counter cost50; reset saat death/restart.

## Urutan fitur dan kriteria selesai

| Fase | Iterasi fitur | Kriteria pengujian utama |
| --- | --- | --- |
| 1 Setup | Proyek, URP, struktur folder, scene uji, input | Compile bersih, scene render, seluruh binding terdeteksi |
| 2 Player | Movement camera-relative, rotasi, collision, kamera follow | 8 arah, diagonal tidak lebih cepat, collider menghalangi, kamera mengikuti tanpa jitter |
| 3 Dungeon | Modul lantai/dinding → pintu/lorong → lighting/props | Prefab reusable dan rute bisa dilalui; implementasi pintu terkunci menunggu inventory |
| 4 Combat | Health/damage → basic attack → dodge → special | Cooldown, satu hit per target per serangan, HP valid, kematian konsisten |
| 5 Enemy AI | Skeleton, state machine, navigasi | Deteksi, kejar, serang, kembali, mati; tidak menembus dinding |
| 6 Stage 1 | Tutorial, pickup, key/gate, objective, Guardian Passage | Alur dari bangun hingga exit bisa diselesaikan; pickup minimum diperluas di fase 7 |
| 7 RPG | Inventory, potion, equipment, EXP/level | Multi-level EXP, slot penuh, konsumsi sekali, statistik valid |
| 7.5 Memory foundation | Echo data/collection/journal, Energy, satu Counter; Shift/Sacrifice design-only | 360°/LOS/input/dedup, parry reward valid, shared damage, reset dan regressions |
| 8 Stage 2 | Mire Crawler, tiga tuas, Iron Sword, Puzzle Echo, Drainage Passage, Stage1→2 snapshot | Traversal, puzzle retry/gate, combat, transfer RPG/memory, restart entry rollback; tanpa active Memory Shift |
| 9 Stage 3 | Arcane Wisp, tiga fragments/reconstruction, simbol, Sealed Archive, Stage2→3 snapshot | Fragment/LOS/journal, sequence/retry/gate, Wisp projectiles, physical/nav traversal, transfer dan restart rollback |
| 10 Stage 4 | Broken Sanctum, Last Warden dua fase, existing combat/Counter, Guardian Blade, Stage3→4 | Boss readable/fair dan dapat dikalahkan tanpa Counter; reward sekali; transfer/death/restart konsisten |
| 11 Stage 5 | Heart of the Hollow, final encounter The Unremembered, The Seal / The Release, alur Stage1→5 | Dua ending dapat diselesaikan dengan presentasi sederhana; tanpa cinematic framework atau Memory Sacrifice |
| 12 Polish, Save dan Expo | Readability/UI, combat feedback, animasi existing, cinematic ringan The Awakening/intro boss/ending, SFX/musik, lighting, camera occlusion, permanent save/load, accessibility/kontrol, persiapan demo5–10 menit | Masalah gameplay didahulukan dari dekorasi; timing/balance tetap; Skip/init/input aman; save/load roundtrip; disk Continue hanya setelah save/load berfungsi; demo reuse core content |
| 13 Final QA dan Windows Build | Playtest awal–akhir, bug fixing, profiling performa/memory/resource, input, stabilitas travel/save, executable dan dokumentasi | Kedua ending diuji; build Windows berjalan; tanpa sistem gameplay baru kecuali diperlukan untuk perbaikan kritis |

UI debug sederhana boleh dipakai sebelum UI final. Tambahkan sistem hanya saat dibutuhkan fase aktif. Gunakan placeholder buatan sendiri jika asset visual/audio belum tersedia.

## Status saat ini

**Tambahan Phase12 puzzle/world consistency selesai implementasi dan validasi otomatis:** integrated acceptance dan lima regresi terpisah exit0, [PHASE12_PUZZLE_WORLD.md](PHASE12_PUZZLE_WORLD.md). Canonical II→I→III dan Shield→Eye→Flame tetap; clue journal/environment menjadi deduktif, dua reading optional tidak mengunci boss/ending, guard kembali ke post tanpa heal. Manual acceptance pending. STOP dan tunggu otorisasi berikutnya.

**Pembaruan Phase12A: implementation/audit selesai, final acceptance dan seluruh regresi lulus.** CoreAcceptanceChecks final-atomic exit0 (Stage01–05/RPG/Memory, dua campaign keyboard→Seal/virtual DS4→Release) dan lima regresi Phase1–5 masing-masing exit0. Cancel+Interact diperbaiki memakai suppression guard; fixture atomik membuktikan failure tanpa guard dan pass setelah fix. Audit Ethan primitive tanpa rig/Animator, cinematic/save readiness dan prioritas di [PHASE12A.md](PHASE12A.md). Manual/DS4 fisik/performa/Windows executable pending. **Batas aktif STOP sebelum Phase12B, tunggu persetujuan eksplisit.** Status Phase11 di bawah adalah baseline historis.

**Phase11 implementation-complete dan otomatis terverifikasi.** Stage5, Unremembered, Stage4→5 dan dua ending tersimpan; generator/Stage05Checks final/seluruh regresi Phase1–5 exit0. Core Stage1–5 tersedia. Acuan aktif [PHASE11.md](PHASE11.md); [PHASE10.md](PHASE10.md) adalah baseline historis. Manual fairness/visual/DS4 fisik/performa/build pending. Batas aktif **STOP sebelum Phase12, tunggu persetujuan eksplisit**.

Phase1–8 tersedia. Phase9 menambahkan Stage03_ForgottenArchive dan Stage2→3 snapshot: lima area, tiga Wisp, tiga fragment wajib, puzzle simbol dan reveal. Scene telah disimpan; final Stage03Checks beserta Stage1/2/RPG/Memory dan regresi Phase1–5 lulus actual Unity batchmode, semua exit0. Completion Stage1/2 E/Square Continue, Enter/Cross Restart; Stage2/3 restart memulihkan snapshot arrival. Shift/Sacrifice tetap design-only; Stage4–5 belum dibangun. Detail [PHASE09.md](PHASE09.md), hasil aktual di DEVELOPMENT_PROGRESS.md. Visual, DS4 fisik, profiling dan Windows build pending. **STOP sebelum Phase10, tunggu persetujuan.**
