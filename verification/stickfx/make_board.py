#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""火柴人重做验收 · 单条特效关键帧拼图 + GIF 生成器。

用法：
    python3 verification/stickfx/make_board.py <fx-id> <out-dir> [--cols 8] [--rows 2] [--scale 2] [--bg dark] [--gif]

产物：
    <out-dir>/frames/f%04d.ppm        渲染器直出帧（--bg dark，观感底）
    <out-dir>/<fx-id>_board.png       关键帧拼图（均匀取样 cols*rows 帧，帧下标注帧号/时间）
    <out-dir>/<fx-id>.gif             循环 GIF（加 --gif 时出）
    <out-dir>/<fx-id>_stats.txt       逐帧非底色像素数与触边告警（裁切自检）

退出码 0=渲染成功（告警只打印不改退出码），其余=失败。
"""
import argparse
import glob
import os
import subprocess
import sys

from PIL import Image, ImageDraw

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
DOTNET = os.environ.get("DOTNET", os.path.expanduser("~/dotnet8/dotnet"))
PROJ = os.path.join(REPO, "tools", "pxfx-render", "pxfx-render.csproj")
DLL = os.path.join(REPO, "tools", "pxfx-render", "bin", "Release", "net8.0", "pxfx-render.dll")


def ensure_built():
    if not os.path.isfile(DLL):
        subprocess.check_call([DOTNET, "build", PROJ, "-c", "Release", "-v", "q", "--nologo"],
                              stdout=subprocess.DEVNULL)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("fx")
    ap.add_argument("out")
    ap.add_argument("--cols", type=int, default=8)
    ap.add_argument("--rows", type=int, default=2)
    ap.add_argument("--scale", type=int, default=2)
    ap.add_argument("--bg", default="dark")
    ap.add_argument("--fps", type=int, default=30)
    ap.add_argument("--gif", action="store_true")
    ap.add_argument("--no-render", action="store_true")
    a = ap.parse_args()

    ensure_built()
    fdir = os.path.join(a.out, "frames")
    os.makedirs(fdir, exist_ok=True)
    if not a.no_render:
        for f in glob.glob(os.path.join(fdir, "*.ppm")):
            os.remove(f)
        cmd = [DOTNET, DLL, "--effect", a.fx, "--out", fdir, "--bg", a.bg]
        r = subprocess.run(cmd, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True)
        if r.returncode != 0:
            print(r.stdout[-2000:], file=sys.stderr)
            sys.exit(r.returncode)

    files = sorted(glob.glob(os.path.join(fdir, "f*.ppm")))
    if not files:
        print("no frames in", fdir, file=sys.stderr)
        sys.exit(2)
    n = len(files)
    ims = [Image.open(p).convert("RGB") for p in files]
    W, H = ims[0].size

    # 统计：非底色像素数 / 触边（裁切）告警
    bg = ims[0].getpixel((0, 0))
    stats = []
    warn = []
    for i, im in enumerate(ims):
        px = im.load()
        cnt = 0
        x0, y0, x1, y1 = W, H, -1, -1
        for y in range(H):
            for x in range(W):
                c = px[x, y]
                if abs(c[0] - bg[0]) + abs(c[1] - bg[1]) + abs(c[2] - bg[2]) > 24:
                    cnt += 1
                    if x < x0: x0 = x
                    if x > x1: x1 = x
                    if y < y0: y0 = y
                    if y > y1: y1 = y
        edge = cnt > 4 and (x0 <= 0 or y0 <= 0 or x1 >= W - 1 or y1 >= H - 1)
        stats.append((i, cnt, x0, y0, x1, y1, edge))
        if edge:
            warn.append(i)

    with open(os.path.join(a.out, a.fx + "_stats.txt"), "w", encoding="utf-8") as f:
        f.write("%s frames=%d size=%dx%d\n" % (a.fx, n, W, H))
        for i, cnt, x0, y0, x1, y1, edge in stats:
            f.write("f%03d n=%5d bbox=(%d,%d)-(%d,%d)%s\n" % (i, cnt, x0, y0, x1, y1, "  EDGE!" if edge else ""))
        empty = [i for i, cnt, *_ in stats if cnt == 0]
        f.write("empty_frames=%s\n" % (empty[:40],))
        f.write("edge_frames=%s\n" % (warn[:40],))

    # 关键帧拼图：均匀取样
    total = a.cols * a.rows
    picks = [min(n - 1, round(k * (n - 1) / float(total - 1))) for k in range(total)]
    cw, ch = W * a.scale, H * a.scale
    lab = 16
    sheet = Image.new("RGB", (a.cols * cw, a.rows * (ch + lab)), (8, 8, 10))
    d = ImageDraw.Draw(sheet)
    for k, idx in enumerate(picks):
        r, c = divmod(k, a.cols)
        im = ims[idx].resize((cw, ch), Image.Resampling.NEAREST)
        sheet.paste(im, (c * cw, r * (ch + lab) + lab))
        d.text((c * cw + 3, r * (ch + lab) + 2), "f%d %.2fs" % (idx, idx / float(a.fps)), fill=(150, 230, 120))
    sheet.save(os.path.join(a.out, a.fx + "_board.png"))

    if a.gif:
        frames = [im.resize((W * 2, H * 2), Image.Resampling.NEAREST) for im in ims]
        frames[0].save(os.path.join(a.out, a.fx + ".gif"), save_all=True, append_images=frames[1:],
                       duration=int(round(1000.0 / a.fps)), loop=0, optimize=False)

    print("ok %s frames=%d size=%dx%d board=%s%s" % (
        a.fx, n, W, H, os.path.join(a.out, a.fx + "_board.png"),
        (" edge_warn=%d" % len(warn)) if warn else ""))


if __name__ == "__main__":
    main()