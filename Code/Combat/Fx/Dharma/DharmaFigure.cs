using System;

namespace Code.Combat.Fx
{
    internal static class DharmaFigure
    {
        internal const int MinTier = 13;

        internal const float Duration = 5.4f;

        internal const float GrowSeconds = 2.0f;

        internal const float FadeStart = 4.2f;

        internal static readonly int RibbonCount = 12;

        internal const float Height = 11f;

        internal const float RibbonLength = 9.5f;

        internal const float WaistHeight = 9f;

        internal const float CoreHeight = 14.6f;

        internal static bool AnyForTier(int pTier)
        {
            return pTier >= MinTier;
        }

        internal static float Grow(float pAge)
        {
            if (pAge <= 0f) return 0.22f;
            float k = pAge / GrowSeconds;
            if (k >= 1f) return 1f;
            float e = k * k * (3f - 2f * k);
            return 0.22f + 0.78f * e;
        }

        internal static float Alpha(float pAge)
        {
            if (pAge <= 0f || pAge >= Duration) return 0f;
            float rise = pAge >= 0.55f ? 1f : pAge / 0.55f;
            if (pAge <= FadeStart) return 0.82f * rise;
            float fall = 1f - (pAge - FadeStart) / (Duration - FadeStart);
            if (fall <= 0f) return 0f;
            return 0.82f * rise * fall * fall;
        }

        internal static float Expand(float pAge)
        {
            if (pAge <= FadeStart) return 1f;
            float k = (pAge - FadeStart) / (Duration - FadeStart);
            if (k >= 1f) return 1.06f;
            return 1f + 0.06f * k;
        }

        internal static float RibbonGrow(int pIndex, float pAge)
        {
            float start = 0.30f + pIndex * 0.055f;
            float k = (pAge - start) / 0.85f;
            if (k <= 0f) return 0f;
            if (k >= 1f) return 1f;
            return 1f - (1f - k) * (1f - k) * (1f - k);
        }

        internal static float RibbonAngle(int pIndex, float pAge)
        {
            float u = Spread(pIndex);
            float k = RibbonGrow(pIndex, pAge);
            float baseDeg = u * (6f + 12f * k);
            float sway = (float)Math.Sin(pAge * 1.15f + pIndex * 0.87f) * 1.8f * k;
            return baseDeg + sway;
        }

        internal static float RibbonLengthMul(int pIndex)
        {
            float u = Spread(pIndex);
            return 0.74f + 0.26f * (1f - Math.Abs(u));
        }

        internal static float RibbonWidthMul(int pIndex)
        {
            return 0.78f + 0.54f * Hash01(pIndex * 29 + 13);
        }

        internal static float RibbonHangX(int pIndex)
        {
            float u = Spread(pIndex);
            return u * 2.6f;
        }

        internal static float CorePulse(float pAge)
        {
            return 0.86f + 0.14f * (float)Math.Sin(pAge * 2.4f);
        }

        internal static float TasselAngle(float pAge)
        {
            return (float)Math.Sin(pAge * 0.93f) * 2.4f + (float)Math.Sin(pAge * 2.17f) * 0.8f;
        }

        internal static float Spread(int pIndex)
        {
            if (RibbonCount <= 1) return 0f;
            int i = pIndex < 0 ? 0 : (pIndex >= RibbonCount ? RibbonCount - 1 : pIndex);
            return i * 2f / (RibbonCount - 1) - 1f;
        }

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
