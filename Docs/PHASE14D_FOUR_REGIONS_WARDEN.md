# Phase14D — Four Regions / Last Warden

## Status aktual 2026-11-07 — 38 skenario / 10 gate otomatis PASS

**Plan01–08 otomatis selesai; status `awaiting_human_verify`.** `acceptance-02-final-check.json` actual verifier exit0 memvalidasi D1audit/preservation, D2ownership/preload, D3spatial/navigation, D4traversal, D5boss, D6combat/parry, D7reward, D8timeline/reload, D9earlier content/UI, D10regression/handoff. Checklist manual tetap belum lulus. Tidak ada blocker layanan aktif; langkah berikutnya validasi manual oleh pengguna.

Scene playable: `Assets/_Project/World14D/FourRegions.unity`. Empat region Forsaken↔Drowned↔Archive↔Broken Sanctum telah terhubung fisik dengan satu player/kamera/AudioListener/input/HUD/WorldSession. Root Sanctum `(12,-8,310)`; connector20m/turun2m/lebar4.6m; arena absolut x[3,21]/z[333,352]. Endcap terakhir tetap tertutup.

`acceptance-02-four-region` Unity/wrapper exit0 menjalankan rute input Gamepad penuh sebelum fixture combat/state; `acceptance-02-lifecycle` exit0. Seluruh delapan regresi selesai dengan actual exit0. Corrected aggregate dan final verifier exit0 memvalidasi38skenario beserta assertion/log/trace/timing. Freeze dan log/result aktual berada di `Docs/Evidence/Phase14D/`; status akhir10gate ada di `acceptance.json` dan `acceptance-02-final-check.json` bagian data.acceptance. Field envelope lama gameplayAcceptance=PENDING bukan status agregat; status otoritatif adalah acceptance.json.

### Hasil otomatis aktual

| Run (prefix acceptance-02-) | Unity/wrapper exit | Assertion utama |
|---|---:|---|
| four-region | 0 | Inisialisasi, ownership,9.155baris rute maju/balik, combat/reward/timeline/reload |
| lifecycle | 0 | Preload sentinels, Warden permission, stage timeline |
| foundation | 0 | Kontrak14A, state coherent dan observer |
| connection | 0 | Regresi14B |
| three-region | 0 | Regresi14C |
| dark-ui | 0 | UI15A |
| focused | 0 | Parry15B:4senjata,11buffer cases,32immediate/16recovery,4buffered+4rejected |
| combat | 0 | Shared combat |
| enemy-parry | 0 | Enemy/parry |
| integrated-legacy | 0 | Pose assertions,Stage01–05,Core,RPG,Memory,connected-world,combo/styles |

Agregasi awal exit1 hanya karena `transform.position==...` terbaca assignment. Koreksi `=(?!=)` tetap menolak assignment asli, ditambah compound assignment/direct-motion ber-spasi;15kasus predicate dan negative cases perubahan frozen runtime lulus (contract exit0). Agregasi corrected exit0. Tidak ada tes Unity selesai yang diulang pada continuation ini.

Amendment verifier memverifikasi35hash bukti asli (freeze,launch/result/log,TSV dan aggregate gagal). Semua runtime/scene/assets/GUID/settings/packages/runner identik freeze acceptance-02. Hanya verifier dan satu baris izin dokumen naratif dalam allowlist direvisi; before/after hash tercatat di `acceptance.json.verifierAmendment`. Fingerprint asli pada hasil proses tidak diubah.

Preservasi terhadap4.973baseline:4.954file identik,19perubahan exact-approved,0deletions,589GUID unik;5.787external entries hash-identik. Census penuh dan snapshot byte ada pada report verifier; output report tidak menghash dirinya sendiri. Tidak ada clone, asset download, cleanup, atau HTTP429 baru.

### Echoes of Wisdom dan identitas visual

`Docs/ECHOES_OF_WISDOM_NARRATIVE.md` memuat tiga nilai inti, lima tema region, proposal The Forgotten Promise dan refleksi journal. Wording disesuaikan canon: dungeon menahan entitas, bukan orang tak bersalah. Narasi baru **deferred**, tidak ada perubahan pickup/Memory Echo/Journal/UI/ending. Pengujian koleksi/persistensi proposal belum berlaku karena belum diimplementasikan.

Identitas true3D low-poly dark fantasy, kamera isometrik, URP, material/model existing dipertahankan. Penilaian artistik, audio dan readability akhir tetap manual. GDD hanya disinkronkan untuk hasil nyata; **finalisasi GDD menunggu game selesai**.

### Perilaku implemented dan perbaikan terverifikasi

- Warden existing dua fase, Guardian Blade+4, EXP25 stabil, parry .20/.25/1s dan buffer100ms dipertahankan. Kemenangan basic-only memakai serangan nyata; damage injeksi hanya fixture threshold/timeline, bukan bukti kemenangan/travel.
- Sebelum commit kemenangan, defeat/loot/equipment/EXP rollback bersama saat mati atau restart dari region sebelumnya. Commit checkpoint **berbeda** menyimpan semuanya; checkpoint aktif yang sama tidak autosave.
- Dua actual unload/reload Sanctum (alive/untaken dan defeated/collected), sentinel pause/reentry/disable, guard current/pinned/engaged/projectile, grounding, snapshot empat region dan teardown diuji.
- Filter bake baru mengabaikan collider gate di bawah parent nonaktif; repair hanya NavMesh14D dengan GUID tetap. WorldSession memakai guard privat `publishingRestore` agar recursive restart/commit/enter/unload ditolak, sambil mempertahankan kontrak14A bahwa observer melihat `Restoring == false`. Acceptance-01-foundation menemukan inkompatibilitas versi awal; foundation-guard-02 lulus setelah koreksi, lalu seluruh acceptance dibekukan ulang. RED/GREEN dan kegagalan fixture tetap disimpan; ringkasan01–06 ada di `.planning/phases/14d-broken-sanctum/`.

### Peta assertion acceptance (status final mengikuti acceptance.json)

Inspeksi ekspor terbaru7November: PDF6halaman/1embedded image pada halaman4,16.931karakter,0text block di luar halaman; PNG1680×1470 tetap hash-identik dengan diagram yang telah dibaca visual. Teks/layout diperiksa memakai PyMuPDF; template asli hash-identik. Hash ekspor dicatat oleh final verifier.

Inspeksi referensi scene baru:0GUID unresolved pada ArchiveThroughRegion/FourRegions/SanctumRegion. UniversalAdditionalCameraData berasal dari package URP (`a79441f348de89743a2939f4d699eac1`), bukan asset hilang. Metadata package dibaca read-only; Library tidak dihash/dihapus.5.787file external asset baseline diperiksa,0hash mismatch.

Semua path di kolom harness berada di `Assets/_Project/Editor/`. `World` adalah `FourRegionChecks.World.cs`, `Boss` adalah `FourRegionChecks.Boss.cs`, `Timeline` adalah `FourRegionChecks.Timeline.cs`, `Lifecycle` adalah `FourRegionLifecycleChecks.cs`. Marker hanyalah penunjuk grup; kelulusan memerlukan actual exit0, full-log hash, fingerprint freeze, assertion source dan trace/timing yang cocok. Bukti historical bukan pengganti run final.

| ID | Assertion/harness |
|---|---|
| S01 | WorldTests initialization/Ownership; generator missing-script validation; Lifecycle preload |
| S02 | WorldTests identity across route; Timeline ReloadSentinels/Ownership |
| S03 | Walk camera continuity/readability; Ownership camera/listener count |
| S04 | Walk HUD current status; Ownership target binding; PickupFixture slot text; DarkUI regression journal |
| S05 | WorldTests locked seal then Archive→Sanctum Walk |
| S06 | WorldTests reverse crossing with retained puzzle/sword state |
| S07 | Route/Navigate Gamepad input to approach checkpoint |
| S08 | Uninterrupted reverse trace ends Forsaken, same player/load count |
| S09 | WorldTests fixed roots/arena; Timeline resident home/patrol/boundary |
| S10 | Support ray samples, full bidirectional NavMesh, Walk ground/seam checks |
| S11 | Trace region sequence/hysteresis; per-frame displacement; no Place in World harness |
| S12 | Lifecycle preload sentinels; Timeline paused reload/reentry/disable, subscriptions |
| S13 | World key/levers/fragments/symbols; Timeline population; generator final endcap; Ownership no Stage5 |
| S14 | Boss approach no chip; Lifecycle BossPermission noncurrent/inactive/restoring and retreat |
| S15 | Boss authored strike arrays and observed Trial pattern/damage |
| S16 | Boss threshold/transitionPause/one transition and LastStand sequence |
| S17 | Boss basic-only victory, EXP25/revelation/gate, postdeath cleanup |
| S18 | Boss HUD phase/HP/pause/inventory/death/defeat; Timeline paused reentry |
| S19 | Timeline committed restart/death and defeated actual reload |
| S20 | Timeline uncommitted death and earlier-region restart rollback |
| S21 | Boss windup/phase2 death; Lifecycle permission; Timeline engagement unload guard |
| S22 | Boss pre-victory rejection; Timeline/Boss actual E/Square pickups |
| S23 | PickupFixture full inventory retry/one item/UI slot |
| S24 | PickupFixture exact+4/equip no stacking/dummy damage; completion constraints |
| S25 | PickupFixture repeat rejection; Timeline new-instance stable EXP; Lifecycle dead restore |
| S26 | Timeline inventory/equipped/level/EXP snapshot, rollback re-earn |
| S27 | Boss F/L1, Judgment, WeaponCancelTests; AttackParry frozen regression |
| S28 | Boss R Echo cost50/cooldown4/damage; parry+25; forbidden states |
| S29 | Boss basic/heavy/combo/Echo/dodge/LOS and Combat regression |
| S30 | Boss extra-player/extra-boss collider dedup; waiting beyond hit frame |
| S31 | BufferSafetyTests and unchanged focused regression lifecycle/cancel cases |
| S32 | Timeline four-region StateKey observers; rejected reentrant mutation, grounding and unload guards |
| S33 | WorldFoundationChecks.Run actual fresh process |
| S34 | FirstConnectionChecks.Run actual fresh process |
| S35 | ThreeRegionChecks.Run actual fresh process |
| S36 | DarkUIChecks.Run actual fresh process |
| S37 | AttackParryChecks.Run four styles,11buffer cases,32immediate+8extended timings |
| S38 | Combat/EnemyParry/ParryAnimation integrated; five legacy stages/core/RPG/Memory/combo/styles/pose |

### Checklist manual

1. Buka FourRegions di Unity6000.6.4f1; jalani rute maju/balik dengan kontrol normal, periksa feel, camera, occlusion dan keterbacaan koridor.
2. Periksa windup Warden, perubahan fase, death/defeat bar, motion, art dan audio.
3. Ambil/equip Guardian Blade+4; uji mati sebelum commit dan sesudah checkpoint berbeda.
4. Uji DS4 fisik USB/Bluetooth, empat gaya senjata dan parry recovery.
5. Build/profiling Windows pada perangkat target; belum ada klaim60FPS/build acceptance.

**STOP14D.** Tidak ada integrasi Heart/final boss/ending baru. Bagian berikut adalah catatan historis audit/resume; statusnya bukan kondisi terkini.

## Riwayat resume 2026-10-31 — plan02 selesai saat itu

Preflight resume exit0; workspace tanpa Git,0actualEditor. Stage04 world-mode binding dan dispatch WorldRegion diimplementasikan. `lifecycle-green-04` Unity/wrapper exit0: preload sentinels, permission, completion tanpa freeze, shared checkpoint restart/respawn dan flag/gate/boss timeline pada fixture terisolasi. Expected RED dan dua kesalahan asumsi fixture dikoreksi tanpa perubahan balance; satu startup Editor exit-1 sebelum test disimpan. Rincian `.planning/phases/14d-broken-sanctum/14d-02-SUMMARY.md`. Belum ada FourRegions; berikut03.

**2026-10-31: audit, perencanaan, dan plan01 runner selesai (1/8). Implementasi gameplay dan acceptance14D BELUM selesai. Eksekusi plan02 terblokir layanan subagent HTTP429 (usage limit); tidak ada runtime/scene baru. Scope tetap14D.**

## Handoff terblokir — 31 Oktober 2026

- Delapan plan diperiksa; blocker perencanaan sudah ditutup. Plan01 menghasilkan runner/verifier, kontrak38skenario/10gate pending, dan enam perubahan routing-only pada helper Editor. Summary: `.planning/phases/14d-broken-sanctum/14d-01-SUMMARY.md`.
- Contract all-scope exit0,26 kasus selector C# murni; preflight dan preservation exit0. Ini bukan Unity compile atau gameplay pass. Initial scene audit Unity exit0 tetap satu-satunya Unity run fase ini.
- Dispatch plan02 gagal HTTP429 sebelum executor bekerja. Inspeksi sesudahnya: Stage04Progress dan WorldRegion masih baseline; tidak ditemukan file FourRegion. Lanjut dari `14d-02-PLAN.md` setelah layanan tersedia, bukan mengulang baseline/plan01.
- Semua38skenario dan10gate belum diterima. Traversal empat region, kedua fase Warden dalam connected world, reward, checkpoint, UI/parry serta regresi baru belum dijalankan. Tidak ada perbandingan performa gameplay14D atau manual acceptance.
- GDD ditinjau dan PDF diekspor ulang untuk status terblokir ini. Diagram tetap tiga region karena alur implemented belum berubah. Template asli dilindungi. Tidak ada cleanup/deletion.

## Audit awal aktual

- Wajib baca: `AGENTS.md`, `DEVELOPMENT_PROGRESS.md`, `.planning/STATE.md`, cleanup policy, laporan14A/B/C dan15A/B. Source aktual ThreeRegionSetup/World, WorldSession/Region, Archive adapter, Stage04Progress/Zone/Sword, LastWarden, population/reward/navigation, HUD15A, parry15B dan tests diperiksa.
- **Baseline fresh sebelum edit:** `Docs/Evidence/Phase14D/baseline.json`,4.973file,769.564byte manifest; SHA256/ukuran Assets,Packages,ProjectSettings,Docs,.planning dan seluruh root files. Termasuk GDD editable/root PDF/template serta historical evidence. Library tidak dihash. Tidak ada ZIP/backup/clone/folder eksternal/delete.
- Process snapshot menemukan Unity Hub/licensing dan Hub `resources/unity.exe serve`, **bukan Editor**. Check ulang tepat sebelum launch:0actualEditor. Tidak kill/lock cleanup.
- Unity6000.6.4f1 actual EditMode `SanctumWorldAudit.Run`: **exit0**,22:07:04–22:08:55+07:00. `HOLLOW_14D_INITIAL_SCENE_AUDIT_OK`. Lima scene dibuka read-only; setiap `dirty=False`,0missing scripts. Script tidak memanggil SaveScene/SaveAssets. Log/exit/95-line geometry TSV tersimpan di evidence14D. Ini bukan PlayMode/traversal/boss pass.
- Perbandingan sesudah run: semua baseline source/runtime/scene/assets/docs utuh; satu generated `Assembly-CSharp-Editor.csproj` berubah karena source audit baru. Tidak ada baseline file terhapus. Final daftar audit pada `initial-preservation.json`.

## Geometry hasil aktual

| Region | Root | Collision bounds min→max |
|---|---|---|
| Forsaken | `(0,0,0)` | `(-10.25,-.5,-2.25)`→`(34.25,3.6,62)` |
| Drowned-through | `(0,-4,84)` | `(-10.25,-4.5,81.75)`→`(18.25,-.4,166)` |
| Archive | `(12,-6,190)` | `(1.75,-6.5,187.75)`→`(26.25,-2.4,288.25)` |
| Sanctum original/local | `(0,0,0)` | `(-10.25,-.5,-2.25)`→`(10.25,3.6,58.25)` |

Archive actual endcap `(12,-6,288)`,exit trigger `(12,-5,284)`,gate `(12,-6,272)`. Sanctum center entrance endcap `(0,0,-2)` diapit side endcaps x±4; checkpoints `(0,.05,0)`/`(0,.05,20)`,arena x[-9,9]/z[23,42],boss `(0,.05,34)`,gate z42,reward z46,exit z54,last endcap z58. Dua resident CorruptedKnight pada(-2,.05,12)/(2,.05,15),arenaBoundary18;stable IDs masih kosong pada source legacy.

**Usulan terukur, belum baked/validated:** pilih connector20m/turun2m dari portal Archive288 ke Sanctum308. Karena entrance Sanctum local z−2, root menjadi **`(12,-8,310)`**,yaw0. Pilihan20m/2m adalah rekomendasi desain dalam discretion, bukan angka yang ditemukan dalam scene. Turunan Archive membuka hanya endcap288; turunan Sanctum membuka hanya center entry−2. Exit58 tetap tertutup: tidak ada Region5. Ground, slope, agent clearance, nav links dan actual-input walking wajib diverifikasi sebelum transform diterima final.

## Blocker konkret sebelum integrasi

1. `WorldRegion.Bind/Capture/Restore/Enter` hanya dispatch Stage1–3. Stage04 perlu partial world binding seperti Stage03, bukan langsung preload scene legacy.
2. Stage04.Start saat ini Consume StageTravel, restore arrival,unpause,setcheckpoint,invulnerability. CanProgress bergantung entry;CompleteStage freeze;restart local. Semua harus bercabang world-only,legacy tetap.
3. LastWarden belum punya BindWorld/current-region guard; arenaMin/Max adalah absolute x/z. Relokasi Transform saja tidak cukup. Bind target dan arena offset sebelum Awake; tetap satu FSM,dua fase dan data damage sama.
4. Restore `WorldRegion` saat ini **stage flags dahulu, boss FSM kemudian**. Jangan reset boss lagi melalui regional restore event sesudah restore defeated. Cache bossHealth untuk safe unsubscribe seperti legacy teardown fix.
5. Death world memakai checkpoint timeline `WorldSession.Restart`,bukan legacy victory-retained death. Sebelum reward commit,mati harus rollback reward/EXP/gate/defeat bersama;sesudah commit harus retain bersama. Jangan membuat pengecualian boss-only atau auto-commit tersembunyi.
6. HUD15A sudah mengenali Stage04Progress;BindWorld mengganti status tanpa owner baru. Completion world tidak boleh menampilkan Continue/Single-load menuju Stage5. UI15A tetap authoritative,parry15B/core graph tetap byte-preserved.

## Rekomendasi implementasi

1. Tambah Stage04WorldBinding/SanctumProductionRegion,dukungan Stage04 pada WorldRegion,world-gated LastWarden;uji lifecycle sebelum scene derivation.
2. Buat generator additive `FourRegionSetup`,bootstrap baru,ArchiveThrough+SanctumRegion,3nav assets baru;reuse Forsaken14B dan DrownedThrough14C langsung. Seluruh original18scene immutable.
3. Coordinator FourRegionWorld preload inactive→typed bind→activate/register. Empat region resident;controlled reload saja. Crossing hysteresis dan seal mengikuti Archive completion;tidak teleport/fade/Single travel.
4. Tes traversal forward/reverse terpisah dari combat/state fixtures. Matrix10gates/38scenarios dan exact code analogs ada di `.planning/phases/14d-broken-sanctum/14D-RESEARCH.md`.
5. Bekukan final source,lalu delapan regresi actual exit,verifier preservation/GUID/storage dan final documentation. Historical15B runner hardcodes evidence15B: jangan menulis hasil14D ke sana atau menjalankan verifier historis terhadap workspace baru.

## Status gates

Audit initial adalah evidence untuk D1 saja; D1 preservation final belum final acceptance. **D2–D10 seluruhnya pending**,38scenario checklist bukan38pass. Tidak ada runtime edit,scene derivation,PlayMode14D,regresi baru,manual playtest atau performance claim pada pekerjaan research ini.

Parent wajib menyinkronkan hasil aktual ke GDD editable,menjalankan `python Docs/build_gdd.py`,memeriksa halaman/teks/gambar PDF final dan mempertahankan template. Research tidak mengubah desain implemented,tidak menyatakan empat/lima region sudah terhubung. GDD/report final tetap menjadi langkah parent,tidak boleh terlewat.
