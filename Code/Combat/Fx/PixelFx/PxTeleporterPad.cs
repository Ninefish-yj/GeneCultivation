using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 传送台（上游 src/fx/scifi/teleporter-pad.js 移植）：钢制台面浮起涟漪，柔光柱自台面升起，
    /// 光环逐级抬离，亮点穿柱而上。96×104、原点 (48, 92)、时长 2.4s 循环、30fps、地面底。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTeleporterPad : IPxEffect
    {
        public const int FrameW = 96;
        public const int FrameH = 104;
        public const int FrameOx = 48;
        public const int FrameOy = 92;
        public const float Duration = 2.4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("teleporter-pad", "传送台",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float RX = 31f, RY = 7f, PY = -3f, IN = 0.78f, HIGH = -84f;

        private readonly uint[] _C;
        private readonly uint[] _H;
        private readonly PxGhosts _ghosts;
        private float _t;

        public PxTeleporterPad() : this(null, 26) { }

        public PxTeleporterPad(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#120a26"), PxColor.Hex("#26145a"), PxColor.Hex("#3c2296"), PxColor.Hex("#5a3ad2"),
                PxColor.Hex("#7f66f0"), PxColor.Hex("#b4a2ff"), PxColor.Hex("#e6deff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _H = PxColor.Fit(new[]
            {
                PxColor.Hex("#0e0d14"), PxColor.Hex("#1e1c27"), PxColor.Hex("#312e3e"), PxColor.Hex("#4b4759"),
                PxColor.Hex("#6f6a82"), PxColor.Hex("#9d98b0")
            }, 6);

            _ghosts = new PxGhosts(Duration, ground: x => 1e4f,
                box: (x, y) => x >= -46f && x <= 46f && y >= -90f && y <= 10f);

            // 穿柱而上的亮点
            for (int i = 0; i < 40; i++)
            {
                PxMath.Rng g = PxScifiLib.RngOf(seed, i, 71);
                float a = g.Range(0f, PxMath.TAU);
                float r = (float)Math.Sqrt(g.Next()) * RX * IN * 0.9f;
                bool star = i % 3 == 0;
                float vx = g.Range(-4f, 4f);
                float vy = -g.Range(30f, 75f);
                uint col = g.Pick(new[] { PxColor.White, _C[6], _C[5] });
                float size = star ? g.Range(1.8f, 3.4f) : g.Range(0.6f, 1.2f);
                _ghosts.Add(g.Range(0f, Duration), star ? PxKind.Star : PxKind.Mote,
                    (float)Math.Cos(a) * r, PY + (float)Math.Sin(a) * r * (RY / RX),
                    vx, vy, g.Range(0.7f, 1.3f), col, size, PxFlag.None);
            }
        }

        private void Pad(PxPainter p, float ph)
        {
            var C = _C;
            p.Shade(-RX - 1f, PY - RY - 1f, RX + 1f, 2f, (x, y, out_) =>
            {
                float u = x / RX, v = (y - PY) / RY;
                float d = (float)Math.Sqrt(u * u + v * v);
                if (d > 1f)
                {
                    // 鼓身侧面：顶面之下
                    if (Math.Abs(x) <= RX && y > PY && y <= 1f)
                    {
                        float u2 = u, v2 = (y - 3f - PY) / RY;
                        if (Math.Sqrt(u2 * u2 + v2 * v2) <= 1f)
                            out_.C = y == 1f || Math.Abs(x) > RX - 1f ? _H[0]
                                : x < -RX * 0.4f ? _H[3] : x > RX * 0.4f ? _H[1] : _H[2];
                    }
                    return;
                }
                if (d > 0.97f) { out_.C = _H[0]; return; }
                if (d > IN)
                {
                    out_.C = Math.Abs(d - (IN + 0.1f)) < 0.03f ? _H[1]
                        : d < IN + 0.03f ? C[3] : v < -0.3f ? _H[5] : v < 0.2f ? _H[4] : _H[3];
                    return;
                }
                // 光井：涟漪外扩，中部更亮
                float r = d / IN;
                float ring = PxMath.Wrap(r * 3f - ph * 3f, 1f) < 0.16f ? 1f : 0f;
                float heat = (float)Math.Pow(1f - r, 1.5);
                out_.C = r > 0.94f ? C[3] : ring > 0f ? (heat > 0.3f ? PxColor.White : C[6])
                    : heat > 0.55f ? C[6] : heat > 0.25f ? C[5] : r > 0.8f ? C[3] : C[4];
            });

            // 台沿一圈追逐的发光点
            for (int i = 0; i < 10; i++)
            {
                float a = (i / 10f) * PxMath.TAU + 0.15f;
                float x = (float)Math.Cos(a) * RX * 0.885f;
                float y = PY + (float)Math.Sin(a) * RY * 0.885f;
                float k = 0.5f + 0.5f * (float)Math.Cos(PxMath.TAU * (2f * ph - i / 10f));
                p.Px(x, y, k > 0.7f ? PxColor.White : k > 0.4f ? C[5] : C[2]);
                if (k > 0.5f) p.Glow(x, y, 4f, C[4], 0.35f * k);
            }
        }

        private void Lift(PxPainter p, float t, bool near)
        {
            var C = _C;
            for (int i = 0; i < 4; i++)
            {
                float k = PxScifiLib.Since(t, (i / 4f) * Duration, Duration) / 1.25f;
                if (k >= 1f) continue;
                float y = PxMath.Lerp(PY, HIGH + 12f, (float)Math.Pow(k, 0.85));
                float rx = RX * IN * (1f + 0.08f * k);
                float ry = rx * (RY / RX);
                uint c = k < 0.12f ? PxColor.White : k < 0.4f ? C[6] : k < 0.65f ? C[5] : k < 0.85f ? C[4] : C[3];
                float glint = PxMath.Wrap(i * 0.37f + k * 1.5f, 1f) * PxMath.TAU;
                int n = (int)Math.Ceiling(rx * 7f);
                for (int j = 0; j < n; j++)
                {
                    float g = (j / (float)n) * PxMath.TAU;
                    float sg = (float)Math.Sin(g);
                    if ((sg >= 0f) != near) continue;
                    float x = (float)Math.Cos(g) * rx;
                    float yy = y + sg * ry;
                    float dd = PxMath.Wrap(g - glint + PxMath.PI * 3f, PxMath.TAU) - PxMath.PI;
                    bool hot = Math.Abs(dd) < 0.25f;
                    if (k > 0.85f && (j & 1) != 0) continue;
                    p.Px(x, yy, hot && k < 0.8f ? PxColor.White : near ? c : k < 0.4f ? C[5] : C[3]);
                    if (k < 0.3f) p.Px(x, yy + 1f, near ? C[5] : C[3]);
                }
                if (near) p.Glow(0f, y + ry * 0.5f, rx + 8f, C[4], 0.22f * (1f - k));
            }
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float ph = _t / Duration;
            Pad(p, ph);

            // 光柱：立于光井之上，越高越淡
            float W = RX * IN;
            for (int y = (int)Math.Ceiling(HIGH); y < (int)PY; y++)
            {
                float v = (y - PY) / (HIGH - PY);
                float fade = (float)Math.Pow(1f - v, 1.6);
                for (int x = (int)Math.Floor(-W); x <= (int)Math.Ceiling(W); x++)
                {
                    float q = Math.Abs(x + 0.5f) / W;
                    if (q > 1f) continue;
                    p.Blend(x + 0.5f, y + 0.5f, q > 0.9f ? C6() : C5(),
                        fade * (0.07f + 0.26f * (float)Math.Pow(q, 4) + 0.12f * (float)Math.Pow(1f - v, 4)));
                }
            }

            PxScifiLib.Cycle(_t, Duration, 30, 26 + 3, r => r.Range(0.6f, 1.1f), (age, life, r, i) =>
            {
                float k = age / life;
                float x = r.Range(-0.9f, 0.9f) * W;
                float y = PxMath.Lerp(PY - 2f, HIGH + 10f, k);
                float L = 3f + 7f * k;
                p.Line(x, y, x, y + L, u => u < 0.3f ? C6() : C4(), (1f - k) * 1.2f);
            });

            Lift(p, _t, false);
            for (int y = (int)(PY - 6); y > (int)(HIGH + 20); y -= 12)
                p.Glow(0f, y, W + 8f, C4(), 0.16f * (1f - (y - PY) / (HIGH - PY)));
        }

        public void Draw(PxPainter p)
        {
            Lift(p, _t, true);
            _ghosts.At(_t).Draw(p);

            float k = 0.85f + 0.15f * (float)Math.Sin(PxMath.TAU * 2f * (_t / Duration));
            foreach (var x in new[] { -RX * 0.6f, 0f, RX * 0.6f })
                p.Glow(x, PY, 20f, C4(), 0.25f * k);
            p.Glow(0f, PY, 10f, PxColor.White, 0.3f * k);
        }

        private uint C4() { return _C[4]; }
        private uint C5() { return _C[5]; }
        private uint C6() { return _C[6]; }
    }
}
