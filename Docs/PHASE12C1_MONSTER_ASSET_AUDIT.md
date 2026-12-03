# Phase12C.1 — Monster Asset Audit, Selection & Integration Planning

**Status: audit dan perencanaan selesai, 26 Oktober2026. Final isolated Unity audit exit0; tidak ada import monster atau perubahan gameplay di proyek utama. STOP sebelum Phase12C.2.**

## 1. Lingkup dan metode

Audit sumber `D:/THEHOLLOWmonster` untuk THE HOLLOW BELOW, Unity6000.6.4f1 / URP17.6.0. Ini milestone **audit dan perencanaan**, bukan implementasi monster. Pengujian import/model dilakukan pada salinan di `D:/HollowMonsterAudit12C1/UnityAudit`. Bukti, skrip audit, ekstraksi paket, dan capture baru disimpan di D:.

Inventaris rekursif mencakup **1.334 file**, SHA-256 setiap original, **390 FBX,182 PNG,63 glTF,35 GLB,59 blend,72 OBJ,72 MTL,77 JSON,2 DOCX,1 unitypackage;0 ZIP**. DOCX dibaca sebagai kontainer ZIP tanpa mengubah original. Unitypackage diperiksa sebagai gzip/tar;654 pathname records mencakup26 folder. Seluruh299 FBX dalam paket **identik byte-for-byte** dengan loose Creatures FBX. Format alternatif98 glTF/GLB diperiksa struktur mesh/skin/animation secara langsung; `.blend` diinventaris, bukan dibuka/resave. OBJ tidak menyediakan skeletal animation. File listing lengkap beserta ukuran/hash tersedia dalam evidence, bukan hanya nama dari halaman pemasaran.

### Paket yang benar-benar tersedia

| Sumber lokal | Creator / lisensi lokal | Isi aktual | Implikasi |
|---|---|---|---|
| `Creatures_FBX/Creatures` | Daniel Gruginski; CC0 1.0 |407 file:299 FBX,80 PNG,26 JSON,README/license;26 creature +3 egg props | Model dan clip terpisah; Generic, bukan Humanoid |
| `Creatures_Unity.unitypackage` | Konten Creatures yang sama; kecocokan299 FBX terverifikasi |299 FBX,94 material,85 PNG,56 C#,33 prefab,28 asset,26 JSON,4 scene,2 shader,1 HLSL,26 folder | Jangan import paket utuh; editor setup auto-run dan runtime demo mengubah pose/root/FX |
| `Creatures_Godot/Creatures_Godot` | Daniel Gruginski; CC0 1.0 |521 file;29 GLB,39 scene,111 resources,34 GDScript,11 shader +2 include,82 PNG | Alternatif ekspor26 creature+3 egg; shader/GDScript/scene Godot tidak langsung kompatibel Unity |
| `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE` | Kay Lousberg; CC0 |107 file;32 FBX =4 character+2 animation libraries+13 equipment dalam dua export (`fbx` dan `fbx(unity)`);6 GLB,13 glTF/OBJ,12 PNG | FREE yang hadir hanya empat skeleton dan dua library animasi; senjata bukan bukti clip serangan |
| `Knight by @Quaternius-20261026T005218Z-1-001/Knight by @Quaternius` | Quaternius; `License.docx` CC0 |38 file;9 FBX/Blend/OBJ/MTL,2 DOCX |1 KnightCharacter +8 perlengkapan; attachment harus mengikuti rig Knight |
| `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters` | Quaternius; CC0 |260 file;50 model masing-masing dalam FBX/Blend/glTF/OBJ/MTL;8 PNG+1 JPG termasuk preview |16 Big,17 Blob,17 Flying; basename berulang antargrup, gunakan path lengkap |

Lisensi tercatat dalam `source-documents.json`: Creatures `LICENSE.txt`, KayKit `License.txt`, Knight `License.docx`, Ultimate Monsters `License.txt`. License Ultimate Monsters lokal salah judul “Ultimate Platformer Pack”; halaman resmi **https://quaternius.com/packs/ultimatemonsters.html** mengonfirmasi Ultimate Monsters50 model animated dan CC0 (salinan HTML disimpan). Ini menyelesaikan ambiguitas judul lokal tanpa mengasumsikan semua paket Quaternius sama. CC0 mengizinkan penggunaan/modifikasi/komersial; credit tidak wajib, tetap baik dicatat. README Creatures menyatakan generator Blender berbasis AI diarahkan/direview manusia; pernyataan provenance ini dipertahankan. Tidak ada pembelian/paid tier atau aset baru yang digunakan.

## 2. Sistem enemy existing — kontrak yang harus dipertahankan

Source utama: `Assets/_Project/Scripts/Enemies/{EnemyBrain,LastWarden,MagicProjectile}.cs`, `Scripts/Combat/{Health,IncomingHitResolver,StaggerSystem,EncounterFeedback}.cs`, progress Stage01–05, prefab serialized, dan actual scene YAML. Stage references diverifikasi dari scene, bukan hanya generator.

| Enemy existing | Instance campaign | AI / damage / timing | Collider dan navigation |
|---|---|---|---|
| Lost Skeleton |3 instance `LostSkeleton.prefab` di `Stage01_ForsakenGate.unity` |EnemyBrain kind0;40HP/12ATK/2DEF;windup.65s,recovery1s,speed2.5 |Capsule r.35/h1.6;Agent r.4/h1.8 |
| Mire Crawler |3 instance `MireCrawler.prefab` di `Stage02_DrownedHalls.unity` |EnemyBrain kind1;30HP/9ATK/1DEF;windup.5s,recovery1s,speed3.8;attack.25s,Agent.Move lunge8m/s,hit range1.3+.15 tolerance |Capsule r.35/h1.6;Agent r.4/h1.8;visual pendek tidak berarti collider pendek |
| Arcane Wisp |3 instance `ArcaneWisp.prefab` di `Stage03_ForgottenArchive.unity` |EnemyBrain kind2;25HP/8ATK/0DEF;windup.9s,recovery1s,speed2.5;reposition saat dekat;projectile unparryable |Capsule r.35/h1.6;Agent r.4/h1.8;floating visual tetap navigasi tanah |
| The Last Warden |Scene-owned `TheLastWarden`, Stage04_BrokenSanctum |LastWarden;240HP/2DEF;speed2.4;phase50%,transition1.5s |Capsule r.5/h2.4/centerY1.2;Agent r.45/h2.4 |
| The Unremembered |Scene-owned `TheUnremembered`, Stage05_HeartOfTheHollow |LastWarden;280HP/2DEF;speed2.4;phase50%,transition1.5s |Capsule r.5/h2.8/centerY1.4;Agent r.45/h2.8 |

Serialized agent default speed3.5 pada boss bukan effective speed: `ResetEncounter` memasang2.4. Root boss dua-duanya `(0,.05,34)`. Tidak ada prefab boss existing yang boleh diasumsikan dapat diedit sekali untuk kedua scene.

**FSM biasa:** Idle/Alert/Chase/Windup/Attack/Recovery/Staggered/Dead. Event `OnStateChanged`, `WindupDuration`, `StateRemaining` dapat dipakai observer visual. Direction terkunci saat windup. Skeleton menyerang pada masuk Attack (.12s state); Crawler melee selama lunge. Damage authoritative tetap `IncomingHitResolver`: satu token/hit, LOS, parry, invulnerability, defense; bukan collider senjata/animation event.

**Wisp:** `WispProjectile.prefab`/MagicProjectile memakai speed4,radius.18,lifetime5; spawn root+.9Y+.6forward. Cast animation harus mengikuti titik/waktu tersebut; jangan memindahkan origin ke tangan hanya demi model. Death/disable/reset membersihkan projectile milik actor.

**Boss strikes (power / windup / recovery phase1→2):**
- Warden: Guardian Slash16/.8/1.2→1; Sweeping Strike19/1.05/1.5→1.25; Heavy Judgment25/1.25/1.8→1.8. Slash/sweep parryable, Judgment tidak. Range2.4/2.8/3,arc90/160/65.
- Unremembered: Memory Strike18/.85/1.3→1.1; Hollow Sweep21/1.15/1.6→1.35; Forgotten Pulse25/1.5/1.9→1.7. Dua pertama parryable; Pulse360° range3.6 tidak. Range dua pertama2.4/3,arc90/190.
- Attack state tetap.12s; phase1 pattern0,1,2 dan phase2 0,1,0,2. `LastWarden` tidak memiliki EnemyBrain.OnStateChanged; observer membaca `State`, `StrikeIndex`, `CurrentStrike`, `StateRemaining`, `IsTransitioning`, `OnPhaseChanged`.

**Presentation existing:** tiga prefab regular memiliki primitive `Visual`, bukan animated skeletal enemy. `EncounterFeedback` meng-cache Renderers di Awake, flash `_BaseColor`, dan menulis `visual.localRotation` setiap LateUpdate (windup−25°,attack35°,stagger−40°,dead80°). Maka menambahkan Animator saja akan menghasilkan double pose/tilt; cache renderer juga harus diarahkan ke visual final sebelum Awake. `LastWarden.RefreshVisuals` menulis rotasi `weapon`−65°/+65°/dead85°, menyalakan rune phase2, dan menggambar telegraph. Jangan assign animated bone ke field weapon tanpa ownership gate; rune/telegraph harus tetap hidup dengan timing yang sama.

**Death/reset:** Health.OnDamaged→OnHealthChanged→OnDied; jangan replay damage dari clip. StaggerSystem duration1s; visual hit tidak boleh mengubah stun. EnemyBrain death membatalkan hit, mematikan agent dan seluruh child colliders, cleanup inactive3s; reset memakai instance yang sama, menyalakan collider, restore spawn/health/stagger. Boss corpse tetap ada, death menonaktifkan agent/collider; ResetEncounter restore state, phase1 dan invulnerability sampai engaged. Model baru tidak boleh membawa ragdoll/extra collider yang ikut ter-enable saat reset. Progress Stage01–03 reset hanya musuh hidup kecuali restart; Stage04–05 reset boss bila belum defeated. Stage05 juga cancel choice. EnemyExperienceReward/health references dan gate/puzzle/memory/reward/endings tetap pada actor existing.

## 3. Hasil rig, animasi, material dan complexity

### 3.1 Isi model dan animation families

- **Creatures Beasts21:** Bat,Bear,Chicken,Cow,Deer,Dragon,Eagle,Goat,Horse,Hydra,Leech,Mammoth,Ooze,Pig,Rat,Rhino,Sheep,Turtle,Warg,Wolf,ZombieWolf. **Insectoids5:** Broodmother,Centipede,Spider,Spiderling,Wasp. Props: SpiderEgg_Clutch,SpiderEgg_Hatched,SpiderEgg_Single. Masing-masing model `Models/<Name>.fbx`, animasi `Models/Anims/<Name>@<Action>.fbx`. Semua270 clip FBX terpisah ditemukan; model29 +clip270 =299 FBX. Daftar semua nama/action/durasi/loop/root/events per creature ada di [CREATURE_CLIP_METADATA.md](Evidence/Phase12C1/CREATURE_CLIP_METADATA.md).
- **KayKit:** Skeleton_Mage, Skeleton_Minion, Skeleton_Rogue, Skeleton_Warrior. `Rig_Medium_General.fbx`: Death_A,Death_A_Pose,Death_B,Death_B_Pose,Hit_A,Hit_B,Idle_A,Idle_B,Interact,PickUp,Spawn_Air,Spawn_Ground,T-Pose,Throw,Use_Item. `Rig_Medium_MovementBasic.fbx`: Jump_Full_Long,Jump_Full_Short,Jump_Idle,Jump_Land,Jump_Start,Running_A,Running_B,T-Pose,Walking_A,Walking_B,Walking_C. **Tidak ada melee, bow draw, crossbow fire, reload, block, atau magic cast.** Throw bukan melee/fire. Equipment13 jenis memiliki ekspor `fbx` dan `fbx(unity)`: Blade,Axe,Staff,Crossbow,Quiver,empat Shield,empat Arrow variants (nama tepat di inventaris). Tidak ada dedicated Skeleton_Archer.fbx atau Skeleton_Knight.fbx.
- **Knight:** KnightCharacter.fbx; Club,Helmet1,Helmet2,Helmet3,Katana,ShortSword,ShoulderPads,Sword.12 clip embedded memakai prefix `HumanArmature|`: Death,Idle,Idle_swordLeft,Idle_swordRight,Jump,Roll,Roll_sword,Run,Run_swordAttack,Run_swordRight,swordAttackJump,Walking. **Hit reaction, stationary slash/sweep/overhead, phase transition khusus tidak tersedia.**
- **Ultimate Big16:** Alien,Birb,BlueDemon,Bunny,Cactoro,Demon,Dino,Fish,Frog,Monkroose,MushroomKing,Ninja,Orc,Orc_Skull,Tribal,Yeti.14 clip/model: Death,Duck,HitReact,Idle,Jump,Jump_Idle,Jump_Land,No,Punch,Run,Walk,Wave,Weapon,Yes.
- **Ultimate Blob17:** Alien,Birb,Cactoro,Cat,Chicken,Dog,Fish,GreenBlob,GreenSpikyBlob,Mushnub,Mushnub_Evolved,Ninja,Orc,Pigeon,PinkBlob,Wizard,Yeti.9 clip/model: Bite_Front,Dance,Death,HitRecieve,Idle,Jump,No,Walk,Yes (ejaan `HitRecieve` asli).
- **Ultimate Flying17:** Alpaking,Alpaking_Evolved,Armabee,Armabee_Evolved,Demon,Dragon,Dragon_Evolved,Ghost,Ghost_Skull,Glub,Glub_Evolved,Goleling,Goleling_Evolved,Hywirl,Pigeon,Squidle,Tribal.8 clip/model FBX: Death,Fast_Flying,Flying_Idle,Headbutt,HitReact,No,Punch,Yes. Prefix FBX `CharacterArmature|`; tidak ada Cast atau Shoot. Satu ekspor alternatif glTF memiliki subset animasi; jangan mengganti format tanpa recheck.

Inventaris [UNITY_MODEL_INVENTORY.md](Evidence/Phase12C1/UNITY_MODEL_INVENTORY.md) mencatat **390 FBX dan821 imported clips**, termasuk mannequin/sample T-pose, bukan821 aksi unik. [SOURCE_INVENTORY.md](Evidence/Phase12C1/SOURCE_INVENTORY.md) memuat seluruh1.334 file+hash. [ALTERNATE_FORMAT_INVENTORY.md](Evidence/Phase12C1/ALTERNATE_FORMAT_INVENTORY.md) memuat98 glTF/GLB dengan mesh/skin/clip aktual.

### 3.2 Rig dan risiko binding

Semua audit FBX menggunakan **Generic** secara eksplisit; ini keputusan import audit, bukan klaim original berlabel Humanoid. KayKit Rig_Medium memiliki23 skin bones, hierarchy `Rig_Medium/root/hips/spine/...`; dua library cocok terhadap keempat skeleton. Knight31 skin bones pada `HumanArmature/Bone/Body/Hips/...`; attachment `Palm.R`, `Head`, `neck` mengikuti instruksi DOCX. Ultimate Big43 bones; Ghost38; Goleling13; embedded clips cocok terhadap model masing-masing, bukan bukti cross-rig retarget antar monster.

Creatures memakai `<Name>Rig/Root/...` dan sibling `Motion`: Leech body chain+Swell, Spider delapan rantai kaki+palp/fang, Centipede18segmen dan kaki sepanjang chain. `Motion` membawa displacement, bukan tulang Humanoid. **Run1 audit menemukan80 candidate clip-path mismatch** karena default Unity memangkas root animation-only FBX. `preserveHierarchy=true` wajib; package metadata/setup asli juga memakainya. **Run2 exit0:278 probe pada21 model kandidat,0 missing binding paths**;262 animated probes memiliki baked mesh movement,16 lainnya memang T-Pose/death hold poses. Leech Crawl membawa.639m Motion displacement pada sampel end; Lunge tidak memindahkan Motion tetapi mesh membengkok/menjulur. FBX byte-identical tidak berarti default importer identik. Source Avatar dari model yang sama dan motion node sesuai path harus dikonfigurasi saat integrasi; `applyRootMotion=false` tetap wajib. Default loose FBX clip events kosong dan loop default tidak otomatis mengikuti JSON. Source JSON/package events adalah authoring metadata, bukan izin damage/drain/web tambahan.

### 3.3 Complexity terukur dan material

| Model | Triangles / skin bones | Renderer / material slots | Implikasi |
|---|---:|---:|---|
| Skeleton_Warrior |5.934 /23 |10 /10 |Multi-part character; batasi material/draw calls, bukan hanya triangles |
| Skeleton_Minion / Rogue |5.288 /23;5.278 /23 |9 /9;10 /10 |Merging/atlas opsional setelah profiling; jangan merusak rig |
| KnightCharacter |956 /31 |1 /3 |Sangat ringan tetapi detail lebih sederhana; helmet/weapon menambah geometry |
| Leech |2.376 /26 |1 /1 |Murah; bind bounds.264×.142×1.850m, sangat pipih/panjang |
| Spider |5.012 /58 |1 /1 |Bind bounds2.286×.948×2.407m; bentang kaki melebihi capsule existing |
| Centipede |5.448 /107 |1 /1 |Bind bounds.982×.376×4.540m; skinning chain berat relatif triangles, corner clipping |
| Ghost / Ghost_Skull |3.192 /38;3.146 /38 |1 /1 masing-masing |Arms lebar; perlu scale/recolor agar silhouette terbaca |
| Goleling / Evolved |3.696 /13;5.864 /13 |1 /1 |Ringan, lebih cocok floating guardian daripada armored sentinel |
| Big Demon / BlueDemon |6.712 /43;5.800 /43 |1 /1 |Demon silhouette lebih distinct untuk final boss; cukup murah untuk satu actor |
| Orc_Skull |7.364 /43 |1 /2 |Alternatif brute melee, bukan knight berarmor |
| Broodmother / Spiderling |6.796 /59;1.996 /58 |1 /1 masing-masing |Spiderling kecil masih banyak bones; jangan menyimpulkan swarm murah |
| Dragon / Hydra |30.908 /102;42.874 /63 |2 /2 |4K textures+normals, wings/fins two-sided; bukan replacement boss ringkas |

Angka triangles adalah mesh render distinct, bukan hitbox/LOD atau biaya seluruh pass/shadow. Bind bounds bukan envelope seluruh animasi; pose dan material submesh dapat memperbesar draw calls. Tidak ada klaim FPS target Expo atau automatic LOD dari angka ini.

**URP:** geometry/Generic animation tidak bergantung render pipeline. Loose FBX mengimpor material Standard, jadi bukan plug-and-play URP. Gunakan material URP eksplisit; primitive flash memakai `_BaseColor`. KayKit memakai palette textures, sambungkan source palette yang benar. Ultimate Monsters **memiliki `Atlas_Monsters.png` lokal** (salinan pada root/Blends/glTF), meskipun halaman resmi memakai label non-textured; gunakan atlas/palette sesuai UV, jangan mengandalkan auto-discovery dari folder FBX atau menyangka preview PNG adalah albedo. Knight memakai material warna dan accessories terpisah. Jangan menggelapkan seluruh mesh sampai windup tak terbaca.

Creatures mayoritas1024²; hen/spiderling/eggs/tack512²; Dragon/Hydra4096² dan Hydra fins2048². Warna RGB +smoothness A, **bukan opacity**. Wasp wing memang alpha blended/two-sided. Normal maps set NormalMap; shader property normal/two-sided harus diperiksa. Ooze `T_Ooze` adalah **linear packed masks**, bukan albedo biasa; shader `OozeJelly`/`OozeSlick` menyebut UniversalPipeline dan include URP, tetapi perlu pengujian render khusus17.6, depth/opaque texture/transparent sorting sebelum dipilih. Godot shader tidak boleh disalin sebagai Unity shader. Uncompressed RGBA4K+mips kira-kira85MiB/texture;2K21MiB;1K5.3MiB, sebelum kompresi GPU. Tiga map4K per creature bisa mahal walau mesh cukup ringan. Audit texture import default dapat downscale; `source-textures.json` menyimpan dimensi original.

Package punya `[InitializeOnLoad]` setup yang auto-build material/prefab, `BeastRandomAnimator`/`InsectRandomAnimator` mengaktifkan root motion, SpiderCombat/WebSnare/Brood, OozeSplit, CentipedeBurrow dan FX/lifecycle sendiri. Semua adalah dependensi demo yang harus dikeluarkan dari minimal import gameplay proyek.

### 3.4 Matrix seleksi15 role

Prefix exact path (semua relatif `D:/THEHOLLOWmonster`; gabungkan prefix+suffix tabel):
- **K** = `KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/`
- **C** = `Creatures_FBX/Creatures/`
- **Q** = `Knight by @Quaternius-20261026T005218Z-1-001/Knight by @Quaternius/`
- **U** = `Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/`

**READY** = sumber memenuhi role tanpa gap substansial selain wiring normal; **REQUIRES ADAPTATION** = model relevan tetapi importer/material/pose/timing/role perlu pekerjaan; **MISSING** = kebutuhan kunci tidak tersedia; **UNSUITABLE** = kandidat nyata tidak cocok untuk role. Status bukan izin import. Tidak ada full-role READY untuk15 usulan: tiap role masih punya gap integrasi atau desain. Banyak idle/locomotion/hit/death clip siap di tingkat sumber, bukan enemy siap pakai.

| Stage | Enemy | Selected asset / exact model | Animation availability | License | Rig compatibility | Difficulty | Classification / recommendation |
|---|---|---|---|---|---|---|---|
|1|Lost Skeleton|KayKit **K`characters/fbx/Skeleton_Warrior.fbx`** |Idle,Walk/Run,Hit,Death; **melee missing** |CC0|Generic Rig_Medium+supplied26 clips; melee retarget belum dibuktikan |Tinggi|**REQUIRES ADAPTATION**; visual utama bersyarat. Jangan deklarasi convincing melee sampai clip baru/retarget tervalidasi |
|1|Skeleton Archer|Belum ada archer lengkap; basis **K`characters/fbx/Skeleton_Rogue.fbx`**, `assets/fbx(unity)/Skeleton_Crossbow.fbx` |Locomotion/hit/death ada;draw/fire/reload **missing** |CC0|Rig_Medium;weapon attachment perlu authoring |Tinggi|**MISSING** untuk animated archer siap. Ranged Wisp bisa baseline logic, tetapi arrow trajectory/telegraph/reload bukan behavior existing |
|1|Skeleton Knight|KayKit **K`characters/fbx/Skeleton_Warrior.fbx`** +shield |Sama;melee/block missing |CC0|Rig_Medium |Tinggi|**REQUIRES ADAPTATION**; tanpa mechanic baru hanya reskin Lost Skeleton; tunda agar tidak duplikasi |
|2|Mire Crawler|Creatures **C`Beasts/Models/Leech.fbx`** |Idle,Crawl,Lunge,Hit,Death |CC0|Generic LeechRig;preserve hierarchy/root-motion config |Sedang|**REQUIRES ADAPTATION**; pilihan tematik terkuat: low-ground parasitic creature, perlu contact alignment dan capsule fairness |
|2|Giant Spider|Creatures **C`Insectoids/Models/Spider.fbx`** |Idle,Walk,Run,Bite,Strike,WebSpit,Threat,Hit,Death,GetUp |CC0|Generic SpiderRig;own10 clips |Sedang–tinggi|**REQUIRES ADAPTATION**; melee Crawler reusable; WebSpit nyata tetapi snare/projectile gameplay terpisah |
|2|Giant Centipede|Creatures **C`Insectoids/Models/Centipede.fbx`** |Idle,Walk,Run,Bite,Threat,Burrow,Emerge,Hit,Death,GetUp |CC0|Generic CentipedeRig107bones;own10 clips |Tinggi|**REQUIRES ADAPTATION**; panjang4.54m tidak cocok langsung capsule; burrow bukan existing AI. Prioritas di bawah Spider |
|3|Arcane Wisp|Ultimate **U`Flying/FBX/Ghost_Skull.fbx`** |Flying_Idle,Fast_Flying,Punch,Headbutt,HitReact,Death;cast missing |CC0|Own Generic38bones/8clips |Sedang|**REQUIRES ADAPTATION**; selected floating skull; Punch gesture perlu reinterpretasi/re-author cast, tetap projectile clock existing |
|3|Cursed Spirit|Ultimate **U`Flying/FBX/Ghost.fbx`** |Sama Flying family;cast missing |CC0|Own Generic38bones |Sedang|**REQUIRES ADAPTATION**; Wisp ranged reusable; jika hanya recolor/clip sama, tidak cukup gameplay diversity |
|3|Arcane Guardian|Ultimate **U`Flying/FBX/Goleling.fbx`** |Flying family,Punch/Headbutt,HitReact,Death;cast missing |CC0|Own Generic13bones |Sedang|**REQUIRES ADAPTATION**; floating construct bisa ranged Wisp atau melee stationary, pilih role jelas di milestone varian |
|4|Corrupted Knight|Quaternius **Q`FBX/KnightCharacter.fbx`** |Idle/Walking/Run,Run_swordAttack,swordAttackJump,Death;Hit missing |CC0|Own Generic31bones;Palm.R weapon |Tinggi|**REQUIRES ADAPTATION**; normal melee EnemyBrain dapat reuse setelah stationary strike dibuat; jangan pakai running attack mengubah AI |
|4|Sanctum Sentinel|Candidate **U`Flying/FBX/Goleling_Evolved.fbx`** |Flying family lengkap;no armored sword actions |CC0|Own Generic13bones |Tinggi|**UNSUITABLE** sebagai armored grounded sentinel yang distinct; cocok hanya bila role disetujui sebagai floating construct. Dedicated armored sentinel **MISSING** |
|4|The Last Warden|Quaternius **Q`FBX/KnightCharacter.fbx`** +Helmet/ShoulderPads/Sword |12 clips;no stationary3-strike,Hit,phase-specific |CC0|Own Generic31bones;boss visual observer terpisah |Tinggi|**REQUIRES ADAPTATION**; pilihan armor terbaik yang tersedia, tetapi paling besar animation gap; jangan turunkan kualitas boss demi aset ringan |
|5|Hollow Shade|Ultimate **U`Flying/FBX/Ghost.fbx`** |Flying family;no shade-specific teleport/cast |CC0|Own Generic38bones |Sedang|**REQUIRES ADAPTATION**; dark palette saja skin Cursed Spirit, prioritas rendah tanpa encounter role berbeda |
|5|Abyssal Horror|Ultimate **U`Big/FBX/BlueDemon.fbx`** |Idle,Walk,Run,Punch,Weapon,HitReact,Death+utility |CC0|Own Generic43bones/14clips |Sedang|**REQUIRES ADAPTATION**; regular melee brute reusable; hindari terlalu menyerupai final boss |
|5|The Unremembered|Ultimate **U`Big/FBX/Demon.fbx`** |Idle,Walk,Run,Punch,Weapon,HitReact,Death;no360Pulse/phase action |CC0|Own Generic43bones/14clips |Tinggi|**REQUIRES ADAPTATION**; silhouette demon distinct dari Knight, perlu tiga telegraph/pose boss dan palet gelap, bukan hanya scale up |

**Alternatif ditolak/ditunda:** Hydra/Dragon nyata dan animated, tetapi ukuran, wings/multihead/4K serta attack vocabulary tidak sesuai encounter LastWarden root/capsule existing: **UNSUITABLE sebagai drop-in kedua boss**. Ooze cocok swamp secara tema tetapi custom shader/transparency/split behavior menambah risiko dibanding Leech. Orc_Skull layak brute alternatif, bukan armored Warden. Farm animals serta cute Blob/Bunny/Birb tidak dipilih untuk tone dark-fantasy utama. Memiliki model tidak berarti semua50 monster relevan.

### 3.5 Mapping animasi exact untuk kandidat utama

`|` di nama clip berikut adalah karakter asli dalam subasset FBX, bukan pemisah pilihan.

| Target | Idle / locomotion | Attack / special | Hit / death | Gap dan timing |
|---|---|---|---|---|
|Lost Skeleton|K `Animations/fbx/Rig_Medium/Rig_Medium_General.fbx`: `Idle_A`1.067s/`Idle_B`2.133s; MovementBasic `Walking_A/B/C`, `Running_A/B` |**MISSING melee**;`Throw`1.367s bukan slash |General `Hit_A`.667s/`Hit_B`.867s;`Death_A`.8s/`Death_B`2.633s +end poses |Candidate visual dipilih; tidak boleh mengaku existing player Sword langsung cocok. Humanoid mapping/custom animation audit dulu, lalu impact.65s |
|Mire Crawler|C `Beasts/Models/Anims/Leech@Idle.fbx`3s;`Leech@Crawl.fbx`2s |`Leech@Lunge.fbx`2.2s |`Leech@Hit.fbx`.5s;`Leech@Death.fbx`2s |Source Bite.6s,Drain1.1/1.5; hanya Bite pose dipakai untuk existing lunge. Map anticipation ke.5,contact ke.25,return ke1;no Drain damage |
|Arcane Wisp|U `Flying/FBX/Ghost_Skull.fbx`: `CharacterArmature\|Flying_Idle`1.167s,`CharacterArmature\|Fast_Flying`.833s |`CharacterArmature\|Punch`1.167s sebagai **candidate gesture**,bukan genuine cast;`Headbutt` tidak dipilih ranged |`CharacterArmature\|HitReact`.467s;`CharacterArmature\|Death`.667s |Cast pose baru/adaptasi harus terbaca pada windup.9s dan projectile release;no projectile event sumber |
|The Last Warden|Q `FBX/KnightCharacter.fbx`: `HumanArmature\|Idle_swordRight`3.333s,`Walking`1.25s,`Run_swordRight`.833s (prefix HumanArmature untuk semua) |`HumanArmature\|Run_swordAttack`.833s dan `HumanArmature\|swordAttackJump`1.167s tersedia; **bukan3 boss strikes siap** |Hit **MISSING**;`HumanArmature\|Death`1.417s |Stationary slash/sweep/judgment harus dibuat/retarget tervalidasi;Jump/Roll tidak boleh menambah dodge/leap. Phase transition gunakan pose authored+existing rune |
|The Unremembered|U `Big/FBX/Demon.fbx`: `CharacterArmature\|Idle`1s,`Walk`1s,`Run`.567s |`CharacterArmature\|Punch`.867s untuk MemoryStrike candidate;`Weapon`.867s untuk sweep candidate;**Pulse missing** |`CharacterArmature\|HitReact`.6s;`Death`.767s |Tidak cukup mengganti playback speed: perlu kontak arah90/190 dan pose Pulse360,phase1/2 tetap existing. Semua clip prefix CharacterArmature |

Spider10 dan Centipede10 mapping rinci dalam metadata: Idle→Idle,Chase→Walk/Run,melee→Bite (Spider Strike alternatif),stagger→Hit,dead→Death. Threat hanya presentation optional tanpa memanjangkan Alert; WebSpit/Burrow/Emerge/GetUp tidak otomatis jadi ability/respawn. Semua Ultimate variant menggunakan **embedded clip pada FBX yang sama**, bukan clip Ghost untuk Goleling atau Big Demon tanpa test.

### 3.6 Kualitas visual dan prioritas praktis

KayKit Warrior memiliki skull/armor/horn silhouette jelas, tetapi proporsi kepala besar bersifat stylized/chibi; cocok hanya bila selaras dengan Ethan dan kamera isometrik. Minion lebih sederhana untuk baseline skeletal enemy, namun tidak menyelesaikan gap melee. Leech paling kuat untuk Drowned Halls: tubuh pipih, membengkok dan mulut menyerang sesuai konsep parasite/crawler; warna basah gelap memerlukan rim/contrast agar terlihat di lantai. Spider lebih mudah dikenali dan menarik untuk varian prioritas pertama; Centipede lebih panjang dan berbiaya skinning lebih tinggi, sehingga prioritas kedua.

Ghost_Skull memiliki wajah skull dan tubuh melayang yang lebih sesuai Arcane Wisp daripada Ghost bermata kartun. Ultimate Monsters secara keseluruhan berwarna cerah dan ekspresi bulat/cartoon (terlihat pada Preview.jpg lokal); **Demon bukan final boss dark-fantasy siap produksi**. Pilihan Demon adalah basis silhouette bertanduk/bersayap yang paling berbeda dari armored Warden dalam download ini; preview aktual juga memperlihatkan ring/halo dan prop senjata yang perlu ditinjau untuk tema Unremembered. Palette,eyes,proportion/pose dan readability membutuhkan art pass; recolor saja belum terbukti cukup. Knight956tris jauh lebih sederhana dari KayKit; model tubuh tanpa attachment bukan armored guardian lengkap. Armor/helmet/shoulder pad assembly dapat membangun guardian, tetapi heroic boss weight membutuhkan animasi dan detail tambahan. Jika kualitas boss tidak tercapai pada envelope gameplay existing, tahan replacement, pertahankan visual lama sampai ada aset/animasi yang benar-benar layak.

Prioritas varian yang disarankan: **satu ranged skeleton** setelah fire/reload tersedia, lalu **Spider** dengan keputusan encounter berbeda. Centipede,Spirit,Shade,Guardian danKnight tambahan ditunda sampai perbedaan taktis didefinisikan. Mengganti3Wisp dengan3Ghost/Spirit berbeda warna tidak dihitung tiga archetype baru. Burrow/web/snare/teleport/shield-block adalah requirement gameplay baru untuk milestone terpisah, bukan sesuatu yang otomatis diberikan clip/prop.

## 4. Kontrak integrasi yang direncanakan

1. **Root gameplay tetap authoritative:** actor/Health/EnemyBrain atau LastWarden/NavMeshAgent/collider/reference stage dipertahankan. Tambahkan presentation child terpisah; scale/orientation/height hanya pada child. `Animator.applyRootMotion=false`; jangan menggerakkan root melalui OnAnimatorMove.
2. **Satu pengendali pose:** animasi skeletal menguasai hierarchy model, feedback warna tetap dipertahankan. Rencanakan presentation-only gate untuk tilt regular dan procedural weapon boss. Jangan mengubah windup/recovery/parry/damage agar cocok dengan clip.
3. **Generic per skeleton:** gunakan Avatar dari model yang sama dan animation-only FBX dengan hierarchy/path cocok. Jangan menempel Humanoid player ke Spider/Centipede/Leech. Humanoid pada skeleton/knight baru boleh digunakan setelah Avatar mapping+deformation/retarget audit tersendiri.
4. **FSM mengatur waktu:** attack onset adalah referensi impact, bukan akhir clip. Potong/remap anticipation,contact,recovery ke clock existing. Animation events sumber hanya catatan artistik; hapus/abaikan event combat. Jangan menambahkan receiver damage/web/drain dari demo.
5. **Lifecycle deterministik:** bind visual sebelum renderer cache Awake; death memainkan clip sekali sampai corpse/inactive; reset rewind graph/pose/material/bounds, bersihkan subscription, hentikan FX; pause tidak melanjutkan playback. Missing clip mempertahankan fallback existing.
6. **Materials:** material eksplisit URP Lit/Simple Lit dengan `_BaseColor` untuk flash. Skin variants jangan diacak oleh script demo. Emission/transparency/shadows ditinjau pada lighting stage. Capsule/agent/LOS dipertahankan meski silhouette berbeda; model yang tak bisa terbaca fair pada envelope existing ditunda.
7. **Import minimal:** model, clip terpilih, tekstur/material yang dibutuhkan, license/provenance; jangan import setup editor, controllers demo, collider, appearance randomizer, combat/root-motion/FX scripts atau scene paket. Buat `.meta` baru hanya bagi aset baru saat implementasi nanti; jangan menimpa GUID/meta existing.

## 5. Urutan implementasi setelah otorisasi terpisah

1. **Lost Skeleton:** selesaikan gap melee terlebih dahulu pada rig kandidat; isolated hit-frame preview+weapon attachment. Setelah layak, tambah visual pada prefab existing, satu encounter Stage01 lalu tiga instance; fallback harus tetap bekerja. Tidak mengubah damage12/windup.65.
2. **Mire Crawler:** buktikan Crawl in-place, Lunge contact sesuai.5s windup/.25s active, silhouette vs capsule dan floor; integrasi satu prefab/Stage02. Hindari drain tambahan dan displacement ganda.
3. **Arcane Wisp:** buktikan hover/cast dan origin projectile existing; model tetap grounded agent dengan child floating. Uji reposition, projectile cleanup, stun/death/reset di Stage03.
4. **The Last Warden:** visual child scene-owned, attachments dan tiga pose serangan berbeda; ownership senjata; phase1/2,transition,rune,telegraph,parry/recovery dan boss reset tetap identik. Tidak regenerate Stage04.
5. **The Unremembered:** bedakan silhouette/palette dari Warden; tiga contact/sweep/pulse presentations tetap mengikuti LastWarden existing. Uji phase,corpse,reward/seal/endings,checkpoint/restart. Tidak regenerate Stage05.
6. **Validasi campaign existing:** lima regresi Phase01–05 dan checkers Stage01–05/core/puzzle/memory/RPG/weapon/combo/animation; full five-stage campaign empat loadout/16 handoffs mengikuti baseline12B.5A. Uji death/respawn/restart/save-related travel, missing clip, disable/enable,pause,collision/LOS,physical DS4, Windows profiling serta visual manusia. Bandingkan stat/timing/hash protected files. Capture closeup saja tidak membuktikan fairness.
7. **Milestone varian terpisah:** pilih sedikit role dengan keputusan pemain berbeda, tentukan encounter budgets/requirements lalu implementasi. Skeleton Archer baru bernilai bila ranged threat terbaca; Spider/Centipede tanpa behavior baru hanyalah skin Crawler. Tidak menambahkan15 AI otomatis.

Setiap tahap replacement harus lulus sebelum lanjut berikutnya; gap animasi boleh menahan tahap tersebut, bukan dilompati dengan perubahan gameplay. Rollback memakai backup/hashes dan menonaktifkan presentation baru; original primitive fallback dan identity actor dipertahankan selama validasi.

## 6. Evidence dan stop gate

Root evidence kerja: `D:/HollowMonsterAudit12C1/Evidence`; salinan dokumentasi di [Evidence/Phase12C1](Evidence/Phase12C1). Skrip reproducible berada di `AuditTools` dalam evidence. File penting:
- `external-inventory.json`, `archive-inventory.json`, `pack-summary.json`, `package-fbx-comparison.json`: seluruh sumber,654 pathname paket dan299 FBX identical.
- `source-documents.json`, `ultimate-monsters-official.html`: lisensi/provenance lokal dan konfirmasi resmi.
- `unity-inventory.json`, `UNITY_MODEL_INVENTORY.md`, `RIG_PROBES.md`, `source-textures.json`: model/skeleton paths/bones,821 clips/durasi,278 probes,source dimensions.
- `CREATURE_CLIP_METADATA.md`, `ALTERNATE_FORMAT_INVENTORY.md`, `SOURCE_INVENTORY.md`: inventory lengkap yang menjadi bagian laporan ini.
- `existing-scene-audit.json`, `boss-components.json`: scene refs dan actual serialized boss contract.
- `unity-audit-run4.log`: **exit0**, `HOLLOW_MONSTER_AUDIT_OK models=390 probes=278`; semua model skinned memiliki valid Generic Avatar setelah `CreateFromThisModel` eksplisit,0 missing candidate paths,262 moving probes+16 intentional static poses.
- `Captures/`:61 contact sheets×3 sample times; CPU linear skinning menggunakan imported bindposes/weights agar tidak bergantung stale editor BakeMesh cache. Preview memakai diagnostic shader dan framing baked vertices; beberapa material diangkat brightness minimum. Ultimate atlas belum diremap sehingga render gray adalah pemeriksaan shape/pose, **bukan final URP material acceptance**. Knight accessories belum dirakit. Run1–3 memiliki capture/framing/cache limitations dan tidak menjadi bukti visual final; final run4 menggantikan capture files.
- `preservation-result.json`: SHA-256 **548/548 protected project files identik**,0 changed/added/removed pada Assets/Packages/ProjectSettings; **1.334/1.334 source originals identik**,0 changed/added/removed. Semua scene/prefab/meta/GUID/gameplay scripts tetap utuh.
- `evidence-manifest.json`: hash salinan evidence final.

**Batas bukti:** audit membuktikan keberadaan aset, local license, geometry, Generic Avatar/binding dan sampled deformation. Belum ada gameplay integration, Animator/Playable state bridge, retarget Humanoid, clip contact-time acceptance manusia, URP17.6 final stage render, accessory assembly, full-body collision fairness atau profiling target hardware. Tidak ada hasil FPS/production-ready yang diklaim. Semua existing-enemy pilihan adalah rekomendasi bersyarat; gap yang ditemukan merupakan hasil audit selesai, bukan implementasi tersembunyi.

**Phase12C.2 belum dimulai.** Tidak ada import monster ke main Assets, AI baru atau15 enemy implementation. Dokumen planning hanya memperbarui temuan terverifikasi dan boundary otorisasi. Human acceptance12B.5A masih pending; hasil otomatisnya sudah selesai: final integrated +lima regresi exit0, source-freeze0 mismatch. Proyek bukan repository Git; tidak ada commit/push.
