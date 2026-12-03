"""Scoped 14F audit; historical evidence is read-only. No gameplay assertions inferred."""
import csv, datetime, hashlib, json, math, pathlib, re, runpy, sys
R=pathlib.Path(__file__).resolve().parents[3]
E=R/'Docs/Evidence/Phase14F'
OLD=R/'Docs/Evidence/Phase14E'
V=runpy.run_path(str(OLD/'verify.py'))
sha=V['sha']; load=V['load']; require=V['require']; source=V['source']; fingerprint=V['fingerprint']
def save(name,data):
    with (E/name).open('x',encoding='utf-8') as f: json.dump(data,f,indent=2)
def historical():
    closing=load(OLD/'acceptance-01-closing-check.json')
    require(sha(OLD/'acceptance-01-acceptance.json')==closing['acceptanceSHA256'],'Acceptance changed')
    diagnosis=load(OLD/'acceptance-01-verifier-diagnosis.json')
    for n,h in diagnosis['originalEvidence'].items(): require(sha(R/n)==h,'Evidence changed '+n)
    runs={n:V['result']('acceptance-01-'+n) for n in V['SUITES']}
    f=load(OLD/'acceptance-01-freeze.json')
    for n,r in runs.items(): require(r['sourceFingerprint']==r['sourceFingerprintAfter']==f['fingerprint'],'Historical run source '+n)
    require(closing['exit']==0 and closing['automatedGates']==10 and closing['scenarios']==19,'Closing acceptance invalid')
    return {'runs':runs,'pinnedEvidence':len(diagnosis['originalEvidence']),'closingSHA256':sha(OLD/'acceptance-01-closing-check.json')}
def baseline():
    V['D']['process_check']();V['frozen']('acceptance-01');h=historical()
    for n,v in load(OLD/'acceptance-01-closing-check.json')['documents'].items(): require(sha(R/n)==v,'Closing document changed '+n)
    save('baseline.json',{'created':datetime.datetime.now(datetime.timezone.utc).isoformat(),'files':V['inventory'](),'source':source(),'historical':h})
    return {'baseline':'PASS','historicalUnityExitCodes':{n:r['exit'] for n,r in h['runs'].items()},'manual':'NOT TESTED'}
def result(label):
    r=load(E/(label+'-result.json'));text=(E/(label+'.log')).read_text(errors='replace')
    require(r['exit']==0 and r['sourceFingerprint']==r['sourceFingerprintAfter'],'Run exit/source failed')
    require(sha(E/(label+'.log'))==r['logSHA256'] and r['marker'] in text,'Log hash/marker')
    require(not re.search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED|Assertion failed|Aborting batchmode',text,re.I),'Failure in log')
    return r
def dependencies():
    old=load(E/'baseline.json')['source'];now=source()
    main='Assets/_Project/Editor/FiveRegionChecks.cs'
    for n,h in old.items():
        if n!=main: require(now.get(n)==h,'Inherited dependency changed: '+n)
    text=(R/main).read_bytes()
    replacements=[
        (b'(a.Contains("-hollow14F")?"Docs/Evidence/Phase14F/":"Docs/Evidence/Phase14E/")',b'"Docs/Evidence/Phase14E/"'),
        (b'            if(SessionState.GetString(Mode,"")=="journey"){yield return Journey();Metrics();yield break;}\n',b''),
        (b'if(SessionState.GetString(Mode,"")=="journey")JourneySample();',b''),
        (b'            if(SessionState.GetString(Mode,"")=="journey"){SaveJourney();Debug.Log(ok?"HOLLOW_14F_JOURNEY_OK":"HOLLOW_14F_JOURNEY_FAILED");EditorApplication.Exit(ok?0:1);return;}\n',b'')]
    text=text.replace(b'\r\n',b'\n')
    for a,b in replacements:
        require(text.count(a)==1,'Unreviewed dispatch hunk');text=text.replace(a,b,1)
    # Compare against original byte hash, accepting only the baseline's newline encoding.
    require(hashlib.sha256(text).hexdigest()==old[main] or hashlib.sha256(text.replace(b'\n',b'\r\n')).hexdigest()==old[main],'Original harness body changed')
    added=set(now)-set(old)
    require(added=={'Assets/_Project/Editor/FiveRegionChecks.Journey.cs','Assets/_Project/Editor/FiveRegionChecks.Journey.cs.meta'},'Unexpected source addition')
    return {'originalSourceFiles':len(old),'unchanged':len(old)-1,'dispatch':'original bytes reconstructed','newEditorFiles':sorted(added),'runtimeAssetsSettingsPackages':'byte-identical'}
def preservation():
    old=load(E/'baseline.json')['files'];now=V['inventory']()
    allowed={'Docs/Evidence/Phase14F/verify.py','Assets/_Project/Editor/FiveRegionChecks.cs','Assembly-CSharp-Editor.csproj','Assembly-CSharp.csproj','.planning/STATE.md','DEVELOPMENT_PROGRESS.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf'}
    changed={n:{'before':old[n]['sha256'],'after':now[n]['sha256']} for n in old if n in now and old[n]['sha256']!=now[n]['sha256']}
    require(not set(old)-set(now),'Baseline deletion');require(set(changed)<=allowed,'Unallowlisted edit '+repr(set(changed)-allowed))
    added=set(now)-set(old)
    require(all(n.startswith('Docs/Evidence/Phase14F/') or n in {'Docs/PHASE14F_END_TO_END_QA.md','Assets/_Project/Editor/FiveRegionChecks.Journey.cs','Assets/_Project/Editor/FiveRegionChecks.Journey.cs.meta'} for n in added),'Unallowlisted addition')
    external=load(R/'Docs/Evidence/Phase14/external-baseline.json')+load(R/'Docs/Evidence/Phase15A/external-assets.json')
    for item in external: require(sha(pathlib.Path(item['path']))==item['sha256'],'External changed')
    guids=V['D']['guid_check']((n,(R/n).read_text()) for n in now if n.startswith('Assets/') and n.endswith('.meta'))
    return {'baselineFiles':len(old),'unchanged':len(old)-len(changed),'modified':changed,'added':sorted(added),'deleted':[],'uniqueGuids':guids,'externalUnchanged':len(external),'templateUnchanged':sha(R/'Game-Design-Document-Template.pdf')==old['Game-Design-Document-Template.pdf']['sha256']}
def aggregate(label):
    r=result(label);require(r['sourceFingerprintAfter']==fingerprint(),'Source changed after run');deps=dependencies();hist=historical();pres=preservation()
    expected={'initialization-single-authority-preload','geometry-floor-clearance-navigation','Stage1-input-key-gate-completion','Stage2-input-levers-sword-completion','Stage3-input-memories-symbols-completion','Warden-input-two-phase-defeat','Guardian-route-acquisition-dedup','HeartWitness-journal-input-dedup-modal','Unremembered-input-two-phase-defeat','Seal-input-preview-cancel-confirm-focus-repeat','Seal-input-restart-uncommitted-rollback','Unremembered-refight-input-two-phase-defeat','Release-input-preview-cancel-confirm-focus-repeat','Release-input-restart-pre-ending-snapshot','journey-five-region-reverse-persistent-state'}
    scenarios=(E/label/'assertions.txt').read_text().splitlines();require(len(scenarios)==len(expected) and set(scenarios)==expected,'Scenario set mismatch')
    rows=list(csv.DictReader((E/label/'journey.tsv').open(),delimiter='\t'));require(len(rows)>9000,'Too few samples')
    crossings=[];previous=None;maxstep=maxcam=0
    for row in rows:
        pos=tuple(float(row[k]) for k in ('x','y','z'));cam=tuple(float(row[k]) for k in ('cameraX','cameraY','cameraZ'))
        require(all(math.isfinite(v) for v in pos+cam) and pos[1]>-10.5,'Nonfinite/fallen trace')
        require(all(int(row[k])==1 for k in ('players','cameras','listeners','inputs','huds','sessions')),'Authority trace')
        if not crossings or crossings[-1]!=row['region']:crossings.append(row['region'])
        if previous:
            require(int(row['frame'])>int(previous['frame']),'Frame order')
            if row['epoch']==previous['epoch']:
                require(int(row['frame'])==int(previous['frame'])+1,'Missing continuity frame')
                step=math.dist(pos,tuple(float(previous[k]) for k in ('x','y','z')));camera=math.dist(cam,tuple(float(previous[k]) for k in ('cameraX','cameraY','cameraZ')))
                require(step<.35 and camera<.4,'Trace discontinuity');maxstep=max(maxstep,step);maxcam=max(maxcam,camera)
        previous=row
    require(crossings==['forsaken','drowned','archive','sanctum','heart','sanctum','archive','drowned','forsaken'],'Journey region sequence')
    data={'automated':'PASS','manual':'NOT TESTED','freshRun':r,'scenarios':scenarios,'traceRows':len(rows),'crossings':crossings,'maxPlayerStep':maxstep,'maxCameraStep':maxcam,'dependencies':deps,'inherited':hist,'preservation':pres,'gates':{n:'PASS' for n in ('initialization','E2E-progression','physical-traversal-backtrack','combat','both-bosses','checkpoint-restart','Seal-Release','UI-input-authority','regressions','preservation')}}
    save(label+'-acceptance.json',data);return data
def closing(label):
    import pymupdf
    acceptance=load(E/(label+'-acceptance.json'));r=result(label)
    require(acceptance['freshRun']==r and r['sourceFingerprintAfter']==fingerprint(),'Closing run mismatch')
    require(len(acceptance['gates'])==10 and set(acceptance['gates'].values())=={'PASS'},'Closing gates')
    dependencies();historical();pres=preservation();V['D']['process_check']()
    pdf=R/'Game-Design-Document-The-Hollow-Below.pdf'
    with pymupdf.open(pdf) as doc:
        text=''.join(p.get_text() for p in doc);images=sum(len(p.get_images()) for p in doc)
        outside=[{'page':i+1,'bounds':b[:4]} for i,p in enumerate(doc) for b in p.get_text('blocks') if b[0]<0 or b[1]<0 or b[2]>p.rect.width or b[3]>p.rect.height]
        require(len(doc)==6 and images==1 and len(text)>15000 and not outside and 'Phase14F' in text,'PDF validation')
        pdfcheck={'pages':len(doc),'images':images,'textCharacters':len(text),'outsideBlocks':outside,'templateUnchanged':pres['templateUnchanged']}
    artifacts=[p for p in E.rglob('*') if p.is_file()]
    documents=[R/n for n in ('Docs/PHASE14F_END_TO_END_QA.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf','.planning/STATE.md','DEVELOPMENT_PROGRESS.md')]
    data={'status':'PASS','automatedGates':10,'freshScenarios':15,'freshUnityExit':r['exit'],'manual':'NOT TESTED','preservation':pres,'pdf':pdfcheck,'hashes':{p.relative_to(R).as_posix():sha(p) for p in artifacts+documents}}
    save(label+'-closing-check.json',data)
    return {'status':data['status'],'automatedGates':10,'manual':'NOT TESTED','preservation':{k:pres[k] for k in ('baselineFiles','unchanged','uniqueGuids','externalUnchanged','deleted')},'pdf':pdfcheck}
if __name__=='__main__':
    mode=sys.argv[1]
    if mode=='baseline': data=baseline()
    elif mode=='fingerprint': print(fingerprint());sys.exit(0)
    elif mode=='preflight': data=V['D']['process_check']()
    elif mode=='result': data=result(sys.argv[2])
    elif mode=='dependencies': data=dependencies()
    elif mode=='preserve': data=preservation()
    elif mode=='aggregate': data=aggregate(sys.argv[2])
    elif mode=='closing': data=closing(sys.argv[2])
    else: raise ValueError(mode)
    print(json.dumps(data,indent=2))
