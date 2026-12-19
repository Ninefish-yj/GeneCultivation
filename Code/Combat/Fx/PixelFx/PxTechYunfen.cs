using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 云焚·Cloud Burn（px-tech-yunfen）：WorldBox 单位逐帧动作重做。
    /// 动作母题：天空被烧出焦斑，焦斑里滴落火滴。
    /// 关键姿态链：立身（预备）→ 抬手指天、微仰身（蓄势）→ 维持指天注视火滴坠落（主体）→
    /// 手收回、身形回稳 → 火面逐颗塌尽，天幕焦斑留到最后（余韵）。火滴隔一段落一颗，坠向地面，
    /// 落地塌成小片火面与炭痕；不画连片地面火池，不画字形。
    /// 200×116、原点 (100,100)、3.0s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechYunfen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yunfen", "云焚·Cloud Burn", 200, 116, 100, 100, 3.0f, 30, "ground");

        private const float Dur = 3.00f;
        private const float PatchGrow = 0.25f; // 天幕焦斑铺开用时
        private const float Gone = 3.00f;

        // 天幕焦斑：中心高度与名义半宽/半高
        private const float Cy = -74f;
        private const float Rx = 48f;
        private const float Ry = 12f;

        private const float SkyY = -74f;   // 火滴从天幕焦斑里落下的高度
        private const float Gravity = 120f;

        private struct Drop
        {
            public float X0, B0, LandT, Seed;
        }

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f,  0f, -16f,  0f, -16f,  0f,  16f,  0f, -12f,  0f, 12f,  0f, 1.00f, // 立身
            0.050f,  0f, -16f, -2f, -20f,  0f,  70f,  0f, -12f,  0f, 12f,  0f, 0.98f, // 抬手起步
            0.120f,  0f, -16f, -6f, -22f,  0f, 172f, -8f, -14f,  4f, 14f, -4f, 0.96f, // 指天仰身
            0.400f,  0f, -16f, -4f, -24f,  0f, 160f, -6f, -14f,  4f, 14f, -4f, 0.97f, // 维持指天
            0.700f,  0f, -16f,  2f, -20f,  0f,  26f,  0f, -13f,  3f, 13f, -3f, 0.98f, // 手收回
            1.000f,  0f, -16f,  0f, -16f,  0f,  16f,  0f, -12f,  0f, 12f,  0f, 1.00f,
        };

        private static readonly float[] HeatKeys =
        {
            0.000f, 0.10f, 0.120f, 0.35f, 0.400f, 0.45f, 0.700f, 0.20f, 1.000f, 0.06f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.85f, 0.400f, 0.92f, 0.800f, 0.55f, 0.950f, 0.22f, 1.000f, 0.07f
        };

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember, _smoke;
        private readonly Drop[] _drops;
        private readonly float[] _riseOff;
        private readonly int _seed;
        private float _t;

        public PxTechYunfen(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFFBE0"), PxColor.Hex("#FFE8A0"),
                PxColor.Hex("#FFC070"), PxColor.Hex("#FF8A38"), PxColor.Hex("#C04010"),
                PxColor.Hex("#3A0F06")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFECC0"),
                PxColor.Hex("#FFC070"), PxColor.Hex("#E06A18")
            };
            _soot = PxColor.Hex("#3E2118");
            _char = PxColor.Hex("#1E0D06");
            _ember = PxColor.Hex("#B03A10");
            _smoke = PxColor.Hex("#6B5A50");

            var r = new PxMath.Rng(seed * 17 + 3);

            // 火滴：隔 0.30s 落一颗，落点沿地面中段错开；落地时间按自由落体算
            float[] landX = { -46f, -20f, 4f, 26f, 48f };
            float fall = -SkyY;
            float landT = (float)Math.Sqrt(2f * fall / Gravity);
            _drops = new Drop[landX.Length];
            for (int i = 0; i < _drops.Length; i++)
            {
                _drops[i] = new Drop
                {
                    X0 = landX[i] + r.Range(-3f, 3f),
                    B0 = 0.30f + 0.30f * i,
                    LandT = landT,
                    Seed = r.Int(0, 9000)
                };
            }

            // 天幕里慢慢飘起的余烬相位
            _riseOff = new float[3];
            for (int i = 0; i < _riseOff.Length; i++) _riseOff[i] = r.Range(0f, Gone);

            _seed = seed * 17 + 3;
        }

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        // ======================= 背层：天幕焦斑、落点炭痕 =======================

        public void DrawBack(PxPainter p)
        {
            float grow = PxMath.OutQuad(PxMath.Clamp(_t / PatchGrow));
            float rx = Rx * grow, ry = Ry * grow;
            if (rx > 1f && ry > 1f)
            {
                for (int x = (int)-Rx - 6; x <= Rx + 6; x++)
                {
                    for (int y = (int)Cy - (int)Ry - 4; y <= (int)Cy + (int)Ry + 4; y++)
                    {
                        float rr = (float)Math.Sqrt((x / rx) * (x / rx) + ((y - Cy) / ry) * ((y - Cy) / ry));
                        float edge = 1f + 0.24f * (PxMath.Noise2(x * 0.22f, y * 0.22f, 11) - 0.5f) * 2f;
                        if (rr > edge) continue;
                        // 内部留噪声小孔：焦斑不是一块实心矩形
                        if (PxMath.Noise2(x * 0.31f, y * 0.31f, 7) < 0.18f) continue;

                        uint c = _hot[6];
                        if (rr > 0.72f) c = _soot;
                        // 零星暗红余烬嵌在焦斑里
                        if (PxMath.Hash(x, y) % 17 == 0) c = _ember;
                        p.Px(x, y, c);
                    }
                }
            }

            // 落点炭痕：火面塌下后留下的小炭摊，不连片
            for (int i = 0; i < _drops.Length; i++)
            {
                Drop d = _drops[i];
                float age2 = _t - d.B0 - d.LandT;
                if (age2 < 0f) continue;
                float heat = PxMath.Clamp(1f - age2 / 0.85f);
                PxCharBrush.Patch(p, d.X0, 0.5f, 5f, 1.6f, 311 + i * 17, _soot, _char, _ember, heat);
            }
        }

        // ======================= 前层：WorldBox 单位 + 火滴 + 火面 + 余韵 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            // 1) 主体骨架（指天注视姿态）
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat);

            // 2) 坠落火滴：从天幕焦斑里一颗一颗坠下，带短拖线
            for (int i = 0; i < _drops.Length; i++)
            {
                Drop d = _drops[i];
                float age = t - d.B0;
                if (age < 0f || age > d.LandT) continue;

                float fall = 0.5f * Gravity * age * age;
                float y = SkyY + fall;
                float x = d.X0 + 2.6f * (float)Math.Sin(age * 3.2f + d.Seed);
                float vy = Gravity * age;
                float k = 1f - age / d.LandT;
                PxEmberBrush.Spark(p, x, y, 0f, vy, k, _spark);
            }

            // 3) 落地小火面：每颗塌成两簇矮火，随热度塌尽
            for (int i = 0; i < _drops.Length; i++)
            {
                Drop d = _drops[i];
                float age2 = t - d.B0 - d.LandT;
                if (age2 < 0f || age2 > 0.85f) continue;
                float h = PxMath.Clamp(1f - age2 / 0.85f);
                float flick = 0.85f + 0.30f * PxMath.Noise(t * 6.1f + d.Seed, 611 + i);

                float h1 = (2.6f + 2.2f * PxMath.Rand(733, i, 3)) * h * flick;
                float h2 = (1.8f + 1.6f * PxMath.Rand(733, i, 5)) * h * flick;
                if (h1 > 1.4f)
                    PxFlameBrush.Tongue(p, d.X0 - 1.4f, 0.5f, h1, 1.5f, -0.25f, 500 + i, t, _hot, 0.5f);
                if (h2 > 1.4f)
                    PxFlameBrush.Tongue(p, d.X0 + 1.5f, 0.5f, h2, 1.4f, 0.30f, 700 + i, t, _hot, 0.5f);

                // 火面里蹦出的一星半点
                if (h > 0.4f && i % 2 == 0)
                {
                    PxEmberBrush.Ember(p, d.X0 + (float)Math.Sin(t * 4f + d.Seed) * 2f,
                        -2f - 2f * h, h, 0.9f, _spark, 2f);
                }
            }

            // 4) 天幕焦斑里慢慢飘起的余烬：低、慢、暗
            for (int i = 0; i < _riseOff.Length; i++)
            {
                float age = PxMath.Wrap(t + _riseOff[i], Gone);
                float life = 1.4f;
                if (age > life) continue;
                float k = 1f - age / life;
                float ex = (i - 1) * 22f + 4f * (float)Math.Sin(age * 2.2f + i);
                float ey = Cy - 2f - 6f * age;
                PxEmberBrush.Ember(p, ex, ey, k, 0.9f, _spark, 0f);
            }

            // 5) 落点升起的薄烟：暖灰，一缕断续，不发青
            for (int i = 0; i < _drops.Length; i++)
            {
                Drop d = _drops[i];
                float age2 = t - d.B0 - d.LandT;
                if (age2 < 0f || age2 > 0.7f) continue;
                float k = 1f - age2 / 0.7f;
                float sx = d.X0 + 1.2f * (float)Math.Sin(age2 * 3.4f + d.Seed);
                float sy = -2f - 5f * age2;
                p.Blend(sx, sy, _smoke, 0.18f * k);
                if (k > 0.5f) p.Blend(sx - 0.8f, sy - 1.6f, _smoke, 0.12f * k);
            }
        }

        /// <summary>画一层骨架（heat 定色：灰 → 暗红 → 橙 → 白热）。</summary>
        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            uint body = HeatColor(_hot, heat);
            uint core = heat > 0.45f ? (heat > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (heat > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 8f * pose.Scale, _hot[2], 0.20f * alpha);
        }
    }
}
