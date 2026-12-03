import ctypes,datetime,hashlib,json,pathlib,re,runpy,subprocess,sys
V=runpy.run_path(str(pathlib.Path(__file__).with_name('verify.py')));E=V['E'];R=V['R'];save=V['save'];fingerprint=V['fingerprint']
def run(method,label,marker,edit=False):
    assert re.fullmatch('[a-z0-9-]+',label)
    for suffix in ('','-launch.json','-result.json','.log'):assert not (E/(label+suffix)).exists(),'Refuse overwrite'
    V['V']['V']['D']['process_check']();before=fingerprint();(E/label).mkdir()
    args=['D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe','-batchmode','-projectPath',str(R),'-executeMethod','TheHollowBelow.Editor.'+method,'-logFile',str(E/(label+'.log')),'-hollow15D1','-hollow15D','-hollow14E','-hollow14D','-hollow15B','-hollow15BNoCapture','-hollowRun',label]
    if edit:args+=['-quit']
    if method=='ParryAnimationChecks.RunIntegrated':args+=['-hollowParry13A1']
    started=datetime.datetime.now(datetime.timezone.utc);save(label+'-launch.json',{'method':method,'command':args,'sourceFingerprint':before,'started':started.isoformat()})
    process=subprocess.run(args,cwd=R);after=fingerprint()
    data={'method':method,'label':label,'exit':process.returncode,'sourceFingerprint':before,'sourceFingerprintAfter':after,'logSHA256':V['sha'](E/(label+'.log')),'marker':marker,'seconds':(datetime.datetime.now(datetime.timezone.utc)-started).total_seconds(),'configuration':edit}
    save(label+'-result.json',data)
    if edit:
        assert process.returncode==0 and marker in (E/(label+'.log')).read_text(errors='replace')
    else:V['result'](label)
    print(json.dumps(data),flush=True)
if __name__=='__main__':
    # Match the existing Windows runner mutex; never overlap Unity project writers.
    kernel=ctypes.WinDLL('kernel32',use_last_error=True);kernel.CreateMutexW.restype=ctypes.c_void_p
    kernel.CreateMutexW.argtypes=[ctypes.c_void_p,ctypes.c_bool,ctypes.c_wchar_p]
    kernel.WaitForSingleObject.argtypes=[ctypes.c_void_p,ctypes.c_uint32]
    mutex=kernel.CreateMutexW(None,False,'Local\\Hollow14DRunner')
    if not mutex or kernel.WaitForSingleObject(mutex,0) not in (0,128):raise RuntimeError('Unity runner already active')
    if sys.argv[1]=='regress':
        suites=[('FiveRegionChecks.RunAudio','focused','HOLLOW_15D1_AUDIO_OK'),('FiveRegionChecks.Run','five-region','HOLLOW_14E_RUNTIME_GATES_OK'),('FiveRegionChecks.RunLifecycle','lifecycle','HOLLOW_14E_LIFECYCLE_OK'),('FiveRegionChecks.RunJourney','journey','HOLLOW_14F_JOURNEY_OK'),('DarkUIChecks.Run','dark-ui','HOLLOW_UI15A_RUNTIME_OK'),('AttackParryChecks.Run','attack-parry','HOLLOW_15B_FOCUSED_OK'),('CombatChecks.Run','combat','HOLLOW_COMBAT_CHECKS_OK'),('EnemyParryChecks.Run','enemy-parry','HOLLOW_ENEMY_PARRY_CHECKS_OK'),('ParryAnimationChecks.RunIntegrated','integrated','HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK')]
        frozen=fingerprint()
        for method,suffix,marker in suites:
            if suffix=='focused':
                accepted=V['result']('focused-03');assert accepted['sourceFingerprintAfter']==frozen
                continue
            assert fingerprint()==frozen,'Source changed during batch'
            run(method,sys.argv[2]+'-'+suffix,marker)
    else:run(sys.argv[1],sys.argv[2],sys.argv[3],len(sys.argv)>4 and sys.argv[4]=='edit')
