using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 跳弹（上游 src/fx/impacts/ricochet.js 的移植）：一道曳光弹道斜着砸到地面、白热地一擦弹开成浅角飞走，
    /// 地上留一道发光划痕，火花贴着地面连蹦带跳。
    /// 232×84、原点 (64, 60)、时长 1.1s 一次性。
    /// 斜掠星芒、曳光、划痕与火花喷射改编自 Sprite Fusion 的开源撞击（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxRicochet : IPxEffect
    {
        public const int FrameW = 232;
        public const int FrameH = 84;
        public const int FrameOx = 64;
        public const int FrameOy = 60;
        public const float Duration = 1.1f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("ricochet", "跳弹",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private static readonly uint[] Palette =
        {
            PxColor.Hex("#4a1712"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"),
            PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
        };

        private const float Hit = 0.05f, Speed = 760f, InAngle = 0.32f, OutAngle = -0.21f;

        private readonly uint[] _c;
        private readonly PxStone _st;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<PxSpike> _sp;
        private readonly PxMath.Rng _r;
        private float _t;
        private bool _hit;

        public PxRicochet(uint[] palette = null, uint stone = 0u, int seed = 8)
        {
            _c = PxColor.Fit(palette ?? Palette, 7);
            _st = PxStone.From(stone == 0u ? PxColor.Hex("#5b5079") : stone);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { _c[6], _c[5], _c[4], _c[2] });
            _lights = new PxLights();
            // 星芒顺着弹出去的方向拉得很长，几乎不往地下扎
            _sp = PxImpactsLib.Spikes(_r, 9, OutAngle, 6f, 9f, 1.4f, 1.9f, 2.6f, 0.6f);
            for (int i = 0; i < _sp.Count; i++)
            {
                var s = _sp[i];
                if (Math.Sin(s.A) > 0.2f) s.Len *= 0.3f;
                if (Math.Abs(Math.Sin(s.A - OutAngle)) > 0.6f) s.Len *= 0.65f;
                _sp[i] = s;
            }
        }

        /// <summary>曳光：白头、热体、暗尾，从 (hx, hy) 沿着 a 往回画 L 像素。</summary>
        private void Tracer(PxPainter p, float hx, float hy, float a, float l, float k = 1f)
        {
            float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
            for (float d = 0f; d <= l; d += 0.5f)
            {
                float u = d / l;
                p.Dot(hx - c * d, hy - s * d, u < 0.12f ? PxColor.White : u < 0.45f ? _c[5] : u < 0.75f ? _c[4] : _c[2],
                    u < 0.45f ? 1f : k * (1.25f - u));
            }
            p.Glow(hx, hy, 9f, _c[4], 0.6f * k);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_hit && _t >= Hit)
            {
                _hit = true;
                _lights.Add(0f, -2f, 44f, _c[4], 0.65f, 0.25f);
                _lights.Add(0f, -1f, 14f, PxColor.White, 0.6f, 0.06f);
                // 火花顺着地面往前窜、一跳一跳的，另有几颗溅得高一些
                for (int i = 0; i < 18; i++)
                {
                    bool low = i < 12;
                    float a = OutAngle + (low ? _r.Range(-0.22f, 0.12f) : _r.Range(-0.7f, 0.25f));
                    float v = _r.Range(260f, 520f) * (low ? 1f : 0.7f);
                    _ps.Spawn(PxKind.Spark, _r.Range(-1f, 2f), -1f, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v,
                        _r.Range(0.15f, 0.42f) * (low ? 1.3f : 1f), PxColor.White, 1f, low ? _r.Range(0f, 0.05f) : 0f);
                }
                // 踹起来的碎石与一小蓬尘
                for (int i = 0; i < 7; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-0.2f, 0.9f), v = _r.Range(60f, 170f);
                    _ps.Spawn(PxKind.Grit, _r.Range(0f, 4f), -1f, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v,
                        _r.Range(0.6f, 0.95f), _r.Pick(new[] { _st.Light, _st.Body, _st.Lip }), i < 2 ? 2f : 1f);
                }
                for (int i = 0; i < 4; i++)
                    _ps.Spawn(PxKind.Dust, _r.Range(0f, 8f), -1f, _r.Range(20f, 70f), -_r.Range(4f, 16f),
                        _r.Range(0.25f, 0.45f), PxColor.Mix(_st.Dust, PxColor.White, _r.Range(0.1f, 0.3f)), _r.Range(1.2f, 2f));
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            // 划痕：地上被弹头拖出来的一道沟，从远端开始冷下来
            float u = _t - Hit;
            if (u >= 0f)
            {
                float heat = (float)Math.Pow(PxMath.Clamp(1f - u / 0.85f), 1.2);
                float fade = 1f - PxMath.Smooth(Duration - 0.4f, Duration - 0.05f, _t), l = 12f * Math.Min(1f, u / 0.03f);
                for (float x = -3f; x <= l; x++)
                {
                    float q = (x + 3f) / 15f, h = heat * (1.15f - q * 0.6f);
                    p.Dot(x, 0f, h > 0.8f ? PxColor.White : h > 0.55f ? _c[5] : h > 0.35f ? _c[4] : h > 0.18f ? _c[3]
                        : h > 0.08f ? _c[2] : PxImpactsLib.Soot, fade);
                    if (x > -2f && x < l - 2f && ((int)x & 1) == 0) p.Dot(x, 1f, h > 0.4f ? _c[3] : PxImpactsLib.Soot, fade * 0.7f);
                }
                if (heat > 0f) p.GlowLine(-3f, 0f, l, 0f, 5f, _c[3], 0.45f * heat);
            }
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            _ps.Draw(p, "front");
            if (_t < Hit)
            {
                // 入射：曳光一路扎到地面上
                float d = (Hit - _t) * Speed;
                Tracer(p, -(float)Math.Cos(InAngle) * d, -(float)Math.Sin(InAngle) * d, InAngle, 22f);
            }
            else
            {
                float u = _t - Hit;
                // 擦弹：先一颗被拉长的星，随后弹头跳着飞走、尾巴在身后拉长
                if (u < 0.03f) PxImpactsLib.Star(p, 0f, -1f, _sp, 1f, 1f, new[] { _c[2], _c[5], _c[4], PxColor.White }, 1f, 2f);
                else if (u < 0.06f) PxImpactsLib.Star(p, 0f, -1f, _sp, 1.25f, 0.55f, new[] { _c[1], _c[4], _c[3], _c[5] }, 1f, 2f);
                if (u < 0.2f)
                {
                    float head = 4f + u * Speed, k = 1f - u / 0.2f;
                    Tracer(p, (float)Math.Cos(OutAngle) * head, -1f + (float)Math.Sin(OutAngle) * head, OutAngle,
                        Math.Min(head - 2f, 18f + u * 200f), k);
                }
                // 一圈贴着地面的细半环，鼓出去再冷下来
                float g = (u - 0.02f) / 0.2f;
                if (g >= 0f && g < 1f)
                {
                    float r = 5f + 12f * (1f - (float)Math.Pow(1f - g, 3.0));
                    uint c = g < 0.3f ? _c[5] : g < 0.6f ? _c[4] : _c[3];
                    int n = (int)Math.Ceiling(r * Math.PI * 1.3f);
                    for (int j = 0; j <= n; j++)
                    {
                        float a = -(float)Math.PI + (j / (float)n) * (float)Math.PI;
                        p.Dot((float)Math.Cos(a) * r, -1f + (float)Math.Sin(a) * r, c, 1.15f - g);
                    }
                }
                float pop = (float)Math.Exp(-u / 0.045f);
                if (pop > 0.02f)
                {
                    p.Glow(0f, -2f, 22f, _c[3], 0.75f * pop);
                    p.Glow(0f, -1f, 8f, PxColor.White, 0.5f * pop);
                }
            }
            _lights.Draw(p);
        }
    }
}
