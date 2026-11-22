#!/usr/bin/env python3
# ============================================================
# fx_normalize.py - AI / 手绘特效帧规整工具
#
# 把原始大图（AI 直出，尺寸/边距/命名不保证）规整成清单规格：
#   · 画布 242x242 透明底，四周 8px 安全边（主体不贴边）
#   · 直通 alpha：透明区 RGB 清零，避免半透明边缘渗底色
#   · 帧号两位补零命名 <id>_NN.png，按文件名尾部数字排序
#   · 生成 sprites.json（PivotX/PivotY/PixelsPerUnit）
#   · 质检：每帧透明占比 / bbox；循环特效首末帧差异（闭合提示）
#
# 用法：
#   python tools/fx_normalize.py --src <原始帧目录> --id gc_space_tear
#   python tools/fx_normalize.py --src <dir> --id gc_xxx --pivot-y 0.15 --loop
#
# 说明：只做尺寸/边距/命名/alpha 规整，不改主体造型；帧间连贯性需在出图阶段控制。
# ============================================================
import argparse
import json
import os
import re
import sys

from PIL import Image, ImageChops

try:
    sys.stdout.reconfigure(encoding="utf-8")
except Exception:
    pass

CANVAS = 242
MARGIN = 8
SAFE = CANVAS - MARGIN * 2          # 226
DEFAULT_PPU = 64
FRAME_DIGITS = 2


def frame_number(name: str) -> int:
    """取文件名（去扩展名）末尾连续数字作为帧号；无尾部数字返回 0。"""
    stem = os.path.splitext(os.path.basename(name))[0]
    m = re.search(r"(\d+)\s*$", stem)
    return int(m.group(1)) if m else 0


def list_png(src: str):
    files = [f for f in os.listdir(src) if f.lower().endswith(".png")]
    files.sort(key=lambda f: (frame_number(f), f))
    return [os.path.join(src, f) for f in files]


def clear_transparent_rgba(img: Image.Image) -> Image.Image:
    """alpha=0 的像素 RGB 清零（直通 alpha，杜绝透明区残留颜色渗出黑边）。"""
    r, g, b, a = img.split()
    mask = a.point(lambda v: 255 if v > 0 else 0)
    black = Image.new("RGB", img.size, (0, 0, 0))
    rgb = Image.composite(Image.merge("RGB", (r, g, b)), black, mask)
    return Image.merge("RGBA", (*rgb.split(), a))


def fit_to_safe(crop: Image.Image) -> Image.Image:
    """裁剪图等比缩入安全区 226x226（不放大超过原尺寸比例之外的框）。"""
    w, h = crop.size
    if w == 0 or h == 0:
        return crop
    scale = min(SAFE / w, SAFE / h, 1.0)
    # AI 原图通常远大于 242，scale<1；若素材已小于安全区则保持原尺寸不放大。
    nw = max(1, round(w * scale))
    nh = max(1, round(h * scale))
    return crop.resize((nw, nh), Image.LANCZOS)


def normalize_frame(img: Image.Image) -> Image.Image:
    img = img.convert("RGBA")
    alpha = img.getchannel("A")
    bbox = alpha.getbbox()
    canvas = Image.new("RGBA", (CANVAS, CANVAS), (0, 0, 0, 0))
    if bbox is None:
        return canvas  # 全透明收尾帧
    crop = img.crop(bbox)
    fit = fit_to_safe(crop)
    fw, fh = fit.size
    ox = (CANVAS - fw) // 2
    oy = (CANVAS - fh) // 2
    canvas.paste(fit, (ox, oy), fit)
    return clear_transparent_rgba(canvas)


def alpha_mask(img: Image.Image):
    return img.getchannel("A")


def diff_ratio(a: Image.Image, b: Image.Image) -> float:
    """两帧 alpha 掩码不一致像素占比（0..1）。"""
    diff = ImageChops.difference(alpha_mask(a), alpha_mask(b))
    hist = diff.histogram()
    total = a.size[0] * a.size[1]
    nonzero = sum(hist[1:])
    return nonzero / total if total else 0.0


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--src", required=True, help="原始帧目录（PNG）")
    ap.add_argument("--id", required=True, help="特效 id（目录名与帧名前缀）")
    ap.add_argument("--dst-root", default=None, help="输出根目录（默认 仓库 GameResources/effects）")
    ap.add_argument("--pivot-y", type=float, default=0.5, help="轴心 Y：中心 0.5，地面 0.15")
    ap.add_argument("--loop", action="store_true", help="循环特效：额外报告首末帧闭合差异")
    ap.add_argument("--ppu", type=float, default=DEFAULT_PPU)
    ap.add_argument("--layer", default="Over", choices=["Ground", "Behind", "Over", "Top", "Cine"],
                    help="挂载图层（清单：主体/高光分层）")
    ap.add_argument("--blend", default="Alpha", choices=["Alpha", "Additive"],
                    help="混合模式：能量核心用 Additive，烟尘碎屑血泊用 Alpha")
    ap.add_argument("--fps", type=float, default=24.0, help="播放帧率（清单默认 24）")
    args = ap.parse_args()

    if not os.path.isdir(args.src):
        print("[fx] src not found: " + args.src)
        return 1

    if args.dst_root:
        dst_root = args.dst_root
    else:
        repo = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
        dst_root = os.path.join(repo, "GameResources", "effects")
    out_dir = os.path.join(dst_root, args.id)
    os.makedirs(out_dir, exist_ok=True)

    pngs = list_png(args.src)
    if not pngs:
        print("[fx] no png in: " + args.src)
        return 1

    out_frames = []
    print("[fx] id=%s frames=%d out=%s" % (args.id, len(pngs), out_dir))
    for idx, path in enumerate(pngs):
        with Image.open(path) as im:
            frame = normalize_frame(im)
        name = "%s_%0*d.png" % (args.id, FRAME_DIGITS, idx)
        frame.save(os.path.join(out_dir, name), optimize=True)
        out_frames.append(frame)

        a = frame.getchannel("A")
        hist = a.histogram()
        total = frame.size[0] * frame.size[1]
        opaque = hist[255] / total
        transparent = hist[0] / total
        bb = a.getbbox()
        bb_str = "empty" if bb is None else "x%d-%d y%d-%d" % (bb[0], bb[2], bb[1], bb[3])
        print("  [%02d] %s  opaque=%.0f%% transparent=%.0f%% bbox=%s"
              % (idx, name, opaque * 100, transparent * 100, bb_str))

    meta = {
        "Default": {
            "PivotX": 0.5,
            "PivotY": round(args.pivot_y, 4),
            "PixelsPerUnit": args.ppu,
            "Layer": args.layer,
            "Blend": args.blend,
            "Loop": bool(args.loop),
            "Fps": args.fps,
        }
    }
    with open(os.path.join(out_dir, "sprites.json"), "w", encoding="utf-8") as f:
        json.dump(meta, f, ensure_ascii=False, indent=2)

    if args.loop and len(out_frames) >= 2:
        d = diff_ratio(out_frames[0], out_frames[-1])
        print("[fx] loop closure first-vs-last alpha diff=%.1f%% (越低越闭合)" % (d * 100))
    print("[fx] done.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
