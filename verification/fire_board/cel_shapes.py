#!/usr/bin/env python3
"""Decorative shape libraries for the cel-shaded fire renderer.

Builds tutorial-style silhouette extras from the traced panel model:
- jagged rim flame tongues (长/短对比)
- detached fire flakes (脱体碎火片)
- second dark layer tongues (#C93A12) hugging the dark rim
- sparse sparks emitted with near-source density and flow-aligned drift
"""
import math

import numpy as np
from scipy import ndimage

C_BASE = (232, 80, 26)     # #E8501A 外焰橙红暗面
C_DARK2 = (201, 58, 18)    # #C93A12 暗部第二层
C_MID = (245, 122, 30)     # #F57A1E 主橙（受光过渡/小舌）
C_LIGHT = (255, 194, 74)   # #FFC24A 亮黄橙受光面
C_LIGHT2 = (255, 217, 138) # #FFD98A 亮芯
C_HOT = (255, 247, 218)    # #FFF7DA 白热高光 / 火星
C_DEEP = (90, 21, 8)       # #5A1508 最深压边 + 遮挡
C_DEEP2 = (122, 30, 12)    # #7A1E0C
C_BG = (21, 15, 13)
C_SHADOW = (31, 19, 15)



def local_lick_poly(L, Wd, bend=0.18, n=13):
    """Tapered flame lick / teardrop pointing +x, origin at base center."""
    s = np.linspace(0.0, 1.0, n)
    half = 0.5 * Wd * np.power(np.sin(np.pi * (0.06 + 0.94 * s)), 0.72)
    half[0] *= 0.55
    half[-1] = 0.0
    x = (s - 0.08) * L
    ysp = bend * L * np.sin(np.pi * s) * 0.5
    upper = np.stack([x, ysp + half], 1)
    lower = np.stack([x, ysp - half], 1)
    return np.vstack([upper, lower[::-1][1:-1]]).astype(np.float32)


def init_edge_licks(art):
    """Jagged short flame tongues on outer rim (长+短节奏，不匀碎)."""
    licks = []
    for oi, poly in enumerate(art.outer):
        ext = np.asarray(poly.exterior.coords[:-1], float)
        per = poly.exterior.length
        n = len(ext)
        # boundary samples irregular spacing
        n_lick = int(np.clip(round(per / 105.0), 4, 8))
        c0 = ext.mean(0)
        used = []
        for j in range(n_lick):
            # alternate long/short, roughly even but jittered
            target = (j + 0.25 + 0.35 * art.rng.uniform(-1, 1)) / n_lick * per
            # nearest vertex by cumulative length
            acc = 0.0; idx = 0
            for k in range(n):
                acc += float(np.hypot(*(ext[(k + 1) % n] - ext[k])))
                if acc >= target:
                    idx = k; break
            p = ext[idx]
            nxt = ext[(idx + 1) % n]; prv = ext[(idx - 1) % n]
            tv = nxt - prv; tl = np.hypot(*tv) + 1e-5
            nx, ny = tv[1] / tl, -tv[0] / tl
            if (p[0] - c0[0]) * nx + (p[1] - c0[1]) * ny < 0:
                nx, ny = -nx, -ny
            fx, fy, arr = art.flow_at(p[0], p[1])
            dvx = nx * 0.55 + fx * 0.50 + 0.0
            dvy = ny * 0.55 + fy * 0.50 - 0.22
            dl = math.hypot(dvx, dvy) + 1e-5
            dvx, dvy = dvx / dl, dvy / dl
            long = (j % 2 == 0)
            L = art.rng.uniform(24, 40) if long else art.rng.uniform(11, 19)
            Wd = L * art.rng.uniform(0.28, 0.38)
            licks.append(dict(ax=float(p[0]), ay=float(p[1]), dx=dvx, dy=dvy, L=float(L), W=float(Wd),
                              phase=float(art.rng.uniform(0, 1)), arr=float(arr),
                              seed=int(art.rng.integers(0, 9999))))
    # balance long/short rhythm
    art.edge_licks = licks[:11]


def init_flakes(art):
    """Detached small fire flakes (脱离主体的碎片) + traced small pieces."""
    flakes = []
    # synthetic drips around strong rim points
    for oi, poly in enumerate(art.outer):
        ext = np.asarray(poly.exterior.coords[:-1], float)
        per = poly.exterior.length
        n_f = int(np.clip(round(per / 190.0), 2, 5))
        c0 = ext.mean(0)
        for j in range(n_f):
            target = (j + 0.5 + 0.3 * art.rng.uniform(-1, 1)) / n_f * per
            acc = 0.0; idx = 0; n = len(ext)
            for k in range(n):
                acc += float(np.hypot(*(ext[(k + 1) % n] - ext[k])))
                if acc >= target:
                    idx = k; break
            p = ext[idx]
            tv = ext[(idx + 1) % n] - ext[(idx - 1) % n]; tl = np.hypot(*tv) + 1e-5
            nx, ny = tv[1] / tl, -tv[0] / tl
            if (p[0] - c0[0]) * nx + (p[1] - c0[1]) * ny < 0:
                nx, ny = -nx, -ny
            fx, fy, arr = art.flow_at(p[0], p[1])
            dvx = nx * 0.5 + fx * 0.65; dvy = ny * 0.5 + fy * 0.65 - 0.26
            dl = math.hypot(dvx, dvy) + 1e-5
            L = art.rng.uniform(11, 21); Wd = art.rng.uniform(4.5, 8.0)
            poly_l = local_lick_poly(L, Wd, bend=float(art.rng.uniform(-0.5, 0.5)), n=9)
            ang = math.atan2(dvy / dl, dvx / dl)
            col = [C_BASE, C_MID, C_DARK2, C_LIGHT][int(art.rng.integers(0, 4))]
            flakes.append(dict(local=poly_l, ax=float(p[0] + (dvx / dl) * art.rng.uniform(5, 11)),
                               ay=float(p[1] + (dvy / dl) * art.rng.uniform(5, 11)),
                               dx=dvx / dl, dy=dvy / dl, ang=ang, arr=float(arr),
                               phase=float(art.rng.uniform(0, 1)),
                               drift=float(art.rng.uniform(26, 52)),
                               spin=float(art.rng.uniform(-28, 28)),
                               color=col, kind='flake'))
    # traced detached brush pieces
    for fr in art.m['fragments']:
        poly = np.asarray(fr['poly'], float)
        c = poly.mean(0)
        fx, fy, arr = art.flow_at(c[0], c[1])
        flakes.append(dict(local=(poly - c).astype(np.float32), ax=float(c[0]), ay=float(c[1]),
                           dx=float(fx), dy=float(fy) - 0.2, ang=0.0, arr=float(arr),
                           phase=float(art.rng.uniform(0, 1)),
                           drift=float(art.rng.uniform(24, 44)),
                           spin=float(art.rng.uniform(-20, 20)),
                           color=C_MID, kind='traced'))
    art.flakes = flakes[:12]


def init_dark_licks(art):
    """Second dark layer (#C93A12) tongues hugging the shadow/trailing rim."""
    licks = []
    for oi, poly in enumerate(art.outer):
        ext = np.asarray(poly.exterior.coords[:-1], float)
        n = len(ext)
        if n < 6:
            continue
        c0 = ext.mean(0)
        tv = np.roll(ext, -1, 0) - np.roll(ext, 1, 0)
        tl = np.hypot(tv[:, 0], tv[:, 1]) + 1e-5
        nx, ny = tv[:, 1] / tl, -tv[:, 0] / tl
        if np.mean((ext[:, 0] - c0[0]) * nx + (ext[:, 1] - c0[1]) * ny) < 0:
            nx, ny = -nx, -ny
        fxs = np.array([art.flow_at(px, py)[0] for px, py in ext])
        fys = np.array([art.flow_at(px, py)[1] for px, py in ext])
        score = -(nx * fxs + ny * fys) * 0.9 + ny * 0.45
        score = ndimage.gaussian_filter1d(score, 2.0, mode='wrap')
        thick = float(np.clip(2.0 * poly.area / max(1.0, poly.length), 10, 95))
        n_l = int(np.clip(round(thick / 22.0), 1, 3))
        used = np.zeros(n, bool)
        for bi in range(n_l):
            sc = score.copy(); sc[used] = -1e9
            idx = int(np.argmax(sc))
            if sc[idx] < -1.2:
                break
            p = ext[idx]; fx, fy = float(fxs[idx]), float(fys[idx])
            inx, iny = -nx[idx], -ny[idx]
            # from the rim inward, leaning along flow
            dvx = fx * 0.78 + inx * 0.62; dvy = fy * 0.78 + iny * 0.62
            if dvx * inx + dvy * iny < 0:
                dvx, dvy = inx, iny
            dl = math.hypot(dvx, dvy) + 1e-5
            L = float(np.clip(thick * (0.58 + 0.14 * bi), 24, 78)) * art.rng.uniform(0.9, 1.1)
            W = float(np.clip(thick * (0.34 - 0.04 * bi), 11, 23)) * art.rng.uniform(0.9, 1.1)
            licks.append(dict(ax=float(p[0]), ay=float(p[1]), dx=dvx / dl, dy=dvy / dl,
                              L=float(L), W=float(W), phase=float(art.rng.uniform(0, 1)),
                              arr=float(art.flow_at(p[0], p[1])[2])))
            arc_n = max(3, int(n * 0.12))
            for kk in range(-arc_n, arc_n + 1):
                used[(idx + kk) % n] = True
    art.dark_licks = licks[:8]


def init_sparks(art):
    """Sparse sparks only ('撒葱花'): ~14 tiny diamonds with staggered births."""
    sparks = []
    ys, xs = np.nonzero(art.m['mask'])
    arrs = art.m['arrival'][ys, xs]
    # emission density decreases along the flow (near source dense, far sparse)
    wgt = np.exp(-2.2 * arrs) + 0.08
    wgt = wgt / wgt.sum()
    n = 14
    for i in range(n):
        j = int(art.rng.choice(len(xs), p=wgt))
        x, y = float(xs[j]), float(ys[j])
        fx, fy, arr = art.flow_at(x, y)
        birth = 0.24 + 0.68 * ((i * 0.6180339) % 1.0)
        spd = art.rng.uniform(34, 78)
        sparks.append(dict(x=x, y=y, fx=fx, fy=fy, birth=float(birth),
                           life=float(art.rng.uniform(0.22, 0.44)),
                           vx=fx * spd + art.rng.uniform(-10, 10),
                           vy=fy * spd - art.rng.uniform(14, 34),
                           size=float(art.rng.uniform(1.5, 3.0)),
                           phase=float(art.rng.uniform(0, 1)),
                           color=[C_HOT, C_LIGHT2, C_LIGHT][i % 3]))
    art.sparks = sparks



def init_shapes(art):
    init_edge_licks(art)
    init_flakes(art)
    init_dark_licks(art)
    init_sparks(art)
