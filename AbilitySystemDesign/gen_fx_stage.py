#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
从 特效规格.json 生成三段完整演出参数 C# 表（Code/Combat/Fx/StageSpec/AbilityCodexFxSpecData.*.cs）。

v0.53.0：一段也写入，运行时完全按规格表吐粒子（时序五相位、粒子尺寸/透明度/寿命/
自转/数量、震屏档位、地形/残留/氛围），不再用形态常量近似。

运行顺序：rebalance_tiers.py → gen.py → gen_fx.py → gen_fx_stage.py
"""
import io
import json
import os

BASE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(BASE)
OUT = os.path.join(ROOT, 'Code', 'Combat', 'Fx', 'StageSpec')

SERIES_ORDER = ['Element', 'Beast', 'Body', 'Perception', 'Mind', 'Space',
                'Time', 'Life', 'Death', 'Fate', 'Machine', 'Concept']
ZH2EN = {'元素': 'Element', '兽化': 'Beast', '肉身': 'Body', '感知': 'Perception',
         '心智': 'Mind', '空间': 'Space', '时间': 'Time', '生命': 'Life',
         '死亡': 'Death', '命运': 'Fate', '机械': 'Machine', '概念': 'Concept'}

SHAKE = {'none': 0, 'light': 1, 'medium': 2, 'heavy': 3}
TERRAIN = {'none': 0, 'Scorch': 1, 'Crater': 2, 'Furrow': 3, 'Magma': 4,
           'Quake': 5, 'Corrode': 6, 'Frost': 7, 'Flood': 8}
RESIDUE = {'': 0, 'none': 0, 'crack': 1, 'rune_glow': 2, 'ash': 3,
           'ember': 4, 'scorch': 5, 'water_stain': 6}
AMBIENT = {'': 0, 'none': 0, 'void_warp': 1, 'sparks_air': 2, 'mist': 3,
           'embers_float': 4, 'soul_wisp': 5}

# cs 精修覆盖表：HEAD 基线 cs 的图元指派与轨迹/数量/震屏调优，转写时优先取用；
# 未覆盖到的段回落到 json 推导。缺失文件时静默兜底，不阻断生成。
OVERRIDE_PATH = os.path.join(BASE, 'cs_override.json')
OVERRIDE = {}
if os.path.exists(OVERRIDE_PATH):
    OVERRIDE = json.load(io.open(OVERRIDE_PATH, encoding='utf-8'))

HEADER = '''// ============================================================
// 由 AbilitySystemDesign/gen_fx_stage.py 从 特效规格.json 生成，勿手改。
// 内容: {series}系 33 条超能的三段完整演出参数（时序/粒子/震屏/环境）。
// 字段: 尺寸与透明度均为世界单位，运行时乘 scale；f[] 顺序见 CodexStageFx。
// ============================================================

namespace Code.Combat.Fx
{{
    internal static partial class AbilityCodexFxSpecData
    {{
        internal static readonly CodexStageFx[] {series} =
        {{
'''

FOOTER = '''        };
    }
}
'''


def row(s, ov=None):
    st = s['stage']
    if st == 1:
        art = s['cast']['art']
        sub = s['cast']['sub_art'] or ''
        scale = 1.0
        t_mult = 1.0
        rgb = int(s['grad']['rgb'], 16)
        capped = False
        extras = '|'.join(s['cast'].get('aux') or [])
        fb = s['cast'].get('framebook') or ''
    else:
        ev = s['evolve']
        art = ev['art']
        sub = (ev.get('sub_art') or '') or s['cast']['sub_art'] or ''
        scale = ev['scale']
        t_mult = ev['t_mult']
        rgb = int(ev['rgb'], 16)
        capped = bool(ev['capped'])
        extras = '|'.join(ev.get('upgrade_add') or [])
        fb = ev.get('framebook') or ''

    tl = s['timeline']
    pa = s['particle']
    rs = pa.get('ring_size') or [0.12, 0.55]
    hs = s['camera'].get('hitstop_s') or 0.0
    # 补全通道（索引 15~28）：缺省走现状默认值；JSON 后续补键后在此取值
    ex = pa.get('extra') or {}
    f = [tl['windup'], tl['charge'], tl['release'], tl['impact'], tl['settle'],
         pa['size0'], pa['size1'], pa['alpha0'], pa['alpha1'], pa['life'],
         pa['spin'], pa['count'], rs[0], rs[1], hs,
         ex.get('brightness', 1.0), ex.get('intensity', 1.0),
         ex.get('pulse_freq', 0.0), ex.get('wave_amp', 0.0),
         ex.get('length_scale', 1.0), ex.get('width_scale', 1.0),
         ex.get('curve', 0.0), ex.get('twist', 0.0),
         ex.get('ballistic', 0), ex.get('homing_turn', 0.0),
         ex.get('arc_height', 0.0), ex.get('curve_bend', 0.0),
         ex.get('blend', 0), ex.get('anchor', 0)]
    flt = ', '.join('%.2ff' % v for v in f)

    shake = SHAKE.get(s['camera']['shake'], 0)
    terrain = TERRAIN.get(s['env']['terrain'], 0)
    residue = RESIDUE.get(s['env']['residue'], 0)
    ambient = AMBIENT.get(s['env']['ambient'], 0)

    # 覆盖表命中：以 HEAD 精修基线为准，图元/规模/通道/环境档全覆盖；未命中回落 json 推导。
    if ov:
        art = ov['art']
        sub = ov['sub']
        scale = ov['scale']
        t_mult = ov['tmul']
        rgb = int(ov['rgb'], 16)
        capped = ov['capped']
        extras = ov['extra']
        fb = ov['fb']
        shake = ov['shake']
        terrain = ov['terrain']
        residue = ov['residue']
        ambient = ov['ambient']
        flt = ', '.join(ov['flt'])

    scale_s = scale if isinstance(scale, str) else '%.2f' % scale
    tmul_s = t_mult if isinstance(t_mult, str) else '%.2f' % t_mult
    return ('            new CodexStageFx("sprite_%s", %d, "%s", "%s", %sf, %sf, 0x%06Xu, %s,\n'
            '                new float[] { %s },\n'
            '                "%s", %d, %d, %d, %d, "%s"),'
            % (s['num'], st, art, sub, scale_s, tmul_s, rgb, 'true' if capped else 'false',
               flt, extras, shake, terrain, residue, ambient, fb))


def main():
    spec = json.load(io.open(os.path.join(BASE, '特效规格.json'), encoding='utf-8'))
    rows = {}
    for s in spec['stages']:
        ov = OVERRIDE.get(s['num'], {}).get(str(s['stage']))
        rows.setdefault(ZH2EN.get(s['series'], s['series']), []).append(row(s, ov))

    os.makedirs(OUT, exist_ok=True)
    total = 0
    for series in SERIES_ORDER:
        path = os.path.join(OUT, 'AbilityCodexFxSpecData.%s.cs' % series)
        body = HEADER.format(series=series) + '\n'.join(rows.get(series, [])) + '\n' + FOOTER
        io.open(path, 'w', encoding='utf-8', newline='\n').write(body)
        total += len(rows.get(series, []))
        print(path, len(rows.get(series, [])), '行')
    print('合计', total, '段')


if __name__ == '__main__':
    main()
