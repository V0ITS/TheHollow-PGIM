# Phase12B.3 — Premium Weapon Visuals & Humanoid Animation Polish

**Status: implementasi procedural dan validasi otomatis selesai. Final integrated graphics + lima regresi terpisah seluruhnya exit0. Human visual acceptance pending, dengan keterbatasan grip/secondary hand/bahu yang terlihat pada capture. STOP sebelum Phase12C.**

## Audit dan sumber

Phase12B/12B.1/12B.2, log aktual, rig Quaternius, renderer/prefab Ethan, combat, style definitions, fallback dan checker diperiksa sebelum implementasi. Tidak ada Unity Editor proyek aktif pada preflight. Unity runs dilakukan berurutan, tanpa edit source selama proses berlangsung. Unity6000.6.4f1 / URP17.6 / InputSystem1.20; tidak menambah package.

Proyek hanya menyediakan MaleRanger, BaseMale dan Hair FBX; dua direktori sumber `D:\Universal Base Characters[Standard]` dan `D:\Modular Character Outfits - Fantasy[Standard]` tidak menyediakan mesh senjata atau combat clips yang sesuai. Lisensi sumber Quaternius **CC0 1.0 Universal**, disimpan sebelumnya di `Assets/_Project/Art/Characters/Ethan/Quaternius/License_Base.txt` dan `License_Outfit.txt`. Tidak ada download, impor tambahan, atau sumber berlisensi tak diketahui.

Nama fase merupakan target polish; hasilnya **mesh dan animasi procedural**, bukan klaim aset premium/AAA atau animation clips profesional. Mesh senjata dibuat original oleh generator proyek, tanpa tekstur eksternal. Material karakter merupakan salinan lokal material Quaternius existing, memakai texture CC0 existing; material asli tetap utuh.

## Implementasi

- `WeaponVisualPolishSetup`: additive authoring pada Ethan prefab, mempertahankan koneksi/GUID, mesh lama dan fallback; early return bila komponen sudah tersedia, rerun diuji byte-for-byte.
- Sword: diamond-section blade, guard octagonal, grip berlapis dan pommel; **996 vertices / 332 triangles**.
- Greatsword: siluet lebih panjang/lebar, grip panjang dan guard besar; **1284 / 428**.
- Battle Axe: swept beveled head, shaft dan collar; **876 / 292**.
- Satu MeshRenderer senjata visible, empat material submesh; steel/iron/leather/brass URP Lit shared. Sepuluh material baru termasuk lima salinan material karakter dan ribbon material.
- `HumanoidPolish`: elbow/knee/chest/wrist bind-relative, bob lebih kecil, recovery style baru SmoothStep; primary anchor ditempatkan ke telapak dan curl jari dibatasi. Tidak ada root motion, foot IK atau secondary-hand IK.
- `WeaponVisualPolish`: satu ribbon 25 titik dan delapan spark slot reusable; tidak ada collider/damage authority. Impact mengikuti `OnAttackStarted`; spark mengikuti `OnHitConfirmed` setelah damage positif dan pemeriksaan generation/alive. Dedup tetap milik combat. Reset/death/disable/travel membersihkan efek.
- `CombatFeedback` menekan ground arc lama ketika polish aktif. Flash existing dipertahankan.
- Satu penambahan cosmetic notification di `PlayerCombat`; formula, timing, range, arc, cooldown, LOS/dedup, lock, parry/Counter/dodge tidak diubah.

## Evidence sementara

Direktori evidence: `C:\Users\acer\AppData\Local\Temp\opencode\`.

| Run | Exit aktual | Hasil |
| --- | --- | --- |
| `hollow-visual-polish-first.log` | 0 | Marker polish + styles/Quaternius/animation/Core/Puzzle/Stage1–5/RPG/Memory; close-up menunjukkan artefak balok dan grip belum rapi |
| `hollow-visual-polish-second.log` | 0 | Legacy suppression assertions lulus; artefak balok masih terlihat, investigasi renderer dilanjutkan |
| `hollow-visual-polish-diagnostic.log` | 0 | Isolated capture + renderer dump mengidentifikasi ParryGuard |
| `hollow-visual-polish-final.log` | 0 | Seluruh marker integrasi + polish lulus; empat campaign/16 actual handoffs; 31 final PNG |
| `hollow-visual-polish-phase01.log` | 0 | SetupPlayModeCheck: HOLLOW_VALIDATION_OK / HOLLOW_PLAYMODE_OK |
| `hollow-visual-polish-phase02.log` | 0 | PlayerMovementChecks: HOLLOW_PHASE2_CHECKS_OK |
| `hollow-visual-polish-phase03.log` | 0 | DungeonPrototypeChecks: HOLLOW_DUNGEON_CHECKS_OK |
| `hollow-visual-polish-phase04.log` | 0 | CombatChecks: HOLLOW_COMBAT_CHECKS_OK |
| `hollow-visual-polish-phase05.log` | 0 | EnemyParryChecks: HOLLOW_ENEMY_PARRY_CHECKS_OK |

Kelima regresi dijalankan berurutan setelah final graphics, masing-masing proses selesai dengan exit aktual0. Pencarian log tidak menemukan exception/error CS/warning CS/CHECKS_FAILED. Semua mencatat startup licensing; Phase02/05 juga Curl42 teardown. Source dibekukan selama keenam proses validasi final.

Capture `polish-{Sword,Greatsword,BattleAxe}-{pose}.png` berasal dari Camera.Render di actual Stage01; grip menggunakan temporary close-up camera. Capture ini bukan human visual approval. Checker memakai target fixture dan reposition; bukan rekaman human campaign playthrough.

Final integrated mencatat `HOLLOW_WEAPON_VISUAL_POLISH_CHECKS_OK`, `HOLLOW_WEAPON_STYLES_CHECKS_OK`, `HOLLOW_QUATERNIUS_CHECKS_OK`, `HOLLOW_ANIMATION_CHECKS_OK`, `HOLLOW_CORE_ACCEPTANCE_CHECKS_OK`, `HOLLOW_PUZZLE_POLISH_CHECKS_OK`, `HOLLOW_STAGE01_CHECKS_OK` sampai `HOLLOW_STAGE05_CHECKS_OK`, `HOLLOW_RPG_CHECKS_OK` dan `HOLLOW_MEMORY_CHECKS_OK`. Tidak ditemukan C# warning/error/exception pada final log. Startup licensing `Access token is unavailable; failed to update`, D3D12 info-queue query `0x80004002`, dan `Curl error 42: Callback aborted` saat teardown tetap tercatat; proses selesai exit0. Tidak menyebut log bebas semua error infrastruktur.

31 PNG final: Sword idle/grip/parry + basic/heavy impact/grip/followthrough (9); Greatsword dan BattleAxe masing-masing menambah basic/heavy anticipation (11 per style). `polish-Sword-isolated-grip.png` adalah evidence diagnostic lama (balok masih ada), bukan final. Capture lain ditimpa setiap graphics run; logs semua run dipertahankan.

Inspeksi capture final: balok idle hilang; Sword/Greatsword/Axe dan ribbon/spark terlihat pada dungeon aktual. Close-up masih memperlihatkan genggaman tidak rapat, tangan sekunder terbuka, dan deformasi/clipping bahu pada pose tinggi. ParryGuard sengaja masih berupa balok cue lama selama parry/recovery, bukan attached shield; perbaikan ini menyelesaikan visibility idle, bukan redesign feedback parry. Belum ada persetujuan kualitas artistik/gerakan real-time.

## Batas kualitas dan checklist manual

- [ ] Nilai Sword idle/attack, Greatsword anticipation/impact/recovery, Axe diagonal/spin dari kamera gameplay dan close-up.
- [ ] Periksa primary grip seluruh pose, clipping jari/guard/pakaian, foot sliding dan death/parry/dodge. Curl procedural masih approximation; thumb belum dikalibrasi.
- [ ] Greatsword memakai primary hand stabil; tangan sekunder belum memegang grip. Tidak ada klaim two-hand animation selesai.
- [ ] Periksa kontras karakter/steel terhadap dungeon di Stage1–5 dan readability telegraph boss tanpa mengubah fairness.
- [ ] Uji physical DS4 USB/Bluetooth, pause/equip/Counter/restart/travel; input virtual bukan evidence perangkat fisik.
- [ ] Profiling Windows build pada RTX4050/16GB, 1080p target60FPS; frame time, GC, draw calls dan peak memory aktual belum diukur.
- [ ] Human run ke kedua ending dan persetujuan visual pengguna.

Demo grant Greatsword/Axe tetap menu Editor Play Mode Phase12B.2, belum runtime pickup Windows. Pengembangan Phase12C memerlukan persetujuan eksplisit setelah review hasil fase ini.

## Temuan visual dan perbaikan

Balok horizontal di depan pinggang ternyata **`Ethan/ParryGuard`**, bukan RustySword. Run diagnostic mencatat renderer path/bounds dan capture isolated yang masih menunjukkan balok. Indikator legacy ini sekarang tampil selama state Parrying saja ketika presentation aktif; feedback warna success/failure existing tetap tersedia selama recovery. Disable polish mengembalikan visibility legacy. Tidak menghapus objek scene atau mengubah ParrySystem/window/arc/cooldown. Tes baru memeriksa idle hidden, parry visible, reset hidden dan restoration saat disable.

Pemanggilan rig Apply berulang juga merestorasi additive joint/chest sebelum world-space upper limbs dihitung, untuk mencegah drift antar pemanggilan. Pemeriksaan pose berulang, pause VFX, miss tanpa spark dan cancellation melengkapi frame-impact/dedup/death/travel checks.

## Manifes file

Perbandingan SHA256 terhadap baseline sebelum fase (`phase12b3-baseline-hashes.json`) menemukan hanya enam file existing Assets/_Project berubah dan36 file baru termasuk metas; tidak ada file existing dihapus, scene/data style/item/original material atau `.meta` existing berubah. Manifes SHA256 file changed/new disimpan sebagai `phase12b3-final-changes.json` di evidence directory:

```text
Assets/_Project/Editor/Stage01Checks.cs
Assets/_Project/Prefabs/Player/Ethan.prefab
Assets/_Project/Scripts/Combat/CombatFeedback.cs
Assets/_Project/Scripts/Player/EthanVisualAnimator.cs
Assets/_Project/Scripts/Player/PlayerCombat.cs
Assets/_Project/Scripts/Player/QuaterniusPresentation.cs
```

File baru (setiap `.cs`, `.asset`, `.mat` di bawah disertai `.meta` baru):

```text
Assets/_Project/Editor/WeaponVisualPolishChecks.cs
Assets/_Project/Editor/WeaponVisualPolishSetup.cs
Assets/_Project/Scripts/Player/HumanoidPolish.cs
Assets/_Project/Scripts/Player/WeaponVisualPolish.cs
Assets/_Project/Art/Weapons.meta
Assets/_Project/Art/Weapons/ProceduralPolish.meta
Assets/_Project/Art/Weapons/ProceduralPolish/Sword.asset
Assets/_Project/Art/Weapons/ProceduralPolish/Greatsword.asset
Assets/_Project/Art/Weapons/ProceduralPolish/BattleAxe.asset
Assets/_Project/Art/Weapons/ProceduralPolish/WeatheredSteel.mat
Assets/_Project/Art/Weapons/ProceduralPolish/DarkIron.mat
Assets/_Project/Art/Weapons/ProceduralPolish/WarmLeather.mat
Assets/_Project/Art/Weapons/ProceduralPolish/MutedBrass.mat
Assets/_Project/Art/Weapons/ProceduralPolish/SwingRibbon.mat
Assets/_Project/Art/Weapons/ProceduralPolish/Ethan_Eyes.mat
Assets/_Project/Art/Weapons/ProceduralPolish/Ethan_Hair.mat
Assets/_Project/Art/Weapons/ProceduralPolish/Ethan_Hands.mat
Assets/_Project/Art/Weapons/ProceduralPolish/Ethan_Ranger.mat
Assets/_Project/Art/Weapons/ProceduralPolish/Ethan_Skin.mat
```

Dokumentasi fase: file ini (baru), `DEVELOPMENT_PROGRESS.md`, `.planning/STATE.md`, `Docs/EXPO_PRESENTATION_ROADMAP.md`. Proyek bukan Git repository; tidak ada commit/push.

## Reproduksi validasi

Jalankan satu proses Unity pada satu waktu, tutup Editor proyek lebih dahulu. Tidak memakai `-quit` karena checker memanggil Exit sendiri:

```powershell
$p=Start-Process -FilePath 'D:\Folder Installs Unity\6000.6.4f1\Editor\Unity.exe' -ArgumentList '-batchmode -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.WeaponVisualPolishChecks.RunWithGraphics -logFile "C:\Users\acer\AppData\Local\Temp\opencode\hollow-visual-polish-recheck.log"' -Wait -PassThru
$p.ExitCode
```

Entry graphics mengintegrasikan WeaponStylesChecks → Quaternius/Animation/PuzzlePolish/Core/Stage1–5/RPG/Memory. Lima entry regresi terpisah memakai `-nographics` dengan `TheHollowBelow.Editor.{SetupPlayModeCheck,PlayerMovementChecks,DungeonPrototypeChecks,CombatChecks,EnemyParryChecks}.Run` dan log unik masing-masing. Marker fokus: `HOLLOW_WEAPON_VISUAL_POLISH_CHECKS_OK`.

## Cara review di Editor

1. Buka `Assets/_Project/Scenes/Stage01_ForsakenGate.unity`, Play dan fokus Game view.
2. Sword default dapat langsung dicoba. Untuk style demo gunakan **Tools → The Hollow Below → Weapon Styles → Grant Demo Weapons (Play Mode)**, lalu inventory Tab/touchpad dan equip item yang diinginkan.
3. Coba basic/heavy, F/L1 parry, dodge, Counter setelah unlock/energy, pause/equip, respawn dan Restart. Restart Stage1 menghapus demo grants sesuai snapshot baseline.
4. Amati actual dungeon camera terlebih dahulu; close-up hanya untuk inspeksi grip dan mesh. Ground ribbon kosmetik lebih kecil daripada damage range; bukan indikator batas hit.

## Rekomendasi setelah fase ini

- **Critical:** review visual pengguna dan konfirmasi apakah keterbatasan grip procedural dapat diterima sebelum menyebut presentasi selesai secara artistik.
- **Important:** human boss fairness, controller fisik dan profiling perangkat Expo; secondary-hand Greatsword sebaiknya memakai IK/clip yang benar jika polish lanjutan disetujui.
- **Optional:** aset senjata/clip berlisensi yang lebih baik setelah sumber tersedia. Jangan menambah library atau mengganti rig secara otomatis.
- **Fase berikutnya yang direkomendasikan:** Phase12C cinematic ringan sesuai roadmap, hanya setelah persetujuan eksplisit; belum dimulai.
