using System;

namespace Code.UI
{
    /// <summary>登神录阶位图鉴页面布局模式：三栏（默认）/ 两栏降级（高倍率 + 窄屏）。</summary>
    public enum RealmCodexLayoutMode
    {
        /// <summary>三栏：左页签导航栏 / 中栏阶位卡栈 / 右栏进阶路径。</summary>
        ThreeColumn,

        /// <summary>两栏降级：左页签导航栏；右栏阶位卡纵向堆叠 + 进阶路径单列滚动。</summary>
        DegradedTwoColumn
    }

    /// <summary>
    /// 登神录阶位图鉴纯布局裁定结果（坐标矩形均为内容区局部坐标，左上原点、y 向下）。
    /// 矩形口径与运行时 <see cref="AbilityCodexPanel"/> 传入的内容区一致。
    /// </summary>
    public struct RealmCodexLayoutPlan
    {
        /// <summary>裁定出的布局模式。</summary>
        public RealmCodexLayoutMode Mode;

        /// <summary>页签导航栏（三栏/降级均为最左一栏）。</summary>
        public UiBox Nav;

        /// <summary>卡片栈容器：三栏为中栏；降级为右栏上部纵向堆叠区。</summary>
        public UiBox Cards;

        /// <summary>进阶路径（详情）栏：三栏为右栏；降级为右栏底部单列滚动区。</summary>
        public UiBox Detail;

        /// <summary>进度卡（解锁进度 / 百分比）。</summary>
        public UiBox CardTop;

        /// <summary>当前阶位卡（选中阶位详情）。</summary>
        public UiBox CardBottom;

        /// <summary>详情栏单列滚动内容总高（降级模式 > 可视高即需滚动；三栏等于可视高，行在绘制处裁剪）。</summary>
        public float DetailContentH;

        /// <summary>详情栏是否超出可视区、需要滚动（降级模式下由内容高与可视高比较得出）。</summary>
        public bool DetailScrollNeeded;
    }

    /// <summary>
    /// 登神录阶位图鉴布局纯逻辑裁定器（无 UnityEngine 依赖，可单测）。
    ///
    /// <para>判定口径（集中常量、单调可测）：</para>
    /// <list type="bullet">
    /// <li>字体倍率 ≤ <see cref="DegradeScaleThreshold"/>：无论宽窄一律走三栏（倍率 ≤2.2 可靠最小窗口放大撑住）；</li>
    /// <li>字体倍率 &gt; <see cref="DegradeScaleThreshold"/>：无论宽窄一律降级为「两栏 + 卡片纵向堆叠 + 详情单列滚动」
    /// （宽屏桌面高倍率同样降级，避免三栏在超大字号下挤压截断）；</li>
    /// <li>移动端横屏（<c>mobile ∧ 宽 &gt; 高</c>）：倍率未超阈值也降级；手机竖屏、桌面横屏不触发本条。</li>
    /// </list>
    ///
    /// <para>移动端 / 横竖屏由面板运行时用 <see cref="Application.isMobilePlatform"/>、触摸与 Screen 宽高判定后传入；
    /// 裁定器只吃显式布尔值，保持无 UnityEngine 依赖。</para>
    /// </summary>
    public static class RealmCodexLayout
    {
        /// <summary>降级触发的字体倍率阈值（含本数仍三栏，严格大于才参与降级判定）。</summary>
        public const float DegradeScaleThreshold = 2.2f;

        // ---- 三栏宽度占比（与原绝对布局一致）----
        private const float NavRatioMin = 0.16f;
        private const float NavRatioMax = 0.26f;
        private const float MidRatioMin = 0.30f;
        private const float MidRatioMax = 0.40f;

        // ---- 三栏中栏卡片上下分栏比例 / 高度上限（设计像素，缩放由调用方换算后传入）----
        private const float ThreeColumnTopRatio = 0.46f;
        private const float CardBottomMinH = 60f;

        // ---- 降级两栏：导航栏占比 / 卡片栈分栏比例 ----
        private const float DegNavRatioMin = 0.20f;
        private const float DegNavRatioMax = 0.30f;
        private const float DegCardTopRatio = 0.30f;
        private const float DegCardBottomRatio = 0.30f;
        private const float DegCardMinH = 60f;

        /// <summary>阶位路径节点总数（13 阶）。</summary>
        public const int RealmTierCount = 13;

        /// <summary>
        /// 三栏布局各栏达到视觉下限所需的参考内容宽度（导航最小宽 + 间距 + 卡片最小宽 + 间距 + 详情最小宽 + 两组左右留白）。
        /// 现行降级裁定以倍率阈值 / 移动端横屏为准，本值仅作宽度口径参考与单测核对，不再参与降级判定。
        /// </summary>
        public static float RequiredThreeColumnWidth(float padX, float gap,
            float navMinW, float midMinW, float rightMinW)
        {
            return padX * 2f + navMinW + gap + midMinW + gap + rightMinW;
        }

        /// <summary>
        /// 核心裁定：内容区宽高 / 有效字体倍率 / 各栏视觉下限与间距 → 布局模式 + 各区域矩形 + 详情滚动高度。
        /// </summary>
        /// <param name="areaW">内容区宽（局部像素）。</param>
        /// <param name="areaH">内容区高（局部像素）。</param>
        /// <param name="scaleFactor">当前有效字体倍率（UIScale.Factor，1.0 起）。</param>
        /// <param name="padX">左右留白（已按倍率缩放）。</param>
        /// <param name="padY">上下留白（已按倍率缩放）。</param>
        /// <param name="gap">栏间距（已按倍率缩放）。</param>
        /// <param name="cardGap">卡片栈内上下间距（已按倍率缩放）。</param>
        /// <param name="navMinW">导航栏视觉最小宽（已按倍率 / 行高换算）。</param>
        /// <param name="midMinW">卡片栏视觉最小宽（已按倍率 / 行高换算）。</param>
        /// <param name="rightMinW">详情栏视觉最小宽（已换算）。</param>
        /// <param name="topHeightCap">进度卡高度上限（已按倍率缩放；三栏沿用 206 设计像素口径）。</param>
        /// <param name="bottomHeightCap">阶位卡高度上限（已按倍率缩放）。</param>
        /// <param name="detailHeadH">详情栏表头高（已按倍率缩放）。</param>
        /// <param name="detailRowH">详情栏单节点行高（已按倍率缩放）。</param>
        /// <param name="pMobile">运行时判定为移动端（面板传入）。</param>
        /// <param name="pLandscape">运行时判定为横屏（宽 &gt; 高，面板传入）。</param>
        public static RealmCodexLayoutPlan Compute(float areaW, float areaH, float scaleFactor,
            float padX, float padY, float gap, float cardGap,
            float navMinW, float midMinW, float rightMinW,
            float topHeightCap, float bottomHeightCap,
            float detailHeadH, float detailRowH,
            bool pMobile = false, bool pLandscape = false)
        {
            RealmCodexLayoutPlan plan = default(RealmCodexLayoutPlan);
            if (areaW <= 0f || areaH <= 0f) return plan;

            // 倍率超阈值即降级（宽屏也降级）；移动端横屏单独再触发一条降级。
            bool degraded = scaleFactor > DegradeScaleThreshold || (pMobile && pLandscape);
            plan.Mode = degraded ? RealmCodexLayoutMode.DegradedTwoColumn : RealmCodexLayoutMode.ThreeColumn;

            if (plan.Mode == RealmCodexLayoutMode.DegradedTwoColumn)
            {
                plan = BuildDegraded(areaW, areaH, padX, padY, gap, cardGap,
                    navMinW, rightMinW, topHeightCap, bottomHeightCap, detailHeadH, detailRowH);
            }
            else
            {
                plan = BuildThreeColumn(areaW, areaH, padX, padY, gap, cardGap,
                    navMinW, midMinW, rightMinW, topHeightCap);
            }
            return plan;
        }

        private static RealmCodexLayoutPlan BuildThreeColumn(float areaW, float areaH,
            float padX, float padY, float gap, float cardGap,
            float navMinW, float midMinW, float rightMinW, float topHeightCap)
        {
            RealmCodexLayoutPlan plan = default(RealmCodexLayoutPlan);
            plan.Mode = RealmCodexLayoutMode.ThreeColumn;

            float navW = Clamp(Max(areaW * NavRatioMin, navMinW), navMinW, areaW * NavRatioMax);
            plan.Nav = new UiBox(padX, padY, navW, areaH - padY * 2f);

            float midX = plan.Nav.Right + gap;
            float midW = Clamp(Max(areaW * MidRatioMin, midMinW), midMinW, areaW * MidRatioMax);
            plan.Cards = new UiBox(midX, padY, midW, plan.Nav.H);

            float rightX = plan.Cards.Right + gap;
            float rightW = Max(rightMinW, areaW - padX - rightX);
            plan.Detail = new UiBox(rightX, padY, rightW, plan.Nav.H);

            float topH = Min(plan.Nav.H * ThreeColumnTopRatio, topHeightCap);
            plan.CardTop = new UiBox(plan.Cards.X, plan.Cards.Y, plan.Cards.W, topH);
            plan.CardBottom = new UiBox(plan.Cards.X, plan.CardTop.Bottom + cardGap, plan.Cards.W,
                Max(CardBottomMinH, plan.Nav.H - topH - cardGap));

            // 三栏不滚动：节点行在绘制处按可视高裁剪，内容高等于可视高。
            plan.DetailContentH = plan.Detail.H;
            plan.DetailScrollNeeded = false;
            return plan;
        }

        private static RealmCodexLayoutPlan BuildDegraded(float areaW, float areaH,
            float padX, float padY, float gap, float cardGap,
            float navMinW, float rightMinW,
            float topHeightCap, float bottomHeightCap,
            float detailHeadH, float detailRowH)
        {
            RealmCodexLayoutPlan plan = default(RealmCodexLayoutPlan);
            plan.Mode = RealmCodexLayoutMode.DegradedTwoColumn;

            float navW = Clamp(Max(areaW * DegNavRatioMin, navMinW), navMinW, areaW * DegNavRatioMax);
            plan.Nav = new UiBox(padX, padY, navW, areaH - padY * 2f);

            float colX = plan.Nav.Right + gap;
            float colW = Max(rightMinW, areaW - padX - colX);
            plan.Cards = new UiBox(colX, padY, colW, plan.Nav.H);

            // 右栏纵向堆叠：进度卡 → 阶位卡 → 进阶路径（底部单列滚动）。
            float topH = Min(plan.Nav.H * DegCardTopRatio, topHeightCap);
            float bottomH = Min(plan.Nav.H * DegCardBottomRatio, bottomHeightCap);
            plan.CardTop = new UiBox(colX, padY, colW, topH);
            plan.CardBottom = new UiBox(colX, plan.CardTop.Bottom + cardGap, colW, bottomH);

            float detailY = plan.CardBottom.Bottom + cardGap;
            float availH = plan.Nav.H - topH - bottomH - cardGap * 2f;
            float detailH = Max(DegCardMinH, availH);
            if (detailH > availH) detailH = Max(0f, availH);
            plan.Detail = new UiBox(colX, detailY, colW, detailH);

            float contentH = detailHeadH + RealmTierCount * detailRowH;
            plan.DetailContentH = Max(contentH, detailH);
            plan.DetailScrollNeeded = plan.DetailContentH > plan.Detail.H + 0.5f;
            return plan;
        }

        private static float Clamp(float pValue, float pMin, float pMax)
        {
            if (pMin > pMax) pMax = pMin;
            if (pValue < pMin) return pMin;
            if (pValue > pMax) return pMax;
            return pValue;
        }
        private static float Max(float pA, float pB) { return pA > pB ? pA : pB; }
        private static float Min(float pA, float pB) { return pA < pB ? pA : pB; }
    }
}
