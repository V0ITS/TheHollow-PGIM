# THE HOLLOW BELOW

Proyek akhir semester: Action RPG / dungeon crawler single-player offline untuk Windows, dengan visual low-poly dark fantasy dan kamera isometrik. Protagonis: Ethan Cole, 23 tahun, terjebak di dungeon yang menyegel The Unremembered.

**SIMPLE TO PLAY. MEMORABLE TO EXPERIENCE.** Proyek Expo universitas dengan tiga signature: **Memory Echo**, **Echo Counter**, dan **Memory-Based Puzzles**. Strategi: **Core Game → Polish → Expansion**. Opening *The Awakening*, polish animasi/cinematic ringan serta demo5–10 menit dicadangkan untuk Phase12 dan belum diimplementasikan. Lihat [Roadmap identitas Expo dan presentasi](Docs/EXPO_PRESENTATION_ROADMAP.md).

## Status: Phase 11 — The Heart of the Hollow

**Tambahan Phase12 puzzle/world consistency selesai secara implementasi dan otomatis:** clue kausal/journal, optional oath/restoration readings dan guard-return AI. Integrated acceptance serta lima regresi terpisah exit0; manual difficulty/visual/fairness pending. Lihat [Docs/PHASE12_PUZZLE_WORLD.md](Docs/PHASE12_PUZZLE_WORLD.md). STOP, tunggu otorisasi berikutnya; hasil Phase12A berikut adalah baseline historis.
 
**Phase12A selesai secara implementasi/audit dan validasi otomatis:** CoreAcceptanceChecks final serta lima regresi terpisah exit0; dua campaign Stage1→5→Seal/Release, fix input Cancel+Interact, audit animasi/cinematic/save. Lihat [Docs/PHASE12A.md](Docs/PHASE12A.md) untuk evidence dan manual acceptance yang masih pending. **STOP sebelum Phase12B; tunggu persetujuan eksplisit.** Animasi/cinematic/audio/save belum diimplementasikan. Ringkasan Phase11 di bawah adalah baseline historis.

**Core Stage1–5 dan dua ending implementation-complete, lulus validasi otomatis.** Stage5 tersimpan di `Assets/_Project/Scenes/Stage05_HeartOfTheHollow.unity`: empat area, The Unremembered dua fase, optional Memory Echo, dua pilihan ending dengan konfirmasi. Stage4 E/Square Continue membawa snapshot ke Stage5; Restart Stage5 rollback kedatangan. Generator, Stage05Checks final beserta Stage1–4/RPG/Memory, serta seluruh regresi Phase1–5 **exit0**. Manual acceptance pending. Acuan [Docs/PHASE11.md](Docs/PHASE11.md). Batas aktif **STOP sebelum Phase12**. Status Phase10/9 berikut merupakan baseline historis.

**Stage4 tersimpan dan lulus validasi otomatis:** `Assets/_Project/Scenes/Stage04_BrokenSanctum.unity`. Empat area compact, Last Warden dua fase/tiga serangan, Guardian Blade +4, gate/reveal/completion dan Stage3→4 E/Square Continue. Stage04Checks beserta Stage1–3/RPG/Memory serta seluruh regresi Phase1–5 exit0. Manual acceptance pending. Status, balance, retry dan checklist: **[Docs/PHASE10.md](Docs/PHASE10.md)**.

**Stage3 tersimpan dan lulus automated validation:** `Assets/_Project/Scenes/Stage03_ForgottenArchive.unity`. Lima area archive, tiga Arcane Wisp, tiga fragment wajib dan puzzle **Shield → Eye → Flame**. Clue journal mengikuti konfigurasi sequence. Setelah Stage2 selesai, **E/Square Continue** membawa RPG/memory/HP ke Stage3, energy0; **Enter/Cross Restart** tetap tersedia. Restart Stage3 memulihkan loadout kedatangan. Panduan: **[Docs/PHASE09.md](Docs/PHASE09.md)**. Menu: **Tools > The Hollow Below > Generate Stage 3**. Phase10 belum dimulai.

**Stage2 tersedia:** `Assets/_Project/Scenes/Stage02_DrownedHalls.unity`, lima area, tiga Mire Crawler, puzzle **II → I → III**, clue Memory Echo, Iron Sword +2 dan dua checkpoint. Setelah Stage1 selesai, **E/Square Continue** membawa RPG/memory/current HP ke Stage2; Enter/Cross tetap Restart. Stage2 Restart memulihkan loadout saat masuk, bukan menghapus hasil Stage1. Buka Stage2 langsung untuk loadout default. Panduan: **[Docs/PHASE08.md](Docs/PHASE08.md)**. Generator aman: **Tools > The Hollow Below > Generate Stage 2**.

Stage1 kini memiliki satu **Memory Echo guardian opsional** di Awakening Chamber (4,0,5). Ambil dengan **E/Square** untuk membuka Echo Counter. Parry sukses memberi **25 Echo Energy**; **R/L2** memakai50 energy untuk Counter. Buka **Tab/touchpad**, pilih **Memory Journal** setelah delapan slot, lalu Enter/Cross untuk membaca lore. Echo tidak diperlukan untuk key/gate/exit. Panduan: **[Docs/PHASE07_5_MEMORY_SYSTEMS.md](Docs/PHASE07_5_MEMORY_SYSTEMS.md)**; roadmap/desain Shift dan Sacrifice: **[Docs/MEMORY_GAME_DESIGN.md](Docs/MEMORY_GAME_DESIGN.md)**.

Stage 1 kini memiliki **inventory Tab/touchpad**, pemilihan slot arrows/D-pad, **Enter/Cross equip**, **Q/Triangle healing potion**, dan EXP dari Skeleton. Rusty Sword adalah starting equipment; death mempertahankan RPG state, Restart Stage mengembalikan level 1 dan tiga potion. Integrasi sudah tersimpan; menu additive **Tools > The Hollow Below > Configure Stage 1 RPG**. Panduan/test: **[Docs/PHASE07.md](Docs/PHASE07.md)**.

**Mainkan `Assets/_Project/Scenes/Stage01_ForsakenGate.unity`**: explore → inspect gate dengan **E/Square** → key di storage timur → unlock gate → exit → **Enter/Cross Restart Stage**. Menu: **Tools > The Hollow Below > Generate Stage 1**. Stage 1 dan regresi Phase 1–5 lulus otomatis; visual/controller fisik/performa/build masih pending. Panduan: **[Docs/PHASE06.md](Docs/PHASE06.md)**.

**Buka `Assets/_Project/Scenes/EnemyCombatTest.unity`** untuk Lost Skeleton, Mire Crawler, Arcane Wisp dan parry **F/L1**. Pause **Escape/Options**, lalu **panah kiri/kanan atau D-pad** untuk memilih/reset satu musuh aktif. Menu: **Tools → The Hollow Below → Generate Enemy Combat Test**. Skeleton/parry gate dan seluruh regresi Phase 2–5 lulus; visual/controller fisik masih pending. Panduan lengkap: **[Docs/PHASE05.md](Docs/PHASE05.md)**.

**`Assets/_Project/Scenes/CombatTest.unity`** kini tersedia: basic/Wide Slash, dodge, HP, dummy, checkpoint respawn dan HUD. Menu **Tools → The Hollow Below → Generate Combat Test** mempertahankan scene existing. Automated Play Mode combat dan regresi Phase 2/3 lulus. Panduan kontrol, pause diagnostics dan manual acceptance: **[Docs/PHASE04.md](Docs/PHASE04.md)**.

Prototype empat ruangan terhubung kini tersedia di **`Assets/_Project/Scenes/DungeonPrototype.unity`**. Scene memakai player/input/kamera Phase 2, 14 prefab modular, tujuh material URP, torches, dan gerbang terangkat. Generation, konektivitas dan walk-through Play Mode otomatis lulus. Panduan serta batas verifikasi: **[Docs/PHASE03.md](Docs/PHASE03.md)**. Progres ringkas: **[DEVELOPMENT_PROGRESS.md](DEVELOPMENT_PROGRESS.md)**.

Menu generator: **Tools → The Hollow Below → Generate Dungeon Prototype**. Scene yang sudah ada tidak ditimpa.

Scene `PlayerMovementTest` tetap tersedia untuk movement regression. Combat foundation tersedia di CombatTest; enemy AI/parry tersedia di EnemyCombatTest. Stage1–3 memakai progression dan RPG inventory/journal; Stage4–5 dan ending belum diimplementasikan. Visual dan controller fisik tetap memerlukan playtest.

### Coba Phase 2

1. Buka proyek dengan Unity **6000.6.4f1**.
2. Buka `Assets/_Project/Scenes/PlayerMovementTest.unity`, lalu **Play** dan klik Game view.
3. Gunakan **WASD / left stick** untuk bergerak dan **right stick** untuk menghadap. Marker biru pada wajah menunjukkan arah depan.
4. Uji dinding, pilar, dan lorong di sisi utara ruangan.
5. Panduan Inspector, kontrol, controller USB/Bluetooth, serta bukti pengujian tersedia di **[Docs/PHASE02.md](Docs/PHASE02.md)**.

Generator: **The Hollow Below → Phase 2 → Create Movement Test**. Scene dan prefab yang sudah ada dipertahankan. Binding yang belum ada ditambahkan ke asset input yang sama.

### Versi proyek

| Komponen | Versi |
| --- | --- |
| Unity Editor | **6000.6.4f1** |
| Universal Render Pipeline | **17.6.0** |
| Input System | **1.20.0** |
| Bahasa / target | C# / Windows PC |

Versi dipilih berdasarkan Editor dan paket yang tersedia di mesin pengembangan. Commit `Assets` beserta `.meta`, `Packages`, dan `ProjectSettings`; abaikan cache `Library`.

## Scene diagnostik Phase 1 (tetap tersedia)

1. Unity Hub → **Add project from disk** → pilih folder `D:\the hollow`.
2. Buka dengan **6000.6.4f1** dan tunggu import serta kompilasi selesai.
3. Buka `Assets/_Project/Scenes/Phase01_SetupDiagnostics.unity` (dipindahkan pada Phase 6 dengan isi/GUID tetap).
4. Tekan **Play**, lalu klik Game view agar input mendapat fokus.
5. Lantai, dua dinding, serta kapsul Ethan harus terlihat dari kamera isometrik. Material tidak boleh berwarna magenta.
6. Tekan WASD: nilai `Move` pada panel diagnostik harus berubah dan kembali nol saat dilepas. W+D harus menghasilkan vektor diagonal ternormalisasi (sekitar 0.71, 0.71).
7. Uji LMB, RMB, Space, E, Q, Tab, Esc: `Input terakhir` harus menampilkan nama aksi yang sesuai. Saat ini tombol hanya menguji binding, belum menjalankan gameplay.
8. Stop lalu Play kembali: panel input harus tetap berfungsi. Periksa **Window → General → Console** untuk error atau exception.

Jika asset setup belum ada, jalankan **The Hollow Below → Setup → Create Initial Project Assets**. Generator mempertahankan asset dan scene yang sudah ada; simpan pekerjaan sebelum menjalankannya. Editor dapat meminta restart setelah perubahan backend input.

## Setup GameObject dan Inspector

| Objek / asset | Komponen atau pengaturan |
| --- | --- |
| `Main Camera` | Camera orthographic, AudioListener, URP additional camera data, tag MainCamera; kamera statis untuk setup |
| `Dungeon Key Light` | Directional Light, soft shadows |
| `GreyboxRoom` | 9 instance prefab lantai dan 2 cube dinding dengan collider bawaan |
| `Ethan_Placeholder_Static` | Capsule mesh, renderer, capsule collider; belum PlayerController |
| `SetupDiagnostics` | `SetupInputProbe`; field **Input Actions** → `HollowInputActions` |
| `Settings/HollowURP.asset` | Default render pipeline di Graphics dan pipeline Quality aktif |
| `Settings/HollowRenderer.asset` | Renderer yang digunakan `HollowURP` |
| `Settings/HollowInputActions.inputactions` | Map Gameplay dan UI; lihat kontrol di bawah |

`SetupInputProbe` membuat salinan runtime InputActionAsset, memasang callback saat enable, dan membersihkannya saat disable. Ini hanya diagnostik sementara, bukan fondasi UI gameplay. `ProjectSetup` berada di folder `Editor` sehingga tidak masuk ke player build.

## Kontrol yang disiapkan

| Input | Action |
| --- | --- |
| WASD | Gameplay/Move |
| Left mouse | Gameplay/BasicAttack |
| Right mouse | Gameplay/SpecialAttack |
| Space | Gameplay/Dodge |
| E | Gameplay/Interact |
| Q | Gameplay/UsePotion |
| Tab | UI/Inventory |
| Esc | UI/Pause |

## Dokumen

- [Rencana pengembangan 13 fase](Docs/DEVELOPMENT.md)
- [Inspeksi proyek Phase 1](Docs/PHASE01.md)
- [Player, controller, kamera, dan verifikasi Phase 2](Docs/PHASE02.md)
- [Dungeon modular dan verifikasi Phase 3](Docs/PHASE03.md)
- [Combat, health, dodge dan respawn Phase 4](Docs/PHASE04.md)
- [Enemy AI, parry, stagger dan encounter Phase 5](Docs/PHASE05.md)
- [Stage 1 lengkap, interaksi dan progression Phase 6](Docs/PHASE06.md)
- [Inventory, equipment, consumable dan EXP Phase 7](Docs/PHASE07.md)
- [Memory foundation dan Counter Phase 7.5](Docs/PHASE07_5_MEMORY_SYSTEMS.md)
- [Drowned Halls dan transfer Stage1→2 Phase 8](Docs/PHASE08.md)
- [Forgotten Archive, reconstruction dan transfer Stage2→3 Phase 9](Docs/PHASE09.md)
- [Arsitektur dan pemisahan tanggung jawab](Docs/ARCHITECTURE.md)
- [Hasil verifikasi iterasi](Docs/VERIFICATION.md)

**Phase9 selesai secara implementasi dan automated validation: HOLLOW_STAGE03_CHECKS_OK beserta seluruh regresi Phase1–8, semua exit0. Manual acceptance pending. Berhenti sebelum Phase10.**
