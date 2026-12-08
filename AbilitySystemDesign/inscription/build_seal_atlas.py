# -*- coding: utf-8 -*-
"""
#453 小篆离线图集/映射表生成器（开发侧，路线 A）
- 崇羲 OTF 仅在开发/预览侧用于栅格化，留在临时目录，不入库、不内联、不随模组分发。
- 对全量铭文用字做「直连 → opencc s2t 繁体 → 人工异体/本字回退」分级解析，
  输出映射表 JSON 与分级统计；真无篆形字回退原字体，不类推造篆形。
- 本脚本不生成字体文件、不抽取轮廓；位图栅格化属格式转换（见 seal_script_feasibility.md §4）。
"""
import json, os, sys
from collections import Counter
from fontTools.ttLib import TTFont
from PIL import Image, ImageFont, ImageDraw
import opencc

GLYPH_PX = 64  # 单字网格边长（开发侧规格，实机接入时可调）

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
TABLE = os.path.join(HERE, "inscription_table.json")
SEAL_FONT = os.environ.get("CHONGXI_SEAL_FONT", "")  # 崇羲篆体 OTF 仅开发侧底本，路径经环境变量提供，不入库
OUT_DIR = os.path.join(HERE, "seal_atlas")
MAP_OUT = os.path.join(OUT_DIR, "seal_map.json")
STAT_OUT = os.path.join(OUT_DIR, "seal_stats.json")

# 人工异体 / 本字回退（考据见 seal_script_feasibility.md §3.1）
ALT = {"为": "為", "众": "眾", "伪": "偽", "污": "汙",
       "烬": "㶳", "着": "著", "攒": "欑"}


def load_cmap(path):
    f = TTFont(path)
    cmap = set()
    for t in f["cmap"].tables:
        cmap |= set(t.cmap.keys())
    return cmap


def resolve_factory(cmap, cc):
    def resolve(c):
        if ord(c) in cmap:
            return c, "direct"
        t = cc.convert(c)
        if ord(t) in cmap:
            return t, "s2t"
        if c in ALT and ord(ALT[c]) in cmap:
            return ALT[c], "alt"
        return None, "none"
    return resolve


def render_glyph(font, ch, size=GLYPH_PX):
    """渲染单字为透明 RGBA 位图（裁紧后居中到 size 网格）；字形不可用返回 None。"""
    big = 128
    img = Image.new("RGBA", (big, big), (0, 0, 0, 0))
    dr = ImageDraw.Draw(img)
    dr.text((big / 2, big / 2), ch, font=font, fill=(255, 255, 255, 255), anchor="mm")
    bbox = img.getbbox()
    if not bbox:
        return None
    glyph = img.crop(bbox)
    gw, gh = glyph.size
    scale = (size - 14) / max(gw, gh)
    glyph = glyph.resize((max(1, round(gw * scale)), max(1, round(gh * scale))), Image.LANCZOS)
    out = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    out.paste(glyph, ((size - glyph.width) // 2, (size - glyph.height) // 2), glyph)
    return out


def main():
    if not SEAL_FONT or not os.path.exists(SEAL_FONT):
        sys.exit("未配置 CHONGXI_SEAL_FONT 环境变量（崇羲 OTF 开发侧底本，不入库）")
    d = json.load(open(TABLE, encoding="utf-8"))
    entries = d["entries"]
    cc = opencc.OpenCC("s2t")
    cmap = load_cmap(SEAL_FONT)
    resolve = resolve_factory(cmap, cc)

    # 全量铭文用字（简体 key），按频次
    freq = Counter()
    for e in entries:
        for ch in e.get("inscriptionZh", ""):
            if "\u4e00" <= ch <= "\u9fff":
                freq[ch] += 1

    seal_map = {}
    lv_counter = Counter()
    missing = []
    for ch in sorted(freq):
        glyph, lv = resolve(ch)
        lv_counter[lv] += 1
        if glyph is None:
            missing.append(ch)
            seal_map[ch] = {"glyph": None, "fb": ch, "lv": lv, "freq": freq[ch]}
        else:
            seal_map[ch] = {"glyph": glyph, "fb": None, "lv": lv, "freq": freq[ch]}

    os.makedirs(OUT_DIR, exist_ok=True)
    glyph_dir = os.path.join(OUT_DIR, "glyphs")
    os.makedirs(glyph_dir, exist_ok=True)
    seal_font = ImageFont.truetype(SEAL_FONT, 72)
    total_bytes = 0
    rendered = 0
    for ch, info in seal_map.items():
        if info["glyph"] is None:
            continue
        im = render_glyph(seal_font, info["glyph"])
        if im is None:
            lv_counter[info["lv"]] -= 1
            info["glyph"] = None
            info["fb"] = ch
            info["lv"] = "none"
            lv_counter["none"] += 1
            continue
        p = os.path.join(glyph_dir, f"{ch}.png")
        im.save(p, format="PNG", optimize=True)
        total_bytes += os.path.getsize(p)
        rendered += 1

    missing = [ch for ch, info in seal_map.items() if info["lv"] == "none"]
    covered = len(seal_map) - len(missing)
    stats = {
        "total_unique": len(freq),
        "level_counts": dict(lv_counter),
        "missing": missing,
        "missing_freq": {ch: freq[ch] for ch in missing},
        "covered": covered,
        "glyph_px": GLYPH_PX,
        "rendered": rendered,
        "glyph_dir_bytes": total_bytes,
        "glyph_dir_kb": round(total_bytes / 1024, 1),
    }
    json.dump(seal_map, open(MAP_OUT, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    json.dump(stats, open(STAT_OUT, "w", encoding="utf-8"), ensure_ascii=False, indent=1)

    print("去重汉字:", stats["total_unique"])
    print("分级:", dict(lv_counter))
    print("覆盖:", covered, "/", stats["total_unique"])
    print("缺字:", "".join(missing), stats["missing_freq"])
    print(f"位图: {rendered} 张, {stats['glyph_dir_kb']} KB, 网格 {GLYPH_PX}px")
    print("map ->", MAP_OUT)
    print("stat ->", STAT_OUT)


if __name__ == "__main__":
    main()
