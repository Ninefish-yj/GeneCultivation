
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Code.Realm.Genome
{
    public partial class GenomeChromosome
    {
        public Chromosome ToVanillaChromosome()
        {
            var chrom = new Chromosome(VanillaType, true);

            SetField(chrom, "_loci_amplifiers", new List<int>(AmplifierIndices));
            SetField(chrom, "_loci_empty", new List<int>(VoidIndices));

            int lociCount = Math.Min(Loci.Count, chrom.genes.Count);
            for (int i = 0; i < lociCount; i++)
            {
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
            catch (Exception e) { Code.Core.DSDebug.Warning("[Genome] 设置字段失败 " + fieldName + ": " + e.Message); }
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
                Code.Core.DSDebug.Verbose("[Genome] 代理基因解析失败 " + geneId + ": " + e.Message);
                return null;
            }
        }
    }
}
