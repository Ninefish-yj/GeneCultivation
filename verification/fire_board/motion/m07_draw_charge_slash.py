#!/usr/bin/env python3
"""⑦ 一斩成龙 · 预备/蓄势火结（f0-9）+ 发力扫掠弧带/smear（f10-15）绘制。"""
import math
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import motion_kit as mk
from motion_kit import (W, H, SS, SAFE, BG, C_DEEP, C_DARK2, C_BASE, C_MID, C_LIGHT, C_LIGHT2, C_HOT,
                        C_SHADOW, C_RIPPLE, C_SPEED, clamp, lerp, interp_keys, catmull_rom,
                        polyline_resample, arc_pts, ribbon_poly, spiral_center, flame_tongue,
                        polygon, star_burst, diamond, draw_poly, draw_tapered_stroke, draw_arc_stroke,
                        Canvas)
from m07_spec import *

# ----------------------------------------------------------------------------
# Phase A: charge (f0-9) — compressed fire coil at blade tip + suction streaks
# ----------------------------------------------------------------------------
KNOT_SIZE = [25, 29, 32, 36, 39, 42, 43, 40, 46, 34]


def draw_charge(cv, f):
    dr = cv.dr
    K = tip_of(f) + np.array([-2.0, -2.0])
    s = KNOT_SIZE[f]
    prog = f / 9.0
    # suction streaks: fire threads pulled from surroundings into the blade tip
    for i in range(3):
        rad = lerp(88 - i * 11, 38 + i * 4, mk.ease_in(prog))
        a0 = i * 125 + f * 44 + 20
        span = lerp(76, 44, prog)
        col = [C_BASE, C_MID, C_LIGHT][i]
        pts = arc_pts(K[0], K[1], rad, a0, a0 + span, n=22, ry_scale=0.72)
        u = np.linspace(0, 1, 22)
        w = (lerp(8.0, 3.6, prog) * np.sin(np.pi * u) ** 0.6) + 0.5
        draw_poly(dr, ribbon_poly(pts, w * 0.5), col)
    # inward speed lines
    for i in range(3):
        ang = math.radians(i * 120 + 55 - f * 18)
        r0 = lerp(96, 56, prog) + i * 5
        r1 = r0 - lerp(26, 16, prog)
        p0 = K + np.array([math.cos(ang), math.sin(ang) * 0.72]) * r0
        p1 = K + np.array([math.cos(ang), math.sin(ang) * 0.72]) * r1
        c = p0 * 0.5 + p1 * 0.5 + np.array([-math.sin(ang), math.cos(ang) * 0.72]) * 4.0
        draw_tapered_stroke(dr, catmull_rom([p0, c, p1], n_per=6), np.array([1.6] * 13) * np.linspace(0.4, 0.9, 13), C_LIGHT)
    # converging embers (sparks pulled inward)
    for i in range(6):
        u = ((f / 9.0) * (0.8 + 0.12 * (i % 3)) + i * 0.17) % 1.0
        r = lerp(96, 16, u)
        ang = math.radians(i * 60 + f * 26 + u * 50)
        px = K[0] + math.cos(ang) * r
        py = K[1] + math.sin(ang) * r * 0.75
        sz = lerp(3.4, 1.5, u)
        diamond(dr, px, py, sz, C_HOT if i % 2 == 0 else C_LIGHT2, rot=ang + f * 0.4)
    # rotating coil (shape changes discrete every 2 frames: rotation + teeth pattern)
    seed = f // 2
    rot0 = -52 + f * 15.0
    # pre-burst smear ghost at f9
    if f == 9:
        for gh, gg in ((-11, 0.55), (11, 0.55)):
            sc = spiral_center(K[0], K[1], s * (0.72 + gh * 0.02), s * 0.20, rot0 + gh, 0.78, n=26)
            hw = np.linspace(s * 0.22, s * 0.05, 26) * gg
            draw_poly(dr, ribbon_poly(sc, hw), C_MID)
    # dark side outer spiral
    sc_d = spiral_center(K[0], K[1], s * 0.98, s * 0.34, rot0 + 26, 0.92, n=40)
    hw_d = (1.8 + s * 0.20 * np.sin(np.pi * np.linspace(0, 1, 40)) ** 0.7) * 0.55
    draw_poly(dr, ribbon_poly(sc_d, hw_d), C_DARK2)
    # rim tongues around coil (long/short alternating, rotating with the coil)
    for i in range(6):
        ang = math.radians(rot0 + i * 58 + (seed % 2) * 14)
        long = (i + seed) % 2 == 0
        L = s * (0.95 if long else 0.55) * (0.86 + 0.10 * ((seed + i) % 3))
        Wd = s * (0.34 if long else 0.28)
        base = K + np.array([math.cos(ang), math.sin(ang) * 0.86]) * s * 0.52
        dirv = np.array([math.cos(ang + 0.55), math.sin(ang + 0.55) * 0.86])
        bend = 0.28 * (1 if (i + seed) % 2 == 0 else -1)
        draw_poly(dr, flame_tongue(base[0], base[1], dirv[0], dirv[1], L, Wd, bend=bend, n=9), C_BASE)
    # main outer coil
    sc = spiral_center(K[0], K[1], s * 0.88, s * 0.18, rot0, 0.86, n=44)
    u = np.linspace(0, 1, 44)
    hw = 2.0 + s * 0.30 * np.sin(np.pi * u ** 0.8) ** 0.75
    draw_poly(dr, ribbon_poly(sc, hw), C_BASE)
    # light inner spiral (shifted toward blade edge / upper right)
    off = np.array([math.cos(math.radians(THETA[f] + 40)), math.sin(math.radians(THETA[f] + 40))]) * s * 0.10
    sc_l = spiral_center(K[0] + off[0], K[1] + off[1], s * 0.60, s * 0.14, rot0 + 18, 0.78, n=34)
    hw_l = 1.2 + s * 0.17 * np.sin(np.pi * np.linspace(0, 1, 34) ** 0.8) ** 70 // 100 if False else 1.2 + s * 0.17 * np.sin(np.pi * np.linspace(0, 1, 34) ** 0.8)
    draw_poly(dr, ribbon_poly(sc_l, hw_l), C_LIGHT)
    # core bright coil
    sc_c = spiral_center(K[0] + off[0] * 1.4, K[1] + off[1] * 1.4, s * 0.38, s * 0.10, rot0 + 34, 0.70, n=26)
    hw_c = 0.8 + s * 0.09 * np.sin(np.pi * np.linspace(0, 1, 26) ** 0.8)
    draw_poly(dr, ribbon_poly(sc_c, hw_c), C_LIGHT2)
    # deepest edge patch on outer-lower-back arc (only a local patch, not outline)
    a_d0 = rot0 + 140
    pe = arc_pts(K[0], K[1], s * 0.96, a_d0, a_d0 + 96, n=16, ry_scale=0.86)
    ue = np.linspace(0, 1, 16)
    draw_poly(dr, ribbon_poly(pe, 1.2 + s * 0.075 * np.sin(np.pi * ue) ** 0.7), C_DEEP)
    # white-hot core / glint
    if f >= 5:
        szh = s * (0.15 + 0.035 * (f - 5))
        diamond(dr, K[0] + off[0] * 0.6, K[1] + off[1] * 0.6, szh, C_HOT, rot=math.radians(THETA[f] + 30 + f * 8), stretch=1.6)


# ----------------------------------------------------------------------------
# Phase B: slash sweep ribbon (f10-15) — swept by blade tip trajectory & speed
# ----------------------------------------------------------------------------
SLASH_LAG = [9, 24, 47, 73, 96, 118]
SLASH_WMAX = [9.0, 13.0, 17.0, 21.0, 24.0, 25.0]
SLASH_TIPLEN = [22, 32, 42, 54, 64, 70]


def arc_ribbon(theta_t, theta_h, r_mid, w_profile, n=52):
    pts = arc_pts(SHOULDER[0], SHOULDER[1], r_mid, theta_t, theta_h, n=n)
    return ribbon_poly(pts, w_profile)


def draw_slash(cv, f):
    dr = cv.dr
    k = f - 10
    th_h = THETA[f]
    th_t = th_h - SLASH_LAG[k]
    Wm = SLASH_WMAX[k]
    Ltip = SLASH_TIPLEN[k]
    n = 54
    u = np.linspace(0, 1, n)
    # ribbon width profile: thickest at 60% near head, sharp taper at tail/head
    wprof = Wm * np.sin(np.pi * np.clip(u, 0, 1) ** 0.66) ** 0.86 + 0.45
    # ---- smear / offset ghost arcs (drawn behind, flat not blurred) ----
    if k >= 2:
        span_all = th_h - th_t
        smears = [(15.0, 0.72, 8.5, 0.26, C_MID), (-11.0, 0.84, 12.0, 0.20, C_LIGHT2)]
        if k >= 4:
            smears.append((24.0, 0.56, 6.0, 0.16, C_BASE))
        for dr_off, frac_span, w_sm, frac_head, col in smears:
            a1 = th_h - 6 - frac_head * 10
            a0 = a1 - span_all * frac_span
            if a1 - a0 < 8:
                continue
            us = np.linspace(0, 1, 38)
            pts = arc_pts(SHOULDER[0], SHOULDER[1], BLADE_R + dr_off, a0, a1, n=38)
            ww = w_sm * np.sin(np.pi * np.clip(us, 0, 1) ** 0.7) ** 0.7 + 0.3
            draw_poly(dr, ribbon_poly(pts, ww * 0.5), col)
    # speed lines outside the arc (fast frames only)
    if k >= 2:
        span_all = th_h - th_t
        for i, (dr_off, frac_span, a_back) in enumerate(((29, 0.58, 18), (38, 0.44, 28), (47, 0.32, 12))):
            if k == 2 and i >= 2:
                continue
            a1 = th_h - a_back
            a0 = a1 - span_all * frac_span
            if a1 - a0 < 9:
                continue
            pts = arc_pts(SHOULDER[0], SHOULDER[1], BLADE_R + dr_off + k * 0.8, a0, a1, n=26)
            uu = np.linspace(0, 1, 26)
            ww = (1.5 + k * 0.24) * np.sin(np.pi * uu) ** 0.7
            draw_poly(dr, ribbon_poly(pts, ww * 0.5), C_SPEED)
    # ---- outer swept ribbon ----
    pts0 = arc_pts(SHOULDER[0], SHOULDER[1], BLADE_R, th_t, th_h, n=n)
    draw_poly(dr, ribbon_poly(pts0, wprof * 0.5), C_BASE)
    # outer jagged short tongues along convex back edge (alternating long/short, discrete per frame)
    seed = f % 3
    for i in range(8):
        ui = 0.10 + i * 0.112 + (0.018 if seed == 1 else -0.012 if seed == 2 else 0)
        ui = clamp(ui, 0.05, 0.92)
        ang = lerp(th_t, th_h, ui)
        wloc = float(np.interp(ui, u, wprof)) * 0.5
        r0 = BLADE_R + wloc * 0.75
        base = np.array([SHOULDER[0] + r0 * math.cos(math.radians(ang)),
                         SHOULDER[1] + r0 * math.sin(math.radians(ang))])
        # outward normal of arc = radial; swept back by tangent
        radv = np.array([math.cos(math.radians(ang)), math.sin(math.radians(ang))])
        tanv = tangent_of(15 if f >= 15 else f) * -0.35  # back toward tail
        dirv = radv * 0.80 + tanv * 0.55
        long = (i + seed) % 2 == 0
        L = (18 if long else 10) * (0.45 + 0.12 * k) * (0.9 + 0.15 * ((i + seed) % 3))
        draw_poly(dr, flame_tongue(base[0], base[1], dirv[0], dirv[1], L, L * 0.42, bend=0.25, n=8), C_BASE)
    # inner teeth pointing into the hollow
    for i in range(5):
        ui = 0.20 + i * 0.16
        ang = lerp(th_t, th_h, ui)
        wloc = float(np.interp(ui, u, wprof)) * 0.5
        r0 = BLADE_R - wloc * 0.7
        base = np.array([SHOULDER[0] + r0 * math.cos(math.radians(ang)),
                         SHOULDER[1] + r0 * math.sin(math.radians(ang))])
        radv = np.array([-math.cos(math.radians(ang)), -math.sin(math.radians(ang))])
        L = (7 + (i % 2) * 4) * (0.5 + 0.1 * k)
        draw_poly(dr, flame_tongue(base[0], base[1], radv[0] + 0.2, radv[1] + 0.2, L, L * 0.5, bend=0.2, n=7), C_BASE)
    # trailing split tongues at tail (overlap)
    tail_p = pts0[0]; tail_tan = -tangent_of(f)  # back along motion
    for ti, (mul, wd, col) in enumerate(((1.0, 0.42, C_BASE), (0.62, 0.30, C_DARK2))):
        L = (18 + k * 4) * mul * (0.55 + 0.2 * mul)
        dv = tail_tan + np.array([0.15 * (1 if ti == 0 else -1), 0.35])
        draw_poly(dr, flame_tongue(tail_p[0], tail_p[1], dv[0], dv[1], L, Wm * wd, bend=0.25, n=8), col)
    # leading blade fang (current force point = blade tip): sharp long tip
    head_p = pts0[-1]; head_tan = tangent_of(f)
    fang_dir = head_tan * 0.90 + np.array([0.0, 0.30])
    draw_poly(dr, flame_tongue(head_p[0], head_p[1], fang_dir[0], fang_dir[1], Ltip, Wm * 0.72, bend=0.16, n=11), C_BASE)
    # ---- dark2 second layer on outer/trailing side ----
    u_d = np.linspace(0.03, 0.56, 30)
    th_d = lerp(th_t, th_h, u_d)
    pts_d = arc_pts(SHOULDER[0], SHOULDER[1], BLADE_R + Wm * 0.26, th_d[0], th_d[-1], n=30)
    w_d = float(np.interp(0.30, u, wprof)) * 0.26 * np.sin(np.pi * np.linspace(0, 1, 30) ** 0.75) + 0.3
    draw_poly(dr, ribbon_poly(pts_d, w_d * 0.5), C_DARK2)
    # deep edge patch only on local outer-back arc
    u_e = np.linspace(0.02, 0.20, 18)
    th_e = lerp(th_t, th_h, u_e)
    pts_e = arc_pts(SHOULDER[0], SHOULDER[1], BLADE_R + float(np.interp(0.15, u, wprof)) * 0.46, th_e[0], th_e[-1], n=18)
    w_e = (2.0 + 2.6 * (0.4 + 0.12 * k)) * np.sin(np.pi * np.linspace(0, 1, 18)) ** 0.6 + 0.3
    draw_poly(dr, ribbon_poly(pts_e, w_e * 0.5), C_DEEP)
    # ---- light split (inner side, starts 22% behind head sweep) ----
    if k >= 1:
        u_l = np.linspace(0.16, 0.95, 36)
        th_l = lerp(th_t, th_h, u_l)
        wl = float(np.interp(0.55, u, wprof)) * 0.48 * np.sin(np.pi * np.linspace(0, 1, 36)) ** 0.72 + 0.3
        pts_l = arc_pts(SHOULDER[0], SHOULDER[1], BLADE_R - Wm * 0.05, th_l[0], th_l[-1], n=36)
        draw_poly(dr, ribbon_poly(pts_l, wl * 0.5), C_LIGHT)
        # light tip tongue along leading fang
        lbase = pts_l[-3]
        draw_poly(dr, flame_tongue(lbase[0], lbase[1], fang_dir[0], fang_dir[1], Ltip * 0.74, Wm * 0.30, bend=0.16, n=9), C_LIGHT)
        # core streak
        u_c = np.linspace(0.38, 0.93, 26)
        th_c = lerp(th_t, th_h, u_c)
        wc = float(np.interp(0.62, u, wprof)) * 0.27 * np.sin(np.pi * np.linspace(0, 1, 26)) ** 0.75 + 0.25
        pts_c = arc_pts(SHOULDER[0], SHOULDER[1], BLADE_R - Wm * 0.10, th_c[0], th_c[-1], n=26)
        draw_poly(dr, ribbon_poly(pts_c, wc * 0.5), C_LIGHT2)
        if k >= 3:
            u_h = np.linspace(0.64, 0.95, 18)
            th_hh = lerp(th_t, th_h, u_h)
            wh = Wm * 0.095 * np.sin(np.pi * np.linspace(0, 1, 18)) ** 0.8 + 0.2
            pts_h = arc_pts(SHOULDER[0], SHOULDER[1], BLADE_R - Wm * 0.12, th_hh[0], th_hh[-1], n=18)
            draw_poly(dr, ribbon_poly(pts_h, wh * 0.5), C_HOT)
