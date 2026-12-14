using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚天落·Skyburn Fall（px-tech-fentian）：彗尾轨迹、砸地白闪、落点冲击环、碎石/火焰粒子几何、时序、
    /// 5.0s 时长逐字复用 <see cref="PxMeteor"/>，只把火陨板换成高炽白橙、石体换暗暖炭；无自绘图元逻辑。
    /// 一颗烧着的石头从左上方拖着彗尾砸进地面——白闪、火球、抛出去的碎石与燃烧的碎块、慢慢冷下来的发光坑。
    /// 272×232、原点 (150, 208)、时长 5s 一次性。
    /// 撞击配方（火团冷却成烟、火星、余烬、落地续燃的烧块、碎石、砂砾、尘、焦痕）改编自 Sprite Fusion 的开源爆炸
    /// （MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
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
            272, 232, 150, 208, 5.0f, 30, "ground");

        private const float Hit = 0.62f;
        private const float FromX = -112f, FromY = -142f;

        private static readonly uint[] Palette =
        {
            PxColor.Hex("#2A1208"), PxColor.Hex("#7A2E10"), PxColor.Hex("#D05A18"), PxColor.Hex("#FF8A2A"),
            PxColor.Hex("#FFB85C"), PxColor.Hex("#FFE0AC"), PxColor.Hex("#FFE26B"), PxColor.Hex("#FFF3D8"),
            PxColor.Hex("#FFFFFF")
        };

        private static readonly uint[] RockPalette =
        {
            PxColor.Hex("#120E0C"), PxColor.Hex("#2A1E18"), PxColor.Hex("#463026"), PxColor.Hex("#6A4A3A")
        };

        private static readonly uint Soot = PxColor.Hex("#140D0A");
        private static readonly uint Soot2 = PxColor.Hex("#1C120D");
        private static readonly uint Outline = PxColor.Hex("#1C120C");
        private static readonly uint Warm = PxColor.Rgb(255, 176, 96);

        private readonly uint[] _hot;
        private readonly uint[] _rk;
        private readonly PxStone _st;
        private readonly uint _glow;
        private readonly int _s;
        private readonly float _ux, _uy;
        private readonly PxParticles _ps;
        private readonly PxBlazes _blazes;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly HashSet<PxBit> _dusted = new HashSet<PxBit>();
        private readonly PxMath.Rng _r;
        private float _t;
        private bool _hit;
        private float _lastX, _lastY;

        public PxTechFentian(uint[] palette = null, uint stone = 0u, uint[] rock = null, int seed = 9)
        {
            _hot = PxFireLib.HotFirst(PxColor.Fit(palette ?? Palette, 9));
            _rk = PxColor.Fit(rock ?? RockPalette, 4);
            _st = PxStone.From(stone == 0u ? PxColor.Hex("#3A2A22") : stone);
            _glow = PxColor.Mix(PxColor.Mix(_hot[3], _hot[4], 0.5f), PxColor.White, 0.25f);
            _s = seed * 11;
            _r = new PxMath.Rng(seed);
            float len = (float)Math.Sqrt(FromX * FromX + FromY * FromY);
            _ux = -FromX / len;
            _uy = -FromY / len;
            _blazes = null;
            PxBlazes bl = null;
            _ps = new PxParticles(seed, x => 0f, new[] { _hot[1], _hot[2], _hot[4], _hot[5] },
                0u, (x, y) => { if (bl != null) bl.Add(x, y - 0.25f, _r.Range(0.9f, 1.6f), _r.Range(0.5f, 0.85f)); });
            bl = new PxBlazes(_ps);
            _blazes = bl;
            _bits = new PxBits(x => 0f);
            _lights = new PxLights();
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

        /// <summary>陨石本体：坑洼的石头，迎火的一面白热、暗面裂纹发光、一圈描边。cool 是冷却程度。</summary>
        private void Meteor(PxPainter p, float x, float y, float r0, float cool, float alpha = 1f)
        {
            p.Shade(x - r0 - 2f, y - r0 - 2f, x + r0 + 2f, y + r0 + 2f, (px, py, o) =>
            {
                o.A = alpha;
                float dx = px - x, dy = py - y;
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                float a = (float)Math.Atan2(dy, dx);
                float rr = r0 * (1f + 0.18f * PxMath.Noise(a * 2.2f + 3f, _s) + 0.1f * PxMath.Noise(a * 5f, _s + 1));
                if (d > rr + 1f) return;
                if (d > rr) { o.C = Outline; return; }
                float face = (dx * _ux + dy * _uy) / Math.Max(1f, d);
                float heat = (1f - cool) * (face * 0.6f + 0.5f - (d / rr) * 0.25f);
                if (heat > 0.62f) { o.C = heat > 0.85f ? _hot[0] : heat > 0.74f ? _hot[1] : _hot[2]; return; }
                if (heat > 0.42f) { o.C = _hot[4]; return; }
                float h = PxMath.Rand((int)Math.Floor(px - x), (int)Math.Floor(py - y), _s + 3);
                if (h < 0.22f * (1f - cool * 0.7f)) { o.C = (1f - cool) > 0.5f ? _hot[4] : _hot[6]; return; }
                o.C = dx * -0.6f + dy * -0.8f > 0f ? _rk[2] : d / rr > 0.6f ? _rk[0] : _rk[1];
            });
        }

        /// <summary>坑：坑里积着冷却成焦的热岩，坑口一圈翻起来的碎地。</summary>
        private void Crater(PxPainter p)
        {
            if (_t < Hit) return;
            float a = _t - Hit, end = 1f - PxMath.Smooth(Duration - 1f, Duration - 0.15f, _t);
            float rx = 36f * Math.Min(1f, a / 0.08f), ry = 6f;
            for (int y = -1; y <= 3; y++)
                for (int x = (int)Math.Floor(-rx); x <= (int)Math.Ceiling(rx); x++)
                {
                    float dx = (x + 0.5f) / rx, dy = (y + 0.5f) / ry;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (d > 1f) continue;
                    float k = PxMath.Rand(x * 31 + y, _s + 5);
                    float tt = (float)Math.Pow(PxMath.Clamp(1f - a / 2.6f), 1.3) * (1.25f - d) - k * 0.35f;
                    if (tt > 0.06f)
                    {
                        uint c = _hot[Math.Min(8, (int)Math.Floor((1f - Math.Min(1f, tt)) * 8f))];
                        p.Dot(x, y, c, end);
                        if ((x & 3) == 0) p.Glow(x + 0.5f, y, 7f, c, 0.2f * tt * end);
                    }
                    else p.Dot(x, y, d < 0.55f ? Soot : Soot2, (d < 0.95f - k * 0.3f ? 1f : 1f - d) * end);
                }
            for (int x = -40; x <= 40; x++)
            {
                float e = Math.Abs(x) / 40f;
                int hh = e < 0.7f ? 0
                    : (int)Math.Round(2.4f * Math.Sin(((e - 0.7f) / 0.3f) * Math.PI) * (0.6f + 0.4f * PxMath.Rand(x, _s + 7)));
                for (int j = 0; j < hh; j++)
                    p.Dot(x, -1 - j, j == hh - 1 ? PxColor.Mix(_st.Light, _hot[4], 0.5f * PxMath.Clamp(1f - a / 2f)) : _st.Shade, end);
                if (hh != 0) p.Dot(x, 0, Outline, end);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t < Hit)
            {
                // 飞行：一路甩着火、烟、火星、余烬
                float x, y;
                Pos(_t, out x, out y);
                float vx = (x - _lastX) / dt, vy = (y - _lastY) / dt;
                _lastX = x; _lastY = y;
                for (int i = 0; i < 3; i++)
                {
                    if (!_r.Chance(0.8f * dt * 60f)) continue;
                    _ps.Spawn(PxKind.Fire,
                        x - _ux * _r.Range(2f, 8f) + _r.Range(-3f, 3f), y - _uy * _r.Range(2f, 8f) + _r.Range(-3f, 3f),
                        vx * 0.15f + _r.Range(-20f, 20f), vy * 0.15f + _r.Range(-30f, 10f),
                        _r.Range(0.3f, 0.6f), 0u, _r.Range(3f, 6f), 0f,
                        _r.Chance(0.65f) ? (PxFlag.Smokes | PxFlag.Big) : PxFlag.None);
                }
                if (_r.Chance(0.6f * dt * 60f))
                    _ps.Spawn(PxKind.Spark, x, y, vx * 0.35f + _r.Range(-80f, 80f), vy * 0.35f + _r.Range(-80f, 40f),
                        _r.Range(0.2f, 0.5f));
                if (_r.Chance(0.3f * dt * 60f))
                    _ps.Spawn(PxKind.Ember, x, y, vx * 0.1f + _r.Range(-30f, 30f), vy * 0.1f + _r.Range(-40f, 0f),
                        _r.Range(0.8f, 1.6f), _hot[3], _r.Chance(0.2f) ? 2f : 1f);
            }
            else if (!_hit)
            {
                _hit = true;
                // 撞击：白闪、顺着陨石动势往前上方抛的火球、火柱、烟、火星
                _lights.Add(0f, -40f, 100f, Warm, 0.95f, 0.9f);
                _lights.Add(0f, -20f, 46f, PxColor.White, 0.9f, 0.12f);
                for (int i = 0; i < 34; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1.3f, 1.3f) + 0.25f, sp = _r.Range(50f, 210f);
                    _ps.Spawn(PxKind.Fire, _r.Range(-6f, 6f), -_r.Range(2f, 10f), (float)Math.Cos(a) * sp,
                        (float)Math.Sin(a) * sp * 0.75f - 30f, _r.Range(0.5f, 1.1f), 0u, _r.Range(5f, 9f), 0f,
                        _r.Chance(0.5f) ? (PxFlag.Smokes | PxFlag.Big) : PxFlag.None);
                }
                for (int i = 0; i < 9; i++)
                    _ps.Spawn(PxKind.Fire, _r.Range(-6f, 6f), -6f, _r.Range(-14f, 14f), -_r.Range(130f, 220f),
                        _r.Range(0.8f, 1.2f), 0u, _r.Range(6f, 8.5f), _r.Range(0f, 0.12f), PxFlag.Smokes | PxFlag.Big);
                for (int i = 0; i < 20; i++)
                {
                    float a = _r.Range(-(float)Math.PI, 0f), d = _r.Range(4f, 18f);
                    _ps.Spawn(PxKind.Smoke, (float)Math.Cos(a) * d, -_r.Range(6f, 24f), (float)Math.Cos(a) * _r.Range(10f, 40f),
                        -_r.Range(30f, 110f), _r.Range(1.8f, 2.8f), 0u, _r.Range(8f, 12f), _r.Range(0.15f, 0.5f), PxFlag.Big);
                }
                for (int i = 0; i < 16; i++)
                {
                    float s = _r.Sign();
                    _ps.Spawn(PxKind.Smoke, s * _r.Range(4f, 18f), -_r.Range(1f, 5f), s * _r.Range(60f, 130f) + 10f,
                        -_r.Range(2f, 12f), _r.Range(1.2f, 2.0f), _st.Dust, _r.Range(5f, 8f), _r.Range(0f, 0.06f), PxFlag.Big);
                }
                for (int i = 0; i < 90; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1.3f, 1.3f) + 0.15f, sp = _r.Range(100f, 300f);
                    _ps.Spawn(PxKind.Spark, 0f, -4f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.2f, 0.7f));
                }
                for (int i = 0; i < 36; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(40f, 150f);
                    _ps.Spawn(PxKind.Ember, (float)Math.Cos(a) * 8f, -8f + (float)Math.Sin(a) * 6f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 70f, _r.Range(1.2f, 2.6f), _hot[3]);
                }
                for (int i = 0; i < 10; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1f, 1.05f), sp = _r.Range(130f, 240f);
                    _ps.Spawn(PxKind.Brand, 0f, -6f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.7f, 1.3f));
                }
                uint[] ramp = { Outline, _st.Shade, _st.Body, _st.Light, PxColor.Mix(_st.Light, PxColor.White, 0.3f) };
                for (int i = 0; i < 28; i++)
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Chunk, X = _r.Range(-8f, 8f), Y = -3f,
                        VX = _r.Range(-80f, 110f), VY = -_r.Range(140f, 340f), G = 1f, Drag = 0.4f, Bounce = 0.3f,
                        Life = _r.Range(1.8f, 2.8f), A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-16f, 16f),
                        S = _r.Range(1f, 3f), Ramp = ramp
                    });
                for (int i = 0; i < 80; i++)
                {
                    float u = _r.Range(-1f, 1f), a = -(float)Math.PI / 2f + u * 0.7f + 0.15f;
                    float sp = _r.Range(90f, 270f) * (1f - 0.4f * Math.Abs(u));
                    _ps.Spawn(PxKind.Grit, u * 6f, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(1.2f, 2.2f), _r.Pick(new[] { _st.Light, _st.Body, _st.Body, _st.Shade }),
                        _r.Chance(0.45f) ? 2f : 1f);
                }
            }

            _bits.Update(dt);
            foreach (var b in _bits.List)
                if (b.Rest && _dusted.Add(b))
                    for (int i = 0; i < 3; i++)
                        _ps.Spawn(PxKind.Dust, b.X + _r.Range(-1.5f, 1.5f), -0.5f, _r.Sign() * _r.Range(8f, 35f),
                            -_r.Range(2f, 18f), _r.Range(0.3f, 0.6f), _st.Dust, _r.Range(1.3f, 2.6f));
            _blazes.Update(dt);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            Crater(p);
            PxFireLib.SimDraw(p, _ps, _hot, "back");
            _blazes.DrawBack(p);
            float k = (_t - Hit) / 0.5f;
            if (k > 0f && k < 1f)
                PxSim.Band(p, 0f, 0.5f, 110f * PxMath.OutCubic(k), 0.16f, Math.Max(1f, 5f * (1f - k)), 1.15f - k,
                    new[] { _st.Body, _st.Light, _hot[4], _hot[1] }, g => Math.Sin(g) < 0f);
        }

        public void Draw(PxPainter p)
        {
            float k = (_t - Hit) / 0.5f;
            if (k > 0f && k < 1f)
                PxSim.Band(p, 0f, 0.5f, 110f * PxMath.OutCubic(k), 0.16f, Math.Max(1f, 5f * (1f - k)), 1.15f - k,
                    new[] { _st.Body, _st.Light, _hot[4], _hot[1] }, g => Math.Sin(g) >= 0f, k < 0.12f);
            foreach (var b in _bits.List) Rock(p, b);
            if (_t < Hit)
            {
                // 彗星：火舌顺着逆着来向拖、石头本体、它的光；下面地面跟着亮起来
                float x, y;
                Pos(_t, out x, out y);
                PxFireLib.NoiseFn nz = (rate, seed, off) => PxMath.Noise(_t * rate + off, (int)seed);
                PxFireLib.FloorLight(p, 0f, 0.5f, 30f + 40f * (_t / Hit), 7f, _glow, 0.5f * (_t / Hit) * (_t / Hit));
                float[][] blades = { new[] { 36f, 7f, 0f }, new[] { 26f, 7.5f, -2.5f }, new[] { 26f, 7.5f, 2.5f }, new[] { 16f, 8f, 0f } };
                for (int i = 0; i < blades.Length; i++)
                {
                    int n = (_s + i) * 13;
                    float off = blades[i][2];
                    PxFireLib.FlameBlade(p, x - _uy * off, y + _ux * off, -_ux, -_uy, blades[i][0] * (0.85f + 0.25f * nz(5f, n, 0f)),
                        blades[i][1], nz(3f, n + 3, 0f) * 3f, nz, n, _hot, PxFireLib.Layers, 0.5f, 1.6f);
                }
                Meteor(p, x, y, 6.5f, 0f);
                p.Glow(x, y, 46f, _glow, 0.55f);
                p.Glow(x, y, 12f, _hot[1], 0.4f);
            }
            else
            {
                // 陨石核半埋在坑里，慢慢冷下来
                float a = _t - Hit;
                float cool = PxMath.Clamp(a / 2.8f), end = 1f - PxMath.Smooth(Duration - 1.1f, Duration - 0.2f, _t);
                if (end > 0f)
                {
                    Meteor(p, 0f, 0f, 5.5f, cool, end);
                    p.Glow(0f, -2f, 22f, _glow, 0.4f * (1f - cool) * end);
                }
            }
            PxFireLib.SimDraw(p, _ps, _hot, "front");
            // 英雄帧：白热闪光与一圈星芒
            float f = (_t - Hit) / 0.08f;
            if (f > 0f && f < 1f)
            {
                p.Circle(0f, -6f, 11f * (1f - f * 0.3f) + 1.5f, _hot[3]);
                p.Circle(0f, -6f, 11f * (1f - f * 0.3f), f < 0.5f ? _hot[1] : _hot[2]);
                p.Circle(0f, -6f, 7f * (1f - f * 0.3f), f < 0.5f ? PxColor.White : _hot[1]);
            }
            float fr = (_t - Hit) / 0.24f;
            if (fr > 0f && fr < 1f)
                PxSim.Flare(p, 0f, -6f, 44f * (float)Math.Pow(1f - fr, 1.4), 1f - fr, new[] { _hot[6], _hot[4], _hot[2], _hot[1] });
            _lights.Draw(p);
        }

        private void Rock(PxPainter p, PxBit b)
        {
            float r = 0.6f + b.S * 0.75f, fade = Math.Min(1f, b.Life / 0.5f);
            float lx = (float)Math.Cos(b.A) * r * 0.4f, ly = (float)Math.Sin(b.A) * r * 0.4f;
            p.Shade(b.X - r - 1f, b.Y - r - 1f, b.X + r + 1f, b.Y + r + 1f, (x, y, o) =>
            {
                float dx = x - b.X, dy = y - b.Y, d = (float)Math.Sqrt(dx * 1.15f * dx * 1.15f + dy * dy);
                if (d > r + 0.9f) return;
                float lit = dx * lx + dy * ly;
                o.C = d > r ? Outline : lit < -0.4f ? _st.Light : lit > 0.6f ? _st.Shade : _st.Body;
                o.A = fade;
            });
        }
    }
}
