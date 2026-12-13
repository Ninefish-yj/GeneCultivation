using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 魔法飞弹（上游 projectiles/magic-missile）：魔素在手掌高度聚成奥术法球，飘忽着拖出扭转的光带飞向目标，
    /// 最后炸成一颗光星。208×112、原点 (24,104)、时长 1.9s 一次性、地面背景。
    /// 聚灵魔素、星粒与爆发星芒的配方改编自 Sprite Fusion 的开源能量弹
    /// （https://www.spritefusion.com/pixel-art-vfx/energy），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxMagicMissile : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("magic-missile", "魔法飞弹", 208, 112, 24, 104, 1.9f, 30, "ground");

        private const float Charge = 0.2f, Fly = 0.62f;
        private const float Height = 26f, Reach = 112f;
        private const int Seed = 6;

        private sealed class Trail { public float X, Y, T; }

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Trail> _trail = new List<Trail>();
        private bool _burst;
        private float _t;

        public PxMagicMissile()
        {
            _c = PxColor.Fit(new[]
            {
                PxColor.Hex("#140a26"), PxColor.Hex("#2b1252"), PxColor.Hex("#481c88"), PxColor.Hex("#6b2cc0"),
                PxColor.Hex("#9a48ec"), PxColor.Hex("#c684ff"), PxColor.Hex("#ecc8ff"), PxColor.White
            }, 8);
            _r = new PxMath.Rng(Seed);
            _ps = new PxParticles(Seed, x => 0f, new[] { PxColor.White, _c[6], _c[5], _c[4] });
        }

        private static float InOutSine(float u) { return -(float)(Math.Cos(Math.PI * u) - 1.0) / 2f; }

        private float[] Pos(float u)
        {
            return new[]
            {
                Reach * InOutSine(u) + (float)Math.Sin(u * Math.PI) * 6f,
                -Height + (float)Math.Sin(u * PxMath.TAU * 1.5) * 9f * (float)Math.Sin(u * Math.PI)
            };
        }

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;
            if (t < Charge)
            {
                // 魔素旋回掌心
                if (_r.Chance(0.8f))
                {
                    float a = _r.Range(0f, PxMath.TAU), d = _r.Range(12f, 26f), sp = d / 0.14f;
                    _ps.Spawn(PxKind.Mote, (float)Math.Cos(a) * d, -Height + (float)Math.Sin(a) * d,
                        -(float)Math.Cos(a) * sp - (float)Math.Sin(a) * sp * 0.5f,
                        -(float)Math.Sin(a) * sp + (float)Math.Cos(a) * sp * 0.5f,
                        0.14f, _r.Pick(new[] { _c[5], _c[6], PxColor.White }), 0.8f);
                }
            }
            else if (t < Charge + Fly)
            {
                float u = (t - Charge) / Fly;
                var p = Pos(u);
                _trail.Add(new Trail { X = p[0], Y = p[1], T = t });
                if (_r.Chance(0.6f))
                    _ps.Spawn(PxKind.Mote, p[0], p[1], _r.Range(-50f, 50f), _r.Range(-50f, 50f),
                        _r.Range(0.2f, 0.4f), _r.Pick(new[] { _c[4], _c[5], _c[6] }), 0.7f);
                if (_r.Chance(0.25f))
                    _ps.Spawn(PxKind.Star, p[0] + _r.Range(-3f, 3f), p[1] + _r.Range(-3f, 3f),
                        _r.Range(-10f, 10f), _r.Range(-10f, 10f), _r.Range(0.25f, 0.5f), _c[6], _r.Range(0.6f, 1.6f));
            }
            else if (!_burst)
            {
                _burst = true;
                float y = -Height;
                _lights.Add(Reach, y, 52f, _c[4], 0.95f, 0.55f);
                _lights.Add(Reach, y, 22f, PxColor.White, 0.8f, 0.12f);
                for (int i = 0; i < 26; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(60f, 150f) * (1f - 0.65f * Math.Max(0f, (float)Math.Sin(a)));
                    _ps.Spawn(i % 3 != 0 ? PxKind.Mote : PxKind.Star, Reach, y,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(0.25f, 0.45f), _r.Pick(new[] { _c[5], _c[6], PxColor.White }), _r.Range(0.8f, 1.8f));
                }
                for (int i = 0; i < 18; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(110f, 240f) * (1f - 0.5f * Math.Max(0f, (float)Math.Sin(a)));
                    _ps.Spawn(PxKind.Spark, Reach, y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 30f, _r.Range(0.12f, 0.3f));
                }
                for (int i = 0; i < 14; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), d = _r.Range(4f, 22f);
                    _ps.Spawn(PxKind.Star, Reach + (float)Math.Cos(a) * d, y + (float)Math.Sin(a) * d * 0.8f,
                        0f, -_r.Range(2f, 8f), _r.Range(0.5f, 1.1f),
                        _r.Pick(new[] { _c[6], PxColor.White, _c[5] }), _r.Range(0.8f, 2.6f), _r.Range(0.05f, 0.45f));
                }
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float now = _t;
            // 光带：扭着拖在法球后面，亮面与暗背轮流翻出，从尾梢淡出
            for (int i = 1; i < _trail.Count; i++)
            {
                var a = _trail[i - 1];
                var b = _trail[i];
                if (now - b.T >= 0.32f) continue;
                float dx = b.X - a.X, dy = b.Y - a.Y, l = (float)Math.Sqrt(dx * dx + dy * dy);
                if (l < 1e-4f) l = 1f;
                float nx = -dy / l, ny = dx / l;
                for (float f = 0f; f < 1f; f += 0.5f / l)
                {
                    float tt = a.T + (b.T - a.T) * f;
                    float k = 1f - (now - tt) / 0.32f;
                    float tw = (float)Math.Sin(tt * 26f);
                    float w = 3.2f * k * Math.Abs(tw) + 0.4f;
                    bool face = tw > 0f;
                    float x = a.X + dx * f, y = a.Y + dy * f;
                    for (float s = -w; s <= w; s += 0.5f)
                    {
                        bool edge = Math.Abs(s) > w - 0.8f;
                        uint c = face ? (edge ? _c[6] : k > 0.6f ? _c[5] : _c[4]) : (edge ? _c[4] : _c[2]);
                        p.Dot(x + nx * s, y + ny * s, c, k > 0.35f ? 1f : k / 0.35f);
                    }
                }
                if (i % 3 == 0) p.Glow(b.X, b.Y, 6f, _c[4], 0.25f * (1f - (now - b.T) / 0.32f));
            }
            _ps.Draw(p);

            // 法球：聚在掌心时鼓起，飞行时白心、一圈光绕着转
            if (_t < Charge + Fly)
            {
                float k = _t < Charge ? _t / Charge : 1f;
                float x, y;
                if (_t < Charge) { x = 0f; y = -Height; }
                else { var pp = Pos((_t - Charge) / Fly); x = pp[0]; y = pp[1]; }
                float r = 1f + 3f * PxMath.OutBack(k);
                p.Circle(x, y, r + 1.4f, _c[3]);
                p.Circle(x, y, r + 0.4f, _c[5]);
                p.Circle(x - 0.4f, y - 0.4f, r * 0.55f, PxColor.White);
                for (int i = 0; i < 3; i++)
                {
                    float a = _t * 14f + i * PxMath.TAU / 3f;
                    p.Px(x + (float)Math.Cos(a) * (r + 3f), y + (float)Math.Sin(a) * (r + 3f) * 0.6f,
                        i != 0 ? _c[6] : PxColor.White);
                }
                p.Glow(x, y, 20f, _c[4], 0.65f * k);
                p.Glow(x, y, 7f, _c[6], 0.5f * k);
            }

            // 爆发：星芒与一圈光打开收淡
            float q = _t - Charge - Fly;
            if (q >= 0f && q < 0.5f)
            {
                float e = q / 0.5f;
                if (e < 0.5f) PxSim.Flare(p, Reach, -Height, 26f * (float)Math.Pow(1f - e * 2f, 1.2) + 2f, 1f - e * 2f, _c);
                if (e < 0.12f) p.Circle(Reach, -Height, 6f * (1f - e / 0.12f) + 1f, PxColor.White);
                PxArt.Ring(p, Reach, -Height, 4f + 20f * PxMath.OutCubic(e), Math.Max(1f, 2.5f * (1f - e)),
                    e < 0.3f ? _c[6] : _c[5], Math.Min(1f, (1f - e) * 1.5f));
                if (e < 0.4f) PxSim.Sparkle(p, Reach, -Height, 7f * (1f - e / 0.4f), _c[6], _c[4], 0.6f * (1f - e / 0.4f));
            }
            _lights.Draw(p);
        }
    }
}
