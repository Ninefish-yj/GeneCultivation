#!/usr/bin/env python3
"""⑦ 一斩成龙 · f16-18 骤停放射爆团/龙胎 + f19-35 S 形火龙绘制。"""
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
# Phase C: impact burst (f16-18) -> proto dragon
# ----------------------------------------------------------------------------
BURST_Q = {16: np.array([352.0, 207.0]), 17: np.array([392.0, 197.0]), 18: np.array([428.0, 186.0])}


def draw_burst(cv, f):
    dr = cv.dr
    Q = BURST_Q[f]
    if f == 16:
        angs = [-82, -58, -36, -13, 10, 32, 55, 80, 112, 146, 181, 216, 252, 288]
        lens = [52, 66, 84, 110, 112, 98, 72, 56, 36, 38, 30, 34, 42, 40]
        # dark inner burst (second layer) behind
        draw_poly(dr, star_burst(Q[0] - 3, Q[1] + 2, len(angs), 22, [l * 0.68 for l in lens], [a + 7 for a in angs], 2), C_DARK2)
        draw_poly(dr, star_burst(Q[0], Q[1], len(angs), 33, lens, angs, 1), C_BASE)
        # small secondary spikes on the side for jagged silhouette
        for a, L, Wd in ((-120, 26, 11), (128, 24, 10), (168, 20, 9), (206, 22, 9), (300, 22, 9)):
            r0 = 24
            bx = Q[0] + math.cos(math.radians(a)) * r0; by = Q[1] + math.sin(math.radians(a)) * r0
            draw_poly(dr, flame_tongue(bx, by, math.cos(math.radians(a)), math.sin(math.radians(a)), L, Wd, bend=0.2, n=8), C_BASE)
        # darkest local edge under the burst (presses on after impact; starts small)
        pe = star_burst(Q[0] + 4, Q[1] + 6, 5, 16, [28, 22, 26, 20, 24], [95, 148, 200, 250, 310], 3)
        # keep only a partial lower-left crescent patch: draw a thick arc
        pa = arc_pts(Q[0] + 2, Q[1] + 4, 34, 96, 162, n=16)
        u = np.linspace(0, 1, 16)
        draw_poly(dr, ribbon_poly(pa, 1.5 + 5.2 * np.sin(np.pi * u) ** 0.7), C_DEEP)
        # no light / core at f16 (they enter with lag)
    elif f == 17:
        # elongated proto comet pointing right: outer first, light still absent
        spine = catmull_rom([(286, 216), (326, 176), (380, 164), (428, 174), (466, 154)], n_per=14)
        u = np.linspace(0, 1, len(spine))
        hw = np.interp(u, [0, 0.2, 0.5, 0.78, 0.93, 1.0], [7, 24, 36, 34, 26, 7])
        draw_poly(dr, ribbon_poly(spine, hw), C_BASE)
        # mane/horn buds pointing back-up
        for i, (um, L, ang) in enumerate(((0.42, 30, -112), (0.58, 38, -104), (0.74, 30, -96))):
            j = int(um * (len(spine) - 1))
            p = spine[j] + np.array([0, -hw[j] * 0.75])
            draw_poly(dr, flame_tongue(p[0], p[1], math.cos(math.radians(ang)), math.sin(math.radians(ang)), L, 14, bend=-0.22, n=9), C_BASE)
        # proto jaws: upper snout + lower jaw separated (open)
        Hb = np.array([424.0, 168.0])
        draw_poly(dr, flame_tongue(Hb[0], Hb[1] - 8, 0.96, -0.15, 82, 31, bend=0.14, n=11), C_BASE)
        draw_poly(dr, flame_tongue(Hb[0], Hb[1] + 4, 0.90, 0.42, 58, 21, bend=-0.10, n=10), C_BASE)
        # dark2 on underside
        spine_d = spine.copy()[4:-2] + np.array([0.0, 14.0])
        hwd = np.linspace(4, 10, len(spine_d))
        draw_poly(dr, ribbon_poly(spine_d, hwd), C_DARK2)
        # deepest patch appears on lower jaw / underside rim
        pj = arc_pts(Hb[0] + 16, Hb[1] + 22, 18, 20, 92, n=12)
        draw_poly(dr, ribbon_poly(pj, np.linspace(1.5, 3.5, 12)), C_DEEP)
    else:  # f == 18
        spine = catmull_rom([(266, 216), (312, 162), (374, 146), (442, 156), (492, 146)], n_per=14)
        u = np.linspace(0, 1, len(spine))
        hw = np.interp(u, [0, 0.18, 0.45, 0.70, 0.88, 1.0], [7, 28, 42, 40, 32, 8])
        # mane spikes behind
        for um, L, ang in ((0.34, 34, -110), (0.48, 46, -104), (0.62, 50, -96), (0.76, 42, -84)):
            j = int(um * (len(spine) - 1))
            p = spine[j] + np.array([0, -hw[j] * 0.72])
            draw_poly(dr, flame_tongue(p[0], p[1], math.cos(math.radians(ang)), math.sin(math.radians(ang)), L, 15, bend=-0.2, n=9), C_BASE)
        draw_poly(dr, ribbon_poly(spine, hw), C_BASE)
        Hb = np.array([468.0, 156.0])
        draw_poly(dr, flame_tongue(Hb[0], Hb[1] - 10, 0.96, -0.15, 92, 35, bend=0.12, n=12), C_BASE)
        draw_poly(dr, flame_tongue(Hb[0], Hb[1] + 4, 0.90, 0.46, 68, 24, bend=-0.10, n=11), C_BASE)
        # horn buds
        draw_poly(dr, flame_tongue(Hb[0] - 6, Hb[1] - 22, -0.62, -0.78, 36, 12, bend=-0.2, n=9), C_BASE)
        # mouth glow + light split enters 2 frames after outer burst
        draw_poly(dr, flame_tongue(Hb[0] + 12, Hb[1] + 2, 0.98, 0.10, 52, 17, bend=0.05, n=10), C_LIGHT2)
        u_l = np.linspace(0.30, 0.82, 36)
        pl = polyline_resample(spine, 80)
        ul = np.linspace(0, 1, 80)
        sel = (ul >= 0.28) & (ul <= 0.84)
        cen = pl[sel] + np.array([0.0, -10.0])
        hwl = np.interp(np.linspace(0.28, 0.84, len(cen)), u, hw) * 0.50
        draw_poly(dr, ribbon_poly(cen, hwl * 0.5 * np.sin(np.pi * np.linspace(0, 1, len(cen))) ** 0.5 + 0.4), C_LIGHT)
        draw_poly(dr, flame_tongue(Hb[0], Hb[1] - 6, 0.96, -0.10, 58, 13, bend=0.10, n=9), C_LIGHT)
        # dark2 underside
        sel2 = (ul >= 0.10) & (ul <= 0.86)
        cen2 = pl[sel2] + np.array([0.0, 13.0])
        hwd = np.interp(np.linspace(0.10, 0.86, len(cen2)), u, hw) * 0.28
        draw_poly(dr, ribbon_poly(cen2, hwd), C_DARK2)
        # deep edge starts pressing lower jaw / belly
        pa = arc_pts(Hb[0] + 12, Hb[1] + 20, 24, 16, 86, n=14)
        draw_poly(dr, ribbon_poly(pa, np.linspace(1.5, 4.0, 14)), C_DEEP)




# ----------------------------------------------------------------------------
# Phase C/D/E: full fire dragon (f19-35 body; chunks + embers separate)
# ----------------------------------------------------------------------------
SPINE_CTRL = np.array([
    (148, 138), (186, 92), (246, 78), (312, 112), (354, 188),
    (396, 214), (438, 194), (478, 164), (512, 146), (542, 136)
], float)
SPINE_U = np.array([0.0, 0.07, 0.20, 0.36, 0.52, 0.63, 0.74, 0.85, 0.93, 1.0])
SPINE_HW = np.array([8, 20, 34, 40, 46, 38, 28, 27, 21, 5], float)
WAVES = np.array([
    [0, 0, 0, 0, 0, 0, 0, 0, 0, 0],
    [0, -5, -9, -5, 3, 5, 1, -4, -2, 0],
    [0, 4, 7, 4, -5, -7, -3, 2, 1, 0],
], float)
LUNGE = [0, 0, 2, 3, 5, 7, 9, 10, 11, 12, 12, 12, 12, 12, 12, 12, 12]       # f19..35
DIP = [0, 0, 0, 1, 1, 2, 2, 3, 4, 5, 6, 8, 10, 11, 12, 13, 14]
JAW = [10, 18, 10, 20, 12, 22, 14, 16, 12, 18, 10, 16, 12, 10, 8, 6, 5]          # per 2-frame pose (f19..35)
BELLY = [1.0, 1.08, 0.96, 1.08, 0.97, 1.05, 0.95, 0.98, 0.94, 0.90, 0.86, 0.82, 0.78, 0.74, 0.70, 0.68, 0.64]
SW_R0 = [44, 52, 57, 58, 58, 57, 54, 50, 44, 38, 32, 26, 20, 15, 10, 6, 0]       # f19..35
SW_A0 = [-52, -48, -45, -40, -34, -27, -19, -10, 0, 12, 26, 42, 60, 78, 96, 112, 126]
# body slice along spine u ∈ [u0,u1]; every layer has its own birth / erosion timing
O_U0 = [.24, .10, 0, 0, 0, 0, 0, 0, .05, .14, .24, .34, .46, .58, .69, .78, .84]
O_U1 = [1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, .985, .95, .90, .87]
L_U0 = [.46, .30, .16, .05, .01, 0, 0, 0, 0, 0, .03, .10, .20, .34, .48, .60, .70]
L_U1 = [1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, .985, .95, .90, .86]
C_U0 = [.62, .46, .30, .16, .06, .01, 0, 0, 0, 0, 0, .02, .07, .16, .28, .42, .55]
C_U1 = [1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, .97, .92, .86]
D2_U0 = [.30, .16, .05, 0, 0, 0, 0, 0, .06, .14, .22, .30, .40, .52, .64, .74, .82]
D2_U1 = [1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, .99, .96, .92, .88]
DEEP_VIS = [0, 0, .35, .70, 1, 1, 1, 1, 1, 1, 1, 1, .85, .65, .40, .18, 0]


def spine_at(f):
    idx = f - 19
    idx = int(clamp(idx, 0, 16))
    phase = ((f - 19) // 2) % 3
    dx = LUNGE[idx]; dy = DIP[idx]
    ctrl = SPINE_CTRL.copy()
    ctrl[:, 1] += WAVES[phase]
    ctrl[:, 0] += dx
    ctrl[:, 1] += dy
    dense = catmull_rom(ctrl, n_per=14)
    u = np.linspace(0, 1, len(dense))
    hw = np.interp(u, SPINE_U, SPINE_HW) * np.interp(u, [0, .3, .7, 1], [1, BELLY[idx], 0.8, 1])
    return dense, u, hw, phase, dx, dy


def sub_ribbon(center, u, hw, u0, u1, n=64, offset=0.0, wscale=1.0, wmin=0.0):
    u0 = clamp(u0, 0.0, 1.0); u1 = clamp(u1, 0.0, 1.0)
    if u1 - u0 < 0.015:
        return None, None, None
    uu = np.linspace(u0, u1, n)
    cx = np.interp(uu, u, center[:, 0]); cy = np.interp(uu, u, center[:, 1])
    h = np.interp(uu, u, hw) * wscale
    p = np.stack([cx, cy], 1)
    tang = np.gradient(p, axis=0)
    tl = np.hypot(tang[:, 0], tang[:, 1]) + 1e-6
    nrm = np.stack([-tang[:, 1] / tl, tang[:, 0] / tl], 1)
    if nrm[:, 1].mean() > 0.25:
        nrm = -nrm
    if offset != 0.0:
        p = p + nrm * offset
    # pointed taper at cut front during growth / erosion
    if u0 > 0.02 and u1 < 0.98:
        pass
    taper = np.ones_like(h)
    if u0 > 0.015:
        taper *= np.clip((uu - u0) / 0.055, 0, 1) ** 0.7
    if u1 < 0.985:
        taper *= np.clip((u1 - uu) / 0.045, 0, 1) ** 0.6
    h = h * taper + wmin * (0.3 + 0.7 * taper)
    return p, h, nrm


def point_on(center, u, f_u):
    x = np.interp(f_u, u, center[:, 0]); y = np.interp(f_u, u, center[:, 1])
    tang = np.array([np.interp(f_u + 0.01, u, center[:, 0]) - np.interp(f_u - 0.01, u, center[:, 0]),
                     np.interp(f_u + 0.01, u, center[:, 1]) - np.interp(f_u - 0.01, u, center[:, 1])])
    tang = tang / (np.hypot(*tang) + 1e-6)
    up = np.array([tang[1], -tang[0]])
    if up[1] > 0:
        up = -up
    return np.array([x, y]), tang, up


def draw_dragon(cv, f):
    dr = cv.dr
    idx = f - 19
    center, u, hw, phase, dx, dy = spine_at(f)
    # ---------------- tail swirl (curled fire tail) ----------------
    r0 = SW_R0[idx]
    if r0 > 14:
        scx = 122.0 + dx * 0.18
        scy = 158.0 + dy * 0.35
        a0 = SW_A0[idx]
        sw = spiral_center(scx, scy, r0, 9.0, a0, 1.18, n=64)
        us = np.linspace(0, 1, 64)
        hws = 3.5 + 0.21 * r0 * (1 - us) ** 0.55 * (0.80 + 0.22 * np.cos(2 * np.pi * us * 1.25 + phase))
        # dark2 outer band of swirl
        if f >= 19:
            sw_d = spiral_center(scx, scy, r0 * 1.02, 12.0, a0 + 8, 1.16, n=46)
            hwd = 2.0 + 2.0 + 0.09 * r0 * np.sin(np.pi * np.linspace(0, 1, 46) ** 0.7) ** 0.6
            draw_poly(dr, ribbon_poly(sw_d, hwd * 0.5), C_DARK2)
        # swirl rim tongues (3 spikes, discrete per pose)
        for i in range(3):
            ui = 0.08 + i * 0.16 + (0.02 if phase == 1 else -0.015 if phase == 2 else 0)
            j = int(clamp(ui, 0, 0.9) * 63)
            p = sw[j]
            tan = sw[min(63, j + 1)] - sw[max(0, j - 1)]
            tan = tan / (np.hypot(*tan) + 1e-6)
            outv = np.array([p[0] - scx, p[1] - scy]); outv = outv / (np.hypot(*outv) + 1e-6)
            L = (16, 24, 13)[i] * (0.7 + 0.35 * r0 / 58.0)
            draw_poly(dr, flame_tongue(p[0], p[1], outv[0] * 0.8 + tan[0] * 0.5, outv[1] * 0.8 + tan[1] * 0.5, L, L * 0.48, bend=0.25, n=8), C_BASE)
        # outer swirl ribbon
        draw_poly(dr, ribbon_poly(sw, hws), C_BASE)
        # deep edge patch on bottom outer part of swirl (local arc only)
        if DEEP_VIS[idx] > 0 and f <= 31:
            pe = spiral_center(scx, scy, r0 * 1.02, r0 * 0.86, a0 + 82, 0.36, n=20)
            ue = np.linspace(0, 1, 20)
            draw_poly(dr, ribbon_poly(pe, 1.6 + 7.5 * DEEP_VIS[idx] * np.sin(np.pi * ue) ** 0.7), C_DEEP)
        # swirl light band (enters f20+)
        if f >= 20 and r0 > 20:
            sw_l = spiral_center(scx - 3, scy - 3, r0 * 0.72, 11.0, a0 - 12, 1.12, n=40)
            usl = np.linspace(0, 1, 40)
            hwl = 1.0 + 0.12 * r0 * np.sin(np.pi * usl ** 0.75) ** 0.8
            draw_poly(dr, ribbon_poly(sw_l, hwl), C_LIGHT)
            if f >= 22:
                sw_c = spiral_center(scx - 3, scy - 3, r0 * 0.45, 10.0, a0 - 2, 1.02, n=28)
                hwc = 0.8 + 0.06 * r0 * np.sin(np.pi * np.linspace(0, 1, 28) ** 0.8)
                draw_poly(dr, ribbon_poly(sw_c, hwc), C_LIGHT2)
    # ---------------- mane / back flames behind body ----------------
    mane_u = [0.27, 0.34, 0.41, 0.48, 0.55, 0.62, 0.69, 0.76, 0.83, 0.88]
    mane_L = [28, 42, 30, 48, 34, 50, 32, 42, 28, 22]
    shift = [0, 1, -1, 0, 1, -1, 0][phase]
    for i, mu in enumerate(mane_u):
        if mu < O_U0[idx] or mu > O_U1[idx]:
            continue
        j = int(mu * 0.99 * (len(center) - 1))
        p = center[j]
        _, tang, up = point_on(center, u, mu)
        hloc = float(np.interp(mu, u, hw))
        base = p + up * hloc * 0.72
        L = mane_L[i] * [1.0, 1.14, 0.86][phase] * (0.9 + 0.1 * ((i + shift) % 3))
        dirv = -tang * 0.72 + up * 0.78 + np.array([0.0, -0.08 * (i % 2)])
        draw_poly(dr, flame_tongue(base[0], base[1], dirv[0], dirv[1], L, 15 + 3 * (i % 2), bend=-0.24 - 0.06 * (phase - 1), n=10), C_BASE)
    # ---------------- outer body silhouette ----------------
    if idx == 0:
        p_br, h_br, _ = sub_ribbon(center, u, hw, 0.0, 0.30, n=26, wscale=0.92, wmin=0.4)
        if p_br is not None:
            draw_poly(dr, ribbon_poly(p_br, h_br), C_BASE)
    p_o, h_o, _ = sub_ribbon(center, u, hw, O_U0[idx], O_U1[idx], n=72, wscale=1.0, wmin=0.4)
    if p_o is not None:
        draw_poly(dr, ribbon_poly(p_o, h_o), C_BASE)
        # rim short tongues along body (jagged silhouette, 4 positions per pose pattern)
        rim_u = [0.28, 0.46, 0.58, 0.72]
        rng_shift = [0.0, 0.025, -0.02][phase]
        for i, ru in enumerate(rim_u):
            ru2 = ru + rng_shift
            if ru2 < O_U0[idx] + 0.03 or ru2 > min(O_U1[idx], 0.86):
                continue
            j = int(ru2 * (len(p_o) - 1))
            j = int(clamp(j, 2, len(p_o) - 3))
            tan = p_o[j + 1] - p_o[j - 1]; tan = tan / (np.hypot(*tan) + 1e-6)
            upv = np.array([tan[1], -tan[0]])
            if upv[1] > 0:
                upv = -upv
            side = upv if i % 2 == 0 else -upv
            base = p_o[j] + side * h_o[j] * 0.72
            L = (16 if i % 2 == 0 else 12) * (0.85 + 0.25 * ((i + phase) % 2))
            dirv = side * 0.85 - tan * 0.35
            draw_poly(dr, flame_tongue(base[0], base[1], dirv[0], dirv[1], L, L * 0.52, bend=0.22, n=8), C_BASE)
    # ---------------- dark2 second layer (belly side) ----------------
    if D2_U0[idx] < 0.90 and D2_U1[idx] - D2_U0[idx] > 0.02:
        # offset belly side = negative up normal; sub_ribbon offset positive goes +normal(up) -> use negative offset
        p_d, h_d, _ = sub_ribbon(center, u, hw, D2_U0[idx], D2_U1[idx], n=56, offset=0.0, wscale=1.0, wmin=0.0)
        if p_d is not None:
            # shift toward belly side by -0.27 * local hw
            tang = np.gradient(p_d, axis=0); tl = np.hypot(tang[:, 0], tang[:, 1]) + 1e-6
            nrm = np.stack([-tang[:, 1] / tl, tang[:, 0] / tl], 1)
            if nrm[:, 1].mean() > 0.25:
                nrm = -nrm
            hbase_d = np.interp(np.linspace(D2_U0[idx], D2_U1[idx], len(p_d)), u, hw)
            pd2 = p_d - nrm * (hbase_d * 0.30)[:, None]
            taper_d = np.ones_like(hbase_d)
            if D2_U0[idx] > 0.03:
                taper_d *= np.clip((np.linspace(D2_U0[idx], D2_U1[idx], len(p_d)) - D2_U0[idx]) / 0.06, 0, 1) ** 0.7
            if D2_U1[idx] < 0.97:
                taper_d *= np.clip((D2_U1[idx] - np.linspace(D2_U0[idx], D2_U1[idx], len(p_d))) / 0.055, 0, 1) ** 0.6
            hd2 = hbase_d * 0.31 * taper_d * (0.80 + 0.20 * np.sin(np.pi * np.linspace(0, 1, len(hbase_d)) ** 0.8))
            draw_poly(dr, ribbon_poly(pd2, hd2), C_DARK2)
        # 3 underside dark tongues following flow
        for i, mu in enumerate((0.40, 0.54, 0.68)):
            if mu < D2_U0[idx] + 0.03 or mu > D2_U1[idx] - 0.03:
                continue
            p, tang, up = point_on(center, u, mu)
            hloc = float(np.interp(mu, u, hw))
            base = p - up * hloc * 0.66
            dirv = -up * 0.80 + tang * 0.35
            L = 26 + 8 * (i % 2)
            draw_poly(dr, flame_tongue(base[0], base[1], dirv[0], dirv[1], L, L * 0.42, bend=0.2, n=8), C_DARK2)
    # ---------------- light split (#FFC24A) ----------------
    if L_U0[idx] < 0.90 and L_U1[idx] - L_U0[idx] > 0.02:
        u0, u1 = L_U0[idx], L_U1[idx]
        n_l = 60
        uu = np.linspace(u0, u1, n_l)
        cx = np.interp(uu, u, center[:, 0]); cy = np.interp(uu, u, center[:, 1])
        pl = np.stack([cx, cy], 1)
        tang = np.gradient(pl, axis=0); tl = np.hypot(tang[:, 0], tang[:, 1]) + 1e-6
        nrm = np.stack([-tang[:, 1] / tl, tang[:, 0] / tl], 1)
        if nrm[:, 1].mean() > 0.25:
            nrm = -nrm
        h_base = np.interp(uu, u, hw)
        # shift toward upper/front lit side
        pl2 = pl + nrm * (h_base * 0.19)[:, None]
        h_l = h_base * 0.51
        taper = np.ones_like(h_l)
        if u0 > 0.015:
            taper *= (uu - u0) / 0.055
            taper = np.clip(taper, 0, 1) ** 0.7
        if u1 < 0.985:
            taper *= np.clip((u1 - uu) / 0.045, 0, 1) ** 0.6
        h_l = h_l * taper * (0.92 + 0.08 * np.sin(np.linspace(0, np.pi, n_l) ** 0.8))
        draw_poly(dr, ribbon_poly(pl2, h_l), C_LIGHT)
    # ---------------- core (#FFD98A) ----------------
    if C_U0[idx] < 0.92 and C_U1[idx] - C_U0[idx] > 0.02 and f >= 20:
        u0, u1 = C_U0[idx], C_U1[idx]
        n_c = 46
        uu = np.linspace(u0, u1, n_c)
        cx = np.interp(uu, u, center[:, 0]); cy = np.interp(uu, u, center[:, 1])
        pc = np.stack([cx, cy], 1)
        tang = np.gradient(pc, axis=0); tl = np.hypot(tang[:, 0], tang[:, 1]) + 1e-6
        nrm = np.stack([-tang[:, 1] / tl, tang[:, 0] / tl], 1)
        if nrm[:, 1].mean() > 0.25:
            nrm = -nrm
        h_base = np.interp(uu, u, hw)
        pc2 = pc + nrm * (h_base * 0.23)[:, None]
        h_c = h_base * 0.29
        taper = np.ones_like(h_c)
        if u0 > 0.015:
            taper = np.clip((uu - u0) / 0.055, 0, 1) ** 0.7
        if u1 < 0.985:
            taper *= np.clip((u1 - uu) / 0.045, 0, 1) ** 0.6
        h_c = h_c * taper + 0.4
        draw_poly(dr, ribbon_poly(pc2, h_c), C_LIGHT2)
    # flow-aligned main-color bites cut from the belly side through the light & core
    # (after core: splits the bright mass into lobed flame tongues instead of one smooth banana)
    if L_U0[idx] < 0.90 and L_U1[idx] - L_U0[idx] > 0.02:
        u0, u1 = L_U0[idx], L_U1[idx]
        for bi, (mu, mul, wid, fwd) in enumerate(((0.26, 1.50, 0.86, 0.30), (0.47, 1.72, 0.98, 0.40), (0.69, 1.46, 0.82, 0.34))):
            if mu < u0 + 0.05 or mu > u1 - 0.09:
                continue
            pb, tangb, upb = point_on(center, u, mu)
            hloc = float(np.interp(mu, u, hw))
            base = pb - upb * hloc * 1.02
            dirv = upb * 0.92 + tangb * fwd
            draw_poly(dr, flame_tongue(base[0], base[1], dirv[0], dirv[1], hloc * mul, hloc * wid, bend=0.16 * (1 if bi % 2 == 0 else -1), n=12), C_BASE)
            # small secondary notch next to each main bite (大小对比)
            mu2 = mu + 0.055
            if mu2 < u1 - 0.06:
                pb2, tang2, up2 = point_on(center, u, mu2)
                hl2 = float(np.interp(mu2, u, hw))
                b2 = pb2 - up2 * hl2 * 0.98
                d2 = up2 * 0.94 + tang2 * (fwd + 0.12)
                draw_poly(dr, flame_tongue(b2[0], b2[1], d2[0], d2[1], hl2 * 0.82, hl2 * 0.52, bend=-0.2, n=9), C_BASE)
    # ---------------- head: horns, mouth glow, upper/lower jaws ----------------
    hj, tangh, uph = point_on(center, u, 0.90)
    jaw_open = JAW[idx]
    grow_head = 1.10
    if idx == 0:
        grow_head = 0.80
    elif idx == 1:
        grow_head = 0.94
    # horns (drawn first, behind head)
    for hx, Lh, Wd in ((0.0, 42, 13), (8.0, 27, 10)):
        b = hj + tangh * (2 + hx) + uph * (18 if hx == 0 else 13)
        dv = -tangh * 0.72 + uph * 0.80
        draw_poly(dr, flame_tongue(b[0], b[1], dv[0], dv[1], Lh * grow_head * (1.0 if phase != 1 else 1.12), Wd * 1.08, bend=-0.25, n=10), C_BASE)
    # cheek spikes
    for ck in range(2):
        b = hj - tangh * (20 + ck * 6) - uph * (2 + ck * 8)
        dv = -tangh * 0.92 + uph * (0.12 + 0.1 * ck)
        draw_poly(dr, flame_tongue(b[0], b[1], dv[0], dv[1], (26 - ck * 7) * grow_head, 10, bend=0.18, n=8), C_BASE)
    # mouth glow between jaws (light enters late)
    mouth_dir = tangh * math.cos(math.radians(jaw_open * 0.45)) + np.array([0.0, math.sin(math.radians(jaw_open * 0.45))])
    if f >= 18:
        bm = hj + tangh * 2 - uph * 1
        draw_poly(dr, flame_tongue(bm[0], bm[1], mouth_dir[0], mouth_dir[1], 54 * grow_head, 18, bend=0.03, n=10),
                  C_HOT if (f >= 22 and phase in (1, 2)) else C_LIGHT2)
    # upper snout
    bu = hj - tangh * 6 + uph * 8
    du = tangh + uph * 0.14
    Lu = 84 * grow_head
    draw_poly(dr, flame_tongue(bu[0], bu[1], du[0], du[1], Lu, 33, bend=0.12, n=13), C_BASE)
    # lower jaw (rotated down by jaw_open)
    jaw_rad = math.radians(jaw_open)
    dl = np.array([math.cos(jaw_rad) * tangh[0] + math.sin(jaw_rad) * (-tangh[1] * 0) + 0.0, 0.0])
    # rotate tangh toward -uph (down) by jaw_rad
    dl = tangh * math.cos(jaw_rad) - uph * math.sin(jaw_rad)
    bl = hj - tangh * 10 - uph * 10
    Ll = 64 * grow_head
    draw_poly(dr, flame_tongue(bl[0], bl[1], dl[0], dl[1], Ll, 22, bend=-0.10, n=11), C_BASE)
    # light on upper snout / head
    f_light_head = f >= 18
    if f_light_head:
        blu = bu + tangh * 6 + uph * 3
        draw_poly(dr, flame_tongue(blu[0], blu[1], du[0], du[1], Lu * 0.70, 15, bend=0.10, n=10), C_LIGHT)
    if f >= 20:
        bcu = bu + tangh * 14 + uph * 4
        draw_poly(dr, flame_tongue(bcu[0], bcu[1], du[0], du[1], Lu * 0.48, 7.5, bend=0.08, n=9), C_LIGHT2)
    # lower jaw light/core
    if f >= 19:
        bll = bl + dl * 8 - uph * 1
        draw_poly(dr, flame_tongue(bll[0], bll[1], dl[0], dl[1], Ll * 0.58, 9, bend=-0.08, n=9), C_LIGHT)
    # whisker flame from snout tip (curling forward/up) - light layer
    if f >= 19:
        tip_u = bu + du * Lu
        wdir = tangh * 0.75 + uph * 0.60
        draw_poly(dr, flame_tongue(tip_u[0], tip_u[1], wdir[0], wdir[1], 42, 7, bend=0.35, n=10), C_LIGHT)
        if f >= 21:
            draw_poly(dr, flame_tongue(tip_u[0] - 4, tip_u[1] + 2, wdir[0], wdir[1] - 0.1, 26, 4, bend=0.3, n=9), C_LIGHT2)
    # ---------------- deepest edge patches + occlusion wedges ----------------
    dv = DEEP_VIS[idx]
    if dv > 0.05 and p_o is not None:
        # belly bottom local edge patches (thick arcs pressed on partial rim)
        specs = [(0.24, 0.10, 1.0), (0.42, 0.12, 1.0), (0.60, 0.09, 0.85)]
        for si, (c0, span, wtx) in enumerate(specs):
            if dv < (0.4 if si == 2 else 0.15):
                continue
            a0 = max(c0, O_U0[idx] + 0.01); a1 = min(c0 + span, O_U1[idx] - 0.01)
            if a1 - a0 < 0.03:
                continue
            us = np.linspace(a0, a1, 18)
            cx = np.interp(us, u, center[:, 0]); cy = np.interp(us, u, center[:, 1])
            pp = np.stack([cx, cy], 1)
            tt = np.gradient(pp, axis=0); tl = np.hypot(tt[:, 0], tt[:, 1]) + 1e-6
            nn = np.stack([-tt[:, 1] / tl, tt[:, 0] / tl], 1)
            if nn[:, 1].mean() > 0.25:
                nn = -nn
            hb = np.interp(us, u, hw)
            # belly side boundary shifted slightly inward
            bpts = pp - nn * (hb * 0.90)[:, None]
            th = (4.0 + 10.5 * dv * wtx) * np.sin(np.pi * np.linspace(0, 1, len(us))) ** 0.62
            if th.max() < 2.0:
                continue
            draw_poly(dr, ribbon_poly(bpts, th * 0.62), C_DEEP)
        # occlusion wedge under neck / behind jaw
        if dv > 0.45:
            po = hj - tangh * 24 - uph * 16
            draw_poly(dr, flame_tongue(po[0], po[1], -tangh[0] * 0.5 + 0.2, 0.65, 30 * dv, 12 * dv, bend=0.2, n=8), C_DEEP)
    # deep edge on lower jaw underside (presses last)
    if dv > 0.55:
        pj0 = bl + dl * (Ll * 0.20) - uph * 6
        pj1 = bl + dl * (Ll * 0.66) - uph * 5
        draw_tapered_stroke(dr, catmull_rom([pj0, (pj0 + pj1) * 0.5 - uph * 3, pj1], n_per=6),
                            3.2 + 6.0 * dv * np.sin(np.pi * np.linspace(0, 1, 13)) ** 0.6, C_DEEP)
    # ---------------- white-hot eye / chest / swirl heart (hot layer) ----------------
    if f >= 21:
        hot_s = [0.55, 0.85, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 0.95, 0.9, 0.82, 0.72, 0.62, 0.5, 0.42, 0.34, 0.26][idx]
        # eye
        eye = hj + tangh * 20 + uph * 9
        if idx <= 13:
            diamond(dr, eye[0], eye[1], 4.8 * hot_s, C_HOT, rot=math.atan2(tangh[1], tangh[0]), stretch=1.6)
        # chest / belly heart
        ch, _, _ = point_on(center, u, 0.55)
        ch = ch + np.array([0, -4])
        if ch[0] < 630:
            draw_poly(dr, flame_tongue(ch[0], ch[1], tangh[0], tangh[1] - 0.3, 20 * hot_s, 11 * hot_s, bend=0.25, n=9), C_HOT)
        # swirl center
        if r0 > 16 and idx <= 12:
            diamond(dr, 122.0 + dx * 0.18, 158.0 + dy * 0.35, 4.2 * hot_s, C_HOT, rot=0.6 + 0.2 * phase, stretch=1.4)


