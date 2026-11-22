// ============================================================
// 文件: AbilityTreeWindow.Shell.cs
// 职责: 窗口外壳——左上标题区、右侧竖排导航（视图菜单 + 十二系）、左下详情卡
// ============================================================

using System;
using Code.Combat.Fx;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    public partial class AbilityTreeWindow
    {
        #region 标题区

        private void DrawHeader()
        {
            AbilityCodexEntry cur = AbilityCodexIdentity.Get(_actor);
            int tier = 0;
            try { tier = Code.Data.CultivationData.GetRealmTier(_actor); } catch { }
            int stage = AbilityCodexStages.StageOf(_actor);

            // 圆形纹章：优先贴当前超能图元，缺失时退回首字符号
            float emblem = 64f;
            Rect er = new Rect(_headerRect.x, _headerRect.y + (_headerRect.height - emblem) * 0.5f, emblem, emblem);
            DSUIRoundArt.DrawRound(er, Theme.PanelSoft, 16f);
            DrawRect(new Rect(er.x - 1f, er.y - 1f, er.width + 2f, er.height + 2f), Theme.Border);

            Sprite art = cur != null ? AbilityCodexArt.TryResolve(cur.Art) : null;
            if (art != null)
            {
                Rect ir = new Rect(er.x + 8f, er.y + 8f, er.width - 16f, er.height - 16f);
                DrawSprite(ir, art, new Color(1f, 1f, 1f, 0.92f));
            }
            else
            {
                string glyph = cur != null && cur.Name.Length > 0 ? cur.Name.Substring(0, 1) : "✦";
                var glyphStyle = new GUIStyle(_titleStyle)
                {
                    fontSize = 26,
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = false
                };
                glyphStyle.normal.textColor = Theme.TitleText;
                GUI.Label(er, glyph, glyphStyle);
            }

            float tx = er.xMax + 16f;
            float tw = _headerRect.xMax - tx;

            string title = cur != null ? AbilityCodexStages.NameOf(_actor) : Bi("超能体系", "Ability System");
            string sub;
            if (cur != null)
            {
                string tierName = "";
                try { tierName = UILocalization.GetTierName(tier); } catch { }
                sub = SeriesName((int)cur.Series) + (string.IsNullOrEmpty(tierName) ? "" : " · " + tierName);
            }
            else
            {
                sub = Bi("尚未觉醒", "Not Awakened");
            }

            Rect tr = new Rect(tx, _headerRect.y + 10f, tw, 30f);
            GUI.color = Theme.TitleText;
            GUI.Label(tr, title, _titleStyle);
            GUI.color = Color.white;

            Rect sr = new Rect(tx, tr.yMax + 4f, tw, 18f);
            GUI.color = Theme.DimText;
            GUI.Label(sr, sub, _smallStyle);
            GUI.color = Color.white;

            int total = AbilityCodexDb.All != null ? AbilityCodexDb.All.Count : 0;
            int seriesCount = cur != null ? AbilityCodexDb.BySeries(cur.Series).Count : 0;
            string stats = Bi("段", "Stage") + " " + stage + "/3  ·  "
                + Bi("图鉴", "Codex") + " " + total + "  ·  "
                + Bi("本系", "Series") + " " + seriesCount;
            Rect ar = new Rect(tx, sr.yMax + 4f, tw, 18f);
            GUI.color = Theme.FaintText;
            GUI.Label(ar, stats, _smallStyle);
            GUI.color = Color.white;
        }

        #endregion

        #region 右侧导航

        private void DrawNav()
        {
            DrawRect(_navRect, Theme.NavBg);
            DrawRect(new Rect(_navRect.x, 0f, 1f, Screen.height), Theme.BorderDim);

            GUILayout.BeginArea(_navRect);
            GUILayout.BeginVertical();

            GUILayout.Space(14f);
            GUILayout.Label(Bi("菜单", "MENU"), _navTitleStyle);
            GUILayout.Space(10f);

            DrawNavButton(_pathMode, Bi("路径视图", "Path View"), SetPathMode);
            DrawNavButton(!_pathMode, Bi("全图视图", "Full Map"), SetFullMap);
            DrawNavButton(false, Bi("聚焦当前", "Focus Current"), FocusCurrent);
            DrawNavButton(false, Bi("重置视图", "Reset View"), ResetView);

            GUILayout.Space(14f);
            GUILayout.Label(Bi("十二系", "Series"), _navTitleStyle);
            GUILayout.Space(6f);

            AbilityCodexEntry cur = AbilityCodexIdentity.Get(_actor);
            _navScroll = GUILayout.BeginScrollView(_navScroll, false, true);
            for (int i = 0; i < 12; i++)
            {
                int si = i;
                bool active = _selectedSeries == si;
                bool current = cur != null && (int)cur.Series == si;
                int count = AbilityCodexDb.BySeries((AbilitySeries)si).Count;

                Rect row = GUILayoutUtility.GetRect(_navRect.width - 16f, 34f);
                DrawRect(row, active ? Theme.PanelBg : Theme.PanelSoft);
                if (active) DrawRect(new Rect(row.x, row.y, 3f, row.height), Theme.AccentRed);
                if (current) DrawRect(new Rect(row.x + 10f, row.y + row.height * 0.5f - 3f, 6f, 6f), Theme.AccentRed);

                Rect lr = new Rect(row.x + (current ? 24f : 12f), row.y, row.width - 52f, row.height);
                GUI.Label(lr, SeriesName(si), active ? _navItemActive : _navItemNormal);

                Rect cr = new Rect(row.xMax - 46f, row.y, 40f, row.height);
                GUI.color = Theme.FaintText;
                GUI.Label(cr, count.ToString(), _smallStyle);
                GUI.color = Color.white;

                if (Event.current.type == EventType.MouseDown && Event.current.button == 0
                    && row.Contains(Event.current.mousePosition))
                {
                    OnSeriesClicked(si);
                    Event.current.Use();
                }
            }
            GUILayout.EndScrollView();

            GUILayout.FlexibleSpace();
            if (GUILayout.Button(Bi("关闭", "Close"), GUILayout.Height(34f))) Hide();
            GUILayout.Space(10f);

            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        private void DrawNavButton(bool pActive, string pLabel, Action pOnClick)
        {
            Rect row = GUILayoutUtility.GetRect(_navRect.width - 16f, 36f);
            if (pActive) DrawRect(row, Theme.PanelBg);
            if (pActive) DrawRect(new Rect(row.x, row.yMax - 2f, row.width, 2f), Theme.AccentRed);

            GUI.Label(new Rect(row.x + 12f, row.y, row.width - 24f, row.height), pLabel,
                pActive ? _navItemActive : _navItemNormal);

            if (Event.current.type == EventType.MouseDown && Event.current.button == 0
                && row.Contains(Event.current.mousePosition))
            {
                pOnClick();
                Event.current.Use();
            }
        }

        private void SetPathMode()
        {
            _pathMode = true;
            _zoom = 1f;
            _pan = Vector2.zero;
            AbilityCodexEntry cur = AbilityCodexIdentity.Get(_actor);
            _selected = cur != null ? "entry:" + cur.Id : "";
            _selectedSeries = cur != null ? (int)cur.Series : -1;
        }

        private void SetFullMap()
        {
            _pathMode = false;
            _pendingFit = true;
        }

        private void FocusCurrent()
        {
            AbilityCodexEntry cur = AbilityCodexIdentity.Get(_actor);
            _pathMode = true;
            _zoom = 1f;
            _pan = Vector2.zero;
            _selected = cur != null ? "entry:" + cur.Id : "";
            _selectedSeries = cur != null ? (int)cur.Series : -1;
        }

        private void ResetView()
        {
            if (_pathMode) { _zoom = 1f; _pan = Vector2.zero; }
            else _pendingFit = true;
        }

        private void OnSeriesClicked(int pSi)
        {
            _selectedSeries = pSi;
            _selected = "series:" + pSi;
            if (_pathMode)
            {
                _pathMode = false;
                _open[pSi] = true;
                _pendingFit = true;
            }
            else
            {
                _open[pSi] = !_open[pSi];
            }
        }

        #endregion

        #region 详情卡

        private void DrawCard()
        {
            DrawRect(_cardRect, Theme.PanelBg);
            DrawRect(new Rect(_cardRect.x, _cardRect.y, _cardRect.width, 2f), Theme.AccentRed);
            DrawRect(new Rect(_cardRect.x - 1f, _cardRect.y - 1f, _cardRect.width + 2f, _cardRect.height + 2f), Theme.BorderDim);

            GUILayout.BeginArea(new Rect(_cardRect.x + 12f, _cardRect.y + 10f, _cardRect.width - 24f, _cardRect.height - 20f));
            _cardScroll = GUILayout.BeginScrollView(_cardScroll, false, true);
            DrawCardContent();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private void DrawCardContent()
        {
            if (string.IsNullOrEmpty(_selected))
            {
                GUILayout.Label(Bi("点击任意节点查看详情。红点标记当前单位所在的系。",
                    "Click any node for detail. The red dot marks the unit's series."), _bodyStyle);
                return;
            }
            if (_selected.StartsWith("series:"))
            {
                int si = int.Parse(_selected.Substring(7));
                GUILayout.Label(SeriesName(si), _titleStyle);
                GUILayout.Space(4f);
                GUILayout.Label(Bi("共 ", "Entries: ") + AbilityCodexDb.BySeries((AbilitySeries)si).Count + Bi(" 条", ""), _bodyStyle);
                GUILayout.Label(_pathMode || !_open[si]
                    ? Bi("在全图视图点击系列节点可展开条目。", "Switch to full map and click the series node to expand entries.")
                    : Bi("再次点击系列节点可收起。", "Click the series node again to collapse."), _smallStyle);
                return;
            }
            if (_selected.StartsWith("stage:"))
            {
                string[] parts = _selected.Split(':');
                CodexSkillSet set = AbilityCodexSkills.Of(parts[1]);
                if (set == null) return;
                CodexSkillStage st = set.StageAt(int.Parse(parts[2]));
                GUILayout.Label(st.Order + Bi(" 段 · ", " · ") + st.TierName, _smallStyle);
                GUILayout.Label(st.Name, _titleStyle);
                GUILayout.Space(4f);
                GUILayout.Label(st.Desc, _bodyStyle);
                GUILayout.Space(4f);
                GUILayout.Label(Bi("境界：", "Realm: ") + st.RealmGate, _smallStyle);
                GUILayout.Label(Bi("年数：", "Years: ") + st.YearsGate, _smallStyle);
                if (st.Capped) GUILayout.Label(Bi("该段为封顶形态。", "Final stage."), _smallStyle);
                return;
            }
            if (!_selected.StartsWith("entry:")) return;
            string id = _selected.Substring(6);
            AbilityCodexEntry e2 = AbilityCodexDb.Get(id);
            if (e2 == null) return;
            GUILayout.Label("#" + NumberOf(e2) + " " + DisplayName(e2), _titleStyle);
            GUILayout.Label(SeriesName((int)e2.Series) + " · " + e2.Tier + Bi(" 阶", " tier"), _smallStyle);
            GUILayout.Space(4f);
            if (!string.IsNullOrEmpty(e2.Mechanism)) GUILayout.Label(Bi("机制：", "Mechanism: ") + e2.Mechanism, _bodyStyle);
            if (!string.IsNullOrEmpty(e2.Scene)) GUILayout.Label(Bi("画面：", "Scene: ") + e2.Scene, _smallStyle);
            if (!string.IsNullOrEmpty(e2.CostText)) GUILayout.Label(Bi("代价：", "Cost: ") + e2.CostText, _smallStyle);
            if (!string.IsNullOrEmpty(e2.Counter)) GUILayout.Label(Bi("克制：", "Counter: ") + e2.Counter, _smallStyle);
            if (!string.IsNullOrEmpty(e2.Note)) GUILayout.Label(Bi("注：", "Note: ") + e2.Note, _smallStyle);

            CodexSkillSet sk = AbilityCodexSkills.Of(e2);
            if (sk == null) return;
            GUILayout.Space(6f);
            for (int k = 0; k < 3; k++)
            {
                CodexSkillStage st = sk.StageAt(k + 1);
                GUILayout.Label((k + 1) + Bi(" 段 ", " · ") + st.TierName + "　" + st.Name, _bodyStyle);
                GUILayout.Label(st.Desc, _smallStyle);
                GUILayout.Label(Bi("　境界 ", "  Realm ") + st.RealmGate + Bi(" ／ 年数 ", " / Years ") + st.YearsGate, _smallStyle);
            }
            GUILayout.Space(6f);
            if (!string.IsNullOrEmpty(sk.Passive)) GUILayout.Label(Bi("被动：", "Passive: ") + sk.Passive, _bodyStyle);
            if (!string.IsNullOrEmpty(sk.Trigger)) GUILayout.Label(Bi("触发：", "Trigger: ") + sk.Trigger, _smallStyle);
            if (!string.IsNullOrEmpty(sk.Combo)) GUILayout.Label(Bi("连携：", "Combo: ") + sk.Combo, _smallStyle);
            if (!string.IsNullOrEmpty(sk.MechanismRead)) GUILayout.Label(Bi("读数：", "Readout: ") + sk.MechanismRead, _smallStyle);
        }

        #endregion
    }
}
