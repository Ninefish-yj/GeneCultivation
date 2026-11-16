#!/usr/bin/env python3
# ============================================================
# CodeWiki 链接检查
#
# 用法：python tools/check-wiki-links.py [--strict]
#   · 默认发现失效链接时退出码 1（链接错误不应进入提交）
#   · 支持相对路径与 file:/// 绝对路径
#   · 支持 #L12-L34 行号锚点，检查是否越界
# ============================================================
import glob
import os
import re
import sys
import urllib.parse

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
LINK_RE = re.compile(r"\[[^\]]*\]\(([^)\s]+)(?:\s+\"[^\"]*\")?\)")


def check_anchor(path, anchor):
    m = re.match(r"^L(\d+)(?:-L(\d+))?$", anchor)
    if not m:
        return None
    start = int(m.group(1))
    end = int(m.group(2) or start)
    try:
        total = sum(1 for _ in open(path, "r", encoding="utf-8", errors="ignore"))
    except OSError:
        return None
    if start < 1 or end < start or end > total:
        return "行号 %s 越界（文件共 %d 行）" % (anchor, total)
    return None


def main():
    broken = []
    files = sorted(glob.glob(os.path.join(ROOT, "CodeWiki", "*.md")))
    for md in files:
        with open(md, "r", encoding="utf-8", errors="ignore") as f:
            text = f.read()
        for m in LINK_RE.finditer(text):
            raw = m.group(1)
            if raw.startswith(("http://", "https://", "mailto:", "#")):
                continue
            target, _, anchor = raw.partition("#")
            target = urllib.parse.unquote(target)
            if not target:
                continue
            if target.startswith("file://"):
                path = target[7:]
                if not os.path.isabs(path):
                    path = "/" + path
            else:
                path = os.path.normpath(os.path.join(os.path.dirname(md), target))
            rel = os.path.relpath(md, ROOT)
            if not os.path.exists(path):
                broken.append((rel, raw, "文件不存在"))
                continue
            if anchor and os.path.isfile(path):
                err = check_anchor(path, anchor)
                if err:
                    broken.append((rel, raw, err))

    print("[wiki] files=%d broken=%d" % (len(files), len(broken)))
    if not broken:
        print("[ OK ] 文档链接全部有效")
        return 0
    for rel, raw, why in broken:
        print("[FAIL] %s -> %s（%s）" % (rel, raw, why))
    return 1


if __name__ == "__main__":
    sys.exit(main())
