"""Bounded external-only diagnostics. Never builds, modifies assets, or overwrites evidence.

Exit 0: scoped observation valid (not historical resolution); 2: INVALID controls;
3: failed/timeout. Unity callbacks/timeScale are unavailable in this immutable probe.
"""
import argparse
import csv
import ctypes as C
from ctypes import wintypes as W
import datetime as D
import hashlib
import json
import pathlib
import re
import runpy
import subprocess
import sys
import time

R = pathlib.Path(__file__).resolve().parents[3]
E = R / 'Docs/Evidence/Phase19'
EXE = R / 'Builds/Phase19QA/TheHollowBelow_Phase19QA.exe'

def sha(p):
    return hashlib.sha256(p.read_bytes()).hexdigest()

def save(p, obj):
    with p.open('x', encoding='utf-8') as f:
        json.dump(obj, f, indent=2)

def utc():
    return D.datetime.now(D.timezone.utc).isoformat()

def focus_precondition(s):
    return (s['alive'] and s['ownedWindows'] == 1 and s['hwnd'] != 0
            and s['foregroundHwnd'] == s['hwnd'] and s['foregroundPid'] == s['pid']
            and s['visible'] and not s['iconic'] and not s['hung'] and s['responsive'])

def focus_verdict(pre, minimized, restored, coverage, unity_focus, complete):
    # No hitch predicate: validity and performance magnitude are different questions.
    reasons = []
    if not pre or not focus_precondition(pre): reasons.append('initial_foreground_controls_absent')
    if not minimized or not minimized['iconic']: reasons.append('minimize_not_observed')
    if not restored or not focus_precondition(restored): reasons.append('restore_controls_absent')
    if not coverage: reasons.append('active_sample_window_not_verified')
    if unity_focus is not True: reasons.append('Unity_initial_focus_not_verified')
    if not complete: reasons.append('runtime_output_incomplete_or_failed')
    return {'status': 'INVALID' if reasons else 'VALID', 'reasons': reasons}

def intervention_allowed(snapshot, active_sample_handshake):
    # Counter-file creation is BEFORE warmup, not a live sample-start signal.
    # Existing immutable executable cannot supply this handshake; fail closed.
    return focus_precondition(snapshot) and active_sample_handshake is True

class Native:
    def __init__(self):
        self.u = C.WinDLL('user32', use_last_error=True)
        self.k = C.WinDLL('kernel32', use_last_error=True)
        self.cb = C.WINFUNCTYPE(W.BOOL, W.HWND, W.LPARAM)
        self.signatures = {}
        def bind(lib, name, args, result):
            fn = getattr(lib, name); fn.argtypes = args; fn.restype = result
            self.signatures[name] = {'args': [str(x) for x in args], 'return': str(result)}
        bind(self.u, 'EnumWindows', [self.cb, W.LPARAM], W.BOOL)
        bind(self.u, 'GetForegroundWindow', [], W.HWND)
        bind(self.u, 'GetWindowThreadProcessId', [W.HWND, C.POINTER(W.DWORD)], W.DWORD)
        for name in ('IsWindowVisible', 'IsIconic', 'IsHungAppWindow', 'IsWindow'):
            bind(self.u, name, [W.HWND], W.BOOL)
        bind(self.u, 'GetClassNameW', [W.HWND, W.LPWSTR, C.c_int], C.c_int)
        bind(self.u, 'ShowWindowAsync', [W.HWND, C.c_int], W.BOOL)
        bind(self.u, 'SetForegroundWindow', [W.HWND], W.BOOL)
        bind(self.u, 'SendMessageTimeoutW', [W.HWND, W.UINT, W.WPARAM, W.LPARAM,
             W.UINT, W.UINT, C.POINTER(C.c_size_t)], C.c_ssize_t)
        bind(self.k, 'GetProcessTimes', [W.HANDLE] + [C.POINTER(W.FILETIME)] * 4, W.BOOL)
        bind(self.k, 'GetProcessHandleCount', [W.HANDLE, C.POINTER(W.DWORD)], W.BOOL)

    def pid(self, hwnd):
        pid = W.DWORD()
        tid = self.u.GetWindowThreadProcessId(hwnd, C.byref(pid)) if hwnd else 0
        return pid.value, tid

    def snapshot(self, p):
        windows = []
        @self.cb
        def visit(hwnd, param):
            pid, tid = self.pid(hwnd)
            if pid == p.pid:
                text = C.create_unicode_buffer(256); self.u.GetClassNameW(hwnd, text, 256)
                windows.append({'hwnd': int(hwnd), 'class': text.value, 'tid': tid,
                                'visible': bool(self.u.IsWindowVisible(hwnd))})
            return True
        self.u.EnumWindows(visit, 0)
        owned = [x for x in windows if x['class'] == 'UnityWndClass']
        h = owned[0]['hwnd'] if len(owned) == 1 else 0
        fg = int(self.u.GetForegroundWindow() or 0); fpid, ftid = self.pid(fg)
        reply = C.c_size_t(); C.set_last_error(0)
        responsive = bool(self.u.SendMessageTimeoutW(h, 0, 0, 0, 2 | 32, 150, C.byref(reply))) if h else False
        response_error = C.get_last_error()
        ft = [W.FILETIME() for _ in range(4)]
        cpu_ok = bool(self.k.GetProcessTimes(W.HANDLE(int(p._handle)), *[C.byref(x) for x in ft]))
        number = lambda v: (v.dwHighDateTime << 32) | v.dwLowDateTime
        return {'utc': utc(), 'unixSeconds': time.time(), 'pid': p.pid, 'alive': p.poll() is None,
                'windows': windows, 'ownedWindows': len(owned), 'hwnd': h,
                'foregroundHwnd': fg, 'foregroundPid': fpid, 'foregroundTid': ftid,
                'visible': bool(h and self.u.IsWindowVisible(h)), 'iconic': bool(h and self.u.IsIconic(h)),
                'hung': bool(h and self.u.IsHungAppWindow(h)), 'responsive': responsive,
                'responseError': response_error,
                'cpuSeconds': (number(ft[2]) + number(ft[3])) / 1e7 if cpu_ok else None,
                'processCreationUnix': number(ft[0]) / 1e7 - 11644473600 if cpu_ok else None}

def concurrent_check():
    cmd = "@(Get-CimInstance Win32_Process | Where-Object {$_.Name -match '^(Unity|TheHollowBelow.*)\\.exe$'} | Select-Object ProcessId,Name,CommandLine) | ConvertTo-Json -Compress"
    p = subprocess.run(['powershell.exe', '-NoProfile', '-Command', cmd], capture_output=True, text=True)
    assert p.returncode == 0, p.stderr
    rows = json.loads(p.stdout or '[]')
    assert not rows, ('Concurrent editor/player; abort without touching it', rows)
    return {'command': cmd, 'exit': p.returncode, 'processes': rows}

def thread_snapshot(pid):
    cmd = (f"try {{$p=Get-Process -Id {pid} -ErrorAction Stop; @($p.Threads | ForEach-Object {{"
           "$t=$_; $w=$null; if($t.ThreadState -eq 'Wait'){$w=[string]$t.WaitReason}; "
           "[pscustomobject]@{id=$t.Id;state=[string]$t.ThreadState;wait=$w;cpuSeconds=$t.TotalProcessorTime.TotalSeconds}}) "
           "| ConvertTo-Json -Compress} catch {Write-Error $_; exit 1}")
    p = subprocess.run(['powershell.exe', '-NoProfile', '-Command', cmd], capture_output=True, text=True, timeout=15)
    return {'utc': utc(), 'exit': p.returncode, 'threads': json.loads(p.stdout or '[]'), 'error': p.stderr}

def run(mode, label):
    assert re.fullmatch(r'191-[a-z0-9-]+', label)
    assert mode in ('focus', 'journey')
    inventory = concurrent_check()
    V = runpy.run_path(str(R / 'Docs/Evidence/Phase16/verify.py'))
    fp = V['fingerprint']()
    manifest = json.loads((E / 'qa-build-manifest.json').read_text())
    assert fp == manifest['sourceFingerprint'] and sha(EXE) == manifest['exeSHA256']
    out = E / label; out.mkdir(exist_ok=False)
    args = [str(EXE), '-screen-fullscreen', '0', '-screen-width', '1280', '-screen-height', '720',
            '-logFile', str(out / 'Player.log'), '-hollowQAOutput', str(out),
            '-force-d3d11', '-force-device-index', '0']
    if mode == 'journey': args += ['-hollowJourney']
    else: args += ['-hollowSeconds', '45']
    native = Native()
    launch = {'utc': utc(), 'command': args, 'sourceFingerprint': fp, 'exeSHA256': sha(EXE),
              'scriptSHA256': sha(pathlib.Path(__file__)), 'inventory': inventory,
              'nativeSignatures': native.signatures, 'pointerBytes': C.sizeof(C.c_void_p),
              'scope': 'targeted Archive/Sanctum through first Warden check; stop before onward Heart journey' if mode == 'journey' else 'foreground/minimize2s/restore idle45s; no hitch requirement'}
    save(E / (label + '-launch.json'), launch)
    p = subprocess.Popen(args, cwd=EXE.parent)
    start = time.perf_counter(); events = []; samples = []; pre = mini = restored = None
    stage = 'startup'; counter_time = None; request_time = None; minimize_time = None
    checks = []; threads = []; termination = None; result = {}; failure = None
    telemetry = (out / 'external.jsonl').open('x', encoding='utf-8', buffering=1)
    def event(name, **data):
        v = {'event': name, 'utc': utc(), 'unixSeconds': time.time(), 'seconds': time.perf_counter()-start, **data}
        events.append(v); telemetry.write(json.dumps(v)+'\n')
    try:
        while p.poll() is None:
            elapsed = time.perf_counter() - start
            s = native.snapshot(p); s['seconds'] = elapsed; samples.append(s)
            telemetry.write(json.dumps({'sample': s})+'\n')
            log = out / 'Player.log'; text = log.read_text(errors='replace') if log.exists() else ''
            current = re.findall(r'^HOLLOW_17_JOURNEY_CHECK (.*)$', text, re.M)
            if current != checks:
                checks = current; event('journeyProgress', checks=checks)
                if mode == 'journey' and len(checks) == 4:
                    threads.append(thread_snapshot(p.pid)); event('sanctumThreadSnapshot', data=threads[-1])
            if mode == 'journey':
                if any(x.startswith('warden-combat ') for x in checks):
                    threads.append(thread_snapshot(p.pid)); termination = 'PLANNED_SCOPED_STOP_AFTER_WARDEN'; break
                if elapsed > 330:
                    threads.append(thread_snapshot(p.pid)); termination = 'TARGETED_TIMEOUT_330S'; break
            else:
                counters = out / 'available-counters.tsv'
                if counter_time is None and counters.exists():
                    counter_time = counters.stat().st_mtime
                    event('countersReady', mtimeUnix=counter_time,
                          note='Not sample-active handshake:10s realtime warmup follows; must verify post-hoc using frames')
                if stage == 'startup' and counter_time and time.time() > counter_time + 13:
                    if s['ownedWindows'] != 1 or not s['visible'] or s['iconic']:
                        termination = 'ABORT_INVALID_WINDOW'; break
                    ok = bool(native.u.SetForegroundWindow(s['hwnd']))
                    event('foregroundRequest', returned=ok, before=s)
                    request_time = time.perf_counter(); stage = 'acquire'
                elif stage == 'acquire':
                    if focus_precondition(s):
                        if not intervention_allowed(s, active_sample_handshake=None):
                            event('activeSampleHandshakeUnavailable', snapshot=s)
                            termination = 'ABORT_INVALID_SAMPLE_HANDSHAKE'; break
                        pre = s; event('beforeMinimize', snapshot=s)
                        ok = bool(native.u.ShowWindowAsync(s['hwnd'], 6))
                        event('minimizeRequest', returned=ok); minimize_time = time.perf_counter(); stage = 'minimize'
                    elif time.perf_counter()-request_time > 4:
                        termination = 'ABORT_INVALID_FOREGROUND'; break
                elif stage == 'minimize':
                    if s['iconic'] and mini is None:
                        mini = s; event('minimized', snapshot=s)
                    if time.perf_counter()-minimize_time >= 2:
                        ok = bool(native.u.ShowWindowAsync(pre['hwnd'], 9))
                        event('restoreRequest', returned=ok)
                        time.sleep(.1)
                        event('restoreForegroundRequest', returned=bool(native.u.SetForegroundWindow(pre['hwnd'])))
                        request_time = time.perf_counter(); stage = 'restore'
                elif stage == 'restore':
                    if focus_precondition(s):
                        restored = s; event('restored', snapshot=s); stage = 'observe'
                    elif time.perf_counter()-request_time > 4:
                        termination = 'ABORT_INVALID_RESTORE'; break
                if elapsed > 90:
                    termination = 'TARGETED_TIMEOUT_90S'; break
            time.sleep(.25)
    except Exception as ex:
        failure = repr(ex); termination = 'OBSERVER_ERROR'; event('observerError', error=failure)
    finally:
        if p.poll() is None:
            event('externalTermination', reason=termination or 'OBSERVER_ABORT', before=native.snapshot(p))
            p.terminate()
            try: p.wait(timeout=10)
            except subprocess.TimeoutExpired: p.kill(); p.wait(timeout=10)
        event('processExit', exit=p.returncode)
        telemetry.close()
    text = (out/'Player.log').read_text(errors='replace')
    complete = p.returncode == 0 and 'HOLLOW_16_RUNTIME_SMOKE_OK' in text
    summary_path = out/'runtime-summary.json'
    summary = json.loads(summary_path.read_text()) if summary_path.exists() else None
    timing = {}; coverage = False; unity_pre = None
    if mode == 'focus' and summary and (out/'frames.tsv').exists() and (out/'runtime-trace.tsv').exists():
        with (out/'frames.tsv').open() as f: frames = list(csv.DictReader(f, delimiter='\t'))
        with (out/'runtime-trace.tsv').open() as f: trace = list(csv.DictReader(f, delimiter='\t'))
        # Startup origin is not Popen. Anchor to counter-file write, which occurs after
        # Ready and before10s warmup. Allow up to2s recorder/allocation/warmup scheduling
        # latency; use process creation+readyAt to cross-check. Ambiguous alignment INVALID.
        start_lo = counter_time + 10
        start_hi = start_lo + 2
        expected_counter = samples[-1]['processCreationUnix'] + summary['worldReadySeconds']
        origin_delta = counter_time - expected_counter
        coverage = bool(pre and restored and 0 <= origin_delta < 5
                        and pre['unixSeconds'] > start_hi + .5
                        and restored['unixSeconds'] < start_lo + summary['seconds'] - 1
                        and len(frames) == len(trace) == summary['frames'])
        total = 0; nearby = []; focused_pre = []
        for frame, tr in zip(frames, trace):
            total += float(frame['wallMs'])/1000
            lo, hi = start_lo+total, start_hi+total
            if pre and pre['unixSeconds']-1 <= lo and hi <= pre['unixSeconds']:
                focused_pre.append(tr['focused'] == 'True')
            if pre and restored and hi >= pre['unixSeconds']-1 and lo <= restored['unixSeconds']+1:
                nearby.append({'frame': int(frame['frame']), 'wallMs': float(frame['wallMs']),
                               'focused': tr['focused'], 'utcLowerUnix': lo, 'utcUpperUnix': hi})
        # Conservative2s alignment cannot fit inside a1s prewindow. Also inspect a broader
        # guaranteed pre-intervention interval, never use summary.focused as a callback.
        total = 0
        for frame, tr in zip(frames, trace):
            total += float(frame['wallMs'])/1000
            if pre and start_lo+total >= pre['unixSeconds']-4 and start_hi+total < pre['unixSeconds']:
                focused_pre.append(tr['focused'] == 'True')
        unity_pre = bool(focused_pre) and all(focused_pre)
        timing = {'alignment': 'counter-file-mtime+10s warmup, conservative2s interval; NOT exact callback timestamps',
                  'sampleStartUnixBounds': [start_lo, start_hi], 'counterVsCreationReadySeconds': origin_delta,
                  'activeSampleCoverageVerified': coverage, 'unityPreFocusVerified': unity_pre,
                  'unityPreSamples': len(focused_pre), 'nearInterventionFrames': nearby,
                  'maxMs': summary['maxMs'], 'over100ms': [dict(x) for x in frames if float(x['wallMs']) > 100],
                  'UnityFocusFalseFrames': sum(x['focused'] == 'False' for x in trace),
                  'callbacks': 'UNAVAILABLE: authoritative existing probe has no OnApplicationFocus/OnApplicationPause recorder'}
    if mode == 'focus':
        result = focus_verdict(pre, mini, restored, coverage, unity_pre, complete)
        exit_code = 0 if result['status'] == 'VALID' else 2
    else:
        scoped = termination == 'PLANNED_SCOPED_STOP_AFTER_WARDEN' and not failure
        result = {'status': 'SCOPED_PROGRESS_OBSERVED' if scoped else 'INCONCLUSIVE',
                  'historicalJourney02': 'OPEN_UNATTRIBUTED', 'fullJourneyRerun': False}
        exit_code = 0 if scoped else 3
    after = V['fingerprint']()
    if after != fp: result['preservationError'] = 'source_changed'; exit_code = 3
    result.update({'mode': mode, 'wrapperExit': exit_code, 'playerExit': p.returncode,
                   'termination': termination, 'error': failure, 'seconds': time.perf_counter()-start,
                   'sourceFingerprint': fp, 'sourceFingerprintAfter': after, 'events': events,
                   'samples': len(samples), 'journeyChecks': checks, 'summary': summary, 'timing': timing,
                   'limitations': ['No historical cause inferred from repeat', 'WM_NULL response is message-loop responsiveness, not proof of gameplay progress',
                                   'No native stacks/ETW, Unity callbacks or live timeScale; no external suspension attribution',
                                   'Focus and occlusion change together; polling250ms, response timeout150ms'],
                   'hashes': {x.relative_to(R).as_posix(): sha(x) for x in out.iterdir() if x.is_file()}})
    save(E/(label+'-result.json'), result)
    print(json.dumps({k: result[k] for k in ('status','wrapperExit','playerExit','termination','seconds','samples','journeyChecks')}, indent=2))
    return exit_code

def selftest(label='191-harness-selftest-final'):
    s = dict(alive=True, ownedWindows=1, hwnd=2**40+123, foregroundHwnd=2**40+123,
             pid=7, foregroundPid=7, visible=True, iconic=False, hung=False, responsive=True)
    checks = {}
    checks['64bit_handle_identity'] = focus_precondition(s)
    for name, key, value in [('no_foreground','foregroundHwnd',0), ('wrong_pid','foregroundPid',8),
                             ('hidden','visible',False), ('minimized','iconic',True),
                             ('hung','hung',True), ('unresponsive','responsive',False)]:
        checks[name] = not focus_precondition(dict(s, **{key: value}))
    checks['valid_no_hitch'] = focus_verdict(s, dict(s, iconic=True), s, True, True, True)['status']=='VALID'
    checks['missing_sample_window'] = focus_verdict(s, dict(s, iconic=True), s, False, True, True)['status']=='INVALID'
    checks['missing_unity_focus'] = focus_verdict(s, dict(s, iconic=True), s, True, None, True)['status']=='INVALID'
    checks['missing_restore'] = focus_verdict(s, dict(s, iconic=True), None, True, True, True)['status']=='INVALID'
    checks['missing_live_handshake_prevents_intervention'] = not intervention_allowed(s, None)
    checks['verified_controls_allow_intervention'] = intervention_allowed(s, True)
    assert all(checks.values()), checks
    assert re.fullmatch(r'191-[a-z0-9-]+', label)
    save(E/(label+'.json'), {'status':'PASS','checks':checks,'scriptSHA256':sha(pathlib.Path(__file__))})
    print('191 HARNESS SELFTEST PASS', len(checks)); return 0

if __name__ == '__main__':
    parser = argparse.ArgumentParser(); parser.add_argument('mode', choices=['selftest','focus','journey'])
    parser.add_argument('--label'); a = parser.parse_args()
    sys.exit(selftest(a.label or '191-harness-selftest-final') if a.mode=='selftest' else run(a.mode, a.label or '191-'+a.mode+'-01'))
