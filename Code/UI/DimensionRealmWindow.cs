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
    /// 宏观维度空间全屏 UI（v0.59.4 星海星盘版）。
    /// 深紫星海底 + 金色星盘；左侧菱形导航（概览/成员/功能）、左下信息卡、右下圆形功能键。
    /// 单位在空间中显示为发光星点；星盘装饰全部程序化绘制，不依赖新贴图。
    /// </summary>
    public partial class DimensionRealmWindow
    {
        #region 静态实例
        private static DimensionRealmWindow _instance;
        public static DimensionRealmWindow Instance => _instance ?? (_instance = new DimensionRealmWindow());
        #endregion

        #region 实例变量
        private bool _visible;
        private float _lastOnGuiErrorTime = -10f;   // v0.26.76：异常日志节流
        private Actor _selectedActor;
        private long _selectedInhabitantId = -1;
        private Vector2 _leftScrollPosition;   // 左侧面板滚动（三页共用）

        // 像素宇宙背景
        private Texture2D _cosmosBgTex;
        private float _starAnimationTime = 0f;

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
            Instance._selectedActor = actor;
            Instance._visible = true;
            Instance._leftScrollPosition = Vector2.zero;
            Instance.InitTextures();
            Instance.GenerateCosmosBackground();
        }

        public static void Hide()
        {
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
            InitCosmosTextures();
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

            // 深空背景渐变（星海紫黑：上偏紫、下近黑）
            for (int y = 0; y < height; y++)
            {
                float t = (float)y / height;
                byte r = (byte)(Mathf.Lerp(0.018f, 0.095f, t) * 255f);
                byte g = (byte)(Mathf.Lerp(0.012f, 0.055f, t) * 255f);
                byte b = (byte)(Mathf.Lerp(0.048f, 0.180f, t) * 255f);
                int row = y * width;
                for (int x = 0; x < width; x++)
                {
                    px[row + x] = new Color32(r, g, b, 255);
                }
            }

            // 添加像素星星（不同大小和亮度，少量金色星）
            System.Random rand = new System.Random(42);
            const int starCount = 420;
            for (int i = 0; i < starCount; i++)
            {
                int x = rand.Next(0, width);
                int y = rand.Next(0, height);
                float brightness = (float)rand.NextDouble() * 0.8f + 0.2f;
                int size = rand.Next(1, 3);
                byte sb = (byte)(brightness * 255f);
                byte sb2 = (byte)(Mathf.Min(1f, brightness + 0.2f) * 255f);
                bool gold = (i % 7) == 0;
                Color32 sc = gold
                    ? new Color32(sb, (byte)(Mathf.Min(1f, brightness * 0.92f) * 255f), (byte)(brightness * 0.55f * 255f), 255)
                    : new Color32(sb, sb, sb2, 255);

                for (int dy = 0; dy < size; dy++)
                {
                    for (int dx = 0; dx < size; dx++)
                    {
                        int pxx = x + dx;
                        int pyy = y + dy;
                        if (pxx >= 0 && pxx < width && pyy >= 0 && pyy < height)
                            px[pyy * width + pxx] = sc;
                    }
                }
            }

            // 添加像素星云（紫罗兰为主，少量青蓝）
            Color[] nebulaColors = new Color[]
            {
                new Color(0.42f, 0.18f, 0.62f, 0.18f),  // 紫罗兰
                new Color(0.16f, 0.24f, 0.55f, 0.15f),  // 深蓝
                new Color(0.45f, 0.16f, 0.40f, 0.14f),  // 品红
                new Color(0.14f, 0.34f, 0.40f, 0.13f),  // 青
            };

            const int nebulaCount = 10;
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
            _cosmosBgTex.filterMode = FilterMode.Bilinear;   // v0.59.4：整幅拉伸后双线性更柔和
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

            // v0.59.4：星海版式固定字号（与参考图一致），不叠加模组字体倍率
            bool oldSuppress = DSGUISkinHelper.SuppressFontScale;
            DSGUISkinHelper.SuppressFontScale = true;
            try
            {
                // 背景画布（星图）：唯一保留绝对坐标的部分——它铺满整屏，不是排版
                // v0.47.5：只在 Repaint 事件推进动画时间。原来每个 GUI 事件（Layout/Repaint/鼠标移动…）都加一次
                // Time.deltaTime，同一帧加 2~6 次 → 星光动画速度随事件数漂移。
                if (Event.current.type == EventType.Repaint) _starAnimationTime += Time.deltaTime;
                DrawCosmosBackground();

                // 内容层：顶部徽记 + 左侧导航 + 面板 + 星盘 + 信息卡 + 圆形功能键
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
            finally
            {
                DSGUISkinHelper.SuppressFontScale = oldSuppress;
            }
        }

        /// <summary>绘制像素宇宙背景</summary>
        private void DrawCosmosBackground()
        {
            if (_cosmosBgTex == null) return;

            // v0.59.4：整幅拉伸而不是平铺——平铺会让竖向渐变每 512px 出现一道亮暗接缝
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _cosmosBgTex, ScaleMode.StretchToFill, true);

            // 绘制闪烁的星星（动画效果）
            DrawTwinklingStars();

            // v0.59.4：大面积紫/金柔光，营造星海纵深（只在 Repaint 画）
            if (Event.current.type == EventType.Repaint && _glowTex != null)
            {
                float gw = Mathf.Max(Screen.width, Screen.height) * 1.1f;
                float px = Screen.width * (0.30f + 0.03f * Mathf.Sin(_starAnimationTime * 0.2f));
                float py = Screen.height * 0.62f;
                DrawTint(new Rect(px - gw * 0.5f, py - gw * 0.5f, gw, gw), _glowTex,
                    new Color(0.38f, 0.18f, 0.68f, 0.20f));
                float gx = Screen.width * 0.82f;
                float gy = Screen.height * 0.24f;
                DrawTint(new Rect(gx - gw * 0.35f, gy - gw * 0.35f, gw * 0.7f, gw * 0.7f), _glowTex,
                    new Color(0.95f, 0.72f, 0.35f, 0.10f));
            }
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
            if (_cosWhiteTex == null) InitCosmosTextures();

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
                GUI.DrawTexture(new Rect(s.X, s.Y, s.Size, s.Size), _cosWhiteTex);
            }
            GUI.color = originalColor;
        }
        #endregion

    }
}
