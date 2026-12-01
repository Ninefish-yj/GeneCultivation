#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
反向解析受保护基线 StageSpec/*.cs，提取 1188 段全字段，生成 cs_override.json。

用途：HEAD cs 是 31cb5edb 落地的精修演出基线，其图元指派与轨迹/数量/震屏等调档
未回流 data/规则表。本脚本把 cs 现值落成覆盖表，供 gen_fx_stage.py 转写时优先取用，
保证重跑管线后 cs 与基线逐字段一致（diff=0）。

输入：Code/Combat/Fx/StageSpec/AbilityCodexFxSpecData.*.cs（受保护活基线）
输出：AbilitySystemDesign/cs_override.json
结构：{ "num": { "stage(1/2/3)": { art, sub, scale, tmul, rgb, capped,
        flt: [29 通道], extra, shake, terrain, residue, ambient, fb } } }
"""
import io
import json
import os
import re
import glob

BASE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(BASE)
CS_DIR = os.path.join(ROOT, 'Code', 'Combat', 'Fx', 'StageSpec')
OUT = os.path.join(BASE, 'cs_override.json')

# CodexStageFx 构造顺序（与 gen_fx_stage.row() 对齐）
R1 = re.compile(
    r'"sprite_(\d+)",\s*(\d+),\s*"([^"]*)",\s*"([^"]*)",\s*'
    r'([\d.]+)f,\s*([\d.]+)f,\s*0x([0-9A-Fa-f]+)u,\s*(true|false)')
RF = re.compile(r'new float\[\]\s*\{([^}]*)\}')
R3 = re.compile(r'"([^"]*)",\s*(\d+),\s*(\d+),\s*(\d+),\s*(\d+),\s*"([^"]*)"\)')

FLT_COUNT = 29


def parse_cs(path):
    out = {}
    txt = io.open(path, encoding='utf-8').read()
    for block in txt.split('new CodexStageFx(')[1:]:
        a = R1.search(block)
        fl = RF.search(block)
        b = R3.search(block)
        if not a or not fl or not b:
            raise ValueError('解析失败：%s\n%s' % (os.path.basename(path), block[:120]))
        g = a.groups()
        flt = [x.strip() for x in fl.group(1).split(',') if x.strip()]
        if len(flt) != FLT_COUNT:
            raise ValueError('%s sprite_%s 段%s flt 通道数=%d（应为 %d）'
                             % (os.path.basename(path), g[0], g[1], len(flt), FLT_COUNT))
        out.setdefault(g[0], {})[g[1]] = {
            'art': g[2], 'sub': g[3], 'scale': g[4], 'tmul': g[5],
            'rgb': g[6], 'capped': g[7] == 'true', 'flt': flt,
            'extra': b.group(1), 'shake': int(b.group(2)), 'terrain': int(b.group(3)),
            'residue': int(b.group(4)), 'ambient': int(b.group(5)), 'fb': b.group(6),
        }
    return out


def main():
    override = {}
    n_seg = 0
    for path in sorted(glob.glob(os.path.join(CS_DIR, 'AbilityCodexFxSpecData.*.cs'))):
        part = parse_cs(path)
        for num, stages in part.items():
            override.setdefault(num, {}).update(stages)
            n_seg += len(stages)

    json.dump(override, io.open(OUT, 'w', encoding='utf-8'),
              ensure_ascii=False, indent=1, sort_keys=True)
    print('覆盖表条目数：%d，段数：%d' % (len(override), n_seg))
    assert n_seg == 1188, '段数应为 1188，实际 %d' % n_seg
    print('已写出：%s' % OUT)


if __name__ == '__main__':
    main()
