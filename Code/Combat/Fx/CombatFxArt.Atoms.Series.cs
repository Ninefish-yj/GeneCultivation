// ============================================================
// 文件: CombatFxArt.Atoms.Series.cs
// 归属: CombatFxArt（程序化战斗图元工厂）
// 职责: 流派专属原子——时间/空间/命运/死亡/生命各 3 种
// 说明: 只在对应流派的 33 条超能内轮换，解决沙漏 82%、扭曲 61% 这类单图元垄断。
// ============================================================
using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        private static readonly float[] ConstellationX = { -0.66f, -0.36f, -0.02f, 0.24f, 0.54f, 0.72f };
        private static readonly float[] ConstellationY = { 0.34f, -0.30f, 0.06f, 0.56f, 0.10f, -0.56f };

        // ------------------------------------------------ 时间系 --
        private static Sprite MakeAtomClockHand(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = DBand(r, 0.78f, 0.032f);
                float tick = Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 6f)), 20f);
                a = Mathf.Max(a, DBand(r, 0.84f, 0.060f) * tick * 0.80f);
                float rad = -60f * Mathf.Deg2Rad;
                a = Mathf.Max(a, ALine(dx, dy, 0f, 0f, Mathf.Cos(rad) * 0.58f, Mathf.Sin(rad) * 0.58f, 0.034f));
                rad = 25f * Mathf.Deg2Rad;
                a = Mathf.Max(a, ALine(dx, dy, 0f, 0f, Mathf.Cos(rad) * 0.40f, Mathf.Sin(rad) * 0.40f, 0.050f));
                return Mathf.Max(a, Mathf.Clamp01(1f - r / 0.075f));
            });
        }

        private static Sprite MakeAtomSandFlow(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float stream = Mathf.Clamp01(1f - Mathf.Abs(dx - 0.03f * Mathf.Sin(dy * 7f)) / 0.05f)
                    * Mathf.Clamp01(1f - Mathf.Abs(dy + 0.05f) / 0.70f);
                float topY = dy - 0.55f;
                float top = DBand(Mathf.Sqrt(dx * dx + topY * topY), 0.30f, 0.05f);
                float bx = dx / 0.38f, by = (dy + 0.62f) / 0.16f;
                float pile = Mathf.Clamp01(1f - Mathf.Sqrt(bx * bx + by * by));
                return Mathf.Max(stream, Mathf.Max(top * 0.70f, pile));
            });
        }

        private static Sprite MakeAtomTimeRipple(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                for (int i = 0; i < 4; i++)
                {
                    float ox = -0.18f + i * 0.12f;
                    float oy = -0.10f + i * 0.07f;
                    float ld = Mathf.Sqrt((dx - ox) * (dx - ox) + (dy - oy) * (dy - oy));
                    a = Mathf.Max(a, DBand(ld, 0.30f + 0.13f * i, 0.025f) * (1f - 0.18f * i));
                }
                return a;
            });
        }

        // ------------------------------------------------ 空间系 --
        private static Sprite MakeAtomPortal(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float e = Mathf.Sqrt(dx * dx + (dy / 0.62f) * (dy / 0.62f));
                float a = DBand(e, 1.0f, 0.060f);
                a = Mathf.Max(a, DBand(e, 0.74f, 0.022f) * 0.60f);
                float dash = Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 2f)), 8f);
                a = Mathf.Max(a, DBand(e, 1.12f, 0.050f) * dash * 0.70f);
                return a;
            });
        }

        private static Sprite MakeAtomFoldSeam(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = ALine(dx, dy, -0.55f, -0.86f, -0.20f, -0.25f, 0.036f);
                a = Mathf.Max(a, ALine(dx, dy, -0.20f, -0.25f, 0.18f, 0.20f, 0.032f));
                a = Mathf.Max(a, ALine(dx, dy, 0.18f, 0.20f, 0.55f, 0.86f, 0.030f));
                a = Mathf.Max(a, ALine(dx, dy, -0.20f, -0.25f, 0.02f, -0.62f, 0.020f));
                a = Mathf.Max(a, ALine(dx, dy, 0.18f, 0.20f, -0.06f, 0.58f, 0.020f));
                return Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(dx) / 0.72f) * 0.10f);
            });
        }

        private static Sprite MakeAtomGravityLens(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float rr = r + 0.05f * Mathf.Sin(r * 20f);
                float a = 0f;
                for (int i = 0; i < 4; i++)
                    a = Mathf.Max(a, DBand(rr, 0.22f + 0.20f * i, 0.025f) * (1f - 0.15f * i));
                return Mathf.Max(a, Mathf.Clamp01(1f - r / 0.10f) * 0.80f);
            });
        }

        // ------------------------------------------------ 命运系 --
        private static Sprite MakeAtomFateThread(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                for (int i = 0; i < 3; i++)
                {
                    float cy = 0.55f * Mathf.Sin(dx * 3.1f + i * 2.1f) + (i - 1) * 0.18f;
                    a = Mathf.Max(a, DBand(dy, cy, 0.034f) * Mathf.Clamp01(1f - Mathf.Abs(dx) / 0.95f));
                }
                a = Mathf.Max(a, ADot(dx, dy, -0.34f, 0.02f, 0.06f));
                a = Mathf.Max(a, ADot(dx, dy, 0.36f, -0.06f, 0.06f));
                return a;
            });
        }

        private static Sprite MakeAtomConstellation(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                for (int i = 0; i < 5; i++)
                    a = Mathf.Max(a, ALine(dx, dy, ConstellationX[i], ConstellationY[i],
                        ConstellationX[i + 1], ConstellationY[i + 1], 0.018f));
                for (int i = 0; i < 6; i++)
                    a = Mathf.Max(a, ADot(dx, dy, ConstellationX[i], ConstellationY[i], 0.055f));
                return a;
            });
        }

        private static Sprite MakeAtomDiceMark(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float d = Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy));
                float a = DBand(d, 0.55f, 0.035f);
                a = Mathf.Max(a, ADot(dx, dy, 0f, 0f, 0.075f));
                a = Mathf.Max(a, ADot(dx, dy, -0.24f, -0.24f, 0.070f));
                a = Mathf.Max(a, ADot(dx, dy, 0.24f, -0.24f, 0.070f));
                a = Mathf.Max(a, ADot(dx, dy, -0.24f, 0.24f, 0.070f));
                a = Mathf.Max(a, ADot(dx, dy, 0.24f, 0.24f, 0.070f));
                return a;
            });
        }

        // ------------------------------------------------ 死亡系 --
        private static Sprite MakeAtomBoneSpike(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                for (int i = 0; i < 4; i++)
                {
                    float x0 = -0.45f + i * 0.30f;
                    float x1 = x0 + ((i & 1) == 0 ? 0.18f : -0.18f);
                    float tipY = 0.55f + 0.12f * (i % 3);
                    a = Mathf.Max(a, ALine(dx, dy, x0, -0.75f, x1, tipY, 0.055f));
                }
                float baseBar = Mathf.Clamp01(1f - Mathf.Abs(dy + 0.72f) / 0.09f)
                    * Mathf.Clamp01(1f - Mathf.Abs(dx) / 0.58f);
                return Mathf.Max(a, baseBar * 0.80f);
            });
        }

        private static Sprite MakeAtomUnderworldMist(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                for (int i = 0; i < 5; i++)
                {
                    float cx = -0.45f + i * 0.22f;
                    float cy = -0.30f + 0.08f * Mathf.Sin(i * 2.4f);
                    float rr = 0.28f + 0.04f * i;
                    float ld = Mathf.Sqrt((dx - cx) * (dx - cx) + (dy - cy) * (dy - cy));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - ld / rr) * 0.55f);
                }
                a *= 0.55f + 0.45f * Fbm(dx * 3.5f + 1.7f, dy * 4.2f + 3.3f, 3);
                return a * Mathf.Clamp01((0.65f - dy) / 0.55f);
            });
        }

        private static Sprite MakeAtomSoulFlame(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float wob = 1f + 0.28f * Mathf.Sin(ang * 3f + 1.2f);
                float body = Mathf.Clamp01(1f - (r * wob) / 0.62f);
                body *= 0.70f + 0.30f * Fbm(dx * 5f + 2.2f, dy * 5f - 1.3f, 3);
                float core = Mathf.Clamp01(1f - r / 0.22f);
                float tail = ALine(dx, dy, 0f, -0.35f, 0.08f, -0.90f, 0.060f);
                return Mathf.Max(Mathf.Max(body * 0.72f, core), tail * 0.60f);
            });
        }

        // ------------------------------------------------ 生命系 --
        private static Sprite MakeAtomVineWhip(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = ALine(dx, dy, -0.75f, 0.55f, -0.25f, 0.10f, 0.075f);
                a = Mathf.Max(a, ALine(dx, dy, -0.25f, 0.10f, 0.20f, -0.20f, 0.065f));
                a = Mathf.Max(a, ALine(dx, dy, 0.20f, -0.20f, 0.62f, -0.55f, 0.055f));
                a = Mathf.Max(a, ADot(dx, dy, -0.45f, 0.26f, 0.10f) * 0.85f);
                a = Mathf.Max(a, ADot(dx, dy, -0.02f, 0.02f, 0.09f) * 0.85f);
                a = Mathf.Max(a, ADot(dx, dy, 0.40f, -0.36f, 0.08f) * 0.85f);
                return a;
            });
        }

        private static Sprite MakeAtomSporeCloud(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                for (int i = 0; i < 12; i++)
                {
                    float cx = (Hash2(i, 7) * 2f - 1f) * 0.62f;
                    float cy = (Hash2(i, 13) * 2f - 1f) * 0.55f;
                    float rad = 0.10f + 0.06f * Hash2(i, 3);
                    a = Mathf.Max(a, ADot(dx, dy, cx, cy, rad) * 0.85f);
                }
                a *= 0.65f + 0.35f * Fbm(dx * 3f + 4.1f, dy * 3f + 1.9f, 2);
                return a;
            });
        }

        private static Sprite MakeAtomHeartbeatRing(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = DBand(r, 0.62f, 0.035f);
                a = Mathf.Max(a, ALine(dx, dy, -0.70f, 0f, -0.32f, 0f, 0.025f));
                a = Mathf.Max(a, ALine(dx, dy, -0.32f, 0f, -0.18f, 0.22f, 0.025f));
                a = Mathf.Max(a, ALine(dx, dy, -0.18f, 0.22f, -0.02f, -0.28f, 0.025f));
                a = Mathf.Max(a, ALine(dx, dy, -0.02f, -0.28f, 0.14f, 0f, 0.025f));
                a = Mathf.Max(a, ALine(dx, dy, 0.14f, 0f, 0.70f, 0f, 0.025f));
                return a;
            });
        }
    }
}
