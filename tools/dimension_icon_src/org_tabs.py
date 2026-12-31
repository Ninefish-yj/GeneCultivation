"""Draw the six existing organization tabs on a 32x32 pixel grid."""
import argparse
from pathlib import Path
from PIL import Image, ImageDraw
from sprite_art import Sprite, WHITE, INK

ROOT = Path(__file__).resolve().parents[2]
DEST = ROOT / 'GameResources' / 'ui' / 'org_icons'
GOLD, LIGHT, EDGE = '#f7aa34', '#ffe988', '#ad5034'
BLUE, CYAN, TEAL = '#3969c6', '#83fcff', '#19929f'


def overview(p):
    p.poly(EDGE,(3,5),(16,2),(28,5),(27,18),(24,24),(16,29),(7,24),(4,18))
    p.poly(GOLD,(3,5),(16,2),(28,5),(26,18),(23,23),(16,27),(8,23),(5,17))
    p.poly(LIGHT,(3,5),(16,2),(28,5),(16,6),(7,9),(6,17))
    p.poly('#413791',(7,8),(16,5),(25,8),(23,19),(16,24),(9,19))
    p.poly('#8157dd',(7,8),(16,5),(16,24),(9,19))
    p.poly(GOLD,(16,6),(19,12),(24,14),(19,16),(16,23),(13,16),(8,14),(13,12))
    p.poly(WHITE,(16,7),(16,14),(9,14),(14,12))
    p.oval('#ffe890',16,14,2,2); p.star(26,5,3)


def members(p):
    for x,y,shade,c,shine in [(9,13,'#394fa8','#659cff','#a6efff'),(22,13,'#156473','#33bfad','#8efdd5'),(16,9,EDGE,GOLD,LIGHT)]:
        w = 5 if x==16 else 4
        p.oval(INK,x,23,w+3,6); p.oval(shade,x,23,w+2,5)
        p.oval(c,x,22,w+1,4); p.rect(shine,x-w,21,2,4)
        p.oval(INK,x,y,w+1,w+2); p.oval(shade,x,y,w,w+1)
        p.oval(c,x,y-1,w,w); p.rect(shine,x-3,y-4,4,3)


def research(p):
    p.poly(BLUE,(11,4),(20,4),(20,12),(28,24),(26,28),(5,28),(3,24),(11,12))
    p.poly(CYAN,(12,4),(19,4),(19,12),(27,24),(25,26),(6,26),(4,24),(12,12))
    p.poly('#346291',(14,6),(17,6),(17,13),(24,24),(7,24),(14,13))
    p.poly('#b171f0',(11,17),(16,18),(20,16),(25,24),(7,24))
    p.rect('#794fd2',8,23,16,2); p.oval('#ffe8fe',13,21,2,2); p.rect('#fffdd5',17,19,2,2)
    p.rect('#269fb9',9,3,13,4); p.rect(CYAN,9,3,13,2); p.rect(WHITE,10,3,5,2)
    p.line(WHITE,2,(12,8),(12,12),(6,22)); p.star(25,10,3,LIGHT); p.star(5,13,2)


def actions(p):
    for sign in [-1,1]:
        def point(x,y):
            return (x if sign>0 else 31-x,y)
        p.line(INK,8,point(6,25),point(25,6)); p.line(EDGE,4,point(6,25),point(12,19))
        p.poly('#518cbc',point(9,18),point(24,3),point(29,2),point(28,8),point(14,23))
        p.poly('#b0f6ff',point(9,18),point(24,3),point(29,2),point(11,20))
        p.line(WHITE,2,point(10,18),point(25,3)); p.line(EDGE,5,point(6,15),point(16,25))
        p.line(GOLD,3,point(6,14),point(17,25)); p.oval(GOLD,*point(5,26),2,2)
        p.line(LIGHT,1,point(6,13),point(17,24)); p.rect(WHITE,*point(5,25),1,1)


def relations(p):
    def link(x,y,shade,c,shine):
        pts=[(x-6,y-2),(x-2,y-6),(x+2,y-6),(x+6,y-2),(x+6,y+2),(x+2,y+6),(x-2,y+6),(x-6,y+2),(x-6,y-2)]
        p.line(INK,7,*pts); p.line(shade,5,*pts); p.line(c,3,*[(a,b-1) for a,b in pts]); p.line(shine,2,*pts[:3])
    link(11,20,TEAL,'#49d7ed',WHITE); link(20,11,EDGE,GOLD,LIGHT)
    p.line(INK,7,(12,14),(17,19)); p.line(TEAL,5,(12,14),(17,19)); p.line(CYAN,3,(12,13),(17,18))
    p.star(7,7,3,LIGHT); p.star(25,24,2)


def succession(p):
    p.poly(EDGE,(2,8),(10,15),(16,4),(22,15),(29,8),(26,25),(6,25))
    p.poly(GOLD,(2,8),(10,15),(16,4),(22,15),(29,8),(25,21),(6,21))
    p.poly(LIGHT,(2,8),(9,15),(8,21),(6,21)); p.poly(LIGHT,(11,16),(16,5),(15,21))
    p.rect(GOLD,5,23,22,4); p.rect(LIGHT,5,23,22,2); p.rect(EDGE,6,26,20,2)
    p.poly(EDGE,(16,11),(21,17),(16,23),(11,17)); p.poly('#f23154',(16,12),(20,17),(16,21),(12,17))
    p.rect('#ffb8b1',14,15,3,3)
    for x,y in [(4,8),(16,4),(27,8)]:
        p.oval(GOLD,x,y,2,2); p.rect(WHITE,x-1,y-1,2,2)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--check', action='store_true', help='Verify pixel data without writing files')
    args = parser.parse_args()
    if not args.check:
        DEST.mkdir(exist_ok=True)
    page=Image.new('RGB',(720,162),'#181527')
    draw=ImageDraw.Draw(page)
    for i,fn in enumerate([overview,members,research,actions,relations,succession]):
        p=Sprite(32)
        fn(p)
        icon=p.outlined().resize((64,64),Image.Resampling.NEAREST)
        path = DEST / ('org_tab_'+fn.__name__+'.png')
        if args.check:
            with Image.open(path) as src:
                if src.mode != 'RGBA' or src.size != icon.size or src.tobytes() != icon.tobytes():
                    raise ValueError(f'Pixel mismatch: {path.name}')
            continue
        icon.save(path)
        x=60+i*120
        draw.rounded_rectangle((x-54,8,x+54,154),10,'#242137')
        for size,y in [(64,18),(20,92)]:
            sample=icon.resize((size,size),Image.Resampling.LANCZOS)
            page.paste(sample,(x-size//2,y),sample)
        draw.text((x,133),fn.__name__.upper(),fill='#edd8b3',anchor='mm',font_size=13)
    if not args.check:
        page.save(ROOT/'verification'/'org_tabs_sample_sheet.png')
    print('6 organization tab sprites')
