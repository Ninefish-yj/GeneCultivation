#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""其余 126 条超能技巧特效的批量渲染自检（plain 底，逐帧扫描）。

用法：python3 verification/scripts/check_tech126.py [--workers 6] [--only suffix1,suffix2]
判据与 check_tech37.py 一致，另加触边检查：画布四边不得有亮点（防止被裁切）。
产物：verification/ability/tech126_stats.json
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

from PIL import Image

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
DOTNET = os.environ.get('DOTNET', os.path.expanduser('~/dotnet8/dotnet'))
DLL = os.path.join(REPO, 'tools', 'pxfx-render', 'bin', 'Release', 'net8.0', 'pxfx-render.dll')
SPEC_DIR = os.path.join(REPO, 'verification', 'ability', 'techspec')
OUT_JSON = os.path.join(REPO, 'verification', 'ability', 'tech126_stats.json')


def load_fx_ids(only=None):
    ids = []
    for p in sorted(glob.glob(os.path.join(SPEC_DIR, '*.json'))):
        base = os.path.basename(p)
        if base.startswith('_') or base == 'entries_data.json':
            continue
        d = json.load(open(p, encoding='utf-8'))
        entries = d.get('entries') if isinstance(d, dict) and 'entries' in d else [d] if isinstance(d, dict) else d
        for e in entries:
            for t in e.get('techniques', []):
                ids.append('px-tech-' + t['suffix'])
    if only:
        keep = set('px-tech-' + s for s in only.split(','))
        ids = [x for x in ids if x in keep]
    return sorted(set(ids))


def check_one(fx_id, bg='none'):
    tmp = tempfile.mkdtemp(prefix='tech126_')
    try:
        r = subprocess.run([DOTNET, DLL, '--effect', fx_id, '--out', tmp, '--bg', bg, '--fps', '30'],
                           stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, timeout=120)
        if r.returncode != 0:
            return {'id': fx_id, 'ok': False, 'bad': ['render失败: ' + r.stdout[-300:]]}
        files = sorted(glob.glob(os.path.join(tmp, 'f*.ppm')))
        if not files:
            return {'id': fx_id, 'ok': False, 'bad': ['无帧输出']}
        counts = []
        blue = 0
        edge = 0
        w = h = 0
        for f in files:
            im = Image.open(f).convert('RGB')
            w, h = im.size
            px = im.load()
            lit = 0
            for y in range(h):
                for x in range(w):
                    r0, g0, b0 = px[x, y]
                    if r0 + g0 + b0 > 24:
                        lit += 1
                        if b0 > r0 + 8:
                            blue += 1
                        if x == 0 or y == 0 or x == w - 1 or y == h - 1:
                            edge += 1
            counts.append(lit)
        n = len(counts)
        nonempty = [i for i, c in enumerate(counts) if c > 0]
        first = nonempty[0] if nonempty else -1
        last = nonempty[-1] if nonempty else -1
        gaps = [i for i in range(first, last + 1) if counts[i] == 0] if nonempty else []
        active = sorted(counts[i] for i in range(first, last + 1) if counts[i] > 0)
        med = active[len(active) // 2] if active else 0
        area = max(1, w * h)
        st = {
            'id': fx_id, 'frames': n, 'w': w, 'h': h,
            'first_nonempty': first, 'last_nonempty': last,
            'interior_gaps': gaps, 'trailing_empty': (n - 1 - last) if nonempty else n,
            'blue_px': blue, 'edge_px': edge,
            'px_min': active[0] if active else 0, 'px_med': med,
            'px_max': active[-1] if active else 0,
            'dens_med': round(med / area, 4),
            'dens_max': round(max(counts) / area, 4) if counts else 0.0,
        }
        bad = []
        if gaps:
            bad.append('夹空帧 %s' % gaps[:6])
        if blue > 0:
            bad.append('偏蓝 %d' % blue)
        if edge > 0:
            bad.append('触边 %d' % edge)
        if not (0.004 <= st['dens_med'] <= 0.12):
            bad.append('中位覆盖 %.4f' % st['dens_med'])
        if st['dens_max'] > 0.35:
            bad.append('峰值覆盖 %.4f' % st['dens_max'])
        if st['px_max'] and st['px_min'] and st['px_max'] / max(1, st['px_min']) < 1.2:
            bad.append('亮度无起伏')
        st['ok'] = len(bad) == 0
        st['bad'] = bad
        return st
    finally:
        shutil.rmtree(tmp, ignore_errors=True)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--workers', type=int, default=6)
    ap.add_argument('--only', default='')
    a = ap.parse_args()
    ids = load_fx_ids(a.only or None)
    print('checking %d fx (workers=%d)' % (len(ids), a.workers))
    results = []
    with ThreadPoolExecutor(max_workers=a.workers) as ex:
        for i, st in enumerate(ex.map(check_one, ids)):
            results.append(st)
            if not st['ok']:
                print('BAD', st['id'], st.get('bad'))
            elif (i + 1) % 30 == 0:
                print('..%d/%d' % (i + 1, len(ids)))
    bad = [x for x in results if not x['ok']]
    json.dump(results, open(OUT_JSON, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print('TOTAL=%d OK=%d BAD=%d -> %s' % (len(results), len(results) - len(bad), len(bad), OUT_JSON))
    return 0 if not bad else 1


if __name__ == '__main__':
    sys.exit(main())