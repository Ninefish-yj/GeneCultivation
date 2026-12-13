using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 追踪导弹（上游 projectiles/homing-missile）：导弹离架、爬升、翻身扑向目标（原点），尾烟悬在半空，
    /// 命中后爆出火焰、火星与碎石。248×140、原点 (160,120)、时长 3.8s 一次性、地面背景。
    /// 爆点粒子（冷却火焰、火星、余烬、砂砾、碎石、焦痕、贴地环、光）配方改编自 Sprite Fusion 的开源爆炸
    /// （https://www.spritefusion.com/pixel-art-vfx/explosion），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHomingMissile : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("homing-missile", "追踪导弹",
            248, 140, 160, 120, 3.8f, 30, "ground");

        private const float Fly = 1.15f;
        private static readonly float[][] Path =
        {
            new[] { -130f, -22f }, new[] { -114f, -110f }, new[] { -30f, -120f }, new[] { 0f, 0f }
        };

        // 导弹（朝右）：尾翼 f、上棱 h、弹体 m、下棱 s、腹线 n、战斗部 r、引信 e、暗面 d、尖端 w
        private static readonly string[] Missile =
        {
            "ff..........",
            ".fhhhhhhhre.",
            "nmmmmmmmmrrw",
            ".fsssssssrd.",
            "ff.........."
        };

        private readonly uint[] _f;
        private readonly uint[] _m;
        private readonly uint[] _sm;
        private readonly uint _stoneLight, _stoneBody, _stoneShade, _stoneDust;
        private readonly PxMath.Rng _r = new PxMath.Rng(8);
        private readonly PxParticles _ps;
        private readonly PxProjectileLib.Smoke _smoke;
        private readonly PxBits _rocks;
        private readonly PxLights _lights = new PxLights();
        private readonly HashSet<PxBit> _dusted = new HashSet<PxBit>();
        private float _t;
        private float _emit;
        private bool _hit;

        public PxHomingMissile()
        {
            _f = PxColor.Fit(new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"),
                PxColor.White
            }, 9);
            _m = PxColor.Fit(new[]
            {
                PxColor.Hex("#25243a"), PxColor.Hex("#3e4058"), PxColor.Hex("#61667f"), PxColor.Hex("#8e97b0"),
                PxColor.Hex("#c4cce0")
            }, 5);
            _sm = PxColor.Fit(new[]
            {
                PxColor.Hex("#26222e"), PxColor.Hex("#3b3644"), PxColor.Hex("#544e5e"), PxColor.Hex("#6f6979"),
                PxColor.Hex("#8c8596"), PxColor.Hex("#aca5b5"), PxColor.Hex("#cbc4d2")
            }, 7);
            uint st = PxColor.Hex("#4a3f69");
            _stoneLight = PxColor.Mix(PxColor.Scale(st, 1.35f), PxColor.White, 0.08f);
            _stoneBody = st;
            _stoneShade = PxColor.Scale(st, 0.64f);
            _stoneDust = PxColor.Mix(PxColor.Scale(st, 1.2f), PxColor.Hex("#968c96"), 0.3f);

            _ps = new PxParticles(8, x => 0f, new[] { _f[7], _f[6], _f[4], _f[3] });
            _smoke = new PxProjectileLib.Smoke(_r);
            _rocks = new PxBits(x => 0f);

            _lights.Add(Path[0][0], Path[0][1], 30f, _f[4], 0.7f, 0.25f);
            for (int i = 0; i < 6; i++)
                _smoke.Add(Path[0][0] + 2f, Path[0][1] + 2f, _r.Range(-30f, 20f), _r.Range(-10f, 15f),
                    2f, _r.Range(5f, 7.5f), _r.Range(1.2f, 1.8f), 0.6f, 0.85f, 1f, 2.5f, 8f, 2f);
        }

        private static float[] At(float u)
        {
            float v = 1f - u, a = v * v * v, b = 3f * v * v * u, c = 3f * v * u * u, d = u * u * u;
            return new[]
            {
                a * Path[0][0] + b * Path[1][0] + c * Path[2][0] + d * Path[3][0],
                a * Path[0][1] + b * Path[1][1] + c * Path[2][1] + d * Path[3][1]
            };
        }

        private static float Heading(float u)
        {
            float v = 1f - u;
            float dx = 3f * v * v * (Path[1][0] - Path[0][0]) + 6f * v * u * (Path[2][0] - Path[1][0]) + 3f * u * u * (Path[3][0] - Path[2][0]);
            float dy = 3f * v * v * (Path[1][1] - Path[0][1]) + 6f * v * u * (Path[2][1] - Path[1][1]) + 3f * u * u * (Path[3][1] - Path[2][1]);
            return (float)Math.Atan2(dy, dx);
        }

        private static float Progress(float t)
        {
            return (float)Math.Pow(PxMath.Clamp(t / Fly), 1.45);
        }

        private void Blast()
        {
            const float Y = -6f;
            _lights.Add(0f, Y - 2f, 52f, PxColor.Hex("#ffb060"), 0.8f, 0.8f);
            _lights.Add(0f, Y - 2f, 30f, PxColor.White, 0.75f, 0.1f);

            for (int i = 0; i < 26; i++)
            {
                float a = _r.Range(0f, PxMath.TAU), d = _r.Range(0f, 6f), sp = _r.Range(30f, 170f);
                _ps.Spawn(PxKind.Fire, (float)Math.Cos(a) * d, Y + (float)Math.Sin(a) * d,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.75f - 40f,
                    _r.Range(0.45f, 0.95f), 0u, _r.Range(3.2f, 6.5f));
            }
            for (int i = 0; i < 5; i++)
                _ps.Spawn(PxKind.Fire, _r.Range(-3f, 3f), Y, _r.Range(-10f, 10f), -_r.Range(90f, 150f),
                    _r.Range(0.7f, 1.1f), 0u, _r.Range(4f, 5.5f), _r.Range(0f, 0.08f));
            for (int i = 0; i < 70; i++)
            {
                float a = _r.Range((float)Math.PI + 0.12f, PxMath.TAU - 0.12f), sp = _r.Range(110f, 280f);
                _ps.Spawn(PxKind.Spark, 0f, Y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 40f, _r.Range(0.2f, 0.65f));
            }
            for (int i = 0; i < 22; i++)
            {
                float a = _r.Range((float)Math.PI, PxMath.TAU), sp = _r.Range(30f, 110f);
                _ps.Spawn(PxKind.Ember, (float)Math.Cos(a) * 4f, Y + (float)Math.Sin(a) * 4f,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 50f, _r.Range(0.9f, 1.6f), _f[4]);
            }
            for (int i = 0; i < 16; i++)
                _rocks.Add(new PxBit
                {
                    Kind = PxBitKind.Chunk, X = _r.Range(-5f, 5f), Y = -2f,
                    VX = _r.Range(-110f, 110f), VY = -_r.Range(140f, 290f),
                    G = 1f, Drag = 0.4f, Bounce = 0.3f, Life = _r.Range(1.5f, 2.2f),
                    A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-16f, 16f), S = _r.Int(1, 2)
                });
            for (int i = 0; i < 60; i++)
            {
                float u = _r.Range(-1f, 1f), a = -(float)Math.PI / 2f + u * 0.55f;
                float sp = _r.Range(80f, 220f) * (1f - 0.4f * Math.Abs(u));
                _ps.Spawn(PxKind.Grit, u * 4f, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    _r.Range(1f, 1.8f),
                    _r.Pick(new[] { _stoneLight, _stoneBody, _stoneBody, _stoneShade }),
                    _r.Chance(0.4f) ? 2f : 1f);
            }
            // 火柱向上、贴地尘浪铺开，起初被爆火点亮
            for (int i = 0; i < 18; i++)
            {
                float a = _r.Range((float)Math.PI * 1.15f, (float)Math.PI * 1.85f), sp = _r.Range(20f, 90f);
                _smoke.Add((float)Math.Cos(a) * 4f, Y + (float)Math.Sin(a) * 4f,
                    (float)Math.Cos(a) * sp * 0.7f, (float)Math.Sin(a) * sp - 45f * (i / 18f),
                    3f, _r.Range(8f, 14f), _r.Range(1.7f, 2.2f), 0.62f, 0.88f, 1f,
                    1.8f, 30f + i * 2f, 2f, 0f, _r.Range(0.05f, 0.35f));
            }
            for (int i = 0; i < 12; i++)
            {
                float s = _r.Sign();
                _smoke.Add(s * _r.Range(0f, 6f), -3f, s * _r.Range(60f, 150f), -_r.Range(3f, 12f),
                    2.5f, _r.Range(6f, 9f), _r.Range(1.1f, 1.7f), 0.5f, 0.75f, 0.3f, 3f, 6f, 2f);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t < Fly)
            {
                float u = Progress(_t);
                float[] x = At(u);
                float h = Heading(u);
                float cx = (float)Math.Cos(h), cy = (float)Math.Sin(h);
                float[] px = At(Progress(Math.Max(0f, _t - dt)));
                // 沿途落烟，挂在落点上，膨胀变淡
                float step = (float)Math.Sqrt((x[0] - px[0]) * (x[0] - px[0]) + (x[1] - px[1]) * (x[1] - px[1])) / 1.5f;
                for (_emit += step; _emit > 1f; _emit--)
                {
                    float f = (_emit - 1f) / Math.Max(1e-6f, step);
                    float ex = x[0] + (px[0] - x[0]) * f, ey = x[1] + (px[1] - x[1]) * f;
                    _smoke.Add(ex - cx * 7f + _r.Range(-0.6f, 0.6f), ey - cy * 7f + _r.Range(-0.6f, 0.6f),
                        -cx * _r.Range(10f, 30f) + _r.Range(-6f, 6f), -cy * _r.Range(10f, 30f) + _r.Range(-6f, 6f),
                        1.4f, _r.Range(3.5f, 6f), _r.Range(1.5f, 2.3f), 0.5f, 0.9f, 0.8f, 3f, 4f, 1.2f);
                }
                if (_r.Chance(0.35f))
                {
                    float a = h + (float)Math.PI + _r.Range(-0.5f, 0.5f), sp = _r.Range(40f, 140f);
                    _ps.Spawn(PxKind.Spark, x[0] - cx * 7f, x[1] - cy * 7f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.15f, 0.35f));
                }
            }
            else if (!_hit)
            {
                _hit = true;
                Blast();
            }

            foreach (var b in _rocks.List)
            {
                if (b.Rest && !_dusted.Contains(b))
                {
                    _dusted.Add(b);
                    for (int i = 0; i < 2; i++)
                        _ps.Spawn(PxKind.Dust, b.X + _r.Range(-1f, 1f), -0.5f,
                            _r.Sign() * _r.Range(8f, 30f), -_r.Range(2f, 14f),
                            _r.Range(0.3f, 0.6f), _stoneDust, _r.Range(1.2f, 2.2f));
                }
            }
            _ps.Update(dt);
            _smoke.Update(dt);
            _rocks.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            if (!_hit) return;
            float k = _t - Fly;
            float fade = 1f - PxMath.Smooth(Meta.Duration - 1f, Meta.Duration - 0.2f, _t);
            float rx = 16f * Math.Min(1f, k / 0.06f);
            for (int y = 0; y <= 2; y++)
                for (int x = (int)Math.Floor(-rx); x <= (int)Math.Ceiling(rx); x++)
                {
                    float d = (float)Math.Sqrt(((x + 0.5f) / rx) * ((x + 0.5f) / rx) + ((y + 0.5f) / 4f) * ((y + 0.5f) / 4f));
                    if (d > 1f) continue;
                    float T = (float)Math.Pow(PxMath.Clamp(1f - k / 1.4f), 1.4f) * (1.25f - d)
                        - PxMath.Rand(x * 31 + y, 3) * 0.35f;
                    uint c = T > 0.06f
                        ? _f[PxMath.ClampInt((int)Math.Round(T * 8f), 1, 8)]
                        : d < 0.5f ? PxColor.Hex("#0d0a12") : PxColor.Hex("#17121d");
                    p.Dot(x, y, c, fade);
                }
            float q = k / 0.45f;
            if (q < 1f)
                PxSim.Band(p, 0f, 0.5f, 60f * (1f - (float)Math.Pow(1f - q, 3f)), 0.16f,
                    Math.Max(1f, 4f * (1f - q)), 1.15f - q,
                    new[] { _stoneBody, _stoneLight, _f[4], _f[7] }, g => Math.Sin(g) < 0f);
        }

        public void Draw(PxPainter p)
        {
            var list = _smoke.Puffs();
            var wr = new[]
            {
                _sm[0], PxColor.Mix(_f[1], _sm[1], 0.5f), PxColor.Mix(_f[2], _sm[2], 0.4f),
                _f[3], _f[4], _f[6], _f[7]
            };
            PxProjectileLib.Cloud(p, list, _sm, wr, 1.4f, 0.82f, null, 1.4f);

            if (_hit)
            {
                float q = (_t - Fly) / 0.45f;
                if (q < 1f)
                    PxSim.Band(p, 0f, 0.5f, 60f * (1f - (float)Math.Pow(1f - q, 3f)), 0.16f,
                        Math.Max(1f, 4f * (1f - q)), 1.15f - q,
                        new[] { _stoneBody, _stoneLight, _f[4], _f[7] }, g => Math.Sin(g) >= 0f);
            }

            // 翻滚的碎石：按朝向受光，暗边一圈
            foreach (var b in _rocks.List)
            {
                float r = 0.6f + b.S * 0.75f;
                float fade = Math.Min(1f, b.Life / 0.5f);
                float lx = (float)Math.Cos(b.A) * r * 0.4f, ly = (float)Math.Sin(b.A) * r * 0.4f;
                p.Shade(b.X - r - 1f, b.Y - r - 1f, b.X + r + 1f, b.Y + r + 1f, (x, y, o) =>
                {
                    float dx = x - b.X, dy = y - b.Y;
                    float d = (float)Math.Sqrt(dx * dx * 1.15f * 1.15f + dy * dy);
                    if (d > r + 0.9f) return;
                    float lit = dx * lx + dy * ly;
                    o.C = d > r ? PxColor.Hex("#1a1422") : lit < -0.4f ? _stoneLight : lit > 0.6f ? _stoneShade : _stoneBody;
                    o.A = fade;
                });
            }
            _ps.Draw(p);

            if (_t < Fly)
            {
                float u = Progress(_t);
                float[] x = At(u);
                float h = Heading(u);
                float cx = (float)Math.Cos(h), cy = (float)Math.Sin(h);
                int fr = (int)Math.Floor(_t * 30f);
                // 尾喷：一截白热喷流，忽明忽暗，导弹顺航向骑在其上
                float J = 5f + 3f * PxMath.Rand(fr, 7);
                for (float d = 0f; d <= J; d += 0.5f)
                {
                    float v = d / J;
                    uint c = v < 0.3f ? PxColor.White : v < 0.6f ? _f[6] : _f[4];
                    p.Dot(x[0] - cx * (6.5f + d), x[1] - cy * (6.5f + d), c);
                    if (v < 0.5f)
                        p.Dot(x[0] - cx * (6.5f + d) - cy * 0.8f, x[1] - cy * (6.5f + d) + cx * 0.8f, _f[5]);
                }
                PxProjectileLib.TurnSprite(p, Missile, ch =>
                {
                    switch (ch)
                    {
                        case 'f': return _m[1];
                        case 'h': return _m[4];
                        case 'm': return _m[3];
                        case 's': return _m[1];
                        case 'n': return _m[0];
                        case 'r': return _f[2];
                        case 'e': return _f[3];
                        case 'd': return _f[1];
                        case 'w': return PxColor.White;
                        default: return 0u;
                    }
                }, x[0], x[1], h, 6f, 2.5f);
                p.Glow(x[0] - cx * 8f, x[1] - cy * 8f, 18f, _f[4], 0.5f);
                p.Glow(x[0] - cx * 7f, x[1] - cy * 7f, 6f, _f[7], 0.5f);
            }

            float k = _t - Fly;
            if (k >= 0f && k < 0.07f)
            {
                float r = 14f * (0.8f + 0.2f * (1f - k / 0.07f));
                p.Circle(0f, -6f, r + 1.2f, _f[3]);
                p.Circle(0f, -6f, r, k < 0.035f ? _f[7] : _f[6]);
                p.Circle(0f, -6f, r * 0.6f, k < 0.035f ? PxColor.White : _f[7]);
            }
            if (k >= 0f && k < 0.3f)
            {
                float rr = 8f + 30f * (1f - (float)Math.Pow(1f - k / 0.3f, 3f));
                float w = Math.Max(1f, 2.5f * (1f - k / 0.3f) + 0.4f);
                PxArt.Ring(p, 0f, -6f, rr, w, (v, ang) => _f[5],
                    (v, ang) => -6f + (float)Math.Sin(ang) * rr > 0f ? 0f : Math.Min(1f, (1f - k / 0.3f) * 1.6f));
            }
            _lights.Draw(p);
        }
    }
}
