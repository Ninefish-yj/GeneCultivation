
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

        public static void Register(AbilityCodexPanel panel, DebugPanel debugPanel = null)
        {
            if (_initialized) return;
            _panelRef = panel;
            _debugPanelRef = debugPanel;

            try
            {
                Sprite tabIcon = TryLoadSprite("ui/ds_tab_icon", "ui/iconBook");
            Sprite openIcon = TryLoadSprite("ui/iconGeneGraph", "ui/ds_open_library", "ui/iconBook");
            Sprite debugIcon = null;
            try { debugIcon = SpriteTextureLoader.getSprite("ui/icons/iconOptions"); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            if (debugIcon == null) debugIcon = TryLoadSprite("ui/iconBook");
                Sprite dimSpaceIcon = TryLoadSprite("ui/ds_dimension_space", "ui/iconBook");
                Sprite rankIcon = TryLoadSprite("ui/ds_rank_icon", "ui/iconBook");
                Sprite pactIcon = TryLoadSprite("ui/ds_codex_icon", "ui/iconBook");
                Sprite fxGalleryIcon = TryLoadSprite("ui/ds_fx_gallery", "ui/ds_tab_icon", "ui/iconBook");

                _tab = TabManager.CreateTab(
                    TAB_ID,
                    "ds_power_tab_title",
                    "ds_power_tab_description",
                    tabIcon,
                    "ds_power_tab_hotkey"
                );

                if (_tab == null)
                {
                    DSDebug.Warning("[GeneCultivation] TabManager.CreateTab返回null，神力栏tab注册失败。id=" + TAB_ID);
                    return;
                }

                DSDebug.Verbose("TabManager.CreateTab成功，tab=" + _tab.GetType().Name);

                _tab.SetLayout(new List<string> { "tools" });
                DSDebug.Verbose("SetLayout成功");

                PowerButton openPanelBtn = PowerButtonCreator.CreateSimpleButton(
                    "ds_open_library",
                    () => TogglePanel(),
                    openIcon
                );
                SetPowerButtonTooltip(openPanelBtn, UILocalization.Get("tab_open_codex"), "Open Ability Codex Panel");
                _tab.AddPowerButton("tools", openPanelBtn);
                DSDebug.Verbose("添加打开图鉴面板按钮成功");

                PowerButton debugPanelBtn = PowerButtonCreator.CreateSimpleButton(
                    "ds_open_debug_panel",
                    () => ToggleDebugPanel(),
                    debugIcon
                );
                SetPowerButtonTooltip(debugPanelBtn, UILocalization.Get("tab_open_debug"), "Open Debug Panel");
                _tab.AddPowerButton("tools", debugPanelBtn);
                DSDebug.Verbose("添加调试面板按钮成功");

                PowerButton dimSpaceBtn = PowerButtonCreator.CreateSimpleButton(
                    "ds_open_dimension_space",
                    () => ToggleDimensionSpace(),
                    dimSpaceIcon
                );
                SetPowerButtonTooltip(dimSpaceBtn, UILocalization.Get("tab_open_dimension"), "Open Dimension Space [Shift+B]");
                _tab.AddPowerButton("tools", dimSpaceBtn);
                DSDebug.Verbose("添加维度空间按钮成功");

                PowerButton rankBtn = PowerButtonCreator.CreateSimpleButton(
                    "ds_open_rank",
                    () => ToggleRankWindow(),
                    rankIcon
                );
                SetPowerButtonTooltip(rankBtn, UILocalization.Get("ds_open_rank"), "Open Superpower Leaderboard");
                _tab.AddPowerButton("tools", rankBtn);
                DSDebug.Verbose("添加排行榜按钮成功");

                PowerButton pactBtn = PowerButtonCreator.CreateSimpleButton(
                    "ds_open_pact",
                    () => TogglePactWindow(),
                    pactIcon
                );
                SetPowerButtonTooltip(pactBtn, UILocalization.Get("ds_open_pact"), "Open Superpower Pact [Shift+P]");
                _tab.AddPowerButton("tools", pactBtn);
                DSDebug.Verbose("添加超能协定按钮成功");

                PowerButton fxGalleryBtn = PowerButtonCreator.CreateSimpleButton(
                    "ds_open_fx_gallery",
                    () => ToggleFxGallery(),
                    fxGalleryIcon
                );
                SetPowerButtonTooltip(fxGalleryBtn, UILocalization.Get("ds_open_fx_gallery"), "Open FX Gallery [Shift+G]");
                _tab.AddPowerButton("tools", fxGalleryBtn);
                DSDebug.Verbose("添加特效图库按钮成功");



                _tab.UpdateLayout();

                _initialized = true;
                DSDebug.Verbose("神力栏tab注册成功（NML TabManager）: " + TAB_ID + "，按钮已添加，UpdateLayout已调用");
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 神力栏tab注册异常: " + e.Message + "\n" + e.StackTrace);
            }
        }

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

        private static void SetPowerButtonTooltip(PowerButton button, string zhText, string enText)
        {
            if (button == null || button.gameObject == null) return;
            try
            {
                string tipText = UILocalization.CurrentLanguage == "en" ? enText : zhText;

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




