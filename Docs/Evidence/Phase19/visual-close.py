"""Post-polish technical report. Does not emit the ten-gate Phase19 release marker."""
import json,pathlib,re,runpy
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase19';V=runpy.run_path(str(R/'Docs/Evidence/Phase16/verify.py'))
fp=V['fingerprint']();suites=runpy.run_path(str(R/'Docs/Evidence/Phase15F/run.py'))['SUITES'];results={}
for method,suffix,marker in suites:
    label='visual-regression-03-'+suffix;p=E/(label+'-result.json');d=json.loads(p.read_text());log=E/(label+'.log')
    assert d['exit']==d['wrapperExit']==0 and d['sourceFingerprint']==d['sourceFingerprintAfter']==fp,(suffix,d)
    assert d['marker']==marker and marker in log.read_text(errors='replace') and d['logSHA256']==V['sha'](log),suffix
    results[suffix]=d
visuals=sorted(E.glob('visual-check-*-result.json'));d=json.loads(visuals[-1].read_text());assert d['exit']==d['wrapperExit']==0 and d['sourceFingerprint']==d['sourceFingerprintAfter']==fp
import pymupdf
with pymupdf.open(R/'Game-Design-Document-The-Hollow-Below.pdf') as pdf:
    text=''.join(p.get_text() for p in pdf);assert len(pdf)==6 and 'Phase19' in text and 'GDD belum final' in text and sum(len(p.get_images()) for p in pdf)>=1
    assert not [p.number for p in pdf for b in p.get_text('blocks') if b[0]<0 or b[1]<0 or b[2]>p.rect.width or b[3]>p.rect.height]
baseline=json.loads((E/'baseline.json').read_text());build=R/'Builds/Development'
assert {p.relative_to(build).as_posix():{'bytes':p.stat().st_size,'sha256':V['sha'](p)} for p in build.rglob('*') if p.is_file()}==baseline['buildManifest']['files']
paths=[p for p in E.rglob('*') if p.is_file() and p.name!='visual-closing-check.json']
out={'sourceFingerprint':fp,'regressions':results,'visualCheck':d,'acceptedDevelopmentBuildIdentical':True,'gddPages':6,'human':'SKIPPED BY USER — NOT TESTED','finalRelease':False,'phase19AllTenGates':'NOT INFERRED FROM VISUAL QA; original unchanged-source verifier superseded','hashes':{p.relative_to(R).as_posix():V['sha'](p) for p in paths}}
with (E/'visual-closing-check.json').open('w') as f:json.dump(out,f,indent=2)
print('POST-POLISH UNITY TECHNICAL CHECKS PASS; accepted build unchanged; human acceptance not inferred')
