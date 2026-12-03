import pathlib,json,hashlib,subprocess,collections
root=pathlib.Path('D:/the hollow');work=pathlib.Path('D:/HollowCleanup20261027');ev=root/'Docs/Evidence/ProjectCleanup';ev.mkdir(parents=True,exist_ok=True)
rows=json.loads((work/'inventory-before.json').read_text())
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
# Only generated executable/compiler/shader cache; preserve Bee diagnostic logs and all provenance text.
prefixes=('Library/Bee/artifacts/','Library/Bee/CachedNodeOutput/','Library/BurstCache/JIT/','Library/ShaderCache/')
protected_names=('readme','license','attribution','notice','copying')
targets=[r for r in rows if r['relative'].startswith(prefixes) and not pathlib.Path(r['relative']).name.lower().startswith(protected_names)]
for r in targets:
 r.update(classification='C SAFE REPRODUCIBLE',reason='Unity-generated compiler/Burst JIT/shader cache; no authored source or evidence; exact inventoried path',recovery='Unity regenerates from preserved Assets/Packages/ProjectSettings on open, compile, render or build; no backup per user correction')
assert targets and not (ev/'deletion-manifest.json').exists()
(ev/'deletion-manifest.json').write_text(json.dumps(targets,indent=2))
processes=json.loads(subprocess.check_output(['powershell','-NoProfile','-Command',"Get-CimInstance Win32_Process | Where-Object {$_.Name -match 'Unity|opencode|claude|codex'} | Select-Object ProcessId,ParentProcessId,Name,CommandLine | ConvertTo-Json"],text=True))
(ev/'process-before-delete.json').write_text(json.dumps(processes,indent=2))
assert not any(p['Name'].lower()=='unity.exe' and 'editor' in (p['CommandLine'] or '').lower() for p in processes),'Unity Editor running'
assert len([p for p in processes if p['Name'].lower()=='opencode.exe' and 'serve' not in (p['CommandLine'] or '')])==1,'Unexpected coding process'
assert not any(p['Name'].lower() in ('claude.exe','codex.exe') for p in processes)
for r in rows:
 if r['relative'].startswith(('Assets/','Packages/','ProjectSettings/','Docs/','.planning/')):
  if r['relative'] not in ('Assets/_Project/Editor/ParryAnimationChecks.cs','Assets/_Project/Editor/ComboCombatChecks.cs'):
   assert sha(root/r['relative'])==r['sha256'],'Source modified concurrently: '+r['relative']
for r in targets:
 p=root/r['relative'];assert p.resolve().is_relative_to(root.resolve());assert not p.is_symlink();assert sha(p)==r['sha256']
removed=[]
for r in targets:
 p=root/r['relative'];p.unlink();removed.append(r['relative'])
(ev/'deletion-result.json').write_text(json.dumps({'files':len(removed),'bytes':sum(r['bytes'] for r in targets),'categories':dict(collections.Counter({prefix:sum(r['bytes'] for r in targets if r['relative'].startswith(prefix)) for prefix in prefixes})),'backupCreated':False,'userWaivedBackup':True},indent=2))
print((ev/'deletion-result.json').read_text())
