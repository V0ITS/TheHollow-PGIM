"""Phase17 orchestration reuses Phase15F suites and Phase16 build/player wrappers."""
import datetime,json,pathlib,runpy,sys
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase17'
V=runpy.run_path(str(R/'Docs/Evidence/Phase16/verify.py'))
def save(name,data):
    with (E/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2)
def baseline():
    V['process_check']();c=V['load'](V['E']/'acceptance-closing-check.json')
    for n,h in c['hashes'].items():V['require'](V['sha'](R/n)==h,'Closing drift '+n)
    assert V['fingerprint']()==c['sourceFingerprint']
    m=V['load'](V['E']/'build-output-manifest.json')
    for n,x in m['files'].items():assert V['sha'](R/'Builds/Development'/n)==x['sha256'],n
    save('baseline.json',{'created':datetime.datetime.now(datetime.timezone.utc).isoformat(),'source':V['source'](),'fingerprint':V['fingerprint'](),'files':V['inventory'](),'buildManifest':m,'closingHash':V['sha'](V['E']/'acceptance-closing-check.json'),'verifiedClosingHashes':len(c['hashes'])})
    print('BASELINE PASS',V['fingerprint'](),flush=True)
def smoke(label,mode='idle'):
    runner=runpy.run_path(str(R/'Docs/Evidence/Phase16/run.py'));g=runner['smoke'].__globals__;g['E']=E;g['V']=dict(V,save=save)
    runner['smoke'](label,['-hollowJourney'] if mode=='journey' else [],1350 if mode=='journey' else 240)
def build(label):
    runner=runpy.run_path(str(R/'Docs/Evidence/Phase16/run.py'));runner['build']('../Phase17/'+label)
    verify=runpy.run_path(str(R/'Docs/Evidence/Phase16/verify.py'));verify['outputs'].__globals__['E']=E
    verify['outputs'].__globals__['save']=lambda name,data:save(label+'-output-manifest.json' if name=='build-output-manifest.json' else name,data)
    print(verify['outputs'](label),flush=True)
def regress(label):
    runner=runpy.run_path(str(R/'Docs/Evidence/Phase15F/run.py'))
    # Retain the existing runner and route only its label to this phase.
    g=runner['run'].__globals__;original_re=g['re']
    class RoutingRegex:
        def fullmatch(self,pattern,value):return original_re.fullmatch(pattern,value.removeprefix('../Phase17/'))
        def __getattr__(self,name):return getattr(original_re,name)
    g['re']=RoutingRegex()
    for method,suffix,marker in runner['SUITES']:
        if suffix not in ('journey','five-region','lifecycle','attack-parry','combat','enemy-parry','combat-audio','polish'):continue
        runner['run'](method,'../Phase17/'+label+'-'+suffix,marker)
if __name__=='__main__':globals()[sys.argv[1]](*sys.argv[2:])
