"""Rebuild the v4 set with `python tools/dimension_icon_src/dimension_sigils.py --all`.

Requires Pillow. --sample renders a preview without changing the game assets.
"""
import argparse
from pathlib import Path
import sys
from PIL import Image, ImageDraw, ImageFont
from sprite_art import Sprite, INK, WHITE
from worlds import embryo, projection, solidified

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from dimension_icons import ICON_DIR, STAGES, STATES

ROOT = Path(ICON_DIR).parents[2]
SHEET = ROOT / 'verification' / 'dimension_icons_sample_sheet.png'
STAGE_ART = {'embryo': embryo, 'projection': projection, 'solidified': solidified}


def shield(p):
    p.poly('#166359',(37,38),(47,34),(58,38),(58,48),(55,53),(47,59),(40,53),(37,48))
    p.poly('#a0ffcc',(37,38),(47,34),(58,38),(57,47),(54,52),(47,57),(40,51),(38,47))
    p.poly('#1ddb95',(39,40),(47,37),(56,40),(55,47),(52,51),(47,54),(41,49))
    p.poly('#079674',(47,37),(56,40),(55,47),(52,51),(47,54))
    p.line('#075749',4,(41,45),(46,50),(54,42))
    p.line(WHITE,3,(41,44),(46,49),(54,41))


def bolt(p):
    p.poly('#c35727',(47,33),(58,33),(51,43),(59,43),(39,60),(43,49),(35,49))
    p.poly('#ffac17',(47,33),(57,33),(49,43),(58,43),(40,59),(45,47),(36,47))
    p.poly('#ffed66',(47,33),(55,33),(46,44),(53,44),(42,55),(46,46),(38,46))
    p.poly(WHITE,(47,33),(51,33),(40,45))


def alarm(p):
    p.poly('#a31c3e',(46,34),(50,34),(60,54),(59,57),(36,57),(34,54))
    p.poly('#ffb18c',(46,33),(49,33),(60,53),(59,55),(36,55),(34,53))
    p.poly('#ff3b39',(47,35),(49,36),(59,53),(36,53))
    p.rect('#650f32',45,40,6,9); p.rect('#650f32',45,50,6,4)
    p.rect(WHITE,46,39,4,8); p.rect(WHITE,46,49,4,4)


def skull(p):
    p.oval('#9595b3',48,46,11,10); p.rect('#9993aa',42,51,13,8)
    p.oval('#e4e0d5',48,45,11,9); p.rect('#ede9d9',42,51,13,6)
    p.oval('#faf6df',46,42,7,5)
    p.line('#9790ac',2,(50,36),(47,40),(49,42))
    for x in [43,53]:
        p.oval(INK,x,47,3,3)
    p.poly(INK,(48,49),(50,52),(46,52)); p.rect(INK,45,55,2,4); p.rect(INK,50,55,2,4)


BADGES = {'stable': shield, 'unstable': bolt, 'threat': alarm, 'ruin': skull}


def render(stage, state):
    base, badge = Sprite(), Sprite()
    STAGE_ART[stage](base)
    if state == 'ruin':
        base.stone()
        base.line(INK,2,(33,4),(30,12),(34,15),(27,22))
        base.line(INK,1,(31,18),(38,17),(41,19))
    elif state == 'unstable':
        base.line('#ff9724',2,(9,12),(14,7),(14,10),(20,5))
        base.line('#ffb741',2,(50,33),(55,29),(55,32),(59,26))
    elif state == 'threat':
        base.poly('#e32653',(7,5),(15,10),(23,23),(12,16))
        base.poly('#ffb253',(9,7),(15,13),(18,18))
        base.poly('#e32653',(54,5),(50,16),(39,23),(46,10))
        base.poly('#ffb253',(52,8),(49,14),(44,18))
    BADGES[state](badge)
    art = base.outlined()
    art.alpha_composite(badge.outlined(2))
    return art.resize((128,128), Image.Resampling.NEAREST)


def preview(images):
    sheet = Image.new('RGB', (880, 684), '#13141d')
    draw = ImageDraw.Draw(sheet)
    font = ImageFont.load_default(size=16)
    for j,state in enumerate(STATES):
        draw.text((211+j*184,30), state.upper(), anchor='mm', fill=['#89e9ae','#ffc055','#ff7e79','#cac7dd'][j],font=font)
    for i,stage in enumerate(STAGES):
        y = 57+i*205
        draw.text((61,y+82),stage.upper(),anchor='mm',fill='#e9d7b4',font=font)
        for j,state in enumerate(STATES):
            x = 125+j*184
            draw.rounded_rectangle((x,y,x+172,y+193),12,'#1a1c24')
            img = images[stage,state]
            for cx,cy,w in [(86,70,128),(42,160,48),(99,160,32),(141,160,20)]:
                resized = img.resize((w,w),Image.Resampling.LANCZOS)
                sheet.paste(resized,(x+cx-w//2,y+cy-w//2),resized)
    sheet.save(SHEET)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    group = parser.add_mutually_exclusive_group(required=True)
    for option in ('all','sample','check'):
        group.add_argument('--'+option, action='store_true')
    args = parser.parse_args()
    images = {}
    for stage in STAGES:
        for state in STATES:
            image = render(stage,state)
            images[stage,state] = image
            path = Path(ICON_DIR) / f'dim_{stage}_{state}.png'
            if args.all:
                image.save(path)
            if args.check:
                with Image.open(path) as src:
                    if src.mode != 'RGBA' or src.size != image.size or src.tobytes() != image.tobytes():
                        raise ValueError(f'Pixel mismatch: {path.name}')
    if not args.check:
        preview(images)
    print(f'{len(images)} dimension sprites')


if __name__ == '__main__':
    main()
