
namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 本源「承认」阶段（纯规则，不依赖 UnityEngine / Actor，可直接单测）。
    /// 口径出处：两份本源论篇章「觉醒不是获得，而是被本源<b>承认一次</b>」；自进化原地升阶即本源对这条律的
    /// <b>加深承认</b>；走到该超能品质封顶即<b>圆满承认</b>。承认阶段与途径进化<b>串联</b>——不另造独立的
    /// 承认等级资源，承认程度直接由「当前阶位 / 品质封顶 / 已进化次数」推导（缺口口径见两份《九律途径被动表》§三）。
    /// </summary>
    public enum AbilityRecognitionStage
    {
        /// <summary>未持有超能（无承认）。</summary>
        None = 0,
        /// <summary>初承：觉醒被本源承认一次，尚未自进化升阶。</summary>
        Initial = 1,
        /// <summary>加深承认：已至少自进化升阶一次，且未走到品质封顶。</summary>
        Deepened = 2,
        /// <summary>圆满承认：已走到该超能品质封顶（潜力兑现）。</summary>
        Full = 3,
    }

    /// <summary>
    /// 本源承认阶段纯规则（不触碰 Actor / World）。单位接线读取由运行时门面 <see cref="AbilityRecognition"/> 完成。
    /// </summary>
    public static class AbilityRecognitionRules
    {
        /// <summary>纯规则：按当前阶位 / 品质封顶 / 已进化次数推导承认阶段。</summary>
        /// <param name="pCurrentTier">单位持有这条超能的当前阶位（≤0 视为未持有）。</param>
        /// <param name="pCeilingTier">该超能品质对应的封顶阶位（≤0 视为无封顶约束）。</param>
        /// <param name="pEvolveCount">已成功自进化次数（ds_codex_evolve_count）。</param>
        public static AbilityRecognitionStage StageOf(int pCurrentTier, int pCeilingTier, int pEvolveCount)
        {
            if (pCurrentTier <= 0) return AbilityRecognitionStage.None;
            if (pCeilingTier > 0 && pCurrentTier >= pCeilingTier) return AbilityRecognitionStage.Full;
            return pEvolveCount > 0 ? AbilityRecognitionStage.Deepened : AbilityRecognitionStage.Initial;
        }

        /// <summary>纯规则：是否还能自进化（当前阶位 &lt; 品质封顶）；与 <see cref="AbilityQuality.RemainingSteps"/> 同口径。</summary>
        public static bool CanEvolve(AbilityCodexEntry pEntry, string pStoredGrade, int pCurrentTier)
        {
            return pEntry != null && AbilityQuality.RemainingSteps(pEntry, pStoredGrade, pCurrentTier) > 0;
        }

        /// <summary>纯规则：是否已获得加深承认（含圆满）。</summary>
        public static bool IsDeepenedAdmitted(AbilityRecognitionStage pStage)
        {
            return pStage >= AbilityRecognitionStage.Deepened;
        }
    }
}
