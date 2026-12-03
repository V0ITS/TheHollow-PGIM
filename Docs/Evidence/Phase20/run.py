"""Single Unity process, bounded execution, immutable attempt evidence."""
import datetime,json,pathlib,re,runpy,subprocess,sys
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase20'
V=runpy.run_path(str(R/'Docs/Evidence/Phase16/verify.py'))
def run(method,label,marker,extra=None):
    V['process_check']();assert not (E/(label+'.log')).exists()
    (E/label).mkdir(exist_ok=True)
    args=['D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe','-batchmode','-projectPath',str(R),'-executeMethod','TheHollowBelow.Editor.'+method,'-logFile',str(E/(label+'.log')),'-hollow15F','-hollow15E','-hollow15D2','-hollow15D1','-hollow15D','-hollow14E','-hollow14D','-hollow15B','-hollow15BNoCapture','-hollowRun','../Phase20/'+label]
    if method=='ParryAnimationChecks.RunIntegrated':args+=['-hollowParry13A1']
    if method=='MainMenu20.Check':args+=['-hollowMenuQA',str(E/label)]
    args+=extra or []
    start=datetime.datetime.now(datetime.timezone.utc);before=V['fingerprint']()
    try:p=subprocess.run(args,cwd=R,timeout=1500);code=p.returncode
    except subprocess.TimeoutExpired:code=-1
    log=(E/(label+'.log')).read_text(errors='replace');ok=code==0 and marker in log and not re.search(r'Exception:|error CS\d+|Assertion failed|Aborting batchmode',log,re.I)
    result={'command':args,'exit':code,'wrapperExit':0 if ok else 1,'seconds':(datetime.datetime.now(datetime.timezone.utc)-start).total_seconds(),'sourceBefore':before,'sourceAfter':V['fingerprint'](),'logSHA256':V['sha'](E/(label+'.log'))}
    (E/(label+'-result.json')).write_text(json.dumps(result,indent=2));print(json.dumps(result),flush=True)
    assert ok,'Inspect failed log'
if __name__=='__main__':run(*sys.argv[1:])
