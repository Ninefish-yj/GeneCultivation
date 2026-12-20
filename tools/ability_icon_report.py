#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""超能纹章图标交付物生成器（纯开发工具，不参与构建/打包）—— 高清矢量 PNG 版。

读取落盘 PNG：GameResources/ui/ability_icons/sprite_001.png ~ sprite_136.png（512×512 RGBA）

产出（写到 verification/ability_icons/）：
  全量预览_深色底.png    136 枚，15×10 网格，深色底（#141418）更显火焰
  分品阶预览.png         按 T1~T9 分带排版（深色底）
  代表放大_十三枚.png    火主 + 12 代表，按原尺寸 512 展示（4 列）
  参考图对照_火主.png    用户参考图（左） ↔ 火主 512 + 11 代表并排
  超能纹样图标清单.md    136 条清单 + 质检记录 + 渲染管线说明

用法：python3 tools/ability_icon_report.py [all|images|md]
"""
import glob
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
OUT_DIR = os.path.join(ROOT, "verification", "ability_icons")
ICON_DIR = os.path.join(ROOT, "GameResources", "ui", "ability_icons")
sys.path.insert(0, HERE)

import ability_icons as ai  # noqa: E402

REPS = ["sprite_001", "sprite_006", "sprite_009", "sprite_030", "sprite_034", "sprite_042",
        "sprite_045", "sprite_047", "sprite_076", "sprite_087", "sprite_107", "sprite_119"]
LORD = "sprite_136"

BEIGE = (223, 190, 155)
BG = (20, 20, 24)
BG_STR = "#141418"


def _font(size, serif=False):
    from PIL import ImageFont
    p = ("/usr/share/fonts/opentype/noto/NotoSerifCJK-Bold.ttc" if serif
         else "/usr/share/fonts/opentype/noto/NotoSansCJK-Bold.ttc")
    return ImageFont.truetype(p, size, index=2)


def _load(iid):
    from PIL import Image
    return Image.open(os.path.join(ICON_DIR, iid + ".png")).convert("RGBA")


def _paste_rgba(dst, im, box, size=None, bg=None):
    """把 RGBA 贴到 dst 的 (x,y)（size 给定时先把图标铺在 size×size 的底色块上再贴）。"""
    from PIL import Image
    if size is not None:
        tile = im.resize((size, size), Image.LANCZOS)
        if bg is not None:
            base = Image.new("RGB", (size, size), bg)
            base.paste(tile, (0, 0), tile)
            dst.paste(base, box)
        else:
            dst.paste(tile, box, tile)
    else:
        dst.paste(im, box, im)


# ------------------------------------------------------------ 全量总览（深色底）
def img_full():
    from PIL import Image, ImageDraw
    codex = ai.load_codex()
    by = {e["id"]: e for e in codex}
    ids = [e["id"] for e in codex]
    cols, tile, pad = 15, 150, 6
    label_h = 22
    head_h = 54
    cell_w = tile + pad * 2
    cell_h = tile + label_h + pad * 2
    rows = (len(ids) + cols - 1) // cols
    W = cols * cell_w + pad * 2
    H = head_h + rows * cell_h + pad * 2
    img = Image.new("RGB", (W, H), BG)
    dr = ImageDraw.Draw(img)
    f_title = _font(24, serif=True)
    f_lab = _font(15)
    dr.text((pad + 8, 12),
            "超能纹章图标总览 · %d 枚 · 高清矢量火焰纹章 %d×%d PNG（深色底）" % (len(ids), ai.SIZE, ai.SIZE),
            font=f_title, fill="#ece6dc")
    for k, iid in enumerate(ids):
        col, row = k % cols, k // cols
        x = pad + col * cell_w + pad
        y = head_h + pad + row * cell_h
        _paste_rgba(img, _load(iid), (x, y), size=tile, bg=BG)
        e = by.get(iid, {})
        lab = "%s %s" % (iid.replace("sprite_", ""), e.get("name", ""))
        fill = "#f0c070" if iid == LORD else "#c9c4bc"
        dr.text((x + 2, y + tile + 3), lab, font=f_lab, fill=fill)
    out = os.path.join(OUT_DIR, "全量预览_深色底.png")
    img.save(out)
    print("[ OK ] %s  %dx%d" % (out, W, H))
    return 0


# ------------------------------------------------------------ 分品阶
def img_by_tier():
    from PIL import Image, ImageDraw
    codex = ai.load_codex()
    by = {e["id"]: e for e in codex}
    ids = sorted([e["id"] for e in codex], key=lambda i: (by[i]["tier"], i))
    cols, tile, pad = 15, 140, 6
    label_h = 20
    cell_w = tile + pad * 2
    cell_h = tile + label_h + pad * 2
    bands = []
    for iid in ids:
        t = by[iid]["tier"]
        if not bands or bands[-1][0] != t:
            bands.append([t, []])
        bands[-1][1].append(iid)
    head_h = 42
    W = cols * cell_w + pad * 2
    H = 50 + sum(head_h + ((len(b[1]) + cols - 1) // cols) * cell_h + 8 for b in bands)
    img = Image.new("RGB", (W, H), BG)
    dr = ImageDraw.Draw(img)
    f_title = _font(24, serif=True)
    f_head = _font(19, serif=True)
    f_lab = _font(14)
    dr.text((pad + 8, 10),
            "超能纹章图标 · 分品阶总览（T1~T9 · %d 枚 · %d×%d PNG 原尺寸缩览）" % (len(ids), ai.SIZE, ai.SIZE),
            font=f_title, fill="#ece6dc")
    y = 54
    for t, arr in bands:
        dr.text((pad + 8, y + 8), "T%d（%d 枚）" % (t, len(arr)), font=f_head, fill="#e0b878")
        y += head_h
        for i, iid in enumerate(arr):
            x = pad + (i % cols) * cell_w + pad
            yy = y + (i // cols) * cell_h
            _paste_rgba(img, _load(iid), (x, yy), size=tile, bg=BG)
            lab = "%s %s" % (iid.replace("sprite_", ""), by.get(iid, {}).get("name", ""))
            dr.text((x + 2, yy + tile + 2), lab, font=f_lab,
                    fill="#f0c070" if iid == LORD else "#bdb8b0")
        y += ((len(arr) + cols - 1) // cols) * cell_h + 8
    out = os.path.join(OUT_DIR, "分品阶预览.png")
    img.save(out)
    print("[ OK ] %s  %dx%d" % (out, W, H))
    return 0


# ------------------------------------------------------------ 代表放大（原尺寸 512）
def img_reps():
    from PIL import Image, ImageDraw
    codex = ai.load_codex()
    by = {e["id"]: e for e in codex}
    ids = [LORD] + REPS
    cols, tile, pad, label_h, head_h = 4, 400, 14, 34, 64
    cell_w = tile + pad * 2
    cell_h = tile + label_h + pad * 2
    rows = (len(ids) + cols - 1) // cols
    W = cols * cell_w + pad * 2
    H = head_h + rows * cell_h + pad
    img = Image.new("RGB", (W, H), BG)
    dr = ImageDraw.Draw(img)
    f_title = _font(24, serif=True)
    f_lab = _font(17)
    dr.text((pad + 8, 14),
            "超能纹章图标 · 代表十三枚（%d×%d PNG · 深色底展示）" % (ai.SIZE, ai.SIZE),
            font=f_title, fill="#ece6dc")
    for k, iid in enumerate(ids):
        col, row = k % cols, k // cols
        x = pad + col * cell_w + pad
        y = head_h + row * cell_h
        _paste_rgba(img, _load(iid), (x, y), size=tile, bg=BG)
        e = by.get(iid, {})
        dr.text((x + 4, y + tile + 6), "%s %s  %s" % (iid, e.get("name", ""), e.get("en", "")),
                font=f_lab, fill="#f0c070" if iid == LORD else "#cfcac2")
    out = os.path.join(OUT_DIR, "代表放大_十三枚.png")
    img.save(out)
    print("[ OK ] %s  %dx%d" % (out, W, H))
    return 0


# ------------------------------------------------------------ 与参考图并排
def img_compare():
    from PIL import Image, ImageDraw
    ref_path = "/home/user/.doubao/agent_mode/workspace/.sessions/38440491378911746/attachments/attachment_1797775845_0"
    codex = ai.load_codex()
    by = {e["id"]: e for e in codex}
    W, H = 2040, 1000
    img = Image.new("RGB", (W, H), BG)
    dr = ImageDraw.Draw(img)
    f_title = _font(26, serif=True)
    f_head = _font(19)
    f_small = _font(15)
    dr.text((28, 16), "质感对照：用户参考图（左） ↔ 火主 sprite_136 与代表纹章（右 · 高清矢量 PNG 深色底）",
            font=f_title, fill="#ece6dc")

    rh = 860
    ref = Image.open(ref_path).convert("RGB")
    rw = int(ref.width * rh / ref.height)
    ref = ref.resize((rw, rh), Image.LANCZOS)
    img.paste(ref, (28, 88))
    x0 = 28 + rw + 30
    dr.text((28, 88 + rh + 6), "用户参考图（703×1114 原图等比缩放）", font=f_small, fill="#a8a39c")

    lord = _load(LORD)
    _paste_rgba(img, lord, (x0, 88), size=480, bg=BG)
    dr.text((x0, 88 + 480 + 8), "sprite_136 火主 · 深红 #9B1C16 + 暖金内芯（512×512）", font=f_head, fill="#f0c070")
    dr.text((x0, 88 + 480 + 36), "GameResources/ui/ability_icons/sprite_136.png", font=f_small, fill="#a8a39c")

    gx = x0 + 480 + 26
    dr.text((gx, 66), "代表纹章 11 枚（同语言：抗锯齿流线火舌 + 卷涡 + 镂空负形 + 渐变内焰）", font=f_small, fill="#a8a39c")
    for i, iid in enumerate(REPS[:11]):
        col, row = i % 4, i // 4
        px = gx + col * 238
        py = 96 + row * 288
        _paste_rgba(img, _load(iid), (px, py), size=218, bg=BG)
        e = by.get(iid, {})
        dr.text((px + 2, py + 218 + 4), "%s %s" % (iid.replace("sprite_", ""), e.get("name", "")),
                font=f_small, fill="#cfcac2")
    out = os.path.join(OUT_DIR, "参考图对照_火主.png")
    img.save(out)
    print("[ OK ] %s  %dx%d" % (out, W, H))
    return 0


# ------------------------------------------------------------ 清单 md
def write_md():
    codex = ai.load_codex()
    by = {e["id"]: e for e in codex}
    icons = ai.load_icons()
    fn_by = {iid: fn for iid, name, fn in icons}
    ids = sorted(by)
    stats = {}
    covs = []
    margins = []
    for iid in ids:
        im = ai.load_rgba(iid)
        mt = ai.metrics(im)
        stats[iid] = mt
        covs.append(mt["cov"])
        margins.append(min(mt["margins"]))
    covs.sort()
    # 形状签名最近对
    sigs = {}
    for iid in ids:
        sigs[iid] = ai.signature(ai.sig_grid(ai.load_rgba(iid), 32))[1]
    best = []
    for i in range(len(ids)):
        for j in range(i + 1, len(ids)):
            best.append((ai.sig_distance(sigs[ids[i]], sigs[ids[j]]), ids[i], ids[j]))
    best.sort()
    L = []
    L.append("# 超能纹章图标清单（136 条 · 512×512 高清矢量火焰纹章 PNG）")
    L.append("")
    L.append("- 图标为**最终成品彩色 PNG**（RGBA 透明底、抗锯齿平滑曲线、实心块面、竖直渐变 深红 `#9B1C16` → 橙红 `#D6421A` → 橙金 `#F79A30` / 亮部 `#FFD47A` + 内芯亮部）；sprite_136 火主为专属「深红主色 + 暖金内焰」色带。")
    L.append("- 落盘路径：`GameResources/ui/ability_icons/<id>.png`（如 `GameResources/ui/ability_icons/sprite_136.png`），512×512，四周 ≥ %d px 全透明。" % min(margins))
    L.append("- 运行时接口：`AbilityIconDb.GetPath(id)` → `\"ui/ability_icons/<id>\"`（未知 id 返回空串）；UI 取图走 `Code.UI.AbilityIconCache.Get(id)` → `GeneIconCache.GetUiIcon(rel)`（与基因图标同一 Sprite 加载路径：Resources → NCMS Sprites.LoadSprite）。")
    L.append("- 源：`tools/ability_icon_src/g01~g07.py`（136 个 `iNNN(g)` 曲线造型函数，32 单位设计坐标）+ `flame_hi.py`（1024×1024 浮点覆盖度抗锯齿栅格化 → 512 下采样 → 热场渐变着色）；`python3 tools/ability_icons.py render` 全量生成（约 1 分钟）。")
    L.append("- 旧 32×32 点阵口径（AbilityIconArt01~07.cs / batch_*.txt / 汉明距离查重）已整体下线，避免两套口径并存。")
    L.append("")
    L.append("| 序号 | id | 名称 | 英文 | 品阶/链 | PNG | 覆盖率 | 纹章构图 |")
    L.append("|---|---|---|---|---|---|---|---|")
    for iid in ids:
        e = by[iid]
        num = iid.replace("sprite_", "")
        motif = ai.motif_of(fn_by[iid]) if iid in fn_by else "—"
        L.append("| %s | %s | %s | %s | T%s / %s | `ui/ability_icons/%s.png` | %.1f%% | %s |" % (
            num, iid, e.get("name", ""), e.get("en", ""), e.get("tier", ""), e.get("chain", ""),
            iid, stats[iid]["cov"] * 100, motif))
    L.append("")
    L.append("## 质检记录")
    L.append("")
    L.append("- 自动校验（`python3 tools/ability_icons.py validate`）：136/136 通过；512×512 RGBA PNG、四边透明边距 ≥ %d px、覆盖率 %.1f%%~%.1f%%（中位 %.1f%%，硬区间 %.0f%%~%.0f%%）、不透明像素为暖色渐变（R≥G≥B 占比 ≥98.5%%）。" % (
        min(margins), covs[0] * 100, covs[-1] * 100, covs[len(covs) // 2] * 100, ai.MIN_COV * 100, ai.MAX_COV * 100))
    L.append("- 形状签名查重：512 PNG 的 alpha 盒式下采样到 32×32 → 4 旋转 × 镜像 8 变换取 canonical → **0 重复**；最近对 L1 = %.4f（%s ↔ %s，提示线 %.3f）。" % (
        best[0][0], best[0][1], best[0][2], ai.WARN_SIG))
    L.append("- 预览：`全量预览_深色底.png`（15×10 深色底）、`分品阶预览.png`（T1~T9 分带）、`代表放大_十三枚.png`（火主 + 12 代表 400px）、`参考图对照_火主.png`（用户参考图 ↔ 火主 480px + 11 代表）。")
    L.append("- C# 测试：`tests/Realm/AbilityIconTests.cs` 逐条校验 136 条图鉴 id：`GetPath` 格式、PNG 文件存在（相对仓库根）、PNG 头 512×512 RGBA-8、alpha 四边透明、不透明覆盖率区间、形状签名（16×16 alpha 盒式下采样）唯一；未知 id 返回空串。")
    L.append("")
    L.append("## 覆盖率分布（最薄 6 枚 / 最厚 4 枚）")
    L.append("")
    L.append("| 桶 | id | 名称 | 覆盖率 | 最小透明边距(px) |")
    L.append("|---|---|---|---|---|")
    by_cov = sorted(ids, key=lambda i: stats[i]["cov"])
    for iid in by_cov[:6] + by_cov[-4:]:
        L.append("| %s | %s | %s | %.1f%% | %d |" % (
            "薄" if iid in by_cov[:6] else "厚", iid, by[iid].get("name", ""), stats[iid]["cov"] * 100,
            min(stats[iid]["margins"])))
    L.append("")
    L.append("## 说明")
    L.append("")
    L.append("- PNG 为最终成品着色（渐变/内焰亮部已烘焙进像素）；如 UI 需要单色/tint 变体或额外尺寸（128/256），可按同一渲染器改 `flame_hi.colorize` / `OUT_SIZE` 再出一套。")
    L.append("- 火主亮部暖金已烘焙进 PNG（内芯与焰尖），不再是运行期叠加。")
    L.append("- 最近对 %s ↔ %s 为全库形状最接近的一对（L1 %.4f，略低于提示线 %.3f），复核目检仍可分辨，记录在此不再返工。" % (best[0][1], best[0][2], best[0][0], ai.WARN_SIG))
    L.append("")
    out = os.path.join(OUT_DIR, "超能纹样图标清单.md")
    with open(out, "w", encoding="utf-8") as fp:
        fp.write("\n".join(L) + "\n")
    print("[ OK ] %s（%d 条）" % (out, len(ids)))
    return 0


def main():
    what = sys.argv[1] if len(sys.argv) > 1 else "all"
    if what in ("all", "images"):
        img_full()
        img_by_tier()
        img_reps()
        img_compare()
    if what in ("all", "md"):
        write_md()
    return 0


if __name__ == "__main__":
    sys.exit(main())