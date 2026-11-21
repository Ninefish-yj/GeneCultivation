// ============================================================
// 文件: AbilityTreeWindow.Tree.cs
// 职责: 树图本体——节点/连线构建、点击命中、墨韵节点与连线绘制
// ============================================================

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
                Add("root", Bi("超能体系", "Ability System"), new Vector2(0f, 80f), 190f, 0, false);
                int si = (int)cur.Series;
                Add("series:" + si, SeriesName(si), new Vector2(0f, -70f), 180f, 1, false);
                Add("entry:" + cur.Id, "#" + NumberOf(cur) + " " + DisplayName(cur), new Vector2(0f, -220f), 250f, 2, true);
                CodexSkillSet set = AbilityCodexSkills.Of(cur);
                if (set != null)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        CodexSkillStage st = set.StageAt(k + 1);
                        Add("stage:" + cur.Id + ":" + (k + 1), (k + 1) + "段 " + st.Name,
                            new Vector2((k - 1) * 230f, -380f), 200f, 3, (k + 1) == curStage);
                    }
                }
                Edge(0, 1); Edge(1, 2);
                if (set != null) { Edge(2, 3); Edge(2, 4); Edge(2, 5); }
                return;
            }

            // 全图：根 + 4×3 十二系，展开的系在下方列条目
            Add("root", Bi("超能体系", "Ability System"), new Vector2(0f, 220f), 190f, 0, false);
            for (int i = 0; i < 12; i++)
            {
                int col = i % 4, row = i / 4;
                var sp = new Vector2(-1050f + col * 700f, -140f - row * ROW_GAP);
                Add("series:" + i, SeriesName(i), sp, 190f, 1, false);
                Edge(0, 1 + i);
            }
            // 条目节点需在父节点索引确定后追加，避免边索引偏移
            for (int i = 0; i < 12; i++)
            {
                if (!_open[i]) continue;
                int seriesIndex = IndexOf("series:" + i);
                IReadOnlyList<AbilityCodexEntry> list = AbilityCodexDb.BySeries((AbilitySeries)i);
                for (int k = 0; k < list.Count; k++)
                {
                    AbilityCodexEntry e = list[k];
                    var pos = new Vector2(-1050f + (i % 4) * 700f, -220f - (i / 4) * ROW_GAP - k * 30f);
                    bool gold = cur != null && cur.Id == e.Id;
                    Add("entry:" + e.Id, "#" + NumberOf(e) + " " + DisplayName(e), pos, 240f, 2, gold);
                    Edge(seriesIndex, _nodes.Count - 1);
                }
            }
        }

        private void Add(string pId, string pText, Vector2 pPos, float pW, int pKind, bool pGold)
        {
            _nodes.Add(new Node { Id = pId, Text = pText, Pos = pPos, W = pW, Kind = pKind, Gold = pGold });
        }

        private void Edge(int pFrom, int pTo)
        {
            if (pFrom < 0 || pTo < 0 || pFrom >= _nodes.Count || pTo >= _nodes.Count) return;
            _edges.Add(new[] { pFrom, pTo });
        }

        private int IndexOf(string pId)
        {
            for (int i = 0; i < _nodes.Count; i++)
                if (_nodes[i].Id == pId) return i;
            return -1;
        }

        #endregion

        #region 点击命中

        private void ClickAt(Vector2 pMouse)
        {
            for (int i = _nodes.Count - 1; i >= 0; i--)
            {
                Node n = _nodes[i];
                if (!NodeRect(n).Contains(pMouse)) continue;
                if (n.Id == "root") return;
                if (n.Id.StartsWith("series:"))
                {
                    int si = int.Parse(n.Id.Substring(7));
                    _selectedSeries = si;
                    if (_pathMode) { _pathMode = false; _zoom = 0.45f; _pan = new Vector2(0f, 520f); }
                    else _open[si] = !_open[si];
                    _selected = n.Id;
                    return;
                }
                _selected = n.Id;
                return;
            }
            _selected = "";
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
                DrawLine(new Vector2(a.Pos.x, a.Pos.y - NODE_H * 0.5f), new Vector2(b.Pos.x, b.Pos.y + NODE_H * 0.5f),
                    line, Mathf.Max(1f, 1.2f * _zoom));
            }
        }

        private void DrawNodes()
        {
            for (int i = 0; i < _nodes.Count; i++)
            {
                Node n = _nodes[i];
                Rect r = NodeRect(n);
                bool sel = _selected == n.Id || (n.Kind == 2 && _selected.StartsWith("stage:") &&
                    _selected.Substring(6, _selected.Length - 8) == n.Id.Substring(6));
                bool hot = n.Gold || sel;

                Color fill = n.Kind == 3
                    ? new Color(0.075f, 0.075f, 0.080f, 0.82f)
                    : Theme.PanelSoft;
                Color border = hot ? Theme.AccentRed : Theme.BorderDim;

                DrawRect(new Rect(r.x - 1f, r.y - 1f, r.width + 2f, r.height + 2f), border);
                DrawRect(r, fill);
                if (n.Gold) DrawRect(new Rect(r.x, r.y + 3f, 2f, r.height - 6f), Theme.AccentRed);
                if (sel) DrawBrushLine(new Rect(r.x + 6f, r.yMax - 2f, r.width - 12f, 3f), Theme.AccentRed);

                if (n.Kind != 2 || _zoom >= 0.55f)
                {
                    Color text = hot ? Theme.TitleText : (n.Kind == 3 ? Theme.FaintText : Theme.BodyText);
                    Color old = GUI.color;
                    GUI.color = text;
                    GUI.Label(r, n.Text, n.Kind <= 1 ? _nodeLeadStyle : _nodeStyle);
                    GUI.color = old;
                }
            }
        }

        #endregion
    }
}
