using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 涅槃归位·Nirvana Rebirth（px-tech-niepan）：余烬先沿清晰轨迹向本体收拢重聚，火光自暗床渐亮回升，
    /// 心核火舌渐起、亮度爬升，最后一圈火环沿地外溢反冲。192×160、原点 (96,140)、时长 4.8s、30fps；一次性。
    /// 自研三段造型：收拢(0.0–1.4s) → 复燃(1.4–3.0s) → 火环反冲(3.0–4.8s)；不画羽翼、不画圣光垂束。
    /// egg-hatch 爆环与 burn-away 余烬仅作节奏参考。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechNiepan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-niepan", "涅槃归位·Nirvana Rebirth",
            192, 160, 96, 140, 4.8f, 30, "ground");

        private const float GatherEnd = 1.4f;
        private const float RekindleEnd = 3.0f;
        private const float BurstAt = 3.0f;
        private const float Gone = 4.8f;
        private const float Sy = 0.22f;
        private const float CY = -22f;

        private sealed class Ember
        {
            public float A, R, Y, Seed;
        }

        private readonly uint[] _hot;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly List<Ember> _embers = new List<Ember>();
        private float _t;

        public PxTechNiepan(uint[] palette = null, int seed = 5)
        {
            _hot = PxFireLib.HotFirst(PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#2A180E"), PxColor.Hex("#6E3A18"), PxColor.Hex("#B86A28"),
                PxColor.Hex("#E89A3C"), PxColor.Hex("#FFC06A"), PxColor.Hex("#FFE8B8"),
                PxColor.White
            }, 7));
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            });
            for (int i = 0; i < 56; i++)
            {
                _embers.Add(new Ember
                {
                    A = _r.Range(0f, PxMath.TAU),
                    R = _r.Range(10f, 34f),
                    Y = _r.Range(-18f, 4f),
                    Seed = _r.Int(0, 100000)
                });
            }
        }

        private float BurstQ() => PxMath.Clamp((_t - BurstAt) / (Gone - BurstAt));

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;
            var rng = _r;

            // 收拢段：余烬从外向心汇聚，轨迹可见；暗火床同步渐亮，不出现长黑屏。
            if (t < GatherEnd)
            {
                for (int i = 0; i < 2; i++)
                {
                    if (!rng.Chance(0.55f * dt * 60f)) continue;
                    float a = rng.Range(0f, PxMath.TAU);
                    float rr = rng.Range(16f, 32f);
                    float sp = rng.Range(14f, 26f);
                    _ps.Spawn(PxKind.Ember, (float)Math.Cos(a) * rr, CY + (float)Math.Sin(a) * rr * Sy,
                        -(float)Math.Cos(a) * sp, -(float)Math.Sin(a) * sp * Sy - 4f,
                        rng.Range(0.35f, 0.6f), _hot[3], 1f);
                }
            }

            // 复燃段：中心几点余烬被点起，火舌随亮度爬升
            if (t > GatherEnd && t < RekindleEnd && rng.Chance(0.7f * dt * 60f))
            {
                float a = rng.Range(0f, PxMath.TAU), rr = rng.Range(2f, 8f);
                _ps.Spawn(PxKind.Fire, (float)Math.Cos(a) * rr, CY + (float)Math.Sin(a) * rr * 0.6f,
                    rng.Range(-6f, 6f), -rng.Range(18f, 38f), rng.Range(0.25f, 0.5f), 0u, rng.Range(1f, 2f));
            }

            // 反冲段：火环甩出火星与余烬
            if (t >= BurstAt && t < Gone)
            {
                for (int i = 0; i < 3; i++)
                {
                    if (!rng.Chance(0.8f * dt * 60f)) continue;
                    float a = rng.Range(0f, PxMath.TAU), sp = rng.Range(60f, 180f);
                    _ps.Spawn(PxKind.Spark, (float)Math.Cos(a) * 6f, CY + (float)Math.Sin(a) * 6f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * Sy - rng.Range(20f, 60f),
                        rng.Range(0.25f, 0.55f));
                    if (rng.Chance(0.2f))
                        _ps.Spawn(PxKind.Ember, (float)Math.Cos(a) * 6f, CY,
                            (float)Math.Cos(a) * sp * 0.6f, -rng.Range(30f, 70f),
                            rng.Range(0.6f, 1.2f), _hot[4], 1f);
                }
            }

            _ps.Update(dt);
        }

        private void DrawEmbers(PxPainter p)
        {
            float t = _t;
            foreach (var e in _embers)
            {
                float rr, y, k;
                if (t < GatherEnd)
                {
                    float u = PxMath.OutCubic(t / GatherEnd);
                    rr = e.R * (1f - u) + 3f * u;
                    y = e.Y * (1f - u);
                    k = 0.30f + 0.55f * u;
                    // 收拢轨迹：从前一段位置拖一条暗尾到当前余烬
                    float uP = PxMath.Clamp(u - 0.10f);
                    float rrP = e.R * (1f - uP) + 3f * uP;
                    float yP = e.Y * (1f - uP);
                    float xP = (float)Math.Cos(e.A) * rrP;
                    float yPrev = CY + yP + (float)Math.Sin(e.A) * rrP * Sy;
                    float x = (float)Math.Cos(e.A) * rr;
                    float yy = CY + y + (float)Math.Sin(e.A) * rr * Sy;
                    p.Line(xP, yPrev, x, yy, _hot[3], 0.35f * k);
                }
                else if (t < RekindleEnd)
                {
                    float u = (t - GatherEnd) / (RekindleEnd - GatherEnd);
                    rr = 3f + 2f * (float)Math.Sin(e.Seed);
                    y = e.Y * 0.3f;
                    k = 0.6f + 0.4f * u;
                }
                else
                {
                    float q = BurstQ();
                    rr = 3f + (e.R - 3f) * PxMath.OutCubic(q);
                    y = e.Y * (1f - q);
                    k = 1f - q;
                }
                if (k <= 0.02f) continue;
                float x2 = (float)Math.Cos(e.A) * rr;
                float yy2 = CY + y + (float)Math.Sin(e.A) * rr * Sy;
                uint c = k > 0.75f ? _hot[5] : k > 0.5f ? _hot[4] : k > 0.3f ? _hot[3] : _hot[1];
                p.Dot(x2, yy2, c, k);
                if (k > 0.6f) p.Glow(x2, yy2, 4f, _hot[3], 0.3f * k);
            }
        }

        /// <summary>暗火床：从第一帧起就有可见微光，收拢段由暗渐亮，衔接复燃段心核。</summary>
        private void DrawSmolder(PxPainter p)
        {
            if (_t >= RekindleEnd) return;
            float bed;
            if (_t < GatherEnd)
            {
                float g = PxMath.Clamp(_t / GatherEnd);
                bed = 0.08f + 0.22f * g;
            }
            else
            {
                float u = (_t - GatherEnd) / (RekindleEnd - GatherEnd);
                bed = 0.30f + 0.30f * u;
            }
            p.Glow(0f, CY, 12f + 8f * PxMath.Clamp(_t / GatherEnd), _hot[2], bed);
        }

        private void DrawCore(PxPainter p)
        {
            if (_t <= GatherEnd || _t >= RekindleEnd) return;
            float u = (_t - GatherEnd) / (RekindleEnd - GatherEnd);
            float fade = 1f - PxMath.Smooth(RekindleEnd - 0.3f, RekindleEnd, _t);
            var nz = PxFireLib.NoiseAt(_t);
            for (int i = 0; i < 7; i++)
            {
                float a = -PxMath.TAU / 2f + (i - 3) * 0.30f;
                float x = (float)Math.Cos(a) * 7f;
                float h = (7f + 8f * PxMath.Noise(_t, 100 + i)) * u * fade;
                PxFireLib.FlameTongue(p, x, 0f, h, 2.0f, (float)Math.Cos(a) * 3f,
                    nz, 100 + i, _hot, PxFireLib.Layers);
            }
            p.Glow(0f, CY, 24f * u * fade, _hot[3], 0.35f * u * fade);
            p.Glow(0f, CY, 8f, PxColor.White, 0.3f * u * fade);
        }

        private void DrawRing(PxPainter p)
        {
            if (_t < BurstAt) return;
            float q = BurstQ();
            float r = 10f + 66f * PxMath.OutCubic(q);
            float k = 1f - q;
            var ramp = new[] { _hot[5], _hot[4], _hot[2], _hot[1] };
            PxSim.Band(p, 0f, 0f, r, Sy, Math.Max(1.5f, 5f * (1f - q)), k, ramp, null, q < 0.2f);
        }

        public void DrawBack(PxPainter p)
        {
            DrawSmolder(p);
            DrawRing(p);
            DrawEmbers(p);
            PxFireLib.SimDraw(p, _ps, _hot, "back");
        }

        public void Draw(PxPainter p)
        {
            DrawCore(p);
            DrawEmbers(p);
            PxFireLib.SimDraw(p, _ps, _hot, "front");
        }
    }
}
