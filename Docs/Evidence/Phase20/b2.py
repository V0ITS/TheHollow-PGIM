"""B2 provenance and bounded Unity execution; accepted outputs are read-only."""
import datetime, hashlib, json, pathlib, re, runpy, subprocess, sys
R = pathlib.Path(__file__).resolve().parents[3]
E = R/'Docs/Evidence/Phase20'
V = runpy.run_path(str(E/'run.py'))
S = V['V']
def save(name, data):
    with (E/name).open('x', encoding='utf-8') as f: json.dump(data, f, indent=2)
def baseline():
    audit = runpy.run_path(str(E/'b1_audit.py'))
    S['process_check']()
    accepted = audit['accepted']()
    b1 = json.loads((E/'stage-b1-audit.json').read_text())
    assert S['source']() == b1['source']
    save('b2-baseline.json', {'createdUTC':datetime.datetime.now(datetime.timezone.utc).isoformat(),
        'source':S['source'](), 'acceptedBuilds':accepted,
        'evidence':{p.relative_to(R).as_posix():S['sha'](p) for p in E.rglob('*') if p.is_file() and p.name!='b2.py'},
        'template':S['sha'](R/'Game-Design-Document-Template.pdf'),
        'phase19':S['sha'](R/'Docs/Evidence/Phase19/acceptance-closing-check.json')})
    print('B2 baseline pinned; three accepted builds verified', flush=True)
def probe(label):
    V['run']('AnimationB2.Check', label, 'HOLLOW_B2_PROBE_OK', ['-hollowB2',str(E/label)])
def regress(prefix):
    for method, suffix, marker in runpy.run_path(str(R/'Docs/Evidence/Phase15F/run.py'))['SUITES']:
        V['run'](method,prefix+'-'+suffix,marker)
def build(label):
    before=S['source'](); fp=S['fingerprint']()
    V['run']('AnimationB2.Build',label,'HOLLOW_B2_BUILD_OK')
    recovery=json.loads((R/'Docs/Evidence/Phase16/build-generated-reconstruction.json').read_text());restored={}
    for n,h in S['source']().items():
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
    folder=R/'Builds/Phase20B2QA'
    save('b2-build-manifest.json',{'sourceFingerprint':fp,'restoredSerialization':restored,
        'files':{p.relative_to(folder).as_posix():{'sha256':S['sha'](p),'bytes':p.stat().st_size} for p in folder.rglob('*') if p.is_file()}})
def windows(label, menu=''):
    S['process_check']();exe=R/'Builds/Phase20B2QA/TheHollowBelow_Phase20B2QA.exe'
    assert S['fingerprint']()==json.loads((E/'b2-build-manifest.json').read_text())['sourceFingerprint']
    output=E/label;output.mkdir()
    args=[str(exe),'-screen-width','1280','-screen-height','720','-screen-fullscreen','0','-force-d3d11',
        '-hollowMenuQA' if menu else '-hollowB2',str(output),'-logFile',str(output/'Player.log')]
    save(label+'-launch.json',{'command':args,'sourceFingerprint':S['fingerprint'](),'exeSHA256':S['sha'](exe)})
    start=datetime.datetime.now();p=subprocess.run(args,cwd=R,timeout=360)
    text=(output/'Player.log').read_text(errors='replace')
    marker='HOLLOW_20_MENU_QA_OK' if menu else 'HOLLOW_B2_PROBE_OK'
    ok=p.returncode==0 and (output/'result.txt').read_text()=='PASS' and marker in text and not re.search(r'Exception:|Crash!!!|error CS\d+',text)
    save(label+'-result.json',{'playerExit':p.returncode,'wrapperExit':0 if ok else 1,'sourceFingerprint':S['fingerprint'](),
        'logSHA256':S['sha'](output/'Player.log'),'seconds':(datetime.datetime.now()-start).total_seconds(),'humanAcceptance':'NOT TESTED'})
    assert ok
    print(label+' PASS',flush=True)
def review():
    import csv, statistics
    baseline=json.loads((E/'b2-baseline.json').read_text());now=S['source']()
    changed=[n for n,h in baseline['source'].items() if now.get(n)!=h]
    assert set(changed)=={'Assets/_Project/Scripts/Player/HumanoidAnimation.cs','Assets/_Project/Scripts/Player/ParryPresentation.cs'},changed
    added=sorted(set(now)-set(baseline['source']))
    assert set(added)=={p+s for p in ('Assets/_Project/Editor/AnimationB2.cs','Assets/_Project/Scripts/Player/AnimationB2Probe.cs') for s in ('','.meta')},added
    for n,h in baseline['evidence'].items():assert S['sha'](R/n)==h,n
    assert S['sha'](R/'Game-Design-Document-Template.pdf')==baseline['template']
    assert S['sha'](R/'Docs/Evidence/Phase19/acceptance-closing-check.json')==baseline['phase19']
    audit=runpy.run_path(str(E/'b1_audit.py'))
    b=json.loads((E/'baseline.json').read_text());manifests=dict(b['builds']);manifests['Phase20QA']=json.loads((E/'build-manifest.json').read_text())['files']
    for name,expected in manifests.items():assert audit['files'](R/'Builds'/name)==expected,name
    b1=json.loads((E/'stage-b1-audit.json').read_text());assert audit['files'](pathlib.Path('D:/THEHOLLOWanimation'))==b1['inventory']['externalFiles']
    results={}
    for label in ['b2-final-probe-01','b2-windows-animation-01','b2-windows-menu-01']+['b2-final-01-'+s for _,s,_ in runpy.run_path(str(R/'Docs/Evidence/Phase15F/run.py'))['SUITES']]:
        d=json.loads((E/(label+'-result.json')).read_text());assert d['wrapperExit']==0,label
        assert d.get('sourceAfter',d.get('sourceFingerprint'))==S['fingerprint'](),label
        log=E/label/'Player.log' if 'playerExit' in d else E/(label+'.log')
        assert S['sha'](log)==d['logSHA256'],label
        assert d.get('playerExit',d.get('exit'))==0,label
        results[label]=d
    manifest=json.loads((E/'b2-build-manifest.json').read_text())
    assert manifest['sourceFingerprint']==S['fingerprint']()
    assert audit['files'](R/'Builds/Phase20B2QA')==manifest['files']
    build=json.loads((E/'b2-build.json').read_text());assert build['result']=='Succeeded' and build['errors']==0
    metrics={}
    for label in ('b2-before-01','b2-final-probe-01','b2-windows-animation-01'):
        rows=list(csv.DictReader((E/label/'poses.tsv').open(),delimiter='\t'));cases={}
        for case in dict.fromkeys(r['case'] for r in rows):
            group=[r for r in rows if r['case']==case];valid=group[2:]
            if not valid:continue
            cases[case]={'minimumMeshY':min(float(r['bladeFloor']) for r in valid),
                'meanPalmGap':statistics.mean(float(r['palmGap']) for r in valid),
                'maxUpperArmDelta':max(float(r['armDelta']) for r in valid),
                'stoppedGaitMax':max([float(r['gaitHz']) for r in valid if float(r['rootSpeed'])==0] or [0])}
        metrics[label]=cases
    import pymupdf
    with pymupdf.open(R/'Game-Design-Document-The-Hollow-Below.pdf') as pdf:
        text=''.join(p.get_text() for p in pdf);outside=[i+1 for i,p in enumerate(pdf) for b in p.get_text('blocks') if b[0]<0 or b[1]<0 or b[2]>p.rect.width or b[3]>p.rect.height]
        images=sum(len(p.get_images()) for p in pdf)
        assert len(pdf)==6 and images>=1 and 'B2' in text and not outside
        export={'pages':len(pdf),'images':images,'textCharacters':len(text),'outsideBlocks':outside}
    save('b2-review.json',{'sourceFingerprint':S['fingerprint'](),'changed':changed,'added':added,'acceptedBuildsPreserved':True,
        'historicalEvidencePreserved':True,'externalOriginalsPreserved':True,'phase19Preserved':True,'templatePreserved':True,
        'results':results,'build':build,'metrics':metrics,'measurementLimit':'Coroutine samples precede LateUpdate except synchronous impact; first samples after reset excluded. Flat support fixture, not terrain/body collision or performance benchmark.',
        'pdf':export,'gates':{'1':'PASS','2':'PARTIAL','3':'PARTIAL','4':'PARTIAL','5':'PASS','6':'PASS','7':'PASS','8':'PARTIAL','9':'PASS','10':'PASS'},
        'windowsVisualLimitation':'Runtime fixture primitive uses default material and renders magenta in Windows captures; normal-world menu capture renders correctly. Assertions PASS does not mean visual gate PASS.',
        'status':'6 PASS / 4 PARTIAL; NOT TECHNICALLY READY','humanAcceptance':'NOT TESTED'})
    print('B2 provenance / regression / Windows review PASS',flush=True)
if __name__=='__main__': globals()[sys.argv[1]](*sys.argv[2:])
