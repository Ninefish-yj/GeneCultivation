#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""汇总各片 metrics.jsonl，输出类→条数→平均差→未移植条目 的 Markdown 表。

用法：python3 tools/pxfx_summary.py --metas <upstream_metas.json> [--work <port_work>] [--ours /tmp/ours.json]
"""
import argparse
import glob
import json
import os

BASE = "/home/user/Doubao/chats/38440491378911746"


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--metas", required=True)
    ap.add_argument("--work", default=os.path.join(BASE, "port_work"))
    ap.add_argument("--ours", default="")
    args = ap.parse_args()

    up = {v["id"]: v for v in json.load(open(args.metas)).values() if "error" not in v}
    met = {}
    for path in sorted(glob.glob(os.path.join(args.work, "*/metrics.jsonl"))):
        for line in open(path, encoding="utf-8"):
            line = line.strip()
            if not line:
                continue
            try:
                d = json.loads(line)
            except Exception:
                continue
            if d.get("id"):
                met[d["id"]] = d

    ours = set()
    if args.ours and os.path.exists(args.ours):
        ours = {o["id"] for o in json.load(open(args.ours))}

    per, total = {}, {}
    for u in up.values():
        total[u["cls"]] = total.get(u["cls"], 0) + 1
        if u["id"] in met or u["id"] in ours:
            per[u["cls"]] = per.get(u["cls"], 0) + 1

    print("| 类 | 条数 | 已验收 | 平均差区间 | 未移植 / 存疑 |")
    print("|---|---|---|---|---|")
    for c in sorted(total):
        ids = [u["id"] for u in up.values() if u["cls"] == c]
        vals = [met[i]["mean_abs_diff"] for i in ids if i in met and isinstance(met[i].get("mean_abs_diff"), (int, float))]
        have = sum(1 for i in ids if i in met or i in ours)
        missing = [i for i in ids if i not in met and i not in ours]
        flagged = [i for i in ids if i in met and isinstance(met[i].get("mean_abs_diff"), (int, float)) and met[i]["mean_abs_diff"] > 10]
        rng = ("%.2f ~ %.2f" % (min(vals), max(vals))) if vals else "—"
        note = []
        if missing:
            note.append("未移植 " + ", ".join(missing))
        if flagged:
            note.append("超阈值 " + ", ".join("%s(%.1f)" % (i, met[i]["mean_abs_diff"]) for i in flagged))
        print("| %s | %d | %d | %s | %s |" % (c, total[c], have, rng, "；".join(note) if note else "—"))

    allv = [v["mean_abs_diff"] for v in met.values() if isinstance(v.get("mean_abs_diff"), (int, float))]
    print("\n合计：上游 %d 条，已验收 %d 条，整体均值 %.2f，最差 %.2f" % (
        len(up), len(met), sum(allv) / len(allv) if allv else 0, max(allv) if allv else 0))
    print("未移植总数：%d" % len([1 for i in up if i not in met and i not in ours]))


if __name__ == "__main__":
    main()
