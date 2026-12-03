"""Phase17 provenance, actual-player segmented performance and closure checks."""
import csv,json,pathlib,runpy,statistics,sys,re
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase17'
V=runpy.run_path(str(R/'Docs/Evidence/Phase16/verify.py'));sha=V['sha'];load=V['load'];require=V['require'];fingerprint=V['fingerprint']
def save(name,data):
    with (E/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2)
def stats(values):
    a=sorted(values);return {'count':len(a),'median':statistics.median(a),'p95':a[int(len(a)*.95)],'p99':a[int(len(a)*.99)],'max':max(a)}
def performance(label):
    p=E/label;s=load(p/'runtime-summary.json');rows=list(csv.DictReader((p/'frames.tsv').open(),delimiter='\t'));require(len(rows)==s['frames'],'Frame count')
    trace=list(csv.DictReader((p/'runtime-trace.tsv').open(),delimiter='\t')) if (p/'runtime-trace.tsv').exists() else []
    if trace:require(len(trace)==len(rows),'Trace count')
    groups={}
    for i,row in enumerate(rows):groups.setdefault(trace[i]['segment'] if trace else 'startup-idle',[]).append(i)
    segments={}
    for segment,indices in groups.items():
        values=[float(rows[i]['wallMs']) for i in indices];d=stats(values);d.update(seconds=sum(values)/1000,averageFPS=len(values)/(sum(values)/1000),over33ms=sum(x>1000/30 for x in values),over100ms=sum(x>100 for x in values))
        if trace:d.update(peakAudioVoices=max(int(trace[i]['voices']) for i in indices),gc0Delta=int(trace[indices[-1]]['gc0'])-int(trace[indices[0]]['gc0']),unfocusedFrames=sum(trace[i]['focused']!='True' for i in indices))
        d['counters']={name:stats([int(rows[i][name]) for i in indices if rows[i][name]!='NA']) for name in rows[0] if name not in ('frame','wallMs') and any(rows[i][name]!='NA' for i in indices)}
        segments[segment]=d
    counters={name:stats([int(r[name]) for r in rows if r[name]!='NA']) for name in rows[0] if name not in ('frame','wallMs') and any(r[name]!='NA' for r in rows)}
    memory=load(E/(label+'-process-memory.json'));valid=[s for s in memory['samples'] if 'workingSetBytes' in s];require(valid and all(s['workingSetBytes']>0 for s in valid),'External memory unavailable')
    outliers=[]
    for i in sorted(range(len(rows)),key=lambda i:float(rows[i]['wallMs']),reverse=True)[:10]:outliers.append({'frame':i,'frameCounters':rows[i],'trace':trace[i] if trace else None,'gc0ChangedFromPrior':int(trace[i]['gc0'])-int(trace[i-1]['gc0']) if trace and i else None})
    data={'summary':s,'segments':segments,'counters':counters,'memory':{'samples':len(valid),'apiErrors':len(memory['samples'])-len(valid),'peakWorkingSetBytes':max(x['workingSetBytes'] for x in valid),'peakPrivateCommitBytes':max(x['privateCommitBytes'] for x in valid),'first':valid[0],'last':valid[-1]},'outliers':outliers,'scope':'Actual rendered Windows wall frames; probe overhead. Virtual-input survival/snapshot/damage fixture if journey. External memory whole process lifetime; zero/unavailable counters unknown. No human acceptance.'}
    save(label+'-performance.json',data);print(json.dumps({'summary':s,'segments':{k:{n:x for n,x in d.items() if n!='counters'} for k,d in segments.items()},'memory':data['memory']},indent=2));return data
def preservation():
    V['process_check']();b=load(E/'baseline.json');now=V['inventory']();old=b['files'];require(not set(old)-set(now),'Deleted baseline files')
    allowed={'Docs/Evidence/Phase17/run.py','Docs/Evidence/Phase16/run.py','Assets/_Project/Scripts/World/DevelopmentBuildProbe.cs','Assembly-CSharp.csproj','Assembly-CSharp-Editor.csproj','Docs/PHASE16_QA_ISSUES.md','Docs/PHASE16_MANUAL_PLAYTEST_CHECKLIST.md','DEVELOPMENT_PROGRESS.md','.planning/STATE.md','Docs/GAME_DESIGN_DOCUMENT.md','Game-Design-Document-The-Hollow-Below.pdf','Docs/GDD_FLOWCHART.png'}
    changed=[n for n in old if old[n]['sha256']!=now[n]['sha256']];require(set(changed)<=allowed,'Unexpected modified '+str(set(changed)-allowed))
    for n,h in b['source'].items():
        if n!='Assets/_Project/Scripts/World/DevelopmentBuildProbe.cs':require(sha(R/n)==h,'Gameplay/assets/settings drift '+n)
    additions=set(now)-set(old);require(all(n.startswith('Docs/Evidence/Phase17/') or n in ('Docs/PHASE17_GAMEPLAY_QA_STABILITY.md','Assets/_Project/Scripts/World/DevelopmentBuildProbe.Journey.cs','Assets/_Project/Scripts/World/DevelopmentBuildProbe.Journey.cs.meta') for n in additions),'Unexpected additions')
    guids=[]
    for p in (R/'Assets').rglob('*.meta'):guids.append(re.search(r'^guid: ([a-f0-9]{32})$',p.read_text(),re.M)[1])
    require(len(guids)==len(set(guids)),'Duplicate GUID')
    external=load(R/'Docs/Evidence/Phase16/baseline.json')['external'];currentExternal=V['V']['V']['V']['V']['external']()
    require(all(currentExternal.get(n)==x for n,x in external.items()),'Baseline external audio modified/deleted')
    externalAdditions={n:x for n,x in currentExternal.items() if n not in external}
    review=load(E/'external-inventory-review.json');require(externalAdditions==review['reviewedAdditions'],'Unreviewed external additions')
    entries=load(R/'Docs/Evidence/Phase14/external-baseline.json')+load(R/'Docs/Evidence/Phase15A/external-assets.json')
    for x in entries:require(sha(pathlib.Path(x['path']))==x['sha256'],'External asset drift')
    return {'baselineFiles':len(old),'unchanged':len(old)-len(changed),'changed':changed,'added':sorted(additions),'deleted':[],'sourceFilesIdentical':len(b['source'])-1,'uniqueGuids':len(guids),'externalAudioEntries':len(external),'reviewedExternalAdditions':externalAdditions,'otherExternalEntries':len(entries),'gameplayDesignChanged':False}
def regressions(label):
    runs={};fp=fingerprint()
    for suffix in ('five-region','lifecycle','journey','attack-parry','polish','combat-audio','combat','enemy-parry'):
        name=label+'-'+suffix;r=load(E/(name+'-result.json'));text=(E/(name+'.log')).read_text(errors='replace');require(r['exit']==r['wrapperExit']==0 and r['sourceFingerprint']==r['sourceFingerprintAfter']==fp,'Regression status '+suffix)
        require(sha(E/(name+'.log'))==r['logSHA256'] and r['marker'] in text,'Regression log '+suffix)
        assertions=E/name/'assertions.txt';d={'result':r,'namedScenarioLines':assertions.read_text().splitlines() if assertions.exists() else [],'logPassMarkers':len(re.findall(r'^(?:COMBAT_PASS:|ENEMY_PASS:|HOLLOW_14E_SCENARIO_OK|15B_TIMING )',text,re.M))}
        timings=E/name/'timings.tsv'
        if timings.exists():d['timingRows']=len(list(csv.DictReader(timings.open(),delimiter='\t')))
        journey=E/name/'journey.tsv'
        if journey.exists():d['journeyTraceRows']=len(list(csv.DictReader(journey.open(),delimiter='\t')))
        runs[suffix]=d
    save(label+'-regression-review.json',runs);print(json.dumps({k:{'unity':v['result']['exit'],'wrapper':v['result']['wrapperExit'],'scenarioLines':len(v['namedScenarioLines']),'logPassMarkers':v['logPassMarkers'],'timingRows':v.get('timingRows'),'journeyTraceRows':v.get('journeyTraceRows')} for k,v in runs.items()},indent=2))
def closing(build,journey,regress,idle):
    import pymupdf
    V['process_check']();fp=fingerprint();baseline=load(E/'baseline.json')
    require(sha(R/'Docs/Evidence/Phase16/acceptance-closing-check.json')==baseline['closingHash'],'Historical closing modified')
    manifest=load(E/(build+'-output-manifest.json'));require(manifest['sourceFingerprint']==fp,'Stale build manifest')
    for n,x in manifest['files'].items():require(sha(R/'Builds/Development'/n)==x['sha256'],'Build payload drift '+n)
    br=load(E/(build+'-result.json'));report=load(E/(build+'-build.json'));require(br['unityExit']==br['wrapperExit']==0 and br['sourceFingerprint']==br['sourceFingerprintAfter']==fp and report['result']=='Succeeded' and report['errors']==0,'Build failed/stale')
    audit=load(E/(build+'-audit.json'));require(audit['backend']=='Mono2x' and audit['development'] and len(audit['scenes'])==6 and audit['platformSupported'],'Build configuration')
    runs={}
    for label in (journey,idle):
        result=load(E/(label+'-result.json'));launch=load(E/(label+'-launch.json'));s=load(E/label/'runtime-summary.json');log=(E/label/'Player.log').read_text(errors='replace')
        require(result['playerExit']==result['wrapperExit']==0 and result['sourceFingerprint']==fp and sha(E/label/'Player.log')==result['logSHA256'],'Player result '+label)
        require(launch['exeSHA256']==sha(R/'Builds/Development/TheHollowBelow_Development.exe') and launch['sourceFingerprint']==fp,'Player binary provenance')
        require(s['ready'] and s['development'] and s['scenes']==6 and all(s[k]==1 for k in ('players','cameras','listeners','inputs','huds','sessions')) and s['errors']==s['missingScripts']==s['unsupportedShaders']==0,'Runtime owners/assets/errors')
        require('HOLLOW_16_RUNTIME_SMOKE_OK' in log and not re.search(r'Exception:|Crash!!!|HOLLOW_\w+FAILED',log),'Runtime log')
        require(load(E/(label+'-performance.json'))['summary']==s,'Performance report consistency')
        runs[label]=result
    checks=(E/journey/'journey-assertions.txt').read_text().splitlines()
    required=['Forsaken key/gate','Drowned input','Archive memory','warden-combat','unremembered-combat','unremembered-refight','Guardian reward','Seal preview','Release preview','Seal restart','Release restart','five-region physical','lethal damage','additive Heart reload','120s post-journey']
    for fragment in required:require(any(fragment in x for x in checks),'Missing journey check '+fragment)
    trace=list(csv.DictReader((E/journey/'runtime-trace.tsv').open(),delimiter='\t'));regions=[]
    for row in trace:
        if not regions or regions[-1]!=row['region']:regions.append(row['region'])
    require(regions==['forsaken','drowned','archive','sanctum','heart','sanctum','archive','drowned','forsaken'],'Journey region sequence '+str(regions))
    perf=load(E/(journey+'-performance.json'));require(perf['segments']['extended-idle']['seconds']>=119,'Extended observation')
    fresh={}
    for suffix in ('five-region','lifecycle','journey','attack-parry','polish','combat-audio','combat','enemy-parry'):
        label=regress+'-'+suffix;r=load(E/(label+'-result.json'));text=(E/(label+'.log')).read_text(errors='replace')
        require(r['exit']==r['wrapperExit']==0 and r['sourceFingerprint']==r['sourceFingerprintAfter']==fp and sha(E/(label+'.log'))==r['logSHA256'] and r['marker'] in text,'Fresh regression '+suffix);fresh[suffix]=r
    controller=load(E/'controller-audit.json');require(controller['inputAssetSHA256']==sha(R/'Assets/_Project/Settings/HollowInputActions.inputactions') and controller['physicalUSB']==controller['physicalBluetooth']=='NOT TESTED','Controller audit')
    technical=load(E/'technical-source-audit.json')
    for group in technical['sourceChecks'].values():
        for n,x in group.items():require(x['baselineIdentical'] and sha(R/n)==x['sha256'],'Technical source audit stale '+n)
    require(technical['parrySeconds']=={'buffer':.1,'active':.2,'recovery':.25,'cooldown':1},'Preserved parry contract')
    investigation=load(E/'performance-investigation.json');require(investigation['sourceFingerprint']==fp and investigation['historicalHitchStatus']=='OPEN_UNATTRIBUTED','Performance investigation stale/misrepresented')
    for label,x in investigation['runs'].items():require(sha(E/(label+'-performance.json'))==x['performanceSHA256'],'Performance evidence modified '+label)
    visual=load(E/(journey+'-image-review.json'));require(visual['technicalNonblackRender'] and visual['humanAcceptance']=='NOT TESTED' and visual['sha256']==sha(E/journey/'runtime-smoke.png'),'Image review')
    pres=preservation();docs=['Docs/PHASE17_GAMEPLAY_QA_STABILITY.md','Docs/PHASE16_QA_ISSUES.md','Docs/PHASE16_MANUAL_PLAYTEST_CHECKLIST.md','DEVELOPMENT_PROGRESS.md','.planning/STATE.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf']
    for n in docs:require((R/n).is_file(),'Missing document '+n)
    with pymupdf.open(R/docs[-1]) as pdf:
        text=''.join(p.get_text() for p in pdf);images=sum(len(p.get_images()) for p in pdf);outside=[i+1 for i,p in enumerate(pdf) for b in p.get_text('blocks') if b[0]<0 or b[1]<0 or b[2]>p.rect.width or b[3]>p.rect.height]
        require(len(pdf)>=6 and images>=1 and 'Phase17' in text and len(text)>15000 and not outside,'GDD export')
        pdfResult={'pages':len(pdf),'images':images,'textCharacters':len(text),'outsideBlocks':outside}
    gates={k:'PASS' for k in ('baselineAudit','windowsStartupLifecycle','fiveRegionAutomatedJourney','combatRegression','enemyBossRegression','performanceInvestigation','controllerTechnicalAudit','audioVisualTechnicalAudit','regressionPreservation','manualHandoff')}
    data={'status':'TECHNICAL_PASS_AWAITING_HUMAN_QA','gates':gates,'sourceFingerprint':fp,'build':br,'windowsRuns':runs,'journeyChecks':checks,'regionSequence':regions,'freshRegressions':fresh,'preservation':pres,'pdf':pdfResult,'human':'NOT TESTED','limitations':'Virtual pad/survival/direct lethal damage/checkpoint fixtures; no physicalDS4/human acceptance; cold caches uncontrolled, historical hitch unresolved unless separately demonstrated','hashes':{p.relative_to(R).as_posix():sha(p) for p in list(E.rglob('*'))+[R/n for n in docs] if p.is_file()}}
    save('acceptance-closing-check.json',data);print(json.dumps({k:data[k] for k in ('status','gates','sourceFingerprint','regionSequence','pdf','human')},indent=2))
if __name__=='__main__':globals()[sys.argv[1]](*sys.argv[2:])
