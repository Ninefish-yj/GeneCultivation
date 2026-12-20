#!/usr/bin/env python3
"""⑦ 一斩成龙 —— 运动分解表（motion-first breakdown sheet）生成器。

读取 m07_dragon_slash.py 的 PHASES / THETA / FRAME_NOTES / TIMELINE 与 frames_07/f*.png，
合成一张 1920 宽的分解表：
  01 动作设计：火柴人姿态示意（只在本图表出现，不进 GIF 帧）+ 发力链 + 速度曲线
  02 关键帧节拍图（12 张）+ 39 帧逐帧节拍表（相位/剑角/Δθ/轮廓类别/Smear）
  03 分层 Gantt：12 个图层各自的出生 → 滞后 → 消失帧区间
  04 五阶段节拍总表
"""
import math
import os
import re
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import m07_dragon_slash as m07

# ----------------------------------------------------------------------------
# palette / fonts
# ----------------------------------------------------------------------------
W = 1920
BG = (22, 17, 15)
PANEL = (31, 24, 21)
PANEL2 = (41, 31, 26)
GRID = (72, 52, 42)
GRID_SOFT = (52, 38, 31)
TXT = (244, 232, 214)
SUB = (180, 154, 136)
DIM = (130, 108, 94)
ORANGE = (232, 80, 26)
MID = (245, 122, 30)
LIGHT = (255, 194, 74)
LIGHT2 = (255, 217, 138)
HOT = (255, 247, 218)
DARK2 = (199, 56, 18)
DEEP = (86, 20, 10)
CREAM = (238, 224, 204)

FONT_DIR = '/usr/share/fonts/opentype/noto'
_FONTS = {}


def font(size, weight='Regular'):
    key = (size, weight)
    if key not in _FONTS:
        _FONTS[key] = ImageFont.truetype(os.path.join(FONT_DIR, 'NotoSansCJK-%s.ttc' % weight), size)
    return _FONTS[key]


def text_w(draw, s, fnt):
    return draw.textlength(s, font=fnt)


_TOKEN_RE = re.compile(r'[A-Za-z0-9°%+\-−–./≈~×]+|[\s\S]')


def wrap(draw, text, fnt, maxw):
    """char wrap that never splits ascii/number/unit tokens (f36–38, +46°/帧, ≈90px ...)."""
    lines = []
    for para in text.split('\n'):
        cur = ''
        for tok in _TOKEN_RE.findall(para):
            if text_w(draw, cur + tok, fnt) > maxw and cur.strip():
                lines.append(cur.rstrip())
                cur = tok.lstrip()
            else:
                cur += tok
        lines.append(cur.rstrip())
    return lines


def draw_wrapped(draw, x, y, text, fnt, maxw, fill, lh=None):
    lh = lh or int(fnt.size * 1.45)
    for i, ln in enumerate(wrap(draw, text, fnt, maxw)):
        draw.text((x, y + i * lh), ln, font=fnt, fill=fill)
    return y + len(wrap(draw, text, fnt, maxw)) * lh


def nice(v):
    """signed integer with unicode minus-free ascii sign for compact chart labels"""
    return ('+' if v > 0 else '') + str(int(round(v)))


# ----------------------------------------------------------------------------
# section 01: stick-figure motion design (stickman only lives on this sheet)
# ----------------------------------------------------------------------------
def _s(cx, gy, p, s=0.88):
    return (cx + p[0] * s, gy + p[1] * s)


def _limb(dr, cx, gy, pts, color, width=7):
    q = [_s(cx, gy, p) for p in pts]
    dr.line(q, fill=color, width=width, joint='curve')
    for x, y in q:
        dr.ellipse([x - width * 0.5, y - width * 0.5, x + width * 0.5, y + width * 0.5], fill=color)


def _arrow_head(dr, tip, direction, size, color):
    dx, dy = direction
    dl = math.hypot(dx, dy) + 1e-9
    ux, uy = dx / dl, dy / dl
    px, py = -uy, ux
    a = (tip[0] - ux * size + px * size * 0.5, tip[1] - uy * size + py * size * 0.5)
    b = (tip[0] - ux * size - px * size * 0.5, tip[1] - uy * size - py * size * 0.5)
    dr.polygon([tip, a, b], fill=color)


def _arc_poly(cx, cy, r, a0, a1, n=40):
    ang = np.radians(np.linspace(a0, a1, n))
    return [(cx + r * math.cos(a), cy + r * math.sin(a)) for a in ang]


def draw_stick_pose(dr, cx, gy, key):
    """Schematic stickman + sword for each beat; coordinates unscaled y-down around feet."""
    # ground tick
    dr.line([(cx - 78, gy), (cx + 78, gy)], fill=(92, 68, 54), width=2)
    if key == 'charge':
        # low crouch, sword pulled back-high-left, fire knot at tip
        feet = [(-36, 0), (32, 0)]
        legs = [(-8, -52), (-30, -28), feet[0]]
        legs2 = [(-8, -52), (18, -30), feet[1]]
        hip, neck, shoulder = (-6, -52), (8, -92), (10, -90)
        head = (14, -112)
        arm = [shoulder, (-8, -110), (-18, -122)]
        sword_dir = (math.cos(math.radians(-160)), math.sin(math.radians(-160)))
        blade = 66
        hand = arm[-1]
        tip = (hand[0] + sword_dir[0] * blade, hand[1] + sword_dir[1] * blade)
        for seg in (legs, legs2):
            _limb(dr, cx, gy, seg, CREAM, 7)
        _limb(dr, cx, gy, [hip, neck], CREAM, 8)
        _limb(dr, cx, gy, arm, CREAM, 7)
        hx, hy = _s(cx, gy, head)
        r = 13
        dr.ellipse([hx - r, hy - r, hx + r, hy + r], fill=PANEL, outline=CREAM, width=6)
        h0, t0 = _s(cx, gy, hand), _s(cx, gy, tip)
        dr.line([h0, t0], fill=LIGHT, width=7)
        dr.line([h0, (h0[0] * 0.72 + t0[0] * 0.28, h0[1] * 0.72 + t0[1] * 0.28)], fill=HOT, width=3)
        # compressed fire knot at blade tip
        kr = 11
        dr.ellipse([t0[0] - kr, t0[1] - kr, t0[0] + kr, t0[1] + kr], fill=ORANGE)
        dr.ellipse([t0[0] - kr * 0.62, t0[1] - kr * 0.62, t0[0] + kr * 0.62, t0[1] + kr * 0.62], fill=LIGHT)
        dr.ellipse([t0[0] - kr * 0.28, t0[1] - kr * 0.28, t0[0] + kr * 0.28, t0[1] + kr * 0.28], fill=HOT)
        for rr, a0 in ((20, 150), (27, 215)):
            dr.line(_arc_poly(t0[0], t0[1], rr, a0, a0 + 55), fill=MID, width=2)
    elif key == 'swing':
        # rising out of crouch, blade overhead sweeping forward (f14: theta -20), smear arcs
        legs = [(-4, -64), (-28, -34), (-32, 0)]
        legs2 = [(-4, -64), (18, -38), (36, 0)]
        hip, neck, shoulder = (0, -64), (12, -106), (12, -104)
        head = (20, -124)
        arm = [shoulder, (24, -130), (36, -136)]
        sword_dir = (math.cos(math.radians(-20)), math.sin(math.radians(-20)))
        blade = 58
        hand = arm[-1]
        tip = (hand[0] + sword_dir[0] * blade, hand[1] + sword_dir[1] * blade)
        # smear arcs behind the blade (motion path from back-high to front)
        sx, sy = _s(cx, gy, shoulder)
        for rr, a0, a1, wd, col in ((80, -172, -32, 4, MID), (90, -160, -40, 3, ORANGE), (99, -150, -48, 2, (255, 226, 170))):
            pts = _arc_poly(sx, sy, rr, a0, a1, 44)
            dr.line(pts, fill=col, width=wd)
        end = _arc_poly(sx, sy, 80, -44, -32, 6)[-1]
        _arrow_head(dr, end, (end[0] - sx, end[1] - sy), 11, MID)
        for seg in (legs, legs2):
            _limb(dr, cx, gy, seg, CREAM, 7)
        _limb(dr, cx, gy, [hip, neck], CREAM, 8)
        _limb(dr, cx, gy, arm, CREAM, 7)
        hx, hy = _s(cx, gy, head)
        dr.ellipse([hx - 13, hy - 13, hx + 13, hy + 13], fill=PANEL, outline=CREAM, width=6)
        h0, t0 = _s(cx, gy, hand), _s(cx, gy, tip)
        dr.line([h0, t0], fill=LIGHT, width=7)
        dr.line([h0, (h0[0] * 0.72 + t0[0] * 0.28, h0[1] * 0.72 + t0[1] * 0.28)], fill=HOT, width=3)
        dr.ellipse([t0[0] - 6, t0[1] - 6, t0[0] + 6, t0[1] + 6], fill=ORANGE)
    elif key == 'impact':
        # deep forward lunge, sword stopped at +28 down-right, burst at tip
        legs = [(-44, 0), (-36, -30), (-6, -58)]
        legs2 = [(48, 0), (34, -36), (-6, -58)]
        hip, neck, shoulder = (-4, -60), (20, -96), (20, -94)
        head = (28, -114)
        arm = [shoulder, (44, -92), (60, -82)]
        sword_dir = (math.cos(math.radians(28)), math.sin(math.radians(28)))
        blade = 54
        hand = arm[-1]
        tip = (hand[0] + sword_dir[0] * blade, hand[1] + sword_dir[1] * blade)
        for seg in (legs, legs2):
            _limb(dr, cx, gy, seg, CREAM, 7)
        _limb(dr, cx, gy, [hip, neck], CREAM, 8)
        _limb(dr, cx, gy, arm, CREAM, 7)
        hx, hy = _s(cx, gy, head)
        dr.ellipse([hx - 13, hy - 13, hx + 13, hy + 13], fill=PANEL, outline=CREAM, width=6)
        h0, t0 = _s(cx, gy, hand), _s(cx, gy, tip)
        dr.line([h0, t0], fill=LIGHT, width=7)
        dr.line([h0, (h0[0] * 0.7 + t0[0] * 0.3, h0[1] * 0.7 + t0[1] * 0.3)], fill=HOT, width=3)
        # radial burst star
        lens = [20, 26, 16, 28, 18, 24, 14, 26, 16, 22, 13, 24]
        angs = [-18, 4, 20, 44, 62, 86, 108, 132, 152, 190, 215, 250]
        pts = []
        for i, a in enumerate(angs):
            aa = math.radians(a + 8)
            pts.append((t0[0] + math.cos(aa) * lens[i] * 0.42, t0[1] + math.sin(aa) * lens[i] * 0.42))
            a2 = math.radians(a + 15)
            pts.append((t0[0] + math.cos(a2) * lens[i], t0[1] + math.sin(a2) * lens[i]))
        dr.polygon(pts, fill=ORANGE)
        dr.polygon([(t0[0] + (x - t0[0]) * 0.58, t0[1] + (y - t0[1]) * 0.58) for x, y in pts], fill=LIGHT)
        dr.ellipse([t0[0] - 6, t0[1] - 6, t0[0] + 6, t0[1] + 6], fill=HOT)
        # stop mark: short vertical tick at tip showing the 1-frame halt
        dr.line([(t0[0], t0[1] - 34), (t0[0], t0[1] - 22)], fill=HOT, width=3)
    elif key == 'follow':
        # follow-through: carried further forward, sword low, embers thrown off tail side
        legs = [(-36, 0), (-32, -30), (6, -58)]
        legs2 = [(52, 0), (36, -34), (6, -58)]
        hip, neck, shoulder = (8, -60), (30, -92), (28, -90)
        head = (38, -108)
        arm = [shoulder, (54, -86), (70, -78)]
        sword_dir = (math.cos(math.radians(38)), math.sin(math.radians(38)))
        blade = 52
        hand = arm[-1]
        tip = (hand[0] + sword_dir[0] * blade, hand[1] + sword_dir[1] * blade)
        for seg in (legs, legs2):
            _limb(dr, cx, gy, seg, CREAM, 7)
        _limb(dr, cx, gy, [hip, neck], CREAM, 8)
        _limb(dr, cx, gy, arm, CREAM, 7)
        hx, hy = _s(cx, gy, head)
        dr.ellipse([hx - 13, hy - 13, hx + 13, hy + 13], fill=PANEL, outline=CREAM, width=6)
        h0, t0 = _s(cx, gy, hand), _s(cx, gy, tip)
        dr.line([h0, t0], fill=LIGHT, width=7)
        # thin fading trail behind sword + thrown ember flecks behind body
        for dx, dy, ln, wd in ((-18, -58, 26, 4), (-30, -40, 22, 3), (-14, -76, 18, 2)):
            bx, by = _s(cx, gy, (dx, dy))
            dr.line([(bx, by), (bx - ln, by + 7)], fill=MID, width=wd)
        for dx, dy, sz in ((-72, -84, 5), (-62, -108, 4), (-86, -52, 4), (-48, -118, 3)):
            bx, by = _s(cx, gy, (dx, dy))
            dr.ellipse([bx - sz, by - sz, bx + sz, by + sz], fill=ORANGE if sz > 3 else LIGHT)
        dr.ellipse([t0[0] - 5, t0[1] - 5, t0[0] + 5, t0[1] + 5], fill=ORANGE)
    else:  # settle
        # recovery stance, sword lowered, ember core on the ground
        legs = [(-2, -62), (-24, -32), (-26, 0)]
        legs2 = [(-2, -62), (18, -34), (26, 0)]
        hip, neck, shoulder = (-2, -62), (8, -104), (8, -102)
        head = (12, -120)
        arm = [shoulder, (18, -86), (26, -72)]
        sword_dir = (math.cos(math.radians(48)), math.sin(math.radians(48)))
        blade = 58
        hand = arm[-1]
        tip = (hand[0] + sword_dir[0] * blade, hand[1] + sword_dir[1] * blade)
        for seg in (legs, legs2):
            _limb(dr, cx, gy, seg, CREAM, 7)
        _limb(dr, cx, gy, [hip, neck], CREAM, 8)
        _limb(dr, cx, gy, arm, CREAM, 7)
        hx, hy = _s(cx, gy, head)
        dr.ellipse([hx - 13, hy - 13, hx + 13, hy + 13], fill=PANEL, outline=CREAM, width=6)
        h0, t0 = _s(cx, gy, hand), _s(cx, gy, tip)
        dr.line([h0, t0], fill=LIGHT, width=7)
        # ember bed + white-hot core + rising droplet
        ex, ey = _s(cx, gy, (78, -3))
        dr.ellipse([ex - 39, ey - 9, ex + 39, ey + 9], fill=DEEP)
        dr.ellipse([ex - 30, ey - 7, ex + 30, ey + 7], fill=ORANGE)
        dr.ellipse([ex - 18, ey - 5, ex + 18, ey + 5], fill=LIGHT)
        dr.ellipse([ex - 9, ey - 3, ex + 9, ey + 3], fill=HOT)
        dr.ellipse([ex + 14, ey - 30, ex + 20, ey - 24], fill=LIGHT2)
        dr.ellipse([ex - 26, ey - 34, ex - 22, ey - 30], fill=MID)


STICK_POSES = [
    ('charge', '① 预备/蓄势', 'f0–9 ｜ θ −148°→−170°\n每帧 −1°~−4°（慢压）', '低架沉肩、举剑后拉；火被压成剑尖小火结'),
    ('swing', '② 发力/挥斩', 'f10–15 ｜ θ −162°→+16°\n峰值 +46°/帧（f14）', '蹬地拧腰、过顶回环；剑尖扫出弧带 + smear'),
    ('impact', '③ 骤停/命中', 'f16 ｜ θ +28° ｜ 1 帧骤停\nf17 回弹 −2°（1 帧）', '深弓步前压；火惯性脱刃炸成放射爆团'),
    ('follow', '④ 缓冲/余势', 'f25–31 ｜ θ +24°→+42°\n3~4°/帧', '龙身借余势前冲；尾焰甩落碎火、轮廓蚀散'),
    ('settle', '⑤ 收势/余散', 'f32–38 ｜ θ +44°→+50°\n1~2°/帧', '躯干断成余烬块；白热核心最后停留'),
]


def section_motion(dr, y0):
    """returns bottom y"""
    f_title = font(30, 'Bold')
    dr.text((48, y0), '01  动作设计 · 发力链与帧间距', font=f_title, fill=TXT)
    dr.text((476, y0 + 7), '脚蹬地 → 腰拧转 → 肩带臂 → 压腕甩剑 → 剑刃过顶回环（肩为轴 R=112px）→ 火沿剑尖切线甩出并滞后脱体',
            font=font(19), fill=LIGHT)
    top = y0 + 48
    ph = 452
    # left stick panel
    lx0, lx1 = 48, 1126
    dr.rounded_rectangle([lx0, top, lx1, top + ph], 14, fill=PANEL, outline=GRID_SOFT, width=2)
    cell_w = (lx1 - lx0) / 5.0
    gy = top + 306
    for i, (key, name, beat, desc) in enumerate(STICK_POSES):
        cx = lx0 + (i + 0.5) * cell_w
        if i > 0:
            dr.line([(lx0 + i * cell_w, top + 16), (lx0 + i * cell_w, top + ph - 16)], fill=GRID_SOFT, width=1)
        draw_stick_pose(dr, cx, gy, key)
        dr.text((lx0 + i * cell_w + 14, top + 312), name, font=font(20, 'Bold'), fill=LIGHT)
        f_b = font(13, 'Medium')
        blines = wrap(dr, beat, f_b, cell_w - 26)
        for j, ln in enumerate(blines[:2]):
            dr.text((lx0 + i * cell_w + 14, top + 342 + j * 18), ln, font=f_b, fill=HOT)
        f_d = font(13)
        lines = wrap(dr, desc, f_d, cell_w - 26)
        for j, ln in enumerate(lines[:2]):
            dr.text((lx0 + i * cell_w + 14, top + 382 + j * 18), ln, font=f_d, fill=SUB)
    # right speed chart
    rx0, rx1 = 1150, 1872
    dr.rounded_rectangle([rx0, top, rx1, top + ph], 14, fill=PANEL, outline=GRID_SOFT, width=2)
    dr.text((rx0 + 18, top + 12), '速度曲线 / time chart ｜ 每帧剑刃角变化 Δθ（度/帧）', font=font(19, 'Bold'), fill=TXT)
    deltas = [0.0] + [m07.THETA[f] - m07.THETA[f - 1] for f in range(1, m07.N)]
    px0, px1 = rx0 + 52, rx1 - 20
    py_top = top + 74
    y_zero = top + 300
    scale = 3.70
    bars_n = m07.N  # f0..f38: delta arriving at frame f (how much the blade moved during frame f)
    pitch = (px1 - px0) / bars_n
    # grid
    for v in (10, 20, 30, 40, 50):
        yy = y_zero - v * scale
        dr.line([(px0, yy), (px1, yy)], fill=GRID_SOFT, width=1)
        dr.text((rx0 + 14, yy - 9), '%d°' % v, font=font(12), fill=DIM)
    dr.line([(px0, y_zero), (px1, y_zero)], fill=GRID, width=2)
    dr.text((rx0 + 14, y_zero - 9), '0°', font=font(12), fill=DIM)
    # bars
    for f in range(bars_n):
        v = deltas[f]
        x = px0 + f * pitch
        bw = pitch * 0.62
        if v >= 0:
            y1 = min(y_zero - 1.2, y_zero - v * scale)
            col = LIGHT if 10 <= f <= 15 else (HOT if f == 16 else (MID if 25 <= f <= 31 else (150, 62, 36)))
            dr.rounded_rectangle([x + (pitch - bw) / 2, y1, x + (pitch + bw) / 2, y_zero - 1], 2.5, fill=col)
            if 10 <= f <= 15:
                lab = str(int(round(v)))
                lf = font(13, 'Bold')
                tw = text_w(dr, lab, lf)
                ly = y1 - 40 if (f % 2 == 0) else y1 - 17
                dr.text((x + (pitch - tw) / 2, ly), lab, font=lf, fill=HOT)
        else:
            y1 = max(y_zero + 1.2, y_zero + (-v) * scale)
            dr.rounded_rectangle([x + (pitch - bw) / 2, y_zero + 1, x + (pitch + bw) / 2, y1], 2.5, fill=(128, 52, 36))
            if f == 17:
                dr.text((x + pitch * 0.5 + 5, y_zero + 10), '−2°', font=font(12, 'Bold'), fill=LIGHT)
    # phase labels above chart
    phases_x = [(0, 9, '预备', (150, 62, 36)), (10, 15, '发力', LIGHT), (16, 24, '命中·成形', HOT),
                (25, 31, '缓冲', MID), (32, 38, '余散', (150, 88, 62))]
    for a, b, nm, col in phases_x:
        xa = px0 + a * pitch
        xb = px0 + min(b + 1, bars_n) * pitch
        dr.text(((xa + xb) / 2 - text_w(dr, nm, font(15, 'Bold')) / 2, py_top - 4), nm, font=font(15, 'Bold'), fill=col)
        if a > 0:
            dr.line([(xa, y_zero - 170), (xa, y_zero + 14)], fill=GRID, width=1)
    # x ticks
    for f in range(0, bars_n, 1):
        x = px0 + (f + 0.5) * pitch
        h = 8 if f % 5 == 0 else 4
        dr.line([(x, y_zero + 3), (x, y_zero + 3 + h)], fill=SUB if f % 5 == 0 else DIM, width=1)
        if f % 5 == 0 or f == 38:
            lab = 'f%d' % f
            lx = x - text_w(dr, lab, font(12)) / 2
            if f == 38:
                lx = px1 - text_w(dr, lab, font(12))
            dr.text((lx, y_zero + 14), lab, font=font(12), fill=SUB)
    ann = 'f16 骤停：Δ +12° 打在点上（1 帧）→ f17 回弹 −2°'
    dr.text((px0 + 17.5 * pitch, y_zero + 36), ann, font=font(12, 'Medium'), fill=LIGHT2)
    # notes
    note = ('帧间距 spacing：f0–9 慢压蓄势（每帧 −1°~−4° 微动，火结两帧一轮收放）→ f10–15 加速（Δθ +8 → +22 → +32 → +42 → +46 → +36°/帧，'
            '峰值 f14 剑尖一步跨 ≈90px，同帧叠 3 条错位残影弧）→ f16 骤停（1 帧、+12°）→ f17 回弹 −2°（1 帧）→ f18–24 hold（≈1°/帧，'
            '每 2 帧换一轮龙形 = 3 轮呼吸/翻身）→ f25–31 缓冲（3~4°/帧）→ f32–38 收势（1~2°/帧）。快处 1 帧跨大位移，慢处多帧过渡，骤停 1 帧打在点上。')
    draw_wrapped(dr, rx0 + 18, top + 352, note, font(13), rx1 - rx0 - 36, SUB, lh=20)
    return top + ph


# ----------------------------------------------------------------------------
# section 02: keyframe beat cards + 39-frame strip
# ----------------------------------------------------------------------------
TAG_BY_FRAME = {}
for f in range(0, 10):
    TAG_BY_FRAME[f] = '压缩火结 + 吸附弧'
for f in range(10, 16):
    TAG_BY_FRAME[f] = '扫掠弧带 + 齿舌'
TAG_BY_FRAME[10] = '起挥焰舌'
TAG_BY_FRAME[11] = '弧带渐长'
TAG_BY_FRAME[12] = '弧带 + 尾分叉'
TAG_BY_FRAME[13] = 'SMear×2 错位弧'
TAG_BY_FRAME[14] = 'SMear×3 + 速度线'
TAG_BY_FRAME[15] = '出刃拉尖'
TAG_BY_FRAME[16] = '放射爆刺 + 冲击波'
TAG_BY_FRAME[17] = '拉长龙胎（无亮部）'
TAG_BY_FRAME[18] = '开颚龙胎 + 亮部涌入'
for f in range(19, 25):
    TAG_BY_FRAME[f] = 'S 形火龙 · 换形 ' + ('A' if f in (21,) else 'B' if f == 22 else 'C' if f == 23 else '收' if f == 24 else '') if f >= 21 else 'S 形火龙 · 生长'
TAG_BY_FRAME[19] = 'S 火龙生长（外焰先全）'
TAG_BY_FRAME[20] = '亮部/亮芯跟到尾部'
TAG_BY_FRAME[21] = '换形 A · 尾卷/半开颚'
TAG_BY_FRAME[22] = '换形 B · 压颚/背峰压'
TAG_BY_FRAME[23] = '换形 C · 前探/卷外甩'
TAG_BY_FRAME[24] = '换形收 · 蓄势前冲'
for f in range(25, 32):
    TAG_BY_FRAME[f] = '前冲 S 龙 · 尾端蚀散'
TAG_BY_FRAME[25] = '前冲拉长'
TAG_BY_FRAME[27] = '尾卷甩落碎火'
TAG_BY_FRAME[29] = '外轮廓尾蚀 · 亮部完整'
TAG_BY_FRAME[31] = '躯干中后段断开'
for f in range(32, 36):
    TAG_BY_FRAME[f] = '断成火块'
TAG_BY_FRAME[33] = '只剩胸/头段'
TAG_BY_FRAME[35] = '头段碎成 2~3 余烬'
for f in range(36, 39):
    TAG_BY_FRAME[f] = '余烬床 + 白热核 + 火星'
HERO = [0, 9, 12, 14, 15, 16, 18, 21, 25, 29, 33, 38]


def load_frames():
    return [Image.open(os.path.join(HERE, 'frames_07', 'f%03d.png' % f)).convert('RGB') for f in range(m07.N)]


def section_beats(dr, y0, frames):
    dr.text((48, y0), '02  关键帧节拍图 · 挥剑相位 / 火焰形状 / Smear / 分层事件', font=font(30, 'Bold'), fill=TXT)
    dr.text((48, y0 + 42), '（火柴人只出现在 01 的示意里辅助脑补姿态；GIF 帧只画火焰与运动结果。橙框 = 关键节拍帧。Δθ 为该帧到帧的剑角变化）', font=font(16), fill=SUB)
    top = y0 + 78
    # ---- hero cards: 6 x 2
    cols, gap = 6, 14
    cw = int((W - 96 - gap * (cols - 1)) / cols)
    ch_img = int(round(cw * 9 / 16))
    card_h = ch_img + 92
    x0 = 48
    deltas = [0.0] + [m07.THETA[f] - m07.THETA[f - 1] for f in range(1, m07.N)]
    for i, f in enumerate(HERO):
        r, c = divmod(i, cols)
        cx = x0 + c * (cw + gap)
        cy = top + r * (card_h + 14)
        beat = '骤停' if f == 16 else '回弹' if f == 17 else ''
        dr.rounded_rectangle([cx, cy, cx + cw, cy + card_h], 12, fill=PANEL, outline=ORANGE if f in (14, 16) else GRID_SOFT,
                             width=2 if f in (14, 16) else 1)
        th = frames[f].resize((cw - 4, ch_img - 2), Image.LANCZOS)
        dr._image.paste(th, (cx + 2, cy + 2))
        # header row
        hy = cy + ch_img + 4
        dr.text((cx + 8, hy), 'f%02d' % f, font=font(21, 'Bold'), fill=HOT)
        ph = m07.phase_of(f)
        if f == 16:
            meta = 'θ+28° 骤停｜入刃 +12°→回弹 −2°'
        elif f == 17:
            meta = 'θ+26° 回弹 −2°｜龙胎拉长'
        else:
            meta = 'θ %+d°  Δ %s°/f  %s' % (int(round(m07.THETA[f])), ('+' if deltas[f] > 0 else '') + str(int(round(deltas[f]))), ph)
        dr.text((cx + 58, hy + 3), meta, font=font(13, 'Medium'), fill=LIGHT)
        # notes
        label, note = m07.FRAME_NOTES[f]
        dr.text((cx + 8, hy + 28), label + ' · ' + TAG_BY_FRAME[f], font=font(13, 'Bold'), fill=MID)
        draw_wrapped(dr, cx + 8, hy + 46, note, font(12), cw - 16, SUB, lh=16)
    y_after_hero = top + 2 * (card_h + 14) + 4
    # ---- 39 frame strip
    dr.text((48, y_after_hero + 4), '逐帧节拍表 · 39 帧全览', font=font(22, 'Bold'), fill=TXT)
    dr.text((340, y_after_hero + 9), '每格 = 1 帧：相位 ｜ 剑角 θ ｜ Δθ ｜ 轮廓类别 / Smear（橙框 = 关键节拍）',
            font=font(15), fill=SUB)
    gtop = y_after_hero + 40
    scols, sgap = 10, 10
    scw = int((W - 96 - sgap * (scols - 1)) / scols)
    sh = int(round(scw * 9 / 16))
    sh_caption = 52
    cell_h = sh + sh_caption
    phase_short = {'预备/蓄势': '预备', '发力/挥斩': '发力', '命中/成形': '命中·成形', '缓冲/余势': '缓冲', '余散': '余散'}
    key_set = set(HERO)
    for f in range(m07.N):
        r, c = divmod(f, scols)
        cx = 48 + c * (scw + sgap)
        cy = gtop + r * (cell_h + 10)
        dr.rounded_rectangle([cx, cy, cx + scw, cy + cell_h], 8, fill=PANEL,
                             outline=ORANGE if f in key_set else GRID_SOFT, width=2 if f in key_set else 1)
        th = frames[f].resize((scw - 4, sh - 2), Image.LANCZOS)
        dr._image.paste(th, (cx + 2, cy + 2))
        ph = phase_short.get(m07.phase_of(f), m07.phase_of(f))
        dr.text((cx + 6, cy + sh + 1), 'f%02d · %s' % (f, ph), font=font(13, 'Bold'), fill=HOT if f in key_set else TXT)
        dval = ('+' if deltas[f] > 0 else '') + str(int(round(deltas[f])))
        dr.text((cx + 6, cy + sh + 19), 'θ%+d°  Δ%s' % (int(round(m07.THETA[f])), dval), font=font(11), fill=SUB)
        dr.text((cx + 6, cy + sh + 35), TAG_BY_FRAME[f][:16], font=font(11, 'Medium'), fill=LIGHT)
    rows = int(math.ceil(m07.N / scols))
    return gtop + rows * (cell_h + 10)


# ----------------------------------------------------------------------------
# section 03: layered Gantt
# ----------------------------------------------------------------------------
def section_gantt(dr, y0):
    dr.text((48, y0), '03  分层动画 · 各自相位 Gantt（同一列 = 同一帧；同一行 = 同一图层）', font=font(30, 'Bold'), fill=TXT)
    top = y0 + 50
    lx0, lx1 = 48, 1872
    label_w = 320
    gx0 = lx0 + label_w
    gx1 = lx1 - 16
    n = m07.N
    colw = (gx1 - gx0) / n
    head_h = 38
    row_h = 36
    ph = head_h + row_h * len(m07.TIMELINE) + 22
    dr.rounded_rectangle([lx0, top, lx1, top + ph], 14, fill=PANEL, outline=GRID_SOFT, width=2)
    # phase header
    phases = [(0, 9, '预备/蓄势 · 10帧', (150, 62, 36)), (10, 15, '发力/挥斩 · 6帧', LIGHT),
              (16, 24, '命中/成形 · 9帧', HOT), (25, 31, '缓冲/余势 · 7帧', MID), (32, 38, '余散 · 7帧', (150, 88, 62))]
    for a, b, nm, col in phases:
        xa = gx0 + a * colw
        xb = gx0 + (b + 1) * colw
        dr.rectangle([xa + 1, top + 8, xb - 2, top + head_h - 6], fill=(46, 34, 28))
        tw = text_w(dr, nm, font(15, 'Bold'))
        dr.text(((xa + xb) / 2 - tw / 2, top + 11), nm, font=font(15, 'Bold'), fill=col)
    # vertical guides at phase boundaries + milestones
    for a, b, nm, col in phases[1:]:
        xa = gx0 + a * colw
        dr.line([(xa, top + head_h - 4), (xa, top + ph - 22)], fill=GRID, width=1)
    ms = [(16, 'f16 骤停'), (18, 'f18 亮部'), (20, 'f20 亮芯'), (21, 'f21 压边'), (27, 'f27 蚀散'), (32, 'f32 断块')]
    for f, lab in ms:
        x = gx0 + (f + 0.5) * colw
        dr.line([(x, top + head_h - 4), (x, top + ph - 22)], fill=(132, 92, 62) if f in (16, 21) else GRID_SOFT, width=2 if f in (16, 21) else 1)
    # rows
    for ri, (name, col, spans) in enumerate(m07.TIMELINE):
        ry = top + head_h + ri * row_h
        if ri % 2 == 0:
            dr.rectangle([lx0 + 6, ry, lx1 - 6, ry + row_h], fill=(27, 21, 18))
        dr.rounded_rectangle([lx0 + 16, ry + 7, lx0 + 28, ry + row_h - 7], 3, fill=col)
        dr.text((lx0 + 38, ry + 7), name, font=font(15, 'Medium'), fill=TXT)
        dr.line([(gx0, ry), (gx1, ry)], fill=GRID_SOFT, width=1)
        dr.line([(gx0, ry + row_h), (gx1, ry + row_h)], fill=GRID_SOFT, width=1)
        for a, b, lab in spans:
            xa = gx0 + a * colw + 1.5
            xb = gx0 + (b + 1) * colw - 1.5
            bar_col = col
            # keep dark maroon readable on dark bg: lighten deep only for the bar chip
            if col == DEEP:
                bar_col = (128, 34, 18)
            dr.rounded_rectangle([xa, ry + 8, xb, ry + row_h - 8], 6, fill=bar_col)
            lf = font(12, 'Medium')
            lw = text_w(dr, lab, lf)
            bright_bar = sum(bar_col) > 430
            tcol = (31, 20, 15) if bright_bar else (255, 238, 218)
            if xb - xa > lw + 8:
                dr.text((xa + 6, ry + 9), lab, font=lf, fill=tcol)
            elif xb - xa > 30:
                short = lab[:max(1, int((xb - xa - 6) / 13))]
                dr.text((xa + 4, ry + 9), short, font=lf, fill=tcol)
    # milestone diamonds on the header/body seam
    for f, lab in ms:
        x = gx0 + (f + 0.5) * colw
        yy = top + head_h - 1
        col_d = HOT if f in (16, 21) else LIGHT
        dr.polygon([(x, yy - 5), (x + 5, yy), (x, yy + 5), (x - 5, yy)], fill=col_d)
    # x axis
    ay = top + head_h + row_h * len(m07.TIMELINE) + 3
    for f in range(n):
        x = gx0 + (f + 0.5) * colw
        if f % 2 == 0 or f == n - 1:
            lab = 'f%d' % f
            dr.text((x - text_w(dr, lab, font(12)) / 2, ay), lab, font=font(12), fill=SUB if f % 5 == 0 else DIM)
    # legend on header left
    dr.text((lx0 + 18, top + 11), '图层＼帧', font=font(15, 'Bold'), fill=SUB)
    yb = top + ph + 12
    read1 = ('读法 · 命中瞬间（f16）：外焰先炸成放射爆团 → 龙胎外轮廓 f17–18 → 亮部二分 f18 涌入（晚外焰 2 帧）→ 亮芯 f19–20（晚 3~4 帧）→ 最深压边 f21 压满（晚 5 帧）；'
             '每 2 帧换一轮姿态（f21/23/25 三轮呼吸翻身）。')
    read2 = ('读法 · 收势（f27–38）：外轮廓先从尾端蚀散 → 暗部二层 f31 起回收 → 亮部 f31→f33 熄灭 → 亮芯 f33→f35 → 白热核心 f36–38 最后熄灭；碎火片/火星/地面余热弧滞后滞留到末帧。')
    dr.text((48, yb), read1, font=font(15), fill=SUB)
    dr.text((48, yb + 24), read2, font=font(15), fill=SUB)
    return yb + 46


# ----------------------------------------------------------------------------
# section 04: five-phase beat table
# ----------------------------------------------------------------------------
BEAT_ROWS = [
    ('预备/蓄势', 'f0–9', '10', '−148° → −170°', '每帧 −1° ~ −4°（慢压）',
     '压缩小火结 + 向心吸附弧 + 火星吸向剑尖；f8–9 结体两帧一轮收放后压到最紧',
     'f0 火结 25px → f8 46px → f9 压回 34px 最亮'),
    ('发力/挥斩', 'f10–15', '6', '−162° → +16°', '+8 / +22 / +32 / +42 / +46 / +36°/帧',
     '细长弧带沿剑尖轨迹扫出；尾端滞后并甩落碎火；f13–15 每帧叠 2~3 条错位残影弧 + 速度线',
     'f14 峰值 +46°/帧 ≈ 90px/帧；弧带尾角滞后 118°'),
    ('命中/成形', 'f16–24', '9', '+28° → +20°（hold）', 'f16 骤停 +12° → f17 回弹 −2° → ≈−1°/帧',
     'f16 骤停：火惯性脱刃炸成朝右放射爆刺（1 帧）→ f17 拉成龙胎（无亮部）→ f18 开颚 + 亮部/暗部涌入 → f19–24 饱满 S 龙（卷尾/驼峰/大肚/开合颚/鬃焰）',
     'f18 亮部 +2 帧；f20 亮芯；f21 深压边；每 2 帧换形一轮'),
    ('缓冲/余势', 'f25–31', '7', '+24° → +42°', '+3° ~ +4°/帧',
     '龙身借余势前冲拉长；尾卷甩落碎火片；外轮廓从尾端开始蚀散，亮部/亮芯仍完整（分层滞后）',
     'f27 尾端起蚀；f29 亮部仍完整；f31 躯干中后段断开'),
    ('余散', 'f32–38', '7', '+44° → +50°', '+1° ~ +2°/帧',
     '躯干断成火块 → 只剩胸/头段 → 头段碎成 2~3 块余烬 → 余烬床 + 白热小核 + 滞留火星 + 地面余热弧',
     '外轮廓 f33 熄 → 亮部 f33 → 亮芯 f35 →\n白热核 f36–38 最后熄灭'),
]


def section_table(dr, y0):
    dr.text((48, y0), '04  五阶段节拍总表', font=font(30, 'Bold'), fill=TXT)
    dr.text((340, y0 + 7), '发力链：蹬地 → 拧腰 → 带肩 → 压腕 → 过顶回环 → 骤停命中 → 余势前冲 → 余烬分层熄灭', font=font(18), fill=SUB)
    top = y0 + 50
    gap = 12
    cw = int((W - 96 - gap * 4) / 5)
    ch = 278
    cols = [('阶段', 21), ('帧 / 帧数', 17), ('剑角 θ ｜ Δθ', 16), ('轮廓类别 & 运动事件', 15), ('关键点', 14)]
    for i, (nm, fr, cnt, th, dth, shape, key) in enumerate(BEAT_ROWS):
        cx = 48 + i * (cw + gap)
        col = [ORANGE, LIGHT, HOT, MID, (150, 88, 62)][i]
        dr.rounded_rectangle([cx, top, cx + cw, top + ch], 12, fill=PANEL, outline=GRID_SOFT, width=1)
        dr.rectangle([cx + 1, top + 1, cx + cw - 1, top + 6], fill=col)
        dr.text((cx + 14, top + 16), nm, font=font(22, 'Bold'), fill=col)
        dr.text((cx + 14, top + 48), fr + '  ·  ' + cnt + ' 帧', font=font(16, 'Medium'), fill=HOT)
        dr.line([(cx + 14, top + 74), (cx + cw - 14, top + 74)], fill=GRID_SOFT, width=1)
        y = top + 84
        dr.text((cx + 14, y), 'θ ' + th, font=font(14), fill=TXT)
        y += 22
        dr.text((cx + 14, y), 'Δθ ' + dth, font=font(13), fill=LIGHT)
        y += 28
        y = draw_wrapped(dr, cx + 14, y, '轮廓：' + shape, font(13), cw - 28, SUB, lh=19)
        y += 6
        draw_wrapped(dr, cx + 14, y, '★ ' + key, font(13, 'Medium'), cw - 28, HOT, lh=19)
    return top + ch


def main():
    frames = load_frames()
    Hc = 3600
    img = Image.new('RGB', (W, Hc), BG)
    dr = ImageDraw.Draw(img)
    dr._image = img  # helper used by section_beats to paste thumbnails
    # header
    dr.text((48, 26), '⑦ 一斩成龙 · 运动分解表', font=font(56, 'Bold'), fill=HOT)
    dr.text((52, 106), 'fireboard-07-dragon-slash ｜ motion-first：先设计“这画面是什么动作打出来的”，每一帧是运动的结果 ｜ 39 帧 @ 30fps = 1.30s ｜ 640×360 GIF',
            font=font(21), fill=SUB)
    for lab, col, by in (('外轮廓 → 二分 → 暗部 → 压边 → 火星', LIGHT, 36), ('蓄势 → 爆发 → 成形 → 余晖分层衰减', MID, 74)):
        tw = text_w(dr, lab, font(16, 'Medium'))
        dr.rounded_rectangle([W - 48 - tw - 32, by, W - 48, by + 34], 17, fill=PANEL2, outline=col, width=1)
        dr.text((W - 48 - tw - 16, by + 6), lab, font=font(16, 'Medium'), fill=col)
    dr.line([(48, 148), (W - 48, 148)], fill=GRID, width=2)

    y = 170
    y = section_motion(dr, y) + 34
    dr.line([(48, y - 14), (W - 48, y - 14)], fill=GRID_SOFT, width=1)
    y = section_beats(dr, y, frames) + 34
    dr.line([(48, y - 14), (W - 48, y - 14)], fill=GRID_SOFT, width=1)
    y = section_gantt(dr, y) + 30
    dr.line([(48, y - 14), (W - 48, y - 14)], fill=GRID_SOFT, width=1)
    y = section_table(dr, y) + 28
    dr.text((48, y), '生成：python3 verification/fire_board/motion/m07_dragon_slash.py（frames_07/f000–f038.png + ffmpeg palettegen 64 色 dither=none → m07_dragon_slash.gif）｜ 本表：python3 make_breakdown_07.py',
            font=font(14), fill=DIM)
    dr.text((48, y + 24), '参考：用户手绘 12 格分镜第 7 格（一斩成龙）｜ 小白老师《如何画好风格化特效（火）》四层平涂法 ｜ 火柴人手绘火系参考（体量/锯齿火舌/碎火片）｜ 云迹 AI 元素特效（三层亮度独立受控/粒子沿轨迹/热浪/余晖分层衰减）',
            font=font(14), fill=DIM)
    Hfinal = y + 62
    img = img.crop((0, 0, W, Hfinal))
    out = os.path.join(HERE, 'm07_dragon_slash_breakdown.png')
    img.save(out)
    print('breakdown ->', out, img.size)


if __name__ == '__main__':
    main()
