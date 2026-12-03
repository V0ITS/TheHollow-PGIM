"""Strict post-polish checks; retains baseline evidence and documents authorized deltas."""
import csv,json,math,pathlib,re,runpy,sys
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase19';V=runpy.run_path(str(R/'Docs/Evidence/Phase16/verify.py'))
sha=V['sha'];load=lambda p:json.loads(p.read_text(encoding='utf-8'))
def save(name,data):
    with (E/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2)
def rows(path):
    with path.open() as f:return list(csv.DictReader(f,delimiter='\t'))
REGIONS=['forsaken','drowned','archive','sanctum','heart','sanctum','archive','drowned','forsaken']
WINDOWS=['qa-idle-01','qa-idle-02','qa-journey-01','qa-journey-03','qa-focus-01','qa-focus-02']
def regressions():
    fp=V['fingerprint']();out={}
    for method,suffix,marker in runpy.run_path(str(R/'Docs/Evidence/Phase15F/run.py'))['SUITES']:
        label='visual-regression-03-'+suffix;d=load(E/(label+'-result.json'));log=E/(label+'.log')
        assert d['method']==method and d['marker']==marker and d['exit']==d['wrapperExit']==0
        assert d['sourceFingerprint']==d['sourceFingerprintAfter']==fp and sha(log)==d['logSHA256']
        text=log.read_text(errors='replace');assert marker in text and not re.search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED|Assertion failed|Aborting batchmode',text,re.I)
        if suffix=='integrated':
            inventory=re.findall(r'HOLLOW_PHASE19_PROP_INVENTORY_OK stage=(\d+) original=(\d+) added=(\d+)',text)
            expected=[(str(i),str(old),str(new)) for i,(old,new) in enumerate(zip([47,28,54,36,32],[8,4,20,14,12]),1)]
            assert inventory==expected,('Missing/mismatched original and Phase19 decoration inventory',inventory)
        a=E/label/'assertions.txt';checks=a.read_text().splitlines() if a.exists() else []
        prior=R/'Docs/Evidence/Phase15F'/('acceptance-01-'+suffix)/'assertions.txt'
        if prior.exists():assert checks==prior.read_text().splitlines(),suffix
        out[suffix]={'result':d,'assertions':checks,'logPassMarkers':len(re.findall(r'^(?:COMBAT_PASS:|ENEMY_PASS:|HOLLOW_14E_SCENARIO_OK|15B_TIMING )',text,re.M))}
    trace=rows(E/'visual-regression-03-journey/journey.tsv');assert len(trace)>9000
    sequence=[];previous=None;maxstep=maxcam=0
    for t in trace:
        pos=tuple(float(t[k]) for k in ('x','y','z'));cam=tuple(float(t[k]) for k in ('cameraX','cameraY','cameraZ'))
        assert all(math.isfinite(x) for x in pos+cam) and pos[1]>-10.5 and all(int(t[k])==1 for k in ('players','cameras','listeners','inputs','huds','sessions'))
        if not sequence or sequence[-1]!=t['region']:sequence.append(t['region'])
        if previous and t['epoch']==previous['epoch']:
            assert int(t['frame'])==int(previous['frame'])+1
            step=math.dist(pos,tuple(float(previous[k]) for k in ('x','y','z')));c=math.dist(cam,tuple(float(previous[k]) for k in ('cameraX','cameraY','cameraZ')));assert step<.35 and c<.4
            maxstep=max(maxstep,step);maxcam=max(maxcam,c)
        previous=t
    assert sequence==REGIONS
    save('post-regression-review.json',{'sourceFingerprint':fp,'suites':out,'traceRows':len(trace),'regionSequence':sequence,'maxPlayerStep':maxstep,'maxCameraStep':maxcam,'human':'SKIPPED BY USER — NOT TESTED'})
    print('POST-POLISH 13 SUITES PASS;',len(trace),'journey rows')
def performance():
    data={};configs=set();failedCriteria=[]
    for label in WINDOWS:
        d=load(E/(label+'-performance.json'));s=d['summary'];trace=rows(E/label/'runtime-trace.tsv');frames=rows(E/label/'frames.tsv');assert len(frames)==len(trace)==s['frames']
        configs.add(tuple(s[k] for k in ('gpu','graphicsAPI','width','height','quality')))
        gaps=[]
        for i,(f,t) in enumerate(zip(frames,trace)):
            assert int(f['frame'])==int(t['frame'])==i
            if float(f['wallMs'])>100:gaps.append({'frame':i,'wallMs':float(f['wallMs']),'segment':t['segment'],'gc0Delta':int(t['gc0'])-int(trace[i-1]['gc0']) if i else None,'neighbors':trace[max(0,i-2):i+3]})
        data[label]={'summary':s,'memory':d['memory'],'segments':{k:{a:b for a,b in v.items() if a!='counters'} for k,v in d['segments'].items()},'over100ms':gaps,'initialLoadTotalMs':sum(s['initialLoadMs'])}
        if 'focus' in label:
            ev=load(E/(label+'-focus-events.json'));events=ev['events'];assert [x['event'] for x in events]==['beforeMinimize','minimized','restored']
            assert events[1]['isIconic'] and not events[2]['isIconic'] and events[2]['foreground']
            hold=events[2]['secondsSincePopen']-events[1]['secondsSincePopen'];assert abs(hold-ev['requestedHoldSeconds'])<1
            matching=[g for g in gaps if abs(g['wallMs']/1000-hold)<1 and any(t['focused']=='False' for t in g['neighbors'])]
            if not matching:failedCriteria.append({'run':label,'criterion':'No measured focus-correlated hold gap; do not infer'})
            if not events[0]['foreground']:failedCriteria.append({'run':label,'criterion':'Player was not foreground before intervention; controlled focus baseline unestablished'})
            data[label]['intervention']=dict(ev,observedHoldSeconds=hold,matchingFrames=[g['frame'] for g in matching])
    assert len(configs)==1,'Different actual GPU/API requires separate analysis'
    save('post-performance-investigation.json',{'status':'BLOCKED' if failedCriteria else 'PASS','failedCriteria':failedCriteria,'sourceFingerprint':V['fingerprint'](),'actualConfiguration':list(next(iter(configs))),'runs':data,'historicalHitchMs':1816.26,'historicalHitchStatus':'OPEN_UNATTRIBUTED','historicalSpontaneousFocusStalls':'OPEN_UNATTRIBUTED','controlledImprovementClaim':False,'conclusion':'Controlled focus experiment is inconclusive: missing hold-sized frame gap and no initial foreground ownership. No reproduction or causal attribution claimed.' if failedCriteria else 'Owned QA window minimize/restore reproduces hold-sized focus/occlusion-correlated suspension with preserved runInBackground=0. This does not attribute historical1816.26ms or explain spontaneous focus loss. No speculative runtime fix.','limits':['Virtual-input/survival/damage/checkpoint fixtures, not normal human acceptance','Preload before sample; cache, host scheduling and power uncontrolled','Memory sampled over whole process; not long-session leakage proof','No historical profiler/ETW stacks; all outliers retained']})
    if failedCriteria:
        print('POST-POLISH PERFORMANCE INVESTIGATION BLOCKED; failed criteria retained')
        raise SystemExit(1)
    print('POST-POLISH PERFORMANCE INVESTIGATION PASS; historical causes OPEN')
def windows():
    fp=V['fingerprint']();manifest=load(E/'qa-build-manifest.json');assert manifest['sourceFingerprint']==fp
    build=R/'Builds/Phase19QA';actual={p.relative_to(build).as_posix():{'bytes':p.stat().st_size,'sha256':sha(p)} for p in build.rglob('*') if p.is_file()};assert actual==manifest['files']
    br=load(E/'qa-build-01-result.json');summary=load(E/'qa-build-summary.json');assert br['unityExit']==br['wrapperExit']==0 and br['sourceFingerprint']==br['sourceFingerprintAfter']==fp and summary['result']=='Succeeded' and summary['errors']==0
    out={}
    for label in WINDOWS:
        d=load(E/(label+'-result.json'));launch=load(E/(label+'-launch.json'));s=load(E/label/'runtime-summary.json');log=(E/label/'Player.log').read_text(errors='replace')
        assert d['playerExit']==d['wrapperExit']==0 and d['sourceFingerprint']==launch['sourceFingerprint']==fp
        assert launch['exeSHA256']==manifest['exeSHA256'] and sha(E/label/'Player.log')==d['logSHA256']
        assert s['ready'] and s['development'] and s['scenes']==6 and all(s[k]==1 for k in ('players','cameras','listeners','inputs','huds','sessions'))
        assert s['errors']==s['missingScripts']==s['unsupportedShaders']==0 and 'HOLLOW_16_RUNTIME_SMOKE_OK' in log and not re.search(r'Exception:|Crash!!!|HOLLOW_\w+FAILED',log)
        perf=load(E/(label+'-performance.json'));assert perf['summary']==s and perf['memory']['apiErrors']==0 and perf['memory']['samples']>30 and s['seconds']>=30
        if 'journey' in label:
            checks=(E/label/'journey-assertions.txt').read_text().splitlines();assert len(checks)==16
            for fragment in ('Forsaken key/gate','Drowned input','Archive memory','warden-combat','unremembered-combat','unremembered-refight','Guardian reward','Seal preview','Release preview','Seal restart','Release restart','five-region physical','lethal damage','additive Heart reload','120s post-journey'):assert any(fragment in c for c in checks),fragment
            sequence=[]
            for t in rows(E/label/'runtime-trace.tsv'):
                if not sequence or sequence[-1]!=t['region']:sequence.append(t['region'])
            assert sequence==REGIONS and perf['segments']['extended-idle']['seconds']>=119
        out[label]=d
    save('post-windows-review.json',{'sourceFingerprint':fp,'build':br,'runs':out,'manifestSHA256':sha(E/'qa-build-manifest.json'),'finalRelease':False})
    print('POST-POLISH WINDOWS VALIDATION PASS')
def preservation(label='post-preservation-review'):
    b=load(E/'baseline.json');now=V['source']();assert not set(b['source'])-set(now)
    for n,h in b['source'].items():
        if n.endswith('.unity') or n in ('Assets/_Project/Scripts/Stage/StageGate.cs','Assets/_Project/Editor/FiveRegionChecks.cs','Assets/_Project/Editor/AtmosphereChecks.cs'):continue
        assert now[n]==h,'Protected source/assets/settings changed '+n
    accepted=R/'Builds/Development';actual={p.relative_to(accepted).as_posix():{'bytes':p.stat().st_size,'sha256':sha(p)} for p in accepted.rglob('*') if p.is_file()};assert actual==b['buildManifest']['files']
    guids={}
    for p in (R/'Assets').rglob('*.meta'):
        guid=re.search(r'^guid: ([a-f0-9]{32})$',p.read_text(),re.M)[1];assert guid not in guids;guids[guid]=p.relative_to(R).as_posix()
    historical=load(R/'Docs/Evidence/Phase18/acceptance-closing-check.json');assert sha(R/'Docs/Evidence/Phase18/acceptance-closing-check.json')==b['stageAClosingSHA256']
    original=runpy.run_path(str(E/'verify.py'));shared=original['SHARED']
    for n,h in historical['hashes'].items():
        if n not in shared:assert sha(R/n)==h,'Historical evidence changed '+n
    external=load(R/'Docs/Evidence/Phase16/baseline.json')['external'];extra=load(R/'Docs/Evidence/Phase17/external-inventory-review.json')['reviewedAdditions'];v=V
    while 'external' not in v:v=v['V']
    assert v['external']()==dict(external,**extra),'External audio changed'
    entries=load(R/'Docs/Evidence/Phase14/external-baseline.json')+load(R/'Docs/Evidence/Phase15A/external-assets.json')
    for x in entries:assert sha(pathlib.Path(x['path']))==x['sha256'],'External source asset changed '+x['path']
    assert sha(R/'Game-Design-Document-Template.pdf')==b['files']['Game-Design-Document-Template.pdf']['sha256']
    save(label+'.json',{'sourceFingerprint':V['fingerprint'](),'baselineSourceFiles':len(b['source']),'uniqueGuids':len(guids),'originalGuidIdentitiesUnchanged':True,'acceptedBuildPayloads':len(actual),'acceptedBuildBytes':sum(x['bytes'] for x in actual.values()),'historicalClosingUnchanged':True,'externalAudioEntries':len(external),'reviewedExternalAdditions':len(extra),'otherExternalEntries':len(entries),'templateUnchanged':True})
    print('PRESERVATION PASS; original assets/GUIDs/build/external sources intact')
def closing():
    V['process_check']();fp=V['fingerprint']()
    baseline=load(E/'baseline.json');historical=load(R/'Docs/Evidence/Phase18/acceptance-closing-check.json')
    assert sha(R/'Docs/Evidence/Phase18/acceptance-closing-check.json')==baseline['stageAClosingSHA256']
    assert len(historical['gates'])==10 and all(value=='PASS' for value in historical['gates'].values())
    current=V['source']()
    authorities=[n for n in baseline['source'] if n.startswith('Assets/_Project/Scripts/') and n.endswith('.cs') and n!='Assets/_Project/Scripts/Stage/StageGate.cs']
    protected=[n for n in baseline['source'] if n.endswith(('.meta','.prefab','.asset','.inputactions','.fbx','.ogg')) or n.startswith(('Packages/','ProjectSettings/'))]
    for n in set(authorities+protected):assert current[n]==baseline['source'][n],'Protected authority drift '+n
    for name in ('post-regression-review','post-performance-investigation','post-windows-review','post-preservation-final','visual-source-final'):
        d=load(E/(name+'.json'));assert d['sourceFingerprint']==fp,'Stale review '+name
    assert len(load(E/'post-regression-review.json')['suites'])==13
    # Re-read actual suite outputs; a matching source fingerprint alone cannot
    # establish that the saved review still describes the current evidence.
    for suffix,record in load(E/'post-regression-review.json')['suites'].items():
        label='visual-regression-03-'+suffix;result=load(E/(label+'-result.json'));log=E/(label+'.log')
        assert result==record['result'] and result['exit']==result['wrapperExit']==0 and sha(log)==result['logSHA256']
        if suffix=='integrated':
            expected=[(str(i),str(old),str(new)) for i,(old,new) in enumerate(zip([47,28,54,36,32],[8,4,20,14,12]),1)]
            assert re.findall(r'HOLLOW_PHASE19_PROP_INVENTORY_OK stage=(\d+) original=(\d+) added=(\d+)',log.read_text(errors='replace'))==expected
    for label,record in load(E/'post-windows-review.json')['runs'].items():
        assert label in WINDOWS and load(E/(label+'-result.json'))==record
        assert sha(E/label/'Player.log')==record['logSHA256']
        assert load(E/label/'runtime-summary.json')==load(E/'post-performance-investigation.json')['runs'][label]['summary']
    assert set(load(E/'post-windows-review.json')['runs'])==set(WINDOWS)
    latest=sorted(E.glob('visual-check-*-result.json'))[-1];visual=load(latest)
    assert visual['exit']==visual['wrapperExit']==0 and visual['sourceFingerprint']==visual['sourceFingerprintAfter']==fp
    visualLog=E/(latest.name.removesuffix('-result.json')+'.log')
    assert sha(visualLog)==visual['logSHA256'] and visual['marker'] in visualLog.read_text(errors='replace')
    review=load(E/'post-image-review-final.json');assert review['sourceFingerprint']==fp and review['technicalReview']=='PASS' and review['humanAcceptance']=='SKIPPED BY USER — NOT TESTED'
    assert review['captureSet']==latest.name.removesuffix('-result.json') and len(review['hashes'])==33
    for n,h in review['hashes'].items():assert sha(R/n)==h
    for name in ('audio-audit','release-configuration-audit','weapon-access-audit'):
        audit=load(E/(name+'.json'))
        for n,h in audit['sourceHashes'].items():assert sha(R/n)==h,'Audit stale '+n
    audio=load(E/'audio-audit.json');assert audio['candidateCount']==39 and len(audio['importedClips'])==18
    for x in audio['candidates']:assert sha(pathlib.Path('D:/THEHOLLOWaudio')/x['path'])==x['sha256'] and x['decodeExit']==0
    for x in audio['importedClips']:assert sha(R/x['path'])==x['sha256'] and sha(R/(x['path']+'.meta'))==x['importerSHA256'] and x['decodeExit']==0
    for n,h in audio['licenseEvidence'].items():assert sha(R/n)==h
    weapons=load(E/'weapon-access-audit.json');assert not weapons['implementedProgressionChanges'] and all(not weapons['items'][n]['serializedConsumerReferences'] for n in ('Greatsword','BattleAxe'))
    original=runpy.run_path(str(E/'verify.py'));pdf=original['P18']['pdfcheck'](R/'Game-Design-Document-The-Hollow-Below.pdf',6,['Phase19','GDD belum final','SKIPPED BY USER'],True)
    docs=['Docs/PHASE19_FINAL_TECHNICAL_POLISH.md','Docs/PHASE18_HUMAN_PLAYTEST_RESULTS.md','.planning/STATE.md','DEVELOPMENT_PROGRESS.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf']
    for n in docs[:5]:assert 'SKIPPED BY USER' in (R/n).read_text(encoding='utf-8')
    gates={n:'PASS' for n in ('baselineVerification','runtimeStability','performanceInvestigation','audioTechnicalAudit','gameplayPreservation','weaponAccessibilityAudit','windowsReleaseConfigurationAudit','automatedRegression','documentation','preservationVerification')}
    unresolved=[]
    for timeoutPath in sorted(E.glob('qa-*-timeout.json')):
        label=timeoutPath.name.removesuffix('-timeout.json');investigation=E/(label+'-investigation.json')
        issue=load(investigation) if investigation.exists() else {'status':'OPEN_UNREVIEWED'}
        for n,h in issue.get('hashes',{}).items():assert sha(R/n)==h,'Changed failed-run evidence '+n
        # A successful retry is not evidence of the failed attempt's cause or resolution.
        if issue['status']!='RESOLVED_VERIFIED':unresolved.append({'run':label,'status':issue['status'],'timeout':load(timeoutPath)})
        else:
            assert issue.get('resolutionEvidence') and issue.get('hashes'),'Resolution requires pinned evidence'
    if unresolved:gates['runtimeStability']='BLOCKED'
    performanceReview=load(E/'post-performance-investigation.json')
    if performanceReview.get('status')!='PASS':gates['performanceInvestigation']='BLOCKED'
    blocked=any(value!='PASS' for value in gates.values())
    paths=[p for p in E.rglob('*') if p.is_file() and '__pycache__' not in p.parts and p.name!='acceptance-closing-check.json']+[R/n for n in docs]
    save('acceptance-closing-check.json',{'status':'PHASE19_TECHNICAL_BLOCKED' if blocked else 'PHASE19_TECHNICAL_PASS_HUMAN_SKIPPED_RELEASE_NOT_AUTHORIZED','sourceFingerprint':fp,'gates':gates,'unchangedGameplayAuthoritySources':len(authorities),'unchangedProtectedAssetsMetaSettings':len(protected),'unresolvedRuntimeAttempts':unresolved,'performanceFailedCriteria':performanceReview.get('failedCriteria',[]),'visualCheck':visual,'pdf':pdf,'acceptedBuildPreserved':True,'qaDevelopmentBuild':'Builds/Phase19QA','historicalHitchStatus':'OPEN_UNATTRIBUTED','audioCoverage':'PARTIAL;wet/boss/ending PENDING','human':'SKIPPED BY USER — NOT TESTED','expo':'UNVERIFIED','releaseBuilt':False,'phase20Started':False,'hashes':{p.relative_to(R).as_posix():sha(p) for p in paths}})
    if blocked:
        print('PHASE19 TECHNICAL ACCEPTANCE BLOCKED: unresolved runtime/performance evidence retained')
        raise SystemExit(1)
    print('HOLLOW_PHASE19_FINAL_TECHNICAL_POLISH_OK')
if __name__=='__main__':globals()[sys.argv[1]](*sys.argv[2:])
