#!/usr/bin/env python3
"""One-shot rebuild of the cel-shaded fire board:
  1) cel_build.py      traced panels -> tutorial-style layered shape models (cel_models/*.pkl.gz)
  2) fire_cel.py       shape-level per-frame deformation render -> /tmp/cel_frames + gifs/*.gif
  3) check_fire_board  QA self-check -> fire_board_stats.json
  4) make_sheets.py    keyframes / strips / overview + manifest.json
"""
import os
import subprocess
import sys

BASE = os.path.dirname(os.path.abspath(__file__))
PY = sys.executable

STEPS = [
    ['cel_build.py'],
    ['fire_cel.py', '--workers', '4'],
    ['check_fire_board.py'],
    ['make_sheets.py'],
]

if __name__ == '__main__':
    for step in STEPS:
        cmd = [PY] + step
        print('>>', ' '.join(step), flush=True)
        subprocess.run(cmd, cwd=BASE, check=True)
    print('cel fire board pipeline complete')
