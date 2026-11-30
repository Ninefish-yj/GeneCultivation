
using System.Collections.Generic;
using Code.Data;

namespace Code.Realm.Genome
{
    public static class GenomeMigration
    {
        public static void Migrate(Actor actor)
        {
            if (actor == null) return;
            var data = ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_string == null) return;

            string existing = null;
            data.custom_data_string.TryGetValue(GenomeData.GC_GENOME_VERSION, out existing);
            if (!string.IsNullOrEmpty(existing) && existing == GenomeData.CURRENT_VERSION) return;

            CultivationData.PurgeUnlockedMissingGenes(actor);

            var oldLevels = new Dictionary<string, int>();
            string rawOld;
            if (data.custom_data_string.TryGetValue(GenomeData.GC_GENOME, out rawOld) && !string.IsNullOrEmpty(rawOld))
            {
                foreach (var chrom in GenomeCodec.DecodeNucleus(rawOld))
                {
                    if (chrom == null) continue;
                    foreach (var slot in chrom.Loci)
                    {
                        if (slot.IsEmpty || oldLevels.ContainsKey(slot.GeneId)) continue;
                        oldLevels[slot.GeneId] = slot.ExprLevel;
                    }
                }
            }

            var geneIds = new List<string>();
            var seen = new HashSet<string>();
            foreach (var id in oldLevels.Keys)
                if (ElementDef.GetById(id) != null && seen.Add(id)) geneIds.Add(id);
            foreach (var id in MergeUnlockedGenes(actor))
                if (ElementDef.GetById(id) != null && seen.Add(id)) geneIds.Add(id);

            var chromosomes = GenomeLayout.BuildFor(actor);
            foreach (var id in geneIds)
            {
                var info = ElementDef.GetById(id);
                var carrier = GenomeLayout.FindCarrier(chromosomes, GenomeLayout.TypeCodeOfGroup(info.Group));
                if (carrier == null) continue;
                PlaceGene(actor, carrier, info, id, oldLevels);
            }

            GenomeData.SaveChromosomes(actor, chromosomes);
            GenomeData.SaveMeta(actor, GenomeCodec.GenomeMeta.Default());
            data.custom_data_string[GenomeData.GC_GENOME_VERSION] = GenomeData.CURRENT_VERSION;

            Code.Core.DSDebug.Verbose("[Genome] 旧档迁移完成 " + actor.getName() +
                                      " 落位基因=" + geneIds.Count +
                                      " 写入版本=" + GenomeData.CURRENT_VERSION);
        }

        private static void PlaceGene(Actor actor, GenomeChromosome carrier, ElementDef.ElementInfo info,
                                      string geneId, Dictionary<string, int> oldLevels)
        {
            int level;
            if (!oldLevels.TryGetValue(geneId, out level)) level = CultivationData.GetGeneExpressionLevel(actor, geneId);
            if (level <= 0) level = GenomeDef.DefaultMountExpressionLevel;

            var free = new List<int>();
            for (int i = 0; i < carrier.Loci.Count; i++)
            {
                if (carrier.Loci[i].IsEmpty) free.Add(i);
            }
            if (free.Count == 0)
            {
                Code.Core.DSDebug.Warning("[Genome] 承载位点已满，基因未落位: " + geneId);
                return;
            }
            int index = free[UnityEngine.Random.Range(0, free.Count)];
            carrier.Loci[index] = new LocusSlot(geneId, level);
        }

        private static List<string> MergeUnlockedGenes(Actor actor)
        {
            var merged = new List<string>();
            var seen = new HashSet<string>();

            List<string> biz = CultivationData.GetUnlockedElements(actor);
            List<string> graph = CultivationData.GetUnlockedGenes(actor);

            if (biz != null)
                foreach (var id in biz)
                    if (!string.IsNullOrEmpty(id) && seen.Add(id)) merged.Add(id);

            if (graph != null)
                foreach (var id in graph)
                    if (!string.IsNullOrEmpty(id) && seen.Add(id)) merged.Add(id);

            return merged;
        }
    }
}
