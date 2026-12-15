using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 埋灰·Buried Ash（px-tech-maihui）：Boon·Buff，余烬不熄·二阶，自身增益。
    /// 现象：身上覆上一层灰，灰面下透出几点暗红，人影被灰吃掉一部分。
    /// 四拍：起手（灰从画面上方成片落下，2–3 层、疏密不均）→ 主体（落灰堆成一蓬不规则
    ///      粗糙灰壳，边缘不齐、带颗粒感）→ 定帧（壳缝里透出 5 点错开高度的暗红微光）
    ///      → 余韵（灰壳仍在，暗红点逐减）。
    /// 自上而下落灰，与拾烬的自下而上拉开；全程不画人形轮廓、不做对称双眼式排布，
    /// 用「灰壳 + 透光」表达被覆盖，不画人的形状。
    /// 造型全自绘：只调 <see cref="PxBrushAsh"/> 灰系原语与 PxPainter 通用手法。
    /// 112×100、原点 (56,84)、2.0s、30fps、贴地。
    /// </summary>
    public sealed class PxTechMaihui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-maihui", "埋灰·Buried Ash", 112, 100, 56, 84, 2.0f, 30, "ground");

        private const float CurtainEnd = 0.65f;
        private const float ShellEnd = 1.15f;
        private const float Gone = 2.00f;

        // 壳缝透光：五点错开高度与横位，不做左右对称、不挤成一团
        private static readonly float[][] Spots =
        {
            new[] { -3.6f, -7f }, new[] { 2.8f, -11f }, new[] { -1.8f, -14f },
            new[] { 3.2f, -6f }, new[] { -2.6f, -10f }
        };

        private struct Fall
        {
            public float X, Y0, LandY, Delay, Dur, Size, Ph, Layer;
        }

        private readonly uint[] _ash;
        private readonly uint _ember, _deep;
        private readonly Fall[] _falls;
        private float _t;

        public PxTechMaihui(uint[] palette = null, int seed = 7)
        {
            _ash = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#F2EAE0"), PxColor.Hex("#D8CBAE"), PxColor.Hex("#B0A088"),
                PxColor.Hex("#8A6A50"), PxColor.Hex("#6A2A10"), PxColor.Hex("#221008")
            }, 6);
            _ember = PxColor.Hex("#C04818");
            _deep = PxColor.Hex("#6A2A10");

            var r = new PxMath.Rng(seed * 17 + 3);

            // 自上方落下的灰幕：三层错峰，落点堆到灰壳高度
            _falls = new Fall[78];
            for (int i = 0; i < _falls.Length; i++)
            {
                int layer = i % 3;
                _falls[i] = new Fall
                {
                    X = r.Range(-24f, 24f),
                    Y0 = -34f + layer * 3f,
                    LandY = -6f - 6f * r.Next(),
                    Delay = 0.05f + 0.55f * r.Next(),
                    Dur = 0.30f + 0.25f * r.Next(),
                    Size = r.Range(1.1f, 1.7f),
                    Ph = r.Range(0f, PxMath.TAU),
                    Layer = layer
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：留空；落灰幕、灰壳与透光都在前层。</summary>
        public void DrawBack(PxPainter p) { }

        /// <summary>前层：上方落灰幕、堆成的粗糙灰壳、壳缝透光、尾段冷却。</summary>
        public void Draw(PxPainter p)
        {
            // —— 起手/主体：灰从上方成片落下，三层错峰、左右轻摆 ——
            foreach (var f in _falls)
            {
                float age = _t - f.Delay;
                if (age < 0f || age > f.Dur) continue;
                float v = PxMath.Clamp(age / f.Dur);
                float y = f.Y0 + (f.LandY - f.Y0) * v;
                float x = f.X + (float)Math.Sin(_t * 3.6f + f.Ph) * 0.9f * v;
                float k = 1f - 0.25f * v;
                PxBrushAsh.Grain(p, x, y, k, f.Size, _ash, f.Ph);
            }

            // —— 主体：落灰堆成一蓬不规则粗糙灰壳，边缘不齐、带颗粒感 ——
            float shellK = PxMath.Smooth(0.50f, ShellEnd, _t);
            shellK *= 1f - 0.20f * PxMath.Smooth(1.50f, Gone, _t);
            if (shellK > 0.02f)
            {
                PxBrushAsh.Column(p, 0f, 0f, 18f, 12f, 527, _ash, 0.76f * shellK,
                    0.26f, 1f, 0.13f);

                // 壳面颗粒：零星亮粒与暗粒叠在壳上，压出粗糙感
                for (int i = 0; i < 40; i++)
                {
                    float gx = (PxMath.Rand(527, i, 1) * 2f - 1f) * 9.5f;
                    float gy = -2f - 14f * PxMath.Rand(527, i, 2);
                    uint gc = PxMath.Rand(527, i, 3) > 0.5f ? _ash[1] : _ash[3];
                    p.Blend(gx, gy, gc, 0.60f * shellK);
                }
            }

            // —— 定帧：壳缝透出五点暗红，错开高度；末段逐减 ——
            if (_t > 0.70f)
            {
                float env = PxMath.Smooth(0.70f, 1.00f, _t)
                          * (1f - PxMath.Smooth(1.45f, 1.85f, _t));
                for (int i = 0; i < Spots.Length; i++)
                {
                    // 末段只留最亮的两点，其余先灭
                    float keep = _t > 1.55f ? (i < 2 ? 1f : 0.25f) : 1f;
                    float blink = 0.55f + 0.45f * (float)Math.Sin(_t * 4.6f + i * 1.7f);
                    PxBrushAsh.UnderGlow(p, Spots[i][0], Spots[i][1],
                        env * blink * keep * 0.80f, i % 2 == 0 ? _ember : _deep);
                }
            }

            // 脚边一薄层落灰
            PxBrushAsh.Patch(p, 0f, -0.5f, 10f, 1.6f, 613, _ash, 0.40f);
        }
    }
}
