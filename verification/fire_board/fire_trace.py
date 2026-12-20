#!/usr/bin/env python3
"""Trace-guided procedural fire animation (描摹式程序化重绘).

Each hand-drawn storyboard panel is traced into *shape guides*: signed distance
field of the silhouette, heat/palette field, outer contours, red hatching
strokes and white-hot core strokes (all vectorized from the drawing's strokes).
Frames are then REDRAWN procedurally from those guides -- never pasted bitmaps:
silhouette floods along the traced flow, flat layered palette bands (deep red
rim -> orange -> amber -> yellow -> white-hot), traced red hatch strokes flow
over the body, white-hot cores pulse along paths, flame tongues lick at tips,
embers/ash/speed-lines and impact bursts finish the shot.
"""
import argparse
import os
import subprocess
from dataclasses import dataclass

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
from scipy import ndimage

BASE = os.path.dirname(os.path.abspath(__file__))
TRACED = os.path.join(BASE, 'traced')

W, H = 640, 360
SS = 2            # vector overlay supersampling
SAFE = 10         # px margin kept free of pixels

# 平涂色阶：暗红描边 -> 大红 -> 朱红 -> 橙 -> 琥珀 -> 亮黄 -> 浅黄 -> 白热芯
C_DEEP = (116, 16, 14)
C_RED = (184, 24, 14)
C_VERM = (218, 46, 18)
C_ORANGE = (240, 104, 22)
C_AMBER = (252, 164, 36)
C_YELLOW = (255, 210, 62)
C_PALE = (255, 236, 128)
C_WHITE = (255, 250, 222)

BANDS = np.array([C_DEEP, C_RED, C_VERM, C_ORANGE, C_AMBER, C_YELLOW, C_PALE, C_WHITE], np.float32)
# 阈值：v_heat 落在哪一级
BAND_TH = np.array([0.20, 0.29, 0.38, 0.48, 0.62, 0.82, 0.96], np.float32)


def smoothstep(a, b, x):
    tt = np.clip((x - a) / (b - a + 1e-6), 0.0, 1.0)
    return tt * tt * (3.0 - 2.0 * tt)


def ease_out(t):
    t = np.clip(t, 0, 1)
    return 1 - (1 - t) ** 3


def lerp(a, b, t):
    return a + (b - a) * t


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


@dataclass
class PanelSpec:
    name: str
    effect: str
    dur: float
    grow: tuple
    charge: float = 0.17
    grow_end: float = 0.54
    dissolve_start: float = 0.72
    rot_keys: tuple = ((0, 0), (0.55, 0), (1, 0))
    move_keys: tuple = ((0, 0, 0), (0.55, 0, 0), (1, 0, 0))
    scale_keys: tuple = ((0, 0.94), (0.55, 1.03), (1, 1.0))
    impact: tuple = None
    impact_t: float = 0.56
    tongues: int = 16
    note: str = ''


SPECS = [
    PanelSpec('01_overhead_arc', 'fireboard-01-overhead-arc', 1.35,
              ('angle', 160, 205, 115, 420), rot_keys=((0, 8), (0.55, -9), (1, -4)),
              move_keys=((0, -8, 10), (0.55, 6, -6), (1, 0, 0)),
              scale_keys=((0, 0.9), (0.3, 1.02), (0.55, 1.05), (1, 1.0)),
              impact=(278, 185, 0.7), impact_t=0.58, tongues=16),
    PanelSpec('02_back_arc_wall', 'fireboard-02-back-arc-wall', 1.45,
              ('angle', 134, 208, 110, 430), rot_keys=((0, -6), (0.55, 5), (1, 2)),
              move_keys=((0, -10, 8), (0.55, 6, -4), (1, 0, 0)),
              impact=(232, 250, 0.6), impact_t=0.56),
    PanelSpec('03_downslash_crescent', 'fireboard-03-downslash-crescent', 1.30,
              ('angle', 188, 170, 200, 372), rot_keys=((0, -10), (0.55, 9), (1, 3)),
              move_keys=((0, -8, -10), (0.55, 10, 6), (1, 0, 0)),
              impact=(300, 150, 0.9), impact_t=0.54, tongues=16),
    PanelSpec('04_ring_pillars', 'fireboard-04-ring-pillars', 1.50,
              ('radial', 205, 232, 0, -1, 0.22), rot_keys=((0, 0), (0.5, 0), (1, 0)),
              move_keys=((0, 0, 6), (0.52, 0, -4), (1, 0, 0)),
              scale_keys=((0, 0.9), (0.3, 0.97), (0.55, 1.04), (1, 1.0)),
              impact=(205, 190, 0.5), impact_t=0.56, tongues=20),
    PanelSpec('05_rolling_wave', 'fireboard-05-rolling-wave', 1.48,
              ('axis', 1, -0.25), rot_keys=((0, 3), (0.55, -3), (1, 0)),
              move_keys=((0, -18, 4), (0.55, 8, -2), (1, 0, 0)),
              impact=(415, 170, 0.75), impact_t=0.58, tongues=18),
    PanelSpec('06_vortex_beast', 'fireboard-06-flame-vortex-beast', 1.45,
              ('radial', 150, 200, 1, -0.3, 0.55), rot_keys=((0, -3), (0.55, 3), (1, 1)),
              move_keys=((0, -10, 6), (0.55, 10, -4), (1, 0, 0)),
              impact=(470, 70, 0.9), impact_t=0.58, tongues=14),
    PanelSpec('07_dragon_slash', 'fireboard-07-dragon-slash', 1.30,
              ('radial', 150, 200, 1, -0.3, 0.6), rot_keys=((0, -4), (0.55, 3), (1, 1)),
              move_keys=((0, -14, 6), (0.55, 14, -4), (1, 0, 0)),
              scale_keys=((0, 0.93), (0.55, 1.05), (1, 1.0)),
              impact=(500, 60, 1.0), impact_t=0.56, tongues=14),
    PanelSpec('08_fan_blades', 'fireboard-08-fan-blades', 1.22,
              ('radial', 70, 178, 1, -0.2, 0.45), rot_keys=((0, -5), (0.5, 4), (1, 2)),
              move_keys=((0, -8, 2), (0.5, 6, 0), (1, 0, 0)),
              impact=(360, 110, 0.7), impact_t=0.54, tongues=12),
    PanelSpec('09_palm_beam', 'fireboard-09-palm-beam', 1.35,
              ('axis', 1, -0.06), rot_keys=((0, 0), (0.5, 0), (1, 0)),
              move_keys=((0, -12, 0), (0.3, 0, 0), (0.55, 8, 0), (1, 0, 0)),
              scale_keys=((0, 0.92), (0.5, 1.03), (1, 1.0)),
              impact=(500, 115, 1.0), impact_t=0.52, tongues=16),
    PanelSpec('10_sweep_arc', 'fireboard-10-body-sweep-arc', 1.28,
              ('angle', 182, 150, 30, 372), rot_keys=((0, 8), (0.52, -8), (1, -3)),
              move_keys=((0, 8, 8), (0.52, -8, -6), (1, 0, 0)),
              impact=(70, 180, 0.8), impact_t=0.56, tongues=14),
    PanelSpec('11_c_vortex', 'fireboard-11-c-vortex', 1.50,
              ('angle', 285, 150, 135, 400), rot_keys=((0, -4), (0.55, 4), (1, 2)),
              move_keys=((0, -6, 8), (0.55, 6, -4), (1, 0, 0)),
              impact=(480, 160, 0.7), impact_t=0.58, tongues=16),
    PanelSpec('12_flame_shield', 'fireboard-12-flame-shield', 1.50,
              ('axis', 0.15, -1), rot_keys=((0, -2), (0.55, 2), (1, 1)),
              move_keys=((0, 0, 10), (0.55, 0, -3), (1, 0, 0)),
              scale_keys=((0, 0.9), (0.3, 0.96), (0.55, 1.04), (1, 1.0)),
              impact=None, tongues=10),
]


class TracedArt:
    def __init__(self, spec: PanelSpec):
        self.spec = spec
        d = np.load(os.path.join(TRACED, spec.name + '.npz'), allow_pickle=True)
        self.mask = d['mask'].astype(bool)
        self.sdf = d['sdf'].astype(np.float32)
        self.heat = d['heat'].astype(np.float32)
        self.contours = [np.asarray(c, np.float32) for c in d['contours']]
        self.h, self.w = self.mask.shape
        ys, xs = np.nonzero(self.mask)
        self.bbox = (xs.min(), ys.min(), xs.max(), ys.max())
        bw = self.bbox[2] - self.bbox[0] + 1
        bh = self.bbox[3] - self.bbox[1] + 1
        self.bc = ((self.bbox[0] + self.bbox[2]) * 0.5, (self.bbox[1] + self.bbox[3]) * 0.5)
        self.scale = float(min(560.0 / bw, 292.0 / bh, 1.68))
        self.screen_c = (W * 0.5, H * 0.5)
        self.arrival = self._arrival(spec.grow)
        ys, xs = np.nonzero(self.mask & (self.arrival < 0.06))
        if len(xs) == 0:
            ys, xs = np.nonzero(self.mask)
        self.src_xy = (float(xs.mean()), float(ys.mean()))
        self.red_br = self._vectorize(d['red_branches'], min_len=16, max_n=90)
        self.white_br = self._vectorize(d['white_branches'], min_len=13, max_n=40)
        self._init_tongues()
        self._init_particles()

    def _arrival(self, spec):
        kind = spec[0]
        ys, xs = np.nonzero(self.mask)
        if kind == 'axis':
            ax, ay = spec[1], spec[2]
            proj = (xs - self.w * 0.5) * ax + (ys - self.h * 0.5) * ay
            arr = self._norm(proj, xs, ys)
        elif kind == 'radial':
            sx, sy, ax, ay, wa = spec[1], spec[2], spec[3], spec[4], spec[5]
            dist = np.sqrt((xs - sx) ** 2 + (ys - sy) ** 2)
            proj = (xs - self.w * 0.5) * ax + (ys - self.h * 0.5) * ay
            arr = self._norm((1 - wa) * self._norm(dist, xs, ys) + wa * self._norm(proj, xs, ys), xs, ys)
        elif kind == 'angle':
            px, py, a0, a1 = spec[1], spec[2], spec[3], spec[4]
            ang = np.degrees(np.arctan2(ys - py, xs - px))
            dd = (ang - a0) % 360.0
            span = a1 - a0
            tt = np.where(dd <= span, dd / span, 1.0)
            arr = self._norm(tt, xs, ys)
        else:
            raise ValueError(kind)
        field = np.zeros(self.mask.shape, np.float32)
        field[ys, xs] = np.clip(arr, 0, 1)
        return cv2.dilate(field, np.ones((3, 3), np.uint8))

    @staticmethod
    def _norm(vals, xs, ys):
        lo, hi = np.percentile(vals, [2, 98])
        return np.clip((vals - lo) / max(1e-5, hi - lo), 0, 1)

    def _vectorize(self, raw, min_len, max_n):
        out = []
        for b in raw:
            pts = np.asarray(b['pts'], np.float32)
            wds = np.asarray(b['w'], np.float32)
            hts = np.asarray(b['h'], np.float32)
            if len(pts) < 2:
                continue
            seg = np.sqrt(((pts[1:] - pts[:-1]) ** 2).sum(1))
            length = float(seg.sum())
            if length < min_len:
                continue
            s = np.concatenate([[0], np.cumsum(seg)])
            n = max(3, int(length / 4.5) + 1)
            ss = np.linspace(0, length, n)
            rx = np.interp(ss, s, pts[:, 0]); ry = np.interp(ss, s, pts[:, 1])
            rw = np.interp(ss, s, wds); rh = np.interp(ss, s, hts)
            xi = np.clip(pts[:, 0].astype(int), 0, self.w - 1)
            yi = np.clip(pts[:, 1].astype(int), 0, self.h - 1)
            arr = self.arrival[yi, xi]
            out.append(dict(pts=np.stack([rx, ry], 1), w=rw, heat=rh, length=length,
                            arr=float(arr.mean()), arr0=float(arr[0]), arr1=float(arr[-1])))
        out.sort(key=lambda d: -d['length'] * (0.45 + float(d['w'].mean())))
        return out[:max_n]

    def _init_tongues(self):
        anchors = []
        for b in self.red_br[:60] + self.red_br:
            for end_i, prev_i in ((0, 1), (-1, -2)):
                p = b['pts'][end_i]
                dv = p - b['pts'][prev_i]
                n = np.linalg.norm(dv)
                if n < 1e-3:
                    continue
                dv = dv / n
                out_dir = np.array([p[0] - self.w * 0.5, p[1] - self.h * 0.58], np.float32)
                on = np.linalg.norm(out_dir) + 1e-3
                dirv = dv * 0.78 + out_dir / on * 0.22 + np.array([0, -0.20], np.float32)
                dirv = dirv / (np.linalg.norm(dirv) + 1e-5)
                if any((abs(p[0] - a['x']) + abs(p[1] - a['y'])) < 12 for a in anchors):
                    continue
                anchors.append(dict(x=float(p[0]), y=float(p[1]), dx=float(dirv[0]), dy=float(dirv[1]),
                                    arr=float(b['arr1'] if end_i == -1 else b['arr0']),
                                    length=float(np.clip(b['w'].mean() * 0.55 + 13, 15, 34)),
                                    seed=len(anchors) * 1.7 + self.w * 0.013))
        anchors.sort(key=lambda a: -a['length'])
        self.tongues = anchors[: self.spec.tongues]

    def _init_particles(self):
        rng = np.random.default_rng(abs(hash(self.spec.name)) % (2 ** 31))
        ys, xs = np.nonzero(self.mask)
        idx = rng.integers(0, len(xs), 240)
        self.seed_pts = np.stack([xs[idx], ys[idx]], 1).astype(np.float32)
        n = 110
        self.parts = dict(
            birth=rng.uniform(0.10, 0.93, n),
            src_idx=rng.integers(0, len(self.seed_pts), n),
            vx=rng.normal(0, 1, n), vy=rng.normal(0, 1, n),
            swirl=rng.uniform(-1, 1, n), life=rng.uniform(0.12, 0.34, n),
            size=rng.uniform(1.0, 2.4, n), bright=rng.uniform(0.5, 1.0, n),
        )

    def src_to_screen(self, pts, t):
        pts = np.asarray(pts, np.float32).reshape(-1, 2)
        spec = self.spec
        sc = self.scale * key_curve(spec.scale_keys, t)
        ang = np.radians(key_curve(spec.rot_keys, t))
        mx = key_curve([(k[0], k[1]) for k in spec.move_keys], t)
        my = key_curve([(k[0], k[2]) for k in spec.move_keys], t)
        q = (pts - np.array(self.bc, np.float32)) * sc
        c, s = np.cos(ang), np.sin(ang)
        x = q[:, 0] * c - q[:, 1] * s + self.screen_c[0] + mx
        y = q[:, 0] * s + q[:, 1] * c + self.screen_c[1] + my
        return np.stack([x, y], 1)

    def screen_to_src(self, sx, sy, t):
        spec = self.spec
        sc = self.scale * key_curve(spec.scale_keys, t)
        ang = np.radians(key_curve(spec.rot_keys, t))
        mx = key_curve([(k[0], k[1]) for k in spec.move_keys], t)
        my = key_curve([(k[0], k[2]) for k in spec.move_keys], t)
        dx = (sx - self.screen_c[0] - mx) / sc
        dy = (sy - self.screen_c[1] - my) / sc
        c, s = np.cos(-ang), np.sin(-ang)
        u = dx * c - dy * s + self.bc[0]
        v = dx * s + dy * c + self.bc[1]
        return u, v


def noise_fire(u, v, t):
    return (np.sin(u * 0.055 + v * 0.031 + t * 3.1) * 0.55
            + np.sin(u * 0.113 - v * 0.071 - t * 4.7 + 1.3) * 0.30
            + np.sin(u * 0.241 + v * 0.193 + t * 7.9 + 2.1) * 0.15).astype(np.float32)


def noise_edge(u, v, t):
    return (np.sin(u * 0.085 + v * 0.060 + t * 6.0) * 0.52
            + np.sin(u * 0.170 - v * 0.120 - t * 8.3 + 1.7) * 0.30
            + np.sin(u * 0.310 + v * 0.230 + t * 11.0 + 0.6) * 0.18).astype(np.float32)


def wave_disp(u, v, wamp, t):
    """Art-space fluid displacement (returns du,dv)."""
    ph = t * 2 * np.pi
    du = wamp * np.sin(v * 0.045 + ph * 1.6 + u * 0.012)
    dv = wamp * 0.65 * np.cos(u * 0.050 - ph * 1.9 + v * 0.016)
    return du, dv


def wave_disp_pts(pts, wamp, t):
    ph = t * 2 * np.pi
    du = wamp * np.sin(pts[:, 1] * 0.045 + ph * 1.6 + pts[:, 0] * 0.012)
    dv = wamp * 0.65 * np.cos(pts[:, 0] * 0.050 - ph * 1.9 + pts[:, 1] * 0.016)
    return pts + np.stack([du, dv], 1)


def draw_ribbon(dr, sp, widths, col, alpha, ss=SS, taper=True):
    """Draw a variable-width tapered polyline on the supersampled overlay."""
    n = len(sp)
    if n < 2:
        return
    for j in range(n - 1):
        u0 = j / (n - 1)
        u1 = (j + 1) / (n - 1)
        w = widths[j]
        if taper:
            cap = min(1.0, u0 / 0.12 + 0.25, (1 - u0) / 0.14 + 0.15)
            w *= cap
        wj = max(1, int(round(w * ss)))
        a = alpha if np.isscalar(alpha) else alpha[j]
        if a <= 3:
            continue
        dr.line([(sp[j, 0] * ss, sp[j, 1] * ss), (sp[j + 1, 0] * ss, sp[j + 1, 1] * ss)],
                fill=col + (int(a),), width=wj)


def render_frame(art: TracedArt, t, nframes, fi, prev_img=None):
    spec = art.spec
    # ---------------- timeline ----------------
    if t < spec.charge:
        reveal = lerp(0.015, 0.16, ease_out(t / max(1e-4, spec.charge))) * 0.6
    elif t < spec.grow_end:
        p = (t - spec.charge) / max(1e-4, spec.grow_end - spec.charge)
        reveal = lerp(0.10, 1.0, ease_out(p))
    else:
        reveal = 1.0
    dissolve_p = float(np.clip((t - spec.dissolve_start) / max(1e-4, 1.0 - spec.dissolve_start), 0, 1))
    keep_thresh = lerp(1.30, 0.0, dissolve_p ** 1.12) if dissolve_p > 0 else 1.5
    charge_k = float(np.clip(t / max(1e-4, spec.charge), 0, 1))
    charge_pulse = 0.5 + 0.5 * np.sin(t * 30.0)

    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    u, v = art.screen_to_src(xx, yy, t)

    arr_s = ndimage.map_coordinates(art.arrival, [v, u], order=1, mode='nearest')
    tipw = 0.25 + 0.75 * np.clip(arr_s, 0, 1)
    wamp = 2.6 + 2.4 * np.sin(min(1.0, t / 0.8) * np.pi)
    du, dv = wave_disp(u, v, wamp * tipw, t)
    uu = u + du
    vv = v + dv

    sdf = ndimage.map_coordinates(art.sdf, [vv, uu], order=1, mode='constant', cval=-40.0)
    heat = ndimage.map_coordinates(art.heat, [vv, uu], order=1, mode='nearest')
    arr = ndimage.map_coordinates(art.arrival, [vv, uu], order=1, mode='nearest')

    # ---------------- silhouette edge ----------------
    edge_amp = 2.4 + 1.1 * np.sin(t * 9.0) + 1.6 * dissolve_p
    edge = noise_edge(uu, vv, t)
    lick = np.sin(uu * 0.42 + 1.7 * np.sin(vv * 0.085 + t * 5.0) + t * 12.5)
    d = sdf + edge_amp * (0.74 * edge + 0.34 * lick)

    n_grow = noise_fire(uu * 1.1 + 31.0, vv * 1.1, t * 1.3)
    n_diss = noise_fire(uu * 1.35, vv * 1.35, t * 1.6 + 2.0)
    grow_key = arr + 0.08 * n_grow
    diss_key = (arr * 0.58 + 0.44 * (0.5 + 0.5 * n_diss)
                + 0.14 * (0.5 + 0.5 * noise_fire(uu * 2.3, vv * 2.3, t * 2.1))) / 1.10

    body_a = smoothstep(0.0, 1.4, d)
    grow_a = 1.0 - smoothstep(reveal - 0.03, reveal + 0.012, grow_key)
    if reveal >= 0.999:
        grow_a[:] = 1.0
    if dissolve_p > 0:
        keep_a = 1.0 - smoothstep(keep_thresh - 0.05, keep_thresh + 0.012, diss_key)
    else:
        keep_a = 1.0
    alpha = body_a * grow_a * keep_a
    # hard guarantee: nothing (body / glow / lines / sparks) touches the outer SAFE band
    fm = (smoothstep(SAFE - 2, SAFE + 9, xx) * smoothstep(SAFE - 2, SAFE + 9, W - 1 - xx)
          * smoothstep(SAFE - 2, SAFE + 9, yy) * smoothstep(SAFE - 2, SAFE + 9, H - 1 - yy))
    alpha = alpha * fm

    # dry-brush notches at the rim (crisp, sparse)
    streak = np.sin(uu * 0.11 + vv * 0.42 + 2.2 * np.sin(uu * 0.03 + t * 3.0) + t * 4.5)
    rim_zone = 1.0 - smoothstep(1.5, 6.0, d)
    dry = 1.0 - 0.7 * rim_zone * smoothstep(0.55, 0.92, streak)
    alpha *= dry
    if dissolve_p > 0.55:
        alpha *= lerp(1.0, 0.78, (dissolve_p - 0.55) / 0.45)

    # ---------------- flat layered palette bands ----------------
    depth = np.clip((d - 0.8) / 14.0, 0.0, 1.0)
    flow = 0.5 + 0.5 * np.sin(arr * 28.0 - t * 16.0 + 2.3 * np.sin(uu * 0.045 + vv * 0.038 + t * 2.2))
    hatch = 0.5 + 0.5 * np.sin(uu * 0.21 + vv * 0.15 + 1.7 * np.sin(arr * 9.0 - t * 3.5) + t * 2.6)
    core_pulse = np.maximum(0.0, np.sin(arr * 20.0 - t * 18.5 + 1.8 * np.sin(uu * 0.06 + t * 2.0))) ** 2.4
    core_pulse *= smoothstep(0.15, 0.5, depth) * smoothstep(0.40, 0.82, heat)

    # rim forced to deep red; interior follows traced heat + moving streaks
    deep_k = smoothstep(0.10, 0.00, depth)              # 1 at edge
    v_heat = heat + 0.18 * (flow - 0.5) + 0.08 * (hatch - 0.5) + 0.16 * core_pulse
    if t < spec.charge + 0.1:
        v_heat += 0.16 * charge_pulse * (1.0 - smoothstep(0.0, 0.45, arr))
    if dissolve_p > 0:
        v_heat -= 0.50 * dissolve_p
    v_heat = np.clip(v_heat, 0, 1.2)
    idx = np.searchsorted(BAND_TH, v_heat).astype(np.int32)
    idx = np.clip(idx + 1, 1, len(BANDS) - 1)           # interior starts at red
    # white-hot core streaks
    core_mask = (core_pulse > 0.45) & (heat > 0.80) & (depth > 0.22)
    idx = np.where(core_mask, len(BANDS) - 1, idx)
    # deep red rim on top
    rim_mask = d < (2.4 + 1.1 * edge)
    idx = np.where(rim_mask, 0, idx)
    rim2 = (d < 4.6 + 1.4 * edge) & (d >= 2.4 + 1.1 * edge) & (heat < 0.7)
    idx = np.where(rim2 & (idx > 2), 1, idx)
    rgb = BANDS[idx]

    # ---------------- backdrop + warm glow ----------------
    alpha8 = np.clip(alpha * 255.0, 0, 255).astype(np.uint8)
    glow_a = np.asarray(Image.fromarray(alpha8).filter(ImageFilter.GaussianBlur(8.0)), np.float32) / 255.0
    grad = np.linspace(0, 1, H, dtype=np.float32)[:, None, None]
    base = np.array([16, 11, 10], np.float32) + grad * np.array([8, 5, 3], np.float32)
    base = base + glow_a[:, :, None] * np.array([110, 40, 12], np.float32) * 0.46 * fm[:, :, None]
    if t < spec.charge * 1.7:
        gx, gy = art.src_to_screen(np.array([art.src_xy], np.float32), t)[0]
        g = np.exp(-(((xx - gx) ** 2 + (yy - gy) ** 2) / (2 * 46.0 ** 2)))
        base += (g * fm * (0.34 + 0.55 * charge_pulse) * (0.45 + 0.55 * (1 - charge_k)))[:, :, None] * np.array([200, 82, 20], np.float32)

    a3 = alpha[:, :, None]
    img = base * (1.0 - a3) + rgb * a3

    if prev_img is not None and spec.charge * 0.55 < t < spec.grow_end + 0.08:
        k = 0.26 * (1.0 - abs((t - 0.34) / 0.30))
        if k > 0.02:
            img = img * (1 - k) + prev_img * k

    base_img = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8), 'RGB').convert('RGBA')
    overlay = Image.new('RGBA', (W * SS, H * SS), (0, 0, 0, 0))
    dr = ImageDraw.Draw(overlay)

    # ---------------- charge-up: swirling sparks converging on the source ----------------
    if t < spec.charge * 1.55:
        ct = t / max(1e-4, spec.charge)
        cx0, cy0 = art.src_to_screen(np.array([art.src_xy], np.float32), t)[0]
        cx0 = float(np.clip(cx0, 50, W - 50)); cy0 = float(np.clip(cy0, 50, H - 50))
        pulse_in = np.sin(np.pi * np.clip(ct / 1.55, 0, 1))
        for rr, wd, aa0 in ((64, 2, 70), (42, 2, 95), (26, 2, 110)):
            a_arc = int(aa0 * pulse_in)
            if a_arc > 5:
                start = (t * 260 + rr * 3) % 360
                dr.arc([(cx0 - rr) * SS, (cy0 - rr * 0.6) * SS, (cx0 + rr) * SS, (cy0 + rr * 0.6) * SS],
                       int(start), int(start + 105), fill=(255, 178, 58, a_arc), width=wd * SS)
        for k in range(10):
            ph = k * 0.628 + t * 13.0
            rad = (70 - 44 * np.clip(ct, 0, 1)) * (0.85 + 0.25 * np.sin(k * 2.2 + t * 16))
            px0 = cx0 + np.cos(ph) * rad
            py0 = cy0 + np.sin(ph) * rad * 0.58
            px1 = cx0 + np.cos(ph + 0.28) * (rad - 9)
            py1 = cy0 + np.sin(ph + 0.28) * (rad - 9) * 0.58
            aa_s = int(220 * pulse_in * (0.55 + 0.45 * np.sin(k * 1.9 + t * 21)))
            if aa_s > 6:
                dr.line([(px0 * SS, py0 * SS), (px1 * SS, py1 * SS)],
                        fill=(255, 216, 120, aa_s), width=2 * SS)

    sc_now = art.scale * key_curve(spec.scale_keys, t)
    fade_vis = 1.0 - dissolve_p ** 1.35

    # ---------------- traced outer contour (deep red ink line) ----------------
    if dissolve_p < 0.92 and reveal > 0.04:
        for ci, cpts in enumerate(art.contours):
            if len(cpts) < 4:
                continue
            # resample closed contour
            closed = np.vstack([cpts, cpts[:1]])
            seg = np.sqrt(((closed[1:] - closed[:-1]) ** 2).sum(1))
            L = float(seg.sum())
            if L < 60:
                continue
            s = np.concatenate([[0], np.cumsum(seg)])
            n = max(6, int(L / 5.0) + 1)
            ss = np.linspace(0, L, n)
            pp = np.stack([np.interp(ss, s, closed[:, 0]), np.interp(ss, s, closed[:, 1])], 1)
            xi = np.clip(pp[:, 0].astype(int), 0, art.w - 1)
            yi = np.clip(pp[:, 1].astype(int), 0, art.h - 1)
            a_pts = art.arrival[yi, xi]
            pp = wave_disp_pts(pp, wamp * 0.9, t)
            sp = art.src_to_screen(pp, t)
            if sp[:, 0].max() < SAFE or sp[:, 0].min() > W - SAFE or sp[:, 1].max() < SAFE or sp[:, 1].min() > H - SAFE:
                continue
            sp = np.clip(sp, SAFE, [W - SAFE, H - SAFE])
            for j in range(n - 1):
                av = 0.5 * (a_pts[j] + a_pts[j + 1])
                if av > reveal + 0.03:
                    continue
                if dissolve_p > 0 and (0.55 * av + 0.4 * dissolve_p * 1.5) > keep_thresh:
                    continue
                aa = int(178 * fade_vis)
                if aa < 8:
                    continue
                wj = max(2, int(round((1.45 + 0.35 * np.sin(j * 0.5 + ci + t * 7)) * SS)))
                dr.line([(sp[j, 0] * SS, sp[j, 1] * SS), (sp[j + 1, 0] * SS, sp[j + 1, 1] * SS)],
                        fill=(120, 15, 14, aa), width=wj)

    # ---------------- traced red hatch strokes (flowing over the body) ----------------
    if dissolve_p < 0.9 and reveal > 0.05:
        for bi, b in enumerate(art.red_br):
            if reveal < b['arr'] - 0.12:
                continue
            pts = b['pts']
            n = len(pts)
            steps = np.linspace(0, 1, n)
            # local growth progress along the stroke
            gp = np.clip((reveal - b['arr0'] + 0.10) / max(0.08, (b['arr1'] - b['arr0']) + 0.18), 0, 1)
            if gp < 0.06:
                continue
            # dissolve retracts tips
            if dissolve_p > 0:
                gp_d = 1.0 - np.clip((dissolve_p - 0.0) * 1.25 + (b['arr'] - 0.3) * 0.25, 0, 1)
                gp = min(gp, max(0.0, gp_d))
            vis_n = max(2, int(round(gp * n)))
            pp = pts[:vis_n].copy()
            pp = wave_disp_pts(pp, wamp, t)
            sp = art.src_to_screen(pp, t)
            if sp[:, 0].min() < SAFE or sp[:, 0].max() > W - SAFE or sp[:, 1].min() < SAFE or sp[:, 1].max() > H - SAFE:
                sp = np.clip(sp, SAFE, [W - SAFE, H - SAFE])
            # flowing dash (waves travel toward the tip as fire streams out)
            pulse = 0.55 + 0.45 * np.sin(np.arange(vis_n) * 0.55 - t * 12.0 + bi * 1.7)
            w0 = float(np.clip(b['w'].mean() * 0.105, 0.85, 2.15)) * sc_now
            mh = float(np.clip(b['heat'].mean(), 0, 1))
            col = (166, 20, 14) if mh < 0.28 else (206, 36, 15)
            widths = w0 * (0.55 + 0.75 * pulse) * (0.65 + 0.6 * np.sin(steps[:vis_n] * np.pi))
            alpha_arr = np.clip(235 * fade_vis * (0.45 + 0.55 * pulse) * (0.45 + 0.55 * gp), 0, 245)
            draw_ribbon(dr, sp, widths, col, alpha_arr, taper=False)

    # ---------------- traced white-hot core strokes (flowing pulses) ----------------
    if dissolve_p < 0.88 and reveal > 0.06:
        for bi, b in enumerate(art.white_br):
            if reveal < b['arr'] - 0.1:
                continue
            pts = b['pts']
            n = len(pts)
            gp = np.clip((reveal - b['arr0'] + 0.10) / max(0.08, (b['arr1'] - b['arr0']) + 0.18), 0, 1)
            if gp < 0.05:
                continue
            if dissolve_p > 0:
                gp = min(gp, max(0.0, 1.0 - dissolve_p * 1.3))
            vis_n = max(2, int(round(gp * n)))
            pp = wave_disp_pts(pts[:vis_n].copy(), wamp * 1.05, t)
            sp = art.src_to_screen(pp, t)
            if sp[:, 0].min() < SAFE or sp[:, 0].max() > W - SAFE or sp[:, 1].min() < SAFE or sp[:, 1].max() > H - SAFE:
                sp = np.clip(sp, SAFE, [W - SAFE, H - SAFE])
            # pulse train travelling along the core -> 白芯流动
            pulse = np.maximum(0.0, np.sin(np.arange(vis_n) * 0.62 - t * 17.0 + bi * 1.1)) ** 1.4
            w0 = float(np.clip(b['w'].mean() * 0.13, 0.9, 2.2)) * sc_now
            # pale yellow halo stroke
            widths_h = w0 * (0.9 + 0.5 * pulse)
            draw_ribbon(dr, sp, widths_h * 1.7, C_PALE, np.clip(190 * fade_vis * (0.45 + 0.55 * pulse), 0, 220), taper=True)
            # bright white core with moving dashes
            widths_w = w0 * (0.45 + 0.55 * pulse) * (0.5 + 0.5 * np.sin(np.arange(vis_n) * 0.62 - t * 17.0 + bi * 1.1) > 0.05)
            draw_ribbon(dr, sp, widths_w, C_WHITE, np.clip(245 * fade_vis * (0.35 + 0.65 * pulse), 0, 250), taper=True)

    # ---------------- licking flame tongues at traced tips ----------------
    if reveal > 0.08 and dissolve_p < 0.86:
        for ti, a in enumerate(art.tongues):
            if reveal < a['arr'] - 0.06:
                continue
            grow = float(smoothstep(a['arr'] - 0.06, a['arr'] + 0.12, reveal))
            fade = float(1.0 - smoothstep(0.08, 0.82, dissolve_p))
            if grow <= 0.03 or fade <= 0.03:
                continue
            ln = a['length'] * grow * (0.78 + 0.22 * np.sin(t * 12.0 + a['seed'] * 2.1))
            n = 8
            ss = np.linspace(0, 1, n)
            lateral = np.sin(ss * 5.4 - t * 13.0 + a['seed'] * 3.1) * 0.36 * ss * ln
            px, py = -a['dy'], a['dx']
            tx = a['x'] + a['dx'] * ss * ln + px * lateral
            ty = a['y'] + a['dy'] * ss * ln + py * lateral
            pp = wave_disp_pts(np.stack([tx, ty], 1), wamp, t)
            pa = art.src_to_screen(pp, t)
            if pa[:, 0].min() < SAFE or pa[:, 0].max() > W - SAFE or pa[:, 1].min() < SAFE or pa[:, 1].max() > H - SAFE:
                continue
            w0 = (4.0 + 0.18 * a['length']) * sc_now * grow
            for col, wfac, afac in [(C_RED, 1.0, 0.95), (C_ORANGE, 0.68, 0.96),
                                    (C_YELLOW, 0.42, 0.96), (C_WHITE, 0.18, 0.9)]:
                widths = w0 * wfac * (1 - ss) ** 0.75 + 0.3
                al = np.clip(238 * afac * fade * grow * (1 - ss * 0.45), 0, 245)
                draw_ribbon(dr, pa, widths, col, al, taper=False)

    # ---------------- procedural auxiliary: embers, ground bed, speed lines, impact ----------------
    # ground ember bed persists to last frame
    if t > 0.42:
        late = float(smoothstep(0.42, 0.78, t))
        gx, gy = art.src_to_screen(np.array([[art.bc[0], art.bbox[3] + 2]], np.float32), t)[0]
        gx = float(np.clip(gx, 110, W - 110)); gy = float(np.clip(gy, 80, H - 24))
        offs = [-92, -71, -48, -27, -9, 12, 31, 55, 78, 99]
        for i, off in enumerate(offs):
            ph = i * 1.37 + 0.4
            ex = gx + off + 11 * np.sin(t * 4.3 + ph)
            ey = gy - 2 - (6 + 4 * np.sin(i * 2.3)) * abs(np.sin(t * 3.8 + ph * 1.7))
            rr = 1 + int(1.4 * (0.5 + 0.5 * np.sin(t * 8 + ph)))
            aa = int(late * (120 + 70 * np.sin(t * 6 + ph)))
            if aa > 6:
                col = (255, 132 + int(40 * np.sin(t * 5 + ph)), 34)
                dr.rectangle([(ex - rr) * SS, (ey - rr) * SS, (ex + rr) * SS, (ey + rr) * SS], fill=col + (min(215, aa),))

    P = art.parts
    for i in range(len(P['birth'])):
        age = t - P['birth'][i]
        if age < 0 or age > P['life'][i]:
            continue
        u_life = age / P['life'][i]
        sp0 = art.seed_pts[P['src_idx'][i]]
        sx0, sy0 = art.src_to_screen(sp0[None, :], float(P['birth'][i]))[0]
        scb = art.scale * key_curve(spec.scale_keys, float(P['birth'][i]))
        vx = P['vx'][i] * 46.0 * scb
        vy = (P['vy'][i] * 34.0 - 42.0) * scb
        ex = sx0 + vx * age + 15 * np.sin(age * 9 + i) * P['swirl'][i]
        ey = sy0 + vy * age - 15 * age * age
        if ex < SAFE + 4 or ex > W - SAFE - 4 or ey < SAFE + 4 or ey > H - SAFE - 4:
            continue
        fade = (1 - u_life) ** 1.2
        b = P['bright'][i] * (1 - u_life * 0.55)
        col = (255, int(120 + 120 * b), int(30 + 150 * max(0, b - 0.45) * 2))
        rr = max(1, int(round(P['size'][i] * (1 - 0.35 * u_life))))
        aa = int(255 * fade)
        if aa < 8:
            continue
        dr.rectangle([(ex - rr) * SS, (ey - rr) * SS, (ex + rr) * SS, (ey + rr) * SS], fill=col + (aa,))
        if rr >= 2:
            dr.point((ex * SS, (ey - 2) * SS), fill=(255, 246, 200, min(255, aa)))

    if spec.charge * 0.8 < t < spec.grow_end + 0.14 and spec.name not in ('04_ring_pillars', '12_flame_shield'):
        q = (t - spec.charge) / max(1e-4, spec.grow_end - spec.charge + 0.12)
        for i in range(7):
            off = (i - 3) * 12
            cy = H * 0.5 + off * 1.5 + 12 * np.sin(i * 1.7 + t * 8)
            x0 = 70 + ((i * 53 + t * 820) % 170)
            ln = 44 + 20 * np.sin(i * 2.1)
            al = int(85 * np.sin(np.pi * np.clip(q, 0, 1)) * (0.5 + 0.5 * np.sin(i * 1.3)))
            if al > 6:
                dr.line([(x0 * SS, cy * SS), (min(W - SAFE - 26, x0 + ln) * SS, (cy - 2) * SS)],
                        fill=(255, 198, 100, al), width=SS)

    if spec.impact is not None:
        dt = t - spec.impact_t
        if -0.03 < dt < 0.25:
            ix, iy = art.src_to_screen(np.array([[spec.impact[0], spec.impact[1]]], np.float32), spec.impact_t)[0]
            ix = float(np.clip(ix, 60, W - 60)); iy = float(np.clip(iy, 60, H - 60))
            q = np.clip(dt / 0.23, 0, 1)
            strength = spec.impact[2]
            rad = int(8 + 78 * ease_out(q))
            ring_a = int(190 * (1 - q) ** 1.4 * strength)
            if ring_a > 4:
                for kk in range(5):
                    a_st = kk * 72 + 10 + q * 32
                    dr.arc([(ix - rad) * SS, (iy - rad * 0.62) * SS, (ix + rad) * SS, (iy + rad * 0.62) * SS],
                           int(a_st), int(a_st + 44), fill=(255, 214, 118, ring_a), width=3 * SS)
                rad2 = int(rad * 0.72)
                for kk in range(4):
                    a_st = kk * 90 + 30 - q * 40
                    dr.arc([(ix - rad2) * SS, (iy - rad2 * 0.45) * SS, (ix + rad2) * SS, (iy + rad2 * 0.45) * SS],
                           int(a_st), int(a_st + 52), fill=(255, 142, 46, int(ring_a * 0.75)), width=2 * SS)
            for k in range(12):
                ang = k * (2 * np.pi / 12) + 0.3
                r0 = 12 + 88 * ease_out(q)
                r1 = r0 + 13 * (1 - q)
                x0 = ix + np.cos(ang) * r0; y0 = iy + q * 26 + np.sin(ang) * r0 * 0.62
                x1 = ix + np.cos(ang) * r1; y1 = iy + q * 26 + np.sin(ang) * r1 * 0.62
                x0 = float(np.clip(x0, SAFE, W - SAFE)); x1 = float(np.clip(x1, SAFE, W - SAFE))
                y0 = float(np.clip(y0, SAFE, H - SAFE)); y1 = float(np.clip(y1, SAFE, H - SAFE))
                aa = int(215 * (1 - q) * strength)
                if aa > 6:
                    dr.line([(x0 * SS, y0 * SS), (x1 * SS, y1 * SS)], fill=(255, 224, 136, aa), width=(2 if k % 2 == 0 else 1) * SS)
            if dt < 0.09:
                # short hot flash rays instead of an opaque disk
                fr = 8 + 26 * (dt / 0.09)
                fa = int(230 * (1 - dt / 0.09) * strength)
                for kk in range(8):
                    ang = kk * np.pi / 4 + 0.2
                    dr.line([((ix + np.cos(ang) * fr * 0.3) * SS, (iy + np.sin(ang) * fr * 0.3) * SS),
                             ((ix + np.cos(ang) * fr) * SS, (iy + np.sin(ang) * fr) * SS)],
                            fill=(255, 248, 214, fa), width=2 * SS)

    ov_np = np.asarray(overlay).astype(np.float32)
    fm_ss = np.repeat(np.repeat(fm, SS, axis=0), SS, axis=1)
    ov_np[:, :, 3] *= fm_ss
    overlay = Image.fromarray(np.clip(ov_np, 0, 255).astype(np.uint8), 'RGBA')
    overlay = overlay.resize((W, H), Image.LANCZOS)
    canvas = Image.alpha_composite(base_img, overlay).convert('RGB')
    return canvas


def render_effect(spec: PanelSpec, out_dir, fps=30):
    art = TracedArt(spec)
    nframes = int(round(spec.dur * fps))
    frames = []
    prev = None
    for fi in range(nframes):
        t = fi / max(1, nframes - 1)
        img = render_frame(art, t, nframes, fi, prev)
        frames.append(img)
        prev = np.asarray(img, np.float32)
    return frames


def save_gif(frames, gif_path, fps=30, tmp_prefix='/tmp/fir_trace_'):
    os.makedirs(os.path.dirname(gif_path), exist_ok=True)
    fr_dir = tmp_prefix + os.path.basename(gif_path).replace('.gif', '')
    os.makedirs(fr_dir, exist_ok=True)
    for i, im in enumerate(frames):
        im.save(os.path.join(fr_dir, 'f%03d.png' % i))
    cmd = ['ffmpeg', '-y', '-loglevel', 'error', '-framerate', str(fps),
           '-i', os.path.join(fr_dir, 'f%03d.png'),
           '-vf', 'split[a][b];[a]palettegen=max_colors=128:stats_mode=full[p];[b][p]paletteuse=dither=bayer:bayer_scale=3:diff_mode=rectangle',
           '-loop', '0', gif_path]
    subprocess.run(cmd, check=True)
    return gif_path


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--only', default='')
    ap.add_argument('--out', default=os.path.join(BASE, 'gifs'))
    ap.add_argument('--fps', type=int, default=30)
    args = ap.parse_args()
    only = set(x for x in args.only.split(',') if x)
    for spec in SPECS:
        if only and spec.name not in only:
            continue
        frames = render_effect(spec, os.path.join(BASE, 'tmp_frames', spec.name), fps=args.fps)
        gif = save_gif(frames, os.path.join(args.out, spec.name + '.gif'), fps=args.fps)
        print('rendered', spec.name, len(frames), 'frames ->', gif)


if __name__ == '__main__':
    main()
