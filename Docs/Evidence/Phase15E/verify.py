"""Phase15E immutable baseline, fresh-run verification and scoped preservation."""
import csv,datetime,hashlib,json,math,pathlib,re,runpy,sys
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase15E'
V=runpy.run_path(str(R/'Docs/Evidence/Phase15D2/verify.py'))
sha=V['sha'];load=V['load'];require=V['require'];source=V['source'];fingerprint=V['fingerprint']
inventory=V['V']['V']['V']['inventory'];process_check=V['V']['V']['V']['D']['process_check']
def save(name,data):
    with (E/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2)
def baseline():
    process_check();c=load(R/'Docs/Evidence/Phase15D2/regression-02-closing-check.json')
    for n,h in c['hashes'].items():require(sha(R/n)==h,'Previous closing mismatch '+n)
    require(fingerprint()==c['sourceFingerprint'],'Previous source mismatch')
    review=load(R/'Docs/Evidence/Phase15D2/regression-02-review.json')
    for r in review['runs'].values():V['result'](r['label'])
    memories={p.relative_to(R).as_posix():p.read_text(encoding='utf-8') for p in (R/'Assets/_Project/ScriptableObjects/Memories').glob('*.asset')}
    save('baseline.json',{'created':datetime.datetime.now(datetime.timezone.utc).isoformat(),'files':inventory(),'source':source(),'external':V['V']['external'](),'memories':memories,'priorClosingSHA256':sha(R/'Docs/Evidence/Phase15D2/regression-02-closing-check.json'),'priorRuns':len(review['runs'])})
    return {'baseline':'PASS','previousRuns':len(review['runs']),'fingerprint':fingerprint()}
def result(label):
    r=load(E/(label+'-result.json'));text=(E/(label+'.log')).read_text(errors='replace')
    require(r['exit']==r['wrapperExit']==0 and r['sourceFingerprint']==r['sourceFingerprintAfter']==fingerprint(),'Exit/stale source '+label)
    require(sha(E/(label+'.log'))==r['logSHA256'] and r['marker'] in text,'Log/marker '+label)
    require(not re.search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED|Assertion failed|Aborting batchmode',text,re.I),'Log failure '+label)
    return r
def reconstruct(name,remove=(),replace=()):
    old=load(E/'baseline.json')['files'];b=(R/name).read_bytes()
    for h in remove:
        h=h.encode();require(b.count(h)==1,'Reconstruction hunk '+name);b=b.replace(h,b'',1)
    for after,before in replace:
        require(b.count(after.encode())==1,'Replacement hunk '+name);b=b.replace(after.encode(),before.encode(),1)
    require(hashlib.sha256(b).hexdigest()==old[name]['sha256'],'Original reconstruction mismatch '+name)
def preservation():
    baseline=load(E/'baseline.json');old=baseline['files'];now=inventory()
    editors={'FiveRegionChecks','AttackParryChecks','DarkUIChecks','ParryAnimationChecks'}
    runtime={'Memory/MemoryEchoDefinition','UI/Stage01HUD','UI/Stage01HUD.DarkFantasy','Stage/Stage05Progress'}
    allowed={'Assets/_Project/Editor/'+n+'.cs' for n in editors}|{'Assets/_Project/Scripts/'+n+'.cs' for n in runtime}|set(baseline['memories'])|{'Assembly-CSharp.csproj','Assembly-CSharp-Editor.csproj','.planning/STATE.md','DEVELOPMENT_PROGRESS.md','Docs/ECHOES_OF_WISDOM_NARRATIVE.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf','Docs/Evidence/Phase15E/verify.py'}
    modified={n:{'before':old[n]['sha256'],'after':now[n]['sha256']} for n in old if n in now and old[n]['sha256']!=now[n]['sha256']}
    require(not set(old)-set(now),'Baseline deletion');require(set(modified)<=allowed,'Unallowlisted edits '+repr(set(modified)-allowed))
    added=set(now)-set(old);newcode={'Assets/_Project/Editor/FiveRegionChecks.Narrative.cs'+suffix for suffix in ('','.meta')}
    require(all(n.startswith('Docs/Evidence/Phase15E/') or n in newcode|{'Docs/PHASE15E_ECHOES_OF_WISDOM.md'} for n in added),'Unallowlisted additions '+repr(added))
    textbytes=0
    for n,original in baseline['memories'].items():
        text=(R/n).read_text(encoding='utf-8');lines=[s for s in text.splitlines(keepends=True) if s.startswith('  reflection: ')]
        require(len(lines)==(0 if n.endswith('ArchiveReconstruction.asset') else 1),'Reflection field count '+n)
        for line in lines:text=text.replace(line,'',1);textbytes+=len(line.encode())
        require(text==original,'Canon/effect/ID/flag/reconstruction changed '+n)
    reconstruct('Assets/_Project/Scripts/Memory/MemoryEchoDefinition.cs',[
        '        [SerializeField, TextArea(2, 4)] private string reflection;\n','        public string Reflection => reflection;\n'])
    reconstruct('Assets/_Project/Scripts/UI/Stage01HUD.cs',[
        '        private const string ForgottenPromise = "\\n\\nThe Forgotten Promise — Ethan, after the Warden\\nHe kept the darkness below. I can understand the fear behind his vigil without surrendering my choice to it. Protecting the world need not mean choosing for everyone who follows.";\n',
        '                    (string.IsNullOrWhiteSpace(echo.Reflection) ? "" : "\\n\\nEthan\'s reflection\\n" + echo.Reflection) +\n',
        '                    (echo.Id == "echo.archive.last-guardian" && stage is Stage04Progress sanctum && sanctum.BossDefeated ? ForgottenPromise : "") +\n'])
    reconstruct('Assets/_Project/Scripts/Stage/Stage05Progress.cs',[
        ' Protection will cost him the life he could have lived above.',' Freedom cannot promise what comes after it.',
        ' He can still mourn the life beyond these stones.',' The open sky offers no answer to that loss.'])
    reconstruct('Assets/_Project/Scripts/UI/Stage01HUD.DarkFantasy.cs',replace=[
        ('y=(h-460)/2','y=(h-400)/2'),('new Rect(x,y,780,460)','new Rect(x,y,780,400)'),
        ('new Rect(x+28,y+100,724,140)','new Rect(x+28,y+100,724,110)'),('new Rect(x+28,y+250,724,120)','new Rect(x+28,y+220,724,90)'),
        ('new Rect(x+28,y+394,724,40)','new Rect(x+28,y+334,724,40)'),('new Rect(x+28,y+394,350,40)','new Rect(x+28,y+334,350,40)'),('new Rect(x+402,y+394,350,40)','new Rect(x+402,y+334,350,40)')])
    for name in editors-{'FiveRegionChecks'}:
        v='args' if name=='ParryAnimationChecks' else 'a';reconstruct('Assets/_Project/Editor/'+name+'.cs',[v+'.Contains("-hollow15E")?"Docs/Evidence/Phase15E/":'])
    reconstruct('Assets/_Project/Editor/FiveRegionChecks.cs',[
        'a.Contains("-hollow15E")?"Docs/Evidence/Phase15E/":',
        '        public static void RunNarrative()=>Begin("narrative");\n',
        '            if(SessionState.GetString(Mode,"")=="narrative"){yield return NarrativeTests();Metrics();yield break;}\n',
        '            if(SessionState.GetString(Mode,"")=="narrative"){Debug.Log(ok?"HOLLOW_15E_FOCUSED_OK":"HOLLOW_15E_FOCUSED_FAILED");EditorApplication.Exit(ok?0:1);return;}\n'])
    protected={}
    for ext in ('.unity','.prefab','.fbx','.ogg','.wav','.meta','.mat','.inputactions'):
        names=[n for n in old if n.startswith('Assets/') and pathlib.Path(n).suffix.lower()==ext];require(not set(names)&set(modified),'Protected asset changed');protected[ext]=len(names)
    guids=V['V']['V']['V']['D']['guid_check']((n,(R/n).read_text()) for n in now if n.startswith('Assets/') and n.endswith('.meta'))
    require(V['V']['external']()==baseline['external'],'External audio tree changed')
    entries=load(R/'Docs/Evidence/Phase14/external-baseline.json')+load(R/'Docs/Evidence/Phase15A/external-assets.json')
    for item in entries:require(sha(pathlib.Path(item['path']))==item['sha256'],'Other external changed')
    require(sha(R/'Game-Design-Document-Template.pdf')==old['Game-Design-Document-Template.pdf']['sha256'],'Template changed')
    return {'baselineFiles':len(old),'unchanged':len(old)-len(modified),'modified':modified,'added':sorted(added),'deleted':[],'protected':protected,'uniqueGuids':guids,'externalAudioFilesUnchanged':len(baseline['external']),'otherExternalEntriesUnchanged':len(entries),'templateUnchanged':True,'canonReconstruction':'All original six assets and reconstruction byte-equivalent after removing reflection field','gameplayReconstruction':'Ending text additions only; all other stage/combat/boss/puzzle/session authority hashes unchanged','regressionReconstruction':'Evidence routing/dispatch only; existing assertions unchanged','serializedReflectionLineBytes':textbytes}
def aggregate(label):
    suites=runpy.run_path(str(E/'run.py'))['SUITES'];runs={n:result(label+'-'+n) for method,n,marker in suites}
    for method,n,marker in suites:require(runs[n]['method']==method and runs[n]['marker']==marker,'Suite identity '+n)
    focused=(E/(label+'-focused/assertions.txt')).read_text().splitlines()
    require(len([x for x in focused if x.startswith('15E-')])==15 and len(set(focused))==len(focused),'Focused categories')
    for n,prior in [('five-region','regression-02-five-region'),('journey','regression-02-journey'),('audio','regression-02-audio'),('combat-audio','focused-04')]:
        require((E/(label+'-'+n+'/assertions.txt')).read_text()==(R/('Docs/Evidence/Phase15D2/'+prior+'/assertions.txt')).read_text(),'Existing scenario preservation '+n)
    rows=list(csv.DictReader((E/(label+'-journey/journey.tsv')).open(),delimiter='\t'));require(len(rows)>9000,'Journey trace size');crossings=[];previous=None;maxstep=maxcam=0
    for row in rows:
        pos=tuple(float(row[k]) for k in ('x','y','z'));cam=tuple(float(row[k]) for k in ('cameraX','cameraY','cameraZ'));require(all(math.isfinite(v) for v in pos+cam) and pos[1]>-10.5,'Trace positions')
        require(all(int(row[k])==1 for k in ('players','cameras','listeners','inputs','huds','sessions')),'Trace authorities')
        if not crossings or crossings[-1]!=row['region']:crossings.append(row['region'])
        if previous and row['epoch']==previous['epoch']:
            require(int(row['frame'])==int(previous['frame'])+1,'Trace gap');step=math.dist(pos,tuple(float(previous[k]) for k in ('x','y','z')));camera=math.dist(cam,tuple(float(previous[k]) for k in ('cameraX','cameraY','cameraZ')));require(step<.35 and camera<.4,'Trace discontinuity');maxstep=max(maxstep,step);maxcam=max(maxcam,camera)
        previous=row
    require(crossings==['forsaken','drowned','archive','sanctum','heart','sanctum','archive','drowned','forsaken'],'Trace region order')
    gates={n:'PASS' for n in ('canonAudit','forsaken','drowned','archive','sanctum','heart','journalMemoryIntegrity','endingConsistency','requiredRegressions','preservation')}
    data={'status':'AUTOMATED_PASS_AWAITING_HUMAN_REVIEW','gates':gates,'sourceFingerprint':fingerprint(),'runs':runs,'focusedCategories':15,'focusedAssertions':focused,'traceRows':len(rows),'crossings':crossings,'maxPlayerStep':maxstep,'maxCameraStep':maxcam,'preservation':preservation(),'manual':'NOT TESTED'}
    save(label+'-review.json',data);return {k:data[k] for k in ('status','sourceFingerprint','focusedCategories','traceRows','manual')}
def closing(label):
    import pymupdf
    review=load(E/(label+'-review.json'));require(review['sourceFingerprint']==fingerprint(),'Closing source mismatch')
    for r in review['runs'].values():result(r['label'])
    process_check();pres=preservation()
    with pymupdf.open(R/'Game-Design-Document-The-Hollow-Below.pdf') as doc:
        text=''.join(p.get_text() for p in doc);images=sum(len(p.get_images()) for p in doc);outside=[i+1 for i,p in enumerate(doc) for b in p.get_text('blocks') if b[0]<0 or b[1]<0 or b[2]>p.rect.width or b[3]>p.rect.height]
        require(len(doc)>=6 and images>=1 and len(text)>15000 and 'Phase15E' in text and 'Forgotten Promise' in text and not outside,'GDD export')
        pdf={'pages':len(doc),'images':images,'textCharacters':len(text),'outsideBlocks':outside}
    docs=[R/n for n in ('Docs/PHASE15E_ECHOES_OF_WISDOM.md','Docs/ECHOES_OF_WISDOM_NARRATIVE.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf','.planning/STATE.md','DEVELOPMENT_PROGRESS.md')]
    data={'status':review['status'],'gates':review['gates'],'manual':'NOT TESTED','sourceFingerprint':fingerprint(),'preservation':pres,'pdf':pdf,'hashes':{p.relative_to(R).as_posix():sha(p) for p in list(E.rglob('*'))+docs if p.is_file()}}
    save(label+'-closing-check.json',data);return {'status':data['status'],'pdf':pdf,'preservation':{k:pres[k] for k in ('baselineFiles','unchanged','uniqueGuids','deleted','externalAudioFilesUnchanged','otherExternalEntriesUnchanged')}}
if __name__=='__main__':print(json.dumps(globals()[sys.argv[1]](*sys.argv[2:]),indent=2))
