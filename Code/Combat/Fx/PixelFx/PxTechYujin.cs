using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 余烬折壳·Ember Shell（px-tech-yujin）：一层灰褐实体壳折下替挡一击，壳面一道受击折裂纹，
    /// 裂纹与壳边挂零星暖烬明灭；不画六边形/蜂窝网格、不画科技力场膜。
    /// 148×104、原点 (40,88)、时长 1.1s 一次性、30fps、地面底。
    /// 弧面实体壳板几何复用 <see cref="PxShieldBlock"/>；蓝膜板全换灰褐暖壳（深褐→灰褐→暖壳边），
    /// 去掉菱形格栅与半透蓝膜，壳面加一道折裂纹，烬火只用暖橙点缀。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechYujin : IPxEffect
    {
        public const int FrameW = 148;
        public const int FrameH = 104;
        public const int FrameOx = 40;
        public const int FrameOy = 88;
        public const float Duration = 1.1f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yujin", "余烬折壳·Ember Shell",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float Cx = 3f, Rx = 28f, Ry = 44f;
        private const float HitLon = 1.18f, HitLat = 0.5f, Gone = 0.5f;

        private sealed class Speck
        {
            public float X, Y, Phase;
        }

        private readonly uint[] _c;
        private readonly uint[] _emb;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<PxSpike> _sp;
        private List<float[]> _crack;
        private List<float[]> _fork;
        private List<Speck> _specks;
        private readonly float _hx, _hy;
        private float _t;

        public PxTechYujin(uint[] palette = null, int seed = 7)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#1C1714"), PxColor.Hex("#4A3A30"), PxColor.Hex("#7A5A48"), PxColor.Hex("#A87A5C"),
                PxColor.Hex("#C89A72"), PxColor.Hex("#E8C8A0"), PxColor.Hex("#F4E4CC")
            }, 7);
            _emb = new[] { PxColor.Hex("#FF8A2A"), PxColor.Hex("#FFC06A") };
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            });
            _lights = new PxLights();
            OnDome(HitLon, HitLat, out _hx, out _hy);
            _sp = PxImpactsLib.Spikes(_r, 8, 0.2f, 5f, 8f, 1.4f, 1.9f, 1.2f, 0.3f);

            BuildCrack();
            BuildSpecks();

            _lights.Add(_hx, _hy, 38f, _emb[1], 0.7f, 0.2f);
            _lights.Add(_hx, _hy, 11f, PxColor.White, 0.7f, 0.06f);
            // 火花擦着壳面迸开：沿表面往外、多数朝上
            float nA = (float)Math.Atan2(-Math.Sin(HitLat) / Ry, Math.Cos(HitLat) * Math.Sin(HitLon) / Rx);
            for (int i = 0; i < 14; i++)
            {
                float a = nA + _r.Range(-1.2f, 0.9f), v = _r.Range(130f, 300f);
                _ps.Spawn(PxKind.Spark, _hx + 1f, _hy, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v - 30f,
                    _r.Range(0.15f, 0.42f), PxColor.White, 1f, i > 10 ? _r.Range(0.01f, 0.04f) : 0f);
            }
        }

        /// <summary>壳面上一点（lon 从正对我们转过去、lat 从地面往上）转成局部坐标。</summary>
        private static void OnDome(float lon, float lat, out float x, out float y)
        {
            x = Cx + Rx * (float)Math.Cos(lat) * (float)Math.Sin(lon);
            y = -Ry * (float)Math.Sin(lat);
        }

        /// <summary>一道受击折裂纹：自落点斜向左下撕开，中段挂一条短分叉。</summary>
        private void BuildCrack()
        {
            _crack = new List<float[]> { new[] { _hx, _hy } };
            float x = _hx, y = _hy;
            for (int i = 0; i < 6; i++)
            {
                x -= _r.Range(3.5f, 5f);
                y += _r.Range(-2.5f, 2.5f);
                _crack.Add(new[] { x, y });
            }
            _fork = new List<float[]>();
            var mid = _crack[3];
            float fx = mid[0], fy = mid[1];
            for (int i = 0; i < 3; i++)
            {
                fx += _r.Range(1.5f, 3f);
                fy += _r.Range(1f, 3f);
                _fork.Add(new[] { fx, fy });
            }
        }

        /// <summary>壳面零星烬火点：固定在壳面上，受击后按各自相位明灭。</summary>
        private void BuildSpecks()
        {
            _specks = new List<Speck>();
            for (int i = 0; i < 10; i++)
            {
                float lon = _r.Range(0.3f, 1.3f), lat = _r.Range(0.2f, 1.3f);
                OnDome(lon, lat, out float sx, out float sy);
                _specks.Add(new Speck { X = sx, Y = sy, Phase = _r.Range(0f, PxMath.TAU) });
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            // 壳熄掉时，零星暖烬点轻轻飘起
            if (_t > Gone && _t < Gone + 0.38f && _r.Chance(0.5f * dt * 60f))
            {
                float lon = _r.Range(0f, (float)Math.PI / 2f), lat = _r.Range(0.05f, 1.4f);
                OnDome(lon, lat, out float x, out float y);
                _ps.Spawn(PxKind.Star, x, y, _r.Range(-10f, 10f), -_r.Range(10f, 40f),
                    _r.Range(0.2f, 0.36f), _r.Chance(0.5f) ? _c[5] : _emb[1], _r.Range(0.6f, 1.4f));
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        /// <summary>弧面实体壳板：深褐壳身、灰褐过渡、暖壳边；无格栅线、无半透蓝膜。</summary>
        private void Dome(PxPainter p, bool back)
        {
            float fade = 1f - PxMath.Smooth(Gone + 0.35f, Gone + 0.55f, _t);
            if (fade <= 0f) return;
            for (int y = (int)(-Ry - 1f); y < 0; y++)
                for (int x = (int)Cx; x <= (int)(Cx + Rx + 1f); x++)
                {
                    float u = (x + 0.5f - Cx) / Rx, v = -(y + 0.5f) / Ry, q = u * u + v * v;
                    if (q > 1f || u < 0f || v < 0f) continue;
                    float z = (float)Math.Sqrt(1f - q);
                    float lon = (float)Math.Atan2(u, z), lat = (float)Math.Asin(PxMath.Clamp(v));
                    // 自落点荡出去的两道波纹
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
                    bool flash = _t < 0.05f;
                    if (back)
                    {
                        p.Blend(x, y, rim > 0.7f ? _c[3] : _c[2], 0.3f * fade);
                        continue;
                    }
                    float lit = -u * 0.5f + v * 0.6f;
                    uint body;
                    if (flash || hit > 0.5f) body = PxColor.White;
                    else if (hit > 0.2f) body = _c[5];
                    else if (lit > 0.4f) body = _c[5];
                    else if (lit > 0f || rim > 0.7f) body = _c[4];
                    else body = _c[3];
                    float a = Math.Min(1f, 0.78f + 0.22f * rim + hit * 0.25f) * fade;
                    p.Blend(x, y, body, a);
                    if (hit > 0.15f || flash) p.Light(x, y, _emb[0], 0.12f + 0.3f * hit);
                }
        }

        private void DrawCrack(PxPainter p)
        {
            if (_t > Gone + 0.5f) return;
            float fadeC = 1f - PxMath.Smooth(0.35f, Gone + 0.5f, _t);
            float reach = PxMath.Clamp(_t / 0.09f);
            DrawPath(p, _crack, reach, fadeC);
            if (reach > 0.4f) DrawPath(p, _fork, reach * 0.7f, fadeC * 0.8f);
        }

        private void DrawPath(PxPainter p, List<float[]> pts, float reach, float k)
        {
            int upto = Math.Min(pts.Count - 1, (int)Math.Ceiling(reach * pts.Count));
            for (int i = 1; i <= upto; i++)
            {
                var p0 = pts[i - 1]; var p1 = pts[i];
                // 暗褐底裂一层，暖烬芯一层
                p.Line(p0[0], p0[1], p1[0], p1[1], _c[1], 0.9f * k);
                uint core = _t < 0.12f ? PxColor.White : _emb[1];
                p.Line(p0[0], p0[1], p1[0], p1[1], core, k * (1f - i / (float)pts.Count * 0.4f));
                if (i % 3 == 0) p.Glow(p1[0], p1[1], 5f, _emb[0], 0.3f * k);
            }
        }

        private void DrawSpecks(PxPainter p)
        {
            if (_t < 0.08f) return;
            float fade = 1f - PxMath.Smooth(Gone, Gone + 0.55f, _t);
            foreach (var s in _specks)
            {
                float blink = 0.5f + 0.5f * (float)Math.Sin(_t * 6f + s.Phase);
                float k = blink * fade;
                if (k <= 0.03f) continue;
                p.Dot(s.X, s.Y, _emb[0], k);
                if (blink > 0.7f) p.Glow(s.X, s.Y, 3f, _emb[0], 0.25f * k);
            }
        }

        public void DrawBack(PxPainter p)
        {
            Dome(p, true);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            Dome(p, false);
            // 壳面与地面的交线
            float fade = 1f - PxMath.Smooth(Gone + 0.3f, Gone + 0.55f, _t);
            if (fade > 0f)
                for (int x = (int)Cx; x <= (int)(Cx + Rx); x++)
                    p.Dot(x, 0f, _t < 0.05f ? PxColor.White : _c[4], fade * (0.6f + 0.4f * ((x - Cx) / Rx)));

            DrawCrack(p);
            DrawSpecks(p);

            // 那一击：落点一颗热星，随后火花擦着壳面迸开
            if (_t < 0.03f)
                PxImpactsLib.Star(p, _hx, _hy, _sp, 1f, 1f,
                    new[] { _c[2], _c[3], _emb[1], PxColor.White }, 1f, 2f);
            else if (_t < 0.06f)
                PxImpactsLib.Star(p, _hx, _hy, _sp, 1.25f, 0.55f,
                    new[] { _c[3], _emb[1], _emb[0], PxColor.White }, 1f, 2f);

            p.Glow(Cx + Rx * 0.5f, -Ry * 0.45f, Ry * 0.9f, _c[3],
                0.18f * (1f - PxMath.Smooth(Gone, Gone + 0.55f, _t)) + 0.3f * (float)Math.Exp(-_t / 0.08f));
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
