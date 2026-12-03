import pathlib, hashlib, json, zipfile, subprocess
r=pathlib.Path('D:/the hollow'); e=r/'Docs/Evidence/Phase14A'
assert not (e/'baseline.json').exists(), 'Never overwrite baseline'
process=json.loads(subprocess.check_output(['powershell','-NoProfile','-Command',"Get-CimInstance Win32_Process | Where-Object {$_.Name -match 'Unity|opencode|claude|codex'} | Select-Object ProcessId,ParentProcessId,Name,CommandLine | ConvertTo-Json"],text=True))
assert not any(p['Name'].lower()=='unity.exe' for p in process)
assert len([p for p in process if p['Name'].lower()=='opencode.exe' and 'serve' not in (p['CommandLine'] or '')])==1
(e/'process-before.json').write_text(json.dumps(process,indent=2))
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
old=json.loads((r/'Docs/Evidence/Phase14/final-file-hashes.json').read_text())
checked=[x for x in old if x['path'].startswith(('Assets/_Project/Scripts/','Assets/_Project/Scenes/','Assets/_Project/Navigation/','Assets/_Project/Prefabs/'))]
assert all(sha(r/x['path'])==x['sha256'] for x in checked)
files=[p for d in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (r/d).rglob('*') if p.is_file() and not p.is_relative_to(e)]
files += [p for p in r.iterdir() if p.is_file()]
rows=[dict(path=p.relative_to(r).as_posix(),bytes=p.stat().st_size,sha256=sha(p)) for p in files]
(e/'baseline.json').write_text(json.dumps(rows,indent=2))
# Recoverable patch scope: all scripts, documentation text and configuration. Large binary assets/scenes are immutable.
mutable=[p for p in files if p.suffix in ('.cs','.csproj','.slnx','.md') or p.is_relative_to(r/'ProjectSettings') or p.is_relative_to(r/'Packages')]
with zipfile.ZipFile(e/'rollback-source.zip','x',zipfile.ZIP_DEFLATED,9) as z:
 for p in mutable: z.write(p,p.relative_to(r).as_posix())
with zipfile.ZipFile(e/'rollback-source.zip') as z:
 assert z.testzip() is None
 assert all(hashlib.sha256(z.read(p.relative_to(r).as_posix())).hexdigest()==sha(p) for p in mutable)
print(json.dumps(dict(protected=len(rows),priorRuntimeMatches=len(checked),rollbackFiles=len(mutable),rollbackBytes=(e/'rollback-source.zip').stat().st_size)))
