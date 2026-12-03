# Phase19.1 — laporan investigasi teknis terbatas

Tanggal review: 15 November 2026. **STOP setelah19.1; tidak ada Phase20.**

## Kesimpulan dan rekomendasi gate

- **Journey02: OPEN_UNATTRIBUTED; runtimeStability tetap BLOCKED.** Penyebab macet historis belum dapat dibedakan antara blocking native/main thread, suspensi engine/OS, dan interupsi host. Tidak ada perbaikan gameplay yang dibenarkan bukti.
- **Focus: INVALID, bukan PASS dan bukan bukti hitch.** Otomasi tidak memperoleh foreground player. Tidak ada minimize/restore atau callback Unity yang diklaim.
- **performanceInvestigation tetap BLOCKED** untuk eksperimen kontrol yang belum valid. Persyaratan bahwa eksperimen *harus* menghasilkan hitch adalah cacat verifier, bukan syarat yang sah. Valid no-hitch harus boleh diterima apabila seluruh kontrol terbukti.
- Hitch **1816,26ms** serta Journey03 **frame22125 /101,1626ms** tetap **OPEN_UNATTRIBUTED**.
- Perbaikan terbatas pada harness baru dan penyimpanan evidence; source Unity, gameplay, scenes/GUIDs, settings, dan kedua build identik. Tidak ada build/regresi lengkap yang dijalankan ulang. Parent mengurus acceptance/global docs/GDD/PDF; pekerjaan ini tidak mengubah desain.

## Apa yang terbukti tentang Journey02

Log memiliki empat marker; yang terakhir mengonfirmasi `third.PuzzleSolved`, `third.IsComplete`, dan `session.Current==Fourth.Region` sebelum menulis `Archive memory/puzzle physical traversal`.

Rute berikutnya: `Navigate(12,-8,334)` → `NavMesh.CalculatePath` sinkron → `WalkTo` per corner dengan deadline realtime45s → `Fight` dengan deadline realtime200s. Semua `Delay` QA memakai `WaitForSecondsRealtime`. Sampler memiliki batas1200s dan `Update` watchdog1300s, keduanya memerlukan kesempatan main thread berjalan. Lima region sudah dipreload sebelum `Ready`; tidak ada async scene load pada seam Archive/Sanctum. Reload Heart jauh setelah tahap ini.

Karena itu **timeScale0 biasa dengan frame/Update masih berjalan tidak cukup menjelaskan tidak keluarnya watchdog/hasil**. Begitu pula menuduh coroutine menunggu `WaitForSeconds` terskala atau seam async load tidak sesuai kode. Blocking sinkron NavMesh tetap kandidat, bukan diagnosis; tidak ada stack saat gagal. Tidak ada callback fokus/pause kustom di source yang diperiksa.

Timestamp filesystem (bukan timestamp per-frame):

| Peristiwa | UTC | Selisih terhadap launch |
|---|---|---:|
| Launch JSON |00:06:55.375372|0s|
| Counter TSV |00:07:00.883601|5,508s|
| Last write Player.log |00:08:57.059915|121,6845s|
| Timeout JSON |00:29:25.893905|1350,5185s|

Tidak ada write log selama1228,834s sebelum terminasi. Exit1 berasal dari `p.terminate()` runner, **bukan bukti crash native**. Frame/trace/summary ditulis hanya di akhir probe. Memory sampler lama hanya menyimpan sesudah loop normal; cabang timeout melakukan raise lebih awal sehingga sampelnya hilang. Itu penyebab pasti *hilangnya telemetry*, bukan penyebab freeze.

Pemeriksaan read-only Windows Event Log untuk00:06–00:30 UTC berhasil. Enam WER LiveKernelEvent pada00:07:10–11 menunjuk dump lama September/Oktober/11 November; tidak membuktikan kegagalan player pada15 November. Kernel-Power105 `Power source change` tercatat00:29:52, **sesudah** terminasi00:29:25; bukan bukti onset hang. Tidak adanya event lain bukan bukti tidak terjadi suspensi. Tidak mengunduh/membuka/copy dump eksternal.

## Native typing dan dua kanal fokus

Kode lama sudah memakai callback HWND, `GetForegroundWindow.restype=HWND`, argumen HWND pada API kontrol, serta cast HANDLE sampler memori. Tidak ditemukan bukti pointer truncation yang menjelaskan hasil. Beberapa restype DWORD/BOOL tidak eksplisit; harness baru melengkapinya, tanpa menyebut hygiene itu sebagai akar timeout.

Journey03 historis:418 snapshot OS,413 sampel window visible, **0 owned foreground**, tetapi `Application.isFocused=True` pada **43.308/43.308 frame**. `foreground=false` berarti HWND foreground bukan milik player, **bukan berarti API mengembalikan HWND0**. Native/OS ownership dan nilai engine bukan bukti yang dapat saling menggantikan. Tidak ada rekaman `OnApplicationFocus`/`OnApplicationPause` untuk menyusun urutan callback. Referensi semantik Unity6000.6: https://docs.unity3d.com/ScriptReference/Application-isFocused.html (dibaca, tidak disimpan sebagai download).

Frame22125: wall101,1626ms, Main Thread100,0911ms, GPU1,232896ms; `gc0` tetap118 sebelum/sesudah (delta0), `extended-idle` di Forsaken, fokus engine true. Counter `LastValue` bukan stack atau pembagian sebab frame yang presisi. Tidak mengatribusikan keGC/GPU/fokus tanpa profiler/native evidence.

## Pengujian aktual — satu player pada satu waktu

### 191-focus-01

`SetForegroundWindow` pada01:26:42.209147 UTC mengembalikan **false**. PlayerPID28108/Unity HWND7277784; foreground nyata HWND1312894/PID8424. Window player visible, tidak minimized, tidak hung, dan membalasWM_NULL pada saat permintaan.

-96 snapshot,0 owned foreground,0 hung;79 responsive (startup/hidden/nonresponsive sesaat tetap disimpan).
-Abort setelah batas4s akuisisi: `ABORT_INVALID_FOREGROUND`.
-Wrapper exit2; player exit1 karena terminate milik runner; total29,2285s termasuk analisis/preservasi source.
-**Tidak ada minimize/restore**, sehingga timestamp keduanya dan Unity callbacks/frame hasil adalah **tidak tersedia**, bukan nol/false.
-Tidak ada retry fokus, synthetic input global, AttachThreadInput, atau manipulasi window proses lain.

### 191-sanctum-01

Rute memakai fixture virtual-input/survival existing; mulai dari startup karena executable tidak menyediakan entry point parsial. Berhenti terencana setelah check Warden, tanpa melanjutkan seluruh journey/Heart/ending/backtracking.

| Marker teramati (polling) | Detik setelah launch |
|---|---:|
| Startup |18,9232|
| Forsaken selesai |59,4619|
| Drowned selesai |90,3937|
| Archive/Sanctum arrival |124,9551|
| Warden two-phase defeat |149,3445|

-540 snapshot;530 visible/not minimized,526 responsive,0 hung,0 owned foreground. CPU process kumulatif0→312,3125s (multithread, bukan durasi wall).
-Snapshot thread setelah Sanctum:108thread, tidak ada wait reason `Suspended` yang dilaporkan. `Unknown` tetap unknown; snapshot sesaat bukan pembuktian semua thread sehat sepanjang run.
-Wrapper exit0 **SCOPED_PROGRESS_OBSERVED**; player exit1 **PLANNED_SCOPED_STOP_AFTER_WARDEN**, bukan `HOLLOW_16_RUNTIME_SMOKE_OK` atau full journeyPASS.
-Marker memberi bukti progress game; WM_NULL hanya respons message loop. Tidak ada frame summary saat stop awal karena probe existing menulis di akhir. Target ini tidak menghasilkan klaim max-frame baru.
-Ini menyangkal klaim universal “OS nonforeground pasti membekukan executable”, tetapi **tidak** menjelaskan atau menutup Journey02 historis.

## Fix harness dan batas validasi

`191-runtime-diagnostic.py` baru menyediakan tipe native eksplisit, timestamp UTC/monotonic, HWND/PID/TID, visible/iconic/hung, responsWM_NULL150ms, CPU process, durable JSONL setiap snapshot, bounded deadlines, serta planned termination yang dibedakan dari kegagalan player.

Guard foreground diperiksa sebelum intervensi. Verifier tidak membutuhkan hitch. Setelah review lebih ketat, guard **live active-sample handshake** ditambahkan: counter-file dibuat *sebelum* warmup10s sehingga tidak boleh dianggap handshake. Existing executable tidak mengeluarkan handshake; bila foreground nanti berhasil, versi final akan berhenti `ABORT_INVALID_SAMPLE_HANDSHAKE` sebelum minimize. Estimasi post-hoc counter-mtime tetap dilabeli estimasi, bukan callback atau sinkronisasi exact. Maka script ini **fail-closed diagnostic, bukan klaim eksperimen kontrol sudah valid**.

Dua runtime run memakai versi script awal (SHA256 masing-masing dipin di launch). Setelah kedua run, hanya guard handshake dan selftest ditambah; versi final diuji13 predicate test, **tidak** diuji player ulang. Hasil asli dan hash versi peluncuran tidak ditimpa. Jangan menganggap hash source script final identik dengan versi peluncuran; source Unity/executable tetap identik.

## Commands dan exit

Semua dijalankan dari `D:\the hollow`:

| Command | Exit | Hasil |
|---|---:|---|
|`python Docs/Evidence/Phase19/191-runtime-diagnostic.py selftest` (versi awal)|0|11/11; `191-harness-selftest.json`|
|`python Docs/Evidence/Phase19/191-runtime-diagnostic.py focus --label 191-focus-01`|2|INVALID; tidak minimize|
|`python Docs/Evidence/Phase19/191-runtime-diagnostic.py journey --label 191-sanctum-01`|0|Scoped observation; player1 planned stop|
|`python Docs/Evidence/Phase19/191-runtime-diagnostic.py selftest` (versi final)|0|13/13; `191-harness-selftest-final.json`|
|`python Docs/Evidence/Phase19/191-analyze.py`|0|Analisis historis/targeted/event logs, hash input|
|`python Docs/Evidence/Phase19/191_preservation.py final`|0|Source dan dua build identik, evidence lama terjaga|

PowerShell process inventory sebelum run tidak menemukan Unity/player; masing-masing runner juga memeriksa ulang sebelum launch. Command Win32/Event Log lengkap disimpan dalam JSON; query subprocess exit0.

## Preservation, evidence, dan keputusan berikutnya

`191-preservation-final.json`:1282 source files identik,0 changed/added; Development315payload/207.793.761byte; Phase19QA316payload/209.910.288byte. Fingerprint tetap `dd7c7d1fc269b0119425da154fc565d9fc4607fec2f78b3c7ab8dc3e184ca0bc`.

Closing Phase19 tetap `81545e43632c75476c5335ef07fe510ce3bae66d6c8cde82c18ba9b4cc63ffb6`; 8PASS/2BLOCKED tidak diubah. Script/evidence lama tidak diedit. Hash evidence run terdapat pada `191-*-result.json`; analisis mengikat file input dengan SHA256. Manifest teknis penutup mengikat file191 saat serah-terima.

Tidak ada file dihapus, backup/clone/download/build baru, atau ruang yang diklaim dipulihkan. Seluruh failure/INVALID dipertahankan sebagai bukti penting. Tidak ada nested agent atau Unity Editor; tidak menjalankan `WindowsDevelopmentBuild.Build`. Source/scenes/GUID/gameplay/licenses tidak disentuh. GDD/global docs/PDF sengaja diserahkan ke parent sesuai pembagian kerja.

**Rekomendasi parent:** pertahankan dua gate BLOCKED. Bila kelak ingin eksperimen valid, perlu foreground session yang terkendali ditambah handshake sample-start/heartbeat opt-in, timestamp frame+realtime+UTC, timeScale/region/step/async state dan callback fokus/pause yang flush berkala. Bila reproduksi stall muncul, tangkap thread stack/native wait saat masih hidup sebelum terminate. Perubahan probe/build hanya setelah koordinasi preservation isolated QA dan validasi relevan; **tidak dilakukan sebagai eskalasi otomatis sekarang**. Human/expo/release tidak disahkan, berhenti pada19.1.
