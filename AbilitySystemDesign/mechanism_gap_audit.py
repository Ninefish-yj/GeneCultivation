#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
超能机制钩子缺口盘点（只读，不改源码）。

统计 396 个子系统类的钩子覆盖与数据语义，输出缺口清单：
- 已有钩子：OnCast / OnTick / OnExpire / OnPrepare / OnHit
- 是否挂持续场 SpawnField
- 候选补 OnTick：挂场 + 持续语义（Dot/Field/持续减益或伤害状态）+ 无 OnTick
- 候选补 OnExpire：用临时变身 Morph 但无 Expire 还原

口径（防臆造）：
- 仅按条目 Entry 的 EffectKind/Pattern/StatusId 与既有类体判定候选；
- OnPrepare 条件否决、OnHit 命中承接无结构化数据依据，一律列待设计，不在此自动判定；
- 跳伤/续状态档位参照既有 OnTick：跳伤倍率 0.02~0.10（中位 0.04），续白名单状态 1~1.2f。
"""
import os
import re
import sys
import collections

BASE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(BASE)
UNIQUE_DIR = os.path.join(ROOT, 'Code', 'Realm', 'AbilityCodex', 'Runtime', 'Unique')
DATA_DIR = os.path.join(ROOT, 'Code', 'Realm', 'AbilityCodex')

WHITELIST = {'burning', 'poisoned', 'frozen', 'stunned', 'slowness', 'shield',
             'rage', 'dodge', 'weakened', 'slow', 'ds_rooted'}
# 持续伤害/减益/控制状态：语义上适合由 OnTick 延续
DOT_STATUS = {'burning', 'poisoned', 'frozen', 'slowness', 'weakened', 'slow', 'stunned'}

RE_ENTRY_ID = re.compile(r'"(sprite_\d+)"')
RE_EFFECT = re.compile(r'AbilityEffectKind\.(\w+)')
RE_PATTERN = re.compile(r'AbilityFxPattern\.(\w+)')
RE_OVERRIDE = re.compile(r'Override\(\s*"([^"]+)",\s*pEntry\s*=>\s*new\s+(\w+)')
RE_CLASS = re.compile(r'internal\s+sealed\s+class\s+(\w+)\s*:\s*AbilitySystem')


def load_meta():
    meta = {}
    for fn in os.listdir(DATA_DIR):
        if not fn.startswith('AbilityCodexData.') or not fn.endswith('.cs'):
            continue
        for line in open(os.path.join(DATA_DIR, fn), encoding='utf-8'):
            if 'new AbilityCodexEntry' not in line:
                continue
            eid = RE_ENTRY_ID.search(line).group(1)
            ek = RE_EFFECT.search(line)
            pt = RE_PATTERN.search(line)
            st = next((w for w in WHITELIST if '"%s"' % w in line), '(空)')
            meta[eid] = (ek.group(1) if ek else '?', pt.group(1) if pt else '?', st)
    return meta


def read_sources():
    out = {}
    for root, _, files in os.walk(UNIQUE_DIR):
        for fn in sorted(files):
            if fn.endswith('.cs'):
                path = os.path.join(root, fn)
                out[path] = open(path, encoding='utf-8').read()
    return out


def extract_block(text, cls):
    m = re.search(r'(?m)^([ \t]*)internal\s+sealed\s+class\s+' + re.escape(cls) + r'\b', text)
    if not m:
        return None
    start = m.start()
    lines = text[:m.start()].splitlines()
    j = len(lines) - 1
    comment = []
    while j >= 0 and lines[j].strip().startswith('///'):
        comment.append(lines[j]); j -= 1
    comment.reverse()
    if comment:
        start = text.find(comment[0])
    brace, i, opened = 0, m.end(), False
    while i < len(text):
        ch = text[i]
        if ch == '{':
            brace += 1; opened = True
        elif ch == '}':
            brace -= 1
            if opened and brace == 0:
                i += 1; break
        i += 1
    return text[start:i] if brace == 0 else None


def main():
    meta = load_meta()
    sources = read_sources()
    overrides = {}
    for fn, text in sources.items():
        for m in RE_OVERRIDE.finditer(text):
            overrides[m.group(1)] = (m.group(2), text)

    blocks = {}
    for fn, text in sources.items():
        for m in RE_CLASS.finditer(text):
            blocks[m.group(1)] = extract_block(text, m.group(1))

    hooks = collections.Counter()
    cand_tick, cand_expire = [], []
    rows = []
    for eid, (cls, text) in sorted(overrides.items()):
        b = blocks.get(cls) or ''
        has = {h: ('override void %s' % h in b or 'override bool %s' % h in b)
               for h in ('OnPrepare', 'OnCast', 'OnHit', 'OnTick', 'OnExpire')}
        for h, v in has.items():
            if v:
                hooks[h] += 1
        has_field = 'SpawnField(' in b
        morph = 'TemporaryMorph.Morph' in b
        ek, pt, st = meta.get(eid, ('?', '?', '?'))
        rows.append((eid, ek, pt, st, has_field, has, cls))
        # 自身增益/位移场（护盾/怒气/闪避、Shield/Buff/Move）无持续减益语义，不补 tick
        self_buff = ek in ('Shield', 'Buff', 'Move') or st in ('shield', 'rage', 'dodge')
        if has_field and not has['OnTick'] and not self_buff and (ek == 'Dot' or pt == 'Field' or st in DOT_STATUS):
            cand_tick.append((eid, ek, pt, st, cls))
        if morph and not has['OnExpire']:
            cand_expire.append((eid, cls))

    print('条目/类总数:', len(rows))
    print('钩子覆盖:', dict(hooks))
    print('挂持续场:', sum(1 for r in rows if r[4]))
    print('\n候选补 OnTick:', len(cand_tick))
    for r in cand_tick:
        print('  ', r)
    print('候选补 OnExpire(Morph 无还原):', cand_expire or '无')

    # 本轮已补 OnTick 的条目（沿用既有 tick 档位：跳伤 0.02~0.04，续白名单状态）
    filled_tick = [
        ('sprite_106', 'Perception / Utility / slowness+weakened', '文案"持续虚弱"，tick 续 weakened/slowness'),
        ('sprite_320', 'Fate / Control / stunned', '文案"场地约束对决"，tick 续 stunned 压制'),
        ('sprite_355', 'Machine / Damage / burning', '文案"熔池、熔铸需要时间"，tick 续 burning + 小跳伤'),
        ('sprite_371', 'Concept / Debuff / weakened', '文案"新定义持续生效"，tick 续 weakened'),
    ]
    excluded_tick = [
        ('sprite_335', 'Shield / shield', '自身护盾盘面，盾量由 SelfStatus 承担，无持续减益'),
        ('sprite_354', 'Move / dodge', '凌空位移落点，无持续结算语义'),
        ('sprite_021', '变身 Morph 计时载体', '已有 OnExpire 还原原种族，不需 tick'),
    ]

    out_md = os.path.join(ROOT, 'AbilitySystemDesign', '机制钩子缺口清单.md')
    with open(out_md, 'w', encoding='utf-8') as f:
        f.write('# 超能机制钩子缺口清单\n\n')
        f.write('> 只读盘点自动生成；口径见 mechanism_gap_audit.py 头部。\n\n')
        f.write('- 条目/类总数：%d\n' % len(rows))
        f.write('- 钩子覆盖：%s\n' % dict(hooks))
        f.write('- 挂持续场：%d\n\n' % sum(1 for r in rows if r[4]))
        f.write('## 本轮已补 OnTick\n\n')
        for eid, desc, why in filled_tick:
            f.write('- `%s` %s：%s\n' % (eid, desc, why))
        f.write('\n## 待补 OnTick 候选（挂场 + 持续语义 + 无 OnTick）\n\n')
        f.write('\n'.join('- `%s` %s / %s / %s — `%s`' % r for r in cand_tick) or '无')
        f.write('\n\n## 规则排除（挂场但非持续减益/伤害）\n\n')
        for eid, desc, why in excluded_tick:
            f.write('- `%s` %s：%s\n' % (eid, desc, why))
        f.write('\n## 候选补 OnExpire（Morph 无还原）\n\n')
        f.write('\n'.join('- `%s` `%s`' % (e, c) for e, c in cand_expire) or '无')
        f.write('\n\n## 待设计（不臆造）\n\n')
        f.write('- OnPrepare 施法前条件否决：条目无结构化条件字段，Counter/Note 为文案，不翻译成硬规则。\n')
        f.write('- OnHit 命中承接：入口只表现不结算，缺逐条命中设计依据。\n')
        f.write('- 新状态 key / 新代价类型 / 新数值档位：受 SafeStatus 白名单与 CostKind 限定，不新增。\n')
    print('\n清单已写:', out_md)


if __name__ == '__main__':
    main()
