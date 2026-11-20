#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
从 特效规格.json 生成二/三段演出参数 C# 表（Code/Combat/Fx/StageSpec/AbilityCodexFxSpecData.*.cs）。
一段不写入（走原有逻辑，零回归）。

运行顺序：rebalance_tiers.py → gen.py → gen_fx.py → gen_fx_stage.py
"""
import glob
import io
import json
import os

BASE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(BASE)
OUT = os.path.join(ROOT, 'Code', 'Combat', 'Fx', 'StageSpec')

SERIES_ORDER = ['Element', 'Beast', 'Body', 'Perception', 'Mind', 'Space',
                'Time', 'Life', 'Death', 'Fate', 'Machine', 'Concept']
ZH = {'Element': '元素', 'Beast': '兽化', 'Body': '肉身', 'Perception': '感知',
      'Mind': '心智', 'Space': '空间', 'Time': '时间', 'Life': '生命',
      'Death': '死亡', 'Fate': '命运', 'Machine': '机械', 'Concept': '概念'}

HEADER = '''// ============================================================
// 由 AbilitySystemDesign/gen_fx_stage.py 从 特效规格.json 生成，勿手改。
// 内容: {series}系 33 条超能的二/三段演出参数（一段走原逻辑，不在此表）。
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


def main():
    spec = json.load(io.open(os.path.join(BASE, '特效规格.json'), encoding='utf-8'))
    rows = {}
    for s in spec['stages']:
        if s['stage'] < 2:
            continue
        ev = s['evolve']
        add = '|'.join(ev.get('upgrade_add') or [])
        rows.setdefault(s['series'], []).append(
            '            new CodexStageFx("sprite_%s", %d, "%s", "%s", %.2ff, %.2ff, 0x%06Xu, "%s", %s),'
            % (s['num'], s['stage'], ev['art'], s['cast']['sub_art'],
               ev['scale'], ev['t_mult'], int(ev['rgb'], 16), add, 'true' if ev['capped'] else 'false'))

    os.makedirs(OUT, exist_ok=True)
    for series in SERIES_ORDER:
        path = os.path.join(OUT, 'AbilityCodexFxSpecData.%s.cs' % series)
        body = HEADER.format(zh=ZH[series], series=series) + '\n'.join(rows.get(ZH[series], [])) + '\n' + FOOTER
        io.open(path, 'w', encoding='utf-8', newline='\n').write(body)
        print(path, len(rows.get(ZH[series], [])), '行')


if __name__ == '__main__':
    main()
