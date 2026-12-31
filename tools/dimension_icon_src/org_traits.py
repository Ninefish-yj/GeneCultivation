"""Draw the eleven organization role badges on a 32x32 pixel grid.

Run with `python tools/dimension_icon_src/org_traits.py --all` after editing.
`--sample` only renders the preview sheet; `--check` verifies the committed PNGs.
"""
import argparse
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
from sprite_art import Sprite, INK, WHITE

ROOT = Path(__file__).resolve().parents[2]
DEST = ROOT / 'GameResources' / 'trait'
SHEET = ROOT / 'verification' / 'org_traits_sample_sheet.png'

# frame / light / edge / field / field-highlight
GOLD = ('#f7aa34', '#ffe988', '#ad5034', '#3a1d54', '#542c73')
CRIMSON_GOLD = ('#f7aa34', '#ffe988', '#ad5034', '#481b3f', '#642757')
SILVER_BLUE = ('#7fa8df', '#e9f9ff', '#456093', '#182b57', '#223c70')
VIOLET = ('#a87bff', '#f0dcff', '#5a37aa', '#27174d', '#382169')
TEAL = ('#3bc8c6', '#b8ffff', '#1c6c80', '#12354c', '#1a4864')
AZURE = ('#4aa9ff', '#dcf6ff', '#235b9f', '#112456', '#193470')
STEEL = ('#638fd4', '#cde6ff', '#304b80', '#1a2c55', '#243d70')
SLATE = ('#6c9dad', '#d7f0ee', '#375d6e', '#1b3247', '#264257')
MAGENTA = ('#d36bd7', '#ffd9ff', '#7b348c', '#32174b', '#462067')
ROYAL = ('#4a86e4', '#cbe9ff', '#26458e', '#14274f', '#1d376c')
SEA_GOLD = ('#58c9c5', '#d5ffff', '#2a7784', '#2a1d52', '#3c2c6d')


def frame(p, palette):
    frame_c, light, edge, field, field_hi = palette
    # Hexagonal badge with a bevelled metal rim and a dark faceted field.
    p.poly(edge, (16, 1), (28, 7), (28, 23), (16, 30), (4, 23), (4, 7))
    p.poly(frame_c, (16, 2), (27, 8), (27, 22), (16, 29), (5, 22), (5, 8))
    p.line(light, 1, (6, 9), (16, 3), (26, 9))
    p.poly(field_hi, (16, 5), (24, 9), (24, 21), (16, 26), (8, 21), (8, 9))
    p.poly(field, (16, 5), (24, 9), (24, 21), (16, 26), (8, 21), (8, 9))
    p.poly(field_hi, (16, 5), (16, 26), (8, 21), (8, 9))
    # Inner bevel shadow and a single bright rim glint.
    p.line(edge, 1, (24, 9), (24, 21), (16, 26))
    p.rect(light, 7, 10, 1, 4)
    p.rect(light, 9, 8, 2, 1)


def founder(p):
    frame(p, GOLD)
    p.poly(INK, (16, 4), (20, 12), (28, 16), (20, 20), (16, 28), (12, 20), (4, 16), (12, 12))
    p.poly('#f7aa34', (16, 7), (19, 13), (25, 16), (19, 19), (16, 25), (13, 19), (7, 16), (13, 13))
    p.poly('#ffe988', (16, 7), (16, 16), (7, 16), (13, 13))
    p.poly('#fffde5', (16, 10), (18, 14), (22, 16), (18, 18), (16, 22), (14, 18), (10, 16), (14, 14))
    p.poly(WHITE, (16, 13), (19, 16), (16, 19), (13, 16))
    p.rect('#ffdf6b', 15, 15, 2, 2)


def leader(p):
    frame(p, CRIMSON_GOLD)
    p.poly(INK, (5, 10), (11, 14), (16, 5), (21, 14), (27, 10), (25, 25), (7, 25))
    p.poly('#f7aa34', (7, 12), (11, 16), (16, 8), (21, 16), (25, 12), (23, 22), (9, 22))
    p.poly('#ffe988', (7, 12), (11, 16), (10, 22), (9, 22))
    p.poly('#ffe988', (13, 13), (16, 9), (15, 22), (13, 22))
    p.oval('#ffe988', 7, 10, 1, 1)
    p.oval('#ffe988', 25, 10, 1, 1)
    p.oval(WHITE, 16, 8, 1, 1)
    p.rect('#ad5034', 9, 20, 14, 3)
    p.rect('#ffe988', 10, 20, 12, 1)
    p.poly(INK, (16, 15), (20, 18), (16, 22), (12, 18))
    p.poly('#ff3b56', (16, 17), (18, 18), (16, 20), (14, 18))
    p.rect(WHITE, 15, 17, 2, 1)


def deputy(p):
    frame(p, SILVER_BLUE)
    p.line(INK, 5, (8, 15), (16, 9), (24, 15))
    p.line(INK, 5, (8, 23), (16, 17), (24, 23))
    p.line('#63d5ef', 2, (9, 15), (16, 10), (23, 15))
    p.line('#ffe988', 2, (9, 23), (16, 18), (23, 23))
    p.line(WHITE, 1, (10, 14), (16, 10), (21, 13))
    p.oval(INK, 16, 7, 2, 2)
    p.oval('#e9f9ff', 16, 7, 1, 1)
    p.rect('#7fa8df', 12, 20, 8, 1)


def elder(p):
    frame(p, VIOLET)
    # Open book: ice pages over a violet shadow, with a hovering knowledge crystal.
    p.poly(INK, (5, 16), (14, 12), (16, 14), (18, 12), (27, 16), (27, 25), (17, 23), (16, 22), (15, 23), (5, 25))
    p.poly('#e9f4ff', (7, 17), (14, 15), (14, 22), (7, 23))
    p.poly('#c3dcff', (18, 15), (25, 17), (25, 23), (18, 22))
    p.line(INK, 1, (16, 14), (16, 22))
    p.line('#8ea6d6', 1, (9, 18), (13, 17))
    p.line('#8ea6d6', 1, (9, 20), (13, 19))
    p.line('#6f8bc4', 1, (19, 17), (23, 18))
    p.line('#6f8bc4', 1, (19, 19), (23, 20))
    p.poly(INK, (16, 5), (21, 9), (16, 13), (11, 9))
    p.poly('#c79aff', (16, 7), (19, 9), (16, 11), (13, 9))
    p.rect(WHITE, 15, 8, 2, 2)
    p.star(8, 13, 1, '#f0dcff')
    p.star(24, 13, 1, '#f0dcff')


def cadre(p):
    frame(p, TEAL)
    # Four cardinal teeth plus four diagonal teeth, then a bright core.
    p.rect(INK, 14, 4, 4, 6)
    p.rect(INK, 14, 22, 4, 6)
    p.rect(INK, 4, 14, 6, 4)
    p.rect(INK, 22, 14, 6, 4)
    p.poly(INK, (8, 7), (11, 8), (9, 11), (6, 10))
    p.poly(INK, (24, 7), (21, 8), (23, 11), (26, 10))
    p.poly(INK, (8, 25), (11, 24), (9, 21), (6, 22))
    p.poly(INK, (24, 25), (21, 24), (23, 21), (26, 22))
    p.oval(INK, 16, 16, 9, 9)
    p.rect('#3bc8c6', 14, 5, 4, 5)
    p.rect('#3bc8c6', 14, 22, 4, 5)
    p.rect('#3bc8c6', 5, 14, 5, 4)
    p.rect('#3bc8c6', 22, 14, 5, 4)
    p.poly('#3bc8c6', (8, 8), (10, 9), (9, 10), (7, 9))
    p.poly('#3bc8c6', (24, 8), (22, 9), (23, 10), (25, 9))
    p.poly('#3bc8c6', (8, 24), (10, 23), (9, 22), (7, 23))
    p.poly('#3bc8c6', (24, 24), (22, 23), (23, 22), (25, 23))
    p.oval('#3bc8c6', 16, 16, 7, 7)
    p.oval('#1c8f9c', 17, 17, 6, 6)
    p.oval('#5bdde0', 15, 15, 5, 5)
    p.oval(INK, 16, 16, 3, 3)
    p.oval('#b8ffff', 15, 15, 1, 1)
    p.rect(WHITE, 12, 11, 2, 1)


def elite(p):
    frame(p, AZURE)
    # Swept wings behind a bright four-point star medal.
    p.poly(INK, (11, 12), (5, 9), (6, 14), (12, 17))
    p.poly(INK, (21, 12), (27, 9), (26, 14), (20, 17))
    p.poly(INK, (12, 18), (7, 19), (10, 23), (14, 20))
    p.poly(INK, (20, 18), (25, 19), (22, 23), (18, 20))
    p.poly('#dcf6ff', (11, 13), (7, 11), (7, 13), (12, 16))
    p.poly('#dcf6ff', (21, 13), (25, 11), (25, 13), (20, 16))
    p.poly('#7fd3ff', (12, 19), (9, 20), (10, 21), (14, 20))
    p.poly('#7fd3ff', (20, 19), (23, 20), (22, 21), (18, 20))
    p.poly(INK, (16, 5), (20, 12), (26, 16), (20, 20), (16, 27), (12, 20), (6, 16), (12, 12))
    p.poly('#dcf6ff', (16, 8), (19, 13), (24, 16), (19, 19), (16, 24), (13, 19), (8, 16), (13, 13))
    p.poly('#48b9ff', (16, 11), (18, 15), (22, 16), (18, 18), (16, 22), (14, 18), (10, 16), (14, 15))
    p.poly(WHITE, (16, 13), (19, 16), (16, 19), (13, 16))
    p.rect('#b8f4ff', 15, 15, 2, 2)


def member(p):
    frame(p, STEEL)
    # A clean head-and-shoulders silhouette with a cyan collar core.
    p.oval(INK, 16, 11, 6, 6)
    p.poly(INK, (6, 25), (7, 20), (11, 17), (21, 17), (25, 20), (26, 25))
    p.oval('#8ec7ff', 16, 11, 4, 4)
    p.poly('#4f8fe0', (8, 25), (9, 21), (12, 19), (20, 19), (23, 21), (24, 25))
    p.poly('#8ec7ff', (8, 25), (9, 21), (12, 19), (13, 25))
    p.rect('#cde6ff', 13, 8, 4, 2)
    p.rect('#dff4ff', 14, 7, 2, 1)
    p.poly(INK, (12, 21), (16, 24), (20, 21), (20, 25), (12, 25))
    p.poly('#17324f', (13, 22), (16, 24), (19, 22), (19, 25), (13, 25))
    p.poly('#83fcff', (16, 21), (18, 23), (16, 25), (14, 23))
    p.rect(WHITE, 15, 22, 2, 1)


def probation(p):
    frame(p, SLATE)
    # Hourglass: two glass chambers, pale sand and a gold lower mound.
    p.poly(INK, (9, 6), (23, 6), (23, 11), (18, 16), (23, 21), (23, 26), (9, 26), (9, 21), (14, 16), (9, 11))
    p.rect('#d7f0ee', 8, 6, 16, 3)
    p.rect('#8fbec9', 9, 7, 14, 1)
    p.rect('#d7f0ee', 8, 23, 16, 3)
    p.rect('#8fbec9', 9, 24, 14, 1)
    p.poly('#b9e9ea', (11, 10), (21, 10), (16, 15))
    p.poly('#a7dfe2', (11, 22), (21, 22), (16, 17))
    p.poly('#ffd05a', (13, 11), (19, 11), (16, 14))
    p.poly('#ffd05a', (12, 22), (20, 22), (16, 19))
    p.rect('#fff1a6', 13, 20, 3, 1)
    p.rect('#e4f8f6', 12, 10, 1, 2)
    p.rect('#e4f8f6', 12, 20, 1, 2)
    p.rect('#ffe988', 16, 15, 1, 2)


def heritage(p):
    frame(p, MAGENTA)
    # Intertwined double helix with two bright rungs.
    p.line(INK, 5, (11, 6), (20, 10), (11, 15), (20, 20), (11, 26))
    p.line(INK, 5, (21, 6), (12, 10), (21, 15), (12, 20), (21, 26))
    p.line('#ffd76b', 2, (11, 7), (20, 10), (11, 15), (20, 20), (11, 25))
    p.line('#7ff4ff', 2, (21, 7), (12, 10), (21, 15), (12, 20), (21, 25))
    p.line(INK, 3, (12, 10), (20, 10))
    p.line(INK, 3, (12, 20), (20, 20))
    p.line('#fffde5', 1, (13, 10), (19, 10))
    p.line('#fffde5', 1, (13, 20), (19, 20))
    p.rect('#fff1a6', 11, 6, 1, 2)
    p.rect('#c9fbff', 20, 25, 2, 1)
    p.star(16, 15, 1, WHITE)
    p.star(16, 18, 1, WHITE)


def guardian(p):
    frame(p, ROYAL)
    p.poly(INK, (16, 5), (26, 9), (26, 17), (22, 23), (16, 27), (10, 23), (6, 17), (6, 9))
    p.poly('#4a86e4', (16, 7), (24, 10), (24, 17), (20, 21), (16, 25), (12, 21), (8, 17), (8, 10))
    p.poly('#9fd7ff', (16, 7), (24, 10), (24, 17), (20, 21), (16, 24))
    p.poly('#cbe9ff', (16, 7), (16, 24), (12, 21), (8, 17), (8, 10))
    p.line('#ffe988', 1, (16, 8), (23, 11), (23, 17), (20, 20), (16, 23))
    p.poly(INK, (16, 11), (21, 16), (16, 22), (11, 16))
    p.poly('#4fe5f2', (16, 13), (19, 16), (16, 20), (13, 16))
    p.poly(WHITE, (16, 14), (18, 16), (16, 18), (14, 16))
    p.rect('#83fcff', 15, 15, 2, 2)


def guest(p):
    frame(p, SEA_GOLD)
    # Magnifier: a visiting expert's lens, also shared by analysis research nodes.
    p.oval(INK, 13, 12, 8, 8)
    p.oval('#f7aa34', 13, 12, 7, 7)
    p.oval('#ffe988', 12, 11, 5, 5)
    p.oval(INK, 13, 12, 5, 5)
    p.oval('#53dce8', 13, 12, 4, 4)
    p.poly('#a9ffff', (10, 10), (15, 9), (12, 13), (10, 14))
    p.rect(WHITE, 10, 9, 2, 2)
    p.line(INK, 4, (19, 18), (26, 25))
    p.line('#f7aa34', 2, (19, 18), (25, 24))
    p.line('#ffe988', 1, (20, 18), (24, 22))
    p.rect('#ad5034', 24, 24, 2, 2)


DRAWERS = [
    ('founder', founder),
    ('leader', leader),
    ('deputy', deputy),
    ('elder', elder),
    ('cadre', cadre),
    ('elite', elite),
    ('member', member),
    ('probation', probation),
    ('heritage', heritage),
    ('guardian', guardian),
    ('guest', guest),
]


def render(fn):
    p = Sprite(32)
    fn(p)
    return p.outlined().resize((64, 64), Image.Resampling.NEAREST)


def preview(images):
    sheet = Image.new('RGB', (944, 436), '#13141d')
    draw = ImageDraw.Draw(sheet)
    font = ImageFont.load_default(size=15)
    for i, (name, _) in enumerate(DRAWERS):
        col = i % 6
        row = i // 6
        x = 12 + col * 156
        y = 12 + row * 210
        draw.rounded_rectangle((x, y, x + 144, y + 198), 10, '#1a1c24')
        img = images[name]
        for cx, cy, size in [(72, 70, 64), (42, 132, 40), (92, 136, 24), (122, 136, 16)]:
            sample = img.resize((size, size), Image.Resampling.LANCZOS)
            sheet.paste(sample, (x + cx - size // 2, y + cy - size // 2), sample)
        draw.text((x + 72, y + 174), name.upper(), anchor='mm', fill='#edd8b3', font=font)
    sheet.save(SHEET)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    group = parser.add_mutually_exclusive_group(required=True)
    for option in ('all', 'sample', 'check'):
        group.add_argument('--' + option, action='store_true')
    args = parser.parse_args()
    images = {}
    for name, fn in DRAWERS:
        image = render(fn)
        images[name] = image
        path = DEST / ('ds_sect_' + name + '.png')
        if args.all:
            image.save(path)
        if args.check:
            with Image.open(path) as src:
                if src.mode != 'RGBA' or src.size != image.size or src.tobytes() != image.tobytes():
                    raise ValueError(f'Pixel mismatch: {path.name}')
    if not args.check:
        preview(images)
    print(f'{len(images)} organization trait sprites')


if __name__ == '__main__':
    main()
