"""Technical handoff only; never changes global acceptance or GDD."""
import hashlib,json,pathlib,runpy
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase19'
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def load(p): return json.loads(p.read_text())
harness=runpy.run_path(str(E/'191-runtime-diagnostic.py'))
inventory=harness['concurrent_check']()
analysis=load(E/'191-technical-analysis.json')
verified=0
for name in ('191-focus-01-result.json','191-sanctum-01-result.json','191-technical-analysis.json'):
 for path,digest in load(E/name)['hashes'].items():
  assert sha(R/path)==digest,path
  verified+=1
assert load(E/'191-harness-selftest-final.json')['scriptSHA256']==sha(E/'191-runtime-diagnostic.py')
assert all(load(E/'191-harness-selftest-final.json')['checks'].values())
b=load(E/'191-baseline.json');V=runpy.run_path(str(R/'Docs/Evidence/Phase16/verify.py'))
assert V['source']()==b['source'] and V['fingerprint']()==b['sourceFingerprint']
assert sha(E/'acceptance-closing-check.json')==b['priorClosingSHA256']
preservation=load(E/'191-preservation-final.json');assert preservation['status']=='PASS'
files=[p for p in E.rglob('*') if p.is_file() and any(part.startswith('191-') or part.startswith('191_') for part in p.relative_to(E).parts)]
files=[p for p in files if '__pycache__' not in p.parts and p.name!='191-technical-handoff.json']
data={'status':'INVESTIGATION_BOUNDED_COMPLETE_GATES_REMAIN_BLOCKED',
      'sourceFingerprint':V['fingerprint'](),'historicalJourney02':'OPEN_UNATTRIBUTED',
      'focusExperiment':'INVALID_FOREGROUND_NOT_ACQUIRED',
      'scopedJourney':'PROGRESS_OBSERVED_NOT_HISTORICAL_RESOLUTION',
      'historical1816ms':'OPEN_UNATTRIBUTED','journey03frame22125':'OPEN_UNATTRIBUTED',
      'recommendedGates':{'runtimeStability':'BLOCKED','performanceInvestigation':'BLOCKED'},
      'verifiedReferencedHashes':verified,'processInventory':inventory,'preservation':preservation,
      'finalScriptRuntimeRerun':False,'finalScriptPredicateTests':13,
      'globalDocsGDD':'parent owned; technical work changes no design','phase20Started':False,
      'hashes':{p.relative_to(R).as_posix():sha(p) for p in files}}
with (E/'191-technical-handoff.json').open('x',encoding='utf-8') as f:json.dump(data,f,indent=2)
print('191 TECHNICAL HANDOFF: hashes verified',verified,'files pinned',len(files),'gates remain BLOCKED')
