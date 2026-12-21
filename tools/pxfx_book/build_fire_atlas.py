#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""共享手绘火元素图集（fire atlas）：一套图元供 5 类动作原型复用，量产时按律重出。

为什么单开一本：
  ⑨/⑤ 的 gold_*/coal_block/heat_wave/coal_dust 是"某条专属"的板；量产 450 条时若每条都从零画，
  既画不动也必然走形。所以拆出这一层"共用火元素图元"：所有条目的特效都由这些图元按阶段节拍组合，
  条目之间只差**节拍表、缩放、目标距离、色板重出**，画出的一致性由图元层统一保证。

口径（硬约束）：
  - 只允许出现传入色板（8 阶）里的颜色：逐像素吸附，杜绝串色。
  - 手绘感 = 抖动多边形 + 分段收细笔触 + 硬边（不做渐变糊、不做矢量平滑）。
  - 画布尺寸按"单图元够用"给，组合时靠 Blit 缩放，不在图元里做大画布。

用法：
    python3 tools/pxfx_book/build_fire_atlas.py                # 出火篇（8 阶赤红）
    python3 tools/pxfx_book/build_fire_atlas.py --palette hex,hex,...   # 换律色板重出
    python3 tools/pxfx_book/build_fire_atlas.py --preview /tmp/fire_atlas.png
"""
import math
import os
import random
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import build_fx_books as base  # noqa: E402
from build_atlas_books import (  # noqa: E402
    jitter_poly, layer, quantize_frame, rgba, tapered_stroke,
)

# 火篇通用 8 阶（= roster laws[火].palette，也是 37 条缺 fxDesign 时的兜底色板）
FIRE = ['#100402', '#350E04', '#531204', '#922005', '#D02D04', '#FF3000', '#FFAF89', '#FFE2D0']

PAL = FIRE  # 运行时由 main 覆盖


def to_index_frames(frames, pal):
    """色板帧 → 索引帧：把每个像素换成"它在 8 阶色板里的序号"（灰度 index*17 + 原 alpha）。

    为什么要索引：450 条技巧有 360 套各不相同的色板，若每条都烘一套图元，素材会膨胀到几十 MB。
    烘成索引后图集只存一份，"用什么颜色"由实机按该条目色板在 Blit 时查表决定
    （C# 侧 PxFrameBook.BlitIndexed），既守住"只允许 roster 色板内颜色"的硬约束，
    又让包体增量与条目数无关。
    """
    out = []
    cols = [tuple(int(h.lstrip('#')[i:i + 2], 16) for i in (0, 2, 4)) for h in pal]
    for im in frames:
        px = im.convert('RGBA').load()
        w, h = im.size
        dst = Image.new('RGBA', (w, h), (0, 0, 0, 0))
        dp = dst.load()
        for y in range(h):
            for x in range(w):
                r, g, b, a = px[x, y]
                if a == 0:
                    continue
                best, bd = 0, 1 << 30
                for i, (cr, cg, cb) in enumerate(cols):
                    d = (r - cr) ** 2 + (g - cg) ** 2 + (b - cb) ** 2
                    if d < bd:
                        best, bd = i, d
                v = best * 17
                dp[x, y] = (v, v, v, a)
        out.append(dst)
    return out


def _p(i, a=255):
    return rgba(PAL[i], a)


# ───────────────────────── 图元 1：火舌 ─────────────────────────

def _wavy_tongue(d, cx, by, height, width, sway, col, alpha, seed, seg=14, jit=0.10):
    """一簇火舌：沿一条带 S 弯的竖线逐段收细，边缘抖动（手绘感），顶端收成尖。"""
    rnd = random.Random(seed)
    pts = []
    for i in range(seg + 1):
        u = i / seg
        y = by - height * u
        x = cx + sway * (u ** 1.6) + math.sin(u * 3.4 + seed * 0.7) * width * 0.22 * u
        pts.append((x + rnd.uniform(-jit, jit) * width, y))
    for i in range(seg):
        u0, u1 = i / seg, (i + 1) / seg
        w0 = width * (1.0 - u0) ** 0.75 * 0.5
        w1 = width * (1.0 - u1) ** 0.75 * 0.5
        w0 += 0.6 if u0 < 0.12 else 0.0          # 底部不收到 0，贴着"燃烧面"
        w1 += 0.6 if u1 < 0.12 else 0.0
        j0, j1 = rnd.uniform(-0.8, 0.8), rnd.uniform(-0.8, 0.8)
        (ax, ay), (bx, byy) = pts[i], pts[i + 1]
        d.polygon([(ax - w0 + j0, ay), (bx - w1 + j1, byy), (bx + w1 + j1, byy), (ax + w0 + j0, ay)],
                  fill=col if alpha >= 255 else col[:3] + (alpha,))


def flame_tongue_frames(w=44, h=80, nframes=12):
    """一簇向上收细的火舌：外层暗红外焰 + 中层橙主焰 + 内层白热芯，三簇长短不一地摆动。

    锚在底部中线（贴地点 / 掌心），组合时把锚放在脚底。
    """
    frames = []
    for f in range(nframes):
        im, d = layer(w, h)
        t = f / (nframes - 1.0)
        cx, by = w / 2.0, h - 3.0
        ph = t * 2 * math.pi
        sway = math.sin(ph) * w * 0.14
        high = h * (0.80 + 0.07 * math.sin(ph + 0.9))
        # 外层：三簇（中间最高，两侧矮），暗红
        for i, (dx, hk, sd) in enumerate(((-0.20, 0.66, 3), (0.0, 1.0, 1), (0.21, 0.58, 5))):
            _wavy_tongue(d, cx + w * dx, by, high * hk, w * 0.34, sway * (0.6 + 0.2 * i),
                         rgba(PAL[2], 225), 225, 11 + sd + f, seg=13, jit=0.05)
        # 中层：主焰橙（比外焰矮窄，明确在白热核外一圈）
        _wavy_tongue(d, cx + sway * 0.4, by, high * 0.74, w * 0.22, sway * 0.7,
                     rgba(PAL[4], 240), 240, 31 + f, seg=12, jit=0.04)
        # 内层：亮橙
        _wavy_tongue(d, cx + sway * 0.5, by, high * 0.52, w * 0.13, sway * 0.8,
                     rgba(PAL[5], 245), 245, 41 + f, seg=10, jit=0.03)
        # 芯：白热
        _wavy_tongue(d, cx + sway * 0.6, by, high * 0.32, w * 0.07, sway * 0.9,
                     rgba(PAL[7], 250), 250, 51 + f, seg=8, jit=0.02)
        # 舌缘碎火星（手绘感的飞散舌尖）
        rnd = random.Random(70 + f)
        for i in range(4):
            x = cx + rnd.uniform(-w * 0.22, w * 0.22) + sway * 0.8
            y = by - high * rnd.uniform(0.62, 0.98)
            tapered_stroke(d, x, y, x + rnd.uniform(-2.5, 2.5), y - rnd.uniform(3, 7),
                           2.0, 0.5, rgba(PAL[3], 200), 80 + i + f, seg=3, wob=0.3)
        # 底部灼面
        d.polygon(jitter_poly(cx, by - 1.5, w * 0.30, 2.6, 11, 90 + f, 0.26), fill=rgba(PAL[4], 205))
        frames.append(quantize_frame(im, PAL))
    return frames


# ───────────────────────── 图元 2：余烬粒 ─────────────────────────

def ember_grain_frames(size=18, nframes=6):
    """一粒余烬：暗红点 → 亮橙 → 收成白点 → 灭。锚在中心。"""
    frames = []
    c = size / 2.0
    for f in range(nframes):
        im, d = layer(size, size)
        t = f / (nframes - 1.0)
        r = 2.2 + 2.6 * math.sin(math.pi * min(1.0, t * 1.15))
        a = int(255 * (1.0 - 0.85 * t))
        d.polygon(jitter_poly(c, c, r * 1.7, r * 1.5, 8, 200 + f, 0.32), fill=_p(3, int(a * 0.7)))
        d.polygon(jitter_poly(c, c, r, r * 0.92, 8, 210 + f, 0.26), fill=_p(5, a))
        d.polygon(jitter_poly(c, c, r * 0.45, r * 0.42, 7, 220 + f, 0.2), fill=_p(7, a))
        frames.append(quantize_frame(im, PAL))
    return frames


# ───────────────────────── 图元 3：暖灰烟团 ─────────────────────────

def smoke_puff_frames(w=130, h=96, nframes=10):
    """暖灰烟团：底部两团起，逐帧上浮变宽变淡（用色板低阶做烟，避免冷灰）。"""
    frames = []
    for f in range(nframes):
        im, d = layer(w, h)
        t = f / (nframes - 1.0)
        cx, by = w / 2.0, h * 0.78
        for i in range(7):
            rnd = random.Random(300 + i)
            ox = rnd.uniform(-w * 0.24, w * 0.24) * (1 + 0.9 * t)
            oy = by - h * (0.12 + 0.46 * t) * rnd.uniform(0.5, 1.0)
            rx = w * (0.13 + 0.10 * t) * rnd.uniform(0.8, 1.2)
            ry = h * (0.10 + 0.08 * t) * rnd.uniform(0.8, 1.2)
            a = int(155 * (1.0 - t) * rnd.uniform(0.7, 1.0))
            if a <= 2:
                continue
            d.polygon(jitter_poly(cx + ox, oy, rx, ry, 10, 310 + i + f, 0.30), fill=_p(2, a))
            d.polygon(jitter_poly(cx + ox, oy - 1, rx * 0.7, ry * 0.7, 9, 330 + i + f, 0.26),
                      fill=_p(3, int(a * 0.62)))
        # 底部贴地的一点暖光
        if t < 0.5:
            d.polygon(jitter_poly(cx, by, w * 0.20, 3.0, 9, 350 + f, 0.3),
                      fill=_p(4, int(90 * (1 - t * 2))))
        frames.append(quantize_frame(im, PAL))
    return frames


# ───────────────────────── 图元 4：月牙火弧 ─────────────────────────

def arc_band_frames(w=260, h=130, nframes=8):
    """横扫月牙（武器斩击/腿脚用）：一条**横向压扁**的浅弧刃痕，两端收成尖。

    几何：弧心放到画布下方外侧（cx=w/2, cy≈1.9h），半径≈1.55h，只取顶部一段，
    于是弧面横贯画面、微微鼓起——这才是"横扫"，不是竖着劈的月牙。
    锚在左端（出手位置），组合时按需翻转/缩放。
    """
    frames = []
    cx, cy = w / 2.0, h * 1.90
    R = h * 1.55
    for f in range(nframes):
        im, d = layer(w, h)
        t = f / (nframes - 1.0)
        span = (0.42, 0.60, 0.74, 0.80, 0.76, 0.66, 0.52, 0.38)[f]
        cold = max(0.0, (t - 0.55) / 0.45)
        seq = ((2, 17), (4, 12), (5, 7), (6, 3))
        n = 12
        for ci, (col, th) in enumerate(seq):
            palette_idx = col
            if cold > 0.35 and palette_idx >= 5:
                palette_idx = 4
            if cold > 0.7 and palette_idx >= 4:
                palette_idx = 3
            alpha = int(235 * (1.0 - 0.55 * cold) * (1.0 if ci < 2 else 0.95))
            for k in range(n):
                a0 = -span + 2 * span * (k / n)
                a1 = -span + 2 * span * ((k + 1) / n)
                pa = (cx + math.sin(a0) * R, cy - math.cos(a0) * R)
                pb = (cx + math.sin(a1) * R, cy - math.cos(a1) * R)
                # 两端收成尖，做成真正的月牙（否则像根厚香蕉）
                wa = th * (0.10 + 0.90 * math.sin(math.pi * k / n) ** 0.7) * 0.5
                wb = th * (0.10 + 0.90 * math.sin(math.pi * (k + 1) / n) ** 0.7) * 0.5
                nx, ny = math.sin((a0 + a1) / 2), -math.cos((a0 + a1) / 2)
                d.polygon([(pa[0] + nx * wa, pa[1] + ny * wa), (pb[0] + nx * wb, pb[1] + ny * wb),
                           (pb[0] - nx * wb, pb[1] - ny * wb), (pa[0] - nx * wa, pa[1] - ny * wa)],
                          fill=_p(palette_idx, alpha))
        # 沿弧溅出的碎火星（主体段最多）
        rnd = random.Random(500 + f)
        for i in range(int(16 * (1 - cold))):
            a = rnd.uniform(-span, span)
            rr = R * rnd.uniform(1.0, 1.05)
            x, y = cx + math.sin(a) * rr, cy - math.cos(a) * rr
            if y < 0 or y > h or x < 0 or x > w:
                continue
            s2 = rnd.uniform(1.0, 2.2)
            d.polygon(jitter_poly(x, y, s2, s2, 6, 520 + i + f, 0.3), fill=_p(6, int(220 * (1 - cold))))
        # 弧面下方一点贴地余晖（横斩扫过地面的观感）
        if f < 5:
            d.polygon(jitter_poly(cx, cy - R + h * 0.10, w * 0.30, h * 0.035, 12, 540 + f, 0.3),
                      fill=_p(3, int(55 * (1 - f / 5.0))))
        frames.append(quantize_frame(im, PAL))
    return frames


# ───────────────────────── 图元 5：直刺火束 ─────────────────────────

def streak_thrust_frames(w=170, h=44, nframes=6):
    """直刺火束（拳掌指的直刺/穿）：白热尖 + 收细长身 + 两道速度线，锚在左端中线。"""
    frames = []
    for f in range(nframes):
        im, d = layer(w, h)
        cy = h / 2.0
        L = w * (0.66, 0.88, 1.0, 0.94, 0.78, 0.58)[f]
        th = (10.0, 12.5, 11.0, 8.5, 6.0, 4.0)[f]
        tapered_stroke(d, 4, cy, 4 + L, cy, th * 2.1, 1.2, _p(3, 210), 600 + f, seg=10, wob=0.14)
        tapered_stroke(d, 6, cy, 6 + L * 0.96, cy, th * 1.15, 1.0, _p(4, 240), 610 + f, seg=10, wob=0.12)
        tapered_stroke(d, 8, cy, 8 + L * 0.88, cy, th * 0.52, 0.9, _p(6, 250), 620 + f, seg=9, wob=0.10)
        tapered_stroke(d, 10, cy, 10 + L * 0.66, cy, th * 0.26, 0.8, _p(7, 255), 630 + f, seg=8, wob=0.08)
        # 白热尖（不画楔形箭头，收成一点）
        tapered_stroke(d, 8 + L * 0.94, cy, 10 + L * 1.06, cy, 3.0, 0.4, _p(7, 245), 640 + f, seg=3, wob=0.1)
        # 速度线
        rnd = random.Random(650 + f)
        for i in range(2):
            y = cy + rnd.uniform(-th * 0.8, th * 0.8)
            tapered_stroke(d, 2, y, 2 + L * 0.26, y, 1.6, 0.5, _p(5, 170), 660 + i + f, seg=4, wob=0.2)
        frames.append(quantize_frame(im, PAL))
    return frames


# ───────────────────────── 图元 6：贴地冲击环 ─────────────────────────

def shock_ring_frames(w=280, h=90, nframes=10):
    """贴地冲击环（腿脚/领域用）：椭圆环由小到大向外推，环锋带火星，后段变暗。锚在中心底线。

    关键：环必须是**有厚度的带**（≈8–12px），不能只是 1px 描边——
    实机上环会被纵向压扁到 0.3–0.4 倍，1px 描边压完就是一条看不见的细线。
    """
    frames = []
    cy = h * 0.56
    cx = w / 2.0
    for f in range(nframes):
        t = f / (nframes - 1.0)
        rx = w * (0.14 + 0.36 * t)
        ry = h * (0.12 + 0.26 * t)
        fade = 1.0 - 0.72 * t
        # 环带厚度（以归一化半径 e 为单位）：环小的时候相对更厚，保证任何尺寸都能看清
        te = 0.22 - 0.05 * t
        rnd = random.Random(700 + f)
        # 手绘感：沿角度做低频抖动，环边不是完美椭圆
        wob = [rnd.uniform(-0.020, 0.020) for _ in range(24)]
        px = []
        for y in range(h):
            for x in range(w):
                dx = (x - cx) / rx
                dy = (y - cy) / ry
                e = math.sqrt(dx * dx + dy * dy)
                a = math.atan2(dy, dx) / (2 * math.pi)
                wi = int((a + 0.5) * 24) % 24
                e2 = e - wob[wi]
                u = 1.0 - abs(e2 - 1.0) / te
                if u <= 0.0:
                    px.append((0, 0, 0, 0))
                    continue
                al = (u ** 1.35) * fade
                if al <= 0.02:
                    px.append((0, 0, 0, 0))
                    continue
                ci = 6 if u > 0.76 else (4 if u > 0.44 else (3 if u > 0.16 else 2))
                r, g, b = _p(ci)[:3] if isinstance(_p(ci), tuple) else _p(ci)[:3]
                px.append((r, g, b, int(min(255, al * 255))))
        im = Image.new('RGBA', (w, h))
        im.putdata(px)
        # 环锋火星
        for i in range(8):
            aa = rnd.uniform(0, 2 * math.pi)
            x = cx + math.cos(aa) * rx * rnd.uniform(1.02, 1.14)
            y = cy + math.sin(aa) * ry * rnd.uniform(1.02, 1.14)
            if y > h - 2 or y < 0:
                continue
            sz = rnd.uniform(0.9, 1.9)
            d = ImageDraw.Draw(im)
            poly = [(x, y - sz), (x + sz, y), (x, y + sz), (x - sz, y)]
            d.polygon(poly, fill=_p(6, int(220 * fade)))
        frames.append(quantize_frame(im, PAL))
    return frames


# ───────────────────────── 图元 7：贴地灼痕 ─────────────────────────

def scorch_patch_frames(w=150, h=44, nframes=8):
    """贴地灼痕：一整片不规则暗斑 + 几点余烬，逐帧压暗熄灭。锚在中心。

    注意：灼痕是"地上一片被烧黑的痕"，不是"一排碎块"。
    早期版本用 9 块分散斑，实机缩放后读成一排悬空土块，故改为单片连片暗斑。
    """
    frames = []
    for f in range(nframes):
        im, d = layer(w, h)
        t = f / (nframes - 1.0)
        cy = h * 0.58
        rnd = random.Random(800)
        # 一片连片暗斑：几个大幅重叠的低矮多边形，边缘抖动
        for i in range(5):
            ox = rnd.uniform(-w * 0.16, w * 0.16)
            oy = rnd.uniform(-h * 0.05, h * 0.05)
            rx = w * rnd.uniform(0.14, 0.20)
            ry = h * rnd.uniform(0.13, 0.17)
            a = int(150 * (1 - 0.85 * t) * rnd.uniform(0.75, 1.0))
            if a <= 2:
                continue
            d.polygon(jitter_poly(w / 2.0 + ox, cy + oy, rx, ry, 11, 820 + i, 0.22), fill=_p(1, a))
        # 斑心更暗一点（烧穿）
        a0 = int(120 * (1 - 0.85 * t))
        if a0 > 3:
            d.polygon(jitter_poly(w / 2.0, cy, w * 0.09, h * 0.10, 10, 860, 0.20), fill=_p(0, a0))
        # 余烬点（后段只剩零星）
        for i in range(5):
            ox = rnd.uniform(-w * 0.16, w * 0.16)
            a = int(230 * (1 - 0.9 * t) * rnd.uniform(0.6, 1.0))
            if a <= 3:
                continue
            s2 = rnd.uniform(0.8, 1.5)
            d.polygon(jitter_poly(w / 2.0 + ox, cy + rnd.uniform(-1.5, 2), s2, s2, 6, 840 + i + f, 0.3),
                      fill=_p(4 if t < 0.55 else 3, a))
        frames.append(quantize_frame(im, PAL))
    return frames


# ───────────────────────── 图元 8：白热核 ─────────────────────────

def white_core_frames(size=52, nframes=8):
    """白热核：一点 → 白热鼓开 → 收成亮芯（起手聚核 / 命中白闪用）。锚在中心。"""
    frames = []
    c = size / 2.0
    for f in range(nframes):
        im, d = layer(size, size)
        t = f / (nframes - 1.0)
        grow = math.sin(math.pi * min(1.0, t * 1.05)) * 0.85 + 0.35
        r = size * 0.10 * grow
        a = int(255 * (1.0 - 0.55 * max(0.0, t - 0.6) / 0.4))
        d.polygon(jitter_poly(c, c, r * 2.1, r * 2.0, 12, 900 + f, 0.22), fill=_p(3, int(a * 0.55)))
        d.polygon(jitter_poly(c, c, r * 1.35, r * 1.30, 11, 910 + f, 0.18), fill=_p(5, int(a * 0.9)))
        d.polygon(jitter_poly(c, c, r * 0.72, r * 0.68, 9, 920 + f, 0.16), fill=_p(7, a))
        # 四向短芒（只 4 根，不长）
        for i in range(4):
            ang = i * math.pi / 2 + 0.15
            r0, r1 = r * 1.5, r * 2.2
            tapered_stroke(d, c + math.cos(ang) * r0, c + math.sin(ang) * r0,
                           c + math.cos(ang) * r1, c + math.sin(ang) * r1,
                           1.8, 0.5, _p(6, int(a * 0.8)), 930 + i + f, seg=2, wob=0.15)
        frames.append(quantize_frame(im, PAL))
    return frames


BOOKS = (
    ('flame_tongue', flame_tongue_frames),
    ('ember_grain', ember_grain_frames),
    ('smoke_puff', smoke_puff_frames),
    ('arc_band', arc_band_frames),
    ('streak_thrust', streak_thrust_frames),
    ('shock_ring', shock_ring_frames),
    ('scorch_patch', scorch_patch_frames),
    ('white_core', white_core_frames),
)


def main(argv):
    global PAL
    out_dir = None
    preview = '/tmp/fire_atlas.png'
    only = None
    i = 1
    while i < len(argv):
        a = argv[i]
        if a == '--palette':
            PAL = [c.strip() for c in argv[i + 1].split(',')]
            i += 2
        elif a == '--out':
            out_dir = argv[i + 1]; i += 2
        elif a == '--preview':
            preview = argv[i + 1]; i += 2
        elif a == '--only':
            only = set(argv[i + 1].split(',')); i += 2
        else:
            i += 1
    if len(PAL) != 8:
        raise SystemExit('palette 必须是 8 阶')
    repo = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
    out_dir = out_dir or os.path.join(repo, 'GameResources/fx/ytbook')

    books = {}
    total = 0
    for name, fn in BOOKS:
        if only and name not in only:
            continue
        frames = fn()
        baked = to_index_frames(frames, PAL)
        sz = base.write_pxb(os.path.join(out_dir, name + '.pxb'), baked)
        books[name] = frames
        total += sz
        print('%-14s %2d frames %-11s %6.1f KB' % (name, len(frames), str(frames[0].size), sz / 1024.0))
    print('atlas total %.1f KB (%d books)' % (total / 1024.0, len(books)))

    pad = 8
    rows = list(books.items())
    maxw = max(sum(f.width + pad for f in fr) + pad for _, fr in rows)
    sheet_h = sum(fr[0].height + pad for _, fr in rows) + pad
    sheet = Image.new('RGBA', (maxw, sheet_h), (16, 14, 13, 255))
    y = pad
    for name, fr in rows:
        x = pad
        for im in fr:
            sheet.alpha_composite(im, (x, y))
            x += im.width + pad
        y += fr[0].height + pad
    os.makedirs(os.path.dirname(os.path.abspath(preview)) or '.', exist_ok=True)
    sheet.save(preview)
    print('preview -> %s' % preview)
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv))
