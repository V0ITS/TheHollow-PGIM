"""Scoped source-overlay A/B, one reusable build; never writes accepted builds.
Explicit diagnostic experiment, restores overlays even on a failed build.
"""
import csv, hashlib, json, pathlib, runpy, statistics, subprocess, sys, zipfile, re, datetime
R=pathlib.Path(__file__).resolve().parents[2]
E=R/'Docs/Evidence'
O=pathlib.Path('C:/Users/acer/AppData/Local/Temp/opencode')
V=runpy.run_path(str(E/'Phase16/verify.py'))
UNITY='D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe'
def digest(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def mute_game(pid):
    # User-requested OS session mute: Unity mixer/cues remain active for assertions.
    from pycaw.pycaw import AudioUtilities
    found=False
    for session in AudioUtilities.GetAllSessions():
        if session.ProcessId==pid:
            session.SimpleAudioVolume.SetMute(1,None);found=True
    return found
def restore_generated():
    recovery=json.loads((E/'Phase16/build-generated-reconstruction.json').read_text())
    with zipfile.ZipFile(E/'stage15-preimages.zip') as z:
        for n in recovery['originalText']:
            old=z.read(n);p=R/n;now=p.read_bytes()
            if now==old:continue
            if hashlib.sha256(now).hexdigest()!=recovery['generatedSHA256'][n]:
                assert n=='Assets/DefaultVolumeProfile.asset',n
                text=now.decode();root=re.search(r'--- !u!114 &11400000\n[\s\S]*?(?=--- !u!114|\Z)',text)[0]
                assert ('%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n'+re.sub(r'  components:[\s\S]*','  components: []\n',root)).encode()==old
            p.write_bytes(old)
def build(variant,label):
    V['process_check']();saved={};overlay={}
    assert variant in ['baseline','stage1']
    # All production runtime changes, excluding the shared observer/QA fixture.
    if variant=='baseline':
        with zipfile.ZipFile(E/'stage1-preimages.zip') as z:
            for n in z.namelist():
                if n.startswith('Assets/_Project/Scripts/') and not n.endswith('AnimationB2Probe.cs') and '/World/' not in n:
                    saved[n]=(R/n).read_bytes();overlay[n]=z.read(n)
            # Baseline lacks the new Guard APIs referenced by this opt-in fixture.
            n='Assets/_Project/Scripts/Player/AnimationB2Probe.cs';saved[n]=(R/n).read_bytes();overlay[n]=z.read(n)
            n='Assets/_Project/Editor/ParryAnimationChecks.cs';saved[n]=(R/n).read_bytes();overlay[n]=z.read(n)
    try:
        for n,data in overlay.items():(R/n).write_bytes(data)
        args=[UNITY,'-batchmode','-projectPath',str(R),'-executeMethod','TheHollowBelow.Editor.AnimationB2.BuildFoundation','-hollowBuildOutput',str(O/'HollowQA'),'-logFile',str(E/(label+'-build.log'))]
        record={'variant':variant,'sourceFingerprint':V['fingerprint'](),'overlay':{n:hashlib.sha256(d).hexdigest() for n,d in overlay.items()},'command':args}
        p=subprocess.run(args,cwd=R,timeout=600);record['exit']=p.returncode
        (E/(label+'-build.json')).write_text(json.dumps(record,indent=2))
        assert p.returncode==0
        assert 'FOUNDATION_BUILD result=Succeeded errors=0' in (E/(label+'-build.log')).read_text()
    finally:
        for n,data in saved.items():
            assert (R/n).read_bytes()==overlay[n], 'Unexpected source writer '+n
            (R/n).write_bytes(data)
        restore_generated()
    print('BUILT',label,flush=True)
def analyze(label):
    f=list(csv.DictReader((E/(label+'-frames.tsv')).open(),delimiter='\t'))
    t=list(csv.DictReader((E/(label+'-runtime-trace.tsv')).open(),delimiter='\t'));out={}
    for seg in dict.fromkeys(x['segment'] for x in t):
        ids=[i for i,x in enumerate(t) if x['segment']==seg];v=sorted(float(f[i]['wallMs']) for i in ids)
        row={'frames':len(v),'avgFPS':1000/statistics.mean(v),'medianMs':statistics.median(v),'p95Ms':v[int(len(v)*.95)],'p99Ms':v[int(len(v)*.99)],'maxMs':max(v),'focusedFraction':sum(t[i]['focused']=='True' for i in ids)/len(ids)}
        for k in f[0]:
            if k in ['frame','wallMs']:continue
            vals=sorted(int(f[i][k]) for i in ids if f[i][k]!='NA')
            row[k]={'median':statistics.median(vals),'p95':vals[int(len(vals)*.95)],'max':max(vals)} if vals else None
        out[seg]=row
    (E/(label+'-performance.json')).write_text(json.dumps(out,indent=2))
    print(label,[(s,round(out[s]['p95Ms'],3),out[s]['focusedFraction']) for s in ['skeleton','enemies']],flush=True)
def run(label,focus='foreground',adapter='0'):
    import ctypes,time
    from ctypes import wintypes
    V['process_check']();assert not (E/(label+'-launch.json')).exists()
    user=ctypes.WinDLL('user32');user.GetForegroundWindow.restype=wintypes.HWND
    user.GetWindowThreadProcessId.argtypes=[wintypes.HWND,ctypes.POINTER(wintypes.DWORD)]
    user.SetForegroundWindow.argtypes=[wintypes.HWND];user.IsWindowVisible.argtypes=[wintypes.HWND]
    cb=ctypes.WINFUNCTYPE(wintypes.BOOL,wintypes.HWND,wintypes.LPARAM);user.EnumWindows.argtypes=[cb,wintypes.LPARAM]
    previous=user.GetForegroundWindow();exe=O/'HollowQA/TheHollowBelow_QA.exe'
    args=[str(exe),'-screen-width','1920','-screen-height','1080','-screen-fullscreen','0','-force-d3d11','-force-device-index',str(adapter),'-hollowQAOutput',str(O),'-hollowFoundation','-logFile',str(E/(label+'.log'))]
    power=subprocess.check_output(['powercfg','/getactivescheme'],text=True)
    utc=datetime.datetime.now(datetime.timezone.utc).isoformat()
    telemetry=(E/(label+'-gpu.csv')).open('x')
    monitor=subprocess.Popen(['nvidia-smi','--query-gpu=timestamp,name,pci.device_id,temperature.gpu,power.draw,clocks.current.graphics,clocks.current.memory,utilization.gpu,pstate','--format=csv','-l','1'],stdout=telemetry,stderr=subprocess.STDOUT)
    p=subprocess.Popen(args,cwd=R);start=time.monotonic();requests=0;muted=False;next_mute=0
    try:
        while p.poll() is None and time.monotonic()-start<330:
            if time.monotonic()>=next_mute:
                muted=mute_game(p.pid) or muted;next_mute=time.monotonic()+2
            @cb
            def visit(h,l):
                nonlocal requests
                pid=wintypes.DWORD();user.GetWindowThreadProcessId(h,ctypes.byref(pid))
                if pid.value==p.pid and user.IsWindowVisible(h):
                    target=h if focus=='foreground' else previous
                    if user.GetForegroundWindow()!=target:user.SetForegroundWindow(target);requests+=1
                return True
            user.EnumWindows(visit,0);time.sleep(.25)
        if p.poll() is None:p.kill();p.wait();raise TimeoutError(label)
    finally:
        monitor.terminate();monitor.wait();telemetry.close()
        (E/(label+'-launch.json')).write_text(json.dumps({'command':args,'pid':p.pid,'startedUTC':utc,'osAudioSessionMuted':muted,'focusPolicy':focus,'focusRequests':requests,'powerScheme':power,'powerSchemeAfter':subprocess.check_output(['powercfg','/getactivescheme'],text=True),'exit':p.returncode,'seconds':time.monotonic()-start,'exeSHA256':digest(exe),'assemblySHA256':digest(O/'HollowQA/TheHollowBelow_QA_Data/Managed/Assembly-CSharp.dll')},indent=2))
    assert p.returncode==0
    for n in ['runtime-summary.json','frames.tsv','runtime-trace.tsv','counter-units.tsv','available-counters.tsv']:(E/(label+'-'+n)).write_bytes((O/n).read_bytes())
    analyze(label)
    validate(label)
def validate(label):
    summary=json.loads((E/(label+'-runtime-summary.json')).read_text())
    launch=json.loads((E/(label+'-launch.json')).read_text())
    perf=json.loads((E/(label+'-performance.json')).read_text())
    expected={'width':1920,'height':1080,'quality':'Ultra','graphicsAPI':'Direct3D11','vSync':1,'targetFrameRate':-1,'development':True,'region':'forsaken','scenes':6,'gpu':'NVIDIA GeForce RTX 4050 Laptop GPU'}
    reasons=[f'{k}: expected {v}, got {summary.get(k)}' for k,v in expected.items() if summary.get(k)!=v]
    log=(E/(label+'.log')).read_text(errors='replace')
    adapters=json.loads((E/'stage15-dxgi-adapters.json').read_text())
    identity=next(x for x in adapters if x['name']==expected['gpu'])
    if not re.search(r'Renderer: '+re.escape(identity['name'])+r' \(ID=0x'+format(identity['device'],'x')+r'\)',log) or 'Vendor:   NVIDIA' not in log:reasons.append('process D3D device identity does not match DXGI NVIDIA device/vendor')
    if launch.get('exit')!=0 or 'HOLLOW_16_RUNTIME_SMOKE_OK' not in log:reasons.append('missing successful process completion')
    if launch.get('powerSchemeAfter',launch['powerScheme'])!=launch['powerScheme']:reasons.append('power scheme changed during run')
    for seg in ['idle','combo','parry','dodge-attack','skeleton','enemies']:
        if seg not in perf:
            reasons.append('missing segment: '+seg);continue
        if perf[seg]['focusedFraction']!=(1 if launch['focusPolicy']=='foreground' else 0):reasons.append('actual focus mismatch: '+seg)
    if '57db7657-5b02-402a-9992-ae4511b29269' not in launch['powerScheme']:reasons.append('power scheme mismatch')
    if summary.get('errors')!=0:reasons.append('runtime errors')
    result={'eligible':not reasons,'rejectionReasons':reasons,'expected':expected,'scope':'Eligibility is not causal attribution; compare identical harness/build and multiple runs.'}
    (E/(label+'-validity.json')).write_text(json.dumps(result,indent=2))
    print('VALIDITY',label,result['eligible'],reasons,flush=True)
    return result
def fixture(label,*flags):
    V['process_check']();folder=E/label;assert not folder.exists()
    args=[str(O/'HollowQA/TheHollowBelow_QA.exe'),'-screen-width','1920','-screen-height','1080','-screen-fullscreen','0','-force-d3d11','-force-device-index','0','-hollowB2',str(folder),'-logFile',str(E/(label+'.log')),*flags]
    record={'command':args,'sourceFingerprint':V['fingerprint'](),'assemblySHA256':digest(O/'HollowQA/TheHollowBelow_QA_Data/Managed/Assembly-CSharp.dll')}
    import time
    p=subprocess.Popen(args,cwd=R);start=time.monotonic();muted=False
    while p.poll() is None and time.monotonic()-start<360:
        muted=mute_game(p.pid) or muted;time.sleep(1)
    if p.poll() is None:p.kill();p.wait()
    record['exit']=p.returncode;record['osAudioSessionMuted']=muted
    (E/(label+'-launch.json')).write_text(json.dumps(record,indent=2))
    assert p.returncode==0 and (folder/'result.txt').read_text()=='PASS',label
    print('FIXTURE PASS',label,len((folder/'assertions.txt').read_text().splitlines()),flush=True)
if __name__=='__main__':
    if sys.argv[1]=='build':build(*sys.argv[2:])
    elif sys.argv[1]=='run':run(*sys.argv[2:])
    elif sys.argv[1]=='analyze':analyze(*sys.argv[2:])
    elif sys.argv[1]=='validate':validate(*sys.argv[2:])
    elif sys.argv[1]=='fixture':fixture(*sys.argv[2:])
