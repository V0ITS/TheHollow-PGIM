"""Record the accepted baseline; reuse existing rollback archives, no project clone."""
import pathlib, hashlib, json, os, collections, zipfile
r=pathlib.Path('D:/the hollow');e=r/'Docs/Evidence/Phase14C'
assert not (e/'baseline.json').exists()
def sha(p):
 h=hashlib.sha256()
 with p.open('rb') as f:
  for b in iter(lambda:f.read(1048576),b''):h.update(b)
 return h.hexdigest()
prior=json.loads((r/'Docs/Evidence/Phase14B/verified-source-hashes.json').read_text())
assert all(sha(r/x['path'])==x['sha256'] for x in prior)
rows=[];sizes=collections.defaultdict(lambda:dict(bytes=0,files=0))
for base,dirs,files in os.walk(r):
 for name in files:
  p=pathlib.Path(base)/name;rel=p.relative_to(r);size=p.stat().st_size
  group=rel.parts[0] if len(rel.parts)>1 else '(root)'
  sizes[group]['bytes']+=size;sizes[group]['files']+=1
  if group in ('Assets','Packages','ProjectSettings','Docs','.planning','(root)'):
   rows.append(dict(path=rel.as_posix(),bytes=size,sha256=sha(p)))
recovery={}
for name in ['Assets/_Project/Scripts/Stage/Stage03Progress.cs','Assets/_Project/Scripts/World/WorldRegion.cs']:
 with zipfile.ZipFile(r/'Docs/Evidence/Phase14B/rollback-source.zip') as z:
  assert z.testzip() is None
  assert hashlib.sha256(z.read(name)).hexdigest()==sha(r/name)
  recovery[name]='Docs/Evidence/Phase14B/rollback-source.zip'
(e/'baseline.json').write_text(json.dumps(dict(files=rows,storage=dict(sizes),totalBytes=sum(x['bytes'] for x in sizes.values()),verified14B=len(prior),recovery=recovery),indent=2))
print(json.dumps(dict(files=len(rows),bytes=sum(x['bytes'] for x in sizes.values()),recovery=recovery)))
