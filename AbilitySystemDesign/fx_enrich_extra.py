#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
VFX 高级通道富化（纯数据改动）。

读 特效规格.json（1188 段）与 机制基因映射表.json（396 条，按 num 建索引取
effect / mgene / ess），对每段在 particle.extra 缺失时按规则派生 14 个高级通道
字段，写回 特效规格.json（仅新增 particle.extra，其余不动）。

枚举整数值以源码为准（勿猜）：
  Code/Combat/Fx/Ballistics/BallisticSpec.cs  BallisticKind: Straight=0 Homing=1 Arc=2 Curve=3
  Code/Combat/Fx/CombatFxCore.cs              FxBlend: Auto=0 Normal=1 Additive=2
  Code/Combat/Fx/CombatFxCore.cs              FxAnchor: Center=0 Head=1 Hand=2 Weapon=3

幂等：particle.extra 已存在且非空时保留不覆盖。
"""
import io
import json
import os
from collections import defaultdict

BASE = os.path.dirname(os.path.abspath(__file__))
SPEC_PATH = os.path.join(BASE, '特效规格.json')
MECH_PATH = os.path.join(BASE, '机制基因映射表.json')

# ---- 源码确认的枚举整数值 ----
BALLISTIC = {'Straight': 0, 'Homing': 1, 'Arc': 2, 'Curve': 3}
BLEND = {'Auto': 0, 'Normal': 1, 'Additive': 2}
ANCHOR = {'Center': 0, 'Head': 1, 'Hand': 2, 'Weapon': 3}

# tier 字符串 -> 3..9；机制表 tier 字段已是 "1".."9" 数字串，直接解析，失败回退 stage
TIER_NAME_MAP = {'F': 1, 'E': 2, 'D': 3, 'C': 4, 'B': 5, 'A': 6,
                 'S': 7, 'SS': 8, 'SSS': 9}


def map_tier(tier_str, stage):
    if tier_str is None:
        return stage
    s = str(tier_str).strip()
    if s.isdigit():
        return int(s)
    # 兼容 "D级" 之类
    letter = s.replace('级', '').strip()
    if letter in TIER_NAME_MAP:
        return TIER_NAME_MAP[letter]
    return stage


def clamp(v, lo, hi):
    return max(lo, min(hi, v))


def r4(v):
    """保留 4 位小数，消除浮点噪声；整数值保持 int。"""
    if isinstance(v, bool):
        return v
    if isinstance(v, int):
        return v
    return round(float(v), 4)


def derive_extra(pattern, effect, mgene, ess, series, tier_str, stage, num):
    """按规则派生 14 个通道字段，返回 dict。"""
    eff = (effect or '').strip()
    eff_l = eff.lower()
    mg = (mgene or '').strip().lower()
    es = (ess or '').strip().lower()
    pat = (pattern or '').strip()
    st = int(stage)
    n = int(num)
    tier_num = map_tier(tier_str, st)  # noqa: F841  仅作输入保留，当前公式未直接引用

    h = (n * 31 + st * 7) % 1000

    # 1. brightness
    if eff_l in ('damage', 'dot'):
        b = 1.30
    elif eff_l in ('debuff', 'control'):
        b = 1.12
    elif eff_l in ('heal', 'buff', 'shield'):
        b = 1.16
    else:
        b = 1.02
    brightness = clamp(b + (st - 1) * 0.06, 0.8, 1.7)

    # 2. intensity
    intensity = clamp(1.0 + (st - 1) * 0.10 + (h % 30) / 1000.0, 0.8, 1.6)

    # 3. pulse_freq
    if pat in ('Field', 'Buff', 'Attach', 'Summon'):
        pf = 0.5 + (h % 50) / 100.0
    elif pat in ('Burst', 'Wave'):
        pf = 0.0
    elif pat in ('Projectile', 'Beam', 'Chain', 'Slash'):
        pf = 0.15 + (h % 20) / 100.0
    else:
        pf = 0.0
    pulse_freq = clamp(pf, 0.0, 3.0)

    # 4. wave_amp
    if pat in ('Field', 'Buff', 'Attach'):
        wa = 0.30 + (h % 20) / 100.0
    elif pat in ('Burst', 'Wave'):
        wa = 0.45 + (h % 15) / 100.0
    elif pat in ('Beam', 'Chain', 'Slash'):
        wa = 0.10
    elif pat == 'Projectile':
        wa = 0.12
    elif pat == 'Summon':
        wa = 0.25
    else:
        wa = 0.0
    wave_amp = clamp(wa, 0.0, 1.0)

    # 5. length_scale
    if pat in ('Beam', 'Chain', 'Slash'):
        ls = 1.0 + (st - 1) * 0.15
    elif pat == 'Projectile':
        ls = 1.15 + (st - 1) * 0.1
    else:
        ls = 1.0
    length_scale = clamp(ls, 0.5, 2.0)

    # 6. width_scale
    if pat == 'Beam':
        ws = 0.55 + st * 0.08
    elif pat == 'Chain':
        ws = 0.75 + st * 0.05
    elif pat == 'Slash':
        ws = 0.85
    else:
        ws = 1.0
    width_scale = clamp(ws, 0.3, 2.0)

    # 9. ballistic（先算，curve 依赖它）
    if pat == 'Projectile':
        if mg in ('strike', 'chain', 'control', 'drain', 'evade'):
            ballistic = BALLISTIC['Homing']
        elif eff in ('Summon', 'Terrain') or mg in ('burn', 'erode', 'domain'):
            ballistic = BALLISTIC['Arc']
        else:
            ballistic = BALLISTIC['Curve']
    else:
        ballistic = BALLISTIC['Straight']

    # 7. curve
    if pat == 'Projectile' and ballistic != BALLISTIC['Homing']:
        curve = (1 if h % 2 else -1) * 0.15
    elif pat == 'Slash':
        curve = (1 if h % 2 else -1) * 0.10
    else:
        curve = 0.0

    # 8. twist
    if pat in ('Field', 'Buff', 'Attach'):
        twist = 0.25 + (h % 25) / 100.0
    elif pat == 'Burst':
        twist = 0.15
    else:
        twist = 0.0

    # 10. homing_turn
    homing_turn = 1.4 + st * 0.35 if ballistic == BALLISTIC['Homing'] else 0.0

    # 11. arc_height
    arc_height = 0.7 + st * 0.25 if ballistic == BALLISTIC['Arc'] else 0.0

    # 12. curve_bend
    curve_bend = 0.35 + (h % 20) / 100.0 if ballistic == BALLISTIC['Curve'] else 0.0

    # 13. blend
    if (es in ('fire', 'thunder', 'light', 'soul', 'plasma', 'void')
            or eff_l in ('damage', 'dot')
            or pat in ('Burst', 'Wave', 'Beam')):
        blend = BLEND['Additive']
    elif eff == 'Terrain' or es in ('earth', 'metal'):
        blend = BLEND['Normal']
    else:
        blend = BLEND['Auto']

    # 14. anchor
    if pat in ('Attach', 'Buff'):
        anchor = ANCHOR['Head']
    elif pat in ('Projectile', 'Beam', 'Slash', 'Chain'):
        anchor = ANCHOR['Hand']
    else:
        anchor = ANCHOR['Center']

    return {
        'brightness': r4(brightness),
        'intensity': r4(intensity),
        'pulse_freq': r4(pulse_freq),
        'wave_amp': r4(wave_amp),
        'length_scale': r4(length_scale),
        'width_scale': r4(width_scale),
        'curve': r4(curve),
        'twist': r4(twist),
        'ballistic': ballistic,
        'homing_turn': r4(homing_turn),
        'arc_height': r4(arc_height),
        'curve_bend': r4(curve_bend),
        'blend': blend,
        'anchor': anchor,
    }


def has_extra(particle):
    e = (particle or {}).get('extra')
    return bool(e) and isinstance(e, dict) and len(e) > 0


def insert_extra(particle, extra):
    """把 extra 插到 ring_size 之后；无 ring_size 则追加到末尾。返回新 dict。"""
    new = {}
    inserted = False
    for k, v in particle.items():
        new[k] = v
        if k == 'ring_size':
            new['extra'] = extra
            inserted = True
    if not inserted:
        new['extra'] = extra
    return new


def main():
    with io.open(SPEC_PATH, encoding='utf-8') as f:
        spec = json.load(f)
    with io.open(MECH_PATH, encoding='utf-8') as f:
        mech = json.load(f)
    mech_idx = {m['num']: m for m in mech}

    stages = spec['stages']
    total = len(stages)

    before = sum(1 for s in stages if has_extra(s.get('particle')))

    added = 0
    kept = 0
    # 分布统计：pattern -> {brightness:[...], intensity:[...], ballistic:Counter, blend:Counter, anchor:Counter}
    dist = defaultdict(lambda: {'brightness': [], 'intensity': [], 'pulse_freq': [],
                                'ballistic': defaultdict(int), 'blend': defaultdict(int),
                                'anchor': defaultdict(int), 'n': 0})
    for s in stages:
        pa = s.get('particle')
        if pa is None:
            pa = {}
            s['particle'] = pa
        if has_extra(pa):
            kept += 1
            ex = pa['extra']
        else:
            m = mech_idx.get(s['num'], {})
            ex = derive_extra(
                pattern=s.get('pattern'),
                effect=m.get('effect'),
                mgene=m.get('mgene'),
                ess=m.get('ess'),
                series=s.get('series'),
                tier_str=m.get('tier'),
                stage=s.get('stage'),
                num=s.get('num'),
            )
            s['particle'] = insert_extra(pa, ex)
            added += 1
        pat = s.get('pattern', '?')
        d = dist[pat]
        d['n'] += 1
        d['brightness'].append(ex.get('brightness', 1.0))
        d['intensity'].append(ex.get('intensity', 1.0))
        d['pulse_freq'].append(ex.get('pulse_freq', 0.0))
        inv_b = {v: k for k, v in BALLISTIC.items()}
        inv_bl = {v: k for k, v in BLEND.items()}
        inv_an = {v: k for k, v in ANCHOR.items()}
        d['ballistic'][inv_b.get(ex.get('ballistic', 0), '?')] += 1
        d['blend'][inv_bl.get(ex.get('blend', 0), '?')] += 1
        d['anchor'][inv_an.get(ex.get('anchor', 0), '?')] += 1

    after = sum(1 for s in stages if has_extra(s.get('particle')))

    # 写回：匹配原文件格式 indent=1（原文件即 1 空格缩进，保证其余不动）
    out = json.dumps(spec, ensure_ascii=False, indent=1, sort_keys=False)
    with io.open(SPEC_PATH, 'w', encoding='utf-8', newline='\n') as f:
        f.write(out)

    # ---- 报告 ----
    print('=== fx_enrich_extra 报告 ===')
    print('总段数:', total)
    print('富化前 extra 非空: %d (%.1f%%)' % (before, before * 100.0 / total))
    print('富化后 extra 非空: %d (%.1f%%)' % (after, after * 100.0 / total))
    print('本次新增 extra: %d，保留既有: %d' % (added, kept))
    print()
    print('--- 按 pattern 抽样值分布 ---')
    for pat in sorted(dist):
        d = dist[pat]
        br = d['brightness']
        it = d['intensity']
        pf = d['pulse_freq']
        print('[%s] n=%d' % (pat, d['n']))
        print('   brightness: min=%.3f max=%.3f mean=%.3f' % (min(br), max(br), sum(br) / len(br)))
        print('   intensity : min=%.3f max=%.3f mean=%.3f' % (min(it), max(it), sum(it) / len(it)))
        print('   pulse_freq: min=%.3f max=%.3f mean=%.3f' % (min(pf), max(pf), sum(pf) / len(pf)))
        print('   ballistic :', dict(sorted(d['ballistic'].items())))
        print('   blend     :', dict(sorted(d['blend'].items())))
        print('   anchor    :', dict(sorted(d['anchor'].items())))


if __name__ == '__main__':
    main()
