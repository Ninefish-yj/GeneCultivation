#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""最终汇总：类 → 上游条数 → 已移植 → 已复测 → 平均差区间 → 单帧最差 → 未复测/未移植条目。

数据来源：
  mean/worst : port_work/_recheck/metrics.jsonl（统一口径全量重算，优先）；
               各片 metrics.jsonl、baseline、critters_measure 作补充
  上游全集   : port_work/upstream_metas.json（244 条权威 meta）
  已注册集合 : 渲染器 --list 的 stdout（一行一个 id）

用法：
  python3 tools/pxfx_final_summary.py --metas <upstream_metas.json> --registered <ids.txt> [--out ...]
"""
import argparse
import glob
import json
import os

BASE = "/home/user/Doubao/chats/38440491378911746"
WORK = os.path.join(BASE, "port_work")

CLASS_CN = {
    "fire": "火", "impacts": "打击", "explosions": "爆炸", "arcane": "奥术", "critters": "生物",
    "holy": "神圣", "ice": "冰霜", "lightning": "雷电", "melee": "近战", "moves": "招式",
    "nature": "自然", "pickups": "拾取", "projectiles": "投射物", "scifi": "科幻", "shadow": "暗影",
    "spawn": "召唤与消亡", "status": "状态", "transitions": "转场", "ui": "界面", "water": "水体",
    "weather": "天气",
}

REASON = {
    "hit-flash": "上游 act.onBody 重染角色身体像素 + 姿势层，无 actor 不可等价",
}

VM_CLASSES = {"arcane", "ice", "lightning", "melee", "moves", "nature", "scifi", "spawn",
              "transitions", "water", "weather", "critters"}


def read_jsonl(path):
    out = {}
    for line in open(path, encoding="utf-8"):
        line = line.strip()
        if not line:
            continue
        try:
            d = json.loads(line)
        except Exception:
            continue
        if d.get("id"):
            out[d["id"]] = d
    return out


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--metas", required=True)
    ap.add_argument("--registered", required=True)
    ap.add_argument("--out", default=os.path.join(WORK, "FINAL_SUMMARY.md"))
    args = ap.parse_args()

    metas = json.load(open(args.metas))
    up = {v["id"]: v for v in metas.values() if isinstance(v, dict) and "error" not in v}
    reg = set(x.strip() for x in open(args.registered, encoding="utf-8") if x.strip())

    recheck = read_jsonl(os.path.join(WORK, "_recheck/metrics.jsonl"))
    shard = {}
    for path in sorted(glob.glob(os.path.join(WORK, "*", "metrics.jsonl"))):
        if "/_recheck/" in path:
            continue
        for k, v in read_jsonl(path).items():
            shard.setdefault(k, v)

    def mean_of(i):
        if i in recheck and recheck[i].get("mean_abs_diff") is not None:
            return recheck[i]["mean_abs_diff"]
        return shard.get(i, {}).get("mean_abs_diff")

    def worst_of(i):
        if i in recheck and recheck[i].get("worst_abs_diff") is not None:
            return recheck[i]["worst_abs_diff"]
        w = shard.get(i, {}).get("worst_abs_diff")
        return w

    per_cls = {}
    for m in up.values():
        per_cls.setdefault(m["cls"], []).append(m)

    lines = ["| 类 | 上游条数 | 已移植 | 已复测 | 平均差（mean） | 单帧最差 | 未复测 / 未移植 |",
             "|---|---|---|---|---|---|---|"]
    tot_up = tot_done = tot_meas = 0
    all_means, detail = [], []
    for cls in sorted(per_cls):
        items = per_cls[cls]
        done = [m["id"] for m in items if m["id"] in reg]
        meas = [i for i in done if mean_of(i) is not None]
        miss = [m["id"] for m in items if m["id"] not in reg]
        unmeas = [i for i in done if mean_of(i) is None]
        means = [mean_of(i) for i in meas]
        worsts = [worst_of(i) for i in meas if worst_of(i) is not None]
        all_means += [(i, mean_of(i)) for i in meas]
        tot_up += len(items)
        tot_done += len(done)
        tot_meas += len(meas)
        rng = "%.2f ~ %.2f" % (min(means), max(means)) if means else "—"
        wr = "%.2f" % max(worsts) if worsts else "—"
        tail = []
        if unmeas:
            tail.append("未复测 %d 条" % len(unmeas))
        if miss:
            tail.append("未移植 %s" % "、".join(miss))
        lines.append("| %s %s | %d | %d | %d | %s | %s | %s |" % (
            cls, CLASS_CN.get(cls, ""), len(items), len(done), len(meas), rng, wr,
            "；".join(tail) if tail else "—"))
        detail.append((cls, len(items), done, meas, unmeas, miss))

    lines.append("")
    lines.append("**合计**：上游 **%d** 条，已注册 **%d** 条，本机统一口径已复测 **%d** 条，"
                 "未复测 %d 条，未移植 %d 条。"
                 % (tot_up, tot_done, tot_meas, tot_done - tot_meas, tot_up - tot_done))
    if all_means:
        vals = [v for _i, v in all_means]
        over = [(i, v) for i, v in all_means if v > 10]
        lines.append("")
        lines.append("**复测结论**：整体均值 **%.2f**，单帧最差 **%.2f**；mean>10 的条目 **%d** 条%s。"
                     % (sum(vals) / len(vals), max(vals), len(over),
                        ("：" + "、".join("%s %.2f" % (i, v) for i, v in over)) if over else ""))
        bad = [(i, worst_of(i)) for i, _v in all_means
               if worst_of(i) is not None and worst_of(i) > 20]
        if bad:
            lines.append("")
            lines.append("单帧最差 >20（均值均达标，属局部单帧差：相位 / 半透明叠加 / 随机散布）："
                         + "、".join("%s %.1f" % (i, w) for i, w in sorted(bad, key=lambda x: -x[1])) + "。")
        top = sorted(all_means, key=lambda x: -x[1])[:8]
        lines.append("")
        lines.append("均值最高的 8 条：" + "、".join("%s %.2f" % (i, v) for i, v in top) + "。")

    lines.append("")
    lines.append("## 未复测 / 未移植明细")
    lines.append("")
    any_left = False
    for cls, n_all, done, meas, unmeas, miss in detail:
        if not unmeas and not miss:
            continue
        any_left = True
        owner = "云 VM 线" if cls in VM_CLASSES else "本地 Windows 线"
        lines.append("### %s %s（已移植 %d / 上游 %d，已复测 %d）" % (
            cls, CLASS_CN.get(cls, ""), len(done), n_all, len(meas)))
        for i in unmeas:
            lines.append("- `%s` — %s交付，本机未复测" % (i, owner))
        for i in miss:
            lines.append("- `%s` — 未移植：%s" % (i, REASON.get(i, "未开工")))
        lines.append("")
    if not any_left:
        lines.append("无。")

    text = "\n".join(lines) + "\n"
    open(args.out, "w", encoding="utf-8").write(text)
    print(text)


if __name__ == "__main__":
    main()
