# THE HOLLOW BELOW — Memory Game Design

> Pedoman terbaru: **CORE GAME → POLISH → EXPANSION**. Active Shift, Sacrifice, Replay, Corruption dan ability tambahan adalah backlog opsional, dilarang diimplementasikan pada Phase9–13 tanpa persetujuan eksplisit. Proposal di bawah tetap referensi historis. Phase11 hanya membutuhkan dua ending core, bukan sistem preserve/release memory. Lihat [DEVELOPMENT.md](DEVELOPMENT.md) dan [FUTURE_EXPANSION_BACKLOG.md](FUTURE_EXPANSION_BACKLOG.md).

Pembaruan Phase11: Heart of the Hollow, Unremembered dan dua ending core tersedia; actual final validation dan seluruh regresi exit0, manual acceptance pending, acuan [PHASE11.md](PHASE11.md). Optional `Names Beneath the Stone` memakai journal/flag existing. Revelation final wajib dapat dipahami tanpa memory opsional. The Seal menahan entity dan Ethan tinggal; The Release memberi Ethan jalan keluar dengan risiko penghapusan identitas dunia. Tidak ada Memory Sacrifice/ending ketiga. Ending flags lokal dan restart rollback, bukan disk persistence.

## Identitas dan batas canon

Action RPG tempat pemain memulihkan ingatan untuk memahami kebenaran, membuka **kemampuan terpilih**, membaca petunjuk lingkungan, dan memberi konteks pada keputusan terakhir. Ethan Cole adalah manusia modern yang terjebak di dungeon, bukan guardian yang lupa jati diri. Sebagai outsider, ia tidak terikat sihir penghapus ingatan dungeon. Ancient guardians menyegel **The Unremembered** untuk melindungi identitas dan ingatan dunia luar.

Dua ending tetap **The Seal** dan **The Release**. Memory tidak menambah ending ketiga atau mengganti identitas Ethan. Lore guardian Phase 7.5 menyampaikan pengorbanan mereka tanpa mengungkap seluruh misteri.

## Pembagian tanggung jawab

| Sistem | Peran | Bukan untuk |
| --- | --- | --- |
| EXP/level | Pertumbuhan ATK/max HP existing | Mata uang membuka lore |
| Equipment | Identitas weapon dan atribut combat | Penyimpan flag cerita |
| Memory Echo | Lore, clue, selected unlock, narrative flag | Loot stackable atau skill dari setiap pickup |
| Echo Energy | Resource combat sementara dari parry sukses | Membeli level, menghapus lore, membayar semua puzzle |
| Memory Shift | Mengungkap objek masa lalu yang sengaja ditandai | Mendeteksi otomatis seluruh rahasia |
| Memory Sacrifice | Preserve/release memory sebagai pilihan naratif | Menghapus equipment, level, atau essential ability |

## Roadmap lima stage

Pembaruan Phase10: Broken Sanctum/Last Warden dua fase/Guardian Blade/Stage3→4 selesai diimplementasikan dan lulus validasi otomatis/regresi; manual acceptance pending. Counter memakai parry Slash/Sweep existing pipeline; tidak wajib untuk kemenangan. Acuan [PHASE10.md](PHASE10.md); pernyataan Stage4 masih rencana di catatan historis bawah digantikan oleh status ini.

| Stage / fase | Integrasi | Kriteria desain/pengujian mendatang |
| --- | --- | --- |
| 1 — The Forsaken Gate / 7.5 | Satu Echo guardian opsional di Awakening Chamber. Ability Echo ini membuka prototype Echo Counter dan mengenalkan journal. | Key/gate/completion dapat selesai tanpa Echo; bukan objective keenam. Sudah diimplementasikan. |
| 2 — The Drowned Halls / 8 | Mire Crawler, tiga tuas, Iron Sword. Prompt Phase8 terbaru memilih satu Puzzle Echo berisi clue II,I,III; active Shift ditunda. | Clue dekat puzzle di journal, salah urutan reset tanpa softlock; tidak memerlukan Echo Energy atau ability baru. |
| 3 — The Forgotten Archive / 9 | Arcane Wisp, tiga story fragments dan puzzle simbol. Memory Reconstruction mempertemukan tiga perspektif atas peristiwa penyegelan. | Tiga stable IDs membentuk set; tiap fragmen tetap terbaca di journal. Pilih urutan sederhana, validasi satu sequence authored, feedback mismatch; tanpa graph dialog atau sistem crafting. |
| 4 — The Broken Sanctum / 10 | The Last Warden dua fase, Guardian Blade. Echo Parry memberi keuntungan pada serangan tertentu yang memang parryable. | Boss dapat dikalahkan tanpa Counter. Telegraph membedakan serangan parryable/unparryable; phase 2 tetap di bawah 50% HP. |
| 5 — The Heart of the Hollow / 11 | The Unremembered; ingatan memberi konteks terhadap The Seal / The Release. | Kedua ending tetap dapat dipilih tanpa persentase koleksi tersembunyi. Flags mengubah dialog/rekap, bukan menambah ending. |

Stage2 diimplementasikan pada Phase8. Phase9 menambahkan Stage3: The First Seal/Shield, The Forgotten Names/Eye, The Last Guardian/Flame, stable IDs `echo.archive.*`. Semua tiga fragment wajib; urutan default Shield→Eye→Flame configurable melalui ArchiveReconstructionDefinition. Lore naratif tetap, clue urutan journal dibaca dari konfigurasi puzzle yang sama. Wrong order mereset activation; solved membuka gate dan reveal The Unremembered/Last Warden. Death mempertahankan fragment/puzzle; restart mengembalikan snapshot arrival. Lihat PHASE09.md untuk bukti validasi terkini. Stage4–5 tetap rencana; Phase10 memerlukan persetujuan.

## Memory Shift — proposal masa depan, ditunda oleh prompt Phase8

### Bentuk minimum

- Komponen proposed `MemoryShiftTarget` menjadi explicit tag: stable ID lokal, group ID puzzle, renderer masa kini/remnant, mode visual (visibility/material), dan optional interaction reference. Jangan menggantungkan perilaku pada nama GameObject.
- `MemoryShiftAnchor` proposed memakai `StageInteractable`, E/Square, radius/LOS/dead/pause existing. Anchor mengaktifkan satu group target yang direferensikan Inspector; tidak melakukan global Find setiap frame.
- State group: `Present → Revealed → Present`. Prototype awal menggunakan toggle dari anchor, tanpa timer dan tanpa biaya Echo Energy agar pemain sempat membaca clue. Unload/restart kembali Present. Death menutup reveal; solved puzzle policy dicatat terpisah bersama stage progression.
- Untuk tiga tuas: tiga glyph remnant bernomor/berurutan, ditempatkan berdampingan dengan tuas existing. Hint pendek tetap dapat dibaca sebagai text; jangan mengandalkan warna saja.
- Renderer remnants tidak memiliki collider solid pada implementasi awal. Material berubah memakai shared asset/MaterialPropertyBlock bila diperlukan; jangan membuat material baru setiap frame.
- Maksimum group kecil yang di-author eksplisit; tidak ada duplikasi dungeon, kamera kedua, render-world penuh, atau perubahan NavMesh global.
- Tidak ada binding global baru Phase 7.5. Anchor interaction menghindari konflik kontrol. Global toggle baru harus melalui audit mapping ketika Phase 8 direncanakan.

### Pathway opsional di masa depan

Jika temporary path benar-benar dibutuhkan puzzle, target diberi mode terpisah dengan collider dan navigasi explicit. Jangan menghilangkan lantai ketika player/enemy berada di atasnya: occupancy guard atau return point aman wajib disepakati sebelum implementasi. Ini di luar prototype clue-only Phase 8 dan memerlukan persetujuan bila memperluas scope.

### Kriteria penerimaan

1. Hanya target group aktif yang berubah; props biasa dan secret lain tidak terungkap.
2. Reveal/close repeat tidak menggandakan object/material/listener.
3. Pause/death/LOS/range dan controller sama seperti interaksi existing.
4. Tuas dapat direset dan dicoba ulang, clue selalu tersedia; restart tidak menyebabkan softlock.
5. Inventory/journal/energy dan basic combat tidak berubah oleh Shift.
6. Jumlah renderer/material dan frame time diprofilkan di laptop target; belum ada klaim performa.

## Memory Sacrifice — desain naratif tahap lanjut, belum implementasi

Keputusan **Preserve / Release** hanya muncul pada memory tertentu di node cerita yang sengaja ditempatkan. Journal mempertahankan catatan lore yang sudah dibaca; release berarti melepaskan keterikatan memori secara naratif, bukan menghapus bukti cerita atau item.

- Proposed record minimal: `(memoryId, choice: Unchosen|Preserved|Released)` pada session story state, bukan inventory baru. UI preview menjelaskan konsekuensi dialog lalu konfirmasi satu kali. Pilihan idempotent; input berulang tidak menulis dua keputusan.
- `narrativeFlag` pada Echo saat ini hanya menandai penemuan. Jangan menafsirkannya sebagai otomatis Preserved/Released.
- Default desain: keputusan tetap selama death/respawn; restart full run menghapusnya. Definisi restart per-stage versus new-run harus diputuskan sebelum multi-scene/saving diimplementasikan. Phase 7.5 tidak membuat state singleton lintas scene.
- Efek kecil: satu baris dialog guardian, interpretasi reconstruction, atau rekap sebelum final choice. Tidak perlu tree bercabang besar; authored lookup berdasarkan sedikit flag cukup.
- Preserve maupun Release adalah pilihan bermakna, bukan meter moral baik/buruk. Jangan otomatis memilih ending atas nama pemain.
- **Level, max HP, equipment, inventory, essential puzzle access dan ability unlock tetap tersedia.** Pelepasan memori tidak mematikan Counter atau Shift. Perubahan aturan ini memerlukan persetujuan desain eksplisit.
- Stage 5 tetap memperlihatkan kedua keputusan final. The Seal memperbaiki segel untuk melindungi dunia luar; The Release membuka jalan keluar dengan konsekuensi pelepasan entitas. Ingatan memperjelas harga masing-masing pilihan.

Uji mendatang: preview/cancel tidak mutate, double-confirm idempotent, kedua ending tetap tersedia untuk setiap kombinasi pilihan yang didukung, essential progression tidak hilang, death/restart sesuai policy, UI tidak menyamakan release dengan delete inventory.

## Integrasi save/load dan multi-scene nanti

Phase12: rancang snapshot versioned untuk stable echo IDs, narrative flags core, RPG state dan stage progression yang benar-benar diimplementasikan. Jangan menambahkan schema Memory Sacrifice atau sistem ekspansi spekulatif. Resolve IDs ke asset canonical; unknown/conflicting IDs memerlukan penanganan/migrasi jelas. Collected flag tidak disimpan pada ScriptableObject shared. Aturan energy saat load harus ditetapkan dan diuji; transition existing tetap reset0.

Phase8 mengimplementasikan one-shot in-memory snapshot Stage1→2 bersama RPG/HP; Phase9 memperluas tujuan ke Stage2→3. Memories/unlocks/narrative flags dipertahankan, energy0; player scene baru mengonsumsi snapshot sekali. Stage2/3 entry snapshot menjadi baseline restart; direct reload tanpa handoff memulai default loadout. Tidak ada disk save atau persistent Ethan. Transfer Stage4 dan save roundtrip belum diimplementasikan; lihat PHASE08.md dan PHASE09.md.
