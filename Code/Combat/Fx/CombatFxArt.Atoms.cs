// ============================================================
// 文件: CombatFxArt.Atoms.cs
// 归属: CombatFxArt（程序化战斗图元工厂）
// 职责: 通用原子图元——环/弧/碎片/锁链/光束/柱/球/符文/烟/火花/裂纹/波
// 说明: 原子用于"主图元 + 点缀原子"的第二层演出，128px 以内即可，
//       只输出 alpha，颜色仍由粒子 Grad 控制。
// ============================================================
using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        /// <summary>点到线段的距离（归一化坐标）。</summary>
        private static float ASeg(float px, float py, float ax, float ay, float bx, float by)
        {
            float vx = bx - ax, vy = by - ay;
            float wx = px - ax, wy = py - ay;
            float len = Mathf.Max(1e-5f, vx * vx + vy * vy);
            float t = Mathf.Clamp01((wx * vx + wy * vy) / len);
            float dx = px - (ax + vx * t), dy = py - (ay + vy * t);
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>线段软带：宽度 w 内线性衰减。</summary>
        private static float ALine(float px, float py, float ax, float ay, float bx, float by, float w)
            => Mathf.Clamp01(1f - ASeg(px, py, ax, ay, bx, by) / Mathf.Max(1e-4f, w));

        /// <summary>圆点软斑。</summary>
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

        /// <summary>领域罩内柔辉盘：低透明径向渐变软圆 + 外缘弱描边，整体明度压在量化阈值之下。</summary>
        private static Sprite MakeDomainVeil(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                // 软圆遮罩：外缘 0.72→1.0 渐隐
                float mask = Mathf.SmoothStep(1f, 0.72f, r);
                // 内部径向柔辉：中心略亮、向外变淡，整体压低避免实心硬色带
                float body = mask * (0.30f + 0.10f * (1f - r));
                // 外缘一圈弱描边，兜住罩面轮廓
                float edge = Mathf.Clamp01(1f - Mathf.Abs(r - 0.90f) / 0.05f) * 0.45f;
                // 中心微亮核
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
    }
}
