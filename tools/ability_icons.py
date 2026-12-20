#!/usr/bin/env python3
# -*- coding: utf-8 -*-
# ============================================================
# 超能纹章图标工坊（纯开发工具，不参与构建/打包）—— 高清矢量 PNG 版
#
# 源：tools/ability_icon_src/g01~g07.py（每枚超能一个 iNNN(g) 绘制函数，
#     坐标为 32 单位设计空间，调用 flame_hi.HiGrid：贝塞尔火舌 / 卷涡 / 刻刀镂空）
# 渲染：tools/ability_icon_src/flame_hi.py —— 1024×1024 浮点覆盖度抗锯齿栅格化
#     → 2×2 下采样 512×512 → 深红→橙红→橙金 渐变 + 内焰亮部（火主：深红+暖金）
# 落盘：GameResources/ui/ability_icons/<id>.png（512×512 RGBA，透明底）
#     运行时：AbilityIconDb.GetPath(id) → "ui/ability_icons/<id>" → AbilityIconCache.Get(id)
#
# 用法：
#   python3 tools/ability_icons.py render [--ids sprite_136,sprite_047] [--out DIR]
#       渲染指定（或全部 136）枚 PNG
#   python3 tools/ability_icons.py validate
#       校验：PNG 存在 / 512×512 RGBA / 透明边距 / 覆盖率 / 暖色渐变 / 形状签名查重 / 与图鉴对齐
#   python3 tools/ability_icons.py stats
#       汇总覆盖率分布、形状签名最近距离对
# ============================================================
import glob
import importlib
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
import flame_hi as fh  # noqa: E402


def _detect_size():
    """输出边长以 AbilityIconDb.IconSize 为唯一口径（缺省 512）。"""
    try:
        s = open(DB_PATH, encoding="utf-8").read()
        m = re.search(r"IconSize\s*=\s*(\d+)", s)
        if m:
            return int(m.group(1))
    except OSError:
        pass
    return fh.OUT_SIZE


SIZE = _detect_size()
# 硬门槛（0..1 覆盖率）
MIN_COV = 0.05
MAX_COV = 0.50
GOOD_COV = (0.10, 0.42)
# 软提示（形状签名最近邻 L1 距离）
WARN_SIG = 0.060


def png_path(iid):
    return os.path.join(ICON_DIR, iid + ".png")


def png_rel(iid):
    return REL_PREFIX + iid


def style_for(iid):
    return "lord" if iid == LORD_ID else "fire"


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


# ---------------------------------------------------------- 源脚本加载（g01~g07）
def load_modules():
    mods = []
    for p in sorted(glob.glob(os.path.join(SRC_DIR, "g[0-9][0-9].py"))):
        name = os.path.splitext(os.path.basename(p))[0]
        mods.append(importlib.import_module(name))
    return mods


def load_icons():
    """返回按 id 升序的 [(id, name, draw_fn)]。"""
    out = []
    for m in load_modules():
        for iid, name, fn in m.ICONS:
            out.append((iid, name, fn))
    out.sort(key=lambda x: x[0])
    return out


def motif_of(fn):
    d = (fn.__doc__ or "").strip().split("\n")[0].strip()
    return d


# ---------------------------------------------------------- 渲染
def render_one(draw_fn, iid, out_dir=None):
    g, cov = fh.render_icon(draw_fn)
    rgba = fh.colorize(cov, style_for(iid))
    path = os.path.join(out_dir or ICON_DIR, iid + ".png")
    from PIL import Image
    Image.fromarray(rgba, "RGBA").save(path, optimize=True)
    return path, cov


def cmd_render(argv):
    ids = None
    out_dir = None
    i = 0
    while i < len(argv):
        if argv[i] == "--ids" and i + 1 < len(argv):
            ids = argv[i + 1].split(",")
            i += 2
        elif argv[i] == "--out" and i + 1 < len(argv):
            out_dir = argv[i + 1]
            i += 2
        else:
            i += 1
    os.makedirs(out_dir or ICON_DIR, exist_ok=True)
    icons = load_icons()
    if ids is not None:
        want = set(ids)
        icons = [x for x in icons if x[0] in want]
    for iid, name, fn in icons:
        path, cov = render_one(fn, iid, out_dir)
        print("[ OK ] %s %s  cov=%.1f%%  → %s" % (iid, name, (cov > 0.5).mean() * 100, os.path.relpath(path, ROOT)))
    print("[info] 渲染 %d 枚 → %s" % (len(icons), out_dir or ICON_DIR))
    return 0


# ---------------------------------------------------------- 质检
def load_rgba(iid, base=None):
    from PIL import Image
    im = Image.open(os.path.join(base or ICON_DIR, iid + ".png"))
    return im


def alpha_of(im):
    return np.asarray(im.convert("RGBA"), dtype=np.uint8)[..., 3].astype(np.float32) / 255.0


def rgb_of(im):
    return np.asarray(im.convert("RGBA"), dtype=np.uint8)[..., :3].astype(np.float32)


def signature(cov_small):
    """形状签名 = 8 变换（4 旋转 × 镜像）下字典序最小的 alpha 网格。"""
    best = None
    cur = cov_small
    for _ in range(4):
        for flip in (False, True):
            c = cur[:, ::-1] if flip else cur
            key = np.round(c * 255.0).astype(np.uint8).tobytes()
            if best is None or key < best[0]:
                best = (key, c.copy())
        cur = np.rot90(cur, 1)
    return best[0], best[1]


def sig_distance(sa, sb):
    """两个签名（同尺寸 float 网格）的 L1 均值距离。"""
    return float(np.abs(sa - sb).mean())


def sig_grid(im, n=32):
    from PIL import Image
    a = im.convert("RGBA").getchannel("A").resize((n, n), Image.BOX)
    return np.asarray(a, dtype=np.float32) / 255.0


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
    return dict(w=w, h=h, cov=cov, margins=(m_left, m_top, m_right, m_bot), opaque=int(len(ys)))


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
    # 透明边距：四边 ≥ MARGIN_MIN px 全透明
    if min(mt["margins"]) < MARGIN_MIN:
        errs.append("透明边距不足 %dpx（左/上/右/下=%s）" % (MARGIN_MIN, mt["margins"]))
    if not (MIN_COV <= mt["cov"] <= MAX_COV):
        errs.append("覆盖率 %.1f%% 超出硬区间 %.0f%%~%.0f%%" % (mt["cov"] * 100, MIN_COV * 100, MAX_COV * 100))
    elif not (GOOD_COV[0] <= mt["cov"] <= GOOD_COV[1]):
        warns.append("覆盖率 %.1f%% 偏离舒适区 %.0f%%~%.0f%%" % (mt["cov"] * 100, GOOD_COV[0] * 100, GOOD_COV[1] * 100))
    # 调色：不透明像素必须是暖色（R ≥ G ≥ B 且饱和）
    arr = np.asarray(im.convert("RGBA"), dtype=np.uint8)
    px = arr[arr[..., 3] > 200][:, :3].astype(np.float32)
    r, g, b = px[:, 0], px[:, 1], px[:, 2]
    if np.mean((r >= g - 4) & (g >= b - 4)) < 0.985:
        errs.append("存在非暖色像素（R≥G≥B 占比 %.1f%%）" % (np.mean((r >= g - 4) & (g >= b - 4)) * 100))
    if np.mean(r - b) < 60:
        errs.append("色彩饱和不足（R-B 均值 %.0f）" % np.mean(r - b))
    return errs, warns, mt


MARGIN_MIN = 10  # 512×512 下每边至少 10px 全透明（约 0.6 设计单位）


def cmd_validate():
    codex = load_codex()
    icons = load_icons()
    by_codex = {e["id"]: e for e in codex}
    icon_ids = [x[0] for x in icons]
    n_fail = 0
    n_warn = 0
    fails = []
    warns = []
    missing = [e["id"] for e in codex if not os.path.exists(png_path(e["id"]))]
    extra_src = [i for i in icon_ids if i not in by_codex]
    if missing:
        print("[FAIL] 缺 PNG：%s" % ",".join(missing))
        n_fail += len(missing)
    if extra_src:
        print("[FAIL] 源脚本里有图鉴外 id：%s" % ",".join(extra_src))
        n_fail += len(extra_src)
    covs = []
    sigs = {}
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
        if errs:
            fails.append(iid)
        if ws:
            warns.append(iid)
        key, sg = signature(sig_grid(im, 32))
        sigs[iid] = (key, sg)
    # 形状签名查重（8 变换 canonical）
    dup = {}
    for iid, (key, _) in sigs.items():
        dup.setdefault(key, []).append(iid)
    dups = [v for v in dup.values() if len(v) > 1]
    for d in dups:
        print("[FAIL] 形状签名重复（含旋转/镜像）：%s" % ",".join(d))
        n_fail += len(d)
    # 最近邻 L1 距离
    ids = sorted(sigs)
    best = []
    for i in range(len(ids)):
        for j in range(i + 1, len(ids)):
            d = sig_distance(sigs[ids[i]][1], sigs[ids[j]][1])
            best.append((d, ids[i], ids[j]))
    best.sort()
    if best:
        print("[info] 形状签名最近对：")
        for d, a, b in best[:5]:
            tag = "WARN" if d < WARN_SIG else "    "
            print("  %s L1=%.4f  %s ↔ %s" % (tag, d, a, b))
    near = [x for x in best if x[0] < WARN_SIG]
    if near:
        n_warn += len(near)
    print("[ OK ] 校验通过：%d 枚（%d×%d RGBA PNG）" % (len(sigs), SIZE, SIZE) if n_fail == 0
          else "[FAIL] 校验未通过：%d 项问题" % n_fail)
    if covs:
        covs.sort()
        print("[info] 覆盖率 min/median/max = %.1f%% / %.1f%% / %.1f%%" % (
            covs[0] * 100, covs[len(covs) // 2] * 100, covs[-1] * 100))
    print("[info] FAIL=%d  WARN=%d" % (n_fail, n_warn))
    if best:
        print("[info] 最小形状签名 L1 距离 = %.4f（%s ↔ %s），提示线 %.3f" % (best[0][0], best[0][1], best[0][2], WARN_SIG))
    return 0 if n_fail == 0 else 1


def cmd_stats():
    codex = load_codex()
    rows = []
    for e in codex:
        if not os.path.exists(png_path(e["id"])):
            continue
        im = load_rgba(e["id"])
        mt = metrics(im)
        rows.append((e["id"], e["name"], mt["cov"], min(mt["margins"]), mt["margins"]))
    rows.sort(key=lambda r: r[2])
    print("覆盖率最低 8 枚：")
    for r in rows[:8]:
        print("  %s %-6s cov=%.1f%% 边距=%s" % (r[0], r[1], r[2] * 100, r[4]))
    print("覆盖率最高 5 枚：")
    for r in rows[-5:]:
        print("  %s %-6s cov=%.1f%% 边距=%s" % (r[0], r[1], r[2] * 100, r[4]))
    print("最小透明边距（全库）= %d px" % min(r[3] for r in rows))
    return 0


def main():
    what = sys.argv[1] if len(sys.argv) > 1 else "validate"
    if what == "render":
        return cmd_render(sys.argv[2:])
    if what == "validate":
        return cmd_validate()
    if what == "stats":
        return cmd_stats()
    print(__doc__)
    return 1


if __name__ == "__main__":
    sys.exit(main())