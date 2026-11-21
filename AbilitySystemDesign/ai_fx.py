#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
AI 特效生成协议 · 自检与脚手架工具
====================================
配套文档：AbilitySystemDesign/AI特效生成协议.md

AI 只负责产出「一行 21 字段」+「两行三段名/描述」，本工具负责：
  check    逐条校验（闭集/范围/语义/连带风险），错误带修复建议
  preview  不写任何文件，直接算出该条会被推导成什么样（三段参数 + AI 演出提示词）
  scaffold 输出一条待填骨架（指定系列与阶位）
  apply    写入 data/，跑 gen_fx + gen_fx_stage，打印改动范围

用法：
  python3 AbilitySystemDesign/ai_fx.py scaffold --series 机械 --tier 6
  python3 AbilitySystemDesign/ai_fx.py check --inline "行内容" --series 机械
  python3 AbilitySystemDesign/ai_fx.py check AbilitySystemDesign/data/s11_mechanical.txt
  python3 AbilitySystemDesign/ai_fx.py preview --num 331
  python3 AbilitySystemDesign/ai_fx.py apply /tmp/new_rows.txt --series 机械
"""
import argparse
import glob
import io
import os
import re
import subprocess
import sys

BASE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(BASE)
sys.path.insert(0, BASE)

import gen_fx  # noqa: E402  复用同一份规则表，避免规则漂移

FIELDS = gen_fx.F
SERIES_ZH = gen_fx.SERIES_ZH
LEGAL_ART = gen_fx.LEGAL_ART
AUX_LEGAL = gen_fx.AUX_LEGAL
PATTERN_RECIPE = gen_fx.PATTERN_RECIPE
TIER_NAME = gen_fx.TIER_NAME

PATTERNS = sorted(PATTERN_RECIPE)
EFFECTS = ['Damage', 'Dot', 'Terrain', 'Control', 'Debuff', 'Move',
           'Shield', 'Buff', 'Heal', 'Summon', 'Utility']
COST_KINDS = ['BodyHeat', 'Health', 'Blood', 'Lifespan', 'Memory', 'Emotion',
              'Sense', 'Environment', 'Fate', 'Soul', 'Sanity', 'Time',
              'Freedom', 'Identity', 'None']
STATUSES = ['burning', 'frozen', 'poisoned', 'stunned', 'slow', 'slowness',
            'weakened', 'rage', 'shield', 'dodge']

# 数值区间：来自现有 396 条的实际分布，略放宽
RANGE = {
    'costVal': (0.05, 0.35),
    'power': (0.60, 2.00),
    'radius': (1.20, 5.00),
    'duration': (0.80, 4.50),
    'statusDur': (0.50, 5.00),
    'tier': (1, 9),
}
# tier → power 的合理区间（现有数据 min/max 再放宽 0.15）
POWER_BY_TIER = {
    1: (0.55, 1.25), 2: (0.55, 1.35), 3: (0.55, 1.35), 4: (0.65, 1.65),
    5: (0.65, 2.00), 6: (0.75, 2.00), 7: (1.05, 2.00), 8: (0.85, 2.00),
    9: (1.15, 2.00),
}
SERIES_FILE = {
    '元素': 's01_elemental.txt', '兽化': 's02_therian.txt', '肉身': 's03_somatic.txt',
    '感知': 's04_perceptual.txt', '心智': 's05_mental.txt', '空间': 's06_spatial.txt',
    '时间': 's07_temporal.txt', '生命': 's08_vital.txt', '死亡': 's09_mortal.txt',
    '命运': 's10_fatal.txt', '机械': 's11_mechanical.txt', '概念': 's12_conceptual.txt',
}


# ---------------------------------------------------------------- 现有语料统计
def load_corpus():
    """读全部 396 条，得到系列→图元分布、pattern×effect 共现、已有 num 集合。"""
    rows = []
    for i, path in enumerate(sorted(glob.glob(os.path.join(BASE, 'data', 's*.txt')))):
        series = SERIES_ZH[i] if i < len(SERIES_ZH) else '?'
        for line in io.open(path, encoding='utf-8'):
            line = line.strip()
            if not line or line.startswith('#'):
                continue
            parts = line.split('|')
            if len(parts) != 21:
                continue
            r = dict(zip(FIELDS, parts))
            r['series'] = series
            rows.append(r)
    return rows


CORPUS = load_corpus()
ART_BY_SERIES = {}
PAIR_SEEN = set()
for _r in CORPUS:
    ART_BY_SERIES.setdefault(_r['series'], set()).add(_r['art'])
    PAIR_SEEN.add((_r['pattern'], _r['effect']))
EXISTING_NUMS = {_r['num'] for _r in CORPUS}
ART_USE = {}
for _r in CORPUS:
    ART_USE[_r['art']] = ART_USE.get(_r['art'], 0) + 1


# ---------------------------------------------------------------- 校验
class Report:
    def __init__(self):
        self.errors = []
        self.warns = []

    def err(self, field, msg, fix=''):
        self.errors.append((field, msg, fix))

    def warn(self, field, msg, fix=''):
        self.warns.append((field, msg, fix))

    @property
    def ok(self):
        return not self.errors


PREFIX = ('ROW', 'NAME', 'DESC')


def split_prefix(line):
    """剥掉可选的 ROW| / NAME| / DESC| 前缀，返回 (kind, payload)。"""
    raw = line.strip()
    for k in PREFIX:
        if raw.startswith(k + '|'):
            return k, raw[len(k) + 1:]
    return 'ROW', raw


def parse_line(line, lineno=None):
    """把一行拆成 dict；返回 (dict, report)。字段数不对时 dict 为 None。"""
    rep = Report()
    where = '第 %d 行' % lineno if lineno else '该行'
    _kind, raw = split_prefix(line)
    if '｜' in raw or '\u3000' in raw:
        rep.err('格式', '%s 含全角竖线「｜」或全角空格，必须用半角 |' % where,
                '把中文输入法切到英文再粘贴')
    if '\t' in raw:
        rep.err('格式', '%s 含制表符，必须用 | 分隔' % where, '用 | 分隔 21 个字段')
    parts = raw.split('|')
    if len(parts) != 21:
        rep.err('格式', '%s 字段数 %d，应为 21' % (where, len(parts)),
                '字段顺序：' + '|'.join(FIELDS))
        return None, rep
    if any(p.strip() == '' for p in parts):
        empty = [FIELDS[i] for i, p in enumerate(parts) if p.strip() == '']
        rep.err('格式', '%s 有空字段：%s' % (where, ', '.join(empty)),
                '除 subArt 外任何字段都不可为空；subArt 留空也只能省略内容，不能整列缺失')
    return dict(zip(FIELDS, [p.strip() for p in parts])), rep


def check_row(r, rep, series=None, allow_existing_num=False, check_num_range=True):
    """单条规则校验。series 为空时按 num 推断。"""
    num = r.get('num', '')
    if not re.fullmatch(r'\d{3}', num):
        rep.err('num', 'num「%s」必须是 3 位数字（如 331）' % num, '按 (系序号-1)*33 + 序号 编号')
    else:
        infer = SERIES_ZH[(int(num) - 1) // 33] if 1 <= int(num) <= 396 else None
        if series is None:
            series = infer
        elif check_num_range and infer is not None and infer != series:
            rep.err('num', 'num %s 属于「%s」系，但声明为「%s」' % (num, infer, series),
                    '新增条目请用 397 起的编号，避免与既有系段冲突')
        if not allow_existing_num and num in EXISTING_NUMS:
            rep.warn('num', 'num %s 已存在，apply 会覆盖原条目' % num, '确认是改写而非新增')

    # 文本字段
    for f in ('name', 'nameEn', 'mech', 'scene', 'cost', 'counter', 'note'):
        if not r.get(f):
            rep.err(f, '%s 不能为空' % f)
    if r.get('name'):
        n = r['name']
        if len(n) > 8:
            rep.err('name', '能力名「%s」共 %d 字，上限 8' % (n, len(n)), '2~6 字最佳')
        if re.search(r'[·\.]', n):
            rep.err('name', '能力名「%s」含 · 或 .' % n, '三段是同源深化，不是「原名·二段」')
    if r.get('nameEn') and not re.fullmatch(r'[A-Za-z0-9 \-\']+', r['nameEn']):
        rep.err('nameEn', 'nameEn 只能含英文字母、数字、空格、连字符')

    for f, lo, hi in (('mech', 8, 40), ('scene', 10, 60), ('cost', 8, 40),
                      ('counter', 8, 40), ('note', 8, 32)):
        v = r.get(f) or ''
        if v and not (lo <= len(v) <= hi):
            rep.warn(f, '%s 长 %d 字，参考区间 %d~%d' % (f, len(v), lo, hi))

    # 闭集
    if r.get('effect') not in EFFECTS:
        rep.err('effect', 'effect「%s」不在闭集' % r.get('effect'), '可选：' + ' / '.join(EFFECTS))
    if r.get('pattern') not in PATTERNS:
        rep.err('pattern', 'pattern「%s」不在闭集' % r.get('pattern'), '可选：' + ' / '.join(PATTERNS))
    if r.get('costKind') not in COST_KINDS:
        rep.err('costKind', 'costKind「%s」不在闭集' % r.get('costKind'), '可选：' + ' / '.join(COST_KINDS))
    if r.get('status') not in STATUSES:
        rep.err('status', 'status「%s」不在闭集' % r.get('status'), '可选：' + ' / '.join(STATUSES))

    # 图元
    art = r.get('art', '')
    if art and art not in LEGAL_ART:
        rep.err('art', 'art「%s」不是合法主图元' % art,
                '主图元只能是 %d 个 Detailed*：%s' % (len(LEGAL_ART), ', '.join(sorted(LEGAL_ART))))
    sub = r.get('subArt', '')
    if sub:
        if sub not in LEGAL_ART:
            if sub in AUX_LEGAL:
                rep.warn('subArt', 'subArt「%s」是通用件，可作辅助层但不作副图元' % sub,
                         '副图元仅取 Detailed*；通用件写进 pattern 派生层即可，会被自动补上')
            else:
                rep.err('subArt', 'subArt「%s」非法' % sub,
                        '副图元取 Detailed*（可留空）；通用件（Rings[0] / Burst / Sparks …）由 pattern 自动派生')
        if sub == art:
            rep.warn('subArt', 'subArt 与 art 相同（主副同图元）', '副图元建议换近义件以拉开层次')

    # 颜色
    rgb = r.get('rgb', '')
    if rgb and not re.fullmatch(r'0[xX][0-9A-Fa-f]{6}', rgb):
        rep.err('rgb', 'rgb「%s」格式错误' % rgb, '必须形如 0xFF6B2A（0x + 6 位十六进制），不要 #')

    # 数值
    for f in ('costVal', 'power', 'radius', 'duration', 'statusDur'):
        lo, hi = RANGE[f]
        try:
            v = float(r.get(f, ''))
        except ValueError:
            rep.err(f, '%s「%s」不是数字' % (f, r.get(f)), '用小数，如 1.20')
            continue
        if not (lo <= v <= hi):
            rep.err(f, '%s=%s 超出 %s~%s' % (f, v, lo, hi))
    try:
        tier = int(r.get('tier', ''))
        if not 1 <= tier <= 9:
            rep.err('tier', 'tier=%d 超出 1~9' % tier)
        else:
            p = float(r.get('power', '0'))
            lo, hi = POWER_BY_TIER[tier]
            if not (lo <= p <= hi):
                rep.warn('power', '%d 阶（%s）的 power 通常落在 %s~%s，当前 %s' % (tier, TIER_NAME[tier], lo, hi, p),
                         'power 过高会被 rebalance 抬阶，过低会被降阶')
    except ValueError:
        rep.err('tier', 'tier「%s」不是整数' % r.get('tier'), '取 1~9')

    # 语义软校验
    patt, eff = r.get('pattern'), r.get('effect')
    if patt in PATTERNS and eff in EFFECTS and (patt, eff) not in PAIR_SEEN:
        rep.warn('pattern×effect', '396 条里没有「%s × %s」的组合' % (patt, eff),
                 '确认不是笔误；如确需新组合，先跑 preview 看层叠是否合理')
    if series and art in LEGAL_ART and art not in ART_BY_SERIES.get(series, set()):
        rep.warn('art×series', '「%s」系从未用过 %s' % (series, art),
                 '该系惯用：' + ', '.join(sorted(ART_BY_SERIES.get(series, set()))))
    st, eff = r.get('status'), r.get('effect')
    if st in STATUSES and eff in ('Heal', 'Shield', 'Buff') and st in ('stunned', 'burning', 'poisoned', 'frozen'):
        rep.warn('status×effect', '%s 是减益状态，却配了 %s 类效果' % (st, eff), '防御/治疗类多用 shield / dodge / rage')
    return series


def check_name_desc(kind, payload, rep, where=''):
    """NAME|num|二段名|三段名 与 DESC|num|二段述|三段述 的校验。"""
    parts = [x.strip() for x in payload.split('|')]
    if len(parts) != 3:
        rep.err(kind, '%s 应为 3 段：num|二段|三段，实际 %d' % (where + kind, len(parts)),
                '例：%s|死灰燎原|劫火焚天' % ('397' if kind == 'NAME' else '397'))
        return
    num, a, b = parts
    if not re.fullmatch(r'\d{3}', num):
        rep.err(kind, 'num「%s」必须是 3 位数字' % num)
    if kind == 'NAME':
        for label, v in (('二段名', a), ('三段名', b)):
            if not v:
                rep.err(kind, '%s 不能为空' % label)
            elif len(v) > 8:
                rep.err(kind, '%s「%s」%d 字，上限 8' % (label, v, len(v)))
            elif '·' in v or '.' in v:
                rep.err(kind, '%s「%s」含 · 或 .' % (label, v), '三段是同源深化，不加后缀')
        if a and b and a == b:
            rep.warn(kind, '二段名与三段名相同', '三段应质变，不只是同义反复')
    else:
        for label, v in (('二段述', a), ('三段述', b)):
            if len(v) < 20:
                rep.err(kind, '%s 仅 %d 字，太短' % (label, len(v)), '40~90 字：先写「扩展了什么」，再写「代价」')
            elif len(v) > 120:
                rep.warn(kind, '%s %d 字，偏长' % (label, len(v)), '60~90 字最佳')
        if a and b and a == b:
            rep.err(kind, '二段述与三段述完全相同', '二段是「同一机制放大」，三段是「触及本源+反转」')


def fmt_report(rep, title):
    out = []
    if rep.ok and not rep.warns:
        out.append('✅ %s：通过' % title)
        return '\n'.join(out)
    if rep.ok:
        out.append('⚠️  %s：通过，但有 %d 条提醒' % (title, len(rep.warns)))
    else:
        out.append('❌ %s：%d 个错误，%d 条提醒' % (title, len(rep.errors), len(rep.warns)))
    for f, m, fix in rep.errors:
        out.append('  [错误·%s] %s' % (f, m))
        if fix:
            out.append('            → %s' % fix)
    for f, m, fix in rep.warns:
        out.append('  [提醒·%s] %s' % (f, m))
        if fix:
            out.append('            → %s' % fix)
    return '\n'.join(out)


# ---------------------------------------------------------------- 预览
def stage_names(num):
    """读 names3.txt / stage_desc3.txt，返回 (二段名, 三段名, 二段述, 三段述)。"""
    n2 = n3 = d2 = d3 = ''
    p = os.path.join(BASE, 'names3.txt')
    if os.path.exists(p):
        for line in io.open(p, encoding='utf-8'):
            parts = line.strip().split('|')
            if len(parts) == 3 and parts[0] == num:
                n2, n3 = parts[1], parts[2]
    p = os.path.join(BASE, 'stage_desc3.txt')
    if os.path.exists(p):
        for line in io.open(p, encoding='utf-8'):
            parts = line.strip().split('|')
            if len(parts) == 3 and parts[0] == num:
                d2, d3 = parts[1], parts[2]
    return n2, n3, d2, d3


def cmd_preview(r, series):
    n2, n3, d2, d3 = stage_names(r['num'])
    names = [r['name'], n2 or (r['name'] + '（缺二段名）'), n3 or (r['name'] + '（缺三段名）')]
    rows = []
    for idx in range(3):
        fx = gen_fx.build_stage(r, idx, series, names[idx], {r['num']: d2} if d2 else {},
                                {r['num']: d3} if d3 else {})
        rows.append(fx)

    print('=' * 78)
    print('%s  %s ｜%s系｜%s｜%s' % (r['num'], r['name'], series, r['pattern'], TIER_NAME[int(r['tier'])]))
    print('=' * 78)
    print('%-4s %-10s %-26s %-22s %s' % ('段', '阶位', '主/副图元', '辅助层', '规模×时长'))
    for fx in rows:
        c, e = fx['cast'], fx['evolve']
        print('%-4s %-10s %-26s %-22s ×%.2f / ×%.2f%s' % (
            e['stage'], e['tier'] + ('·满' if e['capped'] else ''),
            '%s / %s' % (c['art'].replace('Detailed', ''), (c['sub_art'] or '—').replace('Detailed', '')),
            ('|'.join(x.replace('Detailed', '') for x in c['aux']))[:22] or '—',
            e['scale'], e['t_mult'], '  ⚠capped' if e['capped'] else ''))
    print()
    print('%-4s %-30s %-22s %s' % ('段', '时序 起/蓄/放/中/余 = 总', '粒子 尺寸→ 寿命', '运镜/环境'))
    for fx in rows:
        t, p, cm, en = fx['timeline'], fx['particle'], fx['camera'], fx['env']
        print('%-4s %-30s %-22s %s' % (
            fx['evolve']['stage'],
            '%s/%s/%s/%s/%s=%s' % (t['windup'], t['charge'], t['release'], t['impact'], t['settle'], t['total']),
            '%s→%s %ss' % (p['size0'], p['size1'], p['life']),
            '%s | %s/%s/%s' % (cm['shake'], en['terrain'], en['residue'], en['ambient'])))
    print()
    for fx in rows:
        print('【%s】%s' % (fx['evolve']['stage'], fx['ai_prompt']))
        print()
    aux_note = [len(fx['cast']['aux']) for fx in rows]
    over = [i + 1 for i, n in enumerate(aux_note) if n > 3]
    if over:
        print('⚠ 第 %s 段附加层 %s > 3，运行时只播前 3 个（SpawnExtras 上限）'
              % ('/'.join(map(str, over)), [aux_note[i - 1] for i in over]))


# ---------------------------------------------------------------- 骨架
def cmd_scaffold(series, tier, num=None):
    if num is None:
        nums = [int(n) for n in EXISTING_NUMS]
        num = '%03d' % (max(nums) + 1)
    arts = sorted(ART_BY_SERIES.get(series, set()))
    print('# 待填骨架｜系列=%s｜阶位=%d（%s）｜num=%s' % (series, tier, TIER_NAME[tier], num))
    print('# 字段顺序：' + '|'.join(FIELDS))
    main = arts[0] if arts else 'DetailedCompositeShockRings'
    print('# ↓ 三行都要填满，apply 会分别写入 data/、names3.txt、stage_desc3.txt')
    print('ROW|%s|能力名|NameEn|机制一句话（含边界）|画面一句话（具体动作+物件+反常细节）|代价一句话（可累积）|克制一句话（明确失效条件）|判词一句话（10~20字反差）|Damage|Burst|BodyHeat|0.10|%s|%s|0xFF6B2A|1.00|2.20|3.00|burning|2.50|%d'
          % (num, main, main, tier))
    print('NAME|%s|二段名|三段名' % num)
    print('DESC|%s|二段描述（扩展了什么+代价，40~90字）|三段描述（触及本源+反转，40~90字）' % num)
    print('# 该系可用主图元：' + ', '.join(arts))


# ---------------------------------------------------------------- 应用
def check_text(text, series=None, verbose=False):
    """校验一整段文本（可含 ROW|/NAME|/DESC| 前缀）。返回 (总报告, rows, names, descs)。"""
    rep_all = Report()
    rows, names, descs = [], [], []
    batch_nums = set()
    for i, line in enumerate(text.splitlines(), 1):
        raw = line.strip()
        if not raw or raw.startswith('#'):
            continue
        kind, _payload = split_prefix(raw)
        rep = Report()
        if kind in ('NAME', 'DESC'):
            check_name_desc(kind, raw[len(kind) + 1:], rep, '第 %d 行 ' % i)
            if rep.ok:
                (names if kind == 'NAME' else descs).append(
                    [x.strip() for x in raw[len(kind) + 1:].split('|')])
        else:
            r, rep = parse_line(raw, i)
            if r:
                check_row(r, rep, series)
                if r['num'] in batch_nums:
                    rep.err('num', '本批次内 num %s 重复' % r['num'])
                batch_nums.add(r['num'])
                if rep.ok:
                    rows.append(r)
        if verbose and (rep.errors or rep.warns):
            print(fmt_report(rep, '第 %d 行' % i))
        rep_all.errors += rep.errors
        rep_all.warns += rep.warns
    return rep_all, rows, names, descs


def _upsert(path, num, payload):
    """把 num|... 一行写入/替换到文件（保留注释与其余行）。"""
    lines = [l.rstrip('\n') for l in io.open(path, encoding='utf-8')] if os.path.exists(path) else []
    out, replaced = [], False
    for line in lines:
        parts = line.split('|')
        if line and not line.startswith('#') and parts[0] == num:
            out.append('%s|%s' % (num, payload))
            replaced = True
        else:
            out.append(line)
    if not replaced:
        out.append('%s|%s' % (num, payload))
    io.open(path, 'w', encoding='utf-8', newline='\n').write('\n'.join(out) + '\n')
    return replaced


def cmd_apply(path, series):
    text = io.open(path, encoding='utf-8').read()
    rep, rows, names, descs = check_text(text, series, verbose=True)
    if not rep.ok:
        sys.exit('\n❌ 存在错误，未写入任何文件。修完再跑。')
    if not rows and not names and not descs:
        sys.exit('❌ 文件里没有有效数据行（需 ROW| / NAME| / DESC| 前缀或裸 21 字段行）')

    touched = set()
    for r in rows:
        infer = SERIES_ZH[(int(r['num']) - 1) // 33] if 1 <= int(r['num']) <= 396 else ''
        target_series = series or infer
        fname = SERIES_FILE.get(target_series)
        if not fname:
            sys.exit('❌ 无法推断 num %s 所属系列，请加 --series' % r['num'])
        fp = os.path.join(BASE, 'data', fname)
        lines = [l.rstrip('\n') for l in io.open(fp, encoding='utf-8')]
        out, replaced = [], False
        for line in lines:
            if line and not line.startswith('#') and line.split('|')[0] == r['num']:
                out.append('|'.join(r[k] for k in FIELDS))
                replaced = True
            else:
                out.append(line)
        if not replaced:
            out.append('|'.join(r[k] for k in FIELDS))
        io.open(fp, 'w', encoding='utf-8', newline='\n').write('\n'.join(out) + '\n')
        touched.add(fname)
        print('  %s %s → data/%s' % ('改写' if replaced else '追加', r['num'], fname))

    for num, a2, b2 in names:
        _upsert(os.path.join(BASE, 'names3.txt'), num, '%s|%s' % (a2, b2))
        print('  %s %s → names3.txt' % ('改写' if num in EXISTING_NUMS else '追加', num))
    for num, a2, b2 in descs:
        _upsert(os.path.join(BASE, 'stage_desc3.txt'), num, '%s|%s' % (a2, b2))
        print('  %s %s → stage_desc3.txt' % ('改写' if num in EXISTING_NUMS else '追加', num))

    missing = [r['num'] for r in rows if r['num'] not in {n[0] for n in names}]
    if missing:
        print('  ⚠ %s 缺少三段名，二/三段会沿用本名' % ', '.join(missing))

    new_nums = [r['num'] for r in rows if r['num'] not in EXISTING_NUMS]
    if new_nums:
        print('\n⚠ 新增条目 %s 只生成了演出规格；图鉴（AbilityCodexData.*.cs）与技能表尚未注册。' % ', '.join(new_nums))
        print('  两条路：① 跑 rebalance_tiers.py 全系重排（会改写全部 tier 与图鉴行）；')
        print('          ② 手工按现有格式追加一行 AbilityCodexEntry（不影响其余条目）。')

    print('\n▶ 重跑生成管线…')
    for script in ('gen_fx.py', 'gen_fx_stage.py'):
        rc = subprocess.call([sys.executable, os.path.join(BASE, script)], cwd=ROOT)
        if rc != 0:
            sys.exit('❌ %s 失败' % script)
    print('\n▶ 改动范围：')
    subprocess.call(['git', 'status', '--short',
                     'AbilitySystemDesign/', 'Code/Combat/Fx/StageSpec/'], cwd=ROOT)
    print('\n下一步：dotnet build 确认编译，进游戏按 Shift+G 复核参数回放。')


def main():
    ap = argparse.ArgumentParser(description='AI 特效生成协议 · 自检工具')
    sub = ap.add_subparsers(dest='cmd', required=True)

    p = sub.add_parser('check', help='校验文件或单行')
    p.add_argument('file', nargs='?')
    p.add_argument('--inline', help='直接校验一行文本')
    p.add_argument('--series', help='所属系列，缺省按 num 推断')

    p = sub.add_parser('preview', help='预览推导结果，不写文件')
    p.add_argument('--inline', help='一行 21 字段')
    p.add_argument('--num', help='按已有 num 预览')
    p.add_argument('--series')

    p = sub.add_parser('scaffold', help='输出待填骨架')
    p.add_argument('--series', required=True, choices=SERIES_ZH)
    p.add_argument('--tier', type=int, required=True)
    p.add_argument('--num')

    p = sub.add_parser('apply', help='校验 + 写入 + 重跑管线')
    p.add_argument('file')
    p.add_argument('--series')

    a = ap.parse_args()

    if a.cmd == 'scaffold':
        cmd_scaffold(a.series, a.tier, a.num)
        return

    if a.cmd == 'check':
        if a.inline:
            text = a.inline
        elif a.file:
            text = io.open(a.file, encoding='utf-8').read()
        else:
            sys.exit('需要文件路径或 --inline')
        rep_all, rows, names, descs = check_text(text, a.series, verbose=True)
        n = len(rows) + len(names) + len(descs)
        print(fmt_report(rep_all, '%d 项' % n))
        sys.exit(0 if rep_all.ok else 1)

    if a.cmd == 'preview':
        if a.num:
            path = None
            for f, s in SERIES_FILE.items():
                p = os.path.join(BASE, 'data', s)
                if os.path.exists(p) and any(l.split('|')[0] == a.num for l in io.open(p, encoding='utf-8')):
                    path, series = p, f
                    break
            if not path:
                sys.exit('❌ 找不到 num %s' % a.num)
            for line in io.open(path, encoding='utf-8'):
                if line.split('|')[0] == a.num:
                    r, rep = parse_line(line)
                    break
            cmd_preview(r, series)
            return
        if not a.inline:
            sys.exit('需要 --num 或 --inline')
        r, rep = parse_line(a.inline)
        check_row(r, rep, a.series)
        print(fmt_report(rep, r['name'] if r else '单行'))
        if not rep.ok:
            sys.exit(1)
        if a.series:
            series = a.series
        elif 1 <= int(r['num']) <= 396:
            series = SERIES_ZH[(int(r['num']) - 1) // 33]
        else:
            sys.exit('❌ num %s 超出既有 396 条，需用 --series 指定所属系列' % r['num'])
        cmd_preview(r, series)
        return

    if a.cmd == 'apply':
        cmd_apply(a.file, a.series)


if __name__ == '__main__':
    main()
