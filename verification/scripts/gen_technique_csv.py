#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""从 mapping_techniques_fire.json 生成同名 CSV（单一事实源保证两边不漂）。"""
import csv, json, sys, os

root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
src = os.path.join(root, 'ability', 'mapping_techniques_fire.json')
dst = os.path.join(root, 'ability', 'mapping_techniques_fire.csv')

d = json.load(open(src, encoding='utf-8'))
cols = ['tech_id', 'name_zh', 'kind', 'require_entry', 'require_tier', 'existing',
        'effect', 'pattern', 'main_fx', 'main_t', 'main_scale', 'main_hue',
        'aux1', 'aux2', 'aux3', 'aux4', 'aux5', 'total_s', 'beats', 'gaps']
rows = []
for t in d['techniques']:
    seq = t['seq']
    main = next((s for s in seq if s['role'] == 'main'), None)
    aux = [s for s in seq if s['role'] != 'main']
    def fmt(s):
        return '%s@%ss/%s/hue%+d%s' % (s['fx'], s['t'], s.get('anchor', '-'), s.get('hue', 0),
                                       ('/a%.2f' % s['alpha']) if 'alpha' in s else '')
    gaps = ' | '.join('%s（近似：%s，保真度%s）' % (g['gap'], g['approx'], g['fidelity']) for g in t.get('gaps', []))
    rows.append({
        'tech_id': t['id'], 'name_zh': t['name'], 'kind': t['kind'],
        'require_entry': t['require_entry'], 'require_tier': t['require_tier'],
        'existing': 'Y' if t['existing'] else 'N',
        'effect': t['effect'], 'pattern': t['pattern'],
        'main_fx': main['fx'] if main else '', 'main_t': main['t'] if main else '',
        'main_scale': main['scale'] if main else '', 'main_hue': main.get('hue', '') if main else '',
        'aux1': fmt(aux[0]) if len(aux) > 0 else '',
        'aux2': fmt(aux[1]) if len(aux) > 1 else '',
        'aux3': fmt(aux[2]) if len(aux) > 2 else '',
        'aux4': fmt(aux[3]) if len(aux) > 3 else '',
        'aux5': fmt(aux[4]) if len(aux) > 4 else '',
        'total_s': t['total'], 'beats': '/'.join(d['beats']), 'gaps': gaps,
    })
with open(dst, 'w', encoding='utf-8', newline='') as f:
    w = csv.DictWriter(f, fieldnames=cols)
    w.writeheader(); w.writerows(rows)
print('wrote', dst, len(rows), 'rows')
