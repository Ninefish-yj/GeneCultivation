#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
单页预览构建：仅「引火·燎刃 · 余温线」一条专属特效。
- 36 帧 PPM -> 160 全帧 PNG（JS 数组，循环播放 + 可点可拖帧条共用同一源）
- 上游 sword-slash.gif 原样内联作并排对照（不评价好坏）
- 不并入 244 库、不出映射表。
"""
import base64
import io
import json
import os
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
FX_DIR = os.path.join(ROOT, "out", "liaoren")
UPSTREAM_GIF = "/home/user/pxwork/mae/gifs/sword-slash.gif"
OUT_HTML = os.path.join(ROOT, "verification", "tech_liaoren.html")

W = 160
FRAMES = 36
FPS = 30


def quantize(img, max_colors=16):
    q = img.quantize(colors=max_colors, method=Image.Quantize.MEDIANCUT)
    return q.convert("RGB")


def png_b64(img, size=None):
    if size:
        img = img.resize(size, Image.Resampling.NEAREST)
    buf = io.BytesIO()
    img.save(buf, format="PNG", optimize=True)
    return base64.b64encode(buf.getvalue()).decode("ascii")


# ---- 36 帧 ----
frames_full = []
frames_thumb = []
for i in range(FRAMES):
    p = os.path.join(FX_DIR, f"f{i:04d}.ppm")
    im = Image.open(p).convert("RGB")
    im = quantize(im)
    frames_full.append(png_b64(im))
    frames_thumb.append(png_b64(im, size=(48, 48)))

# ---- 上游对照 gif ----
with open(UPSTREAM_GIF, "rb") as f:
    upstream_b64 = base64.b64encode(f.read()).decode("ascii")

# ---- 阶段锚点（与类内 _t 分段一致，渲染帧 i 对应 _t≈(i+1)/30）----
stages = [
    {"key": "收束", "range": "0.00–0.10s · 帧 0–2",
     "desc": "从握把起一条 2px 亮橙线，沿刃口向尖端爬，两侧各 1px 暗红外沿，带 8fps 阶梯热抖。"},
    {"key": "划出", "range": "0.10–0.28s · 帧 3–8",
     "desc": "线整体甩出成连续弧，弧半径随刃走；线宽 2px，尾端分出至多 3 处 1px 短划，留暗红焦痕弧。"},
    {"key": "算账", "range": "0.28–0.42s · 帧 9–12",
     "desc": "接触点就地拧成 2.5 圈等角螺线（线径 2px，无外沿）；中心白芯 4px 只亮 1 帧，不大范围爆闪。"},
    {"key": "余温", "range": "0.42–1.20s · 帧 13–35",
     "desc": "螺旋散成至多 4 个 2px 暗红点落地，亮/暗两档呼吸（每 4 帧一亮），末 2 帧同时消失；不拖尾、不留烟。"},
]

colors = [
    {"hex": "#FFFFFF", "name": "冷白", "use": "白芯（仅算账段中心 4px，1 帧）"},
    {"hex": "#FF7A2A", "name": "亮橙", "use": "核心线 2px"},
    {"hex": "#8F2B10", "name": "暗红", "use": "线两侧外沿（收束/划出）、焦痕、余温点"},
    {"hex": "#1A1010", "name": "炭黑", "use": "画布底色 / 剪影压边"},
]

DATA = {
    "id": "px-tech-liaoren",
    "name": "燎刃 · 余温线",
    "frames": frames_full,
    "thumbs": frames_thumb,
    "fps": FPS,
    "upstream": upstream_b64,
    "stages": stages,
    "colors": colors,
}

payload = json.dumps(DATA, ensure_ascii=False, separators=(",", ":"))
# 体积预估
kb = len(payload) / 1024
print(f"embedded payload ~ {kb:.0f} KiB")

HTML = """<!DOCTYPE html>
<html lang="zh-CN">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>引火·燎刃 · 专属特效「余温线」</title>
<style>
  :root{
    --bg:#14100F; --panel:#1E1715; --line:#33261F; --txt:#EDE3DC;
    --dim:#A8938A; --orange:#FF7A2A; --darkred:#8F2B10;
  }
  *{box-sizing:border-box;margin:0;padding:0}
  body{background:var(--bg);color:var(--txt);font-family:system-ui,-apple-system,"Noto Sans SC",sans-serif;padding:20px}
  header{border-bottom:1px solid var(--line);padding-bottom:14px;margin-bottom:18px}
  header h1{font-size:20px;font-weight:700}
  header .meta{color:var(--dim);font-size:13px;margin-top:6px}
  .layout{display:grid;grid-template-columns:300px 1fr;gap:18px;align-items:start}
  @media(max-width:880px){.layout{grid-template-columns:1fr}}
  .strip{display:grid;grid-template-columns:repeat(6,1fr);gap:4px;background:var(--panel);padding:10px;border:1px solid var(--line);border-radius:10px}
  .strip button{aspect-ratio:1/1;background:#0c0908;border:1px solid #2a1f1a;border-radius:4px;padding:0;cursor:pointer;image-rendering:pixelated}
  .strip button.on{border-color:var(--orange);box-shadow:0 0 0 1px var(--orange)}
  .strip button img{width:100%;height:100%;image-rendering:pixelated;display:block}
  .stage-tag{margin-top:10px;font-size:13px;color:var(--dim)}
  .stage-tag b{color:var(--orange)}
  .player{background:var(--panel);border:1px solid var(--line);border-radius:10px;padding:16px;display:flex;flex-direction:column;align-items:center;gap:10px}
  .player img#big{width:min(420px,100%);aspect-ratio:1/1;image-rendering:pixelated;background:#0c0908;border-radius:6px}
  .player .row{display:flex;gap:12px;align-items:center;font-size:13px;color:var(--dim)}
  .player button.ctl{background:#2a1f1a;color:var(--txt);border:1px solid var(--line);border-radius:6px;padding:6px 14px;cursor:pointer}
  .compare{margin-top:18px;display:grid;grid-template-columns:1fr 1fr;gap:16px}
  @media(max-width:880px){.compare{grid-template-columns:1fr}}
  .card{background:var(--panel);border:1px solid var(--line);border-radius:10px;padding:14px}
  .card h3{font-size:15px;margin-bottom:10px}
  .card .vis{display:flex;justify-content:center;align-items:center;min-height:140px}
  .card img{max-width:100%;image-rendering:pixelated}
  .card ul{margin-top:10px;padding-left:18px;font-size:13px;color:var(--dim);line-height:1.7}
  footer{margin-top:22px;border-top:1px solid var(--line);padding-top:16px}
  footer h2{font-size:15px;margin-bottom:12px}
  .stages{display:grid;grid-template-columns:repeat(2,1fr);gap:12px}
  @media(max-width:880px){.stages{grid-template-columns:1fr}}
  .stage{background:var(--panel);border:1px solid var(--line);border-radius:10px;padding:12px}
  .stage h4{font-size:14px;color:var(--orange)}
  .stage .r{font-size:12px;color:var(--dim);margin:3px 0 6px}
  .stage p{font-size:13px;line-height:1.65;color:var(--txt)}
  .swatches{display:flex;flex-wrap:wrap;gap:16px;margin-top:14px}
  .sw{display:flex;align-items:center;gap:8px;font-size:13px;color:var(--dim)}
  .sw i{width:22px;height:22px;border-radius:4px;border:1px solid #44322a;display:inline-block}
  .note{margin-top:14px;font-size:12px;color:var(--dim);line-height:1.6}
</style>
</head>
<body>
<header>
  <h1>引火·燎刃 · 专属特效「一条余温线」</h1>
  <div class="meta">id <span id="fx-id"></span> · 160×160 · 1.2s · 30fps · 36 帧 · 单类程序化实现，不叠加任何现成 fx</div>
</header>

<div class="layout">
  <section class="strip" id="strip" aria-label="帧条"></section>
  <section class="player">
    <img id="big" alt="余温线大屏播放">
    <div class="row">
      <button class="ctl" id="play">暂停</button>
      <span id="counter">帧 0 / 36</span>
      <span class="stage-tag">阶段 <b id="stage-label">—</b></span>
    </div>
  </section>
</div>

<section class="compare">
  <div class="card">
    <h3>本条 · 余温线</h3>
    <div class="vis"><img id="ours-vis" alt="本条"></div>
    <ul>
      <li>视觉主体是一条连续的线：从刀柄爬到刃尖，随刃挥出成弧，接触点拧成螺旋收束。</li>
      <li>核心线 2px 亮橙，收束/划出段两侧各 1px 暗红外沿；螺旋段无外沿。</li>
    </ul>
  </div>
  <div class="card">
    <h3>上游 · sword-slash（pixelfx 移植库）</h3>
    <div class="vis"><img id="up-vis" alt="sword-slash 对照"></div>
    <ul>
      <li>形态是刃形色块：一道劈落的刀刃切口，色块成组出现。</li>
      <li>对照仅列形态差异：我们是连续线，它是刃形色块；不作优劣评价。</li>
    </ul>
  </div>
</section>

<footer>
  <h2>设计母题 · 四阶段</h2>
  <div class="stages" id="stage-list"></div>
  <h2 style="margin-top:18px">配色 · 四档（总色数 ≤16，硬边，无渐变插值，全像素对齐）</h2>
  <div class="swatches" id="swatches"></div>
  <p class="note">本页只放这一条技巧特效；244 条上游库与映射表不在本页。</p>
</footer>

<script>
const D = __DATA__;
document.getElementById("fx-id").textContent = D.id;

const strip = document.getElementById("strip");
const big = document.getElementById("big");
const counter = document.getElementById("counter");
const stageLabel = document.getElementById("stage-label");
const playBtn = document.getElementById("play");
const stageList = document.getElementById("stage-list");
const swatches = document.getElementById("swatches");

// 阶段判定：与类内 _t 分段一致
function stageOf(i){
  const t = (i+1)/D.fps;
  if(t < 0.10) return 0;
  if(t < 0.28) return 1;
  if(t < 0.42) return 2;
  return 3;
}

// 帧条
const buttons = [];
for(let i=0;i<D.thumbs.length;i++){
  const b=document.createElement("button");
  b.innerHTML=`<img src="data:image/png;base64,${D.thumbs[i]}" alt="帧 ${i}">`;
  b.addEventListener("click",()=>select(i,true));
  strip.appendChild(b);
  buttons.push(b);
}

let cur=0, playing=true, timer=null, dragging=false;

function render(){
  big.src=`data:image/png;base64,${D.frames[cur]}`;
  document.getElementById("ours-vis").src=big.src;
  counter.textContent=`帧 ${cur} / ${D.frames.length}`;
  stageLabel.textContent=D.stages[stageOf(cur)].key;
  buttons.forEach((b,idx)=>b.classList.toggle("on",idx===cur));
}

function select(i, pause){
  cur=((i%D.frames.length)+D.frames.length)%D.frames.length;
  if(pause) setPlaying(false);
  render();
}

function setPlaying(p){
  playing=p;
  playBtn.textContent=playing?"暂停":"播放";
  if(playing){
    clearInterval(timer);
    timer=setInterval(()=>{cur=(cur+1)%D.frames.length;render();},1000/D.fps);
  }else{
    clearInterval(timer);
  }
}

playBtn.addEventListener("click",()=>setPlaying(!playing));

// 拖动 scrub：按住帧条左右滑选
strip.addEventListener("pointerdown",e=>{
  dragging=true; strip.setPointerCapture(e.pointerId); scrub(e);
});
strip.addEventListener("pointermove",e=>{ if(dragging) scrub(e); });
strip.addEventListener("pointerup",()=>dragging=false);
function scrub(e){
  const t=e.target.closest("button");
  if(t){ select(buttons.indexOf(t), true); }
}

// 阶段 / 色卡
D.stages.forEach(s=>{
  const el=document.createElement("div");
  el.className="stage";
  el.innerHTML=`<h4>${s.key}</h4><div class="r">${s.range}</div><p>${s.desc}</p>`;
  stageList.appendChild(el);
});
D.colors.forEach(c=>{
  const el=document.createElement("div");
  el.className="sw";
  el.innerHTML=`<i style="background:${c.hex}"></i><span><b>${c.hex}</b> · ${c.name} — ${c.use}</span>`;
  swatches.appendChild(el);
});

document.getElementById("up-vis").src=`data:image/gif;base64,${D.upstream}`;
render();
setPlaying(true);
</script>
</body>
</html>
"""

html = HTML.replace("__DATA__", payload)
os.makedirs(os.path.dirname(OUT_HTML), exist_ok=True)
with open(OUT_HTML, "w", encoding="utf-8") as f:
    f.write(html)

print(f"written {OUT_HTML}  {os.path.getsize(OUT_HTML)/1024:.0f} KiB")
