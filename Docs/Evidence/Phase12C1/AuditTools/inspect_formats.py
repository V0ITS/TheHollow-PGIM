import pathlib,json,struct,collections,urllib.request
w=pathlib.Path('D:/HollowMonsterAudit12C1');root=pathlib.Path('D:/THEHOLLOWmonster');rows=[]
for p in root.rglob('*'):
 if p.suffix not in ['.glb','.gltf']:continue
 if p.suffix=='.gltf':d=json.loads(p.read_text())
 else:
  b=p.read_bytes();length,kind=struct.unpack_from('<II',b,12);d=json.loads(b[20:20+length])
 rows.append(dict(path=str(p.relative_to(root)),meshes=len(d.get('meshes',[])),skins=len(d.get('skins',[])),animations=[a.get('name','unnamed') for a in d.get('animations',[])],bones=[len(s.get('joints',[])) for s in d.get('skins',[])]))
(w/'Evidence/alternate-format-inventory.json').write_text(json.dumps(rows,indent=2))
url='https://quaternius.com/packs/ultimatemonsters.html'
try:
 data=urllib.request.urlopen(url).read();(w/'Evidence/ultimate-monsters-official.html').write_bytes(data)
except Exception as e:print(e)
inv=json.loads((w/'Evidence/external-inventory.json').read_text());packs={}
for x in inv:
 p=pathlib.PureWindowsPath(x['path']);name=p.parts[0];r=packs.setdefault(name,dict(files=0,bytes=0,formats=collections.Counter()));r['files']+=1;r['bytes']+=x['bytes'];r['formats'][p.suffix.lower()]+=1
(w/'Evidence/pack-summary.json').write_text(json.dumps(packs,indent=2))
print(json.dumps(packs,indent=2));print('Alternate models',len(rows))
