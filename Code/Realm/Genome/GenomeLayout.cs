// ============================================================
// 文件: GenomeLayout.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: v0.26.7 —— 基因承载布局（只用原版染色体型别，不设"链"结构）
//
// 承载（用户定稿）：
//   本质基因 → chromosome_medium（24 位点）
//              位点 1..22 = 22 本质基因，位点 23 = 超能基因 α，位点 24 = 神创封印位（虚空，不可放置）
//   机制基因 → chromosome_small（18 位点）
//              位点 1..12 = 12 机制基因，位点 13..18 空置（原版小型染色体自带容量，不另造资产）
//
// 位点 = 基因 Period - 1（与原版 6 列网格、Chromosome.getXYFromIndex 一致）
// 该文件只做"布局与落位"，不读写存档（存档走 GenomeData / GenomeCodec）
// ============================================================

using System.Collections.Generic;

namespace Code.Realm.Genome
{
    /// <summary>基因承载布局（原版染色体型别 + 位点映射）</summary>
    public static class GenomeLayout
    {
        /// <summary>本质基因承载型别（原版 chromosome_medium = 24 位点）</summary>
        public const string EssenceTypeCode = "m";
        /// <summary>机制基因承载型别（原版 chromosome_small = 18 位点）</summary>
        public const string MechanismTypeCode = "s";

        /// <summary>中型染色体位点数（原版 ChromosomeTypeLibrary：amount_loci = 24）</summary>
        public const int EssenceLoci = 24;
        /// <summary>小型染色体位点数（原版 ChromosomeTypeLibrary：amount_loci = 18）</summary>
        public const int MechanismLoci = 18;

        /// <summary>神创封印位：中型染色体末位（0 基索引 23），标记为虚空位点</summary>
        public const int SealLocusIndex = 23;

        /// <summary>承载染色体条数（固定 2：本质 1 + 机制 1）</summary>
        public const int ChromosomeCount = 2;

        /// <summary>型别 → 位点数</summary>
        public static int LociCountOf(string typeCode)
        {
            return typeCode == MechanismTypeCode ? MechanismLoci : EssenceLoci;
        }

        /// <summary>基因分组 → 承载染色体型别</summary>
        public static string TypeCodeOfGroup(int group)
        {
            return group == ElementDef.MechanismGroup ? MechanismTypeCode : EssenceTypeCode;
        }

        /// <summary>基因分组 → 承载染色体在列表中的序号（0=本质 / 1=机制）</summary>
        public static int ChromosomeIndexOfGroup(int group)
        {
            return group == ElementDef.MechanismGroup ? 1 : 0;
        }

        /// <summary>基因 → 其承载染色体内的规范位点（0 基）</summary>
        public static int CanonicalLocusOf(ElementDef.ElementInfo info)
        {
            if (info == null) return -1;
            return info.Period - 1;
        }

        /// <summary>按型别新建一条空白染色体（本质条默认把神创封印位标成虚空）</summary>
        public static GenomeChromosome CreateChromosome(int group)
        {
            var chrom = new GenomeChromosome(TypeCodeOfGroup(group));
            int loci = LociCountOf(chrom.TypeCode);
            for (int i = 0; i < loci; i++) chrom.Loci.Add(LocusSlot.Empty());
            if (chrom.TypeCode == EssenceTypeCode && chrom.Loci.Count > SealLocusIndex)
                chrom.VoidIndices.Add(SealLocusIndex);
            return chrom;
        }

        /// <summary>空白布局（2 条：本质 + 机制）</summary>
        public static List<GenomeChromosome> BuildEmpty()
        {
            return new List<GenomeChromosome>
            {
                CreateChromosome(ElementDef.EssenceGroup),
                CreateChromosome(ElementDef.MechanismGroup)
            };
        }

        /// <summary>是否为规范布局（2 条、型别与位点数正确）</summary>
        public static bool IsCanonical(List<GenomeChromosome> chromosomes)
        {
            if (chromosomes == null || chromosomes.Count != ChromosomeCount) return false;
            var essence = chromosomes[ChromosomeIndexOfGroup(ElementDef.EssenceGroup)];
            var mechanism = chromosomes[ChromosomeIndexOfGroup(ElementDef.MechanismGroup)];
            if (essence == null || mechanism == null) return false;
            return essence.TypeCode == EssenceTypeCode && essence.Loci.Count == EssenceLoci
                && mechanism.TypeCode == MechanismTypeCode && mechanism.Loci.Count == MechanismLoci;
        }

        /// <summary>在染色体列表里找指定型别的承载条（找不到返回 null）</summary>
        public static GenomeChromosome FindCarrier(List<GenomeChromosome> chromosomes, string typeCode)
        {
            if (chromosomes == null) return null;
            foreach (var c in chromosomes)
                if (c != null && c.TypeCode == typeCode) return c;
            return null;
        }
    }
}
