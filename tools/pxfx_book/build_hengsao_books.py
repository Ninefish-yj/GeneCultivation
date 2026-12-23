#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""熔骨横扫·环形斩 整段动画帧书 `hengsao_ring.pxb`（480×270×45 帧，1.5s@30fps）。

用户 2026-12-22 纠偏：不是从身前扫出一道宽弧+碎块崩飞，而是「红色刀光环绕单位一圈斩击周围敌人
（以施法单位为中心旋绕/环扫），刀光命中后再附加火焰灼烧/火伤效果」；画风锁死 slash8 参考：
扁平手绘粗笔触、暗红→赤红→橙红→金黄→黄白同系色板、干净利落的环状刃光/焰带/火星。

管线：
  1. image_gen 4 张关键姿态（以 slash8 抽帧作画风参考图）：起刃 gLsArE9KXY / 环斩 xAtbnhkkgY /
     附火 qAyCOVWDnG / 余烬 6Lhpzd67OP；
  2. image_to_video（seedance_2.0_fast，5s，16:9，24fps → 121 帧 1280×720 源）：
     https://aka.doubaocdn.com/s/M0j8Y73yD5 ；
  3. ffmpeg 抽源帧 → fire_alpha 暖色抠火（黑底仅生成用临时画布，非火焰像素 alpha=0 透明）
     → 预乘 0.375 缩到 480×270 → 480×270×45 帧重排：
       起手 f0–f7   ← n0..n6  （缩放 0.55→0.66 + 压亮 0.80→0.90：热量聚到抬起的刃上，细弧绕身起势）
       环斩 f8–f26  ← n0..n22 线性插值（刃光绕单位一圈：单条刃锋 → 环成 → 完整赤红环形刃光 + 两侧附火；f8 发力跃升）
       收束 f27–f35 ← n56..n70（环形刃光压暗成暗红熔橙火焰环，环上火舌仍燃）
       余韵 f36–f44 ← n72..n112（褪成断续暗红余烬弧圈 + 上升火星）
  4. 浅有损真彩（RGB 3bit+alpha 3bit）写 v2 color 帧书（逐帧裁透明边 + RLE + zlib，整画布 480×270，锚 0,0）。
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
from build_phoenix_books import to_color_frame as _to_color_frame, lit_density

ALPHA_KEEP_BOOK = 112


def to_color_frame(im):
    return _to_color_frame(im, ALPHA_KEEP_BOOK)  # noqa: E402
from build_tianzhu_books import matte_frame, premul_lerp, dim  # noqa: E402

REPO = os.path.dirname(os.path.dirname(HERE))
CHATS = os.path.dirname(os.path.dirname(REPO))
BOOK = os.path.join(REPO, 'GameResources', 'fx', 'ytbook')
SRC = os.path.join(CHATS, 'fx_work', 'hengsao_v5', 'src')

OUT_FRAMES = 45
STAGE0_END = 7
STAGE1_END = 20
STAGE2_END = 35
GAIN0 = (0.80, 0.90)
SCALE0 = (0.55, 0.66)
W, H = 480, 270


def scale_center(im, s):
    a = np.asarray(im).astype(np.float32)
    pa = a.copy()
    pa[..., :3] *= pa[..., 3:4] / 255.0
    pim = Image.fromarray(np.clip(pa, 0, 255).astype(np.uint8), 'RGBA')
    nw = max(1, int(round(W * s)))
    nh = max(1, int(round(H * s)))
    rs = pim.resize((nw, nh), Image.BICUBIC)
    canvas = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    canvas.paste(rs, ((W - nw) // 2, (H - nh) // 2))
    o = np.asarray(canvas).astype(np.float32)
    al = o[..., 3:4]
    o[..., :3] = np.where(al > 0, o[..., :3] * 255.0 / np.maximum(al, 1e-3), 0)
    return Image.fromarray(np.clip(o, 0, 255).astype(np.uint8), 'RGBA')


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--src', default=SRC)
    ap.add_argument('--out', default=BOOK)
    args = ap.parse_args()
    src_files = sorted(glob.glob(os.path.join(args.src, 'n*.png')))
    print('源帧 %d 张' % len(src_files))
    cache = {}

    def matte(n):
        n = int(round(n))
        n = max(0, min(len(src_files) - 1, n))
        if n not in cache:
            cache[n] = matte_frame(Image.open(src_files[n]))
        return cache[n]

    def lerp_src(s):
        s = max(0.0, min(len(src_files) - 1.0001, s))
        i0 = int(np.floor(s))
        t = s - i0
        if t < 1e-4:
            return matte(i0)
        return premul_lerp(matte(i0), matte(i0 + 1), t)

    frames = []
    for f in range(OUT_FRAMES):
        if f <= STAGE0_END:                       # 起手 f0–f7 ← n0..n6（小弧起势）
            s = f * 6.0 / STAGE0_END
            im = scale_center(lerp_src(s), SCALE0[0] + (SCALE0[1] - SCALE0[0]) * f / float(STAGE0_END))
            im = dim(im, GAIN0[0] + (GAIN0[1] - GAIN0[0]) * f / float(STAGE0_END))
        elif f <= STAGE1_END:                     # 环斩主体 f8–f20 ← n0..n22（1.83× 慢放：刃锋绕环旋转→环成）
            im = lerp_src((f - 8) * 22.0 / float(STAGE1_END - 8))
        elif f <= 26:                             # 命中灼烧 f21–f26 ← n22..n28（完整赤红环+两侧附火）
            im = lerp_src(22.0 + (f - 21) * 6.0 / 5.0)
        elif f <= STAGE2_END:                     # 环上附火渐收 f27–f35 ← n46..n66（燃烧环压暗）
            im = lerp_src(46.0 + (f - 27) * 20.0 / float(STAGE2_END - 27))
        elif f <= 42:                             # 余韵前段 f36–f42 ← n54..n70（焰环压暗成暗红）
            im = lerp_src(54.0 + (f - 36) * 16.0 / 6.0)
        else:                                     # 余韵末段 f43–f44 ← n74..n104（暗红余烬弧圈+火星）
            im = lerp_src(74.0 + (f - 43) * 30.0 / 1.0)
        frames.append(to_color_frame(im))

    dens = [lit_density(im) for im in frames]
    light = []
    for im in frames:
        a = np.asarray(im).astype(np.float32)
        light.append(float((a[..., :3] * (a[..., 3:4] / 255.0)).sum()) / 1e6)
    print('T1 dens[f8]/dens[f7] = %.4f / %.4f = %.2f×' % (dens[8], dens[7], dens[8] / max(dens[7], 1e-6)))
    print('  base median=%.3f count>=.15=%d' % (sorted(dens)[OUT_FRAMES // 2], sum(1 for v in dens if v >= 0.15)))
    s0 = sum(light[0:8]) / 8.0
    s1 = max(light[8:21])
    print('T2 light peak(stage1) %.2f / mean(stage0) %.2f = %.2f×' % (s1, s0, s1 / max(s0, 1e-6)))
    for a, b, name in ((0, 8, '起手'), (8, 21, '环斩'), (21, 36, '命中灼烧/收束'), (36, 45, '余韵')):
        seg = dens[a:b]
        ls = light[a:b]
        print('  %s f%d-%d dens mean=%.3f min=%.3f max=%.3f | light mean=%.2f max=%.2f'
              % (name, a, b - 1, sum(seg) / len(seg), min(seg), max(seg), sum(ls) / len(ls), max(ls)))
    print('  dens f22..f27:', ['%.3f' % dens[i] for i in range(22, 28)])
    print('  light f22..f27:', ['%.2f' % light[i] for i in range(22, 28)])

    os.makedirs(args.out, exist_ok=True)
    path = os.path.join(args.out, 'hengsao_ring.pxb')
    st = write_v2(path, frames, trim=True, dedupe=True, mode='color')
    print('hengsao_ring  %dx%d  %d 帧(存 %d)  %.1f KB  -> %s'
          % (frames[0].width, frames[0].height, st['slots'], st['stored'], st['bytes'] / 1024.0, path))


if __name__ == '__main__':
    main()