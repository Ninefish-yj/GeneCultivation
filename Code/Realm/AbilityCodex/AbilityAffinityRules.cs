using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 觉醒池权重纯逻辑（无 UnityEngine/Actor 依赖，可单测）：<see cref="AbilityCodexAffinity.WeightOf"/> 的核心。
    /// 主超能（各系 *_lord_01，如 fire_lord_01 火主）仅对本系亲和路径开放（须已解锁该系任一基因 gene_ess_&lt;系&gt;_*），
    /// 权重取「主宰」档最稀有值并叠加本源亲和双倍；普通超能沿用条目自带品质反向加权（F 最常见 → SSS 最稀有）。
    /// </summary>
    public static class AbilityAffinityRules
    {
        private const float AffinityBonus = 2.2f;

        /// <summary>已解锁基因列表里是否有与 pGeneId 同系的基因（gene_ess_fire_6 → 任一 gene_ess_fire_*）。</summary>
        public static bool HasSeriesAffinity(IReadOnlyList<string> pUnlockedElements, string pGeneId)
        {
            if (pUnlockedElements == null || string.IsNullOrEmpty(pGeneId)) return false;
            int cut = pGeneId.Length;
            while (cut > 0 && char.IsDigit(pGeneId[cut - 1])) cut--;
            if (cut <= 0)
            {
                for (int i = 0; i < pUnlockedElements.Count; i++)
                    if (string.Equals(pUnlockedElements[i], pGeneId, System.StringComparison.Ordinal)) return true;
                return false;
            }
            string prefix = pGeneId.Substring(0, cut);
            for (int i = 0; i < pUnlockedElements.Count; i++)
                if (!string.IsNullOrEmpty(pUnlockedElements[i]) && pUnlockedElements[i].StartsWith(prefix, System.StringComparison.Ordinal)) return true;
            return false;
        }

        public static float WeightOf(AbilityCodexEntry pEntry, IReadOnlyList<string> pUnlockedElements, int pRealmTier)
        {
            if (pEntry == null) return 0f;
            if (AbilityHierarchy.IsLordEntry(pEntry))
            {
                if (!HasSeriesAffinity(pUnlockedElements, AbilityCodexGenes.PrimaryGeneOf(pEntry))) return 0f;
                return AbilityQuality.RarityWeightForGrade(AbilityQuality.GradeOverlord) * AffinityBonus;
            }
            float weight = AbilityQuality.RarityWeight(pEntry);
            if (HasSeriesAffinity(pUnlockedElements, AbilityCodexGenes.PrimaryGeneOf(pEntry))) weight *= AffinityBonus;
            if (IsSignatureSeries(pEntry.Series))
            {
                if (pRealmTier <= 3) weight *= 1.9f;
                else if (pRealmTier <= 6) weight *= 1.3f;
            }
            return weight;
        }

        private static bool IsSignatureSeries(AbilitySeries pSeries)
        {
            return pSeries == AbilitySeries.Machine
                || pSeries == AbilitySeries.Concept
                || pSeries == AbilitySeries.Fate
                || pSeries == AbilitySeries.Space
                || pSeries == AbilitySeries.Time;
        }
    }
}
