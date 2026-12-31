using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火卷全身（flame-curl，九律被动·三拍演出）：受击——火焰自足底卷起包住全身：底部火圈先起，
    /// 两侧火舌螺旋上升并在头顶合拢成包裹式火冠；中空留出身体暗区，不填实心火柱；末尾收束升腾消散。
    /// 96×144、原点 (48,124)、时长 1.0s 一次性、地面背景。
    /// 纯特效层：无 actor 剪影，火舌按身体固定轮廓（宽 ~30、高 ~70）近似。
    /// </summary>
    public sealed class PxFlameCurl : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("flame-curl", "火卷全身", 96, 144, 48, 124, 1.0f, 30, "ground");

        private const float BodyH = 70f;

        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#fff2cc"), PxColor.Hex("#ffe28a"), PxColor.Hex("#ffd28a"), PxColor.Hex("#ff9a4c"),
            PxColor.Hex("#ff5a2a"), PxColor.Hex("#c9281f"), PxColor.Hex("#8a1f17"), PxColor.Hex("#4a1712")
        };

        private sealed class Spark
        {
            public float X, Vx, Vy, Phase, Life;
        }

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly List<Spark> _sparks = new List<Spark>();
        private float _t;

        public PxFlameCurl() : this(null, 57) { }

        public PxFlameCurl(uint[] palette = null, int seed = 57)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
            _r = new PxMath.Rng(seed);
            for (int i = 0; i < 8; i++)
            {
                _sparks.Add(new Spark
                {
                    X = _r.Range(-12f, 12f),
                    Vx = _r.Range(-6f, 6f),
                    Vy = -_r.Range(28f, 50f),
                    Phase = _r.Range(0f, PxMath.TAU),
                    Life = _r.Range(0.4f, 0.7f)
                });
            }
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
        }

        private void DrawTongue(PxPainter p, float bx, float h, float w, float bend, int seed, PxFireLib.NoiseFn n)
        {
            if (h < 1f) return;
            PxFireLib.FlameTongue(p, bx, 0f, h, w, bend, n, seed, _c, PxFireLib.Layers, 0.5f, 1.1f);
        }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(0.8f, 1.0f, _t);
            if (fade <= 0.01f) return;
            // 身后一团暖底光，轮廓随火舌高度
            float h = BodyH * PxMath.Smooth(0.15f, 0.7f, _t) * fade;
            p.Disc(0f, -h * 0.4f, 16f, _c[6], 0.14f * fade);
        }

        public void Draw(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(0.8f, 1.0f, _t);
            if (fade <= 0.01f) return;
            var n = PxFireLib.NoiseAt(_t);

            // 0–0.35s 底部火圈：两侧高、中间低
            float ringK = PxMath.Smooth(0f, 0.12f, _t);
            for (int x = -14; x <= 14; x += 2)
            {
                float side = Math.Abs(x) / 14f;
                float hb = (2.5f + 7.5f * side) * ringK;
                if (hb < 1f) continue;
                PxFireLib.FlameTongue(p, x, 0f, hb, 2.2f, 0f, n, 10 + x, _c, PxFireLib.Layers, 0.4f, 0.8f);
            }

            // 两侧火舌螺旋上升：0.15–0.7s 长到全身高，末尾收束
            float rise = PxMath.Smooth(0.15f, 0.7f, _t);
            float hSide = BodyH * rise * fade;
            if (hSide > 1f)
            {
                // 左、右主舌，各带一条内侧小舌；尖端向内合拢
                DrawTongue(p, -10f, hSide, 4.5f, 3.5f, 21, n);
                DrawTongue(p, 10f, hSide, 4.5f, -3.5f, 22, n);
                DrawTongue(p, -5f, hSide * 0.72f, 3f, 2f, 23, n);
                DrawTongue(p, 5f, hSide * 0.72f, 3f, -2f, 24, n);

                // 头顶火冠：0.5–0.8s 两条短舌向内卷，包住头顶
                float crownK = PxMath.Smooth(0.5f, 0.7f, _t) * fade;
                if (crownK > 0.01f)
                {
                    DrawTongue(p, -7f, 15f * crownK, 3f, 5f, 25, n);
                    DrawTongue(p, 7f, 15f * crownK, 3f, -5f, 26, n);
                }
            }

            // 上升火星：0.2–0.85s
            float spK = PxMath.Smooth(0.2f, 0.35f, _t) * (1f - PxMath.Smooth(0.85f, 1.0f, _t));
            if (spK > 0.01f)
            {
                foreach (var s in _sparks)
                {
                    float age = _t - 0.2f;
                    if (age < 0f) continue;
                    float x = s.X + s.Vx * age + (float)Math.Sin(age * 6f + s.Phase) * 1.2f;
                    float y = s.Vy * age;
                    float k = 1f - PxMath.Smooth(0f, s.Life, age);
                    if (k <= 0.01f) continue;
                    p.Dot(x, y, k > 0.5f ? _c[2] : _c[4], k * spK);
                    p.Glow(x, y, 4f, _c[3], 0.22f * k * spK);
                }
            }

            // 底部一团暖光
            p.Glow(0f, -2f, 14f, _c[4], 0.20f * fade);
        }
    }
}
