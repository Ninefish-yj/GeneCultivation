#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""全 136 超能领域「纯领域场」预览批量生成器（WorldBox 像素画风 · 384×288 · 4.2s 30fps 名义整段）。

口径（2026-12-24）：全 136 超能条目（sprite_001…sprite_136）各配一个专属纯领域场：
17 条真域技行 px-tech-<术> + 119 条合成领域 px-tech-dm_sprite_XXX（见 Code/Realm/AbilityCodex/Technique/AbilityDomainRegistry.cs）。
领域技为战斗释放招式；离线预览保留名义整段「展开 1.05s → 存续呼吸 → 收域 0.65s」共 4.2s，实机存续由 DomainSustain 运行时条件收域。

用法：
    python3 verification/domain_field/build_previews.py [--only 001,002,...] [--skip-gif] [--overview-only]

产物（都在 verification/domain_field/ 下）：
    板图/<编号_名>_板图.png          4×4 均匀抽帧拼图（126 帧全程：展开 → 存续 → 收域）
    GIF/<编号_名>_单程.gif           4.2s 单程 GIF（ffmpeg 32 色 palette、dither=none）
    静帧/<编号_名>_静帧_384x288.png  存续代表帧 f75（t=2.5s）
    统计/<编号_名>_stats.txt         逐帧非底色像素数 / bbox / 触边告警 + empty_frames / edge_frames
    全136域总览.png                  136 域静帧总览（8 列 × 17 行 + 编号/领域名/超能/fx id）
    全136域总览_九律.png             引火九律 9 域（其中 8 条真域技行 + 焚天合成领域）
    全136域总览_001-036.png 等 4 张    分族拼板（6 列：001-036 / 037-072 / 073-108 / 109-136）

前置：已 build 离线渲染器 tools/pxfx-render（Release）。
"""
import argparse
import glob
import os
import shutil
import subprocess
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
DOTNET = os.environ.get("DOTNET", os.path.expanduser("~/dotnet8/dotnet"))
DLL = os.path.join(REPO, "tools", "pxfx-render", "bin", "Release", "net8.0", "pxfx-render.dll")
FONT = "/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc"

# 每项：(编号, 领域中文名, 超能名, 超能条目 id, 领域场 fx id) — 由 AbilityDomainRegistry.cs 生成，顺序 sprite_001…136
DOMAINS = [
    ("001", "留温", "引火", "sprite_001", "px-tech-liuwen"),
    ("002", "续薪", "薪火", "sprite_002", "px-tech-xuxin"),
    ("003", "焦风", "焚风", "sprite_003", "px-tech-jiaofeng"),
    ("004", "熔窟", "熔骨", "sprite_004", "px-tech-rongku"),
    ("005", "原火", "燎原", "sprite_005", "px-tech-yuanhuo"),
    ("006", "心炉", "心火", "sprite_006", "px-tech-xinlu"),
    ("007", "天烬垂幕", "焚天", "sprite_007", "px-tech-dm_sprite_007"),
    ("008", "不熄", "余烬不熄", "sprite_008", "px-tech-buxi"),
    ("009", "归位", "涅槃", "sprite_009", "px-tech-guiwei"),
    ("010", "一豆灯域", "灯芯", "sprite_010", "px-tech-dm_sprite_010"),
    ("011", "不灭暖光域", "长明", "sprite_011", "px-tech-dm_sprite_011"),
    ("012", "未死红痕域", "残烬", "sprite_012", "px-tech-dm_sprite_012"),
    ("013", "溅火星域", "燧石", "sprite_013", "px-tech-dm_sprite_013"),
    ("014", "沿线引火域", "引薪", "sprite_014", "px-tech-dm_sprite_014"),
    ("015", "火星路域", "燎薪", "sprite_015", "px-tech-dm_sprite_015"),
    ("016", "蚀甲滴熔域", "熔滴", "sprite_016", "px-tech-dm_sprite_016"),
    ("017", "甲缝流焰域", "流火", "sprite_017", "px-tech-dm_sprite_017"),
    ("018", "赤河漫地域", "熔河", "sprite_018", "px-tech-dm_sprite_018"),
    ("019", "熔流一线域", "销骨熔流", "sprite_019", "px-tech-dm_sprite_019"),
    ("020", "暗焰压气域", "狱火", "sprite_020", "px-tech-dm_sprite_020"),
    ("021", "收枷火环域", "枷焰", "sprite_021", "px-tech-dm_sprite_021"),
    ("022", "四面火墙域", "炎牢", "sprite_022", "px-tech-dm_sprite_022"),
    ("023", "热浪门域", "狱门", "sprite_023", "px-tech-dm_sprite_023"),
    ("024", "三晕炉底域", "炎狱降临", "sprite_024", "px-tech-dm_sprite_024"),
    ("025", "沾物引燃域", "豆焰", "sprite_025", "px-tech-dm_sprite_025"),
    ("026", "绕身游走域", "游焰", "sprite_026", "px-tech-dm_sprite_026"),
    ("027", "三层叠压域", "叠焰", "sprite_027", "px-tech-dm_sprite_027"),
    ("028", "火涡域", "旋焰", "sprite_028", "px-tech-dm_sprite_028"),
    ("029", "横焰幕域", "炽幕", "sprite_029", "px-tech-dm_sprite_029"),
    ("030", "灼冕加身域", "炽焰冠", "sprite_030", "px-tech-dm_sprite_030"),
    ("031", "埋灰伏火域", "火种", "sprite_031", "px-tech-dm_sprite_031"),
    ("032", "一触即燃域", "燃点", "sprite_032", "px-tech-dm_sprite_032"),
    ("033", "退路回烧域", "回燃", "sprite_033", "px-tech-dm_sprite_033"),
    ("034", "滚轮碾场域", "焰轮", "sprite_034", "px-tech-dm_sprite_034"),
    ("035", "内收火圈域", "焚圈", "sprite_035", "px-tech-dm_sprite_035"),
    ("036", "环内转", "轮焰", "sprite_036", "px-tech-lunyan_huanneizhuan"),
    ("037", "白烬焚身域", "尽燃", "sprite_037", "px-tech-dm_sprite_037"),
    ("038", "钻缝星火域", "炉星", "sprite_038", "px-tech-dm_sprite_038"),
    ("039", "烧红壁域", "炉壁", "sprite_039", "px-tech-dm_sprite_039"),
    ("040", "吞焰喉域", "炉喉", "sprite_040", "px-tech-dm_sprite_040"),
    ("041", "热潮涨落域", "炉潮", "sprite_041", "px-tech-dm_sprite_041"),
    ("042", "不熄心火域", "炉心", "sprite_042", "px-tech-dm_sprite_042"),
    ("043", "沉钟余震域", "炉鸣", "sprite_043", "px-tech-dm_sprite_043"),
    ("044", "熔泻余温域", "炉倾", "sprite_044", "px-tech-dm_sprite_044"),
    ("045", "扣界", "天炉降世", "sprite_045", "px-tech-tianlujiangshi_koujie"),
    ("046", "灶膛温火域", "灶火", "sprite_046", "px-tech-dm_sprite_046"),
    ("047", "黏焰滴蜡域", "烛泪", "sprite_047", "px-tech-dm_sprite_047"),
    ("048", "落火小域", "炭星", "sprite_048", "px-tech-dm_sprite_048"),
    ("049", "热锋一线域", "火镰", "sprite_049", "px-tech-dm_sprite_049"),
    ("050", "环照光域", "松明", "sprite_050", "px-tech-dm_sprite_050"),
    ("051", "火星纸灰域", "纸烬", "sprite_051", "px-tech-dm_sprite_051"),
    ("052", "乍明一域", "灯花", "sprite_052", "px-tech-dm_sprite_052"),
    ("053", "器物余温域", "暖炉", "sprite_053", "px-tech-dm_sprite_053"),
    ("054", "袖中短舌域", "火折", "sprite_054", "px-tech-dm_sprite_054"),
    ("055", "暗火烫痕域", "香头", "sprite_055", "px-tech-dm_sprite_055"),
    ("056", "热灰拖步域", "炉渣", "sprite_056", "px-tech-dm_sprite_056"),
    ("057", "贴身暖意域", "火绒", "sprite_057", "px-tech-dm_sprite_057"),
    ("058", "碎火星域", "薪屑", "sprite_058", "px-tech-dm_sprite_058"),
    ("059", "黑烟呛域", "烟煤", "sprite_059", "px-tech-dm_sprite_059"),
    ("060", "不灭印域", "焦痕", "sprite_060", "px-tech-dm_sprite_060"),
    ("061", "一点明灭域", "星火", "sprite_061", "px-tech-dm_sprite_061"),
    ("062", "闷烫灰域", "热灰", "sprite_062", "px-tech-dm_sprite_062"),
    ("063", "软蜡裹掌域", "蜂蜡", "sprite_063", "px-tech-dm_sprite_063"),
    ("064", "短炬稳光域", "蜡炬", "sprite_064", "px-tech-dm_sprite_064"),
    ("065", "灰下红炭域", "埋炭", "sprite_065", "px-tech-dm_sprite_065"),
    ("066", "压盖闷火域", "闷炭", "sprite_066", "px-tech-dm_sprite_066"),
    ("067", "纸捻散火域", "火引", "sprite_067", "px-tech-dm_sprite_067"),
    ("068", "纸飞火随域", "引纸", "sprite_068", "px-tech-dm_sprite_068"),
    ("069", "一捧红心域", "灶心", "sprite_069", "px-tech-dm_sprite_069"),
    ("070", "膛口横焰域", "灶膛", "sprite_070", "px-tech-dm_sprite_070"),
    ("071", "油迹火线域", "灯油", "sprite_071", "px-tech-dm_sprite_071"),
    ("072", "寿油灯域", "油灯", "sprite_072", "px-tech-dm_sprite_072"),
    ("073", "围坐暖圈域", "火盆", "sprite_073", "px-tech-dm_sprite_073"),
    ("074", "散炭火点域", "盆炭", "sprite_074", "px-tech-dm_sprite_074"),
    ("075", "直烟域", "烽烟", "sprite_075", "px-tech-dm_sprite_075"),
    ("076", "贴地烟域", "狼烟", "sprite_076", "px-tech-dm_sprite_076"),
    ("077", "掌心暖意域", "余温", "sprite_077", "px-tech-dm_sprite_077"),
    ("078", "缕烟呛眼域", "轻烟", "sprite_078", "px-tech-dm_sprite_078"),
    ("079", "三步遮幕域", "烟幕", "sprite_079", "px-tech-dm_sprite_079"),
    ("080", "烟网域", "烟罗", "sprite_080", "px-tech-dm_sprite_080"),
    ("081", "流萤星域", "萤火", "sprite_081", "px-tech-dm_sprite_081"),
    ("082", "群萤绕身域", "火萤", "sprite_082", "px-tech-dm_sprite_082"),
    ("083", "满天花点域", "火雨", "sprite_083", "px-tech-dm_sprite_083"),
    ("084", "闷烫炭域", "炭火", "sprite_084", "px-tech-dm_sprite_084"),
    ("085", "围圈暗火域", "炭红", "sprite_085", "px-tech-dm_sprite_085"),
    ("086", "踩裂红点域", "炭爆", "sprite_086", "px-tech-dm_sprite_086"),
    ("087", "飞火符域", "符纸", "sprite_087", "px-tech-dm_sprite_087"),
    ("088", "追身符域", "燃符", "sprite_088", "px-tech-dm_sprite_088"),
    ("089", "半圆推焰域", "符焰", "sprite_089", "px-tech-dm_sprite_089"),
    ("090", "风里残红域", "残焰", "sprite_090", "px-tech-dm_sprite_090"),
    ("091", "热膜护身域", "火衣", "sprite_091", "px-tech-dm_sprite_091"),
    ("092", "织丝成衣域", "织焰", "sprite_092", "px-tech-dm_sprite_092"),
    ("093", "流炎披域", "披炎", "sprite_093", "px-tech-dm_sprite_093"),
    ("094", "自燃外袍域", "火浣衣", "sprite_094", "px-tech-dm_sprite_094"),
    ("095", "硬热传接域", "锻火", "sprite_095", "px-tech-dm_sprite_095"),
    ("096", "白汽淬焰域", "淬火", "sprite_096", "px-tech-dm_sprite_096"),
    ("097", "甲缝淬线域", "淬焰", "sprite_097", "px-tech-dm_sprite_097"),
    ("098", "定身铁焰域", "铸铁焰", "sprite_098", "px-tech-dm_sprite_098"),
    ("099", "皮面薄火域", "燃肤", "sprite_099", "px-tech-dm_sprite_099"),
    ("100", "骨缝炭响域", "燃骨", "sprite_100", "px-tech-dm_sprite_100"),
    ("101", "焦履域", "燃躯", "sprite_101", "px-tech-dm_sprite_101"),
    ("102", "臂纹游蛇域", "火蛇", "sprite_102", "px-tech-dm_sprite_102"),
    ("103", "缠身赤绳域", "赤练", "sprite_103", "px-tech-dm_sprite_103"),
    ("104", "卷身蟒域", "炎蟒", "sprite_104", "px-tech-dm_sprite_104"),
    ("105", "白蟒横域", "炽蟒", "sprite_105", "px-tech-dm_sprite_105"),
    ("106", "腹笼火域", "蟒吞", "sprite_106", "px-tech-dm_sprite_106"),
    ("107", "夺气声域", "焰啸", "sprite_107", "px-tech-dm_sprite_107"),
    ("108", "热浪声域", "炎啸", "sprite_108", "px-tech-dm_sprite_108"),
    ("109", "天压热域", "啸天炎", "sprite_109", "px-tech-dm_sprite_109"),
    ("110", "悬日灼域", "烈阳", "sprite_110", "px-tech-dm_sprite_110"),
    ("111", "绒光护域", "雏羽", "sprite_111", "px-tech-dm_sprite_111"),
    ("112", "短羽振域", "振羽", "sprite_112", "px-tech-dm_sprite_112"),
    ("113", "赤羽贴臂域", "赤羽", "sprite_113", "px-tech-dm_sprite_113"),
    ("114", "滑翔火翼域", "焰翅", "sprite_114", "px-tech-dm_sprite_114"),
    ("115", "清啸压气域", "凤鸣", "sprite_115", "px-tech-dm_sprite_115"),
    ("116", "凤羽垂天域", "火凤临", "sprite_116", "px-tech-dm_sprite_116"),
    ("117", "热涡灼域", "天炽", "sprite_117", "px-tech-dm_sprite_117"),
    ("118", "赤鳞护体域", "龙鳞", "sprite_118", "px-tech-dm_sprite_118"),
    ("119", "滚烫雾池域", "龙息", "sprite_119", "px-tech-dm_sprite_119"),
    ("120", "骨鸣压域", "龙吟", "sprite_120", "px-tech-dm_sprite_120"),
    ("121", "逆鳞灼域", "龙怒", "sprite_121", "px-tech-dm_sprite_121"),
    ("122", "龙影焦域", "炎龙降", "sprite_122", "px-tech-dm_sprite_122"),
    ("123", "叠场", "劫灰", "sprite_123", "px-tech-jiehui_diechang"),
    ("124", "环火", "劫焰", "sprite_124", "px-tech-jieyan_huohuo"),
    ("125", "三环", "劫炎临世", "sprite_125", "px-tech-jieyanlinshi_sanhuan"),
    ("126", "先天炉息域", "焰胚", "sprite_126", "px-tech-dm_sprite_126"),
    ("127", "金核火域", "初炎", "sprite_127", "px-tech-dm_sprite_127"),
    ("128", "檐上烧域", "燎宇", "sprite_128", "px-tech-dm_sprite_128"),
    ("129", "奔流火河域", "焰河", "sprite_129", "px-tech-dm_sprite_129"),
    ("130", "火日环域", "炎轮", "sprite_130", "px-tech-dm_sprite_130"),
    ("131", "火界", "焚界", "sprite_131", "px-tech-fenjie_huojie"),
    ("132", "万火俯首", "炎皇", "sprite_132", "px-tech-yanhuang_wanfu"),
    ("133", "四方归火域", "万炎", "sprite_133", "px-tech-dm_sprite_133"),
    ("134", "尽路", "终炎", "sprite_134", "px-tech-zhongyan_jinlu"),
    ("135", "劫余焦土", "焚世", "sprite_135", "px-tech-fenshi_jiaotu"),
    ("136", "万火朝宗域", "火主", "sprite_136", "px-tech-dm_sprite_136"),
    # ── 水系九律样板（sprite_137…145，色族 O~W 冷色族；合成领域 px-tech-dm_sprite_137…145）──
    ("137", "凝露", "引露", "sprite_137", "px-tech-dm_sprite_137"),
    ("138", "聚流", "汇流", "sprite_138", "px-tech-dm_sprite_138"),
    ("139", "蚀流", "渗蚀", "sprite_139", "px-tech-dm_sprite_139"),
    ("140", "一线潜流", "潜针", "sprite_140", "px-tech-dm_sprite_140"),
    ("141", "漫潮", "漫潮", "sprite_141", "px-tech-dm_sprite_141"),
    ("142", "沉渊", "沉渊", "sprite_142", "px-tech-dm_sprite_142"),
    ("143", "倾潮", "倾天", "sprite_143", "px-tech-dm_sprite_143"),
    ("144", "回澜", "回澜", "sprite_144", "px-tech-dm_sprite_144"),
    ("145", "归墟", "归墟", "sprite_145", "px-tech-dm_sprite_145"),
]

LAWS = DOMAINS[:9]
# 水系九律：DOMAINS 末尾 9 条（sprite_137…145）。
WATER_LAWS = DOMAINS[136:]


def font(size):
    return ImageFont.truetype(FONT, size)


def stem(d):
    return "%s_%s" % (d[0], d[1])


def outdirs():
    d = {}
    for k in ("板图", "GIF", "静帧", "统计"):
        d[k] = os.path.join(HERE, k)
        os.makedirs(d[k], exist_ok=True)
    return d


def render_one(item, dirs, skip_gif=False, fps=30):
    num, name, entry_name, entry_id, fx = item
    st = stem(item)
    tmp = "/tmp/dompfx_" + num
    fdir = os.path.join(tmp, "frames")
    if os.path.isdir(tmp):
        shutil.rmtree(tmp)
    os.makedirs(fdir)
    r = subprocess.run([DOTNET, DLL, "--effect", fx, "--out", fdir, "--bg", "dark", "--fps", str(fps)],
                       stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True)
    if r.returncode != 0:
        print(r.stdout[-3000:], file=sys.stderr)
        raise SystemExit("render failed: " + fx)
    files = sorted(glob.glob(os.path.join(fdir, "f*.ppm")))
    n = len(files)
    arrs = [np.asarray(Image.open(p).convert("RGB"), dtype=np.int16) for p in files]
    H, W = arrs[0].shape[:2]
    bg = arrs[0][0, 0]

    # ---- 统计（与 verification/stickfx/make_board.py 同口径：|Δ| 之和 > 24 记为画面像素） ----
    lines = ["%s %s %s frames=%d size=%dx%d" % (fx, name, entry_id, n, W, H)]
    empty, warn = [], []
    for i, im in enumerate(arrs):
        mask = np.abs(im - bg).sum(axis=2) > 24
        cnt = int(mask.sum())
        if cnt == 0:
            empty.append(i)
            lines.append("f%03d n=%5d bbox=-" % (i, cnt))
            continue
        ys, xs = np.nonzero(mask)
        x0, x1, y0, y1 = int(xs.min()), int(xs.max()), int(ys.min()), int(ys.max())
        edge = cnt > 4 and (x0 <= 0 or y0 <= 0 or x1 >= W - 1 or y1 >= H - 1)
        if edge:
            warn.append(i)
        lines.append("f%03d n=%5d bbox=(%d,%d)-(%d,%d)%s" % (i, cnt, x0, y0, x1, y1, "  EDGE!" if edge else ""))
    lines.append("empty_frames=%s" % (empty[:40],))
    lines.append("edge_frames=%s" % (warn[:40],))
    with open(os.path.join(dirs["统计"], st + "_stats.txt"), "w", encoding="utf-8") as f:
        f.write("\n".join(lines) + "\n")

    # ---- 板图 4×4 ----
    cols = rows = 4
    total = cols * rows
    picks = [min(n - 1, round(k * (n - 1) / float(total - 1))) for k in range(total)]
    lab = 16
    sheet = Image.new("RGB", (cols * W, rows * (H + lab)), (8, 8, 10))
    d = ImageDraw.Draw(sheet)
    for k, idx in enumerate(picks):
        rr, cc = divmod(k, cols)
        im = Image.fromarray(arrs[idx].astype(np.uint8))
        sheet.paste(im, (cc * W, rr * (H + lab) + lab))
        d.text((cc * W + 4, rr * (H + lab) + 1), "f%d %.2fs" % (idx, idx / float(fps)), fill=(150, 230, 120))
    sheet.save(os.path.join(dirs["板图"], st + "_板图.png"))

    # ---- 静帧 f75（t=2.5s，存续代表帧） ----
    static_idx = min(n - 1, 75)
    static_im = Image.fromarray(arrs[static_idx].astype(np.uint8))
    static_im.save(os.path.join(dirs["静帧"], st + "_静帧_384x288.png"))

    # ---- GIF：ffmpeg 256 色 palette（不再 32 色量化丢色）、dither=none ----
    if not skip_gif:
        gif_out = os.path.join(dirs["GIF"], st + "_单程.gif")
        vf = "split[a][b];[a]palettegen=max_colors=256:stats_mode=full[p];[b][p]paletteuse=dither=none"
        cmd = ["ffmpeg", "-y", "-loglevel", "error", "-framerate", str(fps),
               "-i", os.path.join(fdir, "f%04d.ppm"), "-vf", vf, "-loop", "0", gif_out]
        subprocess.check_call(cmd)
    shutil.rmtree(tmp)
    print("ok %-4s %-8s frames=%d empty=%s edge=%s" % (num, name, n, empty[:3], warn[:3]), flush=True)
    return static_im


def overview(statics, items, path, cols, title):
    cw, ch, lab, pad, head = 384, 288, 52, 8, 48
    rows = (len(items) + cols - 1) // cols
    W = cols * cw + (cols + 1) * pad
    H = head + rows * (ch + lab + pad) + pad
    sheet = Image.new("RGB", (W, H), (14, 12, 12))
    d = ImageDraw.Draw(sheet)
    f_title, f_name, f_id = font(24), font(17), font(12)
    d.text((pad, 12), title, fill=(255, 214, 140), font=f_title)
    for k, item in enumerate(items):
        num, name, entry_name, entry_id, fx = item
        r, c = divmod(k, cols)
        x = pad + c * (cw + pad)
        y = head + r * (ch + lab + pad)
        sheet.paste(statics[num], (x, y))
        d.rectangle([x - 1, y - 1, x + cw, y + ch], outline=(70, 56, 44))
        d.text((x + 3, y + ch + 2), "%s  %s · %s %s" % (num, name, entry_id, entry_name), fill=(255, 232, 190), font=f_name)
        d.text((x + 3, y + ch + 28), fx, fill=(176, 150, 120), font=f_id)
    sheet.save(path)
    print("overview:", path, sheet.size, flush=True)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--only", default="")
    ap.add_argument("--skip-gif", action="store_true")
    ap.add_argument("--overview-only", action="store_true")
    ap.add_argument("--water-overview-only", action="store_true",
                     help="只由既有静帧拼「水系九律」总览板，不渲染、不重绘旧总览")
    a = ap.parse_args()
    dirs = outdirs()
    only = set(x.strip() for x in a.only.split(",") if x.strip())

    statics = {}
    # 水系九律总览板：只由 137…145 既有静帧拼板，不渲染、不重绘任何旧总览。
    if a.water_overview_only:
        for item in WATER_LAWS:
            num = item[0]
            sp = os.path.join(dirs["静帧"], stem(item) + "_静帧_384x288.png")
            if not os.path.isfile(sp):
                raise SystemExit("missing static: " + sp)
            statics[num] = Image.open(sp).convert("RGB")
        overview(statics, WATER_LAWS, os.path.join(HERE, "全145域总览_水系九律.png"), 3,
                 "水系九律 · 9 域纯领域场（凝露/聚流/蚀流/一线潜流/漫潮/沉渊/倾潮/回澜/归墟 · 384×288）")
        return

    for item in DOMAINS:
        num = item[0]
        sp = os.path.join(dirs["静帧"], stem(item) + "_静帧_384x288.png")
        if a.overview_only or (only and num not in only):
            if a.overview_only:
                if not os.path.isfile(sp):
                    raise SystemExit("missing static: " + sp)
                statics[num] = Image.open(sp).convert("RGB")
            continue
        statics[num] = render_one(item, dirs, skip_gif=a.skip_gif)
    if only and not a.overview_only:
        return
    if a.overview_only:
        for item in DOMAINS:
            num = item[0]
            if num not in statics:
                sp = os.path.join(dirs["静帧"], stem(item) + "_静帧_384x288.png")
                if not os.path.isfile(sp):
                    raise SystemExit("missing static: " + sp)
                statics[num] = Image.open(sp).convert("RGB")
    overview(statics, DOMAINS, os.path.join(HERE, "全136域总览.png"), 8,
             "全 136 超能领域 · 纯领域场总览（17 真域技行 + 119 合成领域 · WorldBox 像素画风 384×288）")
    overview(statics, LAWS, os.path.join(HERE, "全136域总览_九律.png"), 3,
             "引火九律 · 9 域纯领域场（留温/续薪/焦风/熔窟/原火/心炉/天烬垂幕/不熄/归位 · 384×288）")
    overview(statics, DOMAINS[0:36], os.path.join(HERE, "全136域总览_001-036.png"), 6,
             "全 136 超能领域 · 分族拼板 1/4（sprite_001…sprite_036 · 引火九律 → 尽燃）")
    overview(statics, DOMAINS[36:72], os.path.join(HERE, "全136域总览_037-072.png"), 6,
             "全 136 超能领域 · 分族拼板 2/4（sprite_037…sprite_072 · 尽燃 → 油灯）")
    overview(statics, DOMAINS[72:108], os.path.join(HERE, "全136域总览_073-108.png"), 6,
             "全 136 超能领域 · 分族拼板 3/4（sprite_073…sprite_108 · 火盆 → 炎啸）")
    overview(statics, DOMAINS[108:136], os.path.join(HERE, "全136域总览_109-136.png"), 6,
             "全 136 超能领域 · 分族拼板 4/4（sprite_109…sprite_136 · 啸天炎 → 火主）")


if __name__ == "__main__":
    main()
