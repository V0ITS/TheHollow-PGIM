"""Read-only GLB inventory. Writes metadata only; never extracts/imports assets."""
import collections
import hashlib
import io
import json
import pathlib
import struct

import numpy as np
from PIL import Image

ROOT = pathlib.Path('D:/TheHollowJogja')
OUT = pathlib.Path(__file__).parent / 'Evidence/jogja_asset_inventory.json'
DT = {5120: 'i1', 5121: 'u1', 5122: '<i2', 5123: '<u2', 5125: '<u4', 5126: '<f4'}
WIDTH = {'SCALAR': 1, 'VEC2': 2, 'VEC3': 3, 'VEC4': 4, 'MAT2': 4, 'MAT3': 9, 'MAT4': 16}


def audit(p):
    raw = p.read_bytes()
    result = {'filename': p.relative_to(ROOT).as_posix(), 'directory': str(p.parent),
              'bytes': len(raw), 'sha256': hashlib.sha256(raw).hexdigest(), 'format': p.suffix}
    if p.suffix.lower() != '.glb':
        result['metadata'] = 'UNKNOWN: unsupported format'
        return result
    magic, version, length = struct.unpack_from('<4sII', raw)
    assert magic == b'glTF' and version == 2 and length == len(raw)
    chunks, pos = [], 12
    while pos < len(raw):
        size, kind = struct.unpack_from('<II', raw, pos)
        assert size % 4 == 0 and pos + 8 + size <= len(raw)
        chunks.append((kind, raw[pos + 8:pos + 8 + size]))
        pos += size + 8
    assert pos == len(raw) and chunks[0][0] == 0x4E4F534A
    g = json.loads(chunks[0][1])
    bins = [b for k, b in chunks if k == 0x004E4942]
    assert len(bins) == 1 and len(g.get('buffers', [])) == 1
    binary = bins[0]
    assert g['buffers'][0]['byteLength'] <= len(binary)
    assert 'uri' not in g['buffers'][0]
    for view in g.get('bufferViews', []):
        assert view['buffer'] == 0
        assert view.get('byteOffset', 0) + view['byteLength'] <= g['buffers'][0]['byteLength']

    def accessor(i):
        a = g['accessors'][i]
        assert 'sparse' not in a, 'Sparse accessor requires separate decoding'
        v = g['bufferViews'][a['bufferView']]
        dtype, width = np.dtype(DT[a['componentType']]), WIDTH[a['type']]
        stride = v.get('byteStride', width * dtype.itemsize)
        offset = a.get('byteOffset', 0)
        assert offset + max(0, a['count'] - 1) * stride + width * dtype.itemsize <= v['byteLength']
        arr = np.ndarray((a['count'], width), dtype, binary,
                         offset=v.get('byteOffset', 0) + offset, strides=(stride, dtype.itemsize))
        assert np.isfinite(arr).all()
        return arr

    for i in range(len(g.get('accessors', []))):
        accessor(i)
    meshes, unique_positions = [], set()
    for mesh in g.get('meshes', []):
        prims = []
        for prim in mesh['primitives']:
            ai = prim['attributes']['POSITION']
            points = accessor(ai)
            unique_positions.add(ai)
            inds = accessor(prim['indices']).ravel() if 'indices' in prim else np.arange(len(points))
            assert len(inds) == 0 or int(inds.max()) < len(points)
            mode = prim.get('mode', 4)
            assert mode == 4 and len(inds) % 3 == 0, 'Non triangle-list geometry'
            tri = inds.reshape(-1, 3)
            a, b, c = (points[tri[:, k]] for k in range(3))
            degenerate = int(np.count_nonzero(np.all(np.cross(b - a, c - a) == 0, axis=1)))
            prims.append({'vertices': len(points), 'triangles': len(tri), 'material': prim.get('material'),
                          'attributes': sorted(prim['attributes']), 'mode': mode,
                          'zeroAreaTrianglesExactFloat': degenerate,
                          'boundsLocal': [points.min(axis=0).tolist(), points.max(axis=0).tolist()]})
        meshes.append({'name': mesh.get('name'), 'primitives': prims})
    images = []
    for im in g.get('images', []):
        assert 'bufferView' in im, 'External image requires separate inspection'
        v = g['bufferViews'][im['bufferView']]
        start = v.get('byteOffset', 0)
        data = binary[start:start + v['byteLength']]
        with Image.open(io.BytesIO(data)) as picture:
            picture.load()
            images.append({'name': im.get('name'), 'format': picture.format, 'mode': picture.mode,
                           'width': picture.width, 'height': picture.height, 'encodedBytes': len(data),
                           'rgba8BaseBytes': picture.width * picture.height * 4,
                           'sha256': hashlib.sha256(data).hexdigest()})
    primitives = [p for m in meshes for p in m['primitives']]
    instances = [n['mesh'] for n in g.get('nodes', []) if 'mesh' in n]
    active = []
    def visit(i, chain):
        assert i not in chain, 'Node cycle'
        n = g['nodes'][i]
        if 'mesh' in n:
            active.append(n['mesh'])
        for child in n.get('children', []):
            visit(child, chain + [i])
    for node in g.get('scenes', [{}])[g.get('scene', 0)].get('nodes', []):
        visit(node, [])
    def mesh_sum(ids, field):
        return sum(sum(p[field] for p in meshes[i]['primitives']) for i in ids)
    result.update(asset=g['asset'], meshCount=len(meshes), meshes=meshes,
                  primitiveCount=len(primitives), verticesPrimitiveSum=sum(p['vertices'] for p in primitives),
                  verticesUniqueAccessors=sum(len(accessor(i)) for i in unique_positions),
                  weldedVertices='UNKNOWN: no topology welding performed',
                  triangles=sum(p['triangles'] for p in primitives), meshNodeCount=len(instances),
                  defaultSceneMeshInstances=len(active), defaultSceneTriangles=mesh_sum(active, 'triangles'),
                  materialCount=len(g.get('materials', [])), materials=g.get('materials', []),
                  textureCount=len(g.get('textures', [])), textures=g.get('textures', []), images=images,
                  imageCount=len(images), rgba8BaseBytes=sum(i['rgba8BaseBytes'] for i in images),
                  animationCount=len(g.get('animations', [])), skinCount=len(g.get('skins', [])),
                  morphTargetCount=sum(len(p.get('targets', [])) for m in g['meshes'] for p in m['primitives']),
                  extensionsUsed=g.get('extensionsUsed', []), extensionsRequired=g.get('extensionsRequired', []),
                  embeddedBufferBytes=g['buffers'][0]['byteLength'], externalDependencies=[],
                  validation='PASS: header/chunks/buffer bounds/dense accessors/finite values/triangle indices/image decode/node cycles; not full Khronos validation')
    return result


def main():
    files = [audit(p) for p in sorted(ROOT.rglob('*')) if p.is_file()]
    groups = collections.defaultdict(list)
    images = collections.defaultdict(list)
    for f in files:
        groups[f['sha256']].append(f['filename'])
        for i, image in enumerate(f.get('images', [])):
            images[image['sha256']].append(f"{f['filename']}#image{i}")
    report = {'reviewDate': '2026-11-15', 'root': str(ROOT), 'fileCount': len(files),
              'totalBytes': sum(f['bytes'] for f in files), 'files': files,
              'exactDuplicateFiles': [v for v in groups.values() if len(v) > 1],
              'exactDuplicateEmbeddedImages': [v for v in images.values() if len(v) > 1]}
    OUT.write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding='utf-8')
    for f in files:
        print(f['filename'], json.dumps({k: f[k] for k in ('bytes', 'meshCount', 'primitiveCount', 'verticesPrimitiveSum', 'verticesUniqueAccessors', 'triangles', 'defaultSceneTriangles', 'materialCount', 'textureCount', 'imageCount', 'rgba8BaseBytes', 'animationCount', 'skinCount', 'extensionsUsed')}))
        print(' images:', [(i['format'], i['width'], i['height']) for i in f['images']])
        print(' materials:', [(m.get('name'), m.get('alphaMode', 'OPAQUE'), m.get('doubleSided', False)) for m in f['materials']])
    print('TOTAL', report['totalBytes'], 'DUPLICATES', report['exactDuplicateFiles'], report['exactDuplicateEmbeddedImages'])


if __name__ == '__main__':
    main()
