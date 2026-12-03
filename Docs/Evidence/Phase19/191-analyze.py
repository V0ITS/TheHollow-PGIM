"""Read-only analysis of preserved attempts; writes new191 evidence only."""
import collections
import csv
import datetime
import hashlib
import json
import pathlib
import subprocess

R=pathlib.Path(__file__).resolve().parents[3]; E=R/'Docs/Evidence/Phase19'
def load(p): return json.loads(p.read_text())
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def rows(p):
    with p.open() as f: return list(csv.DictReader(f,delimiter='\t'))
def write(name,data):
    with (E/name).open('x',encoding='utf-8') as f: json.dump(data,f,indent=2)

inputs=[E/'qa-journey-02-launch.json',E/'qa-journey-02-timeout.json',E/'qa-journey-02/Player.log',
        E/'qa-journey-02/available-counters.tsv',E/'qa-journey-03-window-observation.json',
        E/'qa-journey-03/frames.tsv',E/'qa-journey-03/runtime-trace.tsv',E/'qa-journey-03/runtime-summary.json',
        E/'qa-focus-01-focus-events.json',E/'qa-focus-02-focus-events.json',
        E/'191-focus-01-result.json',E/'191-focus-01/external.jsonl',
        E/'191-sanctum-01-result.json',E/'191-sanctum-01/external.jsonl']
sources=['Assets/_Project/Scripts/World/DevelopmentBuildProbe.cs',
         'Assets/_Project/Scripts/World/DevelopmentBuildProbe.Journey.cs',
         'Assets/_Project/Scripts/World/FiveRegionWorld.cs',
         'Assets/_Project/Scripts/World/WorldSession.cs',
         'Assets/_Project/Scripts/World/WorldRegion.cs',
         'Assets/_Project/Scripts/World/SanctumProductionRegion.cs',
         'Assets/_Project/Scripts/UI/Stage01HUD.cs', 'ProjectSettings/ProjectSettings.asset',
         'Docs/Evidence/Phase16/run.py','Docs/Evidence/Phase19/qa_windows.py',
         'Docs/Evidence/Phase19/focus_experiment.py','Docs/Evidence/Phase19/post_verify.py']
inputs += [R/x for x in sources]
timings={p.relative_to(R).as_posix():{'mtimeUtc':datetime.datetime.fromtimestamp(p.stat().st_mtime,datetime.timezone.utc).isoformat(),'bytes':p.stat().st_size} for p in inputs[:4]}
launch=(E/'qa-journey-02-launch.json').stat().st_mtime
last=(E/'qa-journey-02/Player.log').stat().st_mtime
timeout=(E/'qa-journey-02-timeout.json').stat().st_mtime
frame=rows(E/'qa-journey-03/frames.tsv');trace=rows(E/'qa-journey-03/runtime-trace.tsv')
worst=max(range(len(frame)),key=lambda i:float(frame[i]['wallMs']))
assert worst==22125
windows=load(E/'qa-journey-03-window-observation.json')['samples']
sample_windows=[w for s in windows for w in s.get('windows',[])]
visible=[w for w in sample_windows if w['visible']]
historical={
 'timeout':{'status':'OPEN_UNATTRIBUTED','externalTerminateExit':1,'timeoutSeconds':1350,
  'lastLogWriteAfterLaunchSeconds':last-launch,'timeoutAfterLaunchSeconds':timeout-launch,
  'noLogWritesBeforeTerminationSeconds':timeout-last,'timestamps':timings,
  'timestampCaveat':'Filesystem timestamps not main-thread heartbeat; log has no per-line timestamps',
  'missing':['final trace','final summary','memory samples lost on runner exception','OS windows','native stacks','focus callbacks','timeScale heartbeat'],
  'nextCode':'Navigate(12,-8,334) -> synchronous NavMesh.CalculatePath -> realtime45s WalkTo per corner -> realtime200s Fight',
  'eliminatedAsSoleMechanism':['scaled WaitForSeconds deadlock (QA uses realtime)','normal seam async scene wait (all preloaded beforeReady)','ordinary timeScale0 while Update continues (realtime watchdogs still execute)'],
  'remaining':['main-thread/native block including pathfinding/render/driver','engine focus/occlusion message-loop suspension','external process/thread suspension or host interruption','other missing main-thread progress; no retained stacks distinguish'],
  'resolution':'NOT RESOLVED; successful scoped repeat is not historical attribution'},
 'journey03FocusMismatch':{'windowsSamples':len(windows),'visibleWindowSamples':len(visible),
  'osForegroundOwnedSamples':sum(w['foreground'] for w in sample_windows),
  'unityFocusedTrueFrames':sum(t['focused']=='True' for t in trace),'unityFrames':len(trace),
  'interpretation':'Two independently sampled channels disagree. OS foreground=false means no owned foreground HWND, NOT necessarily HWND0. Existing native HWND typing already pointer-sized; no truncation evidence. Application.isFocused is engine-reported, not OS identity proof. Callback chronology absent.'},
 'journey03Outlier':{'status':'OPEN_UNATTRIBUTED','frame':worst,'frameData':frame[worst],
  'neighbors':trace[worst-2:worst+3],'gc0Delta':int(trace[worst]['gc0'])-int(trace[worst-1]['gc0']),
  'counterCaveat':'ProfilerRecorder LastValue is sampled previous marker, not exact event stack/causal breakdown; GC coincidence alone is not attribution.'},
 'historical1816ms':{'status':'OPEN_UNATTRIBUTED','milliseconds':1816.26,'newAttributionEvidence':False}}
targeted={}
for label in ('191-focus-01','191-sanctum-01'):
 d=load(E/(label+'-result.json'))
 ss=[x['sample'] for x in map(json.loads,(E/label/'external.jsonl').read_text().splitlines()) if 'sample' in x]
 stable=[s for s in ss if s['visible'] and not s['iconic']]
 targeted[label]={'status':d['status'],'wrapperExit':d['wrapperExit'],'playerExit':d['playerExit'],
  'termination':d['termination'],'sampleCount':len(ss),'visibleNotIconicSamples':len(stable),
  'ownedForegroundSamples':sum(s['foregroundHwnd']==s['hwnd'] and s['hwnd']!=0 for s in ss),
  'hungSamples':sum(s['hung'] for s in ss),'responsiveSamples':sum(s['responsive'] for s in ss),
  'cpuStartSeconds':ss[0]['cpuSeconds'],'cpuEndSeconds':ss[-1]['cpuSeconds'],
  'progress':[{k:x[k] for k in ('seconds','utc','checks')} for x in d['events'] if x['event']=='journeyProgress'],
  'focusRequests':[x for x in d['events'] if 'foreground' in x['event'].lower()],
  'unavailable':'No live Unity frames/timeScale/focus callbacks in existing executable at external stop; absent not false.'}

# Event log evidence is best effort, read only, and never treated as proof of absence.
cmd="""$start=[datetime]'2026-11-15T00:06:00Z'; $end=[datetime]'2026-11-15T00:30:00Z';
$reports=@(); foreach($name in @('System','Application')) {
  try { $all=@(Get-WinEvent -FilterHashtable @{LogName=$name;StartTime=$start;EndTime=$end} -ErrorAction Stop);
    $rows=@($all | Where-Object {$_.ProviderName -match 'Kernel-Power|Power-Troubleshooter|Display|Application Hang|Application Error|Windows Error Reporting' -or $_.Level -le 2} | Select-Object TimeCreated,Id,ProviderName,LevelDisplayName,Message);
    $reports += [pscustomobject]@{log=$name;query='OK';events=$rows;allEventsInWindow=$all.Count}
  } catch {$reports += [pscustomobject]@{log=$name;query='UNAVAILABLE_OR_EMPTY';error=$_.Exception.Message}}
}; ConvertTo-Json -Depth 6 -InputObject @($reports)"""
p=subprocess.run(['powershell.exe','-NoProfile','-Command',cmd],capture_output=True,text=True,timeout=30)
eventlog={'command':cmd,'exit':p.returncode,'output':json.loads(p.stdout or '[]'),'stderr':p.stderr,
          'caveat':'No matching records cannot rule out suspension, native blocking, unlogged host events, or missing retention.'}
write('191-technical-analysis.json',{'historical':historical,'targeted':targeted,'windowsEventLogs':eventlog,
      'hashes':{p.relative_to(R).as_posix():sha(p) for p in inputs}})
print(json.dumps({'historicalTimeout':historical['timeout'],'targeted':targeted,'eventLogs':eventlog},indent=2))
