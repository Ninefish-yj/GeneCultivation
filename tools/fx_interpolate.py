#!/usr/bin/env python3
# ============================================================
# fx_interpolate.py - 关键帧补帧（4 帧 → 24~36 帧，24 fps）
#
# 用法：
#   python tools/fx_interpolate.py --id gc_element_doom --frames 36
#   python tools/fx_interpolate.py --all
#
# 做法：
#   · 读取目录内现有 <id>_NN.png 关键帧（按帧号排序，须 ≥2 帧）
#   · 关键帧均匀映射到目标时间轴，段内用 DIS 光流双向 warp + 时间混合补间
#   · 全程预乘 alpha，避免半透明边缘渗黑边
#   · 覆盖写入 <id>_NN.png（画布尺寸、sprites.json 不动）
#
# 说明：只做时间轴补间，不改主体造型；关键帧之间的叙事节奏仍由出图决定。
# ============================================================
import argparse
import glob
import os
import re
import sys

import cv2
import numpy as np

ROOT = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))),
                    "GameResources", "effects")

# 清单约定的目标帧数（美术清单已归档私有仓；此处为现役帧书规格）
TARGET = {
    "gc_space_tear": 32,
    "gc_holy_judgment": 30,
    "gc_fate_verdict": 32,
    "gc_element_doom": 36,
    "gc_blood_ocean": 30,
    "gc_concept_null": 30,
    "gc_blade_downfall": 24,
}


def frame_no(path):
    stem = os.path.splitext(os.path.basename(path))[0]
    m = re.search(r"(\d+)$", stem)
    return int(m.group(1)) if m else 0


def load(path):
    img = cv2.imread(path, cv2.IMREAD_UNCHANGED)
    if img is None:
        raise SystemExit("读取失败: " + path)
    if img.ndim == 3 and img.shape[2] == 4:
        img = cv2.cvtColor(img, cv2.COLOR_BGRA2RGBA)
    else:
        img = cv2.cvtColor(img, cv2.COLOR_BGR2RGB)
        img = np.dstack([img, np.full(img.shape[:2], 255, np.uint8)])
    return img.astype(np.float32) / 255.0


def gray(px):
    rgb = px[..., :3]
    lum = 0.299 * rgb[..., 0] + 0.587 * rgb[..., 1] + 0.114 * rgb[..., 2]
    return np.clip(lum * px[..., 3] * 255.0, 0, 255).astype(np.uint8)


_DIS = cv2.DISOpticalFlow_create(cv2.DISOPTICAL_FLOW_PRESET_MEDIUM)


def flow(a, b):
    return _DIS.calc(gray(a), gray(b), None)


def warp(img, fl, t):
    h, w = fl.shape[:2]
    gx, gy = np.meshgrid(np.arange(w, dtype=np.float32), np.arange(h, dtype=np.float32))
    mx = (gx + fl[..., 0] * t).astype(np.float32)
    my = (gy + fl[..., 1] * t).astype(np.float32)
    return cv2.remap(img, mx, my, cv2.INTER_LINEAR, borderMode=cv2.BORDER_CONSTANT, borderValue=0)


def to_premult(px):
    a = px[..., 3:4]
    return np.concatenate([px[..., :3] * a, a], axis=2)


def from_premult(px):
    a = px[..., 3:4]
    rgb = px[..., :3] / np.maximum(a, 1e-4)
    return np.clip(np.concatenate([rgb, a], axis=2), 0, 1)


def blend(a, b, t):
    """a、b 为预乘 RGBA；段内光流插值。"""
    fab = flow(a, b)
    fba = flow(b, a)
    wa = warp(a, fab, t)
    wb = warp(b, fba, 1.0 - t)
    # 光流位移过大时退化为交叉淡化（大数据量抖动会撕裂画面）
    if np.median(np.hypot(fab[..., 0], fab[..., 1])) > 48:
        wa, wb = a, b
    return wa * (1.0 - t) + wb * t


def save(path, px):
    out = (np.clip(from_premult(px), 0, 1) * 255.0 + 0.5).astype(np.uint8)
    cv2.imwrite(path, cv2.cvtColor(out, cv2.COLOR_RGBA2BGRA))


def expand(fx_id, target, dry_run=False):
    d = os.path.join(ROOT, fx_id)
    files = sorted(glob.glob(os.path.join(d, fx_id + "_[0-9][0-9].png")), key=frame_no)
    if len(files) < 2:
        print("跳过 %s：关键帧不足 (%d)" % (fx_id, len(files)))
        return False

    keys = [to_premult(load(f)) for f in files]
    nk = len(keys)
    out_frames = []
    for i in range(target):
        t = i / float(target - 1)
        pos = t * (nk - 1)
        seg = min(int(pos), nk - 2)
        local = pos - seg
        if local <= 1e-6:
            out_frames.append(keys[seg])
        else:
            # smoothstep：关键帧附近停留、过渡段快速通过，减少长时间双重曝光
            out_frames.append(blend(keys[seg], keys[seg + 1], local * local * (3.0 - 2.0 * local)))

    if dry_run:
        print("%s: %d 关键帧 → %d 帧（dry-run）" % (fx_id, nk, target))
        return True

    # 先写临时文件，避免覆盖过程中关键帧被改写
    tmp = os.path.join(d, "_tmp")
    os.makedirs(tmp, exist_ok=True)
    for i, px in enumerate(out_frames):
        save(os.path.join(tmp, "%s_%02d.png" % (fx_id, i)), px)
    for i in range(target):
        os.replace(os.path.join(tmp, "%s_%02d.png" % (fx_id, i)),
                   os.path.join(d, "%s_%02d.png" % (fx_id, i)))
    os.rmdir(tmp)
    # 清掉超出目标帧数的旧帧
    for f in glob.glob(os.path.join(d, fx_id + "_[0-9][0-9].png")):
        if frame_no(f) >= target:
            os.remove(f)
    print("%s: %d 关键帧 → %d 帧" % (fx_id, nk, target))
    return True


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--id")
    ap.add_argument("--frames", type=int)
    ap.add_argument("--all", action="store_true")
    ap.add_argument("--dry-run", action="store_true")
    a = ap.parse_args()
    if a.all:
        for fx_id, n in TARGET.items():
            expand(fx_id, n, a.dry_run)
    elif a.id and a.frames:
        expand(a.id, a.frames, a.dry_run)
    else:
        ap.print_help()
        sys.exit(1)


if __name__ == "__main__":
    main()
