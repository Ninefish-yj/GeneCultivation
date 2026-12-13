using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 惊叹号（上游 src/fx/ui/exclamation.js 的移植）：! 从头顶弹簧弹出，上冲拉伸、落地压扁、
    /// 抖动后白闪爆开；两侧惊吓短线两次弹出。上游此处含 actor 骨骼层，本移植仅画特效层。
    /// 84×104、原点 (42,92)、时长 1.4s、地面背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxExclamation : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("exclamation", "惊叹号",
            84, 104, 42, 92, 1.4f, 30, "ground");

        private static readonly uint[] DefaultPal =
        {
            PxColor.Hex("#2a1405"), PxColor.Hex("#6a2e06"), PxColor.Hex("#b85a0a"), PxColor.Hex("#f08c14"),
            PxColor.Hex("#ffc23a"), PxColor.Hex("#ffe580"), PxColor.Hex("#fff6c8"), PxColor.Hex("#ffffff")
        };

        private const float Head = -40f, Rest = -45f, Pop = 1.1f;

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;

        private float _y, _vy, _sq;
        private bool _landed, _popped, _sprung;
        private float _t;

        public PxExclamation(uint[] palette = null, int seed = 3)
        {
            _c = PxColor.Fit(palette ?? DefaultPal, 8);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, null, new[] { _c[7], _c[6], _c[5], _c[3] });
            _lights = new PxLights();
            _y = Head; _vy = -420f;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t < Pop)
            {
                _vy += (-(_y - Rest) * 900f - _vy * 14f) * dt;
                _y += _vy * dt;
                if (!_landed && _vy > 0f) { _landed = true; _sq = 1f; }
            }
            _sq = Math.Max(0f, _sq - dt / 0.12f);
            if (!_sprung && _t >= 0.04f)
            {
                _sprung = true;
                _lights.Add(0f, Head - 4f, 26f, _c[5], 0.6f, 0.25f);
                for (int i = 0; i < 8; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1.3f, 1.3f);
                    float sp = _r.Range(40f, 90f);
                    _ps.Spawn(PxKind.Star, _r.Range(-4f, 4f), Head - 2f, (float)Math.Cos(a) * sp,
                        (float)Math.Sin(a) * sp, _r.Range(0.2f, 0.4f),
                        _r.Pick(new[] { _c[7], _c[6], _c[5] }), i % 3 != 0 ? 0.6f : 1.3f);
                }
            }
            if (!_popped && _t >= Pop + 0.05f)
            {
                _popped = true;
                _lights.Add(0f, Rest - 13f, 28f, _c[5], 0.5f, 0.2f);
                for (int i = 0; i < 7; i++)
                {
                    float a = (i / 7f) * PxMath.TAU + _r.Range(-0.2f, 0.2f);
                    float sp = _r.Range(30f, 60f);
                    _ps.Spawn(PxKind.Star, (float)Math.Cos(a) * 5f, Rest - 13f + (float)Math.Sin(a) * 9f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        Math.Min(_r.Range(0.2f, 0.35f), Meta.Duration - 0.05f - _t),
                        _r.Pick(new[] { _c[7], _c[6], _c[5] }), i % 3 != 0 ? 0.6f : 1.4f);
                }
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        // 感叹号本体：上窄下宽的竖条 + 圆点，绕底部支点按 sx/sy 拉伸与倾斜
        private void Bang(PxPainter p, float x, float y, float sx, float sy, float a, bool white)
        {
            float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
            Func<float, float> hw = V => 2.3f + (-V - 10f) * 0.09f;
            bool inBar(float U, float V) => V > -24f && V < -9.5f && Math.Abs(U) < hw(V);
            bool inDot(float U, float V) => (float)Math.Sqrt(U * U + (V + 3.6f) * (V + 3.6f)) < 3.3f;
            bool inside(float U, float V) => inBar(U, V) || inDot(U, V);

            p.Shade(x - 16f, y - 34f, x + 16f, y + 6f, (px, py, o) =>
            {
                float dx = px - x, dy = py - y;
                float u = (dx * ca + dy * sa) / sx, v = (-dx * sa + dy * ca) / sy;
                float ex = 1f / sx, ey = 1f / sy;
                if (!inside(u, v))
                {
                    if (inside(u - ex, v) || inside(u + ex, v) || inside(u, v - ey) || inside(u, v + ey))
                        o.C = _c[0];
                    return;
                }
                if (white) { o.C = PxColor.White; return; }
                if (inDot(u, v))
                {
                    if ((float)Math.Sqrt((u + 1.2f) * (u + 1.2f) + (v + 4.8f) * (v + 4.8f)) < 1.2f) o.C = PxColor.White;
                    else if (u + v + 3.6f < -0.5f) o.C = _c[6];
                    else if (u + v + 3.6f < 1.5f) o.C = _c[5];
                    else o.C = _c[4];
                    return;
                }
                float w = hw(v), q = (u + w) / (2f * w);
                if (q < 0.28f) o.C = v < -20f ? PxColor.White : _c[7];
                else if (q > 0.74f) o.C = _c[4];
                else o.C = v < -18f ? _c[6] : v < -13f ? _c[5] : _c[5];
            });
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            // 惊吓短线：弹簧一记、第二记，左右各三枝
            foreach (var beat in new[] { new[] { 0.04f, 6f }, new[] { 0.48f, 4.5f } })
            {
                float u = (_t - beat[0]) / 0.24f;
                if (u <= 0f || u >= 1f) continue;
                for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 3; i++)
                {
                    float a = -(float)Math.PI / 2f + s * (0.55f + i * 0.42f);
                    float r0 = 14f + 7f * PxMath.OutCubic(u);
                    float L = beat[1] * (float)Math.Sin(u * Math.PI) * (i == 1 ? 1f : 0.75f);
                    if (L < 0.8f) continue;
                    float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
                    p.Line(ca * r0, Rest - 13f + sa * r0, ca * (r0 + L), Rest - 13f + sa * (r0 + L),
                        q => q < 0.5f ? PxColor.White : _c[5]);
                }
            }

            float pu = (_t - Pop) / 0.06f;
            if (pu < 1f)
            {
                float speed = Math.Min(1f, Math.Abs(_vy) / 420f);
                float up = _vy < 0f ? speed : 0f;
                float sx = 1f - 0.3f * up + 0.3f * _sq;
                float sy = 1f + 0.45f * up - 0.28f * _sq;
                if (_t < 0.05f) { sx *= _t / 0.05f; sy *= _t / 0.05f; }
                if (pu > 0f) { sx = sy = 1f + 0.3f * pu; }
                float wob = 0.28f * (float)Math.Exp(-_t * 4f) * (float)Math.Sin(_t * 26f);
                bool white = _t < 0.06f || pu > 0f;
                if (sx > 0.1f) Bang(p, 0f, _y, sx, sy, wob, white);
                p.Glow(0f, _y - 13f, 20f, _c[5], 0.35f + (white ? 0.3f : 0f));
                if (_t > 0.6f && _t < 0.85f)
                    PxSim.Sparkle(p, -3f, _y - 22f, 3.5f * (float)Math.Sin(((_t - 0.6f) / 0.25f) * Math.PI),
                        _c[7], _c[6], 0.4f);
            }
            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
