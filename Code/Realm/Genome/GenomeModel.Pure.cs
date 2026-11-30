
using System;
using System.Collections.Generic;

namespace Code.Realm.Genome
{
    public struct LocusSlot
    {
        public string GeneId;
        public int ExprLevel;

        public bool IsEmpty => string.IsNullOrEmpty(GeneId);

        public LocusSlot(string geneId, int exprLevel)
        {
            GeneId = geneId ?? "";
            ExprLevel = Math.Max(GenomeDef.MinExpressionLevel, Math.Min(GenomeDef.MaxExpressionLevel, exprLevel));
        }

        public static LocusSlot Empty() => new LocusSlot("", 0);
    }

    public partial class GenomeChromosome
    {
        public string TypeCode;

        public List<LocusSlot> Loci = new List<LocusSlot>();

        public List<int> AmplifierIndices = new List<int>();

        public List<int> VoidIndices = new List<int>();

        public string VanillaType
        {
            get
            {
                if (GenomeDef.VanillaChromosomeType.TryGetValue(TypeCode, out var t)) return t;
                return "chromosome_medium";
            }
        }

        public GenomeChromosome(string typeCode)
        {
            TypeCode = GenomeDef.VanillaChromosomeType.ContainsKey(typeCode) ? typeCode : "m";
        }

        public bool IsAmplifier(int index) => AmplifierIndices.Contains(index);
        public bool IsVoid(int index) => VoidIndices.Contains(index);

        public void SetLocusGene(int locusIndex, string geneId)
        {
            if (Loci == null || locusIndex < 0 || locusIndex >= Loci.Count) return;
            var slot = Loci[locusIndex];
            slot.GeneId = geneId ?? "";
            if (string.IsNullOrEmpty(slot.GeneId)) slot.ExprLevel = 0;
            Loci[locusIndex] = slot;
        }
    }
}
