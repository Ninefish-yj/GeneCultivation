#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
维度投影（主世界常驻）样板预演生成器 —— 纯预览，不参与构建/打包。

样板内容：12 阶火主「维度投影」在主世界草地上常驻：
  · 域盘（Field 地表层，地形之上、单位之下）：主人主超能系色 + 极坐标棋盘 + 旋转地纹弧 + 亮缘
  · 域界环：带缺口星门环（同维度空间图标同构）+ 刻度 + 切向游走碎光
  · 星门符：主人脚下，用主人主超能对应的维度空间图标 sprite_136（火主）
  · 呼吸 / 外扩淡环 / 上浮微粒（火系向上）
  · 三态：稳定 / 不稳（暗紫、断续、缺口变大、微粒下坠、内收波）/ 无主遗迹（去饱和、符熄、环碎裂）
  · 阶段：11 阶雏形（3 格微光，无环无符）/ 12 阶投影 / 13 阶固化（金边双环 + 实心外缘）

口径：半径 雏形 3 / 投影 8 / 固化 12 格（DimensionRealmRules.AuraRadius）；1 格 = 18px（内部 520×390，2px 块）。
样板为可读性把星门符略放大（约 2 格），实机收到 1 格以内。

用法： python3 verification/dimension_projection/build_preview.py
产物（同目录）： 主世界维度投影_12阶火主_稳定循环.gif / 主世界维度投影_三态循环.gif / 主世界维度投影_对照板.png
"""
import math
import os
import shutil
import subprocess
import tempfile

import numpy as np
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
ICON_DIR = os.path.join(REPO, "GameResources", "ui", "dimension_icons")
FONT_REG = "/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc"
FONT_BOLD = "/usr/share/fonts/opentype/noto/NotoSansCJK-Bold.ttc"
FONT_BLACK = "/usr/share/fonts/opentype/noto/NotoSansCJK-Black.ttc"

W, H = 520, 390
B = 2
BW, BH = W // B, H // B
CX, CY = 260, 196
RX, RY = 144.0, 98.0  # 投影 8 格 = 144px（1 格 18px）
TAU = 2 * math.pi
FPS = 15

bx = np.arange(BW)[None, :]
by = np.arange(BH)[:, None]
X = (bx + 0.5) * B - CX
Y = (by + 0.5) * B - CY

# ---------------------------------------------------------------- 调色板

FIRE = [(0.00, (22, 5, 5)), (0.25, (56, 11, 10)), (0.45, (96, 19, 15)),
        (0.62, (140, 29, 21)), (0.80, (190, 58, 30)), (1.00, (250, 138, 80))]
WATER = [(0.00, (6, 12, 34)), (0.25, (14, 30, 72)), (0.45, (22, 48, 112)),
         (0.62, (27, 62, 155)), (0.80, (56, 102, 205)), (1.00, (130, 180, 250))]
UNSTABLE = [(0.00, (24, 8, 22)), (0.25, (48, 16, 40)), (0.45, (78, 24, 58)),
            (0.62, (112, 36, 74)), (0.80, (150, 64, 98)), (1.00, (212, 130, 140))]
RUIN = [(0.00, (22, 20, 24)), (0.25, (42, 36, 44)), (0.45, (64, 54, 66)),
        (0.62, (88, 76, 92)), (0.80, (116, 100, 122)), (1.00, (168, 150, 172))]
SOLID = [(0.00, (28, 9, 6)), (0.25, (64, 16, 10)), (0.45, (104, 24, 15)),
         (0.62, (146, 32, 22)), (0.80, (196, 70, 32)), (1.00, (255, 170, 96))]

RING_FIRE = (232, 116, 62)
RING_EDGE_FIRE = (255, 196, 130)
RING_WATER = (76, 132, 236)
RING_EDGE_WATER = (176, 214, 255)
RING_UNSTABLE = (176, 86, 130)
RING_EDGE_UNSTABLE = (236, 160, 190)
RING_RUIN = (120, 106, 126)
RING_EDGE_RUIN = (170, 156, 176)
GOLD = (212, 168, 72)
GOLD_EDGE = (255, 224, 140)


def ramp(v, stops):
    xs = [s[0] for s in stops]
    cs = np.array([s[1] for s in stops], np.float32)
    out = np.empty(v.shape + (3,), np.float32)
    for i in range(3):
        out[..., i] = np.interp(v, xs, cs[:, i])
    return out


def _terrain():
    rs = np.random.RandomState(20261226)
    base = np.array([92, 142, 68], np.float32)
    low = rs.rand(13, 10).astype(np.float32)
    low = np.array(Image.fromarray((low * 255).astype(np.uint8)).resize((BW, BH), Image.BICUBIC),
                   np.float32) / 255.0 - 0.5
    grain = (rs.rand(BH, BW).astype(np.float32) - 0.5) * 12.0
    t = base[None, None, :] + (low * 26.0)[..., None] + grain[..., None] * np.array([0.7, 1.0, 0.6], np.float32)
    h = rs.rand(BH, BW)
    t[h < 0.020] -= np.array([22, 26, 16], np.float32)
    t[h > 0.986] += np.array([18, 14, 6], np.float32)
    return np.clip(t, 0, 255)


TERRAIN = _terrain()


# ---------------------------------------------------------------- 单位像素

UNIT_PAT = [
    " HHH ",
    " HSSH",
    " HSSH",
    "TTTTT",
    " TTT ",
    " L L ",
    " L L ",
]

OWNER_COLORS = {"H": (58, 36, 26), "S": (238, 202, 156), "T": (168, 36, 28), "L": (72, 46, 32)}
RESIDENT_COLORS = {"H": (40, 38, 44), "S": (232, 198, 152), "T": (84, 108, 160), "L": (52, 46, 42)}
BYSTANDER_COLORS = {"H": (72, 52, 34), "S": (232, 198, 152), "T": (108, 128, 84), "L": (66, 52, 40)}


def draw_unit(d, px, py, colors, pat=UNIT_PAT):
    for r, row in enumerate(pat):
        for c, ch in enumerate(row):
            if ch == " ":
                continue
            col = colors.get(ch)
            if col:
                d.rectangle([px + c * 2, py + r * 2, px + c * 2 + 1, py + r * 2 + 1], fill=col)


def unit_xy(cx, cy, up=8):
    """返回单位图案左上角像素坐标：unit 5 字符宽=10px，高 14px，脚在 (cx, cy)."""
    return int(cx - 5), int(cy - up - 6)


# ---------------------------------------------------------------- 粒子

SPARKS = [dict(a=TAU * k / 10 + 0.31 * ((k * 7) % 3), spd=0.55 + 0.18 * ((k * 5) % 4), ph=k * 1.7, sz=2)
          for k in range(10)]
MOTES = [dict(x=math.sin(k * 2.39) * 0.72, y=math.cos(k * 1.31) * 0.55, ph=(k * 0.379) % 1.0,
              sz=1 + (k % 2)) for k in range(14)]


def _stamp(blocks, px, py, n, col, w=1.0):
    """在块阵列上盖 n×n 块（像素坐标 px,py）的色点，w 为混合权重。"""
    x0 = int(round(px / B))
    y0 = int(round(py / B))
    x1 = min(BW, x0 + n)
    y1 = min(BH, y0 + n)
    if x0 < 0 or y0 < 0 or x0 >= BW or y0 >= BH:
        return
    w = float(min(1.0, max(0.0, w)))
    blocks[y0:y1, x0:x1] = blocks[y0:y1, x0:x1] * (1 - w) + np.array(col, np.float32) * w


def _spiral_v(state, t, r, th):
    """域盘内部明度场 v（0~1），不含遮挡。"""
    if state == "stable":
        rot = t * 0.55
        br = 1.0 + 0.05 * math.sin(TAU * t / 4.0)
        arcs = [(0.52, 0.030, 0.40, 1.85, 0.55), (0.74, 0.024, 2.60, 1.35, -0.42),
                (0.87, 0.018, 4.80, 0.95, 0.26)]
    elif state == "unstable":
        step = math.floor(t * 3.0)
        rot = step * 0.16 + 0.05 * math.sin(step * 7.7)
        br = 0.86 + 0.02 * math.sin(TAU * t / 2.0)
        arcs = [(0.52, 0.034, 0.40, 0.70, 0.55), (0.74, 0.026, 2.60, 0.55, -0.42),
                (0.87, 0.020, 4.80, 0.45, 0.26)]
    else:  # ruin
        rot = t * 0.06
        br = 1.0
        arcs = [(0.52, 0.030, 0.40, 0.35, 0.1), (0.74, 0.022, 2.60, 0.30, -0.08),
                (0.87, 0.016, 4.80, 0.22, 0.05)]
    frac_theta = (th + rot) * (28.0 / TAU)
    chk = ((np.floor(frac_theta).astype(np.int32) + np.floor(r * 7.0).astype(np.int32)) % 2).astype(np.float32)
    v = 0.30 + 0.085 * chk
    frag = None
    if state == "unstable":
        frag = ((np.floor((th + rot) * (12.0 / TAU)).astype(np.int32) + np.floor(r * 5.0).astype(np.int32)) % 3) != 0
    elif state == "ruin":
        frag = ((np.floor((th + rot) * (10.0 / TAU)).astype(np.int32) + np.floor(r * 4.0).astype(np.int32)) % 2) == 0
    for r0, w, a0, alen, spd in arcs:
        d = (th - (a0 + spd * t)) % TAU
        m = (np.abs(r - r0) < w) & (d < alen)
        if frag is not None:
            m &= frag
        v[m] += 0.34 if state != "ruin" else 0.26
    rim = (r > 0.92) & (r <= 1.0)
    v[rim] = 0.74 + 0.10 * chk[rim]
    v[r < 0.16] *= 0.22
    return np.clip(v * br, 0.0, 1.0)


def _ring_cfg(state, stage, theme):
    if stage == "embryo":
        return None
    if stage == "solid":
        ring = GOLD if theme == "fire" else (110, 168, 244)
        edge = GOLD_EDGE if theme == "fire" else (190, 224, 255)
        return dict(rr=1.06, w=0.034, gaps=3, gap_half=0.14, gap_spd=0.35, ticks=8, ring=ring, edge=edge)
    if state == "stable":
        ring = RING_FIRE if theme == "fire" else RING_WATER
        edge = RING_EDGE_FIRE if theme == "fire" else RING_EDGE_WATER
        return dict(rr=1.06, w=0.026, gaps=4, gap_half=0.19, gap_spd=0.42, ticks=12, ring=ring, edge=edge)
    if state == "unstable":
        return dict(rr=1.06, w=0.030, gaps=6, gap_half=0.42, gap_spd=0.20, ticks=6,
                    ring=RING_UNSTABLE, edge=RING_EDGE_UNSTABLE, wob=0.022)
    return dict(rr=1.06, w=0.026, gaps=7, gap_half=0.62, gap_spd=0.05, ticks=3,
                ring=RING_RUIN, edge=RING_EDGE_RUIN)


def draw_scene(theme="fire", state="stable", stage="projection", t=0.0, rscale=1.0):
    """返回 (520,390) RGB PIL.Image。stage: embryo(11雏形) / projection(12投影) / solid(13固化)。"""
    blocks = TERRAIN.copy()
    fire = theme == "fire"
    rs = 3.0 / 8.0 if stage == "embryo" else rscale
    rad_x, rad_y = RX * rs, RY * rs
    ex, ey = X / rad_x, Y / rad_y
    r = np.sqrt(ex * ex + ey * ey)
    th = np.arctan2(ey, ex)

    if stage == "embryo":
        m = r <= 1.0
        chk = ((np.floor((th + t * 0.3) * (10.0 / TAU)).astype(np.int32) + np.floor(r * 4).astype(np.int32)) % 2)
        v = np.clip(0.16 + 0.05 * chk + 0.06 * math.sin(TAU * t / 3.0), 0, 1)
        v[r > 0.85] *= 0.55
        pal = FIRE if fire else WATER
        blocks[m] = ramp(v, pal)[m] * 0.9 + blocks[m] * 0.1
    else:
        if state == "stable":
            pal = (SOLID if stage == "solid" else FIRE) if fire else WATER
        elif state == "unstable":
            pal = UNSTABLE
        else:
            pal = RUIN
        v = _spiral_v(state, t, r, th)
        m = r <= 1.0
        rgb = ramp(v, pal)
        blocks[m] = rgb[m]
        cfg = _ring_cfg(state, stage, theme)
        ring_col, edge_col = cfg["ring"], cfg["edge"]

        # 固化小世界：外缘一圈实心像素块 + 金内环（由虚转实）
        if stage == "solid" and state == "stable":
            rim = (r > 0.925) & (r <= 1.005)
            blocks[rim] = np.array(edge_col, np.float32) * 0.80
            inner = (r > 0.86) & (r <= 0.905)
            blocks[inner] = np.array(ring_col, np.float32) * 0.88

        rr = cfg["rr"] + cfg.get("wob", 0.0) * math.sin(t * 6.0)
        gap0 = t * cfg["gap_spd"]
        seg = TAU / cfg["gaps"]
        ang = (th - gap0) % TAU
        in_gap = (ang % seg) < 2 * cfg["gap_half"]
        ring = (np.abs(r - rr) < cfg["w"]) & (~in_gap) & (r < 1.32)
        blocks[ring] = np.array(ring_col, np.float32)
        edge = (np.abs(r - rr) < cfg["w"]) & (~in_gap) & ((ang % seg) < 2 * cfg["gap_half"] + 0.075)
        blocks[edge] = np.array(edge_col, np.float32)
        tk = cfg["ticks"]
        if tk:
            a_t = (th - gap0 * 0.5) % (TAU / tk)
            tick = (a_t < 0.030) & (r > rr + cfg["w"] * 1.15) & (r < rr + 0.075)
            blocks[tick] = blocks[tick] * 0.35 + np.array(ring_col, np.float32) * 0.65
        # 切向游走碎光
        if state != "ruin":
            for s in SPARKS:
                a = s["a"] + s["spd"] * t
                px = CX + rad_x * rr * math.cos(a)
                py = CY + rad_y * rr * math.sin(a)
                w = 0.60 + 0.35 * math.sin(t * 2.1 + s["ph"])
                _stamp(blocks, px, py, s["sz"], edge_col if w > 0.8 else ring_col, w)
        # 外扩淡环（稳定）/ 内收波（不稳）
        if state == "stable":
            for k in range(2):
                p = ((t + k * 2.0) % 4.0) / 4.0
                rp = 0.42 + 0.55 * p
                mm = (np.abs(r - rp) < 0.017) & (r < 0.985)
                w = (1.0 - p) * 0.50
                blocks[mm] = blocks[mm] * (1 - w) + np.array(edge_col, np.float32) * w
        elif state == "unstable":
            p = (t % 2.0) / 2.0
            rp = 0.96 - 0.60 * p
            mm = (np.abs(r - rp) < 0.020) & (r < 0.99)
            w = (1.0 - p) * 0.42
            blocks[mm] = blocks[mm] * (1 - w) + np.array(edge_col, np.float32) * w
        # 微粒
        for k, mt in enumerate(MOTES):
            if state == "ruin" and k % 3 != 0:
                continue
            if state == "unstable" and k % 4 == 0:
                continue
            life = 4.0 if state != "ruin" else 6.0
            frac = (t / life + mt["ph"]) % 1.0
            if state == "unstable":
                yy = (CY + rad_y * (0.75 - 1.30 * frac)) + mt["y"] * rad_y * 0.5
            else:
                yy = (CY + rad_y * (0.80 - 1.25 * frac)) + mt["y"] * rad_y * 0.25
            xx = CX + mt["x"] * rad_x * (0.9 + 0.08 * frac) + 5 * math.sin(TAU * frac + k)
            env = math.sin(math.pi * frac)
            if state == "stable":
                col = edge_col
            elif state == "unstable":
                col = (188, 130, 150)
            else:
                col = (150, 140, 155)
            _stamp(blocks, xx, yy, mt["sz"] + (1 if stage == "solid" else 0), col,
                   0.85 * env * (1.0 if state != "ruin" else 0.6))

    img = Image.fromarray(np.clip(blocks, 0, 255).astype(np.uint8)).resize((W, H), Image.NEAREST)
    d = ImageDraw.Draw(img)

    # 旁观者 / 居民（小点 + 环）
    residents = [(CX + 72, CY + 26), (CX - 78, CY + 34)]
    rcol = (132, 196, 214) if state != "ruin" else (120, 110, 130)
    for (ux, uy) in residents:
        draw_unit(d, *unit_xy(ux, uy), RESIDENT_COLORS)
    for (ux, uy) in residents:
        d.ellipse([ux - 8, uy - 3, ux + 8, uy + 3], outline=rcol)
    for (ux, uy) in [(66, 322), (452, 306), (440, 84)]:
        draw_unit(d, *unit_xy(ux, uy), BYSTANDER_COLORS)

    # 星门符（主人脚下，用该超能自己的维度空间图标）
    if stage != "embryo":
        icon_name = "sprite_136.png" if fire else "sprite_137.png"
        icon = Image.open(os.path.join(ICON_DIR, icon_name)).convert("RGBA")
        sz = 52 if stage == "projection" else 70
        icon = icon.resize((sz, sz), Image.NEAREST)
        arr = np.asarray(icon, np.float32).copy()
        if state == "ruin":
            g = arr[..., :3].mean(-1, keepdims=True)
            arr[..., :3] = g * 0.62 + np.array([24, 20, 26], np.float32) * 0.38
            arr[..., 3] *= 0.72
        else:
            # 提到亮阶，保证在暗底上读得清（原图标是深红/深蓝）
            hi = 1.28 if state == "stable" else 1.02
            arr[..., :3] = np.clip(arr[..., :3] * hi + np.array([54, 22, 10], np.float32), 0, 255)
        icon = Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), "RGBA")
        if stage == "solid":
            d.ellipse([CX - 42, CY - 38, CX + 42, CY + 42], outline=edge_col, width=2)
        # 符外一圈淡淡的内环，托住星门符
        d.ellipse([CX - sz // 2 - 6, CY - sz // 2 + 4 - 2, CX + sz // 2 + 6, CY + sz // 2 + 6],
                  outline=tuple(int(c * 0.55) for c in edge_col) if state != "ruin" else (78, 70, 82))
        img.paste(icon, (CX - sz // 2, CY - sz // 2 + 6), icon)

    # 主人
    draw_unit(d, *unit_xy(CX, CY + 6), OWNER_COLORS)
    return img


# ---------------------------------------------------------------- 输出

def _save_gif(frames, path, fps=FPS, scale=2):
    tmp = tempfile.mkdtemp(prefix="dimproj_")
    try:
        for i, im in enumerate(frames):
            im.resize((im.width * scale, im.height * scale), Image.NEAREST).save(
                os.path.join(tmp, "f_%04d.png" % i))
        vf = "split[a][b];[a]palettegen=max_colors=128:stats_mode=full[p];[b][p]paletteuse=dither=none"
        subprocess.run(["ffmpeg", "-y", "-v", "error", "-framerate", str(fps),
                        "-i", os.path.join(tmp, "f_%04d.png"), "-vf", vf, path], check=True)
    finally:
        shutil.rmtree(tmp, ignore_errors=True)


def _font(path, sz):
    try:
        return ImageFont.truetype(path, sz)
    except Exception:
        return ImageFont.load_default()


def _flicker_report(frames, tag=""):
    vals = []
    for im in frames:
        g = np.asarray(im.convert("L").resize((16, 9), Image.BOX), np.float32)
        vals.append(float(g.mean()))
    v = np.array(vals)
    d = np.abs(np.diff(v))
    print("[%s] frames=%d  mean_luma=%.1f..%.1f  max|dL|=%.2f  count(>2)=%d  >6=%d"
          % (tag, len(v), v.min(), v.max(), d.max(), int((d > 2).sum()), int((d > 6).sum())))
    return float(d.max())


def build_board(out_path):
    cells = [
        ("12 阶 · 维度投影（稳定）", "火主 · 三层全开：域盘 + 断口星门环 + 星门符", "fire", "stable", "projection", 1.0),
        ("12 阶 · 维度投影（不稳）", "暗紫 · 断续 · 缺口变大 · 微粒下坠 · 内收波", "fire", "unstable", "projection", 1.0),
        ("12 阶 · 维度投影（无主遗迹）", "去饱和 · 星门符熄 · 环碎裂 · 苦撑 2 年", "fire", "ruin", "projection", 1.0),
        ("11 阶 · 维度雏形", "只有主人身边 3 格微光，无环无符、不发奇观", "fire", "stable", "embryo", 1.0),
        ("13 阶 · 固化小世界", "金边双环 + 实心外缘，由虚转实，半径 12 格", "fire", "stable", "solid", 1.5),
        ("12 阶 · 维度投影（水主配色）", "系色随主人主超能：水系 #1B3E9B，星门符 sprite_137", "water", "stable", "projection", 1.0),
    ]
    t_still = 1.25
    ims = []
    for title, sub, theme, state, stage, rs in cells:
        im = draw_scene(theme=theme, state=state, stage=stage, t=t_still, rscale=rs)
        ims.append((im, title, sub))

    cw, ch = 420, 315
    pad, title_h, lab_h = 22, 74, 54
    cols, rows = 3, 2
    Wb = pad + cols * (cw + pad)
    Hb = title_h + pad + rows * (ch + lab_h + pad) + 46
    board = Image.new("RGB", (Wb, Hb), (18, 18, 22))
    d = ImageDraw.Draw(board)
    d.text((pad + 2, 18), "《基因修炼》维度投影 · 主世界常驻样板（预演）", font=_font(FONT_BLACK, 30),
           fill=(238, 238, 244))
    d.text((pad + 700, 31), "12 阶火主 → 稳定 / 不稳 / 无主遗迹 · 11 阶雏形 · 13 阶固化", font=_font(FONT_REG, 17),
           fill=(160, 162, 172))
    for i, (im, title, sub) in enumerate(ims):
        r, c = divmod(i, cols)
        x = pad + c * (cw + pad)
        y = title_h + pad + r * (ch + lab_h + pad)
        board.paste(im.resize((cw, ch), Image.NEAREST), (x, y))
        d.rectangle([x - 1, y - 1, x + cw, y + ch], outline=(46, 46, 54))
        d.text((x + 2, y + ch + 8), title, font=_font(FONT_BOLD, 20), fill=(236, 236, 242))
        d.text((x + 2, y + ch + 32), sub, font=_font(FONT_REG, 15), fill=(150, 154, 164))
    foot1 = ("预演口径：域盘(Field 30000+) / 域界环(UnitGround) / 星门符(Passive) 三层随主人走；"
             "半径 = 雏形 3 / 投影 8 / 固化 12 格（DimensionRealmRules.AuraRadius）。")
    foot2 = ("星门符取主人主超能对应的 ui/dimension_icons/<id>（样板为可读性约放大到 2 格）；程序化绘制、无新贴图、无闪白。")
    d.text((pad + 2, Hb - 40), foot1, font=_font(FONT_REG, 14), fill=(130, 134, 144))
    d.text((pad + 2, Hb - 20), foot2, font=_font(FONT_REG, 14), fill=(130, 134, 144))
    board.save(out_path)
    print("wrote", os.path.relpath(out_path, REPO), board.size)


def main():
    os.makedirs(HERE, exist_ok=True)

    # 1) 稳定态循环 4.0s
    n1 = 60
    f1 = [draw_scene("fire", "stable", "projection", i / FPS) for i in range(n1)]
    _save_gif(f1, os.path.join(HERE, "主世界维度投影_12阶火主_稳定循环.gif"))
    _flicker_report(f1, "stable")

    # 2) 三态循环：稳定 2.4s → 不稳 2.4s → 遗迹 2.4s
    n2 = 36
    f2 = [draw_scene("fire", "stable", "projection", i / FPS) for i in range(n2)]
    f2 += [draw_scene("fire", "unstable", "projection", i / FPS) for i in range(n2)]
    f2 += [draw_scene("fire", "ruin", "projection", i / FPS) for i in range(n2)]
    _save_gif(f2, os.path.join(HERE, "主世界维度投影_三态循环.gif"))
    _flicker_report(f2, "states")

    # 3) 对照板
    build_board(os.path.join(HERE, "主世界维度投影_对照板.png"))


if __name__ == "__main__":
    main()