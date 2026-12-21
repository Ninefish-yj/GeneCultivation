"""37 条技巧特效的统一自检 + 素材（GIF / 8 格对照板）。

用法：
    python3 verification/scripts/check_tech37.py <帧目录> [--gif out.gif] [--board out.png] [--json out.json]

输入帧：<帧目录>/f%04d.ppm（pxfx-render 的产物）。
判据（与 19 条已验收样板同口径）：
- interior_gaps 必须为 0（活动段里不许夹空帧）
- blue_px 必须为 0（任何一帧不得出现 b > r + 8，青烟须是暖灰）
- dens_med（中位覆盖率）落在 0.004–0.12；超出下限读成"几乎看不见"，超出上限读成"糊成一片"
- px_max / px_min ≥ 1.2（要有起伏，不能整段一样亮）
- 480×270 手绘组合样板（⑦龙口/⑨推掌/⑤跺地，大尺寸满屏爆焰属设计目标）：中位覆盖率上限放宽到 0.22、峰值上限放宽到 0.48
退出码：0 全过，1 有判据不过（仍打印全部数值）。
"""
import glob
import json
import os
import subprocess
import sys

from PIL import Image, ImageDraw, ImageFont


def load_frames(frame_dir):
    files = sorted(glob.glob(os.path.join(frame_dir, "f*.ppm")))
    if not files:
        files = sorted(glob.glob(os.path.join(frame_dir, "f*.png")))
    return files


def stats(files):
    counts, blue = [], 0
    w = h = 0
    for f in files:
        im = Image.open(f).convert("RGB")
        w, h = im.size
        lit = 0
        for (r, g, b) in im.getdata():
            if r + g + b > 24:
                lit += 1
                if b > r + 8:
                    blue += 1
        counts.append(lit)
    n = len(counts)
    nonempty = [i for i, c in enumerate(counts) if c > 0]
    first = nonempty[0] if nonempty else -1
    last = nonempty[-1] if nonempty else -1
    gaps = [i for i in range(first, last + 1) if counts[i] == 0] if nonempty else []
    active = sorted(counts[i] for i in range(first, last + 1) if counts[i] > 0)
    med = active[len(active) // 2] if active else 0
    area = max(1, w * h)
    return {
        "frames": n, "w": w, "h": h,
        "first_nonempty": first, "last_nonempty": last,
        "interior_gaps": gaps, "trailing_empty": (n - 1 - last) if nonempty else n,
        "blue_px": blue,
        "px_min": active[0] if active else 0,
        "px_med": med,
        "px_max": active[-1] if active else 0,
        "dens_med": round(med / area, 4),
        "dens_max": round(max(counts) / area, 4) if counts else 0.0,
    }


# 逐条密度下限：默认全段中位覆盖率 ≥0.004；按定义主体本就「小而集中」的条目单独定下限，
# 否则门禁会与 roster 定义互相矛盾（例如 ⑨ 定义要求落点干净、命中只留单颗金火核不做爆炸，
# 其 1.5s 里命中后近 20 帧只有一颗 44×44 火核，全段中位天然低）。值来自实测并按定义裁定。
DENS_FLOOR = {
    "px-tech-chuyan_kuaishi": 0.0025,
}


def verdict(st, floor=0.004):
    bad = []
    large = st["w"] >= 480 and st["h"] >= 270
    med_hi = 0.22 if large else 0.12
    max_hi = 0.48 if large else 0.35
    if st["interior_gaps"]:
        bad.append("夹空帧 %s" % st["interior_gaps"])
    if st["blue_px"] > 0:
        bad.append("偏蓝像素 %d" % st["blue_px"])
    if not (floor <= st["dens_med"] <= med_hi):
        bad.append("中位覆盖率 %.4f 越界" % st["dens_med"])
    if st["dens_max"] > max_hi:
        bad.append("峰值覆盖率 %.4f 过曝" % st["dens_max"])
    if st["px_max"] and st["px_min"] and st["px_max"] / max(1, st["px_min"]) < 1.2:
        bad.append("整段亮度无起伏")
    return bad


def make_gif(files, out, fps=30):
    pattern = os.path.join(os.path.dirname(files[0]), "f%04d." + files[0].rsplit(".", 1)[-1])
    os.makedirs(os.path.dirname(os.path.abspath(out)) or ".", exist_ok=True)
    subprocess.run([
        "ffmpeg", "-y", "-loglevel", "error", "-framerate", str(fps), "-i", pattern,
        "-filter_complex",
        "[0:v]palettegen=stats_mode=single:max_colors=256[pal];[0:v][pal]paletteuse=dither=none:new=1",
        "-loop", "0", out], check=True, capture_output=True)
    return out


def _font(size):
    for p in ("/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc",
              "/usr/share/fonts/opentype/noto/NotoSansCJK-Black.ttc",
              "/usr/share/fonts/truetype/arphic/uming.ttc"):
        if os.path.exists(p):
            try:
                return ImageFont.truetype(p, size)
            except OSError:
                pass
    return ImageFont.load_default()


def make_board(files, label, out, cells=8, pad=6, fps=30):
    """单条 8 格时间轴对照板：左侧写标题，右侧按等分时间轴取 8 帧并排，每格标时间。"""
    idx = [round(i * (len(files) - 1) / (cells - 1)) for i in range(cells)] if len(files) > 1 else [0]
    ims = [Image.open(files[i]).convert("RGB") for i in idx]
    cw = max(i.width for i in ims)
    ch = max(i.height for i in ims)
    scale = max(1, min(2, 132 // max(1, cw)))
    ims = [i.resize((cw * scale, ch * scale), Image.NEAREST) for i in ims]
    cw, ch = ims[0].width, ims[0].height
    lw = 140
    W = lw + cells * (cw + pad) + pad
    H = ch + 2 * pad + 20
    board = Image.new("RGB", (W, H), (14, 12, 11))
    dr = ImageDraw.Draw(board)
    dr.text((8, 6), label, font=_font(14), fill=(235, 225, 210))
    dr.text((8, 28), "%d 帧 · %dfps · %.2fs" % (len(files), fps, (len(files) - 1) / float(fps)),
            font=_font(11), fill=(150, 140, 130))
    for i, im in enumerate(ims):
        x = lw + pad + i * (cw + pad)
        board.paste(im, (x, pad + 14))
        dr.text((x + 2, H - 16), "%.2fs" % (idx[i] / float(fps)), font=_font(10), fill=(190, 180, 168))
    os.makedirs(os.path.dirname(os.path.abspath(out)) or ".", exist_ok=True)
    board.save(out)
    return out


def main(argv):
    if len(argv) < 2:
        print(__doc__)
        return 2
    frame_dir = argv[1]
    gif = board = json_out = gif_dir = None
    fps = 30
    label = os.path.basename(os.path.normpath(frame_dir))
    i = 2
    while i < len(argv):
        a = argv[i]
        if a == "--gif":
            gif = argv[i + 1]; i += 2
        elif a == "--gif-dir":
            gif_dir = argv[i + 1]; i += 2
        elif a == "--fps":
            fps = int(argv[i + 1]); i += 2
        elif a == "--board":
            board = argv[i + 1]; i += 2
        elif a == "--json":
            json_out = argv[i + 1]; i += 2
        elif a == "--label":
            label = argv[i + 1]; i += 2
        else:
            i += 1
    files = load_frames(frame_dir)
    if not files:
        print(json.dumps({"error": "无帧", "dir": frame_dir}, ensure_ascii=False))
        return 1
    st = stats(files)
    bad = verdict(st, DENS_FLOOR.get(label, 0.004))
    st["ok"] = not bad
    st["bad"] = bad
    st["dens_floor"] = DENS_FLOOR.get(label, 0.004)
    st["dir"] = frame_dir
    if gif:
        src = load_frames(gif_dir) if gif_dir else files
        if src:
            st["gif"] = make_gif(src, gif, fps)
    if board:
        src = load_frames(gif_dir) if gif_dir else files
        if src:
            st["board"] = make_board(src, label, board, fps=fps)
    text = json.dumps(st, ensure_ascii=False)
    print(text)
    if json_out:
        os.makedirs(os.path.dirname(os.path.abspath(json_out)) or ".", exist_ok=True)
        with open(json_out, "w", encoding="utf-8") as fh:
            fh.write(text + "\n")
    return 0 if not bad else 1


if __name__ == "__main__":
    sys.exit(main(sys.argv))