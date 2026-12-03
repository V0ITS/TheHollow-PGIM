import pathlib,json,shutil,hashlib
r=pathlib.Path('D:/the hollow');s=pathlib.Path('D:/THEHOLLOWui/emberhold-free-v1.0/emberhold-free');d=r/'Assets/_Project/UI/Resources/HollowUI';d.mkdir(parents=True,exist_ok=True)
names=['panel_plain','panel_ornate','panel_inset','tooltip','bar_frame','bar_fill_hp','bar_fill_mp','slot_empty','slot_selected','btn_standard_normal','btn_standard_hover','btn_standard_pressed','btn_standard_disabled']
files=[(s/'ui/png'/f'{n}.png',d/f'{n}.png') for n in names]
files += [(s/'icons/png/white/64px'/f'{n}.png',d/f'{n}.png') for n in ['sword','attack','potion','scroll','heart','shield']]
files += [(s/'sfx/ogg'/f'{n}.ogg',d/f'{n}.ogg') for n in ['ui_panel_open','ui_panel_close','ui_confirm'] if (s/'sfx/ogg'/f'{n}.ogg').exists()]
files += [(s/'LICENSE.txt',r/'Assets/_Project/UI/EMBERHOLD-LICENSE.txt')]
rows=[]
for src,dst in files:
 assert not dst.exists(),dst
 shutil.copyfile(src,dst);assert src.read_bytes()==dst.read_bytes()
 rows.append(dict(source=str(src),path=dst.relative_to(r).as_posix(),bytes=dst.stat().st_size,sha256=hashlib.sha256(dst.read_bytes()).hexdigest()))
(r/'Docs/Evidence/Phase15A/imported-assets.json').write_text(json.dumps(rows,indent=2));print(len(rows),sum(x['bytes'] for x in rows))
