using System;
using System.Collections.Generic;

namespace Code.Realm.Genome
{
    /// <summary>
    /// 基因调控（纯逻辑，不依赖 Unity / WorldBox，供单测直接链接）：
    /// B 级·调控者（第 5 阶）及以上的单位，按“蜕凡逐格镀金”的方式逐位点改写自身基因组：
    /// 1) 待挂基因放入任意原版染色体的任意普通空位（跳过虚空位 / 扩增位）；
    /// 2) 不按基因分组/推荐位点迁移已入位基因（单组口径，任意普通位即合法）；
    /// 3) 逐格调控：本命基因优先 → 基因等阶低者优先 → 位点序；直接升基因等阶（Ⅰ→Ⅵ）。
    /// 基因效果按 ElementDef.EffectValue 基础值固定 100% 结算。
    /// </summary>
    public static class GeneRegulationCore
    {
        public const int MaxGeneGrade = 6;
        public const int UnlockTier = 5;
        public const int TrueGodTier = 12;
        public const int TierSpan = TrueGodTier - UnlockTier + 1; // 5→12 共 8 阶

        public struct GeneInfo
        {
            public string Kind; // 例：gene_ess_fire
            public int Grade;   // 1..6
        }

        public delegate bool GeneResolver(string pGeneId, out GeneInfo pInfo);

        public struct RegulationChange
        {
            public int ChromIndex;
            public int LocusIndex;
            public string Kind;
            public string OldGeneId;
            public string NewGeneId;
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

        /// <summary>把基因放入任意原版染色体的第一个普通空位（跳过虚空位/扩增位，不再按 Group/Period 绑定载体）。</summary>
        public static bool TryMountFirstFree(List<GenomeChromosome> pChroms, string pGeneId)
        {
            if (pChroms == null || string.IsNullOrEmpty(pGeneId)) return false;
            for (int c = 0; c < pChroms.Count; c++)
            {
                if (TryPlaceFirstFree(pChroms[c], pGeneId)) return true;
            }
            return false;
        }

        private static bool TryPlaceFirstFree(GenomeChromosome pChrom, string pGeneId)
        {
            if (pChrom == null || pChrom.Loci == null) return false;
            for (int i = 0; i < pChrom.Loci.Count; i++)
            {
                if (!IsStandardLocus(pChrom, i)) continue;
                if (!pChrom.Loci[i].IsEmpty) continue;
                pChrom.Loci[i] = new LocusSlot(pGeneId);
                return true;
            }
            return false;
        }

        /// <summary>本命基因等阶 +1（Ⅰ→Ⅱ…→Ⅵ）。找不到可升阶的本命基因返回 false。</summary>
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
                    chrom.Loci[i] = new LocusSlot(nextId);
                    pChange = new RegulationChange
                    {
                        ChromIndex = c,
                        LocusIndex = i,
                        Kind = pKind,
                        OldGeneId = slot.GeneId,
                        NewGeneId = nextId,
                        GradeUp = true
                    };
                    return true;
                }
            }
            return false;
        }

        /// <summary>统计基因组中的普通位点总数（排除虚空位与扩增位，不要求已放基因）。</summary>
        public static int CountOrdinaryLoci(List<GenomeChromosome> pChroms)
        {
            if (pChroms == null) return 0;
            int count = 0;
            for (int c = 0; c < pChroms.Count; c++)
            {
                var chrom = pChroms[c];
                if (chrom == null || chrom.Loci == null) continue;
                for (int i = 0; i < chrom.Loci.Count; i++)
                    if (IsStandardLocus(chrom, i)) count++;
            }
            return count;
        }

        /// <summary>
        /// 阶位累计调控目标格数：5 阶入场 ceil(N/8)，6→11 阶按 ceil(N*(tier-4)/8) 累积，
        /// 12 阶真神级必须达到 N（覆盖全部普通位点），避免 5→12 仅 8 次突破每次都 1 格导致真神无法cover。
        /// </summary>
        public static int CumulativeTargetSteps(List<GenomeChromosome> pChroms, int pTier)
        {
            int ordinary = CountOrdinaryLoci(pChroms);
            if (ordinary <= 0 || pTier < UnlockTier) return 0;
            if (pTier >= TrueGodTier) return ordinary;
            int offset = pTier - (UnlockTier - 1); // 5→1 ... 11→7
            return (int)Math.Ceiling(ordinary * (double)offset / TierSpan);
        }

        /// <summary>每次突破/年度一个进度单位推进的格数（与基因组规模成比例，年度修炼可加速）。</summary>
        public static int StepsPerGain(List<GenomeChromosome> pChroms)
        {
            int ordinary = CountOrdinaryLoci(pChroms);
            if (ordinary <= 0) return 1;
            return Math.Max(1, (int)Math.Ceiling(ordinary / (double)TierSpan));
        }

        /// <summary>按目标累计格数执行尽可能多的升阶（不修改其它位点）；返回实际执行格数。</summary>
        public static int RunStepsToCumulative(List<GenomeChromosome> pChroms, GeneResolver pResolver,
            string pCoreKind, int pTargetSteps, int pAlreadyDone)
        {
            int executed = 0;
            int need = Math.Max(0, pTargetSteps - pAlreadyDone);
            int guard = Math.Max(1, CountOrdinaryLoci(pChroms)) * MaxGeneGrade + need + 16;
            for (int i = 0; i < need && guard-- > 0; i++)
            {
                RegulationChange change;
                if (!TryRegulateNextInternal(pChroms, pResolver, pCoreKind, out change)) break;
                executed++;
            }
            return executed;
        }

        /// <summary>真神收尾：只补空普通位，不动已放好的基因；候选基因依次填入，返回实际补挂数。</summary>
        public static int FillEmptyOrdinaryLoci(List<GenomeChromosome> pChroms, IReadOnlyList<string> pCandidateGeneIds)
        {
            if (pChroms == null) return 0;
            int filled = 0;
            int cursor = 0;
            for (int c = 0; c < pChroms.Count; c++)
            {
                var chrom = pChroms[c];
                if (chrom == null || chrom.Loci == null) continue;
                for (int i = 0; i < chrom.Loci.Count; i++)
                {
                    if (!IsStandardLocus(chrom, i)) continue;
                    if (!chrom.Loci[i].IsEmpty) continue;
                    if (pCandidateGeneIds == null || pCandidateGeneIds.Count == 0) return filled;
                    string geneId = null;
                    while (cursor < pCandidateGeneIds.Count)
                    {
                        string candidate = pCandidateGeneIds[cursor++];
                        if (string.IsNullOrEmpty(candidate)) continue;
                        if (IsMounted(pChroms, candidate)) continue;
                        geneId = candidate;
                        break;
                    }
                    if (geneId == null) break;
                    chrom.Loci[i] = new LocusSlot(geneId);
                    filled++;
                }
            }
            return filled;
        }

        /// <summary>选出下一个要调控的位点并原位升阶：等阶低者优先（保证轮转覆盖全部普通位点）→ 本命 kind 优先 → 位点序。全部 Ⅵ 阶返回 false。</summary>
        public static bool TryRegulateNext(List<GenomeChromosome> pChroms, GeneResolver pResolver, string pCoreKind, out RegulationChange pChange)
        {
            return TryRegulateNextInternal(pChroms, pResolver, pCoreKind, out pChange);
        }

        private static bool TryRegulateNextInternal(List<GenomeChromosome> pChroms, GeneResolver pResolver, string pCoreKind, out RegulationChange pChange)
        {
            pChange = default;
            if (pChroms == null) return false;
            int bestChrom = -1;
            int bestLocus = -1;
            string bestKind = null;
            int bestGrade = 0;
            bool bestCore = false;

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
                    if (info.Grade >= MaxGeneGrade) continue;
                    if (!pResolver(WithGrade(info.Kind, info.Grade + 1), out _)) continue;
                    bool core = !string.IsNullOrEmpty(pCoreKind) && info.Kind == pCoreKind;
                    bool better = bestChrom < 0
                        || info.Grade < bestGrade
                        || (info.Grade == bestGrade && core && !bestCore)
                        || (info.Grade == bestGrade && core == bestCore && (c < bestChrom || (c == bestChrom && i < bestLocus)));
                    if (better)
                    {
                        bestChrom = c;
                        bestLocus = i;
                        bestKind = info.Kind;
                        bestGrade = info.Grade;
                        bestCore = core;
                    }
                }
            }

            if (bestChrom < 0) return false;
            var targetChrom = pChroms[bestChrom];
            var old = targetChrom.Loci[bestLocus];
            string newGeneId = WithGrade(bestKind, bestGrade + 1);
            targetChrom.Loci[bestLocus] = new LocusSlot(newGeneId);
            pChange = new RegulationChange
            {
                ChromIndex = bestChrom,
                LocusIndex = bestLocus,
                Kind = bestKind,
                OldGeneId = old.GeneId,
                NewGeneId = newGeneId,
                GradeUp = true
            };
            return true;
        }

        /// <summary>统计从当前状态走到全满还需升阶的总格数（每条已挂载基因升到 Ⅵ），用于 UI / 摘要。</summary>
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
                    total += Math.Max(0, MaxGeneGrade - info.Grade);
                }
            }
            return total;
        }
    }
}
