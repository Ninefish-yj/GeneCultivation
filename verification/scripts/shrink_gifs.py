#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把 gifs/ 下的 2x 全帧 GIF 压成适合内联预览的小 GIF：
大画布用 1x、小画布保留 2x；帧数上限 90（等距抽帧）；调色板量化到 32 色。
输出 gifs_small/<id>.gif
"""
import os, glob
from PIL import Image, ImageSequence

W = '/home/user/pxwork/mae'
SRC = os.path.join(W, 'gifs')
DST = os.path.join(W, 'gifs_small')
os.makedirs(DST, exist_ok=True)
MAXF = 90

def shrink(path, out):
    im = Image.open(path)
    frames = [f.convert('RGB') for f in ImageSequence.Iterator(im)]
    if not frames:
        return 0
    w, h = frames[0].size
    big = (w * h) >= 90000
    scale = 1 if big else 2
    tw, th = max(1, w // 2 * scale), max(1, h // 2 * scale)
    n = len(frames)
    stride = max(1, (n + MAXF - 1) // MAXF)
    keep = frames[::stride]
    small = [f.resize((tw, th), Image.NEAREST).quantize(colors=32, method=Image.FASTOCTREE) for f in keep]
    small[0].save(out, save_all=True, append_images=small[1:], duration=33 * stride, loop=0, optimize=True)
    return len(keep)

tot = 0
for p in sorted(glob.glob(os.path.join(SRC, '*.gif'))):
    nid = os.path.basename(p)
    sz = shrink(p, os.path.join(DST, nid))
    tot += 1
print('gifs', tot)
print('total MiB', round(sum(os.path.getsize(f) for f in glob.glob(os.path.join(DST, '*.gif'))) / 1048576, 2))
