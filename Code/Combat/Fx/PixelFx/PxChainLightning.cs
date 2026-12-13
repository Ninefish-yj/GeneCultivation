using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    // 跳点时序、每两帧重打的链接形状、发光节点与爬弧改编自 Sprite Fusion 开源闪电
    // (https://www.spritefusion.com/pixel-art-vfx/lightning)，MIT License, Copyright (c) 2026 Hugo Duprez。
    // 差异：上游依赖 actor（caster 姿势取手位），此为实现无 actor 版，手位/目标点按 READY 姿态固定。

    /// <summary>
    /// 链式闪电（上游 chain-lightning）：一道闪电从施法者之手依次跃过三个目标，每个目标命中时闪光、
    /// 溅火花并向地面导引，链接维持期间电弧抖动，随后逐条闪断。1.8s 单次，248×104，原点 (40,82)。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxChainLightning : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "chain-lightning", "链式闪电", 248, 104, 40, 82, 1.8f, 30, "ground");

        private static readonly float[] Hand = { 10f, -16f };
        private static readonly float[][] Hops =
        {
            new[] { 58f, -22f }, new[] { 104f, -30f }, new[] { 150f, -19f }
        };

        private const float Wind = 0.12f;
        private const float Leap = 0.05f;
        private const float Gap = 0.075f;
        private const float Hold = 0.78f;
        private const float Break = 0.16f;

        private readonly uint[] _c;
        private readonly uint[] _s;
        private readonly int _seed;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxParticles _hot;
        private readonly PxLights _lights = new PxLights();
        private readonly float[] _ground;
        private readonly bool[] _hit;
        private readonly bool[] _popped;
        private readonly List<float[]> _pts;
        private float _t;

        private static float On(int i) { return Wind + i * Gap + Leap; }
        private static float Off(int i) { return Hold + i * 0.05f; }

        public PxChainLightning(uint[] palette = null, uint[] sparks = null, int seed = 3)
        {
            _c = PxColor.Fit(palette ?? PxLightningLib.Volt, 8);
            _s = sparks ?? PxLightningLib.Plasma;
            _seed = seed;
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, _s);
            _hot = new PxParticles(seed + 1, x => 0f);
            _ground = new float[Hops.Length];
            _hit = new bool[Hops.Length];
            _popped = new bool[Hops.Length];
            _pts = new List<float[]> { Hand };
            foreach (var h in Hops) _pts.Add(h);
            for (int i = 0; i < Hops.Length; i++) _ground[i] = Hops[i][0] + _r.Range(-5f, 5f);
        }

        /// <summary>一段链接的强度：首记硬闪、持续嗡鸣、随后断续熄灭。</summary>
        private float Level(int i, float t)
        {
            float a = t - On(i);
            if (a < 0) return 0f;
            float hum = a < 0.1f
                ? new[] { 1f, 0.55f, 1f }[(int)Math.Floor(a * 30)]
                : 0.78f + 0.22f * (float)Math.Sin(t * 61 + i) * (float)Math.Sin(t * 23 + i * 2);
            float b = t - Off(i);
            return b < 0 ? hum
                : b < Break ? hum * (1f - b / Break) * ((int)Math.Floor(b * 60) % 3 == 1 ? 0.5f : 1f)
                : 0f;
        }

        private PxBolt Shape(int i, int f, int salt = 0)
        {
            var r = PxLightningLib.RngOf(_seed, 31 + salt, i, f);
            float[] p0 = _pts[i], p1 = _pts[i + 1];
            float L = (float)Math.Sqrt((p1[0] - p0[0]) * (p1[0] - p0[0]) + (p1[1] - p0[1]) * (p1[1] - p0[1]));
            return PxLightningLib.Bowed(r, p0[0], p0[1], p1[0], p1[1],
                -L * r.Range(0.05f, 0.15f), 0.2f, 0.08f);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t < Wind && _r.Chance(70f * dt))
            {
                float a = _r.Range(0f, PxMath.TAU), d = _r.Range(10f, 24f), T = _r.Range(0.06f, 0.1f);
                float v = (d * 3f) / ((float)Math.Exp(3 * T) - 1f);
                _ps.Spawn(PxKind.Streak, Hand[0] + (float)Math.Cos(a) * d, Hand[1] + (float)Math.Sin(a) * d,
                    -(float)Math.Cos(a) * v, -(float)Math.Sin(a) * v, T, _r.Chance(0.5f) ? _c[6] : _c[5]);
            }

            for (int i = 0; i < Hops.Length; i++)
            {
                float x = Hops[i][0], y = Hops[i][1];
                if (!_hit[i] && _t >= On(i))
                {
                    _hit[i] = true;
                    float[] px = _pts[i];
                    float dir = (float)Math.Atan2(y - px[1], x - px[0]);
                    _lights.Add(x, y, 56f, _c[4], 0.85f, 0.22f);
                    _lights.Add(x, y, 16f, PxColor.White, 0.7f, 0.08f);
                    if (i == 0) _lights.Add(Hand[0], Hand[1], 40f, _c[4], 0.6f, 0.15f);
                    for (int j = 0; j < 18; j++)
                    {
                        float a = _r.Chance(0.6f) ? dir + _r.Range(-1.1f, 1.1f) : _r.Range(0f, PxMath.TAU);
                        float sp = _r.Range(70f, 230f);
                        _ps.Spawn(PxKind.Spark, x, y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 40f,
                            _r.Range(0.15f, 0.4f));
                    }
                    for (int j = 0; j < 5; j++)
                        _hot.Spawn(PxKind.Spark, x + _r.Range(-2f, 2f), y + 2f, _r.Range(-50f, 50f),
                            _r.Range(-60f, 20f), _r.Range(0.5f, 0.9f));
                    _ps.Spawn(PxKind.Star, x + _r.Range(-4f, 4f), y - _r.Range(3f, 7f), 0f, -6f,
                        _r.Range(0.25f, 0.4f), _c[6], _r.Range(1.5f, 2.5f));
                    for (int j = 0; j < 2; j++)
                        _ps.Spawn(PxKind.Smoke, x + _r.Range(-4f, 4f), y + _r.Range(-2f, 3f), _r.Range(-6f, 6f),
                            -_r.Range(8f, 16f), _r.Range(0.7f, 1f), PxColor.Mix(PxLightningLib.Ash, _c[2], 0.35f),
                            _r.Range(2f, 3.5f), _r.Range(0.1f, 0.25f));
                }

                if (_hit[i] && _t < Off(i))
                {
                    if (_r.Chance(9f * dt))
                    {
                        float u = _r.Next();
                        float[] p0 = _pts[i];
                        _ps.Spawn(PxKind.Spark, PxMath.Lerp(p0[0], x, u), PxMath.Lerp(p0[1], y, u) - 2f,
                            _r.Range(-60f, 60f), _r.Range(-90f, 20f), _r.Range(0.1f, 0.25f));
                    }
                    if (_r.Chance(7f * dt))
                        _ps.Spawn(PxKind.Spark, _ground[i], -1f, _r.Range(-70f, 70f), -_r.Range(40f, 140f),
                            _r.Range(0.12f, 0.3f));
                    if (_r.Chance(2f * dt))
                        _hot.Spawn(PxKind.Spark, x + _r.Range(-3f, 3f), y + 3f, _r.Range(-30f, 30f),
                            _r.Range(-30f, 10f), _r.Range(0.5f, 0.8f));
                }

                if (!_popped[i] && _t >= Off(i) + Break)
                {
                    _popped[i] = true;
                    for (int j = 0; j < 7; j++)
                    {
                        float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(40f, 140f);
                        _ps.Spawn(PxKind.Spark, x, y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 30f,
                            _r.Range(0.12f, 0.3f));
                    }
                    _ps.Spawn(PxKind.Smoke, x, y, _r.Range(-4f, 4f), -_r.Range(10f, 16f),
                        _r.Range(0.55f, 0.7f), PxColor.Mix(PxLightningLib.Ash, _c[2], 0.35f), _r.Range(2.5f, 3.5f));
                    _lights.Add(x, y, 30f, _c[4], 0.5f, 0.12f);
                }
            }

            _ps.Update(dt);
            _hot.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            for (int i = 0; i < Hops.Length; i++)
            {
                float a = _t - On(i);
                if (a < 0) continue;
                float T0 = Math.Min(1f, a / 0.2f)
                    * (float)Math.Pow(PxMath.Clamp(1f - (_t - Off(i)) / 0.7f), 1.3f) * 0.9f;
                PxLightningLib.Scorch(p, _ground[i], 0f, 7f, T0, 1f - PxMath.Smooth(1.35f, 1.75f, _t));
            }
            _ps.Draw(p, "back");
            _hot.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            int f = (int)Math.Floor(_t * 30 + 1e-4);
            int f2 = f >> 1;

            // 手：聚能时鼓胀、维持链接时稳住的节点
            float kh = _t < Wind ? _t / Wind : Level(0, _t);
            if (kh > 0.02f)
            {
                float r = (1.2f + 1.6f * kh + (float)Math.Sin(_t * 53) * 0.4f)
                    * Math.Min(1f, kh * 1.5f);
                p.Circle(Hand[0], Hand[1], r + 1.2f, _c[4]);
                p.Circle(Hand[0], Hand[1], r, _c[6]);
                p.Circle(Hand[0], Hand[1], r * 0.5f, PxColor.White);
                p.Glow(Hand[0], Hand[1], 18f, _c[4], 0.6f * kh);
                if (_t > Wind * 0.5f)
                {
                    var r2 = PxLightningLib.RngOf(_seed, 5, f);
                    float a = r2.Range(0f, PxMath.TAU), d = r2.Range(4f, 8f);
                    var bolt = PxLightningLib.Zigzag(r2, Hand[0], Hand[1],
                        Hand[0] + (float)Math.Cos(a) * d, Hand[1] + (float)Math.Sin(a) * d, 0.4f, 0.3f);
                    PxLightningLib.Crackle(p, bolt, 0.6f * kh, _c, 0.3f);
                }
            }

            for (int i = 0; i < Hops.Length; i++)
            {
                float x = Hops[i][0], y = Hops[i][1];
                float t0 = Wind + i * Gap;

                // 跃出：闪电带着热头冲向目标
                if (_t >= t0 && _t < On(i))
                {
                    float u = PxMath.OutQuad((_t - t0) / Leap);
                    var b = Shape(i, -1);
                    var trunk = new PxBolt { Paths = new List<PxBoltPath> { b.Paths[0] } };
                    PxLightningLib.Stroke(p, trunk, 1f, _c, 0.75f, new PxStrokeOpts { UpTo = u });
                    var tp = b.Paths[0].Pts;
                    int hi = Math.Min(tp.Count - 1, (int)Math.Floor(u * (tp.Count - 1)));
                    p.Circle(tp[hi][0], tp[hi][1], 2f, PxColor.White);
                    p.Glow(tp[hi][0], tp[hi][1], 16f, _c[5], 0.7f);
                }

                float k = Level(i, _t);
                if (k > 0f)
                {
                    PxLightningLib.Stroke(p, Shape(i, f2), k, _c, 0.75f);
                }
                else if (_t >= Off(i) + Break && _t < Off(i) + Break + 0.35f)
                {
                    float g = 1f - (_t - Off(i) - Break) / 0.35f;
                    var b = Shape(i, (int)Math.Floor((Off(i) + Break) * 15));
                    PxLightningLib.Trace(p, b.Paths[0].Pts, g > 0.5f ? _c[4] : _c[2], g * 0.9f);
                }

                // 命中闪光
                float a = _t - On(i);
                if (a >= 0 && a < 0.09f)
                {
                    float q = a / 0.09f;
                    p.Circle(x, y, 6f * (1f - q) + 1.5f, _c[5]);
                    p.Circle(x, y, 5f * (1f - q), PxColor.White);
                    PxSim.Sparkle(p, x, y, (float)Math.Round(10f * (1f - q)), _c[6], _c[4], 0.6f);
                }

                if (k > 0.05f)
                {
                    float r = (2.6f + (float)Math.Sin(_t * 47 + i) * 0.7f) * k;
                    p.Circle(x, y, r + 1.5f, _c[2]);
                    p.Circle(x, y, r + 0.7f, _c[5]);
                    p.Circle(x, y, r * 0.6f, PxColor.White);
                    p.Glow(x, y, 26f, _c[4], 0.6f * k);
                    p.Glow(x, y, 8f, _c[6], 0.5f * k);

                    var r2 = PxLightningLib.RngOf(_seed, 11, i, f);
                    int jn = _t - On(i) < 0.12f ? 2 : 1;
                    for (int j = 0; j < jn; j++)
                    {
                        float a0 = r2.Range(0f, PxMath.TAU);
                        float a1 = a0 + r2.Sign() * r2.Range(0.5f, 1f);
                        float d0 = r2.Range(4f, 6f), d1 = r2.Range(5f, 8f);
                        var arc = PxLightningLib.Zigzag(r2,
                            x + (float)Math.Cos(a0) * d0, y + (float)Math.Sin(a0) * d0,
                            x + (float)Math.Cos(a1) * d1, y + (float)Math.Sin(a1) * d1, 0.35f, 0f);
                        PxLightningLib.Crackle(p, arc, r2.Range(0.45f, 0.7f) * k, _c, 0.25f);
                    }
                    if (r2.Next() < 0.3f * k)
                    {
                        float gx = _ground[i] + r2.Range(-3f, 3f);
                        var arc = PxLightningLib.Zigzag(r2, x + r2.Range(-2f, 2f), y + 3f, gx, -0.5f, 0.3f, 0.35f);
                        PxLightningLib.Crackle(p, arc, 0.75f * k, _c, 0.35f);
                        p.Glow(gx, -1f, 12f, _c[5], 0.5f * k);
                        p.Px(gx, -1f, PxColor.White);
                    }
                }
            }

            _ps.Draw(p, "front");
            _hot.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
