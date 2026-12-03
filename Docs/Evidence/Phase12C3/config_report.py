import pathlib,re,json
root=pathlib.Path('D:/the hollow');evidence=pathlib.Path('D:/HollowMonster12C3/Evidence')
guids={}
for p in (root/'Assets').rglob('*.meta'):
    m=re.search(r'^guid: (\w+)',p.read_text(errors='replace'),re.M)
    if m:guids[m[1]]=p.relative_to(root).as_posix()[:-5]
out=[]
for p in sorted((root/'Assets/_Project/Prefabs/Enemies/Variety').glob('*.prefab')):
    text=p.read_text();row={'role':p.stem,'prefab':p.relative_to(root).as_posix()}
    for field in ['kind','attackPower','detectionRadius','loseDistance','loseDelay','attackRange','windup','recovery','speed','deathCleanupDelay','maxHP','defense','presentation']:
        m=re.search(r'^  '+field+r': (.+)',text,re.M);row[field]=m[1] if m else None
    for field in ['idle','locomotion','hit','death','attackClip','projectilePrefab']:
        m=re.search(r'^  '+field+r': (.+)',text,re.M);v=m[1] if m else '';g=re.search(r'guid: (\w+)',v);row[field]={'reference':v,'asset':guids.get(g[1]) if g else None}
    out.append(row)
(evidence/'variant-configurations.json').write_text(json.dumps(out,indent=2))
print(json.dumps(out,indent=2))
