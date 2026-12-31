#!/usr/bin/env python3
# -*- coding: utf-8 -*-
# ============================================================
# 水系十六律纹样图标程序化生成器（纯开发工具，不参与构建/打包）
#
# 成品：GameResources/ui/ability_icons/sprite_137.png … sprite_152.png
#   - 512×512 RGBA-8 透明底 PNG，非隔行；全图 RGB 恒为水系单色 #1B3E9B，
#     alpha 承载形状与抗锯齿；无渐变 / 无高光 / 无文字 / 无橙色。
#   - 纹样语言：波纹、涡纹、水滴、回环；十六枚构图彼此明显不同。
#
# 流程（可重复运行，确定性结果）：
#   1) 2× 超采样 1024×1024 灰度 mask 上用 PIL 矢量原语绘制各枚纹样
#   2) 按 alpha 包围盒裁切 → 等比缩进 512×512（四周 ≥ MARGIN px 透明边距，居中）
#   3) 整枚强制填回唯一平涂水色 #1B3E9B，只保留 alpha 作为形状与抗锯齿
#   4) 落盘 PNG；可选 --sheet 生成自适应行列预览板 verification/ability_icons_water_sheet.png
#
# 用法：
#   python3 tools/ability_icon_src/water_sigils.py            # 生成 16 枚 PNG 并打印自检数值
#   python3 tools/ability_icon_src/water_sigils.py --sheet   # 同时生成预览板
# ============================================================
import hashlib
import math
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ICON_DIR = os.path.join(ROOT, "GameResources", "ui", "ability_icons")
SHEET_PATH = os.path.join(ROOT, "verification", "ability_icons_water_sheet.png")

SIZE = 512          # 输出边长
SS = 2              # 超采样倍率
FILL = (27, 62, 155)  # #1B3E9B 水系单色
MARGIN = 28         # 四边透明边距（舒适区）
HARD_MARGIN = 8
COV_LO, COV_HI = 0.10, 0.30      # 覆盖率舒适区（alpha≥32）
COV_HARD_LO, COV_HARD_HI = 0.025, 0.45
SOLID_MIN = 40000   # 实心像素（alpha≥200）舒适下限
SOLID_HARD_MIN = 4000
AA_MIN = 3000       # 抗锯齿边缘像素（32≤alpha<200）下限

# (sprite id, 中文名, 英文名)
WATER_SIGILS = [
    ("sprite_137", "引露", "Dew Touch"),
    ("sprite_138", "汇流", "Gathering Flow"),
    ("sprite_139", "渗蚀", "Seeping Corrosion"),
    ("sprite_140", "潜针", "Drowning Needle"),
    ("sprite_141", "漫潮", "Spreading Tide"),
    ("sprite_142", "沉渊", "Abyssal Pressure"),
    ("sprite_143", "倾天", "Skyfall Deluge"),
    ("sprite_144", "回澜", "Returning Wave"),
    ("sprite_145", "归墟", "Return to the Deep"),
    ("sprite_146", "水主", "Water Lord"),
    ("sprite_147", "泉眼", "Spring Eye"),
    ("sprite_148", "细涧", "Thin Runnel"),
    ("sprite_149", "深潭", "Deep Pool"),
    ("sprite_150", "暗涌", "Undercurrent"),
    ("sprite_151", "江潮", "River Tide"),
    ("sprite_152", "沧海", "Boundless Sea"),
]


# ---------------------------------------------------------- 矢量原语（1024 mask）
def _new_mask():
    return Image.new("L", (SIZE * SS, SIZE * SS), 0)


def _draw_droplet(mask, cx, cy, r, tip_h=1.1, width=1.0):
    """泪珠：下方椭圆 bulb + 上方尖角。"""
    d = ImageDraw.Draw(mask)
    rx = r * 0.85 * width
    ry = r * 0.78
    bulb_cy = cy + r * 0.18
    d.ellipse([cx - rx, bulb_cy - ry, cx + rx, bulb_cy + ry], fill=255)
    tip_y = cy - r * tip_h
    shoulder_y = bulb_cy - ry * 0.55
    d.polygon([(cx, tip_y), (cx - rx * 0.92, shoulder_y), (cx + rx * 0.92, shoulder_y)], fill=255)


def _draw_stream(mask, pts, w, cap=True):
    """多点折线粗流（圆头圆接）。"""
    d = ImageDraw.Draw(mask)
    d.line(pts, fill=255, width=w, joint="curve")
    if cap:
        r = w / 2.0
        for p in (pts[0], pts[-1]):
            d.ellipse([p[0] - r, p[1] - r, p[0] + r, p[1] + r], fill=255)


def _draw_arc(mask, box, start, end, w):
    d = ImageDraw.Draw(mask)
    d.arc(box, start, end, fill=255, width=w)


def _draw_spiral(mask, cx, cy, r0, r1, turns, w, phase=0.0, n=120):
    pts = []
    for i in range(n):
        t = i / (n - 1)
        ang = phase + turns * 2.0 * math.pi * t
        rr = r0 + (r1 - r0) * t
        pts.append((cx + rr * math.cos(ang), cy + rr * math.sin(ang)))
    _draw_stream(mask, pts, w)


def _draw_blob(mask, cx, cy, rx, ry, jitter=0.18, seed=7):
    """不规则蚀泡：带抖动顶点的多边形。"""
    rng = np.random.default_rng(seed)
    n = 14
    pts = []
    for i in range(n):
        a = 2.0 * math.pi * i / n
        k = 1.0 + rng.uniform(-jitter, jitter)
        pts.append((cx + rx * k * math.cos(a), cy + ry * k * math.sin(a)))
    ImageDraw.Draw(mask).polygon(pts, fill=255)


# ---------------------------------------------------------- 九枚纹样
def motif_137():
    m = _new_mask()
    _draw_droplet(m, 512, 570, 175, tip_h=1.18)            # 主露
    _draw_droplet(m, 356, 278, 58)                          # 侧露
    _draw_droplet(m, 668, 252, 46)
    _draw_droplet(m, 566, 168, 32)
    _draw_stream(m, [(296, 768), (512, 838), (728, 768)], 58)  # 托露指尖弧
    return m


def motif_138():
    m = _new_mask()
    _draw_stream(m, [(168, 168), (330, 330), (462, 472)], 64)
    _draw_stream(m, [(856, 168), (694, 330), (562, 472)], 64)
    _draw_stream(m, [(148, 500), (330, 500), (452, 532)], 64)
    # 汇聚后下泄的浅流（梯形扇面）
    ImageDraw.Draw(m).polygon(
        [(430, 512), (594, 512), (646, 772), (378, 772)], fill=255)
    _draw_stream(m, [(512, 560), (512, 760)], 96)
    return m


def motif_139():
    m = _new_mask()
    _draw_blob(m, 428, 448, 92, 72, seed=11)
    _draw_blob(m, 592, 430, 82, 66, seed=23)
    _draw_blob(m, 512, 584, 112, 82, seed=37)
    _draw_blob(m, 358, 592, 46, 40, seed=41)
    _draw_blob(m, 662, 592, 44, 38, seed=53)
    # 渗蚀触须
    for pts in [
        [(360, 400), (280, 356)], [(660, 392), (742, 350)],
        [(300, 620), (224, 660)], [(724, 618), (800, 660)],
        [(470, 668), (440, 744)], [(560, 668), (590, 744)],
    ]:
        _draw_stream(m, pts, 26)
    # 被泡软的蚀纹
    _draw_stream(m, [(250, 250), (380, 286), (512, 254), (644, 286), (774, 250)], 30)
    _draw_droplet(m, 300, 340, 26)
    _draw_droplet(m, 724, 336, 24)
    return m


def motif_140():
    m = _new_mask()
    # 水下细针：两端尖锐、中段饱满的竖刃
    ImageDraw.Draw(m).polygon([
        (512, 150), (454, 350), (444, 512), (454, 674), (512, 874),
        (570, 674), (580, 512), (570, 350)], fill=255)
    # 两侧双层涟漪弧带
    _draw_arc(m, [226, 310, 420, 660], 280, 80, 36)
    _draw_arc(m, [604, 310, 798, 660], 100, 260, 36)
    _draw_arc(m, [176, 380, 360, 590], 280, 80, 26)
    _draw_arc(m, [664, 380, 848, 590], 100, 260, 26)
    _draw_droplet(m, 352, 214, 38)
    _draw_droplet(m, 672, 214, 38)
    return m


def motif_141():
    m = _new_mask()
    # 层层上漫的潮带（同心上半圆弧）
    for rr in (130, 208, 286, 364):
        _draw_arc(m, [512 - rr, 760 - rr, 512 + rr, 760 + rr], 180, 360, 44)
    _draw_droplet(m, 360, 300, 30)
    _draw_droplet(m, 664, 300, 30)
    _draw_stream(m, [(300, 800), (512, 840), (724, 800)], 40)
    return m


def motif_142():
    m = _new_mask()
    # 外悬环（留缺口）
    _draw_arc(m, [270, 270, 754, 754], 25, 335, 26)
    # 内收深涡螺旋
    _draw_spiral(m, 512, 512, 42, 140, 2.0, 32, phase=math.radians(40))
    # 渊心小环
    _draw_arc(m, [474, 474, 550, 550], 0, 360, 22)
    return m


def motif_143():
    m = _new_mask()
    # 云顶雨幕横带
    _draw_stream(m, [(208, 178), (512, 152), (816, 178)], 58)
    # 五道倾落水带
    for x0, x1, y1 in [(300, 288, 700), (410, 420, 744), (512, 512, 760),
                       (614, 604, 744), (724, 736, 700)]:
        _draw_stream(m, [(x0, 210), (x1, y1)], 40)
    # 底部溅落
    for x in (300, 410, 512, 614, 724):
        _draw_droplet(m, x, 792, 22)
    _draw_stream(m, [(290, 830), (512, 804), (734, 830)], 34)
    return m


def motif_144():
    m = _new_mask()
    # 主浪：斜上卷起，末端涡卷
    _draw_stream(m, [(220, 700), (380, 520), (560, 420), (700, 360)], 84)
    _draw_spiral(m, 700, 360, 22, 80, 1.5, 36, phase=math.radians(-90))
    # 回卷内浪
    _draw_stream(m, [(280, 780), (450, 640), (620, 560)], 48)
    _draw_stream(m, [(360, 300), (470, 350), (560, 320)], 34)
    return m


def motif_145():
    m = _new_mask()
    # 外环
    _draw_arc(m, [266, 266, 758, 758], 0, 360, 18)
    # 四股向内归墟的旋流（中心留空涡）
    for k in range(4):
        _draw_spiral(m, 512, 512, 94, 180, 0.7, 20,
                     phase=k * math.pi / 2.0, n=80)
    return m


# ---------------------------------------------------------- 传承链七枚
def motif_146():
    """水主：万水朝宗——中央宝座式主涡徽记，四向八道弯弧向心归朝（体量最厚重）。"""
    m = _new_mask()
    d = ImageDraw.Draw(m)
    # 四正位厚流归朝（内收弯弧）
    _draw_stream(m, [(512, 132), (474, 226), (500, 310)], 76)
    _draw_stream(m, [(512, 892), (550, 798), (524, 714)], 76)
    _draw_stream(m, [(132, 512), (226, 474), (310, 500)], 76)
    _draw_stream(m, [(892, 512), (798, 550), (714, 524)], 76)
    # 四斜位辅流（弯向心）
    _draw_stream(m, [(240, 240), (306, 296), (366, 366)], 54)
    _draw_stream(m, [(784, 240), (718, 296), (658, 366)], 54)
    _draw_stream(m, [(240, 784), (306, 728), (366, 658)], 54)
    _draw_stream(m, [(784, 784), (718, 728), (658, 658)], 54)
    # 中央实心主涡宝座徽记：圆盘 + 冠顶 + 外环
    d.ellipse([344, 344, 680, 680], fill=255)
    d.polygon([(404, 362), (404, 274), (458, 322), (512, 266),
               (566, 322), (620, 274), (620, 362)], fill=255)
    _draw_arc(m, [298, 298, 726, 726], 0, 360, 26)
    return m


def motif_147():
    """泉眼：山石裂口里渗出一股细流，下方垂一滴水珠。"""
    m = _new_mask()
    d = ImageDraw.Draw(m)
    # 左右山石，中留裂缝
    d.polygon([(176, 268), (372, 330), (350, 560), (188, 520)], fill=255)
    d.polygon([(848, 268), (652, 330), (674, 560), (836, 520)], fill=255)
    # 缝口渗出的细泉
    _draw_stream(m, [(512, 348), (512, 610)], 26)
    # 垂落水珠
    _draw_droplet(m, 512, 716, 72)
    # 泉眼旁两缕石纹
    _draw_stream(m, [(260, 420), (330, 440)], 22)
    _draw_stream(m, [(764, 420), (694, 440)], 22)
    return m


def motif_148():
    """细涧：一条贴地绕石的窄流，蜿蜒绕过两枚石块。"""
    m = _new_mask()
    d = ImageDraw.Draw(m)
    # 两枚贴地实心石块
    d.ellipse([244, 462, 500, 658], fill=255)
    d.ellipse([522, 372, 734, 540], fill=255)
    # 绕石蜿蜒的窄流
    _draw_stream(m, [(180, 660), (300, 672), (352, 600), (330, 500),
                     (452, 420), (560, 430), (628, 456), (700, 540), (844, 566)], 34)
    # 涧底托线
    _draw_stream(m, [(220, 760), (512, 786), (804, 760)], 30)
    return m


def motif_149():
    """深潭：同心多重水环层层内收，潭心一点深色涟漪/倒影。"""
    m = _new_mask()
    for rr in (88, 154, 220, 286):
        _draw_arc(m, [512 - rr, 512 - rr, 512 + rr, 512 + rr], 0, 360, 24)
    # 潭心涟漪倒影（实心小点）
    ImageDraw.Draw(m).ellipse([482, 482, 542, 542], fill=255)
    return m


def motif_150():
    """暗涌：上方平直水线，下方一道反向卷曲的暗流旋臂。"""
    m = _new_mask()
    # 上方平静水线（双层）
    _draw_stream(m, [(170, 258), (854, 258)], 54)
    _draw_stream(m, [(230, 326), (794, 326)], 30)
    # 下方反向卷曲的暗流旋臂
    _draw_stream(m, [(196, 600), (360, 700), (540, 668), (680, 566), (600, 478)], 58)
    _draw_spiral(m, 616, 500, 20, 74, 1.25, 34, phase=math.radians(200))
    _draw_stream(m, [(300, 780), (512, 740), (724, 780)], 30)
    return m


def motif_151():
    """江潮：立起的潮头——卷起的浪峰加前推的浪线。"""
    m = _new_mask()
    # 立起并卷起的浪峰（近直立后回卷）
    _draw_stream(m, [(360, 780), (380, 580), (470, 430), (630, 360)], 84)
    _draw_spiral(m, 634, 358, 22, 82, 1.5, 36, phase=math.radians(-90))
    # 前推的浪线（双层）
    _draw_stream(m, [(260, 792), (500, 724), (764, 680)], 46)
    _draw_stream(m, [(330, 660), (512, 600), (660, 560)], 30)
    _draw_droplet(m, 560, 286, 30)
    return m


def motif_152():
    """沧海：辽阔海面——层叠海平线与百川汇入的弧形水道。"""
    m = _new_mask()
    # 层叠海平线
    _draw_stream(m, [(164, 356), (512, 326), (860, 356)], 40)
    _draw_stream(m, [(164, 492), (512, 462), (860, 492)], 40)
    _draw_stream(m, [(164, 628), (512, 598), (860, 628)], 40)
    # 百川汇入的弧形水道
    _draw_stream(m, [(190, 800), (356, 716), (470, 656)], 48)
    _draw_stream(m, [(834, 800), (668, 716), (554, 656)], 48)
    # 远海一线浪头
    _draw_arc(m, [380, 200, 644, 320], 200, 340, 30)
    return m


MOTIFS = [motif_137, motif_138, motif_139, motif_140, motif_141,
          motif_142, motif_143, motif_144, motif_145,
          motif_146, motif_147, motif_148, motif_149,
          motif_150, motif_151, motif_152]


# ---------------------------------------------------------- 归一化与落盘
def normalize(mask):
    """裁切包围盒 → 缩进 512×512（≥MARGIN 边距、居中）→ 单色平涂。"""
    al = np.asarray(mask, dtype=np.float32) / 255.0
    ys, xs = np.nonzero(al > 0.03)
    if len(ys) == 0:
        raise ValueError("empty alpha mask")
    x0, x1, y0, y1 = int(xs.min()), int(xs.max()) + 1, int(ys.min()), int(ys.max()) + 1
    crop = al[y0:y1, x0:x1]
    h, w = crop.shape
    avail = SIZE - 2 * MARGIN
    s = min(avail / float(w), avail / float(h))
    nw, nh = max(1, int(round(w * s))), max(1, int(round(h * s)))
    ar = np.asarray(Image.fromarray(crop, mode="F").resize((nw, nh), Image.LANCZOS))
    ar = np.clip(ar, 0.0, 1.0)
    # 轻微柔化 alpha 边缘，拓宽抗锯齿过渡带（RGB 恒定，仅 alpha 软化）
    ar = np.asarray(Image.fromarray((ar * 255).astype(np.uint8), "L")
                    .filter(ImageFilter.GaussianBlur(1.15)), dtype=np.float32) / 255.0
    ar[ar < 4.0 / 255.0] = 0.0
    out = np.zeros((SIZE, SIZE, 4), dtype=np.float32)
    out[..., 0], out[..., 1], out[..., 2] = FILL[0] / 255.0, FILL[1] / 255.0, FILL[2] / 255.0
    ox, oy = (SIZE - nw) // 2, (SIZE - nh) // 2
    out[oy:oy + nh, ox:ox + nw, 3] = ar
    return Image.fromarray(np.clip(out * 255.0 + 0.5, 0, 255).astype(np.uint8), "RGBA")


def self_check(im):
    arr = np.asarray(im, dtype=np.uint8)
    a = arr[..., 3]
    n = a.size
    cov = float((a >= 32).mean())
    solid = int((a >= 200).sum())
    aa = int(((a >= 32) & (a < 200)).sum())
    ys, xs = np.nonzero(a > 0)
    margin = int(min(xs.min(), ys.min(), SIZE - 1 - xs.max(), SIZE - 1 - ys.max()))
    m64 = a >= 64
    N = int(m64.sum())
    sb = int(arr[m64, 2].sum())
    sr = int(arr[m64, 0].sum())
    sg = int(arr[m64, 1].sum())
    cold = (sb - sr > 90 * N) and (sb - sg > 90 * N)
    rgb_ok = bool(np.all(arr[..., :3] == np.array(FILL, dtype=np.uint8)))
    return dict(cov=cov, solid=solid, aa=aa, margin=margin, cold=cold,
                rgb_ok=rgb_ok, n=N)


def generate():
    os.makedirs(ICON_DIR, exist_ok=True)
    results = []
    for (iid, zh, en), motif in zip(WATER_SIGILS, MOTIFS):
        im = normalize(motif())
        path = os.path.join(ICON_DIR, iid + ".png")
        im.save(path, optimize=True, interlace=0)
        mt = self_check(im)
        sha = hashlib.sha1(open(path, "rb").read()).hexdigest()[:8]
        mt["sha1_8"] = sha
        mt["path"] = path
        results.append((iid, zh, en, mt))
    return results


def render_sheet(results):
    cell = 300
    label_h = 54
    n = len(results)
    cols = int(math.ceil(math.sqrt(n)))
    rows = int(math.ceil(n / cols))
    bg = (32, 36, 46, 255)
    sheet = Image.new("RGBA", (cols * cell, rows * (cell + label_h)), bg)
    d = ImageDraw.Draw(sheet)
    font = ImageFont.truetype(
        "/usr/share/fonts/opentype/noto/NotoSansCJK-Black.ttc", 26)
    for i, (iid, zh, en, mt) in enumerate(results):
        r, c = divmod(i, cols)
        cx, cy = c * cell, r * (cell + label_h)
        icon = Image.open(mt["path"]).convert("RGBA").resize((cell - 40, cell - 40), Image.LANCZOS)
        sheet.paste(icon, (cx + 20, cy + 10), icon)
        d.text((cx + cell / 2, cy + cell + label_h / 2),
               "%s %s" % (iid, zh), fill=(235, 238, 245, 255),
               font=font, anchor="mm")
    os.makedirs(os.path.dirname(SHEET_PATH), exist_ok=True)
    sheet.convert("RGB").save(SHEET_PATH, optimize=True)
    return SHEET_PATH


def main():
    do_sheet = "--sheet" in sys.argv
    results = generate()
    print("%-12s %-6s %-10s %-7s %-12s %-11s %-5s %-5s %s" % (
        "sprite", "名", "cov≥32", "margin", "solid≥200", "AA32~199", "cold", "RGB", "sha1-8"))
    for iid, zh, en, mt in results:
        flags = []
        if not (COV_LO <= mt["cov"] <= COV_HI):
            flags.append("COV?")
        if mt["margin"] < MARGIN:
            flags.append("MARGIN?")
        if mt["solid"] <= SOLID_MIN:
            flags.append("SOLID?")
        if mt["aa"] < AA_MIN:
            flags.append("AA?")
        if not mt["cold"] or not mt["rgb_ok"]:
            flags.append("COLOR?")
        print("%-12s %-6s %.3f    %3d    %6d     %6d    %s  %s  %s %s" % (
            iid, zh, mt["cov"], mt["margin"], mt["solid"], mt["aa"],
            "Y" if mt["cold"] else "N", "Y" if mt["rgb_ok"] else "N",
            mt["sha1_8"], " ".join(flags)))
    if do_sheet:
        p = render_sheet(results)
        print("[ OK ] 预览板 → %s" % p)
    return 0


if __name__ == "__main__":
    sys.exit(main())
