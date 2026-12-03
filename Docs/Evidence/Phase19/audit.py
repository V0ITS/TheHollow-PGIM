"""Read-only technical audits of existing local audio, assets and Windows settings."""
import json,pathlib,re,runpy,subprocess,sys
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase19'
V=runpy.run_path(str(E/'run.py'));sha=V['V']['sha'];load=V['V']['load'];save=V['save']
def audio():
    root=pathlib.Path('D:/THEHOLLOWaudio');prior=load(R/'Docs/Evidence/Phase15F/audio-candidate-audit.json');rows=[]
    for item in prior['candidates']:
        p=root/item['path'];assert sha(p)==item['sha256']
        d=json.loads(subprocess.check_output(['ffprobe','-v','error','-show_streams','-of','json',str(p)]));s=d['streams'][0]
        assert s['codec_type']=='audio' and int(s['sample_rate']) in (44100,48000) and s['channels'] in (1,2)
        # Decode to null, not a new PCM asset or a listening claim.
        q=subprocess.run(['ffmpeg','-v','error','-i',str(p),'-f','null','-'],capture_output=True,text=True)
        assert q.returncode==0 and not q.stderr,(str(p),q.stderr)
        rows.append(dict(item,decodeExit=q.returncode,currentStream={'codec':s['codec_name'],'sampleRate':int(s['sample_rate']),'channels':s['channels'],'duration':float(s['duration'])}))
    licenses={n:sha(R/n) for n in prior['licenseEvidence']}
    assert licenses==prior['licenseEvidence']
    clips=[]
    for p in (R/'Assets/_Project').rglob('*'):
        if not p.is_file() or p.suffix.lower() not in ('.ogg','.wav','.mp3','.aif','.aiff'):continue
        meta=pathlib.Path(str(p)+'.meta');text=meta.read_text();q=subprocess.run(['ffmpeg','-v','error','-i',str(p),'-f','null','-'],capture_output=True,text=True);assert q.returncode==0 and not q.stderr
        clips.append({'path':p.relative_to(R).as_posix(),'sha256':sha(p),'importerSHA256':sha(meta),'decodeExit':q.returncode,'importSettings':{key:re.findall(r'^\s*'+key+r': (.*)$',text,re.M) for key in ('loadType','compressionFormat','forceToMono','preloadAudioData','loadInBackground','sampleRateSetting')}})
    assert len(clips)==18
    save('audio-audit.json',{'candidateCount':len(rows),'candidates':rows,'licenseEvidence':licenses,'importedClips':clips,'downloads':0,'imports':0,'humanListening':'SKIPPED BY USER — NOT TESTED','wetFootsteps':'PENDING: mud footsteps and poured/drop water are not established flooded-floor footfalls','bossMusic':'PENDING: generic dungeon tracks technically decodable; no dedicated boss-role suitability established','endingMusic':'PENDING: generic tracks/stingers do not establish dedicated ending score','decision':'No suitable role-established replacement found. Preserve existing mappings; codec/decode compatibility is not artistic listening acceptance.','sourceHashes':{n:sha(R/n) for n in ('Assets/_Project/Scripts/UI/Stage01HUD.Audio.cs','Assets/_Project/Scripts/UI/Stage01HUD.CombatAudio.cs','Assets/_Project/Audio/PROVENANCE.md','ProjectSettings/AudioManager.asset')}})
    print('AUDIO AUDIT PASS',len(rows),'local candidates;',len(clips),'imported clips decode; three role gaps PENDING',flush=True)
def configuration():
    baseline=load(E/'baseline.json');old=load(R/'Docs/Evidence/Phase17/build-02-audit.json');settings=(R/'ProjectSettings/ProjectSettings.asset').read_text()
    keys=('companyName','productName','bundleVersion','defaultScreenWidth','defaultScreenHeight','runInBackground','forceSingleInstance','resizableWindow','activeInputHandler','usePlayerLog','m_ActiveColorSpace','m_MTRendering','fullscreenMode')
    values={k:re.findall(r'^  '+re.escape(k)+r': (.*)$',settings,re.M) for k in keys}
    scenes=old['scenes'];assert len(scenes)==6 and scenes[0]=='Assets/_Project/World14E/FiveRegions.unity'
    for p in scenes:assert (R/p).is_file() and sha(R/p)==baseline['source'][p]
    files=['ProjectSettings/ProjectSettings.asset','ProjectSettings/GraphicsSettings.asset','ProjectSettings/QualitySettings.asset','ProjectSettings/AudioManager.asset','ProjectSettings/EditorBuildSettings.asset','ProjectSettings/ProjectVersion.txt','Packages/manifest.json','Packages/packages-lock.json','Assets/_Project/Editor/WindowsDevelopmentBuild.cs','Assets/_Project/Settings/HollowInputActions.inputactions','Assets/_Project/Settings/HollowURP.asset','Assets/_Project/Scripts/World/DevelopmentBuildProbe.cs']
    protected={n:sha(R/n) for n in files};assert all(baseline['source'][n]==h for n,h in protected.items())
    save('release-configuration-audit.json',{'sourceHashes':protected,'acceptedBuildAuditSHA256':sha(R/'Docs/Evidence/Phase17/build-02-audit.json'),'effectiveAcceptedBuild':{k:old[k] for k in old if k!='dependencies'},'serializedPlayerSettings':values,'packages':load(R/'Packages/manifest.json'),'buildPayloadFiles':baseline['buildManifest']['count'],'buildPayloadBytes':baseline['buildManifest']['bytes'],'entryAndDependencies':scenes,'acceptedBuildOverwritten':False,'releaseBuilt':False,'releaseApproved':False,'releaseChecklistPending':['Separate owner authorization and separate output path; current builder always writes Development','Explicit six-scene list; default EditorBuildSettings lists legacy scenes','NonDevelopment configuration and revalidation of compiled-out opt-in observer','Approve version/icon/display/backend/API choices; current1.0,Mono,D3D12/D3D11 are development baseline, not final decisions','Clean-machine Windows dependency, launch, graphics fallback and input checks','Retain licenses/notices; exclude Editor project/source packs and BackUpThisFolder_ButDontShipItWithYourGame from eventual package','Final manifest/signature/distribution decision and explicit known-issue acceptance'],'focusPolicy':'runInBackground=0: player may suspend while unfocused; do not reclassify wall-gap as focused gameplay cost or automatically change policy','human':'SKIPPED BY USER — NOT TESTED','expo':'UNVERIFIED'})
    print('RELEASE CONFIGURATION AUDIT PASS; final output NOT AUTHORIZED',flush=True)
def weapons():
    refs={};assets=list((R/'Assets').rglob('*'));serialized=[p for p in assets if p.is_file() and p.suffix in ('.unity','.prefab','.asset')]
    for name in ('RustySword','IronSword','GuardianBlade','Greatsword','BattleAxe'):
        p=R/'Assets/_Project/ScriptableObjects/Items'/(name+'.asset');g=re.search(r'^guid: (\w+)',pathlib.Path(str(p)+'.meta').read_text(),re.M)[1]
        matches=[{'path':q.relative_to(R).as_posix(),'line':i,'text':s.strip()} for q in serialized if q!=p for i,s in enumerate(q.read_text(errors='replace').splitlines(),1) if g in s]
        refs[name]={'itemSHA256':sha(p),'guid':g,'serializedConsumerReferences':matches}
    assert not refs['Greatsword']['serializedConsumerReferences'] and not refs['BattleAxe']['serializedConsumerReferences']
    files=['Assets/_Project/Editor/WeaponStylesSetup.cs','Assets/_Project/Editor/DarkUIChecks.cs','Assets/_Project/Scripts/RPG/PlayerRpg.cs','Assets/_Project/Scripts/Stage/Stage02Progress.cs','Assets/_Project/Scripts/Stage/Stage04Progress.cs']
    save('weapon-access-audit.json',{'items':refs,'sourceHashes':{n:sha(R/n) for n in files},'implementedMechanics':True,'normalAcquisition':'Sword initial/Iron Sword after Drowned puzzle/Guardian Blade after Warden; no Greatsword/Axe path found','editorQAAccess':'WeaponStylesSetup.Grant MenuItem Play Mode; DarkUIChecks and combat fixtures inject inventory','recommendation':'If owner wants all styles player-accessible, authorize optional deterministic pickup interactions using existing inventory/reward pattern, after existing regional prerequisites; no new quest, stats, puzzle or boss gate. Exact placement and checkpoint rollback contract require approval first. Keep current Sword/Guardian mandatory progression.','implementedProgressionChanges':False,'issue':'18-ACCESS-01 OPEN','human':'SKIPPED BY USER — NOT TESTED'})
    print('WEAPON ACCESS AUDIT PASS; acquisition design decision OPEN',flush=True)
if __name__=='__main__':
    for f in (audio,configuration,weapons):f()
