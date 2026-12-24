#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""离线预览管线 vs 无头实机管线逐像素对照（v1.5.28）。
两侧共用 PxStageClock / PxRenderPipeline / PxPlacement / PxWorldComposer；
本脚本只负责同参数出帧、比较与并排图，不复制任何渲染口径。"""
import os, subprocess, sys
import numpy as np
from PIL import Image, ImageDraw

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
DLL = os.path.join(ROOT, "tools", "pxfx-render", "bin", "Release", "net8.0", "pxfx-render.dll")
OUT = os.path.dirname(os.path.abspath(__file__))
RAW = os.path.join(OUT, "raw")
DOTNET = os.path.expanduser("~/dotnet8/dotnet")

CASES = [
    ("yanlong_longkou", "px-tech-yanlongjiang_longkou", 2.5,
     ["--aim-tiles", "5.5", "--mirror", "--anchor", "self"]),
    ("liuwen_field", "px-tech-liuwen", 2.5,
     ["--fit-radius", "5.0", "--anchor", "self"]),
    ("bohui_tech", "px-tech-bohui", 0.5,
     ["--anchor", "target"]),
]
WORLD = "640x480"


def run(effect, at, extra, mode, dst):
    os.makedirs(dst, exist_ok=True)
    cmd = [DOTNET, DLL, "--effect", effect, "--out", dst, "--mode", mode,
           "--world", WORLD, "--bg", "dark", "--at", str(at)] + extra
    subprocess.check_call(cmd)


def read_ppm(path):
    with open(path, "rb") as f:
        assert f.readline().strip() == b"P6"
        w, h = map(int, f.readline().split())
        assert int(f.readline()) == 255
        return np.frombuffer(f.read(), dtype=np.uint8).reshape(h, w, 3).copy()


def main():
    lines = ["# 离线预览 vs 实机管线逐像素对照（v1.5.28）", "",
             "同一 `t`、同一世界取景（640×480，1 格 = 32px）、同一 `dark` 底图；",
             "两侧共用 `PxStageClock` / `PxRenderPipeline` / `PxPlacement` / `PxWorldComposer`。", ""]
    for name, effect, at, extra in CASES:
        dprev = os.path.join(RAW, name + "_preview")
        drun = os.path.join(RAW, name + "_runtime")
        run(effect, at, extra, "preview", dprev)
        run(effect, at, extra, "runtime", drun)
        a = read_ppm(os.path.join(dprev, "f0000.ppm"))
        b = read_ppm(os.path.join(drun, "f0000.ppm"))
        diff = np.abs(a.astype(np.int16) - b.astype(np.int16))
        n_diff = int(np.any(diff != 0, axis=2).sum())
        max_diff = int(diff.max())
        # 并排图：预览 | 实机 | 差异放大
        amp = np.clip(diff * 8, 0, 255).astype(np.uint8)
        gap = 6
        h, w, _ = a.shape
        sheet = Image.new("RGB", (w * 3 + gap * 2, h + 22), (14, 12, 12))
        sheet.paste(Image.fromarray(a), (0, 22))
        sheet.paste(Image.fromarray(b), (w + gap, 22))
        sheet.paste(Image.fromarray(amp), (w * 2 + gap * 2, 22))
        d = ImageDraw.Draw(sheet)
        d.text((4, 3), "PREVIEW  %s  t=%.2fs  world=%s  %s" % (effect, at, WORLD, " ".join(extra)), fill=(255, 220, 160))
        d.text((w + gap + 4, 3), "RUNTIME (headless PxStage pipeline)", fill=(180, 230, 255))
        d.text((w * 2 + gap * 2 + 4, 3), "DIFF x8  px=%d max=%d" % (n_diff, max_diff), fill=(255, 150, 150))
        sp = os.path.join(OUT, name + "_compare.png")
        sheet.save(sp)
        Image.fromarray(a).save(os.path.join(OUT, name + "_preview.png"))
        Image.fromarray(b).save(os.path.join(OUT, name + "_runtime.png"))
        lines.append("- **%s** — `%s`，t=%.2fs，参数 `%s`：不同像素 **%d**，最大通道差 **%d**；并排图 `%s`"
                     % (name, effect, at, " ".join(extra), n_diff, max_diff, os.path.basename(sp)))
        print(name, "diff_px=", n_diff, "max=", max_diff)
    lines += ["", "差异说明：两侧走同一条管线（同一时钟细分、同一 EdgeFade=8、同一两层合成公式、同一 pivot/缩放/镜像），",
              "因此预期逐像素一致（diff=0）；若不为 0 即说明预览与实机分叉，需回查共用方法。", ""]
    with open(os.path.join(OUT, "REPORT.md"), "w", encoding="utf-8") as f:
        f.write("\n".join(lines))
    print("report:", os.path.join(OUT, "REPORT.md"))


if __name__ == "__main__":
    main()
