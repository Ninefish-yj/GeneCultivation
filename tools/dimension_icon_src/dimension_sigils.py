#!/usr/bin/env python3
# -*- coding: utf-8 -*-
# ============================================================
# 维度空间图标程序化生成器（纯开发工具，不参与构建/打包）
#
# 成品：GameResources/ui/dimension_icons/sprite_001.png … sprite_145.png
#   - 512×512 RGBA-8 透明底 PNG，非隔行；单张全图仅一个色系：
#     火系 sprite_001..136 = 深红 #9B1C16；水系 sprite_137..145 = 冷蓝 #1B3E9B
#     （与同号 ability_icons 同色，无橙黄高光/无渐变/无文字）
#   - 构图 = 「该超能自己的小世界/星域」：
#       · 中心：复用同号 ability_icons 纹章的 alpha 母题（缩放居中，保证该超能可辨识）
#       · 外圈：带缺口的星门环（门环）+ 部分轨道回环 + 径向轨道刻痕
#       · 星域：由纹章自身角向能量峰位派生的星点/星芒/星座连线/轨道弧/行星与拖尾
#       · 不对称：纹章峰位 + 由 sprite id 哈希确定的抖动 → 每张星环缺口、星位、
#         轨道倾角、行星/月牙/彗尾各不相同，145 张互可区分
#
# 用法：
#   python3 tools/dimension_icon_src/dimension_sigils.py --sample     # 5 张样板
#   python3 tools/dimension_icon_src/dimension_sigils.py --all        # 全部 145 张
#   python3 tools/dimension_icon_src/dimension_sigils.py --ids sprite_001,sprite_145
# ============================================================
import argparse
import hashlib
import math
import os
import random
import sys

import numpy as np
from PIL import Image, ImageChops, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ABILITY_DIR = os.path.join(ROOT, "GameResources", "ui", "ability_icons")
OUT_DIR = os.path.join(ROOT, "GameResources", "ui", "dimension_icons")
SHEET_SAMPLE = os.path.join(ROOT, "verification", "dimension_icons_sample_sheet.png")
SHEET_ALL = os.path.join(ROOT, "verification", "dimension_icons_sheet.png")

SIZE = 512          # 输出边长（与 ability_icons 同规格）
SS = 2              # 超采样倍率
S = SIZE * SS       # 1024 绘制画布
C = S // 2

FIRE_RGB = (155, 28, 22)     # #9B1C16 火系深红主色
WATER_RGB = (27, 62, 155)    # #1B3E9B 水系冷蓝主色（water_sigils 口径）
WATER_IDS = set("sprite_%03d" % i for i in range(137, 146))

EMBLEM_BOX = 540     # 中心纹章适配方框（1024 画布）
HALO_R = 300         # 内层星晕环半径
RING_R = 416         # 外圈星门环半径
ECHO_R = 436         # 外圈回环半径
TICK_OUT = 16        # 轨道刻痕外伸长度
STAR_IN, STAR_OUT = 322, 404
SAMPLE_IDS = ["sprite_001", "sprite_007", "sprite_136", "sprite_137", "sprite_145"]


def color_of(iid):
    return WATER_RGB if iid in WATER_IDS else FIRE_RGB


# ---------------------------------------------------------- 纹章母题与特征
def emblem_alpha(iid, box=EMBLEM_BOX):
    """读取同号 ability_icons 的 alpha，裁包围盒后等比缩进 box 并贴到画布中心。"""
    src = Image.open(os.path.join(ABILITY_DIR, iid + ".png")).convert("RGBA").getchannel("A")
    bb = src.getbbox()
    if bb:
        src = src.crop(bb)
    w, h = src.size
    scale = box / float(max(w, h))
    nw, nh = max(1, int(round(w * scale))), max(1, int(round(h * scale)))
    src = src.resize((nw, nh), Image.LANCZOS)
    out = Image.new("L", (S, S), 0)
    out.paste(src, ((S - nw) // 2, (S - nh) // 2))
    return out


def emblem_features(alpha):
    """由纹章 mask 提取主方向/重心偏置/角向能量峰位（度，顺时针自 +x，与 PIL 一致）。"""
    sm = alpha.resize((160, 160), Image.BILINEAR)
    arr = np.asarray(sm, dtype=np.float32)
    ys, xs = np.nonzero(arr > 100)
    if len(xs) == 0:
        return [0.0, 120.0, 240.0], 0.0
    wts = arr[ys, xs]
    cx = float((xs * wts).sum() / wts.sum())
    cy = float((ys * wts).sum() / wts.sum())
    ang = np.degrees(np.arctan2(ys - cy, xs - cx)) % 360.0
    rad = np.hypot(xs - cx, ys - cy)
    hist = np.zeros(48, dtype=np.float64)
    np.add.at(hist, (ang / 7.5).astype(int) % 48, wts * (rad + 2.0))
    # 圆周平滑
    hist = (np.roll(hist, 1) + 2 * hist + np.roll(hist, -1)) / 4.0
    order = np.argsort(-hist)
    peaks = []
    for i in order:
        a = (i + 0.5) * 7.5 % 360.0
        if all(min(abs(a - p), 360 - abs(a - p)) >= 55.0 for p in peaks):
            peaks.append(a)
        if len(peaks) >= 4:
            break
    while len(peaks) < 3:
        peaks.append((peaks[-1] + 120.0) % 360.0)
    # 重心偏置（-1..1），用于不对称微调
    bias = ((cx / 160.0 - 0.5) * 2.0, (cy / 160.0 - 0.5) * 2.0)
    return peaks, bias


# ---------------------------------------------------------- 绘图原语（1024）
def _rad(deg):
    return math.radians(deg)


def _pt(r, deg):
    a = _rad(deg)
    return (C + r * math.cos(a), C + r * math.sin(a))


def _circle(d, r, deg, radius, fill=255):
    x, y = _pt(r, deg)
    d.ellipse([x - radius, y - radius, x + radius, y + radius], fill=fill)


def _sparkle(d, r, deg, radius, fill=255):
    """四角星芒：外尖 radius，腰 0.24·radius。"""
    inner = radius * 0.24
    pts = []
    for i in range(8):
        rr = radius if i % 2 == 0 else inner
        a = _rad(deg) + i * math.pi / 4.0
        pts.append((C + r * math.cos(_rad(deg)) + rr * math.cos(a),
                    C + r * math.sin(_rad(deg)) + rr * math.sin(a)))
    d.polygon(pts, fill=fill)


def _radial_line(d, r0, r1, deg, width, fill=255):
    d.line([_pt(r0, deg), _pt(r1, deg)], fill=fill, width=int(round(width)))


def _arcs_from_gaps(gaps):
    """gaps=[(center_deg, width_deg)] → [(start, end)] 连续实弧段（可 >360）。"""
    covered = [True] * 360
    for c, w in gaps:
        for k in range(int(math.floor(c - w / 2.0)), int(math.ceil(c + w / 2.0)) + 1):
            covered[int(k) % 360] = False
    runs, start = [], None
    for i in range(360):
        if covered[i] and start is None:
            start = i
        elif not covered[i] and start is not None:
            runs.append((start, i))
            start = None
    if start is not None:
        runs.append((start, 360))
    if len(runs) > 1 and runs[0][0] == 0 and runs[-1][1] == 360:
        first = runs.pop(0)
        last = runs.pop()
        runs.append((last[0], 360 + first[1]))
    return runs


def _draw_ring(d, radius, width, spans, fill=255):
    for a0, a1 in spans:
        if a1 - a0 < 0.8:
            continue
        d.arc([C - radius, C - radius, C + radius, C + radius],
              start=a0, end=a1, fill=fill, width=int(round(width)))


def _ellipse_pts(a, b, theta_deg, t0_deg, t1_deg, n=110):
    th = _rad(theta_deg)
    ct, st = math.cos(th), math.sin(th)
    pts = []
    for i in range(n):
        t = _rad(t0_deg + (t1_deg - t0_deg) * i / (n - 1.0))
        x, y = a * math.cos(t), b * math.sin(t)
        pts.append((C + x * ct - y * st, C + x * st + y * ct))
    return pts


def _draw_orbit_arc(d, a, b, theta, t0, t1, width, fill=255):
    pts = _ellipse_pts(a, b, theta, t0, t1)
    d.line(pts, fill=fill, width=int(round(width)), joint="curve")
    cap = width / 2.0 - 0.5
    for p in (pts[0], pts[-1]):
        d.ellipse([p[0] - cap, p[1] - cap, p[0] + cap, p[1] + cap], fill=fill)


def _crescent(temp, radius, deg, size):
    """月牙：外圆减沿径向偏移的内圆（画在 temp 上，亮弧朝向星心）。"""
    d = ImageDraw.Draw(temp)
    x, y = _pt(radius, deg)
    r = size
    d.ellipse([x - r, y - r, x + r, y + r], fill=255)
    dx, dy = math.cos(_rad(deg)) * r * 0.45, math.sin(_rad(deg)) * r * 0.45
    r2 = r * 0.92
    d.ellipse([x + dx - r2, y + dy - r2, x + dx + r2, y + dy + r2], fill=0)
    return temp


def _comet(d, radius, deg, size, tail):
    """彗星：头部圆点 + 沿切线方向渐细的尾。"""
    x, y = _pt(radius, deg)
    tx, ty = -math.sin(_rad(deg)), math.cos(_rad(deg))  # 切向
    nx, ny = math.cos(_rad(deg)), math.sin(_rad(deg))
    tip = (x + tx * tail, y + ty * tail)
    w = size * 2.1
    d.polygon([(x + nx * w - tx * size, y + ny * w - ty * size), tip,
               (x - nx * w - tx * size, y - ny * w - ty * size)], fill=255)
    d.ellipse([x - size, y - size, x + size, y + size], fill=255)


def _diamond(d, radius, deg, size):
    x, y = _pt(radius, deg)
    nx, ny = math.cos(_rad(deg)), math.sin(_rad(deg))
    tx, ty = -ny, nx
    pts = [(x + nx * size, y + ny * size), (x + tx * size * 0.72, y + ty * size * 0.72),
           (x - nx * size, y - ny * size), (x - tx * size * 0.72, y - ty * size * 0.72)]
    d.polygon(pts, fill=255)


# ---------------------------------------------------------- 单枚合成
def build_mask(iid):
    """返回 1024 灰度 alpha mask（白=图标形体）。"""
    rng = random.Random(int(hashlib.sha256(iid.encode("utf-8")).hexdigest()[:12], 16))
    em = emblem_alpha(iid)
    peaks, bias = emblem_features(em)
    mask = Image.new("L", (S, S), 0)
    d = ImageDraw.Draw(mask)

    # ---- 1. 外圈星门环：主环 + 内层星晕环（均带由纹章峰位决定的缺口）
    gate_c = (peaks[0] + rng.uniform(-8, 8)) % 360
    gate_w = rng.uniform(64, 92)
    small = []
    for p in peaks[1:3]:
        small.append(((p + rng.uniform(-10, 10)) % 360, rng.uniform(12, 20)))
    if rng.random() < 0.55:  # 第三个小缺口（纯哈希位，制造不对称）
        a = (gate_c + rng.uniform(110, 250)) % 360
        while any(min(abs(a - c), 360 - abs(a - c)) < 34 for c, _ in [(gate_c, 0)] + small):
            a = (a + 37) % 360
        small.append((a, rng.uniform(10, 16)))
    gaps = [(gate_c, gate_w)] + small
    ring_w = rng.choice([13, 15, 17, 19])
    _draw_ring(d, RING_R, ring_w, _arcs_from_gaps(gaps))

    # ---- 2. 外层回环：偏向第二个纹章峰位的短弧（细），与主环形成双环层次
    echo_c = (peaks[1] + rng.uniform(-25, 25)) % 360
    echo_span = rng.uniform(64, 118)
    echo_w = rng.choice([6, 7, 8])
    _draw_ring(d, ECHO_R, echo_w, _arcs_from_gaps([
        (echo_c - echo_span / 2.0 - rng.uniform(20, 70), 360 - echo_span)]))

    # ---- 3. 内层星晕环：环绕纹章的 2 段细弧（正对缺口方向留白，形成“门”的感知）
    halo_w = rng.choice([8, 9, 10])
    halo_gap_c = (gate_c + rng.uniform(-14, 14)) % 360
    halo_gap_w = rng.uniform(70, 120)
    halo_gaps = [(halo_gap_c, halo_gap_w)]
    if rng.random() < 0.5:
        halo_gaps.append(((halo_gap_c + 180 + rng.uniform(-40, 40)) % 360, rng.uniform(14, 26)))
    _draw_ring(d, HALO_R, halo_w, _arcs_from_gaps(halo_gaps))

    # ---- 4. 轨道刻痕：沿主环外侧，只画不跨缺口的刻线，长/短交替
    tick_step = rng.choice([7.5, 10.0, 12.0])
    tick_long = rng.choice([15, 17, 19])
    tick_short = rng.choice([7, 8, 9])
    n_ticks = int(360.0 / tick_step)
    tick_phase = rng.uniform(0, tick_step)
    for k in range(n_ticks):
        a = (tick_phase + k * tick_step) % 360
        if any(min(abs(a - g[0]), 360 - abs(a - g[0])) < g[1] / 2.0 + 3.5 for g in gaps):
            continue
        # 只在两个对角扇区上刻（其余留白 → 不对称）
        if not any(min(abs(a - c), 360 - abs(a - c)) < span / 2.0 for c, span in
                   [(peaks[2], 150.0), ((peaks[0] + 200) % 360, 90.0)]):
            continue
        long_tick = (k % 2 == 0)
        ln = tick_long if long_tick else tick_short
        _radial_line(d, RING_R + ring_w / 2.0 + 4, RING_R + ring_w / 2.0 + 4 + ln, a,
                     5 if long_tick else 3.5)

    # ---- 5. 纹章星座：以纹章峰位为节点，连线成折线星座
    node_angles = []
    for i, p in enumerate(peaks[:3]):
        node_angles.append((p + rng.uniform(-14, 14)) % 360)
    if rng.random() < 0.8:
        node_angles.append((node_angles[-1] + rng.uniform(26, 52)) % 360)
    radii = [rng.uniform(338, 398) for _ in node_angles]
    radii[0] = max(radii[0], 352)
    pts = [_pt(r, a) for r, a in zip(radii, node_angles)]
    for i in range(len(pts) - 1):
        p0, p1 = pts[i], pts[i + 1]
        # 只连同一侧的近邻星座：弦线不得横穿中心纹章（弦心距 < 300 则跳过）
        mx, my = (p0[0] + p1[0]) / 2.0 - C, (p0[1] + p1[1]) / 2.0 - C
        if math.hypot(mx, my) < 298:
            continue
        if min(abs(node_angles[i] - node_angles[i + 1]),
               360 - abs(node_angles[i] - node_angles[i + 1])) > 108:
            continue
        d.line([p0, p1], fill=255, width=rng.choice([3, 4, 4, 5]))
    for i, (r, a) in enumerate(zip(radii, node_angles)):
        if i == 0:
            _sparkle(d, r, a, rng.uniform(27, 34))
        elif i == 1:
            _sparkle(d, r, a, rng.uniform(17, 23))
        else:
            _circle(d, r, a, rng.uniform(6, 9))

    # ---- 6. 星点：围绕峰位与星座补散点（大小/位置随哈希抖动）
    n_dots = rng.randint(7, 12)
    for k in range(n_dots):
        if k < len(peaks):
            a = (peaks[k] + rng.uniform(-70, 70)) % 360
        else:
            a = rng.uniform(0, 360)
        r = rng.uniform(STAR_IN, STAR_OUT)
        # 避开纹章星座连线端点附近与其它大星过近
        _circle(d, r, a, rng.choice([3.5, 4.5, 5, 6, 7]))
    if rng.random() < 0.6:  # 第二颗小星芒（非对角，制造不对称）
        _sparkle(d, rng.uniform(STAR_IN, STAR_OUT), rng.uniform(0, 360), rng.uniform(12, 16))

    # ---- 7. 轨道弧 + 行星（倾角取纹章第二峰位，偏心且只画 2 段）
    orbit_a = rng.uniform(428, 444)
    orbit_b = rng.uniform(310, 346)
    orbit_theta = (peaks[1] + rng.uniform(-20, 20)) % 360
    o_start = rng.uniform(0, 360)
    o_span = rng.uniform(150, 215)
    _draw_orbit_arc(d, orbit_a, orbit_b, orbit_theta, o_start, o_start + o_span, 6)
    o2_start = o_start + 180 + rng.uniform(-25, 25)
    _draw_orbit_arc(d, orbit_a, orbit_b, orbit_theta, o2_start, o2_start + rng.uniform(40, 78), 4.5)
    # 行星：落在大弧末段
    t_planet = math.radians(o_start + o_span - rng.uniform(8, 20))
    th = _rad(orbit_theta)
    px = orbit_a * math.cos(t_planet)
    py = orbit_b * math.sin(t_planet)
    wx, wy = C + px * math.cos(th) - py * math.sin(th), C + px * math.sin(th) + py * math.cos(th)
    pr = rng.uniform(9, 13)
    d.ellipse([wx - pr, wy - pr, wx + pr, wy + pr], fill=255)
    # 行星伴星：小点沿轨道错开
    t_sat = t_planet + math.radians(rng.choice([-9, 9]))
    sx_ = orbit_a * math.cos(t_sat)
    sy_ = orbit_b * math.sin(t_sat)
    sx, sy = C + sx_ * math.cos(th) - sy_ * math.sin(th), C + sx_ * math.sin(th) + sy_ * math.cos(th)
    d.ellipse([sx - 4.5, sy - 4.5, sx + 4.5, sy + 4.5], fill=255)

    # ---- 8. 非对称主饰：月牙 / 彗星 / 门环宝石（三选一，位置随哈希）
    accent = rng.randrange(3)
    a_deg = (peaks[2] + rng.uniform(20, 110)) % 360
    if accent == 0:
        temp = Image.new("L", (S, S), 0)
        _crescent(temp, rng.uniform(338, 372), a_deg, rng.uniform(30, 40))
        mask = ImageChops.lighter(mask, temp)
        d = ImageDraw.Draw(mask)
    elif accent == 1:
        _comet(d, rng.uniform(340, 378), a_deg, rng.uniform(11, 15), rng.uniform(52, 84))
    else:
        _diamond(d, RING_R, (gate_c + gate_w / 2.0 + rng.uniform(26, 56)) % 360, rng.uniform(17, 23))

    # ---- 9. 盖回中心纹章母题
    mask = ImageChops.lighter(mask, em)
    return mask


def render(iid, out_dir=OUT_DIR):
    mask = build_mask(iid)
    alpha = mask.resize((SIZE, SIZE), Image.LANCZOS)
    rgba = Image.new("RGBA", (SIZE, SIZE), color_of(iid) + (0,))
    rgba.putalpha(alpha)
    os.makedirs(out_dir, exist_ok=True)
    path = os.path.join(out_dir, iid + ".png")
    rgba.save(path, optimize=True)
    return path


# ---------------------------------------------------------- 暗底拼板
def _font(sz):
    try:
        return ImageFont.truetype("/usr/share/fonts/opentype/noto/NotoSansCJK-Black.ttc", sz)
    except Exception:
        return ImageFont.load_default()


def build_sheet(ids, out_path, cell=260, cols=5, names=None):
    pad, label_h, title_h = 18, 46, 44
    rows = (len(ids) + cols - 1) // cols
    W = pad + cols * (cell + pad)
    H = title_h + pad + rows * (cell + label_h + pad)
    bg = (20, 20, 24)
    sheet = Image.new("RGB", (W, H), bg)
    d = ImageDraw.Draw(sheet)
    d.text((pad, 12), "维度空间图标 · 样板（暗底预览）", font=_font(24), fill=(232, 232, 236))
    fn_name, fn_small = _font(19), _font(14)
    for k, iid in enumerate(ids):
        r, c = divmod(k, cols)
        x = pad + c * (cell + pad)
        y = title_h + pad + r * (cell + label_h + pad)
        im = Image.open(os.path.join(OUT_DIR, iid + ".png")).convert("RGBA").resize((cell, cell), Image.LANCZOS)
        sheet.paste(im, (x, y), im)
        nm = (names or {}).get(iid, "")
        d.text((x + cell // 2, y + cell + 4), "%s %s" % (iid.replace("sprite_", "#"), nm),
               font=fn_name, fill=(236, 236, 240), anchor="ma")
        col = "火系 #9B1C16" if iid not in WATER_IDS else "水系 #1B3E9B"
        d.text((x + cell // 2, y + cell + 26), col, font=fn_small, fill=(150, 152, 160), anchor="ma")
    os.makedirs(os.path.dirname(out_path), exist_ok=True)
    sheet.save(out_path)
    return out_path


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--sample", action="store_true")
    ap.add_argument("--all", action="store_true")
    ap.add_argument("--ids", default="")
    ap.add_argument("--out-dir", default=OUT_DIR)
    ap.add_argument("--sheet", default="")
    args = ap.parse_args()
    if args.sample:
        ids = SAMPLE_IDS
    elif args.all:
        ids = ["sprite_%03d" % i for i in range(1, 146)]
    elif args.ids:
        ids = [s.strip() for s in args.ids.split(",") if s.strip()]
    else:
        ap.print_help()
        return 1
    for iid in ids:
        p = render(iid, args.out_dir)
        print("wrote", os.path.relpath(p, ROOT))
    if args.sheet:
        print("sheet", build_sheet(ids, args.sheet))
    return 0


if __name__ == "__main__":
    sys.exit(main())