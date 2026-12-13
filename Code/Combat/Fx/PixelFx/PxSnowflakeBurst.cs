using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雪花爆裂（上游 src/fx/ice/snowflake-burst.js 的移植）：一口冷爆——霜聚起白闪成环，
    /// 六臂雪花旋出、缓转、闪烁，飘落落地化掉。140×120、原点 (70, 106)、时长 3.2s 一次性。
    /// 聚爆配方改编自 Sprite Fusion 开源闪光（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSnowflakeBurst : IPxEffect
    {
        public const int FrameW = 140;
        public const int FrameH = 120;
        public const int FrameOx = 70;
        public const int FrameOy = 106;
        public const float Duration = 3.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("snowflake-burst", "雪花爆裂",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float Pop = 0.16f;
        private const float Cy = -48f;
        private static readonly int[] Sizes = { 2, 0, 1, 0, 2, 0, 1, 0, 1 };

        private sealed class Flake
        {
            public float X, Y, VX, VY, R, Rot, W0, W1, Life, Age, Ph, Tw, Tw0;
            public PxIceLib.FlakeDesign D;
            public bool Rest, Popped;
        }

        private readonly uint[] _C;
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Flake> _flakes = new List<Flake>();
        private readonly PxMath.Rng _r;
        private readonly int _count;
        private float _t;
        private bool _popped;

        public PxSnowflakeBurst() : this(null, 9, 8) { }

        public PxSnowflakeBurst(uint[] palette, int count, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#151a3d"), PxColor.Hex("#212f6b"), PxColor.Hex("#2c58aa"), PxColor.Hex("#3a8bd8"),
                PxColor.Hex("#62c8f4"), PxColor.Hex("#a6ecff"), PxColor.Hex("#dcfbff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _count = count;
            var R = new PxMath.Rng(seed);
            _r = R;
            _ps = new PxParticles(seed, null, new[] { _C[7], _C[6], _C[5], _C[4] }, _C[5]);
            for (int i = 0; i < count; i++)
            {
                int z = Sizes[i % Sizes.Length];
                float r = z == 2 ? R.Range(9.5f, 11.5f) : z == 1 ? R.Range(6f, 7.5f) : R.Range(3f, 4.5f);
                float a = (i / (float)count) * PxMath.TAU + R.Range(-0.3f, 0.3f) + 0.4f;
                float sp = R.Range(80f, 120f) * (1.4f - r / 14f);
                _flakes.Add(new Flake
                {
                    X = 0f, Y = Cy,
                    VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp * 0.85f - 20f,
                    R = r, Rot = R.Range(0f, PxMath.TAU),
                    W0 = R.Sign() * R.Range(7f, 12f), W1 = R.Sign() * R.Range(0.4f, 1f),
                    D = PxIceLib.FlakeDesignOf(R),
                    Life = R.Range(2.1f, 2.8f), Age = 0f,
                    Ph = R.Range(0f, PxMath.TAU), Tw = R.Range(0.5f, 0.85f), Tw0 = R.Range(0.15f, 0.6f),
                    Rest = false, Popped = false
                });
            }
        }

        private static float Sz(Flake f)
        {
            return f.R * Math.Min(1f, PxMath.OutBack(PxMath.Clamp(f.Age / 0.18f), 2f))
                * Math.Min(1f, (f.Life - f.Age) / 0.35f);
        }

        public void Update(float dt)
        {
            _t += dt;
            var R = _r;
            if (_t < Pop - 0.03f && R.Chance(0.8f))
            {
                float a = R.Range(0f, PxMath.TAU), Dd = R.Range(22f, 44f), T = R.Range(0.12f, 0.16f);
                float v = (Dd * 3f) / ((float)Math.Exp(3f * T) - 1f);
                _ps.Spawn(PxKind.Streak, (float)Math.Cos(a) * Dd, Cy + (float)Math.Sin(a) * Dd,
                    -(float)Math.Cos(a) * v, -(float)Math.Sin(a) * v, T, R.Chance(0.5f) ? _C[6] : _C[5]);
            }
            if (!_popped && _t >= Pop)
            {
                _popped = true;
                _lights.Add(0f, Cy, 44f, PxColor.White, 0.8f, 0.1f);
                _lights.Add(0f, Cy, 72f, _C[4], 0.5f, 0.6f);
                for (int i = 0; i < 22; i++)
                {
                    float a = R.Range(0f, PxMath.TAU), sp = R.Range(80f, 150f);
                    _ps.Spawn(PxKind.Mote, 0f, Cy, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        R.Range(0.25f, 0.5f), R.Chance(0.5f) ? _C[6] : _C[5], R.Range(0.6f, 1f));
                }
                for (int i = 0; i < 18; i++)
                {
                    float a = R.Range(-(float)Math.PI, 0.2f), sp = R.Range(30f, 110f);
                    _ps.Spawn(PxKind.Flake, 0f, Cy, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        R.Range(1f, 1.6f), R.Chance(0.6f) ? PxColor.White : _C[6], R.Range(0.5f, 1.5f));
                }
                for (int i = 0; i < 12; i++)
                {
                    float a = R.Range(0f, PxMath.TAU), d = R.Range(10f, 44f);
                    _ps.Spawn(PxKind.Star, (float)Math.Cos(a) * d, Cy + (float)Math.Sin(a) * d * 0.85f,
                        0f, R.Range(2f, 6f), R.Range(0.3f, 0.6f), R.Chance(0.5f) ? PxColor.White : _C[6],
                        R.Range(0.8f, 2.2f), R.Range(0.08f, 1.6f));
                }
            }
            if (_popped)
            {
                foreach (var f in _flakes)
                {
                    f.Age += dt;
                    if (f.Age >= f.Life) continue;
                    if (!f.Rest)
                    {
                        f.VX -= f.VX * 2.8f * dt;
                        f.VY -= f.VY * 2.8f * dt - 26f * dt;
                        f.X += f.VX * dt + (float)Math.Sin(_t * 1.8f + f.Ph) * 5f * dt;
                        f.Y += f.VY * dt;
                        f.Rot += (f.W1 + (f.W0 - f.W1) * (float)Math.Exp(-f.Age * 2.5f)) * dt;
                        if (f.Y > -Sz(f) * 0.3f)
                        {
                            f.Rest = true;
                            f.Y = -1f;
                            f.Life = Math.Min(f.Life, f.Age + 0.6f);
                        }
                    }
                    if (!f.Popped && f.Life - f.Age < 0.1f)
                    {
                        f.Popped = true;
                        for (int i = 0; i < 2; i++)
                            _ps.Spawn(PxKind.Star, f.X + R.Range(-2f, 2f), f.Y + R.Range(-2f, 2f),
                                R.Range(-6f, 6f), -R.Range(2f, 8f), R.Range(0.2f, 0.4f),
                                R.Chance(0.5f) ? PxColor.White : _C[6], R.Range(0.8f, 1.6f));
                    }
                }
            }
            _ps.Update(dt);
            _lights.Update(dt);
            PxIceLib.EndBy(_t, D, _ps, null, null);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            var C = _C;
            // 聚起：心内一枚小雪花越转越快越亮
            if (_t < Pop)
            {
                float k = _t / Pop;
                PxIceLib.Snowflake(p, 0f, Cy, 1f + 3.2f * k * k, _t * 20f, _flakes[0].D, C,
                    new PxIceLib.SnowOpts { Hot = k });
                p.Glow(0f, Cy, 8f + 14f * k, C[5], 0.3f + 0.4f * k);
            }
            float q = _t - Pop;
            if (q >= 0f && q < 0.4f)
            {
                if (q < 0.07f) p.Circle(0f, Cy, 6f * (1f - q / 0.07f) + 1f, PxColor.White);
                PxSim.Flare(p, 0f, Cy, 28f * (float)Math.Pow(Math.Max(0f, 1f - q / 0.26f), 1.5f), 1f - q / 0.26f, C);
                float e = PxMath.OutCubic(q / 0.4f), r = 5f + 34f * e;
                PxIceLib.Ring(p, 0f, Cy, r, Math.Max(1f, 2.4f * (1f - e)),
                    q < 0.08f ? PxColor.White : q < 0.2f ? C[6] : C[5], 1.15f - e);
                p.GlowRing(0f, Cy, r, 5f, C[5], 0.4f * (1f - e));
            }
            if (_popped) p.Glow(0f, Cy, 46f, C[4], 0.3f * (1f - PxMath.Smooth(Pop, Pop + 1.6f, _t)));

            foreach (var f in _flakes)
            {
                if (!_popped || f.Age >= f.Life) continue;
                float r = Sz(f);
                float tw = Math.Max(0f, (float)Math.Sin(((f.Age - f.Tw0) / f.Tw) * PxMath.TAU));
                tw = (float)Math.Pow(tw, 8) * (f.Age > f.Tw0 ? 1f : 0f);
                if (f.Rest)
                {
                    float L = Math.Max(1f, (float)Math.Round(r * 1.2f * ((f.Life - f.Age) / 0.6f)));
                    for (int i = -(int)L; i <= (int)L; i++)
                        p.Px(f.X + i, -1f, Math.Abs(i) == L ? C[5] : i == 0 ? PxColor.White : C[6]);
                    p.Glow(f.X, -1f, 3f + L, C[4], 0.3f);
                    continue;
                }
                PxIceLib.Snowflake(p, f.X, f.Y, r, f.Rot, f.D, C,
                    new PxIceLib.SnowOpts { Hot = Math.Max(tw, 1f - PxMath.Clamp(f.Age / 0.12f)) });
                p.Glow(f.X, f.Y, 6f + r * 1.4f, C[4], 0.12f);
                if (tw > 0.5f) PxSim.Flare(p, f.X, f.Y, (3f + r * 0.7f) * tw, tw, C);
            }
            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
