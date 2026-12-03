"""Bounded Stage2 preparation: exact material dedup only, no mesh simplification.

No dependencies installed. Originals and Unity project are read-only.
"""
import collections
import hashlib
import json
import pathlib
import struct
import sys

import numpy as np

from audit_jogja_assets import audit, DT, WIDTH

ROOT = pathlib.Path('D:/TheHollowJogja')
DOCS = pathlib.Path(__file__).resolve().parent
OUT = ROOT / 'Optimized'
SELECTED = ['golong_gilig', 'candi_apit', 'gunungan_wayang',
            'pemukul_bonang_gamelan', 'batik_drawstring_bag',
            'rumah_joglo_indonesia__option_2', 'keris']


def sha(data):
    return hashlib.sha256(data).hexdigest()


def unpack(raw):
    size = struct.unpack_from('<I', raw, 12)[0]
    g = json.loads(raw[20:20 + size])
    offset = 20 + size
    length, kind = struct.unpack_from('<II', raw, offset)
    assert kind == 0x004E4942 and offset + 8 + length == len(raw)
    return g, raw[offset + 8:]


def pack(g, binary):
    text = json.dumps(g, ensure_ascii=False, separators=(',', ':')).encode('utf-8')
    text += b' ' * (-len(text) % 4)
    return (struct.pack('<4sII', b'glTF', 2, 12 + 8 + len(text) + 8 + len(binary))
            + struct.pack('<II', len(text), 0x4E4F534A) + text
            + struct.pack('<II', len(binary), 0x004E4942) + binary)


def material_key(m):
    # Names alone may differ; preserve every other property including extras.
    return json.dumps({k: v for k, v in m.items() if k != 'name'}, sort_keys=True)


def inspect(g, binary):
    def array(i):
        a = g['accessors'][i]
        assert 'sparse' not in a
        v = g['bufferViews'][a['bufferView']]
        dtype, width = np.dtype(DT[a['componentType']]), WIDTH[a['type']]
        return np.ndarray((a['count'], width), dtype, binary,
                          offset=v.get('byteOffset', 0) + a.get('byteOffset', 0),
                          strides=(v.get('byteStride', dtype.itemsize * width), dtype.itemsize))

    stats, signatures = [], collections.defaultdict(list)
    for mi, mesh in enumerate(g['meshes']):
        for pi, p in enumerate(mesh['primitives']):
            points = array(p['attributes']['POSITION'])
            indices = array(p['indices']).ravel().astype(np.int64)
            uv = array(p['attributes']['TEXCOORD_0'])
            normals = array(p['attributes']['NORMAL'])
            lengths = np.linalg.norm(normals, axis=1)
            # Exact position welding ONLY in diagnostic index space; never export it.
            welded, inverse = np.unique(points, axis=0, return_inverse=True)
            triangles = inverse[indices].reshape(-1, 3)
            parents = list(range(len(welded)))
            def find(a):
                a = int(a)
                while parents[a] != a:
                    parents[a] = parents[parents[a]]
                    a = parents[a]
                return a
            for a, b, c in triangles:
                ra = find(a)
                parents[find(b)] = ra
                parents[find(c)] = ra
            components = collections.Counter(find(t[0]) for t in triangles)
            edges = np.sort(np.concatenate((triangles[:, [0, 1]], triangles[:, [1, 2]], triangles[:, [2, 0]])), axis=1)
            _, counts = np.unique(edges, axis=0, return_counts=True)
            signature = sha(b''.join(array(p['attributes'][k]).tobytes() for k in sorted(p['attributes'])) + indices.tobytes())
            signatures[signature].append([mi, pi])
            stats.append({'mesh': mi, 'primitive': pi, 'name': mesh.get('name'),
                          'triangleCount': len(triangles), 'exactPositionComponents': len(components),
                          'largestComponentTriangles': sorted(components.values(), reverse=True)[:8],
                          'boundaryEdgesExactPosition': int(np.count_nonzero(counts == 1)),
                          'nonManifoldEdgesExactPosition': int(np.count_nonzero(counts > 2)),
                          'uv0Bounds': [uv.min(axis=0).tolist(), uv.max(axis=0).tolist()],
                          'normalLengthRange': [float(lengths.min()), float(lengths.max())],
                          'zeroNormals': int(np.count_nonzero(lengths == 0))})

    def matrix(n):
        if 'matrix' in n:
            return np.array(n['matrix']).reshape(4, 4, order='F')
        x, y, z, w = n.get('rotation', [0, 0, 0, 1])
        m = np.eye(4)
        m[:3, :3] = [[1-2*(y*y+z*z), 2*(x*y-z*w), 2*(x*z+y*w)],
                      [2*(x*y+z*w), 1-2*(x*x+z*z), 2*(y*z-x*w)],
                      [2*(x*z-y*w), 2*(y*z+x*w), 1-2*(x*x+y*y)]]
        m[:3, :3] = m[:3, :3] @ np.diag(n.get('scale', [1, 1, 1]))
        m[:3, 3] = n.get('translation', [0, 0, 0])
        return m

    lo, hi = np.full(3, np.inf), np.full(3, -np.inf)
    def visit(i, parent):
        nonlocal lo, hi
        node = g['nodes'][i]
        world = parent @ matrix(node)
        if 'mesh' in node:
            for p in g['meshes'][node['mesh']]['primitives']:
                positions = array(p['attributes']['POSITION']) @ world[:3, :3].T + world[:3, 3]
                lo = np.minimum(lo, positions.min(axis=0))
                hi = np.maximum(hi, positions.max(axis=0))
        for child in node.get('children', []):
            visit(child, world)
    for i in g['scenes'][g.get('scene', 0)]['nodes']:
        visit(i, np.eye(4))
    return {'primitiveDiagnostics': stats, 'defaultSceneBounds': [lo.tolist(), hi.tolist()],
            'defaultSceneExtent': (hi - lo).tolist(),
            'exactRepeatedPrimitiveGeometry': [v for v in signatures.values() if len(v) > 1],
            'topologyCaveat': 'Exact-position adjacency per primitive only; seams welded for diagnostics, near-coincident points not welded, cross-primitive contacts not counted. Not defect certification.'}


def main():
    baseline = json.loads((DOCS / 'Evidence/jogja_asset_inventory.json').read_text(encoding='utf-8'))
    old = {f['filename']: f for f in baseline['files']}
    # All originals including excluded files are hash-verified only.
    for name, data in old.items():
        assert sha((ROOT / name).read_bytes()) == data['sha256'], name
    report = {'reviewDate': '2026-11-16', 'operation': 'Exact full-property material deduplication ignoring name only',
              'meshSimplification': 'BLOCKED: no installed reliable simplifier',
              'unityImport': 'BLOCKED: no existing GLB importer or supported conversion tool found',
              'excluded': ['candi_siwa_prambanan.glb', 'keris_2077.glb'], 'assets': []}
    for name in SELECTED:
        source = ROOT / (name + '.glb')
        original = source.read_bytes()
        g, binary = unpack(original)
        before = audit(source)
        mapping, kept, lookup, aliases = {}, [], {}, collections.defaultdict(list)
        for i, m in enumerate(g['materials']):
            key = material_key(m)
            if key not in lookup:
                lookup[key] = len(kept)
                kept.append(m)
            mapping[i] = lookup[key]
            aliases[mapping[i]].append({'sourceIndex': i, 'name': m.get('name')})
        entry = {'originalFilename': source.name, 'sourceSHA256': sha(original),
                 'creatorAndLicense': g['asset']['extras'],
                 'trianglesBefore': before['triangles'], 'trianglesAfter': before['triangles'],
                 'triangleReductionPercent': 0, 'materialCountBefore': len(g['materials']),
                 'materialCountAfter': len(kept), 'primitiveCount': before['primitiveCount'],
                 'textureRGBA8BaseBytes': before['rgba8BaseBytes'], 'images': before['images'],
                 'diagnostics': inspect(g, binary), 'sourceBytes': len(original),
                 'optimizedFilename': None, 'optimizedSHA256': None,
                 'status': 'METADATA_PREPARED_RENDER_VALIDATION_BLOCKED',
                 'modifications': 'None; original read-only, no export because no verified redundant materials'}
        if len(kept) < len(g['materials']):
            prepared = json.loads(json.dumps(g))
            prepared['materials'] = kept
            for mesh in prepared['meshes']:
                for primitive in mesh['primitives']:
                    primitive['material'] = mapping[primitive['material']]
            modification = 'Exact equivalent material records consolidated; primitive material indices remapped. No triangle, UV, normal, transform, image, or hierarchy changes.'
            prepared['asset']['extras']['theHollowBelowStage2'] = {
                'sourceFilename': source.name, 'sourceSHA256': sha(original),
                'modification': modification, 'materialAliases': dict(aliases),
                'status': 'MATERIAL_PREPARED_ONLY_UNITY_AND_VISUAL_VALIDATION_PENDING'}
            output = pack(prepared, binary)
            check, check_binary = unpack(output)
            assert binary == check_binary
            for key in g:
                if key not in ('materials', 'meshes', 'asset'):
                    assert check[key] == g[key], key
            for m0, m1 in zip(g['meshes'], check['meshes']):
                assert len(m0['primitives']) == len(m1['primitives'])
                for p0, p1 in zip(m0['primitives'], m1['primitives']):
                    assert {k: v for k, v in p0.items() if k != 'material'} == {k: v for k, v in p1.items() if k != 'material'}
                    assert material_key(g['materials'][p0['material']]) == material_key(check['materials'][p1['material']])
            for key, value in g['asset']['extras'].items():
                assert check['asset']['extras'][key] == value
            OUT.mkdir(exist_ok=True)
            target = OUT / (name + '_material_prepared.glb')
            if target.exists():
                assert target.read_bytes() == output, 'Refuse overwrite of differing output: ' + str(target)
            else:
                target.write_bytes(output)
            after = audit(target)
            assert after['triangles'] == before['triangles']
            assert after['images'] == before['images']
            assert after['materials'] == kept
            entry.update(optimizedFilename=target.name, optimizedSHA256=sha(output), outputBytes=len(output),
                         modifications=modification, materialMapping=mapping,
                         binaryPayloadIdentical=True, status='MATERIAL_PREPARED_NOT_LOW_POLY_ACCEPTED')
        report['assets'].append(entry)
        print(name, entry['status'], entry['trianglesAfter'], entry['materialCountBefore'], '->', entry['materialCountAfter'])
    report['originalTotalBytes'] = baseline['totalBytes']
    report['derivedGLBBytes'] = sum(a.get('outputBytes', 0) for a in report['assets'])
    (DOCS / 'Evidence/jogja_stage2_preparation.json').write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding='utf-8')
    credits = ['# THE HOLLOW BELOW — Stage2 material-only derivatives',
               'Review: 2026-11-16. NOT accepted low-poly assets; Unity/render validation pending.',
               'CC BY 4.0: https://creativecommons.org/licenses/by/4.0/',
               'Commercial sharing/adaptation allowed under attribution and change-notice requirements; no endorsement implied.\n']
    for a in report['assets']:
        if a['optimizedFilename']:
            e = a['creatorAndLicense']
            credits.extend([f"## {e['title']}", f"Creator: {e['author']}", f"Source: {e['source']}",
                            f"License: {e['license']}", f"Original: {a['originalFilename']} — SHA256 {a['sourceSHA256']}",
                            f"Derivative: {a['optimizedFilename']} — SHA256 {a['optimizedSHA256']}",
                            'Modifications by THE HOLLOW BELOW team: ' + a['modifications'], ''])
    if OUT.exists():
        credit = OUT / 'ATTRIBUTION.md'
        text = '\n'.join(credits) + '\n'
        if credit.exists():
            assert credit.read_text(encoding='utf-8') == text, 'Refuse differing attribution overwrite'
        else:
            credit.write_text(text, encoding='utf-8')
    print('Derived GLB bytes:', report['derivedGLBBytes'])


if __name__ == '__main__':
    main()
