// ============================================================
// 战斗表现层·图元着色（v0.57.1）
// 小图元细明暗、线描提亮、四阶动漫色阶、序列帧平滑多色。
// 仅负责 RGB 着色；alpha 形状由 CombatFxArt.Generators.cs 提供。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        /// <summary>小图元专用（&lt;32px）：原版细明暗，不做色阶量化。</summary>
        private static Color32 SmallShadePixel(int x, int y, int w, int h, float a)
        {
            if (a <= 0.004f) return new Color32(255, 255, 255, 0);
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float maxR = Mathf.Max(1f, Mathf.Min(cx, cy));
            float dx = (x - cx) / maxR, dy = (y - cy) / maxR;
            float r = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
            // v0.59.44：中间调基线小幅下探（核心 1.32→1.26、外缘 0.94→0.90），灰度乘色后颜色更沉、不发飘。
            float core = Mathf.Lerp(1.26f, 0.90f, r);
            float rim = Mathf.Clamp01(1f - Mathf.Abs(a - 0.55f) / 0.2f) * 0.5f;
            float edge = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1f, r)) * 0.14f;
            float grain = (((x * 13 + y * 7) & 7) / 7f - 0.5f) * 0.05f;
            float lum = Mathf.Clamp(core + rim + edge + grain, 0.70f, 1.5f);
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
            // v0.59.44：线描整体下探一档（1.42/1.16→1.36/1.10，白核 1.60→1.54），高光不再顶白。
            float tone = Mathf.Lerp(1.36f, 1.10f, r);
            if (r < 0.12f) tone = 1.54f;
            float grain = (((x * 13 + y * 7) & 7) / 7f - 0.5f) * 0.03f;
            float lum = tone + grain;
            float warm = Mathf.Clamp01(Mathf.InverseLerp(1.10f, 1.54f, tone));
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
            // v0.58.0：叠第二层高频扰动，色带边界出现细碎起伏，不再是整块平滑过渡
            float baseLum = Mathf.Lerp(1.30f, 0.66f, r)
                + (SurfacePatch(x, y, 1f) - 0.5f) * 0.16f
                + (ValueNoise(x * 0.66f + 13.7f, y * 0.66f + 2.9f) - 0.5f) * 0.05f;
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
            // v0.59.44：色阶基准下探 0.04（1.30/0.66→1.24/0.62，tone 基准 0.66→0.62），白核 1.66 与暗轮廓 0.40 不动。
            float baseLum = Mathf.Lerp(1.24f, 0.62f, r);
            float tone = 0.62f + q * 0.235f;                 // 0.62 / 0.855 / 1.09 / 1.325
            tone = Mathf.Lerp(tone, baseLum, 0.30f);         // 30% 连续过渡，色带之间不硬切
            // 表面斑驳：让同一色带内部有明暗变化（解决"一块大的"）
            tone += (SurfacePatch(x, y, 1f) - 0.5f) * 0.14f;
            // v0.58.0：叠一层细纹理（约 2px 尺度），放大后仍能看到笔触级变化
            tone += (ValueNoise(x * 0.62f + 21.3f, y * 0.62f + 9.1f) - 0.5f) * 0.06f;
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
            // v0.58.1：主图元改实色混合后，最外 1px 压暗成轮廓线，亮背景上也能看清边界
            if (rim) tone = 0.40f;
            // 内缘再提亮一档，形成"暗轮廓 + 内高光"的动漫双线
            else if (a > 0.42f && edgeA < 0.62f) tone *= 1.12f;
            // 细颗粒（只保留一点点，避免塑料感）
            float grain = (((x * 13 + y * 7) & 7) / 7f - 0.5f) * 0.03f;
            float lum = tone + grain;
            // 三色冷暖：暗部偏蓝紫、中间色、亮部偏金
            float warm = Mathf.Clamp01(Mathf.InverseLerp(0.62f, 1.66f, tone));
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
            // v0.59.44：序列帧中间调下探一档（1.34/0.72→1.28/0.68），流动图元不发飘。
            float tone = Mathf.Lerp(1.28f, 0.68f, r);
            tone += (SurfacePatch(x, y, 1.4f) - 0.5f) * 0.10f;
            // v0.58.0：序列帧同样加细纹理，流动时不至于糊成一片
            tone += (ValueNoise(x * 0.55f + 17.1f, y * 0.55f + 6.4f) - 0.5f) * 0.05f;
            float edgeA = 1f;
            if (x > 0) edgeA = Mathf.Min(edgeA, am[i - 1]);
            if (x < w - 1) edgeA = Mathf.Min(edgeA, am[i + 1]);
            if (y > 0) edgeA = Mathf.Min(edgeA, am[i - w]);
            if (y < h - 1) edgeA = Mathf.Min(edgeA, am[i + w]);
            bool rim = a > 0.42f && edgeA < 0.34f;
            // v0.58.1：序列帧同样走暗轮廓 + 内高光，流动时边界不糊
            if (rim) tone = 0.42f;
            else if (a > 0.42f && edgeA < 0.62f) tone *= 1.10f;
            float grain = (((x * 13 + y * 7) & 7) / 7f - 0.5f) * 0.02f;
            float lum = tone + grain;
            float warm = Mathf.Clamp01(Mathf.InverseLerp(0.68f, 1.40f, tone));
            float R = 255f * lum * Mathf.Lerp(0.90f, 1.05f, warm);
            float G = 255f * lum * Mathf.Lerp(0.96f, 1.01f, warm);
            float B = 255f * lum * Mathf.Lerp(1.14f, 0.92f, warm);
            return new Color32(
                (byte)Mathf.Clamp(R, 0f, 255f),
                (byte)Mathf.Clamp(G, 0f, 255f),
                (byte)Mathf.Clamp(B, 0f, 255f),
                (byte)(a * 255f));
        }
    }
}
