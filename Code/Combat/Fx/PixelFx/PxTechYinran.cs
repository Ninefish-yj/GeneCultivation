using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 引燃·Kindle Field（px-tech-yinran）：几何、位点/环锋/焦痕配方、粒子数与速度、帧结构、时长逐字复用
    /// <see cref="PxFireRing"/>，只把主色板换成火色、烟垢换成暖灰。无自绘图元逻辑。
    /// 脚下白闪 → 火沿地面前锋奔涌成环 → 环锋过后原地烧穿并留下焦痕。
    /// 224×128、原点 (112, 92)（脚底）、时长 3.9s、30fps；地面统一按 sy 压扁。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechYinran : IPxEffect
    {
        public const int FrameW = 224;
        public const int FrameH = 128;
        public const int FrameOx = 112;
        public const int FrameOy = 92;
        public const float Duration = 3.9f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yinran", "引燃·Kindle Field",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private struct Site
        {
            public float X, Y, T0, Life, H, W, N;
            public bool Back;
        }

        private const float Sy = 0.2f;
        private const float Charge = 0.32f;
        private const float Spread = 0.75f;
        private const float ReachDefault = 92f;

        private static readonly float[][] EmberLayers =
        {
            new[] { 1f, 1f, 7f }, new[] { 0.7f, 0.8f, 6f }, new[] { 0.4f, 0.55f, 5f }
        };

        private readonly uint[] _hot;
        private readonly uint _soot = PxColor.Hex("#1a0f0a");
        private readonly uint _soot2 = PxColor.Hex("#261610");
        private readonly uint _warm = PxColor.Rgb(255, 176, 96);
        private readonly uint _glowCol;
        private readonly float _reach;
        private readonly int _seedK;
        private readonly PxMath.Rng _r;
        private readonly List<Site> _sites = new List<Site>();
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private float _t;
        private bool _burst;

        public PxTechYinran(uint[] palette = null, float reach = ReachDefault, int seed = 6)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#3A1008"), PxColor.Hex("#8F2B10"), PxColor.Hex("#C83E12"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#FFB05A"), PxColor.Hex("#FFE8C0"),
                PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#FFFFFF")
            };
            _hot = PxFireLib.HotFirst(PxColor.Fit(pal, 9));
            _reach = reach;
            _seedK = seed * 7;
            _r = new PxMath.Rng(seed);
            _glowCol = PxColor.Mix(PxColor.Mix(_hot[3], _hot[4], 0.5f), PxColor.White, 0.25f);
            _ps = new PxParticles(seed, x => 0f, new[] { _hot[1], _hot[2], _hot[4], _hot[5] });
            _lights = new PxLights();
            BuildSites();
        }

        public float T { get { return _t; } }

        public uint[] HotRamp { get { return _hot; } }

        public float Front(float t)
        {
            return _reach * PxMath.OutCubic(PxMath.Clamp((t - Charge) / Spread));
        }

        public float ReachedAt(float d)
        {
            return Charge + Spread * (1f - (float)Math.Pow(1f - Math.Min(1f, d / _reach), 1.0 / 3.0));
        }

        /// <summary>火舌位点：一圈圈贴在贴地圆环上，每圈按周长切段，位置/高矮/寿命各带随机。</summary>
        private void BuildSites()
        {
            for (float r = 10f; r <= _reach; r += 9f)
            {
                float per = PxMath.TAU * (float)Math.Sqrt((r * r + (r * Sy) * (r * Sy)) / 2f);
                int n = Math.Max(5, (int)Math.Round(per / 8.5f));
                for (int k = 0; k < n; k++)
                {
                    float a = ((k + _r.Range(0.15f, 0.85f)) / n) * PxMath.TAU;
                    float rr = r + _r.Range(-3f, 3f);
                    float q = Math.Min(1f, rr / _reach);
                    var s = new Site
                    {
                        X = (float)Math.Cos(a) * rr,
                        Y = (float)Math.Sin(a) * rr * Sy,
                        Back = Math.Sin(a) < 0,
                        T0 = ReachedAt(rr) + _r.Range(0f, 0.04f),
                        Life = (0.3f + 1.0f * q * q) * _r.Range(0.85f, 1.2f),
                        H = _r.Range(9f, 15f) * (0.6f + 0.55f * q),
                        W = _r.Range(1.8f, 2.7f) * (0.75f + 0.3f * q),
                        N = _r.Int(0, 100000)
                    };
                    _sites.Add(s);
                }
            }
            _sites.Sort((a, b) => a.Y.CompareTo(b.Y));
        }

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;
            var R = _r;

            // 起势：火线从四周旋进脚下，脚底越来越热
            if (t < Charge - 0.05f && R.Chance(0.9f * dt * 60f))
            {
                float a = R.Range(0f, PxMath.TAU), d = R.Range(26f, 54f), T = R.Range(0.18f, 0.26f);
                float v = (d * 3f) / ((float)Math.Exp(3f * T) - 1f);
                float x = (float)Math.Cos(a) * d;
                float y = Math.Min(-2f, -6f + (float)Math.Sin(a) * d * 0.45f);
                float l = (float)Math.Sqrt(x * x + (y + 4f) * (y + 4f));
                if (l <= 0.0001f) l = 1f;
                _ps.Spawn(PxKind.Streak, x, y, (-x / l) * v, ((-4f - y) / l) * v, T,
                    R.Chance(0.5f) ? _hot[2] : _hot[3]);
            }
            if (t < Charge && R.Chance(0.5f * dt * 60f * (t / Charge)))
                _ps.Spawn(PxKind.Fire, R.Range(-4f, 4f), -1f, R.Range(-8f, 8f), -R.Range(20f, 40f),
                    R.Range(0.12f, 0.24f), 0u, R.Range(1f, 2.2f));

            if (!_burst && t >= Charge)
            {
                _burst = true;
                _lights.Add(0f, -18f, 64f, _warm, 0.85f, 0.5f);
                _lights.Add(0f, -6f, 30f, PxColor.White, 0.8f, 0.08f);
                for (int i = 0; i < 40; i++)
                {
                    float a = R.Range(0f, PxMath.TAU), sp = R.Range(80f, 220f);
                    _ps.Spawn(PxKind.Spark, (float)Math.Cos(a) * 3f, -2f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.4f - R.Range(40f, 120f),
                        R.Range(0.2f, 0.5f));
                }
            }

            // 环上被甩出去的火团（部分冷却成烟）与余烬
            if (t > Charge && t < Charge + Spread + 1.2f)
            {
                for (int i = 0; i < 3; i++)
                {
                    if (!R.Chance(0.75f * dt * 60f)) continue;
                    var s = _sites[R.Int(0, _sites.Count - 1)];
                    float age = t - s.T0;
                    if (age < 0f || age > s.Life * 0.7f) continue;
                    var flag = R.Chance(0.5f) ? PxFlag.Smokes : PxFlag.None;
                    if (s.Back) flag |= PxFlag.Back;
                    _ps.Spawn(PxKind.Fire, s.X + R.Range(-1f, 1f), s.Y - s.H * 0.6f,
                        R.Range(-5f, 5f), -R.Range(20f, 40f), R.Range(0.2f, 0.4f), 0u, R.Range(1.2f, 2.4f), 0f, flag);
                    if (R.Chance(0.12f))
                        _ps.Spawn(PxKind.Ember, s.X, s.Y - s.H * 0.5f, R.Range(-15f, 15f), -R.Range(30f, 70f),
                            R.Range(0.6f, 1.3f), _hot[3], 1f, 0f, s.Back ? PxFlag.Back : PxFlag.None);
                }
            }

            _ps.Update(dt);
            _lights.Update(dt);
        }

        private void Flames(PxPainter p, bool back)
        {
            var nz = PxFireLib.NoiseAt(_t);
            foreach (var s in _sites)
            {
                if (s.Back != back) continue;
                float age = _t - s.T0;
                if (age < 0f || age > s.Life) continue;
                float u = age / s.Life;
                float rise = PxMath.OutBack(PxMath.Clamp(age / 0.08f), 2f);
                float fade = 1f - (float)Math.Pow(Math.Max(0f, (u - 0.1f) / 0.9f), 1.3);
                float h = s.H * rise * fade
                          * (0.85f + 0.15f * PxMath.Noise(_t * 3.3f, (int)s.N))
                          * (1f + 0.5f * Math.Max(0f, PxMath.Noise(_t * 2.6f, (int)s.N + 70) - 0.55f));
                if (h < 1f) continue;
                var layers = u < 0.3f
                    ? (back ? PxFireLib.BackLayers : PxFireLib.Layers)
                    : u < 0.65f ? PxFireLib.BackLayers : EmberLayers;
                PxFireLib.FlameTongue(p, s.X, s.Y, h, s.W * (0.6f + 0.4f * fade),
                    nz(2.2f, s.N + 40, 0f) * 1.5f - s.X * 0.02f, nz, (int)s.N, _hot, layers);
            }
        }

        /// <summary>焦痕：火走过的地方留下半透明烟垢，中间还有在冷的余烬。</summary>
        private void Scorch(PxPainter p)
        {
            float fr = Front(_t);
            float end = 1f - PxMath.Smooth(Duration - 1.2f, Duration - 0.15f, _t);
            if (fr < 1f || end <= 0f) return;
            for (int y = (int)Math.Floor(-fr * Sy); y <= (int)Math.Ceiling(fr * Sy); y++)
            {
                for (int x = (int)Math.Floor(-fr); x <= (int)Math.Ceiling(fr); x++)
                {
                    float d = (float)Math.Sqrt((x + 0.5f) * (x + 0.5f) + (y + 0.5f) / Sy * ((y + 0.5f) / Sy));
                    if (d > fr) continue;
                    float since = _t - ReachedAt(d), h = PxMath.Rand(x, y, _seedK);
                    float hot = 1f - since / (1.2f + h * 0.9f);
                    if (hot > 0f && h < 0.03f + 0.06f * hot)
                    {
                        p.Px(x, y, hot > 0.7f ? _hot[3] : hot > 0.45f ? _hot[4] : hot > 0.2f ? _hot[5] : _hot[6]);
                        p.Light(x, y, _hot[4], 0.3f * hot);
                        continue;
                    }
                    p.Blend(x, y, h < 0.5f ? _soot : _soot2,
                        Math.Min(1f, since * 3f) * (0.55f - (d / _reach) * 0.25f) * end);
                }
            }
        }

        private void RingBand(PxPainter p, bool back)
        {
            float k = (_t - Charge) / (Spread + 0.1f);
            if (k < 0f || k >= 1f) return;
            var ramp = new[] { _hot[6], _hot[4], _hot[2], _hot[1] };
            PxSim.Band(p, 0f, 0f, Front(_t) + 1.5f, Sy, Math.Max(1.5f, 6f * (1f - k)),
                k < 0.75f ? 1f : (1f - k) / 0.25f, ramp, g => (Math.Sin(g) < 0) == back, k < 0.12f);
        }

        public void DrawBack(PxPainter p)
        {
            Scorch(p);
            RingBand(p, true);
            Flames(p, true);
            PxFireLib.SimDraw(p, _ps, _hot, "back");

            // 地面上跟着前锋跑的一圈光
            float fr = Front(_t);
            float k = _t < Charge ? 0f : 1f - PxMath.Smooth(Charge + Spread, Charge + Spread + 1.4f, _t);
            if (k > 0f)
            {
                for (int i = 0; i < 16; i++)
                {
                    float a = (i / 16f) * PxMath.TAU;
                    p.Glow((float)Math.Cos(a) * fr, (float)Math.Sin(a) * fr * Sy - 3f, 16f, _glowCol, 0.2f * k);
                }
            }
        }

        public void Draw(PxPainter p)
        {
            RingBand(p, false);
            Flames(p, false);
            PxFireLib.SimDraw(p, _ps, _hot, "front");

            // 起势时脚底越烧越亮，破势那一下白闪
            if (_t < Charge) p.Glow(0f, -3f, 8f + 22f * (_t / Charge), _glowCol, 0.6f * (_t / Charge));
            if (_t >= Charge && _t < Charge + 0.1f)
            {
                float k = 1f - (_t - Charge) / 0.1f;
                p.Ellipse(0f, -1f, 14f * (0.6f + 0.4f * k), 4f, _hot[2]);
                p.Ellipse(0f, -1f, 9f * (0.6f + 0.4f * k), 2.6f, k > 0.5f ? PxColor.White : _hot[1]);
            }
            float g = PxMath.Smooth(Charge - 0.05f, Charge, _t) * (1f - PxMath.Smooth(Charge + Spread * 0.5f, Charge + Spread + 1.2f, _t));
            if (g > 0f) p.Glow(0f, -6f, 92f, _glowCol, 0.3f * g);
            _lights.Draw(p);
        }
    }
}
