#!/usr/bin/env python3
# ============================================================
# 单文件行数检查
#
# 用法：python tools/check-file-size.py [--max 800]
#   · 检查 Code/ 与 ModClass.cs 下的 .cs 文件
#   · 超过上限时退出码 1；便于 CI / 提交前拦住超大文件
#   · 只统计源码，跳过 bin/obj 等构建产物
# ============================================================
import os
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SKIP_DIRS = {"bin", "obj", ".git", "tests", "_decompile", "_backup_before_rollback", "基因修炼体系"}


def iter_sources():
    for base, dirs, files in os.walk(os.path.join(ROOT, "Code")):
        dirs[:] = [d for d in dirs if d not in SKIP_DIRS]
        for name in files:
            if name.endswith(".cs"):
                yield os.path.join(base, name)
    top = os.path.join(ROOT, "ModClass.cs")
    if os.path.isfile(top):
        yield top


def count_lines(path):
    try:
        with open(path, "r", encoding="utf-8", errors="ignore") as f:
            return sum(1 for _ in f)
    except OSError:
        return 0


def main():
    limit = 800
    args = sys.argv[1:]
    if "--max" in args:
        limit = int(args[args.index("--max") + 1])

    rows = sorted(((count_lines(p), p) for p in iter_sources()), reverse=True)
    offenders = [(n, p) for n, p in rows if n > limit]
    print("[size] files=%d limit=%d offenders=%d" % (len(rows), limit, len(offenders)))
    for n, p in offenders:
        print("  %5d  %s" % (n, os.path.relpath(p, ROOT)))
    if rows:
        n, p = rows[0]
        print("[size] 最大文件: %s (%d 行)" % (os.path.relpath(p, ROOT), n))

    if offenders:
        print("[FAIL] 存在超过 %d 行的源文件，请按职责拆分" % limit)
        return 1
    print("[ OK ] 所有源文件均在 %d 行以内" % limit)
    return 0


if __name__ == "__main__":
    sys.exit(main())
