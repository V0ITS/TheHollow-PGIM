# Verifikasi iterasi 01

**Phase 6 terbaru:** [PHASE06.md](PHASE06.md). Stage01Checks dan regresi Phase 1–5 lulus exit 0. HOLLOW_STAGE01_CHECKS_OK. Migrasi diagnostics mempertahankan byte/GUID; diagnostics kini Phase01_SetupDiagnostics.unity. Stage01_ForsakenGate adalah stage playable baru. Manual visuals/DS4 fisik/performance/Windows build tetap pending.

**Phase 5:** [PHASE05.md](PHASE05.md) mencatat Skeleton/parry stability gate, Crawler/Wisp/projectile, dan regresi Phase 2–4. Semua run final exit 0; HOLLOW_ENEMY_PARRY_CHECKS_OK. Pengujian headless menggunakan input virtual; interactive visuals/physical DS4/performance/build tetap pending.

**Phase 4:** [PHASE04.md](PHASE04.md) mencatat combat Play Mode, generator preservation, health/damage/dodge/death/respawn, dan regresi Phase 2/3 yang lulus (semua exit 0). Visual interaktif, controller fisik dan build/performance acceptance masih pending.

**Phase 3:** [PHASE03.md](PHASE03.md) mencatat generation modular, repeatability, clearance, dan Play Mode walk-through yang lulus. Visual/physical-device/performance acceptance tetap pending.

**Status terbaru:** [PHASE02.md](PHASE02.md) memuat hasil generation dan integration checks player/input/kamera yang lulus. Pengujian visual serta controller fisik tetap pending.

Verifikasi ulang berdasarkan Master Development Prompt terbaru tersedia di [PHASE01.md](PHASE01.md). Catatan di bawah adalah hasil setup sebelumnya.

Tanggal: 21 Oktober 2026. Editor: Unity 6000.6.4f1, Windows.

## Hasil otomatis

| Pemeriksaan | Hasil |
| --- | --- |
| Pembuatan proyek melalui Unity Editor | Lulus, exit code 0 |
| Resolusi paket URP 17.6.0 dan Input System 1.20.0 | Lulus; versi dikunci di Packages/packages-lock.json |
| Generator asset awal | Lulus, HOLLOW_SETUP_OK |
| Kompilasi C# terakhir | Lulus, tidak ditemukan error CS atau warning CS |
| Default pipeline URP | Lulus |
| Delapan action input memiliki binding | Lulus |
| Scene, MainCamera, probe, referensi input Inspector | Lulus, HOLLOW_VALIDATION_OK |
| Masuk Play Mode, scene berjalan 3 detik, keluar ke Edit Mode | Lulus, HOLLOW_PLAYMODE_OK, exit code 0 |
| Backend Input System | activeInputHandler: 1 |
| Build scene list | Stage01_ForsakenGate aktif |

Log final lokal: `C:\Users\acer\AppData\Local\Temp\opencode\hollow-verified.log`.

Smoke test dijalankan headless (`-nographics`); hasil ini tidak memverifikasi tampilan GPU atau input keyboard/mouse fisik. Import pertama melewati batas waktu tool; pengulangan setup berhasil. Log inisialisasi Unity juga mencatat masalah refresh access token lisensi, tetapi Editor berhasil menjalankan validasi dan Play Mode.

## Playtest manual yang masih perlu dilakukan

- [ ] Ruangan, kapsul, pencahayaan, dan panel diagnostik terlihat dengan benar; tidak ada material magenta.
- [ ] WASD menghasilkan vektor sesuai arah, termasuk normalisasi diagonal dan kembali nol.
- [ ] LMB, RMB, Space, E, Q, Tab, Esc menampilkan action yang benar.
- [ ] Stop/Play berulang tidak menggandakan callback atau menimbulkan exception.
- [ ] Console pada Editor interaktif tidak menunjukkan error fitur.

Panduan lengkap ada di README. Build Windows dan playtest gameplay end-to-end belum dilakukan: keduanya termasuk milestone MVP berikutnya.

## Menjalankan ulang smoke test

Tutup Editor yang sedang membuka proyek ini terlebih dahulu. Dari PowerShell:

```powershell
$editor = 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe'
$process = Start-Process -FilePath $editor -ArgumentList '-batchmode -nographics -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.SetupPlayModeCheck.Run -logFile "D:\the hollow\Logs\setup-check.log"' -PassThru -Wait
$process.ExitCode
```

Tidak memakai `-quit`: pemeriksa keluar sendiri setelah selesai Play Mode. Exit code 0 dan kedua marker `HOLLOW_VALIDATION_OK` / `HOLLOW_PLAYMODE_OK` menandakan keberhasilan.
