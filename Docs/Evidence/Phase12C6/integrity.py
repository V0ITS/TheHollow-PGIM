import pathlib,json,hashlib,re,collections
root=pathlib.Path('D:/the hollow');work=pathlib.Path('D:/HollowConnected12C6');ev=work/'Evidence'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
old={v['path']:v['sha256'] for v in json.loads((ev/'project-baseline.json').read_text())}
paths=[p for folder in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (root/folder).rglob('*') if p.is_file()]+[root/'DEVELOPMENT_PROGRESS.md']
now={p.relative_to(root).as_posix():sha(p) for p in paths};modified=[n for n in old if n in now and now[n]!=old[n]];added=[n for n in now if n not in old];deleted=[n for n in old if n not in now]
guidchanges=[n for n in modified if n.endswith('.meta') and re.findall(r'^guid: (.+)',(root/n).read_text(),re.M)!=re.findall(r'^guid: (.+)',(work/'Backup'/n).read_text(),re.M)]
protected=[n for n in old if n.startswith(('Assets/_Project/Scripts/','Assets/_Project/Prefabs/','Assets/_Project/Navigation/','Assets/_Project/Art/','Assets/_Project/Materials/','Assets/_Project/Settings/','Packages/','ProjectSettings/','Docs/Evidence/')) and n!='Assets/_Project/Scripts/Stage/StageTravel.cs']
protectedbad=[n for n in protected if now.get(n)!=old[n]]
external=json.loads((ev/'external-baseline.json').read_text());externalbad=[v['path'] for v in external if not pathlib.Path(v['path']).exists() or sha(pathlib.Path(v['path']))!=v['sha256']]
externalpaths={v['path'] for v in external};externaladded=[p.as_posix() for folder in ['D:/THEHOLLOWenvironment','D:/THEHOLLOWmonster'] for p in pathlib.Path(folder).rglob('*') if p.is_file() and p.as_posix() not in externalpaths]
def records(text):return {m[1]:m[0] for m in re.finditer(r'^--- !u!\d+ &([\d-]+).*?(?=^--- !u!|\Z)',text,re.M|re.S)}
prefabs={}
for p in (root/'Assets').rglob('*.prefab'):
 guid=re.search(r'^guid: (.+)',pathlib.Path(str(p)+'.meta').read_text(),re.M)[1];prefabs[guid]=(p.as_posix(),records(p.read_text()))
occguid=re.search(r'^guid: (.+)',(root/'Assets/_Project/Scripts/Stage/AtmosphereOcclusion.cs.meta').read_text(),re.M)[1]
violations=[];deltas=[];newtypes=collections.Counter()
for n in modified:
 if not n.endswith('.unity'):continue
 before=records((work/'Backup'/n).read_text());after=records((root/n).read_text())
 for fid,block in before.items():
  other=after.get(fid,'');kind=block.splitlines()[1]
  if block==other:continue
  safe=False
  if kind=='SceneRoots:':safe=all(line in other for line in block.splitlines()[3:])
  elif kind=='TextMesh:':safe=re.sub(r'^    rgba:.*\n','',block,flags=re.M)==re.sub(r'^    rgba:.*\n','',other,flags=re.M)
  elif kind=='MeshRenderer:':
   strip=lambda s:re.sub(r'  m_Materials:\n(?:  - .*\n)+','',s)
   safe=strip(block)==strip(other)
  elif kind=='MonoBehaviour:' and 'guid: '+occguid in block:
   strip=lambda s:re.sub(r'  candidates:\n(?:  - .*\n)+','',s)
   safe=strip(block)==strip(other) and all(line in other for line in block.splitlines() if line.startswith('  - {fileID:'))
  elif kind=='PrefabInstance:':
   def mods(s):return re.findall(r'    - target:.*?(?=    - target:|    m_RemovedComponents:)',s,re.S)
   a,b=mods(block),mods(other);delta=list((collections.Counter(a)-collections.Counter(b)).elements())+list((collections.Counter(b)-collections.Counter(a)).elements())
   def allowed(v):
    prop=re.search(r"propertyPath: '?([^'\n]+)",v)[1]
    target=re.search(r'target: \{fileID: (\d+), guid: ([a-f0-9]+)',v)
    if not target:return False
    path,recs=prefabs.get(target[2],('',{}));record=recs.get(target[1],'');typ=record.splitlines()[1] if record else ''
    return typ=='MeshRenderer:' and (re.fullmatch(r'm_Materials.Array.data\[\d+\]',prop) or prop=='m_Enabled' and path.endswith(('/Doorway.prefab','/StoneArchway.prefab')))
   strip=lambda s:re.sub(r'    - target:.*?(?=    - target:|    m_RemovedComponents:)','',s,flags=re.S)
   safe=strip(block)==strip(other) and all(allowed(v) for v in delta)
  item={'path':n,'fileID':fid,'type':kind,'presentationOnly':bool(safe)};deltas.append(item)
  if not safe:violations.append(item)
 for fid,block in after.items():
  if fid in before:continue
  kind=block.splitlines()[1];newtypes[kind]+=1
  if kind not in ['GameObject:','Transform:','PrefabInstance:','MeshRenderer:']:violations.append({'path':n,'new':fid,'type':kind})
  if kind=='PrefabInstance:':
   guid=re.search(r'm_SourcePrefab: \{fileID: \d+, guid: ([a-f0-9]+)',block)[1];path,recs=prefabs[guid]
   if '/Dungeon/LivingDungeon/' not in path or any(v.splitlines()[1] not in ['GameObject:','Transform:','MeshFilter:','MeshRenderer:'] for v in recs.values()):violations.append({'path':n,'unsafePrefab':path})
out={'modified':modified,'added':added,'deleted':deleted,'existingGUIDChanges':guidchanges,'protectedFiles':len(protected),'protectedMismatches':protectedbad,'externalFiles':len(external),'externalMismatches':externalbad,'externalAdded':externaladded,'gameplayYamlViolations':violations,'scenePresentationChanges':deltas,'newSceneRecordTypes':dict(newtypes)}
(ev/'integrity-manifest.json').write_text(json.dumps(out,indent=2));(ev/'final-file-hashes.json').write_text(json.dumps([{'path':n,'sha256':h} for n,h in sorted(now.items()) if n not in ['Docs/Evidence/Phase12C6/integrity-manifest.json','Docs/Evidence/Phase12C6/final-file-hashes.json']],indent=2))
print(json.dumps({k:v for k,v in out.items() if k not in ['added','scenePresentationChanges']},indent=2));print('Added',len(added))
assert not deleted and not guidchanges and not protectedbad and not externalbad and not externaladded and not violations
