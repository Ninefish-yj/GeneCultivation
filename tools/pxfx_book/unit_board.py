#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""图元对照板：把共享火元素图集的 12 件 v2 手绘切件（PxFireAtlas 同源）摊开在深/浅底上做目检。

用法：
    python3 tools/pxfx_book/unit_board.py [--out verification/fx_units_board_2026-12-22.png]

输出：一张 PNG，上半深底、下半浅底；每件一行：名字/尺寸/帧数/锚点 + 该件全部帧（按最大边 150px 放大或缩小）。
用法说明（给美术/验收）：看毛边是否手绘、色阶带是否够（每件只占自己那段色阶）、透明边是否干净。
"""
import argparse
import os
import sys

from PIL import Image, ImageDraw, ImageFont

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pxb2 import read_any  # noqa: E402

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
BOOK = os.path.join(REPO, 'GameResources', 'fx', 'ytbook')

UNITS = [
    ('arc_rot', '焰带弧（-52°..+52° 9 角度）', 163, 157),
    ('blast_burst', '爆焰团', 205, 205),
    ('white_core', '白热核', 100, 103),
    ('smoke_puff', '烟团', 120, 99),
    ('comet_orb', '火球弹体头', 120, 120),
    ('flame_ribbon', '厚尾焰 / 焰带', 312, 89),
    ('shock_ring', '冲击环', 140, 52),
    ('flame_tongue', '火舌', 90, 102),
    ('streak_thrust', '直刺束', 8, 44),
    ('streak_tail', '镜像直刺束（尾焰）', 212, 44),
    ('ember_grain', '火星 / 余烬', 30, 30),
    ('scorch_patch', '灼痕 / 地裂', 160, 21),
]

CELL = 190
BGPAD = 4
ROW_H = CELL + 26

# 索引帧书里 R 通道存的是「色板序号」（0..7，见 PxFrameBook.BlitCore：pi = R/17），
# 运行时由 PxFireAtlas.Blit 用条目自己的 palette 查色。这里用代表色板（熔骨横扫 7 阶）上色，
# 让对照板看到真实观感；每件的「色阶占用」也因此一目了然。
REPR_PALETTE = ['#2B0E06', '#6E1F0C', '#B03A12', '#E85A1E', '#FF8A3C', '#FFC490', '#FFF0DC']


def _colorize(im, pal_hex):
    import numpy as np
    a = np.asarray(im.convert('RGBA')).copy()
    pal = np.array([(int(h[1:3], 16), int(h[3:5], 16), int(h[5:7], 16)) for h in pal_hex], np.uint8)
    idx = np.clip((a[..., 0].astype(np.int32) // 17), 0, len(pal) - 1)
    # 仅当 R==G==B（未上色索引帧）时替换色相，保留 alpha
    gray = (a[..., 0] == a[..., 1]) & (a[..., 1] == a[..., 2])
    out = a.copy()
    out[..., 0] = np.where(gray, pal[idx, 0], a[..., 0])
    out[..., 1] = np.where(gray, pal[idx, 1], a[..., 1])
    out[..., 2] = np.where(gray, pal[idx, 2], a[..., 2])
    return Image.fromarray(out, 'RGBA')


def _font(size, bold=False):
    for p in ('/usr/share/fonts/opentype/noto/NotoSansCJK-Bold.ttc' if bold
              else '/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc',
              '/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc'):
        if os.path.exists(p):
            try:
                return ImageFont.truetype(p, size)
            except OSError:
                pass
    return ImageFont.load_default()


def _fit(im, box):
    """等比缩到 box 内（不放大超过原尺寸的 3 倍，最近邻保持像素感）。"""
    s = min(box / im.width, box / im.height)
    s = min(s, 3.0)
    w = max(1, int(round(im.width * s)))
    h = max(1, int(round(im.height * s)))
    return im.resize((w, h), Image.NEAREST)


def draw_section(board, y0, bg_rgb, fg, sub, data):
    dr = ImageDraw.Draw(board)
    W = board.width
    y = y0
    dr.text((14, y), sub, font=_font(22, True), fill=fg)
    y += 34
    for name, desc, ax, ay in UNITS:
        frames = data[name]
        n = len(frames)
        dr.text((14, y + 4), name, font=_font(18, True), fill=fg)
        dr.text((14, y + 30), desc, font=_font(13), fill=(190, 180, 168) if fg[0] > 128 else (120, 110, 100))
        dr.text((14, y + 50), '%dx%d / %d 帧 / 锚(%d,%d)' % (frames[0].width, frames[0].height, n, ax, ay),
                font=_font(12), fill=(160, 150, 138) if fg[0] > 128 else (130, 120, 110))
        x = 330
        for i, im in enumerate(frames):
            t = _fit(im, CELL)
            # 每格垫一个浅一点的次底色框，标出图元边界
            cellbg = tuple(min(255, c + 14) if fg[0] > 128 else max(0, c - 10) for c in bg_rgb)
            dr.rectangle([x, y, x + CELL - 1, y + CELL - 1], fill=cellbg)
            ox = x + (CELL - t.width) // 2
            oy = y + (CELL - t.height) // 2
            # 锚点十字
            asx = ox + int(round(ax * (t.width / float(im.width))))
            asy = oy + int(round(ay * (t.height / float(im.height))))
            board.paste(t, (ox, oy), t)
            if x + CELL + 6 < W - 30:
                pass
            x += CELL + BGPAD
            if x + CELL > W - 10:
                break
        y += ROW_H
    return y


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--out', default=os.path.join(REPO, 'verification', 'fx_units_board_2026-12-22.png'))
    args = ap.parse_args()

    data = {}
    for name, _desc, _ax, _ay in UNITS:
        p = os.path.join(BOOK, name + '.pxb')
        data[name] = [_colorize(im, REPR_PALETTE) for im in read_any(p)]

    W = 330 + 9 * (CELL + BGPAD) + 20
    H = 60 + len(UNITS) * ROW_H + 60 + 60 + len(UNITS) * ROW_H + 40
    board = Image.new('RGB', (W, H), (16, 14, 18))
    dark = (16, 14, 18)
    light = (236, 232, 224)
    y = 16
    y = draw_section(board, y, dark, (240, 230, 215), '深底（ground 观感）· 共享火元素图集 12 件 v2 手绘切件', data)
    y2 = draw_section(board, y + 16, light, (30, 28, 26), '浅底（看毛边 / 透明边是否干净）', data)

    os.makedirs(os.path.dirname(os.path.abspath(args.out)), exist_ok=True)
    board.save(args.out)
    print('units board ->', args.out, board.size)


if __name__ == '__main__':
    main()