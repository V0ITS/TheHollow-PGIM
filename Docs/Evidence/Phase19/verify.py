"""Phase19 audit/observation aggregation and strict evidence-preserving closure."""
import csv,json,math,pathlib,re,runpy,sys
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase19'
P18=runpy.run_path(str(R/'Docs/Evidence/Phase18/verify.py'));V=P18['V']['V']
sha=V['sha'];load=V['load'];require=V['require'];fingerprint=V['fingerprint'];save=runpy.run_path(str(E/'run.py'))['save']
WINDOWS=('idle-01','idle-02','journey-01','journey-02','focus-01','focus-02')
REGIONS=['forsaken','drowned','archive','sanctum','heart','sanctum','archive','drowned','forsaken']
SHARED=P18['SHARED']|{'Docs/PHASE18_HUMAN_PLAYTEST_RESULTS.md'}
DOCS=SHARED|{'Docs/PHASE19_FINAL_TECHNICAL_POLISH.md'}
def rows(path):
    with path.open() as f:return list(csv.DictReader(f,delimiter='\t'))
def performance():
    data={};inputs=[]
    for n in WINDOWS:
        perf=load(E/(n+'-performance.json'));s=perf['summary'];trace=rows(E/n/'runtime-trace.tsv');frames=rows(E/n/'frames.tsv');gaps=[]
        require(len(trace)==len(frames)==s['frames'],'Trace/frame count')
        for i,(f,t) in enumerate(zip(frames,trace)):
            require(int(f['frame'])==int(t['frame'])==i,'Frame identity')
            if float(f['wallMs'])>100:
                gaps.append({'frame':i,'wallMs':float(f['wallMs']),'segment':t['segment'],'gc0Delta':int(t['gc0'])-int(trace[i-1]['gc0']) if i else None,'frameCounters':f,'neighbors':trace[max(0,i-2):i+3]})
        uninterrupted=[float(f['wallMs']) for i,f in enumerate(frames) if i and trace[i]['focused']==trace[i-1]['focused']=='True']
        # This descriptive subset is not used instead of the complete measured series.
        stats=P18['V']['stats']
        data[n]={'summary':s,'result':load(E/(n+'-result.json')),'memory':perf['memory'],'segments':{k:{a:b for a,b in v.items() if a!='counters'} for k,v in perf['segments'].items()},'over100ms':gaps,'adjacentFocusedSamples':stats(uninterrupted),'unfocusedSampleCount':sum(t['focused']!='True' for t in trace),'initialLoadTotalMs':sum(s['initialLoadMs'])}
        if n.startswith('focus'):
            ev=load(E/(n+'-focus-events.json'));events=ev['events'];require([x['event'] for x in events]==['beforeMinimize','minimized','restored'],'Focus control failed')
            require(events[1]['isIconic'] and not events[2]['isIconic'] and events[2]['foreground'],'Minimize/restore not achieved')
            hold=events[2]['secondsSincePopen']-events[1]['secondsSincePopen'];require(abs(hold-ev['requestedHoldSeconds'])<1,'Hold duration mismatch')
            matching=[g for g in gaps if abs(g['wallMs']/1000-hold)<1 and any(t['focused']=='False' for t in g['neighbors'])]
            require(matching,'No focus-correlated hold-sized gap; inspect experiment, do not infer')
            data[n]['intervention']=dict(ev,observedHoldSeconds=hold,holdSizedFocusCorrelatedFrames=[g['frame'] for g in matching])
            inputs.append(E/(n+'-focus-events.json'))
        inputs += [E/(n+k) for k in ('-performance.json','-result.json','-launch.json','-process-memory.json')]+[E/n/k for k in ('runtime-summary.json','runtime-trace.tsv','frames.tsv','Player.log')]
    configs={tuple(d['summary'][k] for k in ('gpu','graphicsAPI','width','height','quality')) for d in data.values()}
    require(len(configs)==1,'Actual benchmark configuration mismatch')
    historical=['Docs/Evidence/Phase16/smoke-01-stutter-review.json','Docs/Evidence/Phase17/journey-02-timeout-investigation.json','Docs/Evidence/Phase18/performance-review.json','ProjectSettings/ProjectSettings.asset','ProjectSettings/AudioManager.asset','Assets/_Project/Scripts/World/DevelopmentBuildProbe.cs']
    inputs += [R/n for n in historical]
    save('performance-investigation.json',{'sourceFingerprint':fingerprint(),'actualConfiguration':list(next(iter(configs))),'sameActualGPUAPI':True,'runs':data,'historicalHitchMs':1816.26,'historicalHitchStatus':'OPEN_UNATTRIBUTED','historicalSpontaneousFocusStalls':'OPEN_UNATTRIBUTED','controlledImprovementClaim':False,'conclusion':'Owned-window minimize/restore reproduces hold-sized focus-correlated suspension intervals with current runInBackground=0. Intervention changes focus AND occlusion. This explains how wall gaps can arise; it does not identify the original1816ms hitch or why historical windows lost focus. No runtime fix justified.','limits':['Startup/preload separate from postwarmup frame window','Cache/power/host scheduling not isolated; early audio audit overlapped initial batch','Adjacent-focused subset is descriptive; complete outliers retained','No deep profiler timeline or OS ETW stack for historical hitch','Fixture journeys, not normal human progression or balance','Memory peaks cover entire process, not precisely frame window; not a long-session leak conclusion'],'hashes':{p.relative_to(R).as_posix():sha(p) for p in inputs}})
    print('PHASE19 PERFORMANCE INVESTIGATION PASS; historical causes remain OPEN')
def regressions():
    suites=runpy.run_path(str(R/'Docs/Evidence/Phase15F/run.py'))['SUITES'];fp=fingerprint();out={}
    for method,n,marker in suites:
        label='acceptance-01-'+n;r=load(E/(label+'-result.json'));log=(E/(label+'.log')).read_text(errors='replace');launch=load(E/(label+'-launch.json'))
        require(r['method']==launch['method']==method and r['marker']==marker and marker in log,'Suite identity '+n)
        require(r['exit']==r['wrapperExit']==0 and r['sourceFingerprint']==r['sourceFingerprintAfter']==launch['sourceFingerprint']==fp,'Suite exits/source '+n)
        require(sha(E/(label+'.log'))==r['logSHA256'] and not re.search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED|Assertion failed|Aborting batchmode',log,re.I),'Suite log '+n)
        a=E/label/'assertions.txt';checks=a.read_text().splitlines() if a.exists() else []
        prior=R/'Docs/Evidence/Phase15F'/label/'assertions.txt'
        if prior.exists():require(a.read_text()==prior.read_text(),'Scenario drift '+n)
        out[n]={'result':r,'assertions':checks,'logPassMarkers':len(re.findall(r'^(?:COMBAT_PASS:|ENEMY_PASS:|HOLLOW_14E_SCENARIO_OK|15B_TIMING )',log,re.M))}
        for filename in ('timings.tsv','journey.tsv'):
            if (E/label/filename).exists():out[n][filename+'Rows']=len(rows(E/label/filename))
    trace=rows(E/'acceptance-01-journey/journey.tsv');require(len(trace)>9000,'Editor journey incomplete');regions=[];previous=None;maxstep=maxcam=0
    for t in trace:
        pos=tuple(float(t[k]) for k in ('x','y','z'));cam=tuple(float(t[k]) for k in ('cameraX','cameraY','cameraZ'))
        require(all(math.isfinite(x) for x in pos+cam) and pos[1]>-10.5,'Journey coordinates')
        require(all(int(t[k])==1 for k in ('players','cameras','listeners','inputs','huds','sessions')),'Journey ownership')
        if not regions or regions[-1]!=t['region']:regions.append(t['region'])
        if previous and t['epoch']==previous['epoch']:
            require(int(t['frame'])==int(previous['frame'])+1,'Journey skipped frame')
            step=math.dist(pos,tuple(float(previous[k]) for k in ('x','y','z')));camstep=math.dist(cam,tuple(float(previous[k]) for k in ('cameraX','cameraY','cameraZ')))
            require(step<.35 and camstep<.4,'Journey discontinuity');maxstep=max(maxstep,step);maxcam=max(maxcam,camstep)
        previous=t
    require(regions==REGIONS,'Editor route')
    p15=runpy.run_path(str(R/'Docs/Evidence/Phase15F/verify.py'));p15['performance'].__globals__['E']=E;editorPerf=p15['performance']('acceptance-01')
    save('regression-review.json',{'sourceFingerprint':fp,'suites':out,'traceRows':len(trace),'regionSequence':regions,'maxPlayerStep':maxstep,'maxCameraStep':maxcam,'editorPresentationPerformance':editorPerf,'human':'SKIPPED BY USER — NOT TESTED'})
    print('PHASE19 REGRESSION PASS:13Unity/wrapper0/0;',len(trace),'continuous journey rows')
def preservation():
    b=load(E/'baseline.json');now=V['inventory']();old=b['files'];require(not set(old)-set(now),'Baseline deletion')
    changed=[n for n in old if old[n]['sha256']!=now[n]['sha256']];require(set(changed)<=SHARED,'Unexpected modifications '+repr(set(changed)-SHARED))
    added=set(now)-set(old);require(all(n.startswith('Docs/Evidence/Phase19/') or n=='Docs/PHASE19_FINAL_TECHNICAL_POLISH.md' for n in added),'Unexpected additions '+repr(added))
    require(V['source']()==b['source'],'Source drift')
    guids=[re.search(r'^guid: ([a-f0-9]{32})$',p.read_text(),re.M)[1] for p in (R/'Assets').rglob('*.meta')];require(len(guids)==len(set(guids))==640,'GUID drift')
    external=load(R/'Docs/Evidence/Phase16/baseline.json')['external'];extra=load(R/'Docs/Evidence/Phase17/external-inventory-review.json')['reviewedAdditions']
    # Locate the existing external inventory function without depending on nesting depth.
    v=V
    while 'external' not in v:v=v['V']
    require(v['external']()==dict(external,**extra),'External audio changed')
    entries=load(R/'Docs/Evidence/Phase14/external-baseline.json')+load(R/'Docs/Evidence/Phase15A/external-assets.json')
    for x in entries:require(sha(pathlib.Path(x['path']))==x['sha256'],'External asset changed '+x['path'])
    require(sha(R/'Game-Design-Document-Template.pdf')==old['Game-Design-Document-Template.pdf']['sha256'],'Original template changed')
    return {'baselineFiles':len(old),'changed':changed,'added':sorted(added),'deleted':[],'sourceFilesIdentical':len(b['source']),'uniqueGuids':len(guids),'externalAudioEntriesUnchanged':len(external),'reviewedExternalAdditionsUnchanged':extra,'otherExternalEntriesUnchanged':len(entries),'originalTemplateUnchanged':True,'gameplayDesignChanged':False}
def closing():
    V['process_check']();b=load(E/'baseline.json');fp=fingerprint();require(fp==b['sourceFingerprint'],'Source fingerprint')
    prior=R/'Docs/Evidence/Phase18/acceptance-closing-check.json';require(sha(prior)==b['stageAClosingSHA256'],'Stage A closure drift');c=load(prior)
    require(len(c['gates'])==10 and all(v=='PASS' for v in c['gates'].values()),'Baseline gates')
    for n,h in c['hashes'].items():
        if n not in SHARED:require(sha(R/n)==h,'Historical evidence changed '+n)
    root=R/'Builds/Development';actual={p.relative_to(root).as_posix():{'bytes':p.stat().st_size,'sha256':sha(p)} for p in root.rglob('*') if p.is_file()};require(actual==b['buildManifest']['files'] and len(actual)==315,'Accepted build changed')
    runs={}
    for n in WINDOWS:
        result=load(E/(n+'-result.json'));launch=load(E/(n+'-launch.json'));s=load(E/n/'runtime-summary.json');log=(E/n/'Player.log').read_text(errors='replace')
        require(result['playerExit']==result['wrapperExit']==0 and result['sourceFingerprint']==launch['sourceFingerprint']==fp and sha(E/n/'Player.log')==result['logSHA256'],'Player exits/provenance '+n)
        require(launch['exeSHA256']==sha(root/'TheHollowBelow_Development.exe'),'Player executable '+n)
        require(s['ready'] and s['development'] and s['scenes']==6 and all(s[k]==1 for k in ('players','cameras','listeners','inputs','huds','sessions')),'Runtime ownership '+n)
        require(s['errors']==s['missingScripts']==s['unsupportedShaders']==0 and 'HOLLOW_16_RUNTIME_SMOKE_OK' in log and not re.search(r'Exception:|Crash!!!|HOLLOW_\w+FAILED',log),'Runtime fault '+n)
        perf=load(E/(n+'-performance.json'));require(perf['summary']==s and perf['memory']['apiErrors']==0 and perf['memory']['samples']>30,'Performance evidence '+n)
        require(len(rows(E/n/'frames.tsv'))==len(rows(E/n/'runtime-trace.tsv'))==s['frames'] and s['seconds']>=30,'Incomplete sample '+n)
        if n.startswith('journey'):
            checks=(E/n/'journey-assertions.txt').read_text().splitlines();require(len(checks)==16,'Windows journey check count')
            for fragment in ('Forsaken key/gate','Drowned input','Archive memory','warden-combat','unremembered-combat','unremembered-refight','Guardian reward','Seal preview','Release preview','Seal restart','Release restart','five-region physical','lethal damage','additive Heart reload','120s post-journey'):
                require(any(fragment in x for x in checks),'Missing Windows journey check '+fragment)
            regions=[]
            for t in rows(E/n/'runtime-trace.tsv'):
                if not regions or regions[-1]!=t['region']:regions.append(t['region'])
            require(regions==REGIONS and perf['segments']['extended-idle']['seconds']>=119,'Windows traversal/soak')
        runs[n]=result
    regression=load(E/'regression-review.json');require(regression['sourceFingerprint']==fp and len(regression['suites'])==13,'Fresh regression review')
    for n,d in regression['suites'].items():
        r=load(E/('acceptance-01-'+n+'-result.json'));require(r==d['result'] and sha(E/('acceptance-01-'+n+'.log'))==r['logSHA256'],'Regression review stale')
    perf=load(E/'performance-investigation.json');require(perf['sourceFingerprint']==fp and perf['historicalHitchStatus']=='OPEN_UNATTRIBUTED' and perf['sameActualGPUAPI'] and not perf['controlledImprovementClaim'],'Investigation scope')
    for n,h in perf['hashes'].items():require(sha(R/n)==h,'Performance input changed')
    for name in ('audio-audit','release-configuration-audit','weapon-access-audit'):
        a=load(E/(name+'.json'))
        for n,h in a['sourceHashes'].items():require(sha(R/n)==h,'Audit stale '+n)
    audio=load(E/'audio-audit.json');require(audio['candidateCount']==39 and len(audio['importedClips'])==18 and audio['downloads']==audio['imports']==0,'Audio audit scope')
    for x in audio['candidates']:require(sha(pathlib.Path('D:/THEHOLLOWaudio')/x['path'])==x['sha256'] and x['decodeExit']==0,'Candidate audit')
    for x in audio['importedClips']:require(sha(R/x['path'])==x['sha256'] and sha(R/(x['path']+'.meta'))==x['importerSHA256'] and x['decodeExit']==0,'Clip audit')
    for n,h in audio['licenseEvidence'].items():require(sha(R/n)==h,'Audio license drift')
    weapons=load(E/'weapon-access-audit.json');require(not weapons['implementedProgressionChanges'] and all(not weapons['items'][n]['serializedConsumerReferences'] for n in ('Greatsword','BattleAxe')),'Weapon scope')
    for n in DOCS:require((R/n).is_file(),'Missing doc '+n)
    for n in ('Docs/PHASE19_FINAL_TECHNICAL_POLISH.md','Docs/PHASE18_HUMAN_PLAYTEST_RESULTS.md','.planning/STATE.md','DEVELOPMENT_PROGRESS.md'):
        require('SKIPPED BY USER — NOT TESTED' in (R/n).read_text(encoding='utf-8'),'Human scope missing '+n)
    report=(R/'Docs/PHASE19_FINAL_TECHNICAL_POLISH.md').read_text(encoding='utf-8');require('10/10' in report and '1816.26' in report and 'PENDING' in report and 'UNVERIFIED' in report,'Report scope')
    pdf=P18['pdfcheck'](R/'Game-Design-Document-The-Hollow-Below.pdf',6,['Phase19','GDD belum final','SKIPPED BY USER'],True)
    pres=preservation();gates={n:'PASS' for n in ('baselineVerification','runtimeStability','performanceInvestigation','audioTechnicalAudit','gameplayPreservation','weaponAccessibilityAudit','windowsReleaseConfigurationAudit','automatedRegression','documentation','preservationVerification')}
    paths=[p for p in E.rglob('*') if p.is_file() and p.name!='acceptance-closing-check.json']+[R/n for n in DOCS]
    result={'status':'PHASE19_TECHNICAL_PASS_HUMAN_SKIPPED_RELEASE_NOT_AUTHORIZED','gates':gates,'sourceFingerprint':fp,'exeSHA256':sha(root/'TheHollowBelow_Development.exe'),'buildPayloadCount':len(actual),'buildPayloadBytes':sum(x['bytes'] for x in actual.values()),'windowsRuns':runs,'unitySuites':regression['suites'],'preservation':pres,'pdf':pdf,'historicalHitchStatus':'OPEN_UNATTRIBUTED','audioCoverage':'PARTIAL;wet/boss/ending PENDING','weaponAccess':'18-ACCESS-01 OPEN;approval required','human':'SKIPPED BY USER — NOT TESTED','expo':'UNVERIFIED','releaseBuilt':False,'phase20Started':False,'hashes':{p.relative_to(R).as_posix():sha(p) for p in paths}}
    save('acceptance-closing-check.json',result);print(json.dumps({k:result[k] for k in ('status','gates','sourceFingerprint','pdf','human','expo')},indent=2));print('HOLLOW_PHASE19_FINAL_TECHNICAL_POLISH_OK')
if __name__=='__main__':globals()[sys.argv[1]]()
