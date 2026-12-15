#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""九域开域演出 · 完整时序样板（不是循环，是"开—驻—收"一整段）

时序（24fps，5.6s / 135 帧）：
  0.00–0.55  地盘展开：焦土盘从圆心铺开，外沿冲击环荡出去
  0.35–1.05  边界立起：外环顺时针描亮、第二环跟描、16 处刻度依次点亮
  0.75–1.35  环带篆字：18 位沿边依次浮出，开始绕行
  0.90–2.20  箴言浮起：12 字从盘面逐字升起（错开 0.09s），落到各自的空中高度
  2.20–4.40  常驻：追逐亮弧、篆字悬空飘荡、火星上飘、地面火斑明灭
  4.40–5.60  收场：篆字逐字上浮淡出，边界与地盘收拢熄灭

输出：verification/domain_motto/open_<n>_<名>.gif
"""
import os
import math
import random
import sys
from PIL import Image, ImageDraw, ImageFilter

GLYPH_DIR = ("/home/user/Doubao/chats/38440491378911746/worldbox-decompiled/"
             "09_离线生成器_旧超能规格/AbilitySystemDesign/inscription/seal_atlas/glyphs")
OUT_DIR = ("/home/user/Doubao/chats/38440491378911746/mod_source/GeneCultivation-git/"
           "verification/domain_motto")

DOMAINS = [
    (1, "引火", "余温之域", "一触生温", "温在火先"),
    (2, "薪火", "续薪之域", "薪尽火传", "不知其尽"),
    (3, "焚风", "焦风之域", "风过无草", "石亦生烟"),
    (4, "熔骨", "销骨之域", "骨作薪炭", "血作炬火"),
    (5, "燎原", "原火之域", "一火不熄", "终成千里"),
    (6, "心火", "心炉之域", "火在胸中", "不在掌上"),
    (7, "焚天", "焚天之域", "天亦可焚", "何论草木"),
    (8, "余烬不熄", "不熄之域", "灰中有火", "熄而复明"),
    (9, "涅槃", "归位之域", "焚尽此身", "方归其位"),
]

W = H = 520
CX, CY = 260, 336
RX, RY = 224, 80
FPS = 24
DUR = 5.6
FRAMES = int(round(DUR * FPS))

T_OPEN = 0.55
T_RING = 1.05
T_RUNE = 2.20
T_HOLD = 4.40
T_END = DUR
TILT = 0.74          # 碑面竖画透视压缩（1.0 = 正对镜头，越小越像贴在斜面上）
CYC_LOOP = 2.4      # 单字一轮上升的时长
RISE_TRAVEL = 168.0 # 一轮升高多少像素
STAG = 0.34   # 相邻两字的起落间隔
RISE = 0.30   # 升起
HOLD_C = 0.56 # 悬停（够看清一个字）
FADE = 0.40   # 上浮淡出

PAL = {"hi": (255, 250, 236), "warm": (255, 214, 150), "hot": (255, 138, 48), "ember": (214, 78, 22), "deep": (118, 32, 12)}
PAL_ASH = {"hi": (240, 232, 218), "warm": (198, 168, 128), "hot": (176, 112, 62), "ember": (118, 70, 40), "deep": (52, 30, 20)}
PAL_GOLD = {"hi": (255, 252, 240), "warm": (255, 224, 150), "hot": (255, 186, 86), "ember": (216, 132, 40), "deep": (104, 54, 16)}


PAL_BONE = {"hi": (255, 246, 226), "warm": (236, 206, 152), "hot": (212, 150, 84), "ember": (150, 88, 44), "deep": (66, 40, 24)}
PAL_WIND = {"hi": (250, 236, 208), "warm": (206, 148, 88), "hot": (170, 92, 44), "ember": (110, 54, 26), "deep": (46, 24, 14)}
PAL_HEART = {"hi": (255, 240, 226), "warm": (255, 170, 110), "hot": (226, 74, 40), "ember": (150, 28, 22), "deep": (74, 10, 12)}
PAL_SKY = {"hi": (255, 254, 246), "warm": (255, 240, 190), "hot": (255, 200, 96), "ember": (226, 118, 36), "deep": (110, 46, 14)}

PALETTES = {
    "fire": PAL, "ash": PAL_ASH, "gold": PAL_GOLD,
    "bone": PAL_BONE, "wind": PAL_WIND, "heart": PAL_HEART, "sky": PAL_SKY,
}

# ——— 单个域的演出参数 ———
# 默认值 = 已验收样板（003 余温 / 005 原火 / 009 归位 共用的一套基线）。
# 每个域可在 domains/dom_<n>.json 里覆盖其中任意项，未写的沿用默认。
DEFAULT_PROFILE = {
    "palette": "fire",
    "ground": {
        "fire_scale": 1.0,      # 火舌高度倍率
        "cluster_count": 34,    # 盘内火簇数
        "big_count": 3,         # 前几簇算火堆
        "mid_count": 12,        # 再几簇算中等火
        "rim_count": 40,        # 沿边贴地火簇数
        "rim_min": 10, "rim_max": 26,   # 边火高度区间
        "coal_count": 26,       # 煤缝条数
        "coal_gain": 1.0,       # 煤缝亮度倍率
        "crack_count": 9,       # 外侧放射裂纹条数
        "speck_count": 260,     # 余烬星点
        "ember_count": 70,      # 上飘烬屑
        "ember_rise": 70, "ember_rise_gain": 60,  # 烬屑上升高度
        "soil": [12, 6, 5],     # 焦土底色
        "soil_warm": [40, 18, 9],   # 由外向内提亮的暖色差
        "bed_gain": 1.0,        # 盘面底光强度
        "cluster_bias": 1.0,    # 火簇离心想心度：>1 往盘心收，<1 往外摊
        "core_color": None,     # 焰心白热独立色阶（None = 跟色板的 hi）
        "core_alpha": 0.95,     # 焰心白热不透明度
        "core_h": 0.24,         # 焰心白热占火舌高度的比例（0.24 = 基线）
        "ember_palette": "fire",   # 烬屑色板：fire=固定火系 / domain=跟本域色板
        "revive_count": 0,      # 参与「熄灭—复燃」的火簇数（0 = 不做）
        "revive_period": 2.6,   # 一次熄灭到复燃的周期（秒）
        "revive_start": 0.0,    # 从第几秒开始进入熄灭循环（之前保持常亮）
        "revive_depth": 0.85,   # 熄到多暗（1 = 全灭）
        "revive_flare": 0.12,   # 复燃瞬间的过亮（0 = 不过冲）
    },
    "boundary": {"ring_gain": 1.0, "tick_count": 16, "tick_gain": 1.0},
    "shock": {"gain": 1.0, "radius": 0.85},
    "rune": {"band_alpha": 0.52, "band_scale": 0.30, "inner_scale": 1.0, "halo_gain": 1.0},
    "motion": {"wind": 1.0, "lean": 0.0, "beat_freq": 0.0, "beat_gain": 0.0, "beat_mode": "sine"},
}

P = {}   # 当前正在渲染的域的演出参数


def _merge(base, over):
    out = dict(base)
    for k, v in over.items():
        if isinstance(v, dict) and isinstance(out.get(k), dict):
            out[k] = _merge(out[k], v)
        else:
            out[k] = v
    return out


DOMAIN_DIR = os.path.join(os.path.dirname(os.path.abspath(__file__)), "domains")


def palette_of(idx):
    if idx == 8:
        return PAL_ASH
    if idx == 9:
        return PAL_GOLD
    return PAL


def load_profile(idx):
    """读 domains/dom_<idx>.json（可缺省），与默认参数深合并，并挂上色板。"""
    import json
    prof = json.loads(json.dumps(DEFAULT_PROFILE))
    if idx == 8:
        prof["palette"] = "ash"
    elif idx == 9:
        prof["palette"] = "gold"
    path = os.path.join(DOMAIN_DIR, "dom_%d.json" % idx)
    if os.path.exists(path):
        with open(path, encoding="utf-8") as f:
            prof = _merge(prof, json.load(f))
    prof["pal"] = PALETTES.get(prof.get("palette", "fire"), PAL)
    return prof


def beat_of(t):
    """盘的搏动倍率（心火一类用）；beat_gain=0 时恒为 1。

    beat_mode="sine"  —— 单波起伏（默认，等价于不做搏动）
    beat_mode="lubdub"—— 两拍：第一拍重而短、第二拍轻而稍迟，一拍一拍的「心跳」
    """
    m = P["motion"]
    if not m["beat_gain"]:
        return 1.0
    if m.get("beat_mode") == "lubdub":
        x = (t * m["beat_freq"]) % 1.0
        w = (math.exp(-((x / 0.090) ** 2))
             + 0.55 * math.exp(-(((x - 0.26) / 0.100) ** 2)))
        return 1.0 + m["beat_gain"] * w
    return 1.0 + m["beat_gain"] * math.sin(math.tau * m["beat_freq"] * t)


def flame_palette(pal):
    """焰心白热可以单独压一档色（core_color）；没配就跟色板的 hi 走。"""
    core = P["ground"].get("core_color")
    if not core:
        return pal
    p = dict(pal)
    p["hi"] = tuple(core)
    return p


def revive_factor(t, idx):
    """第 idx 簇在 t 时刻的亮度系数：1 = 正常；熄下去再复燃，复燃时一记过亮。"""
    g = P["ground"]
    n = int(g.get("revive_count", 0))
    if idx >= n:
        return 1.0
    period = max(0.4, float(g.get("revive_period", 2.6)))
    depth = max(0.0, min(1.0, float(g.get("revive_depth", 0.85))))
    flare = float(g.get("revive_flare", 0.12))
    start = float(g.get("revive_start", 0.0))
    if t < start:
        return 1.0
    u = (((t - start) / period) + idx * 0.37) % 1.0
    if u < 0.16:
        return 1.0 - depth * smooth01(u / 0.16)
    if u < 0.40:
        return 1.0 - depth
    if u < 0.55:
        return (1.0 - depth) + depth * smooth01((u - 0.40) / 0.15)
    return 1.0 + flare * math.sin(math.pi * min(1.0, (u - 0.55) / 0.22))


def smooth01(x):
    x = max(0.0, min(1.0, x))
    return x * x * (3.0 - 2.0 * x)


def clamp(v, a=0.0, b=1.0):
    return a if v < a else (b if v > b else v)


def ease_out(v):
    v = clamp(v)
    return 1.0 - (1.0 - v) ** 3


def ease_in_out(v):
    v = clamp(v)
    return v * v * (3 - 2 * v)


def load_mask(ch, scale):
    p = os.path.join(GLYPH_DIR, ch + ".png")
    if not os.path.exists(p):
        return None
    im = Image.open(p).convert("RGBA")
    bbox = im.getchannel("A").getbbox()
    if bbox:
        im = im.crop(bbox)
    w = max(1, int(round(im.width * scale)))
    h = max(1, int(round(im.height * scale)))
    im = im.resize((w, h), Image.LANCZOS)
    return im.getchannel("A").point(lambda a: 255 if a >= 120 else 0)


def tint(mask, color):
    w, h = mask.size
    canvas = Image.new("RGBA", (w + 2, h + 2), (0, 0, 0, 0))
    edge = Image.new("L", (w + 2, h + 2), 0)
    edge.paste(mask.filter(ImageFilter.MaxFilter(3)), (1, 1))
    canvas.paste(Image.new("RGBA", canvas.size, (30, 8, 4, 255)), (0, 0), edge)
    canvas.paste(Image.new("RGBA", (w, h), color + (255,)), (1, 1), mask)
    return canvas


_CACHE = {}


def halo_of(color, size):
    key = ("halo", color, size)
    if key not in _CACHE:
        img = Image.new("RGBA", (size, size), (0, 0, 0, 0))
        d = ImageDraw.Draw(img)
        d.ellipse([size * 0.12, size * 0.18, size * 0.88, size * 0.82], fill=color + (58,))
        _CACHE[key] = img.filter(ImageFilter.GaussianBlur(size * 0.16))
    return _CACHE[key]


def build_shapes(seed):
    g = P["ground"]
    rnd = random.Random(seed)
    # 外侧放射裂纹
    cracks = []
    n_crack = max(1, int(g["crack_count"]))
    for i in range(n_crack):
        base = math.tau * i / float(n_crack) + rnd.uniform(-0.13, 0.13)
        segs, r, ang = [], 0.25, base
        while r < 0.98:
            r += rnd.uniform(0.07, 0.13)
            ang += rnd.uniform(-0.08, 0.08)
            segs.append((math.cos(ang) * r, math.sin(ang) * r * (RY / float(RX))))
        cracks.append(segs)
    # 煤块缝：域内蜿蜒的发光裂口（火从缝里透出来）
    coals = []
    for _ in range(int(g["coal_count"])):
        x0, z0 = rnd.uniform(-0.86, 0.86), rnd.uniform(-0.86, 0.86)
        if x0 * x0 + z0 * z0 > 0.80:
            continue
        segs, x, z = [], x0, z0
        ang = rnd.uniform(0, math.tau)
        for _ in range(rnd.randint(3, 6)):
            ang += rnd.uniform(-0.75, 0.75)
            ln = rnd.uniform(0.05, 0.14)
            x += math.cos(ang) * ln
            z += math.sin(ang) * ln * (RY / float(RX))
            if x * x + z * z > 0.92:
                break
            segs.append((x, z))
        if len(segs) > 1:
            coals.append((segs, rnd.random(), rnd.uniform(0.5, 1.0)))
    # 火簇：域内 26 处，每处 3–6 条火舌，越靠外越矮
    clusters = []
    for ci in range(int(g["cluster_count"])):
        ang = rnd.uniform(0, math.tau)
        rr = rnd.uniform(0.0, 0.96) ** (0.7 * float(g.get("cluster_bias", 1.0)))
        cx, cz = math.cos(ang) * rr, math.sin(ang) * rr
        big = 2.0 if ci < int(g["big_count"]) else (1.35 if ci < int(g["mid_count"]) else 0.85)
        tongues = []
        for _ in range(rnd.randint(4, 7) if big > 1.5 else rnd.randint(3, 5)):
            tongues.append((
                rnd.uniform(-8, 8) * big, rnd.uniform(-4, 4),
                rnd.uniform(18, 46) * big * (1.0 - 0.22 * rr),
                rnd.uniform(3.2, 6.4) * big,
                rnd.uniform(0, math.tau), rnd.uniform(1.1, 2.2),
            ))
        clusters.append((cx, cz, tongues, big))
    # 沿边火墙：40 簇贴地火
    n_rim = max(1, int(g["rim_count"]))
    rim = [(i / float(n_rim) * math.tau, rnd.uniform(g["rim_min"], g["rim_max"]),
            rnd.uniform(0, math.tau), rnd.uniform(1.0, 2.0)) for i in range(n_rim)]
    specks = [(rnd.random(), rnd.random(), rnd.random(), rnd.random())
              for _ in range(int(g["speck_count"]))]
    embers = [(rnd.uniform(-1, 1), rnd.random(), rnd.random(), rnd.random())
              for _ in range(int(g["ember_count"]))]
    return cracks, coals, clusters, rim, specks, embers


def flame(dr, x, y, h, w, pal, a, sway):
    """一条火舌：外缘暗红、体内橙、根部白热，梢头收尖并甩尾。"""
    h = int(h)
    if h < 1:
        return
    for k in range(h):
        u = k / float(h)
        halfw = w * (1.0 - u) ** 1.5 * 0.5
        off = sway * u * u
        aa = max(0, int(a * 255 * (1.0 - 0.42 * u)))
        x0 = int(round(x + off - halfw))
        x1 = int(round(x + off + halfw))
        if x1 < x0:
            x1 = x0
        dr.line([(x0, y - k), (x1, y - k)],
                fill=(pal["ember"] if u < 0.66 else pal["deep"]) + (aa,))
        # 体内橙
        hw2 = halfw * 0.62
        if hw2 >= 0.5:
            dr.line([(int(round(x + off - hw2)), y - k), (int(round(x + off + hw2)), y - k)],
                    fill=pal["hot"] + (int(aa * 0.92),))
        # 根部白热
        if u < P["ground"].get("core_h", 0.24):
            hw3 = halfw * 0.30
            if hw3 >= 0.4:
                dr.line([(int(round(x + off - hw3)), y - k), (int(round(x + off + hw3)), y - k)],
                        fill=pal["hi"] + (int(aa * P["ground"].get("core_alpha", 0.95)),))


def draw_ground(ov, t, pal, shrink_alpha, shapes):
    g = P["ground"]
    mot = P["motion"]
    beat = beat_of(t)
    cracks, coals, clusters, rim, specks, _ = shapes
    dr = ImageDraw.Draw(ov, "RGBA")
    grow = ease_in_out(t / T_OPEN)
    save = clamp((t - 4.55) / 0.85)
    s = grow * (1.0 - 0.24 * ease_in_out(save))
    a = shrink_alpha
    if s <= 0.02 or a <= 0.01:
        return
    rx, ry = RX * s, RY * s
    pal_f = flame_palette(pal)
    # 焦土底：压暗，让火自己亮出来
    soil, sw = g["soil"], g["soil_warm"]
    layers = 18
    for k in range(layers, 0, -1):
        rr = k / float(layers)
        warm = 1.0 - rr
        dr.ellipse([CX - rx * rr, CY - ry * rr, CX + rx * rr, CY + ry * rr],
                   fill=(soil[0] + int(sw[0] * warm), soil[1] + int(sw[1] * warm),
                         soil[2] + int(sw[2] * warm), int(255 * a)))
    # 煤块缝：从缝里透出的火
    for segs, ph, mag in coals:
        fl = 0.45 + 0.55 * math.sin(math.tau * (t * 1.4 + ph))
        c = pal["warm"] if fl > 0.82 else pal["ember"]
        pts = [(CX + sx * rx, CY + sy * ry) for sx, sy in segs]
        if len(pts) > 1:
            dr.line(pts, fill=c + (int((35 + 55 * fl) * a * mag * g["coal_gain"]),), width=1)
    # 余烬星点
    for u, v, ph, mag in specks:
        if math.hypot(u * 2 - 1, v * 2 - 1) > s * 1.02:
            continue
        x = CX + (u * 2 - 1) * rx * 0.94
        y = CY + (v * 2 - 1) * ry * 0.86
        fl = 0.5 + 0.5 * math.sin(math.tau * (t * 2.5 + ph))
        if fl < 0.45:
            continue
        c = pal["hi"] if fl > 0.93 else (pal["warm"] if fl > 0.66 else pal["ember"])
        dr.point((int(x), int(y)), fill=c + (int(235 * a),))
    # 外侧放射裂纹
    for segs in cracks:
        fl = 0.35 + 0.65 * math.sin(math.tau * (t * 1.6 + len(segs) * 0.13))
        c = pal["warm"] if fl > 0.9 else pal["ember"]
        pts = [(CX + sx * rx, CY + sy * ry) for sx, sy in segs
               if 0.4 < (sx * sx + sy * sy) < s * s]
        if len(pts) > 1:
            dr.line(pts, fill=c + (int(165 * a),), width=1)
    # 域内火簇
    for ci, (cx, cz, tongues, big) in enumerate(clusters):
        if math.hypot(cx, cz) > s * 1.0:
            continue
        rv = revive_factor(t, ci)
        bx, by = CX + cx * rx, CY + cz * ry
        gw = int(60 * big)
        gl = Image.new("RGBA", (gw, int(gw * 0.66)), (0, 0, 0, 0))
        ImageDraw.Draw(gl).ellipse([gw * 0.16, gw * 0.2, gw * 0.84, gw * 0.56],
                                   fill=pal["ember"] + (int(52 * a * g["bed_gain"] * rv * beat),))
        ov.alpha_composite(gl.filter(ImageFilter.GaussianBlur(6)),
                           (int(bx) - gw // 2, int(by) - int(gw * 0.42)))
        dr = ImageDraw.Draw(ov, "RGBA")
        for dx, dz, h0, w0, ph, rate in tongues:
            fl = 0.62 + 0.38 * math.sin(math.tau * (t * rate + ph))
            fl *= 0.85 + 0.3 * math.sin(math.tau * (t * rate * 2.7 + ph * 1.7))
            # 只有 lubdub 双拍才把搏动接到火舌高度上（sine 默认时保持旧行为）
            ph_beat = (0.60 + 0.40 * beat) if mot["beat_mode"] == "lubdub" else 1.0
            hh = h0 * fl * g["fire_scale"] * (0.45 + 0.55 * rv) * ph_beat
            sway = (math.sin(math.tau * (t * 0.9 + ph)) * (3.0 + 1.6 * big) * mot["wind"]
                    + mot.get("lean", 0.0) * (h0 / 14.0))
            flame(dr, bx + dx, by + dz, hh, w0, pal_f,
                  min(1.0, a * 0.95 * beat * min(1.0, rv)), sway)
    # 沿边火墙
    for ang, ln, ph, rate in rim:
        fl = 0.55 + 0.45 * math.sin(math.tau * (t * rate + ph))
        hh = ln * (0.35 + 0.65 * fl) * g["fire_scale"]
        x = CX + math.cos(ang) * (rx + 1)
        y = CY + math.sin(ang) * (ry + 1)
        sway = (math.sin(math.tau * (t * 1.1 + ph)) * 1.8 * mot["wind"]
                + mot.get("lean", 0.0) * (ln / 12.0))
        flame(dr, x, y, hh, 3.4, pal_f, min(1.0, a * 0.92 * beat), sway)


def draw_front_fire(ov, t, pal, shapes):
    """只画靠近观察者的那排火，用来压住箴言下半截，形成前后遮挡。"""
    cracks, coals, clusters, rim, specks, _ = shapes
    grow = ease_in_out(t / T_OPEN)
    save = clamp((t - 4.55) / 0.85)
    s = grow * (1.0 - 0.24 * ease_in_out(save))
    if s <= 0.02:
        return
    rx, ry = RX * s, RY * s
    dr = ImageDraw.Draw(ov, "RGBA")
    pal_f = flame_palette(pal)
    mot = P["motion"]
    for ci, (cx, cz, tongues, big) in enumerate(clusters):
        if cz < 0.30 or math.hypot(cx, cz) > s * 1.0:
            continue
        rv = revive_factor(t, ci)
        bx, by = CX + cx * rx, CY + cz * ry
        gw = int(60 * big)
        gl = Image.new("RGBA", (gw, int(gw * 0.66)), (0, 0, 0, 0))
        ImageDraw.Draw(gl).ellipse([gw * 0.16, gw * 0.2, gw * 0.84, gw * 0.56],
                                   fill=pal["ember"] + (int(52 * rv),))
        ov.alpha_composite(gl.filter(ImageFilter.GaussianBlur(6)),
                           (int(bx) - gw // 2, int(by) - int(gw * 0.42)))
        dr = ImageDraw.Draw(ov, "RGBA")
        for dx, dz, h0, w0, ph, rate in tongues:
            fl = 0.62 + 0.38 * math.sin(math.tau * (t * rate + ph))
            fl *= 0.85 + 0.3 * math.sin(math.tau * (t * rate * 2.7 + ph * 1.7))
            sway = (math.sin(math.tau * (t * 0.9 + ph)) * (3.0 + 1.6 * big) * mot["wind"]
                    + mot.get("lean", 0.0) * (h0 / 14.0))
            flame(dr, bx + dx, by + dz,
                  h0 * fl * P["ground"]["fire_scale"] * (0.45 + 0.55 * rv), w0,
                  pal_f, min(1.0, 0.95 * beat_of(t) * min(1.0, rv)), sway)
    for ang, ln, ph, rate in rim:
        if math.sin(ang) < 0.45:
            continue
        fl = 0.55 + 0.45 * math.sin(math.tau * (t * rate + ph))
        x = CX + math.cos(ang) * (rx + 1)
        y = CY + math.sin(ang) * (ry + 1)
        sway = (math.sin(math.tau * (t * 1.1 + ph)) * 1.8 * mot["wind"]
                + mot.get("lean", 0.0) * (ln / 12.0))
        flame(dr, x, y, ln * (0.35 + 0.65 * fl) * P["ground"]["fire_scale"],
              3.4, pal_f, min(1.0, 0.92 * beat_of(t)), sway)


def build_runes(domain):
    idx = domain[0]
    chars = list(domain[2]) + list(domain[3]) + list(domain[4])
    rnd = random.Random(2000 + idx)
    runes = []
    for i, ch in enumerate(chars):
        # 整句排成一片：三行四字，行距 52、字距 76；行序越往下越近（越大越亮）。
        # 碑铭写法：竖排三列、自右向左，每列四字自上而下 —— 序顺即读顺。
        col, row = i // 4, i % 4
        runes.append({
            "ch": ch, "i": i,
            "row": row, "col": col,
            "lx": (1 - col) * 72.0,
            "ly": (row - 1.5) * 46.0,
            # 破掉印刷感：每字错一点位置、错一点大小、错一点明暗，各自用不同频率游动
            "jx": rnd.uniform(-10, 10), "jy": rnd.uniform(-8, 8),
            "wx": rnd.uniform(0.18, 0.34), "wy": rnd.uniform(0.15, 0.30),
            "ax": rnd.uniform(2.2, 4.2), "ay": rnd.uniform(2.0, 3.8),
            "ab": rnd.uniform(0.80, 1.0), "sz": rnd.uniform(0.86, 1.16),
            "scale": rnd.uniform(0.43, 0.53) * P["rune"]["inner_scale"],
            "ph": rnd.uniform(0, math.tau),
            # 连续写出：相邻字只差 0.045s，读起来是一笔写下来，不是一个个蹦出来
            "t_show": 0.95 + i * 0.11,
        })
    band = []
    slots = 18
    for i in range(slots):
        band.append({
            "ch": chars[i % len(chars)],
            "a0": math.tau * i / slots,
            "i": i,
            "t_show": 0.75 + (i / float(slots)) * 0.6,
            "scale": P["rune"]["band_scale"],
            "alpha": P["rune"]["band_alpha"],
        })
    return runes, band


def ellipse_pt(ang, rx, ry):
    return CX + math.cos(ang) * rx, CY + math.sin(ang) * ry


def draw_boundary(ov, t, pal, alpha):
    if alpha <= 0.01:
        return
    b = P["boundary"]
    gain = b["ring_gain"]
    dr = ImageDraw.Draw(ov, "RGBA")
    sweep = ease_in_out((t - 0.35) / 0.70)
    sweep2 = ease_in_out((t - 0.55) / 0.60)
    chase = t * math.tau * 1.2

    def ring(rx, ry, base_col, lit_col, lit_w, sw):
        if sw <= 0.001:
            return
        n = 900
        start = -math.pi / 2
        for k in range(n):
            u = k / float(n)
            if u > sw:
                break
            a = start + math.tau * u
            d = abs(((a - chase) % math.tau + math.tau) % math.tau)
            d = min(d, math.tau - d)
            col = lit_col if d < lit_w else base_col
            x, y = ellipse_pt(a, rx, ry)
            dr.point((int(x), int(y)), fill=col + (int(min(255, 255 * alpha * gain)),))

    ring(RX + 6, RY + 5, pal["deep"], pal["warm"], 0.20, sweep)
    ring(RX - 4, RY - 3, pal["deep"], pal["ember"], 0.26, sweep2)
    ring(RX * 0.58, RY * 0.58, pal["deep"], pal["ember"], 0.3, sweep2)

    # 刻度依次点亮
    n_tick = max(1, int(b["tick_count"]))
    for j in range(n_tick):
        tj = 0.5 + j * 0.03
        if t < tj:
            continue
        a = math.tau * j / float(n_tick)
        x, y = ellipse_pt(a, RX + 12, RY + 10)
        hot = (1.0 if t - tj < 0.25 else 0.6) * b["tick_gain"]
        dr.point((int(x), int(y)), fill=pal["warm"] + (int(min(255, 220 * alpha * hot)),))
        dr.point((int(x), int(y) - 1), fill=pal["ember"] + (int(min(255, 150 * alpha * hot)),))


def draw_shock(ov, t, pal):
    u = clamp((t - 0.30) / 0.55)
    if u <= 0 or u >= 1:
        return
    dr = ImageDraw.Draw(ov, "RGBA")
    sh = P["shock"]
    a = (1.0 - u) ** 1.5 * sh["gain"]
    s = 0.4 + sh["radius"] * u
    for k in range(420):
        ang = math.tau * k / 420.0
        x, y = ellipse_pt(ang, RX * s, RY * s)
        dr.point((int(x), int(y)),
                 fill=(pal["warm"] if k % 2 else pal["hi"]) + (int(min(255, 200 * a)),))


def draw_embers(ov, t, alpha, shapes):
    """烬屑：越往上越小越暗，近一半带 2–3 点短尾。"""
    dr = ImageDraw.Draw(ov, "RGBA")
    _, _, _, _, _, embers = shapes
    g = P["ground"]
    beat = beat_of(t)
    ep = P["pal"] if g.get("ember_palette") == "domain" else PAL
    for sx, ph, sp, mag in embers:
        life = (t * (0.55 + 0.5 * sp) + ph) % 1.0
        x = CX + sx * RX * 0.88
        y = CY - life * (g["ember_rise"] + g["ember_rise_gain"] * mag) * (0.6 + 0.4 * sp)
        a = (1.0 - life)
        if a < 0.18:
            continue
        c = ep["hi"] if a > 0.66 else (ep["warm"] if a > 0.36 else ep["ember"])
        dr.point((int(x), int(y)), fill=c + (int(min(255, 225 * a * alpha * beat)),))
        if mag > 0.55:
            for k in range(1, 3):
                ya = int(y + k * 1.6)
                dr.point((int(x - k * 0.4), ya), fill=ep["ember"] + (int(90 * a * alpha / k),))


def render(domain, keep_frames=()):
    global P
    idx = domain[0]
    P = load_profile(idx)
    pal = P["pal"]
    shapes = build_shapes(0xD15C + idx)
    runes, band = build_runes(domain)
    cache = {}
    out_frames = {}
    frames = []
    for f in range(FRAMES):
        t = f / float(FPS)
        base = Image.new("RGBA", (W, H), (6, 4, 4, 255))

        # 地盘与边界的整体亮度曲线：开后起、收场落
        body_a = clamp((t - 0.02) / 0.25) * (1.0 - clamp((t - 4.70) / 0.80))
        ov = Image.new("RGBA", (W, H), (0, 0, 0, 0))
        glow = Image.new("RGBA", (W, H), (0, 0, 0, 0))
        gd = ImageDraw.Draw(glow)
        gs = ease_out(t / T_OPEN)
        gd.ellipse([CX - RX * 0.55 * gs, CY - RY * 0.55 * gs,
                    CX + RX * 0.55 * gs, CY + RY * 0.55 * gs],
                   fill=pal["ember"] + (int(30 * body_a),))
        base = Image.alpha_composite(base, glow.filter(ImageFilter.GaussianBlur(14)))
        draw_ground(ov, t, pal, body_a, shapes)
        base = Image.alpha_composite(base, ov)

        ov2 = Image.new("RGBA", (W, H), (0, 0, 0, 0))
        draw_shock(ov2, t, pal)
        draw_boundary(ov2, t, pal, body_a)
        draw_embers(ov2, t, body_a, shapes)
        base = Image.alpha_composite(base, ov2)

        items = []
        # 环带篆字
        for r in band:
            if t < r["t_show"]:
                continue
            ang = r["a0"] + math.tau * (t - r["t_show"]) * 0.12
            depth = math.sin(ang)
            x, y = ellipse_pt(ang, RX - 12, RY - 10)
            app = clamp((t - r["t_show"]) / 0.22)
            out = 1.0 - clamp((t - 4.55 - r["i"] * 0.01) / 0.55) if "i" in r else 1.0
            items.append((depth, x, y, r["scale"], r["alpha"] * app * max(0.0, out), r["ch"], "band", 0.0, 0.0, 1.0, 0.0))
        # 盘内悬空箴言：整句是一整片漂浮的字，像一笔连着写出来的 ——
        # 整片在盘面上方缓慢左右转（绕竖轴）、缓慢漂；一道连续的波沿字序跑过去。
        yaw = 0.15 * math.sin(math.tau * 0.11 * t + 0.7)
        bx = 9.0 * math.sin(math.tau * 0.13 * t + 1.1)
        by = 6.0 * math.sin(math.tau * 0.10 * t + 2.3)
        for r in runes:
            t0 = r["t_show"]
            if t < t0:
                continue
            # 循环上升并淡出：每字在列内自下而上走一段，走到底就淡没，到顶再从下方重新起来
            u = ((t - t0) / CYC_LOOP) % 1.0
            app = smooth01(u / 0.16) * (1.0 - smooth01((u - 0.48) / 0.52))
            if app <= 0.01:
                continue
            fo = ease_in_out(clamp((t - 4.45 - r["i"] * 0.035) / 0.55)) if t > 4.45 else 0.0
            lx = r["lx"] * math.cos(yaw)
            dz = -r["lx"] * math.sin(yaw)
            # 碑面倾斜：越靠上越远，远的字变小、变扁、变暗、略糊；近的字大而实
            # 三列不住在同一张平面：右列最近、左列最远，列内还按字序再退一点，
            # 于是同样的字在不同深度上大小、高低、明暗都不同 —— 这是立体感的来源。
            z_world = -r["col"] * 38.0 - (r["row"] - 1.5) * 15.0 + dz * 0.8
            k = 1.0 / (1.0 - z_world * 0.0017)
            persp = k
            x = CX + bx + (lx + r["jx"] + r["ax"] * math.sin(math.tau * r["wx"] * t + r["ph"])) * k
            y_wob = r["jy"] + r["ay"] * math.sin(math.tau * r["wy"] * t + r["ph"] * 1.7)
            # 行波沿书写方向走：先顺着一列往下，再带一点到左列的斜势
            wave = math.sin(math.tau * 0.55 * t - r["row"] * 0.95 - r["col"] * 0.45 + 0.3 * r["ph"])
            y = CY - 168 + by + (r["ly"] + y_wob) * TILT * k + z_world * 0.34 + 3.0 * wave * k + (34.0 - RISE_TRAVEL * u) * (0.74 + 0.26 * k)
            s = r["scale"] * persp * r["sz"]
            squash = TILT * (0.94 + 0.06 * k)   # 字身压扁：贴在这块斜面上的字，竖画被透视吃掉
            y -= ease_in_out(fo) * 14.0
            a = r["ab"] * app * (0.84 + 0.16 * min(1.0, k)) * (0.94 + 0.06 * wave)
            a *= (1.0 - ease_in_out(fo))
            # 深度按 ±1 归一（绘制端用它算前后明暗，超范围会被判成负透明度而消失）
            items.append((max(-1.0, min(1.0, dz / 80.0)), x, y, s, a, r["ch"], "inner", 100.0,
                          -2.5 + 6.0 * math.sin(math.tau * r["wy"] * t + r["ph"] * 1.3),
                          squash, max(0.0, 1.00 - k) * 2.0))
        items.sort(key=lambda it: it[0])

        out = base.convert("RGB")
        for depth, x, y, s, a, ch, kind, h, rot, squash, blur in items:
            if a <= 0.02:
                continue
            key = (ch, round(s, 2), round(squash, 2))
            if key not in cache:
                mask = load_mask(ch, s)
                if mask is not None and abs(squash - 1.0) > 0.01:
                    mask = mask.resize((mask.width, max(1, int(round(mask.height * squash)))), Image.LANCZOS)
                cache[key] = None if mask is None else tint(mask, pal["hi"] if kind == "inner" else pal["warm"])
            g = cache[key]
            if g is None:
                continue
            if blur > 0.2:
                g = g.filter(ImageFilter.GaussianBlur(blur))
            if rot:
                g = g.rotate(rot, resample=Image.BICUBIC, expand=True)
            if kind == "inner" and h > 12:
                hz = int(max(18, g.width * 1.7))
                halo = halo_of(pal["ember"] if h < 90 else pal["warm"], hz)
                hl = halo.copy()
                hl.putalpha(hl.getchannel("A").point(
                    lambda v, a=a: int(v * max(0.0, min(1.0, a * 0.42 * P["rune"]["halo_gain"])))))
                out.paste(hl, (int(x - hl.width / 2), int(y - hl.height / 2)), hl)
            if kind == "inner":
                # 厚度：往斜后方错两层暗影，字便不再是一张纸，而是有厚度的刻片
                ghost = Image.eval(g, lambda v: int(v * 0.42))
                for kx, ky in ((1.0, 1.8), (2.0, 3.6), (3.0, 5.4)):
                    out.paste(ghost, (int(x - ghost.width / 2 - kx), int(y - ghost.height / 2 - ky)), ghost)
            layer = g.copy()
            fade = 0.55 + 0.45 * (depth + 1) / 2
            layer.putalpha(layer.getchannel("A").point(
                lambda v, a=a, fade=fade: int(v * max(0.0, min(1.0, a * fade)))))
            out.paste(layer, (int(x - layer.width / 2), int(y - layer.height / 2)), layer)

        # 前排火压在箴言之上：字的下缘被火舌咬住，才有前后关系
        front = Image.new("RGBA", out.size, (0, 0, 0, 0))
        draw_front_fire(front, t, pal, shapes)
        out = Image.alpha_composite(out.convert("RGBA"), front).convert("RGB")

        if f in keep_frames:
            out_frames[f] = out.copy()
        frames.append(out)
    return frames, out_frames


def main():
    ids = [int(x) for x in sys.argv[1:]] or [1]
    for d in DOMAINS:
        if d[0] not in ids:
            continue
        frames, keeps = render(d, keep_frames=(8, 22, 34, 60, 118))
        out = os.path.join(OUT_DIR, "open_%d_%s.gif" % (d[0], d[1]))
        frames[0].save(out, save_all=True, append_images=frames[1:],
                       duration=int(1000 / FPS), loop=0, optimize=True)
        for k, im in keeps.items():
            im.save("/tmp/open_%d_f%d.png" % (d[0], k))
        print("saved", out, len(frames))


if __name__ == "__main__":
    main()