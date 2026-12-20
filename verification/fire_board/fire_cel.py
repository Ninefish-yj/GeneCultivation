#!/usr/bin/env python3
"""Tutorial-style cel-shaded fire animation (描摹造型 + 教学法平涂分层重绘).

Tutorial recipe implemented for every panel:
  1) clean outer solid silhouette (big belly, long tips, notches, detached flakes)
  2) inner bright/dark split following the motion flow (flat #FFC24A vs #E8501A)
  3) second dark layer (#C93A12) inside the dark side for rhythm
  4) deepest red (#5A1508) pressed only on partial edges + occlusion wedges
  5) restrained flat palette + sparse sparks / shock arcs / smoke-free keep-clean

All layers are vector polygons re-generated per frame: vertices wave/deform
along the traced flow, layers grow in tutorial order along the storyboard path,
then break apart into flakes and embers. Nothing is a pasted bitmap or gradient.
"""
import argparse
import gzip
import math
import os
import pickle
import subprocess
import sys

import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage
from shapely.geometry import Polygon, box
from shapely.ops import unary_union

from cel_shapes import (C_BASE, C_DEEP, C_DEEP2, C_DARK2, C_MID, C_LIGHT, C_LIGHT2, C_HOT,
                        C_BG, C_SHADOW, local_lick_poly, init_shapes)

BASE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, BASE)
import fire_trace as ft

W, H, SS = 640, 360, 2
SAFE = 10
SAFE_BOX = box(SAFE, SAFE, W - SAFE, H - SAFE)

# tutorial flat palette (r >= g >= b strictly)
def smoothstep(a, b, x):
    tt = np.clip((x - a) / (b - a + 1e-6), 0.0, 1.0)
    return tt * tt * (3.0 - 2.0 * tt)


def ease_out(t):
    t = min(1.0, max(0.0, t))
    return 1 - (1 - t) ** 3


def key_curve(keys, t):
    if t <= keys[0][0]:
        return keys[0][1]
    if t >= keys[-1][0]:
        return keys[-1][1]
    for (t0, v0), (t1, v1) in zip(keys[:-1], keys[1:]):
        if t0 <= t <= t1:
            u = (t - t0) / max(1e-6, t1 - t0)
            u = u * u * (3 - 2 * u)
            return v0 + (v1 - v0) * u
    return keys[-1][1]


def fix_poly(pts):
    p = Polygon(np.asarray(pts, float))
    if not p.is_valid:
        p = p.buffer(0)
    return p


def main_poly(g):
    if g is None or g.is_empty:
        return Polygon()
    if g.geom_type == 'MultiPolygon':
        return max(g.geoms, key=lambda q: q.area)
    return g


def iter_polys(geom):
    if geom is None or geom.is_empty:
        return
    gt = geom.geom_type
    if gt == 'Polygon':
        if geom.area > 1.0:
            yield geom
    elif gt in ('MultiPolygon', 'GeometryCollection'):
        for g in geom.geoms:
            yield from iter_polys(g)


def densify_ring(pts, step=4.0):
    """Closed ring: resample each edge so vertices are ~step apart for smooth vector deformation."""
    n = len(pts)
    out = []
    for i in range(n):
        a = pts[i]; b = pts[(i + 1) % n]
        d = float(np.hypot(*(b - a)))
        k = max(1, int(math.ceil(d / step)))
        for j in range(k):
            out.append(a + (b - a) * (j / k))
    return np.asarray(out, np.float32)


class CelArt:
    def __init__(self, model):
        self.m = model
        for k in ('arrival', 'fx', 'fy'):
            model[k] = model[k].astype(np.float32)
        self.spec = model['spec']
        self.w, self.h = model['w'], model['h']
        self.bc = np.array(model['bc'], np.float32)
        self.scale = float(model['scale'])
        self.bbox = model['bbox']
        self.src_xy = np.array(model['src_xy'], np.float32)
        self.screen_c = np.array([W * 0.5, H * 0.5], np.float32)
        self.outer = [main_poly(fix_poly(p)) for p in model['outers']]
        self.outer = [p for p in self.outer if p.area > 120]
        self.outer_union = unary_union(self.outer)
        self.light = [main_poly(fix_poly(p)) for p in model['lights'] if len(p) >= 4]
        self.light = [p for p in self.light if p.area > 60]
        self.core = [main_poly(fix_poly(p)) for p in model['cores'] if len(p) >= 4]
        self.core = [p for p in self.core if p.area > 40]
        self.hot = [main_poly(fix_poly(p)) for p in model['hots'] if len(p) >= 4]
        self.hot = [p for p in self.hot if p.area > 20]
        self.deep = [main_poly(fix_poly(d['poly'])) for d in model['deep'] if len(d['poly']) >= 4]
        self.deep = [p for p in self.deep if p.area > 25]
        self.accents = model['accents']
        # geometry extents for growth clips
        ys, xs = np.nonzero(model['mask'])
        self.grow_src = self.src_xy.astype(float)
        self.grow_bounds = (float(xs.min()), float(ys.min()), float(xs.max()), float(ys.max()))
        self.grow_range = self._grow_range()
        self.rng = np.random.default_rng(abs(hash(self.spec.name)) % (2 ** 31) + 19)
        init_shapes(self)

    # ---------- growth / clip geometry ----------
    def _grow_range(self):
        g = self.spec.grow
        ys, xs = np.nonzero(self.m['mask'])
        if g[0] == 'axis':
            ax, ay = g[1], g[2]
            ln = math.hypot(ax, ay) + 1e-6
            ax, ay = ax / ln, ay / ln
            proj = (xs - self.bc[0]) * ax + (ys - self.bc[1]) * ay
            return float(proj.min()) - 16.0, float(proj.max()) + 16.0, ax, ay
        if g[0] == 'radial':
            sx, sy = g[1], g[2]
            dmax = float(np.max(np.hypot(xs - sx, ys - sy))) + 14.0
            return 0.0, dmax, sx, sy
        return 0.0, 1.0, 0.0, 0.0

    def clip_region(self, prog, t=0.0):
        """Growing front along the storyboard path with a live wavy flame edge."""
        prog = float(np.clip(prog, 0.0, 1.08))
        if prog <= 0.001:
            return Polygon()
        g = self.spec.grow
        ph = 2 * math.pi * t
        if g[0] == 'axis':
            lo, hi, ax, ay = self.grow_range
            span = hi - lo
            cut = lo + span * min(1.0, prog)
            px, py = -ay, ax
            cx, cy = self.bc[0], self.bc[1]
            L = 3000.0
            pts = []
            n = 46
            for vi in np.linspace(-L, L, n):
                wob = (5.0 * math.sin(vi * 0.085 + ph * 2.0 + 0.6) + 2.6 * math.sin(vi * 0.21 - ph * 3.0)) * min(1.0, prog / 0.25)
                pts.append((cx + ax * (cut - wob) + px * vi, cy + ay * (cut - wob) + py * vi))
            pts.append((cx + ax * (lo - L) + px * L, cy + ay * (lo - L) + py * L))
            pts.append((cx + ax * (lo - L) - px * L, cy + ay * (lo - L) - py * L))
            return Polygon(pts)
        if g[0] == 'radial':
            R0, Rmax, sx, sy = self.grow_range
            R = max(0.5, Rmax * min(1.05, prog))
            angs = np.linspace(0, 2 * np.pi, 64, endpoint=False)
            wob = 1.0 + (0.055 * np.sin(5 * angs + ph * 2.0) + 0.03 * np.sin(9 * angs - ph * 3.0)) * min(1.0, prog / 0.25)
            RR = R * wob
            return Polygon(np.stack([sx + np.cos(angs) * RR, sy + np.sin(angs) * RR * 0.82], 1))
        if g[0] == 'angle':
            px, py, a0, a1 = g[1], g[2], g[3], g[4]
            sweep = (a1 - a0) * min(1.02, prog)
            R = 1600.0
            n = max(6, int(sweep / 3.0) + 2)
            th = np.radians(np.linspace(a0, a0 + sweep, n))
            pts = [(px, py)] + [(px + np.cos(t) * R, py + np.sin(t) * R) for t in th]
            return Polygon(pts)
        return Polygon()

    # ---------- vertex flow deformation ----------
    def deform(self, pts, t, layer='outer', closed=True):
        pts = pts.astype(np.float32)
        m = self.m
        if closed:
            nxt = np.roll(pts, -1, 0); prv = np.roll(pts, 1, 0)
        else:
            nxt = np.vstack([pts[1:], pts[-1:]]); prv = np.vstack([pts[:1], pts[:-1]])
        tang = nxt - prv
        tl = np.hypot(tang[:, 0], tang[:, 1]) + 1e-5
        nx, ny = -tang[:, 1] / tl, tang[:, 0] / tl
        seg = np.sqrt(((np.roll(pts, -1, 0) - pts) ** 2).sum(1)) if closed else np.sqrt(((pts[1:] - pts[:-1]) ** 2).sum(1))
        if closed:
            s = np.concatenate([[0], np.cumsum(seg)[:-1]])
        else:
            s = np.concatenate([[0], np.cumsum(seg)])
        s = s / max(1e-3, (s[-1] + (seg[-1] if closed else 0.0)))
        xi = np.clip(pts[:, 0], 0, self.w - 1); yi = np.clip(pts[:, 1], 0, self.h - 1)
        A = ndimage.map_coordinates(m['arrival'], [yi, xi], order=1, mode='nearest')
        Fx = ndimage.map_coordinates(m['fx'], [yi, xi], order=1, mode='nearest')
        Fy = ndimage.map_coordinates(m['fy'], [yi, xi], order=1, mode='nearest')
        # wall-clock energies: breathing amplitude during form, subtle in charge
        env = 0.55 + 0.45 * math.sin(min(1.0, t / 0.85) * math.pi) + (0.25 if t > self.spec.dissolve_start else 0.0)
        P = {'outer': (4.4, 1.55, 0.92, 2.2, 1.0, 0.0),
             'light': (4.0, 1.35, 1.18, 3.2, 6.2, 1.4),
             'core': (3.0, 1.25, 1.42, 3.8, 8.0, 2.2),
             'hot': (2.0, 1.2, 1.6, 2.0, 5.0, 2.8),
             'deep': (1.9, 1.0, 0.85, 1.0, 2.2, 0.6)}[layer]
        amp, k, spd, ph0, sway, drift = P
        ph = 2 * math.pi * t
        wave = np.sin(2 * math.pi * (k * s - spd * t) + ph0)
        wtip = 0.25 + 0.75 * A
        du = nx * amp * env * wtip * wave
        dv = ny * amp * env * wtip * wave * 0.85
        # sway along flow + pulsating surge along flow
        sw = sway * env * np.sin(2 * math.pi * (0.9 * s - 1.15 * t) + 0.7)
        surge = drift * (0.35 + 0.65 * A) * math.sin(2 * math.pi * (1.6 * t) + 0.4)
        out = np.empty_like(pts)
        out[:, 0] = pts[:, 0] + du + Fx * (sw + surge)
        out[:, 1] = pts[:, 1] + dv + Fy * (sw + surge)
        return out

    def xform(self, pts, t):
        spec = self.spec
        sc = self.scale * key_curve(spec.scale_keys, t)
        ang = math.radians(key_curve(spec.rot_keys, t))
        mx = key_curve([(k[0], k[1]) for k in spec.move_keys], t)
        my = key_curve([(k[0], k[2]) for k in spec.move_keys], t)
        q = (pts - self.bc) * sc
        c, s = math.cos(ang), math.sin(ang)
        x = q[:, 0] * c - q[:, 1] * s + self.screen_c[0] + mx
        y = q[:, 0] * s + q[:, 1] * c + self.screen_c[1] + my
        return np.stack([x, y], 1)

    def flow_at(self, x, y):
        xi = int(np.clip(x, 0, self.w - 1)); yi = int(np.clip(y, 0, self.h - 1))
        return float(self.m['fx'][yi, xi]), float(self.m['fy'][yi, xi]), float(self.m['arrival'][yi, xi])

    # ---------- decorative shape libraries ----------
    # ---------- drawing primitives ----------
    def _draw_ring(self, dr, pts_screen, color):
        if len(pts_screen) < 3:
            return
        sp = Polygon(pts_screen)
        if not sp.is_valid:
            sp = sp.buffer(0)
        sp = sp.intersection(SAFE_BOX)
        for p in iter_polys(sp):
            ext = np.asarray(p.exterior.coords[:-1], float)
            if len(ext) < 3:
                continue
            dr.polygon([(float(x) * SS, float(y) * SS) for x, y in ext], fill=color + (255,))

    def draw_geom(self, dr, geom, color, t, layer='outer'):
        for poly in iter_polys(geom):
            ext = np.asarray(poly.exterior.coords[:-1], np.float32)
            if len(ext) < 3:
                continue
            ext = densify_ring(ext, step=4.0 if layer in ('outer', 'light') else 3.2)
            ext = self.deform(ext, t, layer=layer, closed=True)
            scr = self.xform(ext, t)
            self._draw_ring(dr, scr, color)

    def draw_free_poly(self, dr, pts_art, color, t, safe_clip=True):
        """pts in art coords (already animated template), apply global transform and draw."""
        scr = self.xform(pts_art, t)
        if safe_clip:
            self._draw_ring(dr, scr, color)
        else:
            dr.polygon([(float(x) * SS, float(y) * SS) for x, y in scr], fill=color + (255,))
            return
        # already clipped by _draw_ring

    # ---------- frame ----------
    def render_frame(self, t, fi=0, nframes=1):
        spec = self.spec
        r = self.reveal_raw(t)
        dp = float(np.clip((t - spec.dissolve_start) / max(1e-4, 1.0 - spec.dissolve_start), 0, 1))

        def layer_p(lag, retreat):
            x = np.clip((r - lag) / max(1e-4, 1.0 - lag), 0, 1)
            if dp > 0:
                x *= max(0.0, 1.0 - dp * retreat)
            return float(x)

        p_outer = float(r * (1.0 - dp ** 1.45))
        p_light = layer_p(0.14, 0.86)
        p_core = layer_p(0.27, 0.62)
        p_hot = layer_p(0.44, 0.38)
        p_acc = layer_p(0.33, 1.10)
        p_deep = layer_p(0.55, 1.15)

        overlay = Image.new('RGBA', (W * SS, H * SS), (0, 0, 0, 0))
        dr = ImageDraw.Draw(overlay)

        # flat ground shadow
        if t > 0.02:
            gx_art = (self.bbox[0] + self.bbox[2]) * 0.5
            gy_art = self.bbox[3] + 3.0
            gp = self.xform(np.array([[gx_art, gy_art]], np.float32), t)[0]
            rx = (self.bbox[2] - self.bbox[0]) * self.scale * 0.30
            rx = float(np.clip(rx, 40, 200)); ry = rx * 0.15
            gx = float(np.clip(gp[0], SAFE + rx, W - SAFE - rx)); gy = float(np.clip(gp[1], 80, H - SAFE - ry))
            dr.ellipse([(gx - rx) * SS, (gy - ry) * SS, (gx + rx) * SS, (gy + ry) * SS], fill=C_SHADOW + (255,))

        # charge-up flat swirl arcs + converging diamonds
        if t < spec.charge * 1.45:
            ct = t / max(1e-4, spec.charge)
            cx0, cy0 = self.xform(self.src_xy[None, :], t)[0]
            cx0 = float(np.clip(cx0, 60, W - 60)); cy0 = float(np.clip(cy0, 70, H - 70))
            k_on = float(np.sin(math.pi * min(1.0, ct / 1.45)))
            for rr, a0, col in ((44, 20, C_LIGHT), (66, 140, C_MID), (30, 250, C_LIGHT2)):
                st = (t * 380 + a0) % 360
                dr.arc([(cx0 - rr) * SS, (cy0 - rr * 0.62) * SS, (cx0 + rr) * SS, (cy0 + rr * 0.62) * SS],
                       int(st), int(st + 95), fill=col + (255,), width=int(2.4 * SS))
            for i in range(7):
                ph = i * 0.9 + t * 12.0
                rad = (64 - 38 * min(1.0, ct)) * (0.82 + 0.25 * math.sin(i * 1.9 + t * 14))
                px = cx0 + math.cos(ph) * rad; py = cy0 + math.sin(ph) * rad * 0.6
                sz = 2.4 + 1.5 * (i % 2)
                self._diamond(dr, px, py, sz, C_HOT if i % 2 == 0 else C_LIGHT2, rot=ph * 2)

        # ---- 1) outer silhouette (jagged rim licks first, then main body) ----
        if p_outer > 0.002:
            clip_out = self.clip_region(p_outer, t)
            if not clip_out.is_empty:
                # rim tongues
                for li, lk in enumerate(self.edge_licks):
                    if p_outer < lk['arr'] - 0.04:
                        continue
                    grow = float(np.clip((p_outer - lk['arr'] + 0.08) / 0.14, 0.0, 1.0))
                    if grow <= 0.03:
                        continue
                    fl = 0.72 + 0.28 * math.sin(2 * math.pi * (t * 1.7 + lk['phase']))
                    L = lk['L'] * grow * fl
                    Wd = lk['W'] * grow * (0.9 + 0.1 * math.sin(2 * math.pi * (t * 2.1 + lk['phase'])))
                    local = local_lick_poly(L, Wd, bend=0.22 * math.sin(2 * math.pi * (t * 1.1 + lk['phase'])), n=9)
                    ca, sa = lk['dx'], lk['dy']
                    # local +x maps to (dx,dy); +y maps to perpendicular
                    px = lk['ax'] + local[:, 0] * ca - local[:, 1] * sa
                    py = lk['ay'] + local[:, 0] * sa + local[:, 1] * ca
                    pp = self.deform(np.stack([px, py], 1), t, layer='outer', closed=False)
                    # clip lick by growth region so it emerges with silhouette
                    g = fix_poly(pp)
                    g = g.intersection(clip_out)
                    # do not clip to outer union (licks stick out of silhouette)
                    col = C_MID if li % 3 == 1 else C_BASE
                    for poly in iter_polys(g):
                        ext = np.asarray(poly.exterior.coords[:-1], np.float32)
                        self._draw_ring(dr, self.xform(ext, t), col)
                for og in self.outer:
                    g = og.intersection(clip_out)
                    self.draw_geom(dr, g, C_BASE, t, layer='outer')
                # ---- 3) second dark layer tongues hugging the dark rim ----
                for li, lk in enumerate(self.dark_licks):
                    if p_outer < lk['arr'] - 0.04:
                        continue
                    grow = float(np.clip((p_outer - lk['arr'] + 0.08) / 0.15, 0.0, 1.0))
                    if grow <= 0.05:
                        continue
                    ph = 2 * math.pi * (t * 0.95 + lk['phase'])
                    L = lk['L'] * grow * (0.86 + 0.16 * math.sin(ph * 1.6 + 0.5))
                    Wd = lk['W'] * grow * (0.9 + 0.1 * math.sin(ph * 2.0))
                    local = local_lick_poly(L, Wd, bend=0.16 * math.sin(ph + 0.4), n=11)
                    ca, sa = lk['dx'], lk['dy']
                    px = lk['ax'] + local[:, 0] * ca - local[:, 1] * sa
                    py = lk['ay'] + local[:, 0] * sa + local[:, 1] * ca
                    pp = self.deform(np.stack([px, py], 1), t, layer='outer', closed=False)
                    g = fix_poly(pp).intersection(clip_out).intersection(self.outer_union)
                    for poly in iter_polys(g):
                        ext = np.asarray(poly.exterior.coords[:-1], np.float32)
                        self._draw_ring(dr, self.xform(ext, t), C_DARK2)

        # ---- 2) inner bright split ----
        if p_light > 0.002:
            clip_l = self.clip_region(p_light, t)
            if not clip_l.is_empty:
                for lg in self.light:
                    g = lg.intersection(clip_l)
                    if not g.is_empty:
                        self.draw_geom(dr, g, C_LIGHT, t, layer='light')

        # ---- 3) second dark layer: rhythm licks inside silhouette ----
        if p_acc > 0.002 and p_outer > 0.05:
            clip_a = self.clip_region(p_acc, t)
            clip_out = self.clip_region(p_outer, t)
            if not clip_a.is_empty:
                for ai, a in enumerate(self.accents):
                    if p_acc < a['arr'] - 0.12:
                        continue
                    grow = float(np.clip((p_acc - a['arr'] + 0.16) / 0.20, 0.0, 1.0))
                    if grow <= 0.04:
                        continue
                    ph = 2 * math.pi * (t * 0.85 + a['phase'])
                    fx, fy, _ = self.flow_at(a['ax'], a['ay'])
                    slide = a['drift'] * math.sin(ph) * grow
                    ang = math.radians(a['ang']) + math.radians(9.0) * math.sin(ph * 1.3 + 0.5)
                    L = a['L'] * grow * (0.86 + 0.16 * math.sin(ph * 1.7 + 1.0))
                    Wd = a['W'] * grow * (0.92 + 0.10 * math.sin(ph * 2.1))
                    local = local_lick_poly(L, Wd, bend=0.20 * math.sin(ph * 0.9 + 0.3), n=12)
                    # local +x along flow-ish angle
                    ca, sa = math.cos(ang), math.sin(ang)
                    ax = a['ax'] + fx * slide - ca * L * 0.16
                    ay = a['ay'] + fy * slide - sa * L * 0.16
                    px = ax + local[:, 0] * ca - local[:, 1] * sa
                    py = ay + local[:, 0] * sa + local[:, 1] * ca
                    g = fix_poly(np.stack([px, py], 1))
                    g = g.intersection(clip_out).intersection(clip_a)
                    self.draw_geom(dr, g, C_DARK2, t, layer='light')

        # ---- 4) core bright shapes + white-hot spots ----
        if p_core > 0.002:
            clip_c = self.clip_region(p_core, t)
            if dp > 0.48:
                rr = 110.0 * (1.0 - dp) + 16.0
                disc = Polygon([(self.src_xy[0] + math.cos(a) * rr, self.src_xy[1] + math.sin(a) * rr * 0.8)
                                for a in np.linspace(0, 2 * math.pi, 18, endpoint=False)])
                clip_c = clip_c.intersection(disc) if not clip_c.is_empty else clip_c
            if not clip_c.is_empty:
                for cg in self.core:
                    g = cg.intersection(clip_c)
                    if not g.is_empty:
                        self.draw_geom(dr, g, C_LIGHT2, t, layer='core')
        if p_hot > 0.002:
            clip_h = self.clip_region(p_hot, t)
            if dp > 0.40:
                rr = 80.0 * (1.0 - dp) + 10.0
                disc = Polygon([(self.src_xy[0] + math.cos(a) * rr, self.src_xy[1] + math.sin(a) * rr * 0.8)
                                for a in np.linspace(0, 2 * math.pi, 18, endpoint=False)])
                clip_h = clip_h.intersection(disc) if not clip_h.is_empty else clip_h
            if not clip_h.is_empty:
                for hg in self.hot:
                    g = hg.intersection(clip_h)
                    if not g.is_empty:
                        self.draw_geom(dr, g, C_HOT, t, layer='hot')

        # ---- 5) deepest edge patches + occlusion wedges (partial only) ----
        if p_deep > 0.002:
            clip_d = self.clip_region(p_deep, t)
            clip_out = self.clip_region(p_outer, t)
            if not clip_d.is_empty:
                for di, dgeom in enumerate(self.deep):
                    g = dgeom.intersection(clip_out).intersection(clip_d)
                    if not g.is_empty:
                        self.draw_geom(dr, g, C_DEEP, t, layer='deep')

        # ---- 6) detached flakes (drift along flow, fly apart in dissolve) ----
        if r > 0.30 or dp > 0:
            for fi2, fl in enumerate(self.flakes):
                appear = float(smoothstep(0.30, 0.55, r))
                if appear <= 0.05:
                    continue
                ph = 2 * math.pi * (t * 1.15 + fl['phase'])
                dr_amt = fl['drift'] * (0.35 + 0.35 * (0.5 + 0.5 * math.sin(ph))) + dp * (58 + 18 * (fi2 % 3))
                up = 10 * math.sin(ph * 1.3) + dp * 34
                ax = fl['ax'] + fl['dx'] * dr_amt
                ay = fl['ay'] + fl['dy'] * dr_amt - up * 0.55
                ang = math.radians(fl['ang'] + fl['spin'] * (t - 0.5) + dp * fl['spin'] * 1.2)
                sc = appear * (1.0 - 0.35 * dp) * (0.85 + 0.15 * math.sin(ph * 1.6))
                ca, sa = math.cos(ang), math.sin(ang)
                loc = fl['local'] * sc
                px = ax + loc[:, 0] * ca - loc[:, 1] * sa
                py = ay + loc[:, 0] * sa + loc[:, 1] * ca
                pp = np.stack([px, py], 1).astype(np.float32)
                self.draw_free_poly(dr, pp, fl['color'], t)

        # ---- 7) impact burst (flat broken arcs + spikes) ----
        if spec.impact is not None:
            dt = t - spec.impact_t
            if -0.02 < dt < 0.24:
                ix, iy = self.xform(np.array([[spec.impact[0], spec.impact[1]]], np.float32), spec.impact_t)[0]
                ix = float(np.clip(ix, 58, W - 58)); iy = float(np.clip(iy, 58, H - 58))
                q = float(np.clip(dt / 0.22, 0, 1))
                strength = spec.impact[2]
                rad = 14 + 62 * ease_out(q)
                for kk, (rf, col, nseg) in enumerate(((1.0, C_HOT, 3), (0.68, C_LIGHT2, 2))):
                    rr = rad * rf
                    for s_i in range(nseg):
                        a_st = s_i * (360 / nseg) + 25 + q * 40 + kk * 30
                        dr.arc([(ix - rr) * SS, (iy - rr * 0.62) * SS, (ix + rr) * SS, (iy + rr * 0.62) * SS],
                               int(a_st), int(a_st + 360 / nseg * 0.58),
                               fill=col + (255,), width=max(1, int((3.2 - 1.2 * q) * SS)))
                if dt < 0.16:
                    for kk in range(8):
                        ang = kk * (2 * math.pi / 8) + 0.25
                        r0 = 12 + 56 * ease_out(q); r1 = r0 + (18 - 8 * q) * strength
                        px0 = ix + math.cos(ang) * r0; py0 = iy + math.sin(ang) * r0 * 0.66
                        px1 = ix + math.cos(ang) * r1; py1 = iy + math.sin(ang) * r1 * 0.66
                        self._spike(dr, px0, py0, ang, (r1 - r0), 3.0 + 1.6 * (kk % 2), C_LIGHT2 if kk % 2 else C_HOT)

        # ---- 8) sparse sparks / embers ----
        for si, sp in enumerate(self.sparks):
            age = t - sp['birth']
            if age < 0 or age > sp['life']:
                continue
            u = age / sp['life']
            # extra movement during dissolve
            dm = 1.0 + dp * 0.9
            x0, y0 = self.xform(np.array([[sp['x'], sp['y']]], np.float32), float(sp['birth']))[0]
            px = x0 + sp['vx'] * age * dm + 9 * math.sin(age * 15 + si * 1.7)
            py = y0 + sp['vy'] * age * dm - 12 * age * age
            if px < SAFE + 4 or px > W - SAFE - 4 or py < SAFE + 4 or py > H - SAFE - 4:
                continue
            sz = sp['size'] * (1.0 - 0.45 * u)
            self._diamond(dr, px, py, sz, sp['color'], rot=si + age * 8)

        # tiny residual embers guaranteed through last frame
        if dp > 0.62:
            k_rem = float(smoothstep(0.62, 0.9, dp))
            gx, gy = self.xform(np.array([[self.bc[0], self.bbox[3] - 2]], np.float32), 1.0)[0]
            gx = float(np.clip(gx, 130, W - 130)); gy = float(np.clip(gy, 100, H - 34))
            for i in range(6):
                ph = i * 1.31
                ex = gx + (i - 2.5) * 17 + 6 * math.sin(t * 9 + ph)
                ey = gy - 4 - (5 + 3 * (i % 2)) * abs(math.sin(t * 7 + ph * 1.9))
                if SAFE + 4 < ex < W - SAFE - 4 and SAFE + 4 < ey < H - SAFE - 4:
                    sz = (2.4 + 1.8 * (i % 2)) * k_rem
                    self._diamond(dr, ex, ey, sz, C_LIGHT if i % 2 else C_BASE, rot=ph + t * 5)

        # ---- 9) heat ripple lines (subtle, flat warm tone) + afterglow ember bed ----
        if t > 0.34:
            top_y = self.xform(np.array([[self.bc[0], self.bbox[1]]], np.float32), t)[0][1]
            mid_x = self.xform(np.array([[self.bc[0], self.bbox[1]]], np.float32), t)[0][0]
            amp = smoothstep(0.34, 0.55, t) * (1.0 - 0.5 * dp)
            for ri in range(2):
                yy = top_y - 4 - ri * 8 - 3 * math.sin(2 * math.pi * (t * 1.1 + ri * 0.3))
                if yy < SAFE + 6:
                    continue
                pts = []
                for sx in np.linspace(-46 - ri * 8, 46 + ri * 8, 15):
                    px = mid_x + sx + 5 * math.sin(2 * math.pi * (t * 1.3 + ri * 0.25))
                    if px < SAFE + 6 or px > W - SAFE - 6:
                        continue
                    py = yy + amp * 3.4 * math.sin(sx * 0.17 + t * 9.0 + ri * 1.7)
                    pts.append((px * SS, py * SS))
                if len(pts) >= 2:
                    dr.line(pts, fill=(66, 35, 24, 255), width=int(1.4 * SS))
        if dp > 0.20:
            # flat ember bed at the cast point: bright heart lingers longest, no bullseye rings
            sxg, syg = self.xform(self.src_xy[None, :], t)[0]
            sxg = float(np.clip(sxg, 70, W - 70)); syg = float(np.clip(syg, 90, H - 26))
            k1 = float(smoothstep(0.20, 0.55, dp))
            k2 = float(smoothstep(0.34, 0.72, dp))
            k3 = float(smoothstep(0.48, 0.86, dp))
            k4 = float(smoothstep(0.60, 0.96, dp))
            # a few irregular low ember shards (flat) spreading around the bed
            for i in range(5):
                ang = i * 1.3 + 0.4
                rad = (10 + 5 * (i % 3)) * k1
                ex = sxg + math.cos(ang) * rad * 1.9; ey = syg + math.sin(ang) * rad * 0.38
                if ex < SAFE + 8 or ex > W - SAFE - 8: continue
                w = (9 - 1.1 * (i % 3)) * k1; h = max(1.2, w * 0.30)
                dr.ellipse([(ex - w) * SS, (ey - h) * SS, (ex + w) * SS, (ey + h) * SS],
                           fill=(C_DARK2 if i % 2 == 0 else C_BASE) + (255,))
            # shrinking core heart: light -> light2 -> tiny hot
            for rr, col, kk in ((16, C_LIGHT, k2 * k1), (8.5, C_LIGHT2, k3 * k2), (3.2, C_HOT, k4)):
                if kk <= 0.05: continue
                rx = rr * kk * 1.25; ry = max(1.4, rr * kk * 0.42)
                dr.ellipse([(sxg - rx) * SS, (syg - ry) * SS, (sxg + rx) * SS, (syg + ry) * SS],
                           fill=col + (255,))
            if dp > 0.45:
                gr = 30 + 20 * dp
                if sxg - gr > SAFE and sxg + gr < W - SAFE:
                    dr.arc([(sxg - gr) * SS, (syg - gr * 0.28) * SS, (sxg + gr) * SS, (syg + gr * 0.28) * SS],
                           12, 168, fill=(98, 48, 26, 255), width=max(1, int(1.3 * SS)))

        # hard safe-frame clip (sparks / impact arcs may never touch the 10px canvas margin)
        arr = np.array(overlay)
        arr[:SAFE, :, 3] = 0; arr[-SAFE:, :, 3] = 0
        arr[:, :SAFE, 3] = 0; arr[:, -SAFE:, 3] = 0
        overlay = Image.fromarray(arr, 'RGBA')
        # composite over flat warm-dark background
        ov = overlay.resize((W, H), Image.LANCZOS)
        bg = Image.new('RGBA', (W, H), C_BG + (255,))
        out = Image.alpha_composite(bg, ov).convert('RGB')
        return out

    def reveal_raw(self, t):
        spec = self.spec
        if t < spec.charge:
            return 0.085 * (t / max(1e-4, spec.charge)) ** 1.6
        if t < spec.grow_end:
            p = (t - spec.charge) / max(1e-4, spec.grow_end - spec.charge)
            return 0.085 + 0.915 * ease_out(p)
        return 1.0

    def _diamond(self, dr, x, y, sz, color, rot=0.0):
        pts = []
        for k in range(4):
            a = rot + k * math.pi / 2
            pts.append(((x + math.cos(a) * sz * 1.35) * SS, (y + math.sin(a) * sz * 0.85) * SS))
        dr.polygon(pts, fill=color + (255,))

    def _spike(self, dr, x, y, ang, length, halfw, color):
        ca, sa = math.cos(ang), math.sin(ang)
        pts = [(x, y),
               (x + ca * length * 0.35 - sa * halfw, y + sa * length * 0.35 + ca * halfw),
               (x + ca * length, y + sa * length),
               (x + ca * length * 0.35 + sa * halfw, y + sa * length * 0.35 - ca * halfw)]
        dr.polygon([(px * SS, py * SS) for px, py in pts], fill=color + (255,))


def load_art(name):
    with gzip.open(os.path.join(BASE, 'cel_models', name + '.pkl.gz'), 'rb') as f:
        model = pickle.load(f)
    return CelArt(model)


def render_effect(name, fps=30):
    art = load_art(name)
    spec = art.spec
    n = int(round(spec.dur * fps))
    frames = []
    for fi in range(n):
        t = fi / max(1, n - 1)
        frames.append(art.render_frame(t, fi, n))
    return frames


def _render_one(args):
    name, out_dir, fps = args
    spec = next(s for s in ft.SPECS if s.name == name)
    frames = render_effect(name, fps=fps)
    fr_dir = '/tmp/cel_frames/' + name
    os.makedirs(fr_dir, exist_ok=True)
    for i, im in enumerate(frames):
        im.save(os.path.join(fr_dir, 'f%03d.png' % i))
    os.makedirs(out_dir, exist_ok=True)
    gif = os.path.join(out_dir, name + '.gif')
    subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-framerate', str(fps),
                    '-i', os.path.join(fr_dir, 'f%03d.png'),
                    '-vf', 'split[a][b];[a]palettegen=max_colors=64:stats_mode=full[p];'
                           '[b][p]paletteuse=dither=none:diff_mode=rectangle',
                    '-loop', '0', gif], check=True)
    return name, len(frames), gif


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--only', default='')
    ap.add_argument('--out', default=os.path.join(BASE, 'gifs'))
    ap.add_argument('--fps', type=int, default=30)
    ap.add_argument('--workers', type=int, default=4)
    args = ap.parse_args()
    only = set(x for x in args.only.split(',') if x)
    names = [s.name for s in ft.SPECS if (not only or s.name in only)]
    jobs = [(n, args.out, args.fps) for n in names]
    if args.workers > 1 and len(jobs) > 1:
        from concurrent.futures import ProcessPoolExecutor
        with ProcessPoolExecutor(max_workers=args.workers) as ex:
            for name, nf, gif in ex.map(_render_one, jobs):
                print('cel rendered', name, nf, '->', gif)
    else:
        for job in jobs:
            name, nf, gif = _render_one(job)
            print('cel rendered', name, nf, '->', gif)


if __name__ == '__main__':
    main()
