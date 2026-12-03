"""Print the maintained player guide on one A4 sheet; no game/build changes."""
from pathlib import Path
import re
import sys
sys.dont_write_bytecode=True
import pymupdf
from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import ParagraphStyle
from reportlab.platypus import SimpleDocTemplate, Paragraph, Table, TableStyle
from reportlab.lib import colors
from build_gdd import inline

ROOT=Path(__file__).resolve().parent
OUTPUT=ROOT/'PHASE18_EXPO_QUICK_START.pdf'
def export():
    body=ParagraphStyle('QuickBody',fontName='GDD',fontSize=9,leading=11,spaceAfter=4)
    cell=ParagraphStyle('QuickCell',parent=body,fontSize=8.5,leading=10,spaceAfter=0)
    heading=ParagraphStyle('QuickHeading',parent=body,fontName='GDD-Bold',fontSize=11,leading=13,spaceBefore=5)
    title=ParagraphStyle('QuickTitle',parent=heading,fontSize=16,leading=19)
    lines=(ROOT/'PHASE18_EXPO_QUICK_START.md').read_text(encoding='utf-8').splitlines()
    items=[];i=0;width=A4[0]-60
    while i<len(lines):
        line=lines[i].strip();i+=1
        if not line:continue
        if line.startswith('|'):
            rows=[line]
            while i<len(lines) and lines[i].startswith('|'):rows.append(lines[i]);i+=1
            cells=[[Paragraph(inline(c.strip()),cell) for c in row.strip('|').split('|')] for row in rows if not re.fullmatch(r'[| :\-]+',row)]
            table=Table(cells,colWidths=[width*.41,width*.27,width*.32])
            table.setStyle(TableStyle([('VALIGN',(0,0),(-1,-1),'TOP'),('BACKGROUND',(0,0),(-1,0),colors.HexColor('#eee6db')),('GRID',(0,0),(-1,-1),.3,colors.grey),('TOPPADDING',(0,0),(-1,-1),3),('BOTTOMPADDING',(0,0),(-1,-1),3)]))
            items.append(table)
        else:items.append(Paragraph(inline(line.lstrip('#').strip()),title if line.startswith('# ') else heading if line.startswith('## ') else body))
    doc=SimpleDocTemplate(str(OUTPUT),pagesize=A4,leftMargin=30,rightMargin=30,topMargin=25,bottomMargin=25,title='THE HOLLOW BELOW - Panduan Pemain',author='The Hollow Below')
    doc.build(items)
    with pymupdf.open(OUTPUT) as pdf:
        assert len(pdf)==1,'Quick-start must fit one page without shrinking text'
        assert all(b[0]>=0 and b[1]>=0 and b[2]<=p.rect.width and b[3]<=p.rect.height for p in pdf for b in p.get_text('blocks'))
        assert all(x in pdf[0].get_text() for x in ('Healing Potion','Memory Journal','Respawn','Player.log'))
        print(f'Quick-start: {len(pdf)} page, {len(pdf[0].get_text())} text characters, no out-of-bounds text')
if __name__=='__main__':export()
