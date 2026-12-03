import pathlib,json,hashlib,re,zipfile,os,csv,statistics
r=pathlib.Path('D:/the hollow');e=r/'Docs/Evidence/Phase15B'
def sha(p):
 h=hashlib.sha256()
 with p.open('rb') as f:
  for b in iter(lambda:f.read(1048576),b''):h.update(b)
 return h.hexdigest()
b=json.loads((e/'baseline.json').read_text());old={x['path']:x for x in b['files']}
allowed={'Assets/_Project/Scripts/Player/PlayerCombat.cs','Assets/_Project/Scripts/Combat/ParrySystem.cs','Assets/_Project/Editor/ComboCombatChecks.cs','Assets/_Project/Editor/WeaponStylesChecks.cs','Assets/_Project/Editor/ParryAnimationChecks.cs','Assets/_Project/Editor/FirstConnectionChecks.cs','Assets/_Project/Editor/ThreeRegionChecks.cs','Assets/_Project/Editor/DarkUIChecks.cs','Assembly-CSharp.csproj','Assembly-CSharp-Editor.csproj','DEVELOPMENT_PROGRESS.md','.planning/STATE.md','.planning/debug/attack-parry-responsiveness.md'}
deleted=[n for n in old if not (r/n).is_file()];changed=[n for n in old if (r/n).is_file() and sha(r/n)!=old[n]['sha256']]
assert not deleted,deleted
assert set(changed)<=allowed,set(changed)-allowed
assert not any(n.endswith(('.unity','.meta','.prefab','.asset','.mat','.fbx','.inputactions')) for n in changed)
for x in json.loads((e/'regression-source-freeze.json').read_text()):assert sha(r/x['path'])==x['sha256'],('source changed during regressions',x['path'])
required={'baseline-02':'HOLLOW_15B_BASELINE_OK','focused-final-02':'HOLLOW_15B_FOCUSED_OK','combat':'HOLLOW_COMBAT_CHECKS_OK','enemy-parry':'HOLLOW_ENEMY_PARRY_CHECKS_OK','foundation':'HOLLOW_ONE_WORLD_14A_POSITIVE_GATES_OK','connection':'HOLLOW_14B_RUNTIME_GATES_OK','three-region':'HOLLOW_14C_RUNTIME_GATES_OK','dark-ui':'HOLLOW_UI15A_RUNTIME_OK','integrated-legacy':'HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK'}
results={};warnings={}
for label,marker in required.items():
 data=json.loads((e/(label+'-result.json')).read_text(encoding='utf-8-sig'));text=(e/(label+'.log')).read_text(errors='replace')
 assert data['exit']==0 and marker in text,(label,marker)
 assert not re.search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED',text),label
 warnings[label]=sorted(set(line for line in text.splitlines() if re.search(r'warning CS\d+',line)))
 assert all('EnemyVisualChecks.cs(84,' in line and 'warning CS0618' in line for line in warnings[label]),(label,warnings[label])
 results[label]=data['exit']
external=json.loads((r/'Docs/Evidence/Phase14/external-baseline.json').read_text())+json.loads((r/'Docs/Evidence/Phase15A/external-assets.json').read_text())
bad=[x['path'] for x in external if not pathlib.Path(x['path']).is_file() or sha(pathlib.Path(x['path']))!=x['sha256']]
assert not bad,bad
with zipfile.ZipFile(e/'rollback-source.zip') as z:
 assert z.testzip() is None
 for n in b['recovery']:assert hashlib.sha256(z.read(n)).hexdigest()==old[n]['sha256'],n
guids={}
for p in (r/'Assets').rglob('*.meta'):
 match=re.search(r'^guid: ([0-9a-f]{32})$',p.read_text(),re.M);assert match,p
 guid=match.group(1);assert guid not in guids,(p,guids.get(guid));guids[guid]=str(p)
files=[p for d in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (r/d).rglob('*') if p.is_file()]+[p for p in r.iterdir() if p.is_file()]
added=[p.relative_to(r).as_posix() for p in files if p.relative_to(r).as_posix() not in old]
assert all(n.startswith('Docs/Evidence/Phase15B/') or n in ['Assets/_Project/Editor/AttackParryChecks.cs','Assets/_Project/Editor/AttackParryChecks.cs.meta','Docs/PHASE15B_ATTACK_PARRY_CANCEL.md'] for n in added),added
timings={}
for run in ['baseline-02','focused-final-02']:
 rows=list(csv.DictReader((e/run/'timings.tsv').open(),delimiter='\t'));assert len(rows)==32
 timings[run]={'accepted':sum(x['result']=='accepted' for x in rows),'discarded':sum(x['result']=='discarded' for x in rows)}
 for group in ['recovery','idle-movement']:
  selected=[x for x in rows if ('recovery' in x['case'])==(group=='recovery') and x['result']=='accepted']
  timings[run][group]={}
  for col in ['received_state_wall_ms','received_actual_pose_wall_ms','received_state_sim_ms','received_actual_pose_sim_ms']:
   values=[float(x[col]) for x in selected];timings[run][group][col]=dict(min=min(values),median=statistics.median(values),max=max(values)) if values else None
assert timings['baseline-02']['discarded']==16 and timings['focused-final-02']['accepted']==32
(e/'timing-summary.json').write_text(json.dumps(timings,indent=2))
result=dict(modified=changed,modifiedHashes=[dict(path=n,before=old[n]['sha256'],after=sha(r/n)) for n in changed],added=added,deleted=deleted,protectedMismatches=[],protectedFileCount=len(old)-len(changed),externalFiles=len(external),externalMismatches=bad,existingGuidChanges=0,protectedSerializedChanges=0,uniqueAssetGuids=len(guids),results=results,existingDeprecationWarnings=warnings,rollbackVerified=True,rollbackBytes=(e/'rollback-source.zip').stat().st_size)
(e/'preservation.json').write_text(json.dumps(result,indent=2))
(e/'acceptance.json').write_text(json.dumps(dict(marker='HOLLOW_PHASE15B_ATTACK_PARRY_CANCEL_OK',verificationExit=0,scope='Automated Editor tests and preservation only; human motion/device/target build acceptance pending.',results=results),indent=2))
total=sum(p.stat().st_size for base,dirs,files in os.walk(r) for p in [pathlib.Path(base)/n for n in files]);size=sum(p.stat().st_size for p in e.rglob('*') if p.is_file())
(e/'storage-final.json').write_text(json.dumps(dict(baselineBytes=b['totalBytes'],currentBytes=total,deltaBytes=total-b['totalBytes'],phaseEvidenceBytes=size,rollbackBytes=(e/'rollback-source.zip').stat().st_size,deletedFiles=[],note='Snapshot includes regenerated Unity cache and regression captures; not build-size or RAM measurement.'),indent=2))
print(json.dumps(result,indent=2));print(json.dumps(timings,indent=2));print('HOLLOW_PHASE15B_ATTACK_PARRY_CANCEL_OK')
