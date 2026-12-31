"""Draw the six organization tabs on a 32x32 pixel grid."""
import argparse
from pathlib import Path
from PIL import Image, ImageDraw
from sprite_art import Sprite, WHITE, INK

ROOT = Path(__file__).resolve().parents[2]
DEST = ROOT / 'GameResources' / 'ui' / 'org_icons'
SHEET = ROOT / 'verification' / 'org_tabs_sample_sheet.png'

GOLD, LIGHT, EDGE = '#f7aa34', '#ffe988', '#ad5034'
BLUE, CYAN, DEEP = '#3969c6', '#83fcff', '#173b78'
TEAL, TEAL_DARK, TEAL_LIGHT = '#19929f', '#0e5d72', '#8efdd5'


def _mirror(points):
    return [(31 - x, y) for x, y in points]


def overview(p):
    # Gold-rimmed shield with a violet field and a bright compass star.
    p.poly(EDGE, (3, 4), (16, 1), (28, 4), (28, 17), (24, 24), (16, 30), (7, 24), (4, 17))
    p.poly(GOLD, (4, 5), (16, 2), (27, 5), (27, 17), (23, 23), (16, 28), (8, 23), (5, 17))
    p.poly(LIGHT, (4, 5), (16, 2), (27, 5), (16, 6), (8, 8), (7, 17))
    p.poly('#392376', (7, 8), (16, 5), (25, 8), (24, 19), (16, 24), (9, 19))
    p.poly('#6845c8', (7, 8), (16, 5), (16, 24), (9, 19))
    p.poly('#8a5ff0', (8, 9), (14, 7), (11, 15))
    p.poly(EDGE, (16, 5), (20, 11), (25, 14), (20, 16), (16, 24), (12, 16), (7, 14), (12, 11))
    p.poly(GOLD, (16, 6), (19, 12), (23, 14), (19, 16), (16, 22), (13, 16), (9, 14), (13, 12))
    p.poly(LIGHT, (16, 6), (16, 14), (9, 14), (13, 12))
    p.poly(WHITE, (16, 9), (18, 13), (21, 14), (18, 15), (16, 19), (14, 15), (11, 14), (14, 13))
    p.star(26, 5, 3, LIGHT)


def members(p):
    # Two flanking members sit behind the gold central figure.
    for x, y, shade, color, shine in [(9, 13, '#24408f', '#5b8fe8', '#a8dcff'),
                                      (22, 13, '#0f5c6e', '#2fb9aa', '#8efdd5'),
                                      (16, 9, EDGE, GOLD, LIGHT)]:
        w = 5 if x == 16 else 4
        p.oval(INK, x, 23, w + 3, 6)
        p.oval(shade, x, 23, w + 2, 5)
        p.oval(color, x, 22, w + 1, 4)
        p.rect(shine, x - w, 21, 2, 4)
        p.oval(INK, x, y, w + 1, w + 2)
        p.oval(shade, x, y, w, w + 1)
        p.oval(color, x, y - 1, w, w)
        p.rect(shine, x - 3, y - 4, 4, 3)
        p.rect(WHITE, x - 3, y - 4, 2, 1)


def research(p):
    # Conical glass flask with a violet reagent, bubbles and a bubble star.
    p.poly(BLUE, (11, 4), (20, 4), (20, 12), (28, 24), (26, 29), (5, 29), (3, 24), (11, 12))
    p.poly('#2466a8', (12, 4), (19, 4), (19, 12), (26, 24), (25, 27), (6, 27), (5, 24), (12, 12))
    p.poly(CYAN, (12, 5), (17, 5), (17, 13), (23, 23), (22, 25), (8, 25), (7, 23), (14, 13))
    p.poly(DEEP, (13, 6), (16, 6), (16, 14), (22, 23), (9, 23), (14, 14))
    p.poly('#a35fe8', (10, 18), (16, 19), (21, 17), (24, 23), (24, 25), (7, 25), (7, 23))
    p.poly('#d58cff', (10, 19), (16, 20), (21, 18), (23, 22), (8, 22))
    p.rect('#6d3fc2', 7, 23, 18, 2)
    p.oval('#ffe4ff', 12, 21, 2, 2)
    p.oval('#fffde5', 18, 18, 1, 1)
    p.rect('#1c98b4', 8, 3, 15, 4)
    p.rect(CYAN, 9, 3, 13, 2)
    p.rect(WHITE, 10, 3, 6, 1)
    p.line(WHITE, 2, (13, 8), (13, 13), (8, 22))
    p.rect(WHITE, 14, 10, 1, 3)
    p.star(25, 9, 3, LIGHT)
    p.star(5, 13, 2, CYAN)


def actions(p):
    # Crossed blue-ice blades over gold guards and wrapped grips.
    for sign in (1, -1):
        def pt(x, y):
            return (x, y) if sign > 0 else (31 - x, y)

        blade_ink = [pt(10, 21), pt(25, 3), pt(29, 2), pt(28, 8), pt(14, 24), pt(11, 24)]
        blade_edge = [pt(11, 20), pt(25, 5), pt(28, 4), pt(27, 8), pt(14, 22), pt(12, 22)]
        blade_light = [pt(11, 19), pt(25, 4), pt(27, 3), pt(27, 6), pt(13, 21)]
        p.poly(INK, *blade_ink)
        p.poly('#4f98c9', *blade_edge)
        p.poly('#8fd4f2', *[pt(11, 20), pt(25, 5), pt(28, 4), pt(27, 6), pt(13, 21)])
        p.poly('#d9fbff', *[pt(12, 19), pt(25, 4), pt(27, 3), pt(27, 5), pt(13, 20)])
        p.line(WHITE, 1, pt(11, 19), pt(25, 4))
        p.line('#d7fbff', 1, pt(13, 21), pt(24, 9))
        # Crossguard: perpendicular to the blade just above the grip.
        p.line(INK, 6, pt(5, 15), pt(16, 26))
        p.line(EDGE, 5, pt(5, 15), pt(16, 26))
        p.line(GOLD, 3, pt(6, 15), pt(16, 25))
        p.line(LIGHT, 1, pt(6, 14), pt(15, 23))
        # Grip and pommel.
        p.line(INK, 5, pt(9, 22), pt(5, 26))
        p.line('#8a4b2b', 3, pt(9, 22), pt(5, 26))
        p.line(GOLD, 1, pt(8, 22), pt(5, 25))
        p.oval(INK, *pt(4, 27), 3, 3)
        p.oval(GOLD, *pt(4, 27), 2, 2)
        p.rect(LIGHT, *pt(4, 26), 2, 1)


def relations(p):
    # Two interlocked links: teal on the lower left, warm gold on the upper right.
    def link(x, y, shade, c, shine):
        pts = [(x - 6, y - 2), (x - 2, y - 6), (x + 2, y - 6), (x + 6, y - 2),
               (x + 6, y + 2), (x + 2, y + 6), (x - 2, y + 6), (x - 6, y + 2), (x - 6, y - 2)]
        p.line(INK, 7, *pts)
        p.line(shade, 5, *pts)
        p.line(c, 3, *[(a, b - 1) for a, b in pts])
        p.line(shine, 2, *pts[:3])

    link(11, 20, TEAL_DARK, '#49d7ed', WHITE)
    link(20, 11, EDGE, GOLD, LIGHT)
    # Short weave at the crossing: the cyan link hooks over the gold one.
    p.line(INK, 7, (12, 14), (17, 19))
    p.line(TEAL_DARK, 5, (12, 14), (17, 19))
    p.line(CYAN, 3, (12, 13), (17, 18))
    p.star(7, 7, 3, LIGHT)
    p.star(25, 24, 2, CYAN)


def succession(p):
    # Three-point crown with a red heart gem and a bright gold band.
    p.poly(EDGE, (2, 7), (10, 14), (16, 3), (22, 14), (30, 7), (27, 25), (5, 25))
    p.poly(GOLD, (3, 8), (10, 15), (16, 5), (22, 15), (29, 8), (26, 21), (6, 21))
    p.poly(LIGHT, (3, 8), (10, 15), (9, 21), (6, 21))
    p.poly(LIGHT, (12, 16), (16, 6), (15, 21), (12, 21))
    p.poly(LIGHT, (22, 15), (29, 8), (26, 21), (22, 21))
    p.rect(EDGE, 5, 22, 22, 5)
    p.rect(GOLD, 5, 22, 22, 3)
    p.rect(LIGHT, 6, 22, 20, 2)
    p.rect('#8a3d2f', 6, 26, 20, 1)
    p.poly(EDGE, (16, 10), (21, 17), (16, 23), (11, 17))
    p.poly('#ff3b56', (16, 12), (19, 17), (16, 21), (13, 17))
    p.poly('#ff9fa6', (15, 14), (17, 16), (15, 18), (13, 17))
    p.rect(WHITE, 14, 15, 2, 2)
    for x, y in [(3, 8), (16, 4), (28, 8)]:
        p.oval(INK, x, y, 3, 3)
        p.oval(GOLD, x, y, 2, 2)
        p.rect(WHITE, x - 1, y - 2, 2, 1)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--check', action='store_true', help='Verify pixel data without writing files')
    parser.add_argument('--sample', action='store_true', help='Render the preview sheet without writing game assets')
    args = parser.parse_args()
    if not args.check and not args.sample:
        DEST.mkdir(exist_ok=True)
    page = Image.new('RGB', (720, 162), '#181527')
    draw = ImageDraw.Draw(page)
    for i, fn in enumerate([overview, members, research, actions, relations, succession]):
        p = Sprite(32)
        fn(p)
        icon = p.outlined().resize((64, 64), Image.Resampling.NEAREST)
        path = DEST / ('org_tab_' + fn.__name__ + '.png')
        if args.check:
            with Image.open(path) as src:
                if src.mode != 'RGBA' or src.size != icon.size or src.tobytes() != icon.tobytes():
                    raise ValueError(f'Pixel mismatch: {path.name}')
            continue
        if not args.sample:
            icon.save(path)
        x = 60 + i * 120
        draw.rounded_rectangle((x - 54, 8, x + 54, 154), 10, '#242137')
        for size, y in [(64, 18), (20, 92)]:
            sample = icon.resize((size, size), Image.Resampling.LANCZOS)
            page.paste(sample, (x - size // 2, y), sample)
        draw.text((x, 133), fn.__name__.upper(), fill='#edd8b3', anchor='mm', font_size=13)
    if not args.check:
        page.save(SHEET)
    print('6 organization tab sprites')
