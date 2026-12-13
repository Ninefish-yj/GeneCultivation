using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {

        private static float Star5At(int x, int y, int w, int h, float r)
        {
            float cx = (w - 1) * 0.5f;
            float cy = (h - 1) * 0.5f;
            float dx = x - cx;
            float dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            if (dist > r) return 0f;
            float theta = Mathf.Atan2(dy, dx) + Mathf.PI / 2f;
            float sector = theta % (Mathf.PI * 2f / 5f);
            if (sector > Mathf.PI / 5f) sector -= Mathf.PI * 2f / 5f;
            if (sector < -Mathf.PI / 5f) sector += Mathf.PI * 2f / 5f;
            float rad = r * (0.62f + 0.38f * (1f - Mathf.Abs(sector) / (Mathf.PI / 5f)));
            return dist <= rad ? 1f : 0f;
        }

        private static float Diamond(int x, int y, int w, int h, float t)
        {
            float dx = Mathf.Abs(x - (w - 1) * 0.5f);
            float dy = Mathf.Abs(y - (h - 1) * 0.5f);
            return Mathf.Clamp01(t + 0.5f - (dx + dy));
        }

        private static float Bar(int x, int y, int w, int h, float half)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float ux = (dx + dy) * 0.7071f;
            float uy = (-dx + dy) * 0.7071f;
            float len = (Mathf.Max(w, h) - 1) * 0.5f;
            if (Mathf.Abs(uy) > len * 0.98f) return 0f;
            return Mathf.Clamp01(half + 0.5f - Mathf.Abs(ux));
        }

        private static float MangaGlintAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            if (dist > R) return 0f;
            float ang = Mathf.Atan2(dy, dx);
            float a = 0f;
            for (int i = 0; i < 4; i++)
            {
                float a0 = i * Mathf.PI * 0.5f;
                float da = Mathf.Abs(AngDelta(ang, a0));
                float taper = 0.075f * (0.30f + 0.70f * (1f - dist / R));
                if (taper <= 1e-4f || da > taper) continue;
                float radial = Mathf.SmoothStep(0f, 1f, 1f - dist / R);
                a = Mathf.Max(a, (1f - da / taper) * radial);
            }
            for (int i = 0; i < 4; i++)
            {
                float a0 = (i + 0.5f) * Mathf.PI * 0.5f;
                float da = Mathf.Abs(AngDelta(ang, a0));
                float taper = 0.055f * (0.25f + 0.75f * (1f - dist / (R * 0.58f)));
                if (taper <= 1e-4f || da > taper) continue;
                a = Mathf.Max(a, (1f - da / taper) * 0.55f);
            }
            a = Mathf.Max(a, Mathf.Clamp01(1f - dist / (R * 0.14f)));
            a = Mathf.Max(a, 0.22f * Mathf.Clamp01(1f - dist / (R * 0.50f)));
            return Mathf.Clamp01(a);
        }

        private static float AngDelta(float ang, float baseAng)
        {
            float d = ang - baseAng;
            while (d > Mathf.PI) d -= Mathf.PI * 2f;
            while (d < -Mathf.PI) d += Mathf.PI * 2f;
            return d;
        }
    }
}
