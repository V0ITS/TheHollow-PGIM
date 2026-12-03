"""Phase19 read-only baseline and sequential existing-build/regression observations."""
import datetime,json,pathlib,runpy,sys
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase19'
V=runpy.run_path(str(R/'Docs/Evidence/Phase18/verify.py'))
def save(name,data):
    with (E/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2)
def baseline():
    V['V']['V']['process_check']();c=V['load'](R/'Docs/Evidence/Phase18/acceptance-closing-check.json')
    assert len(c['gates'])==10 and all(x=='PASS' for x in c['gates'].values())
    allowed={'Docs/GAME_DESIGN_DOCUMENT.md','Game-Design-Document-The-Hollow-Below.pdf','Docs/PHASE16_QA_ISSUES.md','.planning/STATE.md','Docs/PHASE18_HUMAN_PLAYTEST_RESULTS.md','DEVELOPMENT_PROGRESS.md'}
    changed={n:{'stageA':h,'current':V['sha'](R/n)} for n,h in c['hashes'].items() if V['sha'](R/n)!=h}
    assert set(changed)==allowed,'Unexplained Stage18 drift '+repr(set(changed)^allowed)
    assert V['sha'](R/'Docs/Evidence/Phase18/acceptance-closing-check.json')=='f214a24202d0ffeeaafa395b37d112d5b8d9b2db1bd973c3157c3c83091bde1b'
    b=V['load'](R/'Docs/Evidence/Phase18/baseline.json');assert V['fingerprint']()==c['sourceFingerprint']
    source=V['V']['V']['source']();assert source==b['source']
    out=R/'Builds/Development';actual={p.relative_to(out).as_posix():{'bytes':p.stat().st_size,'sha256':V['sha'](p)} for p in out.rglob('*') if p.is_file()};assert actual==b['buildManifest']['files']
    save('baseline.json',{'created':datetime.datetime.now(datetime.timezone.utc).isoformat(),'stageAGates':c['gates'],'stageAClosingSHA256':V['sha'](R/'Docs/Evidence/Phase18/acceptance-closing-check.json'),'stageAClosingHashes':len(c['hashes']),'understoodDocumentationChanges':changed,'changeReason':'10Nov Stage B handoff only; reviewed results/status/issues/GDD. No human results. Owner now explicitly skips Stage B.','sourceFingerprint':V['fingerprint'](),'source':source,'files':V['V']['V']['inventory'](),'buildManifest':b['buildManifest'],'human':'SKIPPED BY USER — NOT TESTED'})
    print('PHASE19 BASELINE PASS; accepted build unchanged; six known Stage B documentation edits',flush=True)
def windows(label,journey=False):
    V['V']['V']['process_check']();runner=runpy.run_path(str(R/'Docs/Evidence/Phase16/run.py'));runner['smoke'].__globals__.update(E=E,V=dict(V['V']['V'],save=save))
    args=['-force-d3d11','-force-device-index','0']+(['-hollowJourney'] if journey else [])
    runner['smoke'](label,args,1350 if journey else 240)
    perf=runpy.run_path(str(R/'Docs/Evidence/Phase17/verify.py'));perf['performance'].__globals__.update(E=E,save=save);perf['performance'](label)
def regress():
    tests=runpy.run_path(str(R/'Docs/Evidence/Phase15F/run.py'));g=tests['run'].__globals__;original=g['re']
    class RoutingRegex:
        def fullmatch(self,pattern,value):return original.fullmatch(pattern,value.removeprefix('../Phase19/'))
        def __getattr__(self,name):return getattr(original,name)
    g['re']=RoutingRegex()
    for method,suffix,marker in tests['SUITES']:
        tests['run'](method,'../Phase19/acceptance-01-'+suffix,marker)
def prepare():
    assert V['fingerprint']()==V['load'](E/'baseline.json')['sourceFingerprint']
    for label,journey in [('idle-01',False),('idle-02',False),('journey-01',True),('journey-02',True)]:windows(label,journey)
    regress()
if __name__=='__main__':globals()[sys.argv[1]](*sys.argv[2:])
