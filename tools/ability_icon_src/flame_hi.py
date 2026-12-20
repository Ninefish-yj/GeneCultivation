#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""火焰纹章高清矢量渲染器（纯开发工具，不参与构建/打包）。

与旧 32×32 `flame_kit.Grid` 同一套绘图语义（32 单位坐标空间的贝塞尔火舌 / 卷涡 /
刻刀镂空 / 左右镜像），但栅格化改为高分辨率抗锯齿浮点覆盖度：

    · 画布：32 单位坐标 → 内部 1024×1024 覆盖度缓冲（32 px / 单位）
      · 折线火舌：逐段解析覆盖度 cov = clip(0.5 + (w/2 - d), 0, 1)，沿程宽度剖面同 flame_kit
      · 圆 / 环：解析距离场覆盖度
      · 椭圆 / 矩形 / 多边形：4×4 超采样
      · 并集 alpha = 1-(1-a)(1-m)；刻刀（cut=True）alpha *= 1-m —— 软边镂空
    · 输出：2×2 盒式下采样到 512×512，得到平滑抗锯齿边缘
    · 着色：实心块面 + 竖向/内芯「热场」映射 深红→橙红→橙金 渐变；
      火主 sprite_136 用专属深红+暖金主色风格

坐标与角度：x 向右 0..32，y 向下 0..32（中心 16,16）；角度为度，0=右(+x)、90=下(+y)、-90=上。
四周 1~2 单位留透明边距（validate 会检查）。

用法（由 tools/ability_icons.py render 调用）：

    from flame_hi import HiGrid, colorize, export_png
    g = HiGrid()
    draw_fn(g)                 # g01~g07.py 里的 iNNN(g)
    rgba = export_png(g, out_path, style="fire" | "lord")
"""
import math

import numpy as np

UNIT = 32.0          # 设计坐标空间（单位）
CX = 16.0            # 设计坐标中心 / 左右镜像轴
CY = 16.0
OUT_SIZE = 512       # 输出 PNG 边长
SUPERSAMPLE = 2      # 内部超采样倍数（1024 → 512）


# ------------------------------------------------------------ 曲线取样
def _quad(p0, p1, p2, steps=240):
    t = np.linspace(0.0, 1.0, steps)[:, None]
    p0, p1, p2 = np.asarray(p0, float), np.asarray(p1, float), np.asarray(p2, float)
    return (1 - t) ** 2 * p0 + 2 * (1 - t) * t * p1 + t ** 2 * p2


def _cubic(p0, p1, p2, p3, steps=280):
    t = np.linspace(0.0, 1.0, steps)[:, None]
    p0, p1, p2, p3 = (np.asarray(p, float) for p in (p0, p1, p2, p3))
    return ((1 - t) ** 3 * p0 + 3 * (1 - t) ** 2 * t * p1
            + 3 * (1 - t) * t ** 2 * p2 + t ** 3 * p3)


def _spiral(cx, cy, r0, r1, a0, a1, steps=320, power=1.0):
    t = np.linspace(0.0, 1.0, steps)
    r = r0 + (r1 - r0) * t ** power
    a = np.radians(a0 + (a1 - a0) * t)
    return np.stack([cx + r * np.cos(a), cy + r * np.sin(a)], axis=1)


# ------------------------------------------------------------ 画布
class HiGrid:
    """与 flame_kit.Grid 同接口的高分辨率浮点覆盖度画布（坐标为 32 单位设计坐标）。"""

    def __init__(self, out_size=OUT_SIZE, ss=SUPERSAMPLE):
        self.out_size = out_size
        self.ss = ss
        self.n = out_size * ss            # 内部画布边长（px）
        self.scale = self.n / UNIT        # 每设计单位对应 px 数
        self.alpha = np.zeros((self.n, self.n), dtype=np.float32)  # [y, x]
        self.mirror = False
        self._buf = np.zeros((self.n, self.n), dtype=np.float32)

    # ---- 底层 ----
    def _apply(self, mask, cut=False):
        """把形状覆盖度 mask（整幅或局部，float 0..1）并入/刻出画布。"""
        if self.mirror:
            mask = np.maximum(mask, mask[:, ::-1])
        if cut:
            self.alpha *= (1.0 - mask)
        else:
            self.alpha = 1.0 - (1.0 - self.alpha) * (1.0 - mask)
        return self

    def _apply_local(self, m, xa, xb, ya, yb, cut=False):
        buf = self._buf
        buf.fill(0.0)
        buf[ya:yb, xa:xb] = m
        if self.mirror:
            buf[:, :] = np.maximum(buf, buf[:, ::-1])
        if cut:
            self.alpha *= (1.0 - buf)
        else:
            self.alpha = 1.0 - (1.0 - self.alpha) * (1.0 - buf)
        return self

    def _bbox(self, x0, y0, x1, y1):
        n = self.n
        xa = max(0, int(math.floor(x0)))
        xb = min(n, int(math.ceil(x1)))
        ya = max(0, int(math.floor(y0)))
        yb = min(n, int(math.ceil(y1)))
        return xa, xb, ya, yb

    # ---- 画笔 ----
    def stroke(self, pts, w0, w1=None, taper=1.4, wmid=None, wmid_at=0.45, cut=False):
        """折线火舌：pts 为途经点（设计坐标）；宽度沿程 w0→w1（taper 收尖陡度），
        wmid 非 None 时改为「叶形/火舌形」宽度剖面：w0 →(t=wmid_at) wmid →(t=1) w1。"""
        S = self.scale
        P = np.asarray(pts, float) * S
        if w1 is None:
            w1 = w0
        w0p, w1p = w0 * S, w1 * S
        wmp = None if wmid is None else wmid * S
        wmaxp = max(w0p, w1p, wmp if wmp is not None else 0.0)
        seg = np.linalg.norm(np.diff(P, axis=0), axis=1)
        cum = np.concatenate([[0.0], np.cumsum(seg)])
        total = float(cum[-1]) or 1.0
        pad = wmaxp / 2.0 + 2.0
        xa, xb, ya, yb = self._bbox(P[:, 0].min() - pad, P[:, 1].min() - pad,
                                    P[:, 0].max() + pad, P[:, 1].max() + pad)
        if xa >= xb or ya >= yb:
            return self
        m = np.zeros((yb - ya, xb - xa), dtype=np.float32)
        gx = np.arange(xa, xb, dtype=np.float32) + 0.5
        gy = np.arange(ya, yb, dtype=np.float32) + 0.5
        for i in range(len(P) - 1):
            a = P[i]
            b = P[i + 1]
            ab = b - a
            l2 = float(ab @ ab)
            if l2 < 1e-9:
                continue
            ln = math.sqrt(l2)
            # 该段局部包围盒
            rmax = (max(w0p, w1p, wmp if wmp is not None else 0.0)) / 2.0 + 2.0
            sx0 = max(xa, int(math.floor(min(a[0], b[0]) - rmax))) - xa
            sx1 = min(xb, int(math.ceil(max(a[0], b[0]) + rmax)) + 1) - xa
            sy0 = max(ya, int(math.floor(min(a[1], b[1]) - rmax))) - ya
            sy1 = min(yb, int(math.ceil(max(a[1], b[1]) + rmax)) + 1) - ya
            if sx0 >= sx1 or sy0 >= sy1:
                continue
            px = gx[sx0:sx1][None, :] - a[0]
            py = gy[sy0:sy1][:, None] - a[1]
            u = np.clip((px * ab[0] + py * ab[1]) / l2, 0.0, 1.0).astype(np.float32)
            dx = px - u * ab[0]
            dy = py - u * ab[1]
            d = np.sqrt(dx * dx + dy * dy)
            tt = (cum[i] + u * ln) / total
            if wmp is None:
                w = w0p + (w1p - w0p) * (tt ** taper)
            else:
                aa = np.clip(tt / max(wmid_at, 1e-6), 0.0, 1.0)
                bb = np.clip((tt - wmid_at) / max(1.0 - wmid_at, 1e-6), 0.0, 1.0)
                w = np.where(tt <= wmid_at, w0p + (wmp - w0p) * aa, wmp + (w1p - wmp) * bb)
            cov = np.clip(0.5 + (self._tip_w(w, tt * total, total, w0p, w1p, wmp, wmaxp) * 0.5 - d), 0.0, 1.0).astype(np.float32)
            sub = m[sy0:sy1, sx0:sx1]
            np.maximum(sub, cov, out=sub)
        self._apply_local(m, xa, xb, ya, yb, cut)
        return self

    @staticmethod
    def _tip_w(w, s, total, w0p, w1p, wmp, wmaxp):
        """尖端收尖：端部比中段明显细时，把该端在末端 L 长度内顺滑收到针尖（参考图火舌质感）。"""
        if total <= 1e-3:
            return w
        # 尾端（t→1）
        if w1p < wmaxp * 0.92:
            L = min(0.32 * total, max(10.0, 2.2 * w1p))
            f = np.clip((total - s) / L, 0.0, 1.0)
            w = w * (0.03 + 0.97 * (f * f * (3.0 - 2.0 * f)))
        # 起端（t→0）：仅叶形/细根时收尖；粗根（w0≈中段）保持圆钝以便与其它笔画连合
        if w0p < wmaxp * 0.92:
            L = min(0.24 * total, max(10.0, 1.8 * w0p))
            f = np.clip(s / L, 0.0, 1.0)
            w = w * (0.03 + 0.97 * (f * f * (3.0 - 2.0 * f)))
        return w

    def tongue(self, p0, ctrl, p1, w0=4.0, w1=1.8, taper=1.5, wmid=None, wmid_at=0.45, cut=False):
        """二次贝塞尔火舌（单弯）。"""
        return self.stroke(_quad(p0, ctrl, p1), w0, w1, taper, wmid=wmid, wmid_at=wmid_at, cut=cut)

    def stongue(self, p0, c1, c2, p1, w0=4.0, w1=1.8, taper=1.5, wmid=None, wmid_at=0.45, cut=False):
        """三次贝塞尔火舌（S 形/双弯）。"""
        return self.stroke(_cubic(p0, c1, c2, p1), w0, w1, taper, wmid=wmid, wmid_at=wmid_at, cut=cut)

    def curl(self, cx, cy, r0, r1, a0, a1, w0=3.0, w1=1.8, taper=1.2, power=1.0, wmid=None, wmid_at=0.45, cut=False):
        """螺旋卷涡：半径 r0→r1、角度 a0→a1（度）；宽度 w0→w1。"""
        return self.stroke(_spiral(cx, cy, r0, r1, a0, a1, power=power), w0, w1, taper,
                           wmid=wmid, wmid_at=wmid_at, cut=cut)

    def arc(self, cx, cy, r, a0, a1, w0=3.0, w1=1.8, taper=1.2, wmid=None, wmid_at=0.45, cut=False):
        """圆弧火舌（r 固定）。"""
        return self.curl(cx, cy, r, r, a0, a1, w0, w1, taper, wmid=wmid, wmid_at=wmid_at, cut=cut)

    def _local_region(self, cx, cy, rx, ry):
        S = self.scale
        R = max(rx, ry) * S + 3.0
        xa, xb, ya, yb = self._bbox(cx * S - R, cy * S - R, cx * S + R, cy * S + R)
        return xa, xb, ya, yb

    def disc(self, cx, cy, r, cut=False):
        S = self.scale
        xa, xb, ya, yb = self._local_region(cx, cy, r, r)
        if xa >= xb or ya >= yb:
            return self
        gx = (np.arange(xa, xb, dtype=np.float32) + 0.5) - cx * S
        gy = (np.arange(ya, yb, dtype=np.float32) + 0.5) - cy * S
        d = np.sqrt(gx[None, :] ** 2 + gy[:, None] ** 2)
        cov = np.clip(0.5 + (r * S - d), 0.0, 1.0).astype(np.float32)
        self._apply_local(cov, xa, xb, ya, yb, cut)
        return self

    def ring(self, cx, cy, r_out, r_in, cut=False):
        S = self.scale
        xa, xb, ya, yb = self._local_region(cx, cy, r_out, r_out)
        if xa >= xb or ya >= yb:
            return self
        gx = (np.arange(xa, xb, dtype=np.float32) + 0.5) - cx * S
        gy = (np.arange(ya, yb, dtype=np.float32) + 0.5) - cy * S
        d = np.sqrt(gx[None, :] ** 2 + gy[:, None] ** 2)
        cov = np.clip(0.5 + np.minimum(r_out * S - d, d - r_in * S), 0.0, 1.0).astype(np.float32)
        self._apply_local(cov, xa, xb, ya, yb, cut)
        return self

    def _cov_ss(self, inside_fn, xa, xb, ya, yb, sub=4):
        """4×4 子采样覆盖度：inside_fn(X, Y) → bool 数组（X/Y 为 px 浮点坐标）。"""
        h, w = yb - ya, xb - xa
        offs = (np.arange(sub, dtype=np.float32) + 0.5) / sub
        acc = np.zeros((h, w), dtype=np.float32)
        gx = np.arange(xa, xb, dtype=np.float32)
        gy = np.arange(ya, yb, dtype=np.float32)
        for oy in offs:
            Y = (gy + oy)[:, None]
            for ox in offs:
                X = (gx + ox)[None, :]
                acc += inside_fn(X, Y)
        return acc / float(sub * sub)

    def ellipse(self, cx, cy, rx, ry, deg=0.0, cut=False):
        """旋转椭圆（实心）。"""
        S = self.scale
        xa, xb, ya, yb = self._local_region(cx, cy, rx, ry)
        if xa >= xb or ya >= yb:
            return self
        c, s = math.cos(math.radians(-deg)), math.sin(math.radians(-deg))
        ex, ey, erx, ery = cx * S, cy * S, rx * S, ry * S

        def inside(X, Y):
            px = X - ex
            py = Y - ey
            ux = px * c - py * s
            uy = px * s + py * c
            return ((ux / erx) ** 2 + (uy / ery) ** 2 <= 1.0).astype(np.float32)

        self._apply_local(self._cov_ss(inside, xa, xb, ya, yb), xa, xb, ya, yb, cut)
        return self

    def rect(self, x0, y0, x1, y1, cut=False):
        """轴对齐矩形（实心）。"""
        S = self.scale
        xa, xb, ya, yb = self._bbox(x0 * S, y0 * S, x1 * S, y1 * S)
        if xa >= xb or ya >= yb:
            return self

        def inside(X, Y):
            return ((X >= x0 * S) & (X <= x1 * S) & (Y >= y0 * S) & (Y <= y1 * S)).astype(np.float32)

        self._apply_local(self._cov_ss(inside, xa, xb, ya, yb), xa, xb, ya, yb, cut)
        return self

    def poly(self, pts, cut=False):
        """任意多边形（奇偶规则填充）。"""
        S = self.scale
        P = np.asarray(pts, float) * S
        xa, xb, ya, yb = self._bbox(P[:, 0].min() - 1, P[:, 1].min() - 1, P[:, 0].max() + 1, P[:, 1].max() + 1)
        if xa >= xb or ya >= yb:
            return self
        m = len(P)

        def inside(X, Y):
            res = np.zeros(np.broadcast(X, Y).shape, dtype=bool)
            for i in range(m):
                x1, y1 = P[i]
                x2, y2 = P[(i + 1) % m]
                cond = ((y1 > Y) != (y2 > Y)) & (X < (x2 - x1) * (Y - y1) / (y2 - y1 + 1e-12) + x1)
                res ^= cond
            return res.astype(np.float32)

        self._apply_local(self._cov_ss(inside, xa, xb, ya, yb), xa, xb, ya, yb, cut)
        return self

    # ---- 输出 ----
    def coverage(self):
        """下采样到输出分辨率（OUT_SIZE×OUT_SIZE）的 alpha 覆盖度 float32 0..1。"""
        a = self.alpha
        if self.ss > 1:
            s = self.ss
            m = self.out_size
            a = a.reshape(m, s, m, s).mean(axis=(1, 3))
        return a


# ------------------------------------------------------------ 着色
# 竖直渐变 + 内焰亮部色带（位置 0..1 → RGB）：深红 → 橙红 → 橙金
FIRE_RAMP = [
    (0.00, (104, 16, 15)),     # #68100F 深暗红（焰根）
    (0.18, (140, 24, 20)),     # #8C1814
    (0.34, (155, 28, 22)),     # #9B1C16 深红主色
    (0.50, (186, 40, 22)),     # #BA2816
    (0.64, (214, 66, 26)),     # #D6421A 橙红
    (0.78, (236, 108, 32)),    # #EC6C20
    (0.90, (247, 154, 48)),    # #F79A30 橙金
    (1.00, (255, 212, 122)),   # #FFD47A 内焰亮部
]

# 火主专属（深红 + 暖金）：主体深红、内芯与焰尖暖金
LORD_RAMP = [
    (0.00, (84, 12, 12)),      # #540C0C
    (0.26, (118, 18, 16)),     # #761210
    (0.48, (155, 28, 22)),     # #9B1C16 深红主色
    (0.64, (176, 40, 22)),     # #B02816
    (0.80, (214, 120, 46)),    # #D6782E
    (0.92, (228, 166, 84)),    # #E4A654 暖金 #E0A34A 系
    (1.00, (255, 226, 156)),   # #FFE29C 亮部
]


def _ramp(t, stops):
    xs = np.array([s[0] for s in stops], dtype=np.float32)
    cs = np.array([s[1] for s in stops], dtype=np.float32)
    out = np.empty(t.shape + (3,), dtype=np.float32)
    for k in range(3):
        out[..., k] = np.interp(t, xs, cs[:, k])
    return out


def colorize(alpha, style="fire"):
    """覆盖度 alpha (S×S float 0..1) → RGBA uint8 (S×S×4)。

    热场 t = 竖向梯度（底部焰根暗红 → 顶部焰尖橙金）× 内芯高光（厚度/内芯区域提亮）。
    """
    from scipy.ndimage import gaussian_filter
    S = alpha.shape[0]
    ys, xs = np.nonzero(alpha > 0.5)
    if len(ys) == 0:
        return np.zeros((S, S, 4), dtype=np.uint8)
    y_top, y_bot = float(ys.min()), float(ys.max())
    x_l, x_r = float(xs.min()), float(xs.max())
    yy = np.arange(S, dtype=np.float32)[:, None]
    xx = np.arange(S, dtype=np.float32)[None, :]
    # 竖向：底部 0 → 顶部 1
    ty = np.clip((y_bot - yy) / max(y_bot - y_top, 1.0), 0.0, 1.0)
    # 内芯：模糊后的覆盖度（厚实/靠内区域高，边缘与细尖低）
    blur = gaussian_filter(alpha.astype(np.float32), sigma=S * 0.028)
    sel = blur[alpha > 0.5]
    lo, hi = float(np.percentile(sel, 8)), float(np.percentile(sel, 96))
    core = np.clip((blur - lo) / max(hi - lo, 1e-4), 0.0, 1.0)
    # 与中轴的贴近度（略增两侧外焰为暗红的层次）
    ax = ((x_l + x_r) * 0.5)
    halfw = max((x_r - x_l) * 0.5, 1.0)
    radial = np.clip(1.0 - np.abs(xx - ax) / halfw, 0.0, 1.0)

    if style == "lord":
        # 深红为主：竖向只占小头，内芯/中轴提亮到暖金
        t = 0.18 + 0.30 * ty + 0.42 * core + 0.14 * radial
        ramp = LORD_RAMP
    else:
        # 平面渐变：底部深红 → 顶部橙金；厚实内芯再提亮一档（内焰亮部）
        t = 0.08 + 0.80 * (ty ** 0.85) + 0.16 * core
        ramp = FIRE_RAMP
    t = np.clip(t, 0.0, 1.0)
    rgb = _ramp(t, ramp)
    out = np.zeros((S, S, 4), dtype=np.float32)
    out[..., :3] = rgb
    out[..., 3] = np.clip(alpha, 0.0, 1.0) * 255.0
    return np.clip(out + 0.5, 0, 255).astype(np.uint8)


def export_png(g, out_path, style="fire"):
    """HiGrid → 512×512 RGBA PNG（style: 'fire' 通用火焰色带 / 'lord' 火主深红+暖金）。"""
    from PIL import Image
    cov = g.coverage()
    rgba = colorize(cov, style)
    Image.fromarray(rgba, "RGBA").save(out_path, optimize=True)
    return out_path


def render_icon(draw_fn, style="fire", out_size=OUT_SIZE, ss=SUPERSAMPLE):
    """绘制并返回 (HiGrid, coverage)。"""
    g = HiGrid(out_size, ss)
    draw_fn(g)
    return g, g.coverage()