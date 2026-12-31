using System;

namespace Code.UI
{
    /// <summary>维度空间窗口一帧的响应式布局结果（GUI 坐标：左上原点、y 向下；纯逻辑可单测）。</summary>
    public sealed class DimensionRealmLayout
    {
        public bool Landscape;
        public bool TightHeader;
        public float Unit;
        public float PanelWidth;
        public float TabHeight;
        public float HeaderHeight;
        public float TitleFontPx;

        public UiBox Safe, Header, HeaderContent, Emblem, Title, Stats, Close;
        public UiBox Panel, Tabs, PanelContent, Stage, StageInner, Dock, DockPrimary, DockSecondary, EmptyCard;
        public UiBox[] TabCells;

        /// <summary>星盘中心与半径（由 StageInner 推导，世界核心 / 轨道 / 节点共用）。</summary>
        public float RingCenterX, RingCenterY, OrbitRadius, CoreRadius;

        public bool ShowEmblem { get { return !Emblem.IsDefault; } }
        public bool ShowHeaderStats { get { return !Stats.IsDefault; } }
    }

    /// <summary>
    /// 维度空间窗口响应式布局纯逻辑（无 UnityEngine 依赖）：
    ///   · 20:9 手机横屏 / 16:9 PC / 4:3 平板横屏：左信息面板（约 27% 宽，上限 620） + 右侧星盘舞台；
    ///   · 竖屏 / 竖置平板：顶部标题栏 + 星盘舞台（上方） + 全宽信息面板（下方）；
    ///   · 标题栏整条避让左上角演武/决斗按钮（hud），关闭按钮整合在标题栏右侧；
    ///   · 页签固定在左侧面板底部（左下操作区），主操作按钮固定在舞台右下 Dock（右下操作区）；
    ///   · 所有矩形夹在 Screen.safeArea 内；星盘保持在 StageInner 中并与右下 Dock 错开。
    /// </summary>
    public static class DimensionRealmLayoutCore
    {
        public const float BaseMargin = 18f;
        public const float BaseGap = 14f;
        public const float BaseHeaderH = 104f;
        public const float BaseTabH = 72f;
        public const float BaseDockH = 60f;
        public const float BasePanelWidthRatio = 0.27f;
        public const float BasePanelMaxW = 620f;
        public const float BasePanelMinW = 260f;
        public const float BaseCloseSize = 46f;
        public const float BaseEmblem = 48f;

        public static DimensionRealmLayout Compute(float pScreenW, float pScreenH, UiBox pSafeArea, UiBox pHud, int pPage = 0)
        {
            var L = new DimensionRealmLayout();
            var screen = new UiBox(0f, 0f, Math.Max(0f, pScreenW), Math.Max(0f, pScreenH));
            UiBox safe = NormalizeSafe(pSafeArea, screen);
            L.Safe = safe;
            if (pScreenW <= 1f || pScreenH <= 1f || safe.W <= 1f || safe.H <= 1f) return L;

            float unit = Clamp(Min(pScreenW, pScreenH) / 1080f, 0.62f, 1.15f);
            L.Unit = unit;
            L.Landscape = pScreenW >= pScreenH * 1.15f;
            float margin = BaseMargin * unit;
            float gap = BaseGap * unit;

            // ── 标题栏：整条从左上角演武/决斗按钮右侧开始，不再压在按钮下面。
            float headerX = safe.X + margin;
            if (!pHud.IsDefault && pHud.Overlaps(new UiBox(headerX, safe.Y + margin, screen.W, BaseHeaderH * unit)))
                headerX = Math.Max(headerX, pHud.Right + gap);
            float headerRight = safe.Right - margin;
            float headerW = Math.Max(120f * unit, headerRight - headerX);
            float headerH = Clamp(BaseHeaderH * unit, 72f, 108f);
            L.HeaderHeight = headerH;
            L.Header = new UiBox(headerX, safe.Y + margin, headerW, headerH);

            float hPad = 16f * unit;
            float closeSize = Clamp(BaseCloseSize * unit, 36f, 50f);
            L.Close = new UiBox(L.Header.Right - hPad - closeSize, L.Header.Y + (headerH - closeSize) * 0.5f, closeSize, closeSize);

            float contentX = L.Header.X + hPad;
            float contentRight = L.Close.X - 12f * unit;
            float titleW = contentRight - contentX;
            float emblemSize = Clamp(BaseEmblem * unit, 34f, 52f);
            bool showEmblem = L.Header.W >= 400f * unit && titleW - emblemSize - 12f * unit >= 130f * unit;
            L.Emblem = showEmblem
                ? new UiBox(contentX, L.Header.Y + (headerH - emblemSize) * 0.5f, emblemSize, emblemSize)
                : default(UiBox);
            float titleX = showEmblem ? L.Emblem.Right + 12f * unit : contentX;
            titleW = Math.Max(20f, contentRight - titleX);
            L.HeaderContent = new UiBox(titleX, L.Header.Y + 8f * unit, titleW, headerH - 16f * unit);

            float titlePx = Clamp(42f * unit, 24f, 48f);
            // 标题宽度不足时逐级降字号，保证 7 个汉字（或英文长标题）不被关闭按钮裁切。
            float titleNeed = DefaultTitleChars * titlePx;
            if (titleNeed > titleW && titlePx > 20f)
                titlePx = Math.Max(20f, titleW / DefaultTitleChars);
            L.TitleFontPx = titlePx;
            float titleLineH = titlePx * 1.12f;
            float statsH = 22f * unit;
            float statsY = L.Header.Y + headerH - 10f * unit - statsH;
            bool showStats = headerH - 16f * unit >= titleLineH + statsH + 4f * unit && titleW >= 240f * unit;
            L.Title = new UiBox(titleX, L.Header.Y + (showStats ? 8f * unit : (headerH - titleLineH) * 0.5f), titleW, titleLineH);
            L.Stats = showStats ? new UiBox(titleX, statsY, titleW, statsH) : default(UiBox);
            L.TightHeader = !showEmblem && !showStats;

            // ── 主体区域。
            float top = L.Header.Bottom + gap;
            float bottom = safe.Bottom - margin;
            if (L.Landscape)
            {
                float availW = safe.W - margin * 2f;
                float panelW = Clamp(pScreenW * BasePanelWidthRatio, BasePanelMinW * unit, BasePanelMaxW * unit);
                if (panelW > availW * 0.42f) panelW = availW * 0.42f;
                L.PanelWidth = panelW;
                L.Panel = new UiBox(safe.X + margin, top, panelW, Math.Max(120f, bottom - top));
                float stageX = L.Panel.Right + 16f * unit;
                L.Stage = new UiBox(stageX, top, Math.Max(120f, safe.Right - margin - stageX), Math.Max(120f, bottom - top));
            }
            else
            {
                float availH = Math.Max(180f, bottom - top);
                float stageH = Clamp(availH * 0.34f, 220f * unit, 420f * unit);
                if (availH - stageH - gap < 160f * unit) stageH = Math.Max(120f * unit, availH * 0.28f);
                L.PanelWidth = safe.W - margin * 2f;
                L.Stage = new UiBox(safe.X + margin, top, safe.W - margin * 2f, stageH);
                float panelY = L.Stage.Bottom + gap;
                L.Panel = new UiBox(safe.X + margin, panelY, L.PanelWidth, Math.Max(120f, bottom - panelY));
            }

            // ── 面板底部页签（左下操作区）。
            float tabH = Clamp(BaseTabH * unit, 54f, 76f);
            L.TabHeight = tabH;
            float tabInset = 12f * unit;
            L.Tabs = new UiBox(L.Panel.X + tabInset, L.Panel.Bottom - tabInset - tabH, Math.Max(60f, L.Panel.W - tabInset * 2f), tabH);
            float tabGap = 8f * unit;
            float cellW = Math.Max(20f, (L.Tabs.W - tabGap * 2f) / 3f);
            L.TabCells = new UiBox[3];
            for (int i = 0; i < 3; i++)
                L.TabCells[i] = new UiBox(L.Tabs.X + i * (cellW + tabGap), L.Tabs.Y, cellW, tabH);
            float contentPad = 16f * unit;
            float contentTop = L.Panel.Y + contentPad;
            float contentBottom = L.Tabs.Y - 10f * unit;
            L.PanelContent = new UiBox(L.Panel.X + contentPad, contentTop, Math.Max(60f, L.Panel.W - contentPad * 2f), Math.Max(40f, contentBottom - contentTop));

            // ── 舞台右下操作 Dock + 星盘可用区。
            float dockH = Clamp(BaseDockH * unit, 46f, 64f);
            float dockW = Clamp(L.Stage.W * (pPage == 0 ? 0.32f : 0.42f), 250f * unit, 440f * unit);
            if (dockW > L.Stage.W - 24f * unit) dockW = Math.Max(120f * unit, L.Stage.W - 24f * unit);
            L.Dock = new UiBox(L.Stage.Right - 14f * unit - dockW, L.Stage.Bottom - 14f * unit - dockH, dockW, dockH);
            float dPad = 6f * unit;
            if (pPage == 0)
            {
                L.DockPrimary = new UiBox(L.Dock.X + dPad, L.Dock.Y + dPad, Math.Max(40f, L.Dock.W - dPad * 2f), Math.Max(30f, L.Dock.H - dPad * 2f));
                L.DockSecondary = default(UiBox);
            }
            else
            {
                float btnGap = 8f * unit;
                float innerW = Math.Max(60f, L.Dock.W - dPad * 2f - btnGap);
                float secW = innerW * 0.42f;
                L.DockSecondary = new UiBox(L.Dock.X + dPad, L.Dock.Y + dPad, secW, Math.Max(30f, L.Dock.H - dPad * 2f));
                L.DockPrimary = new UiBox(L.DockSecondary.Right + btnGap, L.Dock.Y + dPad, innerW - secW, Math.Max(30f, L.Dock.H - dPad * 2f));
            }

            float stagePad = 10f * unit;
            float reserveBottom = (L.Stage.Bottom - L.Dock.Y) + 4f * unit;
            UiBox inner = new UiBox(L.Stage.X + stagePad, L.Stage.Y + stagePad,
                Math.Max(40f, L.Stage.W - stagePad * 2f), Math.Max(80f, L.Stage.H - stagePad * 2f - reserveBottom));
            L.StageInner = inner;
            L.RingCenterX = inner.X + inner.W * 0.5f;
            L.RingCenterY = inner.Y + inner.H * 0.5f;
            float orbit = Math.Min(inner.W, inner.H) * 0.37f;
            L.OrbitRadius = Math.Max(40f, orbit);
            L.CoreRadius = Math.Max(18f, orbit * 0.42f);

            float emptyW = Clamp(inner.W * 0.52f, 260f * unit, 560f * unit);
            float emptyH = Clamp(150f * unit, 120f, 190f);
            if (emptyW > inner.W) emptyW = Math.Max(80f, inner.W - 8f * unit);
            if (emptyH > inner.H) emptyH = Math.Max(70f, inner.H - 8f * unit);
            L.EmptyCard = new UiBox(inner.X + (inner.W - emptyW) * 0.5f,
                inner.Y + (inner.H - emptyH) * 0.5f, emptyW, emptyH);
            return L;
        }

        private const int DefaultTitleChars = 7; // 「世界主维度空间」标题宽度估算；英文更宽时由运行时 AutoFit 字号兜底。

        private static UiBox NormalizeSafe(UiBox pSafe, UiBox pScreen)
        {
            if (pSafe.IsDefault) return pScreen;
            float x0 = Clamp(pSafe.X, 0f, pScreen.W);
            float y0 = Clamp(pSafe.Y, 0f, pScreen.H);
            float x1 = Clamp(pSafe.Right, 0f, pScreen.W);
            float y1 = Clamp(pSafe.Bottom, 0f, pScreen.H);
            if (x1 - x0 <= 1f || y1 - y0 <= 1f) return pScreen;
            return new UiBox(x0, y0, x1 - x0, y1 - y0);
        }

        private static float Clamp(float pV, float pMin, float pMax)
        {
            if (pV < pMin) return pMin;
            if (pV > pMax) return pMax;
            return pV;
        }
        private static float Min(float pA, float pB) { return pA < pB ? pA : pB; }
    }
}
