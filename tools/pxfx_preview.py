#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""PixelFx 预览页生成：把一批特效的 PPM 出帧打包成自包含 HTML（素材全部 base64 内联）。

清单 JSON 格式：
[
  {"class": "ice", "title": "冰", "effects": [
      {"id": "ice-crystal", "name": "冰晶", "dir": "/abs/out/ice-crystal", "fps": 30, "bg": "ground"}
  ]}
]

用法：python3 tools/pxfx_preview.py --manifest m.json --out preview.html --title "PixelFx 移植预览"
"""
import argparse
import base64
import io
import json
import os

from PIL import Image


def pack_frames(frames_dir, scale=1):
    names = sorted(n for n in os.listdir(frames_dir) if n.startswith("f") and n.endswith(".ppm"))
    if not names:
        raise SystemExit("no frames: " + frames_dir)
    tiles = []
    for n in names:
        with open(os.path.join(frames_dir, n), "rb") as fh:
            data = fh.read()
        parts = data.split(b"\n", 3)
        w, h = [int(t) for t in parts[1].split()]
        img = Image.frombytes("RGB", (w, h), parts[3][: w * h * 3])
        tiles.append(img)
    w, h = tiles[0].size
    cols = min(len(tiles), max(1, int(round((len(tiles) * 1.0) ** 0.5 * 1.6))))
    rows = (len(tiles) + cols - 1) // cols
    sheet = Image.new("RGB", (cols * w, rows * h), (0, 0, 0))
    for i, t in enumerate(tiles):
        sheet.paste(t, ((i % cols) * w, (i // cols) * h))
    buf = io.BytesIO()
    # 像素图颜色数有限，量化成 64 色调色板 PNG，体积约为直存 RGB 的三分之一
    sheet.quantize(colors=64, method=Image.MEDIANCUT).save(buf, "PNG", optimize=True)
    return {
        "w": w, "h": h, "cols": cols, "n": len(tiles),
        "data": "data:image/png;base64," + base64.b64encode(buf.getvalue()).decode("ascii"),
    }


HTML = """<!DOCTYPE html>
<html lang="zh-CN">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>__TITLE__</title>
<style>
  :root {{ color-scheme: dark; }}
  * {{ box-sizing: border-box; }}
  body {{ margin: 0; background: #0b0a10; color: #e8e6f2;
         font-family: "Noto Sans SC", "PingFang SC", "Microsoft YaHei", system-ui, sans-serif; }}
  header {{ position: sticky; top: 0; z-index: 9; backdrop-filter: blur(8px);
           background: rgba(11,10,16,.86); border-bottom: 1px solid #241f31; padding: 14px 20px; }}
  h1 {{ margin: 0; font-size: 18px; letter-spacing: .06em; }}
  header p {{ margin: 6px 0 0; font-size: 12px; color: #8b86a3; }}
  nav {{ margin-top: 10px; display: flex; flex-wrap: wrap; gap: 6px; }}
  nav a {{ font-size: 12px; color: #b9b2d8; text-decoration: none; padding: 3px 9px;
          border: 1px solid #2b2440; border-radius: 999px; background: #14101f; }}
  nav a:hover {{ color: #fff; border-color: #6a54a8; }}
  main {{ padding: 18px 20px 60px; }}
  section {{ margin-bottom: 34px; }}
  h2 {{ font-size: 15px; margin: 0 0 4px; color: #cfc6f5; }}
  .cnt {{ font-size: 12px; color: #77718f; margin: 0 0 14px; }}
  .grid {{ display: grid; gap: 12px; grid-template-columns: repeat(auto-fill, minmax(240px, 1fr)); }}
  .card {{ background: #12101c; border: 1px solid #262038; border-radius: 10px; padding: 10px; }}
  .card .meta {{ display: flex; justify-content: space-between; align-items: baseline; gap: 8px;
                font-size: 12px; margin-bottom: 8px; }}
  .card .meta b {{ font-size: 13px; color: #efecff; font-weight: 600; }}
  .card .meta i {{ font-style: normal; color: #7b7595; font-family: ui-monospace, monospace; }}
  canvas {{ display: block; width: 100%; height: auto; image-rendering: pixelated;
            background: #0e0c15; border-radius: 6px; }}
  footer {{ padding: 22px 20px 40px; border-top: 1px solid #241f31; color: #6f6987; font-size: 12px;
            line-height: 1.9; }}
  footer b {{ color: #9b93bb; font-weight: 600; }}
</style>
</head>
<body>
<header>
  <h1>__TITLE__</h1>
  <p>__SUBTITLE__</p>
  <nav>__NAV__</nav>
</header>
<main>__SECTIONS__</main>
<footer>
  <p><b>素材来源与许可</b>：本页所有特效为 <b>pixelfx</b> 的 C# 移植实现（逐函数对照上游 JS 源码重写，非直接搬运）。
  上游 <b>pixelfx</b> 采用 MIT 许可，© 2026 Patch、© 2026 Hugo Duprez；其 sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez。</p>
  <p>预览帧由离线渲染器 <i>tools/pxfx-render</i> 直接烘出，未开 Unity，未使用任何外部构建工具。</p>
</footer>
<script>
const SHEETS = __DATA__;
function play(card, s) {
  const cv = card.querySelector("canvas");
  const ctx = cv.getContext("2d");
  const img = new Image();
  img.onload = () => {
    const scale = Math.max(1, Math.floor(cv.clientWidth / s.w));
    cv.width = s.w * scale;
    cv.height = s.h * scale;
    cv.style.aspectRatio = s.w + " / " + s.h;
    const fw = s.w * scale, fh = s.h * scale;
    let i = 0, acc = 0, last = performance.now(), carry = 0;
    const step = 1000 / s.fps;
    function tick(now) {
      const dt = now - last;
      last = now;
      acc += dt;
      while (acc >= step) { acc -= step; i = (i + 1) % s.n; }
      const col = i % s.cols, row = Math.floor(i / s.cols);
      ctx.clearRect(0, 0, cv.width, cv.height);
      ctx.drawImage(img, col * s.w, row * s.h, s.w, s.h, 0, 0, fw, fh);
      requestAnimationFrame(tick);
    }
    requestAnimationFrame(tick);
  };
  img.src = s.data;
}
document.querySelectorAll(".card").forEach((card, k) => play(card, SHEETS[k]));
</script>
</body>
</html>
"""

CARD = """<div class="card"><div class="meta"><b>__NAME__</b><i>__ID__</i></div><canvas></canvas></div>"""


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--manifest", required=True)
    ap.add_argument("--out", required=True)
    ap.add_argument("--title", default="PixelFx 移植预览")
    ap.add_argument("--subtitle", default="")
    args = ap.parse_args()

    groups = json.load(open(args.manifest))
    sheets, sections, nav, total = [], [], [], 0
    for g in groups:
        cards, ids = [], []
        for e in g["effects"]:
            s = pack_frames(e["dir"])
            sheets.append(s)
            cards.append(CARD.replace("__NAME__", e.get("name", e["id"])).replace("__ID__", e["id"]))
            ids.append(e["id"])
            total += 1
        gid = g["class"]
        nav.append('<a href="#%s">%s</a>' % (gid, g.get("title", gid)))
        sections.append('<section id="%s"><h2>%s</h2><p class="cnt">%d 条：%s</p><div class="grid">%s</div></section>'
                        % (gid, g.get("title", gid), len(ids), "、".join(ids), "".join(cards)))

    html = (HTML.replace("__TITLE__", args.title)
                .replace("__SUBTITLE__", args.subtitle or ("共 %d 个特效，全部循环播放" % total))
                .replace("__NAV__", "".join(nav))
                .replace("__SECTIONS__", "".join(sections))
                .replace("__DATA__", json.dumps(sheets, ensure_ascii=False)))
    with open(args.out, "w", encoding="utf-8") as fh:
        fh.write(html)
    size = os.path.getsize(args.out) / 1024.0 / 1024.0
    print("wrote %s  (%.2f MiB, %d effects)" % (args.out, size, total))


if __name__ == "__main__":
    main()
