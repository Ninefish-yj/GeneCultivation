#!/usr/bin/env python3
# ============================================================
# batch.py —— 工作区未提交改动分批提交推送
#
# 用法：
#   python3 tools/ops/batch.py                    # 只看计划（默认 dry-run，不会真提交）
#   python3 tools/ops/batch.py --yes              # 真提交推送
#   python3 tools/ops/batch.py --yes --max 40     # 每批最多 40 个文件（默认 60）
#   python3 tools/ops/batch.py --only code,docs   # 只推指定桶
#   python3 tools/ops/batch.py --list             # 列出改动文件与所属桶
#
# 规则：
#   · 只处理「已跟踪的文件改动 + 未被 .gitignore 忽略的新文件」，dist/ 与构建产物永不入库
#   · 按桶（贴图资源 → 代码 → 测试 → 文案 → 工具 → 文档 → 其他）依次切片，每批 ≤ max 文件
#   · 开跑前先跑一次全量门禁（gate.py），过不了直接停；每批提交前跑一次静态门禁（gate.py --quick）
#   · 每批单独 commit + push，push 失败立刻停（不吞错、不重试成一条大 commit）
#   · 分批计划与实际产出都打印出来，便于核对
# ============================================================
import json
import os
import re
import subprocess
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

# 桶顺序：先资源（大二进制，独立成批便于回滚），再代码，再周边
BUCKET_ORDER = ["assets", "code", "tests", "locales", "tools", "docs", "other"]

BUCKET_RULES = [
    ("assets", re.compile(r"^(GameResources|verification/assets|docs/assets)/|\.(png|gif|ogg|wav|mp3|ttf|otf|jpg|jpeg|webp|bmp|ico)$", re.I)),
    ("tests", re.compile(r"^(tests/|.*Tests\.cs$)", re.I)),
    ("code", re.compile(r"^(Code/|ModClass\.cs$)|\.(cs|csproj|sln)$", re.I)),
    ("locales", re.compile(r"^Locales/|\.json$", re.I)),
    ("tools", re.compile(r"^(tools/|\.github/)", re.I)),
    ("docs", re.compile(r"^(docs/|verification/|README|LICENSE|CHANGELOG)|\.(md|txt)$", re.I)),
]

NEVER = re.compile(r"^(dist/|bin/|obj/|\.git/)|\.(zip|pdb|log|pyc|bak|orig|tmp)$", re.I)

# 临时工作目录：不入库（加 --include-scratch 可强制纳入）
SCRATCH = re.compile(r"^(preview_work/|_scratch/|tmp/)", re.I)

BUCKET_TITLE = {
    "assets": "资源贴图",
    "code": "代码",
    "tests": "单测",
    "locales": "文案",
    "tools": "工具",
    "docs": "文档",
    "other": "其他",
}


def sh(cmd, check=True, quiet=False):
    p = subprocess.run(cmd, cwd=ROOT, capture_output=True, text=True)
    if check and p.returncode != 0:
        raise SystemExit("[batch] 命令失败：%s\n%s" % (" ".join(cmd), (p.stdout + p.stderr)[-2000:]))
    if not quiet:
        out = (p.stdout or "").strip()
        if out:
            print(out)
    return p


def collect():
    """返回 [(状态, 路径)]，状态 M/A/D；重命名取目标路径。"""
    rows = []
    out = sh(["git", "status", "--porcelain=v1", "-z", "--untracked-files=all"], quiet=True).stdout
    items = [x for x in out.split("\0")]
    i = 0
    while i < len(items):
        item = items[i]
        i += 1
        if len(item) < 4:
            continue
        code, path = item[:2], item[3:]
        if code[0] in ("R", "C"):
            if i < len(items):  # 下一个字段是原路径，跳过
                i += 1
            status = "M"
        elif "D" in code:
            status = "D"
        elif code.strip() == "??":
            status = "A"
        else:
            status = "M"
        rows.append((status, path))
    return rows


def bucket_of(path):
    for name, rx in BUCKET_RULES:
        if rx.search(path):
            return name
    return "other"


def plan(rows, max_files, only, include_scratch=False):
    groups = {}
    skipped = []
    for status, path in rows:
        if NEVER.search(path):
            continue
        if not include_scratch and SCRATCH.search(path):
            skipped.append(path)
            continue
        b = bucket_of(path)
        if only and b not in only:
            continue
        groups.setdefault(b, []).append((status, path))

    batches = []
    for b in BUCKET_ORDER:
        items = sorted(groups.get(b, []), key=lambda x: x[1])
        for i in range(0, len(items), max_files):
            batches.append((b, items[i:i + max_files]))
    return batches


def gate(quick):
    cmd = [sys.executable, "tools/ops/gate.py"] + (["--quick"] if quick else [])
    p = subprocess.run(cmd, cwd=ROOT, capture_output=True, text=True)
    print((p.stdout or "").strip()[-3000:])
    return p.returncode == 0


def main():
    args = sys.argv[1:]
    do_push = "--yes" in args
    list_only = "--list" in args
    max_files = 60
    if "--max" in args:
        max_files = int(args[args.index("--max") + 1])
    only = None
    if "--only" in args:
        only = {s.strip() for s in args[args.index("--only") + 1].split(",") if s.strip()}
        bad = only - set(BUCKET_ORDER)
        if bad:
            raise SystemExit("[batch] 未知桶：%s（可选：%s）" % (",".join(bad), ",".join(BUCKET_ORDER)))

    rows = collect()
    if not rows:
        print("[batch] 工作区没有待提交改动")
        return 0

    batches = plan(rows, max_files, only, include_scratch="--include-scratch" in args)
    total = sum(len(b[1]) for b in batches)
    scratch = [p for _, p in rows if SCRATCH.search(p)]
    print("[batch] 待处理 %d 个文件，分 %d 批（每批 ≤ %d）" % (total, len(batches), max_files))
    if scratch:
        print("[batch] 跳过临时目录 %d 个文件（%s；要纳入加 --include-scratch）"
              % (len(scratch), sorted({p.split("/")[0] + "/" for p in scratch})[0]))
    for i, (b, items) in enumerate(batches, 1):
        dels = sum(1 for s, _ in items if s == "D")
        print("  批 %d/%d  %-4s %-4s %3d 个文件%s" % (i, len(batches), BUCKET_TITLE[b], b, len(items),
                                                    ("（含删除 %d）" % dels) if dels else ""))
        if list_only or not do_push:
            for s, p in items[:max_files]:
                print("      %s %s" % (s, p))

    if not do_push:
        print("[batch] dry-run：未提交。确认无误后加 --yes 执行")
        return 0

    print("[batch] 先跑全量门禁 …")
    if not gate(quick=False):
        raise SystemExit("[batch] 全量门禁未通过，已中止（未提交任何文件）")

    for i, (b, items) in enumerate(batches, 1):
        paths = [p for _, p in items]
        sh(["git", "add", "-A", "--"] + paths, quiet=True)
        subject = "chore(%s): 批次 %d/%d %s资源合入（%d 个文件）" % (b, i, len(batches), BUCKET_TITLE[b], len(paths))
        sh(["git", "commit", "-q", "-m", subject, "--"] + paths, quiet=True)
        head = sh(["git", "log", "--oneline", "-1"], quiet=True).stdout.strip()
        print("[commit] %s" % head)
        push = subprocess.run(["git", "push", "origin", "main"], cwd=ROOT, capture_output=True, text=True)
        if push.returncode != 0:
            print((push.stdout + push.stderr)[-1500:])
            raise SystemExit("[batch] 第 %d 批推送失败，已停止（本地已提交，修复后重跑会跳过已提交部分）" % i)
        print("[push] 批 %d/%d 已推送" % (i, len(batches)))
        if i < len(batches):
            if not gate(quick=True):
                raise SystemExit("[batch] 静态门禁在批 %d 之后失败，已停止" % i)

    print("[batch] 全部 %d 批完成" % len(batches))
    return 0


if __name__ == "__main__":
    sys.exit(main())
