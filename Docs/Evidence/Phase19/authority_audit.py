"""Check serialized gameplay fields against Phase19's pinned baseline hash evidence.

Original scene bytes are unavailable as a new backup by design. Compare all unchanged
authority source/assets by hash and explicitly report scene verification limitations.
"""
import json,pathlib,re,runpy
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase19';V=runpy.run_path(str(R/'Docs/Evidence/Phase16/verify.py'));b=json.loads((E/'baseline.json').read_text())
source=V['source']();changed={n for n,h in b['source'].items() if source.get(n)!=h}
authorities=[n for n in b['source'] if n.startswith('Assets/_Project/Scripts/') and n.endswith('.cs') and n!='Assets/_Project/Scripts/Stage/StageGate.cs']
for n in authorities:assert source[n]==b['source'][n],n
protected=[n for n in b['source'] if n.endswith(('.meta','.prefab','.asset','.inputactions','.fbx','.ogg')) or n.startswith(('Packages/','ProjectSettings/'))]
for n in protected:assert source[n]==b['source'][n],n
guids={}
for p in (R/'Assets').rglob('*.meta'):
    match=re.search(r'^guid: ([a-f0-9]{32})$',p.read_text(),re.M);assert match,p
    assert match[1] not in guids,(p,guids.get(match[1]));guids[match[1]]=str(p.relative_to(R))
result={'unchangedGameplayAuthoritySources':len(authorities),'unchangedExistingProtectedAssetsMetaSettings':len(protected),'uniqueGuids':len(guids),'changedBaselineSource':sorted(changed),'deletedBaselineSource':sorted(set(b['source'])-set(source)),'limits':'Scene hashes changed by authorized presentation migration; no claim of byte-identical scene data. Existing collider/navigation/authority behavior must also pass fresh runtime regressions. Original scenes/assets are retained in place, no redundant backups created.'}
assert not result['deletedBaselineSource']
with (E/'authority-preservation-review.json').open('x') as f:json.dump(result,f,indent=2)
print(json.dumps(result,indent=2))
