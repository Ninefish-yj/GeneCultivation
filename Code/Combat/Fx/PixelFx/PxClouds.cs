using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 云与月（上游 src/fx/weather/clouds.js 的移植）：三层云堆飘向月夜，顶部银亮、腹部沉暗，
    /// 靠近月面的边缘泛银；圆盘带海斑与亮边，外圈三圈光晕。320×180、原点 (160,180)、时长 12s 循环。
    /// 云体分层配方改编自 Sprite Fusion 开源雾（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxClouds : IPxEffect
    {
        public const int FrameW = 320;
        public const int FrameH = 180;
        public const int FrameOx = 160;
        public const int FrameOy = 180;
        public const float Duration = 12f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("clouds", "云月",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float D = Duration;
        private const float MX = 92f, MY = -128f, MR = 12f;

        private sealed class Layer
        {
            public int N;
            public float W0, W1, H0, H1, Y0, Y1, V, Life0, Life1, Alpha;
            public int[] Tone;
        }

        private static readonly Layer[] Layers =
        {
            new Layer { N = 7,  W0 = 40,  W1 = 70,  H0 = 6,  H1 = 11, Y0 = -150, Y1 = -110, V = 3,  Life0 = 8,  Life1 = 11, Alpha = 0.7f,  Tone = new[] { 2, 3, 4, 5 } },
            new Layer { N = 6,  W0 = 60,  W1 = 100, H0 = 9,  H1 = 15, Y0 = -120, Y1 = -70,  V = 6,  Life0 = 8,  Life1 = 11, Alpha = 0.88f, Tone = new[] { 1, 2, 4, 6 } },
            new Layer { N = 5,  W0 = 90,  W1 = 140, H0 = 12, H1 = 20, Y0 = -80,  Y1 = -30,  V = 10, Life0 = 9,  Life1 = 12, Alpha = 1f,    Tone = new[] { 1, 2, 3, 6 } },
        };

        private readonly uint[] _C;
        private readonly int _s;
        private float _t;

        public PxClouds() : this(null, 7) { }

        public PxClouds(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#0c0c18"), PxColor.Hex("#16172a"), PxColor.Hex("#232540"),
                PxColor.Hex("#363a5a"), PxColor.Hex("#545a80"), PxColor.Hex("#8088ae"),
                PxColor.Hex("#bcc4e2"), PxColor.Hex("#f2f4ff")
            };
            _C = PxColor.Fit(pal, 8);
            _s = seed;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private void Moon(PxPainter p)
        {
            p.Shade(MX - MR - 1f, MY - MR - 1f, MX + MR + 1f, MY + MR + 1f, (x, y, o) =>
            {
                float dx = x - MX, dy = y - MY;
                float d = (float)Math.Sqrt(dx * dx + dy * dy) / MR;
                if (d > 1f) return;
                bool sea = (dx + 4) * (dx + 4) + (dy + 2) * (dy + 2) < 14f
                    || (dx - 3) * (dx - 3) + (dy - 4) * (dy - 4) < 9f
                    || (dx - 5) * (dx - 5) + (dy + 5) * (dy + 5) < 4f;
                o.C = d > 0.86f ? (dx + dy < 0f ? _C[6] : PxColor.White)
                    : sea ? _C[5] : d < 0.5f && dx + dy < 0f ? PxColor.White : _C[7];
            });
        }

        private void Cloud(PxPainter p, Layer L, int j, int i)
        {
            int seed = _s;
            float R(int k) => PxMath.Rand(seed, j, i, k);
            float life = L.Life0 + R(1) * (L.Life1 - L.Life0);
            float age = PxMath.Wrap(_t - R(2) * D, D);
            if (age >= life) return;
            float u = age / life;
            float grow = Math.Min(1f, u * 4f) * Math.Min(1f, (1f - u) * 4f);
            float w = (L.W0 + R(3) * (L.W1 - L.W0)) * (0.6f + 0.4f * grow);
            float x0 = -200f + R(4) * 330f + L.V * age;
            float baseY = L.Y0 + R(5) * (L.Y1 - L.Y0);
            float H = (L.H0 + R(6) * (L.H1 - L.H0)) * grow;
            if (H < 1.5f) return;

            var puffs = new List<float[]>();
            int n = 4 + (int)Math.Floor(R(7) * 4f);
            for (int k = 0; k < n; k++)
            {
                float f = (k + 0.5f) / n;
                float r = H * (0.5f + 0.35f * (float)Math.Sin(Math.PI * f)) * (0.75f + 0.5f * R(10 + k))
                          * (1f + 0.06f * (float)Math.Sin(PxWeatherLib.Tau * _t / D + k + i));
                puffs.Add(new[]
                {
                    x0 + w * (f - 0.5f) + (R(20 + k) - 0.5f) * 6f,
                    baseY - r * 0.3f - R(30 + k) * H * 0.15f, r
                });
            }
            int mid = 1 + (int)Math.Floor(R(8) * 3f);
            for (int k = 0; k < mid; k++)
            {
                float f = 0.3f + R(40 + k) * 0.4f;
                float r = H * (0.75f + 0.35f * R(50 + k)) * (1f + 0.05f * (float)Math.Sin(PxWeatherLib.Tau * _t / D + k * 2 + i));
                puffs.Add(new[] { x0 + w * (f - 0.5f), baseY - H * 0.55f - r * 0.2f, r });
            }

            float x1 = x0 - w / 2f - H, x2 = x0 + w / 2f + H;
            var B = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            int xa = (int)Math.Max(B.X0, Math.Floor(x1));
            int xb = (int)Math.Min(B.X1 - 1f, Math.Ceiling(x2));
            for (int x = xa; x <= xb; x++)
            {
                float cx = x + 0.5f;
                float top = float.MaxValue, top2 = float.MaxValue;
                foreach (var pu in puffs)
                {
                    float dx = cx - pu[0];
                    if (dx * dx >= pu[2] * pu[2]) continue;
                    float y = pu[1] - (float)Math.Sqrt(pu[2] * pu[2] - dx * dx);
                    if (y < top) { top2 = top; top = y; }
                    else if (y < top2) top2 = y;
                }
                if (top == float.MaxValue) continue;
                float end = Math.Min(cx - x1, x2 - cx) / H;
                float bot = baseY + 1.5f + (float)Math.Sin(cx * 0.21f + i) * 0.8f - (end < 1f ? (1f - end) * 4f : 0f);
                if (bot <= top) continue;
                float h = bot - top;
                int inner = top2 - top > 2.5f && top2 < bot - 2f ? (int)Math.Floor(top2) : -999;
                int ya = (int)Math.Floor(top), yb = (int)Math.Floor(bot);
                for (int y = ya; y < yb; y++)
                {
                    float d = y + 0.5f - top, v = d / h;
                    float th = PxWeatherLib.Bayer(x, y) * 0.12f;
                    float md = (float)Math.Sqrt((cx - MX) * (cx - MX) + (y - MY) * (y - MY));
                    int c = d < 1f ? L.Tone[3] : v < 0.25f + th ? L.Tone[2] : v < 0.62f + th ? L.Tone[1] : L.Tone[0];
                    if (y == inner) c = Math.Max(c, L.Tone[2]);
                    if (bot - y - 0.5f < 1f && v > 0.5f) c = Math.Max(0, L.Tone[0] - 1);
                    if (md < 46f && (d < 2f || y == inner || v < 0.3f)) c = Math.Min(7, c + (md < 24f ? 2 : 1));
                    float a = L.Alpha * Math.Min(1f, grow * 1.5f);
                    if (a >= 1f) p.Px(x, y, _C[c]);
                    else p.Blend(x, y, _C[c], a);
                    if (d < 1f && md < 46f) p.Light(x, y, _C[6], 0.35f * (1f - md / 46f));
                }
            }
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            Moon(p);
            for (int j = 0; j < Layers.Length; j++)
                for (int i = 0; i < Layers[j].N; i++)
                    Cloud(p, Layers[j], j, i);
            p.Glow(MX, MY, 110f, _C[4], 0.14f);
            p.Glow(MX, MY, 40f, _C[5], 0.25f);
            p.Glow(MX, MY, 18f, _C[6], 0.3f);
        }
    }
}
