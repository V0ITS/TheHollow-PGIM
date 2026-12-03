# Phase15B — Attack → Parry recovery cancel

Status: implementasi dan seluruh gate otomatis lulus. `HOLLOW_PHASE15B_ATTACK_PARRY_CANCEL_OK` diterbitkan verifier exit0 setelah focused/regresi/preservasi lulus. Status sesi `awaiting_human_verify`: marker ini **bukan penerimaan manual**, physical DS4 atau Windows build/performance acceptance.

## Revalidasi terbaru — 2026-10-30, 18:57 WIB

Permintaan15B diulang setelah pekerjaan dokumentasi pengguna. **Tidak ada runtime baru yang diubah:** recovery-only cancel/100ms buffer existing diuji ulang; akar masalah historis tetap Normal-only `CanAct` dan edge input dibuang, bukan attack animation graph. Snapshot baru mencakup `Game-Design-Document-Template.pdf`, `Docs/GAME_DESIGN_DOCUMENT.md`, `Docs/DISK_C_CLEANUP_REPORT.md`, seluruh source/config/aset dan evidence lama. Ketiga file pengguna tidak diedit. Verifier lama tidak dijalankan karena baseline-nya mendahului pekerjaan pengguna; acceptance/manifes historis tetap byte-identik.

Delapan proses Unity aktual memakai prefix `revalidation-20261030-`, masing-masing **exit0**:

| Label sesudah prefix | Metode | Hasil |
|---|---|---|
| focused | AttackParryChecks.Run |32/32 immediate accepted,16/16 recovery;4 buffered +4 rejected;4weapon dan11buffer/lifecycle scenarios lulus|
| combat | CombatChecks.Run |combat lulus|
| enemy-parry | EnemyParryChecks.Run |enemy/resolver/parry lulus|
| foundation | WorldFoundationChecks.Run |14A lifecycle/checkpoints lulus|
| connection | FirstConnectionChecks.Run |14B physical connection/combat/state lulus|
| three-region | ThreeRegionChecks.Run |14C traversal/combat/puzzle/reload/checkpoints lulus|
| dark-ui | DarkUIChecks.Run |15A UI/bindings/resolutions/bosses lulus|
| integrated-legacy | ParryAnimationChecks.RunIntegrated |13A.1 actual pose assertions serta seluruh inherited legacy suites lulus|

`baseline-02` **bukti historis old-code yang asli**, tidak direstore/direrun sekarang. Equivalent32probe sebelumnya menerima16idle/movement tetapi membuang16recovery; sekarang32diterima. **Tidak tersedia old-code baseline buffered/rejected extended**, sehingga tidak dibuat angka before untuk kategori baru.

### Pemisahan clock dan kategori benchmark terbaru

Input timestamp adalah real `InputAction.performed`; state timestamp adalah actual `ParrySystem.OnStarted`; pose timestamp diamati sesudah LateUpdate saat actual right-hand local rotation berubah >0,1° atau position >0,1mm dan graph Sword_Block aktif. Bukan sekadar nama clip. Input diinjeksi sesudah LateUpdate. Simulated clock60Hz terpisah dari wall clock Editor batch; bukan hardware/display latency atau klaim60FPS.

| Kategori | Input→state simulated | State→actual bone simulated | Total input→bone simulated | Buffer wait simulated |
|---|---:|---:|---:|---:|
| Immediate32, termasuk16recovery |16,666–16,668ms|16,666–16,669ms|33,333–33,335ms|tidak buffered|
| Buffered4: Greatsword/Axe heavy active ×F/L1 |66,666–66,669ms|16,666ms|83,332–83,336ms|49,999–50,003ms|
| Rejected4: Greatsword/Axe early startup ×F/L1 |NA|NA|NA|NA; tidak pernah buffered|

Wall-clock immediate input→state **0,283–9,078ms**, state→bone **1,318–7,464ms**, total **1,706–16,542ms**. Wall-clock buffered input→state **2,475–3,949ms**, state→bone **1,621–1,929ms**, total **4,143–5,878ms**, observed-buffer→state **1,823–2,077ms**. Buffer-entry timestamp adalah **observasi pertama post-LateUpdate** atas actual buffered field, bukan instrumentasi write di runtime; input→observasi tersebut16,666ms simulated. Buffer wait50ms tidak dilabeli animation latency. Rejected input benar-benar performed tetapi tidak OnStarted/parry pose selama **2.349,998–2.350,002ms simulated** hingga melewati attack completion; latency tetapNA, bukan0 atau full animation delay.

Preservasi supplemental: baseline4.940file (termasuk verifier baru sebelum edit lanjut); final17modified dalam allowlist, **4.923protected unchanged**,0deleted,571unique GUID,148C# hash-identik dengan freeze sebelum seluruh run,5.787external unchanged. Production runtime/scene/prefab/balance/input/meta/animation tidak berubah. Dua existing CS0618 pada EnemyVisualChecks:84 tetap ada saat compile focused; baris obsolete itu tidak diedit, hanya capture helper di file yang sama. Tujuh regresi tidak memiliki warning C#; required logs bebas exception/error C#/failure marker yang diperiksa.

Evidence baru compact di `Evidence/Phase15B/revalidation-20261030-*` (~2,15MiB termasuk snapshot hash; exact bytes di `revalidation-20261030-result.json`). **0PNG/0video/0ZIP baru,0file dihapus/0byte cleanup**; tidak ada clone/library duplikat/backup/archive baru, shared cache cleanup, process kill atau lock removal. Historical captures tetap terlindungi. `-NoCapture` hanya opt-out encoding/image existence; DarkUI mempertahankan26frame wait dan assertions resolusi, ThreeRegion tetap merekam traversal TSV, semua gameplay/graph/pose assertions tetap berjalan. Image-generation verification tidak direrun; jangan menyebut capture baru passed.

Perubahan continuation:11Editor C# (`AttackParryChecks`, `ParryAnimationChecks`, `ComboCombatChecks`, `FirstConnectionChecks`, `ThreeRegionChecks`, `DarkUIChecks`, `HumanoidAnimationChecks`, `EnemyVisualChecks`, `EnemyVarietyChecks`, `LivingDungeonChecks`, `AtmosphereChecks`), runner `run.ps1`, verifier supplemental baru `revalidate.py`, laporan/progress/state/debug. Sepuluh helper suites hanya scoped capture opt-out/routing; AttackParryChecks menambah observasi benchmark. Source freeze tidak disentuh setelah regresi.

Reproduksi: `& Docs/Evidence/Phase15B/run.ps1 -Method AttackParryChecks.Run -Label label-unik -NoCapture`; integrated tambah `-Method ParryAnimationChecks.RunIntegrated -Parry`. Runner menolak existing log/result/folder; parry TSV dirutekan ke label unik. Audit: `python Docs/Evidence/Phase15B/revalidate.py verify` (exit0); jangan gunakan historical `verify.py` untuk workspace sekarang. Marker otomatis tetap **HOLLOW_PHASE15B_ATTACK_PARRY_CANCEL_OK** setelah seluruh current gates. Manual control feel/motion/physical DS4/Windows build/profiling masih pending. **STOP15B; tidak14D/14E atau pekerjaan GDD/PDF.**

Bagian berikut mempertahankan riwayat implementasi dan acceptance sebelum continuation; angka storage/run historis bukan hasil revalidasi terbaru.

## Root cause sebelum perubahan runtime

Baseline aktual `baseline-02` exit0 menguji F dan virtual DS4 L1, RustySword/Greatsword/BattleAxe/GuardianBlade, idle/movement/basic/heavy recovery. **16 input recovery dibuang**, bukan diterima lalu menunggu animasi.16 idle/movement diterima. `PlayerCombat.TryBeginParry` menggunakan `CanAct` yang mengharuskan Normal; seluruh recovery masih Attacking. `ParrySystem` order−110 membaca edge sekali, sebelum combat−100, tanpa buffer. Tidak ada peluang mengulang edge pada boundary.

Audit penuh: PlayerCombat (scheduled sweep, generation, instant fallback, combo queue, Echo), ParrySystem, PlayerInputHandler, IncomingHitResolver, EthanVisualAnimator, HumanoidAnimation, ParryPresentation, Phase13A.1 dan tes Combo/WeaponStyles/EnemyParry. Resolver tetap validasi→consume token→parry→invulnerability→damage. Graph manual memilih Sword_Block berdasarkan state, **bukan Animator exit time**; entry blend75ms, support snapshot, grip tiga style dan return120ms sudah ada. Tidak perlu mengubah graph/clip/Animator/aset.

Baseline input performed→OnStarted=16,667ms simulated; input→perubahan nyata local rotation/position right hand setelah LateUpdate=33,333ms simulated. Wall-clock tiap sample disimpan terpisah di `Evidence/Phase15B/baseline-02/timings.tsv`; fixed simulation bukan klaim device/display latency. Recovery yang dibuang ditulis NA, tidak dibuat angka latensi palsu. baseline-01 exit1 merupakan fixture keyboard bitfield event; diperbaiki memakai StateEvent dan diulang sebelum runtime diubah.

## Kebijakan perubahan

Hanya recovery basic/heavy setelah impact dan batas active selesai yang boleh dibatalkan. Sword opener/fallback instant mempunyai active0; baru eligible setelah synchronous sweep selesai. EchoCounter tidak eligible. Startup/active, dodge, death, stun, suppression, pause tetap memblokir. Satu buffer input100ms untuk edge dekat batas active; tidak memperpanjang expiry dengan spam, terikat generation/equipment, dibersihkan saat pause/reset/death/stun/disable. Cooldown/recovery parry dan attack cooldown tidak direfund. CancelStrike membersihkan scheduled sweep/targets/combo serta generation, tanpa membatalkan damage yang sudah sah. Tidak ada FSM kedua.

Boundary data existing, tidak diubah:

| Aksi | Startup + active | Recovery sebelumnya wajib penuh | Cooldown tetap |
|---|---:|---:|---:|
| Sword/Guardian opener |0+0s (synchronous)|.25s|.5s|
| Sword/Guardian Wide Slash |0+0s (synchronous)|.25s|4s|
| Sword step2 / finisher |.12+.06 / .20+.08s|.32 / .47s|.55 / .80s|
| Greatsword opener / heavy |.40+.10 / .75+.12s|.55 / .80s|1.15 /4s|
| Axe opener / heavy |.18+.10 / .35+.18s|.42 / .60s|.80 /4s|

Detail combo tetap dari `.asset` existing: Greatsword step2 `.40+.10+.55s`, cooldown1.15s, multiplier2.2; finisher `.55+.12+.78s`, cooldown1.50s, multiplier2.8. Axe step2 `.18+.10+.42s`, cooldown.80s, multiplier1.45; finisher `.28+.12+.60s`, cooldown1.05s, multiplier1.8. Sword/Guardian step2 multiplier1 dan finisher1.4; opener1/heavy1.8. Greatsword heavy3.4 dan Axe heavy2.2 tetap. Startup/active tidak dicancel, recovery saja sesudah impact; attack speed, range/arc, damage multipliers, combo follow-up/buffer timing dan cooldown tetap byte-identik.

Parry kini dapat memotong bagian recovery yang tersisa, bukan mempersingkat startup/active atau mempercepat damage/attack cadence. Cooldown yang sudah committed tetap berjalan. Jika scheduled strike belum pernah impact akibat frame melewati seluruh active, query fail-closed sampai combat update menyelesaikan impact; input tidak menghapus hit yang belum diproses dengan menganggap timestamp saja cukup.

## Baseline/preservasi

4.615file source/config/docs,2.917.579.281byte proyek. ZIP selektif lokal82.993byte CRC/byte verified;5.787external hashes cocok. Tidak ada clone/backup penuh/download/folder fase eksternal. Runner membedakan Editor executable dari Unity Hub resources/unity.exe serve; tidak mematikan proses atau menghapus lock. Semua output fase ini di Docs/Evidence/Phase15B. Tidak ada Git/commit. Phase14D tidak dikerjakan.

## Hasil akhir

Seluruh run berikut adalah proses Unity aktual, bukan hasil simulasi runner; log dan `*-result.json` tersimpan di `Docs/Evidence/Phase15B`.

| Run | Cakupan | Exit aktual |
|---|---|---:|
| `baseline-02` | Before:32probe,16recovery discarded/16idle-movement accepted |0|
| `focused-final-02` | After:32/32accepted; recovery-cancel, buffer, hit/chain/lifecycle safety |0|
| `combat` | CombatChecks |0|
| `enemy-parry` | EnemyParryChecks |0|
| `foundation` | Phase14A lifecycle foundation |0|
| `connection` | Phase14B physical connection |0|
| `three-region` | Phase14C three production regions |0|
| `dark-ui` | Phase15A DarkUIChecks |0|
| `integrated-legacy` | Phase13A.1 dan integrated legacy |0|

Integrated log memuat `HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK`, Combo/WeaponStyles/WeaponVisualPolish, Animation/Humanoid/12B5A/Quaternius, Stage01–05/RPG/Memory/Core/PuzzlePolish, EnemyVisual/Variety, Environment/Atmosphere/ConnectedWorld inherited markers. Semua assertions existing yang tidak berkaitan dengan perubahan kebijakan recovery tetap dipertahankan.

Verifier `python Docs/Evidence/Phase15B/verify.py` exit0:12file baseline berubah sesuai allowlist,4.603file baseline terlindungi byte-identik,0deleted,0existing GUID changes,0protected serialized changes,571GUID unik,5.787external file hash-identik,13entry rollback CRC/SHA valid. Hash148C# sama dengan source freeze yang dipakai regresi. Evidence fase sebelumnya tidak diubah.

Warning yang **tetap ada**: dua deprecation CS0618 pada `EnemyVisualChecks.cs:84` (FindObjectsSortMode/FindObjectsByType) di baseline/final focused compilation; file tersebut tidak diedit. Verifier merekam dan mengizinkan hanya warning existing ini, bukan semua warning. Tujuh log regresi tidak memuat warning C#; seluruh required passing logs bebas exception, error C# dan failure marker yang diperiksa verifier. Riwayat failed runs tetap disimpan, tidak dianggap pass.

### Storage

Snapshot sebelum finalisasi dokumen: baseline2.917.579.281byte →3.079.985.377byte, kenaikan162.406.096byte (**154,88MiB**). Evidence Phase15B162.613.372byte (**155,08MiB**), termasuk ZIP selektif82.993byte. Finalisasi dokumen/manifest menggeser ukuran sedikit; angka snapshot terbaru yang otoritatif adalah `Evidence/Phase15B/storage-final.json`, diperbarui oleh rerun verifier terakhir. Ukuran mencakup capture regresi dan cache Unity yang diregenerasi; bukan ukuran build, RAM atau FPS. Tidak ada file baseline dihapus, clone proyek, backup penuh, download, folder fase eksternal atau Git commit.

Manual motion/artistic acceptance, physical DS4, Windows target profiling tetap pending. **STOP Phase15B; tidak memulai Phase14D.**

### Pengukuran ekuivalen runtime

`baseline-02` versus `focused-final-02`, sama-sama PlayMode actual scene/graph,60Hz simulated capture clock,32samples masing-masing (4senjata×2device×4kondisi). Input diinjeksi sesudah LateUpdate; event performed menandai **input diterima**, lalu Update berikutnya memulai state. First actual pose bukan frame entry blend0: sample tulang berubah pada frame berikutnya. Oleh sebab itu **16,666–16,668ms input→state dan33,333–33,335ms input→first actual pose** pada run final. Blend sampai target tetap75ms; tidak disebut zero-latency.

| Recovery basic/heavy, F/L1 | Before | After wall input→state | After wall input→actual pose |
|---|---|---:|---:|
| RustySword |4/4 discarded, NA |0,839–2,321ms|8,421–11,971ms|
| Greatsword |4/4 discarded, NA |0,827–1,693ms|8,782–9,706ms|
| BattleAxe |4/4 discarded, NA |0,794–1,301ms|8,088–11,099ms|
| GuardianBlade |4/4 discarded, NA |1,194–1,652ms|6,546–8,154ms|

Idle/movement accepted before dan after: simulated input→state16,666–16,668ms dan pose33,333–33,335ms; tidak ada klaim mempercepat baseline yang sudah diterima. Wall baseline idle/movement input→state0,871–31,833ms,pose6,011–74,972ms; final0,531–25,726ms,pose6,082–49,393ms. Warm-up pertama lebih lambat. Editor batch fixed simulation dapat berjalan lebih cepat/lambat dari waktu nyata; angka wall ini **bukan hardware input latency/60FPS claim**, tidak boleh dicampur dengan100ms scaled buffer.

## Implementasi dan cakupan tes

- `PlayerCombat`: phase query dari existing activeEnds/impacted/scheduled, guard synchronous sweep reentrancy, captured equipment, cancel generation/hit-set/combo tanpa refund cooldown. Instant fallback kini menulis timing sendiri agar tidak mewarisi activeEnds dari heavy sebelumnya. Echo tetap noncancelable. `SuppressActionsThisFrame` langsung membuang pending parry edge sebagaimana combo queue.
- `ParrySystem`: satu pending edge100ms, hanya jika recovery boundary berada dalam100ms dan cooldown siap. Expiry diperiksa sebelum consume; repeated input tidak memperpanjang deadline. Generation/peralatan/authority berubah membatalkan pending edge. API `TryParry` sendiri tetap immediate bool; buffering hanya jalur input Update.
- `AttackParryChecks`:32probe before/after ekuivalen, real InputAction performed dan OnStarted, observer sesudah LateUpdate mengukur right-hand local rotation >0,1° atau position >0,1mm saat graph Sword_Block. Ini perubahan skeleton nyata, **bukan hanya nama state/clip**; bukan pengukuran photon/display.
- Focused:4senjata×basic/heavy, startup/active/recovery, Sword step2, valid hits retained/dual-collider dedup/reentrant callback, late entrant tidak terkena setelah cancel, no stale attack event/sequence, queued combo dihapus dan next attack step0, exact .20/.25/1 timers, incoming hit duplicate, weapon switching/respawn/dodge/Echo/fallback.
- Buffer:consume sekali, terlalu dini ditolak, expiry lewat frame150ms, repeated edge tidak memperpanjang, hold tidak retrigger, pause/stun/death/reset/disable/input-disable/suppression/forced equipment mutation. Forced switch menggunakan test reflection; equip produksi tetap dilarang selama aksi.
- Assertions lama full recovery parry lock pada ComboCombatChecks/WeaponStylesChecks **diganti eksplisit**, bukan diam-diam dibuang: startup/active masih assert blocked; positive recovery cancel dan cooldown/cleanup dinilai suite15B. Dodge/heavy/equip lock dan seluruh damage/timing/chain assertions lama dipertahankan.
- Graph13A.1, blend75ms/return120ms, clip, skeleton, prefab dan animation assets tidak diedit.

Riwayat retained: `focused-01` exit1 menemukan suppression-after-Update pending edge; perbaikan immediate discard. `focused-02` exit0. `focused-final` exit1 karena fixture membandingkan `Time.time` double dengan float deadline .2 di batas tepat; memakai authoritative float activeUntil dan tetap assert selisih .20±.0001, tanpa mengubah runtime/window. Final rerun terpisah, tidak overwrite logs.

`focused-final-02` exit0. Wrapper batch awal berhenti sesudah sukses karena PowerShell `$LASTEXITCODE` stale dari proses sebelumnya; JSON menyimpan exit Unity aktual0. Runner kini mengembalikan exit0 eksplisit dan regresi dilanjutkan tanpa mengulang/menimpa evidence fokus.

## Reproduksi dan rollback selektif

Jalankan PowerShell dari root proyek:
`& Docs/Evidence/Phase15B/run.ps1 -Method AttackParryChecks.Run -Label nama-baru`
Runner menolak overwrite dan Editor aktif; suite exit sendiri, tidak memakai `-quit`. `-Baseline` hanya untuk source baseline yang direstore dengan sengaja, **bukan** baseline flag pada runtime final. Regresi integrated memakai `-Method ParryAnimationChecks.RunIntegrated -Parry`.

Rollback tidak dijalankan otomatis. ZIP lokal menyimpan13file current sebelum perubahan (termasuk progress/state/debug, dua file yang akhirnya tidak perlu diedit). Periksa CRC dan SHA256 dengan baseline sebelum restore; restore hanya per-file modified allowlist dan hanya jika versi current masih cocok final manifest agar tidak menghapus pekerjaan pengguna berikutnya. Source baru AttackParryChecks dan pasangan meta baru merupakan penambahan terpisah, bukan overwrite asset existing. Jangan menghapusnya tanpa otorisasi cleanup. Tidak ada source/aset lama dihapus atau archive penuh baru. Evidence before/failed/final tetap disimpan.

## Checklist manual tersisa

- [ ] Stage01 atau ThreeRegions: attack→F saat startup/active/recovery dan dekat batas; nilai respons/control feeling serta tidak ada pose snapping.
- [ ] Sword/Guardian, Greatsword, Axe: motion dari basic/heavy/combo→parry dan grip13A.1 dalam gerak, bukan screenshot saja.
- [ ] Physical DS4 L1, USB/Bluetooth, hold/release, pause/resume/focus.
- [ ] Real enemy/boss timing dalam permainan manusia; .20s gameplay window tidak berubah tetapi recovery cancel sengaja memberi opsi defensif baru.
- [ ] Windows player target CPU/GPU/frame pacing/input-to-photon profiling. Tidak ada klaim build-ready,60FPS atau penerimaan artistik/manusia.

## Daftar perubahan yang dimaksud

Runtime hanya `Assets/_Project/Scripts/Player/PlayerCombat.cs` dan `Assets/_Project/Scripts/Combat/ParrySystem.cs`.

Tests: baru `Assets/_Project/Editor/AttackParryChecks.cs` (+meta Unity baru); existing `ComboCombatChecks.cs`/`WeaponStylesChecks.cs` mengganti lock expectations sebagaimana di atas. `ParryAnimationChecks.cs`, `FirstConnectionChecks.cs`, `ThreeRegionChecks.cs`, `DarkUIChecks.cs` hanya tambahan routing `-hollow15B`; Combo capture routing juga ditambah. Assertions/campaign/world/UI lama tetap. `Assembly-CSharp-Editor.csproj` adalah daftar source generated Unity.

Dokumen: laporan ini, `DEVELOPMENT_PROGRESS.md`, `.planning/STATE.md`, session `.planning/debug/attack-parry-responsiveness.md` dan evidence/runner/audit/verifier lokal Phase15B. Scene, prefab, style definitions, assets, input bindings, animations, existing meta/GUID, gameplay configuration/balance dan dokumen/evidence fase sebelumnya harus tetap byte-identik sesuai verifier. Daftar final terukur pada `preservation.json`.

Protected inventory baseline:18scene,67prefab,40`.asset`,570existing meta,79FBX,87material,1inputactions. Current GUID audit571unik (satu meta test baru),0duplicate/invalid. Seluruh5.787external file serta13entry rollback telah diperiksa ulang hash/CRC selama regresi; final verifier mengulangnya setelah semua proses selesai.

`regression-source-freeze.json` menyimpan hash148C# sesudah source final dibekukan; verifier memastikan source yang diuji tidak bergeser selama rangkaian regresi. Binary caches/generated project files bukan source gameplay. Evidence berisi TSV/input timing, log/exit JSON, capture regression yang existing suites hasilkan dan selective ZIP; tidak dibuat video baru, scene test tersimpan, asset/clip duplicate atau library clone.
