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

        /// <summary>默认（空）矩形：宽高都 ≤ 0，作为「未提供」标记，避让计算时跳过。</summary>
        public bool IsDefault { get { return W <= 0f || H <= 0f; } }

        public bool Overlaps(UiBox pOther, float pEps = 0.01f)
        {
            if (IsDefault || pOther.IsDefault) return false;
            return X < pOther.Right - pEps && pOther.X < Right - pEps
                && Y < pOther.Bottom - pEps && pOther.Y < Bottom - pEps;
        }
    }

    public enum TechniqueBarDockMode { Right, Above, Docked }

    public struct TechniqueBarPlacement
    {
        public UiBox Bar;
        public UiBox Library;
        /// <summary>原版单位面板真实矩形；面板未打开（停靠模式 Docked）时为默认空矩形。</summary>
        public UiBox Panel;
        /// <summary>技能栏配套状态条占用的矩形（栏上方）；未预留时为默认空矩形。</summary>
        public UiBox Status;
        /// <summary>本次布局实际使用的 GUI 安全区矩形。</summary>
        public UiBox Safe;
        public TechniqueBarDockMode Mode;
        public float Scale;
    }

    /// <summary>
    /// 技能栏停靠纯布局（无 UnityEngine 依赖，可单测）：
    ///   ① 原版 UnitWindow 打开时：默认停靠其右侧、底边对齐；右侧不足改面板上方居中于面板；
    ///   ② 原版 UnitWindow 未打开（操控单位时原版本来就不会开着单位窗）时：不再假造 460×430 面板，
    ///      按原版「底部居中」习惯把栏 + 库按钮整组居中贴安全区底边（Docked）；
    ///   ③ 所有候选都按 Screen.safeArea 换算出的安全区约束，并避让左上角演武/决斗按钮与栏上方状态条；
    ///   ④ 放不下时逐步缩小槽位 scale（最低 0.35），保证栏 + 库按钮 + 状态条全部在安全区内、不压面板、不重叠。
    /// 原版单位面板矩形由运行时 UnitWindow 真实 RectTransform 提供（见 UnitWindowIntegration.TryGetActivePanelRect）。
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
        public const float MaxScale = 1.9f;
        /// <summary>期望缩放的下限（屏幕高度/1080 低于此值时仍按此值起算，再由停靠算法按实际可用空间收缩）。</summary>
        public const float MinPreferredScale = 0.6f;

        public static float BarWidth(float pScale)
        {
            return BarSlots * BarSlot * pScale + (BarSlots - 1) * BarGap * pScale + BarPad * 2f * pScale;
        }

        public static float BarHeight(float pScale)
        {
            return BarSlot * pScale + BarPad * 2f * pScale;
        }

        /// <summary>期望缩放：屏幕高度 / 1080，夹在 [MinPreferredScale, MaxScale]；1080p 以下不再硬 clamp 0.8。</summary>
        public static float PreferredScale(float pScreenH)
        {
            return Clamp(pScreenH / 1080f, MinPreferredScale, MaxScale);
        }

        /// <summary>整屏安全区（无刘海/圆角时）。</summary>
        public static UiBox FullScreen(float pScreenW, float pScreenH)
        {
            return new UiBox(0f, 0f, Math.Max(0f, pScreenW), Math.Max(0f, pScreenH));
        }

        /// <summary>
        /// Unity <c>Screen.safeArea</c>（左下原点、像素）→ GUI 坐标（左上原点、y 向下）。
        /// 把刘海/圆角/底部手势条从可用区域里剔掉；非法输入按整屏处理。
        /// </summary>
        public static UiBox ScreenSafeArea(float pScreenW, float pScreenH,
            float pSafeX, float pSafeY, float pSafeW, float pSafeH)
        {
            if (pScreenW <= 0f || pScreenH <= 0f) return new UiBox(0f, 0f, 0f, 0f);
            if (pSafeW <= 0f || pSafeH <= 0f) return FullScreen(pScreenW, pScreenH);
            float x0 = Clamp(pSafeX, 0f, pScreenW);
            float x1 = Clamp(pSafeX + pSafeW, 0f, pScreenW);
            float yBottom0 = Clamp(pSafeY, 0f, pScreenH);
            float yBottom1 = Clamp(pSafeY + pSafeH, 0f, pScreenH);
            float w = x1 - x0;
            float h = yBottom1 - yBottom0;
            if (w <= 0f || h <= 0f) return FullScreen(pScreenW, pScreenH);
            return new UiBox(x0, pScreenH - yBottom1, w, h);
        }

        /// <summary>
        /// 原版面板世界角点转换出的屏幕像素包围盒（minX/minY 左下原点、maxX/maxY 右上）→ GUI 坐标矩形。
        /// 纯函数便于单测覆盖「CanvasScaler 缩放后仍是屏幕像素」的换算链路。
        /// </summary>
        public static bool TryScreenRectToGui(float pScreenW, float pScreenH,
            float pMinX, float pMinY, float pMaxX, float pMaxY, out UiBox pGuiRect)
        {
            pGuiRect = default(UiBox);
            if (float.IsNaN(pMinX) || float.IsNaN(pMinY) || float.IsNaN(pMaxX) || float.IsNaN(pMaxY)) return false;
            if (float.IsInfinity(pMinX) || float.IsInfinity(pMinY) || float.IsInfinity(pMaxX) || float.IsInfinity(pMaxY)) return false;
            float w = pMaxX - pMinX;
            float h = pMaxY - pMinY;
            if (w < 4f || h < 4f) return false;
            pGuiRect = new UiBox(pMinX, pScreenH - pMaxY, w, h);
            return true;
        }

        /// <summary>
        /// 栏上方配套状态条需要的竖向预留（像素）：与 CultivationStatusView.Height + 上下留白同一口径；
        /// 按实际字体倍率计算，DPI 推导出的 UiFontScale 变大时预留同步变高，避免状态条顶出安全区/盖住左上角按钮。
        /// </summary>
        public static float StatusReserveHeight(float pScale, float pFontScale)
        {
            if (pFontScale <= 0f) return 0f;
            int baseFont = (int)Math.Round(10f * pScale);
            int fs = UiFontAutoScale.ScaleFont(baseFont, pFontScale);
            float rowH = (float)Math.Ceiling(fs * 1.35f) + 1f;
            float gapH = Math.Max(2f, 3f * pScale);
            float stripH = 4f * rowH + 3f * gapH;
            return stripH + 10f * pScale;
        }

        /// <summary>
        /// 左上角演武/决斗按钮组的保守占位矩形（安全区内，从左上角 10×scale 起画，两行 + 行距）。
        /// 布局避让与 TechniqueBar 绘制共用同一公式，保证按钮不会压住栏/库按钮。
        /// </summary>
        public static UiBox CornerHudReserve(UiBox pSafe, float pScale, float pFontScale)
        {
            if (pScale <= 0f || pFontScale <= 0f) return default(UiBox);
            int baseFont = (int)Math.Round(15f * pScale);
            int fs = UiFontAutoScale.ScaleFont(baseFont, pFontScale);
            float rowH = Math.Max(34f * pScale, UiFontAutoScale.LineHeight(baseFont, pFontScale));
            float w = Math.Max(76f * pScale, 4f * fs + 8f * pFontScale + 2f * pScale);
            float h = 2f * rowH + 6f * pScale;
            return new UiBox(pSafe.X + 10f * pScale, pSafe.Y + 10f * pScale, w, h);
        }

        /// <summary>原版面板打开时的停靠（整屏安全区版本，兼容既有调用/单测）。</summary>
        public static TechniqueBarPlacement PlaceBar(float pScreenW, float pScreenH, UiBox pPanel, float pPreferredScale)
        {
            return PlaceBar(pScreenW, pScreenH, pPanel, pPreferredScale, FullScreen(pScreenW, pScreenH), default(UiBox), 0f);
        }

        /// <summary>
        /// 原版面板打开时的核心停靠算法：屏幕宽高 / 真实面板矩形 / 期望缩放 / 安全区 / 左上角按钮占位 / 状态条字体倍率 → 停靠结果。
        /// 面板为默认空矩形时等价于 <see cref="PlaceDocked"/>。
        /// </summary>
        public static TechniqueBarPlacement PlaceBar(float pScreenW, float pScreenH, UiBox pPanel, float pPreferredScale,
            UiBox pSafeArea, UiBox pHud, float pStatusFontScale)
        {
            if (pPanel.IsDefault) return PlaceDocked(pScreenW, pScreenH, pPreferredScale, pSafeArea, pHud, pStatusFontScale);
            return PlaceInternal(pScreenW, pScreenH, true, pPanel, pPreferredScale, pSafeArea, pHud, pStatusFontScale);
        }

        /// <summary>原版单位面板未打开时的停靠（整屏安全区版本）。</summary>
        public static TechniqueBarPlacement PlaceDocked(float pScreenW, float pScreenH, float pPreferredScale)
        {
            return PlaceDocked(pScreenW, pScreenH, pPreferredScale, FullScreen(pScreenW, pScreenH), default(UiBox), 0f);
        }

        /// <summary>原版单位面板未打开时：栏 + 库按钮整组在安全区内水平居中、贴安全区底边（对应原版单位窗居中的停靠习惯）。</summary>
        public static TechniqueBarPlacement PlaceDocked(float pScreenW, float pScreenH, float pPreferredScale,
            UiBox pSafeArea, UiBox pHud, float pStatusFontScale)
        {
            return PlaceInternal(pScreenW, pScreenH, false, default(UiBox), pPreferredScale, pSafeArea, pHud, pStatusFontScale);
        }

        private static TechniqueBarPlacement PlaceInternal(float pScreenW, float pScreenH, bool pHasPanel, UiBox pPanel,
            float pPreferredScale, UiBox pSafeArea, UiBox pHud, float pStatusFontScale)
        {
            float s = Clamp(pPreferredScale, MinScale, MaxScale);
            UiBox screen = FullScreen(pScreenW, pScreenH);
            UiBox safe = NormalizeSafe(pSafeArea, screen);
            if (pScreenW <= 0f || pScreenH <= 0f)
            {
                return new TechniqueBarPlacement
                {
                    Scale = s, Panel = pHasPanel ? pPanel : default(UiBox), Safe = safe,
                    Mode = pHasPanel ? TechniqueBarDockMode.Above : TechniqueBarDockMode.Docked
                };
            }

            for (int iter = 0; iter < 40; iter++)
            {
                float statusReserve = StatusReserveHeight(s, pStatusFontScale);
                TechniqueBarPlacement p;
                bool ok = false;
                if (!pHasPanel)
                {
                    ok = TryDocked(screen, safe, pHud, s, statusReserve, out p);
                }
                else if (TryRight(screen, safe, pPanel, pHud, s, statusReserve, out p))
                {
                    ok = true;
                }
                else if (TryAbove(screen, safe, pPanel, pHud, s, statusReserve, out p))
                {
                    ok = true;
                }
                if (ok) return p;
                if (s <= MinScale + 0.0001f) break;
                s = Max(MinScale, s * 0.9f);
            }
            return LastResort(screen, safe, pHasPanel ? pPanel : default(UiBox), s, pStatusFontScale);
        }

        private static bool TryDocked(UiBox pScreen, UiBox pSafe, UiBox pHud, float pScale, float pStatusReserve, out TechniqueBarPlacement pOut)
        {
            pOut = default(TechniqueBarPlacement);
            LayoutMetrics m = Measure(pScale);
            float groupW = m.W + m.LibGap + m.LibW;
            float minX = pSafe.X + m.Margin;
            float maxX = pSafe.Right - m.Margin;
            float minY = pSafe.Y + m.Margin;
            float maxY = pSafe.Bottom - m.Margin;
            if (groupW > maxX - minX + 0.01f || m.H + pStatusReserve > maxY - minY + 0.01f) return false;

            float x = pSafe.X + (pSafe.W - groupW) * 0.5f;
            float y = maxY - m.H;
            var bar = new UiBox(x, y, m.W, m.H);
            var lib = new UiBox(x + m.W + m.LibGap, y + m.Pad, m.LibW, m.LibH);
            if (!Inside(bar, minX, minY, maxX, maxY) || !Inside(lib, minX, minY, maxX, maxY)) return false;
            if (bar.Overlaps(pHud) || lib.Overlaps(pHud)) return false;
            if (y - pStatusReserve < minY - 0.01f) return false;
            if (pStatusReserve > 0.01f && new UiBox(bar.X, bar.Y - pStatusReserve, bar.W, pStatusReserve).Overlaps(pHud)) return false;
            pOut = Build(TechniqueBarDockMode.Docked, default(UiBox), bar, lib, pSafe, pStatusReserve, pScale);
            return true;
        }

        private static bool TryRight(UiBox pScreen, UiBox pSafe, UiBox pPanel, UiBox pHud, float pScale, float pStatusReserve, out TechniqueBarPlacement pOut)
        {
            pOut = default(TechniqueBarPlacement);
            LayoutMetrics m = Measure(pScale);
            float minX = pSafe.X + m.Margin;
            float maxX = pSafe.Right - m.Margin;
            float minY = pSafe.Y + m.Margin;
            float maxY = pSafe.Bottom - m.Margin;

            // ① 右侧、底边对齐原版面板。
            float x = pPanel.Right + m.GapR;
            float y = pPanel.Bottom - m.H;
            if (y > maxY - m.H) y = maxY - m.H;
            if (y < minY) y = minY;
            float groupW = m.W + m.LibGap + m.LibW;
            if (x < minX - 0.01f || x + groupW > maxX + 0.01f) return false;
            if (y < minY - 0.01f || y + m.H > maxY + 0.01f) return false;
            if (y - pStatusReserve < minY - 0.01f) return false;
            var bar = new UiBox(x, y, m.W, m.H);
            var lib = new UiBox(x + m.W + m.LibGap, y + m.Pad, m.LibW, m.LibH);
            if (bar.Overlaps(pPanel) || lib.Overlaps(pPanel)) return false;
            if (bar.Overlaps(pHud) || lib.Overlaps(pHud)) return false;
            if (pStatusReserve > 0.01f && new UiBox(bar.X, bar.Y - pStatusReserve, bar.W, pStatusReserve).Overlaps(pHud)) return false;
            pOut = Build(TechniqueBarDockMode.Right, pPanel, bar, lib, pSafe, pStatusReserve, pScale);
            return true;
        }

        private static bool TryAbove(UiBox pScreen, UiBox pSafe, UiBox pPanel, UiBox pHud, float pScale, float pStatusReserve, out TechniqueBarPlacement pOut)
        {
            pOut = default(TechniqueBarPlacement);
            LayoutMetrics m = Measure(pScale);
            float minX = pSafe.X + m.Margin;
            float maxX = pSafe.Right - m.Margin;
            float minY = pSafe.Y + m.Margin;
            float maxY = pSafe.Bottom - m.Margin;
            float y = pPanel.Y - m.GapA - m.H;
            if (y < minY - 0.01f || y + m.H > pPanel.Y - m.GapA + 0.01f) return false;
            if (y - pStatusReserve < minY - 0.01f) return false;
            if (m.W > maxX - minX + 0.01f) return false;

            float centered = pPanel.X + (pPanel.W - m.W) * 0.5f;
            float afterHud = pHud.IsDefault ? maxX - m.W : pHud.Right + m.LibGap;
            float[] anchors = { centered, afterHud, minX, maxX - m.W, pPanel.X, pPanel.Right - m.W };
            for (int i = 0; i < anchors.Length; i++)
            {
                float x = Clamp(anchors[i], minX, maxX - m.W);
                var bar = new UiBox(x, y, m.W, m.H);
                if (!Inside(bar, minX, minY, maxX, maxY)) continue;
                if (bar.Overlaps(pPanel) || bar.Overlaps(pHud)) continue;
                UiBox status = pStatusReserve > 0.01f ? new UiBox(x, y - pStatusReserve, m.W, pStatusReserve) : default(UiBox);
                if (!status.IsDefault && status.Overlaps(pHud)) continue;

                float libRightX = x + m.W + m.LibGap;
                if (libRightX + m.LibW <= maxX + 0.01f)
                {
                    var lib = new UiBox(libRightX, y + m.Pad, m.LibW, m.LibH);
                    if (Inside(lib, minX, minY, maxX, maxY) && !lib.Overlaps(pPanel) && !lib.Overlaps(pHud))
                    {
                        pOut = Build(TechniqueBarDockMode.Above, pPanel, bar, lib, pSafe, pStatusReserve, pScale);
                        return true;
                    }
                }
                float libLeftX = x - m.LibGap - m.LibW;
                if (libLeftX >= minX - 0.01f)
                {
                    var lib = new UiBox(libLeftX, y + m.Pad, m.LibW, m.LibH);
                    if (Inside(lib, minX, minY, maxX, maxY) && !lib.Overlaps(pPanel) && !lib.Overlaps(pHud))
                    {
                        pOut = Build(TechniqueBarDockMode.Above, pPanel, bar, lib, pSafe, pStatusReserve, pScale);
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>极端退化场景（原版面板几乎盖满安全区）：仍保证栏 + 库按钮在安全区内且互不重叠，按底部居中落点。</summary>
        private static TechniqueBarPlacement LastResort(UiBox pScreen, UiBox pSafe, UiBox pPanel, float pScale, float pStatusFontScale)
        {
            LayoutMetrics m = Measure(pScale);
            float statusReserve = StatusReserveHeight(pScale, pStatusFontScale);
            float minX = pSafe.X + m.Margin;
            float maxX = pSafe.Right - m.Margin;
            float minY = pSafe.Y + m.Margin;
            float maxY = pSafe.Bottom - m.Margin;
            float groupW = m.W + m.LibGap + m.LibW;
            float x = Clamp(pSafe.X + (pSafe.W - groupW) * 0.5f, minX, Max(minX, maxX - groupW));
            float y = maxY - m.H;
            if (y < minY) y = minY;
            var bar = new UiBox(x, y, m.W, m.H);
            var lib = new UiBox(x + m.W + m.LibGap, y + m.Pad, m.LibW, m.LibH);
            if (lib.Right > maxX) lib.X = Math.Max(minX, maxX - m.LibW);
            return Build(pPanel.IsDefault ? TechniqueBarDockMode.Docked : TechniqueBarDockMode.Above, pPanel, bar, lib, pSafe, statusReserve, pScale);
        }

        private static TechniqueBarPlacement Build(TechniqueBarDockMode pMode, UiBox pPanel, UiBox pBar, UiBox pLib,
            UiBox pSafe, float pStatusReserve, float pScale)
        {
            UiBox status = pStatusReserve > 0.01f
                ? new UiBox(pBar.X, pBar.Y - pStatusReserve, pBar.W, pStatusReserve)
                : default(UiBox);
            return new TechniqueBarPlacement
            {
                Bar = pBar,
                Library = pLib,
                Panel = pPanel,
                Status = status,
                Safe = pSafe,
                Mode = pMode,
                Scale = pScale
            };
        }

        private struct LayoutMetrics
        {
            public float Margin, GapR, GapA, LibGap, LibW, Pad, W, H, LibH;
        }

        private static LayoutMetrics Measure(float pScale)
        {
            var m = new LayoutMetrics();
            m.Margin = SafeMargin * pScale;
            m.GapR = PanelGapRight * pScale;
            m.GapA = PanelGapAbove * pScale;
            m.LibGap = LibGap * pScale;
            m.LibW = LibWidth * pScale;
            m.Pad = BarPad * pScale;
            m.W = BarWidth(pScale);
            m.H = BarHeight(pScale);
            m.LibH = Max(1f, m.H - m.Pad * 2f);
            return m;
        }

        private static UiBox NormalizeSafe(UiBox pSafe, UiBox pScreen)
        {
            if (pSafe.IsDefault) return pScreen;
            float x0 = Clamp(pSafe.X, 0f, pScreen.W);
            float y0 = Clamp(pSafe.Y, 0f, pScreen.H);
            float x1 = Clamp(pSafe.Right, 0f, pScreen.W);
            float y1 = Clamp(pSafe.Bottom, 0f, pScreen.H);
            if (x1 - x0 <= 0f || y1 - y0 <= 0f) return pScreen;
            return new UiBox(x0, y0, x1 - x0, y1 - y0);
        }

        private static bool Inside(UiBox pBox, float pMinX, float pMinY, float pMaxX, float pMaxY)
        {
            return pBox.X >= pMinX - 0.01f && pBox.Y >= pMinY - 0.01f
                && pBox.Right <= pMaxX + 0.01f && pBox.Bottom <= pMaxY + 0.01f;
        }

        private static float Clamp(float pV, float pMin, float pMax)
        {
            if (pV < pMin) return pMin;
            if (pV > pMax) return pMax;
            return pV;
        }
        private static float Max(float pA, float pB) { return pA > pB ? pA : pB; }
    }
}
