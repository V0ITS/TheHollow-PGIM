import pathlib,json,hashlib,tarfile,zipfile,shutil,collections,gzip,xml.etree.ElementTree as ET
w=pathlib.Path('D:/HollowMonsterAudit12C1'); e=w/'Evidence'; e.mkdir(parents=True,exist_ok=True)
root=pathlib.Path('D:/THEHOLLOWmonster'); game=pathlib.Path('D:/the hollow'); audit=w/'UnityAudit'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
files=list(p for p in root.rglob('*') if p.is_file())
inventory=[dict(path=str(p.relative_to(root)),bytes=p.stat().st_size,sha256=sha(p)) for p in files]
(e/'external-inventory.json').write_text(json.dumps(inventory,indent=2))
if not (e/'game-baseline.json').exists():
 (e/'game-baseline.json').write_text(json.dumps({str(p):sha(p) for f in ['Assets','Packages','ProjectSettings'] for p in (game/f).rglob('*') if p.is_file()},indent=2))
licenses=[]
for p in files:
 if p.suffix=='.txt':licenses.append(dict(path=str(p.relative_to(root)),text=p.read_text(errors='replace')))
 if p.suffix=='.docx':
  z=zipfile.ZipFile(p);licenses.append(dict(path=str(p.relative_to(root)),text=' '.join(ET.fromstring(z.read('word/document.xml')).itertext())))
(e/'source-documents.json').write_text(json.dumps(licenses,indent=2))
archives=[]
for p in files:
 if p.suffix=='.zip':
  z=zipfile.ZipFile(p);archives.append(dict(path=str(p),entries=z.namelist()))
 if p.suffix=='.unitypackage':
  unpacked=w/'Creatures_Unity.audit.tar'
  if not unpacked.exists():
   with gzip.open(p,'rb') as src,unpacked.open('wb') as dst:shutil.copyfileobj(src,dst)
  t=tarfile.open(unpacked,'r:'); rows=[]
  for m in t.getmembers():
   if not m.name.endswith('/pathname'):continue
   name=t.extractfile(m).read().decode();g=m.name.split('/')[0]
   rows.append(dict(guid=g,path=name))
   if pathlib.Path(name).suffix in ['.cs','.shader','.hlsl','.mat','.prefab','.json','.asset']:
    out=w/'PackageInspection'/name;out.parent.mkdir(parents=True,exist_ok=True);out.write_bytes(t.extractfile(g+'/asset').read())
   if name.endswith('.fbx'):
    out=w/'PackageInspection'/(name+'.meta');out.parent.mkdir(parents=True,exist_ok=True);out.write_bytes(t.extractfile(g+'/asset.meta').read())
  archives.append(dict(path=str(p),entries=rows))
(e/'archive-inventory.json').write_text(json.dumps(archives,indent=2))
for f in ['Packages','ProjectSettings']:shutil.copytree(game/f,audit/f,dirs_exist_ok=True)
copied=[]
for p in files:
 rel=p.relative_to(root);s=str(rel).replace('\\','/')
 if p.suffix.lower() not in ['.fbx','.png','.json'] or s.startswith('Creatures_Godot'):continue
 out=audit/'Assets/Sources'/rel;out.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,out);copied.append(str(out.relative_to(audit)))
(e/'audit-imports.json').write_text(json.dumps(copied,indent=2))
print('External files',len(files),'formats',dict(collections.Counter(p.suffix for p in files)))
print('Audit copied',len(copied),'FBX',sum(p.endswith('.fbx') for p in copied),'ZIP',sum(p.suffix=='.zip' for p in files))
