using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火龙·升龙：龙身骨骼式非刚性变形（游动波浪）。
    /// 用 BFS 测地距离（龙首→龙尾）给立绘每个像素定沿身参数 s∈[0,1]，
    /// 由 s 场梯度得到脊柱切向/法向，在 DrawSprite 的逆映射采样阶段做位移：
    ///   横向行波  dispN(s,t) = A(s)·G(t)·sin(2π(s/λ − φ))
    ///   沿身波    dispT(s,t) = B(s)·G(t)·sin(2π(s/λb − 1.25φ))
    /// q_source = q − disp，最近邻采样（整数像素量化），无空洞、不模糊。
    /// s&lt;0.10（龙首）位移恒为 0，五官/口鼻保持清晰；λ≈0.42 身长，波自颈向尾传播。
    /// 各阶段增益：待机 1.0 轻摆；盘龙/升龙冲刺 1.0→1.6 波速加快；喷息前身 0.35、后身 1.0 仍摆；消散逐渐平息。
    /// </summary>
    public sealed partial class PxFireDragon
    {
        private readonly float[] _bodyS = new float[AW * AH];   // 沿身参数 0 头 → 1 尾（全格填充）
        private readonly float[] _bodyTx = new float[AW * AH];  // 脊柱切向（指向尾）
        private readonly float[] _bodyTy = new float[AW * AH];
        private float _wavePhase;                               // 行波相位（周期数，可变速）

        /// <summary>构造期调用：BFS 测地 s 场 → 3×3 平滑 → 背景外推 → 切向/法向场。</summary>
        private void BuildBodyField()
        {
            int n = AW * AH;
            int[] dist = new int[n];
            for (int i = 0; i < n; i++) dist[i] = -1;
            int[] q = new int[n];
            int qh = 0, qt = 0;
            int seed = -1;
            for (int r = 0; r < 40 && seed < 0; r++)
                for (int dy = -r; dy <= r && seed < 0; dy++)
                    for (int dx = -r; dx <= r; dx++)
                    {
                        if (Math.Abs(dx) != r && Math.Abs(dy) != r) continue;
                        int xx = HeadSeedX + dx, yy = HeadSeedY + dy;
                        if (xx < 0 || yy < 0 || xx >= AW || yy >= AH) continue;
                        if (_idx[yy * AW + xx] >= 0) { seed = yy * AW + xx; break; }
                    }
            if (seed < 0) seed = 0;
            dist[seed] = 0; q[qt++] = seed; int maxD = 1;
            while (qh < qt)
            {
                int cur = q[qh++]; int cx = cur % AW, cy = cur / AW;
                int cd = dist[cur];
                if (cd > maxD) maxD = cd;
                if (cx > 0) { int k = cur - 1; if (_idx[k] >= 0 && dist[k] < 0) { dist[k] = cd + 1; q[qt++] = k; } }
                if (cx < AW - 1) { int k = cur + 1; if (_idx[k] >= 0 && dist[k] < 0) { dist[k] = cd + 1; q[qt++] = k; } }
                if (cy > 0) { int k = cur - AW; if (_idx[k] >= 0 && dist[k] < 0) { dist[k] = cd + 1; q[qt++] = k; } }
                if (cy < AH - 1) { int k = cur + AW; if (_idx[k] >= 0 && dist[k] < 0) { dist[k] = cd + 1; q[qt++] = k; } }
            }
            for (int i = 0; i < n; i++) _bodyS[i] = dist[i] < 0 ? -1f : dist[i] / (float)maxD;

            // 3×3 平滑（只平均已定义的前景格），让 s 沿粗躯干横向也均匀
            float[] tmp = new float[n];
            for (int pass = 0; pass < 3; pass++)
            {
                for (int y = 0; y < AH; y++)
                    for (int x = 0; x < AW; x++)
                    {
                        int i = y * AW + x;
                        if (_bodyS[i] < 0f) { tmp[i] = -1f; continue; }
                        float sum = _bodyS[i], cnt = 1f;
                        for (int dy = -1; dy <= 1; dy++)
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                int xx = x + dx, yy = y + dy;
                                if (xx < 0 || yy < 0 || xx >= AW || yy >= AH) continue;
                                float v = _bodyS[yy * AW + xx];
                                if (v < 0f) continue;
                                sum += v; cnt += 1f;
                            }
                        tmp[i] = sum / cnt;
                    }
                Array.Copy(tmp, _bodyS, n);
            }

            // 背景外推：多源 BFS 把 s 填到全格，保证采样落在轮廓边缘外也有连续 s
            qh = 0; qt = 0;
            for (int i = 0; i < n; i++) { if (_bodyS[i] >= 0f) q[qt++] = i; }
            while (qh < qt)
            {
                int cur = q[qh++]; int cx = cur % AW, cy = cur / AW;
                float cv = _bodyS[cur];
                if (cx > 0) { int k = cur - 1; if (_bodyS[k] < 0f) { _bodyS[k] = cv; q[qt++] = k; } }
                if (cx < AW - 1) { int k = cur + 1; if (_bodyS[k] < 0f) { _bodyS[k] = cv; q[qt++] = k; } }
                if (cy > 0) { int k = cur - AW; if (_bodyS[k] < 0f) { _bodyS[k] = cv; q[qt++] = k; } }
                if (cy < AH - 1) { int k = cur + AW; if (_bodyS[k] < 0f) { _bodyS[k] = cv; q[qt++] = k; } }
            }

            // 切向 = ∇s 归一化（指向尾），法向 = (-ty, tx)
            for (int y = 0; y < AH; y++)
                for (int x = 0; x < AW; x++)
                {
                    int xm = Math.Max(0, x - 1), xp = Math.Min(AW - 1, x + 1);
                    int ym = Math.Max(0, y - 1), yp = Math.Min(AH - 1, y + 1);
                    float gx = (_bodyS[y * AW + xp] - _bodyS[y * AW + xm]) / (xp - xm);
                    float gy = (_bodyS[yp * AW + x] - _bodyS[ym * AW + x]) / (yp - ym);
                    float len = (float)Math.Sqrt(gx * gx + gy * gy);
                    int i = y * AW + x;
                    if (len < 1e-5f) { _bodyTx[i] = 0f; _bodyTy[i] = 1f; }
                    else { _bodyTx[i] = gx / len; _bodyTy[i] = gy / len; }
                }
        }

        /// <summary>行波相位推进（周期数）：待机 0.55/s，盘龙→冲刺加速到 1.55/s，喷息 0.60/s，消散 0.35/s。</summary>
        private static float WaveSpeed(float u)
        {
            if (u < 0.16f) return 0.55f;
            if (u < 0.32f) return 0.55f + (1.55f - 0.55f) * Smooth((u - 0.16f) / 0.16f);
            if (u < 0.46f) return 1.55f;
            if (u < 0.655f) return 1.55f + (0.62f - 1.55f) * Smooth((u - 0.46f) / 0.195f);
            if (u < 0.86f) return 0.62f;
            return 0.62f + (0.35f - 0.62f) * Smooth((u - 0.86f) / 0.14f);
        }

        /// <summary>阶段振幅增益：待机 1.0；盘龙→冲刺 1.0→1.6；顶点回落 1.0；喷息 0.9；消散随 pDis 衰减。</summary>
        private static float WaveGain(float u, float pDis)
        {
            float g;
            if (u < 0.16f) g = 1.0f;
            else if (u < 0.32f) g = 1.0f + 0.35f * Smooth((u - 0.16f) / 0.16f);
            else if (u < 0.46f) g = 1.35f + 0.25f * Smooth((u - 0.32f) / 0.14f);
            else if (u < 0.655f) g = 1.6f + (0.95f - 1.6f) * Smooth((u - 0.46f) / 0.195f);
            else if (u < 0.86f) g = 0.95f;
            else g = 0.95f;
            return g * (1f - 0.85f * pDis);
        }

        /// <summary>
        /// 立绘空间位移场：输出格 q 的内容取自源格 q − d(q)。
        /// 返回 art 像素单位的 (dx, dy)（特征前移量=+d）。
        /// </summary>
        private void WarpDisp(float fx, float fy, float uT, float pDis, out float dx, out float dy)
        {
            dx = 0f; dy = 0f;
            int ax = (int)Math.Floor(fx), ay = (int)Math.Floor(fy);
            if (ax < 0 || ay < 0 || ax >= AW || ay >= AH) return;
            int i = ay * AW + ax;
            float s = _bodyS[i];
            float head = Smooth((s - 0.10f) / 0.12f);   // s<0.10 龙首完全不动，0.22 起全额
            if (head <= 0.001f) return;
            float gain = WaveGain(uT, pDis);
            float holdK = FrontHoldK(s, uT);
            float amp = 6.5f + 2.5f * Smooth((s - 0.35f) / 0.35f) + 5.0f * Smooth((s - 0.68f) / 0.22f);
            amp *= head * gain * holdK;
            const float Lambda = 0.40f;
            float wave = (float)Math.Sin(Tau * (s / Lambda - _wavePhase));
            float tx = _bodyTx[i], ty = _bodyTy[i];
            float nx = -ty, ny = tx;                    // 脊柱法向（横向弯曲）
            float dl = amp * wave;
            float al = (1.2f + 2.0f * gain * Smooth((s - 0.30f) / 0.50f)) * head * gain * holdK
                       * (float)Math.Sin(Tau * (s / 0.30f - _wavePhase * 1.25f + 0.2f));
            dx = nx * dl + tx * al;
            dy = ny * dl + ty * al;
        }

        /// <summary>待机/喷息等阶段：前身 s&lt;0.45 位移衰减（喷息时前身稳住，后半身仍摆）。</summary>
        private float FrontHoldK(float s, float uT)
        {
            float hold = Win(uT, 0.645f, 0.675f, 0.800f, 0.878f);
            if (hold <= 0.001f) return 1f;
            return 1f - hold * 0.68f * (1f - Smooth((s - 0.40f) / 0.20f));
        }
    }
}