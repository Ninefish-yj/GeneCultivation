// ============================================================
// 文件: CombatFxArt.Handdrawn.cs
// 职责: 手绘图元库——法阵/瞳术/不规则残留/氛围微粒。
// 说明: 与 Detailed 系列不同，这些图元不是对称几何体，而是逐笔描出的
//       裂纹、灰烬、水渍、雾气等；每张图只输出 alpha，颜色由粒子 Grad 控制。
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        // ---- 法阵系（128px）----

        private static Sprite _handRuneRing;
        internal static Sprite HandRuneRing { get { EnsureInit(); return _handRuneRing; } }
        private static Sprite _handDivineCircle;
        internal static Sprite HandDivineCircle { get { EnsureInit(); return _handDivineCircle; } }
        private static Sprite _handDivineVision;
        internal static Sprite HandDivineVision { get { EnsureInit(); return _handDivineVision; } }
        private static Sprite _handBurst;
        internal static Sprite HandBurst { get { EnsureInit(); return _handBurst; } }

        // ---- 地面残留（64px）----

        private static Sprite _handCrack;
        internal static Sprite HandCrack { get { EnsureInit(); return _handCrack; } }
        private static Sprite _handRuneGlow;
        internal static Sprite HandRuneGlow { get { EnsureInit(); return _handRuneGlow; } }
        private static Sprite _handAsh;
        internal static Sprite HandAsh { get { EnsureInit(); return _handAsh; } }
        private static Sprite _handEmber;
        internal static Sprite HandEmber { get { EnsureInit(); return _handEmber; } }
        private static Sprite _handScorch;
        internal static Sprite HandScorch { get { EnsureInit(); return _handScorch; } }
        private static Sprite _handWaterStain;
        internal static Sprite HandWaterStain { get { EnsureInit(); return _handWaterStain; } }

        // ---- 空气氛围（64px）----

        private static Sprite _handVoidWarp;
        internal static Sprite HandVoidWarp { get { EnsureInit(); return _handVoidWarp; } }
        private static Sprite _handSparkAir;
        internal static Sprite HandSparkAir { get { EnsureInit(); return _handSparkAir; } }
        private static Sprite _handMist;
        internal static Sprite HandMist { get { EnsureInit(); return _handMist; } }
        private static Sprite _handEmbersFloat;
        internal static Sprite HandEmbersFloat { get { EnsureInit(); return _handEmbersFloat; } }
        private static Sprite _handSoulWisp;
        internal static Sprite HandSoulWisp { get { EnsureInit(); return _handSoulWisp; } }
        private static Sprite _handCultivatorMark;
        internal static Sprite HandCultivatorMark { get { EnsureInit(); return _handCultivatorMark; } }

        /// <summary>
        /// 外部 PNG 覆盖：GameResources/fx/&lt;键&gt;.png 存在时优先使用，
        /// 用图库导出后即可直接改图；缺失或加载失败仍回退程序化图元。
        /// </summary>
        private static void ApplyExternalOverrides()
        {
            _detailedFireVortex = Ext("DetailedFireVortex", _detailedFireVortex);
            _detailedIceLotus = Ext("DetailedIceLotus", _detailedIceLotus);
            _detailedStormCloud = Ext("DetailedStormCloud", _detailedStormCloud);
            _detailedWaterSpout = Ext("DetailedWaterSpout", _detailedWaterSpout);
            _detailedWindCyclone = Ext("DetailedWindCyclone", _detailedWindCyclone);
            _detailedRockSpikes = Ext("DetailedRockSpikes", _detailedRockSpikes);
            _detailedMetalLotus = Ext("DetailedMetalLotus", _detailedMetalLotus);
            _detailedWorldTree = Ext("DetailedWorldTree", _detailedWorldTree);
            _detailedHolyWheel = Ext("DetailedHolyWheel", _detailedHolyWheel);
            _detailedAbyssRift = Ext("DetailedAbyssRift", _detailedAbyssRift);
            _detailedVoidDistortion = Ext("DetailedVoidDistortion", _detailedVoidDistortion);
            _detailedTimeHourglass = Ext("DetailedTimeHourglass", _detailedTimeHourglass);
            _detailedStarChart = Ext("DetailedStarChart", _detailedStarChart);
            _detailedBloodMoon = Ext("DetailedBloodMoon", _detailedBloodMoon);
            _detailedSoulLantern = Ext("DetailedSoulLantern", _detailedSoulLantern);
            _detailedSealArray = Ext("DetailedSealArray", _detailedSealArray);
            _detailedRuneMandal = Ext("DetailedRuneMandal", _detailedRuneMandal);
            _detailedHealingBloom = Ext("DetailedHealingBloom", _detailedHealingBloom);
            _detailedPoisonBloom = Ext("DetailedPoisonBloom", _detailedPoisonBloom);
            _detailedGlassShatter = Ext("DetailedGlassShatter", _detailedGlassShatter);
            _detailedSoulChain = Ext("DetailedSoulChain", _detailedSoulChain);
            _detailedDebrisCone = Ext("DetailedDebrisCone", _detailedDebrisCone);
            _detailedCompositeShockRings = Ext("DetailedCompositeShockRings", _detailedCompositeShockRings);

            _handRuneRing = Ext("RuneRing", _handRuneRing);
            _handDivineCircle = Ext("DivineCircle", _handDivineCircle);
            _handDivineVision = Ext("DivineVision", _handDivineVision);
            _handBurst = Ext("Burst", _handBurst);
            _handCrack = Ext("HandCrack", _handCrack);
            _handRuneGlow = Ext("HandRuneGlow", _handRuneGlow);
            _handAsh = Ext("HandAsh", _handAsh);
            _handEmber = Ext("HandEmber", _handEmber);
            _handScorch = Ext("HandScorch", _handScorch);
            _handWaterStain = Ext("HandWaterStain", _handWaterStain);
            _handVoidWarp = Ext("HandVoidWarp", _handVoidWarp);
            _handSparkAir = Ext("HandSparkAir", _handSparkAir);
            _handMist = Ext("HandMist", _handMist);
            _handEmbersFloat = Ext("HandEmbersFloat", _handEmbersFloat);
            _handSoulWisp = Ext("HandSoulWisp", _handSoulWisp);
            _handCultivatorMark = Ext("HandCultivatorMark", _handCultivatorMark);
        }

        /// <summary>v0.57.0：被外部 PNG 覆盖过的图元键（覆盖后不再走程序化序列帧）。</summary>
        private static readonly HashSet<string> _externalKeys = new HashSet<string>();

        private static Sprite Ext(string pKey, Sprite pFallback)
        {
            try
            {
                Sprite s = Code.UI.GeneIconCache.GetUiIcon("fx/" + pKey);
                if (s != null)
                {
                    _externalKeys.Add(pKey);
                    return s;
                }
            }
            catch (Exception)
            {
                // 外部图不可用不影响内置图元
            }
            return pFallback;
        }

        /// <summary>符文环：双环 + 12 道符刻 + 四方菱形，环间留空以免糊成一团。</summary>
        private static Sprite MakeHandRuneRing(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = 0f;
                a = Mathf.Max(a, DBand(r, 0.86f, 0.030f));
                a = Mathf.Max(a, DBand(r, 0.60f, 0.014f) * 0.75f);
                // 符刻：12 段短竖线，间隔留白
                float seg = Mathf.Repeat(ang, Mathf.PI * 2f / 12f) / (Mathf.PI * 2f / 12f);
                if (seg > 0.25f && seg < 0.45f && r > 0.66f && r < 0.80f)
                    a = Mathf.Max(a, 0.85f);
                // 四方菱形
                for (int i = 0; i < 4; i++)
                {
                    float da = Mathf.Abs(AngDelta(ang, i * Mathf.PI * 0.5f));
                    if (da < 0.09f)
                    {
                        float rr = Mathf.Abs(r - 0.73f) / 0.09f;
                        a = Mathf.Max(a, Mathf.Clamp01(1f - rr - da / 0.09f * 0.4f));
                    }
                }
                return Mathf.Clamp01(a - Mathf.SmoothStep(0.97f, 1f, r) * 0.9f);
            });
        }

        /// <summary>神纹法阵：外环 + 内环 + 六芒星（两枚交错三角）+ 刻度。</summary>
        private static Sprite MakeHandDivineCircle(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = Mathf.Max(DBand(r, 0.90f, 0.026f), DBand(r, 0.74f, 0.012f) * 0.8f);
                a = Mathf.Max(a, DBand(r, 0.30f, 0.010f) * 0.6f);
                // 六芒星：两枚三角边到中心的距离
                for (int t = 0; t < 2; t++)
                {
                    float rot = t == 0 ? Mathf.PI * 0.5f : -Mathf.PI * 0.5f + Mathf.PI / 3f;
                    float best = float.MaxValue;
                    for (int k = 0; k < 3; k++)
                    {
                        float va = rot + k * Mathf.PI * 2f / 3f;
                        float d = Mathf.Abs(dx * Mathf.Sin(va) - dy * Mathf.Cos(va) - 0.16f);
                        if (d < best) best = d;
                    }
                    if (best < 0.010f && r < 0.72f) a = Mathf.Max(a, 0.55f * DBand(best, 0.010f, 0.010f));
                }
                // 外环刻度
                float tick = Mathf.Repeat(ang, Mathf.PI / 24f);
                if (tick < 0.10f && r > 0.78f && r < 0.87f) a = Mathf.Max(a, 0.7f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>天瞳：杏形眼眶 + 放射虹膜 + 竖瞳 + 外芒。</summary>
        private static Sprite MakeHandDivineVision(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float eye = dx * dx + (dy / 0.40f) * (dy / 0.40f);
                float a = 0f;
                // 眼睑
                a = Mathf.Max(a, DBand(eye, 1f, 0.06f) * 0.9f);
                // 虹膜
                float ir = Mathf.Sqrt(dx * dx + dy * dy);
                a = Mathf.Max(a, Mathf.Clamp01(1f - ir / 0.20f) * 0.85f);
                a = Mathf.Max(a, DBand(ir, 0.20f, 0.012f));
                // 竖瞳
                if (Mathf.Abs(dx) < 0.035f && Mathf.Abs(dy) < 0.17f) a = Mathf.Max(a, 0.95f);
                // 外芒：上下 8 道短芒
                for (int i = 0; i < 8; i++)
                {
                    float target = i < 4 ? Mathf.PI * 0.5f : -Mathf.PI * 0.5f;
                    float spread = (i % 4) * 0.22f - 0.33f;
                    float da = Mathf.Abs(AngDelta(ang, target + spread));
                    if (da < 0.035f && r > 0.42f && r < 0.72f)
                        a = Mathf.Max(a, (1f - (r - 0.42f) / 0.30f) * 0.65f);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>爆星：8 根长短交错锥芒 + 四边形亮核，芒尖带缺口更手绘。</summary>
        private static Sprite MakeHandBurst(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = Mathf.Clamp01(1f - r / 0.26f);
                for (int i = 0; i < 8; i++)
                {
                    float da = Mathf.Abs(AngDelta(ang, i * Mathf.PI * 0.25f));
                    float len = (i % 2 == 0) ? 0.95f : 0.66f;
                    if (r > len) continue;
                    float hw = 0.10f * (1f - r / len) + 0.006f;
                    float spike = Mathf.Clamp01(1f - da / hw);
                    if (spike > 0f) a = Mathf.Max(a, spike * (0.85f - 0.35f * r / len));
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>地裂：一条主裂缝 + 三条分叉，沿纵向抖动，缝心最实。</summary>
        private static Sprite MakeHandCrack(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                // 主缝：自下而上，左右抖动
                float spine = 0.05f * Mathf.Sin(dy * 7f) + 0.02f * Mathf.Sin(dy * 19f);
                float main = Mathf.Abs(dx - spine);
                if (Mathf.Abs(dy) < 0.92f)
                {
                    float taper = 1f - Mathf.Abs(dy) * 0.7f;
                    a = Mathf.Max(a, DBand(main, 0f, 0.020f + 0.018f * taper) * (0.55f + 0.35f * taper));
                }
                // 分叉
                for (int i = 0; i < 3; i++)
                {
                    float y0 = -0.35f + i * 0.38f;
                    float branch = Mathf.Abs(dx - (spine + (dy - y0) * (i % 2 == 0 ? 0.55f : -0.48f)));
                    if (dy > y0 && dy < y0 + 0.34f)
                        a = Mathf.Max(a, DBand(branch, 0f, 0.012f) * 0.55f * (1f - (dy - y0) / 0.34f));
                }
                return Mathf.Clamp01(a * (1f - Mathf.SmoothStep(0.85f, 1f, r)));
            });
        }

        /// <summary>符文残光：三组短符刻围着一圈淡光，符形彼此不连。</summary>
        private static Sprite MakeHandRuneGlow(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = Mathf.Clamp01(1f - r) * 0.22f;
                for (int g = 0; g < 3; g++)
                {
                    float rot = g * Mathf.PI * 2f / 3f;
                    float ca = Mathf.Cos(rot), sa = Mathf.Sin(rot);
                    float lx = dx * ca + dy * sa;
                    float ly = -dx * sa + dy * ca;
                    // 短横 + 短竖构成符形
                    if (Mathf.Abs(ly - 0.36f) < 0.018f && Mathf.Abs(lx) < 0.16f) a = Mathf.Max(a, 0.80f);
                    if (Mathf.Abs(lx) < 0.018f && ly > 0.22f && ly < 0.44f) a = Mathf.Max(a, 0.70f);
                    if (Mathf.Abs(ly - 0.24f) < 0.014f && lx > -0.10f && lx < 0.10f) a = Mathf.Max(a, 0.55f);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>灰烬：疏密不均的碎屑 + 一层很淡的底色。</summary>
        private static Sprite MakeHandAsh(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float n = Fbm(dx * 9f + 2.3f, dy * 9f - 1.1f, 3);
                float a = Mathf.Clamp01(n - 0.52f) * 1.6f * (1f - r * 0.75f);
                float flake = Fbm(dx * 22f - 4.2f, dy * 22f + 6.6f, 2);
                if (flake > 0.63f) a = Mathf.Max(a, (flake - 0.63f) * 2.2f * (1f - r * 0.6f));
                return Mathf.Clamp01(a * 0.85f);
            });
        }

        /// <summary>余烬：零星亮点，中心带一点柔光，边缘几乎透明。</summary>
        private static Sprite MakeHandEmber(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = Mathf.Clamp01(0.55f - r) * 0.30f;
                float n = Fbm(dx * 14f + 7.7f, dy * 14f - 3.3f, 2);
                if (n > 0.58f)
                {
                    float dot = Mathf.Clamp01(1f - r / 0.9f);
                    a = Mathf.Max(a, (n - 0.58f) * 3.2f * dot);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>焦痕：不规则的深色晕斑，边缘被噪声啃出缺口。</summary>
        private static Sprite MakeHandScorch(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float edge = 0.78f + 0.14f * Fbm(dx * 5f + 1.9f, dy * 5f - 2.6f, 3);
                float a = Mathf.Clamp01(1f - Mathf.SmoothStep(edge - 0.12f, edge, r));
                float grain = Fbm(dx * 13f - 5.5f, dy * 13f + 8.8f, 2);
                a *= 0.55f + 0.45f * grain;
                return Mathf.Clamp01(a * 0.75f);
            });
        }

        /// <summary>水渍：一圈洇开的湿痕，环内比环外略深，边界毛糙。</summary>
        private static Sprite MakeHandWaterStain(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float wob = 0.06f * Mathf.Sin(ang * 5f + 1.2f) + 0.04f * Mathf.Sin(ang * 9f - 0.7f);
                float rim = 0.72f + wob;
                float a = Mathf.Clamp01(1f - Mathf.SmoothStep(rim - 0.10f, rim, r)) * 0.28f;
                a = Mathf.Max(a, DBand(r, rim, 0.035f) * 0.45f);
                float n = Fbm(dx * 8f + 4.4f, dy * 8f + 2.2f, 2);
                a *= 0.70f + 0.30f * n;
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>虚空扭曲：两圈反向扭转的弧 + 中心暗涡，模仿空间被拉扯。</summary>
        private static Sprite MakeHandVoidWarp(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = 0f;
                for (int i = 0; i < 2; i++)
                {
                    float phase = ang * (i == 0 ? 1f : -1f) + r * 9f + i * Mathf.PI;
                    float k = Mathf.Repeat(phase / (Mathf.PI * 2f), 1f);
                    if (k < 0.16f && r > 0.28f && r < 0.94f)
                        a = Mathf.Max(a, Mathf.Sin(k / 0.16f * Mathf.PI) * 0.55f * (1f - r * 0.5f));
                }
                a = Mathf.Max(a, Mathf.Clamp01(1f - r / 0.18f) * 0.35f);
                return Mathf.Clamp01(a * (1f - Mathf.SmoothStep(0.9f, 1f, r)));
            });
        }

        /// <summary>空气火花：五枚错落的四芒小星，大小不一。</summary>
        private static Sprite MakeHandSparkAir(int w, int h)
        {
            float[] px = { -0.34f, 0.18f, 0.44f, -0.10f, -0.52f };
            float[] py = { 0.30f, 0.44f, -0.28f, -0.48f, -0.10f };
            float[] sz = { 0.20f, 0.15f, 0.18f, 0.13f, 0.11f };
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                for (int i = 0; i < 5; i++)
                {
                    float lx = dx - px[i], ly = dy - py[i];
                    float d = Mathf.Sqrt(lx * lx + ly * ly);
                    if (d > sz[i]) continue;
                    float t = 1f - d / sz[i];
                    float cross = Mathf.Max(Mathf.Abs(lx), Mathf.Abs(ly));
                    float star = Mathf.Clamp01(1f - Mathf.Min(Mathf.Abs(lx), Mathf.Abs(ly)) / (sz[i] * 0.35f));
                    a = Mathf.Max(a, t * 0.35f + star * t * 0.55f + (cross < 0.012f ? 0.3f : 0f));
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>薄雾：三团互相咬合的软雾，中心淡、边缘散。</summary>
        private static Sprite MakeHandMist(int w, int h)
        {
            float[] ox = { -0.26f, 0.22f, 0.02f };
            float[] oy = { 0.06f, -0.08f, 0.26f };
            float[] rr = { 0.44f, 0.38f, 0.34f };
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                for (int i = 0; i < 3; i++)
                {
                    float lx = (dx - ox[i]) / rr[i];
                    float ly = (dy - oy[i]) / rr[i];
                    float d = Mathf.Sqrt(lx * lx + ly * ly);
                    float n = Fbm(dx * 5f + i * 3.7f, dy * 5f - i * 2.1f, 3);
                    if (d < 1f) a = Mathf.Max(a, (1f - d * d) * (0.20f + 0.25f * n));
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>漂浮余烬：八点余烬各拖一条向上的细尾。</summary>
        private static Sprite MakeHandEmbersFloat(int w, int h)
        {
            float[] px = { -0.40f, -0.12f, 0.24f, 0.46f, -0.28f, 0.08f, 0.36f, -0.52f };
            float[] py = { 0.36f, 0.10f, 0.42f, -0.18f, -0.36f, -0.46f, -0.02f, 0.02f };
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                for (int i = 0; i < 8; i++)
                {
                    float lx = dx - px[i], ly = dy - py[i];
                    float d = Mathf.Sqrt(lx * lx + ly * ly);
                    if (d < 0.055f) a = Mathf.Max(a, (1f - d / 0.055f) * 0.95f);
                    float tail = Mathf.Abs(lx) < 0.012f ? Mathf.Clamp01(1f - (ly - 0.02f) / 0.20f) : 0f;
                    if (ly > 0.02f && ly < 0.22f) a = Mathf.Max(a, tail * 0.45f);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>魂火：一条 S 形火舌，根部宽、尖端散成两点。</summary>
        private static Sprite MakeHandSoulWisp(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float spine = 0.18f * Mathf.Sin(dy * 4.2f + 0.6f);
                float wdt = 0.13f * Mathf.Clamp01(1f - Mathf.Abs(dy) * 0.9f) + 0.008f;
                float a = DBand(dx, spine, wdt);
                a *= 0.55f + 0.45f * Mathf.Clamp01(0.6f - dy);
                // 顶部散开的火星
                a = Mathf.Max(a, Mathf.Clamp01(1f - (Mathf.Sqrt((dx - 0.10f) * (dx - 0.10f) + (dy - 0.72f) * (dy - 0.72f)) / 0.06f)) * 0.8f);
                a = Mathf.Max(a, Mathf.Clamp01(1f - (Mathf.Sqrt((dx + 0.12f) * (dx + 0.12f) + (dy - 0.62f) * (dy - 0.62f)) / 0.045f)) * 0.6f);
                return Mathf.Clamp01(a * (1f - r * 0.35f));
            });
        }
        /// <summary>修炼纹：单位覆盖层——任脉一条主线、三处气穴、外围淡淡灵光。</summary>
        private static Sprite MakeHandCultivatorMark(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = Mathf.Clamp01(1f - r) * 0.10f;
                // 任脉：微微弯曲的中线
                float spine = 0.05f * Mathf.Sin(dy * 5f);
                a = Mathf.Max(a, DBand(dx, spine, 0.020f) * (0.55f - 0.20f * Mathf.Abs(dy)));
                // 三处气穴
                float[] ny = { 0.34f, 0f, -0.34f };
                for (int i = 0; i < 3; i++)
                {
                    float d = Mathf.Sqrt((dx - spine) * (dx - spine) + (dy - ny[i]) * (dy - ny[i]));
                    if (d < 0.055f) a = Mathf.Max(a, (1f - d / 0.055f) * 0.55f);
                }
                // 外围灵光：断续的弧
                float arc = Mathf.Repeat(ang, Mathf.PI * 0.5f) / (Mathf.PI * 0.5f);
                if (arc > 0.15f && arc < 0.55f && r > 0.80f && r < 0.90f)
                    a = Mathf.Max(a, 0.20f * (1f - (r - 0.80f) / 0.10f));
                return Mathf.Clamp01(a);
            });
        }
    }
}
