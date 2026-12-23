#!/usr/bin/env python3
"""大分辨率并排对照板：左 ⑦ 炎龙降·龙口，右 本轮样板；8 行 × 2 列，每格 NEAREST 放大（默认 1.5× → 720×405），
像素笔触/锯齿边看得清。素材直接取 build_fx_sample.py 已产出的 frames/ 与 _ref_*/（ground 底帧）。"""
import argparse
import glob
import os

from PIL import Image, ImageDraw, ImageFont


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--fx-dir', required=True, help='verification/fx_samples/<id>')
    ap.add_argument('--fx-id', required=True)
    ap.add_argument('--ref-id', default='px-tech-yanlongjiang_longkou')
    ap.add_argument('--scale', type=float, default=1.5)
    ap.add_argument('--rows', type=int, default=8)
    ap.add_argument('--fps', type=int, default=30)
    ap.add_argument('--out', default='')
    a = ap.parse_args()

    fx_files = sorted(glob.glob(os.path.join(a.fx_dir, 'frames', '*.ppm')))
    ref_files = sorted(glob.glob(os.path.join(a.fx_dir, '_ref_' + a.ref_id, '*.ppm')))
    if not fx_files or not ref_files:
        raise SystemExit('missing frames: fx=%d ref=%d' % (len(fx_files), len(ref_files)))
    out_path = a.out or os.path.join(a.fx_dir, '%s_vs_%s_board_big.png' % (a.fx_id, a.ref_id))

    base_w, base_h = 480, 270
    cw, ch = int(round(base_w * a.scale)), int(round(base_h * a.scale))
    lw, pad, head = 118, 10, 64
    rows = a.rows
    W = lw + 2 * cw + 3 * pad
    H = head + rows * (ch + pad) + 14
    board = Image.new('RGB', (W, H), (14, 12, 11))
    dr = ImageDraw.Draw(board)
    title_f = ImageFont.truetype('/usr/share/fonts/opentype/noto/NotoSansCJK-Bold.ttc', 24)
    mid_f = ImageFont.truetype('/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc', 16)
    sm_f = ImageFont.truetype('/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc', 14)
    left_title, right_title = '⑦ 炎龙降·龙口', a.fx_id
    dr.text((pad, 8), '大分辨率并排对照板（每格 %d×%d，NEAREST %.1f×）· 左：%s　右：%s'
            % (cw, ch, a.scale, left_title, right_title), font=title_f, fill=(240, 230, 215))
    dr.text((lw + pad, 40), '%s（%d 帧 / %.2fs）' % (left_title, len(ref_files), (len(ref_files) - 1) / float(a.fps)),
            font=mid_f, fill=(200, 190, 175))
    dr.text((lw + 2 * pad + cw, 40), '%s（%d 帧 / %.2fs）' % (right_title, len(fx_files), (len(fx_files) - 1) / float(a.fps)),
            font=mid_f, fill=(200, 190, 175))
    x1 = lw + pad
    x2 = lw + 2 * pad + cw
    for k in range(rows):
        t = k / float(rows - 1)
        li = int(round(t * (len(ref_files) - 1)))
        ri = int(round(t * (len(fx_files) - 1)))
        y = head + k * (ch + pad)
        dr.text((8, y + 10), '进度 %.0f%%' % (t * 100), font=mid_f, fill=(220, 210, 195))
        dr.text((8, y + 34), '左 %.2fs' % (li / float(a.fps)), font=sm_f, fill=(170, 160, 148))
        dr.text((8, y + 56), '右 %.2fs' % (ri / float(a.fps)), font=sm_f, fill=(170, 160, 148))
        lim = Image.open(ref_files[li]).convert('RGB').resize((cw, ch), Image.NEAREST)
        rim = Image.open(fx_files[ri]).convert('RGB').resize((cw, ch), Image.NEAREST)
        board.paste(lim, (x1, y))
        board.paste(rim, (x2, y))
        dr.text((x1 + 6, y + 4), '⑦/f%d' % li, font=mid_f, fill=(255, 255, 255))
        dr.text((x2 + 6, y + 4), 'f%d' % ri, font=mid_f, fill=(255, 255, 255))
    board.save(out_path)
    print(out_path, board.size)


if __name__ == '__main__':
    main()