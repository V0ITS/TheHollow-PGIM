import hashlib,json,pathlib,re
root=pathlib.Path('D:/the hollow');work=pathlib.Path('D:/HollowMonster12C3');evidence=work/'Evidence'
def load(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
old={v['path']:v['sha256'].lower() for v in load(evidence/'project-baseline.json')}
paths=[p for base in ['Assets','Packages','ProjectSettings','.planning','Docs'] for p in (root/base).rglob('*') if p.is_file()]+[root/'DEVELOPMENT_PROGRESS.md']
current={p.relative_to(root).as_posix():sha(p) for p in paths}
changed=[n for n in old if n in current and old[n]!=current[n]];added=[n for n in current if n not in old];deleted=[n for n in old if n not in current]
def guid(p):
    m=re.search(r'^guid: (.+)$',p.read_text(),re.M);return m[1] if m else None
guidchanges=[n for n in changed if n.endswith('.meta') and guid(root/n)!=guid(work/'Backup'/n)]
sources=load(evidence/'external-baseline.json');sourcebad=[v['path'] for v in sources if not pathlib.Path(v['path']).exists() or sha(pathlib.Path(v['path']))!=v['sha256']]
sourcepaths={v['path'] for v in sources};sourceadded=[p.as_posix() for folder in ['D:/THEHOLLOWmonster','D:/THEHOLLOWenvironment'] for p in pathlib.Path(folder).rglob('*') if p.is_file() and p.as_posix() not in sourcepaths]
def records(text):return {m[1]:m[0] for m in re.finditer(r'^--- !u!\d+ &([\d-]+).*?(?=^--- !u!|\Z)',text,re.M|re.S)}
yaml=[];violations=[]
for n in changed:
    if not n.endswith(('.prefab','.unity')):continue
    before=records((work/'Backup'/n).read_text());after=records((root/n).read_text());delta=[]
    for fid,block in before.items():
        if fid not in after:violations.append(n+': removed '+fid);continue
        other=after[fid]
        if block==other:continue
        # Only Unity's scene-root index may gain the new director root.
        safe=block.splitlines()[1]=='SceneRoots:' and all(line in other for line in block.splitlines()[3:])
        delta.append({'fileID':fid,'kind':block.splitlines()[1],'rootAdditionOnly':safe})
        if not safe:violations.append(n+': '+fid+' '+block.splitlines()[1])
    yaml.append({'path':n,'originalObjects':len(before),'newObjects':len(set(after)-set(before)),'changes':delta})
protected=[n for n in old if n.startswith(('Assets/_Project/Scripts/','Assets/_Project/Prefabs/','Assets/_Project/Art/','Assets/_Project/Navigation/','Packages/','ProjectSettings/','Docs/Evidence/')) and n!='Assets/_Project/Scripts/Enemies/EnemyVisualAdapter.cs']
protectedbad=[n for n in protected if current.get(n)!=old[n]]
imports=[]
for line in sorted(set((evidence/'imports.tsv').read_text().splitlines())):
    source,dest=line.split('\t');imports.append({'source':source,'destination':dest,'sha256':sha(root/dest),'identical':sha(root/dest)==sha(pathlib.Path('D:/THEHOLLOWmonster')/source)})
out={'modified':changed,'added':added,'deleted':deleted,'existingGUIDChanges':guidchanges,'projectBaselineCount':len(old),'externalCount':len(sources),'externalMismatches':sourcebad,'externalAdded':sourceadded,'protectedFiles':len(protected),'protectedMismatches':protectedbad,'yamlGameplayViolations':violations,'yaml':yaml,'imports':imports}
(evidence/'integrity-manifest.json').write_text(json.dumps(out,indent=2));(evidence/'final-file-hashes.json').write_text(json.dumps([{'path':n,'sha256':h} for n,h in sorted(current.items())],indent=2))
print(json.dumps({k:v for k,v in out.items() if k not in ('added','yaml','imports')},indent=2));print('Added',len(added),'Imports',len(imports))
assert not deleted and not guidchanges and not sourcebad and not sourceadded and not protectedbad and not violations
