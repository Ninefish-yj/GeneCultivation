#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""火系技巧·四条样板独立预览页构建器。

只吃 out/_samples/<id>/f*.ppm 的黑场原生帧；GIF 走 palettegen/paletteuse dither=none + -loop 0，
保持原生分辨率（页面用 image-rendering: pixelated 放大）。
自检数据直接读 out/_samples/check4.json（由 check_samples.py 产出），避免本脚本另立口径。

素材落地：GIF 与拼板先写到 verification/assets/，再按 verification/assets/urls.json
（lark-cli drive +html-image-upload 的回填）把 url 写进页面；urls.json 缺失时退回相对路径，
供本地预览。产物：verification/samples.html。
"""
import glob
import json
import os
import subprocess

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
BASE = os.path.join(ROOT, "out", "_samples")
OUT_HTML = os.path.join(ROOT, "verification", "samples.html")
ASSETS = os.path.join(ROOT, "verification", "assets")
URLS_JSON = os.path.join(ASSETS, "urls.json")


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


def encode_gif(eid):
    files = sorted(glob.glob(os.path.join(BASE, eid, "f*.ppm")))
    assert files, "no frames for " + eid
    pattern = os.path.join(BASE, eid, "f%04d.ppm")
    os.makedirs(ASSETS, exist_ok=True)
    out = os.path.join(ASSETS, eid + ".gif")
    subprocess.run(
        ["ffmpeg", "-y", "-loglevel", "error", "-framerate", "30", "-i", pattern,
         "-filter_complex",
         "[0:v]palettegen=stats_mode=single:max_colors=256[pal];"
         "[0:v][pal]paletteuse=dither=none:new=1",
         "-loop", "0", out],
        check=True, capture_output=True,
    )
    return len(files)


def asset_url(name):
    """素材 URL：优先用 urls.json 回填的平台托管地址，缺失时退回相对路径。"""
    if os.path.exists(URLS_JSON):
        m = json.load(open(URLS_JSON))
        if m.get(name):
            return m[name]
    return "assets/" + name


def main():
    chk = json.load(open(os.path.join(BASE, "check4.json")))
    stats, dedup = chk["stats"], chk["dedup"]
    os.makedirs(ASSETS, exist_ok=True)
    board_name = "samples_board.png"
    import shutil
    shutil.copyfile(os.path.join(BASE, "sheet.png"), os.path.join(ASSETS, board_name))

    rows, gifs = [], {}
    for c in CARDS:
        gifs[c["id"]] = encode_gif(c["id"])
        c["frames"] = gifs[c["id"]]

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
        <div class="stage"><img src="{gif}" alt="{name}"></div>
        <p class="meta">{meta}</p>
        <h3>造型设计说明</h3>
        {design}
        <p class="read">{read}</p>
      </article>""".format(
                name=c["name"], en=c["en"], kind=c["kind"], role=c["role"],
                hook=c["hook"], gif=asset_url(c["id"] + ".gif"), meta=c["meta"],
                design=design, read=c["read"],
            )
        )

    tpl = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "samples_template.tpl"),
               encoding="utf-8").read()
    html = (tpl.replace("{{BOARD}}", asset_url(board_name))
               .replace("{{CARDS}}", "\n".join(cards_html))
               .replace("{{STATS}}", "\n".join("    " + r for r in rows))
               .replace("{{PAIRS}}", "\n".join("    " + r for r in pair_rows)))

    with open(OUT_HTML, "w", encoding="utf-8") as f:
        f.write(html)
    print(OUT_HTML, round(len(html.encode("utf-8")) / 1024.0, 1), "KiB")


if __name__ == "__main__":
    main()
