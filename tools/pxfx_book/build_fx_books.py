#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
手绘组合帧书构建器（⑦一斩成龙 / ⑨推掌焰束 / ⑤下踏震地 共用素材）
素材源：用户认可的 slash8 样片（https://aka.doubaocdn.com/s/Mr7ItR8wU7 ，本地可用 --video 指定 mp4）。
流程：
  1. 用 ffmpeg 抽源帧（1280×720）→ 按暖色/白热/烟尘掩膜抠出火焰层（去背景/人物剪影，边缘干净，保留柔和 alpha）；
  2. 以施法者脚下为锚做 0.375 等比仿射（1280×720 → 480×270，锚点 canonical (100,232)，目标爆心 (353,177)）；
  3. 按压缩后的演出时间轴抽帧：longkou_flight(43 帧：起手斩弧→火环盘龙→龙身拉长锁敌) + longkou_blast(15 帧：命中爆焰→烟团余烬)；
  4. 从手绘帧裁出可复用图层：fire_orb(火球芯)、dragon_spear(龙身焰梭/掌心焰束)、fire_wave(贴地火浪)、blast_core(去掉龙尾的纯爆炸)；
  5. 以 RGBA4444 + 16bit RLE 打包 .pxb（运行时 PxFrameBook 流式解码，只保留当前帧，内存/耗时见报告）。

用法：python3 tools/pxfx_book/build_fx_books.py [--video /tmp/slash8.mp4] [--out GameResources/fx/ytbook]
"""
import argparse, os, subprocess, sys, tempfile
import numpy as np
from PIL import Image

CANON_W, CANON_H = 480, 270
SCALE = 0.375
SRC_ANCHOR_X, SRC_ANCHOR_Y = 266.0, 568.0   # 源片施法者脚下
DST_ANCHOR_X, DST_ANCHOR_Y = 100.0, 232.0   # 480×270 canonical 锚点

# 演出帧 → 源视频帧号(n, 0-based)。43 帧飞行 + 15 帧命中爆焰；24fps → 总时长 2.4167s，命中 1.7917s。
FLIGHT_N = [9, 10, 11] + [int(round(12 + i * (46 - 12) / 15.0)) for i in range(16)] + [47 + int(round(i * (68 - 47) / 23.0)) for i in range(24)]
BLAST_N = [70, 71, 72, 73, 74, 76, 78, 80, 83, 86, 90, 95, 102, 110, 119]


def extract_full(video, n, cache):
    p = os.path.join(cache, 'n%03d.png' % n)
    if not os.path.exists(p):
        subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', video, '-vf', 'select=eq(n\\,%d)' % n, '-vframes', '1', p], check=True)
    return Image.open(p).convert('RGB')


def fire_alpha(a):
    """暖色火焰 + 白热闪 + 暗棕烟尘 的 alpha 抠图；背景灰蓝/人物纯黑剪影 alpha≈0。"""
    R, G, B = a[..., 0], a[..., 1], a[..., 2]
    warm = R - B
    mn = np.minimum(np.minimum(R, G), B)
    af = np.clip((warm - 18) / 38.0, 0, 1) * np.clip((R - 48) / 34.0, 0, 1)
    aw = np.clip((mn - 150) / 70.0, 0, 1)
    asmk = (np.clip((warm - 5) / 12.0, 0, 1) * np.clip((R - 32) / 22.0, 0, 1)
            * np.clip((135 - R) / 50.0, 0, 1) * np.clip((G - (B - 2)) / 10.0, 0, 1))
    return np.maximum(np.maximum(af, aw), asmk * 0.80)


def canon_frame(video, n, cache):
    a = np.asarray(extract_full(video, n, cache)).astype(np.float32)
    al = fire_alpha(a)
    # 剔除冷色残留（源片灰蓝背景/剪影边缘抗锯齿），只保留暖色火焰与中性白热芯
    cool = np.clip((a[..., 2] - a[..., 0] - 6.0) / 10.0, 0.0, 1.0)
    al = al * (1.0 - cool)
    # 暖色火焰 B 绝不超过 R（白热芯仍为纯白），保证 4bit 量化后也无偏蓝像素
    a[..., 2] = np.minimum(a[..., 2], a[..., 0])
    rgba = np.dstack([a.astype(np.uint8), (al * 255).astype(np.uint8)])
    im = Image.fromarray(rgba, 'RGBA')
    ainv = 1.0 / SCALE
    tx = SRC_ANCHOR_X - DST_ANCHOR_X * ainv
    ty = SRC_ANCHOR_Y - DST_ANCHOR_Y * ainv
    arr = np.asarray(im).astype(np.float32)
    arr[..., :3] *= arr[..., 3:4] / 255.0   # premultiply 防暗边
    pm = Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), 'RGBA')
    out = pm.transform((CANON_W, CANON_H), Image.AFFINE, (ainv, 0, tx, 0, ainv, ty), resample=Image.BICUBIC)
    o = np.asarray(out).astype(np.float32)
    al2 = o[..., 3:4]
    o[..., :3] = np.where(al2 > 0, o[..., :3] * 255.0 / np.maximum(al2, 1e-3), 0)
    # 双三次插值在低 alpha 边缘会有通道过冲：清掉极低 alpha 毛边，并再次保证暖色 B≤R，杜绝灰蓝残点
    low = o[..., 3] < 12
    o[low] = 0
    o[..., 2] = np.minimum(o[..., 2], o[..., 0])
    return Image.fromarray(np.clip(o, 0, 255).astype(np.uint8), 'RGBA')


# ---------- RGBA4444 + 16bit RLE 打包 ----------
def to16(im):
    a = np.asarray(im.convert('RGBA')).astype(np.uint16)
    r = (a[..., 0] >> 4) & 15
    g = (a[..., 1] >> 4) & 15
    b = (a[..., 2] >> 4) & 15
    al = (a[..., 3] >> 4) & 15
    return (r | (g << 4) | (b << 8) | (al << 12)).astype('<u2').ravel()


def pack_rle16(vals):
    out = bytearray()
    n = len(vals)
    i = 0
    while i < n:
        v = int(vals[i])
        j = i + 1
        while j < n and j - i < 128 and int(vals[j]) == v:
            j += 1
        if j - i >= 3:
            out.append(j - i - 1)
            out += int(v).to_bytes(2, 'little')
            i = j
            continue
        # literal
        start = i
        i += 1
        while i < n and i - start < 128:
            vv = int(vals[i])
            k = i + 1
            while k < n and k - i < 128 and int(vals[k]) == vv:
                k += 1
            if k - i >= 3:
                break
            i += 1
        cnt = i - start
        out.append(128 + (cnt - 1))
        for q in range(start, i):
            out += int(vals[q]).to_bytes(2, 'little')
    return bytes(out)



def feather_box(im, l=0.0, r=0.0, t=0.0, b=0.0):
    """裁切件边缘羽化（避免贴图方框硬边）：l/r/t/b 为各边淡出宽度占比（0..0.45）。"""
    a = np.asarray(im).astype(np.float32)
    h, w = a.shape[:2]
    fy = np.ones(h, np.float32)
    fx = np.ones(w, np.float32)
    def ramp(n, left, right):
        out = np.ones(n, np.float32)
        xs = np.arange(n, dtype=np.float32)
        if left > 0:
            m = left * n
            out *= np.clip(xs / max(m, 1e-3), 0, 1)
        if right > 0:
            m = right * n
            out *= np.clip((n - 1 - xs) / max(m, 1e-3), 0, 1)
        return out
    fx = ramp(w, l, r)
    fy = ramp(h, t, b)
    mask = np.outer(fy, fx)
    a[..., 3] *= mask
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), 'RGBA')


def feather_radial(im, cx, cy, rx, ry, inner=0.58, outer=0.98):
    """椭圆径向羽化（掌心火球这类从整幅爆焰里抠的小核心，收成圆形光团不露裁切边）。"""
    a = np.asarray(im).astype(np.float32)
    h, w = a.shape[:2]
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    d = np.sqrt(((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2)
    k = np.clip((outer - d) / max(outer - inner, 1e-3), 0, 1)
    k = k * k * (3 - 2 * k)
    a[..., 3] *= k
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), 'RGBA')


def write_pxb(path, frames):
    w, h = frames[0].size
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, 'wb') as f:
        f.write(b'PXFB')
        f.write(bytes([1]))
        f.write(int(w).to_bytes(2, 'little'))
        f.write(int(h).to_bytes(2, 'little'))
        f.write(len(frames).to_bytes(2, 'little'))
        for im in frames:
            data = pack_rle16(to16(im))
            f.write(len(data).to_bytes(4, 'little'))
            f.write(data)
    return os.path.getsize(path)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--video', default='/tmp/slash8.mp4')
    ap.add_argument('--url', default='https://aka.doubaocdn.com/s/Mr7ItR8wU7')
    ap.add_argument('--out', default='GameResources/fx/ytbook')
    args = ap.parse_args()
    repo = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
    outdir = args.out if os.path.isabs(args.out) else os.path.join(repo, args.out)

    video = args.video
    if not os.path.exists(video):
        video = os.path.join(tempfile.gettempdir(), 'slash8.mp4')
        if not os.path.exists(video):
            subprocess.run(['curl', '-L', '-s', '-o', video, args.url], check=True)
    cache = os.path.join(tempfile.gettempdir(), 'pxbook_src')
    os.makedirs(cache, exist_ok=True)

    need = sorted(set(FLIGHT_N + BLAST_N + [63, 67, 86]))
    src = {n: canon_frame(video, n, cache) for n in need}

    flight = [src[n] for n in FLIGHT_N]
    blast = [src[n] for n in BLAST_N]
    # 纯爆炸裁切：480×270 去掉左侧龙尾（只留爆心右侧 240×250），锚点 = 爆心 (353,177) → crop 内 (113,157)
    blast_core = [feather_box(im.crop((240, 20, 480, 270)), l=0.34, r=0.12, t=0.12, b=0.12) for im in blast]
    orb = [feather_radial(src[86].crop((285, 135, 380, 225)), 47, 45, 45, 43)]   # 95×90 手绘火球芯（掌心蓄焰/弹头）
    spear = [feather_box(src[67].crop((150, 60, 405, 190)), l=0.30, r=0.20, t=0.24, b=0.26)]  # 255×130 龙身焰梭
    wave = [feather_box(src[63].crop((80, 70, 330, 175)), l=0.26, r=0.20, t=0.24, b=0.26)]    # 250×105 贴地火浪

    books = [
        ('longkou_flight', flight),
        ('longkou_blast', blast),
        ('blast_core', blast_core),
        ('fire_orb', orb),
        ('dragon_spear', spear),
        ('fire_wave', wave),
    ]
    manifest = {}
    for name, frames in books:
        p = os.path.join(outdir, name + '.pxb')
        sz = write_pxb(p, frames)
        manifest[name] = {'frames': len(frames), 'size': frames[0].size, 'bytes': sz}
        print('%-16s %2d frames %s  %6.1f KB  -> %s' % (name, len(frames), frames[0].size, sz / 1024.0, p))
    with open(os.path.join(outdir, 'manifest.json'), 'w', encoding='utf-8') as f:
        import json
        json.dump({'source': args.url, 'fps': 24, 'flight_n': FLIGHT_N, 'blast_n': BLAST_N,
                   'canon_anchor': [DST_ANCHOR_X, DST_ANCHOR_Y], 'blast_canon_center': [353, 177],
                   'books': manifest}, f, ensure_ascii=False, indent=1)


if __name__ == '__main__':
    main()