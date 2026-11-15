// ============================================================
// 超能排行榜独立窗口（v0.27.51 参考「心动榜」优化案例重新设计）
// 从法典「修者」页签抽出，作为神力栏独立按钮入口
// 设计：顶部排行页签（综合战力/境界/最稳固）+ 前三名专属彩色圆徽章（金/银/铜）+ 第1名皇冠装饰
//       + 圆角卡片行（前三描边高亮/4~10 紧凑圆角卡）+ 右侧数值徽章
// 样式沿用世界盒子风格（DSUITheme 深蓝灰卡/金褐强调/境界色条），可拖动/关闭/触屏滚动
// ============================================================

using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.Realm;
using NeoModLoader.General;
using UnityEngine;

namespace Code.UI
{
    public class CultivationRankWindow
    {
        private static CultivationRankWindow _instance;
        public static CultivationRankWindow Instance => _instance ?? (_instance = new CultivationRankWindow());

        private bool _visible;
        private Rect _windowRect = new Rect(140f, 90f, 470f, 560f);
        private Vector2 _scroll;
        private bool _isDragging;
        private Vector2 _dragStartMouse;
        private Vector2 _dragStartWindowPos;
        private int _fontSize = 13;
        private long _selectedActorId = -1L;

        // v0.27.42：排行页签 0=综合战力 1=境界 2=最稳固（失控最低）
        private int _sortMode = 0;

        // v0.27.51：圆角矩形纹理缓存（按 宽x高x半径 键，窗口尺寸变化才重建）；皇冠/圆徽章模板
        private static readonly Dictionary<System.ValueTuple<int, int, int>, Texture2D> _rrCache =
            new Dictionary<System.ValueTuple<int, int, int>, Texture2D>();
        private static Texture2D _circleTex;
        private static Texture2D _crownTex;
        public static Texture2D CrownTexture => _crownTex ?? (_crownTex = MakeCrown());

        private const float MIN_WINDOW_W = 420f;
        private const float MIN_WINDOW_H = 320f;

        public static bool IsVisible() => Instance._visible;

        public static void Toggle()
        {
            if (Instance._visible) Hide();
            else Show();
        }

        public static void Show()
        {
            Instance._visible = true;
            MouseOverlayBlocker.RequestBlock();
        }

        public static void Hide()
        {
            Instance._visible = false;
            MouseOverlayBlocker.ReleaseBlock();
        }

        public void OnGUI()
        {
            // v0.47.0：IMGUI 绘制成本归因
            long perfT0 = Code.Core.PerfMeter.Begin();
            try { OnGUICore(); }
            finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.UiGui, perfT0); }
        }

        private void OnGUICore()
        {
            if (!_visible) return;

            Code.UI.DSUIScroll.CloseAll();

            Event current = Event.current;
            bool hovered = current != null && _windowRect.Contains(current.mousePosition);
            MouseOverlayBlocker.UpdateBlockArea(_windowRect, hovered);

            _windowRect.width = Mathf.Min(Mathf.Max(_windowRect.width, MIN_WINDOW_W), Screen.width - 40f);
            _windowRect.height = Mathf.Min(Mathf.Max(_windowRect.height, MIN_WINDOW_H), Screen.height - 40f);

            // 标题栏
            GUIStyle titleStyle = DSGUIStylePool.Label(15, FontStyle.Bold);
            string title = UILocalization.Get("rank_window_title");

            // 自适应：先算关闭按钮位置，标题文字宽度 = 关闭按钮左边界 - 左边距 - 间距
            float closeBtnW = Mathf.Max(38f, 28f - 4f);   // 关闭按钮宽度（和下面 closeRect 一致）
            float titleLeftPad = 12f;                       // 标题左边距
            float titleRightGap = 8f;                        // 标题和关闭按钮的间距
            float titleAvailW = _windowRect.width - closeBtnW - titleLeftPad - titleRightGap;

            float titleTextH = Code.UI.DSUIText.Height(title, titleStyle, titleAvailW);
            float titleBarH = Mathf.Max(28f, titleTextH + 12f);
            Rect titleRect = new Rect(_windowRect.x, _windowRect.y, _windowRect.width, titleBarH);
            closeBtnW = Mathf.Max(38f, titleBarH - 4f);    // 关闭按钮宽度（和 titleBarH 联动）
            Rect closeRect = new Rect(_windowRect.xMax - Mathf.Max(40f, titleBarH + 12f), _windowRect.y + 1f, closeBtnW, titleBarH - 2f);

            if (current != null && current.type == EventType.MouseDrag && _isDragging)
            {
                _windowRect.position = _dragStartWindowPos + (current.mousePosition - _dragStartMouse);
                current.Use();
            }
            else if (current != null && current.type == EventType.MouseUp && _isDragging)
            {
                _isDragging = false;
                current.Use();
            }
            if (current != null && current.type == EventType.MouseDown && titleRect.Contains(current.mousePosition) && !closeRect.Contains(current.mousePosition))
            {
                _isDragging = true;
                _dragStartMouse = current.mousePosition;
                _dragStartWindowPos = _windowRect.position;
            }

            GUI.DrawTexture(_windowRect, DSUITheme.WindowBgTexture);
            GUI.DrawTexture(titleRect, DSUITheme.TitleBarBgTexture);

            // ===== v0.27.55 排行榜专属边框（主流排行榜面板 + 世界盒子风格：黄铜金描边 + 四角铆钉 + 标题金色分隔线） =====
            Color wbGold = new Color(0.82f, 0.66f, 0.36f, 1f);
            const float wb = 2f;
            GUI.color = wbGold;
            GUI.DrawTexture(new Rect(_windowRect.x - wb, _windowRect.y - wb, _windowRect.width + wb * 2f, wb), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(_windowRect.x - wb, _windowRect.yMax, _windowRect.width + wb * 2f, wb), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(_windowRect.x - wb, _windowRect.y, wb, _windowRect.height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(_windowRect.xMax, _windowRect.y, wb, _windowRect.height), Texture2D.whiteTexture);
            // 四角铆钉（世界盒子木框铆钉感）
            float riv = 6f;
            GUI.color = new Color(0.93f, 0.79f, 0.45f, 1f);
            GUI.DrawTexture(new Rect(_windowRect.x - wb - 1f, _windowRect.y - wb - 1f, riv, riv), CircleTexture);
            GUI.DrawTexture(new Rect(_windowRect.xMax - riv + wb + 1f, _windowRect.y - wb - 1f, riv, riv), CircleTexture);
            GUI.DrawTexture(new Rect(_windowRect.x - wb - 1f, _windowRect.yMax - riv + wb + 1f, riv, riv), CircleTexture);
            GUI.DrawTexture(new Rect(_windowRect.xMax - riv + wb + 1f, _windowRect.yMax - riv + wb + 1f, riv, riv), CircleTexture);
            // 标题栏下金色分隔线（分割标题区与榜单内容）
            GUI.color = new Color(0.82f, 0.66f, 0.36f, 0.55f);
            GUI.DrawTexture(new Rect(_windowRect.x - wb, _windowRect.y + titleBarH, _windowRect.width + wb * 2f, 2f), Texture2D.whiteTexture);
            GUI.color = Color.white;

            GUI.color = new Color(0.98f, 0.84f, 0.39f, 1f);   // v0.27.55 标题金色（世界盒子风）
            float titleDrawW = closeRect.x - (titleRect.x + titleLeftPad) - titleRightGap;
            Code.UI.DSUIText.Draw(new Rect(titleRect.x + titleLeftPad, titleRect.y + 6f, titleDrawW, titleTextH), title, titleStyle);
            GUI.color = Color.white;
            GUI.color = new Color(0.9f, 0.3f, 0.3f);
            if (GUI.Button(closeRect, "×", DSGUIStylePool.Button(18, FontStyle.Bold)))
            {
                _visible = false;
                MouseOverlayBlocker.ReleaseBlock();
                Event.current.Use();
            }
            GUI.color = Color.white;

            Rect contentRect = new Rect(_windowRect.x, _windowRect.y + titleBarH, _windowRect.width, _windowRect.height - titleBarH);
            GUILayout.BeginArea(contentRect);
            try
            {
                DrawContent(contentRect);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] 排行榜窗口绘制异常: " + e.Message);
            }
            GUILayout.EndArea();

            InputBlocker.ReportWindowRect(_windowRect);
            if (current != null && _windowRect.Contains(current.mousePosition) &&
                (current.type == EventType.MouseDown || current.type == EventType.MouseUp ||
                 current.type == EventType.MouseDrag || current.type == EventType.ScrollWheel))
            {
                current.Use();
            }
        }

        private void DrawContent(Rect contentRect)
        {
            // v0.47.0：数据准备从 OnGUI 剥离——原来每个 GUI 事件（Layout+Repaint+鼠标移动帧 3~6 次/帧）
            // 都要全图扫一遍拿候选、再对 400 条做排序（比较器里还每次 FindActor + CalculatePower）≈ 2 万次字典查/事件。
            // 现在 1 Hz 生成一次快照（含 metric 与 power），排序只比缓存值；绘制侧只按快照取前 10。
            _fontSize = Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(contentRect.width / 55f, contentRect.height / 42f)), 11, 18);
            EnsureRankSnapshot();

            using (DSGUISkinInjector.Inject(_fontSize))
            {
                GUILayout.BeginVertical();
                // 排行页签（主流排行榜设计：可切换榜单维度）
                DrawSortTabs();
                GUILayout.Space(6f);
                // v0.47.45：列表区高度不再用魔法数 58——按实际页签高度推，
                // 否则字号放大后页签变高，列表视口起点偏低 → 第一行被页签区裁掉。
                float tabH = Mathf.Max(24f, _fontSize + 10f);
                float listTop = tabH + 10f;
                float listH = Mathf.Max(80f, contentRect.height - listTop);
                _scroll = DSTouchScroll.Handle(
                    Code.UI.DSUIScroll.Begin(_scroll, GUILayout.Height(listH)),
                    new Rect(contentRect.x, contentRect.y + listTop, contentRect.width, listH));

                bool en = UILocalization.CurrentLanguage == "en";
                int show = Mathf.Min(10, _snapshot.Count);
                float rowW = contentRect.width - 36f;   // v0.47.41：预留滚动条宽度，避免右侧文字被滚动视口裁掉
                // v0.27.54 进度条基准：降序榜取第一名、最稳固榜取全榜最大失控（进度条语义=相对该榜最大值的占比）
                float maxMetric = ComputeMaxMetric();
                for (int i = 0; i < show; i++)
                {
                    RankEntry entry = _snapshot[i];
                    Actor actor = FindActor(entry.Id);
                    if (actor != null)
                    {
                        DrawRankRow(actor, entry.Id, i + 1, entry.Metric, rowW, maxMetric);
                    }
                }
                if (show == 0)
                {
                    DSGUIHelper.ColoredLabel(en ? "No cultivators yet." : UILocalization.Get("codex_no_awakened"), DSUITheme.SecondaryText, _fontSize - 1, FontStyle.Normal);
                }

                // 底部汇总行
                GUILayout.Space(8f);
                DSGUIHelper.Separator();
                GUILayout.Space(4f);
                GUILayout.BeginHorizontal();
                GUILayout.Space(8f);
                DSGUIHelper.ColoredLabel(
                    string.Format(UILocalization.Get("rank_total_fmt"), _snapshot.Count),
                    DSUITheme.SecondaryText, _fontSize - 1, FontStyle.Normal);
                GUILayout.FlexibleSpace();
                GUILayout.Space(8f);
                GUILayout.EndHorizontal();

                Code.UI.DSUIScroll.End();
                GUILayout.EndVertical();
            }
        }

        // ============================================================
        //  v0.47.0：排行榜 1 Hz 快照
        // ============================================================
        private struct RankEntry
        {
            public long Id;
            public float Metric;
            public float Power;
        }

        private readonly List<RankEntry> _snapshot = new List<RankEntry>(256);
        private float _snapshotAt = -999f;
        private int _snapshotSort = -1;

        private void EnsureRankSnapshot()
        {
            float now = Time.realtimeSinceStartup;
            if (now - _snapshotAt < 1f && _snapshotSort == _sortMode) return;
            _snapshotAt = now;
            _snapshotSort = _sortMode;
            _snapshot.Clear();
            try
            {
                // 活跃超能者列表本身是事件驱动维护的（觉醒/死亡时增删），不再全图扫描
                List<long> ids = AnnualTickManager.GetActiveCultivatorIds();
                if (ids == null) return;
                for (int i = 0; i < ids.Count; i++)
                {
                    long id = ids[i];
                    Actor actor = FindActor(id);
                    if (actor == null || !actor.isAlive()) continue;
                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier <= 0) continue;
                    float metric = ComputeMetricFor(actor, tier);
                    if (metric < 0f) continue;
                    _snapshot.Add(new RankEntry
                    {
                        Id = id,
                        Metric = metric,
                        Power = CalculatePower(actor, tier),
                    });
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[排行榜] 快照构建异常: " + e.Message); }

            bool ascending = _sortMode == 2;
            _snapshot.Sort((a, b) =>
            {
                int cmp = ascending ? a.Metric.CompareTo(b.Metric) : b.Metric.CompareTo(a.Metric);
                if (cmp != 0) return cmp;
                return b.Power.CompareTo(a.Power);   // 同值按战力降序兜底（不再在比较器里访问数据）
            });
        }

        private float ComputeMaxMetric()
        {
            if (_snapshot.Count == 0) return 1f;
            float max = _sortMode == 2 ? _snapshot[_snapshot.Count - 1].Metric : _snapshot[0].Metric;
            return max > 0f ? max : 1f;
        }

        /// <summary>v0.27.42：榜单维度页签（法典页签同款分段卡：选中金褐提亮+金色描边）</summary>
        private void DrawSortTabs()
        {
            string[] keys = new string[] { "rank_sort_power", "rank_sort_tier", "rank_sort_stable" };
            int count = keys.Length;
            float space = 2f;
            float totalW = _windowRect.width - 16f;
            float tabW = (totalW - (count - 1) * space) / count;
            float tabHeight = Mathf.Max(24f, _fontSize + 10f);

            GUILayout.BeginHorizontal();
            for (int i = 0; i < count; i++)
            {
                bool isActive = _sortMode == i;
                Rect tabRect = GUILayoutUtility.GetRect(tabW, tabHeight);

                Color tabBg = isActive ? new Color(0.31f, 0.29f, 0.23f, 1f) : new Color(0.15f, 0.16f, 0.20f, 1f);
                GUI.color = tabBg;
                GUI.DrawTexture(tabRect, Texture2D.whiteTexture);
                GUI.color = Color.white;
                if (isActive)
                {
                    GUI.color = DSUITheme.AccentGold;
                    GUI.DrawTexture(new Rect(tabRect.x, tabRect.y, tabRect.width, 2f), Texture2D.whiteTexture);
                    GUI.DrawTexture(new Rect(tabRect.x, tabRect.yMax - 2f, tabRect.width, 2f), Texture2D.whiteTexture);
                    GUI.color = Color.white;
                }

                GUIStyle ts = DSGUIStylePool.Label(_fontSize, isActive ? FontStyle.Bold : FontStyle.Normal, true, TextAnchor.MiddleCenter);
                GUI.color = isActive ? DSUITheme.TitleText : DSUITheme.BodyText;
                GUI.Label(tabRect, UILocalization.Get(keys[i]), ts);
                GUI.color = Color.white;

                if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && tabRect.Contains(Event.current.mousePosition))
                {
                    if (_sortMode != i)
                    {
                        _sortMode = i;
                        _scroll = Vector2.zero;
                    }
                    Event.current.Use();
                }

                if (i < count - 1) GUILayout.Space(space);
            }
            GUILayout.EndHorizontal();
        }

        /// <summary>v0.47.0：由调用方传入已取好的 tier，避免快照里重复读境界</summary>
        private float ComputeMetricFor(Actor actor, int tier)
        {
            if (actor == null || !actor.isAlive()) return -1f;
            switch (_sortMode)
            {
                case 1: // 境界榜
                    return tier;
                case 2: // 最稳固榜：失控越低越稳
                    return CultivationData.GetTurbulence(actor);
                default: // 综合战力
                    return CalculatePower(actor, tier);
            }
        }

        /// <summary>战力估算：境界基础 + 能量 + 失控惩罚（与法典面板口径一致）</summary>
        private static float CalculatePower(Actor actor, int tier)
        {
            float num = tier * 1000f;
            float qi = CultivationData.GetEnergy(actor);
            float turbulence = CultivationData.GetTurbulence(actor);
            return Mathf.Max(0f, num + qi - turbulence * 5f);
        }

        /// <summary>v0.27.54 风云融合：圆角卡片行——前三名专属彩色圆徽章+描边高亮（第1名加皇冠），4~10 名紧凑圆角卡，
        /// 右侧数值徽章 + 底部战力进度条（风云排行榜标志视觉，相对榜首归一占比）+ 第二行状态胶囊。</summary>
        private void DrawRankRow(Actor actor, long id, int rank, float metric, float rowW, float maxMetric)
        {
            bool en = UILocalization.CurrentLanguage == "en";
            int realmTier = CultivationData.GetRealmTier(actor);
            float qi = CultivationData.GetEnergy(actor);
            float turbulence = CultivationData.GetTurbulence(actor);
            bool selected = _selectedActorId == id;
            Color tierColor = DSUITheme.GetTierColor(realmTier);
            bool top3 = rank <= 3;

            // v0.47.45：行高改为**按样式真实行高测量**。
            // 原来用 _fontSize+8 估算，但 IMGUI 实际行高 = lineHeight（含行距），
            // 缩放后 contentRect 变小 → 行高算小 → 下一行覆盖上一行（用户看到的挤压裁剪）。
            GUIStyle nameStyle = DSGUIStylePool.Label(top3 ? _fontSize + 1 : _fontSize, FontStyle.Bold);
            GUIStyle tierStyle = DSGUIStylePool.Label(_fontSize - 2, FontStyle.Normal);
            GUIStyle subStyle = DSGUIStylePool.Label(_fontSize - 2, FontStyle.Bold, true, TextAnchor.MiddleCenter);
            GUIStyle ms = DSGUIStylePool.Label(_fontSize - 1, FontStyle.Bold, true, TextAnchor.MiddleCenter);
            float nameLineH = Mathf.Ceil(nameStyle.CalcSize(new GUIContent("Ag字")).y);
            float subLineH = Mathf.Ceil(subStyle.CalcSize(new GUIContent("Ag字")).y);
            float padTop = 6f;
            float padBottom = 9f;                    // 给底部进度条留位
            float padL = 8f;                         // 左边距
            float padR = 8f;                         // 右边距
            float badgeSize = top3 ? (nameLineH + 6f) : (nameLineH + 2f);
            float nameH = nameLineH;
            float subH = subLineH;
            float rowH = padTop + Mathf.Max(badgeSize, nameLineH) + 4f + subLineH + padBottom;

            Rect rowRect = GUILayoutUtility.GetRect(rowW, rowH, GUILayout.Width(rowW), GUILayout.Height(rowH));

            // 圆角卡片：外描边层 + 内底色层（前三名次专属配色描边，普通行深灰底细描边）
            Color border = selected
                ? DSUITheme.AccentGold
                : top3
                    ? (rank == 1 ? new Color(0.86f, 0.66f, 0.16f, 0.95f)
                        : rank == 2 ? new Color(0.72f, 0.73f, 0.78f, 0.95f)
                        : new Color(0.75f, 0.52f, 0.32f, 0.95f))
                    : new Color(0.10f, 0.10f, 0.14f, 0.75f);
            Color fill = selected
                ? DSUITheme.CardBgActive
                : top3
                    ? (rank == 1 ? new Color(0.31f, 0.27f, 0.15f, 1f)
                        : rank == 2 ? new Color(0.27f, 0.28f, 0.33f, 1f)
                        : new Color(0.29f, 0.25f, 0.20f, 1f))
                    : DSUITheme.CardBg;
            DrawRoundRect(rowRect, top3 ? 10f : 7f, fill, border, top3 ? 2f : 1f);

            // ===== 第一行：名次徽章/单位头像 + 名字（第1名戴皇冠）+ 右侧数值徽章 =====
            float y1 = rowRect.y + padTop;
            Rect badgeRect = new Rect(rowRect.x + padL, y1, badgeSize, badgeSize);
            DrawRankBadge(badgeRect, rank, top3, actor);

            float textX = badgeRect.xMax + (top3 ? 10f : 8f);
            // 自适应：数值徽章宽度按窗口宽度比例算，优先保证名字区域至少有 80px
            float nameMinW = 80f;
            float metricW = top3 ? 120f : 100f;
            float textW = rowW - padL - padR - badgeSize - 8f - metricW;
            if (textW < nameMinW)
            {
                // 名字区域不够，压缩数值徽章
                metricW = rowW - padL - padR - badgeSize - 8f - nameMinW;
                textW = nameMinW;
                if (metricW < 50f) metricW = 50f;   // 徽章最小 50px
            }
            GUI.color = selected ? DSUITheme.AccentGold : (top3 ? new Color(1f, 0.97f, 0.88f, 1f) : DSUITheme.BodyText);
            GUI.Label(new Rect(textX, y1, textW, nameH), FitText(nameStyle, actor.getName(), textW), nameStyle);   // v0.47.41：超长名字截断
            GUI.color = Color.white;

            // 第 1 名：名字右上方皇冠装饰（参考图前三专属头饰）
            if (rank == 1 && CrownTexture != null)
            {
                GUI.color = new Color(1f, 0.85f, 0.25f, 1f);
                GUI.DrawTexture(new Rect(badgeRect.x - 3f, rowRect.y - 7f, 26f, 20f), CrownTexture);   // v0.47.41：皇冠挂在徽章上方，不再压名字
                GUI.color = Color.white;
            }

            // 榜单维度数值（右侧圆角徽章，参考图数值徽章样式）
            string metricText = _sortMode switch
            {
                1 => UILocalization.GetTierName(realmTier),
                2 => UILocalization.Get("turbulence") + " " + turbulence.ToString("F0"),
                _ => (en ? "Power " : UILocalization.Get("codex_power")) + CalculatePower(actor, realmTier).ToString("F0"),
            };
            Vector2 msSize = ms.CalcSize(new GUIContent(metricText));
            float badgeW = Mathf.Max(metricW * 0.72f, msSize.x + 18f);
            float badgeH = nameH;
            Rect metricRect = new Rect(rowRect.xMax - padR - badgeW, y1 + (badgeSize - badgeH) / 2f, badgeW, badgeH);
            Color metricFill = _sortMode == 2
                ? (turbulence >= 70f ? new Color(0.72f, 0.24f, 0.22f, 0.88f)
                    : turbulence >= 50f ? new Color(0.70f, 0.48f, 0.15f, 0.88f)
                    : new Color(0.22f, 0.52f, 0.34f, 0.88f))
                : new Color(0.58f, 0.44f, 0.11f, 0.92f);
            Color metricColor = _sortMode == 2
                ? (turbulence >= 70f ? new Color(1f, 0.9f, 0.9f, 1f)
                    : turbulence >= 50f ? new Color(1f, 0.95f, 0.82f, 1f)
                    : new Color(1f, 1f, 1f, 1f))
                : new Color(1f, 0.97f, 0.86f, 1f);
            DrawRoundRect(metricRect, 5f, metricFill, new Color(0f, 0f, 0f, 0.35f), 1f);
            GUI.color = metricColor;
            GUI.Label(metricRect, metricText, ms);
            GUI.color = Color.white;

            // ===== 第二行：境界色条 + 境界名 + 能量/失控次信息 =====
            float y2 = y1 + nameH + (top3 ? 6f : 4f);
            GUI.color = tierColor;
            GUI.DrawTexture(new Rect(rowRect.x + padL + 2f, y2 + 2f, top3 ? 8f : 6f, subH - 4f), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.color = tierColor;
            GUI.Label(new Rect(rowRect.x + padL + 16f, y2, rowW * 0.40f, subH), UILocalization.GetTierName(realmTier), tierStyle);
            GUI.color = Color.white;

            // v0.27.54 风云融合：第二行副信息改为"状态胶囊"（风云排行榜趋势胶囊同款形态：圆角小底+白字）
            string sub = _sortMode == 0
                ? (en ? "Energy " : UILocalization.Get("qi")) + qi.ToString("F0") + " · " + (en ? "Corr. " : UILocalization.Get("turbulence")) + turbulence.ToString("F0")
                : _sortMode == 1
                    ? (en ? "Power " : UILocalization.Get("codex_power")) + CalculatePower(actor, realmTier).ToString("F0")
                    : (en ? "Turbulence " : UILocalization.Get("turbulence")) + turbulence.ToString("F0");
            if (!string.IsNullOrEmpty(sub))
            {
                // v0.47.41：胶囊宽度受"境界名右侧剩余空间"约束，超长就截断，避免被行/视口裁掉
                float tierW = tierStyle.CalcSize(new GUIContent(UILocalization.GetTierName(realmTier))).x;
                float capMaxW = rowRect.xMax - padR - (rowRect.x + padL + 16f + tierW + 8f) - 2f;
                if (capMaxW < 40f) capMaxW = 40f;
                string capText = FitText(subStyle, sub, capMaxW - 12f);
                Vector2 subSize = subStyle.CalcSize(new GUIContent(capText));
                float capH = subH;
                Rect capRect = new Rect(rowRect.xMax - padR - subSize.x - 12f, y2, subSize.x + 12f, capH);
                Color capFill = _sortMode == 2
                    ? (turbulence >= 70f ? new Color(0.72f, 0.24f, 0.22f, 0.92f)
                        : turbulence >= 50f ? new Color(0.70f, 0.48f, 0.15f, 0.92f)
                        : new Color(0.22f, 0.52f, 0.34f, 0.92f))
                    : new Color(0.16f, 0.20f, 0.26f, 0.92f);
                DrawRoundRect(capRect, capH / 2f, capFill, new Color(0f, 0f, 0f, 0.40f), 1f);
                GUI.color = Color.white;
                GUI.Label(capRect, capText, subStyle);
                GUI.color = Color.white;
            }

            // 点击整行打开单位面板
            Event current = Event.current;
            if (current != null && current.type == EventType.MouseDown && rowRect.Contains(current.mousePosition) && current.button == 0)
            {
                _selectedActorId = id;
                try
                {
                    if (actor != null && actor.isAlive())
                    {
                        ActionLibrary.openUnitWindow(actor);
                    }
                }
                catch (System.Exception e)
                {
                    Code.Core.DSDebug.Warning("[GeneCultivation] 排行榜打开单位面板失败: " + e.Message);
                }
                current.Use();
            }

            // v0.27.54 风云融合：底部战力进度条（风云排行榜标志视觉——相对榜首归一占比，细圆角条不遮内容）
            float ratio = maxMetric > 0f ? Mathf.Clamp(metric / maxMetric, 0.04f, 1f) : 0f;
            float barH = 4f;
            Rect barRect = new Rect(rowRect.x + padL + 2f, rowRect.yMax - barH - 2f, rowW - padL - padR - 4f, barH);
            Color barFill = _sortMode == 0
                ? new Color(0.86f, 0.66f, 0.16f, 0.9f)
                : _sortMode == 1
                    ? new Color(tierColor.r, tierColor.g, tierColor.b, 0.9f)
                    : (turbulence >= 70f ? new Color(0.72f, 0.24f, 0.22f, 0.9f)
                        : turbulence >= 50f ? new Color(0.70f, 0.48f, 0.15f, 0.9f)
                        : new Color(0.22f, 0.52f, 0.34f, 0.9f));
            DrawRoundRect(barRect, 2f, new Color(0.05f, 0.05f, 0.08f, 0.85f), new Color(0f, 0f, 0f, 0f), 0f);
            Rect fillRect = new Rect(barRect.x, barRect.y, Mathf.Max(6f, barRect.width * ratio), barH);
            DrawRoundRect(fillRect, 2f, barFill, new Color(0f, 0f, 0f, 0f), 0f);

            GUILayout.Space(6f);
        }
        /// <summary>v0.47.41：按可用宽度截断文本（加省略号），避免缩放后文字压到其它元素或被裁切</summary>
        private static string FitText(GUIStyle style, string text, float maxW)
        {
            if (string.IsNullOrEmpty(text) || style == null || maxW <= 4f) return text;
            if (style.CalcSize(new GUIContent(text)).x <= maxW) return text;
            const string ell = "…";
            int lo = 0, hi = text.Length;
            while (lo < hi)
            {
                int mid = (lo + hi + 1) / 2;
                if (style.CalcSize(new GUIContent(text.Substring(0, mid) + ell)).x <= maxW) lo = mid;
                else hi = mid - 1;
            }
            return lo <= 0 ? ell : text.Substring(0, lo) + ell;
        }

        /// <summary>v0.27.51：圆形名次徽章（金/银/铜专属彩徽 + 黑色描边 + 高光），4~10 名灰色小圆徽</summary>
        private void DrawRankBadge(Rect badgeRect, int rank, bool top3, Actor actor)
        {
            // 前三名：画单位头像 + 金/银/铜描边
            if (top3 && actor != null && actor.asset != null)
            {
                Color borderColor = rank switch
                {
                    1 => new Color(0.86f, 0.66f, 0.16f, 1f),   // 金
                    2 => new Color(0.70f, 0.72f, 0.78f, 1f),   // 银
                    3 => new Color(0.72f, 0.50f, 0.32f, 1f),   // 铜
                    _ => Color.gray,
                };

                // 外描边圆
                DrawCircle(badgeRect, borderColor);
                // 内头像圆
                Rect inner = new Rect(badgeRect.x + 2f, badgeRect.y + 2f, badgeRect.width - 4f, badgeRect.height - 4f);
                DrawCircle(inner, new Color(0.2f, 0.2f, 0.25f, 1f));

                // 画单位头像（Sprite → Texture）
                try
                {
                    Sprite icon = actor.asset.getSpriteIcon();
                    if (icon != null && icon.texture != null)
                    {
                        // 裁剪成圆形显示
                        GUI.DrawTextureWithTexCoords(inner, icon.texture, new Rect(0, 0, 1, 1));
                    }
                }
                catch { }

                // 顶部弧形高光
                float hw = badgeRect.width * 0.56f;
                Rect gloss = new Rect(badgeRect.x + (badgeRect.width - hw) / 2f, badgeRect.y + 3f, hw, badgeRect.height * 0.28f);
                GUI.color = new Color(1f, 1f, 1f, 0.28f);
                GUI.DrawTexture(gloss, CircleTexture);
                GUI.color = Color.white;
                return;
            }

            // 普通行：画数字徽章
            Color c = rank switch
            {
                1 => new Color(0.86f, 0.66f, 0.16f, 1f),
                2 => new Color(0.70f, 0.72f, 0.78f, 1f),
                3 => new Color(0.72f, 0.50f, 0.32f, 1f),
                _ => new Color(0.28f, 0.31f, 0.36f, 1f),
            };
            // 外黑描边 + 内彩底（圆）
            DrawCircle(badgeRect, new Color(0f, 0f, 0f, 0.45f));
            Rect inner2 = new Rect(badgeRect.x + 2f, badgeRect.y + 2f, badgeRect.width - 4f, badgeRect.height - 4f);
            DrawCircle(inner2, c);
            GUIStyle bs = DSGUIStylePool.Label(top3 ? _fontSize + 1 : _fontSize - 1, FontStyle.Bold, true, TextAnchor.MiddleCenter);
            GUI.color = new Color(1f, 0.99f, 0.94f, 1f);
            GUI.Label(badgeRect, "#" + rank, bs);
            GUI.color = Color.white;
        }

        private static Actor FindActor(long id)
        {
            return SystemManagerExtensions.FindActorById(id);
        }

        // ===== v0.27.51 程序化纹理工具（圆角矩形缓存 / 圆形模板 / 皇冠装饰） =====
        public static Texture2D CircleTexture => _circleTex ?? (_circleTex = MakeRoundRect(64, 64, 32f));

        private static Texture2D GetRoundRect(int w, int h, int r)
        {
            var key = new System.ValueTuple<int, int, int>(w, h, r);
            Texture2D t;
            if (!_rrCache.TryGetValue(key, out t) || t == null)
            {
                // v0.47.5：缓存上限——拖拽改窗口尺寸时每变 1px 就会新建两张纹理，原来 _rrCache 只增不减
                if (_rrCache.Count >= 96) _rrCache.Clear();
                t = MakeRoundRect(w, h, r);
                _rrCache[key] = t;
            }
            return t;
        }

        private void DrawRoundRect(Rect rect, float radius, Color fill, Color border, float borderW)
        {
            // v0.47.5：尺寸量化到 8px 网格再取缓存纹理（绘制时拉伸到真实 rect）。
            // 原来按 1px 精度生成纹理，拖拽窗口/不同行高会产生大量近似尺寸的纹理。
            int w = Mathf.Max(8, ((int)rect.width / 8) * 8);
            int h = Mathf.Max(8, ((int)rect.height / 8) * 8);
            int r = Mathf.Max(1, (int)Mathf.Min(radius, Mathf.Min(w, h) * 0.5f));
            // 描边层（外）
            GUI.color = border;
            GUI.DrawTexture(rect, GetRoundRect(w, h, r));
            // 底色层（内缩 borderW）
            float inset = Mathf.Max(1f, borderW);
            int iw = Mathf.Max(8, (((int)(w - inset * 2f)) / 8) * 8);
            int ih = Mathf.Max(8, (((int)(h - inset * 2f)) / 8) * 8);
            int ir = Mathf.Max(1, (int)(r - inset));
            GUI.color = fill;
            GUI.DrawTexture(new Rect(rect.x + inset, rect.y + inset, rect.width - inset * 2f, rect.height - inset * 2f),
                GetRoundRect(iw, ih, ir));
            GUI.color = Color.white;
        }

        private void DrawCircle(Rect rect, Color c)
        {
            GUI.color = c;
            GUI.DrawTexture(rect, CircleTexture);
            GUI.color = Color.white;
        }

        private static Texture2D MakeRoundRect(int w, int h, float radius)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color[] px = new Color[w * h];
            float rr = Mathf.Min(radius, Mathf.Min(w, h) * 0.5f);
            float xr = w - rr - 1f, yr = h - rr - 1f;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float a = 1f;
                    if (x < rr && y < rr) a = rr - Mathf.Sqrt((rr - x) * (rr - x) + (rr - y) * (rr - y));
                    else if (x > xr && y < rr) a = rr - Mathf.Sqrt((x - xr) * (x - xr) + (rr - y) * (rr - y));
                    else if (x < rr && y > yr) a = rr - Mathf.Sqrt((rr - x) * (rr - x) + (y - yr) * (y - yr));
                    else if (x > xr && y > yr) a = rr - Mathf.Sqrt((x - xr) * (x - xr) + (y - yr) * (y - yr));
                    px[y * w + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(a + 0.5f));
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            tex.wrapMode = TextureWrapMode.Clamp;
            return tex;
        }

        private static Texture2D MakeCrown()
        {
            int w = 32, h = 26;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color[] px = new Color[w * h];
            Color gold = new Color(1f, 0.85f, 0.30f, 1f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float fx = x + 0.5f, fy = y + 0.5f;
                    bool inside = PointInTri(fx, fy, 7f, 3f, 1f, 17f, 13f, 17f)
                        || PointInTri(fx, fy, 16f, 0f, 10f, 17f, 22f, 17f)
                        || PointInTri(fx, fy, 25f, 3f, 19f, 17f, 31f, 17f)
                        || (y >= 18 && y <= 25)
                        || (x >= 0 && x <= 3 && y >= 12 && y <= 17)
                        || (x >= 28 && x <= 31 && y >= 12 && y <= 17);
                    px[y * w + x] = inside ? gold : new Color(0f, 0f, 0f, 0f);
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            tex.wrapMode = TextureWrapMode.Clamp;
            return tex;
        }

        private static bool PointInTri(float px, float py, float ax, float ay, float bx, float by, float cx, float cy)
        {
            float d1 = (px - bx) * (ay - by) - (ax - bx) * (py - by);
            float d2 = (px - cx) * (by - cy) - (bx - cx) * (py - cy);
            float d3 = (px - ax) * (cy - ay) - (cx - ax) * (py - ay);
            bool hasNeg = (d1 < 0f) || (d2 < 0f) || (d3 < 0f);
            bool hasPos = (d1 > 0f) || (d2 > 0f) || (d3 > 0f);
            return !(hasNeg && hasPos);
        }
    }
}
