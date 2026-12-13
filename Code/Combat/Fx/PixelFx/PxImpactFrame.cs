using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 漫画冲击帧（上游 impacts/impact-frame）：两帧白底黑爆线冲向命中点、两帧反相，
    /// 之后黑线抽成白线往画面外拉走。整屏 8 帧全部预算好，播放时只查表。0.3s。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxImpactFrame : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("impact-frame", "漫画冲击帧", 320, 180, 160, 90, 0.3f, 30, "black");

        private const int W = 320;
        private const int H = 180;
        private const float Frame = 1f / 30f;

        private struct Line
        {
            public float A, Inner, W;
        }

        private readonly uint _ink;
        private readonly uint _paper;
        private readonly byte[][] _masks = new byte[8][];
        private float _t;

        public PxImpactFrame(int lines = 64, int seed = 19)
        {
            var pal = PxColor.Fit(new[] { PxColor.Hex("#000000"), PxColor.Hex("#ffffff") }, 3);
            _ink = pal[0];
            _paper = pal[2];
            var r = new PxMath.Rng(seed);
            float x0 = -Meta.Ox, y0 = -Meta.Oy;
            var sets = new[] { Burst(r, lines), Burst(r, lines) };
            var jit = new[]
            {
                new[] { (float)Math.Round(r.Range(-2f, 2f)), (float)Math.Round(r.Range(-1f, 1f)) },
                new[] { (float)Math.Round(r.Range(-2f, 2f)), (float)Math.Round(r.Range(-1f, 1f)) }
            };
            var ph = new[] { r.Range(0f, PxMath.TAU), r.Range(0f, PxMath.TAU), r.Range(0f, PxMath.TAU), r.Range(0f, PxMath.TAU) };

            for (int f = 0; f < 8; f++)
            {
                var m = new byte[W * H];
                var set = sets[f % 2];
                int n = set.Length;
                float jx = f < 4 ? jit[f % 2][0] : 0f, jy = f < 4 ? jit[f % 2][1] : 0f;
                float reach = f < 4 ? 0f : (float)Math.Pow((f - 3) / 4.5, 1.5);
                float thin = f < 4 ? 1f : 1f - (f - 3) / 5.5f;
                for (int j = 0; j < H; j++)
                    for (int i = 0; i < W; i++)
                    {
                        float X = x0 + i + 0.5f - jx, Y = y0 + j + 0.5f - jy;
                        float rho = (float)Math.Sqrt(X * X + (Y * 1.35f) * (Y * 1.35f));
                        float ang = (float)Math.Atan2(Y * 1.35f, X);
                        int slot = (int)Math.Floor((((ang % PxMath.TAU) + PxMath.TAU) % PxMath.TAU) / (PxMath.TAU / n));
                        bool line = false;
                        for (int k = -1; k <= 1 && !line; k++)
                        {
                            var l = set[((slot + k + n) % n + n) % n];
                            float d = (((ang - l.A) % PxMath.TAU) + PxMath.TAU) % PxMath.TAU;
                            if (d > Math.PI) d = PxMath.TAU - d;
                            float inner = l.Inner + reach * 150f;
                            float hw = l.W * PxMath.Clamp((rho - inner) / 40f) * thin;
                            line = rho > inner && d * rho < Math.Max(0.5f, hw);
                        }
                        if (f < 4)
                        {
                            float r2 = (float)Math.Sqrt(X * X + (Y * 1.1f) * (Y * 1.1f));
                            float core = Spikes((float)Math.Atan2(Y * 1.1f, X), ph[f]) * (f == 0 ? 0.85f : 1f + f * 0.08f);
                            m[j * W + i] = (byte)(r2 < core ? (r2 < 4 + f ? 2 : 1) : line ? 1 : 2);
                        }
                        else m[j * W + i] = (byte)(line ? 2 : 0);
                    }
                _masks[f] = m;
            }
        }

        private static Line[] Burst(PxMath.Rng r, int n)
        {
            var set = new Line[n];
            for (int i = 0; i < n; i++)
            {
                bool thick = r.Chance(0.18f);
                set[i] = new Line
                {
                    A = ((i + r.Range(0.1f, 0.9f)) / n) * PxMath.TAU,
                    Inner = thick ? r.Range(30f, 48f) : r.Range(18f, 70f),
                    W = thick ? r.Range(5f, 8f) : r.Range(1.2f, 3.6f)
                };
            }
            return set;
        }

        /// <summary>中间的锯齿爆发：一个每帧顶点都在抖的星。</summary>
        private static float Spikes(float a, float ph)
        {
            return 10f + 6f * Math.Abs((float)Math.Sin(a * 5 + ph)) + 4f * Math.Abs((float)Math.Sin(a * 11 + ph * 2.7f)) + 2f * (float)Math.Sin(a * 23 + ph);
        }

        public void Update(float dt)
        {
            _t += dt;
        }

        public void DrawBack(PxPainter p)
        {
        }

        public void Draw(PxPainter p)
        {
            int f = (int)Math.Floor(_t / Frame + 1e-6f);
            if (f >= 8) return;
            var m = _masks[f];
            bool inv = f == 2 || f == 3;
            uint ink = inv ? _paper : _ink, paper = inv ? _ink : _paper;
            float x0 = -Meta.Ox, y0 = -Meta.Oy;
            p.Shade(x0, y0, x0 + W, y0 + H, (x, y, o) =>
            {
                int i = (int)Math.Floor(x - x0), j = (int)Math.Floor(y - y0);
                if (i < 0 || j < 0 || i >= W || j >= H) return;
                byte v = m[j * W + i];
                o.C = v == 1 ? ink : v == 2 ? (f < 4 ? paper : _paper) : 0u;
                o.A = 1f;
            });
        }
    }
}
