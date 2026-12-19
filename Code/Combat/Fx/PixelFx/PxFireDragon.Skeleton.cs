using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火龙·升龙：火柴人式骨骼关键姿态驱动（14 关节骨链 = 13 骨段）。
    /// 骨链由测地 s 场在立绘上求得静止脊柱 J0(头)→J13(尾尖)；头/须/角鬃区(s&lt;0.12 或右侧龙须区)刚性绑在骨 0，随骨 0 整体旋转不扭曲。
    /// 动作不是正弦抖动，而是「关键姿态表 + 姿势到姿势缓动插值 + 定格 hold」：
    /// 盘卷(藏头) → 盘松 → 猛甩颈昂首 → 压弓蓄力(hold) → 压缩起势 → 弹射(身体拉直拉伸 1.12) → 甩尾 S(C 尾)
    /// → 顶点空中盘 C(hold) → 炸开舒展 → 喷息弓背前探(尾后甩) → 松弛 → 还原。
    /// 每姿态给出骨 0 朝向 th0、逐节转角 curv[12]、锚点(ax,ay) 与沿身长度倍率 len。
    /// 皮肤：前向散点（每颗立绘像素经骨段刚性变换 + 关节 ±0.15 窄带线性混合），最近邻落点保持像素颗粒；1px 空洞回填。
    /// </summary>
    public sealed partial class PxFireDragon
    {
        private const int NB = 13;             // 骨段数
        private const int NJ = NB + 1;         // 关节数 14
        private const float SHead = 0.12f;     // 头颈刚性段（测地 s 上限）

        private readonly float[] _sGeo = new float[AW * AH];
        private readonly float[] _bt = new float[AW * AH];
        private readonly sbyte[] _skKa = new sbyte[AW * AH];
        private readonly sbyte[] _skKb = new sbyte[AW * AH];
        private readonly float[] _skWb = new float[AW * AH];
        private readonly float[] _restJx = new float[NJ];
        private readonly float[] _restJy = new float[NJ];
        private readonly float[] _restAng = new float[NB];
        private readonly float[] _restLen = new float[NB];
        private float _tailTipX = 105.5f, _tailTipY = 233.5f;
        // 骨架求值缓冲：主姿态 + 残影临时
        private readonly float[] _skQX = new float[NJ], _skQY = new float[NJ], _skTh = new float[NB];
        private readonly float[] _ghQX = new float[NJ], _ghQY = new float[NJ], _ghTh = new float[NB];
        private readonly float[] _gkCurv = new float[12];
        // 前向散点覆盖/回填缓冲
        private readonly int[] _covStamp = new int[FrameW * FrameH];
        private readonly uint[] _covCol = new uint[FrameW * FrameH];
        private int _stamp;

        private struct SkelKey
        {
            public float U, Ax, Ay, Len, Th0;
            public float[] Curv;
        }

        private static SkelKey K(float u, float ax, float ay, float len, float th0, params float[] curv)
        {
            return new SkelKey { U = u, Ax = ax, Ay = ay, Len = len, Th0 = th0, Curv = curv };
        }

        // 关键姿态表（u 0..1；th0=骨0局部朝向(度)，curv[12]=相邻骨段转角(度)，正=顺时针）
        private static readonly SkelKey[] Keys =
        {
            K(0.000f, -10f, 15f, 0.95f, -90f, 23.6f, 23.6f, 23.6f, 23.6f, 23.6f, 23.6f, 23.6f, 23.6f, 17.7f, 17.7f, 9f, 9f), // 盘卷：螺旋收紧、藏于阵心
            K(0.095f, -6f, 8f, 0.98f, -90f, 23.6f, 23.6f, 23.6f, 23.6f, 23.6f, 23.6f, 23.6f, 23.6f, 17.7f, 17.7f, 9f, 9f), // 盘卷 hold
            K(0.125f, -20f, -10f, 1.00f, -120f, 18.6f, 14.9f, 9.9f, 3.7f, 0f, 6.2f, 12.4f, 16.1f, 4.7f, -2.8f, -4.3f, -5.7f), // 盘松：解卷上浮
            K(0.163f, -25f, -5f, 1.05f, 74f, -18.6f, -17.4f, -12.4f, -7.4f, 6.2f, 13.6f, 17.4f, 14.9f, 4.7f, -5.6f, -4.7f, -2.8f), // 昂首：猛甩颈抬头
            K(0.195f, -20f, -2f, 1.02f, 68f, -17.4f, -16.1f, -11.2f, -6.2f, 6.2f, 13.6f, 17.4f, 14.9f, 4.7f, -5.6f, -4.7f, -2.8f), // 昂首回稳 hold
            K(0.222f, -30f, 10f, 1.00f, 150f, 12.4f, 8.7f, 5f, 2.5f, 1.2f, -2.5f, -5f, -6.2f, -5.6f, -7.4f, -4.3f, -2.4f), // 蓄力：压低压弓、尾尖绷直
            K(0.258f, -30f, 10f, 1.00f, 150f, 12.4f, 8.7f, 5f, 2.5f, 1.2f, -2.5f, -5f, -6.2f, -5.6f, -7.4f, -4.3f, -2.4f), // 压弓 hold 6 帧
            K(0.286f, -25f, 15f, 0.96f, 160f, -7.4f, -12.4f, -14.9f, -6.2f, 7.4f, 14.9f, 17.4f, 13.6f, 4.7f, -2.8f, -3.3f, -1.9f), // 起势：压缩弹簧
            K(0.325f, 5f, -5f, 1.12f, 66f, -8.7f, -5f, -2.5f, 2.5f, 6.2f, 3.7f, 1.2f, -3.7f, -5.6f, -1.9f, 1.9f, 2.8f), // 弹射：拉直斜线 stretch 1.12
            K(0.375f, 10f, -10f, 1.10f, 62f, -12.4f, -8.7f, -3.7f, 3.7f, 9.9f, 12.4f, 6.2f, -7.4f, -9.3f, -4.7f, 3.3f, 5.7f), // 冲刺：舒展 S、尾甩
            K(0.425f, 10f, -10f, 1.08f, 62f, -12.4f, -8.7f, -3.7f, 3.7f, 9.9f, 12.4f, 6.2f, -7.4f, -9.3f, -1.9f, 6.1f, 8f), // 冲刺尾随：尾端延迟卷成 C
            K(0.458f, -10f, -10f, 1.00f, 30f, 18.6f, 21.1f, 21.1f, 18.6f, 14.9f, 9.9f, 5f, 0f, -4.7f, -7.4f, -2.8f, -1.4f), // 顶点：空中盘身收紧 C
            K(0.500f, -10f, -10f, 1.00f, 30f, 18.6f, 21.1f, 21.1f, 18.6f, 14.9f, 9.9f, 5f, 0f, -4.7f, -7.4f, -2.8f, -1.4f), // 盘 C hold
            K(0.540f, -12f, -8f, 1.08f, 78f, -11.2f, -8.7f, -5f, 2.5f, 11.2f, 16.1f, 11.2f, 2.5f, -5.6f, -8.4f, -3.3f, -1.4f), // 炸开：舒展张开
            K(0.600f, -12f, -4f, 1.00f, -185f, -6.2f, -11.2f, -13.6f, -5f, 6.2f, 16.1f, 23.6f, 26f, 14f, 7.4f, 2.4f, 3.3f), // 喷息预备：头后缩、颈弓起
            K(0.650f, -8f, 0f, 1.02f, -170f, -13.6f, -18.6f, -14.9f, -6.2f, 5f, 14.9f, 22.3f, 26f, 15.8f, 9.3f, 3.8f, 5.2f), // 喷息：头前探颈后弓、尾后甩起
            K(0.672f, 6f, 4f, 1.05f, -160f, -14.9f, -19.8f, -14.9f, -5f, 5f, 13.6f, 21.1f, 24.8f, 14.9f, 8.4f, 4.7f, 6.6f), // 起喷顶出
            K(0.720f, 2f, 2f, 1.02f, -168f, -13.6f, -18f, -13.6f, -6.2f, 5f, 14.9f, 22.3f, 26f, 15.8f, 9.3f, 3.8f, 5.2f), // 喷息持续轻摆
            K(0.800f, 0f, 0f, 1.02f, -168f, -13.6f, -18f, -13.6f, -6.2f, 5f, 14.9f, 22.3f, 26f, 15.8f, 9.3f, 3.5f, 4.3f), // 喷息收尾
            K(0.845f, 0f, 0f, 1.00f, -174f, -9.9f, -27.9f, -22.3f, -14.9f, 11.2f, 26f, 27.9f, 12.4f, -14f, -28.8f, -9f, -3.3f), // 松弛
            K(0.880f, 0f, 0f, 1.00f, -174f, -25.2f, -69.5f, -56.5f, -35.8f, 29.7f, 67.6f, 71.5f, 31.4f, -46.8f, -100.8f, -35.9f, -1.2f), // 还原静止形
            K(1.000f, 0f, 0f, 1.00f, -174f, -25.2f, -69.5f, -56.5f, -35.8f, 29.7f, 67.6f, 71.5f, 31.4f, -46.8f, -100.8f, -35.9f, -1.2f),
        };

        /// <summary>构造期：测地 s → 关节链 → 每像素骨参数与权重（头须刚性绑骨 0）。</summary>
        private void BuildSkeleton()
        {
            int n = AW * AH;
            int[] dist = new int[n];
            for (int i = 0; i < n; i++) dist[i] = -1;
            int[] q = new int[n];
            int qh = 0, qt = 0;
            int seed = 59 * AW + 139;
            if (_idx[seed] < 0)
            {
                for (int r = 1; r < 40 && _idx[seed] < 0; r++)
                    for (int dy = -r; dy <= r && _idx[seed] < 0; dy++)
                        for (int dx = -r; dx <= r; dx++)
                        {
                            if (Math.Abs(dx) != r && Math.Abs(dy) != r) continue;
                            int xx = 139 + dx, yy = 59 + dy;
                            if (xx >= 0 && yy >= 0 && xx < AW && yy < AH && _idx[yy * AW + xx] >= 0) { seed = yy * AW + xx; break; }
                        }
            }
            dist[seed] = 0; q[qt++] = seed; int maxD = 1, tail = seed;
            while (qh < qt)
            {
                int cur = q[qh++]; int cx = cur % AW, cy = cur / AW; int cd = dist[cur];
                if (cd > maxD) { maxD = cd; tail = cur; }
                if (cx > 0) { int k = cur - 1; if (_idx[k] >= 0 && dist[k] < 0) { dist[k] = cd + 1; q[qt++] = k; } }
                if (cx < AW - 1) { int k = cur + 1; if (_idx[k] >= 0 && dist[k] < 0) { dist[k] = cd + 1; q[qt++] = k; } }
                if (cy > 0) { int k = cur - AW; if (_idx[k] >= 0 && dist[k] < 0) { dist[k] = cd + 1; q[qt++] = k; } }
                if (cy < AH - 1) { int k = cur + AW; if (_idx[k] >= 0 && dist[k] < 0) { dist[k] = cd + 1; q[qt++] = k; } }
            }
            float invD = 1f / maxD;
            for (int i = 0; i < n; i++) _sGeo[i] = dist[i] < 0 ? 0f : dist[i] * invD;
            _tailTipX = (tail % AW) + 0.5f; _tailTipY = (tail / AW) + 0.5f;

            // 关节 = 各 s 分带的像素质心（J0 为头颈刚性区，J1..J12 为 s∈[0.12,1] 十二等分），J13 = 尾尖
            float[] sumX = new float[NJ], sumY = new float[NJ], cnt = new float[NJ];
            for (int y = 0; y < AH; y++)
                for (int x = 0; x < AW; x++)
                {
                    if (_idx[y * AW + x] < 0) continue;
                    float sv = _sGeo[y * AW + x];
                    int bin = sv < SHead ? 0 : Math.Min(NB, 1 + (int)((sv - SHead) / (1f - SHead) * NB));
                    sumX[bin] += x + 0.5f; sumY[bin] += y + 0.5f; cnt[bin] += 1f;
                }
            for (int k = 1; k < NB; k++)
            {
                _restJx[k] = sumX[k] / Math.Max(1f, cnt[k]);
                _restJy[k] = sumY[k] / Math.Max(1f, cnt[k]);
            }
            // J0 取头颈区的颅心（用质心偏右固定在 (132.9,59.8) 附近，确保整头绕颅心旋转）
            _restJx[0] = sumX[0] / Math.Max(1f, cnt[0]); _restJy[0] = sumY[0] / Math.Max(1f, cnt[0]);
            _restJx[NJ - 1] = _tailTipX; _restJy[NJ - 1] = _tailTipY;
            for (int k = 0; k < NB; k++)
            {
                float dx = _restJx[k + 1] - _restJx[k], dy = _restJy[k + 1] - _restJy[k];
                _restLen[k] = (float)Math.Sqrt(dx * dx + dy * dy);
                _restAng[k] = (float)Math.Atan2(dy, dx);
            }

            // 每像素骨参数 t 与权重（头/须刚性 0；关节 ±0.15 窄带混合）
            for (int y = 0; y < AH; y++)
                for (int x = 0; x < AW; x++)
                {
                    int i = y * AW + x;
                    if (_idx[i] < 0) { _skKa[i] = -1; continue; }
                    float sv = _sGeo[i];
                    bool head = sv < SHead || (x >= 155 && y <= 118 && sv < 0.66f);
                    float t = head ? 0.5f : 1f + (sv - SHead) / (1f - SHead) * NB;
                    _bt[i] = t;
                    int k0 = Math.Max(0, Math.Min(NB - 1, (int)t));
                    float frac = t - k0;
                    const float h = 0.06f;
                    if (frac < h && k0 > 0)
                    {
                        _skKa[i] = (sbyte)k0; _skKb[i] = (sbyte)(k0 - 1); _skWb[i] = 1f - (0.5f + 0.5f * frac / h);
                    }
                    else if (frac > 1f - h && k0 < NB - 1)
                    {
                        _skKa[i] = (sbyte)k0; _skKb[i] = (sbyte)(k0 + 1); _skWb[i] = 0.5f * (frac - (1f - h)) / h;
                    }
                    else { _skKa[i] = (sbyte)k0; _skKb[i] = -1; _skWb[i] = 0f; }
                }
        }

        /// <summary>按 u 求关键姿态（分段 smoothstep 插值 + 重复键 hold）→ 关节链 Q / 骨段朝向 th / 沿身长度倍率。</summary>
        private void EvalSkel(float u, float[] qx, float[] qy, float[] th, out float lenScale)
        {
            u = Clamp01(u);
            int n = Keys.Length;
            int a = 0;
            if (u <= Keys[0].U) a = 0;
            else if (u >= Keys[n - 1].U) a = n - 2;
            else { for (int i = 0; i < n - 1; i++) { if (u <= Keys[i + 1].U) { a = i; break; } } }
            SkelKey ka = Keys[a], kb = Keys[Math.Min(n - 1, a + 1)];
            float span = Math.Max(1e-5f, kb.U - ka.U);
            float k = (u <= Keys[0].U || u >= Keys[n - 1].U) ? 0f : Smooth((u - ka.U) / span);
            float ax = ka.Ax + (kb.Ax - ka.Ax) * k;
            float ay = ka.Ay + (kb.Ay - ka.Ay) * k;
            lenScale = ka.Len + (kb.Len - ka.Len) * k;
            float th0 = ka.Th0 + (kb.Th0 - ka.Th0) * k;
            float acc = th0;
            th[0] = acc * 0.017453292f;
            for (int j = 0; j < NB - 1; j++)
            {
                float c = ka.Curv[j] + (kb.Curv[j] - ka.Curv[j]) * k;
                acc += c;
                th[j + 1] = acc * 0.017453292f;
            }
            qx[0] = _restJx[0] + ax; qy[0] = _restJy[0] + ay;
            for (int j = 0; j < NB; j++)
            {
                qx[j + 1] = qx[j] + lenScale * _restLen[j] * (float)Math.Cos(th[j]);
                qy[j + 1] = qy[j] + lenScale * _restLen[j] * (float)Math.Sin(th[j]);
            }
        }

        /// <summary>单骨刚性变换：静止关节 k 系下的立绘点 (px,py) → 姿态局部坐标。</summary>
        private void BonePoint(float[] qx, float[] qy, float[] th, int k, float px, float py, out float lx, out float ly)
        {
            float dk = th[k] - _restAng[k];
            float c = (float)Math.Cos(dk), s = (float)Math.Sin(dk);
            float rx = px - _restJx[k], ry = py - _restJy[k];
            lx = qx[k] + rx * c - ry * s;
            ly = qy[k] + rx * s + ry * c;
        }

        /// <summary>立绘像素 i 的蒙皮位置：主骨 k0 与伙伴骨 kb 按 _skWb 线性混合（关节窄带平滑）。</summary>
        private void SkinPixel(int i, float px, float py, float[] qx, float[] qy, float[] th, out float lx, out float ly)
        {
            int k0 = _skKa[i];
            BonePoint(qx, qy, th, k0, px, py, out lx, out ly);
            int kb = _skKb[i];
            if (kb >= 0)
            {
                float w = _skWb[i];
                BonePoint(qx, qy, th, kb, px, py, out float lx2, out float ly2);
                lx = lx * (1f - w) + lx2 * w;
                ly = ly * (1f - w) + ly2 * w;
            }
        }

        /// <summary>姿态局部坐标 → 画布（含根位移/旋转/缩放）。</summary>
        private static void LocalToCanvas(Pose ps, float lx, float ly, out float wx, out float wy)
        {
            float dx = (lx - PivotX) * ps.Sx, dy = (ly - PivotY) * ps.Sy;
            float c = (float)Math.Cos(ps.Rot), s = (float)Math.Sin(ps.Rot);
            wx = ps.X + dx * c - dy * s;
            wy = ps.Y + dx * s + dy * c;
        }

        /// <summary>任意立绘坐标点经骨架蒙皮 → 画布（口部/尾尖/余烬锚点）。</summary>
        private void ArtPointToCanvas(Pose ps, float[] qx, float[] qy, float[] th, float px, float py, out float cx, out float cy)
        {
            int ix = Math.Max(0, Math.Min(AW - 1, (int)px)), iy = Math.Max(0, Math.Min(AH - 1, (int)py));
            int i = iy * AW + ix;
            float lx, ly;
            if (_idx[i] >= 0) SkinPixel(i, px, py, qx, qy, th, out lx, out ly);
            else BonePoint(qx, qy, th, 0, px, py, out lx, out ly);
            LocalToCanvas(ps, lx, ly, out cx, out cy);
        }

        /// <summary>当前主姿态下某立绘点的画布坐标（用已求值的 _sk* 缓冲）。</summary>
        private void MainArtToCanvas(Pose ps, float px, float py, out float cx, out float cy)
        {
            ArtPointToCanvas(ps, _skQX, _skQY, _skTh, px, py, out cx, out cy);
        }

        private readonly float[] _fitQX = new float[NJ], _fitQY = new float[NJ], _fitTh = new float[NB];

        /// <summary>构图护栏：按当前骨架+骨段包络（约 46px 身宽）估算画布包围盒，超出安全区 [8,392] 时等比缩小并居中，
        /// 保证大动作/大特效全程不裁切（同时作用于主体/残影/拖尾锚点）。</summary>
        private void FitPose(float u, ref Pose ps)
        {
            EvalSkel(u, _fitQX, _fitQY, _fitTh, out float _l);
            float c = (float)Math.Cos(ps.Rot), sn = (float)Math.Sin(ps.Rot);
            float minX = 1e9f, maxX = -1e9f, minY = 1e9f, maxY = -1e9f;
            for (int k = 0; k < NJ; k++)
            {
                float M = k == 0 ? 92f : (k >= 10 ? 70f : 54f);
                float dx = (_fitQX[k] - PivotX) * ps.Sx, dy = (_fitQY[k] - PivotY) * ps.Sy;
                float wx = ps.X + dx * c - dy * sn, wy = ps.Y + dx * sn + dy * c;
                float rx = M * Math.Abs(ps.Sx), ry = M * Math.Abs(ps.Sy);
                float ex = Math.Abs(c) * rx + Math.Abs(sn) * ry, ey = Math.Abs(sn) * rx + Math.Abs(c) * ry;
                if (wx - ex < minX) minX = wx - ex; if (wx + ex > maxX) maxX = wx + ex;
                if (wy - ey < minY) minY = wy - ey; if (wy + ey > maxY) maxY = wy + ey;
            }
            const float Lo = 10f, Hi = 390f;
            float w = maxX - minX, h = maxY - minY;
            if (w <= 1f || h <= 1f) return;
            if (minX < Lo || maxX > Hi || minY < Lo || maxY > Hi)
            {
                float lim = Hi - Lo - 8f;
                float sc = Math.Min(1f, Math.Min(lim / w, lim / h)) * 0.985f;
                ps.Sx *= sc; ps.Sy *= sc;
                float cx = (minX + maxX) * 0.5f, cy = (minY + maxY) * 0.5f;
                float w2 = w * sc, h2 = h * sc;
                // 最小平移把包围盒推回安全区（不强制居中，保留有意的偏置舞台构图）
                float cx2 = Math.Max(Lo + w2 * 0.5f, Math.Min(cx, Hi - w2 * 0.5f));
                float cy2 = Math.Max(Lo + h2 * 0.5f, Math.Min(cy, Hi - h2 * 0.5f));
                ps.X += cx2 - cx; ps.Y += cy2 - cy;
            }
        }

        /// <summary>取立绘点在静止骨链上的法向/切向（用于余烬/火焰偏移）。</summary>
        private void RestPointFrame(float px, float py, out float tx, out float ty)
        {
            int ix = Math.Max(0, Math.Min(AW - 1, (int)px)), iy = Math.Max(0, Math.Min(AH - 1, (int)py));
            int i = iy * AW + ix;
            float t = _idx[i] >= 0 ? _bt[i] : 0.5f;
            int k = Math.Max(0, Math.Min(NB - 1, (int)t));
            tx = (float)Math.Cos(_restAng[k]); ty = (float)Math.Sin(_restAng[k]);
        }
    }
}