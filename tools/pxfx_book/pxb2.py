#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""PXFB v2：「8bit 索引帧」帧书（4bit 色板序号 + 4bit alpha，逐帧裁透明边 + RLE + zlib）。

为什么升级（相对 v1 = 16bit RGBA4444 + RLE）：
  * 手绘火特效的色阶是有限的（我们每条只给 8~9 阶色板），存 12bit 彩色是浪费。
    一像素只要「色板第几阶(0..15) + 覆盖率(0..15)」= 1 字节，比 RGBA4444 的 2 字节**再省一半**。
  * 逐帧裁掉透明边：480×270 的整屏帧里有效像素常常不到 15%，裁边后 RLE 长度直接降一个量级。
    裁边不改画面：帧书仍记录原画布尺寸，帧里存包围盒 (ox,oy,w,h)，运行时把包围盒贴回原位，
    调用方的锚点/坐标一律不用改。
  * 整本再 zlib 一遍：RLE 只吃行内重复，zlib 还能吃跨行/跨帧的重复。

文件布局：
    b'PXFB' | ver=2 | flags=1(zlib) | zlib( payload )
    payload :=
        u16 w, u16 h, u16 nFrames, u16 nSlots,
        nSlots * u16 slot->frame,
        nFrames * { u16 ox, u16 oy, u16 w, u16 h, u32 len, len bytes RLE }
    RLE 控制字节与 v1 同构：<128 → 重复 (ctrl+1) 次、后跟 1 字节值；
                          >=128 → 字面量 (ctrl-128+1) 字节。

兼容：v1 书照旧能读（PxFrameBook 里按 ver 分支），本模块只负责 v2 的读写与转换。
"""
import struct
import sys
import zlib

import numpy as np


def pack_frame_index(im):
    """PIL RGBA → (idx4, a4) 打包的 8bit 数组，口径与 PxFrameBook.Decode 完全一致。

    v1 是 RGBA4444，运行时解码 `nibble*17`；这里取同一个 nibble（R>>4、A>>4），
    因此 v2 解码出来的画面与 v1 逐像素相同（tests/PixelFxSheetTests 会一起盯着）。
    """
    a = np.asarray(im.convert('RGBA')).astype(np.uint16)
    idx = (a[..., 0] >> 4) & 15
    al = (a[..., 3] >> 4) & 15
    return ((idx << 4) | al).astype(np.uint8)


def trim_bbox(arr):
    """返回 (ox,oy,w,h)：alpha nibble > 0 的包围盒；全透明帧返回 0,0,0,0。"""
    al = (arr & 15)
    rows = np.flatnonzero(al.any(axis=1))
    if rows.size == 0:
        return 0, 0, 0, 0
    cols = np.flatnonzero(al.any(axis=0))
    oy, y1 = int(rows[0]), int(rows[-1]) + 1
    ox, x1 = int(cols[0]), int(cols[-1]) + 1
    return ox, oy, x1 - ox, y1 - oy


def rle8_encode(buf):
    """1 字节像素的 RLE（与 v1 的 16bit 版同构，只是值宽 1 字节）。"""
    out = bytearray()
    n = len(buf)
    i = 0
    while i < n:
        v = buf[i]
        j = i + 1
        while j < n and j - i < 128 and buf[j] == v:
            j += 1
        if j - i >= 3:
            out.append(j - i - 1)
            out.append(v)
            i = j
            continue
        start = i
        i += 1
        while i < n and i - start < 128:
            vv = buf[i]
            k = i + 1
            while k < n and k - i < 128 and buf[k] == vv:
                k += 1
            if k - i >= 3:
                break
            i += 1
        cnt = i - start
        out.append(128 + (cnt - 1))
        out += bytes(buf[start:i])
    return bytes(out)


def rle8_decode(data, total):
    out = bytearray(total)
    filled = 0
    p = 0
    n = len(data)
    while filled < total and p < n:
        ctrl = data[p]
        p += 1
        if ctrl < 128:
            cnt = ctrl + 1
            if p >= n:
                break
            v = data[p]
            p += 1
            end = min(total, filled + cnt)
            out[filled:end] = bytes([v]) * (end - filled)
            filled = end
        else:
            cnt = ctrl - 128 + 1
            end = min(total, filled + cnt)
            take = end - filled
            if p + take > n:
                take = max(0, n - p)
                end = filled + take
            out[filled:end] = data[p:p + take]
            p += take
            filled = end
    return bytes(out)


def pack_frame_color(im):
    """PIL RGBA → RGBA4444 的 uint16 数组（真彩素材用；与 v1 的 to16arr 完全一致）。"""
    a = np.asarray(im.convert('RGBA')).astype(np.uint16)
    r = (a[..., 0] >> 4) & 15
    g = (a[..., 1] >> 4) & 15
    b = (a[..., 2] >> 4) & 15
    al = (a[..., 3] >> 4) & 15
    return ((r | (g << 4) | (b << 8) | (al << 12))).astype(np.uint16)


def rle16_encode(vals):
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
            out += v.to_bytes(2, 'little')
            i = j
            continue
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
        out.append(128 + (i - start - 1))
        for q in range(start, i):
            out += int(vals[q]).to_bytes(2, 'little')
    return bytes(out)


def rle16_decode(data, total):
    out = np.zeros(total, np.uint16)
    filled = 0
    p = 0
    n = len(data)
    while filled < total and p < n:
        ctrl = data[p]
        p += 1
        if ctrl < 128:
            cnt = ctrl + 1
            if p + 2 > n:
                break
            v = data[p] | (data[p + 1] << 8)
            p += 2
            end = min(total, filled + cnt)
            out[filled:end] = v
            filled = end
        else:
            cnt = ctrl - 128 + 1
            for _ in range(cnt):
                if filled >= total or p + 2 > n:
                    break
                out[filled] = data[p] | (data[p + 1] << 8)
                filled += 1
                p += 2
    return out


def build_v2_color(frames, trim=True, dedupe=True, frame_zlib=False):
    """真彩（RGBA4444）版本：给手绘素材帧书用——它们有上千种颜色，压成 16 阶会掉观感。

    等价性：像素仍是 RGBA4444 的 nibble，运行时解码 `nibble*17`，与 v1 **逐像素完全相同**；
    省下来的体积来自"逐帧裁透明边 + zlib"，不来自降色深。
    frame_zlib=True（v2 flags bit2）→ 每帧 RLE 再单独 zlib：运行时只需常驻压缩帧（≈文件体积），
    不必把整本解压后的 RLE payload 常驻内存（真彩整段书 payload ≈ 2× 文件体积，会顶爆 B5 常驻 ≤12MB）。
    """
    packed = [pack_frame_color(f) for f in frames]
    h0, w0 = packed[0].shape
    entries = []
    slots = []
    seen = {}
    for arr in packed:
        if trim:
            al = (arr >> 12) & 15
            rows = np.flatnonzero(al.any(axis=1))
            cols = np.flatnonzero(al.any(axis=0))
            if rows.size == 0:
                ox, oy, w, h = 0, 0, 0, 0
            else:
                ox, oy = int(cols[0]), int(rows[0])
                w, h = int(cols[-1]) + 1 - ox, int(rows[-1]) + 1 - oy
        else:
            ox, oy, w, h = 0, 0, arr.shape[1], arr.shape[0]
        sub = arr[oy:oy + h, ox:ox + w] if h and w else np.zeros((0, 0), np.uint16)
        raw = sub.tobytes()
        key = (ox, oy, w, h, raw)
        if dedupe and key in seen:
            slots.append(seen[key])
            continue
        rle = rle16_encode(sub.ravel())
        if frame_zlib:
            rle = zlib.compress(rle, 6)
        if dedupe:
            seen[key] = len(entries)
        entries.append((ox, oy, w, h, rle))
        slots.append(len(entries) - 1)

    payload = bytearray()
    payload += struct.pack('<HHHH', w0, h0, len(entries), len(slots))
    for s in slots:
        payload += struct.pack('<H', s)
    for (ox, oy, w, h, rle) in entries:
        payload += struct.pack('<HHHHI', ox, oy, w, h, len(rle))
        payload += rle
    return bytes(payload), {'frames': len(frames), 'stored': len(entries), 'slots': len(slots),
                            'canvas': (w0, h0)}


def build_v2_color_grouped(frames, trim=True, dedupe=True, group=8):
    """真彩（RGBA4444）分组 zlib 版（v2 flags bit3）：每 group 帧的 RLE 拼一起再 zlib。

    为什么分组而不是整本一个流 / 逐帧一个流：
      * 整本解压常驻 → 真彩 payload ≈ 2× 文件体积（3.4MB 书 → 7.1MB 常驻），mem_books 顶爆 12MB；
      * 逐帧 zlib → 内存=文件体积，但每帧一次 inflate 固定开销 ~0.53ms，avg_ms 1.0→1.6 超 B3；
      * 分组（8 帧/组）→ 常驻=压缩帧 + 当前 1 组解压缓冲（~0.7MB），inflate 摊到 0.07ms/帧。
    布局：header(w,h,nf,ns) + slots + 每存储帧 (ox,oy,w,h,len_uncompressed) + gcount + 每 group (first_fid,count)
          + 每 group (clen<uint32> + zlib 流)。
    """
    packed = [pack_frame_color(f) for f in frames]
    h0, w0 = packed[0].shape
    entries = []
    slots = []
    seen = {}
    for arr in packed:
        if trim:
            al = (arr >> 12) & 15
            rows = np.flatnonzero(al.any(axis=1))
            cols = np.flatnonzero(al.any(axis=0))
            if rows.size == 0:
                ox, oy, w, h = 0, 0, 0, 0
            else:
                ox, oy = int(cols[0]), int(rows[0])
                w, h = int(cols[-1]) + 1 - ox, int(rows[-1]) + 1 - oy
        else:
            ox, oy, w, h = 0, 0, arr.shape[1], arr.shape[0]
        sub = arr[oy:oy + h, ox:ox + w] if h and w else np.zeros((0, 0), np.uint16)
        raw = sub.tobytes()
        key = (ox, oy, w, h, raw)
        if dedupe and key in seen:
            slots.append(seen[key])
            continue
        rle = rle16_encode(sub.ravel())
        if dedupe:
            seen[key] = len(entries)
        entries.append((ox, oy, w, h, rle))
        slots.append(len(entries) - 1)

    payload = bytearray()
    payload += struct.pack('<HHHH', w0, h0, len(entries), len(slots))
    for sl in slots:
        payload += struct.pack('<H', sl)
    for (ox, oy, w, h, rle) in entries:
        payload += struct.pack('<HHHHI', ox, oy, w, h, len(rle))
    gs = max(1, int(group))
    groups = []
    for i in range(0, len(entries), gs):
        part = entries[i:i + gs]
        raw = b''.join(e[4] for e in part)
        groups.append((i, len(part), zlib.compress(raw, 6)))
    payload += struct.pack('<H', len(groups))
    for (first, cnt, _blob) in groups:
        payload += struct.pack('<HH', first, cnt)
    for (_first, _cnt, blob) in groups:
        payload += struct.pack('<I', len(blob))
        payload += blob
    return bytes(payload), {'frames': len(frames), 'stored': len(entries), 'slots': len(slots),
                            'canvas': (w0, h0), 'groups': len(groups)}


def build_v2(frames, trim=True, dedupe=True):
    """[(PIL.Image)] → (payload_bytes, stats)

    dedupe：完全相同（同包围盒+同像素）的帧只存一份，另建 slot→frame 索引表。
    播控仍按 slot 走，帧数/节拍完全不变。
    """
    packed = [pack_frame_index(f) for f in frames]
    h0, w0 = packed[0].shape
    entries = []      # (ox,oy,w,h,rle_bytes)
    slots = []
    seen = {}
    for arr in packed:
        if trim:
            ox, oy, w, h = trim_bbox(arr)
        else:
            ox, oy, w, h = 0, 0, arr.shape[1], arr.shape[0]
        sub = arr[oy:oy + h, ox:ox + w] if h and w else np.zeros((0, 0), np.uint8)
        raw = sub.tobytes()
        key = (ox, oy, w, h, raw)
        if dedupe and key in seen:
            slots.append(seen[key])
            continue
        rle = rle8_encode(raw)
        e = (ox, oy, w, h, rle)
        if dedupe:
            seen[key] = len(entries)
        entries.append(e)
        slots.append(len(entries) - 1)

    payload = bytearray()
    payload += struct.pack('<HHHH', w0, h0, len(entries), len(slots))
    for s in slots:
        payload += struct.pack('<H', s)
    for (ox, oy, w, h, rle) in entries:
        payload += struct.pack('<HHHHI', ox, oy, w, h, len(rle))
        payload += rle
    stats = {'frames': len(frames), 'stored': len(entries), 'slots': len(slots),
             'canvas': (w0, h0)}
    return bytes(payload), stats


def write_v2(path, frames, trim=True, dedupe=True, mode='index', frame_zlib=False, group_zlib=False):
    """mode='index' → 8bit 索引帧（给共享图集/索引帧书，色深 4+4）；
    mode='color' → RGBA4444 真彩帧（给手绘素材帧书，只裁边 + zlib，不降色深）；
    frame_zlib=True（仅 color）→ 每帧 RLE 再单独 zlib（v2 flags bit2），常驻≈文件体积；
    group_zlib=True（仅 color）→ 每 group 帧拼一起再 zlib（v2 flags bit3），常驻≈文件体积+一组解压缓冲，inflate 摊薄。"""
    if mode == 'color':
        if group_zlib:
            payload, stats = build_v2_color_grouped(frames, trim=trim, dedupe=dedupe)
            flags = 1 | 2 | 8
        else:
            payload, stats = build_v2_color(frames, trim=trim, dedupe=dedupe, frame_zlib=frame_zlib)
            flags = 1 | 2 | (4 if frame_zlib else 0)
    else:
        payload, stats = build_v2(frames, trim=trim, dedupe=dedupe)
        flags = 1
    stats['mode'] = mode
    blob = b'PXFB' + bytes([2, flags]) + zlib.compress(payload, 9)
    with open(path, 'wb') as f:
        f.write(blob)
    stats['bytes'] = len(blob)
    return stats


def read_v2(path):
    """→ (w, h, [(ox,oy,w,h,arr)], slots)。mode=index 时 arr 是 8bit 索引、mode=color 时是 uint16 4444。"""
    with open(path, 'rb') as f:
        blob = f.read()
    if blob[:4] != b'PXFB' or blob[4] != 2:
        raise ValueError('not a pxb v2: ' + path)
    flags = blob[5]
    payload = zlib.decompress(blob[6:]) if flags & 1 else blob[6:]
    w, h, nf, ns = struct.unpack_from('<HHHH', payload, 0)
    p = 8
    slots = list(struct.unpack_from('<%dH' % ns, payload, p))
    p += 2 * ns
    frames = []
    if flags & 8:
        # 分组 zlib（真彩）：每存储帧 (ox,oy,w,h,len_uncompressed) + 组表 + 组流
        meta = []
        for _ in range(nf):
            ox, oy, fw, fh, ln = struct.unpack_from('<HHHHI', payload, p)
            p += 12
            meta.append((ox, oy, fw, fh, ln))
        gcount = struct.unpack_from('<H', payload, p)[0]; p += 2
        gt = []
        for _ in range(gcount):
            first, cnt = struct.unpack_from('<HH', payload, p); p += 4
            gt.append((first, cnt))
        out = [None] * nf
        for (first, cnt) in gt:
            clen = struct.unpack_from('<I', payload, p)[0]; p += 4
            raw = zlib.decompress(payload[p:p + clen]); p += clen
            q = 0
            for fid in range(first, first + cnt):
                ox, oy, fw, fh, ln = meta[fid]
                arr = np.zeros((h, w), np.uint16)
                if fw and fh:
                    arr[oy:oy + fh, ox:ox + fw] = rle16_decode(raw[q:q + ln], fw * fh).reshape(fh, fw)
                q += ln
                out[fid] = (ox, oy, fw, fh, arr)
        frames = out
        return w, h, frames, slots
    for _ in range(nf):
        ox, oy, fw, fh, ln = struct.unpack_from('<HHHHI', payload, p)
        p += 12
        if flags & 2:
            chunk = zlib.decompress(payload[p:p + ln]) if (flags & 4) else payload[p:p + ln]
            raw = rle16_decode(chunk, fw * fh)
            p += ln
            arr = np.zeros((h, w), np.uint16)
            if fw and fh:
                arr[oy:oy + fh, ox:ox + fw] = raw.reshape(fh, fw)
        else:
            raw = rle8_decode(payload[p:p + ln], fw * fh)
            p += ln
            arr = np.zeros((h, w), np.uint8)
            if fw and fh:
                arr[oy:oy + fh, ox:ox + fw] = np.frombuffer(raw, np.uint8).reshape(fh, fw)
        frames.append((ox, oy, fw, fh, arr))
    return w, h, frames, slots


def read_any(path):
    """读任意版本的 .pxb → [PIL RGBA Image]（v1 直通；v2 按 mode 还原）。"""
    import os
    from PIL import Image
    with open(path, 'rb') as f:
        head = f.read(5)
    if head[:4] == b'PXFB' and len(head) == 5 and head[4] == 2:
        w, h, frames, slots = read_v2(path)
        is_color = (open(path, 'rb').read(6)[5] & 2) != 0
        out = []
        for s in slots:
            arr = frames[s][4]
            out.append(Image.fromarray(to_rgba16(arr) if is_color else to_rgba(arr), 'RGBA'))
        return out
    import sys
    sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
    from pxb_io import read_pxb
    return read_pxb(path)


def to_rgba16(arr16):
    """RGBA4444 数组 → RGBA（nibble*17），与 v1 解码口径一致。"""
    a = arr16.astype(np.uint16)
    r = (a & 15) * 17
    g = ((a >> 4) & 15) * 17
    b = ((a >> 8) & 15) * 17
    al = ((a >> 12) & 15) * 17
    return np.dstack([r, g, b, al]).astype(np.uint8)


def to_rgba(arr8):
    """8bit 索引数组 → RGBA（nibble*17，与 v1 解码口径一致）。"""
    idx = (arr8 >> 4).astype(np.uint16) * 17
    al = (arr8 & 15).astype(np.uint16) * 17
    return np.dstack([idx, idx, idx, al]).astype(np.uint8)


def main():
    import argparse
    import os
    sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
    from pxb_io import read_pxb

    ap = argparse.ArgumentParser()
    ap.add_argument('src')
    ap.add_argument('dst')
    ap.add_argument('--no-trim', action='store_true')
    ap.add_argument('--no-dedupe', action='store_true')
    ap.add_argument('--mode', choices=['index', 'color'], default='index')
    args = ap.parse_args()

    frames = read_pxb(args.src)
    before = os.path.getsize(args.src)
    st = write_v2(args.dst, frames, trim=not args.no_trim, dedupe=not args.no_dedupe, mode=args.mode)
    print('%-28s %8.1f KB → %8.1f KB  (%.0f%%)  mode=%s frames=%d stored=%d slots=%d' % (
        os.path.basename(args.src), before / 1024.0, st['bytes'] / 1024.0,
        100.0 * st['bytes'] / before, args.mode, st['frames'], st['stored'], st['slots']))


if __name__ == '__main__':
    main()
