#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把 GameResources/ui/ability_icons 的 512×512 单色图标重打包成「索引色 PNG + tRNS」。

为什么能省一半还多：
  这批图标是「深红 #9B1C16 单色 + 只有 alpha 变化」的手绘剪影（alpha>0 的地方 RGB 只有一种）。
  原文件是 RGBA 全彩 4 通道，三个 RGB 通道完全相同，白存 4.95MB。
  改成 mode P（调色板 256 项全写同一个 RGB）+ tRNS 逐级 alpha：
    像素值 = 量化后的 alpha（0,17,...,255 共 16 级），tRNS = bytes(range(256))（下标即 alpha）
  → 任意标准 PNG 解码器（Unity Texture2D.LoadImage / NCMS Sprites.LoadSprite）还原出来
    仍是「深红单色 + 16 级透明」的 RGBA，**加载代码一行都不用改**。

约束：
  * 只动 512×512 且 alpha>0 处 RGB 唯一的图；其余（32×32 彩色小图标）跳过并列出，不量化色相。
  * 不改内容/命名/编号：文件名原样覆盖，备份原件放在 tools/ability_icons/src_icons/（不进包体）。
  * alpha 量化到 16 级：q = round(a/17)*17，和原件最大差 ≤8（半个步长）。

用法：
    python3 tools/ability_icons/repack_icons.py            # 重打包（先备份原件）
    python3 tools/ability_icons/repack_icons.py --check    # 只校验：解码后与备份原件逐像素比
    python3 tools/ability_icons/repack_icons.py --compare  # 出「原图 vs 重打包」放大对照图
"""
import argparse
import glob
import os
import shutil
import struct
import sys

import numpy as np
from PIL import Image

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
TARGET = os.path.join(REPO, 'GameResources', 'ui', 'ability_icons')
BACKUP = os.path.join(REPO, 'tools', 'ability_icons', 'src_icons')
COMPARE_PNG = os.path.join(REPO, 'verification', 'ability_icons_repack_compare.png')
LIMIT_BYTES = int(3.5 * 1024 * 1024)  # 与 tools/pxfx_book/asset_budget.py 的 --icons-limit-mb 默认 3.5 对齐（435 枚图标实测 3.06 MB）

# 兜底色：单色平涂图找不到唯一色时退回火系深红（见 Code/Realm/AbilityCodex/AbilityIconDb.cs）；
# 正常路径由图像自身 alpha>0 处的唯一 RGB 决定（火系深红 #9B1C16 / 水系冷蓝 #1B3E9B）。
FILL = (155, 28, 22)


def png_chunks(path):
    """返回 PNG 的 chunk 类型列表与 IHDR（用来确认 color type 3 + tRNS 真存在）。"""
    with open(path, 'rb') as f:
        d = f.read()
    assert d[:8] == b'\x89PNG\r\n\x1a\n', 'not png'
    p = 8
    kinds = []
    ihdr = None
    while p + 8 <= len(d):
        ln = struct.unpack_from('>I', d, p)[0]
        tag = d[p + 4:p + 8].decode('ascii')
        if tag == 'IHDR':
            ihdr = struct.unpack_from('>IIBBBBB', d, p + 8)
        kinds.append(tag)
        p += 12 + ln
    return kinds, ihdr


def eligible(im):
    """512×512 且 alpha>0 处 RGB 唯一 → 返回该 RGB；否则 None。"""
    if im.size != (512, 512):
        return None
    a = np.asarray(im.convert('RGBA'))
    m = a[..., 3] > 0
    if not m.any():
        return None
    cols = np.unique(a[m][:, :3].reshape(-1, 3), axis=0)
    if len(cols) != 1:
        return None
    return tuple(int(v) for v in cols[0])


def quantize_alpha(a):
    """16 级 alpha：round(a/17)*17 ∈ {0,17,...,255}，最大误差 8。"""
    a = a.astype(np.int32)
    return (np.clip((a + 8) // 17, 0, 15) * 17).astype(np.uint8)


def repack_one(src_path, dst_path, pFill=FILL):
    """原件 RGBA → 索引色 + tRNS PNG。返回 (before_bytes, after_bytes)。
    pFill 为原件 alpha>0 处的唯一 RGB（索引色板 256 项全写它）。"""
    im = Image.open(src_path).convert('RGBA')
    a = np.asarray(im)
    q = quantize_alpha(a[..., 3])
    idx = Image.fromarray(q, 'P')
    idx.putpalette(list(pFill) * 256)
    # transparency: 下标 i → alpha i（下标即量化后的 alpha 值 0/17/.../255）
    idx.save(dst_path, 'PNG', transparency=bytes(range(256)), optimize=True)
    return os.path.getsize(src_path), os.path.getsize(dst_path)


def cmd_apply(args):
    os.makedirs(BACKUP, exist_ok=True)
    files = sorted(glob.glob(os.path.join(TARGET, '*.png')))
    done, skipped = [], []
    for p in files:
        name = os.path.basename(p)
        im = Image.open(p)
        col = eligible(im)
        if col is None:
            skipped.append((name, im.size, im.mode))
            continue
        bak = os.path.join(BACKUP, name)
        if not os.path.exists(bak):
            # 备份原件（首次，逐字节复制）；已有备份则绝不覆盖（防止二次运行把压缩版当原件备份）
            shutil.copy2(p, bak)
        # 色板取原件自身的唯一平涂色（火深红 / 水冷蓝），找不到才退回 FILL。
        fill = eligible(Image.open(bak)) or FILL
        before, after = repack_one(bak, p, fill)
        done.append((name, before, after))
    tb = sum(x[1] for x in done)
    ta = sum(x[2] for x in done)
    print('重打包 %d 张（跳过 %d 张非单色/非 512 图）' % (len(done), len(skipped)))
    for name, b, a in done[:8]:
        print('  %-44s %6.1f KB → %5.1f KB  (%.0f%%)' % (name, b / 1024.0, a / 1024.0, 100.0 * a / b))
    print('  ... 其余 %d 张同理' % max(0, len(done) - 8))
    print('  136 类合计 %.2f MB → %.2f MB' % (tb / 1048576.0, ta / 1048576.0))
    if skipped:
        print('  跳过（未改）%d 张：' % len(skipped))
        for name, size, mode in skipped[:20]:
            print('    %-44s %s %s' % (name, size, mode))
    total = sum(os.path.getsize(p) for p in glob.glob(os.path.join(TARGET, '*.png')))
    print('  目录总计 %.2f MB（预算 %.1f MB）' % (total / 1048576.0, LIMIT_BYTES / 1048576.0))
    if total > LIMIT_BYTES:
        sys.stderr.write('超出 ability_icons 预算 %.1f MB\n' % (LIMIT_BYTES / 1048576.0))
        return 1
    return 0


def cmd_check(args):
    """逐张把当前文件解码回 RGBA，与备份原件比：RGB 相等（alpha>0 处）、alpha 差 ≤8。"""
    baks = sorted(glob.glob(os.path.join(BACKUP, '*.png')))
    if not baks:
        sys.stderr.write('没有备份原件：%s（先跑一次不带 --check）\n' % BACKUP)
        return 2
    bad = 0
    worst = 0
    for bak in baks:
        name = os.path.basename(bak)
        cur = os.path.join(TARGET, name)
        if not os.path.exists(cur):
            print('缺文件', name)
            bad += 1
            continue
        o = np.asarray(Image.open(bak).convert('RGBA'))
        c_im = Image.open(cur)
        kinds, ihdr = png_chunks(cur)
        c = np.asarray(c_im.convert('RGBA'))
        if c.shape != o.shape:
            print('尺寸不符', name, o.shape, c.shape)
            bad += 1
            continue
        if ihdr is None or ihdr[2] != 8 or ihdr[3] != 3 or 'tRNS' not in kinds:
            print('不是 8bit 索引色+tRNS:', name, 'ihdr=', ihdr, 'chunks=', set(kinds))
            bad += 1
            continue
        da = np.abs(c[..., 3].astype(np.int32) - o[..., 3].astype(np.int32)).max()
        worst = max(worst, int(da))
        if da > 8:
            print('alpha 差 >8:', name, da)
            bad += 1
            continue
        m = (o[..., 3] > 0) & (c[..., 3] > 0)
        if not np.array_equal(c[m][:, :3], o[m][:, :3]):
            print('RGB 不等:', name)
            bad += 1
            continue
        # 原 RGB 单一性（确保没有对有色图动手）
        mm = o[..., 3] > 0
        if len(np.unique(o[mm][:, :3].reshape(-1, 3), axis=0)) != 1:
            print('非单色图被压了:', name)
            bad += 1
    total = sum(os.path.getsize(p) for p in glob.glob(os.path.join(TARGET, '*.png')))
    print('校验 %d 张：不一致 %d 张，alpha 最大差 %d（≤8 合格）' % (len(baks), bad, worst))
    print('ability_icons 总计 %.2f MB（预算 %.1f MB）' % (total / 1048576.0, LIMIT_BYTES / 1048576.0))
    if bad or total > LIMIT_BYTES:
        return 1
    return 0


def cmd_compare(args):
    """「原图 vs 重打包」放大对照图：深色底 / 浅色底各一组，选 alpha 变化最大的图放中央放大。"""
    baks = sorted(glob.glob(os.path.join(BACKUP, '*.png')))
    if not baks:
        sys.stderr.write('没有备份原件\n')
        return 2
    # 选一张：中间 alpha 级最多（最能看出量化台阶）
    best = None
    for bak in baks:
        o = np.asarray(Image.open(bak).convert('RGBA'))
        n = len(np.unique(o[..., 3]))
        if best is None or n > best[1]:
            best = (bak, n)
    bak, _n = best
    name = os.path.basename(bak)
    cur = os.path.join(TARGET, name)
    o = Image.open(bak).convert('RGBA')
    c = Image.open(cur).convert('RGBA')

    # 512×512 整图缩到 256，再取一块 96×96 的局部 ×4 放大做目检
    full_o = o.resize((256, 256), Image.NEAREST)
    full_c = c.resize((256, 256), Image.NEAREST)
    # 找一块 alpha 变化密集区域
    aa = np.asarray(o)[..., 3].astype(np.float32)
    # 简单：取中心
    cx, cy = 256, 256
    crop_o = o.crop((cx - 48, cy - 48, cx + 48, cy + 48)).resize((384, 384), Image.NEAREST)
    crop_c = c.crop((cx - 48, cy - 48, cx + 48, cy + 48)).resize((384, 384), Image.NEAREST)

    dark = (24, 22, 28, 255)
    light = (236, 232, 224, 255)
    W = 4 * 400 + 60
    H = 2 * 400 + 40
    sheet = Image.new('RGBA', (W, H), (20, 20, 24, 255))
    panels = [
        (full_o, dark), (full_c, dark), (crop_o, dark), (crop_c, dark),
        (full_o, light), (full_c, light), (crop_o, light), (crop_c, light),
    ]
    for i, (im, bg) in enumerate(panels):
        x = 20 + (i % 4) * 400
        y = 20 + (i // 4) * 400
        cell = Image.new('RGBA', (384, 384), bg)
        cell.alpha_composite(im)
        sheet.alpha_composite(cell, (x, y))
    os.makedirs(os.path.dirname(COMPARE_PNG), exist_ok=True)
    sheet.convert('RGB').save(COMPARE_PNG)
    print('对照图 →', COMPARE_PNG, sheet.size, '（选图：%s）' % name)
    return 0


def main():
    ap = argparse.ArgumentParser()
    g = ap.add_mutually_exclusive_group()
    g.add_argument('--check', action='store_true')
    g.add_argument('--compare', action='store_true')
    args = ap.parse_args()
    if args.check:
        return cmd_check(args)
    if args.compare:
        return cmd_compare(args)
    return cmd_apply(args)


if __name__ == '__main__':
    sys.exit(main())