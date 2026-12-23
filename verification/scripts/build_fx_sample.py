#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""返工样板（或量产分片）交付物一键生成：渲染 → 门禁 → 干净 GIF / 8 格板 / 命中帧大图 / 基准 / 与 ⑦ 并排对照板。

用法：
    python3 verification/scripts/build_fx_sample.py \
        --fx px-tech-hengsao_atlas \
        --spec verification/ability/fxspec/px-tech-hengsao_atlas.json \
        --out verification/fx_samples/px-tech-hengsao_atlas \
        [--ref px-tech-yanlongjiang_longkou] [--aim 176] [--fps 30] [--skip-render]

产物（全在 --out 目录下）：
    _plain/f*.ppm             --bg none 的纯特效帧（量密度/色阶/偏蓝）
    frames/f*.ppm             --bg ground 的落地帧（GIF / 板子用）
    gate.json                 fx_accept_gate.py 输出（ok/bad/各项实测）
    bench.json                pxfx-render --bench 输出（avg_ms/p95/max/mem_books_kb）
    <fx>.gif                  无 dummies 干净 GIF（ground 帧，原生 30fps loop）
    <fx>_board.png            8 格时间轴对照板
    <fx>_hit_f<N>.png         命中帧 2× 放大单帧大图
    <fx>_vs_<ref>_board.png   与 ⑦ 并排对照板（按归一化进度 0→1 各取 8 帧；左 ⑦ / 右本条）
"""
import argparse
import glob
import json
import os
import subprocess
import sys

from PIL import Image, ImageDraw, ImageFont

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
sys.path.insert(0, os.path.join(REPO, 'verification', 'scripts'))
import check_tech37  # noqa: E402  (复用 make_gif / make_board / _font)

DOTNET = os.path.expanduser('~/dotnet8/dotnet')
RENDER_PROJ = os.path.join(REPO, 'tools', 'pxfx-render', 'pxfx-render.csproj')
RENDER_DLL = os.path.join(REPO, 'tools', 'pxfx-render', 'bin', 'Release', 'net8.0', 'pxfx-render.dll')
GATE = os.path.join(REPO, 'verification', 'scripts', 'fx_accept_gate.py')
ROSTER = os.path.join(REPO, 'verification', 'ability', 'tech_roster.json')


def run(cmd, **kw):
    return subprocess.run(cmd, check=True, capture_output=True, text=True, **kw)


def render(fx_id, out_dir, bg, fps, aim=None):
    if os.path.isdir(out_dir):
        for f in glob.glob(os.path.join(out_dir, 'f*.ppm')):
            os.remove(f)
    os.makedirs(out_dir, exist_ok=True)
    cmd = [DOTNET, RENDER_DLL, '--effect', fx_id, '--out', out_dir, '--bg', bg, '--fps', str(fps)]
    if aim is not None:
        cmd += ['--aim', str(aim)]
    run(cmd)
    return sorted(glob.glob(os.path.join(out_dir, 'f*.ppm')))


def ref_name(roster, fx_id):
    """从 roster 找该 fx 对应的中文名（找不到就用 fx_id）。"""
    try:
        data = json.load(open(roster, encoding='utf-8'))
        for law in data.get('laws', []) + data.get('extra', []):
            for t in law.get('techniques', []):
                fxs = t.get('fxIds') or t.get('fx_ids') or []
                if fx_id in fxs or t.get('fxId') == fx_id:
                    return t.get('name', fx_id)
    except Exception:
        pass
    return fx_id


def make_side_by_side(fx_files, ref_files, out_path, left_title, right_title, left_fps=30, right_fps=30, rows=8):
    """2 列 × 8 行并排对照板：按归一化进度各取 8 帧（同一进度横向对照体量/密度）。"""
    lw = 104
    cw, ch = 480, 270
    pad = 8
    head = 56
    W = lw + 2 * cw + 3 * pad
    H = head + rows * (ch + pad) + 14
    board = Image.new('RGB', (W, H), (14, 12, 11))
    dr = ImageDraw.Draw(board)
    title_f = ImageFont.truetype('/usr/share/fonts/opentype/noto/NotoSansCJK-Bold.ttc', 18)
    mid_f = ImageFont.truetype('/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc', 13)
    dr.text((pad, 8), '并排对照板 · 左：%s　右：%s' % (left_title, right_title), font=title_f, fill=(240, 230, 215))
    dr.text((lw + pad, 34), '%s（%d 帧 / %.2fs）' % (left_title, len(ref_files), (len(ref_files) - 1) / float(left_fps)),
            font=mid_f, fill=(200, 190, 175))
    dr.text((lw + 2 * pad + cw, 34), '%s（%d 帧 / %.2fs）' % (right_title, len(fx_files), (len(fx_files) - 1) / float(right_fps)),
            font=mid_f, fill=(200, 190, 175))
    for k in range(rows):
        t = k / float(rows - 1)
        li = int(round(t * (len(ref_files) - 1)))
        ri = int(round(t * (len(fx_files) - 1)))
        y = head + k * (ch + pad)
        dr.text((8, y + 8), '进度 %.0f%%' % (t * 100), font=mid_f, fill=(220, 210, 195))
        dr.text((8, y + 28), '左 %.2fs' % (li / float(left_fps)), font=mid_f, fill=(170, 160, 148))
        dr.text((8, y + 46), '右 %.2fs' % (ri / float(right_fps)), font=mid_f, fill=(170, 160, 148))
        lim = Image.open(ref_files[li]).convert('RGB')
        rim = Image.open(fx_files[ri]).convert('RGB')
        x1 = lw + pad
        x2 = lw + 2 * pad + cw
        board.paste(lim, (x1, y))
        board.paste(rim, (x2, y))
        dr.text((x1 + 4, y + 2), '⑦/f%d' % li, font=mid_f, fill=(255, 255, 255))
        dr.text((x2 + 4, y + 2), 'f%d' % ri, font=mid_f, fill=(255, 255, 255))
    os.makedirs(os.path.dirname(os.path.abspath(out_path)) or '.', exist_ok=True)
    board.save(out_path)
    return out_path


def make_grid(frames, title, out_path, fps=30, cols=4, cell=(480, 270)):
    """4×2 原始分辨率时间轴对照板：按等分时间轴取 8 帧，每格标 f 号与时间。"""
    rows = 2
    cells = cols * rows
    idx = [int(round(i * (len(frames) - 1) / float(cells - 1))) for i in range(cells)]
    pad, head = 8, 44
    W = cols * cell[0] + (cols + 1) * pad
    H = head + rows * (cell[1] + pad) + pad
    board = Image.new('RGB', (W, H), (14, 12, 11))
    dr = ImageDraw.Draw(board)
    title_f = ImageFont.truetype('/usr/share/fonts/opentype/noto/NotoSansCJK-Bold.ttc', 18)
    mid_f = ImageFont.truetype('/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc', 13)
    dr.text((pad, 8), '%s　·　%d 帧 / %dfps / %.2fs' % (title, len(frames), fps, (len(frames) - 1) / float(fps)),
            font=title_f, fill=(240, 230, 215))
    for k, i in enumerate(idx):
        im = Image.open(frames[i]).convert('RGB')
        x = pad + (k % cols) * (cell[0] + pad)
        y = head + (k // cols) * (cell[1] + pad)
        board.paste(im, (x, y))
        dr.text((x + 4, y + 2), 'f%d  %.2fs' % (i, i / float(fps)), font=mid_f, fill=(255, 255, 255))
    os.makedirs(os.path.dirname(os.path.abspath(out_path)) or '.', exist_ok=True)
    board.save(out_path)
    return out_path


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--fx', default='px-tech-hengsao_atlas')
    ap.add_argument('--spec', default='verification/ability/fxspec/px-tech-hengsao_atlas.json')
    ap.add_argument('--out', default='verification/fx_samples/px-tech-hengsao_atlas')
    ap.add_argument('--ref', default='px-tech-yanlongjiang_longkou')
    ap.add_argument('--aim', type=int, default=176)
    ap.add_argument('--fps', type=int, default=30)
    ap.add_argument('--skip-render', action='store_true')
    args = ap.parse_args()

    out = args.out if os.path.isabs(args.out) else os.path.join(REPO, args.out)
    spec_path = args.spec if os.path.isabs(args.spec) else os.path.join(REPO, args.spec)
    spec = json.load(open(spec_path, encoding='utf-8'))
    os.makedirs(out, exist_ok=True)

    if not os.path.exists(RENDER_DLL) or not args.skip_render:
        run([DOTNET, 'build', RENDER_PROJ, '-c', 'Release', '-v', 'q', '--nologo'])

    plain_dir = os.path.join(out, '_plain')
    frames_dir = os.path.join(out, 'frames')
    if args.skip_render and glob.glob(os.path.join(plain_dir, 'f*.ppm')) and glob.glob(os.path.join(frames_dir, 'f*.ppm')):
        plain = sorted(glob.glob(os.path.join(plain_dir, 'f*.ppm')))
        frames = sorted(glob.glob(os.path.join(frames_dir, 'f*.ppm')))
    else:
        plain = render(args.fx, plain_dir, 'none', args.fps)
        frames = render(args.fx, frames_dir, 'ground', args.fps, aim=args.aim)

    # 门禁
    gate_json = os.path.join(out, 'gate.json')
    g = subprocess.run([sys.executable, GATE, '--spec', spec_path, '--plain', plain_dir, '--json', gate_json],
                       capture_output=True, text=True)
    gate = json.loads(open(gate_json, encoding='utf-8').read())
    print('gate ok=%s bad=%s' % (gate['ok'], gate['bad']))

    # 干净 GIF + 8 格板
    gif = check_tech37.make_gif(frames, os.path.join(out, args.fx + '.gif'), args.fps)
    board = make_grid(frames, '%s  %s' % (spec.get('name', ''), args.fx),
                      os.path.join(out, args.fx + '_board.png'), fps=args.fps)
    # 命中帧大图（2× 最近邻）
    hi = int(gate.get('hit_idx', 0))
    hit_im = Image.open(frames[hi]).convert('RGB')
    big = hit_im.resize((hit_im.width * 2, hit_im.height * 2), Image.NEAREST)
    hit_png = os.path.join(out, '%s_hit_f%d.png' % (args.fx, hi))
    big.save(hit_png)

    # 基准（性能/内存）
    bench_out = run([DOTNET, RENDER_DLL, '--effect', args.fx, '--out', os.path.join(out, '_bench'),
                     '--bg', 'none', '--fps', str(args.fps), '--bench']).stdout.strip().splitlines()[-1]
    bench = json.loads(bench_out)
    bench_path = os.path.join(out, 'bench.json')
    with open(bench_path, 'w', encoding='utf-8') as fh:
        fh.write(bench_out + '\n')
    print('bench avg=%.3fs p95=%.3fs max=%.3fs mem_books=%dKB' % (
        bench['avg_ms'], bench['p95_ms'], bench['max_ms'], bench['mem_books_kb']))

    # 与 ⑦ 并排对照板
    side = None
    if args.ref:
        ref_dir = os.path.join(out, '_ref_' + args.ref)
        ref_files = render(args.ref, ref_dir, 'ground', args.fps)
        ref_title = '⑦ 炎龙降·龙口'
        ver = 'v5 环形斩' if args.fx.endswith('hengsao_atlas') else ('v4 背后焰翅' if args.fx == 'px-tech-huofenglin_fengyi' else '')
        fx_title = ('%s %s' % (spec.get('name', ''), ver)).strip()
        side = make_side_by_side(frames, ref_files, os.path.join(out, '%s_vs_%s_board.png' % (args.fx, args.ref)),
                                 ref_title, fx_title, args.fps, args.fps)
        print('side-by-side ->', side)

    summary = {
        'fx': args.fx, 'gate_ok': gate['ok'], 'gate_bad': gate['bad'],
        'dens_med': gate['dens_med'], 'dens_max': gate['dens_max'], 'hit_idx': gate['hit_idx'],
        'hit_dens': gate['hit_dens'], 'hit_width_frac': gate['hit_width_frac'],
        'levels_used': gate['levels_used'], 'edge_rough': gate['edge_rough'],
        'blue_px': gate['blue_px'], 'interior_gaps': gate['interior_gaps'],
        'bench': bench, 'gif': gif, 'board': board, 'hit_png': hit_png, 'side_by_side': side,
    }
    print(json.dumps(summary, ensure_ascii=False))
    return 0 if gate['ok'] else 1


if __name__ == '__main__':
    sys.exit(main())