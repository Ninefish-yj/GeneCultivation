#!/usr/bin/env python3
"""临时审计：解析 TechniqueRows*.cs 名册块，统计 Kind/EffectKind/前置途径/代价/领域分布。只读，不改源码。"""
import re, sys, glob, collections

ROOT = "/home/user/Doubao/chats/38440491378911746/mod_source/GeneCultivation-git"
files = sorted(glob.glob(ROOT + "/Code/Realm/AbilityCodex/Technique/Fire/TechniqueRows*.cs")
             + glob.glob(ROOT + "/Code/Realm/AbilityCodex/Technique/Water/TechniqueRows*.cs"))

BLOCK = re.compile(r"new TechniqueRow\((.*?)\)\s*[,;]", re.S)
STR = re.compile(r'"([^"]*)"')

def split_args(s):
    # top-level split by comma (no nested parens in these rows)
    out, depth, cur = [], 0, ""
    for ch in s:
        if ch in "([": depth += 1
        elif ch in ")]": depth -= 1
        if ch == "," and depth == 0:
            out.append(cur); cur = ""
        else:
            cur += ch
    out.append(cur)
    return [a.strip() for a in out]

def num(x):
    try: return float(x.rstrip("f"))
    except: return None

rows = []
for f in files:
    text = open(f, encoding="utf-8").read()
    for m in BLOCK.finditer(text):
        args = split_args(m.group(1))
        # args: Id, NameZh, NameEn, DescZh, Kind, RequireEntryId, RequireRealmTier, Tier,
        #       CostKind, CostValue, EffectKind, Pattern, Art, SecondaryArt, Rgb,
        #       Power, Radius, Duration, StatusId, StatusDuration, Cooldown
        def g(i): return args[i] if i < len(args) else ""
        ids = STR.findall(args[0])
        row = {
            "file": f.split("/")[-1],
            "id": ids[0] if ids else "",
            "kind": g(4).replace("TechniqueId.", ""),
            "entry": STR.findall(g(5))[0] if STR.findall(g(5)) else "",
            "tier": g(6), "tierrow": g(7),
            "costkind": g(8).replace("AbilityCostKind.", ""),
            "costval": g(9),
            "effect": g(10).replace("AbilityEffectKind.", ""),
            "pattern": g(11).replace("AbilityFxPattern.", ""),
            "radius": g(16), "duration": g(17), "cooldown": g(20),
            "raw": args,
        }
        rows.append(row)

print("TOTAL rows:", len(rows))
print("\n-- by Kind --")
for k, v in sorted(collections.Counter(r["kind"] for r in rows).items()): print(f"  {k:10} {v}")
print("\n-- by EffectKind --")
for k, v in sorted(collections.Counter(r["effect"] for r in rows).items()): print(f"  {k:10} {v}")
print("\n-- by CostKind --")
for k, v in sorted(collections.Counter(r["costkind"] for r in rows).items()): print(f"  {k:10} {v}")
print("\n-- by Pattern --")
for k, v in sorted(collections.Counter(r["pattern"] for r in rows).items()): print(f"  {k:10} {v}")

# empty entry
empty = [r["id"] for r in rows if not r["entry"]]
print("\nempty RequireEntryId:", len(empty), empty[:20])

# dup ids
dup = [k for k, v in collections.Counter(r["id"] for r in rows).items() if v > 1]
print("duplicate ids:", len(dup), dup[:20])

# domain approximation
NONFIELD = {"tq_tianfen","tq_jinran_ranshenhuozhu","tq_jinran_yunuchenghui","tq_luqing_xiefu",
 "tq_yanlongjiang_tianzhu","tq_jiehui_piaohui","tq_jiehui_liewang","tq_jieyanlinshi_tianlu",
 "tq_wanyan_guiyu","tq_zhongyan_huojin"}
dom = []
for r in rows:
    dur = num(r["duration"]) or 0; rt = num(r["tier"]) or 0
    isdom = (r["kind"] == "Field" and r["pattern"] == "Field" and rt >= 6 and dur > 0
             and r["id"] not in NONFIELD)
    if isdom: dom.append(r["id"])
print("\nroster domain rows:", len(dom))
print("domain ids:", sorted(dom))

# realm tier / tier / radius / cooldown sanity
bad = []
for r in rows:
    rt = num(r["tier"]); trow = num(r["tierrow"]); rad = num(r["radius"]); cd = num(r["cooldown"])
    if rt is None or not (1 <= rt <= 13): bad.append((r["id"], "tier", r["tier"]))
    if trow is None or not (1 <= trow <= 6): bad.append((r["id"], "rowtier", r["tierrow"]))
    if rad is None or not (1.2 <= rad <= 7.0): bad.append((r["id"], "radius", r["radius"]))
    if cd is None or cd < 0: bad.append((r["id"], "cd", r["cooldown"]))
print("\nsanity outliers:", len(bad))
for b in bad[:30]: print("  ", b)

# entries referenced
entries = collections.Counter(r["entry"] for r in rows)
print("\ndistinct RequireEntryId:", len(entries))
# any entry not sprite_?
weird = [e for e in entries if not e.startswith("sprite_")]
print("non-sprite entries:", weird)
