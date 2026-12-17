"""56 条技巧特效合集页构建器（19 已验收 + 37 本轮）。

输入：
- verification/ability/tech_roster.json（19 条：laws[].techniques[]）
- verification/ability/tech_roster37.json（37 条）
- out/tech56/<suffix>/frames（ground 底，观感）与 /_plain（none 底，量密度）
输出：
- verification/assets/tech56/<suffix>.gif（页面用小 GIF：15fps、0.8×）
- verification/assets/tech56/<suffix>.gif.native.gif（原生 30fps 全尺寸）
- verification/assets/tech56_board_<law>.png（每律一张 8 格对照板）
- verification/assets/tech56.json（自检数值 + 两两相似度最大者）
- verification/techniques56.html（单文件，GIF base64 内联，含"遮名字"盲读模式）
"""
import base64
import glob
import json
import os
import subprocess
import sys

from PIL import Image, ImageDraw, ImageFont

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUTDIR = os.path.join(REPO, "out", "tech56")
ASSETS = os.path.join(REPO, "verification", "assets", "tech56")
HTML = os.path.join(REPO, "verification", "techniques56.html")
SUMMARY = os.path.join(REPO, "verification", "assets", "tech56.json")
GW, GH = 40, 26
VERIFIED = {"tq_liaoren", "tq_liushi", "tq_yinran", "tq_tuihuo", "tq_yuwen", "tq_furan",
            "tq_yanghuo", "tq_fenfeng", "tq_ronggu", "tq_liaoyuan", "tq_xinhuo", "tq_fentian",
            "tq_yujin", "tq_niepan", "tq_zhuohuan", "tq_huibu", "tq_hengsao", "tq_fengren",
            "tq_huozhao"}


def _font(size):
    for p in ("/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc",
              "/usr/share/fonts/opentype/noto/NotoSansCJK-Black.ttc",
              "/usr/share/fonts/truetype/arphic/uming.ttc"):
        if os.path.exists(p):
            try:
                return ImageFont.truetype(p, size)
            except OSError:
                pass
    return ImageFont.load_default()


def load_roster():
    """56 条全量名册以 verification/ability/tech_roster.json 为唯一事实源；
    其中 19 条已验收（VERIFIED），其余 37 条为本轮新做。"""
    d = json.load(open(os.path.join(REPO, "verification", "ability", "tech_roster.json")))
    laws = []
    for law in d["laws"]:
        items = []
        for t in law["techniques"]:
            eff = t.get("effect", {})
            sid = t["id"]
            items.append({
                "id": sid, "suffix": sid[3:], "name": t["name"],
                "nameEn": t.get("nameEn", ""), "kind": t.get("kind", ""),
                "role": t.get("role", ""), "tier": t.get("tier", 1),
                "phenomenon": t.get("phenomenon", t.get("motif", "")),
                "pattern": eff.get("pattern", ""),
                "group": "19" if sid in VERIFIED else "37",
                "domain": eff.get("pattern") == "Field" and t.get("tier", 1) >= 6,
                "lawNo": law.get("entry", "")[-3:] if law.get("entry") else "",
            })
        items.sort(key=lambda x: (x["tier"], x["id"]))
        laws.append({"name": law["name"], "items": items})
    return laws


def stats(frame_dir):
    files = sorted(glob.glob(os.path.join(frame_dir, "f*.ppm")))
    if not files:
        return None
    counts, blue, w, h = [], 0, 0, 0
    for f in files:
        im = Image.open(f).convert("RGB")
        w, h = im.size
        lit = 0
        for (r, g, b) in im.getdata():
            if r + g + b > 24:
                lit += 1
                if b > r + 8:
                    blue += 1
        counts.append(lit)
    active = [c for c in counts if c > 0]
    med = sorted(active)[len(active) // 2] if active else 0
    area = max(1, w * h)
    gaps = []
    ne = [i for i, c in enumerate(counts) if c > 0]
    if ne:
        gaps = [i for i in range(ne[0], ne[-1] + 1) if counts[i] == 0]
    return {"frames": len(counts), "w": w, "h": h, "dens_med": round(med / area, 4),
            "dens_max": round(max(counts) / area, 4) if counts else 0,
            "blue_px": blue, "interior_gaps": gaps}


def layout_vec(frame_dir, cells=13):
    files = sorted(glob.glob(os.path.join(frame_dir, "f*.ppm")))
    if not files:
        return None
    idx = [round(i * (len(files) - 1) / (cells - 1)) for i in range(cells)] if len(files) > 1 else [0]
    ims = [Image.open(files[i]) for i in idx]
    return (_layouts(ims), _layouts_canvas(ims))


def _corr(a, b):
    n = len(a)
    ma, mb = sum(a) / n, sum(b) / n
    sa = sum((v - ma) ** 2 for v in a) ** 0.5
    sb = sum((v - mb) ** 2 for v in b) ** 0.5
    if sa < 1e-6 or sb < 1e-6:
        return 0.0
    return sum((a[i] - ma) * (b[i] - mb) for i in range(n)) / (sa * sb)


def _layouts(ims):
    """包围盒归一布局：裁掉空白 → 拉成 GWxGH → 按峰值归一；点火点帧(占比过小)不具区分度，记 None。"""
    out = []
    for im in ims:
        g = im.convert("L")
        w, h = g.size
        px = g.load()
        xs, ys = [], []
        for y in range(h):
            for x in range(w):
                if px[x, y] > 12:
                    xs.append(x)
                    ys.append(y)
        if not xs:
            out.append(None)
            continue
        bw, bh = max(xs) - min(xs) + 1, max(ys) - min(ys) + 1
        if bw * bh < 0.02 * w * h:
            out.append(None)
            continue
        crop = g.crop((min(xs), min(ys), max(xs) + 1, max(ys) + 1)).resize((GW, GH), Image.BILINEAR)
        mx = max(crop.getdata()) or 1
        out.append([v / float(mx) for v in crop.getdata()])
    return out


def _layouts_canvas(ims):
    out = []
    for im in ims:
        g = im.convert("L").resize((GW, GH), Image.BOX)
        mx = max(g.getdata()) or 1
        out.append([v / float(mx) for v in g.getdata()])
    return out


def _pair(la, lb):
    ia = [i for i, v in enumerate(la) if v]
    ib = [i for i, v in enumerate(lb) if v]
    if not ia or not ib:
        return None
    cs = []
    for k in range(13):
        af = k / 12.0
        a = la[ia[min(len(ia) - 1, int(af * (len(ia) - 1)))]]
        b = lb[ib[min(len(ib) - 1, int(af * (len(ib) - 1)))]]
        cs.append(_corr(a, b))
    return sum(cs) / len(cs)


def similarity(a, b):
    """与 19 条验收（check_all19）同口径：包围盒归一布局与整画布布局的时间平均相关系数，取大者。"""
    la, lb, ca, cb = a[0], b[0], a[1], b[1]
    vals = [v for v in (_pair(la, lb), _pair(ca, cb)) if v is not None]
    if not vals:
        return None
    return max(vals)


def encode_gif(frame_dir, out, scale=0.8, step=2, native=None):
    files = sorted(glob.glob(os.path.join(frame_dir, "f*.ppm")))
    if not files:
        return None
    os.makedirs(os.path.dirname(out), exist_ok=True)
    ims = []
    for f in files[::step]:
        im = Image.open(f).convert("RGB")
        ims.append(im.resize((max(1, int(im.width * scale)), max(1, int(im.height * scale))), Image.NEAREST))
    ims[0].save(out, save_all=True, append_images=ims[1:], duration=int(1000 / 15), loop=0,
                optimize=True, disposal=2)
    if native:
        pattern = os.path.join(frame_dir, "f%04d.ppm")
        subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-framerate", "30", "-i", pattern,
                        "-filter_complex",
                        "[0:v]palettegen=stats_mode=single:max_colors=256[pal];[0:v][pal]paletteuse=dither=none:new=1",
                        "-loop", "0", native], check=False, capture_output=True)
    return out


def board(items, frames_root, out):
    rows = []
    for it in items:
        fd = os.path.join(frames_root, it["suffix"], "frames")
        files = sorted(glob.glob(os.path.join(fd, "f*.ppm")))
        if not files:
            continue
        idx = [round(i * (len(files) - 1) / 7) for i in range(8)] if len(files) > 1 else [0]
        ims = [Image.open(files[i]).convert("RGB") for i in idx]
        rows.append((it, ims, idx, len(files)))
    if not rows:
        return None
    cw = max(max(i.width for i in ims) for _, ims, _, _ in rows)
    ch = max(max(i.height for i in ims) for _, ims, _, _ in rows)
    scale = max(1, min(2, 120 // max(1, cw)))
    pad, lw = 5, 168
    row_h = ch * scale + 16
    W = lw + 8 * (cw * scale + pad) + pad
    H = len(rows) * row_h + 26
    bd = Image.new("RGB", (W, H), (14, 12, 11))
    dr = ImageDraw.Draw(bd)
    for r, (it, ims, idx, n) in enumerate(rows):
        y = 24 + r * row_h
        dr.text((8, y + 4), "%s %s" % (it["name"], it["id"]), font=_font(13), fill=(232, 222, 208))
        dr.text((8, y + 22), "%d 帧 · %s" % (n, it["kind"]), font=_font(10), fill=(150, 140, 130))
        for c, im in enumerate(ims):
            x = lw + pad + c * (cw * scale + pad)
            bd.paste(im.resize((cw * scale, ch * scale), Image.NEAREST), (x, y))
    os.makedirs(os.path.dirname(out), exist_ok=True)
    bd.save(out)
    return out


# ── 实机口径对照（v1.5.6）：预览帧 + 32px=1格 网格 + 1格高单位剪影 + 地面基线 + 锚点十字 ──
FXDIR = os.path.join(REPO, "Code", "Combat", "Fx", "PixelFx")
GAUGE = os.path.join(REPO, "verification", "assets", "tech56_gauge")
TILE = 32          # 世界贴片口径：32 个特效像素 = 1 格（PxStage.WorldTilesOf）
GAUGE_SCALE = 2    # 对照图放大 2× 便于看网格与剪影


def load_fx_meta():
    """从 PxEffectMeta 注册行取出每条特效的 W/H/Ox/Oy/Bg（与渲染器/模组同源，避免另写一份数字）。
    有的薄类直接写字面量，有的用 FrameW/FrameH/FrameOx/FrameOy 常量——两种都认（常量从同文件 const 解析）。"""
    import re
    arg = r"([\w.]+?)(?:f)?"
    pat = re.compile(
        r'new\s+PxEffectMeta\(\s*"([^"]+)"\s*,\s*"[^"]*"\s*,\s*' + r"\s*,\s*".join([arg] * 6) +
        r'\s*,\s*"([\w-]+)"\s*\)', re.S)
    cpat = re.compile(r'const\s+(?:int|float)\s+(\w+)\s*=\s*([\d.]+)f?\s*;')

    def num(tok, consts):
        tok = tok.strip()
        if tok in consts:
            return consts[tok]
        return float(tok.rstrip("f"))

    out = {}
    for fn in glob.glob(os.path.join(FXDIR, "*.cs")):
        with open(fn, encoding="utf-8") as fh:
            txt = fh.read()
        consts = {m.group(1): float(m.group(2)) for m in cpat.finditer(txt)}
        for m in pat.finditer(txt):
            try:
                w, h, ox, oy = (int(round(num(m.group(i), consts))) for i in (2, 3, 4, 5))
                dur = float(num(m.group(6), consts))
                fps = int(round(num(m.group(7), consts)))
            except (ValueError, TypeError):
                continue
            out[m.group(1)] = {"w": w, "h": h, "ox": ox, "oy": oy, "dur": dur, "fps": fps, "bg": m.group(8)}
    return out


def load_anchors():
    """技巧 → 锚点/缩放：从 PxTechniqueTable.cs 逐行取值（tq_* → fx id / scale / PxAnchor）。"""
    import re
    pat = re.compile(r'\{\s*"(tq_\w+)"\s*,\s*new\[\]\s*\{\s*new PxLayerSpec\(\s*"([^"]+)"\s*,\s*([\d.]+)f\s*,\s*([\d.]+)f\s*,\s*([\d.]+)f\s*,\s*([\d.]+)f\s*,\s*PxAnchor\.(\w+)\s*,\s*(true|false)\s*\)')
    with open(os.path.join(FXDIR, "PxTechniqueTable.cs"), encoding="utf-8") as fh:
        txt = fh.read()
    out = {}
    for m in pat.finditer(txt):
        out[m.group(1)] = {"fx": m.group(2), "scale": float(m.group(4)), "anchor": m.group(7),
                           "main": m.group(8) == "true"}
    return out


def _peak_index(plain_dir, n):
    """峰值帧下标：在 _plain 帧（无背景，只有特效点亮）里取点亮像素最多的一帧。ground 帧背景本身有亮度，不能直接量。"""
    pf = sorted(glob.glob(os.path.join(plain_dir, "f*.ppm")))
    if len(pf) != n or n == 0:
        return n // 2 if n else 0
    best, bi = -1, 0
    for i, f in enumerate(pf):
        im = Image.open(f).convert("RGB")
        c = sum(1 for (r, g, b) in im.getdata() if r + g + b > 24)
        if c > best:
            best, bi = c, i
    return bi


def _dash_line(dr, x0, y0, x1, y1, fill, dash=8, gap=6, width=1):
    if x0 == x1:
        y = min(y0, y1)
        ye = max(y0, y1)
        while y < ye:
            dr.line([(x0, y), (x0, min(ye, y + dash))], fill=fill, width=width)
            y += dash + gap
    else:
        x = min(x0, x1)
        xe = max(x0, x1)
        while x < xe:
            dr.line([(x, y0), (min(xe, x + dash), y0)], fill=fill, width=width)
            x += dash + gap


def gauge(suffix, meta, anchor, frame_dir, out, plain_dir=None, order=34, unit="自身脚下"):
    """实机口径对照帧：取活动峰值帧按 2× 最近邻放大，叠 1 格(=32px) 网格、地面基线、锚点十字、
    1 格高(32px)单位剪影；底部标注贴图格数/锚点/排序层。只加标注，不改特效像素。"""
    files = sorted(glob.glob(os.path.join(frame_dir, "f*.ppm")))
    if not files:
        return None
    src = files[_peak_index(plain_dir or os.path.join(os.path.dirname(frame_dir), "_plain"), len(files))]
    S = GAUGE_SCALE
    w, h, ox, oy = meta["w"], meta["h"], meta["ox"], meta["oy"]
    im = Image.open(src).convert("RGB").resize((w * S, h * S), Image.NEAREST)
    ov = Image.new("RGBA", im.size, (0, 0, 0, 0))
    dr = ImageDraw.Draw(ov)
    # 1 格 = 32px 网格（以锚点为原点向四周铺）
    gcol = (150, 170, 235, 70)
    k = -6
    while ox + k * TILE * S < w * S:
        x = (ox + k * TILE) * S
        if 0 <= x < w * S:
            _dash_line(dr, x, 0, x, h * S, gcol, dash=8, gap=8)
        k += 1
    k = -6
    while oy + k * TILE * S < h * S:
        y = (oy + k * TILE) * S
        if 0 <= y < h * S:
            _dash_line(dr, 0, y, w * S, y, gcol, dash=8, gap=8)
        k += 1
    # 地面基线（贴地 pivot 把画布 y=Oy 这条线钉在锚点上）
    dr.line([(0, oy * S), (w * S, oy * S)], fill=(120, 190, 255, 170), width=2)
    # 单位剪影：1 格高（32px）的人形，脚踩基线、中轴对准锚点
    sil = (120, 190, 255, 130)
    dr.ellipse([(ox - 4) * S, (oy - 32) * S, (ox + 4) * S, (oy - 23) * S], fill=sil)
    dr.rectangle([(ox - 5) * S, (oy - 23) * S, (ox + 5) * S - 1, (oy - 11) * S - 1], fill=sil)
    dr.rectangle([(ox - 4) * S, (oy - 11) * S, (ox - 1) * S - 1, oy * S - 1], fill=sil)
    dr.rectangle([(ox + 1) * S, (oy - 11) * S, (ox + 4) * S - 1, oy * S - 1], fill=sil)
    # 锚点十字
    ax, ay = ox * S, oy * S
    dr.line([(ax - 10, ay), (ax + 10, ay)], fill=(255, 120, 90, 230), width=2)
    dr.line([(ax, ay - 10), (ax, ay + 10)], fill=(255, 120, 90, 230), width=2)
    # 左上角 1 格比例尺
    dr.line([(10, 16), (10 + TILE * S, 16)], fill=(200, 210, 235, 220), width=2)
    dr.line([(10, 11), (10, 21)], fill=(200, 210, 235, 220), width=2)
    dr.line([(10 + TILE * S, 11), (10 + TILE * S, 21)], fill=(200, 210, 235, 220), width=2)
    im = Image.alpha_composite(im.convert("RGBA"), ov).convert("RGB")
    tiles_w, tiles_h = w / float(TILE), h / float(TILE)
    band = 80
    out_im = Image.new("RGB", (w * S, h * S + band), (14, 12, 11))
    out_im.paste(im, (0, 0))
    dd = ImageDraw.Draw(out_im)
    f1, f2 = _font(12), _font(11)

    def fit(txt, font, maxw):
        while txt and dd.textlength(txt, font=font) > maxw:
            txt = txt[:-1]
        return txt

    lines = [
        (f1, (232, 222, 208), "实机口径 · 2× 放大图 · 虚线 1 格=32px（左上=1格）· 贴图 %d×%d px = %.1f×%.1f 格 · order %d"
         % (w, h, tiles_w, tiles_h, order)),
        (f2, (154, 145, 133), "蓝线=地面基线 y=Oy=%d（钉在锚点）· 蓝色人形=1格高 32px 单位剪影（脚踩基线）· 橙十字=锚点：%s" % (oy, unit)),
        (f2, (154, 145, 133), "pivot=(0.5, %d/%d=%.3f) 贴地对齐 · 世界宽=W/32×1=%.1f 格 · 排序层 34 主 / 30 副 / 8 贴地"
         % (oy, h, oy / float(h), tiles_w)),
    ]
    yy = h * S + 6
    for font, col, txt in lines:
        dd.text((8, yy), fit(txt, font, w * S - 16), font=font, fill=col)
        yy += 23
    os.makedirs(os.path.dirname(out), exist_ok=True)
    out_im.save(out)
    return out


def b64(path):
    with open(path, "rb") as fh:
        return base64.b64encode(fh.read()).decode("ascii")


CALIB = """
<details class="calib" open><summary>实机口径（v1.5.6 预览对齐）· 点右上「实机口径」按钮，卡片换成带网格/剪影/基线的对照帧</summary>
<ul>
<li><b>尺寸</b>：1 个特效像素 = 1 个世界像素，<b>32 px = 1 格</b>；贴片世界宽度 = meta.W / 32 × 层缩放（56 条全部 scale=1，例：288×190 画布 = 9.0 × 5.94 格）。</li>
<li><b>锚点</b>：Self = 施法者脚下；Target = 落点；Ground = 落点地面（ctx.Center 下扣 0.35 格落到脚下）；Hand = 施法者手位 self+(0.15, 0.35) 格。</li>
<li><b>贴地 pivot</b>：地面类特效（meta.Bg=="ground"）pivot = (0.5, Oy/H)，画布地面线 y=Oy 钉在锚点上；Hand 层例外取中心 (0.5, 0.5)。</li>
<li><b>排序层</b>：order 34 = 主层，30 = 副层，8 = 贴地层（同一 ScreenLayer 内值越大越靠前；贴地层压在角色脚下、主层之上）。</li>
<li><b>zoom 观感</b>：默认 32px/格（zoom 1×）时与 GIF 原生像素 1:1；镜头放大 2× 时像素等比翻倍（最近邻，实机为点采样），观感一致、只是更粗；预览 GIF 是 0.8× 缩绘，<b>真实密度以原生 30fps 全尺寸 GIF 为准</b>。</li>
<li><b>对照帧怎么读</b>：虚线网格 1 格 = 32px（左上比例尺 = 1 格）；蓝线 = 地面基线；蓝色人形 = 1 格高（32px）单位剪影，脚踩基线、中轴对准锚点；橙十字 = 锚点；底部一行写明贴图格数 / order / pivot。</li>
</ul></details>
"""

CSS = """
:root{--bg:#0d0b0a;--card:#171312;--line:#2a2320;--ink:#e9e0d2;--dim:#9a8d7e;--hot:#ff9b4a}
*{box-sizing:border-box}
body{margin:0;background:var(--bg);color:var(--ink);font:14px/1.6 -apple-system,BlinkMacSystemFont,"PingFang SC","Noto Sans CJK SC",sans-serif}
header{position:sticky;top:0;z-index:5;background:rgba(13,11,10,.94);border-bottom:1px solid var(--line);padding:14px 20px;display:flex;gap:16px;align-items:center;flex-wrap:wrap}
h1{font-size:17px;margin:0;font-weight:600;letter-spacing:.04em}
.sub{color:var(--dim);font-size:12px}
button{background:#201a17;color:var(--ink);border:1px solid var(--line);border-radius:999px;padding:6px 14px;cursor:pointer;font-size:12px}
button.on{background:var(--hot);color:#1a1008;border-color:var(--hot);font-weight:600}
main{padding:16px 20px 80px;max-width:1500px;margin:0 auto}
h2{font-size:15px;margin:26px 0 10px;padding-left:10px;border-left:3px solid var(--hot);letter-spacing:.06em}
h2 span{color:var(--dim);font-weight:400;font-size:12px;margin-left:8px}
.grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(214px,1fr));gap:12px}
.card{background:var(--card);border:1px solid var(--line);border-radius:10px;overflow:hidden;cursor:pointer;position:relative;transition:border-color .15s,transform .15s}
.card:hover{border-color:#5a4636;transform:translateY(-2px)}
.card img{display:block;width:100%;background:#0a0908;image-rendering:pixelated}
.meta{padding:8px 10px 10px}
.name{font-size:13px;font-weight:600}
.name small{color:var(--dim);font-weight:400;margin-left:6px;font-size:11px}
.ph{color:#c9b9a5;font-size:11.5px;line-height:1.5;margin-top:4px;height:52px;overflow:hidden}
.nums{color:#7d7166;font-size:10.5px;margin-top:6px;font-variant-numeric:tabular-nums}
.tag{position:absolute;top:8px;left:8px;background:rgba(13,11,10,.8);border:1px solid var(--line);color:#c9b9a5;font-size:10px;padding:1px 7px;border-radius:999px}
body.blind .name,body.blind .ph{visibility:hidden}
body.blind .card::after{content:"遮名字：只看发生了什么";position:absolute;left:0;right:0;bottom:10px;text-align:center;color:#6b5f54;font-size:11px}
#stage{position:fixed;inset:0;background:rgba(8,7,6,.95);display:none;z-index:20;padding:24px;overflow:auto}
#stage.on{display:block}
#stage .box{max-width:1100px;margin:0 auto;background:var(--card);border:1px solid var(--line);border-radius:12px;padding:16px}
#stage img{width:100%;image-rendering:pixelated;background:#0a0908;border-radius:8px}
#stage .t{font-size:18px;font-weight:600;margin:10px 0 4px}
#stage .p{color:#c9b9a5;margin:8px 0}
#stage .d{color:var(--dim);font-size:12.5px}
#stage .close{float:right}
#stage .gcap{color:var(--dim);font-size:12px;margin:14px 0 6px}
.card img.gaugeimg{display:none}
body.gauge .card img.gifimg{display:none}
body.gauge .card img.gaugeimg{display:block}
details.calib{background:var(--card);border:1px solid var(--line);border-radius:10px;padding:10px 14px;margin:0 0 18px}
details.calib summary{cursor:pointer;font-size:13px;font-weight:600;color:#e9c9a0}
details.calib ul{margin:8px 0 0;padding-left:18px;color:#c9b9a5;font-size:12.5px;line-height:1.75}
details.calib b{color:var(--ink)}
"""

JS = """
const cards=[...document.querySelectorAll('.card')];
const stage=document.getElementById('stage');
cards.forEach(c=>c.addEventListener('click',()=>{
  document.getElementById('stageImg').src=c.dataset.gif;
  document.getElementById('stageGauge').src=c.dataset.gauge||'';
  document.getElementById('stageT').textContent=c.dataset.name+'  '+c.dataset.id;
  document.getElementById('stageP').textContent=c.dataset.ph;
  document.getElementById('stageD').textContent=c.dataset.nums;
  stage.classList.add('on');
}));
document.getElementById('btnBlind').addEventListener('click',e=>{
  document.body.classList.toggle('blind');
  e.currentTarget.classList.toggle('on');
  e.currentTarget.textContent=document.body.classList.contains('blind')?'遮名字：开':'遮名字：关';
});
stage.addEventListener('click',e=>{if(e.target===stage||e.target.classList.contains('close'))stage.classList.remove('on')});
document.addEventListener('keydown',e=>{if(e.key==='Escape')stage.classList.remove('on')});
document.getElementById('btnGauge').addEventListener('click',e=>{
  document.body.classList.toggle('gauge');
  e.currentTarget.classList.toggle('on');
  e.currentTarget.textContent=document.body.classList.contains('gauge')?'实机口径：开':'实机口径：关';
});
cards.forEach(c=>{if(c.dataset.gauge)document.getElementById('stageGauge').src=c.dataset.gauge});
document.querySelectorAll('.lawBtn').forEach(b=>b.addEventListener('click',()=>{
  const on=b.classList.contains('on');
  document.querySelectorAll('.lawBtn').forEach(x=>x.classList.remove('on'));
  document.querySelectorAll('.lawSec').forEach(s=>s.style.display='');
  if(!on){b.classList.add('on');document.querySelectorAll('.lawSec').forEach(s=>{if(s.dataset.law!==b.dataset.law)s.style.display='none'})}
}));
"""


def main():
    laws = load_roster()
    os.makedirs(ASSETS, exist_ok=True)
    metas = load_fx_meta()
    anchors = load_anchors()
    os.makedirs(GAUGE, exist_ok=True)
    all_items, summary = [], {"items": {}, "pairs": []}
    vecs = {}
    for law in laws:
        for it in law["items"]:
            fd = os.path.join(OUTDIR, it["suffix"])
            plain = os.path.join(fd, "_plain")
            st = stats(plain)
            it["stats"] = st or {}
            gif = os.path.join(ASSETS, it["suffix"] + ".gif")
            native = os.path.join(ASSETS, it["suffix"] + "_native.gif")
            if os.path.isdir(os.path.join(fd, "frames")):
                encode_gif(os.path.join(fd, "frames"), gif, native=native)
            it["gif"] = gif if os.path.isfile(gif) else None
            # 实机口径对照帧：锚点/排序层/格数全从 PxTechniqueTable + PxEffectMeta 现取，不另写一份数字
            anc = anchors.get(it["id"])
            m = metas.get(anc["fx"]) if anc else None
            if m and os.path.isdir(os.path.join(fd, "frames")):
                a = anc["anchor"]
                order = 8 if a == "Ground" else (34 if anc["main"] else 30)
                label = {"Self": "施法者脚下", "Target": "落点", "Ground": "落点地面",
                         "Hand": "手位"}.get(a, a)
                gout = os.path.join(GAUGE, it["suffix"] + ".png")
                if gauge(it["suffix"], m, a, os.path.join(fd, "frames"), gout, plain_dir=plain,
                         order=order, unit=label):
                    it["gauge"] = gout
            vecs[it["suffix"]] = layout_vec(plain)
            if st:
                summary["items"][it["suffix"]] = st
            all_items.append(it)
        board(law["items"], OUTDIR, os.path.join(REPO, "verification", "assets",
                                                "tech56_board_%s.png" % law["items"][0]["lawNo"]))
    # 两两相似度
    keys = [k for k in vecs if vecs[k]]
    pairs = []
    for i in range(len(keys)):
        for j in range(i + 1, len(keys)):
            v = similarity(vecs[keys[i]], vecs[keys[j]])
            if v is not None:
                pairs.append((v, keys[i], keys[j]))
    pairs.sort(key=lambda p: -p[0])
    summary["pairs"] = [{"sim": round(p[0], 3), "a": p[1], "b": p[2]} for p in pairs[:25]]
    summary["pair_metric"] = "bbox-normalized layout corr 与整画布 layout corr 的时间平均取大（同 check_all19）"
    with open(SUMMARY, "w", encoding="utf-8") as fh:
        json.dump(summary, fh, ensure_ascii=False, indent=1)

    # 页面
    parts = []
    for law in laws:
        no = law["items"][0]["lawNo"] if law["items"] else ""
        cards = []
        for it in law["items"]:
            st = it.get("stats") or {}
            nums = "%s · %s阶 · %s · dens %.3f" % (it["kind"], it["tier"], it["pattern"], st.get("dens_med", 0))
            g = b64(it["gif"]) if it["gif"] else ""
            gz = b64(it["gauge"]) if it.get("gauge") and os.path.isfile(it["gauge"]) else ""
            tag = "19 已验收" if it["group"] == "19" else ("域技" if it.get("domain") else "本轮")
            cards.append(
                '<div class="card" data-gif="data:image/gif;base64,%s" data-gauge="data:image/png;base64,%s" data-name="%s" data-id="%s" data-ph="%s" data-nums="%s">'
                '<span class="tag">%s</span>'
                '<img class="gifimg" src="data:image/gif;base64,%s" alt="%s" loading="lazy">'
                '<img class="gaugeimg" src="data:image/png;base64,%s" alt="%s 实机口径" loading="lazy">'
                '<div class="meta"><div class="name">%s<small>%s</small></div>'
                '<div class="ph">%s</div><div class="nums">%s</div></div></div>'
                % (g, gz, it["name"], it["id"], it["phenomenon"], nums, tag, g, it["name"], gz, it["name"],
                   it["name"], it["nameEn"], it["phenomenon"], nums))
        parts.append('<section class="lawSec" data-law="%s"><h2>%s<span>%d 条</span></h2><div class="grid">%s</div></section>'
                     % (no, law["name"], len(law["items"]), "".join(cards)))

    law_btns = "".join('<button class="lawBtn" data-law="%s">%s</button>' % (l["items"][0]["lawNo"], l["name"])
                       for l in laws if l["items"])
    calib = CALIB
    html = """<!doctype html><html lang="zh-CN"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>火律技巧特效 · 56 条</title><style>%s</style></head><body>
<header><h1>火律技巧特效 · 56 条</h1>
<div class="sub">19 条已验收 + 37 条本轮 · 判据：不看名字也能读出发生了什么</div>
<button id="btnBlind">遮名字：关</button>
<button id="btnGauge">实机口径：关</button><div class="sub">|</div>%s</header>
<main>%s%s</main>
<div id="stage"><div class="box"><button class="close">关闭 (Esc)</button>
<div class="t" id="stageT"></div><img id="stageImg" alt="">
<div class="p" id="stageP"></div><div class="d" id="stageD"></div>
<div class="gcap">实机口径对照（静止帧）：虚线 32px=1格网格 · 蓝线地面基线 · 蓝色人形 = 1格高单位剪影 · 橙十字 = 锚点</div>
<img id="stageGauge" alt="实机口径"></div></div>
<script>%s</script></body></html>""" % (CSS, law_btns, "".join(parts), calib, JS)
    with open(HTML, "w", encoding="utf-8") as fh:
        fh.write(html)
    print(json.dumps({"html": HTML, "bytes": os.path.getsize(HTML),
                      "items": len(all_items),
                      "top_pairs": summary["pairs"][:5]}, ensure_ascii=False))
    return 0


if __name__ == "__main__":
    sys.exit(main())