#!/usr/bin/env python3
"""火系图元审计·提取脚本（只读）。

产出三张关联表：
  1) 火系技巧名册 → PxTechniqueTable 内 fx id → 实现类/文件
  2) 火系九律被动表内 fx id → 实现类/文件
  3) 每条实现类的源码指标（行数、自绘母题关键词、几何/占位关键词、kit/atlas 复用）

用法:
  python3 tools/audit_fire_fx.py --json <out.json> --tsv <out.tsv>
"""
import argparse, glob, json, os, re, collections

ROOT = "/home/user/Doubao/chats/38440491378911746/mod_source/GeneCultivation-git"
PFX = ROOT + "/Code/Combat/Fx/PixelFx"

# ── 1. 火系技巧名册 ──────────────────────────────────────────────────────
ROW_RE = re.compile(
    r'new TechniqueRow\(\s*"([^"]+)"\s*,\s*"([^"]+)"\s*,\s*"[^"]*"\s*,\s*"[^"]*"\s*,\s*'
    r'TechniqueId\.(\w+)\s*,\s*"([^"]+)"', re.S)

def parse_rows(path):
    out = []
    txt = open(path, encoding="utf-8").read()
    for m in ROW_RE.finditer(txt):
        out.append({"id": m.group(1), "name": m.group(2),
                    "kind": m.group(3), "entry": m.group(4),
                    "file": os.path.relpath(path, ROOT)})
    return out

fire_rows = []
for f in sorted(glob.glob(ROOT + "/Code/Realm/AbilityCodex/Technique/Fire/TechniqueRows*.cs")):
    fire_rows += parse_rows(f)

# ── 2. PxTechniqueTable: key -> [fx] ──────────────────────────────────────
TBL = open(ROOT + "/Code/Combat/Fx/PixelFx/PxTechniqueTable.cs", encoding="utf-8").read()
KEY_RE = re.compile(r'\{\s*"(tq_[^"]+)"\s*,\s*new\[\]\s*\{(.*?)\}\s*\}', re.S)
FX_RE = re.compile(r'"(px-tech-[^"]+)"')
table = {}
for m in KEY_RE.finditer(TBL):
    table[m.group(1)] = FX_RE.findall(m.group(2))

# ── 3. Meta id -> class/file ─────────────────────────────────────────────
META_RE = re.compile(r'PxEffectMeta\(\s*"([^"]+)"')
CLASS_RE = re.compile(r'public\s+(?:sealed\s+)?class\s+(Px\w+)')
meta_map = {}   # fx id -> {class, file, lines, text}
for f in sorted(glob.glob(PFX + "/PxTech*.cs")):
    txt = open(f, encoding="utf-8").read()
    mm = META_RE.search(txt)
    cm = CLASS_RE.search(txt)
    if not mm or not cm:
        continue
    meta_map[mm.group(1)] = {
        "cls": cm.group(1),
        "file": os.path.relpath(f, ROOT),
        "lines": txt.count("\n") + 1,
        "text": txt,
    }

# ── 关键词指标 ──────────────────────────────────────────────────────────
MOTIF_KW = ["Flame", "FlameTongue", "FireTongue", "Spike", "Crack", "Ridge", "Bone",
            "Tendril", "Tongue", "Wave", "Ash", "Ember", "Smoke", "Pillar", "Beam",
            "Slash", "Arc", "EmberGather", "Mote", "Phoenix", "Wing", "Seal", "Glyph",
            "Slag", "Magma", "Cinder", "Burn", "Pyre", "Blaze", "Coal", "Torch", "Brazier"]
GEOM_KW = ["Ellipse", "Disc", "Circle", "Spot", "Ring", "Orb", "Glow", "Bubble",
           "Blob", "Round", "CircleSpot", "FillEllipse"]
PLACEHOLDER_KW = ["占位", "placeholder", "TODO", "FIXME", "待补", "未画", "临时"]

def metrics(entry):
    txt = entry["text"]
    return {
        "motif_hits": [k for k in MOTIF_KW if k in txt],
        "geom_hits": [k for k in GEOM_KW if k in txt],
        "placeholder_hits": [k for k in PLACEHOLDER_KW if k in txt],
        "uses_kit": "FamKit" in txt or "SkillKit" in txt,
        "uses_atlas": "Atlas" in entry["cls"] or "Atlas" in txt,
        "uses_png": "PxPng" in txt or "SheetAtlas" in txt,
    }

# ── 4. 合并：火系技巧 → fx ──────────────────────────────────────────────
fire_tech = []
for r in fire_rows:
    fxs = table.get(r["id"], [])
    fx_entries = []
    for fx in fxs:
        e = meta_map.get(fx)
        if e:
            fx_entries.append({"fx": fx, "cls": e["cls"], "file": e["file"],
                               "lines": e["lines"], **metrics(e)})
        else:
            fx_entries.append({"fx": fx, "cls": None, "file": None, "lines": 0,
                               "motif_hits": [], "geom_hits": [], "placeholder_hits": [],
                               "uses_kit": False, "uses_atlas": False, "uses_png": False})
    fire_tech.append({**r, "fx": fx_entries})

# 未在表内 / 未在 meta_map 的散列
unmapped = [r["id"] for r in fire_rows if r["id"] not in table]
orphan_fx = sorted(set(fx for t in fire_tech for fx in [x["fx"] for x in t["fx"]] if fx not in meta_map))

# ── 5. 被动表（火九律） ──────────────────────────────────────────────────
PT = open(ROOT + "/Code/Combat/Fx/PixelFx/PxPassiveFxTable.cs", encoding="utf-8").read()
# 被动表结构另读，先抽出所有 fx 字符串（非 px-tech 的通用 id 另表登记）
passive_fx = sorted(set(re.findall(r'"([a-z][a-z0-9\-]+)"', PT)))

# ── 6. 超能条目（sprite → tag）与领域注册表（sprite → fx） ────────────────
import glob as _glob
codex = {}
fire_files = [f for f in sorted(_glob.glob(ROOT + "/Code/Realm/AbilityCodex/AbilityCodexData.Element*.cs"))
              if "/Water" not in f]
water_files = sorted(_glob.glob(ROOT + "/Code/Realm/AbilityCodex/AbilityCodexData.Element.Water*.cs"))
def _parse_codex(files, tag):
    for f in files:
        txt = open(f, encoding="utf-8").read()
        for m in re.finditer(r'new AbilityCodexEntry\(\s*"(sprite_\d+)"\s*,\s*"([^"]+)"', txt):
            codex[m.group(1)] = {"name": m.group(2), "tag": tag, "file": os.path.relpath(f, ROOT)}
_parse_codex(fire_files, "F")
_parse_codex(water_files, "W")

REG = open(ROOT + "/Code/Realm/AbilityCodex/Technique/AbilityDomainRegistry.cs", encoding="utf-8").read()
reg_re = re.compile(r'new AbilityDomainSpec\(\s*"(sprite_\d+)"\s*,\s*"([^"]+)"\s*,\s*"([^"]+)"\s*,\s*"[^"]*"\s*,\s*"(tq_[^"]+|dm_sprite_\d+)"\s*,\s*"(px-tech-[^"]+)"')
domain_reg = {}
for m in reg_re.finditer(REG):
    domain_reg[m.group(1)] = {"name": m.group(2), "law": m.group(3),
                              "tech": m.group(4), "fx": m.group(5)}

fire_sprites = sorted(s for s, v in codex.items() if v["tag"] == "F")
water_sprites = sorted(s for s, v in codex.items() if v["tag"] == "W")
fire_domain = {s: v for s, v in domain_reg.items() if s in set(fire_sprites)}

report = {
    "fire_techniques": fire_tech,
    "unmapped_in_table": unmapped,
    "orphan_fx_no_meta": orphan_fx,
    "passive_fx_ids": passive_fx,
    "meta_map_count": len(meta_map),
    "fire_row_count": len(fire_rows),
    "table_fx_count": len(set(fx for v in table.values() for fx in v)),
    "codex": codex,
    "fire_sprites": fire_sprites,
    "water_sprites": water_sprites,
    "domain_registry": domain_reg,
    "fire_domain": fire_domain,
}

if __name__ == "__main__":
    ap = argparse.ArgumentParser()
    ap.add_argument("--json", required=True)
    ap.add_argument("--tsv", required=True)
    args = ap.parse_args()
    json.dump(report, open(args.json, "w", encoding="utf-8"), ensure_ascii=False, indent=1)

    fx_users = collections.defaultdict(list)
    for t in fire_tech:
        for x in t["fx"]:
            fx_users[x["fx"]].append(t["id"])

    with open(args.tsv, "w", encoding="utf-8") as fh:
        fh.write("fx\tcls\tfile\tlines\tusers\tmotif\tgeom\tplaceholder\tkit\tatlas\tpng\n")
        for fx, users in sorted(fx_users.items()):
            e = meta_map.get(fx)
            if e:
                m = metrics(e)
                fh.write(f"{fx}\t{e['cls']}\t{e['file']}\t{e['lines']}\t"
                         f"{','.join(users)}\t{','.join(m['motif_hits'])}\t"
                         f"{','.join(m['geom_hits'])}\t{','.join(m['placeholder_hits'])}\t"
                         f"{m['uses_kit']}\t{m['uses_atlas']}\t{m['uses_png']}\n")
            else:
                fh.write(f"{fx}\t?\t?\t0\t{','.join(users)}\t\t\t\t\t\t\n")

    print(f"fire rows: {len(fire_rows)}  table keys: {len(table)}  meta classes: {len(meta_map)}")
    print(f"unique fire fx: {len(fx_users)}  unmapped: {len(unmapped)}  orphan fx: {len(orphan_fx)}")
    print(f"shared fx (>1 user): {sum(1 for u in fx_users.values() if len(u)>1)}")
