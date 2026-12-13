#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""定性诊断：把某条特效的上游 GIF 与我方帧逐像素比对，判断差异落在哪一层。

用法: diag_np.py <anim.gif> <ppm目录> [帧号|mid]
输出:
  - 每帧 avg 差；选定帧的通道差 |dR| |dG| |dB|
  - 差异像素 bbox 与 8x8 区块热图
  - 双向"缺失内容"统计：上游有内容而我方是底色 / 我方有内容而上游是底色
  - 差异像素里最主要的颜色对
"""
import sys, os, glob
import numpy as np
from PIL import Image, ImageSequence
from collections import Counter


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
    return np.frombuffer(data[idx:idx + w * h * 3], dtype=np.uint8).reshape(h, w, 3)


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
    pick = sys.argv[3] if len(sys.argv) > 3 else 'mid'
    files = sorted(glob.glob(os.path.join(d, 'f*.ppm')))
    me = [load_ppm(f) for f in files]
    h, w, _ = me[0].shape
    up = load_up(gif, w, h)
    n_up, n_me = len(up), len(me)
    ups = np.stack([u.astype(np.int16) for u in up])
    mes = [m.astype(np.int16) for m in me]
    per = []
    for i in range(n_me):
        c = int(round(i * (n_up - 1) / max(1, n_me - 1))) if n_me > 1 else 0
        lo, hi = max(0, c - 2), min(n_up, c + 3)
        diffs = np.abs(ups[lo:hi] - mes[i]).mean(axis=(1, 2, 3)) / 255 * 100
        k = int(np.argmin(diffs))
        per.append((lo + k, float(diffs[k])))
    print(f"frames me={n_me} up={n_up} size={w}x{h}  framewise avg={np.mean([p[1] for p in per]):.2f}")

    i = n_me // 2 if pick == 'mid' else int(pick)
    j = per[i][0]
    A, B = mes[i], ups[j]
    dz = np.abs(A - B)
    print(f"frame me={i} up={j}  |dR|={dz[:,:,0].mean():.1f} |dG|={dz[:,:,1].mean():.1f} |dB|={dz[:,:,2].mean():.1f}")
    tot = w * h
    mask = dz.sum(axis=2) > 24
    print(f"diffpx={mask.sum()} ({mask.sum()/tot*100:.1f}%)")
    if mask.any():
        ys, xs = np.nonzero(mask)
        print(f"bbox x[{xs.min()},{xs.max()}] y[{ys.min()},{ys.max()}]  centroid=({xs.mean():.1f},{ys.mean():.1f})")
        bgm = tuple(me[0][0, 0]); bgu = tuple(up[0][0, 0])
        Aflat = A.reshape(-1, 3); Bflat = B.reshape(-1, 3)
        mflat = mask.reshape(-1)
        mine_bg = np.all(Aflat == np.array(bgm), axis=1)
        up_bg = np.all(Bflat == np.array(bgu), axis=1)
        only_up = int(np.sum(mflat & mine_bg & ~up_bg))
        only_me = int(np.sum(mflat & ~mine_bg & up_bg))
        both = int(np.sum(mflat & ~mine_bg & ~up_bg))
        print(f"差异构成: 上游有/我方无={only_up}  我方有/上游无={only_me}  双方都有但颜色不同={both}")
        cnt = Counter((tuple(Aflat[k]), tuple(Bflat[k])) for k in np.nonzero(mflat)[0])
        for (a, b), c in cnt.most_common(6):
            print(f"   mine{a} up{b} x{c}")
        print("heat(8x8 差异像素数):")
        gh, gw = 8, 8
        for gy in range(gh):
            row = []
            for gx in range(gw):
                x0, x1 = gx * w // gw, (gx + 1) * w // gw
                y0, y1 = gy * h // gh, (gy + 1) * h // gh
                row.append(int(mask[y0:y1, x0:x1].sum()))
            print("   ", " ".join(f"{v:4d}" for v in row))
    cm = int(np.sum(~np.all(A == np.array(tuple(me[0][0, 0])), axis=2)))
    cu = int(np.sum(~np.all(B == np.array(tuple(up[0][0, 0])), axis=2)))
    print(f"content: mine={cm}({cm/tot*100:.1f}%) up={cu}({cu/tot*100:.1f}%)")


if __name__ == '__main__':
    main()
