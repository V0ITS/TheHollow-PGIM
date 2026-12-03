import pathlib,hashlib,json,shutil,subprocess,datetime
root=pathlib.Path('D:/the hollow'); work=pathlib.Path('D:/HollowMonster12C3'); evidence=work/'Evidence';evidence.mkdir(parents=True,exist_ok=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
files=[p for folder in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (root/folder).rglob('*') if p.is_file()]+[root/'DEVELOPMENT_PROGRESS.md']
manifest=[]
for p in files:
    name=p.relative_to(root).as_posix(); dest=work/'Backup'/name; dest.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,dest)
    h=sha(p);assert h==sha(dest),name;manifest.append({'path':name,'sha256':h})
sources=[]
for folder in ['D:/THEHOLLOWmonster','D:/THEHOLLOWenvironment']:
    for p in pathlib.Path(folder).rglob('*'):
        if p.is_file():sources.append({'path':p.as_posix(),'sha256':sha(p)})
assert all(sha(root/v['path'])==v['sha256'] for v in manifest)
(evidence/'project-baseline.json').write_text(json.dumps(manifest,indent=2));(evidence/'external-baseline.json').write_text(json.dumps(sources,indent=2))
result={'time':datetime.datetime.now().isoformat(),'projectFiles':len(manifest),'sourceFiles':len(sources),'unstable':0}
(evidence/'baseline-result.json').write_text(json.dumps(result,indent=2));print(result)
