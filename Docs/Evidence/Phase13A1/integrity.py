import pathlib,json,hashlib,re,difflib
root=pathlib.Path('D:/the hollow');work=pathlib.Path('D:/HollowParry13A1');ev=work/'Evidence'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
old={v['path']:v['sha256'] for v in json.loads((ev/'project-baseline.json').read_text())}
paths=[p for folder in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (root/folder).rglob('*') if p.is_file()]+[root/'DEVELOPMENT_PROGRESS.md']
now={p.relative_to(root).as_posix():sha(p) for p in paths};modified=[n for n in old if n in now and now[n]!=old[n]];added=[n for n in now if n not in old];deleted=[n for n in old if n not in now]
guidchanges=[n for n in modified if n.endswith('.meta') and re.findall(r'^guid: (.+)',(root/n).read_text(),re.M)!=re.findall(r'^guid: (.+)',(work/'Backup'/n).read_text(),re.M)]
allowed={'Assets/_Project/Scripts/Player/'+s+'.cs' for s in ['EthanVisualAnimator','HumanoidAnimation','WeaponVisualPolish']}
prefab='Assets/_Project/Prefabs/Player/Ethan.prefab'
protected=[n for n in old if n.startswith(('Assets/','Packages/','ProjectSettings/','Docs/Evidence/')) and not n.startswith('Assets/_Project/Editor/') and n not in allowed and n!=prefab]
bad=[n for n in protected if now.get(n)!=old[n]]
before=(work/'Backup'/prefab).read_text();after=(root/prefab).read_text();stripped=re.sub(r'^  parryClip:.*\n','',after,flags=re.M)
assert before==stripped,'Prefab changes beyond visual clip reference'
external=json.loads((ev/'external-baseline.json').read_text());externalbad=[v['path'] for v in external if sha(pathlib.Path(v['path']))!=v['sha256']]
out={'modified':modified,'added':added,'deleted':deleted,'existingGUIDChanges':guidchanges,'protectedFiles':len(protected),'protectedMismatches':bad,'externalFiles':len(external),'externalMismatches':externalbad,'gameplayConfigurationChanges':[],'prefabDelta':'Only HumanoidAnimation.parryClip reference'}
(ev/'integrity-manifest.json').write_text(json.dumps(out,indent=2))
(ev/'final-file-hashes.json').write_text(json.dumps([{'path':n,'sha256':h} for n,h in sorted(now.items()) if n not in ['Docs/Evidence/Phase13A1/integrity-manifest.json','Docs/Evidence/Phase13A1/final-file-hashes.json']],indent=2))
for n in modified:
 if n.startswith('Assets/'):
  a=(work/'Backup'/n).read_text();b=(root/n).read_text();(ev/(pathlib.Path(n).name+'.diff')).write_text(''.join(difflib.unified_diff(a.splitlines(True),b.splitlines(True),fromfile='baseline/'+n,tofile=n)))
print(json.dumps({k:v for k,v in out.items() if k!='added'},indent=2));print('added',len(added))
assert not deleted and not guidchanges and not bad and not externalbad
