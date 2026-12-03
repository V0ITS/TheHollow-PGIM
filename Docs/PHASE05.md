# Phase 5 — Enemy AI, Timed Parry & Encounters

## Status dan scene

**Complete: implementasi dan automated validation. Manual acceptance pending.** Berhenti sebelum Phase 6.

- Scene: `Assets/_Project/Scenes/EnemyCombatTest.unity`.
- Menu: **Tools → The Hollow Below → Generate Enemy Combat Test**.
- Buka scene tersebut secara eksplisit: DungeonPrototype tidak otomatis memiliki combat; CombatTest tetap menjadi test Phase 4.
- Unity 6000.6.4f1, URP 17.6.0, Input System 1.20.0. Tidak ada package baru.

## Arsitektur

`EnemyBrain` adalah FSM reusable: Idle → Alert → Chase → Windup → Attack → Recovery; Staggered dan Dead menginterupsi aksi. Skeleton/Crawler/Wisp memakai konfigurasi prefab yang berbeda, shared Health, DamageCalculator dan StaggerSystem. Tidak ada behavior tree atau duplicate player controller.

Perception memakai radius, LOS, lose distance 12 dan lose delay 1.5 detik. LOS diperiksa tiap 0.1 detik; path tiap 0.2 detik. Target diberi reference dari generator, fallback pencarian player hanya saat Start. Idle dipilih sebagai perilaku dasar (tidak ada patrol wajib). Windup mengunci arah serang, sehingga Ethan dapat menghindar; musuh tidak terus memutar hit ke player setelah telegraph.

NavMeshAgent memakai data bake Editor dari collider geometri, diaktifkan runtime oleh `EncounterNavigation`. Tidak memerlukan AI Navigation package. Bake final: radius 0.5, height 1.8, climb 0.15, voxel 0.05; agent radius 0.4. Margin ini mencegah capsule musuh masuk kaki pilar. Floor/wall/pillar dimasukkan, trigger dan aktor ber-Health dikecualikan. Collider primitive visual musuh dihapus; collider capsule root menangani kontak player. Jumlah aktif default satu musuh.

### Incoming-hit pipeline

`IncomingHit` membawa owner Health, attack power, flag parryable dan consumed token. Setiap attack membuat satu token; proyek ini single-player sehingga token mengunci satu resolusi ke Ethan. Token bukan multi-target damage framework.

1. Validasi owner/target hidup, target bukan owner, timeScale aktif, token belum consumed dan LOS.
2. Consume token pada kontak valid (hit tidak valid karena wall belum dikonsumsi).
3. Parry untuk attack parryable: window aktif, facing depan, LOS; cancel damage dan stagger jika attacker mengizinkannya.
4. Dodge invulnerability: batalkan damage tanpa stagger.
5. DamageCalculator → Health.TakeDamage (defense hanya dikurangi sekali).

Parry/dodge saling eksklusif melalui PlayerCombat sehingga tidak overlap dalam gameplay normal. Ordering tetap parry sebelum invulnerability untuk pemanggilan hit terpusat. Dead attacker tidak dapat menghasilkan hit baru; projectile pemilik mati juga dibersihkan. Health/Basic/Wide Slash Phase 4 tidak diubah.

### Parry

Action baru **Gameplay/Parry**, binding **F / L1 (leftShoulder)** ditambahkan ke asset input existing tanpa mengganti action lama.

| Setting | Default |
| --- | --- |
| Active window | 0.20 s |
| Cooldown | 1.0 s dari aktivasi |
| Facing arc | 120° total |
| Recovery | 0.25 s setelah window berakhir atau sukses |
| Stagger minimum sukses | 1.0 s |

`Parrying` ditambahkan pada enum PlayerCombat. Parry tidak dapat mulai saat attack/dodge/dead/paused atau frame input UI disuppressed. Selama parry/recovery, movement/facing terkunci. Satu window menghasilkan maksimal satu parry sukses; hit berikutnya tidak mendapat perlindungan otomatis. Gagal: event failed, recovery, tidak ada invulnerability. ResetCombat memancarkan event reset untuk mengembalikan cooldown saat respawn. Disable parry melepaskan lock; death membatalkan window. Semua timer scaled sehingga pause membekukannya.

### Musuh

| Enemy | HP / ATK / DEF | Detection / range | Attack |
| --- | --- | --- | --- |
| Lost Skeleton | 40 / 12 / 2 | 8 / 1.8 | Windup 0.65 s, single melee slash, parryable |
| Mire Crawler | 30 / 9 / 1 | 7 / 2 | Windup 0.5 s, lunge 0.25 s; contact range 1.3; parryable |
| Arcane Wisp | 25 / 8 / 0 | 10 / 5 | Windup 0.9 s; speed-4 projectile; unparryable |

Damage ke Ethan defense 5: **7 / 4 / 3**. Skeleton/Wisp speed 2.5; Crawler 3.8, lunge speed 8. Recovery default 1 detik. Crawler memakai Agent.Move + NavMesh raycast, mengurangi travel ketika dekat player untuk menjaga separation. Wisp menjauh ketika player lebih dekat 3.5 unit; jika ruang mundur terbatas dapat menyerang dari posisi sekarang.

Projectile: radius sweep 0.18, lifetime 5 detik, overlap awal dan sphere sweep setiap frame, nearest collision, owner filter, single consumed hit. Environment memblokir projectile. Buffer query fixed dan fail-closed saat penuh. Tidak ada per-frame Instantiate; satu projectile dibuat per serangan. Pooling belum diperlukan untuk satu musuh aktif.

StaggerSystem menghentikan gerak/serangan melalui event; repeated stagger memperpanjang timer secara aman. `canStagger` dapat dimatikan untuk enemy khusus nanti. Mati membatalkan token, menghentikan agent, mematikan collider, membersihkan projectile, menampilkan pose mati lalu menonaktifkan object setelah 3 detik. Reset mengaktifkan instance yang sama di posisi spawn dan memulihkan Health/stagger/navigation. Tidak ada loot/EXP.

## Feedback dan penggunaan scene

- Musuh Alert kuning, Windup oranye (Wisp cyan), Attack putih, Stagger cyan dengan tilt, damage merah, death abu-abu dengan pose rebah.
- Player memiliki primitive ParryGuard: cyan saat mulai, putih sukses, cokelat/oranye gagal. Efek ini terpisah dari body flash Phase 4 agar MaterialPropertyBlock tidak saling menimpa.
- Visual low-poly dibangun dengan primitive/material dungeon existing; tidak ada audio/animasi asset eksternal.
- Scene memakai salinan konten CombatTest (Save As), checkpoint/kamera/HP/pause/respawn existing. Training Dummy dipindah ke samping. Ada LOS wall dan pilar untuk pengujian.
- Skeleton aktif pertama pada `(0,0.05,6)`, Ethan checkpoint `(0,0.05,-4)`. Jarak awal di luar radius deteksi.
- **Escape / Options:** pause. **Left/Right arrows atau D-pad/left stick horizontal:** pilih/reset enemy; atau klik tombol Reset Skeleton/Crawler/Wisp pada panel pause. Hanya satu musuh aktif; pemilihan ulang mereset enemy, bukan HP Ethan.
- Enemy lain spawn Crawler `(7,0.05,4)`, Wisp `(-6,0.05,7)`; berjalan mendekati area tersebut setelah memilihnya.
- Basic LMB/R2, Wide Slash RMB/R1, dodge Space/Cross, parry F/L1. Facing mouse tetap arah gerak terakhir; right stick mengatur facing. Enter/Cross respawn saat dead. UI Phase 4 tetap menampilkan label diagnostiknya di atas panel Phase 5.

## Safe generation

Generator menambahkan binding Parry yang belum ada. Jika EnemyCombatTest sudah ada, scene tidak ditulis ulang. Prefab/projectile/NavMesh existing dipakai kembali. Tidak menyimpan perubahan kembali ke CombatTest atau DungeonPrototype, dan tidak mengubah Ethan prefab.

Bake final aktif: `Assets/_Project/Prefabs/Enemies/EnemyCombatNavMeshClearance.asset`. Dua bake iterasi awal (`EnemyCombatNavMesh.asset`, `EnemyCombatNavMeshPrecise.asset`) dipertahankan sebagai artefak development; scene hanya mereferensikan Clearance. Tidak perlu menjalankan repair pada playtest. `RepairGeneratedNavigation` adalah helper batch untuk koreksi referensi pada scene generated selama pengembangan ini, bukan menu destructive regenerate; normal Generate tidak memanggilnya. Bila layout manual berubah, NavMesh perlu dibake ulang ke output baru dengan referensi yang disepakati—generator normal tidak memperbarui geometri/nav data existing.

## Validasi nyata dan stability gate

Lost Skeleton/parry divalidasi dahulu melalui `EnemyParryChecks.RunSkeletonGate`, lalu `CombatChecks.Run`. Setelah keduanya lulus, suite Crawler/Wisp dilanjutkan.

| Final checker | Exit | Marker |
| --- | --- | --- |
| Skeleton gate | 0 | HOLLOW_SKELETON_PARRY_GATE_OK |
| Phase 5 lengkap | 0 | HOLLOW_ENEMY_PARRY_CHECKS_OK |
| Phase 4 combat | 0 | HOLLOW_COMBAT_CHECKS_OK |
| Phase 2 movement | 0 | HOLLOW_PHASE2_CHECKS_OK |
| Phase 3 dungeon | 0 | HOLLOW_DUNGEON_CHECKS_OK |

Tidak ada error/warning C# pada run final. Tes adalah **automated actual Play Mode headless**, bukan hanya inspeksi/kompilasi, menggunakan input virtual. Keterbacaan telegraph visual dan controller fisik belum diuji.

Assertions Phase 5:
- Generator rerun byte-preserves scene/prefab/input existing; no missing script; satu enemy aktif; F/L1 tersedia.
- Skeleton Idle/Alert/Chase/Windup/Attack/Recovery, satu hit 7 damage, timed real attack parry dengan F, HP tidak turun, stagger satu detik dan recovery.
- Shared hit dedup, cooldown expiry, failed/late/rear/unparryable hit, dodge i-frames, overlap locks, synthetic DS4 L1, pause timers, death/respawn, disable parry unlock.
- LOS wall menolak deteksi/hit/parry; delayed target loss; actual agent traversal mengitari wall dan pillar dengan capsule overlap assertion terhadap collider.
- Skeleton death selama windup tidak menghasilkan ghost hit; cleanup dan reset.
- Crawler damage 4 sekali, separation, perimeter, timed parry lunge, death saat stagger, cleanup/reset.
- Wisp fire damage 3, reposition, projectile wall blocking, owner filter, lifetime, nonparryable actual projectile, sweep ke dinding tipis pada speed 300, owner death cleanup.
- Basic/Wide Slash actual physics queries memberi damage sesuai shared Health/defense ketiga musuh. Wisp mati setelah total damage melebihi HP; HP tetap clamp 0.
- Regression Phase 4 memastikan basic=8/special=16 ke dummy, dodge/cooldown/death/respawn/checkpoint/controls tetap; Phase 2 analog/aim/kamera/reconnect; Phase 3 seluruh empat room route.

### Masalah yang ditemukan dan diperbaiki

1. NavMesh awal memotong kaki pilar: capsule collision assertion gagal. Margin/voxel saja belum cukup; agentClimb diperkecil karena base pilar sebelumnya dianggap walkable. Bake final lulus.
2. Cleanup projectile saat owner mati mengubah HashSet selama foreach. Diganti list dengan reverse iteration; test owner death kemudian lulus.
3. Assertion test damage Wisp awal lupa clamp HP nol; expected value diperbaiki sesuai aturan Health, bukan mengubah gameplay damage.

Log di `C:\Users\acer\AppData\Local\Temp\opencode\`: `hollow-phase05-gate.log`, `hollow-phase05.log`, `hollow-phase05-combat-regression.log`, `hollow-phase05-movement-regression.log`, `hollow-phase05-dungeon-regression.log`. Generate/nav logs juga tersedia. Licensing startup refresh warning tidak mencegah final exit 0.

Rerun (tutup Editor yang membuka proyek dahulu; jangan gunakan -quit karena checker keluar sendiri):

```powershell
$process = Start-Process -FilePath 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -ArgumentList '-batchmode -nographics -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.EnemyParryChecks.Run -logFile "C:\Users\acer\AppData\Local\Temp\opencode\hollow-phase05.log"' -PassThru -Wait
$process.ExitCode
```

## Manual acceptance checklist

1. Buka **EnemyCombatTest**, Play dan fokus Game view. Pastikan terlihat pedang Ethan, HUD Phase 4 + panel **Enemy Combat Test — Phase 5**, dummy samping dan Skeleton di utara. Scene lama tidak otomatis mendapatkan enemy/parry.
2. Dekati Skeleton; amati Alert/Chase, windup oranye dan pose sebelum damage 7. Mundur saat windup, gunakan pilar/LOS wall, dan pastikan serangan tidak menembus penghalang.
3. Hadapkan Ethan ke Skeleton, tekan-lepas F/L1 menjelang slash. HP tidak turun; guard putih, enemy cyan/terhenti sekitar satu detik. Coba terlalu awal, dari belakang, tahan tombol, dan spam: perlindungan tidak permanen.
4. Coba parry saat attack/dodge/paused/dead. Tidak boleh overlap; kontrol pulih setelah recovery/respawn. Kombinasikan basic/special/dodge untuk merasakan timing sebenarnya.
5. Pause Escape/Options, pilih Crawler melalui panah kiri/kanan, D-pad atau tombol GUI. Resume; dekati area `(7,4)` X/Z. Amati windup/lunge, parry, gerak di sekitar wall/pillar.
6. Pilih Wisp; dekati area `(-6,7)`. Uji charge biru/projectile, reposition ketika didekati, dodge dan berlindung di belakang wall. F/L1 tidak membatalkan projectile.
7. Bunuh masing-masing enemy, tunggu cleanup, lalu reset via selector. Ulangi death Ethan → Enter/Cross respawn; parry harus siap lagi. Enemy tidak otomatis direset oleh respawn player; gunakan selector jika perlu.
8. Uji pause/reset/switch saat projectile aktif, selama stagger dan setelah enemy mati. Periksa Console; tidak boleh ada exception/duplikasi actor.
9. Lakukan pengujian DS4 **USB dan Bluetooth terpisah**, device switching/reconnect, right-stick facing dan L1 timing.
10. Nilai warna/pose telegraph, parry indicator, occlusion, overlap panel pada resolusi target dan FPS/Profiler laptop. Windows build perlu dibuat/diuji tersendiri.

**Belum dilakukan:** interactive visual Play Mode acceptance, physical DS4, laptop profiling/FPS, Windows build. Tidak ada klaim keberhasilan untuk bagian tersebut. Keluhan manual Phase 4 (scene salah/no sword) belum dikonfirmasi pengguna sebagai selesai.

## File manifest

Baru di `Assets/_Project/`:
- `Scripts/AI/EncounterNavigation.cs`
- `Scripts/Enemies/EnemyBrain.cs`, `MagicProjectile.cs`
- `Scripts/Combat/IncomingHitResolver.cs`, `ParrySystem.cs`, `StaggerSystem.cs`, `EncounterFeedback.cs`
- `Scripts/UI/EnemyEncounterHUD.cs`
- `Editor/EnemyCombatTestGenerator.cs`, `EnemyParryChecks.cs`
- `Prefabs/Enemies/{LostSkeleton,MireCrawler,ArcaneWisp,WispProjectile}.prefab` dan tiga NavMesh asset iterasi bake.
- `Scenes/EnemyCombatTest.unity` dan .meta terkait.

Diubah: `Scripts/Player/PlayerCombat.cs` (state parry, methods lock/unlock, event reset) dan `Settings/HollowInputActions.inputactions` (additive Parry). Health, damage formula, movement controller, camera, prior generators/scenes/prefab Ethan tidak diganti. Dokumen Phase 5/progress/state/README diperbarui.

## Rekomendasi

1. Tuning timing lewat Inspector setelah playtest: baca telegraph dahulu sebelum mengurangi window parry; tetap 0.20 s sebagai baseline.
2. Pertahankan satu musuh aktif sampai readability dan controller fisik diterima; crowd AI/boss dan progression tidak masuk fase ini.
3. Bake ulang navigation bila layout collider berubah, bukan sekadar memindahkan visual. Pertahankan regression capsule-clearance test; profiling dulu sebelum projectile pooling atau optimasi query.
