using System;
using System.Collections.Generic;

namespace Code.UI
{
    /// <summary>技巧库响应式布局结果（纯数值，GUI 左上原点坐标）。</summary>
    public sealed class TechniqueLibraryLayout
    {
        public float Scale;
        public UiBox Window, Title, Subtitle, Close, ListArea, SlotsArea;
        /// <summary>检索输入框矩形；<see cref="SearchClear"/> 为同行右侧「清除」按钮矩形。</summary>
        public UiBox Search, SearchClear;
        public UiBox[] Slots;
        public int VisibleRows;
        public int FirstRow;
        public int RowCount;
        public float RowHeight, HeadHeight, BottomHeight, TitleFont, SubFont, RowFont, SlotFont, CloseFont;
        public float CloseSize, SearchHeight;
        public bool ShowEn, ShowTail, Compact, ShowQuery;

        // 窄屏详情另起一行，与名称共用一条左对齐线。
        public UiBox NameBox => new UiBox(NameX, 0f, NameW, (RowHeight - 4f * Scale) * (Compact ? 0.52f : 1f));
        public UiBox DetailBox => Compact
            ? new UiBox(NameX, NameBox.Bottom, NameW, RowHeight - 4f * Scale - NameBox.H)
            : new UiBox(TailX, 0f, TailW, RowHeight - 4f * Scale);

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
        public const float BaseWidth = 600f;
        public const float MinScale = 0.5f;
        public const float MaxScale = 1.7f;
        public const float OuterMargin = 12f;
        public const int MaxVisibleRows = 16;
        public const float CompactWidth = 480f;

        public static TechniqueLibraryLayout Compute(float pScreenW, float pScreenH, float pPreferredScale,
            int pItemCount, int pCursor = 0, int pScroll = 0, float pSafeTop = 0f, float pSafeBottom = 0f,
            bool pShowQuery = true, float pSafeX = 0f, int pSourceCount = 0, bool pEnglish = false)
        {
            float s = Clamp(Math.Min(pPreferredScale, pScreenW / 320f), MinScale, MaxScale);
            float bw = 0f, bh = 0f;
            int rows = 1;
            float titleFont = 12f, subFont = 9f, rowFont = 10f, slotFont = 10f, closeFont = 14f;
            float titleLh = 16f, subLh = 13f, rowH = 34f, bottomH = 26f, headH = 50f, closeSize = 26f;
            float searchH = 0f;
            bool compact = false;
            float availableW = pScreenW, availableH = pScreenH;

            for (int iter = 0; iter < 24; iter++)
            {
                float margin = OuterMargin * s;
                availableW = pScreenW - margin * 2f;
                availableH = pScreenH - pSafeTop - pSafeBottom - margin * 2f;
                if (availableW < 40f) availableW = 40f;
                if (availableH < 40f) availableH = 40f;

                compact = availableW < Math.Max(380f, CompactWidth * s);
                titleFont = closeFont = Math.Max(14f, Round(18f * s));
                subFont = Math.Max(12f, Round(12f * s));
                rowFont = slotFont = Math.Max(12f, Round(14f * s));
                titleLh = Ceil(titleFont * 1.4f);
                subLh = Ceil(subFont * 1.4f);
                rowH = Math.Max((compact ? 54f : 40f) * s, Ceil(rowFont * 1.55f) + (compact ? subLh : 0f) + 10f * s);
                bottomH = Math.Max(34f * s, Ceil(rowFont * 1.5f) + 8f * s);
                closeSize = Math.Max(30f * s, titleLh);
                headH = 24f * s + closeSize + subLh;

                // 检索行预算：常驻一行（输入框 + 右侧清除按钮），高度随倍率联动；不占列表与槽位高度。
                searchH = pShowQuery ? bottomH : 0f;

                float idealW = BaseWidth * s;
                bw = Math.Min(idealW, availableW);
                float fixedH = headH + searchH + bottomH + (pShowQuery ? 34f : 24f) * s;
                int byHeight = (int)Math.Floor((availableH - fixedH) / rowH);
                // 检索后保持输入框和底栏位置不变。
                int want = Math.Max(1, Math.Max(pItemCount, pSourceCount));
                if (byHeight < 1) byHeight = 1;
                rows = Math.Min(want, Math.Min(byHeight, MaxVisibleRows));
                bh = fixedH + rows * rowH;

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

            x += pSafeX;
            float pad = 16f * s;
            var L = new TechniqueLibraryLayout
            {
                Scale = s,
                Window = new UiBox(x, y, bw, bh),
                TitleFont = titleFont, SubFont = subFont, RowFont = rowFont, SlotFont = slotFont, CloseFont = closeFont,
                RowHeight = rowH, HeadHeight = headH, BottomHeight = bottomH, CloseSize = closeSize,
                SearchHeight = searchH, ShowQuery = pShowQuery,
                VisibleRows = rows, RowCount = pItemCount
            };
            L.Close = new UiBox(x + bw - pad - closeSize, y + pad, closeSize, closeSize);
            L.Title = new UiBox(x + pad, y + pad, Math.Max(10f, bw - pad * 2f - closeSize - 8f * s), closeSize);
            L.Subtitle = new UiBox(x + pad, L.Close.Bottom,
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

            float innerX = x + pad;
            float innerW = Math.Max(10f, bw - 2f * pad);

            // 检索行：副标题下方、列表上方；清除按钮固定在右侧，输入框占剩余宽度。
            float searchGap = 6f * s;
            float clearW = pShowQuery ? Math.Max(68f * s, 54f) : 0f;
            float searchY = y + headH;
            L.SearchClear = new UiBox(x + bw - pad - clearW, searchY, clearW, searchH);
            float searchInputW = Math.Max(20f, innerW - (pShowQuery ? clearW + searchGap : 0f));
            L.Search = new UiBox(innerX, searchY, searchInputW, searchH);

            float listY = searchY + (pShowQuery ? searchH + 10f * s : 0f);
            L.ListArea = new UiBox(innerX, listY, innerW, rows * rowH);
            L.SlotsArea = new UiBox(innerX, L.ListArea.Bottom + 8f * s, innerW, bottomH);

            float slotGap = 4f * s;
            float cellW = Math.Max(1f, (innerW - slotGap * (SlotCount - 1)) / SlotCount);
            L.Slots = new UiBox[SlotCount];
            for (int i = 0; i < SlotCount; i++)
                L.Slots[i] = new UiBox(innerX + i * (cellW + slotGap), L.SlotsArea.Y, cellW, bottomH);

            // 列分配：编号固定，名称主列；够宽才显示英文副列；窄屏（Compact）与信息列按优先级让位。
            L.Compact = compact;
            float indexX = 6f * s;
            float indexW = Math.Max(25f, 32f * s);
            float gap = 6f * s;
            float rightPad = 10f * s;
            float nameMin = 90f * s;
            bool showEn = !L.Compact && !pEnglish;
            bool showTail = true;
            float enW = showEn ? innerW * 0.24f : 0f;
            float tailW = innerW * 0.42f;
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
                showTail = false;
                tailW = 0f;
                nameW = innerW - indexX - indexW - gap - rightPad;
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

    /// <summary>
    /// 技巧库检索视图（纯逻辑，无 UnityEngine 依赖，可单测）：
    /// 源条目 → 按查询词过滤出 <see cref="Filtered"/>；光标 / 滚动下标始终指向过滤后集合，
    /// 再由 <see cref="Selected"/> / <see cref="At"/> 映射回原始条目，保证选中 / 开域 / 绑槽都对应过滤后那条。
    /// 匹配规则复用 <see cref="CodexQueryMatcher"/>（中英文名 / id / 标签子串 AND 语义）。
    /// </summary>
    public sealed class TechniqueQueryView<T>
    {
        private readonly List<T> _source = new List<T>();
        private readonly List<T> _filtered = new List<T>();
        private Func<T, string> _nameZh;
        private Func<T, string> _nameEn;
        private Func<T, string> _id;
        private Func<T, string[]> _tags;
        private object _sourceRef;
        private int _sourceCount = -1;

        /// <summary>过滤后集合（下标即光标 / 滚动使用的下标）。</summary>
        public IReadOnlyList<T> Filtered { get { return _filtered; } }
        /// <summary>原始全集（过滤前）。</summary>
        public IReadOnlyList<T> Source { get { return _source; } }
        public string Query { get; private set; } = string.Empty;
        public int Cursor;
        public int Scroll;

        /// <summary>绑定条目取值访问器；绑定后立即按当前查询重建过滤集。</summary>
        public void BindAccessors(Func<T, string> pNameZh, Func<T, string> pNameEn,
            Func<T, string> pId, Func<T, string[]> pTags)
        {
            _nameZh = pNameZh;
            _nameEn = pNameEn;
            _id = pId;
            _tags = pTags;
            Rebuild();
        }

        /// <summary>替换原始全集（查询词不变），重建过滤集并保留光标；同一引用且数量不变时跳过重建（避免每帧重复过滤）。</summary>
        public void SetSource(IEnumerable<T> pSource)
        {
            int count = 0;
            if (pSource != null)
            {
                foreach (var x in pSource) count++;
            }
            if (object.ReferenceEquals(pSource, _sourceRef) && count == _sourceCount) return;
            _sourceRef = pSource;
            _sourceCount = count;

            _source.Clear();
            if (pSource != null)
            {
                foreach (var x in pSource) _source.Add(x);
            }
            Rebuild();
        }

        /// <summary>更新查询词：重建过滤集，滚动回顶；光标按新集合数量收拢。</summary>
        public void SetQuery(string pQuery)
        {
            Query = pQuery ?? string.Empty;
            Rebuild();
            Scroll = 0;
        }

        /// <summary>清除查询：复位查询词 / 光标 / 滚动。</summary>
        public void Clear()
        {
            Query = string.Empty;
            Rebuild();
            Cursor = 0;
            Scroll = 0;
        }

        /// <summary>按当前访问器与查询词重建过滤集；光标越界时收拢到过滤集尾部。</summary>
        public void Rebuild()
        {
            _filtered.Clear();
            if (_nameZh == null || _nameEn == null || _id == null)
            {
                _filtered.AddRange(_source);
            }
            else
            {
                _filtered.AddRange(CodexQueryMatcher.Filter(_source, _nameZh, _nameEn, _id, _tags, Query));
            }
            if (Cursor >= _filtered.Count) Cursor = Math.Max(0, _filtered.Count - 1);
        }

        public int Count { get { return _filtered.Count; } }
        public bool IsEmpty { get { return _filtered.Count == 0; } }

        /// <summary>过滤后下标 → 条目（下标越界返回 default）。</summary>
        public T At(int pFilteredIndex)
        {
            return pFilteredIndex >= 0 && pFilteredIndex < _filtered.Count ? _filtered[pFilteredIndex] : default(T);
        }

        /// <summary>光标当前指向的条目；无选中或过滤集为空返回 default。</summary>
        public T Selected
        {
            get { return Cursor >= 0 && Cursor < _filtered.Count ? _filtered[Cursor] : default(T); }
        }
    }
}
