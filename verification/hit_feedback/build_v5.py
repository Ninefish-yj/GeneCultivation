#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
受击特效 v5 —— 用**原版真实素材**重做舞台与单位，特效仍是 PxHitFlash（D 版：含身体受击层）。

素材全部取自原版拆包纹理（archive_work/wd/04_.../textures_png）：
  tile_/tile_7.png        草地地块 8×8（原版地表贴图，直接平铺成舞台）
  male_/male_2.png        人类男性身体遮罩 4列×2行（上排存活姿势 / 下排尸体），单帧 10×11
  遮罩配色口径：纯绿=皮肤主色、浅绿=皮肤亮部、洋红=衣着主色、暗洋红=衣褶、浅蓝灰=金属/兵刃
  缩放 5×，单帧 50×55px ≈ 1 格（与原版 1 格高单位一致）

用法： cd verification/hit_feedback && python3 build_v5.py
"""
import math
import os

import numpy as np
from PIL import Image, ImageDraw

import build_preview as B
import build_v4 as V4

TEX = "/home/user/Doubao/chats/38440491378911746/archive_work/wd/04_цибцЭ┐х╖ечиЛ/textures_png"
SCALE = 5
W, H = 640, 400
GY = 300
AX, TX0 = 310, 430
FPS = 24
CB = (TX0 - 180, GY - 195, TX0 + 120, GY + 15)
OUT = B.HERE

# 生理/衣着配色（阶级色只用于衣服，皮肤用常规肤色）
SKIN = (232, 198, 154)
SKIN_HI = (247, 222, 188)
CLOTH_ATK = (176, 44, 44)      # 攻击方：暗红
CLOTH_HI_ATK = (208, 66, 60)
CLOTH_DEF = (74, 104, 150)     # 受击方：蓝
CLOTH_HI_DEF = (104, 140, 190)
METAL = (198, 206, 214)

MASK_MAP_DEF = {
    (0, 255, 0): SKIN,
    (184, 255, 150): SKIN_HI,
    (255, 0, 255): CLOTH_DEF,
    (167, 0, 167): CLOTH_HI_DEF,
    (209, 227, 235): METAL,
}
MASK_MAP_ATK = dict(MASK_MAP_DEF)
MASK_MAP_ATK[(255, 0, 255)] = CLOTH_ATK
MASK_MAP_ATK[(167, 0, 167)] = CLOTH_HI_ATK


def load_sheet():
    im = Image.open(os.path.join(TEX, "male_/male_2.png")).convert("RGBA")
    return im


HEAD_MAP = {
    (184, 255, 150): SKIN, (255, 0, 255): (74, 44, 34), (127, 0, 127): (52, 30, 22),
    (136, 136, 136): (150, 150, 150), (187, 187, 187): (192, 192, 192),
    (239, 199, 0): (200, 170, 60), (255, 216, 0): (222, 192, 92),
    (211, 211, 211): (220, 220, 220), (219, 219, 219): (236, 236, 236),
}


def _tint(img, mapping):
    im = img.copy()
    px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            r, g, b, a = px[x, y]
            if a:
                c = mapping.get((r, g, b))
                if c:
                    px[x, y] = c + (255,)
    return im


def with_head(cell, head_idx=0):
    """把原版头部小图（4×5）叠到身体遮罩的头部位置 (2,1)。"""
    heads = Image.open(os.path.join(TEX, "head_/head_old_male.png")).convert("RGBA")
    h = _tint(heads.crop((head_idx * 4, 0, head_idx * 4 + 4, 5)), HEAD_MAP)
    out = cell.copy()
    out.alpha_composite(h, (2, 1))
    return out


def tinted_frame(sheet, col=0, row=0, mapping=None):
    cell = sheet.crop((col * 10, row * 11, col * 10 + 10, row * 11 + 11))
    out = Image.new("RGBA", cell.size, (0, 0, 0, 0))
    px = cell.load()
    op = out.load()
    for y in range(cell.height):
        for x in range(cell.width):
            r, g, b, a = px[x, y]
            if a == 0:
                continue
            c = mapping.get((r, g, b))
            op[x, y] = (c + (255,)) if c else (r, g, b, a)
    return with_head(out, 0 if row == 0 else 2)


STAGE_SRC = ("/home/user/Doubao/chats/38440491378911746/video_frames/v1_dense/f03.jpg", (40, 60, 360, 260))


def tile_stage():
    """舞台＝实机画面里的一块干净地表（320×200）按 ×2 最近邻铺满 640×400。"""
    src, box = STAGE_SRC
    im = Image.open(src).convert("RGB").crop(box).resize((W, H), Image.NEAREST)
    return im.convert("RGBA")


SHEET = load_sheet()
FR_DEF = tinted_frame(SHEET, 0, 0, MASK_MAP_DEF)
FR_ATK = tinted_frame(SHEET, 0, 0, MASK_MAP_ATK)


def put_unit(canvas, fr, cx, feet_y, tint=None):
    """把 10×11 的单帧贴到 (cx, feet_y)，5× 最近邻。tint=(white_k, red_k) 用于身体受击层。"""
    im = fr.resize((fr.width * SCALE, fr.height * SCALE), Image.NEAREST)
    if tint is not None and (tint[0] > 0 or tint[1] > 0):
        arr = np.array(im, dtype=np.float32)
        rgb = arr[..., :3]
        rgb = rgb + (255.0 - rgb) * tint[0]
        rgb = rgb + (np.array([250, 62, 58], np.float32) - rgb) * tint[1]
        arr[..., :3] = np.clip(rgb, 0, 255)
        im = Image.fromarray(arr.astype(np.uint8))
    x = int(cx - im.width / 2)
    y = int(feet_y - im.height)
    canvas.alpha_composite(im, (x, y))


def shadow(canvas, cx, feet_y):
    d = ImageDraw.Draw(canvas, "RGBA")
    d.ellipse([cx - 24, feet_y - 7, cx + 24, feet_y + 5], fill=(0, 0, 0, 62))


def frame(kind, t, label=True):
    stage = tile_stage()
    shadow(stage, AX, GY)
    shadow(stage, TX0, GY)
    put_unit(stage, FR_ATK, AX, GY)
    wk, rk = V4.body_tint(t) if kind == "D" else (0.0, 0.0)
    put_unit(stage, FR_DEF, TX0, GY, tint=(wk, rk))

    # 特效画在以受击者胸口为原点的浮点画布上
    fx = np.zeros((H, W, 3), np.float32)
    v = V4.VARIANTS[kind]
    tt = t * (0.50 / v["dur"]) if v["dur"] != 0.50 else t
    if 0.0 <= tt <= 0.5:
        V4.CHEST = (TX0, GY - 40.0)
        lines = V4.hit_flash_lines(None, v["lines"], 17)
        V4.draw_hit_flash(fx, tt, V4.pal(v["pal"]), lines, glow_r=v["glow"], boost=v.get("boost", 1.0))
    base = np.array(stage.convert("RGB"), np.float32) + fx
    im = Image.fromarray(np.clip(base, 0, 255).astype(np.uint8))

    cw, ch = CB[2] - CB[0], CB[3] - CB[1]
    im = im.crop(CB).resize((cw * 2, ch * 2), Image.NEAREST)
    if label:
        d = ImageDraw.Draw(im)
        d.rounded_rectangle([10, 8, 10 + 26 + int(d.textlength("t = %+.3fs" % t,
                                                                font=B._font(B.FONT_BOLD, 13))), 34],
                            radius=6, fill=(14, 15, 18))
        d.text((18, 10), "t = %+.3fs" % t, font=B._font(B.FONT_BOLD, 13), fill=(242, 196, 84))
    return im


def gif(kind, name):
    n = int(V4.VARIANTS[kind]["dur"] * FPS) + 6
    times = [-0.12 + i / float(FPS) for i in range(n)]
    frames = [frame(kind, t) for t in times]
    B._save_gif(frames, os.path.join(OUT, name), fps=FPS)
    B._flicker_report(frames, kind)


def board(path):
    kinds = ["D", "A", "C"]
    titles = {"D": "D · 受击闪光 + 身体受击层", "A": "A · 受击闪光（原色）", "C": "C · 受击闪光（收紧）"}
    cw, ch = (CB[2] - CB[0]) * 2, (CB[3] - CB[1]) * 2
    colw, gap, x0, top = cw, 16, 26, 118
    Wb = x0 * 2 + len(kinds) * colw + (len(kinds) - 1) * gap
    ts = [0.008, 0.05, 0.12, 0.2]
    Hb = top + len(ts) * ch + (len(ts) - 1) * 10 + 40
    im = Image.new("RGB", (Wb, Hb), B.BG)
    d = ImageDraw.Draw(im)
    d.text((x0, 20), "受击特效 v5 · 原版真实素材舞台", font=B._font(B.FONT_BLACK, 33), fill=B.WHITE)
    d.text((x0, 66), "单位＝原版 male_2 身体遮罩（按遮罩分色）+ head_old_male 头部小图，5×；舞台＝实机画面裁下的干净地表 ×2；特效＝PxHitFlash。",
           font=B._font(B.FONT_REG, 15), fill=B.MUTED)
    for ci, kind in enumerate(kinds):
        x = x0 + ci * (colw + gap)
        d.text((x + 2, 96), titles[kind], font=B._font(B.FONT_BOLD, 18), fill=(242, 196, 84))
        for ri, t in enumerate(ts):
            fr = frame(kind, t, label=False)
            y = top + ri * (ch + 10)
            im.paste(fr, (x, y))
            d.rectangle([x - 1, y - 1, x + colw, y + ch], outline=(54, 60, 70))
            d.rounded_rectangle([x + 8, y + 8, x + 118, y + 34], radius=5, fill=(14, 15, 18))
            d.text((x + 15, y + 10), "t = %+.3fs" % t, font=B._font(B.FONT_BOLD, 13), fill=(236, 238, 244))
    im.save(path)
    print("wrote", os.path.relpath(path, B.REPO), im.size)


def main():
    gif("D", "受击特效v5_D_真实素材.gif")
    gif("A", "受击特效v5_A_真实素材.gif")
    gif("C", "受击特效v5_C_真实素材.gif")
    board(os.path.join(OUT, "受击特效v5_真实素材对照板.png"))


if __name__ == "__main__":
    main()