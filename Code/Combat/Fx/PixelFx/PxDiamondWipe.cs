using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 菱形擦除（上游 src/fx/transitions/diamond-wipe.js 移植）：一面刻面菱形点阵横扫铺开，棱脊受光、边缘发亮，
    /// 锁定后冷却到黑；再如宝石般浮起缩小并带闪光离开。320×180、原点 (0,0)、时长 2.0s、30fps、夜空底。
    /// 刻面明暗（受光脊/朝光面/背光面/亮缘）改编自 Sprite Fusion 开源冰晶（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxDiamondWipe : IPxEffect
    {
        public const int FrameW = PxTransitionsLib.W;
        public const int FrameH = PxTransitionsLib.H;
        public const int FrameOx = 0;
        public const int FrameOy = 0;
        public const float Duration = 2.0f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("diamond-wipe", "菱形擦除",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const int S = 32;
        private const float HD = S / 2f + 1f;
        private const float GROW = 0.24f, IN0 = 0.04f, IN1 = 0.66f, OUT0 = 1.05f, OUT1 = 1.56f;

        private sealed class Dia
        {
            public float Cx, Cy, Tin, Tout, Spin;
            public bool Glint;
        }

        private readonly uint[] _C;
        private readonly uint _ink;
        private readonly List<Dia> _L;
        private float _t;

        public PxDiamondWipe() : this(null, 1) { }

        public PxDiamondWipe(uint[] palette = null, int seed = 1)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#140a26"), PxColor.Hex("#2b1252"), PxColor.Hex("#481c88"), PxColor.Hex("#6b2cc0"),
                PxColor.Hex("#9a48ec"), PxColor.Hex("#c684ff"), PxColor.Hex("#ecc8ff"), PxColor.White
            };
            _C = PxColor.Fit(pal, 8);
            _ink = PxColor.Hex("#0b0a10");
            _L = BuildLattice(seed);
        }

        private List<Dia> BuildLattice(int seed)
        {
            var outp = new List<Dia>();
            int jMax = (int)Math.Ceiling(FrameH / (S / 2f)) + 1;
            int iMax = (int)Math.Ceiling(FrameW / (float)S) + 1;
            for (int j = -1; j <= jMax; j++)
                for (int i = -1; i <= iMax; i++)
                {
                    float cx = i * S + ((j & 1) != 0 ? S / 2f : 0f);
                    float cy = (j * S) / 2f;
                    if (cx + HD < 0 || cy + HD < 0 || cx - HD > FrameW || cy - HD > FrameH) continue;
                    float u = PxMath.Clamp((cx + 0.45f * cy) / (FrameW + 0.45f * FrameH));
                    float jr = PxMath.Rand(i, j, seed);
                    outp.Add(new Dia
                    {
                        Cx = cx,
                        Cy = cy,
                        Tin = IN0 + (IN1 - IN0) * PxMath.Clamp(u + (jr - 0.5f) * 0.08f),
                        Tout = OUT0 + (OUT1 - OUT0) * PxMath.Clamp(u + (PxMath.Rand(i, j, seed + 1) - 0.5f) * 0.08f),
                        Glint = jr < 0.3f,
                        Spin = PxMath.Rand(i, j, seed + 2) * 3f
                    });
                }
            return outp;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t;
            var FACE = new uint[4][]
            {
                new[] { _C[2], _C[1], _C[0] },
                new[] { _C[1], _C[0], _C[0] },
                new[] { _C[1], _C[0], _C[0] },
                new[] { _C[0], _C[0], _ink }
            };
            var glints = new List<KeyValuePair<Dia, KeyValuePair<float, float>>>();

            foreach (var d in _L)
            {
                float ki = (t - d.Tin) / GROW, ko = (t - d.Tout) / GROW;
                if (d.Glint && ko > 0.7f && ko < 1.5f)
                    glints.Add(new KeyValuePair<Dia, KeyValuePair<float, float>>(d,
                        new KeyValuePair<float, float>((ko - 0.7f) / 0.8f, 0f)));
                if (ki <= 0f || ko >= 1f) continue;

                float hd = HD * (ko > 0f ? 1f - PxMath.InBack(ko, 2f) : PxMath.OutBack(Math.Min(1f, ki), 2.2f));
                float heat = ko > 0f ? PxMath.Smooth(0f, 0.35f, ko) : 1f - PxMath.Smooth(0.45f, 1.25f, ki);
                if (hd < 0.5f) continue;
                bool settled = heat <= 0f;

                int y0 = Math.Max(0, (int)Math.Floor(d.Cy - hd));
                int y1 = Math.Min(FrameH - 1, (int)Math.Ceiling(d.Cy + hd));
                for (int y = y0; y <= y1; y++)
                {
                    float dy = y + 0.5f - d.Cy;
                    float w = hd - Math.Abs(dy);
                    if (w <= 0f) continue;
                    int x0 = Math.Max(0, (int)Math.Ceiling(d.Cx - w - 0.5f));
                    int x1 = Math.Min(FrameW - 1, (int)Math.Floor(d.Cx + w - 0.5f));
                    if (x1 < x0) continue;
                    if (settled) { p.Rect(x0, y, x1 - x0 + 1, 1, _ink); continue; }

                    int st = heat > 0.66f ? 0 : heat > 0.33f ? 1 : 2;
                    for (int x = x0; x <= x1; x++)
                    {
                        float dx = x + 0.5f - d.Cx;
                        float e = hd - Math.Abs(dx) - Math.Abs(dy);
                        int q = (dy < 0f ? 0 : 2) + (dx < 0f ? 0 : 1);
                        bool vr = dx > -1f && dx <= 0f, hr = dy > -1f && dy <= 0f;
                        uint c;
                        if (e < 1f)
                        {
                            uint[] rim =
                            {
                                heat > 0.5f ? PxColor.White : _C[6],
                                heat > 0.5f ? _C[6] : _C[5],
                                heat > 0.5f ? _C[5] : _C[4],
                                heat > 0.5f ? _C[4] : _C[3]
                            };
                            c = heat > 0.15f ? rim[q] : _ink;
                            if (heat > 0.15f) p.Light(x, y, _C[5], 0.4f * heat * (q == 0 ? 1f : 0.6f));
                        }
                        else if (e < 2f && q == 0 && heat > 0.4f) c = _C[5];
                        else if ((vr || hr) && heat > 0.3f)
                        {
                            bool tip = vr && dy < -hd + 4f;
                            float sheen = Math.Abs((((x + y - t * 260f) % 90f) + 90f) % 90f - 45f);
                            c = tip || (sheen < 3f && heat > 0.5f) ? PxColor.White
                                : vr && dy < 0f ? (heat > 0.6f ? _C[6] : _C[5])
                                : heat > 0.6f ? _C[3] : _C[2];
                        }
                        else c = heat > 0.15f ? FACE[q][st] : _ink;
                        p.Px(x, y, c);
                    }
                }
                if (!settled) p.Glow(d.Cx, d.Cy, hd + 6, _C[4], 0.22f * heat);
                if (ki > 0.6f && ki < 1.8f && d.Glint)
                    glints.Add(new KeyValuePair<Dia, KeyValuePair<float, float>>(d,
                        new KeyValuePair<float, float>((ki - 0.6f) / 1.2f, hd)));
            }

            foreach (var g in glints)
            {
                var d = g.Key;
                float u = g.Value.Key, hd = g.Value.Value;
                if (u <= 0f || u >= 1f) continue;
                float y = hd > 0f ? d.Cy - hd : d.Cy;
                PxTransitionsLib.Glint(p, d.Cx, y, 9f * (float)Math.Pow(Math.Sin(Math.PI * u), 0.7),
                    d.Spin + u * 1.5f, _C[6], _C[5]);
            }
        }
    }
}
