using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        private static Sprite[] _shiftRings;

        internal static Sprite[] ShiftRings { get { EnsureInit(); return _shiftRings; } }

        private static float ShiftGap(float pAng, int pCount, float pRot, float pHalf)
        {
            float step = Mathf.PI * 2f / pCount;
            float k = Mathf.Repeat(pAng - pRot, step) - step * 0.5f;
            float d = Mathf.Abs(k);
            return Mathf.Clamp01((d - pHalf) / 0.03f);
        }

        private static float ShiftArc(float pAng, int pCount, float pRot, float pSeg)
        {
            float t = Mathf.Repeat(pAng / (Mathf.PI * 2f) * pCount + pRot, 1f);
            return Mathf.Clamp01(1f - Mathf.Abs(t - 0.5f) / Mathf.Max(0.02f, pSeg * 0.5f));
        }

        private static float ShiftRingAlpha(int x, int y, int w, int h, int pVariant)
        {
            DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
            if (r > 1f || r < 0.05f) return 0f;

            float a = 0f;
            switch (pVariant)
            {
                case 0:
                {
                    float jag = 1f + 0.011f * Mathf.Sin(ang * 23f) + 0.006f * Mathf.Sin(ang * 51f);
                    float gate = ShiftGap(ang, 3, 0.55f, 0.150f);
                    a = Mathf.Max(a, DBand(r, 0.720f * jag, 0.052f) * gate);
                    a = Mathf.Max(a, DBand(r, 0.720f * jag, 0.078f) * gate * 0.18f);
                    float gate2 = ShiftGap(ang, 3, 0.55f + 1.05f, 0.105f);
                    a = Mathf.Max(a, DBand(r, 0.505f * jag, 0.022f) * gate2 * 0.62f);
                    float tick = ShiftArc(ang, 12, 0f, 0.200f);
                    a = Mathf.Max(a, DBand(r, 0.864f, 0.044f) * tick * gate * 0.60f);
                    break;
                }
                case 1:
                {
                    float gate = ShiftGap(ang, 5, 0.20f, 0.115f);
                    a = Mathf.Max(a, DBand(r, 0.620f, 0.032f) * gate);
                    float gate2 = ShiftGap(ang, 5, 0.20f + 1.256f, 0.090f);
                    a = Mathf.Max(a, DBand(r, 0.865f, 0.012f) * gate2 * 0.62f);
                    float tick = ShiftArc(ang, 8, 0.5f, 0.220f);
                    a = Mathf.Max(a, DBand(r, 0.740f, 0.038f) * tick * gate * 0.72f);
                    break;
                }
                default:
                {
                    a = Mathf.Max(a, DBand(r, 0.900f, 0.018f) * 0.55f);
                    a = Mathf.Max(a, DBand(r, 0.900f, 0.050f) * 0.14f);
                    a = Mathf.Max(a, DBand(r, 0.700f, 0.024f) * ShiftArc(ang, 6, 0.08f, 0.52f) * 0.85f);
                    break;
                }
            }
            return Mathf.Clamp01(a);
        }

        private static Sprite[] MakeShiftRings(int pSize)
        {
            return new[]
            {
                MakeDetailed(pSize, pSize, (x, y) => ShiftRingAlpha(x, y, pSize, pSize, 0)),
                MakeDetailed(pSize, pSize, (x, y) => ShiftRingAlpha(x, y, pSize, pSize, 1)),
                MakeDetailed(pSize, pSize, (x, y) => ShiftRingAlpha(x, y, pSize, pSize, 2))
            };
        }
    }
}
