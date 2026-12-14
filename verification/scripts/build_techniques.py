#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
技巧特效合集页构建：只收已实现的 px-tech-* 特效，逐条并排上游库类原版对照。
- 帧来自渲染器输出的 PPM（out/<dir>/f*.ppm）；上游对照 gif 原样内联。
- 色板/母题/底子从 tech_roster.json 读；未实现的技巧不入页。
- 不并入 244 库、不出映射表。
"""
import base64
import glob
import io
import json
import os
import subprocess
import tempfile
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ABILITY = os.path.join(ROOT, "verification", "ability")
ROSTER_JSON = os.path.join(ABILITY, "tech_roster.json")
GIF_DIR = "/home/user/pxwork/mae/gifs"
OUT_HTML = os.path.join(ROOT, "verification", "techniques.html")

# 已实现技巧：tq id -> (fx meta id, 帧目录, 上游对照 gif)
IMPLEMENTED = {
    "tq_liaoren": ("px-tech-liaoren", "out/_render2/liaoren", "sword-slash.gif"),
    "tq_liushi": ("px-tech-liushi", "out/_render2/liushi", "fireball.gif"),
    "tq_yinran": ("px-tech-yinran", "out/_render2/yinran", "fire-breath.gif"),
    "tq_tuihuo": ("px-tech-tuihuo", "out/_render2/tuihuo", "poof.gif"),
    "tq_yuwen": ("px-tech-yuwen", "out/_render2/yuwen", "divine-shield.gif"),
    "tq_furan": ("px-tech-furan", "out/_render2/furan", "burning.gif"),
    "tq_yanghuo": ("px-tech-yanghuo", "out/_render2/yanghuo", "campfire.gif"),
    "tq_fenfeng": ("px-tech-fenfeng", "out/_render2/fenfeng", "whirlpool.gif"),
    "tq_ronggu": ("px-tech-ronggu", "out/_render2/ronggu", "thrust.gif"),
    "tq_liaoyuan": ("px-tech-liaoyuan", "out/_render2/liaoyuan", "poison-cloud.gif"),
    "tq_xinhuo": ("px-tech-xinhuo", "out/_render2/xinhuo", "rage.gif"),
    "tq_fentian": ("px-tech-fentian", "out/_render2/fentian", "meteor.gif"),
    "tq_yujin": ("px-tech-yujin", "out/_render2/yujin", "shield-block.gif"),
    "tq_niepan": ("px-tech-niepan", "out/_render2/niepan", "egg-hatch.gif"),
    "tq_zhuohuan": ("px-tech-zhuohuan", "out/_render2/zhuohuan", "fire-ring.gif"),
    "tq_huibu": ("px-tech-huibu", "out/_render2/huibu", "blink-out.gif"),
    "tq_hengsao": ("px-tech-hengsao", "out/_render2/hengsao", "spear-sweep.gif"),
    "tq_fengren": ("px-tech-fengren", "out/_render2/fengren", "claw-swipe.gif"),
    "tq_huozhao": ("px-tech-huozhao", "out/_render2/huozhao", "geyser.gif"),
}


def quantize(img, max_colors=24):
    q = img.quantize(colors=max_colors, method=Image.Quantize.MEDIANCUT)
    return q.convert("RGB")


def png_b64(img, size=None):
    if size:
        img = img.resize(size, Image.Resampling.NEAREST)
    buf = io.BytesIO()
    img.save(buf, format="PNG", optimize=True)
    return base64.b64encode(buf.getvalue()).decode("ascii")


def load_frames(fx_dir):
    """返回 (PPM 路径列表, RGB 帧列表, 缩略 PNG b64 列表)。帧为不透明 RGB，无底透明。"""
    files = sorted(glob.glob(os.path.join(ROOT, fx_dir, "f*.ppm")))
    rgb, thumb = [], []
    for p in files:
        im = Image.open(p).convert("RGB")
        rgb.append(im)
        thumb.append(png_b64(quantize(im), size=(48, 48)))
    return files, rgb, thumb


def encode_gif(src_files, fps, work_dir):
    """ffmpeg 编码无限循环 GIF：保留全部重复持有帧（Pillow 会把相邻同帧合并丢帧）；
    palettegen 自适应 256 色板 + 无抖动，保火焰暖色与暗部，不引入冷蓝。
    返回 (gif bytes, 平均每帧 delay ms)。"""
    pattern = os.path.join(os.path.dirname(src_files[0]), "f%04d.ppm")
    out_path = os.path.join(work_dir, "anim.gif")
    subprocess.run(
        ["ffmpeg", "-y", "-loglevel", "error", "-framerate", str(fps), "-i", pattern,
         "-filter_complex",
         "[0:v]palettegen=stats_mode=single:max_colors=256[pal];"
         "[0:v][pal]paletteuse=dither=none:new=1",
         "-loop", "0", out_path],
        check=True, capture_output=True,
    )
    with open(out_path, "rb") as f:
        return f.read(), round(1000 / fps)


def encode_upstream(src_gif, work_dir):
    """上游对照只看形状与时序：等比缩到宽 160、128 色自适应板，压低合集页内联体积；
    不改动本批特效本身。返回重编码后的 GIF 字节。"""
    out_path = os.path.join(work_dir, "up.gif")
    subprocess.run(
        ["ffmpeg", "-y", "-loglevel", "error", "-i", src_gif,
         "-filter_complex",
         "[0:v]scale=160:-1:flags=neighbor[sc];[sc]split[a][b];"
         "[a]palettegen=stats_mode=single:max_colors=128[pal];"
         "[b][pal]paletteuse=dither=none:new=1",
         "-loop", "0", out_path],
        check=True, capture_output=True,
    )
    with open(out_path, "rb") as f:
        return f.read()


def verify_gif(raw, expect_frames, fps):
    """回读 GIF：帧数一致、loop=0、平均 delay 符合 fps、非首帧死图。
    允许末尾连续回到黑场的持空帧（与底子一致的淡出尾巴），但活动段内不允许夹空帧。"""
    im = Image.open(io.BytesIO(raw))
    assert im.n_frames == expect_frames, f"frames {im.n_frames} != {expect_frames}"
    assert im.info.get("loop", 0) == 0, f"loop={im.info.get('loop')}"
    durs = []
    sigs = []
    boxes = []
    for i in range(im.n_frames):
        im.seek(i)
        frame = im.convert("RGB")
        durs.append(im.info.get("duration"))
        sigs.append(tuple(frame.getdata()))
        boxes.append(frame.getbbox() is not None)
    if not any(boxes):
        raise AssertionError("整段全空")
    first, last = boxes.index(True), len(boxes) - 1 - boxes[::-1].index(True)
    for i in range(first + 1, last):
        if not boxes[i]:
            raise AssertionError(f"活动段内第 {i} 帧为空")
    avg = sum(durs) / len(durs)
    expect = 1000 / fps
    assert abs(avg - expect) <= 5, f"avg delay {avg:.1f}ms != {expect:.1f}ms"
    assert len(set(sigs)) > 1, "GIF 帧间无差异（首帧死图）"
    return im.n_frames, avg


HTML = """<!DOCTYPE html>
<html lang="zh-CN">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>引火途径 · 技巧特效合集</title>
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
  .tabs{display:flex;flex-wrap:wrap;gap:8px;margin-bottom:16px}
  .tabs button{background:var(--panel);color:var(--dim);border:1px solid var(--line);border-radius:8px;padding:8px 14px;cursor:pointer;font-size:13px}
  .tabs button.on{color:var(--orange);border-color:var(--orange)}
  .layout{display:grid;grid-template-columns:300px 1fr;gap:18px;align-items:start}
  @media(max-width:880px){.layout{grid-template-columns:1fr}}
  .strip{display:grid;grid-template-columns:repeat(6,1fr);gap:4px;background:var(--panel);padding:10px;border:1px solid var(--line);border-radius:10px}
  .strip button{aspect-ratio:1/1;background:#0c0908;border:1px solid #2a1f1a;border-radius:4px;padding:0;cursor:pointer;image-rendering:pixelated}
  .strip button.on{border-color:var(--orange);box-shadow:0 0 0 1px var(--orange)}
  .strip button img{width:100%;height:100%;image-rendering:pixelated;display:block}
  .player{background:var(--panel);border:1px solid var(--line);border-radius:10px;padding:16px;display:flex;flex-direction:column;align-items:center;gap:10px}
  .player img#big{width:min(420px,100%);image-rendering:pixelated;background:#0c0908;border-radius:6px}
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
  <h1>引火途径 · 技巧特效合集</h1>
  <div class="meta">逐条复刻上游库类几何、火色重绘；对照列保留上游原版，不作优劣评价。</div>
  <div class="badge">几何复用 · 只换色板，类内不叠多个库 fx</div>
</header>

<nav class="tabs" id="tabs"></nav>

<div class="layout">
  <section class="strip" id="strip" aria-label="帧条"></section>
  <section class="player">
    <img id="big" alt="特效大屏循环播放" src="">
    <div class="row">
      <button class="ctl" id="replay">重播</button>
      <span id="counter"></span>
      <span id="meta-line"></span>
    </div>
  </section>
</div>

<section class="compare">
  <div class="card">
    <h3 id="ours-title"></h3>
    <div class="vis"><img id="ours-vis" alt="本条"></div>
    <ul id="ours-notes"></ul>
  </div>
  <div class="card">
    <h3 id="up-title"></h3>
    <div class="vis"><img id="up-vis" alt="上游对照"></div>
    <ul><li>对照仅展示形状与时序一致、冷暖/色板互换；不作优劣评价。</li></ul>
  </div>
</section>

<footer>
  <h2>配色</h2>
  <div class="swatches" id="swatches"></div>
  <p class="note">本页只收已实现的技巧特效；244 条上游库与映射表不在本页。</p>
</footer>

<script>
const D = __DATA__;
const tabs = document.getElementById("tabs");
const strip = document.getElementById("strip");
const big = document.getElementById("big");
const counter = document.getElementById("counter");
const metaLine = document.getElementById("meta-line");
const replayBtn = document.getElementById("replay");
const oursTitle = document.getElementById("ours-title");
const upTitle = document.getElementById("up-title");
const oursVis = document.getElementById("ours-vis");
const upVis = document.getElementById("up-vis");
const oursNotes = document.getElementById("ours-notes");
const swatches = document.getElementById("swatches");

let cur = 0, dragging = false;
const buttons = [];

function animSrc(){ return `data:image/gif;base64,${D.techs[cur].anim}`; }

function buildStrip(){
  strip.innerHTML = "";
  buttons.length = 0;
  const t = D.techs[cur];
  for(let i=0;i<t.thumbs.length;i++){
    const b=document.createElement("button");
    b.innerHTML=`<img src="data:image/png;base64,${t.thumbs[i]}" alt="帧 ${i}">`;
    b.addEventListener("click",()=>{ buttons.forEach(x=>x.classList.remove("on")); b.classList.add("on"); });
    strip.appendChild(b);
    buttons.push(b);
  }
}

function render(){
  const t = D.techs[cur];
  const src = animSrc();
  big.src = src;
  oursVis.src = src;
  upVis.src = `data:image/gif;base64,${t.upstream}`;
  counter.textContent = `共 ${t.frameCount} 帧 · 原生循环`;
  metaLine.textContent = `${t.durationSec}s · ${t.fps}fps · 底子 ${t.baseFx}（${t.matchLevel}）`;
  oursTitle.textContent = `本条 · ${t.name} ${t.nameEn}`;
  upTitle.textContent = `上游 · ${t.baseFx} 原版`;
  oursNotes.innerHTML = "";
  const notes = [t.diff];
  if(t.missing) notes.push("缺几何：" + t.missing);
  notes.push("母题：" + t.motif);
  notes.forEach(n=>{ const li=document.createElement("li"); li.textContent=n; oursNotes.appendChild(li); });
  swatches.innerHTML = "";
  t.palette.concat(t.sparks).forEach(h=>{
    const el=document.createElement("div");
    el.className="sw";
    el.innerHTML=`<i style="background:${h}"></i><span><b>${h}</b></span>`;
    swatches.appendChild(el);
  });
}

function replay(){
  const src = animSrc();
  big.src = ""; oursVis.src = "";
  requestAnimationFrame(()=>{ big.src = src; oursVis.src = src; });
}

D.techs.forEach((t,i)=>{
  const b=document.createElement("button");
  b.textContent=`${t.name} · ${t.id}`;
  b.addEventListener("click",()=>{
    cur=i; buildStrip(); render();
    [...tabs.children].forEach((x,k)=>x.classList.toggle("on",k===i));
  });
  tabs.appendChild(b);
  if(i===0) b.classList.add("on");
});

strip.addEventListener("pointerdown",e=>{dragging=true;strip.setPointerCapture(e.pointerId);tap(e);});
strip.addEventListener("pointermove",e=>{if(dragging)tap(e);});
strip.addEventListener("pointerup",()=>dragging=false);
function tap(e){const t=e.target.closest("button");if(t){buttons.forEach(x=>x.classList.remove("on"));t.classList.add("on");}}

replayBtn.addEventListener("click",replay);
buildStrip(); render();
</script>
</body>
</html>
"""


def main():
    with open(ROSTER_JSON, encoding="utf-8") as f:
        roster = json.load(f)

    techs = []
    for law in roster["laws"]:
        for t in law["techniques"]:
            if t["id"] not in IMPLEMENTED:
                continue
            fx_id, fx_dir, gif = IMPLEMENTED[t["id"]]
            src_files, rgb, thumbs = load_frames(fx_dir)
            d = t["fxDesign"]
            with tempfile.TemporaryDirectory() as work_dir:
                raw, delay = encode_gif(src_files, d["fps"], work_dir)
                n, avg_delay = verify_gif(raw, len(rgb), d["fps"])
                gif_path = os.path.join(GIF_DIR, gif)
                up_raw = encode_upstream(gif_path, work_dir)
            gif_b64 = base64.b64encode(up_raw).decode("ascii")
            print(f"  {t['id']}: GIF {n} 帧 · 均 {avg_delay:.1f}ms/帧 · {len(raw)/1024:.0f} KiB")
            techs.append({
                "fxId": fx_id,
                "id": t["id"],
                "name": t["name"],
                "nameEn": t["nameEn"],
                "role": t["role"],
                "law": law["name"],
                "motif": t["motif"],
                "baseFx": t["fx"]["baseFx"],
                "matchLevel": t["fx"]["matchLevel"],
                "diff": t["fx"]["diff"],
                "missing": t["fx"]["missingGeometry"],
                "palette": t["palette"],
                "sparks": t["sparks"],
                "durationSec": d["durationSec"],
                "fps": d["fps"],
                "frameCount": n,
                "avgDelayMs": round(avg_delay, 1),
                "anim": base64.b64encode(raw).decode("ascii"),
                "thumbs": thumbs,
                "upstream": gif_b64,
            })

    if not techs:
        raise SystemExit("no implemented techniques")

    payload = json.dumps({"techs": techs}, ensure_ascii=False, separators=(",", ":"))
    print(f"techniques: {len(techs)} · payload ~ {len(payload)/1024:.0f} KiB")
    html = HTML.replace("__DATA__", payload)
    os.makedirs(os.path.dirname(OUT_HTML), exist_ok=True)
    with open(OUT_HTML, "w", encoding="utf-8") as f:
        f.write(html)
    print(f"written {OUT_HTML}  {os.path.getsize(OUT_HTML)/1024:.0f} KiB")


if __name__ == "__main__":
    main()
