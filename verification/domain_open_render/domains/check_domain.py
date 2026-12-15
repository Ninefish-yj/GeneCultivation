#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""单域渲染 + 自检：python3 check_domain.py <n>

渲一整段「开—驻—收」，写出仓库 GIF，并把抽帧与指标落到 domains/preview/。
指标一律按实测像素算，不猜。
"""
import os
import sys
import json
import math
import importlib.util
from importlib.machinery import SourceFileLoader

from PIL import Image, ImageChops

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
PREV = os.path.join(HERE, "preview")

SCRIPTS = [os.path.join(ROOT, "domain_open_demo.py")]
_mod = None
for _p in SCRIPTS:
    if os.path.exists(_p):
        _loader = SourceFileLoader("dod_mod", _p)
        _spec = importlib.util.spec_from_loader("dod_mod", _loader)
        _mod = importlib.util.module_from_spec(_spec)
        _loader.exec_module(_mod)
        break
if _mod is None:
    sys.exit("找不到 domain_open_demo.py")


def ink_mask(im, thr=40):
    g = im.convert("RGB")
    r, gg, b = g.split()
    m = ImageChops.lighter(ImageChops.lighter(r, gg), b)
    return m.point(lambda v: 255 if v > thr else 0)


def ratio(im, thr=40):
    m = ink_mask(im, thr)
    hist = m.histogram()
    on = hist[255] if len(hist) > 255 else 0
    return on / float(im.width * im.height)


def mean_lum(im):
    g = im.convert("L")
    hist = g.histogram()
    tot = sum(i * c for i, c in enumerate(hist))
    return tot / float(im.width * im.height)


def blue_ratio(im):
    r, g, b = im.convert("RGB").split()
    import numpy as np
    ra, ga, ba = (np.asarray(x, dtype=np.int16) for x in (r, g, b))
    mask = (ba > ra + 12) & (ba > 40)
    return float(mask.mean())


def white_clip(im):
    import numpy as np
    a = np.asarray(im.convert("RGB"), dtype=np.uint8)
    m = (a[:, :, 0] >= 250) & (a[:, :, 1] >= 250) & (a[:, :, 2] >= 250)
    return float(m.mean())


def sig(im, size=48):
    import numpy as np
    g = im.convert("L").resize((size, size), Image.BILINEAR)
    v = np.asarray(g, dtype=np.float32).ravel()
    v -= v.mean()
    n = float((v * v).sum()) ** 0.5
    return v / n if n > 1e-6 else v


def main():
    if len(sys.argv) < 2:
        sys.exit("用法: python3 check_domain.py <域序号 1-9>")
    idx = int(sys.argv[1])
    dom = [d for d in _mod.DOMAINS if d[0] == idx]
    if not dom:
        sys.exit("没有这个域: %d" % idx)
    dom = dom[0]
    os.makedirs(PREV, exist_ok=True)

    keep = (0, 8, 16, 22, 34, 60, 88, 118, 133)
    frames, keeps = _mod.render(dom, keep_frames=keep)

    out_gif = os.path.join(_mod.OUT_DIR, "open_%d_%s.gif" % (dom[0], dom[1]))
    frames[0].save(out_gif, save_all=True, append_images=frames[1:],
                   duration=int(1000 / _mod.FPS), loop=0, optimize=True)

    # 抽帧落盘
    shots = []
    for k in keep:
        p = os.path.join(PREV, "dom_%d_f%03d.png" % (idx, k))
        frames[k].save(p)
        shots.append(p)

    # 拼板（横排，半尺寸）
    half = [Image.open(p).resize((260, 260), Image.LANCZOS) for p in shots[:8]]
    sheet = Image.new("RGB", (260 * len(half), 260), (0, 0, 0))
    for i, im in enumerate(half):
        sheet.paste(im, (260 * i, 0))
    sheet.save(os.path.join(PREV, "dom_%d_sheet.png" % idx))

    fps = float(_mod.FPS)
    phases = {
        "open_0.00-0.55": (0.0, 0.55),
        "build_0.55-2.20": (0.55, 2.20),
        "hold_2.20-4.40": (2.20, 4.40),
        "close_4.40-5.60": (4.40, 5.60),
    }
    phase_lum = {}
    phase_ink = {}
    for name, (t0, t1) in phases.items():
        fr = [f for f in range(len(frames)) if t0 <= f / fps < t1]
        if not fr:
            continue
        phase_lum[name] = round(sum(mean_lum(frames[f]) for f in fr) / len(fr), 2)
        phase_ink[name] = round(sum(ratio(frames[f]) for f in fr) / len(fr), 5)

    # 空帧：墨量 < 0.2%
    empty = [f for f in range(len(frames)) if ratio(frames[f]) < 0.002]

    # 字区墨量（箴言所在的中上区）
    box = (120, 20, 400, 240)
    rune_ink = [ratio(frames[f].crop(box)) for f in range(len(frames))]
    rune_peak = round(max(rune_ink), 4)
    rune_peak_frame = int(max(range(len(rune_ink)), key=lambda i: rune_ink[i]))

    # 抽帧两两相似度（只比不同阶段，不比同阶段的相邻帧）
    cmp_keep = (22, 34, 60, 88, 118)
    sigs = [sig(Image.open(p)) for k, p in zip(keep, shots) if k in cmp_keep]
    import numpy as np
    worst = 0.0
    worst_pair = None
    for i in range(len(sigs)):
        for j in range(i + 1, len(sigs)):
            s = float(abs((sigs[i] * sigs[j]).sum()))
            if s > worst:
                worst, worst_pair = s, (cmp_keep[i], cmp_keep[j])

    # 蓝像素（火系禁蓝）与过曝（纯白像素占比）
    blues = [blue_ratio(frames[f]) for f in range(0, len(frames), 8)]
    whites = [white_clip(frames[f]) for f in range(0, len(frames), 8)]

    glyphs = list(dom[2]) + list(dom[3]) + list(dom[4])
    missing = [c for c in glyphs if not os.path.exists(os.path.join(_mod.GLYPH_DIR, c + ".png"))]

    rep = {
        "domain": "%d %s" % (dom[0], dom[1]),
        "gif": out_gif,
        "frames": len(frames),
        "size": "%dx%d" % (frames[0].width, frames[0].height),
        "missing_glyphs": missing,
        "empty_frames": empty,
        "phase_lum": phase_lum,
        "phase_ink": phase_ink,
        "rune_region_peak_ink": rune_peak,
        "rune_region_peak_frame": rune_peak_frame,
        "sample_pair_max_similarity": round(worst, 3),
        "sample_pair_worst": worst_pair,
        "blue_max_ratio": round(max(blues), 6),
        "white_clip_max": round(max(whites), 6),
        "profile": {k: v for k, v in _mod.P.items() if k not in ("pal",)},
        "sheet": os.path.join(PREV, "dom_%d_sheet.png" % idx),
        "shots": shots,
    }
    out_json = os.path.join(PREV, "dom_%d_metrics.json" % idx)
    with open(out_json, "w", encoding="utf-8") as f:
        json.dump(rep, f, ensure_ascii=False, indent=2)
    print(json.dumps(rep, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()