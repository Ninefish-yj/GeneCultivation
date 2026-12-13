#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""清理同一文件里重复的 pixelfx 移植声明（幂等）。

保留优先级：
  1) 形如 `    /// 移植自 pixelfx（...sim 与部分特效改编自 Sprite Fusion...）。` 的规范行；
  2) 若无规范行，则把首条声明就地升级为规范行。
带描述性前缀的行（如“开源能量球特效（MIT，…）。移植自 pixelfx…”）视为说明，原样保留、不参与去重。
"""
import os
import sys

CANON = "移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。"


def is_decl(stripped):
    body = stripped
    for p in ("///", "//"):
        if body.startswith(p):
            body = body[len(p):].strip()
            break
    return body.startswith("移植自 pixelfx")


def is_canonical(stripped):
    body = stripped
    for p in ("///", "//"):
        if body.startswith(p):
            body = body[len(p):].strip()
            break
    return body == CANON


def main():
    d = sys.argv[1] if len(sys.argv) > 1 else "Code/Combat/Fx/PixelFx"
    changed = []
    for name in sorted(os.listdir(d)):
        if not name.endswith(".cs"):
            continue
        p = os.path.join(d, name)
        with open(p, "r", encoding="utf-8") as fh:
            lines = fh.read().splitlines(True)
        idx = [i for i, ln in enumerate(lines) if "移植自 pixelfx" in ln and is_decl(ln.strip())]
        if len(idx) <= 1:
            continue
        canon = [i for i in idx if is_canonical(lines[i].strip())]
        if canon:
            keep = canon[0]
            drop = [i for i in idx if i != keep]
        else:
            keep = idx[0]
            indent = lines[keep][: len(lines[keep]) - len(lines[keep].lstrip())]
            lines[keep] = indent + "/// " + CANON + "\n"
            drop = idx[1:]
        for i in reversed(drop):
            del lines[i]
        with open(p, "w", encoding="utf-8", newline="") as fh:
            fh.write("".join(lines))
        changed.append(name)
    print("cleaned %d: %s" % (len(changed), ", ".join(changed)))


if __name__ == "__main__":
    main()
