#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""用统一口径重算所有已出帧特效的逐帧平均差（修正预乘/底色口径后的权威数字）。

用法：
  python3 tools/pxfx_recheck.py --metas <upstream_metas.json> [--frames <dir>] [--only id1,id2]

- 帧目录默认 port_work/_frames/<id>（总装统一重渲）；找不到时回落到各片 port_work/<shard>/out/<id>。
- 上游帧在各片 out 同级的 up/ 或 upstream/ 下递归找 <id>.json。
- 底色取上游 meta 的 bg；sky 用 dark 平涂（与 weather 片口径一致）。
- 输出 port_work/_recheck/metrics.jsonl 与终端汇总。
"""
import argparse
import glob
import json
import os
import sys

BASE = "/home/user/Doubao/chats/38440491378911746"
sys.path.insert(0, os.path.join(BASE, "mod_source/GeneCultivation-git/tools"))
import numpy as np  # noqa: E402
import pxfx_verify as V  # noqa: E402

BG_FIX = {"sky": "dark"}


def find_frames(fx_id, frames_root):
    p = os.path.join(frames_root, fx_id)
    if os.path.isdir(p) and any(n.endswith(".ppm") for n in os.listdir(p)):
        return p
    for p in glob.glob(os.path.join(BASE, "port_work", "*", "out", fx_id)):
        if os.path.isdir(p) and any(n.endswith(".ppm") for n in os.listdir(p)):
            return p
    return None


def find_up(fx_id, frames_dir):
    short = fx_id.split("/")[-1]
    shard = os.path.dirname(os.path.dirname(frames_dir))
    for root in (os.path.join(shard, "up"), os.path.join(shard, "upstream")):
        if not os.path.isdir(root):
            continue
        for dirpath, _d, files in os.walk(root):
            if short + ".json" in files:
                return dirpath
    return None


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--metas", required=True)
    ap.add_argument("--frames", default=os.path.join(BASE, "port_work/_frames"))
    ap.add_argument("--out", default=os.path.join(BASE, "port_work/_recheck/metrics.jsonl"))
    ap.add_argument("--only", default="")
    args = ap.parse_args()

    up = {v["id"]: v for v in json.load(open(args.metas)).values() if "error" not in v}
    only = set(x.strip() for x in args.only.split(",") if x.strip())
    os.makedirs(os.path.dirname(args.out), exist_ok=True)
    rows, skipped = [], []
    for fx_id, meta in sorted(up.items()):
        if only and meta["id"] not in only:
            continue
        frames = find_frames(meta["id"], args.frames)
        if not frames:
            skipped.append(meta["id"])
            continue
        updir = find_up(fx_id, frames)
        if not updir:
            skipped.append(meta["id"])
            continue
        bg = BG_FIX.get(meta["bg"], meta["bg"])
        ups, uw, uh = V.load_upstream(updir, fx_id)
        ours = V.load_ours(frames)
        if (ours[0].shape[1], ours[0].shape[0]) != (uw, uh):
            skipped.append(meta["id"])
            continue
        bgv = V.parse_bg(bg)
        up_c = [V.compose_over(f, bgv) for f in ups]
        n = min(len(up_c), len(ours))
        best = None
        for shift in (-2, -1, 0, 1, 2):
            pairs = [(ours[i], up_c[i + shift]) for i in range(n) if 0 <= i + shift < len(up_c)]
            if not pairs:
                continue
            d = float(np.mean([np.abs(a - b).mean() for a, b in pairs]))
            if best is None or d < best[0]:
                best = (d, shift)
        if not best:
            skipped.append(meta["id"])
            continue
        rows.append({"id": meta["id"], "cls": meta["cls"], "bg": bg,
                     "mean_abs_diff": round(best[0], 3), "shift": best[1]})
    with open(args.out, "w", encoding="utf-8") as fh:
        for r in rows:
            fh.write(json.dumps(r, ensure_ascii=False) + "\n")

    vals = [r["mean_abs_diff"] for r in rows]
    over = [r for r in rows if r["mean_abs_diff"] > 10]
    print("重算 %d 条，跳过 %d 条（无帧/无上游/尺寸不符）" % (len(rows), len(skipped)))
    if vals:
        print("整体 mean %.2f，最差 %.2f" % (sum(vals) / len(vals), max(vals)))
    for r in sorted(over, key=lambda x: -x["mean_abs_diff"]):
        print("  超阈值 %-20s %.2f (%s)" % (r["id"], r["mean_abs_diff"], r["bg"]))
    if skipped:
        print("跳过：", ", ".join(sorted(skipped)[:20]), "..." if len(skipped) > 20 else "")


if __name__ == "__main__":
    main()
