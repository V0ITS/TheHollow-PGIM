import pathlib,json,os
r=pathlib.Path('D:/the hollow');e=r/'Docs/Evidence/Phase15A'
def size(p):return sum(f.stat().st_size for f in p.rglob('*') if f.is_file())
b=json.loads((e/'baseline.json').read_text());p=json.loads((e/'preservation.json').read_text())
result=dict(baselineProjectBytes=b['totalBytes'],measurement='Project on-disk bytes including Library/cache and retained diagnostic evidence; snapshot excludes subsequent writes to this JSON.',projectBytes=size(r),importedPayloadBytes=p['importedBytes'],uiFolderBytesIncludingMetadata=size(r/'Assets/_Project/UI'),evidenceBytes=size(e),addedTrackedScopeFiles=len(p['added']),addedTrackedScopeBytes=sum(x['bytes'] for x in p['added']),newCodeBytes=sum(x['bytes'] for x in p['added'] if x['path'].endswith('.cs')))
result['increaseBytes']=result['projectBytes']-result['baselineProjectBytes']
(e/'storage-final.json').write_text(json.dumps(result,indent=2));print(json.dumps(result,indent=2))
