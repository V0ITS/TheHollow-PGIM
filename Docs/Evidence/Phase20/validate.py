"""Sequential Stage A regression/build/runtime validation with protected accepted builds."""
import datetime,hashlib,json,pathlib,re,runpy,subprocess,sys
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase20';V=runpy.run_path(str(E/'run.py'));S=V['V']
def save(name,data):
    with (E/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2)
def regress():
    suites=runpy.run_path(str(R/'Docs/Evidence/Phase15F/run.py'))['SUITES']
    for method,suffix,marker in suites:
        label=('regression-02-' if suffix=='narrative' else 'regression-01-')+suffix;p=E/(label+'-result.json')
        if p.exists():
            d=json.loads(p.read_text());assert d['exit']==d['wrapperExit']==0 and d['sourceBefore']==d['sourceAfter']==S['fingerprint']();continue
        V['run'](method,label,marker)
def build(label='build-01'):
    extra=[]
    if label!='build-01':
        old=json.loads((E/'build-manifest.json').read_text());folder=R/'Builds/Phase20QA'
        assert {p.relative_to(folder).as_posix():{'sha256':S['sha'](p),'bytes':p.stat().st_size} for p in folder.rglob('*') if p.is_file()}==old['files']
        extra=['-hollow20RebuildVerified']
    before=S['source']();fp=S['fingerprint']();V['run']('MainMenu20.Build',label,'HOLLOW_20_BUILD_OK',extra)
    generated=S['source']();recovery=json.loads((R/'Docs/Evidence/Phase16/build-generated-reconstruction.json').read_text());restored={}
    for n,h in generated.items():
        if before.get(n)==h:continue
        assert n in recovery['originalText'],'Unexpected build mutation '+n
        text=recovery['originalText'][n];assert hashlib.sha256(text.encode()).hexdigest()==before[n]
        if h!=recovery['generatedSHA256'][n]:
            assert n=='Assets/DefaultVolumeProfile.asset',n
            content=(R/n).read_text();root=re.search(r'--- !u!114 &11400000\n[\s\S]*?(?=--- !u!114|\Z)',content)[0]
            reconstructed='%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n'+re.sub(r'  components:[\s\S]*','  components: []\n',root)
            assert reconstructed==text and content.count('  m_ObjectHideFlags: 3')==19
        restored[n]={'generated':h,'restored':before[n]};(R/n).write_bytes(text.encode())
    assert S['fingerprint']()==fp
    folder=R/'Builds/Phase20QA';data={'buildLabel':label,'sourceFingerprint':fp,'restoredSerialization':restored,'files':{p.relative_to(folder).as_posix():{'sha256':S['sha'](p),'bytes':p.stat().st_size} for p in folder.rglob('*') if p.is_file()}}
    if label=='build-01':save('build-manifest.json',data)
    else:(E/'build-manifest.json').write_text(json.dumps(data,indent=2))
def windows(label,quit=False):
    S['process_check']();exe=R/'Builds/Phase20QA/TheHollowBelow_Phase20QA.exe';manifest=json.loads((E/'build-manifest.json').read_text());assert S['fingerprint']()==manifest['sourceFingerprint']
    output=E/label;assert not output.exists();output.mkdir()
    args=[str(exe),'-screen-width','1280','-screen-height','720','-screen-fullscreen','0','-force-d3d11','-hollowMenuQA',str(output),'-logFile',str(output/'Player.log')]+(['-hollowMenuQuit'] if quit else [])
    save(label+'-launch.json',{'command':args,'exeSHA256':S['sha'](exe),'sourceFingerprint':S['fingerprint']()});start=datetime.datetime.now()
    try:p=subprocess.run(args,cwd=R,timeout=300);code=p.returncode
    except subprocess.TimeoutExpired:code=-1
    text=(output/'Player.log').read_text(errors='replace');ok=code==0 and (output/('quit-request.txt' if quit else 'result.txt')).exists() and not re.search(r'Exception:|NullReferenceException|Crash!!!|HOLLOW_20_MENU_QA_FAILED',text)
    if not quit:ok=ok and (output/'result.txt').read_text()=='PASS' and 'HOLLOW_20_MENU_QA_OK' in text
    save(label+'-result.json',{'playerExit':code,'wrapperExit':0 if ok else 1,'seconds':(datetime.datetime.now()-start).total_seconds(),'logSHA256':S['sha'](output/'Player.log'),'sourceFingerprint':S['fingerprint'](),'virtualInput':True,'humanAcceptance':'NOT TESTED'});assert ok,'Inspect Windows QA log'
    print(label+' PASS',flush=True)
if __name__=='__main__':globals()[sys.argv[1]](*sys.argv[2:])
