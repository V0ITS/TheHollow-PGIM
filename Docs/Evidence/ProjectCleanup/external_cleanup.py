"""Narrow external-cache cleanup authorized by the user's automatic cleanup directive.
No asset, backup, evidence, package-cache or active-project deletion.
"""
import pathlib, os, json, hashlib, gzip, subprocess, ctypes, stat, datetime

PROJECT=pathlib.Path('D:/the hollow')
OUT=PROJECT/'Docs/Evidence/ProjectCleanup'
NAMES=['HollowAtmosphere12C5','HollowAudit12B5A','HollowCleanup20261027','HollowConnected12C6','HollowEnvironment12C4','HollowMonster12C2','HollowMonster12C3','HollowMonsterAudit12C1','HollowOneWorld14','HollowParry13A1']
AUDITS={'HollowAudit12B5A','HollowMonsterAudit12C1','HollowOneWorld14'}
PREFIXES=('DataStore/','Bee/artifacts/','Bee/CachedNodeOutput/','BurstCache/JIT/','ShaderCache/','ScriptAssemblies/')
DATABASES={'ArtifactDB','ArtifactDB-lock','SourceAssetDB','SourceAssetDB-lock','ShaderCache.db'}
RESULT=OUT/'external-cleanup-result.json'
assert not RESULT.exists(), 'Refuse overwrite of completed cleanup record'

def sha_stream(f):
 h=hashlib.sha256()
 for b in iter(lambda:f.read(1024*1024),b''):h.update(b)
 return h.hexdigest()
def sha(p):
 with p.open('rb') as f:return sha_stream(f)
def files(root):
 for base,dirs,names in os.walk(root):
  for name in dirs+names:
   p=pathlib.Path(base)/name
   assert not p.lstat().st_file_attributes & stat.FILE_ATTRIBUTE_REPARSE_POINT, str(p)
  for name in names:yield pathlib.Path(base)/name
def row(p):return dict(path=str(p),bytes=p.stat().st_size,sha256=sha(p))
def processes():
 cmd="Get-CimInstance Win32_Process | Where-Object {$_.Name -match 'Unity|opencode|claude|codex|ffmpeg' -or $_.CommandLine -match 'D:[/\\\\]Hollow(?:Audit|Monster|OneWorld|Atmosphere|Connected|Environment|Parry|Cleanup)'} | Select-Object ProcessId,Name,CommandLine | ConvertTo-Json"
 data=json.loads(subprocess.check_output(['powershell','-NoProfile','-Command',cmd],text=True) or '[]')
 if isinstance(data,dict):data=[data]
 assert not any(x['Name'].lower().startswith('unity') for x in data),'Unity process running'
 assert len([x for x in data if x['Name'].lower()=='opencode.exe' and 'serve' not in (x['CommandLine'] or '')])<=1,'Concurrent agent'
 assert not any(x['Name'].lower() in ('claude.exe','codex.exe','ffmpeg.exe') for x in data),'Other writer'
 for x in data:
  if any(n.lower() in (x['CommandLine'] or '').lower() for n in NAMES):
   assert x['Name'].lower() in ('powershell.exe','python.exe'),'External workspace in use'
 return data

before_process=processes()
print('Process check passed',flush=True)
baseline=[];totals={}
for name in NAMES:
 root=pathlib.Path('D:/')/name;items=[row(p) for p in files(root)]
 totals[name]=dict(path=str(root),bytes=sum(x['bytes'] for x in items),files=len(items))
 baseline.extend(items)
 print('Inventoried',name,len(items),flush=True)
# Source packages and the complete active project source/docs/configuration are protected.
protected=[]
for folder in ['Assets','Packages','ProjectSettings','Docs','.planning']:
 protected.extend(row(p) for p in files(PROJECT/folder))
 print('Protected active',folder,flush=True)
protected.extend(row(p) for p in PROJECT.iterdir() if p.is_file())
for folder in ['D:/THEHOLLOWanimation','D:/THEHOLLOWmonster','D:/THEHOLLOWenvironment']:
 protected.extend(row(p) for p in files(pathlib.Path(folder)))
 print('Protected external assets',folder,flush=True)

targets=[];retained=[]
for item in baseline:
 p=pathlib.Path(item['path']);relative=p.relative_to(pathlib.Path('D:/'));name=relative.parts[0]
 cache=pathlib.Path('D:/')/name/'UnityAudit/Library'
 selected=False
 if name in AUDITS and p.is_relative_to(cache):
  rel=p.relative_to(cache).as_posix()
  selected=rel.startswith(PREFIXES) or rel in DATABASES
  # Keep diagnostic logs and any provenance/documentation even inside generated trees.
  if p.suffix.lower() in ('.log','.md','.txt','.html','.pdf') or any(s in p.name.lower() for s in ('license','notice','readme','provenance','attribution','copying')):selected=False
 if selected:
  targets.append(dict(item,classification='D',reason='Inactive isolated Unity audit: generated import/compiler/shader/assembly cache; Assets, Packages, ProjectSettings and package cache retained',recovery='Unity regenerates from retained audit inputs; no backup needed for disposable cache'))
 else:
  parts=relative.parts
  category='B' if 'Backup' in parts else 'C' if 'Evidence' in parts or p.suffix.lower() in ('.md','.pdf','.html') else 'F'
  retained.append(dict(item,classification=category,reason='Retain historical rollback/evidence/source or uncertain provenance; no deletion based on duplicates'))

tar=pathlib.Path('D:/HollowMonsterAudit12C1/Creatures_Unity.audit.tar')
source=pathlib.Path('D:/THEHOLLOWmonster/Creatures_Unity.unitypackage')
with gzip.open(source,'rb') as f:expanded_hash=sha_stream(f)
assert expanded_hash==sha(tar),'Expanded source package differs'
tar_item=next(x for x in retained if x['path']==str(tar));retained.remove(tar_item)
targets.append(dict(row(tar),classification='D',reason='Temporary uncompressed archive created by prepare.py; exact SHA256 of gzip-expanded original unitypackage verified',recovery=str(source),expandedSha256=expanded_hash))

manifest=dict(created=datetime.datetime.now().isoformat(),authorization='User AUTOMATIC EXTERNAL FOLDER CLEANUP; verified disposable only',before=totals,targets=targets,retained=retained,protected=protected,processes=before_process)
(OUT/'external-cleanup-manifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
print('Manifest ready',len(targets),'verified disposable files',flush=True)

# Exclusive Windows open rejects any file held by another process before deletion.
kernel=ctypes.WinDLL('kernel32',use_last_error=True)
kernel.CreateFileW.argtypes=[ctypes.c_wchar_p,ctypes.c_uint32,ctypes.c_uint32,ctypes.c_void_p,ctypes.c_uint32,ctypes.c_uint32,ctypes.c_void_p]
kernel.CreateFileW.restype=ctypes.c_void_p
kernel.CloseHandle.argtypes=[ctypes.c_void_p]
def available(p):
 h=kernel.CreateFileW(str(p),0x80000000,0,None,3,0,None)
 if h==ctypes.c_void_p(-1).value:raise OSError(ctypes.get_last_error(),'File in use or inaccessible',str(p))
 kernel.CloseHandle(h)
processes()
for item in targets:available(pathlib.Path(item['path']))
deleted=[];removed_dirs=[]
for item in targets:
 p=pathlib.Path(item['path']);assert sha(p)==item['sha256'];available(p);p.unlink();deleted.append(item)
 # Persist progress so a partial run is auditable.
 if len(deleted)%200==0:(OUT/'external-cleanup-deleted.json').write_text(json.dumps(deleted,indent=2))
(OUT/'external-cleanup-deleted.json').write_text(json.dumps(deleted,indent=2))
# Only remove emptied directories beneath explicitly selected cache prefixes.
for name in AUDITS:
 for prefix in PREFIXES:
  root=pathlib.Path('D:/')/name/'UnityAudit/Library'/prefix
  if not root.exists():continue
  for base,dirs,names in os.walk(root,topdown=False):
   p=pathlib.Path(base)
   if not any(p.iterdir()):p.rmdir();removed_dirs.append(str(p))
bad=[x['path'] for x in retained+protected if not pathlib.Path(x['path']).is_file() or sha(pathlib.Path(x['path']))!=x['sha256']]
after={}
for name in NAMES:
 items=list(files(pathlib.Path('D:/')/name));after[name]=dict(bytes=sum(p.stat().st_size for p in items),files=len(items))
result=dict(before=totals,after=after,deletedFiles=len(deleted),deletedDirectories=len(removed_dirs),deletedTargetRoots=0,removedDirectories=removed_dirs,recoveredBytes=sum(x['bytes'] for x in deleted),protectedChecked=len(protected),retainedExternalChecked=len(retained),mismatches=bad,processesAfter=processes(),validation='SHA256 every retained external file and active source/docs/configuration plus original external asset source directories',unityRegressionRun=False,reasonNoUnityRun='No active Unity source/asset/configuration affected; avoid rebuilding disposable audit caches')
RESULT.write_text(json.dumps(result,indent=2),encoding='utf-8')
assert not bad,bad
assert sum(x['bytes'] for x in totals.values())-sum(x['bytes'] for x in after.values())==result['recoveredBytes']
print(json.dumps({k:v for k,v in result.items() if k not in ('removedDirectories','processesAfter')},indent=2))
