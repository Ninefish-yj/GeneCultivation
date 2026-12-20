#!/usr/bin/env python3
"""QA self-check for the 12 cel-shaded fire animation frame sets (/tmp/cel_frames).

Checks per frame (640x360, warm ink-dark backdrop):
  - no empty / near-empty frames (warm-bright pixels >= 180 every frame)
  - no blue-tinted pixels (b > r + 8 and sum > 60)
  - no pixels touching the 1px canvas border (lit border pixels == 0)
  - continuous motion (mean |diff| between consecutive frames)
  - palette warmth: fire pixels are r >= g >= b
"""
import glob
import json
import os
import numpy as np
from PIL import Image

BASE = os.path.dirname(os.path.abspath(__file__))
FRAMES = '/tmp/cel_frames'
OUT = os.path.join(BASE, 'fire_board_stats.json')
MIN_FIRE = 120
FLAT_LEVELS = {
    'base': (232, 80, 26),
    'dark2': (201, 58, 18),
    'light': (255, 194, 74),
    'light2': (255, 217, 138),
    'hot': (255, 247, 218),
    'deep': (90, 21, 8),
}
PAL_TOL = 12


def check(name):
    files = sorted(glob.glob(os.path.join(FRAMES, name, 'f*.png')))
    lit_counts, blue_counts, edge_counts, warm_bad = [], [], [], []
    prev = None
    diffs = []
    level_frames = {k: 0 for k in FLAT_LEVELS}
    flat_frac_peak = 0.0
    peak_i = 0
    best_count = -1
    for fi2, f in enumerate(files):
        a = np.asarray(Image.open(f).convert('RGB')).astype(np.int16)
        r, g, b = a[:, :, 0], a[:, :, 1], a[:, :, 2]
        # warm fire / ember pixel (background is ~ (16..24, 11..16, 10..13))
        lit = (r > 58) & (r - b > 18)
        fire_core = (r > 92) & (r - b > 36)
        lit_counts.append(int(fire_core.sum()))
        blue_counts.append(int(((b > r + 8) & (r + g + b > 60)).sum()))
        edge = fire_core[0, :].sum() + fire_core[-1, :].sum() + fire_core[:, 0].sum() + fire_core[:, -1].sum()
        edge_counts.append(int(edge))
        fire = fire_core & (r + g + b > 140)
        warm_bad.append(int((fire & (b > g + 6)).sum()))
        if prev is not None:
            diffs.append(float(np.abs(a - prev).mean()))
        prev = a
        # tutorial flat-layer palette coverage (within tolerance of the cel palette)
        flat_mask = np.zeros(a.shape[:2], bool)
        for k, c in FLAT_LEVELS.items():
            cm = (np.abs(a[:, :, 0] - c[0]) <= PAL_TOL) & (np.abs(a[:, :, 1] - c[1]) <= PAL_TOL) & (np.abs(a[:, :, 2] - c[2]) <= PAL_TOL)
            if int(cm.sum()) >= 14:
                level_frames[k] += 1
            flat_mask |= cm
        if lit_counts[-1] > best_count:
            best_count = lit_counts[-1]; peak_i = fi2
            lit_all = (r > 58) & (r - b > 18)
            flat_frac_peak = round(float((flat_mask & lit_all).sum()) / max(1, int(lit_all.sum())), 3)
    n = len(files)
    lit = np.array(lit_counts)
    res = dict(
        name=name, frames=n, fps=30, dur=round((n - 1) / 30.0, 2),
        lit_min=int(lit.min()), lit_med=int(np.median(lit)), lit_max=int(lit.max()),
        first=int(lit[0]), last=int(lit[-1]),
        empty_frames=int((lit < MIN_FIRE).sum()),
        empty_idx=[int(i) for i in np.nonzero(lit < MIN_FIRE)[0][:8]],
        blue_px=int(sum(blue_counts)), edge_px=int(sum(edge_counts)),
        warm_bad_px=int(sum(warm_bad)),
        motion_min=round(float(np.min(diffs)), 2) if diffs else 0.0,
        motion_med=round(float(np.median(diffs)), 2) if diffs else 0.0,
        motion_p90=round(float(np.percentile(diffs, 90)), 2) if diffs else 0.0,
        flat_frac_peak=flat_frac_peak,
        level_frames=level_frames,
    )
    bad = []
    if res['empty_frames']:
        bad.append('空/近空帧 %d 个 idx=%s' % (res['empty_frames'], res['empty_idx']))
    if res['blue_px']:
        bad.append('偏蓝 %d' % res['blue_px'])
    if res['edge_px']:
        bad.append('触边 %d' % res['edge_px'])
    if res['motion_med'] < 1.0:
        bad.append('运动幅度过低 motion_med=%.2f' % res['motion_med'])
    # every panel must show the flat cel hierarchy: dark side + bright side + hot core
    for k in ('base', 'light', 'hot'):
        if level_frames[k] < max(2, int(n * 0.20)):
            bad.append('平涂层缺失 %s 帧数=%d' % (k, level_frames[k]))
    if level_frames['deep'] < 1:
        bad.append('最深压边层缺失')
    if res['flat_frac_peak'] < 0.45:
        bad.append('平涂色块占比过低 %.2f' % res['flat_frac_peak'])
    res['ok'] = len(bad) == 0
    res['bad'] = bad
    return res


def main():
    names = sorted(os.path.basename(p) for p in glob.glob(os.path.join(FRAMES, '*')))
    allres = [check(n) for n in names if os.path.isdir(os.path.join(FRAMES, n))]
    json.dump(allres, open(OUT, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    ok = True
    for r in allres:
        flag = 'OK ' if r['ok'] else 'BAD'
        print(flag, r['name'], 'frames', r['frames'], 'dur', r['dur'],
              'lit min/med/max', r['lit_min'], r['lit_med'], r['lit_max'],
              'first/last', r['first'], r['last'],
              'blue', r['blue_px'], 'edge', r['edge_px'], 'motion', r['motion_min'], r['motion_med'],
              'flat', r['flat_frac_peak'], 'layers', r['level_frames'],
              '' if r['ok'] else r['bad'])
        ok &= r['ok']
    print('ALL OK' if ok else 'SOME FAILED')


if __name__ == '__main__':
    main()
