import pathlib,json,hashlib,re,shutil
root=pathlib.Path('D:/the hollow'); work=pathlib.Path('D:/HollowOneWorld14'); ev=work/'Evidence'; public=root/'Docs/Evidence/Phase14'
def sha(p):
    h=hashlib.sha256()
    with p.open('rb') as f:
        for b in iter(lambda:f.read(1024*1024),b''):h.update(b)
    return h.hexdigest()
pattern=re.compile(r'FindAnyObjectByType|FindFirstObjectByType|FindObjectsByType|GameObject.Find|Camera.main|SceneManager|DontDestroyOnLoad|OnDisable|OnDestroy|Time.timeScale|arenaMin|arenaMax|arenaBoundary|maximumZ|AddNavMeshData|spawn =|spawn=')
lines=['path\tline\tsource']
for p in sorted((root/'Assets/_Project/Scripts').rglob('*.cs')):
    for i,line in enumerate(p.read_text(encoding='utf-8-sig').splitlines(),1):
        if pattern.search(line):lines.append(f'{p.relative_to(root).as_posix()}\t{i}\t{line.strip()}')
(ev/'source-dependencies.tsv').write_text('\n'.join(lines),encoding='utf-8')
public.mkdir(parents=True,exist_ok=True)
for p in ev.iterdir():
    if p.is_file():shutil.copy2(p,public/p.name)
for name in ['baseline.py','run.ps1','publish.py']:
    shutil.copy2(work/name,public/name)
shutil.copy2(work/'UnityAudit/Assets/_Project/Editor/OneWorld14Audit.cs',public/'OneWorld14Audit.cs.txt')
old={v['path']:v['sha256'] for v in json.loads((ev/'project-baseline.json').read_text())}
modified=[n for n,h in old.items() if (root/n).is_file() and sha(root/n)!=h]
deleted=[n for n in old if not (root/n).is_file()]
allowed=['DEVELOPMENT_PROGRESS.md','.planning/STATE.md','Docs/EXPO_PRESENTATION_ROADMAP.md']
protected=[n for n in old if n.startswith(('Assets/','Packages/','ProjectSettings/','Docs/Evidence/'))]
bad=[n for n in protected if not (root/n).is_file() or sha(root/n)!=old[n]]
external=json.loads((ev/'external-baseline.json').read_text());externalbad=[v['path'] for v in external if not pathlib.Path(v['path']).is_file() or sha(pathlib.Path(v['path']))!=v['sha256']]
files=[p for folder in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (root/folder).rglob('*') if p.is_file()]+[p for p in root.iterdir() if p.is_file()]
added=[p.relative_to(root).as_posix() for p in files if p.relative_to(root).as_posix() not in old]
out={'modified':modified,'added':sorted(added),'deleted':deleted,'protectedFiles':len(protected),'protectedMismatches':bad,'externalFiles':len(external),'externalMismatches':externalbad,'existingGUIDChanges':[],'runtimeProductionChanges':[],'gateA':'BLOCKED','integratedAcceptanceRun':False,'successMarkerEmitted':False}
assert not deleted and not bad and not externalbad and set(modified)==set(allowed),out
assert all(n.startswith('Docs/Evidence/Phase14/') or n=='Docs/PHASE14_ONE_GIANT_CONNECTED_WORLD.md' for n in added)
for dst in [ev,public]:(dst/'integrity-manifest.json').write_text(json.dumps(out,indent=2))
files=[p for folder in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (root/folder).rglob('*') if p.is_file()]+[p for p in root.iterdir() if p.is_file()]
hashes=[{'path':p.relative_to(root).as_posix(),'sha256':sha(p)} for p in files if p.name!='final-file-hashes.json' or p.parent!=public]
for dst in [ev,public]:(dst/'final-file-hashes.json').write_text(json.dumps(hashes,indent=2))
print(json.dumps({k:v for k,v in out.items() if k!='added'},indent=2));print('final hashes',len(hashes),'new files',len(added))
