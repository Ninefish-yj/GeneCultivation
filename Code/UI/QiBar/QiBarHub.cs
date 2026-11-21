// ============================================================
// 单位窗·气力条统一管理（v0.56.0）
//
// 设计目标（针对《超神机械师》两个气力条不统一管理的问题）：
//   1. 一处取值  —— QiBarData.Of
//   2. 一处建条  —— EnsureBar（配色/图标/布局/tooltip 清理只在这里做）
//   3. 一处刷新  —— RefreshAll（所有宿主的所有条同一帧同一份数据）
//   4. 一处可见  —— QiBarData.Visible
//   5. 一处清理  —— Detach / ClearAll（宿主销毁、切世界统一收口）
// 宿主（SelectedUnitTab / UnitBarsElement）只报告"容器 + 模板"，不写任何数值逻辑。
// 同一容器只挂一条（以容器 instanceId 去重），杜绝父级重复注入。
// ============================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI
{
    /// <summary>气力条统一注册表：宿主登记 → 建条 → 刷新 → 清理，全部单点。</summary>
    public static class QiBarHub
    {
        /// <summary>气力条对象名（同一容器内以此去重）。</summary>
        public const string BarName = "gc_qi_bar";

        private sealed class Entry
        {
            public Component Host;      // 宿主（SelectedUnitTab / UnitBarsElement），仅用于 Detach 定位
            public Transform Parent;    // 条所在容器
            public StatBar Bar;
        }

        private static readonly Dictionary<int, Entry> _bars = new Dictionary<int, Entry>(4);
        private static bool _lifecycleHooked;
        private static bool _busy;   // 防重入：布局重建可能回调 showStatsRows

        /// <summary>已登记的气力条数量（诊断用）。</summary>
        public static int Count => _bars.Count;

        /// <summary>
        /// 宿主入口：保证该容器有且仅有一条气力条，并立即用当前单位刷新。
        /// 模板由宿主传入（优先 mana，其次 stamina），缺失时尝试从容器内自找。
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

                Apply(entry.Bar, QiBarData.Of(pActor));
            }
            catch (System.Exception ex)
            {
                Code.Core.DSDebug.Verbose("[QiBar] 挂载失败: " + ex.Message);
            }
            finally
            {
                _busy = false;
            }
        }

        /// <summary>统一刷新：所有宿主的所有气力条都用同一份数据，无效条目顺手摘除。</summary>
        public static void RefreshAll(Actor pActor)
        {
            if (_bars.Count == 0) return;
            QiBarData data = QiBarData.Of(pActor);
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
                Code.Core.DSDebug.Verbose("[QiBar] 摘除失败: " + ex.Message);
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
                Code.Core.DSDebug.Verbose("[QiBar] 清理异常: " + ex.Message);
            }
            _bars.Clear();
        }

        // ---------------- 内部 ----------------

        private static void HookLifecycle()
        {
            if (_lifecycleHooked) return;
            _lifecycleHooked = true;
            try { Code.Core.LifecycleRegistry.RegisterWorldLoaded("qibar.clear_all", ClearAll); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[QiBar] 生命周期注册失败: " + ex.Message); }

            // 配置开关：关闭时由 UI 层自己收条（Core 不反向依赖 UI）
            try { Code.Core.GeneCultivationConfig.OnQiBarSettingChanged = HandleSettingChanged; }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[QiBar] 配置订阅失败: " + ex.Message); }
        }

        private static void HandleSettingChanged()
        {
            if (!Code.Core.GeneCultivationConfig.EnableQiBar) ClearAll();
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
                Code.Core.DSDebug.Verbose("[QiBar] 上色失败: " + ex.Message);
            }
        }

        /// <summary>隐藏复制来的法力图标（蓝瓶），避免"气力条顶着法力图标"的误导。</summary>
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
                Code.Core.DSDebug.Verbose("[QiBar] 清理残留失败: " + ex.Message);
            }
        }

        /// <summary>唯一写入点：可见性 + 数值，所有宿主都走这里。</summary>
        private static void Apply(StatBar pBar, QiBarData pData)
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
                Code.Core.DSDebug.Verbose("[QiBar] 刷新失败: " + ex.Message);
            }
        }
    }
}
