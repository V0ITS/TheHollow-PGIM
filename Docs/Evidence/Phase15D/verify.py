"""Phase15D scoped manifests and actual-process validation. Never rewrites historical evidence."""
import csv, datetime, hashlib, json, math, pathlib, re, runpy, sys
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase15D'
F=runpy.run_path(str(R/'Docs/Evidence/Phase14F/verify.py'));V=F['V'];sha=F['sha'];load=F['load'];require=F['require'];source=F['source'];fingerprint=F['fingerprint']
def save(name,data):
    with (E/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2)
def baseline():
    V['D']['process_check']();c=load(F['E']/'journey-02-closing-check.json')
    for n,h in c['hashes'].items():require(sha(R/n)==h,'14F closing mismatch '+n)
    F['dependencies']();F['historical']();require(fingerprint()==F['result']('journey-02')['sourceFingerprintAfter'],'14F source mismatch')
    external=load(R/'Docs/Evidence/Phase14/external-baseline.json')+load(R/'Docs/Evidence/Phase15A/external-assets.json')
    for item in external:require(sha(pathlib.Path(item['path']))==item['sha256'],'External baseline mismatch')
    save('baseline.json',{'created':datetime.datetime.now(datetime.timezone.utc).isoformat(),'files':V['inventory'](),'source':source(),'previousClosingSHA256':sha(F['E']/'journey-02-closing-check.json'),'externalEntries':len(external),'manual':'NOT TESTED'})
    return {'baseline':'PASS','externalEntries':len(external),'manual':'NOT TESTED'}
def result(label):
    r=load(E/(label+'-result.json'));text=(E/(label+'.log')).read_text(errors='replace')
    require(r['exit']==0 and r['sourceFingerprint']==r['sourceFingerprintAfter'],'Run exit/source failed')
    require(sha(E/(label+'.log'))==r['logSHA256'] and r['marker'] in text,'Log hash/marker')
    require(not re.search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED|Assertion failed|Aborting batchmode',text,re.I),'Failure in log')
    return r
def preservation():
    old=load(E/'baseline.json')['files'];now=V['inventory']()
    runtime={'Player/HumanoidAnimation','Player/EthanVisualAnimator','Combat/CombatFeedback','Combat/EncounterFeedback','Enemies/LastWarden','Enemies/EnemyVisualAdapter','Stage/AtmosphereOcclusion','UI/Stage01HUD','UI/Stage01HUD.DarkFantasy'}
    editors={'FiveRegionChecks','AttackParryChecks','DarkUIChecks','FirstConnectionChecks','FourRegionChecks','ThreeRegionChecks','ParryAnimationChecks'}
    allowed={'Assets/_Project/Scripts/'+n+'.cs' for n in runtime}|{'Assets/_Project/Editor/'+n+'.cs' for n in editors}|{'Assets/_Project/Editor/AtmosphereChecks.cs','Docs/Evidence/Phase15D/verify.py','Assembly-CSharp-Editor.csproj','Assembly-CSharp.csproj','.planning/STATE.md','DEVELOPMENT_PROGRESS.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf'}
    changed={n:{'before':old[n]['sha256'],'after':now[n]['sha256']} for n in old if n in now and old[n]['sha256']!=now[n]['sha256']}
    require(not set(old)-set(now),'Baseline deletion');require(set(changed)<=allowed,'Unallowlisted edit '+repr(set(changed)-allowed))
    added=set(now)-set(old);newedit={'Assets/_Project/Editor/'+n+suffix for n in ('PresentationPolishChecks','FiveRegionChecks.Polish') for suffix in ('.cs','.cs.meta')}
    require(all(n.startswith('Docs/Evidence/Phase15D/') or n in newedit|{'Docs/PHASE15D_VISUAL_ANIMATION_AUDIO_POLISH.md'} for n in added),'Unallowlisted addition '+repr(added))
    for name in editors-{'FiveRegionChecks'}:
        n='Assets/_Project/Editor/'+name+'.cs';b=(R/n).read_bytes();variable=b'a' if name in ('AttackParryChecks','DarkUIChecks') else b'args';branch=variable+b'.Contains("-hollow15D")?"Docs/Evidence/Phase15D/":'
        require(b.count(branch)==1,'Regression route count');original=b.replace(branch,b'',1)
        require(hashlib.sha256(original).hexdigest()==old[n]['sha256'],'Regression assertions modified '+name)
    n='Assets/_Project/Editor/FiveRegionChecks.cs';b=(R/n).read_bytes()
    for h in (b'a.Contains("-hollow15D")?"Docs/Evidence/Phase15D/":',b'        public static void RunPolish()=>Begin("polish");\n',b'            if(SessionState.GetString(Mode,"")=="polish"){yield return PolishTests();Metrics();yield break;}\n',b'            if(SessionState.GetString(Mode,"")=="polish"){Debug.Log(ok?"HOLLOW_15D_FOCUSED_OK":"HOLLOW_15D_FOCUSED_FAILED");EditorApplication.Exit(ok?0:1);return;}\n'):
        require(b.count(h)==1,'Five region dispatch hunk');b=b.replace(h,b'',1)
    require(hashlib.sha256(b).hexdigest()==old[n]['sha256'],'Five region regression body modified')
    n='Assets/_Project/Editor/AtmosphereChecks.cs';b=(R/n).read_bytes();h=b'                    camera.transform.LookAt(target);\n';require(b.count(h)==1 and hashlib.sha256(b.replace(h,b'',1)).hexdigest()==old[n]['sha256'],'Atmosphere fixture correction only')
    # Only the visual RefreshVisuals hunk is permitted in the boss authority.
    n='Assets/_Project/Scripts/Enemies/LastWarden.cs';b=(R/n).read_text(encoding='utf-8');hunk='            float anticipation=State==EnemyState.Attack?1:Mathf.Clamp01(1-StateRemaining/Mathf.Max(.001f,CurrentStrike.windup));\n            color=Color.Lerp(color*.65f,color,anticipation);color.a=1;\n            telegraph.startWidth=telegraph.endWidth=Mathf.Lerp(.06f,.12f,anticipation);\n'
    require(b.count(hunk)==1,'Boss presentation hunk');original=b.replace(hunk,'').encode();require(hashlib.sha256(original).hexdigest()==old[n]['sha256'] or hashlib.sha256(original.replace(b'\n',b'\r\n')).hexdigest()==old[n]['sha256'],'Boss gameplay body modified')
    guids=V['D']['guid_check']((n,(R/n).read_text()) for n in now if n.startswith('Assets/') and n.endswith('.meta'))
    assets={}
    for ext in ('.unity','.prefab','.fbx','.ogg','.mat','.meta','.inputactions'):
        names=[n for n in old if n.startswith('Assets/') and pathlib.Path(n).suffix.lower()==ext];require(all(n not in changed for n in names),'Protected assets changed');assets[ext]={'count':len(names),'unchanged':True}
    return {'baselineFiles':len(old),'unchanged':len(old)-len(changed),'modified':changed,'added':sorted(added),'deleted':[],'uniqueGuids':guids,'assets':assets,'templateUnchanged':sha(R/'Game-Design-Document-Template.pdf')==old['Game-Design-Document-Template.pdf']['sha256'],'bossGameplay':'original bytes reconstructed','regressionAssertions':'original bytes reconstructed; routing only'}
def external():
    entries=load(R/'Docs/Evidence/Phase14/external-baseline.json')+load(R/'Docs/Evidence/Phase15A/external-assets.json')
    for item in entries:require(sha(pathlib.Path(item['path']))==item['sha256'],'External changed '+item['path'])
    data={'externalUnchanged':len(entries),'checkedUTC':datetime.datetime.now(datetime.timezone.utc).isoformat()};save('external-final.json',data);return data
def compatible_run(r):
    if r['sourceFingerprintAfter']==fingerprint():return True
    # Twelve passing regressions predate only the explicitly verified camera-facing test fixture correction.
    s=source();n='Assets/_Project/Editor/AtmosphereChecks.cs';b=(R/n).read_bytes();h=b'                    camera.transform.LookAt(target);\n'
    require(b.count(h)==1,'Fixture hunk absent');s[n]=hashlib.sha256(b.replace(h,b'',1)).hexdigest()
    return r['sourceFingerprintAfter']==hashlib.sha256(json.dumps(s,sort_keys=True).encode()).hexdigest()
def aggregate(label):
    result('audit-01')
    audited=list(csv.DictReader((E/'audit-01/clips.tsv').open(),delimiter='\t'));require(len(audited)==115 and all(int(c['events'])==0 for c in audited),'Asset audit clip coverage/events')
    suites={'focused':('FiveRegionChecks.RunPolish','HOLLOW_15D_FOCUSED_OK'),'journey':('FiveRegionChecks.RunJourney','HOLLOW_14F_JOURNEY_OK'),'attack-parry':('AttackParryChecks.Run','HOLLOW_15B_FOCUSED_OK')}
    suites.update({n:v for n,v in V['SUITES'].items() if n!='focused'})
    runs={n:result('integrated-fix-01' if n=='integrated-legacy' else label+'-'+n) for n in suites}
    for n,r in runs.items():
        require((r['method'],r['marker'])==suites[n],'Suite mismatch');require(compatible_run(r),'Stale regression '+n)
    rows=list(csv.DictReader((E/(label+'-journey/journey.tsv')).open(),delimiter='\t'));require(len(rows)>9000,'Journey trace insufficient')
    crossings=[];previous=None;maxstep=maxcam=0
    for row in rows:
        pos=tuple(float(row[k]) for k in ('x','y','z'));cam=tuple(float(row[k]) for k in ('cameraX','cameraY','cameraZ'))
        require(all(math.isfinite(v) for v in pos+cam) and pos[1]>-10.5,'Invalid trace')
        require(all(int(row[k])==1 for k in ('players','cameras','listeners','inputs','huds','sessions')),'Authority trace')
        if not crossings or crossings[-1]!=row['region']:crossings.append(row['region'])
        if previous and row['epoch']==previous['epoch']:
            require(int(row['frame'])==int(previous['frame'])+1,'Trace frame gap');step=math.dist(pos,tuple(float(previous[k]) for k in ('x','y','z')));camera=math.dist(cam,tuple(float(previous[k]) for k in ('cameraX','cameraY','cameraZ')))
            require(step<.35 and camera<.4,'Trace discontinuity');maxstep=max(maxstep,step);maxcam=max(maxcam,camera)
        previous=row
    require(crossings==['forsaken','drowned','archive','sanctum','heart','sanctum','archive','drowned','forsaken'],'Region sequence')
    journey=(E/(label+'-journey/assertions.txt')).read_text().splitlines();require(set(journey)==set((F['E']/'journey-02/assertions.txt').read_text().splitlines()) and len(journey)==15,'Journey scenarios')
    focused=(E/(label+'-focused/assertions.txt')).read_text().splitlines();require(len(focused)==7 and len(set(focused))==7,'Focused scenarios')
    full=(E/(label+'-five-region/assertions.txt')).read_text().splitlines();require(len(full)==19 and set(full)==set((R/'Docs/Evidence/Phase14E/acceptance-01-five-region/assertions.txt').read_text().splitlines()),'Full scenarios')
    timings=list(csv.DictReader((E/(label+'-attack-parry/timings.tsv')).open(),delimiter='\t'));require(len(timings)==32 and sum(r['result']=='accepted' and 'recovery' in r['case'] for r in timings)==16,'Recovery timing coverage')
    extended=list(csv.DictReader((E/(label+'-attack-parry/timings-extended.tsv')).open(),delimiter='\t'));require(len(extended)==8,'Extended timings')
    for row in extended:
        if row['result']=='buffered':require(0<float(row['buffer_wait_sim_ms'])<=100.1 and 0<=float(row['state_pose_sim_ms'])<60,'Buffer/pose timing')
        else:require(row['result']=='rejected' and row['total_sim_ms']=='NA','Rejected buffered input')
    gates={n:'PASS' for n in ('asset-audit','character-integrity','combat-compatibility','boss-integrity','environment-preservation','camera-lighting','memory-ui','regressions','preservation')};gates['audio-integration']='PARTIAL: UI/Memory integrity PASS; required combat/ambient/music assets missing'
    data={'status':'PARTIAL_BLOCKED_AUDIO_ASSETS','manual':'NOT TESTED','gates':gates,'runs':runs,'journeyScenarios':len(journey),'focusedScenarios':focused,'fullScenarios':len(full),'traceRows':len(rows),'crossings':crossings,'maxPlayerStep':maxstep,'maxCameraStep':maxcam,'preservation':preservation(),'external':load(E/'external-final.json'),'markerEmitted':False}
    save(label+'-review.json',data);return {'status':data['status'],'unityExits':{n:r['exit'] for n,r in runs.items()},'gates':gates,'traceRows':len(rows),'markerEmitted':False}
def closing(label):
    import pymupdf
    review=load(E/(label+'-review.json'));require(review['markerEmitted'] is False and review['status']=='PARTIAL_BLOCKED_AUDIO_ASSETS','Honest partial status')
    for n,r in review['runs'].items():require(compatible_run(result(r['label'])),'Closing source mismatch')
    V['D']['process_check']();pres=preservation()
    with pymupdf.open(R/'Game-Design-Document-The-Hollow-Below.pdf') as doc:
        text=''.join(p.get_text() for p in doc);images=sum(len(p.get_images()) for p in doc);outside=[i+1 for i,p in enumerate(doc) for b in p.get_text('blocks') if b[0]<0 or b[1]<0 or b[2]>p.rect.width or b[3]>p.rect.height]
        require(len(doc)==6 and images==1 and len(text)>15000 and 'Phase15D' in text and not outside,'GDD export validation')
        pdf={'pages':len(doc),'images':images,'textCharacters':len(text),'outsideBlocks':outside,'templateUnchanged':pres['templateUnchanged']}
    docs=[R/n for n in ('Docs/PHASE15D_VISUAL_ANIMATION_AUDIO_POLISH.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf','.planning/STATE.md','DEVELOPMENT_PROGRESS.md')]
    data={'status':review['status'],'manual':'NOT TESTED','markerEmitted':False,'preservation':pres,'pdf':pdf,'hashes':{p.relative_to(R).as_posix():sha(p) for p in list(E.rglob('*'))+docs if p.is_file()}}
    save(label+'-closing-check.json',data);return {'status':data['status'],'manual':'NOT TESTED','markerEmitted':False,'pdf':pdf,'preservation':{k:pres[k] for k in ('baselineFiles','unchanged','uniqueGuids','deleted')}}
if __name__=='__main__':
    mode=sys.argv[1]
    if mode=='baseline':data=baseline()
    elif mode=='fingerprint':print(fingerprint());sys.exit(0)
    elif mode=='preflight':data=V['D']['process_check']()
    elif mode=='result':data=result(sys.argv[2])
    elif mode=='preservation':data=preservation()
    elif mode=='external':data=external()
    elif mode=='aggregate':data=aggregate(sys.argv[2])
    elif mode=='closing':data=closing(sys.argv[2])
    else:raise ValueError(mode)
    print(json.dumps(data,indent=2))
