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
    // v0.25.76：改为**逐条创建 + 单条隔离**的等价实现。
    // 实测（Player.log）：反射调用原版 loadGeneButtons 抛 TargetInvocationException
    // （"Exception has been thrown by the target of an invocation."），原版是整段 try 失败即
    // 全灭 → 基因选择器一个按钮都没有（用户长期反馈的"基因库没有"）。原版逻辑本身没变，
    // 只是把循环体逐条 try/catch：坏一条不影响其余，且能打出真正的 InnerException。

    public static class GenomeBridge_LoadGeneButtons
    {
        /// <summary>本轮创建的基因按钮数（诊断用）</summary>
        public static int LastCreated = 0;
        /// <summary>本轮创建失败的基因 id（诊断用，最多记 3 个）</summary>
        public static string LastError = "";

        static bool Prefix(GeneEditor __instance)
        {
            // v0.47.48：非会话时也兜住原版 NRE——原版 Update 在"选中位点有基因、但按钮字典里没有"时
            // getCurrentGeneAssetButton() 返回 null，随后直接 .transform 空引用（实测每帧刷屏、FPS 掉到 21）。
            if (!GenomeEditorSession.IsActive) return true;
            LastCreated = 0;
            LastError = "";
            // v0.26.7：35 原素基因先注册进原版基因库——选择器按钮按库内条目创建，
            // 注册后候选列表直接出现模组基因（可点选/可拖拽/带图标）
            GeneLibraryRegistrar.EnsureRegistered();
            try
            {
                var dict = AccessTools.Field(typeof(GeneEditor), "_dictionary_gene_buttons")
                    .GetValue(__instance) as System.Collections.Generic.Dictionary<GeneAsset, GeneButton>;
                var prefabBtn = AccessTools.Field(typeof(GeneEditor), "_prefab_gene_button")
                    .GetValue(__instance) as GeneButton;
                var parent = AccessTools.Field(typeof(GeneEditor), "_transform_gene_selector")
                    .GetValue(__instance) as Transform;
                if (dict == null || prefabBtn == null || parent == null)
                {
                    LastError = "dict/prefab/parent=null";
                    Debug.LogWarning("[GeneCultivation][P3] loadGeneButtons 前置缺失: dict=" + (dict != null) +
                        " prefab=" + (prefabBtn != null) + " parent=" + (parent != null));
                    return false;
                }

                var lib = AssetManager.gene_library;
                if (lib == null || lib.list == null) { LastError = "library=null"; return false; }

                int fail = 0;
                foreach (var item in lib.list)
                {
                    if (item == null || item.is_empty) continue;
                    if (dict.ContainsKey(item)) continue;      // 幂等：重复调用不重复建
                    try
                    {
                        var btn = UnityEngine.Object.Instantiate(prefabBtn, parent);
                        dict.Add(item, btn);
                        btn.load(item);                         // 原版：TraitButton.load → sprite/outline
                        btn.is_editor_button = true;
                        btn.addElementUnlockedAction(__instance.reloadButtons);
                        btn.addGeneClickCallback(__instance.clickGeneAssetAction);
                        var drag = btn.GetComponent<DraggableLayoutElement>();
                        if (drag != null) drag.enabled = item.isAvailable();
                        LastCreated++;
                    }
                    catch (Exception one)
                    {
                        fail++;
                        if (LastError.Length < 80)
                            LastError += (LastError.Length > 0 ? "," : "") + item.id + ":" + one.GetType().Name;
                    }
                }
                if (fail > 0)
                    Debug.LogWarning("[GeneCultivation][P3] loadGeneButtons 单条失败 " + fail +
                        " 条（已建 " + LastCreated + "）：" + LastError);
            }
            catch (Exception e)
            {
                LastError = e.GetType().Name + ":" + (e.InnerException != null ? e.InnerException.Message : e.Message);
                Debug.LogWarning("[GeneCultivation][P3] loadGeneButtons 接管失败: " + LastError);
            }
            return false;
        }
    }

    // ---------- 1. loadChromosomes ----------

    public static class GenomeBridge_LoadChromosomes
    {
        static bool Prefix(GeneEditor __instance)
        {
            // v0.47.48：非会话时也兜住原版 NRE——原版 Update 在"选中位点有基因、但按钮字典里没有"时
            // getCurrentGeneAssetButton() 返回 null，随后直接 .transform 空引用（实测每帧刷屏、FPS 掉到 21）。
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
                // v0.25.74：撤销 v0.25.55「给 ChromosomeElement 强加 LayoutElement + 手改
                // content 高度」的补丁。预制体实测：content_chromosomes 自带
                // GridLayoutGroupExtended(cell=26×40, spacing=0, UpperCenter)，格子尺寸由
                // Grid 决定，LayoutElement 会与 Grid 冲突；高度也由 Grid 的 preferred 提供，
                // 只要父链（占位 VLG → 容器 VLG）在算，无需手改。原补丁是为绕开
                // v0.25.72/73 的 0 高断链而加，属污染（交接单登记为已撤销）。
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
            // v0.47.48：非会话时也兜住原版 NRE——原版 Update 在"选中位点有基因、但按钮字典里没有"时
            // getCurrentGeneAssetButton() 返回 null，随后直接 .transform 空引用（实测每帧刷屏、FPS 掉到 21）。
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
                // v0.25.74：撤销 v0.25.54「给 LocusElement 强加 LayoutElement(prefH=36) + 手改
                // content 高度」的补丁。预制体实测：content_loci 自带
                // GridLayoutGroupExtended(cell=25×25, spacing=(6,5), padding top/bottom=5,
                // UpperCenter) —— 格子尺寸/行高/区高全部由 Grid 的 preferred 提供；
                // 强加 LayoutElement 会与 Grid 冲突（格子被撑到 36），手改 content 高度
                // 又会覆盖 Grid 的行数计算。原补丁是为绕开 v0.25.72/73 的 0 高断链而加。
                try
                {
                    RectTransform cRt2 = null;
                    var lt2 = AccessTools.Field(typeof(GeneEditor), "_transform_loci")?.GetValue(__instance) as Transform;
                    if (lt2 != null)
                    {
                        var sr2 = lt2.GetComponentInChildren<UnityEngine.UI.ScrollRect>(true);
                        cRt2 = sr2 != null ? (sr2.content as RectTransform) : (lt2 as RectTransform);
                    }
                    GenomeBridgeDiag.P3Diag += " lociH2=" + (int)(cRt2 != null ? cRt2.rect.height : -1);
                }
                catch { }
                // v0.25.75：位点内容诊断瘦身——v0.25.55/56 的版本会遍历每个位点里的全部
                // Image（每个位点 7+ 张）并对整棵 el 做一次 GetComponentsInChildren<Image>
                // 再拼字符串，单次 showGenes 就多扫上千个对象；页签每次点击都会触发一次
                // load→showGenes，属于"点了就卡"的放大器。这里只保留两个激活计数。
                try
                {
                    int bgOn = 0, btnOn = 0;
                    var locis3 = __instance.GetComponentsInChildren<LocusElement>(true);
                    var gbF = AccessTools.Field(typeof(LocusElement), "_gene_button");
                    foreach (var l in locis3)
                    {
                        if (l == null) continue;
                        if (l.sprite_background != null && l.sprite_background.gameObject.activeInHierarchy) bgOn++;
                        if (gbF == null) continue;
                        var gbObj = gbF.GetValue(l);
                        var gbGo = (gbObj as Component)?.gameObject ?? (gbObj as GameObject);
                        if (gbGo != null && gbGo.activeInHierarchy) btnOn++;
                    }
                    RectTransform chrRt2 = AccessTools.Field(typeof(GeneEditor), "_transform_chromosomes")?.GetValue(__instance) as RectTransform;
                    GenomeBridgeDiag.P3Diag += " bgOn=" + bgOn + " btnOn=" + btnOn +
                        " chrH2=" + (int)(chrRt2 != null ? chrRt2.rect.height : -1);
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
            // v0.47.48：非会话时也兜住原版 NRE——原版 Update 在"选中位点有基因、但按钮字典里没有"时
            // getCurrentGeneAssetButton() 返回 null，随后直接 .transform 空引用（实测每帧刷屏、FPS 掉到 21）。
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

    // ---------- 5. clickGeneAssetAction（v0.25.87 P4：会话内写回） ----------

    public static class GenomeBridge_ClickGeneAsset
    {
        /// <summary>
        /// 会话内点击基因资产 → 写入**会话核型**（当前单位），绝不写原版亚种。
        /// 原版语义：clickGeneAssetAction(GeneAsset) →
        ///   `_selected_chromosome.setGene(asset, _selected_locus.locus_index)` → chromosomeUpdatedEvent()
        /// 会话对应：同样的 setGene 写在 CurrentNucleus 的 Chromosome 上；刷新走已被接管的
        /// chromosomeUpdatedEvent（setDirty+recalculate+showGenes+loadChromosomes，不触亚种事件）。
        /// 持久化：即时 GenomeData.SaveChromosomes（重载后编辑保留，不依赖会话正常结束）。
        /// </summary>
        static bool Prefix(GeneEditor __instance, GeneAsset pGeneAsset)
        {
            if (!GenomeEditorSession.IsActive) return true;      // 非会话：原版行为
            try
            {
                if (__instance == null || pGeneAsset == null) return false;

                // _selected_locus / _selected_chromosome 是原版 private 字段（公有化前 private），
                // 与 GenomeBridge_ChromosomeUpdated 同款 AccessTools 读取。
                var locus = AccessTools.Field(typeof(GeneEditor), "_selected_locus")
                    .GetValue(__instance) as LocusElement;
                var chrom = AccessTools.Field(typeof(GeneEditor), "_selected_chromosome")
                    .GetValue(__instance) as Chromosome;

                // 未选位点/染色体：原版 clickGeneAssetAction 同样不做任何事 → 放行（无副作用）
                if (locus == null || chrom == null) return true;
                // 基因不可用：原版同样无操作 → 放行（同时避免进入 premium 弹窗分支）
                if (!pGeneAsset.isAvailable()) return true;

                int locusIndex = locus.locus_index;
                if (locusIndex < 0) return true;

                // ① 写入会话核型（与原版 setGene 同语义，只是对象是会话染色体）
                chrom.setGene(pGeneAsset, locusIndex);

                // ② 会话内刷新（Prefix 已接管，不调用亚种 genesChangedEvent/eventGMO）
                try { __instance.chromosomeUpdatedEvent(); }
                catch (Exception rEx) { Debug.LogWarning("[GeneCultivation][P4] 会话刷新失败: " + rEx.Message); }

                // ③ 即时落盘：会话染色体序号 → GenomeChromosome.Loci[位点].GeneId
                try
                {
                    var nucleus = GenomeEditorSession.CurrentNucleus;
                    var actor = GenomeEditorSession.TargetActor;
                    int chromIndex = nucleus != null ? nucleus.chromosomes.IndexOf(chrom) : -1;
                    if (actor != null && chromIndex >= 0)
                        PersistLocusEdit(actor, chromIndex, locusIndex, pGeneAsset.id);
                }
                catch (Exception pEx) { Debug.LogWarning("[GeneCultivation][P4] 写回落盘失败: " + pEx.Message); }

                return false;   // 拦截：绝不落到原版亚种写入路径
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GeneCultivation][P4] clickGeneAsset 接管失败: " + e.Message);
                return false;   // 会话内仍拦截，防污染亚种
            }
        }

        /// <summary>会话编辑 → 单位基因组：原位改 GeneId（保留 ExprLevel），写既有存档键</summary>
        private static void PersistLocusEdit(Actor actor, int chromIndex, int locusIndex, string geneId)
        {
            var list = GenomeData.GetChromosomes(actor);
            if (list == null || chromIndex < 0 || chromIndex >= list.Count) return;
            list[chromIndex].SetLocusGene(locusIndex, geneId);
            GenomeData.SaveChromosomes(actor, list);
            GenomeBridgeDiag.P3Diag = "[P4] 写回 chrom=" + chromIndex + " locus=" + locusIndex + " gene=" + geneId;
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
            // v0.47.48：非会话时也兜住原版 NRE——原版 Update 在"选中位点有基因、但按钮字典里没有"时
            // getCurrentGeneAssetButton() 返回 null，随后直接 .transform 空引用（实测每帧刷屏、FPS 掉到 21）。
            if (!GenomeEditorSession.IsActive) return NonSessionGuard(__instance);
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

                // v0.45.53：选中基因详情面板（KeyValueFieldStats 风格，替代文字重叠的旧样式）
                Code.UI.GeneDetailPanel.Tick(__instance);

                return false;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GeneCultivation][P3] Update 接管失败: " + e.Message);
                return true;
            }
        }
        /// <summary>非会话时的空引用兜底：有按钮交给原版，没按钮就跑安全版（只跟选中框）</summary>
        /// <summary>清掉原版选中引用（对已销毁的 Unity 对象必须清，否则原版 Update 会访问已释放指针）</summary>
        private static void ClearSelection(GeneEditor ed)
        {
            try { AccessTools.Field(typeof(GeneEditor), "_selected_locus")?.SetValue(ed, null); } catch (Exception) { }
            try { AccessTools.Field(typeof(GeneEditor), "_selected_chromosome")?.SetValue(ed, null); } catch (Exception) { }
        }
        private static bool NonSessionGuard(GeneEditor ed)
        {
            try
            {
                var selLocus = AccessTools.Field(typeof(GeneEditor), "_selected_locus").GetValue(ed) as LocusElement;
                if (selLocus == null) return true;
                // v0.47.52：**已销毁**不能 return true（放行原版会在 _selected_locus.transform 上原生崩溃）。
                // 必须把选中清掉再跳过原版。
                if (!selLocus) { ClearSelection(ed); return false; }
                var gene = selLocus.getGeneAsset();
                if (gene == null) return true;

                var dict = AccessTools.Field(typeof(GeneEditor), "_dictionary_gene_buttons").GetValue(ed)
                           as System.Collections.Generic.Dictionary<GeneAsset, GeneButton>;
                if (dict != null && dict.ContainsKey(gene)) return true;   // 正常路径：原版行为

                try
                {
                    if (ed.selection_locus != null)
                    {
                        ed.selection_locus.gameObject.SetActive(true);
                        ed.selection_locus.transform.position = selLocus.transform.position;
                    }
                }
                catch (Exception) { }
                try { if (ed.selection_gene_asset != null) ed.selection_gene_asset.gameObject.SetActive(false); } catch (Exception) { }
                return false;
            }
            catch (Exception) { return true; }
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
