#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""AI 生图原始输出 → 游戏内 512×512 RGBA 图标（纯开发工具，不参与构建/打包）。

image_gen(transparent=true, 1024×1024) 产出 1536×1536 RGBA 原图，流程：
  1) clean：去掉生成噪声小碎点（相对面积很小的低 alpha 连通块；保留真实火星/小焰片）
  2) crop：按 alpha 包围盒裁切
  3) fit：等比缩到 512×512（四周 ≥ MARGIN px 透明边距），预乘 alpha 的 LANCZOS 缩放避免黑边
  4) 落盘 GameResources/ui/ability_icons/<id>.png

用法：
  python3 tools/ability_icon_src/icon_post.py RAW.png OUT.png [--size 512] [--margin 28]
  python3 tools/ability_icon_src/icon_post.py --batch mapping.txt   # 每行 "id RAW.png"
"""
import os
import sys

import numpy as np
from PIL import Image
from scipy import ndimage

OUT_SIZE = 512
MARGIN = 28


def clean_rgba(im, ref_size=1536, tiny_px=400, alpha_floor=4):
    """去掉噪声小碎点；保留面积足够或峰值不透明度高的真实部件。"""
    arr = np.asarray(im.convert("RGBA")).copy()
    h, w = arr.shape[:2]
    al = arr[..., 3].astype(np.float32) / 255.0
    m = al > 0.02
    lab, n = ndimage.label(m)
    if n > 0:
        sizes = ndimage.sum(m, lab, range(1, n + 1))
        peaks = ndimage.maximum(al, lab, range(1, n + 1))
        thr = max(24.0, tiny_px * (h * w) / float(ref_size * ref_size))
        keep = np.zeros(n + 1, dtype=bool)
        for i in range(1, n + 1):
            s, p = float(sizes[i - 1]), float(peaks[i - 1])
            keep[i] = (s >= thr) or (p >= 0.55 and s >= thr * 0.15)
        arr[..., 3] = np.where(keep[lab], arr[..., 3], 0)
    arr[..., 3] = np.where(arr[..., 3] < alpha_floor, 0, arr[..., 3])
    return Image.fromarray(arr, "RGBA")


def normalize(im, size=OUT_SIZE, margin=MARGIN):
    """裁切 alpha 包围盒 → 等比缩放铺进 size×size（四周 ≥ margin 透明边距），预乘 alpha 重采样。"""
    a = np.asarray(im.convert("RGBA")).astype(np.float32) / 255.0
    al = a[..., 3]
    ys, xs = np.nonzero(al > 0.03)
    if len(ys) == 0:
        raise ValueError("empty alpha")
    x0, x1, y0, y1 = int(xs.min()), int(xs.max()) + 1, int(ys.min()), int(ys.max()) + 1
    crop = a[y0:y1, x0:x1]
    h, w = crop.shape[:2]
    avail = size - 2 * margin
    s = min(avail / float(w), avail / float(h))
    nw, nh = max(1, int(round(w * s))), max(1, int(round(h * s)))
    premul = crop[..., :3] * crop[..., 3:4]

    def rs(ch):
        return np.asarray(Image.fromarray(ch.astype(np.float32), mode="F").resize((nw, nh), Image.LANCZOS))

    ar = np.clip(rs(crop[..., 3]), 0.0, 1.0)
    out = np.zeros((size, size, 4), dtype=np.float32)
    ox, oy = (size - nw) // 2, (size - nh) // 2
    for k in range(3):
        c = np.where(ar > 1e-4, rs(premul[..., k]) / np.maximum(ar, 1e-4), 0.0)
        out[oy:oy + nh, ox:ox + nw, k] = np.clip(c, 0.0, 1.0)
    out[oy:oy + nh, ox:ox + nw, 3] = ar
    out[..., 3] = np.where(out[..., 3] < 4.0 / 255.0, 0.0, out[..., 3])
    return Image.fromarray(np.clip(out * 255.0 + 0.5, 0, 255).astype(np.uint8), "RGBA")


def process(raw_path, out_path, size=OUT_SIZE, margin=MARGIN):
    im = Image.open(raw_path)
    im = clean_rgba(im)
    out = normalize(im, size, margin)
    os.makedirs(os.path.dirname(os.path.abspath(out_path)), exist_ok=True)
    out.save(out_path, optimize=True)
    return out


def main(argv):
    if len(argv) >= 2 and argv[0] == "--batch":
        root = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
        for ln in open(argv[1], encoding="utf-8"):
            ln = ln.strip()
            if not ln or ln.startswith("#"):
                continue
            iid, raw = ln.split(None, 1)
            out = os.path.join(root, "GameResources", "ui", "ability_icons", iid + ".png")
            process(raw, out)
            print("[ OK ] %s ← %s" % (iid, raw))
        return 0
    if len(argv) < 2:
        print(__doc__)
        return 1
    raw, out = argv[0], argv[1]
    size = OUT_SIZE
    margin = MARGIN
    for i in range(2, len(argv) - 1):
        if argv[i] == "--size":
            size = int(argv[i + 1])
        elif argv[i] == "--margin":
            margin = int(argv[i + 1])
    process(raw, out, size, margin)
    print("[ OK ] %s ← %s" % (out, raw))
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))