#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""AI 生图原始输出 → 游戏内 512×512 单色深红纹样图标（纯开发工具，不参与构建/打包）。

口径：超能图标 = 单色平涂火焰纹样/纹章印记（tribal flame sigil），不是插画。
image_gen(transparent=true, 1024×1024) 产出 1536×1536 RGBA 原图，流程：
  1) clean：按 alpha 去掉生成噪声小碎点（保留真实的小火点/火珠）
  2) crop：按 alpha 包围盒裁切
  3) fit：alpha 用预乘/浮点 LANCZOS 等比缩到 512×512 内（四周 ≥ MARGIN px 透明边距），居中
  4) mono：整枚强制填回唯一平涂深红 FILL（默认 #9B1C16），只保留 alpha 作为形状与抗锯齿，
     彻底去掉任何渐变/高光/多色（即使模型偷画了亮部也压平为同一深红）
  5) 落盘 GameResources/ui/ability_icons/<id>.png

用法：
  python3 tools/ability_icon_src/sigil_post.py RAW.png OUT.png [--size 512] [--margin 28] [--fill 9B1C16]
  python3 tools/ability_icon_src/sigil_post.py --batch mapping.txt   # 每行 "id RAW.png"
"""
import os
import sys

import numpy as np
from PIL import Image
from scipy import ndimage

OUT_SIZE = 512
MARGIN = 28
FILL_HEX = "9B1C16"  # 平涂深红主色（#7A1410~#9B1C16 档）
ALPHA_FLOOR = 4


def _fill_rgb(hex_str):
    h = hex_str.lstrip("#")
    return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16))


def clean_alpha(im, ref_size=1536, tiny_px=400):
    """按 alpha 去掉噪声小碎点；保留面积足够的真实部件（火珠/小舌/小火星）。"""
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
    arr[..., 3] = np.where(arr[..., 3] < ALPHA_FLOOR, 0, arr[..., 3])
    return Image.fromarray(arr, "RGBA")


def normalize_sigil(im, size=OUT_SIZE, margin=MARGIN, fill=FILL_HEX):
    """裁 alpha 包围盒 → 等比缩进 size×size（四周 ≥ margin 透明边距、居中）→ 强制单色平涂。"""
    a = np.asarray(im.convert("RGBA")).astype(np.float32) / 255.0
    al = a[..., 3]
    ys, xs = np.nonzero(al > 0.03)
    if len(ys) == 0:
        raise ValueError("empty alpha")
    x0, x1, y0, y1 = int(xs.min()), int(xs.max()) + 1, int(ys.min()), int(ys.max()) + 1
    crop = al[y0:y1, x0:x1]
    h, w = crop.shape
    avail = size - 2 * margin
    s = min(avail / float(w), avail / float(h))
    nw, nh = max(1, int(round(w * s))), max(1, int(round(h * s)))
    ar = np.asarray(Image.fromarray(crop.astype(np.float32), mode="F").resize((nw, nh), Image.LANCZOS))
    ar = np.clip(ar, 0.0, 1.0)
    ar[ar < 4.0 / 255.0] = 0.0
    out = np.zeros((size, size, 4), dtype=np.float32)
    ox, oy = (size - nw) // 2, (size - nh) // 2
    rgb = _fill_rgb(fill)
    # 单色平涂：RGB 全图唯一填充色（含透明区），alpha 仅承载形状；对极小 alpha 也写信封值，保证 PNG 解码后 RGB 恒定
    out[..., 0], out[..., 1], out[..., 2] = rgb[0] / 255.0, rgb[1] / 255.0, rgb[2] / 255.0
    out[oy:oy + nh, ox:ox + nw, 3] = ar
    return Image.fromarray(np.clip(out * 255.0 + 0.5, 0, 255).astype(np.uint8), "RGBA")


def process(raw_path, out_path, size=OUT_SIZE, margin=MARGIN, fill=FILL_HEX):
    im = Image.open(raw_path)
    im = clean_alpha(im)
    out = normalize_sigil(im, size, margin, fill)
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
    size, margin, fill = OUT_SIZE, MARGIN, FILL_HEX
    i = 2
    while i < len(argv) - 1:
        if argv[i] == "--size":
            size = int(argv[i + 1]); i += 2
        elif argv[i] == "--margin":
            margin = int(argv[i + 1]); i += 2
        elif argv[i] == "--fill":
            fill = argv[i + 1]; i += 2
        else:
            i += 1
    process(raw, out, size, margin, fill)
    print("[ OK ] %s ← %s" % (out, raw))
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))