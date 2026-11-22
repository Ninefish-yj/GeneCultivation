// ============================================================
// 文件: CultivationRankWindow.cs
// 职责: 修者排行榜——数据快照 + 页面编排（绘制交由 CosmicWidgets）
// v0.59.15 星海重构：
//   布局 = 品牌带 44 + 命途节点链 26 + 左图标轨 96 + 玻璃卡榜行 + 底部信息条 46
//   视觉 = CosmicCanvas（星云/星芒/剪影/暗角），无外部素材
//   部件 = CosmicWidgets（BrandBar / NodeChain / NavItem / GlassRow / InfoFooter / RoundButton）
//   本轮删除旧实现中重复的星空纹理、圆角/皇冠/圆形纹理生成（约 180 行），统一走部件层。
// 功能保留：3 维度排序、前 10 名、点击行开单位面板、拖动/关闭/触屏滚动。
// ============================================================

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
        private const float BrandH = 44f;
        private const float ChainH = 26f;
        private const float FooterH = 46f;
        private const float NavW = 96f;
        private const float RowH = 54f;

        private bool _visible;
        private Rect _windowRect = new Rect(120f, 80f, 760f, 600f);
        private Vector2 _scroll;
        private long _selectedActorId = -1L;
        private int _sortMode; // 0=综合战力 1=境界 2=最稳固（失控最低）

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
        }

        private void DrawWindow(int id)
        {
            EnsureFresh();
            float w = _windowRect.width;
            float h = _windowRect.height;

            // 1) 星海底
            CosmicCanvas.DrawBackdrop(new Rect(0f, 0f, w, h), 0.76f, 0.20f, 0.08f);

            // 2) 品牌带
            CosmicWidgets.BrandBar(new Rect(0f, 0f, w, BrandH),
                "RANKING · PATH OF ASCENSION", "排 行 榜",
                "RANKING // " + (_sortMode + 1).ToString("00"), "LIVE SNAPSHOT", _closeAction);

            // 3) 命途节点链（3 个维度，可点击切换）
            int picked = CosmicWidgets.NodeChain(new Rect(110f, BrandH + 6f, w - 140f, ChainH), 3, _sortMode, true);
            if (picked >= 0) SwitchSort(picked);

            // 4) 主体：左图标轨 + 榜单
            float bodyTop = BrandH + ChainH + 12f;
            float bodyH = h - bodyTop - FooterH - 6f;
            GUILayout.BeginArea(new Rect(10f, bodyTop, w - 20f, bodyH));
            GUILayout.BeginHorizontal();

            DrawNavRail();

            GUILayout.Space(10f);
            _scroll = GUILayout.BeginScrollView(_scroll, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            float maxMetric = ComputeMaxMetric();
            float rowW = w - 20f - NavW - 10f - 16f;
            for (int i = 0; i < _snapshot.Count; i++)
            {
                RankEntry e = _snapshot[i];
                Actor actor = FindActor(e.Id);
                if (actor == null || !actor.isAlive()) continue;
                DrawRankRow(actor, e.Id, i + 1, e.Metric, rowW, maxMetric);
            }
            GUILayout.Space(6f);
            GUILayout.EndScrollView();

            GUILayout.EndHorizontal();
            GUILayout.EndArea();

            // 5) 底部信息条
            string topVal = _snapshot.Count > 0 ? FormatMetric(_snapshot[0].Metric) : "—";
            CosmicWidgets.InfoFooter(new Rect(0f, h - FooterH, w, FooterH),
                "在榜 " + _snapshot.Count + " 人 · 榜首 " + topVal, null, _refreshAction, _closeAction);

            GUI.DragWindow(new Rect(0f, 0f, w, BrandH));
        }

        // ==================== 左图标轨 ====================

        private void DrawNavRail()
        {
            GUILayout.BeginVertical(GUILayout.Width(NavW));

            Rect cap = GUILayoutUtility.GetRect(NavW, 16f, GUILayout.Width(NavW), GUILayout.Height(16f));
            CosmicWidgets.SectionLabel(cap, "// NAV");
            GUILayout.Space(6f);

            string[] cn = { "综合战力", "境界", "最稳固" };
            string[] en = { "POWER", "REALM", "STABLE" };
            for (int i = 0; i < 3; i++)
            {
                Rect r = GUILayoutUtility.GetRect(NavW, 48f, GUILayout.Width(NavW), GUILayout.Height(48f));
                int mode = i;
                if (CosmicWidgets.NavItem(r, new CosmicWidgets.NavEntry(cn[i], en[i]), _sortMode == i, null))
                    SwitchSort(mode);
                GUILayout.Space(4f);
            }

            GUILayout.EndVertical();
        }

        // ==================== 榜单行 ====================

        private void DrawRankRow(Actor actor, long id, int rank, float metric, float rowW, float maxMetric)
        {
            int tier = CultivationData.GetRealmTier(actor);
            float qi = CultivationData.GetEnergy(actor);
            float turbulence = CultivationData.GetTurbulence(actor);
            bool selected = _selectedActorId == id;
            bool top3 = rank <= 3;

            Rect r = GUILayoutUtility.GetRect(rowW, RowH, GUILayout.Width(rowW), GUILayout.Height(RowH));

            Color indexColor = rank == 1 ? CosmicCanvas.GoldBright
                : rank == 2 ? new Color(0.82f, 0.84f, 0.90f)
                : rank == 3 ? new Color(0.76f, 0.56f, 0.36f)
                : CosmicCanvas.Muted;

            string title = TitleSuffixManager.GetBaseName(actor);
            if (!string.IsNullOrEmpty(title) && title.Length > 16) title = title.Substring(0, 16) + "…";
            string subtitle = UILocalization.GetTierName(tier) + " · QI " + FormatQi(qi);

            string value;
            Color accent;
            if (_sortMode == 1)
            {
                value = UILocalization.GetTierName(tier);
                accent = DSUITheme.GetTierColor(tier);
            }
            else if (_sortMode == 2)
            {
                value = turbulence.ToString("F0");
                accent = turbulence >= 70f ? CosmicCanvas.Danger
                    : turbulence >= 50f ? new Color(0.88f, 0.66f, 0.35f)
                    : CosmicCanvas.Success;
            }
            else
            {
                value = CalculatePower(actor, tier).ToString("F0");
                accent = CosmicCanvas.Gold;
            }

            float ratio = maxMetric > 0f ? Mathf.Clamp01(metric / maxMetric) : 0f;

            if (CosmicWidgets.GlassRow(r, rank.ToString("00"), indexColor, title, subtitle,
                value, ratio, selected, top3, accent))
            {
                _selectedActorId = id;
                try { if (actor != null && actor.isAlive()) ActionLibrary.openUnitWindow(actor); }
                catch (Exception e) { DSDebug.Warning("[排行榜] 打开单位面板失败: " + e.Message); }
            }

            GUILayout.Space(5f);
        }

        // ==================== 数据层（与原实现一致） ====================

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
            catch (Exception e) { DSDebug.Verbose("[排行榜] 快照构建异常: " + e.Message); }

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

        // ==================== 工具 ====================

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
