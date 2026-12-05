# -*- coding: utf-8 -*-
"""
#452 领域卢恩法阵离线样板生成器
从 inscription_table.json 取 12 系样本（真实 Futhorc runes），内联 Noto Runic 字体，
生成自包含 HTML：同心环 + 外环符文带 + 内接多边形/星芒/辐条 + 方位节点 + 中心印 + 氛围。
仅程序化几何与对照表实拼卢恩，不照搬参考图外文/篆体/现成 MOD 符号。
"""
import json, base64, os

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
TABLE = os.path.join(ROOT, "inscription", "inscription_table.json")
FONT = os.path.join(HERE, "fonts", "NotoSansRunic-Regular.ttf")
OUT = os.path.join(HERE, "rune-circle-preview.html")

RANGES = [
    ("element",    "元素", 1,   33,  "#FF7A1F", "star6"),
    ("therian",    "兽化", 34,  66,  "#C98A4B", "spokes3"),
    ("somatic",    "躯体", 67,  99,  "#9FB4C7", "poly4"),
    ("perceptual", "感知", 100, 132, "#6FD3A7", "spokes6"),
    ("mental",     "心智", 133, 165, "#B07CFF", "poly6"),
    ("spatial",    "空间", 166, 198, "#5EC8E0", "poly4"),
    ("temporal",   "时间", 199, 231, "#E0C060", "spokes8"),
    ("vital",      "生命", 232, 264, "#7ED08A", "poly6"),
    ("mortal",     "死亡", 265, 297, "#8A9BB0", "star3"),
    ("fatal",      "命运", 298, 330, "#C07FE8", "star8"),
    ("machine",    "机械", 331, 363, "#9AA3AD", "spokes12"),
    ("conceptual", "概念", 364, 396, "#D8D2E8", "poly8"),
]

def load_samples():
    d = json.load(open(TABLE, encoding="utf-8"))
    E = d["entries"]
    samples = []
    for key, zh, a, b, color, geo in RANGES:
        bk = [e for e in E if a <= int(e["num"]) <= b]
        ph = [e for e in bk if e["oeLevel"] == "phrase"]
        no = [e for e in bk if e["oeLevel"] == "none"]
        picks = ph[:2] + ([no[0]] if no else [])
        for e in picks:
            samples.append({
                "series": key, "seriesZh": zh, "color": color, "geo": geo,
                "num": e["num"], "name": e["name"], "zh": e["inscriptionZh"],
                "oe": e.get("oe", ""), "runes": e.get("runes", ""),
                "level": e["oeLevel"],
            })
    return samples

def main():
    samples = load_samples()
    font_b64 = base64.b64encode(open(FONT, "rb").read()).decode()
    samples_js = json.dumps(samples, ensure_ascii=False, indent=2)

    html = HTML.replace("__SAMPLES__", samples_js).replace("__FONTB64__", font_b64)
    open(OUT, "w", encoding="utf-8").write(html)
    print("written", OUT, "samples=", len(samples))

HTML = r"""<!DOCTYPE html>
<html lang="zh-CN">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<title>领域卢恩法阵 · 程序化样板 #452</title>
<style>
  :root{
    --bg:#0d0b15; --panel:#1c1828; --line:#2e2840; --txt:#e8e3f5; --sub:#9a90b8; --accent:#b07cff;
  }
  *{box-sizing:border-box;margin:0;padding:0}
  body{background:var(--bg);color:var(--txt);
    font-family:"Noto Sans SC",system-ui,-apple-system,"Microsoft YaHei",sans-serif;
    min-height:100vh;padding:18px 18px 48px}
  header h1{font-size:19px;font-weight:700;letter-spacing:.5px}
  header .sub{color:var(--sub);font-size:12.5px;margin-top:6px;line-height:1.7;max-width:880px}
  .chips{display:flex;flex-wrap:wrap;gap:8px;margin:12px 0 16px}
  .chip{background:var(--panel);border:1px solid var(--line);border-radius:8px;padding:7px 11px;font-size:12px;color:var(--sub)}
  .chip b{color:var(--txt)}
  .ctrl{display:flex;flex-wrap:wrap;gap:12px;align-items:center;margin:14px 0}
  .ctrl label{font-size:12px;color:var(--sub)}
  .ctrl select,.ctrl button{background:#2a2340;border:1px solid var(--line);color:var(--txt);border-radius:8px;padding:7px 12px;font-size:12px;cursor:pointer}
  .ctrl button{color:var(--txt)}
  .stage{display:grid;grid-template-columns:minmax(300px,460px) 1fr;gap:18px;align-items:start}
  @media(max-width:820px){.stage{grid-template-columns:1fr}}
  .canvas-wrap{position:relative;border:1px solid var(--line);border-radius:14px;overflow:hidden;
    background:#050409;aspect-ratio:1/1}
  canvas{width:100%;height:100%;display:block}
  .info{background:var(--panel);border:1px solid var(--line);border-radius:14px;padding:16px;display:flex;flex-direction:column;gap:10px}
  .info .name{font-size:17px;font-weight:700}
  .info .meta{font-size:12px;color:var(--sub)}
  .tag{display:inline-block;font-size:11px;border-radius:6px;padding:2px 8px;margin-left:6px}
  .tag.phrase{background:#2f4a3a;color:#8ee6b6}
  .tag.none{background:#3a3348;color:#b7aec9}
  .info .zh{font-size:14px;line-height:1.8;color:var(--txt)}
  .info .oe{font-size:13px;color:#d8c9ff;line-height:1.7}
  .info .rune{font-family:'GeneRunic',serif;font-size:20px;letter-spacing:2px;color:#f0e6ff;line-height:1.7;word-break:break-all}
  .grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(150px,1fr));gap:12px;margin-top:22px}
  .cell{background:var(--panel);border:1px solid var(--line);border-radius:12px;padding:10px;cursor:pointer;display:flex;flex-direction:column;gap:6px}
  .cell.active{border-color:var(--accent)}
  .cell .cv{border-radius:10px;overflow:hidden;background:#050409;aspect-ratio:1/1}
  .cell .nm{font-size:12px;font-weight:600}
  .cell .kv{font-size:11px;color:var(--sub)}
  details{margin-top:22px;background:var(--panel);border:1px solid var(--line);border-radius:10px;padding:12px 14px}
  details summary{cursor:pointer;font-size:13px;color:var(--sub)}
  details ul{margin:10px 0 0 18px;font-size:12px;color:var(--sub);line-height:1.9}
</style>
<style>
@font-face{
  font-family:'GeneRunic';
  src:url(data:font/ttf;base64,__FONTB64__) format('truetype');
  font-weight:400;font-style:normal;font-display:block;
}
</style>
</head>
<body>
  <header>
    <h1>领域卢恩法阵 · 程序化样板（#452）</h1>
    <div class="sub">参考法阵图的分层思路：同心环 + 外环符文带 + 内接多边形/星芒/辐条 + 方位节点 + 中心印 + 氛围光点。符文只取对照表实拼的 Futhorc 卢恩串；几何全部自绘，不照搬参考图的外文咒语、篆体或现成 MOD 符号。none 条目无古语锚点，符文带以刻度纹替代、中心印为光点。</div>
  </header>

  <div class="chips">
    <div class="chip">符文：<b>对照表 runes 实拼</b>，Noto Runic（OFL）内联</div>
    <div class="chip">几何：<b>纯 Canvas 程序化</b>，无贴图像素</div>
    <div class="chip">实机落地：<b>待本样板验收</b>，推荐离线栅格化卢恩点阵图集供 C# 摆环</div>
  </div>

  <div class="ctrl">
    <label>样本
      <select id="selSample"></select>
    </label>
    <label>几何
      <select id="selGeo">
        <option value="auto">跟随系别</option>
        <option value="star3">三角星</option>
        <option value="star6">六芒</option>
        <option value="star8">八芒</option>
        <option value="poly4">四方</option>
        <option value="poly6">六边</option>
        <option value="poly8">八边</option>
        <option value="spokes3">三辐</option>
        <option value="spokes6">六辐</option>
        <option value="spokes8">八辐</option>
        <option value="spokes12">十二辐</option>
      </select>
    </label>
    <label>朝向
      <select id="selOrient">
        <option value="radial">径向（头朝外）</option>
        <option value="tangent">切向（沿环立）</option>
      </select>
    </label>
    <label><input type="checkbox" id="chkSpin" checked> 自转</label>
    <button id="btnPlay">暂停</button>
  </div>

  <div class="stage">
    <div class="canvas-wrap"><canvas id="main"></canvas></div>
    <div class="info" id="info"></div>
  </div>

  <div class="grid" id="grid"></div>

  <details>
    <summary>口径与落地说明</summary>
    <ul>
      <li>符文来源：<code>inscription_table.json</code> 每条 <code>runes</code>（古英语实词 → Futhorc 保守音值转写）；none 条目 <code>runes</code> 为空。</li>
      <li>分层由外到内：外环符文带 → 方位节点 → 中环/辐条/多边形 → 内环 → 中心印；与参考图的「同心环 + 沿弧字符 + 内接几何 + 中心符」结构对应，造型自行程序化。</li>
      <li>预览侧用内嵌 Noto Runic 字体 <code>fillText</code> 沿弧排布；实机 WorldBox 无动态字体管线，落地时改为离线把用到的卢恩码位栅格化成点阵图集，C# 在环带按角度摆放，不依赖运行时字体。</li>
      <li>参考图中的拉丁/阿拉伯/篆体字符、专属 MOD 符文与贴图像素均未复用。</li>
    </ul>
  </details>

<script>
const SAMPLES = __SAMPLES__;

const $=id=>document.getElementById(id);
const selSample=$('selSample'), selGeo=$('selGeo'), selOrient=$('selOrient'),
      chkSpin=$('chkSpin'), btnPlay=$('btnPlay');

let cur=0, playing=true, simT=0, last=performance.now();

function hexRgb(h){const n=parseInt(h.slice(1),16);return [(n>>16)&255,(n>>8)&255,n&255];}
function rgba(c,a){return `rgba(${c[0]|0},${c[1]|0},${c[2]|0},${a})`;}
function clamp01(v){return Math.max(0,Math.min(1,v));}

function setup(canvas){
  const dpr=Math.min(2,window.devicePixelRatio||1);
  const r=canvas.getBoundingClientRect();
  const w=Math.max(2,r.width),h=Math.max(2,r.height);
  canvas.width=w*dpr;canvas.height=h*dpr;
  const ctx=canvas.getContext('2d');
  ctx.setTransform(dpr,0,0,dpr,0,0);
  return {ctx,w,h};
}

function poly(ctx,cx,cy,r,n,rot){
  ctx.beginPath();
  for(let i=0;i<=n;i++){
    const a=rot+i*Math.PI*2/n;
    const x=cx+Math.cos(a)*r, y=cy+Math.sin(a)*r;
    i?ctx.lineTo(x,y):ctx.moveTo(x,y);
  }
  ctx.stroke();
}
function star(ctx,cx,cy,rOut,rIn,pts,rot){
  ctx.beginPath();
  for(let i=0;i<=pts*2;i++){
    const a=rot+i*Math.PI/pts;
    const r=i%2?rIn:rOut;
    const x=cx+Math.cos(a)*r, y=cy+Math.sin(a)*r;
    i?ctx.lineTo(x,y):ctx.moveTo(x,y);
  }
  ctx.stroke();
}
function spokes(ctx,cx,cy,rIn,rOut,n,rot){
  for(let i=0;i<n;i++){
    const a=rot+i*Math.PI*2/n;
    ctx.beginPath();
    ctx.moveTo(cx+Math.cos(a)*rIn,cy+Math.sin(a)*rIn);
    ctx.lineTo(cx+Math.cos(a)*rOut,cy+Math.sin(a)*rOut);
    ctx.stroke();
  }
}

function drawGeometry(ctx,geo,cx,cy,R,color,alpha,rot){
  ctx.strokeStyle=rgba(color,alpha);
  switch(geo){
    case 'star3':  star(ctx,cx,cy,R*0.55,R*0.28,3,rot); break;
    case 'star6':  star(ctx,cx,cy,R*0.58,R*0.30,6,rot); break;
    case 'star8':  star(ctx,cx,cy,R*0.58,R*0.32,8,rot); break;
    case 'poly4':  poly(ctx,cx,cy,R*0.52,4,rot+Math.PI/4); break;
    case 'poly6':  poly(ctx,cx,cy,R*0.52,6,rot); break;
    case 'poly8':  poly(ctx,cx,cy,R*0.52,8,rot+Math.PI/8); break;
    case 'spokes3':  spokes(ctx,cx,cy,R*0.18,R*0.55,3,rot); break;
    case 'spokes6':  spokes(ctx,cx,cy,R*0.18,R*0.55,6,rot); break;
    case 'spokes8':  spokes(ctx,cx,cy,R*0.18,R*0.55,8,rot); break;
    case 'spokes12': spokes(ctx,cx,cy,R*0.18,R*0.55,12,rot); break;
  }
}

function drawCircle(cv, s, t, opts){
  const {ctx,w,h}=setup(cv);
  const cx=w/2, cy=h/2, R=Math.min(w,h)*0.42;
  const color=hexRgb(s.color);
  const geo=opts.geo==='auto'?s.geo:opts.geo;
  const orient=opts.orient;
  const spin=opts.spin? t*0.18 : 0;

  ctx.clearRect(0,0,w,h);
  // 幕
  let g=ctx.createRadialGradient(cx,cy,R*0.05,cx,cy,R);
  g.addColorStop(0,rgba(color,0.16)); g.addColorStop(0.75,rgba(color,0.07)); g.addColorStop(1,rgba(color,0.02));
  ctx.fillStyle=g; ctx.beginPath(); ctx.arc(cx,cy,R,0,Math.PI*2); ctx.fill();

  // 同心环
  ctx.lineWidth=Math.max(1.2,R*0.012);
  ctx.strokeStyle=rgba(color,0.62);
  ctx.beginPath(); ctx.arc(cx,cy,R*0.96,0,Math.PI*2); ctx.stroke();
  ctx.strokeStyle=rgba(color,0.28); ctx.lineWidth=Math.max(1,R*0.008);
  ctx.beginPath(); ctx.arc(cx,cy,R*0.80,0,Math.PI*2); ctx.stroke();
  ctx.strokeStyle=rgba(color,0.34);
  ctx.beginPath(); ctx.arc(cx,cy,R*0.55,0,Math.PI*2); ctx.stroke();

  // 内接几何
  ctx.lineWidth=Math.max(1,R*0.009);
  drawGeometry(ctx,geo,cx,cy,R,color,0.34,spin*0.6);

  // 方位节点（8）
  const nodes=8, NR=R*0.70;
  for(let i=0;i<nodes;i++){
    const a=i*Math.PI*2/nodes - Math.PI/2 + spin*0.4;
    const x=cx+Math.cos(a)*NR, y=cy+Math.sin(a)*NR;
    ctx.save(); ctx.translate(x,y); ctx.rotate(a+Math.PI/4);
    ctx.fillStyle=rgba(color,0.8);
    ctx.fillRect(-R*0.018,-R*0.018,R*0.036,R*0.036);
    ctx.restore();
  }

  // 外环符文带
  const chars=[...s.runes.replace(/\s+/g,'')];
  const Rr=R*0.88, fz=Math.max(10,R*0.115);
  if(chars.length===0){
    // none：刻度短线替代
    ctx.strokeStyle=rgba(color,0.4); ctx.lineWidth=Math.max(1,R*0.008);
    for(let i=0;i<16;i++){
      const a=i*Math.PI*2/16 - Math.PI/2;
      ctx.beginPath();
      ctx.moveTo(cx+Math.cos(a)*R*0.84, cy+Math.sin(a)*R*0.84);
      ctx.lineTo(cx+Math.cos(a)*R*0.92, cy+Math.sin(a)*R*0.92);
      ctx.stroke();
    }
  } else {
    ctx.font=fz+'px GeneRunic, "Noto Sans Runic", serif';
    ctx.textAlign='center'; ctx.textBaseline='middle';
    chars.forEach((ch,i)=>{
      const a=-Math.PI/2 + i*Math.PI*2/chars.length + spin;
      const x=cx+Math.cos(a)*Rr, y=cy+Math.sin(a)*Rr;
      ctx.save(); ctx.translate(x,y);
      ctx.rotate(orient==='tangent'? a+Math.PI/2 : a);
      ctx.fillStyle=rgba(color,0.92);
      ctx.fillText(ch,0,0);
      ctx.restore();
    });
  }

  // 中心印
  ctx.strokeStyle=rgba(color,0.7); ctx.lineWidth=Math.max(1,R*0.009);
  ctx.beginPath(); ctx.arc(cx,cy,R*0.16,0,Math.PI*2); ctx.stroke();
  if(chars.length){
    ctx.font=Math.max(12,R*0.14)+'px GeneRunic, serif';
    ctx.fillStyle=rgba([255,255,255],0.92);
    ctx.textAlign='center'; ctx.textBaseline='middle';
    ctx.fillText(chars[0],cx,cy);
  } else {
    const cg=ctx.createRadialGradient(cx,cy,0,cx,cy,R*0.16);
    cg.addColorStop(0,rgba([255,255,255],0.85)); cg.addColorStop(1,rgba(color,0));
    ctx.fillStyle=cg; ctx.beginPath(); ctx.arc(cx,cy,R*0.16,0,Math.PI*2); ctx.fill();
  }

  // 氛围光点
  const motes=10;
  for(let i=0;i<motes;i++){
    const a=i*Math.PI*2/motes + t*0.25;
    const rr=R*(0.30+0.42*((i*37%10)/10));
    ctx.fillStyle=rgba(color,0.5*(0.5+0.5*Math.sin(t*2+i)));
    ctx.beginPath(); ctx.arc(cx+Math.cos(a)*rr, cy+Math.sin(a)*rr, Math.max(1.2,R*0.012),0,Math.PI*2); ctx.fill();
  }
}

function renderInfo(s){
  const tag=s.level==='phrase'?'<span class="tag phrase">有据短语</span>':'<span class="tag none">无古语锚点</span>';
  $('info').innerHTML=
    `<div class="name">${s.num} · ${s.name}${tag}</div>
     <div class="meta">${s.seriesZh}系 · ${s.oe||'—'}</div>
     <div class="zh">${s.zh}</div>
     <div class="oe">古英语：${s.oe||'（留空）'}</div>
     <div class="rune">${s.runes||'—'}</div>`;
}

function current(){return SAMPLES[cur];}

function refreshSelect(){
  selSample.innerHTML=SAMPLES.map((s,i)=>`<option value="${i}">${s.num} ${s.name}</option>`).join('');
  selSample.value=cur;
}

function buildGrid(){
  const grid=$('grid'); grid.innerHTML='';
  SAMPLES.forEach((s,i)=>{
    const cell=document.createElement('div');
    cell.className='cell'+(i===cur?' active':'');
    cell.innerHTML=`<div class="cv"><canvas></canvas></div><div class="nm">${s.num} ${s.name}</div><div class="kv">${s.seriesZh} · ${s.level==='phrase'?'短语':'留空'}</div>`;
    cell.onclick=()=>{cur=i;selSample.value=i;renderInfo(current());[...grid.children].forEach((c,j)=>c.classList.toggle('active',j===i));};
    grid.appendChild(cell);
  });
}

function frame(now){
  const dt=Math.min(0.05,(now-last)/1000); last=now;
  if(playing) simT+=dt;
  const opts={geo:selGeo.value, orient:selOrient.value, spin:chkSpin.checked};
  drawCircle($('main'), current(), simT, opts);
  [...document.querySelectorAll('#grid .cv canvas')].forEach((cv,i)=>drawCircle(cv,SAMPLES[i],simT,opts));
  requestAnimationFrame(frame);
}

btnPlay.onclick=()=>{playing=!playing;btnPlay.textContent=playing?'暂停':'播放';};
selSample.onchange=()=>{cur=+selSample.value;renderInfo(current());
  [...document.querySelectorAll('#grid .cell')].forEach((c,j)=>c.classList.toggle('active',j===cur));};

refreshSelect(); renderInfo(current()); buildGrid();
if(document.fonts&&document.fonts.ready){document.fonts.ready.then(()=>requestAnimationFrame(frame));}
else requestAnimationFrame(frame);
</script>
</body>
</html>
"""

if __name__ == "__main__":
    main()
