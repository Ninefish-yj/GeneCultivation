#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""维度空间窗口重设计预览渲染器（与 Code/UI/DimensionRealmLayout.cs / CosmosTheme.cs 同常量）。
输出：手机 20:9 2400×1080 世界页/详情页/操作页 + PC 16:9 1920×1080 世界空状态页。
"""
import math, random, os
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageOps

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, 'artifacts', 'ui_dimension_realm_preview')
ICON_DIR = os.path.join(ROOT, 'GameResources', 'ui', 'dimension_icons')
FALLBACK = os.path.join(ROOT, 'GameResources', 'ui', 'ds_dimension_space.png')
SANS = '/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc'
SANS_M = '/usr/share/fonts/opentype/noto/NotoSansCJK-Medium.ttc'
SERIF = '/usr/share/fonts/opentype/noto/NotoSerifCJK-Bold.ttc'

# ── 与 CosmosTheme.Cosmic 一致的色板（RGB 0-255）
C = dict(
    bgTop=(13, 8, 28), bgBottom=(24, 12, 44),
    glass=(22, 15, 42, 232), glassSoft=(30, 21, 54, 190), glassHi=(38, 27, 68, 235),
    gold=(242, 201, 122), goldBright=(255, 228, 174), goldDim=(169, 133, 72), goldFaint=(111, 86, 48),
    text=(245, 239, 226), body=(207, 196, 222), muted=(154, 141, 176),
    danger=(255, 123, 123), success=(143, 227, 176), cyan=(127, 227, 255),
    purple=(120, 86, 200), purpleDeep=(44, 28, 84), violet=(156, 128, 226),
    embryo=(156, 150, 184), solidified=(255, 200, 103), projection=(127, 227, 255),
)

def rgba(c, a=None):
    if len(c) == 4:
        return c if a is None else (c[0], c[1], c[2], int(a))
    return (c[0], c[1], c[2], 255 if a is None else int(a))

def mix(c1, c2, t):
    return tuple(int(c1[i] + (c2[i] - c1[i]) * t) for i in range(3))

def clamp(v, lo, hi): return max(lo, min(hi, v))

# ── 布局（镜像 DimensionRealmLayoutCore）
class Box:
    def __init__(self, x=0, y=0, w=0, h=0):
        self.x, self.y, self.w, self.h = float(x), float(y), float(w), float(h)
    @property
    def r(self): return self.x + self.w
    @property
    def b(self): return self.y + self.h
    @property
    def cx(self): return self.x + self.w * 0.5
    @property
    def cy(self): return self.y + self.h * 0.5
    def t(self, s):
        return Box(self.x, self.y, self.w * s, self.h * s)
    def inflate(self, d):
        return Box(self.x - d, self.y - d, self.w + 2 * d, self.h + 2 * d)

def layout(sw, sh, hud, page=0):
    L = {}
    unit = clamp(min(sw, sh) / 1080.0, 0.62, 1.15)
    L['unit'] = unit
    landscape = sw >= sh * 1.15
    L['landscape'] = landscape
    margin, gap = 18 * unit, 14 * unit
    safe = Box(0, 0, sw, sh)
    L['safe'] = safe
    hx = safe.x + margin
    hdr_y = safe.y + margin
    if hud and hud.r > hx and hud.b > hdr_y and hud.x < sw and hud.y < hdr_y + 104 * unit:
        hx = max(hx, hud.r + gap)
    hr = safe.r - margin
    hw = max(120 * unit, hr - hx)
    hh = clamp(104 * unit, 72, 108)
    L['header_h'] = hh
    L['header'] = Box(hx, hdr_y, hw, hh)
    hpad = 16 * unit
    cs = clamp(46 * unit, 36, 50)
    L['close'] = Box(L['header'].r - hpad - cs, L['header'].y + (hh - cs) * 0.5, cs, cs)
    cx = L['header'].x + hpad
    cr = L['close'].x - 12 * unit
    tw = cr - cx
    es = clamp(48 * unit, 34, 52)
    show_emblem = L['header'].w >= 400 * unit and tw - es - 12 * unit >= 130 * unit
    L['emblem'] = Box(cx, L['header'].y + (hh - es) * 0.5, es, es) if show_emblem else None
    tx = L['emblem'].r + 12 * unit if show_emblem else cx
    tw = max(20, cr - tx)
    L['header_content'] = Box(tx, L['header'].y + 8 * unit, tw, hh - 16 * unit)
    title_px = clamp(42 * unit, 24, 48)
    if 7 * title_px > tw and title_px > 20: title_px = max(20, tw / 7)
    L['title_px'] = title_px
    line_h = title_px * 1.12
    stats_h = 22 * unit
    stats_y = L['header'].y + hh - 10 * unit - stats_h
    show_stats = hh - 16 * unit >= line_h + stats_h + 4 * unit and tw >= 240 * unit
    L['title'] = Box(tx, L['header'].y + (8 * unit if show_stats else (hh - line_h) * 0.5), tw, line_h)
    L['stats'] = Box(tx, stats_y, tw, stats_h) if show_stats else None
    top, bottom = L['header'].b + gap, safe.b - margin
    if landscape:
        avail_w = safe.w - margin * 2
        pw = clamp(sw * 0.27, 260 * unit, 620 * unit)
        if pw > avail_w * 0.42: pw = avail_w * 0.42
        L['panel_w'] = pw
        L['panel'] = Box(safe.x + margin, top, pw, max(120, bottom - top))
        sx = L['panel'].r + 16 * unit
        L['stage'] = Box(sx, top, max(120, safe.r - margin - sx), max(120, bottom - top))
    else:
        avail_h = max(180, bottom - top)
        shh = clamp(avail_h * 0.34, 220 * unit, 420 * unit)
        if avail_h - shh - gap < 160 * unit: shh = max(120 * unit, avail_h * 0.28)
        L['panel_w'] = safe.w - margin * 2
        L['stage'] = Box(safe.x + margin, top, safe.w - margin * 2, shh)
        py = L['stage'].b + gap
        L['panel'] = Box(safe.x + margin, py, L['panel_w'], max(120, bottom - py))
    tab_h = clamp(72 * unit, 54, 76)
    L['tab_h'] = tab_h
    ti = 12 * unit
    L['tabs'] = Box(L['panel'].x + ti, L['panel'].b - ti - tab_h, max(60, L['panel'].w - ti * 2), tab_h)
    tg = 8 * unit
    cw = max(20, (L['tabs'].w - tg * 2) / 3)
    L['tab_cells'] = [Box(L['tabs'].x + i * (cw + tg), L['tabs'].y, cw, tab_h) for i in range(3)]
    cpad = 16 * unit
    L['panel_content'] = Box(L['panel'].x + cpad, L['panel'].y + cpad, max(60, L['panel'].w - cpad * 2),
                             max(40, (L['tabs'].y - 10 * unit) - (L['panel'].y + cpad)))
    dh = clamp(60 * unit, 46, 64)
    dw = clamp(L['stage'].w * (0.32 if page == 0 else 0.42), 250 * unit, 440 * unit)
    if dw > L['stage'].w - 24 * unit: dw = max(120 * unit, L['stage'].w - 24 * unit)
    L['dock'] = Box(L['stage'].r - 14 * unit - dw, L['stage'].b - 14 * unit - dh, dw, dh)
    dp = 6 * unit
    if page == 0:
        L['dock_primary'] = Box(L['dock'].x + dp, L['dock'].y + dp, max(40, L['dock'].w - dp * 2), max(30, L['dock'].h - dp * 2))
        L['dock_secondary'] = None
    else:
        bg = 8 * unit
        iw = max(60, L['dock'].w - dp * 2 - bg)
        sw = iw * 0.42
        L['dock_secondary'] = Box(L['dock'].x + dp, L['dock'].y + dp, sw, max(30, L['dock'].h - dp * 2))
        L['dock_primary'] = Box(L['dock_secondary'].r + bg, L['dock'].y + dp, iw - sw, max(30, L['dock'].h - dp * 2))
    sp = 10 * unit
    reserve_bottom = (L['stage'].b - L['dock'].y) + 4 * unit
    inner = Box(L['stage'].x + sp, L['stage'].y + sp, max(40, L['stage'].w - sp * 2), max(80, L['stage'].h - sp * 2 - reserve_bottom))
    L['stage_inner'] = inner
    L['ring_cx'], L['ring_cy'] = inner.cx, inner.cy
    orbit = max(40, min(inner.w, inner.h) * 0.37)
    L['orbit'] = orbit
    L['core_r'] = max(18, orbit * 0.42)
    ew, eh = clamp(inner.w * 0.52, 260 * unit, 560 * unit), clamp(150 * unit, 120, 190)
    ew, eh = min(ew, inner.w), min(eh, inner.h)
    ey = inner.y + inner.h * 0.5 + orbit * 0.70 - eh * 0.18
    ey = clamp(ey, inner.y + 6 * unit, max(inner.y + 6 * unit, inner.b - eh - 6 * unit))
    L['empty'] = Box(inner.x + (inner.w - ew) * 0.5, ey, ew, eh)
    return L

# ── 画布封装（2× 超采样）
class Canvas:
    def __init__(self, w, h, hud=None, page=0):
        self.w, self.h = w, h
        self.S = 2
        self.L = layout(w, h, hud, page)
        self.hud = hud
        self.u = self.L['unit']
        self.img = Image.new('RGBA', (w * self.S, h * self.S), rgba(C['bgTop']))
        self.d = ImageDraw.Draw(self.img)
        self._fonts = {}
        self.stars = self._make_stars()
    def font(self, px, kind='sans'):
        key = (kind, int(round(px * self.S)))
        if key not in self._fonts:
            if kind == 'serif': path, idx = SERIF, 2
            elif kind == 'medium': path, idx = SANS_M, 2
            else: path, idx = SANS, 2
            self._fonts[key] = ImageFont.truetype(path, key[1], index=idx)
        return self._fonts[key]
    def p(self, v): return v * self.S
    def box(self, b): return [b.x * self.S, b.y * self.S, b.r * self.S, b.b * self.S]
    def _make_stars(self):
        rnd = random.Random(20261230)
        stars = []
        for _ in range(360):
            x, y = rnd.random() * self.w, rnd.random() * self.h
            r = rnd.choice([0.7, 0.8, 0.9, 1.0, 1.2, 1.5, 1.9])
            col = rnd.choice([(190, 170, 240), (240, 220, 180), (130, 110, 190), (255, 240, 220)])
            a = int(rnd.uniform(25, 120))
            stars.append((x, y, r, col, a))
        return stars
    def layer(self): return Image.new('RGBA', self.img.size, (0, 0, 0, 0))
    def comp(self, layer): self.img.alpha_composite(layer); self.d = ImageDraw.Draw(self.img)
    def glow(self, cx, cy, r, col, alpha=140, blur=28):
        lay = self.layer(); d = ImageDraw.Draw(lay)
        d.ellipse([(cx - r) * self.S, (cy - r) * self.S, (cx + r) * self.S, (cy + r) * self.S], fill=rgba(col, alpha))
        lay = lay.filter(ImageFilter.GaussianBlur(blur * self.S))
        self.comp(lay)
    def rrect(self, b, radius, fill=None, outline=None, width=1):
        if fill: self.d.rounded_rectangle(self.box(b), radius=radius * self.S, fill=rgba(fill))
        if outline: self.d.rounded_rectangle(self.box(b), radius=radius * self.S, outline=rgba(outline), width=max(1, int(width * self.S)))
    def line(self, pts, col, width=1, joint='curve'):
        self.d.line([(x * self.S, y * self.S) for x, y in pts], fill=rgba(col), width=max(1, int(width * self.S)), joint=joint)
    def circle(self, cx, cy, r, fill=None, outline=None, width=1):
        self.d.ellipse([(cx - r) * self.S, (cy - r) * self.S, (cx + r) * self.S, (cy + r) * self.S], fill=rgba(fill) if fill else None,
                       outline=rgba(outline) if outline else None, width=max(1, int(width * self.S)))
    def text(self, xy, s, px, col, kind='sans', anchor='la', shadow=True):
        f = self.font(px, kind)
        if shadow:
            self.d.text((xy[0] * self.S + 1 * self.S, xy[1] * self.S + 1 * self.S), s, font=f, fill=(0, 0, 0, 130), anchor=anchor)
        self.d.text((xy[0] * self.S, xy[1] * self.S), s, font=f, fill=rgba(col), anchor=anchor)
    def tw(self, s, px, kind='sans'):
        return self.font(px, kind).getlength(s) / self.S
    def wrap(self, s, px, maxw, kind='sans'):
        lines, cur = [], ''
        for ch in s:
            if ch == '\n':
                lines.append(cur); cur = ''; continue
            if self.tw(cur + ch, px, kind) > maxw and cur:
                lines.append(cur); cur = ch
            else:
                cur += ch
        if cur: lines.append(cur)
        return lines
    def paragraph(self, x, y, s, px, col, maxw, lh=None, kind='sans', max_lines=None):
        lh = lh or px * 1.55
        lines = self.wrap(s, px, maxw, kind)
        if max_lines: lines = lines[:max_lines]
        for ln in lines:
            self.text((x, y), ln, px, col, kind, shadow=False); y += lh
        return y
    def bg(self):
        # 渐变底 + 紫/金柔光 + 星点
        for yy in range(0, self.h, 2):
            t = yy / self.h
            col = mix(C['bgTop'], C['bgBottom'], t)
            self.d.rectangle([0, yy * self.S, self.w * self.S, (yy + 2) * self.S], fill=rgba(col))
        self.glow(self.w * 0.22, self.h * 0.20, self.h * 0.62, (88, 52, 160), 64, 80)
        self.glow(self.w * 0.72, self.h * 0.72, self.h * 0.58, (66, 40, 126), 62, 90)
        self.glow(self.w * 0.52, self.h * 0.48, self.h * 0.45, (120, 78, 70), 22, 90)
        for (x, y, r, col, a) in self.stars:
            self.d.ellipse([(x - r) * self.S, (y - r) * self.S, (x + r) * self.S, (y + r) * self.S], fill=rgba(col, a))
        # 暗角
        v = self.layer(); vd = ImageDraw.Draw(v)
        for i in range(12):
            a = int(6 + i * 2)
            vd.rectangle([i * 14 * self.S, i * 14 * self.S, (self.w - i * 14) * self.S, (self.h - i * 14) * self.S], outline=(0, 0, 0, a), width=14 * self.S)
        v = v.filter(ImageFilter.GaussianBlur(18 * self.S)); self.comp(v)
        self.d = ImageDraw.Draw(self.img)
    def save(self, path):
        out = self.img.convert('RGB').resize((self.w, self.h), Image.LANCZOS)
        os.makedirs(os.path.dirname(path), exist_ok=True)
        out.save(path)

# ── 通用主题绘制
def glass_card(cv, b, radius=14, elevated=False, glow=None, stroke=True):
    if glow:
        cv.glow(b.cx, b.cy, max(b.w, b.h) * 0.62, glow, 26, 26)
    sh = cv.layer(); sd = ImageDraw.Draw(sh)
    sd.rounded_rectangle([(b.x) * cv.S, (b.y + 5) * cv.S, (b.r) * cv.S, (b.b + 7) * cv.S], radius=radius * cv.S, fill=(0, 0, 0, 120))
    sh = sh.filter(ImageFilter.GaussianBlur(8 * cv.S)); cv.comp(sh)
    # 垂直渐变填充
    grad = cv.layer(); gd = ImageDraw.Draw(grad)
    top = C['glassHi'] if elevated else C['glassSoft']
    bot = rgba(C['glass'])
    mask = Image.new('L', cv.img.size, 0)
    md = ImageDraw.Draw(mask)
    md.rounded_rectangle(cv.box(b), radius=radius * cv.S, fill=255)
    grad_arr = Image.new('RGBA', grad.size, (0, 0, 0, 0))
    ga = ImageDraw.Draw(grad_arr)
    for yy in range(int(b.y * cv.S), int(b.b * cv.S)):
        t = (yy - b.y * cv.S) / max(1, (b.h * cv.S))
        col = tuple(int(top[i] + (bot[i] - top[i]) * t) for i in range(4)) if len(top) == 4 else rgba(mix(top, bot, t), 220)
        ga.line([(int(b.x * cv.S), yy), (int(b.r * cv.S), yy)], fill=col)
    grad = Image.composite(grad_arr, Image.new('RGBA', grad.size, (0, 0, 0, 0)), mask)
    cv.comp(grad)
    if stroke:
        cv.rrect(b, radius, None, rgba(C['goldDim'], 120 if not elevated else 170), 1.2)
        # 顶部高光
        hl = Box(b.x + radius, b.y + 1.2, b.w - radius * 2, 1.2)
        cv.rrect(hl, 1, rgba(C['goldBright'], 46), None)

def draw_pill(cv, x, y, text, px, fg, bg, border=None, pad_x=10, h=None, dot=None):
    h = h or px + 10
    w = cv.tw(text, px, 'medium') + pad_x * 2 + (12 if dot else 0)
    b = Box(x, y, w, h)
    cv.rrect(b, h * 0.5, bg, border, 1)
    tx = x + pad_x
    if dot:
        cv.circle(tx + 3, y + h * 0.5, 3, dot); tx += 12
    cv.text((tx, y + h * 0.5), text, px, fg, 'medium', anchor='lm', shadow=False)
    return b

def draw_primary_btn(cv, b, text, px):
    radius = b.h * 0.42
    cv.glow(b.cx, b.cy, b.h * 1.2, C['gold'], 40, 14)
    sh = cv.layer(); sd = ImageDraw.Draw(sh)
    sd.rounded_rectangle([(b.x) * cv.S, (b.y + 3) * cv.S, b.r * cv.S, (b.b + 4) * cv.S], radius=radius * cv.S, fill=(0, 0, 0, 130))
    cv.comp(sh.filter(ImageFilter.GaussianBlur(5 * cv.S)))
    # 金色渐变
    mask = Image.new('L', cv.img.size, 0); ImageDraw.Draw(mask).rounded_rectangle(cv.box(b), radius=radius * cv.S, fill=255)
    arr = Image.new('RGBA', cv.img.size, (0, 0, 0, 0)); ad = ImageDraw.Draw(arr)
    c1, c2 = (255, 226, 166), (190, 140, 64)
    for yy in range(int(b.y * cv.S), int(b.b * cv.S)):
        t = (yy - b.y * cv.S) / max(1, b.h * cv.S)
        ad.line([(int(b.x * cv.S), yy), (int(b.r * cv.S), yy)], fill=rgba(mix(c1, c2, t), 255))
    cv.comp(Image.composite(arr, Image.new('RGBA', cv.img.size, (0, 0, 0, 0)), mask))
    cv.rrect(b, radius, None, rgba(C['goldBright'], 220), 1.4)
    cv.text((b.cx, b.cy - 1), text, px, (32, 20, 48), 'medium', anchor='mm', shadow=False)
    # 右侧箭头
    ax = b.r - px * 0.9
    if b.w > cv.tw(text, px, 'medium') + px * 2.4:
        cv.text((ax, b.cy - 1), '›', px * 1.35, (80, 52, 22), 'medium', anchor='mm', shadow=False)

def draw_ghost_btn(cv, b, text, px, active=False):
    radius = b.h * 0.42
    cv.rrect(b, radius, C['glassHi'] if active else rgba(C['glass'], 210), rgba(C['gold'], 150), 1.2)
    cv.text((b.cx, b.cy - 1), text, px, C['goldBright'] if active else C['text'], 'medium', anchor='mm')

def icon_img(path, size):
    im = Image.open(path).convert('RGBA')
    # Unity GUI.color 乘色 + 暗紫蒙版（与运行时统一处理一致）
    px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            r, g, b, a = px[x, y]
            r = int(r * 0.80); g = int(g * 0.70); b = int(min(255, b * 1.00))
            px[x, y] = (r, g, b, a)
    veil = Image.new('RGBA', im.size, (26, 15, 48, 92))
    im = Image.alpha_composite(im, veil)
    return im.resize((size, size), Image.LANCZOS)

def paste_circle(cv, im, cx, cy, size, radius=None):
    radius = radius or size * 0.5
    ss = cv.S
    s = int(size * ss)
    im2 = im.resize((s, s), Image.LANCZOS)
    mask = Image.new('L', (s, s), 0)
    ImageDraw.Draw(mask).ellipse([0, 0, s - 1, s - 1], fill=255)
    cv.img.paste(im2, (int((cx - size * 0.5) * ss), int((cy - size * 0.5) * ss)), mask)
    cv.d = ImageDraw.Draw(cv.img)

def draw_world_core(cv, cx, cy, r, t=0.0, mini=False):
    """新世界核心：暗紫微光星核 + 鎏金细线环 + 四芒星芒（程序化，无蓝色兜底晶体）。"""
    cv.glow(cx, cy, r * 2.2, (124, 78, 220), 80 if not mini else 50, r * 0.9)
    cv.glow(cx, cy, r * 1.45, C['gold'], 45 if not mini else 24, r * 0.6)
    # 外圈细金线
    for k, (rr, alpha, wd) in enumerate([(r * 1.52, 70, 1.0), (r * 1.30, 130, 1.4), (r * 1.12, 85, 1.0)]):
        cv.circle(cx, cy, rr, None, rgba(C['gold'], alpha), wd)
    if not mini:
        # 刻度与四向菱星
        for i in range(24):
            a = t * 0.06 + i * math.pi / 12
            r0, r1 = r * 1.34, r * 1.41
            cv.line([(cx + math.cos(a) * r0, cy + math.sin(a) * r0), (cx + math.cos(a) * r1, cy + math.sin(a) * r1)],
                    rgba(C['gold'], 110), 1.1)
        for i in range(4):
            a = math.pi / 4 + i * math.pi / 2
            tip = r * 1.68
            side = r * 0.12
            px1, py1 = cx + math.cos(a) * tip, cy + math.sin(a) * tip
            cv.line([(cx + math.cos(a) * r * 1.08, cy + math.sin(a) * r * 1.08), (px1, py1)], rgba(C['gold'], 150), 1.4)
            cv.circle(px1, py1, side, C['goldBright'])
        # 星盘装饰虚线环
        for i in range(48):
            a = -t * 0.03 + i * math.pi / 24
            if i % 3 == 2: continue
            r0, r1 = r * 1.78, r * 1.86
            cv.line([(cx + math.cos(a) * r0, cy + math.sin(a) * r0), (cx + math.cos(a) * r1, cy + math.sin(a) * r1)],
                    rgba(C['goldDim'], 80), 1.0)
    # 暗紫核体
    for rr, col, a in [(r * 1.02, (38, 22, 76), 245), (r * 0.86, (58, 34, 112), 245), (r * 0.62, (84, 50, 160), 235)]:
        cv.circle(cx, cy, rr, rgba(col, a))
    # 核内紫晕
    cv.glow(cx, cy - r * 0.12, r * 0.72, (150, 100, 255), 85, r * 0.4)
    # 内环金线
    cv.circle(cx, cy, r * 0.98, None, rgba(C['gold'], 195), 2.2 if not mini else 1.3)
    cv.circle(cx, cy, r * 0.66, None, rgba(C['goldBright'], 130), 1.2)
    # 八瓣星纹（细金线菱形）
    for i in range(8):
        a = i * math.pi / 4 + t * 0.02
        rr = r * (0.56 if i % 2 == 0 else 0.36)
        cv.line([(cx, cy), (cx + math.cos(a) * rr, cy + math.sin(a) * rr)], rgba(C['goldBright'], 120 if i % 2 == 0 else 75), 1.0)
    # 四芒主星
    for i in range(4):
        a = i * math.pi / 2 + math.pi / 4
        tip = r * (0.50 if i % 2 == 0 else 0.34)
        cv.line([(cx, cy), (cx + math.cos(a) * tip, cy + math.sin(a) * tip)], rgba(C['goldBright'], 235), 2.4 if not mini else 1.6)
    cv.circle(cx, cy, r * 0.13, C['goldBright'])
    cv.circle(cx, cy, r * 0.055, (255, 250, 235))

def draw_star_orbits(cv, cx, cy, orbit, t=0.0):
    # 外环星盘轨道（暗紫底上的细金线 + 分段弧光）
    for rr, alpha in [(orbit * 0.72, 115), (orbit * 0.98, 95)]:
        cv.circle(cx, cy, rr, None, rgba(C['gold'], alpha), 1.3)
        cv.circle(cx, cy, rr + 2.5, None, rgba(C['purple'], 65), 4.0)
    # 外环刻度
    for i in range(72):
        a = i * math.pi / 36 + t * 0.015
        r0, r1 = orbit * 0.985, orbit * (1.02 if i % 6 == 0 else 1.008)
        cv.line([(cx + math.cos(a) * r0, cy + math.sin(a) * r0), (cx + math.cos(a) * r1, cy + math.sin(a) * r1)],
                rgba(C['gold'], 96 if i % 6 == 0 else 45), 1.0)
    # 轨道高亮弧段
    for rr, start, span, col, wd in [(orbit * 0.72, -1.15, 0.9, C['cyan'], 2.0), (orbit * 0.72, 1.7, 0.65, C['gold'], 1.8),
                                     (orbit * 0.98, 0.4, 0.8, C['gold'], 2.0), (orbit * 0.98, 2.7, 0.5, C['violet'], 2.0)]:
        cv.d.arc([(cx - rr) * cv.S, (cy - rr) * cv.S, (cx + rr) * cv.S, (cy + rr) * cv.S],
                 start=math.degrees(start), end=math.degrees(start + span), fill=rgba(col, 150), width=int(wd * cv.S))
    # 四向星点
    for a in (0, math.pi / 2, math.pi, math.pi * 1.5):
        px, py = cx + math.cos(a) * orbit * 0.98, cy + math.sin(a) * orbit * 0.98
        cv.circle(px, py, 3.2, C['goldBright'])
        cv.glow(px, py, 12, C['gold'], 80, 6)

def stage_color(stage):
    return {'solid': C['solidified'], 'proj': C['projection'], 'embryo': C['embryo']}[stage]

def draw_node(cv, cx, cy, size, icon, stage, owner, selected=False, hover=False, level='Lv.4', label=True):
    col = stage_color(stage)
    r = size * 0.5
    cv.glow(cx, cy, r * 1.6, col if selected else C['purple'], 90 if selected else 45, r * 0.7)
    # 选中外光环
    if selected:
        cv.circle(cx, cy, r + 11, None, rgba(C['goldBright'], 220), 2.6)
        cv.circle(cx, cy, r + 16, None, rgba(C['gold'], 75), 1.2)
    elif hover:
        cv.circle(cx, cy, r + 8, None, rgba(C['gold'], 130), 1.4)
    # 阶段外环
    if stage == 'solid':
        cv.circle(cx, cy, r + 5, None, rgba(col, 220), 2.0)
        cv.circle(cx, cy, r + 9, None, rgba(col, 115), 1.1)
        for i in range(4):
            a = i * math.pi / 2 + math.pi / 4
            cv.circle(cx + math.cos(a) * (r + 9), cy + math.sin(a) * (r + 9), 2.0, col)
    elif stage == 'proj':
        cv.circle(cx, cy, r + 5, None, rgba(col, 195), 1.7)
    else:
        cv.circle(cx, cy, r + 4, None, rgba(col, 125), 1.2)
    # 统一画框：暗紫玻璃圆盘 + 金线
    cv.circle(cx, cy, r, (28, 18, 54, 250), rgba(C['gold'], 190), 1.6)
    cv.circle(cx, cy, r - 3, None, rgba(C['goldFaint'], 110), 1.0)
    # 图标统一降饱和 + 暗紫罩
    im = icon_img(icon, int(size * 0.84))
    paste_circle(cv, im, cx, cy, size * 0.78)
    # 内圈投影罩
    cv.circle(cx, cy, r - 4, None, rgba((18, 10, 34), 110), 3.0)
    # 右上阶段点
    dx, dy = cx + r * 0.72, cy - r * 0.72
    cv.circle(dx, dy, 4.2, col, rgba(C['bgTop'], 255), 1.2)
    if label:
        text = f'{owner} · {level}'
        px = clamp(size * 0.30, 12, 15) * cv.u
        tw = cv.tw(text, px, 'medium')
        bw = tw + 18
        bh = px + 12
        by = cy + r + (16 if selected else 12)
        bx = cx - bw * 0.5
        cv.rrect(Box(bx, by, bw, bh), bh * 0.5, rgba((16, 10, 32), 210) if not selected else rgba((52, 34, 26), 235),
                 rgba(C['goldBright'], 190) if selected else rgba(C['goldDim'], 110), 1.0)
        cv.text((cx, by + bh * 0.5 - 0.5), text, px, C['goldBright'] if selected else C['body'], 'medium', anchor='mm', shadow=False)

def draw_close(cv, b):
    cv.glow(b.cx, b.cy, b.w * 1.15, (160, 110, 60), 28, 12)
    cv.circle(b.cx, b.cy, b.w * 0.5, rgba((30, 20, 48), 235), rgba(C['gold'], 185), 1.4)
    cv.circle(b.cx, b.cy, b.w * 0.5 - 3, None, rgba(C['goldFaint'], 95), 1.0)
    s = b.w * 0.16
    cv.line([(b.cx - s, b.cy - s), (b.cx + s, b.cy + s)], C['text'], 2.2)
    cv.line([(b.cx - s, b.cy + s), (b.cx + s, b.cy - s)], C['text'], 2.2)

def draw_header(cv, title, stats, emblem=True):
    L = cv.L; hb = L['header']; u = cv.u
    glass_card(cv, hb, radius=16, elevated=True, glow=None)
    # 标题栏底部金线
    ly = hb.b - 1
    grad = cv.layer(); gd = ImageDraw.Draw(grad); W = cv.img.width
    for x in range(int((hb.x + 18) * cv.S), int((hb.r - 18) * cv.S)):
        t = (x / cv.S - hb.x) / hb.w
        a = int(130 * math.sin(math.pi * clamp(t, 0, 1)))
        gd.line([(x, ly * cv.S), (x, ly * cv.S + cv.S)], fill=rgba(C['gold'], a))
    cv.comp(grad)
    if L['emblem'] and emblem:
        eb = L['emblem']
        cv.circle(eb.cx, eb.cy, eb.w * 0.5, rgba((24, 14, 46), 235), rgba(C['gold'], 180), 1.6)
        draw_world_core(cv, eb.cx, eb.cy, eb.w * 0.27, mini=True)
    tb = L['title']
    cv.text((tb.x, tb.cy), title, L['title_px'], (248, 235, 208), 'serif', anchor='lm')
    if L['stats'] and stats:
        x = L['stats'].x
        px = clamp(13 * u, 11, 15)
        y = L['stats'].y
        for txt, col, dot in stats:
            b = draw_pill(cv, x, y, txt, px, col, rgba((28, 18, 50), 200), rgba(C['goldDim'], 100), pad_x=9, h=L['stats'].h, dot=dot)
            x = b.r + 8 * u
            if x > L['stats'].r - 40: break
    draw_close(cv, L['close'])

def draw_hud_mock(cv, hud):
    """仅用于预览标明原版左上角演武/决斗按钮位置，新标题栏完全避让。"""
    if not hud: return
    cv.rrect(hud, 8, rgba((14, 12, 20), 150), rgba((120, 110, 100), 120), 1.0)
    cv.text((hud.cx, hud.y + hud.h * 0.16), 'PC input', 9 * cv.u, (220, 220, 220), 'sans', anchor='mm', shadow=False)
    for i, s in enumerate(['演武', '决斗']):
        b = Box(hud.x + 5, hud.y + hud.h * 0.34 + i * (hud.h * 0.30), hud.w - 10, hud.h * 0.25)
        cv.rrect(b, 4, rgba((48, 40, 30), 220), rgba((150, 130, 90), 150), 1)
        cv.text((b.cx, b.cy), s, 12 * cv.u, (240, 225, 190), 'medium', anchor='mm', shadow=False)

def draw_tabs(cv, active, labels):
    L = cv.L; u = cv.u; px = clamp(16 * u, 13, 18)
    for i, cell in enumerate(L['tab_cells']):
        on = i == active
        if on:
            cv.glow(cell.cx, cell.cy, cell.w * 0.66, C['gold'], 30, 16)
            cv.rrect(cell, 12, rgba((66, 44, 86), 245), rgba(C['goldBright'], 215), 1.6)
            cv.rrect(Box(cell.x + cell.w * 0.22, cell.y + 2, cell.w * 0.56, 2.2), 1, C['goldBright'])
        else:
            cv.rrect(cell, 12, rgba((22, 15, 42), 180), rgba(C['goldDim'], 75), 1.0)
        # 菱形页签图标（用 polygon 画菱形）
        dcx, dcy = cell.x + 16 * u, cell.cy
        ds = 5.2 * u
        col = C['goldBright'] if on else C['muted']
        cv.d.polygon([((dcx) * cv.S, (dcy - ds) * cv.S), ((dcx + ds) * cv.S, dcy * cv.S),
                      (dcx * cv.S, (dcy + ds) * cv.S), ((dcx - ds) * cv.S, dcy * cv.S)],
                     fill=rgba(col, 255 if on else 190))
        tx = cell.x + 28 * u
        cv.text((tx, cell.cy - 1), labels[i], px, C['goldBright'] if on else C['body'], 'medium', anchor='lm', shadow=False)

def draw_dock(cv, primary, secondary=None):
    L = cv.L; u = cv.u
    cv.rrect(L['dock'], 14, rgba((20, 13, 38), 195), rgba(C['goldDim'], 110), 1.0)
    px = clamp(17 * u, 13, 19)
    if secondary:
        draw_ghost_btn(cv, L['dock_secondary'], secondary, px)
    draw_primary_btn(cv, L['dock_primary'], primary, px)

def draw_panel_shell(cv):
    L = cv.L
    glass_card(cv, L['panel'], radius=18, elevated=False)

def panel_bottom_fade(cv):
    L = cv.L; pc = L['panel_content']
    fh = 26 * cv.u
    lay = cv.layer(); ld = ImageDraw.Draw(lay)
    for i in range(int(fh * cv.S)):
        a = int(230 * (i / max(1, fh * cv.S)) ** 1.5)
        yy = (pc.b - fh) * cv.S + i
        ld.line([(pc.x * cv.S, yy), (pc.r * cv.S, yy)], fill=rgba((20, 13, 38), a))
    cv.comp(lay)

# ── 世界页
def make_world(path, sw=2400, sh=1080, nodes=True, hud=None):
    cv = Canvas(sw, sh, hud, page=0); cv.bg(); L = cv.L; u = cv.u
    draw_hud_mock(cv, hud)
    if nodes:
        draw_header(cv, '世界主维度空间', [('天幕壁障 94%', C['success'], C['success']), ('次级空间 5 处', C['body'], C['gold']), ('不稳 1 处', C['danger'], C['danger']), ('在域修者 26 人', C['body'], C['violet'])])
    else:
        draw_header(cv, '世界主维度空间', [('天幕壁障 100%', C['success'], C['success']), ('次级空间 0 处', C['body'], C['gold']), ('在域修者 0 人', C['body'], C['violet'])])
    # 舞台背景晕
    inner = L['stage_inner']; cx, cy = L['ring_cx'], L['ring_cy']; orbit = L['orbit']
    cv.glow(cx, cy, orbit * 1.65, (92, 58, 176), 60, orbit * 0.55)
    cv.glow(cx, cy, orbit * 1.15, C['gold'], 22, orbit * 0.45)
    draw_star_orbits(cv, cx, cy, orbit)
    draw_world_core(cv, cx, cy, L['core_r'])
    if nodes:
        # 3 个内环 + 2 个外环，避开右下 Dock 方向
        data = [
            (-2.42, 0.72, 62, 'sprite_001.png', 'solid', '青岚', 'Lv.4', False, False),
            (-0.20, 0.72, 58, 'sprite_007.png', 'proj', '玄霄', 'Lv.2', True, False),
            (1.18, 0.72, 56, 'sprite_136.png', 'embryo', '白露', 'Lv.1', False, False),
            (2.42, 0.98, 52, 'sprite_137.png', 'proj', '赤霄', 'Lv.2', False, False),
            (-1.28, 0.98, 52, 'sprite_145.png', 'solid', '云崖子', 'Lv.3', False, True),
        ]
        for ang, rf, size, icon, stage, owner, lv, sel, hov in data:
            nx, ny = cx + math.cos(ang) * orbit * rf, cy + math.sin(ang) * orbit * rf
            draw_node(cv, nx, ny, size, os.path.join(ICON_DIR, icon), stage, owner, selected=sel, hover=hov, level=lv)
    else:
        draw_empty_card(cv, '世上尚无 11 阶修者开辟次级空间。\n突破 11 阶时，夹层会为其撬开第一块立足之地。')
    # 左侧面板
    draw_panel_shell(cv); draw_world_panel(cv, nodes); panel_bottom_fade(cv)
    draw_tabs(cv, 0, ['主维度空间', '空间详情', '空间操作'])
    draw_dock(cv, '查看选中单位的空间')
    # 预览专用标注：旧兜底蓝晶 → 新世界核心
    draw_core_compare_callout(cv)
    cv.save(path)

def draw_empty_card(cv, text):
    b = cv.L['empty']; u = cv.u
    glass_card(cv, b, radius=18, elevated=True, glow=C['gold'])
    # 顶部小星环图标
    cx, cy = b.cx, b.y + 42 * u
    cv.circle(cx, cy, 20 * u, rgba((38, 25, 66), 235), rgba(C['gold'], 170), 1.3)
    draw_world_core(cv, cx, cy, 9 * u, mini=True)
    px = clamp(17 * u, 14, 19)
    lines = text.split('\n')
    y = cy + 34 * u
    for ln in lines:
        for sub in cv.wrap(ln, px, b.w - 36 * u):
            cv.text((b.cx, y), sub, px, C['body'], 'sans', anchor='mm', shadow=False); y += px * 1.55

def draw_card_title(cv, x, y, text):
    u = cv.u; px = clamp(17 * u, 13, 18)
    cv.text((x, y), text, px, C['goldBright'], 'medium', shadow=False)

def draw_world_panel(cv, nodes):
    L = cv.L; pc = L['panel_content']; u = cv.u; x, w = pc.x, pc.w; y = pc.y
    # 卡片 A：天幕稳定度
    ca = Box(x, y, w, 120 * u); glass_card(cv, ca, radius=14, elevated=True)
    draw_card_title(cv, ca.x + 16 * u, ca.y + 13 * u, '天幕壁障稳定度')
    veil = 94 if nodes else 100
    cv.text((ca.x + 16 * u, ca.y + 51 * u), f'{veil}%', 34 * u, C['goldBright'], 'serif', anchor='lm')
    status = '天幕稳固' if veil >= 90 else '天幕稀薄'
    stw = cv.tw(status, 12 * u, 'medium') + 26
    draw_pill(cv, ca.r - 16 * u - stw, ca.y + 38 * u, status, 12 * u, C['success'] if veil >= 90 else C['danger'],
              rgba((28, 54, 46), 200), rgba(C['success'], 120), pad_x=9, h=22 * u, dot=C['success'] if veil >= 90 else C['danger'])
    # 进度条
    bx, by, bw, bh = ca.x + 16 * u, ca.y + 76 * u, ca.w - 32 * u, 5 * u
    cv.rrect(Box(bx, by, bw, bh), bh / 2, rgba((18, 11, 34), 230))
    cv.rrect(Box(bx, by, bw * veil / 100.0, bh), bh / 2, C['gold'])
    cv.glow(bx + bw * veil / 100.0, by + bh / 2, 10 * u, C['gold'], 80, 5)
    px = clamp(12.5 * u, 10.5, 14)
    cv.text((ca.x + 16 * u, ca.y + 91 * u), '每有一处空间不稳，每年 −2；全域平稳每年 +2', px, C['muted'], 'sans', shadow=False)
    y = ca.b + 12 * u
    # 卡片 B：三枚统计格
    cb = Box(x, y, w, 104 * u); glass_card(cv, cb, radius=14)
    stats = [(('5' if nodes else '0') + ' 处', '已注册的次级空间', C['goldBright']),
             (('1' if nodes else '0') + ' 处', '不稳', C['danger'] if nodes else C['success']),
             (('26' if nodes else '0') + ' 人', '在域修者', C['goldBright'])]
    tw = (cb.w - 28 * u) / 3
    for i, (val, lab, col) in enumerate(stats):
        tx = cb.x + 14 * u + i * tw
        if i: cv.line([(tx - 2 * u, cb.y + 20 * u), (tx - 2 * u, cb.b - 20 * u)], rgba(C['goldFaint'], 90), 1)
        cv.text((tx + tw * 0.5, cb.y + 33 * u), val, 25 * u, col, 'serif', anchor='mm', shadow=False)
        cv.text((tx + tw * 0.5, cb.y + 70 * u), lab, 11.5 * u, C['muted'], 'sans', anchor='mm', shadow=False)
    y = cb.b + 12 * u
    # 卡片 C：节点列表 / 阶段图例
    rows = [('青岚', '固化小世界', 4, 'stable', 'sprite_001.png', 'solid', True),
            ('玄霄', '维度投影', 2, 'stable', 'sprite_007.png', 'proj', True),
            ('白露', '维度雏形', 1, 'unstable', 'sprite_136.png', 'embryo', False),
            ('赤霄', '维度投影', 2, 'stable', 'sprite_137.png', 'proj', True),
            ('云崖子', '固化小世界', 3, 'stable', 'sprite_145.png', 'solid', True)] if nodes else []
    if nodes:
        list_h = 44 * u + len(rows) * 60 * u + 8 * u
        cc = Box(x, y, w, list_h); glass_card(cv, cc, radius=14)
        draw_card_title(cv, cc.x + 16 * u, cc.y + 12 * u, '星域节点')
        cv.text((cc.r - 16 * u, cc.y + 14 * u), '点击选择', 11 * u, C['muted'], 'sans', anchor='ra', shadow=False)
        ry = cc.y + 40 * u
        for (owner, stage, lv, state, icon, st, sel) in rows:
            rb = Box(cc.x + 8 * u, ry, cc.w - 16 * u, 54 * u)
            if sel:
                cv.rrect(rb, 11, rgba((64, 44, 72), 220), rgba(C['gold'], 150), 1.2)
                cv.rrect(Box(rb.x, rb.y + 10 * u, 3 * u, rb.h - 20 * u), 1.5, C['goldBright'])
            else:
                cv.rrect(rb, 11, rgba((26, 18, 48), 140), rgba(C['goldFaint'], 55), 1.0)
            # 圆形图标统一处理
            ix, iy = rb.x + 28 * u, rb.cy
            cv.circle(ix, iy, 19 * u, (26, 17, 50, 245), rgba(stage_color(st), 190), 1.6)
            paste_circle(cv, icon_img(os.path.join(ICON_DIR, icon), int(30 * u)), ix, iy, 28 * u)
            cv.text((rb.x + 56 * u, rb.y + 17 * u), owner, 15.5 * u, C['text'], 'medium', anchor='lm', shadow=False)
            cv.text((rb.x + 56 * u, rb.y + 36 * u), stage, 11.5 * u, C['muted'], 'sans', anchor='lm', shadow=False)
            # 右侧状态 + 等级
            stcol = C['success'] if state == 'stable' else C['danger']
            cv.circle(rb.r - 16 * u, rb.y + 18 * u, 3.4 * u, stcol)
            cv.text((rb.r - 25 * u, rb.y + 18 * u), '稳定' if state == 'stable' else '不稳', 11 * u, stcol, 'sans', anchor='rm', shadow=False)
            cv.text((rb.r - 16 * u, rb.y + 37 * u), f'Lv.{lv}', 12.5 * u, C['gold'], 'medium', anchor='rm', shadow=False)
            ry += 60 * u
        y = cc.b + 14 * u
    else:
        # 阶段图例卡（三阶段）
        legend = [('维度雏形', 'embryo', '只供自己受用，维持费长年挂账。'),
                  ('维度投影', 'proj', '可由 11 阶居民共修，开始直面风险。'),
                  ('固化小世界', 'solid', '可定居居民、孕育能量生命。')]
        lh = 44 * u + len(legend) * 46 * u + 8 * u
        cc = Box(x, y, w, lh); glass_card(cv, cc, radius=14)
        draw_card_title(cv, cc.x + 16 * u, cc.y + 12 * u, '空间形态 · 图例')
        ly = cc.y + 40 * u
        for name, st, desc in legend:
            col = stage_color(st)
            cv.circle(cc.x + 28 * u, ly + 23 * u, 11 * u, (26, 17, 50, 245), rgba(col, 220), 1.8)
            cv.circle(cc.x + 28 * u, ly + 23 * u, 4.5 * u, col)
            cv.text((cc.x + 50 * u, ly + 15 * u), name, 14 * u, C['goldBright'], 'medium', anchor='lm', shadow=False)
            cv.text((cc.x + 50 * u, ly + 33 * u), desc, 11.5 * u, C['muted'], 'sans', anchor='lm', shadow=False)
            ly += 46 * u
        y = cc.b + 14 * u
    # 留白处星图纹（保证面板下半不空）
    remain = pc.b - y
    if remain > 70 * u:
        hb = 56 * u
        hy = pc.b - hb
        cv.rrect(Box(x, hy, w, hb), 14, rgba((18, 12, 34), 145), rgba(C['goldFaint'], 60), 1)
        cv.text((x + 16 * u, hy + 15 * u), '点位提示', 11 * u, C['goldDim'], 'medium', shadow=False)
        cv.text((x + 16 * u, hy + 34 * u), '点选星盘上的空间节点查看详情', 11 * u, C['muted'], 'sans', shadow=False)
        # 若还有更多留白，画星座纹
        if remain > 150 * u:
            rnd = random.Random(7); top_y = y + 8 * u; bottom_y = hy - 14 * u; H = bottom_y - top_y
            pts = [(x + w * (0.10 + 0.80 * i / 6), top_y + H * (0.18 + 0.62 * rnd.random())) for i in range(7)]
            for i in range(6):
                cv.line([pts[i], pts[i + 1]], rgba(C['goldDim'], 55), 1.0)
            for (px_, py_) in pts:
                cv.glow(px_, py_, 12 * u, C['gold'], 45, 7)
                cv.circle(px_, py_, 2.2 * u, rgba(C['goldBright'], 150))
            cv.text((x + w * 0.5, top_y + H * 0.5), '星图待启', 13 * u, rgba(C['goldDim'], 170), 'serif', anchor='mm', shadow=False)
    else:
        # 只有小留白：底部一行提示
        hy = min(pc.b - 54 * u, y)
        cv.rrect(Box(x, hy, w, 52 * u), 12, rgba((18, 12, 34), 150), rgba(C['goldFaint'], 55), 1)
        cv.text((x + 16 * u, hy + 14 * u), '点位提示', 11 * u, C['goldDim'], 'medium', shadow=False)
        cv.text((x + 16 * u, hy + 31 * u), '点选星盘上的空间节点查看详情', 11 * u, C['muted'], 'sans', shadow=False)

def draw_core_compare_callout(cv):
    """预览专用：旧兜底蓝晶 → 新世界核心（实机窗口不含该标注）。"""
    L = cv.L; u = cv.u; st = L['stage']
    # 左下角标注卡（避开 Dock）
    b = Box(st.x + 14 * u, st.b - 78 * u, 356 * u, 60 * u)
    cv.rrect(b, 14, rgba((14, 9, 28), 205), rgba(C['goldDim'], 120), 1.0)
    old = Image.open(FALLBACK).convert('RGBA').resize((int(38 * u), int(38 * u)), Image.LANCZOS)
    cv.img.alpha_composite(old, (int((b.x + 12 * u) * cv.S), int((b.y + 11 * u) * cv.S)))
    cv.d = ImageDraw.Draw(cv.img)
    cv.circle(b.x + 31 * u, b.y + 30 * u, 23 * u, None, rgba(C['danger'], 150), 1.2)
    cv.line([(b.x + 12 * u, b.y + 49 * u), (b.x + 50 * u, b.y + 11 * u)], rgba(C['danger'], 140), 1.4)
    cv.text((b.x + 62 * u, b.y + 30 * u), '→', 19 * u, C['gold'], 'medium', anchor='mm', shadow=False)
    draw_world_core(cv, b.x + 96 * u, b.y + 30 * u, 13 * u, mini=True)
    cv.text((b.x + 120 * u, b.y + 18 * u), '旧兜底蓝晶 → 新世界核心', 13 * u, C['goldBright'], 'medium', anchor='lm', shadow=False)
    cv.text((b.x + 120 * u, b.y + 39 * u), '预览对比标注 · 实机不显示', 10.5 * u, C['muted'], 'sans', anchor='lm', shadow=False)

# ── 详情 & 操作页
SAMPLE = dict(owner='青岚', stage='固化小世界', stage_key='solid', level=4, size=96, energy=18420, mult=1.60, actual=1.60,
              upkeep=420, income=640, veil=94, residents=['玄霄', '赤霄', '白露', '云崖子'], banned=['墨尘'],
              eligible=['苏晚', '陆沉'])

def draw_portrait_stage(cv, space, compact=False):
    L = cv.L; u = cv.u; cx, cy = L['ring_cx'], L['ring_cy']; orbit = L['orbit']
    cv.glow(cx, cy, orbit * 1.45, (92, 58, 176), 60, orbit * 0.5)
    cv.glow(cx, cy, orbit * 1.05, C['gold'], 28, orbit * 0.4)
    # 装饰双环
    cv.circle(cx, cy, orbit * 0.92, None, rgba(C['gold'], 105), 1.3)
    cv.circle(cx, cy, orbit * 0.78, None, rgba(C['goldDim'], 80), 1.0)
    for i in range(48):
        a = i * math.pi / 24
        r0, r1 = orbit * 0.92, orbit * (0.95 if i % 6 == 0 else 0.935)
        cv.line([(cx + math.cos(a) * r0, cy + math.sin(a) * r0), (cx + math.cos(a) * r1, cy + math.sin(a) * r1)],
                rgba(C['gold'], 75 if i % 6 == 0 else 40), 1.0)
    # 大节点（统一画框 + 图标）
    size = min(orbit * 0.72, 150 * u)
    r = size * 0.5
    col = stage_color(space['stage_key'])
    cv.glow(cx, cy, r * 1.9, col, 70, r * 0.7)
    cv.circle(cx, cy, r + 14, None, rgba(col, 200), 2.2)
    cv.circle(cx, cy, r + 22, None, rgba(col, 90), 1.1)
    cv.circle(cx, cy, r, (28, 18, 54, 250), rgba(C['goldBright'], 210), 2.0)
    cv.circle(cx, cy, r - 5, None, rgba(C['goldFaint'], 120), 1.0)
    paste_circle(cv, icon_img(os.path.join(ICON_DIR, 'sprite_001.png'), int(size * 0.78)), cx, cy, size * 0.76)
    # 四向菱星
    for i in range(4):
        a = i * math.pi / 2 + math.pi / 4
        px_, py_ = cx + math.cos(a) * (r + 14), cy + math.sin(a) * (r + 14)
        cv.circle(px_, py_, 3.0 * u, col)
    # 标题胶囊
    title = f"{space['owner']}的{space['stage']}"
    tw = cv.tw(title, 20 * u, 'medium') + 40 * u
    tb = Box(cx - tw * 0.5, cy + r + 42 * u, tw, 36 * u)
    cv.rrect(tb, 18 * u, rgba((20, 13, 38), 220), rgba(col, 150), 1.2)
    cv.text((cx, tb.cy - 1), title, 20 * u, C['goldBright'], 'medium', anchor='mm', shadow=False)
    cv.text((cx, tb.b + 20 * u), f"Lv.{space['level']} · 疆域 {space['size']} 格 · 总倍率 {space['mult']:.2f}x", 12.5 * u, C['body'], 'sans', anchor='mm', shadow=False)

def draw_detail_panel(cv, space):
    L = cv.L; pc = L['panel_content']; u = cv.u; x, w = pc.x, pc.w; y = pc.y
    # 卡片 A：空间档案
    ca = Box(x, y, w, 208 * u); glass_card(cv, ca, radius=14, elevated=True, glow=stage_color(space['stage_key']))
    ix, iy = ca.x + 48 * u, ca.y + 44 * u
    col = stage_color(space['stage_key'])
    cv.circle(ix, iy, 28 * u, (26, 17, 50, 245), rgba(col, 220), 2.0)
    cv.circle(ix, iy, 33 * u, None, rgba(col, 95), 1.0)
    paste_circle(cv, icon_img(os.path.join(ICON_DIR, 'sprite_001.png'), int(42 * u)), ix, iy, 40 * u)
    cv.text((ca.x + 90 * u, ca.y + 24 * u), f"{space['owner']}的{space['stage']}", 21 * u, C['goldBright'], 'medium', anchor='lm', shadow=False)
    draw_pill(cv, ca.x + 90 * u, ca.y + 42 * u, space['stage'], 11.5 * u, C['goldBright'], rgba((66, 44, 26), 220), rgba(C['gold'], 150), pad_x=9, h=21 * u, dot=col)
    cv.text((ca.x + 16 * u, ca.y + 92 * u), '空间之主', 11.5 * u, C['goldDim'], 'medium', shadow=False)
    cv.text((ca.x + 16 * u, ca.y + 112 * u), f"{space['owner']} · 13 阶", 13.5 * u, C['body'], 'sans', shadow=False)
    desc = '投影由虚转实，成为能长期定居居民、孕育能量生命、独立运转且抗打击更强的固化小世界。主人陨落后可由 13 阶居民承继，无人承继则苦撑两年后崩解。'
    cv.paragraph(ca.x + 16 * u, ca.y + 140 * u, desc, 12.5 * u, C['muted'], ca.w - 32 * u, lh=18.5 * u, max_lines=3)
    y = ca.b + 11 * u
    # 卡片 B：指标 2×3
    metrics = [('空间等级', f"Lv.{space['level']}", C['goldBright']), ('疆域直径', f"{space['size']} 格", C['text']),
               ('空间能量', f"{space['energy']}", C['cyan']), ('修炼总倍率', f"{space['mult']:.2f}x", C['goldBright']),
               ('年度维持费', f"{space['upkeep']}", C['danger']), ('年度收入', f"{space['income']}", C['success'])]
    rows = 3; cell_h = 56 * u; cb = Box(x, y, w, 22 * u + rows * cell_h + 10 * u); glass_card(cv, cb, radius=14)
    cw = (cb.w - 28 * u) / 2
    for i, (lab, val, colv) in enumerate(metrics):
        r_i, c_i = divmod(i, 2)
        mx = cb.x + 14 * u + c_i * cw
        my = cb.y + 12 * u + r_i * cell_h
        if c_i == 1: cv.line([(mx - 4 * u, my + 8 * u), (mx - 4 * u, my + cell_h - 10 * u)], rgba(C['goldFaint'], 85), 1)
        if r_i > 0: cv.line([(mx, my - 1 * u), (mx + cw - 12 * u, my - 1 * u)], rgba(C['goldFaint'], 60), 1)
        cv.text((mx + 6 * u, my + 12 * u), lab, 11.5 * u, C['muted'], 'sans', anchor='lm', shadow=False)
        cv.text((mx + cw - 18 * u, my + 12 * u), val, 16 * u, colv, 'medium', anchor='rm', shadow=False)
    y = cb.b + 11 * u
    # 卡片 C：状态横幅
    sb = Box(x, y, w, 46 * u); glass_card(cv, sb, radius=12, stroke=False)
    cv.rrect(sb, 12, rgba((24, 54, 44), 205), rgba(C['success'], 130), 1.1)
    cv.circle(sb.x + 20 * u, sb.cy, 5 * u, C['success']); cv.glow(sb.x + 20 * u, sb.cy, 12 * u, C['success'], 70, 6)
    cv.text((sb.x + 36 * u, sb.cy - 1), '能量充足，空间运转平稳', 13.5 * u, C['success'], 'medium', anchor='lm', shadow=False)
    y = sb.b + 11 * u
    # 卡片 D：居民
    res_h = 44 * u + len(space['residents']) * 48 * u + 12 * u
    rd = Box(x, y, w, res_h); glass_card(cv, rd, radius=14)
    draw_card_title(cv, rd.x + 16 * u, rd.y + 12 * u, '居民')
    cv.text((rd.r - 16 * u, rd.y + 14 * u), '4 / 6', 12 * u, C['gold'], 'medium', anchor='ra', shadow=False)
    ry = rd.y + 40 * u
    for name in space['residents']:
        rb = Box(rd.x + 10 * u, ry, rd.w - 20 * u, 42 * u)
        cv.rrect(rb, 10, rgba((26, 18, 48), 135), rgba(C['goldFaint'], 50), 1.0)
        cv.circle(rb.x + 20 * u, rb.cy, 11 * u, (34, 24, 60), rgba(C['goldDim'], 150), 1.2)
        cv.text((rb.x + 20 * u, rb.cy), '修', 10 * u, C['goldBright'], 'medium', anchor='mm', shadow=False)
        cv.text((rb.x + 40 * u, rb.cy - 1), name, 14 * u, C['text'], 'medium', anchor='lm', shadow=False)
        cv.text((rb.x + 96 * u, rb.cy - 1), '11 阶 · 超能能量 3120', 10.8 * u, C['muted'], 'sans', anchor='lm', shadow=False)
        # 小按钮
        for j, (txt, colbtn) in enumerate([('移除', C['muted']), ('封禁', C['danger'])]):
            bw = 40 * u; bxx = rb.r - 8 * u - (2 - j) * (bw + 5 * u)
            bb = Box(bxx, rb.cy - 11 * u, bw, 22 * u)
            cv.rrect(bb, 7 * u, rgba((34, 22, 54), 200), rgba(colbtn, 95), 1.0)
            cv.text((bb.cx, bb.cy - 1), txt, 10.5 * u, colbtn, 'medium', anchor='mm', shadow=False)
        ry += 48 * u
    y = rd.b + 11 * u
    # 卡片 E：封禁名单
    bd = Box(x, y, w, 84 * u); glass_card(cv, bd, radius=14)
    draw_card_title(cv, bd.x + 16 * u, bd.y + 12 * u, '封禁名单')
    rb = Box(bd.x + 10 * u, bd.y + 38 * u, bd.w - 20 * u, 36 * u)
    cv.rrect(rb, 9, rgba((26, 18, 48), 135), rgba(C['goldFaint'], 45), 1.0)
    cv.text((rb.x + 14 * u, rb.cy - 1), '墨尘', 13 * u, C['body'], 'medium', anchor='lm', shadow=False)
    bb = Box(rb.r - 54 * u, rb.cy - 11 * u, 44 * u, 22 * u)
    cv.rrect(bb, 7 * u, rgba((34, 22, 54), 200), rgba(C['gold'], 110), 1.0)
    cv.text((bb.cx, bb.cy - 1), '解封', 10.5 * u, C['gold'], 'medium', anchor='mm', shadow=False)
    y = bd.b + 11 * u
    # 卡片 F：可邀请
    if y + 88 * u <= pc.b:
        ed = Box(x, y, w, 86 * u); glass_card(cv, ed, radius=14)
        draw_card_title(cv, ed.x + 16 * u, ed.y + 12 * u, '可邀请的 11 阶以上修者（2）')
        for i, name in enumerate(space['eligible']):
            rb = Box(ed.x + 10 * u + i * (ed.w - 20 * u) / 2, ed.y + 38 * u, (ed.w - 26 * u) / 2, 36 * u)
            cv.rrect(rb, 9, rgba((26, 18, 48), 135), rgba(C['goldFaint'], 45), 1.0)
            cv.text((rb.x + 12 * u, rb.cy - 1), name, 13 * u, C['body'], 'medium', anchor='lm', shadow=False)
            bb = Box(rb.r - 50 * u, rb.cy - 11 * u, 42 * u, 22 * u)
            cv.rrect(bb, 7 * u, rgba((50, 34, 24), 230), rgba(C['goldBright'], 170), 1.0)
            cv.text((bb.cx, bb.cy - 1), '邀请', 10.5 * u, C['goldBright'], 'medium', anchor='mm', shadow=False)

def make_detail(path, sw=2400, sh=1080, hud=None):
    cv = Canvas(sw, sh, hud, page=1); cv.bg(); u = cv.u
    draw_hud_mock(cv, hud)
    draw_header(cv, '世界主维度空间', [('天幕壁障 94%', C['success'], C['success']), ('次级空间 5 处', C['body'], C['gold']), ('在域修者 26 人', C['body'], C['violet'])])
    draw_portrait_stage(cv, SAMPLE)
    draw_panel_shell(cv); draw_detail_panel(cv, SAMPLE); panel_bottom_fade(cv)
    draw_tabs(cv, 1, ['主维度空间', '空间详情', '空间操作'])
    draw_dock(cv, '空间操作', '返回星盘')
    cv.save(path)

def draw_actions_panel(cv, space):
    L = cv.L; pc = L['panel_content']; u = cv.u; x, w = pc.x, pc.w; y = pc.y
    actions = [
        ('01', '空间充能', f"由空间之主 {space['owner']} 献出 240 点超能能量，换得 480 点空间能量（现余 {space['energy']}）。等级越高，一次充能越贵。", '执行', True, C['cyan']),
        ('02', '空间升级', f"耗 18000 空间能量升至 Lv.{space['level'] + 1}：疆域 +20 格、总倍率 +0.2、维持费上涨。当前 Lv.{space['level']} · 总倍率 {space['mult']:.2f}x · 维持费 {space['upkeep']}/年。", '执行', True, C['gold']),
        ('03', '调配基础倍率', f"基础倍率 1.6x（0.5~3.0 循环调整，仅空间之主可调）。总倍率 {space['mult']:.2f}x · 维持费 {space['upkeep']}/年；倍率越高，维持费越贵。", '执行', True, C['violet']),
        ('04', '孕育能量生命', f"固化小世界专属：耗 50000 空间能量，为主人孕育同源能量生命护持三年（攻伐/体魄/身法强化）。当前空间能量 {space['energy']}。", '执行', False, C['success']),
    ]
    card_h = 148 * u
    for i, (num, title, desc, btn, enabled, col) in enumerate(actions):
        cb = Box(x, y, w, card_h)
        glass_card(cv, cb, radius=14, elevated=(i == 1), glow=col if i == 1 else None)
        # 左侧序号徽章
        bcx, bcy = cb.x + 34 * u, cb.y + 34 * u
        cv.circle(bcx, bcy, 18 * u, rgba((28, 18, 50), 240), rgba(col, 170), 1.3)
        cv.text((bcx, bcy - 1), num, 12.5 * u, col, 'serif', anchor='mm', shadow=False)
        cv.text((cb.x + 62 * u, cb.y + 25 * u), title, 18.5 * u, C['goldBright'], 'medium', anchor='lm', shadow=False)
        desc_y = cb.y + 46 * u
        if not enabled:
            draw_pill(cv, cb.x + 62 * u, cb.y + 41 * u, '需 13 阶「固化小世界」才能孕育能量生命', 10.5 * u, C['muted'], rgba((40, 28, 60), 200), rgba(C['goldFaint'], 80), pad_x=8, h=21 * u)
            desc_y = cb.y + 70 * u
        cv.paragraph(cb.x + 62 * u, desc_y, desc, 12.3 * u, C['body'] if enabled else C['muted'], cb.w - 78 * u - 96 * u, lh=17.5 * u, max_lines=4)
        # 右下执行按钮
        bb = Box(cb.r - 96 * u, cb.b - 36 * u, 78 * u, 26 * u)
        if enabled:
            cv.rrect(bb, 13 * u, rgba((74, 50, 24), 220), rgba(C['goldBright'], 190), 1.1)
            cv.text((bb.cx, bb.cy - 1), btn, 12 * u, C['goldBright'], 'medium', anchor='mm', shadow=False)
        else:
            cv.rrect(bb, 13 * u, rgba((26, 20, 38), 200), rgba(C['muted'], 80), 1.0)
            cv.text((bb.cx, bb.cy - 1), btn, 12 * u, C['muted'], 'medium', anchor='mm', shadow=False)
        y += card_h + 11 * u
    # 操作即时生效的星图收尾（若还有余白）
    remain = pc.b - y
    if remain > 70 * u:
        hy = pc.b - 52 * u
        cv.rrect(Box(x, hy, w, 50 * u), 12, rgba((18, 12, 34), 150), rgba(C['goldFaint'], 55), 1)
        cv.text((x + 16 * u, hy + 14 * u), '空间操作', 11 * u, C['goldDim'], 'medium', shadow=False)
        cv.text((x + 16 * u, hy + 31 * u), '执行后结果即时写入空间档案', 11 * u, C['muted'], 'sans', shadow=False)

def make_actions(path, sw=2400, sh=1080, hud=None):
    cv = Canvas(sw, sh, hud, page=2); cv.bg(); u = cv.u
    draw_hud_mock(cv, hud)
    draw_header(cv, '世界主维度空间', [('天幕壁障 94%', C['success'], C['success']), ('次级空间 5 处', C['body'], C['gold']), ('在域修者 26 人', C['body'], C['violet'])])
    draw_portrait_stage(cv, SAMPLE)
    draw_panel_shell(cv); draw_actions_panel(cv, SAMPLE); panel_bottom_fade(cv)
    draw_tabs(cv, 2, ['主维度空间', '空间详情', '空间操作'])
    draw_dock(cv, '返回星盘', '空间详情')
    cv.save(path)

if __name__ == '__main__':
    hud = Box(10, 12, 76, 108)
    make_world(os.path.join(OUT, '01_phone_20x9_world.png'), 2400, 1080, nodes=True, hud=hud)
    make_detail(os.path.join(OUT, '02_phone_20x9_detail.png'), 2400, 1080, hud=hud)
    make_actions(os.path.join(OUT, '03_phone_20x9_actions.png'), 2400, 1080, hud=hud)
    make_world(os.path.join(OUT, '04_pc_16x9_world_empty.png'), 1920, 1080, nodes=False, hud=hud)
    make_detail(os.path.join(OUT, '05_phone_20x9_detail_alt.png'), 1080, 2400, hud=hud) if False else None
    print('done', OUT)
