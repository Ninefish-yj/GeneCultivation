// ============================================================

using System;
using System.Collections.Generic;
using Code.UI;
using UnityEngine;
using Code.Data;
using Code.Core;
using Code.Dimension;

namespace Code.UI
{
    /// <summary>
    /// 宏观维度空间全屏UI
    /// 背景是像素宇宙空间，单位在空间中显示为像素小人
    /// </summary>
    public class DimensionRealmWindow
    {
        #region 静态实例
        private static DimensionRealmWindow _instance;
        public static DimensionRealmWindow Instance => _instance ?? (_instance = new DimensionRealmWindow());
        #endregion

        #region 常量

        private static float LEFT_PANEL_WIDTH => 280f;
        private static float RIGHT_PANEL_WIDTH => 280f;
        private static float BOTTOM_PANEL_HEIGHT => 60f;
        
        
        private static float BUTTON_HEIGHT => 36f;
        private static float BUTTON_SPACING => 8f;
        #endregion

        #region 实例变量
        private bool _visible;
        private float _lastOnGuiErrorTime = -10f;   // v0.26.76：异常日志节流
        private Actor _selectedActor;
        private long _selectedInhabitantId = -1;
        private Vector2 _leftScrollPosition;
        private Vector2 _portraitScroll;   // v0.27.8：竖屏整列滚动
        private Vector2 _rightScrollPosition;

        // 像素宇宙背景
        private Texture2D _cosmosBgTex;
        private float _starAnimationTime = 0f;

        // UI纹理
        private Texture2D _panelBgTex;
        private Texture2D _titleBgTex;
        private Texture2D _buttonBgTex;
        private Texture2D _buttonHoverTex;
        private Texture2D _activeButtonTex;
        private Texture2D _inhabitantBgTex;
        private Texture2D _selectedInhabitantBgTex;
        private Texture2D _starTex;
        // v0.26.88：像素小人统一着色纹理（窗口级缓存，杜绝每帧 new Texture2D）
        private Texture2D _unitWhiteTex;
        // v0.26.89：星图相机平移/缩放（PC：滚轮缩放+空白拖拽平移；手机：双指捏合+单指拖拽）
        private float _camZoom = 1f;
        private Vector2 _camPan = Vector2.zero;
        private float _prevPinchDist = 0f;
        private bool _canvasDraging = false;
        private Vector2 _dragStart;
        private Vector2 _panStart;
        private Rect _lastCanvasRect;
        // v0.27.19：星图名字标签密集避让——已显示标签矩形（每帧 Clear 复用，避免每帧 new List）
        private readonly List<Rect> _nameLabelRects = new List<Rect>();

        // 样式懒加载缓存（指南铁律：OnGUI 内禁止每帧 new GUIStyle；带纹理/透明背景的必须窗口级缓存，禁止共享池）
        private GUIStyle _closeBtnStyle;
        private float _closeStyleScale = -1f;   // v0.26.48：按钮字号对应的字体倍率
        private GUIStyle _spaceBoundStyle;
        // v0.26.84：功能按钮深色样式（缓存按字号，防每帧 new）；点击反馈状态
        private GUIStyle _funcBtnStyle;
        private float _funcBtnScale = -1f;
        private int _lastActionStamp = 0;
        private float _lastActionTime = -99f;
        private string _lastActionText = "";
        #endregion

        #region 静态方法
        public static void Ensure()
        {
            if (_instance == null) _instance = new DimensionRealmWindow();
        }

        public static void Show()
        {
            Show(null);
        }

        public static void Show(Actor actor)
        {
            bool wasVisible = Instance._visible;
            Instance._selectedActor = actor;
            Instance._visible = true;
            if (!wasVisible) MouseOverlayBlocker.RequestBlock();
            Instance._leftScrollPosition = Vector2.zero;
            Instance._rightScrollPosition = Vector2.zero;
            Instance.InitTextures();
            Instance.GenerateCosmosBackground();
        }

        public static void Hide()
        {
            if (Instance._visible) MouseOverlayBlocker.ReleaseBlock();
            Instance._visible = false;
        }

        public static void Toggle()
        {
            if (Instance._visible) Hide();
            else Show();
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

        /// <summary>检测快捷键 Shift+B</summary>
        public static void CheckHotkey()
        {
            bool shiftPressed = Input.GetKey((KeyCode)304) || Input.GetKey((KeyCode)303);
            if (shiftPressed && Input.GetKeyDown((KeyCode)98))
            {
                // 不需要选中单位，直接打开维度空间
                // 如果有选中单位，则自动选中该单位
                Actor selectedActor = GetSelectedActor();
                if (selectedActor != null)
                {
                    Toggle(selectedActor);
                }
                else
                {
                    Toggle();
                }
            }
        }

        /// <summary>获取当前选中的单位</summary>
        private static Actor GetSelectedActor()
        {
            try
            {
                var unitWindowType = typeof(UnitWindow);
                var instanceField = unitWindowType.GetField("instance",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                if (instanceField != null)
                {
                    object unitWindow = instanceField.GetValue(null);
                    if (unitWindow != null)
                    {
                        var actorField = unitWindowType.GetField("actor",
                            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        if (actorField != null)
                        {
                            Actor actor = actorField.GetValue(unitWindow) as Actor;
                            if (actor != null && actor.isAlive()) return actor;
                        }
                    }
                }
            }
            catch { }
            return null;
        }

        #endregion

        #region 初始化
        private static Texture2D CreateSolidTex(Color color)
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, color);
            tex.Apply();
            return tex;
        }

        private void InitTextures()
        {
            if (_panelBgTex != null) return;
            _panelBgTex = CreateSolidTex(new Color(0.08f, 0.10f, 0.18f, 0.92f));
            _titleBgTex = CreateSolidTex(new Color(0.15f, 0.20f, 0.35f, 0.95f));
            _buttonBgTex = CreateSolidTex(new Color(0.20f, 0.28f, 0.45f, 0.9f));
            _buttonHoverTex = CreateSolidTex(new Color(0.30f, 0.42f, 0.65f, 0.95f));
            _activeButtonTex = CreateSolidTex(new Color(0.25f, 0.55f, 0.85f, 0.95f));
            _inhabitantBgTex = CreateSolidTex(new Color(0.12f, 0.16f, 0.28f, 0.85f));
            _selectedInhabitantBgTex = CreateSolidTex(new Color(0.25f, 0.45f, 0.75f, 0.9f));
        }

        /// <summary>生成像素宇宙空间背景
        /// v0.47.5：改用 Color32[] + SetPixels32 一次性上传。
        /// 原实现是 512×512 逐像素 SetPixel（26 万次托管→原生调用）+ 星云再用 GetPixel/SetPixel 往返（约 4 万次），
        /// 首次打开维度空间时在主线程造成 0.5~2 秒冻结（手机更久）。现在纯 CPU 计算 + 一次 Apply。</summary>
        private void GenerateCosmosBackground()
        {
            if (_cosmosBgTex != null) return;

            const int width = 512;
            const int height = 512;
            Color32[] px = new Color32[width * height];

            // 深空背景渐变（深蓝色到黑色）
            for (int y = 0; y < height; y++)
            {
                float t = (float)y / height;
                byte r = (byte)(Mathf.Lerp(0.02f, 0.08f, t) * 255f);
                byte g = (byte)(Mathf.Lerp(0.02f, 0.06f, t) * 255f);
                byte b = (byte)(Mathf.Lerp(0.08f, 0.15f, t) * 255f);
                int row = y * width;
                for (int x = 0; x < width; x++)
                {
                    px[row + x] = new Color32(r, g, b, 255);
                }
            }

            // 添加像素星星（不同大小和亮度）
            System.Random rand = new System.Random(42);
            const int starCount = 300;
            for (int i = 0; i < starCount; i++)
            {
                int x = rand.Next(0, width);
                int y = rand.Next(0, height);
                float brightness = (float)rand.NextDouble() * 0.8f + 0.2f;
                int size = rand.Next(1, 3);
                byte sb = (byte)(brightness * 255f);
                byte sb2 = (byte)(Mathf.Min(1f, brightness + 0.2f) * 255f);

                for (int dy = 0; dy < size; dy++)
                {
                    for (int dx = 0; dx < size; dx++)
                    {
                        int pxx = x + dx;
                        int pyy = y + dy;
                        if (pxx >= 0 && pxx < width && pyy >= 0 && pyy < height)
                            px[pyy * width + pxx] = new Color32(sb, sb, sb2, 255);
                    }
                }
            }

            // 添加像素星云（不同颜色的像素云）
            Color[] nebulaColors = new Color[]
            {
                new Color(0.3f, 0.1f, 0.5f, 0.15f),  // 紫色
                new Color(0.1f, 0.3f, 0.5f, 0.15f),  // 蓝色
                new Color(0.5f, 0.2f, 0.3f, 0.12f),  // 粉色
                new Color(0.2f, 0.4f, 0.3f, 0.12f),  // 青色
            };

            const int nebulaCount = 8;
            for (int i = 0; i < nebulaCount; i++)
            {
                int cx = rand.Next(50, width - 50);
                int cy = rand.Next(50, height - 50);
                int radius = rand.Next(30, 80);
                float radiusSq = (float)radius * radius;
                Color nc = nebulaColors[i % nebulaColors.Length];

                for (int y = -radius; y <= radius; y++)
                {
                    int pyy = cy + y;
                    if (pyy < 0 || pyy >= height) continue;
                    int row = pyy * width;
                    for (int x = -radius; x <= radius; x++)
                    {
                        // 平方距离比较，避免逐像素 sqrt
                        float distSq = x * x + y * y;
                        if (distSq >= radiusSq) continue;
                        int pxx = cx + x;
                        if (pxx < 0 || pxx >= width) continue;
                        float alpha = (1f - Mathf.Sqrt(distSq) / radius) * nc.a;
                        Color32 existing = px[row + pxx];
                        px[row + pxx] = new Color32(
                            (byte)(existing.r + (nc.r * 255f - existing.r) * alpha),
                            (byte)(existing.g + (nc.g * 255f - existing.g) * alpha),
                            (byte)(existing.b + (nc.b * 255f - existing.b) * alpha),
                            255);
                    }
                }
            }

            _cosmosBgTex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            _cosmosBgTex.filterMode = FilterMode.Point;  // 像素风格
            _cosmosBgTex.SetPixels32(px);
            _cosmosBgTex.Apply();
            DSDebug.Verbose("[维度空间] 像素宇宙背景生成完成");
        }
        #endregion

        #region 主绘制
        public void OnGUI()
        {
            Code.UI.DSUIScroll.CloseAll();   // v0.26.115：清掉上一帧异常残留的滚动裁剪
            // v0.26.119：世界切换后旧 Actor 引用可能已被销毁（getName 会 NRE）——失效就清空选中
            if (_selectedActor != null && !IsActorUsable(_selectedActor)) _selectedActor = null;
            if (!_visible) return;

            // Android返回键(=Esc)关闭全屏界面
            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
            {
                Hide();
                Event.current.Use();
                return;
            }

            try
            {
                // 背景画布（星图）：唯一保留绝对坐标的部分——它铺满整屏，不是排版
                // v0.47.5：只在 Repaint 事件推进动画时间。原来每个 GUI 事件（Layout/Repaint/鼠标移动…）都加一次
                // Time.deltaTime，同一帧加 2~6 次 → 星光动画速度随事件数漂移。
                if (Event.current.type == EventType.Repaint) _starAnimationTime += Time.deltaTime;
                DrawCosmosBackground();

                // 右上关闭按钮（窗口外框，绝对坐标）；字号与尺寸跟随字体倍率
                float closeScale = Code.Core.GeneCultivationConfig.UiFontScale;
                if (_closeBtnStyle == null || Mathf.Abs(_closeStyleScale - closeScale) > 0.001f)
                {
                    _closeStyleScale = closeScale;
                    _closeBtnStyle = new GUIStyle(GUI.skin.button)
                    {
                        fontSize = Code.Core.GeneCultivationConfig.ScaleFont(20),
                        fontStyle = FontStyle.Bold,
                        normal = { textColor = Color.white, background = _buttonBgTex },
                        hover = { background = _buttonHoverTex }
                    };
                }
                float closeBtn = IsPortrait
                    ? Mathf.Max(48f, Code.Core.GeneCultivationConfig.ScaleFont(20) + 18f)   // v0.26.87：竖屏触控加大
                    : Mathf.Max(38f, Code.Core.GeneCultivationConfig.ScaleFont(20) + 16f);
                GUI.color = new Color(0.9f, 0.3f, 0.3f);
                if (GUI.Button(new Rect(Screen.width - closeBtn - 12f, 10f, closeBtn, closeBtn), "×", _closeBtnStyle)) { Hide(); }
                GUI.color = Color.white;

                // v0.26.43：内容层全部流式布局（零绝对坐标）
                DrawFlowUI();

                InputBlocker.ReportWindowRect(new Rect(0f, 0f, Screen.width, Screen.height));
            }
            catch (System.Exception e)
            {
                Code.UI.DSUIScroll.CloseAll();   // v0.26.115：异常时兜底关掉已开滚动，避免 GUIClip 失衡
                // v0.26.76：带堆栈打一条（5 秒节流），定位具体空引用位置
                if (Time.realtimeSinceStartup - _lastOnGuiErrorTime > 5f)
                {
                    _lastOnGuiErrorTime = Time.realtimeSinceStartup;
                    Code.Core.DSDebug.Warning("[维度空间] OnGUI异常: " + e.Message + "\n" + e.StackTrace);
                }
            }
        }

        /// <summary>绘制像素宇宙背景</summary>
        private void DrawCosmosBackground()
        {
            if (_cosmosBgTex == null) return;

            // 平铺背景
            int tileX = Mathf.CeilToInt(Screen.width / 512f);
            int tileY = Mathf.CeilToInt(Screen.height / 512f);
            for (int y = 0; y < tileY; y++)
            {
                for (int x = 0; x < tileX; x++)
                {
                    GUI.DrawTexture(new Rect(x * 512, y * 512, 512, 512), _cosmosBgTex);
                }
            }

            // 绘制闪烁的星星（动画效果）
            DrawTwinklingStars();
        }

        /// <summary>绘制闪烁的星星（优化：单个白色Texture2D + GUI.color控制颜色，避免每帧创建50个Texture2D）</summary>
        /// <remarks>v0.47.5：星点位置/相位/尺寸按屏幕分辨率缓存，不再每个 GUI 事件都 new Random(123) + 取 50 次随机数。
        /// 原来每个事件（Layout+Repaint+鼠标移动帧最多 6 次）都要重算一遍，且每次生成 Random 对象。</remarks>
        private struct StarDef
        {
            public float X, Y, Phase;
            public int Size;
        }

        private static StarDef[] _starDefs;
        private static int _starScreenW = -1, _starScreenH = -1;

        private void DrawTwinklingStars()
        {
            if (_starTex == null) _starTex = CreateSolidTex(Color.white);

            if (_starDefs == null || _starScreenW != Screen.width || _starScreenH != Screen.height)
            {
                _starScreenW = Screen.width;
                _starScreenH = Screen.height;
                var rnd = new System.Random(123);
                _starDefs = new StarDef[50];
                for (int i = 0; i < _starDefs.Length; i++)
                {
                    _starDefs[i] = new StarDef
                    {
                        X = rnd.Next(0, Mathf.Max(1, Screen.width)),
                        Y = rnd.Next(0, Mathf.Max(1, Screen.height)),
                        Phase = (float)rnd.NextDouble() * Mathf.PI * 2f,
                        Size = rnd.Next(2, 5),
                    };
                }
            }

            Color originalColor = GUI.color;
            for (int i = 0; i < _starDefs.Length; i++)
            {
                StarDef s = _starDefs[i];
                float brightness = 0.5f + 0.5f * Mathf.Sin(_starAnimationTime * 2f + s.Phase);

                GUI.color = new Color(brightness, brightness, Mathf.Min(1f, brightness + 0.3f), brightness * 0.8f);
                GUI.DrawTexture(new Rect(s.X, s.Y, s.Size, s.Size), _starTex);
            }
            GUI.color = originalColor;
        }
        #endregion

        #region 左侧面板
        #endregion

        #region 右侧面板
        #endregion

        #region 底部面板
        #endregion

        #region 中间区域：空间内单位显示

        /// <summary>绘制像素小人</summary>
        #region 流式面板（v0.26.43：内容层零绝对坐标）

        /// <summary>竖屏（高显著大于宽）：手机竖持/窄屏窗口。
        /// v0.26.93：阈值 1.15→1.05——窄竖屏（如 730x1080，ratio≈0.68）此前被判成横屏三栏，
        /// 右栏功能卡超高且触屏拖不动；放宽后窄竖屏必走「上星图/下功能卡」两段式</summary>
        private static bool IsPortrait => Screen.height > Screen.width * 1.05f;

        /// <summary>v0.26.93：手机触控滚动——IMGUI ScrollView 靠鼠标拖动事件滚动，触屏上拖动会失效；
        /// 手动接管：单指在左栏/右栏（含竖屏下区）滚动区内拖动时直接调滚动位置，并拦截 MouseDrag 防双滚。
        /// v0.26.94：区域改用布局公式直算（不再依赖 GetLastRect，时机更可靠），滚动累加仅在 Repaint 阶段执行一次（防多倍速）</summary>
        private void HandleTouchScroll()
        {
            if (Input.touchCount != 1) return;
            Touch t = Input.GetTouch(0);
            if (t.phase != TouchPhase.Moved && t.phase != TouchPhase.Stationary) return;
            Vector2 local = new Vector2(t.position.x, Screen.height - t.position.y); // GUI 屏幕坐标（y 向下）

            // v0.27.23：竖屏单一整列滚动修复——v0.27.8 竖屏改成 _portraitScroll 整列滚动后，
            // 触摸接管仍指向横屏 _leftScrollPosition/_rightScrollPosition（旧矩形也还是 v0.26.87 分栏布局），
            // 手机没有鼠标滚轮、ScrollView 原生触屏拖动失效 → 竖屏内容溢出完全滑不动。竖屏统一接管整列。
            if (IsPortrait)
            {
                Rect pArea = new Rect(8f, 8f, Screen.width - 16f, Screen.height - 16f);
                if (!pArea.Contains(local)) return;
                if (Event.current.type == EventType.MouseDrag) Event.current.Use();
                if (Event.current.type != EventType.Repaint) return;
                _portraitScroll.y -= t.deltaPosition.y;
                if (_portraitScroll.y < 0f) _portraitScroll.y = 0f;
                return;
            }

            Rect l = LeftScrollArea();
            Rect r = RightScrollArea();
            bool inLeft = l.Contains(local);
            bool inRight = r.Contains(local);
            if (!inLeft && !inRight) return;
            // 拦截鼠标拖动事件：ScrollView 原生触屏拖动失效场景下手动接管，避免双滚
            if (Event.current.type == EventType.MouseDrag) Event.current.Use();
            // 每帧只在 Repaint 阶段累加一次 delta（OnGUI 的 Layout/事件阶段会重复执行 → 多倍速乱跳）
            if (Event.current.type != EventType.Repaint) return;
            // 屏幕坐标：手指上滑 deltaPosition.y<0 → -= 负 → 滚动位置增大 → 内容上移看下方 ✓
            if (inLeft)
            {
                _leftScrollPosition.y -= t.deltaPosition.y;
                if (_leftScrollPosition.y < 0f) _leftScrollPosition.y = 0f;
            }
            else
            {
                _rightScrollPosition.y -= t.deltaPosition.y;
                if (_rightScrollPosition.y < 0f) _rightScrollPosition.y = 0f;
            }
        }

        /// <summary>左栏滚动区（窗口屏幕坐标）：横屏=侧栏宽，竖屏=30% 宽；顶部 8px、底部留状态栏</summary>
        private Rect LeftScrollArea()
        {
            // v0.27.23：删竖屏分支——竖屏已由 _portraitScroll 整列接管触摸，此矩形仅供横屏左栏使用
            float fontScale = Code.Core.GeneCultivationConfig.UiFontScale;
            float leftW = Mathf.Clamp(Screen.width * (0.22f + 0.03f * (fontScale - 1f)), 300f, 480f);
            return new Rect(8f, 8f, leftW, Mathf.Max(100f, Screen.height - 16f - 60f));
        }

        /// <summary>右栏/下区滚动区（窗口屏幕坐标）：横屏=右侧栏；竖屏=上区以下全宽，底部留状态栏</summary>
        private Rect RightScrollArea()
        {
            // v0.27.23：删竖屏分支——竖屏已由 _portraitScroll 整列接管触摸，此矩形仅供横屏右栏使用
            float fontScale = Code.Core.GeneCultivationConfig.UiFontScale;
            float sideW = Mathf.Clamp(Screen.width * (0.22f + 0.03f * (fontScale - 1f)), 300f, 480f);
            return new Rect(Screen.width - 8f - sideW, 8f, sideW, Mathf.Max(100f, Screen.height - 16f - 60f));
        }

        /// <summary>整窗流式：左栏 / 中央画布 / 右栏 横排，底部状态栏；只有星图背景与关闭按钮是绝对坐标</summary>
        private void DrawFlowUI()
        {
            // v0.26.93：左/右栏滚动区触屏拖动（先于所有绘制，保证 ScrollView 收不到 MouseDrag）
            HandleTouchScroll();

            // v0.26.84：功能按钮深色样式按当前字号重建（放大后按钮文字不挤压、点击区域同步变大）
            float fontScale = Code.Core.GeneCultivationConfig.UiFontScale;
            if (_funcBtnStyle == null || Mathf.Abs(_funcBtnScale - fontScale) > 0.001f)
            {
                _funcBtnScale = fontScale;
                _funcBtnStyle = new GUIStyle(GUI.skin.button)
                {
                    fontSize = Code.Core.GeneCultivationConfig.ScaleFont(13),
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter,
                    normal = { textColor = Color.white, background = _buttonBgTex },
                    hover = { textColor = Color.white, background = _buttonHoverTex }
                };
            }

            // v0.26.87：竖屏手机布局——三栏横排会让中央星图被挤压，改为「上：左栏信息+中央星图 / 下：功能卡全宽」两段式
            if (IsPortrait)
            {
                DrawPortraitFlow();
                return;
            }

            // v0.26.83：侧栏宽度跟随字体倍率——放大字号时右栏更宽，功能卡文字少断行、不贴边（fontScale 复用上方 v0.26.84 声明，避免 CS0128 重复定义）
            float sideW = Mathf.Clamp(Screen.width * (0.22f + 0.03f * (fontScale - 1f)), 300f, 480f);

            GUILayout.BeginArea(new Rect(8f, 8f, Screen.width - 16f, Screen.height - 16f));
            GUILayout.BeginVertical();
            GUILayout.BeginHorizontal();
            DrawLeftFlow(sideW);
            // v0.26.91：中央固定宽——GetRect(ExpandWidth) 会把右栏挤成 0 宽（折叠），必须显式给宽
            float centerW = Mathf.Max(240f, Screen.width - 16f - sideW * 2f - 12f);
            DrawCenterFlow(centerW);
            DrawRightFlow(sideW);
            GUILayout.EndHorizontal();
            GUILayout.Space(6f);
            DrawBottomFlow();
            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        /// <summary>竖屏两段式布局：上区固定高（左栏信息 + 中央星图），下区功能卡全宽纵向滚动，底部状态栏</summary>
        private void DrawPortraitFlow()
        {
            // v0.27.8：竖屏/窄屏改成**单一整列列表**——概览 + 可进入 + 空间内 + 功能卡，
            // 去掉星图画布和底部状态栏（用户要求"就整个列表，下面那个东西不要了"）
            float total = Screen.height - 16f;

            GUILayout.BeginArea(new Rect(8f, 8f, Screen.width - 16f, total));
            GUILayout.BeginVertical();
            _portraitScroll = Code.UI.DSUIScroll.Begin(_portraitScroll, GUI.skin.box,
                GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            try
            {
                DrawLeftFlow(Screen.width - 16f);
                GUILayout.Space(6f);
                DrawRightFlow(Screen.width - 16f);
            }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[维度空间] 竖屏列表绘制异常: " + e.Message); }
            finally
            {
                Code.UI.DSUIScroll.End();
            }
            GUILayout.EndVertical();
            GUILayout.EndArea();
        }
        /// <summary>左栏：空间信息 + 可进入/空间内单位列表（纵向滚动）</summary>
        private void DrawLeftFlow(float pWidth)
        {
            GUILayout.BeginVertical(GUILayout.Width(pWidth), GUILayout.ExpandHeight(true));
            // v0.26.44：GUILayout.Box 不按换行算高会裁标题，这里用「框 + 可换行 Label」
            GUILayout.BeginVertical(GUI.skin.box, GUILayout.ExpandWidth(true));
            GUILayout.Label(UILocalization.Get("dimension_overview"),
                DSGUIStylePool.Label(16, FontStyle.Bold, true, TextAnchor.MiddleCenter), GUILayout.ExpandWidth(true));
            GUILayout.EndVertical();

            GUILayout.Label(string.Format(UILocalization.Get("dim_window_level"), DimensionRealmManager.GetRealmLevel()),
                DSGUIStylePool.Label(13, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            GUILayout.Label(string.Format(UILocalization.Get("dim_window_energy"), DimensionRealmManager.GetRealmEnergy()),
                DSGUIStylePool.Label(13, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            GUILayout.Label(string.Format(UILocalization.Get("dim_window_size"), DimensionRealmManager.GetRealmSize()),
                DSGUIStylePool.Label(13, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            GUILayout.Label(UILocalization.Get("dim_window_biome"), DSGUIStylePool.Label(13, FontStyle.Normal, true), GUILayout.ExpandWidth(true));  // v0.26.125
            string ownerName = DimensionRealmManager.GetOwnerName();
            GUILayout.Label(string.Format(UILocalization.Get("dim_window_owner"),
                string.IsNullOrEmpty(ownerName) ? UILocalization.Get("dim_window_owner_none") : ownerName),
                DSGUIStylePool.Label(13, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            GUILayout.Space(6f);

            _leftScrollPosition = Code.UI.DSUIScroll.Begin(_leftScrollPosition, GUI.skin.box,
                GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

            try
            {
            if (DimensionRealmManager.GetInhabitantCount() > 0)
            {
                GUILayout.Space(6f);
                GUILayout.Label(UILocalization.Get("dim_window_in_space_label"),
                    DSGUIStylePool.Label(13, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
                foreach (var inhabitant in DimensionRealmManager.GetAllInhabitants())
                {
                    bool selected = inhabitant.ActorId == _selectedInhabitantId;
                    GUI.color = selected ? new Color(1f, 1f, 0.6f) : new Color(0.9f, 0.9f, 0.9f);
                    string row = inhabitant.ActorName + "  |  " + string.Format(UILocalization.Get("dim_window_inhabitant_info"), inhabitant.RealmTier, inhabitant.Energy);
                    // v0.26.92：行 = 选中按钮 + 右侧「移出空间」小按钮（UnregisterInhabitant 不扣血）
                    GUILayout.BeginHorizontal();
            // v0.27.5：侧栏窄，名字过长会挤爆按钮——超过 14 字截断
            string rowShort = row.Length > 28 ? row.Substring(0, 28) + "…" : row;
            if (GUILayout.Button(rowShort, DSGUIStylePool.Label(13, FontStyle.Normal, true), GUILayout.ExpandWidth(true)))
            {
                        _selectedInhabitantId = inhabitant.ActorId;
                        _selectedActor = SystemManagerExtensions.FindActorById(inhabitant.ActorId);
                    }
                    GUI.color = new Color(0.85f, 0.55f, 0.55f);
                    string _rmKey = "rm_" + inhabitant.ActorId;
            if (GUILayout.Button(Mark(_rmKey, UILocalization.Get("dim_window_remove_inhabitant")),
                        DSGUIStylePool.Label(12, FontStyle.Normal, true),
                        GUILayout.Width(Mathf.Max(58f, Code.Core.GeneCultivationConfig.ScaleFont(58))),
                        GUILayout.Height(Mathf.Max(30f, Code.Core.GeneCultivationConfig.ScaleFont(30)))))
                    {
                        Actor target = SystemManagerExtensions.FindActorById(inhabitant.ActorId);
                        if (target != null && DimensionRealmManager.UnregisterInhabitant(target))
                        {
                            if (_selectedInhabitantId == inhabitant.ActorId) { _selectedInhabitantId = -1; _selectedActor = null; }
                            _lastActionStamp++;
                            _lastActionTime = Time.time;
                            _lastActionText = UILocalization.Get("dim_window_remove_inhabitant");
                        Pulse(_rmKey);
                            try { Code.Core.DSNotificationManager.NotifyInfo(UILocalization.Get("dim_window_remove_done") + inhabitant.ActorName); }
                            catch (Exception) { }
                        }
                    }
                    GUI.color = Color.white;
                    GUILayout.EndHorizontal();
                }
            }

            var eligibleActors = DimensionRealmManager.GetEligibleActors();
            if (eligibleActors.Count > 0)
            {
                GUILayout.Label(string.Format(UILocalization.Get("dim_window_eligible"), eligibleActors.Count),
                    DSGUIStylePool.Label(13, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
                foreach (var actor in eligibleActors)
                {
					GUILayout.BeginHorizontal();
					bool rowSelected = _selectedActor != null && _selectedActor.getID() == actor.getID();
					GUI.color = rowSelected ? new Color(1f, 1f, 0.6f) : new Color(0.85f, 0.92f, 1f);
					string row = Code.Realm.TitleSuffixManager.GetBaseName(actor) + "  |  " + string.Format(UILocalization.Get("dim_window_eligible_info"), CultivationData.GetRealmTier(actor));
					// v0.26.87：竖屏触控行高与进入按钮加大
					float rowH = IsPortrait
					    ? Mathf.Max(44f, Code.Core.GeneCultivationConfig.ScaleFont(13) + 16f)
					    : Code.Core.GeneCultivationConfig.ScaleFont(13) + 10f;
					float enterW = IsPortrait
					    ? Mathf.Max(64f, Code.Core.GeneCultivationConfig.ScaleFont(48))
					    : Code.Core.GeneCultivationConfig.ScaleFont(48);
					if (GUILayout.Button(row, DSGUIStylePool.Label(13, FontStyle.Normal, true), GUILayout.ExpandWidth(true),
						GUILayout.Height(rowH)))
					{
						_selectedActor = actor;
						_selectedInhabitantId = -1;
					}
					GUI.color = Color.white;
					// v0.26.73：每行直接「进入」——不用先去底部按按钮（v0.26.84：深色按钮样式 + 宽度随字号，放大后文字不溢出；点击提示）
					string _enKey = "en_" + actor.getID();
					if (GUILayout.Button(Mark(_enKey, UILocalization.Get("dim_window_enter_row")), _funcBtnStyle,
						GUILayout.Width(enterW),
						GUILayout.Height(rowH), GUILayout.ExpandWidth(false)))
					{
						_selectedActor = actor;
						_selectedInhabitantId = -1;
						// v0.26.119：**已在空间视角里**点「进入」时只登记为居民，不再切世界——
						// 原来这里调 ToggleDimension 会把玩家送回主世界，新登记的单位与主世界对不上，
						// 表现就是"塞进空间的单位被吞掉"
						// v0.27.0：世界切换已移除——这里只切换"空间成员"身份
						try { DimensionRealmManager.ToggleDimension(actor); } catch (Exception) { }
						_lastActionStamp++;
						_lastActionTime = Time.time;
						_lastActionText = Code.Realm.TitleSuffixManager.GetBaseName(actor);
						Pulse(_enKey);
						try { Code.Core.DSNotificationManager.NotifyInfo(UILocalization.Get("dim_window_enter_done") + "「" + Code.Realm.TitleSuffixManager.GetBaseName(actor) + "」"); }
						catch (Exception) { }
					}
					GUILayout.EndHorizontal();
                }
 
            }
            }
            catch (Exception ex) { Code.UI.DSUIScroll.CloseAll(); Code.Core.DSDebug.Verbose("[维度空间] 左栏绘制异常: " + ex.Message); }
            finally
            {
                Code.UI.DSUIScroll.End();   // v0.26.101：异常也配对收尾，避免 GUIClips 失衡
            }
            GUILayout.EndVertical();
        }

        /// <summary>中央：空间画布到流式布局里取一块矩形，单位仍按空间坐标画（画布保留坐标，但不是屏幕绝对坐标）。
        /// v0.26.91：横屏三栏里 GetRect(ExpandWidth) 会抢光横向剩余空间、把右栏功能卡挤成 0 宽（折叠），
        /// 故横屏传入固定宽度；竖屏两段式无右栏冲突，仍自适应</summary>
        private void DrawCenterFlow(float pWidth = -1f)
        {
            GUILayout.BeginVertical(GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            // v0.27.18 中央栏头：横屏星图加「空间内单位」标题（大众阅读——区域必须有标题，一眼知道中间是什么）
            GUILayout.BeginVertical(GUI.skin.box, GUILayout.ExpandWidth(true));
            GUILayout.Label(UILocalization.Get("dim_window_in_space_label"),
                DSGUIStylePool.Label(16, FontStyle.Bold, true, TextAnchor.MiddleCenter), GUILayout.ExpandWidth(true));
            GUILayout.EndVertical();
            GUILayout.Space(4f);
            Rect canvas;
            if (pWidth > 0f)
            {
                canvas = GUILayoutUtility.GetRect(10f, 10f, GUILayout.Width(pWidth), GUILayout.ExpandHeight(true));
            }
            else
            {
                canvas = GUILayoutUtility.GetRect(10f, 10f, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            }
            DrawSpaceCanvas(canvas);
            GUILayout.EndVertical();
        }

        /// <summary>右栏：空间功能卡（纵向滚动，卡片高度由文字决定）</summary>
        private void DrawRightFlow(float pWidth)
        {
            GUILayout.BeginVertical(GUILayout.Width(pWidth), GUILayout.ExpandHeight(true));
            GUILayout.BeginVertical(GUI.skin.box, GUILayout.ExpandWidth(true));
            GUILayout.Label(UILocalization.Get("dimension_functions"),
                DSGUIStylePool.Label(16, FontStyle.Bold, true, TextAnchor.MiddleCenter), GUILayout.ExpandWidth(true));
            GUILayout.EndVertical();

            _rightScrollPosition = Code.UI.DSUIScroll.Begin(_rightScrollPosition, GUI.skin.box,
                GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

            try
            {
            DrawFunctionCardFlow(UILocalization.Get("dimension_cultivation_room"),
                UILocalization.Get("dim_window_cultivation_buff"),
                _selectedActor != null && DimensionRealmManager.IsInDimension(_selectedActor), null);
            // v0.26.125：修炼加成合并为单一来源（主宰倍率 × 等级收益），卡片只显示这一个总倍率

            DrawFunctionCardFlow(UILocalization.Get("dim_window_turbulence_field"),
                UILocalization.Get("dim_window_turbulence_desc"),
                _selectedActor != null && DimensionRealmManager.IsInDimension(_selectedActor), null);

            DrawFunctionCardFlow(UILocalization.Get("dim_window_divine_scan"),
                UILocalization.Get("dim_window_divine_scan_desc"), true, null);

            GUILayout.Space(4f);
            DrawFunctionCardFlow(UILocalization.Get("dim_window_upgrade"),
                string.Format(UILocalization.Get("dim_window_upgrade_desc"), DimensionRealmManager.GetRealmLevel()), false,
                () => { if (_selectedActor != null) { DimensionRealmManager.UpgradeRealm(_selectedActor); } }, false, true);

            DrawFunctionCardFlow(UILocalization.Get("dim_window_charge"),
                string.Format(UILocalization.Get("dim_window_charge_desc"),
                    _selectedActor != null ? CultivationData.GetEnergy(_selectedActor).ToString("F0") : "0"), false,
                () => { if (_selectedActor != null) { DimensionRealmManager.ChargeEnergy(_selectedActor); } }, false, true);

            int tier = _selectedActor != null ? CultivationData.GetRealmTier(_selectedActor) : 0;
            if (tier >= 13)
            {
                DrawFunctionCardFlow(UILocalization.Get("dim_window_create_life"),
                    UILocalization.Get("dim_window_create_life_desc"), false,
                    () => { if (_selectedActor != null) { DimensionRealmManager.CreateEnergyLifeform(_selectedActor); } }, false, true);
            }

            if (_selectedActor != null && !DimensionRealmManager.IsOwner(_selectedActor))
            {
                DrawFunctionCardFlow(UILocalization.Get("dim_window_ban_inhabitant"),
                    UILocalization.Get("dim_window_ban_inhabitant_desc"), false,
                    () => { if (_selectedActor != null) { DimensionRealmManager.BanSelectedInhabitant(_selectedActor.getID()); } }, false, true);
            }

            DrawFunctionCardFlow(UILocalization.Get("dim_window_bonus_tune"),
                string.Format(UILocalization.Get("dim_window_bonus_tune_desc"), DimensionRealmManager.GetCultivationBonus()), false,
                () => { DimensionRealmManager.CycleCultivationBonus(); });

            }
            catch (Exception ex) { Code.UI.DSUIScroll.CloseAll(); Code.Core.DSDebug.Verbose("[维度空间] 右栏绘制异常: " + ex.Message); }
            finally
            {
                Code.UI.DSUIScroll.End();   // v0.26.101：异常也配对收尾，避免 GUIClips 失衡
            }
            GUILayout.EndVertical();
        }

        /// <summary>流式功能卡：标题 + 说明 + 激活标记 + 执行按钮，高度随文字自动增长（v0.26.83：卡片内加间距，放大字号后文字不贴边）</summary>
        private void DrawFunctionCardFlow(string pTitle, string pDesc, bool pIsActive, Action pOnClick, bool pPassive = false, bool pNeedSelection = false)
        {
            GUILayout.BeginVertical(GUI.skin.box, GUILayout.ExpandWidth(true));
            GUILayout.Space(2f);
            GUILayout.Label(pTitle, DSGUIStylePool.Label(14, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
            GUILayout.Space(3f);
            GUILayout.Label(pDesc, DSGUIStylePool.Label(12, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            GUILayout.Space(3f);
            if (pIsActive)
            {
                GUI.color = new Color(0.5f, 1f, 0.6f);
                GUILayout.Label(UILocalization.Get("dim_window_activated"),
                    DSGUIStylePool.Label(12, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
                GUI.color = Color.white;
            }
            if (pPassive)
            {
                // v0.26.73：常驻效果卡——只显示生效状态，不给"执行"按钮，避免看不出它是被动的
                GUI.color = pIsActive ? new Color(0.55f, 1f, 0.65f) : new Color(0.7f, 0.7f, 0.7f);
                GUILayout.Label(pIsActive ? UILocalization.Get("dim_window_passive_on") : UILocalization.Get("dim_window_passive_off"),
                    DSGUIStylePool.Label(12, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
                GUI.color = Color.white;
            }
            else if (pOnClick != null)
            {
                // v0.26.84：深色按钮样式 + 固定行高，放大后文字居中不挤压；点击有明确反馈（✓ 已执行 + 顶部提示）
            // v0.26.122：**只高亮刚点的那一张卡**——之前用全局时间戳，点一个按钮所有卡一起变成"已执行"
            bool justExecuted = _lastActionStamp > 0 && _lastActionTime > 0f
                && string.Equals(_lastActionText, pTitle) && (Time.time - _lastActionTime) < 1.6f;
            string btnText = justExecuted ? UILocalization.Get("dim_window_executed") : UILocalization.Get("dim_window_execute");
                float funcBtnH = IsPortrait
                    ? Mathf.Max(44f, Code.Core.GeneCultivationConfig.ScaleFont(26))
                    : Code.Core.GeneCultivationConfig.ScaleFont(26);
                if (GUILayout.Button(btnText, _funcBtnStyle,
                    GUILayout.Height(funcBtnH), GUILayout.ExpandWidth(true)))
                {
                    // v0.26.84：需要选中单位的卡，未选中时明确提示，避免"点了没反应"
                    if (pNeedSelection && _selectedActor == null)
                    {
                        try { Code.Core.DSNotificationManager.NotifyInfo(UILocalization.Get("dim_window_need_select")); }
                        catch (Exception) { }
                    }
                    else
                    {
                        try { pOnClick(); }
                        catch (Exception ex) { Code.Core.DSDebug.Warning("[维度空间] 功能执行异常: " + ex.Message); }
                        _lastActionStamp++;
                        _lastActionTime = Time.time;
                        _lastActionText = pTitle;
                        try { Code.Core.DSNotificationManager.NotifyInfo(UILocalization.Get("dim_window_action_done") + "「" + pTitle + "」"); }
                        catch (Exception) { }
                    }
                }
            }
            GUILayout.Space(5f);
            GUILayout.EndVertical();
        }

        private static string _fbKey = "";
        private static float _fbTime = -99f;
        /// <summary>v0.27.1：按钮即时反馈（点过 1.2 秒内在按钮上显示 ✓）</summary>
        private static void Pulse(string pKey) { _fbKey = pKey; _fbTime = Time.time; }
        private static bool Fresh(string pKey) { return _fbKey == pKey && Time.time - _fbTime < 1.2f; }
        private static string Mark(string pKey, string pText) { return Fresh(pKey) ? "✓ " + pText : pText; }

        /// <summary>v0.26.119：Actor 是否仍可用（世界切换后 Unity 对象可能已销毁，getName 会 NRE）</summary>
        private static bool IsActorUsable(Actor pActor)
        {
            try
            {
                if (pActor == null) return false;
                if (Code.Data.ActorDataAccessor.GetData(pActor) == null) return false;
                return pActor.isAlive();
            }
            catch (Exception) { return false; }
        }

        /// <summary>底部状态栏：选中单位信息 + 进入/退出按钮（流式，不挤压）</summary>
        private void DrawBottomFlow()
        {
            GUILayout.BeginVertical(GUI.skin.box, GUILayout.ExpandWidth(true));
            GUILayout.BeginHorizontal();
            GUILayout.BeginVertical(GUILayout.ExpandWidth(true));
            if (_selectedActor != null)
            {
                GUILayout.Label(string.Format(UILocalization.Get("dim_window_current_unit"),
                    _selectedActor.getName(), CultivationData.GetRealmTier(_selectedActor)),
                    DSGUIStylePool.Label(14, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
                bool inSpace = DimensionRealmManager.IsInDimension(_selectedActor);
                GUI.color = inSpace ? new Color(0.6f, 1f, 0.7f) : new Color(0.8f, 0.8f, 0.8f);
                GUILayout.Label(inSpace ? UILocalization.Get("dim_window_status_in_space") : UILocalization.Get("dim_window_status_in_world"),
                    DSGUIStylePool.Label(12, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
                GUI.color = Color.white;
            }
            else
            {
                GUILayout.Label(UILocalization.Get("dim_window_no_selection"),
                    DSGUIStylePool.Label(14, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
                GUILayout.Label(UILocalization.Get("dim_window_hint"),
                    DSGUIStylePool.Label(12, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            }
            GUILayout.EndVertical();

            // v0.27.2：面板盖住地图时也看得到播报——显示最近 3 条
            try
            {
                var recent = Code.Core.DSNotificationManager.GetRecent(1, 30f);   // v0.27.5：底栏只留 1 条，避免溢出
                if (recent != null && recent.Count > 0)
                {
                    GUI.color = new Color(0.95f, 0.9f, 0.6f);
                    foreach (string line in recent)
                    {
                        GUILayout.Label(line, DSGUIStylePool.Label(12, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
                    }
                    GUI.color = Color.white;
                }
            }
            catch (Exception) { }
            // v0.27.22：底部重复按钮已删除——「纳入维度空间/移出空间」与左栏行内【进入/移出空间】按钮完全重复，
            // 操作统一走左栏列表行内按钮（选中单位即选中该行，行内按钮就在旁边）；底部只保留信息 + 播报
            GUILayout.EndVertical();
        }

        /// <summary>空间画布：单位按空间坐标映射到给定矩形（矩形由流式布局给出）；
        /// v0.26.89：相机平移/缩放——PC 滚轮缩放+空白处拖拽平移，手机双指捏合+单指拖拽；单位点击改手动命中，与拖拽手势不冲突</summary>
        private void DrawSpaceCanvas(Rect pCanvas)
        {
            if (_spaceBoundStyle == null)
            {
                _spaceBoundStyle = new GUIStyle(GUI.skin.box);
                _spaceBoundStyle.normal.background = null;
            }

            _lastCanvasRect = pCanvas;
            // Repaint 帧轮询一次滚轮/触摸（避免 Layout 与事件帧重复应用）；触摸期间 IMGUI 鼠标事件不处理
            if (Event.current.type == EventType.Repaint) HandleCanvasPolledInput(pCanvas);
            if (Input.touchCount == 0) HandleCanvasMouse(Event.current, pCanvas);

            GUI.Box(pCanvas, "", _spaceBoundStyle);
            _nameLabelRects.Clear();

            float realmSize = Mathf.Max(1f, DimensionRealmManager.GetRealmSize());
            foreach (var inhabitant in DimensionRealmManager.GetAllInhabitants())
            {
                Rect unitRect = CanvasUnitRect(inhabitant, pCanvas, realmSize);
                float screenX = unitRect.center.x;
                float screenY = unitRect.y;
                float unitSize = unitRect.width;
                Color unitColor = GetTierColor(inhabitant.RealmTier);
                if (inhabitant.IsOwner) unitColor = new Color(1f, 0.85f, 0.3f);

                DrawPixelUnit(screenX, screenY, unitSize, unitColor, inhabitant.IsOwner);

                GUI.color = Color.white;
                // v0.27.19 名字标签大众化 + v0.27.20 防折叠修正：
                // ①字号跟随字体倍率——DSGUIStylePool.Label 内部已 ScaleFont，**禁止外层再 ScaleFont（双重缩放会字号爆炸）**
                // ②宽度按名字实际长度自适应（短名窄标签，减少叠字）③水平 clamp 进画布不溢出
                // ④密集避让：重叠时隐藏后出现的名字（选中单位与主人名字总是显示）
                // ⑤wordWrap=false 强制单行：长名字在宽度上限内放不下时自然截断，**不会折行被高度裁掉**（"放大折叠"）
                GUIStyle _nameStyle = DSGUIStylePool.Label(IsPortrait ? 10 : 11,
                    FontStyle.Normal, false, TextAnchor.MiddleCenter);
                Vector2 _ts = _nameStyle.CalcSize(new GUIContent(inhabitant.ActorName));
                // v0.27.21：**去掉宽度上限（原 240px 会裁长名字/放大字号）**——标签宽 = 名字实际宽 + 8，
                // 只受画布宽约束（画布宽-8 兜底），单行 wordWrap=false，显示出来的名字永远完整不裁剪；
                // 密集叠字交给避让（隐藏后出现的非选中名字），选中/主人名字总是完整显示
                float _maxW = Mathf.Max(40f, pCanvas.width - 8f);
                float _labelW = Mathf.Clamp(_ts.x + 8f, 40f, _maxW);
                float _labelH = Mathf.Max(20f, _ts.y + 6f);
                float _lx = Mathf.Clamp(screenX - _labelW / 2f, pCanvas.x + 2f, pCanvas.x + pCanvas.width - _labelW - 2f);
                Rect _labelRect = new Rect(_lx, screenY + unitSize + 2f, _labelW, _labelH);
                bool _showName = true;
                if (!inhabitant.IsOwner && _selectedInhabitantId > 0 && _selectedInhabitantId != inhabitant.ActorId)
                {
                    foreach (var _r in _nameLabelRects) { if (_labelRect.Overlaps(_r)) { _showName = false; break; } }
                }
                if (_showName)
                {
                    GUI.Label(_labelRect, inhabitant.ActorName, _nameStyle);
                    _nameLabelRects.Add(_labelRect);
                }
            }

            if (DimensionRealmManager.GetInhabitantCount() == 0)
            {
                GUI.color = new Color(0.7f, 0.8f, 0.9f);
                // v0.26.91：空态提示按实际换行高度给高——原先固定 60px 会把长句裁成碎片（折叠）
                string hint = UILocalization.Get("dim_window_no_units");
                GUIStyle hintStyle = DSGUIStylePool.Label(14, FontStyle.Normal, true, TextAnchor.MiddleCenter);
                float hintH = Mathf.Max(90f, DSUIText.Height(hint, hintStyle, pCanvas.width - 40f));
                // v0.27.19：空态提示位置——从画布正中心改到上部约 1/3 处（紧挨栏头下方、不悬在中间大片空白，视觉衔接紧凑）
                // v0.27.21：位置 clamp 兜底——放大倍率下提示文字变高，防止上半截被挤出画布外（裁剪）
                float hintY = Mathf.Clamp(pCanvas.y + pCanvas.height * 0.30f - hintH / 2f,
                    pCanvas.y + 8f, pCanvas.y + pCanvas.height - hintH - 8f);
                GUI.Label(new Rect(pCanvas.x + 20f, hintY, pCanvas.width - 40f, hintH), hint, hintStyle);
                GUI.color = Color.white;
            }
        }

        /// <summary>单位在画布上的矩形（相机映射）：等比缩放 + 平移</summary>
        private Rect CanvasUnitRect(DimensionInhabitant inhabitant, Rect pCanvas, float realmSize)
        {
            float scale = Mathf.Min(pCanvas.width, pCanvas.height) * _camZoom / realmSize;
            float cx = pCanvas.x + pCanvas.width * 0.5f + _camPan.x;
            float cy = pCanvas.y + pCanvas.height * 0.5f + _camPan.y;
            float px = cx + (inhabitant.X - realmSize * 0.5f) * scale;
            float py = cy + (inhabitant.Y - realmSize * 0.5f) * scale;
            float unitSize = (20f + inhabitant.RealmTier * 1.5f) * Mathf.Clamp(_camZoom, 0.5f, 2.5f);
            return new Rect(px - unitSize / 2f, py - unitSize / 2f, unitSize, unitSize + 20f);
        }

        /// <summary>命中检测：返回命中的单位 id（-1 = 未命中）</summary>
        private long HitTestCanvasUnit(Vector2 p)
        {
            float realmSize = Mathf.Max(1f, DimensionRealmManager.GetRealmSize());
            foreach (var inhabitant in DimensionRealmManager.GetAllInhabitants())
            {
                    // v0.27.1：手机点选加吸附——命中矩形外扩 12px，取最近的单位
                    Rect r = CanvasUnitRect(inhabitant, _lastCanvasRect, realmSize);
                    Rect rBig = new Rect(r.x - 12f, r.y - 12f, r.width + 24f, r.height + 24f);
                    if (rBig.Contains(p)) return inhabitant.ActorId;
            }
            return -1;
        }

        private void SelectCanvasUnit(long actorId)
        {
            if (actorId < 0) return;
            _selectedInhabitantId = actorId;
            _selectedActor = SystemManagerExtensions.FindActorById(actorId);
        }

        /// <summary>PC 鼠标：空白处左键/中键/右键拖拽平移；左键点单位 → 选中（不与拖拽冲突）</summary>
        private void HandleCanvasMouse(Event e, Rect area)
        {
            if (e == null || !area.Contains(e.mousePosition)) return;

            if (e.type == EventType.MouseDown && (e.button == 2 || e.button == 1 || (e.button == 0 && HitTestCanvasUnit(e.mousePosition) < 0)))
            {
                _canvasDraging = true;
                _dragStart = e.mousePosition;
                _panStart = _camPan;
                e.Use();
                return;
            }
            if (e.type == EventType.MouseDrag && _canvasDraging)
            {
                _camPan = _panStart + (e.mousePosition - _dragStart);
                e.Use();
                return;
            }
            if (e.type == EventType.MouseUp && _canvasDraging)
            {
                _canvasDraging = false;
                e.Use();
                return;
            }
            if (e.type == EventType.MouseDown && e.button == 0)
            {
                long hit = HitTestCanvasUnit(e.mousePosition);
                if (hit >= 0) { SelectCanvasUnit(hit); e.Use(); }
            }
        }

        /// <summary>轮询输入（Repaint 帧一次）：PC 滚轮缩放 + 手机双指捏合缩放 + 单指拖拽平移。
        /// 同原型谱：IMGUI ScrollWheel 事件在全屏自绘画布不可靠，改用 Input.mouseScrollDelta 轮询</summary>
        private void HandleCanvasPolledInput(Rect area)
        {
            // ---- PC 滚轮缩放（以鼠标为中心）----
            float wheel = Input.mouseScrollDelta.y;
            if (Mathf.Abs(wheel) > 0.0001f)
            {
                Vector2 mouse = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y); // → GUI 坐标
                if (area.Contains(mouse)) ApplyCanvasZoomAt(mouse, wheel > 0f ? 1.15f : 1f / 1.15f);
            }

            // ---- 手机触摸 ----
            if (Input.touchCount >= 2)
            {
                Touch t0 = Input.GetTouch(0), t1 = Input.GetTouch(1);
                Vector2 mid = (t0.position + t1.position) * 0.5f;
                mid.y = Screen.height - mid.y; // → GUI 坐标
                if (area.Contains(mid))
                {
                    float d = Vector2.Distance(t0.position, t1.position);
                    if (_prevPinchDist > 0f && Mathf.Abs(d - _prevPinchDist) > 1f)
                    {
                        ApplyCanvasZoomAt(mid, d / _prevPinchDist);
                    }
                    _prevPinchDist = d;
                }
                else _prevPinchDist = 0f;
            }
            else if (Input.touchCount == 1)
            {
                _prevPinchDist = 0f;
                Touch t0 = Input.GetTouch(0);
                Vector2 p = t0.position;
                p.y = Screen.height - p.y; // → GUI 坐标
                if (!area.Contains(p)) return;
                if (t0.phase == TouchPhase.Began)
                {
                    long hit = HitTestCanvasUnit(p);
                    if (hit >= 0) { SelectCanvasUnit(hit); _canvasDraging = false; }
                    else { _canvasDraging = true; _dragStart = p; _panStart = _camPan; }
                }
                else if (t0.phase == TouchPhase.Moved && _canvasDraging)
                {
                    _camPan = _panStart + (p - _dragStart);
                }
                else if (t0.phase == TouchPhase.Ended || t0.phase == TouchPhase.Canceled)
                {
                    _canvasDraging = false;
                }
            }
            else _prevPinchDist = 0f;
        }

        /// <summary>以锚点（GUI 屏幕坐标）为中心的缩放</summary>
        private void ApplyCanvasZoomAt(Vector2 anchor, float factor)
        {
            float before = _camZoom;
            _camZoom = Mathf.Clamp(_camZoom * factor, 0.4f, 6f);
            if (Mathf.Abs(_camZoom - before) > 0.0001f)
            {
                _camPan = anchor + (_camPan - anchor) * (_camZoom / before);
            }
        }

        #endregion

        private void DrawPixelUnit(float x, float y, float size, Color color, bool isOwner)
        {
            // v0.26.88：修复每帧每单位 new Texture2D 的 GPU 纹理泄漏（空间内单位多时显存耗尽 → EGL_BAD_ALLOC → FPS 跌到 2）
            // 改为：窗口级缓存 1 个白色纹理 + GUI.color 着色，每帧零纹理创建
            if (_unitWhiteTex == null) _unitWhiteTex = CreateSolidTex(Color.white);

            // 简单的像素风格小人：头部 + 身体
            float headSize = size * 0.4f;
            float bodyWidth = size * 0.6f;
            float bodyHeight = size * 0.5f;

            Color originalColor = GUI.color;
            // 头部
            GUI.color = color;
            GUI.DrawTexture(new Rect(x - headSize / 2f, y - size / 2f, headSize, headSize), _unitWhiteTex);

            // 身体
            GUI.color = new Color(color.r * 0.8f, color.g * 0.8f, color.b * 0.8f, 1f);
            GUI.DrawTexture(new Rect(x - bodyWidth / 2f, y - size / 2f + headSize, bodyWidth, bodyHeight), _unitWhiteTex);

            // 如果是主人，绘制光环
            if (isOwner)
            {
                GUI.color = new Color(1f, 0.85f, 0.3f, 0.5f);
                GUI.DrawTexture(new Rect(x - size / 2f - 4f, y - size / 2f - 4f, size + 8f, size + 8f), _unitWhiteTex);
            }
            GUI.color = originalColor;
        }

        /// <summary>根据境界获取颜色</summary>
        private Color GetTierColor(int tier)
        {
            if (tier >= 13) return new Color(1f, 0.5f, 1f);      // 真神 - 紫色
            if (tier >= 12) return new Color(1f, 0.7f, 0.3f);      // 真神级 - 橙色
            if (tier >= 10) return new Color(0.8f, 0.3f, 0.3f);    // 登神级 - 红色
            if (tier >= 7) return new Color(0.3f, 0.6f, 1f);       // 具象者 - 蓝色
            if (tier >= 4) return new Color(0.3f, 1f, 0.6f);       // 突变者 - 绿色
            return new Color(0.7f, 0.7f, 0.7f);                      // 低阶 - 灰色
        }
        #endregion
    }
}


