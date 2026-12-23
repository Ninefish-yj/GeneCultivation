using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔骨横扫·Molten Sweep（px-tech-hengsao）：月牙横斩破甲特效。
    /// 母题：一道低压月牙横斩自身后左扫到身前右（前缘白热、后缘橙红），弧上崩出棱角碎甲与余烬；弧落处白闪冲击定格，
    /// 碎块甩落滚停，弧痕冷却成一道贴地扫痕，余韵散尽。
    /// 单位本身姿态由 ActorPosture 姿态控制器驱动，本特效只画月牙弧刃、速度线、碎甲、余烬、冲击帧、贴地弧痕等纯特效形状。
    /// 216×84、原点 (104,70)、1.2s 一次性、30fps、贴地。
    /// </summary>
    public sealed class PxTechHengsao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-hengsao", "熔骨横扫·Molten Sweep",
            216, 84, 104, 70, 1.2f, 30, "ground");

        private const float Dur = 1.20f;
        private const float WindupEnd = 0.24f;  // 后挽蓄势结束
        private const float HitAt = 0.40f;      // 弧锋扫到落端
        private const float HoldEnd = 0.56f;    // 随势定格结束
        private const float RecoverEnd = 0.85f; // 回弹结束
        private const float Gone = 1.20f;

        // 弧心 / 半径 / 压扁
        private const float CX = 0f, CY = -12f, R = 46f, SY = 0.36f;
        private const float A0 = (float)Math.PI + 0.55f; // 身后左
        private const float A1 = -0.55f;                  // 身前右
        private const float Span = A0 - A1;

        // 落端冲击点
        private const float Ix = 39f, Iy = -20f;

        private readonly uint[] _hot;
        private readonly uint _dust;
        private readonly uint[] _spark;
        private readonly int _seed;
        private float _t;

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.40f, 0.120f, 0.70f, 0.340f, 1.00f, 0.620f, 0.80f,
            0.900f, 0.30f, 1.000f, 0.05f
        };

        public PxTechHengsao(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.White, PxColor.Hex("#FFE8C0"), PxColor.Hex("#FFB05A"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#C83E12"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#3A1008")
            };
            _hot = PxColor.Fit(pal, 7);
            _dust = PxColor.Hex("#6B4A34");
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _seed = seed * 13 + 7;
        }

        public void Update(float dt) { _t += dt; }

        // ======================= 背层：贴地扫痕 =======================

        public void DrawBack(PxPainter p)
        {
            // 起手聚热（0–0.24s）：抬刃处一簇暖热光点 + 绕热火星，第 0 帧起就有像素
            if (_t <= HitAt)
            {
                float hx0 = CX + R * (float)Math.Cos(A0), hy0 = CY + R * (float)Math.Sin(A0) * SY;
                p.Circle(hx0, hy0, 4.2f, _hot[4], 1f);
                p.Circle(hx0, hy0, 2.8f, _hot[3], 1f);
                p.Dot(hx0 - 0.6f, hy0 - 0.6f, _hot[1], 1f);
                for (int i = 0; i < 8; i++)
                {
                    float ang = PxStick.H(_seed, i, 91) * PxStick.Tau + _t * 2.2f;
                    float rr = 6f + 4f * PxStick.H(_seed, i, 92) + 6f * _t;
                    p.Dot(hx0 + (float)Math.Cos(ang) * rr, hy0 + (float)Math.Sin(ang) * rr * 0.55f,
                        i % 2 == 0 ? _hot[2] : _hot[3], 1f);
                    p.Dot(hx0 + (float)Math.Cos(ang + 0.3f) * rr * 0.7f, hy0 + (float)Math.Sin(ang + 0.3f) * rr * 0.4f, _hot[4], 1f);
                }
                return;
            }
            // 扫过之后贴地留一道暗弧痕，随冷却退掉；收尾保留一点淡焦痕垫底
            float markK = 1f - PxMath.Smooth(HoldEnd + 0.20f, Gone, _t);
            p.Ellipse(0f, 0.6f, 20f, 1.6f, _hot[5], 0.14f);
            if (markK <= 0.01f) return;
            for (float s = 0f; s <= 1f; s += 0.03f)
            {
                ArcAt(s, out float mx, out float my);
                uint mark = PxMath.Noise(s * 18f, 41) > 0.5f ? _hot[5] : _hot[4];
                p.Dot(mx, my, mark, 0.55f * markK);
            }
            // 收束起贴地余烬垫底：焦痕 + 零散余烬点，随冷却压暗阶
            if (_t > HoldEnd)
            {
                uint cOuter = _t < RecoverEnd ? _hot[5] : _hot[6];
                uint cInner = _t < RecoverEnd ? _hot[4] : _hot[5];
                p.Ellipse(0f, 0.6f, 25f, 2.4f, cOuter, 1f);
                p.Ellipse(0f, 0.4f, 15f, 1.4f, cInner, 1f);
                for (int i = 0; i < 10; i++)
                {
                    float ex = -20f + 40f * PxStick.H(_seed, i, 71);
                    float ey = 0.4f + 1.6f * (PxStick.H(_seed, i, 72) - 0.5f);
                    p.Dot(ex, ey, i % 2 == 0 ? _hot[3] : _hot[4], 1f);
                }
            }
        }

        // ======================= 前层：横扫破甲 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            float alpha = PxStick.Key(t / Dur, PxStick.Ease.InOut, AlphaKeys);
            if (alpha <= 0.01f) return;

            PxStick.Shake(t, HitAt, 0.20f, 2.0f, _seed + 21, out float shx, out float shy);

            // 1) 月牙横斩：弧锋自身后左扫到身前右，2 道拖影
            DrawCrescent(p, t, alpha);

            // 2) 横扫速度线：发力瞬间横向束线
            float sl = PxMath.Seg(t, WindupEnd, HitAt) * (1f - PxMath.Seg(t, HitAt, HoldEnd + 0.08f));
            if (sl > 0.02f)
                PxStick.SpeedLines(p, 0f, -16f, 1f, 0f, 34f, 16f, 7, _seed + 11, _hot[3], 0.55f * sl * alpha);

            // 3) 落端白闪冲击定格
            PxStick.Impact(p, Ix + shx, Iy + shy, t, HitAt, 15f, 0.92f, PxColor.White, _hot[2], _hot[1],
                _seed + 31, 9, 0.20f);

            // 4) 弧上崩出的棱角碎甲 + 余烬
            PxStick.Shards(p, Ix, Iy, t - HitAt, 10, -0.20f, 2.40f, 40f, 110f, 340f, _seed + 51, 2.0f,
                _hot[4], _hot[6], 1f, 1f, -1f, 0.55f);
            PxStick.Sparks(p, Ix + shx, Iy + shy, t, HitAt, 0.40f, 18, -0.90f, 0.90f, 55f, 190f, 300f,
                _seed + 41, _spark, 1f, 1.3f, -1f);
        }

        /// <summary>弧上 s∈[0,1] 处的点位。</summary>
        private void ArcAt(float s, out float x, out float y)
        {
            float a = A0 - Span * s;
            x = CX + R * (float)Math.Cos(a);
            y = CY + R * (float)Math.Sin(a) * SY;
        }

        /// <summary>月牙横斩：弧锋推进，前缘白热芯、后缘橙红衬边；拖 2 道滞后重影。</summary>
        private void DrawCrescent(PxPainter p, float t, float alpha)
        {
            if (t < WindupEnd - 0.04f || t > RecoverEnd + 0.05f) return;
            float head;
            if (t <= HitAt)
            {
                head = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(t, WindupEnd, HitAt));
            }
            else
            {
                head = 1f;
            }
            float fade = 1f - PxMath.Seg(t, HoldEnd, RecoverEnd + 0.05f);
            if (fade <= 0.01f) return;

            float a1 = A0 - Span * head;
            float w = 10f * (0.35f + 0.65f * head);
            PxStick.Crescent(p, CX, CY, R, A0, a1, w, SY, _hot[0], _hot[2], _hot[4],
                alpha * fade, 2, 0.12f, 0.52f);

            // 弧锋落端亮核
            ArcAt(head, out float hx, out float hy);
            p.Glow(hx, hy, 7f, _hot[2], 0.22f * alpha * fade);
        }
    }
}
