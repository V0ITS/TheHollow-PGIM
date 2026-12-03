"""Pin incomplete journey evidence without inventing missing runtime/focus samples."""
import json,pathlib,re,runpy
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase19';V=runpy.run_path(str(R/'Docs/Evidence/Phase16/verify.py'))
label='qa-journey-02';load=lambda p:json.loads(p.read_text())
launch=load(E/(label+'-launch.json'));timeout=load(E/(label+'-timeout.json'));log=(E/label/'Player.log').read_text(errors='replace')
assert timeout=={'timeout':True,'exit':1}
checks=re.findall(r'^HOLLOW_17_JOURNEY_CHECK (.*)$',log,re.M)
assert len(checks)==4 and checks[-1]=='Archive memory/puzzle physical traversal'
paths=[E/(label+'-launch.json'),E/(label+'-timeout.json'),E/label/'Player.log',E/label/'available-counters.tsv']
data={'status':'OPEN_UNATTRIBUTED','sourceFingerprint':launch['sourceFingerprint'],'timeoutSeconds':1350,'terminatedPlayerExit':1,'completedNormally':False,'successfulChecks':checks,'exceptionInLog':bool(re.search(r'Exception:|HOLLOW_\w+FAILED',log)),'missingEvidence':['runtime-summary.json','runtime-trace.tsv','frames.tsv','process-memory samples (old runner did not persist on timeout)','window/focus samples'],'conclusion':'Reached Sanctum arrival after Archive puzzle; no further check or exception logged before external timeout. No evidence distinguishing suspension, hang or another cause. Not a PASS. No speculative source/settings fix. Retry same executable with read-only external owned-window observation; retain this failure.','hashes':{p.relative_to(R).as_posix():V['sha'](p) for p in paths}}
with (E/'qa-journey-02-investigation.json').open('x') as f:json.dump(data,f,indent=2)
print(json.dumps(data,indent=2))
