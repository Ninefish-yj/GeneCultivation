// ============================================================
// 超能排行榜独立窗口（v0.27.42 主流排行榜设计 + 世界盒子风格适配）
// 从法典「修者」页签抽出，作为神力栏独立按钮入口
// 设计：顶部排行页签（综合战力/境界/最稳固）+ 前三名金银铜大徽章高亮行 + 4~10 名紧凑行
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
        private float _lastRescanTime;

        // v0.27.42：排行页签 0=综合战力 1=境界 2=最稳固（失控最低）
        private int _sortMode = 0;

        private const float MIN_WINDOW_W = 360f;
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
            float titleTextH = Code.UI.DSUIText.Height(title, titleStyle, _windowRect.width - 60f);
            float titleBarH = Mathf.Max(28f, titleTextH + 12f);
            Rect titleRect = new Rect(_windowRect.x, _windowRect.y, _windowRect.width, titleBarH);
            Rect closeRect = new Rect(_windowRect.xMax - Mathf.Max(40f, titleBarH + 12f), _windowRect.y + 1f, Mathf.Max(38f, titleBarH - 4f), titleBarH - 2f);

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
            GUI.color = DSUITheme.TitleText;
            Code.UI.DSUIText.Draw(new Rect(titleRect.x + 12f, titleRect.y + 6f, titleRect.width - 60f, titleTextH), title, titleStyle);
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
            if (Time.realtimeSinceStartup - _lastRescanTime > 1f)
            {
                _lastRescanTime = Time.realtimeSinceStartup;
                AnnualTickManager.RebuildActiveList();
            }
            _fontSize = Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(contentRect.width / 55f, contentRect.height / 42f)), 11, 18);

            using (DSGUISkinInjector.Inject(_fontSize))
            {
                GUILayout.BeginVertical();
                // 排行页签（主流排行榜设计：可切换榜单维度）
                DrawSortTabs();
                GUILayout.Space(6f);
                _scroll = DSTouchScroll.Handle(
                    Code.UI.DSUIScroll.Begin(_scroll, GUILayout.Height(Mathf.Max(120f, contentRect.height - 58f))),
                    new Rect(contentRect.x, contentRect.y + 58f, contentRect.width, Mathf.Max(80f, contentRect.height - 58f)));

                List<long> activeIds = GetActiveIds();
                bool en = UILocalization.CurrentLanguage == "en";
                List<KeyValuePair<long, float>> ranked = new List<KeyValuePair<long, float>>();
                foreach (long id in activeIds)
                {
                    Actor actor = FindActor(id);
                    if (actor != null)
                    {
                        float metric = ComputeMetric(actor);
                        if (metric >= 0f) ranked.Add(new KeyValuePair<long, float>(id, metric));
                    }
                }
                // 综合/境界：降序；最稳固（失控最低）：升序
                bool ascending = _sortMode == 2;
                ranked.Sort((a, b) =>
                {
                    int cmp = ascending ? a.Value.CompareTo(b.Value) : b.Value.CompareTo(a.Value);
                    if (cmp != 0) return cmp;
                    // 同值按战力降序兜底（境界榜内同阶按战力排，综合榜几乎不会同值）
                    Actor aa = FindActor(a.Key);
                    Actor bb = FindActor(b.Key);
                    if (aa == null || bb == null) return 0;
                    return CalculatePower(bb, CultivationData.GetRealmTier(bb)).CompareTo(CalculatePower(aa, CultivationData.GetRealmTier(aa)));
                });

                int show = Mathf.Min(10, ranked.Count);
                for (int i = 0; i < show; i++)
                {
                    Actor actor = FindActor(ranked[i].Key);
                    if (actor != null)
                    {
                        DrawRankRow(actor, ranked[i].Key, i + 1, ranked[i].Value);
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
                    string.Format(UILocalization.Get("rank_total_fmt"), ranked.Count),
                    DSUITheme.SecondaryText, _fontSize - 1, FontStyle.Normal);
                GUILayout.FlexibleSpace();
                GUILayout.Space(8f);
                GUILayout.EndHorizontal();

                Code.UI.DSUIScroll.End();
                GUILayout.EndVertical();
            }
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

        /// <summary>按当前榜单维度取值；无效单位返回 -1（不进榜）</summary>
        private float ComputeMetric(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return -1f;
            switch (_sortMode)
            {
                case 1: // 境界榜
                    return CultivationData.GetRealmTier(actor);
                case 2: // 最稳固榜：失控越低越稳
                    return CultivationData.GetTurbulence(actor);
                default: // 综合战力
                    return CalculatePower(actor, CultivationData.GetRealmTier(actor));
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

        /// <summary>v0.27.42：主流排行榜行式——前三名金银铜大徽章高亮，4~10 名紧凑行</summary>
        private void DrawRankRow(Actor actor, long id, int rank, float metric)
        {
            bool en = UILocalization.CurrentLanguage == "en";
            int realmTier = CultivationData.GetRealmTier(actor);
            float qi = CultivationData.GetEnergy(actor);
            float turbulence = CultivationData.GetTurbulence(actor);
            bool selected = _selectedActorId == id;
            Color tierColor = DSUITheme.GetTierColor(realmTier);
            bool top3 = rank <= 3;

            // 前三：金褐高亮卡片；4~10：普通卡片
            Color bgColor = GUI.backgroundColor;
            GUI.backgroundColor = selected ? DSUITheme.CardBgActive : (top3 ? new Color(0.24f, 0.22f, 0.17f, 1f) : DSUITheme.CardBg);
            GUILayout.BeginVertical(GUILayout.ExpandWidth(true));
            GUI.backgroundColor = bgColor;

            GUILayout.Space(top3 ? 10f : 6f);
            GUILayout.BeginHorizontal();
            GUILayout.Space(8f);

            // 名次徽章：金/银/铜/灰 方角徽章，内嵌 #N（世界盒子风格色块）
            DrawRankBadge(rank, top3);

            GUILayout.Space(10f);

            // 名字（前三加粗加色）
            GUIStyle nameStyle = DSGUIStylePool.Label(top3 ? _fontSize + 1 : _fontSize, FontStyle.Bold);
            GUI.color = selected ? DSUITheme.AccentGold : (top3 ? DSUITheme.TitleText : DSUITheme.BodyText);
            GUILayout.Label(actor.getName(), nameStyle, GUILayout.MinWidth(60f), GUILayout.ExpandWidth(true));
            GUI.color = Color.white;

            // 榜单维度数值（右对齐）
            string metricText = _sortMode switch
            {
                1 => UILocalization.GetTierName(realmTier) + " · " + string.Format(UILocalization.Get("realm_tier_fmt"), realmTier),
                2 => UILocalization.Get("turbulence") + " " + turbulence.ToString("F0"),
                _ => (en ? "Power " : UILocalization.Get("codex_power")) + CalculatePower(actor, realmTier).ToString("F0"),
            };
            Color metricColor = _sortMode == 2
                ? (turbulence >= 70f ? DSUITheme.DangerRed : (turbulence >= 50f ? DSUITheme.WarningOrange : DSUITheme.SuccessGreen))
                : new Color(1f, 0.9f, 0.55f);
            DSGUIHelper.ColoredLabel(metricText, metricColor, _fontSize - 1, FontStyle.Bold);
            GUILayout.Space(8f);
            GUILayout.EndHorizontal();

            // 第二行：境界色条 + 境界名（前三显示，紧凑行也保留——世界盒子信息密度风格）
            GUILayout.BeginHorizontal();
            GUILayout.Space(8f + 34f + 10f);
            GUIStyle tierStyle = DSGUIStylePool.Label(_fontSize - 2, FontStyle.Normal);
            GUI.color = tierColor;
            GUILayout.Label(UILocalization.GetTierName(realmTier), tierStyle);
            GUI.color = Color.white;
            GUILayout.FlexibleSpace();
            if (_sortMode == 0)
            {
                DSGUIHelper.ColoredLabel((en ? "Energy " : UILocalization.Get("qi")) + qi.ToString("F0"), DSUITheme.SecondaryText, _fontSize - 2, FontStyle.Normal);
                GUILayout.Space(8f);
                DSGUIHelper.ColoredLabel((en ? "Corr. " : UILocalization.Get("turbulence")) + turbulence.ToString("F0"), turbulence >= 70f ? DSUITheme.DangerRed : DSUITheme.SecondaryText, _fontSize - 2, FontStyle.Normal);
                GUILayout.Space(8f);
            }
            else if (_sortMode == 1)
            {
                DSGUIHelper.ColoredLabel((en ? "Power " : UILocalization.Get("codex_power")) + CalculatePower(actor, realmTier).ToString("F0"), DSUITheme.SecondaryText, _fontSize - 2, FontStyle.Normal);
                GUILayout.Space(8f);
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(top3 ? 8f : 5f);
            GUILayout.EndVertical();

            // 行分隔线（4~10 名之间；前三后留白更大气）
            if (!top3)
            {
                Rect sepRect = GUILayoutUtility.GetLastRect();
                GUI.color = DSUITheme.Separator;
                GUI.DrawTexture(new Rect(sepRect.x + 8f, sepRect.yMax, sepRect.width - 16f, 1f), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }

            // 点击整行打开单位面板
            Rect lastRect = GUILayoutUtility.GetLastRect();
            Event current = Event.current;
            if (current != null && current.type == EventType.MouseDown && lastRect.Contains(current.mousePosition) && current.button == 0)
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
        }

        /// <summary>方角名次徽章（世界盒子像素风格色块）</summary>
        private void DrawRankBadge(int rank, bool top3)
        {
            Color badgeColor = rank switch
            {
                1 => new Color(0.86f, 0.66f, 0.16f, 1f),   // 金
                2 => new Color(0.72f, 0.73f, 0.78f, 1f),   // 银
                3 => new Color(0.75f, 0.52f, 0.32f, 1f),   // 铜
                _ => new Color(0.36f, 0.38f, 0.42f, 1f),   // 灰
            };
            float badgeW = top3 ? 40f : 32f;
            float badgeH = top3 ? 40f : 28f;
            Rect badgeRect = GUILayoutUtility.GetRect(badgeW, badgeH, GUILayout.Width(badgeW), GUILayout.Height(badgeH));
            GUI.color = badgeColor;
            GUI.DrawTexture(badgeRect, Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUIStyle badgeStyle = DSGUIStylePool.Label(top3 ? _fontSize + 1 : _fontSize - 1, FontStyle.Bold, true, TextAnchor.MiddleCenter);
            GUI.color = new Color(1f, 0.98f, 0.92f, 1f);
            GUI.Label(badgeRect, "#" + rank, badgeStyle);
            GUI.color = Color.white;
        }

        private static List<long> GetActiveIds()
        {
            var field = typeof(AnnualTickManager).GetField("_activeCultivatorIds",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            return field != null ? (field.GetValue(null) as List<long>) ?? new List<long>() : new List<long>();
        }

        private static Actor FindActor(long id)
        {
            return SystemManagerExtensions.FindActorById(id);
        }
    }
}
