import pathlib,json,hashlib,re,zipfile,os,collections
r=pathlib.Path('D:/the hollow');e=r/'Docs/Evidence/Phase14C'
def sha(p):
 h=hashlib.sha256()
 with p.open('rb') as f:
  for b in iter(lambda:f.read(1048576),b''):h.update(b)
 return h.hexdigest()
baseline=json.loads((e/'baseline.json').read_text());old={x['path']:x for x in baseline['files']}
allowed={'Assets/_Project/Scripts/Stage/Stage03Progress.cs','Assets/_Project/Scripts/World/WorldRegion.cs','Assets/_Project/Editor/FirstConnectionChecks.cs','Assets/_Project/Editor/ParryAnimationChecks.cs','Assets/_Project/Editor/ComboCombatChecks.cs','Assembly-CSharp.csproj','Assembly-CSharp-Editor.csproj','DEVELOPMENT_PROGRESS.md','.planning/STATE.md','Docs/EXPO_PRESENTATION_ROADMAP.md','Docs/Evidence/Phase14C/run.ps1'}
deleted=[n for n in old if not (r/n).is_file()];changed=[n for n in old if (r/n).is_file() and sha(r/n)!=old[n]['sha256']]
assert not deleted,deleted
assert set(changed)<=allowed,set(changed)-allowed
assert not any(n.endswith(('.unity','.meta','.prefab','.asset','.mat')) for n in changed)
required={'baseline-scene-audit':'HOLLOW_14C_C1_SCENE_AUDIT_OK','three-region-final-08':'HOLLOW_14C_RUNTIME_GATES_OK','foundation-regression':'HOLLOW_ONE_WORLD_14A_POSITIVE_GATES_OK','connection-regression':'HOLLOW_14B_RUNTIME_GATES_OK','legacy-integrated':'HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK','legacy-SetupPlayModeCheck':'HOLLOW_PLAYMODE_OK','legacy-PlayerMovementChecks':'HOLLOW_PHASE2_CHECKS_OK','legacy-DungeonPrototypeChecks':'HOLLOW_DUNGEON_CHECKS_OK','legacy-CombatChecks':'HOLLOW_COMBAT_CHECKS_OK','legacy-EnemyParryChecks':'HOLLOW_ENEMY_PARRY_CHECKS_OK'}
for label,marker in required.items():
 data=json.loads((e/(label+'-result.json')).read_text(encoding='utf-8-sig'));text=(e/(label+'.log')).read_text(errors='replace')
 assert data['exit']==0 and marker in text,label
 assert not re.search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED',text),label
external=json.loads((r/'Docs/Evidence/Phase14/external-baseline.json').read_text())
bad=[x['path'] for x in external if not pathlib.Path(x['path']).is_file() or sha(pathlib.Path(x['path']))!=x['sha256']]
assert not bad,bad
for path in ['Docs/Evidence/Phase14A/rollback-source.zip','Docs/Evidence/Phase14B/rollback-source.zip','Docs/Evidence/Phase14C/rollback-routing-source.zip']:
 with zipfile.ZipFile(r/path) as z:assert z.testzip() is None
for name,archive in baseline['recovery'].items():
 with zipfile.ZipFile(r/archive) as z:assert hashlib.sha256(z.read(name)).hexdigest()==old[name]['sha256']
with zipfile.ZipFile(e/'rollback-routing-source.zip') as z:
 for name in z.namelist():assert hashlib.sha256(z.read(name)).hexdigest()==old[name]['sha256']
# Original metadata is immutable; new GUIDs must be unique and nonempty.
guids={}
for p in (r/'Assets').rglob('*.meta'):
 match=re.search(r'^guid: ([0-9a-f]{32})$',p.read_text(),re.M)
 assert match,p
 guid=match.group(1);assert guid not in guids,(p,guids.get(guid));guids[guid]=str(p)
files=[p for d in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (r/d).rglob('*') if p.is_file()]+[p for p in r.iterdir() if p.is_file()]
added=[dict(path=p.relative_to(r).as_posix(),bytes=p.stat().st_size,sha256=sha(p)) for p in files if p.relative_to(r).as_posix() not in old and p.name not in ('preservation.json','acceptance.json','storage-final.json')]
result=dict(modified=changed,added=added,deleted=deleted,protectedMismatches=[],externalFiles=len(external),externalMismatches=bad,existingGuidChanges=0,existingGameplayYamlChanges=0,uniqueAssetGuids=len(guids),results={k:0 for k in required},rollbackVerified=True)
(e/'preservation.json').write_text(json.dumps(result,indent=2))
marker='HOLLOW_ONE_WORLD_14C_THREE_REGIONS_OK'
(e/'acceptance.json').write_text(json.dumps(dict(marker=marker,gates=['C'+str(i) for i in range(1,9)],positive='three-region-final-08',results=result['results'],verificationExit=0,scope='Three real production-derived regions, continuous automated walking/backtracking; Editor prototype, manual acceptance pending; regions4/5 not integrated'),indent=2))
print(json.dumps(dict(changed=changed,added=len(added),externalFiles=len(external),mismatches=bad,results=result['results']),indent=2));print(marker)
