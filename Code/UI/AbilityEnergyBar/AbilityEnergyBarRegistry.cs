
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI
{
    public static class AbilityEnergyBarRegistry
    {
        public const string BarName = "gc_ability_energy_bar";

        private sealed class Entry
        {
            public Component Host;
            public Transform Parent;
            public StatBar Bar;
            public Actor Actor;
        }

        private static readonly Dictionary<int, Entry> _bars = new Dictionary<int, Entry>(4);
        private static bool _lifecycleHooked;
        private static bool _busy;

        private static float _refHeight;
        private static int _refFontSize;
        private static int _baseRefFontSize;
        private static float _refScale = -1f;

        public static int Count => _bars.Count;

        public static void AttachAndRefresh(Component pHost, Transform pParent, StatBar pTemplate, Actor pActor)
        {
            if (_busy) return;
            _busy = true;
            try
            {
                if (pParent == null) return;
                HookLifecycle();
                Prune();

                int key = pParent.GetInstanceID();
                Entry entry;
                if (!_bars.TryGetValue(key, out entry) || entry.Bar == null)
                {
                    StatBar template = pTemplate != null ? pTemplate : ResolveTemplate(pParent);
                    if (template == null) return;
                    StatBar bar = EnsureBar(template, pParent);
                    if (bar == null) return;
                    entry = new Entry { Host = pHost, Parent = pParent, Bar = bar, Actor = pActor };
                    _bars[key] = entry;
                }
                else
                {
                    if (pHost != null) entry.Host = pHost;
                    entry.Actor = pActor;
                }

                Apply(entry.Bar, AbilityEnergyBarData.Of(pActor));
            }
            catch (System.Exception ex)
            { Code.Core.Safe.Report("AbilityEnergyBarRegi", ex); }
            finally
            {
                _busy = false;
            }
        }

        public static void RefreshAll(Actor pActor)
        {
            if (_bars.Count == 0) return;
            Prune();
            foreach (var entry in _bars.Values)
            {
                Actor owner = entry.Actor != null && entry.Actor.isAlive() ? entry.Actor : pActor;
                Apply(entry.Bar, AbilityEnergyBarData.Of(owner));
            }
        }

        public static void Detach(Component pHost)
        {
            if (pHost == null) return;
            try
            {
                Transform parent = pHost.transform;
                var stale = new List<int>();
                foreach (var kv in _bars)
                {
                    if (kv.Value.Host == pHost || kv.Value.Parent == parent || kv.Value.Bar == null)
                        stale.Add(kv.Key);
                }
                for (int i = 0; i < stale.Count; i++) _bars.Remove(stale[i]);
            }
            catch (System.Exception ex)
            { Code.Core.Safe.Report("AbilityEnergyBarRegi", ex); }
        }

        public static void ClearAll()
        {
            try
            {
                foreach (var entry in _bars.Values)
                {
                    if (entry.Bar != null && entry.Bar.gameObject != null)
                        Object.Destroy(entry.Bar.gameObject);
                }
            }
            catch (System.Exception ex)
            { Code.Core.Safe.Report("AbilityEnergyBarRegi", ex); }
            _bars.Clear();
        }


        private static void HookLifecycle()
        {
            if (_lifecycleHooked) return;
            _lifecycleHooked = true;
            try { Code.Core.LifecycleRegistry.RegisterWorldLoaded("ability_energy_bar.clear_all", ClearAll); }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilityEnergyBarRegi", ex); }

            try { Code.Core.GeneCultivationConfig.OnAbilityEnergyBarSettingChanged = HandleSettingChanged; }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilityEnergyBarRegi", ex); }
        }

        private static void HandleSettingChanged()
        {
            if (!Code.Core.GeneCultivationConfig.EnableAbilityEnergyBar) ClearAll();
        }

        private static void Prune()
        {
            if (_bars.Count == 0) return;
            var stale = new List<int>();
            foreach (var kv in _bars)
            {
                if (kv.Value.Bar == null || kv.Value.Parent == null) stale.Add(kv.Key);
            }
            for (int i = 0; i < stale.Count; i++) _bars.Remove(stale[i]);
        }

        private static StatBar ResolveTemplate(Transform pParent)
        {
            if (pParent == null) return null;
            StatBar[] all = pParent.GetComponentsInChildren<StatBar>(true);
            if (all == null || all.Length == 0) return null;

            for (int i = 0; i < all.Length; i++)
                if (all[i] != null && NameHas(all[i], "mana")) return all[i];
            for (int i = 0; i < all.Length; i++)
                if (all[i] != null && NameHas(all[i], "stamina")) return all[i];
            for (int i = 0; i < all.Length; i++)
                if (all[i] != null && all[i].name != BarName) return all[i];
            return null;
        }

        private static bool NameHas(StatBar pBar, string pKey)
        {
            return pBar != null && pBar.name != null &&
                   pBar.name.IndexOf(pKey, System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static StatBar EnsureBar(StatBar pTemplate, Transform pParent)
        {
            Transform existing = pParent.Find(BarName);
            if (existing != null)
            {
                StatBar reused = existing.GetComponent<StatBar>();
                if (reused != null) return reused;
                Object.Destroy(existing.gameObject);
            }

            StatBar bar = Object.Instantiate(pTemplate, pParent, false);
            if (bar == null) return null;
            bar.name = BarName;
            bar.transform.SetSiblingIndex(pParent.childCount - 1);

            RectTransform src = pTemplate.GetComponent<RectTransform>();
            RectTransform dst = bar.GetComponent<RectTransform>();
            float barWidth = src != null ? src.rect.width : 0f;
            float barHeight = ResolveBarHeight(src);
            if (dst != null)
            {
                if (barWidth > 0f) dst.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, barWidth);
                if (barHeight > 0f) dst.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, barHeight);
            }
            LayoutElement layout = bar.GetComponent<LayoutElement>();
            if (layout == null) layout = bar.gameObject.AddComponent<LayoutElement>();
            if (barWidth > 0f)
            {
                layout.minWidth = barWidth;
                layout.preferredWidth = barWidth;
                layout.flexibleWidth = 0f;
            }
            if (barHeight > 0f)
            {
                layout.minHeight = barHeight;
                layout.preferredHeight = barHeight;
                layout.flexibleHeight = 0f;
            }

            Tint(bar);
            PrepareAbilityIcon(bar);
            CleanManaResidue(bar);
            AttachTooltip(bar);
            AttachTextAnchor(bar);
            NormalizeTextMetrics(bar);

            RectTransform parentRect = pParent as RectTransform;
            if (parentRect != null)
            {
                LayoutRebuilder.MarkLayoutForRebuild(parentRect);
                LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);
            }
            return bar;
        }

        private static float ResolveBarHeight(RectTransform pSrc)
        {
            float h = pSrc != null ? pSrc.rect.height : 0f;
            if (h <= _refHeight) return _refHeight;

            _refHeight = h;
            foreach (var kv in _bars)
            {
                StatBar b = kv.Value.Bar;
                if (b == null) continue;
                try
                {
                    RectTransform rt = b.GetComponent<RectTransform>();
                    if (rt != null) rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, h);
                    LayoutElement le = b.GetComponent<LayoutElement>();
                    if (le != null) { le.minHeight = h; le.preferredHeight = h; }
                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("AbilityEnergyBarRegi", __safeEx); }
            }
            return h;
        }

        private static void NormalizeTextMetrics(StatBar pBar)
        {
            if (pBar == null || pBar.textField == null) return;
            try
            {
                float uiScale = Mathf.Clamp(Code.Core.GeneCultivationConfig.UiFontScale, 1f, Code.Core.GeneCultivationConfig.MaxFontScale);
                if (_refFontSize <= 0 || Mathf.Abs(_refScale - uiScale) > 0.001f)
                {
                    if (_refFontSize <= 0) _baseRefFontSize = pBar.textField.fontSize;
                    _refScale = uiScale;
                    _refFontSize = Code.Core.GeneCultivationConfig.ScaleFont(_baseRefFontSize);
                    foreach (var kv in _bars)
                    {
                        StatBar b = kv.Value.Bar;
                        if (b != null && b.textField != null) b.textField.fontSize = _refFontSize;
                    }
                }
                if (_refFontSize > 0) pBar.textField.fontSize = _refFontSize;
            }
            catch (System.Exception ex)
            { Code.Core.Safe.Report("AbilityEnergyBarRegi", ex); }
        }

        private static void Tint(StatBar pBar)
        {
            if (pBar == null) return;
            Color color = DSUITheme.EnergyColor;
            try
            {
                if (pBar.bar != null)
                {
                    Image fill = pBar.bar.GetComponent<Image>();
                    if (fill != null) fill.color = color;
                }
                if (pBar.textField != null) pBar.textField.color = color;
            }
            catch (System.Exception ex)
            { Code.Core.Safe.Report("AbilityEnergyBarRegi", ex); }
        }

        private static Image FindIcon(StatBar pBar)
        {
            if (pBar == null) return null;
            Transform icon = pBar.transform.Find("icon");
            if (icon == null) icon = pBar.transform.Find("Icon");
            if (icon == null) return null;
            Image img = icon.GetComponent<Image>();
            if (img == null) img = icon.GetComponentInChildren<Image>(true);
            return img;
        }

        /// <summary>把能量条左侧原版法力图标位置腾出来，改为按单位当前超能动态换图（见 Apply）。</summary>
        private static void PrepareAbilityIcon(StatBar pBar)
        {
            if (pBar == null) return;
            try
            {
                Image icon = FindIcon(pBar);
                if (icon == null) return;
                icon.sprite = null;
                icon.gameObject.SetActive(false);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("AbilityEnergyBarRegi", __safeEx); }
        }

        private static void ApplyAbilityIcon(StatBar pBar, string pAbilityId)
        {
            try
            {
                Image icon = FindIcon(pBar);
                if (icon == null) return;
                Sprite sp = string.IsNullOrEmpty(pAbilityId) ? null : AbilityIconCache.Get(pAbilityId);
                if (sp == null) { icon.gameObject.SetActive(false); return; }
                if (icon.sprite != sp) icon.sprite = sp;
                icon.color = Color.white;
                icon.preserveAspect = true;
                if (!icon.gameObject.activeSelf) icon.gameObject.SetActive(true);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("AbilityEnergyBarRegi", __safeEx); }
        }

        private static void CleanManaResidue(StatBar pBar)
        {
            if (pBar == null) return;
            try
            {
                MonoBehaviour[] all = pBar.GetComponentsInChildren<MonoBehaviour>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    MonoBehaviour mb = all[i];
                    if (mb == null) continue;
                    if (mb is TipButton) continue;
                    string typeName = mb.GetType().Name;
                    if (typeName.Contains("Tooltip") || typeName.Contains("Tip") || typeName.Contains("Hover"))
                        Object.Destroy(mb);
                }

                Text[] texts = pBar.GetComponentsInChildren<Text>(true);
                for (int i = 0; i < texts.Length; i++)
                {
                    Text t = texts[i];
                    if (t == null || t == pBar.textField) continue;
                    if (t.text.Contains("法力") || t.text.Contains("Mana") || t.text.Contains("mana"))
                        t.text = string.Empty;
                }
            }
            catch (System.Exception ex)
            { Code.Core.Safe.Report("AbilityEnergyBarRegi", ex); }
        }

        private const string TooltipDescKey = "gc_ability_energy_bar_desc";

        private static void AttachTooltip(StatBar pBar)
        {
            if (pBar == null) return;
            try
            {
                EnsureTooltipDescKey();

                pBar.gameObject.AddOrGetComponent<Button>();

                TipButton existing = pBar.GetComponent<TipButton>();
                if (existing != null) Object.DestroyImmediate(existing);

                TipButton tip = pBar.gameObject.AddComponent<TipButton>();
                if (tip == null) return;
                tip.textOnClick = "qi";
                tip.textOnClickDescription = TooltipDescKey;
                tip.text_description_2 = string.Empty;
            }
            catch (System.Exception ex)
            { Code.Core.Safe.Report("AbilityEnergyBarRegi", ex); }
        }

        private static void AttachTextAnchor(StatBar pBar)
        {
            if (pBar == null) return;
            try
            {
                AbilityEnergyBarTextAnchor anchor = pBar.GetComponent<AbilityEnergyBarTextAnchor>();
                if (anchor == null) anchor = pBar.gameObject.AddComponent<AbilityEnergyBarTextAnchor>();
                if (anchor != null) anchor.Bind(pBar.textField);
            }
            catch (System.Exception ex)
            { Code.Core.Safe.Report("AbilityEnergyBarRegi", ex); }
        }

        private static void EnsureTooltipDescKey()
        {
            try
            {
                if (LocalizedTextManager.stringExists(TooltipDescKey)) return;
                string body = UILocalization.Get("energy_bar_desc");
                if (string.IsNullOrEmpty(body) || body == "energy_bar_desc")
                {
                    body = UILocalization.IsEnglishUI
                        ? "Ability energy accumulated through gene cultivation. It fills as the unit cultivates; reaching the threshold allows a realm breakthrough."
                        : "由基因修炼累积的超能能量。修炼会持续填充，达到门槛后即可突破境界。";
                }
                LocalizedTextManager.add(TooltipDescKey, body, false, "", false);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("AbilityEnergyBarRegi", __safeEx); }
        }

        private static void Apply(StatBar pBar, AbilityEnergyBarData pData)
        {
            if (pBar == null) return;
            try
            {
                if (pBar.gameObject.activeSelf != pData.Visible)
                    pBar.gameObject.SetActive(pData.Visible);
                if (!pData.Visible) return;

                ApplyAbilityIcon(pBar, pData.IconId);
                float ratio = pData.Max > 0f ? Mathf.Clamp01(pData.Cur / pData.Max) : 0f;
                pBar.setBar(ratio * 1000f, 1000f, string.Empty,
                    pReset: false, pFloat: false, pUpdateText: false, 0.25f);

                string label = FormatEnergy(pData.Cur) + "/" + FormatEnergy(pData.Max);
                AbilityEnergyBarTextAnchor anchor = pBar.GetComponent<AbilityEnergyBarTextAnchor>();
                if (anchor != null) anchor.SetExpected(label);
                if (pBar.textField != null)
                    pBar.textField.text = label;
            }
            catch (System.Exception ex)
            { Code.Core.Safe.Report("AbilityEnergyBarRegi", ex); }
        }

        private static string FormatEnergy(float pValue)
        {
            return Toolbox.formatNumber((long)Mathf.Round(pValue), 4);
        }
    }
}
