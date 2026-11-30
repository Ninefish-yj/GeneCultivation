
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using Code.Core;
using Code.Data;
using Code.Realm;
using Code.Realm.Prototype;

namespace Code.UI
{
    internal static class UnitGeneTabLayout
    {
        public const float GroupSpacing = 3f;
        public const int GroupPaddingL = 6;
        public const int GroupPaddingR = 6;
        public const int GroupPaddingT = 4;
        public const int GroupPaddingB = 10;

        public const int TitleFont = 11;
        public const int HeadFont = 10;
        public const int BodyFont = 9;
        public const int HintFont = 8;

        public const float RowHeight = 14f;
        public const float BoostRowHeight = 14f;
        public const float BoostRowHeightMin = 12f;
        public const float ButtonHeight = 24f;
        public const float ButtonHeightMin = 22f;
        public const float DividerHeight = 6f;
        public const float AffinityCap = 8f;
        public const int AffinityLabelWidth = 44;
        public const int AffinityValueWidth = 34;
        public const int BoostValueWidth = 70;
        public const int BoostValueWidthMin = 60;
        public const int BoostMaxRows = 14;
        public const int SourceMaxRows = 8;

        public static readonly Color TitleColor = new Color(0.95f, 0.85f, 0.5f);
        public static readonly Color BodyColor = new Color(0.85f, 0.9f, 0.95f);
        public static readonly Color MasteryColor = new Color(0.75f, 0.85f, 0.8f);
        public static readonly Color HeadColor = new Color(0.6f, 0.9f, 0.85f);
        public static readonly Color AffinityNameColor = new Color(0.8f, 0.9f, 1f);
        public static readonly Color SourceHeadColor = new Color(0.75f, 0.8f, 0.9f);
        public static readonly Color SourceColor = new Color(0.65f, 0.9f, 0.7f);
        public static readonly Color BoostLabelColor = new Color(0.8f, 0.85f, 0.9f);
        public static readonly Color BoostValueColor = new Color(0.9f, 0.75f, 0.4f);
        public static readonly int BoostLabelMinWidth = 60;
        public static readonly Color HintColor = new Color(0.5f, 0.5f, 0.5f);
        public static readonly Color HintAltColor = new Color(0.5f, 0.55f, 0.5f);
        public static readonly Color DescColor = new Color(0.62f, 0.66f, 0.72f);
        public static readonly Color DividerColor = new Color(1f, 1f, 1f, 0.12f);
        public static readonly Color BarBackColor = new Color(0.2f, 0.2f, 0.25f, 0.9f);
        public static readonly Color BarFillColor = new Color(0.35f, 0.8f, 0.6f, 0.95f);
        public static readonly Color ButtonColor = new Color(0.25f, 0.3f, 0.35f, 0.9f);
        public static readonly Color ButtonTextColor = new Color(1f, 1f, 1f, 0.95f);
    }

    public static class UnitGeneTabPanel
    {
        private const string ContainerName = "DS_GeneTabContent";

        private static RectTransform _container;
        private static Actor _boundActor;
        private static ScrollWindow _scrollRef;

        internal static void Ensure(UnitWindow window, WindowMetaTab tab, ScrollWindow scroll)
        {
            try
            {
                if (window == null || tab == null || scroll == null) return;

                _scrollRef = scroll;
                RectTransform scrollContent = scroll.transform_content;
                if (scrollContent == null) return;

                Transform existing = scrollContent.Find(ContainerName);
                if (existing != null)
                {
                    _container = existing as RectTransform ?? existing.GetComponent<RectTransform>();
                }
                else
                {
                    _container = BuildContainer(scrollContent);
                }

                if (_container != null && !tab.tab_elements.Contains(_container.transform))
                {
                    tab.tab_elements.Add(_container.transform);
                    try
                    {
                        var mi = AccessTools.Method(typeof(WindowMetaTabButtonsContainer), "refillTabsWithContent");
                        mi?.Invoke(scroll.tabs, null);
                    }
                    catch { }
                }

                bool onTab = scroll.tabs != null && scroll.tabs.isActiveTab(tab);
                if (_container != null) _container.gameObject.SetActive(onTab);
            }
            catch (System.Exception ex)
            {
                Code.Core.DSDebug.Verbose("[GeneCultivation] UnitGeneTabPanel.Ensure 异常: " + ex.Message);
            }
        }

        internal static void ShowForActor(Actor actor, bool render)
        {
            _boundActor = actor;
            if (_container == null) return;
            if (!render)
            {
                Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 待激活渲染（点基因页签显示）";
                return;
            }
            try { Render(); }
            catch (System.Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] UnitGeneTabPanel.Render 异常: " + ex.Message); }
        }

        internal static void Hide()
        {
            _boundActor = null;
            GenomeEditorHost.HideHost();
            if (_container != null) _container.gameObject.SetActive(false);
        }


        private static RectTransform BuildContainer(RectTransform scrollContent)
        {
            GameObject go = new GameObject(ContainerName, typeof(RectTransform));
            go.transform.SetParent(scrollContent, false);

            RectTransform rt = go.GetComponent<RectTransform>();
            float contentW = scrollContent.rect.width;
            if (contentW < 1f) contentW = 232f;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(contentW, 0f);
            rt.anchoredPosition = Vector2.zero;
            rt.localScale = Vector3.one;

            ContentSizeFitter fitter = go.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            VerticalLayoutGroup layout = go.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            layout.spacing = 2.6f;
            layout.padding = new RectOffset(0, 0, 0, 10);

            GameObject host = new GameObject("GeneEditorHost", typeof(RectTransform));
            host.transform.SetParent(go.transform, false);
            RectTransform hostRt = host.GetComponent<RectTransform>();
            hostRt.anchorMin = new Vector2(0f, 1f);
            hostRt.anchorMax = new Vector2(1f, 1f);
            hostRt.pivot = new Vector2(0.5f, 1f);
            hostRt.sizeDelta = Vector2.zero;

            VerticalLayoutGroup hostLayout = host.AddComponent<VerticalLayoutGroup>();
            hostLayout.childAlignment = TextAnchor.UpperCenter;
            hostLayout.childControlWidth = false;
            hostLayout.childControlHeight = true;
            hostLayout.childForceExpandWidth = false;
            hostLayout.childForceExpandHeight = true;
            hostLayout.spacing = 2.6f;
            hostLayout.padding = new RectOffset(0, 0, 0, 0);

            return rt;
        }


        private static void Render()
        {
            Actor actor = _boundActor;
            if (actor == null) return;

            bool en = UILocalization.CurrentLanguage == "en";
            bool hostMounted = _container != null && GenomeEditorHost.EnsureHost(actor, _container);
            if (hostMounted)
            {
                try
                {
                    ClearChildren();
                    _scrollRef?.resetScroll();
                    var sc = _scrollRef != null ? _scrollRef.transform_content as RectTransform : null;
                    if (sc != null) sc.anchoredPosition = Vector2.zero;
                }
                catch { }
                return;
            }

            ClearChildren();
            return;
        }

        private static void ClearChildren()
        {
            if (_container == null) return;
            for (int i = _container.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.Destroy(_container.GetChild(i).gameObject);
            }
        }



        private static T AddElement<T>(string childName, float preferredHeight, float minHeight) where T : Component
        {
            GameObject go = new GameObject(childName, typeof(RectTransform));
            go.transform.SetParent(_container, false);
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.preferredHeight = preferredHeight;
            le.minHeight = minHeight;
            return go.AddComponent<T>();
        }


        private static Text CreateText(Transform parent, string childName, string text, int size, TextAnchor anchor, Color color)
        {
            GameObject go = new GameObject(childName, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Text t = go.AddComponent<Text>();
            t.font = LocalizedTextManager.current_font;
            t.fontSize = Code.Core.GeneCultivationConfig.ScaleFont(size);
            t.color = color;
            t.alignment = anchor;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.text = text;
            return t;
        }

        private static Text MakeText(string childName, string text, int size, FontStyle style, Color color, TextAnchor anchor)
        {
            Text t = AddElement<Text>(childName, size + 8f, size + 6f);
            t.font = LocalizedTextManager.current_font;
            t.fontSize = Code.Core.GeneCultivationConfig.ScaleFont(size);
            t.fontStyle = style;
            t.color = color;
            t.alignment = anchor;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.text = text;
            return t;
        }



        private static void MakeBoostRow(string childName, string label, string value)
        {
            try
            {
                var prefab = Resources.Load<KeyValueField>("ui/KeyValueFieldStats");
                if (prefab == null)
                {
                    MakeBoostRowFallback(childName, label, value);
                    return;
                }
                var row = Object.Instantiate(prefab, _container, false);
                row.gameObject.name = childName;
                row.transform.localScale = Vector3.one;
                if (row.icon != null) row.icon.gameObject.SetActive(false);
                LayoutElement le = row.gameObject.GetComponent<LayoutElement>();
                if (le == null) le = row.gameObject.AddComponent<LayoutElement>();
                le.preferredHeight = UnitGeneTabLayout.BoostRowHeight;
                le.minHeight = UnitGeneTabLayout.BoostRowHeightMin;
                le.flexibleHeight = 0f;
                if (row.name_text != null) row.name_text.text = label;
                if (row.value != null) row.value.text = value;
                row.auto_odd_even_coloring = false;
                row.gameObject.SetActive(true);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[GeneCultivation] MakeBoostRow 改用原版样式失败，回退: " + e.Message);
                MakeBoostRowFallback(childName, label, value);
            }
        }

        private static void MakeBoostRowFallback(string childName, string label, string value)
        {
            GameObject row = AddElement<RectTransform>(childName, UnitGeneTabLayout.BoostRowHeight, UnitGeneTabLayout.BoostRowHeightMin).gameObject;
            HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;
            hlg.spacing = 6f;
            hlg.padding = new RectOffset(2, 2, 1, 1);

            Text labelText = CreateText(row.transform, "l", label, UnitGeneTabLayout.BodyFont, TextAnchor.MiddleLeft, UnitGeneTabLayout.BoostLabelColor);
            LayoutElement labelLe = labelText.gameObject.AddComponent<LayoutElement>();
            labelLe.flexibleWidth = 1f;
            labelLe.minWidth = UnitGeneTabLayout.BoostLabelMinWidth;

            Text valueText = CreateText(row.transform, "v", value, UnitGeneTabLayout.BodyFont, TextAnchor.MiddleRight, UnitGeneTabLayout.BoostValueColor);
            LayoutElement valueLe = valueText.gameObject.AddComponent<LayoutElement>();
            valueLe.preferredWidth = UnitGeneTabLayout.BoostValueWidth;
            valueLe.minWidth = UnitGeneTabLayout.BoostValueWidthMin;
        }

    }
}
