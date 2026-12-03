"""Phase15D.2 immutable audit and preservation evidence; no historical rewrites."""
import csv,datetime,hashlib,json,math,pathlib,re,runpy,subprocess,sys
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase15D2';A=pathlib.Path('D:/THEHOLLOWaudio')
V=runpy.run_path(str(R/'Docs/Evidence/Phase15D1/verify.py'));sha=V['sha'];require=V['require'];load=V['load'];source=V['source'];fingerprint=V['fingerprint']
def save(name,data):
    with (E/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2)
def baseline():
    V['V']['V']['D']['process_check']();closing=load(R/'Docs/Evidence/Phase15D1/regression-01-closing-check.json')
    for n,h in closing['hashes'].items():require(sha(R/n)==h,'15D1 closing mismatch '+n)
    review=load(R/'Docs/Evidence/Phase15D1/regression-01-review.json');require(fingerprint()==review['sourceFingerprint'],'15D1 source mismatch')
    for r in review['runs'].values():V['result'](r['label'])
    save('baseline.json',{'created':datetime.datetime.now(datetime.timezone.utc).isoformat(),'files':V['V']['V']['inventory'](),'source':source(),'external':V['external'](),'previousClosingSHA256':sha(R/'Docs/Evidence/Phase15D1/regression-01-closing-check.json')})
    return {'baseline':'PASS','priorActualUnityRuns':len(review['runs']),'fingerprint':fingerprint()}
def audit():
    rows=[];prior=load(R/'Docs/Evidence/Phase15D1/selected-assets.json');used={r['sha256']:r['destination'] for r in prior}
    for p in sorted(A.rglob('*')):
        if not p.is_file():continue
        row={'path':p.relative_to(A).as_posix(),'bytes':p.stat().st_size,'sha256':sha(p),'pack':'Kenney Impact Sounds' if 'kenney' in str(p) else 'Loopable Dungeon Ambience' if 'ambient' in p.name else 'Dungeon Themes','license':'CC0-1.0; existing verified source evidence'}
        if p.suffix.lower()=='.ogg':
            d=json.loads(subprocess.check_output(['ffprobe','-v','quiet','-show_format','-show_streams','-of','json',str(p)]));s=d['streams'][0]
            row.update(codec=s['codec_name'],duration=float(s['duration']),sampleRate=int(s['sample_rate']),channels=s['channels'],tags=s.get('tags',{}),unityUsage=used.get(row['sha256'],'NOT IMPORTED'))
        else:row['license']='pack documentation; see original License.txt'
        rows.append(row)
    imported=[]
    for p in sorted((R/'Assets').rglob('*.ogg')):
        d=json.loads(subprocess.check_output(['ffprobe','-v','quiet','-show_streams','-of','json',str(p)]));s=d['streams'][0]
        imported.append({'path':p.relative_to(R).as_posix(),'sha256':sha(p),'bytes':p.stat().st_size,'duration':float(s['duration']),'sampleRate':s['sample_rate'],'channels':s['channels'],'codec':s['codec_name'],'usage':'Stage01HUD.Audio' if 'HollowAudio' in str(p) else 'Stage01HUD.DarkFantasy UI; EMBERHOLD existing license'})
    save('initial-audio-inventory.json',{'external':rows,'imported':imported});return {'externalFiles':len(rows),'externalAudio':sum('codec' in r for r in rows),'importedAudio':len(imported)}
def result(label):
    r=load(E/(label+'-result.json'));text=(E/(label+'.log')).read_text(errors='replace')
    require(r['exit']==0 and r['wrapperExit']==0 and r['sourceFingerprint']==r['sourceFingerprintAfter'],'Run exit/source mismatch '+label)
    require(sha(E/(label+'.log'))==r['logSHA256'] and r['marker'] in text,'Log hash/marker '+label)
    require(not re.search(r'Exception:|error CS\d+|HOLLOW_\w+_FAILED|Assertion failed|Aborting batchmode',text,re.I),'Failure in log '+label);return r
def reconstruct(name,remove=(),replace=()):
    old=load(E/'baseline.json')['files'];b=(R/name).read_bytes()
    for h in remove:
        h=h.encode();require(b.count(h)==1,'Reconstruction hunk '+name);b=b.replace(h,b'',1)
    for after,before in replace:
        require(b.count(after.encode())==1,'Replacement hunk '+name);b=b.replace(after.encode(),before.encode(),1)
    require(hashlib.sha256(b).hexdigest()==old[name]['sha256'],'Original reconstruction mismatch '+name)
def preservation():
    baseline=load(E/'baseline.json');old=baseline['files'];now=V['V']['V']['inventory']()
    editors={'FiveRegionChecks','FiveRegionChecks.Polish','AttackParryChecks','DarkUIChecks','ParryAnimationChecks'}
    runtime={'UI/Stage01HUD.Audio','Stage/Stage05Progress','Enemies/MagicProjectile'}
    allowed={'Assets/_Project/Editor/'+n+'.cs' for n in editors}|{'Assets/_Project/Scripts/'+n+'.cs' for n in runtime}|{'Assets/_Project/Audio/PROVENANCE.md','Assembly-CSharp.csproj','Assembly-CSharp-Editor.csproj','.planning/STATE.md','DEVELOPMENT_PROGRESS.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf','Docs/Evidence/Phase15D2/verify.py'}
    modified={n:{'before':old[n]['sha256'],'after':now[n]['sha256']} for n in old if n in now and old[n]['sha256']!=now[n]['sha256']}
    require(not set(old)-set(now),'Baseline deletion');require(set(modified)<=allowed,'Unallowlisted edits '+repr(set(modified)-allowed))
    newcode={'Assets/_Project/'+n+s for n in ('Scripts/UI/Stage01HUD.CombatAudio','Editor/CombatAudioImportChecks','Editor/FiveRegionChecks.CombatAudio') for s in ('.cs','.cs.meta')}
    added=set(now)-set(old);require(all(n.startswith(('Docs/Evidence/Phase15D2/','Assets/_Project/Audio/')) or n in newcode|{'Docs/PHASE15D2_COMBAT_BOSS_AUDIO.md'} for n in added),'Unallowlisted additions '+repr(added))
    for name in ('AttackParryChecks','DarkUIChecks','ParryAnimationChecks'):
        v='args' if name=='ParryAnimationChecks' else 'a';reconstruct('Assets/_Project/Editor/'+name+'.cs',[v+'.Contains("-hollow15D2")?"Docs/Evidence/Phase15D2/":'])
    reconstruct('Assets/_Project/Editor/FiveRegionChecks.cs',[
        'a.Contains("-hollow15D2")?"Docs/Evidence/Phase15D2/":',
        '        public static void RunCombatAudio()=>Begin("combat-audio");\n',
        '            if(SessionState.GetString(Mode,"")=="combat-audio"){yield return CombatAudioTests();Metrics();yield break;}\n',
        '            if(SessionState.GetString(Mode,"")=="combat-audio"&&world!=null&&world.Ready)SampleCombatAudio();\n',
        '            if(SessionState.GetString(Mode,"")=="combat-audio"){Debug.Log(ok?"HOLLOW_15D2_FOCUSED_OK":"HOLLOW_15D2_FOCUSED_FAILED");EditorApplication.Exit(ok?0:1);return;}\n'])
    reconstruct('Assets/_Project/Scripts/Enemies/MagicProjectile.cs',['        // Read-only presentation query; does not extend or change projectile lifetime.\n        public static bool HasLiveOwner(Health owner)\n        {\n            foreach(var projectile in Active)\n                if(!projectile.finished && projectile.attack?.Owner == owner)return true;\n            return false;\n        }\n'])
    reconstruct('Assets/_Project/Scripts/Stage/Stage05Progress.cs',['        // Presentation notification only; snapshot restoration never publishes a new choice.\n        public event Action<HollowEnding> OnEndingConfirmed;\n'],[('UpdateCore(); OnEndingConfirmed?.Invoke(Ending); return true;','UpdateCore(); return true;')])
    reconstruct('Assets/_Project/Scripts/UI/Stage01HUD.Audio.cs',[
        '            BindCombatAudio();\n',
        '            DisableCombatAudio();\n',
        '            impactAudio.priority=64;ambienceAudio.priority=192;explorationAudio.priority=224;\n'],[('if(impactAudio!=null)impactAudio.Stop();ResetCombatAudio();','if(impactAudio!=null)impactAudio.Stop();')])
    reconstruct('Assets/_Project/Editor/FiveRegionChecks.Polish.cs',replace=[('var sources=world.hud.GetComponents<AudioSource>();var ui=Field<AudioSource>(world.hud,"uiAudio");var voices=Field<AudioSource[]>(world.hud,"combatVoices");Require(sources.Length==4+voices.Count(s=>s!=null)&&sources.Length<=10&&ui.volume==.18f&&ui.ignoreListenerPause&&!ui.ignoreListenerVolume,"15D2 bounded combat pool plus preserved gameplay/UI ownership/volume");','var sources=world.hud.GetComponents<AudioSource>();var ui=Field<AudioSource>(world.hud,"uiAudio");Require(sources.Length==4&&ui.volume==.18f&&ui.ignoreListenerPause&&!ui.ignoreListenerVolume,"15D1 three gameplay sources plus existing UI ownership/volume");')])
    protected={}
    for ext in ('.unity','.prefab','.fbx','.ogg','.wav','.meta','.mat','.inputactions'):
        names=[n for n in old if n.startswith('Assets/') and pathlib.Path(n).suffix.lower()==ext];require(not set(names)&set(modified),'Protected asset changed');protected[ext]=len(names)
    guids=V['V']['V']['D']['guid_check']((n,(R/n).read_text()) for n in now if n.startswith('Assets/') and n.endswith('.meta'))
    selected=load(E/'selected-assets.json');require(len(selected)==11 and sum(r['bytes'] for r in selected)==556821,'Subset count/size')
    previous=load(R/'Docs/Evidence/Phase15D1/selected-assets.json');require({pathlib.Path(r['destination']).name for r in selected+previous}=={p.name for p in (R/'Assets/_Project/Audio/Resources/HollowAudio').iterdir() if p.suffix in ('.ogg','.wav')},'Unexpected audio subset')
    for row in selected+previous:require(sha(R/row['destination'])==row['sha256']==sha(A/row['path']),'Selected bytes changed')
    external=V['external']();require(external==load(E/'external-after-acquisition.json'),'Approved external source tree changed')
    for n,v in baseline['external'].items():require(external[n]==v,'Original source changed '+n)
    for copy,original in [('TINYSIZED-LICENSE.txt','vehicle_tinysized-sfx/readme.txt'),('MAGIC-SPELL-LICENSE.txt','jaggedstone_magic-spell-sfx/SOURCE-LICENSE.txt')]:require(sha(R/'Assets/_Project/Audio'/copy)==sha(A/original),'License copy')
    for slug in ('magic-spell-sfx','fantasy-sound-effects-tinysized-sfx'):require('creativecommons.org/publicdomain/zero/1.0' in (E/(slug+'-candidate-source.html')).read_text(encoding='utf-8'),'Official CC0 evidence')
    entries=load(R/'Docs/Evidence/Phase14/external-baseline.json')+load(R/'Docs/Evidence/Phase15A/external-assets.json')
    for item in entries:require(sha(pathlib.Path(item['path']))==item['sha256'],'Other external changed')
    require(sha(R/'Game-Design-Document-Template.pdf')==old['Game-Design-Document-Template.pdf']['sha256'],'Template changed')
    return {'baselineFiles':len(old),'unchanged':len(old)-len(modified),'modified':modified,'added':sorted(added),'deleted':[],'protected':protected,'uniqueGuids':guids,'originalExternalFilesUnchanged':len(baseline['external']),'approvedExternalFiles':len(external),'otherExternalEntriesUnchanged':len(entries),'selectedFiles':len(selected),'selectedBytes':sum(r['bytes'] for r in selected),'templateUnchanged':True,'gameplayReconstruction':'Stage05Progress notification only; MagicProjectile read-only query only; all other combat/enemy/boss/player authority hashes unchanged','regressionReconstruction':'routing/dispatch/diagnostic sampling only; Polish bounded source budget explicitly updated'}
def aggregate(label):
    names=['five-region','lifecycle','journey','dark-ui','attack-parry','polish','audio','combat','enemy-parry','integrated'];runs={n:result(label+'-'+n) for n in names};runs['focused']=result('focused-04');frozen=fingerprint()
    require(all(r['sourceFingerprintAfter']==frozen for r in runs.values()),'Stale run source')
    expected={'five-region':'FiveRegionChecks.Run','lifecycle':'FiveRegionChecks.RunLifecycle','journey':'FiveRegionChecks.RunJourney','dark-ui':'DarkUIChecks.Run','attack-parry':'AttackParryChecks.Run','polish':'FiveRegionChecks.RunPolish','audio':'FiveRegionChecks.RunAudio','combat':'CombatChecks.Run','enemy-parry':'EnemyParryChecks.Run','integrated':'ParryAnimationChecks.RunIntegrated','focused':'FiveRegionChecks.RunCombatAudio'}
    require(all(r['method']==expected[n] for n,r in runs.items()),'Suite method mismatch')
    focused=(E/'focused-04/assertions.txt').read_text().splitlines();require(len(focused)==18 and len(set(focused))==18 and sum(s.startswith('15D2-') for s in focused)==16,'Focused categories')
    for name in ('five-region','journey','audio'):
        prior=R/('Docs/Evidence/Phase15D1/'+('focused-03' if name=='audio' else 'regression-01-'+name)+'/assertions.txt');require((E/(label+'-'+name+'/assertions.txt')).read_text()==prior.read_text(),'Historical scenario regression '+name)
    rows=list(csv.DictReader((E/(label+'-journey/journey.tsv')).open(),delimiter='\t'));require(len(rows)>9000,'Trace size');crossings=[];previous=None;maxstep=maxcam=0
    for row in rows:
        pos=tuple(float(row[k]) for k in ('x','y','z'));cam=tuple(float(row[k]) for k in ('cameraX','cameraY','cameraZ'));require(all(math.isfinite(v) for v in pos+cam) and pos[1]>-10.5,'Trace positions');require(all(int(row[k])==1 for k in ('players','cameras','listeners','inputs','huds','sessions')),'Trace authorities')
        if not crossings or crossings[-1]!=row['region']:crossings.append(row['region'])
        if previous and row['epoch']==previous['epoch']:
            require(int(row['frame'])==int(previous['frame'])+1,'Trace gap');step=math.dist(pos,tuple(float(previous[k]) for k in ('x','y','z')));camera=math.dist(cam,tuple(float(previous[k]) for k in ('cameraX','cameraY','cameraZ')));require(step<.35 and camera<.4,'Trace discontinuity');maxstep=max(maxstep,step);maxcam=max(maxcam,camera)
        previous=row
    require(crossings==['forsaken','drowned','archive','sanctum','heart','sanctum','archive','drowned','forsaken'],'Trace region order')
    timings=list(csv.DictReader((E/(label+'-attack-parry/timings.tsv')).open(),delimiter='\t'));extended=list(csv.DictReader((E/(label+'-attack-parry/timings-extended.tsv')).open(),delimiter='\t'));require(len(timings)==32 and sum(r['result']=='accepted' and 'recovery' in r['case'] for r in timings)==16 and len(extended)==8,'Defense timing traces')
    for row in extended:
        if row['result']=='buffered':require(0<float(row['buffer_wait_sim_ms'])<=100.1 and 0<=float(row['state_pose_sim_ms'])<60,'Buffer timings')
        else:require(row['result']=='rejected' and row['total_sim_ms']=='NA','Rejected input trace')
    coverage=load(E/'coverage-status.json');require(coverage['fullCompletionMarkerEmitted']==False,'Partial coverage cannot emit marker')
    gates={n:'PASS' for n in ('assetLicense','parryDodge','enemy','warden','unremembered','endingConfirmation','ownershipTechnicalMix','regression','preservation')};gates['footstepsFullStoneWetTarget']='PARTIAL; default hard-floor PASS; wet-specific NOT IMPLEMENTED'
    data={'status':'PARTIAL_ASSET_COVERAGE_AWAITING_HUMAN_REVIEW','gates':gates,'sourceFingerprint':frozen,'runs':runs,'focusedCategories':16,'focusedAssertions':focused,'traceRows':len(rows),'crossings':crossings,'maxPlayerStep':maxstep,'maxCameraStep':maxcam,'preservation':preservation(),'manual':'NOT TESTED','fullCompletionMarkerEmitted':False};save(label+'-review.json',data);return {k:data[k] for k in ('status','sourceFingerprint','focusedCategories','traceRows','manual')}
def closing(label):
    import pymupdf
    review=load(E/(label+'-review.json'));require(review['sourceFingerprint']==fingerprint(),'Closing source fingerprint')
    for r in review['runs'].values():result(r['label'])
    V['V']['V']['D']['process_check']();pres=preservation()
    with pymupdf.open(R/'Game-Design-Document-The-Hollow-Below.pdf') as doc:
        text=''.join(p.get_text() for p in doc);images=sum(len(p.get_images()) for p in doc);outside=[i+1 for i,p in enumerate(doc) for b in p.get_text('blocks') if b[0]<0 or b[1]<0 or b[2]>p.rect.width or b[3]>p.rect.height];require(len(doc)==6 and images==1 and len(text)>15000 and 'Phase15D.2' in text and not outside,'GDD PDF export');pdf={'pages':len(doc),'images':images,'textCharacters':len(text),'outsideBlocks':outside}
    docs=[R/n for n in ('Docs/PHASE15D2_COMBAT_BOSS_AUDIO.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf','.planning/STATE.md','DEVELOPMENT_PROGRESS.md')]
    data={'status':review['status'],'gates':review['gates'],'fullCompletionMarkerEmitted':False,'manual':'NOT TESTED','sourceFingerprint':fingerprint(),'preservation':pres,'pdf':pdf,'hashes':{p.relative_to(R).as_posix():sha(p) for p in list(E.rglob('*'))+docs if p.is_file()}};save(label+'-closing-check.json',data);return {'status':data['status'],'pdf':pdf,'preservation':{k:pres[k] for k in ('baselineFiles','unchanged','uniqueGuids','deleted','originalExternalFilesUnchanged','otherExternalEntriesUnchanged')}}
if __name__=='__main__':
    print(json.dumps(globals()[sys.argv[1]](*sys.argv[2:]),indent=2))
