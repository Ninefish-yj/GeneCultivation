#!/usr/bin/env python3
# ============================================================
# 单文件行数检查
#
# 用法：python tools/check-file-size.py [--max 800]
#   · 检查 Code/ 与 ModClass.cs 下的 .cs 文件
#   · 超过上限时退出码 1；便于 CI / 提交前拦住超大文件
#   · 只统计源码，跳过 bin/obj 等构建产物
#   · 棘轮基线：tools/file-size-baseline.json 登记的历史超限文件，
#     允许维持其登记行数（不得增长），未登记文件一律按上限判定；
#     文件拆小后可用 --update-baseline 下调基线（只降不升）
# ============================================================
import json
import os
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
BASELINE = os.path.join(ROOT, "tools", "file-size-baseline.json")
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


def load_baseline():
    if not os.path.isfile(BASELINE):
        return {}
    try:
        with open(BASELINE, "r", encoding="utf-8") as f:
            data = json.load(f)
    except (OSError, ValueError):
        return {}
    entries = data.get("files", data) if isinstance(data, dict) else {}
    out = {}
    for k, v in entries.items():
        if k == "note":
            continue
        try:
            out[k.replace("\\", "/")] = int(v)
        except (TypeError, ValueError):
            continue
    return out


def save_baseline(entries):
    payload = {
        "note": "历史超限文件的棘轮基线：行数只允许下降，不允许上升；新文件不得超上限。",
        "files": dict(sorted(entries.items())),
    }
    with open(BASELINE, "w", encoding="utf-8") as f:
        json.dump(payload, f, ensure_ascii=False, indent=2)
        f.write("\n")


def main():
    limit = 800
    args = sys.argv[1:]
    if "--max" in args:
        limit = int(args[args.index("--max") + 1])
    update = "--update-baseline" in args
    baseline = load_baseline()

    rows = sorted(((count_lines(p), p) for p in iter_sources()), reverse=True)
    offenders = [(n, os.path.relpath(p, ROOT).replace("\\", "/")) for n, p in rows if n > limit]
    hard = []      # 超限且高于基线（或未登记）
    regressed = []  # 已登记但比基线更长
    for n, rel in offenders:
        cap = baseline.get(rel)
        if cap is None:
            if update:
                baseline[rel] = n
            else:
                hard.append((n, rel))
        elif n > cap:
            if update:
                # 基线只降不升：只在拆小后下调
                baseline[rel] = min(cap, n)
            else:
                regressed.append((n, rel, cap))
        elif update:
            baseline[rel] = min(cap, n)

    print("[size] files=%d limit=%d over=%d baseline=%d" % (len(rows), limit, len(offenders), len(baseline)))
    for n, rel in offenders:
        cap = baseline.get(rel)
        tag = "基线 %d" % cap if cap else "未登记"
        print("  %5d  %s  (%s)" % (n, rel, tag))
    if rows:
        n, p = rows[0]
        print("[size] 最大文件: %s (%d 行)" % (os.path.relpath(p, ROOT), n))

    if update:
        for rel in list(baseline):
            if not os.path.isfile(os.path.join(ROOT, rel)):
                del baseline[rel]
        save_baseline(baseline)
        print("[size] 已更新基线 %s" % os.path.relpath(BASELINE, ROOT))
        return 0

    if regressed:
        for n, rel, cap in regressed:
            print("[FAIL] %s 增长到 %d 行，超过基线 %d 行" % (rel, n, cap))
        print("[FAIL] 已登记的超大文件不得继续变大，请先拆分再提交")
        return 1
    if hard:
        for n, rel in hard:
            print("[FAIL] %s 为 %d 行，超过上限 %d 且未登记基线" % (rel, n, limit))
        print("[FAIL] 存在超过 %d 行的源文件，请按职责拆分" % limit)
        return 1
    print("[ OK ] 所有源文件不超上限，已登记大文件均未增长")
    return 0


if __name__ == "__main__":
    sys.exit(main())
