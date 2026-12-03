"""Phase18 preparation checks; human acceptance is never inferred from these gates."""
import csv,json,pathlib,re,runpy,sys
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase18'
V=runpy.run_path(str(R/'Docs/Evidence/Phase17/verify.py'));sha=V['sha'];load=V['load'];require=V['require'];fingerprint=V['fingerprint']
SHARED={'Docs/PHASE16_QA_ISSUES.md','DEVELOPMENT_PROGRESS.md','.planning/STATE.md','Docs/GAME_DESIGN_DOCUMENT.md','Game-Design-Document-The-Hollow-Below.pdf','Docs/GDD_FLOWCHART.png'}
DOCS={'Docs/PHASE18_HUMAN_PLAYTEST_EXPO_READINESS.md','Docs/PHASE18_EXPO_QUICK_START.md','Docs/PHASE18_EXPO_QUICK_START.pdf','Docs/PHASE18_HUMAN_PLAYTEST_RESULTS.md','Docs/build_expo_quick_start.py'}
def save(name,data):
    with (E/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2)
def audit():
    b=load(E/'baseline.json');require(fingerprint()==b['sourceFingerprint'],'Source drift')
    asset='Assets/_Project/Settings/HollowInputActions.inputactions';actions=load(R/asset)
    bindings={m['name']:[{k:x.get(k,'') for k in ('action','path','groups')} for x in m['bindings']] for m in actions['maps']}
    prior=load(R/'Docs/Evidence/Phase17/controller-audit.json')
    require(bindings==prior['bindings'] and sha(R/asset)==prior['inputAssetSHA256'],'Input mappings changed')
    expected={'Gameplay':{'EchoCounter':['<Keyboard>/r','<Gamepad>/leftTrigger'],'Move':['<Keyboard>/w','<Keyboard>/a','<Keyboard>/s','<Keyboard>/d','<Gamepad>/leftStick'],'Aim':['<Gamepad>/rightStick'],'BasicAttack':['<Mouse>/leftButton','<Gamepad>/rightTrigger'],'SpecialAttack':['<Mouse>/rightButton','<Gamepad>/rightShoulder'],'Dodge':['<Keyboard>/space','<Gamepad>/buttonSouth'],'Parry':['<Keyboard>/f','<Gamepad>/leftShoulder'],'Interact':['<Keyboard>/e','<Gamepad>/buttonWest'],'UsePotion':['<Keyboard>/q','<Gamepad>/buttonNorth']},'UI':{'Inventory':['<Keyboard>/tab','<DualShockGamepad>/touchpadButton','<Gamepad>/select'],'Pause':['<Keyboard>/escape','<Gamepad>/start'],'Navigate':['<Gamepad>/dpad','<Keyboard>/upArrow','<Keyboard>/downArrow','<Keyboard>/leftArrow','<Keyboard>/rightArrow'],'Submit':['<Keyboard>/enter','<Gamepad>/buttonSouth'],'Cancel':['<Keyboard>/escape','<Gamepad>/buttonEast']}}
    for m,aa in expected.items():
        for a,paths in aa.items():require(all(any(x['action']==a and x['path']==p for x in bindings[m]) for p in paths),'Missing mapping '+m+'/'+a)
    sources=['Stage/Stage0'+str(i)+'Progress.cs' for i in range(1,6)]+['Stage/StageInteraction.cs','World/WorldSession.cs','UI/Stage01HUD.cs','UI/Stage01HUD.DarkFantasy.cs','RPG/PlayerRpg.cs','Memory/EchoEnergy.cs','Player/PlayerInputHandler.cs']
    hashes={('Assets/_Project/Scripts/'+n):sha(R/'Assets/_Project/Scripts'/n) for n in sources}
    require(all(b['source'][n]==h for n,h in hashes.items()),'Source consumers changed')
    save('controller-source-audit.json',{'inputAssetSHA256':sha(R/asset),'bindings':bindings,'sourceHashes':hashes,'Q':'Gameplay/UsePotion -> PlayerRpg.TryUsePotion, Healing Potion','Tab':'UI/Inventory -> Stage01HUD inventory; Memory Journal selected in panel','physicalUSB':'NOT TESTED','physicalBluetooth':'NOT TESTED','human':'NOT TESTED','flowReview':'Stage01-05 prerequisites, interaction range/LOS, checkpoint rollback and HUD behavior inspected; no runtime edits'})
    perf={n:load(E/(n+'-performance.json')) for n in ('startup-01','startup-02')}
    pair=[(x['summary']['gpu'],x['summary']['graphicsAPI'],x['summary']['width'],x['summary']['height'],x['summary']['quality']) for x in perf.values()]
    require(pair[0]==pair[1] and pair[0][1]=='Direct3D11','Actual GPU/API differs')
    p=perf['startup-01'];out=p['outliers'][0];rows=list(csv.DictReader((E/'startup-01/runtime-trace.tsv').open(),delimiter='\t'));i=out['frame']
    require(rows[i-1]['focused']=='False' and rows[i]['focused']=='True' and out['gc0ChangedFromPrior']==0 and float(out['frameCounters']['wallMs'])>8000,'Gap evidence changed')
    old=load(R/'Docs/Evidence/Phase17/journey-03-performance.json')
    inputs=[E/(n+'-performance.json') for n in perf]+[E/n/k for n in perf for k in ('frames.tsv','runtime-trace.tsv','runtime-summary.json','Player.log')]+[R/'Docs/Evidence/Phase17'/n for n in ('performance-investigation.json','journey-03-performance.json','idle-01-performance.json','journey-02-timeout-investigation.json')]
    save('performance-review.json',{'sourceFingerprint':fingerprint(),'sameActualGPUAPI':True,'actualConfiguration':pair[0],'controlledImprovementClaim':False,'runs':{n:{'summary':x['summary'],'memory':x['memory']} for n,x in perf.items()},'gap':{'outlier':out,'neighboringRows':rows[i-2:i+3],'status':'OPEN_UNATTRIBUTED','issue':'18-001','inference':'Focus correlated; no proven root cause or equivalence to16-006/17-002'},'historicalHitchMs':1816.26,'historicalHitchStatus':'OPEN_UNATTRIBUTED','historicalJourneySegments':old['segments'],'human':'NOT TESTED','scope':'Startup/preloads separate from10s warmup+30s idle; no fresh moving/boss run. Cache/focus/power uncontrolled; keep outlier. Historical journey uses fixtures on IntelUHD/D3D11, no direct crossGPU/API comparison.','hashes':{p.relative_to(R).as_posix():sha(p) for p in inputs}})
    print('PHASE18 SOURCE / MAPPING / PERFORMANCE AUDIT PASS')
def preservation():
    b=load(E/'baseline.json');old=b['files'];now=V['V']['inventory']()
    require(not set(old)-set(now),'Baseline deletion')
    changed=[n for n in old if old[n]['sha256']!=now[n]['sha256']]
    require(set(changed)<=SHARED,'Unexpected modified files '+repr(set(changed)-SHARED))
    added=set(now)-set(old);require(all(n.startswith('Docs/Evidence/Phase18/') or n in DOCS for n in added),'Unexpected additions '+repr(added-DOCS))
    require(V['V']['source']()==b['source'],'Source/assets/settings additions or drift')
    guids=[]
    for p in (R/'Assets').rglob('*.meta'):
        m=re.search(r'^guid: ([a-f0-9]{32})$',p.read_text(),re.M);require(m is not None,'Invalid meta');guids.append(m[1])
    require(len(guids)==len(set(guids))==640,'GUID preservation')
    external=load(R/'Docs/Evidence/Phase16/baseline.json')['external'];review=load(R/'Docs/Evidence/Phase17/external-inventory-review.json')['reviewedAdditions'];current=V['V']['V']['V']['V']['V']['external']()
    require(current==dict(external,**review),'External audio drift')
    entries=load(R/'Docs/Evidence/Phase14/external-baseline.json')+load(R/'Docs/Evidence/Phase15A/external-assets.json')
    for x in entries:require(sha(pathlib.Path(x['path']))==x['sha256'],'External asset drift')
    return {'baselineFiles':len(old),'unchanged':len(old)-len(changed),'changed':changed,'added':sorted(added),'deleted':[],'sourceFilesIdentical':len(b['source']),'uniqueGuids':len(guids),'externalAudioEntriesUnchanged':len(external),'reviewedExternalAdditionsUnchanged':review,'otherExternalEntriesUnchanged':len(entries),'originalTemplateUnchanged':True,'gameplayDesignChanged':False}
def pdfcheck(path,pages,needles,image=False):
    import pymupdf
    with pymupdf.open(path) as pdf:
        text=''.join(p.get_text() for p in pdf);images=sum(len(p.get_images()) for p in pdf)
        outside=[i+1 for i,p in enumerate(pdf) for b in p.get_text('blocks') if b[0]<0 or b[1]<0 or b[2]>p.rect.width or b[3]>p.rect.height]
        require(len(pdf)==pages and not outside and all(x in text for x in needles) and (not image or images>=1),'PDF invalid '+str(path))
        return {'pages':len(pdf),'textCharacters':len(text),'images':images,'outsideBlocks':outside}
def closing():
    V['V']['process_check']();b=load(E/'baseline.json');fp=fingerprint();require(fp==b['sourceFingerprint'],'Fingerprint drift')
    prev=R/'Docs/Evidence/Phase17/acceptance-closing-check.json';require(sha(prev)==b['phase17ClosingSHA256'],'Previous closing changed');c=load(prev)
    require(c['status']=='TECHNICAL_PASS_AWAITING_HUMAN_QA' and len(c['gates'])==10 and all(x=='PASS' for x in c['gates'].values()),'Prior acceptance invalid')
    for n,h in c['hashes'].items():
        if n not in SHARED:require(sha(R/n)==h,'Historical evidence drift '+n)
    manifest=b['buildManifest'];out=R/'Builds/Development'
    actual={p.relative_to(out).as_posix():{'bytes':p.stat().st_size,'sha256':sha(p)} for p in out.rglob('*') if p.is_file()}
    require(actual==manifest['files'] and len(actual)==315,'Build changed')
    runs={}
    for n in ('startup-01','startup-02'):
        r=load(E/(n+'-result.json'));launch=load(E/(n+'-launch.json'));s=load(E/n/'runtime-summary.json');log=(E/n/'Player.log').read_text(errors='replace')
        require(r['playerExit']==r['wrapperExit']==0 and r['sourceFingerprint']==fp and sha(E/n/'Player.log')==r['logSHA256'],'Player failed/stale')
        require(launch['sourceFingerprint']==fp and launch['exeSHA256']==sha(out/'TheHollowBelow_Development.exe'),'Player provenance')
        require(s['ready'] and s['development'] and s['scenes']==6 and all(s[k]==1 for k in ('players','cameras','listeners','inputs','huds','sessions')),'Runtime ownership')
        require(s['errors']==s['missingScripts']==s['unsupportedShaders']==0 and 'HOLLOW_16_RUNTIME_SMOKE_OK' in log and not re.search(r'Exception:|Crash!!!|HOLLOW_\w+FAILED',log),'Runtime error')
        rows=list(csv.DictReader((E/n/'frames.tsv').open(),delimiter='\t'));require(len(rows)==s['frames'] and s['seconds']>=30,'Frames incomplete')
        perf=load(E/(n+'-performance.json'));require(perf['summary']==s and perf['memory']['samples']>30 and perf['memory']['apiErrors']==0,'Performance inconsistency')
        runs[n]=r
    n='acceptance-01-presentation';fresh=load(E/(n+'-result.json'));log=(E/(n+'.log')).read_text(errors='replace')
    require(fresh['exit']==fresh['wrapperExit']==0 and fresh['sourceFingerprint']==fresh['sourceFingerprintAfter']==fp and sha(E/(n+'.log'))==fresh['logSHA256'] and fresh['marker'] in log,'Fresh regression')
    checks=(E/n/'assertions.txt').read_text().splitlines();require(len(checks)==22 and '15E-12-two-ending-conditions-confirmation-rollback' in checks and '15E-07-checkpoint-rollback' in checks,'Presentation checks missing')
    require(b['inheritedSuites']==c['freshRegressions'] and len(b['inheritedSuites'])==8,'Inherited mismatch')
    for suffix,r in b['inheritedSuites'].items():
        require(r['exit']==r['wrapperExit']==0 and r['sourceFingerprint']==r['sourceFingerprintAfter']==fp,'Inherited stale')
        log=R/'Docs/Evidence/Phase17'/(r['label']+'.log');require(sha(log)==r['logSHA256'] and r['marker'] in log.read_text(errors='replace'),'Inherited log')
    a=load(E/'controller-source-audit.json');require(a['inputAssetSHA256']==sha(R/'Assets/_Project/Settings/HollowInputActions.inputactions') and a['physicalUSB']==a['physicalBluetooth']=='NOT TESTED','Mapping audit')
    for n,h in a['sourceHashes'].items():require(sha(R/n)==h,'Audit stale')
    p=load(E/'performance-review.json');require(p['sourceFingerprint']==fp and p['historicalHitchStatus']=='OPEN_UNATTRIBUTED' and p['sameActualGPUAPI'] and not p['controlledImprovementClaim'],'Performance claims')
    for n,h in p['hashes'].items():require(sha(R/n)==h,'Performance input drift')
    for n in DOCS|SHARED:require((R/n).is_file(),'Missing doc '+n)
    results=(R/'Docs/PHASE18_HUMAN_PLAYTEST_RESULTS.md').read_text(encoding='utf-8')
    for group,count in (('A',7),('B',11),('C',12)):
        for i in range(1,count+1):require(re.search(r'\|'+group+f'{i:02d}'+r'\|[^\n]+\|NOT TESTED\|—\|',results),'Human result not blank '+group+str(i))
    report=(R/'Docs/PHASE18_HUMAN_PLAYTEST_EXPO_READINESS.md').read_text(encoding='utf-8');require('Stage B = NOT TESTED' in report and 'Expo = NOT ACCEPTED' in report and '1816.26' in report,'Boundary missing')
    issues=(R/'Docs/PHASE16_QA_ISSUES.md').read_text(encoding='utf-8');require('18-001' in issues and '1816.26ms remains OPEN' in issues,'Issue update missing')
    pdfs={'quickStart':pdfcheck(R/'Docs/PHASE18_EXPO_QUICK_START.pdf',1,['Healing Potion','Memory Journal','Respawn','Player.log']),'gdd':pdfcheck(R/'Game-Design-Document-The-Hollow-Below.pdf',6,['Phase18','Stage B','GDD belum final'],True)}
    pres=preservation()
    gates={n:'PASS' for n in ('baselineVerified','expoFlowAudited','quickStartCompleted','humanProtocolPrepared','controllerDocsVerified','performanceReviewed','audioVisualGapsDocumented','issueRegisterUpdated','relevantRegressionPassed','preservationPassed')}
    paths=[p for p in E.rglob('*') if p.is_file() and p.name!='acceptance-closing-check.json']+[R/n for n in DOCS|SHARED]
    data={'status':'STAGE_A_TECHNICAL_READY_STAGE_B_NOT_TESTED','gates':gates,'sourceFingerprint':fp,'baselineClosingHashesVerified':b['verifiedClosingHashes'],'historicalPinnedHashesChecked':len(set(c['hashes'])-SHARED),'supersededSharedDocuments':sorted(set(c['hashes'])&SHARED),'buildReused':'Phase17/build-02','buildPayloadCount':len(actual),'exeSHA256':sha(out/'TheHollowBelow_Development.exe'),'windowsRuns':runs,'freshRegression':fresh,'freshAssertions':checks,'inheritedSuites':b['inheritedSuites'],'preservation':pres,'pdf':pdfs,'human':'NOT TESTED','expo':'NOT ACCEPTED','historicalHitchStatus':'OPEN_UNATTRIBUTED','newFocusGapStatus':'OPEN_UNATTRIBUTED','hashes':{p.relative_to(R).as_posix():sha(p) for p in paths}}
    save('acceptance-closing-check.json',data)
    print(json.dumps({k:data[k] for k in ('status','gates','sourceFingerprint','exeSHA256','pdf','human','expo')},indent=2));print('HOLLOW_PHASE18_STAGE_A_TECHNICAL_READY')
if __name__=='__main__':globals()[sys.argv[1]]()
