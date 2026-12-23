#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""35 条旧图元依赖技巧（本轮恢复回名册）总览拼板：2 列，每格为该条 stickfx 关键帧板（8×2）缩到 760 宽。"""
import json
import os
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
OUT = os.path.join(HERE, "overview", "35旧图元条_总览.png")
TQ = [
    "tq_chimang_xianfan",
    "tq_chimang_zhalie",
    "tq_chimang_zhinian",
    "tq_chuyan_kuaishi",
    "tq_huoshe_chanban",
    "tq_huoshe_cuanyao",
    "tq_huoshe_youwen",
    "tq_longlin_chanbi",
    "tq_longlin_linchong",
    "tq_longlin_linpu",
    "tq_longlin_shuangke",
    "tq_longnu_dilie",
    "tq_longnu_fengfeng",
    "tq_longnu_guanjuan",
    "tq_longnu_weisao",
    "tq_longxi_chuxi",
    "tq_longxi_linwen",
    "tq_longxi_rezhang",
    "tq_longxi_xixi",
    "tq_longyin_huanyin",
    "tq_longyin_linhu",
    "tq_longyin_zhenxiong",
    "tq_longyin_zhenzu",
    "tq_mangtun_fulong",
    "tq_mangtun_kunsuo",
    "tq_mangtun_zhangkou",
    "tq_rongdi_tanzhuo",
    "tq_tanbao_cai",
    "tq_yanchi_chilve",
    "tq_yanghuo",
    "tq_yanlongjiang_suoqiong",
    "tq_yanmang_juanshen",
    "tq_yanmang_puzhuang",
    "tq_yanmang_yazheng",
    "tq_yuhuo_yaqi",
]


def font(size):
    for p in ("/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc",
              "/usr/share/fonts/truetype/wqy/wqy-zenhei.ttc"):
        if os.path.exists(p):
            return ImageFont.truetype(p, size)
    return ImageFont.load_default()


def main():
    roster = json.load(open(os.path.join(REPO, "verification", "ability", "tech_roster.json"), encoding="utf-8"))
    names = {}
    for law in roster["laws"]:
        for t in law["techniques"]:
            names[t["id"]] = t["name"]
    for grp in roster["extra"]:
        for t in grp["techniques"]:
            names[t["id"]] = t["name"]
    f = font(20)
    tw = 760
    cells = []
    for tq in TQ:
        s = tq[3:]
        p = os.path.join(HERE, "fx", s, "px-tech-%s_board.png" % s)
        im = Image.open(p).convert("RGB")
        nh = max(1, int(round(im.size[1] * tw / float(im.size[0]))))
        im = im.resize((tw, nh), Image.LANCZOS)
        cell = Image.new("RGB", (tw, im.size[1] + 28), (18, 16, 24))
        ImageDraw.Draw(cell).text((8, 2), "%s · %s · px-tech-%s" % (tq, names.get(tq, "?"), s), fill=(236, 226, 210), font=f)
        cell.paste(im, (0, 28))
        cells.append(cell)
    cols = 2
    rows = (len(cells) + cols - 1) // cols
    ch = max(c.size[1] for c in cells) + 8
    sheet = Image.new("RGB", (tw * cols + 8, ch * rows + 8), (12, 10, 16))
    for i, c in enumerate(cells):
        sheet.paste(c, (4 + (i % cols) * tw, 4 + (i // cols) * ch))
    sheet.save(OUT)
    print(OUT, sheet.size)


if __name__ == "__main__":
    main()