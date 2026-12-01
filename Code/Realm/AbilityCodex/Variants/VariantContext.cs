
namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 施法情境标志派生：由本次施法技巧映射到变体条件槽位。
    /// LowHealth / Combo 待血量与连招条件上下文落地后再接入，本轮返回 None。
    /// </summary>
    internal static class VariantContext
    {
        public static CodexVariantCondition FromTechnique(TechniqueId pTechnique)
        {
            switch (pTechnique)
            {
                case TechniqueId.Melee: return CodexVariantCondition.Melee;
                case TechniqueId.Ranged: return CodexVariantCondition.Ranged;
                case TechniqueId.Field: return CodexVariantCondition.Area;
                default: return CodexVariantCondition.None;
            }
        }
    }
}
