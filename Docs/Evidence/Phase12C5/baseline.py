import pathlib,json,hashlib,shutil,datetime
root=pathlib.Path('D:/the hollow');work=pathlib.Path('D:/HollowAtmosphere12C5');ev=work/'Evidence';ev.mkdir(parents=True,exist_ok=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
assert not (ev/'project-baseline.json').exists(),'Never overwrite protected baseline'
prior=json.loads((root/'Docs/Evidence/Phase12C4/final-file-hashes.json').read_text())
bad=[v['path'] for v in prior if v['path'].startswith(('Assets/','Packages/','ProjectSettings/')) and sha(root/v['path'])!=v['sha256']]
assert not bad,bad
results={}
for name in ['gate1-final','gate2','gate3','gate4','gate5-runtime4','integrated']+['regression-'+v for v in ['SetupPlayModeCheck','PlayerMovementChecks','DungeonPrototypeChecks','CombatChecks','EnemyParryChecks']]:
 data=(root/'Docs/Evidence/Phase12C4'/f'{name}-result.json').read_bytes();r=json.loads(data.decode('utf-16' if data.startswith(b'\xff\xfe') else 'utf-8-sig'));assert r['exit']==0;results[name]=r
assert 'HOLLOW_LIVING_DUNGEON_12C4_CHECKS_OK' in results['integrated']['markers']
files=[p for folder in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (root/folder).rglob('*') if p.is_file()]+[root/'DEVELOPMENT_PROGRESS.md'];baseline=[]
for p in files:
 rel=p.relative_to(root).as_posix();h=sha(p);dst=work/'Backup'/rel;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,dst);assert sha(dst)==h;baseline.append({'path':rel,'sha256':h})
external=[{'path':p.as_posix(),'bytes':p.stat().st_size,'sha256':sha(p)} for folder in ['D:/THEHOLLOWenvironment','D:/THEHOLLOWmonster'] for p in pathlib.Path(folder).rglob('*') if p.is_file()]
assert all(sha(root/v['path'])==v['sha256'] for v in baseline)
(ev/'project-baseline.json').write_text(json.dumps(baseline,indent=2));(ev/'external-baseline.json').write_text(json.dumps(external,indent=2));(ev/'12C4-verified-results.json').write_text(json.dumps(results,indent=2))
out={'time':datetime.datetime.now().isoformat(),'projectFiles':len(baseline),'externalFiles':len(external),'priorMismatches':bad,'unstable':0};(ev/'baseline-result.json').write_text(json.dumps(out,indent=2));print(out)
