# Phase12C.3 — Enemy Variety & Living Dungeon Population

**Status: implementasi lima stage dan validasi otomatis selesai, 26 Oktober 2026. Manual acceptance visual, pacing, DS4 fisik, dan profiling Windows1080p masih pending. STOP sebelum Phase12C.4.**

## 1. Baseline dan audit

Proyek `D:/the hollow`, Unity6000.6.4f1, URP17.6.0. Otorisasi12C.3 menggantikan stop-before12C.3 pada laporan12C.2 historis. Audit membaca laporan12C.1/12C.2, evidence integrated dan standalone12C.2, progress/state/roadmap, lima scene dan generator layout, EnemyBrain/EnemyVisualAdapter, prefab, NavMesh, checkpoint, puzzle, boss, reward, respawn/restart dan asumsi regression suite.

Snapshot Assets/Packages/ProjectSettings cocok dengan final12C.2: **0 mismatch**. Preflight proses menemukan Unity Hub/licensing tanpa Unity Editor; satu CLI OpenCode aktif dan service lama yang parent sebelumnya sudah tidak ada, tanpa CLI kedua yang terlihat. Pemeriksaan proses akhir disimpan dalam `Evidence/Phase12C3/process-final.json`; pengamatan proses tidak membuktikan ketiadaan semua kemungkinan writer eksternal.

Baseline baru dibuat sebelum implementasi: **933 file proyek/dokumentasi,5.219 file sumber monster+environment,0 file berubah selama snapshot**. Backup byte-verified: `D:/HollowMonster12C3/Backup`. Original sumber tidak disentuh; tidak ada import environment atau full environment overhaul. Tidak ada Git repository/commit.

## 2. Roster dan populasi aktual

**13 tipe total = 5 existing + 8 varian baru. 34 penempatan campaign = 11 existing termasuk boss + 23 resident tambahan.** Angka ini adalah penempatan per attempt, bukan jumlah AI aktif serentak atau respawn berulang.

| Stage | Existing dipertahankan | Varian tambahan | Populasi |
|---|---|---|---:|
| 1 — Forsaken Gate | 3 Lost Skeleton | 3 Skeleton Knight,3 Skeleton Archer | 9 |
| 2 — Drowned Halls | 3 Mire Crawler | 6 Giant Spider | 9 |
| 3 — Forgotten Archive | 3 Arcane Wisp | 3 Cursed Spirit,3 Arcane Guardian | 9 |
| 4 — Broken Sanctum | 1 Last Warden | 2 Corrupted Knight | 3 |
| 5 — Heart of the Hollow | 1 Unremembered | 2 Hollow Shade,1 Abyssal Horror | 4 |

Jumlah di bawah target opsional disengaja. Layout pendekatan Stage4–5 hanya sekitar Z0–22 dengan lebar12m sebelum arena; memenuhi kuota12–16 di sana akan memadatkan ruang checkpoint/boss. Stage1–3 memakai tiga pasangan encounter dan tetap menyisakan ruang antara kelompok. Pacing dan tingkat kesulitan belum memperoleh penerimaan manusia.

### Proposal BLOCKED

- **Giant Centipede:** model audited sekitar4,54m panjang,107bones. Risiko badan/ekor melewati sudut dan menutup koridor tidak sepadan dengan milestone ini; tidak diimpor/ditempatkan, tidak direkayasa AI belok/burrow baru.
- **Sanctum Sentinel:** kandidat Goleling_Evolved melayang, tidak cocok untuk sentinel sanctuary berarmor grounded. Tidak diganti makhluk lain demi mencapai15 tipe. Goleling biasa dipakai sebagai guardian supernatural di Archive, bukan sebagai Sentinel.

## 3. Aset dan animation mapping

Source root `D:/THEHOLLOWmonster/`; prefix:

- `K = KayKit_Skeletons_1.1_FREE/KayKit_Skeletons_1.1_FREE/`
- `C = Creatures_FBX/Creatures/`
- `U = Ultimate Monsters-20261026T005110Z-1-001/Ultimate Monsters/`

Hanya **13 file sumber unik** disalin ke `Assets/_Project/Art/EnemyVariety/`: Rogue,Crossbow,Shield,Spider model+lima animation FBX+texture,Ghost,Goleling,BlueDemon. Semua salinan identik SHA-256 dengan original. Tidak ada package/demo script impor. `imports.tsv` dan `integrity-manifest.json` memuat exact source/destination/hash. Lisensi lokal dan inventaris bersumber dari audit12C.1.

| Varian | Model/attachment | Idle / locomotion / hit / death | Attack presentation |
|---|---|---|---|
| Skeleton Archer | `K/characters/fbx/Skeleton_Rogue.fbx`; `K/assets/fbx(unity)/Skeleton_Crossbow.fbx` pada `handslot.r` | Existing `Rig_Medium_General.fbx`: `Idle_A,Hit_A,Death_A`; `Rig_Medium_MovementBasic.fbx`: `Walking_A` | Clip attack kosong; additive `upperarm.r` dan body anticipation/release mengikuti clock EnemyBrain; magic projectile existing |
| Skeleton Knight | Existing Skeleton_Warrior dari LostSkeleton12C.2; `K/assets/fbx(unity)/Skeleton_Shield_Large_A.fbx` pada `handslot.l` | `Idle_A,Walking_A,Hit_A,Death_A` seperti Archer | Sword swing prosedural existing; shield visual, tidak ada block mechanic |
| Giant Spider | `C/Insectoids/Models/Spider.fbx`; `C/Insectoids/Textures/T_Spider.png` | `C/Insectoids/Models/Anims/Spider@{Idle,Walk,Hit,Death}.fbx`, clip `{Idle,Walk,Hit,Death}` | `Spider@Bite.fbx`, clip `Bite`; melee biasa tanpa lunge/web/snare |
| Cursed Spirit | `U/Flying/FBX/Ghost.fbx` | `CharacterArmature|Flying_Idle`, `Fast_Flying`, `HitReact`, `Death` (semua dengan prefix `CharacterArmature|`) | Clip attack kosong; lean/cast prosedural, projectile existing |
| Arcane Guardian | `U/Flying/FBX/Goleling.fbx` | `CharacterArmature|Flying_Idle,Fast_Flying,HitReact,Death` | `CharacterArmature|Headbutt`; melee lambat/tangguh |
| Corrupted Knight | Clone hierarchy visual assembled LastWarden12C.2, existing `Art/Monsters/LastWarden/KnightCharacter.fbx` dan attachment existing, scale0,8 | `HumanArmature|Idle_swordRight,Walking,Death`; hit kosong | Arm `UpperArm.R` prosedural dan hit lean; EnemyBrain melee biasa, tanpa boss logic |
| Hollow Shade | `U/Flying/FBX/Ghost.fbx`, reuse file Spirit | `CharacterArmature|Flying_Idle,Fast_Flying,HitReact,Death` | `CharacterArmature|Headbutt`; melee cepat/rapuh |
| Abyssal Horror | `U/Big/FBX/BlueDemon.fbx` | `CharacterArmature|Idle,Walk,HitReact,Death` | `CharacterArmature|Punch`; melee berat lambat |

Nama setelah tanda koma pada tabel memakai prefix yang sama. FileID/GUID exact tiap clip direkam dalam `variant-configurations.json`; probe curve/binding dalam `binding-probes.tsv`. Semua Generic avatar valid; binding dipastikan ada dan sampled pose bergerak. Tidak mengasumsikan cross-rig compatibility tanpa probe. Animasi visual tidak mengirim gameplay events atau root motion.

Material dipakai ulang: LostSkeleton_Weathered untuk Archer/Knight; ArcaneWisp_Weathered untuk Spirit/Guardian/Shade; Unremembered_Weathered untuk Horror; material/hierarchy Warden untuk CorruptedKnight. Spider memakai material baru berbasis MireCrawler_Weathered dengan T_Spider. Tidak memodifikasi material existing. Tinggi normalisasi Rogue1,6m,Spider0,65m,Spirit0,9m,Guardian1m,Shade0,75m,Horror1,8m; floating model mendapat offset0,65m. Collider/NavMeshAgent diwarisi template, bukan mesh collider baru; perbedaan siluet-hitbox tetap menjadi catatan manual.

## 4. Konfigurasi combat dan reuse

| Varian | HP | DEF | ATK | Speed | Windup(s) | Recovery(s) | Range(m) |
|---|---:|---:|---:|---:|---:|---:|---:|
| Skeleton Archer | 28 | 1 | 7 | 2 | 1,2 | 1,7 | 6 |
| Skeleton Knight | 65 | 4 | 14 | 1,6 | 1,1 | 1,6 | 1,9 |
| Giant Spider | 38 | 1 | 10 | 2,2 | 0,9 | 1,5 | 1,65 |
| Cursed Spirit | 32 | 1 | 9 | 3,2 | 0,65 | 1,8 | 5,5 |
| Arcane Guardian | 65 | 4 | 14 | 1,4 | 1,15 | 1,6 | 2 |
| Corrupted Knight | 60 | 3 | 13 | 1,8 | 1 | 1,6 | 2 |
| Hollow Shade | 30 | 0 | 11 | 3,6 | 0,55 | 1,6 | 1,6 |
| Abyssal Horror | 80 | 3 | 16 | 1,5 | 1,3 | 1,8 | 2,1 |

ATK adalah input sebelum defense Ethan. Semua varian: detection6m,loseDistance8m,loseDelay1s,deathCleanup3s. Archer/Spirit memakai `EnemyKind.ArcaneWisp` termasuk reposition jarak dekat dan ranged unparryable existing. Enam varian lain memakai `LostSkeleton` melee parryable. Crawler existing dan lunge tetap utuh. Tidak ada AI combat duplikat, teleport attack, web, snare, atau boss phase baru.

**EnemyBrain tidak berubah.** EnemyVisualAdapter hanya mendapat guard `boss != null` untuk pengecekan Pulse pada regular Demon. Tidak ada perubahan player movement/animation/combos/damage/parry/dodge, Memory Echo, inventory/equipment, puzzle solutions, boss phase logic, checkpoint progression, transitions, endings, atau nilai lima enemy existing.

Resident tambahan **tidak memiliki EnemyExperienceReward**. Pilihan konservatif ini menjaga kontrak balance campaign275EXP; bukan reward loop baru. Konsekuensinya musuh tambahan belum memberi EXP/loot khusus dan kepuasan reward memerlukan keputusan desain berikutnya.

## 5. Encounter placement dan lifecycle

Semua posisi berikut `(X,Z)`, Y0,05. Indeks dimulai0; indeks genap berpatroli dari home ke home+(0,0,1), indeks ganjil guard. Stage1–3 membagi indeks0–1,2–3,4–5 ke group0,1,2. Stage4/5 group0.

| Stage | Penempatan sesuai urutan |
|---|---|
| 1 | Knight(0,17),Archer(3,23),Knight(-6,39),Archer(3,41),Knight(24,35),Archer(30,39) |
| 2 | Spider(0,16),(3,24),(-6,38),(3,32),(12,38),(15,46) |
| 3 | Spirit(2,15),Guardian(5,26),Spirit(-5,35),Guardian(8,43),Spirit(-2,55),Guardian(5,65) |
| 4 | CorruptedKnight(-2,12),(2,15) |
| 5 | Shade(-2,10),Horror(2,13),Shade(-1,16) |

`DungeonPopulation` menambah satu root scene tanpa mengubah original stage enemy arrays. Scan tiap0,2s; spawn lazy berdasarkan home distance; grace2s pada entry/respawn/restart. Satu group additional aktif pada suatu waktu. Activation10m,sleep16m,budget3 pada Stage1–3; karena grup berisi dua, maksimal normal dua resident hidup aktif. Stage4–5 activation7m,budget2. **Budget ini hanya additional AI**, bukan seluruh existing enemy/boss. Death animation dapat berjalan3s setelah slot hidup tersedia.

Resident idle yang lebih jauh16m tidur; aktor combat lebih dahulu disengage melalui EnemyBrain. `ResidentPatrol` mengendalikan agent hanya saat Idle, menunggu path selesai, dan tidak mengambil alih attack/chase. NavMesh sampling/raycast menjaga rute patroli1m. Urutan aktivasi deterministic, tanpa random spawning.

Stage4–5 menonaktifkan resident ketika Ethan mencapai Z18, sebelum checkpoint Z20 dan arena mulai sekitarZ23. Patrol memiliki boundary Z17 dan warp-home pengaman bila actor melewatinya; ini containment teknis, bukan teleport combat. Backtracking dapat mengaktifkan kembali resident hidup; pop-in/containment di tepi pendekatan perlu dilihat manual.

Checkpoint: resident mati tetap mati; resident hidup dikembalikan home, health pulih, lalu tidur selama grace. Restart: instance dibuang dan ledger defeated dibersihkan, lazy spawn kembali. Scene unload membersihkan hierarchy dan subscription; owner projectile dibersihkan oleh EnemyBrain saat disable/death/reset.

Navigation validation mencakup semua23 home/patrol endpoint di NavMesh, path complete, overlap capsule radius0,45m bebas solid non-Health, checkpoint distance>4m, actual patrol displacement, dan agent aktif di NavMesh. Regresi existing menguji gate closed/open, obstruction/LOS, physical player routes, puzzle/checkpoint/boss access. Ini bukan bukti bahwa seluruh animated mesh/anggota badan bebas clipping dari setiap sudut.

## 6. Validasi aktual

Evidence publik: `Docs/Evidence/Phase12C3/`; raw work/backup/runner di `D:/HollowMonster12C3/`. Runner memakai Unity Start-Process -Wait, merekam exit process ke JSON; timeout tool600s.

| Gate/suite | Result JSON | Exit |
|---|---|---:|
| A Stage1 | `gate1-runtime4-result.json` | 0 |
| B Stage2 | `gate2-runtime-result.json` | 0 |
| C Stage3 | `gate3-runtime-result.json` | 0 |
| D Stage4 | `gate4-runtime2-result.json` | 0 |
| E Stage5 | `gate5-runtime2-result.json` | 0 |
| Integrated final | `integrated1-result.json` | 0 |
| Setup | `regression-SetupPlayModeCheck-result.json` | 0 |
| Movement | `regression-PlayerMovementChecks-result.json` | 0 |
| Dungeon | `regression-DungeonPrototypeChecks-result.json` | 0 |
| Combat | `regression-CombatChecks-result.json` | 0 |
| Enemy AI/parry/projectile | `regression-EnemyParryChecks-result.json` | 0 |

**Marker nyata dari integrated:** `HOLLOW_ENEMY_VARIETY_12C3_CHECKS_OK`. Kelima `HOLLOW_VARIETY_GATE_OK`,23 resident checks,dan `HOLLOW_ENEMY_VISUAL_12C2_CHECKS_OK` juga lulus. Marker existing Stage01–05,RPG,Memory,CoreAcceptance,PuzzlePolish,Animation,Quaternius,WeaponStyles,WeaponVisualPolish,ComboCombat,HumanoidAnimation,AnimationIntegration12B5A tetap lulus. Standalone mempertahankan VALIDATION/PLAYMODE/PHASE2/DUNGEON/COMBAT/ENEMY_PARRY markers.

Pengujian resident memeriksa lazy entry,spawn,avatar/graph,patrol displacement,idle guard,aggro,actual HP damage dari melee/projectile,disengage,melee parry stagger tanpa damage,ranged tetap unparryable,health hit,death clip/collider/cleanup,ledger,checkpoint living/dead policy,restart,dan boss approach isolation. Actor lain diisolasi sementara saat mengukur damage/parry tiap resident; ini bukan pengukuran kesulitan kelompok.

**Empat campaign penuh,16 actual scene handoffs,Seal2×/Release2×,keyboard/DS4 virtual dan weapon styles** dijalankan. Setiap campaign juga mengaktifkan dan mengalahkan semua23 resident melalui lifecycle nyata, memeriksa budget dan EXP tetap: **20 population-stage passes/92 additional appearances**, bukan hanya campaign lama tanpa populasi. Campaign fixture memakai direct damage/invulnerability untuk isolasi progression; bukan bukti pemain dapat menikmati/menuntaskan pertarungan secara natural. Exact RPG/inventory/HP/journal transfers,puzzles,boss phases,endings dan total275EXP tetap lulus.

Legacy precision fixtures yang mengasumsikan tiga enemy/damage tertentu menonaktifkan director sementara lewat editor-only scene-loaded hook. Dedicated resident suite dan continuous campaigns mengaktifkannya. Kode runtime tidak mempunyai bypass test. Ini mempertahankan makna assertion lama sekaligus memberi coverage tambahan yang eksplisit.

### Iterasi gagal yang dipertahankan

- Gate1 runtime1 exit1: homeX=-2 berada di tepi/outside NavMesh koridor; dipindahX=0, juga dikoreksi pada rencana Stage2 sebelum gate berikutnya.
- Gate1 runtime2 exit1: assertion mengukur posisi akhir patroli yang sudah kembali home; diperbaiki mengukur displacement maksimum selama interval.
- Gate1 runtime3 exit1: fixture positioning tidak memulihkan HP dari damage test sebelumnya; fixture reset health diperbaiki sebelum parry assertion.
- Gate4 runtime1 exit1: actor yang sebelumnya sempat aktif masih membawa combat state; fixture individual sekarang ResetEnemy sebelum idle probe.
- Gate5 runtime1 exit1: jendela3s terlalu pendek saat fase patroli sebelumnya menuju home; pengamatan5s mencakup siklus patrol. Integrated final mengulang seluruh gate dengan fixture final.

Semua gagal tetap tersimpan, tidak diberi label sukses. Capture baru dan binding evidence12C.2 dirutekan ke12C.3 selama integrated; evidence historis identik terhadap baseline.

## 7. Preservasi dan perubahan file

Audit kode/aset sebelum publikasi dokumentasi: **10 existing files modified,52 files added termasuk meta/folder,0deleted,0existing GUID changes**. **684 protected files identik;5.219 external originals identik,0external added;0gameplay YAML violations.** Semua record object scene lama tetap; hanya scene-root index bertambah untuk director. Angka manifest akhir juga mencakup dokumentasi dan salinan evidence.

Existing modified:
1. `Assets/_Project/Scripts/Enemies/EnemyVisualAdapter.cs` — null-boss guard.
2. `Assets/_Project/Editor/Stage01Checks.cs` — hook gate/population dan milestone marker.
3. `Assets/_Project/Editor/CoreAcceptanceChecks.cs` — additional live population coverage pada continuous campaigns.
4. `Assets/_Project/Editor/EnemyVisualChecks.cs` — routing evidence.
5. `Assets/_Project/Editor/HumanoidAnimationChecks.cs` — routing evidence.
6–10. Lima `Assets/_Project/Scenes/Stage0*.unity` — root DungeonPopulation dengan references/placements.

New code: `Scripts/Enemies/DungeonPopulation.cs` (termasuk ResidentPatrol runtime),`Editor/EnemyVarietySetup.cs`,`Editor/EnemyVarietyChecks.cs`. New assets:13source copies,Spider.mat,8prefabs di `Prefabs/Enemies/Variety/`,dan metas. Detail lengkap ada di `integrity-manifest.json`,konfigurasi di `variant-configurations.json`. Progress/state/roadmap ditambahkan status12C.3; status terdahulu historis.

Rollback tersedia dari backup12C.3 dan manifest: pulihkan hanya modified baseline paths dan hapus hanya added12C.3 setelah memeriksa perubahan pengguna terbaru; jangan menimpa perubahan sesudah snapshot secara membabi buta.

## 8. Batas visual dan performa

- Capture960×720 memakai camera diagnostik/fill light, bukan final gameplay1080p. Label interaction dunia dapat menutupi monster; capture Knight berada pada orange combat telegraph, bukan bukti base material selalu orange.
- Archer memakai fallback arm/body release, bukan authored bow clip atau projectile bolt khusus. Crossbow tampak rendah pada capture setelah damage/projectile travel. Readability draw/release dan grip sepanjang animasi perlu penerimaan Play Mode.
- Spider rendah/lebar dan floating monster bisa berbeda dari inherited combat capsule. Capsule clearance lolos tidak menjamin kaki/sayap/prop visual bebas clipping seluruh animasi.
- Ghost/BlueDemon masih membawa bahasa bentuk kartun sumber; tint/material tidak membuktikan keseragaman dark-fantasy. Horror memang berbeda siluet/tempo dari Shade, tetapi selera artistik belum disetujui.
- Guardian/Spirit sama-sama melayang tetapi berbeda mesh,HP/DEF,tempo,range dan melee/ranged. Shade menggunakan Ghost sama dengan Spirit tetapi ukuran/kecepatan/role berbeda; bukan model unik untuk setiap role.
- Tidak ada full environment overhaul. Diagnostic-style labels,geometri dan pencahayaan baseline tetap terlihat.
- Activation/budget membatasi additional AI dan animator; animator aktif memakai AlwaysAnimate agar pose konsisten. Resident tidur mematikan graph, tetapi instance/mesh tetap tersimpan sampai restart/unload. Death graph dapat overlap dengan spawn berikutnya. Existing AI tidak termasuk budget ini.
- **Belum ada profiling Windows1080p; tidak ada klaim60FPS**, GPU/CPU frame time,atau kelayakan hardware expo. Tidak ada physical DS4 test.

## 9. Checklist manual Play Mode — semuanya pending

- [ ] Main Stage1–5 berurutan; identifikasi roster dan siluet dari kamera gameplay, bukan kamera evidence.
- [ ] Nilai pacing,quiet spaces,kelompok Archer+Knight,Crawler+Spider,Spirit+Guardian,dan pendekatan kedua boss; cek difficulty dan konsekuensi tanpa reward tambahan.
- [ ] Amati patroli bolak-balik/guard,aggro,disengage,sleep/wake saat mendekat/menjauh/backtrack; periksa pop-in dan boundary warp di Stage4/5.
- [ ] Periksa Archer grip,anticipation,release/projectile alignment; melee windup/parry; Spider Bite,Guardian/Shade Headbutt,Horror Punch,Knight swing.
- [ ] Periksa clipping semua animated limbs/weapon/armor/sayap,ground contact,foot sliding,death pose,terutama Spider dan Horror dekat tembok/pilar.
- [ ] Lalui pintu/gate/puzzle/checkpoint dengan resident hidup; pastikan ruang Ethan dan camera visibility memadai.
- [ ] Masuk arena Warden/Unremembered dengan resident approach hidup; cek visibility boss,isolasi tambahan,dua phase,Seal/Release.
- [ ] Mati pada checkpoint awal/lanjut lalu restart; cocokkan living reset dan dead persistence.
- [ ] Gunakan **DS4 fisik**: gerak,dodge,parry,attack,interact,pause,respawn,restart,transition,ending confirmation.
- [ ] Profile Windows build1920×1080 pada hardware target:CPU/GPU frame time,p95/p99,GC,skinned meshes/Animator,spawn/death spikes,memori sepanjang campaign. Catat hardware/settings dan target frame budget sebelum menyatakan performa layak.

**Batas akhir: Phase12C.3 selesai implementasi/otomatis; manual acceptance pending. Tidak memulai Phase12C.4.**
