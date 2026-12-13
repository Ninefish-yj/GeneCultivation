#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""为缺少 pixelfx MIT 移植声明的 .cs 文件补声明（幂等，可重复跑）。

规则：
  - 效果类（含 IPxEffect + PxEffectMeta）：在类 XML 文档注释的 `/// </summary>` 前插入
    `/// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。`
  - 库/基建类：在 `namespace` 行上方插入同文的 `//` 行注释。
  - 已有 `移植自 pixelfx` 的文件跳过；最近 300 秒内被改过的文件跳过（避免与其他分线并发写冲突）。
"""
import argparse
import os
import sys
import time

DECL = "移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。"


def patch(path):
    with open(path, "r", encoding="utf-8") as fh:
        text = fh.read()
    if DECL in text:
        return "skip-has"
    lines = text.splitlines(True)
    is_fx = ("IPxEffect" in text) and ("PxEffectMeta" in text)
    if is_fx:
        # 找最后一个 "/// </summary>" 且其后紧跟 class 声明
        for i in range(len(lines) - 1, -1, -1):
            if lines[i].strip() == "/// </summary>":
                j = i + 1
                while j < len(lines) and not lines[j].strip():
                    j += 1
                if j < len(lines) and lines[j].lstrip().startswith(("public sealed class", "public class")):
                    indent = lines[i][: len(lines[i]) - len(lines[i].lstrip())]
                    lines.insert(i, indent + "/// " + DECL + "\n")
                    with open(path, "w", encoding="utf-8", newline="") as fh:
                        fh.write("".join(lines))
                    return "fx"
                break
        return "fx-no-anchor"
    for i, ln in enumerate(lines):
        if ln.startswith("namespace "):
            lines.insert(i, "// " + DECL + "\n")
            with open(path, "w", encoding="utf-8", newline="") as fh:
                fh.write("".join(lines))
            return "lib"
    return "no-anchor"


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("dir", nargs="?", default="Code/Combat/Fx/PixelFx")
    ap.add_argument("--min-age", type=int, default=300)
    args = ap.parse_args()
    now = time.time()
    stat = {}
    for name in sorted(os.listdir(args.dir)):
        if not name.endswith(".cs"):
            continue
        p = os.path.join(args.dir, name)
        if now - os.path.getmtime(p) < args.min_age:
            stat.setdefault("skip-recent", []).append(name)
            continue
        r = patch(p)
        stat.setdefault(r, []).append(name)
    for k in sorted(stat):
        v = stat[k]
        print("%-16s %3d" % (k, len(v)))
        if k.startswith("skip") or "anchor" in k:
            print("   " + ", ".join(v))


if __name__ == "__main__":
    sys.exit(main())
