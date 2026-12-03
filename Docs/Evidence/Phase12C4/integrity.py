import hashlib,json,pathlib,re,collections
root=pathlib.Path('D:/the hollow');work=pathlib.Path('D:/HollowEnvironment12C4');ev=work/'Evidence'
def load(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
old={v['path']:v['sha256'] for v in load(ev/'project-baseline.json')}
paths=[p for base in ['Assets','Packages','ProjectSettings','.planning','Docs'] for p in (root/base).rglob('*') if p.is_file()]+[root/'DEVELOPMENT_PROGRESS.md']
now={p.relative_to(root).as_posix():sha(p) for p in paths};changed=[n for n in old if n in now and old[n]!=now[n]];added=[n for n in now if n not in old];deleted=[n for n in old if n not in now]
guidchanges=[n for n in changed if n.endswith('.meta') and re.findall(r'^guid: (.+)',(root/n).read_text(),re.M)!=re.findall(r'^guid: (.+)',(work/'Backup'/n).read_text(),re.M)]
sources=load(ev/'external-baseline.json');bad=[v['path'] for v in sources if not pathlib.Path(v['path']).exists() or sha(pathlib.Path(v['path']))!=v['sha256']]
protected=[n for n in old if n.startswith(('Assets/_Project/Scripts/','Assets/_Project/Prefabs/','Assets/_Project/Art/','Assets/_Project/Navigation/','Assets/_Project/Materials/','Packages/','ProjectSettings/','Docs/Evidence/'))];protectedbad=[n for n in protected if now.get(n)!=old[n]]
def records(text):return {m[1]:m[0] for m in re.finditer(r'^--- !u!\d+ &([\d-]+).*?(?=^--- !u!|\Z)',text,re.M|re.S)}
violations=[];deltas=[]
for n in changed:
 if not n.endswith('.unity'):continue
 before=records((work/'Backup'/n).read_text());after=records((root/n).read_text())
 for fid,block in before.items():
  other=after.get(fid,'');kind=block.splitlines()[1]
  if block==other:continue
  safe=False
  if kind=='SceneRoots:':safe=all(line in other for line in block.splitlines()[3:])
  elif kind=='RenderSettings:':safe=re.sub(r'^  m_AmbientSkyColor:.*\n','',block,flags=re.M)==re.sub(r'^  m_AmbientSkyColor:.*\n','',other,flags=re.M)
  elif kind=='Light:':safe=re.sub(r'^  m_(Color|Intensity):.*\n','',block,flags=re.M)==re.sub(r'^  m_(Color|Intensity):.*\n','',other,flags=re.M)
  elif kind=='PrefabInstance:':
   # Existing modifications must remain byte-identical and added overrides may only change materials.
   a=re.findall(r'    - target:.*?(?=    - target:|    m_RemovedComponents:)',block,re.S)
   b=re.findall(r'    - target:.*?(?=    - target:|    m_RemovedComponents:)',other,re.S)
   extra=list((collections.Counter(b)-collections.Counter(a)).elements());missing=list((collections.Counter(a)-collections.Counter(b)).elements())
   def strip(s):return re.sub(r'    - target:.*?(?=    - target:|    m_RemovedComponents:)','',s,flags=re.S)
   safe=not missing and strip(block)==strip(other) and all(re.search(r"propertyPath: '?m_Materials.Array.data\[\d+\]",v) for v in extra)
  deltas.append({'path':n,'fileID':fid,'kind':kind,'presentationOnly':safe})
  if not safe:violations.append({'path':n,'fileID':fid,'kind':kind})
imports=[]
for line in (ev/'selection.tsv').read_text().splitlines():
 _,src,dest=line.split('\t');p=root/'Assets/_Project/Art/LivingDungeon'/dest;imports.append({'source':src,'destination':p.relative_to(root).as_posix(),'sha256':sha(p),'identical':sha(p)==sha(pathlib.Path(src))})
out={'modified':changed,'added':added,'deleted':deleted,'existingGUIDChanges':guidchanges,'externalCount':len(sources),'externalMismatches':bad,'protectedFiles':len(protected),'protectedMismatches':protectedbad,'gameplayYamlViolations':violations,'scenePresentationChanges':deltas,'imports':imports}
(ev/'integrity-manifest.json').write_text(json.dumps(out,indent=2));(ev/'final-file-hashes.json').write_text(json.dumps([{'path':n,'sha256':h} for n,h in sorted(now.items())],indent=2))
print(json.dumps({k:v for k,v in out.items() if k not in ['added','imports','scenePresentationChanges']},indent=2));print('Added',len(added),'imports',len(imports))
assert not deleted and not guidchanges and not bad and not protectedbad and not violations and all(v['identical'] for v in imports)
