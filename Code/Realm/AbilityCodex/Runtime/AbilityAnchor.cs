
namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 领域场域锚点模式（#443）：
    /// <see cref="FixedPoint"/> 锁定展开瞬间快照点，场域固定；
    /// <see cref="FollowCaster"/> 跟随施法者当前位置，场域随其移动。
    /// </summary>
    internal enum AbilityAnchorMode
    {
        FixedPoint,
        FollowCaster
    }

    /// <summary>
    /// 锚点模式纯判定。规则与 <see cref="AbilitySystemManager.Cast"/> 的 selfCentered 口径一致，
    /// 集中在此避免两处各写一份判定、日后漂移。
    /// </summary>
    internal static class AbilityAnchor
    {
        /// <summary>是否以施法者为中心铺场（跟随类）；其余为定点展开。</summary>
        internal static bool IsSelfCentered(AbilityCodexEntry entry)
        {
            if (entry == null) return false;
            return entry.EffectKind == AbilityEffectKind.Heal
                || entry.EffectKind == AbilityEffectKind.Shield
                || entry.EffectKind == AbilityEffectKind.Buff
                || (entry.EffectKind == AbilityEffectKind.Utility
                    && (entry.Pattern == AbilityFxPattern.Buff || entry.Pattern == AbilityFxPattern.Field));
        }

        internal static AbilityAnchorMode ResolveMode(AbilityCodexEntry entry)
        {
            return IsSelfCentered(entry) ? AbilityAnchorMode.FollowCaster : AbilityAnchorMode.FixedPoint;
        }
    }
}
