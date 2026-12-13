#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""compare_upstream.py 的同口径快速实现（numpy 加速，结果与它逐位对齐）。

口径（与 compare_upstream.py 完全一致）：
- 上游 GIF 若不是 3x，先最近邻放大到 3x，再每 3 像素取样降回 1x；
- 我方第 i 帧按比例映射到上游中心帧 center = round(i*(n_up-1)/(n_me-1))，在 ±2 帧窗口内取最小平均绝对差；
- mae = 通道平均绝对差 / 255 * 100；
- median 取排序后 [n//2]，p90 取 [int(n*0.9)-1]，max 取末位。
用法: compare_fast.py <anim.gif> <ppm目录> [--window 2]
"""
import sys, os, glob
import numpy as np
from PIL import Image, ImageSequence


def load_ppm(path):
    data = open(path, 'rb').read()
    parts, idx = [], 0
    while len(parts) < 4:
        while data[idx:idx + 1].isspace():
            idx += 1
        if data[idx:idx + 1] == b'#':
            while data[idx:idx + 1] not in (b'\n', b''):
                idx += 1
            continue
        s = idx
        while not data[idx:idx + 1].isspace():
            idx += 1
        parts.append(data[s:idx])
    idx += 1
    w, h = int(parts[1]), int(parts[2])
    return w, h, np.frombuffer(data[idx:idx + w * h * 3], dtype=np.uint8).reshape(h, w, 3)


def load_up(gif, w, h):
    im = Image.open(gif)
    out = []
    for f in ImageSequence.Iterator(im):
        rgb = f.convert('RGB')
        if rgb.size != (w * 3, h * 3):
            rgb = rgb.resize((w * 3, h * 3), Image.NEAREST)
        out.append(np.asarray(rgb, dtype=np.uint8)[::3, ::3, :])
    return out


def main():
    gif, d = sys.argv[1], sys.argv[2]
    window = int(sys.argv[sys.argv.index('--window') + 1]) if '--window' in sys.argv else 2
    files = sorted(glob.glob(os.path.join(d, 'f*.ppm')))
    if not files:
        print('no frames in', d)
        return 1
    w, h, first = load_ppm(files[0])
    me = [first] + [load_ppm(f)[2] for f in files[1:]]
    up = load_up(gif, w, h)
    if not up:
        print('no frames in', gif)
        return 1
    n_up, n_me = len(up), len(me)
    ups = np.stack([u.astype(np.int16) for u in up])
    scores = []
    for i in range(n_me):
        center = int(round(i * (n_up - 1) / max(1, n_me - 1))) if n_me > 1 else 0
        lo, hi = max(0, center - window), min(n_up, center + window + 1)
        diffs = np.abs(ups[lo:hi] - me[i].astype(np.int16)).mean(axis=(1, 2, 3)) / 255.0 * 100.0
        scores.append(float(diffs.min()))
    s = sorted(scores)
    p90 = s[int(len(s) * 0.9) - 1] if len(s) > 1 else s[0]
    print("frames: up=%d me=%d  size=%dx%d" % (n_up, n_me, w, h))
    print("mae avg=%.2f  median=%.2f  p90=%.2f  max=%.2f" % (
        sum(scores) / len(scores), s[len(s) // 2], p90, s[-1]))
    return 0


if __name__ == '__main__':
    sys.exit(main())
