
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        // Hand* 图元：加载期程序化烘焙的单帧 Sprite（Make* 原语生成），非外部手绘帧书。
        // 经 AbilityCodexArt.TryResolve 按键路由或属性直引；gc_* 外部帧书已出包、运行时不消费。
        private static Sprite _handRuneRing;
        internal static Sprite HandRuneRing { get { EnsureInit(); return _handRuneRing; } }
        private static Sprite _handDivineCircle;
        internal static Sprite HandDivineCircle { get { EnsureInit(); return _handDivineCircle; } }
        private static Sprite _handRuneGlow;
        internal static Sprite HandRuneGlow { get { EnsureInit(); return _handRuneGlow; } }
        private static Sprite _handAsh;
        internal static Sprite HandAsh { get { EnsureInit(); return _handAsh; } }
        private static Sprite _handEmber;
        internal static Sprite HandEmber { get { EnsureInit(); return _handEmber; } }
        private static Sprite _handScorch;
        internal static Sprite HandScorch { get { EnsureInit(); return _handScorch; } }
        private static Sprite _handEmbersFloat;
        internal static Sprite HandEmbersFloat { get { EnsureInit(); return _handEmbersFloat; } }

        // 外部覆写尝试：按 fx/<key> 查包内 GameResources/fx/ 图标；未收录则回退程序化烘焙。
        private static void ApplyExternalOverrides()
        {
            _handRuneRing = Ext("RuneRing", _handRuneRing);
            _handDivineCircle = Ext("HandDivineCircle", _handDivineCircle);
            _handRuneGlow = Ext("HandRuneGlow", _handRuneGlow);
            _handAsh = Ext("HandAsh", _handAsh);
            _handEmber = Ext("HandEmber", _handEmber);
            _handScorch = Ext("HandScorch", _handScorch);
            _handEmbersFloat = Ext("HandEmbersFloat", _handEmbersFloat);
        }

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
            catch (System.Exception __safeEx)
            { Code.Core.Safe.Report("CombatFxArt", __safeEx); }
            return pFallback;
        }

        private static Sprite MakeHandRuneRing(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = 0f;
                a = Mathf.Max(a, DBand(r, 0.86f, 0.030f));
                a = Mathf.Max(a, DBand(r, 0.60f, 0.014f) * 0.75f);
                float seg = Mathf.Repeat(ang, Mathf.PI * 2f / 12f) / (Mathf.PI * 2f / 12f);
                if (seg > 0.25f && seg < 0.45f && r > 0.66f && r < 0.80f)
                    a = Mathf.Max(a, 0.85f);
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

        private static Sprite MakeHandDivineCircle(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = Mathf.Max(DBand(r, 0.90f, 0.026f), DBand(r, 0.74f, 0.012f) * 0.8f);
                a = Mathf.Max(a, DBand(r, 0.30f, 0.010f) * 0.6f);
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
                float tick = Mathf.Repeat(ang, Mathf.PI / 24f);
                if (tick < 0.10f && r > 0.78f && r < 0.87f) a = Mathf.Max(a, 0.7f);
                return Mathf.Clamp01(a);
            });
        }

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
                    if (Mathf.Abs(ly - 0.36f) < 0.018f && Mathf.Abs(lx) < 0.16f) a = Mathf.Max(a, 0.80f);
                    if (Mathf.Abs(lx) < 0.018f && ly > 0.22f && ly < 0.44f) a = Mathf.Max(a, 0.70f);
                    if (Mathf.Abs(ly - 0.24f) < 0.014f && lx > -0.10f && lx < 0.10f) a = Mathf.Max(a, 0.55f);
                }
                return Mathf.Clamp01(a);
            });
        }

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
    }
}
