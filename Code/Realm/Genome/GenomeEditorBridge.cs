// ============================================================
// 文件: GenomeEditorBridge.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: P3 渲染批1——Harmony 接管原版 GeneEditor 六方法（A 路：代理基因资产渲染）
// 门禁: 全部 Prefix 以 GenomeEditorSession.IsActive 为开关——false 时 return true（走原版，
//       亚种编辑器零污染）；true 时接管渲染。
// 接管清单（§4.2）：
//   1. loadChromosomes    : 清 pool → 喂会话 Nucleus → 选中第一条
//   2. chromosomeUpdatedEvent : dirty+recalculate → 阻止写回亚种（genesChangedEvent/eventGMO 跳过）；
//                              持久化回写留 P4（点击写入未启用，数据由修炼填点驱动）
//   3. showGenes          : 渲染位点（跳过 _window_subspecies.updateStats，防污染/空引用）
//   4. reloadButtons      : 计数文本改我方口径（已激活/库按钮总数），按钮不隐藏（保持原版观感）
//   5. clickGeneAssetAction : 阻止原版写亚种（点击写入位点 P4 细化；挂载由修炼填点驱动）
//   6. Update             : 选中框跟随（不读 _meta_object，防空引用）
// ============================================================

using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Code.UI;

namespace Code.Realm.Genome
{
    /// <summary>P3 渲染诊断（DebugPanel 屏显小字，手机无日志定位用）</summary>
    public static class GenomeBridgeDiag
    {
        public static string P3Diag = "[P3] 未初始化";
    }

    // ---------- 0. loadGeneButtons ----------
    // v0.25.32：会话内跳过基因库按钮实例化——原版 load() 里 init() 的 loadGeneButtons 遍历
    // 基因库实例化按钮，一旦异常会中断整条 load 链（位点渲染不执行，只剩克隆体静态标题）。
    // 单位基因页签只需要位点网络，基因库按钮区不渲染（与"基因图谱按钮删除"一致）。

    public static class GenomeBridge_LoadGeneButtons
    {
        static bool Prefix(GeneEditor __instance)
        {
            if (!GenomeEditorSession.IsActive) return true;
            // v0.25.66：恢复基因库按钮生成——原版 loadGeneButtons 遍历
            // AssetManager.gene_library.list（全球基因库），不依赖亚种选中态，
            // 单位窗语境安全；之前跳过致基因选择器空白（用户实测"基因库没有"）
            try
            {
                var m = AccessTools.Method(typeof(GeneEditor), "loadGeneButtons");
                if (m != null) m.Invoke(__instance, null);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GeneCultivation][P3] loadGeneButtons 恢复失败: " + e.Message);
            }
            return false;
        }
    }

    // ---------- 1. loadChromosomes ----------

    public static class GenomeBridge_LoadChromosomes
    {
        static bool Prefix(GeneEditor __instance)
        {
            if (!GenomeEditorSession.IsActive) return true;
            if (GenomeEditorSession.CurrentNucleus == null) return true;
            try
            {
                var pool = AccessTools.Field(typeof(GeneEditor), "_pool_elements_chromosomes").GetValue(__instance)
                           as ObjectPoolGenericMono<ChromosomeElement>;
                if (pool == null) return true;
                pool.clear();

                var chromosomes = GenomeEditorSession.CurrentNucleus.chromosomes;
                foreach (var chrom in chromosomes)
                {
                    try
                    {
                        if (chrom == null) continue;
                        var ce = pool.getNext();
                        if (ce == null) continue;
                        ce.show(chrom, __instance.clickChromosome);
                    }
                    catch (Exception chromEx)
                    {
                        Code.Core.DSDebug.Verbose("[GeneCultivation][P3] 染色体渲染跳过: " + chromEx.Message);
                    }
                }
                GenomeBridgeDiag.P3Diag = "[P3] chrom渲染 C=" + chromosomes.Count;
                // v0.25.55：染色体列表高度修复——实测 chr=y=0 h=0 s=0（塌缩，同 loci 根因）：
                // 染色体池元素加 LayoutElement + 强制重建 + 兜底容器高度
                try
                {
                    float chrH = 0f;
                    var ces = __instance.GetComponentsInChildren<ChromosomeElement>(true);
                    foreach (var ce in ces)
                    {
                        if (ce == null) continue;
                        var cr = ce.GetComponent<RectTransform>();
                        if (cr != null && cr.rect.height > 0.1f) { chrH = cr.rect.height; break; }
                    }
                    if (chrH <= 0.1f) chrH = 30f;
                    foreach (var ce in ces)
                    {
                        if (ce == null) continue;
                        var le = ce.GetComponent<UnityEngine.UI.LayoutElement>();
                        if (le == null) le = ce.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
                        le.preferredHeight = chrH;
                        le.flexibleHeight = 0f;
                        le.ignoreLayout = false;
                    }
                    var chrT = AccessTools.Field(typeof(GeneEditor), "_transform_chromosomes")?.GetValue(__instance) as Transform;
                    var chrRt = chrT as RectTransform;
                    if (chrRt != null)
                    {
                        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(chrRt);
                        if (chrRt.rect.height < 1f)
                            chrRt.sizeDelta = new Vector2(chrRt.sizeDelta.x, chromosomes.Count * chrH);
                        UnityEngine.Canvas.ForceUpdateCanvases();
                    }
                }
                catch { }
                if (chromosomes.Count > 0)
                {
                    try { __instance.clickChromosome(chromosomes[0]); }
                    catch (Exception selEx)
                    {
                        Code.Core.DSDebug.Verbose("[GeneCultivation][P3] 首染色体选中失败: " + selEx.Message);
                    }
                }
                return false;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GeneCultivation][P3] loadChromosomes 接管失败: " + e.Message);
                return true;
            }
        }
    }

    // ---------- 2. chromosomeUpdatedEvent ----------

    public static class GenomeBridge_ChromosomeUpdated
    {
        static bool Prefix(GeneEditor __instance)
        {
            if (!GenomeEditorSession.IsActive) return true;
            try
            {
                var sel = AccessTools.Field(typeof(GeneEditor), "_selected_chromosome").GetValue(__instance)
                          as Chromosome;
                if (sel != null)
                {
                    sel.setDirty();
                    sel.recalculate();
                    // 不调用 _meta_object.genesChangedEvent()/eventGMO()——防写回原版亚种
                    // 持久化回写：P4 启用点击写入时按代理→真实基因反查写回 GenomeData
                }
                // 刷新位点与染色体列表（走我方 Prefix）
                AccessTools.Method(typeof(GeneEditor), "showGenes").Invoke(__instance, new object[] { sel });
                AccessTools.Method(typeof(GeneEditor), "loadChromosomes").Invoke(__instance, new object[] { false });
                return false;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GeneCultivation][P3] chromosomeUpdatedEvent 接管失败: " + e.Message);
                return true;
            }
        }
    }

    // ---------- 3. showGenes ----------

    public static class GenomeBridge_ShowGenes
    {
        static bool Prefix(GeneEditor __instance, Chromosome pChromosome)
        {
            if (!GenomeEditorSession.IsActive) return true;
            try
            {
                var pool = AccessTools.Field(typeof(GeneEditor), "_pool_elements_loci").GetValue(__instance)
                           as ObjectPoolGenericMono<LocusElement>;
                if (pool == null || pChromosome == null || pChromosome.genes == null) return true;

                pool.clear();
                var clickDelegate = AccessTools.Method(typeof(GeneEditor), "selectLocus")
                    .CreateDelegate(typeof(LocusClickEvent), __instance) as LocusClickEvent;
                int shown = 0;
                for (int i = 0; i < pChromosome.genes.Count; i++)
                {
                    // v0.25.26：单点位渲染异常降级跳过（不中断整链→防闪退；原版对空位点/扩增位点的
                    // 渲染链（checkSprite 等）在克隆体内有组件引用失效风险，每步隔离）
                    try
                    {
                        GeneAsset pGene = pChromosome.genes[i];
                        if (pGene == null) continue;
                        var next = pool.getNext();
                        if (next == null) continue;
                        next.show(i, pChromosome, pGene, pChromosome.getLocusType(i), clickDelegate);
                        // v0.25.62：补原版 showGenes 漏掉的两个位点回调（对照反编译 GeneEditor.cs）——
                        // ①addElementUnlockedAction(reloadButtons)：元素解锁时刷新计数（AugmentationButton 基类）
                        // ②addChromosomeUpdatedEvent(chromosomeUpdatedEvent)：元素内改基因后刷新面板（LocusElement）
                        // 缺失时"点基因按钮/解锁基因"后计数与面板不更新，与原版交互不一致
                        try { next.addElementUnlockedAction(__instance.reloadButtons); } catch { }
                        try { next.addChromosomeUpdatedEvent(__instance.chromosomeUpdatedEvent); } catch { }
                        shown++;
                    }
                    catch (Exception locusEx)
                    {
                        Code.Core.DSDebug.Verbose("[GeneCultivation][P3] 位点渲染跳过 i=" + i + ": " + locusEx.Message);
                    }
                }
                GenomeBridgeDiag.P3Diag = "[P3] showGenes OK loci=" + pChromosome.genes.Count + " 画=" + shown;
                // v0.25.52 诊断：位点内容可见性——池元素激活数/挂载列表容器高度，
                // 定位"画了但看不见"（克隆体内部布局 vs 容器裁切 vs 元素未激活）
                try
                {
                    var locis = __instance.GetComponentsInChildren<LocusElement>(true);
                    int act = 0;
                    foreach (var l in locis) { if (l != null && l.gameObject.activeInHierarchy) act++; }
                    RectTransform lociRt = null;
                    var lt = AccessTools.Field(typeof(GeneEditor), "_transform_loci")?.GetValue(__instance) as Transform;
                    if (lt != null)
                    {
                        var sr = lt.GetComponentInChildren<UnityEngine.UI.ScrollRect>(true);
                        lociRt = sr != null ? (sr.content as RectTransform) : (lt as RectTransform);
                    }
                    GenomeBridgeDiag.P3Diag += " | LocusEl=" + locis.Length + " act=" + act +
                        " lociH=" + (int)(lociRt != null ? lociRt.rect.height : -1);
                    // v0.25.53：内部三大区域 rect 诊断——染色体列表/位点列表/基因选择器的
                    // 锚点Y+高度+sizeDelta，定位"遗传学/染色体底部重叠"（区域锚点冲突）
                    string Rd(Transform t)
                    {
                        var rt = t as RectTransform;
                        if (rt == null) return "null";
                        return "y=" + (int)rt.anchoredPosition.y + " h=" + (int)rt.rect.height + " s=" + (int)rt.sizeDelta.y;
                    }
                    GenomeBridgeDiag.P3Diag += " | chr=" + Rd(AccessTools.Field(typeof(GeneEditor), "_transform_chromosomes")?.GetValue(__instance) as Transform) +
                        " loci=" + Rd(AccessTools.Field(typeof(GeneEditor), "_transform_loci")?.GetValue(__instance) as Transform) +
                        " sel=" + Rd(AccessTools.Field(typeof(GeneEditor), "_transform_gene_selector")?.GetValue(__instance) as Transform);
                }
                catch { }
                // v0.25.54：位点列表高度修复——实测 lociH=0（24 元素全激活但容器 0 高被裁切）=
                // 克隆体内部复现 cH=0 塌缩根因：池元素（LocusElement）无 LayoutElement →
                // 内部 ContentSizeFitter 算 0 高。给池元素加 LayoutElement（条目高探测或兜底 36）
                // 撑起内部 fitter + 强制重建 + 兜底设 content 高度。
                try
                {
                    float itemH = 0f;
                    var locis2 = __instance.GetComponentsInChildren<LocusElement>(true);
                    foreach (var l in locis2)
                    {
                        if (l == null) continue;
                        var lr = l.GetComponent<RectTransform>();
                        if (lr != null && lr.rect.height > 0.1f) { itemH = lr.rect.height; break; }
                    }
                    if (itemH <= 0.1f) itemH = 36f;
                    foreach (var l in locis2)
                    {
                        if (l == null) continue;
                        var le = l.GetComponent<UnityEngine.UI.LayoutElement>();
                        if (le == null) le = l.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
                        le.preferredHeight = itemH;
                        le.flexibleHeight = 0f;
                        le.ignoreLayout = false;
                    }
                    RectTransform cRt2 = null;
                    var lt2 = AccessTools.Field(typeof(GeneEditor), "_transform_loci")?.GetValue(__instance) as Transform;
                    if (lt2 != null)
                    {
                        var sr2 = lt2.GetComponentInChildren<UnityEngine.UI.ScrollRect>(true);
                        cRt2 = sr2 != null ? (sr2.content as RectTransform) : (lt2 as RectTransform);
                    }
                    if (cRt2 != null)
                    {
                        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(cRt2);
                        if (cRt2.rect.height < 1f)
                            cRt2.sizeDelta = new Vector2(cRt2.sizeDelta.x, pChromosome.genes.Count * itemH);
                        UnityEngine.Canvas.ForceUpdateCanvases();
                    }
                    GenomeBridgeDiag.P3Diag += " itemH=" + (int)itemH +
                        " lociH2=" + (int)(cRt2 != null ? cRt2.rect.height : -1);
                }
                catch { }
                // v0.25.55：位点格子内容诊断——底图/基因按钮激活数与按钮图标 sprite 空数，
                // 定位"格子可见但内容空白"；并读染色体容器实时高度 chrH2（染色体修复验证）
                try
                {
                    int bgOn = 0, btnOn = 0, imgNull = 0, imgTot = 0;
                    var locis3 = __instance.GetComponentsInChildren<LocusElement>(true);
                    foreach (var l in locis3)
                    {
                        if (l == null) continue;
                        if (l.sprite_background != null && l.sprite_background.gameObject.activeInHierarchy) bgOn++;
                        var gbF = AccessTools.Field(typeof(LocusElement), "_gene_button");
                        if (gbF == null) continue;
                        var gbObj = gbF.GetValue(l);
                        var gbGo = (gbObj as Component)?.gameObject ?? (gbObj as GameObject);
                        if (gbGo != null && gbGo.activeInHierarchy)
                        {
                            btnOn++;
                            foreach (var im in gbGo.GetComponentsInChildren<UnityEngine.UI.Image>(true))
                            {
                                imgTot++;
                                if (im.sprite == null) imgNull++;
                            }
                        }
                    }
                    RectTransform chrRt2 = AccessTools.Field(typeof(GeneEditor), "_transform_chromosomes")?.GetValue(__instance) as RectTransform;
                    GenomeBridgeDiag.P3Diag += " bgOn=" + bgOn + " btnOn=" + btnOn +
                        " imgNull=" + imgNull + "/" + imgTot +
                        " chrH2=" + (int)(chrRt2 != null ? chrRt2.rect.height : -1);
                    // v0.25.56：克隆体可见 UI 盘点——列出激活的 Image 元素名，
                    // 确认"头像/蓝色星球"是原版 Genetics 页签应有元素还是克隆带出的多余 UI
                    try
                    {
                        var allImgs = __instance.GetComponentsInChildren<UnityEngine.UI.Image>(true);
                        var uiNames = new System.Collections.Generic.List<string>();
                        foreach (var im in allImgs)
                        {
                            if (im == null || !im.gameObject.activeInHierarchy) continue;
                            if (!uiNames.Contains(im.gameObject.name)) uiNames.Add(im.gameObject.name);
                            if (uiNames.Count >= 14) break;
                        }
                        if (uiNames.Count > 0)
                            GenomeBridgeDiag.P3Diag += " UI=" + string.Join("/", uiNames.ToArray());
                    }
                    catch { }
                }
                catch { }
                // 跳过 _window_subspecies.updateStats()——防亚种窗污染/空引用（§4.2）
                return false;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GeneCultivation][P3] showGenes 接管失败: " + e.Message);
                return true;
            }
        }
    }

    // ---------- 4. reloadButtons ----------

    public static class GenomeBridge_ReloadButtons
    {
        static bool Prefix(GeneEditor __instance)
        {
            if (!GenomeEditorSession.IsActive) return true;
            try
            {
                // 按钮不隐藏（保持原版观感）；计数文本改我方口径：已激活基因/图谱基因
                int activated = 0;
                if (GenomeEditorSession.TargetActor != null)
                {
                    activated = GenomeEffects.GetEffectiveGeneIds(GenomeEditorSession.TargetActor).Count;
                }
                var dict = AccessTools.Field(typeof(GeneEditor), "_dictionary_gene_buttons").GetValue(__instance)
                           as System.Collections.Generic.Dictionary<GeneAsset, GeneButton>;
                int total = dict != null ? dict.Count : 0;
                if (__instance.genome_counter_text != null)
                {
                    __instance.genome_counter_text.text = activated + "/" + total;
                }
                // v0.25.58：_text_unlocked_genes（原版"可用基因/按钮总数"）同样接管——
                // 之前拦截原版 reloadButtons 后该文本不再更新，残留预制体旧值（实测 10/10），
                // 改为模组实时口径（已激活基因/图谱基因总数），与 genome_counter_text 一致
                try
                {
                    var utF = AccessTools.Field(typeof(GeneEditor), "_text_unlocked_genes");
                    var ut = utF != null ? utF.GetValue(__instance) as UnityEngine.UI.Text : null;
                    if (ut != null) ut.text = activated + "/" + total;
                }
                catch { }
                return false;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GeneCultivation][P3] reloadButtons 接管失败: " + e.Message);
                return true;
            }
        }
    }

    // ---------- 5. clickGeneAssetAction ----------

    public static class GenomeBridge_ClickGeneAsset
    {
        static bool Prefix()
        {
            // 会话激活时阻止原版写入亚种；点击写入位点 P4 细化（挂载由修炼填点驱动）
            if (!GenomeEditorSession.IsActive) return true;
            return false;
        }
    }

    // ---------- 5b. 调试按钮门禁（克隆体上的 randomize/shuffle 按钮不得写回亚种） ----------

    public static class GenomeBridge_DebugRandomize
    {
        static bool Prefix() => !GenomeEditorSession.IsActive;
    }

    public static class GenomeBridge_DebugShuffle
    {
        static bool Prefix() => !GenomeEditorSession.IsActive;
    }

    // ---------- 5c. 基因系统窗口关闭 → 结束会话（防会话残留污染亚种编辑器） ----------

    public static class GenomeBridge_WindowClose
    {
        static void Prefix(ScrollWindow __instance)
        {
            try
            {
                if (Code.UI.GeneEditorWindow.IsOwned(__instance))
                    GenomeEditorSession.EndSession();
            }
            catch { }
        }
    }

    // ---------- 6. Update ----------

    public static class GenomeBridge_Update
    {
        static bool Prefix(GeneEditor __instance)
        {
            if (!GenomeEditorSession.IsActive) return true;
            try
            {
                var selLocus = AccessTools.Field(typeof(GeneEditor), "_selected_locus").GetValue(__instance)
                               as LocusElement;
                var selChrom = AccessTools.Field(typeof(GeneEditor), "_selected_chromosome").GetValue(__instance)
                               as Chromosome;
                if (selChrom == null) return false;   // 会话内无选中染色体，不渲染选中框

                if (__instance.selection_gene_asset != null)
                    __instance.selection_gene_asset.gameObject.SetActive(selLocus != null);
                if (__instance.selection_locus != null)
                    __instance.selection_locus.gameObject.SetActive(selLocus != null);

                if (selLocus != null)
                {
                    if (__instance.selection_locus != null)
                        __instance.selection_locus.transform.position = selLocus.transform.position;
                    var btn = GetCurrentGeneAssetButton(__instance, selLocus);
                    if (__instance.selection_gene_asset != null && btn != null)
                        __instance.selection_gene_asset.transform.position = btn.transform.position;
                }
                return false;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GeneCultivation][P3] Update 接管失败: " + e.Message);
                return true;
            }
        }

        private static GeneButton GetCurrentGeneAssetButton(GeneEditor __instance, LocusElement selLocus)
        {
            try
            {
                var gene = selLocus.getGeneAsset();
                if (gene == null) return null;
                var dict = AccessTools.Field(typeof(GeneEditor), "_dictionary_gene_buttons").GetValue(__instance)
                           as System.Collections.Generic.Dictionary<GeneAsset, GeneButton>;
                if (dict != null && dict.ContainsKey(gene)) return dict[gene];
            }
            catch (Exception) { }
            return null;
        }
    }
}
