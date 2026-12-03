import csv,hashlib,json,math,pathlib,re,runpy,subprocess,sys,urllib.request,datetime
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase15D1';A=pathlib.Path('D:/THEHOLLOWaudio')
V=runpy.run_path(str(R/'Docs/Evidence/Phase15D/verify.py'));sha=V['sha'];require=V['require'];load=V['load'];source=V['source'];fingerprint=V['fingerprint']
def save(name,data):
    with (E/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2)
def external():return {p.relative_to(A).as_posix():{'sha256':sha(p),'bytes':p.stat().st_size} for p in A.rglob('*') if p.is_file()}
def baseline():
    V['V']['D']['process_check']();c=load(R/'Docs/Evidence/Phase15D/regression-01-closing-check.json')
    for n,h in c['hashes'].items():require(sha(R/n)==h,'15D closing mismatch '+n)
    save('baseline.json',{'files':V['V']['inventory'](),'source':source(),'external':external()});return {'baseline':'PASS'}
def audit():
    rows=[]
    for p in A.rglob('*.ogg'):
        d=json.loads(subprocess.check_output(['ffprobe','-v','quiet','-show_format','-show_streams','-of','json',str(p)]));s=d['streams'][0]
        rows.append({'path':p.relative_to(A).as_posix(),'codec':s['codec_name'],'channels':s['channels'],'sampleRate':s['sample_rate'],'duration':float(s['duration']),'bytes':p.stat().st_size,'sha256':sha(p),'tags':s.get('tags',{})})
    save('audio-inventory.json',rows)
    for slug in ('loopable-dungeon-ambience','dungeon-themes'):
        url='https://opengameart.org/content/'+slug
        html=urllib.request.urlopen(urllib.request.Request(url,headers={'User-Agent':'Mozilla/5.0'}),timeout=45).read().decode('utf-8')
        (E/(slug+'-source.html')).write_text(html,encoding='utf-8')
    return {'files':len(rows),'bytes':sum(r['bytes'] for r in rows)}
def result(label):
    r=load(E/(label+'-result.json'));text=(E/(label+'.log')).read_text(errors='replace')
    require(r['exit']==0 and r['sourceFingerprint']==r['sourceFingerprintAfter'],'Run exit/source mismatch')
    require(sha(E/(label+'.log'))==r['logSHA256'] and r['marker'] in text,'Log hash/marker')
    require(not re.search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED|Assertion failed|Aborting batchmode',text,re.I),'Failure in log');return r
def preservation():
    baseline=load(E/'baseline.json');old=baseline['files'];now=V['V']['inventory']()
    editors={'FiveRegionChecks','FiveRegionChecks.Polish','AttackParryChecks','DarkUIChecks','ParryAnimationChecks'}
    allowed={'Assets/_Project/Editor/'+n+'.cs' for n in editors}|{'Assets/_Project/Scripts/UI/Stage01HUD.cs','Assembly-CSharp.csproj','Assembly-CSharp-Editor.csproj','.planning/STATE.md','DEVELOPMENT_PROGRESS.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf','Docs/Evidence/Phase15D1/verify.py'}
    modified={n:{'before':old[n]['sha256'],'after':now[n]['sha256']} for n in old if n in now and old[n]['sha256']!=now[n]['sha256']}
    require(not set(old)-set(now),'Baseline deletion');require(set(modified)<=allowed,'Unallowlisted edits '+repr(set(modified)-allowed))
    added=set(now)-set(old)
    newcode={'Assets/_Project/'+n+s for n in ('Scripts/UI/Stage01HUD.Audio','Editor/AudioIntegrationChecks','Editor/FiveRegionChecks.Audio') for s in ('.cs','.cs.meta')}
    require(all(n.startswith(('Docs/Evidence/Phase15D1/','Assets/_Project/Audio/')) or n in newcode|{'Docs/PHASE15D1_AUDIO_INTEGRATION.md'} for n in added),'Unallowlisted additions '+repr(added))
    for name in ('AttackParryChecks','DarkUIChecks','ParryAnimationChecks'):
        n='Assets/_Project/Editor/'+name+'.cs';b=(R/n).read_bytes();variable=b'args' if name=='ParryAnimationChecks' else b'a';branch=variable+b'.Contains("-hollow15D1")?"Docs/Evidence/Phase15D1/":'
        require(b.count(branch)==1 and hashlib.sha256(b.replace(branch,b'',1)).hexdigest()==old[n]['sha256'],'Regression body changed '+name)
    n='Assets/_Project/Editor/FiveRegionChecks.cs';b=(R/n).read_bytes()
    for h in (b'a.Contains("-hollow15D1")?"Docs/Evidence/Phase15D1/":',b'        public static void RunAudio()=>Begin("audio");\n',b'            if(SessionState.GetString(Mode,"")=="audio"){yield return AudioTests();Metrics();yield break;}\n',b'            if(SessionState.GetString(Mode,"")=="audio"){Debug.Log(ok?"HOLLOW_15D1_AUDIO_OK":"HOLLOW_15D1_AUDIO_FAILED");EditorApplication.Exit(ok?0:1);return;}\n'):
        require(b.count(h)==1,'Audio dispatch hunk');b=b.replace(h,b'',1)
    require(hashlib.sha256(b).hexdigest()==old[n]['sha256'],'Five region regression body changed')
    assets={}
    for ext in ('.unity','.prefab','.fbx','.ogg','.meta','.mat','.inputactions'):
        names=[n for n in old if n.startswith('Assets/') and pathlib.Path(n).suffix.lower()==ext];require(not set(names)&set(modified),'Protected asset changed');assets[ext]=len(names)
    guids=V['V']['D']['guid_check']((n,(R/n).read_text()) for n in now if n.startswith('Assets/') and n.endswith('.meta'))
    selected=load(E/'selected-assets.json');require(len(selected)==4,'Subset count')
    require({(R/r['destination']).name for r in selected}=={p.name for p in (R/'Assets/_Project/Audio/Resources/HollowAudio').glob('*.ogg')},'Subset duplicates/unexpected imports')
    for row in selected:require(sha(R/row['destination'])==row['sha256']==sha(A/row['path']),'Selected bytes changed')
    require(sha(R/'Assets/_Project/Audio/KENNEY-LICENSE.txt')==sha(A/'kenney_impact-sounds/License.txt'),'Kenney license copy')
    require(external()==baseline['external'],'User audio source changed')
    external_entries=load(R/'Docs/Evidence/Phase14/external-baseline.json')+load(R/'Docs/Evidence/Phase15A/external-assets.json')
    for item in external_entries:require(sha(pathlib.Path(item['path']))==item['sha256'],'External asset changed')
    require(sha(R/'Game-Design-Document-Template.pdf')==old['Game-Design-Document-Template.pdf']['sha256'],'Template changed')
    return {'baselineFiles':len(old),'unchanged':len(old)-len(modified),'modified':modified,'added':sorted(added),'deleted':[],'uniqueGuids':guids,'protectedAssets':assets,'selectedFiles':4,'selectedBytes':sum(r['bytes'] for r in selected),'externalAudioFilesUnchanged':len(baseline['external']),'otherExternalEntriesUnchanged':len(external_entries),'templateUnchanged':True,'regressionBodies':'original bytes reconstructed; routing/dispatch only except explicit Polish source budget update'}
def aggregate(label):
    suites={'focused':('FiveRegionChecks.RunAudio','HOLLOW_15D1_AUDIO_OK'),'five-region':('FiveRegionChecks.Run','HOLLOW_14E_RUNTIME_GATES_OK'),'lifecycle':('FiveRegionChecks.RunLifecycle','HOLLOW_14E_LIFECYCLE_OK'),'journey':('FiveRegionChecks.RunJourney','HOLLOW_14F_JOURNEY_OK'),'dark-ui':('DarkUIChecks.Run','HOLLOW_UI15A_RUNTIME_OK'),'attack-parry':('AttackParryChecks.Run','HOLLOW_15B_FOCUSED_OK'),'combat':('CombatChecks.Run','HOLLOW_COMBAT_CHECKS_OK'),'enemy-parry':('EnemyParryChecks.Run','HOLLOW_ENEMY_PARRY_CHECKS_OK'),'integrated':('ParryAnimationChecks.RunIntegrated','HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK')}
    runs={n:result('focused-03' if n=='focused' else label+'-'+n) for n in suites}
    frozen=fingerprint()
    for name,r in runs.items():require((r['method'],r['marker'])==suites[name] and r['sourceFingerprintAfter']==frozen,'Suite/source mismatch '+name)
    focused=(E/'focused-03/assertions.txt').read_text().splitlines();require(len(focused)==13 and len(set(focused))==13,'Focused scenario count')
    full=(E/(label+'-five-region/assertions.txt')).read_text().splitlines();require(full==(R/'Docs/Evidence/Phase15D/regression-01-five-region/assertions.txt').read_text().splitlines(),'Full scenario regression')
    journey=(E/(label+'-journey/assertions.txt')).read_text().splitlines();require(journey==(R/'Docs/Evidence/Phase15D/regression-01-journey/assertions.txt').read_text().splitlines(),'Journey scenario regression')
    rows=list(csv.DictReader((E/(label+'-journey/journey.tsv')).open(),delimiter='\t'));require(len(rows)>9000,'Journey trace size')
    crossings=[];previous=None;maxstep=maxcam=0
    for row in rows:
        pos=tuple(float(row[k]) for k in ('x','y','z'));cam=tuple(float(row[k]) for k in ('cameraX','cameraY','cameraZ'))
        require(all(math.isfinite(v) for v in pos+cam) and pos[1]>-10.5,'Invalid trace')
        require(all(int(row[k])==1 for k in ('players','cameras','listeners','inputs','huds','sessions')),'Authority count')
        if not crossings or crossings[-1]!=row['region']:crossings.append(row['region'])
        if previous and row['epoch']==previous['epoch']:
            require(int(row['frame'])==int(previous['frame'])+1,'Trace gap');step=math.dist(pos,tuple(float(previous[k]) for k in ('x','y','z')));camera=math.dist(cam,tuple(float(previous[k]) for k in ('cameraX','cameraY','cameraZ')))
            require(step<.35 and camera<.4,'Trace discontinuity');maxstep=max(maxstep,step);maxcam=max(maxcam,camera)
        previous=row
    require(crossings==['forsaken','drowned','archive','sanctum','heart','sanctum','archive','drowned','forsaken'],'Region sequence')
    timings=list(csv.DictReader((E/(label+'-attack-parry/timings.tsv')).open(),delimiter='\t'));extended=list(csv.DictReader((E/(label+'-attack-parry/timings-extended.tsv')).open(),delimiter='\t'))
    require(len(timings)==32 and sum(r['result']=='accepted' and 'recovery' in r['case'] for r in timings)==16 and len(extended)==8,'Parry timing coverage')
    for row in extended:
        if row['result']=='buffered':require(0<float(row['buffer_wait_sim_ms'])<=100.1 and 0<=float(row['state_pose_sim_ms'])<60,'Parry buffer timing')
        else:require(row['result']=='rejected' and row['total_sim_ms']=='NA','Rejected buffer')
    data={'status':'AUTOMATED_PASS_AWAITING_HUMAN_REVIEW','audioCoverage':'minimal impact/ambience/exploration subset; dedicated categories remain gaps','manual':'NOT TESTED','fullPhase15DMarkerEmitted':False,'sourceFingerprint':frozen,'runs':runs,'focusedScenarios':focused,'fullScenarios':len(full),'journeyScenarios':len(journey),'traceRows':len(rows),'crossings':crossings,'maxPlayerStep':maxstep,'maxCameraStep':maxcam,'preservation':preservation()}
    save(label+'-review.json',data);return {k:data[k] for k in ('status','manual','fullPhase15DMarkerEmitted','fullScenarios','journeyScenarios','traceRows','sourceFingerprint')}
def closing(label):
    import pymupdf
    review=load(E/(label+'-review.json'));require(review['sourceFingerprint']==fingerprint(),'Closing source mismatch')
    for r in review['runs'].values():result(r['label'])
    V['V']['D']['process_check']();pres=preservation()
    with pymupdf.open(R/'Game-Design-Document-The-Hollow-Below.pdf') as doc:
        text=''.join(p.get_text() for p in doc);images=sum(len(p.get_images()) for p in doc);outside=[i+1 for i,p in enumerate(doc) for b in p.get_text('blocks') if b[0]<0 or b[1]<0 or b[2]>p.rect.width or b[3]>p.rect.height]
        require(len(doc)==6 and images==1 and len(text)>15000 and 'Phase15D.1' in text and not outside,'GDD PDF export')
        pdf={'pages':len(doc),'images':images,'textCharacters':len(text),'outsideBlocks':outside,'templateUnchanged':pres['templateUnchanged']}
    docs=[R/n for n in ('Docs/PHASE15D1_AUDIO_INTEGRATION.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf','.planning/STATE.md','DEVELOPMENT_PROGRESS.md')]
    data={'status':review['status'],'manual':'NOT TESTED','fullPhase15DMarkerEmitted':False,'preservation':pres,'pdf':pdf,'hashes':{p.relative_to(R).as_posix():sha(p) for p in list(E.rglob('*'))+docs if p.is_file()}}
    save(label+'-closing-check.json',data);return {'status':data['status'],'pdf':pdf,'preservation':{k:pres[k] for k in ('baselineFiles','unchanged','uniqueGuids','deleted','selectedBytes','externalAudioFilesUnchanged','otherExternalEntriesUnchanged')}}
if __name__=='__main__':
    mode=sys.argv[1]
    if mode=='baseline':d=baseline()
    elif mode=='audit':d=audit()
    elif mode=='fingerprint':print(fingerprint());sys.exit(0)
    elif mode=='preflight':d=V['V']['D']['process_check']()
    elif mode=='result':d=result(sys.argv[2])
    elif mode=='preservation':d=preservation()
    elif mode=='aggregate':d=aggregate(sys.argv[2])
    elif mode=='closing':d=closing(sys.argv[2])
    else:raise ValueError(mode)
    print(json.dumps(d,indent=2))
