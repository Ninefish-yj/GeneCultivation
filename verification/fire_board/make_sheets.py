#!/usr/bin/env python3
"""Build cel-style keyframe sheets (tutorial palette comparison), strips, overview and manifest."""
import glob
import json
import os
import sys

from PIL import Image, ImageDraw, ImageFont

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import fire_trace as ft

BASE = os.path.dirname(os.path.abspath(__file__))
FRAMES = '/tmp/cel_frames'
FONT = '/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc'
S = 640
CELL_W, CELL_H = 640, 360
PALETTE = [
    ('#FFF7DA', (255, 247, 218), '白热高光/火星'),
    ('#FFD98A', (255, 217, 138), '亮芯'),
    ('#FFC24A', (255, 194, 74), '亮部受光面'),
    ('#E8501A', (232, 80, 26), '外焰暗面'),
    ('#C93A12', (201, 58, 18), '暗部第二层'),
    ('#5A1508', (90, 21, 8), '最深压边/遮挡'),
]
METHOD = '外轮廓剪影(大形/长尖/缺口/脱体碎火) → 亮暗二分 → 暗部第二层 → 最深局部压边/前后遮挡 → 少量火星'

TITLES = {
    '01_overhead_arc': ('① 举剑回旋火弧', '过顶大回旋，火弧自左下卷过头顶到右侧'),
    '02_back_arc_wall': ('② 回身背斩·火墙', '低姿回身背斩，拱形火墙自身后倾泻'),
    '03_downslash_crescent': ('③ 过顶下劈·火月牙', '右向过顶下劈，月牙弧焰压向右侧'),
    '04_ring_pillars': ('④ 环身火柱', '低架，环身火柱/火环贴地喷发'),
    '05_rolling_wave': ('⑤ 贴地翻滚火浪', '贴地前冲，拱形火浪翻滚向前'),
    '06_vortex_beast': ('⑥ 火焰旋风·炎兽', '巨大火焰旋风拔起，凝出炎兽龙首'),
    '07_dragon_slash': ('⑦ 一斩成龙', '侧身横斩，火焰龙首带长焰尾向右冲出'),
    '08_fan_blades': ('⑧ 扇形焰刃', '低伏挥斩，4~5 道焰刃扇形散开'),
    '09_palm_beam': ('⑨ 推掌焰束', '立姿推掌，平行焰梭/焰束射向右侧'),
    '10_sweep_arc': ('⑩ 横扫火弧', '后仰横扫，横向火弧刀光绕身拉出长弧'),
    '11_c_vortex': ('⑪ 卷身烈焰旋风', '低蹲，身周巨大 C 形旋转火焰涡卷起'),
    '12_flame_shield': ('⑫ 焰盾', '站立，右侧竖起高大火焰盾/焰壁'),
}

MAPPING = {
    '01_overhead_arc': ('tq_huofenglin_yilve', '火凤临·翼掠'),
    '02_back_arc_wall': ('tq_xiaotianyan_zhangbi', '啸天炎·障壁'),
    '03_downslash_crescent': ('tq_yanchi_chilve', '焰翅·翅掠'),
    '04_ring_pillars': ('tq_huofenglin_fengzhu', '火凤临·封柱'),
    '05_rolling_wave': ('tq_chimang_zhalie', '炽蟒·炸裂'),
    '06_vortex_beast': ('tq_xiaotianyan_xuanchang', '啸天炎·旋场'),
    '07_dragon_slash': ('tq_yanlongjiang_longkou', '炎龙降·龙口'),
    '08_fan_blades': ('tq_xuanyan_xuanren', '旋焰·旋刃'),
    '09_palm_beam': ('tq_chuyan_kuaishi', '初炎·快矢'),
    '10_sweep_arc': ('tq_yanlun_fusao', '焰轮·辐扫'),
    '11_c_vortex': ('tq_xuanyan_woxin', '旋焰·涡心火'),
    '12_flame_shield': ('tq_lubi_hongbi', '炉壁·红壁'),
}
ALT_MAP = {
    '05_rolling_wave': ('tq_mentan_relang', '闷炭·热浪'),
    '07_dragon_slash': ('tq_yanlongjiang_zhuiying', '炎龙降·坠影'),
    '09_palm_beam': ('tq_luhou_hongliu', '炉喉·洪流'),
    '12_flame_shield': ('tq_longxi_rezhang', '龙息·热障'),
}


def font(size):
    try:
        return ImageFont.truetype(FONT, size)
    except Exception:
        return ImageFont.load_default()


def pil_frames(name):
    return sorted(glob.glob(os.path.join(FRAMES, name, 'f*.png')))


def caption_bar(dr, x, y, w, h, title, sub='', bg=(28, 18, 14)):
    dr.rectangle([x, y, x + w, y + h], fill=bg)
    dr.text((x + 10, y + 4), title, font=font(17), fill=(255, 232, 184))
    if sub:
        f2 = font(13)
        tw = dr.textlength(sub, font=f2)
        dr.text((x + w - tw - 10, y + 8), sub, font=f2, fill=(214, 172, 132))


def make_keyframes(spec, stats_by_name):
    name = spec.name
    files = pil_frames(name)
    n = len(files)
    title, desc = TITLES[name]
    fracs = [0.09, spec.charge + (spec.grow_end - spec.charge) * 0.35, 0.56, 0.68, 0.91]
    labels = ['① 蓄势 · 聚拢压缩', '② 涌出 · 沿分镜路径', '③ 成形 · 平涂分层',
              '④ 命中/铺开 · 碎火飞散', '⑤ 余晖 · 分层衰减']
    idxs = [min(n - 1, max(0, int(round(f * (n - 1))))) for f in fracs]
    foot = 74
    out = Image.new('RGB', (CELL_W * 3, 88 + (CELL_H + 42) * 2 + foot), (18, 13, 12))
    dr = ImageDraw.Draw(out)
    dr.text((14, 10), f'{title}  关键帧拼图 · 分层平涂 cel 重绘', font=font(25), fill=(255, 236, 196))
    dur = (n - 1) / 30.0
    sub = f'{dur:.2f}s · {n} 帧 @30fps · {spec.effect} · {desc}'
    dr.text((14, 42), sub, font=font(14), fill=(206, 168, 134))
    dr.text((14, 62), '教程法：' + METHOD, font=font(13), fill=(224, 176, 120))
    for i in range(5):
        fi = idxs[i]
        im = Image.open(files[fi]).convert('RGB')
        cx, cy = (i % 3) * CELL_W, 88 + (i // 3) * (CELL_H + 42)
        out.paste(im, (cx, cy))
        caption_bar(dr, cx, cy + CELL_H, CELL_W, 42, labels[i],
                    f'frame {fi:02d} · t={fi / 30.0:.2f}s')
    # 6th cell: original hand-drawn panel (trace source, never pasted as bitmap)
    panel = Image.open(os.path.join(BASE, 'panels', name + '.png')).convert('RGB')
    cell = Image.new('RGB', (CELL_W, CELL_H), (18, 13, 12))
    panel.thumbnail((CELL_W - 36, CELL_H - 36), Image.LANCZOS)
    cell.paste(panel, ((CELL_W - panel.width) // 2, (CELL_H - panel.height) // 2))
    cx, cy = 2 * CELL_W, 88 + (CELL_H + 42)
    out.paste(cell, (cx, cy))
    caption_bar(dr, cx, cy + CELL_H, CELL_W, 42, '手绘蓝本（轮廓/流场/色阶依据，非位图贴图）', 'user storyboard panel')
    # footer: tutorial palette comparison swatches
    fy = 88 + 2 * (CELL_H + 42) + 2
    dr.text((16, fy + 2), '教程分层色板对照（平涂，高斯模糊/渐变禁用）', font=font(15), fill=(255, 226, 176))
    x = 16
    for hexv, rgb, role in PALETTE:
        dr.rectangle([x, fy + 26, x + 40, fy + 58], fill=rgb, outline=(230, 200, 160))
        dr.text((x + 46, fy + 26), hexv, font=font(13), fill=(255, 236, 206))
        dr.text((x + 46, fy + 43), role, font=font(12), fill=(204, 164, 126))
        x += 318
    path = os.path.join(BASE, 'keyframes', name + '_keyframes.png')
    os.makedirs(os.path.dirname(path), exist_ok=True)
    out.save(path)
    return path, idxs


def make_strip(spec):
    name = spec.name
    files = pil_frames(name)
    n = len(files)
    start = min(max(0, int(round((spec.charge + 0.03) * (n - 1)))), max(0, n - 8))
    idxs = list(range(start, min(n, start + 8)))
    tw, th = 320, 180
    cols, rows = 4, 2
    head = 54
    rowh = th + 24
    out = Image.new('RGB', (tw * cols, head + rowh * rows), (18, 13, 12))
    dr = ImageDraw.Draw(out)
    title, _ = TITLES[name]
    dr.text((12, 8), f'{title}  连续过渡帧条', font=font(22), fill=(255, 236, 196))
    dr.text((12, 34), f'连续 8 帧 @30fps · frame {idxs[0]:02d}–{idxs[-1]:02d} · '
                      f'{idxs[0] / 30.0:.2f}s–{idxs[-1] / 30.0:.2f}s（出手→成形）',
            font=font(13), fill=(206, 168, 134))
    for j, fi in enumerate(idxs):
        im = Image.open(files[fi]).convert('RGB').resize((tw, th), Image.LANCZOS)
        cx = (j % cols) * tw
        cy = head + (j // cols) * rowh
        out.paste(im, (cx, cy))
        dr.text((cx + 8, cy + th + 4), f'#{fi:02d}  t={fi / 30.0:.2f}s', font=font(13), fill=(220, 180, 140))
        dr.rectangle([cx, cy, cx + tw - 1, cy + th - 1], outline=(44, 30, 24))
    path = os.path.join(BASE, 'strips', name + '_strip.png')
    os.makedirs(os.path.dirname(path), exist_ok=True)
    out.save(path)
    return path, idxs


def make_overview():
    card_w, img_w, img_h, cap_h = 426, 426, 240, 62
    cols, rows = 3, 4
    head = 74
    out = Image.new('RGB', (card_w * cols, head + rows * (img_h + cap_h)), (18, 13, 12))
    dr = ImageDraw.Draw(out)
    dr.text((16, 10), '火系手绘分镜 · 12 格分层平涂 cel 程序化重绘总览', font=font(28), fill=(255, 238, 200))
    dr.text((16, 46), '以手绘分镜为蓝本：外轮廓剪影→亮暗二分→暗部二层→最深压边→少量火星，所有色块逐帧形状变形；每格 1.2~1.5s @30fps · 640×360',
            font=font(15), fill=(206, 168, 134))
    for i, spec in enumerate(ft.SPECS):
        name = spec.name
        files = pil_frames(name)
        n = len(files)
        fi = int(round(0.56 * (n - 1)))
        im = Image.open(files[fi]).convert('RGB').resize((img_w, img_h), Image.LANCZOS)
        cx = (i % cols) * card_w
        cy = head + (i // cols) * (img_h + cap_h)
        out.paste(im, (cx, cy))
        title, desc = TITLES[name]
        dr.rectangle([cx, cy + img_h, cx + card_w, cy + img_h + cap_h], fill=(27, 18, 14))
        dr.text((cx + 10, cy + img_h + 5), title, font=font(19), fill=(255, 232, 184))
        dr.text((cx + 10, cy + img_h + 31), f'{spec.dur:.2f}s · {n}帧 · {spec.effect}',
                font=font(12), fill=(212, 170, 132))
        dr.rectangle([cx, cy, cx + card_w - 1, cy + img_h + cap_h - 1], outline=(48, 32, 24))
    path = os.path.join(BASE, 'fire_board_overview.png')
    out.save(path)
    return path


def main():
    stats = json.load(open(os.path.join(BASE, 'fire_board_stats.json'), encoding='utf-8'))
    stat_by = {r['name']: r for r in stats}
    manifest = []
    for spec in ft.SPECS:
        name = spec.name
        kp, kidx = make_keyframes(spec, stat_by)
        sp, sidx = make_strip(spec)
        title, desc = TITLES[name]
        n = len(pil_frames(name))
        m = dict(
            name=name, effect=spec.effect, title=title, desc=desc, style='cel-flat-layers',
            method=METHOD, palette=[h for h, _, _ in PALETTE],
            dur=round((n - 1) / 30.0, 2), frames=n, fps=30, size='640x360',
            gif=f'gifs/{name}.gif', keyframes=f'keyframes/{name}_keyframes.png',
            keyframe_indices=kidx, strip=f'strips/{name}_strip.png', strip_indices=sidx,
            suggested_technique={'id': MAPPING[name][0], 'name': MAPPING[name][1]},
            suggested_alt=({'id': ALT_MAP[name][0], 'name': ALT_MAP[name][1]} if name in ALT_MAP else None),
            qa={k: stat_by[name][k] for k in ('ok', 'lit_min', 'lit_med', 'lit_max', 'empty_frames',
                                              'blue_px', 'edge_px', 'motion_med', 'motion_p90',
                                              'flat_frac_peak', 'level_frames')},
        )
        manifest.append(m)
        print('built', kp, sp)
    ov = make_overview()
    print('overview', ov)
    json.dump(manifest, open(os.path.join(BASE, 'manifest.json'), 'w', encoding='utf-8'), ensure_ascii=False, indent=1)


if __name__ == '__main__':
    main()
