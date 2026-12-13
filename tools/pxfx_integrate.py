#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""总装审计（不改 tests、不改 PxEffect.cs）：把我方目录与其 meta 跟上游逐条对账。

用法：
  # 1) 先从共享仓库拿我方目录快照
  dotnet run --project tools/pxfx-render -c Release --no-build -- --dump > /tmp/ours.json
  # 2) 对账
  python3 tools/pxfx_integrate.py --ours /tmp/ours.json --metas <upstream_metas.json>

比对 W/H/Ox/Oy/时长/fps/bg，按类统计已移植/上游总数，列出未移植 id 与口径不一致项。
"""
import argparse
import json


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--ours", required=True, help="渲染器 --dump 的 JSON")
    ap.add_argument("--metas", required=True, help="上游 meta JSON（dump_metas.mjs 产出）")
    args = ap.parse_args()

    metas = json.load(open(args.metas))
    up = {v["id"]: v for v in metas.values() if "error" not in v}
    ours = {o["id"]: o for o in json.load(open(args.ours))}

    bad = []
    for i, o in sorted(ours.items()):
        u = up.get(i)
        if not u:
            bad.append((i, "上游无此 id（命名不符）"))
            continue
        diffs = []
        if (o["w"], o["h"]) != tuple(u["size"]):
            diffs.append("size %dx%d vs %dx%d" % (o["w"], o["h"], u["size"][0], u["size"][1]))
        if (o["ox"], o["oy"]) != tuple(u["origin"]):
            diffs.append("origin %d,%d vs %d,%d" % (o["ox"], o["oy"], u["origin"][0], u["origin"][1]))
        if abs(o["dur"] - u["duration"]) > 0.011:
            diffs.append("duration %.3f vs %.3f" % (o["dur"], u["duration"]))
        if o["fps"] != u["fps"]:
            diffs.append("fps %d vs %d" % (o["fps"], u["fps"]))
        if o["bg"] != u["bg"]:
            diffs.append("bg %s vs %s" % (o["bg"], u["bg"]))
        if diffs:
            bad.append((i, "; ".join(diffs)))

    per, total = {}, {}
    for u in up.values():
        total[u["cls"]] = total.get(u["cls"], 0) + 1
        if u["id"] in ours:
            per[u["cls"]] = per.get(u["cls"], 0) + 1
    print("已落地 %d / 上游 %d" % (len(ours), len(up)))
    for c in sorted(total):
        print("  %-12s %2d / %2d" % (c, per.get(c, 0), total[c]))
    if bad:
        print("\n口径不一致 %d 条：" % len(bad))
        for i, why in bad:
            print("  %-24s %s" % (i, why))
    else:
        print("\n口径全部一致。")
    missing = sorted(u["id"] for u in up.values() if u["id"] not in ours)
    if missing:
        print("\n未移植 %d 条：%s" % (len(missing), ", ".join(missing)))


if __name__ == "__main__":
    main()
