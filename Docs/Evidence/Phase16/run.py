import datetime,json,pathlib,runpy,subprocess,sys
V=runpy.run_path(str(pathlib.Path(__file__).with_name('verify.py')));R=V['R'];E=V['E']
def restore(label):
    V['process_check']();recovery=V['load'](E/'build-generated-reconstruction.json');baseline=V['load'](E/'baseline.json');changed={}
    for n,text in recovery['originalText'].items():
        original=text.encode();assert __import__('hashlib').sha256(original).hexdigest()==baseline['source'][n]
        current=V['sha'](R/n)
        if current==baseline['source'][n]:continue
        if current!=recovery['generatedSHA256'][n]:
            # Unity assigns fresh local IDs to default volume subassets on each generation.
            assert n=='Assets/DefaultVolumeProfile.asset','Unexpected modification '+n
            import re
            content=(R/n).read_text();root=re.search(r'--- !u!114 &11400000\n[\s\S]*?(?=--- !u!114|\Z)',content)[0]
            reconstructed='%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n'+re.sub(r'  components:[\s\S]*','  components: []\n',root)
            assert reconstructed==text and content.count('  m_ObjectHideFlags: 3')==19,'Unexpected volume generation'
        changed[n]={'generated':current,'restored':baseline['source'][n]}
    for n in changed:(R/n).write_bytes(recovery['originalText'][n].encode())
    V['save'](label+'-serialization-restore.json',{'restored':changed,'sourceFingerprintAfter':V['fingerprint']()});return changed
def build(label):
    V['process_check']();assert not (E/(label+'.log')).exists(),'Refuse overwrite';before=V['fingerprint']()
    args=['D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe','-batchmode','-projectPath',str(R),'-buildTarget','Win64','-executeMethod','TheHollowBelow.Editor.WindowsDevelopmentBuild.Build','-hollowBuildLabel',label,'-logFile',str(E/(label+'.log'))]
    V['save'](label+'-launch.json',{'command':args,'sourceFingerprint':before});start=datetime.datetime.now();p=subprocess.run(args,cwd=R);generated=V['fingerprint']();restore(label);after=V['fingerprint']();text=(E/(label+'.log')).read_text(errors='replace')
    ok=p.returncode==0 and 'HOLLOW_16_BUILD_OK' in text and before==after
    result={'unityExit':p.returncode,'wrapperExit':0 if ok else 1,'sourceFingerprint':before,'sourceFingerprintAfter':after,'logSHA256':V['sha'](E/(label+'.log')),'seconds':(datetime.datetime.now()-start).total_seconds()};V['save'](label+'-result.json',result);print(json.dumps(result),flush=True);assert ok
def smoke(label,extra_args=(),timeout=240):
    out=E/label;assert not out.exists(),'Refuse overwrite';out.mkdir();exe=R/'Builds/Development/TheHollowBelow_Development.exe'
    args=[str(exe),'-screen-fullscreen','0','-screen-width','1280','-screen-height','720','-logFile',str(out/'Player.log'),'-hollowQAOutput',str(out)]+list(extra_args)
    scope='Rendered virtual-input journey with survival/damage/checkpoint fixtures; no human acceptance' if '-hollowJourney' in extra_args else 'Rendered idle Forsaken startup; no human/input/transition/boss acceptance'
    V['save'](label+'-launch.json',{'command':args,'exeSHA256':V['sha'](exe),'sourceFingerprint':V['fingerprint'](),'scope':scope})
    p=subprocess.Popen(args,cwd=exe.parent)
    import ctypes,time
    from ctypes import wintypes
    class Memory(ctypes.Structure):
        _fields_=[('cb',wintypes.DWORD),('PageFaultCount',wintypes.DWORD)]+[(n,ctypes.c_size_t) for n in ('PeakWorkingSetSize','WorkingSetSize','QuotaPeakPagedPoolUsage','QuotaPagedPoolUsage','QuotaPeakNonPagedPoolUsage','QuotaNonPagedPoolUsage','PagefileUsage','PeakPagefileUsage','PrivateUsage')]
    query=ctypes.WinDLL('psapi',use_last_error=True).GetProcessMemoryInfo
    query.argtypes=[wintypes.HANDLE,ctypes.POINTER(Memory),wintypes.DWORD];query.restype=wintypes.BOOL
    samples=[];start=time.perf_counter()
    while p.poll() is None:
        m=Memory();m.cb=ctypes.sizeof(m)
        if query(wintypes.HANDLE(int(p._handle)),ctypes.byref(m),m.cb):samples.append({'secondsSinceLaunch':time.perf_counter()-start,'workingSetBytes':m.WorkingSetSize,'privateCommitBytes':m.PrivateUsage,'peakWorkingSetBytes':m.PeakWorkingSetSize})
        else:samples.append({'secondsSinceLaunch':time.perf_counter()-start,'error':ctypes.get_last_error()})
        if time.perf_counter()-start>timeout:
            p.terminate();exit=p.wait();V['save'](label+'-timeout.json',{'timeout':True,'exit':exit});raise TimeoutError('Player timeout')
        try:p.wait(timeout=.5)
        except subprocess.TimeoutExpired:pass
    exit=p.returncode
    V['save'](label+'-process-memory.json',{'method':'Windows GetProcessMemoryInfo PROCESS_MEMORY_COUNTERS_EX, external Python sampler, approximately500ms','scope':'Whole process lifetime including startup and post-measurement evidence writing; not exactly the30s frame window','pid':p.pid,'samples':samples})
    text=(out/'Player.log').read_text(errors='replace');ok=exit==0 and 'HOLLOW_16_RUNTIME_SMOKE_OK' in text
    result={'playerExit':exit,'wrapperExit':0 if ok else 1,'logSHA256':V['sha'](out/'Player.log'),'sourceFingerprint':V['fingerprint']()};V['save'](label+'-result.json',result);print(json.dumps(result),flush=True);assert ok
def regress(label):
    V['process_check']();frozen=V['fingerprint']()
    for method,suffix,marker in [('FiveRegionChecks.RunPresentation','focused','HOLLOW_15F_FOCUSED_OK'),('FiveRegionChecks.RunLifecycle','lifecycle','HOLLOW_14E_LIFECYCLE_OK')]:
        name=label+'-'+suffix;assert not (E/(name+'.log')).exists();(E/name).mkdir()
        # Existing15F dispatcher supports a relative evidence directory. No source edits/rerouting needed.
        args=['D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe','-batchmode','-projectPath',str(R),'-executeMethod','TheHollowBelow.Editor.'+method,'-hollow15F','-hollowRun','../Phase16/'+name,'-logFile',str(E/(name+'.log'))]
        V['save'](name+'-launch.json',{'command':args,'sourceFingerprint':frozen});p=subprocess.run(args,cwd=R);text=(E/(name+'.log')).read_text(errors='replace');after=V['fingerprint']()
        ok=p.returncode==0 and marker in text and after==frozen and not __import__('re').search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED',text)
        result={'unityExit':p.returncode,'wrapperExit':0 if ok else 1,'method':method,'marker':marker,'sourceFingerprint':frozen,'sourceFingerprintAfter':after,'logSHA256':V['sha'](E/(name+'.log')),'assertionCount':len((E/name/'assertions.txt').read_text().splitlines())};V['save'](name+'-result.json',result);print(json.dumps(result),flush=True);assert ok
if __name__=='__main__':globals()[sys.argv[1]](sys.argv[2])
