using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        private static Sprite MakeDetailedSoulLantern(int w, int h)
        {
            var wisps = new List<float[]>();
            for (int i = 0; i < 3; i++)
            {
                float x0 = 0.14f + i * 0.33f;
                float y0 = 0.72f - i * 0.20f;
                wisps.Add(new float[] { x0 * w, y0 * h, (x0 + 0.07f) * w, (y0 + 0.10f) * h,
                                        (x0 + 0.03f) * w, (y0 + 0.20f) * h });
            }
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                a = Mathf.Max(a, DBand(r, 0.36f, 0.020f) * 0.22f);
                a = Mathf.Max(a, DBand(r, 0.42f, 0.012f) * 0.16f);
                if (v > 0.50f && v < 0.80f)
                {
                    float t = (v - 0.50f) / 0.30f;
                    float hw = 0.125f + 0.045f * Mathf.Sin(t * Mathf.PI);
                    float off = Mathf.Abs(u - 0.5f);
                    if (off < hw)
                    {
                        a = Mathf.Max(a, 0.30f);
                        a = Mathf.Max(a, DBand(off, hw - 0.008f, 0.012f) * 0.95f);
                    }
                    for (int i = -1; i <= 1; i++)
                    {
                        float rx = 0.5f + i * 0.072f;
                        if (off < hw && Mathf.Abs(u - rx) < 0.007f)
                            a = Mathf.Max(a, 0.80f);
                    }
                    if (Mathf.Abs(v - 0.565f) < 0.006f || Mathf.Abs(v - 0.735f) < 0.006f)
                        if (off < hw + 0.006f) a = Mathf.Max(a, 0.85f);
                }
                float fx = (u - 0.5f) / 0.052f;
                float fy = (v - 0.650f) / 0.080f;
                float fd = Mathf.Sqrt(fx * fx + fy * fy);
                if (fd < 1f) a = Mathf.Max(a, 0.75f + 0.25f * (1f - fd));
                if (Mathf.Abs(u - 0.5f) < 0.012f && v > 0.66f && v < 0.76f)
                    a = Mathf.Max(a, 0.90f);
                if (v > 0.80f && v < 0.855f)
                {
                    float t = (v - 0.80f) / 0.055f;
                    float hw = Mathf.Lerp(0.155f, 0.100f, t);
                    if (Mathf.Abs(u - 0.5f) < hw)
                        a = Mathf.Max(a, 0.55f + DBand(Mathf.Abs(u - 0.5f), hw - 0.008f, 0.012f) * 0.40f);
                }
                float loopR = Mathf.Sqrt((u - 0.5f) * (u - 0.5f) + (v - 0.885f) * (v - 0.885f));
                a = Mathf.Max(a, DBand(loopR, 0.030f, 0.008f) * 0.95f);
                if (v > 0.455f && v < 0.505f)
                {
                    float t = (v - 0.455f) / 0.05f;
                    float hw = Mathf.Lerp(0.095f, 0.135f, t);
                    if (Mathf.Abs(u - 0.5f) < hw) a = Mathf.Max(a, 0.80f);
                }
                for (int i = -1; i <= 1; i++)
                {
                    float tx = 0.5f + i * 0.030f + 0.012f * Mathf.Sin(v * 40f + i);
                    float d2 = SegDist(x, y, tx * w, 0.455f * h, tx * w, 0.300f * h);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - d2 / 1.2f) * 0.75f);
                }
                for (int i = 0; i < wisps.Count; i++)
                {
                    float[] t = wisps[i];
                    float d1 = SegDist(x, y, t[0], t[1], t[2], t[3]);
                    float d2 = SegDist(x, y, t[2], t[3], t[4], t[5]);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Min(d1, d2) / 1.1f) * 0.50f);
                }
                return Mathf.Clamp01(a);
            });
        }

        private static void DPolar(int x, int y, int w, int h, out float dx, out float dy, out float r, out float ang)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            dx = (x - cx) / ((w - 1) * 0.5f);
            dy = (y - cy) / ((h - 1) * 0.5f);
            r = Mathf.Sqrt(dx * dx + dy * dy);
            ang = Mathf.Atan2(dy, dx);
        }

        private static float DBand(float v, float c, float half)
        {
            if (half <= 1e-5f) return 0f;
            return Mathf.Clamp01(1f - Mathf.Abs(v - c) / half);
        }
    }
}
