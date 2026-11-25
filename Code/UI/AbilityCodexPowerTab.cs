// ============================================================

using System.Collections.Generic;
using Code.Core;
using Code.Data;
using NeoModLoader.General;
using NeoModLoader.General.UI.Tab;
using UnityEngine;

namespace Code.UI
{
    public static class AbilityCodexPowerTab
    {
        private const string TAB_ID = "ds_divine_library_tab";
        private static bool _initialized = false;
        private static PowersTab _tab;
        private static AbilityCodexPanel _panelRef;
        private static DebugPanel _debugPanelRef;

        /// <summary>注册神力栏tab（在ModClass.OnModLoad中调用）</summary>
        public static void Register(AbilityCodexPanel panel, DebugPanel debugPanel = null)
        {
            if (_initialized) return;
            _panelRef = panel;
            _debugPanelRef = debugPanel;

            try
            {
                // 加载自定义图标（现代超能风格）
                Sprite tabIcon = TryLoadSprite("ui/ds_tab_icon", "ui/iconBook");
                // v0.28.16：超能图鉴按钮改用基因图谱图标（iconGeneGraph）
            Sprite openIcon = TryLoadSprite("ui/iconGeneGraph", "ui/ds_open_library", "ui/iconBook");
            // v0.28.15：调试面板改用原版游戏的设置图标（ui/icons/iconOptions），加载失败才回退自制图标
            Sprite debugIcon = null;
            try { debugIcon = SpriteTextureLoader.getSprite("ui/icons/iconOptions"); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            if (debugIcon == null) debugIcon = TryLoadSprite("ui/iconBook");   // v0.28.40：不再依赖已删除的自制图标
                Sprite dimSpaceIcon = TryLoadSprite("ui/ds_dimension_space", "ui/iconBook");
                Sprite rankIcon = TryLoadSprite("ui/ds_rank_icon", "ui/iconBook");
                Sprite pactIcon = TryLoadSprite("ui/ds_codex_icon", "ui/iconBook");
                // v0.59.43：特效图库入口（原来只有 Shift+G，手机上没法按）
                Sprite fxGalleryIcon = TryLoadSprite("ui/ds_fx_gallery", "ui/ds_tab_icon", "ui/iconBook");

                // NML封装API创建tab（第2、3参数是本地化key，不是直接文字）
                // 第5参数为tooltip底部灰字本地化key（不传会使用默认hotkey_tip_tab_other，显示"热键: [Tab]"误导玩家）
                _tab = TabManager.CreateTab(
                    TAB_ID,
                    "ds_power_tab_title",        // 标题本地化key
                    "ds_power_tab_description",   // 描述本地化key
                    tabIcon,
                    "ds_power_tab_hotkey"         // 底部热键提示本地化key（显示真实热键[Shift+L]）
                );

                if (_tab == null)
                {
                    DSDebug.Warning("[GeneCultivation] TabManager.CreateTab返回null，神力栏tab注册失败。id=" + TAB_ID);
                    return;
                }

                DSDebug.Verbose("TabManager.CreateTab成功，tab=" + _tab.GetType().Name);

                // 设置布局分组
                _tab.SetLayout(new List<string> { "tools" });
                DSDebug.Verbose("SetLayout成功");

                // === tools组：打开面板（避免快捷键被其他模组冲突） ===
                PowerButton openPanelBtn = PowerButtonCreator.CreateSimpleButton(
                    "ds_open_library",
                    () => TogglePanel(),
                    openIcon
                );
                SetPowerButtonTooltip(openPanelBtn, UILocalization.Get("tab_open_codex"), "Open Ability Codex Panel");
                _tab.AddPowerButton("tools", openPanelBtn);
                DSDebug.Verbose("添加打开图鉴面板按钮成功");

                // 打开调试面板按钮（避免快捷键F3被其他模组冲突）
                PowerButton debugPanelBtn = PowerButtonCreator.CreateSimpleButton(
                    "ds_open_debug_panel",
                    () => ToggleDebugPanel(),
                    debugIcon
                );
                SetPowerButtonTooltip(debugPanelBtn, UILocalization.Get("tab_open_debug"), "Open Debug Panel");
                _tab.AddPowerButton("tools", debugPanelBtn);
                DSDebug.Verbose("添加调试面板按钮成功");

                // 维度空间按钮（宏观管控面板，12阶以上可用）
                PowerButton dimSpaceBtn = PowerButtonCreator.CreateSimpleButton(
                    "ds_open_dimension_space",
                    () => ToggleDimensionSpace(),
                    dimSpaceIcon
                );
                SetPowerButtonTooltip(dimSpaceBtn, UILocalization.Get("tab_open_dimension"), "Open Dimension Space [Shift+B]");
                _tab.AddPowerButton("tools", dimSpaceBtn);
                DSDebug.Verbose("添加维度空间按钮成功");

                // 排行榜按钮（v0.27.41：从法典「修者」页签抽出，独立窗口）
                PowerButton rankBtn = PowerButtonCreator.CreateSimpleButton(
                    "ds_open_rank",
                    () => ToggleRankWindow(),
                    rankIcon
                );
                SetPowerButtonTooltip(rankBtn, UILocalization.Get("ds_open_rank"), "Open Superpower Leaderboard");
                _tab.AddPowerButton("tools", rankBtn);
                DSDebug.Verbose("添加排行榜按钮成功");

                // 《超能协定》法典按钮（v0.27.44：独立于超能图鉴，Shift+P 同款切换；法典书图标）
                PowerButton pactBtn = PowerButtonCreator.CreateSimpleButton(
                    "ds_open_pact",
                    () => TogglePactWindow(),
                    pactIcon
                );
                SetPowerButtonTooltip(pactBtn, UILocalization.Get("ds_open_pact"), "Open Superpower Pact [Shift+P]");
                _tab.AddPowerButton("tools", pactBtn);
                DSDebug.Verbose("添加超能协定按钮成功");

                // 特效图库（v0.59.43）：图元库 + 超能演出实机预览，等同 Shift+G
                PowerButton fxGalleryBtn = PowerButtonCreator.CreateSimpleButton(
                    "ds_open_fx_gallery",
                    () => ToggleFxGallery(),
                    fxGalleryIcon
                );
                SetPowerButtonTooltip(fxGalleryBtn, UILocalization.Get("ds_open_fx_gallery"), "Open FX Gallery [Shift+G]");
                _tab.AddPowerButton("tools", fxGalleryBtn);
                DSDebug.Verbose("添加特效图库按钮成功");

                // 建筑放置按钮（已删除建筑系统）
                // try
                // {
                //     var allPowers = AssetManager.powers.list;
                //     foreach (var power in allPowers)
                //     {
                                //         {
                //             PowerButton buildBtn = PowerButtonCreator.CreateGodPowerButton(power.id, null);
                //             SetPowerButtonTooltip(buildBtn, power.id.Underscore(), power.id);
                //             _tab.AddPowerButton("tools", buildBtn);
                //             DSDebug.Verbose("添加建筑按钮: " + power.id);
                //         }
                //     }
                // }
                // catch (System.Exception ex)
                // {
                //     DSDebug.Warning("添加建筑按钮失败: " + ex.Message);
                // }

                // === actions组：快捷操作 ===

                // 更新布局
                _tab.UpdateLayout();

                _initialized = true;
                DSDebug.Verbose("神力栏tab注册成功（NML TabManager）: " + TAB_ID + "，按钮已添加，UpdateLayout已调用");
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 神力栏tab注册异常: " + e.Message + "\n" + e.StackTrace);
            }
        }

        /// <summary>切换超能图鉴面板显示</summary>
        private static void TogglePanel()
        {
            if (_panelRef == null) return;
            try
            {
                var field = typeof(AbilityCodexPanel).GetField("_visible",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (field != null)
                {
                    bool current = (bool)field.GetValue(_panelRef);
                    field.SetValue(_panelRef, !current);
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 切换面板异常: " + e.Message);
            }
        }

        /// <summary>
        /// 给PowerButton添加TipButton组件并设置悬停提示
        /// </summary>
        private static void SetPowerButtonTooltip(PowerButton button, string zhText, string enText)
        {
            if (button == null || button.gameObject == null) return;
            try
            {
                string tipText = UILocalization.CurrentLanguage == "en" ? enText : zhText;
                
                // 给PowerButton的GameObject添加TipButton组件（游戏原生提示组件）
                var tipButton = button.gameObject.GetComponent<TipButton>();
                if (tipButton == null)
                {
                    tipButton = button.gameObject.AddComponent<TipButton>();
                }
                
                if (tipButton != null)
                {
                    tipButton.textOnClick = tipText;
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Verbose("设置PowerButton悬停提示失败: " + e.Message);
            }
        }

        private static void ToggleRankWindow()
        {
            try
            {
                Code.UI.CultivationRankWindow.Toggle();
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 切换排行榜窗口异常: " + e.Message);
            }
        }

        /// <summary>切换《超能协定》法典窗口（v0.27.44，与 Shift+P 同入口）</summary>
        private static void TogglePactWindow()
        {
            try
            {
                Code.UI.PactCodexWindow.Toggle();
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 切换超能协定窗口异常: " + e.Message);
            }
        }

        /// <summary>切换特效图库窗口（v0.59.43，与 Shift+G 同入口；手机端只能靠这个按钮）</summary>
        private static void ToggleFxGallery()
        {
            try
            {
                Code.UI.FxGalleryWindow.Toggle();
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 切换特效图库窗口异常: " + e.Message);
            }
        }

        /// <summary>切换调试面板显示</summary>
        private static void ToggleDebugPanel()
        {
            if (_debugPanelRef == null) return;
            try
            {
                var field = typeof(DebugPanel).GetField("_visible",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (field != null)
                {
                    bool current = (bool)field.GetValue(_debugPanelRef);
                    field.SetValue(_debugPanelRef, !current);
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 切换调试面板异常: " + e.Message);
            }
        }


        private static void ToggleDimensionSpace()
        {
            try
            {
                // 直接打开维度空间（不需要12阶以上单位，在空间中可以选择单位）
                // 如果有选中单位，则自动选中该单位
                Actor selectedActor = null;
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
                            var getActorMethod = unitWindowType.GetMethod("GetActor",
                                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                            if (getActorMethod != null)
                            {
                                selectedActor = getActorMethod.Invoke(unitWindow, null) as Actor;
                            }
                        }
                    }
                }
                catch { }

                if (selectedActor != null && selectedActor.isAlive())
                {
                    DimensionRealmWindow.Toggle(selectedActor);
                }
                else
                {
                    DimensionRealmWindow.Toggle();
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 切换维度空间异常: " + e.Message);
            }
        }



        /// <summary>尝试加载Sprite，失败返回null</summary>
        private static Sprite TryLoadSprite(params string[] keys)
        {
            foreach (var key in keys)
            {
                if (string.IsNullOrEmpty(key)) continue;
                try
                {
                    Sprite sprite = SpriteTextureLoader.getSprite(key);
                    if (sprite != null) return sprite;
                }
                catch { }
            }
            return null;
        }
    }
}




