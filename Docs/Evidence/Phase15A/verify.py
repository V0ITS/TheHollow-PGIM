import pathlib,json,hashlib,re,zipfile,os,struct
r=pathlib.Path('D:/the hollow');e=r/'Docs/Evidence/Phase15A'
def sha(p):
 h=hashlib.sha256()
 with p.open('rb') as f:
  for b in iter(lambda:f.read(1048576),b''):h.update(b)
 return h.hexdigest()
baseline=json.loads((e/'baseline.json').read_text());old={x['path']:x for x in baseline['files']}
allowed={'Assets/_Project/Scripts/UI/Stage01HUD.cs','Assets/_Project/Editor/ThreeRegionChecks.cs','Assets/_Project/Editor/FirstConnectionChecks.cs','Assets/_Project/Editor/ParryAnimationChecks.cs','Assets/_Project/Editor/ComboCombatChecks.cs','Assembly-CSharp.csproj','Assembly-CSharp-Editor.csproj','DEVELOPMENT_PROGRESS.md','.planning/STATE.md','Docs/EXPO_PRESENTATION_ROADMAP.md'}
deleted=[n for n in old if not (r/n).is_file()];changed=[n for n in old if (r/n).is_file() and sha(r/n)!=old[n]['sha256']]
assert not deleted,deleted
assert set(changed)<=allowed,set(changed)-allowed
assert not any(n.endswith(('.unity','.meta','.prefab','.asset','.mat')) for n in changed)
required={'audit-import-02':'HOLLOW_UI15A_AUDIT_OK','ui-final-09':'HOLLOW_UI15A_RUNTIME_OK','three-region-ui-final':'HOLLOW_UI15A_TRAVERSAL_OK','foundation-final':'HOLLOW_ONE_WORLD_14A_POSITIVE_GATES_OK','connection-final':'HOLLOW_14B_RUNTIME_GATES_OK','legacy-final':'HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK','legacy-SetupPlayModeCheck':'HOLLOW_PLAYMODE_OK','legacy-PlayerMovementChecks':'HOLLOW_PHASE2_CHECKS_OK','legacy-DungeonPrototypeChecks':'HOLLOW_DUNGEON_CHECKS_OK','legacy-CombatChecks':'HOLLOW_COMBAT_CHECKS_OK','legacy-EnemyParryChecks':'HOLLOW_ENEMY_PARRY_CHECKS_OK'}
for label,marker in required.items():
 data=json.loads((e/(label+'-result.json')).read_text(encoding='utf-8-sig'));text=(e/(label+'.log')).read_text(errors='replace')
 assert data['exit']==0 and marker in text,label
 assert not re.search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED',text),label
observations=(e/'three-region-ui-final/traversal-ui-observations.txt').read_text()
assert 'forsaken -> drowned -> archive -> drowned -> forsaken' in observations
external=json.loads((r/'Docs/Evidence/Phase14/external-baseline.json').read_text())+json.loads((e/'external-assets.json').read_text())
bad=[x['path'] for x in external if not pathlib.Path(x['path']).is_file() or sha(pathlib.Path(x['path']))!=x['sha256']]
assert not bad,bad
imports=json.loads((e/'imported-assets.json').read_text())
for x in imports:assert sha(r/x['path'])==x['sha256']==sha(pathlib.Path(x['source'])),x['path']
for name,archive in baseline['recovery'].items():
 with zipfile.ZipFile(r/archive) as z:
  assert z.testzip() is None
  assert hashlib.sha256(z.read(name)).hexdigest()==old[name]['sha256']
guids={}
for p in (r/'Assets').rglob('*.meta'):
 match=re.search(r'^guid: ([0-9a-f]{32})$',p.read_text(),re.M);assert match,p
 guid=match.group(1);assert guid not in guids,(p,guids.get(guid));guids[guid]=str(p)
screens=[]
for p in (e/'ui-final-09').glob('*.png'):
 dims=struct.unpack('>II',p.read_bytes()[16:24]);assert dims in [(1920,1080),(1600,900),(1280,720)]
 screens.append(dict(path=p.relative_to(r).as_posix(),dimensions=dims,sha256=sha(p)))
assert len(screens)==23,len(screens)
files=[p for d in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (r/d).rglob('*') if p.is_file()]+[p for p in r.iterdir() if p.is_file()]
added=[dict(path=p.relative_to(r).as_posix(),bytes=p.stat().st_size,sha256=sha(p)) for p in files if p.relative_to(r).as_posix() not in old and p.name not in ('preservation.json','acceptance.json','storage-final.json')]
result=dict(modified=changed,added=added,deleted=deleted,protectedMismatches=[],externalFiles=len(external),externalMismatches=bad,existingGuidChanges=0,existingGameplayYamlChanges=0,uniqueAssetGuids=len(guids),results={k:0 for k in required},rollbackVerified=True,importedFiles=len(imports),importedBytes=sum(x['bytes'] for x in imports),screenshots=screens)
(e/'preservation.json').write_text(json.dumps(result,indent=2))
if (r/'Docs/PHASE15A_DARK_FANTASY_UI_OVERHAUL.md').exists():
 (e/'acceptance.json').write_text(json.dumps(dict(marker='HOLLOW_PHASE15A_DARK_FANTASY_UI_OK',gates=['UI'+str(i) for i in range(1,9)],verificationExit=0,scope='Automated Editor integration, inspected PlayMode captures and preservation. Physical DS4, human artistic/audio acceptance and target Windows performance pending.',results=result['results']),indent=2))
print(json.dumps(dict(changed=changed,added=len(added),externalFiles=len(external),protectedMismatches=[],imports=len(imports),screenshots=len(screens),results=result['results']),indent=2))
