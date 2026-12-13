using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 盾挡（上游 src/fx/impacts/shield-block.js 的移植）：一击打在身前的半球能量罩上——
    /// 菱形格栅闪一下、一圈涟漪顺着罩面跑过去、火花擦着罩面迸开，然后整个罩一格一格地熄掉。
    /// 148×104、原点 (40, 88)、时长 1.1s 一次性（上游带的骨骼姿势层不在本移植范围）。
    /// 经纬映射罩面、罩面涟漪、边缘光与擦开的火花改编自 Sprite Fusion 的开源护盾（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxShieldBlock : IPxEffect
    {
        public const int FrameW = 148;
        public const int FrameH = 104;
        public const int FrameOx = 40;
        public const int FrameOy = 88;
        public const float Duration = 1.1f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("shield-block", "盾挡",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private static readonly uint[] Palette =
        {
            PxColor.Hex("#151a3d"), PxColor.Hex("#212f6b"), PxColor.Hex("#2c58aa"), PxColor.Hex("#3a8bd8"),
            PxColor.Hex("#62c8f4"), PxColor.Hex("#a6ecff"), PxColor.Hex("#dcfbff"), PxColor.Hex("#ffffff")
        };

        private static readonly uint[] SparkCols =
        {
            PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
        };

        private const float Cx = 3f, Rx = 28f, Ry = 44f, Grid = 3.4f;
        private const float HitLon = 1.18f, HitLat = 0.5f, Gone = 0.5f;

        private readonly uint[] _c;
        private readonly uint[] _s;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<PxSpike> _sp;
        private readonly float _hx, _hy;
        private float _t;

        public PxShieldBlock(uint[] palette = null, uint[] sparks = null, int seed = 12)
        {
            _c = PxColor.Fit(palette ?? Palette, 8);
            _s = PxColor.Fit(sparks ?? SparkCols, 4);
            var r = new PxMath.Rng(seed);
            _r = r;
            _ps = new PxParticles(seed, x => 0f, _s);
            _lights = new PxLights();
            OnDome(HitLon, HitLat, out _hx, out _hy);
            _sp = PxImpactsLib.Spikes(r, 8, 0.2f, 5f, 8f, 1.4f, 1.9f, 1.2f, 0.3f);

            _lights.Add(_hx, _hy, 40f, _s[1], 0.7f, 0.2f);
            _lights.Add(_hx, _hy, 12f, PxColor.White, 0.7f, 0.06f);
            // 火花擦着罩面迸开：沿着表面往外、多数朝上
            float nA = (float)Math.Atan2(-Math.Sin(HitLat) / Ry, Math.Cos(HitLat) * Math.Sin(HitLon) / Rx);
            for (int i = 0; i < 14; i++)
            {
                float a = nA + r.Range(-1.2f, 0.9f), v = r.Range(130f, 300f);
                _ps.Spawn(PxKind.Spark, _hx + 1f, _hy, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v - 30f,
                    r.Range(0.15f, 0.42f), PxColor.White, 1f, i > 10 ? r.Range(0.01f, 0.04f) : 0f);
            }
        }

        /// <summary>罩面上一点（lon 从正对我们转过去、lat 从地面往上）转成局部坐标。</summary>
        private static void OnDome(float lon, float lat, out float x, out float y)
        {
            x = Cx + Rx * (float)Math.Cos(lat) * (float)Math.Sin(lon);
            y = -Ry * (float)Math.Sin(lat);
        }

        /// <summary>罩面：玻璃质填充、菱形格栅、背过去的一圈亮边、扫上去的一道光。</summary>
        private void Dome(PxPainter p, bool back)
        {
            float fade = 1f - PxMath.Smooth(Gone + 0.35f, Gone + 0.55f, _t);
            if (fade <= 0f) return;
            for (int y = (int)(-Ry - 1f); y < 0; y++)
                for (int x = (int)Cx; x <= (int)(Cx + Rx + 1f); x++)
                {
                    float u = (x + 0.5f - Cx) / Rx, v = -(y + 0.5f) / Ry, q = u * u + v * v;
                    if (q > 1f || u < 0f || v < 0f) continue;
                    float z = (float)Math.Sqrt(1f - q) * (back ? -1f : 1f);
                    float lon = (float)Math.Atan2(u, z), lat = (float)Math.Asin(PxMath.Clamp(v));
                    // 格栅，以及这块格子是哪一个：每格有自己的熄灯时刻
                    float a = (lon + lat) * Grid, b = (lon - lat) * Grid;
                    float fa = a - (float)Math.Floor(a), fb = b - (float)Math.Floor(b);
                    float cell = PxMath.Rand((int)Math.Floor(a), (int)Math.Floor(b), 31);
                    bool line = Math.Min(Math.Min(fa, 1f - fa), Math.Min(fb, 1f - fb)) < 0.13f;
                    float gone = Gone + cell * 0.35f;
                    if (_t > gone) continue;
                    // 离撞击点多远，以及从那里荡出去的两次涟漪
                    float d = (float)Math.Acos(PxMath.Clamp((float)(
                        Math.Cos(lat) * Math.Cos(HitLat) * Math.Cos(lon - HitLon) + Math.Sin(lat) * Math.Sin(HitLat)), -1f, 1f));
                    float hit = 0f;
                    for (int w = 0; w < 2; w++)
                    {
                        float t0 = w == 0 ? 0f : 0.12f, k0 = w == 0 ? 1f : 0.55f;
                        float k = _t - t0, front = k * 3.6f;
                        if (k < 0f || k > 0.55f) continue;
                        if (Math.Abs(d - front) < 0.2f) hit = Math.Max(hit, k0 * (1f - k / 0.55f));
                        else if (d < front) hit = Math.Max(hit, 0.3f * k0 * (1f - k / 0.55f));
                    }
                    float rim = 1f - Math.Abs(z);
                    bool flash = _t < 0.05f, blink = _t > gone - 0.06f;
                    bool sheen = Math.Abs(PxMath.Fract(lat * 0.8f - lon * 0.3f - _t * 1.6f) - 0.5f) < 0.05f;
                    if (back)
                    {
                        if (line) p.Dot(x, y, _c[3], 0.5f * fade);
                        continue;
                    }
                    if (q > 0.9f) p.Dot(x, y, flash || hit > 0.5f ? PxColor.White : _c[6], fade);
                    else if (line)
                        p.Dot(x, y, flash || blink || hit > 0.5f ? PxColor.White
                            : hit > 0.2f || sheen ? _c[6] : rim > 0.7f ? _c[5] : rim > 0.35f ? _c[4] : _c[3], fade);
                    else
                        p.Blend(x, y, flash || hit > 0.35f ? _c[6] : _c[3],
                            fade * Math.Min(0.85f, (flash ? 0.35f : 0.1f + 0.25f * rim * rim) + hit * 0.65f));
                    if (((x * 7 + y * 3) & 15) == 0) p.Light(x, y, _c[4], 0.15f + 0.5f * hit);
                }
        }

        public void Update(float dt)
        {
            _t += dt;
            // 格子一片片熄掉时，有小光点飘起来
            if (_t > Gone && _t < Gone + 0.38f && _r.Chance(0.5f))
            {
                float lon = _r.Range(0f, (float)Math.PI / 2f), lat = _r.Range(0.05f, 1.4f);
                float x, y;
                OnDome(lon, lat, out x, out y);
                _ps.Spawn(PxKind.Star, x, y, _r.Range(-10f, 10f), -_r.Range(10f, 40f), _r.Range(0.2f, 0.36f),
                    _r.Chance(0.5f) ? _c[6] : _c[5], _r.Range(0.6f, 1.4f));
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { Dome(p, true); }

        public void Draw(PxPainter p)
        {
            Dome(p, false);
            // 罩面与地面的交线
            float fade = 1f - PxMath.Smooth(Gone + 0.3f, Gone + 0.55f, _t);
            if (fade > 0f)
                for (int x = (int)Cx; x <= (int)(Cx + Rx); x++)
                    p.Dot(x, 0f, _t < 0.05f ? PxColor.White : _c[5], fade * (0.6f + 0.4f * ((x - Cx) / Rx)));
            // 那一击：落点一颗热星，随后火花擦着罩面迸开
            if (_t < 0.03f) PxImpactsLib.Star(p, _hx, _hy, _sp, 1f, 1f, new[] { _s[3], _s[0], _s[1], PxColor.White }, 1f, 2f);
            else if (_t < 0.06f) PxImpactsLib.Star(p, _hx, _hy, _sp, 1.25f, 0.55f, new[] { _s[3], _s[1], _s[2], _s[0] }, 1f, 2f);
            _ps.Draw(p);
            p.Glow(Cx + Rx * 0.5f, -Ry * 0.45f, Ry * 0.9f, _c[4],
                0.2f * (1f - PxMath.Smooth(Gone, Gone + 0.55f, _t)) + 0.35f * (float)Math.Exp(-_t / 0.08f));
            _lights.Draw(p);
        }
    }
}
