
namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 本源承认阶段的运行时门面：把 <see cref="AbilityCodexIdentity"/> 持久化的阶位 / 品质 / 进化次数喂给纯规则
    /// <see cref="AbilityRecognitionRules"/>。纯判定不放在本类（本类依赖 Actor / World，不进纯逻辑测试集）。
    /// </summary>
    public static class AbilityRecognition
    {
        /// <summary>单位接线：读取持久化阶位 / 品质 / 进化次数，推导当前承认阶段；无超能返回 <see cref="AbilityRecognitionStage.None"/>。</summary>
        public static AbilityRecognitionStage StageOfActor(Actor pActor)
        {
            AbilityCodexEntry entry = pActor != null ? AbilityCodexIdentity.Get(pActor) : null;
            if (entry == null) return AbilityRecognitionStage.None;
            int tier = AbilityCodexIdentity.GetTier(pActor);
            int ceiling = AbilityQuality.CeilingTier(entry, AbilityCodexIdentity.GetQuality(pActor));
            return AbilityRecognitionRules.StageOf(tier, ceiling, AbilityCodexIdentity.GetEvolveCount(pActor));
        }

        /// <summary>单位接线：是否已获得加深承认（含圆满）。</summary>
        public static bool IsDeepenedAdmitted(Actor pActor)
        {
            return AbilityRecognitionRules.IsDeepenedAdmitted(StageOfActor(pActor));
        }
    }
}
