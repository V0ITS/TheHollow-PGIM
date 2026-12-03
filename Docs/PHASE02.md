# Phase 2 — Player, DualShock 4, dan kamera isometrik

## Status

Implementasi dan generation selesai. Unity Editor 6000.6.4f1 berhasil mengompilasi serta menjalankan integration checks di Play Mode headless pada 21 Oktober 2026, exit code **0**, marker `HOLLOW_PHASE2_CHECKS_OK`. Tidak ditemukan error/warning C# pada run final. URP 17.6.0 dan Input System 1.20.0 digunakan tanpa paket tambahan.

**Belum dilakukan:** playtest visual interaktif, keyboard/mouse fisik, DualShock 4 USB/Bluetooth fisik, atau build Windows. Dukungan binding/layout tidak sama dengan bukti perangkat fisik bekerja.

## Aset dan kode

### File baru pada Phase 2

- `Assets/_Project/Scripts/Player/PlayerInputHandler.cs`
- `Assets/_Project/Scripts/Player/PlayerController.cs`
- `Assets/_Project/Scripts/Player/IsometricCameraFollow.cs`
- `Assets/_Project/Editor/PlayerTestSceneGenerator.cs`
- `Assets/_Project/Editor/PlayerMovementChecks.cs`
- `Assets/_Project/Scenes/PlayerMovementTest.unity`
- `Assets/_Project/Prefabs/Player/Ethan.prefab`
- `Assets/_Project/Materials/MovementAccent.mat`
- `Assets/_Project/Materials/EthanSkin.mat`
- `Assets/_Project/Materials/EthanBoots.mat`
- Semua asset/script baru di atas memiliki `.meta` yang dibuat Unity.
- `Docs/PHASE02.md`

### File diperbarui

- `Assets/_Project/Settings/HollowInputActions.inputactions`: binding gamepad, Aim, UI actions, control schemes; ID action/binding lama dipertahankan.
- `README.md`, `Docs/DEVELOPMENT.md`, `Docs/ARCHITECTURE.md`, `Docs/VERIFICATION.md`: status/panduan.
- `.planning/STATE.md` dan `.planning/.continue-here.md`: kontinuitas sesi. HANDOFF.json dikonsumsi saat resume.

Scene Stage01 lama dipertahankan. Manifest paket dan build scene list tidak memerlukan perubahan. Scene test dibuka langsung lewat Editor, belum dimasukkan sebagai alur game Windows.

## Cara mencoba di Unity

1. Buka `D:\the hollow` dengan Editor **6000.6.4f1**.
2. Tunggu import selesai dan buka **Window → General → Console**.
3. Buka `Assets/_Project/Scenes/PlayerMovementTest.unity`.
4. Tekan **Play**, lalu klik Game view untuk fokus input.
5. WASD bergerak relatif layar/kamera. Diagonal tidak lebih cepat daripada arah lurus.
6. Ethan berupa figur block low-poly. Marker biru di wajah adalah arah +Z lokal/depan; kaki berawal di permukaan lantai.
7. Jalan menuju dinding, pilar, dan lorong utara: collider harus menahan pemain, lorong dapat dilalui hingga dinding ujung.
8. Kamera mengikuti tanpa ikut berputar bersama Ethan. Uji pada Game view 1280×720 dan 1920×1080.
9. Stop lalu Play lagi. Pastikan input aktif kembali dan Console tidak menampilkan error fitur.

Scene ini memiliki lantai 20×20 unit, empat sisi perimeter (sisi utara memiliki bukaan), empat pilar dan lorong lebar 3 unit. Tidak ada musuh, HUD gameplay, menu, attack, potion, atau inventory gameplay pada Phase 2.

## Inspector dan tanggung jawab

| Objek/komponen | Konfigurasi |
| --- | --- |
| Ethan / CharacterController | Height 1.8, radius 0.32, center (0,0.9,0), skin width 0.03, step offset 0.25, slope limit 45, min move distance 0 |
| Ethan / PlayerInput | Actions HollowInputActions; default map Gameplay; default scheme KeyboardMouse; notification Invoke C Sharp Events; automatic scheme switching aktif |
| Ethan / PlayerInputHandler | Membaca action milik PlayerInput; enable/disable Gameplay dan UI bersama lifecycle komponen |
| Ethan / PlayerController | Movement Camera → Main Camera; walk speed 4.5; acceleration 24; rotation speed 12; gravity -9.81; terminal speed 30 |
| Main Camera | Orthographic size 10; AudioListener dan URP camera data |
| IsometricCameraFollow | Target → Ethan; offset (-10,12,-10); fixed angles (40,45,0); smooth time 0.15 |
| Geometry | BoxColliders pada lantai, dinding, pilar; model visual Ethan tidak memiliki collider anak |

PlayerController memakai CharacterController.Move sekali per frame dengan deltaTime pada displacement. Analog magnitude dipertahankan, diagonal dibatasi ke 1, percepatan/perlambatan bertahap, gravitasi memiliki batas kecepatan jatuh. Facing menggunakan right stick bila aktif, jika tidak maka arah movement; idle mempertahankan facing terakhir. `FacingDirection` tersedia untuk combat di fase berikutnya.

Kamera memakai LateUpdate dan SmoothDamp dengan rotasi tetap. Prefab Ethan memakai fallback Camera.main jika dipasang di scene baru; scene test sudah menyimpan referensi eksplisit. Saat memakai prefab di scene lain, pasang kamera bertag MainCamera dan isi target follow.

## Mapping input

Nama map/action lama digunakan untuk kompatibilitas Phase 1: `Gameplay` setara map `Player` dalam usulan; `BasicAttack` setara `Attack`, `UsePotion` setara `Potion`. Inventory dan Pause tetap pada UI map. Hanya Move dan Aim yang menjalankan gameplay saat ini.

| Action | Keyboard/mouse | Logical gamepad / label umum DS4 |
| --- | --- | --- |
| Gameplay/Move | WASD | Left stick |
| Gameplay/Aim | Facing mengikuti gerak | Right stick |
| Gameplay/BasicAttack | LMB | rightTrigger / R2 |
| Gameplay/SpecialAttack | RMB | rightShoulder / R1 |
| Gameplay/Dodge | Space | buttonSouth / Cross |
| Gameplay/Interact | E | buttonWest / Square |
| Gameplay/UsePotion | Q | buttonNorth / Triangle |
| UI/Inventory | Tab | DualShock touchpadButton; fallback Gamepad/select (umumnya Share pada DS4) |
| UI/Pause | Escape | start / Options |
| UI/Navigate | Arrow keys | Left stick, D-pad |
| UI/Submit | Enter | buttonSouth |
| UI/Cancel | Escape | buttonEast |
| UI/Point, Click, Scroll | Mouse position, LMB, scroll | Navigasi menu memakai Navigate/Submit/Cancel |

Label fisik dapat berbeda jika OS mengekspos controller melalui layout/driver lain. Gunakan **Window → Analysis → Input Debugger** untuk memeriksa kontrol yang benar-benar dikenali. Touchpad gesture/posisi tidak dipakai, hanya click.

Scene ini belum memiliki EventSystem/canvas. Saat UI ditambahkan pada fase berikutnya, gunakan InputSystemUIInputModule dengan action UI di atas; jangan memakai StandaloneInputModule legacy. UGUI/TMP belum ditambahkan.

## Deadzone dan switching

- Stick memakai processor deadzone bawaan kontrol Input System, tanpa processor deadzone kedua di binding.
- Nilai default yang terukur pada run: **min 0.125**, **max 0.925**. Nilai di bawah min menjadi nol; input antara min/max dinormalisasi ke rentang 0–1.
- Jika controller fisik drift, buat Input Settings asset melalui **Edit → Project Settings → Input System Package → Create settings asset**, lalu atur Default Deadzone Min/Max. Mulai dari min 0.15–0.2 bila memang diperlukan; uji kedua stick lagi.
- PlayerInput single-player memilih control scheme berdasarkan aktivitas perangkat. Keyboard/mouse dan gamepad tidak dipakai serentak sebagai dua sumber movement; perpindahan mengikuti perangkat aktif.
- Input test headless memakai pengaturan fokus dan update khusus dalam memori. Pengaturan tersebut dipulihkan pada akhir run dan bukan perubahan konfigurasi gameplay proyek.

## Checklist DualShock 4 fisik (masih pending)

- [ ] USB: hubungkan kabel yang mendukung data; Windows dan Input Debugger mengenali gamepad.
- [ ] Play scene test, gerakkan left stick perlahan/penuh: arah kamera-relative dan kecepatan analog sesuai.
- [ ] Right stick mengubah facing secara halus; arah gerak dapat berbeda dari facing.
- [ ] Lepas right stick sambil berjalan: facing kembali mengikuti movement. Lepas kedua stick: berhenti tanpa drift, facing bertahan.
- [ ] Gunakan WASD lalu gamepad bergantian: movement tidak tersangkut. Cek PlayerInput current control scheme di Inspector runtime.
- [ ] Cabut controller saat stick aktif: tidak ada gerak terus-menerus; sambungkan lagi dan gerakkan stick.
- [ ] Verifikasi R2/R1/Cross/Square/Triangle/Options di Input Debugger; ini binding saja, belum menjalankan gameplay.
- [ ] Touchpad click terdeteksi; jika layout tidak menyediakan touchpadButton, uji fallback select/Share.
- [ ] Bluetooth: pair melalui Windows, pastikan Input Debugger mengenali perangkat, ulangi langkah di atas termasuk disconnect/reconnect.
- [ ] Gerak sekitar dinding/lorong dan kamera terasa stabil; tidak ada jitter atau error Console.

DS4Windows dan plugin pihak ketiga tidak dibutuhkan oleh implementasi ini. Jika perangkat tidak dikenali, periksa kabel/pairing/driver serta layout Input Debugger sebelum menyimpulkan masalah kompatibilitas. Pengujian USB tidak membuktikan Bluetooth bekerja, dan sebaliknya.

## Bukti pengujian otomatis

Run final: `C:\Users\acer\AppData\Local\Temp\opencode\hollow-phase02-checks.log`.

| Pemeriksaan | Hasil |
| --- | --- |
| Kompilasi Unity Editor | Lulus; tidak ada error/warning C# pada run final |
| Generator berulang | Lulus; konten scene test, prefab, input, dan Stage01 identik sebelum/sesudah pengulangan |
| Validasi Phase 1 setelah perluasan input | Lulus, HOLLOW_VALIDATION_OK |
| Referensi scene dan missing script | Lulus |
| Grounded awal | Lulus |
| Kecepatan keyboard lurus vs diagonal | Keduanya 3.375 unit / 0.75 detik setelah akselerasi |
| Framerate independence | Lulus pada timestep simulasi 30 dan 120 fps; bukan benchmark performa |
| Analog | Partial stick: 1.582; full stick: 3.375 unit / 0.75 detik |
| Aim/facing | Lulus: aim priority, movement simultan, aim release, idle retention |
| Deadzone | Input stick 0.05 tidak menggerakkan/memutar pemain |
| Kamera | Follow settle dan rotasi (40,45,0) tetap |
| Collision | East wall, pilar, lorong, dinding ujung |
| Gravitasi | Jatuh dari y=3 lalu grounded di lantai |
| Input lifecycle | Handler disable/enable serta GameObject re-enable lulus |
| Perangkat virtual | Keyboard↔gamepad, mouse binding, disconnect/reconnect lulus |
| DualShock virtual | Resolusi left/right stick dan touchpad click lulus; bukan HID fisik |

Percobaan awal mengungkap kesalahan API test dan aturan fokus headless, kemudian diperbaiki. Pengukuran framerate awal juga mengenai pilar karena titik start pengukuran terlalu jauh; warmup diubah menjadi durasi tetap agar jalur pengujian bebas hambatan. Run final lulus seluruh assertion. Startup mencatat kegagalan refresh token lisensi, namun entitlement dan eksekusi Editor berhasil.

### Menjalankan ulang

Simpan pekerjaan dan tutup Editor proyek ini terlebih dahulu. PowerShell:

```powershell
$process = Start-Process -FilePath 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -ArgumentList '-batchmode -nographics -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.PlayerMovementChecks.Run -logFile "D:\the hollow\Logs\phase02-checks.log"' -PassThru -Wait
$process.ExitCode
```

Tanpa `-quit`: checker keluar sendiri dengan kode 0/1. Checker memasang callback pada PlayerLoop hanya pada proses batch, memakai timestep deterministik dan perangkat virtual, serta menjalankan generator secara non-destruktif. File test berada di folder Editor dan tidak masuk build.

## Batas fase

Phase 2 selesai secara implementasi/generation/validasi otomatis, dengan checklist manual di atas masih terbuka. Phase 3 belum dimulai dan menunggu konfirmasi pengguna.
