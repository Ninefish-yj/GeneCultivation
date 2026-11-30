// ============================================================
// 超神·法相（v1.0.7）
//
// 参考《执道境·诸星绕身》18~23 秒：超神成道时，脚下先浮起一层金尘，
// 随后一件巨大的灰白长袍从地里撑起，收束成一尊覆盖半个屏幕的人形，
// 双手在腹前交叠，最后被星空吞掉。
//
// 本文件只放能脱离 Unity 单测的曲线：
//   · 躯干生长（底部 pivot，0.22 → 1.0，easeOutCubic）；
//   · 整体透明度包络（抬起 → 悬停 → 平方退场）；
//   · 12 条飘带的展开延迟、扇形角、长度与宽度；
//   · 胸口光核脉动、腰间金穗摆动、退场时的轻微放大。
//
// 所有尺寸以「世界格」为单位，运行时再乘单位缩放。
// ============================================================
using System;

namespace Code.Combat.Fx
{
    internal static class DharmaFigure
    {
        /// <summary>挂载门槛：13 阶超神成道。</summary>
        internal const int MinTier = 13;

        /// <summary>整场演出时长（秒）。</summary>
        internal const float Duration = 5.4f;

        /// <summary>躯干从地里撑到满的时间。</summary>
        internal const float GrowSeconds = 2.0f;

        /// <summary>开始退场的时刻。</summary>
        internal const float FadeStart = 4.2f;

        /// <summary>飘带条数。用 readonly 而非 const：Spread 里保留了 RibbonCount≤1 的除零防御，
        /// 写成 const 会让编译器把该分支判为不可达（CS0162）。</summary>
        internal static readonly int RibbonCount = 12;

        /// <summary>躯干高度（腰 → 头顶，格）。</summary>
        internal const float Height = 11f;

        /// <summary>飘带长度基准（腰 → 地面，格）。</summary>
        internal const float RibbonLength = 9.5f;

        /// <summary>腰部离地高度（格）：躯干底边与飘带挂点都在这。</summary>
        internal const float WaistHeight = 9f;

        /// <summary>胸口气核离地高度（格）。</summary>
        internal const float CoreHeight = 14.6f;

        /// <summary>该阶位是否会演法相。</summary>
        internal static bool AnyForTier(int pTier)
        {
            return pTier >= MinTier;
        }

        /// <summary>
        /// 躯干生长比例：0.22 起，smoothstep 到 1.0（2 秒长成）。
        /// 慢起慢收，观感是"从地里长起来"，不是"淡入一张图"。
        /// </summary>
        internal static float Grow(float pAge)
        {
            if (pAge <= 0f) return 0.22f;
            float k = pAge / GrowSeconds;
            if (k >= 1f) return 1f;
            // smoothstep：起步与收尾都柔和，观感是"从地里慢慢长起来"
            float e = k * k * (3f - 2f * k);
            return 0.22f + 0.78f * e;
        }

        /// <summary>
        /// 整体透明度（0..0.82）：0.55 秒抬起，4.2 秒开始退场，
        /// 退场用平方，让人形"散进星云"而不是"被关灯"。
        /// </summary>
        internal static float Alpha(float pAge)
        {
            if (pAge <= 0f || pAge >= Duration) return 0f;
            float rise = pAge >= 0.55f ? 1f : pAge / 0.55f;
            if (pAge <= FadeStart) return 0.82f * rise;
            float fall = 1f - (pAge - FadeStart) / (Duration - FadeStart);
            if (fall <= 0f) return 0f;
            return 0.82f * rise * fall * fall;
        }

        /// <summary>退场时的轻微放大（1.00 → 1.06），配合淡出像"化开"。</summary>
        internal static float Expand(float pAge)
        {
            if (pAge <= FadeStart) return 1f;
            float k = (pAge - FadeStart) / (Duration - FadeStart);
            if (k >= 1f) return 1.06f;
            return 1f + 0.06f * k;
        }

        /// <summary>第 i 条飘带的展开进度：0.30 秒起，每条错开 55ms。</summary>
        internal static float RibbonGrow(int pIndex, float pAge)
        {
            float start = 0.30f + pIndex * 0.055f;
            float k = (pAge - start) / 0.85f;
            if (k <= 0f) return 0f;
            if (k >= 1f) return 1f;
            return 1f - (1f - k) * (1f - k) * (1f - k);
        }

        /// <summary>
        /// 第 i 条飘带的倾角（度，0 = 垂直向下）。
        /// 展开前挤在 ±14° 内，展开后甩到 ±76°，中间值由 RibbonGrow 插值。
        /// </summary>
        internal static float RibbonAngle(int pIndex, float pAge)
        {
            float u = Spread(pIndex);
            float k = RibbonGrow(pIndex, pAge);
            float baseDeg = u * (6f + 12f * k);
            float sway = (float)Math.Sin(pAge * 1.15f + pIndex * 0.87f) * 1.8f * k;
            return baseDeg + sway;
        }

        /// <summary>第 i 条飘带的长度倍数（0.74~1.00，中间最长，像裙摆）。</summary>
        internal static float RibbonLengthMul(int pIndex)
        {
            float u = Spread(pIndex);
            return 0.74f + 0.26f * (1f - Math.Abs(u));
        }

        /// <summary>第 i 条飘带的宽度倍数（0.78~1.32，确定性哈希，避免十二条一样宽）。</summary>
        internal static float RibbonWidthMul(int pIndex)
        {
            return 0.78f + 0.54f * Hash01(pIndex * 29 + 13);
        }

        /// <summary>飘带挂点在腰线上的横向偏置（格）：越外侧越靠边，避免全部叠在正中。</summary>
        internal static float RibbonHangX(int pIndex)
        {
            float u = Spread(pIndex);
            return u * 2.6f;
        }

        /// <summary>胸口光核脉动（0.86~1.00）。</summary>
        internal static float CorePulse(float pAge)
        {
            return 0.86f + 0.14f * (float)Math.Sin(pAge * 2.4f);
        }

        /// <summary>腰间金穗摆动角（度）。</summary>
        internal static float TasselAngle(float pAge)
        {
            return (float)Math.Sin(pAge * 0.93f) * 2.4f + (float)Math.Sin(pAge * 2.17f) * 0.8f;
        }

        /// <summary>扇形位置：-1（最左）…0（正中）…+1（最右）。</summary>
        internal static float Spread(int pIndex)
        {
            if (RibbonCount <= 1) return 0f;
            int i = pIndex < 0 ? 0 : (pIndex >= RibbonCount ? RibbonCount - 1 : pIndex);
            return i * 2f / (RibbonCount - 1) - 1f;
        }

        /// <summary>确定性哈希 0..1。</summary>
        internal static float Hash01(int pV)
        {
            unchecked
            {
                uint x = (uint)pV * 2654435761u;
                x ^= x >> 15;
                x *= 2246822519u;
                x ^= x >> 13;
                return (x & 0xFFFFFF) / 16777216f;
            }
        }
    }
}
