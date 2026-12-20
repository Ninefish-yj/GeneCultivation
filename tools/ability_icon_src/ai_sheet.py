#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把若干 512×512 超能图标拼成深色底审阅拼版（纯开发工具，不参与构建/打包）。

用法：python3 tools/ability_icon_src/ai_sheet.py OUT.png <id> [<id> ...] [--cell 300] [--cols 5]
id 可为 sprite_001 或 001；默认读取 GameResources/ui/ability_icons/<id>.png。
"""
import os
import sys

from PIL import Image, ImageDraw

BG = (18, 18, 22)
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))


def norm_id(x):
    x = x.strip()
    if x.startswith("sprite_"):
        return x
    return "sprite_%03d" % int(x)


def main(argv):
    if len(argv) < 2:
        print(__doc__)
        return 1
    out = argv[0]
    cell, cols = 300, 5
    ids = []
    i = 1
    while i < len(argv):
        if argv[i] == "--cell":
            cell = int(argv[i + 1]); i += 2
        elif argv[i] == "--cols":
            cols = int(argv[i + 1]); i += 2
        else:
            ids.append(norm_id(argv[i])); i += 1
    rows = (len(ids) + cols - 1) // cols
    sheet = Image.new("RGB", (cols * cell, rows * cell), BG)
    dr = ImageDraw.Draw(sheet)
    pad = max(6, cell // 24)
    for k, iid in enumerate(ids):
        p = os.path.join(ROOT, "GameResources", "ui", "ability_icons", iid + ".png")
        try:
            im = Image.open(p).convert("RGBA").resize((cell - 2 * pad, cell - 2 * pad), Image.LANCZOS)
        except Exception as e:  # noqa
            dr.text(((k % cols) * cell + pad, (k // cols) * cell + pad), "MISSING " + iid, fill=(255, 0, 0))
            continue
        x, y = (k % cols) * cell + pad, (k // cols) * cell + pad
        sheet.paste(im, (x, y), im)
        dr.text((x + 2, y + 2), iid.replace("sprite_", ""), fill=(150, 150, 150))
    os.makedirs(os.path.dirname(os.path.abspath(out)), exist_ok=True)
    sheet.save(out)
    print("[sheet] %s  (%d ids, %dx%d)" % (out, len(ids), sheet.size[0], sheet.size[1]))
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))