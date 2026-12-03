"""Pin failed focus experiment and retry observations without converting them to PASS."""
import csv,json,pathlib,runpy
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase19'
V=runpy.run_path(str(E/'post_verify.py'));load=V['load'];sha=V['sha']
performance=load(E/'post-performance-investigation.json');assert performance['status']=='BLOCKED'
window=load(E/'qa-journey-03-window-observation.json');samples=window['samples']
paths=[E/'post-performance-investigation.json',E/'qa-journey-03-window-observation.json']
for label in ('qa-journey-03','qa-focus-01','qa-focus-02'):
    paths.extend(E/(label+suffix) for suffix in ('-launch.json','-result.json','-performance.json'))
    paths.extend(E/label/n for n in ('Player.log','runtime-summary.json','runtime-trace.tsv','frames.tsv'))
for label in ('qa-focus-01','qa-focus-02'):paths.append(E/(label+'-focus-events.json'))
out={'sourceFingerprint':V['V']['fingerprint'](),'status':'OPEN_UNATTRIBUTED / FOCUS_EXPERIMENT_INCONCLUSIVE',
     'batchWrapperExit':1,'batchFailure':'No measured focus-correlated hold gap; do not infer',
     'focusFailedCriteria':performance['failedCriteria'],
     'journey03Outliers':performance['runs']['qa-journey-03']['over100ms'],
     'windowObservation':{'sampleCount':len(samples),'observerErrors':[s for s in samples if 'observerError' in s],
         'foregroundSamples':sum(any(w['foreground'] for w in s.get('windows',[])) for s in samples),
         'iconicSamples':sum(any(w['iconic'] for w in s.get('windows',[])) for s in samples),
         'hungSamples':sum(any(w['hung'] for w in s.get('windows',[])) for s in samples)},
     'interpretation':[
         'Journey03 passes all16 fixture assertions and exits0/0; journey02 timeout remains unresolved.',
         'Journey03 frame22125 is101.1626ms during extended-idle; neighboring GC0 stays118 and Application.isFocused staysTrue. Main Thread100.0911ms; counters do not identify a cause.',
         'Read-only Win32 observer never records foreground, iconic or hung for journey03 while Unity reports focused. This discrepancy remains unresolved; do not equate the two focus signals.',
         'Focus01/02 minimize/restore events succeeded with holds2.0343777s/5.0286456s, but no corresponding frame gap or unfocused sample. Both windows were not foreground before intervention.',
         'Intervention/sample overlap and actual foreground baseline are not established. The experiment is inconclusive, not a successful reproduction or proof that suspension cannot occur.',
         'No speculative gameplay/settings fix or repeated completed suites; runtime and performance gates remain BLOCKED.'],
     'hashes':{p.relative_to(R).as_posix():sha(p) for p in paths}}
V['save']('final-runtime-observations.json',out)
print(json.dumps({k:out[k] for k in ('status','batchWrapperExit','windowObservation')},indent=2))
