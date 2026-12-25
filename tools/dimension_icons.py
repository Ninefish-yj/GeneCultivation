#!/usr/bin/env python3
# -*- coding: utf-8 -*-
# ============================================================
# 维度空间图标校验工坊（纯开发工具，不参与构建/打包）
#
# 成品：GameResources/ui/dimension_icons/sprite_001.png … sprite_145.png
#   - 512×512 RGBA-8 透明底 PNG（与 ability_icons 同规格）
#   - 每张全图只用对应超能的一个色系（同号 ability_icons 同色）：
#       火系 sprite_001..136 = #9B1C16（(155,28,22)）；水系 sprite_137..145 = #1B3E9B（(27,62,155)）
#     形态由 alpha 承载，RGB 在 alpha>0 的像素上唯一
#   - 生成器：tools/dimension_icon_src/dimension_sigils.py
#
# 用法：
#   python3 tools/dimension_icons.py validate [--sample]
#   python3 tools/dimension_icons.py stats
#   python3 tools/dimension_icons.py sheet [--sample]
# ============================================================
import glob
import hashlib
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
HERE = os.path.dirname(os.path.abspath(__file__))
ICON_DIR = os.path.join(ROOT, "GameResources", "ui", "dimension_icons")
SHEET_ALL = os.path.join(ROOT, "verification", "dimension_icons_sheet.png")
SHEET_SAMPLE = os.path.join(ROOT, "verification", "dimension_icons_sample_sheet.png")
SAMPLE_IDS = ["sprite_001", "sprite_007", "sprite_136", "sprite_137", "sprite_145"]
WATER_IDS = set("sprite_%03d" % i for i in range(137, 146))
ALL_IDS = ["sprite_%03d" % i for i in range(1, 146)]

sys.path.insert(0, HERE)
import ability_icons  # noqa: E402

SIZE = 512
FIRE_RGB = (155, 28, 22)
WATER_RGB = (27, 62, 155)
MONO_TOL = 4
MARGIN_MIN = 16
VISIBLE_MARGIN_MIN = 8
MIN_COV, MAX_COV = 0.025, 0.45
GOOD_COV = (0.045, 0.36)
SOLID_MIN = 4000
MIN_DIFF = 0.012  # 任意两枚 64×64 alpha 平均绝对差下限（互可区分）


def expected_rgb(iid):
    return WATER_RGB if iid in WATER_IDS else FIRE_RGB


def load_rgba(iid):
    return Image.open(os.path.join(ICON_DIR, iid + ".png"))


def metrics(im):
    arr = np.asarray(im.convert("RGBA"), dtype=np.uint8)
    a = arr[..., 3]
    h, w = a.shape
    m = a > 128
    ys, xs = np.nonzero(m)
    out = dict(w=w, h=h, cov=float(m.mean()), opaque=int(len(ys)))
    if len(ys) == 0:
        out.update(margins=(0, 0, 0, 0), visible_margin=0)
        return out, arr
    out["margins"] = (int(xs.min()), int(ys.min()), int(w - 1 - xs.max()), int(h - 1 - ys.max()))
    vis = a > 0
    vys, vxs = np.nonzero(vis)
    out["visible_margin"] = int(min(vxs.min(), vys.min(), w - 1 - vxs.max(), h - 1 - vys.max()))
    return out, arr


def check_one(iid, im):
    errs, warns = [], []
    mt, arr = metrics(im)
    if im.mode != "RGBA":
        errs.append("非 RGBA（mode=%s）" % im.mode)
    if (mt["w"], mt["h"]) != (SIZE, SIZE):
        errs.append("尺寸 %dx%d ≠ %d×%d" % (mt["w"], mt["h"], SIZE, SIZE))
    if mt["opaque"] == 0:
        errs.append("全透明")
        return errs, warns, mt, arr
    if min(mt["margins"]) < MARGIN_MIN:
        errs.append("透明边距不足 %dpx（左/上/右/下=%s）" % (MARGIN_MIN, mt["margins"]))
    if mt["visible_margin"] < VISIBLE_MARGIN_MIN:
        errs.append("可见边距不足 %dpx（%d）" % (VISIBLE_MARGIN_MIN, mt["visible_margin"]))
    if not (MIN_COV <= mt["cov"] <= MAX_COV):
        errs.append("覆盖率 %.1f%% 超出区间 %.0f%%~%.0f%%" % (mt["cov"] * 100, MIN_COV * 100, MAX_COV * 100))
    elif not (GOOD_COV[0] <= mt["cov"] <= GOOD_COV[1]):
        warns.append("覆盖率 %.1f%% 偏离舒适区 %.0f%%~%.0f%%" % (mt["cov"] * 100, GOOD_COV[0] * 100, GOOD_COV[1] * 100))
    vis_rgb = arr[arr[..., 3] > 0][:, :3]
    uniq = np.unique(vis_rgb, axis=0)
    if len(uniq) != 1:
        errs.append("颜色数 %d ≠ 1（应为单色系平涂）" % len(uniq))
    er, eg, eb = expected_rgb(iid)
    solid = arr[arr[..., 3] > 200][:, :3].astype(np.float32)
    if len(solid) < SOLID_MIN:
        errs.append("实心像素过少（%d < %d）" % (len(solid), SOLID_MIN))
        return errs, warns, mt, arr
    r, g, b = solid[:, 0], solid[:, 1], solid[:, 2]
    hit = (np.abs(r - er) <= MONO_TOL) & (np.abs(g - eg) <= MONO_TOL) & (np.abs(b - eb) <= MONO_TOL)
    if float(np.mean(hit)) < 0.995:
        errs.append("主色偏离 #%02X%02X%02X（命中 %.2f%%，均值 RGB=(%.0f,%.0f,%.0f)）" % (
            er, eg, eb, float(hit.mean()) * 100, float(r.mean()), float(g.mean()), float(b.mean())))
    if iid in WATER_IDS:
        if float(np.mean((r > b + 8) | (g > b + 8))) > 0.005:
            errs.append("水系出现暖色像素")
    else:
        if float(np.mean((g > 80) | (r > 210))) > 0.005:
            errs.append("火系出现橙/黄高光像素")
    return errs, warns, mt, arr


def _sig(arr):
    a = Image.fromarray(arr[..., 3]).resize((64, 64), Image.BILINEAR)
    return np.asarray(a, dtype=np.float32) / 255.0


def cmd_validate(sample=False):
    ids = SAMPLE_IDS if sample else ALL_IDS
    codex = {e["id"]: e for e in ability_icons.load_codex()}
    disk = set(os.path.splitext(os.path.basename(p))[0] for p in glob.glob(os.path.join(ICON_DIR, "sprite_*.png")))
    n_fail = n_warn = 0
    missing = [i for i in ids if i not in disk]
    if missing:
        print("[FAIL] 缺 PNG：%s" % ",".join(missing))
        n_fail += len(missing)
    extra = sorted(disk - set(ALL_IDS)) if not sample else []
    if extra:
        print("[FAIL] 磁盘有范围外文件：%s" % ",".join(extra))
        n_fail += len(extra)
    sigs, hashes = {}, {}
    covs = []
    for iid in ids:
        if iid not in disk:
            continue
        p = os.path.join(ICON_DIR, iid + ".png")
        im = load_rgba(iid)
        errs, warns, mt, arr = check_one(iid, im)
        nm = codex.get(iid, {}).get("name", "?")
        for e in errs:
            print("[FAIL] %s %s: %s" % (iid, nm, e))
        for w in warns:
            print("[WARN] %s %s: %s" % (iid, nm, w))
        n_fail += len(errs)
        n_warn += len(warns)
        covs.append(mt["cov"])
        sigs[iid] = _sig(arr)
        h = hashlib.sha256(open(p, "rb").read()).hexdigest()
        hashes.setdefault(h, []).append(iid)
    for d in [v for v in hashes.values() if len(v) > 1]:
        print("[FAIL] 文件字节完全相同：%s" % ",".join(d))
        n_fail += len(d)
    # 两两区分度
    keys = sorted(sigs)
    worst = (9.0, "", "")
    close = []
    for i in range(len(keys)):
        for j in range(i + 1, len(keys)):
            diff = float(np.abs(sigs[keys[i]] - sigs[keys[j]]).mean())
            if diff < worst[0]:
                worst = (diff, keys[i], keys[j])
            if diff < MIN_DIFF:
                close.append((keys[i], keys[j], diff))
    for a, b, d in close[:10]:
        print("[FAIL] 两枚过于相似：%s / %s（alpha 差 %.4f < %.4f）" % (a, b, d, MIN_DIFF))
    n_fail += len(close)
    if n_fail == 0:
        print("[ OK ] 校验通过：%d 枚（%d×%d RGBA PNG，透明底，单色系平涂，火 #9B1C16 / 水 #1B3E9B）" % (len(keys), SIZE, SIZE))
    else:
        print("[FAIL] 校验未通过：%d 项问题" % n_fail)
    if covs:
        covs.sort()
        print("[info] 覆盖率 min/median/max = %.1f%% / %.1f%% / %.1f%%" % (
            covs[0] * 100, covs[len(covs) // 2] * 100, covs[-1] * 100))
    if len(keys) > 1:
        print("[info] 两两最小 alpha 差 = %.4f（%s vs %s，下限 %.4f）" % (worst[0], worst[1], worst[2], MIN_DIFF))
    print("[info] FAIL=%d  WARN=%d" % (n_fail, n_warn))
    return 0 if n_fail == 0 else 1


def cmd_stats():
    ok = 0
    for iid in ALL_IDS:
        p = os.path.join(ICON_DIR, iid + ".png")
        if not os.path.exists(p):
            continue
        ok += 1
    print("磁盘现有 %d / 145 枚" % ok)
    return 0


def cmd_sheet(sample=False):
    ids = SAMPLE_IDS if sample else ALL_IDS
    out = SHEET_SAMPLE if sample else SHEET_ALL
    codex = {e["id"]: e for e in ability_icons.load_codex()}
    cell = 300 if sample else 150
    cols = 3 if sample else 15
    pad, label_h, title_h = (18, 46, 44) if sample else (8, 24, 40)
    rows = (len(ids) + cols - 1) // cols
    W = pad + cols * (cell + pad)
    H = title_h + pad + rows * (cell + label_h + pad)
    sheet = Image.new("RGB", (W, H), (20, 20, 24))
    d = ImageDraw.Draw(sheet)

    def _font(sz):
        try:
            return ImageFont.truetype("/usr/share/fonts/opentype/noto/NotoSansCJK-Black.ttc", sz)
        except Exception:
            return ImageFont.load_default()

    title = "维度空间图标 · 样板（暗底预览）" if sample else "维度空间图标 · 全量 145 枚（暗底预览）"
    d.text((pad, 10), title, font=_font(24 if sample else 20), fill=(232, 232, 236))
    for k, iid in enumerate(ids):
        p = os.path.join(ICON_DIR, iid + ".png")
        if not os.path.exists(p):
            continue
        r, c = divmod(k, cols)
        x = pad + c * (cell + pad)
        y = title_h + pad + r * (cell + label_h + pad)
        im = Image.open(p).convert("RGBA").resize((cell, cell), Image.LANCZOS)
        sheet.paste(im, (x, y), im)
        nm = codex.get(iid, {}).get("name", "")
        if sample:
            d.text((x + cell // 2, y + cell + 4), "%s %s" % (iid.replace("sprite_", "#"), nm),
                   font=_font(19), fill=(236, 236, 240), anchor="ma")
            col = "火系 #9B1C16" if iid not in WATER_IDS else "水系 #1B3E9B"
            d.text((x + cell // 2, y + cell + 26), col, font=_font(14), fill=(150, 152, 160), anchor="ma")
        else:
            d.text((x + cell // 2, y + cell + 2), "%s %s" % (iid.replace("sprite_", ""), nm),
                   font=_font(11), fill=(214, 214, 220), anchor="ma")
    os.makedirs(os.path.dirname(out), exist_ok=True)
    sheet.save(out)
    print("wrote", os.path.relpath(out, ROOT))
    return 0


def main():
    what = sys.argv[1] if len(sys.argv) > 1 else "validate"
    sample = "--sample" in sys.argv[2:]
    if what == "validate":
        return cmd_validate(sample)
    if what == "stats":
        return cmd_stats()
    if what == "sheet":
        return cmd_sheet(sample)
    print(__doc__)
    return 1


if __name__ == "__main__":
    sys.exit(main())