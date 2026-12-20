#!/usr/bin/env python3
"""Build tutorial-style flat shape layers from the traced hand-drawn panels.

Tutorial methodology (风格化特效·火):
  1) outer silhouette first: big clean silhouette with large tips / notches / detached specks
  2) inner split: bright lit shape vs orange-red outer flame (follows motion flow)
  3) second dark layer inside the dark side
  4) deepest red only on parts of edge + front/back occlusion (not an outline)
  5) restrained flat palette (4-5 layers), sparse sparks
"""
import glob
import gzip
import os
import pickle
import sys
import cv2
import numpy as np
from scipy import ndimage
from PIL import Image
from skimage import measure
from shapely.geometry import Polygon
from shapely.affinity import translate
from shapely.ops import unary_union

BASE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, BASE)
import fire_trace as ft  # reuse PanelSpec / SPECS (durations, growth, motion keys)

TRACED = os.path.join(BASE, 'traced')
OUT = os.path.join(BASE, 'cel_models')
os.makedirs(OUT, exist_ok=True)

# Flat palette from the tutorial reference frame
PAL = {
    'base':  (232, 80, 26),    # #E8501A 外焰橙红暗面
    'dark2': (201, 58, 18),    # #C93A12 暗部第二层
    'light': (255, 194, 74),   # #FFC24A 亮黄橙受光面
    'light2': (255, 217, 138), # #FFD98A 亮芯
    'hot':   (255, 247, 218),  # #FFF7DA 白热高光
    'deep':  (90, 21, 8),      # #5A1508 最深压边/遮挡
    'deep2': (122, 30, 12),    # #7A1E0C
    'mid':   (245, 122, 30),   # #F57A1E 主橙（过渡/小火舌）
}


def contours_simplified(mask_bin, eps=2.0, min_area=120, max_n=12):
    cnts, _ = cv2.findContours(mask_bin.astype(np.uint8), cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_NONE)
    out = []
    for c in cnts:
        a = cv2.contourArea(c)
        if a < min_area:
            continue
        ap = cv2.approxPolyDP(c, eps, True).reshape(-1, 2)
        if len(ap) >= 4:
            out.append((float(a), ap.astype(np.float32)))
    out.sort(key=lambda t: -t[0])
    return [p for _, p in out[:max_n]]


def smooth_contours(mask_bin, sigma=2.2, level=0.45, eps=1.25, min_area=80, max_n=4):
    """Smooth organic silhouette from a binary component using blurred-mask iso-contours."""
    pad = 12
    mb = np.pad(mask_bin.astype(np.float32), pad, mode='constant')
    sm = ndimage.gaussian_filter(mb, sigma)
    cs = measure.find_contours(sm, level)
    out = []
    comp_area = float((mask_bin > 0).sum())
    for c in cs:
        if len(c) < 12:
            continue
        xy = np.stack([c[:, 1] - pad, c[:, 0] - pad], 1).astype(np.float32)  # row,col -> x,y
        poly = Polygon(xy)
        area = abs(poly.area)
        # keep outer ring(s) only (holes are much smaller than component area)
        if area < max(min_area, 0.20 * comp_area):
            continue
        if np.allclose(xy[0], xy[-1]):
            xy = xy[:-1]
        ap = cv2.approxPolyDP(xy.reshape(-1, 1, 2), eps, True).reshape(-1, 2)
        if len(ap) >= 5 and abs(Polygon(ap).area) >= min_area:
            out.append((abs(Polygon(ap).area), ap.astype(np.float32)))
    out.sort(key=lambda t: -t[0])
    return [p for _, p in out[:max_n]]


def vector_inner_layers(outers, fx, fy, sdf_fill, w, h):
    """Flow-biased inner split from the clean silhouette (tutorial step 2-3):
    - bright region is an eroded silhouette pushed toward the motion-leading side
      (leaving a thick dark-orange rim on the trailing / shadow side)
    - 2-4 flow-aligned concave bites carve dark tongues into the bright mass so the
      split reads as flame lobes, not concentric sticker outlines
    - core / white-hot spot are smaller forward-shifted pieces (<=50% each)."""
    lights, cores, hots = [], [], []
    for oi, poly in enumerate(outers):
        S = Polygon(poly)
        if not S.is_valid:
            S = S.buffer(0)
        if S.geom_type == 'MultiPolygon':
            S = max(S.geoms, key=lambda g: g.area)
        if S.is_empty or S.area < 300:
            continue
        S = S.buffer(-0.5)
        c = np.asarray(S.centroid.coords[0])
        xi = int(np.clip(c[0], 0, w - 1)); yi = int(np.clip(c[1], 0, h - 1))
        fvx, fvy = float(fx[yi, xi]), float(fy[yi, xi])
        fl = np.hypot(fvx, fvy) + 1e-5
        fvx, fvy = fvx / fl, fvy / fl
        S_area = S.area
        thick = float(np.clip(2.0 * S_area / max(1.0, S.length), 10.0, 95.0))
        rim = float(np.clip(thick * 0.20, 5.5, 12.5))
        base = S.buffer(-rim, join_style=1)
        if base.is_empty or base.area < 0.12 * S_area:
            continue
        # choose shift so the bright mass covers ~36-48% of silhouette, biased to the flow-front
        best = None
        for f in (0.62, 0.50, 0.38, 0.26, 0.15, 0.06, 0.0):
            sh = thick * f
            cand = translate(base, fvx * sh, fvy * sh).intersection(S.buffer(-2.0))
            if cand.is_empty:
                continue
            ratio = cand.area / S_area
            best = (cand, ratio) if best is None else (best[0], best[1])
            if ratio <= 0.50:
                best = (cand, ratio)
                break
        light, lratio = best
        # ---- flow-aligned dark bites carved from the trailing rim ----
        ext = np.asarray(S.exterior.coords[:-1], np.float32)
        n = len(ext)
        if n >= 6:
            tv = np.roll(ext, -1, 0) - np.roll(ext, 1, 0)
            tl = np.hypot(tv[:, 0], tv[:, 1]) + 1e-5
            nx, ny = tv[:, 1] / tl, -tv[:, 0] / tl
            if np.mean((ext[:, 0] - c[0]) * nx + (ext[:, 1] - c[1]) * ny) < 0:
                nx, ny = -nx, -ny
            # trailing (opposes flow) + underside gets priority
            score = -(nx * fvx + ny * fvy) * 0.9 + ny * 0.42
            score = ndimage.gaussian_filter1d(score, 2.5, mode='wrap')
            n_bite = int(np.clip(round(thick / 21.0), 2, 4))
            used = np.zeros(n, bool)
            for bi in range(n_bite):
                sc = score.copy(); sc[used] = -1e9
                idx = int(np.argmax(sc))
                if sc[idx] < -1.25:
                    break
                p = ext[idx]
                inx, iny = -nx[idx], -ny[idx]
                # bite runs inward along the flow so dark tongues overlap the light side
                dvx = fvx * 0.80 + inx * 0.48
                dvy = fvy * 0.80 + iny * 0.48
                dl = np.hypot(dvx, dvy) + 1e-5
                dvx, dvy = dvx / dl, dvy / dl
                Lb = float(np.clip(thick * (0.62 + 0.16 * bi), 26.0, 88.0))
                Wb = float(np.clip(thick * (0.26 - 0.03 * bi), 11.0, 26.0))
                ss = np.linspace(0, 1, 10)
                half = 0.5 * Wb * np.sin(np.pi * (0.08 + 0.88 * ss)) ** 0.68
                xloc = (ss - 0.25) * Lb
                ycur = 0.22 * Lb * np.sin(np.pi * ss) * (1 if bi % 2 == 0 else -1)
                ca, sa = dvx, dvy
                px = p[0] + xloc * ca - (ycur + half) * sa
                py = p[1] + xloc * sa + (ycur + half) * ca
                qx = p[0] + xloc * ca - (ycur - half) * sa
                qy = p[1] + xloc * sa + (ycur - half) * ca
                bite = Polygon(np.vstack([np.stack([px, py], 1), np.stack([qx, qy], 1)[::-1]]))
                if bite.is_valid:
                    light = light.difference(bite.buffer(0))
                arc_n = max(3, int(n * (0.12 + 0.03 * bi)))
                for kk in range(-arc_n, arc_n + 1):
                    used[(idx + kk) % n] = True
        if light.is_empty:
            continue
        lcomps = sorted([g for g in (light.geoms if light.geom_type == 'MultiPolygon' else [light])
                         if g.area > max(90, 0.10 * light.area)], key=lambda g: -g.area)[:3]
        kept_light = []
        for g in lcomps:
            gs = g.buffer(0.6).buffer(-0.6)
            if gs.is_empty: continue
            kept_light.append(gs)
            lights.append(np.asarray(gs.exterior.coords[:-1], np.float32))
        if not kept_light:
            continue
        light_u = unary_union(kept_light)
        # ---- core: tighter forward-shifted piece <= ~36% of light ----
        core_rim = float(np.clip(thick * 0.15, 4.5, 10.0))
        core_g = None
        for extra in range(0, 10):
            cbase = light_u.buffer(-(core_rim + extra * 1.8), join_style=1)
            if cbase.is_empty:
                break
            cand = translate(cbase, fvx * thick * 0.10, fvy * thick * 0.10).intersection(light_u.buffer(-1.4))
            if cand.is_empty:
                continue
            core_g = cand
            if cand.area <= 0.38 * light_u.area:
                break
        if core_g is not None and not core_g.is_empty:
            ccomps = sorted([g for g in (core_g.geoms if core_g.geom_type == 'MultiPolygon' else [core_g])
                             if g.area > max(45, 0.12 * core_g.area)], key=lambda g: -g.area)[:2]
            kept_core = []
            for g in ccomps:
                gs = g.buffer(0.5).buffer(-0.5)
                if gs.is_empty: continue
                kept_core.append(gs)
                cores.append(np.asarray(gs.exterior.coords[:-1], np.float32))
            if kept_core:
                core_u = unary_union(kept_core)
                hot_rim = float(np.clip(thick * 0.11, 3.2, 7.0))
                hcand = None
                for extra in range(0, 8):
                    hbase = core_u.buffer(-(hot_rim + extra * 1.6), join_style=1)
                    if hbase.is_empty:
                        break
                    cand = translate(hbase, fvx * thick * 0.04, fvy * thick * 0.04).intersection(core_u.buffer(-1.0))
                    if cand.is_empty:
                        continue
                    hcand = cand
                    if cand.area <= 0.30 * core_u.area:
                        break
                if hcand is not None and not hcand.is_empty:
                    hcomps = sorted([g for g in (hcand.geoms if hcand.geom_type == 'MultiPolygon' else [hcand])
                                     if g.area > 22], key=lambda g: -g.area)[:1]
                    for q in hcomps:
                        qs = q.buffer(0.4).buffer(-0.4)
                        if not qs.is_empty:
                            hots.append(np.asarray(qs.exterior.coords[:-1], np.float32))
    return lights[:6], cores[:5], hots[:5]


def build_one(spec):
    name = spec.name
    art = ft.TracedArt(spec)
    mask = art.mask.astype(bool)
    heat = art.heat.astype(np.float32)
    arrival = art.arrival.astype(np.float32)
    sdf = art.sdf.astype(np.float32)
    h, w = mask.shape

    # fill outside arrival/heat with nearest in-mask values so gradients are clean
    idx = ndimage.distance_transform_edt(~mask, return_distances=False, return_indices=True)
    arr_fill = arrival[idx[0], idx[1]]
    heat_fill = heat[idx[0], idx[1]]
    sdf_fill = sdf[idx[0], idx[1]]
    arr_sm = ndimage.gaussian_filter(arr_fill, 5.0)
    gy, gx = np.gradient(arr_sm)
    mag = np.sqrt(gx * gx + gy * gy) + 1e-5
    fx = (gx / mag).astype(np.float32)
    fy = (gy / mag).astype(np.float32)
    # fallback flow direction from global growth axis
    grow = spec.grow
    if grow[0] == 'axis':
        bax, bay = grow[1], grow[2]
    elif grow[0] == 'radial':
        bax, bay = grow[3], grow[4]
    else:  # angle: tangent around pivot at mask centroid
        ys, xs = np.nonzero(mask)
        px, py, a0 = grow[1], grow[2], grow[3]
        am = np.radians((a0 + grow[4]) * 0.5)
        cx0, cy0 = float(xs.mean()), float(ys.mean())
        bax, bay = -np.sin(am), np.cos(am)
    bl = np.hypot(bax, bay) + 1e-5
    bax, bay = bax / bl, bay / bl
    weak = mag < 0.002
    fx = np.where(weak, bax, fx).astype(np.float32)
    fy = np.where(weak, bay, fy).astype(np.float32)

    # ---- 1) clean outer silhouette ----
    m = cv2.morphologyEx(mask.astype(np.uint8), cv2.MORPH_CLOSE,
                         cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (7, 7)))
    m = cv2.morphologyEx(m, cv2.MORPH_OPEN, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (3, 3)))
    num, lab, stats, cent = cv2.connectedComponentsWithStats(m, 8)
    comps = [(int(stats[i, cv2.CC_STAT_AREA]), i) for i in range(1, num)]
    comps.sort(reverse=True)
    max_area = comps[0][0] if comps else 0
    outers = []
    fragments = []
    for area, i in comps:
        cm = (lab == i).astype(np.uint8)
        if area >= max(260, 0.055 * max_area) and len(outers) < 5:
            cs = smooth_contours(cm, sigma=2.3, level=0.42, eps=1.1, min_area=180, max_n=1)
            for p in cs:
                outers.append(p)
        elif 14 <= area <= 520 and len(fragments) < 12:
            cs = contours_simplified(cm, eps=1.2, min_area=12, max_n=1)
            if cs:
                x, y = cent[i]
                fragments.append({'poly': cs[0], 'cx': float(x), 'cy': float(y), 'area': area})
    if not outers:
        outers = contours_simplified(mask.astype(np.uint8), eps=2.4, min_area=100, max_n=2)

    # ---- 2) inner bright shapes: flow-biased vector split from clean silhouette ----
    lights, cores, hots = vector_inner_layers(outers, fx, fy, sdf_fill, w, h)
    if not lights:
        # fallback: traced heat contours if silhouette is too thin to erode
        lm = ((heat > 0.50) & mask).astype(np.uint8)
        lm = cv2.morphologyEx(lm, cv2.MORPH_CLOSE, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (11, 11)))
        lights = contours_simplified(lm, eps=2.2, min_area=140, max_n=4)
    if not cores:
        for lp in lights[:2]:
            S = Polygon(lp).buffer(-5.0)
            if not S.is_empty and S.area > 40:
                cores.append(np.asarray(S.exterior.coords[:-1], np.float32))

    # ---- 3) second dark accents: tapered flame licks seeded in dark zones along the flow ----
    ys, xs = np.nonzero(mask & (sdf > 3.5))
    dark_pts = mask & (sdf > 3.5) & (heat < 0.48)
    dys, dxs = np.nonzero(dark_pts)
    rng = np.random.default_rng(abs(hash(name)) % (2 ** 31) + 7)
    # candidate seeds: prefer dark interior points, stratified farthest-point sampling
    pool = np.stack([dxs, dys], 1).astype(np.float32) if len(dxs) > 200 else np.stack([xs, ys], 1).astype(np.float32)
    if len(pool) > 600:
        pool = pool[rng.choice(len(pool), 600, replace=False)]
    total_area = float(mask.sum())
    k_ac = int(np.clip(round(total_area / 9500.0), 4, 8))
    # exclude the source neighborhood a bit, keep spread
    seeds = [pool[np.argmax(np.sqrt((pool[:, 0] - pool[:, 0].mean()) ** 2 +
                                     (pool[:, 1] - pool[:, 1].mean()) ** 2))]]
    for _ in range(k_ac * 4):
        if len(seeds) >= k_ac:
            break
        d2 = np.min([((pool[:, 0] - s[0]) ** 2 + (pool[:, 1] - s[1]) ** 2) for s in seeds], axis=0)
        cand = pool[int(np.argmax(d2))]
        if d2.max() < 58 ** 2 and len(seeds) >= 3:
            break
        seeds.append(cand)
    accents = []
    for j, sxy in enumerate(seeds[:k_ac]):
        sx, sy = float(sxy[0]), float(sxy[1])
        xi, yi = int(np.clip(sx, 0, w - 1)), int(np.clip(sy, 0, h - 1))
        fvx, fvy = float(fx[yi, xi]), float(fy[yi, xi])
        ang = float(np.degrees(np.arctan2(fvy, fvx)))
        thick = float(max(4.0, sdf_fill[yi, xi]))
        L = float(np.clip(thick * 2.9 + 20, 30, 96))
        Wd = float(np.clip(thick * 0.36 + 4.0, 6.5, 15))
        accents.append(dict(ax=sx, ay=sy, ang=ang, L=L, W=Wd, phase=float(rng.uniform(0, 1)),
                            drift=float(rng.uniform(10, 26)) * float(rng.choice([-1, 1])),
                            arr=float(arr_fill[yi, xi]), kind='lick'))
    # also a couple of bigger dark wedges hugging trailing rim for rhythm
    n_wedge = int(np.clip(round(total_area / 26000.0), 1, 3))
    for j in range(n_wedge):
        # pick farthest seed from existing anchors
        pts_anchor = np.array([[a['ax'], a['ay']] for a in accents], np.float32)
        d2 = np.min([((pool[:, 0] - p[0]) ** 2 + (pool[:, 1] - p[1]) ** 2) for p in pts_anchor], axis=0)
        c = pool[int(np.argmax(d2))]
        sx, sy = float(c[0]), float(c[1])
        xi, yi = int(np.clip(sx, 0, w - 1)), int(np.clip(sy, 0, h - 1))
        fvx, fvy = float(fx[yi, xi]), float(fy[yi, xi])
        ang = float(np.degrees(np.arctan2(fvy, fvx)))
        thick = float(max(4.0, sdf_fill[yi, xi]))
        accents.append(dict(ax=sx, ay=sy, ang=ang, L=float(np.clip(thick * 3.6 + 26, 46, 118)),
                            W=float(np.clip(thick * 0.62 + 5, 10, 21)), phase=float(rng.uniform(0, 1)),
                            drift=float(rng.uniform(8, 20)) * float(rng.choice([-1, 1])),
                            arr=float(arr_fill[yi, xi]), kind='wedge'))

    # ---- 4) deepest red: edge patches on shadow side + occlusion wedges ----
    deep = []
    for oi, poly in enumerate(outers):
        # densify boundary ring
        closed = np.vstack([poly, poly[:1]])
        seg = np.sqrt(((closed[1:] - closed[:-1]) ** 2).sum(1))
        per = float(seg.sum())
        if per < 120:
            continue
        s = np.concatenate([[0], np.cumsum(seg)])
        n = max(24, int(per / 3.2))
        ss = np.linspace(0, per, n, endpoint=False)
        bx = np.interp(ss, s, closed[:, 0]); by = np.interp(ss, s, closed[:, 1])
        # tangent & outward normal (sign checked against polygon centroid)
        tx = np.roll(bx, -1) - np.roll(bx, 1); ty = np.roll(by, -1) - np.roll(by, 1)
        tl = np.hypot(tx, ty) + 1e-5
        nx, ny = ty / tl, -tx / tl
        cx0, cy0 = poly[:, 0].mean(), poly[:, 1].mean()
        if np.mean((bx - cx0) * nx + (by - cy0) * ny) < 0:
            nx, ny = -nx, -ny
        xi = np.clip(bx.astype(int), 0, w - 1); yi = np.clip(by.astype(int), 0, h - 1)
        fvx, fvy = fx[yi, xi], fy[yi, xi]
        # shadow score: normal facing against the flow + lower side bias + local thickness
        score = -(nx * fvx + ny * fvy) * 0.8 + ny * 0.55
        # smooth circularly
        score_s = ndimage.gaussian_filter1d(score, 4.0, mode='wrap')
        n_arc = int(np.clip(round(per / 520.0), 1, 2))
        used = np.zeros(n, bool)
        for a_i in range(n_arc):
            sc = score_s.copy(); sc[used] = -1e9
            cidx = int(np.argmax(sc))
            if sc[cidx] < -1.0:
                break
            arc_n = max(6, int(n * (0.085 + 0.025 * a_i)))
            ids = (np.arange(cidx - arc_n // 2, cidx + arc_n // 2) % n).astype(int)
            # thickness profile bolder for main shadow arc
            base_t = float(np.clip(sdf_fill[yi[cidx], xi[cidx]] * 0.33 + 7.0, 6.5, 16.0))
            u = np.linspace(0, 1, len(ids))
            prof = np.sin(np.pi * u) ** 0.65
            thick = base_t * prof
            # occluding wedge: thicken toward middle & bias inward
            ix = bx[ids] - nx[ids] * thick
            iy = by[ids] - ny[ids] * thick
            poly_d = np.vstack([np.stack([bx[ids], by[ids]], 1), np.stack([ix[::-1], iy[::-1]], 1)]).astype(np.float32)
            deep.append(dict(poly=poly_d, s_center=float(cidx / n), arc_frac=float(arc_n / n),
                             arr=float(arr_fill[yi[cidx], xi[cidx]]), weight=float(prof.mean())))
            used[np.arange(cidx - arc_n // 2 - 2, cidx + arc_n // 2 + 2) % n] = True

    model = dict(
        name=name, effect=spec.effect, spec=spec, w=w, h=h,
        mask=mask.astype(bool),
        arrival=arr_fill.astype(np.float16), fx=fx.astype(np.float16), fy=fy.astype(np.float16),
        outers=outers, lights=lights, cores=cores, hots=hots,
        accents=accents, deep=deep, fragments=fragments,
        total_area=total_area, src_xy=art.src_xy, bbox=art.bbox,
        bc=art.bc, scale=art.scale,
    )
    return model


def main():
    only = sys.argv[1] if len(sys.argv) > 1 else ''
    for spec in ft.SPECS:
        if only and spec.name not in only.split(','):
            continue
        model = build_one(spec)
        with gzip.open(os.path.join(OUT, spec.name + '.pkl.gz'), 'wb', compresslevel=6) as f:
            pickle.dump(model, f, protocol=4)
        print(spec.name, 'outers', len(model['outers']), 'lights', len(model['lights']),
              'cores', len(model['cores']), 'accents', len(model['accents']),
              'deep', len(model['deep']), 'frags', len(model['fragments']))


if __name__ == '__main__':
    main()
