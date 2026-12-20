#!/usr/bin/env python3
"""⑦ 一斩成龙 · 脱体碎火片/碎块/火星 + 冲击波/热浪/火结 + 地面影/余烬余晖绘制。"""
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
from m07_draw_charge_slash import SLASH_LAG
from m07_draw_burst_dragon import LUNGE, DIP, BURST_Q

# ----------------------------------------------------------------------------
# detached flakes, chunks, sparks, shockwave, heat waves
# ----------------------------------------------------------------------------
def _make_flakes():
    rng = np.random.default_rng(707)
    flakes = []
    # slash-tail flakes (f11-16): shed from ribbon tail along its tangent
    for birth in range(11, 17):
        k = min(5, birth - 10)
        th_h = THETA[min(birth, 15)]; th_t = th_h - SLASH_LAG[k]
        for q in range(2):
            ang = math.radians(th_t - rng.uniform(0, 8))
            r = BLADE_R + rng.uniform(-10, 10)
            pos = np.array([SHOULDER[0] + r * math.cos(ang), SHOULDER[1] + r * math.sin(ang)])
            tan = np.array([-math.sin(ang), math.cos(ang)]) * -1.0  # back toward tail
            vel = tan * rng.uniform(4.0, 7.0) + np.array([rng.uniform(-1.5, 0.5), rng.uniform(-1.5, 1.0)])
            flakes.append(dict(birth=birth, life=int(rng.integers(6, 10)), pos=pos, vel=vel,
                               size=rng.uniform(5, 9), col=[C_BASE, C_MID, C_DARK2, C_LIGHT][int(rng.integers(0, 4))],
                               rot=rng.uniform(0, 6.28)))
    # tail-whip flakes (f24-32): leave the swirl / belly area, drift back-left & up
    for birth in (24, 25, 27, 28, 29, 30, 31, 32):
        idx = int(clamp(birth - 19, 0, 16))
        base_sw = np.array([122 + LUNGE[idx] * 0.18, 158 + DIP[idx] * 0.35])
        ang = rng.uniform(2.0, 4.6)
        pos = base_sw + np.array([math.cos(ang), math.sin(ang)]) * rng.uniform(30, 58)
        vel = np.array([rng.uniform(-3.6, -1.2), rng.uniform(-2.6, -0.4)])
        flakes.append(dict(birth=birth, life=int(rng.integers(7, 13)), pos=pos, vel=vel,
                           size=rng.uniform(6, 11), col=[C_BASE, C_DARK2, C_MID, C_LIGHT][int(rng.integers(0, 4))],
                           rot=rng.uniform(0, 6.28)))
    return flakes


def _make_chunks():
    """Larger ember chunks when the body breaks apart (f31-38)."""
    rng = np.random.default_rng(909)
    chunks = []
    # positions in design coords on the dragon; drift along follow-through direction (right/up)
    base_pts = [((150, 140), 31, 10.5, 15), ((235, 86), 31, 9.5, 14), ((310, 122), 32, 8.5, 13),
                ((362, 198), 32, 9.5, 15), ((432, 190), 33, 8.0, 12), ((482, 158), 34, 6.5, 11),
                ((530, 140), 35, 5.0, 9), ((118, 168), 33, 7.0, 10), ((555, 152), 35, 4.5, 8), ((392, 216), 34, 6.0, 10)]
    for (bx, by), birth, vx, vy in base_pts:
        chunks.append(dict(birth=birth, life=12, pos=np.array([bx + 14, by + 4]), vel=np.array([vx * 0.62, -vy * 0.55]),
                           size=rng.uniform(11, 17), col=[C_BASE, C_DARK2, C_MID][len(chunks) % 3],
                           rot=rng.uniform(0, 6.28)))
    return chunks


FLAKES = _make_flakes()
CHUNKS = _make_chunks()


def _make_sparks():
    rng = np.random.default_rng(1307)
    sparks = []
    # impact sparks (f16-20): fan out rightward, fast, short lived
    for i in range(12):
        ang = math.radians(rng.uniform(-75, 65))
        spd = rng.uniform(7, 14)
        sparks.append(dict(birth=int(rng.integers(15, 18)), life=int(rng.integers(5, 10)),
                           pos=np.array([352.0, 207.0]) + rng.uniform(0, 16) * np.array([math.cos(ang), math.sin(ang)]),
                           vel=np.array([math.cos(ang) * spd, math.sin(ang) * spd - 0.6]),
                           size=rng.uniform(1.8, 3.4), col=[C_HOT, C_LIGHT2, C_LIGHT][i % 3]))
    # dragon / settle lingering sparks (f22-38): sparse, along forward drift
    for i in range(15):
        birth = int(rng.integers(22, 37))
        idx = int(clamp(birth - 19, 0, 16))
        mu = rng.uniform(0.15, 0.92)
        sx = 140 + mu * 430 + LUNGE[idx]
        sy = 150 - 50 * math.sin(mu * 3.0) + DIP[idx] + rng.uniform(-18, 22)
        sparks.append(dict(birth=birth, life=int(rng.integers(5, 11)), pos=np.array([sx, sy]),
                           vel=np.array([rng.uniform(2.2, 5.5), rng.uniform(-2.6, -0.5)]),
                           size=rng.uniform(1.5, 2.8), col=[C_HOT, C_LIGHT2, C_LIGHT][i % 3]))
    # final lingering sparks f33-38
    for i in range(6):
        birth = int(rng.integers(33, 39))
        sparks.append(dict(birth=birth, life=8, pos=np.array([rng.uniform(360, 520), rng.uniform(160, 260)]),
                           vel=np.array([rng.uniform(0.5, 1.8), rng.uniform(-1.6, -0.4)]),
                           size=rng.uniform(1.6, 2.6), col=[C_HOT, C_LIGHT2][i % 2]))
    return sparks


SPARKS = _make_sparks()


def draw_flakes_chunks(cv, f):
    dr = cv.dr
    for fl in FLAKES:
        age = f - fl['birth']
        if age < 0 or age >= fl['life']:
            continue
        u = age / fl['life']
        pos = fl['pos'] + fl['vel'] * age * (1.0 - 0.22 * u) + np.array([0.0, 0.5 * age * age * 0.22])
        sz = fl['size'] * (1.0 - 0.55 * u)
        ang = fl['rot'] + age * 0.55 + (0.5 if fl['col'] == C_BASE else -0.4)
        vel = fl['vel']
        # teardrop tongue aligned with velocity
        draw_poly(dr, flame_tongue(pos[0] - vel[0] * 0.7, pos[1] - vel[1] * 0.7, vel[0], vel[1], sz * 2.1, sz * 0.9, bend=0.25, n=8), fl['col'])
    for ch in CHUNKS:
        age = f - ch['birth']
        if age < 0 or age >= ch['life']:
            continue
        u = age / ch['life']
        pos = ch['pos'] + ch['vel'] * age * (1.0 - 0.28 * u) + np.array([0.0, 0.35 * age * age * 0.30])
        if pos[0] < SAFE + 14 or pos[0] > mk.W - SAFE - 14 or pos[1] < SAFE + 12 or pos[1] > mk.H - SAFE - 12:
            continue
        sz = ch['size'] * (1.0 - 0.62 * u) * (0.9 + 0.12 * math.sin(age * 2.4))
        ang = ch['rot'] + age * 0.32
        # jagged ember chunk (teardrop) + small attached light/dark tip
        draw_poly(dr, flame_tongue(pos[0] - math.cos(ang) * sz, pos[1] - math.sin(ang) * sz, math.cos(ang), math.sin(ang), sz * 1.7, sz, bend=0.22, n=8), ch['col'])
        if u < 0.55 and ch['col'] != C_DARK2:
            draw_poly(dr, flame_tongue(pos[0] - math.cos(ang) * sz * 0.2, pos[1] - math.sin(ang) * sz * 0.2, math.cos(ang), math.sin(ang), sz * 0.9, sz * 0.42, bend=0.15, n=7), C_LIGHT if u < 0.3 else C_MID)


def draw_sparks(cv, f):
    dr = cv.dr
    for i, sp in enumerate(SPARKS):
        age = f - sp['birth']
        if age < 0 or age >= sp['life']:
            continue
        u = age / sp['life']
        pos = sp['pos'] + sp['vel'] * age + np.array([0.0, 0.35 * age * age])
        if pos[0] < SAFE + 6 or pos[0] > mk.W - SAFE - 6 or pos[1] < SAFE + 6 or pos[1] > mk.H - SAFE - 6:
            continue
        sz = sp['size'] * (1.0 - 0.45 * u)
        # tiny motion streak behind fast sparks
        if age >= 1 and u < 0.6:
            p0 = pos - sp['vel'] * 0.55
            draw_poly(dr, ribbon_poly(mk.catmull_rom([p0, pos], n_per=4), np.linspace(0.2, sz * 0.35, 5)), sp['col'])
        diamond(dr, pos[0], pos[1], sz, sp['col'], rot=i * 0.9 + age * 0.5)


def draw_shock_and_heat(cv, f):
    dr = cv.dr
    # impact shockwave broken arcs + radial speed spikes (f16-21)
    if 16 <= f <= 21:
        age = f - 16
        Q = BURST_Q[16] + np.array([7.0 * min(age, 3), -3.0 * min(age, 3)])
        rad = [26, 44, 62, 78, 92, 102][age]
        wd = [5.2, 4.6, 4.0, 3.2, 2.6, 2.0][age]
        for kk, (rf, col) in enumerate(((1.0, C_HOT), (0.70, C_LIGHT2))):
            rr = rad * rf
            nseg = 3 if age < 4 else 2
            for s_i in range(nseg):
                a0 = s_i * (360 / nseg) + 18 + age * 26 + kk * 32
                pts = arc_pts(Q[0], Q[1], rr, a0, a0 + 360 / nseg * 0.56, n=22, ry_scale=0.82)
                u = np.linspace(0, 1, 22)
                draw_poly(dr, ribbon_poly(pts, (wd * (1 - 0.10 * age)) * (0.35 + 0.65 * np.sin(np.pi * u) ** 0.7) * 0.5), col)
        # radial speed spikes around burst (f16-18)
        if age <= 2:
            for kk in range(10):
                ang = math.radians(-74 + kk * 15.5 + age * 3)
                r0 = 30 + age * 16; r1 = r0 + (26 - 5 * age) * (1.0 if kk % 2 == 0 else 0.62)
                p0 = Q + np.array([math.cos(ang), math.sin(ang) * 0.82]) * r0
                p1 = Q + np.array([math.cos(ang), math.sin(ang) * 0.82]) * r1
                draw_tapered_stroke(dr, mk.catmull_rom([p0, (p0 + p1) * 0.5, p1], n_per=4), np.linspace(1.8, 0.5, 9), C_SPEED)
    # heat ripple wavy lines above fire (f18-33)
    if 18 <= f <= 33:
        strength = 1.0 if f <= 29 else max(0.0, 1 - (f - 29) / 4.0)
        base_y = [70, 64, 60, 58, 60, 64, 70][int(clamp(f - 18, 0, 6))]
        for ri in range(2):
            y0 = base_y - 8 - ri * 10 - (f - 18) * 0.5
            if y0 < SAFE + 8:
                continue
            pts = []
            for sx in np.linspace(330 + ri * 22, 540 - ri * 30, 18):
                px = sx + 5 * math.sin(0.11 * sx + f * 0.9 + ri * 1.7)
                py = y0 + 2.8 * strength * math.sin(0.17 * sx - f * 1.1 + ri * 1.2)
                pts.append((px, py))
            pts = np.asarray(pts)
            draw_tapered_stroke(dr, pts[1:-1] if len(pts) > 3 else pts, np.linspace(0.6, 1.5, len(pts) - 2 if len(pts) > 3 else len(pts)) * np.sin(np.pi * np.linspace(0, 1, len(pts) - 2 if len(pts) > 3 else len(pts))) ** 0.5, C_RIPPLE)
    # ground waves: impact burst rings then residual afterglow arcs
    if f >= 16:
        gcx, gcy = 380.0, 281.0
        if f <= 24:
            age = f - 16
            rx = 42 + age * 9.5
            for kk in range(2):
                pts = arc_pts(gcx, gcy, rx - kk * 14, 8 + age * 6 + kk * 12, 172 + age * 6 + kk * 12, n=28, ry_scale=0.14)
                u = np.linspace(0, 1, 28)
                draw_poly(dr, ribbon_poly(pts, (2.0 - 0.07 * age) * (0.3 + 0.7 * np.sin(np.pi * u) ** 0.6) * 0.5), C_RIPPLE)
        if f >= 25:
            age = f - 25
            for kk in range(2):
                rr = 104 + age * 1.2 + kk * 16
                pts = arc_pts(gcx, gcy, rr, 14 + kk * 14, 166 - kk * 18, n=26, ry_scale=0.14)
                u = np.linspace(0, 1, 26)
                wv = max(0.7, 2.0 - age * 0.07) * (0.25 + 0.75 * np.sin(np.pi * u) ** 0.6)
                draw_poly(dr, ribbon_poly(pts, wv * 0.5), C_RIPPLE)


def draw_shadow(cv, f):
    dr = cv.dr
    if f < 10:
        cx, cy, rx, ry = 255.0, 281.0, 88.0, 13.0
    elif f < 16:
        u = (f - 10) / 5.0
        cx, cy, rx, ry = lerp(255, 380, u), 281.0, lerp(88, 150, u), lerp(13, 16, u)
    else:
        cx, cy, rx, ry = 380.0, 281.0, 150.0, 16.0
    pts = mk.polygon(cx, cy, rx, ry, n=26)
    draw_poly(dr, pts, C_SHADOW)


def draw_afterglow(cv, f):
    """Settle f32-38: residual ember bed + last white-hot core + lingering motes."""
    dr = cv.dr
    if f < 32:
        return
    idx = f - 32
    k = (idx + 1) / 7.0
    cx, cy = 408.0, 279.0
    # residual ember puddle under where the dragon landed
    for i in range(5):
        ang = i * 1.3 + 0.5
        rad = (14 + 6 * (i % 3)) * (1.1 - 0.35 * k)
        ex = cx + math.cos(ang) * rad * 1.8; ey = cy + math.sin(ang) * rad * 0.34
        w = (11 - 1.4 * (i % 3)) * (1.1 - 0.3 * k); h = max(1.4, w * 0.3)
        draw_poly(dr, mk.polygon(ex, ey, w, h, n=12, rot=ang), C_DARK2 if i % 2 == 0 else C_BASE)
    # main white-hot core ember shrinks slowly toward final frame
    rx = 18 * (1.05 - 0.55 * k); ry = rx * 0.48
    draw_poly(dr, mk.polygon(cx - 6, cy - 3, rx * 1.5, ry * 1.5, n=16, jag=0.12, seed=f), C_LIGHT)
    draw_poly(dr, mk.polygon(cx - 6, cy - 3, rx * 0.95, ry * 0.95, n=14, jag=0.08, seed=f + 2), C_LIGHT2)
    draw_poly(dr, mk.polygon(cx - 8, cy - 4, max(2.0, rx * 0.42), max(1.4, ry * 0.42), n=12), C_HOT)
    # last rising core droplet above ember bed (keeps white-hot core on the final frame)
    drop_y = cy - 14 - 3.0 * idx
    drop_s = max(2.2, 5.6 - 0.42 * idx)
    draw_poly(dr, flame_tongue(cx - 8, drop_y + drop_s, 0.15, -1.0, drop_s * 2.3, drop_s, bend=0.2, n=8), C_HOT if idx >= 2 else C_LIGHT2)


