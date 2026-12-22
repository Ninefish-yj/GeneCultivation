#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""火凤整段动画帧书 `phoenix_flight.pxb`：image_gen 关键姿态 → image_to_video 连续动画 → 抠火 → 480×270×90 帧。

为什么要换这条管线（凤翼 v2 被用户判「丑 + 没动作」）：
  * v2 是把几张静态手绘图元（翼/首/尾）按缩放淡入拼，等于贴图在缩放，不是特效；
  * 用户认可的 ⑦ 龙口来自 slash8 视频抽帧（真手绘火焰在动）；凤翼改走同一条「视频 → 抽帧 → 暖色抠火 → 帧书」管线。

管线：
  1. 关键姿态（image_gen，1280×720 纯黑底手绘火焰凤凰）：收翼蓄势 / 展翼上扬 / 下压扇风 / 收势余烬；
  2. image_to_video（seedance 2.0 fast，5s 16:9 24fps 121 帧）：整段连续动作（收翼蓄势→展开上扬→扇翼下压→滑翔收翼）；
  3. ffmpeg 抽源帧（1280×720）→ 暖色/白热掩膜抠出火焰层（同 build_fx_books.py 的 fire_alpha 口径，纯黑底无人物剪影）→
     0.375 等比缩到 480×270（预乘防暗边，同 slash8 口径）；
  4. 按演出时间轴把 121 帧源动画重排成 90 帧（3.0s@30fps）：
       起手 f0–f13   ← n0..n6   （火团蜷缩蓄势；f13 仍是收翼小团）
       展翼 f14–f46  ← n12..n45 （n12 双翼爆开 1.62× 跃升 → 高举上扬 → 扇动第一拍：翼下压触地 → 再扬；与源动画 1:1）
       下压 f47–f68  ← n46..n68 （n48 翼高举 → n50–n55 下压扫落 = 命中区（f52←n51）→ n60–n66 收翼拍地；与源动画 1:1）
       余韵 f69–f89  ← n70..n100（收翼 → 再扬 → 滑翔余势拖尾；effect 侧再叠淡出 + 烟/余烬）
  5. 按 roster 8 阶色板逐像素最近色量化成 8bit 索引帧（D1 零越界），写 v2 帧书（逐帧裁透明边 + RLE + zlib）；
     整画布 480×270，锚 (0,0)，运行时 PxFrameBook 单帧流式解码 + 按条目色板上色。

用法：
    python3 tools/pxfx_book/build_phoenix_books.py [--video <mp4>] [--frames <dir>] [--out GameResources/fx/ytbook]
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

REPO = os.path.dirname(os.path.dirname(HERE))
CHATS = os.path.dirname(os.path.dirname(REPO))
BOOK = os.path.join(REPO, 'GameResources', 'fx', 'ytbook')
VIDEO_DEFAULT = os.path.join(CHATS, 'fx_work', 'phoenix_video', 'phoenix_raw.mp4')
FRAMES_DEFAULT = os.path.join(CHATS, 'fx_work', 'phoenix_video', 'src')

CANON_W, CANON_H = 480, 270
SRC_W, SRC_H = 1280, 720
# 火凤临·凤翼 roster 8 阶色板（暗→亮原序）。抠好的真彩火帧按「逐像素最近色」量化成色板序号（0..7）
# 存 8bit 索引帧：运行时再用条目自己的 8 阶色板上色（与通用图元同一套 BlitIndexed 路径），
# 既保证 D1 色板零越界，又把 90 帧帧书从 4.0MB（RGBA4444）压到 1.45MB。
PAL = ['#100402', '#351206', '#531B07', '#92300B', '#D0480F', '#FF5810', '#FFBC8F', '#FFE7D2']
ALPHA_CUT = 32
# 演出帧(0..89) → 源视频帧(0..120) 拐点：(effect_f, source_n)
# v3 节奏：起手放慢蓄势（火球），展翼/下压与源动画 1:1 播放（不慢放 → 不出现重复静帧，相邻帧形变 T6 δ≈0.20）；
# 下压段 f47–f68 ← n46..n68（n48 翼高举 → n50–f55 下压扫落 → n60–f66 收翼拍地）；
# f52(命中帧)←n51 翼正下压中段，BlastAt f49 ← n48 翼峰开始下扫。
KNOTS = [(0, 0), (13, 6), (14, 12), (46, 45), (47, 46), (68, 68), (69, 70), (89, 100)]
OUT_FRAMES = 90


def src_map(f):
    """演出帧号 → 源帧号（分段线性 + 四舍五入）；拐点外按端点夹住。"""
    for i in range(len(KNOTS) - 1):
        f0, n0 = KNOTS[i]
        f1, n1 = KNOTS[i + 1]
        if f0 <= f <= f1:
            if f1 == f0:
                return n0
            return int(round(n0 + (f - f0) * (n1 - n0) / float(f1 - f0)))
    return KNOTS[0][1] if f < KNOTS[0][0] else KNOTS[-1][1]


def fire_alpha(a):
    """暖色火焰 + 白热闪 的 alpha 抠图（与 build_fx_books.fire_alpha 同口径）。
    纯黑底上没有人物剪影，只需暖度/亮度判据；暗低暖的底噪一律不保留。"""
    R, G, B = a[..., 0], a[..., 1], a[..., 2]
    warm = R - B
    mn = np.minimum(np.minimum(R, G), B)
    mx = np.maximum(np.maximum(R, G), B)
    af = np.clip((warm - 18) / 38.0, 0, 1) * np.clip((R - 48) / 34.0, 0, 1)
    aw = np.clip((mn - 150) / 70.0, 0, 1)
    al = np.maximum(af, aw)
    al[(mx < 70.0) & (warm < 14.0)] = 0.0
    return al


def matte_frame(im):
    """1280×720 源帧 → 480×270 RGBA（暖色抠火 → 预乘防暗边 → BICUBIC 0.375 → 清冷色/低 alpha）。"""
    a = np.asarray(im.convert('RGB')).astype(np.float32)
    al = fire_alpha(a)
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


def to_index_frame(im):
    """RGBA → 8bit 索引帧（R=G=B=色板序号*17，A=alpha 量化到 4bit*17）；alpha < ALPHA_CUT 置透明。"""
    a = np.asarray(im).astype(np.float32)
    pal = np.array([[int(h[1:3], 16), int(h[3:5], 16), int(h[5:7], 16)] for h in PAL], np.float32)
    rgb = a[..., :3].reshape(-1, 3)
    idx = np.empty(len(rgb), np.int64)
    for s0 in range(0, len(rgb), 200000):
        blk = rgb[s0:s0 + 200000]
        d2 = ((blk[:, None, :] - pal[None, :, :]) ** 2).sum(2)
        idx[s0:s0 + 200000] = d2.argmin(1)
    idx = idx.reshape(a.shape[:2])
    al = a[..., 3]
    alq = (np.round(al / 255.0 * 15.0) * 17.0).astype(np.uint8)
    alq[al < ALPHA_CUT] = 0
    out = np.zeros(a.shape[:2] + (4,), np.uint8)
    g = (idx * 17).astype(np.uint8)
    out[..., 0] = g
    out[..., 1] = g
    out[..., 2] = g
    out[..., 3] = alq
    return Image.fromarray(out, 'RGBA')


def lit_density(im):
    """按条目 8 阶色板上色后、叠在黑底上的 lit 覆盖率（门禁口径 r+g+b>24）。"""
    a = np.asarray(im).astype(np.float32)
    pal = np.array([[int(h[1:3], 16), int(h[3:5], 16), int(h[5:7], 16)] for h in PAL], np.float32)
    idx = (a[..., 0].astype(np.int32) // 17).clip(0, 7)
    over = pal[idx] * (a[..., 3:4] / 255.0)
    return float((over.sum(2) > 24).mean())


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--video', default=VIDEO_DEFAULT)
    ap.add_argument('--frames', default=FRAMES_DEFAULT)
    ap.add_argument('--out', default=BOOK)
    args = ap.parse_args()

    src_files = extract_sources(args.video, args.frames)
    print('源帧 %d 张：%s' % (len(src_files), args.frames))
    cache = {}
    need = sorted(set(src_map(f) for f in range(OUT_FRAMES)))
    for n in need:
        cache[n] = matte_frame(Image.open(src_files[n]))
    frames = [to_index_frame(cache[src_map(f)]) for f in range(OUT_FRAMES)]
    dens = [lit_density(im) for im in frames]
    # T1 跃升 = 主体首帧(f14) / 起手末帧(f13)
    print('T1 dens[f14]/dens[f13] = %.4f / %.4f = %.2f×' % (dens[14], dens[13], dens[14] / max(dens[13], 1e-6)))
    for a, b, name in ((0, 14, '起手'), (14, 47, '展翼'), (47, 69, '下压'), (69, 90, '余韵')):
        seg = dens[a:b]
        print('  %s f%d-%d  mean=%.3f min=%.3f max=%.3f' % (name, a, b - 1, sum(seg) / len(seg), min(seg), max(seg)))
    print('  mapping f→n:', [src_map(f) for f in range(0, 90, 6)])

    os.makedirs(args.out, exist_ok=True)
    path = os.path.join(args.out, 'phoenix_flight.pxb')
    st = write_v2(path, frames, trim=True, dedupe=True, mode='index')
    print('phoenix_flight  %dx%d  %d 帧(存 %d)  %.1f KB  -> %s'
          % (frames[0].width, frames[0].height, st['slots'], st['stored'], st['bytes'] / 1024.0, path))


if __name__ == '__main__':
    main()