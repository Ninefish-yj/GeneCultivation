#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""读写 .pxb 帧书（PXFB v1：16bit RGBA4444 + RLE）。"""
import struct
import numpy as np
from PIL import Image


def unpack_rle16(buf):
    out = []
    i = 0
    n = len(buf)
    while i < n:
        h = buf[i]
        i += 1
        if h < 128:
            cnt = h + 1
            v = struct.unpack_from('<H', buf, i)[0]
            i += 2
            out.extend([v] * cnt)
        else:
            cnt = h - 128 + 1
            for _ in range(cnt):
                out.append(struct.unpack_from('<H', buf, i)[0])
                i += 2
    return out


def read_pxb(path):
    with open(path, 'rb') as f:
        data = f.read()
    assert data[:4] == b'PXFB', 'not pxb'
    ver = data[4]
    w, h, n = struct.unpack_from('<HHH', data, 5)
    p = 11
    frames = []
    for _ in range(n):
        ln = struct.unpack_from('<I', data, p)[0]
        p += 4
        vals = unpack_rle16(data[p:p + ln])
        p += ln
        a = np.array(vals, dtype=np.uint16).reshape(h, w)
        r = ((a & 15) << 4).astype(np.uint8)
        g = (((a >> 4) & 15) << 4).astype(np.uint8)
        b = (((a >> 8) & 15) << 4).astype(np.uint8)
        al = (((a >> 12) & 15) << 4).astype(np.uint8)
        frames.append(Image.fromarray(np.dstack([r, g, b, al]), 'RGBA'))
    return frames


def to16arr(im):
    a = np.asarray(im.convert('RGBA')).astype(np.uint16)
    r = (a[..., 0] >> 4) & 15
    g = (a[..., 1] >> 4) & 15
    b = (a[..., 2] >> 4) & 15
    al = (a[..., 3] >> 4) & 15
    return (r | (g << 4) | (b << 8) | (al << 12))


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


def write_pxb(path, frames):
    w, h = frames[0].size
    with open(path, 'wb') as f:
        f.write(b'PXFB')
        f.write(bytes([1]))
        f.write(int(w).to_bytes(2, 'little'))
        f.write(int(h).to_bytes(2, 'little'))
        f.write(len(frames).to_bytes(2, 'little'))
        for im in frames:
            data = pack_rle16(to16arr(im).ravel())
            f.write(len(data).to_bytes(4, 'little'))
            f.write(data)
    return path
