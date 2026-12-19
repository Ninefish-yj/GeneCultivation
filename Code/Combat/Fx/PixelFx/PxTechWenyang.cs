using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 温养·Warmth Mend（px-tech-wenyang）：Boon·自身增益，火之引火·二阶。
    /// 动作母题：胸核沿 S 下行合口——WorldBox 单位垂手蓄势（预备）→ 双手抬至胸前聚起一点余温核
    /// → 火核贴体沿 S 形向下行进，双手缓缓收回、身体放松（主体）→ 核心在下端合口收束、亮一下
    /// → 薄热丝上升散尽，尾段留一点余温红点，收尾淡出。
    /// 现象保留：胸口余温往下走，伤口边缘被烘得收住，体表浮起一层薄薄热气；暖流带 3–4px 贴体 S 形下行，
    /// 伤口两侧暖边向中线靠、缝逐渐变窄，闭合处亮一点再冷下去。
    /// 112×100、原点 (56,84)、2.0s、30fps、贴地。
    /// </summary>
    public sealed class PxTechWenyang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-wenyang", "温养·Warmth Mend", 112, 100, 56, 84, 2.0f, 30, "ground");

        private const float Start = 0.18f;   // 胸口起温
        private const float SinkEnd = 1.30f; // 暖流沉到下身
        private const float Gone = 2.00f;

        // 暖流起止高度（局部 y，向上为负）；雾丝上下界
        private const float YTop = -24f;
        private const float YBot = -2f;
        private const float MistTop = -28f;
        private const float MistBot = -4f;

        private struct Wound
        {
            public float Y, TPass;
        }

        private struct Wisp
        {
            public float X0, Y0, B0, Life, Seed;
            public bool Tail;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _ember, _smoke;
        private readonly Wound[] _wounds;
        private readonly Wisp[] _wisps;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, 0f, -14f,  0f, -25f,  -8f, 25f,   8f, -14f,  8f, 14f,  -8f, 0.96f, // 垂手蓄势
            0.180f, 0f, -15f,  2f, -45f, -55f, 45f,  55f, -14f,  8f, 14f,  -8f, 1.00f, // 抬手胸前聚火
            0.550f, 0f, -15f,  0f, -30f, -15f, 30f,  15f, -15f,  9f, 15f,  -9f, 1.00f, // 暖流下行：双手收回
            0.850f, 0f, -13f,  8f, -35f, -45f, 35f,  45f, -18f, 10f, 18f, -10f, 0.94f, // 下端合口：双手按腹
            1.000f, 0f, -15f,  2f, -25f,  -8f, 25f,   8f, -14f,  8f, 14f,  -8f, 1.00f, // 回稳淡出
        };

        private static readonly float[] HeatKeys =
        {
            0.000f, 0.08f, 0.180f, 0.35f, 0.550f, 0.45f, 0.850f, 0.60f, 1.000f, 0.05f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.30f, 0.150f, 0.70f, 0.500f, 0.95f, 0.850f, 0.90f, 1.000f, 0.00f
        };

        public PxTechWenyang(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFE8C0"), PxColor.Hex("#FFB05A"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#C83E12"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#3A1008")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _ember = PxColor.Hex("#B03A10");
            _smoke = PxColor.Hex("#6B5A50");
            _seed = seed * 17 + 3;

            var r = new PxMath.Rng(seed * 17 + 3);

            // 三处伤口：沿躯干中线错开高度，TPass 是暖流经过该高度的时刻
            float[] wy = { -20f, -11f, -4f };
            _wounds = new Wound[wy.Length];
            for (int i = 0; i < wy.Length; i++)
            {
                float u = PxMath.Clamp((wy[i] - YTop) / (YBot - YTop));
                _wounds[i] = new Wound { Y = wy[i], TPass = Start + u * (SinkEnd - Start) };
            }

            // 上升薄热丝：体表断续上飘，错开起手时刻，互不成对；最后两条留到收尾
            _wisps = new Wisp[10];
            for (int i = 0; i < _wisps.Length; i++)
            {
                bool tail = i >= _wisps.Length - 2;
                _wisps[i] = new Wisp
                {
                    X0 = r.Range(-7.5f, 7.5f),
                    Y0 = r.Range(-28f, -5f),
                    B0 = tail ? 1.30f : 0.25f + 1.50f * r.Next(),
                    Life = tail ? 0.70f : r.Range(0.55f, 0.85f),
                    Seed = r.Int(0, 9000),
                    Tail = tail
                };
            }
        }

        /// <summary>暖流当前位置：未起手停在胸口，沉到底后停在下身。</summary>
        private void WarmAt(float t, out float x, out float y)
        {
            if (t <= Start) { x = 0f; y = YTop; return; }
            if (t >= SinkEnd) { x = 0f; y = YBot; return; }
            float u = PxMath.Clamp((t - Start) / (SinkEnd - Start));
            u = PxMath.OutSine(u);
            y = YTop + (YBot - YTop) * u;
            x = 1.4f * (float)Math.Sin((y + 24f) * 0.28f);
        }

        /// <summary>一段水平短划：从 x0 到 x1 逐像素铺色。</summary>
        private static void Seg(PxPainter p, float x0, float x1, float y, uint c)
        {
            int a = (int)Math.Ceiling(Math.Min(x0, x1));
            int b = (int)Math.Floor(Math.Max(x0, x1));
            for (int x = a; x <= b; x++) p.Px(x, y, c);
        }

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        /// <summary>背层：贴地暗影（标出贴体位置，不勾人体轮廓）。</summary>
        public void DrawBack(PxPainter p)
        {
            p.Ellipse(0f, 1f, 7f, 1.7f, _hot[6], 0.26f);
        }

        /// <summary>前层：骨架、体表雾丝、下行暖流带、伤口合拢、上升热丝、收尾余温红点。</summary>
        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Meta.Duration;
            float wx, wy;
            WarmAt(t, out wx, out wy);

            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, SinkEnd, 0.18f, 1.0f, _seed + 21, out float shx, out float shy);

            // —— 体表雾丝：2–3 条疏密不均的断丝，暖灰到暗橙，低透明度；不是均匀薄片 ——
            float mistK = PxMath.Smooth(0f, 0.25f, t) * (1f - PxMath.Smooth(1.70f, Gone, t));
            if (mistK > 0.02f)
            {
                float[] mx = { -5.5f, -1.5f, 5.0f };
                for (int s = 0; s < mx.Length; s++)
                {
                    for (float y = MistTop; y <= MistBot; y += 1f)
                    {
                        if (PxMath.Noise(y * 0.50f + s * 3.7f, 21 + s) < 0.03f) continue; // 断行
                        float v = (y - MistTop) / (MistBot - MistTop); // 0 顶 → 1 底
                        float sx = mx[s] + 0.25f * (float)Math.Sin(t * 1.4f + s * 2.1f)
                                         + 0.12f * (float)Math.Sin(y * 0.4f + s);
                        if (v < 0.5f)
                        {
                            p.Blend(sx, y, _smoke, (0.22f + 0.05f * v) * mistK);
                            p.Blend(sx + 1f, y, _smoke, 0.18f * mistK);
                        }
                        else
                        {
                            p.Px(sx, y, _hot[5]);
                            p.Px(sx + 1f, y, _hot[5]);
                        }
                    }
                }
            }

            // 主体骨架（暗暖剪影，暖流与伤口叠在体表）
            float sm = PxMath.Seg(u, 0.78f, 0.84f) * (1f - PxMath.Seg(u, 0.90f, 1.00f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.07f, 2, 0.52f, uu => DrawFigureLayer(p, uu, 0.85f * sm, heat, shx, shy));
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // —— 起手：胸口一点余温核聚起来 ——
            if (t < Start + 0.05f)
            {
                float k = PxMath.Clamp(1f - t / (Start + 0.05f));
                p.Glow(0f, YTop, 5f, _hot[3], 0.30f * k);
                p.Dot(0f, YTop, _hot[1], 0.88f * k);
            }

            // —— 主体：贴着体表的 3–4px 暖流带，沿 S 形往下淌，越往下越暗，外侧薄热晕 ——
            if (t > Start)
            {
                for (float y = YTop; y >= wy; y -= 1f)
                {
                    float uu = PxMath.Clamp((y - YTop) / (YBot - YTop)); // 0 上 → 1 下
                    float cx = 1.4f * (float)Math.Sin((y + 24f) * 0.28f);
                    uint core = uu < 0.45f ? _hot[1] : uu < 0.75f ? _hot[3] : _hot[5];
                    uint edge = uu < 0.50f ? _hot[2] : _hot[4];
                    p.Px(cx, y, core);
                    p.Px(cx - 1f, y, edge);
                    p.Px(cx + 1f, y, edge);
                    p.Px(cx - 2f, y, _hot[4]);
                    p.Px(cx + 2f, y, _hot[4]);
                    p.Px(cx - 3f, y, _hot[5]);
                    p.Px(cx + 3f, y, _hot[5]);
                    if (uu > 0.55f)
                    {
                        p.Blend(cx - 4f, y, _hot[6], 0.55f);
                        p.Blend(cx + 4f, y, _hot[6], 0.55f);
                    }
                }

                p.Glow(wx, wy, 8f, _hot[4], 0.28f);
                p.Dot(wx, wy, _hot[0], 0.92f);
                p.Dot(wx + 0.8f, wy + 0.6f, _hot[1], 0.70f);
            }

            // —— 伤口合拢：张开的缝 → 两侧暖边向中线靠、缝变窄 → 闭合处亮一下再冷下去 ——
            if (t >= _wounds[0].TPass - 0.01f)
            for (int i = 0; i < _wounds.Length; i++)
            {
                Wound w = _wounds[i];
                float age = t - w.TPass;
                if (age < 0f)
                {
                    // 张开：左右两段暗红边，中间留一道暗缝
                    Seg(p, -2.5f, -1f, w.Y, _hot[5]);
                    Seg(p, 1f, 2.5f, w.Y, _hot[5]);
                    p.Px(0f, w.Y, _hot[6]);
                }
                else if (age < 0.30f)
                {
                    // 收拢：内侧边向中线靠，缝由宽变窄，缝里透出的光集中到中线
                    float uu = age / 0.30f;
                    float inner = 2.5f - 2.0f * uu;
                    uint edge = PxColor.Mix(_hot[5], _hot[3], uu);
                    Seg(p, -2.5f, -inner, w.Y, edge);
                    Seg(p, inner, 2.5f, w.Y, edge);
                    Seg(p, -inner * 0.8f, inner * 0.8f, w.Y - 1f, edge);
                    Seg(p, -inner * 0.5f, inner * 0.5f, w.Y + 1f, edge);
                    p.Glow(0f, w.Y, 4f, _hot[2], 0.30f * uu);
                    p.Dot(0f, w.Y, _hot[2], 0.20f + 0.55f * uu);
                    if (uu > 0.35f) p.Dot(0f, w.Y - 1f, _hot[1], 0.55f * uu);
                }
                else if (age < 0.55f)
                {
                    // 已闭合：一段短暖边，中心亮点开一下，随后转暗
                    float k = 1f - (age - 0.30f) / 0.25f;
                    Seg(p, -1.2f, 1.2f, w.Y, PxColor.Mix(_hot[3], _hot[5], 1f - k));
                    p.Dot(0f, w.Y, _hot[k > 0.50f ? 2 : 5], 0.85f * k);
                }
                else
                {
                    // 收口完成：一点淡暖斑
                    float k = PxMath.Clamp(1f - (age - 0.55f) / 0.55f);
                    p.Dot(0f, w.Y, _hot[5], 0.42f * k);
                }
            }

            // 下端合口定格：暖流沉到底时核心亮一下（小冲击帧，无强震屏）
            PxStick.Impact(p, shx, -6f + shy, t, SinkEnd, 14f, 0.70f,
                PxColor.White, _hot[3], _hot[2], _seed + 31, 7, 0.20f);

            // —— 上升薄热丝：体表断续上飘，1px 暖灰偏橙、低透明度，不做蒸汽柱 ——
            for (int i = 0; i < _wisps.Length; i++)
            {
                Wisp w = _wisps[i];
                float life = w.Tail ? Gone - w.B0 : w.Life;
                float age = t - w.B0;
                if (age < 0f || age > life) continue;
                float k = 1f - age / life;
                float rise = 7f * age;
                float sway = 1.1f * (float)Math.Sin(age * 5.2f + w.Seed);
                float sx = w.X0 + sway;
                float sy = w.Y0 - rise;
                float a = 0.16f * k;
                if (a <= 0.02f) continue;
                p.Blend(sx, sy, _smoke, a);
                p.Blend(sx + sway * 0.4f, sy - 1.2f, _hot[5], a * 0.7f);
                if (k > 0.5f) p.Blend(sx - sway * 0.4f, sy - 2.2f, _smoke, a * 0.6f);
            }

            // —— 收尾：两三粒烬屑贴着下身慢慢飘，最后留一点余温红点 ——
            if (t > 1.10f)
            {
                for (int i = 0; i < 3; i++)
                {
                    float b0 = 1.10f + 0.18f * i;
                    float a2 = t - b0;
                    if (a2 < 0f || a2 > 0.7f) continue;
                    float k = 1f - a2 / 0.7f;
                    float ex = (i - 1) * 3.2f + 0.8f * (float)Math.Sin(t * 3.1f + i);
                    float ey = -4f - 9f * a2;
                    PxEmberBrush.Ember(p, ex, ey, k, 1f, _spark, 1.5f);
                }
            }

            if (t > 1.45f)
            {
                float k = PxMath.Clamp(1f - (t - 1.45f) / 0.50f);
                p.Dot(0f, -3f, _ember, 0.50f * k);
                p.Dot(2f, -2f, _hot[5], 0.35f * k);
            }
        }

        /// <summary>画一层骨架（heat 定色：灰 → 暗红 → 橙 → 白热）。</summary>
        private void DrawFigureLayer(PxPainter p, float uu, float alpha, float h, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(uu, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, h);
            uint core = h > 0.45f ? (h > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (h > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 12f * pose.Scale, _hot[2], 0.20f * alpha);
        }
    }
}
