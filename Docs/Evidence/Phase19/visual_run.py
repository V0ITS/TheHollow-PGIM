"""Sequential post-polish Unity QA with real process exit codes and immutable evidence."""
import datetime,json,pathlib,re,runpy,subprocess,sys
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase19';V=runpy.run_path(str(R/'Docs/Evidence/Phase16/verify.py'))
def run(method,label,marker):
    V['process_check']();assert not (E/(label+'.log')).exists(),'Refuse overwrite';(E/label).mkdir(exist_ok=True)
    sourceBefore=V['source']();before=V['fingerprint']();args=['D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe','-batchmode','-projectPath',str(R),'-executeMethod','TheHollowBelow.Editor.'+method,'-logFile',str(E/(label+'.log')),'-hollow15F','-hollow15E','-hollow15D2','-hollow15D1','-hollow15D','-hollow14E','-hollow14D','-hollow15B','-hollow15BNoCapture','-hollowRun','../Phase19/'+label]
    if method=='ParryAnimationChecks.RunIntegrated':args+=['-hollowParry13A1']
    started=datetime.datetime.now(datetime.timezone.utc)
    with (E/(label+'-launch.json')).open('x') as f:json.dump({'method':method,'command':args,'sourceFingerprint':before,'started':started.isoformat()},f,indent=2)
    p=subprocess.run(args,cwd=R);after=V['fingerprint']();log=(E/(label+'.log')).read_text(errors='replace')
    migration=method.startswith('VisualPolish19.')
    ok=p.returncode==0 and marker in log and (migration or before==after) and not re.search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED|Assertion failed|Aborting batchmode',log,re.I)
    sourceAfter=V['source']()
    result={'method':method,'command':args,'started':started.isoformat(),'exit':p.returncode,'wrapperExit':0 if ok else 1,'sourceFingerprint':before,'sourceFingerprintAfter':after,'sourceChanges':{n:{'before':sourceBefore.get(n),'after':sourceAfter.get(n)} for n in set(sourceBefore)|set(sourceAfter) if sourceBefore.get(n)!=sourceAfter.get(n)},'logSHA256':V['sha'](E/(label+'.log')),'marker':marker,'seconds':(datetime.datetime.now(datetime.timezone.utc)-started).total_seconds()}
    with (E/(label+'-result.json')).open('x') as f:json.dump(result,f,indent=2)
    print(json.dumps(result),flush=True);assert ok,'Inspect preserved failed evidence'
def regress():
    frozen=V['fingerprint']()
    for method,suffix,marker in runpy.run_path(str(R/'Docs/Evidence/Phase15F/run.py'))['SUITES']:
        assert V['fingerprint']()==frozen,'Source changed during batch'
        run(method,'visual-regression-01-'+suffix,marker)
if __name__=='__main__':
    if sys.argv[1]=='regress':regress()
    else:run(*sys.argv[1:])
