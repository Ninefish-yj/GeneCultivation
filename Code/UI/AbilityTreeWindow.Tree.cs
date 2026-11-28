// ============================================================
// 文件: AbilityTreeWindow.Tree.cs
// 职责: 放射星图本体——节点/连线构建、圆形命中、墨韵圆点/圆环节点与径向连线绘制
// 布局: 中心体系节点 → 内环十二系环绕 → 展开系条目沿扇区外环交错排布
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
                // 聚焦链路：中心体系 → 当前系（上）→ 当前条目 → 三段（外侧横排）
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
                        Add("stage:" + cur.Id + ":" + (k + 1), (k + 1) + "段 " + st.Name,
                            stagePos, 180f, R_STAGE, 3, (k + 1) == curStage);
                    }
                }
                Edge(0, 1); Edge(1, 2);
                if (set != null) { Edge(2, 3); Edge(2, 4); Edge(2, 5); }
                return;
            }

            // 全图放射：中心根节点 + 内环十二系
            Add("root", Bi("超能体系", "Ability System"), new Vector2(0f, 0f), 170f, R_ROOT, 0, false);
            for (int i = 0; i < 12; i++)
            {
                float deg = -90f + i * 30f;
                Add("series:" + i, SeriesName(i), Polar(RING_SERIES, deg), 130f, R_SERIES, 1, false);
                Edge(0, 1 + i);
            }
            // 条目节点需在父节点索引确定后追加，避免边索引偏移
            for (int i = 0; i < 12; i++)
            {
                if (!_open[i]) continue;
                int seriesIndex = IndexOf("series:" + i);
                IReadOnlyList<AbilityCodexEntry> list = AbilityCodexDb.BySeries((AbilitySeries)i);
                float centerDeg = -90f + i * 30f;
                for (int k = 0; k < list.Count; k++)
                {
                    AbilityCodexEntry e = list[k];
                    float t = list.Count > 1 ? k / (float)(list.Count - 1) : 0.5f;
                    float deg = centerDeg + Mathf.Lerp(-SERIES_FAN, SERIES_FAN, t);
                    float radius = k % 2 == 0 ? RING_ENTRY_A : RING_ENTRY_B;
                    bool gold = cur != null && cur.Id == e.Id;
                    Add("entry:" + e.Id, "#" + NumberOf(e) + " " + DisplayName(e),
                        Polar(radius, deg), 150f, R_ENTRY, 2, gold);
                    Edge(seriesIndex, _nodes.Count - 1);
                }
            }
        }

        /// <summary>极坐标 → 世界坐标（角度 0° 朝右，-90° 朝上）</summary>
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
                    if (_pathMode) { _pathMode = false; _zoom = 0.5f; _pan = Vector2.zero; }
                    else _open[si] = !_open[si];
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
                DrawLine(pa, pb, line, Mathf.Max(1f, 1.2f * _zoom));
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

        /// <summary>中心体系：实心圆盘 + 描边，名称标签置于圆盘下方</summary>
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
            var label = new Rect(c.x - n.W * 0.5f * _zoom, c.y + r + 4f, n.W * _zoom, LABEL_H * _zoom);
            LabelText(n, label, Theme.TitleText, _nodeLeadStyle);
        }

        /// <summary>内环系节点：圆环 + 半透明填充，名称沿径向外侧标注</summary>
        private void DrawSeriesNode(Node n, Vector2 c, float r, bool hot)
        {
            Color border = hot ? Theme.AccentRed : Theme.BorderDim;
            var box = new Rect(c.x - r, c.y - r, r * 2f, r * 2f);
            DSUIRoundArt.DrawDisc(box, Theme.PanelSoft);
            DSUIRoundArt.DrawRing(box, border);

            // 径向方向（世界坐标归一化）决定标签朝向与对齐
            Vector2 dir = n.Pos.sqrMagnitude > 0.001f ? n.Pos.normalized : Vector2.up;
            float side = dir.x;
            TextAnchor anchor = side > 0.25f ? TextAnchor.MiddleLeft : side < -0.25f ? TextAnchor.MiddleRight : TextAnchor.MiddleCenter;
            Vector2 off = dir * (r + 12f * _zoom);
            float lw = n.W * _zoom;
            float lh = LABEL_H * _zoom;
            Rect label;
            if (anchor == TextAnchor.MiddleLeft)
                label = new Rect(c.x + off.x, c.y + off.y - lh * 0.5f, lw, lh);
            else if (anchor == TextAnchor.MiddleRight)
                label = new Rect(c.x + off.x - lw, c.y + off.y - lh * 0.5f, lw, lh);
            else
                label = new Rect(c.x - lw * 0.5f, c.y + off.y - lh * 0.5f, lw, lh);
            LabelText(n, label, hot ? Theme.TitleText : Theme.BodyText, _nodeLeadStyle);
        }

        /// <summary>外环条目：实心小圆点，金/选中加红圈；低缩放仅显编号，高缩放显全名</summary>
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

            // 低缩放只保留圆点，避免外环标签互相挤压
            if (_zoom < 0.6f && !hot) return;

            Vector2 dir = n.Pos.sqrMagnitude > 0.001f ? n.Pos.normalized : Vector2.right;
            bool left = dir.x < 0f;
            float lw = n.W * _zoom;
            float lh = LABEL_H * _zoom;
            Rect label = left
                ? new Rect(c.x - r - 8f * _zoom - lw, c.y - lh * 0.5f, lw, lh)
                : new Rect(c.x + r + 8f * _zoom, c.y - lh * 0.5f, lw, lh);
            string text = hot || _zoom >= 0.8f ? n.Text : ShortLabel(n);
            LabelText(n, label, hot ? Theme.TitleText : Theme.BodyText, _nodeStyle, text, left ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft);
        }

        /// <summary>段节点：深色实心 + 描边，名称旁注</summary>
        private void DrawStageNode(Node n, Vector2 c, float r, bool hot)
        {
            var box = new Rect(c.x - r, c.y - r, r * 2f, r * 2f);
            DSUIRoundArt.DrawDisc(box, new Color(0.075f, 0.075f, 0.080f, 0.82f));
            DSUIRoundArt.DrawRing(box, hot ? Theme.AccentRed : Theme.BorderDim);
            Rect label = new Rect(c.x - n.W * 0.5f * _zoom, c.y + r + 4f, n.W * _zoom, LABEL_H * _zoom);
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

        /// <summary>条目短标签：仅编号，供低缩放外环使用</summary>
        private static string ShortLabel(Node n)
        {
            int colon = n.Text.IndexOf(' ');
            return colon > 0 ? n.Text.Substring(0, colon) : n.Text;
        }

        #endregion
    }
}
