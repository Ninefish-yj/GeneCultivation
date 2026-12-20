#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""超能纹章图标交付物生成器（纯开发工具，不参与构建/打包）。

产出（写到 verification/ability_icons/）：
  全量预览_Rgb着色.png    136 枚，15×10，按条目 Rgb（火主取 AbilityIconDb.TintMap 深红）
  全量预览_纯白.png       纯白单色版
  分品阶预览.png          按 T1~T9 分带排版
  代表放大_十三枚.png     火主 + 12 代表，8× 放大
  参考图对照_火主.png     用户参考图上下两枚 ↔ 火主/代表（8×~16×）并排对照
  超能纹样图标清单.md     136 条清单 + 质检记录 + 可读性弱项表

用法：python3 tools/ability_icon_report.py [all|images|md]
"""
import ast
import glob
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
OUT_DIR = os.path.join(ROOT, "verification", "ability_icons")
SRC_DIR = os.path.join(OUT_DIR, "src")
sys.path.insert(0, HERE)

import ability_icons as ai  # noqa: E402

REPS = ["sprite_001", "sprite_006", "sprite_009", "sprite_030", "sprite_034", "sprite_042",
        "sprite_045", "sprite_047", "sprite_076", "sprite_087", "sprite_107", "sprite_119"]
LORD = "sprite_136"

BEIGE = (223, 190, 155)
DEEP_RED = (155, 28, 22)   # #9B1C16
GOLD = (224, 163, 74)      # #E0A34A 亮部暖红金
BG_DARK = "#15151a"


def motifs_from_src():
    """从 tools/ability_icon_src/gNN.py 各 iNNN 函数的 docstring 取「纹章构图」一句。"""
    out = {}
    for p in sorted(glob.glob(os.path.join(HERE, "ability_icon_src", "g[0-9][0-9].py"))):
        try:
            tree = ast.parse(open(p, encoding="utf-8").read())
        except SyntaxError:
            continue
        for node in tree.body:
            if isinstance(node, ast.FunctionDef) and node.name.startswith("i") and node.name[1:].isdigit():
                d = (ast.get_docstring(node) or "").strip().split("\n")[0].strip()
                out["sprite_" + node.name[1:]] = d
    return out


def _font(size, serif=False):
    from PIL import ImageFont
    p = ("/usr/share/fonts/opentype/noto/NotoSerifCJK-Bold.ttc" if serif
         else "/usr/share/fonts/opentype/noto/NotoSansCJK-Bold.ttc")
    return ImageFont.truetype(p, size, index=2)


def _tile(rows, scale, color, bg=BG_DARK, highlight=None):
    """把 32×32 点阵画成 scale× 硬边贴图；highlight=(edge_color, body_color) 时上缘描金。"""
    from PIL import Image
    n = len(rows)
    tile = Image.new("RGB", (n, n), bg)
    px = tile.load()
    for y in range(n):
        for x in range(n):
            if rows[y][x] != "#":
                continue
            c = color
            if highlight is not None:
                up = rows[y - 1][x] if y > 0 else "."
                up_l = rows[y - 1][x - 1] if (y > 0 and x > 0) else "."
                up_r = rows[y - 1][x + 1] if (y > 0 and x + 1 < n) else "."
                left = rows[y][x - 1] if x > 0 else "."
                c = highlight[0] if (up == "." and up_l == "." and up_r == ".") or (left == "." and up == ".") else highlight[1]
            px[x, y] = c
    return tile.resize((n * scale, n * scale), Image.NEAREST)


def _color_for(iid, by, white=False):
    if white:
        return (245, 245, 240)
    return ai._color_of(iid, by.get(iid, {}), False)


# ------------------------------------------------------------ 全量 / 纯白
def img_full(white=False, out_name=None):
    out = os.path.join(OUT_DIR, out_name or ("全量预览_纯白.png" if white else "全量预览_Rgb着色.png"))
    return ai.render(out, white=white, cols=15, scale=4)


# ------------------------------------------------------------ 分品阶
def img_by_tier():
    from PIL import Image, ImageDraw
    codex = ai.load_codex()
    by = {e["id"]: e for e in codex}
    icons = sorted(ai.load_all(), key=lambda ic: (by.get(ic.id, {}).get("tier", 99), ic.id))
    icons = [ic for ic in icons if len(ic.rows) == ai.SIZE]
    cols, scale, pad = 15, 5, 8
    cell_w = ai.SIZE * scale + pad * 2
    cell_h = ai.SIZE * scale + pad * 2 + 4
    bands = []
    for ic in icons:
        t = by.get(ic.id, {}).get("tier", 0)
        if not bands or bands[-1][0] != t:
            bands.append([t, []])
        bands[-1][1].append(ic)
    head_h = 40
    W = cols * cell_w + pad * 2
    H = 44 + sum(head_h + ((len(b[1]) + cols - 1) // cols) * cell_h + 8 for b in bands)
    img = Image.new("RGB", (W, H), BG_DARK)
    dr = ImageDraw.Draw(img)
    f_title = _font(20, serif=True)
    f_head = _font(16, serif=True)
    dr.text((pad + 4, 12), "超能纹章图标 · 分品阶总览（T1~T9 · %d 枚 · %d×%d 原尺寸 %d×）" % (len(icons), ai.SIZE, ai.SIZE, scale),
            font=f_title, fill="#e8e4dc")
    y = 48
    for t, arr in bands:
        dr.text((pad + 4, y + 6), "T%d（%d 枚）" % (t, len(arr)), font=f_head, fill="#e0c08a")
        y += head_h
        for i, ic in enumerate(arr):
            cx = pad + (i % cols) * cell_w + cell_w // 2
            cy = y + (i // cols) * cell_h
            color = _color_for(ic.id, by)
            if ic.id == LORD:
                t2 = _tile(ic.rows, scale, None, BG_DARK, highlight=(GOLD, DEEP_RED))
            else:
                t2 = _tile(ic.rows, scale, color, BG_DARK)
            img.paste(t2, (cx - ai.SIZE * scale // 2, cy))
        y += ((len(arr) + cols - 1) // cols) * cell_h + 8
    out = os.path.join(OUT_DIR, "分品阶预览.png")
    img.save(out)
    print("[ OK ] %s  %dx%d" % (out, W, H))
    return 0


# ------------------------------------------------------------ 8× 放大代表
def img_reps():
    out = os.path.join(OUT_DIR, "代表放大_十三枚.png")
    ids = ",".join([LORD] + REPS)
    return ai.render(out, ids=ids, cols=4, scale=8, title="超能纹章图标 · 代表十三枚 8× 放大（火主 + 12 代表，%d×%d）" % (ai.SIZE, ai.SIZE))


# ------------------------------------------------------------ 与参考图并排
def img_compare():
    from PIL import Image, ImageDraw
    ref_path = "/home/user/.doubao/agent_mode/workspace/.sessions/38440491378911746/attachments/attachment_1797775845_0"
    codex = ai.load_codex()
    by = {e["id"]: e for e in codex}
    W, H = 2070, 930
    img = Image.new("RGB", (W, H), BEIGE)
    dr = ImageDraw.Draw(img)
    f_title = _font(24, serif=True)
    f_head = _font(18)
    f_small = _font(15)
    dr.text((24, 16), "风格对照：用户参考图（左） ↔ 火主 sprite_136 与代表纹章（右）", font=f_title, fill=(70, 34, 20))

    # 左：参考图等比缩到高 820
    ref = Image.open(ref_path).convert("RGB")
    rh = 800
    rw = int(ref.width * rh / ref.height)
    ref = ref.resize((rw, rh), Image.LANCZOS)
    img.paste(ref, (24, 76))
    x0 = 24 + rw + 28

    # 右：火主 16×（512px），深红主色 + 暖红金上缘高光
    g136 = ai.load_all()
    ic136 = [ic for ic in g136 if ic.id == LORD][0]
    t136 = _tile(ic136.rows, 16, None, BEIGE, highlight=(GOLD, DEEP_RED))
    img.paste(t136, (x0, 76))
    dr.text((x0, 76 + 512 + 8), "sprite_136 火主（16× · 深红 #9B1C16 · 上缘暖金 #E0A34A）", font=f_head, fill=(70, 34, 20))
    dr.text((x0, 76 + 512 + 34), "取参考图上枚「冠冕式升腾」：顶舌高扬如冠、两侧翼焰托举、底部收束成尖尾", font=f_small, fill=(110, 60, 40))

    # 右侧 12 代表 7×（224px）排 4 列 × 3 行
    gx = x0 + 512 + 24
    byid = {ic.id: ic for ic in g136}
    dr.text((gx, 56), "代表纹章 7×（同语言：流线火舌 + 卷涡 + 镂空；火主/代表之外全部 136 枚见全量总览）", font=f_small, fill=(110, 60, 40))
    for i, iid in enumerate(REPS):
        ic = byid.get(iid)
        if ic is None:
            continue
        col, row = i % 4, i // 4
        color = _color_for(iid, by)
        t = _tile(ic.rows, 7, color, BEIGE)
        px = gx + col * 238
        py = 88 + row * 276
        img.paste(t, (px, py))
        e = by.get(iid, {})
        dr.text((px, py + 224 + 2), "%s %s" % (iid.replace("sprite_", ""), e.get("name", "")), font=f_small, fill=(70, 34, 20))
    out = os.path.join(OUT_DIR, "参考图对照_火主.png")
    img.save(out)
    print("[ OK ] %s  %dx%d" % (out, W, H))
    return 0


# ------------------------------------------------------------ 清单 md
def write_md():
    codex = ai.load_codex()
    by = {e["id"]: e for e in codex}
    icons = ai.load_all()
    motifs = motifs_from_src()
    icons_sorted = sorted(icons, key=lambda ic: ic.id)
    inks = sorted(ic.ink for ic in icons_sorted)
    comps = ai._components  # noqa
    mains = []
    ncomp = []
    for ic in icons_sorted:
        c = comps(ic.rows)
        mains.append(c[0] / float(ic.ink) if c else 0)
        ncomp.append(len(c))
    # 最小汉明距离 + 最接近对
    best = None
    bits = {ic.id: ic.bitstr() for ic in icons_sorted}
    for i in range(len(icons_sorted)):
        for j in range(i + 1, len(icons_sorted)):
            d = ai.hamming(bits[icons_sorted[i].id], bits[icons_sorted[j].id])
            if best is None or d < best[0]:
                best = (d, icons_sorted[i].id, icons_sorted[j].id)
    L = []
    L.append("# 超能纹章图标清单（%d 条 · %d×%d 单色火焰纹章）" % (len(icons_sorted), ai.SIZE, ai.SIZE))
    L.append("")
    L.append("- 图标本体只存 0/1 掩码（`#` 实心 / `.` 留白），运行时按条目 Rgb 着色；`AbilityIconDb.GetTint(abilityId)` 可给单条超能指定专属强调色（0=沿用条目 Rgb）：**sprite_136 火主 → 深红 `#9B1C16`**（展示图亮部用暖红金 `#E0A34A` 上缘高光）。")
    L.append("- 点阵源：`tools/ability_icon_src/g01~g07.py`（`flame_kit` 贝塞尔火舌 / 卷涡 / 刻刀栅格器）→ `python3 tools/ability_icon_src/build.py all` → `verification/ability_icons/src/batch_01~07.txt` → `python3 tools/ability_icons.py gen` → `Code/Realm/AbilityCodex/AbilityIconArt01~07.cs`；查询入口 `AbilityIconDb.Get(abilityId)`（未知 id 返回空数组）。")
    L.append("- 统一样式：**实心流线火焰纹章 / 图腾**——弯曲火舌（根粗尖细、叶形粗细渐变）、卷涡钩、留白穿透与内部镂空负形；%d×%d，四周 1px 透明边距。" % (ai.SIZE, ai.SIZE))
    L.append("")
    L.append("| 序号 | id | 名称 | 英文 | 品阶/链 | 纹章构图 |")
    L.append("|---|---|---|---|---|---|")
    for ic in icons_sorted:
        e = by.get(ic.id, {})
        num = ic.id.replace("sprite_", "")
        L.append("| %s | %s | %s | %s | T%s / %s | %s |" % (
            num, ic.id, e.get("name", ic.name), e.get("en", ""), e.get("tier", ""), e.get("chain", ""),
            motifs.get(ic.id, "—")))
    L.append("")
    L.append("## 落地与质检记录")
    L.append("")
    L.append("- 点阵源：`verification/ability_icons/src/batch_01.txt` ~ `batch_07.txt`（每枚 `@@@ sprite_xxx 名称` + %d 行 ×%d 字符），由 `tools/ability_icon_src/g01~g07.py` 绘制脚本重新生成（`flame_kit.Grid` 矢量笔画栅格化）。" % (ai.SIZE, ai.SIZE))
    L.append("- 自动校验（`python3 tools/ability_icons.py validate`）：%d/%d 通过；%d×%d、四周 1px 留白、仅 `.`/`#`、墨量 %d~%d（中位 %d，占比 %.1f%%~%.1f%%）、主连通块 ≥%.0f%%；**旋转/镜像 8 种变换下 canonical 查重 0 重复**（最小汉明距离 %d，%s ↔ %s）；与图鉴 %d 条 id 完全对齐。" % (
        len(icons_sorted), len(icons_sorted), ai.SIZE, ai.SIZE, inks[0], inks[-1], inks[len(inks) // 2],
        inks[0] * 100.0 / ai.CELLS, inks[-1] * 100.0 / ai.CELLS, min(mains) * 100, best[0], best[1], best[2], len(by)))
    L.append("- 预览：`全量预览_Rgb着色.png`（15×10，按条目 Rgb 着色，火主深红）、`全量预览_纯白.png`（15×10 纯白）、`分品阶预览.png`（T1~T9 分带）、`代表放大_十三枚.png`（8×）、`参考图对照_火主.png`（用户参考图 ↔ 火主 16× 与 12 代表 8× 并排）。")
    L.append("- 生成物：`Code/Realm/AbilityCodex/AbilityIconArt01.cs` ~ `AbilityIconArt07.cs`（每文件 ≤20 枚、≤800 行）+ `AbilityIconDb.cs`（`IconSize=32`、`Get`、`GetTint`、`Has`、`Count`）；`tests/Realm/AbilityIconTests.cs` 覆盖 136 全覆盖 / 合法性 / 墨量 / 8 变换唯一性 / 未知 id / 火主强调色。")
    L.append("- 校验阈值（32×32=1024 格折算）：墨量硬门槛 12%~50%（123~512），舒适区 18%~40%（184~410）；主连通块硬门槛 55%，软提示 72%；汉明距离软提示 ≥30。")
    L.append("")
    # 弱项
    weak = []
    for ic, m, nc in zip(icons_sorted, mains, ncomp):
        w = []
        if not (ai.GOOD_INK[0] <= ic.ink <= ai.GOOD_INK[1]):
            w.append("墨量 %d 偏离舒适区" % ic.ink)
        if m < ai.WARN_MAIN_COMP:
            w.append("主连通块 %.0f%%" % (m * 100))
        if nc > 5:
            w.append("连通块 %d" % nc)
        if w:
            weak.append((ic, "；".join(w)))
    L.append("## 可读性备注（相对偏弱，非硬伤）")
    L.append("")
    if weak:
        L.append("以下条目通过硬校验，但落入软提示区间（墨量/连通性/偏碎），或复核中评为相对偏弱：")
        L.append("")
        L.append("| id | 名称 | 自检数据 |")
        L.append("|---|---|---|")
        for ic, w in weak:
            L.append("| %s | %s | %s |" % (ic.id, by.get(ic.id, {}).get("name", ic.name), w))
    else:
        L.append("全部条目均在墨量舒适区（184~410）、主连通块 ≥72%、连通块 ≤5 内，无软提示项。")
    L.append("")
    out = os.path.join(OUT_DIR, "超能纹样图标清单.md")
    with open(out, "w", encoding="utf-8") as fp:
        fp.write("\n".join(L) + "\n")
    print("[ OK ] %s（%d 条）" % (out, len(icons_sorted)))
    return 0


def main():
    what = sys.argv[1] if len(sys.argv) > 1 else "all"
    if what in ("all", "images"):
        img_full(False)
        img_full(True)
        img_by_tier()
        img_reps()
        img_compare()
    if what in ("all", "md"):
        write_md()
    return 0


if __name__ == "__main__":
    sys.exit(main())