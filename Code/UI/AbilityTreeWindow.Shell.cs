
using System;
using Code.Combat.Fx;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    public partial class AbilityTreeWindow
    {
        #region 标题区

        private void DrawLineLabel(Rect r, string text, GUIStyle style, string key)
        {
            var content = new GUIContent(text);
            Vector2 size = style.CalcSize(content);
            float ratio = Mathf.Min(1f, Mathf.Min(r.width / Mathf.Max(1f, size.x), r.height / Mathf.Max(1f, size.y)));
            int px = Mathf.Max(9, Mathf.FloorToInt(style.fontSize * ratio));
            GUI.Label(r, content, ScaledStyle(key, style, px));
        }

        private void DrawHeader()
        {
            AbilityCodexEntry cur = AbilityCodexIdentity.Get(_actor);
            int tier = 0;
            Code.Core.Safe.Run("AbilityTreeWindow", () => { tier = Code.Data.CultivationData.GetRealmTier(_actor); });
            int stage = AbilityCodexStages.StageOf(_actor);

            string curName = cur != null ? DisplayName(cur) : null;
            string mark = !string.IsNullOrEmpty(curName) ? curName.Substring(0, 1) : UILocalization.Tr("道", "A");
            float wm = _headerRect.height;
            Color oldColor = GUI.color;
            GUI.color = Theme.InkWater;
            GUI.Label(new Rect(_headerRect.x, _headerRect.y, wm, wm), mark,
                ScaledStyle("watermark", _watermarkStyle, Mathf.RoundToInt(wm)));
            GUI.color = oldColor;

            float emblem = Mathf.Min(_headerRect.width * 0.21f, _headerRect.height * 0.54f);
            float textW = _headerRect.width - emblem - 12f;
            float kickerH = _headerRect.height * 0.17f;
            DrawLineLabel(new Rect(_headerRect.x, _headerRect.y, textW, kickerH),
                Bi("基因修炼 ／ 超能树", "GENE CULTIVATION  /  ABILITY TREE"), _kickerStyle, "kicker");

            string title = cur != null ? AbilityCodexStages.NameOf(_actor) : Bi("超能体系", "Ability System");
            float displayH = _headerRect.height * 0.4f;
            Rect tr = new Rect(_headerRect.x, _headerRect.y + kickerH + 2f, textW, displayH);
            DrawLineLabel(tr, title, _displayStyle, "display");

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

            float smallH = (_headerRect.yMax - tr.yMax - 6f) * 0.5f;
            Rect sr = new Rect(_headerRect.x, tr.yMax + 4f, _headerRect.width, smallH);
            DrawLineLabel(sr, sub, _smallStyle, "meta");

            int total = AbilityCodexDb.All != null ? AbilityCodexDb.All.Count : 0;
            int seriesCount = cur != null ? AbilityCodexDb.BySeries(cur.Series).Count : 0;
            string stats = Bi("段", "Stage") + " " + stage + " / 3　　"
                + Bi("图鉴", "Codex") + " " + total + "　　"
                + Bi("本系", "Series") + " " + seriesCount;
            DrawLineLabel(new Rect(_headerRect.x, sr.yMax + 2f, _headerRect.width, smallH), stats, _smallStyle, "meta");
            Rect er = new Rect(_headerRect.xMax - emblem - 3f, _headerRect.y + 3f, emblem, emblem);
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
            DrawRect(new Rect(_navRect.x, _navRect.y, 1f, _navRect.height), Theme.BorderDim);

            // 整列共享一个滚动区，关闭键独立固定在安全区内。
            float pad = Mathf.Min(16f, _navRect.width * 0.06f);
            float closeH = Mathf.Max(34f, Lh(13) + 10f);
            Rect closeRow = new Rect(_navRect.x + pad, _navRect.yMax - pad - closeH, _navRect.width - pad * 2f, closeH);
            if (CosmicWidgets.PillButton(closeRow, Bi("关闭", "Close"), 13)) Hide();
            Rect navArea = new Rect(closeRow.x, _navRect.y + pad, closeRow.width, _navRect.height - closeH - 3f * pad);
            float innerW = navArea.width - Mathf.Max(16f, GUI.skin.verticalScrollbar.fixedWidth + GUI.skin.verticalScrollbar.margin.left) - 3f;
            GUILayout.BeginArea(navArea);
            _navScroll = DSTouchScroll.Handle(GUILayout.BeginScrollView(_navScroll, false, true), navArea);
            GUILayout.BeginVertical(GUILayout.Width(innerW));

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
            Rect zoomRow = GUILayoutUtility.GetRect(innerW, Mathf.Max(32f, Lh(12) + 10f));
            float zoomBtnW = Mathf.Min(zoomRow.width * 0.28f, zoomRow.height * 1.4f);
            DrawZoomButton(new Rect(zoomRow.x, zoomRow.y, zoomBtnW, zoomRow.height), "－", 0.8f);
            DrawZoomButton(new Rect(zoomRow.xMax - zoomBtnW, zoomRow.y, zoomBtnW, zoomRow.height), "＋", 1.25f);
            Rect readout = new Rect(zoomRow.x + zoomBtnW, zoomRow.y, zoomRow.width - 2f * zoomBtnW, zoomRow.height);
            DrawLineLabel(readout, Mathf.RoundToInt(_zoom * 100f) + "%", _nodeStyle, "zoom");
            GUILayout.Space(16f);
            GUILayout.Label(Bi("在册系", "In Codex"), _navTitleStyle);
            GUILayout.Space(2f);
            Rect seriesLine = GUILayoutUtility.GetRect(innerW, 3f);
            DrawBrushLine(new Rect(seriesLine.x, seriesLine.y, 42f, 3f), Theme.LineGray);
            GUILayout.Space(8f);

            AbilityCodexEntry cur = AbilityCodexIdentity.Get(_actor);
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

                float cntW = Mathf.Min(row.width * 0.3f, Mathf.Max(34f, Lh(12) * 2.2f));
                Rect lr = new Rect(row.x + 18f, row.y, row.width - cntW - 18f, row.height);
                DrawLineLabel(lr, SeriesName(si), active ? _navItemActive : _navItemNormal, active ? "navOn" : "navOff");
                Rect cr = new Rect(row.xMax - cntW, row.y, cntW - 4f, row.height);
                DrawLineLabel(cr, count.ToString(), _nodeStyleRight, "count");

                if (Event.current.type == EventType.MouseDown && Event.current.button == 0
                    && row.Contains(Event.current.mousePosition))
                {
                    OnSeriesClicked(si);
                    Event.current.Use();
                }
            }
            GUILayout.EndVertical();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private void DrawNavInk(Rect row, bool active)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (active)
            {
                Color ink = DSUITheme.AccentGold;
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
            Rect row = GUILayoutUtility.GetRect(0f, Mathf.Max(32f, Lh(13) + 14f), GUILayout.ExpandWidth(true));
            if (!pEnabled)
            {
                // 置灰但仍占同一行、同一控件数，Layout/Repaint 两遍序列一致；点击无效。
                Color __old = GUI.color;
                GUI.color = Theme.FaintText;
                DrawLineLabel(new Rect(row.x + 12f, row.y, row.width - 20f, row.height), pLabel, _navItemNormal, "navOff");
                GUI.color = __old;
                return;
            }
            DrawNavInk(row, pActive);

            DrawLineLabel(new Rect(row.x + 12f, row.y, row.width - 20f, row.height), pLabel,
                pActive ? _navItemActive : _navItemNormal, pActive ? "navOn" : "navOff");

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
            float w = _cardRect.width;
            float noticeH = Mathf.Min(Lh(12) + 4f, _navRect.height * 0.1f);
            Rect r = new Rect(_cardRect.x, _cardRect.y - noticeH - 2f, w, noticeH);
            Color __old = GUI.color;
            GUI.color = Theme.AccentRed;
            DrawLineLabel(r, "· " + _notice, _smallStyle, "meta");
            GUI.color = __old;
        }

        #endregion

        private void DrawZoomButton(Rect pRect, string pLabel, float pFactor)
        {
            if (CosmicWidgets.PillButton(pRect, pLabel, 13)) ZoomBy(pFactor);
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
                if (_pathMode) FitPath();
                else FocusWorld(Vector2.zero, FitRingZoom());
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
            CosmicCanvas.DrawGlass(_cardRect, Theme.PanelBg, CosmicCanvas.Hairline, 8f, 1f);
            DrawRect(new Rect(_cardRect.x, _cardRect.y, 2f, _cardRect.height), Theme.AccentRed);
            DrawCornerMarks(new Rect(_cardRect.x - 4f, _cardRect.y - 4f, _cardRect.width + 8f, _cardRect.height + 8f),
                Theme.Border, 10f);

            bool hasSel = !string.IsNullOrEmpty(_selected);
            string hint = hasSel
                ? Bi("详情已折叠 · 点击展开", "Detail collapsed · click to expand")
                : Bi("未选中 · 点击树节点查看详情", "No selection · click a node for detail");
            DrawLineLabel(new Rect(_cardRect.x + 16f, _cardRect.y, _cardRect.width - 56f, _cardRect.height),
                hint, _cardHintStyle, "hint");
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
            CosmicCanvas.DrawGlass(_cardRect, Theme.PanelBg, CosmicCanvas.Hairline, 8f, 1f);
            DrawRect(new Rect(_cardRect.x, _cardRect.y, 2f, _cardRect.height), Theme.AccentRed);
            DrawCornerMarks(new Rect(_cardRect.x - 4f, _cardRect.y - 4f, _cardRect.width + 8f, _cardRect.height + 8f),
                Theme.Border, 14f);

            float topRowH = Mathf.Min(_cardRect.height * 0.36f, Mathf.Max(38f, Lh(13) + 14f));
            float numW = Mathf.Min(_cardRect.width * 0.25f, Mathf.Max(54f, Lh(22) * 2.4f));
            if (_selected.StartsWith("entry:"))
            {
                AbilityCodexEntry e = AbilityCodexDb.Get(_selected.Substring(6));
                if (e != null)
                    DrawLineLabel(new Rect(_cardRect.xMax - numW - 10f, _cardRect.y + 4f, numW, topRowH - 4f),
                        "#" + NumberOf(e), _indexStyle, "index");
            }

            string collapseText = "▼ " + Bi("收起", "Hide");
            float collapseW = Mathf.Min(_cardRect.width * 0.30f, _smallStyle.CalcSize(new GUIContent(collapseText)).x + 8f);
            Rect collapseBtn = new Rect(_cardRect.x + 10f, _cardRect.y, collapseW, topRowH);
            DrawLineLabel(collapseBtn, collapseText, _navItemNormal, "navOff");
            if (Event.current.type == EventType.MouseDown && Event.current.button == 0
                && collapseBtn.Contains(Event.current.mousePosition))
            {
                QueueCollapse(true);
                Event.current.Use();
            }

            if (_selected.StartsWith("entry:"))
            {
                string switchId = _selected.Substring(6);
                string switchLabel = SwitchButtonLabel(switchId);
                float right = _cardRect.xMax - numW - 18f;
                float switchW = Mathf.Min(right - collapseBtn.xMax - 6f, Mathf.Max(96f, _smallStyle.CalcSize(new GUIContent(switchLabel)).x + 18f));
                Rect switchBtn = new Rect(right - switchW, _cardRect.y + 5f, switchW, topRowH - 10f);
                bool usable = _actor != null && AbilityCodexDb.Get(switchId) != null && !IsCurrentAbility(switchId);
                CosmicCanvas.DrawGlass(switchBtn, usable ? CosmicCanvas.PanelActive : CosmicCanvas.PanelSoft,
                    usable ? CosmicCanvas.HairlineLit : CosmicCanvas.Hairline, 6f, 1f);
                DrawLineLabel(new Rect(switchBtn.x + 4f, switchBtn.y, switchBtn.width - 8f, switchBtn.height),
                    switchLabel, _nodeStyle, "zoom");
                if (usable && Event.current.type == EventType.MouseDown && Event.current.button == 0
                    && switchBtn.Contains(Event.current.mousePosition))
                {
                    TrySwitchAbility(switchId);
                    Event.current.Use();
                }
            }

            CosmicCanvas.DrawHLine(new Rect(_cardRect.x + 12f, _cardRect.y + topRowH, _cardRect.width - 24f, 1f), CosmicCanvas.Hairline);
            float cardTop = topRowH + 8f;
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
            GUILayout.Label(DisplayName(e2), _titleStyle);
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
