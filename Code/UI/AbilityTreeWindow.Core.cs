// ============================================================
// 文件: AbilityTreeWindow.Core.cs
// 职责: 窗口生命周期、布局、输入与通用绘制工具
// 说明: 墨韵重设计拆分为 Core / Shell / Theme / Tree 四个 partial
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
        private const float LABEL_H = 26f;
        // 放射星图几何（世界坐标，原点为星图中心）
        private const float RING_SERIES = 360f;   // 内环：十二系环绕半径
        private const float RING_ENTRY_A = 700f; // 外环条目内圈半径（交错排布）
        private const float RING_ENTRY_B = 764f; // 外环条目外圈半径
        private const float R_ROOT = 54f;         // 中心体系节点半径
        private const float R_SERIES = 34f;      // 系节点半径
        private const float R_ENTRY = 11f;       // 条目节点半径
        private const float R_STAGE = 16f;       // 段节点半径
        private const float SERIES_FAN = 12f;     // 单系条目扇区半角（度），留边界间隙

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
            public float W;       // 标签文字外接框宽度
            public float R;       // 节点半径（世界单位）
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
        private float _prevPinchDist = 0f;

        private bool[] _open = new bool[12];
        private string _selected = "";
        private int _selectedSeries = -1;
        private Vector2 _cardScroll;
        private Vector2 _navScroll;

        private readonly List<Node> _nodes = new List<Node>(160);
        private readonly List<int[]> _edges = new List<int[]>(160);

        private Rect _headerRect;
        private Rect _navRect;
        private Rect _cardRect;
        // 详情卡折叠：无选中时自动折叠为窄栏，避免遮挡左下树节点
        private bool _cardCollapsed;
        private string _prevSelected = "";
        private const float CARD_COLLAPSED_H = 46f;

        // IMGUI 约束：在 OnGUI 里直接改"选中/折叠"会让 Layout 与 Repaint 的控件组结构不一致，
        // GUILayout 会抛 "Mismatched LayoutGroup.Repaint" / "Getting control N's position"，
        // 随后被 OnGUI 的兜底 catch 吞成"绘制异常自动关闭"——表现为点一下就退。
        // 故所有由点击引发的状态变更排队到下一帧 Update（早于 OnGUI）统一落地。
        private string _queuedSelected;
        private bool _hasQueuedSelected;
        private int _queuedCollapse;   // 0 不变 1 收起 2 展开

        private void QueueSelect(string pId)
        {
            _queuedSelected = pId ?? "";
            _hasQueuedSelected = true;
        }

        private void QueueCollapse(bool pCollapsed)
        {
            _queuedCollapse = pCollapsed ? 1 : 2;
        }

        private void ApplyQueuedInput()
        {
            if (_hasQueuedSelected)
            {
                _selected = _queuedSelected;
                _hasQueuedSelected = false;
            }
            if (_queuedCollapse != 0)
            {
                _cardCollapsed = _queuedCollapse == 1;
                _queuedCollapse = 0;
            }
        }

        private GUIStyle _nodeStyle;
        private GUIStyle _titleStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _smallStyle;
        private GUIStyle _navTitleStyle;
        private GUIStyle _navItemActive;
        private GUIStyle _navItemNormal;
        private GUIStyle _displayStyle;
        private GUIStyle _kickerStyle;
        private GUIStyle _indexStyle;
        private GUIStyle _watermarkStyle;
        private GUIStyle _navMenuStyle;
        private GUIStyle _nodeLeadStyle;
        private GUIStyle _nodeStyleLeft;
        private GUIStyle _nodeStyleRight;
        private GUIStyle _cardHintStyle;
        private GUIStyle _chevronStyle;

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
            w._cardCollapsed = false;
            w._prevSelected = "";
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
            ApplyQueuedInput();
            if (_visible && Input.GetKeyDown(KeyCode.Escape)) Hide();
        }

        #endregion

        #region 绘制入口与布局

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
                // 落盘完整堆栈（ToString 含异常类型与行号），否则实机只看到一句 Message 无法定位崩溃点
                DSDebug.Error("[超能树] 绘制异常，自动关闭: " + e.ToString());
                Hide();
            }
        }

        private void DoGUI()
        {
            InitStyles();
            DrawRect(new Rect(0f, 0f, Screen.width, Screen.height), Theme.InkBg);

            float navW = Mathf.Clamp(Screen.width * 0.19f, 200f, 250f);
            float pad = 24f;
            _headerRect = new Rect(pad, 12f, Screen.width - navW - pad * 2f, 104f);
            _navRect = new Rect(Screen.width - navW, 0f, navW, Screen.height);
            float cardW = Mathf.Clamp(Screen.width * 0.40f, 380f, 640f);
            // 未选中节点时自动折叠详情卡，避免遮挡左下树节点；选中变化时自动展开
            bool hasSel = !string.IsNullOrEmpty(_selected);
            if (hasSel && _selected != _prevSelected) _cardCollapsed = false;
            _prevSelected = _selected;
            bool collapsed = _cardCollapsed || !hasSel;
            float cardH = collapsed ? CARD_COLLAPSED_H : Mathf.Clamp(Screen.height * 0.55f, 300f, 560f);
            _cardRect = new Rect(pad, Screen.height - cardH - pad, cardW, cardH);

            BuildNodes();
            HandleInput();
            if (Event.current.type == EventType.Repaint) HandleTouchPolledInput();
            DrawEdges();
            DrawNodes();
            DrawHeader();
            DrawNav();
            DrawCard();
        }

        #endregion

        #region 输入

        private void HandleInput()
        {
            // 有触摸触点时交给轮询分支，避免触摸合成鼠标事件造成双轨
            if (Input.touchCount > 0) return;

            Event e = Event.current;
            if (e == null) return;

            if (e.type == EventType.ScrollWheel)
            {
                if (IsOverChrome(e.mousePosition)) return;
                ApplyZoomAt(e.mousePosition, 1f - e.delta.y * 0.08f);
                e.Use();
                return;
            }

            if (e.type == EventType.MouseDown && e.button == 0)
            {
                if (IsOverChrome(e.mousePosition)) return;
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

        /// <summary>点落在标题/导航/详情卡等控件区，不接管星图平移缩放</summary>
        private bool IsOverChrome(Vector2 p)
        {
            return _headerRect.Contains(p) || _navRect.Contains(p) || _cardRect.Contains(p);
        }

        /// <summary>以锚点（GUI 屏幕坐标）为中心缩放，滚轮与捏合共用</summary>
        private void ApplyZoomAt(Vector2 anchor, float factor)
        {
            float before = _zoom;
            // 锚点世界坐标必须在改 _zoom 之前取：否则 beforeW 与 afterW 用的是同一缩放，
            // 差值恒为 0，_pan 永远不动，捏合/滚轮就退化成"绕视口中心缩放"。
            Vector2 beforeW = ToWorld(anchor);
            _zoom = Mathf.Clamp(_zoom * factor, ZOOM_MIN, ZOOM_MAX);
            if (Mathf.Abs(_zoom - before) > 0.0001f)
            {
                Vector2 afterW = ToWorld(anchor);
                _pan += afterW - beforeW;
            }
        }

        /// <summary>触屏轮询（Repaint 一帧一次）：双指捏合缩放 + 单指拖拽平移/点选</summary>
        private void HandleTouchPolledInput()
        {
            if (Input.touchCount >= 2)
            {
                _dragging = false;
                _dragMoved = false;
                Touch t0 = Input.GetTouch(0), t1 = Input.GetTouch(1);
                Vector2 mid = (t0.position + t1.position) * 0.5f;
                mid.y = Screen.height - mid.y; // 触摸原点左下 → GUI 原点左上
                if (!IsOverChrome(mid))
                {
                    float d = Vector2.Distance(t0.position, t1.position);
                    if (_prevPinchDist > 0f && Mathf.Abs(d - _prevPinchDist) > 1f)
                        ApplyZoomAt(mid, d / _prevPinchDist);
                    _prevPinchDist = d;
                }
                else _prevPinchDist = 0f;
                return;
            }

            _prevPinchDist = 0f;
            if (Input.touchCount != 1) return;

            Touch t = Input.GetTouch(0);
            Vector2 p = t.position;
            p.y = Screen.height - p.y;
            if (IsOverChrome(p)) { _dragging = false; return; }

            if (t.phase == TouchPhase.Began)
            {
                _dragging = true;
                _dragMoved = false;
                _dragStart = p;
                _panStart = _pan;
            }
            else if (t.phase == TouchPhase.Moved && _dragging)
            {
                Vector2 d = p - _dragStart;
                if (d.sqrMagnitude > 12f) _dragMoved = true;
                _pan = _panStart + d / _zoom;
            }
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
            {
                _dragging = false;
                if (!_dragMoved) ClickAt(p);
            }
        }

        #endregion

        #region 坐标与工具

        private Vector2 ViewCenter()
        {
            float left = _cardRect.xMax + 20f;
            float right = _navRect.x;
            if (right - left < 320f) return new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            return new Vector2((left + right) * 0.5f, Screen.height * 0.52f);
        }

        private Vector2 ToWorld(Vector2 pScreen)
        {
            Vector2 c = ViewCenter();
            return (pScreen - c) / _zoom - _pan;
        }

        private Vector2 ToScreen(Vector2 pWorld)
        {
            Vector2 c = ViewCenter();
            return c + (pWorld + _pan) * _zoom;
        }

        /// <summary>节点中心的屏幕坐标</summary>
        private Vector2 NodeCenter(Node pNode)
        {
            return ToScreen(pNode.Pos);
        }

        /// <summary>节点屏幕半径（含缩放）</summary>
        private float NodeRadius(Node pNode)
        {
            return pNode.R * _zoom;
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

        /// <summary>毛笔拖锋：三段不等宽的横线叠出收笔感</summary>
        private static void DrawBrushLine(Rect pRect, Color pColor)
        {
            float h = Mathf.Max(1f, pRect.height);
            DrawRect(new Rect(pRect.x, pRect.y, pRect.width * 0.96f, h * 0.44f), pColor);
            DrawRect(new Rect(pRect.x + pRect.width * 0.02f, pRect.y + h * 0.55f, pRect.width * 0.74f, h * 0.22f), pColor);
            DrawRect(new Rect(pRect.x + pRect.width * 0.06f, pRect.y, h * 0.9f, h), pColor);
        }

        /// <summary>四角裁切标记，替代整框描边</summary>
        private static void DrawCornerMarks(Rect pRect, Color pColor, float pLen)
        {
            DrawRect(new Rect(pRect.x, pRect.y, pLen, 1f), pColor);
            DrawRect(new Rect(pRect.x, pRect.y, 1f, pLen), pColor);
            DrawRect(new Rect(pRect.xMax - pLen, pRect.y, pLen, 1f), pColor);
            DrawRect(new Rect(pRect.xMax - 1f, pRect.y, 1f, pLen), pColor);
            DrawRect(new Rect(pRect.x, pRect.yMax - 1f, pLen, 1f), pColor);
            DrawRect(new Rect(pRect.x, pRect.yMax - pLen, 1f, pLen), pColor);
            DrawRect(new Rect(pRect.xMax - pLen, pRect.yMax - 1f, pLen, 1f), pColor);
            DrawRect(new Rect(pRect.xMax - 1f, pRect.yMax - pLen, 1f, pLen), pColor);
        }

        private static void DrawSprite(Rect pRect, Sprite pSprite, Color pColor)
        {
            if (pSprite == null) return;
            Texture2D tex = pSprite.texture;
            if (tex == null) return;
            Rect tr = pSprite.textureRect;
            Rect uv = new Rect(tr.x / tex.width, tr.y / tex.height, tr.width / tex.width, tr.height / tex.height);
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTextureWithTexCoords(pRect, tex, uv);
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
