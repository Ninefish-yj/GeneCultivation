using System;
using System.Collections.Generic;

namespace Code.Realm.Genome
{
    /// <summary>
    /// 基因调控（纯逻辑，不依赖 Unity / WorldBox，供单测直接链接）：
    /// B 级·调控者（第 5 阶）及以上的单位，按“蜕凡逐格镀金”的方式逐位点改写自身基因组：
    /// 1) 待挂基因按规范位点入位（跳过虚空位 / 扩增位）；
    /// 2) 站错位点的基因归位到其规范位点（Period - 1）；
    /// 3) 表达层级保底抬升（入阶即高表达）；
    /// 4) 逐格调控：本命基因优先 → 表达层级低者优先 → 位点序；
    ///    表达层级 +1，直到突变(5)；满 5 后基因等阶 +1（Ⅰ→Ⅵ）。
    /// </summary>
    public static class GeneRegulationCore
    {
        public const int MaxExpressionLevel = 5;
        public const int MaxGeneGrade = 6;
        public const int MinExpressionLevel = 0;

        public struct GeneInfo
        {
            public string Kind; // 例：gene_ess_fire
            public int Grade;   // 1..6
            public int Group;   // 0 本质 / 1 机制
            public int Period;  // 1 起，规范位点 = Period - 1
        }

        public delegate bool GeneResolver(string pGeneId, out GeneInfo pInfo);

        public struct RegulationChange
        {
            public int ChromIndex;
            public int LocusIndex;
            public string Kind;
            public string OldGeneId;
            public string NewGeneId;
            public int OldExpr;
            public int NewExpr;
            public bool GradeUp;
        }

        public static bool TryParseGrade(string pGeneId, out string pKind, out int pGrade)
        {
            pKind = null;
            pGrade = 0;
            if (string.IsNullOrEmpty(pGeneId)) return false;
            if (!pGeneId.StartsWith("gene_ess_", StringComparison.Ordinal)) return false;
            int underscore = pGeneId.LastIndexOf('_');
            if (underscore <= 0 || underscore >= pGeneId.Length - 1) return false;
            int grade;
            if (!int.TryParse(pGeneId.Substring(underscore + 1), out grade)) return false;
            if (grade < 1 || grade > MaxGeneGrade) return false;
            pKind = pGeneId.Substring(0, underscore);
            pGrade = grade;
            return true;
        }

        public static string WithGrade(string pKind, int pGrade)
        {
            if (pGrade < 1) pGrade = 1;
            if (pGrade > MaxGeneGrade) pGrade = MaxGeneGrade;
            return pKind + "_" + pGrade;
        }

        public static int ChromosomeIndexOf(List<GenomeChromosome> pChroms, int pGroup)
        {
            if (pChroms == null) return -1;
            string want = pGroup == 0 ? "m" : "s"; // 与 GenomeLayout.EssenceTypeCode / MechanismTypeCode 对齐
            for (int i = 0; i < pChroms.Count; i++)
            {
                if (pChroms[i] != null && pChroms[i].TypeCode == want) return i;
            }
            if (pGroup == 0 || pGroup == 1)
                return pGroup < pChroms.Count ? pGroup : -1;
            return -1;
        }

        public static bool IsStandardLocus(GenomeChromosome pChrom, int pIndex)
        {
            if (pChrom == null || pChrom.Loci == null) return false;
            if (pIndex < 0 || pIndex >= pChrom.Loci.Count) return false;
            return !pChrom.IsVoid(pIndex) && !pChrom.IsAmplifier(pIndex);
        }

        public static bool IsMounted(List<GenomeChromosome> pChroms, string pGeneId)
        {
            if (pChroms == null || string.IsNullOrEmpty(pGeneId)) return false;
            for (int c = 0; c < pChroms.Count; c++)
            {
                var chrom = pChroms[c];
                if (chrom == null || chrom.Loci == null) continue;
                for (int i = 0; i < chrom.Loci.Count; i++)
                {
                    if (chrom.Loci[i].GeneId == pGeneId) return true;
                }
            }
            return false;
        }

        /// <summary>已在位但站错位点的基因挪回规范位点（规范位点空且为标准位点时）。返回移动数量。</summary>
        public static int NormalizeLoci(List<GenomeChromosome> pChroms, GeneResolver pResolver)
        {
            if (pChroms == null) return 0;
            int moved = 0;
            for (int c = 0; c < pChroms.Count; c++)
            {
                var chrom = pChroms[c];
                if (chrom == null || chrom.Loci == null) continue;
                for (int i = 0; i < chrom.Loci.Count; i++)
                {
                    var slot = chrom.Loci[i];
                    if (slot.IsEmpty) continue;
                    GeneInfo info;
                    if (!pResolver(slot.GeneId, out info)) continue;
                    int targetChromIndex = ChromosomeIndexOf(pChroms, info.Group);
                    if (targetChromIndex < 0 || targetChromIndex >= pChroms.Count) continue;
                    var targetChrom = pChroms[targetChromIndex];
                    int targetLocus = info.Period - 1;
                    if (!IsStandardLocus(targetChrom, targetLocus)) continue;
                    if (targetChromIndex == c && targetLocus == i) continue;
                    if (!targetChrom.Loci[targetLocus].IsEmpty) continue;
                    targetChrom.Loci[targetLocus] = slot;
                    chrom.Loci[i] = LocusSlot.Empty();
                    moved++;
                }
            }
            return moved;
        }

        /// <summary>把基因放到规范位点；被占/不合法时回退到载体染色体、再回退到任意染色体的第一个标准空位。</summary>
        public static bool TryMountAtCanonical(List<GenomeChromosome> pChroms, GeneResolver pResolver, string pGeneId, int pExprLevel)
        {
            if (pChroms == null || string.IsNullOrEmpty(pGeneId)) return false;
            GeneInfo info;
            int targetChromIndex = -1;
            int targetLocus = -1;
            if (pResolver(pGeneId, out info))
            {
                targetChromIndex = ChromosomeIndexOf(pChroms, info.Group);
                targetLocus = info.Period - 1;
            }
            if (targetChromIndex >= 0 && targetChromIndex < pChroms.Count)
            {
                var ch = pChroms[targetChromIndex];
                if (IsStandardLocus(ch, targetLocus) && ch.Loci[targetLocus].IsEmpty)
                {
                    ch.Loci[targetLocus] = new LocusSlot(pGeneId, pExprLevel);
                    return true;
                }
                if (TryPlaceFirstFree(ch, pGeneId, pExprLevel)) return true;
            }
            for (int c = 0; c < pChroms.Count; c++)
            {
                if (c == targetChromIndex) continue;
                if (TryPlaceFirstFree(pChroms[c], pGeneId, pExprLevel)) return true;
            }
            return false;
        }

        private static bool TryPlaceFirstFree(GenomeChromosome pChrom, string pGeneId, int pExprLevel)
        {
            if (pChrom == null || pChrom.Loci == null) return false;
            for (int i = 0; i < pChrom.Loci.Count; i++)
            {
                if (!IsStandardLocus(pChrom, i)) continue;
                if (!pChrom.Loci[i].IsEmpty) continue;
                pChrom.Loci[i] = new LocusSlot(pGeneId, pExprLevel);
                return true;
            }
            return false;
        }

        /// <summary>把每个已入位基因的表达层级抬到至少 pMinLevel（不会下调）。返回改动数量。</summary>
        public static int RaiseExpressionFloor(List<GenomeChromosome> pChroms, int pMinLevel)
        {
            if (pChroms == null) return 0;
            if (pMinLevel < MinExpressionLevel) pMinLevel = MinExpressionLevel;
            if (pMinLevel > MaxExpressionLevel) pMinLevel = MaxExpressionLevel;
            int changed = 0;
            for (int c = 0; c < pChroms.Count; c++)
            {
                var chrom = pChroms[c];
                if (chrom == null || chrom.Loci == null) continue;
                for (int i = 0; i < chrom.Loci.Count; i++)
                {
                    var slot = chrom.Loci[i];
                    if (slot.IsEmpty) continue;
                    if (slot.ExprLevel >= pMinLevel) continue;
                    chrom.Loci[i] = new LocusSlot(slot.GeneId, pMinLevel);
                    changed++;
                }
            }
            return changed;
        }

        /// <summary>本命基因等阶 +1（Ⅰ→Ⅱ…→Ⅵ），保持表达层级。找不到可升阶的本命基因返回 false。</summary>
        public static bool TryUpgradeKindGrade(List<GenomeChromosome> pChroms, GeneResolver pResolver, string pKind, out RegulationChange pChange)
        {
            pChange = default;
            if (pChroms == null || string.IsNullOrEmpty(pKind)) return false;
            for (int c = 0; c < pChroms.Count; c++)
            {
                var chrom = pChroms[c];
                if (chrom == null || chrom.Loci == null) continue;
                for (int i = 0; i < chrom.Loci.Count; i++)
                {
                    var slot = chrom.Loci[i];
                    if (slot.IsEmpty) continue;
                    GeneInfo info;
                    if (!pResolver(slot.GeneId, out info)) continue;
                    if (info.Kind != pKind) continue;
                    if (info.Grade >= MaxGeneGrade) continue;
                    string nextId = WithGrade(pKind, info.Grade + 1);
                    GeneInfo probe;
                    if (!pResolver(nextId, out probe)) continue;
                    chrom.Loci[i] = new LocusSlot(nextId, slot.ExprLevel);
                    pChange = new RegulationChange
                    {
                        ChromIndex = c,
                        LocusIndex = i,
                        Kind = pKind,
                        OldGeneId = slot.GeneId,
                        NewGeneId = nextId,
                        OldExpr = slot.ExprLevel,
                        NewExpr = slot.ExprLevel,
                        GradeUp = true
                    };
                    return true;
                }
            }
            return false;
        }

        /// <summary>选出下一个要调控的位点并原位改写：本命 kind 优先 → 表达层级低者优先 → 位点序。全部满级返回 false。</summary>
        public static bool TryRegulateNext(List<GenomeChromosome> pChroms, GeneResolver pResolver, string pCoreKind, out RegulationChange pChange)
        {
            pChange = default;
            if (pChroms == null) return false;
            int bestChrom = -1;
            int bestLocus = -1;
            int bestScore = int.MaxValue;
            string bestKind = null;
            int bestGrade = 0;
            int bestExpr = 0;
            bool bestGradeUp = false;

            for (int c = 0; c < pChroms.Count; c++)
            {
                var chrom = pChroms[c];
                if (chrom == null || chrom.Loci == null) continue;
                for (int i = 0; i < chrom.Loci.Count; i++)
                {
                    var slot = chrom.Loci[i];
                    if (slot.IsEmpty) continue;
                    GeneInfo info;
                    if (!pResolver(slot.GeneId, out info)) continue;
                    bool canExpr = slot.ExprLevel < MaxExpressionLevel;
                    bool canGrade = !canExpr && info.Grade < MaxGeneGrade;
                    if (!canExpr && !canGrade) continue;
                    if (canGrade)
                    {
                        GeneInfo probe;
                        if (!pResolver(WithGrade(info.Kind, info.Grade + 1), out probe)) continue;
                    }
                    bool core = !string.IsNullOrEmpty(pCoreKind) && info.Kind == pCoreKind;
                    int score = (core ? 0 : 100000) + slot.ExprLevel * 100 + (canGrade ? 50 : 0) + c * 64 + i;
                    if (score < bestScore)
                    {
                        bestScore = score;
                        bestChrom = c;
                        bestLocus = i;
                        bestKind = info.Kind;
                        bestGrade = info.Grade;
                        bestExpr = slot.ExprLevel;
                        bestGradeUp = canGrade;
                    }
                }
            }

            if (bestChrom < 0) return false;
            var targetChrom = pChroms[bestChrom];
            var old = targetChrom.Loci[bestLocus];
            if (!bestGradeUp)
            {
                int nextExpr = Math.Min(MaxExpressionLevel, bestExpr + 1);
                targetChrom.Loci[bestLocus] = new LocusSlot(old.GeneId, nextExpr);
                pChange = new RegulationChange
                {
                    ChromIndex = bestChrom,
                    LocusIndex = bestLocus,
                    Kind = bestKind,
                    OldGeneId = old.GeneId,
                    NewGeneId = old.GeneId,
                    OldExpr = old.ExprLevel,
                    NewExpr = nextExpr,
                    GradeUp = false
                };
                return true;
            }

            string newGeneId = WithGrade(bestKind, bestGrade + 1);
            targetChrom.Loci[bestLocus] = new LocusSlot(newGeneId, bestExpr);
            pChange = new RegulationChange
            {
                ChromIndex = bestChrom,
                LocusIndex = bestLocus,
                Kind = bestKind,
                OldGeneId = old.GeneId,
                NewGeneId = newGeneId,
                OldExpr = old.ExprLevel,
                NewExpr = bestExpr,
                GradeUp = true
            };
            return true;
        }

        /// <summary>统计从当前状态走到全满还需调控的总格数（每格先补表达到 5，再逐级升阶到 Ⅵ），用于 UI / 摘要。</summary>
        public static int CountPendingSteps(List<GenomeChromosome> pChroms, GeneResolver pResolver)
        {
            if (pChroms == null) return 0;
            int total = 0;
            for (int c = 0; c < pChroms.Count; c++)
            {
                var chrom = pChroms[c];
                if (chrom == null || chrom.Loci == null) continue;
                for (int i = 0; i < chrom.Loci.Count; i++)
                {
                    var slot = chrom.Loci[i];
                    if (slot.IsEmpty) continue;
                    GeneInfo info;
                    if (!pResolver(slot.GeneId, out info)) continue;
                    total += Math.Max(0, MaxExpressionLevel - slot.ExprLevel);
                    total += Math.Max(0, MaxGeneGrade - info.Grade);
                }
            }
            return total;
        }
    }
}