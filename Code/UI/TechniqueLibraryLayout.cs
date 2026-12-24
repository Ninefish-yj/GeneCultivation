using System;

namespace Code.UI
{
    /// <summary>技巧库响应式布局结果（纯数值，GUI 左上原点坐标）。</summary>
    public sealed class TechniqueLibraryLayout
    {
        public float Scale;
        public UiBox Window, Title, Subtitle, Close, ListArea, SlotsArea;
        public UiBox[] Slots;
        public int VisibleRows;
        public int FirstRow;
        public int RowCount;
        public float RowHeight, HeadHeight, BottomHeight, TitleFont, SubFont, RowFont, SlotFont, CloseFont;
        public float CloseSize;
        public bool ShowEn, ShowTail, Compact;

        // 行内列（相对行矩形左缘的 x 与宽度）
        public float IndexX, IndexW, NameX, NameW, EnX, EnW, TailX, TailW;

        /// <summary>第 i 条可见行的行矩形（i 是可见序号，非数据下标）。</summary>
        public UiBox RowBox(int pVisibleIndex)
        {
            return new UiBox(ListArea.X, ListArea.Y + pVisibleIndex * RowHeight, ListArea.W, Math.Max(1f, RowHeight - 4f * Scale));
        }
    }

    /// <summary>
    /// 技巧库面板响应式布局（纯逻辑，无 UnityEngine 依赖，可单测）：
    ///   · 宽高按屏幕可用区域 clamp（留安全边距，支持顶部/底部安全区）；
    ///   · 字号 / 行高 / 标题 / 底栏 / 关闭按钮全部由同一 scale 联动，过高/过宽自动缩 scale；
    ///   · 可见行数按可用高度动态计算，滚轮与光标翻页共用该行数；
    ///   · 列宽按优先级分配：编号固定 + 名称主列 + 英文副列 + 右侧信息列；窄屏自动隐藏副列（Compact），不重叠。
    /// </summary>
    public static class TechniqueLibraryLayoutCore
    {
        public const int SlotCount = 9;
        public const float BaseWidth = 460f;
        public const float MinScale = 0.5f;
        public const float MaxScale = 1.7f;
        public const float OuterMargin = 12f;
        public const int MaxVisibleRows = 16;
        public const float CompactWidth = 380f;

        public static TechniqueLibraryLayout Compute(float pScreenW, float pScreenH, float pPreferredScale,
            int pItemCount, int pCursor = 0, int pScroll = 0, float pSafeTop = 0f, float pSafeBottom = 0f)
        {
            float s = Clamp(pPreferredScale, MinScale, MaxScale);
            float bw = 0f, bh = 0f;
            int rows = 1;
            float titleFont = 12f, subFont = 9f, rowFont = 10f, slotFont = 10f, closeFont = 14f;
            float titleLh = 16f, subLh = 13f, rowH = 34f, bottomH = 26f, headH = 50f, closeSize = 26f;
            float bodyBoxSpace = BaseWidth * s;
            float availableW = pScreenW, availableH = pScreenH;

            for (int iter = 0; iter < 24; iter++)
            {
                float margin = OuterMargin * s;
                availableW = pScreenW - margin * 2f;
                availableH = pScreenH - pSafeTop - pSafeBottom - margin * 2f;
                if (availableW < 40f) availableW = 40f;
                if (availableH < 40f) availableH = 40f;

                titleFont = Math.Max(11f, Round(16f * s));
                subFont = Math.Max(8f, Round(11f * s));
                rowFont = Math.Max(8f, Round(13f * s));
                slotFont = Math.Max(8f, Round(13f * s));
                closeFont = Math.Max(12f, Round(18f * s));
                titleLh = Ceil(titleFont * 1.4f);
                subLh = Ceil(subFont * 1.4f);
                rowH = Math.Max(32f * s, Ceil(rowFont * 1.55f) + 8f * s);
                bottomH = Math.Max(26f * s, Ceil(rowFont * 1.5f) + 8f * s);
                closeSize = Math.Max(28f * s, titleLh);
                float headerBottom = 9f * s + Math.Max(closeSize, titleLh) + 2f * s + subLh;
                headH = Math.Max(titleLh + subLh + 20f * s, headerBottom - 9f * s + 8f * s);

                float idealW = BaseWidth * s;
                bw = Math.Min(idealW, availableW);
                float fixedH = headH + bottomH + 14f * s;
                int byHeight = (int)Math.Floor((availableH - fixedH) / rowH);
                int want = pItemCount > 0 ? pItemCount : 1;
                if (byHeight < 1) byHeight = 1;
                rows = Math.Min(want, Math.Min(byHeight, MaxVisibleRows));
                bh = fixedH + rows * rowH;
                bodyBoxSpace = bw;

                if (bw <= availableW + 0.01f && bh <= availableH + 0.01f) break;
                if (s <= MinScale + 0.0001f)
                {
                    // 最小缩放仍超高：先保证窗口在屏内（只减行，不再缩字）。
                    int fitRows = (int)Math.Floor((availableH - fixedH) / rowH);
                    rows = Math.Max(1, Math.Min(rows, fitRows));
                    bh = Math.Min(availableH, fixedH + rows * rowH);
                    break;
                }
                s = Math.Max(MinScale, s * 0.9f);
            }

            float marginF = OuterMargin * s;
            float availW = Math.Max(40f, pScreenW - marginF * 2f);
            float availH = Math.Max(40f, pScreenH - pSafeTop - pSafeBottom - marginF * 2f);
            bw = Math.Min(bw, availW);
            bh = Math.Min(bh, availH);
            float x = (pScreenW - bw) * 0.5f;
            if (x < marginF) x = marginF;
            if (x + bw > pScreenW - marginF) x = Math.Max(marginF, pScreenW - marginF - bw);
            float y = pSafeTop + marginF + (availH - bh) * 0.5f;
            if (y < pSafeTop + marginF) y = pSafeTop + marginF;
            if (y + bh > pScreenH - pSafeBottom - marginF) y = Math.Max(pSafeTop + marginF, pScreenH - pSafeBottom - marginF - bh);

            float pad = 16f * s;
            var L = new TechniqueLibraryLayout
            {
                Scale = s,
                Window = new UiBox(x, y, bw, bh),
                TitleFont = titleFont, SubFont = subFont, RowFont = rowFont, SlotFont = slotFont, CloseFont = closeFont,
                RowHeight = rowH, HeadHeight = headH, BottomHeight = bottomH, CloseSize = closeSize,
                VisibleRows = rows, RowCount = pItemCount
            };
            L.Close = new UiBox(x + bw - pad * 0.75f - closeSize, y + 9f * s, closeSize, closeSize);
            L.Title = new UiBox(x + pad, y + 9f * s, Math.Max(10f, bw - pad * 2f - closeSize - 8f * s), titleLh);
            L.Subtitle = new UiBox(x + pad, Math.Max(L.Title.Y + titleLh + 2f * s, L.Close.Bottom + 2f * s),
                Math.Max(10f, bw - pad * 2f), subLh);

            int maxScroll = Math.Max(0, pItemCount - rows);
            int first = ClampInt(pScroll, 0, maxScroll);
            if (pCursor >= 0 && pCursor < pItemCount)
            {
                if (pCursor < first) first = pCursor;
                if (pCursor >= first + rows) first = pCursor - rows + 1;
                first = ClampInt(first, 0, maxScroll);
            }
            L.FirstRow = first;

            float innerX = x + 10f * s;
            float innerW = Math.Max(10f, bw - 20f * s);
            L.ListArea = new UiBox(innerX, y + headH, innerW, rows * rowH);
            L.SlotsArea = new UiBox(innerX, L.ListArea.Y + L.ListArea.H + 4f * s, innerW, bottomH);

            float slotGap = 4f * s;
            float cellW = Math.Max(1f, (innerW - slotGap * (SlotCount - 1)) / SlotCount);
            L.Slots = new UiBox[SlotCount];
            for (int i = 0; i < SlotCount; i++)
                L.Slots[i] = new UiBox(innerX + i * (cellW + slotGap), L.SlotsArea.Y, cellW, bottomH);

            // 列分配：编号固定，名称主列；够宽才显示英文副列；窄屏（Compact）与信息列按优先级让位。
            L.Compact = bw < CompactWidth || innerW < 300f;
            float indexX = 6f * s;
            float indexW = 24f * s;
            float gap = 6f * s;
            float rightPad = 4f * s;
            float nameMin = 90f * s;
            bool showEn = !L.Compact;
            bool showTail = true;
            float enW = showEn ? innerW * 0.24f : 0f;
            float tailW = Math.Min(200f * s, innerW * 0.38f);
            if (showEn && innerW - indexX - indexW - gap * 2f - enW - tailW - rightPad < nameMin)
            {
                showEn = false;
                enW = 0f;
            }
            float nameW = innerW - indexX - indexW - gap - rightPad - enW - (showEn ? gap : 0f) - tailW - gap;
            if (!L.Compact && nameW < nameMin && showTail)
            {
                showTail = false;
                tailW = 0f;
                nameW = innerW - indexX - indexW - gap - rightPad - enW - (showEn ? gap : 0f);
            }
            if (L.Compact)
            {
                showTail = innerW >= 220f;
                tailW = showTail ? Math.Min(150f, innerW * 0.38f) : 0f;
                nameW = innerW - indexX - indexW - gap - rightPad - (showTail ? tailW + gap : 0f);
            }
            if (nameW < 20f) nameW = 20f;

            L.ShowEn = showEn;
            L.ShowTail = showTail;
            L.IndexX = indexX;
            L.IndexW = indexW;
            L.NameX = indexX + indexW + gap;
            L.NameW = Math.Max(10f, nameW);
            L.EnX = L.NameX + L.NameW + gap;
            L.EnW = showEn ? enW : 0f;
            L.TailW = showTail ? tailW : 0f;
            L.TailX = innerW - rightPad - L.TailW;
            return L;
        }

        private static float Clamp(float pV, float pMin, float pMax)
        {
            if (pV < pMin) return pMin;
            if (pV > pMax) return pMax;
            return pV;
        }
        private static int ClampInt(int pV, int pMin, int pMax)
        {
            if (pV < pMin) return pMin;
            if (pV > pMax) return pMax;
            return pV;
        }
        private static float Round(float pV) { return (float)Math.Round(pV); }
        private static float Ceil(float pV) { return (float)Math.Ceiling(pV); }
        private static float MathMin(float pA, float pB) { return pA < pB ? pA : pB; }
    }
}
