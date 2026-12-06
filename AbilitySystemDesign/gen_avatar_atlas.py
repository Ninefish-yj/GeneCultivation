#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
巨灵虚影剪影图集离线栅格化（#461 / #462，规格见 docs/巨灵虚影图集规格.md）。

路线乙：f1 捧护定格母版为 AI 透明底立绘，归档于 avatar_source/（raw 大图不入库、
不可复现）。本脚本载入母版去饱和转灰度阶、对齐 242x360 画布，按帧表派生五帧的
轮廓缩放 / 透明度包络 / 边缘羽化 / 外缘散点，再离线派生 11 金 / 12 紫两套成品帧。
线上 webview 会污染离屏 canvas、运行时 getImageData 不可用，故不做运行时染色。

合规：头部无面兜帽轮廓；f1 并拢捧护手型入剪影，指节并拢简化、不逐指刻画；
不复刻参考视频造型像素 / 服饰 / 配色；透明底，无背景 / 黑底 / 文字。

产物：
- 灰度母版 GameResources/avatar/avatar_common_f{0,f05,f1,f15,f2}.png（帧书/蒙版用）
- 阶位成品 GameResources/avatar/avatar_{sanctuary,ascended}_f{...}.png（演出本体用）
"""

import os
import math
import shutil

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

W, H = 242, 360
BASE_DIR = os.path.dirname(os.path.abspath(__file__))
MASTER = os.path.join(BASE_DIR, "avatar_source", "avatar_master_f1.png")
OUT_DIR = os.path.join(BASE_DIR, "..", "GameResources", "avatar")
PREVIEW_DIR = os.path.join(BASE_DIR, "preview", "assets", "avatar")

# 阶位配色：base 主体色 / glow 边缘光晕色（与预览 HTML spec 对齐，勿臆造）
PALETTES = {
    "sanctuary": dict(base=(242, 208, 122), glow=(255, 246, 214)),  # 11 登神·金影
    "ascended":  dict(base=(201, 168, 255), glow=(223, 230, 255)),  # 12 真神·紫影
}

# 灰度阶映射区间（母版去饱和后压到白灰阶，供离线程序染色）
GRAY_LO, GRAY_HI = 130, 238
PAD = 8  # 画布四周安全边

# 帧表：alpha 包络、整体缩放（底边对齐）、alpha 羽化半径、外缘散点量
FRAMES = [
    dict(id="f0",  alpha=0.35, scale=0.90, feather=1.6, scatter=0.0),
    dict(id="f05", alpha=0.60, scale=0.96, feather=0.8, scatter=0.0),
    dict(id="f1",  alpha=1.00, scale=1.00, feather=0.0, scatter=0.0),
    dict(id="f15", alpha=0.50, scale=1.03, feather=0.6, scatter=0.5),
    dict(id="f2",  alpha=0.12, scale=1.05, feather=1.0, scatter=1.0),
]


def pr(seed, i):
    """复刻样板 JS pr(seed,i)：确定性伪随机。"""
    x = math.sin(seed * 127.1 + i * 311.7) * 43758.5453
    return x - math.floor(x)


def load_master_gray():
    """载入 AI 母版，去饱和转灰度阶，对齐 242x360 画布（居中、底边留安全边）。"""
    im = Image.open(MASTER).convert("RGBA")
    scale = min((W - 2 * PAD) / im.width, (H - 2 * PAD) / im.height)
    nw, nh = int(im.width * scale), int(im.height * scale)
    im = im.resize((nw, nh), Image.LANCZOS)
    canvas = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    canvas.alpha_composite(im, ((W - nw) // 2, H - PAD - nh))
    arr = np.asarray(canvas).copy()

    ga = arr[..., 3]
    g = (0.299 * arr[..., 0] + 0.587 * arr[..., 1] + 0.114 * arr[..., 2]) / 255.0
    g8 = (GRAY_LO + (GRAY_HI - GRAY_LO) * g).astype(np.uint8)
    out = np.zeros_like(arr)
    out[..., 0] = g8
    out[..., 1] = g8
    out[..., 2] = g8
    out[..., 3] = ga
    out[ga == 0, :3] = 0
    return out


def _scale_layer(arr, scale):
    """按缩放比重贴画布，水平居中、底边对齐安全边。"""
    nw, nh = max(1, int(W * scale)), max(1, int(H * scale))
    layer = Image.fromarray(arr, "RGBA").resize((nw, nh), Image.LANCZOS)
    canvas = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    canvas.alpha_composite(layer, ((W - nw) // 2, H - PAD - nh))
    return np.asarray(canvas).copy()


def _scatter_points(arr, amount):
    """沿母版轮廓外缘撒低 alpha 散点（收束段回流光点），返回新 RGBA 数组。"""
    d = Image.fromarray(arr, "RGBA")
    dr = ImageDraw.Draw(d)
    ys, xs = np.where(arr[..., 3] > 20)
    n = 26
    for i in range(n):
        if len(xs) == 0:
            break
        k = int(pr(11, i) * len(xs))
        ang = pr(11, i + 3) * math.pi * 2
        rr = 10 + pr(11, i + 5) * 22
        px = int(xs[k] + math.cos(ang) * rr)
        py = int(ys[k] + math.sin(ang) * rr)
        if 0 <= px < W and 0 <= py < H:
            sa = int(255 * amount * (0.3 + 0.7 * pr(11, i + 7)))
            r = 1
            dr.ellipse((px - r, py - r, px + r, py + r), fill=(236, 236, 242, sa))
    return np.asarray(d).copy()


def derive(master, f):
    """由灰度母版派生单帧：缩放 -> alpha 包络 -> 羽化 -> 外缘散点。"""
    arr = master.copy()
    if abs(f["scale"] - 1.0) > 1e-3:
        arr = _scale_layer(arr, f["scale"])

    alpha = arr[..., 3].astype(np.float64) * f["alpha"]
    if f["feather"] > 0:
        blurred = Image.fromarray(alpha.astype(np.uint8), "L").filter(
            ImageFilter.GaussianBlur(f["feather"]))
        alpha = np.asarray(blurred).astype(np.float64)

    arr[..., 3] = np.clip(alpha, 0, 255).astype(np.uint8)

    if f["scatter"] > 0:
        arr = _scatter_points(arr, f["scatter"])

    arr[arr[..., 3] == 0, :3] = 0
    return Image.fromarray(arr, "RGBA")


def tint_gray(gray_img, base, glow):
    """灰度母版离线染色：暗部压 base*0.68、中段回 base，亮边缘少量混入光晕色。

    alpha 原样保留，透明区 RGB 清零。
    """
    arr = np.asarray(gray_img).astype(np.float64).copy()
    a = arr[..., 3]
    g = (arr[..., 0] + arr[..., 1] + arr[..., 2]) / (3 * 255.0)
    bd = np.array([c * 0.55 for c in base], dtype=np.float64)
    base = np.array(base, dtype=np.float64)
    glow = np.array(glow, dtype=np.float64)
    hi = np.clip((g - 0.72) / 0.28, 0.0, 1.0)[..., None]
    mid = bd + (base - bd) * g[..., None]
    col = mid + (glow - mid) * (hi * 0.5)
    arr[..., :3] = col
    arr[..., 3] = a
    arr[a == 0, :3] = 0
    return Image.fromarray(arr.astype(np.uint8), "RGBA")


def _alpha_stats(im):
    hist = im.getchannel("A").histogram()
    total = W * H
    opaque = sum(hist[1:]) / total * 100
    mean_a = sum(i * v for i, v in enumerate(hist)) / total
    return opaque, mean_a


def main():
    os.makedirs(OUT_DIR, exist_ok=True)
    os.makedirs(PREVIEW_DIR, exist_ok=True)
    master = load_master_gray()
    for f in FRAMES:
        gray = derive(master, f)
        # 灰度母版（帧书 / 蒙版用）
        common = os.path.join(OUT_DIR, f"avatar_common_{f['id']}.png")
        gray.save(common, "PNG")
        op, ma = _alpha_stats(gray)
        print(f"{os.path.basename(common)}  opaque={op:.1f}%  meanAlpha={ma:.1f}")
        # 阶位成品帧（演出本体用），并同步到预览打包目录
        for kind, pal in PALETTES.items():
            tinted = tint_gray(gray, pal["base"], pal["glow"])
            out = os.path.join(OUT_DIR, f"avatar_{kind}_{f['id']}.png")
            tinted.save(out, "PNG")
            shutil.copyfile(out, os.path.join(PREVIEW_DIR, os.path.basename(out)))
        shutil.copyfile(common, os.path.join(PREVIEW_DIR, os.path.basename(common)))


if __name__ == "__main__":
    main()
