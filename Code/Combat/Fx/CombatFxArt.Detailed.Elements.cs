using System;
using System.Collections.Generic;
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

        private static Sprite MakeDetailedIceLotus(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                for (int layer = 0; layer < 2; layer++)
                {
                    float rot = layer == 0 ? 0f : Mathf.PI / 8f;
                    float r0 = layer == 0 ? 0.17f : 0.07f;
                    float r1 = layer == 0 ? 0.94f : 0.58f;
                    float half = layer == 0 ? 0.34f : 0.30f;
                    float peak = layer == 0 ? 0.95f : 0.75f;
                    if (r < r0 || r > r1) continue;
                    float stp = Mathf.PI * 2f / 8f;
                    float kk = Mathf.Repeat(ang - rot, stp);
                    float da = Mathf.Abs(kk - stp * 0.5f);
                    float t = (r - r0) / (r1 - r0);
                    float hw = half * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.10f + t * 0.90f)), 0.40f) + 0.006f;
                    float across = Mathf.Clamp01(1f - da / hw);
                    float facet = 0.70f + 0.30f * Mathf.Cos(Mathf.Min(1f, da / hw) * Mathf.PI);
                    a = Mathf.Max(a, across * facet * peak);
                }
                float coreR = 0.15f * (0.82f + 0.18f * Mathf.Abs(Mathf.Cos(ang * 3f)));
                if (r < coreR) a = Mathf.Max(a, 0.95f);
                a = Mathf.Max(a, DBand(r, 0.245f, 0.012f) * 0.80f);
                for (int i = 0; i < 8; i++)
                {
                    float da = Mathf.Abs(AngDelta(ang, (i + 0.5f) * Mathf.PI / 4f));
                    if (r > 0.20f && r < 0.60f && da < 0.05f)
                        a = Mathf.Max(a, (1f - da / 0.05f) * 0.32f);
                }
                float dust = Fbm(dx * 20f + 9f, dy * 20f - 4f, 2);
                if (dust > 0.74f && r > 0.55f && r < 1f)
                    a = Mathf.Max(a, (dust - 0.74f) * 2.4f * (1f - r));
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeDetailedStormCloud(int w, int h)
        {
            float[] ccx = { 0.22f, 0.36f, 0.51f, 0.66f, 0.80f };
            float[] ccy = { 0.65f, 0.74f, 0.78f, 0.73f, 0.64f };
            float[] ccr = { 0.145f, 0.19f, 0.21f, 0.18f, 0.14f };
            float[] boltX = { 0.29f, 0.51f, 0.70f };
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float cloud = 0f;
                for (int i = 0; i < 5; i++)
                {
                    float ddx = (u - ccx[i]) / ccr[i];
                    float ddy = (v - ccy[i]) / ccr[i];
                    float dd = Mathf.Sqrt(ddx * ddx + ddy * ddy);
                    cloud = Mathf.Max(cloud, Mathf.Clamp01((1f - dd) / 0.22f));
                }
                float n = Fbm(u * 9f, v * 9f, 4);
                cloud *= Mathf.Clamp01(0.52f + 0.80f * n);
                float a = cloud * (0.52f + 0.36f * Mathf.Clamp01((v - 0.42f) / 0.38f));
                if (cloud > 0.20f)
                    a *= 0.74f + 0.26f * Mathf.Abs(Mathf.Sin(u * 26f + v * 14f + n * 6f));
                for (int i = 0; i < 3; i++)
                {
                    float bx = boltX[i];
                    float p0x = bx * w, p0y = 0.58f * h;
                    float p1x = (bx + (i - 1) * 0.045f) * w, p1y = 0.44f * h;
                    float p2x = (bx + (i - 1) * 0.015f) * w, p2y = 0.31f * h;
                    float p3x = (bx + (i - 1) * 0.040f) * w, p3y = 0.15f * h;
                    float d = Mathf.Min(
                        SegDist(x, y, p0x, p0y, p1x, p1y),
                        Mathf.Min(
                            SegDist(x, y, p1x, p1y, p2x, p2y),
                            SegDist(x, y, p2x, p2y, p3x, p3y)));
                    float fade = Mathf.Clamp01((0.58f - v) / 0.10f);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - d / 2.2f) * (0.65f + 0.35f * fade));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - d / 6.0f) * 0.24f);
                }
                if (v < 0.44f)
                {
                    float lane = Mathf.Repeat(u * 13f + v * 3.4f, 1f);
                    float gate = Mathf.Repeat(v * 9f + Mathf.Floor(u * 13f + v * 3.4f) * 0.37f, 1f);
                    if (lane < 0.055f && gate < 0.55f)
                        a = Mathf.Max(a, 0.45f * (1f - v / 0.44f));
                }
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeDetailedWaterSpout(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float cx = 0.50f + 0.030f * Mathf.Sin(v * 7.5f + 0.6f);
                float hw = 0.050f + 0.33f * Mathf.Pow(Mathf.Clamp01(v), 1.45f);
                float nd = (u - cx) / hw;
                float a = 0f;
                if (Mathf.Abs(nd) < 1.05f)
                {
                    float fill = Mathf.Clamp01((1f - Mathf.Abs(nd)) / 0.18f);
                    float twist = 0.55f + 0.45f * Mathf.Cos(nd * 4.2f + v * 11f);
                    float streak = 0.78f + 0.22f * Mathf.Sin(u * 60f + v * 4f);
                    a = fill * twist * streak * (0.55f + 0.35f * (1f - v));
                    a = Mathf.Max(a, DBand(Mathf.Abs(nd), 0.84f, 0.09f) * fill * 0.9f);
                }
                float bx = (u - 0.5f) / 0.46f;
                float by = (v - 0.05f) / 0.085f;
                float br = Mathf.Sqrt(bx * bx + by * by);
                a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(br - 0.85f) / 0.18f) * 0.70f);
                float hsh = Fbm(u * 18f + 2f, v * 18f - 3f, 2);
                if (hsh > 0.72f && v < 0.92f) a = Mathf.Max(a, (hsh - 0.72f) * 2.4f);
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeDetailedWindCyclone(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = 0f;
                for (int i = 0; i < 4; i++)
                {
                    float rr = 0.28f + i * 0.19f;
                    float st = 0.45f + i * 1.55f;
                    float span = 4.6f - i * 0.55f;
                    float rel = Mathf.Repeat(ang - st + Mathf.PI, Mathf.PI * 2f) - Mathf.PI;
                    if (Mathf.Abs(rel) > span * 0.5f) continue;
                    float fade = Mathf.Clamp01((span * 0.5f - Mathf.Abs(rel)) / 0.55f);
                    float rr2 = rr + 0.05f * rel / Mathf.Max(1e-3f, span);
                    float thin = 0.010f + 0.006f * fade;
                    a = Mathf.Max(a, DBand(r, rr2, thin) * fade * (0.95f - i * 0.05f));
                    a = Mathf.Max(a, DBand(r, rr2, 0.045f) * fade * 0.22f);
                    float eAng = st + span * 0.5f;
                    float ex = Mathf.Cos(eAng) * rr;
                    float ey = Mathf.Sin(eAng) * rr;
                    float ed = Mathf.Sqrt((dx - ex) * (dx - ex) + (dy - ey) * (dy - ey));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - ed / 0.035f) * 0.85f);
                }
                a = Mathf.Max(a, DBand(r, 0.94f, 0.006f) * 0.30f);
                a = Mathf.Max(a, DBand(r, 0.10f, 0.012f) * 0.55f);
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeDetailedRockSpikes(int w, int h)
        {
            float[] sx = { 0.15f, 0.29f, 0.43f, 0.57f, 0.70f, 0.84f };
            float[] sh = { 0.32f, 0.50f, 0.66f, 0.44f, 0.56f, 0.28f };
            float[] sw = { 0.085f, 0.105f, 0.135f, 0.095f, 0.115f, 0.075f };
            float[] tilt = { -0.02f, 0.012f, -0.015f, 0.02f, -0.01f, 0.015f };
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float a = 0f;
                const float baseY = 0.17f;
                if (v < baseY)
                {
                    float mound = Mathf.Clamp01(1f - Mathf.Abs(u - 0.5f) / 0.52f)
                                * Mathf.Clamp01(v / baseY);
                    a = Mathf.Max(a, mound * 0.30f);
                }
                for (int i = 0; i < 6; i++)
                {
                    float t = (v - baseY) / Mathf.Max(1e-3f, sh[i]);
                    if (t <= 0f || t >= 1f) continue;
                    float cxs = sx[i] + tilt[i] * t;
                    float halfW = sw[i] * (1f - t);
                    float off = u - cxs;
                    if (Mathf.Abs(off) > halfW) continue;
                    float body = Mathf.Clamp01((halfW - Mathf.Abs(off)) / (halfW * 0.45f + 0.004f));
                    float facet = off < 0f ? 1.0f : 0.58f;
                    float crack = Fbm(u * 22f + i * 3.3f, v * 18f + i, 3);
                    if (crack < 0.36f) body *= 0.45f;
                    float edge = DBand(Mathf.Abs(off), halfW * 0.92f, 0.010f);
                    a = Mathf.Max(a, body * facet * 0.82f + edge * 0.85f);
                }
                float rub = Fbm(u * 26f + 5f, v * 26f + 1f, 2);
                if (rub > 0.72f && v < 0.30f) a = Mathf.Max(a, (rub - 0.72f) * 2.2f);
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeDetailedMetalLotus(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float step = Mathf.PI * 2f / 6f;
                float rel = Mathf.Repeat(ang - (Mathf.PI * 0.5f - step * 0.5f), step) - step * 0.5f;
                float a = 0f;
                if (r > 0.16f && r < 0.94f)
                {
                    float hw = 0.34f * Mathf.Pow(Mathf.Max(0.08f, 1f - r * 0.72f), 0.80f);
                    float pc = Mathf.Abs(rel);
                    if (pc < hw)
                    {
                        float body = Mathf.Clamp01(1f - pc / hw);
                        float facet = rel < 0f ? 1.0f : 0.60f;
                        float edge = DBand(pc, hw * 0.92f, 0.018f);
                        float spine = DBand(rel, 0f, 0.012f) * 0.45f;
                        a = Mathf.Max(a, body * facet * 0.82f + edge * 0.90f + spine * body);
                    }
                }
                a = Mathf.Max(a, DBand(r, 0.21f, 0.022f) * 0.92f);
                float bossR = 0.115f * (0.84f + 0.16f * Mathf.Abs(Mathf.Cos(ang * 3f)));
                if (r < bossR) a = Mathf.Max(a, 0.95f);
                a = Mathf.Max(a, DBand(r, 0.065f, 0.012f) * 0.95f);
                for (int i = 0; i < 6; i++)
                {
                    float eAng = i * step + Mathf.PI / 6f;
                    float ex = Mathf.Cos(eAng) * 0.21f;
                    float ey = Mathf.Sin(eAng) * 0.21f;
                    float dd = Mathf.Sqrt((dx - ex) * (dx - ex) + (dy - ey) * (dy - ey));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dd / 0.022f) * 0.95f);
                }
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeDetailedIceBladeArray(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                const int n = 12;
                float step = Mathf.PI * 2f / n;
                for (int i = 0; i < n; i++)
                {
                    float baseAng = i * step;
                    bool longBlade = i % 2 == 0;
                    float r1 = longBlade ? 0.92f : 0.60f;
                    const float r0 = 0.13f;
                    if (r < r0 || r > r1) continue;
                    float rel = AngDelta(ang, baseAng);
                    float t = (r - r0) / Mathf.Max(1e-4f, r1 - r0);
                    float hw = 0.085f * (1f - t) + 0.004f;
                    float pc = Mathf.Abs(rel);
                    if (pc > hw) continue;
                    float body = Mathf.Clamp01(1f - pc / hw);
                    float facet = rel < 0f ? 1.0f : 0.62f;
                    float edge = DBand(pc, hw * 0.92f, 0.010f);
                    float spine = DBand(rel, 0f, 0.008f) * 0.40f;
                    float tip = Mathf.Clamp01((1f - t) / 0.18f);
                    a = Mathf.Max(a, (body * facet * 0.80f + edge * 0.85f + spine) * tip);
                }
                a = Mathf.Max(a, Mathf.Clamp01(1f - r / 0.13f) * 0.95f);
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeDetailedMagnetField(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                a = Mathf.Max(a, DBand(r, 0.20f, 0.020f) * 0.90f);
                a = Mathf.Max(a, DBand(r, 0.30f, 0.016f) * 0.70f);
                const int m = 18;
                float step = Mathf.PI * 2f / m;
                for (int i = 0; i < m; i++)
                {
                    float baseAng = i * step;
                    float rel = AngDelta(ang, baseAng);
                    if (Mathf.Abs(rel) > 0.016f) continue;
                    if (r < 0.24f || r > 0.82f) continue;
                    float t = (r - 0.24f) / 0.58f;
                    float iron = Fbm(dx * 14f + i * 1.9f, dy * 14f - i * 1.3f, 3);
                    if (iron < 0.42f) continue;
                    float strip = Mathf.Clamp01(1f - Mathf.Abs(rel) / 0.016f);
                    a = Mathf.Max(a, strip * (1f - t * 0.55f) * 0.80f);
                }
                float rub = Fbm(dx * 22f + 4.1f, dy * 22f + 8.3f, 2);
                if (r > 0.55f && rub > 0.70f)
                    a = Mathf.Max(a, (rub - 0.70f) * 2.0f * (1f - r));
                a = Mathf.Max(a, Mathf.Clamp01(1f - r / 0.10f) * 0.95f);
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeDetailedTectonicRift(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                float[] cracks = { 0f, Mathf.PI, 0.55f, -0.55f, Mathf.PI - 0.55f, Mathf.PI + 0.55f };
                for (int i = 0; i < cracks.Length; i++)
                {
                    float rel = Mathf.Abs(AngDelta(ang, cracks[i]));
                    if (rel > 0.10f) continue;
                    if (r < 0.10f || r > 0.95f) continue;
                    float wig = Fbm(dx * 9f + i * 2.2f, dy * 9f - i * 1.1f, 3);
                    float half = 0.030f + 0.028f * wig;
                    if (rel > half) continue;
                    float seam = Mathf.Clamp01(1f - rel / half);
                    float edge = DBand(rel, half * 0.86f, 0.012f);
                    a = Mathf.Max(a, seam * 0.34f + edge * 0.85f);
                }
                float mound = Fbm(dx * 7f + 1.7f, dy * 7f + 5.3f, 4);
                if (r > 0.50f)
                {
                    float rise = Mathf.Clamp01((mound - 0.40f) / 0.60f) * Mathf.SmoothStep(0.50f, 0.95f, r);
                    a = Mathf.Max(a, rise * 0.55f);
                }
                float rub = Fbm(dx * 24f + 6.2f, dy * 24f + 2.9f, 2);
                if (rub > 0.74f) a = Mathf.Max(a, (rub - 0.74f) * 2.2f);
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeDetailedSeaUpsideDown(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float cx = 0.50f + 0.030f * Mathf.Sin((1f - v) * 7.5f + 0.6f);
                float hw = 0.050f + 0.33f * Mathf.Pow(Mathf.Clamp01(1f - v), 1.45f);
                float nd = (u - cx) / hw;
                float a = 0f;
                if (Mathf.Abs(nd) < 1.05f)
                {
                    float fill = Mathf.Clamp01((1f - Mathf.Abs(nd)) / 0.18f);
                    float twist = 0.55f + 0.45f * Mathf.Cos(nd * 4.2f + (1f - v) * 11f);
                    float streak = 0.78f + 0.22f * Mathf.Sin(u * 60f + (1f - v) * 4f);
                    a = fill * twist * streak * (0.55f + 0.35f * v);
                    a = Mathf.Max(a, DBand(Mathf.Abs(nd), 0.84f, 0.09f) * fill * 0.9f);
                }
                float bx = (u - 0.5f) / 0.46f;
                float by = (v - 0.95f) / 0.085f;
                float br = Mathf.Sqrt(bx * bx + by * by);
                a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(br - 0.85f) / 0.18f) * 0.70f);
                float hsh = Fbm(u * 18f + 2f, v * 18f - 3f, 2);
                if (hsh > 0.72f && v > 0.08f) a = Mathf.Max(a, (hsh - 0.72f) * 2.4f);
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeDetailedThunderPrison(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                a = Mathf.Max(a, DBand(r, 0.30f, 0.020f) * 0.92f);
                a = Mathf.Max(a, DBand(r, 0.86f, 0.026f) * 0.95f);
                const int m = 12;
                float step = Mathf.PI * 2f / m;
                for (int i = 0; i < m; i++)
                {
                    float rel = AngDelta(ang, i * step);
                    if (Mathf.Abs(rel) > 0.014f) continue;
                    if (r < 0.30f || r > 0.86f) continue;
                    float chain = Fbm(dx * 13f + i * 2.1f, dy * 13f - i * 1.7f, 3);
                    if (chain < 0.38f) continue;
                    float strip = Mathf.Clamp01(1f - Mathf.Abs(rel) / 0.014f);
                    a = Mathf.Max(a, strip * 0.80f);
                }
                for (int i = 0; i < m; i++)
                {
                    float eAng = i * step;
                    float ex = Mathf.Cos(eAng) * 0.86f;
                    float ey = Mathf.Sin(eAng) * 0.86f;
                    float dd = Mathf.Sqrt((dx - ex) * (dx - ex) + (dy - ey) * (dy - ey));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dd / 0.030f) * 0.95f);
                }
                float spark = Fbm(dx * 20f + 9.4f, dy * 20f + 3.6f, 2);
                if (r < 0.30f && spark > 0.74f) a = Mathf.Max(a, (spark - 0.74f) * 2.0f);
                return Mathf.Clamp01(a);
            });
        }

        private static Sprite MakeDetailedSilentBurst(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = 0f;
                a = Mathf.Max(a, DBand(r, 0.90f, 0.014f) * 0.90f);
                a = Mathf.Max(a, DBand(r, 0.90f, 0.050f) * 0.16f);
                a = Mathf.Max(a, Mathf.Clamp01(1f - r / 0.70f) * 0.10f);
                float mote = Fbm(dx * 17f + 4.9f, dy * 17f + 7.2f, 2);
                if (mote > 0.78f && r < 0.85f) a = Mathf.Max(a, (mote - 0.78f) * 1.6f);
                return Mathf.Clamp01(a);
            });
        }
    }
}
