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
    public partial class DimensionRealmWindow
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

    }
}
