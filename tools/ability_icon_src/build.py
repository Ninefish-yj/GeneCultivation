#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""火焰纹章源点阵构建器（纯开发工具，不参与构建/打包）。

源：tools/ability_icon_src/gNN.py，每个模块导出
    BATCH = "batch_NN.txt"                 # 输出到 verification/ability_icons/src/
    ICONS = [("sprite_001", "引火", draw_fn), ...]   # draw_fn(g: flame_kit.Grid)

用法：
    python3 tools/ability_icon_src/build.py all
        全部模块绘制 → 写 verification/ability_icons/src/batch_NN.txt
    python3 tools/ability_icon_src/build.py one sprite_136 [sprite_047 ...]
        终端打印指定图标的 ASCII 点阵 + 墨量/连通性
    python3 tools/ability_icon_src/build.py preview OUT.png --ids sprite_136,sprite_047 --scale 8 --cols 4 [--white]
        只绘制指定图标并渲染放大预览
    python3 tools/ability_icon_src/build.py module g01 OUT.png [--scale 8] [--cols 5]
        画一个模块的全部图标并渲染预览
"""
import glob
import importlib
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
TOOLS_DIR = os.path.dirname(HERE)
ROOT = os.path.dirname(TOOLS_DIR)
SRC_DIR = os.path.join(ROOT, "verification", "ability_icons", "src")

sys.path.insert(0, HERE)
sys.path.insert(0, TOOLS_DIR)

import ability_icons as ai  # noqa: E402
from flame_kit import Grid, N  # noqa: E402


def modules():
    out = []
    for p in sorted(glob.glob(os.path.join(HERE, "g[0-9][0-9].py"))):
        name = os.path.splitext(os.path.basename(p))[0]
        out.append(importlib.import_module(name))
    return out


def all_icons():
    out = []
    for m in modules():
        for iid, name, fn in m.ICONS:
            out.append((iid, name, fn, m.BATCH))
    return out


def find(iid):
    for iid2, name, fn, batch in all_icons():
        if iid2 == iid:
            return name, fn, batch
    raise KeyError(iid)


def draw_one(fn):
    g = Grid()
    fn(g)
    return g


def check_grid(g):
    errs = []
    rows = g.rows()
    if len(rows) != N or any(len(r) != N for r in rows):
        errs.append("尺寸错")
    border = rows[0] + rows[-1] + "".join(r[0] + r[-1] for r in rows)
    if "#" in border:
        errs.append("贴边(1px 留白被占)")
    comps = ai._components(rows)
    ink = g.ink()
    main = comps[0] / float(ink) if comps and ink else 0
    return errs, ink, main, len(comps)


def cmd_all(args):
    written = []
    for m in modules():
        rows_out = []
        bad = 0
        for iid, name, fn in m.ICONS:
            g = draw_one(fn)
            errs, ink, main, ncomp = check_grid(g)
            if errs or ink < ai.MIN_INK or ink > ai.MAX_INK or main < ai.MIN_MAIN_COMP:
                bad += 1
                print("[WARN] %s %s ink=%d main=%.0f%% comps=%d %s" % (
                    iid, name, ink, main * 100, ncomp, ";".join(errs)))
                if errs or ink < ai.MIN_INK or ink > ai.MAX_INK or main < ai.MIN_MAIN_COMP:
                    print("\n".join(g.rows()))
            rows_out.append("@@@ %s %s" % (iid, name))
            rows_out.extend(g.rows())
            rows_out.append("")
        path = os.path.join(SRC_DIR, m.BATCH)
        with open(path, "w", encoding="utf-8") as fp:
            fp.write("\n".join(rows_out).rstrip("\n") + "\n")
        written.append((m.BATCH, len(m.ICONS), bad))
    for b, cnt, bad in written:
        print("[ OK ] %s  %d 枚%s" % (b, cnt, ("  (%d 枚需返工)" % bad) if bad else ""))
    return 0


def cmd_one(args):
    for iid in args:
        name, fn, _ = find(iid)
        g = draw_one(fn)
        errs, ink, main, ncomp = check_grid(g)
        print("=== %s %s  ink=%d (%.1f%%) main=%.0f%% comps=%d %s" % (
            iid, name, ink, ink * 100.0 / (N * N), main * 100, ncomp, ";".join(errs)))
        print("\n".join(g.rows()))
    return 0


def _render(icons, out, scale, cols, white):
    codex = ai.load_codex()
    by = {e["id"]: e for e in codex}
    objs = []
    for iid, name, fn in icons:
        g = draw_one(fn)
        e = by.get(iid, {})
        objs.append(ai.Icon(iid, e.get("name", name), g.rows(), "src", 0))
    return ai.render(out, white=white, cols=cols, scale=scale, only_icons=objs)


def cmd_preview(args):
    out = args[0]
    ids, scale, cols, white = None, 8, 4, False
    i = 1
    while i < len(args):
        a = args[i]
        if a == "--ids":
            ids = [x.strip() for x in args[i + 1].split(",") if x.strip()]
            i += 2
        elif a == "--scale":
            scale = int(args[i + 1]); i += 2
        elif a == "--cols":
            cols = int(args[i + 1]); i += 2
        elif a == "--white":
            white = True; i += 1
        else:
            i += 1
    m = {iid: (iid, name, fn) for iid, name, fn, _ in all_icons()}
    items = [m[x] for x in (ids or sorted(m))]
    return _render(items, out, scale, cols, white)


def cmd_module(args):
    mod, out = args[0], args[1]
    scale, cols, white = 8, 5, False
    i = 2
    while i < len(args):
        a = args[i]
        if a == "--scale":
            scale = int(args[i + 1]); i += 2
        elif a == "--cols":
            cols = int(args[i + 1]); i += 2
        elif a == "--white":
            white = True; i += 1
        else:
            i += 1
    mm = importlib.import_module(mod)
    return _render(list(mm.ICONS), out, scale, cols, white)


def cmd_write(args):
    """只构建并写出指定模块的 batch_NN.txt（多子代理并行时避免互相覆盖）。"""
    mod = importlib.import_module(args[0])
    rows_out = []
    bad = 0
    for iid, name, fn in mod.ICONS:
        g = draw_one(fn)
        errs, ink, main, ncomp = check_grid(g)
        flag = errs or ink < ai.MIN_INK or ink > ai.MAX_INK or main < ai.MIN_MAIN_COMP
        if flag:
            bad += 1
            print("[FAIL] %s %s ink=%d(%.1f%%) main=%.0f%% comps=%d %s" % (
                iid, name, ink, ink * 100.0 / (N * N), main * 100, ncomp, ";".join(errs)))
        elif not (ai.GOOD_INK[0] <= ink <= ai.GOOD_INK[1]) or main < ai.WARN_MAIN_COMP or ncomp > 5:
            print("[WARN] %s %s ink=%d(%.1f%%) main=%.0f%% comps=%d" % (
                iid, name, ink, ink * 100.0 / (N * N), main * 100, ncomp))
        rows_out.append("@@@ %s %s" % (iid, name))
        rows_out.extend(g.rows())
        rows_out.append("")
    path = os.path.join(SRC_DIR, mod.BATCH)
    with open(path, "w", encoding="utf-8") as fp:
        fp.write("\n".join(rows_out).rstrip("\n") + "\n")
    print("[ OK ] %s  %d 枚%s" % (mod.BATCH, len(mod.ICONS), ("  (%d 枚未过线)" % bad) if bad else ""))
    return 0


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 0
    cmd, rest = sys.argv[1], sys.argv[2:]
    if cmd == "all":
        return cmd_all(rest)
    if cmd == "one":
        return cmd_one(rest)
    if cmd == "preview":
        return cmd_preview(rest)
    if cmd == "module":
        return cmd_module(rest)
    if cmd == "write":
        return cmd_write(rest)
    print("未知命令: %s" % cmd)
    return 1


if __name__ == "__main__":
    sys.exit(main())