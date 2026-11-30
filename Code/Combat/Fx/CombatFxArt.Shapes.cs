using System;
using System.Collections.Generic;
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

        private static float Hash(int x, int y, int seed, float threshold)
        {
            float h = Mathf.Sin(x * 12.9898f + y * 78.233f + seed * 37.719f) * 43758.5453f;
            h = h - Mathf.Floor(h);
            return h < threshold ? 1f : 0f;
        }

        private static float SoftDot(int x, int y, int w, int h, float r)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            return Mathf.Clamp01(1f - dist / r);
        }

        private static float Ring(int x, int y, int w, int h, float r, float inner, float outer)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float lo = r * inner;
            float hi = r * outer;
            if (dist < lo - 1f || dist > hi) return 0f;
            if (dist < lo) return dist - (lo - 1f);
            if (dist > hi - 1f) return hi - dist;
            return 1f;
        }

        private static float MiniBurstAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            if (dist > R) return 0f;
            float a = Mathf.Clamp01((R * 0.28f - dist) / (R * 0.10f));
            float ang = Mathf.Atan2(dy, dx);
            float rs = R * 0.12f;
            for (int i = 0; i < 8; i++)
            {
                float re = (i & 1) == 0 ? R * 0.95f : R * 0.70f;
                if (dist < rs || dist > re) continue;
                float t = (dist - rs) / Mathf.Max(0.001f, re - rs);
                float halfW = 0.16f * (1f - 0.80f * t);
                float da = Mathf.Abs(AngDelta(ang, i * Mathf.PI * 0.25f));
                if (da > halfW) continue;
                a = Mathf.Max(a, (1f - da / halfW) * (1f - t) * 0.95f);
            }
            return Mathf.Clamp01(a);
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

        private static float LinHash(int seed)
        {
            float h = Mathf.Sin(seed * 12.9898f + 78.233f) * 43758.5453f;
            h = h - Mathf.Floor(h);
            return h;
        }

        private static float Rand01(int a, int seed)
        {
            float h = Mathf.Sin(a * 12.9898f + seed * 78.233f) * 43758.5453f;
            h = h - Mathf.Floor(h);
            return h;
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
