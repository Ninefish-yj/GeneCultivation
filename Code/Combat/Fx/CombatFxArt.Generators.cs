// ============================================================
// 文件: CombatFxArt.Generators.cs
// 归属: CombatFxArt（程序化战斗图元工厂）
// 职责: 基础图元生成：Make/MakeShaded、噪声、进阶命中图元与通用 alpha 函数
// 说明: 由原 CombatFxArt.cs 按职责拆分，方法体与行为未改动。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        /// <summary>v0.28.39：带自定义明暗的精灵（逐帧动画用）</summary>
        private static Sprite MakeShaded(int w, int h, System.Func<int, int, float> pAlpha, System.Func<int, int, float> pShade)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float a = Mathf.Clamp01(pAlpha(x, y));
                    if (a <= 0f) { px[y * w + x] = new Color32(255, 255, 255, 0); continue; }
                    float s = Mathf.Clamp01(pShade(x, y));
                    int noise = ((x * 73856093) ^ (y * 19349663)) & 15;      // 0~15
                    float grain = 1f - noise / 15f * 0.08f;                    // ±8% 颗粒
                    byte v = (byte)Mathf.RoundToInt(Mathf.Clamp01(s * grain) * 255f);
                    px[y * w + x] = new Color32(v, v, v, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }
        /// <summary>v0.57.0：alpha 缓冲复用，避免每次生成图元都 new（运行时懒生成路径也会走这里）。</summary>
        private static float[] _alphaBuf;
        /// <summary>v0.57.0：色阶带缓冲复用（0..3），供带边界检测使用。</summary>
        private static byte[] _bandBuf;

        /// <summary>v0.48.4：全工程唯一的程序化精灵工厂。
        /// v0.57.0：改为动漫色阶（四阶量化 + 白核 + 描边高光），不再有"纯白剪影"的分叉实现。
        /// ppu 与像素宽度等比：提高分辨率时传 DesignPpu(设计宽, 实际宽)，世界尺寸保持不变。</summary>
        internal static Sprite BuildSprite(int w, int h, Func<int, int, float> alpha,
            float ppu = 100f, FilterMode filter = FilterMode.Bilinear, bool pCel = true)
        {
            // 任何路径首次生成图元都保证整套库已就绪（Init 内部重入由 _initState=1 挡住）
            EnsureInit();
            int n = w * h;
            // 小图元（火花/碎石/细环，5~25px）：四阶色阶会退化成纯白块，保留原细明暗
            if (w < 32 || h < 32)
            {
                Color32[] small = new Color32[n];
                for (int y = 0; y < h; y++)
                {
                    int row = y * w;
                    for (int x = 0; x < w; x++)
                        small[row + x] = SmallShadePixel(x, y, w, h, Mathf.Clamp01(alpha(x, y)));
                }
                Sprite s0 = PackSprite(small, w, h, ppu, filter);
                if (_initState == 2) FlushAtlas();
                return s0;
            }
            if (_alphaBuf == null || _alphaBuf.Length < n) _alphaBuf = new float[n];
            float[] am = _alphaBuf;
            int solid = 0;
            for (int y = 0; y < h; y++)
            {
                int row = y * w;
                for (int x = 0; x < w; x++)
                {
                    float v = Mathf.Clamp01(alpha(x, y));
                    am[row + x] = v;
                    if (v > 0.5f) solid++;
                }
            }
            // 线描图元（法阵/纹章，覆盖率高但实心像素少）：不做四阶量化，避免细线被压成白块
            bool lineArt = solid < n * 0.22f;
            bool cel = pCel && !lineArt;
            // 色阶带预计算：带边界由噪声扰动，避免出现同心圆式的"一大块"
            byte[] bands = null;
            if (cel)
            {
                if (_bandBuf == null || _bandBuf.Length < n) _bandBuf = new byte[n];
                bands = _bandBuf;
                for (int y = 0; y < h; y++)
                {
                    int row = y * w;
                    for (int x = 0; x < w; x++)
                        bands[row + x] = am[row + x] <= 0.004f ? (byte)0 : CelBandOf(x, y, w, h);
                }
            }
            Color32[] px = new Color32[n];
            for (int y = 0; y < h; y++)
            {
                int row = y * w;
                for (int x = 0; x < w; x++)
                {
                    int i = row + x;
                    if (cel) px[i] = CelShadePixel(x, y, w, h, am[i], am, bands);
                    else if (lineArt) px[i] = CelLinePixel(x, y, w, h, am[i]);
                    else px[i] = SmoothDetailPixel(x, y, w, h, am[i], am);
                }
            }
            Sprite sp = PackSprite(px, w, h, ppu, filter);
            // 运行时惰性生成的图元不在 Init 内，写入后立即上传
            if (_initState == 2) FlushAtlas();
            return sp;
        }

        /// <summary>小图元专用（&lt;32px）：原版细明暗，不做色阶量化。</summary>
        private static Color32 SmallShadePixel(int x, int y, int w, int h, float a)
        {
            if (a <= 0.004f) return new Color32(255, 255, 255, 0);
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float maxR = Mathf.Max(1f, Mathf.Min(cx, cy));
            float dx = (x - cx) / maxR, dy = (y - cy) / maxR;
            float r = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
            float core = Mathf.Lerp(1.32f, 0.94f, r);
            float rim = Mathf.Clamp01(1f - Mathf.Abs(a - 0.55f) / 0.2f) * 0.5f;
            float edge = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1f, r)) * 0.14f;
            float grain = (((x * 13 + y * 7) & 7) / 7f - 0.5f) * 0.05f;
            float lum = Mathf.Clamp(core + rim + edge + grain, 0.72f, 1.5f);
            return new Color32(
                (byte)Mathf.Clamp(255f * lum, 0f, 255f),
                (byte)Mathf.Clamp(255f * (lum - edge * 0.55f), 0f, 255f),
                (byte)Mathf.Clamp(255f * (lum + edge), 0f, 255f),
                (byte)(a * 255f));
        }

        /// <summary>兼容入口：原型帧演化（无邻域 alpha 图）沿用细明暗。</summary>
        private static Color32 ShadePixel(int x, int y, int w, int h, float a)
            => SmallShadePixel(x, y, w, h, a);

        /// <summary>线描图元专用：整体提亮 + 中心白核，不做量化（保护细结构）。</summary>
        private static Color32 CelLinePixel(int x, int y, int w, int h, float a)
        {
            if (a <= 0.004f) return new Color32(255, 255, 255, 0);
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float maxR = Mathf.Max(1f, Mathf.Min(cx, cy));
            float dx = (x - cx) / maxR, dy = (y - cy) / maxR;
            float r = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
            float tone = Mathf.Lerp(1.42f, 1.16f, r);
            if (r < 0.12f) tone = 1.60f;
            float grain = (((x * 13 + y * 7) & 7) / 7f - 0.5f) * 0.03f;
            float lum = tone + grain;
            float warm = Mathf.Clamp01(Mathf.InverseLerp(1.16f, 1.60f, tone));
            return new Color32(
                (byte)Mathf.Clamp(255f * lum * (0.95f + 0.09f * warm), 0f, 255f),
                (byte)Mathf.Clamp(255f * lum * (0.97f + 0.03f * warm), 0f, 255f),
                (byte)Mathf.Clamp(255f * lum * (1.06f - 0.10f * warm), 0f, 255f),
                (byte)(a * 255f));
        }

        /// <summary>归一化半径（0 中心 / 1 边缘）。</summary>
        private static float Radius01(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float maxR = Mathf.Max(1f, Mathf.Min(cx, cy));
            float dx = (x - cx) / maxR, dy = (y - cy) / maxR;
            return Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
        }

        /// <summary>表面斑驳：低频 value noise（约 6px 一团），用来打散大片同色。</summary>
        private static float SurfacePatch(int x, int y, float pScale)
        {
            return ValueNoise(x * 0.17f * pScale + 3.1f, y * 0.17f * pScale + 7.3f);
        }

        /// <summary>色阶带 0..3：底光叠低频噪声后再量化，边界呈手绘般的不规则形。</summary>
        private static byte CelBandOf(int x, int y, int w, int h)
        {
            float r = Radius01(x, y, w, h);
            float baseLum = Mathf.Lerp(1.30f, 0.66f, r) + (SurfacePatch(x, y, 1f) - 0.5f) * 0.16f;
            return (byte)Mathf.RoundToInt(Mathf.Clamp01((baseLum - 0.62f) / 0.22f) * 3f);
        }

        /// <summary>v0.57.0 动漫色阶：四阶分色 + 色块分界线 + 表面斑驳 + 白核 + 描边高光。
        /// 暗部偏紫、亮部偏金，避免整块单色；只改 RGB，alpha 与原图元一致。</summary>
        private static Color32 CelShadePixel(int x, int y, int w, int h, float a, float[] am, byte[] qm)
        {
            if (a <= 0.004f) return new Color32(255, 255, 255, 0);
            int i = y * w + x;
            float r = Radius01(x, y, w, h);
            int q = qm[i];
            float baseLum = Mathf.Lerp(1.30f, 0.66f, r);
            float tone = 0.66f + q * 0.235f;                 // 0.66 / 0.895 / 1.13 / 1.365
            tone = Mathf.Lerp(tone, baseLum, 0.30f);         // 30% 连续过渡，色带之间不硬切
            // 表面斑驳：让同一色带内部有明暗变化（解决"一块大的"）
            tone += (SurfacePatch(x, y, 1f) - 0.5f) * 0.14f;
            // 纯白核（加法混合下会真正发亮）
            if (r < 0.16f) tone = 1.66f;
            // 色块分界线：相邻像素跨带时压暗偏紫，模仿动画的色块描边
            bool bandEdge = false;
            if (x > 0 && am[i - 1] > 0.42f && qm[i - 1] != q) bandEdge = true;
            if (x < w - 1 && am[i + 1] > 0.42f && qm[i + 1] != q) bandEdge = true;
            if (y > 0 && am[i - w] > 0.42f && qm[i - w] != q) bandEdge = true;
            if (y < h - 1 && am[i + w] > 0.42f && qm[i + w] != q) bandEdge = true;
            if (bandEdge) tone *= 0.80f;
            // 1px 描边高光：自身不透明、邻域有透明像素
            float edgeA = 1f;
            if (x > 0) edgeA = Mathf.Min(edgeA, am[i - 1]);
            if (x < w - 1) edgeA = Mathf.Min(edgeA, am[i + 1]);
            if (y > 0) edgeA = Mathf.Min(edgeA, am[i - w]);
            if (y < h - 1) edgeA = Mathf.Min(edgeA, am[i + w]);
            bool rim = a > 0.42f && edgeA < 0.34f;
            if (rim) tone = 1.50f;
            // 细颗粒（只保留一点点，避免塑料感）
            float grain = (((x * 13 + y * 7) & 7) / 7f - 0.5f) * 0.03f;
            float lum = tone + grain;
            // 三色冷暖：暗部偏蓝紫、中间色、亮部偏金
            float warm = Mathf.Clamp01(Mathf.InverseLerp(0.66f, 1.66f, tone));
            float R = 255f * lum * Mathf.Lerp(0.88f, 1.06f, warm);
            float G = 255f * lum * Mathf.Lerp(0.95f, 1.02f, warm);
            float B = 255f * lum * Mathf.Lerp(1.16f, 0.90f, warm);
            return new Color32(
                (byte)Mathf.Clamp(R, 0f, 255f),
                (byte)Mathf.Clamp(G, 0f, 255f),
                (byte)Mathf.Clamp(B, 0f, 255f),
                (byte)(a * 255f));
        }

        /// <summary>序列帧专用：不做量化，保留流动细节；同样走三色冷暖 + 斑驳，避免单色块。</summary>
        private static Color32 SmoothDetailPixel(int x, int y, int w, int h, float a, float[] am)
        {
            if (a <= 0.004f) return new Color32(255, 255, 255, 0);
            int i = y * w + x;
            float r = Radius01(x, y, w, h);
            float tone = Mathf.Lerp(1.34f, 0.72f, r);
            tone += (SurfacePatch(x, y, 1.4f) - 0.5f) * 0.10f;
            float edgeA = 1f;
            if (x > 0) edgeA = Mathf.Min(edgeA, am[i - 1]);
            if (x < w - 1) edgeA = Mathf.Min(edgeA, am[i + 1]);
            if (y > 0) edgeA = Mathf.Min(edgeA, am[i - w]);
            if (y < h - 1) edgeA = Mathf.Min(edgeA, am[i + w]);
            bool rim = a > 0.42f && edgeA < 0.34f;
            if (rim) tone = 1.46f;
            float grain = (((x * 13 + y * 7) & 7) / 7f - 0.5f) * 0.02f;
            float lum = tone + grain;
            float warm = Mathf.Clamp01(Mathf.InverseLerp(0.72f, 1.46f, tone));
            float R = 255f * lum * Mathf.Lerp(0.90f, 1.05f, warm);
            float G = 255f * lum * Mathf.Lerp(0.96f, 1.01f, warm);
            float B = 255f * lum * Mathf.Lerp(1.14f, 0.92f, warm);
            return new Color32(
                (byte)Mathf.Clamp(R, 0f, 255f),
                (byte)Mathf.Clamp(G, 0f, 255f),
                (byte)Mathf.Clamp(B, 0f, 255f),
                (byte)(a * 255f));
        }

        /// <summary>提高分辨率时保持世界尺寸不变：PPU 按像素宽度等比放大。</summary>
        internal static float DesignPpu(int designWidth, int actualWidth)
            => 100f * actualWidth / Mathf.Max(1, designWidth);

        /// <summary>按像素 alpha 生成精灵（标准明暗版，PPU 默认 100）。</summary>
        private static Sprite Make(int w, int h, Func<int, int, float> alpha, float ppu = 100f)
            => BuildSprite(w, h, alpha, ppu);

        // ------------------------------------------------ v0.39.32 高级图元 v4 --
        // 原则：先保证"一眼能认出是什么"（火苗/六角冰晶/锯齿闪电/放射血溅/烟团），
        // 再只在**边缘**用 FBM 侵蚀，而不是让噪声主导形状。
        // 噪声源仍是自写 value noise（跨平台稳定，且与 preview_art.py 一致）。

        private static float Hash2(int xi, int yi)
        {
            float n = Mathf.Sin(xi * 127.1f + yi * 311.7f) * 43758.5453f;
            return n - Mathf.Floor(n);
        }

        /// <summary>双线性 value noise（0..1）。</summary>
        private static float ValueNoise(float x, float y)
        {
            int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y);
            float xf = x - xi, yf = y - yi;
            float u = xf * xf * (3f - 2f * xf);
            float v = yf * yf * (3f - 2f * yf);
            float a = Hash2(xi, yi), b = Hash2(xi + 1, yi);
            float c = Hash2(xi, yi + 1), d = Hash2(xi + 1, yi + 1);
            return (a * (1f - u) + b * u) * (1f - v) + (c * (1f - u) + d * u) * v;
        }

        /// <summary>FBM：多层噪声叠加（振幅减半、频率翻倍）。</summary>
        private static float Fbm(float x, float y, int octaves)
        {
            float value = 0f;
            float amp = 0.5f;
            float freq = 1f;
            for (int i = 0; i < octaves; i++)
            {
                value += ValueNoise(x * freq, y * freq) * amp;
                amp *= 0.5f;
                freq *= 2f;
            }
            return value;
        }

        /// <summary>域扭曲：噪声扰动坐标后再采样，只用于打散边缘。</summary>
        private static void Warp(ref float x, ref float y, float strength)
        {
            float dx = Fbm(x + 5.2f, y + 1.3f, 4) - 0.5f;
            float dy = Fbm(x + 8.3f, y + 2.8f, 4) - 0.5f;
            x += dx * strength;
            y += dy * strength;
        }

        /// <summary>火焰 v4：水滴形火苗（下宽上尖、轻微摆动）+ 边缘侵蚀 + 纵向明暗。</summary>
        private static Sprite MakeAdvancedFlame(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                float u = (y + 0.5f) / h;                     // 0=底 1=顶
                float nx = (x + 0.5f) / w;

                // 中轴随高度轻微摆动，火焰才不像柱子
                float cx = 0.5f + 0.035f * Mathf.Sin(u * 5.5f);
                // 半宽：两端收 0，最宽处在中下部
                float hw = 0.33f * Mathf.Pow(Mathf.Max(Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.72f)), 0f), 0.65f);
                if (hw <= 1e-4f) return 0f;

                float shape = Mathf.Clamp01(1f - Mathf.Abs(nx - cx) / hw);

                // 只在边缘侵蚀：噪声低的地方把边界啃掉
                float n = Fbm(nx * 7f, u * 7f, 4);
                shape = Mathf.Clamp01(shape - (1f - n) * 0.35f);

                // 火芯：中轴窄条，越往上越弱
                float core = Mathf.Clamp01(1f - Mathf.Abs(nx - cx) / (hw * 0.45f)) *
                             Mathf.Clamp01(1f - u / 0.6f);

                float a = Mathf.Max(shape, core * 0.9f) * (1.25f - 0.55f * u);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>冰晶 v4：实心六角星（尖棱 3θ 四次方）+ 分面 + 裂纹 + 边缘侵蚀。</summary>
        private static Sprite MakeAdvancedIceShard(int w, int h)
        {
            float[] crackAng = { 0.6f, 2.2f, 4.0f };

            return Make(w, h, (x, y) =>
            {
                float dx = ((x + 0.5f) - w * 0.5f) / (w * 0.5f);
                float dy = ((y + 0.5f) - h * 0.5f) / (h * 0.5f);
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = Mathf.Atan2(dy, dx);

                // 六根尖棱：四次方让峰变窄，内部填实（不是圆环）
                float edge = 0.26f + 0.62f * Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 3f)), 4f);
                float body = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((edge - r) / 0.05f));

                // 分面：亮暗相间，像结晶切面
                body *= 0.72f + 0.28f * Mathf.Cos(ang * 6f);

                // 边缘侵蚀
                float n = Fbm(dx * 9f, dy * 9f, 3);
                body = Mathf.Clamp01(body - (1f - n) * 0.18f);

                // 三条内部裂纹
                float crack = 0f;
                for (int i = 0; i < 3; i++)
                {
                    float d = Mathf.Abs(Mathf.Sin(ang - crackAng[i])) * r;
                    crack = Mathf.Max(crack, Mathf.Clamp01(1f - d / 0.025f) *
                                              Mathf.Clamp01(1f - Mathf.Abs(r - 0.38f) / 0.40f));
                }

                float a = body * (1.05f - 0.35f * Mathf.Clamp01(r)) + crack * 0.35f;
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>闪电 v4：FBM 锯齿主路 + 辉光 + 两条支路（路径只随 x 变化）。</summary>
        private static Sprite MakeAdvancedLightning(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                float nx = (x + 0.5f) / w;
                float ny = (y + 0.5f) / h;

                float main = 0.5f + (Fbm(nx * 6.5f, 0.37f, 4) - 0.5f) * 0.95f;
                float a = Mathf.Clamp01(1f - Mathf.Abs(ny - main) / 0.050f)
                        + Mathf.Clamp01(1f - Mathf.Abs(ny - main) / 0.15f) * 0.35f;

                if (nx > 0.28f)
                {
                    float t = (nx - 0.28f) / 0.72f;
                    float b1 = main * (1f - t) + 0.16f * t + (Fbm(nx * 10f, 1.7f, 3) - 0.5f) * 0.12f;
                    a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(ny - b1) / 0.028f));
                }
                if (nx > 0.55f)
                {
                    float t = (nx - 0.55f) / 0.45f;
                    float b2 = main * (1f - t) + 0.84f * t + (Fbm(nx * 12f, 3.1f, 3) - 0.5f) * 0.12f;
                    a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(ny - b2) / 0.024f));
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>血溅 v4：实心血团 + 8 条锥形血臂（噪声定长）+ 软阈值血滴。</summary>
        private static Sprite MakeAdvancedBloodSplash(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                float dx = ((x + 0.5f) - w * 0.5f) / (w * 0.5f);
                float dy = ((y + 0.5f) - h * 0.5f) / (h * 0.5f);
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = Mathf.Atan2(dy, dx);
                if (ang < 0f) ang += Mathf.PI * 2f;

                float n = Fbm(dx * 5f, dy * 5f, 4);

                float core = Mathf.Clamp01(1f - r / 0.26f);

                // 8 条血臂：槽内衰减 + 长度由噪声决定
                float slot = ang / (Mathf.PI * 2f) * 8f;
                float frac = Mathf.Abs(slot - Mathf.Floor(slot) - 0.5f) * 2f;
                float arm = 0.55f + 0.35f * n;
                float spoke = Mathf.Clamp01(1f - frac * frac * 7f) *
                              Mathf.Clamp01(1f - Mathf.Abs(r - arm * 0.55f) / (arm * 0.55f));

                // 血滴：软阈值 + 只在外圈
                float drops = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((n - 0.60f) * 5f)) *
                              Mathf.Clamp01((r - 0.35f) * 3f) *
                              Mathf.Clamp01(1.10f - r);

                float a = Mathf.Max(core, Mathf.Max(spoke * 0.85f, drops));
                a *= 1.10f - 0.42f * Mathf.Clamp01(r);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>暗雾 v4：实心烟团（软圆遮罩）+ FBM 密度，整体半透明。</summary>
        private static Sprite MakeAdvancedDarkMist(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                float dx = ((x + 0.5f) - w * 0.5f) / (w * 0.5f);
                float dy = ((y + 0.5f) - h * 0.5f) / (h * 0.5f);
                float r = Mathf.Sqrt(dx * dx + dy * dy);

                float wx = dx * 2.4f, wy = dy * 2.4f;
                Warp(ref wx, ref wy, 0.9f);
                float n = Fbm(wx * 4f, wy * 4f, 5);

                float mask = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((0.95f - r) / 0.35f));
                float density = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((n - 0.22f) * 2.6f));

                return Mathf.Clamp01(mask * density * 1.1f);
            });
        }

        // ------------------------------------------------ v0.39.33 命中专用图元 --

        /// <summary>战斗火焰：保形火苗（水滴形）+ 中轴亮线。纯线描会读成"三根棍"，所以实心+亮芯。</summary>
        private static float HitFlameAt(int x, int y, int w, int h)
        {
            float u = (y + 0.5f) / h;
            float nx = (x + 0.5f) / w;
            float px = x + 0.5f, py = y + 0.5f;

            float cx = 0.5f + 0.035f * Mathf.Sin(u * 5.5f);
            float hw = 0.33f * Mathf.Pow(Mathf.Max(Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.72f)), 0f), 0.65f);
            if (hw <= 1e-4f) return 0f;

            float shape = Mathf.Clamp01(1f - Mathf.Abs(nx - cx) / hw);
            float n = Fbm(nx * 7f, u * 7f, 4);
            shape = Mathf.Clamp01(shape - (1f - n) * 0.35f);

            float core = Mathf.Clamp01(1f - Mathf.Abs(nx - cx) / (hw * 0.45f)) *
                         Mathf.Clamp01(1f - u / 0.6f);

            // 中轴亮线：让火有"芯"
            float line = SegGlow(px, py, cx * w, 0.08f * h, cx * w, 0.90f * h, 1.8f);

            float a = Mathf.Max(shape, core * 0.9f) * (1.25f - 0.55f * u);
            return Mathf.Clamp01(Mathf.Max(a, line));
        }

        /// <summary>战斗冰晶：六主枝 + 两层侧枝（雪花线描）。</summary>
        private static float HitIceCrystalAt(int x, int y, int w, int h, int seed)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float cx = w * 0.5f, cy = h * 0.5f;
            float R = w * 0.42f;
            float a = 0f;

            for (int i = 0; i < 6; i++)
            {
                float ang = i * Mathf.PI / 3f + (seed % 2) * 0.05f;
                float ex = cx + Mathf.Cos(ang) * R;
                float ey = cy + Mathf.Sin(ang) * R;
                a = Mathf.Max(a, SegGlow(px, py, cx, cy, ex, ey, 2.8f));

                float sideAng = ang + Mathf.PI / 3f;

                // 第一层侧枝（主枝 50% 处，左右对称）
                float t1 = 0.5f;
                float qx = cx + Mathf.Cos(ang) * R * t1;
                float qy = cy + Mathf.Sin(ang) * R * t1;
                float s1 = R * 0.28f;
                a = Mathf.Max(a, SegGlow(px, py, qx, qy, qx + Mathf.Cos(sideAng) * s1, qy + Mathf.Sin(sideAng) * s1, 1.8f));
                a = Mathf.Max(a, SegGlow(px, py, qx, qy, qx - Mathf.Cos(sideAng) * s1, qy - Mathf.Sin(sideAng) * s1, 1.8f));

                // 第二层侧枝（75% 处，更短）
                float t2 = 0.75f;
                float rx = cx + Mathf.Cos(ang) * R * t2;
                float ry = cy + Mathf.Sin(ang) * R * t2;
                float s2 = R * 0.16f;
                a = Mathf.Max(a, SegGlow(px, py, rx, ry, rx + Mathf.Cos(sideAng) * s2, ry + Mathf.Sin(sideAng) * s2, 1.2f));
                a = Mathf.Max(a, SegGlow(px, py, rx, ry, rx - Mathf.Cos(sideAng) * s2, ry - Mathf.Sin(sideAng) * s2, 1.2f));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>战斗闪电：主通道锯齿 + 上下两条侧支。</summary>
        private static float HitBoltAt(int x, int y, int w, int h, int seed)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float cy = h * 0.5f;
            float a = 0f;

            float startX = w * 0.1f, endX = w * 0.9f;
            int segs = 6;
            float prevX = startX, prevY = cy;
            for (int i = 1; i <= segs; i++)
            {
                float t = i / (float)segs;
                float curX = Mathf.Lerp(startX, endX, t);
                float curY = cy + Mathf.Sin(i * 2.5f + seed) * h * 0.15f;
                a = Mathf.Max(a, SegGlow(px, py, prevX, prevY, curX, curY, 3.2f));
                prevX = curX; prevY = curY;
            }

            float b1x = w * 0.35f;
            float b1y = cy + Mathf.Sin(3 * 2.5f + seed) * h * 0.15f;
            a = Mathf.Max(a, SegGlow(px, py, b1x, b1y, w * 0.20f, h * 0.20f, 2.0f));

            float b2x = w * 0.55f;
            float b2y = cy + Mathf.Sin(4 * 2.5f + seed) * h * 0.15f;
            a = Mathf.Max(a, SegGlow(px, py, b2x, b2y, w * 0.75f, h * 0.80f, 1.8f));

            return Mathf.Clamp01(a);
        }

        /// <summary>战斗血溅：中心血团 + 8 条折线血臂 + 端点血滴。</summary>
        private static float HitBloodSplashAt(int x, int y, int w, int h, int seed)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float cx = w * 0.5f, cy = h * 0.5f;
            float R = w * 0.40f;

            // 中心血团
            float a = SegGlow(px, py, cx - 3f, cy, cx + 3f, cy, 4.0f);

            for (int i = 0; i < 8; i++)
            {
                float ang = i * Mathf.PI * 2f / 8f
                          + ((seed % 3) - 1) * 0.06f
                          + 0.15f * Mathf.Sin(i * 2.1f);
                float len = R * (0.62f + 0.16f * ((seed + i * 3) % 4) / 3f);

                // 两段折线：先直线再轻微拐弯，比纯放射更像喷溅
                float mx = cx + Mathf.Cos(ang) * len * 0.55f;
                float my = cy + Mathf.Sin(ang) * len * 0.55f;
                float ex = cx + Mathf.Cos(ang + 0.12f) * len;
                float ey = cy + Mathf.Sin(ang + 0.12f) * len;

                a = Mathf.Max(a, SegGlow(px, py, cx, cy, mx, my, 2.6f));
                a = Mathf.Max(a, SegGlow(px, py, mx, my, ex, ey, 1.8f));
                // 端点血滴
                a = Mathf.Max(a, SegGlow(px, py, ex, ey, ex + 0.5f, ey, 1.9f));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>战斗暗雾：半透明填充团（雾本来就是模糊的，不用线描）。</summary>
        private static float HitMistAt(int x, int y, int w, int h, int seed)
        {
            float nx = (x + 0.5f - w * 0.5f) / (w * 0.5f);
            float ny = (y + 0.5f - h * 0.5f) / (h * 0.5f);
            float r = Mathf.Sqrt(nx * nx + ny * ny);

            float circle = Mathf.Clamp01(1f - r);
            float noise = Fbm(x * 0.12f + seed, y * 0.12f, 4);
            return Mathf.Clamp01(circle * (0.35f + 1.4f * noise) * 0.85f);
        }

        // ------------------------------------------------ v0.39.34 其余 9 系命中图元 --

        /// <summary>水：三层同心波纹 + 中心水滴。</summary>
        private static float HitWaveAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;

            for (int ring = 0; ring < 3; ring++)
            {
                float r = w * (0.15f + ring * 0.12f);
                int segs = 16;
                for (int i = 0; i < segs; i++)
                {
                    float a1 = i * Mathf.PI * 2f / segs;
                    float a2 = (i + 1) * Mathf.PI * 2f / segs;
                    a = Mathf.Max(a, SegGlow(px, py,
                        cx + Mathf.Cos(a1) * r, cy + Mathf.Sin(a1) * r,
                        cx + Mathf.Cos(a2) * r, cy + Mathf.Sin(a2) * r, 1.8f));
                }
            }

            // 中心水滴：两段斜线收成小三角
            a = Mathf.Max(a, SegGlow(px, py, cx, cy - w * 0.08f, cx - w * 0.06f, cy + w * 0.04f, 1.5f));
            a = Mathf.Max(a, SegGlow(px, py, cx, cy - w * 0.08f, cx + w * 0.06f, cy + w * 0.04f, 1.5f));
            return Mathf.Clamp01(a);
        }

        /// <summary>风：三条斜风刃（长度递减）。</summary>
        private static float HitWindEdgeAt(int x, int y, int w, int h, int seed)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;
            a = Mathf.Max(a, SegGlow(px, py, w * 0.15f, h * 0.70f, w * 0.85f, h * 0.30f, 2.5f));
            a = Mathf.Max(a, SegGlow(px, py, w * 0.20f, h * 0.55f, w * 0.75f, h * 0.25f, 2.0f));
            a = Mathf.Max(a, SegGlow(px, py, w * 0.25f, h * 0.40f, w * 0.65f, h * 0.20f, 1.5f));
            return Mathf.Clamp01(a);
        }

        /// <summary>土：菱形碎岩 + 两块碎石。</summary>
        private static float HitRockAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float R = w * 0.3f;
            float a = 0f;

            a = Mathf.Max(a, SegGlow(px, py, cx, cy - R, cx + R, cy, 2.8f));
            a = Mathf.Max(a, SegGlow(px, py, cx + R, cy, cx, cy + R, 2.8f));
            a = Mathf.Max(a, SegGlow(px, py, cx, cy + R, cx - R, cy, 2.8f));
            a = Mathf.Max(a, SegGlow(px, py, cx - R, cy, cx, cy - R, 2.8f));

            // 碎石：十字小点
            float sx1 = cx + w * 0.35f, sy1 = cy - h * 0.30f;
            a = Mathf.Max(a, SegGlow(px, py, sx1 - 4f, sy1, sx1 + 4f, sy1, 1.5f));
            a = Mathf.Max(a, SegGlow(px, py, sx1, sy1 - 4f, sx1, sy1 + 4f, 1.5f));

            float sx2 = cx - w * 0.30f, sy2 = cy + h * 0.35f;
            a = Mathf.Max(a, SegGlow(px, py, sx2 - 3f, sy2, sx2 + 3f, sy2, 1.2f));
            a = Mathf.Max(a, SegGlow(px, py, sx2, sy2 - 3f, sx2, sy2 + 3f, 1.2f));

            return Mathf.Clamp01(a);
        }

        /// <summary>金：一道长斩刃 + 一道短副刃。</summary>
        private static float HitMetalEdgeAt(int x, int y, int w, int h, int seed)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;
            a = Mathf.Max(a, SegGlow(px, py, w * 0.15f, h * 0.80f, w * 0.85f, h * 0.20f, 3.0f));
            a = Mathf.Max(a, SegGlow(px, py, w * 0.70f, h * 0.70f, w * 0.90f, h * 0.40f, 2.0f));
            return Mathf.Clamp01(a);
        }

        /// <summary>木：两条反向缠绕的藤蔓（折线）。</summary>
        private static float HitVineAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;

            float prevX = cx, prevY = cy;
            for (int i = 1; i <= 5; i++)
            {
                float t = i / 5f;
                float curX = cx + Mathf.Cos(i * 1.2f + seed) * w * t * 0.4f;
                float curY = cy + Mathf.Sin(i * 1.2f + seed) * h * t * 0.4f;
                a = Mathf.Max(a, SegGlow(px, py, prevX, prevY, curX, curY, 2.0f));
                prevX = curX; prevY = curY;
            }

            prevX = cx; prevY = cy;
            for (int i = 1; i <= 4; i++)
            {
                float t = i / 4f;
                float curX = cx - Mathf.Cos(i * 1.5f + seed) * w * t * 0.3f;
                float curY = cy - Mathf.Sin(i * 1.5f + seed) * h * t * 0.3f;
                a = Mathf.Max(a, SegGlow(px, py, prevX, prevY, curX, curY, 1.5f));
                prevX = curX; prevY = curY;
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>光：八向放射光芒。</summary>
        private static float HitHolyRayAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float R = w * 0.4f;
            float a = 0f;
            for (int i = 0; i < 8; i++)
            {
                float ang = i * Mathf.PI / 4f;
                a = Mathf.Max(a, SegGlow(px, py, cx, cy,
                    cx + Mathf.Cos(ang) * R, cy + Mathf.Sin(ang) * R, 2.2f));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>空间：两圈向内收的螺旋。</summary>
        private static float HitVoidAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;

            for (int turn = 0; turn < 2; turn++)
            {
                int segs = 20;
                float prevX = cx, prevY = cy;
                for (int i = 1; i <= segs; i++)
                {
                    float t = i / (float)segs;
                    float ang = t * Mathf.PI * 2.5f + turn * Mathf.PI;
                    float r = w * 0.4f * t;
                    float curX = cx + Mathf.Cos(ang) * r;
                    float curY = cy + Mathf.Sin(ang) * r;
                    a = Mathf.Max(a, SegGlow(px, py, prevX, prevY, curX, curY, 1.8f));
                    prevX = curX; prevY = curY;
                }
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>灵：魂火（折线 S 形主体 + 两道侧缕 + 顶端鬼火点）。</summary>
        private static float HitSoulAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f;
            float by = h * 0.18f;                    // y=0 是底边，魂火从下方升起
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;

            // 主体：四段折线，越往上越细
            float[] bx = { cx, cx - w * 0.10f, cx + w * 0.09f, cx - w * 0.02f };
            float[] byy = { by, by + h * 0.26f, by + h * 0.50f, by + h * 0.76f };
            for (int i = 0; i < 3; i++)
            {
                a = Mathf.Max(a, SegGlow(px, py, bx[i], byy[i], bx[i + 1], byy[i + 1], 2.6f - i * 0.4f));
            }

            // 两道侧缕
            float[] lx = { cx - w * 0.13f, cx - w * 0.20f, cx - w * 0.12f };
            float[] ly = { by + h * 0.10f, by + h * 0.30f, by + h * 0.46f };
            for (int i = 0; i < 2; i++) a = Mathf.Max(a, SegGlow(px, py, lx[i], ly[i], lx[i + 1], ly[i + 1], 1.6f));

            float[] rx = { cx + w * 0.14f, cx + w * 0.21f, cx + w * 0.13f };
            float[] ry = { by + h * 0.14f, by + h * 0.34f, by + h * 0.50f };
            for (int i = 0; i < 2; i++) a = Mathf.Max(a, SegGlow(px, py, rx[i], ry[i], rx[i + 1], ry[i + 1], 1.6f));

            // 顶端鬼火点
            float tx = bx[3], ty = byy[3];
            a = Mathf.Max(a, SegGlow(px, py, tx - 2f, ty, tx + 2f, ty, 2.2f));

            return Mathf.Clamp01(a);
        }

        /// <summary>机械：齿轮（内圈 + 8 齿 + 轴心）。</summary>
        private static float HitGearAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float rOuter = w * 0.35f, rInner = w * 0.25f;
            float a = 0f;

            int segs = 24;
            for (int i = 0; i < segs; i++)
            {
                float a1 = i * Mathf.PI * 2f / segs;
                float a2 = (i + 1) * Mathf.PI * 2f / segs;
                a = Mathf.Max(a, SegGlow(px, py,
                    cx + Mathf.Cos(a1) * rInner, cy + Mathf.Sin(a1) * rInner,
                    cx + Mathf.Cos(a2) * rInner, cy + Mathf.Sin(a2) * rInner, 2.0f));
            }

            for (int i = 0; i < 8; i++)
            {
                float ang = i * Mathf.PI / 4f;
                a = Mathf.Max(a, SegGlow(px, py,
                    cx + Mathf.Cos(ang) * rInner, cy + Mathf.Sin(ang) * rInner,
                    cx + Mathf.Cos(ang) * rOuter, cy + Mathf.Sin(ang) * rOuter, 1.8f));
            }

            float rCore = w * 0.08f;
            for (int i = 0; i < 12; i++)
            {
                float a1 = i * Mathf.PI * 2f / 12f;
                float a2 = (i + 1) * Mathf.PI * 2f / 12f;
                a = Mathf.Max(a, SegGlow(px, py,
                    cx + Mathf.Cos(a1) * rCore, cy + Mathf.Sin(a1) * rCore,
                    cx + Mathf.Cos(a2) * rCore, cy + Mathf.Sin(a2) * rCore, 1.5f));
            }
            return Mathf.Clamp01(a);
        }

    }
}
