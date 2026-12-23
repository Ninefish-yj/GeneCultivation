#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""全量门禁巡检：对 verification/ability/fxspec/*.json 的每一条：
   pxfx-render --bg none 渲染 plain 帧 → fx_accept_gate.py 判定 → 汇总 JSON。
用法：python3 verification/scripts/fx_gate_all.py [--workers 6] [--only prefix] [--out file]
"""
import argparse
import concurrent.futures
import json
import os
import shutil
import subprocess
import sys
import tempfile

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, '..', '..'))
DOTNET = os.path.expanduser('~/dotnet8/dotnet')
RENDER = os.path.join(REPO, 'tools', 'pxfx-render', 'bin', 'Release', 'net8.0', 'pxfx-render.dll')
GATE = os.path.join(HERE, 'fx_accept_gate.py')
SPEC_DIR = os.path.join(REPO, 'verification', 'ability', 'fxspec')
OUT_DEFAULT = os.path.join(REPO, 'verification', 'fx_gate_all.json')


def run_one(fx):
    spec = os.path.join(SPEC_DIR, fx + '.json')
    tmp = tempfile.mkdtemp(prefix='fxg_')
    plain = os.path.join(tmp, 'p')
    try:
        r = subprocess.run([DOTNET, RENDER, '--effect', fx, '--out', plain, '--bg', 'none', '--fps', '30'],
                           capture_output=True, text=True)
        if r.returncode != 0 or not os.path.isdir(plain):
            return {'fx_id': fx, 'ok': False, 'bad': ['render fail rc=%d: %s' % (r.returncode, (r.stderr or r.stdout)[-200:])]}
        g = subprocess.run([sys.executable, GATE, '--spec', spec, '--plain', plain], capture_output=True, text=True)
        lines = [l for l in g.stdout.strip().split('\n') if l.strip().startswith('{')]
        if not lines:
            return {'fx_id': fx, 'ok': False, 'bad': ['gate no json: ' + (g.stderr or g.stdout)[-200:]]}
        return json.loads(lines[-1])
    finally:
        shutil.rmtree(tmp, ignore_errors=True)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--workers', type=int, default=6)
    ap.add_argument('--only', default='')
    ap.add_argument('--out', default=OUT_DEFAULT)
    args = ap.parse_args()
    fxs = sorted(f[:-5] for f in os.listdir(SPEC_DIR) if f.endswith('.json'))
    if args.only:
        fxs = [f for f in fxs if args.only in f]
    res = []
    with concurrent.futures.ThreadPoolExecutor(max_workers=args.workers) as ex:
        for i, r in enumerate(ex.map(run_one, fxs)):
            res.append(r)
            if not r.get('ok'):
                print('FAIL', r.get('fx_id'), '|', '; '.join(r.get('bad', [])[:3]))
    ok = sum(1 for r in res if r.get('ok'))
    print('TOTAL %d OK %d FAIL %d' % (len(res), ok, len(res) - ok))
    with open(args.out, 'w', encoding='utf-8') as fh:
        json.dump(res, fh, ensure_ascii=False, indent=1)
    return 0 if ok == len(res) else 1


if __name__ == '__main__':
    sys.exit(main())