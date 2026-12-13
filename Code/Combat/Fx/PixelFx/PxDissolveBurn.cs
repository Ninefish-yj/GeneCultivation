using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃解（上游 src/fx/spawn/dissolve-burn.js 移植）：余烬缝隙从脚点燃并向上攀爬，缝上身体焦冒烟熏，
    /// 缝下只剩落灰、余烬与烟。96×112、原点 (48,100)、时长 3.6s、30fps、地面底。
    /// 角色掩膜按前序（PxFreeze）内联近似：沿用 stockActor(2) 的 HERO2 24×38 位图与灰度阶梯。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxDissolveBurn : IPxEffect
    {
        public const int FrameW = 96;
        public const int FrameH = 112;
        public const int FrameOx = 48;
        public const int FrameOy = 100;
        public const float Duration = 3.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("dissolve-burn", "燃解",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float IGNITE = 0.15f, BURN = 1.9f;
        private const int Wd = PxSpawnLib.MaskW, Hd = PxSpawnLib.MaskH;
        private static readonly uint[] CHAR =
        {
            PxColor.Hex("#100908"), PxColor.Hex("#22130e"), PxColor.Hex("#3a2016")
        };

        private sealed class FlameTongue { public float X, H, S; }

        private readonly uint[] _C, _A;
        private readonly PxSpawnLib.BodyPixel[] _body;
        private readonly FlameTongue[] _tongues;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxMath.Rng _r;
        private float _t;

        public PxDissolveBurn() : this(null, 16) { }

        public PxDissolveBurn(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#2a0e08"), PxColor.Hex("#5a1a0c"), PxColor.Hex("#a8320f"), PxColor.Hex("#e8601a"),
                PxColor.Hex("#ff9a2e"), PxColor.Hex("#ffd25a"), PxColor.Hex("#fff3c0"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            var ash = new[] { PxColor.Hex("#2a2428"), PxColor.Hex("#4a4248"), PxColor.Hex("#6e6670") };
            _A = PxColor.Fit(ash, 3);
            _r = new PxMath.Rng(seed);
            var list = PxSpawnLib.BuildBody(_C);
            _body = list.ToArray();
            foreach (var b in _body)
            {
                b.Key = (Hd - 1 - b.My) / (float)Hd + 0.08f * (PxMath.Rand(b.Mx, b.My, 3) - 0.5f)
                    + 0.06f * PxMath.Noise(b.Mx * 0.35f, 4) - (b.Edge ? 0.02f : 0f);
                b.Gone = false;
            }
            _tongues = new FlameTongue[6];
            for (int i = 0; i < 6; i++)
                _tongues[i] = new FlameTongue
                {
                    X = -9f + i * 3.6f + PxMath.Rand(i, 1) * 1.5f,
                    H = 6f + PxMath.Rand(i, 2) * 6f,
                    S = i * 13
                };
            _ps = new PxParticles(seed, ground: null,
                sparks: new[] { _C[6], _C[5], _C[4], _C[3] });
            _lights = new PxLights();
        }

        private static float InOutSine(float x) { return -(float)Math.Cos(Math.PI * PxMath.Clamp(x)) * 0.5f + 0.5f; }
        private float Front(float t) { return -0.04f + 1.1f * InOutSine((t - IGNITE) / BURN); }
        private float Left(float a, float b) { return Math.Max(0.05f, Math.Min(_r.Range(a, b), Duration - 0.1f - _t)); }

        private void DrawTongue(PxPainter p, float x, float y, float h, int n)
        {
            var layers = new (float lw, float lh, uint c)[]
            {
                (1f, 1f, _C[3]), (0.7f, 0.8f, _C[4]), (0.45f, 0.6f, _C[5]), (0.25f, 0.35f, _C[6])
            };
            foreach (var (lw, lh, c) in layers)
            {
                float Hh = h * lh;
                for (int r = 0; r <= Hh; r++)
                {
                    float u = r / Math.Max(1f, Hh);
                    float half = 1.8f * lw * (float)Math.Pow(1 - u, 0.9) + PxMath.Noise(_t * 9 + r * 0.5f, n) * 0.4f;
                    float cxr = x + PxMath.Noise(_t * 4 + r * 0.25f, n + 7) * u * 1.6f;
                    if (half < 0.3f) continue;
                    for (int px = (int)Math.Round(cxr - half); px <= (int)Math.Round(cxr + half); px++)
                        p.Px(px, (int)Math.Round(y - r), c);
                }
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            float f = Front(_t);
            foreach (var b in _body)
            {
                if (b.Gone || b.Key >= f) continue;
                b.Gone = true;
                float r = _r.Next();
                if (r < 0.2f)
                {
                    if (b.Y > -7f)
                        _ps.Spawn(PxKind.Grit, b.X, b.Y, _r.Range(-12, 12), _r.Range(-20, 0), Left(0.6f, 1.2f), _r.Pick(_A), 1f);
                    else
                        _ps.Spawn(PxKind.Flake, b.X, b.Y, _r.Range(-10, 10), _r.Range(-8, 4),
                            Left(0.5f, Math.Min(1.5f, -b.Y / 18f)), _r.Pick(_A), _r.Chance(0.2f) ? 1.4f : 1f);
                }
                else if (r < 0.32f)
                    _ps.Spawn(PxKind.Ember, b.X, b.Y, _r.Range(-12, 12), -_r.Range(15, 45), Left(0.6f, 1.4f), _C[5], _r.Range(1, 1.6f));
                else if (r < 0.46f)
                    _ps.Spawn(PxKind.Fire, b.X, b.Y, _r.Range(-6, 6), -_r.Range(14, 30), _r.Range(0.2f, 0.42f),
                        0u, _r.Range(1.2f, 2.2f), 0f, _r.Chance(0.5f) ? PxFlag.Smokes : PxFlag.None);
                else if (r < 0.5f)
                    _ps.Spawn(PxKind.Smoke, b.X, b.Y - 2, _r.Range(-5, 5), -_r.Range(14, 26), Left(1.2f, 2f),
                        PxColor.Mix(_A[1], _C[1], 0.3f), _r.Range(2, 3.4f));
            }
            if (_t >= IGNITE && _t - dt < IGNITE)
            {
                _lights.Add(0, -4, 34, _C[4], 0.8f, 0.4f);
                for (int i = 0; i < 10; i++)
                    _ps.Spawn(PxKind.Spark, _r.Range(-8, 8), -1, _r.Range(-80, 80), -_r.Range(40, 150), _r.Range(0.2f, 0.5f));
            }
            if (f > 0f && f < 1.02f)
            {
                float fy = 0f + (1f - PxMath.Clamp(f)) * Hd;
                if (_r.Chance(0.34f))
                    _ps.Spawn(PxKind.Smoke, _r.Range(-7, 7), fy - 5, _r.Range(-6, 6), -_r.Range(16, 30),
                        Left(1.4f, 2.4f), PxColor.Mix(_A[1], _C[3], 0.35f), _r.Range(2.6f, 4.2f));
                if (_r.Chance(0.5f))
                    _ps.Spawn(PxKind.Fire, _r.Range(-9, 9), fy, _r.Range(-6, 6), -_r.Range(18, 34),
                        _r.Range(0.18f, 0.36f), 0u, _r.Range(1.2f, 2.4f), 0f, _r.Chance(0.35f) ? PxFlag.Smokes : PxFlag.None);
                if (_r.Chance(0.15f))
                    _ps.Spawn(PxKind.Ember, _r.Range(-9, 9), fy, _r.Range(-15, 15), -_r.Range(30, 70), Left(0.8f, 1.6f), _C[5], 1.4f);
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float k = PxMath.Smooth(0, IGNITE + 0.2f, _t) * (1f - PxMath.Smooth(IGNITE + BURN * 0.6f, IGNITE + BURN + 0.4f, _t));
            if (k > 0f) p.Glow(0, -1, 30, _C[4], 0.3f * k);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float f = Front(_t);
            int fr = (int)Math.Floor(_t * 30);
            foreach (var b in _body)
            {
                if (b.Gone) continue;
                float d = b.Key - f;
                uint c;
                if (d < 0.025f) c = PxMath.Rand(b.Mx, b.My, fr) < 0.35f ? PxColor.White : _C[6];
                else if (d < 0.05f) c = PxMath.Rand(b.Mx, b.My, fr + 7) < 0.5f ? _C[5] : _C[4];
                else if (d < 0.11f) c = PxMath.Rand(b.Mx, b.My, 13) < 0.15f && PxMath.Rand(b.Mx, fr, 2) < 0.6f ? _C[3] : CHAR[d < 0.075f ? 0 : 1];
                else if (d < 0.16f) c = PxColor.Mix(b.Col, CHAR[2], 0.6f);
                else if (d < 0.26f) c = PxColor.Mix(b.Col, _C[2], 0.18f);
                else c = b.Col;
                p.Px(b.X, b.Y, c);
            }
            if (f > -0.02f && f < 1.05f)
            {
                float fy = 0f + (1f - PxMath.Clamp(f)) * Hd;
                float k = 1f - PxMath.Smooth(0.95f, 1.05f, f);
                foreach (var g in _tongues)
                {
                    int row = (int)Math.Round(fy);
                    int mx = (int)Math.Round(g.X);
                    if (!PxSpawnLib.On(mx, Math.Min(Hd - 1, Math.Max(0, row)))) continue;
                    float h = g.H * k * (0.6f + 0.6f * (PxMath.Noise(_t * 2.6f + g.S, (int)g.S) * 0.5f + 0.5f))
                        * PxMath.Smooth(-0.02f, 0.06f, f);
                    if (h >= 1f) DrawTongue(p, g.X, fy + 1, h, (int)g.S);
                }
                float fl = 0.85f + 0.15f * PxMath.Noise(_t * 11, 9);
                p.GlowLine(-11, fy, 11, fy, 9, _C[4], 0.45f * k);
                p.Glow(0, fy - 6, 56, _C[4], 0.38f * k * fl);
                p.Glow(0, fy - 2, 18, _C[5], 0.28f * k * fl);
            }
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
