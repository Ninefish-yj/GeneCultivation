using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 余烬回聚（ember-gather，九律被动·三拍演出）：余韵——一圈火星自外圈（略偏上）沿弧线向胸口聚拢，
    /// 越近越亮，中心聚成一小团暖光，光团上挑一簇三撮自绘火舌/余烬母题后内收熄灭；中心始终不出现白色大闪。
    /// 112×88、原点 (56,50)、时长 1.0s 一次性、地面背景。
    /// </summary>
    public sealed class PxEmberGather : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("ember-gather", "余烬回聚", 112, 88, 56, 50, 1.0f, 30, "ground");

        private const float Cx = 0f;
        private const float Cy = -6f;
        private const int N = 16;

        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#4a0f14"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"), PxColor.Hex("#ff5a2a"),
            PxColor.Hex("#ff9a4c"), PxColor.Hex("#ffd28a"), PxColor.Hex("#fff2cc"), PxColor.Hex("#fffaf2")
        };

        private sealed class Ember
        {
            public float Sx, Sy, R0, Delay, Travel, Bend, Phase;
        }

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly List<Ember> _embers = new List<Ember>();
        private float _t;

        public PxEmberGather() : this(null, 42) { }

        public PxEmberGather(uint[] palette = null, int seed = 42)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
            _r = new PxMath.Rng(seed);
            for (int i = 0; i < N; i++)
            {
                // 外圈略偏上：角度取上半圈为主，少量落到两侧
                float th = PxMath.Lerp(-(float)Math.PI * 0.92f, -(float)Math.PI * 0.08f, i / (float)(N - 1))
                           + _r.Range(-0.15f, 0.15f);
                float r0 = _r.Range(20f, 46f);
                _embers.Add(new Ember
                {
                    Sx = (float)Math.Cos(th) * r0,
                    Sy = Cy + (float)Math.Sin(th) * r0 * 0.8f,
                    R0 = r0,
                    Delay = _r.Range(0f, 0.22f),
                    Travel = _r.Range(0.4f, 0.55f),
                    Bend = _r.Range(4f, 10f),
                    Phase = _r.Range(0f, PxMath.TAU)
                });
            }
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
        }

        public void DrawBack(PxPainter p)
        {
            // 0.6–0.8s 中心暖光团：半径 4→12，不刺眼
            float hold = PxMath.Smooth(0.6f, 0.7f, _t) * (1f - PxMath.Smooth(0.8f, 1.0f, _t));
            if (hold <= 0.01f) return;
            float r = PxMath.Lerp(4f, 12f, PxMath.Smooth(0.6f, 0.75f, _t)) * (1f - PxMath.Smooth(0.8f, 1.0f, _t));
            p.Disc(Cx, Cy, r, _c[4], 0.22f * hold);
            p.Disc(Cx, Cy, r * 0.55f, _c[5], 0.26f * hold);
            p.Glow(Cx, Cy, r + 4f, _c[5], 0.20f * hold);
        }

        public void Draw(PxPainter p)
        {
            float appear = PxMath.Smooth(0f, 0.05f, _t);
            if (appear <= 0.01f) return;
            // 0.8–1.0s 内收熄灭
            float contract = PxMath.Smooth(0.8f, 1.0f, _t);

            foreach (var e in _embers)
            {
                float age = _t - e.Delay;
                if (age < 0f) continue;
                float u = PxMath.Clamp(age / e.Travel);
                float ease = PxMath.OutCubic(u);
                // 弧线收拢：中点向上鼓一点
                float arc = -e.Bend * (float)Math.Sin(Math.PI * ease);
                float x = PxMath.Lerp(e.Sx, Cx, ease);
                float y = PxMath.Lerp(e.Sy, Cy, ease) + arc;
                // 抵达后随内收段压向中心
                if (contract > 0f)
                {
                    x = PxMath.Lerp(x, Cx, contract);
                    y = PxMath.Lerp(y, Cy, contract);
                }

                // 越近越亮：起点橙红 → 中段金黄 → 近心亮黄（不上纯白）
                uint col = u < 0.4f ? _c[3] : u < 0.75f ? _c[4] : _c[5];
                float a = appear * (1f - contract) * (0.55f + 0.45f * u);
                p.Dot(x, y, col, a);
                if (u > 0.5f) p.Dot(x, y - 1f, _c[5], a * 0.6f);
                p.Glow(x, y, 4f, col, 0.22f * a);
            }

            // 中心最心一小点暖黄，亮度压低，不做白闪
            float hold = PxMath.Smooth(0.6f, 0.7f, _t) * (1f - PxMath.Smooth(0.8f, 1.0f, _t));
            if (hold > 0.01f) p.Dot(Cx, Cy, _c[5], 0.5f * hold);

            // 汇聚点一簇三撮自绘火舌（hot-first 色阶），随 hold 起落；不做白闪大盘
            if (hold > 0.15f)
            {
                var hot = PxFireLib.HotFirst(_c);
                var n = PxFireLib.NoiseAt(_t);
                float flick = PxFireLib.Flicker(n, 2);
                PxFireLib.FlameTongue(p, Cx - 1.6f, Cy + 1f, 4.2f * hold * flick, 1.2f, -0.5f, n, 42, hot,
                    PxFireLib.Layers, 0.45f, 1f);
                PxFireLib.FlameTongue(p, Cx, Cy + 1f, 5.6f * hold * flick, 1.3f, 0.3f, n, 58, hot,
                    PxFireLib.Layers, 0.45f, 1f);
                PxFireLib.FlameTongue(p, Cx + 1.6f, Cy + 1f, 3.8f * hold * flick, 1.2f, 0.5f, n, 74, hot,
                    PxFireLib.Layers, 0.45f, 1f);
            }
        }
    }
}
