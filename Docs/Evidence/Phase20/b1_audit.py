"""Read-only B1 asset/provenance audit. Does not launch Unity or rewrite Stage A evidence."""
import collections, csv, datetime, hashlib, json, pathlib, re, runpy, sys, tarfile
import yaml

R = pathlib.Path(__file__).resolve().parents[3]
E = R / 'Docs/Evidence/Phase20'
OUT = E / 'stage-b1-audit.json'
V = runpy.run_path(str(R / 'Docs/Evidence/Phase16/verify.py'))
sha = V['sha']

def files(root):
    return {p.relative_to(root).as_posix(): {'sha256': sha(p), 'bytes': p.stat().st_size}
            for p in sorted(root.rglob('*')) if p.is_file()}

def accepted():
    a = json.loads((E / 'stage-a-review.json').read_text())
    assert V['fingerprint']() == a['sourceFingerprint']
    b = json.loads((E / 'baseline.json').read_text())
    manifests = dict(b['builds'])
    manifests['Phase20QA'] = json.loads((E / 'build-manifest.json').read_text())['files']
    counts = {}
    for name, expected in manifests.items():
        assert files(R / 'Builds' / name) == expected, name
        counts[name] = {'files': len(expected), 'bytes': sum(x['bytes'] for x in expected.values()), 'identical': True}
    assert sha(R / 'Docs/Evidence/Phase19/acceptance-closing-check.json') == b['phase19ClosingSHA256']
    assert sha(R / 'Game-Design-Document-Template.pdf') == b['templateSHA256']
    for name, result in a['regressionSuites'].items():
        assert result['exit'] == result['wrapperExit'] == 0
        log = pathlib.Path(result['command'][result['command'].index('-logFile') + 1])
        assert sha(log) == result['logSHA256'], name
        assert result['sourceBefore'] == result['sourceAfter'] == a['regressionFingerprint']
    # Repeat the exact Stage A reconstruction without calling its evidence-writing reviewer.
    old = V['source']()
    p = 'Assets/_Project/Scripts/UI/MainMenuQAProbe.cs'
    text = (R / p).read_text()
    start = text.index('            // Player splash/initial scene activation')
    end = text.index('            Check(menu!=null', start)
    text = text[:start] + '            yield return Frames(20);var menu=Object.FindAnyObjectByType<MainMenuPresentation>();\n' + text[end:]
    start = text.index('            // Isolate synthetic menu inputs')
    end = text.index('            var stack=', start)
    text = text[:start] + text[end:]
    text = '\n'.join(line for line in text.split('\n') if 'Debug.Log("MENU20 credits page=' not in line)
    old[p] = hashlib.sha256(text.encode()).hexdigest()
    p = 'Assets/_Project/Editor/MainMenu20.cs'
    text = (R / p).read_text().replace('&&!Environment.GetCommandLineArgs().Contains("-hollow20RebuildVerified")', '')
    old[p] = hashlib.sha256(text.encode()).hexdigest()
    assert hashlib.sha256(json.dumps(old, sort_keys=True).encode()).hexdigest() == a['regressionFingerprint']
    return counts

def inventory():
    guid = {}
    models = {}
    for p in (R / 'Assets').rglob('*.meta'):
        d = yaml.safe_load(p.read_text())
        asset = p.relative_to(R).as_posix()[:-5]
        guid[d['guid']] = asset
        if 'ModelImporter' not in d:
            continue
        m = d['ModelImporter']
        if not any(x in asset for x in ('/Animations/', '/Characters/', '/Monsters/')):
            continue
        models[asset] = {
            'sha256': sha(R / asset), 'metaSHA256': sha(p), 'rigType': m.get('animationType'),
            'meshes': {k: m.get('meshes', {}).get(k) for k in ('globalScale', 'useFileScale', 'fileIdsGeneration', 'preserveHierarchy')},
            'optimizeGameObjects': m.get('animations', {}).get('optimizeGameObjects'),
            'clips': m.get('animations', {}).get('clipAnimations', []),
            'humanMapping': [{'bone': x['boneName'], 'human': x['humanName']} for x in m.get('humanDescription', {}).get('human', [])]
        }
    paths = ['Assets/_Project/Prefabs/Player/Ethan.prefab',
             *['Assets/_Project/Prefabs/Enemies/' + n + '.prefab' for n in ('LostSkeleton', 'MireCrawler', 'ArcaneWisp')],
             'Assets/_Project/World14E/FiveRegions.unity',
             'Assets/_Project/World14E/SanctumThroughRegion.unity',
             'Assets/_Project/World14E/HeartRegion.unity']
    bindings = {}
    wanted = ('HumanoidAnimation', 'QuaterniusPresentation', 'EnemyVisualAdapter', 'PlayerCombat', 'ParrySystem', 'LastWarden')
    for name in paths:
        text = (R / name).read_text()
        rows = []
        for block in re.split(r'^--- ', text, flags=re.M):
            if not any('::TheHollowBelow.' in block and '.' + n + '\n' in block for n in wanted):
                continue
            rows.append(re.sub(r'guid: ([a-f0-9]{32})', lambda m: 'guid: ' + m[1] + ' [' + guid.get(m[1], '?') + ']', block))
        bindings[name] = rows
    historical = json.loads((R / 'Docs/Evidence/Phase15D/baseline.json').read_text())['source']
    relevant = {p: h for p, h in historical.items() if p.startswith(('Assets/_Project/Art/Animations/', 'Assets/_Project/Art/Characters/', 'Assets/_Project/Art/Monsters/'))}
    changed = [p for p, h in relevant.items() if not (R / p).is_file() or sha(R / p) != h]
    assert not changed, changed
    audit = json.loads((R / 'Docs/Evidence/Phase15D/audit-01-result.json').read_text(encoding='utf-8-sig'))
    assert audit['exit'] == 0 and sha(R / 'Docs/Evidence/Phase15D/audit-01.log') == audit['logSHA256']
    clip_rows = list(csv.DictReader((R / 'Docs/Evidence/Phase15D/audit-01/clips.tsv').open(), delimiter='\t'))
    external = pathlib.Path('D:/THEHOLLOWanimation')
    external_files = files(external) if external.exists() else {}
    package_matches = {}
    package = external / 'KevinIglesias/Human Melee Animations FREE.unitypackage'
    if package.exists():
        with tarfile.open(package, 'r:gz') as archive:
            names = {m.name: m for m in archive.getmembers()}
            for name in names:
                if not name.endswith('/pathname'):
                    continue
                path = archive.extractfile(names[name]).read().decode().strip()
                member = names.get(name.rsplit('/', 1)[0] + '/asset')
                if member is not None and path.lower().endswith('.fbx'):
                    package_matches[path] = hashlib.sha256(archive.extractfile(member).read()).hexdigest()
    matches = {}
    for asset, data in models.items():
        if '/Animations/' not in asset:
            continue
        matches[asset] = {
            'loose': [p for p, x in external_files.items() if x['sha256'] == data['sha256']],
            'package': [p for p, h in package_matches.items() if h == data['sha256']]
        }
    return {'modelImportSettings': models, 'liveSerializedBindings': bindings,
            'historicalUnityInventory': {'clips': len(clip_rows), 'events': sum(int(x['events']) for x in clip_rows),
                'unchangedRelevantAssetFiles': len(relevant), 'sourceResult': 'Docs/Evidence/Phase15D/audit-01-result.json',
                'clipInventory': 'Docs/Evidence/Phase15D/audit-01/clips.tsv', 'rigInventory': 'Docs/Evidence/Phase15D/audit-01/rigs.tsv'},
            'externalFiles': external_files, 'externalExtensions': dict(collections.Counter(pathlib.Path(p).suffix for p in external_files)),
            'importedSourceMatches': matches, 'packageFBXCount': len(package_matches)}

def begin():
    assert not OUT.exists(), 'Do not replace a pinned B1 baseline'
    data = {'stage': 'B1', 'createdUTC': datetime.datetime.now(datetime.timezone.utc).isoformat(),
            'source': V['source'](), 'sourceFingerprint': V['fingerprint'](), 'acceptedBuilds': accepted(),
            'stageAEvidence': {p.relative_to(R).as_posix(): sha(p) for p in E.rglob('*') if p.is_file() and p.name != 'b1_audit.py'},
            'inventory': inventory(), 'implementation': 'NOT STARTED', 'humanAcceptance': 'NOT TESTED'}
    OUT.write_text(json.dumps(data, indent=2), encoding='utf-8')
    print(json.dumps({'baseline': 'PASS', 'sourceFiles': len(data['source']), 'acceptedBuilds': data['acceptedBuilds'],
                      'historicalUnityInventory': data['inventory']['historicalUnityInventory'],
                      'externalFiles': len(data['inventory']['externalFiles']), 'packageFBXCount': data['inventory']['packageFBXCount']}, indent=2))

def close():
    import pymupdf
    data = json.loads(OUT.read_text())
    assert V['source']() == data['source']
    assert accepted() == data['acceptedBuilds']
    for p, h in data['stageAEvidence'].items():
        assert sha(R / p) == h, p
    assert files(pathlib.Path('D:/THEHOLLOWanimation')) == data['inventory']['externalFiles']
    with pymupdf.open(R / 'Game-Design-Document-The-Hollow-Below.pdf') as pdf:
        text = ''.join(p.get_text() for p in pdf)
        images = sum(len(p.get_images()) for p in pdf)
        outside = [i + 1 for i, p in enumerate(pdf) for b in p.get_text('blocks')
                   if b[0] < 0 or b[1] < 0 or b[2] > p.rect.width or b[3] > p.rect.height]
        assert 'B1' in text and images >= 1 and not outside
        export = {'pages': len(pdf), 'images': images, 'textCharacters': len(text), 'outsideBlocks': outside}
    data['closing'] = {'reviewUTC': datetime.datetime.now(datetime.timezone.utc).isoformat(),
                       'sourceIdentical': True, 'acceptedBuildsIdentical': True, 'stageAEvidenceIdentical': True,
                       'externalOriginalsIdentical': True, 'phase19AcceptanceIdentical': True, 'templateIdentical': True,
                       'freshUnityRun': False, 'playbackEvidence': 'Inherited Stage A integrated suite; exact source reconstruction verified',
                       'pdf': export, 'gates': {str(i): 'PASS' for i in range(1, 9)},
                       'marker': 'HOLLOW_PHASE20_STAGE_B1_AUDIT_READY', 'next': 'STOP; explicit B2 approval required'}
    OUT.write_text(json.dumps(data, indent=2), encoding='utf-8')
    print(json.dumps(data['closing'], indent=2))

if __name__ == '__main__':
    {'begin': begin, 'close': close}[sys.argv[1]]()
