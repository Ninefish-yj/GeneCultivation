#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
水系 129 条同源超能（sprite_153..272 49 组 120 条 + 驭水链 water_drive sprite_273..281 9 条）全管线生成器。
驭水链的技巧带 "reuseFx": "px-tech-xxx"（不新建特效类，复用 PxTechniqueTable 既有已注册特效）；
其余条目照旧由 fx.* 设计参数生成独立 PxTech* 特效类。

输入：
  - verification/ability/water_spec/roster.json   （总盘名册：id/名/品质/tier/chain，由 gen_water_roster.py 生成）
  - verification/ability/water_spec/batch_*.json  （各组内容规格：条目文案 + 技巧规格，可分批追加）
  - verification/ability/water_spec/water_palettes.json （复用 O~W 冷色族 14 色板）

输出（全部可重复生成，勿手改生成区）：
  1) Code/Realm/AbilityCodex/AbilityCodexData.Element.Water.{F,E,D,CB,ASSS}.cs   条目数据（5 个 partial）
  2) Code/Realm/AbilityCodex/Technique/Water/TechniqueRows020..NNN.cs           技巧行（每文件 36 条）
  3) Code/Combat/Fx/PixelFx/PxTech<Suffix>.cs                                   每条技巧的冷色 PxSkillRecipe 特效类
  4) Code/Combat/Fx/PixelFx/PxDomainSprite153..272.cs                           每条超能的合成领域场（复用 O~W 冷色族）
  5) 各注册文件的 <<WATER_EXTRA_*>> 锚点区段：
       PxTechniqueTable.cs / AbilityDomainRegistry.cs / AbilityIconDb.cs /
       AbilityCodexGenes.Design.cs / AbilityQuality.cs(链显示名) /
       TechniqueRoster.cs(技巧行合流) / AbilityCodexDb.cs(条目 Add)
  6) verification/ability/tech_roster.json 的 water_extra 段

用法：
  python3 tools/gen_water_126.py            # 全量生成（已有 batch 文件覆盖到的条目）
  python3 tools/check_water_spec.py         # 先校验规格是否齐全/合法
"""
import glob
import json
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import check_water_spec as cws  # noqa: E402

REPO = os.path.dirname(HERE)
SPEC_DIR = os.path.join(REPO, "verification", "ability", "water_spec")
ROSTER_PATH = os.path.join(SPEC_DIR, "roster.json")
PAL_PATH = os.path.join(SPEC_DIR, "water_palettes.json")
ENTRY_DIR = os.path.join(REPO, "Code", "Realm", "AbilityCodex")
ROWS_DIR = os.path.join(ENTRY_DIR, "Technique", "Water")
FX_DIR = os.path.join(REPO, "Code", "Combat", "Fx", "PixelFx")
TABLE = os.path.join(FX_DIR, "PxTechniqueTable.cs")
DOMAIN_REG = os.path.join(ENTRY_DIR, "Technique", "AbilityDomainRegistry.cs")
ICON_DB = os.path.join(ENTRY_DIR, "AbilityIconDb.cs")
GENES = os.path.join(ENTRY_DIR, "AbilityCodexGenes.Design.cs")
QUALITY = os.path.join(ENTRY_DIR, "AbilityQuality.cs")
ROSTER_CS = os.path.join(ENTRY_DIR, "Technique", "TechniqueRoster.cs")
CODEX_DB = os.path.join(ENTRY_DIR, "AbilityCodexDb.cs")
ROSTER_JSON = os.path.join(REPO, "verification", "ability", "tech_roster.json")
GEN_MARK = "由 tools/gen_water_126.py 生成"

# ---------------------------------------------------------------- 数值与色板
PAL_DARK = (6, 10, 18)
MOTIF_EXT = {
    "Slash": (1.18, 1.20), "Thrust": (1.08, 0.72), "Projectile": (1.08, 1.62), "Burst": (1.38, 1.25),
    "Shield": (1.12, 1.12), "BuffAura": (1.08, 1.72), "Field": (1.08, 0.62), "Cage": (0.98, 1.32),
    "Chain": (1.08, 1.32), "Beam": (1.12, 0.60), "Wave": (1.12, 1.12), "Dash": (1.30, 1.28),
    "Rain": (0.95, 0.00), "Heal": (1.08, 1.55), "Mark": (0.88, 1.25), "Roar": (1.08, 1.05),
    "Vortex": (1.02, 1.95), "Summon": (0.98, 1.68), "Wall": (1.02, 1.18), "Corona": (1.08, 2.28),
}
ANCHOR_ENUM = {"Self": "PxAnchor.Self", "Target": "PxAnchor.Target", "Ground": "PxAnchor.Ground", "Hand": "PxAnchor.Hand"}


def qindex(quality):
    return ["F", "E", "D", "C", "B", "A", "S", "SS", "SSS"].index(quality)


def qgroup(quality):
    return [0, 0, 0, 1, 1, 2, 2, 3, 3][qindex(quality)]


def canvas_for(quality):
    g = qgroup(quality)
    return [(180, 124, 102), (204, 136, 112), (228, 150, 124), (252, 166, 138)][g]


def hex2rgb(h):
    h = h.strip().lstrip("#")
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))


def rgb2hex(c):
    return "#%02X%02X%02X" % tuple(max(0, min(255, int(round(v)))) for v in c)


def mix(a, b, k):
    return tuple(a[i] + (b[i] - a[i]) * k for i in range(3))


def _cold(c):
    """强制冷色：蓝分量不低于红分量，且红不高于蓝-8。"""
    r, g, b = c
    r, g, b = max(0, min(255, r)), max(0, min(255, g)), max(0, min(255, b))
    r = min(r, max(0, b - 8))
    return (r, g, b)


def make_water_palette(base_hex, mood):
    """cold-first 8 阶：0 最亮 → 7 最暗；所有色保持 B >= R+8（冷色，不偏暖）。"""
    b = hex2rgb(base_hex)
    bright = 0.78 if mood in ("ult", "boon", "heal", "shield") else 0.70
    pal = [
        mix(b, (245, 252, 255), bright + 0.10),
        mix(b, (218, 244, 255), bright - 0.12),
        b,
        mix(b, (26, 74, 122), 0.34),
        mix(b, (14, 44, 82), 0.60),
        mix(b, (8, 22, 44), 0.78),
        mix((8, 14, 24), b, 0.10),
        PAL_DARK,
    ]
    return [rgb2hex(_cold(c)) for c in pal]


def make_spark(pal):
    b = hex2rgb(pal[2])
    return [pal[0], rgb2hex(_cold(mix(b, (190, 240, 255), 0.5))), pal[2],
            rgb2hex(_cold(mix(b, (46, 110, 180), 0.5)))]


def ff(v):
    s = ("%.2f" % float(v)).rstrip("0").rstrip(".")
    if "." not in s:
        s += ".0"
    return s + "f"


def seed_of(eid, sfx, idx):
    h = 17
    for ch in sfx:
        h = (h * 31 + ord(ch)) & 0x7FFFFFFF
    return 1000 + (int(eid.split("_")[1]) * 131 + idx * 37 + h % 97) % 8000


def pascal(sfx):
    return "".join(w.capitalize() for w in sfx.split("_"))


# ---------------------------------------------------------------- 读入
def load_all():
    roster = cws.load_roster()
    batches = cws.load_batches()
    errs, warns, specs = cws.validate(roster, batches, require_full=False)
    if errs:
        print("VALIDATION ERRORS (%d):" % len(errs))
        for x in errs[:80]:
            print(" -", x)
        sys.exit(1)
    for w in warns[:20]:
        print(" WARN:", w)
    return roster, specs


# ---------------------------------------------------------------- 技巧计划与特效
def plan_technique(entry, t):
    quality = entry["quality"]
    W, H, oy = canvas_for(quality)
    ox = W // 2
    fx = dict(t.get("fx") or {})
    motif = fx.get("motif", "Burst")
    variant = int(fx.get("variant", 0)) % 6
    hx, vy = MOTIF_EXT[motif]
    if motif == "Chain" and variant == 4:
        vy = 2.35
    maxr = min((ox - 10) / max(0.1, hx), (oy - 8) / max(0.01, vy) if vy > 0 else 999,
               (W - ox - 10) / max(0.1, hx))
    r_default = [36, 40, 47, 55][qgroup(quality)]  # 复用既有特效（无 fx.* 设计参数）时的默认半径
    rad = max(20.0, min(float(fx.get("radius", r_default)), maxr))
    dur = float(fx.get("dur", 2.2))
    hit_u = float(fx.get("hitU", 0.42))
    spread = float(fx.get("spread", 0.6))
    tilt = float(fx.get("tilt", 0.0))
    count = int(fx.get("count", 8))
    accent = int(fx.get("accent", 1))
    alt = bool(fx.get("alt", False))
    mood = t.get("mood") or ("ult" if int(t.get("tier", 1)) >= 6 else "normal")
    base_rgb = t.get("rgb") or entry["rgb"]
    pal = t.get("pal") or make_water_palette(base_rgb, mood)
    spark = t.get("spark") or make_spark(pal)
    kind = t["kind"]
    pattern = t["pattern"]
    reuse_fx = t.get("reuseFx")
    anchor = t.get("anchor")
    if not anchor:
        if kind in ("Boon", "Mobility"):
            anchor = "Self"
        elif pattern == "Field" or kind == "Field":
            anchor = "Ground"
        else:
            anchor = "Target"
    return {
        "suffix": t["suffix"], "id": "tq_" + t["suffix"],
        "name": t["name"], "nameEn": t.get("nameEn", t["name"]),
        "desc": t.get("desc", ""),
        "kind": kind, "effect": t["effect"], "pattern": pattern,
        "status": t.get("status") or None, "statusDur": float(t.get("statusDur", 0)),
        "cooldown": float(t["cooldown"]), "tier": int(t["tier"]), "realm": int(t["realm"]),
        "cost": t["cost"], "costValue": float(t.get("costValue", 0)),
        "power": float(t["power"]), "radius": float(t["radius"]), "duration": float(t["duration"]),
        "art": t.get("art") or entry["art"], "art2": t.get("art2") or entry["art2"],
        "rgb": base_rgb, "anchor": anchor, "anchor_enum": ANCHOR_ENUM[anchor], "reuse_fx": reuse_fx,
        "role": t.get("role", ""), "motifText": t.get("motif", ""),
        "entry": entry["id"], "entry_name": entry["name"], "chain": entry["chain"],
        "quality": quality,
        "fx": {"motif": motif, "variant": variant, "seed": 0, "w": W, "h": H, "ox": ox, "oy": oy,
               "dur": dur, "hitU": hit_u, "radius": rad, "spread": spread, "tilt": tilt,
               "count": count, "accent": accent, "alt": alt, "pal": pal, "spark": spark},
    }


def emit_fx(plan):
    if plan.get("reuse_fx"):
        return  # 复用既有已注册特效（不新建特效类、不新增特效资源）
    cls = "PxTech" + pascal(plan["suffix"])
    fx = plan["fx"]
    pal = ", ".join('PxColor.Hex("%s")' % c for c in fx["pal"])
    spk = ", ".join('PxColor.Hex("%s")' % c for c in fx["spark"])
    src = '''using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// %s（%s）：%s「%s」的%s。%s
    /// 母题 %s#%d；%s
    /// </summary>
    public sealed class %s : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-%s", "%s", %d, %d, %d, %d, %s, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.%s, %d, %d,
            %s, %s, %s, %s, %s,
            %s, %s, %s, %s, %d,
            new uint[] { %s },
            new uint[] { %s },
            %d, %s);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
''' % (plan["name"], plan["id"], plan["entry"], plan["entry_name"], plan["role"], plan["desc"],
       fx["motif"], fx["variant"], "由 tools/gen_water_126.py 生成",
       cls, plan["suffix"], plan["name"], fx["w"], fx["h"], fx["ox"], fx["oy"], ff(fx["dur"]),
       fx["motif"], fx["variant"], fx["seed"], ff(fx["w"]), ff(fx["h"]), ff(fx["ox"]), ff(fx["oy"]), ff(fx["dur"]),
       ff(fx["hitU"]), ff(fx["radius"]), ff(fx["spread"]), ff(fx["tilt"]), fx["count"],
       pal, spk, fx["accent"], "true" if fx["alt"] else "false")
    path = os.path.join(FX_DIR, cls + ".cs")
    if os.path.exists(path) and GEN_MARK not in open(path, encoding="utf-8").read():
        raise SystemExit("FX class name clash (existing hand-written file): " + path)
    open(path, "w", encoding="utf-8", newline="\n").write(src)


# ---------------------------------------------------------------- 技巧行 / 技巧表 / 名册
def emit_rows(plans):
    # 清掉旧的水系扩展技巧行文件（TechniqueRows020+）
    for old in glob.glob(os.path.join(ROWS_DIR, "TechniqueRows*.cs")):
        m = re.search(r"TechniqueRows(\d+)", old)
        if m and int(m.group(1)) >= 20:
            os.remove(old)
    files = []
    per_file = 36
    for fi in range(0, len(plans), per_file):
        chunk = plans[fi:fi + per_file]
        no = 20 + fi // per_file
        cls = "TechniqueRows%03d" % no
        lines = ["namespace Code.Realm.AbilityCodex", "{",
                 "    /// <summary>",
                 "    /// 水篇 · 同源超能扩展技巧行（第 %d 批，%d 条）：纯数据，不引用 Unity；%s。" % (no - 19, len(chunk), GEN_MARK),
                 "    /// </summary>",
                 "    internal static class " + cls, "    {",
                 "        internal static readonly TechniqueRow[] All =", "        {"]
        for p in chunk:
            desc = p["desc"].replace('"', '\\"')
            status = ('"%s"' % p["status"]) if p["status"] else "null"
            lines.append("            // %s · %s：%s" % (p["role"], p["name"], desc))
            lines.append("            new TechniqueRow(")
            lines.append('                "%s", "%s", "%s",' % (p["id"], p["name"], p["nameEn"]))
            lines.append('                "%s",' % desc)
            lines.append('                TechniqueId.%s, "%s", %d, %d,' % (p["kind"], p["entry"], p["realm"], p["tier"]))
            lines.append("                AbilityCostKind.%s, %s," % (p["cost"], ff(p["costValue"])))
            lines.append("                AbilityEffectKind.%s, AbilityFxPattern.%s," % (p["effect"], p["pattern"]))
            lines.append('                "%s", "%s", 0x%s,' % (p["art"], p["art2"], p["rgb"].lstrip("#").upper()))
            lines.append("                %s, %s, %s," % (ff(p["power"]), ff(p["radius"]), ff(p["duration"])))
            lines.append("                %s, %s, %s)," % (status, ff(p["statusDur"]) if p["status"] else "0f", ff(p["cooldown"])))
            lines.append("")
        if lines[-1] == "":
            lines.pop()
        lines += ["        };", "    }", "}", ""]
        open(os.path.join(ROWS_DIR, cls + ".cs"), "w", encoding="utf-8", newline="\n").write("\n".join(lines))
        files.append(cls)
    return files


def patch_block(path, start_mark, end_mark, body):
    """把 start_mark 与 end_mark 两行之间的生成区段整体替换为 body（保持两者所在行的缩进）。"""
    s = open(path, encoding="utf-8").read()
    a = s.index(start_mark)
    b = s.index(end_mark, a)
    line_start = s.rfind("\n", 0, b) + 1
    indent = s[line_start:b]
    body_clean = body.strip("\n")
    mid = (body_clean + "\n" + indent) if body_clean else indent
    new = s[:a + len(start_mark)] + "\n" + mid + s[b:]
    open(path, "w", encoding="utf-8", newline="\n").write(new)


def emit_table(plans):
    rows = []
    last_chain = None
    for p in plans:
        if p["chain"] != last_chain:
            rows.append("            // ── %s ──" % p["chain"])
            last_chain = p["chain"]
        fx_id = p.get("reuse_fx") or ("px-tech-" + p["suffix"])
        rows.append('            { "%s", new[] { new PxLayerSpec("%s", 0f, 1f, 0f, 1f, %s, true) } },'
                    % (p["id"], fx_id, p["anchor_enum"]))
    body = "\n".join(rows) + "\n"
    # 规范化 start 行文案（幂等）
    s = open(TABLE, encoding="utf-8").read()
    start_line = "// <<WATER_EXTRA_START>> 水系同源超能 153~281 技巧演出（%s，勿手改）" % GEN_MARK
    s = re.sub(r"// <<WATER_EXTRA_START>>[^\n]*", lambda m: start_line, s, count=1)
    open(TABLE, "w", encoding="utf-8", newline="\n").write(s)
    patch_block(TABLE, start_line, "// <<WATER_EXTRA_END>>", body)


def emit_roster_extra(plans, specs):
    d = json.load(open(ROSTER_JSON, encoding="utf-8"))
    by_entry = {}
    for p in plans:
        by_entry.setdefault(p["entry"], []).append(p)
    extra = []
    for eid in sorted(by_entry, key=lambda x: int(x.split("_")[1])):
        e = specs[eid]
        items = []
        for p in by_entry[eid]:
            fx = p["fx"]
            items.append({
                "id": p["id"], "name": p["name"], "nameEn": p["nameEn"], "kind": p["kind"],
                "role": p["role"], "requireEntryId": eid, "requireRealmTier": p["realm"], "tier": p["tier"],
                "cost": {"kind": p["cost"], "value": p["costValue"]},
                "cooldown": p["cooldown"],
                "effect": {"effectKind": p["effect"], "pattern": p["pattern"], "power": p["power"],
                           "radius": p["radius"], "duration": p["duration"],
                           "statusId": p["status"], "statusDuration": p["statusDur"]},
                "motif": p["motifText"] or p["desc"],
                "palette": list(reversed(fx["pal"])),
                "sparks": fx["spark"],
                "phenomenon": p["desc"],
                "fxDesign": {"durationSec": fx["dur"], "fps": 30, "frames": int(round(fx["dur"] * 30)),
                             "motif": fx["motif"], "variant": fx["variant"], "anchor": p["anchor"]},
            })
        # 名册里的条目基本信息
        r = by_id(eid)
        extra.append({"entry": eid, "name": r["name"], "nameEn": r["nameEn"], "chain": r["chain"],
                      "quality": r["quality"], "tier": r["tier"], "techniques": items})
    d["water_extra"] = extra
    d["_note"] = ("56 条火律 + 火系 126 条超能 394 条（extra）+ water_laws 水系九律 55 条 + water_spring 泉脉链 24 条"
                  " + water_extra 水系同源超能 %d 条（%d 组，sprite_153..281：120 条 153..272 + 驭水链 9 条 273..281）"
                  % (sum(len(x["techniques"]) for x in extra), len(extra)))
    d["_status"] = ("approved-450+water55+spring24+waterextra%d"
                    % sum(len(x["techniques"]) for x in extra))
    json.dump(d, open(ROSTER_JSON, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    open(ROSTER_JSON, "a", encoding="utf-8").write("\n")
    return extra


ROSTER_BY_ID = {}


def by_id(eid):
    return ROSTER_BY_ID[eid]


# ---------------------------------------------------------------- 条目 C# 输出
BUCKETS = [("F", ["F"], "ElementWaterF", "F 档"),
           ("E", ["E"], "ElementWaterE", "E 档"),
           ("D", ["D"], "ElementWaterD", "D 档"),
           ("CB", ["C", "B"], "ElementWaterCB", "C~B 档"),
           ("ASSS", ["A", "S", "SS", "SSS"], "ElementWaterASSS", "A~SSS 档")]
BUCKET_FILES = {"F": "AbilityCodexData.Element.Water.F.cs", "E": "AbilityCodexData.Element.Water.E.cs",
                "D": "AbilityCodexData.Element.Water.D.cs", "CB": "AbilityCodexData.Element.Water.CB.cs",
                "ASSS": "AbilityCodexData.Element.Water.ASSS.cs"}


def emit_entries(roster, specs):
    for key, quals, arr, label in BUCKETS:
        rows = [e for e in roster if e["quality"] in quals and e["id"] in specs]
        span = ("%03d~%03d" % (int(rows[0]["id"][-3:]), int(rows[-1]["id"][-3:]))) if rows else "待补"
        lines = ["namespace Code.Realm.AbilityCodex", "{",
                 "    public static partial class AbilityCodexDb", "    {",
                 "        // 水系同源超能·%s（sprite_%s）：%s，保持 partial 拆分控制单文件行数。" % (
                     label, span, GEN_MARK),
                 "        internal static readonly AbilityCodexEntry[] %s =" % arr, "        {"]
        for r in rows:
            s = specs[r["id"]]
            status = ('"%s"' % s["status"]) if s.get("status") else "null"
            lines += [
                "            new AbilityCodexEntry(",
                '                "%s", "%s", "%s", AbilitySeries.Element, %d,' % (r["id"], r["name"], r["nameEn"], r["tier"]),
                "                AbilityCostKind.%s, %s," % (s["costKind"], ff(s["costValue"])),
                "                AbilityEffectKind.%s, AbilityFxPattern.%s," % (s["effectKind"], s["pattern"]),
                '                "%s", "%s", 0x%s,' % (s["art"], s["art2"], s["rgb"].lstrip("#").upper()),
                "                %s, %s, %s," % (ff(s["power"]), ff(s["radius"]), ff(s["duration"])),
                "                %s, %s, false," % (status, ff(s.get("statusDur", 0)) if s.get("status") else "0f"),
                '                "%s",' % s["mech"],
                '                "%s",' % s["scene"],
                '                "%s",' % s["costText"],
                '                "%s",' % s["counter"],
                '                "%s",' % s["note"],
                '                "%s", "%s", "%s"),' % (s["appraisal"], r["quality"], r["chain"]),
            ]
        lines += ["        };", "    }", "}", ""]
        open(os.path.join(ENTRY_DIR, BUCKET_FILES[key]), "w", encoding="utf-8", newline="\n").write("\n".join(lines))


def emit_codex_add():
    lines = ["            Add(ElementWaterF); Add(ElementWaterE); Add(ElementWaterD); Add(ElementWaterCB); Add(ElementWaterASSS);"]
    patch_block(CODEX_DB, "// <<WATER_EXTRA_ADD_START>>", "// <<WATER_EXTRA_ADD_END>>", "\n".join(lines) + "\n")
    s = open(CODEX_DB, encoding="utf-8").read()
    s = re.sub(r"private const int _expectedEntryCount = \d+;", "private const int _expectedEntryCount = 281;", s)
    s = re.sub(r"        // \+ 水主 1 条.*?\n        //   \+ .*?\n        // 共 \d+ 条（.*?）。数量不符只打 Verbose 日志，不阻碍运行。",
               "        // + 水主 1 条（water_lord_01，统辖全水系，品质主宰）+ 同源超能 135 条：泉脉 6 条（water_spring，各自品质 A 级）\n"
               "        //   + 120 条铺量（sprite_153..272，49 组，与火系 126 条同构 F~SSS 金字塔）\n"
               "        //   + 驭水链 9 条（sprite_273..281，water_drive，SSS 九阶长链，由 verification/ability/water_spec 生成并入）。\n"
               "        // 共 281 条（火 136 + 水 145）。数量不符只打 Verbose 日志，不阻碍运行。",
               s, count=1, flags=re.S)
    open(CODEX_DB, "w", encoding="utf-8", newline="\n").write(s)


def emit_icons_and_genes(roster, specs):
    ids = ['            "%s",' % e["id"] for e in roster if e["id"] in specs]
    patch_block(ICON_DB, "// <<WATER_EXTRA_START>>", "// <<WATER_EXTRA_END>>", "\n".join(ids) + "\n")

    g = []
    last_chain = None
    for e in roster:
        if e["id"] not in specs:
            continue
        if e["chain"] != last_chain:
            g.append("                // 水系同源超能 · %s（%s）" % (e["chainZh"], e["chain"]))
            last_chain = e["chain"]
        gi = min(6, max(1, e["tier"]))
        g.append('                { "%s", "gene_ess_water_%d" }, // %s' % (e["id"], gi, e["name"]))
    patch_block(GENES, "// <<WATER_EXTRA_START>>", "// <<WATER_EXTRA_END>>", "\n".join(g) + "\n")


def emit_chain_names(roster):
    seen = []
    for e in roster:
        if e["chain"] not in seen:
            seen.append(e["chain"])
    lines = ['                case "%s": return "%s";' % (e["chain"], e["chainZh"]) for e in roster]
    # dedupe by chain
    out, done = [], set()
    for e in roster:
        if e["chain"] in done:
            continue
        done.add(e["chain"])
        out.append('                case "%s": return "%s";' % (e["chain"], e["chainZh"]))
    patch_block(QUALITY, "// <<WATER_EXTRA_START>>", "// <<WATER_EXTRA_END>>", "\n".join(out) + "\n")


def emit_roster_cs(files):
    lines = ["                %s.All," % f for f in files]
    patch_block(ROSTER_CS, "// <<WATER_EXTRA_START>>", "// <<WATER_EXTRA_END>>", "\n".join(lines) + "\n")


# ---------------------------------------------------------------- 领域（规格 + 领域场）
PAL_BY_Q = {"F": "O", "E": "P", "D": "Q", "C": "R", "B": "S", "A": "T", "S": "U", "SS": "V", "SSS": "W"}
RIMS = ["Ring", "Wave", "Petal", "Triple", "Spike", "Wheel", "Slash", "Rib", "Crack", "Ash", "Bell", "GoldRay", "Pillar8"]
MOTIFS = ["Rings", "Wave", "Lotus", "Vortex", "Meander", "Star", "Strata", "Rain", "Wheel", "Scales", "Feathers",
          "Web", "Pour", "Voids", "Crater", "Bell", "Ash", "Gold", "Slash", "Bone", "Throne", "Glyphs"]
WEATHERS = ["ChaseArcs", "Ripples", "Ripples|Inward", "ChaseArcs|Tide", "Tide|Ripples", "Vortex|Spiral",
            "Inward|Vortex", "Spiral|ChaseArcs", "Tide|Inward", "SkyRain|Tide", "Hidden|Inward",
            "Ripples|ChaseArcs", "Wind|Ripples", "Tide|Spiral", "ChaseArcs|Inward", "Vortex|Ripples",
            "Inward|Hidden", "SkyRain|Ripples", "Tide|ChaseArcs", "Column|Ripples", "TriArcs|Tide",
            "Spiral|Ripples", "Ripples|Inward|Tide", "ChaseArcs|Spiral", "LightRain|Ripples", "Bow|Inward",
            "WheelSpin|Tide", "Pour|Ripples", "Pillars4|Tide", "Pillars8|Inward", "TopFlash|SkyRain", "Wind|Tide"]
RIM_ZH = {"Ring": "细环", "Wave": "连波", "Petal": "莲瓣", "Triple": "三重", "Spike": "星芒", "Wheel": "轮齿",
          "Slash": "斜切", "Rib": "骨脊", "Crack": "裂口", "Ash": "灰堆", "Bell": "钟纹", "GoldRay": "金芒",
          "Pillar8": "八柱"}
MOTIF_ZH = {"Rings": "环纹", "Wave": "水纹", "Lotus": "莲阵", "Vortex": "涡纹", "Meander": "回纹", "Star": "星纹",
            "Strata": "层澜", "Rain": "雨纹", "Wheel": "轮纹", "Scales": "鳞纹", "Feathers": "羽纹", "Web": "网纹",
            "Pour": "泻流", "Voids": "空涡", "Crater": "渊口", "Bell": "钟阵", "Ash": "沉灰", "Gold": "金纹",
            "Slash": "刃纹", "Bone": "骨纹", "Throne": "王座", "Glyphs": "符纹"}
WEATHER_ZH = {"ChaseArcs": "追逐流弧", "Ripples": "环波外推", "Inward": "向心归沉", "Tide": "潮线", "Vortex": "涡旋",
              "Spiral": "回旋", "SkyRain": "天降雨线", "Hidden": "水下暗压", "Wind": "斜风束", "Column": "水柱",
              "TriArcs": "三环逐弧", "LightRain": "光雨内落", "Bow": "万水俯首", "WheelSpin": "轮辐旋转",
              "Pour": "泻流下注", "Pillars4": "四柱拔起", "Pillars8": "八柱环立", "TopFlash": "压顶白闪"}


def _weather_mask(wstr):
    return " | ".join("PxWeather." + w for w in wstr.split("|"))


def domain_plans(roster, specs):
    """为每条超能确定（配色族、主题四段、域名、域半径、徽记）。保证：
    1) (PaletteKey|ThemeTag) 全表唯一；2) DomainNameZh 全表唯一。"""
    s = open(DOMAIN_REG, encoding="utf-8").read()
    used_theme = set()
    used_dom = set()
    for m in re.finditer(r'new AbilityDomainSpec\("[^"]+", "[^"]+", "([^"]+)", "[^"]+", "[^"]+", "[^"]+", \d+, \w+, "([A-Z])", "([^"]+)"', s):
        used_dom.add(m.group(1))
        used_theme.add(m.group(2) + "|" + m.group(3))
    out = {}
    for e in roster:
        if e["id"] not in specs:
            continue
        num = int(e["id"].split("_")[1])
        pal = PAL_BY_Q[e["quality"]]
        qi = qindex(e["quality"])
        # 档内序号
        peers = [x["id"] for x in roster if x["quality"] == e["quality"]]
        idx = peers.index(e["id"])
        h = (num * 2654435761) & 0xFFFFFFFF
        rim_i = (idx * 5 + h % 7) % len(RIMS)
        mot_i = (idx * 7 + (h >> 5) % 11) % len(MOTIFS)
        wea_i = (idx * 3 + (h >> 9) % 13) % len(WEATHERS)
        ground = "Water"
        if e["chain"] in ("water_mud", "water_mire"):
            ground = "Soil"
        elif e["chain"] in ("water_inkstone", "water_moss"):
            ground = "Crack"
        # 冲突则换 motif / weather / rim
        for k in range(600):
            rim = RIMS[(rim_i + k) % len(RIMS)]
            mot = MOTIFS[(mot_i + k * 3) % len(MOTIFS)]
            wea = WEATHERS[(wea_i + k * 5) % len(WEATHERS)]
            tag = "%s/%s/%s/%s" % (rim, mot, wea, ground)
            if (pal + "|" + tag) not in used_theme:
                break
        used_theme.add(pal + "|" + tag)
        dom = e["name"] + "域"
        dom_en = e["nameEn"] + " Field"
        if dom in used_dom:
            dom = e["name"] + "·" + e["chainZh"] + "域"
        k2 = 2
        while dom in used_dom:
            dom = "%s之域%d" % (e["name"], k2); k2 += 1
        used_dom.add(dom)
        radius = 4.76 + 0.16 * qi + ((num * 7) % 5) * 0.04
        radius = max(4.5, min(7.0, radius))
        wzh = "+".join(WEATHER_ZH.get(w, w) for w in wea.split("|"))
        note = "%s：%s盘沿+%s阵纹+%s；%s一脉，水势各异" % (
            e["name"], RIM_ZH.get(rim, rim), MOTIF_ZH.get(mot, mot), wzh, e["chainZh"])
        out[e["id"]] = {"pal": pal, "rim": rim, "motif": mot, "weather": wea, "ground": ground,
                        "tag": tag, "dom": dom, "dom_en": dom_en, "radius": radius, "note": note,
                        "seed": 900 + num}
    return out


def emit_domains(roster, specs):
    dplans = domain_plans(roster, specs)
    palettes = json.load(open(PAL_PATH, encoding="utf-8"))
    reg = []
    for e in roster:
        if e["id"] not in dplans:
            continue
        d = dplans[e["id"]]
        num = int(e["id"].split("_")[1])
        reg.append('                new AbilityDomainSpec("%s", "%s", "%s", "%s", "dm_%s", "px-tech-dm_%s", 6, false, "%s", "%s", "%s", %s),'
                   % (e["id"], e["name"], d["dom"], d["dom_en"], e["id"], e["id"], d["pal"], d["tag"], d["note"], ff(d["radius"])))
        # PxDomainSprite 类
        cols = palettes[d["pal"]]
        pal_src = ", ".join('PxColor.Hex("#%s")' % c for c in cols)
        # 徽记 11×9 字符画（数字/字母 = 色板下标）
        rows = []
        rng = (num * 2654435761) & 0xFFFFFFFF
        for r in range(11):
            row = []
            for c in range(9):
                dx, dy = c - 4, r - 5
                dist = (dx * dx + dy * dy) ** 0.5
                v = (rng >> ((r * 9 + c) % 24)) & 7
                if dist > 4.6 + (v - 3) * 0.55:
                    row.append(".")
                else:
                    ch = "56789ABCD"[(int(dist * 1.7) + v) % 9]
                    row.append(ch)
            rows.append('            "%s",' % "".join(row))
        src = '''using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// %s·%s（px-tech-dm_%s）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「%s」（%s）专属领域；主题：%s
    /// 色族 %s（水系冷色）；盘沿 %s / 阵纹 %s / 底纹 %s；气象 %s。%s。
    /// </summary>
    public sealed class PxDomainSprite%d : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_%s", "%s·%s", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            %s
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return %d; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.%s; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.%s; } }
        protected override PxWeather Weather { get { return %s; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.%s; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
%s
        };
    }
}
''' % (d["dom"], d["dom_en"], e["id"], e["name"], e["id"], d["note"], d["pal"], d["rim"], d["motif"],
       d["ground"], d["weather"], GEN_MARK, num, e["id"], d["dom"], d["dom_en"], pal_src, d["seed"],
       d["rim"], d["motif"], _weather_mask(d["weather"]), d["ground"], "\n".join(rows))
        path = os.path.join(FX_DIR, "PxDomainSprite%d.cs" % num)
        if os.path.exists(path) and GEN_MARK not in open(path, encoding="utf-8").read():
            raise SystemExit("domain class clash: " + path)
        open(path, "w", encoding="utf-8", newline="\n").write(src)
    patch_block(DOMAIN_REG, "// <<WATER_EXTRA_START>>", "// <<WATER_EXTRA_END>>", "\n".join(reg) + "\n")
    return dplans


# ---------------------------------------------------------------- 主流程
def main():
    global ROSTER_BY_ID
    roster, specs = load_all()
    ROSTER_BY_ID = {e["id"]: e for e in roster}
    if not specs:
        print("no batch specs found")
        return 1
    plans = []
    for eid in sorted(specs, key=lambda x: int(x.split("_")[1])):
        e = dict(ROSTER_BY_ID[eid])
        e.update({k: specs[eid][k] for k in ("art", "art2", "rgb")})
        for i, t in enumerate(specs[eid]["techniques"]):
            p = plan_technique(e, t)
            p["fx"]["seed"] = seed_of(eid, p["suffix"], i)
            plans.append(p)

    emit_entries(roster, specs)
    files = emit_rows(plans)
    for p in plans:
        emit_fx(p)
    emit_table(plans)
    emit_roster_extra(plans, specs)
    emit_codex_add()
    emit_icons_and_genes(roster, specs)
    emit_chain_names(roster)
    emit_roster_cs(files)
    dplans = emit_domains(roster, specs)
    json.dump(dplans, open(os.path.join(SPEC_DIR, "_domain_assignments.json"), "w", encoding="utf-8"),
              ensure_ascii=False, indent=1)
    print("water extra: entries=%d techniques=%d rows_files=%d domains=%d"
          % (len(specs), len(plans), len(files), len(dplans)))
    return 0


if __name__ == "__main__":
    sys.exit(main())