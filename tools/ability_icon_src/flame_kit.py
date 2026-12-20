#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""火焰纹章绘制工具箱（纯开发工具，不参与构建/打包）。

风格目标（对照用户参考图）：实心流线火焰纹章 / 图腾——
  · 弯曲火舌 + 卷涡钩，粗细渐变（根粗尖细）
  · 留白穿透（火舌之间的缝隙、内部镂空负形）
  · 不做对称简单几何、不做纯色块、不做像素噪点

坐标：32×32 画布，x 向右 0..31，y 向下 0..31（中心 15.5, 15.5）。
角度：度，0=右(+x)，90=下(+y)，-90=上、180=左。
四周 1px 必须留白（validate 会检查），绘制时把笔画控制在 1..30 内。

常用画法（全部支持 cut=True 作为镂空刻刀）：

    from flame_kit import Grid
    def draw(g):
        g.tongue((16, 28), (13, 20), (15.5, 3), w0=5.0, w1=1.8)      # 二次贝塞尔火舌
        g.stongue((12, 25), (5, 22), (2, 15), (6, 8), w0=4.2, w1=1.8) # 三次（S 形）火舌
        g.curl(9, 11, 3.2, 1.6, 180, 330, w0=3.0, w1=1.8)            # 螺旋卷涡（r0→r1，a0→a1）
        g.disc(16, 20, 2.2)                                            # 实心圆
        g.ring(16, 16, 6.0, 4.2)                                       # 圆环
        g.ellipse(16, 20, 5, 3, 20)                                    # 椭圆（可旋转）
        g.stroke([(10, 26), (16, 22), (22, 26)], 3.0, 1.8)             # 折线火舌
        g.tongue((14, 22), (13, 16), (15, 12), w0=2.4, w1=1.6, cut=True)  # 刻刀镂空

    g.mirror = True    # 之后所有笔画自动左右镜像（以 x=15.5 轴）；做完记得关
    g.mirror = False
"""
import math

import numpy as np

N = 32
CX = (N - 1) / 2.0  # 15.5
CY = (N - 1) / 2.0


# ------------------------------------------------------------ 取样曲线
def _quad(p0, p1, p2, steps=20):
    t = np.linspace(0.0, 1.0, steps)[:, None]
    p0, p1, p2 = np.asarray(p0, float), np.asarray(p1, float), np.asarray(p2, float)
    return (1 - t) ** 2 * p0 + 2 * (1 - t) * t * p1 + t ** 2 * p2


def _cubic(p0, p1, p2, p3, steps=28):
    t = np.linspace(0.0, 1.0, steps)[:, None]
    p0, p1, p2, p3 = (np.asarray(p, float) for p in (p0, p1, p2, p3))
    return ((1 - t) ** 3 * p0 + 3 * (1 - t) ** 2 * t * p1
            + 3 * (1 - t) * t ** 2 * p2 + t ** 3 * p3)


def _spiral(cx, cy, r0, r1, a0, a1, steps=36, power=1.0):
    t = np.linspace(0.0, 1.0, steps)
    r = r0 + (r1 - r0) * t ** power
    a = np.radians(a0 + (a1 - a0) * t)
    return np.stack([cx + r * np.cos(a), cy + r * np.sin(a)], axis=1)


def _ellipse_pts(cx, cy, rx, ry, deg=0.0, steps=40):
    t = np.linspace(0.0, 2 * math.pi, steps, endpoint=False)
    x = rx * np.cos(t)
    y = ry * np.sin(t)
    c, s = math.cos(math.radians(deg)), math.sin(math.radians(deg))
    return np.stack([cx + x * c - y * s, cy + x * s + y * c], axis=1)


# ------------------------------------------------------------ 画布
class Grid:
    def __init__(self, n=N):
        self.n = n
        self.a = np.zeros((n, n), dtype=bool)  # a[y, x]
        self.mirror = False  # True 时每笔同时画左右镜像

    # ---- 底层 ----
    def _apply(self, mask, cut=False):
        if self.mirror:
            mask = mask | mask[:, ::-1]
        if cut:
            self.a &= ~mask
        else:
            self.a |= mask

    def _box(self, x0, y0, x1, y1):
        n = self.n
        xa = max(0, int(math.floor(x0)))
        xb = min(n, int(math.ceil(x1)))
        ya = max(0, int(math.floor(y0)))
        yb = min(n, int(math.ceil(y1)))
        return xa, xb, ya, yb

    # ---- 画笔 ----
    def stroke(self, pts, w0, w1=None, taper=1.4, wmid=None, wmid_at=0.45, cut=False):
        """折线火舌：pts 为途经点；宽度沿程 w0→w1（taper 为收尖陡度）。

        wmid 非 None 时改为「叶形/火舌形」宽度剖面：w0 →(t=wmid_at) wmid →(t=1) w1，
        两头可收尖、中段鼓出（参考图里的飘带火舌就是这种）。
        """
        pts = np.asarray(pts, float)
        if w1 is None:
            w1 = w0
        seg = np.linalg.norm(np.diff(pts, axis=0), axis=1)
        cum = np.concatenate([[0.0], np.cumsum(seg)])
        total = float(cum[-1]) or 1.0
        wmax = max(w0, w1)
        xa, xb, ya, yb = self._box(pts[:, 0].min() - wmax / 2 - 1, pts[:, 1].min() - wmax / 2 - 1,
                                   pts[:, 0].max() + wmax / 2 + 1, pts[:, 1].max() + wmax / 2 + 1)
        if xa >= xb or ya >= yb:
            return self
        ys, xs = np.mgrid[ya:yb, xa:xb]
        px = xs + 0.5
        py = ys + 0.5
        best_d = np.full(px.shape, 1e9)
        best_t = np.zeros(px.shape)
        for i in range(len(pts) - 1):
            a = pts[i]
            b = pts[i + 1]
            ab = b - a
            l2 = float(ab @ ab)
            if l2 < 1e-9:
                continue
            u = np.clip(((px - a[0]) * ab[0] + (py - a[1]) * ab[1]) / l2, 0.0, 1.0)
            qx = a[0] + u * ab[0]
            qy = a[1] + u * ab[1]
            d = np.hypot(px - qx, py - qy)
            tt = (cum[i] + u * math.sqrt(l2)) / total
            better = d < best_d
            best_d = np.where(better, d, best_d)
            best_t = np.where(better, tt, best_t)
        if wmid is None:
            w = w0 + (w1 - w0) * (best_t ** taper)
        else:
            a = best_t / max(wmid_at, 1e-6)
            b = (best_t - wmid_at) / max(1.0 - wmid_at, 1e-6)
            w = np.where(best_t <= wmid_at, w0 + (wmid - w0) * np.clip(a, 0, 1),
                         wmid + (w1 - wmid) * np.clip(b, 0, 1))
        mask = best_d <= (w / 2.0)
        full = np.zeros((self.n, self.n), dtype=bool)
        full[ya:yb, xa:xb] = mask
        self._apply(full, cut)
        return self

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

    def disc(self, cx, cy, r, cut=False):
        n = self.n
        ys, xs = np.mgrid[0:n, 0:n]
        mask = ((xs + 0.5 - cx) ** 2 + (ys + 0.5 - cy) ** 2) <= r * r
        self._apply(mask, cut)
        return self

    def ring(self, cx, cy, r_out, r_in, cut=False):
        n = self.n
        ys, xs = np.mgrid[0:n, 0:n]
        d2 = (xs + 0.5 - cx) ** 2 + (ys + 0.5 - cy) ** 2
        self._apply((d2 <= r_out * r_out) & (d2 >= r_in * r_in), cut)
        return self

    def ellipse(self, cx, cy, rx, ry, deg=0.0, cut=False):
        """旋转椭圆（实心）。椭圆边界按多边形点在内部判定。"""
        n = self.n
        ys, xs = np.mgrid[0:n, 0:n]
        px = xs + 0.5 - cx
        py = ys + 0.5 - cy
        c, s = math.cos(math.radians(-deg)), math.sin(math.radians(-deg))
        ux = px * c - py * s
        uy = px * s + py * c
        self._apply((ux / rx) ** 2 + (uy / ry) ** 2 <= 1.0, cut)
        return self

    def rect(self, x0, y0, x1, y1, cut=False):
        """轴对齐矩形（实心）。"""
        n = self.n
        ys, xs = np.mgrid[0:n, 0:n]
        self._apply((xs + 0.5 >= x0) & (xs + 0.5 <= x1) & (ys + 0.5 >= y0) & (ys + 0.5 <= y1), cut)
        return self

    def poly(self, pts, cut=False):
        """任意多边形（奇偶规则填充）：屋顶 / 三角 / 鼎身 / 旗面等。"""
        n = self.n
        pts = np.asarray(pts, float)
        ys, xs = np.mgrid[0:n, 0:n]
        X = xs + 0.5
        Y = ys + 0.5
        inside = np.zeros((n, n), dtype=bool)
        m = len(pts)
        for i in range(m):
            x1, y1 = pts[i]
            x2, y2 = pts[(i + 1) % m]
            cond = ((y1 > Y) != (y2 > Y)) & (X < (x2 - x1) * (Y - y1) / (y2 - y1 + 1e-12) + x1)
            inside ^= cond
        self._apply(inside, cut)
        return self

    # ---- 输出 ----
    def rows(self):
        return ["".join("#" if v else "." for v in row) for row in self.a]

    def ink(self):
        return int(self.a.sum())

    def print(self, mark=None):
        rows = self.rows()
        for i, r in enumerate(rows):
            print("%2d %s" % (i, r))

    def copy(self):
        g = Grid(self.n)
        g.a = self.a.copy()
        return g


def mirrored(fn):
    """装饰器：在镜像模式下执行 fn(g)。"""
    def wrapper(g, *a, **kw):
        old = g.mirror
        g.mirror = True
        try:
            return fn(g, *a, **kw)
        finally:
            g.mirror = old
    return wrapper