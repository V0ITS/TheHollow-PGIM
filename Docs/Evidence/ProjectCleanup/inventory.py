import pathlib,os,json,hashlib,collections,datetime
root=pathlib.Path('D:/the hollow'); out=pathlib.Path('D:/HollowCleanup20261027');out.mkdir(exist_ok=True)
assert not (out/'inventory-before.json').exists()
def sha(p):
 h=hashlib.sha256()
 with p.open('rb') as f:
  for b in iter(lambda:f.read(1024*1024),b''):h.update(b)
 return h.hexdigest()
rows=[];sizes=collections.Counter();groups=collections.defaultdict(list)
for base,dirs,files in os.walk(root,followlinks=False):
 for n in dirs:
  assert not (pathlib.Path(base)/n).is_symlink(),'Link requires review'
 for n in files:
  p=pathlib.Path(base)/n;s=p.stat();rel=p.relative_to(root).as_posix()
  row={'path':str(p),'relative':rel,'bytes':s.st_size,'mtime_ns':s.st_mtime_ns};rows.append(row)
  sizes[rel.split('/')[0]]+=s.st_size
  sizes['/'.join(rel.split('/')[:2])]+=s.st_size if '/' in rel else 0
  groups[s.st_size].append(row)
for row in rows:
 # Complete content inventory supports duplicate analysis and immutable deletion targets.
 row['sha256']=sha(pathlib.Path(row['path']))
 rel=row['relative'];row['classification']='D';row['decision']='Preserve; dependency or editor state'
 if rel.startswith(('Docs/','.planning/')) or pathlib.Path(rel).name.lower().startswith(('readme','license','attribution')) or rel=='DEVELOPMENT_PROGRESS.md':row.update(classification='B',decision='Preserve documentation/evidence/provenance')
 elif rel.startswith('Assets/'):row.update(classification='A',decision='Preserve source, regression, tooling and incomplete migration; dependency audit required')
 elif rel.startswith(('Library/Bee/','Library/BurstCache/','Library/ShaderCache/','Library/TempArtifacts/')):row.update(classification='C-candidate',decision='Generated compiler/shader/temp cache; verify provenance and backup before deletion')
 elif rel.startswith('Logs/'):row.update(classification='D',decision='Preserve historical diagnostics; not assumed disposable')
(out/'inventory-before.json').write_text(json.dumps(rows,indent=2))
dups=[]
for size,group in groups.items():
 if len(group)<2 or size==0:continue
 byhash=collections.defaultdict(list)
 for r in group:byhash[r['sha256']].append(r['relative'])
 for h,paths in byhash.items():
  if len(paths)>1:dups.append({'bytesEach':size,'sha256':h,'paths':paths,'decision':'Preserve unless independently classified generated cache; hashes do not prove redundant GUID identity'})
(out/'duplicates.json').write_text(json.dumps(sorted(dups,key=lambda r:r['bytesEach']*(len(r['paths'])-1),reverse=True),indent=2))
summary={'time':datetime.datetime.now().isoformat(),'files':len(rows),'bytes':sum(r['bytes'] for r in rows),'directories':dict(sizes.most_common()),'duplicateGroups':len(dups)}
(out/'size-before.json').write_text(json.dumps(summary,indent=2));print(json.dumps(summary,indent=2))
