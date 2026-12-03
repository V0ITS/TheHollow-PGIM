# Phase13A.1 — Parry Animation Quality & Presentation Fix

**Implementasi visual dan validasi otomatis selesai. Integrated dan lima regresi terpisah exit 0. Penilaian artistik gerakan di Play Mode masih memerlukan penerimaan manual. STOP setelah Phase13A.1.**

## Baseline dan audit

- Unity 6000.6.4f1 / URP 17.6.0, proyek `D:/the hollow`. Otorisasi 13A.1 menggantikan stop gate historis 12C.6.
- Membaca laporan 12B.5A, 12C.2, progress, player/controller/combat/parry/attachment/feedback, importer dan pengujian existing sebelum perubahan runtime.
- Sebanyak **1.900 hash final 12C.6 cocok**, lalu **1.902 file** dibackup byte-verified ke `D:/HollowParry13A1/Backup`. Snapshot tidak berubah selama backup. Tidak ada Git repository/commit.
- Proses yang terlihat: OpenCode CLI beserta service, Unity Hub dan licensing; tidak ada Unity Editor lain atau coding CLI kedua. Pemeriksaan proses adalah observasi lokal, bukan bukti atas aktivitas di luar proses yang terlihat.
- Sumber `D:/THEHOLLOWanimation`: **128 file** dihash dan dipertahankan. Inventaris Unity 12B.5A memuat 180 clips; Kevin FREE tidak menyediakan dedicated parry. UAL2 mempunyai kandidat nyata `Sword_Block`. Tidak ada unduhan.

## Gate A — Penyebab terverifikasi

1. `HumanoidAnimation` sebelumnya hanya memiliki locomotion dan Sword combo. Parry memanggil `Release()`: graph berhenti, Animator nonaktif, seluruh joint kembali ke rest pose. Adapter procedural kemudian memakai koreksi model 180° yang berbeda dari jalur Humanoid. Pergantian representasi ini tidak memiliki blend masuk parry; reset kaki terlihat sebagai stance tiba-tiba merapat.
2. Bahu kanan procedural langsung memakai Euler `(-100,-35,-35)` saat aktif, lalu `(-45,-35,-35)` setelah sukses/window habis. Tidak ada interpolasi khusus parry. Bahu kiri fixed `(-85,20,20)`.
3. Elbow/wrist polish menggunakan pose generik nonattack, tanpa secondary grip atau adaptasi ukuran senjata. Sword, Greatsword dan Axe memakai pola lengan yang sama.
4. `EthanVisualAnimator` memanggil adapter sebelum memilih pose terbaru dan sesudah menerapkan pose. Dispatch ganda dihapus dari `RefreshAvailability`; dispatch setelah pose tetap digunakan.
5. Balok `ParryGuard` lama mengganggu siluet. Audit target aktual `EncounterFeedback.visual` adalah **ParryGuard**, bukan skeleton Ethan: bukan konflik penulis tulang. Cue lama kini disembunyikan ketika graph defensive aktif, dipertahankan untuk fallback.

Baseline actual-camera dan side diagnostics disimpan sebelum perubahan runtime: `before-{Sword|Greatsword|BattleAxe}-{scenario}-{stage}.png`. `before-pose.tsv` mencatat perubahan ownership/model/hand.

## Audit klip dan pendekatan terpilih

`Sword_Block`: **1,233333 detik, 30 FPS, Humanoid**, Avatar Ethan existing valid/human, tanpa event, root channels baked, `applyRootMotion=false`. Uji graph nyata pada Avatar Ethan menghasilkan 11 diagnostic samples dan `clip-retarget.tsv`; audit exit 0, `HOLLOW_PARRY_SOURCE_AUDIT_OK`.

Raw retarget **belum cocok langsung**: bilah mengarah rendah, tangan kiri jauh dari grip, source mempunyai squat/step. Oleh sebab itu implementasi menggunakan **hybrid upper-body clip + koreksi dua ruas lengan** dalam graph existing, bukan menjalankan seluruh clip sebagai aksi gameplay.

- Salinan FBX existing `QuaterniusUAL/Parry13A1.fbx` mengekspos hanya `Sword_Block`; importer UAL1/UAL2 existing dan enam clip references tidak disentuh. Binary source yang dipakai berasal dari UAL2 existing, bukan aset baru hasil unduhan.
- Graph tetap menjadi pemilik skeleton selama `CombatState.Parrying`, dengan satu input defensive tambahan. Segmen source 0,12–0,49 detik digunakan untuk upper-body.
- Blend masuk **75 ms**, pose lower-body disimpan dari frame entry untuk menjaga support; root gameplay tidak ditulis.
- Event `OnSucceeded`/`OnFailed` hanya mengendalikan presentasi: blend recovery visual 250 ms. Sukses memberi impulse dada maksimum 3° dengan perpindahan target tangan kecil (sekitar 2,5–3,5 cm), tanpa rotasi root.
- Kembali ke locomotion memakai snapshot blend existing 120 ms. Attack/dodge/death/hit tetap mengikuti action priority existing; parry tidak menambah lock.
- Solver lengan dijalankan sinkron sesudah graph sample, bukan melalui Update/LateUpdate penulis tulang terpisah. Wrist dan weapon diputar bersama; weapon tetap anak rightHand. Curl jari dibatasi 55° per koreksi.

### Gate C — Tiga senjata

| Senjata | Adaptasi visual | Hasil otomatis/capture |
|---|---|---|
| Sword | Guard diagonal di depan dada, off-hand dekat torso; target grip lokal (0,21;1,30;0,39) | Equip, pose, gagal/sukses/aim, return lulus |
| Greatsword | Grip lebih tinggi/maju (0,19;1,28;0,42), bilah lebih tegak; secondary support 0,15 m di bawah right grip | Equip dan ownership lulus; secondary-hand contact disesuaikan dengan palm center |
| Battle Axe | Grip (0,26;1,22;0,44), sumbu lebih tegak/maju untuk ruang axe head; secondary support 0,10 m | Equip dan ownership lulus; kepala kapak di atas/depan tubuh pada sample |

Ketiganya memakai pole siku berbeda sisi untuk mencegah lengan lurus/kunci. Ini target visual untuk rig Ethan saat ini, bukan IK terrain universal. Koreksi jari/thumb masih aproksimasi, terutama pada senjata berat.

## Gate B–D — Presentasi dan integrasi

`gate-bc` dan `gate-bcd-refined` exit 0. Dedicated checks memakai Play Mode dan camera gameplay existing; setiap weapon diuji:

- Idle → parry gagal → idle.
- Walk melalui input gamepad → parry gagal → movement.
- Aim melalui right stick → parry sukses → return.
- Capture entry, anticipation, contact, recovery dan return.
- Assert hasil event sukses/gagal, recovery kembali Normal, root movement/facing lock.
- Assert graph ownership `Sword_Block`, model rotation tidak berubah ke procedural axis, support foot displacement <2,5 cm selama parry.
- Repeated `rig.Apply()` tidak mengakumulasi pose; pause membekukan tangan dan resume melanjutkan.

**90 PNG gameplay-camera parry** (45 before +45 after), **90 side diagnostics**, dan 11 source samples. Frame gameplay 1920×1080; side 800×900. Integrasi juga menghasilkan capture inherited environment/enemy/animation di folder baru.

Success close-up menggunakan `ParrySystem.TryIntercept` dengan incoming-hit probe di depan karakter agar stage contact dapat direproduksi. Ini bukan foto encounter musuh alami; real Skeleton/Crawler/boss combat diuji oleh suite inherited. Capture `Camera.Render` memakai camera gameplay dan scene live, tanpa overlay OnGUI HUD. Side camera hanya diagnostik tambahan. Screenshot tidak membuktikan kualitas temporal sendirian.

![Perbandingan tiga senjata](Evidence/Phase13A1/parry-comparison.jpg)

Contoh actual-camera: [before Sword](Evidence/Phase13A1/before-Sword-idle-failure-contact.png) → [after Sword](Evidence/Phase13A1/after-Sword-idle-failure-contact.png). Detail seluruh skenario ada di `Docs/Evidence/Phase13A1`.

## Gate E — Regresi aktual

| Run | Exit | Marker utama |
|---|---:|---|
| source-audit | 0 | `HOLLOW_PARRY_SOURCE_AUDIT_OK` |
| baseline-capture | 0 | `HOLLOW_PARRY_PRESENTATION_CAPTURE_OK baseline=True` |
| install | 0 | Prefab tersimpan; tanpa marker keberhasilan palsu |
| gate-bc / gate-bcd-refined | 0 / 0 | Capture/presentation dan Stage01 OK |
| integrated | 0 | **`HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK`** |
| SetupPlayModeCheck | 0 | `HOLLOW_PLAYMODE_OK`, `HOLLOW_VALIDATION_OK` |
| PlayerMovementChecks | 0 | `HOLLOW_PHASE2_CHECKS_OK` |
| DungeonPrototypeChecks | 0 | `HOLLOW_DUNGEON_CHECKS_OK` |
| CombatChecks | 0 | `HOLLOW_COMBAT_CHECKS_OK` |
| EnemyParryChecks | 0 | `HOLLOW_ENEMY_PARRY_CHECKS_OK` |

Integrated juga menghasilkan marker Animation/12B5A/Humanoid/Quaternius, Combo, WeaponStyles/VisualPolish, RPG/Memory, Stage01–05, CoreAcceptance/PuzzlePolish, EnemyVisual12C2/Variety12C3, LivingDungeon12C4, Atmosphere12C5 dan ConnectedWorld12C6. Log/result JSON menyimpan exit code proses sebenarnya. Marker 13A.1 hanya berada pada completion integrated success.

Campaign inherited mencakup keyboard/virtual DS4, Seal/Release, handoff inventory/RPG/HP/journal dan 275 EXP. EnemyParry suite mencakup F/L1, actual enemies, stagger, dedup/overlap/cooldown, expiry/late/rear/unparryable, dodge, pause/death/respawn/disable dan LOS/projectile. Physical DS4 belum diuji.

## Preservasi dan file

Audit `integrity-manifest.json`: **1.755 protected files identik, 128 external identik, 0 deleted, 0 existing GUID changes, 0 gameplay configuration changes**. Semua scene, combat/controller/enemy/boss/RPG/stage scripts dan gameplay data existing identik. Prefab Ethan hanya mendapat reference `HumanoidAnimation.parryClip`; byte diff setelah menghapus satu baris itu sama dengan baseline.

Existing runtime/prefab modified:
- `Assets/_Project/Scripts/Player/HumanoidAnimation.cs`
- `Assets/_Project/Scripts/Player/EthanVisualAnimator.cs`
- `Assets/_Project/Scripts/Player/WeaponVisualPolish.cs`
- `Assets/_Project/Prefabs/Player/Ethan.prefab`

Existing editor modified:
- `AtmosphereAudit.cs`, `LivingDungeonChecks.cs`: route evidence 13A.1 supaya bukti lama tidak tertimpa.
- `Stage01Checks.cs`: dedicated capture/integrated hook dan completion marker.
- `WeaponVisualPolishChecks.cs`: validasi cue defensive graph atau legacy fallback, menggantikan kewajiban balok legacy selalu terlihat.

Added assets/code (beserta `.meta` baru):
- `Assets/_Project/Scripts/Player/ParryPresentation.cs`
- `Assets/_Project/Editor/ParryAnimationChecks.cs`
- `Assets/_Project/Art/Animations/QuaterniusUAL/Parry13A1.fbx`

Added/updated documentation: laporan ini, `Docs/Evidence/Phase13A1/*`, `DEVELOPMENT_PROGRESS.md`, `.planning/STATE.md`. Daftar lengkap beserta SHA256 di evidence manifest. Backup dan runner reproduksi: `D:/HollowParry13A1`; evidence dipublikasikan ke Docs.

Parry window **0,2 s**, recovery **0,25 s**, cooldown **1 s**, arc **120°**, stagger **1 s** tetap. Damage, energy, enemy timing/classification, combo, invulnerability, hit detection, boss/checkpoint/progression tidak diedit.

## Batasan visual dan checklist penerimaan manual

Implementasi/otomatis lulus bukan persetujuan artistik. Detail kontak jari/thumb dan deformasi shoulder perlu diperiksa dalam gerakan; source clip bukan custom mocap untuk ketiga senjata. Support leg dibekukan pada entry, tanpa terrain foot IK. Sudut kamera ekstrem dan peralihan dari gait satu kaki belum mendapat penilaian manusia menyeluruh. Cue legacy tetap tersedia pada fallback procedural.

- [ ] Play Stage01 memakai camera gameplay normal: idle → parry → idle minimal 10 kali.
- [ ] Walk/jog/strafe → parry → movement pada beberapa arah; nilai snapping, foot sliding, support dan responsiveness.
- [ ] Parry Skeleton/Crawler nyata: tangkisan terbaca, impact kecil, tanpa putaran torso berlebihan.
- [ ] Gagal/terlambat/rear/unparryable: return natural dan aturan damage tetap.
- [ ] Equip Sword, Greatsword, Battle Axe: cek blade/head tidak menyentuh wajah/torso, kedua palm dan thumb/grip dari depan/samping.
- [ ] Aim mouse/right-stick → parry: facing terkunci sesuai arah entry, tidak berputar.
- [ ] Basic attack/Wide Slash/3-hit combo/dodge/hit/death: priority dan peralihan normal.
- [ ] Pause saat entry/contact/recovery, resume, death/respawn dan stage transfer: tidak ada pose tersangkut.
- [ ] Cek dengan controller DS4 fisik; virtual input tests tidak menggantikan perangkat nyata.
- [ ] Review motion pada framerate penggunaan target; belum ada klaim performance Windows/60 FPS.

**STOP setelah Phase13A.1; tidak memulai fase berikutnya.**
