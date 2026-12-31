
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI
{
    public static class UnitGeneTab
    {
        public const string TabName = "DS_GeneTab";

        private static readonly FieldInfo TabsListField =
            AccessTools.Field(typeof(WindowMetaTabButtonsContainer), nameof(WindowMetaTabButtonsContainer._tabs));
        private static readonly FieldInfo WorldTipField =
            AccessTools.Field(typeof(WindowMetaTab), nameof(WindowMetaTab._worldtip_text));
        private static readonly FieldInfo ScrollWindowField =
            FindScrollWindowField();

        private static Sprite _geneTabIcon;

        private static FieldInfo FindScrollWindowField()
        {
            System.Type t = typeof(UnitWindow);
            while (t != null)
            {
                var f = t.GetField("scroll_window",
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.DeclaredOnly);
                if (f != null) return f;
                t = t.BaseType;
            }
            return null;
        }

        public static void Refresh(UnitWindow window)
        {
            try
            {
                if (window == null) return;
                Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] Refresh触发 actor=" +
                    (UnitWindowIntegration.GetUnitActor(window)?.getName() ?? "null");

                ScrollWindow scroll = GetScrollWindow(window);
                if (scroll == null || scroll.tabs == null)
                {
                    Code.Core.DSDebug.Verbose("[GeneCultivation][UnitGeneTab] scroll 或 tabs 未就绪，隐藏页签");
                    Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] scroll/tabs未就绪";
                    UnitGeneTabPanel.Hide();
                    return;
                }

                if (!ShouldShowEntry(window))
                {
                    Code.Core.DSDebug.Verbose("[GeneCultivation][UnitGeneTab] 无存活单位（ShouldShowEntry=false），隐藏页签");
                    Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] ShouldShowEntry=false";
                    HideTab(scroll);
                    return;
                }

                WindowMetaTab tab = EnsureTab(scroll, window);
                if (tab == null)
                {
                    Code.Core.DSDebug.Verbose("[GeneCultivation][UnitGeneTab] EnsureTab 返回 null（无可克隆页签源），静默");
                    Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] EnsureTab=null(无克隆源)";
                    return;
                }
                Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 页签就绪 onTab=" + (scroll.tabs.isActiveTab(tab) ? "Y" : "N");
                Code.Core.DSDebug.Verbose("[GeneCultivation][UnitGeneTab] 页签就绪: " + tab.name +
                    " actor=" + (UnitWindowIntegration.GetUnitActor(window)?.getName() ?? "null") +
                    " onTab=" + scroll.tabs.isActiveTab(tab));

                tab.gameObject.SetActive(true);
                SetTabVisible(tab, true);
                bool onTab = scroll.tabs.isActiveTab(tab);
                UnitGeneTabPanel.Ensure(window, tab, scroll);
                UnitGeneTabPanel.ShowForActor(UnitWindowIntegration.GetUnitActor(window), onTab);
            }
            catch (Exception ex)
            { Code.Core.Safe.Report("UnitGeneTab", ex); }
        }

        public static void ForceDefaultTab(UnitWindow window)
        {
            try
            {
                if (window == null) return;
                ScrollWindow scroll = GetScrollWindow(window);
                if (scroll?.tabs?.tab_default == null) return;
                WindowMetaTab tab = FindExistingTab(scroll);
                if (tab != null && scroll.tabs.isActiveTab(tab))
                    scroll.tabs.showTab(scroll.tabs.tab_default);
                UnitGeneTabPanel.Hide();
            }
            catch (Exception ex)
            { Code.Core.Safe.Report("UnitGeneTab", ex); }
        }


        private static bool ShouldShowEntry(UnitWindow window)
        {
            Actor actor = UnitWindowIntegration.GetUnitActor(window);
            return actor != null && actor.isAlive();
        }

        public static void ShowTab(UnitWindow window)
        {
            try
            {
                Actor actor = UnitWindowIntegration.GetUnitActor(window);
                if (actor == null || !actor.isAlive())
                {
                    GeneEditorWindow.Show(actor);
                    return;
                }
                ScrollWindow scroll = GetScrollWindow(window);
                if (scroll?.tabs == null)
                {
                    GeneEditorWindow.Show(actor);
                    return;
                }
                WindowMetaTab tab = EnsureTab(scroll, window);
                if (tab == null)
                {
                    GeneEditorWindow.Show(actor);
                    return;
                }
                tab.gameObject.SetActive(true);
                SetTabVisible(tab, true);
                Code.Realm.Genome.GenomeEditorSession.SetTarget(actor);
                scroll.tabs.showTab(tab);
                UnitGeneTabPanel.Ensure(window, tab, scroll);
                UnitGeneTabPanel.ShowForActor(actor, true);
                Code.Core.DSDebug.Verbose("[GeneCultivation][UnitGeneTab] 基因按钮 → 基因页签: " + tab.name);
            }
            catch (Exception ex)
            { Code.Core.Safe.Report("UnitGeneTab", ex); }
        }

        private static void HideTab(ScrollWindow scroll)
        {
            WindowMetaTab existing = FindExistingTab(scroll);
            if (existing != null) SetTabVisible(existing, false);
            UnitGeneTabPanel.Hide();
        }

        private static WindowMetaTab EnsureTab(ScrollWindow scroll, UnitWindow window)
        {
            WindowMetaTab existing = FindExistingTab(scroll);
            if (existing != null)
            {
                Reconfigure(existing, scroll, window);
                return existing;
            }

            WindowMetaTab source = FindCloneSource(scroll.tabs);
            if (source == null)
            {
                Code.Core.DSDebug.Verbose("[GeneCultivation][UnitGeneTab] 无克隆源页签（FindCloneSource=null）");
                return null;
            }
            Code.Core.DSDebug.Verbose("[GeneCultivation][UnitGeneTab] 克隆源页签: " + source.name);

            GameObject tabObj = UnityEngine.Object.Instantiate(source.gameObject, source.transform.parent);
            tabObj.name = TabName;
            tabObj.transform.SetAsLastSibling();
            try
            {
                var btnParent = tabObj.transform.parent;
                var layout = btnParent != null
                    ? btnParent.GetComponent<UnityEngine.UI.HorizontalOrVerticalLayoutGroup>()
                    : null;
                RectTransform srcRt = source.GetComponent<RectTransform>();
                RectTransform myRt = tabObj.GetComponent<RectTransform>();
                if (srcRt != null && myRt != null)
                {
                    Vector2 dir = new Vector2(srcRt.rect.width * 1.1f, 0f);
                    RectTransform sibRt = null;
                    foreach (WindowMetaTab t in scroll.tabs.GetComponentsInChildren<WindowMetaTab>(true))
                    {
                        if (t == null || t == source || t.gameObject == tabObj) continue;
                        if (!t.gameObject.activeSelf) continue;
                        sibRt = t.GetComponent<RectTransform>();
                        break;
                    }
                    if (sibRt != null)
                    {
                        Vector2 delta = sibRt.anchoredPosition - srcRt.anchoredPosition;
                        if (Mathf.Abs(delta.y) > Mathf.Abs(delta.x))
                            dir = new Vector2(0f, delta.y);
                        else if (Mathf.Abs(delta.x) > 0.5f)
                            dir = new Vector2(delta.x, 0f);
                    }
                    myRt.anchorMin = srcRt.anchorMin;
                    myRt.anchorMax = srcRt.anchorMax;
                    myRt.pivot = srcRt.pivot;
                    myRt.sizeDelta = srcRt.sizeDelta;
                    myRt.anchoredPosition = srcRt.anchoredPosition + dir;
                }
                if (layout != null)
                    UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(btnParent as RectTransform);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitGeneTab", __safeEx); }

            WindowMetaTab newTab = tabObj.GetComponent<WindowMetaTab>();
            if (newTab == null)
            {
                UnityEngine.Object.Destroy(tabObj);
                return null;
            }

            newTab.tab_elements.Clear();
            ResetTabAction(newTab, scroll, window);

            TipButton tip = newTab.GetComponent<TipButton>();
            if (tip != null)
            {
                tip.textOnClick = UILocalization.IsEnglishUI ? "Gene" : UILocalization.Get("unit_gene_tab");
                tip.textOnClickDescription = "gc_unit_gene_tab_desc";
                try
                {
                    if (!LocalizedTextManager.stringExists("gc_unit_gene_tab_desc"))
                    {
                        LocalizedTextManager.add("gc_unit_gene_tab_desc",
                            UILocalization.IsEnglishUI
                                ? "Gene cultivation overview"
                                : UILocalization.Get("unit_gene_tab_desc"),
                            false, "", false);
                    }
                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitGeneTab", __safeEx); }
                tip.text_description_2 = string.Empty;
            }

            ApplyWorldTip(newTab);
            ApplyGeneTabIcon(newTab);
            RegisterTab(scroll.tabs, newTab);
            return newTab;
        }

        internal static ScrollWindow GetScrollWindow(UnitWindow window)
        {
            if (window == null) return null;
            try
            {
                if (ScrollWindowField != null)
                {
                    var scroll = ScrollWindowField.GetValue(window) as ScrollWindow;
                    if (scroll != null)
                    {
                        Code.Core.DSDebug.Verbose("[GeneCultivation][UnitGeneTab] scroll_window 经字段反射取得");
                        return scroll;
                    }
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitGeneTab", __safeEx); }
            try
            {
                var prop = typeof(UnitWindow).GetProperty("scroll_window",
                    System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance);
                if (prop != null)
                {
                    var scroll = prop.GetValue(window, null) as ScrollWindow;
                    if (scroll != null)
                    {
                        Code.Core.DSDebug.Verbose("[GeneCultivation][UnitGeneTab] scroll_window 经属性反射取得");
                        return scroll;
                    }
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitGeneTab", __safeEx); }
            try
            {
                Component host = (Component)(object)window;
                var scroll = host.GetComponent<ScrollWindow>() ?? host.GetComponentInParent<ScrollWindow>();
                if (scroll != null)
                {
                    Code.Core.DSDebug.Verbose("[GeneCultivation][UnitGeneTab] scroll_window 经组件查找取得");
                    return scroll;
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitGeneTab", __safeEx); }
            Code.Core.DSDebug.Verbose("[GeneCultivation][UnitGeneTab] scroll_window 三种方式均未取得");
            return null;
        }

        private static WindowMetaTab FindExistingTab(ScrollWindow scroll)
        {
            if (scroll?.tabs == null) return null;
            foreach (WindowMetaTab t in scroll.tabs.GetComponentsInChildren<WindowMetaTab>(true))
            {
                if (t != null && t.name == TabName) return t;
            }
            return null;
        }

        private static void SetTabVisible(WindowMetaTab tab, bool show)
        {
            if (tab == null) return;
            Code.Core.Safe.Run("UnitGeneTab", () => { tab.toggleActive(show); });
            CanvasGroup cg = tab.GetComponent<CanvasGroup>();
            if (cg == null) return;
            cg.alpha = show ? 1f : 0f;
            cg.interactable = show;
            cg.blocksRaycasts = show;
        }

        private static WindowMetaTab FindCloneSource(WindowMetaTabButtonsContainer container)
        {
            WindowMetaTab[] all = container.GetComponentsInChildren<WindowMetaTab>(true);
            for (int i = 0; i < all.Length; i++)
            {
                string n = all[i]?.name ?? "";
                if (n.IndexOf("genealog", StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("equipment", StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("trait", StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("subspecies", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (all[i].gameObject.activeSelf && all[i].getState())
                        return all[i];
                }
            }
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i] != null && all[i].gameObject.activeSelf && all[i].getState())
                    return all[i];
            }
            return all.Length > 0 ? all[0] : null;
        }

        private static void ResetTabAction(WindowMetaTab tab, ScrollWindow scroll, UnitWindow window)
        {
            tab.tab_action = new WindowMetaTabEvent();
            tab.tab_action.AddListener(_ =>
            {
                try
                {
                    Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 页签点击→渲染";
                    Actor actor = UnitWindowIntegration.GetUnitActor(window);
                    if (actor != null && actor.isAlive())
                        Code.Realm.Genome.GenomeEditorSession.SetTarget(actor);
                    scroll.tabs.showTab(tab);
                    if (actor != null && actor.isAlive())
                        UnitGeneTabPanel.ShowForActor(actor, true);
                }
                catch (Exception ex)
                { Code.Core.Safe.Report("UnitGeneTab", ex); }
            });
        }

        private static void ApplyWorldTip(WindowMetaTab tab)
        {
            if (WorldTipField == null || tab == null) return;
            try
            {
                string tipText = UILocalization.IsEnglishUI ? "Gene" : UILocalization.Get("unit_gene_tab");
                WorldTipField.SetValue(tab, tipText);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitGeneTab", __safeEx); }
        }

        private static void Reconfigure(WindowMetaTab tab, ScrollWindow scroll, UnitWindow window)
        {
            if (tab == null || scroll == null) return;
            ResetTabAction(tab, scroll, window);
            ApplyGeneTabIcon(tab);
            RegisterTab(scroll.tabs, tab);
        }

        private static void PrepareGeneTabIcon()
        {
            if (_geneTabIcon != null) return;
            try
            {
                var m = HarmonyLib.AccessTools.Method(typeof(WindowPreloader), nameof(WindowPreloader.getWindowPrefab));
                if (m == null) return;
                var prefab = m.Invoke(null, new object[] { "subspecies" }) as ScrollWindow;
                if (prefab == null || prefab.tabs == null) return;
                var tabs = prefab.tabs.transform.FindAllRecursive<WindowMetaTab>();
                foreach (var tab in tabs)
                {
                    if (tab == null || tab.name != "Genetics") continue;
                    Image[] imgs = tab.GetComponentsInChildren<Image>(true);
                    foreach (var img in imgs)
                    {
                        if (img == null || img.gameObject == tab.gameObject) continue;
                        if (img.sprite != null && img.sprite.name != null
                            && img.sprite.name.IndexOf("tab_button", StringComparison.OrdinalIgnoreCase) >= 0)
                            continue;
                        _geneTabIcon = img.sprite;
                        return;
                    }
                    return;
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitGeneTab", __safeEx); }
        }

        private static void ApplyGeneTabIcon(WindowMetaTab tab)
        {
            if (tab == null) return;
            PrepareGeneTabIcon();
            if (_geneTabIcon == null) return;
            try
            {
                Image[] images = tab.GetComponentsInChildren<Image>(true);
                foreach (var img in images)
                {
                    if (img == null || img.gameObject == tab.gameObject) continue;
                    if (img.sprite != null && img.sprite.name != null
                        && img.sprite.name.IndexOf("tab_button", StringComparison.OrdinalIgnoreCase) >= 0)
                        continue;
                    img.sprite = _geneTabIcon;
                    img.color = Color.white;
                    return;
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitGeneTab", __safeEx); }
        }

        private static void RegisterTab(WindowMetaTabButtonsContainer container, WindowMetaTab tab)
        {
            if (TabsListField?.GetValue(container) is List<WindowMetaTab> list)
            {
                if (!list.Contains(tab))
                    list.Add(tab);
            }
            try
            {
                FieldInfo containerField = AccessTools.Field(typeof(WindowMetaTab), nameof(WindowMetaTab.container));
                containerField?.SetValue(tab, container);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitGeneTab", __safeEx); }

            try
            {
                var mi = AccessTools.Method(typeof(WindowMetaTabButtonsContainer), nameof(WindowMetaTabButtonsContainer.refillTabsWithContent));
                mi?.Invoke(container, null);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitGeneTab", __safeEx); }
        }

    public static void EnsureTooltipKey()
    {
        try
        {
            if (LocalizedTextManager.stringExists("gc_unit_gene_tab_desc")) return;
            string body;
            try { body = UILocalization.IsEnglishUI ? "Gene cultivation overview" : UILocalization.Get("unit_gene_tab_desc"); }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitGeneTab", __safeEx); body = "Gene cultivation overview"; }
            if (string.IsNullOrEmpty(body)) body = "Gene cultivation overview";
            LocalizedTextManager.add("gc_unit_gene_tab_desc", body, false, "", false);
        }
        catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitGeneTab", __safeEx); }
    }
    }
}
