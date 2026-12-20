#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
将其余 126 条超能的技巧规格（verification/ability/techspec/*.json）生成：
  1) Code/Realm/AbilityCodex/Technique/Fire/TechniqueRows010~NNN.cs
  2) Code/Combat/Fx/PixelFx/PxTech<Suffix>.cs（每条技巧 1 个专属特效类）
  3) PxTechniqueTable.cs 的 <<GEN_EXTRA>> 区段
  4) verification/ability/tech_roster.json 的 extra 段（保留 laws 56 条原样）
用法：python3 tools/gen_tech_126.py [--pilot]
"""
import glob
import json
import os
import re
import sys

REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SPEC_DIR = os.path.join(REPO, 'verification', 'ability', 'techspec')
ROWS_DIR = os.path.join(REPO, 'Code', 'Realm', 'AbilityCodex', 'Technique', 'Fire')
FX_DIR = os.path.join(REPO, 'Code', 'Combat', 'Fx', 'PixelFx')
TABLE = os.path.join(FX_DIR, 'PxTechniqueTable.cs')
ROSTER_JSON = os.path.join(REPO, 'verification', 'ability', 'tech_roster.json')

WHITELIST = {'burning', 'poisoned', 'frozen', 'stunned', 'slowness', 'shield', 'rage', 'dodge', 'weakened', 'slow', 'ds_rooted'}
KINDS = {'Melee', 'Ranged', 'Field', 'Summon', 'Boon', 'Hex', 'Mobility', 'Oracle'}
EFFECTS = {'Damage', 'Dot', 'Heal', 'Shield', 'Buff', 'Debuff', 'Control', 'Summon', 'Move', 'Terrain', 'Utility'}
PATTERNS = {'Burst', 'Projectile', 'Field', 'Beam', 'Chain', 'Slash', 'Wave', 'Summon', 'Attach', 'Buff'}
COSTS = {'None', 'Health', 'Blood', 'BodyHeat', 'Lifespan', 'Memory', 'Emotion', 'Sense', 'Environment', 'Fate', 'Soul', 'Sanity', 'Time', 'Freedom', 'Identity'}
MOTIFS = ['Slash', 'Thrust', 'Projectile', 'Burst', 'Shield', 'BuffAura', 'Field', 'Cage', 'Chain', 'Beam',
          'Wave', 'Dash', 'Rain', 'Heal', 'Mark', 'Roar', 'Vortex', 'Summon', 'Wall', 'Corona']
ANCHORS = {'Self', 'Target', 'Ground', 'Hand'}

PAL_DARK = [(26, 9, 5), (16, 4, 3)]

MOTIF_EXT = {  # (horizontal, vertical-up) multiplier of Radius
    'Slash': (1.18, 1.20), 'Thrust': (1.08, 0.72), 'Projectile': (1.08, 1.62), 'Burst': (1.38, 1.25),
    'Shield': (1.12, 1.12), 'BuffAura': (1.08, 1.72), 'Field': (1.08, 0.62), 'Cage': (0.98, 1.32),
    'Chain': (1.08, 1.32), 'Beam': (1.12, 0.60), 'Wave': (1.12, 1.12), 'Dash': (1.30, 1.28),
    'Rain': (0.95, 0.00), 'Heal': (1.08, 1.55), 'Mark': (0.88, 1.25), 'Roar': (1.08, 1.05),
    'Vortex': (1.02, 1.95), 'Summon': (0.98, 1.68), 'Wall': (1.02, 1.18), 'Corona': (1.08, 2.28),
}


def qgroup(quality):
    return {'F': 0, 'E': 0, 'D': 0, 'C': 1, 'B': 1, 'A': 2, 'S': 2, 'SS': 3, 'SSS': 3}[quality]


def canvas_for(quality):
    g = qgroup(quality)
    return [(180, 124, 102), (204, 136, 112), (228, 150, 124), (252, 166, 138)][g]


def hex2rgb(h):
    h = h.strip().lstrip('#')
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))


def rgb2hex(c):
    return '#%02X%02X%02X' % tuple(max(0, min(255, int(round(v)))) for v in c)


def mix(a, b, k):
    return tuple(a[i] + (b[i] - a[i]) * k for i in range(3))


def make_palette(base_hex, mood):
    """hot-first 8 阶：0 最白热 → 7 最暗。所有色保持 R>=B（不偏蓝）。"""
    b = hex2rgb(base_hex)
    bright = 0.78 if mood in ('ult', 'boon', 'heal', 'shield') else 0.70
    pal = [
        mix(b, (255, 250, 236), bright + 0.10),
        mix(b, (255, 240, 208), bright - 0.12),
        b,
        mix(b, (116, 40, 12), 0.34),
        mix(b, (74, 22, 8), 0.60),
        mix(b, (34, 10, 5), 0.78),
        mix(PAL_DARK[0], b, 0.12),
        PAL_DARK[1],
    ]
    out = []
    for c in pal:
        r, g, bl = c
        r = max(0, min(255, r)); g = max(0, min(255, g)); bl = max(0, min(255, bl))
        bl = min(bl, max(0, r - 10), max(0, g - 2))
        out.append(rgb2hex((r, g, bl)))
    return out


def make_spark(pal):
    b = hex2rgb(pal[2])
    return [pal[0], rgb2hex(mix(b, (255, 224, 96), 0.5)), pal[2], rgb2hex(mix(b, (180, 50, 14), 0.5))]


def fnum(v):
    s = ('%.3f' % float(v)).rstrip('0').rstrip('.')
    return s + 'f' if '.' not in s else s + 'f'


def load_entries():
    data = json.load(open(os.path.join(SPEC_DIR, 'entries_data.json'), encoding='utf-8'))
    return {e['id']: e for e in data}


def load_specs():
    specs = []
    for p in sorted(glob.glob(os.path.join(SPEC_DIR, '*.json'))):
        base = os.path.basename(p)
        if base.startswith('_') or base == 'entries_data.json':
            continue
        try:
            d = json.load(open(p, encoding='utf-8'))
        except Exception as ex:
            print('SKIP bad json', base, ex)
            continue
        if isinstance(d, dict) and 'entries' in d:
            specs.extend(d['entries'])
        elif isinstance(d, dict) and 'entry' in d:
            specs.append(d)
        elif isinstance(d, list):
            specs.extend(d)
    return specs


def validate(entries, specs):
    errs = []
    seen_sfx = set()
    seen_name = set()
    exp_n = {'F': 2, 'E': 2, 'D': 2, 'C': 3, 'B': 3, 'A': 4, 'S': 4, 'SS': 5, 'SSS': 5}
    for sp in specs:
        eid = sp['entry']
        if eid not in entries:
            errs.append('unknown entry ' + eid); continue
        e = entries[eid]
        want = exp_n.get(e.get('quality', 'F'))
        if want and len(sp.get('techniques', [])) != want:
            errs.append('%s 技巧数 %d，应为 %d（%s）' % (eid, len(sp.get('techniques', [])), want, e.get('quality')))
        for t in sp.get('techniques', []):
            sfx = t.get('suffix', '')
            if not re.match(r'^[a-z][a-z0-9_]{2,40}$', sfx):
                errs.append(eid + ' bad suffix ' + str(sfx)); continue
            if sfx in seen_sfx:
                errs.append('dup suffix ' + sfx)
            seen_sfx.add(sfx)
            name = t.get('name', '')
            if not name or name in seen_name:
                errs.append(eid + ' dup/empty name ' + name)
            seen_name.add(name)
            if t.get('kind') not in KINDS: errs.append(sfx + ' kind ' + str(t.get('kind')))
            if t.get('effect') not in EFFECTS: errs.append(sfx + ' effect ' + str(t.get('effect')))
            if t.get('pattern') not in PATTERNS: errs.append(sfx + ' pattern ' + str(t.get('pattern')))
            if t.get('cost') not in COSTS: errs.append(sfx + ' cost ' + str(t.get('cost')))
            if t.get('status') and t['status'] not in WHITELIST: errs.append(sfx + ' status ' + t['status'])
            if not (1 <= int(t.get('tier', 0)) <= 6): errs.append(sfx + ' tier ' + str(t.get('tier')))
            if not (1 <= int(t.get('realm', 0)) <= 13): errs.append(sfx + ' realm ' + str(t.get('realm')))
            if not (1.2 <= float(t.get('radius', 0)) <= 7): errs.append(sfx + ' radius')
            if float(t.get('power', -1)) < 0: errs.append(sfx + ' power')
            if float(t.get('cooldown', -1)) < 0: errs.append(sfx + ' cooldown')
            if t.get('cost') == 'None':
                if float(t.get('costValue', 0)) != 0: errs.append(sfx + ' costValue should be 0')
            elif not (0 < float(t.get('costValue', 0)) <= 0.5):
                errs.append(sfx + ' costValue')
            pat = t.get('pattern')
            sd = float(t.get('statusDur', 0))
            if t.get('status'):
                if pat == 'Field':
                    if not (1 <= sd <= 4): errs.append(sfx + ' statusDur(field)=' + str(sd))
                elif not (0.5 <= sd <= 12): errs.append(sfx + ' statusDur=' + str(sd))
            fx = t.get('fx') or {}
            if fx.get('motif') not in MOTIFS: errs.append(sfx + ' motif ' + str(fx.get('motif')))
            if not (0 <= int(fx.get('variant', 0)) <= 5): errs.append(sfx + ' variant ' + str(fx.get('variant')))
            if t.get('anchor') and t['anchor'] not in ANCHORS: errs.append(sfx + ' anchor')
    return errs


def plan_technique(e, t):
    """把条目 + 规格补齐成完整技巧行和 FX 配方。"""
    sfx = t['suffix']
    quality = e['quality']
    W, H, oy = canvas_for(quality)
    ox = W // 2
    fx = dict(t.get('fx') or {})
    motif = fx.get('motif', 'Burst')
    variant = int(fx.get('variant', 0)) % 6
    hx, vy = MOTIF_EXT[motif]
    if motif == 'Chain' and variant == 4:
        vy = 2.35
    maxr = min((ox - 10) / max(0.1, hx), (oy - 8) / max(0.01, vy) if vy > 0 else 999, (W - ox - 10) / max(0.1, hx))
    r_default = [(36, 36, 36), (40, 40, 40), (47, 47, 47), (55, 55, 55)][qgroup(quality)]
    rad = float(fx.get('radius', r_default))
    rad = max(20.0, min(rad, maxr))
    dur = float(fx.get('dur', 2.2))
    hit_u = float(fx.get('hitU', 0.42))
    spread = float(fx.get('spread', 0.6))
    tilt = float(fx.get('tilt', 0.0))
    count = int(fx.get('count', 8))
    accent = int(fx.get('accent', 1))
    alt = bool(fx.get('alt', False))

    mood = t.get('mood') or ('ult' if int(t.get('tier', 1)) >= 6 else 'normal')
    base_rgb = t.get('rgb') or ('#' + e['rgb'].replace('0x', '').replace('0X', ''))
    if base_rgb.startswith('0x'):
        base_rgb = '#' + base_rgb[2:]
    pal = t.get('pal') or make_palette(base_rgb, mood)
    spark = t.get('spark') or make_spark(pal)

    # 决定锚点
    kind = t['kind']
    pattern = t['pattern']
    anchor = t.get('anchor')
    if not anchor:
        if kind in ('Boon', 'Mobility'):
            anchor = 'Self'
        elif pattern in ('Field',) or kind == 'Field':
            anchor = 'Ground'
        else:
            anchor = 'Target'

    anchor_enum = {'Self': 'PxAnchor.Self', 'Target': 'PxAnchor.Target', 'Ground': 'PxAnchor.Ground', 'Hand': 'PxAnchor.Hand'}[anchor]
    plan = {
        'suffix': sfx, 'id': 'tq_' + sfx,
        'name': t['name'], 'nameEn': t.get('nameEn', t['name']),
        'desc': t.get('desc', ''),
        'kind': kind, 'effect': t['effect'], 'pattern': pattern,
        'status': t.get('status'), 'statusDur': float(t.get('statusDur', 0)),
        'cooldown': float(t['cooldown']), 'tier': int(t['tier']), 'realm': int(t['realm']),
        'cost': t['cost'], 'costValue': float(t.get('costValue', 0)),
        'power': float(t['power']), 'radius': float(t['radius']), 'duration': float(t['duration']),
        'art': t.get('art') or e['art'], 'art2': t.get('art2') or e['art2'],
        'rgb': base_rgb,
        'anchor': anchor, 'anchor_enum': anchor_enum,
        'role': t.get('role', ''), 'motifText': t.get('motif', ''),
        'fx': {'motif': motif, 'variant': variant, 'seed': int(t['seed']) if 'seed' in t else (int(e['id'][-3:]) * 17 + int(sfx[-2:], 36) if False else 0),
               'w': W, 'h': H, 'ox': ox, 'oy': oy, 'dur': dur, 'hitU': hit_u, 'radius': rad,
               'spread': spread, 'tilt': tilt, 'count': count, 'accent': accent, 'alt': alt,
               'pal': pal, 'spark': spark},
    }
    return plan


def seed_of(eid, sfx, idx):
    h = 17
    for ch in sfx:
        h = (h * 31 + ord(ch)) & 0x7fffffff
    return 1000 + (int(eid.split('_')[1]) * 131 + idx * 37 + h % 97) % 8000


def emit_rows(plans):
    # 清掉旧生成文件
    for old in glob.glob(os.path.join(ROWS_DIR, 'TechniqueRows0[1-9][0-9].cs')):
        if int(re.search(r'TechniqueRows(\d+)', old).group(1)) >= 10:
            os.remove(old)
    files = []
    per_file = 52
    for fi in range(0, len(plans), per_file):
        chunk = plans[fi:fi + per_file]
        no = 10 + fi // per_file
        cls = 'TechniqueRows%03d' % no
        lines = ['namespace Code.Realm.AbilityCodex', '{',
                 '    /// <summary>',
                 '    /// 其余超能技巧行表（第 %d 批，%d 条）：纯数据，不引用 Unity；由 tools/gen_tech_126.py 生成。' % (no - 9, len(chunk)),
                 '    /// </summary>',
                 '    internal static class ' + cls, '    {', '        internal static readonly TechniqueRow[] All =', '        {']
        for p in chunk:
            desc = p['desc'].replace('"', '\\"')
            status = ('"%s"' % p['status']) if p['status'] else 'null'
            lines.append('            // %s · %s：%s' % (p['role'], p['name'], desc))
            lines.append('            new TechniqueRow(')
            lines.append('                "%s", "%s", "%s",' % (p['id'], p['name'], p['nameEn']))
            lines.append('                "%s",' % desc)
            lines.append('                TechniqueId.%s, "%s", %d, %d,' % (p['kind'], p['entry'], p['realm'], p['tier']))
            lines.append('                AbilityCostKind.%s, %s,' % (p['cost'], fnum(p['costValue'])))
            lines.append('                AbilityEffectKind.%s, AbilityFxPattern.%s,' % (p['effect'], p['pattern']))
            lines.append('                "%s", "%s", 0x%s,' % (p['art'], p['art2'], p['rgb'].lstrip('#').upper()))
            lines.append('                %s, %s, %s,' % (fnum(p['power']), fnum(p['radius']), fnum(p['duration'])))
            lines.append('                %s, %s, %s),' % (status, fnum(p['statusDur']) if p['status'] else '0f', fnum(p['cooldown'])))
            lines.append('')
        if lines[-1] == '':
            lines.pop()
        lines += ['        };', '    }', '}', '']
        path = os.path.join(ROWS_DIR, cls + '.cs')
        open(path, 'w', encoding='utf-8', newline='\n').write('\n'.join(lines))
        files.append(cls)
    return files


def pascal(sfx):
    return ''.join(w.capitalize() for w in sfx.split('_'))


def _bespoke():
    p = os.path.join(SPEC_DIR, '_bespoke.json')
    if not os.path.isfile(p):
        return set()
    return set(json.load(open(p, encoding='utf-8')).get('suffixes', []))


def emit_fx(plans):
    for f in glob.glob(os.path.join(FX_DIR, 'PxTechGen*.cs')):
        os.remove(f)
    skip = _bespoke()
    for p in plans:
        if p['suffix'] in skip:
            continue  # 专属意象手写版，不覆盖
        cls = 'PxTech' + pascal(p['suffix'])
        fx = p['fx']
        pal = ', '.join('PxColor.Hex("%s")' % c for c in fx['pal'])
        spk = ', '.join('PxColor.Hex("%s")' % c for c in fx['spark'])
        src = f'''using System;

namespace Code.Combat.Fx.PixelFx
{{
    /// <summary>
    /// {p['name']}（{p['id']}）：{p['entry']}「{p['entry_name']}」的{p['role']}。
    /// 母题 {fx['motif']}#{fx['variant']}；{p['desc']}
    /// </summary>
    public sealed class {cls} : IPxEffect
    {{
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-{p['suffix']}", "{p['name']}", {fx['w']}, {fx['h']}, {fx['ox']}, {fx['oy']}, {fnum(fx['dur'])}, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.{fx['motif']}, {fx['variant']}, {fx['seed']},
            {fnum(fx['w'])}, {fnum(fx['h'])}, {fnum(fx['ox'])}, {fnum(fx['oy'])}, {fnum(fx['dur'])},
            {fnum(fx['hitU'])}, {fnum(fx['radius'])}, {fnum(fx['spread'])}, {fnum(fx['tilt'])}, {fx['count']},
            new uint[] {{ {pal} }},
            new uint[] {{ {spk} }},
            {fx['accent']}, {'true' if fx['alt'] else 'false'});

        public void Update(float dt) {{ _fx.Update(dt); }}

        public void DrawBack(PxPainter p) {{ _fx.DrawBack(p); }}

        public void Draw(PxPainter p) {{ _fx.Draw(p); }}
    }}
}}
'''
        open(os.path.join(FX_DIR, cls + '.cs'), 'w', encoding='utf-8', newline='\n').write(src)


def emit_table(plans):
    s = open(TABLE, encoding='utf-8').read()
    a = s.index('// <<GEN_EXTRA_START>>')
    b = s.index('// <<GEN_EXTRA_END>>')
    head = s[:a + len('// <<GEN_EXTRA_START>> 其余 126 条超能技巧（gen_tech_126.py 生成，勿手改）')]
    tail = s[b:]
    rows = ['            // ── 其余 126 条超能（gen_tech_126.py） ──']
    last_chain = None
    for p in plans:
        if p.get('chain') != last_chain:
            rows.append('            // ── %s ──' % p.get('chain', ''))
            last_chain = p.get('chain')
        rows.append('            { "%s", new[] { new PxLayerSpec("px-tech-%s", 0f, 1f, 0f, 1f, %s, true) } },'
                     % (p['id'], p['suffix'], p['anchor_enum']))
    new = head + '\n' + '\n'.join(rows) + '\n            ' + tail
    open(TABLE, 'w', encoding='utf-8', newline='\n').write(new)


def emit_roster(plans, entries):
    d = json.load(open(ROSTER_JSON, encoding='utf-8'))
    extra = []
    by_entry = {}
    for p in plans:
        by_entry.setdefault(p['entry'], []).append(p)
    for eid in sorted(by_entry, key=lambda x: int(x.split('_')[1])):
        e = entries[eid]
        items = []
        for p in by_entry[eid]:
            fx = p['fx']
            items.append({
                'id': p['id'], 'name': p['name'], 'nameEn': p['nameEn'], 'kind': p['kind'],
                'role': p['role'], 'requireEntryId': eid, 'requireRealmTier': p['realm'], 'tier': p['tier'],
                'cost': {'kind': p['cost'], 'value': p['costValue']},
                'cooldown': p['cooldown'],
                'effect': {'effectKind': p['effect'], 'pattern': p['pattern'], 'power': p['power'],
                           'radius': p['radius'], 'duration': p['duration'],
                           'statusId': p['status'], 'statusDuration': p['statusDur']},
                'motif': p['motifText'] or p['desc'],
                'palette': list(reversed(fx['pal'])),  # 与既有 json 一致：暗→亮
                'sparks': fx['spark'],
                'phenomenon': p['desc'],
                'fxDesign': {'durationSec': fx['dur'], 'fps': 30, 'frames': int(round(fx['dur'] * 30)),
                             'motif': fx['motif'], 'variant': fx['variant'],
                             'anchor': p['anchor']},
            })
        extra.append({'entry': eid, 'name': e['name'], 'nameEn': e['nameEn'], 'chain': e['chain'],
                      'quality': e['quality'], 'techniques': items})
    d['extra'] = extra
    d['_status'] = 'approved-450' if len(extra) == 126 else d.get('_status', 'approved-56')
    d['_note'] = ('56 条九律 + 其余 126 条超能技巧（%d 条，extra 段，由 techspec 生成）。'
                  % sum(len(x['techniques']) for x in extra))
    json.dump(d, open(ROSTER_JSON, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    open(ROSTER_JSON, 'a', encoding='utf-8').write('\n')


def main():
    entries = load_entries()
    # 补 quality 字段（按链顶阶）
    ceil = {}
    for e in entries.values():
        ceil[e['chain']] = max(ceil.get(e['chain'], 0), e['tier'])
    names = {1: 'F', 2: 'E', 3: 'D', 4: 'C', 5: 'B', 6: 'A', 7: 'S', 8: 'SS', 9: 'SSS'}
    for e in entries.values():
        e['quality'] = names[ceil[e['chain']]]
        e['entry_name'] = e['name']

    specs = load_specs()
    errs = validate(entries, specs)
    if errs:
        print('VALIDATION ERRORS (%d):' % len(errs))
        for x in errs[:80]:
            print(' -', x)
        sys.exit(1)

    plans = []
    for sp in sorted(specs, key=lambda x: int(x['entry'].split('_')[1])):
        e = entries[sp['entry']]
        for i, t in enumerate(sp['techniques']):
            p = plan_technique(e, t)
            p['entry'] = e['id']
            p['entry_name'] = e['name']
            p['chain'] = e['chain']
            p['quality'] = e['quality']
            p['fx']['seed'] = seed_of(e['id'], p['suffix'], i)
            plans.append(p)

    files = emit_rows(plans)
    emit_fx(plans)
    emit_table(plans)
    emit_roster(plans, entries)
    print('entries=%d techniques=%d rows_files=%s' % (len(specs), len(plans), ','.join(files)))


if __name__ == '__main__':
    main()