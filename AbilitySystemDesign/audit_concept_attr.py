#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
#556 归属路径量化审计：解析 396 条 Entry，分别按
  D  Design 表 Essence[num]（旧绑定表，已知错位）
  A  实码图元关键词（复刻 AbilityCodexGenes.cs 规则）
  B  按 Series 兜底
算本质词根，统计三者一致率、未命中清单、去重图元词覆盖。
仅审计，不改结算。
"""
import os, re, sys
import export_codex_table as ex

# 图元关键词 -> 词根（复刻 Genes.cs 的 Has 顺序，先 art 后 sec）
ART_RULES = [
    ("fire", ["Fire", "Flame", "Ember", "Blaze", "Pyre", "Cinder", "Magma"]),
    ("water", ["Water", "Tide", "Wave", "Dew", "Rain", "Spout"]),
    ("frost", ["Ice", "Frost", "Snow", "Glacier"]),
    ("thunder", ["Storm", "Lightning", "Thunder", "Bolt", "Zap"]),
    ("wind", ["Wind", "Cyclone", "Gale"]),
    ("earth", ["Rock", "Earth", "Stone", "Quake", "Spike"]),
    ("wood", ["Bloom", "Thorn", "Vine", "Leaf"]),
    ("light", ["Light", "Holy", "Radiance", "Dawn"]),
    ("shadow", ["Shadow", "Dark", "Night"]),
    ("metal", ["Metal", "Steel", "Iron", "Blade", "Edge"]),
    ("blood", ["Blood", "Crimson"]),
    ("death", ["Bone", "Death", "Grave", "Corpse", "Soul"]),
    ("psychic", ["Mind", "Psychic", "Psy", "Tele", "Thought"]),
    ("spacetime", ["Space", "Time", "Star", "Cosmic", "Gravity", "Portal"]),
    ("beast", ["Beast", "Claw", "Fang", "Howl"]),
    ("summon", ["Summon", "Spirit", "Ghost"]),
]
SEC_RULES = [
    ("fire", ["Fire", "Flame", "Ember"]),
    ("frost", ["Ice", "Frost"]),
    ("thunder", ["Storm", "Lightning", "Thunder"]),
]
SERIES_ROOT = {
    "Beast": "beast", "Body": "fortify", "Perception": "psychic", "Mind": "psychic",
    "Space": "spacetime", "Time": "spacetime", "Life": "life", "Death": "death",
    "Fate": "fate", "Machine": "metal", "Concept": "myth", "Element": "nature",
}


def root_of_gene(gene):
    if not gene:
        return ""
    m = re.match(r"gene_ess_(.+)_\d+$", gene)
    return m.group(1) if m else gene


def rule_a(art, sec, series):
    for root, kws in ART_RULES:
        if any(k in art for k in kws):
            return root
    for root, kws in SEC_RULES:
        if any(k in sec for k in kws):
            return root
    return SERIES_ROOT.get(series, "nature")


def main():
    entries = ex.parse_entries()
    essence = ex.parse_essence()
    rows = []
    for eid, e in entries.items():
        num = int(eid.split("_")[1])
        d_gene = essence.get(num, "")
        d_root = root_of_gene(d_gene) or "nature"
        a_root = rule_a(e["art"], e["subArt"], e["series"])
        b_root = SERIES_ROOT.get(e["series"], "nature")
        rows.append({"id": eid, "name": e["name"], "series": e["series"],
                     "art": e["art"], "sec": e["subArt"],
                     "d": d_root, "a": a_root, "b": b_root})
    n = len(rows)
    da = sum(1 for r in rows if r["d"] == r["a"])
    db = sum(1 for r in rows if r["d"] == r["b"])
    ab = sum(1 for r in rows if r["a"] == r["b"])
    print(f"总数={n}")
    print(f"D(Design) 与 A(图元) 一致: {da}/{n} = {da/n:.1%}")
    print(f"D(Design) 与 B(系)   一致: {db}/{n} = {db/n:.1%}")
    print(f"A(图元) 与 B(系)     一致: {ab}/{n} = {ab/n:.1%}")

    # A 规则未命中（落到 nature/系兜底，未被图元关键词命中）的条目
    unm = [r for r in rows if not any(k in r["art"] for _, kws in ART_RULES for k in kws)]
    print(f"\nA 规则 art 关键词未命中: {len(unm)} 条")
    arts = sorted({r["art"] for r in unm})
    print(f"去重 art 词 {len(arts)} 个:")
    for w in arts:
        print("  -", w)

    # D 与 A 不一致清单（错位样本）
    diff = [r for r in rows if r["d"] != r["a"]]
    print(f"\nD 与 A 不一致 {len(diff)} 条（按系分组抽样前 40）:")
    for r in diff[:40]:
        print(f"  {r['id']} {r['name']} [{r['series']}] D={r['d']} A={r['a']} art={r['art']}")


if __name__ == "__main__":
    main()
