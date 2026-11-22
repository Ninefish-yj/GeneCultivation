// ============================================================
// 单位窗·超能能量条统一注册表（v0.56.0）
//
// 为什么要有这一层：
//   《超神机械师》把同类条写了两份（选中单位面板 / 自建单位窗），
//   各自建条、各自取值、各自清理，切换单位或窗口后会残留旧条、
//   两处数值不一致。本模组只保留这一套实现，五个动作各只有一个入口：
//
//   1. 取值  —— AbilityEnergyBarData.Of
//   2. 建条  —— EnsureBar（尺寸/布局/配色/图标/tooltip 清理只在这里）
//   3. 刷新  —— RefreshAll（全部宿主同一帧、同一份数据）
//   4. 可见  —— AbilityEnergyBarData.Visible
//   5. 清理  —— Detach / ClearAll（宿主销毁、切世界、关开关统一收口）
//
// 宿主（UnitBarsElement / SelectedUnitTab）只报告"容器 + 模板"，
// 不写任何数值逻辑；同一容器以 instanceId 去重，只挂一条。
//
// 样式只有一套规格：颜色恒取 DSUITheme.EnergyColor，条高与字号取全局基准
// （ResolveBarHeight / NormalizeTextMetrics），后建者更高时会把先建的一并拉齐，
// 因此不会出现"改了一边、另一边样式不一样"。
// ============================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI
{
    /// <summary>超能能量条注册表：宿主登记 → 建条 → 刷新 → 清理，全部单点。</summary>
    public static class AbilityEnergyBarRegistry
    {
        /// <summary>条对象名（同一容器内以此去重）。</summary>
        public const string BarName = "gc_ability_energy_bar";

        private sealed class Entry
        {
            public Component Host;      // 宿主（UnitBarsElement / SelectedUnitTab），仅用于 Detach 定位
            public Transform Parent;    // 条所在容器
            public StatBar Bar;
        }

        private static readonly Dictionary<int, Entry> _bars = new Dictionary<int, Entry>(4);
        private static bool _lifecycleHooked;
        private static bool _busy;   // 防重入：布局重建可能回调 showStatsRows

        // 统一规格基准：首次建条时记下条高与字号，之后所有宿主一律套用。
        // 两处宿主的模板来自不同 prefab（选中面板 / 单位窗条区），
        // 不锁基准就会出现"一条高一条矮、一边字大一边字小"。
        private static float _refHeight;
        private static int _refFontSize;

        /// <summary>已登记的超能能量条数量（诊断用）。</summary>
        public static int Count => _bars.Count;

        /// <summary>
        /// 宿主入口：保证该容器有且仅有一条超能能量条，并立即用当前单位刷新。
        /// 模板由宿主传入（优先 mana，其次 stamina），缺失时从容器内自找。
        /// </summary>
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
                    entry = new Entry { Host = pHost, Parent = pParent, Bar = bar };
                    _bars[key] = entry;
                }
                else if (pHost != null)
                {
                    entry.Host = pHost;
                }

                Apply(entry.Bar, AbilityEnergyBarData.Of(pActor));
            }
            catch (System.Exception ex)
            {
                Code.Core.DSDebug.Verbose("[AbilityEnergyBar] 挂载失败: " + ex.Message);
            }
            finally
            {
                _busy = false;
            }
        }

        /// <summary>统一刷新：所有宿主的所有条都用同一份数据，无效条目顺手摘除。</summary>
        public static void RefreshAll(Actor pActor)
        {
            if (_bars.Count == 0) return;
            AbilityEnergyBarData data = AbilityEnergyBarData.Of(pActor);
            Prune();
            foreach (var entry in _bars.Values)
            {
                Apply(entry.Bar, data);
            }
        }

        /// <summary>摘除单个宿主（窗口关闭/宿主销毁时调用；条对象交给 Unity 销毁）。</summary>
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
            {
                Code.Core.DSDebug.Verbose("[AbilityEnergyBar] 摘除失败: " + ex.Message);
            }
        }

        /// <summary>全清（切世界/读档）：销毁条对象并清空登记，避免跨世界悬空引用。</summary>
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
            {
                Code.Core.DSDebug.Verbose("[AbilityEnergyBar] 清理异常: " + ex.Message);
            }
            _bars.Clear();
        }

        // ---------------- 内部 ----------------

        private static void HookLifecycle()
        {
            if (_lifecycleHooked) return;
            _lifecycleHooked = true;
            try { Code.Core.LifecycleRegistry.RegisterWorldLoaded("ability_energy_bar.clear_all", ClearAll); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityEnergyBar] 生命周期注册失败: " + ex.Message); }

            // 配置开关：关闭时由 UI 层自己收条（Core 不反向依赖 UI）
            try { Code.Core.GeneCultivationConfig.OnAbilityEnergyBarSettingChanged = HandleSettingChanged; }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[AbilityEnergyBar] 配置订阅失败: " + ex.Message); }
        }

        private static void HandleSettingChanged()
        {
            if (!Code.Core.GeneCultivationConfig.EnableAbilityEnergyBar) ClearAll();
        }

        /// <summary>剔除已销毁的条/容器（Unity 假空判断）。</summary>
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

        /// <summary>容器内找模板：优先 mana（消耗条样式），其次 stamina，最后任一 StatBar。</summary>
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

        /// <summary>建条：复制模板，统一命名/尺寸/布局/配色，并清掉复制来的法力残留。</summary>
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

            // 尺寸与布局槽位：不复制 LayoutElement 的话 LayoutGroup 不给它留位置。
            // 宽度随各自容器（两侧面板宽度本就不同，这是对的），
            // 高度与字号强制取统一基准（否则两个界面观感不一致）。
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
            HideManaIcon(bar);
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

        /// <summary>
        /// 统一条高：模板更高时提升基准，并把已经建好的条一并拉齐；
        /// 这样无论哪个界面先打开，两条最终都是同一高度。
        /// </summary>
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
                catch (System.Exception) { }
            }
            return h;
        }

        /// <summary>统一字号：新模板字号更大时提升基准，并把已经建好的条一并拉齐。</summary>
        private static void NormalizeTextMetrics(StatBar pBar)
        {
            if (pBar == null || pBar.textField == null) return;
            try
            {
                int fs = pBar.textField.fontSize;
                if (fs > _refFontSize)
                {
                    _refFontSize = fs;
                    foreach (var kv in _bars)
                    {
                        StatBar b = kv.Value.Bar;
                        if (b != null && b.textField != null) b.textField.fontSize = fs;
                    }
                }
                if (_refFontSize > 0) pBar.textField.fontSize = _refFontSize;
            }
            catch (System.Exception ex)
            {
                Code.Core.DSDebug.Verbose("[AbilityEnergyBar] 统一字号失败: " + ex.Message);
            }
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
            {
                Code.Core.DSDebug.Verbose("[AbilityEnergyBar] 上色失败: " + ex.Message);
            }
        }

        /// <summary>隐藏复制来的法力图标（蓝瓶），避免"超能能量条顶着法力图标"的误导。</summary>
        private static void HideManaIcon(StatBar pBar)
        {
            if (pBar == null) return;
            try
            {
                Transform icon = pBar.transform.Find("icon");
                if (icon == null) icon = pBar.transform.Find("Icon");
                if (icon != null) icon.gameObject.SetActive(false);
            }
            catch (System.Exception) { }
        }

        /// <summary>清掉模板带过来的 Tooltip 组件与"法力"文本，防止悬停显示错数据。</summary>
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
                    // TipButton 由 AttachTooltip 统一同步重建，这里不延迟销毁，避免与新建时序打架。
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
            {
                Code.Core.DSDebug.Verbose("[AbilityEnergyBar] 清理残留失败: " + ex.Message);
            }
        }

        // 注意：showNormal 会把标题/描述字段再当本地化 key 调 Localize() 查表，
        // 因此这里只能传 key，不能传 UILocalization.Get(...) 已本地化的译文——
        // 否则含空格语言会被 Underscore 转成带下划线的串查不到，无空格语言也会刷 missing text。
        private const string TooltipDescKey = "gc_ability_energy_bar_desc";

        /// <summary>v0.58.2：清掉法力残留后重新挂原版悬浮提示（TipButton），说明超能能量条的来源与用途。</summary>
        private static void AttachTooltip(StatBar pBar)
        {
            if (pBar == null) return;
            try
            {
                EnsureTooltipDescKey();

                // TipButton.Start 要靠 Button 挂悬停事件；先确保 Button 在，避免组件先于 Button 启动而漏挂 OnHover。
                pBar.gameObject.AddOrGetComponent<Button>();

                // 复制模板带来的旧 TipButton 已被 CleanManaResidue 标记延迟销毁，
                // 同帧 GetComponent 仍会拿到它；DisallowMultipleComponent 又会拦下新建，
                // 导致旧组件帧末销毁后条上再无提示组件。这里同步移除旧组件后再新建。
                TipButton existing = pBar.GetComponent<TipButton>();
                if (existing != null) Object.DestroyImmediate(existing);

                TipButton tip = pBar.gameObject.AddComponent<TipButton>();
                if (tip == null) return;
                tip.textOnClick = "qi";
                tip.textOnClickDescription = TooltipDescKey;
                tip.text_description_2 = string.Empty;
            }
            catch (System.Exception ex)
            {
                Code.Core.DSDebug.Verbose("[AbilityEnergyBar] 挂接悬浮提示失败: " + ex.Message);
            }
        }

        /// <summary>挂文本接管锚点：锁定手写缩写文本，纠正原版 restartBar 计数器的覆盖写入。</summary>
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
            {
                Code.Core.DSDebug.Verbose("[AbilityEnergyBar] 挂接文本锚点失败: " + ex.Message);
            }
        }

        private static void EnsureTooltipDescKey()
        {
            try
            {
                if (LocalizedTextManager.stringExists(TooltipDescKey)) return;
                string body = UILocalization.Get("energy_bar_desc");
                if (string.IsNullOrEmpty(body) || body == "energy_bar_desc")
                {
                    body = UILocalization.CurrentLanguage == "en"
                        ? "Ability energy accumulated through gene cultivation. It fills as the unit cultivates; reaching the threshold allows a realm breakthrough."
                        : "由基因修炼累积的超能能量。修炼会持续填充，达到门槛后即可突破境界。";
                }
                LocalizedTextManager.add(TooltipDescKey, body, false, "", false);
            }
            catch { }
        }

        /// <summary>唯一写入点：可见性 + 数值，所有宿主都走这里。</summary>
        private static void Apply(StatBar pBar, AbilityEnergyBarData pData)
        {
            if (pBar == null) return;
            try
            {
                if (pBar.gameObject.activeSelf != pData.Visible)
                    pBar.gameObject.SetActive(pData.Visible);
                if (!pData.Visible) return;

                // v0.58.5：12/13 阶门槛 15 亿 / 50 亿，原版 StatBar 的文本会按 int 格式化，
                // 超过 2147483647 直接溢出成 -2147483648（条上显示 -2.1b / -2147483648）。
                // 这里只给条喂 0~1000 的比例值，文本自己按 k/m/b 缩写，彻底绕开 21 亿上限。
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
            {
                Code.Core.DSDebug.Verbose("[AbilityEnergyBar] 刷新失败: " + ex.Message);
            }
        }

        /// <summary>能量数值缩写：复用原版 Toolbox.formatNumber 的分层 k/m/b 口径，与血/法条观感一致。</summary>
        /// <remarks>取整必须走 float→long：Mathf.Round 返回 float，再强转 long；不能用 Mathf.RoundToInt（返回 int，超 21 亿会回绕成负数）。
        /// formatNumber 内部全程 long/double，不走 int，13 阶 50 亿量级不会溢出。</remarks>
        private static string FormatEnergy(float pValue)
        {
            return Toolbox.formatNumber((long)Mathf.Round(pValue), 4);
        }
    }
}
