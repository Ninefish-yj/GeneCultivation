// ============================================================
// 文件: GenomeEditorHost.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: P3 渲染批2——单位窗基因页签宿主：克隆原版 GeneEditor 挂载到页签容器
// 克隆路径（P0 定稿 R1）：
//   - 克隆源 = WindowPreloader.getWindowPrefab("subspecies") → Genetics 页签
//     （WindowMetaTab.gameObject.name=="Genetics"）内含 GeneEditor 的 tab 元素根
//   - Instantiate 到页签容器 → 剥离 ScrollWindow/SubspeciesWindow/WindowMetaElementBase
//     （离开亚种窗会 NRE）→ 顶锚贴齐 + LayoutElement 控高 → SetActive(true) 触发 OnEnable→load()
//   - 禁止重置 _initialized（否则 _dictionary_gene_buttons 重复 Add）
// 会话：挂载时 GenomeEditorSession.SetTarget(actor)；隐藏时 EndSession（门禁回归：亚种编辑器零污染）
// 回退：克隆失败时回退自绘视图（UnitGeneTabPanel.Render 保底，不空屏）
// ============================================================

using System;
using UnityEngine;
using UnityEngine.UI;
using Code.Core;
using Code.Realm.Genome;

namespace Code.UI
{
    /// <summary>原版 GeneEditor 克隆宿主（页签容器）</summary>
    public static class GenomeEditorHost
    {
        private static bool _sourcePrepared = false;
        private static Transform _cloneSource;      // Genetics 页签内含 GeneEditor 的元素根
        private static GeneEditor _hostedEditor;    // 当前宿主实例（克隆体）
        private static RectTransform _sourceContentRt;  // 原版亚种窗 transform_content（克隆体 rect 的基准坐标系，v0.25.41）
        private static RectTransform _sourceElementRt;  // 克隆源 el 的原版 rect（锚点/位置/尺寸全量，v0.25.43 位置对齐基准）

        /// <summary>挂载原版 GeneEditor 并绑定会话到目标单位（幂等；失败返回 false）</summary>
        public static bool EnsureHost(Actor actor, RectTransform container)
        {
            if (actor == null || container == null) return false;
            try
            {
                // 会话绑定必须先于克隆体激活：克隆体 Instantiate 即激活 → OnEnable → load()。
                // 若此时 Session 未绑定（IsActive=false）会走原版 loadChromosomes/showGenes，
                // 读全局 _meta_object（未选中亚种为 null）/ null _window_subspecies → NRE
                // （v0.24.9 实机堆栈：GeneEditor.load ← EnsureHost ← 基因按钮，日志 NRE 先于会话绑定）
                if (!GenomeEditorSession.SetTarget(actor))
                {
                    Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] SetTarget失败";
                    return false;
                }

                if (!_sourcePrepared)
                {
                    _sourcePrepared = true;
                    PrepareCloneSource();
                }
                if (_cloneSource == null) return false;

                if (_hostedEditor == null)
                {
                    // 关键时序（v0.25.21 移植自 v0.25.2）：Instantiate 的瞬间克隆体内所有组件
                    // OnEnable 连锁执行。若直接实例化到容器，WindowMetaElement`2 等组件未剥离
                    // 即触发 OnEnable → 读亚种全局态 NRE（v0.25.1/v0.25.20 实机堆栈）。
                    // 因此：实例化到「非激活」临时父（OnEnable 不触发）→ 剥离 → 挂容器（保持 inactive）→ 由调用方 SetActive(true) 触发。
                    var tmp = new GameObject("[GC]HostTmp", typeof(RectTransform));
                    tmp.SetActive(false);
                    GameObject inst = UnityEngine.Object.Instantiate(_cloneSource.gameObject, tmp.transform, false);
                    inst.SetActive(false);
                    UnityEngine.Object.Destroy(tmp);   // 帧末销毁；inst 已显式 inactive，脱离后不会激活
                    StripWindowComponents(inst);
                    AlignToContainer(inst);
                    inst.transform.SetParent(container, false);
                    // v0.25.41：容器坐标系对齐原版亚种 transform_content——克隆体原锚点
                    // 直接生效（视觉=原版布局），不再"保持原版 rect"却挂错坐标系。
                    if (_sourceContentRt != null)
                    {
                        container.anchorMin = _sourceContentRt.anchorMin;
                        container.anchorMax = _sourceContentRt.anchorMax;
                        container.pivot = _sourceContentRt.pivot;
                        container.sizeDelta = _sourceContentRt.sizeDelta;
                        container.anchoredPosition = _sourceContentRt.anchoredPosition;
                    }
                    // v0.25.43：克隆体 rect 显式恢复原版原值——克隆虽继承源 rect，
                    // 但挂载/布局刷新可能有隐式改动；锚点/位置/尺寸全量还原到原版，
                    // 在原版坐标系（容器已对齐 transform_content）下视觉=原版位置。
                    var instRt = inst.GetComponent<RectTransform>();
                    if (instRt != null && _sourceElementRt != null)
                    {
                        instRt.anchorMin = _sourceElementRt.anchorMin;
                        instRt.anchorMax = _sourceElementRt.anchorMax;
                        instRt.pivot = _sourceElementRt.pivot;
                        instRt.sizeDelta = _sourceElementRt.sizeDelta;
                        instRt.anchoredPosition = _sourceElementRt.anchoredPosition;
                    }
                    _hostedEditor = inst.GetComponentInChildren<GeneEditor>(true);
                    if (_hostedEditor == null)
                    {
                        DSDebug.Warning("[GeneCultivation][P3] 克隆体未找到 GeneEditor，回退自绘");
                        Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 克隆无GeneEditor";
                        return false;
                    }
                }

                try
                {
                    _hostedEditor.gameObject.SetActive(true);   // OnEnable → load() → 我方 Prefix 接管渲染（IsActive=true）
                    // v0.25.34：被动 OnEnable→load() 不可靠（克隆体激活状态/组件 enabled 差异会导致
                    // load 不执行、位点不渲染）。激活后主动调用 load()——会话内所有环节 Prefix 接管，
                    // 绕过原版全局亚种读取，确保渲染链执行。
                    var loadMethod = HarmonyLib.AccessTools.Method(typeof(GeneEditor), "load");
                    if (loadMethod != null) loadMethod.Invoke(_hostedEditor, null);
                    // v0.25.36：克隆后强制重建布局——原版 el 内部 VerticalLayoutGroup/ContentSizeFitter
                    // 的 rect 缓存基于预制体，克隆挂载后未刷新会致标题与位点重叠
                    var rebuildRt = _hostedEditor.GetComponent<RectTransform>();
                    if (rebuildRt != null) UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(rebuildRt);
                }
                catch (Exception actEx)
                {
                    // v0.25.26：激活触发的渲染链异常在此兜底，不让其冒泡闪退；诊断记录位置
                    Code.Core.DSDebug.Warning("[GeneCultivation][P3] 宿主激活渲染异常: " + actEx.Message);
                    Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 激活异常: " + actEx.Message;
                    return false;
                }
                // v0.25.41：rect 量化诊断——容器/原版源/克隆体锚点坐标一目了然
                string rectDiag = "rect无";
                try
                {
                    var eRt = _hostedEditor.GetComponent<RectTransform>();
                    rectDiag = "锚" + container.anchorMin.x.ToString("0.0") + "-" + container.anchorMax.x.ToString("0.0") +
                        " H=" + (int)container.rect.height + " P=" + (int)container.anchoredPosition.y +
                        " | srcH=" + (_sourceContentRt != null ? (int)_sourceContentRt.rect.height : -1) +
                        " | eH=" + (int)(eRt != null ? eRt.rect.height : -1);
                    if (eRt != null && _sourceElementRt != null)
                    {
                        rectDiag += " | ePos=" + (int)eRt.anchoredPosition.x + "," + (int)eRt.anchoredPosition.y +
                            " srcPos=" + (int)_sourceElementRt.anchoredPosition.x + "," + (int)_sourceElementRt.anchoredPosition.y;
                    }
                }
                catch { }
                // v0.25.42：克隆体可见性检查——activeInHierarchy 确认克隆体真的在显示树里，
                // 容器高度 >0 确认没有塌缩（v0.25.41 容器锚点对齐原版后可能高度为 0 → 内容区空）
                string visDiag = "?";
                try
                {
                    var eRt2 = _hostedEditor.GetComponent<RectTransform>();
                    bool eOn = _hostedEditor.gameObject.activeInHierarchy;
                    bool cOn = container.gameObject.activeInHierarchy;
                    visDiag = "Eact=" + (eOn ? 1 : 0) + " Con=" + (cOn ? 1 : 0) +
                        " eH=" + (int)(eRt2 != null ? eRt2.rect.height : -1) +
                        " cH=" + (int)container.rect.height;
                }
                catch { }
                Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] C=" +
                    (GenomeEditorSession.CurrentNucleus?.chromosomes.Count ?? 0) + " " + rectDiag + " | " + visDiag;
                return true;
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation][P3] GenomeEditorHost 挂载异常: " + e.Message);
                return false;
            }
        }

        /// <summary>隐藏宿主并结束会话</summary>
        public static void HideHost()
        {
            if (_hostedEditor != null)
            {
                try { _hostedEditor.gameObject.SetActive(false); } catch (Exception) { }
            }
            GenomeEditorSession.EndSession();
        }

        // ---------- 克隆源准备（懒加载一次） ----------

        private static void PrepareCloneSource()
        {
            try
            {
                // WindowPreloader.getWindowPrefab 是 private static → 反射调用
                var m = HarmonyLib.AccessTools.Method(typeof(WindowPreloader), "getWindowPrefab");
                if (m == null) return;
                var prefab = m.Invoke(null, new object[] { "subspecies" }) as ScrollWindow;
                if (prefab == null || prefab.tabs == null) return;
                // v0.25.41：克隆体原锚点/位置是「相对亚种 transform_content」定义的；
                // 记录原版内容区 rect，挂载时把我们的容器对齐到同一坐标系（否则位置偏移）。
                var srcContent = prefab.transform_content as RectTransform;
                if (srcContent != null) _sourceContentRt = srcContent;

                // 找 Genetics 页签（tab 元素根 = 含 GeneEditor 者）
                var tabs = prefab.tabs.transform.FindAllRecursive<WindowMetaTab>();
                foreach (var tab in tabs)
                {
                    if (tab == null || tab.name != "Genetics") continue;
                    foreach (var el in tab.tab_elements)
                    {
                        if (el == null) continue;
                        if (el.GetComponentInChildren<GeneEditor>(true) != null)
                        {
                            _cloneSource = el;
                            _sourceElementRt = el as RectTransform;
                            DSDebug.Verbose("[GeneCultivation][P3] 克隆源就绪: " + el.name);
                            return;
                        }
                    }
                }
                DSDebug.Warning("[GeneCultivation][P3] 未找到 Genetics 页签 GeneEditor 克隆源");
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation][P3] 克隆源准备失败: " + e.Message);
            }
        }

        // ---------- 克隆体处理 ----------

        /// <summary>剥离亚种窗专属组件（离开亚种窗会 NRE）；_initialized 禁止重置</summary>
        private static void StripWindowComponents(GameObject inst)
        {
            var scrolls = inst.GetComponentsInChildren<ScrollWindow>(true);
            foreach (var c in scrolls) UnityEngine.Object.Destroy(c);
            var subspecies = inst.GetComponentsInChildren<SubspeciesWindow>(true);
            foreach (var c in subspecies) UnityEngine.Object.Destroy(c);
            var metaBases = inst.GetComponentsInChildren<WindowMetaElementBase>(true);
            foreach (var c in metaBases) UnityEngine.Object.Destroy(c);
        }

        /// <summary>挂载对齐（v0.25.39 原版布局对齐）
        /// 反编译核对：原版 Genetics 页签内容元素直接挂 transform_content，不改造锚点/尺寸，
        /// 内容高度由 ScrollRectExtended 自行计算（原版不截断机制）。之前强制改克隆体锚点/
        /// 高度（300/700）触发内部布局重排破坏位点渲染——彻底移除强改，克隆体保持原版 rect，
        /// 仅强制重建布局（防标题/位点重叠），超高由 ScrollWindow 滚动查看。</summary>
        private static void AlignToContainer(GameObject inst)
        {
            var rt = inst.GetComponent<RectTransform>();
            if (rt != null) UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
        }
    }
}
