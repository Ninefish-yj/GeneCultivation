using Code.Data;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 领域判定（#498）：领域是「修炼出来的东西」，不是某个超能的固有属性。
    ///
    /// 口径：
    /// 1. 领域归属单位，不归属条目——超能只是领域的载体/外形，不存在"这条超能本身就是领域"；
    /// 2. 修炼门槛：施法者达到 <see cref="MinRealmTier"/> 阶（与 <see cref="CombatFx.DomainUnlockTier"/> 对齐）才拥有领域；
    /// 3. 演化程度：该超能要演练到 <see cref="DomainStage"/> 段（大成），低段只是范围招式；
    /// 4. 形态：以 Field 形态展开才成领域；其余形态仍是单体/投射招式，不铺字环、不参与移动锁。
    /// 数值/门槛调整只改本类，不在各条目里散标。
    /// </summary>
    internal static class AbilityDomainRules
    {
        /// <summary>拥有领域的最低境界阶数（与战斗特效的领域解锁阶一致）。</summary>
        internal const int MinRealmTier = 6;

        /// <summary>超能演练到该段位（大成）才化得出领域，低段只算范围招式。</summary>
        internal const int DomainStage = 3;

        /// <summary>该单位是否已修炼出领域（只看境界，与具体超能无关）。</summary>
        internal static bool HasDomain(Actor pCaster)
        {
            if (pCaster == null || !pCaster.isAlive()) return false;
            try { return CultivationData.GetRealmTier(pCaster) >= MinRealmTier; }
            catch (System.Exception) { return false; }
        }

        /// <summary>本次施放是否以"领域展开"的形式发生：已修炼出领域 + 该超能演练到大成（三段）+ Field 形态。</summary>
        internal static bool IsDomainCast(AbilityCastContext pCtx)
        {
            if (pCtx == null || pCtx.Entry == null || !HasDomain(pCtx.Caster)) return false;
            if (pCtx.Stage < DomainStage) return false;

            AbilityFxPattern pattern = pCtx.TechniqueSkill != null
                ? pCtx.TechniqueSkill.Pattern
                : pCtx.Entry.Pattern;
            return pattern == AbilityFxPattern.Field;
        }
    }
}
