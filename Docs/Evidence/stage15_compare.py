"""Publish eligibility, per-run tails and run-to-run spread; never pool invalid runs."""
import csv,json,statistics,runpy
from pathlib import Path
E=Path(__file__).resolve().parent
v=runpy.run_path(str(E/'stage15.py'))
rows=[]
for p in sorted(E.glob('stage15-*-launch.json')):
    label=p.name.removesuffix('-launch.json')
    if not (E/(label+'-performance.json')).exists():continue
    validity=v['validate'](label);perf=json.loads((E/(label+'-performance.json')).read_text())
    row={'label':label,**validity,'segments':{s:perf[s] for s in ['skeleton','enemies']}}
    telemetry=E/(label+'-gpu.csv')
    if telemetry.exists():
        samples=list(csv.DictReader(telemetry.open(),skipinitialspace=True));temp=[float(s['temperature.gpu']) for s in samples if s.get('temperature.gpu','').isdigit()]
        row['thermal']={'samples':len(samples),'gpuTemperatureMin':min(temp) if temp else None,'gpuTemperatureMax':max(temp) if temp else None,'gpuTemperatureMedian':statistics.median(temp) if temp else None,'scope':'1Hz GPU only, whole run including warmup. CPU/package thermals and throttle reason unavailable.'}
    rows.append(row)
groups={}
for variant in ['a','b']:
    primary={'a':['stage15-locked-a1','stage15-locked-a2'],'b':['stage15-locked-b4','stage15-locked-b5']}
    valid=[r for r in rows if r['label'] in primary[variant] and r['eligible']]
    groups[variant]={}
    for seg in ['skeleton','enemies']:
        groups[variant][seg]={k:{'min':min(vals),'max':max(vals),'mean':statistics.mean(vals),'runs':len(vals)} for k in ['medianMs','p95Ms','p99Ms','maxMs'] if (vals:=[r['segments'][seg][k] for r in valid])}
(E/'stage15-comparison.json').write_text(json.dumps({'runs':rows,'lockedValidSpread':groups,'uncertainty':'Two samples per variant are descriptive, not confidence intervals or proof of variance-only explanation. GPU thermal ranges overlap does not control CPU/package state. Sequential order may drift.'},indent=2))
for r in rows:
    if 'locked' in r['label']:print(r['label'],r['eligible'],[(s,*(round(r['segments'][s][k],3) for k in ['medianMs','p95Ms','p99Ms','maxMs'])) for s in r['segments']],r.get('thermal'))
