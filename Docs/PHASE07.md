# Phase 7 — Lightweight RPG & Inventory

## Status

**Implementation-complete; automated validation passed. Manual acceptance pending. STOP before Phase 8.**

Scene playable: **`Assets/_Project/Scenes/Stage01_ForsakenGate.unity`**. Integrasi sudah tersimpan. Menu **Tools > The Hollow Below > Configure Stage 1 RPG** menambahkan konfigurasi yang belum ada; rerun tidak menulis ulang komponen/aset existing. Generate Stage 1 juga memasang RPG ketika membuat scene baru, tetapi tetap mempertahankan scene existing pada rerun.

Hotfix Phase 6 dijalankan ulang **sebelum coding Phase 7**: `hollow-phase07-hotfix-gate.log`, exit 0, HOLLOW_STAGE01_CHECKS_OK. Radius key 2.5, 360°, LOS, E/Square, inspect-first, pause/death, dedup, persistence/restart tetap lulus dalam suite final Phase 7.

## Arsitektur dan integrasi

- `ItemDefinition`: ScriptableObject shared dengan stable ID, nama, description, kind, stack limit, bonus attack atau healing. Jangan mengganti ID aset setelah digunakan oleh konten.
- `Inventory`: model C# delapan slot pada konfigurasi player. Add/remove menolak null, quantity nonpositif, indeks invalid, over-capacity dan over-removal. Add bersifat all-or-nothing, mengisi stack existing dahulu. Weapon selalu satu per slot. Definisi berbeda dengan ID sama ditolak ketika sudah ada dalam inventory. Slot equipped dilindungi dari removal sampai weapon lain dipilih.
- `PlayerRpg`: inventory, equipment reference, EXP residual dan ledger reward. Level tetap milik **PlayerStats.Level**, attack diterapkan melalui **PlayerStats.Attack**, HP/defense tetap **Health**. Baseline dibaca sekali dari stats existing; recalculation memakai baseline + progression + satu weapon bonus, sehingga equip berulang tidak menumpuk bonus.
- `EnemyExperienceReward`: mendengarkan Health.OnDied, memberi reward ke PlayerRpg yang direferensikan. Ledger HashSet keyed by Health menolak reward kedua dari instance musuh sama selama sesi, termasuk setelah ResetEnemy. Tidak ada EXP per-frame atau lewat polling.
- `Stage01RpgSession`: adapter kecil ke event Stage01Progress.OnRestarting. Reset RPG terjadi sebelum reset/respawn player dan enemy existing. Death biasa tidak memanggil reset RPG.
- `Stage01HUD`: UI IMGUI existing diperluas; tidak membuat input manager, combat, damage atau health kedua. Inventory memakai pause yang sama dan shortcut Input System existing.

Enemy reward berlaku ketika musuh yang dikonfigurasi mati, bukan kill-attribution system. Memadai untuk stage single-player tanpa environmental kill mechanics saat ini. Ledger bersifat in-session/reference identity, bukan save-file enemy ID system.

## Item dan balance

| Stable ID | Item | Nilai |
| --- | --- | --- |
| weapon.rusty-sword | Rusty Sword | Weapon, bonus ATK +0, starting equipment |
| weapon.iron-sword | Iron Sword | Weapon, bonus ATK +2, definisi untuk konten berikutnya |
| weapon.guardian-blade | Guardian Blade | Weapon, bonus ATK +4, definisi untuk konten berikutnya |
| consumable.healing-potion | Healing Potion | Heal 30, max stack 9, mulai dengan 3 |

Iron Sword/Guardian Blade tidak diberikan gratis atau ditambahkan sebagai loot Stage 1. Keduanya tersedia sebagai definisi reusable dan diuji melalui inventory API dalam Play Mode. Visual pedang existing tetap digunakan; equipment mengubah nama HUD dan stat bonus, belum ada mesh weapon-swapping/armor/crafting.

Level 1 + Rusty Sword: **ATK 10 / HP 100 / DEF 5**. Damage basic 8 ke Skeleton DEF 2; Wide Slash tetap memakai multiplier 1.8 dan DamageCalculator existing. Attack implementation dan hit detection tidak diganti.

Skeleton memberi **25 EXP**. Threshold per level configurable pada PlayerRpg: **50, 75, 100, 150** (biaya menuju level berikutnya; maksimum default level 5). Setiap level memberi **+1 ATK, +5 max HP**; defense tetap 5. Level-up tidak otomatis heal current HP. EXP excess dibawa ke level berikutnya, lalu dibuang saat cap. Arithmetic reward memakai long untuk menghindari overflow ketika input reward besar.

Dua kill Skeleton mencapai level 2; tiga kill Stage 1 menghasilkan level 2 dengan 25/75 EXP. Level-up sengaja modest; balance level 1 tetap dipertahankan.

## Consumable dan input

| Aksi | Keyboard | DualShock logical control |
| --- | --- | --- |
| Open/close inventory | Tab | Touchpad Click, sesuai binding existing |
| Pilih slot | Arrow keys | D-pad / UI Navigate |
| Equip selected weapon | Enter | Cross |
| Close inventory | Escape | Circle / Options |
| Healing potion saat gameplay | Q | Triangle |

Mouse dapat memilih slot dan mengklik Equip. Inventory menampilkan nama, quantity, marker Equipped, description dan tombol equip. Item kosong dapat dipilih tanpa perubahan state. Panel HUD menampilkan weapon aktif, level/EXP dan potion quantity.

Inventory hanya dibuka saat hidup, tidak sedang pause lain atau completion. Membuka inventory mem-pause gameplay; potion/attack tidak bisa digunakan selama panel terbuka. Equip di inventory diperbolehkan saat pause karena merupakan operasi UI, tetapi ditolak saat mati atau combat masih action-locked. Jika membuka inventory ketika menyerang/dodge/parry, tutup kembali dan tunggu recovery untuk equip. Close inventory mengembalikan kontrol dan menekan combat action pada frame UI agar Cross tidak sekaligus dodge. Input binding existing tidak diubah.

Potion hanya digunakan saat hidup, gameplay berjalan, combat Normal, HP belum penuh, dan stok tersedia. Quantity berkurang hanya pada penggunaan valid. Heal memakai Health.Heal sehingga clamp max HP. WasPressedThisFrame + frame guard mencegah consumption berulang saat hold/same-frame. Tidak ada cooldown potion tambahan; menekan ulang dapat memakai potion lagi bila syarat terpenuhi.

## Session policy

- **Death/respawn:** inventory, potion yang tersisa, weapon, level dan EXP tetap. Respawn existing memulihkan HP ke max level saat ini. Enemy mati tetap mati; ledger reward tetap sehingga reset enemy manual tidak dapat digunakan untuk farming reward sesi yang sama.
- **Restart Stage:** semua inventory dihapus, Rusty Sword kembali equipped, tiga potion, level 1/EXP 0/ATK 10/max HP 100/DEF 5. Ledger reward dihapus agar run baru dapat memberi EXP kembali. Stage key/gate/objective/checkpoint/enemy reset mengikuti Phase 6.
- **Key:** tetap flag Stage01Progress, tidak memakan slot dan tidak diubah menjadi inventory item.
- **Completion:** existing freeze/panel dipertahankan. Enter/Cross restart mereset stage dan RPG.
- **Stop/Play:** sesi baru; tidak ada disk persistence.

## Pengujian nyata

Semua run final exit **0**, tanpa warning/error C#:

| Suite | Marker |
| --- | --- |
| Hotfix gate sebelum Phase 7 | HOLLOW_STAGE01_CHECKS_OK |
| RPG + Stage 1 lengkap + key 16 arah/input combinations | HOLLOW_RPG_CHECKS_OK, HOLLOW_STAGE01_CHECKS_OK |
| Phase 1 | HOLLOW_VALIDATION_OK, HOLLOW_PLAYMODE_OK |
| Phase 2 | HOLLOW_PHASE2_CHECKS_OK |
| Phase 3 | HOLLOW_DUNGEON_CHECKS_OK |
| Phase 4 | HOLLOW_COMBAT_CHECKS_OK |
| Phase 5 | HOLLOW_ENEMY_PARRY_CHECKS_OK |

`RpgChecks.Run` memakai actual Unity Play Mode harness Stage01Checks. Marker RPG hanya terbit setelah seluruh Stage 1/key tests dan RPG assertions selesai. Setup rerun byte-preserves scene dan item assets.

RPG assertions:
- Stack 12 potion terbagi 9+3, atomic capacity rejection termasuk int.MaxValue, invalid add/remove, fill stack existing, equipment non-stack, duplicate-ID conflicting definition rejected.
- Starting weapon/quantity, equipped-slot removal guard, Iron/Guardian/Rusty equip, repeated equip tidak menambah bonus, invalid item/index rejected.
- Actual physics combat: Rusty basic 8, Iron basic 10 dan Iron Wide Slash 20 terhadap target defense 2.
- Tab dan touchpad virtual open, pause attack/potion, D-pad selection, Enter/Cross equip, Circle close tanpa dodge tambahan.
- Q heal clamp, Triangle heal 30, full HP/dead/empty stock tidak consume, held input tidak spam.
- Skeleton death event 25 EXP, duplicate callback/reset death tidak memberi EXP ulang, threshold level 2, stat increase tanpa free heal, level cap/large reward handling.
- Death/respawn mempertahankan weapon/stok/level dan memulihkan max HP yang benar; restart baseline lengkap dan reward eligibility baru.

Dua assertion Phase 6 yang mengecek HP setelah respawn kini membandingkan **Health.MaxHP** alih-alih konstanta 100, karena enemy kills dalam test menaikkan level. Assertion baseline awal 100 dan damage awal tetap dipertahankan, serta ditegaskan kembali pada RPG test.

Log di `C:\Users\acer\AppData\Local\Temp\opencode\`:
- `hollow-phase07-hotfix-gate.log`
- `hollow-phase07-setup.log`
- `hollow-phase07.log`
- `hollow-phase07-phase01.log` sampai `hollow-phase07-phase05.log`

Rerun setelah menutup Editor proyek (checker exit sendiri, tanpa -quit):

```powershell
$process = Start-Process -FilePath 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -ArgumentList '-batchmode -nographics -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.RpgChecks.Run -logFile "C:\Users\acer\AppData\Local\Temp\opencode\hollow-phase07.log"' -PassThru -Wait
$process.ExitCode
```

## Manual acceptance

1. Buka Stage01_ForsakenGate, Play dan fokus Game view. Pastikan HP 100, Rusty Sword, level 1/EXP 0/50 dan tiga potion.
2. Tab/touchpad: delapan slot muncul, Rusty Sword equipped, potion x3; pilih dengan arrows/D-pad/click dan baca description. Pastikan panel tidak terpotong pada resolusi target.
3. Tutup panel, terkena damage Skeleton, Q/Triangle. HP bertambah maksimum 30, stok turun satu; saat HP penuh stok tidak turun. Coba hold, pause, death.
4. Bunuh Skeleton pertama dan kedua; EXP 25 lalu level 2, max HP 105 dan damage naik modest. Death/respawn tidak menghapus EXP/stok/equipment.
5. Selesaikan key/gate/exit dengan E/Square. Completion Enter/Cross reset ke baseline RPG dan stage.
6. Uji fisik DS4 USB/Bluetooth, termasuk touchpad Click, Triangle, D-pad, Cross/Circle, reconnect. Virtual device tidak membuktikan controller fisik.
7. Nilai UI readability, sword/telegraph visibility dan pacing setelah level-up; periksa Console. Lakukan profiling laptop dan Windows build terpisah.

**Belum dilakukan:** interactive visual acceptance, physical DS4 USB/Bluetooth, laptop FPS/profiling, Windows executable build. Tidak ada blocker kritis diketahui dari suite otomatis final.

## File manifest

Baru:
- `Assets/_Project/Scripts/RPG/{ItemDefinition,Inventory,PlayerRpg,EnemyExperienceReward,Stage01RpgSession}.cs` + meta.
- `Assets/_Project/Editor/{RpgStageSetup,RpgChecks}.cs` + meta.
- `Assets/_Project/ScriptableObjects/Items/{RustySword,IronSword,GuardianBlade,HealingPotion}.asset` + meta.
- Dokumen PHASE07.md.

Diubah:
- Stage01Progress.cs (OnRestarting event), Stage01HUD.cs (prototype RPG UI/input).
- Stage01Generator.cs (RPG pada creation baru), Stage01Checks.cs (integrated optional RPG assertions, dynamic maxHP expectations).
- Stage01_ForsakenGate.unity (additive RPG components/references; layout/player existing dipertahankan).
- DEVELOPMENT_PROGRESS.md, PHASE06.md, .planning/STATE.md, README.md.

## Rekomendasi

1. Uji readability inventory dan touchpad fisik sebelum menambah item/loot. Tetapkan stable ID sebagai kontrak konten.
2. Pertahankan threshold sederhana dan bandingkan pacing tiga encounter setelah level 2; tuning nilai sebelum menambah kurva kompleks.
3. Saat save/load kelak diperlukan, tambahkan durable enemy/item instance identity dan snapshot inventory secara eksplisit; ledger runtime sekarang bukan persistent save framework.

Phase 8 belum dimulai. Tunggu persetujuan pengguna.
