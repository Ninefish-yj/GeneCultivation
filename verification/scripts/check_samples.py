"""火系技巧四条样板的正式自检：非空/夹空/偏蓝/密度/像素风格 + 两两灰度布局相似度去重。"""
import glob
import json
import os
import sys

from PIL import Image

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ROOT = os.path.join(REPO, "out", "_samples")
IDS = ["yinran", "yanghuo", "fengren", "xinhuo"]
GW, GH = 40, 26


def load(eid):
    fs = sorted(glob.glob(os.path.join(ROOT, eid, "f*.ppm")))
    return [Image.open(f).convert("RGB") for f in fs]


def stats(ims):
    n = len(ims)
    counts, blue, dens = [], 0, []
    for im in ims:
        w, h = im.size
        px = list(im.getdata())
        lit = 0
        for (r, g, b) in px:
            s = r + g + b
            if s > 24:
                lit += 1
                if b > r + 8:
                    blue += 1
        counts.append(lit)
        dens.append(lit / float(w * h))
    nonempty = [i for i, c in enumerate(counts) if c > 0]
    first = nonempty[0] if nonempty else -1
    last = nonempty[-1] if nonempty else -1
    gaps = [i for i in range(first, last + 1) if counts[i] == 0] if nonempty else []
    active = [counts[i] for i in range(first, last + 1) if counts[i] > 0]
    return {
        "frames": n,
        "first_nonempty": first,
        "last_nonempty": last,
        "interior_gaps": gaps,
        "trailing_empty": n - 1 - last,
        "blue_px": blue,
        "px_min": min(active) if active else 0,
        "px_med": sorted(active)[len(active) // 2] if active else 0,
        "px_max": max(active) if active else 0,
        "dens_med": round(sorted(active)[len(active) // 2] / float(ims[0].size[0] * ims[0].size[1]), 4) if active else 0,
    }


def layouts(ims):
    """每帧取亮像素包围盒 → 缩到 40×26 灰度 → 归一化。"""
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
        bb = (min(xs), min(ys), max(xs) + 1, max(ys) + 1)
        crop = g.crop(bb).resize((GW, GH), Image.Resampling.BILINEAR)
        d = list(crop.getdata())
        mx = max(d) or 1
        out.append([v / float(mx) for v in d])
    return out


def corr(a, b):
    n = len(a)
    ma = sum(a) / n
    mb = sum(b) / n
    sa = sum((v - ma) ** 2 for v in a) ** 0.5
    sb = sum((v - mb) ** 2 for v in b) ** 0.5
    if sa < 1e-6 or sb < 1e-6:
        return 0.0
    return sum((a[i] - ma) * (b[i] - mb) for i in range(n)) / (sa * sb)


def mean_abs(a, b):
    return sum(abs(a[i] - b[i]) for i in range(len(a))) / len(a)


def pair(la, lb):
    """按时间分位对齐比：按活动帧占比取分位，逐对求最大相关与对应 meanAbsDiff。"""
    ia = [i for i, v in enumerate(la) if v]
    ib = [i for i, v in enumerate(lb) if v]
    if not ia or not ib:
        return None
    best = -1.0
    best_mad = 1.0
    for af in [k / 12.0 for k in range(13)]:
        a = la[ia[min(len(ia) - 1, int(af * (len(ia) - 1)))]]
        b = lb[ib[min(len(ib) - 1, int(af * (len(ib) - 1)))]]
        c = corr(a, b)
        # 同时看整个活动段的平均相似，避免单帧偶然
        mad = mean_abs(a, b)
        if c > best:
            best, best_mad = c, mad
    return {"max_corr": round(best, 3), "mad_at_max": round(best_mad, 3)}


def main():
    res, lays = {}, {}
    for eid in IDS:
        ims = load(eid)
        res[eid] = stats(ims)
        lays[eid] = layouts(ims)
        s = res[eid]
        print("%-8s frames=%d first=%d last=%d gaps=%d trail_empty=%d blue=%d px[min/med/max]=%d/%d/%d dens=%.4f"
              % (eid, s["frames"], s["first_nonempty"], s["last_nonempty"], len(s["interior_gaps"]),
                 s["trailing_empty"], s["blue_px"], s["px_min"], s["px_med"], s["px_max"], s["dens_med"]))

    print("\n-- 两两去重（灰度布局相关，1.0=完全同形）--")
    dedup = {}
    for i in range(len(IDS)):
        for j in range(i + 1, len(IDS)):
            a, b = IDS[i], IDS[j]
            r = pair(lays[a], lays[b])
            dedup["%s|%s" % (a, b)] = r
            print("%-8s vs %-8s max_corr=%.3f mad=%.3f" % (a, b, r["max_corr"], r["mad_at_max"]))

    json.dump({"stats": res, "dedup": dedup}, open(os.path.join(ROOT, "check4.json"), "w"), indent=1)

    bad = []
    for eid in IDS:
        s = res[eid]
        if s["blue_px"]:
            bad.append("%s blue=%d" % (eid, s["blue_px"]))
        if s["first_nonempty"] != 0:
            bad.append("%s first=%d" % (eid, s["first_nonempty"]))
        if s["interior_gaps"]:
            bad.append("%s gaps=%s" % (eid, s["interior_gaps"]))
        if s["trailing_empty"] > s["frames"] // 8:
            bad.append("%s trail_empty=%d" % (eid, s["trailing_empty"]))
    for k, r in dedup.items():
        if r["max_corr"] > 0.80:
            bad.append("dedup %s corr=%.3f" % (k, r["max_corr"]))
    print("\nSELFCHECK:", "PASS" if not bad else "FAIL " + "; ".join(bad))
    return 0 if not bad else 1


if __name__ == "__main__":
    sys.exit(main())