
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
            Code.Core.Safe.Run("AbilityTreeWindow", () => { tier = Code.Data.CultivationData.GetRealmTier(_actor); });
            int stage = AbilityCodexStages.StageOf(_actor);

            string curName = cur != null ? DisplayName(cur) : null;
            string mark = !string.IsNullOrEmpty(curName) ? curName.Substring(0, 1) : UILocalization.Tr("道", "A");
            float wm = Mathf.Clamp(Screen.height * 0.34f, 170f, 280f);
            Color oldColor = GUI.color;
            GUI.color = Theme.InkWater;
            GUI.Label(new Rect(_headerRect.x + 4f, Screen.height * 0.30f, wm, wm), mark, _watermarkStyle);
            GUI.color = oldColor;

            float kickerH = Lh(10);
            GUI.Label(new Rect(_headerRect.x, _headerRect.y, _headerRect.width, kickerH),
                Bi("基因修炼 ／ 超能树", "GENE CULTIVATION  /  ABILITY TREE"), _kickerStyle);

            string title = cur != null ? AbilityCodexStages.NameOf(_actor) : Bi("超能体系", "Ability System");
            float textW = _headerRect.width - Mathf.Max(84f, Lh(24) * 3f);
            float displayH = Lh(30) + 4f;
            Rect tr = new Rect(_headerRect.x, _headerRect.y + kickerH + 2f, textW, displayH);
            GUI.Label(tr, title, _displayStyle);

            float brushW = Mathf.Min(_displayStyle.CalcSize(new GUIContent(title)).x + 18f, textW * 0.9f);
            DrawBrushLine(new Rect(_headerRect.x, tr.yMax - 3f, Mathf.Max(48f, brushW), 5f), Theme.AccentRed);

            string sub;
            if (cur != null)
            {
                string tierName = "";
                Code.Core.Safe.Run("AbilityTreeWindow", () => { tierName = UILocalization.GetTierName(tier); });
                string branchName = BranchNameOf(cur);
                sub = SeriesName((int)cur.Series) + (branchName.Length > 0 ? "　·　" + branchName : "")
                    + (string.IsNullOrEmpty(tierName) ? "" : "　·　" + tierName);
            }
            else
            {
                sub = Bi("尚未觉醒", "Not Awakened");
            }

            float smallH = Lh(12) + 2f;
            Rect sr = new Rect(_headerRect.x, tr.yMax + 4f, textW, smallH);
            GUI.color = Theme.DimText;
            GUI.Label(sr, sub, _smallStyle);

            int total = AbilityCodexDb.All != null ? AbilityCodexDb.All.Count : 0;
            int seriesCount = cur != null ? AbilityCodexDb.BySeries(cur.Series).Count : 0;
            string stats = Bi("段", "Stage") + " " + stage + " / 3　　"
                + Bi("图鉴", "Codex") + " " + total + "　　"
                + Bi("本系", "Series") + " " + seriesCount;
            GUI.color = Theme.BodyText;
            GUI.Label(new Rect(_headerRect.x, sr.yMax + 2f, textW, smallH), stats, _smallStyle);
            GUI.color = Color.white;

            float emblem = Mathf.Max(56f, Lh(12) * 3f);
            Rect er = new Rect(_headerRect.xMax - emblem, _headerRect.y + 6f, emblem, emblem);
            DSUIRoundArt.DrawRound(er, Theme.PanelSoft, 4f);
            DrawCornerMarks(new Rect(er.x - 3f, er.y - 3f, er.width + 6f, er.height + 6f), Theme.Border, 9f);

            // 徽记优先用该超能自己的纹章图标（ability_icons 那套 512 深红火纹），
            // 找不到才回落到旧特效图元，再没有才显示首字。
            Sprite art = cur != null ? AbilityIconCache.Get(cur.Id) : null;
            if (art == null) art = cur != null ? AbilityCodexArt.TryResolve(cur.Art) : null;
            if (art != null)
            {
                Rect ir = new Rect(er.x + 7f, er.y + 7f, er.width - 14f, er.height - 14f);
                DrawSprite(ir, art, new Color(1f, 1f, 1f, 0.92f));
            }
            else
            {
                string glyph = !string.IsNullOrEmpty(curName) ? curName.Substring(0, 1) : "✦";
                var glyphStyle = new GUIStyle(_titleStyle) { fontSize = Code.Core.GeneCultivationConfig.ScaleFont(24), alignment = TextAnchor.MiddleCenter };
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

            // 承用状态：与 HUD 同一份取数，树里也能看到这个单位背着多少代价。
            _statusView.Refresh(_actor, true);
            if (_statusView.Visible)
            {
                GUILayout.Label(Bi("承 用", "COST"), _navTitleStyle);
                GUILayout.Space(2f);
                Rect costLine = GUILayoutUtility.GetRect(innerW, 3f);
                DrawBrushLine(new Rect(costLine.x, costLine.y, 42f, 3f), Theme.LineGray);
                GUILayout.Space(7f);
                float stripH = CultivationStatusView.Height(1f);
                Rect stripArea = GUILayoutUtility.GetRect(innerW, stripH);
                _statusView.Draw(stripArea, 1f);
                GUILayout.Space(18f);
            }

            GUILayout.Label(Bi("菜 单", "MENU"), _navMenuStyle);
            GUILayout.Space(2f);
            Rect headLine = GUILayoutUtility.GetRect(innerW, 4f);
            DrawBrushLine(new Rect(headLine.x, headLine.y, 58f, 4f), Theme.AccentRed);
            GUILayout.Space(16f);

            DrawNavButton(_pathMode, Bi("路径视图", "Path View"), SetPathMode);
            DrawNavButton(!_pathMode, Bi("全图视图", "Full Map"), SetFullMap);
            DrawNavButton(false, Bi("重置视图", "Reset View"), ResetView);
            DrawNavButton(false, BackButtonLabel(), BackAbility, _actor != null && _abilityHistory.CanBack);

            // 缩放控制：滚轮/双指之外再给显式加减，缩放百分比直接可读。
            GUILayout.Space(8f);
            float zoomRowGap = 6f;
            Rect zoomRow = GUILayoutUtility.GetRect(innerW, Mathf.Max(30f, Lh(12) + 12f));
            float zoomBtnW = (zoomRow.width - zoomRowGap) * 0.5f;
            DrawZoomButton(new Rect(zoomRow.x + 12f, zoomRow.y, zoomBtnW - 12f, zoomRow.height), "－  " + Bi("缩小", "Zoom Out"), 0.8f);
            DrawZoomButton(new Rect(zoomRow.x + zoomBtnW + zoomRowGap, zoomRow.y, zoomBtnW, zoomRow.height), "＋  " + Bi("放大", "Zoom In"), 1.25f);
            GUILayout.Space(2f);
            Rect zoomInfo = GUILayoutUtility.GetRect(innerW, Mathf.Max(24f, Lh(12) + 6f));
            Color __zoomOld = GUI.color;
            GUI.color = Theme.DimText;
            GUI.Label(new Rect(zoomInfo.x + 12f, zoomInfo.y, zoomInfo.width - 24f, zoomInfo.height),
                Bi("缩放 ", "Zoom ") + Mathf.RoundToInt(_zoom * 100f) + "%", _smallStyle);
            GUI.color = __zoomOld;

            GUILayout.Space(22f);
            GUILayout.Label(Bi("在册系", "In Codex"), _navTitleStyle);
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
                if (count <= 0) continue;   // 未成篇的系不占位，点进去只有空的

                Rect row = GUILayoutUtility.GetRect(innerW, Mathf.Max(30f, Lh(13) + 12f));
                DrawNavInk(row, active);
                if (current) DrawRect(new Rect(row.x + 8f, row.y + row.height * 0.5f - 2.5f, 5f, 5f), Theme.AccentRed);

                float cntW = Mathf.Max(34f, Lh(12) * 2.2f);
                Rect lr = new Rect(row.x + (current ? 22f : 12f), row.y, row.width - cntW - 12f, row.height);
                GUI.Label(lr, SeriesName(si), active ? _navItemActive : _navItemNormal);

                Rect cr = new Rect(row.xMax - cntW, row.y, cntW, row.height);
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
            Rect closeRow = GUILayoutUtility.GetRect(innerW, Mathf.Max(30f, Lh(13) + 12f));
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

        private void DrawNavInk(Rect row, bool active)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (active)
            {
                Color ink = Theme.AccentRed;
                DrawRect(new Rect(row.x, row.y + 2f, row.width, row.height - 4f), new Color(ink.r, ink.g, ink.b, 0.13f));
                DrawRect(new Rect(row.x, row.y + 4f, 2f, row.height - 8f), ink);
                DrawBrushLine(new Rect(row.x + 12f, row.yMax - 4f, row.width * 0.55f, 2f),
                    new Color(ink.r, ink.g, ink.b, 0.55f));
            }
            else if (row.Contains(Event.current.mousePosition))
                DrawRect(new Rect(row.x, row.y + 2f, row.width, row.height - 4f), Theme.InkWater);
        }

        private void DrawNavButton(bool pActive, string pLabel, Action pOnClick, bool pEnabled = true)
        {
            Rect row = GUILayoutUtility.GetRect(_navRect.width - 36f, Mathf.Max(32f, Lh(13) + 14f));
            if (!pEnabled)
            {
                // 置灰但仍占同一行、同一控件数，Layout/Repaint 两遍序列一致；点击无效。
                Color __old = GUI.color;
                GUI.color = Theme.FaintText;
                GUI.Label(new Rect(row.x + 12f, row.y, row.width - 24f, row.height), pLabel, _navItemNormal);
                GUI.color = __old;
                return;
            }
            DrawNavInk(row, pActive);

            GUI.Label(new Rect(row.x + 12f, row.y, row.width - 24f, row.height), pLabel,
                pActive ? _navItemActive : _navItemNormal);

            if (Event.current.type == EventType.MouseDown && Event.current.button == 0
                && row.Contains(Event.current.mousePosition))
            {
                pOnClick();
                Event.current.Use();
            }
        }

        #region 换超能（玩家手动给单位换主超能）

        /// <summary>该条目是否就是这个单位当前的主超能。</summary>
        private bool IsCurrentAbility(string pEntryId)
        {
            if (_actor == null || string.IsNullOrEmpty(pEntryId)) return false;
            return AbilityCodexIdentity.GetId(_actor) == pEntryId;
        }

        /// <summary>换超能按钮文案：已是当前超能 → 「当前超能」，否则 → 「换用该超能」。</summary>
        private string SwitchButtonLabel(string pEntryId)
        {
            return IsCurrentAbility(pEntryId)
                ? Bi("当前超能", "Current")
                : Bi("换用该超能", "Use This");
        }

        /// <summary>
        /// 把单位主超能真的换成 <paramref name="pEntryId"/>。
        /// 口径（用户拍板）：这是玩家手动换超能，不卡亲和/基因门槛；只有"没有单位 / 条目不存在"才不写。
        /// 成功时把切换前的主超能压进历史栈，供「返回上一个超能」撤销。
        /// </summary>
        private bool TrySwitchAbility(string pEntryId)
        {
            if (_actor == null)
            {
                Notice(Bi("当前没有可换超能的单位", "No unit to switch"));
                return false;
            }
            AbilityCodexEntry entry = AbilityCodexDb.Get(pEntryId);
            if (entry == null)
            {
                Notice(Bi("找不到这个超能", "Ability not found"));
                return false;
            }
            string prev = AbilityCodexIdentity.GetId(_actor);
            if (prev == pEntryId)
            {
                Notice(Bi("已经是当前超能：", "Already current: ") + DisplayName(entry));
                return false;
            }
            _abilityHistory.Push(prev);
            AbilityCodexIdentity.Set(_actor, pEntryId);

            // 视图跟随：当前系高亮、全图里展开该系与该支、详情卡锁在该条目上。
            int si = (int)entry.Series;
            _selectedSeries = si;
            if (si >= 0 && si < _open.Length) _open[si] = true;
            string bid = AbilityCodexBranches.BranchIdOf(entry);
            _openBranch = bid != null ? BranchKey(si, bid) : "";
            if (!_pathMode && bid != null) FocusBranch(si, bid);
            QueueSelect("entry:" + pEntryId);
            QueueCollapse(false);
            InvalidateLayout();
            Notice(Bi("已换为：", "Switched to: ") + DisplayName(entry));
            return true;
        }

        /// <summary>「返回上一个超能」按钮文案；空栈时置灰不带目标名。</summary>
        private string BackButtonLabel()
        {
            string target = _abilityHistory.Peek();
            if (string.IsNullOrEmpty(target))
                return Bi("← 返回上一个超能", "← Previous Ability");
            AbilityCodexEntry e = AbilityCodexDb.Get(target);
            string name = e != null ? DisplayName(e) : target;
            return Bi("← 返回上一个超能：", "← Previous: ") + name;
        }

        /// <summary>弹出历史栈顶，把主超能切回去（等于撤销刚才那次换超能）。</summary>
        private void BackAbility()
        {
            if (_actor == null || !_abilityHistory.CanBack)
            {
                Notice(Bi("没有可返回的超能", "No previous ability"));
                return;
            }
            string target = _abilityHistory.Back();
            AbilityCodexEntry entry = AbilityCodexDb.Get(target);
            if (entry == null)
            {
                Notice(Bi("上一个超能已不存在", "Previous ability missing"));
                return;
            }
            AbilityCodexIdentity.Set(_actor, target);
            int si = (int)entry.Series;
            _selectedSeries = si;
            if (si >= 0 && si < _open.Length) _open[si] = true;
            string bid = AbilityCodexBranches.BranchIdOf(entry);
            _openBranch = bid != null ? BranchKey(si, bid) : "";
            if (!_pathMode && bid != null) FocusBranch(si, bid);
            QueueSelect("entry:" + target);
            QueueCollapse(false);
            InvalidateLayout();
            Notice(Bi("已换回：", "Reverted to: ") + DisplayName(entry));
        }

        /// <summary>屏幕上画一条短提示（显式 Rect，不进 GUILayout 序列，避免布局数量变化）。</summary>
        private void DrawNotice()
        {
            if (_noticeT <= 0f || string.IsNullOrEmpty(_notice)) return;
            float w = Mathf.Min(360f, Screen.width * 0.5f);
            float noticeH = Lh(12) + 4f;
            Rect r = new Rect(_cardRect.x, _cardRect.y - noticeH - 2f, w, noticeH);
            Color __old = GUI.color;
            GUI.color = Theme.AccentRed;
            GUI.Label(r, "· " + _notice, _smallStyle);
            GUI.color = __old;
        }

        #endregion

        private void DrawZoomButton(Rect pRect, string pLabel, float pFactor)
        {
            bool hover = pRect.Contains(Event.current.mousePosition);
            Color __old = GUI.color;
            if (hover) DrawRect(new Rect(pRect.x, pRect.yMax - 2f, pRect.width, 1f), Theme.AccentRed);
            GUI.color = hover ? Theme.TitleText : Theme.BodyText;
            GUI.Label(new Rect(pRect.x + 6f, pRect.y, pRect.width - 12f, pRect.height), pLabel, _smallStyle);
            GUI.color = __old;
            if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && pRect.Contains(Event.current.mousePosition))
            {
                ZoomBy(pFactor);
                Event.current.Use();
            }
        }

        /// <summary>以视口中心为锚点缩放一档。</summary>
        private void ZoomBy(float pFactor)
        {
            ApplyZoomAt(ViewCenter(), pFactor);
        }

        private void SetPathMode()
        {
            _pathMode = true;
            _zoom = 1f;
            _pan = Vector2.zero;
            _openBranch = "";
            AbilityCodexEntry cur = AbilityCodexIdentity.Get(_actor);
            QueueSelect(cur != null ? "entry:" + cur.Id : "");
            _selectedSeries = cur != null ? (int)cur.Series : -1;
            InvalidateLayout();
        }

        private void SetFullMap()
        {
            _pathMode = false;
            _zoom = FitRingZoom();
            _pan = Vector2.zero;
            InvalidateLayout();
        }

        private void ResetView()
        {
            if (_pathMode || _selectedSeries < 0 || _selectedSeries >= _open.Length || !_open[_selectedSeries])
            {
                _zoom = _pathMode ? 1f : FitRingZoom();
                _pan = Vector2.zero;
                return;
            }
            int si = _selectedSeries;
            if (!string.IsNullOrEmpty(_openBranch) && _openBranch.StartsWith(si + ":"))
                FocusBranch(si, _openBranch.Substring(_openBranch.IndexOf(':') + 1));
            else
                FocusSeries(si);
        }

        private void OnSeriesClicked(int pSi)
        {
            _selectedSeries = pSi;
            QueueSelect("series:" + pSi);
            if (_pathMode)
            {
                _pathMode = false;
                for (int i = 0; i < _open.Length; i++) _open[i] = false;
                _open[pSi] = true;
                _openBranch = "";
                InvalidateLayout();
                FocusSeries(pSi);
            }
            else
            {
                OpenOnly(pSi);
                if (_open[pSi]) FocusSeries(pSi);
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
                QueueCollapse(false);
                Event.current.Use();
            }
        }

        private void DrawCardExpanded()
        {
            DrawRect(_cardRect, Theme.PanelBg);
            DrawRect(new Rect(_cardRect.x, _cardRect.y, 2f, _cardRect.height), Theme.AccentRed);
            DrawCornerMarks(new Rect(_cardRect.x - 4f, _cardRect.y - 4f, _cardRect.width + 8f, _cardRect.height + 8f),
                Theme.Border, 14f);

            float topRowH = Mathf.Max(24f, Lh(12) + 8f);
            float numW = Mathf.Max(92f, Lh(22) * 2.4f);
            if (_selected.StartsWith("entry:"))
            {
                AbilityCodexEntry e = AbilityCodexDb.Get(_selected.Substring(6));
                if (e != null)
                {
                    GUI.Label(new Rect(_cardRect.xMax - numW - 16f, _cardRect.y + (topRowH - Lh(22)) * 0.5f, numW, Lh(22)),
                        "#" + NumberOf(e), _indexStyle);
                }
            }

            string collapseText = "▼ " + Bi("收起", "Hide");
            float collapseW = Mathf.Max(56f, _smallStyle.CalcSize(new GUIContent(collapseText)).x + 8f);
            Rect collapseBtn = new Rect(_cardRect.x + 10f, _cardRect.y + (topRowH - Lh(12)) * 0.5f, collapseW, Lh(12));
            GUI.Label(collapseBtn, collapseText, _smallStyle);
            if (Event.current.type == EventType.MouseDown && Event.current.button == 0
                && collapseBtn.Contains(Event.current.mousePosition))
            {
                QueueCollapse(true);
                Event.current.Use();
            }

            // 换超能按钮：与「收起」同一行靠右，落在 #编号（xMax-108 起、宽 92）左侧，不重叠。
            if (_selected.StartsWith("entry:"))
            {
                string switchId = _selected.Substring(6);
                string switchLabel = SwitchButtonLabel(switchId);
                float switchW = Mathf.Max(100f, _smallStyle.CalcSize(new GUIContent(switchLabel)).x + 16f);
                float switchH = Mathf.Max(21f, Lh(12) + 4f);
                float switchX = _cardRect.xMax - numW - 34f - switchW;
                Rect switchBtn = new Rect(switchX, _cardRect.y + (topRowH - switchH) * 0.5f, switchW, switchH);
                bool usable = _actor != null && AbilityCodexDb.Get(switchId) != null && !IsCurrentAbility(switchId);
                Color __old = GUI.color;
                GUI.color = usable ? Theme.AccentRed : Theme.FaintText;
                DrawRect(new Rect(switchBtn.x, switchBtn.y, switchBtn.width, 1f), GUI.color);
                DrawRect(new Rect(switchBtn.x, switchBtn.yMax - 1f, switchBtn.width, 1f), GUI.color);
                DrawRect(new Rect(switchBtn.x, switchBtn.y, 1f, switchBtn.height), GUI.color);
                DrawRect(new Rect(switchBtn.xMax - 1f, switchBtn.y, 1f, switchBtn.height), GUI.color);
                GUI.Label(new Rect(switchBtn.x + 6f, switchBtn.y, switchBtn.width - 12f, switchBtn.height),
                    switchLabel, _smallStyle);
                GUI.color = __old;
                if (usable && Event.current.type == EventType.MouseDown && Event.current.button == 0
                    && switchBtn.Contains(Event.current.mousePosition))
                {
                    TrySwitchAbility(switchId);
                    Event.current.Use();
                }
            }

            float cardTop = topRowH + 10f;
            Rect cardArea = new Rect(_cardRect.x + 18f, _cardRect.y + cardTop, _cardRect.width - 36f, _cardRect.height - cardTop - 14f);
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
                if (AbilityCodexBranches.For((AbilitySeries)si).Count > 0)
                    GUILayout.Label(Bi("该系分有分支节点，点击外侧分支可展开条目。", "This series has branch nodes; click a branch to expand its entries."), _smallStyle);
                else
                    GUILayout.Label(_pathMode || !_open[si]
                        ? Bi("在全图视图点击系列节点可展开条目。", "Switch to full map and click the series node to expand entries.")
                        : Bi("再次点击系列节点可收起。", "Click the series node again to collapse."), _smallStyle);
                return;
            }
            if (_selected.StartsWith("branch:"))
            {
                // branch:<系列序号>:<分支id>
                string[] parts = _selected.Split(':');
                if (parts.Length < 3) return;
                int si = int.Parse(parts[1]);
                AbilityBranchDef def = AbilityCodexBranches.Find((AbilitySeries)si, parts[2]);
                if (def == null) return;
                GUILayout.Label(SeriesName(si) + " · " + BranchName(def), _titleStyle);
                GUILayout.Space(4f);
                GUILayout.Label(Bi("共 ", "Entries: ") + AbilityCodexBranches.InBranch(def).Count + Bi(" 条", ""), _bodyStyle);
                GUILayout.Label(_openBranch == def.Key
                    ? Bi("再次点击分支节点可收起条目。", "Click the branch node again to collapse.")
                    : Bi("点击分支节点可展开该支条目。", "Click the branch node to expand its entries."), _smallStyle);
                return;
            }
            if (_selected.StartsWith("stage:"))
            {
                string[] parts = _selected.Split(':');
                if (UILocalization.IsEnglishUI) { GUILayout.Label("Stage " + parts[2], _titleStyle); return; }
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
            string __branch = BranchNameOf(e2);
            bool __held = _actor != null && AbilityCodexIdentity.GetId(_actor) == e2.Id;
            string __tierText = e2.Tier + Bi(" 阶", " tier");
            if (__held) __tierText = Bi("当前 ", "now ") + AbilityCodexIdentity.GetTier(_actor) + Bi(" 阶", " tier") + " / " + Bi("初始 ", "base ") + __tierText;
            GUILayout.Label(SeriesName((int)e2.Series) + (__branch.Length > 0 ? " · " + __branch : "") + " · " + __tierText, _smallStyle);
            string __stored = __held ? AbilityCodexIdentity.GetQuality(_actor) : null;
            GUILayout.Label(AbilityQuality.QualityLabel(e2, __stored), _smallStyle);
            string __hier = AbilityHierarchy.SummaryLine(e2);
            if (!string.IsNullOrEmpty(__hier)) GUILayout.Label(__hier, _smallStyle);
            GUILayout.Space(4f);
            if (!UILocalization.IsEnglishUI)
            {
                if (!string.IsNullOrEmpty(e2.Appraisal))
                {
                    GUIStyle __aq = new GUIStyle(_smallStyle) { fontStyle = FontStyle.Italic };
                    GUILayout.Label(Bi("评语：", "Appraisal: ") + "—— 「" + e2.Appraisal + "」", __aq);
                }
                if (!string.IsNullOrEmpty(e2.Mechanism)) GUILayout.Label(Bi("机制：", "Mechanism: ") + e2.Mechanism, _bodyStyle);
                if (!string.IsNullOrEmpty(e2.Scene)) GUILayout.Label(Bi("画面：", "Scene: ") + e2.Scene, _smallStyle);
                if (!string.IsNullOrEmpty(e2.CostText)) GUILayout.Label(Bi("代价：", "Cost: ") + e2.CostText, _smallStyle);
                if (!string.IsNullOrEmpty(e2.Counter)) GUILayout.Label(Bi("克制：", "Counter: ") + e2.Counter, _smallStyle);
                if (!string.IsNullOrEmpty(e2.Note)) GUILayout.Label(Bi("注：", "Note: ") + e2.Note, _smallStyle);
            }
            else
            {
                // 非中文界面：长文本仅中文源，改显英文数值摘要。
                GUILayout.Label(AbilityCodexDisplay.EnglishSummary(e2), _bodyStyle);
            }

            CodexSkillSet sk = AbilityCodexSkills.Of(e2);
            if (sk == null || UILocalization.IsEnglishUI) return;
            GUILayout.Space(6f);
            string prevStageGate = null;
            for (int k = 0; k < 3; k++)
            {
                CodexSkillStage st = sk.StageAt(k + 1);
                GUILayout.Label((k + 1) + Bi(" 段 ", " · ") + st.TierName + "　" + st.Name, _bodyStyle);
                GUILayout.Label(st.Desc, _smallStyle);
                string stageGateKey = st.RealmGate + "|" + st.YearsGate;
                if (stageGateKey != prevStageGate)
                    GUILayout.Label(Bi("　境界 ", "  Realm ") + st.RealmGate + Bi(" ／ 年数 ", " / Years ") + st.YearsGate, _smallStyle);
                prevStageGate = stageGateKey;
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
