using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 添薪·Feed the Hearth（px-tech-tianxin）：WorldBox 单位逐帧动作重做。
    /// 动作母题：抛薪砸火三连——WorldBox 单位抬臂抛出一根薪柴（空中翻转抛物线）→ 砸落火堆 →
    /// 落点左中右三连炸点（各带白闪冲击帧、上窜火星与炭屑），火簇逐次涨高长宽，定帧最旺一拍后回落稳住。
    /// 关键姿态链：抬手预备 → 挥臂前抛（Snap 发力 + 残影）→ 随势前倾 → 收臂回稳 → 余烬消散。
    /// 112×100、原点 (56,88)、2.2s、30fps、贴地。
    /// </summary>
    public sealed class PxTechTianxin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tianxin", "添薪·Feed the Hearth", 112, 100, 56, 88, 2.2f, 30, "ground");

        private const float Dur = 2.20f;
        private const float ThrowAt = 0.18f;   // 挥臂发力
        private const float LogLaunch = 0.20f; // 薪柴出手
        private const float LogFly = 0.32f;    // 薪柴飞行时长
        private const float PeakEnd = 1.45f;
        private const float Gone = 2.20f;

        // 三连炸点：x 落点 / 时刻
        private static readonly float[] BurstX = { 0f, -10f, 10f };
        private static readonly float[] BurstT = { 0.52f, 0.72f, 0.92f };

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, 0f, -16f,  0f, -14f,  0f, 150f, 15f, -14f,  4f, 14f, -4f, 1.00f, // 抬手预备
            0.080f, 0f, -16f,  0f, -14f,  0f, 150f, 15f, -14f,  4f, 14f, -4f, 1.00f, // 预备 hold
            0.180f, 0f, -15f, 10f, -30f, 10f,  35f, -25f, -16f,  6f, 16f, -6f, 1.04f, // 挥臂前抛（Snap）
            0.320f, 0f, -15f, 14f, -26f,  8f,  18f, -10f, -17f,  6f, 17f, -6f, 1.02f, // 随势前倾
            0.500f, 0f, -16f,  2f, -18f,  0f,  20f,  0f, -14f,  4f, 14f, -4f, 1.00f, // 收臂回稳
            0.800f, 0f, -16f,  0f, -18f,  0f,  18f,  0f, -14f,  4f, 14f, -4f, 1.00f,
            1.000f, 0f, -16f,  1f, -20f,  0f,  20f,  0f, -14f,  4f, 14f, -4f, 1.00f,
        };

        public PxTechTianxin(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFF8E2"), PxColor.Hex("#FFE7A8"), PxColor.Hex("#FFC258"),
                PxColor.Hex("#FF9128"), PxColor.Hex("#D05711"), PxColor.Hex("#7E300B"),
                PxColor.Hex("#33110A")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFFBCC"), PxColor.Hex("#FFE07A"),
                PxColor.Hex("#FFA032"), PxColor.Hex("#E8601A")
            };
            _soot = PxColor.Hex("#33110A");
            _char = PxColor.Hex("#241006");
            _ember = PxColor.Hex("#D05711");
            _seed = seed * 17 + 3;
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>已炸落点比例（0→1），驱动火簇涨高铺宽。</summary>
        private float FedK()
        {
            int landed = 0;
            foreach (float bt in BurstT) if (_t >= bt) landed++;
            return PxMath.Clamp(landed / 3f);
        }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        private float FadeK()
        {
            return 1f - PxMath.Seg(_t, PeakEnd + 0.30f, Gone);
        }

        // ======================= 背层：脚下炭痕 =======================

        public void DrawBack(PxPainter p)
        {
            float fed = FedK();
            PxCharBrush.Patch(p, 0f, 0.5f, 6f + 8f * fed, 1.8f, _seed + 13, _soot, _char, _ember,
                0.14f + 0.30f * fed);
        }

        // ======================= 前层：薪柴 + 火簇 + 三连炸点 + 骨架 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float fed = FedK();
            float k = FadeK();
            if (k <= 0.01f) return;

            // 1) 火簇主体：随落点逐次抬高铺宽
            DrawFireCluster(p, t, fed, k);

            // 2) 空中翻转的薪柴
            DrawLog(p, t, k);

            // 3) 三连炸点：冲击白闪 + 火星 + 炭屑（首点带震屏）
            PxStick.Shake(t, BurstT[0], 0.22f, 2.0f, _seed + 21, out float shx, out float shy);
            for (int i = 0; i < BurstX.Length; i++)
            {
                PxStick.Impact(p, BurstX[i] + shx, -5f + shy, t, BurstT[i], 12f, 0.78f,
                    PxColor.White, _hot[2], _hot[1], _seed + 31 + i, 8, 0.18f);
                PxStick.Sparks(p, BurstX[i] + shx, -2f + shy, t, BurstT[i], 0.60f, 8,
                    -2.90f, -0.25f, 34f, 108f, 170f, _seed + 41 + i, _spark, 1f, 1.3f, -1f);
                PxStick.Shards(p, BurstX[i] + shx, -2f + shy, t - BurstT[i], 5,
                    -2.70f, -0.45f, 36f, 96f, 320f, _seed + 51 + i, 2.0f,
                    _hot[5], _hot[6], 1f, 1f, -1f, 0.55f);
            }

            // 4) 抛臂残影：挥臂前后 2 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.150f, 0.180f) * (1f - PxMath.Seg(u, 0.240f, 0.360f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.070f, 2, 0.50f, uu => DrawFigureLayer(p, uu, 0.85f * sm * k, 0.45f, shx, shy));

            // 5) 主体骨架
            float throwHeat = 0.30f + 0.70f * PxStick.Hit(t, ThrowAt, 0.04f, 0.30f);
            DrawFigureLayer(p, u, k, throwHeat, shx, shy);

            // 6) 收尾余烬上窜 + 一缕暖灰烟
            if (t > PeakEnd)
            {
                float sk = 1f - PxMath.Smooth(PeakEnd, Gone, t);
                float st = PxMath.Smooth(PeakEnd + 0.10f, Gone, t);
                p.Dot(-3f, -9f - 4f * st, _char, 0.22f * sk);
                p.Dot(-4f, -12f - 4f * st, _char, 0.14f * sk);
            }
        }

        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat, float shx = 0f, float shy = 0f)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, heat);
            uint core = heat > 0.45f ? (heat > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
        }

        /// <summary>火簇：五舌，居中高两侧渐矮；高度/宽度跟 fed。</summary>
        private void DrawFireCluster(PxPainter p, float t, float fed, float k)
        {
            float[] off = { -10f, -5f, 0f, 5f, 10f };
            float[] vh = { 0.72f, 0.92f, 1.12f, 0.92f, 0.72f };
            for (int i = 0; i < off.Length; i++)
            {
                float h = (4f + 13f * fed) * vh[i];
                if (h < 1.6f) continue;
                float lean = off[i] * 0.012f;
                PxFlameBrush.Tongue(p, off[i] * (0.75f + 0.45f * fed), 0.5f, h, 1.8f + 1.2f * fed,
                    lean, _seed + 100 + i, t, _hot, 1f);
            }
            float peak = PxMath.Bump(t, 0.18f, PeakEnd);
            p.Glow(0f, -1f, 5.5f + 3.5f * peak, _hot[2], 0.26f * k);
            if (peak > 0.55f) p.Dot(0f, -1f, _hot[0], 0.90f * peak * k);
        }

        /// <summary>抛出的薪柴：抛物线 + 空中翻转（旋转棱角块），落地后消失；带两道淡拖影。</summary>
        private void DrawLog(PxPainter p, float t, float k)
        {
            float age = t - LogLaunch;
            if (age < 0f || age > LogFly) return;
            float handX = 12f, handY = -24f, landX = 0f, landY = 0f;
            // 两道落后拖影
            for (int g = 2; g >= 1; g--)
            {
                float ga = age - 0.045f * g;
                if (ga <= 0f) continue;
                float gu = ga / LogFly;
                float gx = PxMath.Lerp(handX, landX, gu);
                float gy = PxMath.Lerp(handY, landY, gu) - 17f * (float)Math.Sin(Math.PI * gu);
                DrawLogBlock(p, gx, gy, ga * 22f, 5.4f, 2.6f, k * 0.30f * g);
            }
            float a = age / LogFly;
            float x = PxMath.Lerp(handX, landX, a);
            float y = PxMath.Lerp(handY, landY, a) - 17f * (float)Math.Sin(Math.PI * a);
            DrawLogBlock(p, x, y, age * 22f, 5.4f, 2.6f, k);
            // 出手轨迹淡线
            p.Line(handX, handY, x, y, _hot[5], 0.30f * k * (1f - a));
        }

        /// <summary>一块旋转薪柴：棕褐长身 + 炭暗描边 + 亮面短棱。</summary>
        private void DrawLogBlock(PxPainter p, float x, float y, float ang, float len, float wid, float a)
        {
            float c = (float)Math.Cos(ang), s = (float)Math.Sin(ang);
            var pts = new float[4][];
            pts[0] = new[] { x - c * len, y - s * len };
            pts[1] = new[] { x - s * wid, y + c * wid };
            pts[2] = new[] { x + c * len, y + s * len };
            pts[3] = new[] { x + s * wid, y - c * wid };
            p.Poly(pts, _hot[5], a);
            // 炭暗两头
            p.Dot(pts[0][0], pts[0][1], _char, a);
            p.Dot(pts[2][0], pts[2][1], _char, a);
            // 亮面棱
            p.Dot(x - c * len * 0.25f, y - s * len * 0.25f, _hot[3], 0.85f * a);
            p.Dot(x + c * len * 0.20f, y + s * len * 0.20f, _hot[4], 0.70f * a);
        }
    }
}
