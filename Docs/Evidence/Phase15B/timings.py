"""Read completed equivalent probes without conflating discarded edges and latency."""
import pathlib,csv,json,statistics
e=pathlib.Path(__file__).parent
summary={}
for label in ['baseline-02','focused-final-02']:
 rows=list(csv.DictReader((e/label/'timings.tsv').open(),delimiter='\t'))
 groups={}
 for group in ['recovery','idle-movement']:
  selected=[x for x in rows if ('recovery' in x['case'])==(group=='recovery')]
  accepted=[x for x in selected if x['result']=='accepted']
  groups[group]=dict(samples=len(selected),accepted=len(accepted),discarded=len(selected)-len(accepted))
  for col in rows[0]:
   if not col.endswith('_ms'):continue
   values=[float(x[col]) for x in accepted]
   groups[group][col]=dict(min=min(values),median=statistics.median(values),max=max(values)) if values else None
 summary[label]=groups
print(json.dumps(summary,indent=2))
