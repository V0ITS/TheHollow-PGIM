"""Record a completed direct image review; invoke only after inspecting that capture set."""
import json,pathlib,runpy,sys
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase19'
V=runpy.run_path(str(R/'Docs/Evidence/Phase16/verify.py'))
label=sys.argv[1] if len(sys.argv)>1 else 'visual-check-08'
output=sys.argv[2] if len(sys.argv)>2 else 'post-image-review-final'
assert label=='visual-check-08','Observations below apply only to the directly inspected check08 captures'
d=json.loads((E/(label+'-result.json')).read_text());fp=V['fingerprint']()
assert d['exit']==d['wrapperExit']==0 and d['sourceFingerprint']==d['sourceFingerprintAfter']==fp
images=sorted((E/label).glob('*.png'));assert len(images)==33
review={
    'sourceFingerprint':fp,'captureSet':label,'technicalReview':'PASS',
    'humanAcceptance':'SKIPPED BY USER — NOT TESTED',
    'reviewer':'AI agent, direct inspection of all 33 actual-camera PNG captures',
    'scope':'Technical presentation review of gate grounding/open leaves, shader rendering, region decoration and boss ground cues; not artistic sign-off or exhaustive camera traversal.',
    'observations':[
        'Five closed/open gate pairs show floor-anchored Gothic frames and hinged leaves retained at the sides when open; no vertically lifted gate in these views.',
        'Fifteen environment views cover three positions in each region. Carved columns/arches, library furniture/books, peripheral arena ornaments and region-specific lighting render with no visible missing-material magenta.',
        'Sanctum phase rune is amber and Heart phase rune is violet; both show textured ground masks, without the opaque diagnostic squares from check05/06.',
        'All six skill captures show curved warnings: cyan directional sectors and orange unparryable cues; Heart pulse is circular. These are presentation observers, not new damage authority.',
        'Archive floor glyph and furniture are visible; original supplied texture bytes are retained.'
    ],
    'limitations':[
        'Some existing interactive objects retain simple shapes and text labels; this review does not claim replacement of every primitive in the game.',
        'Drowned environment12 has foreground wall overlap while the actor remains visible; Archive furniture/arches overlap at some positions. Static captures do not establish continuous camera readability; retain manual traversal/visual acceptance review.',
        'Repeated floor tiling, sparse arena centers and peripheral prop overlaps remain visible; subjective art direction and whole-game aesthetic acceptance are not graded PASS.',
        'Still images cannot prove impact animation timing, every camera angle or Windows shader behavior. Lifecycle assertions and fresh regression/build evidence are separate requirements.'
    ],
    'hashes':{p.relative_to(R).as_posix():V['sha'](p) for p in images}
}
with (E/(output+'.json')).open('x',encoding='utf-8') as f:json.dump(review,f,indent=2)
print('33 captures reviewed; targeted technical presentation PASS; human acceptance NOT TESTED')
