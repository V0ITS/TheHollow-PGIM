# Phase 4 — Combat, Health, Dodge, Death & Respawn

## Status

**Complete** sesuai scope implementasi Phase 4. Kompilasi, generation, automated Play Mode combat, serta regresi Phase 2/3 lulus. Manual acceptance visual/perangkat fisik/performa belum dilakukan. Berhenti sebelum Phase 5.

Scene: `Assets/_Project/Scenes/CombatTest.unity`.
Menu: **Tools → The Hollow Below → Generate Combat Test**.

## Sistem dan konfigurasi

| Komponen | Tanggung jawab |
| --- | --- |
| Health | Satu sumber HP/defense; damage/heal/reset; HP dibatasi; death sekali per kehidupan; invulnerability timer |
| PlayerStats | Level 1, attack 10; properti HP/defense diteruskan ke Health tanpa salinan state |
| DamageCalculator | `Max(1, floor(Attack * Multiplier - Defense + 0.5))`, pembulatan .5 ke atas |
| PlayerCombat | Normal/Attacking/Dodging/Dead; input; cooldown; overlap sektor; event feedback; parameter dodge |
| PlayerController | Gerak normal dan dodge melalui CharacterController yang sama; gravity/collision; temporary movement lock |
| PlayerRespawn | Respawn instance yang sama; checkpoint aktif/fallback posisi awal; HP dan state pulih; kamera snap |
| Checkpoint | Trigger mengaktifkan checkpoint ketika player menyentuhnya; optional spawnPoint terpisah |
| TrainingDummy | Shared Health 150 HP/defense 2, pasif; explicit reset |
| CombatFeedback | Flash merah saat kena damage, cyan saat dodge, warna gelap saat mati, garis arc serangan |
| CombatHUD | IMGUI HP bar/angka, dummy HP, cooldown, Game Over, pause dan tombol diagnostik |

Ethan CombatTest: max HP **100**, defense **5**, level **1**, attack **10**. Atur Max HP/Defense pada Health dan Level/Attack pada PlayerStats melalui Inspector. Property setters memungkinkan perubahan stats pada fase berikutnya; belum ada EXP/equipment. `Health.TakeDamage` menerima **final damage**, sehingga caller menggunakan DamageCalculator terlebih dahulu; jangan mengurangi defense dua kali.

| Aksi | Nilai awal |
| --- | --- |
| Basic | range 2.3, arc 85°, multiplier 1, cooldown 0.5 s |
| Wide Slash | range 3, arc 160°, multiplier 1.8, cooldown 4 s |
| Attack lock | 0.25 s |
| Dodge | 3 unit / 0.25 s; cooldown 1.2 s; invulnerability 0.2 s |

Damage terhadap dummy: **8 basic**, **16 Wide Slash**. Semua timer menggunakan scaled time, sehingga pause membekukan timer dan gerak.

### Hit detection dan gerakan

- Overlap sphere pada tinggi 0.9, filter sudut berdasarkan facing Ethan, tolerance tinggi 1.2, target harus memiliki Health pada ancestor collider. Hit mask/obstacle mask configurable, default semua layer; trigger diabaikan.
- Closest point collider menentukan jangkauan/sudut. HashSet memastikan satu Health hanya terkena sekali meskipun memiliki beberapa collider. Collider sendiri dan target mati diabaikan.
- Raycast ke titik kontak menghalangi serangan oleh geometri tanpa Health. Entitas ber-Health tidak menjadi penghalang antartarget, sehingga slash dapat mengenai beberapa target.
- Aksi terjadi saat tombol ditekan, bukan otomatis berulang ketika ditahan. Attack/dodge saling eksklusif; gerak/facing dibekukan selama attack lock. Mouse menyerang arah facing, bukan mouse cursor. Right stick tetap mengatur facing dari Phase 2.
- Dodge memilih arah movement kamera-relative; jika idle menggunakan facing. CharacterController.Move membatasi jarak oleh dinding; tidak memakai transform teleport. Sisa durasi frame terakhir dipotong agar jarak tidak berlebih pada 30 fps.
- Death memutus attack/dodge dan mengunci gerak. Respawn boleh memindahkan transform karena memang teleport checkpoint, dengan CharacterController dinonaktifkan sesaat. Invulnerability/cooldown/velocity dibersihkan. Tombol Cross respawn tidak sekaligus memicu dodge pada frame yang sama.
- `OnAttackStarted` dan `OnDodgeStarted` tersedia untuk integrasi animator. Saat ini hit langsung pada awal aksi; belum memakai animation event, combo, mana, knockback atau hitstop.

### Feedback dan HUD

Sword primitive sebagai placeholder; garis arc basic lebih tipis dan sempit, special lebih tebal/lebar. Shared dungeon material dipakai, tanpa material instancing per hit. Flash memakai MaterialPropertyBlock; death membuat model gelap. Dummy mati tetap memiliki collider dan dapat direset.

HUD diagnostik menggunakan IMGUI bawaan tanpa UGUI/TMP/package tambahan. Controller menggunakan action shortcut yang diberi label, bukan focus navigation menu final. HP/teks dibaca dari Health tiap render sehingga tidak memiliki state HP duplikat. Game Over muncul berdasarkan IsDead.

| Fungsi | Keyboard/mouse | PS4 logical control |
| --- | --- | --- |
| Move/facing | WASD; facing mengikuti gerak terakhir | Left stick / right stick |
| Basic | LMB | R2 |
| Wide Slash | RMB | R1 |
| Dodge | Space | Cross |
| Pause/resume | Escape | Options; Circle untuk resume |
| Respawn saat mati | Enter atau tombol GUI | Cross |
| Reset dummy saat pause | E atau tombol GUI | Square |
| Diagnostic 25 damage saat pause | RMB atau tombol GUI | R1 |

RMB/R1 saat pause hanya shortcut diagnostik; tidak menjalankan serangan. Test damage menghormati invulnerability: jika pause tepat selama i-frame dodge, resume dahulu sampai dodge selesai sebelum menguji damage. E/Square hanya reset pada HUD pause CombatTest. Q/Triangle, Tab/touchpad, interact gameplay tetap terikat di asset tetapi belum memiliki sistem gameplay baru. Escape/Options tetap dapat menutup pause setelah Game Over.

## Generation dan aset

Hall 24×24 (batas X/Z -10 sampai 14), floor grid 4 unit, perimeter collider penuh dengan low foreground visuals, tiga pilar, dua torch dan directional fill. Ethan spawn checkpoint `(0, 0.05, -4)`, dummy `(0,0,0)`. Kamera follow Phase 2 dengan orthographic size 9.

Generator menginstansiasi prefab Ethan existing, lalu menambahkan komponen sebagai scene overrides. Ethan prefab asli tidak ditulis ulang. Dummy disimpan menjadi prefab reusable di `Assets/_Project/Prefabs/Combat/TrainingDummy.prefab`. Semua geometry/material memakai aset dungeon existing; tidak ada dependency baru. Scene, dummy, kamera, HUD dan checkpoint tersimpan serta editable.

Jika CombatTest sudah ada, generator langsung mempertahankannya; tidak memodifikasi layout/referensi/aset pada rerun. Jika scene belum ada tetapi dummy prefab sudah ada, prefab tersebut digunakan kembali. Perubahan source generator tidak otomatis memperbarui scene yang telah dibuat. Untuk revisi layout gunakan edit manual atau sepakati output baru; jangan hapus scene pengguna untuk memaksa regeneration.

## Bukti verifikasi

Unity **6000.6.4f1**, URP **17.6.0**, Input System **1.20.0**.

| Tingkat | Hasil nyata |
| --- | --- |
| Inspeksi/static scene | Missing-script scan, HUD/checkpoint/swing references, byte preservation prior scenes/Ethan/input/dungeon assets, rerun scene/dummy preservation lulus |
| Kompilasi Unity | Final run tanpa C# error/warning |
| Automated Unity Play Mode | CombatChecks menjalankan real player loop headless dengan virtual keyboard/mouse/DualShock; lulus |
| Interactive Play Mode visual | Belum dilakukan; garis/flash/HUD rendering belum dinilai visual |
| Physical DualShock 4 | USB/Bluetooth belum diuji; virtual layout bukan bukti hardware |
| Target performance/build | FPS laptop dan Windows build belum diuji |

**CombatChecks (exit 0, HOLLOW_COMBAT_CHECKS_OK):**
- HP clamp, negatif damage, event damage/health/death, no repeat death, heal tidak revive, maxHP change tidak revive, explicit reset, pembulatan damage.
- LMB/RMB dan synthetic DS4 R2/R1; basic 8, special 16; multi-collider dedup; self/rear filtering; wall obstruction; special arc lebih luas.
- Held-input tidak spam; cooldown independent dan expiry; action overlap ditolak.
- Space/Cross dodge; idle facing/movement-direction preference; jarak 3 pada 30/60 fps; dinding; i-frame expiry; cooldown; normal-state recovery.
- Options pause: gerak/aksi/timer berhenti; Square reset; Circle resume.
- Tiga siklus death–respawn lewat Cross; same player; HP HUD data; cooldown pulih; attack/dodge death interruption; lifecycle enable/disable.
- Trigger checkpoint kedua aktif melalui contact CharacterController dan menjadi tujuan respawn; WASD kembali berfungsi; dead dummy reset.

**PlayerMovementChecks regresi (exit 0, HOLLOW_PHASE2_CHECKS_OK):** WASD/diagonal speed, simulated 30/120 fps, analog sticks, right-stick aim/deadzone, kamera, collision/gravity, device switching, reconnect dan synthetic touchpad lulus.

**DungeonPrototypeChecks regresi (exit 0, HOLLOW_DUNGEON_CHECKS_OK):** generator preservation, material/scripts, 96/97 pusat sel reachable (satu occupied decoration), empat room destination terhubung, player berjalan ke enam waypoint grounded.

Log pada `C:\Users\acer\AppData\Local\Temp\opencode\`:
- `hollow-phase04.log`
- `hollow-phase04-movement-regression.log`
- `hollow-phase04-dungeon-regression.log`

Run kompilasi awal checker memakai GetInstanceID yang obsolete-error pada Unity ini; diganti reference identity, lalu run sukses. Startup licensing token warning muncul pada lingkungan ini, tetapi entitlement/Editor dan seluruh run selesai exit 0.

### Rerun automated checks

Tutup Editor proyek sebelum batch. PowerShell, ganti executeMethod dengan `PlayerMovementChecks.Run` atau `DungeonPrototypeChecks.Run` untuk regresi:

```powershell
$process = Start-Process -FilePath 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -ArgumentList '-batchmode -nographics -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.CombatChecks.Run -logFile "C:\Users\acer\AppData\Local\Temp\opencode\hollow-phase04.log"' -PassThru -Wait
$process.ExitCode
```

Checker keluar sendiri; jangan tambahkan `-quit`. Scene existing dipertahankan. GameObject test sementara hanya dibuat dalam Play Mode dan tidak disimpan ke scene.

## Manual acceptance checklist

1. Buka CombatTest, tekan Play, klik Game view. Periksa Console, model/material, HP 100/100 dan dummy 150/150.
2. Dekati dummy dengan WASD/left stick. Karena kamera isometrik, WASD kamera-relative; gunakan marker depan Ethan untuk memastikan arah. Hadapkan ke dummy lalu LMB/R2: HP dummy 142. Setelah recovery, RMB/R1: 126.
3. Tahan attack, tekan cepat berulang, coba attack saat dodge dan dodge saat attack. Tidak boleh ada damage ganda per aksi atau state tersangkut.
4. Uji target di belakang/samping, pada tepi jangkauan, dan bandingkan visual arc dengan hit. Nilai flash merah, death tint dan arc special lebih lebar. Uji posisi dekat pilar untuk obstruction.
5. Space/Cross saat idle dan saat bergerak; harus sekitar 3 unit jika bebas, berhenti di perimeter/pilar/dummy, kontrol pulih. Lakukan diagonal dodge dekat sudut.
6. Escape/Options: pause. Coba bergerak/menyerang; posisi dan cooldown harus berhenti. E/Square mengembalikan dummy HP 150. Resume Escape/Options/Circle.
7. Untuk death: pause ketika tidak sedang dodge; tekan-lepas RMB/R1 **empat kali**, masing-masing 25 damage. Game Over dan HP 0 harus muncul. Tidak boleh bergerak/attack/dodge saat mati.
8. Enter/Cross atau tombol Respawn: Ethan kembali ke checkpoint, HP 100, cooldown 0, kamera mengikuti; jangan muncul player kedua atau dodge otomatis dari Cross yang sama. Ulangi minimal tiga kali.
9. Habiskan HP dummy, lalu reset melalui pause. Dummy kembali menerima damage.
10. Sambungkan DS4 USB lalu Bluetooth secara terpisah. Verifikasi sticks, R2 threshold, R1, Cross, Options/Circle, switching ke mouse/keyboard, disconnect/reconnect. Q/Triangle/Tab/touchpad tidak memiliki fitur baru pada fase ini.
11. Periksa HUD pada resolusi laptop target, occlusion pilar, keterbacaan flash/swing, FPS dan Profiler. UI belum responsif untuk resolusi sangat kecil. Catat screenshot/posisi ketika bermasalah.
12. Stop lalu Play kembali, pastikan Console bersih. Windows build memerlukan pengujian tersendiri; belum dibuat pada fase ini.

## Daftar file

- Baru `Scripts/Combat/`: Health.cs, DamageCalculator.cs, Checkpoint.cs, TrainingDummy.cs, CombatFeedback.cs.
- Baru `Scripts/Player/`: PlayerStats.cs, PlayerCombat.cs, PlayerRespawn.cs.
- Baru `Scripts/UI/CombatHUD.cs`.
- Baru `Editor/CombatTestSceneGenerator.cs`, `Editor/CombatChecks.cs`.
- Baru `Prefabs/Combat/TrainingDummy.prefab`, `Scenes/CombatTest.unity`, seluruh `.meta` terkait.
- Diubah `Scripts/Player/PlayerController.cs`, `PlayerInputHandler.cs`.
- Dokumen: PHASE04.md, DEVELOPMENT_PROGRESS.md, README.md, Docs/DEVELOPMENT.md, Docs/VERIFICATION.md, .planning/STATE.md.

Path script/asset di atas relatif terhadap `Assets/_Project/`.

## Saran teknis dan batas

1. Tuning jarak/cooldown lewat Inspector sebelum animasi. Input tetap memakai facing terakhir; mouse aim dapat dibahas terpisah jika playtest membutuhkannya.
2. IMGUI cukup untuk diagnostics; gunakan UI Toolkit atau pilihan UI yang disepakati saat membuat UI final. Saat ini controller memakai shortcut eksplisit, bukan menu navigation kompleks.
3. Physics overlap/raycast memakai array allocating untuk menghindari target terlewat akibat buffer penuh. Ini memadai untuk combat test; profiling dulu sebelum pooling/buffer optimizations pada encounter lebih besar.

Belum ada enemy AI, EXP, equipment, inventory, save persisten, full stage atau Phase 5. Tidak ada blocking bug diketahui; visual feedback/HUD GPU, hardware dan performance acceptance tetap pending.
