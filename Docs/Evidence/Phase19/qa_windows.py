"""Build and observe the edited source in one reusable development-only QA output."""
import ctypes,datetime,json,pathlib,re,runpy,subprocess,sys,threading,time
from ctypes import wintypes
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase19';V=runpy.run_path(str(R/'Docs/Evidence/Phase16/verify.py'))
EXE=R/'Builds/Phase19QA/TheHollowBelow_Phase19QA.exe'
def save(name,data):
    with (E/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2)
def build():
    V['process_check']();label='qa-build-01';assert not (E/(label+'.log')).exists()
    before=V['source']();fp=V['fingerprint']();args=['D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe','-batchmode','-projectPath',str(R),'-executeMethod','TheHollowBelow.Editor.VisualPolish19.BuildQA','-logFile',str(E/(label+'.log'))]
    save(label+'-launch.json',{'command':args,'sourceFingerprint':fp});start=datetime.datetime.now();p=subprocess.run(args,cwd=R)
    # Existing Unity build-generated default-volume/settings restoration is narrowly guarded.
    generated=V['source']();recovery=json.loads((R/'Docs/Evidence/Phase16/build-generated-reconstruction.json').read_text());restored={}
    for n,h in generated.items():
        if before.get(n)==h:continue
        assert n in recovery['originalText'],'Unexpected build mutation '+n
        text=recovery['originalText'][n];assert __import__('hashlib').sha256(text.encode()).hexdigest()==before[n]
        if h!=recovery['generatedSHA256'][n]:
            assert n=='Assets/DefaultVolumeProfile.asset',n
            content=(R/n).read_text();root=re.search(r'--- !u!114 &11400000\n[\s\S]*?(?=--- !u!114|\Z)',content)[0]
            reconstructed='%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n'+re.sub(r'  components:[\s\S]*','  components: []\n',root)
            assert reconstructed==text and content.count('  m_ObjectHideFlags: 3')==19
        restored[n]={'generated':h,'restored':before[n]};(R/n).write_bytes(text.encode())
    after=V['fingerprint']();log=(E/(label+'.log')).read_text(errors='replace');ok=p.returncode==0 and 'HOLLOW_19_QA_BUILD_OK' in log and after==fp
    save(label+'-result.json',{'unityExit':p.returncode,'wrapperExit':0 if ok else 1,'sourceFingerprint':fp,'sourceFingerprintAfter':after,'restoredGeneratedSerialization':restored,'logSHA256':V['sha'](E/(label+'.log')),'seconds':(datetime.datetime.now()-start).total_seconds()});assert ok
    root=EXE.parent;save('qa-build-manifest.json',{'sourceFingerprint':fp,'exeSHA256':V['sha'](EXE),'files':{p.relative_to(root).as_posix():{'bytes':p.stat().st_size,'sha256':V['sha'](p)} for p in root.rglob('*') if p.is_file()},'finalRelease':False})
    print('PHASE19 DEVELOPMENT QA BUILD PASS; accepted build preserved',flush=True)
class QAPath:
    # Reuse the proven external memory sampler with its executable path explicitly redirected.
    def __init__(self,path):self.path=path
    def __truediv__(self,part):
        return EXE if str(part)=='Builds/Development/TheHollowBelow_Development.exe' else self.path/part
def windows(label,journey=False):
    V['process_check']();manifest=json.loads((E/'qa-build-manifest.json').read_text());assert manifest['sourceFingerprint']==V['fingerprint']() and manifest['exeSHA256']==V['sha'](EXE)
    runner=runpy.run_path(str(R/'Docs/Evidence/Phase16/run.py'));runner['smoke'].__globals__.update(R=QAPath(R),E=E,V=dict(V,save=save))
    # Read-only external observation survives player timeout; never manipulates focus.
    samples=[];workers=[];processes=[];stop=threading.Event();started=time.perf_counter()
    def observe(p):
        user=ctypes.WinDLL('user32',use_last_error=True);callback=ctypes.WINFUNCTYPE(wintypes.BOOL,wintypes.HWND,wintypes.LPARAM)
        user.EnumWindows.argtypes=[callback,wintypes.LPARAM];user.GetWindowThreadProcessId.argtypes=[wintypes.HWND,ctypes.POINTER(wintypes.DWORD)]
        user.GetForegroundWindow.restype=wintypes.HWND
        for name in ('IsIconic','IsWindowVisible','IsHungAppWindow'):
            getattr(user,name).argtypes=[wintypes.HWND];getattr(user,name).restype=wintypes.BOOL
        try:
            while not stop.is_set():
                windows=[]
                @callback
                def visit(hwnd,param):
                    pid=wintypes.DWORD();user.GetWindowThreadProcessId(hwnd,ctypes.byref(pid))
                    if pid.value==p.pid:windows.append({'hwnd':int(hwnd),'visible':bool(user.IsWindowVisible(hwnd)),'iconic':bool(user.IsIconic(hwnd)),'foreground':user.GetForegroundWindow()==hwnd,'hung':bool(user.IsHungAppWindow(hwnd))})
                    return True
                user.EnumWindows(visit,0);samples.append({'seconds':time.perf_counter()-started,'windows':windows})
                stop.wait(1)
        except Exception as ex:samples.append({'observerError':repr(ex)})
    class ProcessProxy:
        def __getattr__(self,name):return getattr(subprocess,name)
        def Popen(self,*args,**kwargs):
            p=subprocess.Popen(*args,**kwargs);processes.append(p);t=threading.Thread(target=observe,args=(p,),daemon=True);workers.append(t);t.start();return p
    runner['smoke'].__globals__['subprocess']=ProcessProxy()
    try:runner['smoke'](label,['-force-d3d11','-force-device-index','0']+(['-hollowJourney'] if journey else []),1350 if journey else 240)
    finally:
        stop.set()
        for t in workers:t.join(5)
        save(label+'-window-observation.json',{'method':'Read-only Win32 window enumeration restricted to launched player PID; approximately1s; no focus intervention','seconds':time.perf_counter()-started,'processes':[{'pid':p.pid,'exit':p.poll()} for p in processes],'samples':samples})
    perf=runpy.run_path(str(R/'Docs/Evidence/Phase17/verify.py'));perf['performance'].__globals__.update(E=E,save=save);perf['performance'](label)
def focus():
    manifest=json.loads((E/'qa-build-manifest.json').read_text());assert manifest['sourceFingerprint']==V['fingerprint']() and manifest['exeSHA256']==V['sha'](EXE)
    experiment=runpy.run_path(str(E/'focus_experiment.py'));original=experiment['runpy'];original_run=original.run_path
    class RunPaths:
        def run_path(self,path):
            d=original_run(path)
            if str(path).replace('\\','/').endswith('Phase16/run.py'):d['smoke'].__globals__['R']=QAPath(R)
            return d
    experiment['run'].__globals__['runpy']=RunPaths()
    for label,hold in [('qa-focus-01',2),('qa-focus-02',5)]:
        if (E/(label+'-result.json')).exists():
            d=json.loads((E/(label+'-result.json')).read_text());assert d['playerExit']==d['wrapperExit']==0 and d['sourceFingerprint']==V['fingerprint']()
            assert (E/(label+'-focus-events.json')).exists() and (E/(label+'-performance.json')).exists(),'Incomplete focus evidence'
        else:experiment['run'](label,hold)
def all():
    for label,journey in [('qa-idle-01',False),('qa-idle-02',False),('qa-journey-01',True),('qa-journey-02',True)]:windows(label,journey)
    focus()
if __name__=='__main__':globals()[sys.argv[1]](*sys.argv[2:])
