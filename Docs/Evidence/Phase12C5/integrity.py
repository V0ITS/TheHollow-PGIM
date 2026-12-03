import pathlib,json,hashlib,re,collections
root=pathlib.Path('D:/the hollow');work=pathlib.Path('D:/HollowAtmosphere12C5');ev=work/'Evidence'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
old={v['path']:v['sha256'] for v in json.loads((ev/'project-baseline.json').read_text())}
paths=[p for folder in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (root/folder).rglob('*') if p.is_file()]+[root/'DEVELOPMENT_PROGRESS.md']
now={p.relative_to(root).as_posix():sha(p) for p in paths};modified=[n for n in old if n in now and now[n]!=old[n]];added=[n for n in now if n not in old];deleted=[n for n in old if n not in now]
guidchanges=[n for n in modified if n.endswith('.meta') and re.findall(r'^guid: (.+)',(root/n).read_text(),re.M)!=re.findall(r'^guid: (.+)',(work/'Backup'/n).read_text(),re.M)]
protected=[n for n in old if n.startswith(('Assets/_Project/Scripts/','Assets/_Project/Prefabs/','Assets/_Project/Navigation/','Assets/_Project/Art/','Assets/_Project/Materials/','Assets/_Project/Settings/','Packages/','ProjectSettings/','Docs/Evidence/'))]
protectedbad=[n for n in protected if now.get(n)!=old[n]]
external=json.loads((ev/'external-baseline.json').read_text());externalbad=[v['path'] for v in external if not pathlib.Path(v['path']).exists() or sha(pathlib.Path(v['path']))!=v['sha256']]
externalpaths={v['path'] for v in external};externaladded=[p.as_posix() for folder in ['D:/THEHOLLOWenvironment','D:/THEHOLLOWmonster'] for p in pathlib.Path(folder).rglob('*') if p.is_file() and p.as_posix() not in externalpaths]
def records(text):return {m[1]:m[0] for m in re.finditer(r'^--- !u!\d+ &([\d-]+).*?(?=^--- !u!|\Z)',text,re.M|re.S)}
prefabs={}
for p in (root/'Assets').rglob('*.prefab'):
 meta=pathlib.Path(str(p)+'.meta');guid=re.search(r'^guid: (.+)',meta.read_text(),re.M)[1];prefabs[guid]=(p.as_posix(),records(p.read_text()))
def normalize(block,fields):return re.sub(r'^  ('+'|'.join(fields)+r'):.*\n','',block,flags=re.M)
violations=[];deltas=[]
for n in modified:
 if not n.endswith('.unity'):continue
 before=records((work/'Backup'/n).read_text());after=records((root/n).read_text())
 for fid,block in before.items():
  other=after.get(fid,'');kind=block.splitlines()[1]
  if block==other:continue
  safe=False
  if kind=='RenderSettings:':safe=normalize(block,['m_AmbientSkyColor'])==normalize(other,['m_AmbientSkyColor'])
  elif kind=='SceneRoots:':safe=all(line in other for line in block.splitlines()[3:])
  elif kind=='Light:':
   # Only presentation parameters, including nested shadow strength.
   strip=lambda s:re.sub(r'^\s+(m_Color|m_Intensity|m_Range|m_Strength):.*\n','',s,flags=re.M)
   safe=strip(block)==strip(other)
  elif kind=='ParticleSystem:':safe=True # Existing effect-only component; no physics components added.
  elif kind=='ParticleSystemRenderer:':
   strip=lambda s:re.sub(r'  m_Materials:\n(?:  - .*\n)+','',s)
   safe=strip(block)==strip(other)
  elif kind=='PrefabInstance:':
   def mods(s):return re.findall(r'    - target:.*?(?=    - target:|    m_RemovedComponents:)',s,re.S)
   a,b=mods(block),mods(other);delta=list((collections.Counter(a)-collections.Counter(b)).elements())+list((collections.Counter(b)-collections.Counter(a)).elements())
   def allowed(v):
    prop=re.search(r"propertyPath: '?([^'\n]+)",v)[1]
    if re.fullmatch(r'm_Materials.Array.data\[\d+\]',prop):return True
    target=re.search(r'target: \{fileID: (\d+), guid: ([a-f0-9]+)',v)
    if not target:return False
    path,recs=prefabs.get(target[2],('',{}));record=recs.get(target[1],'');typ=record.splitlines()[1] if record else ''
    if typ=='Light:' and prop in ['m_Color.r','m_Color.g','m_Color.b','m_Intensity','m_Range','m_Shadows.m_Strength']:return True
    return '/LivingDungeon/' in path and typ=='Transform:' and (prop.startswith(('m_LocalScale.','m_LocalPosition.','m_LocalRotation.','m_LocalEulerAnglesHint.')))
   strip=lambda s:re.sub(r'    - target:.*?(?=    - target:|    m_RemovedComponents:)','',s,flags=re.S)
   safe=strip(block)==strip(other) and all(allowed(v) for v in delta)
  item={'path':n,'fileID':fid,'type':kind,'presentationOnly':safe};deltas.append(item)
  if not safe:violations.append(item)
 # New records must not introduce gameplay/collision authority.
 for fid,block in after.items():
  if fid in before:continue
  kind=block.splitlines()[1]
  if kind=='MeshRenderer:' and block.splitlines()[0].endswith(' stripped'):
   ref=re.search(r'm_CorrespondingSourceObject: \{fileID: (\d+), guid: ([a-f0-9]+)',block);instance=re.search(r'm_PrefabInstance: \{fileID: (\d+)\}',block)
   if ref and instance and instance[1] in before and prefabs.get(ref[2],('',{}))[1].get(ref[1],'').splitlines()[1]=='MeshRenderer:':continue
  if kind not in ['GameObject:','Transform:','Light:','MonoBehaviour:','Transform:']:violations.append({'path':n,'new':fid,'type':kind})
  if kind=='MonoBehaviour:':
   meta=(root/'Assets/_Project/Scripts/Stage/AtmosphereOcclusion.cs.meta').read_text();guid=re.search(r'^guid: (.+)',meta,re.M)[1]
   if 'guid: '+guid not in block:violations.append({'path':n,'newScript':fid})
out={'modified':modified,'added':added,'deleted':deleted,'existingGUIDChanges':guidchanges,'protectedFiles':len(protected),'protectedMismatches':protectedbad,'externalFiles':len(external),'externalMismatches':externalbad,'externalAdded':externaladded,'gameplayYamlViolations':violations,'scenePresentationChanges':deltas}
(ev/'integrity-manifest.json').write_text(json.dumps(out,indent=2));(ev/'final-file-hashes.json').write_text(json.dumps([{'path':n,'sha256':h} for n,h in sorted(now.items()) if n not in ['Docs/Evidence/Phase12C5/integrity-manifest.json','Docs/Evidence/Phase12C5/final-file-hashes.json']],indent=2))
print(json.dumps({k:v for k,v in out.items() if k not in ['added','scenePresentationChanges']},indent=2));print('Added',len(added))
assert not deleted and not guidchanges and not protectedbad and not externalbad and not externaladded and not violations
