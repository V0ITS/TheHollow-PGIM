import pathlib,json,hashlib,zipfile
r=pathlib.Path('D:/the hollow');e=r/'Docs/Evidence/Phase14B'
assert not (e/'baseline.json').exists()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
prior=json.loads((r/'Docs/Evidence/Phase14A/verified-source-hashes.json').read_text())
assert all(sha(r/x['path'])==x['sha256'] for x in prior)
files=[p for d in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (r/d).rglob('*') if p.is_file() and not p.is_relative_to(e)]+[p for p in r.iterdir() if p.is_file()]
(e/'baseline.json').write_text(json.dumps([dict(path=p.relative_to(r).as_posix(),sha256=sha(p),bytes=p.stat().st_size) for p in files],indent=2))
mutable=[p for p in files if p.suffix in ('.cs','.md','.csproj','.slnx') or p.is_relative_to(r/'ProjectSettings')]
with zipfile.ZipFile(e/'rollback-source.zip','x',zipfile.ZIP_DEFLATED,9) as z:
 for p in mutable:z.write(p,p.relative_to(r).as_posix())
with zipfile.ZipFile(e/'rollback-source.zip') as z:
 assert z.testzip() is None
 assert all(hashlib.sha256(z.read(p.relative_to(r).as_posix())).hexdigest()==sha(p) for p in mutable)
print(dict(baselineFiles=len(files),priorMatches=len(prior),rollbackBytes=(e/'rollback-source.zip').stat().st_size))
