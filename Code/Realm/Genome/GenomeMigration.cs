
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

            string rawOld;
            data.custom_data_string.TryGetValue(GenomeData.GC_GENOME, out rawOld);
            List<GenomeChromosome> decodedOld = null;
            if (!string.IsNullOrEmpty(rawOld))
            {
                decodedOld = GenomeCodec.DecodeNucleus(rawOld);
                if (decodedOld != null && decodedOld.Count > 0)
                {
                    // 旧档保留已有全部染色体（不强制补 medium/small），只按不变量规范化。
                    GenomeLayout.Normalize(decodedOld, "migrate");
                    GenomeData.SaveChromosomes(actor, decodedOld);
                    string metaRaw;
                    if (!data.custom_data_string.TryGetValue(GenomeData.GC_GENOME_META, out metaRaw) ||
                        string.IsNullOrEmpty(metaRaw))
                        GenomeData.SaveMeta(actor, GenomeCodec.GenomeMeta.Default());
                    data.custom_data_string[GenomeData.GC_GENOME_VERSION] = GenomeData.CURRENT_VERSION;
                    Code.Core.DSDebug.Verbose("[Genome] 旧档按不变量迁移完成 " + actor.getName() +
                                              " 染色体数=" + decodedOld.Count +
                                              " 写入版本=" + GenomeData.CURRENT_VERSION);
                    return;
                }
            }

            var geneIds = new List<string>();
            var seen = new HashSet<string>();
            foreach (var id in MergeUnlockedGenes(actor))
                if (ElementDef.GetById(id) != null && seen.Add(id)) geneIds.Add(id);

            var chromosomes = GenomeLayout.BuildFor(actor);
            foreach (var id in geneIds)
            {
                PlaceGene(actor, chromosomes, id);
            }

            GenomeData.SaveChromosomes(actor, chromosomes);
            GenomeData.SaveMeta(actor, GenomeCodec.GenomeMeta.Default());
            data.custom_data_string[GenomeData.GC_GENOME_VERSION] = GenomeData.CURRENT_VERSION;

            Code.Core.DSDebug.Verbose("[Genome] 旧档迁移完成 " + actor.getName() +
                                      " 落位基因=" + geneIds.Count +
                                      " 写入版本=" + GenomeData.CURRENT_VERSION);
        }

        private static void PlaceGene(Actor actor, List<GenomeChromosome> chromosomes, string geneId)
        {
            // 单组口径：所有基因进同一基因池，可落到任意染色体的任意普通空位。
            var free = new List<(GenomeChromosome chrom, int index)>();
            for (int c = 0; c < chromosomes.Count; c++)
            {
                var carrier = chromosomes[c];
                if (carrier == null || carrier.Loci == null) continue;
                for (int i = 0; i < carrier.Loci.Count; i++)
                {
                    if (carrier.IsVoid(i) || carrier.IsAmplifier(i)) continue;
                    if (carrier.Loci[i].IsEmpty) free.Add((carrier, i));
                }
            }
            if (free.Count == 0)
            {
                Code.Core.DSDebug.Warning("[Genome] 普通空位已满，基因未落位: " + geneId);
                return;
            }
            var pick = free[UnityEngine.Random.Range(0, free.Count)];
            pick.chrom.Loci[pick.index] = new LocusSlot(geneId);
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
