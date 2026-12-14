using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚天落·Skyburn Fall（px-tech-fentian）：天幕一线裂开，一团压着火的石块从高处砸下来——
    /// 有棱角的实体 + 包裹它的火 + 坠落拖尾；砸地炸开冲击环，把尘、火与碎石往外推。
    /// 落石不是流星图标：不画星星、不画光柱、不把尾焰拉成直线。272×232、原点 (150,208)、
    /// 5.0s 一次性、30fps、贴地。
    /// </summary>
    public sealed class PxTechFentian : IPxEffect
    {
        public const int FrameW = 272;
        public const int FrameH = 232;
        public const int FrameOx = 150;
        public const int FrameOy = 208;
        public const float Duration = 5f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-fentian", "焚天落·Skyburn Fall",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float Hit = 0.55f;
        private const float FromX = -70f, FromY = -150f;

        private static readonly uint[] RockPalette =
        {
            PxColor.Hex("#120E0C"), PxColor.Hex("#2A1E18"), PxColor.Hex("#463026"), PxColor.Hex("#6A4A3A")
        };

        private readonly uint[] _hot;
        private readonly uint[] _rk;
        private readonly int _s;
        private readonly float _ux, _uy;
        private readonly PxParticles _ps;
        private readonly List<Chunk> _chunks = new List<Chunk>();
        private readonly PxMath.Rng _r;
        private readonly float[][] _sky;
        private float _t;
        private bool _hit;
        private float _lastX, _lastY;

        private sealed class Chunk
        {
            public float X, Y, VX, VY, Life, S, A, VA;
            public bool Rest;
        }

        public PxTechFentian(uint[] palette = null, int seed = 9)
        {
            _hot = PxFireLib.HotFirst(PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#2A1208"), PxColor.Hex("#7A2E10"), PxColor.Hex("#D05A18"), PxColor.Hex("#FF8A2A"),
                PxColor.Hex("#FFB85C"), PxColor.Hex("#FFE0AC"), PxColor.Hex("#FFE26B"), PxColor.Hex("#FFF3D8"),
                PxColor.Hex("#FFFFFF")
            }, 9));
            _rk = RockPalette;
            _s = seed * 11;
            _r = new PxMath.Rng(seed);
            float len = (float)Math.Sqrt(FromX * FromX + FromY * FromY);
            _ux = -FromX / len;
            _uy = -FromY / len;
            _ps = new PxParticles(seed, x => 0f, new[] { _hot[1], _hot[2], _hot[4], _hot[5] });

            // 天幕裂口：一道锯齿暗缝，落石穿过它砸下来
            _sky = new float[6][];
            float sx = FromX * 0.55f, sy = FromY * 0.62f;
            for (int i = 0; i < 6; i++)
            {
                float u = i / 5f;
                _sky[i] = new[]
                {
                    sx + (float)Math.Cos(-0.6f) * 26f * u + _r.Range(-3f, 3f),
                    sy + (float)Math.Sin(-0.6f) * 26f * u + _r.Range(-3f, 3f)
                };
            }
            Pos(0f, out _lastX, out _lastY);
        }

        /// <summary>飞行轨迹：越接近落地越加速。</summary>
        private void Pos(float tt, out float x, out float y)
        {
            float u = PxMath.Clamp(tt / Hit);
            float k = PxMath.InQuad(u) * 0.35f + u * 0.65f;
            x = FromX * (1f - k);
            y = FromY * (1f - k);
        }

        /// <summary>落石本体：棱角石体，迎火一面白热、暗面裂纹发光、一圈深色描边。cool 是冷却程度。</summary>
        private void RockBody(PxPainter p, float x, float y, float r0, float cool, float alpha)
        {
            p.Shade(x - r0 - 2f, y - r0 - 2f, x + r0 + 2f, y + r0 + 2f, (px, py, o) =>
            {
                o.A = alpha;
                float dx = px - x, dy = py - y;
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                float a = (float)Math.Atan2(dy, dx);
                float rr = r0 * (1f + 0.18f * PxMath.Noise(a * 2.2f + 3f, _s)
                    + 0.10f * PxMath.Noise(a * 5f, _s + 1));
                if (d > rr + 1f) return;
                if (d > rr) { o.C = _rk[0]; return; }
                float face = (dx * _ux + dy * _uy) / Math.Max(1f, d);
                float heat = (1f - cool) * (face * 0.55f + 0.45f - (d / rr) * 0.3f);
                if (heat > 0.8f) { o.C = heat > 0.92f ? _hot[0] : _hot[1]; return; }
                if (heat > 0.62f) { o.C = _hot[2]; return; }
                if (heat > 0.5f) { o.C = _hot[4]; return; }
                float h = PxMath.Rand((int)Math.Floor(px - x), (int)Math.Floor(py - y), _s + 3);
                if (h < 0.16f * (1f - cool * 0.7f)) { o.C = (1f - cool) > 0.5f ? _hot[4] : _hot[6]; return; }
                o.C = dx * -0.6f + dy * -0.8f > 0f ? _rk[2] : d / rr > 0.6f ? _rk[0] : _rk[1];
            });
        }

        /// <summary>砸出的坑：坑里积着冷却成焦的热岩，坑口一圈翻起来的碎地。</summary>
        private void Crater(PxPainter p)
        {
            if (_t < Hit) return;
            float a = _t - Hit;
            float end = 1f - PxMath.Smooth(Duration - 1f, Duration - 0.15f, _t);
            if (end <= 0f) return;
            PxCharBrush.Patch(p, 0f, -0.5f, 36f, 6f, _s + 5, _rk[0], _rk[1], _hot[3],
                Math.Max(0f, 1f - a / 2.6f) * end);
            for (int x = -40; x <= 40; x++)
            {
                float e = Math.Abs(x) / 40f;
                int hh = e < 0.7f ? 0
                    : (int)Math.Round(2.4f * Math.Sin(((e - 0.7f) / 0.3f) * Math.PI)
                        * (0.6f + 0.4f * PxMath.Rand(x, _s + 7)));
                for (int j = 0; j < hh; j++)
                    p.Dot(x, -1 - j, j == hh - 1
                        ? PxColor.Mix(_rk[3], _hot[4], 0.5f * PxMath.Clamp(1f - a / 2f)) : _rk[1], end);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t < Hit)
            {
                float x, y;
                Pos(_t, out x, out y);
                float vx = (x - _lastX) / dt, vy = (y - _lastY) / dt;
                _lastX = x; _lastY = y;
                // 飞行：一路甩着火、烟、火星、余烬，尾迹是断开的火团，不是直线尾焰
                for (int i = 0; i < 3; i++)
                {
                    if (!_r.Chance(0.8f * dt * 60f)) continue;
                    _ps.Spawn(PxKind.Fire,
                        x - _ux * _r.Range(2f, 8f) + _r.Range(-3f, 3f),
                        y - _uy * _r.Range(2f, 8f) + _r.Range(-3f, 3f),
                        vx * 0.15f + _r.Range(-20f, 20f), vy * 0.15f + _r.Range(-30f, 10f),
                        _r.Range(0.3f, 0.6f), 0u, _r.Range(3f, 6f), 0f,
                        _r.Chance(0.65f) ? PxFlag.Smokes | PxFlag.Big : PxFlag.None);
                }
                if (_r.Chance(0.6f * dt * 60f))
                    _ps.Spawn(PxKind.Spark, x, y, vx * 0.35f + _r.Range(-80f, 80f),
                        vy * 0.35f + _r.Range(-80f, 40f), _r.Range(0.2f, 0.5f));
                if (_r.Chance(0.3f * dt * 60f))
                    _ps.Spawn(PxKind.Ember, x, y, vx * 0.1f + _r.Range(-30f, 30f),
                        vy * 0.1f + _r.Range(-40f, 0f), _r.Range(0.8f, 1.6f), _hot[3],
                        _r.Chance(0.2f) ? 2f : 1f);
            }
            else if (!_hit)
            {
                _hit = true;
                // 撞击：白闪、顺动势往前上方抛的火球、烟、火星、余烬、燃烧碎块、碎石
                for (int i = 0; i < 16; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1.3f, 1.3f) + 0.25f,
                        sp = _r.Range(50f, 210f);
                    _ps.Spawn(PxKind.Fire, _r.Range(-6f, 6f), -_r.Range(2f, 10f),
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.75f - 30f,
                        _r.Range(0.5f, 1.1f), 0u, _r.Range(4f, 7f), 0f,
                        _r.Chance(0.5f) ? PxFlag.Smokes | PxFlag.Big : PxFlag.None);
                }
                for (int i = 0; i < 5; i++)
                    _ps.Spawn(PxKind.Fire, _r.Range(-6f, 6f), -6f, _r.Range(-14f, 14f),
                        -_r.Range(130f, 220f), _r.Range(0.8f, 1.2f), 0u, _r.Range(5f, 7f),
                        _r.Range(0f, 0.12f), PxFlag.Smokes | PxFlag.Big);
                for (int i = 0; i < 9; i++)
                {
                    float a = _r.Range(-(float)Math.PI, 0f), d = _r.Range(4f, 18f);
                    _ps.Spawn(PxKind.Smoke, (float)Math.Cos(a) * d, -_r.Range(6f, 24f),
                        (float)Math.Cos(a) * _r.Range(10f, 40f), -_r.Range(30f, 110f),
                        _r.Range(1.8f, 2.8f), 0u, _r.Range(6f, 9f), _r.Range(0.15f, 0.5f), PxFlag.Big);
                }
                for (int i = 0; i < 8; i++)
                {
                    float s = _r.Sign();
                    _ps.Spawn(PxKind.Smoke, s * _r.Range(4f, 18f), -_r.Range(1f, 5f),
                        s * _r.Range(60f, 130f) + 10f, -_r.Range(2f, 12f),
                        _r.Range(1.2f, 2.0f), _rk[3], _r.Range(4f, 6f), _r.Range(0f, 0.06f), PxFlag.Big);
                }
                for (int i = 0; i < 38; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1.3f, 1.3f) + 0.15f,
                        sp = _r.Range(100f, 300f);
                    _ps.Spawn(PxKind.Spark, 0f, -4f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(0.2f, 0.7f));
                }
                for (int i = 0; i < 16; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(40f, 150f);
                    _ps.Spawn(PxKind.Ember, (float)Math.Cos(a) * 8f, -8f + (float)Math.Sin(a) * 6f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 70f,
                        _r.Range(1.2f, 2.6f), _hot[3]);
                }
                for (int i = 0; i < 5; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1f, 1.05f), sp = _r.Range(130f, 240f);
                    _ps.Spawn(PxKind.Brand, 0f, -6f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(0.7f, 1.3f));
                }
                for (int i = 0; i < 14; i++)
                    _chunks.Add(new Chunk
                    {
                        X = _r.Range(-8f, 8f), Y = -3f,
                        VX = _r.Range(-80f, 110f), VY = -_r.Range(140f, 340f),
                        Life = _r.Range(1.8f, 2.8f), S = _r.Range(1f, 3f),
                        A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-16f, 16f)
                    });
                for (int i = 0; i < 32; i++)
                {
                    float u = _r.Range(-1f, 1f), a = -(float)Math.PI / 2f + u * 0.7f + 0.15f;
                    float sp = _r.Range(90f, 270f) * (1f - 0.4f * Math.Abs(u));
                    _ps.Spawn(PxKind.Grit, u * 6f, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(1.2f, 2.2f), _r.Pick(new[] { _rk[3], _rk[2], _rk[2], _rk[1] }),
                        _r.Chance(0.45f) ? 2f : 1f);
                }
            }

            foreach (var c in _chunks)
            {
                if (c.Rest) continue;
                c.Life -= dt;
                c.VY += 260f * dt;
                c.VX -= c.VX * 0.4f * dt;
                c.X += c.VX * dt;
                c.Y += c.VY * dt;
                c.A += c.VA * dt;
                if (c.Y > -0.5f)
                {
                    c.Y = -0.5f;
                    if (c.VY > 90f) { c.VY = -c.VY * 0.25f; c.VX *= 0.5f; }
                    else { c.VX = 0f; c.VY = 0f; c.Rest = true; c.Life = Math.Min(c.Life, 0.5f); }
                }
            }
            _ps.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            Crater(p);
            PxFireLib.SimDraw(p, _ps, _hot, "back");
            float k = (_t - Hit) / 0.5f;
            if (k > 0f && k < 1f)
                PxSim.Band(p, 0f, 0.5f, 110f * PxMath.OutCubic(k), 0.16f,
                    Math.Max(1f, 5f * (1f - k)), 1.15f - k,
                    new[] { _rk[2], _rk[3], _hot[4], _hot[1] }, g => Math.Sin(g) < 0f);
        }

        public void Draw(PxPainter p)
        {
            float k = (_t - Hit) / 0.5f;
            if (k > 0f && k < 1f)
                PxSim.Band(p, 0f, 0.5f, 110f * PxMath.OutCubic(k), 0.16f,
                    Math.Max(1f, 5f * (1f - k)), 1.15f - k,
                    new[] { _rk[2], _rk[3], _hot[4], _hot[1] }, g => Math.Sin(g) >= 0f, k < 0.12f);

            foreach (var c in _chunks) RockChunk(p, c);

            if (_t < Hit)
            {
                // 天幕裂口：落石穿出前先裂开一道锯齿暗缝
                float open = PxMath.Clamp(_t / Hit);
                for (int i = 1; i < _sky.Length; i++)
                    p.Line(_sky[i - 1][0], _sky[i - 1][1], _sky[i][0], _sky[i][1], _rk[0], 0.8f * open);

                float x, y;
                Pos(_t, out x, out y);
                PxFireLib.FloorLight(p, 0f, 0.5f, 30f + 40f * (_t / Hit), 7f,
                    PxColor.Mix(_hot[3], _hot[4], 0.5f), 0.5f * (_t / Hit) * (_t / Hit));

                // 裹在石上的火：三簇火舌逆着来向贴在石后，随飞行抖动
                for (int i = 0; i < 3; i++)
                {
                    float off = (i - 1f) * 2.2f;
                    PxFlameBrush.Tongue(p, x - _ux * off, y - _uy * off,
                        7f + 4f * PxMath.Noise(_t * 6f + i * 2.1f, 61 + i),
                        2.2f, -_ux * 1.2f, 211 + i * 13, _t, _hot, 1f);
                }
                RockBody(p, x, y, 6.5f, 0f, 1f);
                p.Glow(x, y, 30f, _hot[3], 0.4f);
                p.Glow(x, y, 9f, _hot[1], 0.35f);
            }
            else
            {
                // 石核半埋在坑里，慢慢冷下来
                float a = _t - Hit;
                float cool = PxMath.Clamp(a / 2.8f);
                float end = 1f - PxMath.Smooth(Duration - 1.1f, Duration - 0.2f, _t);
                if (end > 0f)
                {
                    RockBody(p, 0f, 0f, 5.5f, cool, end);
                    p.Glow(0f, -2f, 22f, _hot[3], 0.4f * (1f - cool) * end);
                }
            }

            PxFireLib.SimDraw(p, _ps, _hot, "front");

            // 英雄帧：白热闪光与一圈火光
            float f = (_t - Hit) / 0.08f;
            if (f > 0f && f < 1f)
            {
                p.Circle(0f, -6f, 11f * (1f - f * 0.3f) + 1.5f, _hot[3]);
                p.Circle(0f, -6f, 11f * (1f - f * 0.3f), f < 0.5f ? _hot[1] : _hot[2]);
                p.Circle(0f, -6f, 7f * (1f - f * 0.3f), f < 0.5f ? PxColor.White : _hot[1]);
            }
            float fr = (_t - Hit) / 0.24f;
            if (fr > 0f && fr < 1f)
                PxSim.Flare(p, 0f, -6f, 44f * (float)Math.Pow(1f - fr, 1.4), 1f - fr,
                    new[] { _hot[6], _hot[4], _hot[2], _hot[1] });
        }

        private void RockChunk(PxPainter p, Chunk c)
        {
            float r = 0.6f + c.S * 0.75f, fade = Math.Min(1f, c.Life / 0.5f);
            p.Shade(c.X - r - 1f, c.Y - r - 1f, c.X + r + 1f, c.Y + r + 1f, (x, y, o) =>
            {
                float dx = x - c.X, dy = y - c.Y, d = (float)Math.Sqrt(dx * 1.15f * dx * 1.15f + dy * dy);
                if (d > r + 0.9f) return;
                float lit = dx * (float)Math.Cos(c.A) + dy * (float)Math.Sin(c.A);
                o.C = d > r ? _rk[0] : lit < -0.4f ? _rk[3] : lit > 0.6f ? _rk[1] : _rk[2];
                o.A = fade;
            });
        }
    }
}
