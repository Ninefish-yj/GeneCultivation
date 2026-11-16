// ============================================================
// 全屏超能树窗口 · 树图渲染引擎（v0.18.0 重写）
// 大众认知超能 = 超能体系 → 12 大类 → 小类 → 超能（196+ 超能叶子）
// 树图渲染引擎能力：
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
    public partial class PrototypeWindow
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
        // v0.47.1：双击展开检测——单击只选中，双击才展开/收起（避免误触）
        private string _lastClickNodeId;
        private float _lastClickTime;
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
            if (_bgTex == null) _bgTex = UiTextures.Solid(2, 2, new Color(0.06f, 0.07f, 0.10f, 0.95f));
            if (_titleBgTex == null) _titleBgTex = UiTextures.Solid(2, 2, new Color(0.12f, 0.13f, 0.17f, 0.98f));
            if (_cardBgTex == null) _cardBgTex = UiTextures.Solid(2, 2, new Color(0.10f, 0.11f, 0.14f, 0.96f));
            if (_nodeRoundedTex == null) _nodeRoundedTex = UiTextures.RoundedRect(96, 40, 0.24f, Color.white);
            if (_badgeRoundedTex == null) _badgeRoundedTex = UiTextures.RoundedRect(48, 24, 0.30f, Color.white);
            if (_circleTex == null) _circleTex = UiTextures.Circle(64, Color.white);
            // v0.18.94：圆形节点底（128px 白圆，放大到 100px 直径不糊；GUI.color 染色）
            if (_nodeCircleTex == null) _nodeCircleTex = UiTextures.Circle(128, Color.white);
            // 兼容保留（绘制处以圆角纹理为主）
            if (_nodeBgTex == null) _nodeBgTex = UiTextures.Solid(2, 2, new Color(0.15f, 0.16f, 0.21f, 0.95f));
            if (_nodeActiveBgTex == null) _nodeActiveBgTex = UiTextures.Solid(2, 2, new Color(0.36f, 0.32f, 0.18f, 0.98f));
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

    }
}
