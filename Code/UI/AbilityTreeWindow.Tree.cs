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
                Add("root", Bi("超能体系", "Ability System"), new Vector2(0f, 80f), NODE_ROOT_D, 0, false);
                int si = (int)cur.Series;
                Add("series:" + si, SeriesName(si), new Vector2(0f, -70f), NODE_CAT_D, 1, false);
                Add("entry:" + cur.Id, "#" + NumberOf(cur) + " " + DisplayName(cur), new Vector2(0f, -220f), NODE_CAT_D, 2, true);
                CodexSkillSet set = AbilityCodexSkills.Of(cur);
                if (set != null)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        CodexSkillStage st = set.StageAt(k + 1);
                        Add("stage:" + cur.Id + ":" + (k + 1), (k + 1) + "段 " + st.Name,
                            new Vector2((k - 1) * 230f, -380f), STAGE_D, 3, (k + 1) == curStage);
                    }
                }
                Edge(0, 1); Edge(1, 2);
                if (set != null) { Edge(2, 3); Edge(2, 4); Edge(2, 5); }
                return;
            }

            // 全图辐射：根居中，十二系沿圆环均分；展开的系条目叶两圈环绕其系圆外侧
            Add("root", Bi("超能体系", "Ability System"), Vector2.zero, NODE_ROOT_D, 0, false);
            for (int i = 0; i < 12; i++)
            {
                float ang = SeriesAngle(i);
                Add("series:" + i, SeriesName(i), Radial(ang, RADIUS_CAT), NODE_CAT_D, 1, false);
                Edge(0, 1 + i);
            }
            // 条目节点需在父节点索引确定后追加，避免边索引偏移
            for (int i = 0; i < 12; i++)
            {
                if (!_open[i]) continue;
                int seriesIndex = IndexOf("series:" + i);
                IReadOnlyList<AbilityCodexEntry> list = AbilityCodexDb.BySeries((AbilitySeries)i);
                float catAng = SeriesAngle(i);
                int half = (list.Count + 1) / 2;
                for (int k = 0; k < list.Count; k++)
                {
                    AbilityCodexEntry e = list[k];
                    bool ringOuter = k >= half;
                    int ringCount = ringOuter ? list.Count - half : half;
                    int ringIdx = ringOuter ? k - half : k;
                    float t = ringCount <= 1 ? 0.5f : ringIdx / (float)(ringCount - 1);
                    float off = Mathf.Lerp(-LEAF_FAN, LEAF_FAN, t);
                    float orbit = ringOuter ? LEAF_ORBIT2 : LEAF_ORBIT1;
                    Vector2 pos = Radial(catAng + off, RADIUS_CAT + orbit);
                    bool gold = cur != null && cur.Id == e.Id;
                    Add("entry:" + e.Id, "#" + NumberOf(e) + " " + DisplayName(e), pos, LEAF_D, 2, gold);
                    Edge(seriesIndex, _nodes.Count - 1);
                }
            }
        }

        /// <summary>第 i 系在圆环上的起始角（度，-90=正上方，顺时针）。</summary>
        private static float SeriesAngle(int i) => -90f + i * (360f / 12f);

        /// <summary>极坐标 → 世界中心坐标（angleDeg 度，radius 世界单位）。</summary>
        private static Vector2 Radial(float angleDeg, float radius)
        {
            float rad = angleDeg * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(rad) * radius, Mathf.Sin(rad) * radius);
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
                Vector2 c = ToScreen(n.Pos);
                float rr = n.W * 0.5f * _zoom;
                if ((pMouse - c).sqrMagnitude > rr * rr) continue;
                if (n.Id == "root") return;
                if (n.Id.StartsWith("series:"))
                {
                    int si = int.Parse(n.Id.Substring(7));
                    _selectedSeries = si;
                    if (_pathMode) { _pathMode = false; _pendingFit = true; }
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
                // 圆形节点：端点沿中心连线方向缩进各自半径，连线贴合圆边
                Vector2 fromC = ToScreen(a.Pos);
                Vector2 toC = ToScreen(b.Pos);
                Vector2 dir = toC - fromC;
                float len = dir.magnitude;
                if (len < 0.001f) continue;
                dir /= len;
                Vector2 from = fromC + dir * (a.W * 0.5f * _zoom);
                Vector2 to = toC - dir * (b.W * 0.5f * _zoom);
                DrawLine(from, to, line, Mathf.Max(1f, 1.2f * _zoom));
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

                Color fill = n.Kind switch
                {
                    0 => Theme.PanelBg,
                    1 => Theme.PanelBg,
                    2 => Theme.PanelSoft,
                    _ => Theme.PanelSoft
                };
                Color border = hot ? Theme.AccentRed : (n.Kind == 0 ? Theme.TitleText : Theme.Border);

                float d = r.width;
                // 外圈描边圆 → 内圆深底（形成墨韵彩环）
                GUI.color = border;
                GUI.DrawTexture(r, _circleTex);
                float inner = d * 0.82f;
                Rect ir = new Rect(r.x + (d - inner) * 0.5f, r.y + (d - inner) * 0.5f, inner, inner);
                GUI.color = fill;
                GUI.DrawTexture(ir, _circleTex);
                GUI.color = Color.white;

                // 当前单位：右上角红色小圆点
                if (n.Gold)
                {
                    float dot = Mathf.Max(5f, 8f * _zoom);
                    GUI.color = Theme.AccentRed;
                    GUI.DrawTexture(new Rect(r.xMax - dot - 1f, r.y - dot * 0.6f, dot, dot), _circleTex);
                    GUI.color = Color.white;
                }

                // 条目叶偏小，缩放不足时不显名；字号按层级分级；叶上只显编号，全名看详情卡
                bool showName = n.Kind != 2 || _zoom >= 0.45f;
                if (showName)
                {
                    string label = n.Text;
                    if (n.Kind == 2)
                    {
                        int sp = n.Text.IndexOf(' ');
                        if (sp > 0) label = n.Text.Substring(0, sp);
                    }
                    float labelH = 18f;
                    Rect lr = new Rect(r.x, r.center.y - labelH * 0.5f, r.width, labelH);
                    int fs = n.Kind switch { 0 => 16, 1 => 13, 3 => 11, _ => 10 };
                    if (_nodeStyle.fontSize != fs) _nodeStyle.fontSize = fs;
                    Color text = hot ? Theme.TitleText : (n.Kind == 3 ? Theme.FaintText : Theme.BodyText);
                    Color old = GUI.color;
                    GUI.color = text;
                    GUI.Label(lr, label, _nodeStyle);
                    GUI.color = old;
                }
            }
        }

        #endregion
    }
}
