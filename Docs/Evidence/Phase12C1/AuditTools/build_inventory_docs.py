import json,pathlib,collections
w=pathlib.Path('D:/HollowMonsterAudit12C1');e=w/'Evidence';root=pathlib.Path('D:/THEHOLLOWmonster')
out=pathlib.Path('D:/the hollow/Docs/Evidence/Phase12C1');out.mkdir(parents=True,exist_ok=True)
inv=json.loads((e/'external-inventory.json').read_text());archive=json.loads((e/'archive-inventory.json').read_text());alt=json.loads((e/'alternate-format-inventory.json').read_text())
lines=['# Phase12C.1 — complete source inventory','', 'Generated from SHA-256 inventory; paths relative to `D:/THEHOLLOWmonster`. Byte counts are source sizes, not runtime memory.','', '| File | Bytes | SHA-256 |','|---|---:|---|']
for x in inv:lines.append(f"| `{x['path']}` | {x['bytes']} | `{x['sha256']}` |")
(out/'SOURCE_INVENTORY.md').write_text('\n'.join(lines),encoding='utf-8')
lines=['# Phase12C.1 — model families and alternate-format clips','', 'These are directly parsed glTF/GLB animation names. Unity FBX results in UNITY_MODEL_INVENTORY.md are authoritative for Unity integration.','', '| Exact source | Meshes | Skin joint counts | Animations |','|---|---:|---|---|']
for x in alt:lines.append(f"| `{x['path']}` | {x['meshes']} | {x['bones']} | {', '.join(x['animations']) or 'none'} |")
(out/'ALTERNATE_FORMAT_INVENTORY.md').write_text('\n'.join(lines),encoding='utf-8')
lines=['# Phase12C.1 — Creatures animation metadata','', 'Source JSON authoring intent; loop/root-motion/events require importer settings and are not automatically embedded in loose FBX. Events are NOT authorized to drive game damage.','', '| Exact JSON | Clip | Seconds | Loop | Root motion | Authored event seconds |','|---|---|---:|---|---|---|']
for p in (root/'Creatures_FBX').rglob('*_clips.json'):
 for c in json.loads(p.read_text())['clips']:lines.append(f"| `{p.relative_to(root)}` | {c['name']} | {c['frames']/c['fps']:.3f} | {c['loop']} | {c['rootMotion']} | {', '.join(str(x) for x in c['events'])} |")
(out/'CREATURE_CLIP_METADATA.md').write_text('\n'.join(lines),encoding='utf-8')
print('Inventory documentation generated',out)
if (e/'unity-inventory.json').exists():
 d=json.loads((e/'unity-inventory.json').read_text())
 lines=['# Phase12C.1 — Unity FBX inventory','', '390 loose FBX imported in isolated Unity6000.6.4f1 with Generic, preserveHierarchy and readable meshes for measurement. No Humanoid compatibility is claimed. Bone count = distinct referenced skin bones, not total transforms. Triangles sum distinct render meshes at bind pose, not draw-call/pass counts. Raw clip loop flags are default loose-FBX imports, not authored JSON loop intent.','', '| Exact source (relative to external root) | Triangles | Vertices | Skin bones | Renderers/material slots | Bind bounds XYZ (m) | Imported clips (seconds) |','|---|---:|---:|---:|---|---|---|']
 for m in d['models']:
  clips=', '.join(c['name'].replace('|',' / ')+f" ({c['seconds']:.3f})" for c in m['clips']) or 'none'
  lines.append(f"| `{m['path'].removeprefix('Assets/Sources/')}` | {m['triangles']} | {m['vertices']} | {m['bones']} | {m['renderers']}/{m['materialSlots']} | {m['size']} | {clips} |")
 (out/'UNITY_MODEL_INVENTORY.md').write_text('\n'.join(lines),encoding='utf-8')
 lines=['# Phase12C.1 — candidate rig probes','', 'Sampling at t0,51%,end; final run uses CPU linear skinning from imported bindposes and weights. meshPoseDelta is maximum sampled vertex movement, not a measure of animation quality. Missing paths=0 establishes transform binding only; gameplay synchronization/Playable runtime remains implementation validation. Capture shader is diagnostic, not final URP material acceptance.','', '| Model | Source clip FBX | Clip | Missing paths | Baked vertex delta (m) | Root / Motion end delta (m) | Capture |','|---|---|---|---:|---:|---|---|']
 for p in d['probes']:
  lines.append(f"| `{p['model'].removeprefix('Assets/Sources/')}` | `{p['clipSource'].removeprefix('Assets/Sources/')}` | {p['clip'].replace('|',' / ')} | {p['missingPaths']} | {p['meshPoseDelta']:.5f} | {p['rootDisplacement']:.5f}/{p['motionDisplacement']:.5f} | {p['capture']} |")
 (out/'RIG_PROBES.md').write_text('\n'.join(lines),encoding='utf-8')
