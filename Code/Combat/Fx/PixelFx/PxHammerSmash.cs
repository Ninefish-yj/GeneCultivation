using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 重锤砸地（上游 melee/hammer-smash.js 的移植）：锤头沿肩侧抡下成一道楔形彗迹，白闪带光线、
    /// 力场穹顶、砸坑与裂纹，碎石抛起弹跳落地，扬尘滚向两侧。208×112、原点 (80, 92)、时长 2.0s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 碎石、沙尘、滚动浮尘与地面环改编自 Sprite Fusion 的开源爆炸，穹顶改编自其冰爆（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHammerSmash : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("hammer-smash", "重锤砸地",
            208, 112, 80, 92, 2.0f, 30, "ground");

        private const float Drop = 0.15f;   // 锤头抡过头顶砸下、加速的时刻
        private const float HW = 13f;       // 锤头宽

        private sealed class Ray
        {
            public float A, L;
        }

        private readonly uint[] _c;
        private readonly int _n;
        private readonly PxMath.Rng _rng;
        private readonly PxMeleeLib.Stone _st;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxBits _chips;
        private readonly PxLights _lights;
        private readonly HashSet<PxBit> _dusted = new HashSet<PxBit>();
        private readonly List<PxMeleeLib.Crack> _lines;
        private readonly List<Ray> _rays = new List<Ray>();
        private readonly PxMeleeLib.Swing _a;
        private readonly float _u1;
        private readonly float _x;
        private readonly float _rm;
        private readonly uint _soot;
        private readonly uint[] _hot;
        private float _t;
        private bool _hit;

        public PxHammerSmash() : this(null, default(uint), 9) { }

        public PxHammerSmash(uint[] palette, uint stoneColor, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#141834"), PxColor.Hex("#242c5c"), PxColor.Hex("#38479a"),
                PxColor.Hex("#5a72d0"), PxColor.Hex("#8fa8f0"), PxColor.Hex("#c4d4ff"),
                PxColor.Hex("#eef3ff"), PxColor.Hex("#ffffff")
            };
            _c = PxColor.Fit(pal, 8);
            _n = _c.Length;
            _rng = new PxMath.Rng(seed);
            _st = PxMeleeLib.StoneFrom(stoneColor == 0u ? PxColor.Hex("#4a3f69") : stoneColor);
            _ps = new PxParticles(seed, x => 0f);
            _bits = new PxBits(x => 0f);
            _chips = new PxBits(x => 0f);
            _lights = new PxLights();

            // 锤头轨迹：绕肩侧从头顶落到身前地面
            _a = new PxMeleeLib.Swing { Cx = 5f, Cy = -25f, R = 32f, Sy = 1f, Rot = 0f, A0 = -2.25f, Dir = 1 };
            float u1 = 0f;
            while (PxMeleeLib.OnSwing(_a, _a.R, u1)[1] < -0.5f && u1 < 4f) u1 += 0.005f;
            _u1 = u1;
            _rm = _a.R - HW / 2f;
            _x = PxMeleeLib.OnSwing(_a, _a.R - HW / 2f, _u1)[0];

            _lines = PxMeleeLib.Cracks(_rng, _x, 5, 24f, 6f, 0f);

            var dirs = new[] { -0.95f, -0.6f, -0.3f, -0.05f, 0.22f, 0.5f, 0.85f };
            for (int i = 0; i < dirs.Length; i++)
            {
                float baseL = i == 3 ? 34f : i == 2 || i == 4 ? 26f : i == 1 || i == 5 ? 18f : 12f;
                _rays.Add(new Ray
                {
                    A = -(float)Math.PI / 2f + dirs[i] + _rng.Range(-0.06f, 0.06f),
                    L = baseL * _rng.Range(0.9f, 1.1f)
                });
            }

            _soot = PxColor.Hex("#0d0a12");
            _hot = new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffc23d"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#c9281f")
            };
        }

        private float Head(float t)
        {
            float x = PxMath.Clamp((t + 0.03f) / (Drop + 0.03f));
            return 0.28f * x + 0.72f * x * x;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_hit && _t >= Drop)
            {
                _hit = true;
                _lights.Add(_x, -5f, 16f, PxColor.White, 0.35f, 0.08f);
                _lights.Add(_x, -10f, 64f, _c[4], 0.42f, 0.6f);
                // 砸出的碎石：翻滚、落地、弹跳、停住
                for (int i = 0; i < 15; i++)
                {
                    float s = _rng.Sign();
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Chunk,
                        X = _x + s * _rng.Range(0f, 5f), Y = -2f,
                        VX = s * _rng.Range(20f, 105f), VY = -_rng.Range(110f, 300f),
                        G = 1f, Drag = 0.35f, Bounce = 0.38f,
                        Life = _rng.Range(1.25f, 1.65f),
                        A = _rng.Range(0f, PxMath.TAU), VA = _rng.Range(-16f, 16f),
                        S = _rng.Pick(new[] { 1f, 1f, 2f, 2f, 3f })
                    });
                }
                // 石上崩出的热屑：弹跳、停住并沿色阶冷却
                for (int i = 0; i < 11; i++)
                {
                    float a = -(float)Math.PI / 2f + _rng.Range(-1.2f, 1.2f);
                    float sp = _rng.Range(90f, 230f);
                    _chips.Add(new PxBit
                    {
                        Kind = PxBitKind.Shard,
                        X = _x + _rng.Range(-4f, 4f), Y = -2f,
                        VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp,
                        G = 0.9f, Drag = 0.5f, Bounce = 0.35f,
                        Life = _rng.Range(0.9f, 1.5f), S = 1f
                    });
                }
                for (int i = 0; i < 40; i++)
                {
                    float a = -(float)Math.PI / 2f + _rng.Range(-1.1f, 1.1f);
                    float sp = _rng.Range(50f, 210f);
                    uint[] chips = { _st.Light, _st.Body, _st.Body, _st.Shade };
                    _ps.Spawn(PxKind.Grit, _x + _rng.Range(-4f, 4f), -1f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _rng.Range(0.9f, 1.5f), _rng.Pick(chips), _rng.Chance(0.4f) ? 2f : 1f);
                }
                // 力场碎屑贴地滑出，石面溅出火星
                for (int i = 0; i < 14; i++)
                {
                    float s = i % 2 == 1 ? -1f : 1f;
                    float sp = _rng.Range(120f, 260f);
                    _ps.Spawn(PxKind.Mote, _x + s * 6f, -_rng.Range(1f, 4f), s * sp, -_rng.Range(0f, 30f),
                        _rng.Range(0.18f, 0.34f), _rng.Chance(0.5f) ? _c[6] : _c[5], 0.8f, _rng.Range(0.02f, 0.05f));
                }
                for (int i = 0; i < 24; i++)
                {
                    float a = -(float)Math.PI / 2f + _rng.Range(-1.4f, 1.4f);
                    float sp = _rng.Range(150f, 380f);
                    _ps.Spawn(PxKind.Spark, _x + (float)Math.Cos(a) * 6f, -2f + (float)Math.Sin(a) * 4f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 30f,
                        _rng.Range(0.12f, 0.42f), PxColor.White, 1f, _rng.Range(0.035f, 0.08f));
                }
                // 烟尘沿地滚向两侧，坑口腾起一团
                for (int i = 0; i < 20; i++)
                {
                    float s = i % 2 == 1 ? -1f : 1f;
                    _ps.Spawn(PxKind.Smoke, _x + s * _rng.Range(2f, 10f), -_rng.Range(2f, 7f),
                        s * _rng.Range(40f, 125f), -_rng.Range(2f, 14f),
                        _rng.Range(0.95f, 1.5f), _st.Dust, _rng.Range(6f, 9f), _rng.Range(0.02f, 0.08f), PxFlag.Big);
                }
                for (int i = 0; i < 7; i++)
                    _ps.Spawn(PxKind.Smoke, _x + _rng.Range(-6f, 6f), -_rng.Range(3f, 9f),
                        _rng.Range(-20f, 20f), -_rng.Range(30f, 80f),
                        _rng.Range(1.0f, 1.4f), _st.Dust, _rng.Range(5f, 7.5f), _rng.Range(0.04f, 0.14f), PxFlag.Big);
                for (int i = 0; i < 8; i++)
                    _ps.Spawn(PxKind.Dust, _x + _rng.Range(-6f, 6f), -_rng.Range(1f, 4f),
                        _rng.Range(-70f, 70f), -_rng.Range(8f, 30f),
                        _rng.Range(0.35f, 0.7f), _st.Dust, _rng.Range(2f, 3.5f));
            }
            _bits.Update(dt);
            _chips.Update(dt);
            // 停住的碎石偶尔反一下光
            if (_hit && _t > Drop + 0.4f && _t < Drop + 1.2f && _rng.Chance(0.08f) && _bits.Count > 0)
            {
                var b = _bits.List[_rng.Int(0, _bits.Count - 1)];
                if (b != null && b.Rest)
                    _ps.Spawn(PxKind.Star, b.X + _rng.Range(-1f, 1f), b.Y - 1.5f - b.S, 0f, -2f,
                        _rng.Range(0.25f, 0.45f), _rng.Chance(0.5f) ? _hot[0] : PxColor.White,
                        _rng.Range(0.6f, 1.6f));
            }
            // 落地的碎石踢起一点尘土
            foreach (var b in _bits.List)
            {
                if (!b.Rest || !_dusted.Add(b)) continue;
                for (int i = 0; i < 3; i++)
                    _ps.Spawn(PxKind.Dust, b.X + _rng.Range(-1.5f, 1.5f), -0.5f,
                        _rng.Sign() * _rng.Range(8f, 35f), -_rng.Range(2f, 14f),
                        _rng.Range(0.3f, 0.6f), _st.Dust, _rng.Range(1.3f, 2.6f));
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        /// <summary>锤头轨迹的彗迹：硬白领头面，向后拖成细丝，沿途冷却，弧后挂速度线。</summary>
        private void Wedge(PxPainter p)
        {
            float h = Head(_t);
            float U = _u1 * h;
            float after = PxMath.Smooth(Drop, Drop + 0.07f, _t);
            float lagU = Math.Max(0f, U - (0.3f + 1.05f * h));
            float T = lagU + (U - lagU) * after * 0.8f;
            if (U - T < 0.03f || after >= 1f) return;
            float len = (U - T) * _rm;
            PxMeleeLib.Smear(p, _a, T, U, HW + 1f, (u, r, o, a) =>
            {
                float lead = (U - u) * _rm;
                float f = lead / len;
                float w = HW * (lead < 3f ? 1f
                    : (float)Math.Pow(1f - (lead - 3f) / Math.Max(1f, len - 3f), 0.85f)) * (1f - after * 0.5f);
                float off = (r - _rm) / (w / 2f + 0.01f);
                if (w < 0.6f || Math.Abs(off) > 1f) return;
                int ci = lead < 2f ? 0
                    : (int)Math.Round(1f + f * 3.4f + Math.Abs(off) * 1.4f - (off > 0.55f ? 1f : 0f) + after * 3f);
                if (ci > _n - 3) return;
                o.C = _c[_n - 1 - Math.Max(0, ci)];
            });
            // 速度线沿弧拖在锤头后面，端点抖散
            if (after < 0.6f)
            {
                var tracks = new[]
                {
                    new[] { -HW / 2f - 2f, 3f, 26f }, new[] { -HW / 2f - 5f, 9f, 16f },
                    new[] { HW / 2f + 2f, 2f, 30f },  new[] { HW / 2f + 5f, 8f, 18f },
                    new[] { -1f, len + 2f, 14f },    new[] { 3f, len + 4f, 9f }
                };
                foreach (var tr in tracks)
                {
                    float dr = tr[0], l0 = tr[1], L = tr[2];
                    float r = _rm + dr;
                    for (float d = l0; d < l0 + L * (1f - after); d += 0.5f)
                    {
                        float u = U - d / r;
                        if (u < 0f) break;
                        float k = (d - l0) / L;
                        uint col = k < 0.25f ? _c[6] : k < 0.6f ? _c[5] : _c[4];
                        var pt = PxMeleeLib.OnSwing(_a, r, u);
                        p.Dot(pt[0], pt[1], col, (1f - k) * (1f - after));
                    }
                }
            }
            var headPt = PxMeleeLib.OnSwing(_a, _rm, U);
            p.Glow(headPt[0], headPt[1], 34f, _c[4], 0.5f * (1f - PxMath.Smooth(Drop - 0.03f, Drop, _t)));
        }

        public void DrawBack(PxPainter p)
        {
            float q = _t - Drop;
            if (q >= 0f)
            {
                // 砸坑：地面顶部砸成浅窝，窝底受光、沿口崩缺
                float fade = 1f - PxMath.Smooth(1.3f, 1.7f, q);
                for (int x = -11; x <= 11; x++)
                {
                    float u = x / 10f;
                    float d = Math.Abs(x) > 10 ? 0 : (float)Math.Round(3.2f * (1f - u * u) + (PxMath.Rand(x, 4) - 0.5f) * 0.8f);
                    for (int y = 0; y < d; y++)
                        p.Dot(_x + x, y, y == 0 ? _soot : _st.Dark, fade);
                    if (d > 0) p.Dot(_x + x, d, Math.Abs(x) < 7 ? _st.Light : _st.Body, fade);
                    if (Math.Abs(x) >= 8) p.Dot(_x + x, -1f, Math.Abs(x) >= 10 ? _st.Body : _st.Light, fade);
                    if (Math.Abs(x) == 9 && PxMath.Rand(x, 7) < 0.7f) p.Dot(_x + x, -2f, _st.Body, fade);
                }
                // 地面环的远半
                float k = q / 0.5f;
                if (k < 1f)
                    PxSim.Band(p, _x, 0.5f, 6f + 50f * PxMath.OutCubic(k), 0.16f,
                        Math.Max(1f, 2f * (1f - k)), 1.15f - k,
                        new[] { _st.Body, _c[3], _c[5], _c[7] }, g => (float)Math.Sin(g) < 0f);
            }
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float q = _t - Drop;
            Wedge(p);
            if (q >= 0f)
            {
                float fade = 1f - PxMath.Smooth(1.3f, 1.7f, q);
                // 裂纹从坑口劈出：先白闪，再暗线随坑一起淡出
                foreach (var c in _lines)
                {
                    float reach = 30f * PxMath.OutCubic(PxMath.Clamp((q - c.At * 0.06f) / 0.08f)) * (c.Fork ? 0.3f : 1f);
                    if (reach <= 0f) continue;
                    PxMeleeLib.Along(c.Pts, reach, (x0, y0, x1, y1, d) =>
                    {
                        if (q >= 0.12f) p.Line(x0, y0 + 3f, x1, y1 + 3f, _st.Shade, fade);
                        uint line = q < 0.05f ? PxColor.White : q < 0.12f ? _c[5] : _soot;
                        p.Line(x0, y0 + 2f, x1, y1 + 2f, line, fade);
                    });
                }
                // 地面环的近半
                float k = q / 0.5f;
                if (k < 1f)
                    PxSim.Band(p, _x, 0.5f, 6f + 50f * PxMath.OutCubic(k), 0.16f,
                        Math.Max(1f, 2f * (1f - k)), 1.15f - k,
                        new[] { _st.Body, _c[3], _c[5], _c[7] }, g => (float)Math.Sin(g) >= 0f);

                // 力场穹顶：鼓起、收细成点、整体末段消散
                float d = (q - 0.045f) / 0.4f;
                if (d >= 0f && d < 1f)
                {
                    float r = 12f + 30f * PxMath.OutCubic(d);
                    float th = Math.Max(1f, 3.6f * (float)Math.Pow(1f - d, 0.8f));
                    float a = d < 0.6f ? 1f : (1f - d) / 0.4f;
                    p.Shade(_x - r - 1f, -r - 1f, _x + r + 1f, 0f, (x, y, o) =>
                    {
                        float e = r - (float)Math.Sqrt((x - _x) * (x - _x) + y * y);
                        if (e < 0f || e > th || y > -0.5f) return;
                        float v = e / th;
                        o.C = d < 0.1f ? (v < 0.6f ? PxColor.White : _c[6])
                            : v < 0.34f ? (d < 0.45f ? PxColor.White : _c[6])
                            : v < 0.67f ? _c[5] : _c[4];
                        o.A = a;
                    });
                    for (int i = 0; i < 7; i++)
                    {
                        float g = -(float)Math.PI * (0.08f + (i / 6f) * 0.84f);
                        p.Glow(_x + (float)Math.Cos(g) * r, (float)Math.Sin(g) * r, 14f, _c[4], 0.36f * (1f - d));
                    }
                }
                // 砸点射出的光线
                if (q < 0.2f)
                    foreach (var ry in _rays)
                    {
                        float d1 = ry.L * PxMath.OutCubic(Math.Min(1f, q / 0.05f));
                        float d0 = ry.L * PxMath.Smooth(0.04f, 0.2f, q);
                        if (d1 - d0 < 1f) continue;
                        float ca = (float)Math.Cos(ry.A), sa = (float)Math.Sin(ry.A);
                        p.Line(_x + ca * (2f + d0), -1f + sa * (2f + d0), _x + ca * d1, -1f + sa * d1,
                            u => u < 0.5f ? PxColor.White : u < 0.8f ? _c[6] : _c[5]);
                        p.GlowLine(_x + ca * d0, -1f + sa * d0, _x + ca * d1, -1f + sa * d1,
                            4f, _c[5], 0.18f * (1f - q / 0.2f));
                    }
                // 白砸点：贴地两帧的平闪
                if (q < 0.07f)
                {
                    bool hot0 = q < 0.035f;
                    float rx = hot0 ? 16f : 12f, ry = hot0 ? 3f : 2f;
                    p.Ellipse(_x, 0f, rx + 2f, ry + 1f, hot0 ? _c[6] : _c[5]);
                    p.Ellipse(_x, 0f, rx, ry, hot0 ? PxColor.White : _c[7]);
                }
                if (q < 0.2f)
                {
                    float pop = (float)Math.Exp(-q / 0.05f);
                    p.Glow(_x, -5f, 26f, _c[5], 0.3f * pop);
                }
                // 砸中的石头还热一会儿
                p.Glow(_x, -1f, 16f, _hot[2], 0.28f * (float)Math.Exp(-q / 0.35f));
            }
            foreach (var b in _bits.List) PxMeleeLib.Rock(p, b, _st);
            foreach (var b in _chips.List)
            {
                float k = b.Life / b.Max;
                uint cc = k > 0.7f ? _hot[0] : k > 0.45f ? _hot[1] : k > 0.25f ? _hot[2] : _hot[3];
                p.Dot(b.X, b.Y, cc, Math.Min(1f, k * 4f));
                if (!b.Rest) p.Dot(b.X - b.VX * 0.012f, b.Y - b.VY * 0.012f, _hot[3], Math.Min(1f, k * 4f));
                p.Glow(b.X, b.Y, 4f, cc, 0.35f * k);
            }
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
