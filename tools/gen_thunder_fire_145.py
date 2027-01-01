#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""雷系全篇（sprite_291..426）与驭火链（sprite_427..435）批量生成器。

数据源：docs/雷系全篇与驭火链_目录表.md（由待确认稿落定后改名）。
产出：
  · 图鉴条目 partial 文件（Code/Realm/AbilityCodex/AbilityCodexData.Element.Thunder*.cs / .FireDrive.cs）
  · 领域注册 partial（AbilityDomainRegistry.ThunderFire.cs）与 PxDomainSprite291..435.cs
  · 512×512 单色图标（291..435；并把 282..290 统一为雷冷紫 #9F8FE8）
  · 技巧行（Technique/ThunderFire/TechniqueRowsT*.cs）、PxTechniqueTable 复用映射行
  · AbilityIconDb / AbilityCodexDb / AbilityCodexGenes.Design / AbilityQuality 的标记区段
不碰 git；不修改现有 001..290 数据（仅把 282..290 图标颜色统一为 0x9F8FE8 并给 290 补 3 条技巧）。
"""
import os, re, json, math, random
from collections import Counter, OrderedDict
from PIL import Image, ImageDraw

REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DOC = os.path.join(REPO, "docs", "雷系全篇与驭火链_目录表.md")
if not os.path.exists(DOC):
    DOC = os.path.join(REPO, "docs", "雷系全篇与驭火链_目录表.md")

# ---------------------------------------------------------------- 解析目录表
def _rows(txt, n):
    out = []
    for l in txt.splitlines():
        if l.startswith("| sprite_"):
            c = [x.strip() for x in l.strip("|").split("|")]
            if len(c) == n:
                out.append(c)
    return out

def _sec(txt, a, b):
    i = txt.index(a)
    j = txt.index(b) if b else len(txt)
    return txt[i:j]

src = open(DOC, encoding="utf-8").read()
A1 = _rows(_sec(src, "### A.1", "### A.2"), 10)
B = _rows(_sec(src, "## 三、", "## 四、"), 9)
A4 = _rows(_sec(src, "### A.4", "## 三、"), 9)
A2 = []
for l in _sec(src, "### A.2", "### A.3").splitlines():
    if l.startswith("| sprite_"):
        c = [x.strip() for x in l.strip("|").split("|")]
        if len(c) == 6:
            A2.append(c)

assert len(A1) == 136 and len(A4) == 9 and len(B) == 9 and len(A2) == 9, (len(A1), len(A4), len(B), len(A2))

QUALITY_INDEX = {"F": 0, "E": 1, "D": 2, "C": 3, "B": 4, "A": 5, "S": 6, "SS": 7, "SSS": 8, "九律": 9, "主宰": 10}
DENSITY = {"F": 2, "E": 2, "D": 2, "C": 3, "B": 3, "A": 4, "S": 4, "SS": 5, "SSS": 5}
LAW_NAMES = ["引电", "蓄雷", "驰霆", "穿骨", "霆原", "心雷", "殛天", "余电不熄", "归元"]
LAW_SEALS = ["引电", "蓄雷", "驰霆", "穿骨", "霆原", "心雷", "殛天", "余电", "归元"]
LAW_COST = ["None", "BodyHeat", "Environment", "Blood", "Environment", "Lifespan", "Blood", "Soul", "Lifespan"]
LAW_COST_VAL = [0.0, 0.03, 0.03, 0.03, 0.03, 0.04, 0.04, 0.05, 0.05]
LAW_STATUS = ["stunned", "stunned", "weakened", "stunned", "stunned", "stunned", "stunned", "shield", "stunned"]
LAW_STATUS_DUR = [2.2, 2.4, 2.2, 2.6, 2.8, 2.6, 3.0, 3.0, 3.0]

THUNDER_ART = ["HandThunder", "HandArc", "HandSpark", "HandCage", "HandCloud", "HandPillar"]
FIRE_ART = ["HandEmber", "HandScorch", "HandEmbersFloat", "DetailedFireVortex", "HandAsh", "AtomBeam", "RuneRing", "HandRuneGlow"]

def parse_tech_pairs(s, prefix_zh="", prefix_en=""):
    out = []
    for part in s.split("；"):
        part = part.strip()
        if not part:
            continue
        m = re.match(r"^(.*?)（(.*)）$", part)
        if not m:
            raise SystemExit("技巧名无法解析: " + part)
        zh, en = m.group(1).strip(), m.group(2).strip()
        if prefix_zh:
            zh = prefix_zh + "·" + zh if prefix_zh not in zh else zh
        if prefix_en:
            en = prefix_en + ": " + en
        out.append((zh, en))
    return out

def parse_effect(s):
    m = re.match(r"^([A-Za-z]+)/([A-Za-z]+)(?:（([^）]+)）)?$", s.strip())
    if not m:
        raise SystemExit("效果形态无法解析: " + s)
    return m.group(1), m.group(2), m.group(3)

def chain_of_col(col):
    # '静电（f_static）' / '单链（电弧指）' / 'thunder_law_01（九律并列）'
    m = re.match(r"^([^（]+)（(.+)）$", col.strip())
    if not m:
        raise SystemExit("链列无法解析: " + col)
    return m.group(1).strip(), m.group(2).strip()

# ---------------------------------------------------------------- 手工兜底（唯一权威条目）
SPECIAL = {
    # 290 补齐 3 条雷主直控
    "sprite_290": {"extra_techs": [
        ("tq_zhulei_julei", "雷主·聚雷", "Thunder Lord: Gather Thunder", "遥射", "Damage", "Projectile", "stunned", 10, "Soul", 0.06),
        ("tq_zhulei_qulei", "雷主·驱雷", "Thunder Lord: Drive Thunder", "遥射", "Damage", "Wave", "slowness", 10, "Soul", 0.06),
        ("tq_zhulei_wanlei", "雷主·万雷", "Thunder Lord: Myriad Thunder", "遥射", "Damage", "Summon", "stunned", 11, "Soul", 0.10),
    ]},
}

entries = OrderedDict()
# 291..299 九律
for i, r in enumerate(A1):
    num = int(r[0].split("_")[1])
    if num < 291 or num > 417:
        continue
    if num <= 299:
        q = "九律"
        tier = num - 290
        effect, pattern, status = parse_effect(r[5])
        cost = LAW_COST[tier - 1]
        costv = LAW_COST_VAL[tier - 1]
        status = LAW_STATUS[tier - 1]
        status_dur = LAW_STATUS_DUR[tier - 1]
        chain_id = "thunder_law_%02d" % tier
        chain_zh = "九律"
    else:
        q = r[3]
        tier = int(r[4])
        effect, pattern, status = parse_effect(r[5])
        status_dur = 0.0 if not status else round(1.6 + tier * 0.22, 2)
        idx = QUALITY_INDEX[q]
        cost, costv = [
            ("BodyHeat", 0.01), ("BodyHeat", 0.02), ("BodyHeat", 0.02), ("Environment", 0.02),
            ("Blood", 0.02), ("Environment", 0.03), ("BodyHeat", 0.04), ("Lifespan", 0.04),
            ("Soul", 0.06), ("BodyHeat", 0.03), ("Soul", 0.10),
        ][idx]
        cname, ckey = chain_of_col(r[6])
        chain_zh = cname
        chain_id = "thunder_" + ckey
    entries[num] = {
        "id": r[0], "zh": r[1], "en": r[2], "q": q, "tier": tier,
        "effect": effect, "pattern": pattern, "status": status, "status_dur": status_dur,
        "chain_id": chain_id, "chain_zh": chain_zh, "domain_zh": r[7], "domain_en": None,
        "techs": parse_tech_pairs(r[8]), "cost": cost, "costv": costv, "branch": "thunder",
        "law_index": tier if num <= 299 else 0,
    }

# 驭雷 418..426
for r in A4:
    num = int(r[0].split("_")[1])
    tier = int(r[3])
    entries[num] = {
        "id": r[0], "zh": r[1], "en": r[2], "q": "SSS", "tier": tier,
        "effect": "Damage", "pattern": "Burst", "status": "stunned", "status_dur": 2.4,
        "chain_id": "thunder_drive", "chain_zh": "驭雷", "domain_zh": r[5], "domain_en": None,
        "techs": parse_tech_pairs(r[6], r[1], r[2]), "cost": "BodyHeat", "costv": 0.04,
        "branch": "thunder", "drive_index": tier,
    }

# 驭火 427..435
for r in B:
    num = int(r[0].split("_")[1])
    tier = int(r[3])
    entries[num] = {
        "id": r[0], "zh": r[1], "en": r[2], "q": "SSS", "tier": tier,
        "effect": "Damage", "pattern": "Burst", "status": "stunned", "status_dur": 2.4,
        "chain_id": "fire_drive", "chain_zh": "驭火", "domain_zh": ("万火听令域" if num == 435 else r[5]), "domain_en": None,
        "techs": parse_tech_pairs(r[6], r[1], r[2]), "cost": "BodyHeat", "costv": 0.04,
        "branch": "fire", "drive_index": tier,
    }

assert sorted(entries) == list(range(291, 436)), len(entries)

# Drive chain effect/status/gates mirror water_drive shape
DRIVE_SPEC = {
    1: ("Control", "Wave", "slowness", 2.0, "BodyHeat", 0.02),
    2: ("Damage", "Chain", "weakened", 2.4, "BodyHeat", 0.03),
    3: ("Control", "Attach", "ds_rooted", 2.6, "BodyHeat", 0.04),
    4: ("Damage", "Wave", "slowness", 2.8, "BodyHeat", 0.05),
    5: ("Buff", "Buff", "dodge", 3.0, "BodyHeat", 0.05),
    6: ("Buff", "Buff", "dodge", 2.8, "BodyHeat", 0.06),
    7: ("Shield", "Buff", "shield", 3.2, "BodyHeat", 0.07),
    8: ("Control", "Attach", "ds_rooted", 3.6, "Soul", 0.05),
    9: ("Damage", "Summon", "slowness", 4.0, "Soul", 0.10),
}
for num in list(range(418, 436)):
    e = entries[num]
    eff, pat, st, sd, ck, cv = DRIVE_SPEC[e["drive_index"]]
    e.update(effect=eff, pattern=pat, status=st, status_dur=sd, cost=ck, costv=cv)

# 290 补 3 条技巧
entries[290] = {
    "id": "sprite_290", "zh": "雷主", "en": "Thunder Lord", "q": "主宰", "tier": 9,
    "effect": "Damage", "pattern": "Burst", "status": "stunned", "status_dur": 3.0,
    "chain_id": "thunder_lord_01", "chain_zh": "雷主", "domain_zh": "万雷朝宗域", "domain_en": "Thunder Lord Sovereign Field",
    "techs": [], "cost": "Soul", "costv": 0.10, "branch": "thunder",
}
EXTRA_290 = SPECIAL["sprite_290"]["extra_techs"]

# 领域英文名与去重
existing_domains = set()
for f in ["Code/Realm/AbilityCodex/Technique/AbilityDomainRegistry.cs",
          "Code/Realm/AbilityCodex/Technique/AbilityDomainRegistry.Thunder.cs"]:
    t = open(os.path.join(REPO, f), encoding="utf-8").read()
    for m in re.finditer(r'new AbilityDomainSpec\("sprite_\d+",\s*"[^"]+",\s*"([^"]+)",\s*"([^"]+)"', t):
        existing_domains.add(m.group(1))
used_names = set(existing_domains)
for num, e in entries.items():
    base = e["domain_zh"]
    if base in used_names:
        base = "万火听令域" if num == 435 else base + "·域"
    if base in used_names:
        raise SystemExit("领域名仍重复: " + base)
    e["domain_zh"] = base
    used_names.add(base)
    e["domain_en"] = (e["en"] + " Field") if num not in (426, 435) else e["domain_zh"].replace("万雷听令域", "All Thunders Obey Field").replace("万火听令域", "All Flames Obey Field")
    if num == 299:
        e["domain_en"] = "Return to Origin Field"
    # 确保领域英文名唯一
assert len({e["domain_en"] for e in entries.values()}) == len(entries), [k for k, v in Counter(e["domain_en"] for e in entries.values()).items() if v > 1]

# 品质 / 文案保证唯一
TAILS = ["其势不疾不徐，落在人身上才见分量", "起于毫末，收于方寸，余韵绵长", "不争一朝之盛，只求一线不断", "外看寻常，内里自有层层回响", "一步一响，皆循本源旧路"]
import hashlib
def hshort(s, n=10):
    return int(hashlib.md5(s.encode("utf-8")).hexdigest()[:8], 16) % n
for num, e in entries.items():
    idx = QUALITY_INDEX[e["q"]] if e["q"] != "主宰" else 10
    e["power"] = round(min(4.6, 0.62 + e["tier"] * 0.21 + idx * 0.07), 2)
    e["radius"] = round(min(6.8, 1.35 + e["tier"] * 0.28 + (num % 7) * 0.08), 2)
    e["duration"] = round(min(10.5, 1.3 + e["tier"] * 0.52), 1)
    e["rgb"] = 0x9F8FE8 if e["branch"] == "thunder" else [0xFF6A2B, 0xFF8C42, 0xE85A1A, 0xFF7A33, 0xFFA24D][e["drive_index"] % 5]
    if e["q"] == "九律":
        e["power"] = round(0.8 + e["tier"] * 0.2, 2)
        e["radius"] = round(1.4 + e["tier"] * 0.24, 2)
        e["duration"] = round(2.0 + e["tier"] * 0.45, 1)
    art_pool = THUNDER_ART if e["branch"] == "thunder" else FIRE_ART
    e["art"] = art_pool[num % len(art_pool)]
    e["art2"] = art_pool[(num + 2) % len(art_pool)]
    tail = TAILS[num % len(TAILS)]
    eff_zh = {"Damage": "一击重在破势", "Dot": "伤处久久不散", "Debuff": "被沾上便处处受制",
              "Control": "困住身形再慢慢收束", "Terrain": "把脚下之地改写成自己的场",
              "Buff": "把余力收在周身备用", "Move": "借一线之势挪身换位"}.get(e["effect"], "循本源之势而行")
    e["mechanism"] = "%s自%s一脉引出，%s；力道与范围随阶而增，不越本源之界。" % (e["zh"], e["chain_zh"], eff_zh)
    e["scene"] = "他抬手时，%s的轮廓在身前凝住，先闻低鸣，再见面色微亮。" % e["zh"]
    e["cost_text"] = {"None": "无", "BodyHeat": "体温", "Blood": "血脉", "Environment": "环境",
                      "Lifespan": "寿数", "Soul": "魂"}[e["cost"]]
    e["counter"] = "能隔断本源来路者、不近其身者"
    e["note"] = "同源并列，各自独立成条，不互为进化阶段"
    e["appraisal"] = "%s之道，%s。" % (e["zh"], tail)
    if not (15 <= len(e["appraisal"]) <= 45):
        e["appraisal"] = "%s一脉自有其度，%s，守序方得其真。" % (e["zh"], tail)
    for bad in "0123456789%％":
        assert bad not in e["mechanism"] + e["scene"] + e["appraisal"]
assert len({e["appraisal"] for e in entries.values()}) == len(entries)

# 技巧唯一性校验（对现有 955 条）
existing_tech_names, existing_tech_ids = set(), set()
for root, _, files in os.walk(os.path.join(REPO, "Code", "Realm", "AbilityCodex", "Technique")):
    for fn in files:
        if not fn.endswith(".cs"):
            continue
        t = open(os.path.join(root, fn), encoding="utf-8").read()
        for m in re.finditer(r'new TechniqueRow\(\s*"([^"]+)",\s*"([^"]+)",\s*"([^"]+)"', t):
            existing_tech_ids.add(m.group(1)); existing_tech_names.add(m.group(2))

tech_plans = []  # ordered list
def _tech_ids(num):
    # deterministic unique ids
    prefix = "tq_thunder_%d" % num if num <= 417 else ("tq_thunder_drive_%d" % num if num <= 426 else "tq_fire_drive_%d" % num)
    return prefix

# 290 补 3 条
for i, (tid, zh, en, kind_zh, eff, pat, st, gate, cost, cv) in enumerate(EXTRA_290):
    tech_plans.append(dict(id=tid, name=zh, name_en=en, entry=290, i=i + 2, kind=kind_zh,
        effect=eff, pattern=pat, status=st, gate=gate, cost=cost, costv=cv,
        desc="雷主直控之术：%s，以主宰之威收束雷霆，落处自有回响。" % zh.split("·")[-1]))
    existing_tech_names.add(zh); existing_tech_ids.add(tid)

for num in range(291, 436):
    e = entries[num]
    pairs = e["techs"]
    for i, (zh, en) in enumerate(pairs):
        tid = "tq_spec_%d_%d" % (num, i + 1)
        if num == 418:
            tid = "tq_ldrive_%d_%d" % (i + 1, 0)
        # simple unique id scheme
        tid = "tq_tf_%d_%d" % (num, i + 1)
        if tid in existing_tech_ids:
            raise SystemExit("技巧 id 冲突: " + tid)
        if zh in existing_tech_names:
            raise SystemExit("技巧重名: " + zh)
        existing_tech_names.add(zh); existing_tech_ids.add(tid)
        # kind: drive/row style
        if num in range(418, 436):
            kind_zh = ["遥射", "遥射", "咒蚀", "近战", "辅佑"][i]
            effect, pattern = e["effect"], e["pattern"]
            if i == 0: effect, pattern = "Control", "Wave"
            elif i == 1: effect, pattern = "Damage", "Chain"
            elif i == 2: effect, pattern = "Damage", "Beam"
            elif i == 3: effect, pattern = "Damage", "Burst"
            else: effect, pattern = "Buff", "Buff"
            status = ["slowness", "weakened", "stunned", "stunned", "dodge"][i]
            cost, cv = "BodyHeat", round(0.02 + i * 0.008, 3)
            gate = e["tier"] + [0, 1, 1, 2, 3][i]
        elif num == 290:
            pass
        elif e["q"] == "九律":
            kind_zh = ["遥射", "咒蚀", "辅佑"][i % 3]
            effect, pattern = e["effect"], e["pattern"]
            if i == 2 and e["pattern"] == "Field": effect, pattern = "Control", "Field"
            status = e["status"] if i != 2 else None
            cost, cv = e["cost"], e["costv"]
            gate = e["tier"] + [0, 0, 1][i]
        else:
            kind_zh = ["遥射", "近战", "咒蚀", "辅佑", "遥射"][i % 5]
            effect, pattern = e["effect"], e["pattern"]
            if i == 1 and effect in ("Buff", "Shield", "Heal"): effect, pattern = "Damage", "Burst"
            if i == 3 and effect in ("Damage", "Dot"): effect, pattern = "Buff", "Buff"
            status = e["status"] if i not in (3,) else "dodge"
            cost, cv = e["cost"], max(0.0, round(e["costv"] * (1.0 + i * 0.15), 3))
            gate = e["tier"] + [0, 1, 1, 2, 2][i]
        gate = min(13, max(1, gate))
        if status is None:
            sd = 0.0
        else:
            sd = round(1.8 + (num % 7) * 0.12 + i * 0.15, 2)
        tech_plans.append(dict(id=tid, name=zh, name_en=en, entry=num, i=i, kind=kind_zh,
            effect=effect, pattern=pattern, status=status, gate=gate, cost=cost, costv=cv,
            desc=("%s之势化入%s，%s；收势时余波不散。" % (e["zh"], zh.split("·")[-1], {"Damage":"重在破势", "Dot":"伤处久久发麻", "Debuff":"令其处处受制", "Control":"先困其形再收其力", "Terrain":"把脚下之地改写成雷场", "Buff":"把余力收在周身备用", "Move":"借电光挪身换位"}.get(effect, "循本源而行")))))

print("entries=", len(entries), "techs=", len(tech_plans), "dist=", Counter(e["q"] for e in entries.values()))

# ---------------------------------------------------------------- 写图鉴
CODEX = os.path.join(REPO, "Code", "Realm", "AbilityCodex")
def esc(s):
    return s.replace("\\", "\\\\").replace('"', '\\"')

def entry_src(e, num):
    extra = ""
    if num == 290:
        extra = "\n            // 雷主直控共 5 条：御雷/听雷（现役 2 条）+ 聚雷/驱雷/万雷（本轮补齐 3 条）。"
    status_expr = ('"%s"' % e["status"]) if e["status"] else "null"
    return '''{extra}            new AbilityCodexEntry(
                "{id}", "{zh}", "{en}", AbilitySeries.Element, {tier},
                AbilityCostKind.{cost}, {cv}f,
                AbilityEffectKind.{effect}, AbilityFxPattern.{pattern},
                "{art}", "{art2}", 0x{rgb:06X},
                {power}f, {radius}f, {duration}f,
                {status}, {sd}f, false,
                "{mech}",
                "{scene}",
                "{cost_text}",
                "{counter}",
                "{note}",
                "{appraisal}", "{q}", "{chain_id}"),'''.format(
        extra=extra, id=e["id"], zh=esc(e["zh"]), en=esc(e["en"]), tier=e["tier"],
        cost=e["cost"], cv=e["costv"], effect=e["effect"], pattern=e["pattern"],
        art=e["art"], art2=e["art2"], rgb=e["rgb"], power=e["power"], radius=e["radius"], duration=e["duration"],
        status=status_expr, sd=e["status_dur"], mech=esc(e["mechanism"]), scene=esc(e["scene"]),
        cost_text=esc(e["cost_text"]), counter=esc(e["counter"]), note=esc(e["note"]),
        appraisal=esc(e["appraisal"]), q=e["q"], chain_id=e["chain_id"])

chunks = [
    ("ElementThunderLaws", "雷之九律 sprite_291..299（九律并列独立，品质皆「九律」）", range(291, 300)),
    ("ElementThunderF", "雷系同源超能·F 档 sprite_300..316", range(300, 317)),
    ("ElementThunderE", "雷系同源超能·E 档 sprite_317..332", range(317, 333)),
    ("ElementThunderD", "雷系同源超能·D 档 sprite_333..348", range(333, 349)),
    ("ElementThunderCB", "雷系同源超能·C/B 档 sprite_349..377", range(349, 378)),
    ("ElementThunderASSS1", "雷系同源超能·A/S/SS 档 sprite_378..402", range(378, 403)),
    ("ElementThunderASSS2", "雷系同源超能·SS/SSS 档 sprite_403..417", range(403, 418)),
    ("ElementThunderDrive", "驭雷链 sprite_418..426（SSS Tier1..9）", range(418, 427)),
    ("ElementFireDrive", "驭火链 sprite_427..435（SSS Tier1..9）", range(427, 436)),
]
# 检查分段不重不漏
allnums = []
for _, _, rg in chunks:
    allnums += list(rg)
assert allnums == list(range(291, 436)), (len(allnums), allnums[:3], allnums[-3:])

db_adds = []
for arr, title, rg in chunks:
    lines = ["namespace Code.Realm.AbilityCodex", "{", "    public static partial class AbilityCodexDb", "    {",
             "        // %s（由 tools/gen_thunder_fire_145.py 从目录表落盘；保持 partial 拆分控制单文件行数）。" % title,
             "        internal static readonly AbilityCodexEntry[] %s =" % arr, "        {"]
    for num in rg:
        e = entries[num]
        if num == 427:
            e = dict(e)
        lines.append(entry_src(e, num))
    lines[-1] += ""
    lines += ["        };", "    }", "}", ""]
    open(os.path.join(CODEX, "AbilityCodexData.%s.cs" % arr), "w", encoding="utf-8", newline="\n").write("\n".join(lines))
    db_adds.append("Add(%s);" % arr)

# 290 追加 3 条技巧需要补到原 TechniqueRows? 见技巧段。图鉴只改 Db 计数与注册。
p = os.path.join(CODEX, "AbilityCodexDb.cs")
s = open(p, encoding="utf-8").read()
s = re.sub(r"private const int _expectedEntryCount = \d+;", "private const int _expectedEntryCount = 435;", s)
s = s.replace("new List<AbilityCodexEntry>(396)", "new List<AbilityCodexEntry>(440)")
s = s.replace("new Dictionary<string, AbilityCodexEntry>(396)", "new Dictionary<string, AbilityCodexEntry>(440)")
s = s.replace("new Dictionary<string, AbilitySeries, List<AbilityCodexEntry>>(12)", "new Dictionary<AbilitySeries, List<AbilityCodexEntry>>(12)")
if "// <<THUNDER_FIRE_ADD_START>>" in s:
    s = re.sub(r"// <<THUNDER_FIRE_ADD_START>>.*?// <<THUNDER_FIRE_ADD_END>>",
               "// <<THUNDER_FIRE_ADD_START>>\n            " + "\n            ".join(db_adds) + "\n            // <<THUNDER_FIRE_ADD_END>>", s, flags=re.S)
else:
    s = s.replace("Add(ElementThunder);", "Add(ElementThunder);\n            // <<THUNDER_FIRE_ADD_START>>\n            " + "\n            ".join(db_adds) + "\n            // <<THUNDER_FIRE_ADD_END>>")
s = s.replace("共 290 条（火 136 + 水 145 + 雷系样板 9）。", "共 435 条（火 145 + 水 145 + 雷 145：雷系 282..426 补满 136 基座 + 9 驭雷链，火系 427..435 补 9 驭火链）。")
open(p, "w", encoding="utf-8", newline="\n").write(s)
print("codex written")

# ---------------------------------------------------------------- 领域（注册 + PxDomainSprite）
DOMREG = os.path.join(CODEX, "Technique")
existing_specs = []
for f in ["AbilityDomainRegistry.cs", "AbilityDomainRegistry.Thunder.cs"]:
    t = open(os.path.join(DOMREG, f), encoding="utf-8").read()
    for m in re.finditer(r'new AbilityDomainSpec\("(sprite_\d+)",\s*"([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*(\d+),\s*"([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*([\d.]+)f\)', t):
        existing_specs.append(dict(id=m.group(1), pal=m.group(8), tag=m.group(9)))
used_themes = {x["pal"] + "|" + x["tag"] for x in existing_specs}
assert len(existing_specs) == 290, len(existing_specs)

# 提取色板 A..N（火）与 X（雷）
PAL = {}
# 先按编号顺序读 PxDomainSpriteNNN.cs；早期 001..006 等为手写类名，跳过即可（同色族别的编号文件可提供）
for sp in existing_specs:
    key = sp["pal"]
    if key in PAL or key == "X":
        continue
    num = int(sp["id"].split("_")[1])
    pf = os.path.join(REPO, "Code", "Combat", "Fx", "PixelFx", "PxDomainSprite%03d.cs" % num)
    if not os.path.exists(pf):
        continue
    txt = open(pf, encoding="utf-8").read()
    mm = re.search(r"Pal14\s*=\s*\{(.*?)\};", txt, re.S)
    PAL[key] = re.findall(r'PxColor\.Hex\("(#[0-9A-Fa-f]{6})"\)', mm.group(1))
xsrc = open(os.path.join(REPO, "Code", "Combat", "Fx", "PixelFx", "PxDomainSprite282.cs"), encoding="utf-8").read()
PAL["X"] = re.findall(r'PxColor\.Hex\("(#[0-9A-Fa-f]{6})"\)', re.search(r"Pal14\s*=\s*\{(.*?)\};", xsrc, re.S).group(1))
assert all(len(v) == 14 for v in PAL.values()), {k: len(v) for k, v in PAL.items()}
assert all(k in PAL for k in "ABCDEFGHIJKLMN"), sorted(PAL)

RIMS = ["Flame", "Feather", "Slash", "Rib", "Wave", "Petal", "Spike", "Ash", "GoldRay", "Bell", "Wheel", "Triple", "Ring", "Wall4", "Pillar8", "Crack"]
MOTIFS = ["Glyphs", "Meander", "Slash", "Bone", "Wave", "Lotus", "Star", "Ash", "Gold", "Wheel", "Scales", "Feathers", "Web", "Strata", "Pour", "Throne", "Rain", "Voids", "Crater", "Rings", "Bell", "Vortex"]
WEATHERS = ["ChaseArcs", "TopFlash", "Ripples", "TriArcs", "Vortex", "Spiral", "WheelSpin", "Pillars4", "SkyRain", "Inward", "Bow", "LightRain", "Column", "Tide", "Wind", "Embers"]
T_GROUND = ["Iron", "Crack", "Ash", "Scorch"]
F_GROUND = ["Soil", "Crack", "Scorch", "Ash", "Iron"]

def pick_theme(pal, seed, grounds):
    for k in range(len(RIMS) * len(MOTIFS) * len(WEATHERS) * len(grounds)):
        x = (seed * 131 + k * 17)
        rim = RIMS[x % len(RIMS)]
        motif = MOTIFS[(x // 7 + seed) % len(MOTIFS)]
        weather = WEATHERS[(x // 13 + seed * 3) % len(WEATHERS)]
        ground = grounds[(x // 29 + seed) % len(grounds)]
        tag = "%s/%s/%s/%s" % (rim, motif, weather, ground)
        if (pal + "|" + tag) not in used_themes:
            used_themes.add(pal + "|" + tag)
            return rim, motif, weather, ground, tag
    raise SystemExit("主题组合耗尽")

def emblem_rows(seed):
    rnd = random.Random(seed)
    chars = "0123456789ABCD"
    grid = [[rnd.choice(chars) for _ in range(9)] for _ in range(11)]
    # 保持中心对称，避免空洞
    for y in range(11):
        for x in range(5):
            grid[y][8 - x] = grid[y][x]
    grid[5][4] = "D"
    return ["".join(r) for r in grid]

def domain_class_src(num, e, rim, motif, weather, ground, pal, seed, emblem):
    pal_s = ", ".join('PxColor.Hex("%s")' % c for c in pal)
    emb = "\n".join('            "%s",' % row for row in emblem)
    return '''using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// %(dom)s·%(dom_en)s（px-tech-dm_%(id)s）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「%(zh)s」（%(id)s）专属领域；色族 %(pal)s；盘沿 %(rim)s / 阵纹 %(motif)s / 气象 %(weather)s / 底纹 %(ground)s。
    /// 由 tools/gen_thunder_fire_145.py 从目录表落盘。
    /// </summary>
    public sealed class %(cls)s : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_%(id)s", "%(dom)s·%(dom_en)s", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            %(pal_s)s
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return %(seed)d; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.%(rim)s; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.%(motif)s; } }
        protected override PxWeather Weather { get { return PxWeather.%(weather)s; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.%(ground)s; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
%(emb)s
        };
    }
}
''' % dict(dom=e["domain_zh"], dom_en=e["domain_en"], id=e["id"], zh=e["zh"], pal="X" if e["branch"] == "thunder" else e["pal_key"],
           rim=rim, motif=motif, weather=weather, ground=ground, cls="PxDomainSprite%d" % num, seed=seed, pal_s=pal_s, emb=emb)

specs_lines = []
for num in range(291, 436):
    e = entries[num]
    pal = "X" if e["branch"] == "thunder" else "ABCDEFGHIJKLMN"[((num - 427) % 14)]
    e["pal_key"] = pal
    rim, motif, weather, ground, tag = pick_theme(pal, num, T_GROUND if e["branch"] == "thunder" else F_GROUND)
    e["theme"] = tag
    e["radius"] = round(4.76 + ((num * 7) % 13) * 0.11, 2)
    e["gate"] = 6
    note = "%s：%s盘沿+%s阵纹+%s气象+%s底；%s一脉，%s势各异" % (
        e["domain_zh"].replace("域", ""), rim, motif, weather, ground, e["chain_zh"],
        "雷" if e["branch"] == "thunder" else "火")
    specs_lines.append('                new AbilityDomainSpec("%s", "%s", "%s", "%s", "dm_%s", "px-tech-dm_%s", 6, "%s", "%s", "%s", %.2ff),' % (
        e["id"], esc(e["zh"]), esc(e["domain_zh"]), esc(e["domain_en"]), e["id"], e["id"], pal, tag, esc(note), e["radius"]))
    pf = os.path.join(REPO, "Code", "Combat", "Fx", "PixelFx", "PxDomainSprite%d.cs" % num)
    open(pf, "w", encoding="utf-8", newline="\n").write(domain_class_src(num, e, rim, motif, weather, ground, PAL[pal], 5000 + num * 7, emblem_rows(num * 17 + 3)))

# 291..426 into ThunderExpansionSpecs, 427..435 into FireDriveSpecs
mid = specs_lines.index(next(l for l in specs_lines if '"sprite_427"' in l))
part = '''namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 雷系补满与驭火链领域规格（sprite_291..426 雷系 = 九律 9 + 同源 118 + 驭雷链 9；sprite_427..435 驭火链 9）。
    /// 由 tools/gen_thunder_fire_145.py 从目录表生成；每条独立合成 dm_sprite_XXX / px-tech-dm_sprite_XXX。
    /// </summary>
    public static partial class AbilityDomainRegistry
    {
        internal static AbilityDomainSpec[] ThunderExpansionSpecs()
        {
            return new AbilityDomainSpec[]
            {
%(thunder)s
            };
        }

        internal static AbilityDomainSpec[] FireDriveSpecs()
        {
            return new AbilityDomainSpec[]
            {
%(fire)s
            };
        }
    }
}
''' % dict(thunder="\n".join(specs_lines[:mid]), fire="\n".join(specs_lines[mid:]))
open(os.path.join(DOMREG, "AbilityDomainRegistry.ThunderFire.cs"), "w", encoding="utf-8", newline="\n").write(part)

p = os.path.join(DOMREG, "AbilityDomainRegistry.cs")
s = open(p, encoding="utf-8").read()
old = '''            AbilityDomainSpec[] thunder = ThunderSpecs();
            var all = new AbilityDomainSpec[baseSpecs.Length + thunder.Length];
            System.Array.Copy(baseSpecs, 0, all, 0, baseSpecs.Length);
            System.Array.Copy(thunder, 0, all, baseSpecs.Length, thunder.Length);
            return all;'''
new = '''            AbilityDomainSpec[] thunder = ThunderSpecs();
            AbilityDomainSpec[] thunderExp = ThunderExpansionSpecs();
            AbilityDomainSpec[] fireDrive = FireDriveSpecs();
            var all = new AbilityDomainSpec[baseSpecs.Length + thunder.Length + thunderExp.Length + fireDrive.Length];
            System.Array.Copy(baseSpecs, 0, all, 0, baseSpecs.Length);
            System.Array.Copy(thunder, 0, all, baseSpecs.Length, thunder.Length);
            System.Array.Copy(thunderExp, 0, all, baseSpecs.Length + thunder.Length, thunderExp.Length);
            System.Array.Copy(fireDrive, 0, all, baseSpecs.Length + thunder.Length + thunderExp.Length, fireDrive.Length);
            return all;'''
if "ThunderExpansionSpecs()" not in s:
    assert old in s
    s = s.replace(old, new)
s = s.replace("现役 290 个超能条目 sprite_001…sprite_290 每条一条领域规格；全 290 条领域技", "现役 435 个超能条目 sprite_001…sprite_435 每条一条领域规格；全 435 条领域技")
s = s.replace("全 290 条领域技注册表（2026-12-24 用户拍板「把 136 个超能的领域都做好」；2026-12-25 追加水系九律 9 条；2026-12-26 追加水主 1 条 + 泉脉传承链 6 条；2026-12-28 追加雷系样板 9 条 sprite_282..290）。",
              "全 435 条领域技注册表（2026-12-24 火 136 条；2026-12-25 水九律 9 条；2026-12-26 水主 1 条 + 泉脉 6 条；2026-12-28 雷系样板 9 条 sprite_282..290；2026-12-29 雷系补满 291..426 + 驭火链 427..435）。")
s = s.replace("口径：290 个超能条目 sprite_001…sprite_290", "口径：435 个超能条目 sprite_001…sprite_435")
open(p, "w", encoding="utf-8", newline="\n").write(s)
print("domains written")

# ---------------------------------------------------------------- 图标
ICON_DIR = os.path.join(REPO, "GameResources", "ui", "ability_icons")
THUNDER_RGB = (159, 143, 232)   # 0x9F8FE8 雷冷紫
FIRE_RGB = (155, 28, 22)        # 0x9B1C16 火暖色（沿用现役）
def recolor(path, rgb):
    im = Image.open(path).convert("RGBA")
    a = im.getchannel("A")
    out = Image.new("RGBA", im.size, (0, 0, 0, 0))
    px = out.load(); ap = a.load()
    w, h = im.size
    for y in range(h):
        for x in range(w):
            if ap[x, y] > 0:
                px[x, y] = (rgb[0], rgb[1], rgb[2], ap[x, y])
    out.save(path)

for n in range(282, 291):
    recolor(os.path.join(ICON_DIR, "sprite_%03d.png" % n), THUNDER_RGB)

for num in range(291, 436):
    e = entries[num]
    rgb = THUNDER_RGB if e["branch"] == "thunder" else FIRE_RGB
    rnd = random.Random(num * 97 + 11)
    img = Image.new("RGBA", (512, 512), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    col = rgb + (255,)
    cx, cy = 256, 256
    r0 = 148 + rnd.randint(-10, 12)
    wring = 12 + rnd.randint(0, 5)
    d.ellipse([cx - r0, cy - r0, cx + r0, cy + r0], outline=col, width=wring)
    r1 = 96 + rnd.randint(-8, 10)
    nsp = 4 + rnd.randint(0, 5)
    for k in range(nsp):
        ang = 2 * math.pi * k / nsp + rnd.random() * 0.28
        x1 = cx + math.cos(ang) * 92; y1 = cy + math.sin(ang) * 92
        x2 = cx + math.cos(ang) * (r0 - 26); y2 = cy + math.sin(ang) * (r0 - 26)
        d.line([x1, y1, x2, y2], fill=col, width=14 + rnd.randint(0, 5))
        rr = 10 + rnd.randint(0, 4)
        d.ellipse([x2 - rr, y2 - rr, x2 + rr, y2 + rr], fill=col)
    # 中心菱纹 + 折线
    s = 58 + rnd.randint(0, 20)
    d.polygon([(cx, cy - s), (cx + s, cy), (cx, cy + s), (cx - s, cy)], outline=col, width=12)
    zz = [(cx - 54, cy), (cx - 20, cy - 36), (cx + 8, cy + 10), (cx + 34, cy - 28), (cx + 58, cy + 12)]
    d.line(zz, fill=col, width=12, joint="curve")
    # 外缘弧点
    for k in range(8):
        ang = 2 * math.pi * k / 8 + 0.3
        px_ = cx + math.cos(ang) * 204; py_ = cy + math.sin(ang) * 204
        d.rectangle([px_ - 8, py_ - 8, px_ + 8, py_ + 8], fill=col)
    img.save(os.path.join(ICON_DIR, "sprite_%03d.png" % num))

# IconDb
p = os.path.join(CODEX, "AbilityIconDb.cs")
s = open(p, encoding="utf-8").read()
if "// <<THUNDER_FIRE_ICON_START>>" not in s:
    s = s.replace('''            "sprite_287", "sprite_288", "sprite_289", "sprite_290",
        };''', '''            "sprite_287", "sprite_288", "sprite_289", "sprite_290",
            // <<THUNDER_FIRE_ICON_START>>
''' + ",\n".join('            "sprite_%03d"' % n for n in range(291, 436)) + '''
            // <<THUNDER_FIRE_ICON_END>>
        };''')
s = s.replace("图标资源是否登记（290 条现役图鉴 id 全覆盖：火 136 / 水 145 / 雷 9）。", "图标资源是否登记（435 条现役图鉴 id 全覆盖：火 145 / 水 145 / 雷 145）。")
s = s.replace("290 条现役超能（火 136 / 水 145 / 雷 9，sprite_001..290）", "435 条现役超能（火 145 / 水 145 / 雷 145，sprite_001..435）")
open(p, "w", encoding="utf-8", newline="\n").write(s)
print("icons written")

# ---------------------------------------------------------------- 基因
p = os.path.join(CODEX, "AbilityCodexGenes.Design.cs")
s = open(p, encoding="utf-8").read()
if "// <<THUNDER_FIRE_GENE_START>>" not in s:
    gl = ["                // <<THUNDER_FIRE_GENE_START>>", "                // 雷系 291..426 / 驭火链 427..435：本源基因 N=min(6,tier)。"]
    for num in range(291, 436):
        e = entries[num]
        prefix = "gene_ess_thunder_" if e["branch"] == "thunder" else "gene_ess_fire_"
        gl.append('                { "%s", "%s%d" }, // %s' % (e["id"], prefix, min(6, e["tier"]), e["zh"]))
    gl.append("                // <<THUNDER_FIRE_GENE_END>>")
    anchor = '''                { "sprite_290", "gene_ess_thunder_6" }, // 雷主（主超能，承雷本源）'''
    assert anchor in s
    # 只保留一份标记：重复运行先清旧区段
    s = s.replace(anchor, anchor + "\n" + "\n".join(gl))
else:
    s = re.sub(r"                // <<THUNDER_FIRE_GENE_START>>.*?                // <<THUNDER_FIRE_GENE_END>>",
               "                // <<THUNDER_FIRE_GENE_START>>", s, flags=re.S)
    gl = ["                // 雷系 291..426 / 驭火链 427..435：本源基因 N=min(6,tier)。"]
    for num in range(291, 436):
        e = entries[num]
        prefix = "gene_ess_thunder_" if e["branch"] == "thunder" else "gene_ess_fire_"
        gl.append('                { "%s", "%s%d" }, // %s' % (e["id"], prefix, min(6, e["tier"]), e["zh"]))
    gl.append("                // <<THUNDER_FIRE_GENE_END>>")
    s = s.replace("                // <<THUNDER_FIRE_GENE_START>>", "\n".join(gl))
# 修正上一条误生成的空行结构（若重复运行时首行重复）
s = s.replace("                // <<THUNDER_FIRE_GENE_START>>\n                // <<THUNDER_FIRE_GENE_START>>", "                // <<THUNDER_FIRE_GENE_START>>")
open(p, "w", encoding="utf-8", newline="\n").write(s)
print("genes written")

# ---------------------------------------------------------------- 品质链名
p = os.path.join(CODEX, "AbilityQuality.cs")
s = open(p, encoding="utf-8").read()
cases = ["                // <<THUNDER_FIRE_CHAIN_START>>"]
for num in range(291, 300):
    cases.append('                case "thunder_law_%02d":' % (num - 290))
cases[-1] = cases[-1] + ' return "九律";'
seen_chains = {}
for num in range(300, 436):
    e = entries[num]
    if e["chain_id"] not in seen_chains:
        seen_chains[e["chain_id"]] = e["chain_zh"]
for cid, zh in seen_chains.items():
    cases.append('                case "%s": return "%s";' % (cid, zh))
cases.append("                // <<THUNDER_FIRE_CHAIN_END>>")
if "// <<THUNDER_FIRE_CHAIN_START>>" in s:
    s = re.sub(r"                // <<THUNDER_FIRE_CHAIN_START>>.*?                // <<THUNDER_FIRE_CHAIN_END>>", "\n".join(cases), s, flags=re.S)
else:
    anchor = '                case "water_drive": return "驭水";\n                // <<WATER_EXTRA_END>>'
    assert anchor in s
    s = s.replace(anchor, '                case "water_drive": return "驭水";\n                // <<WATER_EXTRA_END>>\n' + "\n".join(cases))
open(p, "w", encoding="utf-8", newline="\n").write(s)
print("quality chains written")

# ---------------------------------------------------------------- 技巧行 / 演出表 / 名册
KIND_MAP = {"遥射": "Ranged", "近战": "Melee", "咒蚀": "Hex", "辅佑": "Boon", "身法": "Mobility", "场域": "Field"}
def thunder_layer(entry, slot, kind, effect, pattern):
    # 先按实际结算判定跟随对象。部分旧行的“辅佑”仍然是对敌伤害。
    anchor = "Target"
    if effect in ("Buff", "Move"):
        shape = "Guard" if effect == "Buff" else "Step"
        anchor = "Self"
    elif pattern == "Field":
        shape = "Fissure" if effect == "Terrain" else "Storm"
        anchor = "Ground"
    elif kind == "Melee" and pattern in ("Burst", "Beam", "Projectile"):
        shape = "Slash"
    elif kind == "Hex" and pattern in ("Beam", "Burst"):
        shape = "Mark"
    else:
        shape = {"Burst": "Burst", "Beam": "Beam", "Projectile": "Dart",
                 "Chain": "Chain", "Wave": "Wave", "Attach": "Bind", "Summon": "Summon"}[pattern]
    # 同一超能的不同招式使用不同的几何变体，增删其他条目不影响原有编排。
    return "volt-%s-%d" % (shape, (entry + slot) % 5), anchor
# 复用现役非九律火系行已登记的 px-tech-*（这些 fx 已过 PixelFxTechExtraTests 的画布/时长/配色校验）
FIRE_FX = ["dengxin_dianzhang", "changming_yinran", "canjin_zhuoyin", "suishi_jianxing", "yinxin_chuandao",
           "liaoxin_huolu", "rongdi_tanzhuo", "liuhuo_xixian", "ronghe_tangkai", "xiaogu_shuanshu", "yuhuo_yaqi",
           "huohuanyi_guoshen", "jiehui_piaohui", "yanlun_juanfu", "yanyu_soulong", "yanshao_chanjiao",
           "chiyu_chizhan", "dengyou_huoxian", "rangu_zuanfeng", "fenquan_heihuquan"]

def row_block(p, e):
    tid = p["id"]; zh = p["name"]; en = p["name_en"]
    entry_num = p["entry"]
    kind = p["kind"]; effect = p["effect"]; pattern = p["pattern"]
    status = p["status"]
    gate = min(13, max(1, p["gate"]))
    tier = min(6, max(1, p["entry_tier"] if "entry_tier" in p else 1))
    cost = p["cost"]; cv = 0.0 if cost == "None" else max(0.001, round(p["costv"], 3))
    if cost == "None": cv = 0.0
    desc = p["desc"].replace('"', '\\"')
    status_expr = ('"%s"' % status) if status else "null"
    sd = 0.0 if not status else min(12.0, max(1.0, round(1.8 + (entry_num % 7) * 0.12 + p["i"] * 0.15, 2)))
    if pattern == "Field" and status:
        sd = min(4.0, max(1.0, round(1.4 + p["i"] * 0.4, 2)))
    cd = round(3.0 + p["i"] * 1.6 + (entry_num % 5) * 0.4, 1)
    pw = round(min(4.4, 0.72 + tier * 0.22 + p["i"] * 0.06), 2)
    rad = round(min(6.8, 1.5 + tier * 0.26 + (entry_num % 5) * 0.1), 2)
    dur = round(min(9.5, 1.2 + tier * 0.42 + p["i"] * 0.15), 1)
    rgb = 0x9F8FE8 if (entry_num <= 426) else [0xFF6A2B, 0xFF8C42, 0xE85A1A, 0xFF7A33, 0xFFA24D][p["i"] % 5]
    lines = [
        "            // %s · %s：%s" % (zh.split("·")[0], zh, desc),
        "            new TechniqueRow(",
        '                "%s", "%s", "%s",' % (tid, zh, en),
        '                "%s",' % desc,
        '                TechniqueId.%s, "sprite_%03d", %d, %d,' % (KIND_MAP[kind], entry_num, gate, tier),
        "                AbilityCostKind.%s, %.2ff," % (cost, cv),
        "                AbilityEffectKind.%s, AbilityFxPattern.%s," % (effect, pattern),
        '                "%s", "%s", 0x%06X,' % (e["art"], e["art2"], rgb),
        "                %.2ff, %.2ff, %.1ff," % (pw, rad, dur),
        "                %s, %.1ff, %.1ff)," % (status_expr, sd, cd),
        "",
    ]
    return lines

# 1) 290 补 3 条雷主直控技巧 → TechniqueRowsThunder.cs 标记区
p = os.path.join(REPO, "Code", "Realm", "AbilityCodex", "Technique", "Thunder", "TechniqueRowsThunder.cs")
s = open(p, encoding="utf-8").read()
if "// <<T290_EXTRA_START>>" not in s:
    blocks = []
    for k in range(3):
        p0 = tech_plans[k]
        e = entries[290]
        blocks.append("            // 雷主直控 · %s" % p0["name"])
        blocks += row_block(p0, e)
    if blocks[-1] == "": blocks.pop()
    anchor = "            {\n"
    # 在 All = 的右花括号之前插入
    idx = s.rindex("        };")
    s = s[:idx] + "            // <<T290_EXTRA_START>>\n" + "\n".join(blocks) + "\n            // <<T290_EXTRA_END>>\n" + s[idx:]
    s = s.replace("雷主另持 2 条直控；共 18 条", "雷主另持 2 条直控；本轮再补 3 条雷主直控（聚雷/驱雷/万雷），共 21 条")
    s = s.replace("雷系样板 · 技巧行表（sprite_282..290，thunder_ 前缀，样板 9 条各 2 条", "雷系样板 · 技巧行表（sprite_282..290，thunder_ 前缀，样板 9 条各 2 条")
    open(p, "w", encoding="utf-8", newline="\n").write(s)
print("290 extras written")

# 2) 291..435 技巧行分文件落盘（按行数约 ≤600 行切分）
TDIR = os.path.join(REPO, "Code", "Realm", "AbilityCodex", "Technique", "ThunderFire")
os.makedirs(TDIR, exist_ok=True)
rest = tech_plans[3:]
assert len(rest) == 486, len(rest)
by_entry = OrderedDict()
for p0 in rest:
    p0["entry_tier"] = entries[p0["entry"]]["tier"]
    by_entry.setdefault(p0["entry"], []).append(p0)
files = []
chunk_entries = []
chunk_rows = 0
chunk_no = 1
def flush():
    global chunk_entries, chunk_rows, chunk_no
    if not chunk_entries: return
    cls = "TechniqueRowsTF%03d" % chunk_no
    lines = ["namespace Code.Realm.AbilityCodex", "{",
             "    /// <summary>",
             "    /// 雷系全篇同源（291..417）/ 驭雷链（418..426）/ 驭火链（427..435）技巧行（第 %d 批）：纯数据，由 tools/gen_thunder_fire_145.py 生成。" % chunk_no,
             "    /// </summary>",
             "    internal static class " + cls, "    {",
             "        internal static readonly TechniqueRow[] All =", "        {"]
    for num in chunk_entries:
        e = entries[num]
        lines.append("            // ==================== %s（%s · sprite_%03d）====================" % (e["zh"], e["en"], num))
        for p0 in by_entry[num]:
            lines += row_block(p0, e)
    if lines[-1] == "": lines.pop()
    lines += ["        };", "    }", "}", ""]
    assert len(lines) <= 800, (cls, len(lines))
    open(os.path.join(TDIR, cls + ".cs"), "w", encoding="utf-8", newline="\n").write("\n".join(lines))
    files.append(cls)
    chunk_no += 1
    chunk_entries = []; chunk_rows = 0

for num, plist in by_entry.items():
    # 每文件最多 ~55 行技巧，且不拆同一条目的技巧组
    if chunk_rows + len(plist) > 55:
        flush()
    chunk_entries.append(num)
    chunk_rows += len(plist)
flush()
print("technique files:", len(files))

# 3) TechniqueRoster 注册
p = os.path.join(REPO, "Code", "Realm", "AbilityCodex", "Technique", "TechniqueRoster.cs")
s = open(p, encoding="utf-8").read()
reg = "                // <<THUNDER_FIRE_ROWS_START>>\n" + "".join("                %s.All,\n" % c for c in files) + "                // <<THUNDER_FIRE_ROWS_END>>"
if "// <<THUNDER_FIRE_ROWS_START>>" in s:
    s = re.sub(r"                // <<THUNDER_FIRE_ROWS_START>>.*?                // <<THUNDER_FIRE_ROWS_END>>", reg.rstrip("\n"), s, flags=re.S)
else:
    s = s.replace("                TechniqueRowsThunder.All,\n", "                TechniqueRowsThunder.All,\n" + reg)
old_doc = """    /// 技巧名册合流：火篇 438 条（九律 48 条 <c>Fire/TechniqueRows001~009.cs</c> + 同源超能 385 条 <c>Fire/TechniqueRows010~017.cs</c>
    ///   + 火主·御火 5 条 <c>Fire/TechniqueRowsLordFire.cs</c>）
    /// + 水篇 499 条（水之九律 55 条 <c>Water/TechniqueRows018.cs</c> + 泉脉传承链 24 条 <c>Water/TechniqueRows019.cs</c>
    ///   + 同源超能 415 条 <c>Water/TechniqueRows020~031.cs</c>，由 tools/gen_water_126.py 生成
    ///   + 水主·御水 5 条 <c>Water/TechniqueRowsLordWater.cs</c>）
    /// + 雷系样板 18 条（9 条样板超能各 2 条 + 雷主·御雷 2 条 <c>TechniqueRowsThunder.cs</c>），合计 955 条，本类只做合流。
    /// 名册 955 条全部为非领域一般技巧；290 条领域技全部由 <see cref="AbilityDomainRegistry"/> 合成，不在本名册内。"""
new_doc = """    /// 技巧名册合流：火篇 483 条（九律 48 条 + 同源超能 385 条 + 火主·御火 5 条 + 驭火链 45 条 <c>ThunderFire/TechniqueRowsTF*.cs</c>）
    /// + 水篇 499 条（水之九律 55 条 + 泉脉传承链 24 条 + 同源超能 415 条 + 水主·御水 5 条）
    /// + 雷篇 462 条（九律 27 条 + 同源 378 条 + 驭雷链 45 条 + 雷主直控 5 条 + 样板 282..289 共 16 条，其中 282..289 各 2 条 = 16 条），合计 1444 条，本类只做合流。
    /// 名册 1444 条全部为非领域一般技巧；435 条领域技全部由 <see cref="AbilityDomainRegistry"/> 合成，不在本名册内。"""
if old_doc in s:
    s = s.replace(old_doc, new_doc)
open(p, "w", encoding="utf-8", newline="\n").write(s)
print("roster wired")

# 4) 一层主层，雷系按结算与攻击形态绘制，驭火沿用原映射。
FXDIR = os.path.join(REPO, "Code", "Combat", "Fx", "PixelFx")
tf_rows = []
for p0 in tech_plans:
    num = p0["entry"]
    if num >= 427:
        fx = FIRE_FX[((num - 427) * 5 + p0["i"]) % len(FIRE_FX)]
        anchor = "Ground" if p0["pattern"] == "Field" else "Target"
    else:
        fx, anchor = thunder_layer(num, p0["i"], KIND_MAP[p0["kind"]], p0["effect"], p0["pattern"])
    tf_rows.append((p0["id"], "px-tech-" + fx, anchor))
# 确保 id 无重复
assert len({x[0] for x in tf_rows}) == len(tf_rows)
lines = ["using System;", "using System.Collections.Generic;", "",
         "// 性能与移植说明：本文件只放技巧演出的序列表与纯判定，不引 UnityEngine，便于单元测试直接跑。",
         "namespace Code.Combat.Fx.PixelFx", "{",
         "    /// <summary>",
         "    /// 雷系按结算和攻击形态选用演出，驭火保留原映射。由 tools/gen_thunder_fire_145.py 生成。",
         "    /// </summary>",
         "    public static partial class PxTechniqueTable", "    {",
         "        internal static readonly Dictionary<string, PxLayerSpec[]> RowsThunderFire = new Dictionary<string, PxLayerSpec[]>(StringComparer.Ordinal)",
         "        {"]
for tid, fx, anchor in tf_rows:
    lines.append('            { "%s", new[] { new PxLayerSpec("%s", 0f, 1f, 0f, 1f, PxAnchor.%s, true) } },' % (tid, fx, anchor))
lines += ["        };", "    }", "}", ""]
assert len(lines) <= 800, len(lines)
open(os.path.join(FXDIR, "PxTechniqueTable.RowsThunderFire.cs"), "w", encoding="utf-8", newline="\n").write("\n".join(lines))
p = os.path.join(FXDIR, "PxTechniqueTable.cs")
s = open(p, encoding="utf-8").read()
s = s.replace("数据分部：基底 RowsBase1/RowsBase2 + 雷系样板 RowsThunder，在静态构造里合并。", "数据分部：基底 RowsBase1/RowsBase2 + 雷系样板 RowsThunder + 雷系全篇/驭雷/驭火 RowsThunderFire，在静态构造里合并。")
if "in RowsThunderFire) t[kv.Key]" not in s:
    s = s.replace("            foreach (KeyValuePair<string, PxLayerSpec[]> kv in RowsThunder) t[kv.Key] = kv.Value;",
                  "            foreach (KeyValuePair<string, PxLayerSpec[]> kv in RowsThunder) t[kv.Key] = kv.Value;\n            foreach (KeyValuePair<string, PxLayerSpec[]> kv in RowsThunderFire) t[kv.Key] = kv.Value;")
open(p, "w", encoding="utf-8", newline="\n").write(s)
print("fx table written", len(tf_rows))
