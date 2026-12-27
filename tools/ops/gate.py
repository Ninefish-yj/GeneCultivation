#!/usr/bin/env python3
# ============================================================
# gate.py —— 发布前门禁，一条命令跑完全部检查
#
# 用法：
#   python3 tools/ops/gate.py              # 全量：静态三项 + i18n 对账 + 编译 + 单测
#   python3 tools/ops/gate.py --quick      # 只跑静态三项（秒级，提交前用）
#   python3 tools/ops/gate.py --no-tests   # 跳过单测（编译仍跑）
#   python3 tools/ops/gate.py --json       # 机器可读结果（给 batch.py / CI 用）
#
# 退出码：全部通过 0；任一失败 1。
# 通不过时只打印失败项的末尾若干行，避免刷屏。
# ============================================================
import json
import os
import shutil
import subprocess
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
TAIL = 25


def find_dotnet():
    for cand in (os.environ.get("DOTNET"), os.path.expanduser("~/dotnet8/dotnet"), shutil.which("dotnet")):
        if cand and os.path.isfile(cand) and os.access(cand, os.X_OK):
            return cand
    return None


def run(cmd, timeout=1800):
    p = subprocess.run(cmd, cwd=ROOT, capture_output=True, text=True, timeout=timeout)
    return p.returncode, (p.stdout or "") + (p.stderr or "")


def tail(text, n=TAIL):
    lines = [l for l in text.strip().splitlines() if l.strip()]
    return "\n".join(lines[-n:])


def static_steps():
    py = sys.executable
    return [
        ("模块边界", [py, "tools/check-boundaries.py", "--strict"]),
        ("文档链接", [py, "tools/check-wiki-links.py"]),
        ("单文件行数", [py, "tools/check-file-size.py"]),
    ]


def heavy_steps(with_tests=True):
    steps = []
    py = sys.executable
    if os.path.isfile(os.path.join(ROOT, "tools/i18n/audit_icons.py")):
        steps.append(("图标对账", [py, "tools/i18n/audit_icons.py"]))
    dotnet = find_dotnet()
    if dotnet and os.path.isdir(os.path.join(ROOT, "refs")):
        steps.append(("模组编译", [dotnet, "build", "GeneCultivation.csproj", "-c", "Release",
                                 "-p:UseSharedCompilation=false", "--nologo"]))
    if with_tests and dotnet:
        steps.append(("纯逻辑测试", [dotnet, "test", "tests/GeneCultivation.Tests.csproj",
                                 "-c", "Release", "--nologo"]))
    return steps


def main():
    args = set(sys.argv[1:])
    quick = "--quick" in args
    as_json = "--json" in args
    steps = static_steps() if quick else static_steps() + heavy_steps("--no-tests" not in args)

    results = []
    for name, cmd in steps:
        rc, out = run(cmd)
        results.append({"name": name, "ok": rc == 0, "rc": rc, "tail": "" if rc == 0 else tail(out)})
        if not as_json:
            mark = " OK " if rc == 0 else "FAIL"
            print("[%s] %s" % (mark, name))
            if rc != 0:
                print(tail(out))
                break

    ok = all(r["ok"] for r in results)
    if as_json:
        print(json.dumps({"ok": ok, "results": results}, ensure_ascii=False))
    else:
        skipped = [s[0] for s in steps[len(results):]]
        print("[gate] %s%s" % ("全部通过" if ok else "未通过",
                              ("；未执行：" + "、".join(skipped)) if skipped else ""))
    return 0 if ok else 1


if __name__ == "__main__":
    sys.exit(main())
