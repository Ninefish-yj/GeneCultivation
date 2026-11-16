#!/usr/bin/env python3
# ============================================================
# 模块边界检查（源码模组专用）
#
# 用法：
#   python tools/check-boundaries.py            # 检查，只警告
#   python tools/check-boundaries.py --strict   # 检查，违规退出码 1
#   python tools/check-boundaries.py --init     # 以当前代码为基线重写 modules.json
#
# 说明：
#   · 这是"棘轮"检查：modules.json 的 allowed 记录当前已存在的依赖，
#     新增跨模块 using 会被报出来，旧债不会一次性爆炸。
#   · 只解析 using（含别名 using），不解析全限定名调用；后续可扩展。
#   · 不改业务代码，只读源码与 tests/ 之外的文件。
# ============================================================
import argparse
import datetime
import json
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CONFIG = os.path.join(ROOT, "tools", "modules.json")

DEFAULT_MODULES = {
    "App": ["ModClass.cs"],
    "Core": ["Code/Core"],
    "Data": ["Code/Data"],
    "Realm": ["Code/Realm"],
    "Combat": ["Code/Combat"],
    "UI": ["Code/UI"],
    "Traits": ["Code/Traits"],
    "Events": ["Code/Events"],
    "World": ["Code/Dimension", "Code/Sect", "Code/Disaster"],
    "Integration": ["Code/Integration", "Code/Compat"],
    "Patches": ["Code/Patches"],
}

DEFAULT_NS = {
    "Core": "Core",
    "Data": "Data",
    "Realm": "Realm",
    "Combat": "Combat",
    "UI": "UI",
    "Traits": "Traits",
    "Events": "Events",
    "Dimension": "World",
    "Sect": "World",
    "Disaster": "World",
    "Integration": "Integration",
    "Compat": "Integration",
    "Patches": "Patches",
}

USING_RE = re.compile(
    r"^\s*(?:global\s+)?using\s+(?:static\s+)?(?:[A-Za-z_]\w*\s*=\s*)?Code\.([A-Za-z0-9_]+)"
)
SKIP_DIRS = {"bin", "obj", "_decompile", "_backup_before_rollback", "基因修炼体系", "tests"}


def default_config():
    return {
        "version": 1,
        "note": "allowed 为模块允许依赖的基线；新增依赖需在此显式登记。",
        "modules": {name: {"paths": paths, "allowed": []} for name, paths in DEFAULT_MODULES.items()},
        "namespaceToModule": dict(DEFAULT_NS),
    }


def load_config():
    if not os.path.exists(CONFIG):
        return default_config()
    with open(CONFIG, "r", encoding="utf-8") as f:
        return json.load(f)


def save_config(cfg):
    with open(CONFIG, "w", encoding="utf-8", newline="\n") as f:
        json.dump(cfg, f, ensure_ascii=False, indent=2, sort_keys=False)
        f.write("\n")


def module_of_file(path, modules):
    path = path.replace(os.sep, "/")
    best, best_len = None, -1
    for name, spec in modules.items():
        for base in spec.get("paths", []):
            base = base.replace(os.sep, "/").rstrip("/")
            if path == base or path.startswith(base + "/"):
                if len(base) > best_len:
                    best, best_len = name, len(base)
    return best


def collect_edges(cfg):
    modules = cfg["modules"]
    ns_map = cfg.get("namespaceToModule", DEFAULT_NS)
    edges = {name: {} for name in modules}

    for name, spec in modules.items():
        for base in spec.get("paths", []):
            full = os.path.join(ROOT, base)
            if os.path.isfile(full):
                files = [full]
            elif os.path.isdir(full):
                files = []
                for root, dirs, names in os.walk(full):
                    dirs[:] = [d for d in dirs if d not in SKIP_DIRS]
                    files.extend(os.path.join(root, n) for n in names if n.endswith(".cs"))
            else:
                continue

            for path in files:
                src = module_of_file(os.path.relpath(path, ROOT), modules)
                if src is None:
                    continue
                try:
                    with open(path, "r", encoding="utf-8", errors="ignore") as f:
                        for lineno, line in enumerate(f, 1):
                            m = USING_RE.match(line)
                            if not m:
                                continue
                            dst = ns_map.get(m.group(1))
                            if not dst or dst == src:
                                continue
                            rel = os.path.relpath(path, ROOT).replace(os.sep, "/")
                            edges[src].setdefault(dst, set()).add("%s:%d" % (rel, lineno))
                except OSError:
                    continue

    return edges


def init_config():
    cfg = load_config()
    edges = collect_edges(cfg)
    for name in cfg["modules"]:
        cfg["modules"][name]["allowed"] = sorted(edges.get(name, {}).keys())
    cfg["version"] = 1
    cfg["generated"] = datetime.date.today().isoformat()
    cfg["note"] = "allowed 为模块允许依赖的基线；新增依赖需在此显式登记。"
    cfg.setdefault("namespaceToModule", dict(DEFAULT_NS))
    save_config(cfg)
    total = sum(len(v) for v in edges.values())
    print("[init] modules=%d edges=%d -> %s" % (len(cfg["modules"]), total, CONFIG))


def check(strict):
    if not os.path.exists(CONFIG):
        print("[ERR] 缺少 tools/modules.json，请先运行 --init")
        return 2

    cfg = load_config()
    edges = collect_edges(cfg)
    violations = []
    for src in cfg["modules"]:
        allowed = set(cfg["modules"][src].get("allowed", []))
        for dst, sites in edges.get(src, {}).items():
            if dst not in allowed:
                sample = sorted(sites)[0]
                violations.append((src, dst, sample, len(sites)))

    total = sum(len(v) for v in edges.values())
    print("[bounds] modules=%d edges=%d violations=%d" % (len(cfg["modules"]), total, len(violations)))

    if not violations:
        print("[ OK ] 无新增跨模块依赖")
        return 0

    for src, dst, sample, count in sorted(violations):
        print("[WARN] %s -> %s  (%s，共 %d 处)" % (src, dst, sample, count))
    if strict:
        print("[FAIL] --strict：请把允许的依赖登记到 tools/modules.json，或改回 using 来源")
        return 1
    print("[WARN] 以上为新增跨模块依赖；确认合理后运行 --init 更新基线")
    return 0


def main():
    ap = argparse.ArgumentParser(description="模块边界检查（源码模组）")
    ap.add_argument("--init", action="store_true", help="以当前代码为基线重写 modules.json")
    ap.add_argument("--strict", action="store_true", help="有违规时退出码 1")
    args = ap.parse_args()
    if args.init:
        init_config()
        return 0
    return check(args.strict)


if __name__ == "__main__":
    sys.exit(main())
