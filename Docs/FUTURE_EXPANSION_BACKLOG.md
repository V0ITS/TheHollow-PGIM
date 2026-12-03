# Future Expansion Backlog

## Aturan penggunaan

**Status semua item: deferred, belum diotorisasi.** Strategi proyek adalah **CORE GAME → POLISH → EXPANSION**. Selesaikan Stage1–5, dua ending, polish/save dan final QA/build terlebih dahulu. Tidak ada item berikut yang boleh diimplementasikan otomatis pada Phase9–13; setiap pengecualian memerlukan persetujuan eksplisit pengguna.

Estimasi kompleksitas bersifat relatif, bukan komitmen waktu: Sedang = perluasan beberapa komponen/konten; Tinggi = perubahan lintas sistem dan regresi besar; Sangat tinggi = produksi konten/framework serta validasi luas. Prioritas hanya urutan evaluasi **setelah core selesai**: P1 layak dievaluasi lebih awal, P2 kemudian, P3 paling akhir. Semua tetap Optional.

| Fitur / deskripsi | Manfaat pemain | Kompleksitas | Reuse existing | Dependensi | Risiko | Prioritas |
| --- | --- | --- | --- | --- | --- | --- |
| Skill tree — pilihan perkembangan kemampuan | Variasi build | Tinggi | PlayerStats, RPG, ability unlock, UI | Core balance stabil, desain progression, save schema | Power creep, reset/migrasi, duplikasi progression | P3 |
| Additional weapon movesets — pola serangan per senjata | Variasi combat | Tinggi | PlayerCombat, ItemDefinition, equipment, hit pipeline | Animasi/telegraph, audit kontrol, balance | Kombinasi input, damage/cooldown tidak konsisten | P2 |
| New enemy families — tipe musuh tambahan | Variasi encounter | Tinggi | EnemyBrain, Health, projectile, NavMesh | Arena/telegraph, konten visual/audio, profiling | Spam, fairness, scope produksi | P2 |
| Expanded Memory Echo abilities — unlock terpilih tambahan | Reward eksplorasi bermakna | Tinggi | PlayerMemory, EchoEnergy, shared combat | Desain ability, input/resource budget, save | Tumpang tindih skill tree, trivializing encounter | P2 |
| Active Memory Shift — ungkap objek masa lalu yang ditandai | Puzzle lingkungan baru | Tinggi | StageInteractable, memory, modular props | Authoring tagged objects, visual clues, lifecycle | Softlock, collision/NavMesh, keterbacaan dua state | P2 |
| Memory Sacrifice — pilihan preserve/release memory tertentu | Konteks naratif personal | Tinggi | Journal, stable IDs, narrative flags | Desain pilihan, persistence, UI jelas | Hilangnya essential unlock, percabangan/canon, disangka wajib untuk ending | P3 |
| Echo Replay — rekonstruksi singkat peristiwa authored | Lore lebih mudah dipahami | Tinggi | Echo definitions, journal, props | Desain replay kecil, animasi/audio, reset | Berkembang menjadi cinematic framework, lifecycle | P2 |
| Memory Corruption — perubahan kondisi memory terkontrol | Ketegangan tematik | Tinggi | Memory records, flags, HUD | Aturan reversible, feedback, save migration | Menghukum eksplorasi, menghapus identitas/unlock, softlock | P3 |
| Optional dungeons — area sampingan authored | Eksplorasi tambahan | Tinggi | Prefab, generator, StageTravel, checkpoint | Core campaign selesai, konten/reward budget | Durasi membesar, farming reward, branch travel | P2 |
| New Game+ — replay dengan aturan carry-over eksplisit | Replayability | Tinggi | Snapshot, RPG, stage progression, save | Save/load andal, kedua ending selesai, scaling disetujui | Reset flags/reward salah, balance, save rusak | P1 |
| Advanced crafting — resep/material dan pembuatan item | Pilihan equipment | Sangat tinggi | Inventory, ItemDefinition, UI | Desain item/material, loot, save, ekonomi | Grind, inventory pressure, ledakan kombinasi | P3 |
| Shops/economy — transaksi item dengan currency | Pengelolaan resource | Tinggi | Inventory, potion/equipment, UI | Currency/reward design, transaksi atomic, save | Exploit transaksi, keseimbangan potion/EXP | P3 |
| Procedural dungeon generation — layout berbasis aturan | Variasi replay | Sangat tinggi | Modular prefab, NavMesh, interaction | Validator konektivitas, seed/save, placement rules | Softlock, narasi/pacing lemah, bake/performa | P3 |
| Complex branching dialogue — percabangan percakapan | Respons naratif lebih luas | Sangat tinggi | Narrative flags, journal, UI | Authoring/localization, state persistence | Ledakan kombinasi tes, scope penulisan, canon | P3 |
| Additional endings — proposal perubahan canon | Variasi resolusi | Tinggi | Flags, presentasi ending, save | Persetujuan eksplisit perubahan canon; desain narasi baru | Mengaburkan The Seal/The Release dan syarat completion | P3 |

## Batas dengan core game

- **The Seal dan The Release tetap dua ending core.** Memilih ending bukan implementasi Memory Sacrifice. Ending tambahan tidak menjadi rencana produksi hanya karena tercantum di backlog.
- Guardian Blade Phase10, boss Last Warden dan final encounter The Unremembered merupakan konten core yang sudah direncanakan, bukan persetujuan untuk moveset atau keluarga enemy tambahan.
- Polish audiovisual, camera occlusion, aksesibilitas serta permanent save/load adalah pekerjaan Phase12; stabilitas, profiling dan Windows build adalah Phase13.
- Suplemen Expo mencadangkan opening *The Awakening*, animasi karakter existing, presentasi boss/ending ringkas dan persiapan demo5–10 menit sebagai polish Phase12, bukan sistem ekspansi gameplay. Detail dan batas implementasi: [EXPO_PRESENTATION_ROADMAP.md](EXPO_PRESENTATION_ROADMAP.md). Belum diimplementasikan.
- Proposal Shift/Sacrifice terdahulu di [MEMORY_GAME_DESIGN.md](MEMORY_GAME_DESIGN.md) disimpan sebagai referensi desain historis, bukan instruksi implementasi.
- Bila ide baru muncul, catat manfaat, kompleksitas, reuse, dependensi, risiko dan prioritas di sini. Promosi ke pekerjaan aktif hanya setelah persetujuan pengguna serta inspeksi state proyek terbaru.
