using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 漫画砰（上游 src/fx/explosions/cartoon-pow.js 的移植）：漫画式一击——双色锯齿爆星带着抖动弹进来、
    /// 边缘不断沸腾，POW! 逐字砸下，动势线飞出，然后整体收掉。184×144、原点 (92, 72)、时长 1.05s。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCartoonPow : IPxEffect
    {
        public const int FrameW = 184;
        public const int FrameH = 144;
        public const int FrameOx = 92;
        public const int FrameOy = 72;
        public const float Duration = 1.05f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("cartoon-pow", "漫画砰",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private static readonly uint[] C =
        {
            PxColor.Hex("#1a0e14"), PxColor.Hex("#6e1a12"), PxColor.Hex("#c8361a"), PxColor.Hex("#f47a24"),
            PxColor.Hex("#ffc23c"), PxColor.Hex("#fff07a"), PxColor.Hex("#ffffff")
        };

        private const int N = 14;
        private const float In = 0.05f, Go = 0.66f, End = 0.8f;
        private const string Word = "POW!";

        private struct Spike { public float R, J; }
        private struct ActionLine { public float A, R, L, T0; }

        private readonly uint _ink = C[0];
        private readonly PxMath.Rng _r = new PxMath.Rng(5);
        private readonly PxParticles _ps;
        private readonly Spike[] _spikes = new Spike[N * 2];
        private readonly ActionLine[] _lines = new ActionLine[16];
        private bool _burst, _popped;
        private float _t;

        public PxCartoonPow()
        {
            _ps = new PxParticles(5, null, new[] { C[6], C[5], C[4], C[3] });
            for (int i = 0; i < N * 2; i++)
                _spikes[i] = new Spike { R = i % 2 != 0 ? _r.Range(0.5f, 0.6f) : _r.Range(0.85f, 1.05f), J = _r.Next() * 100f };
            for (int i = 0; i < 16; i++)
                _lines[i] = new ActionLine
                {
                    A = ((i + _r.Range(0.2f, 0.8f)) / 16f) * PxMath.TAU,
                    R = _r.Range(0.92f, 1.08f), L = _r.Range(10f, 17f), T0 = _r.Range(0f, 0.06f)
                };
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_burst && _t >= In)
            {
                _burst = true;
                for (int i = 0; i < 22; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(180f, 360f);
                    _ps.Spawn(PxKind.Spark, (float)Math.Cos(a) * 14f, (float)Math.Sin(a) * 10f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.12f, 0.3f));
                }
            }
            if (!_popped && _t >= Go)
            {
                _popped = true;
                for (int i = 0; i < 14; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(60f, 150f);
                    _ps.Spawn(PxKind.Star, (float)Math.Cos(a) * 26f, (float)Math.Sin(a) * 18f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.25f, 0.42f),
                        _r.Pick(new[] { C[6], C[5], C[4] }), _r.Range(1.2f, 2.4f));
                }
            }
            _ps.Update(dt);
            PxExplosionLib.Cull(_ps, -FrameOx + 3f, -FrameOy + 3f, FrameW - FrameOx - 3f, FrameH - FrameOy - 3f);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t, k = PxMath.Clamp(t / In);
            float s = t < In ? 0.25f + 0.95f * PxMath.OutCubic(k)
                : t < Go ? 1f + 0.18f * (float)Math.Exp(-(t - In) * 18f) * (float)Math.Cos((t - In) * 40f)
                : 1f - PxMath.InBack(PxMath.Clamp((t - Go) / (End - Go)), 2f);
            float shake = t < 0.3f ? (1f - t / 0.3f) * 2.2f : 0f;
            float sx = (float)Math.Round(Math.Sin(t * 97f) * shake), sy = (float)Math.Round(Math.Cos(t * 83f) * shake);

            if (s > 0.02f)
            {
                int boil = (int)Math.Floor(t * 12f);
                float outer = 50f * s, rot = -0.1f + (t > Go ? (t - Go) * 3f : 0f);
                const int M = N * 2;
                var rad = new float[M];
                for (int i = 0; i < M; i++) rad[i] = _spikes[i].R * (1f + (PxMath.Rand(i, boil, 7) - 0.5f) * 0.08f);
                p.Shade(sx - outer - 4f, sy - outer - 4f, sx + outer + 4f, sy + outer + 4f, (x, y, o) =>
                {
                    float dx = x - sx, dy = (y - sy) / 0.82f;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy);
                    float u = (((float)(Math.Atan2(dy, dx) - rot) / PxMath.TAU) % 1f + 1f) % 1f * M;
                    int i0 = (int)Math.Floor(u) % M;
                    float f = u - (float)Math.Floor(u);
                    float r = rad[i0] + (rad[(i0 + 1) % M] - rad[i0]) * f, e = d / r;
                    if (e > outer + 2.5f) return;
                    if (e > outer) { o.C = _ink; return; }
                    if (e > outer * 0.66f + 2f)
                    {
                        o.C = dx * 0.6f + dy * 0.8f > outer * 0.25f && ((int)Math.Floor(x) + (int)Math.Floor(y) * 2) % 4 == 0 && (int)Math.Floor(y) % 2 == 0
                            ? C[4] : C[5];
                        return;
                    }
                    if (e > outer * 0.66f) { o.C = _ink; return; }
                    o.C = e > outer * 0.44f ? C[3] : C[4];
                });
                p.Glow(sx, sy, outer * 1.3f, C[5], 0.3f * Math.Min(1f, s));
            }

            foreach (var q in _lines)
            {
                float u = (t - In - q.T0) / 0.32f;
                if (u <= 0f || u >= 1f) continue;
                float r0 = (46f + 22f * PxMath.OutCubic(u)) * q.R, L = q.L * 0.7f * (1f - u);
                float ca = (float)Math.Cos(q.A), sa = (float)Math.Sin(q.A) * 0.82f;
                p.Line(ca * r0, sa * r0, ca * (r0 + L), sa * (r0 + L), v => v < 0.5f ? PxColor.White : C[5]);
            }
            float ru = (t - In) / 0.24f;
            if (ru > 0f && ru < 1f)
                PxExplosionLib.Ring(p, 0f, 0f, 30f + 34f * PxMath.OutCubic(ru), Math.Max(1f, 2.5f * (1f - ru)),
                    ru < 0.4f ? PxColor.White : C[5], 1.1f - ru);

            const int scale = 3;
            float width = Word.Length * (5f * scale + scale) - scale;
            float x = -width / 2f;
            for (int i = 0; i < Word.Length; i++)
            {
                char ch = Word[i];
                float u = (t - In - 0.04f - i * 0.05f) / 0.12f;
                float away = PxMath.Clamp((t - Go) / (End - Go - 0.04f));
                if (u > 0f && away < 1f)
                {
                    float drop = (1f - PxMath.OutBack(PxMath.Clamp(u), 2.4f)) * -14f;
                    float y = (float)Math.Round(-11f + drop - i * 1.5f + sy + away * 6f);
                    float lx = (float)Math.Round(x + sx), a = 1f - away;
                    for (int d = 4; d >= 1; d--)
                        PxFont.Draw(p, ch, lx + d, y + d, d >= 3 ? _ink : C[1], scale, a, null, d == 4 ? _ink : (uint?)null);
                    foreach (var off in new[] { new[] { -2f, 0f }, new[] { 2f, 0f }, new[] { 0f, -2f }, new[] { 0f, 2f },
                                 new[] { -1f, -1f }, new[] { 1f, -1f }, new[] { -1f, 1f }, new[] { 1f, 1f } })
                        PxFont.Draw(p, ch, lx + off[0], y + off[1], _ink, scale, a);
                    PxFont.Draw(p, ch, lx, y, C[6], scale, a, (gx, gy) => gy < 4 ? C[6] : gy < 6 ? C[5] : C[4]);
                }
                x += 5f * scale + scale;
            }

            _ps.Draw(p);
            if (t > In && t < In + 0.12f)
                PxSim.Sparkle(p, sx + 34f, sy - 22f, 6f * (1f - (t - In) / 0.12f), C[6], C[5], 0.6f);
        }
    }
}
