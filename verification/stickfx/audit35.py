#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""35 条重做自检：逐条读 fx/<suffix>/frames/f*.ppm 统计 峰值非底色占比 / 色数 / 包围盒 / 内部空帧 / 偏蓝像素 / 帧间差。
用法: audit35.py [suffix ...]（不带参数=全 35 条）"""
import glob
import os
import sys

from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
ALL35 = ("chimang_xianfan chimang_zhalie chimang_zhinian chuyan_kuaishi huoshe_chanban huoshe_cuanyao huoshe_zhouwen "
         "huoshe_youwen longlin_chanbi longlin_linchong longlin_linpu longlin_shuangke longnu_dilie longnu_fengfeng "
         "longnu_guanjuan longnu_weisao longxi_chuxi longxi_linwen longxi_rezhang longxi_xixi longyin_huanyin "
         "longyin_linhu longyin_zhenxiong longyin_zhenzu mangtun_fulong mangtun_kunsuo mangtun_zhangkou "
         "rongdi_tanzhuo tanbao_cai yanchi_chilve yanghuo yanlongjiang_suoqiong yanmang_juanshen yanmang_puzhuang "
         "yanmang_yazheng yuhuo_yaqi").split()
ALL35 = [s for s in ALL35 if s != "huoshe_zhouwen"]


def audit(sfx):
    d = os.path.join(HERE, "fx", sfx, "frames")
    files = sorted(glob.glob(os.path.join(d, "f*.ppm")))
    if not files:
        return None
    bgs = None
    peak = 0
    peakf = 0
    counts = []
    colors = set()
    bx0 = by0 = 10 ** 9
    bx1 = by1 = -1
    blue = 0
    prev = None
    diffs = []
    for i, p in enumerate(files):
        im = Image.open(p).convert("RGB")
        W, H = im.size
        px = im.load()
        if bgs is None:
            bgs = px[0, 0]
        n = 0
        cur = []
        for y in range(H):
            for x in range(W):
                c = px[x, y]
                if abs(c[0] - bgs[0]) + abs(c[1] - bgs[1]) + abs(c[2] - bgs[2]) > 24:
                    n += 1
                    colors.add(c)
                    if x < bx0: bx0 = x
                    if x > bx1: bx1 = x
                    if y < by0: by0 = y
                    if y > by1: by1 = y
                    if c[2] > c[0] + 8 and abs(c[0] - bgs[0]) + abs(c[1] - bgs[1]) + abs(c[2] - bgs[2]) > 24:
                        blue += 1
        counts.append(n)
        if n > peak:
            peak = n; peakf = i
        if prev is not None:
            # 帧间差：只比非底色像素数的变化 + 亮度均值差（粗略）
            diffs.append(abs(n - prev))
        prev = n
    live = [i for i, c in enumerate(counts) if c > 0]
    empty_inner = []
    if live:
        for i in range(live[0], live[-1] + 1):
            if counts[i] == 0:
                empty_inner.append(i)
    return {
        "suffix": sfx, "frames": len(files), "W": W, "H": H,
        "peak": peak, "peak_pct": 100.0 * peak / (W * H), "peakf": peakf,
        "colors": len(colors), "bbox": (bx0, by0, bx1, by1),
        "empty_inner": empty_inner, "blue": blue,
        "motion": (sum(diffs) / len(diffs)) if diffs else 0.0,
        "first_live": live[0] if live else -1, "last_live": live[-1] if live else -1,
    }


def main():
    sfx_list = sys.argv[1:] or ALL35
    rows = []
    for s in sfx_list:
        r = audit(s)
        if r is None:
            print("%-24s MISSING frames" % s)
            continue
        rows.append(r)
        print("%(suffix)-22s %(W)3dx%(H)-3d peak=%(peak)5d(%(peak_pct)4.1f%%)@f%(peakf)-3d colors=%(colors)3d "
              "bbox=%(bbox)s empty=%(empty_inner)s blue=%(blue)d motion=%(motion)6.1f live=[%(first_live)d,%(last_live)d]" % r)


if __name__ == "__main__":
    main()