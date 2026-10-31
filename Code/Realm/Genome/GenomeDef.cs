// ============================================================
// 文件: GenomeDef.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: P1 数据层配置表——染色体型别 / 编码上限 / 表达层级范围
// 数值来源（硬约束：不发明新数值，全部出自设计文档/原版/现有体系）：
//   - 染色体类型 b/m/s：原版 chromosome_big/medium/small（§4.2 P0 定稿，只引用原版类型）
//   - 位点列数 6：原版惯例（§4.1，Chromosome.cs _columns = amount_loci / 6）
//   - 承载（v0.26.7）：固定 2 条原版染色体（本质→medium 24 位点 / 机制→small 18 位点），见 GenomeLayout；
//     旧"按境界解锁染色体条数"的扩容节奏已废弃（不再新开染色体）
//   - 编码上限：§5.2（位点 ≤64、条数 ≤8）
//   - 表达层级 0-5：现有 GeneExpressionSystem（沉默/低/中/高/过/突变）
// 填点阈值：按 §4.3 属 P2（GenomeCultivationProgress 接入，按境界配置表，不做固定 2.2）
// ============================================================

using System;
using System.Collections.Generic;

namespace Code.Realm.Genome
{
    /// <summary>基因组配置表（P1 数据层，静态只读）</summary>
    public static class GenomeDef
    {
        /// <summary>染色体类型代码 → 原版染色体资产名（§4.2：只用原版类型，不造新资产）</summary>
        public static readonly Dictionary<string, string> VanillaChromosomeType = new Dictionary<string, string>
        {
            { "b", "chromosome_big" },
            { "m", "chromosome_medium" },
            { "s", "chromosome_small" },
        };

        /// <summary>反向：原版资产名 → 类型代码</summary>
        public static string CodeOfVanillaType(string vanillaType)
        {
            foreach (var kv in VanillaChromosomeType)
                if (kv.Value == vanillaType) return kv.Key;
            return "m";
        }

        /// <summary>编码健壮性上限（§5.2）：单条染色体位点数上限</summary>
        public const int MaxLociPerChromosome = 64;

        /// <summary>编码健壮性上限（§5.2）：染色体条数上限</summary>
        public const int MaxChromosomeCount = 8;

        /// <summary>位点列数（§4.1：6 列是原版惯例）</summary>
        public const int LociColumns = 6;

        /// <summary>表达层级范围（现有 GeneExpressionSystem.ExpressionLevel：0 沉默 ~ 5 突变）</summary>
        public const int MinExpressionLevel = 0;
        public const int MaxExpressionLevel = 5;

        /// <summary>v0.26.21：落位默认表达层级 = 1（低表达 ×0.25）。
        /// 不能给 0——0 是"沉默"、效果乘率 0，会让"基因进了位点"反而变成零加成
        /// （GenomeEffects.GetExpressionLevel 位点优先，会绕过旧键的默认 1）</summary>
        public const int DefaultMountExpressionLevel = 1;

        /// <summary>元数据键（§4.1）：解锁条数 / 填点进度 / 位阶种子，格式 "{unlocked};{progress};{seed}"</summary>
        public const string MetaSeparator = ";";
    }
}
