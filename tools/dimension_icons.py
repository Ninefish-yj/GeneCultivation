#!/usr/bin/env python3
"""维度空间通用图标校验工具（纯开发工具，不参与构建/打包）。

v4 口径：ui/dimension_icons/ 只保存 12 张按「阶段(3) × 状态(4)」共用的通用图，
命名 dim_<embryo|projection|solidified>_<stable|unstable|threat|ruin>.png；
不按超能 entryId 一一配图，不允许 sprite_*.png 残留，资源缺失直接报错（无回退）。

用法：
  python3 tools/dimension_icons.py validate
  python3 tools/dimension_icons.py stats
"""
import os, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ICON_DIR = os.path.join(ROOT, "GameResources", "ui", "dimension_icons")
STAGES = ("embryo", "projection", "solidified")
STATES = ("stable", "unstable", "threat", "ruin")
EXPECTED = ["dim_%s_%s.png" % (s, t) for s in STAGES for t in STATES]

def main():
    if not os.path.isdir(ICON_DIR):
        print("缺少目录: " + ICON_DIR); return 1
    files = sorted(f for f in os.listdir(ICON_DIR) if f.endswith(".png"))
    missing = [f for f in EXPECTED if f not in files]
    extra = [f for f in files if f not in EXPECTED]
    empty = [f for f in files if os.path.getsize(os.path.join(ICON_DIR, f)) == 0]
    if missing or extra or empty:
        print("维度空间通用图标校验失败: missing=%s extra=%s empty=%s" % (missing, extra, empty))
        return 1
    print("维度空间通用图标校验通过: %d 张（3 阶段 × 4 状态）" % len(files))
    return 0

if __name__ == "__main__":
    sys.exit(main())
