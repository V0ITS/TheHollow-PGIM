import pathlib,shutil,json
from PIL import Image,ImageDraw
work=pathlib.Path('D:/HollowParry13A1');ev=work/'Evidence';dest=pathlib.Path('D:/the hollow/Docs/Evidence/Phase13A1');dest.mkdir(parents=True,exist_ok=True)
for name in ['baseline.py','integrity.py','run.ps1','publish.py']:shutil.copy2(work/name,ev/name)
sheet=Image.new('RGB',(960,1130),'#20252b');draw=ImageDraw.Draw(sheet)
for row,style in enumerate(['Sword','Greatsword','BattleAxe']):
 for col,phase in enumerate(['before','after']):
  image=Image.open(ev/f'{phase}-{style}-idle-failure-contact-side.png');image.thumbnail((460,340));sheet.paste(image,(col*480+(480-image.width)//2,row*375+28));draw.text((col*480+15,row*375+8),f'{phase.upper()} - {style}',fill='white')
sheet.save(ev/'parry-comparison.jpg',quality=94)
for p in ev.iterdir():
 if p.is_file():shutil.copy2(p,dest/p.name)
print('Parry gameplay captures:',len(list(ev.glob('before-*.png'))+list(ev.glob('after-*.png')))-len(list(ev.glob('before-*-side.png'))+list(ev.glob('after-*-side.png'))))
print('Published files:',len(list(dest.iterdir())))
