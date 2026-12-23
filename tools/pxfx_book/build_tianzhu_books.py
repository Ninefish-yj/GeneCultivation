#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""炎龙降·天柱 整段动画帧书 `tianzhu_pillar.pxb`（上冲版）：关键姿态 → 视频 → 抽帧抠火 → 480×270×84 帧。

用户 2026-12-22 二次纠偏：动作方向反了——不是龙从天而降/压下，而是斩龙时那种「龙口（龙首/龙嘴）从单位所在位置
拔地往上冲，冲势带起赤红火柱自下而上冲天，主导整个动作；命中与爆闪随上冲/柱体成形发生」。
管线与「火凤临·凤翼 v3」/ ⑦ 龙口同源（视频帧书）：
  1. image_gen 4 张关键姿态（纯黑底手绘火焰，龙口自地面火环拔地昂起 → 龙口带火柱冲天 → 柱顶爆闪 → 余烬）：
       起势 VdttjKxbdk / 上冲 p2AnlfdfQU / 柱成爆闪 AARG200ZLV / 余烬 SgC4pZ9Fd1；
  2. video_generation（seedance_2.0_fast，5s，16:9，24fps → 121 帧 1280×720 源）：
       https://aka.doubaocdn.com/s/TiUYz3Z0VJ ；
  3. ffmpeg 抽源帧 → 沿用 build_phoenix_books.matte_frame 口径（fire_alpha_tz 暖色+浅黄白热抠火 + 预乘 0.375 缩到 480×270）；
  4. 按演出时间轴把 121 帧源动画重排成 84 帧（2.8s@30fps，帧书第 i 帧=渲染器第 i 帧）：
       起势 f0–f12   ← n0..n6  （龙口自单位脚下地面拔地昂起：以地面底边为锚由小到大 0.45→0.74 上冲起势 + 亮度 0.88→1.0；慢放）
       上冲 f13–f45  ← n7..n43 （龙首昂冲带动赤红火柱自下而上窜升、龙身缠柱上旋）
       柱成爆闪 f46–f68 ← n44..n66（n48→f50 柱顶起爆，n50→f52 爆闪峰值 = HitTime 1.77 / BlastAt 1.70；柱身盘龙燃烧）
       余烬 f69–f83  ← n66→n84 四帧叠化 + n85..n118（天柱碎裂成漫天余烬，渐暗）
  5. 浅有损真彩（RGB 3bit + alpha 3bit，沿用 build_phoenix_books.to_color_frame）写 v2 color 帧书
     （逐帧裁透明边 + RLE + zlib；整画布 480×270，锚 (0,0)，运行时 PxFrameBook 直通色 Blit）。

用法：
    python3 tools/pxfx_book/build_tianzhu_books.py [--video <mp4>] [--frames <dir>] [--out GameResources/fx/ytbook]
"""
import argparse
import os
import subprocess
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

REPO = os.path.dirname(os.path.dirname(HERE))
CHATS = os.path.dirname(os.path.dirname(REPO))
BOOK = os.path.join(REPO, 'GameResources', 'fx', 'ytbook')
VIDEO_DEFAULT = os.path.join(CHATS, 'fx_work', 'tianzhu_v2', 'tianzhu_v2_raw.mp4')
FRAMES_DEFAULT = os.path.join(CHATS, 'fx_work', 'tianzhu_v2', 'src')

CANON_W, CANON_H = 480, 270
OUT_FRAMES = 84
# 四段（与 fxspec.stageWindows 对齐）：
#   起势 f0–f12 / 上冲 f13–f45 / 柱成爆闪 f46–f68 / 余烬 f69–f83
STAGE0_END = 12
STAGE1_END = 45
STAGE2_END = 68
# 起势：龙口自脚下地面拔地昂起 —— 以画面底边（地面）为锚由小到大上冲 + 略压暗（T1/T2 跃升）；
# 亮度只轻压到 0.88（不压成暗褐），起势保持鲜亮火色。
GAIN0_START, GAIN0_END = 0.88, 1.00
SCALE0_START, SCALE0_END = 0.45, 0.70


def fire_alpha_tz(a):
    """天柱版暖色抠火：在 build_phoenix_books.fire_alpha 基础上补「浅黄/白热芯」判据。
    原口径只按 R-B 暖度 + min 通道亮度；白热/浅黄（如 251,243,212：R-B=39）算出的 alpha≈0.86<224，
    被 to_color_frame 的 ALPHA_KEEP 切断 → 亮焰内部出现黑色小孔（f24/f37 放大可见）。
    这里对 R、G 同时很亮且不偏冷的像素直接给满 alpha，亮芯不再漏空。"""
    R, G, B = a[..., 0], a[..., 1], a[..., 2]
    warm = R - B
    mn = np.minimum(np.minimum(R, G), B)
    mx = np.maximum(np.maximum(R, G), B)
    af = np.clip((warm - 14.0) / 30.0, 0.0, 1.0) * np.clip((R - 46.0) / 30.0, 0.0, 1.0)
    ay = np.clip((np.minimum(R, G) - 150.0) / 50.0, 0.0, 1.0) * np.clip((warm + 16.0) / 16.0, 0.0, 1.0)
    al = np.maximum(af, ay)
    al[(mx < 70.0) & (warm < 14.0)] = 0.0
    return al


def matte_frame(im):
    """1280×720 源帧 → 480×270 RGBA（同 build_phoenix_books.matte_frame 的预乘缩放/清冷酷色，仅抠火判据用 fire_alpha_tz）。"""
    a = np.asarray(im.convert('RGB')).astype(np.float32)
    al = fire_alpha_tz(a)
    cool = np.clip((a[..., 2] - a[..., 0] - 6.0) / 10.0, 0.0, 1.0)
    al = al * (1.0 - cool)
    a[..., 2] = np.minimum(a[..., 2], a[..., 0])
    rgba = np.dstack([a.astype(np.uint8), (al * 255).astype(np.uint8)])
    prem = rgba.astype(np.float32)
    prem[..., :3] *= prem[..., 3:4] / 255.0
    pm = Image.fromarray(np.clip(prem, 0, 255).astype(np.uint8), 'RGBA')
    pm = pm.resize((CANON_W, CANON_H), Image.BICUBIC)
    o = np.asarray(pm).astype(np.float32)
    al2 = o[..., 3:4]
    o[..., :3] = np.where(al2 > 0, o[..., :3] * 255.0 / np.maximum(al2, 1e-3), 0)
    o[o[..., 3] < 12] = 0
    o[..., 2] = np.minimum(o[..., 2], o[..., 0])
    return Image.fromarray(np.clip(o, 0, 255).astype(np.uint8), 'RGBA')


def extract_sources(video, frames_dir):
    os.makedirs(frames_dir, exist_ok=True)
    have = sorted(f for f in os.listdir(frames_dir) if f.startswith('n') and f.endswith('.png'))
    if len(have) >= 100:
        return [os.path.join(frames_dir, f) for f in have]
    subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', video, os.path.join(frames_dir, 'n%03d.png')], check=True)
    return sorted(os.path.join(frames_dir, f) for f in os.listdir(frames_dir) if f.endswith('.png'))


def premul_lerp(im_a, im_b, t):
    """两帧 RGBA 预乘线性插值（叠化/慢动作中间帧；避免非预乘混出暗边）。"""
    a = np.asarray(im_a).astype(np.float32)
    b = np.asarray(im_b).astype(np.float32)
    pa = a.copy()
    pb = b.copy()
    pa[..., :3] *= pa[..., 3:4] / 255.0
    pb[..., :3] *= pb[..., 3:4] / 255.0
    o = pa * (1.0 - t) + pb * t
    al = o[..., 3:4]
    o[..., :3] = np.where(al > 0, o[..., :3] * 255.0 / np.maximum(al, 1e-3), 0)
    return Image.fromarray(np.clip(o, 0, 255).astype(np.uint8), 'RGBA')


def scale_ground(im, s):
    """预乘缩放 + 底边贴齐画面底部（透明边）：起势龙口自脚下地面拔地昂起、由小到大。"""
    a = np.asarray(im).astype(np.float32)
    pa = a.copy()
    pa[..., :3] *= pa[..., 3:4] / 255.0
    pim = Image.fromarray(np.clip(pa, 0, 255).astype(np.uint8), 'RGBA')
    nw = max(1, int(round(CANON_W * s)))
    nh = max(1, int(round(CANON_H * s)))
    rs = pim.resize((nw, nh), Image.BICUBIC)
    canvas = Image.new('RGBA', (CANON_W, CANON_H), (0, 0, 0, 0))
    # 水平居中、底边贴齐画布底边：地面火环始终在脚下同一基线上，龙头随缩放从地面探出
    canvas.paste(rs, ((CANON_W - nw) // 2, CANON_H - nh))
    o = np.asarray(canvas).astype(np.float32)
    al = o[..., 3:4]
    o[..., :3] = np.where(al > 0, o[..., :3] * 255.0 / np.maximum(al, 1e-3), 0)
    return Image.fromarray(np.clip(o, 0, 255).astype(np.uint8), 'RGBA')


def dim(im, gain):
    """alpha 不变、RGB 乘增益（起势压暗留 T1/T2 跃升）。"""
    a = np.asarray(im).astype(np.float32)
    a[..., :3] *= gain
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), 'RGBA')


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--video', default=VIDEO_DEFAULT)
    ap.add_argument('--frames', default=FRAMES_DEFAULT)
    ap.add_argument('--out', default=BOOK)
    args = ap.parse_args()

    src_files = extract_sources(args.video, args.frames)
    print('源帧 %d 张：%s' % (len(src_files), args.frames))
    cache = {}

    def matte(n):
        if n not in cache:
            cache[n] = matte_frame(Image.open(src_files[n]))
        return cache[n]

    def lerp_src(s):
        i0 = int(np.floor(s))
        i1 = min(len(src_files) - 1, i0 + 1)
        t = s - i0
        if t < 1e-4:
            return matte(i0)
        return premul_lerp(matte(i0), matte(i1), t)

    frames = []
    for f in range(OUT_FRAMES):
        if f <= STAGE0_END:                      # 起势 f0–f12 ← n0..n6（慢放 + 自地面由小到大）
            im = lerp_src(f * 6.0 / STAGE0_END)
            sc = SCALE0_START + (SCALE0_END - SCALE0_START) * f / float(STAGE0_END)
            im = scale_ground(im, sc)
            gain = GAIN0_START + (GAIN0_END - GAIN0_START) * f / float(STAGE0_END)
            im = dim(im, gain)
        elif f <= STAGE1_END:                    # 上冲 f13–f45 ← n7..n43（线性插值）
            im = lerp_src(8.0 + (f - 13) * (43 - 8) / float(STAGE1_END - 13))
        elif f <= STAGE2_END:                    # 柱成爆闪 f46–f68 ← n44..n66（1:1）
            im = lerp_src(44.0 + (f - 46) * (66 - 44) / float(STAGE2_END - 46))
        elif f <= STAGE2_END + 4:                # 余烬 f69–f72：n66 → n84 四帧叠化（柱体碎裂成灰）
            t = 0.25 * (f - STAGE2_END)
            im = premul_lerp(matte(66), matte(84), t)
        else:                                    # 余烬 f73–f83 ← n85..n118
            im = lerp_src(85.0 + (f - 73) * (118 - 85) / 10.0)
        frames.append(to_color_frame(im))

    dens = [lit_density(im) for im in frames]
    light = []
    for im in frames:
        a = np.asarray(im).astype(np.float32)
        light.append(float((a[..., :3] * (a[..., 3:4] / 255.0)).sum()) / 1e6)
    print('T1 dens[f13]/dens[f12] = %.4f / %.4f = %.2f×' % (dens[13], dens[12], dens[13] / max(dens[12], 1e-6)))
    s0 = sum(light[0:13]) / 13.0
    s1 = max(light[13:46])
    print('T2 light peak(stage1) %.2f / mean(stage0) %.2f = %.2f×' % (s1, s0, s1 / max(s0, 1e-6)))
    for a, b, name in ((0, 13, '起势'), (13, 46, '上冲'), (46, 69, '柱成爆闪'), (69, 84, '余烬')):
        seg = dens[a:b]
        ls = light[a:b]
        print('  %s f%d-%d  dens mean=%.3f min=%.3f max=%.3f | light mean=%.2f max=%.2f'
              % (name, a, b - 1, sum(seg) / len(seg), min(seg), max(seg), sum(ls) / len(ls), max(ls)))
    print('  dens f48..f58:', ['%.3f' % dens[i] for i in range(48, 59)])
    print('  light f48..f58:', ['%.2f' % light[i] for i in range(48, 59)])
    print('  mapping f→n:', [(f, (round(f * 6.0 / 12.0, 2) if f <= 12 else (round(8 + (f - 13) * 35.0 / 32, 1) if f <= 45 else (round(44 + (f - 46) * 22.0 / 22, 1) if f <= 68 else ('mix' if f <= 72 else round(85 + (f - 73) * 3.3, 2)))))) for f in range(0, 84, 6)])

    os.makedirs(args.out, exist_ok=True)
    path = os.path.join(args.out, 'tianzhu_pillar.pxb')
    st = write_v2(path, frames, trim=True, dedupe=True, mode='color')
    print('tianzhu_pillar  %dx%d  %d 帧(存 %d)  %.1f KB  -> %s'
          % (frames[0].width, frames[0].height, st['slots'], st['stored'], st['bytes'] / 1024.0, path))


if __name__ == '__main__':
    main()