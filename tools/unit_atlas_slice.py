#!/usr/bin/env python3
# ============================================================
# unit_atlas_slice.py - L2 自定义单位图集等格切片器（离线工具）
#
# 把一张网格排布的单位像素图集（AI 出图 / 手绘横拼）切成单帧 PNG，
# 并生成清单 unit_sprites.json；运行时单位帧加载器按清单把 Sprite.name
# 赋成 idle_N / walk_N / swim_N，再由原版动画序列按名取帧播放。
#
# 原版规格（实测 0.51.2 build 719 反编译 + 提取图集）：
#   · 帧名即取帧键：animation_idle=["idle_0",...], animation_walk=["walk_0",...],
#     animation_swim=["swim_0",...]；createAnim 按 Sprite.name 查字典组帧，
#     播放再按帧序下标取帧（Sprite.name 权威，单帧数组顺序无关）。
#   · 帧名序列：idle 最多 4 帧(idle_0..3)，walk/swim 最多 6 帧(walk_0..5)。
#   · 动态兜底 Sprite.Create：pivot=(0.5,0.5)，PPU=1；实体图集 PPU 沿用导入器，
#     本工具 PPU/pivot 均为可配置项，首件实体落地后需在实机对照原版单位校准。
#   · 实测图集布局：人形文明单位 4 列，主体行 + 阴影行（57x34，格约 14x17，
#     本体 8-9 宽 x 9-13 高）；兽形 4 帧横排（格约 8x10）。shadow=false 的
#     单位（如火元素）无阴影行。
#   · 单位实体为硬边像素：运行时贴图 filterMode=Point（区别于特效帧书 Bilinear）。
#
# 用法：
#   python tools/unit_atlas_slice.py --src <图集.png> --id gc_summon_wisp \
#       --cols 4 --rows 2 --row-maps idle,walk
#   python tools/unit_atlas_slice.py --src atlas.png --id gc_x --cols 4 --rows 2 \
#       --row-maps idle,walk --shadow-rows 1 --trim --dry-run
#
# 说明：只切格/命名/出清单，不改主体造型；透明区 RGB 清零直通 alpha。
# ============================================================
import argparse
import json
import os
import sys

from PIL import Image

try:
    sys.stdout.reconfigure(encoding="utf-8")
except Exception:
    pass

ANIM_NAMES = ("idle", "walk", "swim")


def clear_transparent_rgba(img: Image.Image) -> Image.Image:
    """alpha=0 的像素 RGB 清零，杜绝透明区残留颜色渗边。"""
    r, g, b, a = img.split()
    mask = a.point(lambda v: 255 if v > 0 else 0)
    black = Image.new("RGB", img.size, (0, 0, 0))
    rgb = Image.composite(Image.merge("RGB", (r, g, b)), black, mask)
    return Image.merge("RGBA", (*rgb.split(), a))


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--src", required=True, help="网格图集 PNG 路径")
    ap.add_argument("--id", required=True, help="自定义单位 id（输出目录名与帧名前缀）")
    ap.add_argument("--cols", type=int, required=True, help="图集列数")
    ap.add_argument("--rows", type=int, required=True, help="图集行数")
    ap.add_argument("--row-maps", required=True,
                    help="每行动画类，逗号分隔，按行序，如 idle,walk；行号未列出则跳过")
    ap.add_argument("--shadow-rows", default="",
                    help="需跳过的阴影行号（0 基，逗号分隔），阴影帧不导出主体")
    ap.add_argument("--frame-w", type=int, default=0, help="单格宽 px（缺省按图集宽/列均分）")
    ap.add_argument("--frame-h", type=int, default=0, help="单格高 px（缺省按图集高/行均分）")
    ap.add_argument("--cell-w", type=int, default=0, help="输出帧画布宽 px（缺省=格宽）")
    ap.add_argument("--cell-h", type=int, default=0, help="输出帧画布高 px（缺省=格高）")
    ap.add_argument("--trim", action="store_true", help="每格先裁非透明 bbox，再居中贴回画布")
    ap.add_argument("--ppu", type=float, default=1.0, help="单位 PPU（实机对照原版校准，默认 1）")
    ap.add_argument("--pivot-x", type=float, default=0.5)
    ap.add_argument("--pivot-y", type=float, default=0.5,
                    help="轴心 Y：中心 0.5；脚落地站立单位常用 0.15")
    ap.add_argument("--dst-root", default=None, help="输出根目录（默认 仓库 GameResources/units）")
    ap.add_argument("--dry-run", action="store_true", help="只报告切格布局与质检，不写盘")
    args = ap.parse_args()

    if not os.path.isfile(args.src):
        print("[unit-slice] 图集不存在: " + args.src)
        return 1

    row_maps = [x.strip() for x in args.row_maps.split(",") if x.strip()]
    shadow_rows = {int(x) for x in args.shadow_rows.split(",") if x.strip()}
    if len(row_maps) != args.rows:
        print("[unit-slice] 警告: row-maps 段数(%d) 与 rows(%d) 不一致，缺省行按 idle 顺延"
              % (len(row_maps), args.rows))

    img = Image.open(args.src).convert("RGBA")
    W, H = img.size
    cell_w = args.frame_w or W // args.cols
    cell_h = args.frame_h or H // args.rows
    out_w = args.cell_w or cell_w
    out_h = args.cell_h or cell_h
    print("[unit-slice] 图集 %dx%d  格 %dx%d  画布 %dx%d  行映射=%s"
          % (W, H, cell_w, cell_h, out_w, out_h, ",".join(row_maps)))

    animations = {name: [] for name in ANIM_NAMES}
    frames_meta = []
    frames_img = []
    warnings = []
    total = 0

    for r in range(args.rows):
        anim = row_maps[r] if r < len(row_maps) else row_maps[-1]
        if anim not in ANIM_NAMES:
            warnings.append("行 %d 动画类 '%s' 非法，跳过" % (r, anim))
            continue
        if r in shadow_rows:
            print("[unit-slice] 行 %d 阴影行，跳过" % r)
            continue
        seq = 0
        for c in range(args.cols):
            x0 = c * cell_w
            y0 = r * cell_h
            x1 = min(x0 + cell_w, W)
            y1 = min(y0 + cell_h, H)
            tile = img.crop((x0, y0, x1, y1))
            bbox = tile.getchannel("A").getbbox()
            if bbox is None:
                warnings.append("格 (r%d,c%d) 全透明，跳过" % (r, c))
                continue

            frame_name = "%s_%d" % (anim, seq)
            file_name = "%s_%s_%d.png" % (args.id, anim, seq)

            if args.trim:
                body = tile.crop(bbox)
                canvas = Image.new("RGBA", (out_w, out_h), (0, 0, 0, 0))
                ox = (out_w - body.width) // 2
                oy = (out_h - body.height) // 2
                canvas.paste(body, (ox, oy), body)
                tile = canvas
            elif tile.width != out_w or tile.height != out_h:
                canvas = Image.new("RGBA", (out_w, out_h), (0, 0, 0, 0))
                canvas.paste(tile, (0, 0), tile)
                tile = canvas
            frame = clear_transparent_rgba(tile)

            bb = frame.getchannel("A").getbbox()
            bb_str = "empty" if bb is None else "x%d-%d y%d-%d" % (bb[0], bb[2], bb[1], bb[3])
            print("  [r%d c%d] %s  frame=%s  bbox=%s" % (r, c, file_name, frame_name, bb_str))

            animations[anim].append(frame_name)
            frames_meta.append({
                "file": file_name,
                "name": frame_name,
                "anim": anim,
                "index": seq,
                "col": c,
                "row": r,
                "bbox": list(bb) if bb else None,
            })
            frames_img.append(frame)
            seq += 1
            total += 1

    # 清单：渲染参数 + 各动画帧名序 + 明细（供运行时加载器赋 Sprite.name / 装配）
    manifest = {
        "Default": {
            "PivotX": args.pivot_x,
            "PivotY": args.pivot_y,
            "PixelsPerUnit": args.ppu,
            "CellW": out_w,
            "CellH": out_h,
            "FilterMode": "Point",
        },
        "Animations": {k: v for k, v in animations.items() if v},
        "Frames": frames_meta,
    }

    if args.dst_root:
        dst_root = args.dst_root
    else:
        repo = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
        dst_root = os.path.join(repo, "GameResources", "units")
    out_dir = os.path.join(dst_root, args.id)

    if args.dry_run:
        print("[unit-slice] (dry-run) 共 %d 帧；清单预览:" % total)
        print(json.dumps(manifest["Animations"], ensure_ascii=False, indent=2))
    else:
        os.makedirs(out_dir, exist_ok=True)
        for fm, frame in zip(frames_meta, frames_img):
            frame.save(os.path.join(out_dir, fm["file"]), optimize=True)
        with open(os.path.join(out_dir, "unit_sprites.json"), "w", encoding="utf-8") as f:
            json.dump(manifest, f, ensure_ascii=False, indent=2)
        print("[unit-slice] 已写出 %d 帧 + unit_sprites.json -> %s" % (total, out_dir))

    for w in warnings:
        print("[unit-slice] 警告: " + w)
    if total == 0:
        print("[unit-slice] 未切出任何有效帧，请检查列行/阴影行参数。")
        return 1
    print("[unit-slice] done. 帧 %d（idle=%d walk=%d swim=%d）"
          % (total, len(animations["idle"]), len(animations["walk"]), len(animations["swim"])))
    return 0


if __name__ == "__main__":
    sys.exit(main())
