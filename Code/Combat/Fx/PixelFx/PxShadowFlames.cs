using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暗影火焰（上游 shadow/shadow-flames）：贴地的向内翻卷之火——黑心裹紫焰，外层淡肤与尖端，
    /// 溅出火星与黑烟。104×112、原点 (52,102)、时长 2.4s 循环、地面背景。
    /// 舌形分层改编自 Sprite Fusion 的开源火焰（https://www.spritefusion.com/pixel-art-vfx/fire），
    /// MIT License，Copyright (c) 2026 Hugo Duprez；层序在此反转：外淡肤、内紫、心黑。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxShadowFlames : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("shadow-flames", "暗影火焰", 104, 112, 52, 102, 2.4f, 30, "ground");

        private const float D = 2.4f, GX = 22f, GY = 60f;
        private const int SEED = 12;

        // 舌形：横向偏移、底座高、宽、序号；中间最高
        private static readonly float[][] TONGUES =
        {
            new[] { -11f, 20f, 4.2f, 1f }, new[] { 11f, 22f, 4.4f, 2f },
            new[] { -6f, 31f, 5.4f, 3f }, new[] { 6f, 29f, 5.2f, 4f },
            new[] { 0f, 40f, 6.6f, 5f }
        };

        // 由外向内：宽占比、高占比、色阶层（3 是黑心）
        private static readonly float[][] LAYERS =
        {
            new[] { 1f, 1f, 0f }, new[] { 0.8f, 0.88f, 1f },
            new[] { 0.54f, 0.68f, 2f }, new[] { 0.32f, 0.48f, 3f }
        };

        private readonly uint[] _C;
        private float _t;

        public PxShadowFlames()
        {
            _C = PxColor.Fit(PxShadowLib.Ramp(PxShadowLib.VOID), 8);
        }

        /// <summary>一圈绕回起点的噪声：经二维噪声上的圆按 v 偏移（循环不接缝）。</summary>
        private float Lnoise(float t, float v, int seed, float speed)
        {
            return PxMath.Noise2((float)Math.Cos((PxMath.TAU * t) / D) * speed + v,
                (float)Math.Sin((PxMath.TAU * t) / D) * speed, seed);
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float t = _t % D;
            // 烧焦的地面：暗痕，一层紫光铺在上面
            p.Shade(-22f, 0.5f - 3.2f, 22f, 0.5f + 3.2f, (x, y, o) =>
            {
                float dx = x / 22f, dy = (y - 0.5f) / 3.2f;
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d > 1f) return;
                o.C = d < 0.6f ? _C[0] : _C[1];
                o.A = d < 0.85f ? 1f : (1f - d) * 6f;
            });
            p.Glow(0, -2f, 46f, _C[4], 0.3f);
            // 舌尖升起的黑烟，底缘留一道受光边
            PxShadowLib.Cycle(t, D, 14, SEED + 1, r => r.Range(1.2f, 1.9f), (age, L, r) =>
            {
                float u = age / L;
                float x = r.Range(-6f, 6f) + (float)Math.Sin(u * 4f + r.Range(0f, 6f)) * 5f * u;
                float y = -30f - u * r.Range(36f, 52f);
                float rad = 3f + u * 6f;
                float a = Math.Min(1f, u * 6f) * (1f - u) * 0.7f;
                p.Disc(x, y, rad, PxColor.Mix(PxColor.Mix(_C[3], _C[2], 0.5f), _C[1], u), a);
                p.Disc(x - rad * 0.2f, y - rad * 0.3f, rad * 0.5f, _C[3], a * 0.4f);
                p.Disc(x, y + rad * 0.45f, rad * 0.55f, _C[5], a * 0.45f * (1f - u));
            });
        }

        public void Draw(PxPainter p)
        {
            float t = _t % D;
            int gx2 = (int)Math.Round(GX * 2);
            var grid = new sbyte[gx2 * (int)GY];
            void Set(float x, float y, int v)
            {
                int i = (int)Math.Round(x) + (int)GX, j = (int)Math.Round(y) + (int)GY;
                if (i >= 0 && j >= 0 && i < gx2 && j < (int)GY) grid[j * gx2 + i] = (sbyte)v;
            }
            // 由外向内把各舌栅格化，宽舌先铺
            var order = new int[5];
            for (int i = 0; i < 5; i++) order[i] = i;
            Array.Sort(order, (a, b) => Math.Abs(TONGUES[b][0]).CompareTo(Math.Abs(TONGUES[a][0])));
            foreach (int i in order)
            {
                float dx = TONGUES[i][0], H0 = TONGUES[i][1], w = TONGUES[i][2], n = TONGUES[i][3];
                float h = H0 * (0.78f + 0.22f * Lnoise(t, n * 3f, (int)n, 4f));
                float sway = Lnoise(t, n * 7f, (int)n + 9, 3f) * 3f;
                foreach (var lay in LAYERS)
                {
                    float lw = lay[0], lh = lay[1], tone = lay[2];
                    float hl = h * lh;
                    for (float r = 0f; r <= hl; r += 1f)
                    {
                        float u = r / Math.Max(1f, hl);
                        float half = w * lw * (float)Math.Pow(1f - u, 0.85f) * Math.Min(1f, (r + 1.5f) / 3.5f)
                            + Lnoise(t, r * 0.45f + n, (int)n + 20, 6f) * 1.1f
                            + Lnoise(t, r * 1.3f + n * 5f, (int)n + 50, 9f) * 0.6f;
                        float cx = dx + sway * u * u * lh + Lnoise(t, r * 0.2f + n * 2f, (int)n + 30, 5f) * u * 1.4f;
                        if (half < 0.3f) continue;
                        for (int x = (int)Math.Round(cx - half); x <= (int)Math.Round(cx + half); x++)
                        {
                            // 外层肤皮在舌尖附近碎成像素
                            if (tone == 0 && u > 0.45f && Lnoise(t, x * 0.9f + r * 0.7f + n, (int)n + 60, 8f) > 0.35f) continue;
                            Set(x, -r, (int)tone);
                        }
                    }
                }
            }
            uint[] toneColor = { _C[6], _C[4], _C[2], _C[0] };
            // 落盘：淡肤在尖端转白，黑心纯黑
            for (int j = 0; j < GY; j++)
                for (int i = 0; i < gx2; i++)
                {
                    int v = grid[j * gx2 + i];
                    if (v < 0) continue;
                    float x = i - GX, y = j - GY;
                    uint c = toneColor[v];
                    if (v == 0 && y < -24f && (j == 0 || grid[(j - 1) * gx2 + i] < 0))
                        c = y < -32f ? PxColor.White : _C[7];
                    p.Px(x + 0.5f, y + 0.5f, c);
                }
            // 舌尖剥落的淡火舌
            PxShadowLib.Cycle(t, D, 34, SEED, r => r.Range(0.25f, 0.5f), (age, L, r) =>
            {
                float u = age / L;
                int k = r.Int(0, 4);
                float dx = TONGUES[k][0], H0 = TONGUES[k][1];
                float x = dx + r.Range(-4f, 4f) + u * r.Range(-5f, 5f);
                float y = -H0 * r.Range(0.45f, 0.85f) - u * r.Range(10f, 20f);
                float rad = r.Range(1f, 2.2f) * (1f - u) + 0.3f;
                p.Circle(x, y, rad + 0.6f, u < 0.5f ? _C[6] : _C[4]);
                if (rad > 1f) p.Circle(x, y + 0.4f, rad * 0.5f, u < 0.3f ? _C[2] : _C[4]);
            });
            // 飘起的火星，闪烁着退到紫
            PxShadowLib.Cycle(t, D, 30, SEED + 2, r => r.Range(1f, 1.8f), (age, L, r) =>
            {
                float u = age / L;
                float x = r.Range(-12f, 12f) + (float)Math.Sin(u * 6f + r.Range(0f, 6f)) * 5f * u;
                float y = -10f - u * r.Range(40f, 70f);
                if (u > 0.7f && (float)Math.Sin(age * 40f + x) < 0f) return;
                p.Px(x, y, u < 0.3f ? PxColor.White : u < 0.6f ? _C[7] : _C[6]);
                p.Glow(x, y, 3f, _C[6], 0.35f * (1f - u));
            });
            // 光：一圈紫光，但黑心自身不打光
            float fl = 0.85f + 0.15f * Lnoise(t, 0f, 77, 6f);
            p.Glow(0, -16f, 52f, _C[4], 0.5f * fl);
            p.Glow(0, -12f, 26f, _C[6], 0.34f * fl);
            var f = p.Frame;
            for (int j = 0; j < GY; j++)
                for (int i = 0; i < gx2; i++)
                    if (grid[j * gx2 + i] == 3)
                    {
                        int sx = p.CellX(i - GX + 0.5f, j - GY + 0.5f) - f.Ox;
                        int sy = p.CellY(i - GX + 0.5f, j - GY + 0.5f) - f.Oy;
                        if (sx >= 0 && sy >= 0 && sx < f.W && sy < f.H) f.Light[sy * f.W + sx] = 0u;
                    }
        }
    }
}
