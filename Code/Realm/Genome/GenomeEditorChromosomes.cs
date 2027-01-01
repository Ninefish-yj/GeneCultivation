using System;
using UnityEngine;

namespace Code.Realm.Genome
{
    public static class GenomeBridge_LoadChromosomes
    {
        // __0 对应原版 loadChromosomes 的 pSelectFirstChromosome。
        internal static bool Prefix(GeneEditor __instance, bool __0)
        {
            if (!GenomeEditorSession.IsActive) return true;
            var pool = __instance._pool_elements_chromosomes;
            pool.clear();
            var chromosomes = GenomeEditorSession.CurrentNucleus.chromosomes;
            foreach (var chrom in chromosomes)
            {
                var element = pool.getNext();
                element.show(chrom, __instance.clickChromosome);
                element.image.color = ReferenceEquals(chrom, __instance._selected_chromosome)
                    ? Color.white : Color.gray;
            }
            GenomeBridgeDiag.P3Diag = "[P3] chrom渲染 C=" + chromosomes.Count;
            // clickChromosome 还会选中第一个普通位点，只在首次载入时调用。
            if (__0 && chromosomes.Count > 0)
                __instance.clickChromosome(chromosomes[0]);
            return false; // 已绘制当前模组会话的染色体，跳过原版亚种列表。
        }
    }

    public static partial class GenomeBridge_ClickGeneAsset
    {
        internal static bool Prefix(GeneEditor __instance, GeneAsset pGeneAsset)
        {
            if (!GenomeEditorSession.IsActive) return true;
            var locus = __instance._selected_locus;
            if (locus == null || !pGeneAsset.isAvailable()) return true;
            var chrom = __instance._selected_chromosome;
            if (chrom == null || !ReferenceEquals(locus._chromosome, chrom) || !locus.gameObject.activeSelf)
                throw new InvalidOperationException("基因编辑器选中的位点不属于当前显示的染色体。");

            int locusIndex = locus.locus_index;
            if (!chrom.canAddToLocus(locusIndex))
            {
                NotifySpecialLocusForbidden();
                return false;
            }

            chrom.setGene(pGeneAsset, locusIndex);
            __instance.chromosomeUpdatedEvent();
            return false; // 模组已完成写入，跳过原版亚种编辑。
        }
    }

    public static class GenomeBridge_ChromosomeUpdated
    {
        internal static bool Prefix(GeneEditor __instance)
        {
            if (!GenomeEditorSession.IsActive) return true;
            var selected = __instance._selected_chromosome;
            var locus = __instance._selected_locus;
            int? index = locus == null ? null : locus.locus_index;
            selected.setDirty();
            selected.recalculate();
            var actor = GenomeEditorSession.TargetActor;
            if (actor != null)
                GenomeEditorSync.PersistCurrentNucleus(actor, GenomeEditorSession.CurrentNucleus);

            // showGenes 会回收并重绑位点元素，旧元素可能已指向其他位置。
            __instance.selectLocus(null);
            __instance.showGenes(selected);
            if (index.HasValue)
                RestoreLocus(__instance, index.Value);
            __instance.loadChromosomes(false);
            return false; // 模组已完成写回和刷新，跳过原版亚种更新。
        }

        private static void RestoreLocus(GeneEditor editor, int index)
        {
            foreach (var item in editor._pool_elements_loci.getListTotal())
            {
                if (item.gameObject.activeSelf && item.locus_index == index &&
                    ReferenceEquals(item._chromosome, editor._selected_chromosome))
                {
                    editor.selectLocus(item);
                    return;
                }
            }
            throw new InvalidOperationException($"基因编辑器刷新后找不到选中的位点 {index}。");
        }
    }
}
