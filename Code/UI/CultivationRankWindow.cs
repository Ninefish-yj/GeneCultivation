// ============================================================
// 超能排行榜独立窗口（v0.27.41）
// 从法典「修者」页签抽出，作为神力栏独立按钮入口
// 样式与法典面板一致：可拖动、关闭按钮、触屏滚动、点击卡片打开单位面板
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
        private Rect _windowRect = new Rect(140f, 90f, 460f, 540f);
        private Vector2 _scroll;
        private bool _isDragging;
        private Vector2 _dragStartMouse;
        private Vector2 _dragStartWindowPos;
        private int _fontSize = 13;
        private long _selectedActorId = -1L;
        private float _lastRescanTime;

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

            // 与法典面板错开：排行榜打开时若法典面板可见，保持在法典之上方不重叠（各自独立可拖）
            Event current = Event.current;
            bool hovered = current != null && _windowRect.Contains(current.mousePosition);
            MouseOverlayBlocker.UpdateBlockArea(_windowRect, hovered);

            // 窗口尺寸保护
            _windowRect.width = Mathf.Min(Mathf.Max(_windowRect.width, MIN_WINDOW_W), Screen.width - 40f);
            _windowRect.height = Mathf.Min(Mathf.Max(_windowRect.height, MIN_WINDOW_H), Screen.height - 40f);

            // 标题栏
            GUIStyle titleStyle = DSGUIStylePool.Label(15, FontStyle.Bold);
            string title = UILocalization.Get("rank_window_title");
            float titleTextH = Code.UI.DSUIText.Height(title, titleStyle, _windowRect.width - 60f);
            float titleBarH = Mathf.Max(28f, titleTextH + 12f);
            Rect titleRect = new Rect(_windowRect.x, _windowRect.y, _windowRect.width, titleBarH);
            Rect closeRect = new Rect(_windowRect.xMax - Mathf.Max(40f, titleBarH + 12f), _windowRect.y + 1f, Mathf.Max(38f, titleBarH - 4f), titleBarH - 2f);

            // 拖动（绘制前处理，不影响控件）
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

            // 背景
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

            // 内容区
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

            // 输入阻塞（与法典面板一致）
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
            // 每秒重建活跃列表
            if (Time.realtimeSinceStartup - _lastRescanTime > 1f)
            {
                _lastRescanTime = Time.realtimeSinceStartup;
                AnnualTickManager.RebuildActiveList();
            }
            _fontSize = Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(contentRect.width / 55f, contentRect.height / 42f)), 11, 18);

            using (DSGUISkinInjector.Inject(_fontSize))
            {
                GUILayout.BeginVertical();
                DSGUIHelper.Title(UILocalization.Get("rank_window_subtitle"), _fontSize + 2);
                DSGUIHelper.Separator();
                _scroll = DSTouchScroll.Handle(
                    Code.UI.DSUIScroll.Begin(_scroll, GUILayout.Height(Mathf.Max(120f, contentRect.height - 46f))),
                    new Rect(contentRect.x, contentRect.y + 46f, contentRect.width, Mathf.Max(80f, contentRect.height - 46f)));

                List<long> activeIds = GetActiveIds();
                bool en = UILocalization.CurrentLanguage == "en";
                List<KeyValuePair<long, float>> ranked = new List<KeyValuePair<long, float>>();
                foreach (long id in activeIds)
                {
                    Actor actor = FindActor(id);
                    if (actor != null)
                    {
                        ranked.Add(new KeyValuePair<long, float>(id, CalculatePower(actor, CultivationData.GetRealmTier(actor))));
                    }
                }
                ranked.Sort((KeyValuePair<long, float> a, KeyValuePair<long, float> b) => b.Value.CompareTo(a.Value));
                int show = Mathf.Min(10, ranked.Count);
                for (int i = 0; i < show; i++)
                {
                    Actor actor = FindActor(ranked[i].Key);
                    if (actor != null)
                    {
                        DrawCultivatorCard(actor, ranked[i].Key, i + 1, ranked[i].Value);
                    }
                }
                if (show == 0)
                {
                    DSGUIHelper.ColoredLabel(en ? "No cultivators yet." : UILocalization.Get("codex_no_awakened"), DSUITheme.SecondaryText, _fontSize - 1, FontStyle.Normal);
                }

                Code.UI.DSUIScroll.End();
                GUILayout.EndVertical();
            }
        }

        /// <summary>战力估算：境界基础 + 能量 + 失控惩罚（与法典面板口径一致）</summary>
        private static float CalculatePower(Actor actor, int tier)
        {
            float num = tier * 1000f;
            float qi = CultivationData.GetEnergy(actor);
            float num2 = qi * 1f;
            float turbulence = CultivationData.GetTurbulence(actor);
            float num3 = turbulence * 5f;
            return Mathf.Max(0f, num + num2 - num3);
        }

        private void DrawCultivatorCard(Actor actor, long id, int rank = 0, float power = 0f)
        {
            bool en = UILocalization.CurrentLanguage == "en";
            int realmTier = CultivationData.GetRealmTier(actor);
            float qi = CultivationData.GetEnergy(actor);
            float turbulence = CultivationData.GetTurbulence(actor);
            float qiThreshold = RealmJudge.GetQiThreshold(realmTier + 1);
            bool selected = _selectedActorId == id;
            Color tierColor = DSUITheme.GetTierColor(realmTier);
            Color bgColor = GUI.backgroundColor;
            GUI.backgroundColor = selected ? DSUITheme.CardBgActive : DSUITheme.CardBg;
            GUILayout.BeginVertical(GUILayout.ExpandWidth(true));
            GUI.backgroundColor = bgColor;
            GUILayout.Space(12f);
            GUILayout.BeginHorizontal();

            string rankColor = rank switch
            {
                1 => "#FFD700",
                2 => "#C0C0C0",
                3 => "#CD7F32",
                _ => "#8A8490",
            };
            string rankText = rank > 0 ? $"<color={rankColor}>#{rank}</color>  " : "";
            GUIStyle labelStyle = DSGUIStylePool.Label(_fontSize, FontStyle.Normal, true);
            bool rich = GUI.skin.label.richText;
            GUI.skin.label.richText = true;
            GUILayout.Label(rankText, labelStyle, GUILayout.MinWidth(40f), GUILayout.ExpandWidth(true));
            GUI.skin.label.richText = rich;

            GUI.color = tierColor;
            GUILayout.Box("", GUILayout.Width(4f), GUILayout.Height(_fontSize + 8));
            GUI.color = Color.white;
            GUILayout.Space(12f);
            DSGUIHelper.ColoredLabel(actor.getName(), selected ? DSUITheme.AccentGold : DSUITheme.BodyText, _fontSize, FontStyle.Bold);
            GUILayout.FlexibleSpace();
            if (power > 0f)
            {
                DSGUIHelper.ColoredLabel((en ? "Power " : UILocalization.Get("codex_power")) + power.ToString("F0"), new Color(1f, 0.9f, 0.55f), _fontSize - 1, FontStyle.Bold);
                GUILayout.Space(12f);
            }
            DSGUIHelper.ColoredLabel(string.Format(UILocalization.Get("realm_tier_fmt"), realmTier), tierColor, _fontSize - 1, FontStyle.Bold);
            GUILayout.Space(12f);
            GUILayout.EndHorizontal();

            // 境界名
            GUILayout.BeginHorizontal();
            GUILayout.Space(12f);
            DSGUIHelper.ColoredLabel(UILocalization.GetTierName(realmTier), DSUITheme.SecondaryText, _fontSize - 2, FontStyle.Normal);
            GUILayout.Space(12f);
            GUILayout.EndHorizontal();

            // 能量条
            GUILayout.BeginHorizontal();
            GUILayout.Space(12f);
            DSGUIHelper.ColoredLabel(UILocalization.Get("qi"), DSUITheme.SecondaryText, _fontSize - 3, FontStyle.Normal, GUILayout.Width(50f));
            Rect barRect = GUILayoutUtility.GetRect(0f, 6f, GUILayout.ExpandWidth(true));
            GUI.color = DSUITheme.PanelBg;
            GUI.DrawTexture(barRect, Texture2D.whiteTexture);
            float qiFill = Mathf.Clamp01(qi / Mathf.Max(1f, qiThreshold));
            GUI.color = DSUITheme.EnergyColor;
            GUI.DrawTexture(new Rect(barRect.x, barRect.y, barRect.width * qiFill, barRect.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUILayout.Space(12f);
            GUILayout.EndHorizontal();

            // 失控条
            GUILayout.BeginHorizontal();
            GUILayout.Space(12f);
            DSGUIHelper.ColoredLabel(UILocalization.Get("turbulence"), DSUITheme.SecondaryText, _fontSize - 3, FontStyle.Normal, GUILayout.Width(50f));
            Rect turbRect = GUILayoutUtility.GetRect(0f, 6f, GUILayout.ExpandWidth(true));
            GUI.color = DSUITheme.PanelBg;
            GUI.DrawTexture(turbRect, Texture2D.whiteTexture);
            float turbFill = Mathf.Clamp01(turbulence / 100f);
            GUI.color = turbulence >= 70f ? Color.red : (turbulence >= 50f ? Color.yellow : Color.green);
            GUI.DrawTexture(new Rect(turbRect.x, turbRect.y, turbRect.width * turbFill, turbRect.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUILayout.Space(12f);
            GUILayout.EndHorizontal();

            GUILayout.Space(12f);
            GUILayout.EndVertical();

            // 点击打开单位面板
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
            GUILayout.Space(12f);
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
