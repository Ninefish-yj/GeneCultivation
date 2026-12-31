#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
水系 129 条同源超能内容规格校验器（verification/ability/water_spec/batch_*.json；120 条 153..272 + 驭水链 9 条 273..281）。

技巧可带 `"reuseFx": "px-tech-xxx"`（主超能直控组/驭水链口径：不新建特效类，复用 PxTechniqueTable 已注册
的既有 px-tech-*；此时不再校验新特效的 fx.* 设计参数，改为校验该 id 确实已在 PxTechniqueTable 里注册）。

规格文件结构：
{
  "batch": 1,
  "entries": [
    {
      "entry": "sprite_153",           # 名册 id
      "costKind": "BodyHeat", "costValue": 0.01,
      "effectKind": "Heal", "pattern": "Burst",
      "art": "WaterDew", "art2": "WaterRipple", "rgb": "#7FC8F2",
      "power": 0.55, "radius": 1.4, "duration": 2.5,
      "status": "shield", "statusDur": 3.0,
      "mech": "...", "scene": "...", "costText": "...", "counter": "...", "note": "...",
      "appraisal": "...",             # 15~45 字，全库唯一
      "techniques": [ { ... 技巧规格 ... } ]
    }
  ]
}

用法：
  python3 tools/check_water_spec.py                # 全量校验（要求 129 条全覆盖）
  python3 tools/check_water_spec.py --partial      # 只校验现有批量文件（样板期用）
  python3 tools/check_water_spec.py batch_01.json  # 只校验单个文件（子代理自检用）
"""
import glob
import json
import os
import re
import sys

REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SPEC_DIR = os.path.join(REPO, "verification", "ability", "water_spec")
ROSTER_PATH = os.path.join(SPEC_DIR, "roster.json")

ART = {
    "WaterDew", "WaterRipple", "WaterStream", "WaterMist", "WaterCurrent", "WaterNeedle",
    "WaterTide", "WaterAbyss", "WaterDeluge", "WaterUndertow", "WaterVoidsea",
}
COSTS = {"None", "Health", "Blood", "BodyHeat", "Lifespan", "Memory", "Emotion", "Sense",
         "Environment", "Fate", "Soul", "Sanity", "Time", "Freedom", "Identity"}
EFFECTS = {"Damage", "Dot", "Heal", "Shield", "Buff", "Debuff", "Control", "Summon", "Move",
           "Terrain", "Utility"}
PATTERNS = {"Burst", "Projectile", "Field", "Beam", "Chain", "Slash", "Wave", "Summon", "Attach", "Buff"}
KINDS = {"Melee", "Ranged", "Field", "Summon", "Boon", "Hex", "Mobility", "Oracle"}
STATUS = {"burning", "poisoned", "frozen", "stunned", "slowness", "shield", "rage", "dodge",
          "weakened", "slow", "ds_rooted"}
MOTIFS = {"Slash", "Thrust", "Projectile", "Burst", "Shield", "BuffAura", "Field", "Cage", "Chain",
          "Beam", "Wave", "Dash", "Rain", "Heal", "Mark", "Roar", "Vortex", "Summon", "Wall", "Corona"}
ANCHORS = {"Self", "Target", "Ground", "Hand"}
ROLES = {"普攻起手", "特征技", "变化技", "控制技", "身法技", "护体技", "终结技"}

# 品质 → 每超能技巧条数（与火系 126 条同密度）
TECH_COUNT = {"F": 2, "E": 2, "D": 2, "C": 3, "B": 3, "A": 4, "S": 4, "SS": 5, "SSS": 5}
# 品质 → 该品质档的数值区间（软口径，按火系同档抽样上下浮动）
POWER_RANGE = {
    "F": (0.45, 0.8), "E": (0.5, 1.1), "D": (0.55, 1.25), "C": (0.65, 1.5), "B": (0.7, 1.8),
    "A": (0.75, 2.0), "S": (0.9, 2.3), "SS": (1.8, 2.7), "SSS": (0.8, 3.1),
}

SAFE_TEXT = re.compile(r'^[^\r\n"\\]*$')
FX_TABLE = os.path.join(REPO, "Code", "Combat", "Fx", "PixelFx", "PxTechniqueTable.cs")


def registered_fx_ids():
    """PxTechniqueTable 里已注册的全部 px-tech-* 特效 id（reuseFx 只能指向这里的既有特效）。"""
    s = open(FX_TABLE, encoding="utf-8").read()
    return set(re.findall(r'new PxLayerSpec\("(px-tech-[a-z0-9_]+)"', s))


def load_roster():
    return json.load(open(ROSTER_PATH, encoding="utf-8"))["entries"]


def existing_names():
    """已有 529 条技巧的名字 / id（防撞名）。"""
    ids, names = set(), set()
    d = json.load(open(os.path.join(REPO, "verification", "ability", "tech_roster.json"), encoding="utf-8"))
    for key in ("laws", "extra", "water_laws", "water_spring"):
        for grp in d.get(key, []):
            for t in grp.get("techniques", []):
                ids.add(t.get("id", ""))
                names.add(t.get("name", ""))
    return ids, names


def _is_cold(rgb, margin=8):
    r = int(rgb[1:3], 16); b = int(rgb[5:7], 16)
    return b >= r + margin


def validate(roster, batches, require_full=True, verbose=False):
    """返回 (errors, warnings, merged_entries)。merged_entries: id -> spec（含 techniques）。"""
    errs, warns = [], []
    by_id = {e["id"]: e for e in roster}
    seen_entries = {}
    for b in batches:
        for e in b.get("entries", []):
            eid = e.get("entry", "")
            if eid in seen_entries:
                errs.append("%s 重复出现在多个批次" % eid)
                continue
            seen_entries[eid] = e
            if eid not in by_id:
                errs.append("未知条目 " + eid)
    if require_full:
        missing = [x["id"] for x in roster if x["id"] not in seen_entries]
        if missing:
            errs.append("条目不齐：缺 %d 条（%s ...）" % (len(missing), ",".join(missing[:8])))

    ex_ids, ex_names = existing_names()
    all_names = set(ex_names)
    all_ids = set(ex_ids)
    reg_fx = registered_fx_ids()
    appr_seen = {}

    for eid in sorted(seen_entries, key=lambda x: int(x.split("_")[1]) if x.startswith("sprite_") else 0):
        r = by_id.get(eid)
        if not r:
            continue
        e = seen_entries[eid]
        q = r["quality"]
        if e.get("costKind") not in COSTS:
            errs.append(eid + " costKind " + str(e.get("costKind")))
        if e.get("costKind") == "None":
            if float(e.get("costValue", 0)) != 0:
                errs.append(eid + " costValue 应为 0")
        elif not (0 < float(e.get("costValue", 0)) <= 0.2):
            errs.append(eid + " costValue 应在 (0, 0.2]")
        if e.get("effectKind") not in EFFECTS:
            errs.append(eid + " effectKind " + str(e.get("effectKind")))
        if e.get("pattern") not in PATTERNS or e.get("pattern") == "Field":
            errs.append(eid + " pattern（不得用 Field）：" + str(e.get("pattern")))
        if e.get("art") not in ART or e.get("art2") not in ART:
            errs.append(eid + " art/art2 非法")
        rgb = e.get("rgb", "")
        if not re.match(r"^#[0-9A-Fa-f]{6}$", rgb) or not _is_cold(rgb):
            errs.append(eid + " rgb 应为冷色 #RRGGBB（B >= R+8）：" + rgb)
        lo, hi = POWER_RANGE[q]
        if not (lo - 0.15 <= float(e.get("power", 0)) <= hi + 0.15):
            warns.append("%s power %.2f 越出 %s 档参考区间 [%.2f, %.2f]" % (eid, float(e.get("power", 0)), q, lo, hi))
        if not (1.2 <= float(e.get("radius", 0)) <= 6.5):
            errs.append(eid + " radius " + str(e.get("radius")))
        if not (1.0 <= float(e.get("duration", 0)) <= 12.0):
            errs.append(eid + " duration " + str(e.get("duration")))
        st = e.get("status")
        if st is not None and st != "" and st not in STATUS:
            errs.append(eid + " status " + str(st))
        if st:
            if not (0.5 <= float(e.get("statusDur", 0)) <= 12.0):
                errs.append(eid + " statusDur " + str(e.get("statusDur")))
        for f in ("mech", "scene", "costText", "counter", "note", "appraisal"):
            v = e.get(f, "")
            if not isinstance(v, str) or not v.strip():
                errs.append(eid + " 缺字段 " + f)
            elif not SAFE_TEXT.match(v):
                errs.append(eid + " 字段含非法字符（引号/反斜杠/换行）：" + f)
        if isinstance(e.get("mech"), str) and not (18 <= len(e["mech"]) <= 130):
            errs.append(eid + " mech 长度 %d（应 18~130）" % len(e["mech"]))
        if isinstance(e.get("scene"), str) and not (8 <= len(e["scene"]) <= 70):
            errs.append(eid + " scene 长度 %d（应 8~70）" % len(e["scene"]))
        if isinstance(e.get("costText"), str) and not (1 <= len(e["costText"]) <= 24):
            errs.append(eid + " costText 长度 %d（应 1~24）" % len(e["costText"]))
        if isinstance(e.get("counter"), str) and not (2 <= len(e["counter"]) <= 30):
            errs.append(eid + " counter 长度 %d（应 2~30）" % len(e["counter"]))
        if isinstance(e.get("note"), str) and not (2 <= len(e["note"]) <= 46):
            errs.append(eid + " note 长度 %d（应 2~46）" % len(e["note"]))
        ap = e.get("appraisal", "")
        if isinstance(ap, str):
            if not (15 <= len(ap) <= 45):
                errs.append(eid + " appraisal 长度 %d（应 15~45）" % len(ap))
            if ap in appr_seen and appr_seen[ap] != eid:
                errs.append("%s 与 %s 评语重复：%s" % (eid, appr_seen[ap], ap))
            appr_seen[ap] = eid

        techs = e.get("techniques", [])
        want = TECH_COUNT[q]
        if len(techs) != want:
            errs.append("%s 技巧数 %d，应为 %d（品质 %s）" % (eid, len(techs), want, q))
            continue
        kinds, realms, mot = set(), set(), set()
        t = r["tier"]
        for i, tech in enumerate(techs):
            sfx = tech.get("suffix", "")
            tag = "%s/%s" % (eid, sfx)
            if not re.match(r"^[a-z][a-z0-9_]{2,40}$", sfx):
                errs.append(tag + " suffix 非法"); continue
            tid = "tq_" + sfx
            if tid in all_ids:
                errs.append(tag + " 技巧 id 撞车")
            all_ids.add(tid)
            name = tech.get("name", "")
            if not name:
                errs.append(tag + " 缺 name")
            elif not name.startswith(r["name"] + "·"):
                errs.append(tag + " 技巧名应以「%s·」起头：%s" % (r["name"], name))
            elif not (len(name) <= 14):
                errs.append(tag + " 技巧名过长：" + name)
            if name in all_names:
                errs.append(tag + " 技巧名撞车：" + name)
            all_names.add(name)
            if not tech.get("nameEn") or not SAFE_TEXT.match(tech.get("nameEn", "")):
                errs.append(tag + " 缺/非法 nameEn")
            desc = tech.get("desc", "")
            if not isinstance(desc, str) or not (16 <= len(desc) <= 60) or not SAFE_TEXT.match(desc):
                errs.append(tag + " desc 长度/字符非法：%s" % str(desc)[:30])
            if tech.get("role") not in ROLES:
                errs.append(tag + " role 非法：" + str(tech.get("role")))
            if tech.get("kind") not in KINDS:
                errs.append(tag + " kind 非法：" + str(tech.get("kind")))
            if tech.get("effect") not in EFFECTS:
                errs.append(tag + " effect 非法：" + str(tech.get("effect")))
            pat = tech.get("pattern")
            if pat not in PATTERNS:
                errs.append(tag + " pattern 非法：" + str(pat))
            if tech.get("cost") not in COSTS:
                errs.append(tag + " cost 非法：" + str(tech.get("cost")))
            if tech.get("cost") == "None":
                if float(tech.get("costValue", 0)) != 0:
                    errs.append(tag + " costValue 应为 0")
            elif not (0 < float(tech.get("costValue", 0)) <= 0.5):
                errs.append(tag + " costValue 应在 (0, 0.5]")
            stt = tech.get("status")
            if stt is not None and stt != "" and stt not in STATUS:
                errs.append(tag + " status 非法：" + str(stt))
            if stt and not (0.5 <= float(tech.get("statusDur", 0)) <= 12.0):
                errs.append(tag + " statusDur 非法：" + str(tech.get("statusDur")))
            if not stt and float(tech.get("statusDur", 0)) != 0:
                errs.append(tag + " 无状态时 statusDur 应为 0")
            if int(tech.get("tier", 0)) != min(t, 6):
                errs.append(tag + " tier 应为 %d（条目 tier %d 封顶 6）" % (min(t, 6), t))
            rl = int(tech.get("realm", 0))
            if rl < t or rl > 13:
                errs.append(tag + " realm %d 应 >= 条目 tier %d 且 <= 13" % (rl, t))
            if not (0 <= float(tech.get("cooldown", -1)) <= 24):
                errs.append(tag + " cooldown 非法")
            if not (0.15 <= float(tech.get("power", -1)) <= 3.6):
                errs.append(tag + " power 非法：" + str(tech.get("power")))
            if not (1.2 <= float(tech.get("radius", 0)) <= 7.0):
                errs.append(tag + " radius 非法")
            if not (0.5 <= float(tech.get("duration", 0)) <= 12.0):
                errs.append(tag + " duration 非法")
            trgb = tech.get("rgb", "")
            if not re.match(r"^#[0-9A-Fa-f]{6}$", trgb) or not _is_cold(trgb):
                errs.append(tag + " rgb 应为冷色：" + trgb)
            if tech.get("anchor") and tech["anchor"] not in ANCHORS:
                errs.append(tag + " anchor 非法")
            # 水系技巧不得占真域技行口径：realm>=6 时不得用 Field 形态；效果不得为 Terrain
            if pat == "Field" and rl >= 6:
                errs.append(tag + " realm>=6 时不得用 Field 形态（会占真域技行）")
            if tech.get("effect") == "Terrain":
                errs.append(tag + " 水系技巧 effect 不得用 Terrain")
            reuse = tech.get("reuseFx")
            if reuse is not None:
                # 复用既有已注册特效（不新建特效类）：只校验引用合法、不校验 fx.* 设计参数
                if not isinstance(reuse, str) or reuse not in reg_fx:
                    errs.append(tag + " reuseFx 未在 PxTechniqueTable 注册：" + str(reuse))
                if reuse in mot:
                    errs.append(tag + " 同条目内复用同一特效：" + reuse)
                mot.add(reuse)
            else:
                fx = tech.get("fx") or {}
                if fx.get("motif") not in MOTIFS:
                    errs.append(tag + " fx.motif 非法：" + str(fx.get("motif")))
                if not (0 <= int(fx.get("variant", -1)) <= 5):
                    errs.append(tag + " fx.variant 应为 0..5")
                key = (fx.get("motif"), int(fx.get("variant", 0)))
                if key in mot:
                    errs.append(tag + " 同条目内 fx 母题+变体重复：" + str(key))
                mot.add(key)
                if not (20 <= float(fx.get("radius", 0)) <= 80):
                    errs.append(tag + " fx.radius 应 20..80")
                if not (0.3 <= float(fx.get("spread", 0)) <= 1.5):
                    errs.append(tag + " fx.spread 应 0.3..1.5")
                if not (-25 <= float(fx.get("tilt", 0)) <= 25):
                    errs.append(tag + " fx.tilt 应 -25..25")
                if not (3 <= int(fx.get("count", 0)) <= 16):
                    errs.append(tag + " fx.count 应 3..16")
                if not (0.2 <= float(fx.get("hitU", 0)) <= 0.7):
                    errs.append(tag + " fx.hitU 应 0.2..0.7")
                if not (1.2 <= float(fx.get("dur", 0)) <= 3.6):
                    errs.append(tag + " fx.dur 应 1.2..3.6")
                if not (0 <= int(fx.get("accent", 0)) <= 3):
                    errs.append(tag + " fx.accent 应 0..3")
                if not isinstance(fx.get("alt", False), bool):
                    errs.append(tag + " fx.alt 应为 bool")
            kinds.add(tech.get("kind"))
            realms.add(rl)
        if techs:
            if kinds and len(kinds) < min(3, want):
                errs.append("%s 技巧类型仅 %d 种（应 >= %d）" % (eid, len(kinds), min(3, want)))
            if len(techs) >= 3 and len(realms) < 2:
                errs.append("%s 缺 realm 分层（应 >= 2 个不同 realm）" % eid)
            if int(techs[0].get("realm", 0)) != t:
                errs.append("%s 首条技巧 realm 应为条目 tier %d" % (eid, t))

    return errs, warns, seen_entries


def load_batches(files=None, partial=False):
    if files:
        paths = [os.path.join(SPEC_DIR, f) if not os.path.isabs(f) else f for f in files]
    else:
        paths = sorted(glob.glob(os.path.join(SPEC_DIR, "batch_*.json")))
    batches = []
    for p in paths:
        try:
            d = json.load(open(p, encoding="utf-8"))
        except Exception as ex:
            print("SKIP bad json", os.path.basename(p), ex)
            continue
        if isinstance(d, dict) and "entries" in d:
            batches.append(d)
        elif isinstance(d, dict) and "entry" in d:
            batches.append({"entries": [d]})
        elif isinstance(d, list):
            batches.append({"entries": d})
    return batches


def main():
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    partial = "--partial" in sys.argv
    roster = load_roster()
    batches = load_batches(args or None, partial)
    errs, warns, seen = validate(roster, batches, require_full=not partial and not args)
    print("checked files=%d entries=%d/%d errors=%d warnings=%d"
          % (len(batches), len(seen), len(roster), len(errs), len(warns)))
    for w in warns[:30]:
        print(" WARN:", w)
    for e in errs[:120]:
        print(" ERR :", e)
    return 1 if errs else 0


if __name__ == "__main__":
    sys.exit(main())