"""Remove only this phase's superseded traversal encodes; retain final video and all failure diagnostics."""
import pathlib,json,hashlib,subprocess,os,collections,ctypes
r=pathlib.Path('D:/the hollow');e=r/'Docs/Evidence/Phase14C'
proc=subprocess.check_output(['powershell','-NoProfile','-Command',"Get-CimInstance Win32_Process | Where-Object {$_.Name -match 'Unity|ffmpeg|opencode'} | Select-Object Name,CommandLine | ConvertTo-Json"],text=True)
processes=json.loads(proc);assert not any(x['Name'].lower().startswith(('unity','ffmpeg')) for x in processes)
assert len([x for x in processes if x['Name'].lower()=='opencode.exe' and 'serve' not in (x['CommandLine'] or '')])<=1
assert (e/'three-region-final-08/continuous-automated-traversal.mp4').is_file()
manifest=e/'temporary-cleanup.json'
if not manifest.exists():
 rows=[]
 for label in ['three-region-01','three-region-final-02','three-region-final-03','three-region-final-04','three-region-final-05','three-region-final-06']:
  p=e/label/'continuous-automated-traversal.mp4'
  rows.append(dict(path=p.relative_to(r).as_posix(),bytes=p.stat().st_size,sha256=hashlib.sha256(p.read_bytes()).hexdigest(),reason='Superseded automated traversal encode; final-08 covers same complete route. Failure logs, state/combat captures and trace retained; failures occur after traversal.'))
 kernel=ctypes.WinDLL('kernel32',use_last_error=True);kernel.CreateFileW.argtypes=[ctypes.c_wchar_p,ctypes.c_uint32,ctypes.c_uint32,ctypes.c_void_p,ctypes.c_uint32,ctypes.c_uint32,ctypes.c_void_p];kernel.CreateFileW.restype=ctypes.c_void_p;kernel.CloseHandle.argtypes=[ctypes.c_void_p]
 for row in rows:
  p=r/row['path'];h=kernel.CreateFileW(str(p),0x80000000,0,None,3,0,None)
  assert h!=ctypes.c_void_p(-1).value,p
  kernel.CloseHandle(h)
 manifest.write_text(json.dumps(dict(deleted=rows,bytes=sum(x['bytes'] for x in rows),processes=processes),indent=2))
 for row in rows:(r/row['path']).unlink()
baseline=json.loads((e/'baseline.json').read_text());groups=collections.defaultdict(lambda:dict(bytes=0,files=0))
for base,dirs,files in os.walk(r):
 for name in files:
  p=pathlib.Path(base)/name;rel=p.relative_to(r);key=rel.parts[0] if len(rel.parts)>1 else '(root)';groups[key]['bytes']+=p.stat().st_size;groups[key]['files']+=1
after=sum(x['bytes'] for x in groups.values());evidence=sum(p.stat().st_size for p in e.rglob('*') if p.is_file())
result=dict(beforeBytes=baseline['totalBytes'],afterBytes=after,increaseBytes=after-baseline['totalBytes'],groups=dict(groups),evidenceBytes=evidence,temporaryBytesRemoved=json.loads(manifest.read_text())['bytes'],measurement='Logical file bytes; includes regenerated active project Unity caches and retained evidence. Measured before writing this storage result; subsequent documentation updates are additional bytes.')
(e/'storage-final.json').write_text(json.dumps(result,indent=2));print(json.dumps(result,indent=2))
