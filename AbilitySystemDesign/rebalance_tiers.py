#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
超能品阶重排（F~SSS · 9 阶）
--------------------------------
以 data/s*.txt 为唯一数据源：
  评分 = 数值强度（power/radius/duration/效果类型）+ 叙事权重（名字设定逼格）
  → 系内排序 → 按固定比例分入 1~9 阶（每个系：F/E/D/C/B/A 各 4 条，S/SS/SSS 各 3 条）
然后回写：
  1) data/s*.txt 的 tier 列
  2) AbilityCodexData.*.cs 的阶位参数（第 5 个参数）
  3) AbilityCodexSkillData.*.cs 的套装配色阶与三段门槛

运行：python3 AbilitySystemDesign/rebalance_tiers.py
之后仍需重跑 gen.py / gen_fx.py / gen_fx_stage.py 刷新文档与二、三段规格。
"""
import glob
import os
import re

BASE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(BASE)
SERIES_FILES = sorted(glob.glob(os.path.join(BASE, 'data', 's*.txt')))

TIER_NAME = {1: 'F级', 2: 'E级', 3: 'D级', 4: 'C级', 5: 'B级',
             6: 'A级', 7: 'S级', 8: 'SS级', 9: 'SSS级'}
# 进化到目标 Tier 的门槛（索引=目标 Tier）
MIN_REALM = {0: 0, 1: 0, 2: 0, 3: 3, 4: 5, 5: 7, 6: 9, 7: 11, 8: 12, 9: 13}
MIN_YEARS = {0: 0, 1: 0, 2: 2, 3: 5, 4: 10, 5: 20, 6: 30, 7: 45, 8: 65, 9: 90}
# 每个系 33 条的阶位配比（从低到高）
SLICES = [(1, 4), (2, 4), (3, 4), (4, 4), (5, 4), (6, 4), (7, 3), (8, 3), (9, 3)]

KIND_W = {
    'Damage': 0.72, 'Control': 0.78, 'Summon': 0.82, 'Terrain': 0.60,
    'Dot': 0.62, 'Debuff': 0.55, 'Buff': 0.58, 'Heal': 0.55,
    'Shield': 0.48, 'Move': 0.42, 'Utility': 0.38,
}

# 设定上真正“逆天”的名字：强制进入系内前三（S/SS/SSS）
MUST_TOP = {
    '时光倒流', '命运改写', '世界之眼', '全知之眼', '归一', '无', '造物', '世界树',
    '亡灵天灾', '兽王降临', '肉身成圣', '人格分裂', '万象归尘', '因果审判',
    '时光尽头', '绝对洞察', '天地耳目', '岁月永恒', '熔天', '雷劫', '寂灭寒潮',
    '界门', '大挪移', '昨日重现', '轮回眼', '全知一瞬', '灵魂透视',
    '停秒', '倒果', '天地逆转', '世界重写', '万物归心',
}
HIGH_KW = ['世界', '全知', '归一', '造物', '永恒', '轮回', '规则', '法则', '生死',
           '天灾', '降临', '成圣', '归尘', '审判', '尽头', '绝对', '万象', '虚空', '归墟']
LOW_KW = ['嗅', '闻', '听', '触', '观微', '明察', '测谎', '鹰眼', '铁胃', '止血',
          '乌鸦', '蜂群', '蝉', '蛛丝', '狐惑', '回息', '拼装', '拆解', '短距',
          '缩地', '隔空', '轻身', '铁布衫', '兽皮', '灵敏', '骨刺', '自愈', '愈伤',
          '共生', '缓速', '加速', '幸运转轮', '预言', '押注', '因缘', '传信']


def narr_score(name):
    if name in MUST_TOP:
        return 1.0
    for kw in LOW_KW:
        if kw in name:
            return 0.10
    for kw in HIGH_KW:
        if kw in name:
            return 0.90
    for kw in ['神', '圣', '帝', '主', '劫', '灭', '湮', '渊', '命运', '因果',
               '时间', '空间', '灵魂', '创', '终', '逆']:
        if kw in name:
            return 0.62
    return 0.35


def load_series(path):
    rows = []
    with open(path, encoding='utf-8') as f:
        for line in f:
            raw = line.rstrip('\n')
            if not raw or raw.startswith('#'):
                continue
            parts = raw.split('|')
            if len(parts) < 21:
                continue
            rows.append(parts)
    return rows


def assign(rows):
    def norm(vals, v):
        lo, hi = min(vals), max(vals)
        return 0.5 if hi - lo < 1e-6 else (v - lo) / (hi - lo)

    pows = [float(r[15]) for r in rows]
    rads = [float(r[16]) for r in rows]
    durs = [float(r[17]) for r in rows]
    scored = []
    for r in rows:
        s = (0.38 * norm(pows, float(r[15]))
             + 0.14 * norm(rads, float(r[16]))
             + 0.12 * norm(durs, float(r[17]))
             + 0.16 * KIND_W.get(r[8], 0.5)
             + 0.20 * narr_score(r[1]))
        if r[1] in MUST_TOP:
            s += 0.50
        scored.append((s, r))
    scored.sort(key=lambda x: (-x[0], int(x[1][0])))
    out = {}
    idx = 0
    for tier, count in reversed(SLICES):   # 分数从高到低 → 先分 SSS
        for _ in range(count):
            out[scored[idx][1][0]] = tier
            idx += 1
    return out


def patch_codex_cs(tiers):
    changed = 0
    for path in glob.glob(os.path.join(ROOT, 'Code', 'Realm', 'AbilityCodex', 'AbilityCodexData.*.cs')):
        text = open(path, encoding='utf-8').read()
        lines = []
        for line in text.split('\n'):
            m = re.search(r'new AbilityCodexEntry\("sprite_(\d+)", .*?AbilitySeries\.(\w+), (\d+),', line)
            if m and m.group(1) in tiers and tiers[m.group(1)] != int(m.group(3)):
                line = line.replace('AbilitySeries.%s, %s,' % (m.group(2), m.group(3)),
                                    'AbilitySeries.%s, %d,' % (m.group(2), tiers[m.group(1)]), 1)
                changed += 1
            lines.append(line)
        open(path, 'w', encoding='utf-8').write('\n'.join(lines))
    return changed


def stage_line(base_tier, offset):
    """生成 CodexSkillStage 行的中段（阶位/门槛/门槛数值/capped）。"""
    target = base_tier + offset
    capped = target > 9
    if capped:
        target = 9
    tier_name = TIER_NAME[target]
    if offset == 0:
        return '%d, %d, "%s", "觉醒定相即得", "—", 0, 0, false' % (offset, target, tier_name)
    if capped:
        # 封顶段不是"无条件解锁"：仍要求最高境界/年数，否则 StageOf 从高段往低判定时
        # 0/0 恒真，会跳过二段的高门槛提前解锁三段。
        return '%d, %d, "%s", "进化链已满阶·SSS级为上限（需境界≥%d阶）", "觉醒满%d年", %d, %d, true' % (
            offset, target, tier_name, MIN_REALM[9], MIN_YEARS[9], MIN_REALM[9], MIN_YEARS[9])
    realm = MIN_REALM[target]
    years = MIN_YEARS[target]
    realm_gate = '角色境界≥%d阶' % realm if realm else '无境界门槛'
    years_gate = '觉醒满%d年' % years if years else '—'
    return '%d, %d, "%s", "%s", "%s", %d, %d, false' % (
        offset, target, tier_name, realm_gate, years_gate, realm, years)


def patch_skill_cs(tiers):
    changed = 0
    # 字面量必须支持 \\" 转义：旧版 "[^"]*" 会在含转义引号的描述处提前截断，
    # 导致该行静默跳过、一段阶位停留在旧值（阶位倒挂的根因）。
    lit = r'("(?:[^"\\]|\\.)*")'
    stage_re = re.compile(
        r'new CodexSkillStage\((\d), ' + lit + r', ' + lit + r', (\d), \d+, ' +
        lit + r', ' + lit + r', ' + lit + r', \d+, \d+, (?:true|false)\)')
    for path in glob.glob(os.path.join(ROOT, 'Code', 'Realm', 'AbilityCodex', 'AbilityCodexSkillData.*.cs')):
        text = open(path, encoding='utf-8').read()
        lines = []
        cur = None
        for line in text.split('\n'):
            m = re.search(r'new CodexSkillSet\("sprite_(\d+)", \d+, (\d+), "[^"]*"', line)
            if m:
                cur = tiers.get(m.group(1), int(m.group(2)))
                line = re.sub(r'(new CodexSkillSet\("sprite_\d+", \d+, )\d+, "[^"]*"',
                              r'\g<1>%d, "%s"' % (cur, TIER_NAME[cur]), line, count=1)
            if cur is not None:
                sm = stage_re.search(line)
                if sm:
                    order, name_q, desc_q, offset = int(sm.group(1)), sm.group(2), sm.group(3), int(sm.group(4))
                    new_mid = stage_line(cur, offset)
                    line = line[:sm.start()] + 'new CodexSkillStage(%d, %s, %s, %s)' % (
                        order, name_q, desc_q, new_mid) + line[sm.end():]
                    changed += 1
            lines.append(line)
        open(path, 'w', encoding='utf-8').write('\n'.join(lines))
    return changed


def main():
    all_tiers = {}
    for path in SERIES_FILES:
        rows = load_series(path)
        tiers = assign(rows)
        for r in rows:
            r[20] = str(tiers[r[0]])
            all_tiers[r[0]] = tiers[r[0]]
        out = []
        for line in open(path, encoding='utf-8'):
            raw = line.rstrip('\n')
            if raw and not raw.startswith('#') and raw.count('|') >= 20:
                parts = raw.split('|')
                parts[20] = str(tiers[parts[0]])
                raw = '|'.join(parts)
            out.append(raw)
        open(path, 'w', encoding='utf-8').write('\n'.join(out) + '\n')
        dist = {t: sum(1 for v in tiers.values() if v == t) for t in range(1, 10)}
        print(os.path.basename(path), '阶位分布', dist)

    print('\nC# 数据改写:', patch_codex_cs(all_tiers), '条；技能表改写:', patch_skill_cs(all_tiers), '行')
    print('总条目', len(all_tiers))
    print('\n各阶代表（前 6 个）:')
    for t in range(9, 0, -1):
        names = [n for n, v in sorted(all_tiers.items()) if v == t][:6]
        print(' %-5s n=%-3d %s' % (TIER_NAME[t], sum(1 for v in all_tiers.values() if v == t), ' '.join(names)))


if __name__ == '__main__':
    main()
