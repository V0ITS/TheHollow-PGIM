import pathlib,json,hashlib,shutil
w=pathlib.Path('D:/HollowMonsterAudit12C1');e=w/'Evidence';game=pathlib.Path('D:/the hollow');root=pathlib.Path('D:/THEHOLLOWmonster');out=game/'Docs/Evidence/Phase12C1'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
b=json.loads((e/'game-baseline.json').read_text());now={str(p):sha(p) for folder in ['Assets','Packages','ProjectSettings'] for p in (game/folder).rglob('*') if p.is_file()}
inv=json.loads((e/'external-inventory.json').read_text());external={x['path']:x['sha256'] for x in inv};current={str(p.relative_to(root)):sha(p) for p in root.rglob('*') if p.is_file()}
def compare(a,b):return dict(baseline=len(a),current=len(b),changed=[p for p in a if p in b and a[p]!=b[p]],removed=[p for p in a if p not in b],added=[p for p in b if p not in a])
result=dict(game=compare(b,now),external=compare(external,current));(e/'preservation-result.json').write_text(json.dumps(result,indent=2));print(json.dumps(result,indent=2))
assert all(not r[k] for r in result.values() for k in ['changed','removed','added']), 'Preservation mismatch needs investigation'
for p in e.iterdir():
 if p.is_file():shutil.copyfile(p,out/p.name)
shutil.copytree(e/'Captures',out/'Captures',dirs_exist_ok=True)
code=out/'AuditTools';code.mkdir(exist_ok=True)
for p in w.glob('*.py'):shutil.copyfile(p,code/p.name)
for p in (w/'UnityAudit/Assets/Editor').glob('*'):
 if p.suffix in ['.cs','.shader']:shutil.copyfile(p,code/p.name)
manifest={str(p.relative_to(out)):sha(p) for p in out.rglob('*') if p.is_file() and p.name!='evidence-manifest.json'}
(out/'evidence-manifest.json').write_text(json.dumps(manifest,indent=2));print('Evidence files',len(manifest))
