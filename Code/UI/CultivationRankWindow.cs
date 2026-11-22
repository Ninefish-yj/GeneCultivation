// ============================================================
// 超能排行榜独立窗口（v0.59.12 星空主页风重构）
// 参考用户提供的星空紫主页设计：深紫星空背景 + 发光星座线 + 艺术字大标题
//   + 左侧竖排页签导航（序号+中文+英文）+ 左上单位信息栏 + 右上榜单汇总栏
//   + 紫调半透明发光卡片行。功能全部保留：3 维度排序（综合战力/境界/最稳固）、
//   前 10 名、前三名彩色圆徽章+皇冠、点击行打开单位面板、可拖动/关闭/触屏滚动。
// 数据层（快照/排序/战力/境界读取）与原实现一致，仅重写绘制层。
// 配色走局部 StarTheme 色板，不污染全局 DSUITheme（对齐 AbilityTreeWindow.Theme 范式）。
// 所有纹理（星空背景/圆角矩形/圆/皇冠）均为程序化生成并缓存，无外部素材依赖。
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
        // IMGUI 窗口固定 ID（与 DebugPanel 0xD5C5 区分，避免窗口互相抢占拖拽焦点）
        private const int WindowId = 0xD5C6;
        // v0.59.12：放大容纳左侧竖排页签 + 右侧列表
        private Rect _windowRect = new Rect(120f, 80f, 620f, 580f);
        private Vector2 _scroll;
        private bool _isDragging;
        private Vector2 _dragStartMouse;
        private Vector2 _dragStartWindowPos;
        private int _fontSize = 13;
        private long _selectedActorId = -1L;

        // v0.27.42：排行页签 0=综合战力 1=境界 2=最稳固（失控最低）
        private int _sortMode = 0;

        // v0.59.12：程序化纹理缓存
        private static readonly Dictionary<System.ValueTuple<int, int, int>, Texture2D> _rrCache =
            new Dictionary<System.ValueTuple<int, int, int>, Texture2D>();
        private static Texture2D _circleTex;
        private static Texture2D _crownTex;
        private static Texture2D _starfieldTex;
        private static Font _artFont;
        private static bool _artFontTried;

        public static Texture2D CrownTexture => _crownTex ?? (_crownTex = MakeCrown());

        // ============================================================
        //  v0.59.12 局部星空色板（不污染全局 DSUITheme）
        // ============================================================
        private static class StarTheme
        {
            public static readonly Color BgTop    = new Color(0.110f, 0.075f, 0.210f, 1f); // 深紫顶
            public static readonly Color BgBottom = new Color(0.045f, 0.035f, 0.090f, 1f); // 近黑紫底
            public static readonly Color Panel    = new Color(0.120f, 0.095f, 0.215f, 0.82f); // 卡片底
            public static readonly Color PanelTop = new Color(0.145f, 0.115f, 0.260f, 0.85f);
            public static readonly Color Border   = new Color(0.460f, 0.360f, 0.760f, 0.55f); // 紫蓝描边
            public static readonly Color BorderGlow = new Color(0.720f, 0.600f, 1.000f, 0.85f); // 选中发光
            public static readonly Color Accent   = new Color(0.780f, 0.660f, 1.000f, 1f); // 淡紫强调
            public static readonly Color Title    = new Color(0.930f, 0.910f, 1.000f, 1f); // 银白
            public static readonly Color TitleDim = new Color(0.620f, 0.560f, 0.820f, 1f); // 英文副标题
            public static readonly Color Body     = new Color(0.820f, 0.800f, 0.900f, 1f);
            public static readonly Color Dim      = new Color(0.500f, 0.460f, 0.680f, 1f);
            public static readonly Color Star     = new Color(1f, 1f, 1f, 0.85f);
            public static readonly Color Constellation = new Color(0.650f, 0.550f, 0.950f, 0.35f);
        }

        private struct RankEntry { public long Id; public float Metric; public float Power; }
        private readonly List<RankEntry> _snapshot = new List<RankEntry>();
        private float _snapshotTime = -999f;

        // 主入口：神力栏按钮调用
        public static void Toggle() { if (Instance._visible) Instance.Close(); else Instance.Show(); }
        public static void ShowWindow() { Instance.Show(); }
        public void Show() { _visible = true; RebuildSnapshot(); }
        public void Close() { _visible = false; _selectedActorId = -1L; }
        public bool IsVisible() { return _visible; }

        public void OnGUI()
        {
            if (!_visible) return;
            GUI.color = Color.white;
            _windowRect = GUI.Window(WindowId, _windowRect, DrawWindow, "");
        }

        private void DrawWindow(int id)
        {
            EnsureFresh();

            // 1) 星空背景（整个窗口）
            DrawStarfield();

            // 2) 顶部标题栏：左侧拖动区 + 右侧关闭按钮（绝对坐标）
            DrawTitleBar();

            // 3) 艺术字大标题（居中，y36-82）
            DrawArtTitle();

            // 4) 左上单位信息栏 + 右上榜单汇总栏（y86-120 同一行）
            DrawInfoAndSummaryRow();

            // 5) 主体区：左侧竖排页签 + 右侧滚动列表
            GUILayout.BeginArea(new Rect(12f, 124f, _windowRect.width - 24f, _windowRect.height - 136f));
            GUILayout.BeginHorizontal();

            DrawVerticalTabs();

            GUILayout.Space(12f);

            _scroll = GUILayout.BeginScrollView(_scroll, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            float maxMetric = ComputeMaxMetric();
            float rowW = _windowRect.width - 24f - 124f - 12f - 16f - 18f; // 页签宽+间距+边距-滚动条
            for (int i = 0; i < _snapshot.Count; i++)
            {
                var e = _snapshot[i];
                Actor actor = FindActor(e.Id);
                if (actor == null || !actor.isAlive()) continue;
                DrawRankRow(actor, e.Id, i + 1, e.Metric, rowW, maxMetric);
            }
            DrawSummaryRow(rowW, maxMetric);
            GUILayout.EndScrollView();

            GUILayout.EndHorizontal();
            GUILayout.EndArea();

            GUI.DragWindow(new Rect(0f, 0f, _windowRect.width, 36f));
        }

        // ==================== 绘制：背景 / 标题栏 / 艺术字 ====================

        private void DrawStarfield()
        {
            Texture2D tex = StarfieldTexture();
            if (tex != null)
            {
                // 垂直渐变底
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect(0f, 0f, _windowRect.width, _windowRect.height), tex, ScaleMode.StretchToFill);
            }
            else
            {
                // 回退纯色
                GUI.color = StarTheme.BgBottom;
                GUI.DrawTexture(new Rect(0f, 0f, _windowRect.width, _windowRect.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }
            // 顶部柔光
            GUI.color = new Color(StarTheme.Accent.r, StarTheme.Accent.g, StarTheme.Accent.b, 0.06f);
            GUI.DrawTexture(new Rect(0f, 0f, _windowRect.width, 120f), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        private void DrawTitleBar()
        {
            Rect bar = new Rect(0f, 0f, _windowRect.width, 36f);
            GUI.color = new Color(StarTheme.BgTop.r, StarTheme.BgTop.g, StarTheme.BgTop.b, 0.65f);
            GUI.DrawTexture(bar, Texture2D.whiteTexture);
            GUI.color = StarTheme.Border;
            GUI.DrawTexture(new Rect(0f, 35f, _windowRect.width, 1f), Texture2D.whiteTexture);
            GUI.color = Color.white;

            // 关闭按钮
            Rect closeRect = new Rect(_windowRect.width - 30f, 8f, 22f, 22f);
            bool hoverC = closeRect.Contains(Event.current.mousePosition);
            DrawRoundRect(closeRect, 6f, hoverC ? new Color(0.7f, 0.2f, 0.25f, 0.9f) : new Color(0.2f, 0.1f, 0.3f, 0.7f), StarTheme.Border, 1f);
            GUIStyle xs = DSGUIStylePool.Label(15, FontStyle.Bold, true, TextAnchor.MiddleCenter);
            GUI.color = Color.white;
            GUI.Label(closeRect, "×", xs);
            GUI.color = Color.white;
            if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && closeRect.Contains(Event.current.mousePosition))
            {
                Close(); Event.current.Use();
            }
        }

        private void DrawArtTitle()
        {
            Font f = ArtFont();
            GUIStyle big = new GUIStyle(GUI.skin.label)
            {
                fontSize = 30, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter
            };
            if (f != null) big.font = f;
            big.normal.textColor = StarTheme.Title;

            GUIStyle sub = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11, fontStyle = FontStyle.Normal, alignment = TextAnchor.MiddleCenter,
                normal = { textColor = StarTheme.TitleDim }
            };

            float cx = _windowRect.width / 2f;
            Rect rBig = new Rect(cx - 180f, 38f, 360f, 34f);
            Rect rSub = new Rect(cx - 180f, 70f, 360f, 16f);

            string title = "排 行 榜";
            // 发光：底层偏移描边
            GUI.color = new Color(StarTheme.Accent.r, StarTheme.Accent.g, StarTheme.Accent.b, 0.30f);
            for (int dx = -2; dx <= 2; dx += 2)
                for (int dy = -2; dy <= 2; dy += 2)
                    if (dx != 0 || dy != 0)
                        GUI.Label(new Rect(rBig.x + dx, rBig.y + dy, rBig.width, rBig.height), title, big);
            GUI.color = StarTheme.Title;
            GUI.Label(rBig, title, big);
            GUI.color = Color.white;

            GUI.Label(rSub, "RANKING · 修者榜", sub);
        }

        private void DrawInfoAndSummaryRow()
        {
            float y = 88f;
            // 左上：当前选中单位信息 / 总修者数
            Rect infoRect = new Rect(14f, y, 250f, 32f);
            Actor sel = FindActor(_selectedActorId);
            DrawRoundRect(infoRect, 7f, StarTheme.Panel, StarTheme.Border, 1f);
            if (sel != null && sel.isAlive())
            {
                int t = CultivationData.GetRealmTier(sel);
                Rect av = new Rect(infoRect.x + 5f, infoRect.y + 4f, 24f, 24f);
                DrawCircle(av, StarTheme.Border);
                Rect avIn = new Rect(av.x + 2f, av.y + 2f, 20f, 20f);
                DrawCircle(avIn, new Color(0.15f, 0.12f, 0.28f, 1f));
                try
                {
                    Sprite ic = sel.asset?.getSpriteIcon();
                    if (ic != null && ic.texture != null) GUI.DrawTextureWithTexCoords(avIn, ic.texture, new Rect(0, 0, 1, 1));
                } catch { }
                GUIStyle ns = DSGUIStylePool.Label(_fontSize, FontStyle.Bold);
                GUIStyle ss = DSGUIStylePool.Label(_fontSize - 3, FontStyle.Normal);
                GUI.color = StarTheme.Title;
                GUI.Label(new Rect(infoRect.x + 34f, infoRect.y + 2f, 140f, 18f), FitText(ns, TitleSuffixManager.GetBaseName(sel), 138f), ns);
                GUI.color = StarTheme.Accent;
                GUI.Label(new Rect(infoRect.x + 34f, infoRect.y + 17f, 140f, 14f), UILocalization.GetTierName(t), ss);
                GUI.color = Color.white;
            }
            else
            {
                GUIStyle ns = DSGUIStylePool.Label(_fontSize, FontStyle.Bold);
                GUIStyle ss = DSGUIStylePool.Label(_fontSize - 3, FontStyle.Normal);
                GUI.color = StarTheme.Title;
                GUI.Label(new Rect(infoRect.x + 12f, infoRect.y + 3f, 200f, 18f), "在榜修者", ns);
                GUI.color = StarTheme.Body;
                GUI.Label(new Rect(infoRect.x + 12f, infoRect.y + 17f, 200f, 14f), _snapshot.Count + " 人", ss);
                GUI.color = Color.white;
            }

            // 右上：当前榜维度 + 榜首数值
            Rect sumRect = new Rect(_windowRect.width - 244f, y, 230f, 32f);
            DrawRoundRect(sumRect, 7f, StarTheme.Panel, StarTheme.Border, 1f);
            string dimName = _sortMode switch { 1 => "境界榜", 2 => "稳固榜", _ => "战力榜" };
            GUIStyle dns = DSGUIStylePool.Label(_fontSize, FontStyle.Bold);
            GUIStyle vss = DSGUIStylePool.Label(_fontSize - 2, FontStyle.Bold, true, TextAnchor.MiddleRight);
            GUI.color = StarTheme.Accent;
            GUI.Label(new Rect(sumRect.x + 12f, sumRect.y + 3f, 120f, 18f), dimName, dns);
            GUI.color = StarTheme.Title;
            string topVal = _snapshot.Count > 0 ? FormatMetric(_snapshot[0].Metric) : "—";
            GUI.Label(new Rect(sumRect.x + 100f, sumRect.y + 6f, 120f, 22f), "榜首 " + topVal, vss);
            GUI.color = Color.white;
        }

        private string FormatMetric(float m)
        {
            if (_sortMode == 1) return m.ToString("F0");
            return m >= 10000f ? (m / 1000f).ToString("F1") + "K" : m.ToString("F0");
        }

        // ==================== 绘制：左侧竖排页签 ====================

        private void DrawVerticalTabs()
        {
            GUILayout.BeginVertical(GUILayout.Width(124f));
            string[] cn = { "综合战力", "境界", "最稳固" };
            string[] en = { "POWER", "REALM", "STABLE" };
            string[] keys = { "rank_sort_power", "rank_sort_tier", "rank_sort_stable" };
            for (int i = 0; i < 3; i++)
            {
                Rect r = GUILayoutUtility.GetRect(124f, 46f, GUILayout.Width(124f), GUILayout.Height(46f));
                bool active = _sortMode == i;
                bool hover = r.Contains(Event.current.mousePosition);
                Color bg = active ? StarTheme.PanelTop : (hover ? new Color(0.16f, 0.12f, 0.28f, 0.85f) : StarTheme.Panel);
                Color border = active ? StarTheme.BorderGlow : StarTheme.Border;
                DrawRoundRect(r, 8f, bg, border, active ? 2f : 1f);
                if (active)
                {
                    // 左侧选中光条
                    GUI.color = StarTheme.Accent;
                    GUI.DrawTexture(new Rect(r.x, r.y + 6f, 3f, r.height - 12f), Texture2D.whiteTexture);
                    GUI.color = Color.white;
                }
                // 序号圆
                Rect badge = new Rect(r.x + 10f, r.y + 13f, 20f, 20f);
                DrawCircle(badge, active ? StarTheme.Accent : StarTheme.Border);
                GUIStyle bs = DSGUIStylePool.Label(_fontSize - 2, FontStyle.Bold, true, TextAnchor.MiddleCenter);
                GUI.color = active ? Color.white : StarTheme.Title;
                GUI.Label(badge, (i + 1).ToString(), bs);
                GUI.color = Color.white;
                // 中文 + 英文
                GUIStyle cns = DSGUIStylePool.Label(_fontSize, FontStyle.Bold);
                GUIStyle ens = DSGUIStylePool.Label(_fontSize - 4, FontStyle.Normal);
                GUI.color = active ? StarTheme.Title : StarTheme.Body;
                GUI.Label(new Rect(r.x + 36f, r.y + 7f, 84f, 18f), cn[i], cns);
                GUI.color = active ? StarTheme.TitleDim : StarTheme.Dim;
                GUI.Label(new Rect(r.x + 36f, r.y + 23f, 84f, 14f), en[i], ens);
                GUI.color = Color.white;

                if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && r.Contains(Event.current.mousePosition))
                {
                    if (_sortMode != i) { _sortMode = i; _scroll = Vector2.zero; RebuildSnapshot(); }
                    Event.current.Use();
                }
                if (i < 2) GUILayout.Space(6f);
            }
            GUILayout.EndVertical();
        }

        // ==================== 数据层（与原实现一致，未改） ====================

        private void EnsureFresh()
        {
            if (Time.unscaledTime - _snapshotTime < 2f && _snapshot.Count > 0) return;
            RebuildSnapshot();
        }

        private void RebuildSnapshot()
        {
            _snapshot.Clear();
            _snapshotTime = Time.unscaledTime;
            try
            {
                if (World.world == null || World.world.units == null) return;
                var units = World.world.units.units_only_alive;
                if (units == null) return;
                for (int i = 0; i < units.Count; i++)
                {
                    Actor actor = units[i];
                    if (actor == null) continue;
                    long id = actor.getID();
                    if (id <= 0) continue;
                    Actor check = FindActor(id);
                    if (check == null || !check.isAlive()) continue;
                    int tier = CultivationData.GetRealmTier(check);
                    if (tier <= 0) continue;
                    float metric = ComputeMetricFor(check, tier);
                    if (metric < 0f) continue;
                    _snapshot.Add(new RankEntry { Id = id, Metric = metric, Power = CalculatePower(check, tier) });
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[排行榜] 快照构建异常: " + e.Message); }

            bool ascending = _sortMode == 2;
            _snapshot.Sort((a, b) =>
            {
                int cmp = ascending ? a.Metric.CompareTo(b.Metric) : b.Metric.CompareTo(a.Metric);
                if (cmp != 0) return cmp;
                return b.Power.CompareTo(a.Power);
            });
        }

        private float ComputeMaxMetric()
        {
            if (_snapshot.Count == 0) return 1f;
            float max = _sortMode == 2 ? _snapshot[_snapshot.Count - 1].Metric : _snapshot[0].Metric;
            return max > 0f ? max : 1f;
        }

        private float ComputeMetricFor(Actor actor, int tier)
        {
            if (actor == null || !actor.isAlive()) return -1f;
            switch (_sortMode)
            {
                case 1: return tier;
                case 2: return CultivationData.GetTurbulence(actor);
                default: return CalculatePower(actor, tier);
            }
        }

        private static float CalculatePower(Actor actor, int tier)
        {
            float num = tier * 1000f;
            float qi = CultivationData.GetEnergy(actor);
            float turbulence = CultivationData.GetTurbulence(actor);
            return Mathf.Max(0f, num + qi - turbulence * 5f);
        }

        // ==================== 绘制：列表行（紫调配色） ====================

        private void DrawRankRow(Actor actor, long id, int rank, float metric, float rowW, float maxMetric)
        {
            int realmTier = CultivationData.GetRealmTier(actor);
            float qi = CultivationData.GetEnergy(actor);
            float turbulence = CultivationData.GetTurbulence(actor);
            bool selected = _selectedActorId == id;
            Color tierColor = DSUITheme.GetTierColor(realmTier);
            bool top3 = rank <= 3;

            GUIStyle nameStyle = DSGUIStylePool.Label(top3 ? _fontSize + 1 : _fontSize, FontStyle.Bold);
            GUIStyle tierStyle = DSGUIStylePool.Label(_fontSize - 2, FontStyle.Normal);
            GUIStyle subStyle = DSGUIStylePool.Label(_fontSize - 2, FontStyle.Bold, true, TextAnchor.MiddleCenter);
            GUIStyle ms = DSGUIStylePool.Label(_fontSize - 1, FontStyle.Bold, true, TextAnchor.MiddleCenter);
            float nameLineH = Mathf.Ceil(nameStyle.CalcSize(new GUIContent("Ag字")).y);
            float subLineH = Mathf.Ceil(subStyle.CalcSize(new GUIContent("Ag字")).y);
            float padTop = 6f, padBottom = 9f, padL = 8f, padR = 8f;
            float badgeSize = top3 ? (nameLineH + 6f) : (nameLineH + 2f);
            float rowH = padTop + Mathf.Max(badgeSize, nameLineH) + 4f + subLineH + padBottom;
            Rect rowRect = GUILayoutUtility.GetRect(rowW, rowH, GUILayout.Width(rowW), GUILayout.Height(rowH));

            // 紫调卡片：选中→发光描边；前三→紫蓝提亮
            Color border = selected ? StarTheme.BorderGlow
                : top3 ? new Color(0.55f, 0.45f, 0.85f, 0.85f) : StarTheme.Border;
            Color fill = selected ? new Color(0.18f, 0.14f, 0.32f, 0.95f)
                : top3 ? new Color(0.16f, 0.12f, 0.28f, 0.92f) : StarTheme.Panel;
            DrawRoundRect(rowRect, top3 ? 10f : 7f, fill, border, top3 ? 2f : 1f);

            float y1 = rowRect.y + padTop;
            Rect badgeRect = new Rect(rowRect.x + padL, y1, badgeSize, badgeSize);
            DrawRankBadge(badgeRect, rank, top3, actor);

            float textX = badgeRect.xMax + (top3 ? 10f : 8f);
            float nameMinW = 80f, metricW = top3 ? 120f : 100f;
            float textW = rowW - padL - padR - badgeSize - 8f - metricW;
            if (textW < nameMinW) { metricW = rowW - padL - padR - badgeSize - 8f - nameMinW; textW = nameMinW; if (metricW < 50f) metricW = 50f; }
            GUI.color = selected ? StarTheme.Accent : (top3 ? StarTheme.Title : StarTheme.Body);
            GUI.Label(new Rect(textX, y1, textW, nameLineH), FitText(nameStyle, TitleSuffixManager.GetBaseName(actor), textW), nameStyle);
            GUI.color = Color.white;

            if (rank == 1 && CrownTexture != null)
            {
                GUI.color = new Color(1f, 0.85f, 0.25f, 1f);
                GUI.DrawTexture(new Rect(badgeRect.x - 3f, rowRect.y - 7f, 26f, 20f), CrownTexture);
                GUI.color = Color.white;
            }

            string metricText = _sortMode switch
            {
                1 => UILocalization.GetTierName(realmTier),
                2 => UILocalization.Get("turbulence") + " " + turbulence.ToString("F0"),
                _ => UILocalization.Get("codex_power") + CalculatePower(actor, realmTier).ToString("F0"),
            };
            Vector2 msSize = ms.CalcSize(new GUIContent(metricText));
            float badgeW = Mathf.Max(metricW * 0.72f, msSize.x + 18f);
            float badgeH = nameLineH;
            Rect metricRect = new Rect(rowRect.xMax - padR - badgeW, y1 + (badgeSize - badgeH) / 2f, badgeW, badgeH);
            Color metricFill = _sortMode == 2
                ? (turbulence >= 70f ? new Color(0.72f, 0.24f, 0.22f, 0.88f) : turbulence >= 50f ? new Color(0.70f, 0.48f, 0.15f, 0.88f) : new Color(0.22f, 0.52f, 0.34f, 0.88f))
                : new Color(0.35f, 0.27f, 0.58f, 0.92f);
            Color metricColor = _sortMode == 2
                ? (turbulence >= 70f ? new Color(1f, 0.9f, 0.9f, 1f) : turbulence >= 50f ? new Color(1f, 0.95f, 0.82f, 1f) : Color.white)
                : StarTheme.Title;
            DrawRoundRect(metricRect, 5f, metricFill, new Color(0f, 0f, 0f, 0.35f), 1f);
            GUI.color = metricColor;
            GUI.Label(metricRect, metricText, ms);
            GUI.color = Color.white;

            float y2 = y1 + nameLineH + (top3 ? 6f : 4f);
            GUI.color = tierColor;
            GUI.DrawTexture(new Rect(rowRect.x + padL + 2f, y2 + 2f, top3 ? 8f : 6f, subLineH - 4f), Texture2D.whiteTexture);
            GUI.color = tierColor;
            GUI.Label(new Rect(rowRect.x + padL + 16f, y2, rowW * 0.40f, subLineH), UILocalization.GetTierName(realmTier), tierStyle);
            GUI.color = Color.white;

            string sub = _sortMode == 0
                ? UILocalization.Get("qi") + qi.ToString("F0") + " · " + UILocalization.Get("turbulence") + turbulence.ToString("F0")
                : _sortMode == 1
                    ? UILocalization.Get("codex_power") + CalculatePower(actor, realmTier).ToString("F0")
                    : UILocalization.Get("turbulence") + turbulence.ToString("F0");
            if (!string.IsNullOrEmpty(sub))
            {
                float tierW = tierStyle.CalcSize(new GUIContent(UILocalization.GetTierName(realmTier))).x;
                float capMaxW = rowRect.xMax - padR - (rowRect.x + padL + 16f + tierW + 8f) - 2f;
                if (capMaxW < 40f) capMaxW = 40f;
                string capText = FitText(subStyle, sub, capMaxW - 12f);
                Vector2 subSize = subStyle.CalcSize(new GUIContent(capText));
                Rect capRect = new Rect(rowRect.xMax - padR - subSize.x - 12f, y2, subSize.x + 12f, subLineH);
                Color capFill = _sortMode == 2
                    ? (turbulence >= 70f ? new Color(0.72f, 0.24f, 0.22f, 0.92f) : turbulence >= 50f ? new Color(0.70f, 0.48f, 0.15f, 0.92f) : new Color(0.22f, 0.52f, 0.34f, 0.92f))
                    : new Color(0.10f, 0.08f, 0.18f, 0.92f);
                DrawRoundRect(capRect, subLineH / 2f, capFill, StarTheme.Border, 1f);
                GUI.color = StarTheme.Body;
                GUI.Label(capRect, capText, subStyle);
                GUI.color = Color.white;
            }

            Event current = Event.current;
            if (current != null && current.type == EventType.MouseDown && rowRect.Contains(current.mousePosition) && current.button == 0)
            {
                _selectedActorId = id;
                try { if (actor != null && actor.isAlive()) ActionLibrary.openUnitWindow(actor); }
                catch (System.Exception e) { Code.Core.DSDebug.Warning("[GeneCultivation] 排行榜打开单位面板失败: " + e.Message); }
                current.Use();
            }

            float ratio = maxMetric > 0f ? Mathf.Clamp(metric / maxMetric, 0.04f, 1f) : 0f;
            float barH = 4f;
            Rect barRect = new Rect(rowRect.x + padL + 2f, rowRect.yMax - barH - 2f, rowW - padL - padR - 4f, barH);
            Color barFill = _sortMode == 0 ? StarTheme.Accent
                : _sortMode == 1 ? new Color(tierColor.r, tierColor.g, tierColor.b, 0.9f)
                : (turbulence >= 70f ? new Color(0.72f, 0.24f, 0.22f, 0.9f) : turbulence >= 50f ? new Color(0.70f, 0.48f, 0.15f, 0.9f) : new Color(0.22f, 0.52f, 0.34f, 0.9f));
            DrawRoundRect(barRect, 2f, new Color(0.03f, 0.02f, 0.06f, 0.85f), new Color(0f, 0f, 0f, 0f), 0f);
            Rect fillRect = new Rect(barRect.x, barRect.y, Mathf.Max(6f, barRect.width * ratio), barH);
            DrawRoundRect(fillRect, 2f, barFill, new Color(0f, 0f, 0f, 0f), 0f);

            GUILayout.Space(6f);
        }

        private void DrawSummaryRow(float rowW, float maxMetric)
        {
            if (_snapshot.Count == 0) return;
            float rowH = 26f;
            Rect r = GUILayoutUtility.GetRect(rowW, rowH, GUILayout.Width(rowW), GUILayout.Height(rowH));
            DrawRoundRect(r, 6f, new Color(0.08f, 0.06f, 0.16f, 0.7f), StarTheme.Border, 1f);
            GUIStyle s = DSGUIStylePool.Label(_fontSize - 1, FontStyle.Bold, true, TextAnchor.MiddleCenter);
            GUI.color = StarTheme.TitleDim;
            GUI.Label(r, "共 " + _snapshot.Count + " 位修者入榜", s);
            GUI.color = Color.white;
        }

        // ==================== 纹理工具 ====================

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

        private void DrawRankBadge(Rect badgeRect, int rank, bool top3, Actor actor)
        {
            if (top3 && actor != null && actor.asset != null)
            {
                Color borderColor = rank switch
                {
                    1 => new Color(0.95f, 0.78f, 0.30f, 1f),
                    2 => new Color(0.85f, 0.87f, 0.95f, 1f),
                    3 => new Color(0.85f, 0.62f, 0.42f, 1f),
                    _ => Color.gray,
                };
                DrawCircle(badgeRect, borderColor);
                Rect inner = new Rect(badgeRect.x + 2f, badgeRect.y + 2f, badgeRect.width - 4f, badgeRect.height - 4f);
                DrawCircle(inner, new Color(0.15f, 0.12f, 0.26f, 1f));
                try
                {
                    Sprite icon = actor.asset.getSpriteIcon();
                    if (icon != null && icon.texture != null)
                        GUI.DrawTextureWithTexCoords(inner, icon.texture, new Rect(0, 0, 1, 1));
                }
                catch { }
                float hw = badgeRect.width * 0.56f;
                Rect gloss = new Rect(badgeRect.x + (badgeRect.width - hw) / 2f, badgeRect.y + 3f, hw, badgeRect.height * 0.28f);
                GUI.color = new Color(1f, 1f, 1f, 0.28f);
                GUI.DrawTexture(gloss, CircleTexture);
                GUI.color = Color.white;
                return;
            }
            Color c = rank switch
            {
                1 => new Color(0.95f, 0.78f, 0.30f, 1f),
                2 => new Color(0.85f, 0.87f, 0.95f, 1f),
                3 => new Color(0.85f, 0.62f, 0.42f, 1f),
                _ => new Color(0.30f, 0.25f, 0.48f, 1f),
            };
            DrawCircle(badgeRect, new Color(0f, 0f, 0f, 0.45f));
            Rect inner2 = new Rect(badgeRect.x + 2f, badgeRect.y + 2f, badgeRect.width - 4f, badgeRect.height - 4f);
            DrawCircle(inner2, c);
            GUIStyle bs = DSGUIStylePool.Label(top3 ? _fontSize + 1 : _fontSize - 1, FontStyle.Bold, true, TextAnchor.MiddleCenter);
            GUI.color = new Color(1f, 0.99f, 0.94f, 1f);
            GUI.Label(badgeRect, "#" + rank, bs);
            GUI.color = Color.white;
        }

        private static Actor FindActor(long id) => SystemManagerExtensions.FindActorById(id);

        private static Font ArtFont()
        {
            if (_artFontTried) return _artFont;
            _artFontTried = true;
            try
            {
                _artFont = Font.CreateDynamicFontFromOSFont(new[]
                {
                    "STXingkai", "华文行楷", "STKaiti", "华文楷体", "KaiTi", "楷体", "LiSu", "隶书"
                }, 40);
            }
            catch { _artFont = null; }
            return _artFont;
        }

        public static Texture2D CircleTexture => _circleTex ?? (_circleTex = MakeRoundRect(64, 64, 32f));

        private static Texture2D StarfieldTexture()
        {
            if (_starfieldTex != null) return _starfieldTex;
            int w = 256, h = 512;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color[] px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float t = y / (float)(h - 1);
                Color c = Color.Lerp(StarTheme.BgTop, StarTheme.BgBottom, t);
                for (int x = 0; x < w; x++) px[y * w + x] = c;
            }
            // 散点星（确定性伪随机，避免每帧不同）
            var rnd = new System.Random(20261122);
            for (int i = 0; i < 160; i++)
            {
                int sx = rnd.Next(w), sy = rnd.Next(h);
                float a = 0.3f + (float)rnd.NextDouble() * 0.7f;
                int sz = rnd.NextDouble() < 0.12 ? 2 : 1;
                for (int dy = 0; dy < sz; dy++)
                    for (int dx = 0; dx < sz; dx++)
                    {
                        int xx = sx + dx, yy = sy + dy;
                        if (xx < w && yy < h) px[yy * w + xx] = new Color(1f, 1f, 1f, a);
                    }
            }
            // 星座连线（几条斜线，淡紫）
            int[,] lines = { { 20, 60, 90, 120 }, { 180, 40, 240, 130 }, { 40, 300, 130, 380 }, { 200, 260, 250, 420 } };
            for (int l = 0; l < lines.GetLength(0); l++)
            {
                int x0 = lines[l, 0], y0 = lines[l, 1], x1 = lines[l, 2], y1 = lines[l, 3];
                int steps = 60;
                for (int s = 0; s <= steps; s++)
                {
                    float f = s / (float)steps;
                    int xx = (int)(x0 + (x1 - x0) * f), yy = (int)(y0 + (y1 - y0) * f);
                    if (xx >= 0 && xx < w && yy >= 0 && yy < h)
                    {
                        Color cur = px[yy * w + xx];
                        px[yy * w + xx] = Color.Lerp(cur, StarTheme.Constellation, 0.5f);
                    }
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            tex.wrapMode = TextureWrapMode.Clamp;
            _starfieldTex = tex;
            return tex;
        }

        private static Texture2D GetRoundRect(int w, int h, int r)
        {
            var key = new System.ValueTuple<int, int, int>(w, h, r);
            Texture2D t;
            if (!_rrCache.TryGetValue(key, out t) || t == null)
            {
                if (_rrCache.Count >= 96) _rrCache.Clear();
                t = MakeRoundRect(w, h, r);
                _rrCache[key] = t;
            }
            return t;
        }

        private void DrawRoundRect(Rect rect, float radius, Color fill, Color border, float borderW)
        {
            int w = Mathf.Max(8, ((int)rect.width / 8) * 8);
            int h = Mathf.Max(8, ((int)rect.height / 8) * 8);
            int r = Mathf.Max(1, (int)Mathf.Min(radius, Mathf.Min(w, h) * 0.5f));
            GUI.color = border;
            GUI.DrawTexture(rect, GetRoundRect(w, h, r));
            float inset = Mathf.Max(1f, borderW);
            int iw = Mathf.Max(8, (((int)(w - inset * 2f)) / 8) * 8);
            int ih = Mathf.Max(8, (((int)(h - inset * 2f)) / 8) * 8);
            int ir = Mathf.Max(1, (int)(r - inset));
            GUI.color = fill;
            GUI.DrawTexture(new Rect(rect.x + inset, rect.y + inset, rect.width - inset * 2f, rect.height - inset * 2f), GetRoundRect(iw, ih, ir));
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
            tex.SetPixels(px); tex.Apply(); tex.wrapMode = TextureWrapMode.Clamp;
            return tex;
        }

        private static Texture2D MakeCrown()
        {
            int w = 32, h = 26;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color[] px = new Color[w * h];
            Color gold = new Color(1f, 0.85f, 0.30f, 1f);
            for (int y = 0; y < h; y++)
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
            tex.SetPixels(px); tex.Apply(); tex.wrapMode = TextureWrapMode.Clamp;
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
