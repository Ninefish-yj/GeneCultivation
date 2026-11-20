#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
修复 AbilityCodexSkillData.*.cs 的两类历史回写缺陷（可重复执行，幂等）。

缺陷 1（阶位错位）:
    rebalance_tiers.py 旧版 stage_re 用 "[^"]*" 匹配描述，无法处理转义引号 \\"，
    含 \\" 的阶段行被静默跳过，一段的 TargetTier/TierName 停留在重排前的旧值，
    出现"一段阶位高于二段""一段阶位与图鉴不符"等倒挂。

缺陷 2（封顶段门槛失效）:
    stage_line(..., capped) 把封顶段写成 realmMin=0, yearsMin=0，
    而 AbilityCodexStages.StageOf 从高段往低段判定，
    三段 0/0 恒真 → 跳过二段的 13 阶 / 90 年门槛提前解锁。

修复规则（以图鉴条目的 Tier 为唯一真源）:
    一段: target_tier = 图鉴 Tier, tier_name = TIER_NAME[图鉴 Tier]
    封顶段(order>=2 & capped): realm_min=13, years_min=90，gate 文案同步

用法: python3 AbilitySystemDesign/fix_skilldata.py [--check]
"""
import glob
import os
import re
import sys

BASE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(BASE)

TIER_NAME = {1: 'F级', 2: 'E级', 3: 'D级', 4: 'C级', 5: 'B级',
             6: 'A级', 7: 'S级', 8: 'SS级', 9: 'SSS级'}
CAP_REALM = 13
CAP_YEARS = 90
CAP_GATE = '进化链已满阶·SSS级为上限（需境界≥13阶）'


def load_entry_tiers():
    """sprite_id -> 图鉴固有 Tier"""
    tiers = {}
    pat = re.compile(
        r'new AbilityCodexEntry\(\s*"(sprite_\d{3})"\s*,\s*"[^"]*"\s*,\s*"[^"]*"\s*,'
        r'\s*AbilitySeries\.\w+\s*,\s*(\d+)')
    for path in glob.glob(os.path.join(ROOT, 'Code', 'Realm', 'AbilityCodex', 'AbilityCodexData.*.cs')):
        for m in pat.finditer(open(path, encoding='utf-8').read()):
            tiers[m.group(1)] = int(m.group(2))
    return tiers


def split_args(s):
    """按顶层逗号分割 C# 实参，忽略字符串内逗号并支持 \\" 转义。"""
    args, buf, in_str, esc = [], [], False, False
    for ch in s:
        if esc:
            buf.append(ch)
            esc = False
        elif ch == '\\':
            buf.append(ch)
            esc = True
        elif ch == '"':
            in_str = not in_str
            buf.append(ch)
        elif ch == ',' and not in_str:
            args.append(''.join(buf).strip())
            buf = []
        else:
            buf.append(ch)
    if buf:
        args.append(''.join(buf).strip())
    return args


def locate(line):
    """返回 (start, end, args)；args 为括号内 11 个实参。非目标行返回 None。"""
    key = 'new CodexSkillStage('
    if key not in line:
        return None
    i = line.index(key) + len(key)
    depth, in_str, esc, j = 1, False, False, i
    while j < len(line):
        ch = line[j]
        if esc:
            esc = False
        elif ch == '\\':
            esc = True
        elif ch == '"':
            in_str = not in_str
        elif not in_str:
            if ch == '(':
                depth += 1
            elif ch == ')':
                depth -= 1
                if depth == 0:
                    break
        j += 1
    inner = line[i:j]
    args = split_args(inner)
    if len(args) != 11:
        return None
    return i, j, args


def main():
    check_only = '--check' in sys.argv
    tiers = load_entry_tiers()
    if len(tiers) != 396:
        print('错误: 图鉴 Tier 解析 %d 条，应为 396' % len(tiers))
        return 1

    fixed_stage1 = 0
    fixed_cap = 0
    problems = []
    files = sorted(glob.glob(os.path.join(
        ROOT, 'Code', 'Realm', 'AbilityCodex', 'AbilityCodexSkillData.*.cs')))
    for path in files:
        text = open(path, encoding='utf-8').read()
        out_lines = []
        cur_id = None
        changed = False
        for line in text.split('\n'):
            m = re.search(r'new CodexSkillSet\("(sprite_\d{3})"', line)
            if m:
                cur_id = m.group(1)
            hit = locate(line)
            if hit and cur_id:
                i, j, a = hit
                order = int(a[0])
                target = int(a[4])
                capped = a[10] == 'true'
                new = list(a)
                if order == 1:
                    want = tiers[cur_id]
                    if target != want:
                        new[4] = str(want)
                        new[5] = '"%s"' % TIER_NAME[want]
                        fixed_stage1 += 1
                        problems.append((cur_id, '一段阶位', target, want))
                        changed = True
                elif capped:
                    if a[8] != str(CAP_REALM) or a[9] != str(CAP_YEARS):
                        new[8] = str(CAP_REALM)
                        new[9] = str(CAP_YEARS)
                        new[6] = '"%s"' % CAP_GATE
                        new[7] = '"觉醒满%d年"' % CAP_YEARS
                        fixed_cap += 1
                        problems.append((cur_id, '封顶门槛', (a[8], a[9]), (CAP_REALM, CAP_YEARS)))
                        changed = True
                if new != a:
                    line = line[:i] + ', '.join(new) + line[j:]
            out_lines.append(line)
        if changed and not check_only:
            open(path, 'w', encoding='utf-8').write('\n'.join(out_lines))

    print('一段阶位修正: %d 处' % fixed_stage1)
    print('封顶门槛修正: %d 处' % fixed_cap)
    for p in problems[:10]:
        print('  ', p)
    if check_only:
        return 0 if not problems else 2
    return 0


if __name__ == '__main__':
    sys.exit(main())
