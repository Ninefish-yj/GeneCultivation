
using System;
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

        private const int WindowId = 0xD5C6;
        private static float BrandH => Mathf.Max(UIScale.Px(44f), DSGUIStylePool.LineH(10) + DSGUIStylePool.LineH(17) + UIScale.Px(8f));
        private static float ChainH => Mathf.Max(UIScale.Px(26f), DSGUIStylePool.LineH(10) + UIScale.Px(8f));
        private static float FooterH => Mathf.Max(UIScale.Px(46f), DSGUIStylePool.LineH(11) + UIScale.Px(16f));
        private static float NavW => UIScale.Px(96f);
        private static float RowH => UIScale.AtLeast(54f, 13, 18f);

        private bool _visible;
        private Rect _windowRect = new Rect(120f, 80f, 760f, 600f);
        private Vector2 _scroll;
        private long _selectedActorId = -1L;
        private int _sortMode;

        private readonly Action _closeAction;
        private readonly Action _refreshAction;

        private struct RankEntry { public long Id; public float Metric; public float Power; }
        private readonly List<RankEntry> _snapshot = new List<RankEntry>();
        private float _snapshotTime = -999f;

        private CultivationRankWindow()
        {
            _closeAction = Close;
            _refreshAction = Refresh;
        }

        public static void Toggle() { if (Instance._visible) Instance.Close(); else Instance.Show(); }
        public static void ShowWindow() { Instance.Show(); }

        public void Show() { _visible = true; RebuildSnapshot(); }

        public void Close()
        {
            _visible = false;
            _selectedActorId = -1L;
        }

        public bool IsVisible() { return _visible; }

        private void Refresh() { RebuildSnapshot(); }

        private void SwitchSort(int mode)
        {
            if (_sortMode == mode) return;
            _sortMode = mode;
            _scroll = Vector2.zero;
            RebuildSnapshot();
        }

        public void OnGUI()
        {
            if (!_visible) return;
            float maxW = Mathf.Max(420f, Screen.width - 40f);
            float maxH = Mathf.Max(360f, Screen.height - 40f);
            if (_windowRect.width > maxW) _windowRect.width = maxW;
            if (_windowRect.height > maxH) _windowRect.height = maxH;
            if (_windowRect.xMax > Screen.width - 8f) _windowRect.x = Screen.width - _windowRect.width - 8f;
            if (_windowRect.yMax > Screen.height - 8f) _windowRect.y = Screen.height - _windowRect.height - 8f;

            GUI.color = Color.white;
            _windowRect = GUI.Window(WindowId, _windowRect, DrawWindow, "");
            InputBlocker.ReportWindowRect(_windowRect);
        }

        private void DrawWindow(int id)
        {
            EnsureFresh();
            float w = _windowRect.width;
            float h = _windowRect.height;

            CosmicCanvas.DrawBackdrop(new Rect(0f, 0f, w, h), 0.76f, 0.20f, 0.08f);

            CosmicWidgets.BrandBar(new Rect(0f, 0f, w, BrandH),
                "RANKING · PATH OF ASCENSION", Bi("排 行 榜", "RANKING"),
                "RANKING // " + (_sortMode + 1).ToString("00"), "LIVE SNAPSHOT", _closeAction);

            int picked = CosmicWidgets.NodeChain(new Rect(UIScale.Px(96f), BrandH + UIScale.Px(6f), Mathf.Max(60f, w - UIScale.Px(136f)), ChainH), 3, _sortMode, true);
            if (picked >= 0) SwitchSort(picked);

            float headH = Mathf.Max(UIScale.Px(26f), DSGUIStylePool.LineH(11) + UIScale.Px(10f));
            float headY = BrandH + UIScale.Px(6f) + ChainH + UIScale.Px(2f);
            DrawListHeader(new Rect(UIScale.Px(9f), headY, w - UIScale.Px(18f), headH));

            float bodyTop = headY + headH;
            float bodyH = h - bodyTop - FooterH - UIScale.Px(6f);
            GUILayout.BeginArea(new Rect(UIScale.Px(9f), bodyTop, w - UIScale.Px(18f), bodyH));
            GUILayout.BeginHorizontal();

            DrawNavRail();

            GUILayout.Space(UIScale.Px(10f));
            _scroll = GUILayout.BeginScrollView(_scroll, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            float maxMetric = ComputeMaxMetric();
            float rowW = w - UIScale.Px(26f) - NavW - UIScale.Px(16f);
            if (_snapshot.Count == 0) DrawEmptyState(rowW);
            for (int i = 0; i < _snapshot.Count; i++)
            {
                RankEntry e = _snapshot[i];
                Actor actor = FindActor(e.Id);
                if (actor == null || !actor.isAlive()) continue;
                DrawRankRow(actor, e.Id, i + 1, e.Metric, rowW, maxMetric);
            }
            GUILayout.Space(UIScale.Px(6f));
            GUILayout.EndScrollView();

            GUILayout.EndHorizontal();
            GUILayout.EndArea();

            string topVal = _snapshot.Count > 0 ? FormatMetric(TopMetric()) : "—";
            CosmicWidgets.InfoFooter(new Rect(0f, h - FooterH, w, FooterH),
                Bi("在榜 " + _snapshot.Count + " 人 · 榜首 " + topVal, "Entries " + _snapshot.Count + " · Top " + topVal), null, _refreshAction, _closeAction);

            GUI.DragWindow(new Rect(0f, 0f, w, BrandH));
        }


        private static string Bi(string zh, string en)
        {
            return UILocalization.IsEnglishUI ? en : zh;
        }

        private string DimName()
        {
            switch (_sortMode)
            {
                case 1: return Bi("境界", "REALM");
                case 2: return Bi("最稳固", "STABILITY");
                default: return Bi("综合战力", "POWER");
            }
        }

        private float TopMetric()
        {
            if (_snapshot.Count == 0) return 0f;
            return _sortMode == 2 ? _snapshot[_snapshot.Count - 1].Metric : _snapshot[0].Metric;
        }

        private void DrawListHeader(Rect r)
        {
            GUIStyle cap = DSGUIStylePool.Label(10, FontStyle.Normal, false, TextAnchor.MiddleLeft);
            GUIStyle dim = DSGUIStylePool.Label(12, FontStyle.Bold, false, TextAnchor.MiddleLeft);
            GUIStyle right = DSGUIStylePool.Label(10, FontStyle.Normal, false, TextAnchor.MiddleRight);
            float lh = DSGUIStylePool.LineH(11);
            float y = r.y + (r.height - lh) * 0.5f;

            CosmicCanvas.DrawVLine(new Rect(r.x, y + 2f, 2f, Mathf.Max(6f, lh - 4f)), CosmicCanvas.GoldDim);

            string capText = "// LIST";
            float capW = cap.CalcSize(new GUIContent(capText)).x;
            Color prev = GUI.color;
            GUI.color = CosmicCanvas.Muted;
            GUI.Label(new Rect(r.x + UIScale.Px(8f), y, capW + 2f, lh), capText, cap);
            GUI.color = CosmicCanvas.GoldBright;
            GUI.Label(new Rect(r.x + UIScale.Px(8f) + capW + UIScale.Px(10f), y, Mathf.Max(60f, r.width * 0.4f), lh), DimName(), dim);

            string topVal = _snapshot.Count > 0 ? FormatMetric(TopMetric()) : "—";
            GUI.color = CosmicCanvas.Muted;
            GUI.Label(new Rect(r.x, y, r.width - UIScale.Px(6f), lh),
                Bi("在榜 ", "Entries ") + _snapshot.Count + Bi(" 人 · 榜首 ", " · Top ") + topVal, right);
            GUI.color = prev;

            CosmicCanvas.DrawHLine(new Rect(r.x, r.yMax - 1f, r.width, 1f), CosmicCanvas.Hairline);
        }

        private void DrawEmptyState(float rowW)
        {
            GUIStyle t = DSGUIStylePool.Label(13, FontStyle.Bold, false, TextAnchor.MiddleCenter);
            GUIStyle s = DSGUIStylePool.Label(10, FontStyle.Normal, true, TextAnchor.UpperCenter);
            float th = DSGUIStylePool.LineH(13);
            float sh = DSGUIStylePool.LineH(10);
            float bh = Mathf.Max(UIScale.Px(96f), th + sh * 2 + UIScale.Px(34f));
            Rect box = GUILayoutUtility.GetRect(rowW, bh, GUILayout.Width(rowW), GUILayout.Height(bh));
            CosmicCanvas.DrawGlass(box, CosmicCanvas.Panel, CosmicCanvas.Hairline, 8f, 1f);

            float y0 = box.y + Mathf.Max(UIScale.Px(12f), (box.height - (th + sh * 2 + UIScale.Px(10f))) * 0.5f);
            Color prev = GUI.color;
            GUI.color = CosmicCanvas.Body;
            GUI.Label(new Rect(box.x, y0, box.width, th), Bi("暂无踏入修行的单位", "No cultivators yet"), t);
            GUI.color = CosmicCanvas.Muted;
            GUI.Label(new Rect(box.x + UIScale.Px(18f), y0 + th + UIScale.Px(6f), box.width - UIScale.Px(36f), sh * 2 + 4f),
                Bi("榜单只收录已完成觉醒（1 阶及以上）的单位；在单位面板完成觉醒后才会出现在这里。",
                   "Only awakened units (tier 1+) are listed. Awaken a unit first."), s);
            GUI.color = prev;
        }


        private void DrawNavRail()
        {
            GUILayout.BeginVertical(GUILayout.Width(NavW));

            Rect cap = GUILayoutUtility.GetRect(NavW, DSGUIStylePool.LineH(10), GUILayout.Width(NavW), GUILayout.Height(DSGUIStylePool.LineH(10)));
            CosmicWidgets.SectionLabel(cap, "// NAV");
            GUILayout.Space(UIScale.Px(6f));

            string[] cn = { "综合战力", "境界", "最稳固" };
            string[] en = { "POWER", "REALM", "STABLE" };
            for (int i = 0; i < 3; i++)
            {
                float navRowH = Mathf.Max(UIScale.Px(48f), DSGUIStylePool.LineH(13) + DSGUIStylePool.LineH(9) + UIScale.Px(14f));
                Rect r = GUILayoutUtility.GetRect(NavW, navRowH, GUILayout.Width(NavW), GUILayout.Height(navRowH));
                int mode = i;
                if (CosmicWidgets.NavItem(r, new CosmicWidgets.NavEntry(Bi(cn[i], en[i]), en[i]), _sortMode == i))
                    SwitchSort(mode);
                GUILayout.Space(UIScale.Px(4f));
            }

            GUILayout.EndVertical();
        }


        private void DrawRankRow(Actor actor, long id, int rank, float metric, float rowW, float maxMetric)
        {
            int tier = CultivationData.GetRealmTier(actor);
            float qi = CultivationData.GetEnergy(actor);
            float turbulence = CultivationData.GetTurbulence(actor);
            bool selected = _selectedActorId == id;
            bool top3 = rank <= 3;

            Rect r = GUILayoutUtility.GetRect(rowW, RowH, GUILayout.Width(rowW), GUILayout.Height(RowH));

            Color indexColor = rank == 1 ? CosmicCanvas.GoldBright
                : rank == 2 ? new Color32(201, 223, 255, 255)
                : rank == 3 ? new Color32(255, 166, 113, 255)
                : CosmicCanvas.Muted;

            string title = TitleSuffixManager.GetBaseName(actor);
            if (!string.IsNullOrEmpty(title) && title.Length > 16) title = title.Substring(0, 16) + "…";
            string subtitle = UILocalization.GetTierName(tier) + " · " + UILocalization.Get("unit_qi") + " " + FormatQi(qi);

            string value;
            Color accent;
            if (_sortMode == 1)
            {
                value = UILocalization.GetTierName(tier);
                accent = DSUITheme.GetTierColor(tier);
            }
            else if (_sortMode == 2)
            {
                value = UILocalization.Get("turbulence") + " " + turbulence.ToString("F0");
                accent = turbulence >= 70f ? CosmicCanvas.Danger
                    : turbulence >= 50f ? DSUITheme.WarningOrange
                    : CosmicCanvas.Success;
            }
            else
            {
                value = UILocalization.Get("codex_power") + " " + CalculatePower(actor, tier).ToString("F0");
                accent = CosmicCanvas.Gold;
            }

            float ratio = maxMetric > 0f ? Mathf.Clamp01(metric / maxMetric) : 0f;

            if (CosmicWidgets.GlassRow(r, rank.ToString("00"), indexColor, title, subtitle,
                value, ratio, selected, top3, accent))
            {
                _selectedActorId = id;
                try { if (actor != null && actor.isAlive()) ActionLibrary.openUnitWindow(actor); }
                catch (Exception e) { Code.Core.Safe.Report("CultivationRankWindo", e); }
            }

            GUILayout.Space(UIScale.Px(5f));
        }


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
            catch (Exception e) { Code.Core.Safe.Report("CultivationRankWindo", e); }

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


        private string FormatMetric(float m)
        {
            if (_sortMode == 1) return m.ToString("F0");
            return m >= 10000f ? (m / 1000f).ToString("F1") + "K" : m.ToString("F0");
        }

        private static string FormatQi(float qi)
        {
            if (qi >= 1000000f) return (qi / 1000000f).ToString("F1") + "M";
            if (qi >= 1000f) return (qi / 1000f).ToString("F1") + "K";
            return qi.ToString("F0");
        }

        private static Actor FindActor(long id) => SystemManagerExtensions.FindActorById(id);
    }
}
