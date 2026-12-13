using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 解离（上游 src/fx/spawn/disintegrate.js 移植）：角色聚光后白闪，自上而下整片剥脱——每个像素白热扬起，
    /// 随风化作冷却光粒。176×100、原点 (48,86)、时长 3.4s、30fps、地面底。
    /// 角色掩膜按前序（PxFreeze）内联近似：沿用 stockActor(2) 的 HERO2 24×38 位图与灰度阶梯。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxDisintegrate : IPxEffect
    {
        public const int FrameW = 176;
        public const int FrameH = 100;
        public const int FrameOx = 48;
        public const int FrameOy = 86;
        public const float Duration = 3.4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("disintegrate", "解离",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float FLASH = 0.42f, WHITE_T = 0.07f, P0 = FLASH + WHITE_T;
        private const float PEEL = 1.2f, CORE_Y = -20f, W = 1f;
        private const int Wd = PxSpawnLib.MaskW, Hd = PxSpawnLib.MaskH;

        private sealed class Mote
        {
            public float X, Y, VX, VY, Life, Max, Lift, Seed;
            public uint Col;
            public int Kind;
            public uint[] Cool;
            public bool Own, Rest;
        }

        private readonly uint[] _C, _A;
        private readonly PxSpawnLib.BodyPixel[] _body;
        private readonly PxSpawnLib.BodyPixel[,] _grid;
        private readonly List<PxSpawnLib.BodyPixel> _rim;
        private readonly List<Mote> _motes = new List<Mote>();
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxMath.Rng _r;
        private float _t;
        private bool _flashed;

        public PxDisintegrate() : this(null, 5) { }

        public PxDisintegrate(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#120a26"), PxColor.Hex("#2a1658"), PxColor.Hex("#3d2f9c"), PxColor.Hex("#3f68d4"),
                PxColor.Hex("#3fa8ec"), PxColor.Hex("#86e0ff"), PxColor.Hex("#d6f8ff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            var acc = new[]
            {
                PxColor.Hex("#7a3ae4"), PxColor.Hex("#b682ff"), PxColor.Hex("#ecd2ff")
            };
            _A = PxColor.Fit(acc, 3);
            _r = new PxMath.Rng(seed);
            var list = PxSpawnLib.BuildBody(_C);
            _body = list.ToArray();
            _rim = PxSpawnLib.BuildRim(list);
            _grid = new PxSpawnLib.BodyPixel[Hd, Wd];
            foreach (var b in _body)
            {
                float u = b.Y / (float)Hd;
                b.Key = u + 0.14f * (PxMath.Rand(b.Mx, b.My, 3) - 0.5f)
                    + 0.05f * PxMath.Noise(b.Mx * 0.45f, 7) - (b.Edge ? 0.03f : 0f);
                b.Gone = false;
                _grid[b.My, b.Mx] = b;
            }
            _ps = new PxParticles(seed, ground: null,
                sparks: new[] { _C[7], _C[6], _C[5], _C[3] });
            _lights = new PxLights();
        }

        private static float InOutSine(float x) { return -(float)Math.Cos(Math.PI * PxMath.Clamp(x)) * 0.5f + 0.5f; }

        private float Front(float t) { return -0.06f + 1.14f * InOutSine((t - P0) / PEEL); }
        private float Gust(float t) { return 0.7f + 0.5f * (PxMath.Noise(t * 1.6f, 11) * 0.5f + 0.5f); }

        private void LetGo(PxSpawnLib.BodyPixel b)
        {
            b.Gone = true;
            bool lo = b.Y > -9f && _r.Chance(0.22f);
            int kind = lo ? 2 : _r.Chance(0.42f) ? 1 : _r.Chance(0.07f) ? 3 : 0;
            if (kind == 3)
            {
                _ps.Spawn(PxKind.Star, b.X, b.Y, _r.Range(-6, 14) * W, _r.Range(-26, -8),
                    _r.Range(0.6f, 1.1f), _r.Chance(0.5f) ? _C[6] : PxColor.White, _r.Range(1, 2.2f));
                return;
            }
            float life = kind == 2 ? _r.Range(0.7f, 1.2f) : kind == 1 ? _r.Range(0.25f, 0.5f) : _r.Range(0.9f, 1.7f);
            float outV = (b.X + 0.5f) * _r.Range(2, 6);
            var cool = new[]
            {
                new[] { _C[6], _C[5], _C[5], _C[4] },
                new[] { _A[2], _A[1], _A[1], _A[0] },
                new[] { PxColor.White, _C[6], _C[5], _C[5] }
            }[_r.Chance(0.3f) ? 1 : _r.Chance(0.3f) ? 2 : 0];
            _motes.Add(new Mote
            {
                X = b.X + 0.5f, Y = b.Y + 0.5f,
                VX = (outV + _r.Range(-6, 16)) * (kind == 2 ? 0.4f : 1f),
                VY = kind == 2 ? _r.Range(-30, -8) : _r.Range(-46, -8),
                Life = life, Max = life, Col = b.Col, Kind = kind, Lift = _r.Range(0.4f, 1.4f),
                Cool = cool, Own = _r.Chance(0.2f), Rest = false, Seed = _r.Range(0, 100)
            });
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t < FLASH - 0.05f && _r.Chance(0.55f))
            {
                float a = _r.Range(0, PxMath.TAU), D = _r.Range(22, 44), T = _r.Range(0.16f, 0.26f);
                float v = (D * 3f) / ((float)Math.Exp(3f * T) - 1f);
                float x = (float)Math.Cos(a) * D;
                float y = Math.Min(CORE_Y + (float)Math.Sin(a) * D * 0.9f, -3f);
                float l = Math.Max(1f, (float)Math.Sqrt(x * x + (y - CORE_Y) * (y - CORE_Y)));
                _ps.Spawn(PxKind.Streak, x, y, (-x / l) * v, ((CORE_Y - y) / l) * v, T,
                    _r.Chance(0.5f) ? _C[6] : _C[5]);
            }
            if (!_flashed && _t >= FLASH)
            {
                _flashed = true;
                _lights.Add(0, CORE_Y, 64, _C[4], 0.85f, 0.6f);
                _lights.Add(0, CORE_Y, 30, PxColor.White, 0.8f, 0.14f);
                for (int i = 0; i < 14; i++)
                {
                    float a = _r.Range(0, PxMath.TAU), sp = _r.Range(50, 150);
                    _ps.Spawn(PxKind.Star, _r.Range(-6, 6), CORE_Y + _r.Range(-10, 10),
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.7f - 25,
                        _r.Range(0.35f, 0.8f), _r.Pick(new[] { PxColor.White, _C[6], _C[5] }), _r.Range(0.6f, 1.8f));
                }
            }
            if (_t >= P0)
            {
                float f = Front(_t);
                foreach (var b in _body) if (!b.Gone && b.Key < f) LetGo(b);
            }
            float g = Gust(_t) * (1f - 0.55f * PxMath.Smooth(P0 + PEEL, P0 + PEEL + 1.2f, _t));
            for (int i = _motes.Count - 1; i >= 0; i--)
            {
                var m = _motes[i];
                if ((m.Life -= dt) <= 0f) { _motes.RemoveAt(i); continue; }
                if (m.Kind == 2)
                {
                    if (m.Rest) continue;
                    m.VX += (W * 30f * g - m.VX * 1.2f) * dt;
                    m.VY += 260f * dt - m.VY * 1.2f * dt;
                    m.X += m.VX * dt;
                    float ny = m.Y + m.VY * dt;
                    if (m.VY > 0f && ny >= -0.5f)
                    {
                        if (m.VY > 50f) { m.VY *= -0.35f; m.VX *= 0.6f; m.Y = -0.6f; }
                        else { m.Rest = true; m.Y = -0.5f; }
                    }
                    else m.Y = ny;
                    continue;
                }
                float age = m.Max - m.Life, k = Math.Min(1f, age / 0.15f);
                float fx = W * (100f * g + 30f * PxMath.Noise2(m.X * 0.07f, m.Y * 0.07f - _t * 0.8f, 3)) * k;
                float fy = (-30f * m.Lift + 42f * PxMath.Noise2(m.X * 0.06f + 40, m.Y * 0.06f - _t * 1.1f, 5)) * k;
                float drag = m.Kind == 1 ? 3f : 1.5f;
                m.VX += (fx - m.VX * drag) * dt;
                m.VY += (fy - m.VY * drag) * dt;
                m.X += m.VX * dt;
                m.Y += m.VY * dt;
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float k = (_t - FLASH) / 0.5f;
            if (k > 0f && k < 1f)
                PxSim.Band(p, 0, 0, 6f + 30f * PxMath.OutCubic(k), 0.18f,
                    Math.Max(1f, 3.5f * (1f - k)), 1.15f - k, _C, g => Math.Sin(g) < 0f, k < 0.12f);
            float pool = PxMath.Smooth(0.1f, FLASH, _t) * (1f - PxMath.Smooth(P0 + PEEL * 0.8f, P0 + PEEL + 0.6f, _t));
            if (pool > 0f) p.Glow(0, -1, 30, _C[4], 0.22f * pool);
        }

        public void Draw(PxPainter p)
        {
            float f = Front(_t);
            if (_t < FLASH)
            {
                float k = _t / FLASH;
                int fr = (int)Math.Floor(_t * 30);
                foreach (var c in _rim)
                {
                    float h = PxMath.Rand(c.Mx * 61 + c.My, fr, 7);
                    if (h < 0.12f + 0.62f * k * k)
                        p.Px(c.X, c.Y, k > 0.72f && PxMath.Rand(c.Mx, c.My, fr) < 0.5f ? PxColor.White : h < 0.2f ? _C[6] : _C[5]);
                }
                p.Glow(0, CORE_Y, 26, _C[4], 0.42f * k);
                p.Glow(0, CORE_Y, 12, _C[6], 0.25f * k * k);
            }
            if (_t >= FLASH - 0.1f)
            {
                float shake = _t < FLASH ? ((int)Math.Floor(_t * 60) % 2 != 0 ? 1 : -1) * 0.6f : 0f;
                bool white = _t >= FLASH && _t < P0;
                foreach (var b in _body)
                {
                    if (b.Gone) continue;
                    uint c;
                    if (white) c = b.Edge ? _C[6] : PxColor.White;
                    else if (_t < FLASH) c = b.Edge ? PxColor.Mix(b.Col, _C[6], 0.7f) : PxColor.Mix(b.Col, _C[5], 0.25f);
                    else
                    {
                        float d = b.Key - f;
                        bool above = !PxSpawnLib.On(b.Mx, b.My - 1) || (_grid[b.My - 1, b.Mx] != null && _grid[b.My - 1, b.Mx].Gone);
                        c = above && d < 0.06f ? PxColor.White
                            : d < 0.03f ? PxColor.Mix(b.Col, _C[6], 0.7f)
                            : d < 0.1f ? PxColor.Mix(b.Col, _C[5], 0.4f)
                            : b.Edge ? PxColor.Mix(b.Col, _C[5], 0.5f) : PxColor.Mix(b.Col, _C[4], 0.16f);
                    }
                    p.Px(b.X + shake, b.Y, c);
                }
                if (white)
                {
                    p.Glow(0, CORE_Y, 34, _C[5], 0.7f);
                    PxSim.Sparkle(p, 0, CORE_Y - 3, 9, _C[6], _C[4], 0.5f);
                }
            }
            if (_t >= P0 && f < 1.05f)
            {
                float fy = 0f + PxMath.Clamp(f) * Hd;
                float k = 1f - PxMath.Smooth(0.85f, 1.05f, f);
                p.GlowLine(-10, fy, 10, fy, 8, _C[5], 0.32f * k);
                p.Glow(0, fy, 22, _C[4], 0.2f * k);
            }
            float kr = (_t - FLASH) / 0.5f;
            if (kr > 0f && kr < 1f)
                PxSim.Band(p, 0, 0, 6f + 30f * PxMath.OutCubic(kr), 0.18f,
                    Math.Max(1f, 3.5f * (1f - kr)), 1.15f - kr, _C, g => Math.Sin(g) >= 0f, kr < 0.12f);

            foreach (var m in _motes)
            {
                float age = m.Max - m.Life, k2 = m.Life / m.Max, a = k2 < 0.35f ? k2 / 0.35f : 1f;
                uint c;
                if (age < 0.034f) c = PxColor.Mix(m.Col, PxColor.White, 0.55f);
                else if (age < 0.06f) c = PxColor.White;
                else if (age < 0.15f) c = m.Cool[0];
                else
                {
                    float u = (age - 0.15f) / Math.Max(0.05f, m.Max - 0.15f);
                    uint cc = m.Cool[1 + Math.Min(2, (int)Math.Floor(u * 3))];
                    c = m.Own && u < 0.5f ? PxColor.Mix(m.Col, cc, 0.55f) : cc;
                    if (m.Kind == 0 && (float)Math.Sin(_t * 21 + m.Seed) > 0.8f) c = m.Cool[0];
                }
                if (m.Kind == 2)
                {
                    p.Dot(m.X, m.Y, c, a);
                    p.Glow(m.X, m.Y, 3, _C[5], 0.3f * k2);
                    continue;
                }
                float sp = (float)Math.Sqrt(m.VX * m.VX + m.VY * m.VY);
                float ux = m.VX / (sp == 0f ? 1f : sp), uy = m.VY / (sp == 0f ? 1f : sp);
                if (sp > 30f && m.Kind == 0) p.Dot(m.X - ux * 1.2f, m.Y - uy * 1.2f, PxColor.Scale(c, 0.6f), a * 0.85f);
                if (sp > 85f && m.Kind == 0) p.Dot(m.X - ux * 2.4f, m.Y - uy * 2.4f, PxColor.Scale(c, 0.4f), a * 0.6f);
                p.Dot(m.X, m.Y, c, a);
                if (k2 > 0.15f) p.Glow(m.X, m.Y, 2.5f, c, (m.Kind == 1 ? 0.16f : 0.11f) * k2);
            }
            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
