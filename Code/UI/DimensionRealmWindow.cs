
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
    /// 维度空间 v2 窗口：两级结构。
    /// Shift+B 打开「世界主维度空间」星盘（世界无主、只承载次级空间）；
    /// 点选节点进入该空间详情页，操作页按阶段开放充能 / 升级 / 调配倍率 / 孕育能量生命。
    /// 节点主图标 = 空间主人主超能对应的维度空间图标（<see cref="DimensionIconCache"/>），
    /// 阶段（雏形 / 投影 / 固化）只用外环 / 光环 / 角标区分。
    /// </summary>
    public partial class DimensionRealmWindow
    {
    /// <summary>窗口内导航页：世界星盘 / 空间详情 / 空间操作。</summary>
        private enum RealmPage
        {
            World = 0,
            Detail = 1,
            Actions = 2
        }

        #region 静态实例
        private static DimensionRealmWindow _instance;
        public static DimensionRealmWindow Instance => _instance ?? (_instance = new DimensionRealmWindow());
        #endregion

        #region 实例变量
        private bool _visible;
        private float _lastOnGuiErrorTime = -10f;

        private RealmPage _page = RealmPage.World;
        private long _selectedOwnerId = -1;
        private Actor _entryActor;
        private Vector2 _panelScroll;

        private Texture2D _cosmosBgTex;
        private float _starAnimationTime = 0f;

        private Rect _lastCanvasRect;
        private readonly List<Rect> _nodeLabelRects = new List<Rect>();
        private readonly List<Rect> _nodeHitRects = new List<Rect>();
        private readonly List<long> _nodeOwnerIds = new List<long>();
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
            Instance._entryActor = actor;
            Instance._visible = true;
            Instance._panelScroll = Vector2.zero;
            Instance.InitTextures();
            Instance.GenerateCosmosBackground();
            Instance.OpenForActor(actor);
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

        public static void CheckHotkey()
        {
            bool shiftPressed = Input.GetKey((KeyCode)304) || Input.GetKey((KeyCode)303);
            if (shiftPressed && Input.GetKeyDown((KeyCode)98))
            {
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
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DimensionRealmWindow", __safeEx); }
            return null;
        }
        #endregion

        #region 选中状态
        /// <summary>当前选中的次级空间；无选中或已崩解返回 null。</summary>
        private UnitDimensionSpace CurrentSpace()
        {
            return _selectedOwnerId > 0 ? DimensionRealmManager.GetSpace(_selectedOwnerId) : null;
        }

        private void SelectSpace(UnitDimensionSpace pSpace)
        {
            if (pSpace == null)
            {
                _selectedOwnerId = -1;
                _page = RealmPage.World;
                return;
            }
            _selectedOwnerId = pSpace.OwnerId;
            _panelScroll = Vector2.zero;
        }

        /// <summary>打开窗口时：若入口单位自身拥有 / 寄居某空间，直接落到该空间详情页。</summary>
        private void OpenForActor(Actor pActor)
        {
            _selectedOwnerId = -1;
            UnitDimensionSpace space = DimensionRealmManager.FindSpaceOfActor(pActor);
            if (space != null)
            {
                _selectedOwnerId = space.OwnerId;
                _page = RealmPage.Detail;
            }
            else
            {
                _page = RealmPage.World;
            }
        }

        /// <summary>「查看选中单位的空间」：定位当前选中单位所属空间并打开详情；没有则提示尚未开辟。</summary>
        private void ViewSelectedActorSpace()
        {
            Actor actor = GetSelectedActor();
            if (actor == null)
            {
                Notify(UILocalization.Get("dim_ui_no_stage"));
                return;
            }
            UnitDimensionSpace space = DimensionRealmManager.FindSpaceOfActor(actor);
            if (space == null)
            {
                Notify(UILocalization.Get("dim_ui_no_stage"));
                return;
            }
            SelectSpace(space);
            _page = RealmPage.Detail;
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

        private void GenerateCosmosBackground()
        {
            if (_cosmosBgTex != null) return;

            const int width = 512;
            const int height = 512;
            Color32[] px = new Color32[width * height];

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

            Color[] nebulaColors = new Color[]
            {
                new Color(0.42f, 0.18f, 0.62f, 0.18f),
                new Color(0.16f, 0.24f, 0.55f, 0.15f),
                new Color(0.45f, 0.16f, 0.40f, 0.14f),
                new Color(0.14f, 0.34f, 0.40f, 0.13f),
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
            _cosmosBgTex.filterMode = FilterMode.Bilinear;
            _cosmosBgTex.SetPixels32(px);
            _cosmosBgTex.Apply();
            DSDebug.Verbose("[维度空间] 像素宇宙背景生成完成");
        }
        #endregion

        #region 主绘制
        public void OnGUI()
        {
            DSUIScroll.CloseAll();
            if (!_visible) return;

            // 选中空间可能已在年度结算中崩解 / 承继，回落清洗。
    if (_selectedOwnerId > 0 && DimensionRealmManager.GetSpace(_selectedOwnerId) == null)
                _selectedOwnerId = -1;
            if (CurrentSpace() == null && _page != RealmPage.World) _page = RealmPage.World;

            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
            {
                Hide();
                Event.current.Use();
                return;
            }

            bool oldSuppress = DSGUISkinHelper.SuppressFontScale;
            DSGUISkinHelper.SuppressFontScale = true;
            try
            {
                if (Event.current.type == EventType.Repaint) _starAnimationTime += Time.deltaTime;
                DrawCosmosBackground();

                DrawFlowUI();

                InputBlocker.ReportWindowRect(new Rect(0f, 0f, Screen.width, Screen.height));
            }
            catch (System.Exception e)
            {
                DSUIScroll.CloseAll();
                if (Time.realtimeSinceStartup - _lastOnGuiErrorTime > 5f)
                {
                    _lastOnGuiErrorTime = Time.realtimeSinceStartup;
                    Code.Core.Safe.Report("DimensionRealmWindow", e);
                }
            }
            finally
            {
                DSGUISkinHelper.SuppressFontScale = oldSuppress;
            }
        }

        private void DrawCosmosBackground()
        {
            if (_cosmosBgTex == null) return;

            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _cosmosBgTex, ScaleMode.StretchToFill, true);

            DrawTwinklingStars();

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
