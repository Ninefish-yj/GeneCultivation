using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 重生光束（上游 src/fx/spawn/respawn-beam.js 移植）：引导线落下，光柱轰到落点，扫描条从脚向上把角色逐行写回，
    /// 白热线冷却成本体颜色。128×150、原点 (64,136)、时长 2.5s、30fps、地面底。
    /// 角色掩膜按前序（PxFreeze）内联近似：沿用 stockActor(2) 的 HERO2 24×38 位图与灰度阶梯。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxRespawnBeam : IPxEffect
    {
        public const int FrameW = 128;
        public const int FrameH = 150;
        public const int FrameOx = 64;
        public const int FrameOy = 136;
        public const float Duration = 2.5f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("respawn-beam", "重生光束",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float SLAM = 0.32f, WRITE0 = SLAM + 0.08f, WRITE = 0.95f;
        private const float DONE = WRITE0 + WRITE, LIFT = DONE + 0.12f, DROP = 0.07f;
        private const float BW = 15f, TOPY = -136f;
        private const int W = PxSpawnLib.MaskW, H = PxSpawnLib.MaskH;

        private sealed class Strand { public float O, F, W; }

        private readonly uint[] _C;
        private readonly List<PxSpawnLib.BodyPixel> _body, _rim;
        private readonly Strand[] _strands;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxMath.Rng _r;
        private float _t;
        private bool _slammed, _finished;

        public PxRespawnBeam() : this(null, 12) { }

        public PxRespawnBeam(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#061e1b"), PxColor.Hex("#0c3e36"), PxColor.Hex("#136a5a"), PxColor.Hex("#1f9c80"),
                PxColor.Hex("#45d1a8"), PxColor.Hex("#a8f5d8"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 7);
            _r = new PxMath.Rng(seed);
            _body = PxSpawnLib.BuildBody(_C);
            _rim = PxSpawnLib.BuildRim(_body);
            _strands = new Strand[6];
            for (int i = 0; i < 6; i++)
                _strands[i] = new Strand
                {
                    O = PxMath.Rand(i, 1) * 1.6f - 0.8f,
                    F = 1f + PxMath.Rand(i, 2) * 3f,
                    W = PxMath.Rand(i, 3)
                };
            _ps = new PxParticles(seed, ground: null,
                sparks: new[] { PxColor.White, _C[5], _C[4], _C[3] });
            _lights = new PxLights();
        }

        private static float InOutSine(float x) { return -(float)Math.Cos(Math.PI * PxMath.Clamp(x)) * 0.5f + 0.5f; }
        private static float InCubic(float x) { x = PxMath.Clamp(x); return x * x * x; }

        private float ScanY(float t) { return -InOutSine((t - WRITE0) / WRITE) * (H + 2); }
        private float RowT(int my)
        {
            float c = PxMath.Clamp((H - my) / (H + 2f));
            return WRITE0 + WRITE * (float)Math.Acos(1f - 2f * c) / (float)Math.PI;
        }

        private float Width(float t)
        {
            if (t < SLAM - DROP) return 0f;
            if (t < SLAM) return BW * 0.6f;
            if (t < LIFT) return BW * (1f + 0.4f * (float)Math.Exp(-(t - SLAM) * 10f)) * (0.92f + 0.08f * (float)Math.Sin(t * 40f));
            return BW * (1f - PxMath.OutCubic(PxMath.Clamp((t - LIFT) / 0.3f)));
        }

        private float Bottom(float t)
        {
            if (t < LIFT) return 0f;
            return -150f * InCubic((t - LIFT) / 0.4f);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t < SLAM && _r.Chance(0.5f))
            {
                float s = _r.Sign(), D = _r.Range(18, 40), T = _r.Range(0.15f, 0.25f);
                float v = (D * 3f) / ((float)Math.Exp(3f * T) - 1f);
                _ps.Spawn(PxKind.Streak, s * D, -_r.Range(0, 3), -s * v, 0f, T,
                    _r.Chance(0.5f) ? _C[5] : _C[4]);
            }
            if (!_slammed && _t >= SLAM)
            {
                _slammed = true;
                _lights.Add(0, -28, 64, _C[4], 1f, 0.5f);
                _lights.Add(0, -52, 80, _C[5], 1.1f, 0.4f);
                _lights.Add(0, -9, 24, PxColor.White, 0.9f, 0.12f);
                for (int i = 0; i < 40; i++)
                {
                    float s = _r.Sign(), sp = _r.Range(60, 135);
                    _ps.Spawn(PxKind.Spark, s * _r.Range(0, 6), -1, s * sp, -_r.Range(20, 140), _r.Range(0.25f, 0.7f));
                }
                for (int i = 0; i < 12; i++)
                    _ps.Spawn(PxKind.Star, _r.Range(-BW, BW), -_r.Range(2, 40), _r.Range(-20, 20), -_r.Range(20, 70),
                        _r.Range(0.5f, 1f), _r.Pick(new[] { PxColor.White, _C[5] }), _r.Range(0.8f, 1.8f));
                for (int i = 0; i < 8; i++)
                {
                    float s = _r.Sign();
                    _ps.Spawn(PxKind.Dust, s * _r.Range(4, 10), -1, s * _r.Range(30, 80), -_r.Range(3, 10),
                        _r.Range(0.4f, 0.7f), _C[2], _r.Range(1.5f, 3f));
                }
            }
            if (_t > WRITE0 && _t < DONE && _r.Chance(0.45f))
            {
                float y = ScanY(_t), s = _r.Sign();
                _ps.Spawn(PxKind.Spark, s * _r.Range(6, 11), y, s * _r.Range(40, 140), _r.Range(-60, 10), _r.Range(0.15f, 0.35f));
            }
            if (_t > SLAM && _t < LIFT + 0.2f && _r.Chance(0.6f))
                _ps.Spawn(PxKind.Star, _r.Range(-1.3f, 1.3f) * BW, -_r.Range(0, 90), _r.Range(-6, 6), -_r.Range(30, 90),
                    _r.Range(0.4f, 0.9f), _r.Pick(new[] { PxColor.White, _C[5], _C[5], _C[4] }),
                    _r.Chance(0.3f) ? _r.Range(1, 1.8f) : 0.6f);
            if (!_finished && _t >= DONE)
            {
                _finished = true;
                _lights.Add(0, H / 2f, 40, _C[5], 0.7f, 0.3f);
                for (int i = 0; i < 14; i++)
                {
                    var c = _r.Pick(_rim.ToArray());
                    _ps.Spawn(PxKind.Star, c.X, c.Y, _r.Range(-25, 25), -_r.Range(10, 50),
                        _r.Range(0.4f, 0.9f), _r.Pick(new[] { PxColor.White, _C[5] }), _r.Range(0.8f, 1.8f));
                }
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float w = Width(_t), b = Bottom(_t);
            if (_t < SLAM)
            {
                float k = PxMath.Smooth(0, SLAM * 0.7f, _t) * (1f - PxMath.Smooth(SLAM - DROP, SLAM, _t) * 0.5f);
                for (int y = (int)TOPY; y < -1; y += 2)
                    p.Dot(0, y + (int)(_t * 60) % 2, _C[5], k * (0.35f + 0.65f * ((y - TOPY) / -TOPY)));
                PxSim.Band(p, 0, 0, 10f - 4f * k, 0.2f, 1f, k, _C, g => Math.Sin(g) < 0f);
                p.Glow(0, -2, 16, _C[4], 0.4f * k);
            }
            if (w <= 0.2f) return;
            float yEnd = _t < SLAM ? TOPY + (-1 - TOPY) * InCubic((_t - SLAM + DROP) / DROP) : -1 + b;
            float writing = PxMath.Smooth(WRITE0 - 0.05f, WRITE0 + 0.1f, _t) * (1f - PxMath.Smooth(DONE, LIFT, _t));
            float fill = 0.2f - 0.1f * writing;
            for (int y = (int)TOPY; y <= (int)yEnd; y++)
                for (int x = (int)Math.Floor(-w); x <= (int)Math.Ceiling(w); x++)
                {
                    float q = Math.Abs((x + 0.5f) / w);
                    if (q > 1f) continue;
                    if (q > 0.86f)
                    {
                        p.Dot(x, y, q > 0.94f && PxMath.Rand(x, y, (int)(_t * 30)) < 0.7f ? PxColor.White : _C[5], 1f);
                        continue;
                    }
                    float core = 1f - PxMath.Smooth(SLAM + 0.06f, WRITE0 + 0.08f, _t);
                    if (q < 0.7f * core)
                    {
                        bool hot = q < 0.35f * core;
                        foreach (var s in _strands)
                            if (Math.Abs((x + 0.5f) / w - s.O * 0.6f - 0.05f * (float)Math.Sin(_t * s.F * 3f + y * 0.05f)) < 0.04f) hot = false;
                        p.Px(x, y, hot ? PxColor.White : q < 0.5f * core ? _C[6] : _C[5]);
                        continue;
                    }
                    float a = fill * (1.2f - q);
                    uint c = _C[4];
                    foreach (var s in _strands)
                        if (Math.Abs((x + 0.5f) / w - s.O - 0.06f * (float)Math.Sin(_t * s.F + s.O * 7f)) < 0.045f + 0.03f * s.W)
                        { a = 0.55f - 0.25f * writing; c = _C[5]; }
                    p.Blend(x, y, c, a);
                }
            if (yEnd > TOPY + 24)
                foreach (var s in new[] { -1, 1 }) p.GlowLine(s * w, TOPY + 24, s * w, yEnd, 6, _C[4], 0.3f);
            p.Glow(0, -5, w * 1.5f + 6, _C[5], 0.45f);
        }

        public void Draw(PxPainter p)
        {
            float w = Width(_t);
            float sk = (_t - SLAM) / 0.45f;
            if (sk > 0f && sk < 1f)
            {
                float rx = 14f + 18f * PxMath.OutCubic(sk), ry = 3f + 1.5f * sk;
                p.Ellipse(0, 0.5f, rx, ry, d => d < 0.4f ? PxColor.White : d < 0.7f ? _C[6] : _C[5], (1f - sk) * 1.4f);
                p.Glow(0, -2, rx * 1.3f, _C[5], 0.5f * (1f - sk));
            }
            for (int i = 0; i < 2; i++)
            {
                float k = (_t - SLAM - 0.08f * i) / 0.5f;
                if (k > 0f && k < 1f)
                    PxSim.Band(p, 0, 0, 8f + (i == 1 ? 22f : 34f) * PxMath.OutCubic(k), 0.2f,
                        Math.Max(1f, 3f * (1f - k)), 1.15f - k, _C, g => true, k < 0.15f);
            }
            if (_t >= WRITE0 && _t < DONE + 0.05f)
            {
                int fr = (int)Math.Floor(_t * 30);
                foreach (var b in _body)
                {
                    float t0 = RowT(b.My), age = _t - t0;
                    if (age < 0) continue;
                    int glitch = age < 0.12f && PxMath.Rand(b.My, fr, 9) < 0.3f
                        ? (PxMath.Rand(b.My, fr, 4) < 0.5f ? -2 : 2) : 0;
                    uint c = age < 0.05f ? PxColor.White : age < 0.14f ? _C[5]
                        : age < 0.3f ? PxColor.Mix(b.Col, _C[5], 0.5f * (1f - (age - 0.14f) / 0.16f)) : b.Col;
                    p.Px(b.X + glitch, b.Y, b.Edge && age < 0.3f ? _C[6] : c);
                }
                if (_t < DONE)
                {
                    float sy = ScanY(_t);
                    p.Line(-w - 2, sy, w + 2, sy, u => Math.Abs(u - 0.5f) < 0.35f ? PxColor.White : _C[5]);
                    p.Line(-w, sy + 1, w, sy + 1, _C[4], 0.6f);
                    p.GlowLine(-w, sy, w, sy, 6, _C[5], 0.6f);
                }
            }
            float fk = (_t - DONE) / 0.25f;
            if (fk > 0f && fk < 1f)
            {
                foreach (var c in _rim) p.Dot(c.X, c.Y, fk < 0.4f ? PxColor.White : _C[5], 1.2f - fk);
                PxSim.Sparkle(p, 6, H + 6, (int)Math.Round(6 * (1f - fk)), PxColor.White, _C[5], 0.5f);
            }
            if (w > 0.2f && _t >= SLAM && _t - SLAM < 0.1f)
                p.Glow(0, -30, 56, PxColor.White, 0.6f * (1f - (_t - SLAM) / 0.1f));
            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
