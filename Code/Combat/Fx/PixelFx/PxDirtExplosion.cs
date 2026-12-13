using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 土爆（上游 src/fx/explosions/dirt-explosion.js 的移植）：地下的炸药炸开——地下白闪、V 形抛出的土块与砂砾、
    /// 翻涌落定的褐色尘柱，最后留下一个弹坑。260×240、原点 (130, 206)、时长 3.6s。
    /// 土块/砂砾/尘柱/贴地扬尘/弹坑的配方改编自 Sprite Fusion 的开源爆炸（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxDirtExplosion : IPxEffect
    {
        public const int FrameW = 260;
        public const int FrameH = 240;
        public const int FrameOx = 130;
        public const int FrameOy = 206;
        public const float Duration = 3.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("dirt-explosion", "土爆",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private static readonly uint[] Earth =
        {
            PxColor.Hex("#1c1610"), PxColor.Hex("#33281c"), PxColor.Hex("#4f3f2c"), PxColor.Hex("#6e5a40"),
            PxColor.Hex("#927a58"), PxColor.Hex("#b89f78"), PxColor.Hex("#dcc8a2")
        };

        private static readonly uint[] Fire =
        {
            PxColor.Hex("#4a1712"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"),
            PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
        };

        private readonly PxStone _clod;
        private readonly uint _dust, _soil, _dark;
        private readonly PxMath.Rng _r = new PxMath.Rng(3);
        private readonly PxParticles _ps;
        private readonly PxBits _clods;
        private readonly PxLights _lights = new PxLights();
        private readonly float _x0, _x1, _y0, _y1;
        private float _t;

        public PxDirtExplosion()
        {
            _clod = new PxStone { Light = Earth[5], Body = Earth[3], Shade = Earth[2], Dust = Earth[4], Lip = Earth[6] };
            _dust = PxColor.Mix(Earth[4], PxColor.Rgb(150, 140, 150), 0.2f);
            _soil = PxColor.Mix(Earth[3], PxColor.Rgb(90, 80, 90), 0.2f);
            _dark = PxColor.Mix(Earth[2], PxColor.Rgb(60, 52, 60), 0.3f);
            _x0 = -FrameOx + 3f; _x1 = FrameW - FrameOx - 3f;
            _y0 = -FrameOy + 3f; _y1 = FrameH - FrameOy - 3f;
            _ps = new PxParticles(3, x => 0f, new[] { Fire[6], Fire[5], Fire[3], Fire[2] });
            _clods = new PxBits(x => 0f);
            Init();
        }

        private void Init()
        {
            var R = _r;
            _lights.Add(0f, -10f, 56f, Fire[4], 0.7f, 0.22f);
            _lights.Add(0f, -4f, 26f, PxColor.White, 0.6f, 0.06f);
            for (int i = 0; i < 14; i++)
            {
                float a = -(float)Math.PI / 2f + R.Range(-0.7f, 0.7f), sp = R.Range(160f, 320f);
                _ps.Spawn(PxKind.Spark, 0f, -2f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, R.Range(0.15f, 0.35f));
            }
            for (int i = 0; i < 300; i++)
            {
                float side = R.Sign(), a = -(float)Math.PI / 2f + side * R.Range(0.05f, 0.62f);
                float sp = R.Range(150f, 470f) * (1f - 0.3f * Math.Abs(a + (float)Math.PI / 2f));
                _ps.Spawn(PxKind.Grit, R.Range(-4f, 4f), -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    R.Range(1.2f, 2.2f),
                    R.Pick(new[] { Earth[1], Earth[2], Earth[2], Earth[3], Earth[3], Earth[4], Earth[5] }),
                    R.Chance(0.45f) ? 2f : 1f, R.Range(0f, 0.06f));
            }
            for (int i = 0; i < 30; i++)
            {
                float side = R.Sign(), a = -(float)Math.PI / 2f + side * R.Range(0.1f, 0.6f), sp = R.Range(200f, 430f);
                _clods.Add(new PxBit
                {
                    Kind = PxBitKind.Chunk, X = R.Range(-5f, 5f), Y = -2f,
                    VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp,
                    G = 1f, Drag = 0.35f, Bounce = 0.25f, Life = R.Range(2.2f, 3f),
                    A = R.Range(0f, PxMath.TAU), VA = R.Range(-12f, 12f),
                    S = i < 12 ? R.Range(2.6f, 3.8f) : R.Range(1.4f, 2.4f)
                });
            }
            for (int i = 0; i < 22; i++)
                _ps.Spawn(PxKind.Smoke, R.Range(-7f, 7f), -R.Range(2f, 12f), R.Range(-25f, 25f), -R.Range(70f, 180f),
                    R.Range(1.8f, 2.6f), R.Chance(0.6f) ? _soil : _dust, R.Range(9f, 14f), R.Range(0f, 0.14f), PxFlag.Big);
            for (int i = 0; i < 14; i++)
            {
                float side = R.Sign(), a = -(float)Math.PI / 2f + side * R.Range(0.35f, 0.6f), sp = R.Range(110f, 210f);
                _ps.Spawn(PxKind.Smoke, side * R.Range(2f, 8f), -R.Range(2f, 8f), (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    R.Range(1.6f, 2.4f), R.Chance(0.5f) ? _soil : _dust, R.Range(8f, 12f), R.Range(0.02f, 0.1f), PxFlag.Big);
            }
            for (int i = 0; i < 16; i++)
            {
                float s = R.Sign();
                _ps.Spawn(PxKind.Smoke, s * R.Range(4f, 16f), -R.Range(1f, 5f), s * R.Range(70f, 200f), -R.Range(2f, 12f),
                    R.Range(1.4f, 2.2f), _dust, R.Range(6f, 9f), R.Range(0.02f, 0.1f), PxFlag.Big);
            }
            for (int i = 0; i < 8; i++)
                _ps.Spawn(PxKind.Smoke, R.Range(-8f, 8f), -R.Range(2f, 8f), R.Range(-40f, 40f), -R.Range(40f, 110f),
                    R.Range(1.2f, 1.8f), _dark, R.Range(6f, 9f), R.Range(0f, 0.05f));
        }

        public void Update(float dt)
        {
            _t += dt;
            foreach (var b in _clods.List) b.PrevVy = b.VY;
            _clods.Update(dt);
            for (int i = _clods.List.Count - 1; i >= 0; i--)
            {
                var b = _clods.List[i];
                if (b.X < _x0 + 4f || b.X > _x1 - 4f) { _clods.List.RemoveAt(i); continue; }
                bool landed = (b.PrevVy > 0f && b.VY <= 0f) || (b.Rest && !_thud.Contains(b));
                if (!landed || b.PrevVy < 80f)
                {
                    if (b.Rest) _thud.Add(b);
                    continue;
                }
                if (b.Rest) _thud.Add(b);
                for (int j = 0; j < 2 + Math.Round(b.S); j++)
                    _ps.Spawn(PxKind.Dust, b.X + _r.Range(-2f, 2f), -0.5f, _r.Sign() * _r.Range(15f, 55f),
                        -_r.Range(4f, 22f), _r.Range(0.35f, 0.7f), _dust, _r.Range(1.6f, 1.2f + b.S));
                for (int j = 0; j < Math.Round(b.S * 3f); j++)
                    _ps.Spawn(PxKind.Grit, b.X, -1f, _r.Range(-70f, 70f), -_r.Range(40f, 140f), _r.Range(0.8f, 1.4f),
                        _r.Pick(new[] { Earth[2], Earth[3], Earth[4] }), 1f);
                if (b.S > 2.2f && b.PrevVy > 200f) b.S *= 0.6f;
            }
            _ps.Update(dt);
            PxExplosionLib.Cull(_ps, _x0, _y0, _x1, _y1);
            PxExplosionLib.FadeEdges(_ps, _x0, _x1, 24f, _y1);
            _lights.Update(dt);
        }

        private readonly HashSet<PxBit> _thud = new HashSet<PxBit>();

        public void DrawBack(PxPainter p)
        {
            PxExplosionLib.Crater(p, Earth, 0f, 28f, PxMath.OutCubic(Math.Min(1f, _t / 0.12f)),
                1f - PxMath.Smooth(Duration - 0.7f, Duration - 0.1f, _t));
            float k = _t / 0.45f;
            if (k < 1f)
                PxExplosionLib.Band(p, 0f, 0.5f, 90f * PxMath.OutCubic(k), 0.16f, Math.Max(1f, 3f * (1f - k)),
                    1.1f - k, new[] { Earth[2], Earth[4], Earth[5], Earth[6] }, g => Math.Sin(g) < 0f);
            PxExplosionLib.DrawDirt(p, _ps, "back");
        }

        public void Draw(PxPainter p)
        {
            float k = _t / 0.45f;
            if (k < 1f)
                PxExplosionLib.Band(p, 0f, 0.5f, 90f * PxMath.OutCubic(k), 0.16f, Math.Max(1f, 3f * (1f - k)),
                    1.1f - k, new[] { Earth[2], Earth[4], Earth[5], Earth[6] }, g => Math.Sin(g) >= 0f);
            if (_t < 0.09f) PxExplosionLib.Dome(p, Fire, 0f, 15f * (1f - _t * 3f), 1f - _t / 0.09f);
            foreach (var b in _clods.List) PxExplosionLib.Rock(p, b, _clod, Fire);
            PxExplosionLib.DrawDirt(p, _ps, "front");
            PxExplosionLib.Pool(p, 0f, 1f, 60f, 10f, Fire[3], 0.5f * Math.Max(0f, 1f - _t / 0.3f));
            _lights.Draw(p);
        }
    }
}
