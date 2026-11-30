// ============================================================
// 星辰绕身·图元烘焙（v1.0.5）
//
// 参考视频《执道境·诸星绕身》的观感：轨道不是一条平滑曲线，而是一圈
// 粗细不一、带缺口的像素方块；块面本身有三阶明暗（上亮/体/下暗）。
// 因此这里不做"线框椭圆"，而是把每一块虚线直接烘焙到 320×320 的贴图上：
//
//   Ring(spec, front=false) → 椭圆后半（画在本体之下）
//   Ring(spec, front=true)  → 椭圆前半（画在本体之上）
//
// 拆前后两半是为了让轨道真的从角色身后穿过，而不是一圈浮在身前的光环。
// 贴图 ppu = 边长，因此「1 张 = 1 世界单位」，运行时按轨道直径缩放即可。
//
// 其余图元：亮头四芒星、带环行星、星尘雾、星爆扇面。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static class CelestialArt
    {
        private const int RingSize = 320;
        private const int GlintSize = 48;
        private const int PlanetSize = 44;
        private const int HazeSize = 192;
        private const int FanSize = 160;

        private static readonly Dictionary<int, Sprite> _rings = new Dictionary<int, Sprite>(8);
        private static readonly Sprite[] _fans = new Sprite[2];
        private static Sprite _glint;
        private static Sprite _planet;
        private static Sprite _haze;

        // ---------------------------------------------------------- 对外 --

        internal static Sprite Ring(CelestialOrbitSpec pSpec, bool pFront)
        {
            int key = pSpec.Seed * 2 + (pFront ? 1 : 0);
            Sprite cached;
            if (_rings.TryGetValue(key, out cached) && cached != null) return cached;
            Sprite s = BuildRing(pSpec, pFront);
            _rings[key] = s;
            return s;
        }

        internal static Sprite Glint
        {
            get { if (_glint == null) _glint = BuildGlint(); return _glint; }
        }

        internal static Sprite Planet
        {
            get { if (_planet == null) _planet = BuildPlanet(); return _planet; }
        }

        internal static Sprite Haze
        {
            get { if (_haze == null) _haze = BuildHaze(); return _haze; }
        }

        internal static Sprite BurstFan(int pVariant)
        {
            int v = pVariant & 1;
            if (_fans[v] == null) _fans[v] = BuildFan(v);
            return _fans[v];
        }

        /// <summary>清空缓存（换世界/销毁时调用；贴图随之释放）。</summary>
        internal static void Clear()
        {
            _rings.Clear();
            _glint = null;
            _planet = null;
            _haze = null;
            _fans[0] = null;
            _fans[1] = null;
        }

        // ---------------------------------------------------------- 轨道 --

        private static Sprite BuildRing(CelestialOrbitSpec pSpec, bool pFront)
        {
            const int S = RingSize;
            var px = new Color32[S * S];
            // int 与 uint 混算会提升到 long，必须显式转 uint（否则编译期报无隐式转换）
            var rng = new Rng(unchecked((uint)pSpec.Seed * 1103515245u + (pFront ? 0x9E3779B9u : 0u)));
            float half = S * 0.5f;
            float R = S * 0.452f;
            Color body = PaletteColor(pSpec.Palette);
            float ct = Mathf.Cos(pSpec.Tilt);
            float st = Mathf.Sin(pSpec.Tilt);

            for (int i = 0; i < pSpec.Dashes; i++)
            {
                // 随机数必须"无条件消费"，否则前后半环会得到两套不同花纹
                float jitterA = rng.Range(-0.008f, 0.008f);
                float skipRoll = rng.Next();
                float bodyRoll = rng.Next();
                float lenRoll = rng.Next();
                float thRoll = rng.Next();

                float a = i / (float)pSpec.Dashes * Mathf.PI * 2f + jitterA;
                if (skipRoll < 0.11f) continue;                       // 缺口

                float ex = Mathf.Cos(a) * R;
                float ey = Mathf.Sin(a) * R * pSpec.Squash;
                float yRot = ex * st + ey * ct;
                if ((yRot >= 0f) != pFront) continue;                 // 前后半环分流

                // 亮弧：以亮头初始相位为中心，向两侧衰减（幅度刻意压低，
                // 真正的高光由运行时的亮头光晕承担，避免轨道上留一块永久亮点）
                float d = Mathf.Repeat(a - pSpec.Phase, Mathf.PI * 2f) / 2.0f;
                float hot = d < 1f ? Mathf.Pow(1f - d, 1.3f) : 0f;
                float lit = Mathf.Min(1f, 0.40f + 0.28f * bodyRoll + 0.35f * hot);

                float len = (11f + 8f * lenRoll) * (0.70f + 0.52f * hot);
                float th = (3.6f + 2.2f * thRoll) * (0.85f + 0.28f * hot);
                float ang = Mathf.Atan2(Mathf.Cos(a) * R * pSpec.Squash, -Mathf.Sin(a) * R) + pSpec.Tilt;

                PlotDash(px, S, half + ex * ct - ey * st, half + ex * st + ey * ct,
                         ang, len, th, body, lit, hot);
            }

            // 轨道外侧的极细星点：打散"整条线"的机械感
            int specks = Mathf.RoundToInt(pSpec.Dashes * 1.4f);
            for (int i = 0; i < specks; i++)
            {
                float a = rng.Next() * Mathf.PI * 2f;
                float k = 1f + rng.Range(-0.02f, 0.05f);
                float alpha = rng.Range(0.18f, 0.60f);
                float ex = Mathf.Cos(a) * R * k;
                float ey = Mathf.Sin(a) * R * pSpec.Squash * k;
                float yRot = ex * st + ey * ct;
                if ((yRot >= 0f) != pFront) continue;
                Write(px, S, Mathf.RoundToInt(half + ex * ct - ey * st),
                      Mathf.RoundToInt(half + ex * st + ey * ct),
                      body.r * 1.5f, body.g * 1.5f, body.b * 1.5f, alpha);
            }

            return Build(px, S);
        }

        /// <summary>把一块带三阶明暗的虚线方块写进像素缓冲。</summary>
        private static void PlotDash(Color32[] pPx, int pSize, float pCx, float pCy,
            float pAngle, float pLen, float pTh, Color pBody, float pLit, float pHot)
        {
            float ca = Mathf.Cos(pAngle), sa = Mathf.Sin(pAngle);
            float hx = Mathf.Abs(ca) * pLen * 0.5f + Mathf.Abs(sa) * pTh * 0.5f + 1f;
            float hy = Mathf.Abs(sa) * pLen * 0.5f + Mathf.Abs(ca) * pTh * 0.5f + 1f;
            int x0 = Mathf.FloorToInt(pCx - hx), x1 = Mathf.CeilToInt(pCx + hx);
            int y0 = Mathf.FloorToInt(pCy - hy), y1 = Mathf.CeilToInt(pCy + hy);

            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x + 0.5f - pCx;
                    float dy = y + 0.5f - pCy;
                    float u = dx * ca + dy * sa;      // 沿切线
                    float v = -dx * sa + dy * ca;     // 垂直切线
                    if (Mathf.Abs(u) > pLen * 0.5f || Mathf.Abs(v) > pTh * 0.5f) continue;

                    float tone;
                    float alpha;
                    if (v < -pTh * 0.16f)                       // 上沿高光
                    {
                        tone = 1.32f + 0.22f * pHot;
                        alpha = 0.50f + 0.50f * pLit;
                    }
                    else if (v > pTh * 0.20f)                   // 下沿阴影
                    {
                        tone = 0.48f;
                        alpha = 0.60f + 0.40f * pLit;
                    }
                    else                                        // 主体
                    {
                        tone = 1.00f + 0.55f * pHot;
                        alpha = 0.60f + 0.40f * pLit;
                    }

                    Write(pPx, pSize, x, y, pBody.r * tone, pBody.g * tone, pBody.b * tone, alpha);
                }
            }
        }

        // ------------------------------------------------------ 亮头/行星 --

        private static Sprite BuildGlint()
        {
            const int S = GlintSize;
            var px = new Color32[S * S];
            float m = S * 0.5f;
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float dx = x + 0.5f - m;
                    float dy = y + 0.5f - m;
                    float r = Mathf.Sqrt(dx * dx + dy * dy) / m;
                    if (r > 1f) continue;
                    float core = Mathf.Clamp01(1f - r);
                    core = core * core * core;

                    // 十字芒：横向长、纵向短，边缘快速衰减，读起来才像"星"而不是"光斑"
                    float crossH = Mathf.Exp(-Mathf.Abs(dy) * 1.15f) * Mathf.Clamp01(1f - Mathf.Abs(dx) / m);
                    float crossV = Mathf.Exp(-Mathf.Abs(dx) * 1.15f) * Mathf.Clamp01(1f - Mathf.Abs(dy) / (m * 0.55f));
                    float a = Mathf.Max(core, Mathf.Max(crossH * 0.85f, crossV * 0.75f));
                    if (a <= 0.004f) continue;

                    Write(px, S, x, y,
                          Mathf.Lerp(1f, 1f, core),
                          Mathf.Lerp(0.84f, 1f, core),
                          Mathf.Lerp(0.58f, 0.96f, core),
                          a);
                }
            }
            return Build(px, S);
        }

        private static Sprite BuildPlanet()
        {
            const int S = PlanetSize;
            var px = new Color32[S * S];
            float m = S * 0.5f;
            const float ringR = 18f, ringHalf = 1.35f, tilt = -0.55f;
            float ct = Mathf.Cos(tilt), st = Mathf.Sin(tilt);

            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float dx = x + 0.5f - m;
                    float dy = y + 0.5f - m;

                    // 环：把像素逆旋转回环平面，再压扁成椭圆
                    float rx = dx * ct + dy * st;
                    float ry = -dx * st + dy * ct;
                    float ry2 = ry / 0.28f;
                    float rr = Mathf.Sqrt(rx * rx + ry2 * ry2);
                    bool onRing = Mathf.Abs(rr - ringR) <= ringHalf && Mathf.Abs(rx) <= ringR + 1f;
                    bool frontRing = onRing && ry > 0f;

                    float bodyR = 8.6f;
                    bool onBody = dx * dx + dy * dy <= bodyR * bodyR;

                    if (onBody)
                    {
                        // 球体：左上受光，右下压暗
                        float k = Mathf.Clamp01((dx * 0.6f + dy * 0.8f) / bodyR * 0.5f + 0.5f);
                        Write(px, S, x, y,
                              Mathf.Lerp(0.52f, 0.20f, k),
                              Mathf.Lerp(0.41f, 0.14f, k),
                              Mathf.Lerp(0.70f, 0.30f, k), 1f);
                    }
                    else if (frontRing)
                    {
                        Write(px, S, x, y, 0.78f, 0.68f, 1.00f, 0.95f);
                    }
                    else if (onRing)
                    {
                        Write(px, S, x, y, 0.58f, 0.46f, 0.88f, 0.55f);
                    }
                }
            }
            return Build(px, S);
        }

        // ------------------------------------------------------ 雾与星爆 --

        private static Sprite BuildHaze()
        {
            const int S = HazeSize;
            var px = new Color32[S * S];
            float m = S * 0.5f;
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float dx = (x + 0.5f - m) / m;
                    float dy = (y + 0.5f - m) / m;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r >= 1f) continue;
                    float fall = Mathf.Pow(1f - r, 2.4f);
                    // 稀疏颗粒：让雾面有"星尘"的颗粒感，而不是一块纯渐变
                    float n = Hash01(x * 7 + y * 131);
                    float a = fall * (0.32f + 0.40f * n);
                    if (a <= 0.004f) continue;
                    Write(px, S, x, y, 1f, 0.86f, 0.62f, a);
                }
            }
            return Build(px, S);
        }

        private static Sprite BuildFan(int pVariant)
        {
            const int S = FanSize;
            var px = new Color32[S * S];
            float m = S * 0.5f;
            int rays = 20;
            for (int i = 0; i < rays; i++)
            {
                float ang = i / (float)rays * Mathf.PI * 2f + (pVariant == 0 ? 0.2f : 0.05f);
                float len = (0.55f + 0.42f * Hash01(i * 37 + pVariant * 911)) * m * 0.94f;
                float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
                for (float t = 0.10f; t < 1f; t += 0.004f)
                {
                    float d = len * t;
                    float a = Mathf.Pow(1f - t, 1.7f) * 0.9f;
                    int x = Mathf.RoundToInt(m + ca * d);
                    int y = Mathf.RoundToInt(m + sa * d);
                    Write(px, S, x, y, 1f, 0.94f, 0.78f, a);
                    Write(px, S, x + 1, y, 1f, 0.94f, 0.78f, a * 0.45f);
                }
            }
            // 中心亮核
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float dx = x + 0.5f - m, dy = y + 0.5f - m;
                    float r = Mathf.Sqrt(dx * dx + dy * dy) / (m * 0.30f);
                    if (r >= 1f) continue;
                    Write(px, S, x, y, 1f, 1f, 0.96f, Mathf.Pow(1f - r, 2f));
                }
            }
            return Build(px, S);
        }

        // ---------------------------------------------------------- 工具 --

        private static Color PaletteColor(CelestialPalette pPalette)
        {
            switch (pPalette)
            {
                case CelestialPalette.Ivory: return new Color(0.91f, 0.855f, 0.737f);
                case CelestialPalette.Violet: return new Color(0.788f, 0.698f, 1.00f);
                default: return new Color(0.965f, 0.816f, 0.573f);
            }
        }

        private static void Write(Color32[] pPx, int pSize, int pX, int pY, float pR, float pG, float pB, float pA)
        {
            if (pX < 0 || pY < 0 || pX >= pSize || pY >= pSize) return;
            if (pA <= 0.004f) return;
            int i = pY * pSize + pX;
            if (pPx[i].a >= (byte)Mathf.Clamp(pA * 255f, 0f, 255f)) return;   // 已有更实的像素不覆盖
            pPx[i] = new Color32(
                (byte)Mathf.Clamp(pR * 255f, 0f, 255f),
                (byte)Mathf.Clamp(pG * 255f, 0f, 255f),
                (byte)Mathf.Clamp(pB * 255f, 0f, 255f),
                (byte)Mathf.Clamp(pA * 255f, 0f, 255f));
        }

        private static Sprite Build(Color32[] pPx, int pSize)
        {
            var tex = new Texture2D(pSize, pSize, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            tex.SetPixels32(pPx);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, pSize, pSize), new Vector2(0.5f, 0.5f),
                pSize, 0, SpriteMeshType.FullRect);
        }

        private static float Hash01(int pV)
        {
            unchecked
            {
                uint x = (uint)pV * 2654435761u;
                x ^= x >> 15;
                x *= 2246822519u;
                x ^= x >> 13;
                return (x & 0xFFFFFF) / 16777216f;
            }
        }

        /// <summary>确定性线性同余：同一 seed 在任何设备上画出同一套虚线。</summary>
        private sealed class Rng
        {
            private uint _s;
            internal Rng(uint pSeed) { _s = pSeed | 1u; }
            internal float Next()
            {
                unchecked
                {
                    _s = _s * 1664525u + 1013904223u;
                    return (_s >> 8) * (1f / 16777216f);
                }
            }
            internal float Range(float pMin, float pMax) { return pMin + (pMax - pMin) * Next(); }
        }
    }
}
