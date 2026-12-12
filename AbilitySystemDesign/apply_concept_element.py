#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
#556 元素系 ConceptKey 回填：按 gen_concept_sample.MANUAL 的归属，
给 AbilityCodexData.Element.cs 每条 new AbilityCodexEntry(...) 末尾追加第 24 实参概念 Key。
幂等：若末参已是引号字符串则跳过。仅改数据实参，不动构造函数与结算。
"""
import os, re, sys
import gen_concept_sample as g

CODE = g.CODE
PATH = os.path.join(CODE, "AbilityCodexData.Element.cs")


def find_bodies(text):
    """返回 [(start_of_'new', end_paren_index, body)]，end_paren_index 为配平的 ')' 下标。"""
    out = []
    key = "new AbilityCodexEntry("
    i = 0
    while True:
        i = text.find(key, i)
        if i < 0:
            break
        start = i + len(key)
        depth, in_str, esc, j = 1, False, False, start
        while j < len(text) and depth > 0:
            ch = text[j]
            if in_str:
                if esc: esc = False
                elif ch == "\\": esc = True
                elif ch == '"': in_str = False
            else:
                if ch == '"': in_str = True
                elif ch == "(": depth += 1
                elif ch == ")": depth -= 1
            j += 1
        out.append((i, j - 1, text[start:j - 1]))
        i = j
    return out


def main():
    text = open(PATH, encoding="utf-8").read()
    bodies = find_bodies(text)
    sys.stderr.write(f"找到 {len(bodies)} 条 Entry\n")
    edits = []
    applied, skipped = 0, 0
    for _, endpos, body in bodies:
        args = g.split_args(body)
        if len(args) < 23:
            continue
        eid = g.pstr(args[0])
        key = g.MANUAL.get(eid, ("nature",))[0]
        if len(args) >= 24:
            if g.pstr(args[23]) == key:
                skipped += 1
                continue
            edits.append((endpos - len(args[23]) - 1, endpos + 1, f'"{key}"'))
        else:
            # 在 ')' 之前插入 `, "key"`
            edits.append((endpos, endpos, f', "{key}"'))
        applied += 1
    # 从后往前替换，避免位移
    for s, e, rep in sorted(edits, key=lambda x: -x[0]):
        text = text[:s] + rep + text[e:]
    open(PATH, "w", encoding="utf-8", newline="\n").write(text)
    sys.stderr.write(f"回填 {applied} 条，已幂等跳过 {skipped} 条\n")

    # 复核
    again = find_bodies(text)
    bad = 0
    for _, _, body in again:
        args = g.split_args(body)
        eid = g.pstr(args[0])
        want = g.MANUAL.get(eid, ("nature",))[0]
        got = g.pstr(args[23]) if len(args) >= 24 else None
        if got != want:
            bad += 1
            sys.stderr.write(f"  ✗ {eid} want={want} got={got}\n")
    sys.stderr.write(f"复核：{len(again)} 条，不符 {bad} 条\n")
    return 0 if bad == 0 else 1


if __name__ == "__main__":
    sys.exit(main())
