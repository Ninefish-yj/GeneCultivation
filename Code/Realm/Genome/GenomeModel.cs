// ============================================================
// 文件: GenomeModel.cs
// 职责: 基因组游戏适配层——转原版 Chromosome + 代理基因解析
// 说明: 纯数据部分（LocusSlot / GenomeChromosome）已拆到 GenomeModel.Pure.cs，
//       本文件保留 UnityEngine / WorldBox 相关逻辑，便于测试工程隔离。
// ============================================================

using System;
using System.Collections.Generic;
using System.Reflection;

namespace Code.Realm.Genome
{
    public partial class GenomeChromosome
    {
        /// <summary>
        /// 转为原版 Chromosome（P0 定稿 A 路渲染转换）。
        /// 空位点用原版 empty 基因 + void 索引；已填位点按 id 映射原版库代理基因。
        /// </summary>
        public Chromosome ToVanillaChromosome()
        {
            var chrom = new Chromosome(VanillaType, true);   // pNew=true：初始化位点（v0.21.50 经验）

            // 覆盖为固定扩增/虚空布局（readonly 字段反射可设）
            SetField(chrom, "_loci_amplifiers", new List<int>(AmplifierIndices));
            SetField(chrom, "_loci_empty", new List<int>(VoidIndices));

            // 位点填基因：空位点保持 empty（原版渲染空位点），已填位点映射代理基因资产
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

    /// <summary>
    /// 基因 id → 原版库代理基因资产（P0 定稿 A 路：不伪造 GeneAsset，用原版库内资产代理渲染）。
    /// 模组基因未注册原版资产时，按库内同 id 查找；找不到用库内第一个非空基因兜底。
    /// </summary>
    public static class GenomeProxyResolver
    {
        private static GeneAsset _fallbackProxy;
        private static bool _resolved = false;

        public static GeneAsset GetProxyGene(string geneId)
        {
            if (string.IsNullOrEmpty(geneId)) return null;
            try
            {
                // v0.26.7：先确保原素基因已注册——注册后同 id 直查命中真正的模组基因（图标/名称正确）
                GeneLibraryRegistrar.EnsureRegistered();
                var lib = AssetManager.gene_library;
                if (lib == null || lib.list == null) return null;

                // 1) 同 id 直查
                var direct = lib.get(geneId);
                if (direct != null && !direct.is_empty) return direct;

                // 2) 兜底：库内第一个非空基因（缓存）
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
