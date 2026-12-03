# Echoes of Wisdom — fondasi naratif

**Review: 8 November 2026. Status: Phase15E otomatis PASS10/10;12suite Unity/wrapper0/0.** Enam refleksi pada entry existing dan catatan Sanctum kontekstual sudah diimplementasikan. Human narrative review NOT TESTED. Rincian aktual: `Docs/PHASE15E_ECHOES_OF_WISDOM.md`. Arah/usulan historis berikut bukan klaim penerapan verbatim.

## Pesan dan nilai inti

> Every memory has meaning. Every choice has consequences.

Tiga nilai: keberanian dan ketekunan; empati dan pemahaman; tanggung jawab atas pilihan. Penyampaian melalui pengalaman, lingkungan dan Memory Echo yang dapat dipilih pemain. Hindari ceramah saat combat, kuis, poin moral, popup berlebihan dan cinematic wajib.

## Arah lima region — target naratif

| Region | Tema | Usulan pesan berbahasa Inggris |
|---|---|---|
| Forsaken Gate | Keberanian dan ketekunan menghadapi ketidakpastian | “Failure is not the end. What matters is what we learn before trying again.” |
| Drowned Halls | Kesabaran dan keputusan penuh pertimbangan; baca lingkungan sebelum mengoperasikan lever | “Not every obstacle can be overcome by force. Sometimes patience reveals the way forward.” |
| Forgotten Archive | Empati; pahami fragmen dari berbagai perspektif sebelum menghakimi | “Before judging the past, understand the people who lived through it.” |
| Broken Sanctum | Tanggung jawab versus keinginan mengontrol; tugas yang berubah menjadi obsesi | “Protecting others does not mean taking away their freedom.” |
| Heart of the Hollow | Tanggung jawab dan konsekuensi pilihan Seal/Release existing | “Every choice has consequences beyond ourselves.” |

Kelima baris merupakan arah penulisan. Status empat region pada proposal14D telah superseded oleh lima region fisik14E/14F; regresi fresh15E lulus. Logika dan outcome ending tetap; tambahan teks menyoroti biaya personal Seal dan ketidakpastian Release.

## Audit canon dan sistem existing

- `Assets/_Project/ScriptableObjects/Memories/ArchiveShield.asset`: dungeon menahan entitas berbahaya, **bukan memenjarakan orang tak bersalah**.
- `ArchiveFlame.asset`: Warden melindungi segel terakhir; Ethan orang luar, bukan penjaga yang kehilangan ingatan.
- `HeartWitness.asset`: orang asing yang mencapai Heart berhak memilih, bukan mewarisi sumpah secara paksa.
- `Assets/_Project/Scripts/Stage/Stage04Progress.cs`: revelation existing menjelaskan Warden menjaga dunia dari sesuatu di bawah, dan segel terakhir masih bertahan. Revelation ini dipertahankan. Tidak ditambahkan dialogue/cutscene hook baru.
- `MemoryEchoDefinition` sudah memiliki stable ID, nama, description, lore, source, kategori serta unlock/flag opsional. `MemoryEchoPickup` memakai interaksi E/Square existing; `PlayerMemory` melakukan deduplikasi ID dan capture/restore sesi.
- `Stage01HUD.JournalText` menampilkan description dan lore; renderer dark-fantasy menggunakan teks yang sama. Refleksi dapat menjadi bagian lore tanpa menu refleksi, database atau journal kedua.
- Tidak ada asset `SanctumOath.asset` pada workspace. Proposal berikut bukan deskripsi pickup yang telah tersedia.

## Broken Sanctum — The Forgotten Promise

**Usulan teks lore historis, tidak diterapkan verbatim sebagai ucapan Warden:**

> “I swore to keep the darkness below from reaching the world above. Yet the more I feared failing that promise, the more I wished to choose for those who would come after me. The seal must hold—but their will is not mine to bind.”

**Usulan refleksi journal:**

> “Good intentions still require the right actions.”

Adaptasi ini mempertahankan tujuan segel yang sah. Konfliknya adalah dorongan Warden untuk menguasai pilihan penerus, bukan klaim bahwa dungeon adalah penjara penduduk. Persetujuan naratif diperlukan sebelum teks ini menjadi canon. Gunakan bahasa Inggris sesuai konten gameplay existing.

Jika diterapkan kelak, gunakan satu definition kategori Lore tanpa ability unlock atau flag baru; ID stabil harus diperiksa unik. Refleksi cukup ditambahkan pada lore entry yang sama. Lokasi kandidat adalah sisi pendekatan atau tempat aman di luar jalur serangan arena; pengambilan dan pembacaan opsional, tanpa membuka panel otomatis di tengah combat. Posisi final belum ditentukan/diuji.

## Lingkungan dan keterbacaan

Gunakan kembali batu, pilar rusak, struktur seremonial dan material low-poly existing untuk mengisyaratkan ordo yang runtuh. Jaga siluet Warden dan ruang dodge terbaca dari kamera isometrik. Penataan naratif tambahan, lokasi Echo, lighting atau partikel baru **belum dibuat**; validasi artistik/manual tetap diperlukan.

## Implemented, deferred, dan pemeriksaan berikutnya

**Implemented Phase15E:** enam field refleksi opsional pada definition existing; Journal menampilkan refleksi setelah lore/clue asli. The Forgotten Promise menjadi interpretasi Ethan pada entry The Last Guardian saat berada di Sanctum sesudah Warden kalah; bukan Echo/reward baru. The Weight of Choice berada pada refleksi HeartWitness tanpa mengganti Names Beneath the Stone. Konteks Sanctum mengikuti state defeat/rollback, hanya muncul di region itu. Dunia lima region, Warden/Guardian Blade dan mekanisme sesi tetap.

**Tidak diterapkan / deferred:** pickup Sanctum terpisah dan pengakuan first-person Warden; digantikan adaptasi aman di Journal. Tidak ada perubahan scene/props. Kualitas artistik/prosa, listening, perangkat fisik dan Windows profiling tetap perlu review manual; wet footsteps serta musik boss/ending khusus tetap backlog15D.2.

Acceptance15E mencakup collect, entry journal, deduplikasi, rollback/restore, region ownership, audio, ending dan regresi integrasi; hasil aktual dicatat pada laporan15E setelah selesai. Usulan di bagian sebelumnya tidak menjadi fitur runtime di luar cakupan yang disebutkan.

Tidak ada sistem moralitas, collectible baru, skill tree, dialogue/quest framework, Journal kedua, atau ending baru. Otorisasi pengguna15E menggantikan stop14D historis hanya untuk fase ini. **STOP setelah15E untuk review eksplisit.**
