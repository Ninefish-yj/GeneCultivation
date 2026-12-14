using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 引燃·Kindle Field（px-tech-yinran）：贴地火线向前方推进、两侧铺开成一片火床——
    /// 火团翻卷、火舌贴地舔起、火星余烬前甩、薄烟上浮。铺地火床的时序与火团/火舌几何参考
    /// <see cref="PxFireBreath"/>（fire-breath），去掉从嘴边朝右喷射的窄锥束感；不是站桩圆环、
    /// 不是竖直火柱，也不画外扩环锋。
    /// 160×116、原点 (12, 72)（脚底）、时长 1.5s、30fps；地面层。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechYinran : IPxEffect
    {
        public const int FrameW = 160;
        public const int FrameH = 116;
        public const int FrameOx = 12;
        public const int FrameOy = 72;
        public const float Duration = 1.5f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yinran", "引燃·Kindle Field",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private struct Site
        {
            public float X, Y, T0, Life, H, W, N;
            public bool Back;
        }

        /// <summary>将熄的火苗：红与深橙，没有白心。</summary>
        private static readonly float[][] CoolLayers =
        {
            new[] { 1f, 1f, 6f }, new[] { 0.72f, 0.82f, 5f }, new[] { 0.44f, 0.58f, 4f }
        };

        /// <summary>远侧火焰：整体再冷一档（7 级色阶版，档位不越界）。</summary>
        private static readonly float[][] BackLayers7 =
        {
            new[] { 1f, 1f, 6f }, new[] { 0.76f, 0.86f, 4f },
            new[] { 0.54f, 0.68f, 3f }, new[] { 0.3f, 0.42f, 2f }
        };

        private const float Sy = 0.18f;
        private const float Ignite = 0.26f;
        private const float Spread = 0.72f;
        private const float Reach = 88f;

        private readonly uint[] _hot;
        private readonly uint _glow;
        private readonly PxMath.Rng _r;
        private readonly List<Site> _sites = new List<Site>();
        private readonly PxParticles _ps;
        private float _t;
        private bool _flashed;

        public PxTechYinran(uint[] palette = null, int seed = 7)
        {
            _hot = PxFireLib.HotFirst(PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#3A1008"), PxColor.Hex("#8F2B10"), PxColor.Hex("#C83E12"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#FFB05A"), PxColor.Hex("#FFE8C0"),
                PxColor.White
            }, 7));
            _glow = PxColor.Mix(PxColor.Mix(_hot[3], _hot[4], 0.5f), PxColor.White, 0.25f);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            });
            BuildSites();
        }

        /// <summary>火床位点：沿前进方向（+x）逐排铺开，侧向宽度随距离放宽；位点记录被前沿点燃的时刻。</summary>
        private void BuildSites()
        {
            for (float x = 6f; x <= Reach; x += 7.5f)
            {
                float q = x / Reach;
                float halfW = 5f + 0.28f * x;
                int n = Math.Max(3, (int)Math.Round((halfW * 2f) / 7f));
                for (int k = 0; k < n; k++)
                {
                    float e = n == 1 ? 0f : (k / (float)(n - 1)) * 2f - 1f;
                    var s = new Site
                    {
                        X = x + _r.Range(-2f, 2f),
                        Y = e * halfW * Sy + _r.Range(-0.5f, 0.5f) * Sy,
                        T0 = Ignite + Spread * q + _r.Range(0f, 0.06f),
                        Life = (0.5f + 0.55f * q) * _r.Range(0.85f, 1.2f),
                        H = (6f + 6f * q) * _r.Range(0.85f, 1.15f),
                        W = _r.Range(1.5f, 2.4f),
                        N = _r.Int(0, 100000),
                        Back = e < 0f
                    };
                    _sites.Add(s);
                }
            }
            _sites.Sort((a, b) => a.Y.CompareTo(b.Y));
        }

        /// <summary>火床前沿此刻推进到的 x 坐标。</summary>
        private float FrontX(float t)
        {
            return Reach * PxMath.OutCubic(PxMath.Clamp((t - Ignite) / Spread));
        }

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;
            var R = _r;

            // 起燃：脚底一簇火，越拱越热
            if (t < Ignite)
            {
                if (R.Chance(0.5f * dt * 60f * (t / Ignite)))
                    _ps.Spawn(PxKind.Fire, R.Range(-4f, 4f), -1f, R.Range(-8f, 8f), -R.Range(18f, 36f),
                        R.Range(0.14f, 0.26f), 0u, R.Range(1f, 2.2f));
                if (R.Chance(0.35f * dt * 60f))
                    _ps.Spawn(PxKind.Spark, R.Range(-3f, 3f), -2f, R.Range(-40f, 40f), -R.Range(60f, 130f),
                        R.Range(0.15f, 0.35f));
            }

            // 破势一瞬：白闪 + 径向小火星
            if (!_flashed && t >= Ignite)
            {
                _flashed = true;
                for (int i = 0; i < 14; i++)
                {
                    float a = R.Range(0f, PxMath.TAU), sp = R.Range(60f, 160f);
                    _ps.Spawn(PxKind.Spark, (float)Math.Cos(a) * 3f, -2f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * Sy - R.Range(20f, 60f),
                        R.Range(0.18f, 0.4f));
                }
            }

            // 火床推进：沿活跃位点甩火团 / 余烬 / 薄烟；前沿顺风甩火星
            if (t > Ignite && t < Duration - 0.15f)
            {
                for (int i = 0; i < 3; i++)
                {
                    if (!R.Chance(0.7f * dt * 60f)) continue;
                    var s = _sites[R.Int(0, _sites.Count - 1)];
                    float age = t - s.T0;
                    if (age < 0f || age > s.Life * 0.7f) continue;
                    var flag = R.Chance(0.25f) ? PxFlag.Smokes : PxFlag.None;
                    if (s.Back) flag |= PxFlag.Back;
                    _ps.Spawn(PxKind.Fire, s.X + R.Range(-1f, 1f), s.Y - s.H * 0.6f,
                        R.Range(-6f, 10f), -R.Range(18f, 36f), R.Range(0.2f, 0.4f), 0u, R.Range(1.1f, 2.2f), 0f, flag);
                    if (R.Chance(0.1f))
                        _ps.Spawn(PxKind.Ember, s.X, s.Y - s.H * 0.5f, R.Range(-12f, 12f), -R.Range(25f, 55f),
                            R.Range(0.5f, 1.1f), _hot[3], 1f, 0f, s.Back ? PxFlag.Back : PxFlag.None);
                }
                if (R.Chance(0.5f * dt * 60f))
                {
                    float fx = FrontX(t);
                    _ps.Spawn(PxKind.Spark, fx + R.Range(-3f, 3f), R.Range(-2f, 1f),
                        R.Range(40f, 110f), -R.Range(30f, 70f), R.Range(0.15f, 0.35f));
                }
            }

            _ps.Update(dt);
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
                float fade = 1f - (float)Math.Pow(Math.Max(0f, (u - 0.15f) / 0.85f), 1.3);
                float h = s.H * rise * fade
                          * (0.85f + 0.15f * PxMath.Noise(_t * 3.3f, (int)s.N))
                          * (1f + 0.5f * Math.Max(0f, PxMath.Noise(_t * 2.6f, (int)s.N + 70) - 0.55f));
                if (h < 1f) continue;
                var layers = u < 0.3f
                    ? (back ? BackLayers7 : PxFireLib.Layers)
                    : u < 0.65f ? BackLayers7 : CoolLayers;
                PxFireLib.FlameTongue(p, s.X, s.Y, h, s.W * (0.6f + 0.4f * fade),
                    nz(2.2f, s.N + 40, 0f) * 1.5f - s.X * 0.02f, nz, (int)s.N, _hot, layers);
            }
        }

        public void DrawBack(PxPainter p)
        {
            Flames(p, true);
            PxFireLib.SimDraw(p, _ps, _hot, "back");
        }

        public void Draw(PxPainter p)
        {
            float fx = FrontX(_t);
            float bedK = PxMath.Smooth(Ignite - 0.05f, Ignite + 0.1f, _t)
                       * (1f - PxMath.Smooth(Duration - 0.35f, Duration - 0.08f, _t));

            // 地面一摊暖光，跟着火床铺开；前沿一道贴地火线
            if (bedK > 0f)
            {
                PxFireLib.FloorLight(p, fx * 0.45f, 0.5f, Math.Max(6f, fx * 0.7f), 6f, _glow, 0.3f * bedK);
                p.Glow(fx, -2f, 14f, _glow, 0.35f * bedK);
            }

            Flames(p, false);
            PxFireLib.SimDraw(p, _ps, _hot, "front");

            // 起燃时脚底渐亮，破势那一下白闪
            if (_t < Ignite)
                p.Glow(0f, -3f, 8f + 18f * (_t / Ignite), _glow, 0.6f * (_t / Ignite));
            if (_t >= Ignite && _t < Ignite + 0.1f)
            {
                float k = 1f - (_t - Ignite) / 0.1f;
                p.Ellipse(0f, -1f, 12f * (0.6f + 0.4f * k), 3.6f, _hot[3]);
                p.Ellipse(0f, -1f, 8f * (0.6f + 0.4f * k), 2.4f, k > 0.5f ? PxColor.White : _hot[1]);
            }
            if (bedK > 0f) p.Glow(fx * 0.4f, -6f, 60f, _glow, 0.22f * bedK);
        }
    }
}
