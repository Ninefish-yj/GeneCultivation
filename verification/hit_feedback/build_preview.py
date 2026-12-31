#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
受击反馈（现役）预览生成器 —— 纯预览，不参与构建/打包。

按 vm 主线实码数值复刻「现在的受击反馈」：
  1) 平A 接触演出 StrikeSpark（Code/Combat/Fx/StrikeSpark.cs）
       Glint 48×48 漫画锐芒 · 0.52 格 × size 0.55→1.15 · 0.20s · α0.95→0 · Additive
       HitStars 9/13/17 三帧@15fps · 0.70 格 × size 0.70→1.35 · 0.24s · 随机角 · α0.85→0
       Sparks ×2 5 帧（菱形 5/7/9 → 长条 3×9 / 5×13）· 0.34 格 × size 0.50→0.10 · 0.22s
             初速 2.2 格/s、Drag 1.6 · α0.90→0；全程用 TierTint.Of(阶位)
  2) 受击三档姿态 CombatImpactPose（Fluster / Stagger / Launch，位移写 move_jump_offset）
  3) 顿帧 / 震屏 CombatHitStop（Stagger 0.04s / Launch 0.075s；震屏 0.10/0.18, 0.02, 1.2/2.4）

形状函数照抄 CombatFxArt.Shapes.cs（Star5At / Diamond / Bar / MangaGlintAt / AngDelta），
着色照抄 CombatFxArt.Shading.cs（SmallShadePixel / CelLinePixel），
尺寸/透明度/运动照抄 CombatFxCore.Tick.cs（k=Age/Life，size=lerp(Size0,Size1,k)，Grad 三段线性）。

用法： python3 verification/hit_feedback/build_preview.py
产物（同目录）：
  受击反馈_现役_平A接触特效_13阶金.gif
  受击反馈_三档受击姿态_对照.gif
  受击反馈_现役_对照板.png
"""
import math
import os
import shutil
import subprocess
import tempfile

import numpy as np
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
FONT_REG = "/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc"
FONT_BOLD = "/usr/share/fonts/opentype/noto/NotoSansCJK-Bold.ttc"
FONT_BLACK = "/usr/share/fonts/opentype/noto/NotoSansCJK-Black.ttc"

W, H = 600, 400
TILE = 60.0                       # 1 世界格 = 60px（放大镜，方便看清）
FPS = 20
GY = 292.0                        # 地面（脚底）
AX = 252.0                        # 攻击者中心 x
TX0 = 351.0                       # 被击者中心 x（命中点 = 其胸口）
HX, HY = TX0, GY - 32.0           # 接触点（目标 current_position 示意）

TINT_GOLD = (1.0, 0.85, 0.25)     # TierTint.Of(>=13)
STAR_ROT = 23.0                   # UnityEngine.Random.Range(0, 360) 的一个抽样

POSE = {
    "Fluster": dict(px=0.06, py=0.03, dur=0.12, wait=0.040, bounce=False, rise=0.0, hang=0.0),
    "Stagger": dict(px=0.22, py=0.05, dur=0.20, wait=0.050, bounce=True,  rise=0.28, hang=0.0),
    "Launch":  dict(px=0.55, py=0.42, dur=0.46, wait=0.060, bounce=True,  rise=0.0, hang=0.22),
}


def clamp01(x):
    return 0.0 if x < 0.0 else (1.0 if x > 1.0 else x)


def lerp(a, b, t):
    return a + (b - a) * t


def p_lerp(a, b, t):
    c = clamp01(t)
    return a + (b - a) * c


# ---------------------------------------------------------------- 形状（照抄 Shapes.cs）

def _ang_delta(ang, base):
    d = ang - base
    while d > math.pi:
        d -= 2 * math.pi
    while d < -math.pi:
        d += 2 * math.pi
    return d


def _smoothstep(t):
    t = clamp01(t)
    return t * t * (3 - 2 * t)


def star5_mask(w, h, r):
    m = np.zeros((h, w), np.float32)
    cx, cy = (w - 1) * 0.5, (h - 1) * 0.5
    for y in range(h):
        for x in range(w):
            dx, dy = x - cx, y - cy
            dist = math.sqrt(dx * dx + dy * dy)
            if dist > r:
                continue
            theta = math.atan2(dy, dx) + math.pi / 2
            sector = theta % (math.pi * 2 / 5)
            if sector > math.pi / 5:
                sector -= math.pi * 2 / 5
            if sector < -math.pi / 5:
                sector += math.pi * 2 / 5
            rad = r * (0.62 + 0.38 * (1 - abs(sector) / (math.pi / 5)))
            if dist <= rad:
                m[y, x] = 1.0
    return m


def diamond_mask(w, h, t):
    m = np.zeros((h, w), np.float32)
    for y in range(h):
        for x in range(w):
            dx = abs(x - (w - 1) * 0.5)
            dy = abs(y - (h - 1) * 0.5)
            m[y, x] = clamp01(t + 0.5 - (dx + dy))
    return m


def bar_mask(w, h, half):
    m = np.zeros((h, w), np.float32)
    for y in range(h):
        for x in range(w):
            dx = x - (w - 1) * 0.5
            dy = y - (h - 1) * 0.5
            ux = (dx + dy) * 0.7071
            uy = (-dx + dy) * 0.7071
            ln = (max(w, h) - 1) * 0.5
            if abs(uy) > ln * 0.98:
                continue
            m[y, x] = clamp01(half + 0.5 - abs(ux))
    return m


def manga_glint_mask(w=48, h=48):
    m = np.zeros((h, w), np.float32)
    cx = cy = (w - 1) * 0.5
    R = (w - 1) * 0.5
    for y in range(h):
        for x in range(w):
            dx, dy = x - cx, y - cy
            dist = math.sqrt(dx * dx + dy * dy)
            if dist > R:
                continue
            ang = math.atan2(dy, dx)
            a = 0.0
            for i in range(4):
                da = abs(_ang_delta(ang, i * math.pi * 0.5))
                taper = 0.075 * (0.30 + 0.70 * (1 - dist / R))
                if taper <= 1e-4 or da > taper:
                    continue
                radial = _smoothstep(1 - dist / R)
                a = max(a, (1 - da / taper) * radial)
            for i in range(4):
                da = abs(_ang_delta(ang, (i + 0.5) * math.pi * 0.5))
                taper = 0.055 * (0.25 + 0.75 * (1 - dist / (R * 0.58)))
                if taper <= 1e-4 or da > taper:
                    continue
                a = max(a, (1 - da / taper) * 0.55)
            a = max(a, clamp01(1 - dist / (R * 0.14)))
            a = max(a, 0.22 * clamp01(1 - dist / (R * 0.50)))
            m[y, x] = clamp01(a)
    return m


# ---------------------------------------------------------------- 着色（照抄 Shading.cs）

def shade_small(mask):
    """SmallShadePixel（w<32）：返回 (alpha, rgb)。"""
    h, w = mask.shape
    a = mask
    ys, xs = np.mgrid[0:h, 0:w].astype(np.float32)
    cx, cy = (w - 1) * 0.5, (h - 1) * 0.5
    max_r = max(1.0, min(cx, cy))
    dx = (xs - cx) / max_r
    dy = (ys - cy) / max_r
    r = np.clip(np.sqrt(dx * dx + dy * dy), 0, 1)
    core = 1.26 + (0.90 - 1.26) * r
    rim = np.clip(1 - np.abs(a - 0.55) / 0.2, 0, 1) * 0.5
    edge = np.array([[ _smoothstep(np.clip((rr - 0.55) / 0.45, 0, 1)) for rr in row] for row in r],
                    np.float32) * 0.14
    grain = (((xs * 13 + ys * 7).astype(np.int32) & 7) / 7.0 - 0.5) * 0.05
    lum = np.clip(core + rim + edge + grain, 0.70, 1.5)
    rgb = np.stack([np.clip(lum, 0, 2), np.clip(lum - edge * 0.55, 0, 2), np.clip(lum + edge, 0, 2)], -1)
    a2 = np.where(a <= 0.004, 0.0, a)
    return a2.astype(np.float32), rgb.astype(np.float32)


def shade_cel_line(mask):
    """CelLinePixel（glint 48×48 走线稿路径）：返回 (alpha, rgb)。"""
    h, w = mask.shape
    a = mask
    ys, xs = np.mgrid[0:h, 0:w].astype(np.float32)
    cx, cy = (w - 1) * 0.5, (h - 1) * 0.5
    max_r = max(1.0, min(cx, cy))
    dx = (xs - cx) / max_r
    dy = (ys - cy) / max_r
    r = np.clip(np.sqrt(dx * dx + dy * dy), 0, 1)
    tone = 1.36 + (1.10 - 1.36) * r
    tone = np.where(r < 0.12, 1.54, tone)
    grain = (((xs * 13 + ys * 7).astype(np.int32) & 7) / 7.0 - 0.5) * 0.03
    lum = tone + grain
    warm = np.clip((tone - 1.10) / (1.54 - 1.10), 0, 1)
    rgb = np.stack([
        np.clip(lum * (0.95 + 0.09 * warm), 0, 2),
        np.clip(lum * (0.97 + 0.03 * warm), 0, 2),
        np.clip(lum * (1.06 - 0.10 * warm), 0, 2)], -1)
    a2 = np.where(a <= 0.004, 0.0, a)
    return a2.astype(np.float32), rgb.astype(np.float32)


# ---------------------------------------------------------------- 精灵

GLINT_A = manga_glint_mask(48, 48)
GLINT_SPR = shade_cel_line(GLINT_A)
STAR_FRAMES = [(9, 4.2), (13, 6.1), (17, 8.0)]
STAR_SPRS = [shade_small(star5_mask(s, s, r)) for s, r in STAR_FRAMES]
SPARK_DEF = [(5, 5, ("d", 1.6)), (7, 7, ("d", 2.4)), (9, 9, ("d", 3.2)),
             (3, 9, ("b", 0.9)), (5, 13, ("b", 1.5))]
SPARK_SPRS = []
for sw, sh, (kind, val) in SPARK_DEF:
    mk = diamond_mask(sw, sh, val) if kind == "d" else bar_mask(sw, sh, val)
    SPARK_SPRS.append(shade_small(mk))


def _sample(alpha, rgb, tx, ty, valid):
    h, w = alpha.shape
    tx = np.clip(tx, 0, w - 1)
    ty = np.clip(ty, 0, h - 1)
    return alpha[ty, tx] * valid, rgb[ty, tx] * valid[..., None]


def blit(canvas, spr, cx, cy, width_px, color, alpha_mul, rot_deg=0.0, additive=True, ss=3):
    """把带 alpha 的精灵按 width_px（纹理全部宽度）贴到 canvas(float 0..255)。"""
    if alpha_mul <= 0.002 or width_px <= 0.2:
        return
    alpha, rgb = spr
    h, w = alpha.shape
    w_px = width_px
    sc = w_px / float(w)
    rad = math.radians(rot_deg)
    cs, sn = math.cos(rad), math.sin(rad)
    half = int(math.ceil(w_px * 0.72)) + 2
    x0 = max(0, int(cx - half)); x1 = min(canvas.shape[1], int(cx + half) + 1)
    y0 = max(0, int(cy - half)); y1 = min(canvas.shape[0], int(cy + half) + 1)
    if x0 >= x1 or y0 >= y1:
        return
    ys, xs = np.mgrid[y0:y1, x0:x1].astype(np.float32)
    acc_a = np.zeros((y1 - y0, x1 - x0), np.float32)
    acc_c = np.zeros((y1 - y0, x1 - x0, 3), np.float32)
    offs = [(i + 0.5) / ss - 0.5 for i in range(ss)]
    col = np.array(color, np.float32)
    for oy in offs:
        for ox in offs:
            lx = xs + ox - cx
            ly = ys + oy - cy
            ux = lx * cs - ly * sn
            uy = lx * sn + ly * cs
            tx = np.floor(ux / sc + (w - 1) * 0.5 + 0.5).astype(np.int32)
            ty = np.floor(uy / sc + (h - 1) * 0.5 + 0.5).astype(np.int32)
            valid = ((tx >= 0) & (tx < w) & (ty >= 0) & (ty < h)).astype(np.float32)
            a, c = _sample(alpha, rgb, tx, ty, valid)
            acc_a += a
            acc_c += c * a[..., None]
    n = float(ss * ss)
    acc_a *= alpha_mul / n
    acc_c *= alpha_mul / n
    sub = canvas[y0:y1, x0:x1]
    if additive:
        sub += acc_c * col[None, None, :] * 255.0
    else:
        sub[:] = sub * (1 - acc_a[..., None]) + acc_c * col[None, None, :] * 255.0


# ---------------------------------------------------------------- 地形与单位

def _terrain():
    rs = np.random.RandomState(20261226)
    bw, bh = W // 2, H // 2
    base = np.array([92, 142, 68], np.float32)
    low = rs.rand(14, 11).astype(np.float32)
    low = np.array(Image.fromarray((low * 255).astype(np.uint8)).resize((bw, bh), Image.BICUBIC),
                   np.float32) / 255.0 - 0.5
    grain = (rs.rand(bh, bw).astype(np.float32) - 0.5) * 11.0
    t = base[None, None, :] + (low * 24.0)[..., None] + grain[..., None] * np.array([0.7, 1.0, 0.6], np.float32)
    h = rs.rand(bh, bw)
    t[h < 0.020] -= np.array([20, 24, 14], np.float32)
    t[h > 0.987] += np.array([18, 14, 6], np.float32)
    t = np.clip(t, 0, 255).astype(np.uint8)
    im = Image.fromarray(t).resize((W, H), Image.NEAREST)
    return np.asarray(im, np.float32)


TERRAIN = _terrain()

UNIT_PAT = [
    "..HHHHH..",
    ".HHHHHHH.",
    ".HfffffH.",
    ".HfefefH.",
    "..HfffH..",
    ".GGGGGGG.",
    "GGYGYGYGG",
    "GGGGGGGGG",
    "GGGGGGGGG",
    ".GLLLLLG.",
    "..LL.LL..",
    "..LL.LL..",
]
ATK_COL = {"H": (46, 32, 24), "f": (242, 208, 162), "e": (28, 22, 22),
           "G": (150, 34, 28), "Y": (236, 190, 84), "L": (64, 42, 30)}
TGT_COL = {"H": (40, 34, 40), "f": (232, 198, 154), "e": (28, 22, 22),
           "G": (86, 108, 146), "Y": (154, 176, 204), "L": (48, 44, 56)}


def stamp_unit(canvas, cx_feet, cy_feet, pat=UNIT_PAT, cols=ATK_COL, cell=4):
    h, w = len(pat), len(pat[0])
    x0 = int(round(cx_feet - w * cell / 2.0))
    y0 = int(round(cy_feet - h * cell))
    for r, row in enumerate(pat):
        for c, ch in enumerate(row):
            col = cols.get(ch)
            if col is None:
                continue
            canvas[y0 + r * cell:y0 + (r + 1) * cell, x0 + c * cell:x0 + (c + 1) * cell] = col


def stamp_shadow(canvas, cx, cy, rx=20.0, ry=5.0, k=0.72):
    ys, xs = np.mgrid[0:canvas.shape[0], 0:canvas.shape[1]].astype(np.float32)
    m = ((xs - cx) / rx) ** 2 + ((ys - cy) / ry) ** 2 <= 1.0
    canvas[m] *= k


# ---------------------------------------------------------------- 姿态（照抄 CombatImpactPose.Tick）

def pose_offset(level, t):
    """返回 (dx 右, dy 上)，单位=格。t 为命中后秒数。"""
    p = POSE[level]
    tau = t - p["wait"]
    if tau <= 0.0:
        return 0.0, 0.0
    if tau >= p["dur"]:
        return 0.0, 0.0
    timer = p["dur"] - tau
    tt = clamp01(timer / p["dur"])
    hh = p["hang"]
    if hh <= 0.0 and p["rise"] > 0.0 and tt > 1.0 - p["rise"]:
        u = clamp01((1.0 - tt) / p["rise"])
        k = 1.0 - (1.0 - u) ** 2.2
    elif tt < 1.0 - 2.0 * hh:
        u = tt / max(0.001, 1.0 - 2.0 * hh)
        k = 1.0 - (1.0 - u) ** 2.0
    elif tt < 1.0 - hh:
        u = (tt - (1.0 - 2.0 * hh)) / max(0.001, hh)
        k = 1.0 - 0.06 * math.sin(u * math.pi)
    else:
        u = (tt - (1.0 - hh)) / max(0.001, hh)
        k = 1.0 - u * u
    x = p["px"] * k
    y = p["py"] * k
    if p["bounce"] and tt >= 0.88 and hh <= 0.0:
        b = (tt - 0.88) / 0.12
        y -= 0.05 * (1.0 - b)
        x += p["px"] * 0.2 * (1.0 - b)
    return x, y


# ---------------------------------------------------------------- 平A 接触特效（照抄 StrikeSpark）

GLINT_LIFE, GLINT_BASE, GLINT_S0, GLINT_S1, GLINT_A = 0.20, 0.52, 0.55, 1.15, 0.95
STAR_LIFE, STAR_BASE, STAR_S0, STAR_S1, STAR_A = 0.24, 0.70, 0.70, 1.35, 0.85
SPARK_LIFE, SPARK_BASE, SPARK_S0, SPARK_S1, SPARK_A = 0.22, 0.34, 0.50, 0.10, 0.90
SPARK_DRAG = 1.6
DIRV = (1.0, 0.0)  # 目标 − 施法者（水平）

SPARK_SEEDS = [dict(p0=(-2.6, -2.2), side=-0.26), dict(p0=(2.4, 2.6), side=0.30)]


def spark_pos(t, seed):
    vw = ((DIRV[1] * seed["side"] + DIRV[0] * 0.55) * 2.2,
          (-DIRV[0] * seed["side"] + DIRV[1] * 0.55) * 2.2)  # 格/秒（world y 向上）
    pos = np.array([seed["p0"][0], seed["p0"][1]], np.float32)  # px
    vel = np.array([vw[0] * TILE, -vw[1] * TILE], np.float32)
    dt = 1.0 / 240.0
    n = int(round(t / dt))
    for _ in range(n):
        pos += vel * dt
        vel *= math.exp(-SPARK_DRAG * dt)
    return HX + float(pos[0]), HY + float(pos[1])


def draw_hit_fx(c, t, tint):
    if t < 0.0:
        return
    # 1) Glint 接触白点
    if t < GLINT_LIFE:
        k = t / GLINT_LIFE
        size = p_lerp(GLINT_S0, GLINT_S1, k)
        blit(c, GLINT_SPR, HX, HY, GLINT_BASE * size * TILE, tint, GLINT_A * (1 - k))
    # 2) 星芒（3 帧 @15fps）
    if t < STAR_LIFE:
        k = t / STAR_LIFE
        fi = min(int(t * 15.0), 2)
        fw = STAR_FRAMES[fi][0] / 9.0
        size = p_lerp(STAR_S0, STAR_S1, k)
        blit(c, STAR_SPRS[fi], HX, HY, STAR_BASE * size * fw * TILE, tint, STAR_A * (1 - k), STAR_ROT)
    # 3) 两点溅射
    if t < SPARK_LIFE:
        k = t / SPARK_LIFE
        fi = min(int(t * 15.0), 4)
        sw, sh, _ = SPARK_DEF[fi]
        size = p_lerp(SPARK_S0, SPARK_S1, k)
        w_px = SPARK_BASE * size * (sw / 5.0) * TILE
        for seed in SPARK_SEEDS:
            sx, sy = spark_pos(t, seed)
            blit(c, SPARK_SPRS[fi], sx, sy, w_px, tint, SPARK_A * (1 - k))


def draw_main(t_hit, tint=TINT_GOLD, pose="Stagger"):
    c = TERRAIN.copy()
    dx_t, up_t = pose_offset(pose, t_hit) if t_hit >= 0 else (0.0, 0.0)
    dpx, dpy = dx_t * TILE, up_t * TILE
    stamp_shadow(c, AX, GY + 1.0, 23, 6)
    stamp_shadow(c, TX0 + dpx, GY + 1.0, 23 - 0.10 * dpy, max(2.0, 6 - 0.06 * dpy), 0.72)
    stamp_unit(c, AX, GY, UNIT_PAT, ATK_COL, cell=5)
    stamp_unit(c, TX0 + dpx, GY - dpy, UNIT_PAT, TGT_COL, cell=5)
    draw_hit_fx(c, t_hit, tint)
    return Image.fromarray(np.clip(c, 0, 255).astype(np.uint8))


# ---------------------------------------------------------------- 三档姿态三格对照

PW, PH = 240, 230
PTILE = 52.0
PGY = 196.0


def _panel_bg():
    rs = np.random.RandomState(7)
    base = np.array([34, 38, 44], np.float32)
    g = (rs.rand(PH, PW).astype(np.float32) - 0.5) * 6.0
    t = base[None, None, :] + g[..., None]
    # 地面草带
    t[int(PGY) - 2:, :, :] = np.array([58, 78, 48], np.float32) + g[int(PGY) - 2:, :, None] * 1.2
    t[int(PGY) - 2:int(PGY), :, :] += 10
    # 1 格刻度
    for i in range(0, PW, int(PTILE)):
        t[int(PGY) + 4:int(PGY) + 10, i:i + 1, :] = np.array([120, 128, 110], np.float32)
    return t


PANEL_BG = _panel_bg()
PANELS = [
    ("Fluster", "轻颤 Fluster", "0.06 格 · 0.12s · 延迟 0.04s · 无顿帧", (150, 168, 190)),
    ("Stagger", "后仰 Stagger", "0.22 格 · 0.20s · 顿帧 0.04s + 轻震屏", (236, 170, 80)),
    ("Launch", "击飞 Launch", "0.55 格 ↑0.42 · 0.46s · 顿帧 0.075s + 震屏", (236, 96, 76)),
]


def draw_pose_panel(level, t):
    c = PANEL_BG.copy()
    cx = PW * 0.29
    dx, up = pose_offset(level, t) if t >= 0 else (0.0, 0.0)
    dpx, dpy = dx * PTILE, up * PTILE
    # 原位虚框（未受击时的站位，便于看位移）
    gx0, gy0 = int(round(cx - 18)), int(round(PGY - 48))
    for i in range(36):
        if (i // 4) % 2 == 0:
            for yy_ in (gy0, gy0 + 47):
                if 0 <= gx0 + i < PW and 0 <= yy_ < PH:
                    c[yy_, gx0 + i] = c[yy_, gx0 + i] * 0.35 + np.array([120, 128, 142], np.float32) * 0.65
    for j in range(48):
        if (j // 4) % 2 == 0:
            for xx_ in (gx0, gx0 + 35):
                if 0 <= xx_ < PW and 0 <= gy0 + j < PH:
                    c[gy0 + j, xx_] = c[gy0 + j, xx_] * 0.35 + np.array([120, 128, 142], np.float32) * 0.65
    stamp_shadow(c, cx + dpx, PGY + 4, 17 - 0.10 * dpy, max(1.5, 4.5 - 0.055 * dpy), 0.52)
    stamp_unit(c, cx + dpx, PGY, UNIT_PAT, TGT_COL, cell=4)
    # 峰值参照虚线与「起手原位」细线
    pk_x = cx + POSE[level]["px"] * PTILE
    ys, xs = np.mgrid[0:PH, 0:PW]
    dash = (ys > 78) & (ys < PGY - 54) & ((ys // 6) % 2 == 0) & (np.abs(xs - pk_x) < 0.7)
    c[dash] = c[dash] * 0.45 + np.array([236, 190, 84], np.float32) * 0.55
    return c


def render_pose_gif(out_path):
    names = [p[0] for p in PANELS]
    times = [-0.05 + 0.05 * i for i in range(14)]  # -0.05 .. 0.60
    frames = []
    for t in times:
        row = np.concatenate([draw_pose_panel(n, t) for n in names], axis=1)
        img = Image.fromarray(np.clip(row, 0, 255).astype(np.uint8))
        d = ImageDraw.Draw(img)
        for i, (lv, title, sub, col) in enumerate(PANELS):
            x = i * PW
            if i > 0:
                d.line([x, 0, x, PH], fill=(52, 58, 66))
            d.text((x + 14, 12), title, font=_font(FONT_BOLD, 20), fill=col)
            d.text((x + 14, 40), sub, font=_font(FONT_REG, 11), fill=(150, 156, 166))
        # 底部时间条（0→0.56s）
        T0, T1 = -0.05, 0.60
        for i, (lv, title, sub, col) in enumerate(PANELS):
            x = i * PW
            bx0, bx1, by = x + 14, x + PW - 14, PH - 18
            d.line([bx0, by, bx1, by], fill=(70, 76, 86), width=2)
            for tt, cc in [(0.0, (120, 126, 136))]:
                px = bx0 + (tt - T0) / (T1 - T0) * (bx1 - bx0)
                d.ellipse([px - 2, by - 2, px + 2, by + 2], fill=cc)
            p = POSE[lv]
            for a, b in [(p["wait"], p["wait"] + p["dur"])]:
                xa = bx0 + (a - T0) / (T1 - T0) * (bx1 - bx0)
                xb = bx0 + (b - T0) / (T1 - T0) * (bx1 - bx0)
                d.line([xa, by, xb, by], fill=col, width=3)
            px = bx0 + (t - T0) / (T1 - T0) * (bx1 - bx0)
            d.polygon([(px, by - 8), (px - 5, by - 15), (px + 5, by - 15)], fill=(245, 245, 240))
        frames.append(img)
    _save_gif(frames, out_path)
    _flicker_report(frames, "pose3")
    return frames


# ---------------------------------------------------------------- 工具

def _font(path, sz):
    try:
        return ImageFont.truetype(path, sz)
    except Exception:
        return ImageFont.load_default()


def _save_gif(frames, path, fps=FPS):
    tmp = tempfile.mkdtemp(prefix="hitfb_")
    try:
        for i, im in enumerate(frames):
            im.save(os.path.join(tmp, "f_%04d.png" % i))
        vf = "split[a][b];[a]palettegen=max_colors=192:stats_mode=full[p];[b][p]paletteuse=dither=none"
        subprocess.run(["ffmpeg", "-y", "-v", "error", "-framerate", str(fps),
                        "-i", os.path.join(tmp, "f_%04d.png"), "-vf", vf, "-loop", "0", path], check=True)
    finally:
        shutil.rmtree(tmp, ignore_errors=True)


def _flicker_report(frames, tag=""):
    vals = []
    for im in frames:
        g = np.asarray(im.convert("L").resize((16, 9), Image.BOX), np.float32)
        vals.append(float(g.mean()))
    v = np.array(vals)
    d = np.abs(np.diff(v))
    print("[%s] frames=%d  mean_luma=%.1f..%.1f  max|dL|=%.2f  count(>2)=%d  >6=%d"
          % (tag, len(v), v.min(), v.max(), d.max(), int((d > 2).sum()), int((d > 6).sum())))


# ---------------------------------------------------------------- 对照板

BG = (18, 19, 23)
CARD = (28, 31, 37)
BORDER = (52, 58, 68)
WHITE = (238, 241, 246)
MUTED = (154, 162, 174)
DIM = (120, 128, 140)
GOLD = (242, 196, 84)


def _spr_img(spr, scale, tint, bg=(13, 14, 17)):
    alpha, rgb = spr
    h, w = alpha.shape
    c = np.zeros((h, w, 3), np.float32) + np.array(bg, np.float32)
    c += rgb * np.array(tint, np.float32)[None, None, :] * alpha[..., None] * 255.0
    c = np.clip(c, 0, 255).astype(np.uint8)
    im = Image.fromarray(c).resize((w * scale, h * scale), Image.NEAREST)
    return im


def _text_wrap(draw, text, font, max_w):
    lines, cur = [], ""
    for ch in text:
        if draw.textlength(cur + ch, font=font) > max_w:
            lines.append(cur)
            cur = ch
        else:
            cur += ch
    if cur:
        lines.append(cur)
    return lines


def _para(draw, x, y, text, font, fill, max_w, lh):
    for ln in _text_wrap(draw, text, font, max_w):
        draw.text((x, y), ln, font=font, fill=fill)
        y += lh
    return y


def _card(draw, x0, y0, x1, y1, title):
    draw.rounded_rectangle([x0, y0, x1, y1], radius=10, fill=CARD, outline=BORDER)
    draw.text((x0 + 18, y0 + 12), title, font=_font(FONT_BOLD, 21), fill=WHITE)


def _timeline_panel(draw, x, y, w, h, base, s0, s1, life, alpha, frame_factor=None):
    """单个特效的 尺寸/透明度 曲线（0..life）。"""
    draw.rounded_rectangle([x, y, x + w, y + h], radius=6, fill=(21, 23, 28), outline=(44, 50, 58))
    px0, px1 = x + 44, x + w - 14
    py_top, py_bot = y + 26, y + h - 24
    # 轴
    draw.line([px0, py_bot, px1, py_bot], fill=(70, 76, 86))
    draw.line([px0, py_top, px0, py_bot], fill=(70, 76, 86))
    # y 轴刻度（格）
    ymax = max(s1, s0) * 1.08
    for gv in (0.0, round(ymax / 2, 2), round(ymax, 2)):
        yy = py_bot - gv / ymax * (py_bot - py_top)
        draw.line([px0, yy, px1, yy], fill=(38, 42, 49))
        draw.text((x + 6, yy - 8), "%.2f格" % gv, font=_font(FONT_REG, 10), fill=DIM)
    # size 曲线
    pts = []
    n = 60
    for i in range(n + 1):
        k = i / float(n)
        t = k * life
        size = p_lerp(s0, s1, k)
        ff = 1.0
        if frame_factor is not None:
            fi = min(int(t * 15.0), len(frame_factor) - 1)
            ff = frame_factor[fi]
        pts.append((px0 + k * (px1 - px0), py_bot - (base * size * ff) / ymax * (py_bot - py_top)))
    draw.line(pts, fill=(255, 214, 102), width=2)
    # alpha 曲线（归一化到同图 0..1 映射 底部→顶）
    apts = []
    for i in range(n + 1):
        k = i / float(n)
        a = alpha * (1 - k)
        apts.append((px0 + k * (px1 - px0), py_bot - a * (py_bot - py_top)))
    for i in range(0, len(apts) - 1, 2):
        draw.line([apts[i], apts[i + 1]], fill=(120, 200, 255), width=2)
    draw.text((px1 - 56, py_bot + 4), "%.0fms" % (life * 1000), font=_font(FONT_REG, 10), fill=DIM)
    draw.text((px0 + 4, py_bot + 4), "0", font=_font(FONT_REG, 10), fill=DIM)


def build_board(out_path):
    BW_, BH_ = 1600, 1104
    im = Image.new("RGB", (BW_, BH_), BG)
    d = ImageDraw.Draw(im)
    f13, f14, f15 = _font(FONT_REG, 13), _font(FONT_REG, 14), _font(FONT_REG, 15)

    # ---------------- 标题
    d.text((40, 24), "《基因修炼》现役受击反馈 · 预览对照板", font=_font(FONT_BLACK, 36), fill=WHITE)
    d.text((40, 76), "按实码数值复刻：平A 接触演出 StrikeSpark · 受击三档姿态 CombatImpactPose · 顿帧/震屏 CombatHitStop · 无闪白",
           font=_font(FONT_REG, 18), fill=MUTED)
    d.text((BW_ - 250, 30), "1 格 = 60px｜示意像素小人", font=f14, fill=DIM)
    d.text((BW_ - 250, 52), "单位：格（world tiles）", font=f14, fill=DIM)

    # ---------------- 卡片 1：接触特效
    _card(d, 36, 112, BW_ - 36, 496,
          "① 平A 接触特效 · StrikeSpark（命中瞬间落在接触点；只对已绑定图鉴身份的施法者生效，施法者 0.25s 节流，命中点需在屏内 0.4 边距）")
    px0, py0, pw, ph = 56, 166, 700, 310
    d.rounded_rectangle([px0, py0, px0 + pw, py0 + ph], radius=8, fill=(13, 14, 17), outline=(40, 44, 52))
    f12s = _font(FONT_REG, 12)
    # Glint（左列）
    d.text((px0 + 16, py0 + 10), "Glint 48×48｜0.20s", font=f12s, fill=MUTED)
    d.text((px0 + 16, py0 + 26), "0.52×(0.55→1.15) 格｜α0.95→0", font=f12s, fill=MUTED)
    im.paste(_spr_img(GLINT_SPR, 4, TINT_GOLD), (px0 + 16, py0 + 54))
    d.text((px0 + 16, py0 + 54 + 190), "漫画锐芒（线稿带芯）· Additive", font=_font(FONT_REG, 11), fill=DIM)
    # Stars（右列上）
    xs = px0 + 222
    d.text((xs, py0 + 10), "HitStars 9/13/17 三帧@15fps｜0.24s", font=f12s, fill=MUTED)
    d.text((xs, py0 + 26), "0.70×(0.70→1.35) 格｜α0.85→0", font=f12s, fill=MUTED)
    sx = xs
    base_y = py0 + 150
    for idx, spr in enumerate(STAR_SPRS):
        si = _spr_img(spr, 6, TINT_GOLD)
        im.paste(si, (sx, base_y - si.height))
        d.text((sx + 2, base_y + 4), "%dpx 帧%d" % (STAR_FRAMES[idx][0], idx + 1), font=_font(FONT_REG, 11), fill=DIM)
        sx += si.width + 16
    # Sparks（右列下）
    d.text((xs, py0 + 184), "Sparks ×2｜5 帧：菱形 5/7/9 → 长条 3×9、5×13", font=f12s, fill=MUTED)
    d.text((xs, py0 + 200), "0.34×(0.50→0.10) 格｜0.22s｜α0.90→0", font=f12s, fill=MUTED)
    sx = xs
    base_y2 = py0 + 276
    for idx, spr in enumerate(SPARK_SPRS):
        si = _spr_img(spr, 5, TINT_GOLD)
        im.paste(si, (sx, base_y2 - si.height))
        d.text((sx, base_y2 + 4), "%d×%d" % (SPARK_DEF[idx][0], SPARK_DEF[idx][1]), font=_font(FONT_REG, 11), fill=DIM)
        sx += max(si.width, 30) + 16
    # 右侧文字
    tx, ty, tw = 780, 170, BW_ - 36 - 22 - 780
    lines = [
        "· Glint 接触白点：0.52 格 × size(0.55→1.15) = 0.29→0.60 格；寿命 0.20s；α 0.95→0 线性；Top+8 叠加",
        "· HitStars 星芒：9→13→17 三帧 @15fps（帧宽再 ×1.0 / 1.44 / 1.89）；0.70 格 × size(0.70→1.35)；0.24s；随机角度；α 0.85→0；Top+8",
        "· Sparks ×2 溅射：5 帧随龄切换；0.34 格 × size(0.50→0.10)；0.22s；初速 2.2 格/s（沿命中向 0.55 + 侧偏 ±0.35）；阻力 1.6；α 0.90→0；Top+9",
        "· 命中点 = 目标 current_position；方向 = 目标 − 施法者；三层全部 Additive，颜色 = TierTint.Of(施法者阶位)",
        "· Snap=true 按贴图像素格对齐；任一方死亡不触发；位置/角度/偏移用 UnityEngine.Random 抽样",
    ]
    for ln in lines:
        ty = _para(d, tx, ty, ln, f15, (216, 222, 232), tw, 24) + 10

    # ---------------- 卡片 2：三档姿态
    _card(d, 36, 510, BW_ - 36, 830,
          "② 受击三档姿态 · CombatImpactPose.OnHit（所有进入 Actor.getHit 的命中统一入口；至少一方是修行者才生效）")
    lx, ly, lw = 58, 556, 700
    lines2 = [
        "· 定级：hpPct = 最终伤害 / 最大血；diff = 攻方阶 − 受方阶",
        "· Launch 击飞：hpPct ≥ 25% 或 diff ≥ 3（被击方高 ≥2 阶 → 降 Stagger；高 ≥1 阶 50% 降）",
        "· Stagger 后仰：hpPct ≥ 6% 或 diff ≥ 1　｜　Fluster 轻颤：hpPct ≥ 1.2%；再低 → 无姿态",
        "· 同目标 0.07s 去抖（AoE 多段自动合并）；位移增量写 move_jump_offset，结束原样拿回",
    ]
    for ln in lines2:
        ly = _para(d, lx, ly, ln, f14, (216, 222, 232), lw, 24) + 6
    rows = [
        ("轻颤 Fluster", "0.06 格 →｜↑0.03 格｜0.12s｜延迟 0.040s｜无回弹", "0.06格", 0.06 / 0.55, (150, 168, 190)),
        ("后仰 Stagger", "0.22 格 →｜↑0.05 格｜0.20s｜延迟 0.050s｜前 28% 冲峰值→回落，落地再沉", "0.22格", 0.22 / 0.55, (236, 170, 80)),
        ("击飞 Launch", "0.55 格 →｜↑0.42 格｜0.46s｜延迟 0.060s｜末 22% 悬停→落；滞空连击可接力 ≤2", "0.55格", 1.0, (236, 96, 76)),
    ]
    bar_y = 690
    for i, (name, spec, tag, frac, col) in enumerate(rows):
        yy = bar_y + i * 36
        d.text((58, yy), name, font=_font(FONT_BOLD, 14), fill=col)
        d.text((146, yy + 1), spec, font=_font(FONT_REG, 12), fill=(212, 218, 228))
        d.text((640, yy), tag, font=_font(FONT_REG, 12), fill=DIM)
        d.rectangle([690, yy + 4, 786, yy + 14], fill=(38, 42, 49))
        d.rectangle([690, yy + 4, 690 + int(96 * frac), yy + 14], fill=col)

    # 右侧三张迷你曲线
    cx0, tw_, th_ = 812, 236, 142
    panels = [
        ("Glint 占格 / α", GLINT_BASE, GLINT_S0, GLINT_S1, GLINT_LIFE, GLINT_A, None),
        ("HitStars（含帧宽）占格 / α", STAR_BASE, STAR_S0, STAR_S1, STAR_LIFE, STAR_A, [1.0, 13 / 9.0, 17 / 9.0]),
        ("Sparks（含帧宽）占格 / α", SPARK_BASE, SPARK_S0, SPARK_S1, SPARK_LIFE, SPARK_A,
         [1.0, 7 / 5.0, 9 / 5.0, 3 / 5.0, 5 / 5.0]),
    ]
    for i, (nm, base, s0, s1, life, al, ffac) in enumerate(panels):
        px = cx0 + i * (tw_ + 12)
        d.text((px + 2, 550), nm, font=_font(FONT_BOLD, 13), fill=WHITE)
        _timeline_panel(d, px, 570, tw_, th_, base, s0, s1, life, al, ffac)
    d.text((cx0, 720), "黄线 = 屏幕占格（格）  蓝线 = α（0→峰值，与占格共用同一高度比例）  横轴 = 寿命内时间", font=_font(FONT_REG, 12), fill=DIM)
    d.text((cx0, 742), "α = peak×(1−k)（Grad 三段线性插值）；size = lerp(Size0, Size1, k)；k = Age / Life", font=_font(FONT_REG, 12), fill=DIM)
    d.text((cx0, 764), "15fps 帧切换 = int(Age×15)，非循环、停在末帧", font=_font(FONT_REG, 12), fill=DIM)

    # ---------------- 卡片 3：顿帧 / 震屏 / 阶位色
    _card(d, 36, 844, BW_ - 36, 1058, "③ 顿帧 / 震屏 · CombatHitStop.Trigger（Stagger 及以上；Fluster 只有位移）")
    fx_, fy_ = 58, 888
    lines3 = [
        "· 门槛：世界运行中 · 非高倍速（IsHighSpeed）· 相机 orthographicSize ≤ 60 · 命中点在屏内（0.1 边距）",
        "· 冷却：顿帧一把闸、震屏一把闸，各 1.2s 全局冷却（互不抢占）；动作演出层 ActionFreeze 独立 0.45s 闸、不震屏",
        "· 顿帧：Stagger 0.04s｜Launch 0.075s（CombatFxCinema.Freeze）",
        "· 震屏：原版 MapBox.startShake(时长, 间隔, 强度) → Stagger 0.10 / 0.02 / 1.2；Launch 0.18 / 0.02 / 2.4",
        "· 无闪：不染色、不闪白（原受击白闪 ActorColorEffect.White 已删）；冲击感只靠 位移 + 顿帧 + 震屏",
    ]
    for ln in lines3:
        fy_ = _para(d, fx_, fy_, ln, f14, (216, 222, 232), 990, 23) + 3
    tx0, ty0 = 1080, 906
    d.text((tx0, 876), "TierTint.Of(阶位) 演出色", font=_font(FONT_BOLD, 14), fill=WHITE)
    tiers = [("≤5 素白", (1, 1, 1)), ("6–8", (0.55, 0.8, 1)), ("9–10", (0.85, 0.7, 1)),
             ("11–12", (0.75, 0.9, 1)), ("13+ 金", (1, 0.85, 0.25))]
    for i, (name, col) in enumerate(tiers):
        sw = Image.fromarray(np.full((40, 62, 3), np.array(col, np.float32) * 255, np.uint8))
        im.paste(sw, (tx0 + i * 88, ty0))
        d.rectangle([tx0 + i * 88, ty0, tx0 + i * 88 + 61, ty0 + 39], outline=(60, 66, 76))
        d.text((tx0 + i * 88, ty0 + 44), name, font=f13, fill=MUTED)

    # ---------------- 页脚
    foot1 = ("预览口径：按 Code/Combat/Fx/StrikeSpark.cs · Combat/Moves/CombatImpactPose.cs · Combat/Fx/CombatHitStop.cs · "
             "Combat/Fx/CombatFxArt.Shapes.cs / Shading.cs · Combat/Fx/CombatFxCore.Tick.cs 实码数值复刻；超采样/最近邻绘制，无新贴图。")
    foot2 = ("注：单位为示意像素小人（不代实机美术）；库内另有上游移植的 Px hit-spark / hit-flash，当前主链路未挂到受击点，未计入本板。")
    d.text((40, 1064), foot1, font=_font(FONT_REG, 12), fill=(128, 134, 146))
    d.text((40, 1084), foot2, font=_font(FONT_REG, 12), fill=(128, 134, 146))

    im.save(out_path)
    print("wrote", os.path.relpath(out_path, REPO), im.size)


# ---------------------------------------------------------------- main

def main():
    os.makedirs(HERE, exist_ok=True)

    # 1) 主 GIF：平A 命中瞬间（Stagger 档，13 阶金），裁到打斗区域
    CROP = (60, 96, 540, 416)  # 480×320
    times = [-0.15 + 0.05 * i for i in range(15)]  # -0.15 .. 0.55
    raw = [draw_main(t, TINT_GOLD, "Stagger") for t in times]
    lab = []
    for t, fr in zip(times, raw):
        im2 = fr.crop(CROP)
        dd = ImageDraw.Draw(im2)
        dd.rounded_rectangle([10, 8, 340, 34], radius=6, fill=(16, 17, 20))
        dd.text((20, 10), "t = %+.2fs" % t, font=_font(FONT_BOLD, 13), fill=(238, 241, 246))
        dd.text((108, 11), "Glint 0.20s · 星芒 0.24s · 溅射 0.22s", font=_font(FONT_REG, 12), fill=(206, 212, 222))
        dd.rounded_rectangle([im2.width - 218, im2.height - 34, im2.width - 8, im2.height - 8], radius=6, fill=(16, 17, 20))
        dd.text((im2.width - 210, im2.height - 30), "13 阶金 · Stagger 后仰 0.22 格", font=_font(FONT_REG, 12), fill=GOLD)
        lab.append(im2)
    _save_gif(lab, os.path.join(HERE, "受击反馈_现役_平A接触特效_13阶金.gif"))
    _flicker_report(lab, "main")

    # 2) 三档姿态 GIF
    render_pose_gif(os.path.join(HERE, "受击反馈_三档受击姿态_对照.gif"))

    # 3) 对照板
    build_board(os.path.join(HERE, "受击反馈_现役_对照板.png"))


if __name__ == "__main__":
    main()