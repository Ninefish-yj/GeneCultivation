#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把 tech_roster.json 的每条技巧定义，与仓内 px-tech-* 实现逐条比对，产出缺陷清单。

判定维度（全部以 roster 为唯一事实源）：
  P_PAL    色板：实现里 8 阶色板（hot-first，忽略顺序）与 roster palette（dark-first）不一致
  P_DUR    时长：实现 Duration 与 fxDesign.durationSec 偏差 > 0.05s
  P_FPS    帧率：实现 Fps 与 fxDesign.fps 不一致
  P_FRAME  帧数：round(Duration*Fps) 与 fxDesign.frames 不一致
  P_MOTIF  母题：实现的 PxMotif 与 fxDesign.motif 不一致（或无 motif 时与 effect.pattern 不搭）
  P_STAGE  stages：roster 写了 fxDesign.stages 但实现是"无阶段表"的配方骨架
  P_SHARED 素材互借：实现直接引用共享帧书（longkou_*/blast_core/fire_orb/fire_wave/dragon_spear）
  P_NOFX   无专属实现/无 fxDesign

用法：
  python3 verification/scripts/roster_conformance.py            # 打印汇总 + 明细前 N 条
  python3 verification/scripts/roster_conformance.py --json out.json
  python3 verification/scripts/roster_conformance.py --md out.md
"""
import argparse
import collections
import glob
import json
import os
import re
import sys

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
ROSTER = os.path.join(ROOT, 'verification/ability/tech_roster.json')
TABLE = os.path.join(ROOT, 'Code/Combat/Fx/PixelFx/PxTechniqueTable.cs')
FXDIR = os.path.join(ROOT, 'Code/Combat/Fx/PixelFx')

SHARED_BOOKS = ('longkou_flight', 'longkou_blast', 'blast_core', 'fire_orb', 'fire_wave', 'dragon_spear')

# roster 里的 effect.pattern / fxDesign.motif → 允许的 PxMotif 集合
PATTERN_OK = {
    'Field': {'Field', 'BuffAura', 'Corona', 'Wall'},
    'Burst': {'Burst', 'Vortex', 'Corona'},
    'Buff': {'BuffAura', 'Shield', 'Heal'},
    'Wave': {'Wave', 'Field'},
    'Attach': {'Mark', 'Burst'},
    'Projectile': {'Projectile', 'Thrust', 'Beam'},
    'Chain': {'Chain', 'Beam'},
    'Beam': {'Beam', 'Thrust'},
    'Slash': {'Slash', 'Thrust'},
    'Summon': {'Summon', 'Roar'},
}
MOTIF_NAME = {'Buff': 'BuffAura', 'Attach': 'Mark'}


def load_roster():
    data = json.load(open(ROSTER, encoding='utf-8'))
    techs = []
    for law in data['laws']:
        for t in law['techniques']:
            t['_law'] = law['name']
            t['_lawIndex'] = data['laws'].index(law) + 1
            t['_group'] = 'laws'
            techs.append(t)
    for e in data['extra']:
        for t in e['techniques']:
            t['_law'] = e['name']
            t['_lawIndex'] = data['laws'].index(law) + 1 if False else 0
            t['_group'] = 'extra'
            techs.append(t)
    return techs


def load_table():
    """tq_id -> px-tech-xxx（取主图层 Main=true 的那层）。"""
    src = open(TABLE, encoding='utf-8').read()
    out = {}
    for m in re.finditer(r'\{\s*"(tq_[a-z0-9_]+)"\s*,\s*new\[\]\s*\{(.*?)\}\s*\}', src, re.S):
        tid, body = m.group(1), m.group(2)
        specs = re.findall(r'new PxLayerSpec\("(px-tech-[a-z0-9_]+)",([^)]*)\)', body)
        if not specs:
            continue
        main = [s for s in specs if s[1].rstrip().endswith('true')]
        out[tid] = (main or specs)[0][0]
    return out


META_RE = re.compile(r'new PxEffectMeta\(\s*(?:"[^"]*"|[A-Za-z0-9_.]+)\s*,\s*"[^"]*"\s*,\s*(-?\d+)\s*,\s*(-?\d+)\s*,\s*(-?\d+)\s*,\s*(-?\d+)\s*,\s*([\d.]+)f\s*,\s*(\d+)\s*,\s*"([a-z]+)"')
RECIPE_RE = re.compile(r'new PxSkillRecipe\(\s*PxMotif\.(\w+)\s*,\s*(-?\d+)\s*,\s*(-?\d+)\s*,\s*([\d.]+)f\s*,\s*([\d.]+)f\s*,\s*([\d.]+)f\s*,\s*([\d.]+)f\s*,\s*([\d.]+)f\s*,\s*([\d.]+)f\s*,\s*([\d.]+)f\s*,\s*([\d.]+)f\s*,\s*([\d.]+)f\s*,\s*(-?\d+)\s*,\s*new uint\[\]\s*\{([^}]*)\}\s*,\s*new uint\[\]\s*\{([^}]*)\}', re.S)


def parse_impl(fx_id):
    """在 PxTech*.cs 里找 fx_id 的主实现（跳过 *Legacy.cs）。"""
    for p in sorted(glob.glob(os.path.join(FXDIR, 'PxTech*.cs'))):
        if p.endswith('Legacy.cs'):
            continue
        src = open(p, encoding='utf-8').read()
        if '"%s"' % fx_id not in src:
            continue
        info = {'file': os.path.relpath(p, ROOT)}
        m = META_RE.search(src)
        if m:
            info.update(w=int(m.group(1)), h=int(m.group(2)), ox=int(m.group(3)), oy=int(m.group(4)),
                        dur=float(m.group(5)), fps=int(m.group(6)), bg=m.group(7))
        if 'dur' not in info:
            # 样板类用常量而非字面量：public const int CanvasW = 480; Duration = 1.25f ...
            def _c(name, typ='float'):
                mm = re.search(r'public const %s %s\s*=\s*([^;]+);' % (typ, name), src)
                if not mm:
                    return None
                expr = mm.group(1).strip().rstrip('f').replace('f', '')
                if not re.fullmatch(r'[\d.\s+\-*/()]+', expr):
                    return None
                try:
                    return float(eval(expr, {'__builtins__': {}}, {}))
                except Exception:
                    return None
            info.update(w=_c('CanvasW', 'int'), h=_c('CanvasH', 'int'),
                        ox=_c('OriginX'), oy=_c('OriginY'),
                        dur=_c('Duration'), fps=_c('Fps', 'int'))
            info = {k: (int(v) if k in ('w', 'h', 'ox', 'oy', 'fps') and v is not None else v)
                    for k, v in info.items()}
        r = RECIPE_RE.search(src)
        if r:
            info.update(motif=r.group(1), variant=int(r.group(2)))
            info['pal'] = [x.strip().lower() for x in re.findall(r'Hex\("(#[0-9A-Fa-f]{6})"\)', r.group(14))]
        info['books'] = [b for b in SHARED_BOOKS if '"%s"' % b in src]
        info['stage_table'] = bool(re.search(r'StageTable|_stages|StageCount', src))
        info['aimed'] = 'IPxAimEffect' in src
        info['hit_time'] = 'HitTime' in src
        return info
    return None


def kind_of(t):
    """按既定口径给技巧归到 5 类动作原型（与量产分片同口径）。"""
    k = t['kind']
    ident = (t['id'] + t['name']).lower()
    if re.search(r'拳|掌|爪|指|肘|肩|抱摔|palm|fist|claw|finger', ident):
        return '拳掌指'
    if re.search(r'腿|脚|足|踢|踹|踩|踏|跺|膝|滑铲|kick|stomp|step', ident):
        return '腿脚'
    if k == 'Melee' or re.search(r'斩|剑|刀|劈|slash|cut', ident):
        return '武器斩击'
    if k in ('Field', 'Boon'):
        return '领域光环'
    return '投射召唤'


def batch_of(t):
    """B1..B4 批次映射（按既有复查报告口径）。"""
    k = t['kind']
    pat = t['effect']['pattern']
    if k == 'Melee':
        return 'B1'
    if pat in ('Burst', 'Slash') or k in ('Ranged', 'Melee'):
        return 'B1'
    if pat in ('Projectile', 'Beam', 'Wave', 'Chain') or k in ('Summon', 'Ranged'):
        return 'B2'
    if pat in ('Field', 'Buff') or k in ('Field', 'Boon', 'Hex'):
        return 'B3'
    return 'B4'


REVIEW = os.path.join(ROOT, 'verification/fx_review_2026-12-21.md')


def load_review():
    """既有复查报告里的 原型 / 批次 口径（450 行），作为量产分片的事实源。"""
    out = {}
    if not os.path.exists(REVIEW):
        return out
    src = open(REVIEW, encoding='utf-8').read()
    for tid, rest in re.findall(r'^\| (tq_[a-z0-9_]+) \|(.*)$', src, re.M):
        cells = [x.strip() for x in rest.split('|')]
        if len(cells) >= 6:
            out[tid] = {'proto': cells[4], 'batch': cells[5].split(' ')[0]}
    return out


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--json')
    ap.add_argument('--md')
    ap.add_argument('--limit', type=int, default=25)
    a = ap.parse_args()

    techs = load_roster()
    table = load_table()
    rev = load_review()
    rows = []
    for t in techs:
        fx = table.get(t['id'])
        imp = parse_impl(fx) if fx else None
        fd = t.get('fxDesign') or {}
        tags = []
        note = []
        if not fd:
            tags.append('P_NOFX')
            note.append('roster 无 fxDesign')
        if imp is None:
            if 'P_NOFX' not in tags:
                tags.append('P_NOFX')
            note.append('无 px-tech 实现')
        else:
            decl_pal = [c.lower() for c in t.get('palette') or []]
            impl_pal = imp.get('pal', [])
            if decl_pal and not impl_pal and imp.get('books'):
                tags.append('P_PAL')
                note.append('无专属色板（纯借共享素材）')
            if decl_pal and impl_pal and set(decl_pal) != set(impl_pal):
                inter = len(set(decl_pal) & set(impl_pal))
                tags.append('P_PAL')
                note.append('色板 %d/8 命中' % inter)
            if imp.get('dur') is not None and fd.get('durationSec') is not None:
                if abs(imp['dur'] - fd['durationSec']) > 0.05:
                    tags.append('P_DUR')
                    note.append('时长 %.2fs≠%.2fs' % (imp['dur'], fd['durationSec']))
            if imp.get('fps') is not None and fd.get('fps') and imp['fps'] != fd['fps']:
                tags.append('P_FPS')
                note.append('fps %d≠%d' % (imp['fps'], fd['fps']))
            if imp.get('dur') is not None and imp.get('fps') is not None and fd.get('frames'):
                if abs(round(imp['dur'] * imp['fps']) - fd['frames']) > 1:
                    tags.append('P_FRAME')
                    note.append('帧数 %d≠%d' % (round(imp['dur'] * imp['fps']), fd['frames']))
            dm = fd.get('motif')
            if dm and imp.get('motif'):
                want = MOTIF_NAME.get(dm, dm)
                allow = PATTERN_OK.get(t['effect']['pattern'], set())
                if imp['motif'] != want and imp['motif'] not in allow:
                    tags.append('P_MOTIF')
                    note.append('母题 %s≠%s' % (imp['motif'], want))
            if fd.get('stages') and not imp.get('stage_table'):
                tags.append('P_STAGE')
                note.append('stages %d 段无实现' % len(fd['stages']))
            if imp.get('books'):
                tags.append('P_SHARED')
                note.append('借共享帧书 ' + ','.join(imp['books']))
        rows.append({
            'id': t['id'], 'name': t['name'], 'kind': t['kind'], 'tier': t.get('tier'),
            'pattern': t['effect']['pattern'], 'law': t['_law'],
            'group': t['_group'],
            'proto': rev.get(t['id'], {}).get('proto') or kind_of(t),
            'batch': rev.get(t['id'], {}).get('batch') or batch_of(t),
            'fx': fx, 'file': (imp or {}).get('file'), 'tags': tags, 'note': '；'.join(note),
            'dur': (imp or {}).get('dur'), 'fps': (imp or {}).get('fps'),
            'decl_dur': fd.get('durationSec'), 'decl_fps': fd.get('fps'), 'decl_frames': fd.get('frames'),
            'stages': len(fd.get('stages') or []), 'palette': t.get('palette'),
            'pal': (imp or {}).get('pal'),
        })

    tagcount = collections.Counter()
    for r in rows:
        tagcount.update(r['tags'])
    cleanc = sum(1 for r in rows if not [x for x in r['tags'] if x != 'P_SHARED'])
    batchc = collections.Counter(r['batch'] for r in rows)
    protoc = collections.Counter(r['proto'] for r in rows)
    stagec = collections.Counter(r['stages'] for r in rows)

    print('=== 技巧总数 %d ===' % len(rows))
    print('无任何缺陷（不计 P_SHARED）: %d' % cleanc)
    print('缺陷计数:', dict(tagcount))
    print('批次映射:', dict(sorted(batchc.items())))
    print('动作原型:', dict(protoc))
    print('stages 段数分布:', dict(stagec))
    print('--- 明细前 %d 条 ---' % a.limit)
    for r in rows[:a.limit]:
        print('%-34s %-4s %-6s %-10s %s' % (r['id'], r['batch'], r['proto'], ','.join(r['tags']) or '-', r['note']))

    if a.json:
        json.dump({'rows': rows, 'counts': dict(tagcount)}, open(a.json, 'w', encoding='utf-8'),
                  ensure_ascii=False, indent=1)
        print('json ->', a.json)
    if a.md:
        with open(a.md, 'w', encoding='utf-8') as f:
            f.write('# 现有特效缺陷清单（roster 定义 vs 实现）\n\n')
            f.write('技巧总数 %d；无缺陷（不计素材互借）%d\n\n' % (len(rows), cleanc))
            for k, v in tagcount.most_common():
                f.write('- %s: %d\n' % (k, v))
            f.write('\n| id | 名称 | kind | 原型 | 批次 | 缺陷 | 说明 |\n|---|---|---|---|---|---|---|\n')
            for r in rows:
                f.write('| `%s` | %s | %s | %s | %s | %s | %s |\n' % (
                    r['id'], r['name'], r['kind'], r['proto'], r['batch'],
                    ','.join(r['tags']) or '-', r['note']))
        print('md ->', a.md)


if __name__ == '__main__':
    main()
