using System;

namespace Code.UI
{
    /// <summary>屏幕 GUI 坐标矩形（左上原点、y 向下）· 纯逻辑，无 UnityEngine 依赖。</summary>
    public struct UiBox
    {
        public float X, Y, W, H;
        public UiBox(float pX, float pY, float pW, float pH) { X = pX; Y = pY; W = pW; H = pH; }
        public float Right { get { return X + W; } }
        public float Bottom { get { return Y + H; } }

        public bool Overlaps(UiBox pOther, float pEps = 0.01f)
        {
            return X < pOther.Right - pEps && pOther.X < Right - pEps
                && Y < pOther.Bottom - pEps && pOther.Y < Bottom - pEps;
        }
    }

    public enum TechniqueBarDockMode { Right, Above }

    public struct TechniqueBarPlacement
    {
        public UiBox Bar;
        public UiBox Library;
        public UiBox Panel;
        public TechniqueBarDockMode Mode;
        public float Scale;
    }

    /// <summary>
    /// 技能栏停靠纯布局（无 UnityEngine 依赖，可单测）：
    ///   ① 默认停靠在原版单位信息面板右侧、底边对齐（间距 12×scale）；
    ///   ② 右侧剩余宽度不足（窄屏/手机竖屏）→ 自动改停靠在面板上方、水平居中于面板（间距 8×scale）；
    ///   ③ 仍放不下 → 逐步缩小槽位 scale（最低 0.35），保证栏 + 库按钮全部落在屏幕安全区内且不压原版面板；
    ///   ④ 库按钮随栏移动：优先栏右侧，上方模式下右侧放不下则换到栏左侧。
    /// 原版面板矩形优先由运行时 UnitWindow 真实矩形提供（见 UnitWindowIntegration.TryGetActivePanelRect）；
    /// 拿不到时用 <see cref="FallbackPanel"/>：原版 UnitWindow 居中，约 460×430@1080p、贴底 6px（依据实机截图与原版布局估算）。
    /// </summary>
    public static class TechniqueUiLayout
    {
        public const int BarSlots = 9;
        public const float BarSlot = 52f;
        public const float BarGap = 6f;
        public const float BarPad = 8f;

        public const float PanelGapRight = 12f;
        public const float PanelGapAbove = 8f;
        public const float SafeMargin = 8f;
        public const float LibGap = 8f;
        public const float LibWidth = 44f;
        public const float MinScale = 0.35f;
        public const float MaxScale = 2.0f;

        public const float FallbackPanelWidth = 460f;
        public const float FallbackPanelHeight = 430f;
        public const float FallbackPanelBottom = 6f;

        public static float BarWidth(float pScale)
        {
            return BarSlots * BarSlot * pScale + (BarSlots - 1) * BarGap * pScale + BarPad * 2f * pScale;
        }

        public static float BarHeight(float pScale)
        {
            return BarSlot * pScale + BarPad * 2f * pScale;
        }

        /// <summary>原版单位面板估算矩形（居中、贴底；按 scale 缩放）。仅在拿不到 UnitWindow 真实矩形时兜底。</summary>
        public static UiBox FallbackPanel(float pScreenW, float pScreenH, float pScale)
        {
            float w = FallbackPanelWidth * pScale;
            float h = FallbackPanelHeight * pScale;
            if (w > pScreenW) w = pScreenW;
            if (h > pScreenH) h = pScreenH;
            float x = (pScreenW - w) * 0.5f;
            float y = pScreenH - h - FallbackPanelBottom * pScale;
            if (x < 0f) x = 0f;
            if (y < 0f) y = 0f;
            return new UiBox(x, y, w, h);
        }

        /// <summary>核心停靠算法：屏幕宽高 / 面板矩形 / 期望缩放 → 栏矩形 + 库按钮矩形 + 模式（必要时自动缩 scale）。</summary>
        public static TechniqueBarPlacement PlaceBar(float pScreenW, float pScreenH, UiBox pPanel, float pPreferredScale)
        {
            float s = Clamp(pPreferredScale, MinScale, MaxScale);
            if (pScreenW <= 0f || pScreenH <= 0f) return new TechniqueBarPlacement { Scale = s, Panel = pPanel, Mode = TechniqueBarDockMode.Above };
            for (int iter = 0; iter < 32; iter++)
            {
                TechniqueBarPlacement p;
                if (TryPlace(pScreenW, pScreenH, pPanel, s, out p)) return p;
                if (s <= MinScale + 0.0001f) break;
                s = Max(MinScale, s * 0.9f);
            }
            return LastResort(pScreenW, pScreenH, pPanel, MinScale);
        }

        private static bool TryPlace(float pScreenW, float pScreenH, UiBox pPanel, float pScale, out TechniqueBarPlacement pOut)
        {
            pOut = default(TechniqueBarPlacement);
            float margin = SafeMargin * pScale;
            float gapR = PanelGapRight * pScale;
            float gapA = PanelGapAbove * pScale;
            float libGap = LibGap * pScale;
            float libW = LibWidth * pScale;
            float pad = BarPad * pScale;
            float w = BarWidth(pScale);
            float h = BarHeight(pScale);
            float libH = Max(1f, h - pad * 2f);

            // ① 右侧、底边对齐。
            float rx = pPanel.X + pPanel.W + gapR;
            float ry = pPanel.Y + pPanel.H - h;
            float maxY = pScreenH - margin - h;
            if (ry > maxY) ry = maxY;
            if (ry < margin) ry = margin;
            if (rx >= margin && rx + w <= pScreenW - margin
                && rx + w + libGap + libW <= pScreenW - margin
                && ry >= margin && ry + h <= pScreenH - margin)
            {
                pOut = new TechniqueBarPlacement
                {
                    Bar = new UiBox(rx, ry, w, h),
                    Library = new UiBox(rx + w + libGap, ry + pad, libW, libH),
                    Panel = pPanel,
                    Mode = TechniqueBarDockMode.Right,
                    Scale = pScale
                };
                return true;
            }

            // ② 面板上方、水平居中于面板。
            float ax = pPanel.X + (pPanel.W - w) * 0.5f;
            float ay = pPanel.Y - gapA - h;
            if (ax < margin) ax = margin;
            float maxX = pScreenW - margin - w;
            if (ax > maxX) ax = maxX;
            bool libRight = ax + w + libGap + libW <= pScreenW - margin;
            float lx = libRight ? ax + w + libGap : ax - libGap - libW;
            bool libFits = libRight ? lx + libW <= pScreenW - margin : lx >= margin;
            if (ax >= margin && ax + w <= pScreenW - margin && ay >= margin && ay + h <= pPanel.Y - gapA + 0.01f && libFits)
            {
                pOut = new TechniqueBarPlacement
                {
                    Bar = new UiBox(ax, ay, w, h),
                    Library = new UiBox(lx, ay + pad, libW, libH),
                    Panel = pPanel,
                    Mode = TechniqueBarDockMode.Above,
                    Scale = pScale
                };
                return true;
            }
            return false;
        }

        private static TechniqueBarPlacement LastResort(float pScreenW, float pScreenH, UiBox pPanel, float pScale)
        {
            float margin = SafeMargin * pScale;
            float w = BarWidth(pScale);
            float h = BarHeight(pScale);
            float pad = BarPad * pScale;
            float libW = LibWidth * pScale;
            float libGap = LibGap * pScale;
            float x = Clamp((pScreenW - w) * 0.5f, margin, Max(margin, pScreenW - margin - w));
            float y = pPanel.Y - PanelGapAbove * pScale - h;
            if (y < margin) y = margin;
            float maxY = pScreenH - margin - h;
            if (y > maxY) y = maxY;
            bool libRight = x + w + libGap + libW <= pScreenW - margin;
            float lx = libRight ? x + w + libGap : x - libGap - libW;
            if (lx < margin) lx = margin;
            if (lx + libW > pScreenW - margin) lx = pScreenW - margin - libW;
            return new TechniqueBarPlacement
            {
                Bar = new UiBox(x, y, w, h),
                Library = new UiBox(lx, y + pad, libW, Max(1f, h - pad * 2f)),
                Panel = pPanel,
                Mode = TechniqueBarDockMode.Above,
                Scale = pScale
            };
        }

        private static float Clamp(float pV, float pMin, float pMax)
        {
            if (pV < pMin) return pMin;
            if (pV > pMax) return pMax;
            return pV;
        }
        private static float Max(float pA, float pB) { return pA > pB ? pA : pB; }
        private static float Min(float pA, float pB) { return pA < pB ? pA : pB; }
    }
}
