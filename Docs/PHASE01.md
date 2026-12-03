# Phase 1 — Project inspection and setup

## Acuan

Master Development Prompt terbaru: lima stage, target 30–60 menit, dua ending (The Seal dan The Release), 13 fase, berhenti untuk konfirmasi setelah setiap fase. Phase 1 hanya inspeksi dan persiapan; tidak menambahkan gameplay.

## Hasil inspeksi

| Area | Keadaan saat inspeksi |
| --- | --- |
| Unity | 6000.6.4f1, revision 12bfff696524; Editor yang sama tersedia di mesin |
| URP | 17.6.0, terpasang dan resolved |
| Input System | 1.20.0, terpasang dan resolved |
| IDE integration | Rider 3.0.38, Visual Studio 2.0.26 |
| Dependency render | Render Pipelines Core, Universal Config, Shader Graph 17.6.0 |
| Dependency lainnya | Burst 2.0.0, Collections 6.6.0, Test Framework 1.8.0; daftar lengkap di Packages/packages-lock.json |
| Modul Unity | Physics, Animation, Audio, IMGUI, UIElements, JSON serialization, AI, dan modul bawaan lainnya |
| Pipeline aktif | HollowURP → HollowRenderer; Graphics memakai URP, quality Standalone default level 5 memakai URP yang sama |
| Quality lainnya | Tidak memiliki override pipeline; mengikuti default Graphics URP |
| Rendering | Linear color space, HDR aktif, MSAA 2x, shadow distance 40 |
| Input backend | activeInputHandler = 1: Input System Package (New), bukan legacy |
| Action maps | Gameplay: Move, BasicAttack, SpecialAttack, Dodge, Interact, UsePotion; UI: Inventory, Pause |
| Scene | Awalnya Stage01_ForsakenGate.unity; pada Phase 6 dimigrasikan dengan persetujuan ke Phase01_SetupDiagnostics.unity, isi/GUID tetap. Stage01 kini stage playable baru yang aktif dalam build list. |
| Windows support | Folder modul windowsstandalonesupport tersedia; executable belum dibangun |
| Asset eksternal | Tidak ditemukan konten pihak ketiga; tidak ada unduhan asset dilakukan |

### Skrip yang sudah ada

- `Assets/_Project/Scripts/Core/SetupInputProbe.cs`: diagnostik input dan panel IMGUI sementara, tanpa movement/combat.
- `Assets/_Project/Editor/ProjectSetup.cs`: generator asset setup dan validasi.
- `Assets/_Project/Editor/SetupPlayModeCheck.cs`: smoke test headless melalui Play Mode.

UnityEditor hanya digunakan pada dua skrip di folder Editor. Belum ada PlayerController, CharacterController pemain, kamera follow, AI, inventory, save, atau UI gameplay.

### Aset yang sudah ada

- Scene greybox: sembilan instance lantai, dua dinding, kapsul Ethan statis, kamera orthographic, directional light, dan SetupDiagnostics.
- Prefab `Assets/_Project/Prefabs/Dungeon/GreyboxFloor.prefab`.
- Tiga material: GreyboxStone, GreyboxFloor, EthanPlaceholder.
- Settings: HollowURP, HollowRenderer, HollowInputActions.
- Asset otomatis URP pada root Assets: UniversalRenderPipelineGlobalSettings dan DefaultVolumeProfile.
- Belum ada model/animasi karakter, clip audio, musuh, MainMenu, atau Stage02–05.

## Kompatibilitas dan perubahan minimum

1. Editor, paket utama, dan API yang dipakai berhasil dikompilasi bersama. Tidak perlu upgrade/downgrade atau paket tambahan pada fase ini.
2. TextMeshPro/UGUI dan paket AI Navigation belum ada dalam resolved packages. Modul `com.unity.modules.ui` bukan paket UGUI; modul AI bukan paket authoring NavMesh. Evaluasi pemasangan saat fase UI/navigasi membutuhkan fitur tersebut.
3. UI action map saat ini hanya Inventory/Pause, belum binding navigasi UI lengkap. InputSystemUIInputModule atau binding UI tambahan ditentukan saat canvas UI dibuat.
4. Generator folder dipersempit ke kebutuhan setup: Materials, Prefabs/Dungeon, Scenes, Scripts/Core, Settings, Editor. Semua folder ini sudah ada sehingga tidak perlu membuat folder baru. Folder lama dipertahankan; folder Puzzles/Objectives baru dibuat saat implementasinya diperlukan.
5. Validator diperkuat untuk memeriksa renderer URP, backend input, Linear color space, dan missing scripts. Saat dipanggil interaktif, validator meminta penyimpanan scene yang berubah sebelum membuka scene setup.
6. Dokumentasi diselaraskan dengan 13 fase, dua ending, dan kewajiban konfirmasi setiap fase.

## Verifikasi yang benar-benar dijalankan

Unity Editor dijalankan dengan `-batchmode -nographics`, menggunakan `TheHollowBelow.Editor.SetupPlayModeCheck.Run`.

- Exit code **0**.
- Tidak ditemukan `error CS`, `warning CS`, atau `Exception:` pada log run ini.
- `HOLLOW_VALIDATION_OK`: konfigurasi dan referensi scene lulus.
- `HOLLOW_PLAYMODE_OK`: masuk Play Mode, berjalan tiga detik, kembali ke Edit Mode tanpa runtime error yang ditangkap pemeriksa.
- SHA-256 scene sebelum/sesudah identik: scene yang sudah ada tidak ditimpa.
- Log memuat pesan layanan lisensi `Access token is unavailable; failed to update` saat startup. Pesan tersebut tidak menghalangi kompilasi atau smoke test pada run ini.

Log lokal: `C:\Users\acer\AppData\Local\Temp\opencode\hollow-phase01.log`.

**Belum diuji:** render GPU, kualitas visual, input keyboard/mouse fisik, gameplay manual, dan Windows build. Smoke test headless tidak membuktikan hal-hal tersebut.

## Langkah manual Unity Editor

1. Buka proyek menggunakan Unity 6000.6.4f1.
2. Buka `Assets/_Project/Scenes/Phase01_SetupDiagnostics.unity` (path diagnostics setelah migrasi Phase 6).
3. Periksa Console, lalu Play dan klik Game view.
4. Pastikan lantai/dinding/kapsul terlihat dan material tidak magenta.
5. Uji WASD dan ketujuh tombol aksi lain; panel harus memperlihatkan Move atau nama action sesuai binding di README. Ethan memang masih statis.
6. Stop lalu Play kembali untuk memeriksa lifecycle input.

Tidak ada pemasangan komponen atau referensi Inspector manual yang diwajibkan untuk Phase 1; scene sudah memiliki referensi input. Generator setup tidak perlu dijalankan ulang untuk mencoba scene ini.

## Batas penyelesaian

Persiapan teknis Phase 1 dan validasi otomatis selesai. Playtest visual/input manual masih menunggu. Phase 2 belum dimulai dan menunggu konfirmasi pengguna.
