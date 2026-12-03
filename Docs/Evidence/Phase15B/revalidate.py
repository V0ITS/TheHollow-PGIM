"""Supplemental current-workspace audit; never overwrites historical acceptance."""
import pathlib, json, hashlib, os, sys, datetime, re, csv, statistics
R = pathlib.Path('D:/the hollow'); E = R/'Docs/Evidence/Phase15B'
PREFIX = 'revalidation-20261030'
ALLOWED = {'Assets/_Project/Editor/'+n+'.cs' for n in ['AttackParryChecks','ParryAnimationChecks','ComboCombatChecks','FirstConnectionChecks','ThreeRegionChecks','DarkUIChecks']}
ALLOWED |= {'Docs/Evidence/Phase15B/run.ps1','Docs/Evidence/Phase15B/revalidate.py','Docs/PHASE15B_ATTACK_PARRY_CANCEL.md','DEVELOPMENT_PROGRESS.md','.planning/STATE.md','.planning/debug/attack-parry-responsiveness.md'}
# Inspection found these integrated legacy suites unconditionally encode images.
# Only their capture helpers gain the same scoped opt-out; assertions stay intact.
ALLOWED |= {'Assets/_Project/Editor/'+n+'.cs' for n in ['HumanoidAnimationChecks','EnemyVisualChecks','EnemyVarietyChecks','LivingDungeonChecks','AtmosphereChecks']}
def sha(p):
 h=hashlib.sha256()
 with p.open('rb') as f:
  for b in iter(lambda:f.read(1048576),b''): h.update(b)
 return h.hexdigest()
def inventory():
 return {p.relative_to(R).as_posix():{'bytes':p.stat().st_size,'sha256':sha(p)} for d in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (R/d).rglob('*') if p.is_file()} | {p.name:{'bytes':p.stat().st_size,'sha256':sha(p)} for p in R.iterdir() if p.is_file()}
def write(name,data): (E/(PREFIX+'-'+name+'.json')).write_text(json.dumps(data,indent=2))
def total(): return sum((pathlib.Path(base)/n).stat().st_size for base,ds,fs in os.walk(R) for n in fs)
mode=sys.argv[1]
if mode=='baseline':
 assert not (E/(PREFIX+'-baseline.json')).exists()
 write('baseline',{'timestamp':datetime.datetime.now().isoformat(),'files':inventory(),'totalBytes':total(),'allowed':sorted(ALLOWED)})
 print('Fresh protected baseline saved; includes existing Phase15B evidence and newer user documents.')
elif mode=='freeze':
 assert not (E/(PREFIX+'-source-freeze.json')).exists()
 write('source-freeze',{p.relative_to(R).as_posix():sha(p) for p in (R/'Assets').rglob('*.cs')})
 print('Current C# source frozen before regressions.')
elif mode=='verify':
 b=json.loads((E/(PREFIX+'-baseline.json')).read_text()); now=inventory(); old=b['files']
 deleted=sorted(set(old)-set(now)); changed=sorted(n for n in old if n in now and old[n]['sha256']!=now[n]['sha256']); added=sorted(set(now)-set(old))
 assert not deleted, deleted
 assert set(changed)<=ALLOWED, set(changed)-ALLOWED
 assert all(n.startswith('Docs/Evidence/Phase15B/'+PREFIX) for n in added), added
 assert not any(n.endswith(('.meta','.unity','.asset','.prefab','.fbx','.inputactions')) for n in changed)
 freeze=json.loads((E/(PREFIX+'-source-freeze.json')).read_text())
 assert set(freeze)=={p.relative_to(R).as_posix() for p in (R/'Assets').rglob('*.cs')},'C# inventory changed after freeze'
 assert all(sha(R/n)==h for n,h in freeze.items()),'C# changed after freeze'
 required={'focused':'HOLLOW_15B_FOCUSED_OK','combat':'HOLLOW_COMBAT_CHECKS_OK','enemy-parry':'HOLLOW_ENEMY_PARRY_CHECKS_OK','foundation':'HOLLOW_ONE_WORLD_14A_POSITIVE_GATES_OK','connection':'HOLLOW_14B_RUNTIME_GATES_OK','three-region':'HOLLOW_14C_RUNTIME_GATES_OK','dark-ui':'HOLLOW_UI15A_RUNTIME_OK','integrated-legacy':'HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK'}
 results={}; warnings={}
 for label,marker in required.items():
  name=PREFIX+'-'+label; data=json.loads((E/(name+'-result.json')).read_text(encoding='utf-8-sig')); text=(E/(name+'.log')).read_text(errors='replace')
  assert data['exit']==0 and data['noCapture'] and marker in text,(label,marker)
  assert not re.search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED',text),label
  warnings[label]=sorted(set(line for line in text.splitlines() if re.search(r'warning CS\d+',line)))
  assert all('EnemyVisualChecks.cs(84,' in line and 'warning CS0618' in line for line in warnings[label]),warnings[label]
  results[label]=data
 focused=(E/(PREFIX+'-focused.log')).read_text(errors='replace')
 for weapon in ['RustySword','Greatsword','BattleAxe','GuardianBlade']: assert '15B_STYLE_PASS '+weapon in focused,weapon
 for scenario in ['consume','early-expired','stall-expired','pause','stun','death','reset','disable','input-disable','suppression','weapon-switch']: assert '15B_BUFFER_PASS '+scenario in focused,scenario
 assert '15B_LIFECYCLE_PASS' in focused and '15B_EXTENDED_PASS buffered=4 rejected=4' in focused
 integrated=(E/(PREFIX+'-integrated-legacy.log')).read_text(errors='replace')
 for marker in ['HOLLOW_PARRY_PRESENTATION_ASSERTIONS_OK captures=skipped','HOLLOW_COMBO_COMBAT_CHECKS_OK','HOLLOW_WEAPON_STYLES_CHECKS_OK','HOLLOW_CORE_ACCEPTANCE_CHECKS_OK','HOLLOW_CONNECTED_WORLD_12C6_CHECKS_OK','HOLLOW_RPG_CHECKS_OK','HOLLOW_MEMORY_CHECKS_OK']+['HOLLOW_STAGE0'+str(i)+'_CHECKS_OK' for i in range(1,6)]: assert marker in integrated,marker
 external=json.loads((R/'Docs/Evidence/Phase14/external-baseline.json').read_text())+json.loads((R/'Docs/Evidence/Phase15A/external-assets.json').read_text())
 assert all(pathlib.Path(x['path']).is_file() and sha(pathlib.Path(x['path']))==x['sha256'] for x in external),'external mismatch'
 guids={}
 for p in (R/'Assets').rglob('*.meta'):
  m=re.search(r'^guid: ([0-9a-f]{32})$',p.read_text(),re.M); assert m,p
  assert m[1] not in guids,p; guids[m[1]]=str(p)
 timing={}
 for name in ['baseline-02',PREFIX+'-focused']:
  rows=list(csv.DictReader((E/name/'timings.tsv').open(),delimiter='\t')); assert len(rows)==32
  timing[name]={'accepted':sum(x['result']=='accepted' for x in rows),'recoveryAccepted':sum(x['result']=='accepted' and 'recovery' in x['case'] for x in rows)}
  timing[name]['ranges']={k:[min(v),max(v)] for k in rows[0] if k.endswith('_ms') and (v:=[float(x[k]) for x in rows if x[k]!='NA'])}
  accepted=[x for x in rows if x['result']=='accepted']
  timing[name]['statePoseDerivedRanges']={clock:[min(v),max(v)] for clock in ['sim','wall'] if (v:=[round(float(x['received_actual_pose_'+clock+'_ms'])-float(x['received_state_'+clock+'_ms']),3) for x in accepted])}
 assert timing['baseline-02']['recoveryAccepted']==0 and timing[PREFIX+'-focused']['recoveryAccepted']==16
 extended=list(csv.DictReader((E/(PREFIX+'-focused')/'timings-extended.tsv').open(),delimiter='\t'))
 assert len(extended)==8
 groups={}
 for group in ['buffered','rejected']:
  rows=[x for x in extended if x['result']==group]; assert len(rows)==4
  groups[group]={'count':len(rows),'ranges':{k:[min(v),max(v)] for k in rows[0] if k.endswith('_ms') and (v:=[float(x[k]) for x in rows if x[k]!='NA'])}}
  if group=='rejected': assert all(x['input_state_sim_ms']=='NA' and x['state_pose_sim_ms']=='NA' and x['total_sim_ms']=='NA' for x in rows)
  else:
   for x in rows:
    assert 0<float(x['buffer_wait_sim_ms'])<=100.1 and 0<=float(x['state_pose_sim_ms'])<60,x
    for clock in ['sim','wall']: assert abs(float(x['total_'+clock+'_ms'])-float(x['input_state_'+clock+'_ms'])-float(x['state_pose_'+clock+'_ms']))<.004,x
 assert not any(n.lower().endswith(('.png','.mp4','.zip','.jpg')) for n in added),'Unexpected new capture/archive'
 report={'timestamp':datetime.datetime.now().isoformat(),'results':results,'modified':changed,'modifiedHashes':{n:{'before':old[n]['sha256'],'after':now[n]['sha256']} for n in changed},'added':added,'deleted':deleted,'protectedUnchanged':len(old)-len(changed),'externalUnchanged':len(external),'uniqueGuids':len(guids),'sourceFreezeCount':len(freeze),'warnings':warnings,'immediateTimings':timing,'extendedTimings':groups,'historicalBaseline':'baseline-02 is old-code evidence, NOT freshly rerun. No old-code buffered/rejected extended samples exist.','captureScope':'Current regression gameplay assertions rerun; purely image/video generation suppressed. Historical captures retained byte-identically.','newEvidenceBytes':sum(now[n]['bytes'] for n in added),'baselineTotalBytes':b['totalBytes'],'currentTotalBytes':total(),'deletedBytes':0,'manualPending':['motion/control feel','physical DS4','Windows build/target profiling']}
 report['explicitAllowedEdits']=sorted(ALLOWED)
 report['newEvidenceBytesNote']='newEvidenceBytes is the added-file snapshot before result rewrite, excluding verifier already present in fresh baseline. finalPrefixEvidenceBytes includes final result; add verifierBytes for all newly introduced evidence/tool bytes. Modified pre-existing runner excluded.'
 write('result',report)
 for _ in range(3):
  report['finalPrefixEvidenceBytes']=sum(p.stat().st_size for p in E.rglob('*') if p.is_file() and p.relative_to(E).parts[0].startswith(PREFIX))
  report['verifierBytes']=(E/'revalidate.py').stat().st_size
  report['totalCurrentPhaseEvidenceBytes']=sum(p.stat().st_size for p in E.rglob('*') if p.is_file())
  write('result',report)
 print(json.dumps(report,indent=2)); print('HOLLOW_PHASE15B_ATTACK_PARRY_CANCEL_OK')
