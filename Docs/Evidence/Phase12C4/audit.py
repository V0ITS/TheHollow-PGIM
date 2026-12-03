import pathlib,hashlib,json,shutil,collections,re,zipfile,datetime
root=pathlib.Path('D:/the hollow');work=pathlib.Path('D:/HollowEnvironment12C4');ev=work/'Evidence';ev.mkdir(parents=True,exist_ok=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
files=[p for folder in ['Assets','Packages','ProjectSettings','Docs','.planning'] for p in (root/folder).rglob('*') if p.is_file()]+[root/'DEVELOPMENT_PROGRESS.md']
manifest=[]
for p in files:
    name=p.relative_to(root).as_posix();dest=work/'Backup'/name;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,dest);h=sha(p);assert h==sha(dest);manifest.append({'path':name,'sha256':h})
external=[];docs=[]
for folder in ['D:/THEHOLLOWenvironment','D:/THEHOLLOWmonster']:
    for p in pathlib.Path(folder).rglob('*'):
        if not p.is_file():continue
        external.append({'path':p.as_posix(),'bytes':p.stat().st_size,'sha256':sha(p)})
        if folder.endswith('environment') and (p.suffix.lower() in ['.txt','.md','.docx'] or 'license' in p.name.lower()):
            text=''
            if p.suffix.lower()=='.docx':
                with zipfile.ZipFile(p) as z:text=re.sub('<[^>]+>',' ',z.read('word/document.xml').decode())
            else:text=p.read_text(errors='replace')
            docs.append({'path':p.as_posix(),'text':text})
assert all(sha(root/v['path'])==v['sha256'] for v in manifest)
(ev/'project-baseline.json').write_text(json.dumps(manifest,indent=2));(ev/'external-baseline.json').write_text(json.dumps(external,indent=2));(ev/'source-documents.json').write_text(json.dumps(docs,indent=2))
env=[v for v in external if 'THEHOLLOWenvironment/' in v['path']];packs={}
for v in env:
    rel=v['path'].split('THEHOLLOWenvironment/')[1];pack=rel.split('/')[0];packs.setdefault(pack,collections.Counter())[pathlib.Path(rel).suffix.lower()]+=1
(ev/'pack-summary.json').write_text(json.dumps(packs,indent=2));(ev/'environment-files.txt').write_text('\n'.join(v['path'] for v in env))
result={'time':datetime.datetime.now().isoformat(),'projectFiles':len(manifest),'externalFiles':len(external),'environmentFiles':len(env),'unstable':0}
(ev/'baseline-result.json').write_text(json.dumps(result,indent=2));print(result);print(json.dumps(packs,indent=2))
