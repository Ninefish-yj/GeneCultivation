#!/usr/bin/env python3
# -*- coding: utf-8 -*-
# ============================================================
# 水系同源超能 120 枚纹章图标程序化生成器（纯开发工具，不参与构建/打包）
#
# 成品：GameResources/ui/ability_icons/sprite_153.png … sprite_272.png
#   - 与 water_sigils.py 同口径：512×512 RGBA-8 透明底 PNG，全图 RGB 恒为水系单色 #1B3E9B，
#     alpha 承载形状与抗锯齿；无渐变 / 无高光 / 无文字。
#   - 纹样语言：水纹 / 涡纹 / 水滴 / 回环 / 雨线 / 泡沫，按 id 确定性取种子构图，枚枚不同。
#   - 自检口径与 AbilityIconTests 一致：512×512 RGBA、单色、cov 0.10~0.30、margin≥28、solid≥40000、AA≥3000。
#
# 用法：python3 tools/ability_icon_src/water_sigils_ext.py [--force]
# ============================================================
import hashlib
import json
import math
import os
import sys

import numpy as np
from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import water_sigils as ws  # noqa: E402

ROOT = ws.ROOT
ICON_DIR = ws.ICON_DIR
ROSTER = os.path.join(ROOT, "verification", "ability", "water_spec", "roster.json")


def _ring(mask, cx, cy, r, w):
    d = ImageDraw.Draw(mask)
    d.ellipse([cx - r, cy - r, cx + r, cy + r], outline=255, width=int(w))


def _waves(mask, y0, n, amp, w, width, phase=0.0, x0=120, x1=904):
    pts = []
    for i in range(64):
        t = i / 63.0
        x = x0 + (x1 - x0) * t
        y = y0 + i * 0 + amp * math.sin(phase + t * math.pi * 2.0 * n)
        pts.append((x, y))
    ws._draw_stream(mask, pts, int(width))


def _rain(mask, rng, x0, y0, x1, y1, n, length, width):
    d = ImageDraw.Draw(mask)
    for _ in range(n):
        x = rng.uniform(x0, x1)
        y = rng.uniform(y0, y1)
        L = rng.uniform(length * 0.6, length * 1.4)
        d.line([(x, y), (x - L * 0.28, y + L)], fill=255, width=int(width * rng.uniform(0.7, 1.3)))


def _drops(mask, rng, n, cx=512, cy=512, spread=330):
    for _ in range(n):
        a = rng.uniform(0, 2 * math.pi)
        rr = rng.uniform(0.15, 1.0) * spread
        x = cx + rr * math.cos(a)
        y = cy + rr * math.sin(a) * 0.9
        r = rng.uniform(28, 92)
        ws._draw_droplet(mask, x, y, r, tip_h=rng.uniform(1.0, 1.25), width=rng.uniform(0.8, 1.05))


def _bubbles(mask, rng, n):
    d = ImageDraw.Draw(mask)
    for _ in range(n):
        x = rng.uniform(190, 834)
        y = rng.uniform(180, 840)
        r = rng.uniform(26, 74)
        d.ellipse([x - r, y - r, x + r, y + r], outline=255, width=int(rng.uniform(10, 22)))
        d.ellipse([x - r * 0.25, y - r * 0.25, x + r * 0.25, y + r * 0.25], fill=255)


def compose(seed, kind):
    rng = np.random.default_rng(seed)

    def U(a, b):
        return float(rng.uniform(a, b))

    m = ws._new_mask()
    if kind == 0:      # 露珠群 + 托弧
        _drops(m, rng, int(rng.integers(3, 6)))
        ws._draw_stream(m, [(180, 800), (512, 880), (844, 800)], int(U(40, 70)))
    elif kind == 1:    # 同心环 + 水珠
        for i in range(int(rng.integers(2, 4))):
            _ring(m, 512, 512, 180 + i * U(70, 110), U(30, 54))
        _drops(m, rng, int(rng.integers(1, 4)), spread=260)
    elif kind == 2:    # 涡旋 + 水滴
        ws._draw_spiral(m, 512, 512, U(30, 70), U(280, 360), U(1.6, 2.6), int(U(40, 68)), phase=U(0, 6.28))
        _drops(m, rng, int(rng.integers(2, 5)), spread=300)
    elif kind == 3:    # 层叠水波
        for i in range(int(rng.integers(3, 5))):
            _waves(m, 280 + i * U(120, 160), U(0.8, 1.6), U(40, 76), 30, U(34, 58), phase=U(0, 6.28))
    elif kind == 4:    # 泡沫群 + 环
        _bubbles(m, rng, int(rng.integers(5, 9)))
        _ring(m, 512, 512, U(300, 350), U(20, 34))
    elif kind == 5:    # 汇流扇面
        for sx in (150, 874):
            ws._draw_stream(m, [(sx, 180), (sx + (512 - sx) * 0.5, 400), (512 + (sx - 512) * 0.18, 560)], int(U(44, 66)))
        ImageDraw.Draw(m).polygon([(430, 540), (594, 540), (690, 850), (334, 850)], fill=255)
        ws._draw_stream(m, [(512, 560), (512, 840)], int(U(60, 96)))
    elif kind == 6:    # 水刃斜切 + 圆
        _ring(m, 512, 512, U(280, 350), U(24, 40))
        for i in range(int(rng.integers(2, 4))):
            off = (i - 1) * U(70, 110)
            ws._draw_stream(m, [(170, 330 + off), (850, 700 + off)], int(U(34, 58)))
    elif kind == 7:    # 莲瓣 + 珠
        for i in range(int(rng.integers(4, 7))):
            a0 = i * 60 + U(-8, 8)
            cx, cy = 512, 620
            r = U(200, 280)
            d = ImageDraw.Draw(m)
            d.arc([cx - r, cy - r, cx + r, cy + r], a0 - 200, a0 - 120, fill=255, width=int(U(36, 54)))
        ws._draw_droplet(m, 512, 470, U(90, 130), tip_h=1.15)
    elif kind == 8:    # 雨线 + 涟漪
        _rain(m, rng, 240, 120, 790, 560, int(rng.integers(7, 12)), U(110, 180), U(22, 36))
        for i in range(int(rng.integers(2, 4))):
            _ring(m, 512, 760, U(110, 190) + i * U(80, 120), U(20, 34))
    else:              # 弯月浪 + 珠
        for i in range(3):
            r = 250 + i * U(50, 80)
            ImageDraw.Draw(m).arc([512 - r, 560 - r, 512 + r, 560 + r], 190, 350, fill=255, width=int(U(30, 52)))
        ws._draw_droplet(m, 512, 420, U(80, 120))
    return m


def _ok(mt):
    return (ws.COV_LO <= mt["cov"] <= ws.COV_HI and mt["margin"] >= ws.MARGIN
            and mt["solid"] > ws.SOLID_MIN and mt["aa"] >= ws.AA_MIN)


def main():
    force = "--force" in sys.argv
    roster = json.load(open(ROSTER, encoding="utf-8"))["entries"]
    # 只给「已进入 water_spec 批次」的条目出图（磁盘 PNG 必须与图鉴条目一一对应，无孤儿）
    import glob
    present = set()
    for bp in glob.glob(os.path.join(ROOT, "verification", "ability", "water_spec", "batch_*.json")):
        try:
            bd = json.load(open(bp, encoding="utf-8"))
        except Exception:
            continue
        for e in bd.get("entries", []):
            present.add(e.get("entry"))
    if "--all" not in sys.argv:
        roster = [e for e in roster if e["id"] in present]
    os.makedirs(ICON_DIR, exist_ok=True)
    shas = {}
    done = 0
    for idx, e in enumerate(roster):
        num = int(e["id"].split("_")[1])
        path = os.path.join(ICON_DIR, e["id"] + ".png")
        if os.path.isfile(path) and not force:
            im = Image.open(path).convert("RGBA")
            mt = ws.self_check(im)
            if _ok(mt):
                shas[e["id"]] = hashlib.sha1(open(path, "rb").read()).hexdigest()[:8]
                continue
        base = num * 2654435761
        kind = idx % 10
        best = None
        for attempt in range(40):
            seed = (base + attempt * 7919) & 0x7FFFFFFF
            im = ws.normalize(compose(seed, (kind + attempt) % 10))
            mt = ws.self_check(im)
            if _ok(mt):
                best = (im, mt)
                break
        if best is None:
            # 放宽：换构图族再试
            for attempt in range(80):
                seed = (base + 1000 + attempt * 104729) & 0x7FFFFFFF
                im = ws.normalize(compose(seed, attempt % 10))
                mt = ws.self_check(im)
                if _ok(mt):
                    best = (im, mt)
                    break
        if best is None:
            print("FAIL", e["id"], e["name"])
            continue
        best[0].save(path, optimize=True, interlace=0)
        shas[e["id"]] = hashlib.sha1(open(path, "rb").read()).hexdigest()[:8]
        done += 1
    # 去重检查
    dup = len(shas) - len(set(shas.values()))
    print("water icon ext: generated=%d total=%d dup_sha=%d" % (done, len(shas), dup))
    return 0 if dup == 0 else 1


if __name__ == "__main__":
    sys.exit(main())