"""把一批特效各取 6 帧拼成一张目检图（每行一条，行首写 id）。"""
import glob
import os
import sys

from PIL import Image, ImageDraw

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

BATCH = {
    "zhuohuan": "a_zone", "liaoyuan": "a_zone", "huozhao": "a_zone", "fenfeng": "a_zone",
    "liaoren": "b_edge", "ronggu": "b_edge", "hengsao": "b_edge",
    "furan": "c_self", "yujin": "c_self", "niepan": "c_self", "fentian": "c_self",
    "tuihuo": "c_self", "huibu": "c_self", "yuwen": "c_self", "liushi": "c_self",
}
SAMPLE = ("yinran", "yanghuo", "fengren", "xinhuo")
SCALE = 2
COLS = 6
LABEL_W = 92


def frame_dir(sid):
    if sid in SAMPLE:
        return os.path.join(REPO, "out", "_samples", sid)
    base = os.path.join(REPO, "out", "_render3", BATCH[sid])
    for cand in (os.path.join(base, sid), os.path.join(base, "px-tech-" + sid)):
        if glob.glob(os.path.join(cand, "f*.ppm")):
            return cand
    raise SystemExit("no frames: " + sid)


def main():
    ids = sys.argv[2:]
    out_path = sys.argv[1]
    rows = []
    for sid in ids:
        fs = sorted(glob.glob(os.path.join(frame_dir(sid), "f*.ppm")))
        n = len(fs)
        picks = [fs[min(n - 1, round(k * (n - 1) / float(COLS - 1)))] for k in range(COLS)]
        rows.append((sid, [Image.open(p).convert("RGB") for p in picks]))
    cw = max(im.size[0] for _, ims in rows for im in ims) * SCALE
    ch = max(im.size[1] for _, ims in rows for im in ims) * SCALE
    sheet = Image.new("RGB", (LABEL_W + COLS * cw, len(rows) * ch), (0, 0, 0))
    d = ImageDraw.Draw(sheet)
    for r, (sid, ims) in enumerate(rows):
        d.text((6, r * ch + 6), sid, fill=(0, 255, 0))
        for c, im in enumerate(ims):
            im = im.resize((im.size[0] * SCALE, im.size[1] * SCALE), Image.Resampling.NEAREST)
            sheet.paste(im, (LABEL_W + c * cw + (cw - im.size[0]) // 2, r * ch + (ch - im.size[1]) // 2))
    sheet.save(out_path)
    print(out_path, sheet.size)


if __name__ == "__main__":
    main()