# Phase15A — Dark Fantasy UI Overhaul

**UI1–UI8 lulus untuk integrasi Editor, pemeriksaan capture PlayMode, regresi dan preservasi. Penerimaan manusia/DS4 fisik/performa Windows target masih pending. STOP setelah15A.**

Unity6000.6.4f1 / URP17.6.0. Buka `Assets/_Project/World14C/ThreeRegions.unity`. Lima scene campaign legacy tetap tersedia. Acceptance machine-readable: `Evidence/Phase15A/acceptance.json`; verifier: `Evidence/Phase15A/verify.py`.

## 1. Audit, lisensi dan rollback

Baseline:4.042 file source/config/docs, ukuran seluruh proyek2.656.205.521byte. Progress/state,14C,cleanup,12B5A/12C5, HUD, Health, PlayerStats, RPG/inventory/item, EchoEnergy, Memory, bosses, objective, lifecycle dan input ditinjau. Pemeriksaan proses awal hanya menemukan OpenCode CLI+service, tanpa Unity Editor/writer lain. Runner menolak menjalankan Unity kedua. Ini snapshot proses, bukan surveillance writer kontinu.

Paket aktual **EMBERHOLD FREE v1.0**, VinniBr, copyright2026, ditemukan di `D:/THEHOLLOWui/emberhold-free-v1.0/emberhold-free`.440file/4.091.025byte:337PNG,52SVG,25WAV termasuk sampler,24OGG,2TXT. README menyatakan52ikon,25elemen UI,24suara. PNG individual, bukan atlas; ikon32/64/128px, parchment/white. Tidak ditemukan font, prefab, demo scene atau source PSD. Dimensi setiap PNG dan hash semua file: `external-assets.json`.

Lisensi lokal royalty-free mengizinkan proyek/game komersial, modifikasi/recolour/resize, tanpa atribusi wajib. Melarang redistribusi sebagai asset pack/template/collection, klaim authorship, dan training ML/generative. Integrasi game diizinkan. Salinan terms: `Assets/_Project/UI/EMBERHOLD-LICENSE.txt`; asal: `Assets/_Project/UI/PROVENANCE.md`. URL author dari README: https://victorgabrielf.itch.io/emberhold-dark-fantasy-ui-kit-matching-sfx . Tidak ada download aset.

Recovery mengikuti prosedur ZIP selektif lokal:8file HUD/status/test-routing current dalam `rollback-source-delta.zip`, CRC dan hash baseline diverifikasi. ZIP14A/14B tidak menyimpan HUD current yang byte-identik sehingga delta dibutuhkan. Tidak ada clone/full backup/folder fase eksternal. Tidak ada repository Git/commit.

## 2. Manifest impor

**23file asli,128.149byte:**19PNG+3OGG+1lisensi. Hash sumber=impor; detail source/destination/size/SHA256 pada `imported-assets.json`.

- Panel: `panel_plain`, `panel_ornate`, `panel_inset`, `tooltip`.
- Bar: `bar_frame`, `bar_fill_hp`, `bar_fill_mp`.
- Slot: `slot_empty`, `slot_selected`.
- Button: `btn_standard_normal`, `btn_standard_hover`, `btn_standard_pressed`, `btn_standard_disabled`.
- Ikon white64: `sword`, `attack`, `potion`, `scroll`, `heart`, `shield`.
- OGG: `ui_panel_open`, `ui_panel_close`, `ui_confirm`.

Resource path: `Assets/_Project/UI/Resources/HollowUI`. Texture2D default, no mipmaps, clamp/bilinear, uncompressed; IMGUI GUIStyle border melakukan nine-slice. Font built-in Unity; tidak ada font pihak ketiga. Sword dipakai untuk Sword/Greatsword; ikon generic attack mewakili Battle Axe karena artwork axe khusus tidak tersedia. Substitusi ini tidak mengubah tipe/statistik item.

## 3. Arsitektur dan binding

Produksi memakai **IMGUI `Stage01HUD`**, bukan UGUI/TMP/UI Toolkit. Owner existing diperluas menjadi partial `Stage01HUD.DarkFantasy.cs`; tidak ada UI prefab/Canvas/EventSystem baru dan tidak ada perubahan serialized scene/prefab. Struktur presentasi: HUD corner panels → inventory/journal/modal overlay → boss bar kontekstual. Resource/style dicache. Legacy renderer lama disimpan sebagai metode tidak dipanggil untuk referensi, bukan HUD aktif kedua. Diagnostic `CombatHUD`/`EnemyEncounterHUD` dan transition presenter existing tetap sesuai fixture masing-masing.

| Presentasi | Sumber authoritative |
|---|---|
| HP current/max, death/respawn | `Health`, existing `PlayerRespawn` |
| Energy/counter readiness | `EchoEnergy.Current/Maximum/CounterCost/CooldownRemaining/CounterUnlocked` |
| Level/EXP/cap/potion | `PlayerRpg`, tanpa ledger tambahan |
| Inventory/equipment |8slot `Inventory`, `ItemDefinition`, `PlayerRpg.TryEquip`, `PlayerStats.Attack` |
| Objective/progress/feedback | `IStageStatus`, region current melalui `WorldSession` |
| Journal | `PlayerMemory.GetEcho`, `JournalText` existing; lore asli |
| Boss | `LastWarden` architecture existing termasuk The Unremembered; `Health`, `Engaged`, `PhaseName`, `Cue` |
| Prompts | `StageInteraction.Current.Prompt` dan control scheme/binding existing |

HUD: health merah dan damage-trail bronze interpolated unscaled, angka/fill aktual langsung; energy biru; EXP tipis/level-up3detik; objective kanan atas; prompt/feedback bawah; senjata/potion kanan bawah. Damage-trail boleh masih penuh sesaat setelah damage, sementara angka/red fill sudah benar. UI tidak mengendalikan damage, timing, reward atau progression.

Inventory grid4×2 bernomor mempertahankan urutan navigasi existing. Selection, jumlah, equipped indicator dan tooltip menampilkan nama/deskripsi/type/attack bonus/healing aktual. Tooltip fixed di dalam panel, tidak keluar screen. Hanya owned item, tidak ada rarity buatan atau auto-grant reward. Greatsword/Axe ditambahkan hanya dalam runtime test fixture. Guardian Blade tetap melalui reward existing. Tidak ada API unequip existing sehingga tidak dibuat tombol palsu. Potion tetap melalui Q/Triangle existing, bukan aksi konsumsi baru di inventory.

Journal menampilkan hanya memory diperoleh, daftar selection dan scroll lore; missing entries tidak diberikan. Pause: Resume/Restart Stage saja; settings/menu/exit belum tersedia pada sistem existing. Death/completion/final-choice juga diberi tema yang sama dengan aksi existing. Boss bar aktif hanya saat encounter aktif dan tidak defeated/paused/dead/completed/choice; kedua boss diuji pada produksi legacy, tidak diintegrasikan ke world14D/14E.

Layout virtual1280×720 dengan skala `min(width/1280,height/720)` serta posisi relatif width/height. Ini padanan scaling untuk IMGUI, bukan CanvasScaler. Diverifikasi16:9 pada1920×1080,1600×900,1280×720; ultrawide/resolusi lain bukan klaim acceptance.

## 4. Input dan audio

Keyboard: Tab inventory; arrows sequential slot/list; Enter equip/journal/confirm; Escape cancel/pause; E interact/continue; Q potion; R counter. Gameplay LMB/RMB/F/Space tetap. DS4 virtual: Touchpad inventory, D-pad/left stick navigation, Cross confirm, Circle cancel, Options pause, Square interact, Triangle potion, L2 counter, R2 attack/R1 heavy/L1 parry. Prompt mengikuti control scheme; non-DS4 memakai nama directional generic.

Mouse hover/select/equip memakai existing InputSystem UI/Point dan UI/Click, konversi koordinat screen→IMGUI, tanpa input owner kedua. Pointer diam tidak menimpa keyboard selection. Tombol menu lain memakai native IMGUI hit testing; scrolling journal native IMGUI. Automated mouse slot/equip lulus; native menu mouse clicks dan scrolling desktop nyata masih checklist manual. Keyboard/DS4 memakai existing suppression dan timeScale. UI sounds melalui satu AudioSource volume0,18 di HUD existing; tidak ada AudioListener baru. Open/close/confirm restrained; belum ada acceptance mendengar manusia atau hover sound repetitif.

## 5. Gate dan hasil test

Semua hasil berikut **actual process exit0**, log serta `*-result.json` disimpan di `Docs/Evidence/Phase15A`.

| Gate | Bukti |
|---|---|
| UI1 |440external manifest, license/provenance,23import hash match |
| UI2 |`audit-import-02`, `live-ui-hierarchy.tsv`, binding source audit |
| UI3 |`ui-final-09`: HP/Energy/EXP/level/potion/respawn actual state |
| UI4 |`ui-final-09`: quantities, mouse select/equip, keyboard/virtual DS4 equipment/tooltip |
| UI5 |`ui-final-09`: journal lore, pause resume/focus, both boss show/hide/defeat/restart |
| UI6 |`three-region-ui-final`:14.414per-frame UI samples, original HUD identity/unique camera/listener/PlayerInput, no EventSystem; full14C route/checkpoint/reload assertions |
| UI7 |14A `foundation-final`,14B `connection-final`,14C `three-region-ui-final`, `legacy-final` integrated incl parry13A.1/five-stage campaign; five standalone below |
| UI8 |23final PlayMode PNG, visual inspection, memory/frame samples, preservation/storage manifests |

Standalone: `legacy-SetupPlayModeCheck`, `legacy-PlayerMovementChecks`, `legacy-DungeonPrototypeChecks`, `legacy-CombatChecks`, `legacy-EnemyParryChecks` semuanya exit0. Runtime final09 sesudah polish kecil ikon/slot number/disabled equipped visual; final08 sebelumnya juga lulus. Regresi gameplay luas memakai implementasi runtime sama sebelum polish visual tersebut; final09 kembali menguji fungsi UI dan bosses setelah polish.

Traversal: Forsaken→Drowned→Archive→Drowned→Forsaken, lalu additional checkpoint/reentry/reloads. `three-region-ui-final/traversal-ui-observations.txt` mencatat14pergantian region dan14.414samples. HP/Energy/EXP/weapon/potion/inventory/objective cocok setiap sample. Tidak ada reset owner. Gameplay assertions lama tidak dilonggarkan; routing evidence lokal dan tambahan observer saja.

Riwayat kegagalan dipertahankan: compile audit Stage01Path; ui01 float event/UGUI namespace; ui02 fixture journal selection persisted; ui03 duplicate checkpoint Commit; ui05–07 batch GameView mouse injection; observer awal Editor RuntimeInitialize tidak menghasilkan evidence walau14C gameplay lulus. Perbaikan menggunakan actual InputSystem pointer dan explicit per-frame observer dengan completion assertion. Final run yang tercantum di tabel lulus, kegagalan tidak disembunyikan.

## 6. Bukti visual

`Evidence/Phase15A/ui-final-09/`:23PNG actual **ScreenCapture PlayMode termasuk IMGUI**, bukan camera-only. Untuk masing-masing3resolusi: `01-gameplay`, `02-low-health`, `03-inventory-equipment-tooltip`, `04-journal`, `05-pause`, serta `08-boss-The-Last-Warden` dan `08-boss-The-Unremembered`. Tambahan1080p: `06-controller-equipment`, `07-controller-journal` dengan lore unlocked. Hash/dimensi: `preservation.json`.

Capture final09 inventory720p, boss1080p, journal1080p serta capture final08 gameplay1080p, inventory900p, pause720p, boss900p/controller1080p diperiksa langsung. Teks utama terbaca, selected border terlihat, tooltip dan controls berada dalam panel, center gameplay tetap terbuka di HUD biasa. Bronze damage trail jelas berbeda dari red fill tetapi pada capture sesaat damage masih dominan. World-space/debug labels produksi masih dapat berada dekat panel; art acceptance manusia dan gameplay visibility dalam gerak tetap pending. Final09 hanya polish heart/nomor slot/disabled equipped dari final08.

## 7. Performa dan storage

- Final09 paused Editor,180frame per kondisi: HUD enabled mean **17,2483ms**, disabled **13,2660ms**, selisih **3,9824ms**. Total allocated **546.982.271byte (~521,64MiB)**. Seluruh owner dinonaktifkan untuk pembanding, bukan isolated GPU UI profiling.
- Final08:19,0624/9,2548ms; ui04:10,3757/9,6252ms. Variabilitas ini melarang menyimpulkan budget pasti atau60FPS. Editor, capture, compilation/cache dan observer memengaruhi hasil.
- `GC.GetAllocatedBytesForCurrentThread` mengembalikan0 pada180frame. Ini **tidak membuktikan allocation-free**; IMGUI/string formatting tetap berpotensi alokasi. Perlu Unity Profiler allocation callstacks pada target. Canvas rebuild tidak berlaku karena tidak ada Canvas; IMGUI repaint cost belum diisolasi.
- Final traversal observer:476.117.735byte allocated (~454,06MiB),1.004.740.608reserved,4scenes/11active enemies/15particles/29lights; load4435,81/393,26/431,56ms,max observed delta510,49ms. Run14C sebelumnya tanpa observer tambahan:480.699.217byte,load637,06/111,53/90,38ms,max420,63ms. Observer sengaja melakukan scene-wide searches per frame untuk assertions; angka ini bukan production performance estimate.
- Payload impor128.149byte; UI folder termasuk meta/provenance182.633byte. New C#37.648byte. Snapshot sebelum final docs:proyek2.916.592.339byte,kenaikan260.386.818byte (~248,32MiB),evidence258.918.597byte. **Exact final snapshot** sesudah docs/verifier: `storage-final.json`; seluruh ukuran termasuk cache dan log/capture regresi, bukan ukuran build atau asset bloat.
- Tidak ada source external dihapus. Failure diagnostics dan regression evidence disimpan; tidak dilakukan cleanup menyeluruh yang berisiko terhadap baseline. Tidak dibuat PSD/demo/full-pack duplicate.

## 8. Preservasi

Verifier terhadap4.042baseline files:0deleted,0protected mismatch; original `.unity/.prefab/.asset/.mat/.meta` tidak berubah. Lima production scenes,14A/14B/14C, combat/parry/boss/RPG/EXP/checkpoint source tetap hash-identik. Seluruh5.347external sebelumnya+440UI external=**5.787file external** hash-identik. Existing GUID tetap; semua GUID Assets unik. ZIP8file cocok baseline.

Existing intentional changes: `Stage01HUD.cs`; empat regression runners (`ThreeRegionChecks`, `FirstConnectionChecks`, `ParryAnimationChecks`, `ComboCombatChecks`); dua generated csproj; progress/state/Expo docs. Baru: presentation partial, audit/UI tests/traversal observer, selected UI resources+metadata/provenance dan report/evidence. Tidak mengklaim file yang sengaja dimodifikasi byte-identik.

## 9. Batas dan checklist manual

- [ ] Physical DS4: hotplug, actual button labels, hold/release, focus setelah tutup menu.
- [ ] Native desktop mouse: semua Close/Journal/Back/Pause/Restart/final-choice clicks, wheel/scrollbar dan mixed-device switching.
- [ ] Penerimaan artistik manusia: readable saat bergerak, low-HP trail, semua long lore/item descriptions, icon substitution Battle Axe, overlap world labels.
- [ ] Mendengar mix open/close/confirm pada speaker/headphone dan kecepatan menu nyata.
- [ ] Windows RTX4050/16GB1920×1080: CPU/GPU/GC/UI profiler, frame pacing, memory, loading; belum klaim target60FPS/build-ready.

Tidak ada blocker lisensi atau regresi otomatis. Batas sistem existing: tidak ada unequip/rarity/settings/menu/exit API; tidak dibuat kontrol palsu. Fisik DS4/manual artistic/audio/target profiling belum diterima. **STOP15A;14D/14E tidak dimulai.**
