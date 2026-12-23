#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""小尺寸自检拼图：从 fx/<suffix>/frames/f*.ppm 均匀取样拼一张（默认 5 列 × 3 行，scale 1），方便看图。
用法: view35.py <suffix> [cols rows scale]  → /tmp/view_<suffix>.png"""
import glob
import os
import sys

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))


def main():
    sfx = sys.argv[1]
    cols = int(sys.argv[2]) if len(sys.argv) > 2 else 5
    rows = int(sys.argv[3]) if len(sys.argv) > 3 else 3
    scale = int(sys.argv[4]) if len(sys.argv) > 4 else 1
    files = sorted(glob.glob(os.path.join(HERE, "fx", sfx, "frames", "f*.ppm")))
    n = len(files)
    if not n:
        print("no frames"); sys.exit(2)
    total = cols * rows
    picks = [min(n - 1, round(k * (n - 1) / float(total - 1))) for k in range(total)]
    ims = [Image.open(files[i]).convert("RGB") for i in picks]
    W, H = ims[0].size
    cw, ch = W * scale, H * scale
    lab = 14
    sheet = Image.new("RGB", (cols * cw, rows * (ch + lab)), (8, 8, 10))
    d = ImageDraw.Draw(sheet)
    for k, im in enumerate(ims):
        r, c = divmod(k, cols)
        if scale != 1:
            im = im.resize((cw, ch), Image.Resampling.NEAREST)
        sheet.paste(im, (c * cw, r * (ch + lab) + lab))
        d.text((c * cw + 3, r * (ch + lab) + 1), "f%d %.2fs" % (picks[k], picks[k] / 30.0), fill=(150, 230, 120))
    out = "/tmp/view_%s.png" % sfx
    sheet.save(out)
    print(out, sheet.size)


if __name__ == "__main__":
    main()