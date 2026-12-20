#!/usr/bin/env python3
"""Trace hand-drawn fire panels into shape fields, skeleton branches and palette layers.

Outputs per panel (verification/fire_board/traced/<name>.npz):
  mask, sdf, heat, palette, skeleton branches, contours
These are *shape guides* for procedural redrawing (not used as pasted bitmaps).
"""
import glob
import os
import cv2
import numpy as np
from PIL import Image
from scipy import ndimage
from skimage.morphology import skeletonize

BASE = os.path.dirname(os.path.abspath(__file__))
PANELS = os.path.join(BASE, 'panels')
OUT = os.path.join(BASE, 'traced')
os.makedirs(OUT, exist_ok=True)


def clean_mask(rgb):
    R = rgb[:, :, 0].astype(np.int32); G = rgb[:, :, 1].astype(np.int32); B = rgb[:, :, 2].astype(np.int32)
    warm = R - B
    lum = 0.299 * R + 0.587 * G + 0.114 * B
    core = ((warm > 38) & (R > 78)) | ((warm > 28) & (R > 112) & (R - G > 4))
    # drop dark neutral ink (stick figure / pencil outlines)
    core &= ~((lum < 125) & (warm < 30))
    m = core.astype(np.uint8)
    # close tiny dry-brush holes, keep silhouette
    k = cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (3, 3))
    m = cv2.morphologyEx(m, cv2.MORPH_CLOSE, k)
    # keep components >= 18 px
    num, lab, stats, _ = cv2.connectedComponentsWithStats(m, 8)
    keep = np.zeros(num, bool)
    for i in range(1, num):
        if stats[i, cv2.CC_STAT_AREA] >= 18:
            keep[i] = True
    m = keep[lab].astype(np.uint8)
    # do NOT flood-fill enclosed paper gaps (they are transparent holes between flame lanes);
    # only close 1-2px pinholes inside strokes
    inv = (1 - m).astype(np.uint8)
    num, lab, stats, _ = cv2.connectedComponentsWithStats(inv, 4)
    h, w = m.shape
    out = m.copy()
    for i in range(1, num):
        x, y, ww, hh, area = stats[i]
        touches = x == 0 or y == 0 or x + ww == w or y + hh == h
        if not touches and area <= 8:
            out[lab == i] = 1
    return out.astype(bool)


def sdf_inside(mask):
    inside = cv2.distanceTransform(mask.astype(np.uint8), cv2.DIST_L2, 5)
    outside = cv2.distanceTransform((~mask).astype(np.uint8), cv2.DIST_L2, 5)
    return inside - 0.0  # positive inside; outside remains negative via -outside
    # return inside - outside  # signed


def signed_dist(mask):
    inside = cv2.distanceTransform(mask.astype(np.uint8), cv2.DIST_L2, 5)
    outside = cv2.distanceTransform((~mask).astype(np.uint8), cv2.DIST_L2, 5)
    return (inside - outside).astype(np.float32)


def build_palette(rgb, mask):
    px = rgb[mask].astype(np.float32)
    # k-means k=7, sort by luminance
    crit = (cv2.TERM_CRITERIA_EPS + cv2.TERM_CRITERIA_MAX_ITER, 30, 0.5)
    _, labels, centers = cv2.kmeans(px, 7, None, crit, 4, cv2.KMEANS_PP_CENTERS)
    lum = centers[:, 0] * 0.299 + centers[:, 1] * 0.587 + centers[:, 2] * 0.114
    order = np.argsort(lum)
    pal = centers[order]
    # force warm-first sanity (r>=b)
    pal[:, 2] = np.minimum(pal[:, 2], pal[:, 0])
    return pal.astype(np.uint8)


def heat_field(rgb, mask):
    R, G, B = rgb[:, :, 0].astype(np.float32), rgb[:, :, 1].astype(np.float32), rgb[:, :, 2].astype(np.float32)
    lum = 0.299 * R + 0.587 * G + 0.114 * B
    # whiteness = low saturation with high brightness (paper-like core strokes)
    mx = np.maximum(np.maximum(R, G), B)
    mn = np.minimum(np.minimum(R, G), B)
    sat = (mx - mn) / np.maximum(mx, 1.0)
    vals = lum[mask]
    lo, hi = np.percentile(vals, [12, 94])
    h = np.clip((lum - lo) / max(1.0, hi - lo), 0, 1)
    white = np.clip((lum - 205) / 40.0, 0, 1) * np.clip((0.42 - sat) / 0.28, 0, 1)
    h = np.clip(0.92 * h + 0.10 * white, 0, 1)
    # smooth inside mask by normalized convolution
    m = mask.astype(np.float32)
    sm = ndimage.gaussian_filter(h * m, 1.2) / np.maximum(ndimage.gaussian_filter(m, 1.2), 1e-3)
    return np.clip(sm, 0, 1).astype(np.float32)


def skeleton_branches(mask, sdf, heat, min_seg=7):
    """Break skeleton into branches; return list of (points Nx2, width N, heat N)."""
    sk = skeletonize(mask)
    ys, xs = np.nonzero(sk)
    pix = set(zip(xs.tolist(), ys.tolist()))
    nbrs = {}
    for (x, y) in pix:
        ns = []
        for dx in (-1, 0, 1):
            for dy in (-1, 0, 1):
                if dx == 0 and dy == 0:
                    continue
                q = (x + dx, y + dy)
                if q in pix:
                    ns.append(q)
        nbrs[(x, y)] = ns
    # nodes = endpoints (1 nbr) or junctions (>=3 nbrs)
    nodes = {p for p, ns in nbrs.items() if len(ns) != 2}
    visited_edges = set()
    branches = []

    def walk(start, nxt):
        path = [start, nxt]
        prev, cur = start, nxt
        while cur not in nodes:
            cand = [q for q in nbrs[cur] if q != prev]
            if not cand:
                break
            # prefer non-diagonal continuity, just take first
            q = cand[0]
            if q == start:
                break
            path.append(q)
            prev, cur = cur, q
            if len(path) > 4000:
                break
        return path

    for n in nodes:
        for q in nbrs[n]:
            e = (n, q)
            if e in visited_edges:
                continue
            path = walk(n, q)
            # mark traversed edges
            for a, b in zip(path[:-1], path[1:]):
                visited_edges.add((a, b)); visited_edges.add((b, a))
            branches.append(path)
    # loops with no nodes
    covered = set()
    for b in branches:
        covered.update(b)
    for p in pix:
        if p not in covered:
            # walk loop
            path = [p]
            prev = None; cur = p
            while True:
                cand = [q for q in nbrs[cur] if q != prev]
                if not cand: break
                q = cand[0]
                if q == p: break
                path.append(q); prev, cur = cur, q
                if len(path) > 4000: break
            branches.append(path)
    out = []
    for path in branches:
        if len(path) < 6:
            continue
        pts = np.array(path, np.float32)
        # RDP simplify
        approx = cv2.approxPolyDP(pts.reshape(-1, 1, 2), 1.1, False).reshape(-1, 2)
        xi = np.clip(pts[:, 0].astype(int), 0, mask.shape[1] - 1)
        yi = np.clip(pts[:, 1].astype(int), 0, mask.shape[0] - 1)
        wd = 2.0 * sdf[yi, xi]
        ht = heat[yi, xi]
        # order approx along path by nearest path index
        idx = []
        for a in approx:
            d = ((pts - a) ** 2).sum(1)
            idx.append(int(np.argmin(d)))
        idx = sorted(set(idx))
        ap = pts[idx]
        aw = wd[idx]
        ah = ht[idx]
        seglen = np.sqrt(((ap[1:] - ap[:-1]) ** 2).sum(1)).sum() if len(ap) > 1 else 0
        if seglen >= min_seg:
            out.append({'pts': ap, 'w': aw.astype(np.float32), 'h': ah.astype(np.float32)})
    # sort by length descending
    out.sort(key=lambda d: -np.sqrt(((d['pts'][1:] - d['pts'][:-1]) ** 2).sum(1)).sum())
    return out


def linework_branches(panel_mask, line_mask, sdf, heat, min_seg=9, min_area=24):
    """Skeletonize a line class (red hatching / white-hot cores) and vectorize its strokes."""
    lm = (panel_mask & line_mask).astype(np.uint8)
    # open tiny noise
    k = cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2, 2))
    lm = cv2.morphologyEx(lm, cv2.MORPH_OPEN, k)
    num, lab, stats, _ = cv2.connectedComponentsWithStats(lm, 8)
    keep = np.zeros(num, bool)
    for i in range(1, num):
        if stats[i, cv2.CC_STAT_AREA] >= min_area:
            keep[i] = True
    lm = keep[lab].astype(bool)
    return skeleton_branches(lm, np.maximum(sdf, 0), heat, min_seg=min_seg)


def main():
    for p in sorted(glob.glob(os.path.join(PANELS, '*.png'))):
        base = os.path.basename(p)
        if base.startswith('_'):
            continue
        rgb = np.asarray(Image.open(p).convert('RGB'))
        mask = clean_mask(rgb)
        sdf = signed_dist(mask)
        heat = heat_field(rgb, mask)
        pal = build_palette(rgb, mask)
        branches = skeleton_branches(mask, np.maximum(sdf, 0), heat)
        red_branches = linework_branches(mask, heat < 0.42, sdf, heat, min_seg=10, min_area=30)
        white_branches = linework_branches(mask, (heat > 0.80) & (rgb[:, :, 0].astype(int) - rgb[:, :, 2].astype(int) > 18), sdf, heat, min_seg=10, min_area=30)
        contours, _ = cv2.findContours(mask.astype(np.uint8), cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_NONE)
        contours = [cv2.approxPolyDP(c, 1.2, True).reshape(-1, 2) for c in contours if cv2.contourArea(c) > 25]
        np.savez_compressed(os.path.join(OUT, base.replace('.png', '.npz')),
                            mask=mask, sdf=sdf, heat=heat, palette=pal,
                            branches=np.array(branches, dtype=object),
                            red_branches=np.array(red_branches, dtype=object),
                            white_branches=np.array(white_branches, dtype=object),
                            contours=np.array(contours, dtype=object),
                            rgb=rgb)
        ys, xs = np.nonzero(mask)
        print(base, 'mask_px', int(mask.sum()), 'branches', len(branches), 'red', len(red_branches), 'white', len(white_branches), 'contours', len(contours))


if __name__ == '__main__':
    main()
