
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Code.Realm.Genome
{
    public partial class GenomeChromosome
    {
        public Chromosome ToVanillaChromosome()
        {
            var chrom = new Chromosome(VanillaTypeId, true);

            SetField(chrom, "_loci_amplifiers", new List<int>(AmplifierIndices));
            SetField(chrom, "_loci_empty", new List<int>(VoidIndices));

            int lociCount = Math.Min(Loci.Count, chrom.genes.Count);
            GeneAsset emptyGene = null;
            for (int i = 0; i < lociCount; i++)
            {
                // 虚空位/扩增位绝不带出基因，避免原版链条与基因效果在特殊位点上渲染/生效。
                if (VoidIndices.Contains(i) || AmplifierIndices.Contains(i))
                {
                    if (emptyGene == null && AssetManager.gene_library != null)
                        emptyGene = AssetManager.gene_library.get("empty");
                    if (emptyGene != null) chrom.genes[i] = emptyGene;
                    continue;
                }
                var slot = Loci[i];
                if (slot.IsEmpty) continue;
                var proxy = GenomeProxyResolver.GetProxyGene(slot.GeneId);
                if (proxy != null)
                {
                    chrom.genes[i] = proxy;
                }
            }
            return chrom;
        }

        private static void SetField(object obj, string fieldName, object value)
        {
            var f = obj.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
            if (f == null)
            {
                Code.Core.DSDebug.Warning("[Genome] 未找到原版字段: " + fieldName);
                return;
            }
            try { f.SetValue(obj, value); }
            catch (Exception e) { Code.Core.Safe.Report("GenomeModel", e); }
        }
    }

    public static class GenomeProxyResolver
    {
        private static GeneAsset _fallbackProxy;
        private static bool _resolved = false;

        public static GeneAsset GetProxyGene(string geneId)
        {
            if (string.IsNullOrEmpty(geneId)) return null;
            try
            {
                GeneLibraryRegistrar.EnsureRegistered();
                var lib = AssetManager.gene_library;
                if (lib == null || lib.list == null) return null;

                var direct = lib.get(geneId);
                if (direct != null && !direct.is_empty) return direct;

                if (_fallbackProxy == null && !_resolved)
                {
                    _resolved = true;
                    foreach (var g in lib.list)
                    {
                        if (g != null && !g.is_empty) { _fallbackProxy = g; break; }
                    }
                }
                return _fallbackProxy;
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("GenomeModel", e);
                return null;
            }
        }
    }
}
