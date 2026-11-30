
using System;
using UnityEngine;
using Code.Core;
using Code.Realm.Genome;

namespace Code.UI
{
    public static class GeneEditorWindow
    {
        private static ScrollWindow _window;
        private static WindowMetaTab _geneticsTab;
        private static bool _prepared;

        public static void Ensure()
        {
            if (_prepared) return;
            _prepared = true;
            try
            {
                var m = HarmonyLib.AccessTools.Method(typeof(WindowPreloader), "getWindowPrefab");
                if (m == null) return;
                var prefab = m.Invoke(null, new object[] { "subspecies" }) as ScrollWindow;
                if (prefab == null) return;

                var inactiveHost = new GameObject("[GC]WindowHost", typeof(RectTransform));
                inactiveHost.SetActive(false);
                _window = UnityEngine.Object.Instantiate(prefab, inactiveHost.transform, false);
                UnityEngine.Object.Destroy(inactiveHost);
                _window.name = "GeneCultivation_GenesWindow";
                _window.screen_id = "GeneCultivation_Genes";

                var subspecies = _window.GetComponentsInChildren<SubspeciesWindow>(true);
                foreach (var c in subspecies) UnityEngine.Object.Destroy(c);
                var stats = _window.GetComponentsInChildren<StatsWindow>(true);
                foreach (var c in stats) UnityEngine.Object.Destroy(c);

                GeneEditorWindowBackground.Apply(_window);

                var tabs = _window.tabs.transform.FindAllRecursive<WindowMetaTab>();
                foreach (var tab in tabs)
                {
                    if (tab == null) continue;
                    if (tab.name == "Genetics")
                    {
                        _geneticsTab = tab;
                    }
                    else
                    {
                        try { tab.toggleActive(false); } catch { }
                    }
                }

                _window.gameObject.SetActive(false);
                _window.transform.SetParent(CanvasMain.instance.transformWindows, false);
                DSDebug.Verbose("[GeneCultivation][P3] 基因系统窗口克隆就绪 (Genetics页签: " + (_geneticsTab != null) + ")");
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation][P3] 基因系统窗口克隆失败: " + e.Message);
            }
        }

        public static void Show(Actor actor)
        {
            if (actor == null) return;
            Ensure();
            if (_window == null || _geneticsTab == null) return;
            try
            {
                if (!GenomeEditorSession.SetTarget(actor))
                {
                    DSDebug.Warning("[GeneCultivation][P3] 单位基因组构建失败（无染色体？）");
                }
                _window.gameObject.SetActive(true);
                _window.tabs.showTab(_geneticsTab);
                DSDebug.Verbose("[GeneCultivation][P3] 基因系统窗口打开: " + actor.getName());
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation][P3] 基因系统窗口打开异常: " + e.Message);
            }
        }

        public static void Hide()
        {
            GenomeEditorSession.EndSession();
            if (_window != null) _window.gameObject.SetActive(false);
        }

        public static bool IsVisible()
        {
            return _window != null && _window.gameObject.activeInHierarchy;
        }

        internal static bool IsOwned(ScrollWindow window)
        {
            return _window != null && window != null && _window == window;
        }
    }
}
