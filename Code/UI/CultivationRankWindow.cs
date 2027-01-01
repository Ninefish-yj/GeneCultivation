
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
        private static float TabsH => UIScale.AtLeast(36f, 12, 12f);
        private static float FooterH => Mathf.Max(UIScale.Px(46f), DSGUIStylePool.LineH(11) + UIScale.Px(16f));
        private bool _center;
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
        private MapStats _snapshotWorld;

        private CultivationRankWindow()
        {
            _closeAction = Close;
            _refreshAction = Refresh;
        }

        public static void Toggle() { if (Instance._visible) Instance.Close(); else Instance.Show(); }
        public static void ShowWindow() { Instance.Show(); }

        public void Show() { _center = true; _visible = true; RebuildSnapshot(); }

        public void Close()
        {
            _visible = false;
            _snapshot.Clear();
            _snapshotWorld = null;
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
            Rect sa = Screen.safeArea;
            UiBox safe = TechniqueUiLayout.ScreenSafeArea(Screen.width, Screen.height, sa.x, sa.y, sa.width, sa.height);
            UiBox bounds = RankFrameLayout.Resolve(safe, UIScale.Factor, _windowRect.x, _windowRect.y, _center);
            _windowRect = new Rect(bounds.X, bounds.Y, bounds.W, bounds.H);
            _center = false;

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

            bool wide = w >= UIScale.Px(560f);
            CosmicWidgets.BrandBar(new Rect(0f, 0f, w, BrandH),
                wide ? "GENE CULTIVATION" : "", Bi("排行榜", "Ranking"),
                wide ? "LIVE SNAPSHOT" : "", "", _closeAction);

            float pad = Mathf.Min(UIScale.Px(16f), w * 0.035f);
            float gap = Mathf.Min(UIScale.Px(10f), h * 0.018f);
            float tabW = (w - 2f * (pad + gap)) / 3f;
            float tabsY = BrandH + gap;
            for (int i = 0; i < 3; i++)
            {
                Rect tab = new Rect(pad + i * (tabW + gap), tabsY, tabW, TabsH);
                if (CosmicWidgets.PillButton(tab, DimName(i), 12, _sortMode == i)) SwitchSort(i);
            }

            float bodyTop = tabsY + TabsH + gap;
            var viewport = new Rect(pad, bodyTop, w - 2f * pad, Mathf.Max(1f, h - bodyTop - FooterH - gap));
            GUILayout.BeginArea(viewport);
            Rect screenArea = new Rect(viewport.x + _windowRect.x, viewport.y + _windowRect.y, viewport.width, viewport.height);
            _scroll = DSTouchScroll.Handle(GUILayout.BeginScrollView(_scroll, false, true), screenArea);
            float maxMetric = ComputeMaxMetric();
            float rowW = viewport.width - Mathf.Max(16f, GUI.skin.verticalScrollbar.fixedWidth + GUI.skin.verticalScrollbar.margin.left) - 4f;
            if (_snapshot.Count == 0) DrawEmptyState(rowW);
            else
            {
                float rowHeight = RowH;
                float stride = rowHeight + UIScale.Px(5f);
                float height = stride * _snapshot.Count;
                Rect list = GUILayoutUtility.GetRect(rowW, height, GUILayout.Width(rowW), GUILayout.Height(height));
                var range = RankFrameLayout.VisibleRows(_snapshot.Count, _scroll.y, viewport.height, stride);
                for (int i = range.first; i < range.end; i++)
                {
                    RankEntry e = _snapshot[i];
                    Actor actor = FindActor(e.Id);
                    if (actor == null || !actor.isAlive()) continue;
                    var row = new Rect(list.x, list.y + stride * i, rowW, rowHeight);
                    DrawRankRow(actor, e.Id, i + 1, e.Metric, row, maxMetric);
                }
            }
            GUILayout.Space(UIScale.Px(6f));
            GUILayout.EndScrollView();

            GUILayout.EndArea();

            string topVal = _snapshot.Count > 0 ? FormatMetric(_snapshot[0].Metric) : "—";
            CosmicWidgets.InfoFooter(new Rect(0f, h - FooterH, w, FooterH),
                Bi("在榜 " + _snapshot.Count + " 人 · 榜首 " + topVal, "Entries " + _snapshot.Count + " · Top " + topVal), null, _refreshAction, _closeAction);

            GUI.DragWindow(new Rect(0f, 0f, w, BrandH));
        }


        private static string Bi(string zh, string en)
        {
            return UILocalization.IsEnglishUI ? en : zh;
        }

        private static string DimName(int mode)
        {
            switch (mode)
            {
                case 1: return Bi("境界", "Realm");
                case 2: return Bi("最稳固", "Stability");
                default: return Bi("综合战力", "Power");
            }
        }

        private void DrawEmptyState(float rowW)
        {
            GUIStyle t = DSGUIStylePool.Label(13, FontStyle.Bold, false, TextAnchor.MiddleCenter);
            GUIStyle s = DSGUIStylePool.Label(10, FontStyle.Normal, true, TextAnchor.UpperCenter);
            float th = DSGUIStylePool.LineH(13);
            string description = Bi("榜单只收录已完成觉醒（1 阶及以上）的单位。在单位面板完成觉醒后即可上榜。",
                "Only awakened units (tier 1+) are listed. Awaken a unit first.");
            float pad = UIScale.Px(18f);
            float gap = UIScale.Px(6f);
            float sh = DSUIText.Height(description, s, rowW - 2f * pad);
            float bh = Mathf.Max(UIScale.Px(96f), th + gap + sh + 2f * pad);
            Rect box = GUILayoutUtility.GetRect(rowW, bh, GUILayout.Width(rowW), GUILayout.Height(bh));
            CosmicCanvas.DrawGlass(box, CosmicCanvas.Panel, CosmicCanvas.Hairline, 8f, 1f);
            float y0 = box.center.y - (th + gap + sh) * 0.5f;
            Color prev = GUI.color;
            GUI.color = CosmicCanvas.Body;
            GUI.Label(new Rect(box.x, y0, box.width, th), Bi("暂无上榜单位", "No entries yet"), t);
            GUI.color = CosmicCanvas.Muted;
            GUI.Label(new Rect(box.x + pad, y0 + th + gap, box.width - pad * 2f, sh), description, s);
            GUI.color = prev;
        }


        private void DrawRankRow(Actor actor, long id, int rank, float metric, Rect r, float maxMetric)
        {
            int tier = CultivationData.GetRealmTier(actor);
            float qi = CultivationData.GetEnergy(actor);
            float turbulence = CultivationData.GetTurbulence(actor);
            bool selected = _selectedActorId == id;
            bool top3 = rank <= 3;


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
                value = UILocalization.Get("codex_power") + " " + Power(tier, qi, turbulence).ToString("F0");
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

        }

        private void EnsureFresh()
        {
            if (ReferenceEquals(_snapshotWorld, World.world?.map_stats) && Time.unscaledTime - _snapshotTime < 2f) return;
            RebuildSnapshot();
        }

        private void RebuildSnapshot()
        {
            _snapshot.Clear();
            _snapshotTime = Time.unscaledTime;
            _snapshotWorld = World.world?.map_stats;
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
                    if (!actor.isAlive()) continue;
                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier <= 0) continue;
                    float turbulence = CultivationData.GetTurbulence(actor);
                    float power = Power(tier, CultivationData.GetEnergy(actor), turbulence);
                    float metric = _sortMode == 1 ? tier :
                        _sortMode == 2 ? turbulence : power;
                    if (metric < 0f) continue;
                    _snapshot.Add(new RankEntry { Id = id, Metric = metric, Power = power });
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

        private static float Power(int tier, float qi, float turbulence) =>
            Mathf.Max(0f, tier * 1000f + qi - turbulence * 5f);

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
