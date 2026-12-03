"""Export the maintained six-page GDD and its graphical flowchart. No Unity run."""
from datetime import date
from io import BytesIO
from pathlib import Path
from xml.sax.saxutils import escape
import hashlib
import re

import pymupdf as fitz
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.pdfgen import canvas
from reportlab.lib import colors
from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import ParagraphStyle
from reportlab.platypus import (
    SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle,
    PageBreak, KeepInFrame, Image,
)

ROOT = Path(__file__).resolve().parent.parent
DOCS = ROOT / 'Docs'
PDF = ROOT / 'Game-Design-Document-The-Hollow-Below.pdf'
PNG = DOCS / 'GDD_FLOWCHART.png'
FONT_DIR = Path('C:/Windows/Fonts')
for name, filename in [('GDD', 'arial.ttf'), ('GDD-Bold', 'arialbd.ttf'),
                       ('GDD-Italic', 'ariali.ttf'), ('GDD-BoldItalic', 'arialbi.ttf')]:
    pdfmetrics.registerFont(TTFont(name, str(FONT_DIR / filename)))
pdfmetrics.registerFontFamily('GDD', normal='GDD', bold='GDD-Bold',
                            italic='GDD-Italic', boldItalic='GDD-BoldItalic')


def flowchart():
    """Coordinates are top-down; verified five-region route and preserved legacy campaign."""
    w, h = 1120, 980
    buf = BytesIO()
    c = canvas.Canvas(buf, pagesize=(w, h))
    c.setFillColor(colors.HexColor('#faf8f3'))
    c.rect(0, 0, w, h, fill=1, stroke=0)

    def text(x, y, lines, size=15, color='#263238'):
        c.setFillColor(colors.HexColor(color))
        c.setFont('GDD', size)
        for i, line in enumerate(lines.split('\n')):
            c.drawCentredString(x, h-y-i*(size+4), line)

    def box(x, y, bw, bh, label, fill='#e9e4da', diamond=False):
        c.setStrokeColor(colors.HexColor('#73583b'))
        c.setFillColor(colors.HexColor(fill))
        c.setLineWidth(1.7)
        if diamond:
            p = c.beginPath()
            p.moveTo(x+bw/2, h-y)
            p.lineTo(x+bw, h-y-bh/2)
            p.lineTo(x+bw/2, h-y-bh)
            p.lineTo(x, h-y-bh/2)
            p.close()
            c.drawPath(p, fill=1, stroke=1)
        else:
            c.roundRect(x, h-y-bh, bw, bh, 12, fill=1, stroke=1)
        lines = label.split('\n')
        text(x+bw/2, y+bh/2-(len(lines)-1)*9+5, label)

    def arrow(points, label=None, label_at=None):
        c.setStrokeColor(colors.HexColor('#52616b'))
        c.setFillColor(colors.HexColor('#52616b'))
        c.setLineWidth(1.8)
        for (x1,y1),(x2,y2) in zip(points, points[1:]):
            c.line(x1,h-y1,x2,h-y2)
        x1,y1 = points[-2]
        x2,y2 = points[-1]
        dx,dy = x2-x1,y2-y1
        length = (dx*dx+dy*dy)**.5
        ux,uy = dx/length,dy/length
        p=c.beginPath()
        p.moveTo(x2,h-y2)
        p.lineTo(x2-9*ux+4*uy,h-(y2-9*uy-4*ux))
        p.lineTo(x2-9*ux-4*uy,h-(y2-9*uy+4*ux))
        p.close()
        c.drawPath(p,fill=1,stroke=0)
        if label:
            text(*label_at,label,size=12)

    text(560,29,'ALUR PERMAINAN / THE HOLLOW BELOW',18)
    box(375,48,370,54,'Phase20 Main Menu → START\nForsaken / AwakeningCheckpoint',fill='#dce9e1')
    box(30,48,275,54,'Controls / Settings / Credits\nQuit → keluar aplikasi')
    arrow([(375,75),(305,75)],'Pilih', (340,60))
    box(375,143,370,64,'M1 · Eksplorasi + kontrol pemain\nCerita melalui lingkungan / journal')
    box(30,143,275,64,'Menu: inventory / journal\nPause: Resume / Restart · M5–M7')
    box(810,143,280,64,'Encounter · M2–M4\nAttack / dodge / parry / Counter')
    arrow([(560,102),(560,143)],'START', (593,126))
    arrow([(375,165),(305,165)])
    arrow([(305,191),(375,191)],'Resume / selesai', (340,225))
    arrow([(745,165),(810,165)])
    box(825,255,250,80,'HP = 0?',fill='#f5e5c8',diamond=True)
    arrow([(950,207),(950,255)])
    arrow([(825,295),(775,295),(775,192),(745,192)],'Tidak',(785,250))
    box(810,382,280,60,'Kalah → Respawn · M7\nPulihkan checkpoint')
    arrow([(950,335),(950,382)],'Ya',(968,361))
    arrow([(1090,412),(1106,412),(1106,121),(560,121),(560,143)])
    box(395,267,330,90,'Objective / puzzle\nterpenuhi? · M1, M6, M8',fill='#f5e5c8',diamond=True)
    arrow([(560,207),(560,267)])
    arrow([(395,312),(345,312),(345,240),(475,240),(475,207)],'Tidak: cari petunjuk',(445,258))
    box(405,408,310,70,'Jalur scene yang dimainkan?',fill='#f5e5c8',diamond=True)
    arrow([(560,357),(560,408)],'Ya',(579,387))
    box(55,525,410,68,'DUNIA LIMA REGION · 14E\nForsaken ↔ Drowned ↔ Archive',fill='#dce9e1')
    box(655,525,410,68,'KAMPANYE LIMA SCENE (LEGACY)\nContinue membawa progres antarscene',fill='#dfe7f1')
    arrow([(405,443),(260,443),(260,525)])
    arrow([(715,443),(860,443),(860,525)])
    box(55,647,410,65,'↔ Sanctum / Warden ↔ Heart\nGuardian Blade; checkpoint bersama',fill='#dce9e1')
    arrow([(260,593),(260,647)])
    arrow([(55,680),(14,680),(14,113),(427,113),(427,143)],'Kembali eksplorasi',(145,627))
    box(655,640,410,64,'M8 · Final encounter\nKalahkan The Unremembered')
    arrow([(465,680),(655,680)],'Heart',(558,663))
    arrow([(860,593),(860,640)])
    arrow([(1065,557),(1090,557),(1090,486),(745,486),(745,207)],'Stage berikut → gameplay',(917,476))
    box(700,747,320,68,'M8 · Tinjau pilihan akhir\nlalu konfirmasi',fill='#f5e5c8')
    arrow([(860,704),(860,747)])
    box(530,866,270,64,'THE SEAL\nSegel pulih; Ethan tinggal',fill='#dce9e1')
    box(825,866,270,64,'THE RELEASE\nEthan keluar; entitas terlepas',fill='#f0ded9')
    arrow([(800,815),(800,838),(665,838),(665,866)])
    arrow([(920,815),(920,838),(960,838),(960,866)])
    text(300,776,'Hijau: lima region, otomatis PASS\nBiru: kampanye lima scene legacy\nManual pending; GDD belum final',14)
    text(560,962,'Stage A menu: Windows QA PASS; human pending. Legacy lewat Editor, bukan mode di menu.',12)
    c.showPage()
    c.save()
    with fitz.open(stream=buf.getvalue(),filetype='pdf') as rendered:
        rendered[0].get_pixmap(matrix=fitz.Matrix(1.5,1.5),alpha=False).save(PNG)


def inline(value):
    value=escape(value)
    value=re.sub(r'`([^`]+)`',r'\1',value)
    value=re.sub(r'\*\*(.+?)\*\*',r'<b>\1</b>',value)
    return re.sub(r'(?<!\*)\*([^*]+)\*(?!\*)',r'<i>\1</i>',value)


def export():
    template=ROOT/'Game-Design-Document-Template.pdf'
    original=hashlib.sha256(template.read_bytes()).hexdigest()
    flowchart()
    body=ParagraphStyle('Body',fontName='GDD',fontSize=9.5,leading=12.7,spaceAfter=5)
    styles={'body':body,'cell':ParagraphStyle('Cell',parent=body,fontSize=8.1,leading=10.5,spaceAfter=0)}
    for level,size in [(1,20),(2,13),(3,10.5)]:
        styles[level]=ParagraphStyle(str(level),parent=body,fontName='GDD-Bold',fontSize=size,leading=size+3,spaceBefore=6,spaceAfter=5,textColor=colors.HexColor('#674b31'))
    width=A4[0]-88
    pages=(DOCS/'GAME_DESIGN_DOCUMENT.md').read_text(encoding='utf-8').split('<!-- PAGEBREAK -->')
    assert len(pages)==6,'Expected six template sections'
    story=[]
    for index,section in enumerate(pages):
        lines=section.splitlines();items=[];i=0
        while i<len(lines):
            line=lines[i].strip();i+=1
            if not line or line.startswith('<!--'):continue
            if line.startswith('!['):
                assert '(GDD_FLOWCHART.png)' in line
                items.extend([Image(str(PNG),width=width,height=width*980/1120),Spacer(1,6)])
                continue
            if line.startswith('|'):
                rows=[line]
                while i<len(lines) and lines[i].strip().startswith('|'):
                    rows.append(lines[i].strip());i+=1
                cells=[[c.strip() for c in row.strip('|').split('|')] for row in rows if not re.fullmatch(r'[| :\-]+',row)]
                count=len(cells[0])
                fractions=([.30,.45,.25] if index==3 else [.22,.16,.38,.24] if count==4 else [.42,.33,.25] if count==3 else [1/count]*count)
                table=Table([[Paragraph(inline(c),styles['cell']) for c in row] for row in cells],colWidths=[width*f for f in fractions])
                table.setStyle(TableStyle([('BACKGROUND',(0,0),(-1,0),colors.HexColor('#eee6db')),('VALIGN',(0,0),(-1,-1),'TOP'),('GRID',(0,0),(-1,-1),.35,colors.HexColor('#cfc7bd')),('LEFTPADDING',(0,0),(-1,-1),5),('RIGHTPADDING',(0,0),(-1,-1),5),('TOPPADDING',(0,0),(-1,-1),5),('BOTTOMPADDING',(0,0),(-1,-1),5)]))
                items.extend([table,Spacer(1,6)]);continue
            if line.startswith('#'):
                level=len(line)-len(line.lstrip('#'))
                items.append(Paragraph(inline(line[level:].strip()),styles[min(level,3)]));continue
            if line.startswith('- '):line='• '+line[2:]
            items.append(Paragraph(inline(line),body))
        story.append(KeepInFrame(width,A4[1]-112,items,mode='shrink',hAlign='LEFT',vAlign='TOP'))
        if index<5:story.append(PageBreak())
    def page_header(c,doc):
        c.saveState();c.setFont('GDD',8);c.setFillColor(colors.HexColor('#674b31'))
        c.drawString(44,A4[1]-28,'THE HOLLOW BELOW / GAME DESIGN DOCUMENT')
        c.setStrokeColor(colors.HexColor('#cfc7bd'));c.line(44,A4[1]-36,A4[0]-44,A4[1]-36)
        c.setFont('GDD',7.5);c.drawString(44,27,f'Ekspor {date.today().isoformat()} | Desain dan status sesuai sumber GDD')
        c.drawRightString(A4[0]-44,27,f'{doc.page} / 6');c.restoreState()
    doc=SimpleDocTemplate(str(PDF),pagesize=A4,leftMargin=44,rightMargin=44,topMargin=48,bottomMargin=44,title='THE HOLLOW BELOW - Game Design Document',author='The Hollow Below',pageCompression=1)
    doc.build(story,onFirstPage=page_header,onLaterPages=page_header)
    with fitz.open(PDF) as check:
        assert len(check)==6
        assert check[3].get_images(),'Missing graphical flowchart on page 4'
        assert all(len(page.get_text())>500 for page in check)
    assert hashlib.sha256(template.read_bytes()).hexdigest()==original
    print(f'GDD exported: {PDF.name}, {PDF.stat().st_size} bytes; 6 pages; page 4 image verified')
    print(f'Flowchart: {PNG.name}, {PNG.stat().st_size} bytes; original template unchanged')


if __name__=='__main__':
    export()
