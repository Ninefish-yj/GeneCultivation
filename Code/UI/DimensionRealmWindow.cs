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

        // 样式懒加载缓存（指南铁律：OnGUI 内禁止每帧 new GUIStyle；带纹理/透明背景的必须窗口级缓存，禁止共享池）
        private GUIStyle _closeBtnStyle;
        private float _closeStyleScale = -1f;   // v0.26.48：按钮字号对应的字体倍率
        private GUIStyle _spaceBoundStyle;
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

        /// <summary>生成像素宇宙空间背景</summary>
        private void GenerateCosmosBackground()
        {
            if (_cosmosBgTex != null) return;

            int width = 512;
            int height = 512;
            _cosmosBgTex = new Texture2D(width, height);
            _cosmosBgTex.filterMode = FilterMode.Point;  // 像素风格

            // 深空背景渐变（深蓝色到黑色）
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float t = (float)y / height;
                    float r = Mathf.Lerp(0.02f, 0.08f, t);
                    float g = Mathf.Lerp(0.02f, 0.06f, t);
                    float b = Mathf.Lerp(0.08f, 0.15f, t);
                    _cosmosBgTex.SetPixel(x, y, new Color(r, g, b, 1f));
                }
            }

            // 添加像素星星（不同大小和亮度）
            System.Random rand = new System.Random(42);
            int starCount = 300;
            for (int i = 0; i < starCount; i++)
            {
                int x = rand.Next(0, width);
                int y = rand.Next(0, height);
                float brightness = (float)rand.NextDouble() * 0.8f + 0.2f;
                int size = rand.Next(1, 3);

                Color starColor = new Color(brightness, brightness, Mathf.Min(1f, brightness + 0.2f), 1f);

                // 绘制像素星星
                for (int dy = 0; dy < size; dy++)
                {
                    for (int dx = 0; dx < size; dx++)
                    {
                        int px = x + dx;
                        int py = y + dy;
                        if (px >= 0 && px < width && py >= 0 && py < height)
                        {
                            _cosmosBgTex.SetPixel(px, py, starColor);
                        }
                    }
                }
            }

            // 添加像素星云（不同颜色的像素云）
            int nebulaCount = 8;
            Color[] nebulaColors = new Color[]
            {
                new Color(0.3f, 0.1f, 0.5f, 0.15f),  // 紫色
                new Color(0.1f, 0.3f, 0.5f, 0.15f),  // 蓝色
                new Color(0.5f, 0.2f, 0.3f, 0.12f),  // 粉色
                new Color(0.2f, 0.4f, 0.3f, 0.12f),  // 青色
            };

            for (int i = 0; i < nebulaCount; i++)
            {
                int cx = rand.Next(50, width - 50);
                int cy = rand.Next(50, height - 50);
                int radius = rand.Next(30, 80);
                Color nebulaColor = nebulaColors[i % nebulaColors.Length];

                for (int y = -radius; y <= radius; y++)
                {
                    for (int x = -radius; x <= radius; x++)
                    {
                        float dist = Mathf.Sqrt(x * x + y * y);
                        if (dist < radius)
                        {
                            float alpha = (1f - dist / radius) * nebulaColor.a;
                            int px = cx + x;
                            int py = cy + y;
                            if (px >= 0 && px < width && py >= 0 && py < height)
                            {
                                Color existing = _cosmosBgTex.GetPixel(px, py);
                                Color blended = Color.Lerp(existing, nebulaColor, alpha);
                                _cosmosBgTex.SetPixel(px, py, blended);
                            }
                        }
                    }
                }
            }

            _cosmosBgTex.Apply();
            DSDebug.Verbose("[维度空间] 像素宇宙背景生成完成");
        }
        #endregion

        #region 主绘制
        public void OnGUI()
        {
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
                _starAnimationTime += Time.deltaTime;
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
                float closeBtn = Mathf.Max(38f, Code.Core.GeneCultivationConfig.ScaleFont(20) + 16f);
                GUI.color = new Color(0.9f, 0.3f, 0.3f);
                if (GUI.Button(new Rect(Screen.width - closeBtn - 12f, 10f, closeBtn, closeBtn), "×", _closeBtnStyle)) { Hide(); }
                GUI.color = Color.white;

                // v0.26.43：内容层全部流式布局（零绝对坐标）
                DrawFlowUI();

                InputBlocker.ReportWindowRect(new Rect(0f, 0f, Screen.width, Screen.height));
            }
            catch (System.Exception e)
            {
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
        private void DrawTwinklingStars()
        {
            if (_starTex == null) _starTex = CreateSolidTex(Color.white);

            System.Random rand = new System.Random(123);
            int starCount = 50;
            Color originalColor = GUI.color;
            for (int i = 0; i < starCount; i++)
            {
                float x = rand.Next(0, (int)Screen.width);
                float y = rand.Next(0, (int)Screen.height);
                float phase = (float)rand.NextDouble() * Mathf.PI * 2;
                float brightness = 0.5f + 0.5f * Mathf.Sin(_starAnimationTime * 2f + phase);
                int size = rand.Next(2, 5);

                GUI.color = new Color(brightness, brightness, Mathf.Min(1f, brightness + 0.3f), brightness * 0.8f);
                GUI.DrawTexture(new Rect(x, y, size, size), _starTex);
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

        /// <summary>整窗流式：左栏 / 中央画布 / 右栏 横排，底部状态栏；只有星图背景与关闭按钮是绝对坐标</summary>
        private void DrawFlowUI()
        {
            float sideW = Mathf.Clamp(Screen.width * 0.22f, 240f, 340f);

            GUILayout.BeginArea(new Rect(8f, 8f, Screen.width - 16f, Screen.height - 16f));
            GUILayout.BeginVertical();
            GUILayout.BeginHorizontal();
            DrawLeftFlow(sideW);
            DrawCenterFlow();
            DrawRightFlow(sideW);
            GUILayout.EndHorizontal();
            GUILayout.Space(6f);
            DrawBottomFlow();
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
            string ownerName = DimensionRealmManager.GetOwnerName();
            GUILayout.Label(string.Format(UILocalization.Get("dim_window_owner"),
                string.IsNullOrEmpty(ownerName) ? UILocalization.Get("dim_window_owner_none") : ownerName),
                DSGUIStylePool.Label(13, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            GUILayout.Space(6f);

            _leftScrollPosition = GUILayout.BeginScrollView(_leftScrollPosition, GUI.skin.box,
                GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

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
					if (GUILayout.Button(row, DSGUIStylePool.Label(13, FontStyle.Normal, true), GUILayout.ExpandWidth(true)))
					{
						_selectedActor = actor;
						_selectedInhabitantId = -1;
					}
					GUI.color = Color.white;
					// v0.26.73：每行直接「进入」——不用先去底部按按钮
					if (GUILayout.Button(UILocalization.Get("dim_window_enter_row"), DSGUIStylePool.Label(12, FontStyle.Bold, true, TextAnchor.MiddleCenter), GUILayout.Width(56f), GUILayout.ExpandWidth(false)))
					{
						_selectedActor = actor;
						_selectedInhabitantId = -1;
						try { DimensionRealmManager.ToggleDimension(actor); } catch (Exception) { }
					}
					GUILayout.EndHorizontal();
                }
            }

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
                    if (GUILayout.Button(row, DSGUIStylePool.Label(13, FontStyle.Normal, true), GUILayout.ExpandWidth(true)))
                    {
                        _selectedInhabitantId = inhabitant.ActorId;
                        _selectedActor = SystemManagerExtensions.FindActorById(inhabitant.ActorId);
                    }
                    GUI.color = Color.white;
                }
            }
            GUILayout.EndScrollView();
            GUILayout.EndVertical();
        }

        /// <summary>中央：空间画布到流式布局里取一块矩形，单位仍按空间坐标画（画布保留坐标，但不是屏幕绝对坐标）</summary>
        private void DrawCenterFlow()
        {
            GUILayout.BeginVertical(GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            Rect canvas = GUILayoutUtility.GetRect(10f, 10f, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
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

            _rightScrollPosition = GUILayout.BeginScrollView(_rightScrollPosition, GUI.skin.box,
                GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

            DrawFunctionCardFlow(UILocalization.Get("dimension_cultivation_room"),
                UILocalization.Get("dim_window_cultivation_buff"),
                _selectedActor != null && DimensionRealmManager.IsInDimension(_selectedActor), null);

            DrawFunctionCardFlow(UILocalization.Get("dim_window_turbulence_field"),
                UILocalization.Get("dim_window_turbulence_desc"),
                _selectedActor != null && DimensionRealmManager.IsInDimension(_selectedActor), null);

            DrawFunctionCardFlow(UILocalization.Get("dim_window_divine_scan"),
                UILocalization.Get("dim_window_divine_scan_desc"), true, null);

            GUILayout.Space(4f);
            DrawFunctionCardFlow(UILocalization.Get("dim_window_upgrade"),
                string.Format(UILocalization.Get("dim_window_upgrade_desc"), DimensionRealmManager.GetRealmLevel()), false,
                () => { if (_selectedActor != null) { DimensionRealmManager.UpgradeRealm(_selectedActor); } });

            DrawFunctionCardFlow(UILocalization.Get("dim_window_charge"),
                string.Format(UILocalization.Get("dim_window_charge_desc"),
                    _selectedActor != null ? CultivationData.GetEnergy(_selectedActor).ToString("F0") : "0"), false,
                () => { if (_selectedActor != null) { DimensionRealmManager.ChargeEnergy(_selectedActor); } });

            int tier = _selectedActor != null ? CultivationData.GetRealmTier(_selectedActor) : 0;
            if (tier >= 13)
            {
                DrawFunctionCardFlow(UILocalization.Get("dim_window_create_life"),
                    UILocalization.Get("dim_window_create_life_desc"), false,
                    () => { if (_selectedActor != null) { DimensionRealmManager.CreateEnergyLifeform(_selectedActor); } });
            }

            if (_selectedActor != null && !DimensionRealmManager.IsOwner(_selectedActor))
            {
                DrawFunctionCardFlow(UILocalization.Get("dim_window_ban_inhabitant"),
                    UILocalization.Get("dim_window_ban_inhabitant_desc"), false,
                    () => { if (_selectedActor != null) { DimensionRealmManager.BanSelectedInhabitant(_selectedActor.getID()); } });
            }

            DrawFunctionCardFlow(UILocalization.Get("dim_window_bonus_tune"),
                string.Format(UILocalization.Get("dim_window_bonus_tune_desc"), DimensionRealmManager.GetCultivationBonus()), false,
                () => { DimensionRealmManager.CycleCultivationBonus(); });

            GUILayout.EndScrollView();
            GUILayout.EndVertical();
        }

        /// <summary>流式功能卡：标题 + 说明 + 激活标记 + 执行按钮，高度随文字自动增长</summary>
        private void DrawFunctionCardFlow(string pTitle, string pDesc, bool pIsActive, Action pOnClick, bool pPassive = false)
        {
            GUILayout.BeginVertical(GUI.skin.box, GUILayout.ExpandWidth(true));
            GUILayout.Label(pTitle, DSGUIStylePool.Label(14, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
            GUILayout.Label(pDesc, DSGUIStylePool.Label(12, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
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
                if (GUILayout.Button(UILocalization.Get("dim_window_execute"),
                    DSGUIStylePool.Label(13, FontStyle.Bold, true, TextAnchor.MiddleCenter), GUILayout.ExpandWidth(true)))
                {
                    try { pOnClick(); }
                    catch (Exception ex) { Code.Core.DSDebug.Warning("[维度空间] 功能执行异常: " + ex.Message); }
                }
            }
            GUILayout.Space(4f);
            GUILayout.EndVertical();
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

            bool inDimension = DimensionWorldManager.IsInDimensionWorld;
            string btnText = inDimension
                ? UILocalization.Get("dim_window_exit_space")
                : (_selectedActor != null ? UILocalization.Get("dim_window_enter_space") : UILocalization.Get("dim_window_please_select"));
            if (inDimension || _selectedActor != null)
            {
                if (GUILayout.Button(btnText, DSGUIStylePool.Button(15, FontStyle.Bold),
                    GUILayout.Width(220f), GUILayout.ExpandHeight(false)))
                {
                    DimensionRealmManager.ToggleDimension(_selectedActor);
                }
            }
            else
            {
                GUI.color = new Color(0.5f, 0.55f, 0.65f);
                GUILayout.Label(btnText, DSGUIStylePool.Label(15, FontStyle.Bold, true, TextAnchor.MiddleCenter),
                    GUILayout.Width(220f));
                GUI.color = Color.white;
            }
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
        }

        /// <summary>空间画布：单位按空间坐标映射到给定矩形（矩形由流式布局给出）</summary>
        private void DrawSpaceCanvas(Rect pCanvas)
        {
            if (_spaceBoundStyle == null)
            {
                _spaceBoundStyle = new GUIStyle(GUI.skin.box);
                _spaceBoundStyle.normal.background = null;
            }
            GUI.Box(pCanvas, "", _spaceBoundStyle);

            float realmSize = Mathf.Max(1f, DimensionRealmManager.GetRealmSize());
            foreach (var inhabitant in DimensionRealmManager.GetAllInhabitants())
            {
                float screenX = pCanvas.x + (inhabitant.X / realmSize) * pCanvas.width;
                float screenY = pCanvas.y + (inhabitant.Y / realmSize) * pCanvas.height;
                float unitSize = 20f + inhabitant.RealmTier * 1.5f;
                Color unitColor = GetTierColor(inhabitant.RealmTier);
                if (inhabitant.IsOwner) unitColor = new Color(1f, 0.85f, 0.3f);

                DrawPixelUnit(screenX, screenY, unitSize, unitColor, inhabitant.IsOwner);

                GUI.color = Color.white;
                GUI.Label(new Rect(screenX - 60f, screenY + unitSize + 2f, 120f, 20f), inhabitant.ActorName,
                    DSGUIStylePool.Label(11, FontStyle.Normal, false, TextAnchor.MiddleCenter));
                if (GUI.Button(new Rect(screenX - unitSize / 2f, screenY - unitSize / 2f, unitSize, unitSize + 20f), "", GUIStyle.none))
                {
                    _selectedInhabitantId = inhabitant.ActorId;
                    _selectedActor = SystemManagerExtensions.FindActorById(inhabitant.ActorId);
                }
            }

            if (DimensionRealmManager.GetInhabitantCount() == 0)
            {
                GUI.color = new Color(0.7f, 0.8f, 0.9f);
                GUI.Label(new Rect(pCanvas.x, pCanvas.y + pCanvas.height / 2f - 30f, pCanvas.width, 60f),
                    UILocalization.Get("dim_window_no_units"),
                    DSGUIStylePool.Label(16, FontStyle.Normal, true, TextAnchor.MiddleCenter));
                GUI.color = Color.white;
            }
        }

        #endregion

        private void DrawPixelUnit(float x, float y, float size, Color color, bool isOwner)
        {
            // 简单的像素风格小人：头部 + 身体
            float headSize = size * 0.4f;
            float bodyWidth = size * 0.6f;
            float bodyHeight = size * 0.5f;

            // 头部
            Texture2D headTex = CreateSolidTex(color);
            GUI.DrawTexture(new Rect(x - headSize / 2f, y - size / 2f, headSize, headSize), headTex);

            // 身体
            Texture2D bodyTex = CreateSolidTex(new Color(color.r * 0.8f, color.g * 0.8f, color.b * 0.8f, 1f));
            GUI.DrawTexture(new Rect(x - bodyWidth / 2f, y - size / 2f + headSize, bodyWidth, bodyHeight), bodyTex);

            // 如果是主人，绘制光环
            if (isOwner)
            {
                Texture2D haloTex = CreateSolidTex(new Color(1f, 0.85f, 0.3f, 0.5f));
                GUI.DrawTexture(new Rect(x - size / 2f - 4f, y - size / 2f - 4f, size + 8f, size + 8f), haloTex);
            }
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


