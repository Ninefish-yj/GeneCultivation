#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""读取 inscription_table.json，把配古语(phrase)的条目渲染成对照表预览图。"""
import json
import os
from PIL import Image, ImageFont, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
RUNE_FONT = os.path.join(ROOT, "preview", "fonts", "NotoSansRunic-Regular.ttf")
CJK = "/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc"

BG = (22, 22, 26); FG = (232, 232, 236); DIM = (150, 150, 158)
GOLD = (190, 160, 106); OE = (196, 214, 232)

data = json.load(open(os.path.join(HERE, "inscription_table.json"), encoding="utf-8"))
rows = [e for e in data["entries"] if e["oeLevel"] == "phrase"]
# 按编号均匀抽样，避免整张图过长；保证各系均有代表
MAX_ROWS = 60
step = max(1, len(rows) // MAX_ROWS)
rows = rows[::step][:MAX_ROWS]

f_num = ImageFont.truetype(CJK, 22)
f_zh = ImageFont.truetype(CJK, 25)
f_oe = ImageFont.truetype(CJK, 22)
f_rune = ImageFont.truetype(RUNE_FONT, 38)
f_gloss = ImageFont.truetype(CJK, 18)

W, ROW = 1800, 118
img = Image.new("RGB", (W, ROW * len(rows) + 30), BG)
d = ImageDraw.Draw(img)
y = 18
for e in rows:
    d.text((40, y + 6), f"{e['num']} {e['name']}", font=f_num, fill=DIM)
    d.text((40, y + 42), e["inscriptionZh"], font=f_zh, fill=FG)
    d.text((760, y + 8), e["oe"], font=f_oe, fill=OE)
    d.text((760, y + 46), e["runes"], font=f_rune, fill=GOLD)
    d.text((40, y + 84), e["gloss"], font=f_gloss, fill=DIM)
    y += ROW

out = os.path.join(HERE, "table-preview.png")
img.save(out)
print("saved", out, img.size, "rows", len(rows))
