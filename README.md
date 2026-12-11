# THE HOLLOW BELOW

Proyek akhir semester: Action RPG / dungeon crawler single-player offline untuk Windows, dengan visual low-poly dark fantasy dan kamera **third person view**. Protagonis: Ethan Cole, 23 tahun, terjebak di dungeon yang menyegel The Unremembered.

**SIMPLE TO PLAY. MEMORABLE TO EXPERIENCE.** Proyek Expo universitas dengan tiga signature: **Memory Echo**, **Echo Counter**, dan **Memory-Based Puzzles**.

## Cara bermain di Editor

1. Buka proyek dengan Unity **6000.6.4f1** dan tunggu import serta kompilasi selesai.
2. Buka `Assets/_Project/UI/MainMenu.unity`, tekan **Play**, lalu pilih **START**.
3. START memuat dunia terhubung `Assets/_Project/World14E/FiveRegions.unity`, yang men-stream lima region secara additive: Forsaken, Drowned, Archive, Sanctum dan Heart.

Scene campaign lama `Assets/_Project/Scenes/Stage01_ForsakenGate.unity` sampai `Stage05_HeartOfTheHollow.unity` masih tersedia dan dapat dimainkan langsung.

## Kamera third person

- Kamera mengikuti dari belakang bahu Ethan (perspektif, FOV 60).
- **Mouse** atau **stik kanan** memutar kamera; pitch dibatasi.
- Spring arm menarik kamera mendekat bila terhalang dinding atau pilar.
- Ethan menghadap arah gerak. Serangan dan deflect otomatis menghadap musuh terdekat bila tidak ada input arah.
- Kursor terkunci saat bermain dan terbuka saat pause, inventory, layar kalah atau pilihan ending.
- Pengaturan (jarak, sensitivitas, invert Y, collision) ada di komponen `ThirdPersonCamera` pada Main Camera.

## Kontrol

| Aksi | Keyboard / mouse | DualShock 4 |
| --- | --- | --- |
| Bergerak | WASD | Stik kiri |
| Putar kamera | Mouse | Stik kanan |
| Basic attack / combo | Klik kiri | R2 |
| Heavy attack senjata | Klik kanan | R1 |
| Dodge | Space | Cross |
| Deflect / tahan Guard | F | L1 |
| Echo Counter | R | L2 |
| Interaksi | E | Square |
| Healing potion | Q | Triangle |
| Inventory / Journal | Tab | Touchpad |
| Pause | Esc | Options |

## Versi proyek

| Komponen | Versi |
| --- | --- |
| Unity Editor | **6000.6.4f1** |
| Universal Render Pipeline | **17.6.0** |
| Input System | **1.20.0** |
| Bahasa / target | C# / Windows PC |

Commit `Assets` beserta `.meta`, `Packages`, dan `ProjectSettings`; abaikan cache `Library`.

## Struktur

| Folder | Isi |
| --- | --- |
| `Assets/_Project/Scripts` | Kode runtime: Player, Combat, Enemies, AI, RPG, Memory, Stage, World, UI |
| `Assets/_Project/Editor` | Tool setup/generator konten (menu **Tools → The Hollow Below**) |
| `Assets/_Project/World14B`–`World14E` | Scene dunia terhubung dan region |
| `Assets/_Project/Scenes` | Scene campaign Stage1–5 |
| `Assets/_Project/UI` | Main menu dan aset UI |
