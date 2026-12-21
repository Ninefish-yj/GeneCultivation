#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""火元素图集 v2：图元底图全部来自**真手绘来源**（slash8 已抠的 6 本帧书切件）。

为什么推倒重来：
  v1 的图元是"抖动多边形 + 收细笔触"程序画的：小、单层、只用 1–2 阶色、边缘细，
  程序画不出 slash8 那种手绘体量；索引染色只解决"颜色对不对"，替代不了"造型好不好看"。
  v2 只允许程序做：切件 / 缩放 / 旋转 / 位移 / 按色板上色 / 合成。

口径：
  - 底图来自 `GameResources/fx/ytbook/{longkou_flight,longkou_blast,blast_core,fire_wave}.pxb`
    —— 这些帧书本身是从 slash8 真帧抠出来的（剪影已清）。
  - 每件烘成**索引帧**（每像素存"该色板第几阶"），运行时按条目色板上色。
  - 每次切件后按亮度分位映射到 0..7 八阶，保证自带暗红→橙→黄→白热 4 阶以上。

用法：
    python3 tools/pxfx_book/build_fire_atlas_src.py            # 出图（覆盖 GameResources/fx/ytbook/*.pxb）
    python3 tools/pxfx_book/build_fire_atlas_src.py --preview /tmp/atlas_v2.png
"""
import argparse
import os
import sys

import numpy as np
from PIL import Image, ImageFilter, ImageOps

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pxb_io import read_pxb  # noqa: E402
from pxb2 import write_v2, read_any  # noqa: E402  # 直接出 v2 索引帧书（4bit 序号 + 4bit alpha，裁边 + RLE + zlib）

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
BOOK = os.path.join(REPO, 'GameResources', 'fx', 'ytbook')
# 素材原件（真手绘帧书）不进包体：它们只在烘焙时被读一次，运行时用的是切出来的图元。
# 因此 blast_core / fire_wave / fire_orb / dragon_spear 放在 tools 下；longkou_flight / longkou_blast
# 既是素材也是 ⑦ 的运行时帧书，仍在 ytbook 里。这里两个目录都查。
SRC_BOOKS = [os.path.join(os.path.dirname(os.path.abspath(__file__)), 'src_books'), BOOK]


def src_book(name):
    """素材帧书路径（v1/v2 都能读，见 pxb2.read_any）。"""
    for d in SRC_BOOKS:
        p = os.path.join(d, name + '.pxb')
        if os.path.exists(p):
            return read_any(p)
    raise SystemExit('缺素材帧书：' + name)


# ───────────────────────── 工具 ─────────────────────────

def feather_radial(im, inner=0.62, outer=1.0):
    """椭圆径向羽化：把方框裁切边收掉，只留中间那团火。"""
    a = np.asarray(im).astype(np.float32)
    h, w = a.shape[:2]
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    dx = (xx - (w - 1) / 2.0) / (w / 2.0)
    dy = (yy - (h - 1) / 2.0) / (h / 2.0)
    d = np.sqrt(dx * dx + dy * dy)
    k = np.clip((outer - d) / max(outer - inner, 1e-3), 0, 1)
    k = k * k * (3 - 2 * k)
    a[..., 3] *= k
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), 'RGBA')


def feather_edge(im, l=0.0, r=0.0, t=0.0, b=0.0):
    a = np.asarray(im).astype(np.float32)
    h, w = a.shape[:2]
    xs = np.arange(w, dtype=np.float32)
    ys = np.arange(h, dtype=np.float32)
    fx = np.ones(w, np.float32)
    fy = np.ones(h, np.float32)
    if l > 0:
        fx *= np.clip(xs / max(l * w, 1e-3), 0, 1)
    if r > 0:
        fx *= np.clip((w - 1 - xs) / max(r * w, 1e-3), 0, 1)
    if t > 0:
        fy *= np.clip(ys / max(t * h, 1e-3), 0, 1)
    if b > 0:
        fy *= np.clip((h - 1 - ys) / max(b * h, 1e-3), 0, 1)
    a[..., 3] *= np.outer(fy, fx)
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), 'RGBA')


def kill_dark_halo(im, gate=0.42):
    """去掉裁切带来的"暗底方框"：把暗部像素的 alpha 压到 0，只留火本体。

    不这么做，爆心/烟这类从整幅爆焰里切的件会把整块方框带进来，实机是一块黑板子。
    """
    a = np.asarray(im).astype(np.float32)
    lum = 0.299 * a[..., 0] + 0.587 * a[..., 1] + 0.114 * a[..., 2]
    al = a[..., 3]
    vis = al > 4
    if not vis.any():
        return im
    hi = np.percentile(lum[vis], 88)
    lo = max(0.0, hi * (1.0 - gate))
    t = np.clip((lum - lo) / max(hi - lo, 1e-3), 0, 1)
    t = t * t * (3 - 2 * t)
    a[..., 3] = np.clip(al * t, 0, 255)
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), 'RGBA')


def kill_dark_abs(im, lum_min=38.0):
    """按绝对亮度清暗部：把真帧里的黑色剪影/地面暗带彻底去掉（相对门限清不掉纯黑块时用它）。"""
    a = np.asarray(im).astype(np.float32)
    lum = 0.299 * a[..., 0] + 0.587 * a[..., 1] + 0.114 * a[..., 2]
    t = np.clip((lum - lum_min) / max(lum_min * 0.5, 1.0), 0, 1)
    a[..., 3] = np.clip(a[..., 3] * t, 0, 255)
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), 'RGBA')


def trim_alpha(im, thresh=6):
    a = np.asarray(im)
    m = a[..., 3] > thresh
    if not m.any():
        return im
    ys, xs = np.where(m)
    return im.crop((xs.min(), ys.min(), xs.max() + 1, ys.max() + 1))


def resize(im, w=None, h=None, keep_aspect=True):
    iw, ih = im.size
    if w and h:
        return im.resize((int(w), int(h)), Image.LANCZOS)
    if w:
        h = int(round(ih * w / iw))
        return im.resize((int(w), int(h)), Image.LANCZOS)
    w = int(round(iw * h / ih))
    return im.resize((int(w), int(h)), Image.LANCZOS)


def to_index_frame(im, levels=8, band=None, gamma=1.0):
    """把彩色件导成索引件：亮度按分位映射到 0..levels-1，alpha 原样保留。

    band=(lo,hi) 把该件只压进色板的一段：烟只许 1..3 阶（否则真帧的亮烟被拉满 8 阶，
    实机上是一团白棉花），灼痕只许 1..2 阶，白热芯 4..7 阶。整条特效合起来才是
    暗红→橙→黄→白热 4 阶以上，而不是"每件都从黑到白"。
    """
    a = np.asarray(im).astype(np.float32)
    r, g, b, al = a[..., 0], a[..., 1], a[..., 2], a[..., 3]
    lum = 0.299 * r + 0.587 * g + 0.114 * b
    vis = al > 8
    if not vis.any():
        return im
    lo, hi = np.percentile(lum[vis], 2), np.percentile(lum[vis], 99.2)
    if hi - lo < 1e-3:
        hi = lo + 1.0
    t = np.clip((lum - lo) / (hi - lo), 0, 1)
    if gamma != 1.0:
        t = np.power(t, gamma)          # gamma>1：把中间调压向低阶，只让最亮的尖上高阶
    lo_i, hi_i = (0, levels - 1) if band is None else band
    idx = np.clip(np.round(lo_i + t * (hi_i - lo_i)), lo_i, min(hi_i, levels - 1)).astype(np.uint8)
    out = np.dstack([idx * 17, idx * 17, idx * 17, np.clip(al, 0, 255).astype(np.uint8)])
    return Image.fromarray(out, 'RGBA')


def square(im):
    """居中补成正方形画布（火星/爆心团必须方，否则锚点会偏）。"""
    n = max(im.size)
    c = Image.new('RGBA', (n, n), (0, 0, 0, 0))
    c.alpha_composite(im, ((n - im.width) // 2, (n - im.height) // 2))
    return c


def unify(frames):
    """同一本书的所有帧必须同尺寸（.pxb 只存一次 w/h）：统一到最大画布、居中。"""
    W = max(f.width for f in frames)
    H = max(f.height for f in frames)
    out = []
    for f in frames:
        if f.size == (W, H):
            out.append(f)
            continue
        canvas = Image.new('RGBA', (W, H), (0, 0, 0, 0))
        canvas.alpha_composite(f, ((W - f.width) // 2, (H - f.height) // 2))
        out.append(canvas)
    return out


def index_levels(im):
    a = np.asarray(im)
    vis = a[..., 3] > 8
    v = a[..., 0][vis]
    return sorted(set((v // 17).tolist()))


# ───────────────────────── 切件定义 ─────────────────────────

def build():
    flight = src_book('longkou_flight')
    blast = src_book('longkou_blast')
    core = src_book('blast_core')
    wave = src_book('fire_wave')[0]
    orb = src_book('fire_orb')[0]
    spear = src_book('dragon_spear')[0]
    out = {}

    # ① 主体弧段（多角度）：fire_wave 真手绘横焰放大后**按角度烘若干帧**。
    #    运行时 Blit 不能旋转，所以弧的弯曲只能靠"预烘多角度切片沿路径摆"实现。
    arcs = []
    base = resize(wave, w=300)
    base = feather_edge(base, l=0.06, r=0.06)
    for ang in (-52, -38, -26, -13, 0, 13, 26, 38, 52):
        arcs.append(to_index_frame(base.rotate(ang, expand=True, resample=Image.BICUBIC),
                                   band=(1, 6), gamma=2.25))
    out['arc_rot'] = arcs

    # ①a 弧环（真手绘厚焰环）：longkou_flight 里那条 C 形厚焰带，
    #    运行时用 sx>sy 拉成"宽而浅"的弧面——弯曲、有厚度、有黄芯，靠的是这一件，
    #    而不是把直火带重复铺成梳齿。
    rings = []
    for f in (6, 10, 14, 18, 22, 26):
        c = flight[min(len(flight) - 1, f)].crop((0, 8, 268, 268))
        c = trim_alpha(c, 12)
        c = kill_dark_halo(c, 0.30)
        c = square(c)
        c = resize(c, w=300)
        rings.append(to_index_frame(c, band=(1, 6), gamma=2.15))

    # ①a1 弧身 / 弧芯：把 longkou_flight 的厚焰环只取下半段 -> 一弯"笑口"弧，
    #    同一形状烘两份：body（暗红→橙，1..4 阶）与 core（亮芯，4..6 阶，按亮度腐蚀出来）。
    #    运行时 body 放大压底、core 叠在上面，弧才有"厚度 + 亮芯"，而不是一条线。
    def crescent(im, keep=0.60):
        c = trim_alpha(im, 12)
        c = kill_dark_halo(c, 0.25)
        c = square(c)
        w0, h0 = c.size
        c = c.crop((0, int(h0 * (1.0 - keep)), w0, h0))
        c = feather_edge(c, t=0.30, l=0.05, r=0.05)
        c = trim_alpha(c, 8)
        return resize(c, w=360)

    bodies, cores = [], []
    for f in (6, 9, 12, 15, 18, 21):
        src = flight[min(len(flight) - 1, f)].crop((0, 8, 268, 268))
        cres = crescent(src)
        bodies.append(to_index_frame(cres, band=(1, 4), gamma=1.55))
        a = np.asarray(cres.convert('RGBA')).astype(np.float32)
        lum = a[..., 0] * 0.3 + a[..., 1] * 0.6 + a[..., 2] * 0.1
        vis = a[..., 3] > 40
        if vis.any():
            thr = np.percentile(lum[vis], 72)
            cored = a.copy()
            cored[..., 3] = np.where(lum >= thr, a[..., 3], 0)
            ci = Image.fromarray(np.clip(cored, 0, 255).astype(np.uint8), 'RGBA')
            ci = ci.filter(ImageFilter.MaxFilter(3))      # 亮芯胀 1px，别细成丝
            ci = trim_alpha(ci, 8)
            cores.append(to_index_frame(ci, band=(4, 6), gamma=1.35))
        else:
            cores.append(to_index_frame(cres, band=(4, 6)))

    # ①a2 弧月：把上面那条厚焰环只取**下半段**，烘成一弯"笑口"月牙。
    #    横扫要的是"宽而浅、中间低两端高"的一道弧，不是闭合环；运行时再 sx 拉宽。
    cres = []
    for f in (8, 12, 16, 20, 24, 28):
        c = flight[min(len(flight) - 1, f)].crop((0, 8, 268, 268))
        c = trim_alpha(c, 12)
        c = kill_dark_halo(c, 0.30)
        c = square(c)
        w0, h0 = c.size
        c = c.crop((0, int(h0 * 0.42), w0, h0))
        c = feather_edge(c, t=0.22, l=0.04, r=0.04)
        c = trim_alpha(c, 10)
        c = resize(c, w=320)
        cres.append(to_index_frame(c, band=(1, 6), gamma=2.15))

    # ①a3 弧面生长（arc_swell）：真火带**弯成月牙**并按扫程逐帧"长出来"。
    #    为什么不是把直火带重复铺：重复铺会露出同一笔触的梳齿，也不弯。
    #    这里只做几何（横向位移弯弧 + 按真实 alpha 生成毛边生长前沿），
    #    造型与笔触全部来自 fire_wave 真帧。
    swell = []
    band = resize(wave, w=460)
    bw, bh = band.size
    canvas_w, canvas_h = 480, 250
    src = np.asarray(band.convert('RGBA')).astype(np.float32)
    xs = np.arange(bw, dtype=np.float32)
    curve = 52.0 * np.power((xs - (bw - 1) * 0.5) / ((bw - 1) * 0.5), 2)   # 两端上翘 -> 笑口弧
    warped = np.zeros((canvas_h, canvas_w, 4), np.float32)
    oy = (canvas_h - bh) // 2
    for x in range(bw):
        sh = int(round(curve[x]))
        y0 = oy + sh
        if y0 < 0 or y0 + bh > canvas_h:
            continue
        warped[y0:y0 + bh, x] = src[:, x]
    wim = Image.fromarray(np.clip(warped, 0, 255).astype(np.uint8), 'RGBA')
    wa = warped[..., 3]
    an = wa / max(1.0, wa.max())
    for k in range(9):
        xk = 70.0 + (430.0 - 70.0) * (k / 8.0)
        ramp = np.clip((xk - np.arange(canvas_w)) / 72.0, 0, 1)
        ramp = np.power(ramp, 0.75) * (0.35 + 0.65 * an)
        a2 = np.clip(wa * ramp, 0, 255)   # ramp 已含列渐变 × 逐像素真实 alpha 噪声
        f = np.dstack([warped[..., 0], warped[..., 1], warped[..., 2], a2]).astype(np.uint8)
        fi = Image.fromarray(f, 'RGBA')
        fi = kill_dark_halo(fi, 0.35)
        swell.append(to_index_frame(fi, band=(1, 6), gamma=2.20))

    # ①a4 弹体火球（comet_orb）：fire_orb 真帧小火焰球放大——红边、黄体、白芯，
    #     天然就是"白热头"该有的样子，不用程序画圆。
    o = orb.copy()
    o = kill_dark_halo(o, 0.70)
    o = kill_dark_abs(o, 36.0)
    o = trim_alpha(o, 8)
    o = square(o)
    o = resize(o, w=240)
    out['comet_orb'] = [to_index_frame(o, band=(1, 5), gamma=2.55)]

    # ①a5 尾焰火带（flame_ribbon）：dragon_spear 左段那条厚焰，锚在右端，
    #     贴在弹体后方往左拖——比"细扁条"厚一个量级。
    rib = spear.crop((0, 0, 206, 128))
    rib = kill_dark_halo(rib, 0.72)
    rib = kill_dark_abs(rib, 36.0)
    rib = trim_alpha(rib, 8)
    rib = resize(rib, w=320)
    out['flame_ribbon'] = [to_index_frame(rib, band=(1, 6), gamma=2.30)]

    # ①b 爆心团：round 火球（不压扁），命中帧的主体体量
    bursts = []
    for f in (4, 5, 6, 7, 8, 9):
        src = core[min(len(core) - 1, f)]
        c = src.crop((16, 10, 224, 176))   # 上/下都收：真帧底部那根亮柱是直的，留着会读成一根白杆
        c = feather_radial(c, inner=0.62, outer=1.0)
        c = kill_dark_halo(c, 0.45)
        c = kill_dark_abs(c, 42.0)
        c = trim_alpha(c, 10)
        c = resize(c, w=280)
        c = square(c)
        bursts.append(to_index_frame(c, band=(1, 5), gamma=2.75))
    out['blast_burst'] = bursts

    # ①c 弹体火团：爆心后段那几帧"没炸开的火球"（真帧，带亮斑与暗红褶），最像"白热头"
    heads = []
    for f in (10, 11, 12, 13):
        src = core[min(len(core) - 1, f)]
        c = src.crop((10, 14, 230, 208))
        c = feather_radial(c, inner=0.66, outer=1.0)
        c = kill_dark_halo(c, 0.30)
        c = kill_dark_abs(c, 40.0)
        c = trim_alpha(c, 10)
        c = square(c)
        c = resize(c, w=280)
        heads.append(to_index_frame(c, band=(1, 6), gamma=2.10))

    # ② 白热芯：爆心的白热团（blast_core 中段），径向羽化后放大
    #    取 8 帧做"胀—亮—收"，运行时按进度取帧
    cores = []
    for f in range(8):
        src = core[min(len(core) - 1, f * 2)]
        c = src.crop((30, 30, 210, 210))
        c = feather_radial(c, inner=0.55, outer=0.96)
        c = kill_dark_halo(c)
        c = trim_alpha(c, 10)
        c = resize(c, w=200)
        cores.append(to_index_frame(c, band=(3, 7), gamma=1.90))
    out['white_core'] = cores

    # ③ 烟：爆后段的暗烟团（longkou_blast 尾帧），羽化后放大
    smokes = []
    for f in (11, 12, 13, 14, 14, 14):
        c = blast[min(14, f)].crop((150, 40, 430, 250))
        c = feather_radial(c, inner=0.60, outer=1.0)
        c = kill_dark_halo(c, 0.55)
        c = trim_alpha(c, 8)
        c = resize(c, w=240)
        smokes.append(to_index_frame(c, band=(1, 3)))
    out['smoke_puff'] = smokes

    # ④ 火星：从爆开帧里自动找小亮点，切 20×20
    embers = []
    for f in (4, 5, 6):
        arr = np.asarray(blast[f].convert('RGBA')).astype(np.int16)
        al = arr[..., 3]
        lum = arr[..., 0] * 0.3 + arr[..., 1] * 0.6 + arr[..., 2] * 0.1
        mask = (al > 140) & (lum > 150)
        # 按 20×20 网格统计，取最亮的三个格子
        h, w = al.shape
        cells = []
        for gy in range(0, h - 20, 20):
            for gx in range(0, w - 20, 20):
                s = mask[gy:gy + 20, gx:gx + 20].sum()
                if 3 <= s <= 120:
                    cells.append((s, gx, gy))
        cells.sort(reverse=True)
        for s, gx, gy in cells[:3]:
            c = blast[f].crop((gx, gy, gx + 20, gy + 20))
            c = kill_dark_halo(c, 0.6)          # 20×20 切块整块都有微光，不去掉就是一块方砖
            c = feather_radial(c, inner=0.30, outer=0.95)
            c = trim_alpha(c, 6)
            c = resize(c, w=28)
            c = square(c)
            embers.append(to_index_frame(c, band=(4, 7)))
    out['ember_grain'] = embers

    # ⑤ 灼痕：爆后帧底部的贴地暗斑条
    scorches = []
    for f in (10, 12, 14):
        c = blast[f].crop((150, 215, 470, 258))
        c = feather_edge(c, l=0.12, r=0.12, t=0.25, b=0.10)
        c = kill_dark_halo(c, 0.5)
        c = resize(c, w=320)
        scorches.append(to_index_frame(c, band=(1, 2)))
    out['scorch_patch'] = scorches

    # ⑥ 火舌：焰带右端的翘起火尖（真手绘），放大
    tongue = wave.crop((150, 30, 250, 105))
    tongue = feather_edge(tongue, l=0.18, r=0.12, t=0.12, b=0.16)
    tongue = kill_dark_halo(tongue, 0.80)
    tongue = kill_dark_abs(tongue, 42.0)
    tongue = trim_alpha(tongue, 14)
    tongue = resize(tongue, w=180)
    out['flame_tongue'] = [to_index_frame(tongue, band=(2, 6), gamma=2.05)]

    # ⑦ 直刺束：焰带左端那条细长火线
    thrust = wave.crop((0, 20, 180, 90))
    thrust = feather_edge(thrust, l=0.10, r=0.12, t=0.18, b=0.20)
    thrust = kill_dark_halo(thrust, 0.85)
    thrust = kill_dark_abs(thrust, 42.0)
    thrust = trim_alpha(thrust, 14)
    thrust = resize(thrust, w=220)
    out['streak_thrust'] = [to_index_frame(thrust, band=(2, 6), gamma=2.00)]

    # ⑦b 尾焰（镜像版直刺束）：锚在**右端**，贴在弹体后方往左拖；Blit 不能翻转，所以烘一份镜像
    tail = ImageOps.mirror(thrust)
    out['streak_tail'] = [to_index_frame(tail, band=(1, 6), gamma=2.10)]

    # ⑧ 环/弧：飞行帧右半的弯焰（旋转成横向弧，做"贴地环/推进弧"）
    ring_src = flight[12].crop((150, 20, 320, 250))
    ring = ring_src.rotate(-90, expand=True)
    ring = feather_radial(ring, inner=0.72, outer=1.0)
    ring = kill_dark_halo(ring, 0.5)
    ring = trim_alpha(ring, 8)
    ring = resize(ring, w=280)
    out['shock_ring'] = [to_index_frame(ring, band=(2, 4))]

    for k in list(out):
        out[k] = unify(out[k])
    return out


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--preview', default='')
    ap.add_argument('--out', default=BOOK)
    args = ap.parse_args()
    books = build()
    total = 0
    for name, frames in books.items():
        path = os.path.join(args.out, name + '.pxb')
        write_v2(path, frames, mode='index')
        size = os.path.getsize(path)
        total += size
        lv = index_levels(frames[len(frames) // 2])
        print('%-14s %2d frames %sx%s %6.1f KB  levels=%s' % (
            name, len(frames), frames[0].width, frames[0].height, size / 1024.0, lv))
    print('atlas total %.1f KB (%d books)' % (total / 1024.0, len(books)))
    if args.preview:
        pad = 8
        W = max(f.width for fr in books.values() for f in fr) + pad
        rows = []
        for name, frames in books.items():
            rows.append(frames)
        H = sum(max(f.height for f in row) + pad for row in rows)
        sheet = Image.new('RGBA', (W * 8, H), (16, 12, 18, 255))
        y = 0
        for row in rows:
            x = 0
            for f in row[:8]:
                sheet.alpha_composite(f, (x, y))
                x += W
            y += max(f.height for f in row) + pad
        sheet.convert('RGB').save(args.preview)
        print('preview ->', args.preview)


if __name__ == '__main__':
    main()
