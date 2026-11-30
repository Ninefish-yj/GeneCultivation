// ============================================================
// 超神·法相图元（v1.0.7）
//
// 参考《执道境·诸星绕身》21 秒那尊人形：高瘦、窄肩、双臂在腹前交叠，
// 通体灰白长袍，腰束金带、垂一条金穗，裙摆碎成几十条布幅，半透明可透地面。
//
// 拆件烘焙：

//   · Torso   256×384  腰 → 头顶（头/冠/肩披/内襟/双臂/腰带），pivot 在底边
//   · Ribbon  128×512  单条布幅（顶窄、中宽、底收尖，边缘破碎），pivot 在顶边
//   · Tassel   32×320  腰间金穗 + 坠子，pivot 在顶边
//   · Core    128×128  胸口光核
//
// ppu 取贴图高度，因此「1 张 = 1 世界单位高」，宽度按宽高比自动换算；
// 运行时躯干 scale=12、飘带 scale.y=9 就直接是格数。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static class DharmaArt
    {
        private const int TorsoW = 256;
        private const int TorsoH = 384;
        private const int SkirtW = 256;
        private const int SkirtH = 512;
        private const int RibbonW = 128;
        private const int RibbonH = 512;
        private const int RibbonVariants = 4;
        private const int TasselW = 32;
        private const int TasselH = 320;
        private const int CoreSize = 128;

        private static Sprite _torso;
        private static Sprite _skirt;
        private static Sprite _tassel;
        private static Sprite _core;
        private static readonly Sprite[] _ribbons = new Sprite[RibbonVariants];

        // ---------------------------------------------------------- 对外 --

        internal static Sprite Torso
        {
            get { if (_torso == null) _torso = BuildTorso(); return _torso; }
        }

        internal static Sprite Skirt
        {
            get { if (_skirt == null) _skirt = BuildSkirt(); return _skirt; }
        }

        internal static Sprite Ribbon(int pIndex)
        {
            int v = pIndex % RibbonVariants;
            if (v < 0) v += RibbonVariants;
            if (_ribbons[v] == null) _ribbons[v] = BuildRibbon(v);
            return _ribbons[v];
        }

        internal static Sprite Tassel
        {
            get { if (_tassel == null) _tassel = BuildTassel(); return _tassel; }
        }

        internal static Sprite Core
        {
            get { if (_core == null) _core = BuildCore(); return _core; }
        }

        /// <summary>释放缓存（换世界/销毁时调用）。</summary>
        internal static void Clear()
        {
            _torso = null;
            _skirt = null;
            _tassel = null;
            _core = null;
            for (int i = 0; i < _ribbons.Length; i++) _ribbons[i] = null;
        }

        // ---------------------------------------------------------- 躯干 --

        /// <summary>
        /// 躯干半宽：腰 30 → 胸 40 → 腋 46 → 肩峰 60（突然展宽）→ 颈根 20 → 0。
        /// 关键是肩那一档要给"平台"，否则整件袍子会变成一个三角帐篷。
        /// </summary>
        private static float TorsoHalfWidth(float pY)
        {
            if (pY >= 300f) return 0f;
            if (pY >= 280f) return Mathf.Lerp(24f, 0f, (pY - 280f) / 20f);
            if (pY >= 262f) return Mathf.Lerp(30f, 24f, (pY - 262f) / 18f);
            if (pY >= 246f) return Mathf.Lerp(52f, 38f, (pY - 246f) / 16f);   // 肩 → 颈
            if (pY >= 230f) return 56f;                                        // 肩峰平台
            if (pY >= 200f) return Mathf.Lerp(54f, 56f, (pY - 200f) / 30f);
            if (pY >= 160f) return Mathf.Lerp(51f, 54f, (pY - 160f) / 40f);
            if (pY >= 100f) return Mathf.Lerp(48f, 51f, (pY - 100f) / 60f);
            if (pY >= 50f) return Mathf.Lerp(46f, 48f, (pY - 50f) / 50f);
            return Mathf.Lerp(45f, 46f, pY / 50f);
        }

        private static Sprite BuildTorso()
        {
            var px = new Color32[TorsoW * TorsoH];
            float cx = TorsoW * 0.5f;

            for (int y = 0; y < TorsoH; y++)
            {
                float hw = TorsoHalfWidth(y);
                if (hw <= 0.5f) continue;
                float t = y / (float)TorsoH;

                for (int x = 0; x < TorsoW; x++)
                {
                    float dx = x + 0.5f - cx;
                    float d = dx / hw;
                    if (Mathf.Abs(d) > 1f) continue;

                    float feather = Mathf.Clamp01((1f - Mathf.Abs(d)) * hw / 2.4f);

                    // 内襟：窄而深，像对襟内袍（原来是 30px 太宽，像一道门缝）
                    if (Mathf.Abs(dx) < 14f && y > 16f && y < 250f)
                    {
                        Write(px, TorsoW, TorsoH, x, y, 0.16f, 0.18f, 0.21f, 0.72f * feather);
                        continue;
                    }
                    // 门襟：内襟两侧各一条更亮的宽边，像外袍翻出来的领口
                    if (Mathf.Abs(dx) >= 14f && Mathf.Abs(dx) < 32f && y > 16f && y < 198f)
                    {
                        Write(px, TorsoW, TorsoH, x, y, 0.82f, 0.84f, 0.80f, 0.66f * feather);
                        continue;
                    }

                    // 腰带：贴在底边，位置就是"腰"
                    if (y >= 0 && y <= 16 && Mathf.Abs(dx) < hw * 0.98f)
                    {
                        Write(px, TorsoW, TorsoH, x, y, 0.86f, 0.70f, 0.34f, 0.90f * feather);
                        continue;
                    }

                    // 肩披：肩峰一段更亮，边界用平滑过渡而不是硬切
                    float cape = Mathf.Clamp01(1f - Mathf.Abs(y - 236f) / 22f);
                    float lum = Mathf.Lerp(0.52f, 0.74f, t);
                    if (cape > 0.01f) lum = Mathf.Lerp(lum, 0.74f, cape * 0.55f);

                    // 纵向布褶：亮的褶皱和暗的沟交替
                    float fold = 0.78f + 0.22f * Mathf.Abs(Mathf.Sin(d * 21f + t * 3.4f));
                    // 吃水线：侧缘提亮一圈，让剪影不糊在背景里
                    float rim = Mathf.Abs(d) > 0.86f ? 1.18f : 1f;
                    // 中央实、侧缘透，避免整块像纸板
                    float body = 0.58f + 0.26f * (1f - Mathf.Abs(d));

                    Write(px, TorsoW, TorsoH, x, y,
                          lum * 0.96f * rim, lum * 1.00f * rim, lum * 1.04f * rim,
                          body * feather * fold);
                }
            }

            // 双臂：上臂外张、前臂内收，双手在腹前交叠
            DrawArm(px, TorsoW, TorsoH, cx - 50f, 232f, cx - 60f, 144f, cx - 11f, 86f);
            DrawArm(px, TorsoW, TorsoH, cx + 50f, 232f, cx + 60f, 144f, cx + 11f, 86f);

            // 头与冠
            DrawHead(px, TorsoW, TorsoH, cx, 270f);

            return Build(px, TorsoW, TorsoH, 0.5f, 0f);
        }

        /// <summary>一条手臂：肩 → 肘 → 手三段胶囊 + 袖口。</summary>
        private static void DrawArm(Color32[] pPx, int pW, int pH,
            float pX0, float pY0, float pX1, float pY1, float pX2, float pY2)
        {
            Capsule(pPx, pW, pH, pX0, pY0, pX1, pY1, 15f, 0.46f);
            Capsule(pPx, pW, pH, pX1, pY1, pX2, pY2, 12f, 0.44f);
            // 袖口：手后方一团略亮的布，形成宽袖（原先太大太亮，像两只白护腕）
            Ellipse(pPx, pW, pH, pX2, pY2 + 7f, 13f, 18f, 0.66f, 0.68f, 0.65f, 0.30f);
            // 手：深色小团
            Ellipse(pPx, pW, pH, pX2, pY2 + 1f, 5.5f, 7f, 0.13f, 0.15f, 0.18f, 0.82f);
        }

        private static void DrawHead(Color32[] pPx, int pW, int pH, float pCx, float pCy)
        {
            // 颈
            Capsule(pPx, pW, pH, pCx, 238f, pCx, 262f, 9f, 0.55f);
            // 头：略长的椭圆
            Ellipse(pPx, pW, pH, pCx, pCy, 27f, 34f, 0.13f, 0.15f, 0.18f, 0.90f);
            // 面部受光的一侧
            Ellipse(pPx, pW, pH, pCx - 8f, pCy + 2f, 13f, 18f, 0.27f, 0.28f, 0.30f, 0.42f);
            // 冠：八条向上的细线，长短交错
            for (int i = 0; i < 5; i++)
            {
                float u = i / 4f * 2f - 1f;
                float bx = pCx + u * 13f;
                float by = pCy + 26f;
                float tx = pCx + u * 26f;
                float ty = pCy + 32f + (i % 2 == 0 ? 7f : 0f);
                Capsule(pPx, pW, pH, bx, by, tx, ty, 2.2f, 0.46f);
            }
        }

        // ---------------------------------------------------------- 裙底 --

        /// <summary>
        /// 钟形底布：顶部贴腰（30px 半宽）、底部铺到 112px 半宽，边缘碎成絮。
        /// 只铺一层很淡的布，让 12 条飘带之间不再是"空架子"。
        /// </summary>
        private static Sprite BuildSkirt()
        {
            var px = new Color32[SkirtW * SkirtH];
            float cx = SkirtW * 0.5f;

            for (int y = 0; y < SkirtH; y++)
            {
                float t = 1f - y / (float)SkirtH;   // 0 顶 1 底
                float hw = 50f + 92f * Mathf.Pow(t, 1.45f);
                float jag = 0.92f + 0.16f * Noise1(t * 7f, 3);

                for (int x = 0; x < SkirtW; x++)
                {
                    // 底边按列错落，避免裙摆被一刀切平
                    if (t > 0.88f + 0.12f * Noise1(x * 0.07f, 9)) continue;

                    float dx = x + 0.5f - cx;
                    if (Mathf.Abs(dx) > hw * jag) continue;

                    float e = 1f - Mathf.Abs(dx) / (hw * jag);
                    float feather = Mathf.Clamp01(e * 5f);
                    // 纵向布褶：越往下越明显
                    float fold = 0.84f + 0.16f * Mathf.Abs(Mathf.Sin(dx * 0.13f + t * 2.1f));
                    float lum = Mathf.Lerp(0.70f, 0.52f, t);
                    float a = (0.56f - 0.16f * t) * feather * fold;
                    Write(px, SkirtW, SkirtH, x, y, lum * 0.98f, lum, lum * 1.03f, a);
                }
            }
            return Build(px, SkirtW, SkirtH, 0.5f, 1f);
        }

        // ---------------------------------------------------------- 飘带 --

        private static Sprite BuildRibbon(int pSeed)
        {
            var px = new Color32[RibbonW * RibbonH];
            float cx = RibbonW * 0.5f;

            for (int y = 0; y < RibbonH; y++)
            {
                float t = 1f - y / (float)RibbonH;   // 0 顶 1 底
                // 顶部窄、中部最宽、底部收尖
                float w = 6f + 46f * Mathf.Pow(Mathf.Sin(t * Mathf.PI), 0.66f);
                if (w < 0.6f) continue;

                // 布幅自然弯：越往下摆得越开
                float dir = (pSeed % 2 == 0) ? 1f : -1f;
                float bend = dir * (pSeed * 9f % 23f) + dir * 46f * t * t + Mathf.Sin(t * 4.2f + pSeed) * 7f * t;
                float center = cx + bend;

                // 边缘破碎：沿纵向的确定性噪声
                float jag = 0.80f + 0.34f * Noise1(t * 11f, pSeed);

                for (int x = 0; x < RibbonW; x++)
                {
                    float dx = x + 0.5f - center;
                    float halfW = w * jag * 0.5f;
                    if (Mathf.Abs(dx) > halfW) continue;

                    float edge = 1f - Mathf.Abs(dx) / halfW;     // 0 边缘 1 中轴
                    float feather = Mathf.Clamp01(edge * 6f);
                    // 边缘提亮：布幅翻卷处受光
                    float lum = Mathf.Lerp(0.74f, 0.52f, Mathf.Clamp01(edge * 1.5f));
                    // 底部化雾：尾端渐隐
                    float tail = t > 0.82f ? Mathf.Clamp01((1f - t) / 0.18f) : 1f;
                    float a = 0.60f * feather * tail;
                    Write(px, RibbonW, RibbonH, x, y, lum, lum * 1.01f, lum * 0.98f, a);
                }
            }
            return Build(px, RibbonW, RibbonH, 0.5f, 1f);
        }

        // ---------------------------------------------------------- 金穗 --

        private static Sprite BuildTassel()
        {
            var px = new Color32[TasselW * TasselH];
            float cx = TasselW * 0.5f;

            // 主线：顶端系在腰带上，微微收细
            for (int y = 0; y < TasselH - 26; y++)
            {
                float t = y / (float)TasselH;
                float w = Mathf.Lerp(2.6f, 1.2f, t);
                float sway = Mathf.Sin(t * 2.2f) * 2.6f;
                for (int x = 0; x < TasselW; x++)
                {
                    float dx = x + 0.5f - (cx + sway);
                    if (Mathf.Abs(dx) > w) continue;
                    Write(px, TasselW, TasselH, x, y, 0.90f, 0.74f, 0.36f, 0.88f);
                }
            }

            // 坠子：菱形，比线亮
            float ty = 30f;
            float tw = 9f, th = 20f;
            for (int y = 0; y < TasselH; y++)
            {
                for (int x = 0; x < TasselW; x++)
                {
                    float dx = Mathf.Abs(x + 0.5f - cx) / tw;
                    float dy = Mathf.Abs(y + 0.5f - ty) / th;
                    if (dx + dy > 1f) continue;
                    float a = 0.92f * Mathf.Clamp01((1f - (dx + dy)) * 4f);
                    Write(px, TasselW, TasselH, x, y, 1f, 0.88f, 0.58f, a);
                }
            }
            return Build(px, TasselW, TasselH, 0.5f, 1f);
        }

        // ---------------------------------------------------------- 光核 --

        private static Sprite BuildCore()
        {
            const int S = CoreSize;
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

                    float glow = Mathf.Pow(1f - r, 2.3f) * 0.70f;
                    float core = r < 0.24f ? Mathf.Pow(1f - r / 0.24f, 1.4f) * 0.80f : 0f;
                    float a = glow + core;
                    if (a <= 0.004f) continue;

                    float warm = Mathf.Clamp01(1f - r / 0.5f);
                    Write(px, S, S, x, y,
                          Mathf.Lerp(1.00f, 1.00f, warm),
                          Mathf.Lerp(0.76f, 0.94f, warm),
                          Mathf.Lerp(0.40f, 0.76f, warm),
                          a);
                }
            }
            return Build(px, S, S, 0.5f, 0.5f);
        }

        // ---------------------------------------------------------- 工具 --

        private static void Capsule(Color32[] pPx, int pW, int pH,
            float pX0, float pY0, float pX1, float pY1, float pRadius, float pAlpha)
        {
            float minX = Mathf.Min(pX0, pX1) - pRadius, maxX = Mathf.Max(pX0, pX1) + pRadius;
            float minY = Mathf.Min(pY0, pY1) - pRadius, maxY = Mathf.Max(pY0, pY1) + pRadius;
            int x0 = Mathf.Max(0, (int)minX), x1 = Mathf.Min(pW - 1, (int)maxX);
            int y0 = Mathf.Max(0, (int)minY), y1 = Mathf.Min(pH - 1, (int)maxY);

            float vx = pX1 - pX0, vy = pY1 - pY0;
            float len2 = vx * vx + vy * vy;
            if (len2 < 1e-4f) len2 = 1e-4f;

            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float px = x + 0.5f - pX0, py = y + 0.5f - pY0;
                    float t = Mathf.Clamp01((px * vx + py * vy) / len2);
                    float qx = px - vx * t, qy = py - vy * t;
                    float dist = Mathf.Sqrt(qx * qx + qy * qy);
                    if (dist > pRadius) continue;
                    float a = pAlpha * Mathf.Clamp01((pRadius - dist) / 1.6f);
                    Write(pPx, pW, pH, x, y, 0.58f, 0.60f, 0.58f, a);
                }
            }
        }

        private static void Ellipse(Color32[] pPx, int pW, int pH, float pCx, float pCy,
            float pRx, float pRy, float pR, float pG, float pB, float pAlpha)
        {
            int w = pW, h = pH;
            int x0 = Mathf.Max(0, (int)(pCx - pRx)), x1 = Mathf.Min(w - 1, (int)(pCx + pRx));
            int y0 = Mathf.Max(0, (int)(pCy - pRy)), y1 = Mathf.Min(h - 1, (int)(pCy + pRy));

            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float dx = (x + 0.5f - pCx) / pRx;
                    float dy = (y + 0.5f - pCy) / pRy;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r > 1f) continue;
                    float a = pAlpha * Mathf.Clamp01((1f - r) * Mathf.Min(pRx, pRy) / 1.8f);
                    Write(pPx, w, h, x, y, pR, pG, pB, a);
                }
            }
        }

        private static void Write(Color32[] pPx, int pW, int pH, int pX, int pY,
            float pR, float pG, float pB, float pA)
        {
            if (pX < 0 || pY < 0 || pX >= pW || pY >= pH) return;
            float sa = pA < 0f ? 0f : (pA > 1f ? 1f : pA);
            if (sa <= 0.001f) return;

            int i = pY * pW + pX;
            Color32 dst = pPx[i];
            float da = dst.a / 255f;
            float oa = sa + da * (1f - sa);
            if (oa <= 0.0001f) return;

            float k = da * (1f - sa);
            pPx[i] = new Color32(
                (byte)Mathf.Clamp(Mathf.RoundToInt((pR * sa + (dst.r / 255f) * k) / oa * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt((pG * sa + (dst.g / 255f) * k) / oa * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt((pB * sa + (dst.b / 255f) * k) / oa * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(oa * 255f), 0, 255));
        }

        private static Sprite Build(Color32[] pPx, int pW, int pH, float pPivotX, float pPivotY)
        {
            var tex = new Texture2D(pW, pH, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            tex.SetPixels32(pPx);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, pW, pH), new Vector2(pPivotX, pPivotY),
                pH, 0, SpriteMeshType.FullRect);
        }

        private static float Noise1(float pX, int pSeed)
        {
            int i = Mathf.FloorToInt(pX);
            float f = pX - i;
            float a = Hash01(i + pSeed * 7919);
            float b = Hash01(i + 1 + pSeed * 7919);
            float u = f * f * (3f - 2f * f);
            return a + (b - a) * u;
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
    }
}
