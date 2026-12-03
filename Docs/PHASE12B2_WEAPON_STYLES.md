# Phase12B.2 — Weapon Variety & Distinct Combat Styles

**Status: implementasi dan validasi otomatis selesai. Dua integrated runs (termasuk graphics), lima regresi terpisah: seluruhnya exit0. Manual visual quality, physical DS4, boss fairness dan Windows/Expo performance pending. STOP setelah Phase12B.2.**

## Preflight dan keputusan arsitektur

Phase12B.1 diverifikasi dari PHASE12B1_QUATERNIUS.md, log aktual `hollow-quaternius-final-second.log` dengan HOLLOW_QUATERNIUS_CHECKS_OK serta exit0 proses final sebelumnya. Tidak ada Editor validator proyek aktif; `Unity Hub/resources/unity.exe serve` adalah layanan Hub. Phase12B, combat, RPG, memory, input, snapshot, Stage1–5 dan boss/checker diperiksa. Semua Unity run fase ini dilakukan berurutan; kode dibekukan selama validasi.

- `WeaponStyleDefinition`/`WeaponStrike`: shared ScriptableObject berisi enum presentation, nama heavy, multiplier, startup/active/recovery/cooldown/range/arc dan blade scale. Semua style pada fase ini memakai full movement/facing lock; tidak ada toggle gerak yang belum diimplementasikan.
- `ItemDefinition.weaponStyle` optional: item tanpa reference tetap Sword. Equipment membaca reference item terpilih langsung; TryEquip existing menolak action yang belum selesai. Snapshot tetap menyimpan reference item/slot existing, bukan format save baru.
- `PlayerCombat` tetap satu authority. Sword memakai serialized settings existing, **bukan angka duplikat dalam Sword.asset sebagai override**; Sword.asset mencatat baseline/presentation. New styles menyimpan power dan strike saat mulai, lalu sweep pertama setelah windup, sweep berikutnya selama active, recovery tidak memberi damage. Jika frame melewati seluruh active window, satu sweep pertama tetap dilakukan pada update berikutnya; tidak melakukan replay multi-hit. Timing berbasis scaled game time, terkuantisasi update frame.
- Shared sweep mempertahankan hitMask, obstacleMask, vertical/sector filtering, LOS, Health-based dedup. Satu Health maksimal satu hit attempt per action, termasuk overlapping colliders/active sampling. Reset/death/disable membatalkan pending strike, generation token menghentikan callback lanjutan. Pause membekukan startup.
- `OnAttackStarted` dipertahankan sebagai **impact callback**, bukan startup callback. Antisipasi membaca `IsWindingUp`; pose dan feedback arc disinkronkan ke first sweep. Tidak ada Animator-event damage/root motion.
- Echo Counter tetap instant multiplier2, range2.3/arc70, lock .25s, cost50/cooldown4. Parry .2s active/.25s recovery/cooldown1/arc120 tetap. Style hanya mengubah pose Counter, bukan mechanics.

## Rancangan balance sebelum validasi

Sword tetap memakai serialized PlayerCombat existing: basic multiplier1, instant, lock .25s, cooldown .5s, range2.3/arc85; Wide Slash1.8, instant, lock .25s, cooldown4s, range3/arc160. Rusty/Iron/Guardian tetap +0/+2/+4. Tidak mengubah HP, defense, attack atau timing musuh/boss.

| Style/serangan | Multiplier | Startup | Active | Recovery | Cooldown sejak mulai | Range/arc |
|---|---:|---:|---:|---:|---:|---|
| Sword basic | 1 | 0 | instant | .25 | .50 | 2.3 / 85° |
| Wide Slash | 1.8 | 0 | instant | .25 | 4 | 3 / 160° |
| Greatsword basic | 2.2 | .40 | .10 | .55 | 1.15 | 2.9 / 105° |
| Charged Cleave | 3.4 | .75 | .12 | .80 | 4 | 3.2 / 135° |
| Axe basic | 1.45 | .18 | .10 | .42 | .80 | 2 / 110° |
| Spinning Strike | 2.2 | .35 | .18 | .60 | 4 | 2.2 / 360° |

Semua action mengunci gerak/facing. Greatsword lock1.05/1.67s; Axe .70/1.13s. Fixed charged heavy, tanpa hold binding baru. Pada ATK10/DEF0: Sword basic10/20 DPS ideal; Greatsword22/~19.13 DPS; Axe15/~18.75 DPS (pembulatan formula existing). Heavy18/34/22. Angka ideal basic-only mengasumsikan setiap hit masuk, tidak termasuk reposition/parry/dodge. Bonus sword progression tetap menaikkan ATK; demo baru +0. Greatsword memiliki burst/piercing-defense efektif lebih kuat tetapi commitment panjang; Axe unggul crowd belakang pada jarak pendek. Tidak dimaksudkan sebagai balance final yang sudah disetujui manusia.

Musuh melee/ranged tetap membutuhkan pendekatan dan LOS; spin tidak menembus obstacle. Greatsword berisiko terhadap serangan beruntun Warden/Hollow Core: .75s startup dan .8s recovery bukan jaminan punish aman. Potion hanya dapat digunakan saat Normal; commitment baru menunda heal/parry/dodge sehingga whiff lebih mahal. Counter global tetap instant2x/range2.3/arc70, cost50, cooldown4 dan parry existing. Tidak ada perubahan encounter mandatory karena kedua item bersifat opt-in demo.

### Perbandingan roster dan boss

Formula existing `max(1, floor(ATK × multiplier − DEF + .5))`. Contoh ATK10 sama untuk ketiga style; ini perhitungan stat, bukan hasil human combat trial:

| Target actual HP/DEF | Basic damage Sword / Greatsword / Axe | Hit basic untuk defeat S/G/A |
|---|---|---|
| Lost Skeleton 40/2 | 8 / 20 / 13 | 5 / 2 / 4 |
| Mire Crawler 30/1 | 9 / 21 / 14 | 4 / 2 / 3 |
| Arcane Wisp 25/0 | 10 / 22 / 15 | 3 / 2 / 2 |

Pada level4, new weapons ATK13. Warden HP240/DEF2: Iron Sword ATK15 basic13/heavy25/DPS26; Greatsword27/42/~23.48; Axe17/27/~21.25. Unremembered HP280/DEF2: Guardian ATK17 basic15/heavy29/DPS30, new styles sama27/42 dan17/27. Sword progression tetap kompetitif. DPS adalah basic-only, single target, seluruh hit masuk; tidak memperhitungkan mix heavy, reposition, transition invulnerability, overkill atau waktu defensif.

Warden recovery1.2/1.5/1.8s (fase2:1/1.25/1.8); Unremembered1.3/1.6/1.9 (fase2:1.1/1.35/1.7). Greatsword heavy commitment1.67s dapat melewati recovery pendek, terutama jika terlambat mulai; jangan menganggap semua opening aman. Axe spin1.13s membantu crowd tetapi tidak memberi bonus damage berulang pada satu boss. Potion heal30, HP/defense dan iframe existing tidak diubah. Counter yang sama per ATK menjaga akses defensif; cooldown dan recovery tetap membatasi spam. Playtest mixed-combo/boss diperlukan sebelum menjadikan item ini mandatory reward.

## Visual, sumber dan limitations

Reuse genuine skinned Quaternius Ranger + base head/hair CC0 dari Phase12B.1; tidak ada import/download/package baru. Audit proyek hanya menemukan BaseMale/MaleRanger/Hair FBX, tanpa model Greatsword/Axe atau combat clips.

- Sword: mesh primitive placeholder existing.
- Greatsword: blade existing diperbesar (1.7,1.4,1.4), pangkal blade dikoreksi agar tidak masuk ke guard; antisipasi overhead kedua lengan dan downward followthrough.
- Axe: shaft memakai blade yang dipersempit, guard disembunyikan, cube `AxeHead` ditambahkan di ujung; diagonal basic, twist anticipation dan full visual spin untuk heavy. Ini **placeholder block axe**, bukan model axe final.
- Dua anchor existing dipakai: modular `VisualRoot/Body/RightArm/WeaponAnchor` dan `hand_r/QuaterniusWeaponAnchor`. QuaterniusPresentation existing memilih skinned atau modular renderers; WeaponStyleVisual mengatur bentuk tanpa collider. Legacy fallback tetap berfungsi; pada fallback legacy terdalam bentuk senjata dapat kembali menjadi sword placeholder meski mechanics style tetap aktif.
- Procedural EthanVisualAnimator/Quaternius adapter dipertahankan. Tidak ada clip retargeted, IK dua tangan atau closed-finger grip. Tangan kiri Greatsword belum benar-benar menggenggam handle; elbow/knee articulation tetap terbatas.

Graphics run final menghasilkan tujuh `weapon-*.png` di folder evidence: Sword/Greatsword/BattleAxe equipped, Greatsword/Axe heavy-startup dan heavy-impact. Capture actual camera diperiksa: model utuh, overhead/diagonal dan bentuk head/arc terlihat; karakter/senjata masih gelap dan kecil pada kamera isometrik. Attachment parent/absence of duplicate fallback mesh lulus otomatis. Capture tidak membuktikan semua orientasi bebas clipping/floating, kualitas grip atau kelancaran spin sepanjang animasi; itu pending manual. Capture memakai Camera.Render sehingga tidak memasukkan IMGUI HUD.

## Akuisisi, inventory dan compatibility

1. Buka `Assets/_Project/Scenes/Stage01_ForsakenGate.unity` atau stage playable lain, lalu Play.
2. Pilih **Tools > The Hollow Below > Weapon Styles > Grant Demo Weapons (Play Mode)**.
3. Inventory Tab/Touchpad → pilih Greatsword/Battle Axe dengan arrows/D-pad → Enter/Cross atau tombol Equip. Tutup inventory untuk bertarung.

Grant menambah masing-masing satu stable ID (`weapon.demo-greatsword`, `weapon.demo-battle-axe`), bonus ATK+0. Pemanggilan berulang tidak menambah duplikat; inventory penuh tidak menimpa slot dan memberikan pesan. Jika hanya satu slot tersedia, hanya item yang muat ditambahkan; retry aman. Ini menu Editor Play Mode, **bukan pickup/runtime grant dalam Windows build**. Rusty awal, Iron reward Stage2, Guardian reward Stage4 tidak berubah. HUD heavy label/prompt berubah mengikuti equipment, bindings tetap LMB/R2 dan RMB/R1; fixed charged heavy tanpa hold baru.

Respawn mempertahankan equipment. StageTravel membawa semua slot/selected weapon; stage baru mendapat cooldown/energy reset existing. Stage1 Restart menghapus demo grants dan kembali Rusty; restart stage lanjutan mengembalikan arrival snapshot termasuk senjata yang dibawa masuk. Reload langsung/keluar Play bukan save/load permanen.

## File manifest

Semua path berikut relatif terhadap `Assets/_Project/` kecuali dokumen:

**Baru** (beserta `.meta` Unity):
- `Scripts/Combat/WeaponStyleDefinition.cs`
- `Scripts/Player/WeaponStyleVisual.cs`
- `Editor/WeaponStylesSetup.cs`
- `Editor/WeaponStylesChecks.cs`
- `ScriptableObjects/WeaponStyles/Sword.asset`, `Greatsword.asset`, `BattleAxe.asset` dan folder `WeaponStyles.meta`
- `ScriptableObjects/Items/Greatsword.asset`, `BattleAxe.asset`

**Diubah**:
- `Scripts/Player/PlayerCombat.cs` — scheduled non-Sword/shared sweep/cancellation.
- `Scripts/Player/EthanVisualAnimator.cs` — style anticipation/strike presentation.
- `Scripts/RPG/ItemDefinition.cs` — optional style reference.
- `Scripts/UI/Stage01HUD.cs` — nama heavy/prompt dinamis.
- `Editor/Stage01Checks.cs` — focused suite hook/success marker.
- `Editor/CoreAcceptanceChecks.cs` — dua campaign tambahan ketika weapon-suite flag aktif; baseline dua campaign tetap.
- `Prefabs/Player/Ethan.prefab` — component visual + AxeHead pada kedua anchor, root/rig references tetap.
- `ScriptableObjects/Items/RustySword.asset`, `IronSword.asset`, `GuardianBlade.asset` — reference Sword saja; ID/bonus unchanged.
- Dokumen baru `Docs/PHASE12B2_WEAPON_STYLES.md`; update `DEVELOPMENT_PROGRESS.md`, `.planning/STATE.md`, `Docs/EXPO_PRESENTATION_ROADMAP.md`.

Reuse tanpa perubahan: PlayerController/InputHandler/input asset, Health/DamageCalculator/ParrySystem/CombatFeedback/EchoEnergy, PlayerRpg/Inventory, StageTravel/snapshots, QuaterniusPresentation, stage/enemy/boss/puzzle sources, scene/NavMesh assets dan packages. Existing `.meta`/GUID tidak diregenerasi. Additive setup rerun byte-preservation lulus. Tidak ada Git repo/commit.

## Hasil validasi aktual

Unity6000.6.4f1, URP17.6/InputSystem1.20. Log di `C:\Users\acer\AppData\Local\Temp\opencode\`:

| Entry method | Log | Exit | Marker |
|---|---|---:|---|
| WeaponStylesChecks.Run | hollow-weapon-styles-first.log | 0 | HOLLOW_WEAPON_STYLES_CHECKS_OK + integrated markers |
| WeaponStylesChecks.RunWithGraphics | hollow-weapon-styles-final.log | 0 | HOLLOW_WEAPON_STYLES_CHECKS_OK + integrated markers; 7 PNG |
| SetupPlayModeCheck.Run | hollow-weapon-styles-phase01.log | 0 | HOLLOW_VALIDATION_OK, HOLLOW_PLAYMODE_OK |
| PlayerMovementChecks.Run | hollow-weapon-styles-phase02.log | 0 | HOLLOW_PHASE2_CHECKS_OK |
| DungeonPrototypeChecks.Run | hollow-weapon-styles-phase03.log | 0 | HOLLOW_DUNGEON_CHECKS_OK |
| CombatChecks.Run | hollow-weapon-styles-phase04.log | 0 | HOLLOW_COMBAT_CHECKS_OK |
| EnemyParryChecks.Run | hollow-weapon-styles-phase05.log | 0 | HOLLOW_ENEMY_PARRY_CHECKS_OK |

Integrated markers: HOLLOW_QUATERNIUS_CHECKS_OK, HOLLOW_ANIMATION_CHECKS_OK, HOLLOW_CORE_ACCEPTANCE_CHECKS_OK, HOLLOW_PUZZLE_POLISH_CHECKS_OK, HOLLOW_STAGE01_CHECKS_OK sampai HOLLOW_STAGE05_CHECKS_OK, HOLLOW_RPG_CHECKS_OK, HOLLOW_MEMORY_CHECKS_OK.

Focused checks: selection/grant dedup, actual damage vs current stats, keyboard basic/virtual DS4 heavy untuk setiap style, exact startup boundary (tolerance frame), target masuk saat active, per-Health multi-collider dedup, recovery entry tanpa hit, cooldown expiry, LOS wall, movement/facing/potion lock, attack vs dodge/parry/equip restrictions, pause/death/disable cancellation, semua style parry/Counter instant damage/cost/cooldown, snapshot/respawn/Stage1 restart, visual reference/one visible weapon/modular fallback. Existing CombatChecks juga mencakup LMB/RMB/R2/R1 dan Sword timing/damage; Animation/Quaternius checks mencakup same-frame impact dan legacy fallback.

Final integrated menjalankan empat campaign: baseline keyboard→Seal, baseline virtual DS4→Release, Greatsword keyboard→Seal, Axe virtual DS4→Release. Masing-masing275 EXP, empat actual handoffs (16 total) dengan exact slot/RPG/HP/memory/flags, arrival restart Stage2/5, death retention Stage3, mandatory rewards/ending intact. Campaign memakai reposition dan fixture enemy damage; **bukan empat human full-combat playthroughs**.

Ketujuh log dipindai sampai proses selesai: tidak ditemukan C# warning/error atau exception. Startup licensing `Access token is unavailable; failed to update` tetap tercatat pada setiap run, tidak menggagalkan validasi. Semua evidence dipertahankan. Tidak ada failed run Phase12B.2.

Reproduksi: jalankan Unity `-batchmode -nographics -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.WeaponStylesChecks.Run -logFile "<fresh-log>"`. Untuk capture gunakan RunWithGraphics tanpa `-nographics`. Jangan memakai `-quit`; checker mengakhiri proses. Jangan edit project/run Editor kedua selama validasi.

## Checklist manual — masih pending

1. Sword: Rusty/Iron/Guardian, basic LMB/R2 dan Wide Slash RMB/R1; cek kecepatan baseline dan bonus +0/+2/+4.
2. Grant/equip Greatsword; periksa startup lambat, overhead anticipation, Charged Cleave fixed tanpa hold, recovery setelah miss.
3. Equip Axe; periksa diagonal basic, spin/target belakang, satu damage per target, wall blocking.
4. Bandingkan silhouette/pose/impact/arc dari kamera isometrik seluruh dungeon; periksa Console selama switching cepat dan pause.
5. Periksa grip kanan, posisi pangkal blade/axe, tangan kiri Greatsword, seluruh arah facing, clipping tubuh dan duplicate weapon; toggle QuaterniusPresentation untuk modular fallback lalu restore.
6. Uji F/L1 parry, Space/Cross dodge, R/L2 Counter setelah unlock/energy cukup; tidak dapat cancel commitment lewat equip/potion. Verifikasi DS4 fisik USB/Bluetooth.
7. Lawan Skeleton/Crawler/Wisp serta dua fase kedua boss menggunakan setiap style; catat missed-hit punish, safe openings, mixed basic/heavy DPS dan penggunaan potion.
8. Bawa new weapon dari Stage1 sampai5; death/respawn mempertahankan slot, Stage1 restart menghapus demo grant, restart lanjutan kembali arrival.
9. Uji inventory penuh dan grant ulang, HUD heavy name, startup pause/unpause, no unexpected Console errors.
10. Jika Windows build tersedia, uji frame time/memory/input/render pada laptop Expo. Akuisisi demo Editor belum bagian build; perlu keputusan deliberate untuk distribusi demo selanjutnya.

## Rekomendasi berikutnya

- Important: human acceptance atas fairness/grip/visibility/clipping dan physical DS4; gunakan checklist sebelum menganggap presentation final.
- Important: model Greatsword/Axe berlisensi, combat clips atau procedural elbow/finger/IK grip yang lebih baik; review material contrast pada lighting actual.
- Optional setelah persetujuan: akuisisi demo build/runtime yang disengaja, profiling/optimasi berdasarkan hardware evidence.

**Phase12B.2 berhenti di sini. Phase12C/D dan fase berikutnya tidak dimulai.**
