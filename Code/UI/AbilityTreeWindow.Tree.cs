using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    public partial class AbilityTreeWindow
    {
        #region 节点构建

        private void BuildNodes()
        {
            _nodes.Clear();
            _edges.Clear();

            AbilityCodexEntry cur = AbilityCodexIdentity.Get(_actor);
            int curStage = AbilityCodexStages.StageOf(_actor);

            if (_pathMode && cur != null)
            {
                BuildPathNodes(cur, curStage);
                return;
            }

            Add("root", Bi("超能体系", "Ability System"), new Vector2(0f, 0f), 170f, R_ROOT, KIND_ROOT, false);
            for (int i = 0; i < 12; i++)
            {
                Add("series:" + i, SeriesName(i), Polar(SeriesRing(i), SeriesDeg(i)), 130f, R_SERIES, KIND_SERIES, false);
                Edge(0, 1 + i);
            }
            for (int i = 0; i < 12; i++)
            {
                if (!_open[i]) continue;
                int seriesIndex = IndexOf("series:" + i);
                Vector2 seriesPos = _nodes[seriesIndex].Pos;
                Vector2 dir = Polar(1f, SeriesDeg(i));
                IReadOnlyList<AbilityBranchDef> branches = AbilityCodexBranches.For((AbilitySeries)i);
                if (branches.Count == 0)
                {
                    // 没有分支层的系：条目直接铺在系列节点外侧。
                    LayEntryGrid(seriesIndex, seriesPos, dir, GRID_PUSH,
                        AbilityCodexDb.BySeries((AbilitySeries)i), cur);
                    continue;
                }

                // 有分支层的系：系列节点 → 分支节点（如 元素系 → 火系）→ 该支条目网格。
                for (int b = 0; b < branches.Count; b++)
                {
                    AbilityBranchDef def = branches[b];
                    IReadOnlyList<AbilityCodexEntry> list = AbilityCodexBranches.InBranch(def);
                    bool hasCur = cur != null && cur.Series == (AbilitySeries)i
                        && AbilityCodexBranches.BranchIdOf(cur) == def.Id;
                    Vector2 bpos = BranchPos(i, b, branches.Count);
                    Add("branch:" + BranchKey(i, def.Id), BranchName(def) + " · " + list.Count,
                        bpos, 150f, R_BRANCH, KIND_BRANCH, hasCur);
                    int branchIndex = _nodes.Count - 1;
                    Edge(seriesIndex, branchIndex);
                    if (_openBranch == BranchKey(i, def.Id))
                        LayEntryGrid(branchIndex, bpos, dir, GRID_DEPTH, list, cur);
                }
            }
        }

        /// <summary>路径视图：根 → 所在系 →（分支）→ 当前超能 → 三段技巧。</summary>
        private void BuildPathNodes(AbilityCodexEntry pCur, int pCurStage)
        {
            Add("root", Bi("超能体系", "Ability System"), new Vector2(0f, 0f), 170f, R_ROOT, KIND_ROOT, false);
            int si = (int)pCur.Series;
            Vector2 seriesPos = new Vector2(0f, -RING_SERIES * 0.72f);
            Add("series:" + si, SeriesName(si), seriesPos, 150f, R_SERIES, KIND_SERIES, false);
            Edge(0, 1);

            AbilityBranchDef branch = AbilityCodexBranches.Find(pCur.Series, AbilityCodexBranches.BranchIdOf(pCur));
            Vector2 entryAnchor = seriesPos;
            if (branch != null)
            {
                IReadOnlyList<AbilityCodexEntry> blist = AbilityCodexBranches.InBranch(branch);
                Vector2 branchPos = seriesPos + new Vector2(0f, -120f);
                Add("branch:" + BranchKey(si, branch.Id), BranchName(branch) + " · " + blist.Count,
                    branchPos, 150f, R_BRANCH, KIND_BRANCH, false);
                Edge(1, 2);
                entryAnchor = branchPos + new Vector2(0f, -130f);
            }

            int parent = _nodes.Count - 1;
            Vector2 entryPos = branch != null ? entryAnchor : seriesPos + new Vector2(0f, -180f);
            Add("entry:" + pCur.Id, "#" + NumberOf(pCur) + " " + DisplayName(pCur), entryPos, 220f, R_ENTRY + 7f, KIND_ENTRY, true);
            int entryIndex = _nodes.Count - 1;
            Edge(parent, entryIndex);

            CodexSkillSet set = AbilityCodexSkills.Of(pCur);
            if (set == null) return;
            for (int k = 0; k < 3; k++)
            {
                CodexSkillStage st = set.StageAt(k + 1);
                var stagePos = entryPos + new Vector2((k - 1) * 170f, -150f);
                Add("stage:" + pCur.Id + ":" + (k + 1), UILocalization.IsEnglishUI ? (k + 1) + " · " + st.TierName : (k + 1) + "段 " + st.Name,
                    stagePos, 180f, R_STAGE, KIND_STAGE, (k + 1) == pCurStage);
                Edge(entryIndex, _nodes.Count - 1);
            }
        }

        /// <summary>
        /// 把 <paramref name="pList"/> 按网格沿 <paramref name="pDir"/> 方向从 <paramref name="pParentPos"/> 外推铺开：
        /// 行沿径向一列列往外长，列垂直于径向居中，行距盖住标签高、列距盖住标签宽。
        /// 网格只朝远离圆心的方向长，不会回头压到根或邻系节点。
        /// </summary>
        private void LayEntryGrid(int pParentIndex, Vector2 pParentPos, Vector2 pDir, float pStartDist,
            IReadOnlyList<AbilityCodexEntry> pList, AbilityCodexEntry pCur)
        {
            int count = pList != null ? pList.Count : 0;
            if (count <= 0) return;

            int cols = Mathf.Clamp(Mathf.CeilToInt(Mathf.Sqrt(count * 1.7f)), 1, GRID_MAX_COLS);
            Vector2 perp = new Vector2(-pDir.y, pDir.x);
            Vector2 rowOrigin = pParentPos + pDir * pStartDist;

            for (int k = 0; k < count; k++)
            {
                int col = k % cols;
                int row = k / cols;
                // 不铺成表格：间隔行错半列，每格再给一点确定性抖动，读起来像枝上分叉。
                float stagger = (row % 2 == 1) ? GRID_COL * 0.5f : 0f;
                float jx = ((k * 37) % 13 - 6) * 1.6f;
                float jy = ((k * 53) % 11 - 5) * 1.8f;
                float u = (col - (cols - 1) * 0.5f) * GRID_COL + stagger + jx;
                float v = row * GRID_ROW + jy;
                Vector2 pos = rowOrigin + perp * u + pDir * v;

                AbilityCodexEntry e = pList[k];
                bool gold = pCur != null && pCur.Id == e.Id;
                Add("entry:" + e.Id, "#" + NumberOf(e) + " " + DisplayName(e), pos, 150f, R_ENTRY, KIND_ENTRY, gold);
                _nodes[_nodes.Count - 1].Stacked = true;
                Edge(pParentIndex, _nodes.Count - 1);
            }
        }

        /// <summary>分支节点位置：从系列节点沿径向推 BRANCH_PUSH，多支时沿切向居中排开。</summary>
        private static Vector2 BranchPos(int pSi, int pBranchIndex, int pBranchCount)
        {
            float deg = SeriesDeg(pSi);
            Vector2 dir = Polar(1f, deg);
            Vector2 perp = new Vector2(-dir.y, dir.x);
            float lateral = (pBranchIndex - (pBranchCount - 1) * 0.5f) * BRANCH_SPREAD;
            return Polar(SeriesRing(pSi), deg) + dir * BRANCH_PUSH + perp * lateral;
        }

        /// <summary>十二系角度给一点确定性偏移，圆周不再等分得像刻度盘。</summary>
        private static float SeriesDeg(int pI)
        {
            return -90f + pI * 30f + ((pI * 7) % 5 - 2) * 2.2f;
        }

        /// <summary>枝长也不等长，长短交错才像枝，不像圆规画的圈。</summary>
        private static float SeriesRing(int pI)
        {
            return RING_SERIES * (1f + ((pI * 11) % 7 - 3) * 0.045f);
        }

        private static Vector2 Polar(float pRadius, float pDeg)
        {
            float rad = pDeg * Mathf.Deg2Rad;
            return new Vector2(pRadius * Mathf.Cos(rad), pRadius * Mathf.Sin(rad));
        }

        private void Add(string pId, string pText, Vector2 pPos, float pW, float pR, int pKind, bool pGold)
        {
            _nodes.Add(new Node { Id = pId, Text = pText, Pos = pPos, W = pW, R = pR, Kind = pKind, Gold = pGold });
        }

        private void Edge(int pFrom, int pTo)
        {
            if (pFrom < 0 || pTo < 0 || pFrom >= _nodes.Count || pTo >= _nodes.Count) return;
            _edges.Add(new[] { pFrom, pTo });
        }

        /// <summary>只留一个系展开：两组网格同时铺开会互相覆盖。收/开都会清掉已展开的分支。</summary>
        private void OpenOnly(int pSi)
        {
            bool next = !_open[pSi];
            for (int i = 0; i < _open.Length; i++) _open[i] = false;
            _open[pSi] = next;
            _openBranch = "";
            InvalidateLayout();
        }

        /// <summary>展开/收起某一分支（一次只展一支）；返回展开后是否处于展开态。</summary>
        private bool ToggleBranch(int pSi, string pBranchId)
        {
            string key = BranchKey(pSi, pBranchId);
            _openBranch = _openBranch == key ? "" : key;
            if (_openBranch.Length > 0 && (pSi < 0 || pSi >= _open.Length || !_open[pSi]))
            {
                for (int i = 0; i < _open.Length; i++) _open[i] = false;
                if (pSi >= 0 && pSi < _open.Length) _open[pSi] = true;
            }
            InvalidateLayout();
            return _openBranch == key;
        }

        private int IndexOf(string pId)
        {
            for (int i = 0; i < _nodes.Count; i++)
                if (_nodes[i].Id == pId) return i;
            return -1;
        }

        #endregion

        #region 取景（展开/重置后把视图对准可读位置）

        /// <summary>把视图对准某系：不放大到看不清，缩放过小就拉到可读缩放并居中到「系—分支」之间。</summary>
        private void FocusSeries(int pSi)
        {
            Vector2 pos = Polar(SeriesRing(pSi), SeriesDeg(pSi));
            Vector2 dir = Polar(1f, SeriesDeg(pSi));
            float push = AbilityCodexBranches.For((AbilitySeries)pSi).Count > 0 ? BRANCH_PUSH * 0.5f : GRID_PUSH * 0.3f;
            FocusWorld(pos + dir * push, Mathf.Max(_zoom, ZOOM_READABLE));
        }

        /// <summary>把视图对准某分支：可读缩放，分支节点略偏上、首几行条目落在眼前。</summary>
        private void FocusBranch(int pSi, string pBranchId)
        {
            IReadOnlyList<AbilityBranchDef> branches = AbilityCodexBranches.For((AbilitySeries)pSi);
            int bi = 0;
            for (int i = 0; i < branches.Count; i++)
                if (branches[i].Id == pBranchId) { bi = i; break; }
            Vector2 bpos = BranchPos(pSi, bi, branches.Count);
            Vector2 dir = Polar(1f, SeriesDeg(pSi));
            FocusWorld(bpos + dir * (GRID_DEPTH + GRID_ROW * 1.2f), Mathf.Max(_zoom, ZOOM_READABLE));
        }

        #endregion

        #region 点击命中（圆形）

        private void ClickAt(Vector2 pMouse)
        {
            for (int i = _nodes.Count - 1; i >= 0; i--)
            {
                Node n = _nodes[i];
                float hitR = NodeRadius(n) + 6f;
                if (Vector2.Distance(pMouse, NodeCenter(n)) > hitR) continue;
                if (n.Id == "root") return;
                if (n.Id.StartsWith("series:"))
                {
                    int si = int.Parse(n.Id.Substring(7));
                    _selectedSeries = si;
                    if (_pathMode)
                    {
                        _pathMode = false;
                        for (int k = 0; k < _open.Length; k++) _open[k] = false;
                        _open[si] = true;
                        _openBranch = "";
                        InvalidateLayout();
                        FocusSeries(si);
                    }
                    else
                    {
                        OpenOnly(si);
                        if (_open[si]) FocusSeries(si);
                    }
                    QueueSelect(n.Id);
                    return;
                }
                if (n.Id.StartsWith("branch:"))
                {
                    string[] parts = n.Id.Split(':');
                    int si = int.Parse(parts[1]);
                    string bid = parts[2];
                    _selectedSeries = si;
                    bool open = ToggleBranch(si, bid);
                    if (open) FocusBranch(si, bid);
                    QueueSelect(n.Id);
                    return;
                }
                QueueSelect(n.Id);
                return;
            }
            QueueSelect("");
        }

        #endregion

        #region 绘制

        private void DrawEdges()
        {
            for (int i = 0; i < _edges.Count; i++)
            {
                Node a = _nodes[_edges[i][0]];
                Node b = _nodes[_edges[i][1]];
                bool hot = a.Gold || b.Gold;
                Color line = hot
                    ? new Color(Theme.AccentRed.r, Theme.AccentRed.g, Theme.AccentRed.b, 0.6f)
                    : Theme.LineGray;

                Vector2 ca = NodeCenter(a) - _mapRect.position;
                Vector2 cb = NodeCenter(b) - _mapRect.position;
                Vector2 dir = cb - ca;
                if (dir.sqrMagnitude < 0.001f) continue;
                dir.Normalize();
                Vector2 pa = ca + dir * (NodeRadius(a) + 2f);
                Vector2 pb = cb - dir * (NodeRadius(b) + 2f);
                float len = (pb - pa).magnitude;
                // 条目枝朝它所在的一侧外鼓，像枝头分叉；根与系之间的枝左右交替，长短不一。
                float sign;
                if (a.Kind >= KIND_ENTRY || b.Kind >= KIND_ENTRY)
                    sign = (b.Pos.x >= a.Pos.x) ? -1f : 1f;
                else
                    sign = (i % 2 == 0) ? 1f : -1f;
                float bend = Mathf.Min(84f, len * 0.34f) * sign;
                DrawCurve(pa, pb, bend, line, Mathf.Max(1f, 1.2f * _zoom));
            }
        }

        private void DrawNodes()
        {
            for (int i = 0; i < _nodes.Count; i++)
            {
                Node n = _nodes[i];
                bool sel = _selected == n.Id || (n.Kind == KIND_ENTRY && _selected.StartsWith("stage:") &&
                    _selected.Substring(6, _selected.Length - 8) == n.Id.Substring(6));
                bool hot = n.Gold || sel;
                Vector2 c = NodeCenter(n) - _mapRect.position;
                float r = NodeRadius(n);

                switch (n.Kind)
                {
                    case KIND_ROOT: DrawRootNode(n, c, r, hot); break;
                    case KIND_SERIES: DrawSeriesNode(n, c, r, hot); break;
                    case KIND_BRANCH: DrawBranchNode(n, c, r, hot); break;
                    case KIND_STAGE: DrawStageNode(n, c, r, hot); break;
                    default: DrawEntryNode(n, c, r, hot); break;
                }
            }
        }

        private void DrawRootNode(Node n, Vector2 c, float r, bool hot)
        {
            Color border = hot ? Theme.AccentRed : Theme.Border;
            var box = new Rect(c.x - r, c.y - r, r * 2f, r * 2f);
            DSUIRoundArt.DrawDisc(box, Theme.PanelSoft);
            DSUIRoundArt.DrawRing(box, border);
            string glyph = n.Text.Length > 0 ? n.Text.Substring(0, 1) : "✦";
            GUIStyle glyphStyle = ScaledStyle("lead", _nodeLeadStyle,
                Mathf.Clamp(Mathf.RoundToInt(_nodeLeadStyle.fontSize * _zoom * 1.8f), 12, 96));
            Color oldG = GUI.color;
            GUI.color = Theme.TitleText;
            GUI.Label(box, glyph, glyphStyle);
            GUI.color = oldG;
            var label = new Rect(c.x - n.W * 0.5f * _zoom, c.y + r + 4f, n.W * _zoom, LabelH * _zoom);
            LabelText(n, label, Theme.TitleText, _nodeLeadStyle);
        }

        private void DrawSeriesNode(Node n, Vector2 c, float r, bool hot)
        {
            Color border = hot ? Theme.AccentRed : Theme.BorderDim;
            var box = new Rect(c.x - r, c.y - r, r * 2f, r * 2f);
            DSUIRoundArt.DrawDisc(box, Theme.PanelSoft);
            DSUIRoundArt.DrawRing(box, border);
            LabelAround(n, c, r, hot ? Theme.TitleText : Theme.BodyText, _nodeLeadStyle);
        }

        private void DrawBranchNode(Node n, Vector2 c, float r, bool hot)
        {
            var box = new Rect(c.x - r, c.y - r, r * 2f, r * 2f);
            DSUIRoundArt.DrawDisc(box, Theme.PanelSoft);
            DSUIRoundArt.DrawRing(box, hot ? Theme.AccentRed : Theme.Border);
            // 分支节点比系列节点小一号，中心点一枚朱砂焰点，与系节点区分开。
            float dot = Mathf.Max(2.5f, r * 0.42f);
            DSUIRoundArt.DrawDisc(new Rect(c.x - dot, c.y - dot, dot * 2f, dot * 2f),
                hot ? Theme.AccentRed : new Color(Theme.AccentRed.r, Theme.AccentRed.g, Theme.AccentRed.b, 0.72f));
            LabelAround(n, c, r, hot ? Theme.TitleText : Theme.BodyText, _nodeLeadStyle);
        }

        /// <summary>系/分支节点标签：沿节点径向朝外挂，偏左右时左对齐/右对齐，正上正下时居中。</summary>
        private void LabelAround(Node n, Vector2 c, float r, Color pColor, GUIStyle pStyle)
        {
            Vector2 dir = n.Pos.sqrMagnitude > 0.001f ? n.Pos.normalized : Vector2.up;
            float side = dir.x;
            TextAnchor anchor = side > 0.25f ? TextAnchor.MiddleLeft : side < -0.25f ? TextAnchor.MiddleRight : TextAnchor.MiddleCenter;
            Vector2 off = dir * (r + 12f * _zoom);
            float lw = n.W * _zoom;
            float lh = LabelH * _zoom;
            Rect label;
            if (anchor == TextAnchor.MiddleLeft)
                label = new Rect(c.x + off.x, c.y + off.y - lh * 0.5f, lw, lh);
            else if (anchor == TextAnchor.MiddleRight)
                label = new Rect(c.x + off.x - lw, c.y + off.y - lh * 0.5f, lw, lh);
            else
                label = new Rect(c.x - lw * 0.5f, c.y + off.y - lh * 0.5f, lw, lh);
            LabelText(n, label, pColor, pStyle);
        }

        private void DrawEntryNode(Node n, Vector2 c, float r, bool hot)
        {
            Color fill = n.Gold ? Theme.AccentRed : Theme.PanelSoft;
            var box = new Rect(c.x - r, c.y - r, r * 2f, r * 2f);
            DSUIRoundArt.DrawDisc(box, fill);
            if (hot)
            {
                var halo = new Rect(c.x - r - 4f * _zoom, c.y - r - 4f * _zoom, (r + 4f * _zoom) * 2f, (r + 4f * _zoom) * 2f);
                DSUIRoundArt.DrawRing(halo, Theme.AccentRed);
            }

            // 缩到很小（整幅概览）时非高亮条目只留圆点，回放大后文字自动按缩放变大。
            if (_zoom < 0.5f && !hot) return;

            float lw = n.W * _zoom;
            float lh = LabelH * _zoom;
            if (n.Stacked)
            {
                Rect stacked = new Rect(c.x - lw * 0.5f, c.y + r + 3f * _zoom, lw, lh);
                LabelText(n, stacked, hot ? Theme.TitleText : Theme.BodyText, _nodeStyle, null, TextAnchor.MiddleCenter);
                return;
            }

            Vector2 dir = n.Pos.sqrMagnitude > 0.001f ? n.Pos.normalized : Vector2.right;
            bool left = dir.x < 0f;
            Rect label = left
                ? new Rect(c.x - r - 8f * _zoom - lw, c.y - lh * 0.5f, lw, lh)
                : new Rect(c.x + r + 8f * _zoom, c.y - lh * 0.5f, lw, lh);
            LabelText(n, label, hot ? Theme.TitleText : Theme.BodyText, _nodeStyle, null, left ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft);
        }

        private void DrawStageNode(Node n, Vector2 c, float r, bool hot)
        {
            var box = new Rect(c.x - r, c.y - r, r * 2f, r * 2f);
            DSUIRoundArt.DrawDisc(box, new Color(0.075f, 0.075f, 0.080f, 0.82f));
            DSUIRoundArt.DrawRing(box, hot ? Theme.AccentRed : Theme.BorderDim);
            Rect label = new Rect(c.x - n.W * 0.5f * _zoom, c.y + r + 4f, n.W * _zoom, LabelH * _zoom);
            LabelText(n, label, hot ? Theme.TitleText : Theme.FaintText, _nodeStyle);
        }

        /// <summary>节点文字：字号随缩放走（下限 MIN_LABEL_PX），放多大就多大，不再一缩小就截成 "＃001" 或直接消失。</summary>
        private void LabelText(Node n, Rect pRect, Color pColor, GUIStyle pStyle, string pText = null, TextAnchor? pAnchor = null)
        {
            string text = pText ?? n.Text;
            if (string.IsNullOrEmpty(text)) return;
            GUIStyle st = pStyle;
            string kind = "node";
            if (pStyle == _nodeLeadStyle) kind = "lead";
            if (pAnchor == TextAnchor.MiddleLeft) { st = _nodeStyleLeft; kind = "nl"; }
            else if (pAnchor == TextAnchor.MiddleRight) { st = _nodeStyleRight; kind = "nr"; }
            int px = Mathf.Clamp(Mathf.RoundToInt(st.fontSize * _zoom), MIN_LABEL_PX, 72);
            st = ScaledStyle(kind, st, px);
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.Label(pRect, text, st);
            GUI.color = old;
        }

        #endregion
    }
}
