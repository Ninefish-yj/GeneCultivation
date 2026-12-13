#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""对照上游 pixelfx 的 anim.gif 与本项目渲染器输出的 PPM 帧。

用法：
    python compare_upstream.py <上游 anim.gif> <我方 ppm 目录> [--window 2]

口径与之前逐条验收一致：
- 上游 GIF 是 3x 放大，按每 3 像素取样降回 1x；
- 我方每帧在上游里按 ±window 帧找最接近的一帧，取该帧的平均绝对差；
- 输出 0–100 的 mae（越小越接近）。
"""
import sys
import os
import glob

from PIL import Image


def load_upstream(gif_path, w, h):
    im = Image.open(gif_path)
    frames = []
    i = 0
    while True:
        try:
            im.seek(i)
        except EOFError:
            break
        rgb = im.convert("RGB")
        if rgb.size != (w * 3, h * 3):
            rgb = rgb.resize((w * 3, h * 3), Image.NEAREST)
        px = rgb.load()
        small = [[px[x * 3, y * 3] for x in range(w)] for y in range(h)]
        frames.append(small)
        i += 1
    return frames


def load_ppm(path):
    with open(path, "rb") as f:
        data = f.read()
    parts = []
    idx = 0
    while len(parts) < 4:
        while data[idx:idx + 1].isspace():
            idx += 1
        if data[idx:idx + 1] == b"#":
            while data[idx:idx + 1] not in (b"\n", b""):
                idx += 1
            continue
        start = idx
        while not data[idx:idx + 1].isspace():
            idx += 1
        parts.append(data[start:idx])
    idx += 1
    w, h = int(parts[1]), int(parts[2])
    buf = data[idx:idx + w * h * 3]
    return w, h, buf


def mae(a_frame, b_buf, w, h):
    total = 0
    for y in range(h):
        row = a_frame[y]
        base = y * w * 3
        for x in range(w):
            r, g, b = row[x]
            o = base + x * 3
            total += abs(r - b_buf[o]) + abs(g - b_buf[o + 1]) + abs(b - b_buf[o + 2])
    return total / (w * h * 3.0) / 255.0 * 100.0


def main():
    gif = sys.argv[1]
    ppm_dir = sys.argv[2]
    window = 2
    if "--window" in sys.argv:
        window = int(sys.argv[sys.argv.index("--window") + 1])

    files = sorted(glob.glob(os.path.join(ppm_dir, "f*.ppm")))
    if not files:
        print("no frames in", ppm_dir)
        return 1

    w, h, _ = load_ppm(files[0])
    up = load_upstream(gif, w, h)
    if not up:
        print("no frames in", gif)
        return 1

    # 上游帧数与时长比例可能不同，先按帧数比例映射
    n_up, n_me = len(up), len(files)
    scores = []
    for i, path in enumerate(files):
        _, _, buf = load_ppm(path)
        center = int(round(i * (n_up - 1) / max(1, n_me - 1))) if n_me > 1 else 0
        best = None
        for j in range(max(0, center - window), min(n_up, center + window + 1)):
            v = mae(up[j], buf, w, h)
            if best is None or v < best:
                best = v
        scores.append(best)

    scores_sorted = sorted(scores)
    p90 = scores_sorted[int(len(scores_sorted) * 0.9) - 1 if len(scores_sorted) > 1 else 0]
    print("frames: up=%d me=%d  size=%dx%d" % (n_up, n_me, w, h))
    print("mae avg=%.2f  median=%.2f  p90=%.2f  max=%.2f" % (
        sum(scores) / len(scores), scores_sorted[len(scores) // 2], p90, scores_sorted[-1]))
    return 0


if __name__ == "__main__":
    sys.exit(main())
