"""Read existing local candidates, original license evidence and ffprobe metadata only."""
import json,pathlib,runpy,subprocess
V=runpy.run_path(str(pathlib.Path(__file__).with_name('verify.py')));R=V['R'];A=pathlib.Path('D:/THEHOLLOWaudio')
paths=[p for p in A.rglob('*') if p.is_file() and p.suffix.lower() in ('.ogg','.wav') and (p.parent==A or any(s in p.name.lower() for s in ('water','mud','footstep')))]
rows=[]
for p in sorted(paths):
    d=json.loads(subprocess.check_output(['ffprobe','-v','quiet','-show_streams','-of','json',str(p)]));s=d['streams'][0]
    rows.append({'path':p.relative_to(A).as_posix(),'bytes':p.stat().st_size,'sha256':V['sha'](p),'duration':float(s['duration']),'channels':s['channels'],'sampleRate':s['sample_rate'],'codec':s['codec_name']})
license_files=['Assets/_Project/Audio/KENNEY-LICENSE.txt','Assets/_Project/Audio/TINYSIZED-LICENSE.txt','Assets/_Project/Audio/MAGIC-SPELL-LICENSE.txt','Docs/Evidence/Phase15D1/dungeon-themes-source.html']
V['save']('audio-candidate-audit.json',{'candidates':rows,'licenseEvidence':{n:V['sha'](R/n) for n in license_files},'sourceTreeUnchanged':V['V']['V']['V']['external']()==V['load'](V['E']/'baseline.json')['external'],'downloads':0,'humanListening':'NOT TESTED','decision':'No wet-water step or dedicated boss/ending score identified by existing provenance. Mud steps/water pours are not flooded footfalls; generic dungeon music remains a candidate pending artistic listening, not automatic substitution.'})
print(json.dumps({'candidateCount':len(rows),'downloads':0,'listening':'NOT TESTED'},indent=2))
