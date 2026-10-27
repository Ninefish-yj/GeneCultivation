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
            Transform cloneRoot = null;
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
                    StripForeignUI(inst);
                    StripResidualWindowComps(inst);
                    // v0.25.65：移除白名单通用剥离（v0.25.64）——克隆源恢复 el 后白名单
                    // 会误删页签布局外壳组件；改用天人精准链（按钮监听清理 + ForcedGeneInput）
                    StripRaceOnlyBehaviours(inst);
                    StripForcedGeneInput(inst);
                    AlignToContainer(inst);
                    cloneRoot = inst.transform;
                    // v0.25.63：克隆体组件审计——激活前一次性输出克隆源路径与克隆体内
                    // 全部 MonoBehaviour 类型清单，主动验证"克隆体=原版页签"，不再靠
                    // NRE 堆栈逐个暴露带出的亚种窗残留
                    try
                    {
                        var srcPath = "null";
                        if (_cloneSource != null)
                        {
                            var cur = _cloneSource; var segs = new System.Collections.Generic.List<string>();
                            while (cur != null && cur.parent != null) { segs.Add(cur.name); cur = cur.parent; if (segs.Count > 8) break; }
                            segs.Reverse(); srcPath = string.Join("/", segs.ToArray());
                        }
                        var mbs = inst.GetComponentsInChildren<MonoBehaviour>(true);
                        var cnames = new System.Collections.Generic.List<string>();
                        foreach (var mb in mbs)
                        {
                            if (mb == null) continue;
                            var sn = mb.GetType().Name;
                            if (!cnames.Contains(sn)) cnames.Add(sn);
                        }
                        DSDebug.Verbose("[GeneCultivation][P3] 克隆源=" + srcPath +
                            " 组件(" + cnames.Count + ")=" + string.Join("/", cnames.ToArray()));
                    }
                    catch { }
                    // v0.25.51：克隆体挂 GeneEditorHost 占位元素（对齐天人武道挂载结构）——
                    // 占位元素带 LayoutElement（200/360），VLG 按它控高容器，克隆体内部布局
                    // 不被触碰；找不到占位（老容器/异常路径）回退直挂容器。
                    Transform hostAnchor = container.Find("GeneEditorHost");
                    if (hostAnchor == null) hostAnchor = container;
                    inst.transform.SetParent(hostAnchor, false);
                    // v0.25.41：容器坐标系对齐原版亚种 transform_content——克隆体原锚点
                    // 直接生效（视觉=原版布局），不再"保持原版 rect"却挂错坐标系。
                    // v0.25.44：布局回滚到 v0.25.34 渲染基线（顶锚贴齐 + 300px 高）——
                    // v0.25.41/43 把容器/克隆体对齐到预制体 transform_content 的 rect，
                    // 但预制体未布局 rect 全 0（srcH=0），套入运行时 → 容器/克隆体塌缩 0 高，
                    // 内容区必然空白（诊断 H=0 eH=0 证实）。v0.25.34 是唯一渲染成功版本
                    // （showGenes OK loci=24）= 强制 300px 高度；恢复该基线，容器保持调用方
                    // BuildContainer 的 stretch+fitter（高度随内容），克隆体顶锚贴齐容器顶部。
                    var instRt = inst.GetComponent<RectTransform>();
                    if (instRt != null)
                    {
                        // v0.25.67：克隆体 rect 优先用原版排布高度（live 克隆 rect 有效，
                        // 保持原版布局数值；自编 360 不是原版布局），fallback（预制体 rect=0）
                        // 再走 v0.25.51 天人 AttachCloneToHost 的 360 基线。
                        float srcH = _sourceElementRt != null ? _sourceElementRt.rect.height : 0f;
                        float layoutH = srcH > 10f ? srcH : 360f;
                        instRt.anchorMin = new Vector2(0f, 1f);
                        instRt.anchorMax = new Vector2(1f, 1f);
                        instRt.pivot = new Vector2(0.5f, 1f);
                        instRt.offsetMin = new Vector2(0f, -layoutH);
                        instRt.offsetMax = Vector2.zero;
                        instRt.anchoredPosition = Vector2.zero;
                        instRt.localScale = Vector3.one;
                        instRt.localRotation = Quaternion.identity;
                        var le = inst.GetComponent<UnityEngine.UI.LayoutElement>();
                        if (le == null) le = inst.AddComponent<UnityEngine.UI.LayoutElement>();
                        le.minHeight = 200f;
                        le.preferredHeight = layoutH;
                        le.flexibleHeight = 0f;
                        le.ignoreLayout = false;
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
                    // v0.25.45：挂载诊断在渲染前设置——v0.25.42 把 rect/可见性诊断放在渲染后，
                    // 覆盖了渲染链 Prefix 的"chrom渲染/showGenes OK"诊断，无法判断渲染是否执行。
                    // 现在提前到渲染前；渲染链 Prefix 最后设置者胜出，截图直接显示渲染真实状态。
                    try
                    {
                        // v0.25.46：世界坐标+Canvas 诊断——showGenes OK（渲染已执行）但画面白板
                        // = 克隆体视觉不可见。打印克隆体/容器/scrollContent 世界坐标（Y 轴）判断
                        // 是否在窗口可视区内；Canvas/CanvasGroup 判断渲染层是否被禁用/透明。
                        var eRt0 = _hostedEditor.GetComponent<RectTransform>();
                        var sRt = container.transform.parent as RectTransform;
                        bool canvasOn = false, cgHidden = false;
                        var cnv = _hostedEditor.GetComponentInParent<Canvas>(true);
                        if (cnv != null) canvasOn = cnv.enabled;
                        var cg = _hostedEditor.GetComponentInParent<CanvasGroup>(true);
                        if (cg != null) cgHidden = cg.alpha < 0.05f || !cg.interactable && !cg.blocksRaycasts;
                        Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 挂载 C=" +
                            (GenomeEditorSession.CurrentNucleus?.chromosomes.Count ?? 0) +
                            " cH=" + (int)container.rect.height +
                            " eH=" + (int)(eRt0 != null ? eRt0.rect.height : -1) +
                            " eW=" + (int)(eRt0 != null ? eRt0.position.y : 0) +
                            " cW=" + (int)container.position.y +
                            " sW=" + (sRt != null ? (int)sRt.position.y : -999) +
                            " cnv=" + (canvasOn ? 1 : 0) + " cgH=" + (cgHidden ? 1 : 0);
                    }
                    catch { }
                    _hostedEditor.gameObject.SetActive(true);   // OnEnable → load() → 我方 Prefix 接管渲染（IsActive=true）
                    // v0.25.34：被动 OnEnable→load() 不可靠（克隆体激活状态/组件 enabled 差异会导致
                    // load 不执行、位点不渲染）。激活后主动调用 load()——会话内所有环节 Prefix 接管，
                    // 绕过原版全局亚种读取，确保渲染链执行。
                    var loadMethod = HarmonyLib.AccessTools.Method(typeof(GeneEditor), "load");
                    if (loadMethod != null) loadMethod.Invoke(_hostedEditor, null);
                    var rebuildRt = _hostedEditor.GetComponent<RectTransform>();
                    if (rebuildRt != null)
                    {
                        // v0.25.36：克隆后强制重建布局——原版 el 内部 VerticalLayoutGroup/ContentSizeFitter
                        // 的 rect 缓存基于预制体，克隆挂载后未刷新会致标题与位点重叠
                        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(rebuildRt);
                        // v0.25.47（移植天人武道 EnsureMainPanelsActive + ConfigureForTabPanel）：
                        // 1) 激活内部结构节点（_transform_chromosomes/_transform_loci/
                        //    _transform_gene_selector）及父链 + 重置 CanvasGroup（alpha/interactable/
                        //    raycast）——"showGenes OK 但画面白板"的最可能原因：位点画在未激活的
                        //    结构节点里，或节点被 CanvasGroup 隐藏。只 SetActive(editor) 不够。
                        // 2) Canvas.ForceUpdateCanvases() 强制刷新渲染层。
                        // 3) 内容 preferred 高度 → 容器高度（天人武道 ApplyScrollContentHeight 口径）。
                        Transform[] anchors =
                        {
                            _hostedEditor.transform,
                            HarmonyLib.AccessTools.Field(typeof(GeneEditor), "_transform_chromosomes")?.GetValue(_hostedEditor) as Transform,
                            HarmonyLib.AccessTools.Field(typeof(GeneEditor), "_transform_loci")?.GetValue(_hostedEditor) as Transform,
                            HarmonyLib.AccessTools.Field(typeof(GeneEditor), "_transform_gene_selector")?.GetValue(_hostedEditor) as Transform
                        };
                        for (int ai = 0; ai < anchors.Length; ai++)
                        {
                            Transform cur = anchors[ai];
                            while (cur != null)
                            {
                                try
                                {
                                    cur.gameObject.SetActive(true);
                                    UnityEngine.CanvasGroup cg = cur.GetComponent<UnityEngine.CanvasGroup>();
                                    if (cg != null)
                                    {
                                        cg.alpha = 1f;
                                        cg.interactable = true;
                                        cg.blocksRaycasts = true;
                                    }
                                }
                                catch { }
                                if (cloneRoot != null && cur == cloneRoot) break;
                                if (cur.parent == null) break;
                                cur = cur.parent;
                            }
                        }
                        // v0.25.66：重建整个 el 根（外壳 VerticalLayoutGroup/fitter）——
                        // 只 rebuild _hostedEditor 不够：el 外壳未重排时染色体/选择器被排到
                        // 不可见位置（用户实测"染色体、基因库都没有"）；重建 el 根后外壳按
                        // 360 容器重新排布，三个区域归位，位点容器高度（lociH=0）顺带恢复
                        try
                        {
                            if (cloneRoot != null)
                                UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(cloneRoot as RectTransform);
                        }
                        catch { }
                        try { UnityEngine.Canvas.ForceUpdateCanvases(); } catch { }
                        // v0.25.70：动态高度对齐天人武道 ApplyScrollContentHeight——
                        // 固定 360 非原版布局（原版内容高=三区域 VLG 自然排布，360 裁剪/压缩
                        // 内容 → 观感非原版：染色体/位点/选择器挤在 360 里、背景错位）；
                        // 渲染链跑完后按克隆体 preferred+28 重设克隆体+占位元素高度（夹取 220-720）
                        try
                        {
                            var elRootRt = cloneRoot as RectTransform;
                            if (elRootRt != null)
                            {
                                UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(elRootRt);
                                float pref = UnityEngine.UI.LayoutUtility.GetPreferredHeight(elRootRt);
                                if (pref < 220f) pref = 220f;
                                if (pref > 720f) pref = 720f;
                                float dynH = pref + 28f;
                                elRootRt.offsetMin = new Vector2(0f, -dynH);
                                elRootRt.offsetMax = Vector2.zero;
                                var leRoot = elRootRt.GetComponent<UnityEngine.UI.LayoutElement>();
                                if (leRoot == null) leRoot = elRootRt.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
                                leRoot.preferredHeight = dynH;
                                leRoot.minHeight = 200f;
                                Transform hostAnchor2 = container.Find("GeneEditorHost");
                                if (hostAnchor2 != null)
                                {
                                    var leHost = hostAnchor2.GetComponent<UnityEngine.UI.LayoutElement>();
                                    if (leHost != null) leHost.preferredHeight = dynH;
                                }
                                UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(container);
                            }
                            UnityEngine.Canvas.ForceUpdateCanvases();
                        }
                        catch { }
                        // v0.25.49：移除手动撑高容器——v0.25.47 设置 container.sizeDelta=preferred+28
                        // 撑大滚动内容导致滚动偏移（sW=935 白板根因之一）；容器高度交还
                        // BuildContainer 的 ContentSizeFitter 自然计算，滚动由 resetScroll 归位。
                    }
                }
                catch (Exception actEx)
                {
                    // v0.25.26：激活触发的渲染链异常在此兜底，不让其冒泡闪退；诊断记录位置
                    Code.Core.DSDebug.Warning("[GeneCultivation][P3] 宿主激活渲染异常: " + actEx.Message);
                    Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 激活异常: " + actEx.Message;
                    return false;
                }
                // v0.25.41：rect 量化诊断——容器/原版源/克隆体锚点坐标一目了然

                // v0.25.48：可见性诊断追加到渲染诊断后（不覆盖）——v0.25.47 移植激活节点/
                // CanvasGroup 后仍白板，说明可见性问题不在激活链；必须拿到克隆体世界坐标判断
                // 是否渲染到窗口可视区外/被 Canvas 隐藏/在窗口底板之下。渲染链诊断（showGenes OK）
                // 保留为前缀，可见性数值追加在同一行，截图一次拿到全部信息。
                string last = Code.Realm.Genome.GenomeBridgeDiag.P3Diag;
                if (last == null || (!last.Contains("showGenes") && !last.Contains("chrom渲染") && !last.Contains("宿主挂载")))
                {
                    last = "[P3] 渲染未触发";
                }
                try
                {
                    var eRt2 = _hostedEditor.GetComponent<RectTransform>();
                    var sRt = container.transform.parent as RectTransform;
                    bool cnvOn = false, cgHid = false;
                    var cnv = _hostedEditor.GetComponentInParent<Canvas>(true);
                    if (cnv != null) cnvOn = cnv.enabled;
                    var cg = _hostedEditor.GetComponentInParent<CanvasGroup>(true);
                    if (cg != null) cgHid = cg.alpha < 0.05f;
                    last += " | eW=" + (int)(eRt2 != null ? eRt2.position.y : 0) +
                        " cW=" + (int)container.position.y +
                        " sW=" + (sRt != null ? (int)sRt.position.y : -999) +
                        " cnv=" + (cnvOn ? 1 : 0) + " cgH=" + (cgHid ? 1 : 0) +
                        " eH=" + (int)(eRt2 != null ? eRt2.rect.height : -1) +
                        " cH=" + (int)container.rect.height;
                }
                catch { }
                Code.Realm.Genome.GenomeBridgeDiag.P3Diag = last;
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
                // v0.25.69：彻底移除 live 克隆（v0.25.67/68 实测闪退——隐藏缓存克隆也崩，
                // 克隆运行时排布的 el 带 live 世界引用/已实例池元素，挂载后空引用）——
                // 回预制体 + el 克隆基线（v0.25.66 稳定不闪）；布局原版化后续另路处理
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
                            // v0.25.65：克隆源 = 含 GeneEditor 的 el 整体（对齐天人武道 PreferGeneEditorRoot）——
                            // el 含页签布局外壳（VG/fitter/间距容器）。v0.25.63 收窄到 GeneEditor 本体
                            // 丢失外壳 → 内部节点直接对 360 容器裸排 → 布局混乱（用户实测）；
                            // v0.25.57 的"内容根"（向上爬）会爬到 tab 容器带相邻区域（PopulationPyramid）。
                            // el 本身不带亚种窗背景（Background 在 tab 容器层外），残留由剥离链清。
                            _cloneSource = el;
                            _sourceElementRt = _cloneSource as RectTransform;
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

        /// <summary>v0.25.67：在窗口（live/prefab 通用）中找 Genetics 页签含 GeneEditor 的
        /// tab 元素（对齐天人 PreferGeneEditorRoot）</summary>
        private static Transform FindGeneticsPanel(Component window)
        {
            if (window == null) return null;
            try
            {
                var tabs = window.GetComponentsInChildren<WindowMetaTab>(true);
                for (int i = 0; i < tabs.Length; i++)
                {
                    var tab = tabs[i];
                    if (tab == null || tab.name != "Genetics") continue;
                    if (tab.tab_elements == null) continue;
                    for (int j = 0; j < tab.tab_elements.Count; j++)
                    {
                        var el = tab.tab_elements[j];
                        if (el == null) continue;
                        if (el.GetComponentInChildren<GeneEditor>(true) != null)
                            return el;
                    }
                }
            }
            catch { }
            return null;
        }

        // ---------- 克隆体处理 ----------

        /// <summary>克隆源收窄：从 GeneEditor 向上爬内容根（对照天人武道已验证逻辑）
        /// 遇 Background/ScrollWindow/SubspeciesWindow 停——内容区之外（亚种窗背景/头像）不进克隆体</summary>
        private static Transform ResolveGeneContentRoot(Transform editorTransform)
        {
            if (editorTransform == null) return null;
            // v0.25.63：克隆源收窄到 GeneEditor 本体（页签组件所在 GameObject + 子树）——
            // 反编译 GeneEditor 字段证明三个区域（_transform_chromosomes/_transform_loci/
            // _transform_gene_selector）+ 两计数文本 + 两选中框全部是其子物体，
            // 克隆本体 = 原版 Genetics 页签精确结构。之前爬到"内容根"（childCount>=2 上爬）
            // 会爬到页签内容容器，把相邻区域组件（PopulationPyramidController 人口金字塔等）
            // 一起包进克隆体 → 激活时 OnEnable 读亚种态 NRE（实测堆栈逐个暴露）。
            var ge = editorTransform.GetComponentInParent<GeneEditor>(true);
            if (ge != null) return ge.transform;
            return editorTransform;
        }

        /// <summary>兜底清理：克隆体残留的背景装饰层（异常路径回退整 el 时防御）</summary>
        private static void StripForeignUI(GameObject inst)
        {
            if (inst == null) return;
            try
            {
                var all = inst.GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    var t = all[i];
                    if (t == null) continue;
                    string n = t.name ?? "";
                    if (n.IndexOf("Background", System.StringComparison.OrdinalIgnoreCase) >= 0)
                        UnityEngine.Object.Destroy(t.gameObject);
                }
            }
            catch { }
        }

        /// <summary>v0.25.59-60：统一剥离克隆体里的原版"窗级残留组件"——
        /// 实测 NRE 堆栈逐个暴露：StatsRowsContainer.OnEnable→showStats→showTaxonomicRank
        /// （重复8次）→ MetaListNoItems.OnEnable→Cities.hasMetas→get_meta_object（重复3次）。
        /// 这类组件在克隆体激活（SetActive）时 OnEnable 读亚种/全局态，单位窗语境下空引用。
        /// 黑名单统一剥（含空态族基类 BaseEmptyListMono 防其他空态组件）；Destroy 组件后
        /// 激活链不再触发其 OnEnable</summary>
        private static readonly System.Type[] ResidualWindowTypes = new System.Type[]
        {
            typeof(ScrollWindow),
            typeof(SubspeciesWindow),
            typeof(WindowMetaElementBase),
            typeof(StatsRowsContainer),
            typeof(TaxonomyRowsContainer),
            typeof(MetaListNoItems),
            typeof(BaseEmptyListMono),
            typeof(GraphController),
            typeof(PopulationPyramidController)
        };
        private static void StripResidualWindowComps(GameObject inst)
        {
            if (inst == null) return;
            for (int i = 0; i < ResidualWindowTypes.Length; i++)
            {
                try
                {
                    var comps = inst.GetComponentsInChildren(ResidualWindowTypes[i], true);
                    for (int j = 0; j < comps.Length; j++)
                        if (comps[j] != null) UnityEngine.Object.Destroy(comps[j]);
                }
                catch { }
            }
        }

        /// <summary>v0.25.65（对齐天人武道 StripRaceOnlyBehaviours）：清理 el 上 random/shuffle/
        /// debug 按钮的监听——克隆进单位窗后这些按钮无意义且可能触发原版亚种操作</summary>
        private static void StripRaceOnlyBehaviours(GameObject host)
        {
            if (host == null) return;
            try
            {
                UnityEngine.UI.Button[] buttons = host.GetComponentsInChildren<UnityEngine.UI.Button>(true);
                for (int i = 0; i < buttons.Length; i++)
                {
                    UnityEngine.UI.Button b = buttons[i];
                    if (b == null) continue;
                    string n = b.gameObject.name ?? "";
                    if (n.IndexOf("random", StringComparison.OrdinalIgnoreCase) >= 0
                        || n.IndexOf("shuffle", StringComparison.OrdinalIgnoreCase) >= 0
                        || n.IndexOf("debug", StringComparison.OrdinalIgnoreCase) >= 0)
                        b.onClick.RemoveAllListeners();
                }
            }
            catch { }
        }

        /// <summary>v0.25.65（对齐天人武道 StripForeignGeneEditorExtras）：清除 el 内
        /// ForcedGeneInput（强制基因输入）残留物体——亚种窗专属，单位窗无意义</summary>
        private static void StripForcedGeneInput(GameObject host)
        {
            if (host == null) return;
            try
            {
                Transform[] all = host.GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    Transform t = all[i];
                    if (t == null) continue;
                    string n = t.name ?? "";
                    if (n.IndexOf("ForcedGeneInput", StringComparison.OrdinalIgnoreCase) < 0) continue;
                    UnityEngine.Object.Destroy(t.gameObject);
                }
            }
            catch { }
        }

        /// <summary>v0.25.64：白名单制通用剥离——静态审计（反编译 GeneEditor 引用链）确定
        /// 页签必需 WorldBox 组件集 = GeneEditor/ChromosomeElement/LocusElement/GeneButton/
        /// DraggableLayoutElement 五类，克隆体内其余所有 WorldBox（Assembly-CSharp）组件均为
        /// 亚种窗残留（PopulationPyramidController/GraphController/StatsRowsContainer/
        /// MetaListNoItems 等全部属此列），一律 DestroyImmediate 立即删除——激活链 SetActive
        /// 前已不存在，不再逐个暴露 NRE；Unity 内置组件（Image/Text/Layout/ScrollRect）保留</summary>
        private static readonly System.Type[] KeepPageTypes = new System.Type[]
        {
            typeof(GeneEditor),
            typeof(ChromosomeElement),
            typeof(LocusElement),
            typeof(GeneButton),
            typeof(DraggableLayoutElement)
        };
        private static void StripForeignBehaviours(GameObject inst)
        {
            if (inst == null) return;
            var mbs = inst.GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = 0; i < mbs.Length; i++)
            {
                var mb = mbs[i];
                if (mb == null) continue;
                var t = mb.GetType();
                string asm;
                try { asm = t.Assembly.GetName().Name ?? ""; }
                catch { continue; }
                if (!asm.Equals("Assembly-CSharp", System.StringComparison.Ordinal)) continue;
                bool keep = false;
                for (int j = 0; j < KeepPageTypes.Length; j++)
                {
                    if (KeepPageTypes[j].IsAssignableFrom(t)) { keep = true; break; }
                }
                if (keep) continue;
                try { UnityEngine.Object.DestroyImmediate(mb); } catch { }
            }
        }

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
