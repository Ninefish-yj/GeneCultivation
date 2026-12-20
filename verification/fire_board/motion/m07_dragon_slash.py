#!/usr/bin/env python3
"""⑦ 一斩成龙 —— motion-first 火焰动画（动作先于造型）。

动作设计（不画火柴人，但每一帧都由这套发力链生成）：
  角色低架侧身、剑举过头后方 → 过顶大回环下劈至右前 → 骤停命中 → 顺势压剑余势。
  f0-9   预备/蓄势：重心下沉、剑往后上方拉（-148°→-170°），火被吸向剑尖压成小火结。
  f10-15 发力：剑尖绕肩过顶加速（每帧 8→22→32→42→46→36°），火沿剑尖轨迹扫成
         细长弧带（速度越快带越薄长），f13-15 叠 2~3 条错位残影弧线/smear + 速度线。
  f16    骤停命中：剑在第 16 帧骤停（Δθ 12°→回弹 -2°）；火因惯性前冲脱离剑尖，
         炸成朝右的放射爆团 + 冲击波断弧。
  f17-18 惯性延续：爆团拉长成火龙胎（上/下颚分开、角芽、鬃焰），外焰先出、亮部晚 2 帧。
  f19-24 成形 hold：饱满火龙（卷尾、驼峰背、大肚子、长吻、开合下颚、锯齿鬃焰）；
         每 2 帧换一个姿态（呼吸/翻身），亮芯、白热、最深压边依次滞后压上。
  f25-31 缓冲 follow-through：龙身借余势前冲拉长，尾部甩落碎火片，外焰从尾端开始蚀散。
  f32-38 余散 settle：躯干断成火块，外轮廓→暗部→亮部→亮芯依次熄灭，白热核心与余烬最后停留。

补充：模块拆分（每块保持单一职责、单文件 ≤ 800 行）：
  m07_spec.py                运动设计数据（THETA/PHASES/FRAME_NOTES/TIMELINE）
  m07_draw_charge_slash.py   f0-9 蓄势火结、f10-15 挥斩弧带 + smear
  m07_draw_burst_dragon.py   f16-18 骤停爆团/龙胎、f19-35 S 形火龙
  m07_draw_fx.py             碎火片/碎块/火星/冲击波/热浪/余晖
  m07_dragon_slash.py        本文件：帧组装 render_frame + GIF 输出 main
  make_breakdown_07.py       运动分解表 PNG
"""
import glob
import os
import subprocess
import sys

import numpy as np
from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import motion_kit as mk
from motion_kit import (C_BASE, C_MID, C_LIGHT, C_LIGHT2, arc_pts, ribbon_poly, draw_poly, Canvas)
from m07_spec import (N, FPS, HERE, THETA, DTHETA, SHOULDER, BLADE_R, PHASES, FRAME_NOTES, TIMELINE,
                      tip_of, tangent_of, phase_of)
from m07_draw_charge_slash import draw_charge, draw_slash
from m07_draw_burst_dragon import draw_burst, draw_dragon
from m07_draw_fx import draw_flakes_chunks, draw_sparks, draw_shock_and_heat, draw_shadow, draw_afterglow

# ----------------------------------------------------------------------------
# frame assembly
# ----------------------------------------------------------------------------
def render_frame(f):
    cv = Canvas()
    draw_shadow(cv, f)
    draw_shock_and_heat(cv, f)
    if 0 <= f <= 9:
        draw_charge(cv, f)
    elif 10 <= f <= 15:
        draw_slash(cv, f)
    elif 16 <= f <= 18:
        draw_burst(cv, f)
        # fading ribbon trail behind impact at f16-17
        if f == 16:
            for (r_off, a0, a1, wd, col) in ((0, -114, -6, 10.5, C_BASE), (12, -104, -22, 5.5, C_MID), (-10, -108, -28, 4.5, C_LIGHT2)):
                pts = arc_pts(SHOULDER[0], SHOULDER[1], BLADE_R + r_off, a0, a1, n=34)
                uu = np.linspace(0, 1, 34)
                draw_poly(cv.dr, ribbon_poly(pts, wd * np.sin(np.pi * np.clip(uu, 0, 1) ** 0.72) ** 0.75 * 0.5 + 0.2), col)
            # light streak still on the trail (lagging from slash)
            pts = arc_pts(SHOULDER[0], SHOULDER[1], BLADE_R - 3, -100, -34, n=26)
            uu = np.linspace(0, 1, 26)
            draw_poly(cv.dr, ribbon_poly(pts, 4.2 * np.sin(np.pi * uu) ** 0.7 * 0.5 + 0.2), C_LIGHT)
        elif f == 17:
            for (r_off, a0, a1, wd, col) in ((1, -108, -22, 7.0, C_BASE), (11, -94, -30, 3.2, C_MID)):
                pts = arc_pts(SHOULDER[0], SHOULDER[1], BLADE_R + r_off, a0, a1, n=24)
                uu = np.linspace(0, 1, 24)
                draw_poly(cv.dr, ribbon_poly(pts, wd * np.sin(np.pi * uu) ** 0.7 * 0.5 + 0.2), col)
    elif 19 <= f <= 35:
        draw_dragon(cv, f)
    draw_flakes_chunks(cv, f)
    draw_sparks(cv, f)
    draw_afterglow(cv, f)
    return cv.finish()


def main():
    frames_dir = os.path.join(HERE, 'frames_07')
    os.makedirs(frames_dir, exist_ok=True)
    for old in glob.glob(os.path.join(frames_dir, 'f*.png')):
        os.remove(old)
    frames = []
    for f in range(N):
        im = render_frame(f)
        im.save(os.path.join(frames_dir, 'f%03d.png' % f))
        frames.append(im)
    gif = os.path.join(HERE, 'm07_dragon_slash.gif')
    subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-framerate', str(FPS),
                    '-i', os.path.join(frames_dir, 'f%03d.png'),
                    '-vf', 'split[a][b];[a]palettegen=max_colors=64:stats_mode=full[p];'
                           '[b][p]paletteuse=dither=none:diff_mode=rectangle',
                    '-loop', '0', gif], check=True)
    print('rendered', N, 'frames ->', gif)


if __name__ == '__main__':
    main()
