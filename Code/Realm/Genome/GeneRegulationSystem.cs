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
    /// · 突破瞬间：待挂基因放入任意原版染色体的普通空位（跳过虚空/扩增位）、本命基因等阶 +1（如 火Ⅰ→火Ⅱ），随后再推进一格；
    /// · 6 阶及以上每次突破：再推进一格；
    /// · 每年修炼（复用年度修炼产出）累积 gc_reg_progress，满一格就推进一格：
    ///   本命基因优先 → 等阶低者优先 → 位点序；直接升基因等阶（Ⅰ→Ⅵ）。
    /// 所有改动写回染色体位点 + 已解锁列表，并即刻重算属性/连锁。
    /// </summary>
    public static class GeneRegulationSystem
    {
        public const int UnlockTier = GeneRegulationCore.UnlockTier;
        public const int TrueGodTier = GeneRegulationCore.TrueGodTier;
        public const string K_REG_PROGRESS = "gc_reg_progress";
        public const string K_REG_STEPS = "gc_reg_steps";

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
                Grade = grade
            };
            return true;
        }

        public static bool CanRegulate(Actor pActor)
        {
            if (pActor == null || !pActor.isAlive()) return false;
            if (!CultivationData.IsAscended(pActor)) return false;
            return CultivationData.GetRealmTier(pActor) >= UnlockTier;
        }

        /// <summary>本命基因 kind（由已觉醒超能的基因推出，例：gene_ess_fire）。</summary>
        public static string CoreKindOf(Actor pActor)
        {
            try
            {
                var entry = Code.Realm.AbilityCodex.AbilityCodexIdentity.Get(pActor);
                if (entry == null) return null;
                string gene = Code.Realm.AbilityCodex.AbilityCodexGenes.PrimaryGeneOf(entry);
                string kind;
                int grade;
                if (!string.IsNullOrEmpty(gene) && GeneRegulationCore.TryParseGrade(gene, out kind, out grade))
                    return kind;
            }
            catch (Exception e)
            { Code.Core.Safe.Report("GeneReg", e); }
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

        public static int GetRegulatedSteps(Actor pActor)
        {
            if (pActor == null) return 0;
            var data = ActorDataAccessor.GetData(pActor);
            if (data == null || data.custom_data_float == null) return 0;
            float v;
            data.custom_data_float.TryGetValue(K_REG_STEPS, out v);
            return v < 0f ? 0 : (int)Math.Round(v);
        }

        private static void SetRegulatedSteps(Actor pActor, int pSteps)
        {
            if (pActor == null) return;
            var data = ActorDataAccessor.GetData(pActor);
            if (data == null) return;
            if (data.custom_data_float == null) data.custom_data_float = new CustomDataContainer<float>();
            data.custom_data_float[K_REG_STEPS] = Math.Max(0, pSteps);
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

        /// <summary>年度修炼入口：达到第 5 阶后累积调控进度，满一格按基因组规模推进多格升阶（年度可加速）。</summary>
        public static void AddProgress(Actor pActor, float pAmount)
        {
            if (pAmount <= 0f || !CanRegulate(pActor)) return;
            float progress = GetProgress(pActor) + pAmount;
            int guard = 0;
            while (guard++ < 8)
            {
                float req = GetStepRequirement(pActor);
                if (progress < req) break;
                var chroms = GenomeData.GetChromosomes(pActor);
                if (chroms == null || chroms.Count == 0) break;
                bool mounted = MountPending(pActor, chroms);
                int gain = GeneRegulationCore.StepsPerGain(chroms);
                int executed = ApplySteps(pActor, chroms, gain);
                if (executed <= 0)
                {
                    if (mounted)
                    {
                        PersistAll(pActor, chroms);
                        RefreshAfterRegulation(pActor);
                    }
                    progress = 0f;
                    break;
                }
                PersistAll(pActor, chroms);
                RefreshAfterRegulation(pActor);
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

                // 1) 已解锁但未入位的基因挂上（只进普通位点）
                if (MountPending(pActor, chroms)) dirty = true;

                // 2) 入 5 阶：本命基因等阶 +1（火Ⅰ→火Ⅱ…），这是“真正的基因改写”的直观记号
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

                // 3) 按基因组普通位点总数与阶位动态分摊：突破推进到该阶累计目标格数；
                //    12 阶真神级累计目标 = 普通位点总数，保证覆盖全部普通位点。
                int target = GeneRegulationCore.CumulativeTargetSteps(chroms, pNewTier);
                int done = GetRegulatedSteps(pActor);
                int need = Math.Max(0, target - done);
                int executed = ApplySteps(pActor, chroms, need);
                if (executed > 0) dirty = true;

                if (dirty)
                {
                    PersistAll(pActor, chroms);
                    RefreshAfterRegulation(pActor);
                }

                if (pNewTier >= TrueGodTier)
                {
                    FinalizeTrueGod(pActor, chroms);
                }

                if (pNewTier == UnlockTier)
                {
                    try
                    {
                        string msg = string.Format(Code.UI.UILocalization.Get("notify_gene_regulation"), TitleSuffixManager.GetBaseName(pActor));
                        DSNotificationManager.NotifyInfo(msg, "#7FD6FF");
                    }
                    catch (Exception ex) { Code.Core.Safe.Report("GeneReg", ex); }
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("GeneReg", e); }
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
                if (ApplySteps(pActor, chroms, 1) > 0) dirty = true;
                if (dirty)
                {
                    PersistAll(pActor, chroms);
                    RefreshAfterRegulation(pActor);
                    return true;
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("GeneReg", e); }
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
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneReg", __safeEx); return 0; }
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
                if (GeneRegulationCore.TryMountFirstFree(pChroms, geneId)) changed = true;
            }
            return changed;
        }

        /// <summary>连续推进指定格数升阶，逐格记账并累计已调控格数；返回实际执行格数。</summary>
        private static int ApplySteps(Actor pActor, List<GenomeChromosome> pChroms, int pCount)
        {
            if (pChroms == null || pCount <= 0) return 0;
            int executed = 0;
            int guard = Math.Max(1, pCount) + 32;
            string coreKind = CoreKindOf(pActor);
            while (executed < pCount && guard-- > 0)
            {
                GeneRegulationCore.RegulationChange change;
                if (!GeneRegulationCore.TryRegulateNext(pChroms, Resolver, coreKind, out change)) break;
                ApplyChangeBookkeeping(pActor, change);
                executed++;
            }
            if (executed > 0) SetRegulatedSteps(pActor, GetRegulatedSteps(pActor) + executed);
            if (executed > 0)
                DSDebug.Verbose("[基因调控] " + pActor.getName() + " 本次推进 " + executed + " 格，累计 " + GetRegulatedSteps(pActor));
            return executed;
        }

        /// <summary>
        /// 12 阶真神级收尾：若普通位点仍有空缺，仅补空位（不动已放好的基因/碱基）；
        /// 补完保存并尝试授予完美生命；若仍无法配齐则记录日志告知。
        /// </summary>
        private static void FinalizeTrueGod(Actor pActor, List<GenomeChromosome> pChroms)
        {
            try
            {
                bool dirty = false;
                var candidates = new List<string>();
                var seen = new HashSet<string>();
                foreach (var id in GenomeEffects.GetEffectiveGeneIds(pActor))
                    if (!string.IsNullOrEmpty(id) && seen.Add(id)) candidates.Add(id);
                int filled = GeneRegulationCore.FillEmptyOrdinaryLoci(pChroms, candidates);
                if (filled > 0)
                {
                    dirty = true;
                    DSDebug.Verbose("[基因调控] " + pActor.getName() + " 真神收尾补挂空普通位 " + filled + " 个");
                }
                if (dirty)
                {
                    PersistAll(pActor, pChroms);
                    RefreshAfterRegulation(pActor);
                }
                var progress = Code.Realm.Genome.PerfectLifeGrant.Evaluate(pActor);
                bool granted = Code.Realm.Genome.PerfectLifeGrant.TryGrant(pActor, pChroms);
                if (!progress.IsPerfect && !granted)
                {
                    Code.Core.DSDebug.Warning("[基因调控] " + pActor.getName() +
                        " 真神调控完成，但基因未能满足完美生命配对（" + progress.MatchedPairs + "/" + progress.TotalPairs +
                        "），已保留玩家基因与碱基不改写");
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("GeneReg", e); }
        }

        /// <summary>基因等阶升阶时：把已解锁列表里的旧基因替换成新基因。</summary>
        private static void ApplyChangeBookkeeping(Actor pActor, GeneRegulationCore.RegulationChange pChange)
        {
            if (pChange.GradeUp && pChange.OldGeneId != pChange.NewGeneId)
                CultivationData.ReplaceUnlockedElement(pActor, pChange.OldGeneId, pChange.NewGeneId);
        }

        /// <summary>保存染色体（唯一持久化路径）。</summary>
        private static void PersistAll(Actor pActor, List<GenomeChromosome> pChroms)
        {
            GenomeData.SaveChromosomes(pActor, pChroms);
        }

        private static void RefreshAfterRegulation(Actor pActor)
        {
            Code.Core.Safe.Run("GeneReg", () => { GenomeEffects.InvalidateCache(pActor); });
            Code.Core.Safe.Run("GeneReg", () => { GeneLinkageSystem.CheckAllLinkages(pActor); });
            Code.Core.Safe.Run("GeneReg", () => { GeneStatBonus.ApplyAnnual(pActor); });
        }
    }
}
