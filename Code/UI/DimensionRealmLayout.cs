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
        public UiBox Panel, Tabs, PanelContent, Stage, StageInner, Dock, DockPrimary, DockSecondary, EmptyCard, SideMap;
        public UiBox[] TabCells;

        /// <summary>星盘中心与半径（由 StageInner 推导，世界核心 / 轨道 / 节点共用）。</summary>
        public float RingCenterX, RingCenterY, OrbitRadius, CoreRadius;

        public bool ShowEmblem { get { return !Emblem.IsDefault; } }
        public bool ShowHeaderStats { get { return !Stats.IsDefault; } }
    }

    /// <summary>按空间数量分配同心轨道。绘制、鼠标与触摸都使用同一份节点坐标。</summary>
    public struct DimensionOrbitLayout
    {
        public readonly int RingCount;
        public readonly float IconSize;
        private readonly int _count;
        private readonly DimensionRealmLayout _layout;

        public DimensionOrbitLayout(DimensionRealmLayout layout, int count)
        {
            if (count < 1) throw new ArgumentOutOfRangeException(nameof(count));
            _layout = layout;
            _count = count;
            RingCount = count <= 8 ? 1 : (int)Math.Ceiling(Math.Sqrt(count / 6d));
            int maxPerRing = (count + RingCount - 1) / RingCount;
            double arcGap = 1.2d * Math.Sin(Math.PI / Math.Max(2, maxPerRing));
            double radialGap = RingCount == 1 ? 1d : 0.40d / (RingCount - 1);
            IconSize = Math.Min(64f * layout.Unit, layout.OrbitRadius *
                (float)Math.Min(0.39d, Math.Min(arcGap, radialGap) * 0.61d));
        }

        public float Radius(int ring)
        {
            return _layout.OrbitRadius * (RingCount == 1 ? 0.90f : 0.60f + 0.40f * ring / (RingCount - 1));
        }

        public UiBox Node(int index)
        {
            if (index < 0 || index >= _count) throw new ArgumentOutOfRangeException(nameof(index));
            int ring = index % RingCount;
            int slots = (_count - 1 - ring) / RingCount + 1;
            double angle = 2d * Math.PI * (index / RingCount + (ring % 2) * 0.5d) / slots - Math.PI * 0.5d;
            float x = _layout.RingCenterX + Radius(ring) * (float)Math.Cos(angle);
            float y = _layout.RingCenterY + Radius(ring) * (float)Math.Sin(angle);
            return new UiBox(x - IconSize / 2f, y - IconSize / 2f, IconSize, IconSize);
        }
    }

    /// <summary>
    /// 维度空间窗口响应式布局纯逻辑（无 UnityEngine 依赖）：
    ///   · 横屏按安全区分栏，给左侧面板留出可读的正文宽度，右侧保留完整星盘。
    ///   · 竖屏 / 竖置平板：顶部标题栏 + 星盘舞台（上方） + 全宽信息面板（下方）；
    ///   · 标题栏整条避让左上角演武/决斗按钮（hud），关闭按钮整合在标题栏右侧；
    ///   · 页签固定在左侧面板底部（左下操作区），主操作按钮固定在舞台右下 Dock（右下操作区）；
    ///   · 所有矩形夹在 Screen.safeArea 内；星盘保持在 StageInner 中并与右下 Dock 错开。
    /// </summary>
    public static class DimensionRealmLayoutCore
    {
        public const float BaseMargin = 18f;
        public const float BaseGap = 14f;
        public const float BaseHeaderH = 76f;
        public const float BaseTabH = 48f;
        public const float BaseDockH = 48f;
        public const float BasePanelWidthRatio = 0.30f;
        public const float BasePanelMaxW = 620f;
        public const float BasePanelMinW = 408f;
        public const float BaseCloseSize = 40f;
        public const float BaseEmblem = 38f;

        public static DimensionRealmLayout Compute(float pScreenW, float pScreenH, UiBox pSafeArea, UiBox pHud, int pPage = 0)
        {
            var L = new DimensionRealmLayout();
            var screen = new UiBox(0f, 0f, Math.Max(0f, pScreenW), Math.Max(0f, pScreenH));
            UiBox safe = NormalizeSafe(pSafeArea, screen);
            L.Safe = safe;
            if (pScreenW <= 1f || pScreenH <= 1f || safe.W <= 1f || safe.H <= 1f) return L;

            float unit = Clamp(Min(safe.W, safe.H) / 1080f, 0.72f, 1.15f);
            L.Unit = unit;
            L.Landscape = safe.W >= safe.H * 1.15f;
            float margin = BaseMargin * unit;
            float gap = BaseGap * unit;

            // ── 标题栏：整条从左上角演武/决斗按钮右侧开始，不再压在按钮下面。
            float headerX = safe.X + margin;
            float headerH = Clamp(BaseHeaderH * unit, 54f, 86f);
            bool avoidHud = !pHud.IsDefault && pHud.Overlaps(new UiBox(headerX, safe.Y + margin, safe.W, headerH));
            if (avoidHud)
                headerX = Math.Max(headerX, pHud.Right + gap);
            float headerRight = safe.Right - margin;
            float headerY = safe.Y + margin;
            if (headerRight - headerX < 180f * unit)
            {
                headerX = safe.X + margin;
                headerY = pHud.Bottom + gap;
            }
            float headerW = headerRight - headerX;
            L.HeaderHeight = headerH;
            L.Header = new UiBox(headerX, headerY, headerW, headerH);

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

            L.TitleFontPx = Clamp(27f * unit, 18f, 31f);
            bool showStats = titleW >= 680f * unit;
            float headingW = showStats ? Math.Min(440f * unit, titleW * 0.42f) : titleW;
            L.Title = new UiBox(titleX, L.HeaderContent.Y, headingW, L.HeaderContent.H);
            if (showStats)
                L.Stats = new UiBox(L.Title.Right + gap, L.Title.Y, titleW - headingW - gap, L.Title.H);
            L.TightHeader = !showEmblem && !showStats;

            // ── 主体区域。
            float top = L.Header.Bottom + gap;
            if (avoidHud) top = Math.Max(top, pHud.Bottom + gap);
            float bottom = safe.Bottom - margin;
            if (L.Landscape)
            {
                float availW = safe.W - margin * 2f;
                float panelW = Clamp(safe.W * BasePanelWidthRatio, BasePanelMinW * unit, BasePanelMaxW * unit);
                if (panelW > availW * 0.42f) panelW = availW * 0.42f;
                L.PanelWidth = panelW;
                L.Panel = new UiBox(safe.X + margin, top, panelW, Math.Max(120f, bottom - top));
                float stageX = L.Panel.Right + gap;
                L.Stage = new UiBox(stageX, top, Math.Max(120f, safe.Right - margin - stageX), Math.Max(120f, bottom - top));
            }
            else
            {
                float availH = bottom - top;
                float stageH = Math.Min(Clamp(availH * 0.38f, 264f * unit, 680f * unit), (availH - gap) * 0.50f);
                L.PanelWidth = safe.W - margin * 2f;
                L.Stage = new UiBox(safe.X + margin, top, safe.W - margin * 2f, stageH);
                float panelY = L.Stage.Bottom + gap;
                L.Panel = new UiBox(safe.X + margin, panelY, L.PanelWidth, Math.Max(120f, bottom - panelY));
            }

            // ── 面板底部页签（左下操作区）。
            float tabH = Clamp(BaseTabH * unit, 38f, 56f);
            L.TabHeight = tabH;
            float tabInset = 12f * unit;
            L.Tabs = new UiBox(L.Panel.X + tabInset, L.Panel.Bottom - tabInset - tabH, Math.Max(60f, L.Panel.W - tabInset * 2f), tabH);
            float tabGap = 8f * unit;
            float cellW = Math.Max(20f, (L.Tabs.W - tabGap * 2f) / 3f);
            L.TabCells = new UiBox[3];
            for (int i = 0; i < 3; i++)
                L.TabCells[i] = new UiBox(L.Tabs.X + i * (cellW + tabGap), L.Tabs.Y, cellW, tabH);
            float contentPad = tabInset;
            float contentTop = L.Panel.Y + contentPad;
            float contentBottom = L.Tabs.Y - 10f * unit;
            L.PanelContent = new UiBox(L.Panel.X + contentPad, contentTop, Math.Max(60f, L.Panel.W - contentPad * 2f), Math.Max(40f, contentBottom - contentTop));

            // ── 舞台右下操作 Dock + 星盘可用区。
            float dockH = tabH;
            float dockW = Math.Min(L.Stage.W - 2f * tabInset,
                Clamp(L.Stage.W * (pPage == 0 ? 0.32f : 0.44f), 320f * unit, (pPage == 0 ? 360f : 480f) * unit));
            L.Dock = new UiBox(L.Stage.Right - tabInset - dockW, L.Stage.Bottom - tabInset - dockH, dockW, dockH);
            if (pPage == 0)
            {
                L.DockPrimary = L.Dock;
                L.DockSecondary = default(UiBox);
            }
            else
            {
                float btnGap = 8f * unit;
                float innerW = L.Dock.W - btnGap;
                float secW = innerW * 0.42f;
                L.DockSecondary = new UiBox(L.Dock.X, L.Dock.Y, secW, dockH);
                L.DockPrimary = new UiBox(L.DockSecondary.Right + btnGap, L.Dock.Y, innerW - secW, dockH);
            }

            float stagePad = tabInset;
            UiBox inner = new UiBox(L.Stage.X + stagePad, L.Stage.Y + stagePad,
                L.Stage.W - stagePad * 2f, L.Dock.Y - L.Stage.Y - 3f * stagePad);
            L.StageInner = inner;
            L.RingCenterX = inner.X + inner.W * 0.5f;
            L.RingCenterY = inner.Y + inner.H * 0.5f;
            float orbit = Math.Min(inner.W, inner.H) * 0.37f;
            L.OrbitRadius = orbit;
            L.CoreRadius = orbit * 0.30f;

            // 侧图仅占用轨道外的空白。其余尺寸下放入可滚动的信息面板。
            float sideWidth = Math.Min(244f * unit, (inner.W - inner.H) * 0.5f - gap);
            if (L.Landscape && sideWidth >= Math.Max(158f, 192f * unit) && inner.H >= sideWidth + 120f * unit)
                L.SideMap = new UiBox(inner.Right - sideWidth, inner.Y, sideWidth, sideWidth + 120f * unit);

            float emptyW = Math.Min(inner.W, 480f * unit);
            float emptyH = Math.Min(inner.H, 148f * unit);
            L.EmptyCard = new UiBox(inner.X + (inner.W - emptyW) * 0.5f,
                inner.Y + (inner.H - emptyH) * 0.5f, emptyW, emptyH);
            return L;
        }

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
