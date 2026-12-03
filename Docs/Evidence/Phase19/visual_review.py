"""Record owner-authorized presentation deltas without weakening baseline preservation."""
import hashlib,json,pathlib,runpy,sys
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase19'
V=runpy.run_path(str(R/'Docs/Evidence/Phase16/verify.py'));sha=V['sha']
def save(name,data):
    with (E/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2)
def audit(label='visual-source-review'):
    b=json.loads((E/'baseline.json').read_text());now=V['source']();changed={n:{'before':h,'after':now[n]} for n,h in b['source'].items() if n in now and now[n]!=h}
    deleted=set(b['source'])-set(now);assert not deleted,deleted
    additions={n:h for n,h in now.items() if n not in b['source']}
    assert all(n.endswith('.unity') or n in {'Assets/_Project/Scripts/Stage/StageGate.cs','Assets/_Project/Editor/FiveRegionChecks.cs','Assets/_Project/Editor/AtmosphereChecks.cs'} for n in changed),changed.keys()
    editor={'VisualPolish19.cs','VisualPolish19.Refine.cs','VisualPolish19.Details.cs','VisualPolish19.Finish.cs','VisualPolish19.Build.cs','FiveRegionChecks.Visual19.cs'}
    assert all(n.startswith('Assets/_Project/Art/VisualPolish19/') or n=='Assets/_Project/Art/VisualPolish19.meta' or n.removesuffix('.meta')=='Assets/_Project/Scripts/Enemies/BossSkillPresentation.cs' or (n.startswith('Assets/_Project/Editor/') and pathlib.Path(n.removesuffix('.meta')).name in editor) for n in additions),additions.keys()
    licenses={};source=pathlib.Path('D:/THEHOLLOWenvironment/kenney_particle-pack')
    for name in ('magic_01','circle_03','spark_05','slash_02','smoke_01','flame_01'):
        src=source/'PNG (Transparent)'/(name+'.png');dest=R/'Assets/_Project/Art/VisualPolish19'/(name+'.png');assert sha(src)==sha(dest);licenses[name]={'source':str(src),'sha256':sha(src)}
    assert sha(source/'License.txt')==sha(R/'Assets/_Project/Art/VisualPolish19/KENNEY-PARTICLE-LICENSE.txt')
    build=R/'Builds/Development';actual={p.relative_to(build).as_posix():{'bytes':p.stat().st_size,'sha256':sha(p)} for p in build.rglob('*') if p.is_file()};assert actual==b['buildManifest']['files']
    save(label+'.json',{'sourceFingerprint':V['fingerprint'](),'baselineFingerprint':b['sourceFingerprint'],'authorizedBy':'Owner requests all gates and whole-game aesthetic polish, provided arena screenshots and Kenney particle preview','changed':changed,'added':additions,'deleted':[],'particleProvenance':licenses,'acceptedDevelopmentBuildIdentical':True,'baselineBenchmarksApplyToEditedSource':False,'humanAcceptance':'SKIPPED BY USER — NOT TESTED','phase19Closure':'PENDING post-change validation'})
    print('VISUAL SOURCE AUDIT',len(changed),'modified',len(additions),'added; accepted build unchanged')
if __name__=='__main__':globals()[sys.argv[1]](*sys.argv[2:])
