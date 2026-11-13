// ============================================================
// 全屏超能树窗口 · 树图渲染引擎（v0.18.0 重写）
// 大众认知超能 = 超能体系 → 12 大类 → 小类 → 超能（196+ 超能叶子）
// 引擎借鉴诸天神座道途树（DaoTuDiagram）：
//   · 平移（拖动）+ 滚轮缩放（0.08x~2x，以鼠标为中心）
//   · 滚动网格背景 + 缩放分级渲染（远处只画色块边框 → 拉近显名 → 更近显标签徽章）
//   · 当前单位超能：金色高亮（节点 + 父链连线）
//   · 点击节点 → 右下详情卡（超能：主/副标签/效果/亲和条；大类/小类：概览）
//   · 工具栏：聚焦当前超能 / 重置视图
// 纯展示层，不写任何业务数据。数据与布局由 PrototypeTreeData.cs 提供。
// 接口兼容：Show/Hide/Toggle/OnGUI 由 AbilityCodexPanel 全局驱动。
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Realm.Prototype;

namespace Code.UI
{
    public class PrototypeWindow
    {
        #region 静态实例
        private static PrototypeWindow _instance;
        public static PrototypeWindow Instance => _instance ?? (_instance = new PrototypeWindow());
        #endregion

        #region 常量

        private static float TITLE_HEIGHT => 56f;
        private static float TOOLBAR_H => 44f;
        private const float ZOOM_MIN = 0.08f;
        private const float ZOOM_MAX = 2f;
        private const float LINE_THICK = 2f;

    private static Rect ScreenRectPixels => new Rect(0f, 0f, Screen.width, Screen.height);
        #endregion

        #region 实例变量
        private Rect _fullScreenRect;
        private Vector2 _detailScroll;
        private float _styleScale = -1f;   // v0.26.48：当前样式对应的字体倍率   // v0.26.45：详情卡内容滚动位置（大字时内容可滚动）
        private bool _visible;
        private Actor _selectedActor;
        private ProtoTreeLayout _layout;
        private Vector2 _pan;          // 屏幕平移（世界坐标 → 屏幕：w*zoom + pan）
        private float _zoom = 1f;
        private bool _draging;
        private Vector2 _dragStart;
        private Vector2 _panStart;
        private string _focusNodeId;   // 点击选中的节点（详情卡；默认=当前超能）
        private bool _pathMode = true; // 仅路径模式：只显示当前超能所在链路（超能叶→小类→系→根）
        // v0.45.12：分类节点展开状态（路径模式下点击展开显示该分类下所有子节点）
        private readonly HashSet<string> _expandedNodes = new HashSet<string>();
        // 仅路径模式：链上节点紧凑重排（根在下→叶在上，居中堆叠，连线自然变短）
        private string _chainCacheKey;                               // 缓存对应的 activeId
        private readonly Dictionary<string, Vector2> _chainPos = new Dictionary<string, Vector2>();
        private float _chainMaxW, _chainMaxH;
        private float _prevPinchDist;  // 双指捏合上次距离（0=未在捏合）
        private Texture2D _bgTex;
        private Texture2D _titleBgTex;
        private Texture2D _cardBgTex;
        private Texture2D _nodeBgTex;
        private Texture2D _nodeActiveBgTex;
        private Texture2D _nodeRoundedTex;    // 圆角节点底（白色，DrawNodes 染色；v0.18.94 起仅备用）
        private Texture2D _badgeRoundedTex;   // 圆角标签徽章底（白色，染色；备用）
        private Texture2D _circleTex;         // 圆形徽章（白色，染色）
        private Texture2D _nodeCircleTex;     // v0.18.94 圆形节点底（128px 白圆，放大不糊，染色）
        private GUIStyle _titleStyle;
        private GUIStyle _rootStyle;
        private GUIStyle _nodeStyle;
        private GUIStyle _subStyle;
        private GUIStyle _leafStyle;
        private GUIStyle _tagStyle;
        private GUIStyle _descStyle;
        private GUIStyle _infoStyle;
        private GUIStyle _buttonStyle;
        private GUIStyle _closeBtnStyle;
        private GUIStyle _detailNameStyle;
        private GUIStyle _badgeStyle;
        private GUIStyle[] _badgeStyles;   // 8~12 号五档缓存（禁止 OnGUI 内 new GUIStyle）
        private bool _wasPaused;         // 打开前的暂停态（关闭时精确恢复）
        private bool _pauseCaptured;
        #endregion

        #region 静态方法（接口兼容 v0.17.x）
        public static void Ensure()
        {
            if (_instance == null) _instance = new PrototypeWindow();
        }

        public static void Show(Actor actor)
        {
            bool wasVisible = Instance._visible;
            Instance._selectedActor = actor;
            Instance._visible = true;
            Instance._layout = ProtoTreeLayoutBuilder.Build();
            Instance._focusNodeId = null;
            if (!wasVisible)
            {
                MouseOverlayBlocker.RequestBlock();
                // 大窗规范：记录原暂停态并强制暂停，关闭时精确恢复
                try
                {
                    Instance._wasPaused = Config.paused;
                    Instance._pauseCaptured = true;
                    Config.paused = true;
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 超能树暂停捕获失败: " + dsEx.Message); }
                // 默认仅路径模式：直接聚焦当前超能的链路；未觉醒则 Fit 全树
                var proto = PrototypeRegistry.GetForActor(Instance._selectedActor);
                Instance._pathMode = true;
                if (proto != null) Instance.FocusChain(proto.Id);
                else Instance.ResetView();
            }
            Instance.InitTextures();
            // 样式惰性初始化必须在 OnGUI 内（new GUIStyle 读 GUI.skin）
        }

        public static void Hide()
        {
            if (Instance._visible)
            {
                MouseOverlayBlocker.ReleaseBlock();
                if (Instance._pauseCaptured)
                {
                    try { Config.paused = Instance._wasPaused; } catch { }
                    Instance._pauseCaptured = false;
                }
            }
            Instance._visible = false;
            Instance._selectedActor = null;   // 关窗不持有 Actor 引用（指南 7.2）
        }

        public static void Toggle(Actor actor)
        {
            if (Instance._visible) Hide();
            else Show(actor);
        }

        public static bool IsVisible()
        {
            return Instance._visible;
        }
        #endregion

        #region 初始化
        private void InitTextures()
        {
            if (_bgTex == null) _bgTex = MakeSolidTexture(2, 2, new Color(0.06f, 0.07f, 0.10f, 0.95f));
            if (_titleBgTex == null) _titleBgTex = MakeSolidTexture(2, 2, new Color(0.12f, 0.13f, 0.17f, 0.98f));
            if (_cardBgTex == null) _cardBgTex = MakeSolidTexture(2, 2, new Color(0.10f, 0.11f, 0.14f, 0.96f));
            if (_nodeRoundedTex == null) _nodeRoundedTex = MakeRoundedRectTexture(96, 40, 0.24f, Color.white);
            if (_badgeRoundedTex == null) _badgeRoundedTex = MakeRoundedRectTexture(48, 24, 0.30f, Color.white);
            if (_circleTex == null) _circleTex = MakeCircleTexture(64, Color.white);
            // v0.18.94：圆形节点底（128px 白圆，放大到 100px 直径不糊；GUI.color 染色）
            if (_nodeCircleTex == null) _nodeCircleTex = MakeCircleTexture(128, Color.white);
            // 兼容保留（绘制处以圆角纹理为主）
            if (_nodeBgTex == null) _nodeBgTex = MakeSolidTexture(2, 2, new Color(0.15f, 0.16f, 0.21f, 0.95f));
            if (_nodeActiveBgTex == null) _nodeActiveBgTex = MakeSolidTexture(2, 2, new Color(0.36f, 0.32f, 0.18f, 0.98f));
        }

        private void InitStyles()
        {
            // v0.26.48：本窗口样式全部按「界面字体倍率」生成；倍率变化时整体重建（否则超能树文字不随滑块变化）
            float styleScale = Code.Core.GeneCultivationConfig.UiFontScale;
            if (Mathf.Abs(_styleScale - styleScale) > 0.001f)
            {
                _styleScale = styleScale;
                _titleStyle = null; _rootStyle = null; _nodeStyle = null; _subStyle = null; _leafStyle = null;
                _tagStyle = null; _descStyle = null; _infoStyle = null; _buttonStyle = null; _closeBtnStyle = null;
                _detailNameStyle = null; _badgeStyle = null; _badgeStyles = null;
            }
            System.Func<int, int> S = n => Code.Core.GeneCultivationConfig.ScaleFont(n);
            if (_titleStyle == null) _titleStyle = new GUIStyle(GUI.skin.label) { fontSize = S(16), fontStyle = FontStyle.Bold };            if (_rootStyle == null) _rootStyle = new GUIStyle(GUI.skin.label) { fontSize = S(20), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            if (_nodeStyle == null) _nodeStyle = new GUIStyle(GUI.skin.label) { fontSize = S(15), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            if (_subStyle == null) _subStyle = new GUIStyle(GUI.skin.label) { fontSize = S(13), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            if (_leafStyle == null) _leafStyle = new GUIStyle(GUI.skin.label) { fontSize = S(12), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            if (_tagStyle == null) _tagStyle = new GUIStyle(GUI.skin.label) { fontSize = S(10), alignment = TextAnchor.MiddleCenter };
            if (_descStyle == null) _descStyle = new GUIStyle(GUI.skin.label) { fontSize = S(12), wordWrap = true };
            if (_infoStyle == null) _infoStyle = new GUIStyle(GUI.skin.label) { fontSize = S(11), wordWrap = true };
            if (_buttonStyle == null) _buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = S(12), fontStyle = FontStyle.Bold };
            if (_closeBtnStyle == null) _closeBtnStyle = new GUIStyle(GUI.skin.button) { fontSize = S(18), fontStyle = FontStyle.Bold };
            if (_detailNameStyle == null) _detailNameStyle = new GUIStyle(GUI.skin.label) { fontSize = S(16), fontStyle = FontStyle.Bold, wordWrap = true };
            if (_badgeStyle == null)
            {
                _badgeStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
                _badgeStyles = new GUIStyle[5];
                for (int bi = 0; bi < _badgeStyles.Length; bi++)
                {
                    _badgeStyles[bi] = new GUIStyle(_badgeStyle) { fontSize = S(8 + bi) };
                }
            }
        }

        private static Texture2D MakeSolidTexture(int width, int height, Color color)
        {
            Texture2D tex = new Texture2D(width, height);
            Color[] pixels = new Color[width * height];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }
        #endregion

        #region 视图控制
        /// <summary>重置视图：Fit 全树</summary>
        private void ResetView()
        {
            _zoom = 1f;
            _pan = Vector2.zero;
            if (_layout != null) FitToRect(_layout.Bounds);
        }

        /// <summary>把世界矩形缩放到可视区域（自适应缩放上限 1x）</summary>
        private void FitToRect(Rect worldRect)
        {
            float areaW = Screen.width - 24f;
            float areaH = Screen.height - TITLE_HEIGHT - TOOLBAR_H - 80f;
            if (worldRect.width < 1f || worldRect.height < 1f || areaW < 10f || areaH < 10f) return;
            float zx = areaW / worldRect.width;
            float zy = areaH / worldRect.height;
            _zoom = Mathf.Clamp(Mathf.Min(zx, zy), 0.02f, 1f);   // Fit 场景放宽下限（274 节点大树可完整显示）
            float cx = worldRect.center.x * _zoom;
            float cy = worldRect.center.y * _zoom;
            _pan.x = Screen.width / 2f - cx;
            _pan.y = (TITLE_HEIGHT + TOOLBAR_H + Screen.height) / 2f - cy;
        }

        /// <summary>聚焦某节点（该节点居中 + 放大到可读）</summary>
        private void FocusOn(string nodeId)
        {
            var node = _layout != null ? _layout.GetNode(nodeId) : null;
            if (node == null) return;
            float targetZoom = Mathf.Max(_zoom, 0.85f);
            _zoom = Mathf.Clamp(targetZoom, ZOOM_MIN, ZOOM_MAX);
            // 仅路径模式：当前超能节点按紧凑链坐标居中（避免聚焦到原布局的空白远处）
            string activeId = GetActiveProtoId();
            Vector2 pos = (_pathMode && !string.IsNullOrEmpty(activeId) && IsOnActiveChain(node, activeId))
                ? GetChainPos(node, activeId) : new Vector2(node.X, node.Y);
            float cx = (pos.x + node.W / 2f) * _zoom;
            float cy = (pos.y + node.H / 2f) * _zoom;
            _pan.x = Screen.width / 2f - cx;
            _pan.y = (TITLE_HEIGHT + TOOLBAR_H + Screen.height) / 2f - cy;
        }

        /// <summary>链上节点的紧凑坐标（惰性构建缓存）</summary>
        private Vector2 GetChainPos(ProtoTreeNode node, string activeId)
        {
            EnsureChainLayout(activeId);
            if (_chainPos.TryGetValue(node.Id, out Vector2 p)) return p;
            return new Vector2(node.X, node.Y);
        }
        #endregion

        #region OnGUI
        public void OnGUI()
        {
            Code.UI.DSUIScroll.CloseAll();   // v0.26.115：清掉上一帧异常残留的滚动裁剪
            if (!_visible) return;
            // 整窗异常隔离（指南 3.3/7.3）：绘制异常 → 自动关窗 + 撤遮罩 + 顶部提示，绝不每帧刷屏
            try
            {
                DoOnGUI();
            }
            catch (System.Exception dsEx)
            {
                Code.UI.DSUIScroll.CloseAll();   // v0.26.115：异常时兜底关掉已开滚动
                Code.Core.DSDebug.Error("[GeneCultivation] 超能树绘制异常，自动关闭: " + dsEx.Message);
                SafeCloseWithTip();
            }

        }

        /// <summary>异常安全关窗：撤遮罩 + 恢复暂停 + 顶部提示</summary>
        private void SafeCloseWithTip()
        {
            try
            {
                if (_visible) MouseOverlayBlocker.ReleaseBlock();
                if (_pauseCaptured) { Config.paused = _wasPaused; _pauseCaptured = false; }
                _visible = false;
                _selectedActor = null;
                try { WorldTip.showNow("超能树绘制异常，已自动关闭。", false, "top", 5f); } catch { }
            }
            catch { }
        }

        private void DoOnGUI()
        {
            if (_selectedActor == null || !_selectedActor.isAlive())
            {
                SafeCloseWithTip();
                return;
            }

            InitTextures();
            InitStyles();
            _fullScreenRect = new Rect(0f, 0f, Screen.width, Screen.height);

            Event e = Event.current;

            // ESC 关闭
            if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
            {
                MouseOverlayBlocker.ReleaseBlock();
                if (_pauseCaptured) { Config.paused = _wasPaused; _pauseCaptured = false; }
                _visible = false;
                _selectedActor = null;
                e.Use();
                return;
            }

            // 全屏背景
            GUI.DrawTexture(_fullScreenRect, _bgTex);

            // v0.26.45：标题条/工具栏/底部状态栏高度全部按文字实测，树区（画布）自动让位
            string titleText = GetTitleText();
            float titleTextH = Code.UI.DSUIText.Height(titleText, _titleStyle, Screen.width - 170f);
            float titleBarH = Mathf.Max(TITLE_HEIGHT, titleTextH + 18f);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, titleBarH), _titleBgTex);
            GUI.color = DSUITheme.TitleText;
            Code.UI.DSUIText.Draw(new Rect(16f, 10f, Screen.width - 170f, titleTextH), titleText, _titleStyle);
            GUI.color = Color.white;

            // 关闭按钮（贴右上，尺寸跟标题条高）
            float closeW = Mathf.Max(44f, titleBarH - 16f);
            Rect closeRect = new Rect(Screen.width - closeW - 16f, (titleBarH - closeW) / 2f, closeW, closeW);
            GUI.color = new Color(0.9f, 0.3f, 0.3f);
            if (GUI.Button(closeRect, "×", _closeBtnStyle))
            {
                MouseOverlayBlocker.ReleaseBlock();
                if (_pauseCaptured) { Config.paused = _wasPaused; _pauseCaptured = false; }
                _visible = false;
                _selectedActor = null;
                return;
            }
            GUI.color = Color.white;

            // 工具栏（返回底边 y）
            float toolbarBottom = DrawToolbar(titleBarH);

            // 底部状态栏（高度按文字实测）
            string statusText = GetBottomStatus();
            float statusTextH = Code.UI.DSUIText.Height(statusText, _infoStyle, Screen.width - 32f);
            float statusH = Mathf.Max(28f, statusTextH + 8f);
            GUI.color = DSUITheme.SecondaryText;
            Code.UI.DSUIText.Draw(new Rect(16f, Screen.height - statusH + 4f, Screen.width - 32f, statusTextH), statusText, _infoStyle);
            GUI.color = Color.white;

            // 树区（画布）：夹在工具栏与状态栏之间
            float treeTop = toolbarBottom;
            float treeH = Mathf.Max(120f, Screen.height - treeTop - statusH);
            Rect treeArea = new Rect(0f, treeTop, Screen.width, treeH);
            DrawTreeArea(e, treeArea);

            // 右下详情卡（内容可滚动）
            DrawDetailCard(treeArea);

            // 全屏遮挡
            MouseOverlayBlocker.UpdateBlockArea(ScreenRectPixels, true);
            InputBlocker.ReportWindowRect(ScreenRectPixels);

            // v0.45.52：拦截未处理的鼠标事件，防止穿透到游戏地图
            // 窗口是全屏的，鼠标在任何位置都不应该穿透到下面的游戏
            if (e.type == EventType.MouseDown || e.type == EventType.MouseUp || e.type == EventType.MouseDrag)
            {
                if (_fullScreenRect.Contains(e.mousePosition))
                {
                    e.Use();
                }
            }
        }

        /// <summary>工具栏（v0.26.45）：按钮宽按文字实测，超出屏宽自动换行，返回工具栏底边 y</summary>
        private float DrawToolbar(float pTop)
        {
            float rowY = pTop + 6f;
            float rowH = Mathf.Max(TOOLBAR_H - 12f, Code.UI.DSUIText.Height(GetText("proto_reset_btn", "重置视图"), _buttonStyle, 400f) + 10f);
            float x = 16f;
            float maxW = Screen.width - 16f;

            // 聚焦当前
            x = DrawToolbarButton(x, rowY, rowH, maxW, GetText("proto_focus_btn", "聚焦当前超能"), () =>
            {
                var proto = PrototypeRegistry.GetForActor(_selectedActor);
                if (proto != null) FocusOn(proto.Id);
                else ResetView();
            }, ref rowY);

            x = DrawToolbarButton(x, rowY, rowH, maxW, GetText("proto_reset_btn", "重置视图"), () => ResetView(), ref rowY);

            string pathLabel = _pathMode ? GetText("proto_show_all_btn", "显示全部") : GetText("proto_path_btn", "仅显路径");
            x = DrawToolbarButton(x, rowY, rowH, maxW, pathLabel, () =>
            {
                _pathMode = !_pathMode;
                var activeProto = PrototypeRegistry.GetForActor(_selectedActor);
                if (_pathMode)
                {
                    if (activeProto != null) FocusChain(activeProto.Id);
                    else ResetView();
                }
                else ResetView();
            }, ref rowY);

            // 操作提示：换行显示在按钮下方
            string hint = GetText("proto_zoom_hint", "拖动平移 · 滚轮/双指缩放 · 点击节点看详情");
            float hintH = Code.UI.DSUIText.Height(hint, _infoStyle, Screen.width - 32f);
            GUI.color = DSUITheme.SecondaryText;
            Code.UI.DSUIText.Draw(new Rect(16f, rowY + rowH + 2f, Screen.width - 32f, hintH), hint, _infoStyle);
            GUI.color = Color.white;
            return rowY + rowH + 4f + hintH + 4f;
        }

        /// <summary>单个工具栏按钮：宽=文字实测+padding，超出右边界自动换行；返回下一个 x</summary>
        private float DrawToolbarButton(float pX, float pRowY, float pRowH, float pMaxW, string pLabel, Action pOnClick, ref float pRowYRef)
        {
            GUIStyle btnStyle = _buttonStyle ?? DSGUIStylePool.Button(14, FontStyle.Bold);
            float textW = btnStyle.CalcSize(new GUIContent(pLabel)).x + 24f;
            float bw = Mathf.Clamp(textW, 110f, 260f);
            if (pX + bw > pMaxW && pX > 16f)
            {
                pRowYRef += pRowH + 6f;
                pX = 16f;
            }
            if (GUI.Button(new Rect(pX, pRowY, bw, pRowH), pLabel, btnStyle)) pOnClick?.Invoke();
            return pX + bw + 8f;
        }

        private string GetTitleText()
        {
            string baseTitle = GetText("proto_tree_title", "超能体系");
            return _selectedActor != null ? Code.Realm.TitleSuffixManager.GetBaseName(_selectedActor) + " · " + baseTitle : baseTitle;
        }

        private string GetBottomStatus()
        {
            var proto = PrototypeRegistry.GetForActor(_selectedActor);
            if (proto == null)
                return GetText("proto_no_prototype", "尚未觉醒超能。觉醒时将根据原版基因定相超能。");
            string chainInfo = "";
            if (_pathMode && _layout != null)
            {
                int onChain = 0;
                foreach (var n in _layout.Nodes)
                    if (IsOnActiveChain(n, proto.Id)) onChain++;
                chainInfo = " · " + GetText("proto_path_only", "仅路径") + " " + onChain + " " + GetText("proto_nodes", "节点");
            }
            // 来源（God 视角：天生觉醒 vs 后天进阶）
            string originInfo = PrototypeEvolution.IsEvolved(_selectedActor)
                ? " · " + GetText("proto_origin_evolved", "进阶×{0}").Replace("{0}", PrototypeEvolution.GetEvolveCount(_selectedActor).ToString())
                : " · " + GetText("proto_origin_awakened", "觉醒");
            return Code.Realm.TitleSuffixManager.GetBaseName(_selectedActor) + " · " + proto.NameZh +
                   "（" + PrototypeTags.GetName(proto.MainTag) + " / " + PrototypeTags.GetName(proto.SubTag) + "）" + originInfo + " · " +
                   GetText("proto_total", "共") + " " + (_layout != null ? _layout.Nodes.Count.ToString() : "0") + " " + GetText("proto_nodes", "节点") + chainInfo;
        }

        private static string GetText(string key, string fallbackZh)
        {
            try
            {
                if (UILocalization.CurrentLanguage == "en") return fallbackZh;
                string v = UILocalization.Get(key);
                return string.IsNullOrEmpty(v) ? fallbackZh : v;
            }
            catch { return fallbackZh; }
        }
        #endregion

        #region 树区渲染
        private void DrawTreeArea(Event e, Rect area)
        {
            if (_layout == null) return;

            // ---- 输入：滚轮缩放 / 拖动平移 / 点击选中 ----
            HandleTreeInput(e, area);

            // ---- 网格背景（随 pan 滚动）----
            DrawGrid(area);

            // ---- 连线（父 → 子；当前超能父链金色）----
            DrawEdges(area);

            // ---- v0.19.1 品质进化链线（金色传承：低品叶 → 更高品质上级，高品质节点向外辐射链接低品质）----
            DrawQualityEdges(area);

            // ---- 节点（缩放分级渲染）----
            DrawNodes(area);

            // 未觉醒引导（底部）
            if (PrototypeRegistry.GetForActor(_selectedActor) == null)
            {
                GUI.color = DSUITheme.SecondaryText;
                Code.UI.DSUIText.Draw(new Rect(16f, Screen.height - 60f, Screen.width - 32f, 24f),
                    GetText("proto_awaken_hint", "尚未觉醒超能，觉醒时将根据原版基因定相超能。"), _infoStyle);
                GUI.color = Color.white;
            }
        }

        private void HandleTreeInput(Event e, Rect area)
        {
            // ---- 每帧轮询输入（统一在 Repaint 帧执行一次，避免 Layout/事件帧重复应用）----
            if (e.type == EventType.Repaint)
            {
                HandlePolledInput(area);
            }
            if (Input.touchCount > 0) return;   // 触摸期间 IMGUI 鼠标事件不处理

            if (!area.Contains(e.mousePosition)) return;

            // 拖动平移（左键在空白处 / 中键 / 右键）
            if (e.type == EventType.MouseDown && (e.button == 2 || e.button == 1 || (e.button == 0 && HitTestNode(e.mousePosition) == null)))
            {
                _draging = true;
                _dragStart = e.mousePosition;
                _panStart = _pan;
                e.Use();
                return;
            }
            if (e.type == EventType.MouseDrag && _draging)
            {
                Vector2 delta = e.mousePosition - _dragStart;
                _pan = _panStart + delta;
                e.Use();
                return;
            }
            if (e.type == EventType.MouseUp && _draging)
            {
                _draging = false;
                e.Use();
                return;
            }

            // 左键点击节点 → 选中详情；小类节点（辐射树 v0.18.93）→ 展开/收起超能叶
            if (e.type == EventType.MouseDown && e.button == 0)
            {
                OnNodeTap(HitTestNode(e.mousePosition));
                if (e.type == EventType.MouseDown) e.Use();
            }
        }

        /// <summary>轮询输入：PC 滚轮缩放 + 手机双指捏合缩放 + 单指拖动平移。
        /// 说明：IMGUI 的 ScrollWheel 事件只在存在滚动容器时才派发，全屏自绘树不可靠，
        /// 故改用 Input.mouseScrollDelta 轮询；手机双指缩放此前完全缺失，一并补上。</summary>
        private void HandlePolledInput(Rect area)
        {
            // ---- PC 滚轮缩放（以鼠标为中心）----
            float wheel = Input.mouseScrollDelta.y;
            if (Mathf.Abs(wheel) > 0.0001f)
            {
                Vector2 mouse = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y); // → GUI 坐标
                if (area.Contains(mouse))
                {
                    ApplyZoomAt(mouse, wheel > 0f ? 1.15f : 1f / 1.15f);
                }
            }

            // ---- 手机触摸 ----
            if (Input.touchCount >= 2)
            {
                // 双指捏合缩放（以两指中点为中心）
                Touch t0 = Input.GetTouch(0), t1 = Input.GetTouch(1);
                Vector2 mid = (t0.position + t1.position) * 0.5f;
                mid.y = Screen.height - mid.y; // → GUI 坐标
                if (area.Contains(mid))
                {
                    float d = Vector2.Distance(t0.position, t1.position);
                    if (_prevPinchDist > 0f && Mathf.Abs(d - _prevPinchDist) > 1f)
                    {
                        ApplyZoomAt(mid, d / _prevPinchDist);
                    }
                    _prevPinchDist = d;
                }
                else _prevPinchDist = 0f;
            }
            else if (Input.touchCount == 1)
            {
                // 单指拖动平移；Began 时若命中节点则选中详情
                _prevPinchDist = 0f;
                Touch t0 = Input.GetTouch(0);
                Vector2 p = t0.position;
                p.y = Screen.height - p.y; // → GUI 坐标
                if (!area.Contains(p)) return;
                if (t0.phase == TouchPhase.Began)
                {
                    var hit = HitTestNode(p);
                    if (hit != null) { OnNodeTap(hit); _draging = false; }
                    else { _draging = true; _dragStart = p; _panStart = _pan; }
                }
                else if (t0.phase == TouchPhase.Moved && _draging)
                {
                    _pan = _panStart + (p - _dragStart);
                }
                else if (t0.phase == TouchPhase.Ended || t0.phase == TouchPhase.Canceled)
                {
                    _draging = false;
                }
            }
            else _prevPinchDist = 0f;
        }

        /// <summary>以 anchor 为锚点缩放（anchor 为 GUI 屏幕坐标）</summary>
        private void ApplyZoomAt(Vector2 anchor, float factor)
        {
            float before = _zoom;
            _zoom = Mathf.Clamp(_zoom * factor, ZOOM_MIN, ZOOM_MAX);
            if (Mathf.Abs(_zoom - before) > 0.0001f)
            {
                _pan = anchor + (_pan - anchor) * (_zoom / before);
            }
        }

        private ProtoTreeNode HitTestNode(Vector2 screenPos)
        {
            if (_layout == null) return null;
            string activeId = GetActiveProtoId();
            foreach (var node in _layout.Nodes)
            {
                if (!IsNodeVisibleInPathMode(node, activeId)) continue;   // v0.45.12：路径模式下只检测可见节点
                Rect r = NodeScreenRect(node, activeId);
                if (r.Contains(screenPos)) return node;
            }
            return null;
        }

        // ============================================================
        // v0.18.93 辐射树 · 展开交互（单一职责：小类展开/收起 + 可见性过滤 + Fit 包围盒）
        // ============================================================

        /// <summary>节点是否可见：根/系/小类恒可见；超能叶仅在其所属小类展开时可见（路径模式链上叶恒显）</summary>
        private bool IsNodeVisible(ProtoTreeNode node)
        {
            // v0.45.31：全部显示模式下，分类节点默认收起，点击展开超能叶
            // 路径模式下：链上节点恒显，手动展开的分类也显示
            if (_pathMode)
            {
                string activeId = GetActiveProtoId();
                return IsNodeVisibleInPathMode(node, activeId);
            }
            // 全部显示模式：根/系/小类恒可见，超能叶仅在其所属小类展开时可见
            if (node.Level <= 1) return true;
            // 超能叶：检查其父节点（小类）是否展开
            var parent = _layout.GetNode(node.ParentId);
            return parent != null && _expandedNodes.Contains(parent.Id);
        }

        /// <summary>节点点击：小类切换超能叶展开/收起（单展开，展开 Fit 局部、收起 Fit 可见层）；其余节点仅选中详情</summary>
        private void OnNodeTap(ProtoTreeNode hit)
        {
            if (hit == null) return;
            _focusNodeId = hit.Id;
            if (hit.Level == 0 || hit.Level == 1)
            {
                // v0.45.15：全部显示模式下分类节点=展开/收起；路径模式下只选中看详情
                if (!_pathMode)
                {
                    if (_expandedNodes.Contains(hit.Id))
                        _expandedNodes.Remove(hit.Id);
                    else
                        _expandedNodes.Add(hit.Id);
                }
            }
            else if (hit.Level == 2)
            {
                // v0.45.32：点击超能叶，给选中单位切换当前超能
                if (_selectedActor != null)
                {
                    try
                    {
                        Code.Realm.Prototype.PrototypeRegistry.SetForActor(_selectedActor, hit.Id);
                        DSDebug.Verbose($"异能树：给单位切换当前超能 = {hit.Id}");
                    }
                    catch (System.Exception e)
                    {
                        DSDebug.Warning($"异能树切换超能失败: {e.Message}");
                    }
                }
            }
        }

        /// <summary>可见层包围盒（根+系+小类+已展开小类的超能叶）</summary>
        private Rect ComputeVisibleBounds()
        {
            if (_layout == null || _layout.Nodes.Count == 0) return _layout != null ? _layout.Bounds : new Rect(0, 0, 1, 1);
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var n in _layout.Nodes)
            {
                if (!IsNodeVisible(n)) continue;
                x0 = Mathf.Min(x0, n.X); y0 = Mathf.Min(y0, n.Y);
                x1 = Mathf.Max(x1, n.X + n.W); y1 = Mathf.Max(y1, n.Y + n.H);
            }
            return Rect.MinMaxRect(x0 - 40f, y0 - 40f, x1 + 40f, y1 + 40f);
        }

        /// <summary>指定小类局部包围盒（小类节点 + 其全部超能叶）</summary>
        private Rect ComputeSubLocalBounds(string subId)
        {
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var n in _layout.Nodes)
            {
                if (n.Id != subId && !(n.Level == 2 && n.ParentId == subId)) continue;
                x0 = Mathf.Min(x0, n.X); y0 = Mathf.Min(y0, n.Y);
                x1 = Mathf.Max(x1, n.X + n.W); y1 = Mathf.Max(y1, n.Y + n.H);
            }
            return x0 > 1e9f ? ComputeVisibleBounds() : Rect.MinMaxRect(x0 - 60f, y0 - 60f, x1 + 60f, y1 + 60f);
        }

        /// <summary>当前选中单位已觉醒的超能 Id（无则 null）</summary>
        private string GetActiveProtoId()
        {
            var proto = PrototypeRegistry.GetForActor(_selectedActor);
            return proto != null ? proto.Id : null;
        }

        /// <summary>世界坐标 → 屏幕矩形</summary>
        private Rect ScreenRect(ProtoTreeNode node)
        {
            return new Rect(node.X * _zoom + _pan.x, node.Y * _zoom + _pan.y,
                node.W * _zoom, node.H * _zoom);
        }

        private void DrawGrid(Rect area)
        {
            float pitch = 40f * Mathf.Max(0.6f, _zoom);
            if (pitch < 6f) return;
            GUI.color = new Color(0.10f, 0.14f, 0.20f, 0.35f);
            for (float x = _pan.x % pitch; x < area.width; x += pitch)
                GUI.DrawTexture(new Rect(x, area.y, 1f, area.height), Texture2D.whiteTexture);
            for (float y = _pan.y % pitch; y < area.y + area.height; y += pitch)
                GUI.DrawTexture(new Rect(0f, y, area.width, 1f), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        private void DrawEdges(Rect area)
        {
            var proto = PrototypeRegistry.GetForActor(_selectedActor);
            string activeId = proto != null ? proto.Id : null;

            foreach (var node in _layout.Nodes)
            {
                if (!IsNodeVisible(node)) continue;   // v0.18.93：折叠的超能叶不画连线
                if (string.IsNullOrEmpty(node.ParentId)) continue;   // 根节点无父，不画入线
                if (!IsNodeVisibleInPathMode(node, activeId)) continue;   // v0.45.12：路径模式：链上节点+手动展开的分类
                var parent = _layout.GetNode(node.ParentId);
                if (parent == null) continue;
                Rect pr = NodeScreenRect(parent, activeId);
                Rect nr = NodeScreenRect(node, activeId);
                // v0.18.94 圆形节点：端点裁剪到圆边缘，沿中心连线方向
                // （全树模式=径向连线，路径模式=垂直连线，均自然贴合圆形节点）
                Vector2 fromC = pr.center, toC = nr.center;
                Vector2 dir = toC - fromC;
                float len = dir.magnitude;
                if (len < 0.001f) continue;
                dir /= len;
                Vector2 from = fromC + dir * (pr.width * 0.5f);
                Vector2 to = toC - dir * (nr.width * 0.5f);
                // 当前超能所在路径高亮发光（双层：晕+实线）
                bool activeEdge = IsOnActiveChain(node, activeId);
                Color c = activeEdge ? DSUITheme.AccentGold : DSUITheme.BorderDark;
                float t = activeEdge ? 3f : LINE_THICK;
                if (activeEdge)
                {
                    DrawLine(from, to, new Color(c.r, c.g, c.b, 0.26f), t + 4f);   // 外层发光晕
                    DrawLine(from, to, c, t);                                       // 内层实线
                }
                else
                {
                    DrawLine(from, to, c, t);
                }
            }
        }

        /// <summary>v0.19.1 品质进化链线：同家族超能按品质递进串联（低品叶 → 高品上级）。
        /// 大众认知"进阶/传承"意象=金色；高品端亮、低品端暗，体现品质梯度。
        /// 仅当链两端超能叶都可见（小类展开）时画，折叠时自动隐藏。</summary>
        private void DrawQualityEdges(Rect area)
        {
            if (_layout.QualityEdges.Count == 0) return;
            foreach (var edge in _layout.QualityEdges)
            {
                if (edge == null || string.IsNullOrEmpty(edge.LowId) || string.IsNullOrEmpty(edge.HighId)) continue;
                var low = _layout.GetNode(edge.LowId);
                var high = _layout.GetNode(edge.HighId);
                if (low == null || high == null) continue;
                if (!IsNodeVisible(low) || !IsNodeVisible(high)) continue;   // 折叠的超能叶不画
                if (_pathMode) continue;   // 仅路径模式：只保留层级链路，避免进化链干扰定位

                Rect lr = NodeScreenRect(low, null);
                Rect hr = NodeScreenRect(high, null);
                Vector2 fromC = lr.center, toC = hr.center;
                Vector2 dir = toC - fromC;
                float len = dir.magnitude;
                if (len < 0.001f) continue;
                dir /= len;
                Vector2 from = fromC + dir * (lr.width * 0.5f);
                Vector2 to = toC - dir * (hr.width * 0.5f);

                // 低品端暗金 → 高品端亮金（品质梯度）；双色分段绘制
                Color dim = new Color(0.85f, 0.70f, 0.30f, 0.22f);
                Color bright = new Color(1.00f, 0.85f, 0.40f, 0.55f);
                // 靠近低品端 60%：暗金；靠近高品端 40%：亮金（渐变感，单段近似）
                Vector2 split = from + (to - from) * 0.6f;
                DrawLine(from, split, dim, 2f);
                DrawLine(split, to, bright, 2.5f);
            }
        }

        private bool IsOnActiveChain(ProtoTreeNode node, string activeId)
        {
            if (string.IsNullOrEmpty(activeId)) return false;
            // 从当前超能沿父链向上爬：node 是 activeId 的祖先或自己 → 在链路上
            var cur = _layout.GetNode(activeId);
            while (cur != null)
            {
                if (cur.Id == node.Id) return true;
                cur = _layout.GetNode(cur.ParentId);
            }
            return false;
        }

        // v0.45.12：路径模式下节点可见性判断——在链上，或祖先节点被手动展开
        private bool IsNodeVisibleInPathMode(ProtoTreeNode node, string activeId)
        {
            // v0.45.31：全部显示模式下，分类节点默认收起，点击展开超能叶
            if (!_pathMode)
            {
                // 根/系/小类恒可见
                if (node.Level <= 1) return true;
                // 超能叶：检查其父节点（小类）是否展开
                var parent = _layout.GetNode(node.ParentId);
                return parent != null && _expandedNodes.Contains(parent.Id);
            }
            if (string.IsNullOrEmpty(activeId)) return true;
            if (IsOnActiveChain(node, activeId)) return true;
            // 沿父链向上爬：如果任何祖先节点被展开，这个子节点也显示
            var cur = _layout.GetNode(node.ParentId);
            while (cur != null)
            {
                if (_expandedNodes.Contains(cur.Id)) return true;
                cur = _layout.GetNode(cur.ParentId);
            }
            return false;
        }

        /// <summary>仅路径模式：链上节点紧凑重排（根在下→叶在上，同 x 居中堆叠），连线自然变短</summary>
        private void EnsureChainLayout(string activeId)
        {
            if (_chainCacheKey == activeId && _chainPos.Count > 0) return;
            _chainCacheKey = activeId;
            _chainPos.Clear();
            _chainMaxW = 0f; _chainMaxH = 0f;
            if (_layout == null || string.IsNullOrEmpty(activeId)) return;

            // 收集链上节点，按 Level 升序（根 Level0 在底部 → 超能叶 Level2 在顶部）
            var nodes = new List<ProtoTreeNode>();
            foreach (var n in _layout.Nodes)
                if (IsOnActiveChain(n, activeId)) nodes.Add(n);
            nodes.Sort((a, b) => a.Level.CompareTo(b.Level));

            float maxW = 0f;
            foreach (var n in nodes) maxW = Mathf.Max(maxW, n.W);
            const float SPACING = 26f;   // 世界单位纵向间隙（缩放后仍紧凑）
            float curY = 0f;
            foreach (var n in nodes)
            {
                float x = (maxW - n.W) * 0.5f;
                _chainPos[n.Id] = new Vector2(x, curY);
                curY += n.H + SPACING;
            }
            _chainMaxW = maxW;
            _chainMaxH = curY - SPACING;   // 去掉末尾间隙 = 链总高
        }

        /// <summary>节点屏幕矩形：仅路径模式链上节点用紧凑坐标，其余用原布局坐标</summary>
        private Rect NodeScreenRect(ProtoTreeNode node, string activeId)
        {
            if (_pathMode && !string.IsNullOrEmpty(activeId) && IsOnActiveChain(node, activeId))
            {
                EnsureChainLayout(activeId);
                if (_chainPos.TryGetValue(node.Id, out Vector2 p))
                    return new Rect(p.x * _zoom + _pan.x, p.y * _zoom + _pan.y, node.W * _zoom, node.H * _zoom);
            }
            return ScreenRect(node);
        }

        /// <summary>聚焦当前超能链路（含根，Fit 到链路包围盒）</summary>
        private void FocusChain(string activeId)
        {
            if (_layout == null || string.IsNullOrEmpty(activeId)) return;
            Rect b = GetChainBounds(activeId);
            FitToRect(b);
        }

        /// <summary>当前超能链路的节点包围盒（超能叶→小类→系→根，含边距）；仅路径模式=紧凑链包围盒</summary>
        private Rect GetChainBounds(string activeId)
        {
            if (_pathMode && !string.IsNullOrEmpty(activeId))
            {
                EnsureChainLayout(activeId);
                if (_chainPos.Count > 0)
                    return new Rect(-60f, -60f, _chainMaxW + 120f, _chainMaxH + 120f);
            }
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var n in _layout.Nodes)
            {
                if (!IsOnActiveChain(n, activeId)) continue;
                x0 = Mathf.Min(x0, n.X); y0 = Mathf.Min(y0, n.Y);
                x1 = Mathf.Max(x1, n.X + n.W); y1 = Mathf.Max(y1, n.Y + n.H);
            }
            if (x0 > 1e9f) return _layout.Bounds;
            return Rect.MinMaxRect(x0 - 60f, y0 - 60f, x1 + 60f, y1 + 60f);
        }

        private void DrawNodes(Rect area)
        {
            var proto = PrototypeRegistry.GetForActor(_selectedActor);
            string activeId = proto != null ? proto.Id : null;

            foreach (var node in _layout.Nodes)
            {
                if (!IsNodeVisible(node)) continue;   // v0.18.93：折叠的超能叶不画
                if (!IsNodeVisibleInPathMode(node, activeId)) continue;   // v0.45.12：路径模式：链上节点+手动展开的分类
                Rect r = NodeScreenRect(node, activeId);
                if (r.xMax < -20f || r.yMax < -20f || r.x > area.width + 20f || r.y > area.height + 20f) continue; // 视口裁剪

                bool isActive = node.Id == activeId;
                bool onActiveChain = !isActive && node.Level != -1 && IsOnActiveChain(node, activeId);
                // v0.19.1 超能叶外圈按品质色（F灰→SSS金橙，品质分层直观可见）；根/系/小类保持大类色
                Color mainColor = isActive ? DSUITheme.AccentGold
                    : (node.Level == 2 && node.Def != null
                        ? ProtoTreeLayoutBuilder.GetQualityColor(PrototypeEvolution.GetTier(node.Def))
                        : node.Color);

                // ---- v0.18.94 圆形节点：外圈彩环 → 内圆深底 → 居中文字 → (叶)底部标签色点 ----
                float d = r.width;   // 圆形节点 W=H=直径
                // 路径发光：当前超能链路的中间节点外扩金晕
                if (onActiveChain)
                {
                    GUI.color = new Color(0.95f, 0.85f, 0.55f, 0.28f);
                    GUI.DrawTexture(new Rect(r.x - d * 0.09f, r.y - d * 0.09f, d * 1.18f, d * 1.18f), _nodeCircleTex);
                }
                // 外圈（大类色/金色）
                GUI.color = mainColor;
                GUI.DrawTexture(r, _nodeCircleTex);
                // 内圆深底（形成彩环）
                float inner = d * 0.84f;
                GUI.color = isActive ? new Color(0.36f, 0.32f, 0.18f, 0.98f) : new Color(0.15f, 0.16f, 0.21f, 0.95f);
                GUI.DrawTexture(new Rect(r.x + (d - inner) * 0.5f, r.y + (d - inner) * 0.5f, inner, inner), _nodeCircleTex);
                GUI.color = Color.white;

                // 缩放分级：根/系/小类 >=0.10 显名；超能叶 >=0.35 显名；叶标签色点 >=0.45
                bool showName = node.Level == 2 ? _zoom >= 0.35f : _zoom >= 0.10f;
                if (showName)
                {
                    GUIStyle nameStyle = node.Level == 2 ? _leafStyle : (node.Level == 1 ? _subStyle : (node.Level == 0 ? _nodeStyle : _rootStyle));
                    nameStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt((node.Level == 2 ? 11 : node.Level == 1 ? 12 : node.Level == 0 ? 14 : 18) * _zoom), 8, 22);
                    GUI.color = isActive ? DSUITheme.AccentGold : DSUITheme.BodyText;
                    GUI.Label(r, node.Name, nameStyle);   // 居中（样式 MiddleCenter）
                    GUI.color = Color.white;

                    // 超能叶：圆外正下方两个标签色点（主/副，不占圆内空间）
                    if (node.Level == 2 && node.Def != null && _zoom >= 0.45f)
                    {
                        float dot = Mathf.Max(6f, d * 0.24f);
                        float gap = dot + 4f;
                        float by = r.yMax + 2f;
                        float startX = r.center.x - gap;
                        GUI.color = GetTagColor(node.Def.MainTag);
                        GUI.DrawTexture(new Rect(startX, by, dot, dot), _circleTex);
                        GUI.color = GetTagColor(node.Def.SubTag);
                        GUI.DrawTexture(new Rect(startX + gap, by, dot, dot), _circleTex);
                        GUI.color = Color.white;
                    }
                }

                // 当前超能：右上角金色小圆角标；非激活高品阶超能：右上角金色小星圆点
                if (isActive)
                {
                    float dot = Mathf.Max(5f, 7f * _zoom);
                    GUI.color = new Color(1f, 0.85f, 0.35f, 1f);
                    GUI.DrawTexture(new Rect(r.xMax - dot - 1f, r.y - dot * 0.6f + 1f, dot, dot), _circleTex);
                    GUI.color = Color.white;
                }
                else if (node.Level == 2 && node.Def != null && PrototypeEvolution.GetTier(node.Def) >= 5 && _zoom >= 0.28f)
                {
                    float dot = Mathf.Max(5f, 7f * _zoom);
                    GUI.color = new Color(1f, 0.85f, 0.35f, 0.75f);
                    GUI.DrawTexture(new Rect(r.xMax - dot - 1f, r.y - dot * 0.6f + 1f, dot, dot), _circleTex);
                    GUI.color = Color.white;
                }
            }
        }
        #endregion

        #region 详情卡
        /// <summary>右下详情卡（v0.26.45）：内容可滚动、按文字实测高度顺序排版；卡体在树区内贴右下</summary>
        private void DrawDetailCard(Rect pTreeArea)
        {
            float cardW = Mathf.Min(430f, Screen.width * 0.34f);
            float cardH = Mathf.Min(360f, Mathf.Max(200f, pTreeArea.height - 32f));
            Rect card = new Rect(Screen.width - cardW - 16f, pTreeArea.yMax - cardH - 16f, cardW, cardH);
            GUI.DrawTexture(card, _cardBgTex);
            DrawBorder(card, DSUITheme.BorderLight);

            // 卡内滚动区：内容按字体倍率给足高度，滚动条负责其余
            Rect inner = new Rect(card.x + 8f, card.y + 8f, card.width - 16f, card.height - 16f);
            float contentH = Mathf.Max(inner.height, 260f * Mathf.Max(1f, Code.Core.GeneCultivationConfig.UiFontScale));
            // v0.26.95：触控滚动（GUI 版 BeginScrollView，inner 即屏幕坐标视口）
            _detailScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.BeginGui(inner, _detailScroll, new Rect(0f, 0f, inner.width - 16f, contentH)), inner);

            // 展示对象：点击选中的节点（无选中 → 当前超能）
            ProtoTreeNode shown = null;
            if (!string.IsNullOrEmpty(_focusNodeId)) shown = _layout != null ? _layout.GetNode(_focusNodeId) : null;
            if (shown == null || shown.Def == null)
            {
                var proto = PrototypeRegistry.GetForActor(_selectedActor);
                shown = proto != null && _layout != null ? _layout.GetNode(proto.Id) : null;
            }

            if (shown == null)
            {
                GUI.color = DSUITheme.SecondaryText;
                string noProto = GetText("proto_no_prototype", "尚未觉醒超能。觉醒时将根据原版基因定相超能。");
                Code.UI.DSUIText.Draw(new Rect(6f, 6f, inner.width - 20f,
                    Code.UI.DSUIText.Height(noProto, _descStyle, inner.width - 20f)), noProto, _descStyle);
                GUI.color = Color.white;
                Code.UI.DSUIScroll.End();
                return;
            }

            float x = 6f;
            float y = 6f;
            float w = inner.width - 20f;

            if (shown.Def != null)
            {
                // ---- 超能详情 ----
                var def = shown.Def;
                GUI.color = DSUITheme.AccentGold;
                Code.UI.DSUIText.Draw(new Rect(x, y, w - 210f, 26f), def.NameZh, _detailNameStyle);
                GUI.color = Color.white;
                // 品质徽章（超能等级 1凡~9神话；v0.25.100：9 档分色+深底白字，修复高品亮金底糊字）
                int tier = PrototypeEvolution.GetTier(def);
                Color tierColor = GetTierBadgeColor(tier);
                GUI.color = tierColor;
                GUI.DrawTexture(new Rect(x + w - 210f, y, 56f, 22f), _badgeRoundedTex != null ? _badgeRoundedTex : Texture2D.whiteTexture);
                GUI.color = Color.white;
                Code.UI.DSUIText.Draw(new Rect(x + w - 210f, y, 56f, 22f), TierNameText(tier), _badgeStyle);
                GUI.color = Color.white;
                DrawTagBadge(new Rect(x + w - 150f, y, 66f, 22f), def.MainTag, 1f);
                DrawTagBadge(new Rect(x + w - 78f, y, 66f, 22f), def.SubTag, 1f);

                y += 30f;
                GUI.color = DSUITheme.BodyText;
                y += Code.UI.DSUIText.Draw(new Rect(x, y, w, 48f), def.DescZh, _descStyle) + 8f;
                GUI.color = Color.white;

                GUI.color = DSUITheme.SecondaryText;
                y += Code.UI.DSUIText.Draw(new Rect(x, y, w, 22f),
                    GetText("proto_category_line", "分类：") + def.Category + " → " + def.SubCategory, _infoStyle) + 6f;
                GUI.color = Color.white;

                // 来源 · 进化链（God 视角：天生觉醒 vs 后天进阶；进化目标=该超能家族内上级）
                y += 24f;
                var ownProto = PrototypeRegistry.GetForActor(_selectedActor);
                bool isOwn = ownProto != null && ownProto.Id == def.Id;
                if (isOwn)
                {
                    bool evolved = PrototypeEvolution.IsEvolved(_selectedActor);
                    string originText = evolved
                        ? GetText("proto_origin_evolved", "进阶×{0}").Replace("{0}", PrototypeEvolution.GetEvolveCount(_selectedActor).ToString())
                        : GetText("proto_origin_awakened", "觉醒");
                    GUI.color = evolved ? new Color(0.72f, 0.60f, 1f, 1f) : new Color(0.55f, 0.80f, 1f, 1f);
                    Code.UI.DSUIText.Draw(new Rect(x, y, 100f, 22f), GetText("proto_origin_label", "来源: ") + originText, _infoStyle);
                    GUI.color = Color.white;
                }
                var evolveTarget = PrototypeEvolution.GetEvolveTarget(def);
                string evoText;
                if (evolveTarget != null)
                    evoText = GetText("proto_evolve_hint", "可进化→{0}（{1}）")
                        .Replace("{0}", evolveTarget.NameZh).Replace("{1}", TierNameText(PrototypeEvolution.GetTier(evolveTarget)));
                else
                    evoText = GetText("proto_evolve_peak", "已达{0}顶点").Replace("{0}", TierNameText(tier));
                GUI.color = new Color(0.95f, 0.70f, 0.45f, 1f);
                Code.UI.DSUIText.Draw(new Rect(x + (isOwn ? 102f : 0f), y, w - (isOwn ? 102f : 0f), 22f), evoText, _infoStyle);
                GUI.color = Color.white;

                // 亲和数值（桥联动证据：原版基因 → 标签亲和）
                y += 26f;
                float mainAff = GeneAffinityBridge.GetTagAffinity(_selectedActor, def.MainTag);
                float subAff = GeneAffinityBridge.GetTagAffinity(_selectedActor, def.SubTag);
                GUI.color = DSUITheme.SecondaryText;
                Code.UI.DSUIText.Draw(new Rect(x, y, w, 22f),
                    GetText("proto_affinity_line",
                        "标签亲和  {0} {1:F1} / {2} {3:F1}")
                    .Replace("{0}", PrototypeTags.GetName(def.MainTag)).Replace("{1:F1}", mainAff.ToString("F1"))
                    .Replace("{2}", PrototypeTags.GetName(def.SubTag)).Replace("{3:F1}", subAff.ToString("F1")),
                    _infoStyle);
                GUI.color = Color.white;

                // 原版基因支撑来源（三系统桥接显性层：原版基因 → 标签 → 本超能）
                y += 36f;
                var feedingKeywords = new System.Collections.Generic.List<string>();
                var mainGenes = GeneVanillaMapping.GetGenesForTag(def.MainTag);
                var subGenes = GeneVanillaMapping.GetGenesForTag(def.SubTag);
                if (mainGenes != null) foreach (var g in mainGenes) if (!feedingKeywords.Contains(g)) feedingKeywords.Add(g);
                if (subGenes != null) foreach (var g in subGenes) if (!feedingKeywords.Contains(g)) feedingKeywords.Add(g);
                if (feedingKeywords.Count > 0)
                {
                    string sourceText = GetText("proto_sources_line", "原版基因支撑: ") + string.Join(" / ", feedingKeywords.ToArray());
                    GUI.color = new Color(0.6f, 0.9f, 0.75f);
                    Code.UI.DSUIText.Draw(new Rect(x, y, w, 18f), sourceText, _tagStyle);
                    GUI.color = Color.white;
                }

                // v0.45.13：切换确认按钮（点节点只选中，点按钮才真正切换，避免误触）
                if (!isOwn && _selectedActor != null && _selectedActor.isAlive())
                {
                    y += 28f;
                    Rect btnRect = new Rect(x, y, w, 28f);
                    GUI.color = DSUITheme.AccentGold;
                    if (GUI.Button(btnRect, GetText("proto_switch_btn", "切换到此超能"), _buttonStyle))
                    {
                        PrototypeRegistry.SetForActor(_selectedActor, def.Id);
                    }
                    GUI.color = Color.white;
                }
            }
            else
            {
                // ---- 大类/小类/根 概览 ----
                GUI.color = DSUITheme.AccentCyan;
                Code.UI.DSUIText.Draw(new Rect(x, y, w, 26f), shown.Name, _detailNameStyle);
                GUI.color = Color.white;
                y += 32f;
                int count = CountDescendants(shown);
                GUI.color = DSUITheme.BodyText;
                Code.UI.DSUIText.Draw(new Rect(x, y, w, 48f),
                    shown.Level == 0
                        ? GetText("proto_cat_desc", "大类：") + shown.Name + "，含 " + count + " 个超能。觉醒时可能定相于此系超能。"
                        : shown.Level == 1
                            ? GetText("proto_sub_desc", "小类：") + shown.Name + "，含 " + count + " 个超能。"
                            : GetText("proto_root_desc", "超能体系：13 大类 × 小类 × 数百超能。每个超能由 30 种效果标签组合驱动。"),
                    _descStyle);
                GUI.color = Color.white;
            }
            Code.UI.DSUIScroll.End();
        }

        private int CountDescendants(ProtoTreeNode node)
        {
            if (_layout == null) return 0;
            int count = 0;
            foreach (var n in _layout.Nodes)
            {
                if (n.Level != 2) continue;   // 超能叶子（Level==2）
                var cur = n;
                while (cur != null && cur.Level > node.Level)
                {
                    if (cur.ParentId == node.Id) { count++; break; }
                    cur = _layout.GetNode(cur.ParentId);
                }
            }
            return count;
        }
        #endregion

        #region 绘制工具
        /// <summary>画矩形描边（1px）</summary>
        private static void DrawBorder(Rect rect, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, 1f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.x, rect.yMax - 1f, rect.width, 1f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.x, rect.y, 1f, rect.height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.xMax - 1f, rect.y, 1f, rect.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        /// <summary>画任意角度线段（旋转 GUI.matrix，画完恢复）</summary>
        private static void DrawLine(Vector2 a, Vector2 b, Color color, float thickness)
        {
            Vector2 delta = b - a;
            float len = delta.magnitude;
            if (len < 0.01f) return;
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
            GUI.color = color;
            Matrix4x4 prev = GUI.matrix;
            GUIUtility.RotateAroundPivot(angle, a);
            GUI.DrawTexture(new Rect(a.x, a.y - thickness / 2f, len, thickness), Texture2D.whiteTexture);
            GUI.matrix = prev;
            GUI.color = Color.white;
        }

        /// <summary>品质徽章底色：9 档分色 + 深色化（白字高对比；v0.25.100 取代高品统一亮金）</summary>
        private static Color GetTierBadgeColor(int tier)
        {
            switch (tier)
            {
                case 9: return new Color(0.78f, 0.38f, 0.58f, 1f);   // SSS 神话 玫红紫
                case 8: return new Color(0.80f, 0.46f, 0.34f, 1f);   // SS  红金
                case 7: return new Color(0.78f, 0.62f, 0.26f, 1f);   // S   深金
                case 6: return new Color(0.62f, 0.48f, 0.24f, 1f);   // A   暗金
                case 5: return new Color(0.34f, 0.58f, 0.60f, 1f);   // B   青金
                case 4: return new Color(0.50f, 0.42f, 0.70f, 1f);   // C   紫
                case 3: return new Color(0.36f, 0.56f, 0.46f, 1f);   // D   绿
                case 2: return new Color(0.38f, 0.50f, 0.74f, 1f);   // E   蓝
                default: return new Color(0.42f, 0.42f, 0.46f, 1f);  // F   灰
            }
        }

        private void DrawTagBadge(Rect rect, PrototypeTag tag, float zoom)
        {
            if (rect.width < 8f || rect.height < 6f) return;
            GUI.color = GetTagColor(tag) * new Color(0.45f, 0.45f, 0.45f, 1f);
            GUI.DrawTexture(rect, _badgeRoundedTex != null ? _badgeRoundedTex : Texture2D.whiteTexture);
            GUI.color = Color.white;
            int fs = Mathf.Clamp(Mathf.RoundToInt(10 * Mathf.Max(0.8f, zoom)), 8, 12);
            GUIStyle st = _badgeStyles != null ? _badgeStyles[fs - 8] : _badgeStyle;
            GUI.Label(rect, PrototypeTags.GetName(tag), st);
            GUI.color = Color.white;
        }

        /// <summary>圆角矩形纹理（白色，GUI.color 染色；1px 抗锯齿圆角）</summary>
        private static Texture2D MakeRoundedRectTexture(int w, int h, float radiusFrac, Color color)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float radius = Mathf.Max(1f, Mathf.Min(w, h) * radiusFrac);
            Color[] px = new Color[w * h];
            float innerW = w / 2f - radius, innerH = h / 2f - radius;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float cx = x + 0.5f - w / 2f;
                    float cy = y + 0.5f - h / 2f;
                    float dx = Mathf.Max(Mathf.Abs(cx) - innerW, 0f);
                    float dy = Mathf.Max(Mathf.Abs(cy) - innerH, 0f);
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(radius - dist + 0.5f);
                    px[y * w + x] = new Color(color.r, color.g, color.b, color.a * alpha);
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        /// <summary>实心圆形纹理（白色，GUI.color 染色；1px 抗锯齿边缘）</summary>
        private static Texture2D MakeCircleTexture(int size, Color color)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float r = size / 2f;
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Mathf.Sqrt((x + 0.5f - r) * (x + 0.5f - r) + (y + 0.5f - r) * (y + 0.5f - r));
                    float alpha = Mathf.Clamp01(r - d + 0.5f);
                    px[y * size + x] = new Color(color.r, color.g, color.b, color.a * alpha);
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        /// <summary>30 标签配色（按组：灼烧/减速/眩晕/毒蚀/吸血/暴击/治疗/溅射/狂暴/护盾/闪避/反击/回复）</summary>
        private static Color GetTagColor(PrototypeTag tag)
        {
            switch (tag)
            {
                // 灼烧组
                case PrototypeTag.Burn: return new Color(0.85f, 0.45f, 0.35f, 1f);
                case PrototypeTag.Plasma: return new Color(0.95f, 0.55f, 0.30f, 1f);
                case PrototypeTag.Frost: return new Color(0.55f, 0.75f, 0.90f, 1f);
                // 减速组
                case PrototypeTag.Slow: return new Color(0.45f, 0.70f, 0.85f, 1f);
                case PrototypeTag.Frostbite: return new Color(0.55f, 0.85f, 0.90f, 1f);
                case PrototypeTag.TimeSlow: return new Color(0.60f, 0.70f, 0.95f, 1f);
                // 眩晕组
                case PrototypeTag.Stun: return new Color(0.88f, 0.75f, 0.40f, 1f);
                case PrototypeTag.Knockback: return new Color(0.80f, 0.60f, 0.35f, 1f);
                case PrototypeTag.Gravity: return new Color(0.70f, 0.55f, 0.85f, 1f);
                case PrototypeTag.Fear: return new Color(0.80f, 0.50f, 0.65f, 1f);
                // 毒蚀组
                case PrototypeTag.Poison: return new Color(0.45f, 0.75f, 0.45f, 1f);
                case PrototypeTag.Curse: return new Color(0.55f, 0.45f, 0.65f, 1f);
                // 吸血组
                case PrototypeTag.Lifesteal: return new Color(0.75f, 0.45f, 0.70f, 1f);
                case PrototypeTag.Drain: return new Color(0.65f, 0.50f, 0.75f, 1f);
                case PrototypeTag.Blood: return new Color(0.85f, 0.35f, 0.45f, 1f);
                // 暴击组
                case PrototypeTag.Crit: return new Color(0.90f, 0.80f, 0.50f, 1f);
                case PrototypeTag.Telekinesis: return new Color(0.65f, 0.60f, 0.90f, 1f);
                // 治疗组
                case PrototypeTag.Heal: return new Color(0.55f, 0.80f, 0.55f, 1f);
                case PrototypeTag.Soul: return new Color(0.50f, 0.70f, 0.90f, 1f);
                // 溅射/狂暴
                case PrototypeTag.Chain: return new Color(0.65f, 0.55f, 0.85f, 1f);
                case PrototypeTag.Berserk: return new Color(0.90f, 0.45f, 0.35f, 1f);
                // 护盾
                case PrototypeTag.Shield: return new Color(0.45f, 0.60f, 0.85f, 1f);
                // 闪避组
                case PrototypeTag.Dodge: return new Color(0.40f, 0.75f, 0.75f, 1f);
                case PrototypeTag.Illusion: return new Color(0.60f, 0.70f, 0.85f, 1f);
                case PrototypeTag.Invisibility: return new Color(0.55f, 0.65f, 0.80f, 1f);
                // 防守反击组
                case PrototypeTag.Magnetism: return new Color(0.55f, 0.70f, 0.90f, 1f);
                case PrototypeTag.Vibration: return new Color(0.75f, 0.65f, 0.55f, 1f);
                case PrototypeTag.Sound: return new Color(0.70f, 0.70f, 0.55f, 1f);
                // 防守回复组
                case PrototypeTag.Blessing: return new Color(0.85f, 0.75f, 0.55f, 1f);
                case PrototypeTag.Regeneration: return new Color(0.60f, 0.85f, 0.60f, 1f);
                default: return new Color(0.6f, 0.6f, 0.6f, 1f);
            }
        }

        private static string GetChromosomeName(int index)
        {
            switch (index)
            {
                case 0: return "力量";
                case 1: return "敏捷";
                case 2: return "体质";
                case 3: return "智力";
                case 4: return "感知";
                case 5: return "意志";
                case 6: return "超能";
                case 7: return "潜能";
                default: return index.ToString();
            }
        }

        /// <summary>超能品质名（汉化优先，兜底业务层默认名；与 PrototypeEvolution.TierName 一致，1F级~9SSS级）</summary>
        private static string TierNameText(int tier)
        {
            switch (tier)
            {
                case 1: return GetText("proto_tier_1", "F级");
                case 2: return GetText("proto_tier_2", "E级");
                case 3: return GetText("proto_tier_3", "D级");
                case 4: return GetText("proto_tier_4", "C级");
                case 5: return GetText("proto_tier_5", "B级");
                case 6: return GetText("proto_tier_6", "A级");
                case 7: return GetText("proto_tier_7", "S级");
                case 8: return GetText("proto_tier_8", "SS级");
                case 9: return GetText("proto_tier_9", "SSS级");
                default: return "";
            }
        }
        #endregion
    }
}
