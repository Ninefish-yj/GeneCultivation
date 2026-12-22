#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""火系技巧特效单条验收门禁（对应 verification/fx_acceptance_standard.md 的 C/D/V/T 各条）。

用法：
    python3 verification/scripts/fx_accept_gate.py \
        --spec verification/ability/fxspec/px-tech-hengsao_atlas.json \
        --plain /tmp/h_v4/_plain [--json out.json] [--roster verification/ability/tech_roster.json]

输入：fxspec（per-tech 配置）+ `--bg none` 渲出的 plain 帧目录（f*.ppm）。
输出：一行 JSON（ok / bad / 各项实测值），退出码 0=全过，1=有门禁不过，2=用法/输入错误。

硬门槛（与标准文件同源）：
  V2 层：spec.layers ⊇ {base, body, core, spark, smoke}
  V3 色阶：全片用到色板阶数 ≥ 4
  V4 密度：中位 ≥ 0.15、峰值 ≥ 0.35
  V5 命中帧：命中窗口 [floor(hitTime*fps)-1, +1] 的密度峰值 ≥ 0.45
  V6 零覆盖：不得有连续 ≥3 帧全零；活动段内不得夹空帧
  V7 命中宽度：命中窗口内 lit 像素 x 跨度 / 画宽 ≥ 0.40
  V8 毛边：边界像素中至少 25% 与相邻 lit 像素亮度差 > 24
  N2 偏蓝：b > r + 8 的像素数 == 0
  D1/D2：spec 的 palette/durationSec/fps/frames 与 roster 完全相等（误差 0）
  T2 推进：主体段 lit 质心位移 ≥ 60px
  T1 发力：主体段首帧密度 / 起手末帧密度 ≥ 1.5（或主体首帧已出现）
  T6 形体演化（motion=expand 的自心动画类）：主体段相邻帧「包围盒归一化 64×64 剪影」IoU 中位 δ=1−IoU ≥ 0.14
     —— 否决「同一张静态图缩放/淡入/抖动冒充动画」；要求每帧主体形状真的在变形（收翼→展翼→下压→余烬）
"""
import argparse
import json
import math
import os
import re
import sys

import numpy as np
from PIL import Image

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ROSTER_DEFAULT = os.path.join(REPO, 'verification', 'ability', 'tech_roster.json')
ATLAS_CS = os.path.join(REPO, 'Code', 'Combat', 'Fx', 'PixelFx', 'PxFireAtlas.cs')

# 观感硬门槛（与 fx_acceptance_standard.md 一致）
MIN_MED = 0.15
MIN_MAX = 0.35
MIN_HIT = 0.45
MIN_LEVELS = 4
MIN_HIT_WIDTH = 0.40
ZERO_RUN = 3
MIN_EDGE_ROUGH = 0.25
MIN_PUSH_PX = 60.0
MIN_EXPAND_RATIO = 1.8
MIN_LAUNCH_JUMP = 1.5
MIN_SHAPE_DELTA = 0.14      # T6 相邻帧归一化剪影 IoU 中位 δ 下限（静态定姿缩放/淡入 ≈ 0.05–0.09）
SHAPE_NORM = 64             # T6 剪影归一化到 64×64 再算 IoU（消掉整体缩放/平移）
REQUIRED_LAYERS = ('base', 'body', 'core', 'spark', 'smoke')

# kind → PxArchetype 枚举（PxActionArchetype.cs：WeaponSlash/PalmFinger/LegFoot/ProjectileSummon/DomainAura）
KIND_TO_ARCH = {
    'WeaponSlash': ('WeaponSlash',),
    'Ranged': ('ProjectileSummon',),
    'Projectile': ('ProjectileSummon',),
    'Summon': ('ProjectileSummon',),
    'Melee': ('WeaponSlash', 'PalmFinger', 'LegFoot'),
    'Field': ('DomainAura',),
    'Dash': ('ProjectileSummon', 'LegFoot'),
    'Mobility': ('ProjectileSummon', 'LegFoot'),
    # Hex/Boon/Oracle：roster 里占比最大的三类（Hex 107 / Boon 70），此前门禁表漏登记 → D4 必挂。
    # 咒蚀/束缚/壁垒/笼罩类表现上是「场/造物」，归 DomainAura 或 ProjectileSummon 都不违枚举语义。
    'Hex': ('DomainAura', 'ProjectileSummon'),
    'Boon': ('DomainAura', 'ProjectileSummon'),
    'Oracle': ('DomainAura', 'ProjectileSummon'),
}


def hex_to_rgb(h):
    h = h.strip().lstrip('#')
    return int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16)


def load_atlas_units():
    try:
        s = open(ATLAS_CS, encoding='utf-8').read()
        return set(re.findall(r'public const string \w+ = "([a-z_]+)";', s))
    except OSError:
        return set()


def find_roster_tech(roster, tech_id):
    for law in roster.get('laws', []) + roster.get('extra', []):
        for t in law.get('techniques', []):
            if t.get('id') == tech_id:
                return t
    return None


def load_frames(files):
    arrs = []
    for f in files:
        im = Image.open(f).convert('RGB')
        arrs.append(np.asarray(im).astype(np.int32))
    return arrs


def measure(arrs, pal, fps, hit_time, frames_expected):
    n = len(arrs)
    H, W = arrs[0].shape[:2]
    dens = []
    lums = []
    lit_masks = []
    blue = 0
    for a in arrs:
        lit = (a.sum(axis=2) > 24)
        lit_masks.append(lit)
        r, g, b = a[..., 0], a[..., 1], a[..., 2]
        blue += int(((b > r + 8) & lit).sum())
        dens.append(float(lit.sum()) / (W * H))
        lums.append(float(a.sum()) / 1e6)          # 光量（T2 expandMetric=light 用）
    nonzero = [i for i, x in enumerate(dens) if x > 0]
    first = nonzero[0] if nonzero else -1
    last = nonzero[-1] if nonzero else -1
    interior_gaps = [i for i in range(first, last + 1) if dens[i] == 0] if nonzero else []
    # 连续零覆盖
    run = best_run = 0
    for x in dens:
        if x == 0:
            run += 1
            best_run = max(best_run, run)
        else:
            run = 0
    active_sorted = sorted(dens[i] for i in nonzero)
    med = active_sorted[len(active_sorted) // 2] if active_sorted else 0.0
    mx = max(dens) if dens else 0.0

    # 命中窗口
    hi = int(math.floor(hit_time * fps + 1e-6))
    win = [i for i in (hi - 1, hi, hi + 1) if 0 <= i < n]
    hit_dens = max((dens[i] for i in win), default=0.0)
    hit_idx = max(win, key=lambda i: dens[i]) if win else 0
    # 命中宽度：命中窗口内 lit 像素 x 跨度最大的一帧
    hit_w_frac = 0.0
    for i in win:
        xs = np.flatnonzero(lit_masks[i].any(axis=0))
        if xs.size:
            hit_w_frac = max(hit_w_frac, float(xs[-1] - xs[0] + 1) / W)

    # 色阶：lit 像素最近色映射到 palette
    palarr = np.array([hex_to_rgb(c) for c in pal], np.int32)   # [P,3]
    used = np.zeros(len(palarr), bool)
    off_pal = 0
    lit_total = 0
    for i in nonzero:
        a = arrs[i][lit_masks[i]]          # [N,3]
        if a.size == 0:
            continue
        lit_total += len(a)
        d2 = ((a[:, None, :] - palarr[None, :, :]) ** 2).sum(axis=2)
        idx = d2.argmin(axis=1)
        dm = d2[np.arange(len(a)), idx]
        off_pal += int((dm > 0).sum())
        for j in np.unique(idx):
            used[j] = True
    levels = int(used.sum())

    # 毛边 V8：边界像素中，与 4 邻居 lit 像素亮度差 > 24 的占比
    bnd = 0
    rough = 0
    for i in nonzero:
        m = lit_masks[i]
        if not m.any():
            continue
        lum = (arrs[i][..., 0] * 0.3 + arrs[i][..., 1] * 0.6 + arrs[i][..., 2] * 0.1)
        up = np.zeros_like(m); up[1:] = m[:-1]
        dn = np.zeros_like(m); dn[:-1] = m[1:]
        lf = np.zeros_like(m); lf[:, 1:] = m[:, :-1]
        rt = np.zeros_like(m); rt[:, :-1] = m[:, 1:]
        boundary = m & ~(up & dn & lf & rt)
        if not boundary.any():
            continue
        bnd += int(boundary.sum())
        # 与任意 lit 邻居的亮度差
        diff = np.zeros_like(lum)
        du = np.zeros_like(lum); du[1:] = np.abs(lum[1:] - lum[:-1])
        dd = np.zeros_like(lum); dd[:-1] = np.abs(lum[:-1] - lum[1:])
        dl = np.zeros_like(lum); dl[:, 1:] = np.abs(lum[:, 1:] - lum[:, :-1])
        dr = np.zeros_like(lum); dr[:, :-1] = np.abs(lum[:, :-1] - lum[:, 1:])
        diff = np.maximum(np.maximum(du, dd), np.maximum(dl, dr))
        rough += int(((diff > 24) & boundary).sum())
    edge_rough = float(rough) / bnd if bnd else 0.0

    return {
        'frames': n, 'W': W, 'H': H,
        'dens_med': round(med, 4), 'dens_max': round(mx, 4),
        'hit_idx': hit_idx, 'hit_dens': round(hit_dens, 4),
        'hit_width_frac': round(hit_w_frac, 4),
        'levels_used': levels, 'offs_special': off_pal, 'lit_px_total': lit_total,
        'blue_px': blue,
        'first_nonempty': first, 'last_nonempty': last,
        'interior_gaps': interior_gaps, 'longest_zero_run': best_run,
        'edge_rough': round(edge_rough, 3),
        '_dens': dens, '_lit': lit_masks, '_light': lums,
    }


def stage_check(st, spec, fps):
    """D3/T1/T2：每段有非零帧；主体段密度跃升；主体段质心位移。"""
    n = st['frames']
    dens = st['_dens']
    lit = st['_lit']
    windows = spec.get('stageWindows') or []
    bad = []
    info = []
    for si, w in enumerate(windows):
        a = int(round(w[0] * fps))
        b = min(n, int(round(w[1] * fps)))
        seg = dens[a:b]
        nz = [x for x in seg if x > 0]
        mean = sum(nz) / len(nz) if nz else 0.0
        info.append({'stage': si, 'frames': [a, b], 'nonzero': len(nz), 'mean_dens': round(mean, 4)})
        if not nz:
            bad.append('stage%d 无覆盖帧' % si)
    # T1：主体段首帧 / 起手末帧
    if len(windows) >= 2:
        a1 = int(round(windows[0][1] * fps))
        a2 = min(n - 1, int(round(windows[1][0] * fps)))
        prev = max(dens[max(0, a1 - 1)], 1e-4)
        cur = dens[a2]
        if cur < prev * MIN_LAUNCH_JUMP:
            bad.append('T1 主体首帧未跃升: %.4f / %.4f = %.2f < %.1f' % (cur, prev, cur / prev, MIN_LAUNCH_JUMP))
    # T2：主体段推进 —— motion=push（默认）：质心位移 ≥60px；
    #      motion=expand（以自身为中心展开的术式，如 凤翼/护体/领域）：主体段 lit 包围盒对角线最大 / 首帧 ≥1.8×
    motion = spec.get('motion', 'push')
    if len(windows) >= 2:
        a = int(round(windows[1][0] * fps))
        b = min(n, int(round(windows[1][1] * fps)))
        cxs = []
        diags = []
        for i in range(a, b):
            if dens[i] > 0:
                ys, xs = np.nonzero(lit[i])
                cxs.append(float(xs.mean()))
                diags.append(float(math.hypot(xs.max() - xs.min() + 1, ys.max() - ys.min() + 1)))
        if motion == 'expand':
            if spec.get('expandMetric', 'bbox') == 'light':
                # 整段动画帧书类（视频抽帧，火焰拖尾自 f0 起就铺满画幅 → 包围盒常满幅、比不出展开）：
                # 「展开」改判规模扩张 = 主体段单帧光量峰值 / 起手段（stage0）平均光量 ≥ 1.8×
                a0 = int(round(windows[0][0] * fps))
                b0 = int(round(windows[0][1] * fps))
                lums = st['_light']
                base = sum(lums[a0:b0]) / max(1, b0 - a0)
                peak = max(lums[a:b]) if b > a else 0.0
                ratio = peak / max(base, 1e-6)
                if ratio < MIN_EXPAND_RATIO:
                    bad.append('T2 主体段展开不足（光量口径）: 峰值 %.2f / 起手均值 %.2f = %.2f× < %.1f×'
                               % (peak, base, ratio, MIN_EXPAND_RATIO))
                info.append({'motion': 'expand', 'metric': 'light', 'stage0_light_mean': round(base, 2),
                             'stage1_light_max': round(peak, 2), 'stage1_expand_x': round(ratio, 2),
                             'stage1_centroid_dx': round(cxs[-1] - cxs[0], 1) if len(cxs) >= 2 else 0.0})
            elif len(diags) >= 2:
                ratio = max(diags) / max(diags[0], 1.0)
                if ratio < MIN_EXPAND_RATIO:
                    bad.append('T2 主体段展开不足: 包围盒对角线扩张 %.2f× < %.1f×' % (ratio, MIN_EXPAND_RATIO))
                info.append({'motion': 'expand', 'stage1_expand_x': round(ratio, 2), 'stage1_centroid_dx': round(cxs[-1] - cxs[0], 1) if len(cxs) >= 2 else 0.0})
        elif len(cxs) >= 2:
            span = cxs[-1] - cxs[0]
            if abs(span) < MIN_PUSH_PX:
                bad.append('T2 主体段质心位移不足: %.1fpx < %.0fpx' % (span, MIN_PUSH_PX))
            info.append({'motion': 'push', 'stage1_centroid_dx': round(span, 1)})
    # T6 形体演化：相邻帧主体形状必须有形变/位移（否决「同一张静态图缩放/淡入冒充动画」）
    #   口径：逐帧 lit 掩码裁到自身包围盒 → 最近邻缩到 64×64（消掉整体缩放/平移的假象）→ 相邻帧 IoU；
    #   中位 δ = 1 − IoU 须 ≥ MIN_SHAPE_DELTA。整段同一张图只缩放/淡入时归一化剪影几乎重合，δ ≈ 0.05–0.09；
    #   真连续动画（龙口 ⑦ / 凤翼 v3 整段视频抽帧）δ ≈ 0.20–0.23。
    if motion == 'expand' and len(windows) >= 2:
        a = int(round(windows[1][0] * fps))
        b = min(n, int(round(windows[1][1] * fps)))
        masks = []
        for i in range(a, b):
            m = lit[i]
            if not m.any():
                continue
            ys, xs = np.nonzero(m)
            crop = m[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
            im = Image.fromarray((crop * 255).astype(np.uint8)).resize((SHAPE_NORM, SHAPE_NORM), Image.NEAREST)
            masks.append(np.asarray(im) > 127)
        ds = []
        for k in range(1, len(masks)):
            u = int(np.logical_or(masks[k - 1], masks[k]).sum())
            inter = int(np.logical_and(masks[k - 1], masks[k]).sum())
            if u > 0:
                ds.append(1.0 - float(inter) / float(u))
        med_d = float(np.median(ds)) if ds else 0.0
        frac25 = (float(sum(1 for x in ds if x >= 0.25)) / len(ds)) if ds else 0.0
        info.append({'motion': 'expand', 'stage1_shape_delta_med': round(med_d, 3),
                     'stage1_shape_delta_ge25_frac': round(frac25, 3)})
        min_d = float(spec.get('minShapeDelta', MIN_SHAPE_DELTA))
        if med_d < min_d:
            bad.append('T6 主体段相邻帧形状形变不足（疑似静态图缩放冒充动画）: 中位 δ=%.3f < %.2f' % (med_d, min_d))
    return bad, info


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--spec', required=True)
    ap.add_argument('--plain', required=True)
    ap.add_argument('--json', default='')
    ap.add_argument('--roster', default=ROSTER_DEFAULT)
    args = ap.parse_args()

    spec = json.load(open(args.spec, encoding='utf-8'))
    files = sorted(f for f in os.listdir(args.plain) if f.endswith('.ppm') or f.endswith('.png'))
    files = [os.path.join(args.plain, f) for f in files]
    if not files:
        print(json.dumps({'error': '无帧', 'dir': args.plain}, ensure_ascii=False))
        return 2
    bad = []

    # ---- 定义一致（对 roster） ----
    roster = {}
    if os.path.exists(args.roster):
        roster = json.load(open(args.roster, encoding='utf-8'))
    tech = find_roster_tech(roster, spec.get('tech_id', '')) if roster else None
    if tech is not None:
        rpal = [c.upper() for c in tech.get('palette', [])]
        spal = [c.upper() for c in spec.get('palette', [])]
        if rpal != spal:
            bad.append('D1 色板与 roster 不一致: %s vs %s' % (spal, rpal))
        fx = tech.get('fxDesign') or {}
        if fx:
            for k in ('durationSec', 'fps', 'frames'):
                if k in fx and fx[k] != spec.get(k):
                    bad.append('D2 %s 不一致: spec=%s roster=%s' % (k, spec.get(k), fx[k]))
            if len(fx.get('stages', [])) > len(spec.get('stages', [])):
                bad.append('D3 stages 段数少于 roster: %d < %d' % (len(spec.get('stages', [])), len(fx['stages'])))
    else:
        if spec.get('specSource') != 'inferred':
            bad.append('roster 找不到 tech_id 且 specSource 非 inferred: %s' % spec.get('tech_id'))

    # ---- D4：kind → 5 类原型 ----
    k = spec.get('kind', '')
    if k not in KIND_TO_ARCH:
        bad.append('D4 kind 不在 5 类原型映射内: %s' % k)
    elif spec.get('archetype', '') not in KIND_TO_ARCH[k]:
        bad.append('D4 archetype 与 kind 不匹配: %s / %s' % (k, spec.get('archetype')))

    # ---- D3：stageWindows 连续覆盖整段、段数 = stages 数 ----
    wins = spec.get('stageWindows') or []
    dur = float(spec.get('durationSec', 0))
    if len(wins) != len(spec.get('stages', [])):
        bad.append('D3 stageWindows 段数 %d != stages 段数 %d' % (len(wins), len(spec.get('stages', []))))
    elif wins:
        if abs(wins[0][0]) > 1e-6 or abs(wins[-1][1] - dur) > 1e-6:
            bad.append('D3 stageWindows 未覆盖 [0, %.2f]: %s..%s' % (dur, wins[0][0], wins[-1][1]))
        for i in range(len(wins) - 1):
            if abs(wins[i][1] - wins[i + 1][0]) > 1e-6:
                bad.append('D3 stageWindows 段 %d/%d 不衔接' % (i, i + 1))

    # ---- T3：爆开 onset 必须在命中时刻或之前极短窗内（不能还没打到就炸、也不能晚一拍）----
    if 'blastAt' in spec:
        ba = float(spec['blastAt'])
        ht = float(spec.get('hitTime', 0))
        if ba > ht + 1e-6 or ht - ba > 0.10:
            bad.append('T3 blastAt=%.2f 与 hitTime=%.2f 错位（须 ≤hitTime 且差 ≤0.10s）' % (ba, ht))
    else:
        bad.append('T3 缺 blastAt（爆开时刻）')

    pal = spec.get('palette', [])
    fps = int(spec.get('fps', 30))
    hit_time = float(spec.get('hitTime', 0))
    arrs = load_frames(files)
    st = measure(arrs, pal, fps, hit_time, spec.get('frames'))
    dens = st.pop('_dens')
    lit = st.pop('_lit')

    # ---- 硬门槛 ----
    if st['frames'] != int(spec.get('frames', st['frames'])):
        bad.append('D2 帧数不符: 实测 %d != spec %s' % (st['frames'], spec.get('frames')))
    layers = set(spec.get('layers', []))
    miss = [r for r in REQUIRED_LAYERS if r not in layers]
    if miss:
        bad.append('V2 缺层: %s' % miss)
    if len(layers) < 5:
        bad.append('V2 层数不足 5: %d' % len(layers))
    if st['levels_used'] < MIN_LEVELS:
        bad.append('V3 色阶数 %d < %d' % (st['levels_used'], MIN_LEVELS))
    if st['dens_med'] < MIN_MED:
        bad.append('V4 中位覆盖 %.4f < %.2f' % (st['dens_med'], MIN_MED))
    if st['dens_max'] < MIN_MAX:
        bad.append('V4 峰值覆盖 %.4f < %.2f' % (st['dens_max'], MIN_MAX))
    if st['hit_dens'] < MIN_HIT:
        bad.append('V5 命中帧覆盖 %.4f < %.2f' % (st['hit_dens'], MIN_HIT))
    if st['longest_zero_run'] >= ZERO_RUN:
        bad.append('V6 连续零覆盖 %d 帧' % st['longest_zero_run'])
    if st['interior_gaps']:
        bad.append('N3 夹空帧 %s' % st['interior_gaps'])
    if st['hit_width_frac'] < MIN_HIT_WIDTH:
        bad.append('V7 命中宽度 %.3f < %.2f' % (st['hit_width_frac'], MIN_HIT_WIDTH))
    if st['edge_rough'] < MIN_EDGE_ROUGH:
        bad.append('V8 边缘毛边 %.2f < %.2f' % (st['edge_rough'], MIN_EDGE_ROUGH))
    if st['blue_px'] > 0:
        bad.append('N2 偏蓝像素 %d' % st['blue_px'])
    units = set(spec.get('unitsUsed', []))
    atlas = load_atlas_units()
    if atlas and not units.issubset(atlas):
        bad.append('V1 引用了不存在的图元: %s' % sorted(units - atlas))

    sb, sinfo = stage_check({'frames': st['frames'], '_dens': dens, '_lit': lit, '_light': st['_light']}, spec, fps)
    bad += sb

    out = {
        'fx_id': spec.get('fx_id'), 'tech_id': spec.get('tech_id'),
        'ok': not bad, 'bad': bad,
        'dens_med': st['dens_med'], 'dens_max': st['dens_max'],
        'hit_idx': st['hit_idx'], 'hit_dens': st['hit_dens'], 'hit_width_frac': st['hit_width_frac'],
        'levels_used': st['levels_used'], 'off_palette_px': st['offs_special'],
        'blue_px': st['blue_px'], 'interior_gaps': st['interior_gaps'],
        'longest_zero_run': st['longest_zero_run'], 'edge_rough': st['edge_rough'],
        'frames': st['frames'], 'stage_info': sinfo,
        'thresholds': {'dens_med>=': MIN_MED, 'dens_max>=': MIN_MAX, 'hit_dens>=': MIN_HIT,
                       'levels_used>=': MIN_LEVELS, 'hit_width_frac>=': MIN_HIT_WIDTH,
                       'zero_run<': ZERO_RUN, 'edge_rough>=': MIN_EDGE_ROUGH,
                       'shape_delta_med>=': MIN_SHAPE_DELTA},
    }
    text = json.dumps(out, ensure_ascii=False)
    print(text)
    if args.json:
        os.makedirs(os.path.dirname(os.path.abspath(args.json)) or '.', exist_ok=True)
        with open(args.json, 'w', encoding='utf-8') as fh:
            fh.write(text + '\n')
    return 0 if not bad else 1


if __name__ == '__main__':
    sys.exit(main())