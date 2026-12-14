"""19 条火系技巧特效的正式自检：非空/夹空/偏蓝/密度 + 全量两两灰度布局去重。

帧目录约定：
- 四条样板：out/_samples/<id>
- A 批（范围/场域）：out/_render3/a_zone/<id>
- B 批（斩击/穿刺）：out/_render3/b_edge/<id>
- C 批（自身/位移/天降）：out/_render3/c_self/<id>
产物：out/check19.json（build_all19.py 直接吃它）
"""
import glob
import json
import os
import sys

from PIL import Image

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
GW, GH = 40, 26

SAMPLE = ["yinran", "yanghuo", "fengren", "xinhuo"]
BATCH = {
    "zhuohuan": "a_zone", "liaoyuan": "a_zone", "huozhao": "a_zone", "fenfeng": "a_zone",
    "liaoren": "b_edge", "ronggu": "b_edge", "hengsao": "b_edge",
    "furan": "c_self", "yujin": "c_self", "niepan": "c_self", "fentian": "c_self",
    "tuihuo": "c_self", "huibu": "c_self", "yuwen": "c_self", "liushi": "c_self",
}


def roster_order():
    doc = json.load(open(os.path.join(REPO, "verification", "ability", "tech_roster.json")))
    out = []
    for law in doc["laws"]:
        for t in law["techniques"]:
            out.append({
                "id": t["id"].replace("tq_", ""),
                "techId": t["id"],
                "name": t["name"],
                "nameEn": t.get("nameEn", ""),
                "law": law["name"],
                "kind": t["kind"],
                "role": t.get("role", ""),
                "tier": t.get("tier", 1),
                "phenomenon": t.get("phenomenon", ""),
                "pattern": t["effect"]["pattern"],
            })
    return out


def frame_dir(sid):
    """帧目录：主控用仓库渲染器统一重渲的 out/final/<id> 优先，其余回落到各批次产物。"""
    fin = os.path.join(REPO, "out", "final", sid)
    if glob.glob(os.path.join(fin, "f*.ppm")):
        return fin
    if sid in SAMPLE:
        return os.path.join(REPO, "out", "_samples", sid)
    base = os.path.join(REPO, "out", "_render3", BATCH[sid])
    for cand in (os.path.join(base, sid), os.path.join(base, "px-tech-" + sid)):
        if glob.glob(os.path.join(cand, "f*.ppm")):
            return cand
    return os.path.join(base, sid)


def stats(ims):
    n = len(ims)
    counts, blue = [], 0
    for im in ims:
        w, h = im.size
        lit = 0
        for (r, g, b) in im.getdata():
            if r + g + b > 24:
                lit += 1
                if b > r + 8:
                    blue += 1
        counts.append(lit)
    nonempty = [i for i, c in enumerate(counts) if c > 0]
    first = nonempty[0] if nonempty else -1
    last = nonempty[-1] if nonempty else -1
    gaps = [i for i in range(first, last + 1) if counts[i] == 0] if nonempty else []
    active = sorted(counts[i] for i in range(first, last + 1) if counts[i] > 0)
    med = active[len(active) // 2] if active else 0
    return {
        "frames": n, "w": ims[0].size[0], "h": ims[0].size[1],
        "first_nonempty": first, "last_nonempty": last,
        "interior_gaps": gaps, "trailing_empty": n - 1 - last, "blue_px": blue,
        "px_min": active[0] if active else 0, "px_med": med,
        "px_max": active[-1] if active else 0,
        "dens_med": round(med / float(ims[0].size[0] * ims[0].size[1]), 4),
    }


SEED_FRAC = 0.02  # 包围盒小于画布 2% 的帧只含一个点火点，没有布局信息，不参与布局比对


def _norm(d):
    mx = max(d) or 1
    return [v / float(mx) for v in d]


def layouts(ims):
    """包围盒归一布局：裁掉空白 → 拉伸到 40x26 → 按峰值归一。"""
    out = []
    for im in ims:
        g = im.convert("L")
        w, h = g.size
        px = g.load()
        xs, ys = [], []
        for y in range(h):
            for x in range(w):
                if px[x, y] > 12:
                    xs.append(x)
                    ys.append(y)
        if not xs:
            out.append(None)
            continue
        bw, bh = max(xs) - min(xs) + 1, max(ys) - min(ys) + 1
        if bw * bh < SEED_FRAC * w * h:
            out.append(None)  # 点火点帧：几何上等价于所有特效的首帧，不具区分度
            continue
        crop = g.crop((min(xs), min(ys), max(xs) + 1, max(ys) + 1)).resize((GW, GH), Image.Resampling.BILINEAR)
        out.append(_norm(list(crop.getdata())))
    return out


def layouts_canvas(ims):
    """整画布布局：不裁切，直接压到 40x26，反映"东西在画布上占哪一块"。"""
    return [_norm(list(im.convert("L").resize((GW, GH), Image.Resampling.BOX).getdata())) for im in ims]


def corr(a, b):
    n = len(a)
    ma, mb = sum(a) / n, sum(b) / n
    sa = sum((v - ma) ** 2 for v in a) ** 0.5
    sb = sum((v - mb) ** 2 for v in b) ** 0.5
    if sa < 1e-6 or sb < 1e-6:
        return 0.0
    return sum((a[i] - ma) * (b[i] - mb) for i in range(n)) / (sa * sb)


def pair(la, lb):
    ia = [i for i, v in enumerate(la) if v]
    ib = [i for i, v in enumerate(lb) if v]
    if not ia or not ib:
        return None
    cs = []
    for k in range(13):
        af = k / 12.0
        a = la[ia[min(len(ia) - 1, int(af * (len(ia) - 1)))]]
        b = lb[ib[min(len(ib) - 1, int(af * (len(ib) - 1)))]]
        cs.append(corr(a, b))
    return {"mean": sum(cs) / len(cs), "max": max(cs)}


def similarity(la, lb, ca, cb):
    """一对特效的相似度：包围盒归一布局与整画布布局各算时间平均与瞬时最高，取较大的时间平均作为判据值。

    单帧瞬时相似不计入判据：点火点、单块碎屑这类两帧撞脸不构成"两条特效长得一样"，
    判据要的是整段片子的布局重合度，因此看时间平均，瞬时最高只作参考列。
    """
    pb, pc = pair(la, lb), pair(ca, cb)
    vals = [p["mean"] for p in (pb, pc) if p]
    if not vals:
        return None
    return {
        "score": round(max(vals), 3),
        "bbox_mean": round(pb["mean"], 3) if pb else None,
        "canvas_mean": round(pc["mean"], 3) if pc else None,
        "bbox_max": round(pb["max"], 3) if pb else None,
        "canvas_max": round(pc["max"], 3) if pc else None,
    }


def main():
    items = roster_order()
    res, lays, canv, missing = {}, {}, {}, []
    for it in items:
        sid = it["id"]
        fs = sorted(glob.glob(os.path.join(frame_dir(sid), "f*.ppm")))
        if not fs:
            missing.append(sid)
            continue
        ims = [Image.open(f).convert("RGB") for f in fs]
        res[sid] = stats(ims)
        lays[sid] = layouts(ims)
        canv[sid] = layouts_canvas(ims)
        s = res[sid]
        print("%-10s %3dx%-3d frames=%-3d gaps=%d trail=%d blue=%-4d px=%d/%d/%d dens=%.4f"
              % (sid, s["w"], s["h"], s["frames"], len(s["interior_gaps"]), s["trailing_empty"],
                 s["blue_px"], s["px_min"], s["px_med"], s["px_max"], s["dens_med"]))

    ids = [i for i in res]
    pairs = {}
    worst = []
    for i in range(len(ids)):
        for j in range(i + 1, len(ids)):
            r = similarity(lays[ids[i]], lays[ids[j]], canv[ids[i]], canv[ids[j]])
            if r is None:
                continue
            pairs["%s|%s" % (ids[i], ids[j])] = r
            worst.append((r["score"], ids[i], ids[j], r))
    worst.sort(reverse=True)
    print("\n-- 相似度最高的 10 组（时间平均布局相关，判据值） --")
    for c, a, b, r in worst[:10]:
        print("  %-10s %-10s score=%.3f  bbox %.3f/%.3f  canvas %.3f/%.3f"
              % (a, b, c, r["bbox_mean"], r["bbox_max"], r["canvas_mean"], r["canvas_max"]))

    json.dump({"items": items, "stats": res, "dedup": pairs,
               "missing": missing, "worst": [[c, a, b] for c, a, b, _ in worst[:10]]},
              open(os.path.join(REPO, "out", "check19.json"), "w"), ensure_ascii=False, indent=1)

    bad = []
    for sid in missing:
        bad.append("缺帧 " + sid)
    for sid, s in res.items():
        if s["blue_px"]:
            bad.append("%s 偏蓝 %d" % (sid, s["blue_px"]))
        if s["first_nonempty"] > 0:
            bad.append("%s 首帧空(first=%d)" % (sid, s["first_nonempty"]))
        if s["interior_gaps"]:
            bad.append("%s 夹空 %s" % (sid, s["interior_gaps"]))
        if s["trailing_empty"] > max(2, s["frames"] // 8):
            bad.append("%s 尾空 %d" % (sid, s["trailing_empty"]))
    for c, a, b, _ in worst:
        if c > 0.80:
            bad.append("近同形 %s|%s %.3f" % (a, b, c))
    print("\nSELFCHECK:", "PASS" if not bad else "FAIL -> " + "; ".join(bad))
    return 0 if not bad else 1


if __name__ == "__main__":
    sys.exit(main())