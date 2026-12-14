#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""火系技巧·四条样板独立预览页构建器。

只吃 out/_samples/<id>/f*.ppm 的黑场原生帧；GIF 走 palettegen/paletteuse dither=none + -loop 0，
保持原生分辨率（页面用 image-rendering: pixelated 放大）。
自检数据直接读 out/_samples/check4.json（由 check4.py 产出），避免本脚本另立口径。
产物：verification/samples.html（单文件自包含，GIF 与拼板全部 base64 内联）。
"""
import base64
import glob
import json
import os
import subprocess
import tempfile

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
BASE = os.path.join(ROOT, "out", "_samples")
OUT_HTML = os.path.join(ROOT, "verification", "samples.html")


CARDS = [
    {
        "id": "yinran",
        "name": "引燃",
        "en": "Kindle Field",
        "kind": "Field · Wave",
        "role": "范围点燃",
        "meta": "160×116 · 原点(12,72) · 1.6s / 30fps · 48 帧",
        "hook": "一条细火线从落点向前奔涌，线过之处烧成一片火面。",
        "design": [
            "元素：前鋒 3–5 条分叉火舌（主干收敛 + 尖端拉丝）／沿途每 4px 铺一层不规则炭痕面／炭面上 24 处 1–2px 小火苗／16 颗受右侧风偏移的余烬。",
            "时序：0.06s 起燃 → 1.10s 前鋒 OutQuad 推进到底、沿途每 7px 起一簇宽矮火 → 1.60s 火面衰减成暗红炭床，余烬被风带走渐暗。",
        ],
        "read": "读感：引线、蔓延、烧成一片。",
    },
    {
        "id": "yanghuo",
        "name": "养火环",
        "en": "Kindling Ward",
        "kind": "Field · Field",
        "role": "自身温养",
        "meta": "128×128 · 原点(64,112) · 3.0s 无缝循环 / 30fps · 90 帧",
        "hook": "脚下一张扁平炭烬床常燃不灭，中央矮火随呼吸明灭。",
        "design": [
            "元素：4 层角度噪声抖边的炭痕叠成不规则床面／中央 4 簇矮火舌 + 底部一段宽矮火体把火连成一片／床沿一圈暗红 FloorLight 光晕／6 颗按拍崩出的火星。",
            "时序：两拍呼吸包络（相位 0.10 / 0.56，周期 1.5s），涨—收两拍，3.0s 首尾闭合不跳帧；不外扩、不成环盘。",
        ],
        "read": "读感：常燃、温养、有节拍。",
    },
    {
        "id": "fengren",
        "name": "焚风刃",
        "en": "Gust Lash",
        "kind": "Ranged · Beam",
        "role": "单体窄刃",
        "meta": "128×96 · 原点(36,84) · 1.0s / 30fps · 30 帧",
        "hook": "一道细长压缩热风刃从手侧斜甩出去，命中只留下一簇横向风丝。",
        "design": [
            "元素：46 长 × 5.2 宽的双端收尖刃（1px 白热芯 → 暖白 → 橙 → 红 → 暗红收边）／刃根 3 条长短不一的尾流丝／命中处 1–6 道横向风丝扇 + 9 条被吹散的短风丝 + 几点火星。",
            "时序：0.07s 手侧压成短热痕 → 0.09s 出手 → 0.43s 命中炸开 → 0.95s 余烬收束。飞行段逐帧横向抖动（风的不稳），不做星爆、不做剑斩月牙。",
        ],
        "read": "读感：风、窄、割过。",
    },
    {
        "id": "xinhuo",
        "name": "心火燃血",
        "en": "Heartfire",
        "kind": "Boon · Buff",
        "role": "自身增益",
        "meta": "112×100 · 原点(56,88) · 2.4s / 30fps · 72 帧",
        "hook": "一颗像素心按心跳两拍搏动，随后心尖烧到白热。",
        "design": [
            "元素：心形隐式曲线 2×2 子采样成双弧瓣上圆、下收尖的剪影／按“离边界相对深度”分 5 档色阶（1px 暗红描边 → 深红 → 亮红 → 橙 → 白热核）／心尖白热点 + 外扩暖环 + 碎火星。无笼框、无立柱。",
            "时序：0.10 / 0.30 两拍重搏（涨 1.18×，快涨 0.055s、慢落 0.26s），1.30 / 1.50 两拍轻搏，1.58s 后心尖转白热并向外扩一圈暖光。",
        ],
        "read": "读感：心跳、血在烧。",
    },
]


def encode_gif(eid, work_dir):
    files = sorted(glob.glob(os.path.join(BASE, eid, "f*.ppm")))
    assert files, "no frames for " + eid
    pattern = os.path.join(BASE, eid, "f%04d.ppm")
    out = os.path.join(work_dir, eid + ".gif")
    subprocess.run(
        ["ffmpeg", "-y", "-loglevel", "error", "-framerate", "30", "-i", pattern,
         "-filter_complex",
         "[0:v]palettegen=stats_mode=single:max_colors=256[pal];"
         "[0:v][pal]paletteuse=dither=none:new=1",
         "-loop", "0", out],
        check=True, capture_output=True,
    )
    with open(out, "rb") as f:
        return base64.b64encode(f.read()).decode("ascii"), len(files)


def b64_png(path):
    with open(path, "rb") as f:
        return base64.b64encode(f.read()).decode("ascii")


def main():
    chk = json.load(open(os.path.join(BASE, "check4.json")))
    stats, dedup = chk["stats"], chk["dedup"]
    sheet = os.path.join(BASE, "sheet.png")

    rows = []
    with tempfile.TemporaryDirectory() as td:
        gifs = {}
        for c in CARDS:
            gifs[c["id"]], c["frames"] = encode_gif(c["id"], td)

        for c in CARDS:
            s = stats[c["id"]]
            rows.append(
                "<tr><td>%s</td><td>%d</td><td>%d / %d / %d</td><td>%.4f</td>"
                "<td>%d</td><td>%d</td><td>%d</td></tr>"
                % (c["name"], s["frames"], s["px_min"], s["px_med"], s["px_max"],
                   s["dens_med"], s["blue_px"], len(s["interior_gaps"]), s["trailing_empty"])
            )

        pair_rows = []
        for k, v in dedup.items():
            a, b = k.split("|")
            pair_rows.append("<tr><td>%s × %s</td><td>%.3f</td><td>%.3f</td></tr>"
                             % (a, b, v["max_corr"], v["mad_at_max"]))

        cards_html = []
        for c in CARDS:
            design = "".join("<p class='d'>%s</p>" % x for x in c["design"])
            cards_html.append(
                """      <article class="card">
        <header>
          <h2>{name}<span class="en">{en}</span></h2>
          <div class="chips"><span class="chip kind">{kind}</span><span class="chip">{role}</span></div>
        </header>
        <p class="hook">{hook}</p>
        <div class="stage"><img src="data:image/gif;base64,{gif}" alt="{name}"></div>
        <p class="meta">{meta}</p>
        <h3>造型设计说明</h3>
        {design}
        <p class="read">{read}</p>
      </article>""".format(
                    name=c["name"], en=c["en"], kind=c["kind"], role=c["role"],
                    hook=c["hook"], gif=gifs[c["id"]], meta=c["meta"],
                    design=design, read=c["read"],
                )
            )

        html = """<!doctype html>
<html lang="zh-CN">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>火系技巧 · 四条样板（全部自绘）</title>
<style>
  :root {{
    --bg:#100806; --panel:#1a0d09; --line:#3a1c12; --ink:#f4e6dc; --dim:#a68b7c;
    --hot:#ff7a2a; --hot2:#e85526; --ember:#ffb05a;
  }}
  * {{ box-sizing:border-box; }}
  body {{
    margin:0; background:radial-gradient(1200px 600px at 50% -10%, #2a1109 0%, var(--bg) 60%);
    color:var(--ink); font:15px/1.7 -apple-system,"PingFang SC","Microsoft YaHei",sans-serif;
  }}
  .wrap {{ max-width:1180px; margin:0 auto; padding:40px 22px 72px; }}
  h1 {{ font-size:26px; margin:0 0 6px; letter-spacing:.5px; }}
  h1 em {{ color:var(--hot); font-style:normal; }}
  .lede {{ color:var(--dim); margin:0 0 4px; }}
  .rule {{ height:1px; background:linear-gradient(90deg,var(--hot2),transparent); margin:22px 0 26px; }}
  .board {{ background:var(--panel); border:1px solid var(--line); border-radius:12px; padding:12px; }}
  .board img {{ width:100%; display:block; image-rendering:pixelated; border-radius:6px; }}
  .board figcaption {{ color:var(--dim); font-size:12.5px; margin-top:8px; }}
  .grid {{ display:grid; grid-template-columns:repeat(auto-fit,minmax(268px,1fr)); gap:18px; margin-top:26px; }}
  .card {{ background:var(--panel); border:1px solid var(--line); border-radius:12px; padding:16px 16px 18px; }}
  .card header {{ display:flex; flex-wrap:wrap; gap:8px; align-items:baseline; justify-content:space-between; }}
  .card h2 {{ font-size:18px; margin:0; }}
  .card h2 .en {{ font-size:11.5px; color:var(--dim); font-weight:400; margin-left:7px; letter-spacing:.4px; }}
  .chip {{ display:inline-block; font-size:11px; padding:2px 8px; border-radius:999px;
          border:1px solid var(--line); color:var(--ember); }}
  .chip.kind {{ color:#1a0d09; background:var(--ember); border-color:var(--ember); font-weight:600; }}
  .hook {{ margin:10px 0 12px; color:#ffd9bd; }}
  .stage {{ background:#000; border-radius:8px; padding:8px; display:flex; justify-content:center; }}
  .stage img {{ width:100%; max-width:340px; image-rendering:pixelated; }}
  .meta {{ color:var(--dim); font-size:12px; margin:8px 0 4px; font-variant-numeric:tabular-nums; }}
  .card h3 {{ font-size:12.5px; color:var(--hot); margin:12px 0 4px; letter-spacing:.6px; }}
  .d {{ margin:0 0 6px; font-size:13.5px; color:#e6d2c6; }}
  .read {{ margin:6px 0 0; font-size:13px; color:var(--ember); }}
  h3.sec {{ font-size:14px; margin:34px 0 10px; color:var(--hot); letter-spacing:.6px; }}
  table {{ width:100%; border-collapse:collapse; font-size:12.5px; font-variant-numeric:tabular-nums; }}
  th,td {{ text-align:left; padding:6px 8px; border-bottom:1px solid var(--line); }}
  th {{ color:var(--dim); font-weight:500; }}
  .note {{ color:var(--dim); font-size:12px; margin-top:8px; }}
</style>
</head>
<body>
<div class="wrap">
  <h1>火系技巧 · <em>四条样板</em></h1>
  <p class="lede">全部造型由本模组自绘：pixelfx 只借画布尺寸、帧率时长区间、像素密度量级、色板组织与绘制手法（抖动／描边／粒子膨胀），不借几何、不借时序。</p>
  <p class="lede">四条覆盖四类形态：范围铺开 / 场域常燃 / 单体飞行 / 自身搏动。样板验收通过后再铺剩余 15 条。</p>
  <div class="rule"></div>

  <figure class="board">
    <img src="data:image/png;base64,{sheet}" alt="四条样板对照拼板">
    <figcaption>四条对照拼板：每行一条，横向为时间轴等分 8 格（原生帧，最近邻放大）。</figcaption>
  </figure>

  <div class="grid">
{cards}
  </div>

  <h3 class="sec">自检数据</h3>
  <table>
    <tr><th>条目</th><th>帧数</th><th>亮像素 min/med/max</th><th>中位密度</th><th>偏蓝像素</th><th>活动段夹空帧</th><th>尾部空帧</th></tr>
{stats}
  </table>
  <p class="note">偏蓝判定 b &gt; r+8 且 r+g+b &gt; 24；密度 = 活动帧亮像素 / 画布像素。焚风刃尾部 2 帧空帧是收束后正常留白（0.95s 后已无内容）。</p>

  <h3 class="sec">两两去重（灰度布局相似度）</h3>
  <table>
    <tr><th>组合</th><th>最大相关</th><th>对应平均灰度差</th></tr>
{pairs}
  </table>
  <p class="note">口径：每帧取亮像素包围盒缩到 40×26 灰度归一，按活动帧时间分位逐对比较；相关 1.0 表示同形，0.80 以下判为不同造型。</p>
</div>
</body>
</html>
""".format(sheet=b64_png(sheet), cards="\n".join(cards_html),
           stats="\n".join("    " + r for r in rows),
           pairs="\n".join("    " + r for r in pair_rows))

    with open(OUT_HTML, "w", encoding="utf-8") as f:
        f.write(html)
    print(OUT_HTML, round(len(html.encode("utf-8")) / 1024.0, 1), "KiB")


if __name__ == "__main__":
    main()