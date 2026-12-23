#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""火凤临·凤翼「背后焰翅」整段动画帧书 `phoenix_flight.pxb`（480×270×90 帧，3.0s@30fps）。

用户 2026-12-22 纠偏：不是一只独立凤凰在画面里横飞，而是「一对完整焰翅自身后展开，凤翼张起
托着人浮在半空，热浪压地，翼下所过之处只剩焦红」：燃烧的焰翅长在单位背后/背上扇动、带单位
浮空移动，翼下/沿途地面叠加焦红燃烧痕与热浪压地。画风锁死 slash8（扁平手绘粗笔触像素火焰、
暗红→橙黄同系色板、干净利落的焰带/火星，无写实3D/水彩/光晕/奇幻插画）。

帧书只含纯火焰（无人物剪影，中心留一宽空位给真实单位叠加；非火焰像素 alpha=0 透明）。
管线：
  1. image_gen 4 张关键姿态（带 slash8 抽帧作画风参考）：展翅2 HdBnjWcH58 / 升空2 HMyQLJLQqO /
     压地2 pZrsru6VgU / 悬停2 0uZkKq66yz；
  2. image_to_video（seedance_2.0_fast，5s，16:9 → 121 帧 1280×720 源）：
     https://aka.doubaocdn.com/s/JXCoxyZsk4 ；
  3. ffmpeg 抽源帧 → 暖色抠火（黑底仅生成用临时画布，抠火后透明；无人物）→ 预乘 0.375 缩到 480×270；
  4. 121 源帧重排成 90 帧（3.0s@30fps）：
       起手 f0–f13  ← n0..n8    （背后小火翼半展蓄势、向上浮起，中心留空）
       展翼 f14–f46 ← n10..n54  （双翼向左右大展并上移托举 → 扇动 → 下扇；f14 展翼跃升）
       下压 f47–f68 ← n56..n78  （双翼低位大展下扇压地：f51 命中帧←n60，翼下热浪+沿途焦红烙痕成形）
       余韵 f69–f89 ← n80..n114 （再扇 → 收翼 → 半收翼悬停在上中部 + 地面暗红余烬带）
  5. 浅有损真彩（RGB 3bit+alpha 3bit）写 v2 color 帧书（逐帧裁透明边 + RLE + zlib，整画布 480×270，锚 0,0）。
"""
import argparse
import glob
import os
import sys

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from pxb2 import write_v2  # noqa: E402
from build_phoenix_books import matte_frame, to_color_frame as _to_color_frame, lit_density

ALPHA_KEEP_BOOK = 112


def to_color_frame(im):
    return _to_color_frame(im, ALPHA_KEEP_BOOK)  # noqa: E402

REPO = os.path.dirname(os.path.dirname(HERE))
CHATS = os.path.dirname(os.path.dirname(REPO))
BOOK = os.path.join(REPO, 'GameResources', 'fx', 'ytbook')
SRC = os.path.join(CHATS, 'fx_work', 'phoenix_wing_v2', 'src')

OUT_FRAMES = 90
# 拐点 (effect_f, src_n)
KNOTS = [(0, 0.0), (13, 8.0), (14, 10.0), (46, 54.0), (47, 68.0), (68, 90.0), (69, 92.0), (89, 116.0)]
W, H = 480, 270


def src_pos(f):
    for i in range(len(KNOTS) - 1):
        f0, n0 = KNOTS[i]
        f1, n1 = KNOTS[i + 1]
        if f0 <= f <= f1:
            if f1 == f0:
                return n0
            return n0 + (f - f0) * (n1 - n0) / float(f1 - f0)
    return KNOTS[0][1] if f < KNOTS[0][0] else KNOTS[-1][1]


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--src', default=SRC)
    ap.add_argument('--out', default=BOOK)
    args = ap.parse_args()
    src_files = sorted(glob.glob(os.path.join(args.src, 'n*.png')))
    print('源帧 %d 张' % len(src_files))
    cache = {}

    def matte(n):
        n = max(0, min(len(src_files) - 1, int(round(n))))
        if n not in cache:
            cache[n] = matte_frame(Image.open(src_files[n]))
        return cache[n]

    def lerp_src(s):
        s = max(0.0, min(len(src_files) - 1.0001, s))
        i0 = int(np.floor(s))
        t = s - i0
        if t < 1e-4:
            return matte(i0)
        b = build_tz.premul_lerp(matte(i0), matte(i0 + 1), t)
        return b

    import build_tianzhu_books as build_tz
    frames = [to_color_frame(lerp_src(src_pos(f))) for f in range(OUT_FRAMES)]
    dens = [lit_density(im) for im in frames]
    light = []
    for im in frames:
        a = np.asarray(im).astype(np.float32)
        light.append(float((a[..., :3] * (a[..., 3:4] / 255.0)).sum()) / 1e6)
    print('T1 dens[f14]/dens[f13] = %.4f / %.4f = %.2f×' % (dens[14], dens[13], dens[14] / max(dens[13], 1e-6)))
    s0 = sum(light[0:14]) / 14.0
    s1 = max(light[14:47])
    print('T2 light peak(stage1) %.2f / mean(stage0) %.2f = %.2f×' % (s1, s0, s1 / max(s0, 1e-6)))
    for a, b, name in ((0, 14, '起手'), (14, 47, '展翼'), (47, 69, '下压'), (69, 90, '余韵')):
        seg = dens[a:b]
        ls = light[a:b]
        print('  %s f%d-%d dens mean=%.3f min=%.3f max=%.3f | light mean=%.2f max=%.2f'
              % (name, a, b - 1, sum(seg) / len(seg), min(seg), max(seg), sum(ls) / len(ls), max(ls)))
    print('  dens f49..f54:', ['%.3f' % dens[i] for i in range(49, 55)])
    print('  mapping f→n:', [round(src_pos(f), 1) for f in range(0, 90, 6)])

    os.makedirs(args.out, exist_ok=True)
    path = os.path.join(args.out, 'phoenix_flight.pxb')
    st = write_v2(path, frames, trim=True, dedupe=True, mode='color')
    print('phoenix_flight  %dx%d  %d 帧(存 %d)  %.1f KB  -> %s'
          % (frames[0].width, frames[0].height, st['slots'], st['stored'], st['bytes'] / 1024.0, path))


if __name__ == '__main__':
    main()
