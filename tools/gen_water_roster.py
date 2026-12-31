#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
水系 120 条同源超能总盘名册（sprite_153..272，49 组；与火系 126 条同构的金字塔分布）。

分布（对齐火系 126 条品质分布，泉脉已占 A 组 6 条）：
  F18(18 组×1) / E17(8 组×2 + 1 组 1) / D16(5 组×3 + 1 组 1)
  C15(3 组×4 + 1 组 [2,3,4]) / B14(2 组×5 + 1 组 [3,4,5] + 1 组 1)
  A7(1 组×6 + 1 组 1) / S12(1 组×7 + 1 组 [3..7]) / SS11(1 组×8 + 1 组 [6,7,8])
  SSS10(1 组×9 + 1 组 1)
组内 tier 连续（1..N 或 2..N / 3..N），品质 = GradeOfTier(组内最高 tier)。

输出：verification/ability/water_spec/roster.json
用法：python3 tools/gen_water_roster.py
"""
import json
import os

REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(REPO, "verification", "ability", "water_spec", "roster.json")

# (chain_id, chain_zh, quality, tier_start, [(name_zh, name_en), ...])
GROUPS = [
    # ---------- F：18 组 × 1 条（tier 1） ----------
    ("water_dew", "露珠", "F", 1, [("露珠", "Dewdrop")]),
    ("water_moss", "苔痕", "F", 1, [("苔痕", "Moss Trace")]),
    ("water_eave", "檐滴", "F", 1, [("檐滴", "Eave Drip")]),
    ("water_puddle", "水洼", "F", 1, [("水洼", "Puddle")]),
    ("water_well", "井水", "F", 1, [("井水", "Well Water")]),
    ("water_bubble", "泡影", "F", 1, [("泡影", "Bubble Shade")]),
    ("water_drizzle", "雨丝", "F", 1, [("雨丝", "Drizzle")]),
    ("water_inkstone", "砚池", "F", 1, [("砚池", "Inkstone Pool")]),
    ("water_sweat", "汗珠", "F", 1, [("汗珠", "Sweat Bead")]),
    ("water_tear", "泪痕", "F", 1, [("泪痕", "Tear Stain")]),
    ("water_mud", "泥浆", "F", 1, [("泥浆", "Mud Slurry")]),
    ("water_mistveil", "雾纱", "F", 1, [("雾纱", "Mist Veil")]),
    ("water_wash", "洗尘", "F", 1, [("洗尘", "Dust Wash")]),
    ("water_kettle", "壶汽", "F", 1, [("壶汽", "Kettle Steam")]),
    ("water_tea", "茶沫", "F", 1, [("茶沫", "Tea Froth")]),
    ("water_pebble", "溪石", "F", 1, [("溪石", "Stream Stone")]),
    ("water_dampsmoke", "湿烟", "F", 1, [("湿烟", "Damp Smoke")]),
    ("water_ripple", "水纹", "F", 1, [("水纹", "Ripple Mark")]),
    # ---------- E：8 组 × 2 条（tier 1..2） + 1 组 1 条（tier 2） ----------
    ("water_brook", "浅溪", "E", 1, [("浅溪", "Shallow Brook"), ("绕石", "Eddy Stone")]),
    ("water_finerain", "细雨", "E", 1, [("细雨", "Fine Rain"), ("檐帘", "Eave Curtain")]),
    ("water_oldwell", "古井", "E", 1, [("古井", "Old Well"), ("辘轳", "Windlass")]),
    ("water_lotus", "荷塘", "E", 1, [("荷塘", "Lotus Pond"), ("浮萍", "Duckweed")]),
    ("water_mist", "岚雾", "E", 1, [("山岚", "Mountain Haze"), ("雾隐", "Mist Step")]),
    ("water_hillspring", "山泉", "E", 1, [("山泉", "Hill Spring"), ("石罅", "Rock Crevice")]),
    ("water_rinse", "濯洗", "E", 1, [("濯足", "Foot Rinse"), ("洗刃", "Blade Wash")]),
    ("water_soak", "浸渍", "E", 1, [("浸布", "Soaked Cloth"), ("泡甲", "Soaked Armor")]),
    ("water_splash", "溅浪", "E", 2, [("溅浪", "Splash")]),
    # ---------- D：5 组 × 3 条（tier 1..3） + 1 组 1 条（tier 3） ----------
    ("water_rapid", "激流", "D", 1, [("激流", "Rapid"), ("回旋", "Backswirl"), ("跌水", "Cascade")]),
    ("water_rainstorm", "骤雨", "D", 1, [("骤雨", "Cloudburst"), ("雨幕", "Rain Curtain"), ("檐瀑", "Eave Fall")]),
    ("water_drown", "溺", "D", 1, [("溺息", "Drowning Breath"), ("呛水", "Choke Water"), ("沉足", "Sinking Feet")]),
    ("water_mire", "泥沼", "D", 1, [("泥沼", "Mire"), ("陷足", "Sinking Step"), ("淤积", "Silt")]),
    ("water_fog", "雾障", "D", 1, [("雾障", "Fog Bank"), ("迷津", "Lost Ford"), ("水汽", "Vapor")]),
    ("water_leak", "漏雨", "D", 3, [("漏雨", "Leak Rain")]),
    # ---------- C：3 组 × 4 条（tier 1..4） + 1 组 3 条（tier 2..4） ----------
    ("water_river", "江河", "C", 1, [("江河", "Great River"), ("河湾", "River Bend"), ("回水", "Backwater"), ("渡口", "Ferry Crossing")]),
    ("water_fall", "飞瀑", "C", 1, [("飞瀑", "Plunge Fall"), ("水帘", "Water Curtain"), ("断崖瀑", "Cliff Fall"), ("瀑声", "Falls Roar")]),
    ("water_whirl", "涡流", "C", 1, [("涡流", "Swirl"), ("潜涡", "Underwhirl"), ("绞水", "Twisting Water"), ("涡轮", "Vortex Wheel")]),
    ("water_tide", "潮汐", "C", 2, [("潮信", "Tide Signal"), ("涨潮", "Rising Tide"), ("落潮", "Ebb")]),
    # ---------- B：2 组 × 5 条（tier 1..5） + 1 组 3 条（3..5） + 1 组 1 条（tier 5） ----------
    ("water_wave", "海浪", "B", 1, [("浪涌", "Swell"), ("浪峰", "Wave Crest"), ("拍岸", "Shore Break"), ("暗礁", "Reef Surge"), ("碎浪", "Breaking Wave")]),
    ("water_deluge", "覆舟", "B", 1, [("覆舟", "Capsized Boat"), ("倾盆", "Downpour"), ("水漫", "Rising Water"), ("没顶", "Overhead"), ("沉船", "Sunken Hull")]),
    ("water_flood", "洪", "B", 3, [("洪水", "Flood"), ("决堤", "Levee Break"), ("洪峰", "Flood Crest")]),
    ("water_whirleye", "涡眼", "B", 5, [("涡眼", "Whirl Eye")]),
    # ---------- A：1 组 × 6 条（tier 1..6） + 1 组 1 条（tier 6） ----------
    ("water_abyss", "渊潮", "A", 1, [("渊口", "Abyss Mouth"), ("渊流", "Abyss Current"), ("渊压", "Abyss Pressure"), ("渊涡", "Abyss Whirl"), ("渊潮", "Abyss Tide"), ("渊海", "Abyss Sea")]),
    ("water_homeflow", "归流", "A", 6, [("归流", "Homeflow")]),
    # ---------- S：1 组 × 7 条（1..7） + 1 组 5 条（3..7） ----------
    ("water_tsunami", "海啸", "S", 1, [("狂澜", "Raging Billow"), ("怒潮", "Angry Tide"), ("啸浪", "Howling Wave"), ("海啸", "Tsunami"), ("倒海", "Sea Inversion"), ("吞天", "Sky Swallow"), ("倾海", "Sea Overturn")]),
    ("water_galaxy", "天河", "S", 3, [("星瀑", "Starfall Cascade"), ("云河", "Cloud River"), ("银汉", "Silver Stream"), ("星潮", "Star Tide"), ("天流", "Celestial Flow")]),
    # ---------- SS：1 组 × 8 条（1..8） + 1 组 3 条（6,7,8） ----------
    ("water_skyabyss", "天渊", "SS", 1, [("天渊", "Sky Abyss"), ("渊门", "Abyss Gate"), ("天潮", "Sky Tide"), ("海立", "Standing Sea"), ("渊怒", "Abyss Wrath"), ("覆海", "Sea Cover"), ("天瀑", "Sky Fall"), ("渊爆", "Abyss Burst")]),
    ("water_styx", "冥河", "SS", 6, [("冥河", "Styx"), ("忘川", "Forgetting River"), ("黄泉", "Underworld Spring")]),
    # ---------- SSS：1 组 × 9 条（1..9） + 1 组 1 条（tier 9） ----------
    ("water_primordial", "太一", "SSS", 1, [("原水", "Primordial Water"), ("万川", "Myriad Streams"), ("归海", "Sea Return"), ("造化水", "Creative Water"), ("先天水", "Innate Water"), ("万象流", "All-Form Flow"), ("水祖", "Water Ancestor"), ("源海", "Sea of Origin"), ("太一", "Taiyi")]),
    ("water_endless", "无尽海", "SSS", 9, [("无尽海", "Endless Sea")]),
]

QUALITY_ORDER = {"F": 1, "E": 2, "D": 3, "C": 4, "B": 5, "A": 6, "S": 7, "SS": 8, "SSS": 9}


def build():
    entries = []
    n = 152
    for chain_id, chain_zh, quality, start, members in GROUPS:
        assert all(ord(ch) < 128 or ch for ch in chain_zh)
        for i, (zh, en) in enumerate(members):
            n += 1
            entries.append({
                "id": "sprite_%03d" % n,
                "name": zh,
                "nameEn": en,
                "quality": quality,
                "tier": start + i,
                "chain": chain_id,
                "chainZh": chain_zh,
                "indexInChain": i,
                "chainSize": len(members),
            })
    # 校验：120 条、49 组、品质分布正确、tier 连续
    assert n == 272, n
    assert len(GROUPS) == 49
    from collections import Counter
    q = Counter(e["quality"] for e in entries)
    want = {"F": 18, "E": 17, "D": 16, "C": 15, "B": 14, "A": 7, "S": 12, "SS": 11, "SSS": 10}
    assert dict(q) == want, (dict(q), want)
    # 品质 = GradeOfTier(组内最高 tier)
    for chain_id, chain_zh, quality, start, members in GROUPS:
        assert QUALITY_ORDER[quality] == start + len(members) - 1, (chain_id, quality, start, len(members))
    # 名称全局唯一
    names = [e["name"] for e in entries] + [e["nameEn"] for e in entries]
    assert len(set(names)) == len(names), [x for x in set(names) if names.count(x) > 1]
    return entries


def main():
    entries = build()
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    doc = {
        "_note": "水系 120 条同源超能总盘名册（sprite_153..272，49 组），由 tools/gen_water_roster.py 生成。",
        "qualityOrder": ["F", "E", "D", "C", "B", "A", "S", "SS", "SSS"],
        "entries": entries,
    }
    with open(OUT, "w", encoding="utf-8") as f:
        json.dump(doc, f, ensure_ascii=False, indent=1)
        f.write("\n")
    print("wrote", OUT, len(entries), "entries,", len(GROUPS), "groups")


if __name__ == "__main__":
    main()