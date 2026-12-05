#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
巨灵虚影剪影图集阶段 2 离线栅格化（#461 / #462，规格见 docs/巨灵虚影图集规格.md）。

- 11 登神 / 12 真神共用同一份灰度剪影，阶位染色在门面层，本脚本只出灰度 alpha 蒙版。
- 画布 242x360（竖 2:3），RGBA 直通 alpha，透明底，无背景 / 无黑底 / 无文字。
- 合规：头部无面轮廓；仅 f1 出并拢捧护手型（手掌剪影块 + 两道简化指节弧），不逐指刻画。
- 造型母题（对照参考视频，不复刻像素/配色）：宽幅焰羽袍摆 / 修长灰袍、多层垂落长发袍褶、
  头后长发冠、f1 双手合拢托护。

产物：GameResources/avatar/avatar_common_f{0,f05,f1,f15,f2}.png
"""

import os
import math
from PIL import Image, ImageDraw

W, H = 242, 360
SS = 2  # 超采样倍数（抗锯齿）
OUT_DIR = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..",
                       "GameResources", "avatar")

# 灰度阶（运行时程序染色，底图只做白灰阶 + alpha）
C_ROBE = (196, 196, 204)
C_BODY = (214, 214, 222)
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
    base = ah * 0.94
    top = ah * 0.16
    head_r = aw * 0.10 * f["head"]
    neck_y = top + head_r * 1.5
    shoulder_w = aw * 0.30 * f["shoulder"]
    hem_w = shoulder_w * 1.05
    robe_len = ah * 0.55 * f["robe"]

    def col(rgb, al):
        return (rgb[0], rgb[1], rgb[2], int(round(255 * max(0.0, min(1.0, al)))))

    # ---- 后层垂褶（最浅，先铺多层羽幔底） ----
    for i in range(7):
        u = i / 6 - 0.5  # -0.5..0.5
        side = u * 2
        bx = cx + side * shoulder_w * 0.9
        by = neck_y + ah * 0.04
        ex = cx + side * hem_w * (0.55 + 0.35 * abs(u))
        ey = base - robe_len * (0.15 + 0.25 * abs(u))
        ribbon(d, (bx, by),
               (cx + side * shoulder_w * 1.0, by + robe_len * 0.5),
               (ex, ey), int(1.6 * SS), col(C_ROBE, a * 0.45))

    # ---- 身肩剪影多边形（宽幅袍摆，无五官） ----
    body_poly = []
    body_poly += bez((cx - shoulder_w * 0.4, neck_y),
                     (cx - shoulder_w, neck_y + ah * 0.05),
                     (cx - hem_w * 0.9, base - robe_len * 0.30))
    body_poly += bez((cx - hem_w * 0.9, base - robe_len * 0.30),
                     (cx, base),
                     (cx + hem_w * 0.9, base - robe_len * 0.30))
    body_poly += bez((cx + hem_w * 0.9, base - robe_len * 0.30),
                     (cx + shoulder_w, neck_y + ah * 0.05),
                     (cx + shoulder_w * 0.4, neck_y))
    d.polygon(body_poly, fill=col(C_BODY, a * 0.85))

    # ---- 前层垂褶（较深，压在身肩之上） ----
    for i in range(5):
        u = i / 4 - 0.5
        side = u * 2
        bx = cx + side * shoulder_w * 0.6
        by = neck_y + ah * 0.08
        ex = cx + side * hem_w * 0.7
        ey = base - robe_len * 0.10
        ribbon(d, (bx, by),
               (cx + side * shoulder_w * 0.8, by + robe_len * 0.55),
               (ex, ey), int(2.0 * SS), col(C_ROBE, a * 0.55))

    # ---- 头部椭圆（无脸轮廓） ----
    hr = head_r
    d.ellipse((cx - hr, top + head_r * 0.6 - hr * 1.25,
               cx + hr, top + head_r * 0.6 + hr * 1.25),
              fill=col(C_HEAD, a))

    # ---- 头后长发冠：两侧向后上斜扬发束（无面，不刻五官） ----
    for sd in (-1, 1):
        ribbon(d,
               (cx + sd * hr * 0.7, neck_y - hr * 0.2),
               (cx + sd * shoulder_w * 0.7, neck_y - ah * 0.10),
               (cx + sd * shoulder_w * 1.0, neck_y - ah * 0.02),
               int(1.8 * SS), col(C_ROBE, a * 0.5))

    # ---- f1 捧护收拢：小臂斜伸 + 并拢手掌圆角块 + 两道简化指节弧 ----
    if f["gather"]:
        gy = neck_y + ah * 0.20
        arm_w = 4.5 * SS
        for sd in (-1, 1):
            arm = bez((cx + sd * shoulder_w * 0.85, neck_y + ah * 0.02),
                      (cx + sd * shoulder_w * 0.5, gy - ah * 0.02),
                      (cx + sd * shoulder_w * 0.22, gy))
            d.line(arm, fill=col(C_HAND, a * 0.85), width=int(arm_w), joint="curve")
            hx = cx + sd * shoulder_w * 0.18
            hy = gy
            d.ellipse((hx - 3.4 * SS, hy - 2.6 * SS, hx + 3.4 * SS, hy + 2.6 * SS),
                      fill=col(C_HAND, a * 0.9))
            for k in range(2):
                yy = hy - SS + k * 1.6 * SS
                d.line([(hx - sd * 2.2 * SS, yy), (hx + sd * 2.2 * SS, yy)],
                       fill=col(C_KNUCK, 0.5 * a), width=int(0.7 * SS))

    # ---- 收束散光：轮廓外圈碎点 ----
    if f["scatter"] > 0:
        for i in range(14):
            ang = i / 14 * math.pi * 2 + pr(7, i)
            rr = shoulder_w * (0.9 + pr(7, i + 3) * 0.5)
            px = cx + math.cos(ang) * rr
            py = neck_y + ah * 0.15 + math.sin(ang) * rr * 1.2
            sa = a * f["scatter"] * (0.4 + pr(7, i + 5) * 0.6)
            r = 0.8 * SS
            d.ellipse((px - r, py - r, px + r, py + r), fill=col(C_SCAT, sa))

    return img.resize((W, H), Image.LANCZOS)


def main():
    os.makedirs(OUT_DIR, exist_ok=True)
    for f in FRAMES:
        im = draw_frame(f)
        path = os.path.join(OUT_DIR, f"avatar_common_{f['id']}.png")
        im.save(path, "PNG")
        alpha = im.getchannel("A")
        hist = alpha.histogram()
        opaque = sum(hist[1:])
        total = W * H
        mean_a = sum(i * v for i, v in enumerate(hist)) / total
        print(f"{os.path.basename(path)}  {im.size} {im.mode}  "
              f"opaque={opaque / total * 100:.1f}%  meanAlpha={mean_a:.1f}")


if __name__ == "__main__":
    main()
