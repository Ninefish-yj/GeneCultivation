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

            // 尺寸与布局槽位：不复制 LayoutElement 的话 LayoutGroup 不给它留位置
            RectTransform src = pTemplate.GetComponent<RectTransform>();
            RectTransform dst = bar.GetComponent<RectTransform>();
            if (src != null && dst != null)
            {
                dst.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, src.rect.width);
                dst.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, src.rect.height);
            }
            LayoutElement layout = bar.GetComponent<LayoutElement>();
            if (layout == null) layout = bar.gameObject.AddComponent<LayoutElement>();
            if (src != null)
            {
                layout.minWidth = src.rect.width;
                layout.preferredWidth = src.rect.width;
                layout.flexibleWidth = 0f;
                layout.minHeight = src.rect.height;
                layout.preferredHeight = src.rect.height;
                layout.flexibleHeight = 0f;
            }

            Tint(bar);
            HideManaIcon(bar);
            CleanManaResidue(bar);

            RectTransform parentRect = pParent as RectTransform;
            if (parentRect != null)
            {
                LayoutRebuilder.MarkLayoutForRebuild(parentRect);
                LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);
            }
            return bar;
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

        /// <summary>唯一写入点：可见性 + 数值，所有宿主都走这里。</summary>
        private static void Apply(StatBar pBar, AbilityEnergyBarData pData)
        {
            if (pBar == null) return;
            try
            {
                if (pBar.gameObject.activeSelf != pData.Visible)
                    pBar.gameObject.SetActive(pData.Visible);
                if (!pData.Visible) return;
                pBar.setBar(pData.Cur, pData.Max, "/" + ((int)pData.Max).ToString(),
                    pReset: false, pFloat: false, pUpdateText: true, 0.25f);
            }
            catch (System.Exception ex)
            {
                Code.Core.DSDebug.Verbose("[AbilityEnergyBar] 刷新失败: " + ex.Message);
            }
        }
    }
}
