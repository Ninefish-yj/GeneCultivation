using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 复燃·Rekindle（px-tech-furan）：自研单条火烙印造型。
    /// 三段时序——烙记：一道火线落下压成一枚小火烙印（记心 + 短舌火舌 + 一圈烬边）；
    /// 白焰一爆：记心白热爆开一瞬，甩一圈小焰环随即收住；
    /// 留记明灭：爆后火记留在原地按两拍节奏明暗搏动等待下次命中，收尾只飘少量下坠烬屑，
    /// 符记本体不碎、不散。不搬咒星/法阵几何。burning 的火舌与烬屑节奏仅作参考。
    /// 168×128、原点 (84,112)、时长 4.2s、30fps；地面底。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechFuran : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-furan", "复燃·Rekindle",
            168, 128, 84, 112, 4.2f, 30, "ground");

        private const float Duration = 4.2f;
        private const float StampEnd = 0.9f;
        private const float FlareEnd = 1.5f;
        private const float HoldDur = 1.4f;
        private const float CY = -30f;
        private const float Rm = 9.5f;
        private const float Rc = 4.6f;

        // [拍点, 强度]：lub 重拍 + dub 轻拍，留记段内 1.4s 一轮。
        private static readonly float[][] BEATS =
        {
            new[] { 0.0f, 1f }, new[] { 0.45f, 0.55f }
        };

        private sealed class EdgeDot { public float A, R, Seed, T; }

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly List<EdgeDot> _edge = new List<EdgeDot>();
        private readonly PxParticles _ps;
        private readonly PxParticles _embers;
        private float _t;
        private bool _flared;

        public PxTechFuran(uint[] palette = null, int seed = 7)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#3A1008"), PxColor.Hex("#8F2B10"), PxColor.Hex("#C83E12"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#FFB05A"), PxColor.Hex("#FFE8C0"),
                PxColor.Hex("#FFF3A6"), PxColor.White
            }, 8);
            _r = new PxMath.Rng(seed);
            int n = 22;
            for (int i = 0; i < n; i++)
            {
                _edge.Add(new EdgeDot
                {
                    A = (i / (float)n) * PxMath.TAU,
                    R = Rm + _r.Range(-1.6f, 1.6f),
                    Seed = _r.Int(0, 100000),
                    T = 0.15f + (i / (float)n) * 0.55f
                });
            }
            _ps = new PxParticles(seed, x => 0f, new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            });
            _embers = new PxParticles(seed + 1, x => 0f, new[]
            {
                _c[4], _c[3], _c[2], _c[1]
            });
        }

        private static float Env(float a)
        {
            return a < 0.03f ? a / 0.03f : (float)Math.Exp(-(a - 0.03f) / 0.12f);
        }

        private float PulseAt(float t)
        {
            if (t < FlareEnd) return 0f;
            float h = t - FlareEnd;
            float m = 0f;
            foreach (var b in BEATS)
                m = Math.Max(m, b[1] * Env(PxMath.Wrap(h - b[0], HoldDur)));
            return m;
        }

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;
            var rng = _r;

            // 烙记段：火线落下，沿线溅出火星
            if (t < 0.4f)
            {
                float u = PxMath.Smooth(0f, 0.35f, t);
                float y = CY - 24f + 24f * u;
                if (rng.Chance(dt * 60f))
                    _ps.Spawn(PxKind.Spark, rng.Range(-3f, 3f), y,
                        rng.Range(-14f, 14f), rng.Range(20f, 50f), rng.Range(0.12f, 0.3f));
            }

            // 白焰一爆：记心爆开一瞬，径向甩出一簇火星
            if (t >= StampEnd && !_flared)
            {
                _flared = true;
                for (int i = 0; i < 14; i++)
                {
                    float a = rng.Range(0f, PxMath.TAU), sp = rng.Range(40f, 110f);
                    _ps.Spawn(PxKind.Spark, (float)Math.Cos(a) * 4f, CY + (float)Math.Sin(a) * 4f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 20f, rng.Range(0.2f, 0.45f));
                }
            }

            // 留记段：只飘少量下坠烬屑，符记本体不碎
            if (t > FlareEnd && rng.Chance(dt * 9f))
            {
                float a = rng.Range(0f, PxMath.TAU);
                _embers.Spawn(PxKind.Ember, (float)Math.Cos(a) * Rm, CY + (float)Math.Sin(a) * Rm,
                    rng.Range(-8f, 8f), rng.Range(10f, 24f), rng.Range(0.8f, 1.4f),
                    _c[3], 1f);
            }

            _ps.Update(dt);
            _embers.Update(dt);
        }

        private void DrawEdge(PxPainter p, float pulse)
        {
            foreach (var e in _edge)
            {
                if (_t < e.T) continue;
                float age = _t - e.T;
                float k = 0.55f + 0.45f * Math.Min(1f, age / 0.3f) * (0.7f + 0.3f * pulse);
                float x = (float)Math.Cos(e.A) * e.R;
                float y = CY + (float)Math.Sin(e.A) * e.R * 0.85f;
                uint c = pulse > 0.6f ? _c[4] : age < 0.12f ? _c[7] : _c[2];
                p.Dot(x, y, c, k);
                if (k > 0.5f) p.Glow(x, y, 3f, _c[3], 0.22f * k);
            }
        }

        private void DrawCore(PxPainter p, float pulse)
        {
            float R = Rc * (1f + 0.14f * pulse);
            p.Shade(-R - 2f, CY - R - 2f, R + 2f, CY + R + 2f, (x, y, o) =>
            {
                float d = (float)Math.Sqrt(x * x + y * y) / R;
                if (d > 1f) return;
                float heat = d * d * 0.55f + pulse * 0.55f;
                int ci = heat > 0.85f ? 7 : heat > 0.68f ? 6 : heat > 0.5f ? 5
                    : heat > 0.34f ? 4 : heat > 0.2f ? 3 : heat > 0.1f ? 2 : 1;
                o.C = _c[ci];
                o.A = Math.Min(1f, 0.55f + 0.45f * d);
            });
            p.Circle(0f, CY, 1.5f + pulse * 1.2f, _c[7]);
        }

        private void DrawTongues(PxPainter p, float pulse)
        {
            var nz = PxFireLib.NoiseAt(_t);
            float baseH = 4.5f + 2.5f * pulse;
            float[] dx = { -3.2f, 0f, 3.2f };
            for (int i = 0; i < dx.Length; i++)
            {
                float h = baseH * (0.85f + 0.3f * PxMath.Noise(_t, 30 + i));
                PxFireLib.FlameTongue(p, dx[i], CY - 1f, h, 1.3f, dx[i] * 0.15f,
                    nz, 40 + i, _c, PxFireLib.Layers);
            }
        }

        private void DrawFlareRing(PxPainter p)
        {
            if (_t < StampEnd || _t > FlareEnd + 0.35f) return;
            float q = PxMath.Clamp((_t - StampEnd) / 0.45f);
            float r = 6f + 13f * PxMath.OutCubic(q);
            float k = 1f - q;
            int count = (int)Math.Ceiling(r * 6f);
            for (int i = 0; i < count; i++)
            {
                float a = (i / (float)count) * PxMath.TAU;
                p.Dot((float)Math.Cos(a) * r, CY + (float)Math.Sin(a) * r * 0.85f,
                    q < 0.35f ? _c[7] : _c[4], 0.85f * k);
            }
            p.Glow(0f, CY, r, _c[3], 0.25f * k);
        }

        private void DrawPen(PxPainter p)
        {
            if (_t >= 0.4f) return;
            float u = PxMath.Smooth(0f, 0.35f, _t);
            float y = CY - 24f + 24f * u;
            p.Line(0f, CY - 24f, 0f, y, _c[5]);
            p.Glow(0f, y, 6f, _c[6], 0.6f);
            p.Px(0f, y, _c[7]);
        }

        public void DrawBack(PxPainter p)
        {
            float pulse = PulseAt(_t);
            float glowK = 0.18f + 0.25f * pulse + (_flared ? 0.2f : 0f);
            p.Glow(0f, CY, 26f, _c[3], glowK);
            _embers.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float pulse = PulseAt(_t);
            DrawPen(p);
            DrawEdge(p, pulse);
            DrawCore(p, pulse);
            DrawTongues(p, pulse);
            DrawFlareRing(p);
            _ps.Draw(p, "front");
            _embers.Draw(p, "front");
            p.Glow(0f, CY, 9f, PxColor.White, 0.2f + 0.35f * pulse);
        }
    }
}
