using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        private static float ASeg(float px, float py, float ax, float ay, float bx, float by)
        {
            float vx = bx - ax, vy = by - ay;
            float wx = px - ax, wy = py - ay;
            float len = Mathf.Max(1e-5f, vx * vx + vy * vy);
            float t = Mathf.Clamp01((wx * vx + wy * vy) / len);
            float dx = px - (ax + vx * t), dy = py - (ay + vy * t);
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        private static float ALine(float px, float py, float ax, float ay, float bx, float by, float w)
            => Mathf.Clamp01(1f - ASeg(px, py, ax, ay, bx, by) / Mathf.Max(1e-4f, w));

        private static float ADot(float px, float py, float cx, float cy, float rad)
            => Mathf.Clamp01(1f - Mathf.Sqrt((px - cx) * (px - cx) + (py - cy) * (py - cy)) / Mathf.Max(1e-4f, rad));

        private static Sprite MakeAtomRing(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = DBand(r, 0.70f, 0.030f);
                a = Mathf.Max(a, DBand(r, 0.48f, 0.016f) * 0.55f);
                float tick = Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 6f)), 18f);
                a = Mathf.Max(a, DBand(r, 0.77f, 0.075f) * tick * 0.85f);
                return a;
            });
        }

        private static Sprite MakeAtomArc(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                for (int i = 0; i < 3; i++)
                {
                    float rr = 0.55f + 0.14f * i;
                    float gate = Mathf.Clamp01(1f - Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, -60f)) / 95f);
                    a = Mathf.Max(a, DBand(r, rr, 0.045f) * gate * (0.9f - 0.18f * i));
                }
                return a;
            });
        }

        private static Sprite MakeAtomShard(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                for (int i = 0; i < 5; i++)
                {
                    float da = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, i * 72f)) * Mathf.Deg2Rad;
                    float angW = Mathf.Clamp01(1f - da / 0.34f);
                    float radial = Mathf.Clamp01(Mathf.InverseLerp(0.16f, 0.55f, r));
                    radial *= 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.72f, 0.97f, r));
                    a = Mathf.Max(a, angW * radial);
                }
                return a;
            });
        }

        private static Sprite MakeAtomChain(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                for (int i = 0; i < 5; i++)
                {
                    float cx = -0.62f + i * 0.31f;
                    float cy = 0.22f * Mathf.Sin(i * 1.9f);
                    float ex = (dx - cx) / 0.15f, ey = (dy - cy) / 0.10f;
                    float d = Mathf.Sqrt(ex * ex + ey * ey);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(d - 1f) / 0.45f));
                }
                return a;
            });
        }

        private static Sprite MakeAtomBeam(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float gate = Mathf.Clamp01(1f - Mathf.Abs(dy) / 0.92f);
                float width = 0.055f + 0.075f * (1f - Mathf.Abs(dy));
                float a = Mathf.Clamp01(1f - Mathf.Abs(dx) / width) * gate;
                a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(dx) / 0.02f) * gate * 0.7f);
                float fy = Mathf.Abs(dy) - 0.88f;
                a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + fy * fy) / 0.14f) * 0.8f);
                return a;
            });
        }

        private static Sprite MakeAtomPillar(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float body = Mathf.Clamp01(1f - Mathf.Abs(dx) / 0.17f);
                body *= Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.95f, -0.58f, dy));
                body *= 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.42f, 0.82f, dy));
                float bx = dx / 0.38f, by = (dy + 0.78f) / 0.11f;
                float bas = Mathf.Clamp01(1f - Mathf.Sqrt(bx * bx + by * by));
                float crown = Mathf.Clamp01(1f - Mathf.Abs(dx) / 0.05f)
                    * Mathf.Clamp01(1f - Mathf.Abs(dy - 0.80f) / 0.14f);
                return Mathf.Max(body, Mathf.Max(bas, crown * 0.85f));
            });
        }

        private static Sprite MakeAtomOrb(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float core = Mathf.Clamp01((0.58f - r) / 0.05f) * 0.72f;
                float rim = DBand(r, 0.56f, 0.035f);
                float hi = ADot(dx, dy, -0.20f, 0.20f, 0.15f) * 0.85f;
                return Mathf.Max(core, Mathf.Max(rim, hi));
            });
        }

        private static Sprite MakeAtomRune(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float d = Mathf.Abs(dx) + Mathf.Abs(dy);
                float a = DBand(d, 0.62f, 0.030f);
                if (Mathf.Abs(dx) < 0.024f && Mathf.Abs(dy) < 0.44f) a = 1f;
                if (Mathf.Abs(dy) < 0.024f && Mathf.Abs(dx) < 0.44f) a = 1f;
                a = Mathf.Max(a, ADot(dx, dy, 0f, 0.38f, 0.055f));
                a = Mathf.Max(a, ADot(dx, dy, 0f, -0.38f, 0.055f));
                a = Mathf.Max(a, ADot(dx, dy, 0.38f, 0f, 0.055f));
                a = Mathf.Max(a, ADot(dx, dy, -0.38f, 0f, 0.055f));
                return a;
            });
        }

        private static Sprite MakeAtomSmoke(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                for (int i = 0; i < 5; i++)
                {
                    float cx = -0.34f + i * 0.17f;
                    float cy = 0.10f * Mathf.Sin(i * 2.2f) + 0.05f * i;
                    float rr = 0.24f + 0.05f * Mathf.Sin(i * 1.3f);
                    float ld = Mathf.Sqrt((dx - cx) * (dx - cx) + (dy - cy) * (dy - cy));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - ld / rr) * 0.55f);
                }
                a *= 0.55f + 0.45f * Fbm(dx * 3f + 2f, dy * 3f + 5f, 3);
                a *= Mathf.Clamp01((dy + 0.90f) / 0.55f);
                return a;
            });
        }

        private static Sprite MakeDomainVeil(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float mask = Mathf.SmoothStep(1f, 0.72f, r);
                float body = mask * (0.30f + 0.10f * (1f - r));
                float edge = Mathf.Clamp01(1f - Mathf.Abs(r - 0.90f) / 0.05f) * 0.45f;
                float core = Mathf.Clamp01(1f - r / 0.25f) * 0.12f;
                return Mathf.Clamp01(Mathf.Max(body, edge, core));
            });
        }

        private static Sprite MakeAtomSpark(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float core = Mathf.Clamp01(1f - r / 0.14f);
                float ray = Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 2f)), 24f) * (1f - r) * 0.95f;
                float diag = Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 2f + Mathf.PI * 0.25f)), 36f) * (1f - r) * 0.55f;
                return Mathf.Clamp01(core + ray + diag);
            });
        }

        private static Sprite MakeAtomCrack(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = ALine(dx, dy, -0.72f, -0.82f, -0.10f, -0.18f, 0.038f);
                a = Mathf.Max(a, ALine(dx, dy, -0.10f, -0.18f, 0.06f, 0.30f, 0.032f));
                a = Mathf.Max(a, ALine(dx, dy, 0.06f, 0.30f, 0.12f, 0.82f, 0.026f));
                a = Mathf.Max(a, ALine(dx, dy, -0.10f, -0.18f, -0.56f, 0.18f, 0.026f));
                a = Mathf.Max(a, ALine(dx, dy, 0.06f, 0.30f, 0.58f, 0.46f, 0.024f));
                a = Mathf.Max(a, ALine(dx, dy, 0.12f, 0.52f, 0.52f, 0.70f, 0.022f));
                return a;
            });
        }

        private static Sprite MakeAtomWave(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                for (int i = 0; i < 3; i++)
                {
                    float rr = 0.34f + 0.20f * i;
                    a = Mathf.Max(a, DBand(r, rr, 0.035f) * (0.85f - 0.18f * i));
                }
                return a * Mathf.Clamp01((dy + 1.0f) / 0.35f);
            });
        }

        private static Sprite MakeAtomBlade(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float t = Mathf.Clamp01((dx + 0.55f) / 1.40f);
                float profile = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 0.92f));
                float half = 0.035f + 0.115f * profile;
                if (t > 0.88f) half *= Mathf.Clamp01((1f - t) / 0.12f);
                float body = Mathf.Clamp01(1f - Mathf.Abs(dy) / Mathf.Max(1e-4f, half));
                float xGate = Mathf.Clamp01((dx + 0.55f) / 0.10f)
                             * Mathf.Clamp01((0.85f - dx) / 0.10f);
                body *= xGate;
                float spine = ALine(dx, dy, -0.55f, 0f, 0.80f, 0f, 0.022f) * xGate;
                float guard = ALine(dx, dy, -0.55f, -0.22f, -0.55f, 0.22f, 0.035f);
                return Mathf.Max(body * 0.85f, Mathf.Max(spine, guard * 0.9f));
            });
        }

        private static Sprite MakeAtomCrescent(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float v = dy;
                if (Mathf.Abs(v) > 1f) return 0f;
                float outer = 0.72f * Mathf.Sqrt(Mathf.Max(0f, 1f - v * v));
                float thick = 0.16f * (1f - v * v);
                float d = dx;
                if (d > outer + 0.03f || d < outer - thick - 0.03f) return 0f;
                bool rim = d > outer - 0.06f;
                float inner = Mathf.Lerp(0.55f, 0.92f, 1f - Mathf.Abs(v));
                return rim ? 1f : inner;
            });
        }

        private static Sprite MakeAtomHalfMoon(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float v = dy;
                if (v > 0.05f || v < -1.02f) return 0f;
                float outer = 0.62f * Mathf.Sqrt(Mathf.Max(0f, 1f - v * v));
                float thick = 0.16f * (0.85f + 0.55f * (1f - v * v));
                float d = dx;
                if (d > outer + 0.04f || d < outer - thick - 0.04f) return 0f;
                bool rim = d > outer - 0.06f;
                float tip = Mathf.Clamp01(1f - Mathf.Abs(v - 0.55f) * 1.1f);
                float inner = Mathf.Lerp(0.40f, 0.88f, tip) * Mathf.Lerp(0.7f, 1f, 1f - Mathf.Abs(v));
                return rim ? Mathf.Lerp(0.65f, 1f, tip) : inner;
            });
        }

        private static Sprite MakeAtomArrow(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float shaft = ALine(dx, dy, -0.72f, 0f, 0.34f, 0f, 0.025f);
                float head = 0f;
                if (dx > 0.34f && dx <= 0.86f)
                {
                    float t = (dx - 0.34f) / 0.52f;
                    float half = 0.13f * (1f - t) + 0.012f;
                    head = Mathf.Clamp01(1f - Mathf.Abs(dy) / Mathf.Max(1e-4f, half));
                    head *= Mathf.Clamp01((0.86f - dx) / 0.06f);
                }
                float featherTop = ALine(dx, dy, -0.72f, 0f, -0.50f, 0.13f, 0.030f);
                float featherBot = ALine(dx, dy, -0.72f, 0f, -0.50f, -0.13f, 0.030f);
                return Mathf.Max(shaft, Mathf.Max(head, Mathf.Max(featherTop, featherBot)));
            });
        }

        private static Sprite MakeAtomDiscBlade(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float leaf = 0f;
                for (int i = 0; i < 4; i++)
                {
                    float a0 = i * Mathf.PI * 0.5f;
                    float da = Mathf.Abs(AngDelta(ang, a0));
                    if (r < 0.14f || r > 0.86f) continue;
                    float halfAng = 0.10f + 0.16f * r;
                    if (da > halfAng) continue;
                    float radial = 1f - r * 0.25f;
                    leaf = Mathf.Max(leaf, (1f - da / halfAng) * radial);
                }
                float core = ADot(dx, dy, 0f, 0f, 0.12f);
                return Mathf.Max(leaf, core * 0.9f);
            });
        }

        private static Sprite MakeAtomCurrent(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float[] px = { -0.86f, -0.50f, -0.18f, 0.18f, 0.52f, 0.86f };
                float[] py = { 0.02f, 0.18f, -0.16f, 0.14f, -0.12f, 0.04f };
                float a = 0f;
                for (int i = 0; i < px.Length - 1; i++)
                {
                    a = Mathf.Max(a, ALine(dx, dy, px[i], py[i], px[i + 1], py[i + 1], 0.038f));
                    a = Mathf.Max(a, ALine(dx, dy, px[i], py[i], px[i + 1], py[i + 1], 0.016f) * 0.85f);
                }
                a = Mathf.Max(a, ALine(dx, dy, -0.18f, -0.16f, -0.02f, 0.34f, 0.022f));
                a = Mathf.Max(a, ALine(dx, dy, 0.18f, 0.14f, 0.32f, -0.30f, 0.022f));
                a = Mathf.Max(a, ADot(dx, dy, -0.86f, 0.02f, 0.05f));
                a = Mathf.Max(a, ADot(dx, dy, 0.86f, 0.04f, 0.05f));
                return a;
            });
        }

        private static Sprite MakeAtomLink(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float ex = dx / 0.30f, ey = dy / 0.20f;
                float d = Mathf.Sqrt(ex * ex + ey * ey);
                float ring = DBand(d, 1f, 0.20f);
                float hingeTop = ADot(dx, dy, 0f, 0.20f, 0.05f);
                float hingeBot = ADot(dx, dy, 0f, -0.20f, 0.05f);
                return Mathf.Max(ring, Mathf.Max(hingeTop, hingeBot) * 0.8f);
            });
        }

        private static Sprite MakeAtomStrand(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float cy = 0.12f * Mathf.Sin(dx * 2.2f);
                float strand = DBand(dy, cy, 0.018f) * Mathf.Clamp01(1f - Mathf.Abs(dx) / 0.95f);
                float knot = ADot(dx, dy, 0f, 0f, 0.05f) * 0.7f;
                return Mathf.Max(strand, knot);
            });
        }
    }
}
