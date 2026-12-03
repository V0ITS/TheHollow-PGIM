"""Phase16 immutable prerequisite, build/run provenance and preservation."""
import datetime,hashlib,json,pathlib,runpy,sys,re
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase16'
V=runpy.run_path(str(R/'Docs/Evidence/Phase15F/verify.py'))
sha=V['sha'];load=V['load'];require=V['require'];source=V['source'];fingerprint=V['fingerprint'];inventory=V['inventory'];process_check=V['process_check']
def save(name,data):
    with (E/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2)
def baseline():
    process_check();c=load(R/'Docs/Evidence/Phase15F/acceptance-01-closing-check.json')
    for n,h in c['hashes'].items():require(sha(R/n)==h,'15F closing mismatch '+n)
    require(fingerprint()==c['sourceFingerprint'],'15F fingerprint')
    r=load(R/'Docs/Evidence/Phase15F/acceptance-01-review.json')
    for x in r['runs'].values():V['result'](x['label'])
    require(not (R/'Builds').exists(),'Existing build requires inspection')
    save('baseline.json',{'created':datetime.datetime.now(datetime.timezone.utc).isoformat(),'files':inventory(),'source':source(),'previousClosingSHA256':sha(R/'Docs/Evidence/Phase15F/acceptance-01-closing-check.json'),'previousFingerprint':fingerprint(),'previousRuns':r['runs'],'external':V['V']['V']['V']['external'](),'outputPreviouslyAbsent':True})
    return {'baseline':'PASS','sourceFingerprint':fingerprint(),'verifiedPreviousRuns':len(r['runs'])}
def preservation():
    b=load(E/'baseline.json');old=b['files'];now=inventory()
    allowed={'Assembly-CSharp.csproj','Assembly-CSharp-Editor.csproj','Docs/Evidence/Phase16/verify.py','.planning/STATE.md','DEVELOPMENT_PROGRESS.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf','Docs/build_gdd.py'}
    modified={n:{'before':old[n]['sha256'],'after':now[n]['sha256']} for n in old if n in now and old[n]['sha256']!=now[n]['sha256']}
    require(not set(old)-set(now),'Baseline deletion');require(set(modified)<=allowed,'Unallowlisted edits '+repr(set(modified)-allowed))
    newcode={'Assets/_Project/Editor/WindowsDevelopmentBuild.cs'+s for s in ('','.meta')}|{'Assets/_Project/Scripts/World/DevelopmentBuildProbe.cs'+s for s in ('','.meta')}
    docs={'Docs/PHASE16_WINDOWS_DEVELOPMENT_BUILD_QA.md','Docs/PHASE16_MANUAL_PLAYTEST_CHECKLIST.md','Docs/PHASE16_QA_ISSUES.md'}
    added=set(now)-set(old);require(all(n.startswith('Docs/Evidence/Phase16/') or n in newcode|docs for n in added),'Unallowlisted additions '+repr(added-newcode-docs))
    for n,h in b['source'].items():require(sha(R/n)==h,'Original source/settings/assets changed '+n)
    guids={}
    for p in (R/'Assets').rglob('*.meta'):
        m=re.search(r'^guid: ([a-f0-9]{32})$',p.read_text(),re.M);require(m is not None,'Invalid meta '+str(p));g=m[1];require(g not in guids,'Duplicate GUID');guids[g]=str(p)
    require(V['V']['V']['V']['external']()==b['external'],'External audio change')
    entries=load(R/'Docs/Evidence/Phase14/external-baseline.json')+load(R/'Docs/Evidence/Phase15A/external-assets.json')
    for x in entries:require(sha(pathlib.Path(x['path']))==x['sha256'],'External asset change')
    return {'baselineFiles':len(old),'unchanged':len(old)-len(modified),'modified':modified,'added':sorted(added),'deleted':[],'uniqueGuids':len(guids),'originalSourceFilesIdentical':len(b['source']),'externalAudioUnchanged':len(b['external']),'otherExternalEntriesUnchanged':len(entries),'originalTemplateUnchanged':True,'gameplayDesignChanged':False}
def outputs(label):
    result=load(E/(label+'-result.json'));report=load(E/(label+'-build.json'));require(result['unityExit']==result['wrapperExit']==0 and report['result']=='Succeeded' and report['errors']==0,'Build failed')
    require(result['sourceFingerprint']==result['sourceFingerprintAfter']==fingerprint(),'Stale build source');require(sha(E/(label+'.log'))==result['logSHA256'],'Build log changed')
    out=R/'Builds/Development';required=['TheHollowBelow_Development.exe','UnityPlayer.dll','TheHollowBelow_Development_Data/globalgamemanagers','TheHollowBelow_Development_Data/boot.config','TheHollowBelow_Development_Data/Managed/Assembly-CSharp.dll','MonoBleedingEdge/EmbedRuntime/mono-2.0-bdwgc.dll']
    for n in required:require((out/n).is_file() and (out/n).stat().st_size>0,'Missing runtime dependency '+n)
    import struct
    exe=(out/required[0]).read_bytes();at=struct.unpack_from('<I',exe,0x3c)[0];require(exe[at:at+4]==b'PE\0\0' and struct.unpack_from('<H',exe,at+4)[0]==0x8664,'Not Windows x86_64 PE')
    audit=load(E/(label+'-audit.json'));require(len(audit['scenes'])==6 and audit['scenes'][0]=='Assets/_Project/World14E/FiveRegions.unity','Scene list')
    require('Development' in report['options'] and 'AllowDebugging' not in report['options'] and 'ConnectWithProfiler' not in report['options'],'Build options')
    files={p.relative_to(out).as_posix():{'bytes':p.stat().st_size,'sha256':sha(p)} for p in out.rglob('*') if p.is_file()}
    data={'buildLabel':label,'sourceFingerprint':fingerprint(),'files':files,'bytes':sum(v['bytes'] for v in files.values()),'count':len(files),'architecture':'AMD64','required':required,'buildReport':report}
    save('build-output-manifest.json',data);return {k:data[k] for k in ('buildLabel','sourceFingerprint','bytes','count','architecture')}
def inherited():
    b=load(E/'baseline.json')
    for n,h in b['source'].items():require(sha(R/n)==h,'Relevant old source changed '+n)
    for name,r in b['previousRuns'].items():
        p=R/'Docs/Evidence/Phase15F';require(sha(p/(r['label']+'.log'))==r['logSHA256'] and r['exit']==r['wrapperExit']==0,'Prior log/result invalid '+name)
    return {'status':'PASS_RELEVANT_SOURCE_IDENTICAL','historicalFingerprint':b['previousFingerprint'],'currentFingerprint':fingerprint(),'previousSuiteCount':len(b['previousRuns']),'rationale':'All baseline Assets/Packages/ProjectSettings byte-identical. Only additive editor build automation and DEVELOPMENT_BUILD&&!UNITY_EDITOR opt-in observer. Prior13suite evidence remains applicable to unchanged gameplay, not falsely labeled a fresh current-fingerprint run.'}
def performance(label):
    import csv,statistics
    p=E/label;s=load(p/'runtime-summary.json');rows=list(csv.DictReader((p/'frames.tsv').open(),delimiter='\t'));require(len(rows)==s['frames'] and s['seconds']>=30,'Runtime sample window')
    counters={}
    for name in rows[0]:
        if name in ('frame','wallMs'):continue
        vals=[int(r[name]) for r in rows if r[name]!='NA'];counters[name]={'samples':len(vals),'median':statistics.median(vals) if vals else None,'p95':sorted(vals)[int(len(vals)*.95)] if vals else None,'max':max(vals) if vals else None}
    data={'summary':s,'counters':counters,'scope':'Rendered Windows development player;10s warmup+30s stationary Forsaken, observer overhead included. Not traversal/boss/human acceptance; zero/unavailable GPU/DSP markers are not measured zero cost.'};save(label+'-performance.json',data);return data
def closing(build,smoke,regress):
    import pymupdf
    process_check();manifest=load(E/'build-output-manifest.json');require(manifest['buildLabel']==build and manifest['sourceFingerprint']==fingerprint(),'Manifest stale')
    for n,item in manifest['files'].items():require(sha(R/'Builds/Development'/n)==item['sha256'],'Build changed '+n)
    br=load(E/(build+'-result.json'));require(br['unityExit']==br['wrapperExit']==0 and br['sourceFingerprint']==br['sourceFingerprintAfter']==fingerprint(),'Build result')
    require(sha(E/(build+'.log'))==br['logSHA256'],'Build log')
    sr=load(E/(smoke+'-result.json'));s=load(E/smoke/'runtime-summary.json');log=(E/smoke/'Player.log').read_text(errors='replace')
    require(sr['playerExit']==sr['wrapperExit']==0 and sr['sourceFingerprint']==fingerprint() and sha(E/smoke/'Player.log')==sr['logSHA256'],'Smoke result')
    require(s['ready'] and s['development'] and s['scenes']==6 and all(s[k]==1 for k in ('players','cameras','listeners','inputs','huds','sessions')),'Runtime authority')
    require(s['errors']==s['unsupportedShaders']==s['missingScripts']==0 and not re.search(r'Exception:|NullReferenceException|Crash!!!|HOLLOW_16_\w+FAILED',log),'Runtime log failure')
    visual=load(E/(smoke+'-image-review.json'));require(visual['technicalNonblackRender'] and visual['humanAcceptance']=='NOT TESTED' and visual['sha256']==sha(E/smoke/'runtime-smoke.png'),'Screenshot inspection')
    fresh={}
    for suffix in ('focused','lifecycle'):
        label=regress+'-'+suffix;r=load(E/(label+'-result.json'));text=(E/(label+'.log')).read_text(errors='replace')
        require(r['unityExit']==r['wrapperExit']==0 and r['sourceFingerprint']==r['sourceFingerprintAfter']==fingerprint() and sha(E/(label+'.log'))==r['logSHA256'] and r['marker'] in text,'Regression '+label);fresh[suffix]=r
    inherited_result=inherited();pres=preservation();perf=load(E/(smoke+'-performance.json'));require(perf['summary']==s,'Performance summary mismatch')
    launch=load(E/(smoke+'-launch.json'));require(launch['exeSHA256']==sha(R/'Builds/Development/TheHollowBelow_Development.exe') and launch['sourceFingerprint']==fingerprint(),'Smoke binary provenance')
    memory=load(E/'smoke-02-process-memory.json');require(len(memory['samples'])>30 and all(x.get('workingSetBytes',0)>0 and x.get('privateCommitBytes',0)>0 for x in memory['samples']),'External process memory')
    docs=['Docs/PHASE16_WINDOWS_DEVELOPMENT_BUILD_QA.md','Docs/PHASE16_MANUAL_PLAYTEST_CHECKLIST.md','Docs/PHASE16_QA_ISSUES.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf','.planning/STATE.md','DEVELOPMENT_PROGRESS.md']
    for n in docs:require((R/n).is_file(),'Missing document '+n)
    with pymupdf.open(R/'Game-Design-Document-The-Hollow-Below.pdf') as pdf:
        text=''.join(p.get_text() for p in pdf);images=sum(len(p.get_images()) for p in pdf);outside=[i+1 for i,p in enumerate(pdf) for b in p.get_text('blocks') if b[0]<0 or b[1]<0 or b[2]>p.rect.width or b[3]>p.rect.height]
        require(len(pdf)>=6 and images>=1 and 'Phase16' in text and len(text)>15000 and not outside,'GDD export');pdf_result={'pages':len(pdf),'images':images,'textCharacters':len(text),'outsideBlocks':outside}
    gates={n:'PASS' for n in ('preBuildAudit','windowsDevelopmentBuild','outputStructure','runtimeSmoke','runtimeLogReview','automatedRegression','manualChecklistPrepared','performanceInstrumentationReport','issuesDocumentation','preservation')}
    data={'status':'TECHNICAL_PASS_AWAITING_HUMAN_QA','gates':gates,'sourceFingerprint':fingerprint(),'build':br,'smoke':sr,'freshRegressions':fresh,'inherited':inherited_result,'preservation':pres,'pdf':pdf_result,'manual':'NOT TESTED','performanceScope':'Two30s unattended Forsaken startup samples; exact position/input not controlled. External process memory97samples. Boss/traversal/long-session and GPU/DSP limits documented; severe smoke01hitch unresolved.','hashes':{p.relative_to(R).as_posix():sha(p) for p in list(E.rglob('*'))+[R/n for n in docs] if p.is_file()}}
    save('acceptance-closing-check.json',data);return {k:data[k] for k in ('status','gates','sourceFingerprint','pdf','manual')}
if __name__=='__main__':print(json.dumps(globals()[sys.argv[1]](*sys.argv[2:]),indent=2))
