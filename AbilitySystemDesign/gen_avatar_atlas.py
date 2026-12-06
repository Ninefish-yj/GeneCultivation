#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
巨灵虚影剪影图集阶段 2 离线栅格化（#461 / #462，规格见 docs/巨灵虚影图集规格.md）。

- 11 登神 / 12 真神共用同一份灰度剪影母版；阶位染色离线派生为两套成品帧
  （线上 webview 会污染离屏 canvas、运行时 getImageData 不可用，故不做运行时染色）。
- 画布 242x360（竖 2:3），RGBA 直通 alpha，透明底，无背景 / 无黑底 / 无文字。
- 合规：头部无面兜帽轮廓；仅 f1 出并拢捧护手型（手掌剪影块 + 两道简化指节弧），不逐指刻画。
- 造型母题（对照参考视频，不复刻像素/配色）：宽幅外摆袍幔、多层垂落长发袍褶、
  兜帽头冠、f1 双手合拢托护；11 金影宽翼 / 12 灰影垂褶的差异由实机程序化层补，本图集中性共用。

产物：
- 灰度母版 GameResources/avatar/avatar_common_f{0,f05,f1,f15,f2}.png（帧书/蒙版用）
- 阶位成品 GameResources/avatar/avatar_{sanctuary,ascended}_f{...}.png（演出本体用）
"""

import os
import math
import shutil
import numpy as np
from PIL import Image, ImageDraw

W, H = 242, 360
SS = 2  # 超采样倍数（抗锯齿）
OUT_DIR = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..",
                       "GameResources", "avatar")
PREVIEW_DIR = os.path.join(os.path.dirname(os.path.abspath(__file__)), "preview",
                           "assets", "avatar")

# 阶位配色：base 主体色 / glow 边缘光晕色（与预览 HTML spec 对齐，勿臆造）
PALETTES = {
    "sanctuary": dict(base=(242, 208, 122), glow=(255, 246, 214)),  # 11 登神·金影
    "ascended":  dict(base=(201, 168, 255), glow=(223, 230, 255)),  # 12 真神·紫影
}

# 灰度阶（运行时程序染色，底图只做白灰阶 + alpha）
C_BACK = (188, 188, 198)   # 后层垂幔最浅
C_ROBE = (198, 198, 206)
C_BODY = (216, 216, 224)   # 身袍实心层
C_FOLD = (206, 206, 214)   # 前层垂褶
C_HEAD = (236, 236, 242)
C_HAND = (242, 242, 246)
C_KNUCK = (255, 255, 255)
C_SCAT = (228, 228, 236)

# id, 整体 alpha, 肩宽, 袍长, 头部大小, 捧护收拢, 散光程度
FRAMES = [
    dict(id="f0",  alpha=0.35, shoulder=0.55, robe=0.40, head=0.80, gather=False, scatter=0.0),
    dict(id="f05", alpha=0.60, shoulder=0.75, robe=0.70, head=0.90, gather=False, scatter=0.0),
    dict(id="f1",  alpha=1.00, shoulder=1.00, robe=1.00, head=1.00, gather=True,  scatter=0.0),
    dict(id="f15", alpha=0.50, shoulder=0.90, robe=0.85, head=0.95, gather=False, scatter=0.4),
    dict(id="f2",  alpha=0.12, shoulder=0.70, robe=0.60, head=0.80, gather=False, scatter=1.0),
]


def pr(seed, i):
    """复刻样板 JS pr(seed,i)：确定性伪随机。"""
    x = math.sin(seed * 127.1 + i * 311.7) * 43758.5453
    return x - math.floor(x)


def bez(p0, p1, p2, n=20):
    """二次贝塞尔采样点列。"""
    pts = []
    for k in range(n + 1):
        t = k / n
        mt = 1 - t
        pts.append((mt * mt * p0[0] + 2 * mt * t * p1[0] + t * t * p2[0],
                    mt * mt * p0[1] + 2 * mt * t * p1[1] + t * t * p2[1]))
    return pts


def ribbon(draw, p0, p1, p2, width, color, n=20):
    """一条垂落袍褶/发束样条（粗贝塞尔线）。"""
    pts = bez(p0, p1, p2, n)
    draw.line(pts, fill=color, width=width, joint="curve")


def draw_frame(f):
    aw, ah = W * SS, H * SS
    img = Image.new("RGBA", (aw, ah), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    a = f["alpha"]

    cx = aw / 2
    base = ah * 0.95
    top = ah * 0.21                         # 头冠下移，整体压缩为宽扁贴地轮廓
    head_r = aw * 0.080 * f["head"]         # 头偏小，被焰羽环绕
    neck_y = top + head_r * 1.45
    shoulder_w = aw * 0.23 * f["shoulder"]  # 肩身放宽，连成焰座上缘
    waist_y = neck_y + ah * 0.15
    hem_w = aw * 0.46 * f["robe"]           # 焰裙宽幅扇形外铺
    robe_len = ah * 0.44 * f["robe"]

    def col(rgb, al):
        return (rgb[0], rgb[1], rgb[2], int(round(255 * max(0.0, min(1.0, al)))))

    # ---- 后层焰缕（21 条放射扇面：中央垂落，左右先外展再下垂，外缘渐隐） ----
    for i in range(21):
        u = i / 10 - 0.5                    # -0.5..0.5
        side = u * 2
        bx = cx + side * shoulder_w * 0.36
        by = neck_y + ah * 0.02
        spread = 0.50 + 0.50 * abs(u)
        ex = cx + side * hem_w * spread
        ey = base - robe_len * (0.02 + 0.22 * abs(u))
        ribbon(d, (bx, by),
               (cx + side * hem_w * (0.45 + 0.45 * abs(u)), by + robe_len * 0.40),
               (ex, ey), int(1.7 * SS), col(C_BACK, a * 0.58 * (1 - 0.26 * abs(u))))

    # ---- 中央躯干实体：短梯形帽身，腰以下散成焰缕（避免方盒大块） ----
    bottom_y = waist_y + ah * 0.10
    body = [
        (cx - shoulder_w * 0.55, neck_y),
        (cx - shoulder_w * 0.88, waist_y),
        (cx - shoulder_w * 0.50, bottom_y),
        (cx + shoulder_w * 0.50, bottom_y),
        (cx + shoulder_w * 0.88, waist_y),
        (cx + shoulder_w * 0.55, neck_y),
    ]
    d.polygon(body, fill=col(C_BODY, a * 0.80))

    # ---- 左右横展焰羽：腰侧斜向外下舒展成飘丝 ----
    for sd in (-1, 1):
        for k in range(5):
            yy = waist_y + ah * 0.016 * k
            ribbon(d,
                   (cx + sd * shoulder_w * 0.7, yy),
                   (cx + sd * hem_w * (0.58 - 0.07 * k), waist_y + ah * 0.07),
                   (cx + sd * hem_w * (1.02 - 0.09 * k), base - robe_len * (0.06 + 0.15 * k)),
                   int(1.5 * SS), col(C_ROBE, a * 0.45))

    # ---- 前层焰褶（7 条，胸腰垂到下摆，微外弧，较深压在中轴之上） ----
    for i in range(7):
        u = i / 3 - 0.5
        side = u * 2
        bx = cx + side * shoulder_w * 0.34
        by = neck_y + ah * 0.07
        ex = cx + side * shoulder_w * 0.30
        ey = bottom_y
        ribbon(d, (bx, by),
               (cx + side * shoulder_w * 0.55, by + robe_len * 0.40),
               (ex, ey), int(2.2 * SS), col(C_FOLD, a * 0.60))

    # ---- 兜帽头部（无面椭圆轮廓 + 两侧发焰垂幔融入肩身） ----
    d.ellipse((cx - head_r * 0.92, top + head_r * 0.7 - head_r * 1.15,
               cx + head_r * 0.92, top + head_r * 0.7 + head_r * 1.15),
              fill=col(C_HEAD, a))
    # 帽檐/发焰：从头两侧斜下到肩的短幔，勾勒头肩收拢轮廓
    for sd in (-1, 1):
        ribbon(d,
               (cx + sd * head_r * 0.8, neck_y - head_r * 0.15),
               (cx + sd * shoulder_w * 0.66, neck_y + ah * 0.05),
               (cx + sd * shoulder_w * 0.92, waist_y),
               int(2.8 * SS), col(C_ROBE, a * 0.68))

    # ---- f1 捧护收拢：小臂斜伸 + 并拢手掌块 + 两道简化指节弧 ----
    if f["gather"]:
        gy = neck_y + ah * 0.16
        arm_w = 5.0 * SS
        for sd in (-1, 1):
            arm = bez((cx + sd * shoulder_w * 0.80, neck_y + ah * 0.02),
                      (cx + sd * shoulder_w * 0.46, gy - ah * 0.02),
                      (cx + sd * shoulder_w * 0.17, gy))
            d.line(arm, fill=col(C_HAND, a * 0.85), width=int(arm_w), joint="curve")
            hx = cx + sd * shoulder_w * 0.12
            hy = gy
            d.ellipse((hx - 4.2 * SS, hy - 3.2 * SS, hx + 4.2 * SS, hy + 3.2 * SS),
                      fill=col(C_HAND, a * 0.92))
            for k in range(2):
                yy = hy - SS + k * 1.7 * SS
                d.line([(hx - sd * 2.4 * SS, yy), (hx + sd * 2.4 * SS, yy)],
                       fill=col(C_KNUCK, 0.5 * a), width=int(0.7 * SS))

    # ---- 收束散光：轮廓外圈碎点 ----
    if f["scatter"] > 0:
        for i in range(14):
            ang = i / 14 * math.pi * 2 + pr(7, i)
            rr = hem_w * (0.85 + pr(7, i + 3) * 0.4)
            px = cx + math.cos(ang) * rr
            py = neck_y + ah * 0.18 + math.sin(ang) * rr * 1.15
            sa = a * f["scatter"] * (0.4 + pr(7, i + 5) * 0.6)
            r = 0.8 * SS
            d.ellipse((px - r, py - r, px + r, py + r), fill=col(C_SCAT, sa))

    out = img.resize((W, H), Image.LANCZOS)
    arr = np.asarray(out).copy()
    arr[arr[..., 3] == 0, :3] = 0  # 直通 alpha：透明像素 RGB 清零，无预乘残留
    return Image.fromarray(arr, "RGBA")


def tint_gray(gray_img, base, glow):
    """灰度母版离线染色：暗部压 base*0.55、中段回 base，仅最亮边缘少量混入光晕色。

    与预览旧 JS tintFrame 同口径；alpha 原样保留，透明区 RGB 清零。
    """
    arr = np.asarray(gray_img).astype(np.float64).copy()
    a = arr[..., 3]
    g = (arr[..., 0] + arr[..., 1] + arr[..., 2]) / (3 * 255.0)
    bd = np.array([c * 0.68 for c in base], dtype=np.float64)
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
    for f in FRAMES:
        gray = draw_frame(f)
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
