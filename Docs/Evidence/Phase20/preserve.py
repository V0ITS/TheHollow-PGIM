"""Hash verification of the bounded Stage A source delta and protected deliverables."""
import json,pathlib,re,runpy
import pymupdf
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase20';V=runpy.run_path(str(R/'Docs/Evidence/Phase16/verify.py'))
def check():
    b=json.loads((E/'baseline.json').read_text());now=V['source']();old=b['source']
    changed={p:{'before':h,'after':now.get(p)} for p,h in old.items() if now.get(p)!=h}
    allowed={'Assets/_Project/Scripts/Stage/StageTravel.cs','Assets/_Project/Scripts/UI/Stage01HUD.Audio.cs','Assets/_Project/Scripts/UI/Stage01HUD.CombatAudio.cs','Assets/_Project/Scripts/UI/Stage01HUD.DarkFantasy.cs','ProjectSettings/EditorBuildSettings.asset'}
    assert set(changed)==allowed and set(old)<=set(now),changed
    names=['Assets/_Project/Editor/MainMenu20.cs','Assets/_Project/Scripts/UI/MainMenuPresentation.cs','Assets/_Project/Scripts/UI/MainMenuQAProbe.cs','Assets/_Project/Scripts/UI/PresentationSettings.cs','Assets/_Project/UI/MainMenu.unity','Assets/_Project/UI/MainMenuCredits.txt']
    assert set(now)-set(old)=={p+s for p in names for s in ('','.meta')}
    builds={}
    for folder,files in b['builds'].items():
        root=R/'Builds'/folder;actual={p.relative_to(root).as_posix():{'sha256':V['sha'](p),'bytes':p.stat().st_size} for p in root.rglob('*') if p.is_file()}
        assert actual==files,folder;builds[folder]={'files':len(files),'bytes':sum(x['bytes'] for x in files.values()),'identical':True}
    assert V['sha'](R/'Docs/Evidence/Phase19/acceptance-closing-check.json')==b['phase19ClosingSHA256']
    assert V['sha'](R/'Game-Design-Document-Template.pdf')==b['templateSHA256']
    jogja=json.loads((R/'Docs/Evidence/jogja_asset_inventory.json').read_text())
    for item in jogja['files']:assert V['sha'](pathlib.Path(item['directory'])/item['filename'])==item['sha256']
    guids={}
    for p in (R/'Assets').rglob('*.meta'):
        match=re.search(r'^guid: ([a-f0-9]{32})$',p.read_text(),re.M);assert match,p
        assert match[1] not in guids;guids[match[1]]=str(p)
    with pymupdf.open(R/'Game-Design-Document-The-Hollow-Below.pdf') as pdf:
        text=''.join(p.get_text() for p in pdf);images=sum(len(p.get_images()) for p in pdf)
        outside=[i+1 for i,p in enumerate(pdf) for block in p.get_text('blocks') if block[0]<0 or block[1]<0 or block[2]>p.rect.width or block[3]>p.rect.height]
        assert len(pdf)==6 and images>=1 and 'Phase20' in text and not outside
        export={'pages':len(pdf),'images':images,'textCharacters':len(text),'outsideBlocks':outside}
    data={'sourceFingerprint':V['fingerprint'](),'originalCount':len(old),'unchangedOriginal':len(old)-len(changed),'modified':changed,'added':names,'uniqueGUIDs':len(guids),'acceptedBuilds':builds,'jogjaOriginalsIdentical':len(jogja['files']),'phase19':b['phase19Gates'],'phase19AcceptanceIdentical':True,'templateIdentical':True,'pdf':export}
    (E/'preservation.json').write_text(json.dumps(data,indent=2));print(json.dumps(data,indent=2))
if __name__=='__main__':check()
