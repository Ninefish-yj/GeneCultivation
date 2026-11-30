using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        private static Sprite MakeDetailedWorldTree(int w, int h)
        {
            var segs = new List<float[]>();
            var tips = new List<Vector2>();
            float baseX = w * 0.5f;
            float baseY = h * 0.12f;
            segs.Add(new float[] { baseX, baseY, baseX, h * 0.46f, 9.5f });
            GrowTreeBranch(segs, tips, baseX, h * 0.46f, 0f, h * 0.20f, 3, 5.8f);
            for (int i = 0; i < 5; i++)
            {
                float ex = baseX + (i - 2) * 0.11f * w;
                segs.Add(new float[] { baseX, baseY, ex, baseY - h * 0.055f, 3.2f });
            }
            return MakeDetailed(w, h, (x, y) =>
            {
                float a = 0f;
                for (int i = 0; i < segs.Count; i++)
                {
                    float[] s = segs[i];
                    float d = SegDist(x, y, s[0], s[1], s[2], s[3]);
                    float wide = s[4];
                    float body = Mathf.Clamp01(1f - d / wide);
                    if (body <= 0f) continue;
                    float grain = 0.82f + 0.18f * Mathf.Sin((x - s[0]) * 0.75f + (y - s[1]) * 0.12f);
                    a = Mathf.Max(a, body * 0.82f * grain);
                    a = Mathf.Max(a, DBand(d, wide * 0.86f, wide * 0.16f) * 0.95f);
                }
                float fx = (x - w * 0.5f) / (w * 0.33f);
                float fy = (y - h * 0.78f) / (h * 0.20f);
                float fd = Mathf.Sqrt(fx * fx + fy * fy);
                float fnoise = Fbm((x - w * 0.5f) * 0.05f, (y - h * 0.78f) * 0.05f, 3);
                float canopy = Mathf.Clamp01((1f - fd) / 0.30f) * Mathf.Clamp01(0.30f + 0.70f * fnoise);
                a = Mathf.Max(a, canopy * 0.30f);
                for (int i = 0; i < 5; i++)
                {
                    float fxc = (i == 1 ? 0.50f : (i == 0 ? 0.31f : (i == 2 ? 0.69f : (i == 3 ? 0.40f : 0.60f))));
                    float fyc = (i < 3 ? 0.80f : 0.69f);
                    float ex = (x - fxc * w) / (w * 0.17f);
                    float ey = (y - fyc * h) / (h * 0.10f);
                    float ee = Mathf.Sqrt(ex * ex + ey * ey);
                    float blob = Mathf.Clamp01((1f - ee) / 0.30f) * Mathf.Clamp01(0.25f + 0.75f * fnoise);
                    a = Mathf.Max(a, blob * 0.34f);
                }
                for (int i = 0; i < tips.Count; i++)
                {
                    Vector2 p = tips[i];
                    float d = Mathf.Sqrt((x - p.x) * (x - p.x) + (y - p.y) * (y - p.y));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - d / (w * 0.09f)) * 0.55f);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - d / 2.4f) * 0.95f);
                }
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeDetailedHolyWheel(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = 0f;
                a = Mathf.Max(a, DBand(r, 0.90f, 0.012f));
                a = Mathf.Max(a, DBand(r, 0.72f, 0.024f) * 0.90f);
                a = Mathf.Max(a, DBand(r, 0.30f, 0.016f));
                float step24 = Mathf.PI * 2f / 24f;
                float k24 = Mathf.Repeat(ang + Mathf.PI, step24);
                float lane24 = Mathf.Min(k24, step24 - k24);
                if (r > 0.90f && r < 1.0f && lane24 < 0.020f)
                    a = Mathf.Max(a, (1f - (r - 0.90f) / 0.10f) * 0.90f);
                float step8 = Mathf.PI * 2f / 8f;
                float k8 = Mathf.Repeat(ang + Mathf.PI, step8);
                float lane8 = Mathf.Min(k8, step8 - k8) * r;
                if (r > 0.30f && r < 0.72f)
                {
                    float w8 = 0.026f - 0.012f * (r - 0.30f) / 0.42f;
                    a = Mathf.Max(a, Mathf.Clamp01(1f - lane8 / w8) * 0.88f);
                }
                for (int i = 0; i < 8; i++)
                {
                    float eAng = (i + 0.5f) * step8 + Mathf.PI;
                    float ex = Mathf.Cos(eAng) * 0.51f;
                    float ey = Mathf.Sin(eAng) * 0.51f;
                    float dd = Mathf.Sqrt((dx - ex) * (dx - ex) + (dy - ey) * (dy - ey));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dd / 0.026f) * 0.85f);
                }
                float step16 = Mathf.PI * 2f / 16f;
                float k16 = Mathf.Repeat(ang + Mathf.PI, step16);
                float lane16 = Mathf.Min(k16, step16 - k16) * r;
                if (r > 0.755f && r < 0.845f && lane16 < 0.008f)
                    a = Mathf.Max(a, 0.55f);
                if (r < 0.20f)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        float da = Mathf.Abs(AngDelta(ang, i * step8));
                        if (da < 0.14f && r > 0.03f)
                            a = Mathf.Max(a, (1f - da / 0.14f) * (1f - r / 0.20f) * 0.95f);
                    }
                }
                a = Mathf.Max(a, Mathf.Clamp01(1f - r / 0.045f));
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeDetailedAbyssRift(int w, int h)
        {
            var tendrils = new List<float[]>();
            for (int i = 0; i < 6; i++)
            {
                float v0 = 0.18f + i * 0.13f;
                float side = (i % 2 == 0) ? -1f : 1f;
                float x0 = 0.5f + side * 0.10f;
                float x1 = x0 + side * 0.10f;
                float y1 = v0 + 0.06f;
                float x2 = x1 + side * 0.06f;
                float y2 = y1 - 0.05f;
                tendrils.Add(new float[] { x0 * w, v0 * h, x1 * w, y1 * h, x2 * w, y2 * h });
            }
            float[] shardU = { 0.10f, 0.88f, 0.16f, 0.84f, 0.22f, 0.90f, 0.30f, 0.78f };
            float[] shardV = { 0.62f, 0.72f, 0.34f, 0.42f, 0.80f, 0.28f, 0.20f, 0.56f };
            float[] shardS = { 5f, 4f, 6f, 5f, 4f, 5f, 4f, 6f };
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float half = 0.05f + 0.16f * Mathf.Sin(Mathf.PI * v);
                float nL = Fbm(v * 8f, 0.7f, 3) - 0.5f;
                float nR = Fbm(v * 8f, 5.1f, 3) - 0.5f;
                float l = 0.5f - half + nL * 0.055f;
                float rr = 0.5f + half + nR * 0.055f;
                float a = 0f;
                if (u > l && u < rr)
                {
                    a = 0.16f + 0.10f * Mathf.Sin(v * Mathf.PI);
                    if (Mathf.Abs(Mathf.Sin(v * 23f + u * 7f)) > 0.94f) a = 0.30f;
                }
                float dEdge = Mathf.Min(Mathf.Abs(u - l), Mathf.Abs(rr - u)) * w;
                a = Mathf.Max(a, Mathf.Clamp01(1f - dEdge / 1.4f) * 0.95f);
                a = Mathf.Max(a, Mathf.Clamp01(1f - dEdge / 4.5f) * 0.32f);
                for (int i = 0; i < tendrils.Count; i++)
                {
                    float[] t = tendrils[i];
                    float d1 = SegDist(x, y, t[0], t[1], t[2], t[3]);
                    float d2 = SegDist(x, y, t[2], t[3], t[4], t[5]);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Min(d1, d2) / 1.3f) * 0.65f);
                }
                for (int i = 0; i < shardU.Length; i++)
                {
                    float pxp = shardU[i] * w, pyp = shardV[i] * h;
                    float q = Mathf.Abs(x - pxp) + Mathf.Abs(y - pyp);
                    if (q < shardS[i])
                        a = Mathf.Max(a, (1f - q / shardS[i]) * 0.60f);
                }
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeDetailedVoidDistortion(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = DBand(r, 0.155f, 0.014f) * 0.95f;
                for (int i = 0; i < 5; i++)
                {
                    float rr0 = 0.24f + i * 0.145f;
                    float warp = 0.045f * Mathf.Sin(ang * 5f + i * 0.9f)
                               + 0.025f * Mathf.Sin(ang * 9f - i * 0.5f);
                    float rr = rr0 + warp;
                    float gap = Mathf.Repeat(ang / (Mathf.PI * 2f) * 3f + i * 0.17f, 1f);
                    float gate = Mathf.Clamp01((0.86f - gap) / 0.10f);
                    a = Mathf.Max(a, DBand(r, rr, 0.013f + 0.003f * i) * gate * (0.90f - i * 0.12f));
                    a = Mathf.Max(a, DBand(r, rr, 0.032f) * gate * 0.20f);
                }
                for (int i = 0; i < 10; i++)
                {
                    float a0 = i * Mathf.PI * 0.2f + r * 2.6f;
                    float da = Mathf.Abs(AngDelta(ang, a0));
                    if (r > 0.18f && r < 0.86f && da * r < 0.008f)
                        a = Mathf.Max(a, 0.50f * (1f - r));
                }
                return Mathf.Clamp01(a);
            });
        }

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

        private static float DLotusPetal(float r, float ang, int n, float rot, float r0, float r1, float halfAng, float peak)
        {
            if (r < r0 || r > r1) return 0f;
            float step = Mathf.PI * 2f / n;
            float k = Mathf.Repeat(ang - rot, step);
            float da = Mathf.Abs(k - step * 0.5f);
            float t = (r - r0) / Mathf.Max(1e-4f, r1 - r0);
            float hw = halfAng * Mathf.Pow(1f - t, 0.55f) + 0.004f;
            float across = Mathf.Clamp01(1f - da / hw);
            if (across <= 0f) return 0f;
            float facet = 0.72f + 0.28f * Mathf.Cos(da / hw * Mathf.PI);
            return across * facet * peak;
        }

        private static void GrowTreeBranch(List<float[]> segs, List<Vector2> tips,
            float x0, float y0, float ang, float len, int depth, float wide)
        {
            float x1 = x0 + Mathf.Sin(ang) * len;
            float y1 = y0 + Mathf.Cos(ang) * len;
            segs.Add(new float[] { x0, y0, x1, y1, wide });
            if (depth <= 0)
            {
                tips.Add(new Vector2(x1, y1));
                return;
            }
            float spread = 0.42f + 0.06f * depth;
            GrowTreeBranch(segs, tips, x1, y1, ang - spread, len * 0.70f, depth - 1, wide * 0.64f);
            GrowTreeBranch(segs, tips, x1, y1, ang + spread, len * 0.70f, depth - 1, wide * 0.64f);
            if (depth >= 2)
                GrowTreeBranch(segs, tips, x1, y1, ang, len * 0.62f, depth - 1, wide * 0.52f);
        }
    }
}
