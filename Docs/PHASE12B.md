# Phase12B — Ethan Cole: karakter stylized dan animasi combat

**Status: implementasi selesai; final integrated dan lima regresi terpisah lulus actual Unity, enam proses exit0. Human visual acceptance pending. STOP sebelum Phase12C; tunggu persetujuan eksplisit.**

## Audit aktual dan pemilihan strategi

Docs Phase12A, puzzle/world, progress/state, prefab Ethan, generator movement/combat/stage, input actions, PlayerController/Combat, Health/Parry/Feedback, StageInteraction dan equipment diperiksa. Prefab Ethan berisi Torso, Head, dua Arm/Leg dan ForwardMarker primitive; combat/stage menambahkan sword serta gameplay components lewat scene overrides. Tidak ditemukan FBX/Blend/GLTF, clip `.anim`, controller, rig/Avatar atau SkinnedMeshRenderer; `Assets/ThirdParty` kosong. Screenshot referensi bukan file model atau lisensi.

Urutan evaluasi: A rig existing tidak tersedia; B file external dan lisensi approved tidak tersedia; **C dipilih: modular humanoid transform-animated**. Tidak ada download/import/claim lisensi baru. Ini fallback block-stylized yang fungsional, **bukan setara karakter rigged profesional**. Model external rigged, skin weights, retargeted clips dan art polish masih membutuhkan aset serta persetujuan terpisah.

## Visual dan hierarchy

Gameplay root Ethan, CharacterController (1.8m), facing, camera target dan attack origin tetap. Tambahan `EthanVisualAnimator` hanya mengubah anak visual:

```text
Ethan (existing gameplay/input/RPG/collision)
  Torso / Head / Arm / Leg / ForwardMarker / RustySword... (legacy fallback retained)
  VisualRoot
    Body
      Jacket / Hem / Belt / Buckle / Satchel / DiagonalStrap
      Neck / Face / Hair / HairBack / Nose / Brows
      LeftArm / RightArm
        Sleeve / Cuff / Hand
        WeaponAnchor (right only)
          Grip / Guard / Blade
      LeftLeg / RightLeg
        Trousers / Boot / BootCuff
```

Proporsi sekitar1.9m, kepala lebih kecil dari placeholder, bahu dan pinggang terpisah, pakaian praktis arang, strap/satchel coklat, boots gelap, rambut pendek dan wajah sederhana. Tidak menambahkan armor knight, cape atau cloth. Geometri memakai shared built-in cubes; detail kulit adalah bentuk/warna, bukan tekstur worn profesional. Dua material URP baru (cloth/leather), tiga existing (skin/boots/iron), total5 shared material. Tidak ada runtime mesh generation, allocation per-frame pada controller, lampu/dependency baru atau perubahan kamera. Banyak bagian tetap renderer terpisah; biaya render/feedback harus diprofil di hardware Expo, tidak ada klaim FPS.

Legacy assets/hierarchy tidak dihapus atau direparent; renderer dikenal disembunyikan saat runtime ketika hierarchy baru valid. Disable animator atau kehilangan joint/weapon anchor mengembalikan renderer legacy dan menonaktifkan seluruh visual baru. Mengaktifkan controller lagi memulihkan hierarchy baru. Fallback ini melindungi hierarchy yang hilang, bukan mendeteksi semua kemungkinan masalah shader/material. Edit Mode masih menyimpan legacy renderer; preview definitif gunakan Play Mode karena suppression legacy berjalan saat runtime.

## State dan authority

| State | Implementasi |
| --- | --- |
| Idle | Breathing bob kecil pada Body |
| Walk | Ayunan kaki/tangan berdasarkan displacement horizontal aktual, bukan hanya stick intent; teleport besar tidak memicu walk |
| Basic Attack | Pose impact langsung dan sweep/recovery singkat mengikuti `ActionRemaining / AttackDuration` |
| Wide Slash / Echo Counter | Sweep bahu/torso lebih lebar, berbagi event special existing |
| Dodge | Crouch/lean dan split legs selama CombatState.Dodging; displacement hanya CharacterController |
| Parry | Guard tinggi hanya saat `ParrySystem.IsActive`; guard turun saat recovery setelah success atau expiry |
| Hit | Recoil singkat ketika health damage; aksi combat aktif mendapat prioritas agar hit tidak menyembunyikan impact |
| Death | Pose tumbang mengalahkan state lain; reset dari OnCombatReset saat respawn/restart |
| Interaction | Gesture tangan kiri dari event sesudah interaksi existing berhasil dipanggil; tanpa action lock baru |

Tidak ada Animator/root motion; semua animasi lokal di bawah VisualRoot. Pause membekukan pose dan waktu scaled; controller tidak mengubah input atau menyerang dari event visual. CombatFeedback tetap menjadi satu-satunya penulis material flash/swing line.

## Sinkronisasi combat

Audit membuktikan `ExecuteAttack` melakukan damage sinkron sebelum `OnAttackStarted`. Urutan itu dipertahankan. Handler visual menetapkan pose impact **langsung di callback dalam frame yang sama**, lalu LateUpdate melanjutkan follow-through/recovery sesuai timer combat. Tidak ada visible windup terlambat, pending hit, clip event damage atau perubahan balance. Marker ImpactFrame menguji frame damage sama dengan frame visual.

`PlayerCombat` hanya menambah dua getter read-only `ActionRemaining`, `AttackDuration`. Validasi, cooldown basic0.5/special4, multiplier1.8, attack lock0.25, dodge3m/0.25/iframe0.2, parry window0.2/recovery0.25, range/arc/LOS/Health dedup tidak diubah. Visual sword tidak berskala mengikuti attack range; existing ground arc tetap menggambarkan area gameplay. Animasi bukan simulasi kontak blade terhadap setiap target.

Satu placeholder sword mengikuti WeaponAnchor tangan kanan; Rusty/Iron/Guardian memakai visual yang sama. Inventory, equipped bonus, Guardian+4, damage calculator, Echo unlock/energy tetap authoritative dan tidak membaca visual.

## Migrasi aman dan manifest

`EthanVisualSetup.Run` menambahkan hierarchy ke prefab existing dan ke PlayerController scene yang belum mewarisinya (misalnya detached diagnostic instances). Prefab GUID dan seluruh scene GUID diperiksa; saved scenes hanya ditulis jika membutuhkan tambahan. Marker component mencegah duplikasi/rerun overwrite. VisualRoot authored tak dikenal menyebabkan error alih-alih overwrite. Generator lama tidak dipaksa regenerate; puzzle clue roots, journal, optional readings, guard-return AI dan manual overrides tetap.

- Baru: `Scripts/Player/EthanVisualAnimator.cs`, `Editor/EthanVisualSetup.cs`, `Editor/AnimationChecks.cs` serta metas Unity.
- Runtime minimal: getter PlayerCombat; event StageInteraction sesudah interaksi.
- Tests: hook Stage01Checks; CoreAcceptance mengganti audit placeholder historis dengan no-root-motion dan hierarchy check saat Phase12B.
- Assets: Ethan.prefab additive, dua material EthanVisual, scene detached yang membutuhkan tambahan; GUID lama dipertahankan.
- Docs: laporan ini, DEVELOPMENT_PROGRESS, STATE dan Expo roadmap.

## Validasi otomatis

`AnimationChecks.Run` menjalankan migrasi, byte-preservation rerun seluruh Assets/_Project, lalu PuzzlePolish/Core/Stage01–05/RPG/Memory dan fixture animasi. Hierarchy juga diperiksa pada arrival campaign. Fixtures memverifikasi satu Ethan, tanpa collider visual/root motion, hand sword, idle/walk/facing, hit basic/wide same-frame dan exactly-once dengan dua collider, lock/root stationary, dodge collision/iframe, parry active/recovery/success/duplicate token, pause, hit/death/respawn, gesture interaksi, disable/reenable/missing-anchor fallback. Regression existing tetap menguji input keyboard/virtual DS4, equipment/Guardian/Counter, LOS, balance, travel, puzzle, enemy dan boss.

Evidence actual Unity6000.6.4f1 disimpan di `C:\Users\acer\AppData\Local\Temp\opencode\`. Batch memakai `-batchmode -nographics -projectPath "D:\the hollow" -executeMethod TheHollowBelow.Editor.AnimationChecks.Run -logFile ...`, tanpa `-quit` (checker exit sendiri).

Run awal `hollow-phase12b-first.log`: **exit0**, HOLLOW_ANIMATION_CHECKS_OK serta Stage01–05/RPG/Memory/CoreAcceptance/PuzzlePolish. Dua CORE_CAMPAIGN_PASS keyboard→Seal dan virtual DS4→Release dengan275 EXP. Migration rerun byte-preservation lulus. Tidak ada exception/error/warning C#; pesan licensing access-token startup dan Curl42 teardown sesudah marker tetap dicatat. Setelah run pertama, coverage ditambah untuk hierarchy pada actual campaign transfers dan successful-parry visual recovery; final integrated plus lima regresi terpisah **seluruhnya lulus**.

| Method | Log | Exit | Marker aktual |
| --- | --- | ---: | --- |
| AnimationChecks.Run | hollow-phase12b-final.log | 0 | HOLLOW_ANIMATION_CHECKS_OK, HOLLOW_ETHAN_VISUAL_SETUP_OK, HOLLOW_PUZZLE_POLISH_CHECKS_OK, HOLLOW_CORE_ACCEPTANCE_CHECKS_OK, HOLLOW_STAGE01_CHECKS_OK sampai HOLLOW_STAGE05_CHECKS_OK, HOLLOW_RPG_CHECKS_OK, HOLLOW_MEMORY_CHECKS_OK |
| SetupPlayModeCheck.Run | hollow-phase12b-phase01.log | 0 | HOLLOW_VALIDATION_OK, HOLLOW_PLAYMODE_OK |
| PlayerMovementChecks.Run | hollow-phase12b-phase02.log | 0 | HOLLOW_PHASE2_CHECKS_OK |
| DungeonPrototypeChecks.Run | hollow-phase12b-phase03.log | 0 | HOLLOW_DUNGEON_CHECKS_OK |
| CombatChecks.Run | hollow-phase12b-phase04.log | 0 | HOLLOW_COMBAT_CHECKS_OK |
| EnemyParryChecks.Run | hollow-phase12b-phase05.log | 0 | HOLLOW_ENEMY_PARRY_CHECKS_OK |

Final integrated memuat dua CORE_CAMPAIGN_PASS: Stage1→5→Seal dengan keyboard dan Stage1→5→Release dengan virtual DS4, masing-masing275 EXP/empat handoff exact. Campaign memakai positioning/damage fixtures, bukan human full playthrough. Semua enam log final dipindai: tidak ditemukan exception atau error/warning C#; licensing validation/access-token startup tetap tercatat. Curl42 terdapat pada run pertama, tidak ditemukan pada enam log final. Tidak mengklaim log bebas seluruh pesan error. Semua log dipertahankan.

Scene stages memakai prefab link existing sehingga mendapatkan VisualRoot dari perubahan prefab; tidak memerlukan penulisan ulang scene ketika sudah mewarisi component. Legacy sword scene overrides tetap ada dan disembunyikan hanya saat runtime. Byte-preservation menguji rerun sesudah migration awal, bukan mengklaim prefab tidak berubah pada migration pertama.

## Checklist human acceptance — belum dilakukan

1. Nilai Ethan sebagai laki-laki muda modern outsider, proporsi kepala/tangan/kaki, silhouette dan pakaian praktis, bukan knight. Tinjau depan/samping serta isometric.
2. Idle tidak melayang; walk dari keyboard/stick dan berhenti di wall tidak berjalan di tempat; kaki/boots tidak menembus lantai secara mengganggu.
3. Basic/Wide/Counter: impact langsung terasa responsif, sweep berbeda terbaca, recovery tidak terlihat seperti windup setelah HP musuh turun. Periksa dengan rekaman slow motion.
4. Dodge: pose mengikuti displacement/collision tanpa visual teleport; parry high guard terbaca tepat pada window, success/expiry turun guard.
5. Sword alignment pada idle, walk, attack, dodge, parry dan death; clipping tangan/badan dan silhouette harus diterima manusia.
6. Hit dan death jelas; respawn/checkpoint/restart memulihkan pose; coba death saat attack dan stage travel setelah memakai Guardian.
7. Semua lima stage: keterbacaan rambut/wajah/clothing pada lighting existing, camera obstruction, jarak/isometric zoom, resolusi960×600 hingga1920×1080.
8. Keyboard/mouse dan **DS4 fisik**: responsiveness/action overlap, pause/journal/potion/interaction tetap nyaman. Virtual device test bukan bukti hardware.
9. Profiler di **hardware Expo**: CPU/GPU frame time, renderers/draw calls, GC saat locomotion dan combat, build Windows. Tidak ada target FPS yang diklaim dari nographics.

## Batasan dan rekomendasi Phase12C

Fallback rigid modules belum memiliki elbow/knee deformation, IK, retargeting, facial animation, texture detail atau clip blending profesional. Kualitas visual/swing/weapon alignment memerlukan review manusia. Kamera existing tidak diubah. Model rigged dapat mengganti isi VisualRoot setelah aset dan lisensi approved, dengan authority gameplay yang sama dan regresi timing tetap.

Sebelum Phase12C: selesaikan checklist manusia, pilih refinement karakter berdasarkan hasilnya, lalu tetapkan scope presentasi/cinematic/audio yang disetujui. **Phase12C tidak dimulai otomatis.**
