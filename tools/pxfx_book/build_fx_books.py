#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
手绘组合帧书构建器（⑦一斩成龙 / ⑨推掌焰束 / ⑤下踏震地 共用素材）
素材源：用户认可的 slash8 样片（https://aka.doubaocdn.com/s/Mr7ItR8wU7 ，本地可用 --video 指定 mp4）。
流程：
  1. 用 ffmpeg 抽源帧（1280×720）→ 按暖色/白热/烟尘掩膜抠出火焰层（去背景/人物剪影，边缘干净，保留柔和 alpha）；
  2. 以施法者脚下为锚做 0.375 等比仿射（1280×720 → 480×270，锚点 canonical (100,232)，目标爆心 (353,177)）；
  3. 按压缩后的演出时间轴抽帧：longkou_flight(43 帧：起手斩弧→火环盘龙→龙身拉长锁敌) + longkou_blast(15 帧：命中爆焰→烟团余烬)；
  4. 从手绘帧裁出可复用图层：fire_orb(火球芯)、dragon_spear(龙身焰梭/掌心焰束)、fire_wave(贴地火浪)、blast_core(去掉龙尾的纯爆炸)；
  5. 以 RGBA4444 + 16bit RLE 打包 .pxb（运行时 PxFrameBook 流式解码，只保留当前帧，内存/耗时见报告）。

用法：python3 tools/pxfx_book/build_fx_books.py [--video /tmp/slash8.mp4] [--out GameResources/fx/ytbook]
"""
import argparse, os, subprocess, sys, tempfile
import numpy as np
from PIL import Image
from scipy import ndimage
from scipy.ndimage import distance_transform_edt, uniform_filter

CANON_W, CANON_H = 480, 270
SCALE = 0.375
SRC_ANCHOR_X, SRC_ANCHOR_Y = 266.0, 568.0   # 源片施法者脚下
DST_ANCHOR_X, DST_ANCHOR_Y = 100.0, 232.0   # 480×270 canonical 锚点

# 演出帧 → 源视频帧号(n, 0-based)。43 帧飞行 + 15 帧命中爆焰；24fps → 总时长 2.4167s，命中 1.7917s。
FLIGHT_N = [9, 10, 11] + [int(round(12 + i * (46 - 12) / 15.0)) for i in range(16)] + [47 + int(round(i * (68 - 47) / 23.0)) for i in range(24)]
BLAST_N = [70, 71, 72, 73, 74, 76, 78, 80, 83, 86, 90, 95, 102, 110, 119]


def extract_full(video, n, cache):
    p = os.path.join(cache, 'n%03d.png' % n)
    if not os.path.exists(p):
        subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', video, '-vf', 'select=eq(n\\,%d)' % n, '-vframes', '1', p], check=True)
    return Image.open(p).convert('RGB')


# ---------------------------------------------------------------------------
# 人形剪影剔除
# 源片里施法者/受击敌人都是纯黑剪影压在火光前：抠图后它们的像素 alpha≈0，直接在爆焰里"挖"出
# 一个黑色人形空洞（进游戏就是画面上多出一个黑色小人）。检测思路取"火光缺口"：
#   候选 = 暗且低暖的像素（人形/地面）  ∩  alpha 不亮（会成洞）  ∩  紧邻已点亮的火焰（洞在火里）
#          ∩  "灯光"就在附近（说明这块本该是火）  ∩ 人形活动带（施法者站位 / 受击者落地带）
# 只对成块且大小合理的连通域生效，然后膨胀 2px 吃掉抗锯齿边，再用最近邻像素内容回填（火补火、天补天）。
# ---------------------------------------------------------------------------
SIL_BANDS_SRC = (
    (150, 376, 392, 606),    # 施法者站位（源片，脚底 266,568）
    (938, 420, 1156, 606),   # 受击者带：站立鹿角怪（避开左侧仍在的龙身）
)


def fire_alpha(a):
    """暖色火焰 + 白热闪 + 暗棕烟尘 的 alpha 抠图。
    烟尘分支加了暖度/亮度下限（R 明显>B、不是纯黑），避免把暗色人物剪影当烟保留。"""
    R, G, B = a[..., 0], a[..., 1], a[..., 2]
    warm = R - B
    mn = np.minimum(np.minimum(R, G), B)
    mx = np.maximum(np.maximum(R, G), B)
    af = np.clip((warm - 18) / 38.0, 0, 1) * np.clip((R - 48) / 34.0, 0, 1)
    aw = np.clip((mn - 150) / 70.0, 0, 1)
    asmk = (np.clip((warm - 12) / 14.0, 0, 1) * np.clip((R - 40) / 26.0, 0, 1)
            * np.clip((135 - R) / 50.0, 0, 1) * np.clip((G - (B - 2)) / 10.0, 0, 1))
    al = np.maximum(np.maximum(af, aw), asmk * 0.80)
    al[(mx < 78.0) & (warm < 14.0)] = 0.0   # 纯黑低暖（人形剪影/背景）一律不保留
    return al


def silhouette_mask(a):
    """源片里"活物"（施法者/受击敌人）的剪影。

    判据 = 落在人形活动带内 ∩ 身处火光邻域 ∩ 明显暗于自身周围 31px 平均亮度。
    用"相对暗"而不是绝对暗值：爆炸帧里剪影会被白热泛光整体抬亮（mx 可到 130+），
    绝对阈值抓不到；相对判据对站立鹿角怪、被炸飞残影、地面 ragdoll 一致有效。
    """
    mx = np.clip(a, 0, 255).max(axis=2)
    fire_d = ndimage.binary_dilation(mx >= 118, iterations=16)
    band = np.zeros(mx.shape, bool)
    for x0, y0, x1, y1 in SIL_BANDS_SRC:
        band[y0:y1, x0:x1] = True
    local = uniform_filter(mx, size=31)
    m = band & fire_d & (mx < 205) & (mx < 0.88 * local)
    lab, num = ndimage.label(m)
    if num:
        sizes = ndimage.sum(m, lab, range(1, num + 1))
        keep = np.zeros(num + 1, bool)
        keep[1:] = sizes >= 150
        m = keep[lab]
    m = ndimage.binary_closing(m, structure=np.ones((7, 7)))
    return ndimage.binary_dilation(m, iterations=4)


def fill_masked(a, m, smooth=3):
    """掩膜区用"最近的非掩膜像素"整块回填，再在掩膜内做多轮 9x9 平滑。

    剪影周围是火焰/烟团，最近像素本身就是火色，于是回填得到的就是平滑火光，
    不会留黑边；平滑只作用在掩膜内，所以不会糊掉正常的火舌细节。
    """
    if not m.any():
        return a
    out = a.copy()
    idx = distance_transform_edt(m, return_distances=False, return_indices=True)
    ref = a[idx[0], idx[1]]
    out[m] = ref[m]
    for _ in range(max(1, smooth)):
        blur = np.stack([uniform_filter(out[..., c], size=9) for c in range(3)], axis=-1)
        out[m] = blur[m]
    return out


def canon_frame(video, n, cache, audit=None):
    a = np.asarray(extract_full(video, n, cache)).astype(np.float32)
    m = silhouette_mask(a)
    if m.any():
        a = fill_masked(a, m)
    al = fire_alpha(a)
    # 剔除冷色残留（源片灰蓝背景/剪影边缘抗锯齿），只保留暖色火焰与中性白热芯
    cool = np.clip((a[..., 2] - a[..., 0] - 6.0) / 10.0, 0.0, 1.0)
    al = al * (1.0 - cool)
    # 暖色火焰 B 绝不超过 R（白热芯仍为纯白），保证 4bit 量化后也无偏蓝像素
    a[..., 2] = np.minimum(a[..., 2], a[..., 0])
    rgba = np.dstack([a.astype(np.uint8), (al * 255).astype(np.uint8)])
    im = Image.fromarray(rgba, 'RGBA')
    ainv = 1.0 / SCALE
    tx = SRC_ANCHOR_X - DST_ANCHOR_X * ainv
    ty = SRC_ANCHOR_Y - DST_ANCHOR_Y * ainv
    arr = np.asarray(im).astype(np.float32)
    arr[..., :3] *= arr[..., 3:4] / 255.0   # premultiply 防暗边
    pm = Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), 'RGBA')
    out = pm.transform((CANON_W, CANON_H), Image.AFFINE, (ainv, 0, tx, 0, ainv, ty), resample=Image.BICUBIC)
    o = np.asarray(out).astype(np.float32)
    al2 = o[..., 3:4]
    o[..., :3] = np.where(al2 > 0, o[..., :3] * 255.0 / np.maximum(al2, 1e-3), 0)
    # 双三次插值在低 alpha 边缘会有通道过冲：清掉极低 alpha 毛边，并再次保证暖色 B≤R，杜绝灰蓝残点
    low = o[..., 3] < 12
    o[low] = 0
    o[..., 2] = np.minimum(o[..., 2], o[..., 0])
    img = Image.fromarray(np.clip(o, 0, 255).astype(np.uint8), 'RGBA')
    if audit is not None:
        audit.append((n, int(m.sum()), residual_silhouette(img)))
    return img


def residual_silhouette(im):
    """规范化帧里的人形剪影残留量：人形带内、alpha 可见、又暗又低暖的像素数（应为 0）。"""
    o = np.asarray(im.convert('RGBA')).astype(np.float32)
    a = o[..., 3]
    R, G, B = o[..., 0], o[..., 1], o[..., 2]
    mx = np.maximum(np.maximum(R, G), B)
    warm = R - B
    band = np.zeros(a.shape, bool)
    band[182:262, 232:400] = True   # 受击者落地带（规范画布）
    band[176:236, 80:132] = True    # 施法者站位（规范画布）
    return int(((a > 40) & (mx < 96) & (warm < 20) & band).sum())


# ---------- RGBA4444 + 16bit RLE 打包 ----------
def to16(im):
    a = np.asarray(im.convert('RGBA')).astype(np.uint16)
    r = (a[..., 0] >> 4) & 15
    g = (a[..., 1] >> 4) & 15
    b = (a[..., 2] >> 4) & 15
    al = (a[..., 3] >> 4) & 15
    return (r | (g << 4) | (b << 8) | (al << 12)).astype('<u2').ravel()


def pack_rle16(vals):
    out = bytearray()
    n = len(vals)
    i = 0
    while i < n:
        v = int(vals[i])
        j = i + 1
        while j < n and j - i < 128 and int(vals[j]) == v:
            j += 1
        if j - i >= 3:
            out.append(j - i - 1)
            out += int(v).to_bytes(2, 'little')
            i = j
            continue
        # literal
        start = i
        i += 1
        while i < n and i - start < 128:
            vv = int(vals[i])
            k = i + 1
            while k < n and k - i < 128 and int(vals[k]) == vv:
                k += 1
            if k - i >= 3:
                break
            i += 1
        cnt = i - start
        out.append(128 + (cnt - 1))
        for q in range(start, i):
            out += int(vals[q]).to_bytes(2, 'little')
    return bytes(out)



def feather_box(im, l=0.0, r=0.0, t=0.0, b=0.0):
    """裁切件边缘羽化（避免贴图方框硬边）：l/r/t/b 为各边淡出宽度占比（0..0.45）。"""
    a = np.asarray(im).astype(np.float32)
    h, w = a.shape[:2]
    fy = np.ones(h, np.float32)
    fx = np.ones(w, np.float32)
    def ramp(n, left, right):
        out = np.ones(n, np.float32)
        xs = np.arange(n, dtype=np.float32)
        if left > 0:
            m = left * n
            out *= np.clip(xs / max(m, 1e-3), 0, 1)
        if right > 0:
            m = right * n
            out *= np.clip((n - 1 - xs) / max(m, 1e-3), 0, 1)
        return out
    fx = ramp(w, l, r)
    fy = ramp(h, t, b)
    mask = np.outer(fy, fx)
    a[..., 3] *= mask
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), 'RGBA')


def feather_radial(im, cx, cy, rx, ry, inner=0.58, outer=0.98):
    """椭圆径向羽化（掌心火球这类从整幅爆焰里抠的小核心，收成圆形光团不露裁切边）。"""
    a = np.asarray(im).astype(np.float32)
    h, w = a.shape[:2]
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    d = np.sqrt(((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2)
    k = np.clip((outer - d) / max(outer - inner, 1e-3), 0, 1)
    k = k * k * (3 - 2 * k)
    a[..., 3] *= k
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), 'RGBA')


def write_pxb(path, frames):
    w, h = frames[0].size
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, 'wb') as f:
        f.write(b'PXFB')
        f.write(bytes([1]))
        f.write(int(w).to_bytes(2, 'little'))
        f.write(int(h).to_bytes(2, 'little'))
        f.write(len(frames).to_bytes(2, 'little'))
        for im in frames:
            data = pack_rle16(to16(im))
            f.write(len(data).to_bytes(4, 'little'))
            f.write(data)
    return os.path.getsize(path)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--video', default='/tmp/slash8.mp4')
    ap.add_argument('--url', default='https://aka.doubaocdn.com/s/Mr7ItR8wU7')
    ap.add_argument('--out', default='GameResources/fx/ytbook')
    args = ap.parse_args()
    repo = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
    outdir = args.out if os.path.isabs(args.out) else os.path.join(repo, args.out)

    video = args.video
    if not os.path.exists(video):
        video = os.path.join(tempfile.gettempdir(), 'slash8.mp4')
        if not os.path.exists(video):
            subprocess.run(['curl', '-L', '-s', '-o', video, args.url], check=True)
    cache = os.path.join(tempfile.gettempdir(), 'pxbook_src')
    os.makedirs(cache, exist_ok=True)

    need = sorted(set(FLIGHT_N + BLAST_N + [63, 67, 86]))
    audit = []
    src = {n: canon_frame(video, n, cache, audit) for n in need}
    audit.sort()
    bad = [x for x in audit if x[2] > 0]
    print('silhouette audit: %d frames, masked px total=%d, residual-silhouette frames=%d %s'
          % (len(audit), sum(x[1] for x in audit), len(bad), bad[:6]))

    flight = [src[n] for n in FLIGHT_N]
    blast = [src[n] for n in BLAST_N]
    # 纯爆炸裁切：480×270 去掉左侧龙尾（只留爆心右侧 240×250），锚点 = 爆心 (353,177) → crop 内 (113,157)
    blast_core = [feather_box(im.crop((240, 20, 480, 270)), l=0.34, r=0.12, t=0.12, b=0.12) for im in blast]
    orb = [feather_radial(src[86].crop((285, 135, 380, 225)), 47, 45, 45, 43)]   # 95×90 手绘火球芯（掌心蓄焰/弹头）
    spear = [feather_box(src[67].crop((150, 60, 405, 190)), l=0.30, r=0.20, t=0.24, b=0.26)]  # 255×130 龙身焰梭
    wave = [feather_box(src[63].crop((80, 70, 330, 175)), l=0.26, r=0.20, t=0.24, b=0.26)]    # 250×105 贴地火浪

    books = [
        ('longkou_flight', flight),
        ('longkou_blast', blast),
        ('blast_core', blast_core),
        ('fire_orb', orb),
        ('dragon_spear', spear),
        ('fire_wave', wave),
    ]
    manifest = {}
    for name, frames in books:
        p = os.path.join(outdir, name + '.pxb')
        sz = write_pxb(p, frames)
        manifest[name] = {'frames': len(frames), 'size': frames[0].size, 'bytes': sz}
        print('%-16s %2d frames %s  %6.1f KB  -> %s' % (name, len(frames), frames[0].size, sz / 1024.0, p))
    with open(os.path.join(outdir, 'manifest.json'), 'w', encoding='utf-8') as f:
        import json
        json.dump({'source': args.url, 'fps': 24, 'flight_n': FLIGHT_N, 'blast_n': BLAST_N,
                   'canon_anchor': [DST_ANCHOR_X, DST_ANCHOR_Y], 'blast_canon_center': [353, 177],
                   'books': manifest,
                   'silhouette_audit': {'frames': len(audit), 'masked_px_total': sum(x[1] for x in audit),
                                        'residual_frames': len(bad),
                                        'per_frame': [{'src': n, 'masked_px': m, 'residual': r} for n, m, r in audit]}},
                  f, ensure_ascii=False, indent=1)


if __name__ == '__main__':
    main()