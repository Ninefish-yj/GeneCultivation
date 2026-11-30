using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        private static Color32 SmallShadePixel(int x, int y, int w, int h, float a)
        {
            if (a <= 0.004f) return new Color32(255, 255, 255, 0);
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float maxR = Mathf.Max(1f, Mathf.Min(cx, cy));
            float dx = (x - cx) / maxR, dy = (y - cy) / maxR;
            float r = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
            float core = Mathf.Lerp(1.26f, 0.90f, r);
            float rim = Mathf.Clamp01(1f - Mathf.Abs(a - 0.55f) / 0.2f) * 0.5f;
            float edge = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1f, r)) * 0.14f;
            float grain = (((x * 13 + y * 7) & 7) / 7f - 0.5f) * 0.05f;
            float lum = Mathf.Clamp(core + rim + edge + grain, 0.70f, 1.5f);
            return new Color32(
                (byte)Mathf.Clamp(255f * lum, 0f, 255f),
                (byte)Mathf.Clamp(255f * (lum - edge * 0.55f), 0f, 255f),
                (byte)Mathf.Clamp(255f * (lum + edge), 0f, 255f),
                (byte)(a * 255f));
        }

        private static Color32 ShadePixel(int x, int y, int w, int h, float a)
            => SmallShadePixel(x, y, w, h, a);

        private static Color32 CelLinePixel(int x, int y, int w, int h, float a)
        {
            if (a <= 0.004f) return new Color32(255, 255, 255, 0);
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float maxR = Mathf.Max(1f, Mathf.Min(cx, cy));
            float dx = (x - cx) / maxR, dy = (y - cy) / maxR;
            float r = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
            float tone = Mathf.Lerp(1.36f, 1.10f, r);
            if (r < 0.12f) tone = 1.54f;
            float grain = (((x * 13 + y * 7) & 7) / 7f - 0.5f) * 0.03f;
            float lum = tone + grain;
            float warm = Mathf.Clamp01(Mathf.InverseLerp(1.10f, 1.54f, tone));
            return new Color32(
                (byte)Mathf.Clamp(255f * lum * (0.95f + 0.09f * warm), 0f, 255f),
                (byte)Mathf.Clamp(255f * lum * (0.97f + 0.03f * warm), 0f, 255f),
                (byte)Mathf.Clamp(255f * lum * (1.06f - 0.10f * warm), 0f, 255f),
                (byte)(a * 255f));
        }

        private static float Radius01(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float maxR = Mathf.Max(1f, Mathf.Min(cx, cy));
            float dx = (x - cx) / maxR, dy = (y - cy) / maxR;
            return Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
        }

        private static float SurfacePatch(int x, int y, float pScale)
        {
            return ValueNoise(x * 0.17f * pScale + 3.1f, y * 0.17f * pScale + 7.3f);
        }

        private static byte CelBandOf(int x, int y, int w, int h)
        {
            float r = Radius01(x, y, w, h);
            float baseLum = Mathf.Lerp(1.30f, 0.66f, r)
                + (SurfacePatch(x, y, 1f) - 0.5f) * 0.16f
                + (ValueNoise(x * 0.66f + 13.7f, y * 0.66f + 2.9f) - 0.5f) * 0.05f;
            return (byte)Mathf.RoundToInt(Mathf.Clamp01((baseLum - 0.62f) / 0.22f) * 3f);
        }

        private static Color32 CelShadePixel(int x, int y, int w, int h, float a, float[] am, byte[] qm)
        {
            if (a <= 0.004f) return new Color32(255, 255, 255, 0);
            int i = y * w + x;
            float r = Radius01(x, y, w, h);
            int q = qm[i];
            float baseLum = Mathf.Lerp(1.24f, 0.62f, r);
            float tone = 0.62f + q * 0.235f;
            tone = Mathf.Lerp(tone, baseLum, 0.30f);
            tone += (SurfacePatch(x, y, 1f) - 0.5f) * 0.14f;
            tone += (ValueNoise(x * 0.62f + 21.3f, y * 0.62f + 9.1f) - 0.5f) * 0.06f;
            if (r < 0.16f) tone = 1.66f;
            bool bandEdge = false;
            if (x > 0 && am[i - 1] > 0.42f && qm[i - 1] != q) bandEdge = true;
            if (x < w - 1 && am[i + 1] > 0.42f && qm[i + 1] != q) bandEdge = true;
            if (y > 0 && am[i - w] > 0.42f && qm[i - w] != q) bandEdge = true;
            if (y < h - 1 && am[i + w] > 0.42f && qm[i + w] != q) bandEdge = true;
            if (bandEdge) tone *= 0.80f;
            float edgeA = 1f;
            if (x > 0) edgeA = Mathf.Min(edgeA, am[i - 1]);
            if (x < w - 1) edgeA = Mathf.Min(edgeA, am[i + 1]);
            if (y > 0) edgeA = Mathf.Min(edgeA, am[i - w]);
            if (y < h - 1) edgeA = Mathf.Min(edgeA, am[i + w]);
            bool rim = a > 0.42f && edgeA < 0.34f;
            if (rim) tone = 0.40f;
            else if (a > 0.42f && edgeA < 0.62f) tone *= 1.12f;
            float grain = (((x * 13 + y * 7) & 7) / 7f - 0.5f) * 0.03f;
            float lum = tone + grain;
            float warm = Mathf.Clamp01(Mathf.InverseLerp(0.62f, 1.66f, tone));
            float R = 255f * lum * Mathf.Lerp(0.88f, 1.06f, warm);
            float G = 255f * lum * Mathf.Lerp(0.95f, 1.02f, warm);
            float B = 255f * lum * Mathf.Lerp(1.16f, 0.90f, warm);
            return new Color32(
                (byte)Mathf.Clamp(R, 0f, 255f),
                (byte)Mathf.Clamp(G, 0f, 255f),
                (byte)Mathf.Clamp(B, 0f, 255f),
                (byte)(a * 255f));
        }

        private static Color32 SmoothDetailPixel(int x, int y, int w, int h, float a, float[] am)
        {
            if (a <= 0.004f) return new Color32(255, 255, 255, 0);
            int i = y * w + x;
            float r = Radius01(x, y, w, h);
            float tone = Mathf.Lerp(1.28f, 0.68f, r);
            tone += (SurfacePatch(x, y, 1.4f) - 0.5f) * 0.10f;
            tone += (ValueNoise(x * 0.55f + 17.1f, y * 0.55f + 6.4f) - 0.5f) * 0.05f;
            float edgeA = 1f;
            if (x > 0) edgeA = Mathf.Min(edgeA, am[i - 1]);
            if (x < w - 1) edgeA = Mathf.Min(edgeA, am[i + 1]);
            if (y > 0) edgeA = Mathf.Min(edgeA, am[i - w]);
            if (y < h - 1) edgeA = Mathf.Min(edgeA, am[i + w]);
            bool rim = a > 0.42f && edgeA < 0.34f;
            if (rim) tone = 0.42f;
            else if (a > 0.42f && edgeA < 0.62f) tone *= 1.10f;
            float grain = (((x * 13 + y * 7) & 7) / 7f - 0.5f) * 0.02f;
            float lum = tone + grain;
            float warm = Mathf.Clamp01(Mathf.InverseLerp(0.68f, 1.40f, tone));
            float R = 255f * lum * Mathf.Lerp(0.90f, 1.05f, warm);
            float G = 255f * lum * Mathf.Lerp(0.96f, 1.01f, warm);
            float B = 255f * lum * Mathf.Lerp(1.14f, 0.92f, warm);
            return new Color32(
                (byte)Mathf.Clamp(R, 0f, 255f),
                (byte)Mathf.Clamp(G, 0f, 255f),
                (byte)Mathf.Clamp(B, 0f, 255f),
                (byte)(a * 255f));
        }
    }
}
