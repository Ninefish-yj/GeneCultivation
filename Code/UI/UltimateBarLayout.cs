using System;

namespace Code.UI
{
    /// <summary>
    /// 终极技独立槽位布局纯算法（无 UnityEngine 依赖，可单测）。
    ///
    /// 2026-12-28 拍板 A1：终极技是独立槽位，排在技巧栏旁边，不挤 9 个技巧槽、不改技巧栏停靠算法。
    /// 布局只保证三件事：落在屏幕安全区内、不压技巧栏、不压技巧库按钮、不压原版单位面板；
    /// 桌面端与手机端走同一套矩形算式（手机端没有键盘，槽位本身就是可点按的屏幕按钮）。
    /// </summary>
    public static class UltimateBarLayout
    {
        /// <summary>终极槽位基准边长（世界/像素，按 scale 缩放）。</summary>
        public const float UltimateSlot = 60f;

        /// <summary>与技巧栏之间的间距（基准值，乘 scale）。</summary>
        public const float SideGap = 8f;

        /// <summary>屏幕安全边距（基准值，乘 scale）。</summary>
        public const float SafeMargin = 8f;

        /// <summary>槽位边长（按 scale 缩放）。</summary>
        public static float SlotSize(float pScale)
        {
            return UltimateSlot * pScale;
        }

        /// <summary>
        /// 计算终极槽位矩形。候选顺序：技巧栏左侧 → 技巧栏右侧（避开库按钮）→ 技巧栏上方居中 → 技巧栏下方居中；
        /// 全部放不下时退到屏幕底部居中。返回的矩形保证在屏幕内且不与栏 / 库 / 面板相交。
        /// </summary>
        /// <param name="pScreenW">屏幕宽。</param>
        /// <param name="pScreenH">屏幕高。</param>
        /// <param name="pPanel">原版单位面板矩形。</param>
        /// <param name="pBar">技巧栏矩形。</param>
        /// <param name="pLibrary">技巧库按钮矩形（没有可传默认值）。</param>
        /// <param name="pScale">缩放系数。</param>
        public static UiBox Compute(float pScreenW, float pScreenH, UiBox pPanel, UiBox pBar, UiBox pLibrary, float pScale)
        {
            return Compute(pScreenW, pScreenH, pPanel, pBar, pLibrary, pScale,
                TechniqueUiLayout.FullScreen(pScreenW, pScreenH), default(UiBox));
        }

        /// <summary>
        /// 带安全区与状态条避让的终极槽位布局：槽位必须落在 Screen.safeArea 内，且不压技巧栏 / 库按钮 /
        /// 原版面板 / 栏上方状态条（状态条与终极槽都挂在栏旁，Above 候选必须避开它，否则会叠字）。
        /// </summary>
        public static UiBox Compute(float pScreenW, float pScreenH, UiBox pPanel, UiBox pBar, UiBox pLibrary, float pScale,
            UiBox pSafeArea, UiBox pStatusBar)
        {
            return Compute(pScreenW, pScreenH, pPanel, pBar, pLibrary, pScale, pSafeArea, pStatusBar, default(UiBox));
        }

        public static UiBox Compute(float pScreenW, float pScreenH, UiBox pPanel, UiBox pBar, UiBox pLibrary, float pScale,
            UiBox pSafeArea, UiBox pStatusBar, UiBox pHud)
        {
            float margin = SafeMargin * pScale;
            float gap = SideGap * pScale;
            float size = SlotSize(pScale);
            UiBox screen = pSafeArea.IsDefault ? TechniqueUiLayout.FullScreen(pScreenW, pScreenH) : pSafeArea;

            UiBox[] candidates = BuildCandidates(pScreenW, pScreenH, pBar, pLibrary, pStatusBar, size, gap, margin);
            for (int i = 0; i < candidates.Length; i++)
            {
                UiBox c = candidates[i];
                if (!InScreen(c, screen, margin)) continue;
                if (c.Overlaps(pBar, 0.01f)) continue;
                if (!pLibrary.IsDefault && c.Overlaps(pLibrary, 0.01f)) continue;
                if (!pPanel.IsDefault && c.Overlaps(pPanel, 0.01f)) continue;
                if (!pStatusBar.IsDefault && c.Overlaps(pStatusBar, 0.01f)) continue;
                if (!pHud.IsDefault && c.Overlaps(pHud, 0.01f)) continue;
                return c;
            }

            // 兜底：安全区底部居中（不再避让面板，优先保证槽位可点按）。
            float minX = screen.X + margin;
            float maxX = screen.Right - margin;
            float x = Clamp((screen.X + (screen.W - size) * 0.5f), minX, Math.Max(minX, maxX - size));
            float y = screen.Bottom - margin - size;
            if (y < screen.Y + margin) y = screen.Y + margin;
            return new UiBox(x, y, size, size);
        }

        private static UiBox[] BuildCandidates(float pScreenW, float pScreenH, UiBox pBar, UiBox pLibrary, UiBox pStatusBar, float pSize, float pGap, float pMargin)
        {
            float cx = pBar.X + (pBar.W - pSize) * 0.5f;
            float cy = pBar.Y + (pBar.H - pSize) * 0.5f;

            // ① 技巧栏左侧（垂直居中于栏）。
            UiBox left = new UiBox(pBar.X - pGap - pSize, cy, pSize, pSize);
            // ② 技巧栏右侧（垂直居中于栏；是否压库按钮由 Compute 再过滤）。
            UiBox right = new UiBox(pBar.Right + pGap, cy, pSize, pSize);
            // ③ 库按钮右侧（库按钮在栏右时把终极槽顺延到它右侧）。
            UiBox rightOfLib = pLibrary.IsDefault ? default(UiBox) : new UiBox(pLibrary.Right + pGap, cy, pSize, pSize);
            // ④ 技巧栏上方居中。
            UiBox above = new UiBox(cx, pBar.Y - pGap - pSize, pSize, pSize);
            // ⑤ 状态条上方居中（栏上方被状态条占住时再往上让一格）。
            float aboveY = pStatusBar.IsDefault ? above.Y : pStatusBar.Y - pGap - pSize;
            UiBox aboveStatus = new UiBox(cx, aboveY, pSize, pSize);
            // ⑥ 技巧栏下方居中。
            UiBox below = new UiBox(cx, pBar.Bottom + pGap, pSize, pSize);
            return new[] { left, right, rightOfLib, above, aboveStatus, below };
        }

        private static bool InScreen(UiBox pBox, UiBox pScreen, float pMargin)
        {
            return pBox.X >= pScreen.X + pMargin - 0.01f && pBox.Y >= pScreen.Y + pMargin - 0.01f
                && pBox.Right <= pScreen.Right - pMargin + 0.01f
                && pBox.Bottom <= pScreen.Bottom - pMargin + 0.01f;
        }

        private static float Clamp(float pV, float pMin, float pMax)
        {
            if (pV < pMin) return pMin;
            if (pV > pMax) return pMax;
            return pV;
        }
    }
}
