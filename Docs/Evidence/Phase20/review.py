"""Final technical evidence consistency; no human acceptance inference."""
import hashlib,json,pathlib,runpy
from PIL import Image
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase20';V=runpy.run_path(str(R/'Docs/Evidence/Phase16/verify.py'))
def review():
    suites=runpy.run_path(str(R/'Docs/Evidence/Phase15F/run.py'))['SUITES'];runs={};fp=V['fingerprint']()
    # Reconstruct exactly the two QA/build-tool edits since the completed regression batch.
    # A full-map fingerprint match proves all other source/assets/config stayed identical.
    prior=V['source']();probe='Assets/_Project/Scripts/UI/MainMenuQAProbe.cs';builder='Assets/_Project/Editor/MainMenu20.cs'
    text=(R/probe).read_text()
    start=text.index('            // Player splash/initial scene activation');end=text.index('            Check(menu!=null',start)
    text=text[:start]+'            yield return Frames(20);var menu=Object.FindAnyObjectByType<MainMenuPresentation>();\n'+text[end:]
    start=text.index('            // Isolate synthetic menu inputs');end=text.index('            var stack=',start);text=text[:start]+text[end:]
    text='\n'.join(line for line in text.split('\n') if 'Debug.Log("MENU20 credits page=' not in line)
    prior[probe]=hashlib.sha256(text.encode()).hexdigest()
    text=(R/builder).read_text().replace('&&!Environment.GetCommandLineArgs().Contains("-hollow20RebuildVerified")','')
    prior[builder]=hashlib.sha256(text.encode()).hexdigest()
    regressionFP=hashlib.sha256(json.dumps(prior,sort_keys=True).encode()).hexdigest()
    for method,suffix,marker in suites:
        label=('regression-02-' if suffix=='narrative' else 'regression-01-')+suffix
        d=json.loads((E/(label+'-result.json')).read_text());assert d['exit']==d['wrapperExit']==0 and d['sourceBefore']==d['sourceAfter']==regressionFP
        assert V['sha'](E/(label+'.log'))==d['logSHA256'] and marker in (E/(label+'.log')).read_text(errors='replace');runs[suffix]=d
    manifest=json.loads((E/'build-manifest.json').read_text());assert manifest['sourceFingerprint']==fp
    for n,d in manifest['files'].items():assert V['sha'](R/'Builds/Phase20QA'/n)==d['sha256']
    runtime={}
    for label in ('windows-menu-03','windows-quit-01'):
        d=json.loads((E/(label+'-result.json')).read_text());assert d['playerExit']==d['wrapperExit']==0 and d['sourceFingerprint']==fp
        assert V['sha'](E/label/'Player.log')==d['logSHA256'];runtime[label]=d
    images={}
    for p in (E/'windows-menu-03').glob('*.png'):
        with Image.open(p) as im:
            extrema=im.convert('RGB').getextrema();assert im.width>0 and all(high>low for low,high in extrema)
            images[p.name]={'sha256':V['sha'](p),'size':im.size,'nonuniform':True}
    assert len(images)==5
    runpy.run_path(str(E/'preserve.py'))['check']()
    data={'stage':'A','technicalEvidence':'PASS','sourceFingerprint':fp,'regressionFingerprint':regressionFP,'regressionReuse':'Exact full-map reconstruction: only opt-in MainMenuQAProbe and editor build replacement guard changed after 13 suites; production code identical. Final Windows validates updated harness.','regressionSuites':runs,'windows':runtime,'images':images,'humanAcceptance':'NOT TESTED','physicalDS4':'NOT TESTED','phase19':'8 PASS / 2 BLOCKED','nextStageRequiresApproval':'B','fullPhase20Complete':False}
    (E/'stage-a-review.json').write_text(json.dumps(data,indent=2));print('Stage A evidence consistency PASS; human acceptance NOT TESTED')
if __name__=='__main__':review()
