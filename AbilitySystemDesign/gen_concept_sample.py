#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
#556 元素系概念归并样板（路径 A：逐条人工归属，供口径验收，不回写实码）。

归属口径（已拍板）：
- 依据优先级：招式名/机制本意 > 效果类型 > 图元辅助（图元仅视觉，不单独定概念）。
- 跨界：效果类型优先，跨界成分写进奥义描述（既有文案不改）。
- 置信度：H=高置信；Q=存疑边界条，样板验收时逐条核对。
"""
import csv, os, re, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CODE = os.path.join(ROOT, "Code", "Realm", "AbilityCodex")

CONCEPT = {
    "fire": "火焰操控", "water": "水流操控", "wind": "风息操控", "thunder": "雷霆导引",
    "frost": "冰霜凝造", "earth": "岩土操控", "wood": "草木催长", "light": "圣光引导",
    "shadow": "暗影潜行", "metal": "金属御使", "nature": "自然亲和", "psychic": "精神感应",
    "spacetime": "时空干预", "blood": "血源维系", "death": "死亡执掌", "life": "生命调控",
    "fortify": "体魄强化", "beast": "兽化变身", "fate": "命运牵引", "celestial": "星象感知",
    "myth": "神话威压", "summon": "召唤眷属",
}

# id -> (conceptKey, 置信度, 备注)
# 备注记录跨界/存疑理由；Q 条待样板验收核对。
MANUAL = {
    "sprite_001": ("fire", "H", ""),
    "sprite_002": ("water", "H", ""),
    "sprite_003": ("thunder", "H", ""),
    "sprite_004": ("frost", "H", ""),
    "sprite_005": ("water", "Q", "媒介为水面；映过去属感知/幻，跨界未单列概念"),
    "sprite_006": ("death", "Q", "生锈腐朽崩裂=朽败；图元岩土，跨界 earth"),
    "sprite_007": ("metal", "H", ""),
    "sprite_008": ("fire", "H", "掌心熔化金属，火热熔温"),
    "sprite_009": ("wind", "H", ""),
    "sprite_010": ("earth", "H", ""),
    "sprite_011": ("water", "Q", "液体沸腾；状态 burning 偏火，跨界 fire"),
    "sprite_012": ("earth", "H", ""),
    "sprite_013": ("fire", "H", "灼热熔流，跨界 earth"),
    "sprite_014": ("frost", "H", ""),
    "sprite_015": ("death", "H", "毒雾朽败（22 表无 poison，归 death）"),
    "sprite_016": ("earth", "Q", "盐/矿物结晶脆化；偏 metal 待核"),
    "sprite_017": ("frost", "H", ""),
    "sprite_018": ("fire", "H", "硫焰，毒跨界"),
    "sprite_019": ("psychic", "Q", "能量抽取/空间两点；疑 spacetime 待核"),
    "sprite_020": ("earth", "Q", "无声震冲击；疑 nature 待核"),
    "sprite_021": ("blood", "H", "血液沸腾，跨界 fire"),
    "sprite_022": ("shadow", "H", "隐匿为要，媒介风/水"),
    "sprite_023": ("frost", "H", "冻伤蔓延，跨界 blood"),
    "sprite_024": ("wind", "H", ""),
    "sprite_025": ("water", "H", ""),
    "sprite_026": ("fire", "H", ""),
    "sprite_027": ("thunder", "H", ""),
    "sprite_028": ("wind", "H", "高温干风，跨界 fire"),
    "sprite_029": ("frost", "H", ""),
    "sprite_030": ("fire", "H", ""),
    "sprite_031": ("frost", "H", ""),
    "sprite_032": ("thunder", "H", ""),
    "sprite_033": ("death", "Q", "崩解归尘=朽败；图元岩土，跨界 earth"),
}

EFFECT = {"Damage": "伤害", "Dot": "持续伤害", "Heal": "治疗", "Shield": "护盾", "Buff": "增益",
          "Debuff": "减益", "Control": "控制", "Summon": "召唤", "Move": "位移",
          "Terrain": "地形", "Utility": "功能"}
PAT = {"Burst": "爆发", "Wave": "波动", "Chain": "连锁", "Field": "场域", "Attach": "附着",
       "Buff": "增益", "Projectile": "投射", "Slash": "斩击", "Beam": "光束", "Summon": "召唤"}


def split_args(s):
    args, cur, depth, in_str, esc = [], [], 0, False, False
    for ch in s:
        if in_str:
            cur.append(ch)
            if esc: esc = False
            elif ch == "\\": esc = True
            elif ch == '"': in_str = False
            continue
        if ch == '"': in_str = True; cur.append(ch)
        elif ch in "([": depth += 1; cur.append(ch)
        elif ch in ")]": depth -= 1; cur.append(ch)
        elif ch == "," and depth == 0: args.append("".join(cur).strip()); cur = []
        else: cur.append(ch)
    if cur: args.append("".join(cur).strip())
    return args


def extract(text, ctor):
    out, key, i = [], ctor + "(", 0
    while True:
        i = text.find(key, i)
        if i < 0: break
        start, depth, in_str, esc, j = i + len(key), 1, False, False, i + len(key)
        while j < len(text) and depth > 0:
            ch = text[j]
            if in_str:
                if esc: esc = False
                elif ch == "\\": esc = True
                elif ch == '"': in_str = False
            else:
                if ch == "(": depth += 1
                elif ch == ")": depth -= 1
            j += 1
        out.append(text[start:j-1]); i = j
    return out


def pstr(t):
    t = t.strip()
    return t[1:-1].replace('\\"', '"').replace("\\\\", "\\") if len(t) >= 2 and t[0] == '"' and t[-1] == '"' else t


def pnum(t):
    m = re.match(r"(-?[\d.]+)f?", t.strip())
    return m.group(1) if m else t.strip()


def main():
    path = os.path.join(CODE, "AbilityCodexData.Element.cs")
    text = open(path, encoding="utf-8").read()
    rows = []
    for body in extract(text, "new AbilityCodexEntry"):
        a = split_args(body)
        if len(a) < 23: continue
        eid = pstr(a[0])
        key, conf, note = MANUAL.get(eid, ("nature", "Q", "未映射"))
        rows.append({
            "概念": CONCEPT[key], "概念Key": key, "置信度": conf,
            "奥义名": pstr(a[1]), "奥义英文": pstr(a[2]),
            "阶位": pnum(a[4]),
            "效果类型": EFFECT.get(a[7].split(".")[-1].strip(), a[7]),
            "形态": PAT.get(a[8].split(".")[-1].strip(), a[8]),
            "状态": pstr(a[15]), "状态时长": pnum(a[16]),
            "主图元": pstr(a[9]), "副图元": pstr(a[10]),
            "机制": pstr(a[18]), "备注": note,
        })
    order = list(CONCEPT)
    rows.sort(key=lambda r: (order.index(r["概念Key"]) if r["概念Key"] in order else 99, r["奥义名"]))
    out = os.path.abspath(os.path.join(ROOT, "..", "..", "元素系概念归并样板.csv"))
    with open(out, "w", newline="", encoding="utf-8-sig") as f:
        w = csv.DictWriter(f, fieldnames=list(rows[0].keys()))
        w.writeheader(); w.writerows(rows)
    agg, q = {}, [r["奥义名"] for r in rows if r["置信度"] == "Q"]
    for r in rows: agg[r["概念"]] = agg.get(r["概念"], 0) + 1
    print(f"解析 {len(rows)} 条 → {out}", file=sys.stderr)
    for k, v in sorted(agg.items(), key=lambda x: -x[1]): print(f"  {k}: {v}", file=sys.stderr)
    print(f"存疑(Q) {len(q)} 条: {', '.join(q)}", file=sys.stderr)


if __name__ == "__main__":
    main()
