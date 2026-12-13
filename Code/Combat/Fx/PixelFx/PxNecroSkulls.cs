using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 死灵骷髅（上游 shadow/necro-skulls）： spectral 骷髅沿倾斜轨道绕一团冷绿火焰环行，穿到火后再绕到火前，
    /// 眼窝点亮，身后拖一缕鬼影烟。136×116、原点 (68,108)、时长 3s 循环、地面背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxNecroSkulls : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("necro-skulls", "死灵骷髅", 136, 116, 68, 108, 3f, 30, "ground");

        private const float CY = -52f, FB = -32f, FH = 34f;
        private const float RX = 42f, RY = 11f, TILT = -0.12f, D = 3f, N = 5;
        private const int SEED = 6;

        private static readonly string[] SKULL =
        {
            "...kkkkk...",
            ".kkhhhllkk.",
            "khhhhlllmmk",
            "khhllllllmk",
            "kleeeleeemk",
            "kleeeleeedk",
            "kmleelleedk",
            ".kmllnllmk.",
            ".kmmlnlmdk.",
            "..kmmmmmk..",
            "..ktgtgtk..",
            "...kkkkk..."
        };

        private sealed class SkullPos { public float X, Y, Z, A; }

        private readonly uint[] _C;
        private readonly uint[] _K;
        private float _t;

        public PxNecroSkulls()
        {
            _C = PxColor.Fit(PxShadowLib.Ramp(new[]
            {
                "#040e10", "#0a2228", "#0f3d44", "#16615f", "#23907f", "#45c4a0", "#9af0c8", "#e8fff4"
            }), 8);
            _K = PxColor.Fit(PxShadowLib.Ramp(new[]
            {
                "#0c1a1c", "#2c4a4a", "#5c847c", "#a6cdb8", "#e4fff0"
            }), 5);
        }

        /// <summary>骷髅在 t 时刻的位置：绕倾斜轨道一圈、上下浮动；z&gt;0 在火焰之前。</summary>
        private SkullPos SkullAt(int i, float t)
        {
            float a = (PxMath.TAU * t) / D + (i * PxMath.TAU) / N;
            float ex = (float)Math.Cos(a) * RX, ey = (float)Math.Sin(a) * RY;
            float bob = (float)Math.Sin((PxMath.TAU * 2f * t) / D + i * 1.7f) * 2f;
            float ct = (float)Math.Cos(TILT), st = (float)Math.Sin(TILT);
            return new SkullPos
            {
                X = ex * ct - ey * st,
                Y = CY + ex * st + ey * ct + bob,
                Z = (float)Math.Sin(a),
                A = a
            };
        }

        /// <summary>骷髅沿轨道拖出的鬼影烟：团块随年龄膨胀、上升、变薄。</summary>
        private void Tail(PxPainter p, int i, float t)
        {
            for (int k = 8; k >= 1; k--)
            {
                float tt = t - k * 0.05f;
                var s = SkullAt(i, tt);
                float age = k / 8f;
                float r = 2f + age * 3.6f;
                float a = (1f - age) * 0.5f * (0.6f + 0.4f * (s.Z + 1f) / 2f);
                uint c = age < 0.4f ? _C[5] : age < 0.7f ? _C[4] : _C[3];
                p.Disc(s.X, s.Y - age * 7f + 2f, r, c, a);
            }
        }

        private void DrawSkull(PxPainter p, SkullPos s, float t, int i)
        {
            bool front = s.Z >= 0f;
            float depth = 0.55f + 0.45f * (s.Z + 1f) / 2f;
            // 前侧骨色亮、受光；后侧压暗
            uint k0 = _K[0], d = front ? _K[1] : _K[0], m = front ? _K[2] : _K[1];
            uint l = front ? _K[3] : _K[2], h = front ? _K[4] : _K[3];
            uint t0 = front ? _K[3] : _K[2];
            int x0 = (int)Math.Round(s.X) - 5, y0 = (int)Math.Round(s.Y) - 6;
            DrawSkullSprite(p, k0, d, m, l, h, t0, x0, y0);
            // 眼睛：暗里的冷光点，骷髅转向我们时眨亮
            float k = (0.5f + 0.5f * (float)Math.Sin((PxMath.TAU * 3f * t) / D + i * 2.1f)) * 0.5f + 0.5f;
            foreach (int ex in new[] { 3, 7 })
            {
                p.Px(x0 + ex + 0.5f, y0 + 5.5f, front ? (k > 0.75f ? PxColor.White : _C[7]) : _C[6]);
                if (front) p.Px(x0 + ex + 0.5f, y0 + 4.5f, _C[5]);
                p.Glow(x0 + ex + 1f, y0 + 6f, 6f, _C[5], 0.45f * depth * k);
            }
            p.Glow(s.X, s.Y, 11f, _C[4], 0.18f * depth);
        }

        /// <summary>字符串栅格化骷髅：与上游 sprite(rows, pal, x0, y0) 同一张点阵。</summary>
        private void DrawSkullSprite(PxPainter p, uint k0, uint d, uint m, uint l, uint h, uint t0, int x0, int y0)
        {
            for (int r = 0; r < SKULL.Length; r++)
            {
                string row = SKULL[r];
                for (int q = 0; q < row.Length; q++)
                {
                    char ch = row[q];
                    uint c;
                    switch (ch)
                    {
                        case 'k': c = k0; break;
                        case 'd': c = d; break;
                        case 'm': c = m; break;
                        case 'l': c = l; break;
                        case 'h': c = h; break;
                        case 'e': case 'n': c = _C[0]; break;
                        case 't': c = t0; break;
                        case 'g': c = k0; break;
                        default: continue;
                    }
                    p.Dot(x0 + q, y0 + r, c, 1f);
                }
            }
        }

        /// <summary>冷焰：自底座膨胀成舔舌的火苗，只在心底白亮，向外向上经鬼影绿降温，纵向滚动（噪声循环不接缝）。</summary>
        private void Flame(PxPainter p, float t)
        {
            const float W = 10f;
            float scroll = t / D;
            p.Shade(-W - 4f, FB - FH - 4f, W + 4f, FB + 2f, (x, y, o) =>
            {
                float u = (FB - y) / FH;
                if (u < -0.04f || u >= 1f) return;
                float n1 = PxShadowLib.TileNoise(x * 0.3f, y * 0.2f + scroll * 8f, 0, 8, 3);
                float n2 = PxShadowLib.TileNoise(x * 0.6f, y * 0.45f + scroll * 16f, 0, 16, 5);
                float prof = u < 0.22f
                    ? 0.35f + 0.65f * (float)Math.Sqrt(Math.Max(0f, u) / 0.22f)
                    : (float)Math.Pow(1f - (u - 0.22f) / 0.78f, 0.85f);
                float w = W * prof * (1f + 0.3f * n1) + n2 * 2.2f * u;
                float sway = n1 * 3f * u * u;
                float dd = Math.Abs(x - sway) / Math.Max(0.6f, w);
                if (dd > 1f) return;
                float heat = (float)Math.Pow(1f - dd, 0.7f) * (float)Math.Pow(Math.Max(0f, 1f - u), 0.55f) + n2 * 0.12f;
                if ((((int)Math.Floor(x) + (int)Math.Floor(y)) & 1) == 0) o.K = 0.16f * heat;
                o.C = heat > 0.82f ? PxColor.White : heat > 0.66f ? _C[7] : heat > 0.46f ? _C[6]
                    : heat > 0.27f ? _C[5] : heat > 0.12f ? _C[4] : _C[3];
            });
            p.Glow(0, FB - FH * 0.35f, 40f, _C[5], 0.45f);
            p.Glow(0, FB - 5f, 12f, _C[7], 0.25f);
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float t = _t % D;
            p.Glow(0, -1f, 40f, _C[4], 0.2f);
            // 轨道远半环：烟与骷髅在火焰之后，由远到近
            var order = new List<KeyValuePair<int, SkullPos>>();
            for (int i = 0; i < N; i++)
            {
                var s = SkullAt(i, t);
                if (s.Z < 0f) order.Add(new KeyValuePair<int, SkullPos>(i, s));
            }
            order.Sort((a, b) => a.Value.Z.CompareTo(b.Value.Z));
            foreach (var q in order) Tail(p, q.Key, t);
            foreach (var q in order) DrawSkull(p, q.Value, t, q.Key);
        }

        public void Draw(PxPainter p)
        {
            float t = _t % D;
            // 火焰里升起的冷光尘与火星
            PxShadowLib.Cycle(t, D, 18, SEED, r => r.Range(0.8f, 1.4f), (age, L, r) =>
            {
                float x0 = r.Range(-6f, 6f), u = age / L;
                float x = x0 + (float)Math.Sin(u * 5f + r.Range(0f, 6f)) * 3f * u;
                float y = FB - 6f - u * r.Range(36f, 56f);
                p.Dot(x, y, u < 0.5f ? _C[7] : _C[6], u < 0.7f ? 1f : (1f - u) * 3.3f);
                p.Glow(x, y, 3f, _C[6], 0.3f * (1f - u));
            });
            Flame(p, t);
            // 轨道近半环，由远到近
            var order = new List<KeyValuePair<int, SkullPos>>();
            for (int i = 0; i < N; i++)
            {
                var s = SkullAt(i, t);
                if (s.Z >= 0f) order.Add(new KeyValuePair<int, SkullPos>(i, s));
            }
            order.Sort((a, b) => a.Value.Z.CompareTo(b.Value.Z));
            foreach (var q in order) Tail(p, q.Key, t);
            foreach (var q in order) DrawSkull(p, q.Value, t, q.Key);
            PxShadowLib.Halo(p, 0, CY, 0f, 46f, _C[4], 0.12f);
        }
    }
}
