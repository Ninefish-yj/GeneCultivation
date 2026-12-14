"""19 条火系技巧合集页构建器。

输入：
- verification/ability/tech_roster.json（名称/律/阶/现象）
- out/check19.json（check_all19.py 产出的自检与去重数据）
- 各条帧目录（见 check_all19.py 的约定）
输出：
- verification/assets/all19/<id>.gif（loop=0 原生分辨率）
- verification/assets/all19_board.png（19 条对照拼板，每行一条 × 8 格时间轴）
- verification/assets/all19_urls.json（素材托管地址回填）
- verification/techniques19.html（单文件页面，由 templates/all19_template.tpl 填充）
"""
import glob
import json
import os
import shutil
import subprocess

from PIL import Image, ImageDraw, ImageFont

from check_all19 import BATCH, SAMPLE, frame_dir, roster_order

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ASSETS = os.path.join(REPO, "verification", "assets", "all19")
URLS = os.path.join(REPO, "verification", "assets", "all19_urls.json")
TPL = os.path.join(REPO, "verification", "templates", "all19_template.tpl")
OUT = os.path.join(REPO, "verification", "techniques19.html")


def encode_gif(sid):
    pattern = os.path.join(frame_dir(sid), "f%04d.ppm")
    os.makedirs(ASSETS, exist_ok=True)
    out = os.path.join(ASSETS, sid + ".gif")
    subprocess.run(
        ["ffmpeg", "-y", "-loglevel", "error", "-framerate", "30", "-i", pattern,
         "-filter_complex",
         "[0:v]palettegen=stats_mode=single:max_colors=256[pal];"
         "[0:v][pal]paletteuse=dither=none:new=1",
         "-loop", "0", out],
        check=True, capture_output=True)
    return out


def _label_font(size):
    for p in ("/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc",
              "/usr/share/fonts/opentype/noto/NotoSansCJK-Black.ttc",
              "/usr/share/fonts/truetype/arphic/uming.ttc"):
        if os.path.exists(p):
            try:
                return ImageFont.truetype(p, size)
            except OSError:
                pass
    return ImageFont.load_default()


def build_board(items):
    """19 行对照拼板：每行 8 格等分时间轴，左侧写「中文名（id）」。"""
    rows = []
    cell = 132
    font = _label_font(19)
    font_small = _label_font(13)
    label_w = 132
    for it in items:
        fs = sorted(glob.glob(os.path.join(frame_dir(it["id"]), "f*.ppm")))
        picks = [fs[int(round((len(fs) - 1) * k / 7.0))] for k in range(8)]
        cells = []
        for p in picks:
            im = Image.open(p).convert("RGB")
            im.thumbnail((cell, cell), Image.Resampling.NEAREST)
            c = Image.new("RGB", (cell, cell), (0, 0, 0))
            c.paste(im, ((cell - im.width) // 2, (cell - im.height) // 2))
            cells.append(c)
        row = Image.new("RGB", (label_w + cell * 8, cell), (18, 14, 12))
        for i, c in enumerate(cells):
            row.paste(c, (label_w + i * cell, 0))
        d = ImageDraw.Draw(row)
        d.text((10, 40), it["name"], fill=(255, 176, 90), font=font)
        d.text((10, 66), it["id"] + " · " + it["kind"], fill=(150, 120, 105), font=font_small)
        rows.append((it, row))

    W = max(r.width for _, r in rows)
    H = sum(r.height for _, r in rows)
    board = Image.new("RGB", (W, H), (12, 8, 6))
    y = 0
    for it, r in rows:
        board.paste(r, (0, y))
        y += r.height
    path = os.path.join(ASSETS, "all19_board.png")
    board.save(path)
    return path


def asset(name):
    if os.path.exists(URLS):
        m = json.load(open(URLS))
        if m.get(name):
            return m[name]
    return "assets/all19/" + name


def main():
    items = roster_order()
    chk = json.load(open(os.path.join(REPO, "out", "check19.json")))
    stats, dedup = chk["stats"], chk["dedup"]

    for it in items:
        encode_gif(it["id"])
    board = build_board(items)
    print("board", board, Image.open(board).size)

    # 按律分组
    groups = {}
    for it in items:
        groups.setdefault(it["law"], []).append(it)

    card_tpl = """
      <article class="card">
        <header><h3>{name}<span class="en">{en}</span></h3></header>
        <p class="tags"><span class="chip kind">{kind}</span><span class="chip">{pattern}</span><span class="chip">阶 {tier}</span><span class="chip">{role}</span></p>
        <p class="ph">{phenomenon}</p>
        <div class="stage"><img src="{gif}" alt="{name}"></div>
        <p class="meta">{w}×{h} · {sec}s · {frames} 帧 · {dens} 密度</p>
      </article>"""

    secs = []
    for law, its in groups.items():
        cards = []
        for it in its:
            s = stats.get(it["id"], {})
            n, fps = s.get("frames", 0), 30
            cards.append(card_tpl.format(
                name=it["name"], en=it["nameEn"], kind=it["kind"], pattern=it["pattern"],
                tier=it["tier"], role=it["role"], phenomenon=it["phenomenon"],
                gif=asset(it["id"] + ".gif"), w=s.get("w", "?"), h=s.get("h", "?"),
                sec=round(n / fps, 2), frames=n, dens=s.get("dens_med", "?")))
        secs.append("<h2 class='law'>%s<span class='cnt'>%d 条</span></h2>\n<div class='grid'>%s\n</div>"
                    % (law, len(its), "".join(cards)))

    rows = []
    for it in items:
        s = stats.get(it["id"], {})
        rows.append("<tr><td>%s</td><td>%s</td><td>%d</td><td>%d/%d/%d</td><td>%.4f</td><td>%d</td><td>%d</td></tr>"
                    % (it["name"], "%d×%d" % (s.get("w", 0), s.get("h", 0)), s.get("frames", 0),
                       s.get("px_min", 0), s.get("px_med", 0), s.get("px_max", 0),
                       s.get("dens_med", 0), s.get("blue_px", 0), len(s.get("interior_gaps", []))))

    worst = chk["worst"]
    prow = []
    for c, a, b in worst:
        r = dedup.get("%s|%s" % (a, b)) or dedup.get("%s|%s" % (b, a)) or {}
        prow.append("<tr><td>%s × %s</td><td>%.3f</td><td>%.3f / %.3f</td><td>%.3f / %.3f</td></tr>"
                    % (a, b, c, r.get("bbox_mean", 0), r.get("bbox_max", 0),
                       r.get("canvas_mean", 0), r.get("canvas_max", 0)))

    html = (open(TPL, encoding="utf-8").read()
            .replace("{{BOARD}}", asset("all19_board.png"))
            .replace("{{SECTIONS}}", "\n".join(secs))
            .replace("{{STATS}}", "\n".join("    " + r for r in rows))
            .replace("{{PAIRS}}", "\n".join("    " + r for r in prow))
            .replace("{{COUNT}}", str(len(items))))
    open(OUT, "w", encoding="utf-8").write(html)
    print(OUT, round(len(html.encode("utf-8")) / 1024.0, 1), "KiB", "| cards:", len(items))


if __name__ == "__main__":
    main()