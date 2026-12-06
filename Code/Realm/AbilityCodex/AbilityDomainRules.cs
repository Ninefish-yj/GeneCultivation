using Code.Data;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 领域判定（#497）：区分「领域展开」与「范围招式（Field 形态）」。
    ///
    /// 领域 = 持续场域 + 领属规则 + 字环 + 移动锁，是少数招牌技；范围招式只是打一片。
    /// 判定来源按可信度排序：
    /// 1. 条目数据显式声明 <see cref="AbilityCodexEntry.Domain"/>（作者口径，最高优先）；
    /// 2. 条目名种子里程碑（领域 / 法界 / 结界 / 道场 / 道域 / 神域 / 法域）作为过渡种子，供未声明条目回填；
    /// 3. 境界门槛：低于 6 阶的单位不进入领域态（只有范围效果，不铺字环、不锁步）。
    /// 不按 <see cref="AbilityFxPattern"/> 猜：Field 形态的条目绝大多数是范围招式。
    /// </summary>
    internal static class AbilityDomainRules
    {
        /// <summary>未显式声明的条目：按名字里的领属类词根判定。</summary>
        private static readonly string[] NameSeeds =
        {
            "领域", "法界", "结界", "道场", "道域", "神域", "法域"
        };

        /// <summary>领域展开的最低境界阶数。</summary>
        internal const int MinRealmTier = 6;

        internal static bool IsDomain(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return false;
            if (pEntry.Domain) return true;
            return NameHasSeed(pEntry.Name);
        }

        /// <summary>本次施放是否处于领域状态：条目是领域 + 施法者够境界 + 施放形态确实是持续场域。</summary>
        internal static bool IsDomainCast(AbilityCastContext pCtx)
        {
            if (pCtx == null || !IsDomain(pCtx.Entry)) return false;

            AbilityFxPattern pattern = pCtx.TechniqueSkill != null
                ? pCtx.TechniqueSkill.Pattern
                : pCtx.Entry.Pattern;
            if (pattern != AbilityFxPattern.Field) return false;

            try { return CultivationData.GetRealmTier(pCtx.Caster) >= MinRealmTier; }
            catch (System.Exception) { return false; }
        }

        private static bool NameHasSeed(string pName)
        {
            if (string.IsNullOrEmpty(pName)) return false;
            for (int i = 0; i < NameSeeds.Length; i++)
            {
                if (pName.IndexOf(NameSeeds[i], System.StringComparison.Ordinal) >= 0) return true;
            }
            return false;
        }
    }
}
