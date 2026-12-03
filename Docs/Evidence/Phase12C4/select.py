import pathlib,json
r=pathlib.Path('D:/THEHOLLOWenvironment');e=pathlib.Path('D:/HollowEnvironment12C4/Evidence')
groups={
'Fantasy':('Fantasy Props MegaKit[Standard]/Exports/FBX',['Table_Large','Chair_1','Bench','WeaponStand','Barrel','Crate_Wooden','Shelf_Simple','Bookcase_2','BookStand','Book_Stack_1','Scroll_1','CandleStick','Candle_1','Chain_Coil','Banner_1','Anvil','Workbench','Vase_Rubble_Medium']),
'Ruins':('Ultimate Modular Ruins Pack - Aug 2021-20261026T011202Z-1-001/Ultimate Modular Ruins Pack - Aug 2021/FBX',['Column_Round','Column_Round_Short','Wall_Broken','Arch_Gothic','Statue_Stag','Bricks','Skull','Pot1_Broken']),
'Graveyard':('kenney_graveyard-kit_5.0/Models/FBX format',['altar-stone','bench-damaged','debris-wood','rocks','pillar-obelisk','detail-chalice']),
'Nature':('Stylized Nature MegaKit[Standard]/FBX (Unity)',['Fern_1','Grass_Wispy_Short','Rock_Medium_1','DeadTree_1']),
'KayKit':('KayKit_Dungeon_Pack_1.1_FREE/KayKit_Dungeon_Pack_1.1_FREE/Assets/fbx(unity)',['floor_tile_big_grate'])}
rows=[]
for group,(folder,names) in groups.items():
 for name in names:
  p=r/folder/(name+'.fbx');assert p.is_file(),p;rows.append((group+'/'+name,p.as_posix(),group+'/'+name+'.fbx'))
for kind in ['Furniture','Metal','Props','Cloth']:
 for suffix in ['BaseColor','Normal']:
  name=f'T_Trim_{kind}_{suffix}.png';p=r/'Fantasy Props MegaKit[Standard]/Textures'/name;assert p.is_file();rows.append(('Texture',p.as_posix(),'Fantasy/'+name))
for src,dst in [('kenney_graveyard-kit_5.0/Models/FBX format/Textures/colormap.png','Graveyard/colormap.png'),('KayKit_Dungeon_Pack_1.1_FREE/KayKit_Dungeon_Pack_1.1_FREE/Assets/textures/dungeon_texture.png','KayKit/dungeon_texture.png')]:
 p=r/src;assert p.is_file();rows.append(('Texture',p.as_posix(),dst))
(e/'selection.tsv').write_text('\n'.join('\t'.join(v) for v in rows));print('Selected',len(rows),'files;',sum(v[0]!='Texture' for v in rows),'models')
# Material slot/texture evidence from alternative exports (not imported).
out=[]
for name in groups['Fantasy'][1]:
 p=r/'Fantasy Props MegaKit[Standard]/Exports/OBJ'/(name+'.mtl');out.append(str(p)+'\n'+p.read_text())
(e/'selected-material-mappings.txt').write_text('\n'.join(out))
