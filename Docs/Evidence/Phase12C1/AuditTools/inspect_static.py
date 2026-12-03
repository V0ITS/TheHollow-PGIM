import pathlib,json,re,tarfile,hashlib,collections,struct
w=pathlib.Path('D:/HollowMonsterAudit12C1');root=pathlib.Path('D:/THEHOLLOWmonster');game=pathlib.Path('D:/the hollow');e=w/'Evidence'
sha=lambda b:hashlib.sha256(b).hexdigest()
archive=json.loads((e/'archive-inventory.json').read_text())[0]['entries']; t=tarfile.open(w/'Creatures_Unity.audit.tar','r:');comp=[]
for row in archive:
 p=row['path']
 if not p.endswith('.fbx'):continue
 loose=root/'Creatures_FBX/Creatures'/p.removeprefix('Assets/')
 data=t.extractfile(row['guid']+'/asset').read()
 comp.append(dict(package=p,loose=str(loose),present=loose.exists(),identical=loose.exists() and sha(data)==sha(loose.read_bytes())))
(e/'package-fbx-comparison.json').write_text(json.dumps(comp,indent=2))
guid={}
for p in (game/'Assets/_Project/Scripts').rglob('*.cs.meta'):
 match=re.search(r'guid: (\w+)',p.read_text());guid[match[1]]=str(p.relative_to(game)).removesuffix('.meta')
prefabs={}
for p in (game/'Assets/_Project/Prefabs/Enemies').glob('*.prefab.meta'):
 prefabs[re.search(r'guid: (\w+)',p.read_text())[1]]=p.stem
scenes=[]
for p in (game/'Assets/_Project/Scenes').glob('*.unity'):
 text=p.read_text();components=[]
 for doc in re.split(r'(?=--- !u!)',text):
  for g,script in guid.items():
   if script.endswith(('EnemyBrain.cs','LastWarden.cs','EncounterFeedback.cs','Stage01Progress.cs','Stage02Progress.cs','Stage03Progress.cs','Stage04Progress.cs','Stage05Progress.cs')) and f'guid: {g}' in doc:components.append(dict(script=script,yaml=doc))
 refs={name:len(re.findall(r'm_SourcePrefab: \{fileID: \d+, guid: '+g,text)) for g,name in prefabs.items()}
 scenes.append(dict(scene=str(p.relative_to(game)),prefabInstances=refs,components=components))
(e/'existing-scene-audit.json').write_text(json.dumps(scenes,indent=2))
textures=[]
for p in root.rglob('*.png'):
 b=p.read_bytes();width,height=struct.unpack('>II',b[16:24]);textures.append(dict(path=str(p.relative_to(root)),width=width,height=height))
(e/'source-textures.json').write_text(json.dumps(textures,indent=2))
print('Package FBX',len(comp),'identical',sum(x['identical'] for x in comp),'missing',sum(not x['present'] for x in comp))
for s in scenes:
 if 'Stage0' in s['scene']:print(s['scene'],s['prefabInstances'],[(x['script'].split('/')[-1],re.findall(r'(?:bossName|kind|phaseThreshold|transitionPause): (.+)',x['yaml'])) for x in s['components']])
print('Texture source dimensions',dict(collections.Counter((x['width'],x['height']) for x in textures)))
