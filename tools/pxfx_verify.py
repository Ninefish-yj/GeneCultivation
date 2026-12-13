#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""PixelFx 移植验收：把「我方渲染帧」与「上游 pixelfx 出帧」逐帧比对。

上游出帧（RGBA、透明底）由参差工具生成：
    node tools/render.mjs <class>/<id> --sheet --no-actor --out <up_dir>
产物：<up_dir>/<id>/<id>.png + <id>.json（sprite sheet，1x）。

我方出帧由 tools/pxfx-render 生成：<our_dir>/f%04d.ppm（已合成底色）。

用法：
    python3 tools/pxfx_verify.py --id ice-crystal --up /tmp/up --our /tmp/out --bg 12100f

输出：末行打印 JSON（mean_abs_diff 等），并写出对照拼图 <our_dir>/../<id>-compare.png。
"""
import argparse
import json
import os
import sys

import numpy as np
from PIL import Image

BG_PRESETS = {
    "ground": (18, 16, 15),
    "black": (0, 0, 0),
    "white": (255, 255, 255),
    "dark": (21, 19, 29),
}


def parse_bg(s):
    if s.lower() in BG_PRESETS:
        return BG_PRESETS[s.lower()]
    s = s.lstrip("#")
    return (int(s[0:2], 16), int(s[2:4], 16), int(s[4:6], 16))


def load_upstream(up_dir, fx_id):
    """返回 [H*W*3 float] 列表，已按底色合成。"""
    short = fx_id.split("/")[-1]
    cands = [os.path.join(up_dir, short), os.path.join(up_dir, fx_id)]
    base = next((c for c in cands if os.path.isdir(c)), cands[0])
    jf = os.path.join(base, short + ".json")
    pf = os.path.join(base, short + ".png")
    if not (os.path.exists(jf) and os.path.exists(pf)):
        raise SystemExit("missing upstream sheet: " + base)
    meta = json.load(open(jf))["meta"]
    w, h = meta["pixelfx"]["frameSize"]
    sheet = np.array(Image.open(pf).convert("RGBA"), dtype=np.float32)
    frames = []
    for f in json.load(open(jf))["frames"]:
        x, y, fw, fh = f["frame"]["x"], f["frame"]["y"], f["frame"]["w"], f["frame"]["h"]
        tile = sheet[y:y + fh, x:x + fw, :]
        a = tile[:, :, 3:4] / 255.0
        # 上游雪碧图由 canvas.paste 叠到透明黑上得到，RGB 已是预乘值（straight*a）；
        # 这里直接保留预乘 RGB，compose_over 用 premult + bg*(1-a) 合成，不能再乘一次 alpha。
        rgb = tile[:, :, :3]
        frames.append((rgb, a))
    return frames, w, h


def load_ours(our_dir):
    names = sorted(n for n in os.listdir(our_dir) if n.startswith("f") and n.endswith(".ppm"))
    if not names:
        raise SystemExit("no ppm frames in " + our_dir)
    frames = []
    for n in names:
        with open(os.path.join(our_dir, n), "rb") as fh:
            data = fh.read()
        # P6 header: P6\n<w> <h>\n255\n
        parts = data.split(b"\n", 3)
        w, h = [int(t) for t in parts[1].split()]
        arr = np.frombuffer(parts[3], dtype=np.uint8)[: w * h * 3].reshape(h, w, 3).astype(np.float32)
        frames.append(arr)
    return frames


def compose_over(rgba, bg):
    rgb, a = rgba
    bgv = np.array(bg, dtype=np.float32).reshape(1, 1, 3)
    return rgb + bgv * (1.0 - a)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--id", required=True)
    ap.add_argument("--up", required=True, help="上游 --sheet 输出根目录")
    ap.add_argument("--our", required=True, help="pxfx-render 输出目录")
    ap.add_argument("--bg", default="ground")
    ap.add_argument("--max-shift", type=int, default=2)
    ap.add_argument("--grid", default=None, help="对照拼图输出路径（默认 <our>/../<id>-compare.png）")
    args = ap.parse_args()

    bg = parse_bg(args.bg)
    ups, uw, uh = load_upstream(args.up, args.id)
    ours = load_ours(args.our)
    if (ours[0].shape[1], ours[0].shape[0]) != (uw, uh):
        print("WARN size mismatch ours=%dx%d up=%dx%d" % (ours[0].shape[1], ours[0].shape[0], uw, uh))
        return 3

    up_c = [compose_over(f, bg) for f in ups]
    n = min(len(up_c), len(ours))
    best = None
    for shift in range(-args.max_shift, args.max_shift + 1):
        pairs = []
        for i in range(n):
            j = i + shift
            if 0 <= j < len(up_c):
                pairs.append((ours[i], up_c[j]))
        if not pairs:
            continue
        d = float(np.mean([np.abs(a - b).mean() for a, b in pairs]))
        if best is None or d < best[0]:
            best = (d, shift, pairs)

    d, shift, pairs = best
    per = [float(np.abs(a - b).mean()) for a, b in pairs]
    res = {
        "id": args.id,
        "mean_abs_diff": round(d, 3),
        "shift": shift,
        "frames_ours": len(ours),
        "frames_up": len(up_c),
        "worst_frame": int(np.argmax(per)),
        "worst_abs_diff": round(max(per), 3),
        "per_frame": [round(v, 2) for v in per],
    }

    gpath = args.grid or os.path.join(os.path.dirname(os.path.abspath(args.our)), args.id.split("/")[-1] + "-compare.png")
    picks = sorted(set([0, int(np.argmax(per)), len(pairs) // 2, len(pairs) - 1]))
    rows = []
    for k in picks:
        a, b = pairs[k]
        diff = np.abs(a - b).mean(axis=2, keepdims=True)
        heat = np.concatenate([diff, diff * 0, diff * 0], axis=2)
        heat = np.clip(heat * 3.0, 0, 255)
        rows.append(np.concatenate([a, np.full((uh, 2, 3), 255.0), b, np.full((uh, 2, 3), 255.0), heat], axis=1))
    grid = np.concatenate([np.concatenate([r, np.full((2, r.shape[1], 3), 90.0)], axis=0) for r in rows], axis=0)
    os.makedirs(os.path.dirname(gpath), exist_ok=True)
    Image.fromarray(np.clip(grid, 0, 255).astype(np.uint8)).save(gpath)
    res["grid"] = gpath
    print(json.dumps(res, ensure_ascii=False))
    return 0


if __name__ == "__main__":
    sys.exit(main())
