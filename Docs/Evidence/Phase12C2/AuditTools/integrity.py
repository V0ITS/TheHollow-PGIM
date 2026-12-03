import hashlib,json,pathlib,re,shutil
root=pathlib.Path('D:/the hollow'); work=pathlib.Path('D:/HollowMonster12C2'); evidence=work/'Evidence'
def load(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest().upper()
baseline=load(evidence/'project-baseline.json'); old={v['path']:v for v in baseline}
# Earlier integrated attempts invoked the existing unconditional 12B5A capture helper.
# Retain these new outputs as 12C2 evidence and restore only the known generated captures.
restored=[]
for name,item in old.items():
    if name.startswith('Docs/Evidence/Phase12B5A/humanoid-runtime-') and sha(root/name)!=item['sha256']:
        shutil.copy2(root/name,evidence/('pre-routing-'+pathlib.Path(name).name))
        shutil.copy2(work/'Backup'/name,root/name); restored.append(name)
paths=[p for base in ['Assets','Packages','ProjectSettings','.planning','Docs'] for p in (root/base).rglob('*') if p.is_file()]+[root/'DEVELOPMENT_PROGRESS.md']
current={p.relative_to(root).as_posix():sha(p) for p in paths}
changed=[n for n in old if n in current and old[n]['sha256']!=current[n]]
added=[n for n in current if n not in old]; deleted=[n for n in old if n not in current]
guidchanges=[]
for n in changed:
    if n.endswith('.meta'):
        match=re.search(r'^guid: (.+)$',(root/n).read_text(),re.M)
        if match and match[1]!=old[n]['guid']:guidchanges.append(n)
sources=load(evidence/'source-baseline.json'); external=pathlib.Path('D:/THEHOLLOWmonster')
sourcebad=[v['path'] for v in sources if not (external/v['path']).exists() or sha(external/v['path'])!=v['sha256']]
sourceadded=[p.relative_to(external).as_posix() for p in external.rglob('*') if p.is_file() and p.relative_to(external).as_posix() not in {v['path'] for v in sources}]
# Compare all original Unity YAML object records. Only visual renderer flags, Transform child
# lists, root component lists and EncounterFeedback.visual references may differ.
def records(text):return {m[1]:m[0] for m in re.finditer(r'^--- !u!\d+ &([\d-]+).*?(?=^--- !u!|\Z)',text,re.M|re.S)}
yaml=[]; violations=[]
for n in changed:
    if not n.endswith(('.prefab','.unity')):continue
    before=records((work/'Backup'/n).read_text()); after=records((root/n).read_text())
    delta=[]
    for fid,block in before.items():
        if fid not in after:violations.append(n+': removed '+fid);continue
        other=after[fid]
        if block==other:continue
        kind=block.splitlines()[1]
        a,b=block,other
        if kind=='Transform:':
            a=re.sub(r'  m_Children:.*?(?=  m_Father:)', '',a,flags=re.S);b=re.sub(r'  m_Children:.*?(?=  m_Father:)', '',b,flags=re.S)
        elif kind=='GameObject:':
            a=re.sub(r'  m_Component:.*?(?=  m_Layer:)', '',a,flags=re.S);b=re.sub(r'  m_Component:.*?(?=  m_Layer:)', '',b,flags=re.S)
        elif kind=='MeshRenderer:':
            a=re.sub(r'  m_Enabled: [01]','',a);b=re.sub(r'  m_Enabled: [01]','',b)
        elif 'guid: 921235910114cf04ba6c0f58fc1d721d' in a:
            a=re.sub(r'  visual: .*','',a);b=re.sub(r'  visual: .*','',b)
        safe=a==b
        delta.append({'fileID':fid,'kind':kind,'visualOnly':safe})
        if not safe:violations.append(n+': '+fid+' '+kind)
    yaml.append({'path':n,'originalObjects':len(before),'newObjects':len(set(after)-set(before)),'changes':delta})
protected=[n for n in old if n.startswith(('Assets/_Project/Scripts/','Assets/_Project/Prefabs/Player','Assets/_Project/Art/Animations','Packages/','ProjectSettings/')) and n!='Assets/_Project/Scripts/Combat/EncounterFeedback.cs']
protectedbad=[n for n in protected if current.get(n)!=old[n]['sha256']]
imports=[]
for line in sorted(set((evidence/'imports.tsv').read_text().splitlines())):
    source,dest=line.split('\t'); imports.append({'source':source,'destination':dest,'sha256':sha(root/dest),'identical':sha(root/dest)==sha(external/source)})
out={'modified':changed,'added':added,'deleted':deleted,'existingGUIDChanges':guidchanges,'projectBaselineCount':len(old),'externalCount':len(sources),'externalMismatches':sourcebad,'externalAdded':sourceadded,'protectedFiles':len(protected),'protectedMismatches':protectedbad,'yamlGameplayViolations':violations,'yaml':yaml,'imports':imports,'restoredPriorGeneratedCaptures':restored}
(evidence/'integrity-manifest.json').write_text(json.dumps(out,indent=2))
(evidence/'final-file-hashes.json').write_text(json.dumps([{'path':n,'sha256':h} for n,h in sorted(current.items())],indent=2))
print(json.dumps({k:v for k,v in out.items() if k not in ('added','yaml','imports')},indent=2));print('Added:',len(added),'Imported:',len(imports))
