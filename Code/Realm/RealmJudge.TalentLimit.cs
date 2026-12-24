using System.Collections.Generic;
using Code.Data;
using Code.Traits;
using Code.UI;
using Code.Realm.AbilityCodex;
using Code.Realm.Genome;

namespace Code.Realm
{
    public static partial class RealmJudge
    {
        /// <summary>综合天赋境界上限评估（品质×综合天赋，纯逻辑见 RealmTalentLimit；本方法只负责从 Actor 取各维输入）。</summary>
        public static TalentCapBreakdown EvaluateTalentCap(Actor actor)
        {
            if (actor == null) return RealmTalentLimit.Evaluate("—", 0f, 0, 0f, false);

            AbilityCodexEntry entry = AbilityCodexIdentity.Get(actor);
            string grade = "—";
            if (entry != null)
            {
                string stored = AbilityCodexIdentity.GetQuality(actor);
                IReadOnlyList<AbilityCodexEntry> chain = AbilityCodexDb.ByChain(entry.ChainKey);
                grade = RealmTalentLimit.ResolveQualityGrade(entry, chain, stored);
            }

            float intelligence = VanillaInteractionManager.GetIntelligence(actor);
            int sourceGenes = GenomeEffects.GetGroupGeneCount(actor, 0, 0);
            float enlightExp = CultivationData.GetEnlightenmentExp(actor);
            bool resonance = actor.hasTrait(TraitManager.TIER_GENE_RESONANCE);
            return RealmTalentLimit.Evaluate(grade, intelligence, sourceGenes, enlightExp, resonance);
        }

        /// <summary>该人物可突破的最高境界（1~13，保底 6）。</summary>
        public static int GetRealmTalentCap(Actor actor)
        {
            return EvaluateTalentCap(actor).Cap;
        }

        /// <summary>突破判定结果登记（个人受限原因仅供单位面板/境界悬浮提示展示，不全局播报）。</summary>
        internal static void RecordBreakthroughOutcome(Actor actor, BreakthroughResult pResult)
        {
            if (actor == null) return;
            RealmUnitFeedback.RecordOutcome(actor.getID(), pResult);
        }

        /// <summary>境界悬浮提示输入快照（Actor → 纯数据，供 RealmTalentHintBuilder 生成分段模型）。</summary>
        public static RealmHintInput BuildRealmHintInput(Actor actor)
        {
            if (actor == null) return null;
            TalentCapBreakdown talent = EvaluateTalentCap(actor);
            int tier = CultivationData.GetRealmTier(actor);
            return new RealmHintInput
            {
                CurrentTier = tier,
                TierName = UILocalization.GetTierName(tier),
                QualityGrade = talent.QualityGrade,
                Intelligence = talent.Intelligence,
                SourceGeneCount = talent.SourceGeneCount,
                EnlightenmentExp = talent.EnlightenmentExp,
                GeneResonance = talent.GeneResonance,
                AwakenedHeart = actor.hasTrait(TraitManager.TIER_AWAKENED_HEART),
                ChallengeFailedWeak = actor.hasStatus("ds_era_weakened"),
                BlockReason = RealmUnitFeedback.ResolvePanelBlock(actor.getID(), tier, talent.Cap),
            };
        }

        /// <summary>单位面板「境界」行悬浮提示窗口的渲染模型。</summary>
        public static RealmHintModel BuildRealmHint(Actor actor)
        {
            return RealmTalentHintBuilder.Build(BuildRealmHintInput(actor), UILocalization.Get);
        }
    }
}
