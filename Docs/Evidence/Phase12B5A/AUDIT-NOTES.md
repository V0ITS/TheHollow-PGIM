# Phase12B.5A — audit berjalan

## Preservasi
- Baseline 545 file Assets/Packages/ProjectSettings/evidence12B5; setelah restart seluruh hash cocok.
- Manifes final12B5:20 file,0 mismatch. Empat existing files berubah pada milestone itu: Ethan.prefab, EthanVisualAnimator.cs, QuaterniusPresentation.cs, Stage01Checks.cs. Tidak ada PlayerCombat/PlayerController/style asset dalam perubahan tersebut.
- Proyek utama terbuka di Unity Editor milik pengguna saat resume26Oktober; audit dilakukan pada salinan `D:/HollowAudit12B5A/UnityAudit`.
- Gameplay root/CharacterController, kecepatan4.5/akselerasi24, independent aim dan combat clocks tetap baseline.
- Bone writers: HumanoidAnimation manual Playables; QuaterniusPresentation gated fallback; HumanoidPolish hanya dipanggil fallback; EthanVisualAnimator menggerakkan proxy Body/limbs dan meminta adapter. Kevin SpineProxy tidak diimpor ke proyek game.

## Kevin2.0.2 — isi aktual
-233 asset records,52 folder pathname.102 FBX total:94 animation FBX,2 character-model FBX,6 weapon FBX.48 controllers,48 overrideControllers,9 masks,16 prefabs,3 materials,1 shader,1 script,1 demo scene,1 texture,1 URL,1 PDF,1 ZIP.
-94 animation files termasuk male/female serta RM, bukan94 aksi unik.
-Masing-masing gender: Idle01; CombatIdle01/1H01/2H01/Polearm01; CombatDamage01; Death01; Attack1H01_L/R; Attack2H01; AttackPolearm01; AttackShield01; Run01 delapan arah; StrafeRun01 enam arah;14 locomotion RM; ObjectGripShoulder01/02_L/R; WeaponHold2H01/Polearm01. Shared HandsClosed01/ObjectGripHands01.
-ZIP memiliki dua Blender2.79 binary; parsing block AC menemukan49 actions tiap file, termasuk bind T-pose, dua shared hand poses dan46 gender-specific actions. Tidak ada walk/dodge/parry/interaction tersembunyi di daftar actions.
-PDF mencantumkan contoh ParryPolearm/CombatEnter2H dalam penjelasan keluarga paid; keduanya tidak ada dalam inventory FREE.
-Controller demo 2H memiliki empat attack states dengan GUID clip yang sama. Tidak dapat dijadikan bukti empat serangan berbeda.
-FBX unitypackage memakai FBX7300, loose FBX7700;96 FBX animation/model tidak identik byte. Audit memilih package FBX+metadata original secara konsisten, tidak mencampur importer dan loose source secara diam-diam.
-Metadata memakai Human(animationType3), copy source Avatar(avatarSetup2), full-body mask. Source model/masks tersedia pada isolated audit. SpineProxy demo adalah LateUpdate bone writer untuk layer mixing; bukan kebutuhan otomatis untuk full-body retarget Ethan.

## Lisensi
-PDF lokal: Standard Asset Store EULA; royalty-free, commercial allowed, resale prohibited, attribution not required.
-Halaman resmi product165785: Standard Unity Asset Store EULA, Extension Asset,2.0.2. HTML sumber/eula/publisher disimpan di direktori evidence ini.
-Gunakan terintegrasi ke game, jangan mendistribusikan source asset sebagai paket standalone. Ketentuan seat Extension Asset tetap berlaku; tidak mengubahnya menjadi CC0.
-Quaternius UAL1/2 tetap memakai salinan lisensi CC0 lokal yang sudah diverifikasi12B5.

## Status
Unity source/retarget audit selesai exit0,180 valid clips/74 previews. Delapan directional Kevin dipilih dan diintegrasi; locomotion run2 serta integrated graphics exit0. Laporan aktif `Docs/PHASE12B5A_COMBINED_ANIMATION_INTEGRATION.md`. Preview statis tidak menggantikan human Play Mode acceptance.
