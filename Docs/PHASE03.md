# Phase 3 — Modular Dungeon Prototype

## Hasil

Satu prototype deterministik dibuat melalui Editor, dengan empat ruangan, lorong fisik, percabangan, dekorasi, dan Ethan dari Phase 2. Tidak ada runtime dungeon generator atau dependency tambahan. Unity 6000.6.4f1, URP 17.6.0, Input System 1.20.0 tetap digunakan.

Scene: `Assets/_Project/Scenes/DungeonPrototype.unity`.

Menu: **Tools → The Hollow Below → Generate Dungeon Prototype**.

## Layout dan dimensi

```text
                        Branch Junction (0,56)
                       /                     \
  Side Room (-24,56) --                         -- Exit Room (24,56)
                            |
                      Main Hall (0,32)
                            |
                    Entrance Corridor
                            |
                     Entrance (0,0)
```

Koordinat adalah X/Z world. Grid 4×4; entrance, side dan exit masing-masing 16×16; main hall 24×24; lorong nominal 4 unit (sekitar 3.5 unit bersih di antara collider dinding). Doorway memiliki celah 3 unit. Ethan tinggi 1.8/radius 0.32 sehingga celah cukup lebar.

97 sel lantai. Dinding ditempatkan hanya di tepi sel yang tidak mempunyai tetangga: antar-room/corridor tidak tertutup dinding tambahan. Collider lantai berada pada permukaan y=0; inset visual sedikit di atasnya. Coping lorong setinggi 0.16 berada di tepi jalur.

## Modul dan material

Folder prefab: `Assets/_Project/Prefabs/Dungeon/Prototype/`.

| Prefab | Fungsi |
| --- | --- |
| StoneFloor | Slab 4×4 dengan inset tile |
| StoneWall | Dinding visual 3.6 unit dan collider penuh |
| StoneWallLow | Dinding depan kamera visual 0.8 unit, collider tetap 3.6 |
| StoneCorner | Tiang sudut/corner post untuk penutup pertemuan dinding |
| StonePillar | Tiang dengan base dan capital |
| DungeonCorridor | Segmen lantai 4×4 dengan coping tepi; batas dinding dibuat layout |
| Doorway | Jamb dan lintel, bukaan 3 unit |
| StoneArchway | Portal dengan susunan batu atas |
| IronGate | Batang besi dengan collider utuh |
| WallTorch | Bracket, handle, flame emissive, point light tanpa shadow |
| WoodenCrate | Peti kotak dengan pengikat besi |
| WoodenBarrel | Barrel mesh delapan sisi dengan box collider sederhana |
| StoneRubble | Empat pecahan batu dengan collider |
| AncientRuins | Monolit pecah dengan rune biru emissive |

Mesh tambahan: `Prototype/BarrelMesh.asset`. Semua prefab dapat ditempatkan ulang dan diedit via Inspector. Root berada di kaki modul; floor memiliki top y=0; wall root pada center edge lantai. Segmen koridor diputar 90° untuk jalur horizontal.

Material shared di `Assets/_Project/Materials/Dungeon/`: **DarkStone, MediumStone, AgedStone, Iron, OldWood, TorchFlame, MagicalBlue**. Semua menggunakan URP/Lit. Tidak ada asset eksternal atau shader custom.

## Integrasi player, kamera, dan visual

- Scene menginstansiasi `Prefabs/Player/Ethan.prefab` yang sama dengan Phase 2.
- Spawn (0,0.05,0), CharacterController dan PlayerInput tidak diubah.
- Main Camera: orthographic size 10, `IsometricCameraFollow` target Ethan; camera reference PlayerController tersimpan eksplisit.
- Offset/rotation/smoothing tetap dari Phase 2. Rotasi kamera tidak mengikuti rotasi player.
- Dinding barat dan selatan memiliki visual rendah untuk memberi pandangan dari kamera southwest. Collider tetap tinggi: pemain tidak dapat berjalan melewati batas yang tampak rendah. Ini konvensi cutaway, bukan dinding yang dapat dilompati.
- Enam torch point lights tanpa realtime shadow, satu directional fill biru dengan soft shadows, ambient cukup terang, tanpa post-processing/fog tambahan.
- `IronGate_Raised_Placeholder` berada pada y=3.1 sehingga tidak menutup jalur ke exit. Gerbang belum dapat diinteraksikan.
- `DesignMarkers_NoGameplay` berisi EntranceSpawn, MainHall_CombatSpace, BranchJunction, SideRoom_FuturePuzzle, Exit_FutureTransition. Marker hanya penanda desain Editor, bukan implementasi sistem gameplay.
- Entrance arch dan monolit biru di exit menjadi landmark; tidak ada pergantian scene atau ending.

## Strategi generation aman

Generator membuat asset yang belum ada, memuat kembali asset yang sudah ada, dan **tidak menyimpan ulang scene jika path DungeonPrototype sudah ada**. Tidak ada tombol destructive regeneration. Perubahan source layout tidak otomatis mengubah scene yang sudah disimpan. Edit scene manual lewat Inspector, atau minta persetujuan sebelum membuat versi pengganti/path baru.

Output dikelompokkan di subfolder Prototype agar tidak berbenturan dengan GreyboxFloor lama. Validasi run ulang membandingkan byte scene/prefab/material serta scene Phase 1/2, prefab Ethan, dan input asset. Tidak ada script runtime DungeonModule/DungeonLayout karena metadata runtime belum diperlukan.

## Validasi nyata

Log: `C:\Users\acer\AppData\Local\Temp\opencode\hollow-phase03.log`.

Run final Unity batch Play Mode headless: **exit code 0**, marker **HOLLOW_DUNGEON_CHECKS_OK**. Tidak ditemukan error atau warning C# pada run final.

| Pemeriksaan | Hasil |
| --- | --- |
| Generation dan pengulangan | Lulus; asset/scene yang ada dipertahankan |
| Script dan material scene | Tidak ada missing script; seluruh renderer memakai material URP/Lit |
| Konektivitas berbasis capsule clearance | 96 dari 97 pusat sel dapat dicapai; seluruh room destination terhubung |
| Sel yang tidak terjangkau pusatnya | Satu pusat sel ditempati dekorasi; bukan ruangan atau jalur wajib yang terisolasi |
| Navigasi Play Mode | Ethan berjalan dari entrance → corridor → main hall → junction → side room → junction → exit menggunakan input gamepad virtual |
| Grounding | Keenam waypoint tercapai dengan grounded=True; y sekitar 0.03 |
| Kamera | Rotasi tetap (40,45,0) sepanjang perjalanan; referensi digunakan tanpa exception |
| Lighting budget | Enam point light tanpa shadow dan satu directional light |
| Inventaris kompleksitas scene | 1.271 renderer, 270 collider, tujuh light |

Uji clearance memeriksa koneksi pusat sel menggunakan capsule radius 0.32, mengizinkan rute alternatif jika edge ditempati dekorasi. Play Mode walk-through membuktikan jalur utama dan kedua cabang dapat dilewati oleh player sebenarnya, termasuk doorway dan gate terangkat. Pemeriksaan ini bukan pengujian seluruh kemungkinan posisi/direction pada setiap collider.

Run awal memperlihatkan peringatan API FindObjectsSortMode yang deprecated pada Editor ini; checker diperbarui ke overload yang tersedia. Pemeriksaan konektivitas awal terlalu ketat karena mengharuskan setiap edge grid bebas dekorasi; diperbaiki menjadi traversal rute alternatif dengan syarat semua room destination terjangkau. Log startup lisensi dapat mencatat refresh token unavailable, tetapi entitlement dan eksekusi Editor berhasil.

**Belum diverifikasi:** rendering GPU, kualitas visual, occlusion pada semua posisi, performa FPS/draw call pada laptop target, keyboard/controller fisik, Windows build. Tidak ada klaim benchmark dari run headless.

## Manual playtest

1. Buka proyek dengan Unity 6000.6.4f1. Scene sudah dibuat; generator tidak wajib dijalankan lagi.
2. Buka `Assets/_Project/Scenes/DungeonPrototype.unity` dan tekan Play, lalu klik Game view.
3. WASD/left stick menuju utara melewati doorway entrance, koridor dan main hall.
4. Dari main hall, lanjut ke junction; ambil cabang kiri menuju side room, kembali, lalu kanan menuju exit.
5. Uji berjalan menempel dinding, sekitar pilar/peti/barrel, melewati setiap portal, serta bawah gerbang. Jangan sampai tersangkut atau keluar lantai.
6. Gunakan right stick untuk facing; pastikan kamera tidak berputar bersama player.
7. Cek Ethan terlihat pada sisi barat/selatan dan dekat pilar/portal; perhatikan potensi occlusion dan apakah area terlalu gelap. Ambil screenshot posisi bermasalah untuk koreksi terarah.
8. Periksa flame/rune emissive, torch oranye, ambient biru; material tidak boleh magenta.
9. Aktifkan Game view Stats dan Profiler di laptop target. Catat resolution, FPS/frame time, batches, dan posisi saat lambat. Jangan menyimpulkan performa dari jumlah objek saja.
10. Stop/Play kembali dan periksa Console. Uji DS4 USB serta Bluetooth sesuai checklist PHASE02.md; kedua koneksi belum diuji fisik.

### Jalankan ulang validasi otomatis

Tutup Editor proyek terlebih dahulu, lalu PowerShell:

```powershell
$process = Start-Process -FilePath 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -ArgumentList '-batchmode -nographics -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.DungeonPrototypeChecks.Run -logFile "D:\the hollow\Logs\phase03-checks.log"' -PassThru -Wait
$process.ExitCode
```

Jangan tambahkan `-quit`: checker keluar sendiri sesudah Play Mode route selesai. Synthetic input/focus/timestep diatur hanya untuk test process. Tidak ada output build atau modifikasi input system.

## Saran teknis

1. **Ukur sebelum menambah detail.** 1.271 renderer berasal dari masonry/tile terpisah. Geometry diberi BatchingStatic, shared materials dipakai, namun scene belum di-benchmark. Jika CPU/render overhead tinggi, gabungkan mesh per modul (bukan satu dungeon besar) agar tetap mudah diedit dan culling tetap berguna. Jangan tambahkan realtime torch shadows sebelum profiling.
2. **Gunakan main hall untuk combat pertama.** Area 24×24 memberi ruang untuk mempelajari jarak serang/dodge tanpa mengubah jaringan lorong. AI/NavMesh baru ditambahkan pada fase terkait.
3. **Validasi keterbacaan terlebih dahulu.** Cutaway wall mengurangi occlusion tetapi portal/pilar masih dapat menutupi player dari posisi tertentu. Koreksi penempatan/dimensi secara lokal sebelum menambahkan sistem fade material runtime yang lebih kompleks.

## Daftar file Phase 3

- Baru: `Assets/_Project/Editor/DungeonPrototypeGenerator.cs`, `DungeonPrototypeChecks.cs`.
- Baru: 14 prefab + `BarrelMesh.asset` di `Assets/_Project/Prefabs/Dungeon/Prototype/`.
- Baru: tujuh `.mat` di `Assets/_Project/Materials/Dungeon/`.
- Baru: `Assets/_Project/Scenes/DungeonPrototype.unity`.
- Unity membuat `.meta` untuk script, folder, prefab, mesh, material, dan scene tersebut.
- Baru: `Docs/PHASE03.md`, `DEVELOPMENT_PROGRESS.md`.
- Diperbarui: README, Docs/DEVELOPMENT, Docs/VERIFICATION, .planning/STATE.
- Tidak ada perubahan player controller, input handler/actions, kamera follow, prefab Ethan, manifest paket, atau scene sebelumnya dari implementasi Phase 3 ini.

Phase 3 selesai pada implementasi dan validasi otomatis; manual acceptance masih pending. Berhenti sebelum Phase 4 dan tunggu konfirmasi.
