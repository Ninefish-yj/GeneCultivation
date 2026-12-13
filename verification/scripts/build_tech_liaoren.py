#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
单页预览构建：仅「引火·燎刃 · 燎刃·火斩」一条专属特效。
- 几何 / Swing 参数 / 粒子数与速度 / 帧结构 / 时长逐字复用上游 sword-slash，仅主色板换火色。
- 渲染帧 PPM -> PNG（JS 数组，循环播放 + 可点可拖帧条共用同一源）。
- 上游 sword-slash.gif 原样内联作并排对照（不评价好坏）。
- 不并入 244 库、不出映射表。
"""
import base64
import io
import json
import os
import glob
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
FX_DIR = os.path.join(ROOT, "out", "liaoren")
UPSTREAM_GIF = "/home/user/pxwork/mae/gifs/sword-slash.gif"
OUT_HTML = os.path.join(ROOT, "verification", "tech_liaoren.html")

FPS = 30


def quantize(img, max_colors=24):
    q = img.quantize(colors=max_colors, method=Image.Quantize.MEDIANCUT)
    return q.convert("RGB")


def png_b64(img, size=None):
    if size:
        img = img.resize(size, Image.Resampling.NEAREST)
    buf = io.BytesIO()
    img.save(buf, format="PNG", optimize=True)
    return base64.b64encode(buf.getvalue()).decode("ascii")


# ---- 渲染帧（按实际帧数读取，不硬编码）----
frame_files = sorted(glob.glob(os.path.join(FX_DIR, "f*.ppm")))
if not frame_files:
    raise SystemExit(f"no frames in {FX_DIR}")

frames_full = []
frames_thumb = []
for p in frame_files:
    im = Image.open(p).convert("RGB")
    w, h = im.size
    im = quantize(im)
    frames_full.append(png_b64(im))
    frames_thumb.append(png_b64(im, size=(48, 48)))

# ---- 上游对照 gif ----
with open(UPSTREAM_GIF, "rb") as f:
    upstream_b64 = base64.b64encode(f.read()).decode("ascii")

# ---- 色板：主色 7 档（刃背最深 -> 白芯最亮）+ 火星 4 档（沿用上游未动）----
palette = [
    {"hex": "#3A1008", "name": "焦炭红", "use": "主色板 · 刃背最深档"},
    {"hex": "#8F2B10", "name": "暗红",   "use": "主色板 · 次深档"},
    {"hex": "#C83E12", "name": "赤红",   "use": "主色板 · 中深色"},
    {"hex": "#FF7A2A", "name": "亮橙",   "use": "主色板 · 锋口亮档"},
    {"hex": "#FFB05A", "name": "暖黄",   "use": "主色板 · 中亮档"},
    {"hex": "#FFE8C0", "name": "近白暖", "use": "主色板 · 近白档"},
    {"hex": "#FFFFFF", "name": "白芯",   "use": "主色板 · 最亮档"},
    {"hex": "#fff3a6", "name": "火星黄白", "use": "火星粒子板（上游原样保留）"},
    {"hex": "#ffe26b", "name": "火星黄",   "use": "火星粒子板（上游原样保留）"},
    {"hex": "#ff8a2a", "name": "火星橙",   "use": "火星粒子板（上游原样保留）"},
    {"hex": "#f2561d", "name": "火星红",   "use": "火星粒子板（上游原样保留）"},
]

DATA = {
    "id": "px-tech-liaoren",
    "name": "燎刃·火斩",
    "canvas": [w, h],
    "frames": frames_full,
    "thumbs": frames_thumb,
    "fps": FPS,
    "upstream": upstream_b64,
    "palette": palette,
}

payload = json.dumps(DATA, ensure_ascii=False, separators=(",", ":"))
print(f"embedded payload ~ {len(payload) / 1024:.0f} KiB · {len(frames_full)} 帧")

HTML = """<!DOCTYPE html>
<html lang="zh-CN">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>引火·燎刃 · 专属特效「火斩」</title>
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
  .badge{display:inline-block;margin-top:8px;padding:3px 10px;border:1px solid var(--orange);border-radius:6px;color:var(--orange);font-size:12px}
  .layout{display:grid;grid-template-columns:300px 1fr;gap:18px;align-items:start}
  @media(max-width:880px){.layout{grid-template-columns:1fr}}
  .strip{display:grid;grid-template-columns:repeat(6,1fr);gap:4px;background:var(--panel);padding:10px;border:1px solid var(--line);border-radius:10px}
  .strip button{aspect-ratio:1/1;background:#0c0908;border:1px solid #2a1f1a;border-radius:4px;padding:0;cursor:pointer;image-rendering:pixelated}
  .strip button.on{border-color:var(--orange);box-shadow:0 0 0 1px var(--orange)}
  .strip button img{width:100%;height:100%;image-rendering:pixelated;display:block}
  .player{background:var(--panel);border:1px solid var(--line);border-radius:10px;padding:16px;display:flex;flex-direction:column;align-items:center;gap:10px}
  .player img#big{width:min(420px,100%);aspect-ratio:136/104;image-rendering:pixelated;background:#0c0908;border-radius:6px}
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
  .swatches{display:flex;flex-wrap:wrap;gap:16px;margin-top:14px}
  .sw{display:flex;align-items:center;gap:8px;font-size:13px;color:var(--dim)}
  .sw i{width:22px;height:22px;border-radius:4px;border:1px solid #44322a;display:inline-block}
  .note{margin-top:14px;font-size:12px;color:var(--dim);line-height:1.6}
</style>
</head>
<body>
<header>
  <h1>引火·燎刃 · 专属特效「燎刃·火斩」</h1>
  <div class="meta">id <span id="fx-id"></span> · 136×104 · 原点 (44, 92) · 0.75s · 30fps · <span id="frame-count"></span> 帧 · ground 底</div>
  <div class="badge">基于 sword-slash 几何、火色重绘</div>
</header>

<div class="layout">
  <section class="strip" id="strip" aria-label="帧条"></section>
  <section class="player">
    <img id="big" alt="火斩大屏播放">
    <div class="row">
      <button class="ctl" id="play">暂停</button>
      <span id="counter">帧 0</span>
    </div>
  </section>
</div>

<section class="compare">
  <div class="card">
    <h3>本条 · 燎刃·火斩（sword-slash 几何复刻，火色重绘）</h3>
    <div class="vis"><img id="ours-vis" alt="本条"></div>
    <ul>
      <li>月牙形状、挥出时序、粒子数与速度、帧结构与时长逐字复用上游 sword-slash；类内除色板与命名外不含自定义图元逻辑。</li>
      <li>仅主色板 7 档由蓝白冷色换成火色（焦炭红→白芯）；火星粒子色板原样保留。</li>
    </ul>
  </div>
  <div class="card">
    <h3>上游 · sword-slash（pixelfx 移植库 · 原蓝白版）</h3>
    <div class="vis"><img id="up-vis" alt="sword-slash 对照"></div>
    <ul>
      <li>对照仅展示形状与时序一致、冷暖互换；不作优劣评价。</li>
    </ul>
  </div>
</section>

<footer>
  <h2>配色 · 主色 7 档 + 火星 4 档</h2>
  <div class="swatches" id="swatches"></div>
  <p class="note">本页只放这一条技巧特效；244 条上游库与映射表不在本页。</p>
</footer>

<script>
const D = __DATA__;
document.getElementById("fx-id").textContent = D.id;
document.getElementById("frame-count").textContent = D.frames.length;

const strip = document.getElementById("strip");
const big = document.getElementById("big");
const counter = document.getElementById("counter");
const playBtn = document.getElementById("play");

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

strip.addEventListener("pointerdown",e=>{
  dragging=true; strip.setPointerCapture(e.pointerId); scrub(e);
});
strip.addEventListener("pointermove",e=>{ if(dragging) scrub(e); });
strip.addEventListener("pointerup",()=>dragging=false);
function scrub(e){
  const t=e.target.closest("button");
  if(t){ select(buttons.indexOf(t), true); }
}

D.palette.forEach(c=>{
  const el=document.createElement("div");
  el.className="sw";
  el.innerHTML=`<i style="background:${c.hex}"></i><span><b>${c.hex}</b> · ${c.name} — ${c.use}</span>`;
  document.getElementById("swatches").appendChild(el);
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

print(f"written {OUT_HTML}  {os.path.getsize(OUT_HTML) / 1024:.0f} KiB")
