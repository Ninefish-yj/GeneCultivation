#!/usr/bin/env python3
# -*- coding: utf-8 -*-
# ============================================================
# 超能纹样图标工坊（纯开发工具，不参与构建/打包）
#
# 源文件：verification/ability_icons/src/batch_*.txt
#   @@@ <abilityId> <名称>
#   N 行 ASCII 点阵（N = AbilityIconDb.IconSize，当前 32），每行严格 N 字符，
#   '#' = 实心笔画，'.' = 留白。点阵由 tools/ability_icon_src/build.py 的火焰纹章
#   源脚本（flame_kit 贝塞尔火舌/卷涡/刻刀）生成。
#
# 用法：
#   python tools/ability_icons.py validate [src/batch_01.txt ...]
#       尺寸 / 字符 / 边距 / 墨量 / 连通性 / 旋转镜像查重 / 与图鉴 id 对齐
#   python tools/ability_icons.py gen
#       由 src/batch_*.txt 生成 Code/Realm/AbilityCodex/AbilityIconArt*.cs（单文件 ≤800 行）
#   python tools/ability_icons.py render [--out x.png] [--white] [--ids ...] [--cols 15] [--scale 4]
#       渲染网格预览（按条目 Rgb 着色，火主等专属强调色见 AbilityIconDb.TintMap；--white 为纯白单色版）
#   python tools/ability_icons.py stats
#       汇总墨量分布、最小汉明距离（查重）等
# ============================================================
import glob
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC_DIR = os.path.join(ROOT, "verification", "ability_icons", "src")
ART_DIR = os.path.join(ROOT, "Code", "Realm", "AbilityCodex")
CODEX_GLOB = os.path.join(ART_DIR, "AbilityCodexData*.cs")
DB_PATH = os.path.join(ART_DIR, "AbilityIconDb.cs")


def _detect_size():
    """点阵边长以 AbilityIconDb.IconSize 为唯一口径。"""
    try:
        s = open(DB_PATH, encoding="utf-8").read()
        m = re.search(r"IconSize\s*=\s*(\d+)", s)
        if m:
            return int(m.group(1))
    except OSError:
        pass
    return 32


def _detect_tints():
    """读取 AbilityIconDb.TintMap（每图标专属强调色；0/缺省=沿用条目 Rgb）。"""
    out = {}
    try:
        s = open(DB_PATH, encoding="utf-8").read()
    except OSError:
        return out
    m = re.search(r"TintMap\s*=[^{]*\{(.*?)\n\s*\};", s, re.S)
    if not m:
        return out
    for mm in re.finditer(r'\{\s*"(sprite_\d+)"\s*,\s*(0x[0-9A-Fa-f]+|0)u?\s*\}', m.group(1)):
        v = int(mm.group(2), 0)
        if v:
            out[mm.group(1)] = v
    return out


SIZE = _detect_size()
CELLS = SIZE * SIZE
TINTS = _detect_tints()
# 硬门槛（按分辨率折算：32×32=1024 格）
MIN_INK = max(24, round(0.12 * CELLS))   # 至少 12%，防过空看不清
MAX_INK = round(0.50 * CELLS)            # 至多 50%，防糊成实心块
MIN_MAIN_COMP = 0.55                     # 最大连通块占墨量比例
# 软提示
GOOD_INK = (round(0.18 * CELLS), round(0.40 * CELLS))
WARN_MAIN_COMP = 0.72
MIN_HAMMING = max(20, round(0.03 * CELLS))  # 两条纹样过近的提示线（32×32 → 30）
MAX_CHUNK = 20                           # 每个 AbilityIconArtNN.cs 最多枚数（≤800 行）


# ---------------------------------------------------------- 图鉴数据
def _split_args(s, start):
    """从 '(' 之后开始拆 AbilityCodexEntry 的实参，返回 (args, end_idx)。"""
    i = start
    depth = 1
    args = []
    cur = []
    instr = False
    esc = False
    while i < len(s) and depth > 0:
        c = s[i]
        if instr:
            cur.append(c)
            if esc:
                esc = False
            elif c == "\\":
                esc = True
            elif c == '"':
                instr = False
        else:
            if c == '"':
                instr = True
                cur.append(c)
            elif c == "(":
                depth += 1
                cur.append(c)
            elif c == ")":
                depth -= 1
                if depth > 0:
                    cur.append(c)
            elif c == "," and depth == 1:
                args.append("".join(cur).strip())
                cur = []
            else:
                cur.append(c)
        i += 1
    if cur:
        args.append("".join(cur).strip())
    return args, i


def _unq(a):
    a = a.strip()
    if len(a) >= 2 and a[0] == '"' and a[-1] == '"':
        return a[1:-1]
    return a


def load_codex():
    """解析 AbilityCodexData*.cs，返回按 id 升序排列的条目列表。"""
    out = {}
    for f in sorted(glob.glob(CODEX_GLOB)):
        s = open(f, encoding="utf-8").read()
        for m in re.finditer(r"new AbilityCodexEntry\(", s):
            args, _ = _split_args(s, m.end())
            if len(args) < 12:
                continue
            g = lambda k: _unq(args[k]) if len(args) > k else ""
            rgb = args[11].strip().rstrip("uU")
            try:
                rgb_i = int(rgb, 0)
            except ValueError:
                rgb_i = 0xFFFFFF
            out[g(0)] = dict(
                id=g(0), name=g(1), en=g(2),
                tier=int(args[4] or 0),
                effect=args[7].split(".")[-1],
                pattern=args[8].split(".")[-1],
                art=g(9), sec=g(10), rgb=rgb_i,
                mech=g(18) if len(args) > 18 else "",
                chain=g(25) if len(args) > 25 else "",
            )
    return [out[k] for k in sorted(out)]


# ---------------------------------------------------------- 点阵解析
class Icon:
    __slots__ = ("id", "name", "rows", "source", "line")

    def __init__(self, iid, name, rows, source, line):
        self.id = iid
        self.name = name
        self.rows = rows
        self.source = source
        self.line = line

    @property
    def ink(self):
        return sum(r.count("#") for r in self.rows)

    def bitstr(self):
        return "".join("1" if c == "#" else "0" for r in self.rows for c in r)


def parse_file(path):
    icons = []
    cur = None
    with open(path, encoding="utf-8") as f:
        for ln, raw in enumerate(f, 1):
            line = raw.rstrip("\r\n")
            if line.startswith("@@"):
                parts = line.lstrip("@").strip().split(None, 1)
                cur = Icon(parts[0] if parts else "", parts[1] if len(parts) > 1 else "", [], os.path.basename(path), ln)
                icons.append(cur)
                continue
            st = line.strip()
            if st == "":
                continue
            # 点阵行优先于注释判定（行首 '#' 是合法笔画，不是注释）
            if cur is not None and len(st) == SIZE and not (set(st) - set(".#")):
                cur.rows.append(st)
                continue
            if st.startswith("#"):
                continue
            if cur is not None:
                cur.rows.append(st)  # 长度/字符非法的行也收下，交给校验报错
    return icons


def load_all(files=None):
    if not files:
        files = sorted(glob.glob(os.path.join(SRC_DIR, "batch_*.txt")))
    icons = []
    for f in files:
        icons.extend(parse_file(f))
    return icons


# ---------------------------------------------------------- 点阵检查
def _components(rows):
    n = len(rows)
    seen = [[False] * n for _ in range(n)]
    sizes = []
    for r in range(n):
        for c in range(n):
            if rows[r][c] == "#" and not seen[r][c]:
                stack = [(r, c)]
                seen[r][c] = True
                cnt = 0
                while stack:
                    y, x = stack.pop()
                    cnt += 1
                    for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                        ny, nx = y + dy, x + dx
                        if 0 <= ny < n and 0 <= nx < n and not seen[ny][nx] and rows[ny][nx] == "#":
                            seen[ny][nx] = True
                            stack.append((ny, nx))
                sizes.append(cnt)
    sizes.sort(reverse=True)
    return sizes


def _transform_variants(rows):
    n = len(rows)
    m = list(rows)
    out = []
    for _ in range(4):
        out.append(tuple(m))
        out.append(tuple(r[::-1] for r in m))
        # 顺时针 90°
        m = ["".join(m[n - 1 - r][c] for r in range(n)) for c in range(n)]
    return out


def canonical(rows):
    return min(_transform_variants(rows))


def hamming(a, b):
    return sum(1 for x, y in zip(a, b) if x != y)


def check_icon(ic):
    """返回 (errors, warnings)。"""
    errs, warns = [], []
    if len(ic.rows) != SIZE:
        errs.append("行数=%d（应为 %d）" % (len(ic.rows), SIZE))
        return errs, warns
    for i, r in enumerate(ic.rows):
        if len(r) != SIZE:
            errs.append("第 %d 行长度=%d（应为 %d）" % (i + 1, len(r), SIZE))
        bad = set(r) - set(".#")
        if bad:
            errs.append("第 %d 行含非法字符 %r" % (i + 1, "".join(sorted(bad))))
    if errs:
        return errs, warns
    # 边距：四周一圈必须留白
    border = ic.rows[0] + ic.rows[-1] + "".join(r[0] + r[-1] for r in ic.rows)
    if "#" in border:
        errs.append("外圈 1px 未留白（贴边）")
    ink = ic.ink
    if ink < MIN_INK:
        errs.append("墨量=%d 过少（<%d，图标会太空/看不清）" % (ink, MIN_INK))
    elif ink > MAX_INK:
        errs.append("墨量=%d 过多（>%d，会糊成实心块）" % (ink, MAX_INK))
    elif not (GOOD_INK[0] <= ink <= GOOD_INK[1]):
        warns.append("墨量=%d 偏离舒适区间 %d~%d" % (ink, GOOD_INK[0], GOOD_INK[1]))
    comps = _components(ic.rows)
    if not comps:
        errs.append("空图")
        return errs, warns
    main = comps[0] / float(ink)
    if main < MIN_MAIN_COMP:
        errs.append("墨量最集中的连通块仅占 %.0f%%（<%d%%，过碎）" % (main * 100, MIN_MAIN_COMP * 100))
    elif main < WARN_MAIN_COMP:
        warns.append("主连通块占 %.0f%%（偏碎，检查是否散成多点）" % (main * 100))
    if len(comps) > 5:
        warns.append("连通块数=%d（偏多）" % len(comps))
    return errs, warns


def validate(icons, codex=None, require_all=False):
    ok = True
    seen_ids = {}
    for ic in icons:
        errs, warns = check_icon(ic)
        if ic.id in seen_ids:
            errs.append("id 重复（另见 %s:%d）" % (seen_ids[ic.id].source, seen_ids[ic.id].line))
        seen_ids[ic.id] = ic
        for e in errs:
            ok = False
            print("[FAIL] %s %s (%s:%d): %s" % (ic.id, ic.name, ic.source, ic.line, e))
        for w in warns:
            print("[WARN] %s %s: %s" % (ic.id, ic.name, w))
    # 查重（含旋转/镜像的 8 种变换）
    canon = {}
    for ic in icons:
        if len(ic.rows) == SIZE and all(len(r) == SIZE for r in ic.rows):
            k = canonical(ic.rows)
            if k in canon:
                ok = False
                print("[FAIL] 纹样重复(旋转/镜像等价): %s ↔ %s" % (ic.id, canon[k].id))
            else:
                canon[k] = ic
    # 最小汉明距离
    valid = [ic for ic in icons if len(ic.rows) == SIZE and all(len(r) == SIZE for r in ic.rows)]
    best = None
    bits = {ic.id: ic.bitstr() for ic in valid}
    for i in range(len(valid)):
        for j in range(i + 1, len(valid)):
            d = hamming(bits[valid[i].id], bits[valid[j].id])
            if best is None or d < best[0]:
                best = (d, valid[i].id, valid[j].id)
    if best:
        print("[info] 最小汉明距离: %d (%s ↔ %s)" % best)
        if best[0] < MIN_HAMMING:
            print("[WARN] 有两条纹样过于接近（汉明距离 <%d），请加强区分" % MIN_HAMMING)
    if codex is not None:
        codex_ids = set(e["id"] for e in codex)
        for ic in valid:
            if ic.id not in codex_ids:
                ok = False
                print("[FAIL] id 不在图鉴中: %s" % ic.id)
        if require_all:
            missing = sorted(codex_ids - set(bits))
            if missing:
                ok = False
                print("[FAIL] 缺少 %d 条: %s" % (len(missing), ", ".join(missing)))
    inks = sorted(ic.ink for ic in valid)
    if inks:
        print("[info] 图标数=%d 墨量 min/median/max = %d/%d/%d（占比 %.1f%%/%.1f%%/%.1f%%）" % (
            len(valid), inks[0], inks[len(inks) // 2], inks[-1],
            inks[0] * 100.0 / CELLS, inks[len(inks) // 2] * 100.0 / CELLS, inks[-1] * 100.0 / CELLS))
    if ok:
        print("[ OK ] 校验通过：%d 枚（%d×%d）" % (len(valid), SIZE, SIZE))
    return ok


# ---------------------------------------------------------- 生成 C# 点阵数据
def _cs_escape(s):
    return s.replace('"', '\\"')


def gen():
    files = sorted(glob.glob(os.path.join(SRC_DIR, "batch_*.txt")))
    if not files:
        print("[FAIL] 找不到源文件 %s/batch_*.txt" % SRC_DIR)
        return 1
    codex = load_codex()
    by = {e["id"]: e for e in codex}
    all_icons = load_all(files)
    if not validate(all_icons, codex, require_all=True):
        return 1
    # 按 MAX_CHUNK 切块（保持 id 顺序），生成 AbilityIconArt01..NN.cs
    chunks = [all_icons[i:i + MAX_CHUNK] for i in range(0, len(all_icons), MAX_CHUNK)]
    # 清掉旧的生成文件（保留 AbilityIconDb.cs）
    for old in glob.glob(os.path.join(ART_DIR, "AbilityIconArt*.cs")):
        os.remove(old)
    written = []
    for idx, icons in enumerate(chunks, 1):
        b = "AbilityIconArt%02d" % idx
        lines = [
            "// <auto-generated>",
            "// 由 tools/ability_icons.py gen 自 verification/ability_icons/src/batch_*.txt 生成，请勿手改。",
            "// %d×%d 单色火焰纹章点阵：'#' 实心笔画 / '.' 留白；纯数据，无 UnityEngine 依赖。" % (SIZE, SIZE),
            "// </auto-generated>",
            "namespace Code.Realm.AbilityCodex",
            "{",
            "    public static partial class AbilityIconDb",
            "    {",
        ]
        ids = []
        for ic in icons:
            ids.append('"%s"' % ic.id)
        lines.append("        internal static readonly string[] Ids%02d = new string[]" % idx)
        lines.append("        {")
        for k in range(0, len(ids), 8):
            lines.append("            " + ", ".join(ids[k:k + 8]) + ",")
        lines.append("        };")
        lines.append("")
        lines.append("        internal static readonly string[][] Art%02d = new string[][]" % idx)
        lines.append("        {")
        for ic in icons:
            e = by.get(ic.id, {})
            lines.append("            // %s %s %s" % (ic.id, ic.name, e.get("en", "")))
            lines.append("            new string[]")
            lines.append("            {")
            for r in ic.rows:
                lines.append('                "%s",' % _cs_escape(r))
            lines.append("            },")
        lines.append("        };")
        lines.append("    }")
        lines.append("}")
        out = "\n".join(lines) + "\n"
        nlines = out.count("\n")
        if nlines > 800:
            print("[FAIL] %s 行数=%d 超过 800，请减小 MAX_CHUNK" % (b, nlines))
            return 1
        path = os.path.join(ART_DIR, b + ".cs")
        with open(path, "w", encoding="utf-8") as fp:
            fp.write(out)
        written.append((b + ".cs", nlines, len(icons)))
    print("[ OK ] 生成 C# 点阵数据（%d 个文件）：" % len(written))
    for name, n, cnt in written:
        print("   %-26s %4d 行  %d 枚" % (name, n, cnt))
    return 0


# ---------------------------------------------------------- 渲染
def _font(size, bold=True, serif=False):
    from PIL import ImageFont
    if serif:
        p = "/usr/share/fonts/opentype/noto/NotoSerifCJK-Bold.ttc"
    else:
        p = "/usr/share/fonts/opentype/noto/NotoSansCJK-%s.ttc" % ("Bold" if bold else "Regular")
    return ImageFont.truetype(p, size, index=2)  # SC 字面


def _color_of(iid, e, white):
    if white:
        return (245, 245, 240)
    rgb = TINTS.get(iid, 0)
    if not rgb:
        rgb = e.get("rgb", 0xFFFFFF)
    color = ((rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255)
    # 过暗的 Rgb 稍微提亮，保证预览可读
    if max(color) < 90:
        color = tuple(min(255, c + 90) for c in color)
    return color


def render(out_path, white=False, ids=None, cols=15, scale=4, only_icons=None, label=True,
           bg="#15151a", title=None):
    from PIL import Image, ImageDraw
    codex = load_codex()
    by = {e["id"]: e for e in codex}
    icons = only_icons if only_icons is not None else load_all()
    icons = [ic for ic in icons if len(ic.rows) == SIZE and all(len(r) == SIZE for r in ic.rows)]
    icons.sort(key=lambda ic: ic.id)
    if ids:
        wanted = [x.strip() for x in ids.split(",") if x.strip()]
        icons = [ic for ic in icons if ic.id in wanted]
        order = {k: i for i, k in enumerate(wanted)}
        icons.sort(key=lambda ic: order.get(ic.id, 999))
    if not icons:
        print("[FAIL] 无可渲染图标")
        return 1
    rows = (len(icons) + cols - 1) // cols
    pad = 10
    cell_w = SIZE * scale + pad * 2
    label_h = 22 if label else 0
    cell_h = SIZE * scale + label_h + pad * 2
    W = cols * cell_w + pad * 2
    H = rows * cell_h + pad * 2 + 34
    img = Image.new("RGB", (W, H), bg)
    dr = ImageDraw.Draw(img)
    f_title = _font(18, serif=True)
    f_label = _font(13, bold=True)
    title = title or "超能纹样图标 · %s · %d 枚（%d×%d 原尺寸 %d×，网格 %d 列）" % (
        "纯白单色版" if white else "Rgb 着色版", len(icons), SIZE, SIZE, scale, cols)
    dr.text((pad + 4, 12), title, font=f_title, fill="#e8e4dc")
    for i, ic in enumerate(icons):
        cx = pad + (i % cols) * cell_w + cell_w // 2
        cy = 34 + pad + (i // cols) * cell_h + pad
        e = by.get(ic.id, {})
        color = _color_of(ic.id, e, white)
        # 画点阵：先用 1px 小图再缩放，保持像素硬边
        tile = Image.new("RGB", (SIZE, SIZE), bg)
        px = tile.load()
        for y, r in enumerate(ic.rows):
            for x, c in enumerate(r):
                if c == "#":
                    px[x, y] = color
        tile = tile.resize((SIZE * scale, SIZE * scale), Image.NEAREST)
        img.paste(tile, (cx - SIZE * scale // 2, cy))
        if label:
            name = e.get("name", ic.name)
            num = ic.id.replace("sprite_", "")
            txt = "%s %s" % (num, name)
            tw = dr.textlength(txt, font=f_label)
            dr.text((cx - tw / 2, cy + SIZE * scale + 4), txt, font=f_label,
                    fill="#d8d4cc" if white else (230, 228, 222))
    os.makedirs(os.path.dirname(os.path.abspath(out_path)), exist_ok=True)
    img.save(out_path)
    print("[ OK ] %s  %dx%d" % (out_path, W, H))
    return 0


# ---------------------------------------------------------- 入口
def main():
    args = sys.argv[1:]
    if not args or args[0] in ("-h", "--help"):
        print(__doc__ or open(__file__, encoding="utf-8").read().split('"""')[1])
        return 0
    cmd = args[0]
    rest = args[1:]
    if cmd == "validate":
        files = [a for a in rest if not a.startswith("--")]
        if files:
            files = [f if os.path.isabs(f) else os.path.join(ROOT, f) for f in files]
        icons = load_all(files or None)
        codex = load_codex()
        require_all = not files
        return 0 if validate(icons, codex, require_all=require_all) else 1
    if cmd == "stats":
        return 0 if validate(load_all(), load_codex(), require_all=True) else 1
    if cmd == "gen":
        return gen()
    if cmd == "render":
        out = os.path.join(ROOT, "verification", "ability_icons", "预览.png")
        white = False
        ids = None
        cols = 15
        scale = 4
        label = True
        i = 0
        while i < len(rest):
            a = rest[i]
            if a == "--out":
                out = rest[i + 1]; i += 2
            elif a == "--white":
                white = True; i += 1
            elif a == "--ids":
                ids = rest[i + 1]; i += 2
            elif a == "--cols":
                cols = int(rest[i + 1]); i += 2
            elif a == "--scale":
                scale = int(rest[i + 1]); i += 2
            elif a == "--no-label":
                label = False; i += 1
            else:
                i += 1
        return render(out, white=white, ids=ids, cols=cols, scale=scale, label=label)
    print("[FAIL] 未知命令 %s" % cmd)
    return 1


if __name__ == "__main__":
    sys.exit(main())