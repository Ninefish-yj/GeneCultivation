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

            // 大字水印：当前超能首字，压在树图后方
            string mark = cur != null && cur.Name.Length > 0 ? cur.Name.Substring(0, 1) : "道";
            float wm = Mathf.Clamp(Screen.height * 0.34f, 170f, 280f);
            Color oldColor = GUI.color;
            GUI.color = Theme.InkWater;
            GUI.Label(new Rect(_headerRect.x + 4f, Screen.height * 0.30f, wm, wm), mark, _watermarkStyle);
            GUI.color = oldColor;

            // 顶部小字：项目名 / 窗口名
            GUI.Label(new Rect(_headerRect.x, _headerRect.y, _headerRect.width, 14f),
                Bi("基因修炼 ／ 超能树", "GENE CULTIVATION  /  ABILITY TREE"), _kickerStyle);

            string title = cur != null ? AbilityCodexStages.NameOf(_actor) : Bi("超能体系", "Ability System");
            float textW = _headerRect.width - 84f;
            Rect tr = new Rect(_headerRect.x, _headerRect.y + 18f, textW, 42f);
            GUI.Label(tr, title, _displayStyle);

            // 标题下的红笔拖锋
            float brushW = Mathf.Min(_displayStyle.CalcSize(new GUIContent(title)).x + 18f, textW * 0.9f);
            DrawBrushLine(new Rect(_headerRect.x, tr.yMax - 3f, Mathf.Max(48f, brushW), 5f), Theme.AccentRed);

            string sub;
            if (cur != null)
            {
                string tierName = "";
                try { tierName = UILocalization.GetTierName(tier); } catch { }
                sub = SeriesName((int)cur.Series) + (string.IsNullOrEmpty(tierName) ? "" : "　·　" + tierName);
            }
            else
            {
                sub = Bi("尚未觉醒", "Not Awakened");
            }

            Rect sr = new Rect(_headerRect.x, tr.yMax + 8f, textW, 18f);
            GUI.color = Theme.DimText;
            GUI.Label(sr, sub, _smallStyle);

            int total = AbilityCodexDb.All != null ? AbilityCodexDb.All.Count : 0;
            int seriesCount = cur != null ? AbilityCodexDb.BySeries(cur.Series).Count : 0;
            string stats = Bi("段", "Stage") + " " + stage + " / 3　　"
                + Bi("图鉴", "Codex") + " " + total + "　　"
                + Bi("本系", "Series") + " " + seriesCount;
            GUI.color = Theme.BodyText;
            GUI.Label(new Rect(_headerRect.x, sr.yMax + 4f, textW, 18f), stats, _smallStyle);
            GUI.color = Color.white;

            // 右上：方形墨印，贴当前超能图元
            float emblem = 56f;
            Rect er = new Rect(_headerRect.xMax - emblem, _headerRect.y + 6f, emblem, emblem);
            DSUIRoundArt.DrawRound(er, Theme.PanelSoft, 4f);
            DrawCornerMarks(new Rect(er.x - 3f, er.y - 3f, er.width + 6f, er.height + 6f), Theme.Border, 9f);

            Sprite art = cur != null ? AbilityCodexArt.TryResolve(cur.Art) : null;
            if (art != null)
            {
                Rect ir = new Rect(er.x + 7f, er.y + 7f, er.width - 14f, er.height - 14f);
                DrawSprite(ir, art, new Color(1f, 1f, 1f, 0.92f));
            }
            else
            {
                string glyph = cur != null && cur.Name.Length > 0 ? cur.Name.Substring(0, 1) : "✦";
                var glyphStyle = new GUIStyle(_titleStyle) { fontSize = 24, alignment = TextAnchor.MiddleCenter };
                GUI.Label(er, glyph, glyphStyle);
            }
        }

        #endregion

        #region 右侧导航

        private void DrawNav()
        {
            DrawRect(_navRect, Theme.NavBg);
            DrawRect(new Rect(_navRect.x, 0f, 1f, Screen.height), Theme.BorderDim);

            float innerW = _navRect.width - 36f;
            GUILayout.BeginArea(new Rect(_navRect.x + 18f, 22f, innerW, Screen.height - 44f));
            GUILayout.BeginVertical();

            GUILayout.Label(Bi("菜 单", "MENU"), _navMenuStyle);
            GUILayout.Space(2f);
            Rect headLine = GUILayoutUtility.GetRect(innerW, 4f);
            DrawBrushLine(new Rect(headLine.x, headLine.y, 58f, 4f), Theme.AccentRed);
            GUILayout.Space(16f);

            DrawNavButton(_pathMode, Bi("路径视图", "Path View"), SetPathMode);
            DrawNavButton(!_pathMode, Bi("全图视图", "Full Map"), SetFullMap);
            DrawNavButton(false, Bi("聚焦当前", "Focus Current"), FocusCurrent);
            DrawNavButton(false, Bi("重置视图", "Reset View"), ResetView);

            GUILayout.Space(22f);
            GUILayout.Label(Bi("十二系", "Series"), _navTitleStyle);
            GUILayout.Space(2f);
            Rect seriesLine = GUILayoutUtility.GetRect(innerW, 3f);
            DrawBrushLine(new Rect(seriesLine.x, seriesLine.y, 42f, 3f), Theme.LineGray);
            GUILayout.Space(8f);

            AbilityCodexEntry cur = AbilityCodexIdentity.Get(_actor);
            Rect navArea = new Rect(_navRect.x + 18f, 22f, innerW, Screen.height - 44f);
            _navScroll = DSTouchScroll.Handle(GUILayout.BeginScrollView(_navScroll, false, true), navArea);
            for (int i = 0; i < 12; i++)
            {
                int si = i;
                bool active = _selectedSeries == si;
                bool current = cur != null && (int)cur.Series == si;
                int count = AbilityCodexDb.BySeries((AbilitySeries)si).Count;

                Rect row = GUILayoutUtility.GetRect(innerW, 30f);
                if (active)
                {
                    DrawRect(new Rect(row.x, row.y + 2f, 2f, row.height - 4f), Theme.AccentRed);
                    DrawBrushLine(new Rect(row.x + 12f, row.yMax - 3f, row.width * 0.55f, 2f),
                        new Color(Theme.AccentRed.r, Theme.AccentRed.g, Theme.AccentRed.b, 0.55f));
                }
                if (current) DrawRect(new Rect(row.x + 8f, row.y + row.height * 0.5f - 2.5f, 5f, 5f), Theme.AccentRed);

                Rect lr = new Rect(row.x + (current ? 22f : 12f), row.y, row.width - 46f, row.height);
                GUI.Label(lr, SeriesName(si), active ? _navItemActive : _navItemNormal);

                Rect cr = new Rect(row.xMax - 34f, row.y, 34f, row.height);
                GUI.color = active ? Theme.DimText : Theme.FaintText;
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
            Rect closeRow = GUILayoutUtility.GetRect(innerW, 30f);
            GUI.Label(new Rect(closeRow.x + 12f, closeRow.y, closeRow.width, closeRow.height),
                Bi("关闭", "Close"), _navItemNormal);
            if (Event.current.type == EventType.MouseDown && Event.current.button == 0
                && closeRow.Contains(Event.current.mousePosition))
            {
                Hide();
                Event.current.Use();
            }
            GUILayout.Space(10f);

            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        private void DrawNavButton(bool pActive, string pLabel, Action pOnClick)
        {
            Rect row = GUILayoutUtility.GetRect(_navRect.width - 36f, 32f);
            if (pActive)
            {
                DrawRect(new Rect(row.x, row.y + 4f, 2f, row.height - 8f), Theme.AccentRed);
                DrawBrushLine(new Rect(row.x + 12f, row.yMax - 4f, row.width * 0.5f, 2f),
                    new Color(Theme.AccentRed.r, Theme.AccentRed.g, Theme.AccentRed.b, 0.5f));
            }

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
            _zoom = 0.55f;
            _pan = Vector2.zero;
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
            _zoom = _pathMode ? 1f : 0.55f;
            _pan = Vector2.zero;
        }

        private void OnSeriesClicked(int pSi)
        {
            _selectedSeries = pSi;
            _selected = "series:" + pSi;
            if (_pathMode)
            {
                _pathMode = false;
                _open[pSi] = true;
                _zoom = 0.55f;
                _pan = Vector2.zero;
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
            bool collapsed = _cardCollapsed || string.IsNullOrEmpty(_selected);
            if (collapsed) DrawCardCollapsed();
            else DrawCardExpanded();
        }

        /// <summary>折叠态：仅保留底部一条窄提示栏，腾出空间给树节点（可见且可点击）</summary>
        private void DrawCardCollapsed()
        {
            DrawRect(_cardRect, Theme.PanelBg);
            DrawRect(new Rect(_cardRect.x, _cardRect.y, 2f, _cardRect.height), Theme.AccentRed);
            DrawCornerMarks(new Rect(_cardRect.x - 4f, _cardRect.y - 4f, _cardRect.width + 8f, _cardRect.height + 8f),
                Theme.Border, 10f);

            bool hasSel = !string.IsNullOrEmpty(_selected);
            string hint = hasSel
                ? Bi("详情已折叠 · 点击展开", "Detail collapsed · click to expand")
                : Bi("未选中 · 点击树节点查看详情", "No selection · click a node for detail");
            GUI.Label(new Rect(_cardRect.x + 16f, _cardRect.y, _cardRect.width - 56f, _cardRect.height),
                hint, _cardHintStyle);
            if (hasSel)
                GUI.Label(new Rect(_cardRect.xMax - 30f, _cardRect.y, 24f, _cardRect.height), "▶", _chevronStyle);

            if (hasSel && Event.current.type == EventType.MouseDown && Event.current.button == 0
                && _cardRect.Contains(Event.current.mousePosition))
            {
                _cardCollapsed = false;
                Event.current.Use();
            }
        }

        /// <summary>展开态：完整详情 + 左上折叠按钮</summary>
        private void DrawCardExpanded()
        {
            DrawRect(_cardRect, Theme.PanelBg);
            DrawRect(new Rect(_cardRect.x, _cardRect.y, 2f, _cardRect.height), Theme.AccentRed);
            DrawCornerMarks(new Rect(_cardRect.x - 4f, _cardRect.y - 4f, _cardRect.width + 8f, _cardRect.height + 8f),
                Theme.Border, 14f);

            // 条目编号水印，呼应参考图的巨大编号
            if (_selected.StartsWith("entry:"))
            {
                AbilityCodexEntry e = AbilityCodexDb.Get(_selected.Substring(6));
                if (e != null)
                {
                    GUI.Label(new Rect(_cardRect.xMax - 108f, _cardRect.y + 6f, 92f, 28f),
                        "#" + NumberOf(e), _indexStyle);
                }
            }

            // 左上折叠按钮（与右侧编号水印左右分离，互不遮挡）
            Rect collapseBtn = new Rect(_cardRect.x + 10f, _cardRect.y + 7f, 56f, 20f);
            GUI.Label(collapseBtn, "▼ " + Bi("收起", "Hide"), _smallStyle);
            if (Event.current.type == EventType.MouseDown && Event.current.button == 0
                && collapseBtn.Contains(Event.current.mousePosition))
            {
                _cardCollapsed = true;
                Event.current.Use();
            }

            Rect cardArea = new Rect(_cardRect.x + 18f, _cardRect.y + 30f, _cardRect.width - 36f, _cardRect.height - 44f);
            GUILayout.BeginArea(cardArea);
            _cardScroll = DSTouchScroll.Handle(GUILayout.BeginScrollView(_cardScroll, false, true), cardArea);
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
