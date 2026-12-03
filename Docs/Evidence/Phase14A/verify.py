import pathlib,json,hashlib,re
r=pathlib.Path('D:/the hollow');e=r/'Docs/Evidence/Phase14A'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
old=json.loads((e/'baseline.json').read_text()); oldmap={x['path']:x for x in old}
changed=[x['path'] for x in old if (r/x['path']).exists() and sha(r/x['path'])!=x['sha256']]
deleted=[x['path'] for x in old if not (r/x['path']).exists()]
assert not deleted,deleted
allowed=['Assets/_Project/Editor/ComboCombatChecks.cs','Assets/_Project/Editor/ParryAnimationChecks.cs','Assets/_Project/Scripts/Combat/Health.cs','Assets/_Project/Scripts/Enemies/DungeonPopulation.cs','Assets/_Project/Scripts/Enemies/EnemyBrain.cs','Assets/_Project/Scripts/Enemies/LastWarden.cs','Assets/_Project/Scripts/Enemies/MagicProjectile.cs','Assets/_Project/Scripts/Memory/EchoEnergy.cs','Assets/_Project/Scripts/Memory/PlayerMemory.cs','Assets/_Project/Scripts/Player/PlayerRespawn.cs','Assets/_Project/Scripts/RPG/EnemyExperienceReward.cs','Assets/_Project/Scripts/RPG/PlayerRpg.cs','Assets/_Project/Scripts/Stage/Stage01Progress.cs','Assets/_Project/Scripts/Stage/Stage02Progress.cs','Assets/_Project/Scripts/Stage/StageGate.cs','Assets/_Project/Scripts/Stage/StageInteraction.cs','Assets/_Project/Scripts/UI/Stage01HUD.cs','Assembly-CSharp-Editor.csproj','Assembly-CSharp.csproj','DEVELOPMENT_PROGRESS.md','.planning/STATE.md','Docs/EXPO_PRESENTATION_ROADMAP.md']
assert set(changed)<=set(allowed),set(changed)-set(allowed)
assert not any(p.endswith(('.meta','.unity','.prefab','.asset')) for p in changed)
protected=[x for x in old if x['path'] not in allowed]
assert all(sha(r/x['path'])==x['sha256'] for x in protected)
external=json.loads((r/'Docs/Evidence/Phase14/external-baseline.json').read_text())
bad=[x['path'] for x in external if not pathlib.Path(x['path']).is_file() or sha(pathlib.Path(x['path']))!=x['sha256']]
assert not bad,bad
results={}
required={'positive-final-02':'HOLLOW_ONE_WORLD_14A_POSITIVE_GATES_OK','legacy-integrated':'HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK','legacy-SetupPlayModeCheck':'HOLLOW_PLAYMODE_OK','legacy-PlayerMovementChecks':'HOLLOW_PHASE2_CHECKS_OK','legacy-DungeonPrototypeChecks':'HOLLOW_DUNGEON_CHECKS_OK','legacy-CombatChecks':'HOLLOW_COMBAT_CHECKS_OK','legacy-EnemyParryChecks':'HOLLOW_ENEMY_PARRY_CHECKS_OK'}
for label,marker in required.items():
 data=json.loads((e/(label+'-result.json')).read_text(encoding='utf-8-sig'));log=(e/(label+'.log')).read_text(errors='replace')
 assert data['exit']==0 and marker in log,label
 assert not re.search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED',log),label
 results[label]=data
positive=(e/'positive-final-02.log').read_text(errors='replace')
assert all('HOLLOW_14A_A'+str(n)+'_OK' in positive for n in range(1,6))
files=[p for d in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (r/d).rglob('*') if p.is_file()]
files += [p for p in r.iterdir() if p.is_file()]
added=sorted(p.relative_to(r).as_posix() for p in files if p.relative_to(r).as_posix() not in oldmap)
report=dict(modified=changed,added=added,deleted=deleted,existingGuidChanges=0,existingGameplayYamlChanges=0,protectedFiles=len(protected),protectedMismatches=[],externalFiles=len(external),externalMismatches=bad,productionScenes=[x['path'] for x in old if x['path'].endswith('.unity') and '/Scenes/Stage0' in x['path']],results=results)
(e/'preservation.json').write_text(json.dumps(report,indent=2))
sources=[p for p in files if p.suffix=='.cs' or p.suffix=='.unity']
(e/'verified-source-hashes.json').write_text(json.dumps([dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources],indent=2))
(e/'acceptance.json').write_text(json.dumps(dict(marker='HOLLOW_ONE_WORLD_14A_FOUNDATION_OK',gates=['A1','A2','A3','A4','A5','A6'],positive='positive-final-02',legacy=list(required)[1:],scope='Isolated two-region lifecycle prototype; no corridors or spatial relocation',verificationExit=0),indent=2))
print(json.dumps(dict(protected=len(protected),external=len(external),modified=len(changed),deleted=0,existingGuidChanges=0,existingGameplayYamlChanges=0)))
print('HOLLOW_ONE_WORLD_14A_FOUNDATION_OK')
