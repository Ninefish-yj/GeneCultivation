using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 石化（上游 status/petrified）：灰色自脚下爬上，噼啪前缘溅出砂砾，雕像僵住、裂纹贯穿，
    /// 最终炸成翻滚的石块、砂砾与尘土。120×74、原点 (60,64)、时长 3.8s 一次性（不循环）、地面背景。
    /// 注：上游 actor=2，石像本体、体表裂纹、爬灰前缘都贴角色 actor.mask 轮廓绘制；本工程无 actor 剪影，
    /// 本移植仅画特效层——石像本体与体表裂纹省略，前缘砂砾/喷发碎片按身体中心固定锚点近似，此为已知差异。
    /// 爬进前缘、分支裂纹与碎块喷发改编自 Sprite Fusion 的开源冰冻碎裂（https://www.spritefusion.com/pixel-art-vfx/ice），
    /// MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxPetrified : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("petrified", "石化", 120, 74, 60, 64, 3.8f, 30, "ground");

        private const float CREEP = 0.95f;
        private const float CRACK = 1.75f;
        private const float SHATTER = 2.2f;
        // 无 actor 固定体型：高 36、半宽 12，中心 (0,-16)
        private const float H = 36f;
        private const float HALF_W = 12f;
        private const float CX = 0f;
        private const float CY = -16f;

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly PxMath.Rng _r;

        private float _t;
        private bool _settled;
        private bool _broke;

        public PxPetrified(uint[] palette = null, int seed = 3)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#16141c"), PxColor.Hex("#2a2733"), PxColor.Hex("#433f4d"), PxColor.Hex("#5f5a6a"),
                PxColor.Hex("#7d7889"), PxColor.Hex("#a29dab"), PxColor.Hex("#cdc8d2"), PxColor.Hex("#f0edf3")
            }, 8);
            _seed = seed;
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { _c[7], _c[6], _c[5], _c[4] });
            _bits = new PxBits(x => 0f);
            _lights = new PxLights();
        }

        // 石头爬升到的高度（0 脚边、1 过头顶），爬升时一顿一顿
        private float Level(float t)
        {
            if (t >= CREEP) return 1.2f;
            return 1.2f * PxMath.Smooth(0f, CREEP, t) + 0.025f * (float)Math.Sin((t / CREEP) * PxMath.TAU * 3f);
        }

        private float Front(float mx)
        {
            return Level(_t) + 0.06f * PxStatusLib.TileFbm(mx * 0.4f, 0.5f, 0, 0, _seed, 2);
        }

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;
            var R = _r;

            // 爬升前缘溅出砂砾、尘土与零星微光
            if (t < CREEP)
            {
                int rate = (int)Math.Round(60f * dt);
                for (int n = 0; n < rate; n++)
                {
                    if (!R.Chance(0.5f)) continue;
                    float mx = R.Range(-HALF_W, HALF_W);
                    float my = (1f - Front(mx)) * H;
                    float side = mx < 0f ? -1f : 1f;
                    _ps.Spawn(PxKind.Grit, CX + mx, CY + my, side * R.Range(15f, 60f), -R.Range(30f, 90f),
                        R.Range(0.6f, 1.1f), R.Pick(new[] { _c[4], _c[5], _c[6] }), R.Chance(0.3f) ? 2f : 1f);
                    if (R.Chance(0.3f))
                        _ps.Spawn(PxKind.Dust, CX + mx + side * 2f, CY + my, side * R.Range(10f, 30f), -R.Range(4f, 14f),
                            R.Range(0.4f, 0.7f), _c[4], R.Range(1.5f, 2.6f));
                    if (R.Chance(0.25f))
                        _ps.Spawn(PxKind.Mote, CX + mx, CY + my, side * R.Range(40f, 90f), -R.Range(20f, 70f),
                            R.Range(0.15f, 0.3f), _c[7], 0.5f);
                }
            }

            // 爬满后一圈落定的尘土与冷光
            if (!_settled && t >= CREEP)
            {
                _settled = true;
                _lights.Add(0f, CY, 34f, _c[6], 0.35f, 0.3f);
                for (int i = 0; i < 8; i++)
                    _ps.Spawn(PxKind.Dust, R.Range(-8f, 8f), -R.Range(0f, 2f), R.Sign() * R.Range(20f, 50f),
                        -R.Range(2f, 10f), R.Range(0.6f, 1f), _c[3], R.Range(2f, 3.5f));
            }

            // 僵住期间零星石子剥落
            if (t > CREEP + 0.2f && t < SHATTER && R.Chance(1.6f * dt))
                _ps.Spawn(PxKind.Grit, CX + R.Range(-6f, 6f), CY + 10f, R.Range(-8f, 8f), 0f,
                    R.Range(0.8f, 1.2f), _c[3], 1f);

            // 裂纹推进时崩出石屑
            if (t >= CRACK && t < SHATTER && R.Chance(12f * dt))
                _ps.Spawn(PxKind.Grit, CX + R.Range(-6f, 6f), CY + R.Range(-6f, 6f), R.Range(-40f, 40f),
                    -R.Range(30f, 80f), R.Range(0.5f, 0.9f), R.Pick(new[] { _c[5], _c[6] }), 1f);

            // 炸裂：石块翻滚、砂砾喷散、尘土贴地滚开
            if (!_broke && t >= SHATTER)
            {
                _broke = true;
                _lights.Add(0f, CY, 46f, _c[6], 0.7f, 0.5f);
                _lights.Add(0f, CY, 30f, PxColor.White, 0.7f, 0.12f);

                for (int i = 0; i < 18; i++)
                {
                    float qx = R.Range(-HALF_W, HALF_W), qy = R.Range(-H, 0f);
                    float dx = CX + qx - CX, dy = CY + qy - CY;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy) + 1f;
                    float sp = R.Range(35f, 110f);
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Chunk, X = CX + qx + 0.5f, Y = CY + qy + 0.5f,
                        VX = dx / d * sp, VY = dy / d * sp * 0.6f - R.Range(60f, 160f),
                        G = 1f, Drag = 0.4f, Bounce = 0.3f, Life = R.Range(1.1f, 1.5f),
                        A = R.Range(0f, PxMath.TAU), VA = R.Range(-14f, 14f), S = R.Range(1.3f, 2.8f),
                        Ramp = new[] { _c[0], _c[2], _c[3], _c[5], _c[6] }
                    });
                }
                for (int i = 0; i < 22; i++)
                {
                    float qx = R.Range(-HALF_W, HALF_W), qy = R.Range(-H, 0f);
                    float dx = CX + qx - CX, dy = CY + qy - CY;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy) + 1f;
                    float sp = R.Range(40f, 130f);
                    _ps.Spawn(PxKind.Grit, CX + qx + 0.5f, CY + qy + 0.5f, dx / d * sp,
                        dy / d * sp * 0.6f - R.Range(40f, 140f), R.Range(0.9f, 1.4f),
                        R.Pick(new[] { _c[4], _c[5], _c[6] }), R.Chance(0.35f) ? 2f : 1f);
                }
                for (int i = 0; i < 16; i++)
                {
                    float an = -PxMath.TAU / 4f + R.Range(-1.4f, 1.4f);
                    float sp = R.Range(50f, 120f);
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Shard, X = CX + R.Range(-5f, 5f), Y = CY + R.Range(-8f, 8f),
                        VX = (float)Math.Cos(an) * sp, VY = (float)Math.Sin(an) * sp,
                        G = 0.8f, Drag = 0.6f, Bounce = 0.3f, Life = R.Range(0.9f, 1.4f),
                        A = R.Range(0f, PxMath.TAU), VA = R.Range(-18f, 18f), S = R.Range(1.5f, 3f),
                        Col = R.Pick(new[] { _c[5], _c[6], _c[7] })
                    });
                }
                for (int i = 0; i < 6; i++)
                    _ps.Spawn(PxKind.Star, CX + R.Range(-12f, 12f), CY + R.Range(-10f, 14f),
                        R.Range(-10f, 10f), -R.Range(5f, 20f), R.Range(0.4f, 0.9f), _c[6],
                        R.Range(1f, 2.2f), R.Range(0.05f, 0.4f));
                for (int i = 0; i < 12; i++)
                {
                    float side = R.Sign();
                    _ps.Spawn(PxKind.Smoke, side * R.Range(0f, 8f), -R.Range(1f, 6f), side * R.Range(20f, 60f),
                        -R.Range(4f, 16f), R.Range(0.9f, 1.4f), _c[4], R.Range(2.4f, 4f), R.Range(0f, 0.08f));
                }
                for (int i = 0; i < 6; i++)
                    _ps.Spawn(PxKind.Smoke, R.Range(-6f, 6f), CY + H * R.Range(0.3f, 0.8f),
                        R.Range(-20f, 20f), -R.Range(10f, 30f), R.Range(1f, 1.5f), _c[3], R.Range(3f, 4.5f), R.Range(0f, 0.1f));
            }

            _bits.Update(dt);
            // 石块砸地时扬起一小摊尘土
            foreach (var b in _bits.List)
                if (b.Rest && b.PrevVy == 0f)
                {
                    b.PrevVy = 1f;
                    _ps.Spawn(PxKind.Dust, b.X, -0.5f, R.Range(-20f, 20f), -R.Range(2f, 10f),
                        R.Range(0.3f, 0.6f), _c[3], R.Range(1.2f, 2.2f));
                }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { _ps.Draw(p, "back"); }

        public void Draw(PxPainter p)
        {
            var C = _c;
            if (_t < SHATTER)
            {
                // 炸裂前的一颤
                float sh = _t >= CRACK
                    ? (float)Math.Round((float)Math.Sin(_t * 90f) * Math.Min(1f, (_t - CRACK) / (SHATTER - CRACK)) * 1.2f)
                    : 0f;
                // 噼啪爬升的前缘：一道忽明忽暗的亮边
                for (int mx = -(int)HALF_W; mx <= HALF_W; mx += 2)
                {
                    float my = (1f - Front(mx)) * H;
                    p.Glow(CX + mx + sh, CY + my, 5f, C[6], 0.18f);
                }
                // 裂纹贯穿时胸口一团微光（体表裂纹随石像本体省略）
                if (_t >= CRACK)
                {
                    float k = PxMath.Clamp((_t - CRACK) / 0.3f);
                    p.Glow(CX, CY, 12f, C[6], 0.25f * k);
                }
            }

            _bits.Draw(p);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
