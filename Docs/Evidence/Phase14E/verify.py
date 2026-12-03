"""Phase14E evidence/preservation. Original14D reports are read-only."""
import argparse, csv, datetime as dt, hashlib, json, math, pathlib, re, runpy, sys
R=pathlib.Path(__file__).resolve().parents[3]
E=R/'Docs/Evidence/Phase14E'
D=runpy.run_path(str(R/'Docs/Evidence/Phase14D/verify.py'))
sha=D['sha']; load=D['load']; require=D['require']
def inventory(): return D['inventory']()
def source():
    return {p.relative_to(R).as_posix():sha(p) for root in ('Assets','Packages','ProjectSettings') for p in (R/root).rglob('*') if p.is_file()}
def fingerprint(): return hashlib.sha256(json.dumps(source(),sort_keys=True).encode()).hexdigest()
SUITES={
    'five-region':('FiveRegionChecks.Run','HOLLOW_14E_RUNTIME_GATES_OK'),
    'lifecycle':('FiveRegionChecks.RunLifecycle','HOLLOW_14E_LIFECYCLE_OK'),
    'four-region':('FourRegionChecks.Run',D['MARKERS']['FourRegionChecks.Run']),
    **{s:(m,D['MARKERS'][m]) for s,m in {'foundation':'WorldFoundationChecks.Run','connection':'FirstConnectionChecks.Run','three-region':'ThreeRegionChecks.Run','dark-ui':'DarkUIChecks.Run','focused':'AttackParryChecks.Run','combat':'CombatChecks.Run','enemy-parry':'EnemyParryChecks.Run','integrated-legacy':'ParryAnimationChecks.RunIntegrated'}.items()}}
def routing():
    baseline=load(E/'baseline.json')['files']; result={}
    for name in ('AttackParryChecks','DarkUIChecks','FirstConnectionChecks','ThreeRegionChecks','ParryAnimationChecks','FourRegionChecks'):
        path='Assets/_Project/Editor/'+name+'.cs';data=(R/path).read_bytes()
        if name=='FourRegionChecks':
            new=b'return (args.Contains("-hollow14E")?"Docs/Evidence/Phase14E/":"Docs/Evidence/Phase14D/")+';old=b'return "Docs/Evidence/Phase14D/"+'
        else:
            variable=b'a' if name in ('AttackParryChecks','DarkUIChecks') else b'args'
            new=variable+b'.Contains("-hollow14E")?"Docs/Evidence/Phase14E/":';old=b''
        require(data.count(new)==1,'Missing routing branch '+name);original=data.replace(new,old,1)
        require(hashlib.sha256(original).hexdigest()==baseline[path]['sha256'],'Regression assertion body changed '+name);result[name]='original body preserved'
    return result
def freeze(label):
    D['process_check']();p=preserve();routing()
    data={'source':source(),'fingerprint':fingerprint(),'tools':{n:sha(E/n) for n in ('verify.py','run.ps1','regress.ps1','allowlist.json')},'preservation':p}
    save(E/(label+'-freeze.json'),data);return {'fingerprint':data['fingerprint']}
def frozen(label):
    f=load(E/(label+'-freeze.json'));require(source()==f['source'],'Source differs from freeze')
    amendment=E/(label+'-verifier-amendment.json')
    if amendment.exists():
        require(label=='acceptance-01','Unknown amendment label')
        a=load(amendment);diagnosis=load(E/'acceptance-01-verifier-diagnosis.json')
        require(sha(E/'acceptance-01-verifier-diagnosis.json')==a['diagnosisSHA256'],'Diagnosis changed')
        pinned=diagnosis['originalEvidence']
        require(hashlib.sha256(json.dumps(pinned,sort_keys=True).encode()).hexdigest()=='98ae11857c91943234a2a6acaa1ce31f32b453e908a2f5bc802da7138acc43df','Original evidence manifest changed')
        for n,h in pinned.items():require(sha(R/n)==h,'Original evidence changed '+n)
        require(a['beforeTools']==f['tools']==diagnosis['originalTools'],'Original tools mismatch')
        require(set(a['afterTools'])==set(f['tools']),'Tool inventory mismatch')
        for n,h in a['afterTools'].items():
            require(n in ('verify.py','allowlist.json') or h==f['tools'][n],'Runner amendment forbidden')
            require(sha(E/n)==h,'Amended tool changed '+n)
    else:
        for n,h in f['tools'].items(): require(sha(E/n)==h,'Frozen tool changed '+n)
    return f
def trace_step_ok(distance,frame_gap):
    return frame_gap>0 and math.isfinite(distance) and distance>=0 and distance<min(.6,.35*frame_gap)
def aggregate(label):
    f=frozen(label);runs={}
    for suite,(method,marker) in SUITES.items():
        r=result(label+'-'+suite);require(r['method']==method and r['marker']==marker and not r['generation'],'Wrong suite '+suite)
        require(r['sourceFingerprint']==f['fingerprint']==r['sourceFingerprintAfter'],'Run not frozen '+suite);runs[suite]=r
    rows=list(csv.DictReader((E/(label+'-five-region/continuous-traversal.tsv')).open(),delimiter='\t'))
    require(len(rows)>9000,'Insufficient continuous trace');crossings=[];previous=None;previous_frame=None
    for row in rows:
        pos=tuple(float(row[k]) for k in ('x','y','z'));require(all(math.isfinite(v) for v in pos) and pos[1]>-10.5,'Invalid position')
        if previous:require(trace_step_ok(math.dist(pos,previous),int(row['frame'])-previous_frame),'Trace teleport/nonmonotonic frame')
        previous=pos;previous_frame=int(row['frame'])
        if not crossings or crossings[-1]!=row['region']:crossings.append(row['region'])
    require(crossings==['forsaken','drowned','archive','sanctum','heart','sanctum','archive','drowned','forsaken'],'Five-region traversal sequence')
    require(all(int(b['frame'])>int(a['frame']) for a,b in zip(rows,rows[1:])),'Nonmonotonic route frames')
    require(not D['direct_motion']((R/'Assets/_Project/Editor/FiveRegionChecks.World.cs').read_text()),'Direct motion in traversal source')
    # Reuse the unchanged14D evidence predicates with only their evidence root redirected in memory.
    helpers=runpy.run_path(str(R/'Docs/Evidence/Phase14D/verify.py'))
    helpers['timing_check'].__globals__['EVIDENCE']=E
    timings=helpers['timing_check'](label);four_trace=helpers['trace_check'](label)
    scenarios=(E/(label+'-five-region/assertions.txt')).read_text().splitlines();require(len(scenarios)==19 and len(set(scenarios))==len(scenarios),'Scenario coverage/duplicates')
    required={'initialization-single-authority-preload','geometry-floor-clearance-navigation','five-region-forward-traversal','five-region-reverse-no-teleport-no-duplicate-reward','Unremembered-basic-only-two-phase-defeat','Unremembered-parry-Pulse-dodge-Echo','Seal-preview-cancel-confirm-repeat-UI','Release-confirm-repeat-UI','uncommitted-ending-restart-rollback','committed-ending-checkpoint-death-restart','Heart-reload-preload-sentinels-ending-no-duplicate-EXP','Heart-death-respawn-authority-checkpoint'}
    required.update({'Unremembered-balance-gates-target','Unremembered-pattern-damage-HUD-pause','Unremembered-phase2-death-reset'})
    required.update('Heart-weapon-cancel-'+n for n in ('RustySword','Greatsword','BattleAxe','GuardianBlade'))
    require(required==set(scenarios),'Missing/unexpected scenario coverage')
    external=[]
    for n in ('Docs/Evidence/Phase14/external-baseline.json','Docs/Evidence/Phase15A/external-assets.json'):external+=load(R/n)
    for item in external:require(pathlib.Path(item['path']).is_file() and sha(pathlib.Path(item['path']))==item['sha256'],'External asset changed')
    data={'status':'awaiting_human_verify','automated':'PASS','runs':runs,'scenarios':scenarios,'traceRows':len(rows),'crossings':crossings,'combatTimings':timings,'fourRegionRegressionTrace':four_trace,'routing':routing(),'preservation':preserve(),'externalUnchanged':len(external),'gates':{n:'PASS' for n in ('five-connected-regions','physical-forward-reverse','single-authority','Unremembered','Seal-and-Release','checkpoint-persistence','combat','UI','regressions','preservation')}}
    save(E/(label+'-acceptance.json'),data);return data
def save(path,data):
    with path.open('x',encoding='utf-8') as f: json.dump(data,f,indent=2); f.write('\n')
def baseline():
    D['process_check'](); f=D['frozen']('acceptance-02')
    for s,m in D['SUITES'].items(): D['evidence_run']('acceptance-02',s,m,f)
    save(E/'baseline.json',{'created':dt.datetime.now(dt.timezone.utc).isoformat(),'files':inventory(),'source':source(),'phase14D':'38/38,10/10 automated; manual pending; user explicitly authorized proceeding'})
    return {'baseline':'created','phase14D':'PASS','manual':'PENDING'}
def preserve():
    old=load(E/'baseline.json')['files']; now=inventory(); policy=load(E/'allowlist.json')
    changed=[n for n in old if n in now and old[n]['sha256']!=now[n]['sha256']]
    deleted=sorted(set(old)-set(now)); added=sorted(set(now)-set(old))
    require(not deleted,'Protected files deleted: '+repr(deleted))
    require(set(changed)<=set(policy['edits']),'Unapproved modifications: '+repr(sorted(set(changed)-set(policy['edits']))))
    require(all(n in policy['new'] or n.startswith('Docs/Evidence/Phase14E/') or n.startswith('.planning/phases/14e-heart/') for n in added),'Unapproved additions: '+repr([n for n in added if n not in policy['new'] and not n.startswith(('Docs/Evidence/Phase14E/','.planning/phases/14e-heart/'))]))
    guids=D['guid_check']((n,(R/n).read_text()) for n in now if n.startswith('Assets/') and n.endswith('.meta'))
    return {'deleted':deleted,'modified':{n:{'before':old[n]['sha256'],'after':now[n]['sha256']} for n in changed},'added':{n:now[n] for n in added},'uniqueGuids':guids,'unchanged':len(old)-len(changed),'scopedBytes':sum(x['bytes'] for x in now.values())}
def result(label):
    r=load(E/(label+'-result.json')); text=(E/(label+'.log')).read_text(errors='replace')
    require(r['exit']==0,'Actual Unity exit nonzero'); require(sha(E/(label+'.log'))==r['logSHA256'],'Log changed')
    require(not re.search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED|Assertion failed|Aborting batchmode',text,re.I),'Failure in log')
    require(r['marker'] in text,'Required marker missing')
    if not r['generation']: require(r['sourceFingerprint']==r['sourceFingerprintAfter'],'Source changed during test')
    return r
def main():
    p=argparse.ArgumentParser(); p.add_argument('mode'); p.add_argument('--label'); a=p.parse_args()
    if a.mode=='fingerprint': print(fingerprint());return
    if a.mode=='baseline': data=baseline()
    elif a.mode=='preserve': data=preserve()
    elif a.mode=='result': data=result(a.label)
    elif a.mode=='preflight': data=D['process_check']()
    elif a.mode=='routing': data=routing()
    elif a.mode=='freeze': data=freeze(a.label)
    elif a.mode=='frozen': data={'fingerprint':frozen(a.label)['fingerprint']}
    elif a.mode=='aggregate': data=aggregate(a.label)
    else: raise ValueError(a.mode)
    print(json.dumps(data,indent=2))
if __name__=='__main__': main()
