using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 埋灰·Buried Ash（px-tech-maihui）：WorldBox 单位逐帧动作重做。
    /// 母题：灰从上落下，堆起来把人半埋住。
    /// 关键姿态链：正面站立（预备：稀疏灰幕自上方落下）
    /// → 收势半蹲（主体：灰成片落下，灰堆自脚踝爬到小腿、膝盖，人双臂内收）
    /// → 半埋定帧（hold：灰壳盖住下半身，壳缝透出五点错开高度的暗红微光）
    /// → 余韵（灰壳渐冷、暗红点逐减，灰屑回落淡出）。
    /// 112×100、原点 (56,84)、2.0s、30fps、贴地。
    /// </summary>
    public sealed class PxTechMaihui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-maihui", "埋灰·Buried Ash", 112, 100, 56, 84, 2.0f, 30, "ground");

        private const float Dur = 2.00f;
        private const float FallEnd = 0.70f;
        private const float ShellEnd = 1.10f;
        private const float HoldEnd = 1.55f;
        private const float Gone = 2.00f;

        // 壳缝透光：五点错开高度与横位，不做左右对称
        private static readonly float[][] Spots =
        {
            new[] { -3.6f, -7f }, new[] { 2.8f, -11f }, new[] { -1.8f, -14f },
            new[] { 3.2f, -6f }, new[] { -2.6f, -10f }
        };

        private struct Fall
        {
            public float X, Delay, Dur, Size, Ph, Layer;
        }

        private readonly uint[] _ash;
        private readonly uint _ember, _deep;
        private readonly Fall[] _falls;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, 0f, -16f, 2f, -32f, -10f, 32f, -10f, -10f, 8f, 10f, -8f, 1.00f, // 正面站立
            0.400f, 0f, -13f, 4f, -38f, -16f, 38f, -16f, -14f, 12f, 14f, -12f, 0.94f, // 收势半蹲
            0.750f, 0f, -13f, 3f, -34f, -14f, 34f, -14f, -12f, 10f, 12f, -10f, 0.94f, // 灰堆上爬
            1.100f, 0f, -14f, 2f, -30f, -12f, 30f, -12f, -10f, 8f, 10f, -8f, 0.96f,  // 半埋定帧
            1.550f, 0f, -14f, 3f, -28f, -10f, 28f, -10f, -10f, 8f, 10f, -8f, 0.95f,  // 余韵静立
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.35f, 0.400f, 0.85f, 1.100f, 1.00f, 1.550f, 0.90f,
            1.800f, 0.40f, 1.000f, 0.00f
        };

        public PxTechMaihui(uint[] palette = null, int seed = 7)
        {
            _ash = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#F2EAE0"), PxColor.Hex("#D8CBAE"), PxColor.Hex("#B0A088"),
                PxColor.Hex("#8A6A50"), PxColor.Hex("#6A2A10"), PxColor.Hex("#221008")
            }, 6);
            _ember = PxColor.Hex("#C04818");
            _deep = PxColor.Hex("#6A2A10");
            _seed = seed * 17 + 3;

            // 自上方落下的灰幕：三层错峰，落点埋进灰壳
            _falls = new Fall[70];
            for (int i = 0; i < _falls.Length; i++)
            {
                int layer = i % 3;
                _falls[i] = new Fall
                {
                    X = PxStick.H(_seed, i, 1) * 44f - 22f,
                    Delay = 0.05f + 0.60f * PxStick.H(_seed, i, 2),
                    Dur = 0.30f + 0.30f * PxStick.H(_seed, i, 3),
                    Size = 1.1f + 0.6f * PxStick.H(_seed, i, 4),
                    Ph = PxStick.H(_seed, i, 5) * PxStick.Tau,
                    Layer = layer
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        // ======================= 背层：脚下一薄层落灰 =======================

        public void DrawBack(PxPainter p)
        {
            float k = 1f - PxMath.Seg(HoldEnd, Gone, _t);
            PxBrushAsh.Patch(p, 0f, -0.5f, 13f, 1.8f, _seed + 6, _ash, 0.40f * k);
        }

        // ======================= 前层：骨架 + 灰壳 + 落灰 + 透光 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            // 灰堆覆起进度（0→1），1.55 后渐冷
            float cover = PxMath.Seg(t, 0.35f, ShellEnd);
            cover *= 1f - 0.18f * PxMath.Seg(HoldEnd, Gone, t);
            float shellK = PxMath.Smooth(0.50f, ShellEnd, t)
                * (1f - 0.22f * PxMath.Seg(1.50f, Gone, t));

            // 姿态残影（smear）：收势半蹲段 2~3 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.300f, 0.400f) * (1f - PxMath.Seg(u, 0.600f, 0.750f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.075f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.85f * sm));

            // 1) 骨架（下半身随后被灰壳盖住）
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha);

            // 2) 壳缝透出的暗红微光（先画，被灰壳压住）
            DrawEmbers(p, t);

            // 3) 不规则灰壳：自下而上覆起，盖住双腿
            if (shellK > 0.02f)
                PxBrushAsh.Column(p, 0f, 0f, 16f, 13f, _seed + 11, _ash, 0.90f * shellK,
                    0.22f, cover, 0.08f);

            // 4) 落灰幕：三层错峰、左右轻摆，落进灰壳
            foreach (var f in _falls)
            {
                float age = t - f.Delay;
                if (age < 0f || age > f.Dur) continue;
                float v = PxMath.Clamp(age / f.Dur);
                float y = -38f + f.Layer * 3f + (-10f - (-38f)) * v;
                float x = f.X + (float)Math.Sin(t * 3.6f + f.Ph) * 0.9f * v;
                float k = 1f - 0.25f * v;
                PxBrushAsh.Grain(p, x, y, k, f.Size, _ash, f.Ph);
            }

            // 5) 壳面颗粒：零星亮粒与暗粒压出粗糙感
            if (shellK > 0.02f)
            {
                for (int i = 0; i < 26; i++)
                {
                    float gx = (PxStick.H(_seed, i, 21) * 2f - 1f) * 9.5f;
                    float gy = -2f - 12f * PxStick.H(_seed, i, 22);
                    uint gc = PxStick.H(_seed, i, 23) > 0.5f ? _ash[1] : _ash[3];
                    p.Blend(gx, gy, gc, 0.60f * shellK);
                }
            }
        }

        /// <summary>画一层骨架（冷褐灰，无白热核心）。</summary>
        private void DrawFigureLayer(PxPainter p, float u, float alpha)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            PxStick.DrawFigure(p, pose, _ash[3], 0u, alpha, 2);
        }

        /// <summary>定帧：壳缝五点暗红；末段只留最亮两点，其余先灭。</summary>
        private void DrawEmbers(PxPainter p, float t)
        {
            if (t < 0.70f) return;
            float env = PxMath.Smooth(0.70f, 1.00f, t)
                      * (1f - PxMath.Smooth(1.45f, 1.85f, t));
            for (int i = 0; i < Spots.Length; i++)
            {
                float keep = t > 1.55f ? (i < 2 ? 1f : 0.25f) : 1f;
                float blink = 0.55f + 0.45f * (float)Math.Sin(t * 4.6f + i * 1.7f);
                PxBrushAsh.UnderGlow(p, Spots[i][0], Spots[i][1],
                    env * blink * keep * 0.80f, i % 2 == 0 ? _ember : _deep);
            }
        }
    }
}
