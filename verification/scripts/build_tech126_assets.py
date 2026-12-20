#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""其余 126 条超能技巧特效的素材生成：关键帧缓存 → 分链拼图 / 分品阶总览 / 代表 GIF。

用法：python3 verification/scripts/build_tech126_assets.py [--workers 6] [--skip-cache]
产物：
  verification/tech126_frames/<suffix>/k0..k5.png   每条技巧 6 个关键帧（ground 底）
  verification/tech126_boards/chain_<chain>.png    分链拼图（每条技巧一行 × 6 关键帧）
  verification/tech126_boards/quality_<grade>.png  分品阶总览（每条技巧命中定帧）
  verification/tech126_gifs/<suffix>/...           各品阶代表 GIF + 8 格对照板
"""
import argparse
import glob
import json
import os
import shutil
import subprocess
import sys
import tempfile
from concurrent.futures import ThreadPoolExecutor

from PIL import Image, ImageDraw, ImageFont

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
DOTNET = os.environ.get('DOTNET', os.path.expanduser('~/dotnet8/dotnet'))
DLL = os.path.join(REPO, 'tools', 'pxfx-render', 'bin', 'Release', 'net8.0', 'pxfx-render.dll')
SPEC_DIR = os.path.join(REPO, 'verification', 'ability', 'techspec')
ENTRIES = {e['id']: e for e in json.load(open(os.path.join(SPEC_DIR, 'entries_data.json'), encoding='utf-8'))}


def _fill_quality():
    """品质=同链最高 tier（与 AbilityQuality.GradeOf / gen_tech_126 同口径）。"""
    ceil = {}
    for e in ENTRIES.values():
        ceil[e['chain']] = max(ceil.get(e['chain'], 0), int(e['tier']))
    names = {1: 'F', 2: 'E', 3: 'D', 4: 'C', 5: 'B', 6: 'A', 7: 'S', 8: 'SS', 9: 'SSS'}
    for e in ENTRIES.values():
        e['quality'] = names[ceil[e['chain']]]


_fill_quality()
CACHE = os.path.join(REPO, 'verification', 'tech126_frames')
BOARDS = os.path.join(REPO, 'verification', 'tech126_boards')
GIFS = os.path.join(REPO, 'verification', 'tech126_gifs')

GRADES = ['F', 'E', 'D', 'C', 'B', 'A', 'S', 'SS', 'SSS']


def font(size=14):
    for p in ('/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc',
              '/usr/share/fonts/truetype/noto/NotoSansCJK-Regular.ttc',
              '/usr/share/fonts/truetype/wqy/wqy-zenhei.ttc',
              '/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf'):
        if os.path.exists(p):
            try:
                return ImageFont.truetype(p, size)
            except Exception:
                pass
    return ImageFont.load_default()


def load_items():
    items = []
    for p in sorted(glob.glob(os.path.join(SPEC_DIR, '*.json'))):
        base = os.path.basename(p)
        if base.startswith('_') or base == 'entries_data.json':
            continue
        d = json.load(open(p, encoding='utf-8'))
        entries = d['entries'] if isinstance(d, dict) and 'entries' in d else [d]
        for sp in entries:
            e = ENTRIES[sp['entry']]
            for i, t in enumerate(sp['techniques']):
                items.append({
                    'entry': e['id'], 'entryName': e['name'], 'chain': e['chain'],
                    'suffix': t['suffix'], 'id': 'tq_' + t['suffix'],
                    'name': t['name'], 'role': t.get('role', ''),
                    'motif': t['fx']['motif'], 'variant': t['fx']['variant'],
                    'hitU': float(t['fx'].get('hitU', 0.42)), 'idx': i,
                })
    items.sort(key=lambda x: (int(x['entry'].split('_')[1]), x['idx']))
    return items


def render_one(it):
    suf = it['suffix']
    out = os.path.join(CACHE, suf)
    if os.path.isdir(out) and len(glob.glob(os.path.join(out, 'k*.png'))) >= 4:
        meta = json.load(open(os.path.join(out, 'meta.json'), encoding='utf-8'))
        return it, meta
    os.makedirs(out, exist_ok=True)
    tmp = tempfile.mkdtemp(prefix='t126_')
    try:
        r = subprocess.run([DOTNET, DLL, '--effect', 'px-tech-' + suf, '--out', tmp, '--bg', 'ground', '--fps', '30'],
                           stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, timeout=120)
        files = sorted(glob.glob(os.path.join(tmp, 'f*.ppm')))
        if r.returncode != 0 or not files:
            print('RENDER FAIL', suf, r.stdout[-200:])
            return it, None
        n = len(files)
        hu = it['hitU']
        idxs = [int(n * 0.10), max(0, int(n * hu * 0.72) - 1), min(n - 1, int(n * hu)),
                min(n - 1, int(n * hu * 1.25) + 2), int(n * 0.62), int(n * 0.86)]
        im0 = Image.open(files[0]).convert('RGB')
        w, h = im0.size
        for k in range(6):
            Image.open(files[max(0, min(n - 1, idxs[k]))]).convert('RGB').save(os.path.join(out, 'k%d.png' % k))
        meta = {'w': w, 'h': h, 'frames': n}
        json.dump(meta, open(os.path.join(out, 'meta.json'), 'w', encoding='utf-8'))
        return it, meta
    finally:
        shutil.rmtree(tmp, ignore_errors=True)


def paste_cell(board, img, x, y, caption, fnt):
    board.paste(img, (x, y))
    d = ImageDraw.Draw(board)
    d.rectangle([x, y, x + img.width - 1, y + img.height - 1], outline=(52, 34, 24))
    d.text((x + 3, y + img.height + 2), caption, fill=(224, 196, 160), font=fnt)


def build_chain_boards(items):
    os.makedirs(BOARDS, exist_ok=True)
    chains = {}
    for it in items:
        chains.setdefault(it['chain'], []).append(it)
    fnt = font(12)
    made = []
    for chain, arr in chains.items():
        metas = [json.load(open(os.path.join(CACHE, x['suffix'], 'meta.json'), encoding='utf-8'))
                 for x in arr if os.path.isfile(os.path.join(CACHE, x['suffix'], 'meta.json'))]
        if not metas:
            continue
        w = max(m['w'] for m in metas)
        h = max(m['h'] for m in metas)
        cols = 6
        lab_h = 18
        title_h = 30
        sw = w
        W = 12 + cols * (sw + 4) + 150
        H = title_h + len(arr) * (h + lab_h + 4) + 8
        board = Image.new('RGB', (W, H), (14, 11, 10))
        d = ImageDraw.Draw(board)
        e0 = ENTRIES[arr[0]['entry']]
        d.text((8, 6), '%s  %s · %d 条超能 / %d 条技巧' % (chain, e0['quality'], len(set(x['entry'] for x in arr)), len(arr)),
               fill=(255, 228, 180), font=font(15))
        for r, it in enumerate(arr):
            y = title_h + r * (h + lab_h + 4)
            d.text((4, y + h // 2 - 6), it['suffix'][:20], fill=(190, 150, 110), font=fnt)
            for k in range(6):
                p = os.path.join(CACHE, it['suffix'], 'k%d.png' % k)
                if not os.path.isfile(p):
                    continue
                img = Image.open(p).convert('RGB')
                paste_cell(board, img, 12 + k * (sw + 4), y, it['name'] if k == 0 else '', fnt)
            d.text((12 + 6 * (sw + 4) + 6, y + 24), '%s\n%s\n%s#%d' % (it['entry'], it['entryName'], it['motif'], it['variant']),
                   fill=(240, 210, 170), font=fnt)
            d.text((12 + 6 * (sw + 4) + 6, y + 66), it['name'], fill=(255, 240, 210), font=font(14))
            d.text((12 + 6 * (sw + 4) + 6, y + 88), it['role'], fill=(200, 160, 120), font=fnt)
        path = os.path.join(BOARDS, 'chain_%s.png' % chain)
        board.save(path)
        made.append(path)
    return made


def build_quality_boards(items):
    os.makedirs(BOARDS, exist_ok=True)
    groups = {}
    for it in items:
        q = ENTRIES[it['entry']]['quality']
        groups.setdefault(q, []).append(it)
    fnt = font(11)
    made = []
    for q in GRADES:
        arr = groups.get(q, [])
        if not arr:
            continue
        cell_w, cell_h = 150, 99
        cols = 8
        rows = (len(arr) + cols - 1) // cols
        W = 12 + cols * (cell_w + 6)
        H = 36 + rows * (cell_h + 24) + 8
        board = Image.new('RGB', (W, H), (14, 11, 10))
        d = ImageDraw.Draw(board)
        d.text((8, 8), '品质 %s · %d 条技巧（命中余波定帧总览）' % (q, len(arr)), fill=(255, 228, 180), font=font(16))
        for i, it in enumerate(arr):
            p = os.path.join(CACHE, it['suffix'], 'k3.png')
            if not os.path.isfile(p):
                continue
            img = Image.open(p).convert('RGB').resize((cell_w, cell_h), Image.BILINEAR)
            cx = 12 + (i % cols) * (cell_w + 6)
            cy = 36 + (i // cols) * (cell_h + 24)
            board.paste(img, (cx, cy))
            d.rectangle([cx, cy, cx + cell_w - 1, cy + cell_h - 1], outline=(52, 34, 24))
            d.text((cx + 2, cy + cell_h + 2), '%s %s' % (it['suffix'][:18], it['motif'][:6]), fill=(224, 196, 160), font=fnt)
        path = os.path.join(BOARDS, 'quality_%s.png' % q)
        board.save(path)
        made.append(path)
    return made


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--workers', type=int, default=6)
    ap.add_argument('--skip-cache', action='store_true')
    a = ap.parse_args()
    os.makedirs(CACHE, exist_ok=True)
    items = load_items()
    print('items=%d' % len(items))
    metas = {}
    if not a.skip_cache:
        with ThreadPoolExecutor(max_workers=a.workers) as ex:
            for it, meta in ex.map(render_one, items):
                if meta:
                    metas[it['suffix']] = meta
        print('cached=%d/%d' % (len(metas), len(items)))
    print('chain boards:', len(build_chain_boards(items)))
    print('quality boards:', len(build_quality_boards(items)))


if __name__ == '__main__':
    main()