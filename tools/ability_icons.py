#!/usr/bin/env python3
# -*- coding: utf-8 -*-
# ============================================================
# 超能火焰纹样图标校验工坊（纯开发工具，不参与构建/打包）—— AI 生图单色纹样版
#
# 成品：GameResources/ui/ability_icons/<id>.png（512×512 RGBA 透明底 PNG，136 枚）
#   - 图标 = 单色平涂火焰纹样 / 纹章印记（tribal flame sigil），唯一颜色深红 #9B1C16，
#     无渐变 / 无高光 / 无橙黄 / 无描边 / 无文字
#   - 由 AI 生图（image_gen，透明底）逐枚生成 → tools/ability_icon_src/sigil_post.py
#     清 alpha 噪点 / 裁包围盒 / 居中留白 / 整枚强制填回单色 #9B1C16 → 覆盖落盘
#   - 提示词：tools/ability_icon_src/sigil_prompt.py（统一 STYLE + 每枚纹样结构 SUBJECTS）
#   - 运行时：AbilityIconDb.GetPath(id) → "ui/ability_icons/<id>" → AbilityIconCache.Get(id)
#
# 用法：
#   python3 tools/ability_icons.py validate
#       校验：与图鉴 136 条一一对应 / PNG 存在 / 512×512 RGBA-8 / 非隔行 / 四边透明边距 /
#             覆盖率宽松区间 / 实心像素量 / 单色深红（色相收紧、无橙黄高光）/ 文件字节不重复
#   python3 tools/ability_icons.py stats
#       覆盖率 / 透明边距 / 文件体积分布
# ============================================================
import glob
import hashlib
import os
import re
import sys

import numpy as np

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
HERE = os.path.dirname(os.path.abspath(__file__))
SRC_DIR = os.path.join(HERE, "ability_icon_src")
ART_DIR = os.path.join(ROOT, "Code", "Realm", "AbilityCodex")
CODEX_GLOB = os.path.join(ART_DIR, "AbilityCodexData*.cs")
DB_PATH = os.path.join(ART_DIR, "AbilityIconDb.cs")
ICON_DIR = os.path.join(ROOT, "GameResources", "ui", "ability_icons")
REL_PREFIX = "ui/ability_icons/"
LORD_ID = "sprite_136"

sys.path.insert(0, SRC_DIR)
import sigil_prompt  # noqa: E402


def _detect_size():
    """输出边长以 AbilityIconDb.IconSize 为唯一口径（缺省 512）。"""
    try:
        s = open(DB_PATH, encoding="utf-8").read()
        m = re.search(r"IconSize\s*=\s*(\d+)", s)
        if m:
            return int(m.group(1))
    except OSError:
        pass
    return 512


SIZE = _detect_size()
# 覆盖率宽松区间（单色纹样笔画较细，实测约 0.10~0.32；过空/过满都提示重生成）
MIN_COV = 0.025
MAX_COV = 0.45
GOOD_COV = (0.045, 0.36)
MARGIN_MIN = 16  # 四边至少 16px 无可见像素（sigil_post 归一化保证 ≥28px）
SOLID_MIN = 4000  # alpha>200 的实心像素下限（≈ 512² 的 1.5%）
# 单色深红 #9B1C16 口径（sRGB 155,28,22）：实心像素必须命中断言色
MONO_RGB = (155, 28, 22)
MONO_TOL = 4  # 单通道容差（PNG 8bit 取整误差）
MONO_MIN = 0.995  # 实心像素命中单色深红的占比下限
ORANGE_MAX = 0.005  # 实心像素中「橙/黄高光」(G>80 或 R>210) 占比上限
SAT_MIN = 90.0  # 实心像素 R-G / R-B 饱和下限（防止发灰/降饱和）


def png_path(iid):
    return os.path.join(ICON_DIR, iid + ".png")


def png_rel(iid):
    return REL_PREFIX + iid


def motif_of(iid):
    """中文纹章构图说明（来自 sigil_prompt.MOTIFS）。"""
    return sigil_prompt.MOTIFS.get(iid, "—")


# ---------------------------------------------------------- 图鉴解析（AbilityCodexData*.cs）
def _split_args(s, start):
    """从 '(' 之后开始拆 AbilityCodexEntry 的实参，返回 (args, end_idx)。"""
    i = start
    depth = 1
    args = []
    cur = []
    instr = False
    esc = False
    while i < len(s) and depth > 0:
        c = s[i]
        if instr:
            cur.append(c)
            if esc:
                esc = False
            elif c == "\\":
                esc = True
            elif c == '"':
                instr = False
        else:
            if c == '"':
                instr = True
                cur.append(c)
            elif c == "(":
                depth += 1
                cur.append(c)
            elif c == ")":
                depth -= 1
                if depth > 0:
                    cur.append(c)
            elif c == "," and depth == 1:
                args.append("".join(cur).strip())
                cur = []
            else:
                cur.append(c)
        i += 1
    if cur:
        args.append("".join(cur).strip())
    return args, i


def _unq(a):
    a = a.strip()
    if len(a) >= 2 and a[0] == '"' and a[-1] == '"':
        return a[1:-1]
    return a


def load_codex():
    """解析 AbilityCodexData*.cs，返回按 id 升序排列的条目列表。"""
    out = {}
    for f in sorted(glob.glob(CODEX_GLOB)):
        s = open(f, encoding="utf-8").read()
        for m in re.finditer(r"new AbilityCodexEntry\(", s):
            args, _ = _split_args(s, m.end())
            if len(args) < 12:
                continue

            def g(k):
                return _unq(args[k]) if len(args) > k else ""

            rgb = args[11].strip().rstrip("uU")
            try:
                rgb_i = int(rgb, 0)
            except ValueError:
                rgb_i = 0xFFFFFF
            out[g(0)] = dict(
                id=g(0), name=g(1), en=g(2),
                tier=int(args[4] or 0),
                art=g(9), sec=g(10), rgb=rgb_i,
                chain=g(25) if len(args) > 25 else "",
            )
    return [out[k] for k in sorted(out)]


# ---------------------------------------------------------- 质检
def load_rgba(iid, base=None):
    from PIL import Image
    return Image.open(os.path.join(base or ICON_DIR, iid + ".png"))


def metrics(im):
    arr = np.asarray(im.convert("RGBA"), dtype=np.uint8)
    a = arr[..., 3]
    h, w = a.shape
    mask = a > 128
    cov = float(mask.mean())
    ys, xs = np.nonzero(mask)
    if len(ys) == 0:
        return dict(w=w, h=h, cov=0.0, margins=(0, 0, 0, 0), opaque=0)
    m_top, m_bot = int(ys.min()), int(h - 1 - ys.max())
    m_left, m_right = int(xs.min()), int(w - 1 - xs.max())
    # 任意可见 alpha（>0）的包围盒，用于确认透明边距确实干净
    vis = a > 0
    vys, vxs = np.nonzero(vis)
    vmargin = int(min(vxs.min(), vys.min(), w - 1 - vxs.max(), h - 1 - vys.max()))
    return dict(w=w, h=h, cov=cov, margins=(m_left, m_top, m_right, m_bot),
                opaque=int(len(ys)), visible_margin=vmargin)


def check_one(iid, im):
    errs = []
    warns = []
    mt = metrics(im)
    if im.mode != "RGBA":
        errs.append("非 RGBA（mode=%s）" % im.mode)
    if (mt["w"], mt["h"]) != (SIZE, SIZE):
        errs.append("尺寸 %dx%d ≠ %d×%d" % (mt["w"], mt["h"], SIZE, SIZE))
    if mt["opaque"] == 0:
        errs.append("全透明")
        return errs, warns, mt
    if min(mt["margins"]) < MARGIN_MIN:
        errs.append("透明边距不足 %dpx（左/上/右/下=%s）" % (MARGIN_MIN, mt["margins"]))
    if mt["visible_margin"] < 8:
        errs.append("透明边距内有残留可见像素（含 alpha>0 边距 %dpx）" % mt["visible_margin"])
    if not (MIN_COV <= mt["cov"] <= MAX_COV):
        errs.append("覆盖率 %.1f%% 超出宽松区间 %.0f%%~%.0f%%" % (mt["cov"] * 100, MIN_COV * 100, MAX_COV * 100))
    elif not (GOOD_COV[0] <= mt["cov"] <= GOOD_COV[1]):
        warns.append("覆盖率 %.1f%% 偏离舒适区 %.0f%%~%.0f%%" % (mt["cov"] * 100, GOOD_COV[0] * 100, GOOD_COV[1] * 100))
    arr = np.asarray(im.convert("RGBA"), dtype=np.uint8)
    px = arr[arr[..., 3] > 200][:, :3].astype(np.float32)
    r, g, b = px[:, 0], px[:, 1], px[:, 2]
    if len(px) < SOLID_MIN:
        errs.append("实心像素过少（%d < %d）" % (len(px), SOLID_MIN))
        return errs, warns, mt
    mr, mg, mb = MONO_RGB
    hit = (np.abs(r - mr) <= MONO_TOL) & (np.abs(g - mg) <= MONO_TOL) & (np.abs(b - mb) <= MONO_TOL)
    mono = float(np.mean(hit))
    if mono < MONO_MIN:
        errs.append("非单色深红 #9B1C16（命中占比 %.2f%% < %.1f%%，实心像素均值 RGB=(%.0f,%.0f,%.0f)）" % (
            mono * 100, MONO_MIN * 100, float(r.mean()), float(g.mean()), float(b.mean())))
    orange = float(np.mean((g > 80) | (r > 210)))
    if orange > ORANGE_MAX:
        errs.append("存在橙/黄多色高光像素（占比 %.2f%% > %.1f%%）" % (orange * 100, ORANGE_MAX * 100))
    if float(np.mean(r - g)) < SAT_MIN or float(np.mean(r - b)) < SAT_MIN:
        errs.append("色彩饱和不足（R-G=%.0f R-B=%.0f，下限 %.0f）" % (float(np.mean(r - g)), float(np.mean(r - b)), SAT_MIN))
    return errs, warns, mt


def cmd_validate():
    codex = load_codex()
    by_codex = {e["id"]: e for e in codex}
    n_fail = 0
    n_warn = 0
    missing = [e["id"] for e in codex if not os.path.exists(png_path(e["id"]))]
    if missing:
        print("[FAIL] 缺 PNG：%s" % ",".join(missing))
        n_fail += len(missing)
    disk = set(os.path.splitext(os.path.basename(p))[0] for p in glob.glob(os.path.join(ICON_DIR, "sprite_*.png")))
    extra = sorted(disk - set(by_codex))
    if extra:
        print("[FAIL] 磁盘有图鉴外 sprite_*.png：%s" % ",".join(extra))
        n_fail += len(extra)
    covs = []
    hashes = {}
    for iid in sorted(by_codex):
        p = png_path(iid)
        if not os.path.exists(p):
            continue
        im = load_rgba(iid)
        errs, ws, mt = check_one(iid, im)
        covs.append(mt["cov"])
        for e in errs:
            print("[FAIL] %s %s: %s" % (iid, by_codex[iid]["name"], e))
        for w in ws:
            print("[WARN] %s %s: %s" % (iid, by_codex[iid]["name"], w))
        n_fail += len(errs)
        n_warn += len(ws)
        h = hashlib.sha256(open(p, "rb").read()).hexdigest()
        hashes.setdefault(h, []).append(iid)
    dups = [v for v in hashes.values() if len(v) > 1]
    for d in dups:
        print("[FAIL] 图标文件字节完全相同（疑似误复制）：%s" % ",".join(d))
        n_fail += len(d)
    if n_fail == 0:
        print("[ OK ] 校验通过：%d 枚（%d×%d RGBA PNG，单色深红 #9B1C16 火焰纹样）" % (len(hashes), SIZE, SIZE))
    else:
        print("[FAIL] 校验未通过：%d 项问题" % n_fail)
    if covs:
        covs.sort()
        print("[info] 覆盖率 min/median/max = %.1f%% / %.1f%% / %.1f%%" % (
            covs[0] * 100, covs[len(covs) // 2] * 100, covs[-1] * 100))
    print("[info] FAIL=%d  WARN=%d" % (n_fail, n_warn))
    return 0 if n_fail == 0 else 1


def cmd_stats():
    codex = load_codex()
    rows = []
    for e in codex:
        p = png_path(e["id"])
        if not os.path.exists(p):
            continue
        mt = metrics(load_rgba(e["id"]))
        rows.append((e["id"], e["name"], mt["cov"], min(mt["margins"]), mt["margins"], os.path.getsize(p)))
    rows.sort(key=lambda r: r[2])
    print("覆盖率最低 8 枚：")
    for r in rows[:8]:
        print("  %s %-6s cov=%.1f%% 边距=%s" % (r[0], r[1], r[2] * 100, r[4]))
    print("覆盖率最高 5 枚：")
    for r in rows[-5:]:
        print("  %s %-6s cov=%.1f%% 边距=%s" % (r[0], r[1], r[2] * 100, r[4]))
    print("最小透明边距（全库）= %d px" % min(r[3] for r in rows))
    szs = sorted(r[5] for r in rows)
    print("文件体积 min/median/max = %d / %d / %d KB" % (szs[0] // 1024, szs[len(szs) // 2] // 1024, szs[-1] // 1024))
    return 0


def main():
    what = sys.argv[1] if len(sys.argv) > 1 else "validate"
    if what == "validate":
        return cmd_validate()
    if what == "stats":
        return cmd_stats()
    print(__doc__)
    return 1


if __name__ == "__main__":
    sys.exit(main())