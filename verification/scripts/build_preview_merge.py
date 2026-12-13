#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
把引火 001 第一批 6 条设计稿（tech_design_001_yinhuo.json）并入单一合并预览页。
- 不动 TechniqueDb / 运行时；设计稿条目不内联合成 GIF，缩略图渲染时从特效库 DATA.effects 取同条 b64。
- 既有 8 条技巧保留原样，按 实兵 / 早前预览 分组；设计稿 6 条单列一组，徽标区分。
输入：verification/pixel_fx_all.html + verification/ability/tech_design_001_yinhuo.json
输出：回写 verification/pixel_fx_all.html
"""
import json, re, os, html

HERE = os.path.dirname(os.path.abspath(__file__))
VER = os.path.dirname(HERE)
HTML = os.path.join(VER, "pixel_fx_all.html")
DRAFT = os.path.join(VER, "ability", "tech_design_001_yinhuo.json")

ANCHOR = {"hand": "手位 hand", "self": "自身 self", "target": "落点 target", "ground": "地面 ground"}

src = open(HTML, encoding="utf-8").read()
m = re.search(r"const DATA = (\{.*?\});\s*\n", src, re.S)
assert m, "DATA block not found"
DATA = json.loads(m.group(1))
draft = json.load(open(DRAFT, encoding="utf-8"))
eff = DATA["effects"]

# 既有 8 条补分组
for t in DATA["techs"]:
    t["group"] = "live" if t.get("existing") else "preview"

# 草案 6 条转页面记录（演出层元数据从特效库登记信息派生）
def make_record(t):
    layers = []
    for s in t["seq"]:
        e = eff[s["fx"]]
        dur = float(e["dur"])
        layers.append({
            "fx": s["fx"], "name": e["name"], "beat": s["beat"],
            "t": float(s["t"]), "end": round(float(s["t"]) + dur, 2), "dur": round(dur, 2),
            "scale": float(s["scale"]), "hue": float(s["hue"]), "alpha": float(s["alpha"]),
            "anchor": s["anchor"], "role": s["role"], "frames": int(e["frames"]),
        })
    rec = {
        "id": t["id"], "name": t["name"], "name_en": t.get("name_en", ""), "kind": t["kind"],
        "group": "review" if t.get("existing") else "draft",
        "require_entry": t["require_entry"], "require_tier": t["require_tier"],
        "effect": t["effect"], "pattern": t["pattern"], "total": float(t["total"]),
        "role": t.get("role", ""), "layers": layers, "gaps": t.get("gaps", []),
        "cost": {"kind": t["cost"]["kind"], "value": float(t["cost"]["value"])},
        "cooldown": float(t["cooldown"]), "radius": float(t["radius"]),
        "duration": float(t["duration"]), "power": float(t["power"]),
        "status": [t["status"][0], float(t["status"][1])],
    }
    if t.get("note"):
        rec["note"] = t["note"]
    return rec

draft_recs = [make_record(t) for t in draft["techniques"]]
# 顺序：实兵 -> 早前预览 -> 复核（实兵在草案组内）-> 新设计稿
DATA["techs"] = [t for t in DATA["techs"] if t["group"] == "live"] \
              + [t for t in DATA["techs"] if t["group"] == "preview"] \
              + [r for r in draft_recs if r["group"] == "review"] \
              + [r for r in draft_recs if r["group"] == "draft"]

n_live = sum(1 for t in DATA["techs"] if t["group"] == "live")
n_prev = sum(1 for t in DATA["techs"] if t["group"] == "preview")
n_draft = sum(1 for t in DATA["techs"] if t["group"] in ("draft", "review"))
assert len(DATA["techs"]) == n_live + n_prev + n_draft == 14

new_data = "const DATA = " + json.dumps(DATA, ensure_ascii=False, separators=(",", ":")) + ";\n"
src = src[:m.start()] + new_data + src[m.end():]

# ---- 静态文案 ----
src = src.replace("<title>像素特效库 · 244 条 + 火系技巧 8 条</title>",
                  "<title>像素特效库 · 244 条 + 技巧 14 条</title>")
src = src.replace(
    "特效库 244 条（21 类） · 火系技巧 8 条 · 素材全部 base64 内联，0 外链；播放图仅在选中条目时赋值 src，按需解码。",
    "特效库 244 条（21 类） · 技巧 14 条（实兵 4 · 早前预览 4 · 引火设计稿 6） · 素材全部 base64 内联，0 外链；播放图仅在选中条目时赋值 src，按需解码。")
src = src.replace('<button class="tab" id="tab-tech" onclick="switchTab(\'tech\')">技巧设计（8）</button>',
                  '<button class="tab" id="tab-tech" onclick="switchTab(\'tech\')">技巧设计（14）</button>')
src = src.replace(
    '<section id="view-tech" class="hidden"></section>',
    '<section id="view-tech" class="hidden"><nav class="tech-nav" id="tech-nav"></nav><div id="tech-list"></div></section>')
src = src.replace(
    '<li>特效条目数：<b>244</b>（对齐 mae_table.csv 244 条）；技巧条目数：<b>8</b>。</li>',
    f'<li>特效条目数：<b>244</b>（对齐 mae_table.csv 244 条）；技巧条目数：<b>14</b>（实兵 {n_live} / 早前预览 {n_prev} / 设计稿 {n_draft}）；设计稿未落库、不接运行时。</li>')

# ---- CSS 增补 ----
css_add = """
/* 技巧分组 */
.tech-nav { display:flex; flex-wrap:wrap; gap:8px; margin:0 0 14px; }
.tech-nav button.tb.on { color:var(--accent); border-color:var(--accent); }
.badge-draft { color:var(--amber); border-color:var(--amber); border-style:dashed; }
.badge-review { color:var(--accent); border-color:var(--accent); border-style:dashed; }
.thumbs { display:flex; flex-wrap:wrap; gap:6px; margin-top:8px; }
.tech-body img.thumb { width:64px; height:44px; object-fit:cover; image-rendering:pixelated; background:#12100f; border:1px solid var(--line); }
.draft-stage > img:first-child { width:440px; max-width:100%; height:auto; image-rendering:pixelated; background:#12100f; border:1px solid var(--line); }
"""
src = src.replace(".hidden { display:none; }", ".hidden { display:none; }" + css_add)

# ---- 技巧渲染 JS：替换旧 IIFE ----
js_new = r"""
// 技巧分组导航与渲染
const TECH_META = {
  live:    { label: "已落库实兵",       badge: "实兵 · 已落库",     cls: "badge-live"  },
  preview: { label: "早前预览",          badge: "早前预览 · 未落库", cls: "badge-new"   },
  draft:   { label: "引火 · sprite_001 设计稿", badge: "设计稿 · 未落库", cls: "badge-draft" },
  review:  { label: "引火 · sprite_001 设计稿", badge: "实兵 · 草案复核",  cls: "badge-review" }
};
const techState = { group: "__all" };
const ANCHOR_CN = { hand: "手位 hand", self: "自身 self", target: "落点 target", ground: "地面 ground" };

function techGroups() {
  const g = {};
  DATA.techs.forEach(t => { (g[t.group] = g[t.group] || []).push(t); });
  return g;
}

function renderTechNav() {
  const nav = document.getElementById("tech-nav");
  const g = techGroups();
  const navGroups = [["live", "已落库实兵"], ["preview", "早前预览"], ["draft", "引火 · sprite_001 设计稿"]];
  let html = `<button class="tb ${techState.group==="__all"?"on":""}" onclick="pickTechGroup('__all')">全部 ${DATA.techs.length}</button>`;
  for (const [key, label] of navGroups) {
    const keys = key === "draft" ? ["review", "draft"] : [key];
    const n = keys.reduce((s, k) => s + (g[k] ? g[k].length : 0), 0);
    if (!n) continue;
    html += `<button class="tb ${techState.group===key?"on":""}" onclick="pickTechGroup('${key}')">${label}（${n}）</button>`;
  }
  nav.innerHTML = html;
}

function pickTechGroup(k) { techState.group = k; renderTechNav(); renderTechs(); }

function layerRow(L) {
  const anchor = ANCHOR_CN[L.anchor] || L.anchor;
  return `<div class="layer">
    <span class="chip">${L.beat}</span>
    <span><span class="lname">${L.name}</span> <span class="lid">${L.fx}</span></span>
    <span class="lwin">起 ${(+L.t).toFixed(2)}s → 止 ${(+L.end).toFixed(2)}s</span>
    <span class="ltags">${(+L.scale).toFixed(2)}× · hue ${L.hue>0?"+":""}${L.hue}° · α ${(+L.alpha).toFixed(2)} · ${anchor} · ${L.frames}帧</span>
  </div>`;
}

function renderTechs() {
  const wrap = document.getElementById("tech-list");
  const groups = techGroups();
  const keys = techState.group === "__all" ? ["live", "preview", "review", "draft"]
    : techState.group === "draft" ? ["review", "draft"] : [techState.group];
  const sections = [];
  for (const key of keys) {
    for (const t of (groups[key] || [])) {
      const meta = TECH_META[t.group];
      const beatT = {};
      t.layers.forEach(L => (beatT[L.beat] = beatT[L.beat] || []).push(+L.t));
      const beatRows = ["起手", "主体", "命中定帧", "余韵"].filter(b => beatT[b]).map(b =>
        `<div class="r1"><span class="chip">${b}</span><span>${beatT[b].map(x => x.toFixed(2) + "s").join(", ")}</span></div>`).join("");
      const layers = t.layers.map(layerRow).join("");
      const gaps = t.gaps && t.gaps.length ? t.gaps.map(g => `
        <div class="gap">
          <div class="gap-head"><span class="k">缺口</span><span>${g.gap}</span><span class="chip fid-${g.fidelity}">保真度 ${g.fidelity}</span></div>
          <div class="note">近似：${g.approx}</div><div class="note">${g.why}</div>
        </div>`).join("") : '<div class="note">无登记缺口</div>';
      const main = t.layers.find(L => L.role === "main") || t.layers[0];
      let left;
      if (t.b64) {
        left = `<img src="data:image/gif;base64,${t.b64}" alt="${t.name}">`;
      } else {
        const e = DATA.effects[main.fx];
        const thumbs = t.layers.map(L => {
          const le = DATA.effects[L.fx];
          return `<img class="thumb" src="data:image/gif;base64,${le.b64}" title="${L.fx} · ${L.beat}">`;
        }).join("");
        left = `<div class="draft-stage">
          <img src="data:image/gif;base64,${e.b64}" alt="${t.name} · 主形态 ${main.fx}">
          <div class="thumbs">${thumbs}</div>
          <p class="note">设计稿未落库：左为主形态 fx 原图，缩略图逐层取自特效库；合成 GIF 待落库后出。</p>
        </div>`;
      }
      const metaExtra = t.cost ? `
        <div class="note">代价 ${t.cost.kind} ${(+t.cost.value).toFixed(2)} · 冷却 ${(+t.cooldown).toFixed(0)}s · 半径 ${(+t.radius).toFixed(1)} · 留场 ${(+t.duration).toFixed(1)}s${t.status && t.status[0] ? " · 状态 " + t.status[0] + " " + (+t.status[1]).toFixed(1) + "s" : ""}</div>` : "";
      sections.push(`<section class="tech ${t.group}">
        <header class="tech-head">
          <span class="badge ${meta.cls}">${meta.badge}</span><h2>${t.name}</h2><span class="rid">${t.id}</span>
          <span class="rid">类别 ${t.kind}</span>
          <span class="note">效果 ${t.effect} · 形态 ${t.pattern} · 总时长 ${(+t.total).toFixed(2)}s · ${t.layers.length} 层</span>
        </header>
        <div class="tech-body">
          ${left}
          <div class="tinfo">
            ${t.role ? `<div class="block"><h3>定位</h3><div class="note">${t.role}</div></div>` : ""}
            <div class="block"><h3>四拍时间轴</h3>${beatRows}</div>
            <div class="block"><h3>演出层（起 → 止）</h3>${layers}</div>
            <div class="block"><h3>前置门槛</h3>
              <div class="note">RequireEntryId：<span class="rid">${t.require_entry}</span> · 阶级门槛：${t.require_tier}</div>
              ${metaExtra}
            </div>
            <div class="block"><h3>近似度与缺口</h3>${gaps}</div>
            ${t.note ? `<div class="block"><h3>备注</h3><div class="note">${t.note}</div></div>` : ""}
          </div>
        </div>
      </section>`);
    }
  }
  wrap.innerHTML = sections.join("") || '<div class="note">无匹配条目</div>';
}

renderTechNav();
renderTechs();
"""

# 旧 IIFE：从 "// 技巧区渲染" 到 "})();"
old = re.search(r"// 技巧区渲染.*?\}\)\(\);", src, re.S)
assert old, "old tech IIFE not found"
src = src[:old.start()] + js_new.strip() + "\n" + src[old.end():]

# 页尾说明增补
src = src.replace(
    "技巧区 GIF 在进入「技巧设计」标签后按卡片顺序内联于各自 img。",
    "实兵/预览技巧 GIF 内联于各自 img；设计稿条目不内联合成图，缩略图在渲染时从特效库 DATA.effects 取同一条 b64，未落库、不接运行时。")

open(HTML, "w", encoding="utf-8").write(src)
print("techs:", len(DATA["techs"]), "live:", n_live, "preview:", n_prev, "draft:", n_draft)
print("bytes:", os.path.getsize(HTML))
