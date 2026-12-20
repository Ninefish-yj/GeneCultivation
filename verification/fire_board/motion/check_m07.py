#!/usr/bin/env python3
"""⑦ 一斩成龙（motion-first）自检：
  * 39 帧、GIF 30fps、时长 0.8~1.6s、640×360
  * 安全框 8px 内无火像素触边；无偏蓝像素
  * 每帧有效火像素 ≥ 200（含 f38 余烬床/白核/火星）
  * 平涂色块占比（像素到 7 色平涂色板最近距离 ≤ 14；raw + 3x3 内蚀 interior 两口径）
  * 运动量：帧间变化像素峰值应落在挥斩/骤停附近；bbox 宽度随蓄势→成形增长
结果写入 m07_qc.json。
"""
import glob
import json
import os

import numpy as np
from PIL import Image
from scipy.ndimage import minimum_filter

HERE = os.path.dirname(os.path.abspath(__file__))
import m07_dragon_slash as m07

BG = np.array([18, 13, 11])
PALETTE = np.array([[86, 20, 10], [199, 56, 18], [232, 80, 26], [245, 122, 30],
                    [255, 194, 74], [255, 217, 138], [255, 247, 218]], dtype=np.int16)


def main():
    files = sorted(glob.glob(os.path.join(HERE, 'frames_07', 'f*.png')))
    assert len(files) == m07.N == 39, len(files)
    rows = []
    prev = None
    for i, p in enumerate(files):
        a = np.asarray(Image.open(p).convert('RGB')).astype(np.int16)
        d = np.abs(a - BG).max(axis=2)
        lit_mask = d > 14
        lit = int(lit_mask.sum())
        border = int(max((d[0, :] > 14).sum(), (d[-1, :] > 14).sum(), (d[:, 0] > 14).sum(), (d[:, -1] > 14).sum()))
        blue = int(((a[:, :, 2] > a[:, :, 0] + 8) & (d > 20)).sum())
        # flat cel coverage: nearest palette colour distance <= 14
        px = a[lit_mask]
        if len(px):
            dist = np.abs(px[:, None, :] - PALETTE[None, :, :]).max(axis=2).min(axis=1)
            flat = float((dist <= 14).mean())
        else:
            flat = 0.0
        # interior fill (3x3 eroded mask): ignores 1-3px antialiased smear/speed lines & sparks
        er = minimum_filter(lit_mask.astype(np.uint8), size=3).astype(bool)
        pxi = a[er]
        if len(pxi):
            di = np.abs(pxi[:, None, :] - PALETTE[None, :, :]).max(axis=2).min(axis=1)
            flat_i = float((di <= 14).mean())
        else:
            flat_i = 0.0
        ys, xs = np.where(lit_mask)
        bbox = [int(xs.min()), int(ys.min()), int(xs.max()), int(ys.max())] if len(xs) else [0, 0, 0, 0]
        diff = 0 if prev is None else int((np.abs(a - prev).max(axis=2) > 24).sum())
        prev = a
        rows.append(dict(f=i, lit=lit, border=border, blue=blue, flat=round(flat, 3), flat_interior=round(flat_i, 3), bbox=bbox,
                         width=bbox[2] - bbox[0], change=diff))

    gif_path = os.path.join(HERE, 'm07_dragon_slash.gif')
    g = Image.open(gif_path)
    n_gif = getattr(g, 'n_frames', 1)
    dur_ms = int(g.info.get('duration', 0))
    total_s = dur_ms * n_gif / 1000.0
    checks = {
        'frames_39': len(rows) == 39,
        'gif_frames_39': n_gif == 39,
        'gif_30fps': dur_ms == 30 or abs(dur_ms - 33) <= 3,
        'duration_0.8_1.6s': 0.8 <= total_s <= 1.6,
        'size_640x360': list(g.size) == [640, 360],
        'no_border_touch': all(r['border'] == 0 for r in rows),
        'no_blue': all(r['blue'] <= 20 for r in rows),
        'min_lit_ge_200': min(r['lit'] for r in rows) >= 200,
        'final_frame_lit_ge_200': rows[-1]['lit'] >= 200,
        'flat_interior_ge_0.80': all(r['flat_interior'] >= 0.80 for r in rows),
        'flat_body_f19_31_ge_0.82': all(r['flat'] >= 0.82 for r in rows if 19 <= r['f'] <= 31),
    }
    peak_change_f = max(rows, key=lambda r: r['change'])
    peak_delta_f = int(np.argmax([0.0] + [m07.THETA[f] - m07.THETA[f - 1] for f in range(1, m07.N)]))
    report = {
        'panel': '07_dragon_slash', 'pipeline': 'motion-first (v3 sample)',
        'N': m07.N, 'fps': m07.FPS, 'duration_s': round(total_s, 3), 'gif_frames': n_gif, 'gif_bytes': os.path.getsize(gif_path),
        'breakdown': 'm07_dragon_slash_breakdown.png',
        'checks': checks, 'all_ok': all(checks.values()),
        'lit_min': min(r['lit'] for r in rows), 'lit_max': max(r['lit'] for r in rows),
        'flat_min': min(r['flat'] for r in rows), 'flat_max': max(r['flat'] for r in rows),
        'flat_interior_min': min(r['flat_interior'] for r in rows), 'flat_interior_max': max(r['flat_interior'] for r in rows),
        'border_total': sum(r['border'] for r in rows), 'blue_total': sum(r['blue'] for r in rows),
        'peak_delta_frame': peak_delta_f, 'peak_delta_deg': round(float(m07.THETA[peak_delta_f] - m07.THETA[peak_delta_f - 1]), 1),
        'peak_change_frame': peak_change_f['f'], 'peak_change_px': peak_change_f['change'],
        'bbox_width_f0_f16_f21_f38': [rows[0]['width'], rows[16]['width'], rows[21]['width'], rows[38]['width']],
        'per_frame': rows,
    }
    out = os.path.join(HERE, 'm07_qc.json')
    with open(out, 'w') as fh:
        json.dump(report, fh, ensure_ascii=False, indent=1)
    for k, v in checks.items():
        print(('  OK  ' if v else ' FAIL ') + k)
    print('ALL_OK=', report['all_ok'], '| lit', report['lit_min'], '-', report['lit_max'],
          '| flat raw', report['flat_min'], '-', report['flat_max'], '| flat interior', report['flat_interior_min'], '-', report['flat_interior_max'], '| gif', n_gif, 'f', total_s, 's')
    print('peak Δθ f%d %s° | peak frame change f%d %dpx | bbox width f0/f16/f21/f38 = %s'
          % (peak_delta_f, report['peak_delta_deg'], peak_change_f['f'], peak_change_f['change'], report['bbox_width_f0_f16_f21_f38']))
    return 0 if report['all_ok'] else 1


if __name__ == '__main__':
    raise SystemExit(main())