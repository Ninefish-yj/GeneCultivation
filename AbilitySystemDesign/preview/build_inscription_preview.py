# -*- coding: utf-8 -*-
"""构建领域预览器内联铭文资源（#453 双层字环）。

产物：把 window.INSCRIPTION_DATA（字形图集 + 396 条铭文表）以独立 <script> 块
注入 AbilitySystemDesign/preview/index.html 的 PREVIEW_DATA 之前，可重复执行（幂等）。

口径来源（不在预览器里另立规矩）：
  Code/Data/InscriptionRegistry.cs        —— 条目 Num/Name/Zh/Runes 与 TryResolve
  Code/Combat/Fx/Inscription/InscriptionRingLayout.cs —— 取字规则（外环只取 CJK、内环去空白）
  Code/Combat/Fx/Inscription/SealGlyphCache.cs        —— u{4位大写码点}.png / r{4位大写码点}.png
  GeneCultivation/GameResources/seal/                 —— 64×64 白色笔画 + alpha 位图

图集：64px 格、32 列、1-bit（alpha 二值化后转 L），外环小篆在前、内环卢恩在后，
索引 = 字符在 sealChars / runeChars 中的位置，前端 indexOf 取格，避免额外映射表。
"""
import base64
import io
import json
import math
import os
import re

from PIL import Image

import pseudo_seal

HERE = os.path.dirname(os.path.abspath(__file__))
MOD = os.path.abspath(os.path.join(HERE, "..", ".."))          # GeneCultivation/
REPO = os.path.abspath(os.path.join(MOD, ".."))                # 仓库根
REG = os.path.join(MOD, "Code", "Data", "InscriptionRegistry.cs")
SEAL = os.path.join(MOD, "GameResources", "seal")
HTML = os.path.join(HERE, "index.html")

CELL, COLS, THRESH = 64, 32, 110
BEGIN, END = "<!-- INS_GLYPH_BEGIN -->", "<!-- INS_GLYPH_END -->"

ADD_RE = re.compile(r'Add\("(\d{3})",\s*"([^"]*)",\s*"([^"]*)",\s*"([^"]*)",\s*"([^"]*)"\);')


def load_rows():
    src = open(REG, encoding="utf-8").read()
    rows = ADD_RE.findall(src)
    if not rows:
        raise SystemExit("未解析到 InscriptionRegistry 条目")
    return rows


def cjk_only(text):
    return "".join(ch for ch in text if "\u4e00" <= ch <= "\u9fff")


def runes_only(text):
    return "".join(ch for ch in text if not ch.isspace())


def build_atlas(seal_chars, rune_chars, have):
    chars = list(seal_chars) + list(rune_chars)
    rows = math.ceil(len(chars) / COLS)
    atlas = Image.new("L", (COLS * CELL, rows * CELL), 0)
    pseudo = []
    for i, ch in enumerate(chars):
        prefix = "u" if i < len(seal_chars) else "r"
        key = prefix + ("%04X" % ord(ch))
        if key in have:
            alpha = Image.open(os.path.join(SEAL, key + ".png")).convert("RGBA").split()[3]
        else:
            # 缺位图（孢 / 憋 / 辘）：伪小篆兜底，占原字位不空档；权重对齐真篆统计口径
            alpha = pseudo_seal.make_pseudo_glyph(ch)
            pseudo.append(ch)
        if alpha.size != (CELL, CELL):
            alpha = alpha.resize((CELL, CELL), Image.LANCZOS)
        atlas.paste(alpha, ((i % COLS) * CELL, (i // COLS) * CELL))
    bits = atlas.point(lambda v: 255 if v >= THRESH else 0)
    # 必须落成 LA（白字 + alpha 掩膜）：纯 1-bit L 的 alpha 恒为 255，
    # 前端 'source-in' 上色会把整格涂成实心方块（字形笔画信息只存在于 alpha）。
    out = Image.merge("LA", (Image.new("L", bits.size, 255), bits))
    buf = io.BytesIO()
    out.save(buf, "PNG", optimize=True, compress_level=9)
    return buf.getvalue(), pseudo, rows


def js_str(text):
    return json.dumps(text, ensure_ascii=False)


def build_payload(rows, data_uri, seal_chars, rune_chars, pseudo):
    table = {}
    for num, _name, _en, zh, runes in rows:
        table[num] = [cjk_only(zh), runes_only(runes)]
    parts = [
        BEGIN,
        "<script>",
        "/* ===== #453 领域双层字环（外环小篆 / 内环卢恩）内联资源，由 inscription 生成脚本产出，勿手改 ===== */",
        "window.INSCRIPTION_DATA = {",
        "  cell: %d, cols: %d, sealCount: %d," % (CELL, COLS, len(seal_chars)),
        "  sealChars: %s," % js_str(seal_chars),
        "  runeChars: %s," % js_str(rune_chars),
        "  pseudo: %s," % js_str("".join(pseudo)),
        "  atlas: %s," % js_str(data_uri),
        "  table: %s" % json.dumps(table, ensure_ascii=False, separators=(",", ":")),
        "};",
        "</script>",
        END,
        "",
        "",
    ]
    return "\n".join(parts)


def inject(block):
    html = open(HTML, encoding="utf-8").read()
    if BEGIN in html and END in html:
        a = html.index(BEGIN)
        b = html.index(END) + len(END)
        new = html[:a] + block[: block.rindex(END) + len(END)] + html[b:]
    else:
        anchor = "\n<script>\n/* ===== 全局 1188 段数据"
        i = html.index(anchor)
        new = html[:i] + "\n" + block + html[i:]
    with open(HTML, "w", encoding="utf-8", newline="\n") as f:
        f.write(new)


def main():
    rows = load_rows()
    have = set(os.path.splitext(f)[0] for f in os.listdir(SEAL))
    seal_set, rune_set = set(), set()
    for _num, _name, _en, zh, runes in rows:
        seal_set.update(cjk_only(zh))
        rune_set.update(runes_only(runes))
    # 图集顺序固定：码点序，和前端 indexOf 一一对应
    seal_chars = "".join(sorted(seal_set))
    rune_chars = "".join(sorted(rune_set))

    png, pseudo, rows_used = build_atlas(seal_chars, rune_chars, have)
    data_uri = "data:image/png;base64," + base64.b64encode(png).decode("ascii")
    block = build_payload(rows, data_uri, seal_chars, rune_chars, pseudo)
    inject(block)
    print("条目 %d / 小篆字 %d / 卢恩字 %d / 图集格 %d 行 %d / 伪篆兜底 %d %s"
          % (len(rows), len(seal_chars), len(rune_chars), rows_used, COLS, len(pseudo), "".join(pseudo)))
    print("图集 PNG %.1fKB，内联 base64 %.1fKB，注入块 %.1fKB"
          % (len(png) / 1024, len(data_uri) / 1024, len(block.encode("utf-8")) / 1024))


if __name__ == "__main__":
    main()
