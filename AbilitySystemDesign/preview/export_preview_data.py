#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
#413 离线程序化特效预览器 MVP · 数据导出端。

从设计规格只读导出预览器消费的 JSON：
  - 骨架：AbilitySystemDesign/特效规格.json（顶层 stages[]）
  - 覆盖：AbilitySystemDesign/cs_override.json（num -> "1"|"2"|"3" -> 精修段）
  - 数字 Tier / Kind / Pattern 回落：AbilitySystemDesign/skill-fx-audit/all_entries.csv

口径来源：
  - preview/DESIGN.md §2 数据导出口径、§2.1 flt[29] 顺序、§2.2 全局口径
  - gen_fx_stage.py row() 函数（json 取值分支与 override 覆盖逻辑，已核实为字段映射基线）
  - Code/Combat/Fx/AbilityCodexFxSpec.cs 构造器（flt 索引语义）

红线：
  - 只读规格源文件，不回写 .cs / cs_override.json / 特效规格.json / all_entries.csv / StageSpec；
  - 不碰 git，不编译模组；
  - flt 数值只做解析与透传，不自编时序/尺寸/寿命/数量档位。

扩展位：当前仅导出 Element（元素）33 条；其余 11 系在 SERIES_CONFIG 登记后即可追加。

================================================================================
【待主对话确认口径 · flt 取舍】
DESIGN.md §2 文字只写 override 覆盖 art/sub/extra/rgb/scale/tmul；但既有生成器
gen_fx_stage.py 在 override 命中时整段替换 flt（第 119 行 `flt = ', '.join(ov['flt'])`）。
为让离线预览对齐运行时活基线，本脚本采用与 gen_fx_stage.py 一致的取舍：
  - override 段带 flt 数组：解析 override flt（去掉可选 `f` 后缀转 float）；
  - override 段缺 flt 数组：回落 json 推导的 29 元组。
该取舍与 DESIGN §2 文字存在表述差，列入存疑清单待主对话自决。
================================================================================
"""
import csv
import io
import json
import os
import re

# ---------------------------------------------------------------------------
# 路径定位：BASE = 本脚本目录（AbilitySystemDesign/preview/），上一级为 AbilitySystemDesign
# ---------------------------------------------------------------------------
BASE = os.path.dirname(os.path.abspath(__file__))
DESIGN_DIR = os.path.dirname(BASE)
SPEC_PATH = os.path.join(DESIGN_DIR, '特效规格.json')
OVERRIDE_PATH = os.path.join(DESIGN_DIR, 'cs_override.json')
CSV_PATH = os.path.join(DESIGN_DIR, 'skill-fx-audit', 'all_entries.csv')
# 闭集校验只读参照（运行时图元白名单）；文件缺失时回落内置清单，不阻断导出。
ART_CS_PATH = os.path.join(
    os.path.dirname(DESIGN_DIR), 'Code', 'Combat', 'Fx', 'AbilityCodexArt.cs')

OUT_JSON = os.path.join(BASE, 'preview_data.json')
OUT_JS = os.path.join(BASE, 'preview_data.js')

# ---------------------------------------------------------------------------
# flt[29] 顺序（照抄 DESIGN §2.1 / CodexStageFx 构造器，不得错序）
# ---------------------------------------------------------------------------
FLT_ORDER = [
    'Windup', 'Charge', 'Release', 'Impact', 'Settle',          # 0-4  时序五相位
    'Size0', 'Size1', 'Alpha0', 'Alpha1', 'Life', 'Spin',        # 5-10 粒子基础
    'Count', 'Ring0', 'Ring1', 'HitStop',                       # 11-14 数量/环/命中停顿
    'Brightness', 'Intensity', 'PulseFreq', 'WaveAmp',           # 15-18 材质增益
    'LengthScale', 'WidthScale', 'Curve', 'Twist',               # 19-22 形态修正
    'Ballistic', 'HomingTurn', 'ArcHeight', 'CurveBend',        # 23-26 弹道
    'Blend', 'Anchor',                                           # 27-28 混合/锚点
]
assert len(FLT_ORDER) == 29

# 中文系别 -> 英文系别（与 gen_fx_stage.py ZH2EN 一致；其余系别留扩展位）
ZH2EN = {'元素': 'Element', '兽化': 'Beast', '肉身': 'Body', '感知': 'Perception',
         '心智': 'Mind', '空间': 'Space', '时间': 'Time', '生命': 'Life',
         '死亡': 'Death', '命运': 'Fate', '机械': 'Machine', '概念': 'Concept'}

# 全 12 系导出（#421）：每系 33 条目 × 3 段 = 1188 段；csv 全覆盖。
SERIES_CONFIG = {
    'Element':    {'zh': '元素', 'expected_entries': 33},
    'Beast':      {'zh': '兽化', 'expected_entries': 33},
    'Body':       {'zh': '肉身', 'expected_entries': 33},
    'Perception': {'zh': '感知', 'expected_entries': 33},
    'Mind':       {'zh': '心智', 'expected_entries': 33},
    'Space':      {'zh': '空间', 'expected_entries': 33},
    'Time':       {'zh': '时间', 'expected_entries': 33},
    'Life':       {'zh': '生命', 'expected_entries': 33},
    'Death':      {'zh': '死亡', 'expected_entries': 33},
    'Fate':       {'zh': '命运', 'expected_entries': 33},
    'Machine':    {'zh': '机械', 'expected_entries': 33},
    'Concept':    {'zh': '概念', 'expected_entries': 33},
}

# 合法遗留引用：AddArtSprite 特判的 legacy halo 环（AbilityCodexFx.cs:748）。
# 运行时对 Rings[0..2] 均按索引 clamp 取图；按本轮口径仅 Rings[0] 视为合法遗留，
# Rings[1]/Rings[2] 若出现将单列进存疑清单（不擅自判死）。
LEGACY_LEGAL = {'Rings[0]'}
LEGACY_PATTERN = re.compile(r'^Rings\[[012]\]$')

# 内置 85 键闭集兜底（与 AbilityCodexArt.cs TryResolve 的 case 清单一致）；
# 优先从 cs 文件实时解析，保证后续白名单调整时校验同步。
FALLBACK_CLOSURE = {
    'RuneRing', 'DivineCircle', 'DivineVision', 'Burst', 'Sparks', 'Zap',
    'HandCrack', 'HandRuneGlow', 'HandAsh', 'HandEmber', 'HandScorch',
    'HandWaterStain', 'HandVoidWarp', 'HandSparkAir', 'HandMist',
    'HandEmbersFloat', 'HandSoulWisp', 'HandCultivatorMark',
    'DetailedFireVortex', 'DetailedIceLotus', 'DetailedStormCloud',
    'DetailedWaterSpout', 'DetailedWindCyclone', 'DetailedRockSpikes',
    'DetailedMetalLotus', 'DetailedWorldTree', 'DetailedHolyWheel',
    'DetailedAbyssRift', 'DetailedVoidDistortion', 'DetailedSoulLantern',
    'DetailedBloodMoon', 'DetailedTimeHourglass', 'DetailedStarChart',
    'DetailedSoulChain', 'DetailedCompositeShockRings', 'DetailedPoisonBloom',
    'DetailedHealingBloom', 'DetailedRuneMandal', 'DetailedSealArray',
    'DetailedGlassShatter', 'DetailedDebrisCone', 'DetailedIceBladeArray',
    'DetailedMagnetField', 'DetailedTectonicRift', 'DetailedSeaUpsideDown',
    'DetailedThunderPrison', 'DetailedSilentBurst',
    'AtomRing', 'AtomArc', 'AtomShard', 'AtomChain', 'AtomBeam', 'AtomPillar',
    'AtomOrb', 'AtomRune', 'AtomSmoke', 'AtomSpark', 'AtomCrack', 'AtomWave',
    'AtomBlade', 'AtomCrescent', 'AtomHalfMoon', 'AtomArrow', 'AtomDiscBlade',
    'AtomCurrent', 'AtomLink', 'AtomStrand', 'AtomClockHand', 'AtomSandFlow',
    'AtomTimeRipple', 'AtomPortal', 'AtomFoldSeam', 'AtomGravityLens',
    'AtomFateThread', 'AtomConstellation', 'AtomDiceMark', 'AtomBoneSpike',
    'AtomUnderworldMist', 'AtomSoulFlame', 'AtomVineWhip', 'AtomSporeCloud',
    'AtomHeartbeatRing',
    'ShiftRing0', 'ShiftRing1', 'ShiftRing2',
}


def load_closure():
    """从 AbilityCodexArt.cs 解析 TryResolve 的 case 白名单；失败回落内置清单。"""
    if os.path.exists(ART_CS_PATH):
        try:
            text = io.open(ART_CS_PATH, encoding='utf-8').read()
            keys = set(re.findall(r'case "([^"]+)":', text))
            if keys:
                return keys
        except OSError:
            pass
    return set(FALLBACK_CLOSURE)


def normalize_rgb(value, num, stage, anomalies):
    """规范化为 6 位大写十六进制字符串（去 0x/# 前缀）；失败记异常并返回 None。"""
    raw = str(value).strip()
    if raw.lower().startswith('0x'):
        raw = raw[2:]
    raw = raw.lstrip('#').upper()
    if re.fullmatch(r'[0-9A-F]{6}', raw):
        return raw
    anomalies.append({'kind': 'rgb_parse_fail', 'num': num, 'stage': stage,
                      'detail': 'rgb=%r 不是 6 位十六进制' % value})
    return None


def to_float(value, field, num, stage, anomalies):
    """scale/tmul/flt 数值透传：字符串剥可选 `f` 后缀转 float；失败记异常。"""
    if isinstance(value, (int, float)):
        return float(value)
    s = str(value).strip()
    if s.endswith('f'):
        s = s[:-1]
    try:
        return float(s)
    except ValueError:
        anomalies.append({'kind': 'number_parse_fail', 'num': num, 'stage': stage,
                          'detail': '%s=%r 无法解析为数值' % (field, value)})
        return None


def derive_flt(stage):
    """按 gen_fx_stage.py row() 88-97 行从 json 推导 29 元组（缺省值照原脚本）。"""
    tl = stage['timeline']
    pa = stage['particle']
    rs = pa.get('ring_size') or [0.12, 0.55]
    hs = stage['camera'].get('hitstop_s') or 0.0
    ex = pa.get('extra') or {}
    return [
        tl['windup'], tl['charge'], tl['release'], tl['impact'], tl['settle'],
        pa['size0'], pa['size1'], pa['alpha0'], pa['alpha1'], pa['life'],
        pa['spin'], pa['count'], rs[0], rs[1], hs,
        ex.get('brightness', 1.0), ex.get('intensity', 1.0),
        ex.get('pulse_freq', 0.0), ex.get('wave_amp', 0.0),
        ex.get('length_scale', 1.0), ex.get('width_scale', 1.0),
        ex.get('curve', 0.0), ex.get('twist', 0.0),
        ex.get('ballistic', 0), ex.get('homing_turn', 0.0),
        ex.get('arc_height', 0.0), ex.get('curve_bend', 0.0),
        ex.get('blend', 0), ex.get('anchor', 0),
    ]


def parse_override_flt(flt_raw, num, stage, anomalies):
    """解析 override flt 字符串数组；每项剥可选 `f` 后缀转 float。长度不符记异常。"""
    out = []
    for v in flt_raw:
        out.append(to_float(v, 'flt', num, stage, anomalies))
    if len(out) != 29:
        anomalies.append({'kind': 'flt_length_mismatch', 'num': num, 'stage': stage,
                          'detail': 'override flt 长度=%d（应为 29）' % len(out)})
    return out


def build_stage(stage, override, anomalies):
    """合并单段 json 推导值与 override 覆盖，输出预览段结构。"""
    num, st = stage['num'], stage['stage']
    cast = stage['cast']
    ev = stage['evolve']

    if st == 1:
        art = cast['art']
        sub = cast.get('sub_art') or ''
        extra = list(cast.get('aux') or [])
        rgb = normalize_rgb(stage['grad']['rgb'], num, st, anomalies)
        scale = 1.0
        tmul = 1.0
    else:
        art = ev['art']
        sub = (ev.get('sub_art') or '') or cast.get('sub_art') or ''
        extra = list(ev.get('upgrade_add') or [])
        rgb = normalize_rgb(ev['rgb'], num, st, anomalies)
        scale = ev['scale']
        tmul = ev['t_mult']

    flt = derive_flt(stage)

    ov = override.get(str(st))
    if ov:
        # override 命中：覆盖 art/sub/extra/rgb/scale/tmul（与 gen_fx_stage.py 分支一致）
        art = ov['art']
        sub = ov['sub']
        extra = [x for x in ov['extra'].split('|') if x] if ov.get('extra') else []
        rgb = normalize_rgb(ov['rgb'], num, st, anomalies)
        scale = to_float(ov['scale'], 'scale', num, st, anomalies)
        tmul = to_float(ov['tmul'], 'tmul', num, st, anomalies)
        # flt 取舍：override 带 flt 数组则整段采用（对齐运行时活基线）；否则回落 json 推导。
        if ov.get('flt'):
            flt = parse_override_flt(ov['flt'], num, st, anomalies)

    if not isinstance(scale, float):
        scale = 1.0
    if not isinstance(tmul, float):
        tmul = 1.0

    return {
        'stage': st,
        'art': art,
        'sub': sub,
        'extra': extra,
        'rgb': rgb,
        'scale': scale,
        'tmul': tmul,
        'flt': flt,
    }


def main():
    anomalies = []
    closure = load_closure()

    spec = json.load(io.open(SPEC_PATH, encoding='utf-8'))
    override_all = json.load(io.open(OVERRIDE_PATH, encoding='utf-8'))

    csv_rows = {}
    with io.open(CSV_PATH, encoding='utf-8-sig', newline='') as fh:
        for row in csv.DictReader(fh):
            csv_rows[row['EntryId']] = row

    # 按目标系别分组：zh 系列表
    target_zh = {cfg['zh'] for cfg in SERIES_CONFIG.values()}
    spec_by_series = {}
    for s in spec['stages']:
        if s['series'] in target_zh:
            spec_by_series.setdefault(s['series'], []).append(s)

    entries = []
    out_of_closure = {}      # key -> [(num, stage, role)]
    legacy_other = {}        # Rings[1]/Rings[2] 运行时可解析但本轮口径外

    for en, cfg in SERIES_CONFIG.items():
        zh = cfg['zh']
        stages_by_num = {}
        for s in spec_by_series.get(zh, []):
            stages_by_num.setdefault(s['num'], []).append(s)

        for num in sorted(stages_by_num):
            eid = 'sprite_%s' % num
            row = csv_rows.get(eid)
            if row is None:
                anomalies.append({'kind': 'csv_missing', 'num': num, 'stage': None,
                                  'detail': 'csv 无 EntryId=%s' % eid})
            stages_raw = sorted(stages_by_num[num], key=lambda x: x['stage'])
            stage_nums = [x['stage'] for x in stages_raw]
            if stage_nums != [1, 2, 3]:
                anomalies.append({'kind': 'stage_missing', 'num': num, 'stage': None,
                                 'detail': '段位=%s（应为 [1,2,3]）' % stage_nums})

            stages = []
            for s in stages_raw:
                ov = override_all.get(num, {})
                stages.append(build_stage(s, ov, anomalies))

            tier = None
            kind = row['EffectKind'] if row else ''
            pattern = stages_raw[0].get('pattern') or (row['Pattern'] if row else '')
            name = stages_raw[0].get('name') or (row['Name'] if row else '')
            if row:
                try:
                    tier = int(row['Tier'])
                except (ValueError, TypeError):
                    anomalies.append({'kind': 'tier_parse_fail', 'num': num, 'stage': None,
                                      'detail': 'csv Tier=%r' % row['Tier']})

            entries.append({
                'id': eid,
                'num': num,
                'name': name,
                'series': zh,
                'seriesEn': ZH2EN.get(zh, zh),
                'tier': tier,
                'pattern': pattern,
                'kind': kind,
                'stages': stages,
            })

            # 闭集校验：art / sub / extra 三类键名
            for st in stages:
                for role, key in (('art', st['art']), ('sub', st['sub'])):
                    if not key:
                        continue
                    _check_key(key, num, st['stage'], role, closure,
                               out_of_closure, legacy_other)
                for key in st['extra']:
                    _check_key(key, num, st['stage'], 'extra', closure,
                               out_of_closure, legacy_other)

    # ------------------------------------------------------------------
    # 自检断言
    # ------------------------------------------------------------------
    expected = sum(c['expected_entries'] for c in SERIES_CONFIG.values())
    assert len(entries) == expected, 'entries=%d，期望 %d' % (len(entries), expected)
    seg_total = 0
    for e in entries:
        assert len(e['stages']) == 3, '%s 段数=%d' % (e['id'], len(e['stages']))
        for st in e['stages']:
            seg_total += 1
            assert len(st['flt']) == 29, '%s 段%d flt 长度=%d' % (e['id'], st['stage'], len(st['flt']))
            assert re.fullmatch(r'[0-9A-F]{6}', st['rgb'] or ''), \
                '%s 段%d rgb=%r' % (e['id'], st['stage'], st['rgb'])
            assert isinstance(st['scale'], float), '%s 段%d scale 非数值' % (e['id'], st['stage'])
            assert isinstance(st['tmul'], float), '%s 段%d tmul 非数值' % (e['id'], st['stage'])
            assert isinstance(st['extra'], list), '%s 段%d extra 非数组' % (e['id'], st['stage'])

    data = {
        'meta': {
            'tool': '#413/#421 preview exporter',
            'series': sorted({e['seriesEn'] for e in entries}),
            'fltOrder': FLT_ORDER,
        },
        'entries': entries,
    }

    io.open(OUT_JSON, 'w', encoding='utf-8', newline='\n').write(
        json.dumps(data, ensure_ascii=False, indent=2) + '\n')
    io.open(OUT_JS, 'w', encoding='utf-8', newline='\n').write(
        'window.PREVIEW_DATA = ' + json.dumps(data, ensure_ascii=False, indent=2) + ';\n')

    # ------------------------------------------------------------------
    # 报告输出（stdout）；异常与闭集外键名供主对话汇总进存疑清单
    # ------------------------------------------------------------------
    print('entries: %d' % len(entries))
    print('segments: %d' % seg_total)
    print('output json: %s' % OUT_JSON)
    print('output js: %s' % OUT_JS)
    print('closure size: %d' % len(closure))
    if out_of_closure:
        print('OUT-OF-CLOSURE KEYS:')
        for key, refs in sorted(out_of_closure.items()):
            print('  %s -> %s' % (key, refs))
    else:
        print('OUT-OF-CLOSURE KEYS: (none)')
    if legacy_other:
        print('LEGACY-OTHER RINGS:')
        for key, refs in sorted(legacy_other.items()):
            print('  %s -> %s' % (key, refs))
    else:
        print('LEGACY-OTHER RINGS: (none)')
    if anomalies:
        print('ANOMALIES: %d' % len(anomalies))
        for a in anomalies:
            print('  %s num=%s stage=%s %s' % (a['kind'], a['num'], a['stage'], a['detail']))
    else:
        print('ANOMALIES: (none)')


def _check_key(key, num, stage, role, closure, out_of_closure, legacy_other):
    if key in closure or key in LEGACY_LEGAL:
        return
    if LEGACY_PATTERN.match(key):
        legacy_other.setdefault(key, []).append((num, stage, role))
    else:
        out_of_closure.setdefault(key, []).append((num, stage, role))


if __name__ == '__main__':
    main()
