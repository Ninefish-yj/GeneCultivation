#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
从实码 .cs 解析 396 条图鉴超能，导出超能表 CSV。

数据源（以实码为准）：
- Code/Realm/AbilityCodex/AbilityCodexData.<Series>.cs   条目 Entry（23 参数）
- Code/Realm/AbilityCodex/AbilityCodexSkillData.<Series>.cs 三段升华/被动/连招/解读
- Code/Realm/AbilityCodex/AbilityCodexGenes.Design.cs    本源基因 Essence[编号]

枚举中文口径与既有超能表一致；招式形态 Field 译「场域」，与领域展开(Domain)区分。
"""
import csv
import json
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CODE = os.path.join(ROOT, "Code", "Realm", "AbilityCodex")
ENTRY_GLOB = "AbilityCodexData."
SKILL_GLOB = "AbilityCodexSkillData."

SERIES_ZH = {
    "Element": "元素系", "Beast": "兽化系", "Body": "肉身系", "Perception": "感知系",
    "Mind": "心智系", "Space": "空间系", "Time": "时间系", "Life": "生命系",
    "Death": "死亡系", "Fate": "命运系", "Machine": "机械系", "Concept": "概念系",
}
COST_ZH = {
    "None": "无", "Health": "生命", "Blood": "血液", "BodyHeat": "体温",
    "Lifespan": "寿元", "Memory": "记忆", "Emotion": "情绪", "Sense": "感官",
    "Environment": "环境", "Fate": "命数", "Soul": "魂魄", "Sanity": "神智",
    "Time": "时间", "Freedom": "自由", "Identity": "自我",
}
EFFECT_ZH = {
    "Damage": "伤害", "Dot": "持续伤害", "Heal": "治疗", "Shield": "护盾", "Buff": "增益",
    "Debuff": "减益", "Control": "控制", "Summon": "召唤", "Move": "位移",
    "Terrain": "地形", "Utility": "功能",
}
# 招式形态：Field 为地面持续场域形状，译「场域」；勿与领域展开(Domain)混淆。
PATTERN_ZH = {
    "Burst": "爆发", "Wave": "波动", "Chain": "连锁", "Field": "场域", "Attach": "附着",
    "Buff": "增益", "Projectile": "投射", "Slash": "斩击", "Beam": "光束", "Summon": "召唤",
}


def split_args(s):
    """按顶层逗号分割参数；尊重双引号字符串与括号配平。"""
    args, cur, depth, in_str, esc = [], [], 0, False, False
    for ch in s:
        if in_str:
            cur.append(ch)
            if esc:
                esc = False
            elif ch == "\\":
                esc = True
            elif ch == '"':
                in_str = False
            continue
        if ch == '"':
            in_str = True
            cur.append(ch)
        elif ch in "([":
            depth += 1
            cur.append(ch)
        elif ch in ")]":
            depth -= 1
            cur.append(ch)
        elif ch == "," and depth == 0:
            args.append("".join(cur).strip())
            cur = []
        else:
            cur.append(ch)
    if cur:
        args.append("".join(cur).strip())
    return args


def extract_calls(text, ctor):
    """提取每个 `ctor(...)` 配平括号内的实参串。"""
    out = []
    key = ctor + "("
    i = 0
    while True:
        i = text.find(key, i)
        if i < 0:
            break
        start = i + len(key)
        depth, in_str, esc = 1, False, False
        j = start
        while j < len(text) and depth > 0:
            ch = text[j]
            if in_str:
                if esc:
                    esc = False
                elif ch == "\\":
                    esc = True
                elif ch == '"':
                    in_str = False
            else:
                if ch == '"':
                    in_str = True
                elif ch == "(":
                    depth += 1
                elif ch == ")":
                    depth -= 1
            j += 1
        out.append(text[start:j - 1])
        i = j
    return out


def parse_str(tok):
    tok = tok.strip()
    if len(tok) >= 2 and tok[0] == '"' and tok[-1] == '"':
        inner = tok[1:-1]
        inner = inner.replace('\\"', '"').replace("\\\\", "\\")
        return inner
    return tok


def parse_num(tok):
    tok = tok.strip()
    m = re.match(r"(-?[\d.]+)f?", tok)
    return m.group(1) if m else tok


def list_cs(folder, prefix):
    for fn in sorted(os.listdir(folder)):
        if fn.startswith(prefix) and fn.endswith(".cs"):
            yield os.path.join(folder, fn)


def parse_entries():
    entries = {}
    for path in list_cs(CODE, ENTRY_GLOB):
        text = open(path, encoding="utf-8").read()
        for body in extract_calls(text, "new AbilityCodexEntry"):
            a = split_args(body)
            if len(a) < 23:
                continue
            eid = parse_str(a[0])
            entries[eid] = {
                "id": eid, "name": parse_str(a[1]), "nameEn": parse_str(a[2]),
                "series": a[3].split(".")[-1].strip(), "tier": parse_num(a[4]),
                "costKind": a[5].split(".")[-1].strip(), "costValue": parse_num(a[6]),
                "effect": a[7].split(".")[-1].strip(), "pattern": a[8].split(".")[-1].strip(),
                "art": parse_str(a[9]), "subArt": parse_str(a[10]), "rgb": a[11].strip(),
                "power": parse_num(a[12]), "radius": parse_num(a[13]), "duration": parse_num(a[14]),
                "status": parse_str(a[15]), "statusDur": parse_num(a[16]), "tuned": a[17].strip(),
                "mechanism": parse_str(a[18]), "scene": parse_str(a[19]),
                "cost": parse_str(a[20]), "counter": parse_str(a[21]), "note": parse_str(a[22]),
                "conceptKey": parse_str(a[23]) if len(a) > 23 else "",
            }
    return entries


def parse_stages(body):
    """从 SkillSet 实参串里抽出三个 Stage 的实参列表。"""
    calls = extract_calls(body, "new CodexSkillStage")
    stages = []
    for c in calls:
        a = split_args(c)
        stages.append({
            "order": parse_num(a[0]), "name": parse_str(a[1]), "desc": parse_str(a[2]),
            "realmGate": parse_str(a[6]), "yearsGate": parse_str(a[7]),
        })
    return stages


def parse_skills():
    skills = {}
    for path in list_cs(CODE, SKILL_GLOB):
        text = open(path, encoding="utf-8").read()
        for body in extract_calls(text, "new CodexSkillSet"):
            a = split_args(body)
            if len(a) < 12:
                continue
            eid = parse_str(a[0])
            stages = parse_stages(body)
            # 尾随参数（s1/s2/s3 占 a4/a5/a6）：
            # passive, passiveDesc, trigger, combo, comboDesc, mechDesc = a7..a12
            skills[eid] = {
                "stages": stages,
                "passive": parse_str(a[7]), "passiveDesc": parse_str(a[8]),
                "trigger": parse_str(a[9]), "combo": parse_str(a[10]),
                "comboDesc": parse_str(a[11]) if len(a) > 11 else "",
                "mechDesc": parse_str(a[12]) if len(a) > 12 else "",
            }
    return skills


def parse_essence():
    """编号 n → Essence[n]；返回 {num: ess_gene}。"""
    path = os.path.join(CODE, "AbilityCodexGenes.Design.cs")
    text = open(path, encoding="utf-8").read()
    m = re.search(r"Essence\s*=\s*\{(.*?)\};", text, re.S)
    ess = {}
    if not m:
        return ess
    toks = split_args(m.group(1))
    for idx, tok in enumerate(toks):
        tok = tok.strip()
        if not tok or tok == "null":
            continue
        ess[idx] = parse_str(tok)
    return ess


ELEMENT_ZH = {
    "fire": "火", "water": "水", "thunder": "雷", "frost": "冰", "wind": "风",
    "earth": "土", "light": "光", "wood": "木", "nature": "然", "spacetime": "空",
    "blood": "血", "beast": "兽", "psychic": "精", "summon": "召", "metal": "金",
    "shadow": "暗", "life": "生", "fortify": "强", "fate": "命", "celestial": "星",
    "myth": "神", "death": "死",
}

# 22 超能概念（能力概念名），与 Code/Realm/AbilityCodex/AbilityCodexConcepts.cs 对齐。
CONCEPT = {
    "fire": ("火焰操控", "Fire Manipulation"),
    "water": ("水流操控", "Water Manipulation"),
    "wind": ("风息操控", "Wind Manipulation"),
    "thunder": ("雷霆导引", "Lightning Guidance"),
    "frost": ("冰霜凝造", "Frostcraft"),
    "earth": ("岩土操控", "Earth Manipulation"),
    "wood": ("草木催长", "Verdant Growth"),
    "shadow": ("暗影潜行", "Shadow Weaving"),
    "metal": ("金属御使", "Metal Mastery"),
    "nature": ("自然亲和", "Nature Attunement"),
    "psychic": ("心灵操控", "Psychic Manipulation"),
    "insight": ("感知洞察", "Perception Insight"),
    "spacetime": ("时序干预", "Temporal Intervention"),
    "warp": ("空间挪移", "Spatial Shift"),
    "concept": ("概念操控", "Concept Weaving"),
    "blood": ("血源维系", "Blood Binding"),
    "death": ("死亡执掌", "Death Dominion"),
    "life": ("生命调控", "Life Regulation"),
    "fortify": ("体魄强化", "Physical Hardening"),
    "beast": ("兽化变身", "Bestial Transformation"),
    "fate": ("命运牵引", "Fate Weaving"),
    "summon": ("召唤眷属", "Summoning"),
}
# 与 AbilityCodexConcepts.SeriesFallback 一致。
SERIES_FALLBACK = {
    "Beast": "beast", "Body": "fortify", "Perception": "insight", "Mind": "psychic",
    "Space": "warp", "Time": "spacetime", "Life": "life", "Death": "death",
    "Fate": "fate", "Machine": "metal", "Concept": "concept", "Element": "nature",
}


def resolve_concept(concept_key, series):
    """优先显式 ConceptKey，空值按系列兜底；与 C# 侧 Resolve 口径一致。"""
    if concept_key and concept_key in CONCEPT:
        return concept_key
    return SERIES_FALLBACK.get(series, "nature")


def essence_symbol(gene):
    if not gene:
        return ""
    m = re.match(r"gene_ess_(.+)_\d+$", gene)
    return m.group(1) if m else gene


def main():
    entries = parse_entries()
    skills = parse_skills()
    essence = parse_essence()
    print(f"解析 Entry={len(entries)}  SkillSet={len(skills)}  Essence={len(essence)}", file=sys.stderr)

    # 对账：缺 SkillSet / 缺 essence 的编号
    missing_skill = [k for k in entries if k not in skills]
    print(f"缺 SkillSet: {len(missing_skill)}", file=sys.stderr)

    rows = []
    for eid in sorted(entries, key=lambda x: int(x.split("_")[1])):
        e = entries[eid]
        sk = skills.get(eid, {})
        stages = sk.get("stages", [])
        s1 = stages[0] if len(stages) > 0 else {}
        s2 = stages[1] if len(stages) > 1 else {}
        s3 = stages[2] if len(stages) > 2 else {}
        num = int(eid.split("_")[1])
        gene = essence.get(num, "")
        ck = resolve_concept(e.get("conceptKey", ""), e["series"])
        c_zh, c_en = CONCEPT.get(ck, (ck, ck))
        rows.append({
            "概念": c_zh,
            "概念英文": c_en,
            "概念Key": ck,
            "系列": SERIES_ZH.get(e["series"], e["series"]),
            "系列码": e["series"],
            "ID": eid,
            "中文名": e["name"],
            "英文名": e["nameEn"],
            "阶位": e["tier"],
            "本源": essence_symbol(gene),
            "本源基因": gene,
            "本源元素": ELEMENT_ZH.get(essence_symbol(gene), essence_symbol(gene)),
            "消耗类型": f"{COST_ZH.get(e['costKind'], e['costKind'])}（{e['costKind']}）",
            "消耗值": e["costValue"],
            "效果类型": f"{EFFECT_ZH.get(e['effect'], e['effect'])}（{e['effect']}）",
            "特效形态": f"{PATTERN_ZH.get(e['pattern'], e['pattern'])}（{e['pattern']}）",
            "主图元": e["art"], "副图元": e["subArt"], "颜色": e["rgb"],
            "威力": e["power"], "半径": e["radius"], "时长": e["duration"],
            "状态ID": e["status"], "状态时长": e["statusDur"], "已调校": e["tuned"],
            "机制": e["mechanism"], "场景": e["scene"], "代价": e["cost"],
            "弱点": e["counter"], "箴言": e["note"],
            "一段名": s1.get("name", ""), "一段描述": s1.get("desc", ""),
            "二段名": s2.get("name", ""), "二段描述": s2.get("desc", ""),
            "三段名": s3.get("name", ""), "三段描述": s3.get("desc", ""),
            "被动名": sk.get("passive", ""), "被动描述": sk.get("passiveDesc", ""),
            "触发": sk.get("trigger", ""), "连招对象": sk.get("combo", ""),
            "连招描述": sk.get("comboDesc", ""), "机制解读": sk.get("mechDesc", ""),
        })

    out = os.path.join(ROOT, "..", "..", "超能表_v1.3.3.csv")
    out = os.path.abspath(out)
    fields = list(rows[0].keys())
    with open(out, "w", newline="", encoding="utf-8-sig") as f:
        w = csv.DictWriter(f, fieldnames=fields)
        w.writeheader()
        w.writerows(rows)
    print(f"写出 {len(rows)} 行 → {out}", file=sys.stderr)


if __name__ == "__main__":
    main()
