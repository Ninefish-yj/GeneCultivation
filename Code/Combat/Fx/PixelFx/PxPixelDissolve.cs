using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 像素溶解（上游 src/fx/transitions/pixel-dissolve.js 移植）：方块簇逐块闪入，先白轮廓胀成块再填黑冷却并带闪光；
    /// 随后闪出，轮廓收拢到块心，最小的几颗以碎点收尾。320×180、原点 (0,0)、时长 2.2s、30fps、夜空底。
    /// 闪光与像素碎点改编自 Sprite Fusion 开源 sparkle（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxPixelDissolve : IPxEffect
    {
        public const int FrameW = PxTransitionsLib.W;
        public const int FrameH = PxTransitionsLib.H;
        public const int FrameOx = 0;
        public const int FrameOy = 0;
        public const float Duration = 2.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("pixel-dissolve", "像素溶解",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float P = 0.17f, IN0 = 0.04f, IN1 = 0.8f, OUT0 = 1.12f, OUT1 = 1.85f;
        private const int CELL = 20;

        private sealed class Block
        {
            public float X, Y, S, Tin, Tout, Gx, Gy, Spin, L;
            public bool Glint;
        }

        private readonly uint[] _C;
        private readonly uint _ink;
        private readonly List<Block> _blocks;
        private float _t;

        public PxPixelDissolve() : this(null, 1) { }

        public PxPixelDissolve(uint[] palette = null, int seed = 1)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#1a0516"), PxColor.Hex("#3d0a33"), PxColor.Hex("#701560"), PxColor.Hex("#b0228f"),
                PxColor.Hex("#f53cd1"), PxColor.Hex("#ff86e6"), PxColor.Hex("#ffd2f6"), PxColor.White
            };
            _C = PxColor.Fit(pal, 8);
            _ink = PxColor.Hex("#0b0a10");
            _blocks = BuildLayout(seed);
        }

        private static float[] Rank(List<Block> bs, Func<Block, float> key)
        {
            int n = bs.Count;
            var order = new int[n];
            for (int i = 0; i < n; i++) order[i] = i;
            Array.Sort(order, (a, b) => key(bs[a]).CompareTo(key(bs[b])));
            var outp = new float[n];
            for (int k = 0; k < n; k++) outp[order[k]] = n <= 1 ? 0f : k / (float)(n - 1);
            return outp;
        }

        private static List<Block> BuildLayout(int seed)
        {
            var blocks = new List<Block>();
            for (int cy = 0; cy < FrameH / CELL; cy++)
                for (int cx = 0; cx < FrameW / CELL; cx++)
                {
                    float h = PxMath.Rand(cx, cy, seed);
                    int n = h < 0.32f ? 1 : h < 0.74f ? 2 : 4;
                    float s = CELL / (float)n;
                    for (int j = 0; j < n; j++)
                        for (int i = 0; i < n; i++)
                            blocks.Add(new Block { X = cx * CELL + i * s, Y = cy * CELL + j * s, S = s });
                }

            float At(Block b, int sd) => PxMath.Fbm((b.X + b.S / 2f) / 64f, (b.Y + b.S / 2f) / 64f, sd, 3);
            var uin = Rank(blocks, b => At(b, seed) + 0.22f * PxMath.Rand((int)b.X, (int)b.Y, seed + 1)
                + (b.S == 20 ? 0.12f : b.S == 5 ? -0.08f : 0f));
            var uout = Rank(blocks, b => At(b, seed + 7) + 0.22f * PxMath.Rand((int)b.X, (int)b.Y, seed + 2)
                + (b.S == 20 ? -0.14f : b.S == 5 ? 0.1f : 0f));

            for (int i = 0; i < blocks.Count; i++)
            {
                var b = blocks[i];
                int bx = (int)b.X, by = (int)b.Y;
                b.Tin = IN0 + uin[i] * (IN1 - IN0);
                b.Tout = OUT0 + uout[i] * (OUT1 - OUT0);
                b.Glint = PxMath.Rand(bx, by, seed + 3) < (b.S >= 10 ? 0.32f : 0.1f);
                b.Gx = b.X + (PxMath.Rand(bx, by, seed + 4) < 0.5f ? 0f : b.S);
                b.Gy = b.Y + (PxMath.Rand(bx, by, seed + 5) < 0.5f ? 0f : b.S);
                b.Spin = (PxMath.Rand(bx, by, seed + 6) - 0.5f) * 3f;
                b.L = b.S == 20 && PxMath.Rand(bx, by, seed + 8) < 0.45f
                    ? 9f + 6f * PxMath.Rand(bx, by, seed + 9)
                    : 2.5f + b.S * 0.32f;
            }
            return blocks;
        }

        private void Square(PxPainter p, float x, float y, float s, uint fill, uint rim)
        {
            int X = (int)Math.Round(x), Y = (int)Math.Round(y), S = Math.Max(1, (int)Math.Round(s));
            if (fill != 0u) p.Rect(X, Y, S, S, fill);
            if (rim != 0u && S > 2)
            {
                p.Rect(X, Y, S, 1, rim);
                p.Rect(X, Y + S - 1, S, 1, rim);
                p.Rect(X, Y, 1, S, rim);
                p.Rect(X + S - 1, Y, 1, S, rim);
            }
        }

        private void Mote(PxPainter p, float x, float y, uint c, bool cross)
        {
            p.Px(x, y, c);
            if (cross)
            {
                p.Px(x + 1, y, c); p.Px(x - 1, y, c); p.Px(x, y + 1, c); p.Px(x, y - 1, c);
            }
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t;
            int frame = (int)Math.Floor(t * 15f);
            var glints = new List<KeyValuePair<Block, KeyValuePair<float, float>>>();

            for (int n = 0; n < _blocks.Count; n++)
            {
                var b = _blocks[n];
                float ki = (t - b.Tin) / P, ko = (t - b.Tout) / P;
                float cx = b.X + b.S / 2f, cy = b.Y + b.S / 2f;
                if (ki < 0f || ko >= 1.6f) continue;

                if (ko < 0f)
                {
                    if (ki >= 1f)
                    {
                        Square(p, b.X, b.Y, b.S, _ink, 0u);
                    }
                    else
                    {
                        float g = ki < 0.35f ? 0.35f + 0.65f * PxMath.OutBack(ki / 0.35f) : 1f;
                        float h = b.S * g;
                        uint rim = ki < 0.45f ? PxColor.White : ki < 0.6f ? _C[6] : ki < 0.75f ? _C[5] : ki < 0.9f ? _C[4] : _C[3];
                        Square(p, cx - h / 2f, cy - h / 2f, h, ki > 0.2f ? _ink : 0u, rim);
                        if (ki < 0.3f && b.S >= 10f)
                        {
                            p.Px(cx - 0.5f, cy - 0.5f, PxColor.White);
                            p.Px(cx + 0.5f, cy - 0.5f, _C[6]);
                            p.Px(cx - 1.5f, cy - 0.5f, _C[6]);
                            p.Px(cx - 0.5f, cy + 0.5f, _C[6]);
                            p.Px(cx - 0.5f, cy - 1.5f, _C[6]);
                        }
                        p.Glow(cx, cy, b.S * 0.8f + 4f, _C[5], 0.45f * (1f - ki));
                    }
                    if (b.Glint && ki > 0.15f && ki < 1.6f)
                        glints.Add(new KeyValuePair<Block, KeyValuePair<float, float>>(b,
                            new KeyValuePair<float, float>((ki - 0.15f) / 1.45f, 1f)));
                    if (ki < 1.4f && PxMath.Rand(frame, n, 9) < 0.35f)
                    {
                        float mx = b.X + PxMath.Rand(frame, n, 10) * (b.S + 6f) - 3f;
                        float my = b.Y + PxMath.Rand(frame, n, 11) * (b.S + 6f) - 3f;
                        Mote(p, mx, my, PxMath.Rand(frame, n, 12) < 0.5f ? PxColor.White : _C[6],
                            PxMath.Rand(frame, n, 17) < 0.25f);
                    }
                }
                else
                {
                    if (ko < 0.35f)
                    {
                        float q = ko / 0.35f;
                        Square(p, b.X, b.Y, b.S, _ink, q < 0.4f ? _C[4] : q < 0.75f ? _C[5] : _C[6]);
                        p.Glow(cx, cy, b.S * 0.8f + 3f, _C[4], 0.35f * q);
                    }
                    else if (ko < 0.75f)
                    {
                        float q = (ko - 0.35f) / 0.4f;
                        float h = b.S * (1f - PxMath.InQuad(q) * 0.85f);
                        Square(p, cx - h / 2f, cy - h / 2f, h, 0u, q < 0.5f ? PxColor.White : _C[6]);
                        p.Glow(cx, cy, b.S * 0.8f + 4f, _C[5], 0.45f * (1f - q * 0.5f));
                    }
                    else if (ko < 1f)
                    {
                        float q = (ko - 0.75f) / 0.25f;
                        p.Px(cx - 0.5f, cy - 0.5f, PxColor.White);
                        if (q < 0.5f)
                        {
                            p.Px(cx + 0.5f, cy - 0.5f, _C[6]);
                            p.Px(cx - 1.5f, cy - 0.5f, _C[6]);
                            p.Px(cx - 0.5f, cy + 0.5f, _C[6]);
                            p.Px(cx - 0.5f, cy - 1.5f, _C[6]);
                        }
                        p.Glow(cx, cy, b.S * 0.5f + 3f, _C[5], 0.35f * (1f - q));
                    }
                    if (b.Glint && ko > 0.3f)
                        glints.Add(new KeyValuePair<Block, KeyValuePair<float, float>>(b,
                            new KeyValuePair<float, float>((ko - 0.3f) / 1.3f, -1f)));
                    if (ko > 0.3f && ko < 1.5f && PxMath.Rand(frame, n, 13) < 0.3f)
                    {
                        float mx = b.X + PxMath.Rand(frame, n, 14) * (b.S + 6f) - 3f;
                        float my = b.Y + PxMath.Rand(frame, n, 15) * (b.S + 6f) - 3f;
                        Mote(p, mx, my, PxMath.Rand(frame, n, 16) < 0.5f ? PxColor.White : _C[6],
                            PxMath.Rand(frame, n, 18) < 0.25f);
                    }
                }
            }

            foreach (var g in glints)
            {
                var b = g.Key;
                float u = g.Value.Key, dir = g.Value.Value;
                if (u <= 0f || u >= 1f) continue;
                float L = b.L * (float)Math.Pow(Math.Sin(Math.PI * u), 0.7);
                PxTransitionsLib.Glint(p, b.Gx, b.Gy, L, b.Spin * u * dir + 0.4f, _C[5], _C[4]);
                if (b.L > 8f) p.Glow(b.Gx, b.Gy, 18f + L, _C[5], 0.25f * (float)Math.Sin(Math.PI * u));
            }
        }
    }
}
