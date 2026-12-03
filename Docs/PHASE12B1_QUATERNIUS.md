# Phase12B.1 — Integrasi Quaternius Ethan Cole

**Status: integrasi dan validasi otomatis selesai. Integrated + lima regresi + graphics capture masing-masing exit0. Human visual acceptance pending. STOP sebelum Phase12C.**

## Baseline dan sumber aktual

Unity6000.6.4f1, URP17.6.0, Input System1.20.0. Phase12B final integrated dan lima regresi exit0, HOLLOW_ANIMATION_CHECKS_OK; bukan proses masih berjalan. Proses `unity.exe serve` yang ditemukan berasal dari Unity Hub, bukan Editor validator proyek.

Dua direktori telah diperiksa rekursif menggunakan LiteralPath:
- `D:\Universal Base Characters[Standard]`
- `D:\Modular Character Outfits - Fantasy[Standard]`

Keduanya menyediakan `License_Standard.txt`: **CC0 1.0 Universal**, models by Quaternius. Lisensi disalin sebagai License_Base.txt dan License_Outfit.txt. File source eksternal tidak diubah. Standard merupakan subset, bukan semua karakter pada gambar promosi. Tidak ada `.blend` atau animation clips dalam pilihan yang tersedia. FBX Unity serta glTF/bin tersedia, dengan texture basecolor/normal/roughness/ORM. Hanya export FBX Unity yang diimpor; tidak menambahkan package importer.

## Pilihan dan asset paths

Folder: `Assets/_Project/Art/Characters/Ethan/Quaternius/`.

| Source | Unity filename / penggunaan |
| --- | --- |
| Base Characters/Unity/Superhero_Male_FullBody.fbx | BaseMale.fbx — sumber kepala, mata, alis saja |
| Exports/FBX (Unity)/Outfits/Male_Ranger.fbx | MaleRanger.fbx — skeleton utama, torso, arms, bracers, belts, legs, boots |
| Hairstyles/Rigged to Head Bone/FBX (Unity)/Hair_SimpleParted.fbx | Hair.fbx — rambut pendek, skinned ke Head |
| T_Superhero_Male_Dark.png | Skin.png |
| T_Eye_Brown.png | Eyes.png |
| T_Hair_1_BaseColor.png | Hair.png |
| T_Ranger_BaseColor.png | Ranger.png |
| T_Regular_Male_Dark_BaseColor.png | Hands.png |

Hood dan pauldron tetap di source FBX namun nonaktif pada instance Ethan. Ranger dipilih untuk boots/belt dan pakaian adventurer; bukan armor knight. Lima material URP/Lit bertekstur, tint pakaian gelap dan rambut coklat, smoothness0.18; textures max1024/mipmap. Normal/ORM tidak diimpor pada pass ini. Tidak menyalin texture duplikat glTF, outfit perempuan atau seluruh catalog.

## Kompatibilitas dan mesh kepala

README outfit menyatakan hanya kepala base yang diperlukan; memakai full body menyebabkan clipping. Base Standard yang tersedia adalah Superhero, sementara outfit memakai proporsi Regular. Nama joint sama tetapi upperarm/thigh berbeda. **Tidak memaksa outfit ke skeleton Superhero.** Outfit mempertahankan skeleton/bind poses aslinya.

Mesh `HeadNeckOnly.asset` adalah salinan derived dari mesh base, hanya triangles yang seluruh vertex berada di kepala/leher dan hanya dipengaruhi Head/neck_01. Mata/alis/hair menggunakan remap nama tulang ke skeleton Ranger. Generator memeriksa posisi/rotasi bind semua bones dengan nonzero weight pada retained triangles sebelum menyimpan prefab; tolerance0.002m/0.2degree. Rig base dan outfit memiliki Avatar Humanoid valid dalam actual Unity. Hair sendiri Generic, kemudian memakai skeleton utama. Mesh head masih menyimpan vertex tak terpakai dari source; tidak ada runtime mesh editing.

Percobaan ekstraksi tinggi saja ditolak (`hollow-quaternius-integrate.log`,exit1) karena vertex bahu masih dipengaruhi clavicle_r yang berbeda. Filter bone diperketat; `hollow-quaternius-integrate-second.log`exit0/HOLLOW_QUATERNIUS_SETUP_OK. Derived `HeadOnly.asset` dari percobaan gagal tetap disimpan sebagai evidence tidak terpakai; tidak digunakan Ethan.

## Integrasi dan animasi

Ethan gameplay root dan seluruh komponen authoritative tetap. `VisualRoot/Body` Phase12B tetap lengkap sebagai fallback. `VisualRoot/QuaterniusEthan` baru berisi skinned outfit/head/hair dan pedang dari salinan placeholder Phase12B, di `hand_r/QuaterniusWeaponAnchor`.

`EthanVisualAnimator` masih memiliki seluruh state, displacement-based walk, attack impact callback serta recovery. Adapter `QuaterniusPresentation` membaca pose proxy Phase12B dan mengaplikasikan rotasi relatif kalibrasi bind ke upperarms/thighs skeleton. T-pose arms diturunkan dengan kalibrasi, model diputar180° agar +Z mengikuti gameplay facing. Animator menyimpan Avatar Humanoid valid tetapi disabled, tanpa root motion/controller. Tidak ada clip yang diklaim tersedia.

Idle breathing, Walk leg/arm swing, Basic/Wide/Counter impact-followthrough, Dodge crouch, Parry active/recovery, Hit recoil, Death tumble dan Interaction gesture menggunakan prosedural Phase12B yang diadaptasi. Ini **genuine skinned humanoid dengan procedural animation fallback**, bukan retargeted mocap/clip set. Elbow/knee articulation dan finger grip belum dilengkapi; tangan masih terbuka, bukan animasi genggaman. Semua state bergerak/berpose melalui sistem existing, bukan diam-diam diganti model statis.

Callback damage tetap sinkron sebelum OnAttackStarted; adapter dipanggil langsung setelah pose Phase12B diterapkan. Tidak mengubah damage/cooldown/LOS/dedup, dodge displacement/iframe, parry/Counter, input, equipment, camera atau scene travel. Tidak ada animation events yang memberi damage.

Renderer fallback Phase12B disembunyikan saat skinned aktif; pedang fallback juga tersembunyi sehingga hanya satu sword tampak. Disable adapter mengembalikan modular Body. Disable EthanVisualAnimator/missing Phase12B anchor tetap memakai legacy fallback existing. Skinned model/sword/empat joint yang hilang memicu fallback modular. Fallback belum mendeteksi semua kasus shader atau mesh corruption.

## Keamanan dan performa

Prefab Ethan diedit additive memakai LoadPrefabContents/SaveAsPrefabAsset, GUID diperiksa. Scene tidak ditulis ulang; stage instances mewarisi prefab. Existing metas, puzzle clue roots, journal, boss, AI dan overrides dipertahankan. QuaterniusSetup.Run berhenti jika adapter sudah ada, rerun byte-preservation diuji. Import model/avatar lewat Audit merupakan langkah import eksplisit, bukan bagian rerun gameplay generator.

Model Ranger lebih detail dari cube fallback, terutama boots/bracers; bukan klaim optimasi FPS. Renderer skinned banyak bagian, texture/material shared; tidak ada mesh allocation per-frame. CombatFeedback masih melakukan material flash existing. Profiling Expo dan culling/LOD merupakan pekerjaan review setelah playtest, bukan klaim sudah selesai.

## Rendering dan evidence

Actual Unity graphics batch (tanpa nographics) berhasil membuat capture `C:\Users\acer\AppData\Local\Temp\opencode\quaternius-preview.png`, marker QUATERNIUS_RENDER_CAPTURED/exit0. Capture pertama menemukan arms calibration terbalik; correction diterapkan dan capture ulang menunjukkan pose berdiri dengan lengan turun, model/head/hair/outfit/pedang ter-render. Preview lighting gelap; tidak menganggap ini approval kualitas visual atau bukti keterbacaan semua dungeon.

Audit: `hollow-quaternius-audit.log`exit0, BaseMale/MaleRanger avatar=True; Hair avatar=False (Generic memang tidak mengklaim Humanoid). Integrasi failure dan koreksi disimpan. Hasil runtime/regression final tersedia pada tabel berikut.

Run `hollow-quaternius-final.log`exit1 sebelum gameplay: byte-preservation mendeteksi AnimationChecks.cs berubah karena assertion tambahan diedit agent saat suite mengambil snapshot. Ini kesalahan proses validasi, bukan bukti regression gameplay. Rerun `hollow-quaternius-final-second.log` dijalankan dengan kode dibekukan, diikuti lima regresi terpisah dan graphics capture baru.

### Hasil final aktual

Semua log di `C:\Users\acer\AppData\Local\Temp\opencode\`:

| Method | Log | Exit | Marker |
| --- | --- | ---: | --- |
| QuaterniusChecks.Run | hollow-quaternius-final-second.log | 0 | HOLLOW_QUATERNIUS_CHECKS_OK, HOLLOW_ANIMATION_CHECKS_OK, HOLLOW_CORE_ACCEPTANCE_CHECKS_OK, HOLLOW_PUZZLE_POLISH_CHECKS_OK, HOLLOW_STAGE01_CHECKS_OK sampai HOLLOW_STAGE05_CHECKS_OK, HOLLOW_RPG_CHECKS_OK, HOLLOW_MEMORY_CHECKS_OK |
| SetupPlayModeCheck.Run | hollow-quaternius-phase01.log | 0 | HOLLOW_VALIDATION_OK, HOLLOW_PLAYMODE_OK |
| PlayerMovementChecks.Run | hollow-quaternius-phase02.log | 0 | HOLLOW_PHASE2_CHECKS_OK |
| DungeonPrototypeChecks.Run | hollow-quaternius-phase03.log | 0 | HOLLOW_DUNGEON_CHECKS_OK |
| CombatChecks.Run | hollow-quaternius-phase04.log | 0 | HOLLOW_COMBAT_CHECKS_OK |
| EnemyParryChecks.Run | hollow-quaternius-phase05.log | 0 | HOLLOW_ENEMY_PARRY_CHECKS_OK |
| QuaterniusChecks.Render (graphics enabled) | hollow-quaternius-render-final.log | 0 | QUATERNIUS_RENDER_CAPTURED |

Integrated mencakup rig/material/bone references, hand anchor, modular fallback disable/reenable, absence of duplicate bodies, rerun byte-preservation, serta assertion skeletal strike berubah langsung pada pemanggilan damage. Existing AnimationChecks mencakup timing/hit dedup, dodge collision, parry success/recovery, pause, death/respawn, interaction dan legacy fallback. Campaign keyboard→Seal dan virtual DS4→Release mencatat275 EXP dan empat handoff exact; bukan human full combat playthrough. Hierarchy/rig juga diverifikasi saat arrival campaign.

Tujuh log final dipindai: tidak ditemukan exception/error/warning C#; pesan licensing access-token startup tetap ada. Semua evidence gagal/berhasil dipertahankan. Render final diperiksa: mesh/head/hair/outfit tampak utuh dan lengan turun, tetapi warna tampil sangat seragam pada preview. Material memiliki texture assignments; appearance material/lighting dalam scene, skin/outfit contrast dan tangan terbuka pada grip masih perlu pemeriksaan Play Mode. Capture bukan human art approval dan tidak membuktikan clipping-free pada semua pose.

## Manual Play Mode checklist

- Stage1–5: scale sekitar1.8m terhadap pintu/enemy, facing, foot contact, tidak ada duplikat body/sword.
- Kepala/leher di collar: cek gap/clipping dari depan/samping dan isometric pada idle/attack/death; hair/eyes alignment.
- Shader/skin tone dan visibility pada dungeon gelap, camera existing tanpa perubahan global lighting.
- Walk/dodge/parry/basic/wide/Counter: shoulder deformation, boots/legs, rigid elbow limitations, sword grip/orientation dan clipping.
- Attack impact vs HP damage dengan slow-motion capture; parry high/low guard sesuai window.
- Hit/death/respawn/checkpoint/restart/travel, equipment Guardian serta semua puzzle/journal.
- Disable adapter untuk modular fallback; disable Phase12B animator untuk legacy fallback.
- Keyboard/mouse, DS4 fisik, Windows executable, CPU/GPU/GC di hardware Expo. Belum diverifikasi.

## File kode

Baru: Scripts/Player/QuaterniusPresentation.cs, Editor/QuaterniusSetup.cs, Editor/QuaterniusChecks.cs. Perubahan kecil: EthanVisualAnimator callback adapter, AnimationChecks skinned checks, Stage01Checks marker. Semua gameplay-authoritative combat/input/RPG/stage scripts tidak diubah pada Phase12B.1.

**Stop setelah Phase12B.1. Phase12C menunggu persetujuan eksplisit.**
