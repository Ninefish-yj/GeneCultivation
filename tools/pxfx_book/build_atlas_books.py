#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""为 ⑨/⑤ 两条样板新建专属图元帧书（不复用 slash8 的橙红爆焰素材）。

口径（用户拍板，硬约束）：
  ⑨ tq_chuyan_kuaishi 金色板 #100402 #352215 #533722 #92643B #D09C5E #FFD888 #FFE6B2 #FFF3D8
     → gold_lance（细直金焰梭，3 帧：成梭/最盛/收细）、gold_core（金火核，8 帧：点→亮→钉住→暗）
  ⑤ tq_tanbao_cai     暗炭板 #100402 #321308 #4B1C0A #853310 #BA4C17 #DE5E1C #F1B384 #F8DBC2
     → coal_block（闷炭块，6 帧：整块→裂缝透红→碎裂）、heat_wave（原地热浪环，10 帧扩散）、
       coal_dust（扬尘，8 帧沉降）

画法：手绘感笔触 = 多段抖动多边形 + 分层描边 + 硬边（不做渐变糊），
最后把每个像素吸附到该条 8 阶色板上（只允许色板内的颜色，杜绝串色）。
输出：GameResources/fx/ytbook/*.pxb + 预览 preview_atlas.png（人工挑件用）。
"""
import math
import os
import random
import sys

import numpy as np
from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import build_fx_books as base  # noqa: E402  复用 to16/pack_rle16/write_pxb

GOLD = ['#100402', '#352215', '#533722', '#92643B', '#D09C5E', '#FFD888', '#FFE6B2', '#FFF3D8']
COAL = ['#100402', '#321308', '#4B1C0A', '#853310', '#BA4C17', '#DE5E1C', '#F1B384', '#F8DBC2']


def hex2rgb(h):
    h = h.lstrip('#')
    return np.array([int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16)], np.float32)


def rgba(h, a=255):
    """色板颜色 + alpha → PIL 可用的 4 元组。"""
    c = hex2rgb(h)
    return (int(c[0]), int(c[1]), int(c[2]), int(a))


def snap_to_palette(arr, pal, alpha=None):
    """把 RGB 吸附到 8 阶色板（最近色），alpha 保持。返回 RGBA float 数组。"""
    h, w = arr.shape[:2]
    cols = np.stack([hex2rgb(c) for c in pal])
    flat = arr.reshape(-1, 3)
    d = ((flat[:, None, :] - cols[None, :, :]) ** 2).sum(2)
    idx = d.argmin(1)
    out = np.zeros((h * w, 4), np.float32)
    out[:, :3] = cols[idx]
    out[:, 3] = 255.0 if alpha is None else np.asarray(alpha, np.float32).reshape(-1)
    return out.reshape(h, w, 4)


def layer(w, h):
    """RGBA 画布（float 0..255），交给 PIL 画。"""
    im = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def jitter_poly(cx, cy, rx, ry, n, seed, wob=0.28):
    """手绘感抖动多边形（椭圆被不规则扰动）。"""
    rnd = random.Random(seed)
    pts = []
    for i in range(n):
        a = 2 * math.pi * i / n
        k = 1.0 + rnd.uniform(-wob, wob)
        pts.append((cx + math.cos(a) * rx * k, cy + math.sin(a) * ry * k))
    return pts


def tapered_stroke(d, x0, y0, x1, y1, w0, w1, color, seed, seg=9, wob=0.18):
    """从粗到细的手绘笔触（逐段四边形叠加，带轻微抖动）。"""
    rnd = random.Random(seed)
    for i in range(seg):
        u0, u1 = i / seg, (i + 1) / seg
        ax, ay = x0 + (x1 - x0) * u0, y0 + (y1 - y0) * u0
        bx, by = x0 + (x1 - x0) * u1, y0 + (y1 - y0) * u1
        wa = (w0 + (w1 - w0) * u0) * 0.5
        wb = (w0 + (w1 - w0) * u1) * 0.5
        nx, ny = -(by - ay), (bx - ax)
        ln = math.hypot(nx, ny) or 1.0
        nx, ny = nx / ln, ny / ln
        j0 = rnd.uniform(-wob, wob)
        j1 = rnd.uniform(-wob, wob)
        pa = (ax + nx * wa + j0, ay + ny * wa + j0)
        pb = (bx + nx * wb + j1, by + ny * wb + j1)
        pc = (bx - nx * wb + j1, by - ny * wb + j1)
        pd = (ax - nx * wa + j0, ay - ny * wa + j0)
        d.polygon([pa, pb, pc, pd], fill=color)


def quantize_frame(im, pal, drop_below=18):
    """RGBA Image → 吸附色板 + 抠掉极低 alpha 边。"""
    a = np.asarray(im.convert('RGBA')).astype(np.float32)
    alpha = a[..., 3].copy()
    alpha[alpha < drop_below] = 0
    out = snap_to_palette(a[..., :3], pal, alpha)
    return Image.fromarray(np.clip(out, 0, 255).astype(np.uint8), 'RGBA')


# ────────────────────────── ⑨ 金色板 ──────────────────────────

def gold_lance_frames(w=150, h=36, nframes=3):
    """细直金焰梭：金白芯 + 浅金边 + 极短速度线。三帧只改长度与芯宽。"""
    frames = []
    for f in range(nframes):
        im, d = layer(w, h)
        cy = h / 2.0
        L = w * (0.72, 0.94, 0.82)[f]
        thick = (7.0, 9.0, 6.0)[f]
        # 外焰（暗金，最宽最淡）
        tapered_stroke(d, 6, cy, 6 + L, cy, thick * 2.3, 2.0, rgba(GOLD[3], 150), 91 + f, seg=11)
        # 主焰（暖金）
        tapered_stroke(d, 8, cy, 8 + L * 0.97, cy, thick * 1.35, 1.6, rgba(GOLD[4], 235), 71 + f, seg=12)
        # 芯（浅金→近白）
        tapered_stroke(d, 10, cy, 10 + L * 0.9, cy, thick * 0.62, 1.0, rgba(GOLD[6], 255), 61 + f, seg=12)
        tapered_stroke(d, 12, cy, 12 + L * 0.72, cy, thick * 0.30, 0.8, rgba(GOLD[7], 255), 51 + f, seg=10)
        # 梭尖：一段极细的收尾焰丝（不画楔形箭头）
        tapered_stroke(d, 8 + L * 0.94, cy, 8 + L * 1.06, cy, 2.0, 0.4, rgba(GOLD[5], 235), 44 + f, seg=4)
        # 极短速度线（3 道，尾巴方向）
        rnd = random.Random(7 + f)
        for i in range(3):
            y = cy + rnd.uniform(-thick * 0.9, thick * 0.9)
            x0 = 2 + rnd.uniform(0, 6)
            tapered_stroke(d, x0, y, x0 + L * 0.30, y, 1.6, 0.6,
                           rgba(GOLD[5], 180), 300 + i + f, seg=4)
        frames.append(quantize_frame(im, GOLD))
    return frames


def gold_core_frames(size=44, nframes=8):
    """金火核：一点亮 → 一圈金芒 → 钉在目标上留存 → 暗下去。"""
    frames = []
    for f in range(nframes):
        im, d = layer(size, size)
        c = size / 2.0
        t = f / (nframes - 1.0)
        # 钉住段（0.25..0.75）最稳，两端小
        grow = 0.55 + 0.45 * math.sin(math.pi * min(1.0, t / 0.85)) if t < 0.85 else 0.35
        r = 4.0 + 5.0 * grow
        fade = 1.0 if t < 0.7 else max(0.0, 1.0 - (t - 0.7) / 0.3)
        # 极小的金芒圈
        rr = r * (1.9 if t < 0.85 else 1.5)
        d.ellipse([c - rr, c - rr, c + rr, c + rr], outline=rgba(GOLD[4], int(120 * fade)), width=2)
        d.polygon(jitter_poly(c, c, r, r * 0.92, 11, 31 + f, 0.22), fill=rgba(GOLD[5], int(230 * fade)))
        d.polygon(jitter_poly(c, c, r * 0.62, r * 0.58, 9, 13 + f, 0.18), fill=rgba(GOLD[7], int(255 * fade)))
        # 几粒金火星
        rnd = random.Random(400 + f)
        for i in range(4):
            a = rnd.uniform(0, 2 * math.pi)
            rad = r * rnd.uniform(1.4, 2.3)
            x, y = c + math.cos(a) * rad, c + math.sin(a) * rad
            s = rnd.uniform(0.9, 1.8)
            d.ellipse([x - s, y - s, x + s, y + s], fill=rgba(GOLD[6], int(210 * fade)))
        frames.append(quantize_frame(im, GOLD))
    return frames


# ────────────────────────── ⑤ 暗炭板 ──────────────────────────

def coal_block_frames(w=58, h=46, nframes=6):
    """闷炭块：整块（炭黑块体 + 暗红裂纹）→ 裂纹透亮 → 碎裂成几大块。

    观感要点（首版问题：同心多边形把中间涂暗，看着像"空洞/甜甜圈"，已改）：
    块体是**实心**的、底边压平坐地，亮面在上、暗面在下，只在侧面留一两笔深色棱，
    裂纹是一条自上而下的细折线（1px），越接近碎裂越亮、越分叉。
    """
    frames = []
    for f in range(nframes):
        im, d = layer(w, h)
        cx = w / 2.0
        base_y = h * 0.90            # 坐地底边
        cy = h * 0.58                # 碎裂分支沿用：块心
        split = f / (nframes - 1.0)
        if split < 0.55:
            top = h * (0.30 - 0.03 * split)
            # 接地阴影（比炭块更暗，压住边缘）
            d.ellipse([cx - w * 0.40, base_y - 5, cx + w * 0.40, base_y + 3], fill=rgba(COAL[0], 170))
            # 块体轮廓：底边平、上缘起伏的实心多边形（先深后浅，层层内缩但不挖空中心）
            body = jitter_poly(cx, (top + base_y) / 2, w * 0.40, (base_y - top) / 2, 13, 5, 0.16)
            body = [(x, min(y, base_y)) for (x, y) in body]
            d.polygon(body, fill=rgba(COAL[1], 255))
            # 亮面（上部整片，覆盖上 2/3，不留空洞）
            lit = jitter_poly(cx - 1, top + (base_y - top) * 0.40, w * 0.34, (base_y - top) * 0.34, 12, 9, 0.14)
            lit = [(x, min(y, base_y - 2)) for (x, y) in lit]
            d.polygon(lit, fill=rgba(COAL[2], 255))
            # 顶面窄高光（一条，靠左上）
            d.polygon(jitter_poly(cx - w * 0.10, top + (base_y - top) * 0.16,
                                  w * 0.17, (base_y - top) * 0.11, 9, 15, 0.20),
                      fill=rgba(COAL[3], 255))
            # 右下暗面棱（一笔即可，不做同心暗芯）
            d.polygon([(cx + w * 0.10, top + (base_y - top) * 0.30),
                       (cx + w * 0.34, top + (base_y - top) * 0.46),
                       (cx + w * 0.30, base_y - 2),
                       (cx + w * 0.06, base_y - 2)],
                      fill=rgba(COAL[1], 210))
            # 裂纹：一条主折线 + 分叉，越到后面越亮越宽（只透暗红，不挖空）
            rnd = random.Random(21)
            x = cx + rnd.uniform(-w * 0.06, w * 0.06)
            y = top + 2
            wdt = 1.0 + 1.2 * split
            col = COAL[4] if split < 0.30 else COAL[5]
            while y < base_y - 3:
                nx = x + rnd.uniform(-w * 0.10, w * 0.10)
                ny = y + rnd.uniform(h * 0.10, h * 0.20)
                tapered_stroke(d, x, y, nx, min(ny, base_y - 2), wdt, 0.8,
                               rgba(col, int(120 + 130 * split)), 50 + int(y), seg=3, wob=0.25)
                if rnd.random() < 0.35 + 0.4 * split:
                    tapered_stroke(d, nx, ny, nx + rnd.uniform(-w * 0.14, w * 0.14), ny + rnd.uniform(-2, 6),
                                   1.0, 0.6, rgba(COAL[4], int(90 + 110 * split)), 80 + int(ny), seg=3, wob=0.3)
                x, y = nx, ny
            # 底部透出的一点热（坐地那线）
            d.line([(cx - w * 0.26, base_y - 1), (cx + w * 0.26, base_y - 1)],
                   fill=rgba(COAL[4], int(70 + 120 * split)), width=1)
        else:
            # 碎裂：几块带红边的暗炭飞散
            rnd = random.Random(33)
            for i in range(5):
                a = -math.pi * 0.15 - i * 0.5
                rad = w * (0.10 + 0.22 * (split - 0.55) / 0.45) * (0.8 + rnd.uniform(0, 0.6))
                x = cx + math.cos(a) * rad
                y = cy + math.sin(a) * rad * 0.8
                s = rnd.uniform(3.2, 6.0)
                d.polygon(jitter_poly(x, y, s, s * 0.8, 7, 60 + i + f, 0.3),
                          fill=rgba(COAL[1], 255))
                d.line([x - s * 0.6, y, x + s * 0.6, y],
                       fill=rgba(COAL[4], 220), width=1)
        frames.append(quantize_frame(im, COAL))
    return frames


def heat_wave_frames(w=210, h=124, nframes=10):
    """原地热浪：以落点为中心的扁球冲击环，向外扩散、逐层压暗（只画环与火星，不画暗块）。"""
    frames = []
    for f in range(nframes):
        im, d = layer(w, h)
        cx, cy = w / 2.0, h * 0.62
        t = f / (nframes - 1.0)
        fade = 1.0 - 0.8 * t
        for k, (sc, col, wid) in enumerate((
                (1.00, COAL[3], 5), (0.80, COAL[4], 4), (0.62, COAL[5], 3), (0.46, COAL[6], 2))):
            rx = w * (0.10 + 0.34 * t) * sc
            ry = h * (0.06 + 0.17 * t) * sc
            d.ellipse([cx - rx, cy - ry, cx + rx, cy + ry],
                      outline=rgba(col, int(215 * fade * (1.0 - 0.12 * k))),
                      width=max(2, int(wid * (1.0 - 0.5 * t)) + 1))
        # 贴着环飞出的热火星
        rnd = random.Random(500 + f)
        for i in range(7):
            a = rnd.uniform(-math.pi, 0.15)
            rad = rnd.uniform(0.35, 0.62)
            x = cx + math.cos(a) * w * rad * (0.7 + 0.5 * t)
            y = cy + math.sin(a) * h * rad * (0.6 + 0.5 * t)
            s2 = rnd.uniform(1.0, 2.2)
            d.ellipse([x - s2, y - s2, x + s2, y + s2], fill=rgba(COAL[6], int(220 * fade)))
        frames.append(quantize_frame(im, COAL))
    return frames


def coal_dust_frames(w=150, h=80, nframes=8):
    """扬尘：从落点向两侧铺开的低矮尘带，逐帧变淡。"""
    frames = []
    for f in range(nframes):
        im, d = layer(w, h)
        cx, cy = w / 2.0, h * 0.70
        t = f / (nframes - 1.0)
        for i in range(6):
            off = (i - 2.5) * w * 0.11
            rx = w * (0.10 + 0.13 * t)
            ry = h * (0.06 + 0.07 * t)
            a = int(150 * (1 - t) * (0.7 + 0.3 * math.sin(i * 1.7)))
            d.polygon(jitter_poly(cx + off * (1 + t), cy - abs(off) * 0.06, rx, ry, 10, 120 + i + f, 0.24),
                      fill=rgba(COAL[2], max(0, a)))
        frames.append(quantize_frame(im, COAL))
    return frames


def main():
    repo = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
    out = os.path.join(repo, 'GameResources/fx/ytbook')
    books = {
        'gold_lance': gold_lance_frames(),
        'gold_core': gold_core_frames(),
        'coal_block': coal_block_frames(),
        'heat_wave': heat_wave_frames(),
        'coal_dust': coal_dust_frames(),
    }
    total = 0
    for name, frames in books.items():
        sz = base.write_pxb(os.path.join(out, name + '.pxb'), frames)
        total += sz
        print('%-12s %d frames %s %6.1f KB' % (name, len(frames), frames[0].size, sz / 1024.0))
    print('total %.1f KB' % (total / 1024.0))

    # 预览（人工挑件）：每本一行
    pad = 6
    rows = []
    maxw = 0
    for name, frames in books.items():
        row_w = sum(f.width + pad for f in frames) + pad
        maxw = max(maxw, row_w)
        rows.append((name, frames, row_w))
    sheet_h = sum(frames[0].height + pad for _, frames, _ in rows) + pad
    sheet = Image.new('RGBA', (maxw, sheet_h), (16, 14, 13, 255))
    y = pad
    for name, frames, row_w in rows:
        x = pad
        for im in frames:
            sheet.alpha_composite(im, (x, y))
            x += im.width + pad
        y += frames[0].height + pad
    sheet.save('/tmp/atlas_preview.png')
    print('preview -> /tmp/atlas_preview.png')


if __name__ == '__main__':
    main()
