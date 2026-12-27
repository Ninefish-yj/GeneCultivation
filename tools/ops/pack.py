#!/usr/bin/env python3
# ============================================================
# pack.py —— 打发行包（pack.ps1 的跨平台等价实现，规则逐条对齐）
#
# 用法：
#   python3 tools/ops/pack.py              # 打包到 dist/GeneCultivation_v<mod.json 版本>.zip
#   python3 tools/ops/pack.py --out DIR    # 指定输出目录
#   python3 tools/ops/pack.py --check-only # 只做完整性自检，不产出 zip
#
# 包结构：外层 GeneCultivation/ 壳，内层 mod.json / ModClass.cs / Code / Locales / GameResources
# 会剔除：__pycache__ bin obj .git .vs .idea、*.py *.log *.pdb *.csproj *.sln *.csv *.txt 等开发残留、
#         除根 README.md 之外的所有 .md、清理后变空的目录
# 自检不通过直接中止，不产出坏包。退出码 0/1。
# ============================================================
import json
import os
import shutil
import sys
import tempfile
import zipfile

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

ROOT_KEEP = ["mod.json", "icon.png", "default_config.json", "LICENSE", "ModClass.cs", "README.md"]
COPY_DIRS = ["Code", "Locales", "GameResources"]
DROP_DIRS = {"__pycache__", "bin", "obj", ".git", ".vs", ".idea"}
DROP_PATTERNS = ["*.py", "*.pyc", "*.pyo", "*.log", "*.pdb", "*.psd", "*.xcf", "*.bak", "*.orig", "*.tmp",
                 "*.sh", "*.ps1", "*.csproj", "*.sln", "*.user", "*.csv", "*.txt", "*.7z", "*.rar",
                 "remaining.txt", "untranslated.csv", "_translation_gaps.txt"]


def read_version():
    with open(os.path.join(ROOT, "mod.json"), "r", encoding="utf-8") as f:
        return json.load(f).get("version", "0.0.0")


def drop_matches(name):
    for pat in DROP_PATTERNS:
        if pat.startswith("*."):
            if name.lower().endswith(pat[1:].lower()):
                return True
        elif name == pat:
            return True
    return False


def stage(pkg_dir):
    for f in ROOT_KEEP:
        src = os.path.join(ROOT, f)
        if os.path.isfile(src):
            shutil.copy2(src, pkg_dir)
    for d in COPY_DIRS:
        src = os.path.join(ROOT, d)
        if os.path.isdir(src):
            shutil.copytree(src, os.path.join(pkg_dir, d))

    removed = 0
    for base, dirs, files in os.walk(pkg_dir, topdown=True):
        for name in list(dirs):
            if name in DROP_DIRS:
                shutil.rmtree(os.path.join(base, name), ignore_errors=True)
                dirs.remove(name)
                removed += 1
    for base, dirs, files in os.walk(pkg_dir):
        for name in files:
            full = os.path.join(base, name)
            if drop_matches(name) or (name.lower().endswith(".md") and full != os.path.join(pkg_dir, "README.md")):
                try:
                    os.remove(full)
                    removed += 1
                except OSError:
                    pass
    # 自底向上清空目录
    rounds = 0
    while True:
        empties = [os.path.join(b, d) for b, ds, fs in os.walk(pkg_dir) for d in ds
                   if not os.listdir(os.path.join(b, d))]
        if not empties:
            break
        for d in empties:
            shutil.rmtree(d, ignore_errors=True)
            removed += 1
        rounds += 1
    return removed, rounds


def selfcheck(pkg_dir):
    problems = []
    if not os.path.isfile(os.path.join(pkg_dir, "mod.json")):
        problems.append("缺 mod.json")
    if not os.path.isfile(os.path.join(pkg_dir, "ModClass.cs")):
        problems.append("缺 ModClass.cs（NML 入口）")
    cs = sum(1 for b, _, fs in os.walk(os.path.join(pkg_dir, "Code")) for f in fs if f.endswith(".cs"))
    if cs <= 0:
        problems.append("Code 下没有 .cs")
    loc = 0
    locdir = os.path.join(pkg_dir, "Locales")
    if os.path.isdir(locdir):
        loc = sum(1 for f in os.listdir(locdir) if f.endswith(".json"))
    if loc < 9:
        problems.append("Locales 只有 %d 个 json（应为 9）" % loc)
    return problems, cs


def main():
    args = sys.argv[1:]
    check_only = "--check-only" in args
    outdir = os.path.join(ROOT, "dist")
    if "--out" in args:
        outdir = os.path.abspath(args[args.index("--out") + 1])

    ver = read_version()
    stage_dir = tempfile.mkdtemp(prefix="gc_pack_")
    pkg_dir = os.path.join(stage_dir, "GeneCultivation")
    os.makedirs(pkg_dir)
    try:
        removed, rounds = stage(pkg_dir)
        problems, cs = selfcheck(pkg_dir)
        if problems:
            for p in problems:
                print("[pack] FAIL: %s" % p)
            print("[pack] 已中止，未生成 zip")
            return 1
        print("[pack] version %s / %d 个 .cs" % (ver, cs))
        if removed:
            print("[pack] 清理开发残留 %d 项，空目录 %d 轮" % (removed, rounds))
        if check_only:
            print("[pack] 自检通过（未生成 zip）")
            return 0

        os.makedirs(outdir, exist_ok=True)
        zip_path = os.path.join(outdir, "GeneCultivation_v%s.zip" % ver)
        if os.path.exists(zip_path):
            os.remove(zip_path)

        entries = 0
        with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED, compresslevel=9) as z:
            for base, dirs, files in os.walk(pkg_dir):
                rel_dir = os.path.relpath(base, stage_dir)
                for name in sorted(files):
                    full = os.path.join(base, name)
                    z.write(full, arcname=os.path.join(rel_dir, name).replace("\\", "/"))
                    entries += 1
        size_mb = round(os.path.getsize(zip_path) / 1048576, 1)
        print("[pack] zip   %s" % zip_path)
        print("[pack] size  %s MB / %d entries" % (size_mb, entries))
        return 0
    finally:
        shutil.rmtree(stage_dir, ignore_errors=True)


if __name__ == "__main__":
    sys.exit(main())
