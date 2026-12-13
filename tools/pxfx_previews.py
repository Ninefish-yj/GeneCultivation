#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""批量出帧 + 生成每类一张自包含 HTML 预览页。

用法：python3 tools/pxfx_previews.py --metas <upstream_metas.json> [--out preview_dir] [--only fire,ice]

步骤：
  1) 用渲染器 --list 取已注册特效的 id / 中文名；
  2) 逐个（串行走 gc_render.sh，已 flock）烘帧到 <work>/frames/<id>；
  3) 按上游 class 分组，调 tools/pxfx_preview.py 生成 <out>/<class>.html。
"""
import argparse
import json
import os
import subprocess
import sys

BASE = "/home/user/Doubao/chats/38440491378911746"
REPO = os.path.join(BASE, "mod_source/GeneCultivation-git")
DOTNET = os.path.expanduser("~/dotnet8/dotnet")
RENDER_CS = os.path.join(REPO, "tools/pxfx-render/pxfx-render.csproj")

CLASS_CN = {
    "fire": "火", "impacts": "打击", "explosions": "爆炸", "arcane": "奥术", "critters": "生物",
    "holy": "神圣", "ice": "冰霜", "lightning": "雷电", "melee": "近战", "moves": "招式",
    "nature": "自然", "pickups": "拾取", "projectiles": "投射物", "scifi": "科幻", "shadow": "暗影",
    "spawn": "召唤与消亡", "status": "状态", "transitions": "转场", "ui": "界面", "water": "水体",
    "weather": "天气",
}


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--metas", required=True)
    ap.add_argument("--work", default=os.path.join(BASE, "port_work/_frames"))
    ap.add_argument("--out", default=os.path.join(BASE, "preview"))
    ap.add_argument("--only", default="")
    ap.add_argument("--skip-render", action="store_true")
    args = ap.parse_args()

    metas = json.load(open(args.metas))
    by_id = {v["id"]: v for v in metas.values() if "error" not in v}

    lst = subprocess.run([DOTNET, "run", "--project", RENDER_CS, "-c", "Release", "--no-build", "--", "--list"],
                         cwd=REPO, capture_output=True, text=True)
    if lst.returncode != 0:
        print(lst.stderr[-2000:])
        sys.exit(1)
    rows = [l.split("\t") for l in lst.stdout.strip().splitlines() if l.count("\t") >= 4]

    only = set(x.strip() for x in args.only.split(",") if x.strip())
    groups = {}
    for r in rows:
        eff, name = r[0], r[1]
        u = by_id.get(eff)
        cls = u["cls"] if u else "misc"
        if only and cls not in only:
            continue
        frames = os.path.join(args.work, eff)
        if not args.skip_render or not os.path.isdir(frames) or not any(n.endswith(".ppm") for n in os.listdir(frames)):
            cmd = [os.path.join(BASE, "gc_render.sh"), eff, frames]
            p = subprocess.run(cmd, capture_output=True, text=True)
            if p.returncode != 0:
                print("!! render failed:", eff, p.stderr.strip().splitlines()[-1] if p.stderr else "")
                continue
        groups.setdefault(cls, []).append({
            "id": eff, "name": name, "dir": frames,
            "fps": u["fps"] if u else 30,
        })
        print("ok", eff, len([n for n in os.listdir(frames) if n.endswith('.ppm')]), "frames")

    os.makedirs(args.out, exist_ok=True)
    for cls, effects in sorted(groups.items()):
        man = [{"class": cls, "title": CLASS_CN.get(cls, cls), "effects": effects}]
        mpath = os.path.join(args.work, "_manifest_%s.json" % cls)
        json.dump(man, open(mpath, "w"), ensure_ascii=False)
        page = os.path.join(args.out, "%s.html" % cls)
        subprocess.run([sys.executable, os.path.join(REPO, "tools/pxfx_preview.py"),
                        "--manifest", mpath, "--out", page,
                        "--title", "PixelFx 移植预览 · %s" % CLASS_CN.get(cls, cls),
                        "--subtitle", "%d 个特效，循环播放；帧由离线渲染器直接烘出" % len(effects)], check=True)
        print("page:", page)


if __name__ == "__main__":
    main()
