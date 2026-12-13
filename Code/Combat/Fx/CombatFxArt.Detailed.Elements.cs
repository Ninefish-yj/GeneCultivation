using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        private static Sprite MakeDetailedFireVortex(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = 0f;
                for (int i = 0; i < 3; i++)
                {
                    float phase = ang * 3f + i * (Mathf.PI * 2f / 3f) + Mathf.Log(Mathf.Max(r, 0.10f)) * 2.6f;
                    float k = Mathf.Repeat(phase / (Mathf.PI * 2f), 1f);
                    float lane = Mathf.Min(k, 1f - k);
                    float halfW = 0.10f + 0.15f * (1f - r);
                    float arm = Mathf.Clamp01(1f - lane / halfW);
                    arm *= 0.70f + 0.30f * Mathf.Sin(ang * 9f + r * 14f + i);
                    float n = Fbm(dx * 6f + i * 1.7f, dy * 6f - i * 1.3f, 4);
                    arm *= Mathf.Clamp01(1f - Mathf.SmoothStep(0.78f, 1f, r) * (1.20f - n));
                    a = Mathf.Max(a, arm * (1f - 0.40f * r));
                }
                a = Mathf.Max(a, Mathf.Clamp01(1f - r / 0.22f) * 0.95f);
                float emb = Fbm(dx * 16f + 3.1f, dy * 16f + 7.7f, 2);
                if (r > 0.25f && emb > 0.66f)
                    a = Mathf.Max(a, (emb - 0.66f) * 3.0f * (1f - r) * 0.9f);
                return Mathf.Clamp01(a);
            });
        }
    }
}
