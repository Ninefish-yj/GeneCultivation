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

        /// <summary>详情栏总高，包含固定表头与全部节点。</summary>
        public float DetailContentH;

        /// <summary>详情栏是否超出可视区、需要滚动。</summary>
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

        // ---- 降级两栏：导航栏占比 / 卡片栈分栏比例 ----
        private const float DegNavRatioMin = 0.20f;
        private const float DegNavRatioMax = 0.30f;
        private const float DegCardTopRatio = 0.30f;
        private const float DegCardBottomRatio = 0.30f;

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
            padX = Min(padX, areaW * 0.035f);
            padY = Min(padY, areaH * 0.04f);
            gap = Min(gap, areaW * 0.025f);
            cardGap = Min(cardGap, areaH * 0.04f);

            // 倍率超阈值即降级（宽屏也降级）；移动端横屏单独再触发一条降级。
            bool degraded = scaleFactor > DegradeScaleThreshold || (pMobile && pLandscape);
            plan.Mode = degraded ? RealmCodexLayoutMode.DegradedTwoColumn : RealmCodexLayoutMode.ThreeColumn;

            if (plan.Mode == RealmCodexLayoutMode.DegradedTwoColumn)
            {
                plan = BuildDegraded(areaW, areaH, padX, padY, gap, cardGap,
                    navMinW, topHeightCap, bottomHeightCap);
            }
            else
            {
                plan = BuildThreeColumn(areaW, areaH, padX, padY, gap, cardGap,
                    navMinW, midMinW, rightMinW, topHeightCap);
            }
            plan.DetailContentH = Max(plan.Detail.H, detailHeadH + RealmTierCount * detailRowH);
            plan.DetailScrollNeeded = plan.DetailContentH > plan.Detail.H + 0.5f;
            return plan;
        }

        private static RealmCodexLayoutPlan BuildThreeColumn(float areaW, float areaH,
            float padX, float padY, float gap, float cardGap,
            float navMinW, float midMinW, float rightMinW, float topHeightCap)
        {
            RealmCodexLayoutPlan plan = default(RealmCodexLayoutPlan);
            plan.Mode = RealmCodexLayoutMode.ThreeColumn;

            // 先为详情留出列宽。字号放大时，参考宽度不能将后两列推到窗口外。
            float available = areaW - 2f * (padX + gap);
            float navW = Min(Max(areaW * NavRatioMin, navMinW), available * NavRatioMax);
            plan.Nav = new UiBox(padX, padY, navW, areaH - padY * 2f);

            float midX = plan.Nav.Right + gap;
            float room = available - navW - Min(rightMinW, available * 0.40f);
            float midW = Min(Max(areaW * MidRatioMin, midMinW), Min(room, available * MidRatioMax));
            plan.Cards = new UiBox(midX, padY, midW, plan.Nav.H);

            float rightX = plan.Cards.Right + gap;
            float rightW = areaW - padX - rightX;
            plan.Detail = new UiBox(rightX, padY, rightW, plan.Nav.H);

            float topH = Min(plan.Nav.H * ThreeColumnTopRatio, topHeightCap);
            plan.CardTop = new UiBox(plan.Cards.X, plan.Cards.Y, plan.Cards.W, topH);
            plan.CardBottom = new UiBox(plan.Cards.X, plan.CardTop.Bottom + cardGap, plan.Cards.W,
                plan.Nav.H - topH - cardGap);
            return plan;
        }

        private static RealmCodexLayoutPlan BuildDegraded(float areaW, float areaH,
            float padX, float padY, float gap, float cardGap,
            float navMinW, float topHeightCap, float bottomHeightCap)
        {
            RealmCodexLayoutPlan plan = default(RealmCodexLayoutPlan);
            plan.Mode = RealmCodexLayoutMode.DegradedTwoColumn;

            float navW = Min(Max(areaW * DegNavRatioMin, navMinW), areaW * DegNavRatioMax);
            plan.Nav = new UiBox(padX, padY, navW, areaH - padY * 2f);

            float colX = plan.Nav.Right + gap;
            float colW = areaW - padX - colX;
            plan.Cards = new UiBox(colX, padY, colW, plan.Nav.H);

            // 右栏纵向堆叠：进度卡 → 阶位卡 → 进阶路径（底部单列滚动）。
            float topH = Min(plan.Nav.H * DegCardTopRatio, topHeightCap);
            float bottomH = Min(plan.Nav.H * DegCardBottomRatio, bottomHeightCap);
            plan.CardTop = new UiBox(colX, padY, colW, topH);
            plan.CardBottom = new UiBox(colX, plan.CardTop.Bottom + cardGap, colW, bottomH);

            float detailY = plan.CardBottom.Bottom + cardGap;
            float availH = plan.Nav.H - topH - bottomH - cardGap * 2f;
            plan.Detail = new UiBox(colX, detailY, colW, availH);
            return plan;
        }

        /// <summary>两张卡共用滚动区。保留进度卡的原定高度，长说明和属性可向下展开。</summary>
        public static void StackCards(RealmCodexLayoutPlan plan, float width, float progressH, float tierH,
            out UiBox progress, out UiBox tier)
        {
            float gap = plan.CardBottom.Y - plan.CardTop.Bottom;
            float viewH = plan.CardBottom.Bottom - plan.CardTop.Y;
            float top = Max(progressH, Min(plan.CardTop.H, viewH - gap - tierH));
            progress = new UiBox(0f, 0f, width, top);
            tier = new UiBox(0f, top + gap, width, Max(tierH, viewH - top - gap));
        }

        /// <summary>仅能力页保留独立的筛选栏。其他页共用导航右侧的整个阅读区。</summary>
        public static UiBox ReadingArea(RealmCodexLayoutPlan plan)
        {
            return new UiBox(plan.Cards.X, plan.Nav.Y, plan.Detail.Right - plan.Cards.X, plan.Nav.H);
        }

        public static UiBox Inset(UiBox box, float padding)
        {
            float inset = Min(padding, Min(box.W, box.H) * 0.08f);
            return new UiBox(box.X + inset, box.Y + inset, box.W - 2f * inset, box.H - 2f * inset);
        }

        /// <summary>筛选栏优先容纳完整标签。单行放不下两列时改为上下独立滚动。</summary>
        public static void SplitBody(RealmCodexLayoutPlan plan, out UiBox archive, out UiBox list,
            float minFilterW = 170f, float minListW = 290f)
        {
            archive = ReadingArea(plan);
            float gap = plan.Cards.X - plan.Nav.Right;
            float available = archive.W - gap;
            if (plan.Mode == RealmCodexLayoutMode.ThreeColumn && available >= minFilterW + minListW)
            {
                archive.W = Min(available - minListW, Max(minFilterW, available * 0.30f));
                list = new UiBox(archive.Right + gap, archive.Y, available - archive.W, archive.H);
                return;
            }
            gap = plan.CardBottom.Y - plan.CardTop.Bottom;
            archive.H = Min(plan.Nav.H * 0.34f, plan.CardTop.H);
            list = new UiBox(archive.X, archive.Bottom + gap, archive.W, plan.Nav.Bottom - archive.Bottom - gap);
        }

        /// <summary>只依据视口和标签测量值换行，避免使用 Layout 事件中的占位矩形。</summary>
        public static bool PlaceAction(float width, float gap, float requested, ref float used, out float button)
        {
            button = Min(width, requested);
            bool wrap = used > 0f && used + gap + button > width;
            used = wrap || used == 0f ? button : used + gap + button;
            return wrap;
        }

        /// <summary>成对指标保留等宽列，任意一项放不下时一起改用整行。</summary>
        public static bool PairFits(float width, float gap, float firstWidth, float secondWidth)
        {
            return width >= 2f * Max(firstWidth, secondWidth) + gap;
        }

        /// <summary>能力系列共十二项，按完整行排列；“全部”独占首行。</summary>
        public static int SeriesColumns(float width, float gap, float itemWidth)
        {
            if (width >= 4f * itemWidth + 3f * gap) return 4;
            if (width >= 3f * itemWidth + 2f * gap) return 3;
            return PairFits(width, gap, itemWidth, itemWidth) ? 2 : 1;
        }

        /// <summary>详情字段使用固定标题列。留不出正文阅读宽度时标题独占一行。</summary>
        public static float FieldBodyWidth(float width, float gap, float labelWidth, float minBodyWidth)
        {
            float rest = width - gap - labelWidth;
            return rest >= minBodyWidth ? rest : width;
        }

        /// <summary>条目名与品质信息能同行时两端对齐，否则按实际换行高度上下排版。</summary>
        public static void SplitLabel(float width, float gap, float nameW, float nameH, float metaW, float metaH,
            out UiBox name, out UiBox meta)
        {
            if (width >= nameW + gap + metaW)
            {
                float height = Max(nameH, metaH);
                name = new UiBox(0f, 0f, width - metaW - gap, height);
                meta = new UiBox(width - metaW, 0f, metaW, height);
                return;
            }
            name = new UiBox(0f, 0f, width, nameH);
            meta = new UiBox(0f, name.Bottom + gap * 0.6f, width, metaH);
        }
        private static float Max(float pA, float pB) { return pA > pB ? pA : pB; }
        private static float Min(float pA, float pB) { return pA < pB ? pA : pB; }
    }
}
