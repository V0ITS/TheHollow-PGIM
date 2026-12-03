import pathlib,json,hashlib,collections,struct,zipfile,os
r=pathlib.Path('D:/the hollow');e=r/'Docs/Evidence/Phase15A';source=pathlib.Path('D:/THEHOLLOWui')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
assert not (e/'baseline.json').exists()
accepted=json.loads((r/'Docs/Evidence/Phase14C/acceptance.json').read_text());assert accepted['verificationExit']==0
prior=json.loads((r/'Docs/Evidence/Phase14C/preservation.json').read_text())
for x in prior['added']:
 if x['path'].startswith('Assets/'):assert sha(r/x['path'])==x['sha256'],x['path']
rows=[];total=0
for base,dirs,files in os.walk(r):
 for name in files:
  p=pathlib.Path(base)/name;rel=p.relative_to(r);total+=p.stat().st_size
  if rel.parts[0] in ('Assets','Docs','Packages','ProjectSettings','.planning') or len(rel.parts)==1:rows.append(dict(path=rel.as_posix(),bytes=p.stat().st_size,sha256=sha(p)))
external=[]
for p in source.rglob('*'):
 if not p.is_file():continue
 row=dict(path=str(p),relative=p.relative_to(source).as_posix(),bytes=p.stat().st_size,sha256=sha(p))
 if p.suffix=='.png':row['dimensions']=struct.unpack('>II',p.read_bytes()[16:24])
 external.append(row)
recovery={};name='Assets/_Project/Scripts/UI/Stage01HUD.cs'
for archive in ['Docs/Evidence/Phase14A/rollback-source.zip','Docs/Evidence/Phase14B/rollback-source.zip']:
 with zipfile.ZipFile(r/archive) as z:
  if name in z.namelist() and hashlib.sha256(z.read(name)).hexdigest()==sha(r/name):recovery[name]=archive
if name not in recovery:
 # Existing selective local ZIP procedure: only the current HUD and status/routing deltas.
 names=[name,'DEVELOPMENT_PROGRESS.md','.planning/STATE.md','Docs/EXPO_PRESENTATION_ROADMAP.md','Assets/_Project/Editor/ThreeRegionChecks.cs','Assets/_Project/Editor/FirstConnectionChecks.cs','Assets/_Project/Editor/ParryAnimationChecks.cs','Assets/_Project/Editor/ComboCombatChecks.cs']
 archive='Docs/Evidence/Phase15A/rollback-source-delta.zip'
 with zipfile.ZipFile(r/archive,'x',zipfile.ZIP_DEFLATED,9) as z:
  for n in names:z.write(r/n,n)
 with zipfile.ZipFile(r/archive) as z:
  assert z.testzip() is None
  for n in names:assert z.read(n)==(r/n).read_bytes();recovery[n]=archive
(e/'baseline.json').write_text(json.dumps(dict(files=rows,totalBytes=total,recovery=recovery,accepted14C=accepted),indent=2))
(e/'external-assets.json').write_text(json.dumps(external,indent=2))
print(json.dumps(dict(baselineFiles=len(rows),projectBytes=total,recovery=recovery,externalFiles=len(external),externalBytes=sum(x['bytes'] for x in external),formats=dict(collections.Counter(pathlib.Path(x['path']).suffix for x in external))),indent=2))
