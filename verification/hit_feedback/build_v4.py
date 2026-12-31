#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
受击特效 v4 —— 按模组里已有但**从未接线**的 `PxHitFlash`（受击闪光）复刻。

发现：`Code/Combat/Fx/PixelFx/PxHitFlash.cs` 才是这套像素库里定义的「受击」：
落点热爆发（1 帧全白 → 拉长尖刺）＋ 7 条**扎向身体**的漫画冲击线（白芯红边）
＋ 胸口周身辉光（白热转绯、指数冷却），0.5s 一次性、ground 层。
它只注册了 hit-spark（命中火花）进 PxEffect，hit-flash 从没进过 PxEffect，主链路也没挂。

本脚本按源码 1:1 复刻三个候选：
  A 原色复刻（血/绯红系，忠实 PxHitFlash）
  B 阶位色版（同结构，调色板换 TierTint.Of(13) 金系，符合「额外命中特效跟随主元素/阶位色」）
  C 收紧版（同结构，时长 0.30s、辉光半径减半、冲击线减到 5 条）

用法： cd verification/hit_feedback && python3 build_v4.py
"""
import math
import os

import numpy as np
from PIL import Image, ImageDraw

import build_preview as B

TILE, GY, AX, TX0 = B.TILE, B.GY, B.AX, B.TX0
W, H = B.W, B.H
CELL = 5
FPS = 24
TAU = 2 * math.pi

# PxHitFlash sprite 空间：80×64，原点(40,54)= 角色脚底中点
SPX, SPY, SOX, SOY = 80, 64, 40, 54
PXK = 1.15                     # 1 sprite px = 1.15 预览 px

RED = ["#14040a", "#3a0a14", "#6a101c", "#a01824", "#d42a30", "#ff5a50", "#ff9a8a"]
GOLD = ["#1a1206", "#3d2a08", "#6b4a08", "#b07d10", "#e0a92a", "#ffc947", "#ffd777"]
WHITE = (255, 255, 255)


def hexc(s):
    return tuple(int(s[i:i + 2], 16) for i in (1, 3, 5))


def pal(names):
    return [hexc(n) for n in names]


# ---------------------------------------------------------------- 像素画布原语

CHEST = (TX0, GY - 28.0)       # sprite 坐标 (0,-16)（胸口）落到的画布位置


def sx(x):                     # sprite x → 画布 x
    return CHEST[0] + x * PXK


def sy(y):                     # sprite y → 画布 y（向下为正）
    return CHEST[1] + (y + 16.0) * PXK


def pset(c, x, y, col, a=1.0):
    px, py = int(round(x)), int(round(y))
    if 0 <= px < W and 0 <= py < H and a > 0.01:
        c[py, px] = c[py, px] * (1.0 - a) + np.array(col, np.float32) * a


def pline(c, x0, y0, x1, y1, colfn):
    n = int(max(abs(x1 - x0), abs(y1 - y0)) * 2) + 1
    for i in range(n + 1):
        u = i / float(n)
        x = x0 + (x1 - x0) * u
        y = y0 + (y1 - y0) * u
        pset(c, sx(x), sy(y), colfn(u))


def ppoly(c, pts, colfn):
    """在画布空间做三角形填充（顶点已按 PXK 映射），避免缩放后留下针孔。"""
    cp = [(sx(p[0]), sy(p[1])) for p in pts]
    xs = [p[0] for p in cp]; ys = [p[1] for p in cp]
    x0, x1 = int(math.floor(min(xs))), int(math.ceil(max(xs)))
    y0, y1 = int(math.floor(min(ys))), int(math.ceil(max(ys)))
    (ax_, ay), (bx, by), (cx2, cy2) = cp
    den = (by - cy2) * (ax_ - cx2) + (cx2 - bx) * (ay - cy2)
    if abs(den) < 1e-6:
        return
    col = colfn(0.0)
    for yy in range(max(0, y0), min(H, y1 + 1)):
        for xx in range(max(0, x0), min(W, x1 + 1)):
            px, py = xx + 0.5, yy + 0.5
            w0 = ((by - cy2) * (px - cx2) + (cx2 - bx) * (py - cy2)) / den
            w1 = ((cy2 - ay) * (px - cx2) + (ax_ - cx2) * (py - cy2)) / den
            w2 = 1.0 - w0 - w1
            if min(w0, w1, w2) >= -0.04:
                pset(c, px, py, col, 1.0)


def pglow(c, x, y, r, col, a):
    if a <= 0.01:
        return
    cxp, cyp = sx(x), sy(y)
    rp = r * PXK
    x0 = max(0, int(cxp - rp)); x1 = min(W, int(cxp + rp) + 1)
    y0 = max(0, int(cyp - rp)); y1 = min(H, int(cyp + rp) + 1)
    if x0 >= x1 or y0 >= y1:
        return
    ys, xs = np.mgrid[y0:y1, x0:x1].astype(np.float32)
    d = np.hypot(xs - cxp, ys - cyp) / rp
    k = np.clip(1.0 - d, 0.0, 1.0) ** 2.3 * a * 0.40
    c[y0:y1, x0:x1] += (k * 255.0)[..., None] * (np.array(col, np.float32) / 255.0)


# ---------------------------------------------------------------- PxHitFlash 复刻

class Rng:
    def __init__(self, seed):
        self.s = seed

    def next(self):
        self.s = (self.s * 1103515245 + 12345) & 0x7FFFFFFF
        return self.s / float(0x7FFFFFFF)

    def range(self, a, b):
        return a + (b - a) * self.next()


def hit_flash_lines(p, n_lines=7, seed=17):
    r = Rng(seed)
    la, ld, ll, lt0 = [], [], [], []
    for i in range(n_lines):
        la.append(-math.pi - 0.3 + ((i + r.range(0.25, 0.75)) / n_lines) * (math.pi + 0.6))
        ld.append(r.range(15.0, 19.0))
        ll.append(r.range(6.0, 9.0))
        lt0.append(r.range(0.0, 0.04))
    return la, ld, ll, lt0


def draw_hit_flash(c, t, c7, lines, glow_r=26.0, side=1, boost=1.0):
    la, ld, ll, lt0 = lines
    cx, cy = 0.0, -16.0
    hx, hy = cx + side * 12.0, cy - 5.0
    # 落点热爆发
    if t < 0.07:
        big = 1.0 if t < 0.035 else 1.3
        cold = 0.0 if t < 0.035 else 1.0
        for i in range(8):
            a = (i / 8.0) * TAU + 0.2
            L = (4.0 if i % 2 else 9.0) * big * boost
            def cf(u, cold=cold):
                if u < 0.45 and cold == 0.0:
                    return WHITE
                return c7[6] if u < 0.75 else c7[4]
            pline(c, hx + math.cos(a) * L * 0.45 * cold, hy + math.sin(a) * L * 0.45 * cold,
                  hx + math.cos(a) * L, hy + math.sin(a) * L, cf)
        if cold == 0.0:
            for dx, dy in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)):
                pset(c, sx(hx + dx), sy(hy + dy), WHITE)
        pglow(c, hx, hy, 14.0, c7[6], 1.7 * (1.0 - t / 0.07))
    # 漫画冲击线：扎向身体后消失
    for i in range(len(la)):
        u = (t - lt0[i]) / 0.16
        if u < 0.0 or u >= 1.0:
            continue
        d0 = ld[i] - 6.0 * (1 - (1 - u) ** 3)
        L = ll[i] * (1 - u)
        if L < 1:
            continue
        ca, sa = math.cos(la[i]), math.sin(la[i]) * 1.15
        w = (2.8 - 1.6 * u) / 2.0 * boost
        nx, ny = -sa * w, ca * w
        ex, ey = cx + ca * (d0 + L), cy + sa * (d0 + L)
        px0, py0 = cx + ca * d0, cy + sa * d0
        ppoly(c, [(px0 - ca, py0 - sa), (ex + nx * 1.5 + ca, ey + ny * 1.5 + sa),
                  (ex - nx * 1.5 + ca, ey - ny * 1.5 + sa)], lambda _u: c7[3])
        def cf(u=u):
            return WHITE if u < 0.5 else c7[6]
        ppoly(c, [(px0, py0), (ex + nx, ey + ny), (ex - nx, ey - ny)], cf)
    # 周身辉光
    k = math.exp(-t / 0.08)
    if k > 0.02 and glow_r > 0:
        pglow(c, cx, cy, glow_r, WHITE if t < 0.058 else c7[5], 1.1 * k)


# ---------------------------------------------------------------- 三版

VARIANTS = {
    "A": dict(title="A · 受击闪光（原色复刻）", gif="受击特效v4_A_受击闪光原色.gif",
              pal=RED, lines=7, glow=26.0, dur=0.50,
              specs=["落点热爆发：0.035s 前全白 5 点 + 8 根长短尖刺（4/9px），之后转绯",
                     "7 条漫画冲击线从四周**扎向**身体，根部白芯、外缘 #a01824，0.16s 逐条没入",
                     "胸口周身辉光 26px：白热 → #ff5a50 → 指数冷却（τ=0.08s）",
                     "整体 0.5s 一次性、ground 层；86×64 空间约 1.3 格"]),
    "B": dict(title="B · 受击闪光（阶位色版）", gif="受击特效v4_B_受击闪光阶位色.gif",
              pal=GOLD, lines=7, glow=26.0, dur=0.50,
              specs=["结构与 A 完全一致，只把调色板换成 13 阶金色系（#b07d10 / #ffc947 / #ffd777）",
                     "符合「额外命中特效颜色必须跟随攻击方主元素/阶位色」的既有口径",
                     "其余：落点白热、7 条扎入冲击线、辉光 26px、0.5s"],
              ),
    "D": dict(title="D · 受击闪光 + 身体受击层", gif="受击特效v4_D_受击闪光身体层.gif",
              pal=RED, lines=7, glow=30.0, dur=0.36, boost=1.55,
              specs=["把移植时被砍掉的 actor 层补回来：受击者本人 1 帧提白（0.62）→ 0.18s 内泛绯褪去",
                     "只染受击者自己的 45×60px，不染全屏、不做明暗频闪，屏幕平均亮度几乎不动",
                     "其余与 A 相同：落点白爆、7 条扎入冲击线、胸口辉光 26px",
                     "时长 0.36s；这是「被打到」最直观的一版，代价是破了「人物不闪」这条线"]),
    "C": dict(title="C · 受击闪光（收紧版）", gif="受击特效v4_C_受击闪光收紧.gif",
              pal=RED, lines=5, glow=13.0, dur=0.30,
              specs=["落点热爆发原样保留（这是最像「被打到」的部分）",
                     "冲击线 7 → 5 条，0.16s → 0.12s 收，辉光 26 → 13px",
                     "总时长 0.5 → 0.30s，减少每场战斗的特效存留量",
                     "适合普攻每一下都用；A/B 更适合重击"]),
}


def _mix(a, b, k):
    return tuple(a[i] + (b[i] - a[i]) * k for i in range(3))


def _tint_pal(pal_, wk, rk):
    out = {}
    for ch, col in pal_.items():
        c = _mix(col, (255, 255, 255), wk)
        c = _mix(c, (250, 62, 58), rk)
        out[ch] = tuple(int(round(v)) for v in c)
    return out


def body_tint(t):
    """返回 (提白量, 泛绯量) —— 只作用于受击者本体。"""
    if t < 0.0:
        return 0.0, 0.0
    if t < 0.042:
        return 0.50, 0.0
    u = min(1.0, (t - 0.042) / 0.16)
    return 0.50 * (1 - u) ** 2.4, 0.38 * (1 - u) ** 1.4


def render(t, kind):
    v = VARIANTS[kind]
    c = B.TERRAIN.copy()
    B.stamp_shadow(c, AX, GY + 1.0, 23, 6)
    B.stamp_shadow(c, TX0, GY + 1.0, 23, 6, 0.72)
    B.stamp_unit(c, AX, GY, B.UNIT_PAT, B.ATK_COL, cell=CELL)
    wk, rk = body_tint(t) if kind == "D" else (0.0, 0.0)
    tgt = _tint_pal(B.TGT_COL, wk, rk) if (wk > 0 or rk > 0) else B.TGT_COL
    B.stamp_unit(c, TX0, GY, B.UNIT_PAT, tgt, cell=CELL)
    tt = t * (0.50 / v["dur"]) if v["dur"] != 0.50 else t
    if 0.0 <= tt <= 0.5:
        c7 = pal(v["pal"])
        lines = hit_flash_lines(None, v["lines"], 17)
        draw_hit_flash(c, tt, c7, lines, glow_r=v["glow"], boost=v.get("boost", 1.0))
    return Image.fromarray(np.clip(c, 0, 255).astype(np.uint8))


CB = (int(TX0 - 150), int(GY - 190), int(TX0 + 150), int(GY + 30))


def frame_for(kind, t, label=True):
    im = render(t, kind).crop(CB).resize((300, 300), Image.LANCZOS)
    if label:
        d = ImageDraw.Draw(im)
        d.rounded_rectangle([10, 8, 10 + 20 + int(d.textlength(VARIANTS[kind]["title"],
                                                                  font=B._font(B.FONT_BOLD, 13))), 34],
                            radius=6, fill=(14, 15, 18))
        d.text((18, 10), VARIANTS[kind]["title"], font=B._font(B.FONT_BOLD, 13), fill=(242, 196, 84))
        d.text((18, 28), "t = %+.3fs" % t, font=B._font(B.FONT_REG, 12), fill=(190, 196, 206))
    return im


def render_gifs():
    for kind in ("A", "B", "C", "D"):
        n = int(VARIANTS[kind]["dur"] * FPS) + 4
        times = [-0.08 + i / float(FPS) for i in range(n)]
        frames = [frame_for(kind, t) for t in times]
        B._save_gif(frames, os.path.join(B.HERE, VARIANTS[kind]["gif"]), fps=FPS)
        B._flicker_report(frames, kind)


def build_board(out_path, kinds=None):
    kinds = kinds or ["A", "B", "C", "D"]
    colw, imgw, imgh = 348, 260, 260
    x0, gap = 26, 16
    Wb = x0 + len(kinds) * (colw + gap) + x0 - gap
    top, row_gap, lab_h = 112, 14, 250
    ts = [0.012, 0.055, 0.125]
    Hb = top + 3 * imgh + 2 * row_gap + lab_h + 26
    im = Image.new("RGB", (Wb, Hb), B.BG)
    d = ImageDraw.Draw(im)
    d.text((x0, 22), "受击特效 v4 · 按 PxHitFlash（受击闪光）复刻 · 四版", font=B._font(B.FONT_BLACK, 34), fill=B.WHITE)
    d.text((x0, 68), "模组里本来就有这套「受击」资产：落点热爆 + 扎向身体的漫画冲击线 + 胸口辉光；它只注册了 hit-spark，hit-flash 从没进过 PxEffect。",
           font=B._font(B.FONT_REG, 16), fill=B.MUTED)
    for ci, kind in enumerate(kinds):
        x = x0 + ci * (colw + gap)
        d.text((x + 2, 102), VARIANTS[kind]["title"], font=B._font(B.FONT_BOLD, 20), fill=(242, 196, 84))
        for ri, t in enumerate(ts):
            fr = frame_for(kind, t, label=False)
            y = top + 30 + ri * (imgh + row_gap)
            im.paste(fr.resize((imgw, imgh), Image.LANCZOS), (x, y))
            d.rectangle([x - 1, y - 1, x + imgw, y + imgh], outline=(54, 60, 70))
            d.rounded_rectangle([x + 8, y + 8, x + 118, y + 34], radius=5, fill=(14, 15, 18))
            d.text((x + 16, y + 10), "t = %+.3fs" % t, font=B._font(B.FONT_BOLD, 14), fill=(236, 238, 244))
        yb = top + 30 + 3 * imgh + 2 * row_gap + 12
        yy = yb
        for ln in VARIANTS[kind]["specs"]:
            yy = B._para(d, x + 2, yy, "· " + ln, B._font(B.FONT_REG, 13), (208, 214, 224), colw - 8, 21) + 3
    foot = "落点白色只出现在 1–2 帧的极小区域（PxHitFlash 上游本来就是「一记白帧后泛红」），不构成整帧闪白。"
    d.text((x0, Hb - 28), foot, font=B._font(B.FONT_REG, 13), fill=(130, 136, 148))
    im.save(out_path)
    print("wrote", os.path.relpath(out_path, B.REPO), im.size)


def main():
    render_gifs()
    build_board(os.path.join(B.HERE, "受击特效v4_四版对照板.png"))


if __name__ == "__main__":
    main()