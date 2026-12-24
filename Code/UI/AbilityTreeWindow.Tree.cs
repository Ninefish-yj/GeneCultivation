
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
                Add("root", Bi("超能体系", "Ability System"), new Vector2(0f, 0f), 170f, R_ROOT, 0, false);
                int si = (int)cur.Series;
                var seriesPos = new Vector2(0f, -RING_SERIES * 0.72f);
                Add("series:" + si, SeriesName(si), seriesPos, 150f, R_SERIES, 1, false);
                var entryPos = seriesPos + new Vector2(0f, -180f);
                Add("entry:" + cur.Id, "#" + NumberOf(cur) + " " + DisplayName(cur), entryPos, 220f, R_ENTRY + 7f, 2, true);
                CodexSkillSet set = AbilityCodexSkills.Of(cur);
                if (set != null)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        CodexSkillStage st = set.StageAt(k + 1);
                        var stagePos = entryPos + new Vector2((k - 1) * 170f, -150f);
                        Add("stage:" + cur.Id + ":" + (k + 1), UILocalization.IsEnglishUI ? (k + 1) + " · " + st.TierName : (k + 1) + "段 " + st.Name,
                            stagePos, 180f, R_STAGE, 3, (k + 1) == curStage);
                    }
                }
                Edge(0, 1); Edge(1, 2);
                if (set != null) { Edge(2, 3); Edge(2, 4); Edge(2, 5); }
                return;
            }

            Add("root", Bi("超能体系", "Ability System"), new Vector2(0f, 0f), 170f, R_ROOT, 0, false);
            for (int i = 0; i < 12; i++)
            {
                Add("series:" + i, SeriesName(i), Polar(SeriesRing(i), SeriesDeg(i)), 130f, R_SERIES, 1, false);
                Edge(0, 1 + i);
            }
            for (int i = 0; i < 12; i++)
            {
                if (!_open[i]) continue;
                int seriesIndex = IndexOf("series:" + i);
                IReadOnlyList<AbilityCodexEntry> list = AbilityCodexDb.BySeries((AbilitySeries)i);
                float centerDeg = SeriesDeg(i);

                // 条目按网格铺在系列节点外侧：扇形排布在条目多时必然互相压，
                // 网格列距按标签宽给足，9 条正好 3×3。
                int count = list.Count;
                int cols = Mathf.Max(1, Mathf.CeilToInt(Mathf.Sqrt(count)));
                int rows = Mathf.Max(1, Mathf.CeilToInt(count / (float)cols));
                Vector2 dir = Polar(1f, centerDeg);
                Vector2 anchor = Polar(SeriesRing(i), centerDeg) + dir * GRID_PUSH;
                Vector2 origin = anchor - new Vector2((cols - 1) * GRID_COL * 0.5f, (rows - 1) * GRID_ROW * 0.5f);

                for (int k = 0; k < count; k++)
                {
                    AbilityCodexEntry e = list[k];
                    int col = k % cols;
                    int row = k / cols;
                    // 不铺成表格：间隔行错半列，每格再给一点确定性抖动，读起来像枝上分叉。
                    float stagger = (row % 2 == 1) ? GRID_COL * 0.5f : 0f;
                    float jx = ((k * 37) % 13 - 6) * 1.6f;
                    float jy = ((k * 53) % 11 - 5) * 1.8f;
                    Vector2 pos = origin + new Vector2(col * GRID_COL + stagger + jx, row * GRID_ROW + jy);
                    bool gold = cur != null && cur.Id == e.Id;
                    Add("entry:" + e.Id, "#" + NumberOf(e) + " " + DisplayName(e), pos, 150f, R_ENTRY, 2, gold);
                    _nodes[_nodes.Count - 1].Stacked = true;
                    Edge(seriesIndex, _nodes.Count - 1);
                }
            }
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

        /// <summary>只留一个系展开：两组网格同时铺开会互相覆盖。</summary>
        private void OpenOnly(int pSi)
        {
            bool next = !_open[pSi];
            for (int i = 0; i < _open.Length; i++) _open[i] = false;
            _open[pSi] = next;
        }

        private int IndexOf(string pId)
        {
            for (int i = 0; i < _nodes.Count; i++)
                if (_nodes[i].Id == pId) return i;
            return -1;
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
                    if (_pathMode) { _pathMode = false; _zoom = 0.5f; _pan = Vector2.zero; _open[si] = true; }
                    else OpenOnly(si);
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

                Vector2 ca = NodeCenter(a);
                Vector2 cb = NodeCenter(b);
                Vector2 dir = cb - ca;
                if (dir.sqrMagnitude < 0.001f) continue;
                dir.Normalize();
                Vector2 pa = ca + dir * (NodeRadius(a) + 2f);
                Vector2 pb = cb - dir * (NodeRadius(b) + 2f);
                float len = (pb - pa).magnitude;
                // 条目枝朝它所在的一侧外鼓，像枝头分叉；根与系之间的枝左右交替，长短不一。
                float sign;
                if (a.Kind == 2 || b.Kind == 2)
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
                bool sel = _selected == n.Id || (n.Kind == 2 && _selected.StartsWith("stage:") &&
                    _selected.Substring(6, _selected.Length - 8) == n.Id.Substring(6));
                bool hot = n.Gold || sel;
                Vector2 c = NodeCenter(n);
                float r = NodeRadius(n);

                switch (n.Kind)
                {
                    case 0: DrawRootNode(n, c, r, hot); break;
                    case 1: DrawSeriesNode(n, c, r, hot); break;
                    case 3: DrawStageNode(n, c, r, hot); break;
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
            Color oldG = GUI.color;
            GUI.color = Theme.TitleText;
            GUI.Label(box, glyph, _nodeLeadStyle);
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
            LabelText(n, label, hot ? Theme.TitleText : Theme.BodyText, _nodeLeadStyle);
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

            if (_zoom < 0.6f && !hot) return;

            float lw = n.W * _zoom;
            float lh = LabelH * _zoom;
            if (n.Stacked)
            {
                Rect stacked = new Rect(c.x - lw * 0.5f, c.y + r + 3f * _zoom, lw, lh);
                LabelText(n, stacked, hot ? Theme.TitleText : Theme.BodyText, _nodeStyle,
                    hot || _zoom >= 0.8f ? n.Text : ShortLabel(n), TextAnchor.MiddleCenter);
                return;
            }

            Vector2 dir = n.Pos.sqrMagnitude > 0.001f ? n.Pos.normalized : Vector2.right;
            bool left = dir.x < 0f;
            Rect label = left
                ? new Rect(c.x - r - 8f * _zoom - lw, c.y - lh * 0.5f, lw, lh)
                : new Rect(c.x + r + 8f * _zoom, c.y - lh * 0.5f, lw, lh);
            string text = hot || _zoom >= 0.8f ? n.Text : ShortLabel(n);
            LabelText(n, label, hot ? Theme.TitleText : Theme.BodyText, _nodeStyle, text, left ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft);
        }

        private void DrawStageNode(Node n, Vector2 c, float r, bool hot)
        {
            var box = new Rect(c.x - r, c.y - r, r * 2f, r * 2f);
            DSUIRoundArt.DrawDisc(box, new Color(0.075f, 0.075f, 0.080f, 0.82f));
            DSUIRoundArt.DrawRing(box, hot ? Theme.AccentRed : Theme.BorderDim);
            Rect label = new Rect(c.x - n.W * 0.5f * _zoom, c.y + r + 4f, n.W * _zoom, LabelH * _zoom);
            LabelText(n, label, hot ? Theme.TitleText : Theme.FaintText, _nodeStyle);
        }

        private void LabelText(Node n, Rect pRect, Color pColor, GUIStyle pStyle, string pText = null, TextAnchor? pAnchor = null)
        {
            string text = pText ?? n.Text;
            if (string.IsNullOrEmpty(text)) return;
            GUIStyle st = pStyle;
            if (pAnchor == TextAnchor.MiddleLeft) st = _nodeStyleLeft;
            else if (pAnchor == TextAnchor.MiddleRight) st = _nodeStyleRight;
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.Label(pRect, text, st);
            GUI.color = old;
        }

        private static string ShortLabel(Node n)
        {
            int colon = n.Text.IndexOf(' ');
            return colon > 0 ? n.Text.Substring(0, colon) : n.Text;
        }

        #endregion
    }
}
