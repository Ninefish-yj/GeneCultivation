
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

        private const float ZOOM_MIN = 0.2f;
        private const float ZOOM_MAX = 2.4f;
        private const float ZOOM_READABLE = 1f;
        private const float LABEL_H = 26f;
        private const float RING_SERIES = 360f;
        private const float R_ROOT = 54f;
        private const float R_SERIES = 34f;
        private const float R_BRANCH = 22f;
        private const float R_ENTRY = 11f;
        private const float R_STAGE = 16f;
        // 系列节点 → 分支节点 沿径向外推；分支节点 → 条目网格首行 沿径向外推。
        private const float BRANCH_PUSH = 150f;
        private const float BRANCH_SPREAD = 240f;
        private const float GRID_DEPTH = 132f;
        // 条目网格：标签放圆点下方居中，列距要盖住标签宽，行距要盖住标签高。
        private const float GRID_COL = 176f;
        private const float GRID_ROW = 52f;
        private const float GRID_PUSH = 220f;
        private const int GRID_MAX_COLS = 8;

        // 节点种类（决定画法与标签排法）。
        private const int KIND_ROOT = 0;
        private const int KIND_SERIES = 1;
        private const int KIND_ENTRY = 2;
        private const int KIND_STAGE = 3;
        private const int KIND_BRANCH = 4;

        /// <summary>节点标签最小像素字号：再小也保底这个可读下限。</summary>
        private const int MIN_LABEL_PX = 11;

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
            public float R;
            public int Kind;
            public bool Gold;

            /// <summary>标签压在圆点下方居中（网格排布用），而不是左右挂。</summary>
            public bool Stacked;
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

        /// <summary>当前展开条目的分支键（<c>系列序号:分支id</c>）；空串表示没有分支展开。一次只展一支。</summary>
        private string _openBranch = "";

        private string _selected = "";
        private int _selectedSeries = -1;
        private Vector2 _cardScroll;
        private Vector2 _navScroll;

        private readonly List<Node> _nodes = new List<Node>(160);
        private readonly List<int[]> _edges = new List<int[]>(160);

        /// <summary>已构建布局对应的签名；<see cref="_layoutValid"/> 为 true 时签名未变，复用缓存节点/连线。</summary>
        private AbilityTreeLayoutSignature _cachedSig;
        private bool _layoutValid;

        private Rect _headerRect;
        private Rect _navRect;
        private Rect _cardRect;
        private bool _cardCollapsed;
        private string _prevSelected = "";
        private Rect _mapRect;
        private static float Lh(int pBaseFont) { return DSGUIStylePool.LineH(pBaseFont); }
        private static float LabelH { get { return Mathf.Max(26f, Lh(12) + 6f); } }

        private string _queuedSelected;
        private bool _hasQueuedSelected;
        private int _queuedCollapse;

        /// <summary>换超能历史栈（纯逻辑类，存"切换前"的主超能 id）。</summary>
        private readonly AbilitySwitchHistory _abilityHistory = new AbilitySwitchHistory();

        /// <summary>面板内短提示（换超能/返回结果），只在屏幕上停留几秒。</summary>
        private string _notice = "";
        private float _noticeT;

        private const float NOTICE_SEC = 2.6f;

        /// <summary>给一条可见短提示（失败/成功都要有反馈，不静默）。</summary>
        private void Notice(string pText)
        {
            _notice = pText ?? "";
            _noticeT = string.IsNullOrEmpty(_notice) ? 0f : NOTICE_SEC;
        }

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

        /// <summary>右栏承用状态条；与 HUD 共用同一份取数与绘制。</summary>
        private readonly CultivationStatusView _statusView = new CultivationStatusView();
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
            if (wasVisible)
            {
                // 复用窗口但单位可能已更换，布局签名由 EnsureLayout 比对，先置脏兜底。
                w.InvalidateLayout();
                return;
            }

            w._pathMode = true;
            w._selected = "";
            w._pan = Vector2.zero;
            w._zoom = 1f;
            w._navScroll = Vector2.zero;
            w._openBranch = "";
            for (int i = 0; i < w._open.Length; i++) w._open[i] = false;
            w._cardCollapsed = false;
            w._prevSelected = "";
            w.InvalidateLayout();
            try
            {
                w._wasPaused = Config.paused;
                w._pauseCaptured = true;
                Config.paused = true;
            }
            catch (Exception e) { Code.Core.Safe.Report("AbilityTreeWindow", e); }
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
            catch (Exception e) { Code.Core.Safe.Report("AbilityTreeWindow", e); }
            w._visible = false;
            w._actor = null;
            w._dragging = false;
            w.InvalidateLayout();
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
            if (_noticeT > 0f)
            {
                _noticeT -= Time.deltaTime;
                if (_noticeT <= 0f) _notice = "";
            }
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
            { Code.Core.Safe.Report("AbilityTreeWindow", e); }
        }

        private void DoGUI()
        {
            InitStyles();
            CosmicCanvas.DrawBackdrop(new Rect(0f, 0f, Screen.width, Screen.height), 0.67f, 0.23f, 0.32f, false);
            InputBlocker.ReportWindowRect(new Rect(0f, 0f, Screen.width, Screen.height));

            bool hasSel = !string.IsNullOrEmpty(_selected);
            if (hasSel && _selected != _prevSelected)
            {
                _cardCollapsed = false;
                _cardScroll = Vector2.zero;
            }
            _prevSelected = _selected;
            bool collapsed = _cardCollapsed || !hasSel;
            Rect sa = Screen.safeArea;
            UiBox safe = TechniqueUiLayout.ScreenSafeArea(Screen.width, Screen.height, sa.x, sa.y, sa.width, sa.height);
            var frame = AbilityTreeFrameLayout.Resolve(safe, UIScale.Factor, collapsed);
            _headerRect = FrameRect(frame.Header);
            _navRect = FrameRect(frame.Navigation);
            _cardRect = FrameRect(frame.Card);
            Rect nextMap = FrameRect(frame.Map);
            bool resized = _mapRect.size != nextMap.size;
            _mapRect = nextMap;
            EnsureLayout();
            if (resized && _pathMode) FitPath();
            HandleInput();
            if (Event.current.type == EventType.Repaint) HandleTouchPolledInput();
            GUI.BeginGroup(_mapRect);
            DrawEdges();
            DrawNodes();
            GUI.EndGroup();
            DrawHeader();
            DrawNav();
            DrawCard();
            DrawNotice();
        }

        /// <summary>布局失效：下次 OnGUI 重建节点/连线。影响布局的状态改动（换单位/换超能/阶数/视图/展开系/分支/语言）后调用。</summary>
        private void InvalidateLayout()
        {
            _layoutValid = false;
        }

        /// <summary>签名未变时直接复用缓存的节点/连线；签名变化才清空重建。</summary>
        private void EnsureLayout()
        {
            AbilityTreeLayoutSignature sig = CollectLayoutSignature();
            if (_layoutValid && !AbilityTreeLayoutCache.NeedsRebuild(_cachedSig, sig)) return;
            BuildNodes();
            if (_pathMode) FitPath();
            _cachedSig = sig;
            _layoutValid = true;
        }

        /// <summary>采集当前影响布局的状态签名（与 <see cref="AbilityTreeWindow.BuildNodes"/> 读取的状态一致）。</summary>
        private AbilityTreeLayoutSignature CollectLayoutSignature()
        {
            AbilityCodexEntry cur = AbilityCodexIdentity.Get(_actor);
            return new AbilityTreeLayoutSignature
            {
                ActorId = _actor != null ? _actor.getID() : -1L,
                AbilityId = cur != null ? cur.Id : null,
                Stage = AbilityCodexStages.StageOf(_actor),
                PathMode = _pathMode,
                OpenBits = AbilityTreeLayoutCache.EncodeOpen(_open),
                OpenBranch = _openBranch,
                English = UILocalization.IsEnglishUI
            };
        }

        #endregion

        #region 输入

        private void HandleInput()
        {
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

        private bool IsOverChrome(Vector2 p)
        {
            return !_mapRect.Contains(p);
        }

        private void ApplyZoomAt(Vector2 anchor, float factor)
        {
            float before = _zoom;
            Vector2 beforeW = ToWorld(anchor);
            _zoom = Mathf.Clamp(_zoom * factor, ZOOM_MIN, ZOOM_MAX);
            if (Mathf.Abs(_zoom - before) > 0.0001f)
            {
                Vector2 afterW = ToWorld(anchor);
                _pan += afterW - beforeW;
            }
        }

        private void HandleTouchPolledInput()
        {
            if (Input.touchCount >= 2)
            {
                _dragging = false;
                _dragMoved = false;
                Touch t0 = Input.GetTouch(0), t1 = Input.GetTouch(1);
                Vector2 mid = (t0.position + t1.position) * 0.5f;
                mid.y = Screen.height - mid.y;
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

        private static Rect FrameRect(UiBox box) => new Rect(box.X, box.Y, box.W, box.H);

        private Vector2 ViewCenter() => _mapRect.center;

        // 路径从根向上生长，按首尾节点的位置居中，不在每帧重置手动缩放。
        private void FitPath()
        {
            if (AbilityCodexIdentity.Get(_actor) == null)
            {
                FocusWorld(Vector2.zero, FitRingZoom());
                return;
            }
            float top = 0f, halfW = 0f;
            foreach (Node node in _nodes)
            {
                top = Mathf.Min(top, node.Pos.y - node.R);
                halfW = Mathf.Max(halfW, Mathf.Abs(node.Pos.x) + node.W * 0.5f);
            }
            float bottom = R_ROOT + LabelH;
            FocusWorld(new Vector2(0f, (top + bottom) * 0.5f), FitZoom(halfW * 2f + 48f, bottom - top + 48f));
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

        private Vector2 NodeCenter(Node pNode)
        {
            return ToScreen(pNode.Pos);
        }

        private float NodeRadius(Node pNode)
        {
            return pNode.R * _zoom;
        }

        /// <summary>把世界坐标 <paramref name="pWorld"/> 居中到视口，并设缩放（夹在 ZOOM_MIN..ZOOM_MAX）。</summary>
        private void FocusWorld(Vector2 pWorld, float pZoom)
        {
            _zoom = Mathf.Clamp(pZoom, ZOOM_MIN, ZOOM_MAX);
            _pan = -pWorld;
        }

        /// <summary>内容占 pSpanW×pSpanH 时能整幅放下的缩放（上限 1，保证不放得过大）。</summary>
        private float FitZoom(float pSpanW, float pSpanH)
        {
            float z = Mathf.Min(_mapRect.width / Mathf.Max(1f, pSpanW), _mapRect.height / Mathf.Max(1f, pSpanH));
            return Mathf.Clamp(z, ZOOM_MIN, ZOOM_READABLE);
        }

        /// <summary>全图视图（根 + 十二系环）整幅放下的缩放。</summary>
        private float FitRingZoom()
        {
            float span = 2f * (RING_SERIES * 1.12f + 150f);
            return FitZoom(span, span);
        }

        private static string BranchKey(int pSi, string pBranchId)
        {
            return pSi + ":" + pBranchId;
        }

        private static void DrawRect(Rect pRect, Color pColor)
        {
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTexture(pRect, Texture2D.whiteTexture);
            GUI.color = old;
        }

        /// <summary>二次贝塞尔枝杈：两点之间走一段弧，而不是硬直连线；弯曲量随线长收。</summary>
        private static void DrawCurve(Vector2 pA, Vector2 pB, float pBend, Color pColor, float pWidth)
        {
            Vector2 dir = pB - pA;
            float len = dir.magnitude;
            if (len < 0.01f) return;
            Vector2 mid = (pA + pB) * 0.5f;
            // 侧向鼓：控制点沿法线偏移，pBend 带符号，正负决定往哪边弯。
            Vector2 normal = new Vector2(-dir.y, dir.x) / len;
            Vector2 ctrl = mid + normal * pBend;

            const int steps = 10;
            Vector2 prev = pA;
            for (int i = 1; i <= steps; i++)
            {
                float t = i / (float)steps;
                float u = 1f - t;
                Vector2 cur = u * u * pA + 2f * u * t * ctrl + t * t * pB;
                DrawLine(prev, cur, pColor, pWidth);
                prev = cur;
            }
        }

        private static void DrawLine(Vector2 pA, Vector2 pB, Color pColor, float pWidth)
        {
            float ang = Mathf.Atan2(pB.y - pA.y, pB.x - pA.x) * Mathf.Rad2Deg;
            Matrix4x4 save = GUI.matrix;
            GUIUtility.RotateAroundPivot(ang, pA);
            DrawRect(new Rect(pA.x, pA.y - pWidth * 0.5f, Vector2.Distance(pA, pB), pWidth), pColor);
            GUI.matrix = save;
        }

        private static void DrawBrushLine(Rect pRect, Color pColor)
        {
            float h = Mathf.Max(1f, pRect.height);
            DrawRect(new Rect(pRect.x, pRect.y, pRect.width * 0.96f, h * 0.44f), pColor);
            DrawRect(new Rect(pRect.x + pRect.width * 0.02f, pRect.y + h * 0.55f, pRect.width * 0.74f, h * 0.22f), pColor);
            DrawRect(new Rect(pRect.x + pRect.width * 0.06f, pRect.y, h * 0.9f, h), pColor);
        }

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
            return UILocalization.IsEnglishUI ? pEn : pCz;
        }

        private static string SeriesName(int pIndex)
        {
            return UILocalization.IsEnglishUI ? SeriesEn[pIndex] : SeriesCz[pIndex];
        }

        private static string BranchName(AbilityBranchDef pBranch)
        {
            if (pBranch == null) return "";
            return UILocalization.IsEnglishUI ? pBranch.NameEn : pBranch.NameZh;
        }

        /// <summary>条目所属分支名（如「火系」）；该系没有分支层时返回空串。</summary>
        private static string BranchNameOf(AbilityCodexEntry pEntry)
        {
            return BranchName(AbilityCodexBranches.Find(pEntry.Series, AbilityCodexBranches.BranchIdOf(pEntry)));
        }

        private static string DisplayName(AbilityCodexEntry pEntry)
        {
            if (UILocalization.IsEnglishUI && !string.IsNullOrEmpty(pEntry.NameEn)) return pEntry.NameEn;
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
