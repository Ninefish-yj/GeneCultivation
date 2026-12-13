using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 鱼群（上游 critters/fish-school）：两排鱼在水流里停住，身体随摆尾弯成波浪，
    /// 有一条不时前冲再漂回；鱼嘴冒出气泡，光斑在水面波纹下晃动。
    /// 136×80、原点 (68,40)、时长 4.8s 循环、深色背景。
    /// 气泡与光斑改编自 Sprite Fusion 开源气泡（https://www.spritefusion.com/pixel-art-vfx/bubbles），
    /// MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFishSchool : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("fish-school", "鱼群", 136, 80, 68, 40, 4.8f, 30, "dark");

        private const float D = 4.8f;

        // [bx, by, size, back row?, phase]
        private static readonly float[][] School =
        {
            new[] { -34f, -16f, 0.72f, 1f, 0.1f }, new[] { 2f, -20f, 0.68f, 1f, 0.55f },
            new[] { 30f, -10f, 0.7f, 1f, 0.3f }, new[] { -22f, 4f, 1f, 0f, 0.8f },
            new[] { 12f, -4f, 1f, 0f, 0.2f }, new[] { -40f, -2f, 0.95f, 0f, 0.45f },
            new[] { 26f, 14f, 0.96f, 0f, 0.65f }
        };

        private readonly uint[] _c;
        private readonly uint[] _sp;
        private readonly int _seed;
        private readonly PxCritterLib.CritterGrid _g = new PxCritterLib.CritterGrid(-28f, -12f, 34, 24);
        private float _t;

        public PxFishSchool(uint[] palette = null, uint[] stripe = null, int seed = 1)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#0a1a2a"), PxColor.Hex("#123552"), PxColor.Hex("#1d5a7e"), PxColor.Hex("#2f8aa8"),
                PxColor.Hex("#62bccc"), PxColor.Hex("#bfe8e6"), PxColor.Hex("#f4fff8")
            }, 7);
            _sp = PxColor.Fit(stripe ?? new[]
            {
                PxColor.Hex("#5a1e14"), PxColor.Hex("#d8582a"), PxColor.Hex("#ffa04a")
            }, 3);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        private struct PlacePos { public float X, Y, Dart; }

        private PlacePos Place(float[] f, int i, float tt)
        {
            float bx = f[0], by = f[1], ph = f[4];
            float a = (tt / D) * PxMath.TAU;
            float dt = PxMath.Wrap(tt - (i * 0.71f * D) % D, D);
            float dart = i == 4
                ? (dt < 0.25f ? PxMath.OutCubic(dt / 0.25f) : dt < 1.6f ? 1f - PxCritterLib.EaseInOutSine((dt - 0.25f) / 1.35f) : 0f)
                : 0f;
            return new PlacePos
            {
                X = bx + 3f * (float)Math.Sin(a + ph * PxMath.TAU) + 8f * dart,
                Y = by + 1.8f * (float)Math.Sin(2f * a + ph * 5f),
                Dart = i == 4 && dt < 0.6f ? 1f - dt / 0.6f : 0f
            };
        }

        private void Fish(PxCritterLib.CritterGrid g, float s, float tt, float ph, float dart)
        {
            g.Clear();
            float L = 15f * s, H = 8f * s;
            int beats = 12 + (dart > 0f ? 6 : 0);
            float w = (tt / D) * PxMath.TAU * beats + ph * PxMath.TAU;
            float amp = (1.3f + 1.2f * dart) * s;
            float Bend(float u) => amp * (float)Math.Pow(u, 1.8) * (float)Math.Sin(w - 4f * u);
            float Prof(float u) => u < 0.3f ? (float)Math.Sqrt(u / 0.3f) : 1f - (float)Math.Pow((u - 0.3f) / 0.7f, 1.5) * 0.72f;
            float Hh(float u) => (H / 2f) * Prof(u);

            // 身体：暗背、浅侧、银腹，侧线一道，背上涟漪受光
            g.Shade(-L, -H, 0f, H, (x, y, o) =>
            {
                float u = -x / L, dy = y - Bend(u), h = Hh(u);
                if (u < 0f || u > 1f || Math.Abs(dy) > h) return 0u;
                float v = dy / h;
                if (v > -0.12f && v < 0.12f && u > 0.22f && u < 0.92f)
                    return u < 0.3f ? _sp[1] : _sp[v < 0f ? 2 : 1];
                if (v < -0.6f) return u < 0.5f && v < -0.8f ? _c[3] : _c[2];
                if (v < -0.12f) return _c[3];
                if (v < 0.5f) return _c[4];
                return v > 0.86f ? _c[4] : _c[5];
            });

            // 尾鳍：波浪末端甩动的叉尾，上叶受光
            float tb = Bend(1f), ta = (float)Math.Atan(amp * 1.8f * 0.9f * (float)Math.Cos(w - 4f)) * 0.8f;
            float TL = 6f * s, hb = Hh(1f);
            float[] Rot(float dx, float dy) => new[]
            {
                -(L + dx * (float)Math.Cos(ta) - dy * (float)Math.Sin(ta)),
                tb + dx * (float)Math.Sin(ta) + dy * (float)Math.Cos(ta)
            };
            g.Poly(new[]
            {
                Rot(-0.5f, -hb), Rot(TL, -hb - 3.4f * s), Rot(TL * 0.62f, 0f), Rot(TL, hb + 3.4f * s), Rot(-0.5f, hb)
            }, (x, y) => y < tb - 1f ? _c[4] : _c[3], 0.88f);

            // 背鳍：后掠带肋；胸鳍划水；鳃；眼
            const float d0 = 0.34f, d1 = 0.66f;
            g.Poly(new[]
            {
                new[] { -d0 * L, Bend(d0) - Hh(d0) + 0.5f },
                new[] { -(d0 + 0.08f) * L, Bend(d0) - Hh(d0) - 3.6f * s },
                new[] { -d1 * L, Bend(d1) - Hh(d1) + 0.5f }
            }, (x, y) => (int)Math.Round(x) % 2 != 0 ? _c[3] : _c[4], 0.85f);
            float pf = (float)Math.Sin(w * 0.5f) * 1.2f;
            g.Set(-0.34f * L, Bend(0.34f) + 1.5f * s + pf * 0.3f, _c[4], 0.85f);
            g.Set(-0.34f * L - 1f, Bend(0.34f) + 2f * s + pf * 0.6f, _c[4], 0.85f);
            for (int y = -2; y <= 1; y++) g.Set(-0.26f * L, Bend(0.26f) + y * s, _c[2]);
            float ex = -0.13f * L - 1f, ey = Bend(0.13f) - 0.25f * H;
            g.Set(ex, ey, _c[0]); g.Set(ex + 1, ey, _c[0]);
            g.Set(ex, ey + 1, _c[1]); g.Set(ex + 1, ey + 1, _c[0]);
            g.Set(ex + 1, ey, _c[6]);
            g.Outline((x, y, nx, ny) => _c[0]);
        }

        /// <summary>水面漏下的一道道光斑：正弦干涉成亮纹，按距离衰减。</summary>
        private void Caustics(PxPainter p, float tt)
        {
            float a = (tt / D) * PxMath.TAU;
            for (int y = -38; y < 38; y++)
                for (int x = -66; x < 66; x++)
                {
                    float fall = PxMath.Clamp(1f - ((x / 64f) * (x / 64f) + (y / 40f) * (y / 40f)))
                        * (0.6f + 0.4f * PxMath.Clamp(-y / 40f + 0.6f));
                    if (fall <= 0f) continue;
                    float u = x * 0.16f + 1.9f * (float)Math.Sin(y * 0.12f + a);
                    float v = y * 0.19f + 1.9f * (float)Math.Sin(x * 0.1f - a);
                    float n1 = (float)Math.Sin(u) + (float)Math.Sin(v);
                    float sh = 0.75f + 0.25f * (float)Math.Sin(x * 0.05f - y * 0.04f + 2f * a);
                    float f = Math.Max(0f, 1f - Math.Abs(n1) * 5f) * fall * sh;
                    if (f > 0.55f) p.Light(x, y, _c[4], 0.3f);
                    else if (f > 0.25f) p.Light(x, y, _c[3], 0.14f);
                }
        }

        public void Draw(PxPainter p)
        {
            float t = PxCritterLib.Shift(_t, D, _seed);

            // 斜射入水的光柱
            foreach (var shaft in new[] { new[] { -30f, 10f, 0f }, new[] { 14f, 7f, 2.1f }, new[] { 44f, 12f, 4f } })
            {
                float sw = (float)Math.Sin((t / D) * PxMath.TAU + shaft[2]) * 4f;
                p.GlowLine(shaft[0] + sw - 12f, -40f, shaft[0] + sw + 8f, 40f, shaft[1], _c[4], 0.05f);
            }

            // 后排先画、压暗进水里，再画前排
            foreach (bool back in new[] { true, false })
            {
                for (int i = 0; i < School.Length; i++)
                {
                    float[] f = School[i];
                    if (f[3] != (back ? 1f : 0f)) continue;
                    var P = Place(f, i, t);
                    Fish(_g, f[2], t, f[4], P.Dart);
                    if (back) _g.Recolor((x, y, c, a, tag) => PxColor.Mix(c, _c[1], 0.42f));
                    _g.Draw(p, 1f, P.X, P.Y);
                }
            }

            // 鱼嘴不时冒出气泡，摇摇晃晃上浮
            PxPickupLib.Cycle(t, D, 9, _seed * 13 + 1, r => r.Range(1.6f, 2.6f), (age, L, r, i) =>
            {
                float[] f = School[i % School.Length];
                var P = Place(f, i % School.Length, PxMath.Wrap(t - age, D));
                float rad = r.Range(0.6f, 1.6f) * f[2];
                float ph = r.Next() * PxMath.TAU;
                float x = P.X + 1f + (float)Math.Sin(age * (4f + 2f / rad) + ph) * (0.5f + rad * 0.7f);
                float y = P.Y - 1f - (16f + 12f * rad) * age;
                if (y < -38f) return;
                PxCritterLib.Bubble(p, x, y, rad, new[] { _c[6], _c[5], _c[4], _c[3] },
                    Math.Min(1f, Math.Min(age * 4f, Math.Min((L - age) * 3f, (y + 38f) / 4f))));
            });

            Caustics(p, t);
            p.Glow(0f, -8f, 74f, _c[2], 0.2f);
            p.Glow(-6f, -18f, 40f, _c[3], 0.1f);
        }

        public void DrawBack(PxPainter p) { }
    }
}
