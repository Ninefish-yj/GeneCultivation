#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
受击反馈 v2（候选三版）预览生成器 —— 纯预览，不参与构建/打包。

背景：用户否掉了现役 StrikeSpark 那套「小锐芒 + 小星芒 + 两点溅射」。
本脚本按同一场景、同一 13 阶金配色，出 A/B/C 三版新受击特效预演，全部遵守无闪规矩
（禁整帧闪白/黑底冲击帧/反色；亮度用 ≥2 帧的渐入渐出，不做逐帧跳变）：

  A 冲击环·锐芒：核心锐芒 + 双层冲击环（内实外虚、错峰外扩）+ 8 向放射刺 + 6 片飞散碎光
  B 定向斩痕·迸流：沿出手方向的月牙斩痕（主弧 + 外细弧）+ 方向性迸流拖尾 + 4 道速度线
  C 重击·双环裂地：大核心 + 双环（更大更慢）+ 12 向放射刺 + 地面裂纹（压暗+热芯）+ 扬尘 + 升腾余烬

用法： cd verification/hit_feedback && python3 build_v2.py
产物（同目录）：
  受击反馈v2_A_冲击环锐芒.gif / _B_定向斩痕迸流.gif / _C_重击双环裂地.gif
  受击反馈v2_三版对照板.png
"""
import math
import os

import numpy as np
from PIL import Image, ImageDraw

import build_preview as B

TILE = B.TILE
HX, HY, GY = B.HX, B.HY, B.GY
W, H = B.W, B.H
CROP = (60, 96, 540, 416)
CW, CH = CROP[2] - CROP[0], CROP[3] - CROP[1]
FPS = 24
TINT = B.TINT_GOLD
TINT_GOLD = B.TINT_GOLD
TAU = 2 * math.pi

T_START, N_FR = -0.125, 17


def c01(x):
    return 0.0 if x < 0.0 else (1.0 if x > 1.0 else x)


def ease_out(k):
    k = c01(k)
    return 1.0 - (1.0 - k) ** 2.2


def angdiff(ang, a0):
    return (ang - a0 + math.pi) % TAU - math.pi


def sstep(x):
    t = np.clip(x, 0.0, 1.0)
    return t * t * (3 - 2 * t)


# ---------------------------------------------------------------- 极坐标场

def field(c, cx, cy, R_px, fn, color, gain=1.0):
    x0 = max(0, int(cx - R_px)); x1 = min(W, int(cx + R_px) + 1)
    y0 = max(0, int(cy - R_px)); y1 = min(H, int(cy + R_px) + 1)
    if x0 >= x1 or y0 >= y1:
        return
    ys, xs = np.mgrid[y0:y1, x0:x1].astype(np.float32)
    dx = xs - cx; dy = ys - cy
    r = np.hypot(dx, dy) / TILE
    ang = np.arctan2(dy, dx)
    v = fn(r, ang) * gain
    c[y0:y1, x0:x1] += (v * 255.0)[..., None] * np.array(color, np.float32)


def ring(r, ang, rr, thick, gaps=0, gapw=0.35, phase=0.0):
    band = sstep(1.0 - np.abs(r - rr) / max(thick, 1e-4))
    if gaps:
        frac = (ang + phase) * (gaps / TAU)
        frac = frac - np.floor(frac)
        band = band * np.clip((frac - gapw) / 0.08, 0.0, 1.0)
    return band


def spokes(r, ang, n, rmax, w, phase=0.0, inner=0.05):
    v = np.zeros_like(r)
    inside = np.clip((rmax - r) / 0.14, 0.0, 1.0) * np.clip((r - inner) / 0.10, 0.0, 1.0)
    for i in range(n):
        a0 = phase + i * TAU / n
        da = np.abs(angdiff(ang, a0))
        taper = w * (1.0 - 0.85 * np.clip(r / rmax, 0.0, 1.0)) + 0.012
        s = np.clip(1.0 - da / taper, 0.0, 1.0) * inside
        v = np.maximum(v, s)
    return v


def crescent(r, ang, a0, half, r0, thick):
    da = angdiff(ang, a0)
    ad = np.abs(da)
    u = np.clip(ad / half, 0.0, 1.0)
    w = thick * (1.0 - u * u) ** 0.75
    disc = sstep(1.0 - np.abs(r - r0) / np.maximum(w, 1e-4))
    return disc * np.clip((half - ad) / 0.05, 0.0, 1.0)


def halo(r, radius, power=2.0):
    return np.clip(1.0 - r / max(radius, 1e-4), 0.0, 1.0) ** power


def add_segment(c, p0, p1, w, color, intensity, additive=True, taper=False):
    if intensity <= 0.002:
        return
    (x0, y0), (x1, y1) = p0, p1
    bx0 = max(0, int(min(x0, x1) - w - 2)); bx1 = min(W, int(max(x0, x1) + w + 3))
    by0 = max(0, int(min(y0, y1) - w - 2)); by1 = min(H, int(max(y0, y1) + w + 3))
    if bx0 >= bx1 or by0 >= by1:
        return
    ys, xs = np.mgrid[by0:by1, bx0:bx1].astype(np.float32)
    vx, vy = x1 - x0, y1 - y0
    L2 = vx * vx + vy * vy + 1e-6
    tt = np.clip(((xs - x0) * vx + (ys - y0) * vy) / L2, 0.0, 1.0)
    d = np.hypot(xs - (x0 + tt * vx), ys - (y0 + tt * vy))
    v = sstep(1.0 - d / max(w, 0.4))
    if taper:
        v = v * np.clip(1.0 - tt * 0.90, 0.0, 1.0)
    a = v * intensity
    sub = c[by0:by1, bx0:bx1]
    col = np.array(color, np.float32)
    if additive:
        sub += (a * 255.0)[..., None] * col
    else:
        sub[:] = sub * (1.0 - a[..., None]) + col * 255.0 * a[..., None]


def _ballistic(t, ang, spd, drag, p0=(0.0, 0.0)):
    """欧拉积分（与 CombatFxCore.Tick 一致：先走一步再按 exp(-Drag*dt) 衰减）。"""
    dt = 1.0 / 240.0
    n = max(0, int(round(t / dt)))
    px, py = p0[0], p0[1]
    vx, vy = math.cos(ang) * spd * TILE, math.sin(ang) * spd * TILE
    decay = math.exp(-drag * dt)
    for _ in range(n):
        px += vx * dt; py += vy * dt
        vx *= decay; vy *= decay
    return px, py


# ---------------------------------------------------------------- 场景

def scene_base(t_hit, pose="Stagger"):
    c = B.TERRAIN.copy()
    dx, up = B.pose_offset(pose, t_hit) if t_hit >= 0 else (0.0, 0.0)
    dpx, dpy = dx * TILE, up * TILE
    B.stamp_shadow(c, B.AX, GY + 1.0, 23, 6)
    B.stamp_shadow(c, B.TX0 + dpx, GY + 1.0, max(8.0, 23 - 0.10 * dpy), max(2.0, 6 - 0.06 * dpy), 0.72)
    B.stamp_unit(c, B.AX, GY, B.UNIT_PAT, B.ATK_COL, cell=5)
    B.stamp_unit(c, B.TX0 + dpx, GY - dpy, B.UNIT_PAT, B.TGT_COL, cell=5)
    return c


def draw_core(c, t, tint, scale=1.0, life=0.13):
    if t < 0.0 or t > life:
        return
    k = t / life
    size = (0.45 + 1.15 * ease_out(min(1.0, k * 1.6))) * scale
    a = 0.95 * (1.0 - k) ** 1.3
    B.blit(c, B.GLINT_SPR, HX, HY, size * TILE, tint, a)
    field(c, HX, HY, 0.95 * scale * TILE + 2,
          lambda r, ang: 0.36 * (1.0 - k) ** 2 * halo(r, 0.66 * scale, 2.0), tint)


# ---------------------------------------------------------------- A 冲击环·锐芒

A_RING1_LIFE, A_RING2_LIFE, A_SPOKE_LIFE, A_SHARD_LIFE = 0.30, 0.32, 0.28, 0.32
A_RING2_DELAY = 0.045
A_SHARDS = [dict(a=i * TAU / 6 + 0.22, spd=2.6 + 0.5 * ((i * 3) % 3),
                 p0=((i * 7 % 5 - 2) * 1.6, (i * 5 % 5 - 2) * 1.6)) for i in range(6)]


def fx_A(c, t):
    if t < 0.0:
        return
    draw_core(c, t, TINT, 0.95, 0.13)
    # 内环：实心整环，快扩
    if t < A_RING1_LIFE:
        k = t / A_RING1_LIFE
        rr = 0.32 + 0.98 * ease_out(k)
        th = 0.17 * (1.0 - k) + 0.035
        a = (1.0 - k) ** 1.4
        field(c, HX, HY, (rr + th * 2.4 + 0.1) * TILE, lambda r, ang: a * ring(r, ang, rr, th), TINT)
    # 外环：虚线缺口环，错峰、扩得更远
    t2 = t - A_RING2_DELAY
    if 0.0 < t2 < A_RING2_LIFE:
        k = t2 / A_RING2_LIFE
        rr = 0.28 + 1.42 * ease_out(k)
        th = 0.10 * (1.0 - k) + 0.028
        a = 0.70 * (1.0 - k) ** 1.5
        field(c, HX, HY, (rr + th * 2.4 + 0.1) * TILE,
              lambda r, ang: a * ring(r, ang, rr, th, gaps=12, gapw=0.42, phase=0.26), TINT)
    # 8 向放射刺
    if t < A_SPOKE_LIFE:
        k = t / A_SPOKE_LIFE
        rmax = 0.55 + 1.10 * ease_out(k)
        w = 0.11 * (1.0 - 0.55 * k)
        a = 0.95 * (1.0 - k) ** 1.3
        field(c, HX, HY, (rmax + 0.1) * TILE,
              lambda r, ang: a * spokes(r, ang, 8, rmax, w, phase=0.39), TINT)
    # 6 片飞散碎光（菱形→长条帧序）
    if t < A_SHARD_LIFE:
        k = t / A_SHARD_LIFE
        fi = min(int(t * 15.0), 4)
        sw, sh, _ = B.SPARK_DEF[fi]
        size = B.p_lerp(0.46, 0.10, k)
        w_px = 0.46 * size * (sw / 5.0) * TILE
        for s in A_SHARDS:
            px, py = _ballistic(t, s["a"], s["spd"], 1.9, s["p0"])
            B.blit(c, B.SPARK_SPRS[fi], HX + px, HY + py, w_px, TINT, 0.92 * (1.0 - k),
                   math.degrees(s["a"]) + 90.0)


# ---------------------------------------------------------------- B 定向斩痕·迸流

B_CRES1_LIFE, B_CRES2_LIFE, B_STREAK_LIFE, B_SPEED_LIFE = 0.24, 0.20, 0.30, 0.18
B_CRES2_DELAY = 0.040
B_STREAKS = [dict(a=-0.30 + 0.60 * (i / 5.0), spd=3.2 + 1.6 * (((i * 5) % 4) / 3.0),
                  p0=((i * 3 % 5 - 2) * 1.6, (i * 7 % 5 - 2) * 1.6)) for i in range(6)]
B_LINES = [(-0.70, 0.55), (-0.36, 0.95), (0.36, 0.85), (0.70, 0.50)]


def fx_B(c, t):
    if t < 0.0:
        return
    draw_core(c, t, TINT, 0.85, 0.11)
    # 主月牙斩痕（沿出手方向 +x，贯穿受击点）
    if t < B_CRES1_LIFE:
        k = t / B_CRES1_LIFE
        r0 = 0.62 + 0.50 * ease_out(k)
        th = 0.36 * (1.0 - 0.25 * k)
        a = 1.0 * (1.0 - k) ** 1.15
        field(c, HX, HY, (r0 + th + 0.25) * TILE,
              lambda r, ang: a * crescent(r, ang, 0.0, 1.15, r0, th), TINT)
    # 外细弧（错峰、更窄更远）
    t2 = t - B_CRES2_DELAY
    if 0.0 < t2 < B_CRES2_LIFE:
        k = t2 / B_CRES2_LIFE
        r0 = 0.95 + 0.42 * ease_out(k)
        th = 0.18 * (1.0 - 0.30 * k)
        a = 0.75 * (1.0 - k) ** 1.3
        field(c, HX, HY, (r0 + th + 0.25) * TILE,
              lambda r, ang: a * crescent(r, ang, 0.0, 0.95, r0, th), TINT)
    # 方向性迸流拖尾（沿出手方向的锥形火花）
    if t < B_STREAK_LIFE:
        k = t / B_STREAK_LIFE
        for s in B_STREAKS:
            px, py = _ballistic(t, s["a"], s["spd"], 1.8, s["p0"])
            tail = min(0.85, s["spd"] * t * 0.55)
            vx, vy = math.cos(s["a"]), math.sin(s["a"])
            p0 = (HX + px - vx * tail * TILE, HY + py - vy * tail * TILE)
            p1 = (HX + px, HY + py)
            add_segment(c, p0, p1, 4.2 * (1.0 - 0.5 * k), TINT, 0.92 * (1.0 - k) ** 1.1, taper=True)
    # 4 道速度线
    if t < B_SPEED_LIFE:
        k = t / B_SPEED_LIFE
        a = 0.62 * (1.0 - k) ** 2
        L = 0.50 + ease_out(k) * 1.00
        for off, ln in B_LINES:
            y = HY + off * TILE
            x0 = HX - 0.22 * TILE
            x1 = HX + L * ln * TILE * 1.90
            add_segment(c, (x0, y), (x1, y), 2.8, TINT, a, taper=True)


# ---------------------------------------------------------------- C 重击·双环裂地

C_RING1_LIFE, C_RING2_LIFE, C_SPOKE_LIFE, C_CRACK_LIFE, C_DUST_LIFE, C_EMBER_LIFE = \
    0.34, 0.36, 0.30, 0.42, 0.36, 0.38
C_RING2_DELAY = 0.05
_rs = np.random.RandomState(11)
C_CRACKS = []
for _i in range(6):
    _a = (_i / 6.0) * TAU + 0.35 + _rs.uniform(-0.18, 0.18)
    _len = 1.05 + _rs.uniform(0.0, 0.40)
    _pts = [(0.0, 0.0)]
    _sx = math.cos(_a); _sy = math.sin(_a) * 0.46  # 地表透视压扁
    for _j in range(1, 6):
        _r = _len * (_j / 5.0)
        _jit = _rs.uniform(-0.09, 0.09)
        _pts.append((_sx * _r - _sy * _jit * 2.4, _sy * _r + _sx * _jit * 1.2 + _rs.uniform(-0.03, 0.03)))
    C_CRACKS.append(_pts)
C_DUST = [dict(a=_i * TAU / 5 + 0.5, spd=0.45 + 0.12 * (_i % 3), delay=0.02 + 0.02 * _i,
               sz=0.20 + 0.05 * (_i % 2)) for _i in range(5)]
C_EMBERS = [dict(a=_i * TAU / 7 + 0.3, spd=1.6 + 0.5 * ((_i * 3) % 3), drag=1.8,
                 p0=((_i * 5 % 7 - 3) * 1.5, (_i * 3 % 7 - 3) * 1.5), up=1.5 + 0.7 * (_i % 3)) for _i in range(7)]


def draw_cracks(c, t):
    if t < 0.0 or t >= C_CRACK_LIFE:
        return
    k = t / C_CRACK_LIFE
    grow = ease_out(min(1.0, t / 0.07))
    a_dark = 0.62 * (1.0 - k) ** 1.0
    a_hot = 0.55 * (1.0 - k) ** 1.6
    gx, gy = HX, GY - 2.0 - 0.03 * (1.0 - grow)  # 微下沉
    for pts in C_CRACKS:
        n = len(pts)
        lim = max(2, int(math.ceil(grow * (n - 1))) + 1)
        prev = None
        for j in range(lim):
            px = gx + pts[j][0] * TILE
            py = gy + pts[j][1] * TILE
            if prev is not None:
                add_segment(c, prev, (px, py), 3.0, (0.0, 0.0, 0.0), a_dark, additive=False)
                add_segment(c, prev, (px, py), 1.5, TINT, a_hot, additive=True)
            prev = (px, py)


def fx_C(c, t):
    if t < 0.0:
        return
    draw_core(c, t, TINT, 1.35, 0.15)
    # 内环（大）
    if t < C_RING1_LIFE:
        k = t / C_RING1_LIFE
        rr = 0.40 + 1.05 * ease_out(k)
        th = 0.21 * (1.0 - k) + 0.045
        a = (1.0 - k) ** 1.35
        field(c, HX, HY, (rr + th * 2.4 + 0.1) * TILE, lambda r, ang: a * ring(r, ang, rr, th), TINT)
    # 外环（虚线，更远）
    t2 = t - C_RING2_DELAY
    if 0.0 < t2 < C_RING2_LIFE:
        k = t2 / C_RING2_LIFE
        rr = 0.35 + 1.55 * ease_out(k)
        th = 0.13 * (1.0 - k) + 0.03
        a = 0.75 * (1.0 - k) ** 1.5
        field(c, HX, HY, (rr + th * 2.4 + 0.1) * TILE,
              lambda r, ang: a * ring(r, ang, rr, th, gaps=16, gapw=0.40, phase=0.10), TINT)
    # 12 向放射刺
    if t < C_SPOKE_LIFE:
        k = t / C_SPOKE_LIFE
        rmax = 0.80 + 1.15 * ease_out(k)
        w = 0.09 * (1.0 - 0.5 * k)
        a = 0.85 * (1.0 - k) ** 1.3
        field(c, HX, HY, (rmax + 0.1) * TILE,
              lambda r, ang: a * spokes(r, ang, 12, rmax, w, phase=0.13), TINT)
    # 地表裂纹（先画裂纹，再上浮尘与余烬）
    draw_cracks(c, t)
    # 扬尘（非叠加、低透明，缓缓外扩上浮）
    if 0.0 < t < C_DUST_LIFE:
        for d in C_DUST:
            td = t - d["delay"]
            if td <= 0.0 or td >= C_DUST_LIFE:
                continue
            k = td / C_DUST_LIFE
            dist = d["spd"] * (1.0 - (1.0 - k) ** 1.8) * 0.85
            cx = HX + math.cos(d["a"]) * dist * TILE
            cy = GY - 6.0 - 0.26 * ease_out(k) * TILE * 0.6 + math.sin(d["a"]) * dist * TILE * 0.42
            rad = (d["sz"] + 0.26 * k) * TILE
            al = 0.26 * (1.0 - k) ** 1.3
            field(c, cx, cy, rad + 2, lambda r, ang, rad=rad, al=al: al * halo(r, rad / TILE, 1.8),
                  (0.62, 0.59, 0.50), 1.0) if False else _dust(c, cx, cy, rad, al)
    # 升腾余烬
    if t < C_EMBER_LIFE:
        k = t / C_EMBER_LIFE
        fi = min(int(t * 15.0), 4)
        sw, sh, _ = B.SPARK_DEF[fi]
        size = B.p_lerp(0.42, 0.09, k)
        w_px = 0.42 * size * (sw / 5.0) * TILE
        for e in C_EMBERS:
            px, py = _ballistic(t, e["a"], e["spd"], e["drag"], e["p0"])
            upx = -e["up"] * TILE * (1.0 - (1.0 - k) ** 1.7)
            B.blit(c, B.SPARK_SPRS[fi], HX + px, HY + py + upx, w_px, TINT, 0.9 * (1.0 - k) ** 1.2)


def _dust(c, cx, cy, rad, al):
    x0 = max(0, int(cx - rad)); x1 = min(W, int(cx + rad) + 1)
    y0 = max(0, int(cy - rad)); y1 = min(H, int(cy + rad) + 1)
    if x0 >= x1 or y0 >= y1:
        return
    ys, xs = np.mgrid[y0:y1, x0:x1].astype(np.float32)
    r = np.hypot(xs - cx, ys - cy)
    a = al * np.clip(1.0 - r / max(rad, 1e-4), 0.0, 1.0) ** 1.8
    sub = c[y0:y1, x0:x1]
    col = np.array([0.66, 0.63, 0.54], np.float32) * 255.0
    sub[:] = sub * (1.0 - a[..., None]) + col * a[..., None]


VARIANTS = {
    "A": dict(title="A · 冲击环 · 锐芒", gif="受击反馈v2_A_冲击环锐芒.gif", fx=fx_A,
              specs=["核心锐芒 0.20s（0.45→1.55 格）", "内环 0.30s：0.32→1.30 格，环厚 0.17→0.035",
                     "外虚线环 0.32s（延后 0.045s）：0.28→1.70 格，12 缺口",
                     "8 向放射刺 0.28s：0.55→1.65 格", "6 片碎光 0.32s：初速 2.6–3.6 格/s，阻力 1.9"]),
    "B": dict(title="B · 定向斩痕 · 迸流", gif="受击反馈v2_B_定向斩痕迸流.gif", fx=fx_B,
              specs=["核心锐芒 0.11s（0.38→1.20 格）", "主月牙 0.24s：±66°，半径 0.62→1.12 格，弧厚 0.36→0.27",
                     "外细弧 0.20s（延后 0.040s）：±54°，半径 0.95→1.37 格",
                     "6 道锥形迸流 0.30s：±17°，初速 3.2–4.8 格/s，阻力 1.8，拖尾 ≤0.85 格",
                     "4 道速度线 0.18s（平行出手方向，±0.36/±0.70 格）"]),
    "C": dict(title="C · 重击 · 双环裂地", gif="受击反馈v2_C_重击双环裂地.gif", fx=fx_C,
              specs=["核心锐芒 0.15s（0.61→2.16 格）", "内环 0.34s：0.40→1.45 格；外虚线环 0.36s：0.35→1.90 格（16 缺口）",
                     "12 向放射刺 0.30s：0.80→1.95 格",
                     "地表裂纹 6 道 0.42s（压暗 0.62 + 热芯 0.55），随裂口扬尘 5 团 0.36s",
                     "升腾余烬 7 粒 0.38s（上浮 1.5–2.9 格）"]),
}


def frame_for(kind, t, label=True):
    if kind == "cur":
        im = B.draw_main(t, TINT, "Stagger")
    else:
        c = scene_base(t)
        VARIANTS[kind]["fx"](c, t)
        im = Image.fromarray(np.clip(c, 0, 255).astype(np.uint8))
    im = im.crop(CROP)
    if label:
        d = ImageDraw.Draw(im)
        if kind == "cur":
            tag, col = "现役 · 小锐芒 + 小星芒 + 两点溅射", (236, 232, 224)
        else:
            tag, col = VARIANTS[kind]["title"], TINT_GOLD
        d.rounded_rectangle([10, 8, 10 + 16 + int(d.textlength(tag, font=B._font(B.FONT_BOLD, 13))), 34],
                            radius=6, fill=(16, 17, 20))
        d.text((18, 10), tag, font=B._font(B.FONT_BOLD, 13), fill=tuple(int(c0 * 255) for c0 in col) if kind != "cur" else col)
        d.text((18, 28), "t = %+.3fs" % t, font=B._font(B.FONT_REG, 12), fill=(190, 196, 206))
    return im


def render_gifs():
    times = [T_START + i / float(FPS) for i in range(N_FR)]
    for kind in ("A", "B", "C"):
        frames = [frame_for(kind, t) for t in times]
        path = os.path.join(B.HERE, VARIANTS[kind]["gif"])
        B._save_gif(frames, path, fps=FPS)
        B._flicker_report(frames, kind)


def build_board(out_path):
    kinds = ["cur", "A", "B", "C"]
    names = {"cur": "现役（否掉的那套）"}
    colw, imgw, imgh = 392, 384, 256
    x0, gap = 26, 14
    Wb = x0 + 4 * (colw + gap) + x0 - gap
    top = 104
    row_gap, lab_h = 14, 248
    Hb = top + 2 * imgh + row_gap + lab_h + 20
    im = Image.new("RGB", (Wb, Hb), B.BG)
    d = ImageDraw.Draw(im)
    d.text((x0, 22), "受击反馈 v2 · 三版候选对照（同场景 / 13 阶金 / 无闪白）", font=B._font(B.FONT_BLACK, 34), fill=B.WHITE)
    d.text((x0, 68), "现役 = StrikeSpark 小锐芒+小星芒+两点溅射；A/B/C 为候选新方案，实码挂接前先看样板。1 格 = 60px。",
           font=B._font(B.FONT_REG, 17), fill=B.MUTED)
    ts = [0.083, 0.208]
    for ci, kind in enumerate(kinds):
        x = x0 + ci * (colw + gap)
        title = names[kind] if kind == "cur" else VARIANTS[kind]["title"]
        tcol = (236, 232, 224) if kind == "cur" else (242, 196, 84)
        d.text((x + 2, 100), title, font=B._font(B.FONT_BOLD, 20), fill=tcol)
        for ri, t in enumerate(ts):
            fr = frame_for(kind, t, label=False)
            y = top + 28 + ri * (imgh + row_gap)
            im.paste(fr.resize((imgw, imgh), Image.LANCZOS), (x, y))
            d.rectangle([x - 1, y - 1, x + imgw, y + imgh], outline=(54, 60, 70))
            d.rounded_rectangle([x + 8, y + 8, x + 118, y + 34], radius=5, fill=(16, 17, 20))
            d.text((x + 16, y + 10), "t = +%.3fs" % t, font=B._font(B.FONT_BOLD, 14), fill=(236, 238, 244))
        yb = top + 28 + 2 * imgh + row_gap + 10
        if kind == "cur":
            lines = ["现役口径：Glint 0.52×(0.55→1.15) 格 · 0.20s", "星芒 0.70×(0.70→1.35) 格 · 0.24s",
                     "溅射 ×2 · 0.34 格 ×(0.50→0.10) · 0.22s", "全部 0.25s 内结束、最大约 1 格出头"]
        else:
            lines = VARIANTS[kind]["specs"]
        yy = yb
        for ln in lines:
            yy = B._para(d, x + 2, yy, "· " + ln, B._font(B.FONT_REG, 13), (208, 214, 224), colw - 8, 21) + 2
    foot = ("共性：全部程序化图元（极坐标环/放射刺/月牙/线段，不新增贴图），Additive 叠加在 Top 层，颜色随 TierTint.Of(阶位)；"
            "无闪白/无黑底冲击帧/无反色，亮度按 ≥2 帧渐入渐出。")
    d.text((x0, Hb - 30), foot, font=B._font(B.FONT_REG, 13), fill=(130, 136, 148))
    im.save(out_path)
    print("wrote", os.path.relpath(out_path, B.REPO), im.size)


def main():
    render_gifs()
    build_board(os.path.join(B.HERE, "受击反馈v2_三版对照板.png"))


if __name__ == "__main__":
    main()