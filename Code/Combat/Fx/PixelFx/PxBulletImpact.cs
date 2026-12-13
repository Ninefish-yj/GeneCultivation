using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 子弹命中（上游 src/fx/impacts/bullet-impact.js 的移植）：子弹打在右边的墙上——
    /// 半颗热星、往回喷的火花锥、一蓬砂砾、掉落弹跳的碎屑、冷却成焦的弹孔。
    /// 152×100、原点 (116, 84)、时长 1.4s 一次性。
    /// 开边星、火花锥、碎屑、尘烟配方改编自 Sprite Fusion 的开源撞击（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBulletImpact : IPxEffect
    {
        public const int FrameW = 152;
        public const int FrameH = 100;
        public const int FrameOx = 116;
        public const int FrameOy = 84;
        public const float Duration = 1.4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("bullet-impact", "子弹命中",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private static readonly uint[] Palette =
        {
            PxColor.Hex("#4a1712"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"),
            PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
        };

        private readonly uint[] _c;
        private readonly PxStone _st;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<PxSpike> _sp;
        private readonly List<float[]> _rim = new List<float[]>();
        private readonly List<float[]> _cracks = new List<float[]>();
        private readonly float _y;
        private readonly float _n;
        private float _t;

        public PxBulletImpact(uint[] palette = null, uint stone = 0u, float height = 24f, int seed = 6)
        {
            _c = PxColor.Fit(palette ?? Palette, 7);
            _st = PxStone.From(stone == 0u ? PxColor.Hex("#5b5079") : stone);
            var r = new PxMath.Rng(seed);
            _y = -height;
            _ps = new PxParticles(seed, x => 0f, new[] { _c[6], _c[5], _c[4], _c[2] });
            _lights = new PxLights();
            // 墙面向左（N）；子弹平着、略朝下打进来，喷溅反着弹回来
            _n = (float)Math.PI;
            const float In = 0.08f;
            float b = _n - In;
            _sp = PxImpactsLib.Spikes(r, 9, b, 7f, 10.5f, 1.6f, 2.1f, 1.8f, 0.4f);
            for (int i = 0; i < _sp.Count; i++)
            {
                var s = _sp[i];
                if (Math.Cos(s.A - _n) < -0.2f) { s.Len *= 0.3f; _sp[i] = s; }
            }
            // 弹孔：毛边破洞，孔缘发光再冷却
            for (int y = -2; y <= 2; y++)
                for (int x = 0; x <= 3; x++)
                {
                    float d = (float)Math.Sqrt(((x - 1f) / 1.6f) * ((x - 1f) / 1.6f) + (y / 2.1f) * (y / 2.1f))
                              + PxMath.Rand(x, y, seed) * 0.35f;
                    if (d < 0.75f) _rim.Add(new[] { x, y, 0f });
                    else if (d < 1.25f) _rim.Add(new[] { x, y, 1f });
                }
            for (int i = 0; i < 3; i++)
            {
                float a = r.Range(-1.2f, 1.2f), l = r.Range(2f, 4.5f);
                _cracks.Add(new[]
                {
                    (float)Math.Cos(a) * 2.2f + 1f, (float)Math.Sin(a) * 2.2f,
                    (float)Math.Cos(a) * (2.2f + l) + 1f, (float)Math.Sin(a) * (2.2f + l)
                });
            }

            _lights.Add(-4f, _y, 40f, _c[4], 0.6f, 0.22f);
            _lights.Add(-2f, _y, 14f, PxColor.White, 0.6f, 0.06f);
            // 火花反着墙面弹回来，成一个锥
            for (int i = 0; i < 18; i++)
            {
                float a = b + r.Range(-1f, 1f) * 0.8f, v = r.Range(170f, 450f);
                _ps.Spawn(PxKind.Spark, -1f, _y, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v - 30f,
                    r.Range(0.12f, 0.4f), PxColor.White, 1f, i > 13 ? r.Range(0.01f, 0.04f) : 0f);
            }
            // 墙上的碎屑：甩出来、下落、弹一次、停住
            for (int i = 0; i < 8; i++)
            {
                float a = _n + r.Range(-0.8f, 0.6f), v = r.Range(60f, 190f);
                _ps.Spawn(PxKind.Grit, -1f, _y + r.Range(-1f, 1f), (float)Math.Cos(a) * v,
                    (float)Math.Sin(a) * v - r.Range(20f, 70f), r.Range(0.9f, 1.3f),
                    r.Pick(new[] { _st.Light, _st.Body, _st.Body, _st.Lip }), i < 3 ? 2f : 1f);
            }
            // 一蓬砂尘与一缕飘开的烟
            for (int i = 0; i < 9; i++)
            {
                float a = _n + r.Range(-1.1f, 1.1f), v = r.Range(15f, 60f);
                _ps.Spawn(PxKind.Dust, -2f, _y + r.Range(-1.5f, 1.5f), (float)Math.Cos(a) * v, (float)Math.Sin(a) * v,
                    r.Range(0.3f, 0.55f), r.Chance(0.5f) ? _st.Dust : PxColor.Mix(_st.Dust, PxColor.White, 0.25f),
                    r.Range(1.2f, 2.3f));
            }
            _ps.Spawn(PxKind.Smoke, -4f, _y, r.Range(-10f, -4f), r.Range(-16f, -8f), r.Range(0.8f, 1.2f),
                _st.Dust, r.Range(1.8f, 2.4f), 0.05f);
        }

        private bool Open(float a) { return Math.Cos(a - _n) > -0.25f; }

        public void Update(float dt)
        {
            _t += dt;
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { _ps.Draw(p, "back"); }

        public void Draw(PxPainter p)
        {
            // 弹孔：白热、按色阶冷却成暗孔缘、结尾淡掉
            float heat = (float)Math.Pow(PxMath.Clamp(1f - _t / 0.9f), 1.3), fade = 1f - PxMath.Smooth(Duration - 0.45f, Duration - 0.1f, _t);
            if (fade > 0f)
            {
                foreach (var ck in _cracks)
                    p.Line(ck[0], _y + ck[1], ck[2], _y + ck[3], heat > 0.5f ? _c[3] : _st.Shade, fade * (heat > 0.5f ? 1f : 0.85f));
                foreach (var rm in _rim)
                {
                    float x = rm[0], y = rm[1], k = rm[2];
                    float h = heat * (k > 0.5f ? 0.85f : 1.15f);
                    p.Dot(x, _y + y, k < 0.5f && h < 0.75f ? PxImpactsLib.Soot
                        : h > 0.85f ? PxColor.White : h > 0.6f ? _c[5] : h > 0.4f ? _c[4] : h > 0.22f ? _c[3] : h > 0.1f ? _c[2] : _st.Shade, fade);
                }
                if (heat > 0f) p.Glow(1f, _y, 6f + 6f * heat, _c[3], 0.5f * heat);
            }
            // 一圈背离墙面打开的环
            float u = (_t - 0.03f) / 0.18f;
            if (u >= 0f && u < 1f)
            {
                float r = 5f + 12f * PxMath.OutCubic(u);
                uint c = u < 0.3f ? _c[5] : u < 0.6f ? _c[4] : _c[3];
                int n = (int)Math.Ceiling(r * PxMath.TAU * 1.3f);
                for (int j = 0; j < n; j++)
                {
                    float g = (j / (float)n) * PxMath.TAU;
                    if (Open(g)) p.Dot((float)Math.Cos(g) * r, _y + (float)Math.Sin(g) * r, c, 1.15f - u);
                }
            }
            _ps.Draw(p, "front");
            if (_t < 0.03f) PxImpactsLib.Star(p, 0f, _y, _sp, 1f, 1f, new[] { _c[2], _c[5], _c[4], PxColor.White }, 1f, 2.2f);
            else if (_t < 0.06f) PxImpactsLib.Star(p, 0f, _y, _sp, 1.25f, 0.55f, new[] { _c[1], _c[4], _c[3], _c[5] }, 1f, 2.2f);
            float pop = (float)Math.Exp(-_t / 0.045f);
            if (pop > 0.02f)
            {
                p.Glow(-2f, _y, 22f, _c[3], 0.6f * pop);
                p.Glow(-1f, _y, 8f, PxColor.White, 0.5f * pop);
                p.GlowLine(1f, _y - 16f, 1f, _y + 16f, 4f, _c[4], 0.4f * pop); // 光擦过墙面
            }
            _lights.Draw(p);
        }
    }
}
