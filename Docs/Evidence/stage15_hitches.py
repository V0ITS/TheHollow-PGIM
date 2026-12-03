"""Correlate existing frame records without treating inclusive markers as additive."""
import csv,json,sys
from pathlib import Path
E=Path(__file__).resolve().parent
def analyze(label):
    frames=list(csv.DictReader((E/(label+'-frames.tsv')).open(),delimiter='\t'))
    trace=list(csv.DictReader((E/(label+'-runtime-trace.tsv')).open(),delimiter='\t'))
    elapsed=0;events=[]
    for i,(f,t) in enumerate(zip(frames,trace)):
        elapsed+=float(f['wallMs'])/1000
        if t['segment'] not in ['skeleton','enemies'] or float(f['wallMs'])<25:continue
        neighbors=[]
        for j in range(max(0,i-2),min(len(frames),i+3)):
            neighbors.append({'frame':frames[j],'trace':trace[j]})
        events.append({'sample':i,'secondsSinceMeasurementStart':elapsed,'wallMs':float(f['wallMs']),'focusChangedNearby':any(trace[j]['focused']!=trace[j-1]['focused'] for j in range(max(1,i-2),min(len(trace),i+3))),'gcChangedNearby':any(trace[j]['gc0']!=trace[j-1]['gc0'] for j in range(max(1,i-2),min(len(trace),i+3))),'audioVoiceCounts':[trace[j]['voices'] for j in range(max(0,i-2),min(len(trace),i+3))],'neighbors':neighbors})
    result={'label':label,'events':events,'timeBasis':'Cumulative wall time since observer measurement start, not exact UTC. Original recorder may lag wall interval by a frame: inspect neighbors.','gaps':['No CPU scheduler/context-switch stack trace','No per-call Physics query timing','AI loop does not isolate EnemyBrain or NavMesh requests','No exact asset-load or VFX/audio event timestamps','Original132/110ms capture has no thermal/power telemetry','GPU marker0 is unavailable, not proof GPU was idle','No timestamped Present/driver/DPC trace; OS scheduling vs CPU work unresolved']}
    (E/(label+'-hitches.json')).write_text(json.dumps(result,indent=2));print(label,[(x['sample'],round(x['wallMs'],3),x['focusChangedNearby'],x['gcChangedNearby']) for x in events]);return result
if __name__=='__main__':analyze(sys.argv[1])
