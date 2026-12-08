# -*- coding: utf-8 -*-
"""
#455 领域小篆双层法阵离线样板生成器
- 外环：中文铭文小篆（崇羲篆体在开发侧离线栅格化为透明位图，字体本体不入库、不内联）
- 内环：对照表实拼 Futhorc 卢恩串（Noto Runic，OFL，沿用 #452）
- 几何全部 Canvas 程序化；不照搬参考图外文/篆体/现成 MOD 符号。
映射口径：简体 → 直连 → opencc s2t 繁体 → 人工异体/本字回退；真无篆形字占位。
"""
import json, base64, io, os, opencc
from fontTools.ttLib import TTFont
from PIL import Image, ImageFont, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
TABLE = os.path.join(ROOT, "inscription", "inscription_table.json")
RUNE_FONT = os.path.join(HERE, "fonts", "NotoSansRunic-Regular.ttf")
# 崇羲仅用于开发侧栅格化，留在临时目录，不进仓库/不内联
SEAL_FONT = os.environ.get("CHONGXI_SEAL_FONT", "")  # 崇羲篆体 OTF 仅开发侧底本，路径经环境变量提供，不入库
OUT = os.path.join(HERE, "seal-circle-preview.html")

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

# 人工异体 / 本字回退（考据见 inscription/seal_script_feasibility.md §3.1）
ALT = {"为": "為", "众": "眾", "伪": "偽", "污": "汙",
       "烬": "㶳", "着": "著", "攒": "欑"}

def load_cmap(path):
    f = TTFont(path)
    cmap = set()
    for t in f["cmap"].tables:
        cmap |= set(t.cmap.keys())
    return cmap

def resolve_factory(cmap, cc):
    def resolve(c):
        if ord(c) in cmap:
            return c, "direct"
        t = cc.convert(c)
        if ord(t) in cmap:
            return t, "s2t"
        if c in ALT and ord(ALT[c]) in cmap:
            return ALT[c], "alt"
        return None, "none"
    return resolve

def render_glyph(font, ch, size=64):
    """渲染单字为透明 PNG dataURL；返回 None 若字形不可用。"""
    pad = 18
    big = 128
    img = Image.new("RGBA", (big, big), (0, 0, 0, 0))
    dr = ImageDraw.Draw(img)
    dr.text((big / 2, big / 2), ch, font=font, fill=(255, 255, 255, 255), anchor="mm")
    bbox = img.getbbox()
    if not bbox:
        return None
    glyph = img.crop(bbox)
    gw, gh = glyph.size
    scale = (size - 14) / max(gw, gh)
    glyph = glyph.resize((max(1, round(gw * scale)), max(1, round(gh * scale))), Image.LANCZOS)
    out = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    out.paste(glyph, ((size - glyph.width) // 2, (size - glyph.height) // 2), glyph)
    buf = io.BytesIO()
    out.save(buf, format="PNG", optimize=True)
    return "data:image/png;base64," + base64.b64encode(buf.getvalue()).decode()

def main():
    if not SEAL_FONT or not os.path.exists(SEAL_FONT):
        sys.exit("未配置 CHONGXI_SEAL_FONT 环境变量（崇羲 OTF 开发侧底本，不入库）")
    d = json.load(open(TABLE, encoding="utf-8"))
    E = d["entries"]
    cc = opencc.OpenCC("s2t")
    cmap = load_cmap(SEAL_FONT)
    resolve = resolve_factory(cmap, cc)
    seal_font = ImageFont.truetype(SEAL_FONT, 72)

    samples, glyphs = [], {}
    miss = set()
    for key, zh, a, b, color, geo in RANGES:
        bk = [e for e in E if a <= int(e["num"]) <= b]
        ph = [e for e in bk if e["oeLevel"] == "phrase"]
        no = [e for e in bk if e["oeLevel"] == "none"]
        picks = ph[:2] + ([no[0]] if no else [])
        for e in picks:
            seal_seq = []
            for ch in e["inscriptionZh"]:
                if not ("\u4e00" <= ch <= "\u9fff"):
                    continue
                g, lv = resolve(ch)
                if g is None:
                    miss.add(ch)
                    # 真无篆形：保留原字，外环回退普通原字体显示，不造伪篆、不以纹饰凑位
                    seal_seq.append({"k": None, "fb": ch, "lv": "none"})
                    continue
                seal_seq.append({"k": ch, "fb": None, "lv": lv})
                if ch not in glyphs:
                    glyphs[ch] = render_glyph(seal_font, g)
            samples.append({
                "series": key, "seriesZh": zh, "color": color, "geo": geo,
                "num": e["num"], "name": e["name"], "zh": e["inscriptionZh"],
                "seal": seal_seq, "oe": e.get("oe", ""), "runes": e.get("runes", ""),
                "level": e["oeLevel"],
            })

    rune_b64 = base64.b64encode(open(RUNE_FONT, "rb").read()).decode()
    samples_js = json.dumps(samples, ensure_ascii=False)
    glyph_js = json.dumps(glyphs, ensure_ascii=False)

    html = (HTML
            .replace("__SAMPLES__", samples_js)
            .replace("__GLYPHS__", glyph_js)
            .replace("__RUNEFONT__", rune_b64))
    open(OUT, "w", encoding="utf-8").write(html)
    print("written", OUT)
    print("samples=", len(samples), "glyphs=", len(glyphs), "missing=", "".join(sorted(miss)))
    print("html bytes=", os.path.getsize(OUT))

HTML = r"""<!DOCTYPE html>
<html lang="zh-CN">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<title>领域小篆双层法阵 · 程序化样板 #455</title>
<style>
  :root{--bg:#0d0b15;--panel:#1c1828;--line:#2e2840;--txt:#e8e3f5;--sub:#9a90b8;--accent:#b07cff;}
  *{box-sizing:border-box;margin:0;padding:0}
  body{background:var(--bg);color:var(--txt);font-family:"Noto Sans SC",system-ui,-apple-system,"Microsoft YaHei",sans-serif;min-height:100vh;padding:18px 18px 48px}
  header h1{font-size:19px;font-weight:700;letter-spacing:.5px}
  header .sub{color:var(--sub);font-size:12.5px;margin-top:6px;line-height:1.7;max-width:900px}
  .chips{display:flex;flex-wrap:wrap;gap:8px;margin:12px 0 16px}
  .chip{background:var(--panel);border:1px solid var(--line);border-radius:8px;padding:7px 11px;font-size:12px;color:var(--sub)}
  .chip b{color:var(--txt)}
  .ctrl{display:flex;flex-wrap:wrap;gap:12px;align-items:center;margin:14px 0}
  .ctrl label{font-size:12px;color:var(--sub)}
  .ctrl select,.ctrl button{background:#2a2340;border:1px solid var(--line);color:var(--txt);border-radius:8px;padding:7px 12px;font-size:12px;cursor:pointer}
  .stage{display:grid;grid-template-columns:minmax(300px,460px) 1fr;gap:18px;align-items:start}
  @media(max-width:820px){.stage{grid-template-columns:1fr}}
  .canvas-wrap{position:relative;border:1px solid var(--line);border-radius:14px;overflow:hidden;background:#050409;aspect-ratio:1/1}
  canvas{width:100%;height:100%;display:block}
  .info{background:var(--panel);border:1px solid var(--line);border-radius:14px;padding:16px;display:flex;flex-direction:column;gap:10px}
  .info .name{font-size:17px;font-weight:700}
  .info .meta{font-size:12px;color:var(--sub)}
  .tag{display:inline-block;font-size:11px;border-radius:6px;padding:2px 8px;margin-left:6px}
  .tag.phrase{background:#2f4a3a;color:#8ee6b6}.tag.none{background:#3a3348;color:#b7aec9}
  .info .zh{font-size:14px;line-height:1.8}
  .info .oe{font-size:13px;color:#d8c9ff;line-height:1.7}
  .info .rune{font-family:'GeneRunic',serif;font-size:20px;letter-spacing:2px;color:#f0e6ff;line-height:1.7;word-break:break-all}
  .grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(150px,1fr));gap:12px;margin-top:22px}
  .cell{background:var(--panel);border:1px solid var(--line);border-radius:12px;padding:10px;cursor:pointer;display:flex;flex-direction:column;gap:6px}
  .cell.active{border-color:var(--accent)}
  .cell .cv{border-radius:10px;overflow:hidden;background:#050409;aspect-ratio:1/1}
  .cell .nm{font-size:12px;font-weight:600}.cell .kv{font-size:11px;color:var(--sub)}
  details{margin-top:22px;background:var(--panel);border:1px solid var(--line);border-radius:10px;padding:12px 14px}
  details summary{cursor:pointer;font-size:13px;color:var(--sub)}
  details ul{margin:10px 0 0 18px;font-size:12px;color:var(--sub);line-height:1.9}
</style>
<style>
@font-face{font-family:'GeneRunic';src:url(data:font/ttf;base64,__RUNEFONT__) format('truetype');font-weight:400;font-style:normal;font-display:block;}
</style>
</head>
<body>
  <header>
    <h1>领域小篆双层法阵 · 程序化样板（#455）</h1>
    <div class="sub">双层并存：外环中文铭文小篆（开发侧离线栅格化位图），内环对照表卢恩串。分层思路参考所给法阵图：同心环 + 沿弧字符带 + 内接多边形/星芒/辐条 + 方位节点 + 中心印 + 氛围光点；几何全部自绘，不照搬参考图的外文咒语、现成 MOD 符号或贴图像素。</div>
  </header>

  <div class="chips">
    <div class="chip">外环：<b>小篆中文</b>（崇羲离线位图，字体本体不入库）</div>
    <div class="chip">内环：<b>Futhorc 卢恩</b>（Noto Runic，OFL 内联）</div>
    <div class="chip">几何：<b>纯 Canvas 程序化</b>，无贴图像素</div>
  </div>

  <div class="ctrl">
    <label>样本 <select id="selSample"></select></label>
    <label>几何 <select id="selGeo">
      <option value="auto">跟随系别</option>
      <option value="star3">三角星</option><option value="star6">六芒</option><option value="star8">八芒</option>
      <option value="poly4">四方</option><option value="poly6">六边</option><option value="poly8">八边</option>
      <option value="spokes3">三辐</option><option value="spokes6">六辐</option><option value="spokes8">八辐</option><option value="spokes12">十二辐</option>
    </select></label>
    <label>朝向 <select id="selOrient">
      <option value="tangent">切向（沿环立）</option>
      <option value="radial">径向（头朝外）</option>
    </select></label>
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
      <li>外环小篆：铭文简体经「直连 → 简繁 → 异体/本字回退」映射到崇羲篆形；开发侧 PIL 栅格化为透明位图内联，预览外不内嵌字体文件本体。</li>
      <li>内环卢恩：对照表 <code>runes</code> 实拼的 Futhorc 串；none 条目内环以刻度纹替代。</li>
      <li>真无篆形字（如「孢」）外环回退普通原字体排原字，不用纹饰凑位、不类推造篆形；对照表中标注本字/同源假借关系。</li>
      <li>实机 WorldBox 无动态字体管线：落地时把用到的小篆与卢恩码位一并离线栅格化成点阵图集，C# 按环角度摆放，不依赖运行时字体。</li>
      <li>参考图中的拉丁/阿拉伯/专属 MOD 字符与贴图像素均未复用。</li>
    </ul>
  </details>

<script>
const SAMPLES = __SAMPLES__;
const GLYPHS = __GLYPHS__;

const $=id=>document.getElementById(id);
const selSample=$('selSample'),selGeo=$('selGeo'),selOrient=$('selOrient'),chkSpin=$('chkSpin'),btnPlay=$('btnPlay');
let cur=0,playing=true,simT=0,last=performance.now();
const imgCache={};
function glyphImg(ch){ if(imgCache[ch])return imgCache[ch]; const im=new Image(); im.src=GLYPHS[ch]; imgCache[ch]=im; return im; }

function hexRgb(h){const n=parseInt(h.slice(1),16);return [(n>>16)&255,(n>>8)&255,n&255];}
function rgba(c,a){return `rgba(${c[0]|0},${c[1]|0},${c[2]|0},${a})`;}

function setup(cv){const dpr=Math.min(2,window.devicePixelRatio||1);const r=cv.getBoundingClientRect();const w=Math.max(2,r.width),h=Math.max(2,r.height);cv.width=w*dpr;cv.height=h*dpr;const ctx=cv.getContext('2d');ctx.setTransform(dpr,0,0,dpr,0,0);return{ctx,w,h};}
function poly(ctx,cx,cy,r,n,rot){ctx.beginPath();for(let i=0;i<=n;i++){const a=rot+i*Math.PI*2/n;const x=cx+Math.cos(a)*r,y=cy+Math.sin(a)*r;i?ctx.lineTo(x,y):ctx.moveTo(x,y);}ctx.stroke();}
function star(ctx,cx,cy,rOut,rIn,pts,rot){ctx.beginPath();for(let i=0;i<=pts*2;i++){const a=rot+i*Math.PI/pts;const r=i%2?rIn:rOut;const x=cx+Math.cos(a)*r,y=cy+Math.sin(a)*r;i?ctx.lineTo(x,y):ctx.moveTo(x,y);}ctx.stroke();}
function spokes(ctx,cx,cy,rIn,rOut,n,rot){for(let i=0;i<n;i++){const a=rot+i*Math.PI*2/n;ctx.beginPath();ctx.moveTo(cx+Math.cos(a)*rIn,cy+Math.sin(a)*rIn);ctx.lineTo(cx+Math.cos(a)*rOut,cy+Math.sin(a)*rOut);ctx.stroke();}}
function drawGeometry(ctx,geo,cx,cy,R,color,alpha,rot){ctx.strokeStyle=rgba(color,alpha);switch(geo){
  case 'star3':star(ctx,cx,cy,R*0.55,R*0.28,3,rot);break;case 'star6':star(ctx,cx,cy,R*0.58,R*0.30,6,rot);break;
  case 'star8':star(ctx,cx,cy,R*0.58,R*0.32,8,rot);break;case 'poly4':poly(ctx,cx,cy,R*0.52,4,rot+Math.PI/4);break;
  case 'poly6':poly(ctx,cx,cy,R*0.52,6,rot);break;case 'poly8':poly(ctx,cx,cy,R*0.52,8,rot+Math.PI/8);break;
  case 'spokes3':spokes(ctx,cx,cy,R*0.18,R*0.55,3,rot);break;case 'spokes6':spokes(ctx,cx,cy,R*0.18,R*0.55,6,rot);break;
  case 'spokes8':spokes(ctx,cx,cy,R*0.18,R*0.55,8,rot);break;case 'spokes12':spokes(ctx,cx,cy,R*0.18,R*0.55,12,rot);break;}}

function drawCircle(cv,s,t,opts){
  const{ctx,w,h}=setup(cv);const cx=w/2,cy=h/2,R=Math.min(w,h)*0.42;
  const color=hexRgb(s.color);const geo=opts.geo==='auto'?s.geo:opts.geo;const orient=opts.orient;
  const spin=opts.spin?t*0.18:0;
  ctx.clearRect(0,0,w,h);
  let g=ctx.createRadialGradient(cx,cy,R*0.05,cx,cy,R);
  g.addColorStop(0,rgba(color,0.16));g.addColorStop(0.75,rgba(color,0.07));g.addColorStop(1,rgba(color,0.02));
  ctx.fillStyle=g;ctx.beginPath();ctx.arc(cx,cy,R,0,Math.PI*2);ctx.fill();

  // 同心环
  ctx.lineWidth=Math.max(1.2,R*0.012);ctx.strokeStyle=rgba(color,0.62);
  ctx.beginPath();ctx.arc(cx,cy,R*0.96,0,Math.PI*2);ctx.stroke();
  ctx.strokeStyle=rgba(color,0.28);ctx.lineWidth=Math.max(1,R*0.008);
  ctx.beginPath();ctx.arc(cx,cy,R*0.80,0,Math.PI*2);ctx.stroke();
  ctx.strokeStyle=rgba(color,0.34);
  ctx.beginPath();ctx.arc(cx,cy,R*0.55,0,Math.PI*2);ctx.stroke();

  drawGeometry(ctx,geo,cx,cy,R,color,0.34,spin*0.6);

  // 方位节点 8
  const nodes=8,NR=R*0.70;
  for(let i=0;i<nodes;i++){const a=i*Math.PI*2/nodes-Math.PI/2+spin*0.4;const x=cx+Math.cos(a)*NR,y=cy+Math.sin(a)*NR;
    ctx.save();ctx.translate(x,y);ctx.rotate(a+Math.PI/4);ctx.fillStyle=rgba(color,0.8);ctx.fillRect(-R*0.018,-R*0.018,R*0.036,R*0.036);ctx.restore();}

  // 外环：小篆中文位图环（无篆形字回退普通原字体显示）
  const seal=s.seal;
  const sealR=R*0.88, sealSize=Math.max(13,R*0.115);
  if(seal.length===0){
    ctx.strokeStyle=rgba(color,0.4);ctx.lineWidth=Math.max(1,R*0.008);
    for(let i=0;i<16;i++){const a=i*Math.PI*2/16-Math.PI/2;ctx.beginPath();
      ctx.moveTo(cx+Math.cos(a)*R*0.84,cy+Math.sin(a)*R*0.84);ctx.lineTo(cx+Math.cos(a)*R*0.92,cy+Math.sin(a)*R*0.92);ctx.stroke();}
  }else{
    seal.forEach((it,i)=>{
      const a=-Math.PI/2+i*Math.PI*2/seal.length+spin;
      const x=cx+Math.cos(a)*sealR,y=cy+Math.sin(a)*sealR;
      ctx.save();ctx.translate(x,y);ctx.rotate(orient==='radial'?a:a+Math.PI/2);
      if(it.k && GLYPHS[it.k]){
        // direct 本字正常；s2t/alt 转写字略小略淡，与直连本字区分
        const weak=(it.lv==='s2t'||it.lv==='alt');
        const sz=sealSize*(weak?0.92:1);
        const im=glyphImg(it.k);ctx.globalAlpha=weak?0.72:0.94;
        ctx.drawImage(im,-sz/2,-sz/2,sz,sz);ctx.globalAlpha=1;
      }
      else if(it.fb){ // 真无篆形：回退系统普通字体排原字，不造伪篆、不以纹饰凑位
        ctx.font=sealSize*0.92+'px "Noto Sans SC",system-ui,"Microsoft YaHei",sans-serif';
        ctx.textAlign='center';ctx.textBaseline='middle';
        ctx.fillStyle=rgba(color,0.86);ctx.fillText(it.fb,0,0);
      }
      ctx.restore();
    });
  }

  // 内环：卢恩文字环
  const runes=[...(s.runes||'').replace(/\s+/g,'')];
  const runeR=R*0.60,rfz=Math.max(10,R*0.095);
  if(runes.length){
    ctx.font=rfz+'px GeneRunic, "Noto Sans Runic", serif';ctx.textAlign='center';ctx.textBaseline='middle';
    runes.forEach((ch,i)=>{const a=-Math.PI/2+i*Math.PI*2/runes.length-spin*0.7;
      const x=cx+Math.cos(a)*runeR,y=cy+Math.sin(a)*runeR;ctx.save();ctx.translate(x,y);ctx.rotate(a+Math.PI/2);
      ctx.fillStyle=rgba([230,220,255],0.82);ctx.fillText(ch,0,0);ctx.restore();});
  }else{
    ctx.strokeStyle=rgba(color,0.25);ctx.lineWidth=Math.max(1,R*0.006);
    for(let i=0;i<12;i++){const a=i*Math.PI*2/12-Math.PI/2;ctx.beginPath();
      ctx.moveTo(cx+Math.cos(a)*R*0.56,cy+Math.sin(a)*R*0.56);ctx.lineTo(cx+Math.cos(a)*R*0.64,cy+Math.sin(a)*R*0.64);ctx.stroke();}
  }

  // 中心印
  ctx.strokeStyle=rgba(color,0.7);ctx.lineWidth=Math.max(1,R*0.009);
  ctx.beginPath();ctx.arc(cx,cy,R*0.16,0,Math.PI*2);ctx.stroke();
  const first=s.seal.find(x=>x.k);
  if(first&&GLYPHS[first.k]){const im=glyphImg(first.k);const cs=R*0.20;ctx.drawImage(im,cx-cs/2,cy-cs/2,cs,cs);}
  else{const cg=ctx.createRadialGradient(cx,cy,0,cx,cy,R*0.16);cg.addColorStop(0,rgba([255,255,255],0.85));cg.addColorStop(1,rgba(color,0));
    ctx.fillStyle=cg;ctx.beginPath();ctx.arc(cx,cy,R*0.16,0,Math.PI*2);ctx.fill();}

  // 氛围光点
  for(let i=0;i<10;i++){const a=i*Math.PI*2/10+t*0.25;const rr=R*(0.30+0.42*((i*37%10)/10));
    ctx.fillStyle=rgba(color,0.5*(0.5+0.5*Math.sin(t*2+i)));ctx.beginPath();ctx.arc(cx+Math.cos(a)*rr,cy+Math.sin(a)*rr,Math.max(1.2,R*0.012),0,Math.PI*2);ctx.fill();}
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
function refreshSelect(){selSample.innerHTML=SAMPLES.map((s,i)=>`<option value="${i}">${s.num} ${s.name}</option>`).join('');selSample.value=cur;}
function buildGrid(){const grid=$('grid');grid.innerHTML='';
  SAMPLES.forEach((s,i)=>{const cell=document.createElement('div');cell.className='cell'+(i===cur?' active':'');
    cell.innerHTML=`<div class="cv"><canvas></canvas></div><div class="nm">${s.num} ${s.name}</div><div class="kv">${s.seriesZh} · ${s.level==='phrase'?'短语':'留空'}</div>`;
    cell.onclick=()=>{cur=i;selSample.value=i;renderInfo(current());[...grid.children].forEach((c,j)=>c.classList.toggle('active',j===i));};
    grid.appendChild(cell);});}
function frame(now){const dt=Math.min(0.05,(now-last)/1000);last=now;if(playing)simT+=dt;
  const opts={geo:selGeo.value,orient:selOrient.value,spin:chkSpin.checked};
  drawCircle($('main'),current(),simT,opts);
  [...document.querySelectorAll('#grid .cv canvas')].forEach((cv,i)=>drawCircle(cv,SAMPLES[i],simT,opts));
  requestAnimationFrame(frame);}
btnPlay.onclick=()=>{playing=!playing;btnPlay.textContent=playing?'暂停':'播放';};
selSample.onchange=()=>{cur=+selSample.value;renderInfo(current());[...document.querySelectorAll('#grid .cell')].forEach((c,j)=>c.classList.toggle('active',j===cur));};
refreshSelect();renderInfo(current());buildGrid();
if(document.fonts&&document.fonts.ready){document.fonts.ready.then(()=>requestAnimationFrame(frame));}else requestAnimationFrame(frame);
</script>
</body>
</html>
"""

if __name__ == "__main__":
    main()
