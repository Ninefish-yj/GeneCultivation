using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 守薪·Guard the Hearth（px-tech-shouxin）：WorldBox 单位逐帧动作重做。
    /// 动作母题：旋身护火——WorldBox 单位旋身一转，双臂从身侧兜拢到身前，护住中央火苗；
    /// 身前浮起一层半椭圆暖壳（hold 定格 + 白闪小冲击），随后手臂稍松、护壳微光渐冷，余烬消散。
    /// 关键姿态链：中立预备 → 旋身挥臂（转身 + 错位残影 + 旋弧拖迹）→ 兜臂护姿定格
    /// → 松臂回弹 → 护壳余温淡出。
    /// 112×100、原点 (56,88)、2.2s、30fps、贴地。
    /// </summary>
    public sealed class PxTechShouxin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-shouxin", "守薪·Guard the Hearth", 112, 100, 56, 88, 2.2f, 30, "ground");

        private const float Dur = 2.20f;
        private const float Rise = 0.20f;      // 旋身起
        private const float CupAt = 0.55f;    // 兜臂落定
        private const float PeakEnd = 0.95f;  // 护姿定格结束
        private const float Gone = 2.20f;

        // 护壳半椭圆：中心 / 横半径 / 竖半径（底部开口）
        private const float ShellCY = -13f;
        private const float ShellRx = 13f;
        private const float ShellRy = 16f;

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember;
        private readonly int _seed;
        private float _t;

        // 壳面明灭火星：高低错开，不成对称两点
        private static readonly float[][] Spots =
        {
            new[] { 5.0f, -10f }, new[] { -4.0f, -16f },
            new[] { 1.5f, -21f }, new[] { -6.0f, -7f }
        };

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, 0f, -16f,  0f, -20f,  0f,  20f,  0f, -14f,  4f, 14f, -4f, 1.00f, // 中立预备
            0.180f, 0f, -16f, -6f, -70f,  0f,  70f,  0f, -15f,  5f, 15f, -5f, 1.00f, // 转体蓄势
            0.380f, 0f, -16f,  8f, -110f, 0f, 110f,  0f, -16f,  6f, 16f, -6f, 1.02f, // 旋身挥臂
            0.550f, 0f, -16f,  0f, -52f, 72f,  52f, -72f, -14f,  4f, 14f, -4f, 1.02f, // 兜臂护姿
            0.800f, 0f, -16f,  0f, -52f, 72f,  52f, -72f, -14f,  4f, 14f, -4f, 1.00f, // 护姿 hold
            1.050f, 0f, -16f,  2f, -30f, 20f,  30f, -20f, -14f,  4f, 14f, -4f, 1.00f, // 松臂回弹
            1.450f, 0f, -16f,  3f, -22f,  0f,  22f,  0f, -14f,  4f, 14f, -4f, 1.00f,
            1.000f, 0f, -16f,  3f, -22f,  0f,  22f,  0f, -14f,  4f, 14f, -4f, 1.00f,
        };

        public PxTechShouxin(uint[] palette = null, int seed = 7)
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
            _seed = seed * 17 + 5;
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>护壳总体显隐：旋流贴上、定帧最亮、收尾冷却。</summary>
        private float ShellK()
        {
            float inK = PxMath.Smooth(Rise, CupAt, _t);
            float cool = 1f - PxMath.Smooth(PeakEnd, Gone, _t);
            return inK * cool;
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
            return 1f - PxMath.Seg(_t, PeakEnd + 0.35f, Gone);
        }

        // ======================= 背层：脚边炭痕 =======================

        public void DrawBack(PxPainter p)
        {
            float k = ShellK();
            PxCharBrush.Patch(p, 0f, 0.5f, 8.5f, 1.6f, _seed + 17, _soot, _char, _ember, 0.10f + 0.22f * k);
        }

        // ======================= 前层：护火 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float k = ShellK();
            float fade = FadeK();
            if (fade <= 0.01f) return;

            // 1) 护壳内中央火苗：被护住的小簇
            DrawGuardedFlame(p, t, k, fade);

            // 2) 护壳半椭圆：暖雾 + 亮弧边 + 壳面火星
            DrawShell(p, t, k, fade);

            // 3) 旋身拖迹：转身期间一道绕身旋弧
            DrawSpinTrail(p, t, fade);

            // 4) 旋身残影：2 个错位淡骨架
            float sm = PxMath.Seg(u, 0.200f, 0.300f) * (1f - PxMath.Seg(u, 0.420f, 0.580f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.070f, 2, 0.50f, uu => DrawFigureLayer(p, uu, 0.80f * sm * fade, 0.40f));

            // 5) 主体骨架
            PxStick.Shake(t, CupAt, 0.20f, 1.6f, _seed + 21, out float shx, out float shy);
            float heat = 0.30f + 0.55f * k + 0.15f * PxStick.Hit(t, CupAt, 0.05f, 0.25f);
            DrawFigureLayer(p, u, fade, heat, shx, shy);

            // 6) 兜臂落定白闪小冲击 + 护壳脉环
            PxStick.Impact(p, shx, -13f + shy, t, CupAt, 13f, 0.95f, PxColor.White, _hot[2], _hot[1],
                _seed + 31, 8, 0.18f);
            if (k > 0.05f)
                PxStick.Ring(p, 0f, ShellCY, ShellRx + 3f * k, (ShellRx + 3f * k) * 0.55f, 1.2f,
                    _hot[3], 0.30f * k * fade, 0f, 0f, 1);

            // 7) 收尾一缕暖灰烟
            if (t > PeakEnd)
            {
                float sk = 1f - PxMath.Smooth(PeakEnd, Gone, t);
                float st = PxMath.Smooth(PeakEnd + 0.10f, Gone, t);
                p.Dot(-1f - 2f * st, -26f - 4f * st, _char, 0.18f * sk);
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

        /// <summary>壳内中央火苗：三小舌，随护壳亮度起伏。</summary>
        private void DrawGuardedFlame(PxPainter p, float t, float k, float fade)
        {
            float h = (3.5f + 5.5f * k);
            float[] off = { -3.5f, 0f, 3.5f };
            for (int i = 0; i < off.Length; i++)
            {
                float vh = i == 1 ? 1.12f : 0.78f;
                PxFlameBrush.Tongue(p, off[i], 0.5f, h * vh, 1.5f, off[i] * 0.02f,
                    _seed + 100 + i, t, _hot, 1f);
            }
            p.Glow(0f, -4f, 7f * k + 3f, _hot[2], 0.20f * k * fade);
            if (k > 0.6f) p.Dot(0f, -4f, _hot[0], 0.70f * k * fade);
        }

        /// <summary>半椭圆护壳：半透暖雾 + 上半弧亮边 + 壳面闪烁火星。</summary>
        private void DrawShell(PxPainter p, float t, float k, float fade)
        {
            if (k <= 0.02f) return;
            float pulse = 0.72f + 0.28f * (float)Math.Sin(t * 4.2f);

            // 暖雾芯
            p.Glow(0f, ShellCY, ShellRx * 0.95f, _hot[3], 0.16f * k * pulse * fade);

            // 上半弧亮边（底部开口）
            const int Steps = 24;
            for (int i = 0; i <= Steps; i++)
            {
                float th = 0.12f * (float)Math.PI + 0.76f * (float)Math.PI * i / Steps;
                float jag = 0.92f + 0.10f * (PxStick.HS(_seed, i, 3) * 0.5f);
                float x = ShellRx * jag * (float)Math.Cos(th);
                float y = ShellCY + ShellRy * jag * (float)Math.Sin(th);
                uint col = pulse > 0.8f ? _hot[1] : _hot[2];
                p.Dot(x, y, col, (0.45f + 0.35f * pulse) * k * fade);
                p.Dot(x, y + 0.8f, _hot[4], 0.30f * k * fade);
            }

            // 壳面明灭火星
            for (int i = 0; i < Spots.Length; i++)
            {
                float blink = 0.5f + 0.5f * (float)Math.Sin(t * 6.0f + i * 1.7f);
                float sk = blink * k * (0.70f + 0.30f * pulse);
                if (sk <= 0.04f) continue;
                p.Glow(Spots[i][0], Spots[i][1], 2.6f, _hot[3], 0.20f * sk * fade);
                p.Dot(Spots[i][0], Spots[i][1], blink > 0.72f ? _hot[1] : _hot[2], sk * fade);
            }
        }

        /// <summary>旋身拖迹：绕身一道扫过半圈的暖弧，随转身进度推进。</summary>
        private void DrawSpinTrail(PxPainter p, float t, float fade)
        {
            if (t < Rise || t > CupAt + 0.10f) return;
            float u = PxMath.Seg(t, Rise, CupAt);
            float a0 = -1.2f * (float)Math.PI;
            float a1 = a0 + (float)Math.PI * u;
            PxStick.Arc(p, 0f, -12f, 18f, a0, a1, _hot[3], 0.55f * (1f - u * 0.5f) * fade, 1f, 2f);
            PxStick.Arc(p, 0f, -12f, 15f, a0, a1, _hot[4], 0.30f * fade, 1f, 1f);
        }
    }
}
