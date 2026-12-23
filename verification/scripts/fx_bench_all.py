#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""全量性能实测：对 verification/ability/fxspec/*.json 的每一条调 `pxfx-render --bench`（单进程单条，
含冷启/多轮内存/帧耗），汇总 JSON + 控制台摘要。
用法：python3 verification/scripts/fx_bench_all.py [--workers 8] [--out file]
每条 bench JSON：effects/frames/cold_first_ms/avg_ms/p95_ms/max_ms/budget60_avg_pct/mem_books_kb/mem_after_rounds_kb
"""
import argparse
import concurrent.futures
import json
import os
import subprocess
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, '..', '..'))
DOTNET = os.path.expanduser('~/dotnet8/dotnet')
RENDER = os.path.join(REPO, 'tools', 'pxfx-render', 'bin', 'Release', 'net8.0', 'pxfx-render.dll')
SPEC_DIR = os.path.join(REPO, 'verification', 'ability', 'fxspec')
OUT_DEFAULT = os.path.join(REPO, 'verification', 'fx_bench_all.json')


def run_one(fx):
    try:
        r = subprocess.run([DOTNET, RENDER, '--effect', fx, '--bench'], capture_output=True, text=True, timeout=180)
        line = ''
        for l in (r.stdout or '').split('\n'):
            if l.strip().startswith('{'):
                line = l.strip()
        if not line:
            return {'fx_id': fx, 'ok': False, 'err': (r.stderr or r.stdout)[-200:]}
        d = json.loads(line)
        d['fx_id'] = fx
        d['ok'] = True
        return d
    except Exception as e:  # noqa
        return {'fx_id': fx, 'ok': False, 'err': str(e)[:200]}


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--workers', type=int, default=8)
    ap.add_argument('--out', default=OUT_DEFAULT)
    args = ap.parse_args()
    fxs = sorted(f[:-5] for f in os.listdir(SPEC_DIR) if f.endswith('.json'))
    res = []
    with concurrent.futures.ThreadPoolExecutor(max_workers=args.workers) as ex:
        for r in ex.map(run_one, fxs):
            res.append(r)
    with open(args.out, 'w', encoding='utf-8') as fh:
        json.dump(res, fh, ensure_ascii=False, indent=1)
    ok = [r for r in res if r.get('ok')]
    bad = [r for r in res if not r.get('ok')]
    if ok:
        avg = sorted(r['avg_ms'] for r in ok)
        p95 = sorted(r['p95_ms'] for r in ok)
        cold = sorted(r['cold_first_ms'] for r in ok)
        mb = sorted(r['mem_books_kb'] for r in ok)
        ma = sorted(r['mem_after_rounds_kb'] for r in ok)
        n = len(ok)
        print('BENCH total %d ok %d fail %d' % (len(res), n, len(bad)))
        print('avg_ms  mean %.3f  med %.3f  max %.3f  (>1.0: %d)' % (sum(avg) / n, avg[n // 2], avg[-1], sum(1 for x in avg if x > 1.0)))
        print('p95_ms  mean %.3f  med %.3f  max %.3f' % (sum(p95) / n, p95[n // 2], p95[-1]))
        print('cold    med %.1f  max %.1f' % (cold[n // 2], cold[-1]))
        print('mem_books_kb  med %.0f  max %.0f' % (mb[n // 2], mb[-1]))
        print('mem_after_rounds_kb  med %.0f  max %.0f  (>5120: %d)' % (ma[n // 2], ma[-1], sum(1 for x in ma if x > 5120)))
        for r in bad[:10]:
            print('FAIL', r['fx_id'], r.get('err', '')[:120])
    return 0 if not bad else 1


if __name__ == '__main__':
    sys.exit(main())