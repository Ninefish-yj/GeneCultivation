#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
生成超能铭文对照表：中文史诗铭文 -> 古英语有据实词短语 -> Futhorc 卢恩串。
- 古英语只引用 oe_lexicon.json 词库锚点；词库外不造词。
- level=phrase：有据实词保守短语；level=none：古英语无可靠对应，古语/卢恩留空。
- 卢恩串由 oe_to_rune 自动转写，不手填。
输出：inscription_table.json（机器可读）、inscription_table.md（可读对照）。
"""
import csv
import json
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
DATA_DIR = os.path.join(ROOT, "data")
sys.path.insert(0, os.path.join(ROOT, "preview", "fonts"))
from oe_to_rune import translate  # noqa: E402

LEX_PATH = os.path.join(HERE, "oe_lexicon.json")
OVR_PATH = os.path.join(HERE, "inscription_overrides.json")
CURATED_DIR = os.path.join(HERE, "curated")
JSON_OUT = os.path.join(HERE, "inscription_table.json")
MD_OUT = os.path.join(HERE, "inscription_table.md")

# 列索引（见 data 表头）
C_NUM, C_NAME, C_EN, C_MECH, C_SCENE, C_COST, C_COUNTER, C_NOTE = range(8)

# 自动匹配规则：(英文/中文关键词小写子串, 词库锚点 keys)。按顺序首条命中生效。
# 仅用于高置信自然/动物/躯体/战斗/死亡意象；抽象概念不设规则，落 none。
RULES = [
    # 连写复合词前缀（长词根，子串匹配不误伤）
    ("firestorm", ["fire"], "sub"), ("frostbite", ["frost"], "sub"),
    ("earthsplit", ["earth"], "sub"), ("nightmare", ["night"], "sub"),
    ("healing", ["heal"], "sub"), ("undead", ["death"], "sub"),
    ("underworld", ["hell"], "sub"), ("lifespan", ["life"], "sub"),
    # 火 / 雷 / 天象
    ("ember", ["fire"]), ("fire", ["fire"]), ("flame", ["fire"]), ("furnace", ["fire"]),
    ("brimstone", ["fire"]), ("ignite", ["fire"]), ("burn", ["fire"]), ("lava", ["fire"]),
    ("thunder", ["thunder"]), ("lightning", ["thunder"]),
    ("tribulation", ["thunder"]),
    # 水 / 海 / 潮
    ("water", ["water"]), ("tide", ["water"]), ("wave", ["water"]), ("siphon", ["water"]),
    ("muddy", ["water"]), ("mud", ["water"]), ("mist", ["water"]), ("fog", ["water"]),
    ("sea", ["sea"]), ("ocean", ["sea"]), ("brim", ["sea_poet"]), ("lake", ["lake"]),
    ("pool", ["lake"]),
    # 冰 / 霜 / 雪 / 露 / 雹 / 冬 / 夜 / 雨
    ("ice", ["ice"]), ("icicle", ["ice"]), ("frost", ["frost"]), ("chill", ["cold"]),
    ("cold", ["cold"]), ("dew", ["dew"]), ("snow", ["snow"]), ("hail", ["hail"]),
    ("winter", ["winter"]), ("night", ["night"]), ("rain", ["rain"]),
    # 风 / 空
    ("wind", ["wind"]), ("gale", ["wind"]), ("air", ["air"]), ("corridor", ["air"]),
    # 地 / 石 / 山 / 土
    ("earth", ["earth"]), ("ground", ["ground"]), ("land", ["earth"]), ("soil", ["earth"]),
    ("stone", ["stone"]), ("rock", ["stone"]), ("sand", ["earth"]), ("leyline", ["earth"]),
    ("quake", ["hill"]), ("lava", ["stone"]), ("hill", ["hill"]), ("mountain", ["hill"]),
    # 天体 / 天
    ("sun", ["sun"]), ("moon", ["moon"]), ("star", ["star"]), ("cloud", ["cloud"]),
    ("sky", ["heaven"]), ("heaven", ["heaven"]), ("world tree", ["tree", "world"]),
    # 血 / 毒 / 骨 / 肉 / 躯体
    ("blood", ["blood"]), ("sanguine", ["blood"]), ("venom", ["venom"]), ("poison", ["venom"]),
    ("miasma", ["venom"]), ("bone", ["bone"]), ("flesh", ["flesh"]), ("body", ["body"]),
    ("corpse", ["body2"]), ("foot", ["foot"]), ("step", ["foot"]),
    ("hand", ["hand2"]), ("tooth", ["tooth"]), ("teeth", ["tooth"]), ("chest", ["chest"]),
    ("heart", ["heart"]), ("skin", ["skin"]), ("hide", ["skin"]),
    ("eye", ["eye"]), ("sight", ["eye"]), ("view", ["eye"]), ("look", ["eye"]),
    ("ear", ["ear"]), ("hear", ["ear"]), ("hearing", ["ear"]), ("listen", ["ear"]), ("sound", ["ear"]),
    ("nose", ["nose"]), ("scent", ["nose"]), ("smell", ["nose"]),
    ("tongue", ["tongue"]), ("mouth", ["mouth"]),
    # 动物（仅古英语有原生词者）
    ("eagle", ["eagle"]), ("wolf", ["wolf"]), ("hound", ["hound"]), ("dog", ["hound"]),
    ("stag", ["stag"]), ("deer", ["stag"]), ("boar", ["boar"]), ("pig", ["boar"]),
    ("fox", ["fox"]), ("horse", ["horse"]), ("steed", ["horse"]), ("whale", ["whale"]),
    ("fish", ["fish"]), ("bird", ["bird"]), ("fowl", ["bird"]), ("sheep", ["sheep"]),
    ("goat", ["goat"]), ("snake", ["serpent"]), ("serpent", ["serpent"]), ("wyrm", ["serpent"]),
    ("raven", ["raven"]), ("owl", ["owl"]), ("cat", ["cat"]), ("bee", ["bee"]),
    ("蜂", ["bee"], "sub"), ("猫", ["cat"], "sub"),
    # 兵器 / 战斗 / 勇力 / 胜
    ("sword", ["sword"]), ("blade", ["sword"]), ("edge", ["sword"]), ("spear", ["spear"]),
    ("rod", ["spear"]), ("arrow", ["arrow"]), ("shield", ["shield"]), ("aegis", ["shield"]),
    ("war", ["war"]), ("battle", ["battle"]), ("might", ["might"]),
    ("strength", ["might"]), ("rage", ["anger"]), ("victory", ["victory"]), ("triumph", ["victory"]),
    # 神 / 圣 / 荣耀 / 魂灵 / 梦 / 惧 / 死亡 / 生命
    ("god", ["god"]), ("lord", ["lord"]), ("divine", ["god"]), ("holy", ["holy"]),
    ("angel", ["angel"]), ("giant", ["giant"]), ("glory", ["glory"]), ("soul", ["soul"]),
    ("spirit", ["spirit"]), ("ghost", ["spirit"]), ("dream", ["dream"]), ("dread", ["fear"]),
    ("terror", ["fear"]), ("death", ["death"]), ("dead", ["death"]), ("doom", ["death"]),
    ("mortal", ["death"]), ("reaper", ["death"]), ("hell", ["hell"]), ("underworld", ["hell"]),
    ("life", ["life"]), ("vital", ["life"]), ("heal", ["heal"]), ("mend", ["heal"]),
    # 自然植物 / 铁 / 影 / 命 / 誓
    ("tree", ["tree"]), ("wood", ["wood"]), ("vine", ["plant"]), ("herb", ["plant"]),
    ("seed", ["plant"]), ("flower", ["plant"]), ("forest", ["wood"]), ("iron", ["iron"]),
    ("steel", ["iron"]), ("metal", ["iron"]), ("shadow", ["shadow"]), ("fate", ["fate"]),
    ("feather", ["feather"]), ("thorn", ["thorn"]), ("brass", ["brass"]), ("bronze", ["brass"]),
    ("copper", ["copper"]), ("breath", ["breath"]), ("steam", ["steam"]),
    ("king", ["king"]), ("beast", ["wildbeast"]), ("army", ["army"]), ("rope", ["rope"]),
    ("ring", ["ring"]), ("pyre", ["pyre"]), ("love", ["love"]), ("wonder", ["wonder"]),
    ("slaughter", ["slaughter"]), ("growth", ["grow"]), ("flourish", ["grow"]),
    ("verdant", ["plant"]), ("contract", ["oath"]), ("wisp", ["fire"]),
    ("destiny", ["fate"]), ("karma", ["fate"]), ("oath", ["oath"]), ("vow", ["oath"]),
    ("pact", ["oath"]), ("seal", ["oath"]), ("true", ["true"]), ("joy", ["joy"]),
    ("sorrow", ["sorrow"]), ("anger", ["anger"]), ("wrath", ["anger"]), ("gift", ["gift"]),
    ("treasure", ["treasure"]), ("hoard", ["treasure"]), ("old", ["old"]), ("age", ["old"]),
    ("door", ["door"]), ("gate", ["door"]), ("portal", ["door"]), ("wall", ["hall"]),
    ("secret", ["secret"]), ("rune", ["rune_secret"]),
    # 英文连写复合词前缀（长词根，子串匹配）
    ("featherweight", ["feather"], "sub"), ("vines", ["plant"], "sub"),
    ("truth", ["true"], "sub"), ("wound", ["wound"], "sub"), ("bleed", ["blood"], "sub"),
    ("heartstring", ["heart"], "sub"), ("afterglow", ["light"], "sub"),
    ("missile", ["arrow"], "sub"), ("bolt", ["arrow"], "sub"),
    ("regener", ["heal"], "sub"), ("rejuven", ["grow"], "sub"), ("revive", ["life"], "sub"),
    ("requiem", ["soul"]), ("wraith", ["spirit"]), ("prophecy", ["speech"]),
    ("duel", ["battle"]), ("foundry", ["fire"]), ("purify", ["heal"]),
    ("misfortune", ["fate"]), ("auspice", ["protect"]), ("wager", ["price"]),
    ("exchange", ["gift"]), ("chain", ["rope"]), ("repair", ["heal"]),
    ("clockwork", ["iron"]), ("scapegoat", ["warrior"]), ("retribution", ["war"]),
    ("spore", ["plant"], "sub"), ("mycel", ["plant"], "sub"),
    ("wither", ["plant"], "sub"), ("bloom", ["plant"], "sub"), ("corrupt", ["venom"], "sub"),
    ("touch", ["skin"]), ("intimidation", ["fear"]), ("pain", ["wound"]),
    ("year", ["time"]), ("immortal", ["life"]), ("predestin", ["fate"], "sub"),
    ("decay", ["plant"], "sub"),
    # 中文侧面意象兜底（双字词，仅名称+机制+场景；抽象概念不入，"代价/点评"列不扫）
    ("血液", ["blood"]), ("鲜血", ["blood"]), ("白骨", ["bone"]), ("骨骼", ["bone"]),
    ("血肉", ["flesh"]), ("肌肤", ["flesh"]), ("皮肤", ["skin"]), ("蜕皮", ["skin"]),
    ("手臂", ["hand2"]), ("手掌", ["hand2"]), ("心脏", ["heart"]), ("心弦", ["heart"]),
    ("影子", ["shadow"]), ("暗影", ["shadow"]), ("梦境", ["dream"]), ("噩梦", ["dream"]),
    ("大海", ["sea"]), ("海潮", ["sea"]), ("山峦", ["hill"]), ("山岩", ["hill"]),
    ("岩石", ["stone"]), ("巨石", ["stone"]), ("钢铁", ["iron"]), ("铁器", ["iron"]),
    ("火焰", ["fire"]), ("烈火", ["fire"]), ("寒冰", ["ice"]), ("冰霜", ["ice"]),
    ("毒液", ["venom"]), ("剧毒", ["venom"]), ("死亡", ["death"]), ("死者", ["death"]),
    ("亡魂", ["soul"]), ("灵魂", ["soul"]), ("衰老", ["old"]), ("苍老", ["old"]),
    ("伤口", ["wound"]), ("创伤", ["wound"]), ("盾牌", ["shield"]),
    ("长剑", ["sword"]), ("利刃", ["sword"]), ("战场", ["battle"]), ("决斗", ["battle"]),
    ("真言", ["true"]), ("言语", ["speech"]), ("羽毛", ["feather"]), ("藤蔓", ["plant"]),
    ("风暴", ["wind"]), ("狂风", ["wind"]), ("光芒", ["light"]), ("光辉", ["light"]),
    ("雷霆", ["thunder"]), ("古树", ["tree"]), ("河流", ["river"]),
    # 名称层单字（仅扫超能名，名称内即本体意象，误伤低）
    ("雷", ["thunder"]), ("寒", ["cold"]), ("魂", ["soul"]), ("尸", ["body2"]),
    ("血", ["blood"]), ("黄泉", ["hell"]),
    ("眼", ["eye"]), ("目", ["eye"]), ("视", ["eye"]), ("耳", ["ear"]), ("听", ["ear"]),
    ("鼻", ["nose"]), ("闻", ["nose"]), ("舌", ["tongue"]), ("口", ["mouth"]),
    ("运", ["fate"]), ("交换", ["gift"]), ("链", ["rope"]), ("修", ["heal"]), ("护", ["protect"]),
    ("痛", ["wound"]), ("岁", ["time"]), ("年", ["time"]), ("永生", ["life"]),
]


def _is_cjk(s):
    return any(ord(c) > 127 for c in s)


def match_auto(text_en, text_zh):
    """按规则首条命中返回锚点 keys；未命中返回 None。
    英文关键词走 text_en（全列），默认词边界防子串误伤；中文关键词只在 text_zh
    （名称+机制+场景，不含代价/短板/点评）子串匹配，避免点评与"代价"二字污染。"""
    low_en = text_en.lower()
    low_zh = text_zh.lower()
    for kw, keys, *kind in RULES:
        mode = kind[0] if kind else "boundary"
        if _is_cjk(kw):
            if kw in low_zh:
                return keys
        elif " " in kw or mode == "sub":
            if kw in low_en:
                return keys
        elif re.search(r"\b" + re.escape(kw) + r"\b", low_en):
            return keys
    return None


def load_lexicon():
    with open(LEX_PATH, encoding="utf-8") as f:
        return json.load(f)["entries"]


def load_overrides():
    merged = {}
    if os.path.exists(OVR_PATH):
        with open(OVR_PATH, encoding="utf-8") as f:
            merged.update(json.load(f))
    # curated/ 下各系定稿片段，逐条覆盖主表同编号
    if os.path.isdir(CURATED_DIR):
        for fn in sorted(os.listdir(CURATED_DIR)):
            if fn.endswith(".json"):
                with open(os.path.join(CURATED_DIR, fn), encoding="utf-8") as f:
                    merged.update(json.load(f))
    return merged


def parse_data():
    rows = []
    for fn in sorted(os.listdir(DATA_DIR)):
        if not fn.endswith(".txt"):
            continue
        for line in open(os.path.join(DATA_DIR, fn), encoding="utf-8"):
            line = line.strip()
            if not line or line.startswith("#"):
                continue
            p = line.split("|")
            if len(p) < 8:
                continue
            rows.append({
                "num": p[C_NUM],
                "name": p[C_NAME],
                "nameEn": p[C_EN],
                "mechanism": p[C_MECH],
                "scene": p[C_SCENE],
                "cost": p[C_COST],
                "counter": p[C_COUNTER],
                "note": p[C_NOTE],
                "source": fn,
            })
    return rows


def build():
    lex = load_lexicon()
    ovr = load_overrides()
    rows = parse_data()
    out = []
    missing_keys = []

    for r in rows:
        o = ovr.get(r["num"], {})
        is_ovr = r["num"] in ovr
        zh = o.get("zh", "")
        keys = o.get("keys", [])
        oe_note = o.get("oeNote", "")
        source = "override"

        if not keys and not is_ovr:
            scan_en = " ".join([r["nameEn"], r["name"], r["mechanism"], r["scene"],
                                r["cost"], r["counter"], r["note"]])
            scan_zh = r["name"]
            auto = match_auto(scan_en, scan_zh)
            if auto:
                keys = auto
                source = "auto"
                oe_note = oe_note or "auto 关键词匹配，待复核"

        # 定稿(override)可显式声明 level=none 但保留中文铭文；其余按 keys 推断。
        level = o.get("level") or ("phrase" if keys else "none")
        oe_phrase = ""
        runes = ""
        gloss = []

        if keys:
            oe_words = []
            for k in keys:
                if k not in lex:
                    missing_keys.append((r["num"], k))
                    continue
                oe_words.append(lex[k]["oe"])
                gloss.append(f"{lex[k]['oe']} {lex[k]['zh']}")
            oe_phrase = " · ".join(oe_words)
            runes = translate(oe_phrase.replace("·", " "))

        out.append({
            "num": r["num"],
            "name": r["name"],
            "nameEn": r["nameEn"],
            "note": r["note"],
            "inscriptionZh": zh,
            "oeLevel": level,
            "oeSource": source if keys else "",
            "oe": oe_phrase,
            "runes": runes,
            "gloss": " · ".join(gloss),
            "oeNote": oe_note,
        })

    if missing_keys:
        print("!! 词库缺失锚点:", missing_keys)

    with open(JSON_OUT, "w", encoding="utf-8") as f:
        json.dump({"meta": {
            "lang": "Old English / Futhorc",
            "levels": {"phrase": "有据实词保守短语", "none": "无可靠古语对应，留空"},
            "count": len(out),
        }, "entries": out}, f, ensure_ascii=False, indent=2)

    # Markdown
    phrase_n = sum(1 for e in out if e["oeLevel"] == "phrase")
    lines = [
        "# 超能铭文对照表（中文史诗铭文 · 古英语 · Futhorc 卢恩）",
        "",
        f"- 共 {len(out)} 条；配古语短语 {phrase_n} 条；其余古英语无可靠对应，留空待核。",
        "- 古英语为词典实词保守短语，非变格变位完整句；卢恩为音值转写。",
        "",
        "| 编号 | 中文名 | 英文名 | 中文史诗铭文 | 古英语短语 | 卢恩 | 释义 |",
        "|---|---|---|---|---|---|---|",
    ]
    for e in out:
        lines.append("| {num} | {name} | {en} | {zh} | {oe} | {runes} | {gloss} |".format(
            num=e["num"], name=e["name"], en=e["nameEn"], zh=e["inscriptionZh"] or "—",
            oe=e["oe"] or "—", runes=e["runes"] or "—", gloss=e["gloss"] or "—"))
    with open(MD_OUT, "w", encoding="utf-8") as f:
        f.write("\n".join(lines) + "\n")

    print(f"条目 {len(out)}，phrase {phrase_n}，none {len(out)-phrase_n}")
    print("写出:", JSON_OUT)
    print("写出:", MD_OUT)


if __name__ == "__main__":
    build()
