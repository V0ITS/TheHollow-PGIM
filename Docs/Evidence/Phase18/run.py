"""Phase18 evidence routing; reuse accepted wrappers without changing runtime/build."""
import datetime,json,pathlib,runpy,sys
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase18'
V=runpy.run_path(str(R/'Docs/Evidence/Phase17/verify.py'))
def save(name,data):
    with (E/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2)
def baseline():
    V['V']['process_check']();c=V['load'](R/'Docs/Evidence/Phase17/acceptance-closing-check.json')
    assert len(c['gates'])==10 and all(x=='PASS' for x in c['gates'].values())
    for n,h in c['hashes'].items():assert V['sha'](R/n)==h,'Baseline mismatch '+n
    assert V['fingerprint']()==c['sourceFingerprint']
    m=V['load'](R/'Docs/Evidence/Phase17/build-02-output-manifest.json')
    for n,x in m['files'].items():assert V['sha'](R/'Builds/Development'/n)==x['sha256'],n
    p=c['preservation']
    save('baseline.json',{'created':datetime.datetime.now(datetime.timezone.utc).isoformat(),'sourceFingerprint':V['fingerprint'](),'source':V['V']['source'](),'files':V['V']['inventory'](),'phase17ClosingSHA256':V['sha'](R/'Docs/Evidence/Phase17/acceptance-closing-check.json'),'verifiedClosingHashes':len(c['hashes']),'buildManifest':m,'phase17Preservation':p,'inheritedSuites':c['freshRegressions']})
    print('PHASE18 BASELINE PASS',flush=True)
def prepare():
    base=V['load'](E/'baseline.json');assert V['fingerprint']()==base['sourceFingerprint']
    runner=runpy.run_path(str(R/'Docs/Evidence/Phase16/run.py'));g=runner['smoke'].__globals__;g['E']=E;g['V']=dict(V['V'],save=save)
    for label in ('startup-01','startup-02'):
        V['V']['process_check']();runner['smoke'](label,['-force-d3d11','-force-device-index','0'])
        perf=runpy.run_path(str(R/'Docs/Evidence/Phase17/verify.py'));perf['performance'].__globals__.update(E=E,save=save);perf['performance'](label)
    tests=runpy.run_path(str(R/'Docs/Evidence/Phase15F/run.py'));g=tests['run'].__globals__;original=g['re']
    class RoutingRegex:
        def fullmatch(self,pattern,value):return original.fullmatch(pattern,value.removeprefix('../Phase18/'))
        def __getattr__(self,name):return getattr(original,name)
    g['re']=RoutingRegex()
    tests['run']('FiveRegionChecks.RunPresentation','../Phase18/acceptance-01-presentation','HOLLOW_15F_FOCUSED_OK')
if __name__=='__main__':globals()[sys.argv[1]]()
