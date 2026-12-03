import pathlib,json,hashlib,zipfile,os
r=pathlib.Path('D:/the hollow');e=r/'Docs/Evidence/Phase15B'
def sha(p):
 h=hashlib.sha256()
 with p.open('rb') as f:
  for b in iter(lambda:f.read(1048576),b''):h.update(b)
 return h.hexdigest()
assert not (e/'baseline.json').exists()
names=['Assets/_Project/Scripts/Player/PlayerCombat.cs','Assets/_Project/Scripts/Combat/ParrySystem.cs','Assets/_Project/Editor/ComboCombatChecks.cs','Assets/_Project/Editor/WeaponStylesChecks.cs','Assets/_Project/Editor/EnemyParryChecks.cs','Assets/_Project/Editor/Stage01Checks.cs','Assets/_Project/Editor/ParryAnimationChecks.cs','Assets/_Project/Editor/ThreeRegionChecks.cs','Assets/_Project/Editor/FirstConnectionChecks.cs','Assets/_Project/Editor/DarkUIChecks.cs','DEVELOPMENT_PROGRESS.md','.planning/STATE.md','.planning/debug/attack-parry-responsiveness.md']
rows=[];total=0
for base,dirs,files in os.walk(r):
 for name in files:
  p=pathlib.Path(base)/name;rel=p.relative_to(r);total+=p.stat().st_size
  if rel.parts[0] in ('Assets','Docs','Packages','ProjectSettings','.planning') or len(rel.parts)==1:
   if not rel.as_posix().startswith('Docs/Evidence/Phase15B/'):rows.append(dict(path=rel.as_posix(),bytes=p.stat().st_size,sha256=sha(p)))
if not (e/'rollback-source.zip').exists():
 with zipfile.ZipFile(e/'rollback-source.zip','x',zipfile.ZIP_DEFLATED,9) as z:
  for n in names:z.write(r/n,n)
with zipfile.ZipFile(e/'rollback-source.zip') as z:
 assert z.testzip() is None
 for n in names:assert z.read(n)==(r/n).read_bytes()
external=json.loads((r/'Docs/Evidence/Phase14/external-baseline.json').read_text())+json.loads((r/'Docs/Evidence/Phase15A/external-assets.json').read_text())
for x in external:assert sha(pathlib.Path(x['path']))==x['sha256'],x['path']
(e/'baseline.json').write_text(json.dumps(dict(files=rows,totalBytes=total,recovery=names,externalFiles=len(external)),indent=2))
print(json.dumps(dict(files=len(rows),bytes=total,rollbackBytes=(e/'rollback-source.zip').stat().st_size,externalFiles=len(external))))
