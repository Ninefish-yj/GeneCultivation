#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
受击特效 v3（三版候选）—— 修正方向：受击要打在**受击者身上**，不是命中点上的爆发。

之前 v2 的错：大环、放射刺、爆炸，全部挂在命中点上，那是攻击侧接触特效；
现役 StrikeSpark 也一样（Glint 糊在胸口成一大团亮斑，人本体没有任何受击表现）。
本版全部改成受击者维度，且严格用像素网格变形，不做浮点糊图：

  A 压陷 · 崩边：受击侧整列被打掉 1 格（凹陷缺口）+ 身宽压 1 格 + 上半身被打得后仰，
                 凹口 1px 亮芯，缺口崩出 5 粒 2px 衣料碎屑，0.22s 复原
  B 擦弧 · 轮廓亮边：受击侧轮廓 1px 阶位色亮边 + 沿身体边缘擦出一道像素弧（0.10→0.26 格），
                     两条 1px 虚线方向痕，不破坏形体
  C 连击 · 三点凹陷：胸 / 腹 / 肩 0 / 0.07 / 0.14s 三记，各打掉 1 格轮廓并崩碎屑，
                     0.26s 内全部复原，适合连打

用法： cd verification/hit_feedback && python3 build_v3.py
"""
import math
import os

import numpy as np
from PIL import Image, ImageDraw

import build_preview as B

TILE = B.TILE
GY, AX, TX0 = B.GY, B.AX, B.TX0
W, H = B.W, B.H
FPS = 24
TINT = B.TINT_GOLD
PAT = B.UNIT_PAT
NCOL, NROW = len(PAT[0]), len(PAT)
CELL = 5
UWH, UHH = NCOL * CELL, NROW * CELL

T_START, N_FR = -0.084, 16
HITY = GY - 34.0                       # 受击点（胸口），受击者中心线

RIM_COL = (252, 244, 214)
TAU = 2 * math.pi

CROP_W, CROP_H = 300, 300
ZOOM = 2.2
CBOX = (int(TX0 - CROP_W / (2 * ZOOM)), int(GY - 40 - CROP_H / (2 * ZOOM)),
        int(TX0 + CROP_W / (2 * ZOOM)), int(GY - 40 + CROP_H / (2 * ZOOM)))


def c01(x):
    return 0.0 if x < 0.0 else (1.0 if x > 1.0 else x)


def imp(t, tau=0.055, rise=0.014):
    if t < 0.0:
        return 0.0
    return math.exp(-t / tau) * c01(t / rise)


# ---------------------------------------------------------------- 像素级受击形变

def stamp_victim(c, cx_feet, cy_feet, cols, drop=0, bite=None, lean_px=0,
                 rim=0.0, rim_rows=(), tint=TINT, cell=CELL, tint_all=0.0):
    """整格位移的受击者绘制（所有偏移都是整数像素，不出缝、不糊）。

    drop   ：整列压掉几格（身宽压缩，9 格 → 8 / 7 格）
    bite   ：{row: 额外再压掉几格}，只在受击侧（左）吃掉轮廓 → 看得见的凹缺口
    lean_px：上半身沿受击方向（右）整体位移若干像素
    rim    ：受击侧最外 2px 轮廓混入阶位色（1 像素亮边，非整帧闪）
    """
    bite = bite or {}
    ncol = NCOL - drop
    w = ncol * cell
    x0 = int(round(cx_feet - w / 2.0))
    for r in range(NROW):
        extra = int(bite.get(r, 0))
        lean = int(round(lean_px * (1.0 if r <= 8 else 0.6)))
        row_y0 = int(round(cy_feet - UHH + r * cell))
        for cc in range(NCOL):
            ch = PAT[r][cc]
            col = cols.get(ch)
            if col is None or cc < drop + extra:
                continue
            px = x0 + (cc - drop) * cell + lean
            col3 = np.array(col, np.float32)
            if tint_all > 0.0:
                col3 = col3 * (1.0 - tint_all) + np.array(tint, np.float32) * 255.0 * tint_all * 0.55
            if rim > 0.0 and r in rim_rows and cc == drop + extra:
                # 受击侧只提亮最外 2px 的上下各 1 个像素（虚线亮边），不整格变色
                hi = col3 * (1.0 - rim) + np.array(RIM_COL, np.float32) * rim
                c[row_y0:row_y0 + 2, px:px + 2] = np.clip(hi, 0, 255)
                c[row_y0 + 3:row_y0 + 5, px:px + 2] = np.clip(hi * 0.92, 0, 255)
            else:
                c[row_y0:row_y0 + cell, px:px + cell] = np.clip(col3, 0, 255)


def chip(c, x, y, col, a=0.92, w=2):
    """2px 像素碎屑（实色块，不做弥散光点）。"""
    x, y = int(round(x)), int(round(y))
    x0, y0 = max(0, x), max(0, y)
    x1, y1 = min(W, x + w), min(H, y + w)
    if x0 >= x1 or y0 >= y1:
        return
    sub = c[y0:y1, x0:x1]
    sub[:] = sub * (1.0 - a) + np.array(col, np.float32) * a


def debris(c, t, n, seed, life=0.22, spd=(0.55, 1.30), ang0=0.0, spread=0.95,
           x0=TX0 - UWH / 2.0, y0=HITY, up=0.55, size=2):
    """从受击点朝攻击者一侧溅出的衣料碎块（2px 实心块，受重力回落）。"""
    if t < 0.0 or t >= life:
        return
    k = t / life
    rs = np.random.RandomState(seed)
    for i in range(n):
        a = ang0 + rs.uniform(-spread, spread)
        v = rs.uniform(*spd)
        jx, jy = rs.uniform(-2.0, 2.0), rs.uniform(-3.0, 3.0)
        d = v * TILE * (1.0 - (1.0 - k) ** 1.8) * 0.34
        px = x0 + jx + math.cos(a) * d
        py = y0 + jy - math.sin(a) * d * 0.45 - up * TILE * 0.30 * k + 0.34 * TILE * k * k
        if i % 3 == 2:
            base = np.array(TINT, np.float32) * 235.0
        else:
            base = np.array(B.TGT_COL["Y"], np.float32) * 0.92
        chip(c, px, py, np.clip(base, 0, 255), a=0.92 * (1.0 - k) ** 0.7, w=size)


MARK_COL = (255, 250, 232)


def mark_diamond(c, x, y, a=0.95, r=2):
    """小菱形撞痕（3×3 个 2px 块，无辉光、无叠加），只在受击点撑 2–3 帧。"""
    if a <= 0.01:
        return
    for gy in range(-r, r + 1):
        span = r - abs(gy)
        for gx in range(-span, span + 1):
            k = 1.0 - 0.18 * (abs(gx) + abs(gy))
            chip(c, x + gx * 2, y + gy * 2, MARK_COL, a=a * k, w=2)


def mark_bar(c, x, y, a=0.95, L=4, diag=0.5):
    """撞痕条：沿受击方向的一道 2px 粗短划（像被打进去的一条痕）。"""
    if a <= 0.01:
        return
    for j in range(L):
        chip(c, x - j * 2.0, y + j * 2.0 * diag - L * diag, MARK_COL,
             a=a * (1.0 - 0.20 * j), w=2)


def mark_dots(c, x, y, a=0.95, r=3):
    """连击用的三个 2×2 撞点。"""
    if a <= 0.01:
        return
    for dx, dy in ((-r, -r), (r, -1), (-1, r)):
        chip(c, x + dx, y + dy, MARK_COL, a=a, w=2)


def mini_burst(c, x, y, t, life=0.10, n=6, r0=0.045, r1=0.17, col=None, spin=0.3, lw=2):
    """贴着受击点的紧凑短爆：芯 + n 根 4px 细尖，总径约 0.2 格，0.1s 收。"""
    if t < 0.0 or t >= life:
        return
    k = t / life
    a = (1.0 - k) ** 1.1
    col = col or tuple(np.array(TINT, np.float32) * 255.0)
    core = 2 if k < 0.35 else 1
    chip(c, x - core, y - core, MARK_COL if k < 0.45 else col, a=0.95 * a, w=core * 2)
    r_px = (r0 + (r1 - r0) * (1.0 - (1.0 - k) ** 1.7)) * TILE
    for i in range(n):
        ang = spin + i * TAU / n
        for j in range(int(r_px / 2) + 1):
            d = (0.10 * TILE) + j * 2.0
            if d > r_px + 1:
                break
            aa = a * (1.0 - 0.55 * d / max(r_px, 1e-3))
            chip(c, x + math.cos(ang) * d, y + math.sin(ang) * d, col, a=aa, w=lw if j > 0 else 2)


def px_arc(c, cx, cy, r_px, a0, half, col, alpha, thick=2):
    """沿小圆弧摆一串 2px 像素点（像素风擦痕，不用浮点渐变）。"""
    if alpha <= 0.01:
        return
    n = max(8, int(r_px * 2.4 * half))
    for i in range(n):
        ang = a0 - half + 2 * half * (i / (n - 1.0))
        px = cx + math.cos(ang) * r_px
        py = cy + math.sin(ang) * r_px
        chip(c, px, py, col, a=alpha, w=thick)


# ---------------------------------------------------------------- 三版

def burst_dir(c, x, y, t, ang0, life=0.11, n=5, spread=0.62, r0=0.04, r1=0.17, lw=2):
    """朝受击方向（被打飞的一侧）喷出的短尖，不是四周放射的星爆。"""
    if t < 0.0 or t >= life:
        return
    k = t / life
    a = (1.0 - k) ** 1.15
    col = tuple(np.array(TINT, np.float32) * 252.0)
    chip(c, x - 1, y - 1, MARK_COL, a=0.95 * a, w=2)
    r_px = (r0 + (r1 - r0) * (1.0 - (1.0 - k) ** 1.8)) * TILE
    for i in range(n):
        ang = ang0 + (i - (n - 1) / 2.0) * (2 * spread / max(1, n - 1))
        for j in range(int(r_px / 2) + 1):
            d = 0.06 * TILE + j * 2.0
            if d > r_px:
                break
            aa = a * (1.0 - 0.60 * d / max(r_px, 1e-3))
            chip(c, x + math.cos(ang) * d, y + math.sin(ang) * d,
                 col if j > 0 else MARK_COL, a=aa, w=lw if j > 0 else 2)


def fx_A(c, t):
    i = imp(t)
    drop = 0 if i < 0.08 else 2
    extra = 1 if i >= 0.35 else 0
    bite = {r: extra for r in (4, 5, 6, 7, 8)} if extra else {}
    stamp_victim(c, TX0, GY, B.TGT_COL, drop=drop, bite=bite, lean_px=7.0 * i)
    burst_dir(c, TX0 + 1.0, HITY, t, ang0=0.0, life=0.13, n=5, spread=0.75, r1=0.24, lw=2)
    debris(c, t, 6, 101, life=0.22, spd=(0.60, 1.30), ang0=math.pi, spread=0.80,
           x0=TX0 - 14.0, y0=HITY, up=0.60)


def fx_B(c, t):
    i = imp(t)
    stamp_victim(c, TX0, GY, B.TGT_COL, drop=1 if i > 0.45 else 0,
                 bite={5: 1, 6: 1} if i > 0.45 else {}, lean_px=4.5 * i)
    # 斜向破口：一道 2px 粗、8px 长的斜痕，从受击点向左下
    if 0.0 <= t < 0.13:
        k = t / 0.13
        a = 0.95 * (1.0 - k ** 1.3)
        for j in range(7):
            chip(c, TX0 - 6.0 + j * 2.0, HITY + 3.0 - j * 2.4, MARK_COL, a=a * (1 - 0.08 * j), w=2)
    burst_dir(c, TX0 + 1.0, HITY - 2.0, t, ang0=-0.60, life=0.11, n=4, spread=0.45, r1=0.21)
    debris(c, t, 4, 202, life=0.17, spd=(0.50, 1.00), ang0=math.pi, spread=0.55,
           x0=TX0 - 14.0, y0=HITY, up=0.50)


C_HITS = [(0.000, (4, 5), 0.35), (0.070, (6, 7), -0.45), (0.140, (5, 6), 0.75)]


def fx_C(c, t):
    tot = 0.0
    bite = {}
    for h, rows, ang in C_HITS:
        j = imp(t - h, tau=0.048)
        tot += j
        if j > 0.40:
            for r in rows:
                bite[r] = 1
    tot = min(1.0, tot)
    stamp_victim(c, TX0, GY, B.TGT_COL, drop=1 if tot > 0.45 else 0, bite=bite,
                 lean_px=4.5 * tot)
    for hi, (h, rows, ang) in enumerate(C_HITS):
        tt = t - h
        burst_dir(c, TX0 + 1.0, HITY + (hi - 1) * 9.0, tt, ang0=ang, life=0.11,
                  n=3, spread=0.50, r1=0.18)
        debris(c, tt, 3, 300 + hi * 7, life=0.17, spd=(0.50, 1.00), ang0=math.pi,
               spread=0.55, x0=TX0 - 16.0, y0=HITY + (hi - 1) * 9.0, up=0.45)


VARIANTS = {
    "A": dict(title="A · 压陷 · 崩边", gif="受击特效v3_A_压陷崩边.gif", fx=fx_A,
              specs=["身宽 9 格 → 8 格（峰值 → 7 格）后回弹，上半身被打得后仰 6px",
                     "受击侧胸、腹 5 行各打掉 1 格轮廓 → 一个看得见的凹缺口",
                     "朝受击方向喷 5 根 4px 短尖（±40°，总径 0.20 格、0.12s 收），受击点垫 2px 亮芯",
                     "崩出 4 粒 2px 衣料碎屑朝攻击者侧溅，0.20s 落定；全程无整帧亮"]),
    "B": dict(title="B · 擦弧 · 轮廓亮边", gif="受击特效v3_B_擦弧轮廓亮边.gif", fx=fx_B,
              specs=["胸口一道 2px 粗、10px 长的斜向破口（-38°），0.13s 收口",
                     "沿破口方向喷 4 根 4px 短尖（±23°），偏「被斩过」而不是「被炸开」",
                     "身宽掉 1 格、后仰 3.5px，形变比 A 轻",
                     "3 粒碎屑朝攻击者侧溅出"]),
    "C": dict(title="C · 连击 · 三点凹陷", gif="受击特效v3_C_连击三点凹陷.gif", fx=fx_C,
              specs=["0 / 0.07 / 0.14s 三记，分别打在胸·腹·肩三个高度",
                     "每记在对应 2 行打掉 1 格轮廓，单记 48ms 衰减（可连打）",
                     "每记朝各自方向喷 3 根短尖（±26°、0.14 格）+ 3 粒碎屑，三波错峰",
                     "身体只做 3.5px 分段后仰，不做整体大位移"]),
}


def scene(t, kind):
    c = B.TERRAIN.copy()
    dx, up = B.pose_offset("Stagger", t) if t >= 0 else (0.0, 0.0)
    dpx, dpy = dx * TILE, up * TILE
    B.stamp_shadow(c, AX, GY + 1.0, 23, 6)
    B.stamp_shadow(c, TX0 + dpx, GY + 1.0, max(8.0, 23 - 0.10 * dpy), max(2.0, 6 - 0.06 * dpy), 0.72)
    B.stamp_unit(c, AX, GY, B.UNIT_PAT, B.ATK_COL, cell=CELL)
    if kind == "cur":
        B.stamp_unit(c, TX0 + dpx, GY - dpy, B.UNIT_PAT, B.TGT_COL, cell=CELL)
        B.draw_hit_fx(c, t, TINT)
    else:
        VARIANTS[kind]["fx"](c, t)
    im = Image.fromarray(np.clip(c, 0, 255).astype(np.uint8))
    return im.crop(CBOX).resize((CROP_W, CROP_H), Image.LANCZOS)


def frame_for(kind, t, label=True):
    im = scene(t, kind)
    if label:
        d = ImageDraw.Draw(im)
        tag = "现役（胸口一团亮斑）" if kind == "cur" else VARIANTS[kind]["title"]
        col = (236, 232, 224) if kind == "cur" else (242, 196, 84)
        tw = int(d.textlength(tag, font=B._font(B.FONT_BOLD, 13)))
        d.rounded_rectangle([10, 8, 10 + 20 + tw, 34], radius=6, fill=(14, 15, 18))
        d.text((18, 10), tag, font=B._font(B.FONT_BOLD, 13), fill=col)
        d.text((18, 28), "t = %+.3fs" % t, font=B._font(B.FONT_REG, 12), fill=(190, 196, 206))
    return im


def render_gifs():
    times = [T_START + i / float(FPS) for i in range(N_FR)]
    for kind in ("A", "B", "C"):
        frames = [frame_for(kind, t) for t in times]
        B._save_gif(frames, os.path.join(B.HERE, VARIANTS[kind]["gif"]), fps=FPS)
        B._flicker_report(frames, kind)


def build_board(out_path):
    kinds = ["cur", "A", "B", "C"]
    names = {"cur": "现役（效果在命中点，不在人身上）"}
    colw, imgw, imgh = 400, 300, 300
    x0, gap = 26, 16
    Wb = x0 + 4 * (colw + gap) + x0 - gap
    top = 108
    ts = [0.021, 0.083]
    row_gap, lab_h = 14, 232
    Hb = top + 2 * imgh + row_gap + lab_h + 26
    im = Image.new("RGB", (Wb, Hb), B.BG)
    d = ImageDraw.Draw(im)
    d.text((x0, 22), "受击特效 v3 · 三版候选（打在受击者身上 / 13 阶金 / 无闪白）", font=B._font(B.FONT_BLACK, 34), fill=B.WHITE)
    d.text((x0, 68), "攻击者在左、受击者在右；形变、缺口、碎屑一律朝受击方向倒。1 世界格 = 60px，单位本体 45×60px。",
           font=B._font(B.FONT_REG, 17), fill=B.MUTED)
    for ci, kind in enumerate(kinds):
        x = x0 + ci * (colw + gap)
        title = names[kind] if kind == "cur" else VARIANTS[kind]["title"]
        d.text((x + 2, 100), title, font=B._font(B.FONT_BOLD, 20),
               fill=(236, 232, 224) if kind == "cur" else (242, 196, 84))
        for ri, t in enumerate(ts):
            fr = frame_for(kind, t, label=False)
            y = top + 30 + ri * (imgw + row_gap)
            im.paste(fr, (x, y))
            d.rectangle([x - 1, y - 1, x + imgw, y + imgh], outline=(54, 60, 70))
            d.rounded_rectangle([x + 8, y + 8, x + 118, y + 34], radius=5, fill=(14, 15, 18))
            d.text((x + 16, y + 10), "t = %+.3fs" % t, font=B._font(B.FONT_BOLD, 14), fill=(236, 238, 244))
        yb = top + 30 + 2 * imgh + row_gap + 12
        if kind == "cur":
            lines = ["StrikeSpark：Glint 0.52×(0.55→1.15) 格 + 星芒 + 两点溅射，全在命中点",
                     "在人胸口叠出一团 ≈0.6 格大的黄白光斑（差不多把胸盖住）",
                     "人本体不压、不变形、不掉格、无碎屑",
                     "所以读起来像「那里炸了一下」，不像「这个人被打到了」"]
        else:
            lines = VARIANTS[kind]["specs"]
        yy = yb
        for ln in lines:
            yy = B._para(d, x + 2, yy, "· " + ln, B._font(B.FONT_REG, 13), (208, 214, 224), colw - 8, 21) + 3
    foot = ("共性：全部由受击者本体承载（掉格凹陷 / 压缩 / 后仰 / 轮廓亮边 / 2px 碎屑），尺度 ≤0.3 格；"
            "无大圆环、无放射爆炸、无整帧白。")
    d.text((x0, Hb - 28), foot, font=B._font(B.FONT_REG, 13), fill=(130, 136, 148))
    im.save(out_path)
    print("wrote", os.path.relpath(out_path, B.REPO), im.size)


def main():
    render_gifs()
    build_board(os.path.join(B.HERE, "受击特效v3_三版对照板.png"))


if __name__ == "__main__":
    main()