#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""九律重做 · 总览拼图生成器。

输入（都已由 make_board.py 生成）：
    verification/stickfx/domains/<id>/px-tech-<id>_board.png   （9 个领域骨架）
    verification/stickfx/fx/<id>/px-tech-<id>_board.png        （56 个技巧）

输出（verification/stickfx/overview/）：
    九律总览.png       3×3 九域拼图（每格=该律领域 8×2 关键帧拼图 + 律名）
    56技巧总览.png     九律 47 个技巧拼图缩略总表（7 列）
    <律名>_律.png      每律一张整律拼图（领域 + 该律全部技巧，各带小标题）
"""
import os
import sys
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
DOM = os.path.join(HERE, "domains")
FX = os.path.join(HERE, "fx")
OUT = os.path.join(HERE, "overview")

LAWS = [
    ("引火", "liuwen", ["furan", "liaoren", "liushi", "tuihuo", "yinran", "yuwen", "huozhong", "wenyang"]),
    ("薪火", "xuxin", ["yanghuo", "tianxin", "shouxin", "yaxin", "zhuohuan", "chouxin"]),   # 阳火已回名册，按 roster 次序置首
    ("焚风", "jiaofeng", ["fenfeng", "fengren", "fengyin", "fengkou", "huibu", "fenglie", "nifeng"]),
    ("熔骨", "rongku", ["ronggu", "cuigu", "hengsao", "tieshui", "xiaogu"]),
    ("燎原", "yuanhuo", ["liaoyuan", "bohuo", "yanshao", "shaohuang", "yehuo"]),
    ("心火", "xinlu", ["xinhuo", "xinyan", "xuefei", "pingxin", "fennian"]),
    ("焚天", "tianfen", ["fentian", "huozhao", "rizhuo", "yunfen"]),
    ("余烬不熄", "buxi", ["yujin", "maihui", "bohui", "shijin"]),
    ("涅槃", "guiwei", ["niepan", "huisheng", "fenshen"]),
]

BG = (14, 12, 18)
FG = (232, 224, 210)
DIM = (150, 140, 128)


def font(size):
    for p in ("/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc",
              "/usr/share/fonts/truetype/wqy/wqy-zenhei.ttc",
              "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"):
        if os.path.exists(p):
            try:
                return ImageFont.truetype(p, size)
            except Exception:
                pass
    return ImageFont.load_default()


def board_of(fx_id, is_domain):
    base = DOM if is_domain else FX
    p = os.path.join(base, fx_id, "px-tech-%s_board.png" % fx_id)
    if not os.path.exists(p) and fx_id == "niepan":
        p = os.path.join(HERE, "pilot", "niepan", "px-tech-niepan_board.png")
    return p


def fit(img, width):
    w, h = img.size
    nh = max(1, int(round(h * width / float(w))))
    return img.resize((width, nh), Image.LANCZOS)


def load_frames(fx_id, is_domain, picks=(0.18, 0.42, 0.60, 0.80)):
    """从落盘帧里取 4 张代表帧（无帧时回退到拼图裁切）。"""
    base = DOM if is_domain else FX
    fdir = os.path.join(base, fx_id, "frames")
    if not os.path.isdir(fdir):
        return None
    fs = sorted(f for f in os.listdir(fdir) if f.startswith("f") and f.endswith(".ppm"))
    if len(fs) < 8:
        return None
    out = []
    for u in picks:
        i = min(len(fs) - 1, max(0, int(u * (len(fs) - 1))))
        out.append(Image.open(os.path.join(fdir, fs[i])).convert("RGB"))
    return out


def make_law_sheet(name, dom, fxs, path):
    W = 1152
    strip = []
    f = font(26)
    fb = font(22)
    # 标题
    head = Image.new("RGB", (W, 44), (24, 20, 30))
    ImageDraw.Draw(head).text((12, 8), "%s  ·  领域 %s + 技巧 %d 条" % (name, dom, len(fxs)), fill=FG, font=f)
    strip.append(head)
    # 领域
    p = board_of(dom, True)
    im = fit(Image.open(p).convert("RGB"), W)
    strip.append(im)
    for fx in fxs:
        p = board_of(fx, False)
        if not os.path.exists(p):
            print("  missing", fx, file=sys.stderr)
            continue
        im = Image.open(p).convert("RGB")
        h = fit(im, W).size[1]
        lab = Image.new("RGB", (W, 26), (18, 16, 24))
        ImageDraw.Draw(lab).text((12, 2), "px-tech-%s" % fx, fill=DIM, font=fb)
        strip.append(lab)
        strip.append(fit(im, W))
    H = sum(i.size[1] for i in strip)
    sheet = Image.new("RGB", (W, H), BG)
    y = 0
    for i in strip:
        sheet.paste(i, (0, y))
        y += i.size[1]
    sheet.save(path)


def make_overview_domains(path):
    """3×3 九域拼图：每格取 4 张关键帧（0.18/0.42/0.60/0.80），下带律名。"""
    TW = 288
    TH = 190
    HEAD = 34
    COLS = 3
    cells = []
    f = font(22)
    for name, dom, fxs in LAWS:
        fr = load_frames(dom, True)
        if fr is None:
            im = Image.open(board_of(dom, True)).convert("RGB")
            im = im.resize((TW * 4, int(im.size[1] * TW * 4 / im.size[0])), Image.LANCZOS)
            fr = [im.crop((i * TW, 0, (i + 1) * TW, min(im.size[1], TH))) for i in range(4)]
        cell = Image.new("RGB", (TW * 4, HEAD + TH), BG)
        d = ImageDraw.Draw(cell)
        d.rectangle((0, 0, TW * 4, HEAD - 1), fill=(24, 20, 30))
        d.text((10, 4), "%s  ·  %s" % (name, dom), fill=FG, font=f)
        for i, im in enumerate(fr):
            if im.size != (TW, TH):
                im = im.resize((TW, TH), Image.NEAREST)
            cell.paste(im, (i * TW, HEAD))
        cells.append(cell)
    cw, ch = TW * 4, HEAD + TH
    sheet = Image.new("RGB", (cw * COLS, ch * 3), BG)
    for i, c in enumerate(cells):
        sheet.paste(c, ((i % COLS) * cw, (i // COLS) * ch))
    sheet.save(path)


def make_overview_techs(path):
    """56 技巧缩略总表：7 列，每格 384 宽（拼图等比缩到 384）。"""
    COLS = 7
    TW = 384
    f = font(16)
    keys = []
    for name, dom, fxs in LAWS:
        for fx in fxs:
            keys.append((name, fx))
    cells = []
    for name, fx in keys:
        p = board_of(fx, False)
        if not os.path.exists(p):
            print("  missing", fx, file=sys.stderr)
            continue
        im = fit(Image.open(p).convert("RGB"), TW)
        cell = Image.new("RGB", (TW, im.size[1] + 22), (18, 16, 24))
        ImageDraw.Draw(cell).text((6, 2), "%s · %s" % (name, fx), fill=FG, font=f)
        cell.paste(im, (0, 22))
        cells.append(cell)
    rows = (len(cells) + COLS - 1) // COLS
    rh = max(c.size[1] for c in cells)
    sheet = Image.new("RGB", (TW * COLS, rh * rows), BG)
    for i, c in enumerate(cells):
        sheet.paste(c, ((i % COLS) * TW, (i // COLS) * rh))
    sheet.save(path)
    return len(cells)


def main():
    os.makedirs(OUT, exist_ok=True)
    n = 0
    for name, dom, fxs in LAWS:
        make_law_sheet(name, dom, fxs, os.path.join(OUT, "%s_律.png" % name))
        n += len(fxs)
    make_overview_domains(os.path.join(OUT, "九律总览.png"))
    m = make_overview_techs(os.path.join(OUT, "56技巧总览.png"))
    print("overview ok laws=9 techs=%d/%d -> %s" % (m, n, OUT))


if __name__ == "__main__":
    main()