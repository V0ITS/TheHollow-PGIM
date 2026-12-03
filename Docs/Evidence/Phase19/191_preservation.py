"""Phase19.1 preservation snapshots; no changes to accepted Phase19 evidence."""
import hashlib,json,pathlib,runpy,sys
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase19'
V=runpy.run_path(str(R/'Docs/Evidence/Phase16/verify.py'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(name,value):
    with (E/name).open('x',encoding='utf-8') as f:json.dump(value,f,indent=2)
def baseline():
    closing=E/'acceptance-closing-check.json';d=json.loads(closing.read_text())
    assert list(d['gates'].values()).count('PASS')==8 and list(d['gates'].values()).count('BLOCKED')==2
    assert V['fingerprint']()==d['sourceFingerprint']
    sources=V['source']()
    builds={}
    for folder in ('Development','Phase19QA'):
        root=R/'Builds'/folder
        builds[folder]={p.relative_to(root).as_posix():{'sha256':sha(p),'bytes':p.stat().st_size} for p in root.rglob('*') if p.is_file()}
    save('191-baseline.json',{'sourceFingerprint':d['sourceFingerprint'],'source':sources,'builds':builds,'priorClosingSHA256':sha(closing),'priorGates':d['gates'],'priorEvidenceHashes':d['hashes']})
    print('PHASE19.1 BASELINE PINNED: source, both builds, prior closing and654references')
def final():
    b=json.loads((E/'191-baseline.json').read_text());now=V['source']()
    assert not set(b['source'])-set(now),'Source deletion'
    changed={n:{'before':h,'after':now[n]} for n,h in b['source'].items() if now[n]!=h}
    added={n:h for n,h in now.items() if n not in b['source']}
    assert sha(E/'acceptance-closing-check.json')==b['priorClosingSHA256'],'Historical acceptance changed'
    permittedDocs={'Docs/PHASE19_FINAL_TECHNICAL_POLISH.md','Docs/PHASE16_QA_ISSUES.md','.planning/STATE.md','DEVELOPMENT_PROGRESS.md','Docs/GAME_DESIGN_DOCUMENT.md','Docs/GDD_FLOWCHART.png','Game-Design-Document-The-Hollow-Below.pdf'}
    drift=[n for n,h in b['priorEvidenceHashes'].items() if sha(R/n)!=h and n not in permittedDocs]
    assert not drift,('Historical evidence changed',drift)
    builds={}
    for folder,old in b['builds'].items():
        root=R/'Builds'/folder;actual={p.relative_to(root).as_posix():{'sha256':sha(p),'bytes':p.stat().st_size} for p in root.rglob('*') if p.is_file()}
        builds[folder]={'identical':actual==old,'payloads':len(actual),'bytes':sum(x['bytes'] for x in actual.values())}
        assert actual==old,'Build changed '+folder
    assert not changed and not added,'Source delta requires explicit instrumented-source validation'
    save('191-preservation-final.json',{'status':'PASS','sourceFingerprint':V['fingerprint'](),'identicalSourceFiles':len(now),'changed':changed,'added':added,'builds':builds,'historicalEvidencePreserved':True,'priorClosingSHA256':b['priorClosingSHA256']})
    print('PHASE19.1 PRESERVATION PASS')
if __name__=='__main__':globals()[sys.argv[1]]()
