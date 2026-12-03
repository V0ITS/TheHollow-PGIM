# Phase12B.4 — Fluid Melee Combo Combat

**Status: implementasi dan validasi otomatis selesai. Integrated graphics final + lima regresi terpisah seluruhnya exit0. Human fluidity/grip/boss fairness, physical DS4 dan hardware profiling pending. STOP setelah Phase12B.4, sebelum Phase12C.**

## Audit baseline

Phase12B/12B.1/12B.2/12B.3 dibaca, source PlayerCombat/style/animator/rig/anchors/input/RPG/checkers diperiksa. Phase12B.3 final + lima regresi memiliki marker sukses dan exit0 aktual dari sesi sebelumnya. 42 file dalam manifes Phase12B.3 cocok SHA256 (0 mismatch). Tidak ada Unity Editor aktif, tidak ada perubahan content pada dua pembacaan Assets/Packages/ProjectSettings. Proses OpenCode service/CLI dan 9Router CLI/server sesuai sesi, tidak ditemukan Editor lain. `git status --short` gagal (`fatal: not a git repository`; shell melaporkan exit1): proyek bukan repository Git. Tidak ada bukti partial change akibat interruption. Baseline fase baru disimpan di `C:\Users\acer\AppData\Local\Temp\opencode\phase12b4-baseline-hashes.json`.

Tiga FBX existing (MaleRanger, BaseMale, Hair), tanpa `.anim`/combat clips. Reuse Quaternius Humanoid dan Phase12B.3 articulation/grip/meshes/materials/ribbon/sparks. Tidak ada mocap/retargeted clip yang diklaim, tidak ada package atau download.

## Rancangan minimal dan authority

- `WeaponStyleDefinition.combo`: tiga `WeaponComboStep` berisi strike, buffer-open, follow-up window, blend duration, animation ID, finisher. Setup additive tidak menimpa combo nonempty yang sudah authored.
- `PlayerCombat` tetap authority tunggal; memakai DamageSweep existing, captured power, generation token dan satu HashSet Health per strike. Tidak ada damage pada animation events.
- First Sword tetap membaca serialized PlayerCombat (termasuk scene override): instant1×, lock.25, cooldown.5, range2.3/arc85. Data step pertama Sword mencatat default saja. Greatsword/Axe first hit sama dengan baseline style.
- Tiap follow-up menunggu **max(total strike duration, cooldown sejak mulai)**. Tidak memotong active/recovery/cooldown. Buffer satu slot tidak dapat ditimpa; finisher tidak menerima restart otomatis. Satu request yang diterima per frame dan satu input edge tidak sekaligus memulai serta mengantre.
- Buffer dibuka pada waktu absolut sejak strike mulai; input terlalu awal ditolak. Input selama recovery maupun gap cooldown dapat diantrikan. Tanpa queue, action lock berakhir pada recovery baseline; jika sudah mengantre, lock tetap sampai step berikutnya. Late follow-up setelah cooldown diperbolehkan sampai window habis.
- Basic LMB/R2, heavy RMB/R1, dodge Space/Cross, parry F/L1, Counter R/L2 unchanged. Hold tidak auto-repeat. Requests yang ditolak tidak disimpan untuk window berikutnya.

## Angka combo (detik, range meter)

| Style/step | Multiplier | Startup | Active | Recovery | Cooldown | Range/arc | Buffer buka | Follow-up setelah ready | Blend |
| --- | ---: | ---: | ---: | ---: | ---: | --- | ---: | ---: | ---: |
| Sword Forward Slash | 1 | 0 | instant | .25 | .50 | 2.3/85 | .12 | .22 | .10 |
| Sword Reverse Slash | 1 | .12 | .06 | .32 | .55 | 2.3/85 | .22 | .22 | .10 |
| Sword Finisher | 1.4 | .20 | .08 | .47 | .80 | 2.3/100 | — | — | .12 |
| Greatsword Heavy Slash | 2.2 | .40 | .10 | .55 | 1.15 | 2.9/105 | .65 | .30 | .18 |
| Greatsword Cross Slash | 2.2 | .40 | .10 | .55 | 1.15 | 2.9/105 | .65 | .30 | .18 |
| Greatsword Overhead Slam | 2.8 | .55 | .12 | .78 | 1.50 | 2.9/105 | — | — | .20 |
| Axe Diagonal Chop | 1.45 | .18 | .10 | .42 | .80 | 2/110 | .38 | .25 | .13 |
| Axe Reverse Chop | 1.45 | .18 | .10 | .42 | .80 | 2/110 | .38 | .25 | .13 |
| Axe Sweeping Finisher | 1.8 | .28 | .12 | .60 | 1.05 | 2/140 | — | — | .15 |

Damage finisher naik dengan commitment/cooldown lebih panjang. Pada ATK10/DEF0, tiga hit S/G/A =34/72/48 damage; siklus minimum dari opener sampai opener berikutnya1.85/3.80/2.65s, sekitar18.38/18.95/18.11 DPS dibanding basic-only baseline20/19.13/18.75. Ini estimasi ideal tanpa defense/rounding tambahan/positioning, bukan boss fairness approval. Axe finisher140°, tidak360°; tidak mengganti heavy Spinning Strike. Heavy Wide Slash/Charged Cleave/Spinning Strike dan bonus item +0/+2/+4 tetap.

## Cancellation dan aksi lain

Tidak ada voluntary dodge/parry/heavy/Counter/potion/equip cancel di tengah commitment. Setelah Normal, aksi lain bisa berjalan sesuai gate existing dan membuang kelanjutan combo. Interaction suppression membuang buffer. Death/disable/reset/scene transition membatalkan strike + chain; cooldown reset hanya melalui ResetCombat existing. Pause membuang queue/kelanjutan, tetapi current strike dan cooldown **membeku lalu lanjut**, sama dengan pause baseline. Tidak ada refund/recovery bypass. Optional StaggerSystem jika ada menghentikan strike dan menolak aksi sampai stagger selesai; tidak menambahkan stun ke Ethan/serangan musuh. Damage biasa tidak otomatis menjadi stun baru.

## Strategi transisi

Snapshot rotasi proxy body/arms/legs saat step dimulai, lalu quaternion blend menuju anticipation/impact/follow-through step berdasarkan scaled strike clock. Step2 berlawanan arah, step3 pose khusus style; bukan sekadar mempercepat satu animasi. Pada queued cooldown gap, pose follow-through dipertahankan dan disambungkan ke step berikutnya. Tidak menggerakkan gameplay root atau menambahkan lunge/foot root motion. Primary anchor/finger articulation Phase12B.3 tetap digunakan. Sword opener instant tetap memerlukan perubahan pose same-frame, sedangkan langkah berikutnya memiliki startup yang menyediakan waktu blend. Final art/IK/grip tetap procedural approximation.

Body menggerakkan pinggul/torso bersama proxy; thighs di-counter-rotate untuk mengurangi putaran kaki. Left arm menyeimbangkan pose, articulation siku/chest/wrist Phase12B.3 tetap aktif. Saat chain berhenti, rotasi upper body di-blend menuju locomotion; queued step tidak memakai idle sebagai pose perantara. Tidak ada foot-contact solver atau two-hand IK. Ribbon Phase12B.3 yang sama dibalik arah pada step2, diangkat sedikit untuk basic combo, dan width finisher naik .035→.045; spark pool tetap8, tidak ada camera shake/particle tambahan. Semua feedback tetap baru dipicu pada authoritative impact/damage positif.

## Manual acceptance — belum diverifikasi

- [ ] Sword: tekan tiga kali di window; reverse mengalir dari slash, finisher terasa lebih committed; hit pertama responsif seperti baseline.
- [ ] Greatsword: startup/momentum/overhead, punish whiff dan vulnerability jelas.
- [ ] Axe: diagonal/reverse/sweep140° terbaca dan berbeda dari heavy360°.
- [ ] Late input, spam, hold, pause/resume; satu press tidak menghasilkan dua langkah.
- [ ] Transisi tanpa idle, torso/shoulder/hip/wrist, foot sliding, grip/jari/clipping seluruh facing dan kamera dungeon.
- [ ] Enemy reactions, wall/LOS, boss kedua fase, potion/equip/Counter/parry/dodge restrictions.
- [ ] Physical DS4 USB/Bluetooth dan responsiveness; virtual DS4 bukan hardware acceptance.
- [ ] Windows RTX4050/16GB/1080p60 profiling CPU/GPU/GC; tidak mengklaim FPS.
- [ ] Campaign/travel/restart manusia dan kualitas artistik oleh pengguna.

## Evidence proses final

Folder logs/captures: `C:\Users\acer\AppData\Local\Temp\opencode\`. Semua run berurutan, source dibekukan ketika Unity berjalan; tidak memakai `-quit` karena checker mengakhiri proses.

| Run | Exit aktual | Catatan |
| --- | --- | --- |
| `hollow-combo-sword.log` | 1 | Gate RPG Actual Iron basic10 menemukan input-frame guard tidak direset oleh ResetCombat. Diperbaiki pada runtime, assertion existing dipertahankan. |
| `hollow-combo-sword-second.log` | 0 | Gate Sword termasuk focus keyboard/virtual DS4 combo dan seluruh integrasi weapon polish/styles/Quaternius/Animation/Core/Puzzle/Stage1–5/RPG/Memory. |
| `hollow-combo-full-first.log` | 0 | Tiga style, integrated graphics, HOLLOW_COMBO_COMBAT_CHECKS_OK dan semua marker baseline. Empat campaign/16 exact handoffs. |
| `hollow-combo-full-final.log` | 0 | Expanded hold keyboard/DS4 dan full fallback chain dengan active/recovery entrant checks lulus; tiga COMBO_STYLE_PASS, HOLLOW_COMBO_COMBAT_CHECKS_OK dan seluruh integrated markers. |
| `hollow-combo-phase01.log` | 0 | HOLLOW_VALIDATION_OK, HOLLOW_PLAYMODE_OK. |
| `hollow-combo-phase02.log` | 0 | HOLLOW_VALIDATION_OK, HOLLOW_PHASE2_CHECKS_OK. |
| `hollow-combo-phase03.log` | 0 | HOLLOW_DUNGEON_CHECKS_OK. |
| `hollow-combo-phase04.log` | 0 | HOLLOW_COMBAT_CHECKS_OK. |
| `hollow-combo-phase05.log` | 0 | HOLLOW_ENEMY_PARRY_CHECKS_OK. |

Penyesuaian intentional pada `WeaponStylesChecks.Timing`: input basic pada cooldown-gap sekarang harus **diterima sebagai buffer tanpa memulai strike lebih awal**, bukan ditolak. Tes tetap memeriksa cooldown-expiry dan heavy early cooldown. Damage/LOS/recovery tests existing tidak dilonggarkan.

Integrated final juga memuat HOLLOW_WEAPON_VISUAL_POLISH_CHECKS_OK, HOLLOW_WEAPON_STYLES_CHECKS_OK, HOLLOW_QUATERNIUS_CHECKS_OK, HOLLOW_ANIMATION_CHECKS_OK, HOLLOW_CORE_ACCEPTANCE_CHECKS_OK, HOLLOW_PUZZLE_POLISH_CHECKS_OK, HOLLOW_STAGE01–05_CHECKS_OK, HOLLOW_RPG_CHECKS_OK dan HOLLOW_MEMORY_CHECKS_OK. Empat campaign otomatis Stage1→5→Seal/Release menghasilkan **16 exact handoffs**, termasuk jalur style tambahan existing. Total **15 PNG combo final** tersedia.

Enam log final/regresi diperiksa setelah proses selesai hingga teardown: tidak ditemukan exception, error CS atau warning CS. Pesan infrastruktur tetap ada: LicensingClient validation/access-token unavailable pada startup seluruh run, serta `d3d12: failed to query info queue interface (0x80004002)` pada graphics final. Tidak ditemukan `Curl error` pada enam log tersebut. Pesan ini tidak menghalangi assertion/checker exit0; tidak diklaim semua baris log bebas error. Tidak ada Unity process aktif setelah penutupan. Exit proses disimpan pada `phase12b4-final-process-results.json`; log gagal awal tetap dipertahankan.

## Manifes implementasi

Baru, beserta `.meta` Unity:
- `Assets/_Project/Editor/ComboCombatSetup.cs`
- `Assets/_Project/Editor/ComboCombatChecks.cs`

Diubah:
- `Assets/_Project/Scripts/Combat/WeaponStyleDefinition.cs` — data langkah combo.
- `Assets/_Project/Scripts/Player/PlayerCombat.cs` — index, queue, timing/consumption/cancel dan getter/event cosmetic.
- `Assets/_Project/Scripts/Player/EthanVisualAnimator.cs` — pose per step, entry/follow-through/exit blending.
- `Assets/_Project/Scripts/Player/WeaponVisualPolish.cs` — arah/tinggi/width ribbon existing.
- `Assets/_Project/Scripts/RPG/PlayerRpg.cs` — discard continuation pada equip/potion berhasil.
- `Assets/_Project/Scripts/Stage/StageInteraction.cs` — discard continuation pada interaksi berhasil.
- `Assets/_Project/Editor/Stage01Checks.cs` — focused suite hook/marker.
- `Assets/_Project/Editor/WeaponStylesChecks.cs` — cooldown-gap expectation intentional.
- `Assets/_Project/ScriptableObjects/WeaponStyles/Sword.asset`, `Greatsword.asset`, `BattleAxe.asset` — field combo additive; basic/heavy unchanged.
- Dokumen ini (baru), `DEVELOPMENT_PROGRESS.md`, `.planning/STATE.md`, `Docs/EXPO_PRESENTATION_ROADMAP.md`.

Prefab/rig/anchors/mesh/material Phase12B.3, HumanoidPolish, QuaterniusPresentation, input mappings, scene/NavMesh, item bonuses, enemy/boss/puzzle dan save/snapshot sources dipertahankan. Tidak ada asset deletion atau regenerasi `.meta` existing.

Perbandingan SHA256 terhadap baseline Assets/Packages/ProjectSettings: **11 existing changed, 4 added (dua script + dua meta), 0 removed**. Manifes perubahan: `phase12b4-final-changes.json` di folder evidence. Untuk setiap Sword/Greatsword/BattleAxe, mengeluarkan hanya blok YAML `combo` menghasilkan hash yang identik dengan asset baseline; basic/heavy/nama/visual scale benar-benar dipertahankan. Dokumentasi di luar ketiga direktori baseline dicatat terpisah pada daftar di atas.

## Cara mencoba

1. Buka `Assets/_Project/Scenes/Stage01_ForsakenGate.unity`, masuk Play Mode, fokus Game view.
2. Sword tersedia melalui Rusty Sword. Tekan LMB/R2 untuk opener, lalu tekan ulang setelah buffer terbuka untuk langkah2 dan3. Menahan tombol tidak mengulang.
3. Greatsword/Axe memakai menu demo existing `Tools > The Hollow Below > Weapon Styles > Grant Demo Weapons (Play Mode)`, lalu equip lewat inventory. Akuisisi campaign/Windows build tetap mengikuti batas Phase12B.2.
4. Coba chain hit/miss, wall, pause, death/respawn dan restart; jalankan checklist manual di atas.

Perintah integrated graphics:

```powershell
& 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -batchmode -projectPath 'D:\the hollow' -executeMethod TheHollowBelow.Editor.ComboCombatChecks.RunWithGraphics -logFile '<fresh-log-path>'
```

Checker keluar sendiri; jalankan saat tidak ada Editor proyek lain. Untuk tanpa capture gunakan `ComboCombatChecks.Run` dengan `-nographics`. Lima entry regresi: `SetupPlayModeCheck.Run`, `PlayerMovementChecks.Run`, `DungeonPrototypeChecks.Run`, `CombatChecks.Run`, `EnemyParryChecks.Run`, seluruhnya pada namespace `TheHollowBelow.Editor`.

## Cakupan dan batas bukti

Focused suite menjalankan tiga urutan melalui mouse/keyboard dan virtual DS4 R2: urutan0→1→2, satu hit tiap Health meskipun dua collider, damage total, startup, single-slot buffer/early rejection/spam/consumption, recovery/cooldown commitment, no-idle state dan root/facing stabil. Kasus tambahan mencakup hold, cooldown-gap, late active entrant step2 serta recovery entrant finisher dengan Quaternius adapter disabled, LOS wall pada seluruh chain, inactivity timeout, pause/resume, death/respawn, equip, suppression, disable, optional stagger fixture, restart rollback dan scene reload. Fixture menggunakan manual InputSystem updates/60fps serta reposition target; ini bukan human campaign playthrough.

Suite existing tetap mencakup basic/heavy damage, heavy late entrant, movement/facing/potion gates, parry/Counter resource dan cooldown, dodge, inventory/bonus/snapshot, fallback/rig/articulation/ribbon/spark/ParryGuard, puzzles, bosses dan campaign. Focused combo tidak mengklaim matrix seluruh kemungkinan event pada setiap frame; human responsiveness/boss fairness tetap wajib ditinjau.

Capture memakai render aktual Unity 1280×960. Tiap style memiliki step1/2/3 impact dan step2/3 transition (5 file/style, 15 total); lintasan keyboard dan virtual DS4 menulis nama yang sama sehingga file akhir menunjukkan lintasan DS4. PNG statis memperlihatkan pose/mesh/ribbon, tetapi tidak membuktikan fluidity temporal atau grip close-up. Pose masih memiliki keterbatasan bahu/secondary hand dan tidak memakai two-hand IK. Tidak setara professional skeletal clips/mocap. Evidence Phase12B.3 `polish-*.png` dipertahankan.
