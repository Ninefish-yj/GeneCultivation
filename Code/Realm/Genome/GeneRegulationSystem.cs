using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using UnityEngine;

namespace Code.Realm.Genome
{
    /// <summary>
    /// 基因调控（B 级·调控者 / 第 5 阶解锁，仿“蜕凡逐格镀金”）：
    /// 单位晋入第 5 阶时不再只是拿一个称号，而是真实改写自身基因组（gc_genome）：
    /// · 突破瞬间：待挂基因按规范位点入位（跳过虚空/扩增位）、站错位点的基因归位、
    ///   表达层级保底抬到高表达(3)、本命基因等阶 +1（如 火Ⅰ→火Ⅱ），随后再推进一格；
    /// · 6 阶及以上每次突破：表达保底抬到过表达(4)，并再推进一格；
    /// · 每年修炼（复用年度修炼产出）累积 gc_reg_progress，满一格就推进一格：
    ///   本命基因优先 → 表达层级低者优先 → 位点序；表达 +1 至突变(5)，满 5 后基因等阶 +1（Ⅰ→Ⅵ）。
    /// 所有改动写回染色体位点 + 旧键 + 已解锁列表，并即刻重算属性/连锁。
    /// </summary>
    public static class GeneRegulationSystem
    {
        public const int UnlockTier = 5;
        public const int FirstEnterExprFloor = 3;
        public const int HighTierExprFloor = 4;
        public const string K_REG_PROGRESS = "gc_reg_progress";

        private static bool _resolverBound;
        private static GeneRegulationCore.GeneResolver _resolver;

        private static GeneRegulationCore.GeneResolver Resolver
        {
            get
            {
                if (!_resolverBound)
                {
                    _resolverBound = true;
                    _resolver = ResolveGene;
                }
                return _resolver;
            }
        }

        private static bool ResolveGene(string pGeneId, out GeneRegulationCore.GeneInfo pInfo)
        {
            pInfo = default;
            var info = ElementDef.GetById(pGeneId);
            if (info == null) return false;
            string kind;
            int grade;
            if (!GeneRegulationCore.TryParseGrade(pGeneId, out kind, out grade)) return false;
            pInfo = new GeneRegulationCore.GeneInfo
            {
                Kind = kind,
                Grade = grade,
                Group = info.Group,
                Period = info.Period
            };
            return true;
        }

        public static bool CanRegulate(Actor pActor)
        {
            if (pActor == null || !pActor.isAlive()) return false;
            if (!CultivationData.IsAscended(pActor)) return false;
            return CultivationData.GetRealmTier(pActor) >= UnlockTier;
        }

        /// <summary>本命基因 kind（由已觉醒超能的本源本质基因推出，例：gene_ess_fire）。</summary>
        public static string CoreKindOf(Actor pActor)
        {
            try
            {
                var entry = Code.Realm.AbilityCodex.AbilityCodexIdentity.Get(pActor);
                if (entry == null) return null;
                string gene = Code.Realm.AbilityCodex.AbilityCodexGenes.EssenceGeneOf(entry);
                string kind;
                int grade;
                if (!string.IsNullOrEmpty(gene) && GeneRegulationCore.TryParseGrade(gene, out kind, out grade))
                    return kind;
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[基因调控] 读取本命基因失败: " + e.Message);
            }
            return null;
        }

        public static float GetProgress(Actor pActor)
        {
            if (pActor == null) return 0f;
            var data = ActorDataAccessor.GetData(pActor);
            if (data == null || data.custom_data_float == null) return 0f;
            float v;
            data.custom_data_float.TryGetValue(K_REG_PROGRESS, out v);
            return v < 0f ? 0f : v;
        }

        private static void SaveProgress(Actor pActor, float pValue)
        {
            if (pActor == null) return;
            var data = ActorDataAccessor.GetData(pActor);
            if (data == null) return;
            if (data.custom_data_float == null) data.custom_data_float = new CustomDataContainer<float>();
            data.custom_data_float[K_REG_PROGRESS] = Mathf.Max(0f, pValue);
        }

        /// <summary>推进一格所需的年度修炼产出（与 GenomeCultivationProgress 同基准，约 2.5 年一格）。</summary>
        public static float GetStepRequirement(Actor pActor)
        {
            int tier = CultivationData.GetRealmTier(pActor);
            float baseGain = 15f;
            if (tier >= 4) baseGain = 10f;
            if (tier >= 7) baseGain = 7f;
            if (tier >= 10) baseGain = 5f;
            return baseGain * 2.5f;
        }

        /// <summary>年度修炼入口：达到第 5 阶后累积调控进度，满一格推进一处位点（可连续推多格）。</summary>
        public static void AddProgress(Actor pActor, float pAmount)
        {
            if (pAmount <= 0f || !CanRegulate(pActor)) return;
            float progress = GetProgress(pActor) + pAmount;
            int guard = 0;
            while (guard++ < 4)
            {
                float req = GetStepRequirement(pActor);
                if (progress < req) break;
                if (!PerformStep(pActor, true))
                {
                    progress = 0f;
                    break;
                }
                progress -= req;
            }
            SaveProgress(pActor, progress);
        }

        /// <summary>突破入口：5 阶“入调控”一次成型；6 阶及以上每次突破再推进一格。</summary>
        public static void OnBreakthrough(Actor pActor, int pNewTier)
        {
            if (pActor == null || !pActor.isAlive()) return;
            if (pNewTier < UnlockTier) return;
            if (!CultivationData.IsAscended(pActor)) return;

            try
            {
                var chroms = GenomeData.GetChromosomes(pActor);
                if (chroms == null || chroms.Count == 0) return;

                bool dirty = false;

                // 1) 已解锁但未入位的基因挂上（只进标准位点）
                if (MountPending(pActor, chroms)) dirty = true;

                // 2) 站错位点的基因归位
                if (GeneRegulationCore.NormalizeLoci(chroms, Resolver) > 0) dirty = true;

                // 3) 表达层级保底：入 5 阶抬到高表达(3)，6 阶及以上抬到过表达(4)
                int floor = pNewTier <= UnlockTier ? FirstEnterExprFloor : HighTierExprFloor;
                if (GeneRegulationCore.RaiseExpressionFloor(chroms, floor) > 0) dirty = true;

                // 4) 入 5 阶：本命基因等阶 +1（火Ⅰ→火Ⅱ…），这是“真正的基因改写”的直观记号
                if (pNewTier == UnlockTier)
                {
                    string coreKind = CoreKindOf(pActor);
                    GeneRegulationCore.RegulationChange coreChange;
                    if (GeneRegulationCore.TryUpgradeKindGrade(chroms, Resolver, coreKind, out coreChange))
                    {
                        ApplyChangeBookkeeping(pActor, coreChange);
                        DSDebug.Verbose("[基因调控] " + pActor.getName() + " 晋入调控者，本命基因升阶: " + coreChange.OldGeneId + " -> " + coreChange.NewGeneId);
                        dirty = true;
                    }
                }

                // 5) 再推进一格（表达层级 +1；若已满则等阶 +1）
                GeneRegulationCore.RegulationChange change;
                if (GeneRegulationCore.TryRegulateNext(chroms, Resolver, CoreKindOf(pActor), out change))
                {
                    ApplyChangeBookkeeping(pActor, change);
                    DSDebug.Verbose("[基因调控] " + pActor.getName() + " 突破调控 " + change.OldGeneId + " 表达 " + change.OldExpr + "->" + change.NewExpr + (change.GradeUp ? " 等阶 " + change.OldGeneId + "->" + change.NewGeneId : ""));
                    dirty = true;
                }

                if (dirty)
                {
                    PersistAll(pActor, chroms);
                    RefreshAfterRegulation(pActor);
                }

                if (pNewTier == UnlockTier)
                {
                    try
                    {
                        string msg = string.Format(Code.UI.UILocalization.Get("notify_gene_regulation"), TitleSuffixManager.GetBaseName(pActor));
                        DSNotificationManager.NotifyInfo(msg, "#7FD6FF");
                    }
                    catch (Exception ex) { DSDebug.Verbose("[基因调控] 通知失败: " + ex.Message); }
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning("[基因调控] OnBreakthrough 异常: " + e.Message);
            }
        }

        /// <summary>立即推进一格（调试面板/测试用）。返回是否发生改写。</summary>
        public static bool ForceRegulateStep(Actor pActor)
        {
            if (pActor == null || !pActor.isAlive()) return false;
            try
            {
                var chroms = GenomeData.GetChromosomes(pActor);
                if (chroms == null || chroms.Count == 0) return false;
                bool dirty = MountPending(pActor, chroms);
                if (GeneRegulationCore.NormalizeLoci(chroms, Resolver) > 0) dirty = true;
                GeneRegulationCore.RegulationChange change;
                if (GeneRegulationCore.TryRegulateNext(chroms, Resolver, CoreKindOf(pActor), out change))
                {
                    ApplyChangeBookkeeping(pActor, change);
                    dirty = true;
                }
                if (dirty)
                {
                    PersistAll(pActor, chroms);
                    RefreshAfterRegulation(pActor);
                    return true;
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning("[基因调控] ForceRegulateStep 异常: " + e.Message);
            }
            return false;
        }

        /// <summary>当前已调控/可调控格数摘要（给面板与日志用）。</summary>
        public static int GetPendingStepCount(Actor pActor)
        {
            if (pActor == null) return 0;
            try
            {
                var chroms = GenomeData.GetChromosomes(pActor);
                return GeneRegulationCore.CountPendingSteps(chroms, Resolver);
            }
            catch { return 0; }
        }

        private static bool MountPending(Actor pActor, List<GenomeChromosome> pChroms)
        {
            bool changed = false;
            var activated = GenomeEffects.MergeActivated(pActor);
            if (activated == null || activated.Count == 0) return false;
            var seen = new HashSet<string>();
            for (int i = 0; i < activated.Count; i++)
            {
                string geneId = activated[i];
                if (string.IsNullOrEmpty(geneId) || !seen.Add(geneId)) continue;
                if (GeneRegulationCore.IsMounted(pChroms, geneId)) continue;
                int level = CultivationData.GetGeneExpressionLevel(pActor, geneId);
                if (level < GenomeDef.DefaultMountExpressionLevel) level = GenomeDef.DefaultMountExpressionLevel;
                if (GeneRegulationCore.TryMountAtCanonical(pChroms, Resolver, geneId, level)) changed = true;
            }
            return changed;
        }

        private static bool PerformStep(Actor pActor, bool pLog)
        {
            try
            {
                var chroms = GenomeData.GetChromosomes(pActor);
                if (chroms == null || chroms.Count == 0) return false;
                GeneRegulationCore.RegulationChange change;
                if (!GeneRegulationCore.TryRegulateNext(chroms, Resolver, CoreKindOf(pActor), out change))
                    return false;
                ApplyChangeBookkeeping(pActor, change);
                PersistAll(pActor, chroms);
                RefreshAfterRegulation(pActor);
                if (pLog)
                {
                    DSDebug.Verbose("[基因调控] " + pActor.getName() + " 年度调控 " + change.OldGeneId +
                        (change.GradeUp
                            ? " 等阶升阶 -> " + change.NewGeneId + "（表达 " + change.NewExpr + "）"
                            : " 表达层级 " + change.OldExpr + " -> " + change.NewExpr));
                }
                return true;
            }
            catch (Exception e)
            {
                DSDebug.Warning("[基因调控] PerformStep 异常: " + e.Message);
                return false;
            }
        }

        /// <summary>基因等阶升阶时：把已解锁列表里的旧基因替换成新基因，并写入新基因的表达层级键。</summary>
        private static void ApplyChangeBookkeeping(Actor pActor, GeneRegulationCore.RegulationChange pChange)
        {
            if (pChange.GradeUp && pChange.OldGeneId != pChange.NewGeneId)
            {
                CultivationData.ReplaceUnlockedElement(pActor, pChange.OldGeneId, pChange.NewGeneId);
                CultivationData.SetGeneExpressionLevel(pActor, pChange.NewGeneId, pChange.NewExpr);
            }
            else
            {
                CultivationData.SetGeneExpressionLevel(pActor, pChange.OldGeneId, pChange.NewExpr);
            }
        }

        /// <summary>保存染色体，并把所有位点的表达层级双写到旧键 gene_expr_*（含保底/归位改动）。</summary>
        private static void PersistAll(Actor pActor, List<GenomeChromosome> pChroms)
        {
            GenomeData.SaveChromosomes(pActor, pChroms);
            for (int c = 0; c < pChroms.Count; c++)
            {
                var chrom = pChroms[c];
                if (chrom == null || chrom.Loci == null) continue;
                for (int i = 0; i < chrom.Loci.Count; i++)
                {
                    var slot = chrom.Loci[i];
                    if (slot.IsEmpty) continue;
                    CultivationData.SetGeneExpressionLevel(pActor, slot.GeneId, slot.ExprLevel);
                }
            }
        }

        private static void RefreshAfterRegulation(Actor pActor)
        {
            try { GenomeEffects.InvalidateCache(pActor); } catch { }
            try { GeneLinkageSystem.CheckAllLinkages(pActor); } catch (Exception e) { DSDebug.Verbose("[基因调控] 连锁重算异常: " + e.Message); }
            try { GeneStatBonus.ApplyAnnual(pActor); } catch (Exception e) { DSDebug.Verbose("[基因调控] 属性重算异常: " + e.Message); }
        }
    }
}