# Phase12C.2 — Complete Enemy & Boss Visual Overhaul

**Status: kelima integrasi selesai dan validasi otomatis lulus, 26 Oktober 2026. Manual visual, controller fisik, dan profiling Windows masih pending. STOP sebelum Phase12C.3.**

## 1. Baseline dan lingkup

Otorisasi terbaru mengizinkan kelima integrasi bertahap; stop gate pada laporan12C.1 adalah catatan historis. Proyek Unity6000.6.4f1, URP17.6.0, `D:/the hollow`; sumber read-only `D:/THEHOLLOWmonster`.

Preflight membaca state/progress/roadmap, laporan12C.1, hasil integrated/regression12B.5A, prefab/scene, EnemyBrain, EncounterFeedback, LastWarden, dan generator/checkers. Proses yang terlihat adalah satu OpenCode CLI beserta service child dan layanan Unity Hub; tidak ada Unity Editor proyek lain. Baseline baru: **766 file proyek/dokumentasi,1.334 external files,0 perubahan selama snapshot**, dengan backup byte-verified di `D:/HollowMonster12C2/Backup`. Log, script, capture, dan evidence baru berada di D:.

Tidak ada Git repository; tidak ada commit. Tidak ada varian monster tambahan atau pekerjaan12C.3.

## 2. Aset dan animasi yang benar-benar aktif

Semua model memakai **Generic**, CreateFromThisModel, Preserve Hierarchy, tanpa optimized hierarchy, tanpa root motion/controller/event gameplay. Satu Animator per actor; lima input clip Playables, crossfade sekitar0,08–0,15s; clip hilang memakai idle sebagai base pose, bukan clip attack fiktif.

| Actor | Model | Clip aktif | Adaptasi |
|---|---|---|---|
| Lost Skeleton | KayKit `Skeleton_Warrior.fbx` | `Idle_A`, `Walking_A`, `Hit_A`, `Death_A` | Windup/swing/recovery lengan `upperarm.r` dan tilt pivot; `Skeleton_Blade` pada `handslot.r` |
| Mire Crawler | Creatures `Leech.fbx` | Lima FBX `Leech@Idle/Crawl/Lunge/Hit/Death` | Lunge disampling mengikuti windup0,5s/attack0,25s/recovery existing; tidak ada damage dari Bite/Drain metadata |
| Arcane Wisp | Ultimate Monsters Flying `Ghost_Skull.fbx` | `CharacterArmature|Flying_Idle`, `Fast_Flying`, `HitReact`, `Death` | Hover offset+oscillation kecil dan cast tilt; projectile tetap EnemyBrain |
| Last Warden | Knight `KnightCharacter.fbx` | `HumanArmature|Idle_swordRight`, `Walking`, `Death` | Tiga strike berupa gerak lengan/pivot prosedural, sweep memakai sumbu berbeda; hit/stagger tilt; Helmet1,ShoulderPads,Sword terpasang |
| Unremembered | Ultimate Monsters **Big** `Demon.fbx` | `CharacterArmature|Idle`, `Walk`, `Punch`, `HitReact`, `Death` | Punch diretime untuk dua strike; Forgotten Pulse memakai idle+tilt prosedural dan telegraph existing |

### Exact source paths

Prefix relatif terhadap `D:/THEHOLLOWmonster/`:

- K=`KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/`
- C=`Creatures_FBX/Creatures/`
- Q=`Knight by @Quaternius-20261026T005218Z-1-001/Knight by @Quaternius/`
- U=`Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/`

20 file import berikut ditempatkan di `Assets/_Project/Art/Monsters/{LostSkeleton,MireCrawler,ArcaneWisp,LastWarden,Unremembered}/`; atlas yang sama dipakai sebagai salinan lokal pada dua folder actor:

- K`characters/fbx/Skeleton_Warrior.fbx`, K`characters/fbx/skeleton_texture.png`, K`assets/fbx(unity)/Skeleton_Blade.fbx`, K`Animations/fbx/Rig_Medium/Rig_Medium_General.fbx`, K`Animations/fbx/Rig_Medium/Rig_Medium_MovementBasic.fbx`.
- C`Beasts/Models/Leech.fbx`, C`Beasts/Models/Anims/Leech@Idle.fbx`, `Leech@Crawl.fbx`, `Leech@Lunge.fbx`, `Leech@Hit.fbx`, `Leech@Death.fbx` pada folder Anims yang sama; C`Beasts/Textures/T_Leech.png`.
- U`Flying/FBX/Ghost_Skull.fbx`, U`Atlas_Monsters.png`.
- Q`FBX/KnightCharacter.fbx`, `Helmet1.fbx`, `ShoulderPads.fbx`, `Sword.fbx` pada folder FBX yang sama.
- U`Big/FBX/Demon.fbx`, U`Atlas_Monsters.png`.

Tidak mengimpor demo prefab/script atau seluruh pack. Byte sumber import identik original; konfigurasi import tersimpan terpisah dalam `.meta`. Nama clip Leech dapat dilihat persis pada `binding-probes.tsv`. File library KayKit menyertakan clip sumber lain, tetapi hanya empat clip di atas dihubungkan ke adapter.

Lisensi: keempat pack CC0 berdasarkan bukti lokal dan verifikasi12C.1. Heading lokal Ultimate yang salah (“Ultimate Platformer Pack”) telah dikonfirmasi melalui halaman resmi pada audit terdahulu. Referensi lengkap dan provenance ada di `PHASE12C1_MONSTER_ASSET_AUDIT.md`, `Evidence/Phase12C1/source-documents.json`, dan salinan halaman resmi; sumber asli tetap utuh.

## 3. Arsitektur dan preservasi gameplay

`EnemyVisualAdapter` membaca state/remaining time EnemyBrain atau LastWarden, HP damage event, dan kecepatan agent. Graph manual mengevaluasi clip, lalu additive visual pose ditulis pada pivot/arm. Root model dikembalikan ke anchor in-place. Animator tidak memanggil event clip. Adapter tidak memanggil damage, projectile launch, parry, phase mutation, pathfinding, reward, progression, atau health reset.

`EncounterFeedback` tetap mengelola flash warna untuk musuh biasa, tetapi tidak memutar visual actor yang memiliki adapter. Boss scene ternyata **tidak mempunyai EncounterFeedback**. Referensi `LastWarden.weapon` tetap menunjuk transform senjata lama yang renderernya disembunyikan; hanya adapter menulis arm/senjata baru. Rune fase dan LineRenderer telegraph existing dipertahankan. Tidak ada perubahan kode LastWarden/EnemyBrain/Health/MagicProjectile.

Geometri placeholder disembunyikan lewat renderer.enabled, bukan menghapus transform/fileID. Prefab GUID dan seluruh referensi scene existing tetap. Stage1–3/EnemyCombatTest mewarisi prefab baru; kedua boss diperbarui dalam scene aslinya.

Material URP/Lit: palette texture sumber, tint lebih redup, smoothness0,22, metallic0,08 (Knight0,55); emission kecil hanya Ghost/Demon. Max texture import1024. Knight menggunakan material metal gelap tanpa texture. Tinggi visual target Skeleton1,65m,Ghost1,05m dengan offset0,7m,Knight body2,25m,Demon2,6m; Leech panjang1,35m. Scale tidak diterapkan pada capsule atau NavMeshAgent. Attachment Knight membutuhkan kompensasi konversi FBX sentimeter0,01, sword0,007, dengan offset helmet/pauldron lokal.

## 4. Gate dan hasil otomatis

| Pemeriksaan | Evidence final | Exit |
|---|---|---:|
| Gate1 Skeleton + enemy/parry | `gate1-check-result.json` | 0 |
| Gate2 Leech + kumulatif | `gate2-check-run2-result.json` | 0 |
| Gate3 Ghost + kumulatif | `gate3-check-result.json` | 0 |
| Gate4 Knight + kumulatif | `gate4-check-final-result.json` | 0 |
| Gate4 Stage1–4/RPG/Memory/boss | `gate4-stage-regression-result.json` | 0 |
| Gate5 Demon + kumulatif | `gate5-check-result.json` | 0 |
| Full integrated | `integrated-final-result.json` | 0 |
| Setup | `regression-SetupPlayModeCheck-result.json` | 0 |
| Movement | `regression-PlayerMovementChecks-result.json` | 0 |
| Dungeon | `regression-DungeonPrototypeChecks-result.json` | 0 |
| Combat | `regression-CombatChecks-result.json` | 0 |
| Enemy AI/parry/projectile | `regression-EnemyParryChecks-result.json` | 0 |

Gate memeriksa avatar, binding setiap curve, pose yang benar-benar bergerak, material URP, missing scripts, satu Animator/tanpa visual collider, attack state AI, death clip/collider/cleanup/reset, serta capture. Penambahan pemeriksaan bounds menangkap ukuran attachment ekstrem. Suite existing menguji damage, timing, projectile wall/lifetime/owner cleanup, parry dan regresi actor lain. Generator rerun menjaga asset existing.

**Marker milestone benar-benar keluar pada run final:** `HOLLOW_ENEMY_VISUAL_12C2_CHECKS_OK`.

Marker existing tetap: `HOLLOW_VALIDATION_OK`, `HOLLOW_PLAYMODE_OK`, `HOLLOW_PHASE2_CHECKS_OK`, `HOLLOW_DUNGEON_CHECKS_OK`, `HOLLOW_COMBAT_CHECKS_OK`, `HOLLOW_ENEMY_PARRY_CHECKS_OK`, `HOLLOW_STAGE01_CHECKS_OK` sampai `HOLLOW_STAGE05_CHECKS_OK`, `HOLLOW_RPG_CHECKS_OK`, `HOLLOW_MEMORY_CHECKS_OK`, `HOLLOW_CORE_ACCEPTANCE_CHECKS_OK`, `HOLLOW_PUZZLE_POLISH_CHECKS_OK`, `HOLLOW_ANIMATION_CHECKS_OK`, `HOLLOW_QUATERNIUS_CHECKS_OK`, `HOLLOW_WEAPON_STYLES_CHECKS_OK`, `HOLLOW_WEAPON_VISUAL_POLISH_CHECKS_OK`, `HOLLOW_COMBO_COMBAT_CHECKS_OK`, `HOLLOW_HUMANOID_ANIMATION_CHECKS_OK`, `HOLLOW_ANIMATION_INTEGRATION_12B5A_OK`.

Full integrated menjalankan **empat campaign penuh,16 handoffs**, Seal keyboard dan Release DS4 virtual, dua kali masing-masing. Stage04 memverifikasi attacks/parry/dodge/walls/phases/retry/death/reward/rollback. Stage05 memverifikasi radial Pulse, Counter, dedup, dua fase, basic-only, ending deliberatif, no-memory paths, rollback/teardown. Setup-only marker dari installer player tidak dipalsukan; instalasi ulang Ethan tidak diperlukan.

### Iterasi/failure yang disimpan

- Gate2 run1 exit1: fixture hanya mencari actor aktif, padahal selector menonaktifkan Crawler. Diperbaiki dengan IncludeInactive; run2 lulus.
- Gate4 install run1 exit1: asumsi EncounterFeedback pada boss salah. Scene belum disimpan pada kegagalan tersebut; diperbaiki lewat referensi visual boss existing.
- Gate4 capture menunjukkan prop FBX terlalu besar dan helmet terlalu rendah. Kompensasi skala/offset diperbaiki; gate dan Stage04 lulus ulang.
- Integrated run1 diputus timeout harness120s; tidak ada exit sukses yang diklaim. Run2 exit1 karena diagnostic scene bukan build scene; fixture kini memakai EditorSceneManager.LoadSceneAsyncInPlayMode. Run final diberi timeout600s dan lulus.
- Capture helper Humanoid existing menulis ulang sembilan gambar12B5A pada percobaan awal. Output baru dipertahankan sebagai evidence12C2, kesembilan file lama dipulihkan byte-for-byte dari baseline; helper sekarang merutekan capture12C2 ke folder evidence baru.
- Wrapper loop PowerShell sempat menafsirkan LASTEXITCODE stale sebagai gagal setelah Setup sebenarnya exit0. Empat suite sisanya dijalankan dengan membaca exit result JSON; tidak ada kegagalan Unity pada lima standalone final.

## 5. Integritas dan file

`Evidence/Phase12C2/integrity-manifest.json` berisi daftar lengkap path modified/added/deleted, source/destination/hash import, GUID changes, dan diff setiap object YAML existing. `final-file-hashes.json` merekam snapshot sebelum publikasi paket evidence final.

Hasil kode/aset: **9 file existing dimodifikasi,62 file baru termasuk .meta/folder .meta,0 dihapus,0 GUID existing berubah**. Dokumentasi dan paket evidence ditambahkan setelah audit kode/aset ini; manifest akhir mencakup seluruhnya.

9 perubahan existing:
1. `Assets/_Project/Scripts/Combat/EncounterFeedback.cs` — ownership rotasi.
2. `Assets/_Project/Editor/EnemyParryChecks.cs` — hook gate opsional.
3. `Assets/_Project/Editor/Stage01Checks.cs` — hook integrated/marker opsional.
4. `Assets/_Project/Editor/HumanoidAnimationChecks.cs` — routing capture milestone.
5–7. Prefab `LostSkeleton`, `MireCrawler`, `ArcaneWisp`.
8–9. Scene `Stage04_BrokenSanctum`, `Stage05_HeartOfTheHollow`.

Kode baru: `EnemyVisualAdapter.cs`, `EnemyVisualSetup.cs`, `EnemyVisualChecks.cs` beserta meta. Aset baru:20 source copies,5 material,meta dan folder. Dokumentasi baru laporan ini/evidence; progress/state/roadmap diperbarui.

**203 protected files identik**, termasuk kode gameplay selain feedback visual, animasi existing,Packages,ProjectSettings; **1.334 external originals identik**,0 external added. Seluruh object YAML lama bertahan; perubahan record lama hanya renderer.enabled, child/component list, dan feedback.visual. Nilai Health/EnemyBrain/LastWarden/collider/agent/progression tidak berubah. Ethan material/prefab/arsitektur tetap.

Rollback: tutup Unity; gunakan manifest untuk memulihkan hanya file modified dari `D:/HollowMonster12C2/Backup` dan menghapus hanya file added12C2 jika diperlukan. Jangan menimpa perubahan pengguna sesudah snapshot. Original pack/audit12C.1 tidak perlu dipindah atau diubah.

## 6. Screenshot dan batas kualitas

Capture Play Mode 960×720 tersimpan di `Evidence/Phase12C2/`: `Skeleton-*`, `Leech-*`, `Ghost-*`, `Knight-*`, `Demon-*` untuk windup,attack,death,reset dan phase2 boss. Camera diagnostik menambah directional fill; **bukan bukti pencahayaan final1080p**. Screenshot phase2 diambil saat transisi, bukan rekaman seluruh pola fase kedua.

![Skeleton](Evidence/Phase12C2/Skeleton-windup.png)
![Crawler](Evidence/Phase12C2/Leech-reset.png)
![Wisp dan proyektil](Evidence/Phase12C2/Ghost-attack.png)
![Warden](Evidence/Phase12C2/Knight-windup.png)
![Unremembered](Evidence/Phase12C2/Demon-windup.png)

Batas yang tetap nyata:
- KayKit/Knight/Ghost tidak memiliki seluruh clip serangan khusus; adaptasi prosedural belum disetujui secara artistik oleh manusia.
- Knight sengaja low-poly dan material monokrom gelap; helmet/shoulder/sword memerlukan pemeriksaan clipping bergerak, grip, dan readability pada kamera game.
- Leech sangat rendah terhadap capsule1,6m existing. Clearance/hitbox gameplay tetap, tetapi mismatch siluet harus diterima secara manual; screenshot attack sebagian tertutup Ethan.
- Ghost dapat terlihat menembus dekorasi dari sudut tertentu karena siluet lebih lebar daripada capsule. Wall/projectile gameplay tetap lulus.
- Demon tetap bergaya kartun dengan mata besar, halo,sayap,dan prop sumber. Tint gelap tidak mengubah bahasa bentuk sumber; keseragaman dark-fantasy masih perlu penerimaan artistik.
- Blend, ground contact, foot sliding, arah swing dan deformasi di semua sudut tidak dapat dinyatakan sempurna dari probe/capture otomatis. Tidak ada klaim kualitas animasi sempurna.

## 7. Performa dan checklist penerimaan manual

Satu Animator per actor, tanpa particle tambahan; texture max1024,shader URP sederhana. Semua bones di-update (AlwaysAnimate) untuk pose/death deterministik; belum ada optimasi culling berbasis profiling. **Belum ada profiling build Windows1080p; tidak mengklaim60FPS.** DS4 virtual bukan controller fisik.

- [ ] Lost Skeleton idle/chase/melee/parry, blade grip/orientasi, hit/death/cleanup.
- [ ] Mire Crawler crawl/lunge, arah depan, ground contact, stretching, capsule/hitbox, clearance dekat dinding.
- [ ] Arcane Wisp hover/cast/projectile origin dan timing, wall hit, cleanup, clipping dekorasi.
- [ ] Last Warden tiga strike dua fase, armor/weapon attachments, telegraph/rune, hit/retry/death/reward.
- [ ] Unremembered dua fase, dua strike/Pulse, silhouette/halo/prop, telegraph, death, Seal dan Release.
- [ ] Respawn/checkpoint/reset berulang; tidak ada corpse pose tertinggal.
- [ ] Material/roughness/emission pada pencahayaan arena asli, visibility saat overlap Ethan.
- [ ] Transisi, snapping, foot sliding, rig deformation, grip/clipping dari kamera game.
- [ ] Controller DualShock fisik: gerak, attack/parry/dodge/interact, pause, ending.
- [ ] Build Windows1080p: CPU/GPU/frame-time, memory, bone update/material cost pada jumlah actor nyata.

Pekerjaan tersisa hanya penerimaan manual dan profiling/penyesuaian berbasis temuan untuk12C.2. **Tidak mulai12C.3.**
