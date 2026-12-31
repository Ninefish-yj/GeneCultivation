using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雷系 18 条技巧共用的雷电图元母题库（新小类，不进基线大文件）。
    /// 全部走确定性 Rng + <see cref="PxLightningLib"/> 折线电弧 / <see cref="PxStick"/> 爆裂火星；
    /// 形体由分叉电弧、锯齿爆、索链、云团块、雷纹阵纹承担，不拿圆盘 / 圆环 / 光斑单独撑场面。
    /// 坐标口径：原点 = 脚下，y=0 地面、向上为负；画布 204×136。
    /// </summary>
    internal static class PxTechThunder
    {
        /// <summary>雷电色阶（hot-first 8 阶）：深紫影 → 电蓝 → 冰白。</summary>
        public static readonly uint[] Volt = PxLightningLib.Volt;

        /// <summary>抛射电火星（青白色，与紫弧区分）。</summary>
        public static readonly uint[] Plasma = PxLightningLib.Plasma;

        /// <summary>起势 → 发力 → 余韵 的整体包络（0..1）。</summary>
        public static float Env(float t, float dur, float rise = 0.12f, float fall = 0.30f)
        {
            return PxMath.Smooth(0f, rise, t) * (1f - PxMath.Smooth(dur - fall, dur, t));
        }

        /// <summary>一道分叉电弧：主干白芯、紫晕分层、沿途叉脉；k=0..1 亮度。</summary>
        public static void Bolt(PxPainter p, PxMath.Rng r, float x0, float y0, float x1, float y1,
            float k, float forks = 0.35f, float w = 1f, bool hero = false)
        {
            if (k <= 0.02f) return;
            var bolt = PxLightningLib.Zigzag(r, x0, y0, x1, y1, 0.26f, forks, w);
            PxLightningLib.Stroke(p, bolt, k, Volt, 1f, new PxStrokeOpts { Hero = hero });
        }

        /// <summary>命中爆裂：白芯锯齿爆 + 放射电火星（贴地，不堆椭圆盘）。</summary>
        public static void HitBurst(PxPainter p, PxMath.Rng r, float t, float x, float y,
            float size, float k, float sy = 0.85f)
        {
            if (k <= 0.02f) return;
            PxStick.Impact(p, x, y, t, 0f, size * Math.Max(0.35f, k), sy,
                Volt[7], Volt[5], Volt[4], r.Int(1, 99), 9, 0.22f);
            PxStick.Sparks(p, x, y, t, 0f, 0.5f, 12, -2.6f, 0.6f, 30f, 120f, 200f,
                r.Int(1, 99), Plasma, sy, 1.4f);
        }

        /// <summary>
        /// 绕体电弧链：沿一条竖直身体轴（y ∈ [-h, 0]）缠 n 圈游走的折线电弧，
        /// 用于缠筋 / 窜身 / 护脉 / 聚劲。strong 时圈更密、更亮、外圈再加一层游走弧。
        /// </summary>
        public static void BodyArcs(PxPainter p, PxMath.Rng r, float t, float h, float rad,
            float k, int count, bool strong, float phase)
        {
            if (k <= 0.02f) return;
            for (int i = 0; i < count; i++)
            {
                float f = (i + 0.5f) / count;
                float y = -h * f;
                float a0 = phase + t * 2.2f + i * 1.7f;
                float x0 = (float)Math.Cos(a0) * rad;
                float x1 = (float)Math.Cos(a0 + 1.9f) * rad;
                float y0 = y + (float)Math.Sin(a0) * 2.2f;
                float y1 = y + (float)Math.Sin(a0 + 1.9f) * 2.2f;
                Bolt(p, r, x0, y0, x1, y1, k * (0.7f + 0.3f * f), 0.25f, 1f, i == 0 && strong);
            }
            if (strong)
            {
                // 外圈一道更大的游走弧，强化蓄能压迫感
                float a = phase + t * 1.4f;
                float x0 = (float)Math.Cos(a) * rad * 1.35f;
                float x1 = (float)Math.Cos(a + 2.4f) * rad * 1.35f;
                Bolt(p, r, x0, -h * 0.5f, x1, -h * 0.5f, k * 0.6f, 0.3f, 1f, false);
            }
        }

        /// <summary>
        /// 像素雷云团块：一团翻滚的积云（深色云腹 + 浅亮顶缘），云内一道断续电光；
        /// rain=true 时云下甩落雨丝与小电点。云形由分层块面 + 噪声齿边承担，不靠圆盘堆叠。
        /// </summary>
        public static void Cloud(PxPainter p, PxMath.Rng r, float t, float cx, float topY,
            float halfW, float k, bool rain)
        {
            if (k <= 0.02f) return;
            // 顶部五瓣鼓包：中瓣最高、两侧依次收矮，瓣间留缝，构成可辨的积云轮廓
            float[][] lobes =
            {
                new[] { -0.80f, 0.45f }, new[] { -0.40f, 0.75f }, new[] { 0f, 1.00f },
                new[] { 0.40f, 0.75f }, new[] { 0.80f, 0.45f }
            };
            float belly = topY + halfW * 0.40f;

            p.Shade(cx - halfW - 2f, topY - 2f, cx + halfW + 2f, belly + 3f, (x, y, o) =>
            {
                bool inside = false;
                float topMost = float.MaxValue;
                foreach (var lb in lobes)
                {
                    float lx = cx + lb[0] * halfW;
                    float ly = belly - halfW * 0.10f;
                    float rx = halfW * 0.26f;
                    float ry = halfW * 0.34f * lb[1];
                    float dx = (x - lx) / rx, dy = (y - ly) / ry;
                    if (dx * dx + dy * dy <= 1f)
                    {
                        inside = true;
                        if (y < topMost) topMost = y;
                    }
                }
                if (!inside) return;
                // 噪声咬出齿边，避免规整椭圆轮廓
                if (PxMath.Noise2(x * 0.22f, y * 0.22f, 7) < -0.60f) return;
                // 鼓包上半部亮、云腹沉暗
                float mid = belly - halfW * 0.16f;
                uint col = y < mid ? Volt[4] : Volt[1];
                o.C = col;
                o.A = k;
            });

            // 云内电光：低频闪动，一到两短弧
            float flick = 0.5f + 0.5f * (float)Math.Sin(t * 5.1f + r.Int(1, 9));
            if (flick > 0.62f)
            {
                var rr = PxLightningLib.RngOf(r.Int(1, 999), (int)(t * 8f));
                Bolt(p, rr, cx - halfW * 0.25f, topY + 2f, cx + halfW * 0.1f, belly - 2f,
                    k * (flick - 0.5f) * 1.4f, 0.3f, 1f, false);
            }

            if (rain)
            {
                // 雨丝：自云腹下垂的细直线，参差错落；尾端缀小电点
                for (int i = 0; i < 7; i++)
                {
                    float rx = cx + r.Range(-halfW * 0.7f, halfW * 0.7f);
                    float len = r.Range(10f, 22f);
                    float sway = (float)Math.Sin(t * 6f + i) * 1.5f;
                    p.Line(rx, belly + 1f, rx + sway, belly + len, Volt[5], 0.6f * k);
                    if (i % 2 == 0) p.Dot(rx + sway, belly + len, Volt[7], 0.8f * k);
                }
            }
        }

        /// <summary>贴地雷纹阵：自中心分叉的锯齿电纹（深色焦底 + 紫亮纹芯），替代纯椭圆盘地台。</summary>
        public static void GroundVeins(PxPainter p, PxMath.Rng r, float t, float rx, float k, int branches)
        {
            if (k <= 0.02f) return;
            var cracks = PxImpactsLib.MakeCracks(r, branches, 10f, rx, 0.30f, 10f, 0.5f, 1f, 4f);
            PxImpactsLib.DrawCracks(p, cracks,
                c => c.Len * PxMath.OutCubic(PxMath.Seg(t, 0.05f, 0.45f)),
                d => PxMath.Clamp(1f - d / rx) * k,
                new[] { Volt[6], Volt[5], Volt[4], Volt[3] },
                PxImpactsLib.Soot, PxImpactsLib.Outline, k);
        }
    }
}
