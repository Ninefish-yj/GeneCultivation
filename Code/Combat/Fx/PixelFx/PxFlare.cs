using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 信号弹（上游 projectiles/flare）：信号弹离地窜升，拖出火星与烟；爆开后悬成一颗脉动红星，
    /// 往下滴火星、红光点亮自己的烟柱，最后黯淡熄灭。152×232、原点 (76,226)、时长 5s 一次性、夜空背景。
    /// 火星、星芒与光效配方改编自 Sprite Fusion 的开源爆炸与闪光
    /// （https://www.spritefusion.com/pixel-art-vfx/explosion），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFlare : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("flare", "信号弹",
            152, 232, 76, 226, 5f, 30, "sky");

        private const float Rise = 0.85f;
        private const float Burn = 3.1f;
        private const float Height = 150f;

        private readonly uint[] _c;
        private readonly uint[] _sm;
        private readonly uint[] _wr;
        private readonly PxMath.Rng _r = new PxMath.Rng(2);
        private readonly PxParticles _ps;
        private readonly PxProjectileLib.Smoke _smoke;
        private readonly PxLights _lights = new PxLights();
        private float _t;
        private bool _burst;
        private float _emit;
        private float _drip;

        public PxFlare()
        {
            _c = PxColor.Fit(new[]
            {
                PxColor.Hex("#2a0610"), PxColor.Hex("#5c0d1c"), PxColor.Hex("#9a1428"), PxColor.Hex("#d8243a"),
                PxColor.Hex("#ff4d5e"), PxColor.Hex("#ff8a94"), PxColor.Hex("#ffd0d4"), PxColor.White
            }, 8);
            _sm = PxColor.Fit(new[]
            {
                PxColor.Hex("#1e1a26"), PxColor.Hex("#2e2938"), PxColor.Hex("#433d4d"), PxColor.Hex("#5b5466"),
                PxColor.Hex("#77707f"), PxColor.Hex("#958e9c"), PxColor.Hex("#b3acb9")
            }, 7);
            _wr = new[]
            {
                _c[0], _c[1], PxColor.Mix(_c[2], _sm[2], 0.45f), PxColor.Mix(_c[3], _sm[3], 0.35f),
                _c[4], _c[5], _c[6]
            };
            _ps = new PxParticles(2, x => 0f, new[] { PxColor.White, _c[6], _c[4], _c[2] });
            _smoke = new PxProjectileLib.Smoke(_r);

            _lights.Add(0f, -3f, 26f, _c[4], 0.8f, 0.25f);
            for (int i = 0; i < 5; i++)
                _smoke.Add(_r.Range(-3f, 3f), -2f, _r.Range(-25f, 25f), -_r.Range(5f, 20f),
                    2f, _r.Range(4f, 6f), _r.Range(1f, 1.6f), 0.5f, 0.85f, 0.8f, 2.5f, 6f, 2f);
        }

        private float[] RiseAt(float t)
        {
            return new[]
            {
                (float)Math.Sin(t * 3f) * 2f * (t / Rise),
                -Height * PxMath.OutCubic(PxMath.Clamp(t / Rise))
            };
        }

        private float[] StarAt(float t)
        {
            float u = t - Rise;
            float[] r0 = RiseAt(Rise);
            return new[]
            {
                (float)Math.Sin(u * 1.6f) * 3f + r0[0],
                -Height + u * 9f + (float)Math.Sin(u * 2.3f) * 1.5f
            };
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t < Rise)
            {
                float[] x = RiseAt(_t);
                float[] px = RiseAt(Math.Max(0f, _t - dt));
                for (_emit += (float)Math.Sqrt((x[0] - px[0]) * (x[0] - px[0]) + (x[1] - px[1]) * (x[1] - px[1])) / 1.5f;
                     _emit > 1f; _emit--)
                    _smoke.Add(x[0] + _r.Range(-0.6f, 0.6f), x[1] + 4f, _r.Range(-6f, 6f), _r.Range(0f, 8f),
                        1.3f, _r.Range(3f, 4.8f), _r.Range(1.4f, 2.1f), 0.5f, 0.95f, 0.9f, 2f, 3f, 1.4f);
                if (_r.Chance(0.5f))
                    _ps.Spawn(PxKind.Spark, x[0], x[1] + 3f, _r.Range(-40f, 40f), _r.Range(20f, 90f), _r.Range(0.2f, 0.45f));
            }
            else if (!_burst)
            {
                _burst = true;
                float[] s = StarAt(_t);
                _lights.Add(s[0], s[1], 64f, _c[4], 0.9f, 0.5f);
                _lights.Add(s[0], s[1], 24f, PxColor.White, 0.8f, 0.12f);
                for (int i = 0; i < 30; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(70f, 190f);
                    _ps.Spawn(PxKind.Spark, s[0], s[1], (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 30f,
                        _r.Range(0.25f, 0.7f));
                }
                for (int i = 0; i < 10; i++)
                    _smoke.Add(s[0] + _r.Range(-3f, 3f), s[1] + _r.Range(-3f, 3f),
                        _r.Range(-40f, 40f), _r.Range(-40f, 10f), 2.5f, _r.Range(6f, 9f),
                        _r.Range(1.6f, 2.4f), 0.55f, 0.85f, 1f, 2.5f, 10f, 2f);
            }
            else if (_t < Rise + Burn)
            {
                float[] s = StarAt(_t);
                float k = (_t - Rise) / Burn;
                float power = 1f - PxMath.Smooth(0.75f, 1f, k);
                for (_drip += dt * 26f * power; _drip > 1f; _drip--)
                    _ps.Spawn(PxKind.Spark, s[0] + _r.Range(-1.5f, 1.5f), s[1] + 2f,
                        _r.Range(-30f, 30f), _r.Range(10f, 60f), _r.Range(0.35f, 0.8f));
                if (_r.Chance(dt * 18f * power))
                    _smoke.Add(s[0] + _r.Range(-1.5f, 1.5f), s[1] - 2f,
                        _r.Range(-8f, 8f), -_r.Range(15f, 30f), 2f, _r.Range(6f, 10f),
                        _r.Range(1.6f, 2.4f) * (1f - 0.4f * k), 0.5f, 0.85f, 1f, 1.6f, 14f, 1.2f);
            }
            _ps.Update(dt);
            _smoke.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
        }

        public void Draw(PxPainter p)
        {
            var list = _smoke.Puffs();
            float lit = _t > Rise && _t < Rise + Burn
                ? 1f - PxMath.Smooth(0.75f, 1f, (_t - Rise) / Burn) : 0f;
            if (lit > 0f)
            {
                float[] s = StarAt(_t);
                foreach (var q in list)
                {
                    float dx = q.X - s[0], dy = q.Y - s[1];
                    float fall = (float)Math.Exp(-(float)Math.Sqrt(dx * dx + dy * dy) / 26f);
                    q.W = Math.Max(q.W, lit * fall);
                }
            }
            PxProjectileLib.Cloud(p, list, _sm, _wr, 1.4f, 0.8f, null, 1.3f);
            _ps.Draw(p);

            if (_t < Rise)
            {
                float[] x = RiseAt(_t);
                p.Line(x[0], x[1] + 1f, x[0], x[1] + 5f, u => u < 0.3f ? _c[6] : u < 0.7f ? _c[4] : _c[3]);
                p.Px(x[0], x[1], PxColor.White);
                p.Px(x[0], x[1] - 1f, _c[6]);
                p.Glow(x[0], x[1], 14f, _c[4], 0.6f);
                p.Glow(x[0], x[1], 4f, PxColor.White, 0.4f);
            }
            else if (_t < Rise + Burn)
            {
                float[] s = StarAt(_t);
                float u = _t - Rise, k = u / Burn;
                int fr = (int)Math.Floor(_t * 30f);
                float fl = 0.8f + 0.2f * PxMath.Rand(fr, 3) + 0.08f * (float)Math.Sin(u * 19f);
                float die = 1f - PxMath.Smooth(0.78f, 1f, k);

                // 爆开：一记白闪与八向光芒
                if (u < 0.25f)
                {
                    float e = u / 0.25f;
                    PxSim.Flare(p, s[0], s[1], 22f * (1f - e) + 3f, 1f - e, _c);
                    if (e < 0.25f) p.Circle(s[0], s[1], 5f * (1f - e * 3f) + 1f, PxColor.White);
                }

                // 红星：热球 + 脉动长十字，末段摇曳黯淡
                float r = (2f + 0.6f * fl) * (0.4f + 0.6f * die);
                p.Circle(s[0], s[1], r + 1.2f, _c[3]);
                p.Circle(s[0], s[1], r, die > 0.4f ? _c[5] : _c[4]);
                if (die > 0.25f) p.Circle(s[0] - 0.3f, s[1] - 0.3f, r * 0.55f, die > 0.6f ? PxColor.White : _c[6]);
                if (die > 0.15f && PxMath.Rand(fr, 9) > 0.15f)
                    PxSim.Sparkle(p, s[0], s[1], (float)Math.Round((5f + 3f * fl) * die), _c[6], _c[4], 0.5f * die);
                p.Glow(s[0], s[1], 70f * (0.6f + 0.4f * die), _c[3], 0.55f * fl * die);
                p.Glow(s[0], s[1], 22f, _c[4], 0.5f * fl * die);
                p.Glow(s[0], s[1], 6f, PxColor.White, 0.35f * die);
            }

            _lights.Draw(p);
        }
    }
}
