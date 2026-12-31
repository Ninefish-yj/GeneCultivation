#!/usr/bin/env python3
# -*- coding: utf-8 -*-
# 雷系样板纹章图标生成器（sprite_282..290，9 枚）：
# 512×512 RGBA-8 透明底 PNG，非隔行；全图 RGB 恒为雷系单色 #4256C4（冷靛蓝紫），
# 透明底、无渐变无高光；笔画为程序化折线/多边形母题（闪电链/电弧/雷柱/雷云/雷脉/踏痕/王冠），
# 口径与 tools/ability_icon_src/water_sigils.py 对齐（透明边距 ≥8px，覆盖率 0.025~0.45）。
import os
import numpy as np
from PIL import Image, ImageDraw

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT_DIR = os.path.join(ROOT, "GameResources", "ui", "ability_icons")
SIZE = 512
COLOR = (66, 86, 196)  # #4256C4

# (sprite id, 纹样键)
SPECS = [
    ("sprite_282", "bolt"),
    ("sprite_283", "bolt_drop"),
    ("sprite_284", "chain"),
    ("sprite_285", "knot"),
    ("sprite_286", "cloud"),
    ("sprite_287", "vein"),
    ("sprite_288", "dash"),
    ("sprite_289", "pillar"),
    ("sprite_290", "crown"),
]


def new_mask():
    return Image.new("L", (SIZE, SIZE), 0)


def thick_line(d, pts, w, fill=255):
    d.line(pts, fill=fill, width=w, joint="curve")
    r = w / 2.0
    for x, y in (pts[0], pts[-1]):
        d.ellipse([x - r, y - r, x + r, y + r], fill=fill)


def bolt_polygon(cx, top, h, w, skew, fill=255):
    """标准闪电多边形：上尖 → 中折 → 下尖。返回多边形坐标。"""
    return [
        (cx + w * 0.15, top),
        (cx - w * 0.35, top + h * 0.45),
        (cx + w * 0.05, top + h * 0.45),
        (cx - w * skew, top + h),
        (cx + w * 0.45, top + h * 0.55),
        (cx + w * 0.10, top + h * 0.55),
        (cx + w * 0.30, top),
    ]


def draw_bolt(m, big=True):
    d = ImageDraw.Draw(m)
    d.polygon(bolt_polygon(256, 96, 300, 120, 0.5), fill=255)


def draw_bolt_drop(m):
    d = ImageDraw.Draw(m)
    d.polygon(bolt_polygon(256, 80, 260, 110, 0.5), fill=255)
    # 落点星芒
    cy = 396
    for r in (34, 20):
        d.ellipse([256 - r, cy - r, 256 + r, cy + r], outline=255, width=10)
    thick_line(d, [(180, cy), (332, cy)], 12)
    thick_line(d, [(256, 330), (256, 462)], 12)


def draw_chain(m):
    d = ImageDraw.Draw(m)
    # 三段串联折线：上 → 中 → 下，逐段错开
    thick_line(d, [(180, 110), (300, 210), (170, 300), (300, 400)], 26)
    for x, y in ((180, 110), (300, 210), (170, 300), (300, 400)):
        d.ellipse([x - 16, y - 16, x + 16, y + 16], fill=255)
    d.polygon(bolt_polygon(256, 60, 150, 80, 0.5), fill=255)


def draw_knot(m):
    d = ImageDraw.Draw(m)
    # 环扣 + 尾部闪电
    d.ellipse([176, 130, 336, 290], outline=255, width=26)
    thick_line(d, [(256, 290), (256, 420)], 24)
    d.polygon(bolt_polygon(256, 300, 150, 90, 0.5), fill=255)


def draw_cloud(m):
    d = ImageDraw.Draw(m)
    # 云盖：三圆叠成的横云
    for cx, r in ((180, 56), (256, 70), (332, 56)):
        d.ellipse([cx - r, 150 - r, cx + r, 150 + r], fill=255)
    d.rectangle([150, 150, 362, 196], fill=255)
    d.polygon(bolt_polygon(256, 210, 220, 100, 0.5), fill=255)


def draw_vein(m):
    d = ImageDraw.Draw(m)
    d.ellipse([160, 130, 352, 322], outline=255, width=24)
    thick_line(d, [(256, 110), (256, 342)], 20)
    thick_line(d, [(196, 196), (316, 256)], 16)
    thick_line(d, [(316, 196), (196, 256)], 16)
    d.ellipse([232, 208, 280, 256], fill=255)


def draw_dash(m):
    d = ImageDraw.Draw(m)
    thick_line(d, [(120, 300), (392, 180)], 26)
    d.polygon(bolt_polygon(300, 120, 150, 80, 0.5), fill=255)
    thick_line(d, [(150, 356), (240, 316)], 14)
    thick_line(d, [(100, 392), (180, 356)], 14)


def draw_pillar(m):
    d = ImageDraw.Draw(m)
    d.rectangle([220, 90, 292, 420], fill=255)
    for y in (150, 240, 330):
        d.rectangle([176, y - 18, 336, y + 18], fill=255)
    d.polygon(bolt_polygon(256, 60, 120, 90, 0.5), fill=255)


def draw_crown(m):
    d = ImageDraw.Draw(m)
    # 王冠三尖 + 中央雷柱
    d.polygon([(150, 320), (150, 210), (220, 270), (256, 180), (292, 270), (362, 210), (362, 320)], fill=255)
    d.rectangle([150, 320, 362, 356], fill=255)
    d.polygon(bolt_polygon(256, 70, 150, 80, 0.5), fill=255)
    for x in (150, 256, 362):
        d.ellipse([x - 14, 176 if x != 256 else 56, x + 14, 204 if x != 256 else 84], fill=255)


DRAW = {
    "bolt": draw_bolt, "bolt_drop": draw_bolt_drop, "chain": draw_chain, "knot": draw_knot,
    "cloud": draw_cloud, "vein": draw_vein, "dash": draw_dash, "pillar": draw_pillar, "crown": draw_crown,
}


def render(mask_key):
    m = new_mask()
    DRAW[mask_key](m)
    arr = np.asarray(m).astype(np.uint8)
    rgba = np.zeros((SIZE, SIZE, 4), dtype=np.uint8)
    rgba[..., 0] = COLOR[0]
    rgba[..., 1] = COLOR[1]
    rgba[..., 2] = COLOR[2]
    rgba[..., 3] = arr
    return Image.fromarray(rgba, "RGBA")


def main():
    os.makedirs(OUT_DIR, exist_ok=True)
    for sprite, key in SPECS:
        im = render(key)
        path = os.path.join(OUT_DIR, sprite + ".png")
        im.save(path, optimize=True, interlace=0)
        print(sprite, key, "->", os.path.relpath(path, ROOT))


if __name__ == "__main__":
    main()
