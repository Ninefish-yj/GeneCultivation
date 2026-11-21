// ============================================================
// 文件: AbilityTreeWindow.cs
// 职责: 独立全屏「超能树」窗口（墨韵重设计版）
// 结构: 体系 → 十二系 → 图鉴条目 → 三段进化
// 布局: 中央树图（可平移缩放）+ 左上标题区 + 右侧竖排导航 + 左下详情卡
// 交互: 拖拽平移 / 滚轮缩放 / 点击节点看详情 / 默认路径视图聚焦当前单位
// 入口: 单位窗口「超能」图标按钮；ESC 或导航栏关闭
// 数据: AbilityCodexDb + AbilityCodexSkills，纯展示层，不写存档
// 拆分: Theme 色板样式 / Shell 标题·导航·卡片 / Tree 节点·连线·命中
// ============================================================

using System;
using System.Collections.Generic;
using Code.Core;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    public partial class AbilityTreeWindow : MonoBehaviour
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
        private int _selectedSeries = -1;
        private Vector2 _cardScroll;
        private Vector2 _navScroll;

        private readonly List<Node> _nodes = new List<Node>(160);
        private readonly List<int[]> _edges = new List<int[]>(160);

        // 布局分区（屏幕坐标）
        private Rect _treeRect;
        private Rect _navRect;
        private Rect _headerRect;
        private Rect _cardRect;

        private GUIStyle _nodeStyle;
        private GUIStyle _titleStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _smallStyle;
        private GUIStyle _navTitleStyle;
        private GUIStyle _navItemActive;
        private GUIStyle _navItemNormal;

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
            w._selectedSeries = -1;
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
            LayoutRects();
            DrawRect(new Rect(0f, 0f, Screen.width, Screen.height), Theme.InkBg);

            BuildNodes();
            HandleInput();
            DrawEdges();
            DrawNodes();
            DrawHeader();
            DrawNav();
            DrawCard();
        }

        private void LayoutRects()
        {
            float navW = Mathf.Clamp(Screen.width * 0.17f, 148f, 184f);
            _navRect = new Rect(Screen.width - navW, 0f, navW, Screen.height);
            _treeRect = new Rect(0f, 0f, Screen.width - navW, Screen.height);
            _headerRect = new Rect(16f, 14f, _treeRect.width - 32f, 92f);

            float w = Mathf.Min(420f, _treeRect.width * 0.36f);
            float h = Mathf.Min(330f, Screen.height * 0.46f);
            _cardRect = new Rect(20f, Screen.height - h - 20f, w, h);
        }

        #endregion

        #region 输入

        private void HandleInput()
        {
            Event e = Event.current;
            if (e == null) return;

            bool overPanel = _navRect.Contains(e.mousePosition)
                || _headerRect.Contains(e.mousePosition)
                || _cardRect.Contains(e.mousePosition);

            if (e.type == EventType.ScrollWheel)
            {
                if (overPanel) return;
                Vector2 before = ToWorld(e.mousePosition);
                _zoom = Mathf.Clamp(_zoom * (1f - e.delta.y * 0.08f), ZOOM_MIN, ZOOM_MAX);
                Vector2 after = ToWorld(e.mousePosition);
                _pan += after - before;
                e.Use();
                return;
            }

            if (e.type == EventType.MouseDown && e.button == 0)
            {
                if (overPanel) return;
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

        #endregion

        #region 坐标与工具

        // 树图世界中心取树图区域中心，避开右侧导航栏
        private Vector2 TreeCenter => new Vector2(_treeRect.width * 0.5f, Screen.height * 0.5f);

        private Vector2 ToWorld(Vector2 pScreen)
        {
            return (pScreen - TreeCenter) / _zoom - _pan;
        }

        private Vector2 ToScreen(Vector2 pWorld)
        {
            return TreeCenter + (pWorld + _pan) * _zoom;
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

        private static void DrawSprite(Rect pRect, Sprite pSprite, Color pColor)
        {
            if (pSprite == null || pSprite.texture == null) return;
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTextureWithTexCoords(pRect, pSprite.texture, pSprite.textureRect);
            GUI.color = old;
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
