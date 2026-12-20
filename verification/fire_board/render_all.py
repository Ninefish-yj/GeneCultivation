#!/usr/bin/env python3
"""Render all 12 traced fire animations to GIFs (parallel) and keep frames for QA."""
import multiprocessing as mp
import os
import shutil
import subprocess
import sys
import time

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import fire_trace as ft

BASE = os.path.dirname(os.path.abspath(__file__))
FRAMES = '/tmp/tr_frames'
GIFS = os.path.join(BASE, 'gifs')
FPS = 30


def work(name):
    t0 = time.time()
    spec = [s for s in ft.SPECS if s.name == name][0]
    art = ft.TracedArt(spec)
    n = int(round(spec.dur * FPS))
    fdir = os.path.join(FRAMES, name)
    if os.path.isdir(fdir):
        shutil.rmtree(fdir)
    os.makedirs(fdir, exist_ok=True)
    prev = None
    for fi in range(n):
        t = fi / max(1, n - 1)
        im = ft.render_frame(art, t, n, fi, prev)
        im.save(os.path.join(fdir, 'f%03d.png' % fi))
        prev = np.asarray(im, np.float32)
    os.makedirs(GIFS, exist_ok=True)
    gif = os.path.join(GIFS, name + '.gif')
    cmd = ['ffmpeg', '-y', '-loglevel', 'error', '-framerate', str(FPS),
           '-i', os.path.join(fdir, 'f%03d.png'),
           '-vf', 'split[a][b];[a]palettegen=max_colors=128:stats_mode=full[p];'
                  '[b][p]paletteuse=dither=bayer:bayer_scale=3:diff_mode=rectangle',
           '-loop', '0', gif]
    subprocess.run(cmd, check=True)
    return name, n, round(time.time() - t0, 1), os.path.getsize(gif)


if __name__ == '__main__':
    names = [s.name for s in ft.SPECS]
    os.makedirs(FRAMES, exist_ok=True)
    with mp.Pool(4) as pool:
        for res in pool.imap_unordered(work, names):
            print(res, flush=True)
