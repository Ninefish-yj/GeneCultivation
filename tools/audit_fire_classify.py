#!/usr/bin/env python3
"""火系图元静态分类器（只读）。对每条火系 fx 提取绘制动作，按母题词 vs 裸几何词打标。

分类倾向：
  motif  : 含自绘母题动词（Stick 笔画/焰舌/余烬/裂纹/光束/弧/多角形…）
  bare   : 仅椭圆/圆盘/光斑/矩形/纯色块等裸几何叠加，无母题造型
  recipe : 委托 PxSkillRecipe（母题在 PxSkillKit）
  domain : 委托 PxTechDomainField（母题在领域基类）
"""
import json, os, re, glob, collections

ROOT = "/home/user/Doubao/chats/38440491378911746/mod_source/GeneCultivation-git"
PFX = ROOT + "/Code/Combat/Fx/PixelFx"
d = json.load(open(ROOT + "/docs/audit_fire/fire_fx.json", encoding="utf-8"))

MOTIF = ["Stick.Crescent", "Stick.Line", "Stick.Seg", "Stick.Rays", "Stick.SpeedLines",
         "Stick.Impact", "Stick.Ring", "Stick.Spark", "FlameBrush.Tongue", "FlameBrush",
         "EmberBrush.Ember", "EmberBrush", "CharBrush.Cracks", "CharBrush.Patch", "CharBrush",
         "ShardFan", "SparkFan", "Poly", "Beam", "Arc", "Wave", "Tendril", "Bone", "Rib",
         "Crack", "Slash", "Arrow", "ArrowShot", "Claw", "Whip", "Vine", "Tornado",
         "Phoenix", "Wing", "Leaf", "Petal", "Spike", "Wall", "Web", "Rib", "Veins",
         "PxBrushAsh", "PxBrushBlood", "PxBrushGust", "PxBrushSlag", "PxBrushWildfire",
         "PxCharBrush", "PxEmberBrush", "PxFlameBrush", "PxTechFamKit", "PxFireAtlas",
         "PxCritterLib", "PxMovesLib", "PxImpactsLib", "PxSpawnLib", "PxFireLib",
         "PxShadowLib", "PxNatureLib", "PxIceLib", "PxLightningLib", "PxArcaneLib",
         "PxHolyLib", "PxStatusLib", "PxWaterLib", "PxMixedDraw", "PxTechHuibuAtlas",
         "PxFireAtlas", "SheetAtlas", "PxPng"]
BARE = ["Ellipse", "Disc", "Circle", "Glow", "Rect", "Solid", "Spot", "Blob", "Bubble"]
META_RE = re.compile(r'PxEffectMeta\(\s*"([^"]+)"')

def classify_file(rel):
    path = os.path.join(ROOT, rel)
    txt = open(path, encoding="utf-8").read()
    if "PxSkillRecipe" in txt:
        return "recipe", [], [], txt
    if ": PxTechDomainField" in txt:
        return "domain", [], [], txt
    body_parts = []
    for m in re.finditer(r'public void (Draw|DrawBack)\([^)]*\)\s*\{', txt):
        body_parts.append(txt[m.start():m.start()+4000])
    body = "\n".join(body_parts) if body_parts else txt
    motif = [k for k in MOTIF if k in txt]
    bare = [k for k in BARE if k in body]
    return ("motif" if motif else "bare"), motif, bare, txt

rows = []
fx_seen = {}
for t in d["fire_techniques"]:
    for x in t["fx"]:
        fx_seen[x["fx"]] = x

for fx, x in sorted(fx_seen.items()):
    if not x["file"]:
        rows.append({"fx": fx, "cls": "?", "verdict": "no-meta", "motif": [], "bare": [],
                     "file": None, "lines": 0, "users": [t["id"] for t in d["fire_techniques"] if any(y["fx"]==fx for y in t["fx"])]})
        continue
    verdict, motif, bare, txt = classify_file(x["file"])
    rows.append({"fx": fx, "cls": x["cls"], "verdict": verdict, "motif": motif, "bare": bare,
                 "file": x["file"], "lines": x["lines"],
                 "users": [t["id"] for t in d["fire_techniques"] if any(y["fx"]==fx for y in t["fx"])]})

verdict_count = collections.Counter(r["verdict"] for r in rows)
print("unique fx:", len(rows), dict(verdict_count))
bare = [r for r in rows if r["verdict"] == "bare"]
print("\n== bare 候选（无母题词）:", len(bare))
for r in sorted(bare, key=lambda r: r["lines"]):
    print(f"  {r['lines']:4d} {r['fx']:38s} {r['cls']:28s} bare={','.join(r['bare'])}")

# ── 领域合成盘 PxDomainSprite*.cs（registry fx） ──────────────────────────
domain_rows = []
for f in sorted(glob.glob(PFX + "/PxDomainSprite*.cs")):
    txt = open(f, encoding="utf-8").read()
    m = META_RE.search(txt)
    if not m: continue
    domain_rows.append({"fx": m.group(1), "verdict": "domain",
                        "file": os.path.relpath(f, ROOT), "lines": txt.count("\n") + 1,
                        "motif": [], "bare": [], "users": []})

# ── 被动 fx（火九律表槽位） ──────────────────────────────────────────────
PASSIVE = ["ember-motes", "ember-flick", "ember-return", "fire-ring", "burning",
           "dust-gust", "dust-ring", "magma-drop", "magma-crack", "fracture-red",
           "fire-seed", "heart-core", "inner-burn", "flame-pillar", "fire-burst",
           "ash-shell", "ember-gather", "heal", "flame-curl", "phoenix-wings",
           "fireflies", "dissolve-burn", "energy-core", "divine-shield",
           "fire-core", "fire-shield", "law-seal"]
pmap = {}
for f in sorted(glob.glob(PFX + "/Px*.cs")):
    txt = open(f, encoding="utf-8").read()
    for m in META_RE.finditer(txt):
        pmap[m.group(1)] = f
passive_rows = []
for fx in PASSIVE:
    f = pmap.get(fx)
    if f is None:
        passive_rows.append({"fx": fx, "verdict": "no-meta", "file": None, "lines": 0,
                             "motif": [], "bare": [], "users": ["passive-table"]})
        continue
    txt = open(f, encoding="utf-8").read()
    motif = [k for k in MOTIF if k in txt]
    verdict = "motif" if motif else "bare"
    passive_rows.append({"fx": fx, "verdict": verdict, "file": os.path.relpath(f, ROOT),
                         "lines": txt.count("\n") + 1, "motif": motif, "bare": [],
                         "users": ["passive-table"]})

json.dump({"techniques": rows, "domains": domain_rows, "passives": passive_rows},
          open(ROOT + "/docs/audit_fire/fire_classify.json", "w", encoding="utf-8"),
          ensure_ascii=False, indent=1)

print("\npassive:", len(passive_rows), dict(collections.Counter(r["verdict"] for r in passive_rows)))
print("domain sprites:", len(domain_rows))
