using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 淬骨·Quenched Bone（px-tech-cuigu）：WorldBox 单位逐帧动作重做。
    /// 动作母题：硬壳逐片包身——WorldBox 单位立身抬手承接，一圈硬壳/骨甲片自身体四周逐片飞拢合拢，
    /// 一片片扣住躯干、肩臂、双腿与头颅；合壳后缝里透出橙光随呼吸明暗起伏，壳缘留翘边碎屑，
    /// 随后壳面由亮转冷成哑光，余温散尽。
    /// 关键姿态链：中立立身 → 抬手承接（双臂外抬）→ 甲片飞拢（双臂回落）→ 合壳锁定定格
    /// → 冷却回弹 → 余温淡出。
    /// 104×104、原点 (52,88)、2.4s、30fps、贴地自身。
    /// </summary>
    public sealed class PxTechCuigu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-cuigu", "淬骨·Quenched Bone", 104, 104, 52, 88, 2.4f, 30, "ground");

        private const float Dur = 2.40f;
        private const float Form = 0.30f;       // 甲片开始飞拢
        private const float Closed = 1.15f;     // 全部合壳
        private const float HoldEnd = 1.85f;   // 合壳定格结束
        private const float Gone = 2.40f;

        // 壳身椭圆（局部坐标，地面 y=0）
        private const float Cx = 0f, Cy = -16f;
        private const float Rx = 12f, Ry = 19f;
        private const int Plates = 8;

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f,  0f, -16f,  0f, -20f,  0f,  20f,  0f, -14f,  4f, 14f, -4f, 1.00f, // 中立立身
            0.180f,  0f, -16f,  0f, -40f,-10f,  40f, 10f, -14f,  4f, 14f, -4f, 1.02f, // 抬手承接
            0.500f,  0f, -16f,  0f, -14f, -6f,  14f,  6f, -14f,  4f, 14f, -4f, 0.98f, // 甲片飞拢、臂回落
            0.720f,  0f, -16f,  0f, -10f, -4f,  10f,  4f, -13f,  4f, 13f, -4f, 1.00f, // 合壳锁定
            0.900f,  0f, -16f,  0f, -10f, -4f,  10f,  4f, -13f,  4f, 13f, -4f, 1.00f, // 定格 hold
            1.000f,  0f, -16f,  1f, -16f,  0f,  16f,  0f, -14f,  4f, 14f, -4f, 0.98f,
        };

        // 体温（自身增益：不白炽，缝里透暖光）
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.10f, 0.300f, 0.22f, 0.550f, 0.42f, 0.750f, 0.46f,
            0.900f, 0.30f, 1.000f, 0.08f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.35f, 0.150f, 0.60f, 0.550f, 0.95f, 0.900f, 0.95f,
            0.960f, 0.55f, 1.000f, 0.00f
        };

        public PxTechCuigu(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFF0C8"), PxColor.Hex("#FFC66A"),
                PxColor.Hex("#FF8E2A"), PxColor.Hex("#D24A0E"), PxColor.Hex("#8A2A08"),
                PxColor.Hex("#2B0C05")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFFBD6"), PxColor.Hex("#FFDE8E"),
                PxColor.Hex("#FF9E3C"), PxColor.Hex("#C9480E")
            };
            _soot = PxColor.Hex("#3A1E12");
            _char = PxColor.Hex("#2B0C05");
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

        // ======================= 背层：脚边暗影 =======================

        public void DrawBack(PxPainter p)
        {
            p.Ellipse(Cx, 1f, Rx + 1f, 1.6f, _soot, 0.30f);
        }

        // ======================= 前层：逐片合壳 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);
            if (alpha <= 0.01f) return;

            float cool = 1f - PxMath.Smooth(HoldEnd, Gone, t);
            float closedK = PxMath.Smooth(Closed - 0.15f, Closed + 0.10f, t) * cool;

            // 1) 本体骨架（压在壳下，合壳后略暗）
            DrawFigureLayer(p, u, alpha * (0.55f - 0.25f * closedK), heat, 0f, 0f);

            // 2) 壳身暗填：合壳后一层哑光暖壳托住轮廓
            if (closedK > 0.02f)
            {
                uint shell = PxColor.Mix(_hot[5], _char, 0.35f * (1f - cool));
                p.Ellipse(Cx, Cy, Rx, Ry, shell, 0.55f * closedK);
            }

            // 3) 逐片飞拢：甲片自 1.75× 半径扣到 1.0×，错拍延迟
            for (int i = 0; i < Plates; i++)
            {
                float delay = Form + i * 0.105f;
                float pk = PxMath.Seg(t, delay, delay + 0.26f);
                if (pk <= 0.01f) continue;
                DrawPlate(p, i, PxMath.OutBack(pk), alpha * Math.Min(1f, pk * 2.2f), heat, cool);
            }

            // 3) 壳缝透橙光：合壳后沿轮廓缝一线暖光，呼吸起伏
            if (closedK > 0.03f)
            {
                float breath = 0.62f + 0.38f * (float)Math.Sin(t * 6.283f * 1.4f);
                float seamK = closedK * breath;
                p.Glow(Cx, Cy, Rx * 0.95f, _hot[2], 0.16f * seamK);
                const int Steps = 26;
                for (int i = 0; i <= Steps; i++)
                {
                    float ang = PxStick.Tau * i / Steps;
                    float x = Cx + Rx * (float)Math.Cos(ang);
                    float y = Cy - Ry * (float)Math.Sin(ang);
                    uint c = breath > 0.8f ? _hot[1] : _hot[3];
                    p.Dot(x, y, c, 0.50f * seamK);
                }
            }

            // 5) 壳缘翘边碎屑：合壳后三片略离壳面的小甲片
            if (closedK > 0.10f)
                DrawChips(p, closedK * cool);

            // 6) 收尾：壳面一点哑光余温
            if (cool < 0.6f)
            {
                float k = PxMath.Clamp(1f - cool);
                p.Dot(Cx - 3f, -4f, _hot[5], 0.40f * k);
            }
        }

        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, heat);
            uint core = heat > 0.45f ? (heat > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
        }

        /// <summary>一片壳甲：椭圆扇形块，自外半径扣到贴壳；内缘一条熔亮缝。</summary>
        private void DrawPlate(PxPainter p, int i, float snap, float alpha, float heat, float cool)
        {
            float ang = PxStick.Tau * i / Plates + PxStick.Tau / 4f; // 自顶部起顺时针
            float ca = (float)Math.Cos(ang), sa = (float)Math.Sin(ang);
            // 外→内半径：snap 0→1，外距 1.75×，贴壳 1.0×
            float r = 1.75f - 0.75f * snap;
            float cx = Cx + Rx * ca * r;
            float cy = Cy - Ry * sa * r;
            // 切向与外向
            float tx = -sa, ty = -ca;
            float nx = ca, ny = -sa;
            float hw = 4.3f, ht = 2.5f;

            var pts = new[]
            {
                new[] { cx + tx * hw + nx * ht, cy + ty * hw + ny * ht },
                new[] { cx - tx * hw + nx * ht, cy - ty * hw + ny * ht },
                new[] { cx - tx * hw - nx * ht, cy - ty * hw - ny * ht },
                new[] { cx + tx * hw - nx * ht, cy + ty * hw - ny * ht }
            };
            uint shell = PxColor.Mix(_hot[5], _char, 0.35f * (1f - cool));
            p.Poly(pts, shell, 0.92f * alpha);
            // 内缘熔亮缝（朝壳心一边）
            uint seam = heat > 0.30f ? _hot[3] : _hot[4];
            p.Line(pts[2][0], pts[2][1], pts[3][0], pts[3][1], seam, 0.65f * alpha);
            // 片面高光一点
            if (heat > 0.25f)
                p.Dot(cx - nx * 0.5f, cy - ny * 0.5f, _hot[4], 0.40f * alpha);
        }

        /// <summary>壳缘三片翘边碎屑：略离壳面，表明结了一层硬壳。</summary>
        private void DrawChips(PxPainter p, float k)
        {
            uint chip = PxColor.Mix(_char, _hot[5], 0.3f);
            var chips = new[]
            {
                new[] { new[] { -Rx + 1.5f, -3f }, new[] { -Rx + 5f, -4.5f }, new[] { -Rx + 4f, -1f } },
                new[] { new[] { Rx - 1.5f, -2f }, new[] { Rx - 5f, -3.5f }, new[] { Rx - 4.5f, -0.5f } },
                new[] { new[] { Rx - 3f, -8f },  new[] { Rx - 6.5f, -9f }, new[] { Rx - 5.5f, -6f } }
            };
            for (int i = 0; i < chips.Length; i++)
            {
                p.Poly(chips[i], chip, 0.85f * k);
                var q = chips[i];
                p.Line(q[0][0], q[0][1], q[1][0], q[1][1], _hot[4], 0.6f * k);
            }
        }
    }
}
