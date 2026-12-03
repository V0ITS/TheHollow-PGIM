import pathlib,json,hashlib,re,zipfile
r=pathlib.Path('D:/the hollow');e=r/'Docs/Evidence/Phase14B'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
old=json.loads((e/'baseline.json').read_text());oldmap={x['path']:x for x in old}
allowed=['Assets/_Project/Editor/ComboCombatChecks.cs','Assets/_Project/Editor/ParryAnimationChecks.cs','Assets/_Project/Scripts/AI/EncounterNavigation.cs','Assets/_Project/Scripts/Combat/Checkpoint.cs','Assets/_Project/Scripts/Enemies/DungeonPopulation.cs','Assets/_Project/Scripts/Enemies/EnemyBrain.cs','Assets/_Project/Scripts/Memory/MemoryEchoPickup.cs','Assets/_Project/Scripts/Stage/Stage01WorldBinding.cs','Assets/_Project/Scripts/Stage/Stage02WorldBinding.cs','Assets/_Project/Scripts/UI/Stage01HUD.cs','Assembly-CSharp-Editor.csproj','Assembly-CSharp.csproj','DEVELOPMENT_PROGRESS.md','.planning/STATE.md','Docs/EXPO_PRESENTATION_ROADMAP.md']
deleted=[x['path'] for x in old if not (r/x['path']).is_file()]
changed=[x['path'] for x in old if (r/x['path']).is_file() and sha(r/x['path'])!=x['sha256']]
assert not deleted,deleted
assert set(changed)<=set(allowed),set(changed)-set(allowed)
assert not any(p.endswith(('.meta','.unity','.prefab','.asset')) for p in changed)
external=json.loads((r/'Docs/Evidence/Phase14/external-baseline.json').read_text())
bad=[x['path'] for x in external if not pathlib.Path(x['path']).is_file() or sha(pathlib.Path(x['path']))!=x['sha256']]
assert not bad,bad
required={'connection-final-17':'HOLLOW_14B_RUNTIME_GATES_OK','foundation-regression':'HOLLOW_ONE_WORLD_14A_POSITIVE_GATES_OK','legacy-integrated-02':'HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK','legacy-SetupPlayModeCheck':'HOLLOW_PLAYMODE_OK','legacy-PlayerMovementChecks':'HOLLOW_PHASE2_CHECKS_OK','legacy-DungeonPrototypeChecks':'HOLLOW_DUNGEON_CHECKS_OK','legacy-CombatChecks':'HOLLOW_COMBAT_CHECKS_OK','legacy-EnemyParryChecks':'HOLLOW_ENEMY_PARRY_CHECKS_OK'}
for label,marker in required.items():
 data=json.loads((e/(label+'-result.json')).read_text(encoding='utf-8-sig'));log=(e/(label+'.log')).read_text(errors='replace')
 assert data['exit']==0 and marker in log,label
 assert not re.search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED',log),label
log=(e/'connection-final-17.log').read_text()
assert all('HOLLOW_14B_B'+str(i)+'_OK' in log for i in range(1,8))
with zipfile.ZipFile(e/'rollback-source.zip') as z:
 assert z.testzip() is None
 assert all(hashlib.sha256(z.read(name)).hexdigest()==oldmap[name]['sha256'] for name in z.namelist())
files=[p for d in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (r/d).rglob('*') if p.is_file()]+[p for p in r.iterdir() if p.is_file()]
added=sorted(p.relative_to(r).as_posix() for p in files if p.relative_to(r).as_posix() not in oldmap)
report=dict(modified=changed,added=added,deleted=deleted,protectedFiles=sum(x['path'] not in allowed for x in old),protectedMismatches=[],externalFiles=len(external),externalMismatches=bad,existingGuidChanges=0,existingGameplayYamlChanges=0,originalScenes=[x['path'] for x in old if '/Scenes/Stage0' in x['path'] and x['path'].endswith('.unity')],rollbackVerified=True,results={label:0 for label in required})
(e/'preservation.json').write_text(json.dumps(report,indent=2))
sources=[p for p in files if p.suffix in ('.cs','.unity','.prefab','.asset') and p.is_relative_to(r/'Assets/_Project')]
(e/'verified-source-hashes.json').write_text(json.dumps([dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources],indent=2))
marker='HOLLOW_ONE_WORLD_14B_FIRST_CONNECTION_OK'
(e/'acceptance.json').write_text(json.dumps(dict(marker=marker,gates=['B'+str(i) for i in range(1,9)],positive='connection-final-17',results={label:0 for label in required},scope='Derived production Forsaken Gate and Drowned Halls, real input walking and backtracking; Editor prototype only; manual acceptance pending; Regions3-5 not integrated',verificationExit=0),indent=2))
print(json.dumps({k:v for k,v in report.items() if k not in ('modified','added','results')},indent=2));print(marker)
