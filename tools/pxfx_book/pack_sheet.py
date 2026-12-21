#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把共享火元素图集（12 本索引帧书 .pxb）打成**单张 spritesheet**（PNG，灰度+alpha）。

为什么要 sheet：
  .pxb 是逐帧 RLE，每帧用一次就要解一次；把它们拼成一张图，运行时**解码一次常驻**，
  之后按矩形取像素，帧数多少都只解一张图。
  索引染色通路保持不变：sheet 的灰度通道存"色板第几阶"（index*17），alpha 通道存覆盖率，
  运行时仍按条目色板现查现上色 —— 效果与逐帧 RLE 完全一致（tests 里有逐像素等价断言）。

不放进 sheet 的：
  longkou_flight / longkou_blast / blast_core / fire_wave / dragon_spear / fire_orb
  这些是**素材原始帧书**（几百 KB ~ 1.7MB、整屏 480×270×43 帧），整张解码会常驻几十 MB，
  继续走 .pxb 流式单帧解码。

用法：
    python3 tools/pxfx_book/pack_sheet.py                # 出图到 GameResources/fx/atlas/
    python3 tools/pxfx_book/pack_sheet.py --max 2048 --out /tmp/sheet
"""
import argparse
import json
import os
import struct
import sys
import zlib

import numpy as np
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pxb2 import read_any  # noqa: E402  # v1/v2 帧书都能读

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
BOOK = os.path.join(REPO, 'GameResources', 'fx', 'ytbook')
OUT = os.path.join(REPO, 'GameResources', 'fx', 'atlas')

# 与 Code/Combat/Fx/PixelFx/PxFireAtlas.cs 的常量表一一对应（锚点也来自那里）
UNITS = [
    ('flame_tongue', 90, 102),
    ('ember_grain', 30, 30),
    ('smoke_puff', 120, 99),
    ('arc_rot', 163, 157),
    ('blast_burst', 205, 205),
    ('comet_orb', 120, 120),
    ('flame_ribbon', 312, 89),
    ('streak_thrust', 8, 44),
    ('streak_tail', 212, 44),
    ('shock_ring', 140, 52),
    ('scorch_patch', 160, 21),
    ('white_core', 100, 103),
]


def la_of(frame):
    """索引帧（RGBA）→ (L, A) 两通道，**按运行时 PxFrameBook.Decode 的口径**还原。

    .pxb 是 16bit RGBA4444，运行时解码规则是 `nibble * 17`（2 → 34），而 Python 侧
    read_pxb 为了看图还原成 `nibble << 4`（2 → 32）。sheet 必须是运行时看到的那一组值，
    否则两条后端会差 1/255~17/255 级，逐像素等价直接断掉：
      L = 色板序号 nibble * 17  →  运行时 pi = L/17 恰好还原序号
      A = alpha nibble * 17     →  与 RGBA4444 的 a4*17 完全对齐
    """
    a = np.asarray(frame.convert('RGBA')).astype(np.int32)
    gray = ((a[..., 0] >> 4) * 17).astype(np.uint8)
    alpha = ((a[..., 3] >> 4) * 17).astype(np.uint8)
    return np.dstack([gray, alpha])


def shelf_pack(boxes, max_w, max_h):
    """货架装箱：按高排序后逐行摆放，返回 [(x,y)] 与画布尺寸。"""
    order = sorted(range(len(boxes)), key=lambda i: (-boxes[i][1], -boxes[i][0]))
    pos = [(0, 0)] * len(boxes)
    x = y = shelf_h = 0
    used_w = 0
    for i in order:
        w, h = boxes[i]
        if x + w > max_w:
            x = 0
            y += shelf_h
            shelf_h = 0
        if y + h > max_h:
            raise SystemExit('单张 %d×%d 装不下，改 --max 分册' % (max_w, max_h))
        pos[i] = (x, y)
        x += w
        shelf_h = max(shelf_h, h)
        used_w = max(used_w, x)
    return pos, (used_w, y + shelf_h)


def write_png_la(path, arr):
    """写 8bit 灰度+alpha PNG（color type 4，逐行 filter=0，zlib -9）。"""
    h, w = arr.shape[:2]
    raw = bytearray()
    for row in range(h):
        raw.append(0)
        raw += arr[row].tobytes()

    def chunk(tag, data):
        c = struct.pack('>I', len(data)) + tag + data
        return c + struct.pack('>I', zlib.crc32(tag + data) & 0xFFFFFFFF)

    ihdr = struct.pack('>IIBBBBB', w, h, 8, 4, 0, 0, 0)
    with open(path, 'wb') as f:
        f.write(b'\x89PNG\r\n\x1a\n')
        f.write(chunk(b'IHDR', ihdr))
        f.write(chunk(b'IDAT', zlib.compress(bytes(raw), 9)))
        f.write(chunk(b'IEND', b''))


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--max', type=int, default=2048)
    ap.add_argument('--out', default=OUT)
    args = ap.parse_args()
    os.makedirs(args.out, exist_ok=True)

    frames = []          # [(unit, fi, array)]
    rects = []           # 对齐 frames 的 (w,h)
    for name, ax, ay in UNITS:
        path = os.path.join(BOOK, name + '.pxb')
        if not os.path.exists(path):
            raise SystemExit('缺图元帧书：' + path)
        book = read_any(path)
        for i, f in enumerate(book):
            arr = la_of(f)
            frames.append((name, i, arr))
            rects.append((arr.shape[1], arr.shape[0]))

    pos, (W, H) = shelf_pack(rects, args.max, args.max)
    W = (W + 3) // 4 * 4
    H = (H + 3) // 4 * 4
    sheet = np.zeros((H, W, 2), np.uint8)
    for (name, i, arr), (x, y) in zip(frames, pos):
        sheet[y:y + arr.shape[0], x:x + arr.shape[1]] = arr

    png = os.path.join(args.out, 'fx_atlas_0.png')
    write_png_la(png, sheet)

    units = {}
    for (name, i, arr), (x, y) in zip(frames, pos):
        u = units.setdefault(name, {'anchor': [0, 0], 'w': arr.shape[1], 'h': arr.shape[0], 'frames': []})
        u['frames'].append({'s': 0, 'x': x, 'y': y})
    for name, ax, ay in UNITS:
        units[name]['anchor'] = [ax, ay]

    manifest = {
        'version': 1,
        'format': 'la8',
        'sheets': [{'file': 'fx_atlas_0.png', 'w': W, 'h': H}],
        'units': units,
    }
    mpath = os.path.join(args.out, 'fx_atlas.json')
    with open(mpath, 'w') as f:
        json.dump(manifest, f, ensure_ascii=False, indent=1, sort_keys=True)

    size = os.path.getsize(png)
    msize = os.path.getsize(mpath)
    print('sheet %dx%d  frames=%d  png=%.1f KB  manifest=%.1f KB  raw_buffer=%.1f MB'
          % (W, H, len(frames), size / 1024.0, msize / 1024.0, W * H * 2 / 1048576.0))
    pb = 0
    for name, _ax, _ay in UNITS:
        pb += os.path.getsize(os.path.join(BOOK, name + '.pxb'))
    print('对应 .pxb 合计 %.1f KB  → sheet 为它的 %.0f%%'
          % (pb / 1024.0, 100.0 * size / pb))


if __name__ == '__main__':
    main()
