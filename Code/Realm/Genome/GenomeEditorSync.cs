using System;
using System.Collections.Generic;

namespace Code.Realm.Genome
{
    /// <summary>
    /// 基因编辑器写回单一入口：把编辑器会话 CurrentNucleus 的全部位点同步进 gc_genome。
    /// 原版点击基因按钮与拖拽基因到节点都会触发 chromosomeUpdatedEvent，统一在此落盘，
    /// 不再依赖「选中染色体在 List 中的下标」或单次点击路径。
    /// </summary>
    public static class GenomeEditorSync
    {
        public static bool PersistCurrentNucleus(Actor actor, Nucleus nucleus)
        {
            if (actor == null || nucleus == null) return false;
            var saved = GenomeData.GetChromosomes(actor);
            if (saved == null) return false;

            var live = nucleus.chromosomes;
            if (live == null) return false;

            bool changed = false;
            // 编辑器期间原版侧增删/突变染色体时，存档染色体集合同步增减并保留可迁移基因。
            var liveShapes = GenomeLayout.ShapesFromVanillaChromosomes(live);
            var shapeReport = GenomeLayoutCore.SyncShapes(saved, liveShapes);
            if (shapeReport.Changed) changed = true;

            for (int c = 0; c < live.Count; c++)
            {
                var liveChrom = live[c];
                var savedChrom = c < saved.Count ? saved[c] : null;
                if (liveChrom == null || savedChrom == null || liveChrom.genes == null) continue;

                int loci = Math.Min(savedChrom.Loci.Count, liveChrom.genes.Count);
                for (int i = 0; i < loci; i++)
                {
                    if (savedChrom.IsVoid(i) || savedChrom.IsAmplifier(i))
                    {
                        if (!savedChrom.Loci[i].IsEmpty)
                        {
                            savedChrom.SetLocusGene(i, "");
                            changed = true;
                        }
                        continue;
                    }
                    var gene = liveChrom.genes[i];
                    string geneId = (gene == null || gene.is_empty) ? "" : gene.id;
                    if (savedChrom.Loci[i].GeneId == geneId) continue;
                    savedChrom.SetLocusGene(i, geneId);
                    changed = true;
                }
            }

            if (!changed) return false;
            GenomeData.SaveChromosomes(actor, saved);
            GenomeEffects.InvalidateCache(actor);
            return true;
        }

    }
}
