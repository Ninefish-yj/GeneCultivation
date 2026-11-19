// ============================================================
// 文件: AbilityTreeWindow.cs
// 职责: 独立全屏「超能树」窗口（v0.51.0 重设计）
// 结构: 体系 → 十二系 → 图鉴条目 → 三段进化
// 交互: 拖拽平移 / 滚轮缩放 / 点击节点看详情 / 默认路径视图聚焦当前单位
// 入口: 单位窗口「超能」图标按钮；ESC 或右上角关闭
// 数据: AbilityCodexDb + AbilityCodexSkills，纯展示层，不写存档
// ============================================================

using System;
using System.Collections.Generic;
using Code.Core;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    public class AbilityTreeWindow : MonoBehaviour
    {
        private static AbilityTreeWindow _instance;

        private const float ZOOM_MIN = 0.25f;
        private const float ZOOM_MAX = 1.6f;
        private const float NODE_H = 30f;
        // 全图模式行距：单系展开 33 条时条目列高约 990px，行距需大于它才能避免压到下一行系节点
        private const float ROW_GAP = 1120f;

        private static readonly string[] SeriesCz =
        {
            "元素系", "兽化系", "体质系", "感知系", "心灵系", "空间系",
            "时间系", "生命系", "死亡系", "命运系", "机械系", "概念系"
        };
        private static readonly string[] SeriesEn =
        {
            "Element", "Beast", "Body", "Perception", "Mind", "Space",
            "Time", "Life", "Death", "Fate", "Machine", "Concept"
        };

        private sealed class Node
        {
            public string Id;
            public string Text;
            public Vector2 Pos;
            public float W;
            public int Kind;      // 0 体系 1 系 2 条目 3 段
            public bool Gold;
        }

        private bool _visible;
        private Actor _actor;
        private bool _pathMode = true;
        private bool _wasPaused;
        private bool _pauseCaptured;

        private Vector2 _pan;
        private float _zoom = 1f;
        private bool _dragging;
        private bool _dragMoved;
        private Vector2 _dragStart;
        private Vector2 _panStart;

        private bool[] _open = new bool[12];
        private string _selected = "";
        private Vector2 _cardScroll;

        private readonly List<Node> _nodes = new List<Node>(160);
        private readonly List<int[]> _edges = new List<int[]>(160);
        private Rect _toolbarRect;
        private Rect _cardRect;

        private GUIStyle _nodeStyle;
        private GUIStyle _titleStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _smallStyle;

        #region 开关

        public static void Show(Actor pActor)
        {
            if (pActor == null) return;
            AbilityTreeWindow w = Ensure();
            bool wasVisible = w._visible;
            w._actor = pActor;
            w._visible = true;
            if (wasVisible) return;

            // 默认路径视图：聚焦当前单位所在链路
            w._pathMode = true;
            w._selected = "";
            w._pan = Vector2.zero;
            w._zoom = 1f;
            for (int i = 0; i < w._open.Length; i++) w._open[i] = false;
            try
            {
                w._wasPaused = Config.paused;
                w._pauseCaptured = true;
                Config.paused = true;
            }
            catch (Exception e) { DSDebug.Verbose("[超能树] 暂停捕获失败: " + e.Message); }
        }

        public static void Hide()
        {
            if (_instance == null) return;
            AbilityTreeWindow w = _instance;
            if (!w._visible && !w._pauseCaptured) return;
            try
            {
                if (w._pauseCaptured) { Config.paused = w._wasPaused; w._pauseCaptured = false; }
            }
            catch (Exception e) { DSDebug.Verbose("[超能树] 恢复暂停失败: " + e.Message); }
            w._visible = false;
            w._actor = null;
            w._dragging = false;
        }

        public static void Toggle(Actor pActor)
        {
            if (_instance != null && _instance._visible) Hide();
            else Show(pActor);
        }

        private static AbilityTreeWindow Ensure()
        {
            if (_instance != null) return _instance;
            var go = new GameObject("[GeneCultivation] AbilityTree");
            UnityEngine.Object.DontDestroyOnLoad(go);
            _instance = go.AddComponent<AbilityTreeWindow>();
            return _instance;
        }

        private void Update()
        {
            if (_visible && Input.GetKeyDown(KeyCode.Escape)) Hide();
        }

        #endregion

        #region 绘制入口

        private void OnGUI()
        {
            if (!_visible) return;
            if (_actor == null || !_actor.isAlive())
            {
                Hide();
                return;
            }
            try
            {
                DoGUI();
            }
            catch (Exception e)
            {
                DSDebug.Error("[超能树] 绘制异常，自动关闭: " + e.Message);
                Hide();
            }
        }

        private void DoGUI()
        {
            InitStyles();
            DrawRect(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0.03f, 0.04f, 0.07f, 0.94f));

            BuildNodes();
            HandleInput();
            DrawEdges();
            DrawNodes();
            DrawToolbar();
            DrawCard();
        }

        private void InitStyles()
        {
            _nodeStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 12, wordWrap = false };
            _nodeStyle.normal.textColor = Color.white;
            _titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold };
            _titleStyle.normal.textColor = new Color(1f, 0.86f, 0.5f);
            _bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, wordWrap = true };
            _bodyStyle.normal.textColor = new Color(0.86f, 0.89f, 0.95f);
            _smallStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, wordWrap = true };
            _smallStyle.normal.textColor = new Color(0.62f, 0.68f, 0.78f);
        }

        #endregion

        #region 布局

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
                if (!_open[i]) continue;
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

        #region 输入

        private void HandleInput()
        {
            Event e = Event.current;
            if (e == null) return;

            if (e.type == EventType.ScrollWheel && !_cardRect.Contains(e.mousePosition))
            {
                Vector2 before = ToWorld(e.mousePosition);
                _zoom = Mathf.Clamp(_zoom * (1f - e.delta.y * 0.08f), ZOOM_MIN, ZOOM_MAX);
                Vector2 after = ToWorld(e.mousePosition);
                _pan += after - before;
                e.Use();
                return;
            }

            if (e.type == EventType.MouseDown && e.button == 0)
            {
                if (_toolbarRect.Contains(e.mousePosition) || _cardRect.Contains(e.mousePosition)) return;
                _dragging = true;
                _dragMoved = false;
                _dragStart = e.mousePosition;
                _panStart = _pan;
                e.Use();
                return;
            }
            if (e.type == EventType.MouseDrag && _dragging)
            {
                Vector2 d = e.mousePosition - _dragStart;
                if (d.sqrMagnitude > 12f) _dragMoved = true;
                _pan = _panStart + d / _zoom;
                e.Use();
                return;
            }
            if (e.type == EventType.MouseUp && e.button == 0 && _dragging)
            {
                _dragging = false;
                if (!_dragMoved) ClickAt(e.mousePosition);
                e.Use();
            }
        }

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
                DrawLine(new Vector2(a.Pos.x, a.Pos.y - NODE_H * 0.5f), new Vector2(b.Pos.x, b.Pos.y + NODE_H * 0.5f),
                    new Color(0.35f, 0.45f, 0.6f, 0.55f), Mathf.Max(1f, 1.2f * _zoom));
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
                Color fill = n.Kind switch
                {
                    0 => new Color(0.30f, 0.24f, 0.10f, 0.95f),
                    1 => new Color(0.14f, 0.20f, 0.32f, 0.95f),
                    2 => new Color(0.12f, 0.16f, 0.24f, 0.95f),
                    _ => new Color(0.10f, 0.13f, 0.19f, 0.95f)
                };
                if (n.Gold || sel) fill = new Color(0.45f, 0.34f, 0.10f, 0.96f);
                DrawRect(new Rect(r.x - 1f, r.y - 1f, r.width + 2f, r.height + 2f),
                    n.Gold ? new Color(1f, 0.78f, 0.35f, 0.9f) : new Color(0.28f, 0.36f, 0.5f, 0.8f));
                DrawRect(r, fill);
                if (n.Kind != 2 || _zoom >= 0.55f)
                {
                    Color old = GUI.color;
                    GUI.color = sel || n.Gold ? new Color(1f, 0.94f, 0.78f) : Color.white;
                    GUI.Label(r, n.Text, _nodeStyle);
                    GUI.color = old;
                }
            }
        }

        private void DrawToolbar()
        {
            _toolbarRect = new Rect(16f, 14f, Screen.width - 32f, 40f);
            GUILayout.BeginArea(_toolbarRect);
            GUILayout.BeginHorizontal();
            GUI.color = new Color(1f, 0.86f, 0.5f);
            GUILayout.Label(Bi("超能树", "Ability Tree"), _titleStyle);
            GUI.color = Color.white;
            GUILayout.Space(16f);
            if (GUILayout.Button(_pathMode ? Bi("全图视图", "Full Map") : Bi("路径视图", "Path View"), GUILayout.Width(92f)))
            {
                _pathMode = !_pathMode;
                _zoom = _pathMode ? 1f : 0.45f;
                _pan = _pathMode ? Vector2.zero : new Vector2(0f, 520f);
            }
            if (GUILayout.Button(Bi("聚焦当前", "Focus Current"), GUILayout.Width(92f)))
            {
                AbilityCodexEntry cur = AbilityCodexIdentity.Get(_actor);
                _pathMode = true;
                _zoom = 1f;
                _pan = Vector2.zero;
                _selected = cur != null ? "entry:" + cur.Id : "";
            }
            if (GUILayout.Button(Bi("重置视图", "Reset View"), GUILayout.Width(92f)))
            {
                _zoom = _pathMode ? 1f : 0.45f;
                _pan = _pathMode ? Vector2.zero : new Vector2(0f, 520f);
            }
            GUILayout.FlexibleSpace();
            GUILayout.Label(Bi("拖拽平移 · 滚轮缩放 · 点击节点看详情", "Drag to pan · wheel to zoom · click a node"),
                _smallStyle, GUILayout.Width(260f));
            if (GUILayout.Button(Bi("关闭", "Close"), GUILayout.Width(70f))) Hide();
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void DrawCard()
        {
            float w = Mathf.Min(430f, Screen.width * 0.34f);
            float h = Mathf.Min(340f, Screen.height * 0.45f);
            _cardRect = new Rect(Screen.width - w - 20f, Screen.height - h - 20f, w, h);
            DrawRect(_cardRect, new Color(0.07f, 0.09f, 0.14f, 0.97f));
            DrawRect(new Rect(_cardRect.x, _cardRect.y, _cardRect.width, 2f), new Color(0.85f, 0.68f, 0.3f, 0.9f));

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
                GUILayout.Label(Bi("点击任意节点查看详情。金色节点是当前单位的超能。",
                    "Click any node for detail. Gold marks the selected unit's ability."), _bodyStyle);
                return;
            }
            if (_selected.StartsWith("series:"))
            {
                int si = int.Parse(_selected.Substring(7));
                GUILayout.Label(SeriesName(si), _titleStyle);
                GUILayout.Space(4f);
                GUILayout.Label(Bi("共 ", "Entries: ") + AbilityCodexDb.BySeries((AbilitySeries)si).Count + Bi(" 条", ""), _bodyStyle);
                GUILayout.Label(_pathMode || !_open[si] ? Bi("在全图视图点击系列节点可展开条目。", "Switch to full map and click the series node to expand entries.")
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

        #region 坐标与工具

        private Vector2 ToWorld(Vector2 pScreen)
        {
            var c = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            return (pScreen - c) / _zoom - _pan;
        }

        private Vector2 ToScreen(Vector2 pWorld)
        {
            var c = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            return c + (pWorld + _pan) * _zoom;
        }

        private Rect NodeRect(Node pNode)
        {
            Vector2 s = ToScreen(pNode.Pos);
            float w = pNode.W * _zoom;
            float h = NODE_H * _zoom;
            return new Rect(s.x - w * 0.5f, s.y - h * 0.5f, w, h);
        }

        private static void DrawRect(Rect pRect, Color pColor)
        {
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTexture(pRect, Texture2D.whiteTexture);
            GUI.color = old;
        }

        private static void DrawLine(Vector2 pA, Vector2 pB, Color pColor, float pWidth)
        {
            float ang = Mathf.Atan2(pB.y - pA.y, pB.x - pA.x) * Mathf.Rad2Deg;
            Matrix4x4 save = GUI.matrix;
            GUIUtility.RotateAroundPivot(ang, pA);
            DrawRect(new Rect(pA.x, pA.y - pWidth * 0.5f, Vector2.Distance(pA, pB), pWidth), pColor);
            GUI.matrix = save;
        }

        private static string Bi(string pCz, string pEn)
        {
            return UILocalization.CurrentLanguage == "en" ? pEn : pCz;
        }

        private static string SeriesName(int pIndex)
        {
            return UILocalization.CurrentLanguage == "en" ? SeriesEn[pIndex] : SeriesCz[pIndex];
        }

        private static string DisplayName(AbilityCodexEntry pEntry)
        {
            if (UILocalization.CurrentLanguage == "en" && !string.IsNullOrEmpty(pEntry.NameEn)) return pEntry.NameEn;
            return pEntry.Name;
        }

        private static string NumberOf(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return "000";
            int i = pEntry.Id.LastIndexOf('_');
            return i >= 0 ? pEntry.Id.Substring(i + 1) : "000";
        }

        #endregion
    }
}
