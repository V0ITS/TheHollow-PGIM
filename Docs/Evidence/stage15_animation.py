"""Final-frame pose diagnostics; near-floor is a proxy, not a foot-contact sensor."""
import csv,json,math,statistics,sys
from pathlib import Path
def distance(a,b,keys):return math.sqrt(sum((float(a[k])-float(b[k]))**2 for k in keys))
def analyze(folder):
    folder=Path(folder);rows=list(csv.DictReader((folder/'final-poses.tsv').open(),delimiter='\t'))
    out={};boundaries=[]
    for label in dict.fromkeys(r['case'] for r in rows):
        rr=[r for r in rows if r['case']==label];angles=[];feet={}
        for a,b in zip(rr,rr[1:]):
            if int(b['frame'])!=int(a['frame'])+1:continue
            dot=min(1,abs(sum(float(a[k])*float(b[k]) for k in 'xyzw')));angles.append(math.degrees(2*math.acos(dot)))
        for foot in ['left','right']:
            if foot+'Y' not in rr[0]:continue
            # Height relative to fixture plane200; individual boot-bone offset is retained.
            low=min(float(r[foot+'Y']) for r in rr);drifts=[];speeds=[];current=[]
            for r in rr:
                near=float(r[foot+'Y'])<=low+.025
                if near:
                    if current and int(r['frame'])!=int(current[-1]['frame'])+1:
                        current=[]
                    current.append(r)
                    if len(current)>1:speeds.append(distance(current[-2],r,[foot+'X',foot+'Z'])/max(.0001,float(r['dt'])))
                elif current:
                    if len(current)>=4:drifts.append(distance(current[0],current[-1],[foot+'X',foot+'Z']))
                    current=[]
            if len(current)>=4:drifts.append(distance(current[0],current[-1],[foot+'X',foot+'Z']))
            feet[foot]={'lowestBoneHeight':low,'nearFloorWindowCount':len(drifts),'maxWindowDriftM':max(drifts,default=0),'medianNearFloorSpeedMps':statistics.median(speeds) if speeds else None}
        out[label]={'frames':len(rr),'maxArmDegrees':max(angles,default=0),'feet':feet}
    for a,b in zip(rows,rows[1:]):
        if a['motion']!=b['motion'] and int(b['frame'])==int(a['frame'])+1:
            dot=min(1,abs(sum(float(a[k])*float(b[k]) for k in 'xyzw')))
            boundaries.append({'case':b['case'],'from':a['motion'],'to':b['motion'],'frame':int(b['frame']),'armDegrees':math.degrees(2*math.acos(dot))})
    result={'cases':out,'motionBoundaries':boundaries,'limitations':'World-space foot-bone drift within25mm of each case minimum height; windows>=4frames. Not measured contact/IK, excludes airborne gait portions. Teleport/reset case transitions not accepted as blend evidence. No geometric body collision guarantee.'}
    (folder/'animation-analysis.json').write_text(json.dumps(result,indent=2));return result
if __name__=='__main__':
    result=analyze(sys.argv[1]);print(json.dumps(result,indent=2))
