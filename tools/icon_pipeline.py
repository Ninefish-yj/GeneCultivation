#!/usr/bin/env python3
# ============================================================
# icon_pipeline.py - 本质基因图标后处理流水线
#
# 把 AI 产出的图标原图（1536 透明/浅底）处理成与现有 64x64 RGBA
# 像素图标一致的落盘格式：去底 -> 裁透明边距 -> 按等级缩放到现有
# 占格中位 -> 居中贴回 64 画布 -> 透明区 RGB 清零防渗边。
#
# 占格基准（对现有 88 枚手绘 essence 图标实测 bbox）：
#   L1 宽中位 36 / L4 宽中位 50；高阶逐档放大，高上限 44。
#
# 用法：
#   python tools/icon_pipeline.py --src raw.png --dst out.png --level 1
#   python tools/icon_pipeline.py --manifest icons.tsv
#       icons.tsv 每行: <gene_id>\t<raw_path>\t<level>\t<dewhite 0|1>
# ============================================================
import argparse
import os
import sys

from PIL import Image

try:
    sys.stdout.reconfigure(encoding="utf-8")
except Exception:
    pass

CANVAS = 64
# 各等级主体宽上限（px），高上限统一 44
W_CAP = {1: 36, 2: 40, 3: 45, 4: 50, 5: 52, 6: 54}
H_CAP = 44
ALPHA_THRESH = 20


def clear_transparent_rgba(img: Image.Image) -> Image.Image:
    """alpha=0 的像素 RGB 清零，杜绝透明区残留颜色渗边。"""
    r, g, b, a = img.split()
    mask = a.point(lambda v: 255 if v > 0 else 0)
    black = Image.new("RGB", img.size, (0, 0, 0))
    rgb = Image.composite(Image.merge("RGB", (r, g, b)), black, mask)
    return Image.merge("RGBA", (*rgb.split(), a))


def remove_light_bg(img: Image.Image) -> Image.Image:
    """中性底去除：低饱和的黑/白/灰背景置透明。
    按边缘连通判定：只去掉与四边连通的背景区域，居中孤立的深色主体（如黑色月牙）保留。
    透明母版不启用。"""
    import numpy as np
    from scipy import ndimage

    a = np.array(img.convert("RGBA")).astype(int)
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    mx = np.maximum(np.maximum(r, g), b)
    mn = np.minimum(np.minimum(r, g), b)
    neutral = (mx - mn) < 30
    candidate = neutral & ((mx < 40) | (mx > 195))
    # 连通域：仅与图像四边接触的候选域判为背景
    lab, n = ndimage.label(candidate)
    border = np.unique(np.concatenate([lab[0, :], lab[-1, :], lab[:, 0], lab[:, -1]]))
    border = border[border > 0]
    bg = np.isin(lab, border)
    a[..., 3] = np.where(bg, 0, 255)
    return Image.fromarray(a.astype("uint8"))


def process(src: str, level: int, dewhite: bool) -> Image.Image:
    im = Image.open(src).convert("RGBA")
    if dewhite:
        im = remove_light_bg(im)
    bbox = im.getbbox()
    if bbox:
        im = im.crop(bbox)
    w, h = im.size
    wcap = W_CAP.get(level, 54)
    scale = min(wcap / w, H_CAP / h, 1.0)
    nw = max(1, round(w * scale))
    nh = max(1, round(h * scale))
    # BOX 区域平均降采样去柔边，再 NEAREST 贴回硬像素
    im = im.resize((nw, nh), Image.BOX)
    canvas = Image.new("RGBA", (CANVAS, CANVAS), (0, 0, 0, 0))
    canvas.alpha_composite(im, ((CANVAS - nw) // 2, (CANVAS - nh) // 2))
    return clear_transparent_rgba(canvas)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--src")
    ap.add_argument("--dst")
    ap.add_argument("--level", type=int, default=1)
    ap.add_argument("--dewhite", action="store_true", help="启用浅色底去除")
    ap.add_argument("--manifest", help="批量 TSV：id\\traw\\tlevel\\tdewhite")
    args = ap.parse_args()

    if args.manifest:
        repo = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
        dst_dir = os.path.join(repo, "GameResources", "ui", "gene_icons")
        total = 0
        with open(args.manifest, encoding="utf-8") as fh:
            for line in fh:
                line = line.strip()
                if not line or line.startswith("#"):
                    continue
                gid, raw, level, dewhite = line.split("\t")
                out = process(raw, int(level), dewhite == "1")
                out.save(os.path.join(dst_dir, gid + ".png"), optimize=True)
                total += 1
                print("[icon] %s  L%s" % (gid, level))
        print("[icon] done. %d 枚。" % total)
        return 0

    if not args.src or not args.dst:
        ap.error("单枚模式需提供 --src 与 --dst")
    out = process(args.src, args.level, args.dewhite)
    out.save(args.dst, optimize=True)
    print("[icon] ->", args.dst)
    return 0


if __name__ == "__main__":
    sys.exit(main())
