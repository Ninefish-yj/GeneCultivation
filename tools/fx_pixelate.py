#!/usr/bin/env python3
# ============================================================
# fx_pixelate.py - 手绘特效帧轻度像素化后处理
#
# 把 AI 手绘 / 柔边贴图帧（242x242）做低分辨率降采样再最近邻放大，
# 得到轻微像素块感，贴近原版单位像素风；不做色板量化，保留辉光渐变。
#
# 口径（实测结论）：
#   · 粒度 80：龙首/人形等主体轮廓可辨，辉光不丢；48 以下会糊成色块。
#   · 不量化色板：强量化会把 Additive 柔辉压成硬色带、破坏通透感。
#   · 仅处理柔边手绘帧书；程序化几何图元（光刃/闪电/光柱/方块裂隙）不经过本脚本。
#
# 用法：
#   python tools/fx_pixelate.py --ids gc_beast_aura,gc_blood_flame_form
#   python tools/fx_pixelate.py --ids gc_xxx --size 80 --dry-run
#
# 说明：只重写帧 PNG，不动 sprites.json；原始帧由 git 跟踪可还原。
# ============================================================
import argparse
import os
import re
import sys

from PIL import Image

try:
    sys.stdout.reconfigure(encoding="utf-8")
except Exception:
    pass

CANVAS = 242
DEFAULT_SIZE = 80
FRAME_RE = re.compile(r"_(\d+)\.png$", re.IGNORECASE)


def clear_transparent_rgba(img: Image.Image) -> Image.Image:
    """alpha=0 的像素 RGB 清零，杜绝透明区残留颜色渗边。"""
    r, g, b, a = img.split()
    mask = a.point(lambda v: 255 if v > 0 else 0)
    black = Image.new("RGB", img.size, (0, 0, 0))
    rgb = Image.composite(Image.merge("RGB", (r, g, b)), black, mask)
    return Image.merge("RGBA", (*rgb.split(), a))


def pixelate_frame(img: Image.Image, size: int) -> Image.Image:
    """242 -> size 区域平均降采样 -> 242 最近邻放大；alpha 同步像素化。"""
    img = img.convert("RGBA")
    small = img.resize((size, size), Image.BOX)
    out = small.resize(img.size, Image.NEAREST)
    return clear_transparent_rgba(out)


def list_frames(directory: str):
    files = [f for f in os.listdir(directory) if FRAME_RE.search(f)]
    files.sort(key=lambda f: int(FRAME_RE.search(f).group(1)))
    return [os.path.join(directory, f) for f in files]


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--ids", required=True, help="帧书 id 列表，逗号分隔（对应 effects 下目录名）")
    ap.add_argument("--size", type=int, default=DEFAULT_SIZE, help="像素化粒度（边长 px，默认 80）")
    ap.add_argument("--dst-root", default=None, help="effects 根目录（默认仓库 GameResources/effects）")
    ap.add_argument("--dry-run", action="store_true", help="只报告将处理的帧，不写盘")
    args = ap.parse_args()

    if args.dst_root:
        dst_root = args.dst_root
    else:
        repo = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
        dst_root = os.path.join(repo, "GameResources", "effects")

    ids = [x.strip() for x in args.ids.split(",") if x.strip()]
    total = 0
    for fid in ids:
        directory = os.path.join(dst_root, fid)
        if not os.path.isdir(directory):
            print("[px] 目录不存在，跳过: " + directory)
            continue
        frames = list_frames(directory)
        print("[px] %s  frames=%d  size=%d" % (fid, len(frames), args.size))
        for path in frames:
            total += 1
            if args.dry_run:
                continue
            with Image.open(path) as im:
                out = pixelate_frame(im, args.size)
            out.save(path, optimize=True)
    print("[px] done. %s 共 %d 帧。" % ("(dry-run)" if args.dry_run else "", total))
    return 0


if __name__ == "__main__":
    sys.exit(main())
