using System;
using System.Collections.Generic;

namespace Code.Realm.Genome
{
    /// <summary>染色体位点：只保存基因 id；空字符串代表空位（虚空位/扩增位不保留基因）。</summary>
    public struct LocusSlot
    {
        public string GeneId;

        public bool IsEmpty => string.IsNullOrEmpty(GeneId);

        public LocusSlot(string geneId)
        {
            GeneId = geneId ?? "";
        }

        public static LocusSlot Empty() => new LocusSlot("");
    }

    public partial class GenomeChromosome
    {
        /// <summary>原版染色体型别 id（如 chromosome_tiny/small/medium/big；旧档 m/s/b 代号由构造函数规范化）。</summary>
        public string VanillaTypeId;

        public List<LocusSlot> Loci = new List<LocusSlot>();

        public List<int> AmplifierIndices = new List<int>();

        public List<int> VoidIndices = new List<int>();

        public GenomeChromosome(string vanillaTypeId)
        {
            VanillaTypeId = GenomeDef.NormalizeVanillaType(vanillaTypeId) ?? GenomeDef.VanillaMedium;
        }

        public bool IsAmplifier(int index) => AmplifierIndices.Contains(index);
        public bool IsVoid(int index) => VoidIndices.Contains(index);

        public void SetLocusGene(int locusIndex, string geneId)
        {
            if (Loci == null || locusIndex < 0 || locusIndex >= Loci.Count) return;
            Loci[locusIndex] = new LocusSlot(geneId);
        }
    }
}
