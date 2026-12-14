#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""九域箴言 · 俯视地盘版（v6）
领域 = 被火占据的一块地盘（与现有火环 / 符文法阵同一俯视透视，引擎可落地）：
  1) 贴地椭圆焦土盘：焦黑底 + 余烬星点 + 小火斑 + 外侧放射裂纹
  2) 边界：外圈追逐亮弧 + 双环 + 刻度，环带 18 位篆字缓慢绕行
  3) 盘内箴言篆字离地悬空：各自缓慢环绕 + 上下飘荡（近大远小、高处略淡、背后带柔光）
  4) 火星自盘面持续上飘
输出：verification/domain_motto/disc_<n>_<名>.gif 与 九域地盘总览.png
"""
import os
import math
import random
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
CX, CY = 260, 300
RX, RY = 224, 82
FPS = 20
FRAMES = 96

# 色板（idx 8 余烬偏灰褐，idx 9 涅槃偏暖金白）
PAL = {
    "hi": (255, 250, 236),
    "warm": (255, 214, 150),
    "ember": (214, 78, 22),
    "deep": (128, 38, 15),
}
PAL_ASH = {
    "hi": (236, 228, 214),
    "warm": (198, 168, 128),
    "ember": (120, 74, 42),
    "deep": (62, 38, 24),
}
PAL_GOLD = {
    "hi": (255, 252, 240),
    "warm": (255, 224, 150),
    "ember": (222, 138, 42),
    "deep": (110, 58, 18),
}


def palette_of(idx):
    if idx == 8:
        return PAL_ASH
    if idx == 9:
        return PAL_GOLD
    return PAL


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
    dil = mask.filter(ImageFilter.MaxFilter(3))
    edge = Image.new("L", (w + 2, h + 2), 0)
    edge.paste(dil, (1, 1))
    canvas.paste(Image.new("RGBA", canvas.size, (30, 8, 4, 255)), (0, 0), edge)
    canvas.paste(Image.new("RGBA", (w, h), color + (255,)), (1, 1), mask)
    return canvas


def build_halo(color, size=72):
    """悬空符文背后的柔光球：让字读成"亮在空气里"，而不是贴在地面上。"""
    img = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.ellipse([size * 0.12, size * 0.18, size * 0.88, size * 0.82], fill=color + (58,))
    return img.filter(ImageFilter.GaussianBlur(size * 0.16))


def halo_of(color, size):
    key = ("halo", color, size)
    if key not in _CACHE:
        _CACHE[key] = build_halo(color, max(18, size))
    return _CACHE[key]


_CACHE = {}


RND = random.Random(0xD15C)


def build_ground():
    cracks = []
    for i in range(9):
        base = math.tau * i / 9.0 + RND.uniform(-0.13, 0.13)
        segs = []
        r = 0.25
        ang = base
        while r < 0.98:
            r += RND.uniform(0.07, 0.13)
            ang += RND.uniform(-0.08, 0.08)
            segs.append((math.cos(ang) * r, math.sin(ang) * r * (RY / float(RX))))
        cracks.append(segs)
    specks = [(RND.random(), RND.random(), RND.random(), RND.random()) for _ in range(240)]
    patches = [(RND.uniform(0, math.tau), RND.uniform(0.15, 0.85),
                RND.randint(3, 7), RND.random()) for _ in range(16)]
    tongues = [(i / 64.0 * math.tau + RND.uniform(-0.03, 0.03),
                RND.randint(4, 14), RND.random()) for i in range(64)]
    embers = [(RND.uniform(-1, 1), RND.random(), RND.random(), RND.random()) for _ in range(42)]
    return cracks, specks, patches, tongues, embers


CRACKS, SPECKS, PATCHES, TONGUES, EMBERS = build_ground()


def ellipse_edge(ang, rx, ry):
    return CX + math.cos(ang) * rx, CY + math.sin(ang) * ry


def draw_ground(base, f, pal):
    t = f / float(FRAMES)
    ov = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    dr = ImageDraw.Draw(ov, "RGBA")
    # 盘底：由外向内渐暖的焦土
    layers = 20
    for k in range(layers, 0, -1):
        rr = k / float(layers)
        warm = 1.0 - rr
        dr.ellipse([CX - RX * rr, CY - RY * rr, CX + RX * rr, CY + RY * rr],
                   fill=(16 + int(58 * warm), 8 + int(26 * warm), 6 + int(12 * warm), 255))
    # 中心柔光
    glow = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    gd = ImageDraw.Draw(glow)
    gd.ellipse([CX - RX * 0.5, CY - RY * 0.5, CX + RX * 0.5, CY + RY * 0.5],
               fill=pal["ember"] + (26,))
    glow = glow.filter(ImageFilter.GaussianBlur(14))
    ov = Image.alpha_composite(ov, glow)
    dr = ImageDraw.Draw(ov, "RGBA")
    # 小火星斑
    for ang, rr, size, ph in PATCHES:
        fl = 0.5 + 0.5 * math.sin(math.tau * (t * 1.8 + ph))
        x = CX + math.cos(ang) * RX * rr
        y = CY + math.sin(ang) * RY * rr
        c = pal["hi"] if fl > 0.88 else (pal["warm"] if fl > 0.55 else pal["ember"])
        for k in range(size):
            a2 = RND.uniform(0, math.tau)
            r2 = RND.uniform(0, size)
            dr.point((int(x + math.cos(a2) * r2), int(y + math.sin(a2) * r2 * 0.5)),
                     fill=c + (230,))
    # 余烬星点
    for u, v, ph, mag in SPECKS:
        if mag > 0.62:
            continue
        x = CX + (u * 2 - 1) * RX * 0.94
        y = CY + (v * 2 - 1) * RY * 0.86
        fl = 0.5 + 0.5 * math.sin(math.tau * (t * 2.3 + ph))
        if fl < 0.52:
            continue
        dr.point((int(x), int(y)), fill=(pal["warm"] if fl > 0.9 else pal["ember"]) + (255,))
    # 外侧放射裂纹
    for segs in CRACKS:
        fl = 0.35 + 0.65 * math.sin(math.tau * (t * 1.6 + len(segs) * 0.13))
        c = pal["warm"] if fl > 0.9 else pal["ember"]
        pts = [(CX + sx * RX, CY + sy * RY) for sx, sy in segs if (sx * sx + sy * sy) > 0.4]
        if len(pts) > 1:
            dr.line(pts, fill=c + (150,), width=1)
    # 沿边小火舌（贴地，不竖高柱）
    for ang, ln, ph in TONGUES:
        fl = 0.5 + 0.5 * math.sin(math.tau * (t * 1.5 + ph))
        hh = int(ln * (0.3 + 0.7 * fl))
        x, y = ellipse_edge(ang, RX + 2, RY + 2)
        for k in range(hh):
            c = pal["hi"] if k < max(1, hh // 4) else (pal["warm"] if k < hh // 2 else pal["ember"])
            dr.point((int(x + (k // 5)), int(y - k)), fill=c + (235,))
    base.alpha_composite(ov)


def draw_boundary(base, f, pal):
    t = f / float(FRAMES)
    ov = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    dr = ImageDraw.Draw(ov, "RGBA")
    chase = t * math.tau * 2.0

    def ring(rx, ry, width, base_col, lit_col, lit_w):
        n = 720
        for k in range(n):
            a = math.tau * k / n
            d = abs(((a - chase) % math.tau + math.tau) % math.tau)
            d = min(d, math.tau - d)
            if d < lit_w:
                col = lit_col
            else:
                col = base_col
            x, y = ellipse_edge(a, rx, ry)
            dr.point((int(x), int(y)), fill=col)
            if width > 1:
                dr.point((int(x), int(y) + 1), fill=base_col)

    ring(RX + 6, RY + 5, 2, pal["deep"], pal["warm"], 0.20)
    ring(RX - 4, RY - 3, 1, pal["deep"], pal["ember"], 0.26)
    ring(RX * 0.58, RY * 0.58, 1, pal["deep"], pal["ember"], 0.3)

    # 外圈刻度
    for j in range(16):
        a = math.tau * j / 16.0
        x, y = ellipse_edge(a, RX + 12, RY + 10)
        dr.point((int(x), int(y)), fill=pal["warm"] + (220,))
        dr.point((int(x), int(y) - 1), fill=pal["ember"] + (160,))
    base.alpha_composite(ov)


def draw_embers(base, f):
    t = f / float(FRAMES)
    ov = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    dr = ImageDraw.Draw(ov, "RGBA")
    for sx, ph, sp, mag in EMBERS:
        life = (t + ph) % 1.0
        x = CX + sx * RX * 0.85
        y = CY - life * 70 * (0.6 + 0.4 * sp)
        a = 1.0 - life
        if a < 0.15:
            continue
        c = PAL["hi"] if a > 0.62 else (PAL["warm"] if a > 0.34 else PAL["ember"])
        dr.point((int(x), int(y)), fill=c + (int(220 * a),))
    base.alpha_composite(ov)


def build_runes(domain):
    idx, power, name, up, down = domain
    chars = list(name) + list(up) + list(down)
    rnd = random.Random(2000 + idx)
    band, inner = [], []
    slots = 18
    for i in range(slots):
        band.append({
            "ch": chars[i % len(chars)],
            "a0": math.tau * i / slots,
            "scale": 0.34,
            "alpha": 0.66,
            "ph": rnd.uniform(0, math.tau),
        })
    for i, ch in enumerate(chars):
        # 盘内符文挣脱地面：盘面上取极坐标落点，再按高度抬到空中，
        # 各自缓慢环绕 + 上下飘荡，近大远小、高处略淡。
        inner.append({
            "ch": ch,
            "a0": math.tau * i / len(chars) + rnd.uniform(-0.26, 0.26),
            "turns": rnd.choice([1, 1, 1, -1]) * rnd.uniform(0.16, 0.42),
            "orbit": rnd.uniform(0.18, 0.78),
            "orbit_amp": rnd.uniform(0.05, 0.15),
            "orbit_ph": rnd.uniform(0, math.tau),
            "rise": rnd.uniform(30, 120),          # 常驻高度（离盘面）
            "rise_amp": rnd.uniform(12, 32),       # 飘荡幅度
            "rise_rate": rnd.uniform(0.45, 0.85),  # 飘荡快慢（整段循环内的次数）
            "ph": rnd.uniform(0, math.tau),
            "scale": rnd.uniform(0.52, 0.72),
            "alpha": rnd.uniform(0.72, 0.96),
        })
    return band, inner


def render(domain, keep_frame=None):
    idx = domain[0]
    pal = palette_of(idx)
    band, inner = build_runes(domain)
    cache = {}
    frames = []
    for f in range(FRAMES):
        t = f / float(FRAMES)
        base = Image.new("RGBA", (W, H), (6, 4, 4, 255))
        draw_ground(base, f, pal)
        draw_boundary(base, f, pal)
        draw_embers(base, f)

        items = []
        for r in band:
            ang = r["a0"] + math.tau * t
            depth = math.sin(ang)
            x, y = ellipse_edge(ang, RX - 12, RY - 10)
            items.append((depth, x, y, r["scale"], r["alpha"], r, "band", 0.0))
        for r in inner:
            ang = r["a0"] + math.tau * r["turns"] * t
            depth = math.sin(ang)
            rr = r["orbit"] + r["orbit_amp"] * math.sin(math.tau * t + r["orbit_ph"])
            x = CX + math.cos(ang) * RX * rr
            z = math.sin(ang) * RY * rr
            h = r["rise"] + r["rise_amp"] * math.sin(math.tau * r["rise_rate"] * t + r["ph"])
            y = CY + z - h
            persp = 0.80 + 0.30 * (depth + 1) / 2        # 近大远小
            persp *= 1.0 - 0.10 * (h / 220.0)            # 升得越高略收一点，留纵深
            s = r["scale"] * persp
            a = r["alpha"] * (0.62 + 0.38 * (depth + 1) / 2) * (1.0 - 0.22 * (h / 160.0))
            items.append((depth, x, y, s, a, r, "inner", h))
        items.sort(key=lambda it: it[0])

        out = base.convert("RGB")
        for depth, x, y, s, a, r, kind, h in items:
            key = (r["ch"], round(s, 2))
            if key not in cache:
                mask = load_mask(r["ch"], s)
                cache[key] = None if mask is None else tint(mask, pal["hi"] if kind == "inner" else pal["warm"])
            g = cache[key]
            if g is None:
                continue
            if kind == "inner":
                # 悬空柔光：随字一起大小，靠得越前越亮
                hz = int(max(18, g.width * 1.7))
                halo = halo_of(pal["ember"] if h < 90 else pal["warm"], hz)
                hl = halo.copy()
                hl.putalpha(hl.getchannel("A").point(
                    lambda v, a=a: int(v * max(0.0, min(1.0, a * 0.55)))))
                out.paste(hl, (int(x - hl.width / 2), int(y - hl.height / 2)), hl)
            layer = g.copy()
            fade = 0.55 + 0.45 * (depth + 1) / 2
            layer.putalpha(layer.getchannel("A").point(
                lambda v, a=a, fade=fade: int(v * max(0.0, min(1.0, a * fade)))))
            out.paste(layer, (int(x - layer.width / 2), int(y - layer.height / 2)), layer)
        if keep_frame is not None and f == keep_frame:
            return out
        frames.append(out)
    return frames


def main():
    os.makedirs(OUT_DIR, exist_ok=True)
    for d in DOMAINS:
        frames = render(d)
        out = os.path.join(OUT_DIR, "disc_%d_%s.gif" % (d[0], d[1]))
        frames[0].save(out, save_all=True, append_images=frames[1:],
                       duration=int(1000 / FPS), loop=0, optimize=True)
        print("saved", out, len(frames))
    sheet = Image.new("RGB", (W * 3, H * 3), (6, 4, 4))
    for i, d in enumerate(DOMAINS):
        c = render(d, keep_frame=30)
        r, col = divmod(i, 3)
        sheet.paste(c, (col * W, r * H))
    sp = os.path.join(OUT_DIR, "九域地盘总览.png")
    sheet.save(sp)
    print("saved", sp, sheet.size)


if __name__ == "__main__":
    main()
