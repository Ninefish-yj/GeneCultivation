"""按 roster 定义的五阶段节拍，从渲染帧里取代表帧拼「定义→阶段→实际帧」对照条。

用法：
    python3 verification/scripts/stage_strobe.py <帧目录> <输出png> --label <名> --stages "名:起s-止s,名:起s-止s,..." [--fps 30]

每个阶段取 1 帧（阶段中点；蓄势/收尾取靠近端点的一帧），格下标注
「阶段名 起–止s · fNN · N帧」，方便逐条核对实现是否落在定义的时间轴上。
"""
import os
import sys

from PIL import Image, ImageDraw, ImageFont


def _font(size):
    for p in ("/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc",
              "/usr/share/fonts/truetype/arphic/uming.ttc"):
        if os.path.exists(p):
            try:
                return ImageFont.truetype(p, size)
            except OSError:
                pass
    return ImageFont.load_default()


def main(argv):
    frame_dir, out = argv[1], argv[2]
    label, stages_s, fps = os.path.basename(os.path.normpath(frame_dir)), "", 30
    i = 3
    while i < len(argv):
        if argv[i] == "--label":
            label = argv[i + 1]; i += 2
        elif argv[i] == "--stages":
            stages_s = argv[i + 1]; i += 2
        elif argv[i] == "--fps":
            fps = int(argv[i + 1]); i += 2
        else:
            i += 1
    files = sorted(f for f in os.listdir(frame_dir) if f.endswith(".ppm"))
    stages = []
    for seg in stages_s.split(","):
        name, rng = seg.split(":")
        a, b = rng.split("-")
        stages.append((name, float(a), float(b)))

    cells = []
    for name, a, b in stages:
        fa = int(round(a * fps))
        fb = min(int(round(b * fps)) - 1, len(files) - 1)
        pick = fa if b - a <= 0.12 else (fa + fb) // 2
        pick = max(0, min(pick, len(files) - 1))
        cells.append((name, a, b, pick))

    ims = [Image.open(os.path.join(frame_dir, files[c[3]])).convert("RGB").resize((240, 135), Image.NEAREST)
           for c in cells]
    cw, ch, pad, head, foot = 240, 135, 8, 26, 34
    W = pad + len(ims) * (cw + pad)
    H = head + ch + foot + pad
    board = Image.new("RGB", (W, H), (14, 12, 11))
    d = ImageDraw.Draw(board)
    d.text((pad, 6), "%s · 定义→阶段→实际帧（%d 帧 @%dfps）" % (label, len(files), fps),
           font=_font(14), fill=(235, 225, 210))
    for i2, (im, (name, a, b, pf)) in enumerate(zip(ims, cells)):
        x = pad + i2 * (cw + pad)
        board.paste(im, (x, head))
        nf = max(1, int(round(b * fps)) - int(round(a * fps)))
        d.text((x + 2, head + ch + 4), "%s %.2f–%.2fs" % (name, a, b), font=_font(11), fill=(214, 200, 182))
        d.text((x + 2, head + ch + 18), "f%03d · %d 帧" % (pf, nf), font=_font(11), fill=(150, 138, 126))
    os.makedirs(os.path.dirname(os.path.abspath(out)) or ".", exist_ok=True)
    board.save(out)
    print(out)
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv))
