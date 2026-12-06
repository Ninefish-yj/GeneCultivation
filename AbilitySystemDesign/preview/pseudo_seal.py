# -*- coding: utf-8 -*-
"""伪小篆兜底字形（#453 缺字位）。

用途：GameResources/seal 里没有 u{码点}.png 的少数汉字（孢 / 憋 / 辘），
环上仍要占一个正常字位——不空档、不画方块、不编符号。

生成路线（程序化，不手绘）：系统字体渲染 → Zhang-Suen 骨架化 → 去毛刺 →
定宽圆头描边 → 压窄拉高（篆书竖长）→ 降采样二值化 → 轻微圆角化。

口径对齐真篆实测（1333 枚 u*.png，64×64，α≥110 二值）：
  笔画覆盖中位数 12.8%；外框高宽比中位数 1.47；外框高 / 格高 ≈ 0.75。
伪篆取 64 格、外框高 48 px、横向压窄至 0.68，笔画宽约 2 px（真篆同款线宽），
因此与邻位真篆同权重，不会更亮更大。
"""
import math

from PIL import Image, ImageDraw, ImageFilter, ImageFont

CELL = 64
THRESH = 110
TARGET_HEIGHT = 0.75     # 外框高 / 格高
SQUEEZE = 0.68           # 横向压窄（篆书竖长）
STROKE_RADIUS = 5.0      # 工作分辨率下的圆头半径（≈ 2 px 线宽 @64）
PRUNE = 2                # 骨架去毛刺遍数
ROUND_BLUR = 0.6         # 最终圆角化模糊半径
WORK = 240               # 骨架工作分辨率

# 优先楷体（笔势圆转最接近篆意），宋体结构最稳，依次回退
FONT_CANDIDATES = [
    r"C:\Windows\Fonts\simkai.ttf",
    r"C:\Windows\Fonts\simsun.ttc",
    r"C:\Windows\Fonts\msyh.ttc",
]


def _font(size):
    for path in FONT_CANDIDATES:
        try:
            return ImageFont.truetype(path, size)
        except Exception:
            continue
    raise RuntimeError("找不到可用中文字体")


def _bin(img, thresh=128):
    return img.point(lambda v: 255 if v >= thresh else 0)


def _thin(binary):
    """Zhang-Suen 细化：把字形压成 1 px 骨架。"""
    w, h = binary.size
    px = binary.load()
    grid = [[1 if px[x, y] > 0 else 0 for x in range(w)] for y in range(h)]
    changed = True
    while changed:
        changed = False
        for step in (0, 1):
            marks = []
            for y in range(1, h - 1):
                row, up, dn = grid[y], grid[y - 1], grid[y + 1]
                for x in range(1, w - 1):
                    if not row[x]:
                        continue
                    p2, p3, p4 = up[x], up[x + 1], row[x + 1]
                    p5, p6, p7 = dn[x + 1], dn[x], dn[x - 1]
                    p8, p9 = row[x - 1], up[x - 1]
                    nb = p2 + p3 + p4 + p5 + p6 + p7 + p8 + p9
                    if nb < 2 or nb > 6:
                        continue
                    seq = (p2, p3, p4, p5, p6, p7, p8, p9, p2)
                    if sum(1 for i in range(8) if seq[i] == 0 and seq[i + 1] == 1) != 1:
                        continue
                    if step == 0:
                        if p2 * p4 * p6 or p4 * p6 * p8:
                            continue
                    else:
                        if p2 * p4 * p8 or p2 * p6 * p8:
                            continue
                    marks.append((x, y))
            for x, y in marks:
                grid[y][x] = 0
            if marks:
                changed = True
    out = Image.new("L", (w, h), 0)
    op = out.load()
    for y in range(h):
        for x in range(w):
            if grid[y][x]:
                op[x, y] = 255
    return out


def _prune(skel, passes):
    """删掉只有 1 个邻居的骨架端点，去掉字体细节带出的毛刺。"""
    w, h = skel.size
    for _ in range(passes):
        px = skel.load()
        marks = []
        for y in range(1, h - 1):
            for x in range(1, w - 1):
                if not px[x, y]:
                    continue
                n = 0
                for dy in (-1, 0, 1):
                    for dx in (-1, 0, 1):
                        if (dx or dy) and px[x + dx, y + dy]:
                            n += 1
                if n <= 1:
                    marks.append((x, y))
        for x, y in marks:
            px[x, y] = 0
    return skel


def _round_stroke(skel, radius):
    """骨架 → 圆头定宽笔画。"""
    img = Image.new("L", skel.size, 0)
    d = ImageDraw.Draw(img)
    px = skel.load()
    w, h = skel.size
    for y in range(h):
        for x in range(w):
            if px[x, y]:
                d.ellipse((x - radius, y - radius, x + radius, y + radius), fill=255)
    return img


def _fit(img):
    """压窄拉高到篆书比例，缩到 64 格内（外框高 0.75 格、居中）。"""
    w, h = img.size
    target_h = int(round(CELL * TARGET_HEIGHT))
    target_w = max(6, int(round(w * target_h / h * SQUEEZE)))
    small = img.resize((target_w, target_h), Image.LANCZOS)
    cell = Image.new("L", (CELL, CELL), 0)
    cell.paste(small, ((CELL - target_w) // 2, (CELL - target_h) // 2))
    return cell


def make_pseudo_glyph(ch, verbose=False):
    """返回 64×64 伪篆（L，0/255）。缺字用；与真篆同格、同线宽、同竖长比例。"""
    font = _font(WORK)
    canvas = Image.new("L", (WORK * 3, WORK * 3), 0)
    d = ImageDraw.Draw(canvas)
    box = d.textbbox((0, 0), ch, font=font)
    d.text((canvas.width / 2 - (box[2] + box[0]) / 2, canvas.height / 2 - (box[3] + box[1]) / 2),
           ch, fill=255, font=font)
    bb = canvas.getbbox()
    if not bb:
        raise RuntimeError("字体缺字：%s" % ch)
    skel = _prune(_thin(_bin(canvas.crop(bb))), PRUNE)
    strokes = _round_stroke(skel, STROKE_RADIUS)
    cell = _fit(strokes)
    cell = cell.filter(ImageFilter.GaussianBlur(ROUND_BLUR)).point(lambda v: 255 if v >= 118 else 0)
    if verbose:
        cov = sum(1 for y in range(CELL) for x in range(CELL) if cell.getpixel((x, y)) > 0) / (CELL * CELL)
        b = cell.getbbox()
        print("  伪篆 %s 覆盖 %.3f 外框 %s" % (ch, cov, b))
    return cell


if __name__ == "__main__":
    import sys
    for ch in (sys.argv[1:] or ["孢", "憋", "辘"]):
        g = make_pseudo_glyph(ch, verbose=True)
        g.save("_pseudo_%04X.png" % ord(ch))
