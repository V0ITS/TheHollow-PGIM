"""Resume-safe sequential Phase19 validation; never re-run a completed successful suite."""
import json,pathlib,runpy
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase19';V=runpy.run_path(str(E/'visual_run.py'));fp=V['V']['fingerprint']()
suites=runpy.run_path(str(R/'Docs/Evidence/Phase15F/run.py'))['SUITES']
for method,suffix,marker in sorted(suites,key=lambda s:s[1]!='integrated'):
    assert V['V']['fingerprint']()==fp,'Source changed during final batch'
    label='visual-regression-03-'+suffix;p=E/(label+'-result.json')
    if p.exists():
        d=json.loads(p.read_text());assert d['exit']==d['wrapperExit']==0 and d['sourceFingerprint']==d['sourceFingerprintAfter']==fp and V['V']['sha'](E/(label+'.log'))==d['logSHA256'],'Existing failed/stale evidence requires review'
        print('Retain completed suite:',suffix,flush=True)
    else:V['run'](method,label,marker)
post=runpy.run_path(str(E/'post_verify.py'))
if not (E/'post-regression-review.json').exists():post['regressions']()
qa=runpy.run_path(str(E/'qa_windows.py'))
if not (E/'qa-build-manifest.json').exists():qa['build']()
for label,journey in [('qa-idle-01',False),('qa-idle-02',False),('qa-journey-01',True),('qa-journey-03',True)]:
    if not (E/(label+'-result.json')).exists():qa['windows'](label,journey)
    else:
        d=json.loads((E/(label+'-result.json')).read_text());assert d['playerExit']==d['wrapperExit']==0 and d['sourceFingerprint']==fp
qa['focus']()
for method,output in [('windows','post-windows-review'),('performance','post-performance-investigation')]:
    if not (E/(output+'.json')).exists():post[method]()
    elif method=='performance':
        assert json.loads((E/(output+'.json')).read_text())['status']=='PASS','Existing blocked performance evidence requires investigation; do not bypass'
if not (E/'visual-source-final.json').exists():runpy.run_path(str(E/'visual_review.py'))['audit']('visual-source-final')
if not (E/'post-preservation-final.json').exists():post['preservation']('post-preservation-final')
print('PHASE19 VALIDATION BATCH FINISHED; document/image closure still required',flush=True)
