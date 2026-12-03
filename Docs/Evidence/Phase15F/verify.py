"""Phase15F evidence: immutable prerequisite, source freeze and preservation."""
import csv,datetime,json,pathlib,runpy,sys,re,hashlib,math
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase15F'
V=runpy.run_path(str(R/'Docs/Evidence/Phase15E/verify.py'));sha=V['sha'];load=V['load'];require=V['require'];source=V['source'];fingerprint=V['fingerprint'];inventory=V['inventory'];process_check=V['process_check']
def save(name,data):
    with (E/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2)
def baseline():
    process_check();c=load(R/'Docs/Evidence/Phase15E/acceptance-01-closing-check.json')
    for n,h in c['hashes'].items():require(sha(R/n)==h,'15E closing mismatch '+n)
    require(c['sourceFingerprint']==fingerprint() and len(c['gates'])==10 and all(s=='PASS' for s in c['gates'].values()),'15E prerequisite')
    review=load(R/'Docs/Evidence/Phase15E/acceptance-01-review.json')
    for r in review['runs'].values():V['result'](r['label'])
    save('baseline.json',{'created':datetime.datetime.now(datetime.timezone.utc).isoformat(),'files':inventory(),'source':source(),'external':V['V']['V']['external'](),'priorClosingSHA256':sha(R/'Docs/Evidence/Phase15E/acceptance-01-closing-check.json'),'priorRuns':12,'priorGates':c['gates'],'priorSuccessMarker':'HOLLOW_PHASE15E_ECHOES_OF_WISDOM_OK','priorMarkerIssued':'Conversation after closing verifier exit0; supported by pinned closing evidence'})
    return {'prerequisite':'PASS','priorRuns':12,'fingerprint':fingerprint()}
def result(label):
    r=load(E/(label+'-result.json'));text=(E/(label+'.log')).read_text(errors='replace')
    require(r['exit']==r['wrapperExit']==0 and r['sourceFingerprint']==r['sourceFingerprintAfter']==fingerprint(),'Exit/stale source '+label)
    require(sha(E/(label+'.log'))==r['logSHA256'] and r['marker'] in text,'Log/marker '+label)
    require(not re.search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED|Assertion failed|Aborting batchmode',text,re.I),'Log failure '+label)
    return r
def reconstruct(name,remove=(),replace=()):
    old=load(E/'baseline.json')['files'];b=(R/name).read_bytes()
    for text in remove:
        h=text.encode();require(b.count(h)==1,'Reconstruction hunk '+name);b=b.replace(h,b'',1)
    for after,before in replace:
        require(b.count(after.encode())==1,'Replacement hunk '+name);b=b.replace(after.encode(),before.encode(),1)
    require(hashlib.sha256(b).hexdigest()==old[name]['sha256'],'Original reconstruction mismatch '+name)
def preservation():
    baseline=load(E/'baseline.json');old=baseline['files'];now=inventory()
    editors={'FiveRegionChecks','AttackParryChecks','DarkUIChecks','ParryAnimationChecks'}
    allowed={'Assets/_Project/Editor/'+n+'.cs' for n in editors}|{'Assets/_Project/Scripts/UI/Stage01HUD.cs','Assembly-CSharp.csproj','Assembly-CSharp-Editor.csproj','.planning/STATE.md','DEVELOPMENT_PROGRESS.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf','Docs/Evidence/Phase15F/verify.py'}
    modified={n:{'before':old[n]['sha256'],'after':now[n]['sha256']} for n in old if n in now and old[n]['sha256']!=now[n]['sha256']}
    require(not set(old)-set(now),'Baseline deletion');require(set(modified)<=allowed,'Unallowlisted edits '+repr(set(modified)-allowed))
    added=set(now)-set(old);newcode={'Assets/_Project/Editor/FiveRegionChecks.Presentation.cs'+s for s in ('','.meta')}
    require(all(n.startswith('Docs/Evidence/Phase15F/') or n in newcode|{'Docs/PHASE15F_FINAL_PRESENTATION_POLISH.md'} for n in added),'Unallowlisted additions '+repr(added))
    reconstruct('Assets/_Project/Scripts/UI/Stage01HUD.cs',[
        '        private MemoryEchoDefinition journalEcho;\n        private bool journalAftermath;\n        private string journalText;\n',
        '                bool aftermath = echo != null && echo.Id == "echo.archive.last-guardian" && stage is Stage04Progress sanctum && sanctum.BossDefeated;\n                if (journalText != null && journalEcho == echo && journalAftermath == aftermath) return journalText;\n                journalEcho = echo; journalAftermath = aftermath;\n                // Definitions are immutable authored content during play; derive context from restored authority.\n'],[
        ('return journalText = echo == null','return echo == null'),
        ('(aftermath ? ForgottenPromise : "")','(echo.Id == "echo.archive.last-guardian" && stage is Stage04Progress sanctum && sanctum.BossDefeated ? ForgottenPromise : "")')])
    for n in editors-{'FiveRegionChecks'}:
        v='args' if n=='ParryAnimationChecks' else 'a';reconstruct('Assets/_Project/Editor/'+n+'.cs',[v+'.Contains("-hollow15F")?"Docs/Evidence/Phase15F/":'])
    reconstruct('Assets/_Project/Editor/FiveRegionChecks.cs',[
        'a.Contains("-hollow15F")?"Docs/Evidence/Phase15F/":',
        '        public static void RunPresentation()=>Begin("presentation");\n',
        '            if(SessionState.GetString(Mode,"")=="presentation"){yield return PresentationTests();Metrics();yield break;}\n',
        '            if(SessionState.GetString(Mode,"")=="presentation"){Debug.Log(ok?"HOLLOW_15F_FOCUSED_OK":"HOLLOW_15F_FOCUSED_FAILED");EditorApplication.Exit(ok?0:1);return;}\n'])
    protected={}
    for ext in ('.unity','.prefab','.fbx','.ogg','.wav','.meta','.mat','.inputactions','.asset'):
        names=[n for n in old if n.startswith('Assets/') and pathlib.Path(n).suffix.lower()==ext];require(not set(names)&set(modified),'Protected asset changed');protected[ext]=len(names)
    guids=V['V']['V']['V']['V']['D']['guid_check']((n,(R/n).read_text()) for n in now if n.startswith('Assets/') and n.endswith('.meta'))
    require(V['V']['V']['external']()==baseline['external'],'External audio tree changed')
    entries=load(R/'Docs/Evidence/Phase14/external-baseline.json')+load(R/'Docs/Evidence/Phase15A/external-assets.json')
    for item in entries:require(sha(pathlib.Path(item['path']))==item['sha256'],'Other external changed')
    require(sha(R/'Docs/Evidence/Phase15E/acceptance-01-closing-check.json')==baseline['priorClosingSHA256'],'15E closure changed')
    return {'baselineFiles':len(old),'unchanged':len(old)-len(modified),'modified':modified,'added':sorted(added),'deleted':[],'protected':protected,'uniqueGuids':guids,'externalAudioFilesUnchanged':len(baseline['external']),'otherExternalEntriesUnchanged':len(entries),'templateUnchanged':True,'runtimeReconstruction':'Journal cache only; all gameplay, audio, lore, endings, boss, checkpoint authorities unchanged','regressionReconstruction':'Evidence routing/dispatch only; existing test bodies unchanged','historicalEvidenceUnchanged':True}
def aggregate(label):
    baseline=load(E/'baseline.json');require(baseline['priorRuns']==12 and len(baseline['priorGates'])==10 and all(s=='PASS' for s in baseline['priorGates'].values()),'Pinned15E prerequisite')
    suites=runpy.run_path(str(E/'run.py'))['SUITES'];runs={n:result(label+'-'+n) for method,n,marker in suites}
    for method,n,marker in suites:require(runs[n]['method']==method and runs[n]['marker']==marker,'Suite identity '+n)
    focused=(E/(label+'-focused/assertions.txt')).read_text().splitlines();require(len([s for s in focused if s.startswith('15F-')])==4,'Focused categories')
    for n,prior in [('narrative','focused'),('five-region','five-region'),('lifecycle','lifecycle'),('journey','journey'),('polish','polish'),('audio','audio'),('combat-audio','combat-audio')]:
        require((E/(label+'-'+n+'/assertions.txt')).read_text()==(R/('Docs/Evidence/Phase15E/acceptance-01-'+prior+'/assertions.txt')).read_text(),'Existing scenario preservation '+n)
    rows=list(csv.DictReader((E/(label+'-journey/journey.tsv')).open(),delimiter='\t'));require(len(rows)>9000,'Journey size');crossings=[];previous=None;maxstep=maxcam=0
    for row in rows:
        pos=tuple(float(row[k]) for k in ('x','y','z'));cam=tuple(float(row[k]) for k in ('cameraX','cameraY','cameraZ'));require(all(math.isfinite(v) for v in pos+cam) and pos[1]>-10.5,'Trace position')
        require(all(int(row[k])==1 for k in ('players','cameras','listeners','inputs','huds','sessions')),'Trace authorities')
        if not crossings or crossings[-1]!=row['region']:crossings.append(row['region'])
        if previous and row['epoch']==previous['epoch']:
            require(int(row['frame'])==int(previous['frame'])+1,'Trace gap');step=math.dist(pos,tuple(float(previous[k]) for k in ('x','y','z')));camera=math.dist(cam,tuple(float(previous[k]) for k in ('cameraX','cameraY','cameraZ')));require(step<.35 and camera<.4,'Trace discontinuity');maxstep=max(maxstep,step);maxcam=max(maxcam,camera)
        previous=row
    require(crossings==['forsaken','drowned','archive','sanctum','heart','sanctum','archive','drowned','forsaken'],'Traversal order')
    perf=performance(label);audit=load(E/'audio-candidate-audit.json');require(audit['sourceTreeUnchanged'] and audit['downloads']==0,'Audio audit')
    gates={n:'PASS' for n in ('prerequisite15E','combatPresentation','enemyBossPresentation','fiveRegionPresentation','narrativePresentation','runtimeLifecycle','performanceInvestigation','requiredRegressions','preservation')};gates['audioCoverage']='PENDING'
    data={'status':'PARTIAL_ASSET_COVERAGE_AWAITING_HUMAN_REVIEW','gates':gates,'sourceFingerprint':fingerprint(),'runs':runs,'focusedAssertions':focused,'traceRows':len(rows),'crossings':crossings,'maxPlayerStep':maxstep,'maxCameraStep':maxcam,'performance':perf,'preservation':preservation(),'manual':'NOT TESTED','blockers':['Wet/flooded-specific footsteps','Dedicated boss music','Dedicated ending music'],'gateScope':'Technical automated invariants, not human visual/listening acceptance'}
    save(label+'-review.json',data);return {k:data[k] for k in ('status','gates','sourceFingerprint','traceRows','manual')}
def performance(label):
    import statistics
    p=E/(label+'-focused');bench=list(csv.DictReader((s for s in (p/'journal-benchmark.tsv').read_text().splitlines() if not s.startswith('#')),delimiter='\t'))
    require(len(bench)==12 and all(int(r['reads'])==10000 for r in bench),'Benchmark rounds')
    freq=int(re.search(r'StopwatchFrequency=(\d+)',(p/'journal-benchmark.tsv').read_text())[1])
    timing={n:statistics.median(int(r['elapsedTicks'])/freq*1000 for r in bench if r['variant']==n) for n in ('cached','uncached-identical15E')}
    counters={}
    for w in range(2):
        rows=list(csv.DictReader((p/('idle-window-'+str(w)+'.tsv')).open(),delimiter='\t'));counter={}
        for n in sorted({r['counter'] for r in rows}):
            rs=[r for r in rows if r['counter']==n];require(len(rs)==120,'Counter sample window');vals=[int(r['value']) for r in rs if r['hasSample']=='True']
            counter[n]={'samples':len(vals),'unit':rs[0]['unit'],'median':statistics.median(vals) if vals else None,'max':max(vals) if vals else None}
        counters[str(w)]=counter
    return {'journal10000ReadsMedianMs':timing,'allocationAPIcalibrated':all(int(r['allocationCalibrationBytes'])>=65536 for r in bench),'counters':counters,'counterCoverage':(p/'counter-coverage.txt').read_text().splitlines(),'limitations':'Editor/harness scope; repeated idle windows not prior-build A/B. Clip memory excludes DSP/stream buffers. Unsampled/unavailable counters and all-zero rendering/animation counters are unknown cost. No Windows FPS claim.'}
def closing(label):
    import pymupdf
    review=load(E/(label+'-review.json'));require(review['sourceFingerprint']==fingerprint(),'Closing source mismatch')
    for r in review['runs'].values():result(r['label'])
    process_check();pres=preservation()
    with pymupdf.open(R/'Game-Design-Document-The-Hollow-Below.pdf') as doc:
        text=''.join(p.get_text() for p in doc);images=sum(len(p.get_images()) for p in doc);outside=[i+1 for i,p in enumerate(doc) for b in p.get_text('blocks') if b[0]<0 or b[1]<0 or b[2]>p.rect.width or b[3]>p.rect.height]
        require(len(doc)>=6 and images>=1 and len(text)>15000 and 'Phase15F' in text and 'Forgotten Promise' in text and not outside,'GDD export')
        pdf={'pages':len(doc),'images':images,'textCharacters':len(text),'outsideBlocks':outside}
    docs=[R/n for n in ('Docs/PHASE15F_FINAL_PRESENTATION_POLISH.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf','.planning/STATE.md','DEVELOPMENT_PROGRESS.md')]
    data={'status':review['status'],'gates':review['gates'],'manual':'NOT TESTED','sourceFingerprint':fingerprint(),'preservation':pres,'pdf':pdf,'successMarkerIssued':False,'hashes':{p.relative_to(R).as_posix():sha(p) for p in list(E.rglob('*'))+docs if p.is_file()}}
    save(label+'-closing-check.json',data);return {'status':data['status'],'pdf':pdf,'preservation':{k:pres[k] for k in ('baselineFiles','unchanged','uniqueGuids','deleted','externalAudioFilesUnchanged','otherExternalEntriesUnchanged')}}
if __name__=='__main__':print(json.dumps(globals()[sys.argv[1]](*sys.argv[2:]),indent=2))
