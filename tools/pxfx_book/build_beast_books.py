#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""生物意象图元底座（龙 / 凤 / 蛇 / 蟒）：把真手绘兽形切件烘成 v2 索引帧书（.pxb）。

来源（全部真手绘素材，程序只做 切件 / 旋转 / 镜像 / 缩放 / 亮度分阶）：
  * 龙：slash8 已抠帧书 `longkou_flight.pxb`（43 帧完整火龙）——切「龙首」与「盘卷龙身」两套；
        整条飞龙直接用 longkou_flight 原帧书（PxFireAtlas.DragonFlight，锚 0,0）。
  * 凤：image_gen 透明底大图（≥1024）—— 一对焰翅同帧（左右镜像合成一帧，扇动 5 姿态）、凤首、尾羽。
  * 蛇：image_gen —— 蛇首（张口）、S 形蛇身。
  * 蟒：image_gen —— 蟒首、盘卷蟒身、白亮直冲巨蟒。

每件烘成 8bit 索引帧（R 通道 = 色板序号 *17，A 通道 = 覆盖率），运行时按条目色板上色。
图元不进 spritesheet（共享 sheet 常驻内存已 5.3MB，再塞会超），走 .pxb 流式单帧解码。

用法：
    python3 tools/pxfx_book/build_beast_books.py              # 出帧书到 GameResources/fx/ytbook/
    python3 tools/pxfx_book/build_beast_books.py --gen <dir>  # 指定 image_gen 原图目录
输出末尾打印 C# 锚点表（粘进 PxFireAtlas.cs）。
"""
import argparse
import os
import sys

import numpy as np
from PIL import Image, ImageOps

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from build_fire_atlas_src import to_index_frame, trim_alpha, resize, src_book  # noqa: E402
from pxb2 import write_v2, read_any  # noqa: E402

REPO = os.path.dirname(os.path.dirname(HERE))
BOOK = os.path.join(REPO, 'GameResources', 'fx', 'ytbook')
GEN_DEFAULT = os.path.join(os.path.dirname(os.path.dirname(REPO)), 'fx_work', 'beast_gen')

# 单位规格：kind=flight_crop（slash8 龙帧切件）/ kind=png（image_gen 原图）
SPECS = [
    # ── 龙（slash8 真帧切件）──
    dict(name='dragon_head', kind='flight_crop', frames=[30, 33, 36, 39, 41], win=104,
         target_w=176, band=(1, 6), gamma=1.45, anchor='center'),
    dict(name='dragon_coil', kind='flight_crop', box=(6, 30, 180, 246), frames=[26, 29, 32, 35, 38, 41],
         target_w=210, band=(1, 6), gamma=1.95, anchor='center'),
    # ── 凤 ──
    dict(name='phoenix_wings', kind='wing_pair', src='phoenix_wing.png', target_w=300,
         angles=[18, 9, 0, -9, -18], anchor=(0.10, 0.88), root_sep=80, band=(1, 7), gamma=1.5),
    dict(name='phoenix_head', kind='png', src='phoenix_head.png', target_h=176,
         angles=[-8, 0, 8], anchor=(0.44, 0.94), band=(1, 7), gamma=1.45),
    dict(name='phoenix_tail', kind='png', src='phoenix_tail.png', target_h=232,
         angles=[-7, 0, 7], anchor=(0.60, 0.04), band=(1, 7), gamma=1.5),
    # ── 蛇 ──
    dict(name='snake_head', kind='png', src='snake_head.png', target_w=176,
         angles=[-7, 0, 7], anchor=(0.12, 0.90), band=(1, 7), gamma=1.5),
    dict(name='snake_body', kind='png', src='snake_body.png', target_w=360,
         angles=[-4, 0, 4], anchor=(0.5, 0.5), band=(1, 7), gamma=1.6),
    # ── 蟒 ──
    dict(name='python_head', kind='png', src='python_head.png', target_w=196,
         angles=[-6, 0, 6], anchor=(0.08, 0.92), band=(1, 7), gamma=1.5),
    dict(name='python_coil', kind='png', src='python_coil.png', target_w=300,
         angles=[0, 9, 18], anchor=(0.5, 0.5), band=(1, 7), gamma=1.55),
    dict(name='python_straight', kind='png', src='python_straight.png', target_w=470,
         angles=[0], anchor=(0.5, 0.5), band=(1, 7), gamma=1.35),
]

PAD = 16


def _index_frames(frames_rgba, band, gamma):
    return [to_index_frame(f, levels=8, band=band, gamma=gamma) for f in frames_rgba]


def build_wing_like(sp, gen_dir):
    """image_gen 原图 → 居中裁透明边 → 缩到目标尺寸 → 绕锚点旋转出多姿态 →（可选）镜像。"""
    im = Image.open(os.path.join(gen_dir, sp['src'])).convert('RGBA')
    a = np.asarray(im)[..., 3]
    ys, xs = np.nonzero(a > 16)
    im = im.crop((int(xs.min()), int(ys.min()), int(xs.max()) + 1, int(ys.max()) + 1))
    if sp.get('target_w'):
        im = resize(im, w=sp['target_w'])
    else:
        im = resize(im, h=sp['target_h'])
    W, H = im.size
    canvas = Image.new('RGBA', (W + 2 * PAD, H + 2 * PAD), (0, 0, 0, 0))
    canvas.alpha_composite(im, (PAD, PAD))
    ax = PAD + sp['anchor'][0] * W
    ay = PAD + sp['anchor'][1] * H
    out = []
    for ang in sp['angles']:
        fr = canvas.rotate(ang, resample=Image.BICUBIC, center=(ax, ay)) if ang else canvas
        out.append(fr)
    if sp.get('mirror'):
        mw = canvas.width
        out += [ImageOps.mirror(fr) for fr in out]
    return _index_frames(out, sp['band'], sp['gamma']), (round(ax, 1), round(ay, 1)), canvas.size


def build_wing_pair(sp, gen_dir):
    """一对焰翅同帧：右翼绕翼根旋转出姿态，左翼=右翼关于中轴镜像，两翼合成一帧。
    省掉左右翼各一次 Blit/解码（PxFrameBook 单槽解码，两本交替会每帧解码两次）。
    旋转在放大垫边的画布上做，再按各姿态并集包围盒统一裁剪，避免 ±18° 摆幅把翼尖裁掉。"""
    im = Image.open(os.path.join(gen_dir, sp['src'])).convert('RGBA')
    a = np.asarray(im)[..., 3]
    ys, xs = np.nonzero(a > 16)
    im = im.crop((int(xs.min()), int(ys.min()), int(xs.max()) + 1, int(ys.max()) + 1))
    im = resize(im, w=sp['target_w'])
    W, H = im.size
    ax0 = sp['anchor'][0] * W
    ay0 = sp['anchor'][1] * H
    half = int(round(W - ax0)) + sp['root_sep'] // 2
    cw, ch = half * 2, H + 2 * PAD
    M = 180
    xc, ay = float(M + half), float(M + PAD + ay0)
    base = Image.new('RGBA', (cw + 2 * M, ch + 2 * M), (0, 0, 0, 0))
    base.alpha_composite(im, (int(round(xc + sp['root_sep'] / 2.0 - ax0)), M + PAD))
    rots = [base.rotate(ang, resample=Image.BICUBIC, center=(xc + sp['root_sep'] / 2.0, ay)) if ang else base
            for ang in sp['angles']]
    # 并集包围盒（关于中轴 xc 对称）
    x0 = y0 = 10 ** 9
    x1 = y1 = -1
    for r in rots:
        yy, xx = np.nonzero(np.asarray(r)[..., 3] > 8)
        x0 = min(x0, 2 * xc - int(xx.max()) - 1)
        x1 = max(x1, int(xx.max()) + 1)
        y0 = min(y0, int(yy.min()))
        y1 = max(y1, int(yy.max()) + 1)
    x0 = max(0, x0 - 6)
    x1 = min(base.width, x1 + 6)
    y0 = max(0, y0 - 6)
    y1 = min(base.height, y1 + 6)
    box = (x0, y0, x1, y1)
    out = []
    for r in rots:
        c = r.crop(box)
        l = ImageOps.mirror(c)
        out.append(Image.alpha_composite(l, c))
    return _index_frames(out, sp['band'], sp['gamma']), (round(xc - x0, 1), round(ay - y0, 1)), (x1 - x0, y1 - y0)


def build_flight_crop(sp, flight):
    """slash8 龙帧书裁切：win>0 取右端龙头窗口；否则取固定矩形 box。统一画布居中。"""
    raw = []
    for i in sp['frames']:
        f = flight[i]
        a = np.asarray(f.convert('RGBA'))[..., 3] > 16
        ys, xs = np.nonzero(a)
        if sp.get('win'):
            x1 = int(xs.max())
            x0 = max(0, x1 - sp['win'])
            wy, wx = np.nonzero(a[:, x0:x1 + 1])
            box = (x0, max(0, int(wy.min()) - 2), min(f.width, x1 + 3), min(f.height, int(wy.max()) + 3))
        else:
            box = tuple(sp['box'])
        c = f.crop(box)
        c = resize(c, w=sp['target_w'])
        raw.append(c)
    W = max(c.width for c in raw)
    H = max(c.height for c in raw)
    out = []
    for c in raw:
        canvas = Image.new('RGBA', (W + 2 * PAD, H + 2 * PAD), (0, 0, 0, 0))
        canvas.alpha_composite(c, (PAD + (W - c.width) // 2, PAD + (H - c.height) // 2))
        out.append(canvas)
    anchor = ((W + 2 * PAD) / 2.0, (H + 2 * PAD) / 2.0)
    return _index_frames(out, sp['band'], sp['gamma']), anchor, out[0].size


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--gen', default=GEN_DEFAULT)
    ap.add_argument('--out', default=BOOK)
    args = ap.parse_args()
    flight = src_book('longkou_flight')
    meta = {}
    total = 0
    for sp in SPECS:
        if sp['kind'] == 'png':
            frames, anchor, size = build_wing_like(sp, args.gen)
        elif sp['kind'] == 'wing_pair':
            frames, anchor, size = build_wing_pair(sp, args.gen)
        else:
            frames, anchor, size = build_flight_crop(sp, flight)
        st = write_v2(os.path.join(args.out, sp['name'] + '.pxb'), frames, trim=True, dedupe=True, mode='index')
        total += st['bytes']
        n = len(frames)
        meta[sp['name']] = dict(w=size[0], h=size[1], n=n, anchor=[round(anchor[0], 1), round(anchor[1], 1)])
        print('%-16s %3dx%-3d  %2d 帧  %6.1f KB  anchor=%s' % (sp['name'], size[0], size[1], n, st['bytes'] / 1024.0, meta[sp['name']]['anchor']))
    print('合计 %.1f KB' % (total / 1024.0))
    print('--- C# 锚点表 ---')
    for k, v in meta.items():
        print('{ %s, new[] { %sf, %sf } },  // %dx%d, %d 帧' % (k, v['anchor'][0], v['anchor'][1], v['w'], v['h'], v['n']))


if __name__ == '__main__':
    main()