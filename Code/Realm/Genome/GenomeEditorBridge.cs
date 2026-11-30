
using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Code.UI;

namespace Code.Realm.Genome
{
    public static class GenomeBridgeDiag
    {
        public static string P3Diag = "[P3] 未初始化";
    }


    public static class GenomeBridge_LoadGeneButtons
    {
        public static int LastCreated = 0;
        public static string LastError = "";

        static bool Prefix(GeneEditor __instance)
        {
            if (!GenomeEditorSession.IsActive) return true;
            LastCreated = 0;
            LastError = "";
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
                    if (dict.ContainsKey(item)) continue;
                    try
                    {
                        var btn = UnityEngine.Object.Instantiate(prefabBtn, parent);
                        dict.Add(item, btn);
                        btn.load(item);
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
                }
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
                    try
                    {
                        GeneAsset pGene = pChromosome.genes[i];
                        if (pGene == null) continue;
                        var next = pool.getNext();
                        if (next == null) continue;
                        next.show(i, pChromosome, pGene, pChromosome.getLocusType(i), clickDelegate);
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
                return false;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GeneCultivation][P3] showGenes 接管失败: " + e.Message);
                return true;
            }
        }
    }


    public static class GenomeBridge_ReloadButtons
    {
        static bool Prefix(GeneEditor __instance)
        {
            if (!GenomeEditorSession.IsActive) return true;
            try
            {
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


    public static class GenomeBridge_ClickGeneAsset
    {
        static bool Prefix(GeneEditor __instance, GeneAsset pGeneAsset)
        {
            if (!GenomeEditorSession.IsActive) return true;
            try
            {
                if (__instance == null || pGeneAsset == null) return false;

                var locus = AccessTools.Field(typeof(GeneEditor), "_selected_locus")
                    .GetValue(__instance) as LocusElement;
                var chrom = AccessTools.Field(typeof(GeneEditor), "_selected_chromosome")
                    .GetValue(__instance) as Chromosome;

                if (locus == null || chrom == null) return true;
                if (!pGeneAsset.isAvailable()) return true;

                int locusIndex = locus.locus_index;
                if (locusIndex < 0) return true;

                chrom.setGene(pGeneAsset, locusIndex);

                try { __instance.chromosomeUpdatedEvent(); }
                catch (Exception rEx) { Debug.LogWarning("[GeneCultivation][P4] 会话刷新失败: " + rEx.Message); }

                try
                {
                    var nucleus = GenomeEditorSession.CurrentNucleus;
                    var actor = GenomeEditorSession.TargetActor;
                    int chromIndex = nucleus != null ? nucleus.chromosomes.IndexOf(chrom) : -1;
                    if (actor != null && chromIndex >= 0)
                        PersistLocusEdit(actor, chromIndex, locusIndex, pGeneAsset.id);
                }
                catch (Exception pEx) { Debug.LogWarning("[GeneCultivation][P4] 写回落盘失败: " + pEx.Message); }

                return false;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GeneCultivation][P4] clickGeneAsset 接管失败: " + e.Message);
                return false;
            }
        }

        private static void PersistLocusEdit(Actor actor, int chromIndex, int locusIndex, string geneId)
        {
            var list = GenomeData.GetChromosomes(actor);
            if (list == null || chromIndex < 0 || chromIndex >= list.Count) return;
            list[chromIndex].SetLocusGene(locusIndex, geneId);
            GenomeData.SaveChromosomes(actor, list);
            GenomeBridgeDiag.P3Diag = "[P4] 写回 chrom=" + chromIndex + " locus=" + locusIndex + " gene=" + geneId;
        }
    }


    public static class GenomeBridge_DebugRandomize
    {
        static bool Prefix() => !GenomeEditorSession.IsActive;
    }

    public static class GenomeBridge_DebugShuffle
    {
        static bool Prefix() => !GenomeEditorSession.IsActive;
    }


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


    public static class GenomeBridge_Update
    {
        static bool Prefix(GeneEditor __instance)
        {
            if (!GenomeEditorSession.IsActive) return NonSessionGuard(__instance);
            try
            {
                var selLocus = AccessTools.Field(typeof(GeneEditor), "_selected_locus").GetValue(__instance)
                               as LocusElement;
                var selChrom = AccessTools.Field(typeof(GeneEditor), "_selected_chromosome").GetValue(__instance)
                               as Chromosome;
                if (selChrom == null) return false;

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
                if (!selLocus) { ClearSelection(ed); return false; }
                var gene = selLocus.getGeneAsset();
                if (gene == null) return true;

                var dict = AccessTools.Field(typeof(GeneEditor), "_dictionary_gene_buttons").GetValue(ed)
                           as System.Collections.Generic.Dictionary<GeneAsset, GeneButton>;
                if (dict != null && dict.ContainsKey(gene)) return true;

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
