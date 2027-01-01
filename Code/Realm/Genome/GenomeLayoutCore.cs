using System;
using System.Collections.Generic;

namespace Code.Realm.Genome
{
    /// <summary>基因组不变量规范化结果（加载/保存/迁移共用）。</summary>
    public struct GenomeNormalizeReport
    {
        public bool Changed;
        public int RescuedGenes;
        public int ClearedGenes;
        public int LengthAdjusted;
        public int IndexAdjusted;
    }

    /// <summary>基因组染色体集合与原版细胞核结构同步的结果。</summary>
    public struct GenomeShapeSyncReport
    {
        public bool Changed;
        public int Added;
        public int Removed;
        public int Reshaped;
        public int RescuedGenes;
        public int ClearedGenes;
    }

    /// <summary>
    /// 基因组布局与不变量纯规则（不依赖 Unity / 原版类型）：
    /// - 染色体长度一律等于原版 ChromosomeTypeAsset.amount_loci（由调用方传入 expectedLoci）；
    /// - void/amplifier 下标在界内、去重、互不相交，且特殊位点必须为空槽；
    /// - 违反不变量时规范化：特殊位点残留/超长截出的基因优先迁到同条染色体空普通位，否则清掉并计数；
    /// - 放置以位点下标为准，不按 Period 做任何魔法映射。
    /// </summary>
    public static class GenomeLayoutCore
    {
        public static GenomeChromosome FromVanillaShape(string pVanillaTypeId, int pLociCount,
            IReadOnlyList<int> pVoidIndices, IReadOnlyList<int> pAmplifierIndices)
        {
            var chrom = new GenomeChromosome(pVanillaTypeId);
            int loci = Math.Max(0, pLociCount);
            for (int i = 0; i < loci; i++) chrom.Loci.Add(LocusSlot.Empty());
            if (pVoidIndices != null)
                for (int i = 0; i < pVoidIndices.Count; i++)
                    if (pVoidIndices[i] >= 0 && pVoidIndices[i] < loci && !chrom.VoidIndices.Contains(pVoidIndices[i]))
                        chrom.VoidIndices.Add(pVoidIndices[i]);
            if (pAmplifierIndices != null)
                for (int i = 0; i < pAmplifierIndices.Count; i++)
                {
                    int idx = pAmplifierIndices[i];
                    if (idx < 0 || idx >= loci) continue;
                    if (chrom.VoidIndices.Contains(idx) || chrom.AmplifierIndices.Contains(idx)) continue;
                    chrom.AmplifierIndices.Add(idx);
                }
            // 原版按随机抽取顺序记录特殊位点。只排序副本，基因槽和染色体的顺序保持不变。
            chrom.VoidIndices.Sort();
            chrom.AmplifierIndices.Sort();
            return chrom;
        }

        // 旧档签名保留了抽取顺序。仅签名不匹配时比较末尾两个下标集合，避免误触发整核重塑。
        public static bool MatchesLegacyShape(string saved, string current)
        {
            if (string.IsNullOrEmpty(saved) || string.IsNullOrEmpty(current)) return false;
            var oldShapes = saved.Split('|');
            var shapes = current.Split('|');
            if (oldShapes.Length != shapes.Length) return false;
            for (int i = 0; i < shapes.Length; i++)
            {
                if (oldShapes[i] == shapes[i]) continue;
                var oldParts = oldShapes[i].Split(':');
                var parts = shapes[i].Split(':');
                if (oldParts.Length != parts.Length || parts.Length < 4) return false;
                for (int j = 0; j < parts.Length - 2; j++)
                    if (oldParts[j] != parts[j]) return false;
                for (int j = parts.Length - 2; j < parts.Length; j++)
                {
                    var a = oldParts[j].Split(';');
                    var b = parts[j].Split(';');
                    if (a.Length != b.Length) return false;
                    Array.Sort(a, StringComparer.Ordinal);
                    Array.Sort(b, StringComparer.Ordinal);
                    for (int k = 0; k < a.Length; k++)
                        if (a[k] != b[k]) return false;
                }
            }
            return true;
        }

        /// <summary>按给定形状克隆一条空染色体（保留型别、位点数、void/amplifier 布局，不复用基因）。</summary>
        public static GenomeChromosome CloneShape(GenomeChromosome pShape)
        {
            if (pShape == null) return null;
            int loci = pShape.Loci != null ? pShape.Loci.Count : 0;
            return FromVanillaShape(pShape.VanillaTypeId, loci, pShape.VoidIndices, pShape.AmplifierIndices);
        }

        public static bool SameShape(GenomeChromosome pA, GenomeChromosome pB)
        {
            if (ReferenceEquals(pA, pB)) return true;
            if (pA == null || pB == null) return false;
            if (pA.VanillaTypeId != pB.VanillaTypeId) return false;
            int lociA = pA.Loci != null ? pA.Loci.Count : 0;
            int lociB = pB.Loci != null ? pB.Loci.Count : 0;
            if (lociA != lociB) return false;
            if (!SameIndexList(pA.VoidIndices, pB.VoidIndices)) return false;
            if (!SameIndexList(pA.AmplifierIndices, pB.AmplifierIndices)) return false;
            return true;
        }

        private static bool SameIndexList(List<int> pA, List<int> pB)
        {
            int countA = pA != null ? pA.Count : 0;
            int countB = pB != null ? pB.Count : 0;
            if (countA != countB) return false;
            for (int i = 0; i < countA; i++)
                if (pA[i] != pB[i]) return false;
            return true;
        }

        /// <summary>
        /// 把模组基因组同步到原版细胞核的当前染色体集合（任意条数/型别）：
        /// 条数按原版增删、每条按原版型别/位点数/void/amplifier 重塑；已有普通位点基因尽量按原位保留，
        /// 因删除/重塑/溢出无处安放的基因依次迁到剩余普通空位，仍无处安放才计数清空。
        /// pVanillaShapes 为空时保持原基因组不变（旧档不因取不到原版结构而被清空）。
        /// </summary>
        public static GenomeShapeSyncReport SyncShapes(List<GenomeChromosome> pCurrent,
            IReadOnlyList<GenomeChromosome> pVanillaShapes)
        {
            var report = new GenomeShapeSyncReport();
            if (pCurrent == null || pVanillaShapes == null || pVanillaShapes.Count == 0) return report;

            var carry = new List<LocusSlot>();
            var target = new List<GenomeChromosome>(pVanillaShapes.Count);
            for (int c = 0; c < pVanillaShapes.Count; c++)
            {
                var shape = pVanillaShapes[c];
                if (shape == null) continue;
                var cloned = CloneShape(shape);
                bool existed = c < pCurrent.Count && pCurrent[c] != null;
                var old = existed ? pCurrent[c] : null;
                if (existed && !SameShape(old, cloned)) report.Reshaped++;
                if (old != null && old.Loci != null)
                {
                    for (int i = 0; i < old.Loci.Count; i++)
                    {
                        var slot = old.Loci[i];
                        if (slot.IsEmpty) continue;
                        if (i < cloned.Loci.Count && CanPlaceAt(cloned, i) && cloned.Loci[i].IsEmpty)
                            cloned.Loci[i] = slot;
                        else
                            carry.Add(slot);
                    }
                }
                target.Add(cloned);
            }
            for (int c = pVanillaShapes.Count; c < pCurrent.Count; c++)
            {
                var extra = pCurrent[c];
                if (extra == null || extra.Loci == null) continue;
                for (int i = 0; i < extra.Loci.Count; i++)
                    if (!extra.Loci[i].IsEmpty) carry.Add(extra.Loci[i]);
            }

            for (int k = 0; k < carry.Count; k++)
            {
                bool placed = false;
                for (int c = 0; c < target.Count && !placed; c++)
                {
                    var chrom = target[c];
                    for (int i = 0; i < chrom.Loci.Count; i++)
                    {
                        if (!CanPlaceAt(chrom, i) || !chrom.Loci[i].IsEmpty) continue;
                        chrom.Loci[i] = carry[k];
                        placed = true;
                        report.RescuedGenes++;
                        break;
                    }
                }
                if (!placed) report.ClearedGenes++;
            }

            report.Added = Math.Max(0, target.Count - pCurrent.Count);
            report.Removed = Math.Max(0, pCurrent.Count - pVanillaShapes.Count);
            report.Changed = report.Added > 0 || report.Removed > 0 || report.Reshaped > 0 ||
                             report.RescuedGenes > 0 || report.ClearedGenes > 0;
            if (!report.Changed) return report;

            pCurrent.Clear();
            pCurrent.AddRange(target);
            return report;
        }

        public static bool CanPlaceAt(GenomeChromosome pChromosome, int pLocusIndex)
        {
            if (pChromosome == null || pChromosome.Loci == null) return false;
            if (pLocusIndex < 0 || pLocusIndex >= pChromosome.Loci.Count) return false;
            return !IsSpecialLocus(pChromosome, pLocusIndex);
        }

        public static bool IsSpecialLocus(GenomeChromosome pChromosome, int pLocusIndex)
        {
            if (pChromosome == null || pLocusIndex < 0) return true;
            if (pChromosome.VoidIndices != null && pChromosome.VoidIndices.Contains(pLocusIndex)) return true;
            if (pChromosome.AmplifierIndices != null && pChromosome.AmplifierIndices.Contains(pLocusIndex)) return true;
            return false;
        }

        /// <summary>
        /// 统一不变量校验（加载/保存/迁移共用）：
        /// 长度=原版资产位点数；void/amp 下标界内、去重、互不相交；特殊位点必须空槽。
        /// </summary>
        public static GenomeNormalizeReport Normalize(List<GenomeChromosome> pChromosomes,
            Func<string, int> pExpectedLociResolver)
        {
            var report = new GenomeNormalizeReport();
            if (pChromosomes == null) return report;

            for (int c = 0; c < pChromosomes.Count; c++)
            {
                var chrom = pChromosomes[c];
                if (chrom == null) continue;
                if (chrom.Loci == null) { chrom.Loci = new List<LocusSlot>(); report.Changed = true; }

                int expected = pExpectedLociResolver != null ? pExpectedLociResolver(chrom.VanillaTypeId) : 0;
                if (expected > 0 && chrom.Loci.Count != expected)
                {
                    var overflow = new List<LocusSlot>();
                    if (chrom.Loci.Count > expected)
                    {
                        for (int i = expected; i < chrom.Loci.Count; i++)
                            if (!chrom.Loci[i].IsEmpty) overflow.Add(chrom.Loci[i]);
                        chrom.Loci.RemoveRange(expected, chrom.Loci.Count - expected);
                    }
                    while (chrom.Loci.Count < expected) chrom.Loci.Add(LocusSlot.Empty());
                    report.LengthAdjusted++;
                    report.Changed = true;

                    for (int o = 0; o < overflow.Count; o++)
                    {
                        int free = FindFreeLegalSlot(chrom, 0);
                        if (free >= 0) { chrom.Loci[free] = overflow[o]; report.RescuedGenes++; }
                        else report.ClearedGenes++;
                    }
                }

                int loci = chrom.Loci.Count;
                if (NormalizeIndexList(chrom.VoidIndices, loci)) { report.IndexAdjusted++; report.Changed = true; }
                if (NormalizeIndexList(chrom.AmplifierIndices, loci)) { report.IndexAdjusted++; report.Changed = true; }
                if (chrom.AmplifierIndices != null && chrom.VoidIndices != null && chrom.AmplifierIndices.Count > 0)
                {
                    int before = chrom.AmplifierIndices.Count;
                    chrom.AmplifierIndices.RemoveAll(idx => chrom.VoidIndices.Contains(idx));
                    if (chrom.AmplifierIndices.Count != before) { report.IndexAdjusted++; report.Changed = true; }
                }

                for (int i = 0; i < loci; i++)
                {
                    if (!IsSpecialLocus(chrom, i)) continue;
                    var slot = chrom.Loci[i];
                    if (slot.IsEmpty) continue;
                    report.Changed = true;
                    int free = FindFreeLegalSlot(chrom, i + 1);
                    if (free < 0) free = FindFreeLegalSlot(chrom, 0);
                    if (free >= 0) { chrom.Loci[free] = slot; report.RescuedGenes++; }
                    else report.ClearedGenes++;
                    chrom.Loci[i] = LocusSlot.Empty();
                }
            }
            return report;
        }

        private static bool NormalizeIndexList(List<int> pList, int pLociCount)
        {
            if (pList == null) return false;
            // 常规读写已按升序去重，无需为每条染色体分配临时集合。
            int previous = -1;
            for (int i = 0; i < pList.Count; i++)
            {
                int idx = pList[i];
                if (idx <= previous || idx >= pLociCount)
                {
                    pList.Sort();
                    int write = 0;
                    for (int read = 0; read < pList.Count; read++)
                    {
                        int value = pList[read];
                        if (value < 0 || value >= pLociCount || (write > 0 && value == pList[write - 1])) continue;
                        pList[write++] = value;
                    }
                    pList.RemoveRange(write, pList.Count - write);
                    return true;
                }
                previous = idx;
            }
            return false;
        }

        private static int FindFreeLegalSlot(GenomeChromosome pChrom, int pStart)
        {
            for (int i = pStart; i < pChrom.Loci.Count; i++)
            {
                if (IsSpecialLocus(pChrom, i)) continue;
                if (pChrom.Loci[i].IsEmpty) return i;
            }
            return -1;
        }
    }
}
