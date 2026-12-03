import pathlib,json,hashlib,shutil,datetime
root=pathlib.Path('D:/the hollow'); work=pathlib.Path('D:/HollowOneWorld14'); ev=work/'Evidence'
ev.mkdir(parents=True,exist_ok=True)
def sha(p):
    h=hashlib.sha256()
    with p.open('rb') as f:
        for b in iter(lambda:f.read(1024*1024),b''): h.update(b)
    return h.hexdigest()
assert not (ev/'project-baseline.json').exists(),'Never overwrite baseline'
prior=json.loads((root/'Docs/Evidence/Phase13A1/final-file-hashes.json').read_text())
bad=[v['path'] for v in prior if not (root/v['path']).exists() or sha(root/v['path'])!=v['sha256']]
assert not bad,bad
results={}
for name in ['integrated']+['regression-'+v for v in ['SetupPlayModeCheck','PlayerMovementChecks','DungeonPrototypeChecks','CombatChecks','EnemyParryChecks']]:
    r=json.loads((root/'Docs/Evidence/Phase13A1'/f'{name}-result.json').read_text(encoding='utf-8-sig')); assert r['exit']==0; results[name]=r
assert 'HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK' in results['integrated']['markers']
files=[p for folder in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (root/folder).rglob('*') if p.is_file()]
files += [p for p in root.iterdir() if p.is_file()]
baseline=[]
for p in files:
    rel=p.relative_to(root).as_posix(); h=sha(p); dst=work/'Backup'/rel
    dst.parent.mkdir(parents=True,exist_ok=True); assert not dst.exists(); shutil.copy2(p,dst); assert sha(dst)==h
    baseline.append({'path':rel,'bytes':p.stat().st_size,'sha256':h})
external=[]
for folder in ['D:/THEHOLLOWanimation','D:/THEHOLLOWmonster','D:/THEHOLLOWenvironment']:
    base=pathlib.Path(folder)
    if base.exists():
        external += [{'path':p.as_posix(),'bytes':p.stat().st_size,'sha256':sha(p)} for p in base.rglob('*') if p.is_file()]
for folder in ['Assets','Packages','ProjectSettings']:
    shutil.copytree(work/'Backup'/folder,work/'UnityAudit'/folder)
assert all(sha(root/v['path'])==v['sha256'] for v in baseline)
(ev/'project-baseline.json').write_text(json.dumps(baseline,indent=2))
(ev/'external-baseline.json').write_text(json.dumps(external,indent=2))
(ev/'13A1-verified-results.json').write_text(json.dumps(results,indent=2))
out={'time':datetime.datetime.now().isoformat(),'projectFiles':len(baseline),'projectBytes':sum(v['bytes'] for v in baseline),'externalFiles':len(external),'externalRoots':sorted(set(str(pathlib.Path(v['path']).parent) for v in external)),'priorVerified':len(prior),'priorMismatches':bad,'unstable':0,'backup':'D:/HollowOneWorld14/Backup','isolatedProject':'D:/HollowOneWorld14/UnityAudit'}
(ev/'baseline-result.json').write_text(json.dumps(out,indent=2)); print({k:v for k,v in out.items() if k!='externalRoots'})
