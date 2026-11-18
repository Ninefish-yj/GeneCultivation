// ============================================================
// 文件: GenomeModel.Pure.cs
// 职责: 基因组纯数据层——LocusSlot / GenomeChromosome（无 UnityEngine、无游戏类型）
// 说明: 游戏侧转换（ToVanillaChromosome / GenomeProxyResolver）保留在 GenomeModel.cs，
//       本文件可被测试工程单独链接，不依赖 Unity 与 WorldBox。
// ============================================================

using System;
using System.Collections.Generic;

namespace Code.Realm.Genome
{
    /// <summary>单个基因位点（§4.1）</summary>
    public struct LocusSlot
    {
        /// <summary>基因 id（空串 = 空位点）</summary>
        public string GeneId;
        /// <summary>表达层级 0-5（§4.1，复用 GeneExpressionSystem.ExpressionLevel）</summary>
        public int ExprLevel;

        public bool IsEmpty => string.IsNullOrEmpty(GeneId);

        public LocusSlot(string geneId, int exprLevel)
        {
            GeneId = geneId ?? "";
            ExprLevel = Math.Max(GenomeDef.MinExpressionLevel, Math.Min(GenomeDef.MaxExpressionLevel, exprLevel));
        }

        public static LocusSlot Empty() => new LocusSlot("", 0);
    }

    /// <summary>一条自定义染色体（§4.1）</summary>
    public partial class GenomeChromosome
    {
        /// <summary>类型代码 b/m/s（对应原版 big/medium/small）</summary>
        public string TypeCode;

        /// <summary>位点序列（长度 = 原版染色体资产位点数）</summary>
        public List<LocusSlot> Loci = new List<LocusSlot>();

        /// <summary>扩增位点索引（§4.1 superIdx）</summary>
        public List<int> AmplifierIndices = new List<int>();

        /// <summary>虚空位点索引（§4.1 voidIdx）</summary>
        public List<int> VoidIndices = new List<int>();

        /// <summary>原版染色体资产名（由 TypeCode 换算，§4.2）</summary>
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

        /// <summary>
        /// v0.25.87（P4）：原位设置某位点的基因 id（会话编辑写回用）。
        /// 保留该位点既有 ExprLevel；越界忽略；空 id 视为空位点（ExprLevel 归 0）。
        /// 注意 LocusSlot 是 struct，必须整体回写列表。
        /// </summary>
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
