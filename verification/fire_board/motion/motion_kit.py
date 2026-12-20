#!/usr/bin/env python3
"""Motion-first fire animation kit (flat cel shapes generated from motion).

Nothing here deforms a traced bitmap or a single fixed silhouette. Every frame
is rebuilt from the motion design: blade-tip trajectory + speed profile ->
swept ribbon / smear arcs / burst / full redrawn key-pose polygons -> layered
flat shapes with independent birth & death phases.
"""
import math
import os

import numpy as np
from PIL import Image, ImageDraw

W, H, SS = 640, 360, 2
SAFE = 8
BG = (18, 13, 11)

# tutorial flat palette (r >= g >= b, dark warm bg keeps edges clean)
C_DEEP = (86, 20, 10)     # #56140A 最深压边 + 遮挡
C_DARK2 = (199, 56, 18)   # #C73812 暗部第二层
C_BASE = (232, 80, 26)    # #E8501A 外焰橙红
C_MID = (245, 122, 30)    # #F57A1E 主橙受光过渡
C_LIGHT = (255, 194, 74)  # #FFC24A 亮部受光面
C_LIGHT2 = (255, 217, 138) # #FFD98A 亮芯
C_HOT = (255, 247, 218)   # #FFF7DA 白热高光/火星
C_SHADOW = (31, 19, 15)
C_RIPPLE = (66, 35, 24)
C_SPEED = (255, 226, 170)


def clamp(x, a, b):
    return a if x < a else b if x > b else x


def lerp(a, b, u):
    return a + (b - a) * u


def ease_out(u):
    u = clamp(u, 0.0, 1.0)
    return 1 - (1 - u) ** 3


def ease_in(u):
    u = clamp(u, 0.0, 1.0)
    return u ** 2.4


def interp_keys(keys, t):
    """keys: list of (time, value) ascending; linear or smooth interp."""
    if t <= keys[0][0]:
        return keys[0][1]
    if t >= keys[-1][0]:
        return keys[-1][1]
    for (t0, v0), (t1, v1) in zip(keys[:-1], keys[1:]):
        if t0 <= t <= t1:
            u = (t - t0) / max(1e-9, t1 - t0)
            return v0 + (v1 - v0) * u
    return keys[-1][1]


def catmull_rom(pts, n_per=12, closed=False):
    pts = np.asarray(pts, float)
    if closed:
        P = np.vstack([pts[-1], pts, pts[0], pts[1]])
        segs = len(pts)
    else:
        P = np.vstack([pts[0], pts, pts[-1]])
        segs = len(pts) - 1
    out = []
    for i in range(segs):
        p0, p1, p2, p3 = P[i], P[i + 1], P[i + 2], P[i + 3]
        for k in range(n_per):
            u = k / n_per
            u2 = u * u; u3 = u2 * u
            q = 0.5 * ((2 * p1) + (-p0 + p2) * u + (2 * p0 - 5 * p1 + 4 * p2 - p3) * u2 +
                       (-p0 + 3 * p1 - 3 * p2 + p3) * u3)
            out.append(q)
    if not closed:
        out.append(pts[-1])
    return np.asarray(out, float)


def polyline_resample(pts, n):
    pts = np.asarray(pts, float)
    seg = np.sqrt(((pts[1:] - pts[:-1]) ** 2).sum(1))
    s = np.concatenate([[0], np.cumsum(seg)])
    if s[-1] < 1e-6:
        return np.repeat(pts[:1], n, 0)
    tgt = np.linspace(0, s[-1], n)
    return np.stack([np.interp(tgt, s, pts[:, 0]), np.interp(tgt, s, pts[:, 1])], 1)


def arc_pts(cx, cy, R, a0_deg, a1_deg, n=40, ry_scale=1.0):
    th = np.radians(np.linspace(a0_deg, a1_deg, n))
    return np.stack([cx + np.cos(th) * R, cy + np.sin(th) * R * ry_scale], 1)


def ribbon_poly(center, halfwidths, up_bias=None, up_scale=None, left_scale=1.0, right_scale=1.0,
                taper_ends=True):
    """Polygon swept along centerline. up_bias/up_scale shift the cross-section toward +normal."""
    p = np.asarray(center, float)
    hw = np.asarray(halfwidths, float)
    m = len(p)
    tang = np.gradient(p, axis=0)
    tl = np.hypot(tang[:, 0], tang[:, 1]) + 1e-6
    tang = tang / tl[:, None]
    nrm = np.stack([-tang[:, 1], tang[:, 0]], 1)  # left normal (for +x tangent: up, y<0)
    # make normal point 'up' consistently: flip if pointing down overall
    if nrm[:, 1].mean() > 0.25:
        nrm = -nrm
    if up_bias is not None and up_scale is not None:
        cen = p + nrm * (np.asarray(up_bias, float)[:, None] * np.asarray(up_scale, float)[:, None])
    else:
        cen = p
    L = cen - nrm * (hw[:, None] * left_scale)
    R = cen + nrm * (hw[:, None] * right_scale)
    if taper_ends:
        # close tips naturally through zero width at both ends
        pass
    return np.vstack([L, R[::-1]])


def spiral_center(cx, cy, r0, r1, a0_deg, turns, n=70, y_scale=1.0, ccw=True):
    th = np.radians(a0_deg + np.linspace(0, 360.0 * turns * (1 if ccw else -1), n))
    r = np.linspace(r0, r1, n)
    return np.stack([cx + np.cos(th) * r, cy + np.sin(th) * r * y_scale], 1)


def flame_tongue(ax, ay, dx, dy, L, W, bend=0.22, n=11, sharp=0.72):
    """Tapered curved flame tongue from base (ax,ay) pointing (dx,dy)."""
    dl = math.hypot(dx, dy) + 1e-9
    ux, uy = dx / dl, dy / dl
    px, py = -uy, ux
    s = np.linspace(0, 1, n)
    half = 0.5 * W * np.power(np.sin(np.pi * (0.08 + 0.88 * s)), sharp)
    half[0] *= 0.62
    half[-1] = 0.0
    x = (s - 0.06) * L
    curve = bend * L * np.sin(np.pi * s) * 0.5
    up = np.stack([ax + ux * x - px * (curve + half), ay + uy * x - py * (curve + half)], 1)
    lo = np.stack([ax + ux * x - px * (curve - half), ay + uy * x - py * (curve - half)], 1)
    return np.vstack([up, lo[::-1][1:-1]])


def polygon(cx, cy, rx, ry, n=18, rot=0.0, jag=0.0, seed=0):
    th = np.linspace(0, 2 * math.pi, n, endpoint=False) + rot
    rr = 1.0 + jag * (((np.arange(n) * 37 + seed * 13) % 11) / 5.0 - 1.0)
    return np.stack([cx + np.cos(th) * rx * rr, cy + np.sin(th) * ry * rr], 1)


def star_burst(cx, cy, spikes, r_in, lens, angles_deg, jitter_seed=0):
    """Radial burst polygon: alternating inner valley / spike tip."""
    pts = []
    n = len(angles_deg)
    th_list = np.radians(angles_deg)
    for i, th in enumerate(th_list):
        nxt = th_list[(i + 1) % n]
        if nxt < th:
            nxt += 2 * math.pi
        mid = 0.5 * (th + nxt)
        pts.append((cx + math.cos(th) * lens[i], cy + math.sin(th) * lens[i]))
        # valley with mild jitter
        jr = r_in * (0.82 + 0.34 * (((i * 17 + jitter_seed * 7) % 9) / 8.0))
        pts.append((cx + math.cos(mid) * jr, cy + math.sin(mid) * jr))
    return np.asarray(pts, float)


def diamond(dr, x, y, sz, color, rot=0.0, stretch=1.25):
    pts = []
    for k in range(4):
        a = rot + k * math.pi / 2
        pts.append(((x + math.cos(a) * sz * stretch) * SS, (y + math.sin(a) * sz * 0.8) * SS))
    dr.polygon(pts, fill=color + (255,))


def draw_poly(dr, pts, color):
    pts = np.asarray(pts, float)
    if len(pts) < 3:
        return
    dr.polygon([(float(x) * SS, float(y) * SS) for x, y in pts], fill=color + (255,))


def draw_tapered_stroke(dr, center, widths, color):
    draw_poly(dr, ribbon_poly(center, widths), color)


def draw_arc_stroke(dr, cx, cy, R, a0, a1, width, color, n=36, ry_scale=1.0, dashed=None):
    if dashed:
        segs = dashed
        span = (a1 - a0) / segs
        for i in range(segs):
            if i % 2 == 0:
                p = arc_pts(cx, cy, R, a0 + i * span, a0 + (i + 0.72) * span, n=max(4, n // segs))
                draw_tapered_stroke(dr, p, np.linspace(width * 0.5, width * 0.5, len(p)), color)
    else:
        p = arc_pts(cx, cy, R, a0, a1, n=n, ry_scale=ry_scale)
        u = np.linspace(0, 1, n)
        w = width * np.sin(np.pi * np.power(u, 0.85)) ** 0.45 + 0.3
        draw_poly(dr, ribbon_poly(p, w * 0.5), color)


class Canvas:
    def __init__(self):
        self.overlay = Image.new('RGBA', (W * SS, H * SS), (0, 0, 0, 0))
        self.dr = ImageDraw.Draw(self.overlay)

    def finish(self, label=None):
        arr = np.array(self.overlay)
        arr[:SAFE, :, 3] = 0; arr[-SAFE:, :, 3] = 0
        arr[:, :SAFE, 3] = 0; arr[:, -SAFE:, 3] = 0
        ov = Image.fromarray(arr, 'RGBA').resize((W, H), Image.LANCZOS)
        bg = Image.new('RGBA', (W, H), BG + (255,))
        out = Image.alpha_composite(bg, ov).convert('RGB')
        if label is not None:
            d = ImageDraw.Draw(out)
            d.text((10, 8), label, fill=(220, 180, 130))
        return out
